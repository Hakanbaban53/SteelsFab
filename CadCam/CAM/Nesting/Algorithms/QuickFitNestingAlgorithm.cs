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

        private protected void ReportPlaced(int currentSheetReplicateCount, string? empty = null, string? string_1 = null)
        {
            if (reportsProgress)
            {
                placedShapeCount += currentSheetReplicateCount;
                TaskContext.ReportProgress(placedShapeCount / (double)totalShapeCount * 100.0, empty, string_1);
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

        private List<CAMShapeTool> ArrangeSet(List<CAMShapeTool> camShapes, int possibleQuantity, RectangleF rectangleF_2, CamCanvas camCanvas, out SizeF copyArray)
        {
            if (possibleQuantity < camShapes.Count)
            {
                camShapes = [.. camShapes.Take(possibleQuantity)];
            }
            List<CAMShapeTool> otherCamShapes = [];
            copyArray = default;
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(camShapes);
            int num = 0;
            if (boundingRectangleLight.Height < rectangleF_2.Height && boundingRectangleLight.Width < rectangleF_2.Width)
            {
                camShapes.ForEach(camshapeTool_0 =>
                {
                    otherCamShapes.Add((CAMShapeTool)camshapeTool_0.Clone());
                });
                copyArray = MeasureCopyArray(otherCamShapes);
                int num2 = (int)(rectangleF_2.Height / copyArray.Height);
                int num3 = (int)(rectangleF_2.Width / copyArray.Width);
                num = num2 * num3;
            }
            int placedCount = RotationsAllowed();
            int num4 = RotationAngleStep();
            int int_6;
            for (int_6 = 1; int_6 < placedCount; int_6++)
            {
                List<CAMShapeTool> thirdCamShapes = [];
                camShapes.ForEach(camshapeTool_0 =>
                {
                    thirdCamShapes.Add((CAMShapeTool)camshapeTool_0.Clone());
                });
                RotatePlacedShapes(thirdCamShapes, int_6 * num4, camCanvas);
                thirdCamShapes.ForEach(camshapeTool_0 =>
                {
                    camshapeTool_0.Rotation += int_6;
                    if (camshapeTool_0.Rotation > placedCount)
                    {
                        camshapeTool_0.Rotation %= placedCount;
                    }
                });
                boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(thirdCamShapes);
                if (boundingRectangleLight.Height > rectangleF_2.Height || boundingRectangleLight.Width > rectangleF_2.Width)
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
                int num2 = (int)Math.Floor(rectangleF_2.Height / sizeF.Height);
                if (num2 == 0)
                {
                    continue;
                }
                int num5 = (int)Math.Floor(rectangleF_2.Width / sizeF.Width);
                int num6 = num2 * num5;
                if (num6 == num)
                {
                    int num7 = (int)Math.Floor(rectangleF_2.Height / copyArray.Height);
                    int num8 = (int)Math.Floor(rectangleF_2.Width / copyArray.Width);
                    RectangleF rectangleF = new(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * num5, sizeF.Height * num2);
                    RectangleF rectangleF2 = new(rectangleF_2.Left, rectangleF_2.Top, copyArray.Width * num8, copyArray.Height * num7);
                    if (rectangleF.Width < rectangleF2.Width)
                    {
                        otherCamShapes = thirdCamShapes;
                        copyArray = sizeF;
                    }
                }
                else if (num6 > num)
                {
                    num = num6;
                    otherCamShapes = thirdCamShapes;
                    copyArray = sizeF;
                }
            }
            copyArray = new SizeF(copyArray.Width.RoundToThreePrecision(), copyArray.Height.RoundToThreePrecision());
            return [.. from camshapeTool_0 in otherCamShapes
                    orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
                    select camshapeTool_0];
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
            UnitPoint unitPoint_4 = default;
            ref UnitPoint reference5 = ref unitPoint_4;
            reference5 = new UnitPoint(boundingRectangleLightCached.Width, 0.0);
            list.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(fourthUnitPoint);
            });
            secondCloseShapes.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(unitPoint_4);
            });
            closeShapes.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(fourthUnitPoint);
            });
            otherSecondCloseShapes.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(unitPoint_4);
            });
            double height = boundingRectangleLightCached.Height;
            while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, list))
            {
                height -= verticalScanDistance;
                list.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(unitPoint);
                });
                closeShapes.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(unitPoint);
                });
            }
            height += verticalScanDistance;
            double num3 = height;
            double num4 = num3;
            double width = boundingRectangleLightCached.Width;
            while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, secondCloseShapes))
            {
                width -= horizontalScanDistance;
                secondCloseShapes.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(otherUnitPoint);
                });
                otherSecondCloseShapes.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(otherUnitPoint);
                });
            }
            width += horizontalScanDistance;
            double num6 = width;
            double num7 = num6;
            while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list, otherSecondCloseShapes))
            {
                width += horizontalScanDistance;
                secondCloseShapes.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(thirdUnitPoint);
                });
                otherSecondCloseShapes.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(thirdUnitPoint);
                });
            }
            UnitPoint unitPoint_5 = default;
            ref UnitPoint reference6 = ref unitPoint_5;
            reference6 = new UnitPoint(0.0, height);
            secondCloseShapes.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(unitPoint_5);
            });
            while (ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, secondCloseShapes))
            {
                width += horizontalScanDistance;
                secondCloseShapes.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(thirdUnitPoint);
                });
            }
            ref UnitPoint reference7 = ref unitPoint_5;
            reference7 = new UnitPoint(0.0, height * 2.0);
            secondCloseShapes.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.MoveShape(unitPoint_5);
            });
            firstCloseShapes.AddRange(list);
            while (ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, secondCloseShapes))
            {
                width += horizontalScanDistance;
                secondCloseShapes.ForEach(closeShapeTool_0 =>
                {
                    closeShapeTool_0.MoveShape(thirdUnitPoint);
                });
            }
            num7 = width;
            return new SizeF((float)num7, (float)num4);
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
                    int num2 = parts.Count(func);
                    if (num == -1 || num > num2)
                    {
                        num = num2;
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
                    int num2 = Enumerable.Count(shapes, func);
                    func2 = cAMShapeTool => ((cAMShapeTool.Data ?? throw new UnreachableException("Data has no value.")).ToString() ?? throw new UnreachableException("ToString has no value.")).Equals((camShape.Data ?? throw new UnreachableException("Data has no value.")).ToString(), StringComparison.OrdinalIgnoreCase);
                    int num3 = parts.Count(func2);
                    int num4 = num3 / num2;
                    if (num == -1 || num > num4)
                    {
                        num = Convert.ToInt32(num4);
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
                        int num2 = source.Count(func);
                        num2 *= camCanvas.CurrentSheetReplicateCount;
                        List<CAMShapeTool> source2 = remaining;
                        func2 = cAMShapeTool => cAMShapeTool.Id == camShape.Id;
                        int num3 = source2.Count(func2);
                        if (num3 != 0)
                        {
                            int num4 = Convert.ToInt32(Math.Floor(num3 / (double)num2));
                            if (num4 != 0)
                            {
                                if (num == 0 || num > num4)
                                {
                                    num = num4;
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
                        int num5 = source3.Count(func3);
                        func4 = cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id;
                        List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(func4)];
                        predicate = cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id;
                        _ = camShapes.RemoveAll(predicate);
                        otherCamShapes.RemoveRange(0, num * num5);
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
            UnitPoint unitPoint_ = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
            camCanvas.MCommandHelper.HandleRotate(rotationAngle, unitPoint_, list);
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
            double num2 = halfShapeSpacing * 2.0;
            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(camShapes.ToList());
            boundingRectangleCached.Inflate(num2 * 2.0, num2 * 2.0);
            double num3 = Math.Min(boundingRectangleCached.Right, sheetArea.Right);
            RectangleF rectangleF = new(0.0 - num2, 0.0 - num2, num3 - (0.0 - num2), sheetArea.Bottom);
            UnitPoint unitPoint = UnitPoint.Empty;
            bool flag = camShapes.Any(cAMShapeTool => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
            for (double num4 = 10.0 * CommonConstants.MMScan; num4 > num; num4 /= 2.0)
            {
                while (!flag)
                {
                    unitPoint = new UnitPoint(otherCamShape.BoundingBox.Left - num4, otherCamShape.BoundingBox.Top);
                    NestingHelper.MoveShapeToAbosoluteLocation(otherCamShape, unitPoint.XWhole, unitPoint.YWhole);
                    otherCamShape.UpdateMeasurementsAndLocation();
                    if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, otherCamShape))
                    {
                        break;
                    }
                    flag = camShapes.Any(cAMShapeTool => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
                }
                unitPoint = new UnitPoint(otherCamShape.BoundingBox.Left + num4, otherCamShape.BoundingBox.Top);
                NestingHelper.MoveShapeToAbosoluteLocation(otherCamShape, unitPoint.XWhole, unitPoint.YWhole);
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
                    _ = SheetHelper.LoadSheet(currentSheetName, out SheetInfo? sheetInfo_);
                    camShapes.AddRange((sheetInfo_ ?? throw new UnreachableException("sheetInfo_ has no value.")).GetAllCamShapes() ?? throw new UnreachableException("The sheet has no active layer."));
                    num = sheetInfo_.ReplicationCount;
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

        private protected static bool FitsInArea(RectangleF rectangleF_2, CAMShapeTool camShape, List<CAMShapeTool> camShapes)
        {
            RectangleF boundingBox = camShape.BoundingBox;
            if (rectangleF_2.ContainsIn4Precision(boundingBox))
            {
                return true;
            }
            if (!rectangleF_2.IntersectsWith(boundingBox))
            {
                return false;
            }
            _ = new RectangleF(boundingBox.Left, boundingBox.Top, rectangleF_2.Right - boundingBox.Left, boundingBox.Height);
            _ = new RectangleF(rectangleF_2.Right, rectangleF_2.Top, boundingBox.Right - rectangleF_2.Right, boundingBox.Top - rectangleF_2.Top);
            double num = camShapes.Sum(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Area());
            double num2 = num / rectangleF_2.Area() * 100.0;
            RectangleF rectangleF = RectangleF.Union(rectangleF_2, boundingBox);
            double num3 = num + camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Area();
            double num4 = num3 / rectangleF.Area() * 100.0;
            return num4 > num2;
        }

        private protected bool TryPlaceShape(List<CAMShapeTool> camShapes, CAMShapeTool camShape, int placedCount)
        {
            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(camShapes.ToList());
            double num = halfShapeSpacing * 2.0;
            RectangleF rectangleF = sheetArea;
            rectangleF.Inflate(num * 2.0, num * 2.0);
            boundingRectangleCached.Inflate(num * 2.0, num * 2.0);
            double num2 = Math.Min(boundingRectangleCached.Right, sheetArea.Right) + (0.1 * CommonConstants.MMScan);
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
            double num5 = Math.Min(width, height);
            if (num2 + num5 > sheetArea.Right + num)
            {
                num2 = sheetArea.Right;
            }
            double num6 = sheetArea.Height + (num * 2.0);
            RectangleF rectangleF_ = new(0.0 - num, 0.0 - num, num2 - (0.0 - num), num6);
            if (rectangleF_.Right < camShape.BoundingBox.Right)
            {
                return false;
            }
            if (placedCount == -1)
            {
                placedCount = 0;
            }
            UnitPoint unitPoint = FullScanBottomLeftQuickly(camShapes, camShape, placedCount, rectangleF_);
            if (unitPoint == UnitPoint.Empty)
            {
                return false;
            }
            NestingHelper.MoveShapeToAbosoluteLocation(camShape, unitPoint.XWhole, unitPoint.YWhole);
            double num7 = horizontalScanDistance;
            camShape.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
            int num8 = placedCount;
            while (true)
            {
                if (num8 < camShapes.Count)
                {
                    CAMShapeTool cAMShapeTool = camShapes[num8];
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
                                    double num9 = camShape.CurrentLocation.Left + num7;
                                    NestingHelper.MoveShapeToAbosoluteLocation(camShape, num9, rectangleF_.Location.Y);
                                }
                                if (camShape.CurrentLocation.Right <= rectangleF.Right)
                                {
                                    camShape.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
                                    shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                                    continue;
                                }
                                return false;
                            }
                            num8 = -1;
                        }
                        else
                        {
                            if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camShape))
                            {
                                double num10 = camShape.CurrentLocation.Left + num7;
                                NestingHelper.MoveShapeToAbosoluteLocation(camShape, num10, rectangleF_.Location.Y);
                                num8 = -1;
                            }
                            if (!(camShape.CurrentLocation.Right <= rectangleF.Right))
                            {
                                break;
                            }
                        }
                    }
                    num8++;
                    continue;
                }
                return NestingHelper.IsShapeInsideSheet(ref rectangleF, camShape) && FitsInArea(rectangleF_, camShape, [.. camShapes]);
            }
            return false;
        }

        public UnitPoint FullScanBottomLeftQuickly(IList<CAMShapeTool> ilist0, CAMShapeTool camshapeTool0, int placedCount, RectangleF rectangleF2)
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
            double num2 = ScanStep(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
            _ = Configuration.GetConfiguration().MeasurementUnit;
            double num3 = 2.0 * ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394);
            while (num2 > num3)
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
                            if (rectangleF2.Bottom < cAMShapeTool.CurrentLocation.Bottom)
                            {
                                double num4 = cAMShapeTool.CurrentLocation.Left + num2;
                                NestingHelper.MoveShapeToAbosoluteLocation(cAMShapeTool, num4, rectangleF2.Location.Y);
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
                    else if (cAMShapeTool.CurrentLocation.Right.RoundToThreePrecision() > rectangleF2.Right.RoundToThreePrecision() && !FitsInArea(rectangleF2, cAMShapeTool, [.. ilist0]))
                    {
                        return UnitPoint.Empty;
                    }
                }
                if (num2 * 0.2 <= num3)
                {
                    break;
                }
                UnitPoint unitPoint = new(cAMShapeTool.BoundingBox.Left - num2, rectangleF2.Top);
                NestingHelper.MoveShapeToAbosoluteLocation(cAMShapeTool, unitPoint.XWhole, unitPoint.YWhole);
                cAMShapeTool.UpdateMeasurementsAndLocation();
                num2 *= 0.2;
            }
            cAMShapeTool.UpdateMeasurementsAndLocation();
            UnitPoint otherUnitPoint = FindFreePosition(ilist0, cAMShapeTool);
            if (num < otherUnitPoint.XWhole)
            {
                num = otherUnitPoint.XWhole;
            }
            return new UnitPoint(num, otherUnitPoint.YWhole);
        }

        private protected void RecordUsedArea(ref Dictionary<int, RectangleF> dictionary_0, int placedCount, RectangleF rectangleF)
        {
            double num = halfShapeSpacing * 4.0;
            rectangleF.Inflate(num, num);
            dictionary_0[placedCount] = rectangleF;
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
            camShapes.ForEach(camshapeTool_2 =>
            {
                camshapeTool_2.RotateShape(0.0 - camshapeTool_2.RotationAngle, camshapeTool_2.BoundingBoxCenter);
                camshapeTool_2.Rotation = 1;
                NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
            });
            double offsetBy = halfShapeSpacing * 2.0;
            shapeRotations.Clear();
            offsetRotations.Clear();
            foreach (CAMShapeTool item in camShapes)
            {
                CAMShapeTool camshapeTool_ = ShapeOffsetHelper.OffsetCamShape((CAMShapeTool)item.Clone(), offsetBy, out bool _, bool1: true);
                List<CAMShapeTool> list = NestingHelper.CreateRotations(camshapeTool_);
                list.ForEach(camshapeTool_2 =>
                {
                    NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_2, 0.0 - offsetBy, 0.0 - offsetBy);
                });
                offsetRotations.Add(list);
                List<CAMShapeTool> rotations = NestingHelper.CreateRotations((CAMShapeTool)item.Clone());
                rotations.ForEach(camshapeTool_2 =>
                {
                    NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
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
                                    double num2 = camShape.CurrentLocation.Left + mMScan;
                                    NestingHelper.MoveShapeToAbosoluteLocation(camShape, num2, firstRectangleF.Location.Y);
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
                NestingHelper.MoveShapeToAbosoluteLocation(camShape, unitPoint.XWhole, unitPoint.YWhole);
                camShape.UpdateMeasurementsAndLocation();
                return true;
            }
            return false;
        }

        private protected List<CAMShapeTool> FillAreaWithCopies(CamCanvas camCanvas, CAMShapeTool camShape, RectangleF rectangleF_2, int possibleQuantity)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double offsetBy = (configuration.DistanceBetweenShapes / 2.0) + 0.0001;
            CAMShapeTool? cAMShapeTool = camShape.Offset(offsetBy, isInsideOffset: false, camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), canResolveLoops: false) as CAMShapeTool;
            double height = (cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).BoundingBox.Height;
            double width = cAMShapeTool.BoundingBox.Width;
            double num = Math.Floor(rectangleF_2.Height / height);
            double num2 = Math.Floor(rectangleF_2.Width / width);
            double num3 = num * num2;
            RectangleF rectangleF = new(rectangleF_2.Left, rectangleF_2.Top, num2 * width, num * height);
            if (num3 > possibleQuantity)
            {
                num3 = possibleQuantity;
                num2 = Math.Ceiling(num3 / num);
                if (Convert.ToInt32(num2) == 1)
                {
                    num = possibleQuantity;
                }
                rectangleF = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, num2 * width, num * height);
            }
            CircleTool? circleTool = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects[0] as CircleTool;
            UnitPoint centerPoint = (circleTool ?? throw new UnreachableException("circleTool has no value.")).CircleParam.CenterPoint;
            double angle = ConversionHelper.DegressToRadians(60.0);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(centerPoint, angle, circleTool.CircleParam.Radius * 2.0, roundToWhole: false);
            double num5 = unitPoint.YWhole - centerPoint.YWhole;
            double num6 = unitPoint.XWhole - centerPoint.XWhole;
            CAMShapeTool item = (CAMShapeTool)camShape.Clone();
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)camShape.Clone();
            cAMShapeTool2.Move(new UnitPoint(num6, num5));
            List<CAMShapeTool> list = [item, cAMShapeTool2];
            List<CAMShapeTool> camShapes = list;
            NestingHelper.MoveShapesToZeroLocation(camShapes);
            _ = ArrangeSetWithFallback(camShapes, possibleQuantity, sheetArea, camCanvas, out SizeF sizeF_);
            double num7 = Math.Floor(rectangleF_2.Width / sizeF_.Width);
            double num8 = Math.Floor(rectangleF_2.Height / sizeF_.Height);
            double num9 = num7 * num8 * 2.0;
            RectangleF rectangleF2 = new(rectangleF_2.Left, rectangleF_2.Top, num7 * sizeF_.Width, num8 * sizeF_.Height);
            if (num9 > possibleQuantity)
            {
                num9 = possibleQuantity;
                num7 = Math.Ceiling(num9 / (num8 * 2.0));
                if (Convert.ToInt32(num7) == 1)
                {
                    num8 = Math.Floor(possibleQuantity / 2.0);
                }
                rectangleF2 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, num7 * sizeF_.Width, num8 * sizeF_.Height);
            }
            if ((num3 == possibleQuantity && rectangleF.Area() < rectangleF2.Area()) || num9 < num3)
            {
                camShapes.Clear();
                camShapes.Add(camShape);
            }
            return camShapes;
        }

        // Places the parts of one group on the current sheet.
        private protected void PlaceGroup(int i, List<NestingShapeGroup> nestingShapeGroups, ref CamCanvas camCanvas, ref List<CAMShapeTool> firstCamShapes,
            ref List<CAMShapeTool> secondCamShapes, ref SizeF sizeF_, double num, ref Dictionary<int, RectangleF> dictionary_)
        {
            ThrowIfCancelledOn(camCanvas);
            completeSets.Clear();
            incompleteSets.Clear();
            currentStrips.Clear();
            bool flag2 = true;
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
                int int_ = nextGroup.PossibleQuantity;
                shapes = [.. nextGroup.Shapes];
                sizeF_ = nextGroup.ArrayOffset;
                if (shapes.Count == 0)
                {
                    secondCamShapes = UnplacedShapes(firstCamShapes);
                    return;
                }
                if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                {
                    shapes = FillAreaWithCopies(camCanvas, shapes[0], sheetArea, int_);
                }
                shapes = ArrangeSetWithFallback(shapes, nextGroup.PossibleQuantity, sheetArea, camCanvas, out sizeF_);
                NestRemainderArea(sizeF_.Height, sizeF_.Width, shapes, camCanvas, ref int_);
                flag2 = false;
                ConsumeGroupByShapeId(int_, nextGroup, ref firstCamShapes);
                camCanvas.DoInvalidate();
                nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - int_;
                if (nextGroup.PossibleQuantity <= 0)
                {
                    secondCamShapes = UnplacedShapes(firstCamShapes);
                }
                dictionary_[i] = RectangleF.Null;
            }
            if (nextGroup.PossibleQuantity > 0 && flag2)
            {
                int int_ = nextGroup.PossibleQuantity;
                PlaceRepeatedGroup(ref nextGroup, camCanvas, ref int_);
                camCanvas.DoInvalidate();
                ConsumeGroupByShapeId(int_, nextGroup, ref firstCamShapes);
                nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - int_;
            }
            if (nextGroup.PossibleQuantity > 0 && flag2)
            {
                RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(placedShapes);
                RecordUsedArea(ref dictionary_, i, boundingRectangleCached);
                double num2 = boundingRectangleCached.Right + num;
                RectangleF rectangleF_ = new(num2, sheetArea.Top, sheetArea.Right - num2, sheetArea.Height);
                int int_ = nextGroup.PossibleQuantity;
                if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                {
                    shapes = FillAreaWithCopies(camCanvas, shapes[0], rectangleF_, int_);
                }
                shapes = ArrangeSetWithFallback(shapes, int_, rectangleF_, camCanvas, out sizeF_);
                _ = camCanvas.DataModel.ActiveDrawingObjects.Count;
                if (!TryAddStrip(ref camCanvas, ref shapes, ref int_, rectangleF_, sizeF_))
                {
                    secondCamShapes = UnplacedShapes(firstCamShapes);
                }
                ConsumeGroupByShapeId(int_, nextGroup, ref firstCamShapes);
                nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - int_;
                camCanvas.DoInvalidate();
            }
            FillLastPartGaps(camCanvas, ref firstCamShapes);
            camCanvas.DoInvalidate();
            secondCamShapes = UnplacedShapes(firstCamShapes);
            List<CAMShapeTool> list = [.. firstCamShapes];
            FillStripGaps(camCanvas, list, sizeF_.Height, sizeF_.Width);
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

        private protected bool TryAddStrip(ref CamCanvas camCanvas, ref List<CAMShapeTool> shapes, ref int possibleQuantity, RectangleF rectangleF_2, SizeF sizeF)
        {
            if (shapes.Count == 0)
            {
                return false;
            }
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(shapes);
            UnitPoint offSet = new(rectangleF_2.Left - boundingRectangleLight.Left, rectangleF_2.Top - boundingRectangleLight.Top);
            foreach (CAMShapeTool item in shapes)
            {
                item.Move(offSet);
                item.DistanceOffset = new UnitPoint(0.0, 0.0);
                item.UpdateMeasurements();
            }
            RectangleF rectangleF = default;
            List<CAMShapeTool> list = [.. from camshapeTool_0 in shapes
                                       orderby camshapeTool_0.CenterOfGravityPoint.XWhole, camshapeTool_0.CenterOfGravityPoint.YWhole
                                       select camshapeTool_0];
            double width = sizeF.Width;
            double height = sizeF.Height;
            _ = Math.Floor(rectangleF_2.Width / width);
            int currentSheetReplicateCount = camCanvas.CurrentSheetReplicateCount;
            if (possibleQuantity < currentSheetReplicateCount)
            {
                return false;
            }
            int num = 0;
            int num2 = -1;
            bool flag;
            do
            {
                num2++;
                int num3 = 0;
                RectangleF rectangleF2 = default;
                NestingStrip @class = new();
                if (num2 == 0)
                {
                    num = camCanvas.DataModel.ActiveDrawingObjects.Count;
                }
                flag = false;
                while (true)
                {
                    ThrowIfCancelledOn(camCanvas);
                    UnitPoint offSet2 = new(width * num2, height * num3);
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
                            RectangleF rectangleF3 = @class.Cells.Last().Bounds;
                            RectangleF boundingBox = shape.BoundingBox;
                            NestingHelper.MoveShapeToAbosoluteLocation(shape, rectangleF3.Left, rectangleF3.Bottom + (halfShapeSpacing * 2.0));
                            List<CAMShapeTool> source = placedShapes;
                            if (source.Any(camshapeTool_0 => ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), shape.CAMShapeParam.RequireClosedShapeOuterLayer()).IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect))
                            {
                                NestingHelper.MoveShapeToAbosoluteLocation(shape, boundingBox.Left, boundingBox.Top);
                            }
                        }
                        if (rectangleF_2.Bottom < shape.CurrentLocation.Bottom)
                        {
                            continue;
                        }
                        if (rectangleF_2.Right < shape.CurrentLocation.Right)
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
                        rectangleF2 = (!(rectangleF2 == rectangleF)) ? RectangleF.Union(rectangleF2, shape.CurrentLocation) : shape.CurrentLocation;
                        camShapes.Add(shape);
                        class2.Add(shape);
                        if (possibleQuantity >= currentSheetReplicateCount)
                        {
                            continue;
                        }
                        if (num2 == 0 && camCanvas.DataModel.ActiveDrawingObjects.Count > num)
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
                    num3++;
                }
                if (num2 == 0 && camCanvas.DataModel.ActiveDrawingObjects.Count > num)
                {
                    List<CAMShapeTool> otherFirstCamShapes = [.. camCanvas.DataModel.ActiveDrawingObjects.Skip(num).Cast<CAMShapeTool>()];
                    List<CAMShapeTool> otherSecondCamShapes = [.. camCanvas.DataModel.ActiveDrawingObjects.Take(num).Cast<CAMShapeTool>()];
                    otherSecondCamShapes.AddRange(camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList());
                    UnitPoint unitPoint = StackOffset(otherFirstCamShapes, otherSecondCamShapes, halfShapeSpacing * 2.0);
                    if (!unitPoint.IsEmpty)
                    {
                        list.ForEach(camshapeTool_0 =>
                        {
                            camshapeTool_0.Move(unitPoint);
                            camshapeTool_0.UpdateMeasurementsAndLocation();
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
            double num2 = 0.0;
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
                    num2 += num;
                }
            }
            UnitPoint unitPoint = new(0.0 - num2, 0.0);
            if (num2 > 0.001)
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
            double double_0 = halfShapeSpacing * 2.0;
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
            CAMShapeTool camshapeTool_ = (CAMShapeTool)camShapes.First().Clone();
            List<CAMShapeTool> otherCamShapes = [];
            List<CAMShapeTool> source = CloneNestingRotations(camshapeTool_);
            NestingHelper.FilterRotations(ref source, this.sheetArea);
            List<CAMShapeTool> thirdCamShapes = [.. source];
            possibleQuantity = nestingShapeGroup.PossibleQuantity;
            otherCamShapes = [];
            bool flag = true;
            _ = new CAMShapeTool();
            thirdCamShapes.ForEach(camShape =>
            {
                NestingHelper.MoveShapeToAbosoluteLocation(camShape, 0.0 - double_0, 0.0 - double_0);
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
                List<CAMShapeTool> list_0 = [];
                camShapes.ForEach(cAMShapeTool12 =>
                {
                    list_0.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                List<CAMShapeTool> list_1 = [];
                list.ForEach(cAMShapeTool12 =>
                {
                    list_1.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                int num2 = cAMShapeTool3.Rotation - list_0[0].Rotation;
                int num3 = RotationsAllowed();
                if (num2 < 0)
                {
                    num2 = num3 + num2;
                }
                if (num2 != 0)
                {
                    RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(camShapes);
                    UnitPoint referencePoint = new(boundingRectangleLightCached.Left + (boundingRectangleLightCached.Width / 2.0), boundingRectangleLightCached.Top + (boundingRectangleLightCached.Height / 2.0));
                    int num4 = RotationAngleStep();
                    for (int num5 = 0; num5 < list_0.Count; num5++)
                    {
                        CAMShapeTool cAMShapeTool4 = list_0[num5];
                        cAMShapeTool4.RotateShape(num2 * num4, referencePoint);
                        cAMShapeTool4.Rotation += num2;
                        if (cAMShapeTool4.Rotation > num3)
                        {
                            cAMShapeTool4.Rotation -= num3;
                        }
                        CAMShapeTool cAMShapeTool5 = list_1[num5];
                        cAMShapeTool5.RotateShape(num2 * num4, referencePoint);
                        cAMShapeTool5.Rotation += num2;
                        if (cAMShapeTool5.Rotation > num3)
                        {
                            cAMShapeTool5.Rotation -= num3;
                        }
                    }
                }
                CAMShapeTool cAMShapeTool6 = list_0.First();
                UnitPoint offSet = new(cAMShapeTool3.CurrentLocation.Left - cAMShapeTool6.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - cAMShapeTool6.CurrentLocation.Top);
                for (int num6 = 0; num6 < list_0.Count; num6++)
                {
                    CAMShapeTool cAMShapeTool7 = list_0[num6];
                    cAMShapeTool7.Move(offSet);
                    cAMShapeTool7.UpdateMeasurements();
                    CAMShapeTool cAMShapeTool8 = list_1[num6];
                    cAMShapeTool8.Move(cAMShapeTool7.BoundingBoxCenter - cAMShapeTool8.BoundingBoxCenter);
                    cAMShapeTool8.UpdateMeasurements();
                }
                List<CAMShapeTool> list_2 = [];
                RectangleLight boundingRectangleLightCached2 = RectangleHelper.GetBoundingRectangleLightCached(placedShapes);
                double num7 = (boundingRectangleLightCached2.Left == leftMargin) ? 0.0 : boundingRectangleLightCached2.Left;
                double num8 = Math.Min(boundingRectangleLightCached2.Right, this.sheetArea.Right);
                num8 = RectangleHelper.GetBoundingRectangle(list_0).Width;
                ref RectangleF reference = ref rectangleF;
                reference = new RectangleF(num7, boundingRectangleLightCached2.Bottom + double_0, num8 + halfShapeSpacing, this.sheetArea.Bottom - boundingRectangleLightCached2.Bottom - bottomMargin - topMargin);
                for (int num9 = 0; num9 < list_0.Count; num9++)
                {
                    CAMShapeTool cAMShapeTool9 = list_0[num9];
                    CAMShapeTool thirdCamShape = list_1[num9];
                    if (!rectangleF.Contains(thirdCamShape.CurrentLocation))
                    {
                        continue;
                    }
                    bool flag2 = false;
                    for (int num10 = 0; num10 < placedShapes.Count; num10++)
                    {
                        CAMShapeTool cAMShapeTool10 = placedShapes[num10];
                        ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool10.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool9.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            flag2 = true;
                            break;
                        }
                    }
                    if (!flag2)
                    {
                        otherCamShapes.Add(cAMShapeTool9);
                        NestingHelper.MoveAndUpdateShape(ref thirdCamShape, thirdCamShape.DistanceOffset);
                        list_2.Add(thirdCamShape);
                    }
                }
                if (list_2.Count == 0)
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
                RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_2);
                bool bool_0 = rectangleF.Height > boundingRectangle.Height * 2.0 && rectangleF.Width > boundingRectangle.Width;
                if (bool_0)
                {
                    _ = Parallel.ForEach(placedShapes, (cAMShapeTool12, parallelLoopState) =>
                    {
                        if (rectangleF.IntersectsWith(cAMShapeTool12.CurrentLocation))
                        {
                            bool_0 = false;
                            parallelLoopState.Stop();
                        }
                    });
                    if (bool_0)
                    {
                        list_2 = ArrangeSetWithFallback(list_2, possibleQuantity, rectangleF, camCanvas, out SizeF sizeF_);
                        int num11 = possibleQuantity;
                        if (TryAddStrip(ref camCanvas, ref list_2, ref possibleQuantity, rectangleF, sizeF_))
                        {
                            if (possibleQuantity <= 0 || num11 == possibleQuantity)
                            {
                                break;
                            }
                            continue;
                        }
                        bool_0 = false;
                    }
                }
                if (bool_0)
                {
                    continue;
                }
                foreach (CAMShapeTool item in list_2)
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
            CAMShapeTool camshapeTool_ = (CAMShapeTool)camShapes.First().Clone();
            List<CAMShapeTool> otherCamShapes = [];
            List<CAMShapeTool> source = CloneNestingRotations(camshapeTool_);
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
                            NestingHelper.MoveShapeToAbosoluteLocation(otherCamShape, 0.0 - num, 0.0 - num);
                        }
                        else
                        {
                            NestingHelper.MoveShapeToAbosoluteLocation(otherCamShape, rectangleF.Right, rectangleF.Top);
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
                List<CAMShapeTool> list_0 = [];
                camShapes.ForEach(cAMShapeTool12 =>
                {
                    list_0.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                List<CAMShapeTool> list_1 = [];
                list.ForEach(cAMShapeTool12 =>
                {
                    list_1.Add((CAMShapeTool)cAMShapeTool12.Clone());
                });
                int num2 = RotationsAllowed();
                int num3 = cAMShapeTool3.Rotation - list_0[0].Rotation;
                if (num3 < 0)
                {
                    num3 = num2 + num3;
                }
                if (num3 != 0)
                {
                    RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(camShapes);
                    UnitPoint referencePoint = new(boundingRectangleLightCached.Left + (boundingRectangleLightCached.Width / 2.0), boundingRectangleLightCached.Top + (boundingRectangleLightCached.Height / 2.0));
                    for (int num4 = 0; num4 < list_0.Count; num4++)
                    {
                        int num5 = RotationAngleStep();
                        CAMShapeTool cAMShapeTool4 = list_0[num4];
                        cAMShapeTool4.RotateShape(num3 * num5, referencePoint);
                        cAMShapeTool4.Rotation += num3;
                        if (cAMShapeTool4.Rotation > num2)
                        {
                            cAMShapeTool4.Rotation -= num2;
                        }
                        CAMShapeTool cAMShapeTool5 = list_1[num4];
                        cAMShapeTool5.RotateShape(num3 * num5, referencePoint);
                        cAMShapeTool5.Rotation += num3;
                        if (cAMShapeTool5.Rotation > num2)
                        {
                            cAMShapeTool5.Rotation -= num2;
                        }
                    }
                }
                CAMShapeTool cAMShapeTool6 = list_0.First();
                UnitPoint offSet = new(cAMShapeTool3.CurrentLocation.Left - cAMShapeTool6.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - cAMShapeTool6.CurrentLocation.Top);
                for (int num6 = 0; num6 < list_0.Count; num6++)
                {
                    CAMShapeTool cAMShapeTool7 = list_0[num6];
                    cAMShapeTool7.Move(offSet);
                    cAMShapeTool7.UpdateMeasurements();
                    CAMShapeTool cAMShapeTool8 = list_1[num6];
                    cAMShapeTool8.Move(cAMShapeTool7.BoundingBoxCenter - cAMShapeTool8.BoundingBoxCenter);
                    cAMShapeTool8.UpdateMeasurements();
                }
                List<CAMShapeTool> list_2 = [];
                RectangleLight boundingRectangleLightCached2 = RectangleHelper.GetBoundingRectangleLightCached(placedShapes);
                double num7 = (boundingRectangleLightCached2.Left == leftMargin) ? 0.0 : boundingRectangleLightCached2.Left;
                double num8 = Math.Min(boundingRectangleLightCached2.Right, sheetArea.Right);
                ref RectangleF reference = ref otherRectangleF;
                reference = new RectangleF(num7, boundingRectangleLightCached2.Bottom + num, num8 + halfShapeSpacing, sheetArea.Bottom - boundingRectangleLightCached2.Bottom);
                for (int num9 = 0; num9 < list_0.Count; num9++)
                {
                    CAMShapeTool cAMShapeTool9 = list_0[num9];
                    CAMShapeTool thirdCamShape = list_1[num9];
                    if (!otherRectangleF.Contains(thirdCamShape.CurrentLocation))
                    {
                        continue;
                    }
                    bool flag2 = false;
                    for (int num10 = 0; num10 < placedShapes.Count; num10++)
                    {
                        CAMShapeTool cAMShapeTool10 = placedShapes[num10];
                        ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool10.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool9.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            flag2 = true;
                            break;
                        }
                    }
                    if (!flag2)
                    {
                        otherCamShapes.Add(cAMShapeTool9);
                        NestingHelper.MoveAndUpdateShape(ref thirdCamShape, thirdCamShape.DistanceOffset);
                        list_2.Add(thirdCamShape);
                    }
                }
                if (list_2.Count == 0)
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
                bool bool_0 = otherRectangleF.Height > cAMShapeTool3.CurrentLocation.Height && otherRectangleF.Width > cAMShapeTool3.CurrentLocation.Width;
                if (bool_0)
                {
                    _ = Parallel.ForEach(placedShapes, (cAMShapeTool12, parallelLoopState) =>
                    {
                        if (otherRectangleF.IntersectsWith(cAMShapeTool12.CurrentLocation))
                        {
                            bool_0 = false;
                            parallelLoopState.Stop();
                        }
                    });
                    if (bool_0)
                    {
                        list_2 = ArrangeSetWithFallback(list_2, possibleQuantity, otherRectangleF, camCanvas, out SizeF sizeF_);
                        int num11 = possibleQuantity;
                        if (TryAddStrip(ref camCanvas, ref list_2, ref possibleQuantity, otherRectangleF, sizeF_))
                        {
                            if (possibleQuantity <= 0 || num11 == possibleQuantity)
                            {
                                break;
                            }
                            continue;
                        }
                        bool_0 = false;
                    }
                }
                if (bool_0)
                {
                    continue;
                }
                foreach (CAMShapeTool item in list_2)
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
                int num4 = placedCount;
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
                int num6 = (num4 - placedCount) * camCanvas.CurrentSheetReplicateCount;
                placedCount = nestingShapeGroup2.PossibleQuantity - num6;
                ConsumeGroup(placedCount, nestingShapeGroup2, ref firstCamShapes);
                camShapes = UniqueShapesAtOrigin(firstCamShapes);
                _ = camShapes.RemoveAll(cAMShapeTool => cAMShapeTool.Id == camShape.Id);
            }
        }

        private List<CAMShapeTool> FillBesideRepeats(List<CAMShapeTool> firstCamShapes, double width, double height, int currentSheetReplicateCount, List<CAMShapeTool> secondCamShapes, bool bool_1, bool bool_2, out List<CAMShapeTool> thirdCamShapes)
        {
            double num = BoundingRectAngleStep();
            RectangleF rectangleF_ = sheetArea;
            rectangleF_.Inflate(halfShapeSpacing * 4.0, halfShapeSpacing * 4.0);
            List<List<CAMShapeTool>> list = [];
            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(firstCamShapes);
            UnitPoint unitPoint = new(boundingRectangleCached.Width / 2.0, boundingRectangleCached.Height / 2.0);
            List<CAMShapeTool> camShapes = [];
            int num2 = bool_1 ? 1 : 2;
            int num3 = bool_2 ? 1 : 2;
            for (int i = 0; i < num2; i++)
            {
                for (int j = 0; j < num3; j++)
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
            double double_12 = RectangleHelper.GetBoundingRectangle(camShapes).Area() - camShape.Area();
            _ = fourthCamShapes.RemoveAll(cAMShapeTool2 => cAMShapeTool2.Area() > double_12);
            List<CAMShapeTool> list_14 = [];
            list.ForEach(list_14.AddRange);
            int count = list_14.Count;
            thirdCamShapes = [];
            foreach (CAMShapeTool otherCamShape in fourthCamShapes)
            {
                CAMShapeTool thirdCamShape = (CAMShapeTool)otherCamShape.Clone();
                List<CAMShapeTool> list_15 = CloneAllRotations(thirdCamShape);
                List<CAMShapeTool> list4 = CloneNestingRotations(thirdCamShape);
                list_15 = NestingHelper.CreateRotations(list_15[0], num);
                list4 = NestingHelper.CreateRotations(list4[0], num);
                list_15 = NestingHelper.FilterRotations(list_15);
                list4 = [.. list4.Where(cAMShapeTool2 => list_15.FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.Rotation == cAMShapeTool2.Rotation) != null)];
                list4.ForEach(camshapeTool_4 =>
                {
                    NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_4, rectangleF.Left, rectangleF.Top);
                });
                bool flag = true;
                int num4 = Enumerable.Count(secondCamShapes, cAMShapeTool2 => cAMShapeTool2.Id == otherCamShape.Id);
                num4 /= currentSheetReplicateCount;
                while (flag)
                {
                    ThrowIfCancelled();
                    List<CAMShapeTool> list5 = [];
                    for (int index = 0; index < list4.Count; index++)
                    {
                        CAMShapeTool cAMShapeTool = list4[index];
                        if (TryMoveClear(list_14, cAMShapeTool, 0, rectangleF, rectangleF_) && (!bool_1 || !(cAMShapeTool.BoundingBox.Right > rectangleF.Right)))
                        {
                            if (list5.Count <= index)
                            {
                                list5.Add(cAMShapeTool);
                            }
                            else
                            {
                                list5[index] = cAMShapeTool;
                            }
                        }
                    }
                    if (flag = list5.Count > 0)
                    {
                        CAMShapeTool fourthCamShape = (from cAMShapeTool2 in list5
                                                       orderby cAMShapeTool2.CenterOfGravityPoint.XWhole, cAMShapeTool2.CenterOfGravityPoint.YWhole
                                                       select cAMShapeTool2).First();
                        thirdCamShape = (CAMShapeTool)list_15.First(cAMShapeTool2 => cAMShapeTool2.Rotation == fourthCamShape.Rotation).Clone();
                        UnitPoint otherUnitPoint = fourthCamShape.CenterOfGravityPoint - thirdCamShape.CenterOfGravityPoint;
                        NestingHelper.MoveAndUpdateShape(ref thirdCamShape, otherUnitPoint);
                        thirdCamShapes.Add((CAMShapeTool)fourthCamShape.Clone());
                        list_14.Add(thirdCamShape);
                        num4 -= currentSheetReplicateCount;
                        if (num4 < currentSheetReplicateCount)
                        {
                            break;
                        }
                    }
                }
            }
            return [.. list_14.Skip(count)];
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
                        double num4 = camShape.CurrentLocation.Left + num;
                        NestingHelper.MoveShapeToAbosoluteLocation(camShape, num4, firstRectangleF.Location.Y);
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
                        bool bool_ = currentStrips.Count == 1;
                        bool bool_2 = nestingCells.Count == 1;
                        if (flag || list == null || list.Count == 0)
                        {
                            list = FillBesideRepeats(thirdCamShapes, width, height, currentSheetReplicateCount, camShapes, bool_, bool_2, out otherCamShapes);
                        }
                        if (list.Count == 0)
                        {
                            return;
                        }
                        flag = false;
                    }
                    List<CAMShapeTool> collection = [.. @class.Shapes.Where(cAMShapeTool2 => !string.Equals(cAMShapeTool2.Id, id, StringComparison.Ordinal))];
                    List<CAMShapeTool> fourthCamShapes = [.. list];
                    List<CAMShapeTool> list5 = [.. otherCamShapes ?? throw new UnreachableException("list_11 has no value.")];
                    int num2 = -1;
                    List<CAMShapeTool> list6 = [.. fourthCamShapes.Distinct(new CAMShapeIDComparer())];
                    using (List<CAMShapeTool>.Enumerator enumerator = list6.GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            Func<CAMShapeTool, bool>? func = null;
                            Func<CAMShapeTool, bool>? func2 = null;
                            CAMShapeTool camShape = enumerator.Current;
                            func = cAMShapeTool2 => cAMShapeTool2.Id == camShape.Id;
                            int num3 = Enumerable.Count(camShapes, func);
                            int num4 = num3;
                            func2 = cAMShapeTool2 => cAMShapeTool2.Id == camShape.Id;
                            num3 = num4 / Enumerable.Count(fourthCamShapes, func2);
                            if (num2 == -1 || num2 > num3)
                            {
                                num2 = num3;
                            }
                        }
                    }
                    if (num2 > nestingCells.Count - num)
                    {
                        num2 = nestingCells.Count - num;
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
                        for (int num5 = 0; num5 < fourthCamShapes.Count; num5++)
                        {
                            CAMShapeTool cAMShapeTool = fourthCamShapes[num5];
                            CAMShapeTool otherCamShape = (CAMShapeTool)cAMShapeTool.Clone();
                            CAMShapeTool thirdCamShape = (CAMShapeTool)list5[num5].Clone();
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
                            num2 = 0;
                            num++;
                            break;
                        }
                        if (num2 == 0)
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
                    if (num2 == 0)
                    {
                        flag = true;
                        continue;
                    }
                    fourthCamShapes.InsertRange(0, collection);
                    list6 = [.. fourthCamShapes.Distinct(new CAMShapeIDComparer())];
                    using (List<CAMShapeTool>.Enumerator otherEnumerator = list6.GetEnumerator())
                    {
                        while (otherEnumerator.MoveNext())
                        {
                            Func<CAMShapeTool, bool>? func3 = null;
                            Func<CAMShapeTool, bool>? func4 = null;
                            CAMShapeTool fourthCamShape = otherEnumerator.Current;
                            func3 = cAMShapeTool2 => cAMShapeTool2.Id == fourthCamShape.Id;
                            int num7 = Enumerable.Count(camShapes, func3);
                            int num8 = num7;
                            func4 = cAMShapeTool2 => cAMShapeTool2.Id == fourthCamShape.Id;
                            num7 = num8 / Enumerable.Count(fourthCamShapes, func4);
                            if (num2 == -1 || num2 > num7)
                            {
                                num2 = num7;
                            }
                        }
                    }
                    if (num2 == 0)
                    {
                        flag = true;
                        list = null;
                    }
                }
            }
        }
    }
}
