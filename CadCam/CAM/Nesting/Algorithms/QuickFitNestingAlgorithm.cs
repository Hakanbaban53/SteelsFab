using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsFab.Data;
using SteelsFab.CadCam.CAM.Sheets;

namespace SteelsFab.CadCam.CAM.Nesting.Algorithms
{
    /// <summary>What the sheet and pipe quick fit nesting have in common.</summary>
    internal abstract class QuickFitNestingAlgorithm
    {
        private protected int totalShapeCount;

        private int placedShapeCount;

        private protected NestingTaskContext? taskContextOrNull;

        private protected readonly bool reportsProgress = true;

        private protected CamCanvas? nestingCanvasOrNull;

        private protected RectangleF sheetArea;

        private protected UnitPoint sheetOrigin;

        private protected double usableHeight;

        private protected double usableWidth;

        private protected double leftMargin;

        private protected double topMargin;

        private protected double bottomMargin;

        private protected double rightMargin;

        private protected double halfShapeSpacing = 1.0;

        private protected double horizontalScanDistance = 10.0;

        private protected double verticalScanDistance = 10.0;

        private protected int sheetNumber = 1;

        private protected readonly List<NestingShapeGroup> remainingGroups = [];

        private protected readonly List<NestingShapeGroup> placedGroups = [];

        private protected readonly List<List<CAMShapeTool>> offsetRotations = [];

        private protected readonly List<List<CAMShapeTool>> shapeRotations = [];

        private protected readonly List<CAMShapeTool> placedShapes = [];

        private protected readonly List<List<CAMShapeTool>> completeSets = [];

        private protected readonly List<List<CAMShapeTool>> incompleteSets = [];

        private protected readonly List<CAMShapeTool> gapFillShapes = [];

        // Whether a shape whose left side has passed the sheet counts as not fitting.
        private protected virtual bool StopsAtSheetEdge => false;

        // The next set of shapes that nest well together.
        private protected abstract bool FitInsideShapeHoleQuicklyExtendedForExcluded(CAMShapeTool camShape, CloseShapeTool hole, IReadOnlyList<CAMShapeTool> others);

        private protected virtual void OnHoleCandidateRejected(CAMShapeTool candidate)
        {
        }

        /// <summary>
        /// Makes the set of shapes that is repeated on the sheet: the first candidate, with other available shapes
        /// put into its holes (and into the holes of those).
        /// </summary>
        private NestingShapeGroup BuildGroup(List<CAMShapeTool> candidates, IEnumerable<CAMShapeTool> available)
        {
            List<CAMShapeTool> unused = [.. available];
            CAMShapeTool outer = (CAMShapeTool)candidates[0].Clone();
            NestingHelper.MoveAndUpdateShape(ref outer, new UnitPoint(0.0 - outer.CurrentLocation.Left, 0.0 - outer.CurrentLocation.Top));
            // members[i] is the shape that goes into the group, rotations[i] its rotated copy whose holes are filled.
            List<CAMShapeTool> members = [outer];
            List<CAMShapeTool> rotations = [CloneAllRotations(outer).First()];
            for (int shapeIndex = 0; shapeIndex < rotations.Count; shapeIndex++)
            {
                _ = candidates.RemoveAll(candidate => candidate.Id == members[shapeIndex].Id);
                List<CAMShapeTool> placedInHoles = [];
                if (candidates.Count == 0)
                {
                    break;
                }
                RectangleF smallest = candidates.OrderBy(candidate => candidate.BoundingBox.Width * candidate.BoundingBox.Height).First().BoundingBox;
                List<CloseShapeTool> holes = [.. rotations[shapeIndex].CAMShapeParam.ClosedShapeInnerObjects.Where(inner => inner.BoundingBox.Width * inner.BoundingBox.Height >= smallest.Width * smallest.Height)];
                for (int holeIndex = 0; holeIndex < holes.Count; holeIndex++)
                {
                    CloseShapeTool hole = holes[holeIndex];
                    for (int candidateIndex = 0; candidateIndex < candidates.Count; candidateIndex++)
                    {
                        CAMShapeTool camShape = (CAMShapeTool)candidates[candidateIndex].Clone();
                        if (!unused.Any(shape => shape.Id == camShape.Id))
                        {
                            continue;
                        }
                        CAMShapeTool rotated = CloneNestingRotations(camShape).First();
                        if (rotated.BoundingArea > hole.BoundingArea)
                        {
                            continue;
                        }
                        NestingHelper.MoveAndUpdateShape(ref camShape, new UnitPoint(0.0 - camShape.CurrentLocation.Left, 0.0 - camShape.CurrentLocation.Top));
                        List<CAMShapeTool> orientations = CloneNestingRotations(rotated);
                        orientations.ForEach(orientation =>
                        {
                            NestingHelper.MoveAndUpdateShape(ref orientation, new UnitPoint(0.0 - orientation.CurrentLocation.Left, 0.0 - orientation.CurrentLocation.Top));
                        });
                        NestingHelper.FilterRotations(ref orientations, sheetArea);
                        CAMShapeTool lastPlaced = new();
                        // Where the last try of each orientation ended, so the next one starts there.
                        CAMShapeTool[] lastTries = new CAMShapeTool[orientations.Count];
                        while (true)
                        {
                            List<CAMShapeTool> fitting = [];
                            for (int i = 0; i < orientations.Count; i++)
                            {
                                CAMShapeTool attempt = (CAMShapeTool)orientations[i].Clone();
                                attempt.UpdateMeasurementsAndLocation();
                                if (lastPlaced.Data == null)
                                {
                                    NestingHelper.MoveShapeTo(ref attempt, ref hole);
                                }
                                else if (lastTries[i] != null)
                                {
                                    NestingHelper.MoveShapeTo(ref attempt, ref lastTries[i]);
                                }
                                else
                                {
                                    NestingHelper.MoveShapeTo(ref attempt, ref lastPlaced);
                                }
                                NestingHelper.MoveAndUpdateShape(ref attempt, attempt.DistanceOffset);
                                if (!FitInsideShapeHoleQuicklyExtendedForExcluded(attempt, hole, placedInHoles))
                                {
                                    OnHoleCandidateRejected(attempt);
                                    lastTries[i] = attempt;
                                    continue;
                                }
                                attempt.ShapeIndex = shapeIndex;
                                attempt.HoleIndex = holeIndex;
                                NestingHelper.MoveAndUpdateShape(ref attempt, attempt.DistanceOffset);
                                fitting.Add(attempt);
                                lastTries[i] = attempt;
                            }
                            if (fitting.Count == 0)
                            {
                                break;
                            }
                            CAMShapeTool leftmost = fitting.OrderBy(shape => shape.CenterOfGravityPoint.XWhole).First();
                            lastPlaced = leftmost;
                            CAMShapeTool member = (CAMShapeTool)camShape.Clone();
                            if (member.Rotation != leftmost.Rotation)
                            {
                                member.RotateShape(leftmost.RotationAngle, member.CenterOfGravityPoint);
                                member.Rotation = leftmost.Rotation;
                                member.UpdateMeasurements();
                            }
                            NestingHelper.MoveAndUpdateShape(ref member, leftmost.BoundingBoxCenter - member.BoundingBoxCenter);
                            placedInHoles.Add(member);
                            members.Add(member);
                            rotations.Add(leftmost);
                            holes.AddRange([.. member.CAMShapeParam.ClosedShapeInnerObjects]);
                            CAMShapeTool? used = unused.FirstOrDefault(shape => shape.Id == member.Id);
                            if (used == null)
                            {
                                break;
                            }
                            _ = unused.Remove(used);
                            if (!unused.Any(shape => shape.Id == member.Id))
                            {
                                break;
                            }
                        }
                    }
                }
            }
            NestingShapeGroup nestingShapeGroup = new(members);
            UpdatePossibleQuantity(available, nestingShapeGroup);
            return nestingShapeGroup;
        }

        private protected NestingTaskContext TaskContext => taskContextOrNull ?? throw new UnreachableException("Nesting has not started.");

        private protected CamCanvas NestingCanvas => nestingCanvasOrNull ?? throw new UnreachableException("Nesting has not started.");

        private protected void ReportPlaced(int currentSheetReplicateCount, string? empty = null, string? message = null)
        {
            if (reportsProgress)
            {
                placedShapeCount += currentSheetReplicateCount;
                TaskContext.ReportProgress(placedShapeCount / (double)totalShapeCount * 100.0, empty, message);
            }
        }

        private protected void ThrowIfCancelled()
        {
            ThrowIfCancelledOn(NestingCanvas);
        }

        private protected void ThrowIfCancelledOn(CamCanvas camCanvas)
        {
            if (reportsProgress && TaskContext.CancellationToken.IsCancellationRequested)
            {
                camCanvas.IsCancelNesting = true;
                TaskContext.CancellationToken.ThrowIfCancellationRequested();
            }
        }

        private protected void AddToSheet(CamCanvas camCanvas, CAMShapeTool camShape)
        {
            camShape.IsSelected = false;
            camCanvas.DataModel.AddObject(camShape);
            ReportPlaced(camCanvas.CurrentSheetReplicateCount);
        }

        private protected void AddAllToSheet(CamCanvas camCanvas, List<CAMShapeTool> camShapes)
        {
            camShapes.ForEach(camShape =>
            {
                camShape.IsSelected = false;
            });
            camShapes.ForEach(camCanvas.DataModel.AddObject);
            ReportPlaced(camShapes.Count * camCanvas.CurrentSheetReplicateCount);
        }

        private protected List<CAMShapeTool> ArrangeSetWithFallback(List<CAMShapeTool> camShapes, int possibleQuantity, RectangleF rectangleF, CamCanvas camCanvas, out SizeF sizeF)
        {
            List<CAMShapeTool> list = ArrangeSet(camShapes, possibleQuantity, rectangleF, camCanvas, out sizeF);
            if (list.Count > 0)
            {
                return list;
            }
            if (camShapes.Count == 1)
            {
                return list;
            }
            camShapes.RemoveAt(1);
            return ArrangeSet(camShapes, possibleQuantity, rectangleF, camCanvas, out sizeF);
        }

        private List<CAMShapeTool> ArrangeSet(List<CAMShapeTool> camShapes, int possibleQuantity, RectangleF area, CamCanvas camCanvas, out SizeF copyArray)
        {
            if (possibleQuantity < camShapes.Count)
            {
                camShapes = [.. camShapes.Take(possibleQuantity)];
            }
            List<CAMShapeTool> otherCamShapes = [];
            copyArray = default;
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(camShapes);
            int num = 0;
            if (boundingRectangleLight.Height < area.Height && boundingRectangleLight.Width < area.Width)
            {
                camShapes.ForEach(camShape =>
                {
                    otherCamShapes.Add((CAMShapeTool)camShape.Clone());
                });
                copyArray = MeasureCopyArray(otherCamShapes);
                int rowCount = (int)(area.Height / copyArray.Height);
                int columnCount = (int)(area.Width / copyArray.Width);
                num = rowCount * columnCount;
            }
            int placedCount = RotationsAllowed();
            int angleStep = RotationAngleStep();
            int rotation;
            for (rotation = 1; rotation < placedCount; rotation++)
            {
                List<CAMShapeTool> thirdCamShapes = [];
                camShapes.ForEach(camShape5 =>
                {
                    thirdCamShapes.Add((CAMShapeTool)camShape5.Clone());
                });
                RotatePlacedShapes(thirdCamShapes, rotation * angleStep, camCanvas);
                thirdCamShapes.ForEach(camShape6 =>
                {
                    camShape6.Rotation += rotation;
                    if (camShape6.Rotation > placedCount)
                    {
                        camShape6.Rotation %= placedCount;
                    }
                });
                boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(thirdCamShapes);
                if (boundingRectangleLight.Height > area.Height || boundingRectangleLight.Width > area.Width)
                {
                    continue;
                }
                NestingHelper.MoveShapesToZeroLocation(thirdCamShapes);
                SizeF sizeF = MeasureCopyArray(thirdCamShapes);
                if (copyArray.IsZero)
                {
                    otherCamShapes = thirdCamShapes;
                    copyArray = sizeF;
                    continue;
                }
                int pairRowCount = (int)Math.Floor(area.Height / sizeF.Height);
                if (pairRowCount == 0)
                {
                    continue;
                }
                int pairColumnCount = (int)Math.Floor(area.Width / sizeF.Width);
                int pairCapacity = pairRowCount * pairColumnCount;
                if (pairCapacity == num)
                {
                    int singleRowCount = (int)Math.Floor(area.Height / copyArray.Height);
                    int singleColumnCount = (int)Math.Floor(area.Width / copyArray.Width);
                    RectangleF rectangleF = new(area.Left, area.Top, sizeF.Width * pairColumnCount, sizeF.Height * pairRowCount);
                    RectangleF singleBounds = new(area.Left, area.Top, copyArray.Width * singleColumnCount, copyArray.Height * singleRowCount);
                    if (rectangleF.Width < singleBounds.Width)
                    {
                        otherCamShapes = thirdCamShapes;
                        copyArray = sizeF;
                    }
                }
                else if (pairCapacity > num)
                {
                    num = pairCapacity;
                    otherCamShapes = thirdCamShapes;
                    copyArray = sizeF;
                }
            }
            copyArray = new SizeF(copyArray.Width.RoundToThreePrecision(), copyArray.Height.RoundToThreePrecision());
            return [.. from camShape2 in otherCamShapes
                    orderby camShape2.BoundingBox.Left.Round(), camShape2.BoundingBox.Top.Round(), camShape2.BoundingBox.Right.Round(), camShape2.BoundingBox.Bottom.Round()
                    select camShape2];
        }

        private protected static SizeF PackSideBySide(IEnumerable<CAMShapeTool> camShapes, ICanvas canvas)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double verticalScanDistance = configuration.VerticalScanDistance;
            double horizontalScanDistance = configuration.HorizontalScanDistance;
            CamCanvas wPFCamCanvas = (CamCanvas)canvas;
            if (wPFCamCanvas == null)
            {
                return default;
            }
            UnitPoint unitPoint = default;
            ref UnitPoint reference = ref unitPoint;
            reference = new UnitPoint(0.0, 0.0 - verticalScanDistance);
            UnitPoint otherUnitPoint = default;
            ref UnitPoint reference2 = ref otherUnitPoint;
            reference2 = new UnitPoint(0.0 - horizontalScanDistance, 0.0);
            UnitPoint thirdUnitPoint = default;
            ref UnitPoint reference3 = ref thirdUnitPoint;
            reference3 = new UnitPoint(horizontalScanDistance, 0.0);
            List<CloseShapeTool> list = [];
            List<CloseShapeTool> secondCloseShapes = [];
            List<CloseShapeTool> closeShapes = [];
            List<CloseShapeTool> otherSecondCloseShapes = [];
            List<CloseShapeTool> firstCloseShapes = [];
            double num = (wPFCamCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0) + 0.0001;
            foreach (CAMShapeTool camShape in camShapes)
            {
                camShape.UpdateMeasurementsAndLocation();
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camShape.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(num)
                    ?? throw new InvalidOperationException("The part offset could not be created.");
                closeShapeTool.UpdateMeasurementsAndLocation();
                camShape.OffsettedPart = closeShapeTool;
                firstCloseShapes.Add(closeShapeTool);
                CloseShapeTool item = (CloseShapeTool)closeShapeTool.Clone();
                CloseShapeTool closeShape = (CloseShapeTool)closeShapeTool.Clone();
                list.Add(closeShape);
                secondCloseShapes.Add(item);
                closeShapes.Add((CloseShapeTool)cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone());
                otherSecondCloseShapes.Add((CloseShapeTool)cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone());
            }
            RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(firstCloseShapes);
            UnitPoint fourthUnitPoint = default;
            ref UnitPoint reference4 = ref fourthUnitPoint;
            reference4 = new UnitPoint(0.0, boundingRectangleLightCached.Height);
            UnitPoint moveOffset = default;
            ref UnitPoint reference5 = ref moveOffset;
            reference5 = new UnitPoint(boundingRectangleLightCached.Width, 0.0);
            list.ForEach(contour =>
            {
                contour.MoveShape(fourthUnitPoint);
            });
            secondCloseShapes.ForEach(contour2 =>
            {
                contour2.MoveShape(moveOffset);
            });
            closeShapes.ForEach(contour3 =>
            {
                contour3.MoveShape(fourthUnitPoint);
            });
            otherSecondCloseShapes.ForEach(contour4 =>
            {
                contour4.MoveShape(moveOffset);
            });
            double height = boundingRectangleLightCached.Height;
            while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, list))
            {
                height -= verticalScanDistance;
                list.ForEach(contour5 =>
                {
                    contour5.MoveShape(unitPoint);
                });
                closeShapes.ForEach(contour6 =>
                {
                    contour6.MoveShape(unitPoint);
                });
            }
            height += verticalScanDistance;
            double packedHeight = height;
            double resultHeight = packedHeight;
            double width = boundingRectangleLightCached.Width;
            while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, secondCloseShapes))
            {
                width -= horizontalScanDistance;
                secondCloseShapes.ForEach(contour7 =>
                {
                    contour7.MoveShape(otherUnitPoint);
                });
                otherSecondCloseShapes.ForEach(contour8 =>
                {
                    contour8.MoveShape(otherUnitPoint);
                });
            }
            width += horizontalScanDistance;
            double packedWidth = width;
            double resultWidth = packedWidth;
            while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list, otherSecondCloseShapes))
            {
                width += horizontalScanDistance;
                secondCloseShapes.ForEach(contour9 =>
                {
                    contour9.MoveShape(thirdUnitPoint);
                });
                otherSecondCloseShapes.ForEach(contour10 =>
                {
                    contour10.MoveShape(thirdUnitPoint);
                });
            }
            UnitPoint secondMoveOffset = default;
            ref UnitPoint reference6 = ref secondMoveOffset;
            reference6 = new UnitPoint(0.0, height);
            secondCloseShapes.ForEach(contour11 =>
            {
                contour11.MoveShape(secondMoveOffset);
            });
            while (ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, secondCloseShapes))
            {
                width += horizontalScanDistance;
                secondCloseShapes.ForEach(contour12 =>
                {
                    contour12.MoveShape(thirdUnitPoint);
                });
            }
            ref UnitPoint reference7 = ref secondMoveOffset;
            reference7 = new UnitPoint(0.0, height * 2.0);
            secondCloseShapes.ForEach(contour13 =>
            {
                contour13.MoveShape(secondMoveOffset);
            });
            firstCloseShapes.AddRange(list);
            while (ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, secondCloseShapes))
            {
                width += horizontalScanDistance;
                secondCloseShapes.ForEach(contour14 =>
                {
                    contour14.MoveShape(thirdUnitPoint);
                });
            }
            resultWidth = width;
            return new SizeF((float)resultWidth, (float)resultHeight);
        }

        private SizeF MeasureCopyArray(IEnumerable<CAMShapeTool> camShapes)
        {
            ThrowIfCancelled();
            return CopyAsArrayHelper.GetSizeForCopyAsArray(camShapes, ThrowIfCancelled);
        }

        private protected void ConsumeGroupByShapeId(int placedCount, NestingShapeGroup group, ref List<CAMShapeTool> firstCamShapes)
        {
            List<CAMShapeTool> list = [.. firstCamShapes];
            int num = group.PossibleQuantity - placedCount;
            IEnumerable<CAMShapeTool> enumerable = group.Shapes.Distinct(new CAMShapeIDComparer());
            using (IEnumerator<CAMShapeTool> enumerator = enumerable.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    Predicate<CAMShapeTool>? predicate = null;
                    CAMShapeTool camShape = enumerator.Current;
                    func = cAMShapeTool => cAMShapeTool.Id == camShape.Id;
                    List<CAMShapeTool> camShapes = [.. list.Where(func)];
                    predicate = cAMShapeTool => cAMShapeTool.Id == camShape.Id;
                    _ = list.RemoveAll(predicate);
                    if (camShapes.Count > num)
                    {
                        camShapes.RemoveRange(0, num);
                    }
                    else
                    {
                        camShapes.RemoveRange(0, camShapes.Count);
                    }
                    if (camShapes.Count > 0)
                    {
                        list.AddRange(camShapes);
                    }
                }
            }
            firstCamShapes = list;
            _ = remainingGroups.RemoveAll(nestingShapeGroup => nestingShapeGroup.PossibleQuantity <= 0);
            UpdatePossibleQuantities(firstCamShapes);
            _ = remainingGroups.RemoveAll(nestingShapeGroup => nestingShapeGroup.PossibleQuantity <= 0);
        }

        private protected void ConsumeGroup(int placedCount, NestingShapeGroup group, ref List<CAMShapeTool> firstCamShapes)
        {
            List<CAMShapeTool> list = [.. firstCamShapes];
            int num = group.PossibleQuantity - placedCount;
            using (List<CAMShapeTool>.Enumerator enumerator = group.Shapes.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    Predicate<CAMShapeTool>? predicate = null;
                    CAMShapeTool camShape = enumerator.Current;
                    func = cAMShapeTool => cAMShapeTool.Id == camShape.Id;
                    List<CAMShapeTool> camShapes = [.. list.Where(func)];
                    predicate = cAMShapeTool => cAMShapeTool.Id == camShape.Id;
                    _ = list.RemoveAll(predicate);
                    if (camShapes.Count > num)
                    {
                        camShapes.RemoveRange(0, num);
                    }
                    else
                    {
                        camShapes.RemoveRange(0, camShapes.Count);
                    }
                    if (camShapes.Count > 0)
                    {
                        list.AddRange(camShapes);
                    }
                }
            }
            firstCamShapes = list;
            _ = remainingGroups.RemoveAll(nestingShapeGroup => nestingShapeGroup.PossibleQuantity <= 0);
            UpdatePossibleQuantities(firstCamShapes);
            _ = remainingGroups.RemoveAll(nestingShapeGroup => nestingShapeGroup.PossibleQuantity <= 0);
        }

        private void UpdatePossibleQuantities(IEnumerable<CAMShapeTool> camShapes)
        {
            foreach (NestingShapeGroup item in remainingGroups)
            {
                UpdatePossibleQuantity(camShapes, item);
            }
        }

        private protected static void UpdatePossibleQuantity(IEnumerable<CAMShapeTool> camShapes, NestingShapeGroup nestingShapeGroup)
        {
            IReadOnlyCollection<CAMShapeTool> parts = camShapes as IReadOnlyCollection<CAMShapeTool> ?? [.. camShapes];
            int num = -1;
            using (List<CAMShapeTool>.Enumerator enumerator = nestingShapeGroup.Shapes.ToList().GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    CAMShapeTool camShape = enumerator.Current;
                    func = cAMShapeTool => cAMShapeTool.Id == camShape.Id;
                    int placeableCount = parts.Count(func);
                    if (num == -1 || num > placeableCount)
                    {
                        num = placeableCount;
                    }
                }
            }
            nestingShapeGroup.PossibleQuantity = (num != -1) ? num : 0;
        }

        private protected static void UpdatePossibleSetQuantity(IEnumerable<CAMShapeTool> camShapes, NestingShapeGroup nestingShapeGroup)
        {
            IReadOnlyCollection<CAMShapeTool> parts = camShapes as IReadOnlyCollection<CAMShapeTool> ?? [.. camShapes];
            int num = -1;
            using (List<CAMShapeTool>.Enumerator enumerator = nestingShapeGroup.Shapes.Distinct(new CAMShapeIDComparer()).ToList().GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    Func<CAMShapeTool, bool>? func2 = null;
                    CAMShapeTool camShape = enumerator.Current;
                    List<CAMShapeTool> shapes = nestingShapeGroup.Shapes;
                    func = cAMShapeTool => ((cAMShapeTool.Data ?? throw new UnreachableException("Data has no value.")).ToString() ?? throw new UnreachableException("ToString has no value.")).Equals((camShape.Data ?? throw new UnreachableException("Data has no value.")).ToString(), StringComparison.OrdinalIgnoreCase);
                    int shapesPerSet = Enumerable.Count(shapes, func);
                    func2 = cAMShapeTool => ((cAMShapeTool.Data ?? throw new UnreachableException("Data has no value.")).ToString() ?? throw new UnreachableException("ToString has no value.")).Equals((camShape.Data ?? throw new UnreachableException("Data has no value.")).ToString(), StringComparison.OrdinalIgnoreCase);
                    int availableCount = parts.Count(func2);
                    int possibleSets = availableCount / shapesPerSet;
                    if (num == -1 || num > possibleSets)
                    {
                        num = Convert.ToInt32(possibleSets);
                    }
                }
            }
            nestingShapeGroup.PossibleQuantity = (num != -1) ? num : 0;
        }

        private protected int FillRemainingSpace(CamCanvas camCanvas, ref List<CAMShapeTool> lstCloseShapes)
        {
            try
            {
                List<CAMShapeTool> list = [.. from cAMShapeTool in camCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().Distinct(new CAMShapeIDComparer())
                                           orderby cAMShapeTool.Area() descending
                                           select cAMShapeTool];
                List<CAMShapeTool> remaining = [.. lstCloseShapes];
                int num = 0;
                using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<CAMShapeTool, bool>? func = null;
                        Func<CAMShapeTool, bool>? func2 = null;
                        CAMShapeTool camShape = enumerator.Current;
                        IEnumerable<CAMShapeTool> source = camCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
                        func = cAMShapeTool => cAMShapeTool.Id == camShape.Id;
                        int shapesPerSet = source.Count(func);
                        shapesPerSet *= camCanvas.CurrentSheetReplicateCount;
                        List<CAMShapeTool> source2 = remaining;
                        func2 = cAMShapeTool => cAMShapeTool.Id == camShape.Id;
                        int availableCount = source2.Count(func2);
                        if (availableCount != 0)
                        {
                            int possibleSets = Convert.ToInt32(Math.Floor(availableCount / (double)shapesPerSet));
                            if (possibleSets != 0)
                            {
                                if (num == 0 || num > possibleSets)
                                {
                                    num = possibleSets;
                                }
                                continue;
                            }
                            return camCanvas.CurrentSheetReplicateCount;
                        }
                        num = camCanvas.CurrentSheetReplicateCount;
                        return num;
                    }
                }
                if (num == 0)
                {
                    return camCanvas.CurrentSheetReplicateCount;
                }
                num *= camCanvas.CurrentSheetReplicateCount;
                List<CAMShapeTool> camShapes = [.. remaining];
                using (List<CAMShapeTool>.Enumerator otherEnumerator = list.GetEnumerator())
                {
                    while (otherEnumerator.MoveNext())
                    {
                        Func<CAMShapeTool, bool>? func3 = null;
                        Func<CAMShapeTool, bool>? func4 = null;
                        Predicate<CAMShapeTool>? predicate = null;
                        CAMShapeTool otherCamShape = otherEnumerator.Current;
                        IEnumerable<CAMShapeTool> source3 = camCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
                        func3 = cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id;
                        int secondShapesPerSet = source3.Count(func3);
                        func4 = cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id;
                        List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(func4)];
                        predicate = cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id;
                        _ = camShapes.RemoveAll(predicate);
                        otherCamShapes.RemoveRange(0, num * secondShapesPerSet);
                        camShapes.AddRange(otherCamShapes);
                    }
                }
                lstCloseShapes = camShapes;
                num += camCanvas.CurrentSheetReplicateCount;
                UpdatePossibleQuantities(lstCloseShapes);
                return num;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private protected static void RotatePlacedShapes(List<CAMShapeTool> camShapes, double rotationAngle, CamCanvas camCanvas)
        {
            if (camShapes.Count == 0)
            {
                return;
            }
            List<IDrawObject> list = [];
            foreach (CAMShapeTool item in camShapes)
            {
                item.UpdateMeasurementsAndLocation();
                list.Add(item);
                if (item.OffsettedPart != null)
                {
                    item.OffsettedPart.UpdateMeasurementsAndLocation();
                    list.Add(item.OffsettedPart);
                }
            }
            if (list.Count <= 0)
            {
                return;
            }
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(camShapes);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
            camCanvas.MCommandHelper.HandleRotate(rotationAngle, unitPoint, list);
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                if (drawObject is CAMShapeTool)
                {
                    ((CAMShapeTool)drawObject).UpdateMeasurementsAndLocation();
                }
                else if (drawObject is CloseShapeTool)
                {
                    ((CloseShapeTool)drawObject).UpdateMeasurementsAndLocation();
                }
            }
        }

        private protected static int RotationsAllowed()
        {
            return NestingHelper.GetNumberOfRotationsAllowed();
        }

        private protected static int BoundingRectAngleStep()
        {
            return NestingHelper.GetRotationAngleDiffInsideBoundingRect();
        }

        private protected static int RotationAngleStep()
        {
            return NestingHelper.GetRotationAngleDiff();
        }

        private protected UnitPoint FindFreePosition(IList<CAMShapeTool> camShapes, CAMShapeTool camShape)
        {
            CAMShapeTool otherCamShape = (CAMShapeTool)camShape.Clone();
            double num = (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394;
            double spacing = halfShapeSpacing * 2.0;
            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(camShapes.ToList());
            boundingRectangleCached.Inflate(spacing * 2.0, spacing * 2.0);
            double rightLimit = Math.Min(boundingRectangleCached.Right, sheetArea.Right);
            RectangleF rectangleF = new(0.0 - spacing, 0.0 - spacing, rightLimit - (0.0 - spacing), sheetArea.Bottom);
            UnitPoint unitPoint = UnitPoint.Empty;
            bool flag = camShapes.Any(cAMShapeTool => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
            for (double offsetStep = 10.0 * CommonConstants.MMScan; offsetStep > num; offsetStep /= 2.0)
            {
                while (!flag)
                {
                    unitPoint = new UnitPoint(otherCamShape.BoundingBox.Left - offsetStep, otherCamShape.BoundingBox.Top);
                    NestingHelper.MoveShapeToAbsoluteLocation(otherCamShape, unitPoint.XWhole, unitPoint.YWhole);
                    otherCamShape.UpdateMeasurementsAndLocation();
                    if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, otherCamShape))
                    {
                        break;
                    }
                    flag = camShapes.Any(cAMShapeTool => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
                }
                unitPoint = new UnitPoint(otherCamShape.BoundingBox.Left + offsetStep, otherCamShape.BoundingBox.Top);
                NestingHelper.MoveShapeToAbsoluteLocation(otherCamShape, unitPoint.XWhole, unitPoint.YWhole);
                otherCamShape.UpdateMeasurementsAndLocation();
                flag = camShapes.Any(cAMShapeTool => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
            }
            UnitPoint result = new(otherCamShape.BoundingBox.Left, otherCamShape.BoundingBox.Top);
            return result;
        }

        private protected string SaveSheetToTemporaryFile(CamCanvas camCanvas)
        {
            string path = string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0}_{1}{2}", DateTime.Now.Ticks, sheetNumber, ".CCM");
            string text = Path.Combine(ApplicationPaths.MultiSheetDirectory, path);
            _ = SheetHelper.SaveSheet(camCanvas, text);
            return text;
        }

        private protected static List<CAMShapeTool> UniqueShapesAtOrigin(IEnumerable<CAMShapeTool> camShapes)
        {
            List<CAMShapeTool> list = UniqueShapes(camShapes);
            list.ForEach(camShape =>
            {
                NestingHelper.MoveAndUpdateShape(ref camShape, new UnitPoint(0.0 - camShape.CurrentLocation.Left, 0.0 - camShape.CurrentLocation.Top));
            });
            return list;
        }

        private protected static List<CAMShapeTool> UniqueShapes(IEnumerable<CAMShapeTool> camShapes)
        {
            return NestingShapesOrderManager.GetUniqueOrderedParts(camShapes);
        }

        private protected void RememberPlaced(CAMShapeTool camShape)
        {
            placedShapes.Add(camShape);
        }

        private protected void SortSetByCompleteness(List<CAMShapeTool> camShapes, int placedCount)
        {
            if (camShapes.Count != 0)
            {
                if (camShapes.Count < placedCount)
                {
                    incompleteSets.Add(camShapes);
                }
                else
                {
                    completeSets.Add(camShapes);
                }
            }
        }

        private protected bool AllShapesFitSheet(CamCanvas camCanvas, List<CAMShapeTool> lstCloseShapes)
        {
            List<CAMShapeTool> list = UniqueShapes(lstCloseShapes);
            foreach (CAMShapeTool item in list)
            {
                if (FitsSheet(item))
                {
                    continue;
                }
                if (camCanvas.IsAddPart)
                {
                    string currentSheetName = camCanvas.CurrentSheetName;
                    List<CAMShapeTool> camShapes = [];
                    int num;
                    _ = SheetHelper.LoadSheet(currentSheetName, out SheetInfo? sheetInfo);
                    camShapes.AddRange((sheetInfo ?? throw new UnreachableException("sheetInfo_ has no value.")).GetAllCamShapes() ?? throw new UnreachableException("The sheet has no active layer."));
                    num = sheetInfo.ReplicationCount;
                    camCanvas.CurrentSheetName = currentSheetName;
                    camCanvas.CurrentSheetReplicateCount = num;
                    camCanvas.DataModel.DeleteAllObject();
                    foreach (CAMShapeTool camShape in camShapes)
                    {
                        camShape.IsSelected = false;
                        if (camShape is UsedPortionTool)
                        {
                            camCanvas.DataModel.InformerLayer.AddObject(camShape);
                        }
                        else
                        {
                            camCanvas.DataModel.AddObject(camShape);
                        }
                    }
                    camCanvas.DoInvalidate();
                }
                return false;
            }
            return true;
        }

        private protected bool FitsSheet(CAMShapeTool camShape)
        {
            return (camShape.BoundingBox.Width <= sheetArea.Height || camShape.BoundingBox.Height <= sheetArea.Height) && (camShape.BoundingBox.Width <= sheetArea.Width || camShape.BoundingBox.Height <= sheetArea.Width) && (camShape.BoundingBox.Width <= sheetArea.Height || camShape.BoundingBox.Width <= sheetArea.Width) && (camShape.BoundingBox.Height <= sheetArea.Height || !(camShape.BoundingBox.Height > sheetArea.Width));
        }

        private protected static bool FitsInArea(RectangleF area, CAMShapeTool camShape, List<CAMShapeTool> camShapes)
        {
            RectangleF boundingBox = camShape.BoundingBox;
            if (area.ContainsIn4Precision(boundingBox))
            {
                return true;
            }
            if (!area.IntersectsWith(boundingBox))
            {
                return false;
            }
            _ = new RectangleF(boundingBox.Left, boundingBox.Top, area.Right - boundingBox.Left, boundingBox.Height);
            _ = new RectangleF(area.Right, area.Top, boundingBox.Right - area.Right, boundingBox.Top - area.Top);
            double num = camShapes.Sum(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Area());
            double minimumFillPercent = num / area.Area() * 100.0;
            RectangleF rectangleF = RectangleF.Union(area, boundingBox);
            double totalUsedArea = num + camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Area();
            double usedFillPercent = totalUsedArea / rectangleF.Area() * 100.0;
            return usedFillPercent > minimumFillPercent;
        }

        private protected bool TryPlaceShape(List<CAMShapeTool> camShapes, CAMShapeTool camShape, int placedCount)
        {
            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(camShapes.ToList());
            double num = halfShapeSpacing * 2.0;
            RectangleF rectangleF = sheetArea;
            rectangleF.Inflate(num * 2.0, num * 2.0);
            boundingRectangleCached.Inflate(num * 2.0, num * 2.0);
            double scanRight = Math.Min(boundingRectangleCached.Right, sheetArea.Right) + (0.1 * CommonConstants.MMScan);
            double height = camShape.BoundingBox.Height;
            double width = camShape.BoundingBox.Width;
            if (boundingRectangleCached.Right + width > sheetArea.Right)
            {
                height = width;
            }
            if (boundingRectangleCached.Right + height > sheetArea.Right)
            {
                width = height;
            }
            double shortestSide = Math.Min(width, height);
            if (scanRight + shortestSide > sheetArea.Right + num)
            {
                scanRight = sheetArea.Right;
            }
            double scanHeight = sheetArea.Height + (num * 2.0);
            RectangleF scanArea = new(0.0 - num, 0.0 - num, scanRight - (0.0 - num), scanHeight);
            if (scanArea.Right < camShape.BoundingBox.Right)
            {
                return false;
            }
            if (placedCount == -1)
            {
                placedCount = 0;
            }
            UnitPoint unitPoint = FullScanBottomLeftQuickly(camShapes, camShape, placedCount, scanArea);
            if (unitPoint == UnitPoint.Empty)
            {
                return false;
            }
            NestingHelper.MoveShapeToAbsoluteLocation(camShape, unitPoint.XWhole, unitPoint.YWhole);
            double scanDistance = horizontalScanDistance;
            camShape.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
            int shapeIndex = placedCount;
            while (true)
            {
                if (shapeIndex < camShapes.Count)
                {
                    CAMShapeTool cAMShapeTool = camShapes[shapeIndex];
                    if (cAMShapeTool.CurrentLocation.IntersectsWith(camShape.CurrentLocation))
                    {
                        ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                        {
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                            while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                            {
                                ThrowIfCancelled();
                                if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.IsInSide)
                                {
                                    shapeIntersectionResult.VerticalDistance = camShape.CurrentLocation.Height - (halfShapeSpacing * 2.0);
                                }
                                NestingHelper.MoveShapeToResolveIntersection(camShape, shapeIntersectionResult.VerticalDistance, verticalScanDistance);
                                if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camShape))
                                {
                                    double targetLeft = camShape.CurrentLocation.Left + scanDistance;
                                    NestingHelper.MoveShapeToAbsoluteLocation(camShape, targetLeft, scanArea.Location.Y);
                                }
                                if (camShape.CurrentLocation.Right <= rectangleF.Right)
                                {
                                    camShape.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
                                    shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                                    continue;
                                }
                                return false;
                            }
                            shapeIndex = -1;
                        }
                        else
                        {
                            if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camShape))
                            {
                                double retryLeft = camShape.CurrentLocation.Left + scanDistance;
                                NestingHelper.MoveShapeToAbsoluteLocation(camShape, retryLeft, scanArea.Location.Y);
                                shapeIndex = -1;
                            }
                            if (!(camShape.CurrentLocation.Right <= rectangleF.Right))
                            {
                                break;
                            }
                        }
                    }
                    shapeIndex++;
                    continue;
                }
                return NestingHelper.IsShapeInsideSheet(ref rectangleF, camShape) && FitsInArea(scanArea, camShape, [.. camShapes]);
            }
            return false;
        }

        public UnitPoint FullScanBottomLeftQuickly(IList<CAMShapeTool> ilist0, CAMShapeTool camshapeTool0, int placedCount, RectangleF area)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool0.Clone();
            cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Clear();
            cAMShapeTool.CAMShapeParam.MarkingShapes.Clear();
            cAMShapeTool.CAMShapeParam.OpenShapes.Clear();
            if (placedCount == -1)
            {
                placedCount = 0;
            }
            double num = cAMShapeTool.BoundingBox.Left;
            double step = ScanStep(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
            _ = Configuration.GetConfiguration().MeasurementUnit;
            double minimumStep = 2.0 * ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394);
            while (step > minimumStep)
            {
                ArgumentNullException.ThrowIfNull(ilist0);
                for (int i = placedCount; i < ilist0.Count; i++)
                {
                    CAMShapeTool cAMShapeTool2 = ilist0[i];
                    if (!cAMShapeTool2.CurrentLocation.IntersectsWith(cAMShapeTool.CurrentLocation))
                    {
                        continue;
                    }
                    ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                    if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                    {
                        while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                        {
                            if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.IsInSide)
                            {
                                shapeIntersectionResult.VerticalDistance = cAMShapeTool.CurrentLocation.Height - (halfShapeSpacing * 2.0);
                            }
                            NestingHelper.MoveShapeToResolveIntersection(cAMShapeTool, shapeIntersectionResult.VerticalDistance, verticalScanDistance);
                            if (area.Bottom < cAMShapeTool.CurrentLocation.Bottom)
                            {
                                double targetLeft = cAMShapeTool.CurrentLocation.Left + step;
                                NestingHelper.MoveShapeToAbsoluteLocation(cAMShapeTool, targetLeft, area.Location.Y);
                            }
                            if (cAMShapeTool.CurrentLocation.Right.RoundToThreePrecision() <= sheetArea.Right.RoundToThreePrecision())
                            {
                                cAMShapeTool.UpdateMeasurementsAndLocation();
                                shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                                continue;
                            }
                            return UnitPoint.Empty;
                        }
                        i = -1;
                    }
                    else if (cAMShapeTool.CurrentLocation.Right.RoundToThreePrecision() > area.Right.RoundToThreePrecision() && !FitsInArea(area, cAMShapeTool, [.. ilist0]))
                    {
                        return UnitPoint.Empty;
                    }
                }
                if (step * 0.2 <= minimumStep)
                {
                    break;
                }
                UnitPoint unitPoint = new(cAMShapeTool.BoundingBox.Left - step, area.Top);
                NestingHelper.MoveShapeToAbsoluteLocation(cAMShapeTool, unitPoint.XWhole, unitPoint.YWhole);
                cAMShapeTool.UpdateMeasurementsAndLocation();
                step *= 0.2;
            }
            cAMShapeTool.UpdateMeasurementsAndLocation();
            UnitPoint otherUnitPoint = FindFreePosition(ilist0, cAMShapeTool);
            if (num < otherUnitPoint.XWhole)
            {
                num = otherUnitPoint.XWhole;
            }
            return new UnitPoint(num, otherUnitPoint.YWhole);
        }

        private protected void RecordUsedArea(ref Dictionary<int, RectangleF> lookup3, int placedCount, RectangleF rectangleF)
        {
            double num = halfShapeSpacing * 4.0;
            rectangleF.Inflate(num, num);
            lookup3[placedCount] = rectangleF;
        }

        private protected static double ScanStep(CloseShapeTool closeShape)
        {
            double num = closeShape.BoundingBox.Width * 0.2;
            if (num < 25.0)
            {
                num = closeShape.BoundingBox.Width;
            }
            else
            {
                if (num > closeShape.BoundingBox.Width)
                {
                    num = closeShape.BoundingBox.Width;
                }
                if (num > 100.0)
                {
                    num = 100.0;
                }
            }
            return num;
        }

        private protected void PrepareRotations(List<CAMShapeTool> camShapes)
        {
            camShapes.ForEach(camShape =>
            {
                camShape.RotateShape(0.0 - camShape.RotationAngle, camShape.BoundingBoxCenter);
                camShape.Rotation = 1;
                NestingHelper.MoveAndUpdateShape(ref camShape, new UnitPoint(0.0 - camShape.CurrentLocation.Left, 0.0 - camShape.CurrentLocation.Top));
            });
            double offsetBy = halfShapeSpacing * 2.0;
            shapeRotations.Clear();
            offsetRotations.Clear();
            foreach (CAMShapeTool item in camShapes)
            {
                CAMShapeTool camShape5 = ShapeOffsetHelper.OffsetCamShape((CAMShapeTool)item.Clone(), offsetBy, out bool _, allowInnerCountChange: true);
                List<CAMShapeTool> list = NestingHelper.CreateRotations(camShape5);
                list.ForEach(camShape6 =>
                {
                    NestingHelper.MoveShapeToAbsoluteLocation(camShape6, 0.0 - offsetBy, 0.0 - offsetBy);
                });
                offsetRotations.Add(list);
                List<CAMShapeTool> rotations = NestingHelper.CreateRotations((CAMShapeTool)item.Clone());
                rotations.ForEach(camShape7 =>
                {
                    NestingHelper.MoveAndUpdateShape(ref camShape7, new UnitPoint(0.0 - camShape7.CurrentLocation.Left, 0.0 - camShape7.CurrentLocation.Top));
                });
                shapeRotations.Add(rotations);
            }
        }

        private protected void ReadSheetMargins(CamCanvas camCanvas)
        {
            topMargin = camCanvas.ConfigurationSettings.SheetTopMargin;
            leftMargin = camCanvas.ConfigurationSettings.SheetLeftMargin;
            bottomMargin = camCanvas.ConfigurationSettings.SheetBottomMargin;
            rightMargin = camCanvas.ConfigurationSettings.SheetRightMargin;
            sheetOrigin = new UnitPoint(leftMargin, bottomMargin);
        }

        private protected void PrepareSheet(ICanvas canvas)
        {
            if (canvas is CamCanvas wPFCamCanvas)
            {
                ReadSheetMargins(wPFCamCanvas);
                usableHeight = wPFCamCanvas.ConfigurationSettings.SheetHeight - topMargin - bottomMargin;
                usableWidth = wPFCamCanvas.ConfigurationSettings.SheetWidth - leftMargin - rightMargin;
                halfShapeSpacing = wPFCamCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0;
                horizontalScanDistance = wPFCamCanvas.ConfigurationSettings.HorizontalScanDistance;
                verticalScanDistance = wPFCamCanvas.ConfigurationSettings.VerticalScanDistance;
                sheetArea = new RectangleF(0.0, 0.0, usableWidth, usableHeight);
                wPFCamCanvas.DataModel.DeleteAllObject();
            }
        }

        private protected bool TryPlaceInArea(List<CAMShapeTool> camShapes, CAMShapeTool camShape, int placedCount, RectangleF firstRectangleF, RectangleF secondRectangleF)
        {
            double mMScan = CommonConstants.MMScan;
            double mMScan2 = CommonConstants.MMScan;
            double right = firstRectangleF.Right;
            double bottom = firstRectangleF.Bottom;
            if (placedCount == -1)
            {
                placedCount = 0;
            }
            int num = placedCount;
            while (true)
            {
                if (num < camShapes.Count)
                {
                    CAMShapeTool cAMShapeTool = camShapes[num];
                    if (cAMShapeTool.CurrentLocation.IntersectsWith(camShape.CurrentLocation))
                    {
                        ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                        {
                            while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                            {
                                if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.IsInSide)
                                {
                                    shapeIntersectionResult.VerticalDistance = camShape.CurrentLocation.Height - (halfShapeSpacing * 2.0);
                                }
                                NestingHelper.MoveShapeToResolveIntersection(camShape, shapeIntersectionResult.VerticalDistance, mMScan2);
                                if (!(camShape.CurrentLocation.Top < firstRectangleF.Bottom) || !(camShape.CurrentLocation.Bottom < secondRectangleF.Bottom))
                                {
                                    double targetLeft = camShape.CurrentLocation.Left + mMScan;
                                    NestingHelper.MoveShapeToAbsoluteLocation(camShape, targetLeft, firstRectangleF.Location.Y);
                                }
                                if (!(camShape.CurrentLocation.Left > firstRectangleF.Right) && camShape.CurrentLocation.Right <= secondRectangleF.Right)
                                {
                                    shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                                    continue;
                                }
                                return false;
                            }
                            num = -1;
                        }
                        else if (!(camShape.CurrentLocation.Left <= right))
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                if (camShape.CurrentLocation.Top > bottom)
                {
                    return false;
                }
                if (!NestingHelper.IsShapeInsideSheet(ref secondRectangleF, camShape))
                {
                    return false;
                }
                UnitPoint unitPoint = FindFreePosition(camShapes, camShape);
                NestingHelper.MoveShapeToAbsoluteLocation(camShape, unitPoint.XWhole, unitPoint.YWhole);
                camShape.UpdateMeasurementsAndLocation();
                return true;
            }
            return false;
        }

        private protected List<CAMShapeTool> FillAreaWithCopies(CamCanvas camCanvas, CAMShapeTool camShape, RectangleF area, int possibleQuantity)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double offsetBy = (configuration.DistanceBetweenShapes / 2.0) + 0.0001;
            CAMShapeTool? cAMShapeTool = camShape.Offset(offsetBy, isInsideOffset: false, camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), canResolveLoops: false) as CAMShapeTool;
            double height = (cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).BoundingBox.Height;
            double width = cAMShapeTool.BoundingBox.Width;
            double num = Math.Floor(area.Height / height);
            double columnCount = Math.Floor(area.Width / width);
            double totalCount = num * columnCount;
            RectangleF rectangleF = new(area.Left, area.Top, columnCount * width, num * height);
            if (totalCount > possibleQuantity)
            {
                totalCount = possibleQuantity;
                columnCount = Math.Ceiling(totalCount / num);
                if (Convert.ToInt32(columnCount) == 1)
                {
                    num = possibleQuantity;
                }
                rectangleF = new RectangleF(area.Left, area.Top, columnCount * width, num * height);
            }
            CircleTool? circleTool = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[0] as CircleTool;
            UnitPoint centerPoint = (circleTool ?? throw new UnreachableException("circleTool has no value.")).CircleParam.CenterPoint;
            double angle = ConversionHelper.DegressToRadians(60.0);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(centerPoint, angle, circleTool.CircleParam.Radius * 2.0, roundToWhole: false);
            double deltaY = unitPoint.YWhole - centerPoint.YWhole;
            double deltaX = unitPoint.XWhole - centerPoint.XWhole;
            CAMShapeTool item = (CAMShapeTool)camShape.Clone();
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)camShape.Clone();
            cAMShapeTool2.Move(new UnitPoint(deltaX, deltaY));
            List<CAMShapeTool> list = [item, cAMShapeTool2];
            List<CAMShapeTool> camShapes = list;
            NestingHelper.MoveShapesToZeroLocation(camShapes);
            _ = ArrangeSetWithFallback(camShapes, possibleQuantity, sheetArea, camCanvas, out SizeF sizeF);
            double pairColumnCount = Math.Floor(area.Width / sizeF.Width);
            double pairRowCount = Math.Floor(area.Height / sizeF.Height);
            double pairTotalCount = pairColumnCount * pairRowCount * 2.0;
            RectangleF pairBounds = new(area.Left, area.Top, pairColumnCount * sizeF.Width, pairRowCount * sizeF.Height);
            if (pairTotalCount > possibleQuantity)
            {
                pairTotalCount = possibleQuantity;
                pairColumnCount = Math.Ceiling(pairTotalCount / (pairRowCount * 2.0));
                if (Convert.ToInt32(pairColumnCount) == 1)
                {
                    pairRowCount = Math.Floor(possibleQuantity / 2.0);
                }
                pairBounds = new RectangleF(area.Left, area.Top, pairColumnCount * sizeF.Width, pairRowCount * sizeF.Height);
            }
            if ((totalCount == possibleQuantity && rectangleF.Area() < pairBounds.Area()) || pairTotalCount < totalCount)
            {
                camShapes.Clear();
                camShapes.Add(camShape);
            }
            return camShapes;
        }

        // Places the parts of one group on the current sheet.
        private protected void PlaceGroup(int i, List<NestingShapeGroup> nestingShapeGroups, ref CamCanvas camCanvas, ref List<CAMShapeTool> firstCamShapes,
            ref List<CAMShapeTool> secondCamShapes, ref SizeF sizeF, double num, ref Dictionary<int, RectangleF> lookup3)
        {
            ThrowIfCancelledOn(camCanvas);
            completeSets.Clear();
            incompleteSets.Clear();
            currentStrips.Clear();
            bool hasNoEarlierGroup = true;
            NestingShapeGroup nextGroup = nestingShapeGroups[i];
            placedGroups.Add(nextGroup);
            UpdatePossibleQuantity(firstCamShapes, nextGroup);
            if (nextGroup.PossibleQuantity == 0)
            {
                return;
            }
            List<CAMShapeTool> shapes = [];
            nextGroup.Shapes.ForEach(camShape =>
            {
                shapes.Add((CAMShapeTool)camShape.Clone());
            });
            if (camCanvas.ActiveWithInformerDrawingObjectsCount == 0)
            {
                int possibleQuantity = nextGroup.PossibleQuantity;
                shapes = [.. nextGroup.Shapes];
                sizeF = nextGroup.ArrayOffset;
                if (shapes.Count == 0)
                {
                    secondCamShapes = UnplacedShapes(firstCamShapes);
                    return;
                }
                if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                {
                    shapes = FillAreaWithCopies(camCanvas, shapes[0], sheetArea, possibleQuantity);
                }
                shapes = ArrangeSetWithFallback(shapes, nextGroup.PossibleQuantity, sheetArea, camCanvas, out sizeF);
                NestRemainderArea(sizeF.Height, sizeF.Width, shapes, camCanvas, ref possibleQuantity);
                hasNoEarlierGroup = false;
                ConsumeGroupByShapeId(possibleQuantity, nextGroup, ref firstCamShapes);
                camCanvas.DoInvalidate();
                nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - possibleQuantity;
                if (nextGroup.PossibleQuantity <= 0)
                {
                    secondCamShapes = UnplacedShapes(firstCamShapes);
                }
                lookup3[i] = RectangleF.Null;
            }
            if (nextGroup.PossibleQuantity > 0 && hasNoEarlierGroup)
            {
                int possibleQuantity2 = nextGroup.PossibleQuantity;
                PlaceRepeatedGroup(ref nextGroup, camCanvas, ref possibleQuantity2);
                camCanvas.DoInvalidate();
                ConsumeGroupByShapeId(possibleQuantity2, nextGroup, ref firstCamShapes);
                nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - possibleQuantity2;
            }
            if (nextGroup.PossibleQuantity > 0 && hasNoEarlierGroup)
            {
                RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(placedShapes);
                RecordUsedArea(ref lookup3, i, boundingRectangleCached);
                double remainingLeft = boundingRectangleCached.Right + num;
                RectangleF rectangleF = new(remainingLeft, sheetArea.Top, sheetArea.Right - remainingLeft, sheetArea.Height);
                int possibleQuantity3 = nextGroup.PossibleQuantity;
                if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                {
                    shapes = FillAreaWithCopies(camCanvas, shapes[0], rectangleF, possibleQuantity3);
                }
                shapes = ArrangeSetWithFallback(shapes, possibleQuantity3, rectangleF, camCanvas, out sizeF);
                _ = camCanvas.DataModel.ActiveDrawingObjects.Count;
                if (!TryAddStrip(ref camCanvas, ref shapes, ref possibleQuantity3, rectangleF, sizeF))
                {
                    secondCamShapes = UnplacedShapes(firstCamShapes);
                }
                ConsumeGroupByShapeId(possibleQuantity3, nextGroup, ref firstCamShapes);
                nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - possibleQuantity3;
                camCanvas.DoInvalidate();
            }
            FillLastPartGaps(camCanvas, ref firstCamShapes);
            camCanvas.DoInvalidate();
            secondCamShapes = UnplacedShapes(firstCamShapes);
            List<CAMShapeTool> list = [.. firstCamShapes];
            FillStripGaps(camCanvas, list, sizeF.Height, sizeF.Width);
            firstCamShapes = list;
            secondCamShapes = UnplacedShapes(firstCamShapes);
            if (currentStrips.Count > 0)
            {
                usedStrips.AddRange(currentStrips);
            }
        }

        private List<CAMShapeTool> UnplacedShapes(IEnumerable<CAMShapeTool> available)
        {
            List<CAMShapeTool> unplaced = UniqueShapesAtOrigin(available);
            _ = unplaced.RemoveAll(shape => placedGroups.Any(placed => placed.Shapes[0].Id == shape.Id));
            return unplaced;
        }

        /// <summary>Repeats the set in columns of <paramref name="sizeWidth"/> until the sheet or the quantity runs out.</summary>
        private protected virtual void NestRemainderArea(double sizeHeight, double sizeWidth, IEnumerable<CAMShapeTool> available, CamCanvas camCanvas, ref int placedCount)
        {
            int currentSheetReplicateCount = camCanvas.CurrentSheetReplicateCount;
            if (currentSheetReplicateCount > placedCount)
            {
                return;
            }
            NestingHelper.MoveShapesToZeroLocation(available);
            List<CAMShapeTool> set = [.. available
                .OrderBy(shape => shape.BoundingBox.Left.Round())
                .ThenBy(shape => shape.BoundingBox.Top.Round())
                .ThenBy(shape => shape.BoundingBox.Right.Round())
                .ThenBy(shape => shape.BoundingBox.Bottom.Round())];
            double columns = Math.Ceiling(sheetArea.Width / sizeWidth);
            for (int column = 0; column < columns; column++)
            {
                NestingStrip strip = new();
                for (int row = 0; ; row++)
                {
                    UnitPoint offSet = new(sizeWidth * column, sizeHeight * row);
                    int placedBefore = placedShapes.Count;
                    List<CAMShapeTool> added = [];
                    NestingCell cell = new();
                    foreach (CAMShapeTool shape in set)
                    {
                        if (shape.Clone() is not CAMShapeTool copy)
                        {
                            continue;
                        }
                        copy.Move(offSet);
                        copy.UpdateMeasurementsAndLocation();
                        if (sheetArea.Height.LessThanInPrecision(copy.CurrentLocation.Bottom, 3) || sheetArea.Right.LessThanInPrecision(copy.CurrentLocation.Right, 3))
                        {
                            continue;
                        }
                        AddToSheet(camCanvas, copy);
                        RememberPlaced(copy);
                        placedCount -= currentSheetReplicateCount;
                        added.Add(copy);
                        cell.Add(copy);
                        if (placedCount < currentSheetReplicateCount)
                        {
                            SortSetByCompleteness(added, set.Count);
                            strip.Add(cell);
                            currentStrips.Add(strip);
                            return;
                        }
                    }
                    SortSetByCompleteness(added, set.Count);
                    if (cell.Shapes.Count > 0)
                    {
                        strip.Add(cell);
                    }
                    if (placedBefore == placedShapes.Count)
                    {
                        break;
                    }
                }
                if (strip.Cells.Count > 0)
                {
                    currentStrips.Add(strip);
                }
            }
        }

        private protected class NestingStrip
        {
            private RectangleF rectangleF;

            public RectangleF Area
            {
                get => rectangleF;
                set => rectangleF = value;
            }

            public List<NestingCell> Cells { get; set; } = [];

            public void AddCells(List<NestingCell> nestingCells)
            {
                nestingCells.ForEach(Add);
            }

            public void Add(NestingCell cell)
            {
                Cells.Add(cell);
                Area = (Cells.Count == 1) ? cell.Bounds : RectangleF.Union(Area, cell.Bounds);
            }
        }

        private protected class NestingCell
        {
            private RectangleF rectangleF;

            public RectangleF Bounds
            {
                get => rectangleF;
                set => rectangleF = value;
            }

            public List<CAMShapeTool> Shapes { get; set; } = [];

            public void AddShapes(List<CAMShapeTool> camShapes)
            {
                camShapes.ForEach(Add);
            }

            public void Add(CAMShapeTool camShape)
            {
                Shapes.Add(camShape);
                Bounds = (Shapes.Count == 1) ? camShape.BoundingBox : RectangleF.Union(Bounds, camShape.BoundingBox);
            }
        }

        private protected readonly List<NestingStrip> usedStrips = [];

        private protected readonly List<NestingStrip> currentStrips = [];

        /// <summary>
        /// Picks the shapes of the finished sheet that are still needed and returns the copies the next sheet starts with,
        /// together with their strips and gap fills. They are taken out of <paramref name="lstCloseShapes"/>.
        /// </summary>
        private protected List<CAMShapeTool> SeedNextSheet(CamCanvas camCanvas, List<NestingShapeGroup> nestingShapeGroups, ref List<CAMShapeTool> lstCloseShapes, out List<NestingStrip> nestingStrips, out List<CAMShapeTool> gapFills)
        {
            List<CAMShapeTool> remaining = [.. lstCloseShapes];
            List<CAMShapeTool> seeded = [];
            nestingStrips = [];
            gapFills = [];
            placedGroups.Clear();
            List<CAMShapeTool> sheetShapes = UniqueShapes([.. camCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()]);
            sheetShapes = [.. sheetShapes.Select(shape => (CAMShapeTool)shape.Clone())];
            sheetShapes.ForEach(shape =>
            {
                shape.RotateShape(shape.RotationAngle, shape.BoundingBoxCenter);
            });
            sheetShapes = UniqueShapes(sheetShapes);
            List<CAMShapeTool> ordered = [];
            foreach (NestingShapeGroup nestingShapeGroup in nestingShapeGroups)
            {
                CAMShapeTool first = nestingShapeGroup.Shapes[0];
                int index = sheetShapes.FindIndex(shape => shape.Id == first.Id);
                if (index != -1)
                {
                    ordered.Add(sheetShapes[index]);
                }
            }
            for (int i = 0; i < ordered.Count; i++)
            {
                CAMShapeTool part = ordered[i];
                int available = remaining.Count(shape => shape.Id == part.Id);
                if (available == 0)
                {
                    break;
                }
                bool exhausted = false;
                bool addedAny = false;
                int gapFillCount = gapFillShapes.Count(shape => shape.Id == part.Id);
                if (gapFillCount > available)
                {
                    gapFillCount = available;
                    exhausted = true;
                }
                if (gapFillCount > 0 && i > 0)
                {
                    addedAny = true;
                    List<CAMShapeTool> gapClones = [.. gapFillShapes.Where(shape => shape.Id == part.Id).Take(gapFillCount).Select(shape => (CAMShapeTool)shape.Clone())];
                    gapFills.AddRange(gapClones);
                    seeded.AddRange(gapClones);
                    List<CAMShapeTool> samePart = [.. remaining.Where(shape => shape.Id == part.Id)];
                    _ = remaining.RemoveAll(shape => shape.Id == part.Id);
                    samePart.RemoveRange(0, gapFillCount);
                    remaining.AddRange(samePart);
                    if (exhausted)
                    {
                        break;
                    }
                    available -= gapFillCount;
                }
                foreach (NestingStrip strip in usedStrips.Where(strip => strip.Cells[0].Shapes[0].Id == part.Id).ToList())
                {
                    NestingStrip copiedStrip = new();
                    foreach (NestingCell cell in strip.Cells)
                    {
                        NestingCell copiedCell = new();
                        for (int j = 0; j < cell.Shapes.Count; j++)
                        {
                            CAMShapeTool cellShape = cell.Shapes[j];
                            if (!remaining.Any(shape => shape.Id == cellShape.Id))
                            {
                                break;
                            }
                            addedAny = true;
                            copiedCell.Add((CAMShapeTool)cellShape.Clone());
                            _ = remaining.Remove(remaining.First(shape => shape.Id == cellShape.Id));
                            seeded.Add((CAMShapeTool)cellShape.Clone());
                            if (cellShape.Id == part.Id)
                            {
                                available--;
                            }
                            if (available == 0 && j < cell.Shapes.Count - 1 && cell.Shapes[j + 1].Id == part.Id)
                            {
                                exhausted = true;
                                break;
                            }
                        }
                        if (copiedCell.Shapes.Count > 0)
                        {
                            copiedStrip.Add(copiedCell);
                        }
                        if (!exhausted)
                        {
                            exhausted = available == 0;
                        }
                        if (exhausted)
                        {
                            break;
                        }
                    }
                    if (copiedStrip.Cells.Count > 0)
                    {
                        nestingStrips.Add(copiedStrip);
                    }
                    if (exhausted)
                    {
                        break;
                    }
                }
                if (addedAny)
                {
                    FillRemainingPartGaps(camCanvas, seeded, part, remaining);
                }
                placedGroups.Add(remainingGroups.First(nestingShapeGroup => nestingShapeGroup.Shapes[0].Id == part.Id));
                if (exhausted)
                {
                    break;
                }
            }
            lstCloseShapes = remaining;
            return seeded;
        }

        private protected bool TryAddStrip(ref CamCanvas camCanvas, ref List<CAMShapeTool> shapes, ref int possibleQuantity, RectangleF area, SizeF sizeF)
        {
            if (shapes.Count == 0)
            {
                return false;
            }
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(shapes);
            UnitPoint offSet = new(area.Left - boundingRectangleLight.Left, area.Top - boundingRectangleLight.Top);
            foreach (CAMShapeTool item in shapes)
            {
                item.Move(offSet);
                item.DistanceOffset = new UnitPoint(0.0, 0.0);
                item.UpdateMeasurements();
            }
            RectangleF rectangleF = default;
            List<CAMShapeTool> list = [.. from camShape2 in shapes
                                       orderby camShape2.CenterOfGravityPoint.XWhole, camShape2.CenterOfGravityPoint.YWhole
                                       select camShape2];
            double width = sizeF.Width;
            double height = sizeF.Height;
            _ = Math.Floor(area.Width / width);
            int currentSheetReplicateCount = camCanvas.CurrentSheetReplicateCount;
            if (possibleQuantity < currentSheetReplicateCount)
            {
                return false;
            }
            int num = 0;
            int columnIndex = -1;
            bool flag;
            do
            {
                columnIndex++;
                int rowIndex = 0;
                RectangleF unionBounds = default;
                NestingStrip @class = new();
                if (columnIndex == 0)
                {
                    num = camCanvas.DataModel.ActiveDrawingObjects.Count;
                }
                flag = false;
                while (true)
                {
                    ThrowIfCancelledOn(camCanvas);
                    UnitPoint offSet2 = new(width * columnIndex, height * rowIndex);
                    int count = placedShapes.Count;
                    List<CAMShapeTool> camShapes = [];
                    NestingCell class2 = new();
                    for (int index = 0; index < list.Count; index++)
                    {
                        CAMShapeTool cAMShapeTool = list[index];
                        if (cAMShapeTool.Clone() is not CAMShapeTool shape)
                        {
                            continue;
                        }
                        shape.Move(offSet2);
                        shape.UpdateMeasurementsAndLocation();
                        if (index == 0 && possibleQuantity == 1 && @class.Cells.Count > 0 && list.Count > 1)
                        {
                            RectangleF bounds = @class.Cells.Last().Bounds;
                            RectangleF boundingBox = shape.BoundingBox;
                            NestingHelper.MoveShapeToAbsoluteLocation(shape, bounds.Left, bounds.Bottom + (halfShapeSpacing * 2.0));
                            List<CAMShapeTool> source = placedShapes;
                            if (source.Any(camShape => ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), shape.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect))
                            {
                                NestingHelper.MoveShapeToAbsoluteLocation(shape, boundingBox.Left, boundingBox.Top);
                            }
                        }
                        if (area.Bottom < shape.CurrentLocation.Bottom)
                        {
                            continue;
                        }
                        if (area.Right < shape.CurrentLocation.Right)
                        {
                            flag = true;
                            continue;
                        }
                        AddToSheet(camCanvas, shape);
                        RememberPlaced(shape);
                        if (possibleQuantity >= currentSheetReplicateCount)
                        {
                            possibleQuantity -= currentSheetReplicateCount;
                        }
                        else
                        {
                            possibleQuantity = 0;
                        }
                        unionBounds = (!(unionBounds == rectangleF)) ? RectangleF.Union(unionBounds, shape.CurrentLocation) : shape.CurrentLocation;
                        camShapes.Add(shape);
                        class2.Add(shape);
                        if (possibleQuantity >= currentSheetReplicateCount)
                        {
                            continue;
                        }
                        if (columnIndex == 0 && camCanvas.DataModel.ActiveDrawingObjects.Count > num)
                        {
                            List<CAMShapeTool> firstCamShapes = [.. camCanvas.DataModel.ActiveDrawingObjects.Skip(num).Cast<CAMShapeTool>()];
                            List<CAMShapeTool> secondCamShapes = [.. camCanvas.DataModel.ActiveDrawingObjects.Take(num).Cast<CAMShapeTool>()];
                            secondCamShapes.AddRange(camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList());
                            _ = StackOffset(firstCamShapes, secondCamShapes, halfShapeSpacing * 2.0);
                        }
                        SortSetByCompleteness(camShapes, list.Count);
                        @class.Add(class2);
                        currentStrips.Add(@class);
                        return true;
                    }
                    SortSetByCompleteness(camShapes, list.Count);
                    if (class2.Shapes.Count > 0)
                    {
                        @class.Add(class2);
                    }
                    if (count == placedShapes.Count)
                    {
                        break;
                    }
                    rowIndex++;
                }
                if (columnIndex == 0 && camCanvas.DataModel.ActiveDrawingObjects.Count > num)
                {
                    List<CAMShapeTool> otherFirstCamShapes = [.. camCanvas.DataModel.ActiveDrawingObjects.Skip(num).Cast<CAMShapeTool>()];
                    List<CAMShapeTool> otherSecondCamShapes = [.. camCanvas.DataModel.ActiveDrawingObjects.Take(num).Cast<CAMShapeTool>()];
                    otherSecondCamShapes.AddRange(camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList());
                    UnitPoint unitPoint = StackOffset(otherFirstCamShapes, otherSecondCamShapes, halfShapeSpacing * 2.0);
                    if (!unitPoint.IsEmpty)
                    {
                        list.ForEach(camShape5 =>
                        {
                            camShape5.Move(unitPoint);
                            camShape5.UpdateMeasurementsAndLocation();
                        });
                    }
                }
                if (@class.Cells.Count > 0)
                {
                    currentStrips.Add(@class);
                }
            }
            while (!flag);
            return true;
        }

        private UnitPoint StackOffset(List<CAMShapeTool> firstCamShapes, List<CAMShapeTool> secondCamShapes, double sizeHeight)
        {
            if (firstCamShapes.Count == 0)
            {
                return UnitPoint.Empty;
            }
            List<CloseShapeTool> list = [];
            for (int i = 0; i < firstCamShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = firstCamShapes[i];
                CAMShapeTool cAMShapeTool2 = RotatedCopy(cAMShapeTool);
                CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer();
                UnitPoint offSet = cAMShapeTool.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(closedShapeOuterLayer.BoundingBox);
                closedShapeOuterLayer.Move(offSet);
                closedShapeOuterLayer.UpdateMeasurementsAndLocation();
                list.Add(closedShapeOuterLayer);
            }
            double num = ScanStep(list[0]);
            double accumulatedOffset = 0.0;
            RectangleF rectangleF = sheetArea;
            rectangleF.Inflate(sizeHeight * 2.0, sizeHeight * 2.0);
            while (num > 0.001)
            {
                bool flag = true;
                for (int j = 0; j < list.Count; j++)
                {
                    CloseShapeTool closeShapeTool = list[j];
                    closeShapeTool.Move(new UnitPoint(0.0 - num, 0.0));
                    closeShapeTool.UpdateMeasurementsAndLocation();
                    if (rectangleF.ContainsIn4Precision(closeShapeTool.BoundingBox))
                    {
                        for (int k = 0; k < secondCamShapes.Count; k++)
                        {
                            ThrowIfCancelled();
                            CAMShapeTool cAMShapeTool3 = secondCamShapes[k];
                            ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer(), closeShapeTool);
                            if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                            {
                                flag = false;
                                break;
                            }
                        }
                    }
                    else
                    {
                        flag = false;
                    }
                    if (!flag)
                    {
                        for (int l = 0; l < j + 1; l++)
                        {
                            ThrowIfCancelled();
                            CloseShapeTool closeShape = list[l];
                            closeShape.Move(new UnitPoint(num, 0.0));
                            closeShape.UpdateMeasurementsAndLocation();
                        }
                        num /= 2.0;
                        break;
                    }
                }
                if (flag)
                {
                    accumulatedOffset += num;
                }
            }
            UnitPoint unitPoint = new(0.0 - accumulatedOffset, 0.0);
            if (accumulatedOffset > 0.001)
            {
                for (int m = 0; m < firstCamShapes.Count; m++)
                {
                    CAMShapeTool cAMShapeTool4 = firstCamShapes[m];
                    cAMShapeTool4.Move(unitPoint);
                    cAMShapeTool4.UpdateMeasurementsAndLocation();
                }
            }
            return unitPoint;
        }

        private protected CAMShapeTool RotatedCopy(CAMShapeTool camShape)
        {
            return (CAMShapeTool)(offsetRotations.Find(camShapes => camShapes.First().Id == camShape.Id) ?? throw new UnreachableException("The shape has no rotations.")).First(cAMShapeTool => cAMShapeTool.Rotation == camShape.Rotation).Clone();
        }

        private protected void PlaceRepeatedGroup(ref NestingShapeGroup nestingShapeGroup, CamCanvas camCanvas, ref int possibleQuantity)
        {
            double spacing = halfShapeSpacing * 2.0;
            int currentSheetReplicateCount = camCanvas.CurrentSheetReplicateCount;
            if (currentSheetReplicateCount > possibleQuantity)
            {
                return;
            }
            List<CAMShapeTool> list = [];
            nestingShapeGroup.Shapes.ForEach(list.Add);
            List<CAMShapeTool> camShapes = [];
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list[i];
                CAMShapeTool cAMShapeTool2 = RotatedCopy(cAMShapeTool);
                cAMShapeTool2.Move(cAMShapeTool.BoundingBoxCenter - cAMShapeTool2.BoundingBoxCenter);
                cAMShapeTool2.UpdateMeasurements();
                camShapes.Add(cAMShapeTool2);
            }
            CAMShapeTool camShape5 = (CAMShapeTool)camShapes.First().Clone();
            List<CAMShapeTool> otherCamShapes = [];
            List<CAMShapeTool> source = CloneNestingRotations(camShape5);
            NestingHelper.FilterRotations(ref source, this.sheetArea);
            List<CAMShapeTool> thirdCamShapes = [.. source];
            possibleQuantity = nestingShapeGroup.PossibleQuantity;
            otherCamShapes = [];
            bool flag = true;
            _ = new CAMShapeTool();
            thirdCamShapes.ForEach(camShape =>
            {
                NestingHelper.MoveShapeToAbsoluteLocation(camShape, 0.0 - spacing, 0.0 - spacing);
            });
            RectangleF rectangleF = default;
            while (flag)
            {
                List<CAMShapeTool> fourthCamShapes = [];
                for (int num = 0; num < thirdCamShapes.Count; num++)
                {
                    ThrowIfCancelledOn(camCanvas);
                    CAMShapeTool otherCamShape = thirdCamShapes[num];
                    if (!TryPlaceShape(placedShapes, otherCamShape, 0))
                    {
                        thirdCamShapes.RemoveAt(num);
                        num--;
                    }
                    else
                    {
                        NestingHelper.MoveAndUpdateShape(ref otherCamShape, otherCamShape.DistanceOffset);
                        fourthCamShapes.Add(otherCamShape);
                    }
                }
                if (!(flag = fourthCamShapes.Count > 0))
                {
                    continue;
                }
                CAMShapeTool cAMShapeTool3 = (CAMShapeTool)fourthCamShapes.OrderBy(part => part.CenterOfGravityPoint.XWhole)
                    .ThenBy(part => part.CenterOfGravityPoint.YWhole).First().Clone();
                List<CAMShapeTool> camShapes4 = [];
                camShapes.ForEach(cAMShapeTool12 =>
                {
                    camShapes4.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                List<CAMShapeTool> camShapes5 = [];
                list.ForEach(cAMShapeTool12 =>
                {
                    camShapes5.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                int rotation = cAMShapeTool3.Rotation - camShapes4[0].Rotation;
                int rotationCount = RotationsAllowed();
                if (rotation < 0)
                {
                    rotation = rotationCount + rotation;
                }
                if (rotation != 0)
                {
                    RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(camShapes);
                    UnitPoint referencePoint = new(boundingRectangleLightCached.Left + (boundingRectangleLightCached.Width / 2.0), boundingRectangleLightCached.Top + (boundingRectangleLightCached.Height / 2.0));
                    int angleStep = RotationAngleStep();
                    for (int index = 0; index < camShapes4.Count; index++)
                    {
                        CAMShapeTool cAMShapeTool4 = camShapes4[index];
                        cAMShapeTool4.RotateShape(rotation * angleStep, referencePoint);
                        cAMShapeTool4.Rotation += rotation;
                        if (cAMShapeTool4.Rotation > rotationCount)
                        {
                            cAMShapeTool4.Rotation -= rotationCount;
                        }
                        CAMShapeTool cAMShapeTool5 = camShapes5[index];
                        cAMShapeTool5.RotateShape(rotation * angleStep, referencePoint);
                        cAMShapeTool5.Rotation += rotation;
                        if (cAMShapeTool5.Rotation > rotationCount)
                        {
                            cAMShapeTool5.Rotation -= rotationCount;
                        }
                    }
                }
                CAMShapeTool cAMShapeTool6 = camShapes4.First();
                UnitPoint offSet = new(cAMShapeTool3.CurrentLocation.Left - cAMShapeTool6.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - cAMShapeTool6.CurrentLocation.Top);
                for (int shapeIndex = 0; shapeIndex < camShapes4.Count; shapeIndex++)
                {
                    CAMShapeTool cAMShapeTool7 = camShapes4[shapeIndex];
                    cAMShapeTool7.Move(offSet);
                    cAMShapeTool7.UpdateMeasurements();
                    CAMShapeTool cAMShapeTool8 = camShapes5[shapeIndex];
                    cAMShapeTool8.Move(cAMShapeTool7.BoundingBoxCenter - cAMShapeTool8.BoundingBoxCenter);
                    cAMShapeTool8.UpdateMeasurements();
                }
                List<CAMShapeTool> camShapes6 = [];
                RectangleLight boundingRectangleLightCached2 = RectangleHelper.GetBoundingRectangleLightCached(placedShapes);
                double remainingLeft = (boundingRectangleLightCached2.Left == leftMargin) ? 0.0 : boundingRectangleLightCached2.Left;
                double remainingWidth = Math.Min(boundingRectangleLightCached2.Right, this.sheetArea.Right);
                remainingWidth = RectangleHelper.GetBoundingRectangle(camShapes4).Width;
                ref RectangleF reference = ref rectangleF;
                reference = new RectangleF(remainingLeft, boundingRectangleLightCached2.Bottom + spacing, remainingWidth + halfShapeSpacing, this.sheetArea.Bottom - boundingRectangleLightCached2.Bottom - bottomMargin - topMargin);
                for (int copyIndex = 0; copyIndex < camShapes4.Count; copyIndex++)
                {
                    CAMShapeTool cAMShapeTool9 = camShapes4[copyIndex];
                    CAMShapeTool thirdCamShape = camShapes5[copyIndex];
                    if (!rectangleF.Contains(thirdCamShape.CurrentLocation))
                    {
                        continue;
                    }
                    bool hasCollision = false;
                    for (int placedIndex = 0; placedIndex < placedShapes.Count; placedIndex++)
                    {
                        CAMShapeTool cAMShapeTool10 = placedShapes[placedIndex];
                        ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool10.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool9.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            hasCollision = true;
                            break;
                        }
                    }
                    if (!hasCollision)
                    {
                        otherCamShapes.Add(cAMShapeTool9);
                        NestingHelper.MoveAndUpdateShape(ref thirdCamShape, thirdCamShape.DistanceOffset);
                        camShapes6.Add(thirdCamShape);
                    }
                }
                if (camShapes6.Count == 0)
                {
                    CAMShapeTool cAMShapeTool11 = CloneRotation(cAMShapeTool3);
                    cAMShapeTool11.Move(cAMShapeTool3.BoundingBoxCenter - cAMShapeTool11.BoundingBoxCenter);
                    cAMShapeTool11.UpdateMeasurements();
                    AddToSheet(camCanvas, cAMShapeTool11);
                    RememberPlaced(cAMShapeTool11);
                    gapFillShapes.Add(cAMShapeTool11);
                    possibleQuantity -= currentSheetReplicateCount;
                    if (possibleQuantity >= currentSheetReplicateCount)
                    {
                        otherCamShapes.Add(cAMShapeTool3);
                        continue;
                    }
                    break;
                }
                RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(camShapes6);
                bool hasRoomForMore = rectangleF.Height > boundingRectangle.Height * 2.0 && rectangleF.Width > boundingRectangle.Width;
                if (hasRoomForMore)
                {
                    _ = Parallel.ForEach(placedShapes, (cAMShapeTool12, parallelLoopState) =>
                    {
                        if (rectangleF.IntersectsWith(cAMShapeTool12.CurrentLocation))
                        {
                            hasRoomForMore = false;
                            parallelLoopState.Stop();
                        }
                    });
                    if (hasRoomForMore)
                    {
                        camShapes6 = ArrangeSetWithFallback(camShapes6, possibleQuantity, rectangleF, camCanvas, out SizeF sizeF);
                        int requestedQuantity = possibleQuantity;
                        if (TryAddStrip(ref camCanvas, ref camShapes6, ref possibleQuantity, rectangleF, sizeF))
                        {
                            if (possibleQuantity <= 0 || requestedQuantity == possibleQuantity)
                            {
                                break;
                            }
                            continue;
                        }
                        hasRoomForMore = false;
                    }
                }
                if (hasRoomForMore)
                {
                    continue;
                }
                foreach (CAMShapeTool item in camShapes6)
                {
                    AddToSheet(camCanvas, item);
                    RememberPlaced(item);
                    gapFillShapes.Add(item);
                    if (possibleQuantity >= currentSheetReplicateCount)
                    {
                        possibleQuantity -= currentSheetReplicateCount;
                    }
                    else
                    {
                        possibleQuantity = 0;
                    }
                    if (possibleQuantity < currentSheetReplicateCount)
                    {
                        break;
                    }
                }
                if (possibleQuantity >= currentSheetReplicateCount)
                {
                    continue;
                }
                break;
            }
        }

        private protected void PlaceRepeatedGroupInArea(ref NestingShapeGroup nestingShapeGroup, CamCanvas camCanvas, ref int possibleQuantity, RectangleF rectangleF)
        {
            double num = halfShapeSpacing * 2.0;
            int currentSheetReplicateCount = camCanvas.CurrentSheetReplicateCount;
            if (currentSheetReplicateCount > possibleQuantity)
            {
                return;
            }
            List<CAMShapeTool> list = [];
            nestingShapeGroup.Shapes.ForEach(list.Add);
            List<CAMShapeTool> camShapes = [];
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list[i];
                CAMShapeTool cAMShapeTool2 = RotatedCopy(cAMShapeTool);
                cAMShapeTool2.Move(cAMShapeTool.BoundingBoxCenter - cAMShapeTool2.BoundingBoxCenter);
                cAMShapeTool2.UpdateMeasurements();
                camShapes.Add(cAMShapeTool2);
            }
            CAMShapeTool camShape5 = (CAMShapeTool)camShapes.First().Clone();
            List<CAMShapeTool> otherCamShapes = [];
            List<CAMShapeTool> source = CloneNestingRotations(camShape5);
            NestingHelper.FilterRotations(ref source, sheetArea);
            List<CAMShapeTool> thirdCamShapes = [.. source];
            possibleQuantity = nestingShapeGroup.PossibleQuantity;
            otherCamShapes = [];
            bool flag = true;
            CAMShapeTool camShape = new();
            CAMShapeTool[] array = new CAMShapeTool[thirdCamShapes.Count];
            RectangleF otherRectangleF = default;
            while (flag)
            {
                List<CAMShapeTool> fourthCamShapes = [];
                for (int j = 0; j < thirdCamShapes.Count; j++)
                {
                    ThrowIfCancelledOn(camCanvas);
                    CAMShapeTool otherCamShape = (CAMShapeTool)thirdCamShapes[j].Clone();
                    if (otherCamShapes.Count == 0)
                    {
                        if (rectangleF == RectangleF.Null)
                        {
                            NestingHelper.MoveShapeToAbsoluteLocation(otherCamShape, 0.0 - num, 0.0 - num);
                        }
                        else
                        {
                            NestingHelper.MoveShapeToAbsoluteLocation(otherCamShape, rectangleF.Right, rectangleF.Top);
                        }
                    }
                    else if (array[j] != null)
                    {
                        NestingHelper.MoveShapeTo(ref otherCamShape, ref array[j]);
                    }
                    else
                    {
                        NestingHelper.MoveShapeTo(ref otherCamShape, ref camShape);
                    }
                    NestingHelper.MoveAndUpdateShape(ref otherCamShape, otherCamShape.DistanceOffset);
                    if (!TryPlaceShape(placedShapes, otherCamShape, 0))
                    {
                        array[j] = otherCamShape;
                        continue;
                    }
                    NestingHelper.MoveAndUpdateShape(ref otherCamShape, otherCamShape.DistanceOffset);
                    fourthCamShapes.Add(otherCamShape);
                    array[j] = otherCamShape;
                }
                if (!(flag = fourthCamShapes.Count > 0))
                {
                    continue;
                }
                CAMShapeTool cAMShapeTool3 = (from cAMShapeTool12 in fourthCamShapes
                                              orderby cAMShapeTool12.CenterOfGravityPoint.XWhole, cAMShapeTool12.CenterOfGravityPoint.YWhole
                                              select cAMShapeTool12).First();
                camShape = cAMShapeTool3;
                List<CAMShapeTool> camShapes4 = [];
                camShapes.ForEach(cAMShapeTool12 =>
                {
                    camShapes4.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                List<CAMShapeTool> camShapes5 = [];
                list.ForEach(cAMShapeTool12 =>
                {
                    camShapes5.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                int rotation = RotationsAllowed();
                int rotationDelta = cAMShapeTool3.Rotation - camShapes4[0].Rotation;
                if (rotationDelta < 0)
                {
                    rotationDelta = rotation + rotationDelta;
                }
                if (rotationDelta != 0)
                {
                    RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(camShapes);
                    UnitPoint referencePoint = new(boundingRectangleLightCached.Left + (boundingRectangleLightCached.Width / 2.0), boundingRectangleLightCached.Top + (boundingRectangleLightCached.Height / 2.0));
                    for (int index = 0; index < camShapes4.Count; index++)
                    {
                        int angleStep = RotationAngleStep();
                        CAMShapeTool cAMShapeTool4 = camShapes4[index];
                        cAMShapeTool4.RotateShape(rotationDelta * angleStep, referencePoint);
                        cAMShapeTool4.Rotation += rotationDelta;
                        if (cAMShapeTool4.Rotation > rotation)
                        {
                            cAMShapeTool4.Rotation -= rotation;
                        }
                        CAMShapeTool cAMShapeTool5 = camShapes5[index];
                        cAMShapeTool5.RotateShape(rotationDelta * angleStep, referencePoint);
                        cAMShapeTool5.Rotation += rotationDelta;
                        if (cAMShapeTool5.Rotation > rotation)
                        {
                            cAMShapeTool5.Rotation -= rotation;
                        }
                    }
                }
                CAMShapeTool cAMShapeTool6 = camShapes4.First();
                UnitPoint offSet = new(cAMShapeTool3.CurrentLocation.Left - cAMShapeTool6.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - cAMShapeTool6.CurrentLocation.Top);
                for (int shapeIndex = 0; shapeIndex < camShapes4.Count; shapeIndex++)
                {
                    CAMShapeTool cAMShapeTool7 = camShapes4[shapeIndex];
                    cAMShapeTool7.Move(offSet);
                    cAMShapeTool7.UpdateMeasurements();
                    CAMShapeTool cAMShapeTool8 = camShapes5[shapeIndex];
                    cAMShapeTool8.Move(cAMShapeTool7.BoundingBoxCenter - cAMShapeTool8.BoundingBoxCenter);
                    cAMShapeTool8.UpdateMeasurements();
                }
                List<CAMShapeTool> camShapes6 = [];
                RectangleLight boundingRectangleLightCached2 = RectangleHelper.GetBoundingRectangleLightCached(placedShapes);
                double remainingLeft = (boundingRectangleLightCached2.Left == leftMargin) ? 0.0 : boundingRectangleLightCached2.Left;
                double remainingRight = Math.Min(boundingRectangleLightCached2.Right, sheetArea.Right);
                ref RectangleF reference = ref otherRectangleF;
                reference = new RectangleF(remainingLeft, boundingRectangleLightCached2.Bottom + num, remainingRight + halfShapeSpacing, sheetArea.Bottom - boundingRectangleLightCached2.Bottom);
                for (int copyIndex = 0; copyIndex < camShapes4.Count; copyIndex++)
                {
                    CAMShapeTool cAMShapeTool9 = camShapes4[copyIndex];
                    CAMShapeTool thirdCamShape = camShapes5[copyIndex];
                    if (!otherRectangleF.Contains(thirdCamShape.CurrentLocation))
                    {
                        continue;
                    }
                    bool hasCollision = false;
                    for (int placedIndex = 0; placedIndex < placedShapes.Count; placedIndex++)
                    {
                        CAMShapeTool cAMShapeTool10 = placedShapes[placedIndex];
                        ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool10.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool9.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            hasCollision = true;
                            break;
                        }
                    }
                    if (!hasCollision)
                    {
                        otherCamShapes.Add(cAMShapeTool9);
                        NestingHelper.MoveAndUpdateShape(ref thirdCamShape, thirdCamShape.DistanceOffset);
                        camShapes6.Add(thirdCamShape);
                    }
                }
                if (camShapes6.Count == 0)
                {
                    CAMShapeTool cAMShapeTool11 = CloneRotation(cAMShapeTool3);
                    cAMShapeTool11.Move(cAMShapeTool3.BoundingBoxCenter - cAMShapeTool11.BoundingBoxCenter);
                    cAMShapeTool11.UpdateMeasurements();
                    AddToSheet(camCanvas, cAMShapeTool11);
                    RememberPlaced(cAMShapeTool11);
                    gapFillShapes.Add(cAMShapeTool11);
                    possibleQuantity -= currentSheetReplicateCount;
                    if (possibleQuantity >= currentSheetReplicateCount)
                    {
                        otherCamShapes.Add(cAMShapeTool3);
                        continue;
                    }
                    break;
                }
                bool hasRoomForMore = otherRectangleF.Height > cAMShapeTool3.CurrentLocation.Height && otherRectangleF.Width > cAMShapeTool3.CurrentLocation.Width;
                if (hasRoomForMore)
                {
                    _ = Parallel.ForEach(placedShapes, (cAMShapeTool12, parallelLoopState) =>
                    {
                        if (otherRectangleF.IntersectsWith(cAMShapeTool12.CurrentLocation))
                        {
                            hasRoomForMore = false;
                            parallelLoopState.Stop();
                        }
                    });
                    if (hasRoomForMore)
                    {
                        camShapes6 = ArrangeSetWithFallback(camShapes6, possibleQuantity, otherRectangleF, camCanvas, out SizeF sizeF);
                        int requestedQuantity = possibleQuantity;
                        if (TryAddStrip(ref camCanvas, ref camShapes6, ref possibleQuantity, otherRectangleF, sizeF))
                        {
                            if (possibleQuantity <= 0 || requestedQuantity == possibleQuantity)
                            {
                                break;
                            }
                            continue;
                        }
                        hasRoomForMore = false;
                    }
                }
                if (hasRoomForMore)
                {
                    continue;
                }
                foreach (CAMShapeTool item in camShapes6)
                {
                    AddToSheet(camCanvas, item);
                    RememberPlaced(item);
                    gapFillShapes.Add(item);
                    if (possibleQuantity >= currentSheetReplicateCount)
                    {
                        possibleQuantity -= currentSheetReplicateCount;
                    }
                    else
                    {
                        possibleQuantity = 0;
                    }
                    if (possibleQuantity < currentSheetReplicateCount)
                    {
                        break;
                    }
                }
                if (possibleQuantity >= currentSheetReplicateCount)
                {
                    continue;
                }
                break;
            }
        }

        private CAMShapeTool CloneRotation(CAMShapeTool camShape)
        {
            return (CAMShapeTool)(shapeRotations.Find(camShapes => camShapes.First().Id == camShape.Id) ?? throw new UnreachableException("The shape has no rotations.")).First(cAMShapeTool => cAMShapeTool.Rotation == camShape.Rotation).Clone();
        }

        private protected List<CAMShapeTool> CloneNestingRotations(CAMShapeTool camShape)
        {
            return [.. from cAMShapeTool in offsetRotations.Find(camShapes => camShapes.First().Id == camShape.Id) ?? throw new UnreachableException("The shape has no rotations.")
                    select (CAMShapeTool)cAMShapeTool.Clone()];
        }

        private protected List<CAMShapeTool> CloneAllRotations(CAMShapeTool camShape)
        {
            return [.. from cAMShapeTool in shapeRotations.Find(camShapes => camShapes.First().Id == camShape.Id) ?? throw new UnreachableException("The shape has no rotations.")
                    select (CAMShapeTool)cAMShapeTool.Clone()];
        }

        private protected void FillRemainingPartGaps(CamCanvas camCanvas, List<CAMShapeTool> firstCamShapes, CAMShapeTool camShape, List<CAMShapeTool> secondCamShapes)
        {
            if (firstCamShapes.Count == 0)
            {
                return;
            }
            camShape = (CAMShapeTool)camShape.Clone();
            camShape.RotateShape(0.0 - camShape.RotationAngle, camShape.BoundingBoxCenter);
            camShape.UpdateMeasurements();
            camShape.Rotation = 0;
            NestingHelper.MoveAndUpdateShape(ref camShape, new UnitPoint(0.0 - camShape.CurrentLocation.Left, 0.0 - camShape.CurrentLocation.Top));
            int num = 0;
            List<CAMShapeTool> list = [.. firstCamShapes.Where(cAMShapeTool2 => cAMShapeTool2.Id == camShape.Id)];
            List<CAMShapeTool> camShapes = UniqueShapesAtOrigin(secondCamShapes);
            _ = camShapes.RemoveAll(cAMShapeTool2 => cAMShapeTool2.Id == camShape.Id);
            while (num < list.Count)
            {
                camShapes.Insert(0, camShape);
                NestingShapeGroup nestingShapeGroup = BuildGroup([.. camShapes], secondCamShapes);
                if (nestingShapeGroup.Shapes.Count < 2)
                {
                    break;
                }
                List<CAMShapeTool> otherCamShapes = [];
                nestingShapeGroup.Shapes.Skip(1).ToList().ForEach(cAMShapeTool2 =>
                {
                    otherCamShapes.Add((CAMShapeTool)cAMShapeTool2.Clone());
                });
                NestingShapeGroup nestingShapeGroup2 = new(otherCamShapes);
                UpdatePossibleSetQuantity(secondCamShapes, nestingShapeGroup2);
                int possibleQuantity = nestingShapeGroup2.PossibleQuantity;
                if (possibleQuantity == 0)
                {
                    break;
                }
                for (int index = num; index < list.Count; index++)
                {
                    CAMShapeTool cAMShapeTool = list[index];
                    List<CAMShapeTool> thirdCamShapes = [];
                    nestingShapeGroup.Shapes.ForEach(cAMShapeTool2 =>
                    {
                        thirdCamShapes.Add((CAMShapeTool)cAMShapeTool2.Clone());
                    });
                    RotatePlacedShapes(thirdCamShapes, cAMShapeTool.RotationAngle, camCanvas);
                    NestingHelper.MoveShapesCenterToSpecificLocation(ref thirdCamShapes, cAMShapeTool.BoundingBoxCenter);
                    thirdCamShapes.RemoveAt(0);
                    using (List<CAMShapeTool>.Enumerator enumerator = thirdCamShapes.GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            Func<CAMShapeTool, bool>? func = null;
                            CAMShapeTool otherCamShape = enumerator.Current;
                            func = cAMShapeTool2 => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
                            if (!firstCamShapes.Any(func))
                            {
                                firstCamShapes.Add(otherCamShape);
                                _ = secondCamShapes.Remove(secondCamShapes.First(cAMShapeTool2 => cAMShapeTool2.Id == otherCamShape.Id));
                            }
                        }
                    }
                    possibleQuantity--;
                    num++;
                    if (index == list.Count - 1 || possibleQuantity == 0)
                    {
                        break;
                    }
                }
                camShapes = UniqueShapesAtOrigin(secondCamShapes);
                _ = camShapes.RemoveAll(cAMShapeTool2 => cAMShapeTool2.Id == camShape.Id);
            }
        }

        private protected void FillLastPartGaps(CamCanvas camCanvas, ref List<CAMShapeTool> firstCamShapes)
        {
            if (camCanvas.DataModel.ActiveDrawingObjects.Count == 0)
            {
                return;
            }
            if (placedShapes.Last().Clone() is not CAMShapeTool camShape || camShape.Id != placedGroups.Last().Shapes[0].Id)
            {
                return;
            }
            camShape.RotateShape(0.0 - camShape.RotationAngle, camShape.BoundingBoxCenter);
            camShape.UpdateMeasurements();
            camShape.Rotation = 0;
            NestingHelper.MoveAndUpdateShape(ref camShape, new UnitPoint(0.0 - camShape.CurrentLocation.Left, 0.0 - camShape.CurrentLocation.Top));
            int num = 0;
            List<CAMShapeTool> list = [.. placedShapes.Where(cAMShapeTool => cAMShapeTool.Id == camShape.Id)];
            List<CAMShapeTool> camShapes = UniqueShapesAtOrigin(firstCamShapes);
            _ = camShapes.RemoveAll(cAMShapeTool => cAMShapeTool.Id == camShape.Id);
            while (num < list.Count)
            {
                camShapes.Insert(0, camShape);
                NestingShapeGroup nestingShapeGroup = BuildGroup([.. camShapes], firstCamShapes);
                if (nestingShapeGroup.Shapes.Count < 2)
                {
                    break;
                }
                List<CAMShapeTool> otherCamShapes = [];
                nestingShapeGroup.Shapes.Skip(1).ToList().ForEach(cAMShapeTool =>
                {
                    otherCamShapes.Add((CAMShapeTool)cAMShapeTool.Clone());
                });
                NestingShapeGroup nestingShapeGroup2 = new(otherCamShapes);
                UpdatePossibleSetQuantity(firstCamShapes, nestingShapeGroup2);
                int placedCount = nestingShapeGroup2.PossibleQuantity = Math.Floor(nestingShapeGroup2.PossibleQuantity.ConvertToSingleSafe() / camCanvas.CurrentSheetReplicateCount.ConvertToSingleSafe()).ConvertToInt32Safe();
                if (placedCount == 0)
                {
                    break;
                }
                int filledCount = placedCount;
                for (int index = num; index < list.Count; index++)
                {
                    ThrowIfCancelled();
                    CAMShapeTool shape = list[index];
                    List<CAMShapeTool> thirdCamShapes = [];
                    nestingShapeGroup.Shapes.ForEach(cAMShapeTool =>
                    {
                        thirdCamShapes.Add((CAMShapeTool)cAMShapeTool.Clone());
                    });
                    double sizeWidth = shape.RotationAngle - thirdCamShapes[0].RotationAngle;
                    double rotationAngle = shape.RotationAngleAdjusted - thirdCamShapes[0].RotationAngleAdjusted;
                    RotatePlacedShapes(thirdCamShapes, sizeWidth, camCanvas);
                    RotatePlacedShapes(thirdCamShapes, rotationAngle, camCanvas);
                    IEnumerable<CAMShapeTool> enumerable = camCanvas.DataModel.ActiveDrawingObjects.Where(drawObject => !string.Equals(drawObject.Id, shape.Id, StringComparison.Ordinal)).Cast<CAMShapeTool>();
                    bool flag = false;
                    foreach (CAMShapeTool item in enumerable)
                    {
                        if (shape.BoundingArea < item.BoundingArea)
                        {
                            continue;
                        }
                        foreach (CloseShapeTool closedShapeInnerObject in shape.CAMShapeParam.ClosedShapeInnerObjects)
                        {
                            if (!(closedShapeInnerObject.BoundingArea < item.BoundingArea) && closedShapeInnerObject.BoundingBox.Contains(item.BoundingBox))
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                    }
                    if (flag)
                    {
                        num++;
                        continue;
                    }
                    NestingHelper.MoveShapesCenterToSpecificLocation(ref thirdCamShapes, shape.BoundingBoxCenter);
                    thirdCamShapes.RemoveAt(0);
                    AddAllToSheet(camCanvas, thirdCamShapes);
                    placedCount--;
                    num++;
                    if (index == list.Count - 1 || placedCount == 0)
                    {
                        break;
                    }
                }
                camCanvas.DoInvalidate();
                int addedCount = (filledCount - placedCount) * camCanvas.CurrentSheetReplicateCount;
                placedCount = nestingShapeGroup2.PossibleQuantity - addedCount;
                ConsumeGroup(placedCount, nestingShapeGroup2, ref firstCamShapes);
                camShapes = UniqueShapesAtOrigin(firstCamShapes);
                _ = camShapes.RemoveAll(cAMShapeTool => cAMShapeTool.Id == camShape.Id);
            }
        }

        private List<CAMShapeTool> FillBesideRepeats(List<CAMShapeTool> firstCamShapes, double width, double height, int currentSheetReplicateCount, List<CAMShapeTool> secondCamShapes, bool isSingleStrip, bool isSingleCell, out List<CAMShapeTool> thirdCamShapes)
        {
            double num = BoundingRectAngleStep();
            RectangleF inflatedSheetArea = sheetArea;
            inflatedSheetArea.Inflate(halfShapeSpacing * 4.0, halfShapeSpacing * 4.0);
            List<List<CAMShapeTool>> list = [];
            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(firstCamShapes);
            UnitPoint unitPoint = new(boundingRectangleCached.Width / 2.0, boundingRectangleCached.Height / 2.0);
            List<CAMShapeTool> camShapes = [];
            int horizontalPasses = isSingleStrip ? 1 : 2;
            int verticalPasses = isSingleCell ? 1 : 2;
            for (int i = 0; i < horizontalPasses; i++)
            {
                for (int j = 0; j < verticalPasses; j++)
                {
                    UnitPoint boundingBoxCenter = new((i * width) + unitPoint.XWhole, (j * height) + unitPoint.YWhole);
                    List<CAMShapeTool> otherCamShapes = [];
                    firstCamShapes.ForEach(cAMShapeTool2 =>
                    {
                        otherCamShapes.Add((CAMShapeTool)cAMShapeTool2.Clone());
                    });
                    NestingHelper.MoveShapesCenterToSpecificLocation(ref otherCamShapes, boundingBoxCenter);
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(otherCamShapes);
                    if (!(boundingRectangle.Bottom > sheetArea.Height) && !(boundingRectangle.Right > sheetArea.Width))
                    {
                        list.Add(otherCamShapes);
                        camShapes.AddRange(otherCamShapes);
                    }
                }
            }
            CAMShapeTool camShape = list.First().First();
            RectangleF rectangleF = RectangleHelper.GetBoundingRectangle(list.First());
            rectangleF.Inflate(halfShapeSpacing * 4.0, halfShapeSpacing * 4.0);
            List<CAMShapeTool> fourthCamShapes = UniqueShapes(secondCamShapes);
            _ = fourthCamShapes.RemoveAll(cAMShapeTool2 => cAMShapeTool2.BoundingArea > rectangleF.Area());
            _ = fourthCamShapes.RemoveAll(cAMShapeTool2 => cAMShapeTool2.Id == camShape.Id);
            double wastedArea = RectangleHelper.GetBoundingRectangle(camShapes).Area() - camShape.Area();
            _ = fourthCamShapes.RemoveAll(cAMShapeTool2 => cAMShapeTool2.Area() > wastedArea);
            List<CAMShapeTool> camShapes4 = [];
            list.ForEach(camShapes4.AddRange);
            int count = camShapes4.Count;
            thirdCamShapes = [];
            foreach (CAMShapeTool otherCamShape in fourthCamShapes)
            {
                CAMShapeTool thirdCamShape = (CAMShapeTool)otherCamShape.Clone();
                List<CAMShapeTool> camShapes5 = CloneAllRotations(thirdCamShape);
                List<CAMShapeTool> camShapeTools = CloneNestingRotations(thirdCamShape);
                camShapes5 = NestingHelper.CreateRotations(camShapes5[0], num);
                camShapeTools = NestingHelper.CreateRotations(camShapeTools[0], num);
                camShapes5 = NestingHelper.FilterRotations(camShapes5);
                camShapeTools = [.. camShapeTools.Where(cAMShapeTool2 => camShapes5.FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.Rotation == cAMShapeTool2.Rotation) != null)];
                camShapeTools.ForEach(camShape5 =>
                {
                    NestingHelper.MoveShapeToAbsoluteLocation(camShape5, rectangleF.Left, rectangleF.Top);
                });
                bool flag = true;
                int placedCopies = Enumerable.Count(secondCamShapes, cAMShapeTool2 => cAMShapeTool2.Id == otherCamShape.Id);
                placedCopies /= currentSheetReplicateCount;
                while (flag)
                {
                    ThrowIfCancelled();
                    List<CAMShapeTool> keptShapes = [];
                    for (int index = 0; index < camShapeTools.Count; index++)
                    {
                        CAMShapeTool cAMShapeTool = camShapeTools[index];
                        if (TryMoveClear(camShapes4, cAMShapeTool, 0, rectangleF, inflatedSheetArea) && (!isSingleStrip || !(cAMShapeTool.BoundingBox.Right > rectangleF.Right)))
                        {
                            if (keptShapes.Count <= index)
                            {
                                keptShapes.Add(cAMShapeTool);
                            }
                            else
                            {
                                keptShapes[index] = cAMShapeTool;
                            }
                        }
                    }
                    if (flag = keptShapes.Count > 0)
                    {
                        CAMShapeTool fourthCamShape = (from cAMShapeTool2 in keptShapes
                                                       orderby cAMShapeTool2.CenterOfGravityPoint.XWhole, cAMShapeTool2.CenterOfGravityPoint.YWhole
                                                       select cAMShapeTool2).First();
                        thirdCamShape = (CAMShapeTool)camShapes5.First(cAMShapeTool2 => cAMShapeTool2.Rotation == fourthCamShape.Rotation).Clone();
                        UnitPoint otherUnitPoint = fourthCamShape.CenterOfGravityPoint - thirdCamShape.CenterOfGravityPoint;
                        NestingHelper.MoveAndUpdateShape(ref thirdCamShape, otherUnitPoint);
                        thirdCamShapes.Add((CAMShapeTool)fourthCamShape.Clone());
                        camShapes4.Add(thirdCamShape);
                        placedCopies -= currentSheetReplicateCount;
                        if (placedCopies < currentSheetReplicateCount)
                        {
                            break;
                        }
                    }
                }
            }
            return [.. camShapes4.Skip(count)];
        }

        private bool TryMoveClear(List<CAMShapeTool> camShapes, CAMShapeTool camShape, int placedCount, RectangleF firstRectangleF, RectangleF secondRectangleF)
        {
            double num = ScanStep(camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
            double verticalScanDistance = 1.0 * CommonConstants.MMScan;
            _ = firstRectangleF.Right;
            _ = firstRectangleF.Bottom - (halfShapeSpacing * 2.0);
            double height = RectangleHelper.GetBoundingRectangle(camShapes.ToList()).Height;
            if (placedCount == -1)
            {
                placedCount = 0;
            }
            for (int i = placedCount; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                if (!cAMShapeTool.CurrentLocation.IntersectsWith(camShape.CurrentLocation))
                {
                    continue;
                }
                ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.NotIntersect)
                {
                    continue;
                }
                while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                {
                    ThrowIfCancelled();
                    if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.IsInSide)
                    {
                        shapeIntersectionResult.VerticalDistance = camShape.CurrentLocation.Height - (halfShapeSpacing * 2.0);
                    }
                    NestingHelper.MoveShapeToResolveIntersection(camShape, shapeIntersectionResult.VerticalDistance, verticalScanDistance);
                    if (!(camShape.CurrentLocation.Top < firstRectangleF.Bottom) || !(camShape.CurrentLocation.Bottom < secondRectangleF.Bottom))
                    {
                        double targetLeft = camShape.CurrentLocation.Left + num;
                        NestingHelper.MoveShapeToAbsoluteLocation(camShape, targetLeft, firstRectangleF.Location.Y);
                    }
                    if (!(StopsAtSheetEdge && camShape.CurrentLocation.Left > firstRectangleF.Right) && camShape.CurrentLocation.Right <= secondRectangleF.Right)
                    {
                        shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                        continue;
                    }
                    return false;
                }
                i = -1;
            }
            return camShape.CurrentLocation.Top < height && NestingHelper.IsShapeInsideSheet(ref secondRectangleF, camShape) && TryPlaceInArea(camShapes, camShape, placedCount, firstRectangleF, secondRectangleF);
        }

        private protected void FillStripGaps(CamCanvas camCanvas, List<CAMShapeTool> camShapes, double height, double width)
        {
            int currentSheetReplicateCount = camCanvas.CurrentSheetReplicateCount;
            List<CAMShapeTool>? list = null;
            List<CAMShapeTool>? otherCamShapes = null;
            string text = string.Empty;
            bool flag = false;
            _ = camCanvas.ConfigurationSettings.DistanceBetweenShapes;
            for (int i = 0; i < currentStrips.Count; i++)
            {
                List<NestingCell> nestingCells = currentStrips[i].Cells;
                int num = 0;
                while (num < nestingCells.Count)
                {
                    NestingCell @class = nestingCells[num];
                    int count = @class.Shapes.Count;
                    List<CAMShapeTool> thirdCamShapes = [];
                    string id = @class.Shapes[0].Id;
                    thirdCamShapes.AddRange(@class.Shapes);
                    if (string.IsNullOrEmpty(text) || !string.Equals(text, id, StringComparison.Ordinal))
                    {
                        text = id;
                        flag = true;
                    }
                    if (flag || list == null || list.Count == 0)
                    {
                        if (i == 0 && num == 0)
                        {
                            SizeF sizeF = PackSideBySide(@class.Shapes, camCanvas);
                            height = sizeF.Height;
                            width = sizeF.Width;
                        }
                        bool isSingleStrip = currentStrips.Count == 1;
                        bool isSingleCell = nestingCells.Count == 1;
                        if (flag || list == null || list.Count == 0)
                        {
                            list = FillBesideRepeats(thirdCamShapes, width, height, currentSheetReplicateCount, camShapes, isSingleStrip, isSingleCell, out otherCamShapes);
                        }
                        if (list.Count == 0)
                        {
                            return;
                        }
                        flag = false;
                    }
                    List<CAMShapeTool> collection = [.. @class.Shapes.Where(cAMShapeTool2 => !string.Equals(cAMShapeTool2.Id, id, StringComparison.Ordinal))];
                    List<CAMShapeTool> fourthCamShapes = [.. list];
                    List<CAMShapeTool> camShapeTools = [.. otherCamShapes ?? throw new UnreachableException("otherCamShapes has no value.")];
                    int minimumSets = -1;
                    List<CAMShapeTool> distinctShapes = [.. fourthCamShapes.Distinct(new CAMShapeIDComparer())];
                    using (List<CAMShapeTool>.Enumerator enumerator = distinctShapes.GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            Func<CAMShapeTool, bool>? func = null;
                            Func<CAMShapeTool, bool>? func2 = null;
                            CAMShapeTool camShape = enumerator.Current;
                            func = cAMShapeTool2 => cAMShapeTool2.Id == camShape.Id;
                            int matchingCount = Enumerable.Count(camShapes, func);
                            int totalMatching = matchingCount;
                            func2 = cAMShapeTool2 => cAMShapeTool2.Id == camShape.Id;
                            matchingCount = totalMatching / Enumerable.Count(fourthCamShapes, func2);
                            if (minimumSets == -1 || minimumSets > matchingCount)
                            {
                                minimumSets = matchingCount;
                            }
                        }
                    }
                    if (minimumSets > nestingCells.Count - num)
                    {
                        minimumSets = nestingCells.Count - num;
                    }
                    _ = RectangleHelper.GetBoundingRectangle(fourthCamShapes);
                    UnitPoint unitPoint = new(0.0, 0.0);
                    while (true)
                    {
                        NestingCell class2 = nestingCells[num];
                        RectangleF rectangleF = class2.Bounds;
                        UnitPoint otherUnitPoint = new(rectangleF.Left - unitPoint.X, rectangleF.Top - unitPoint.Y);
                        if (nestingCells[num].Shapes.Count != count)
                        {
                            break;
                        }
                        List<CAMShapeTool> firstCamShapes = [.. camCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()];
                        firstCamShapes.ForEach(cAMShapeTool2 =>
                        {
                            cAMShapeTool2.UpdateMeasurementsAndLocation();
                        });
                        for (int shapeIndex = 0; shapeIndex < fourthCamShapes.Count; shapeIndex++)
                        {
                            CAMShapeTool cAMShapeTool = fourthCamShapes[shapeIndex];
                            CAMShapeTool otherCamShape = (CAMShapeTool)cAMShapeTool.Clone();
                            CAMShapeTool thirdCamShape = (CAMShapeTool)camShapeTools[shapeIndex].Clone();
                            int index = camShapes.FindIndex(cAMShapeTool2 => cAMShapeTool2.Id == otherCamShape.Id);
                            if (index != -1)
                            {
                                NestingHelper.MoveAndUpdateShape(ref otherCamShape, otherUnitPoint);
                                NestingHelper.MoveAndUpdateShape(ref thirdCamShape, otherUnitPoint);
                                if (!ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCamShapes, [thirdCamShape]) && rectangleF.Bottom > otherCamShape.BoundingBox.Top && rectangleF.Right > otherCamShape.BoundingBox.Left && NestingHelper.IsShapeInsideSheet(ref sheetArea, otherCamShape) && (i != currentStrips.Count - 1 || !(nestingCells[num].Bounds.Right < otherCamShape.BoundingBox.Right)))
                                {
                                    firstCamShapes.Add(otherCamShape);
                                    AddToSheet(camCanvas, otherCamShape);
                                    camShapes.RemoveRange(index, currentSheetReplicateCount);
                                    nestingCells[num].Add(otherCamShape);
                                    placedShapes.Add(otherCamShape);
                                    ThrowIfCancelled();
                                    camCanvas.DoInvalidate();
                                }
                                continue;
                            }
                            list = null;
                            minimumSets = 0;
                            num++;
                            break;
                        }
                        if (minimumSets == 0)
                        {
                            break;
                        }
                        num++;
                        if (num >= nestingCells.Count)
                        {
                            break;
                        }
                        if (camShapes.Count == 0)
                        {
                            return;
                        }
                    }
                    if (camShapes.Count == 0)
                    {
                        return;
                    }
                    if (minimumSets == 0)
                    {
                        flag = true;
                        continue;
                    }
                    fourthCamShapes.InsertRange(0, collection);
                    distinctShapes = [.. fourthCamShapes.Distinct(new CAMShapeIDComparer())];
                    using (List<CAMShapeTool>.Enumerator otherEnumerator = distinctShapes.GetEnumerator())
                    {
                        while (otherEnumerator.MoveNext())
                        {
                            Func<CAMShapeTool, bool>? func3 = null;
                            Func<CAMShapeTool, bool>? func4 = null;
                            CAMShapeTool fourthCamShape = otherEnumerator.Current;
                            func3 = cAMShapeTool2 => cAMShapeTool2.Id == fourthCamShape.Id;
                            int secondMatchingCount = Enumerable.Count(camShapes, func3);
                            int secondTotalMatching = secondMatchingCount;
                            func4 = cAMShapeTool2 => cAMShapeTool2.Id == fourthCamShape.Id;
                            secondMatchingCount = secondTotalMatching / Enumerable.Count(fourthCamShapes, func4);
                            if (minimumSets == -1 || minimumSets > secondMatchingCount)
                            {
                                minimumSets = secondMatchingCount;
                            }
                        }
                    }
                    if (minimumSets == 0)
                    {
                        flag = true;
                        list = null;
                    }
                }
            }
        }
    }
}
