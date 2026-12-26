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
                camShapes.ForEach(otherCamShape =>
                {
                    thirdCamShapes.Add((CAMShapeTool)otherCamShape.Clone());
                });
                RotatePlacedShapes(thirdCamShapes, rotation * angleStep, camCanvas);
                thirdCamShapes.ForEach(secondCamShape =>
                {
                    secondCamShape.Rotation += rotation;
                    if (secondCamShape.Rotation > placedCount)
                    {
                        secondCamShape.Rotation %= placedCount;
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
            return [.. from thirdCamShape in otherCamShapes
                    orderby thirdCamShape.BoundingBox.Left.Round(), thirdCamShape.BoundingBox.Top.Round(), thirdCamShape.BoundingBox.Right.Round(), thirdCamShape.BoundingBox.Bottom.Round()
                    select thirdCamShape];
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
            ref UnitPoint otherReference = ref otherUnitPoint;
            otherReference = new UnitPoint(0.0 - horizontalScanDistance, 0.0);
            UnitPoint thirdUnitPoint = default;
            ref UnitPoint secondReference = ref thirdUnitPoint;
            secondReference = new UnitPoint(horizontalScanDistance, 0.0);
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
            ref UnitPoint thirdReference = ref fourthUnitPoint;
            thirdReference = new UnitPoint(0.0, boundingRectangleLightCached.Height);
            UnitPoint moveOffset = default;
            ref UnitPoint fourthReference = ref moveOffset;
            fourthReference = new UnitPoint(boundingRectangleLightCached.Width, 0.0);
            list.ForEach(contour =>
            {
                contour.MoveShape(fourthUnitPoint);
            });
            secondCloseShapes.ForEach(otherContour =>
            {
                otherContour.MoveShape(moveOffset);
            });
            closeShapes.ForEach(secondContour =>
            {
                secondContour.MoveShape(fourthUnitPoint);
            });
            otherSecondCloseShapes.ForEach(thirdContour =>
            {
                thirdContour.MoveShape(moveOffset);
            });
            double height = boundingRectangleLightCached.Height;
            while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, list))
            {
                height -= verticalScanDistance;
                list.ForEach(fourthContour =>
                {
                    fourthContour.MoveShape(unitPoint);
                });
                closeShapes.ForEach(fifthContour =>
                {
                    fifthContour.MoveShape(unitPoint);
                });
            }
            height += verticalScanDistance;
            double packedHeight = height;
            double resultHeight = packedHeight;
            double width = boundingRectangleLightCached.Width;
            while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, secondCloseShapes))
            {
                width -= horizontalScanDistance;
                secondCloseShapes.ForEach(sixthContour =>
                {
                    sixthContour.MoveShape(otherUnitPoint);
                });
                otherSecondCloseShapes.ForEach(seventhContour =>
                {
                    seventhContour.MoveShape(otherUnitPoint);
                });
            }
            width += horizontalScanDistance;
            double packedWidth = width;
            double resultWidth = packedWidth;
            while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list, otherSecondCloseShapes))
            {
                width += horizontalScanDistance;
                secondCloseShapes.ForEach(eighthContour =>
                {
                    eighthContour.MoveShape(thirdUnitPoint);
                });
                otherSecondCloseShapes.ForEach(ninthContour =>
                {
                    ninthContour.MoveShape(thirdUnitPoint);
                });
            }
            UnitPoint secondMoveOffset = default;
            ref UnitPoint fifthReference = ref secondMoveOffset;
            fifthReference = new UnitPoint(0.0, height);
            secondCloseShapes.ForEach(tenthContour =>
            {
                tenthContour.MoveShape(secondMoveOffset);
            });
            while (ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, secondCloseShapes))
            {
                width += horizontalScanDistance;
                secondCloseShapes.ForEach(eleventhContour =>
                {
                    eleventhContour.MoveShape(thirdUnitPoint);
                });
            }
            ref UnitPoint sixthReference = ref secondMoveOffset;
            sixthReference = new UnitPoint(0.0, height * 2.0);
            secondCloseShapes.ForEach(twelfthContour =>
            {
                twelfthContour.MoveShape(secondMoveOffset);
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
                    Func<CAMShapeTool, bool>? otherFunc = null;
                    CAMShapeTool camShape = enumerator.Current;
                    List<CAMShapeTool> shapes = nestingShapeGroup.Shapes;
                    func = cAMShapeTool => ((cAMShapeTool.Data ?? throw new UnreachableException("Data has no value.")).ToString() ?? throw new UnreachableException("ToString has no value.")).Equals((camShape.Data ?? throw new UnreachableException("Data has no value.")).ToString(), StringComparison.OrdinalIgnoreCase);
                    int shapesPerSet = Enumerable.Count(shapes, func);
                    otherFunc = cAMShapeTool => ((cAMShapeTool.Data ?? throw new UnreachableException("Data has no value.")).ToString() ?? throw new UnreachableException("ToString has no value.")).Equals((camShape.Data ?? throw new UnreachableException("Data has no value.")).ToString(), StringComparison.OrdinalIgnoreCase);
                    int availableCount = parts.Count(otherFunc);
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
                        Func<CAMShapeTool, bool>? otherFunc = null;
                        CAMShapeTool camShape = enumerator.Current;
                        IEnumerable<CAMShapeTool> source = camCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
                        func = cAMShapeTool => cAMShapeTool.Id == camShape.Id;
                        int shapesPerSet = source.Count(func);
                        shapesPerSet *= camCanvas.CurrentSheetReplicateCount;
                        List<CAMShapeTool> otherSource = remaining;
                        otherFunc = cAMShapeTool => cAMShapeTool.Id == camShape.Id;
                        int availableCount = otherSource.Count(otherFunc);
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
                        Func<CAMShapeTool, bool>? secondFunc = null;
                        Func<CAMShapeTool, bool>? thirdFunc = null;
                        Predicate<CAMShapeTool>? predicate = null;
                        CAMShapeTool otherCamShape = otherEnumerator.Current;
                        IEnumerable<CAMShapeTool> secondSource = camCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
                        secondFunc = cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id;
                        int secondShapesPerSet = secondSource.Count(secondFunc);
                        thirdFunc = cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id;
                        List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(thirdFunc)];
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

        public UnitPoint FullScanBottomLeftQuickly(IList<CAMShapeTool> entries, CAMShapeTool camShapeTool, int placedCount, RectangleF area)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camShapeTool.Clone();
            cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Clear();
            cAMShapeTool.CAMShapeParam.MarkingShapes.Clear();
            cAMShapeTool.CAMShapeParam.OpenShapes.Clear();
            if (placedCount == -1)
            {
                placedCount = 0;
            }
            double num = cAMShapeTool.BoundingBox.Left;
            double step = ScanStep(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
            _ = Configuration.GetConfiguration().MeasurementUnit;
            double minimumStep = 2.0 * ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394);
            while (step > minimumStep)
            {
                ArgumentNullException.ThrowIfNull(entries);
                for (int i = placedCount; i < entries.Count; i++)
                {
                    CAMShapeTool otherCamShapeTool = entries[i];
                    if (!otherCamShapeTool.CurrentLocation.IntersectsWith(cAMShapeTool.CurrentLocation))
                    {
                        continue;
                    }
                    ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(otherCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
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
                                shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(otherCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                                continue;
                            }
                            return UnitPoint.Empty;
                        }
                        i = -1;
                    }
                    else if (cAMShapeTool.CurrentLocation.Right.RoundToThreePrecision() > area.Right.RoundToThreePrecision() && !FitsInArea(area, cAMShapeTool, [.. entries]))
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
            UnitPoint otherUnitPoint = FindFreePosition(entries, cAMShapeTool);
            if (num < otherUnitPoint.XWhole)
            {
                num = otherUnitPoint.XWhole;
            }
            return new UnitPoint(num, otherUnitPoint.YWhole);
        }

        private protected void RecordUsedArea(ref Dictionary<int, RectangleF> lookup, int placedCount, RectangleF rectangleF)
        {
            double num = halfShapeSpacing * 4.0;
            rectangleF.Inflate(num, num);
            lookup[placedCount] = rectangleF;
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
                CAMShapeTool otherCamShape = ShapeOffsetHelper.OffsetCamShape((CAMShapeTool)item.Clone(), offsetBy, out bool _, allowInnerCountChange: true);
                List<CAMShapeTool> list = NestingHelper.CreateRotations(otherCamShape);
                list.ForEach(secondCamShape =>
                {
                    NestingHelper.MoveShapeToAbsoluteLocation(secondCamShape, 0.0 - offsetBy, 0.0 - offsetBy);
                });
                offsetRotations.Add(list);
                List<CAMShapeTool> rotations = NestingHelper.CreateRotations((CAMShapeTool)item.Clone());
                rotations.ForEach(thirdCamShape =>
                {
                    NestingHelper.MoveAndUpdateShape(ref thirdCamShape, new UnitPoint(0.0 - thirdCamShape.CurrentLocation.Left, 0.0 - thirdCamShape.CurrentLocation.Top));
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
            double otherMMScan = CommonConstants.MMScan;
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
                                NestingHelper.MoveShapeToResolveIntersection(camShape, shapeIntersectionResult.VerticalDistance, otherMMScan);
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
            CAMShapeTool camShapeTool = (CAMShapeTool)camShape.Clone();
            camShapeTool.Move(new UnitPoint(deltaX, deltaY));
            List<CAMShapeTool> list = [item, camShapeTool];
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
            ref List<CAMShapeTool> secondCamShapes, ref SizeF sizeF, double num, ref Dictionary<int, RectangleF> lookup)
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
                lookup[i] = RectangleF.Null;
            }
            if (nextGroup.PossibleQuantity > 0 && hasNoEarlierGroup)
            {
                int otherPossibleQuantity = nextGroup.PossibleQuantity;
                PlaceRepeatedGroup(ref nextGroup, camCanvas, ref otherPossibleQuantity);
                camCanvas.DoInvalidate();
                ConsumeGroupByShapeId(otherPossibleQuantity, nextGroup, ref firstCamShapes);
                nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - otherPossibleQuantity;
            }
            if (nextGroup.PossibleQuantity > 0 && hasNoEarlierGroup)
            {
                RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(placedShapes);
                RecordUsedArea(ref lookup, i, boundingRectangleCached);
                double remainingLeft = boundingRectangleCached.Right + num;
                RectangleF rectangleF = new(remainingLeft, sheetArea.Top, sheetArea.Right - remainingLeft, sheetArea.Height);
                int secondPossibleQuantity = nextGroup.PossibleQuantity;
                if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                {
                    shapes = FillAreaWithCopies(camCanvas, shapes[0], rectangleF, secondPossibleQuantity);
                }
                shapes = ArrangeSetWithFallback(shapes, secondPossibleQuantity, rectangleF, camCanvas, out sizeF);
                _ = camCanvas.DataModel.ActiveDrawingObjects.Count;
                if (!TryAddStrip(ref camCanvas, ref shapes, ref secondPossibleQuantity, rectangleF, sizeF))
                {
                    secondCamShapes = UnplacedShapes(firstCamShapes);
                }
                ConsumeGroupByShapeId(secondPossibleQuantity, nextGroup, ref firstCamShapes);
                nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - secondPossibleQuantity;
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
            List<CAMShapeTool> list = [.. from otherCamShape in shapes
                                       orderby otherCamShape.CenterOfGravityPoint.XWhole, otherCamShape.CenterOfGravityPoint.YWhole
                                       select otherCamShape];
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
                    UnitPoint otherOffSet = new(width * columnIndex, height * rowIndex);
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
                        shape.Move(otherOffSet);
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
                        list.ForEach(secondCamShape =>
                        {
                            secondCamShape.Move(unitPoint);
                            secondCamShape.UpdateMeasurementsAndLocation();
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
                CAMShapeTool camShapeTool = RotatedCopy(cAMShapeTool);
                CloseShapeTool closedShapeOuterLayer = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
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
                            CAMShapeTool otherCamShapeTool = secondCamShapes[k];
                            ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(otherCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), closeShapeTool);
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
                    CAMShapeTool secondCamShapeTool = firstCamShapes[m];
                    secondCamShapeTool.Move(unitPoint);
                    secondCamShapeTool.UpdateMeasurementsAndLocation();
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
                CAMShapeTool camShapeTool = RotatedCopy(cAMShapeTool);
                camShapeTool.Move(cAMShapeTool.BoundingBoxCenter - camShapeTool.BoundingBoxCenter);
                camShapeTool.UpdateMeasurements();
                camShapes.Add(camShapeTool);
            }
            CAMShapeTool secondCamShape = (CAMShapeTool)camShapes.First().Clone();
            List<CAMShapeTool> otherCamShapes = [];
            List<CAMShapeTool> source = CloneNestingRotations(secondCamShape);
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
                CAMShapeTool otherCamShapeTool = (CAMShapeTool)fourthCamShapes.OrderBy(part => part.CenterOfGravityPoint.XWhole)
                    .ThenBy(part => part.CenterOfGravityPoint.YWhole).First().Clone();
                List<CAMShapeTool> secondCamShapes = [];
                camShapes.ForEach(secondCamShapeTool =>
                {
                    secondCamShapes.Add((CAMShapeTool)secondCamShapeTool.Clone());
                });
                List<CAMShapeTool> fifthCamShapes = [];
                list.ForEach(secondCamShapeTool =>
                {
                    fifthCamShapes.Add((CAMShapeTool)secondCamShapeTool.Clone());
                });
                int rotation = otherCamShapeTool.Rotation - secondCamShapes[0].Rotation;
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
                    for (int index = 0; index < secondCamShapes.Count; index++)
                    {
                        CAMShapeTool thirdCamShapeTool = secondCamShapes[index];
                        thirdCamShapeTool.RotateShape(rotation * angleStep, referencePoint);
                        thirdCamShapeTool.Rotation += rotation;
                        if (thirdCamShapeTool.Rotation > rotationCount)
                        {
                            thirdCamShapeTool.Rotation -= rotationCount;
                        }
                        CAMShapeTool fourthCamShapeTool = fifthCamShapes[index];
                        fourthCamShapeTool.RotateShape(rotation * angleStep, referencePoint);
                        fourthCamShapeTool.Rotation += rotation;
                        if (fourthCamShapeTool.Rotation > rotationCount)
                        {
                            fourthCamShapeTool.Rotation -= rotationCount;
                        }
                    }
                }
                CAMShapeTool fifthCamShapeTool = secondCamShapes.First();
                UnitPoint offSet = new(otherCamShapeTool.CurrentLocation.Left - fifthCamShapeTool.CurrentLocation.Left, otherCamShapeTool.CurrentLocation.Top - fifthCamShapeTool.CurrentLocation.Top);
                for (int shapeIndex = 0; shapeIndex < secondCamShapes.Count; shapeIndex++)
                {
                    CAMShapeTool sixthCamShapeTool = secondCamShapes[shapeIndex];
                    sixthCamShapeTool.Move(offSet);
                    sixthCamShapeTool.UpdateMeasurements();
                    CAMShapeTool seventhCamShapeTool = fifthCamShapes[shapeIndex];
                    seventhCamShapeTool.Move(sixthCamShapeTool.BoundingBoxCenter - seventhCamShapeTool.BoundingBoxCenter);
                    seventhCamShapeTool.UpdateMeasurements();
                }
                List<CAMShapeTool> sixthCamShapes = [];
                RectangleLight otherBoundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(placedShapes);
                double remainingLeft = (otherBoundingRectangleLightCached.Left == leftMargin) ? 0.0 : otherBoundingRectangleLightCached.Left;
                double remainingWidth = Math.Min(otherBoundingRectangleLightCached.Right, this.sheetArea.Right);
                remainingWidth = RectangleHelper.GetBoundingRectangle(secondCamShapes).Width;
                ref RectangleF reference = ref rectangleF;
                reference = new RectangleF(remainingLeft, otherBoundingRectangleLightCached.Bottom + spacing, remainingWidth + halfShapeSpacing, this.sheetArea.Bottom - otherBoundingRectangleLightCached.Bottom - bottomMargin - topMargin);
                for (int copyIndex = 0; copyIndex < secondCamShapes.Count; copyIndex++)
                {
                    CAMShapeTool eighthCamShapeTool = secondCamShapes[copyIndex];
                    CAMShapeTool thirdCamShape = fifthCamShapes[copyIndex];
                    if (!rectangleF.Contains(thirdCamShape.CurrentLocation))
                    {
                        continue;
                    }
                    bool hasCollision = false;
                    for (int placedIndex = 0; placedIndex < placedShapes.Count; placedIndex++)
                    {
                        CAMShapeTool ninthCamShapeTool = placedShapes[placedIndex];
                        ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(ninthCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), eighthCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            hasCollision = true;
                            break;
                        }
                    }
                    if (!hasCollision)
                    {
                        otherCamShapes.Add(eighthCamShapeTool);
                        NestingHelper.MoveAndUpdateShape(ref thirdCamShape, thirdCamShape.DistanceOffset);
                        sixthCamShapes.Add(thirdCamShape);
                    }
                }
                if (sixthCamShapes.Count == 0)
                {
                    CAMShapeTool tenthCamShapeTool = CloneRotation(otherCamShapeTool);
                    tenthCamShapeTool.Move(otherCamShapeTool.BoundingBoxCenter - tenthCamShapeTool.BoundingBoxCenter);
                    tenthCamShapeTool.UpdateMeasurements();
                    AddToSheet(camCanvas, tenthCamShapeTool);
                    RememberPlaced(tenthCamShapeTool);
                    gapFillShapes.Add(tenthCamShapeTool);
                    possibleQuantity -= currentSheetReplicateCount;
                    if (possibleQuantity >= currentSheetReplicateCount)
                    {
                        otherCamShapes.Add(otherCamShapeTool);
                        continue;
                    }
                    break;
                }
                RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(sixthCamShapes);
                bool hasRoomForMore = rectangleF.Height > boundingRectangle.Height * 2.0 && rectangleF.Width > boundingRectangle.Width;
                if (hasRoomForMore)
                {
                    _ = Parallel.ForEach(placedShapes, (secondCamShapeTool, parallelLoopState) =>
                    {
                        if (rectangleF.IntersectsWith(secondCamShapeTool.CurrentLocation))
                        {
                            hasRoomForMore = false;
                            parallelLoopState.Stop();
                        }
                    });
                    if (hasRoomForMore)
                    {
                        sixthCamShapes = ArrangeSetWithFallback(sixthCamShapes, possibleQuantity, rectangleF, camCanvas, out SizeF sizeF);
                        int requestedQuantity = possibleQuantity;
                        if (TryAddStrip(ref camCanvas, ref sixthCamShapes, ref possibleQuantity, rectangleF, sizeF))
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
                foreach (CAMShapeTool item in sixthCamShapes)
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
                CAMShapeTool camShapeTool = RotatedCopy(cAMShapeTool);
                camShapeTool.Move(cAMShapeTool.BoundingBoxCenter - camShapeTool.BoundingBoxCenter);
                camShapeTool.UpdateMeasurements();
                camShapes.Add(camShapeTool);
            }
            CAMShapeTool secondCamShape = (CAMShapeTool)camShapes.First().Clone();
            List<CAMShapeTool> otherCamShapes = [];
            List<CAMShapeTool> source = CloneNestingRotations(secondCamShape);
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
                CAMShapeTool otherCamShapeTool = (from secondCamShapeTool in fourthCamShapes
                                                  orderby secondCamShapeTool.CenterOfGravityPoint.XWhole, secondCamShapeTool.CenterOfGravityPoint.YWhole
                                                  select secondCamShapeTool).First();
                camShape = otherCamShapeTool;
                List<CAMShapeTool> secondCamShapes = [];
                camShapes.ForEach(secondCamShapeTool =>
                {
                    secondCamShapes.Add((CAMShapeTool)secondCamShapeTool.Clone());
                });
                List<CAMShapeTool> fifthCamShapes = [];
                list.ForEach(secondCamShapeTool =>
                {
                    fifthCamShapes.Add((CAMShapeTool)secondCamShapeTool.Clone());
                });
                int rotation = RotationsAllowed();
                int rotationDelta = otherCamShapeTool.Rotation - secondCamShapes[0].Rotation;
                if (rotationDelta < 0)
                {
                    rotationDelta = rotation + rotationDelta;
                }
                if (rotationDelta != 0)
                {
                    RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(camShapes);
                    UnitPoint referencePoint = new(boundingRectangleLightCached.Left + (boundingRectangleLightCached.Width / 2.0), boundingRectangleLightCached.Top + (boundingRectangleLightCached.Height / 2.0));
                    for (int index = 0; index < secondCamShapes.Count; index++)
                    {
                        int angleStep = RotationAngleStep();
                        CAMShapeTool thirdCamShapeTool = secondCamShapes[index];
                        thirdCamShapeTool.RotateShape(rotationDelta * angleStep, referencePoint);
                        thirdCamShapeTool.Rotation += rotationDelta;
                        if (thirdCamShapeTool.Rotation > rotation)
                        {
                            thirdCamShapeTool.Rotation -= rotation;
                        }
                        CAMShapeTool fourthCamShapeTool = fifthCamShapes[index];
                        fourthCamShapeTool.RotateShape(rotationDelta * angleStep, referencePoint);
                        fourthCamShapeTool.Rotation += rotationDelta;
                        if (fourthCamShapeTool.Rotation > rotation)
                        {
                            fourthCamShapeTool.Rotation -= rotation;
                        }
                    }
                }
                CAMShapeTool fifthCamShapeTool = secondCamShapes.First();
                UnitPoint offSet = new(otherCamShapeTool.CurrentLocation.Left - fifthCamShapeTool.CurrentLocation.Left, otherCamShapeTool.CurrentLocation.Top - fifthCamShapeTool.CurrentLocation.Top);
                for (int shapeIndex = 0; shapeIndex < secondCamShapes.Count; shapeIndex++)
                {
                    CAMShapeTool sixthCamShapeTool = secondCamShapes[shapeIndex];
                    sixthCamShapeTool.Move(offSet);
                    sixthCamShapeTool.UpdateMeasurements();
                    CAMShapeTool seventhCamShapeTool = fifthCamShapes[shapeIndex];
                    seventhCamShapeTool.Move(sixthCamShapeTool.BoundingBoxCenter - seventhCamShapeTool.BoundingBoxCenter);
                    seventhCamShapeTool.UpdateMeasurements();
                }
                List<CAMShapeTool> sixthCamShapes = [];
                RectangleLight otherBoundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(placedShapes);
                double remainingLeft = (otherBoundingRectangleLightCached.Left == leftMargin) ? 0.0 : otherBoundingRectangleLightCached.Left;
                double remainingRight = Math.Min(otherBoundingRectangleLightCached.Right, sheetArea.Right);
                ref RectangleF reference = ref otherRectangleF;
                reference = new RectangleF(remainingLeft, otherBoundingRectangleLightCached.Bottom + num, remainingRight + halfShapeSpacing, sheetArea.Bottom - otherBoundingRectangleLightCached.Bottom);
                for (int copyIndex = 0; copyIndex < secondCamShapes.Count; copyIndex++)
                {
                    CAMShapeTool eighthCamShapeTool = secondCamShapes[copyIndex];
                    CAMShapeTool thirdCamShape = fifthCamShapes[copyIndex];
                    if (!otherRectangleF.Contains(thirdCamShape.CurrentLocation))
                    {
                        continue;
                    }
                    bool hasCollision = false;
                    for (int placedIndex = 0; placedIndex < placedShapes.Count; placedIndex++)
                    {
                        CAMShapeTool ninthCamShapeTool = placedShapes[placedIndex];
                        ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(ninthCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), eighthCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            hasCollision = true;
                            break;
                        }
                    }
                    if (!hasCollision)
                    {
                        otherCamShapes.Add(eighthCamShapeTool);
                        NestingHelper.MoveAndUpdateShape(ref thirdCamShape, thirdCamShape.DistanceOffset);
                        sixthCamShapes.Add(thirdCamShape);
                    }
                }
                if (sixthCamShapes.Count == 0)
                {
                    CAMShapeTool tenthCamShapeTool = CloneRotation(otherCamShapeTool);
                    tenthCamShapeTool.Move(otherCamShapeTool.BoundingBoxCenter - tenthCamShapeTool.BoundingBoxCenter);
                    tenthCamShapeTool.UpdateMeasurements();
                    AddToSheet(camCanvas, tenthCamShapeTool);
                    RememberPlaced(tenthCamShapeTool);
                    gapFillShapes.Add(tenthCamShapeTool);
                    possibleQuantity -= currentSheetReplicateCount;
                    if (possibleQuantity >= currentSheetReplicateCount)
                    {
                        otherCamShapes.Add(otherCamShapeTool);
                        continue;
                    }
                    break;
                }
                bool hasRoomForMore = otherRectangleF.Height > otherCamShapeTool.CurrentLocation.Height && otherRectangleF.Width > otherCamShapeTool.CurrentLocation.Width;
                if (hasRoomForMore)
                {
                    _ = Parallel.ForEach(placedShapes, (secondCamShapeTool, parallelLoopState) =>
                    {
                        if (otherRectangleF.IntersectsWith(secondCamShapeTool.CurrentLocation))
                        {
                            hasRoomForMore = false;
                            parallelLoopState.Stop();
                        }
                    });
                    if (hasRoomForMore)
                    {
                        sixthCamShapes = ArrangeSetWithFallback(sixthCamShapes, possibleQuantity, otherRectangleF, camCanvas, out SizeF sizeF);
                        int requestedQuantity = possibleQuantity;
                        if (TryAddStrip(ref camCanvas, ref sixthCamShapes, ref possibleQuantity, otherRectangleF, sizeF))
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
                foreach (CAMShapeTool item in sixthCamShapes)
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
            List<CAMShapeTool> list = [.. firstCamShapes.Where(camShapeTool => camShapeTool.Id == camShape.Id)];
            List<CAMShapeTool> camShapes = UniqueShapesAtOrigin(secondCamShapes);
            _ = camShapes.RemoveAll(camShapeTool => camShapeTool.Id == camShape.Id);
            while (num < list.Count)
            {
                camShapes.Insert(0, camShape);
                NestingShapeGroup nestingShapeGroup = BuildGroup([.. camShapes], secondCamShapes);
                if (nestingShapeGroup.Shapes.Count < 2)
                {
                    break;
                }
                List<CAMShapeTool> otherCamShapes = [];
                nestingShapeGroup.Shapes.Skip(1).ToList().ForEach(camShapeTool =>
                {
                    otherCamShapes.Add((CAMShapeTool)camShapeTool.Clone());
                });
                NestingShapeGroup otherNestingShapeGroup = new(otherCamShapes);
                UpdatePossibleSetQuantity(secondCamShapes, otherNestingShapeGroup);
                int possibleQuantity = otherNestingShapeGroup.PossibleQuantity;
                if (possibleQuantity == 0)
                {
                    break;
                }
                for (int index = num; index < list.Count; index++)
                {
                    CAMShapeTool cAMShapeTool = list[index];
                    List<CAMShapeTool> thirdCamShapes = [];
                    nestingShapeGroup.Shapes.ForEach(camShapeTool =>
                    {
                        thirdCamShapes.Add((CAMShapeTool)camShapeTool.Clone());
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
                            func = camShapeTool => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer(), camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
                            if (!firstCamShapes.Any(func))
                            {
                                firstCamShapes.Add(otherCamShape);
                                _ = secondCamShapes.Remove(secondCamShapes.First(camShapeTool => camShapeTool.Id == otherCamShape.Id));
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
                _ = camShapes.RemoveAll(camShapeTool => camShapeTool.Id == camShape.Id);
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
                NestingShapeGroup otherNestingShapeGroup = new(otherCamShapes);
                UpdatePossibleSetQuantity(firstCamShapes, otherNestingShapeGroup);
                int placedCount = otherNestingShapeGroup.PossibleQuantity = Math.Floor(otherNestingShapeGroup.PossibleQuantity.ConvertToSingleSafe() / camCanvas.CurrentSheetReplicateCount.ConvertToSingleSafe()).ConvertToInt32Safe();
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
                placedCount = otherNestingShapeGroup.PossibleQuantity - addedCount;
                ConsumeGroup(placedCount, otherNestingShapeGroup, ref firstCamShapes);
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
                    firstCamShapes.ForEach(camShapeTool =>
                    {
                        otherCamShapes.Add((CAMShapeTool)camShapeTool.Clone());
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
            _ = fourthCamShapes.RemoveAll(camShapeTool => camShapeTool.BoundingArea > rectangleF.Area());
            _ = fourthCamShapes.RemoveAll(camShapeTool => camShapeTool.Id == camShape.Id);
            double wastedArea = RectangleHelper.GetBoundingRectangle(camShapes).Area() - camShape.Area();
            _ = fourthCamShapes.RemoveAll(camShapeTool => camShapeTool.Area() > wastedArea);
            List<CAMShapeTool> fifthCamShapes = [];
            list.ForEach(fifthCamShapes.AddRange);
            int count = fifthCamShapes.Count;
            thirdCamShapes = [];
            foreach (CAMShapeTool otherCamShape in fourthCamShapes)
            {
                CAMShapeTool thirdCamShape = (CAMShapeTool)otherCamShape.Clone();
                List<CAMShapeTool> sixthCamShapes = CloneAllRotations(thirdCamShape);
                List<CAMShapeTool> camShapeTools = CloneNestingRotations(thirdCamShape);
                sixthCamShapes = NestingHelper.CreateRotations(sixthCamShapes[0], num);
                camShapeTools = NestingHelper.CreateRotations(camShapeTools[0], num);
                sixthCamShapes = NestingHelper.FilterRotations(sixthCamShapes);
                camShapeTools = [.. camShapeTools.Where(camShapeTool => sixthCamShapes.FirstOrDefault(otherCamShapeTool => otherCamShapeTool.Rotation == camShapeTool.Rotation) != null)];
                camShapeTools.ForEach(secondCamShape =>
                {
                    NestingHelper.MoveShapeToAbsoluteLocation(secondCamShape, rectangleF.Left, rectangleF.Top);
                });
                bool flag = true;
                int placedCopies = Enumerable.Count(secondCamShapes, camShapeTool => camShapeTool.Id == otherCamShape.Id);
                placedCopies /= currentSheetReplicateCount;
                while (flag)
                {
                    ThrowIfCancelled();
                    List<CAMShapeTool> keptShapes = [];
                    for (int index = 0; index < camShapeTools.Count; index++)
                    {
                        CAMShapeTool cAMShapeTool = camShapeTools[index];
                        if (TryMoveClear(fifthCamShapes, cAMShapeTool, 0, rectangleF, inflatedSheetArea) && (!isSingleStrip || !(cAMShapeTool.BoundingBox.Right > rectangleF.Right)))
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
                        CAMShapeTool fourthCamShape = (from camShapeTool in keptShapes
                                                       orderby camShapeTool.CenterOfGravityPoint.XWhole, camShapeTool.CenterOfGravityPoint.YWhole
                                                       select camShapeTool).First();
                        thirdCamShape = (CAMShapeTool)sixthCamShapes.First(camShapeTool => camShapeTool.Rotation == fourthCamShape.Rotation).Clone();
                        UnitPoint otherUnitPoint = fourthCamShape.CenterOfGravityPoint - thirdCamShape.CenterOfGravityPoint;
                        NestingHelper.MoveAndUpdateShape(ref thirdCamShape, otherUnitPoint);
                        thirdCamShapes.Add((CAMShapeTool)fourthCamShape.Clone());
                        fifthCamShapes.Add(thirdCamShape);
                        placedCopies -= currentSheetReplicateCount;
                        if (placedCopies < currentSheetReplicateCount)
                        {
                            break;
                        }
                    }
                }
            }
            return [.. fifthCamShapes.Skip(count)];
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
                    List<CAMShapeTool> collection = [.. @class.Shapes.Where(camShapeTool => !string.Equals(camShapeTool.Id, id, StringComparison.Ordinal))];
                    List<CAMShapeTool> fourthCamShapes = [.. list];
                    List<CAMShapeTool> camShapeTools = [.. otherCamShapes ?? throw new UnreachableException("otherCamShapes has no value.")];
                    int minimumSets = -1;
                    List<CAMShapeTool> distinctShapes = [.. fourthCamShapes.Distinct(new CAMShapeIDComparer())];
                    using (List<CAMShapeTool>.Enumerator enumerator = distinctShapes.GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            Func<CAMShapeTool, bool>? func = null;
                            Func<CAMShapeTool, bool>? otherFunc = null;
                            CAMShapeTool camShape = enumerator.Current;
                            func = camShapeTool => camShapeTool.Id == camShape.Id;
                            int matchingCount = Enumerable.Count(camShapes, func);
                            int totalMatching = matchingCount;
                            otherFunc = camShapeTool => camShapeTool.Id == camShape.Id;
                            matchingCount = totalMatching / Enumerable.Count(fourthCamShapes, otherFunc);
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
                        firstCamShapes.ForEach(camShapeTool =>
                        {
                            camShapeTool.UpdateMeasurementsAndLocation();
                        });
                        for (int shapeIndex = 0; shapeIndex < fourthCamShapes.Count; shapeIndex++)
                        {
                            CAMShapeTool cAMShapeTool = fourthCamShapes[shapeIndex];
                            CAMShapeTool otherCamShape = (CAMShapeTool)cAMShapeTool.Clone();
                            CAMShapeTool thirdCamShape = (CAMShapeTool)camShapeTools[shapeIndex].Clone();
                            int index = camShapes.FindIndex(camShapeTool => camShapeTool.Id == otherCamShape.Id);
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
                            Func<CAMShapeTool, bool>? secondFunc = null;
                            Func<CAMShapeTool, bool>? thirdFunc = null;
                            CAMShapeTool fourthCamShape = otherEnumerator.Current;
                            secondFunc = camShapeTool => camShapeTool.Id == fourthCamShape.Id;
                            int secondMatchingCount = Enumerable.Count(camShapes, secondFunc);
                            int secondTotalMatching = secondMatchingCount;
                            thirdFunc = camShapeTool => camShapeTool.Id == fourthCamShape.Id;
                            secondMatchingCount = secondTotalMatching / Enumerable.Count(fourthCamShapes, thirdFunc);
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
