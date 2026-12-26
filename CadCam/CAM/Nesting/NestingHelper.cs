using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.RotatingCalipers;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal static class NestingHelper
    {
        private static readonly List<List<CAMShapeTool>> rotationCache = [];
        private static RectangleF sheetRectangle;

        private static double VerticalScanDistance => 1.0 * CommonConstants.MMScan;

        private static double HorizontalScanDistance => 1.0 * CommonConstants.MMScan;

        private static double DistanceBetweenShapes { get; set; }

        private static RectangleF SheetRectangle
        {
            get => sheetRectangle;
            set => sheetRectangle = value;
        }

        public static void MoveAndUpdateShape(ref CAMShapeTool camShape, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(camShape);
            camShape.Move(unitPoint);
            camShape.DistanceOffset = new UnitPoint(0.0, 0.0);
            camShape.UpdateMeasurements();
        }

        public static void MoveAndUpdateShape(ref CloseShapeTool closeShape, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            closeShape.Move(unitPoint);
            closeShape.DistanceOffset = new UnitPoint(0.0, 0.0);
            closeShape.UpdateMeasurements();
        }

        public static void MoveShapesToZeroLocation(IEnumerable<CAMShapeTool> camShapes)
        {
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight([.. camShapes]);
            UnitPoint offSet = new(0.0 - boundingRectangleLight.Left, 0.0 - boundingRectangleLight.Top);
            ArgumentNullException.ThrowIfNull(camShapes);
            foreach (CAMShapeTool item in camShapes)
            {
                item.Move(offSet);
                item.DistanceOffset = new UnitPoint(0.0, 0.0);
                item.UpdateMeasurements();
            }
        }

        public static void MoveShapeTo(ref CAMShapeTool camShape, ref CAMShapeTool target)
        {
            ArgumentNullException.ThrowIfNull(camShape);
            RectangleF currentLocation = camShape.CurrentLocation;
            ArgumentNullException.ThrowIfNull(target);
            RectangleF targetLocation = target.CurrentLocation;
            camShape.MoveShape(new UnitPoint(0.0 - currentLocation.Left + targetLocation.Left, 0.0 - currentLocation.Top + targetLocation.Top));
        }

        public static void MoveShapeTo(ref CAMShapeTool camShape, ref CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(camShape);
            RectangleF currentLocation = camShape.CurrentLocation;
            ArgumentNullException.ThrowIfNull(closeShape);
            RectangleF targetLocation = closeShape.CurrentLocation;
            camShape.MoveShape(new UnitPoint(0.0 - currentLocation.Left + targetLocation.Left, 0.0 - currentLocation.Top + targetLocation.Top));
        }

        public static void MoveShapesCenterToSpecificLocation(ref List<CAMShapeTool> camShapes, UnitPoint boundingBoxCenter)
        {
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(camShapes);
            UnitPoint unitPoint = new(boundingRectangleLight.Left + (boundingRectangleLight.Width / 2.0), boundingRectangleLight.Top + (boundingRectangleLight.Height / 2.0));
            UnitPoint offSet = boundingBoxCenter - unitPoint;
            List<CAMShapeTool> list = [];
            ArgumentNullException.ThrowIfNull(camShapes);
            foreach (CAMShapeTool item in camShapes)
            {
                item.UpdateMeasurements();
                item.Move(offSet);
                item.DistanceOffset = new UnitPoint(0.0, 0.0);
                item.UpdateMeasurements();
                list.Add(item);
            }
        }

        public static void MoveShapesBySheetLeftBottomMargins(ICanvas canvas, UnitPoint unitPoint, bool applyInformers)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            CamCanvas camCanvas = (CamCanvas)canvas;
            List<CAMShapeTool> list = [.. camCanvas.DataModel.ActiveDrawingObjects.ToList().Cast<CAMShapeTool>()];
            UnitPoint offSet = new(0.0, 0.0);
            if (applyInformers)
            {
                List<CAMShapeTool> camShapes = [.. camCanvas.DataModel.InformerDrawingObjects.Cast<CAMShapeTool>()];
                if (camShapes.Count > 0)
                {
                    double minLeft = camShapes.Min(informer => informer.CurrentLocation.Left);
                    double minTop = camShapes.Min(informer => informer.CurrentLocation.Top);
                    if (0.0 - offSet.XWhole > minLeft)
                    {
                        offSet.XWhole = 0.0 - minLeft;
                    }
                    if (0.0 - offSet.YWhole > minTop)
                    {
                        offSet.YWhole = 0.0 - minTop;
                    }
                }
            }
            if (offSet.X.Round() == 0.0)
            {
                offSet.X = unitPoint.X;
            }
            if (offSet.Y.Round() == 0.0)
            {
                offSet.Y = unitPoint.Y;
            }
            foreach (CAMShapeTool item in list)
            {
                item.Move(offSet);
                item.UpdateMeasurements();
            }
            foreach (CAMShapeTool camShape in list)
            {
                camShape.CAMShapeParam.SetDirty(isDirty: true);
            }
            if (!applyInformers)
            {
                return;
            }
            List<UsedPortionTool> usedPortions = [.. camCanvas.DataModel.InformerDrawingObjects.Cast<UsedPortionTool>()];
            _ = new UnitPoint(camCanvas.ConfigurationSettings.SheetLeftMargin, camCanvas.ConfigurationSettings.SheetTopMargin);
            foreach (UsedPortionTool usedPortion in usedPortions)
            {
                usedPortion.Move(unitPoint);
                usedPortion.UpdateMeasurements();
            }
        }

        public static void MoveShapeToAbsoluteLocation(CAMShapeTool camShape, double left, double top)
        {
            ArgumentNullException.ThrowIfNull(camShape);
            PointF location = camShape.CurrentLocation.Location;
            UnitPoint offset = new(0.0 - location.X + left, 0.0 - location.Y + top);
            camShape.MoveShape(offset);
        }

        public static void MoveShapeToResolveIntersection(CAMShapeTool camShape, double verticalDistance, double verticalScanDistance)
        {
            ArgumentNullException.ThrowIfNull(camShape);
            camShape.MoveShape(new UnitPoint(0.0, (verticalDistance < verticalScanDistance) ? verticalScanDistance : verticalDistance));
        }

        public static void ClearRotationCache()
        {
            rotationCache.Clear();
        }

        public static bool IsShapeInsideSheet(ref RectangleF sheet, CAMShapeTool camShape)
        {
            ArgumentNullException.ThrowIfNull(camShape);
            return sheet.ContainsIn4Precision(camShape.CurrentLocation);
        }

        public static List<CAMShapeTool> GetCamshapePair(CAMShapeTool camShape, double distanceBetweenShapes, RectangleF sheet, int possibleQuantity, CancellationToken cancellationToken)
        {
            if (possibleQuantity < 2)
            {
                ArgumentNullException.ThrowIfNull(camShape);
                List<CAMShapeTool> list = [(CAMShapeTool)camShape.Clone()];
                List<CAMShapeTool> camShapes = list;
                MoveShapesToZeroLocation(camShapes);
                return camShapes;
            }
            DistanceBetweenShapes = distanceBetweenShapes;
            SheetRectangle = sheet;
            List<CAMShapeTool> candidates = GetPairCandidates(camShape);
            if (candidates.Count > 1)
            {
                List<CAMShapeTool> pair = CreatePairWith180Angle(candidates[0], candidates[1], DistanceBetweenShapes, cancellationToken);
                MoveShapesToZeroLocation(pair);
                RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(pair);
                RectangleF turnedRectangle = new(boundingRectangle.Location, new SizeF(boundingRectangle.Height, boundingRectangle.Width));
                if (!SheetRectangle.Contains(boundingRectangle) && !SheetRectangle.Contains(turnedRectangle))
                {
                    ArgumentNullException.ThrowIfNull(camShape);
                    List<CAMShapeTool> single = [(CAMShapeTool)camShape.Clone()];
                    return single;
                }
                return pair;
            }
            MoveShapesToZeroLocation(candidates);
            return candidates;
        }

        public static List<CAMShapeTool> CreatePairWith180Angle(CAMShapeTool camShape, CAMShapeTool secondShape, double distanceBetweenShapes, CancellationToken cancellationToken)
        {
            UnitPoint distanceOffset = new(0.0, 0.0);
            double horizontalScanDistance = HorizontalScanDistance;
            ArgumentNullException.ThrowIfNull(camShape);
            CAMShapeTool first = (CAMShapeTool)camShape.Clone();
            ArgumentNullException.ThrowIfNull(secondShape);
            CAMShapeTool second = (CAMShapeTool)secondShape.Clone();
            double num = distanceBetweenShapes / 2.0;
            CAMShapeTool offsetShape = ShapeOffsetHelper.OffsetCamShapeTest(first, num, out bool isOffset);
            if (!isOffset)
            {
                List<CAMShapeTool> list = [first];
                return list;
            }
            CloseShapeTool fixedOutline = offsetShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            CloseShapeTool? moving = ShapeOffsetHelper.CloseShapeOffsetTestAlgo(num, bool0: false, (CloseShapeTool)second.CAMShapeParam.RequireClosedShapeOuterLayer().Clone(), canResolveLoop: false) as CloseShapeTool;
            UnitPoint unitPoint = new(0.0 - (moving ?? throw new UnreachableException("moving has no value.")).CurrentLocation.Left, 0.0 - moving.CurrentLocation.Height);
            moving.Move(unitPoint);
            moving.DistanceOffset = distanceOffset;
            moving.UpdateMeasurements();
            double fineStep = (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394;
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(moving, fixedOutline);
            while (true)
            {
                if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }
                    moving.MoveShape(new UnitPoint(0.0, horizontalScanDistance));
                    manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(moving, fixedOutline);
                    continue;
                }
                while (true)
                {
                    if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        if (cancellationToken.IsCancellationRequested)
                        {
                            break;
                        }
                        moving.MoveShape(new UnitPoint(0.0, 0.0 - fineStep));
                        manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(moving, fixedOutline);
                        continue;
                    }
                    CloseShapeTool candidate = (CloseShapeTool)moving.Clone();
                    candidate.Move(moving.DistanceOffset);
                    candidate.DistanceOffset = distanceOffset;
                    candidate.UpdateMeasurements();
                    RectangleF bestBounds = RectangleF.Union(fixedOutline.CurrentLocation, candidate.CurrentLocation);
                    CloseShapeTool? best = candidate;
                    moving.MoveShape(new UnitPoint(offsetShape.CurrentLocation.Left, offsetShape.CurrentLocation.Height + (offsetShape.CurrentLocation.Top - moving.CurrentLocation.Top)));
                    manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(moving, fixedOutline);
                    while (true)
                    {
                        if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            if (cancellationToken.IsCancellationRequested)
                            {
                                break;
                            }
                            moving.MoveShape(new UnitPoint(0.0, 0.0 - horizontalScanDistance));
                            manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(moving, fixedOutline);
                            continue;
                        }
                        while (true)
                        {
                            if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                            {
                                if (cancellationToken.IsCancellationRequested)
                                {
                                    break;
                                }
                                moving.MoveShape(new UnitPoint(0.0, fineStep));
                                manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(moving, fixedOutline);
                                continue;
                            }
                            CloseShapeTool turnedCandidate = (CloseShapeTool)moving.Clone();
                            turnedCandidate.Move(moving.DistanceOffset);
                            turnedCandidate.DistanceOffset = distanceOffset;
                            turnedCandidate.UpdateMeasurements();
                            RectangleF rectangleF = RectangleF.Union(fixedOutline.CurrentLocation, turnedCandidate.CurrentLocation);
                            if (rectangleF.Area() < bestBounds.Area())
                            {
                                best = turnedCandidate;
                                bestBounds = rectangleF;
                            }
                            moving.UpdateMeasurements();
                            UnitPoint startOffset = new(offsetShape.CurrentLocation.Left - moving.CurrentLocation.Left, offsetShape.CurrentLocation.Top - moving.CurrentLocation.Top);
                            startOffset = new UnitPoint(offsetShape.CurrentLocation.Left - moving.CurrentLocation.Width, 0.0);
                            MoveAndUpdateShape(ref moving, startOffset);
                            double bestCount = CountFitsOnSheet(bestBounds, SheetRectangle);
                            double count = 0.0;
                            RectangleF bestLocation = RectangleF.Null;
                            while (moving.CurrentLocation.Left < first.CurrentLocation.Right)
                            {
                                if (!cancellationToken.IsCancellationRequested)
                                {
                                    double collisionLeft = 0.0;
                                    if (TryResolveCollision(fixedOutline, moving, cancellationToken))
                                    {
                                        collisionLeft = moving.CurrentLocation.Left;
                                        rectangleF = RectangleF.Union(fixedOutline.CurrentLocation, moving.CurrentLocation);
                                        count = CountFitsOnSheet(rectangleF, SheetRectangle);
                                        if (count > bestCount)
                                        {
                                            CompactLeft(fixedOutline, moving, distanceBetweenShapes);
                                            MoveAndUpdateShape(ref moving, moving.DistanceOffset);
                                            best = (CloseShapeTool)moving.Clone();
                                            bestBounds = rectangleF;
                                            bestCount = count;
                                            bestLocation = moving.CurrentLocation;
                                        }
                                        else if (rectangleF.Area() < bestBounds.Area())
                                        {
                                            CompactLeft(fixedOutline, moving, distanceBetweenShapes);
                                            MoveAndUpdateShape(ref moving, moving.DistanceOffset);
                                            best = (CloseShapeTool)moving.Clone();
                                            bestBounds = rectangleF;
                                            bestCount = count;
                                            bestLocation = moving.CurrentLocation;
                                        }
                                    }
                                    double backtrack = 0.0;
                                    if (collisionLeft > moving.CurrentLocation.Left)
                                    {
                                        backtrack = collisionLeft - moving.CurrentLocation.Left;
                                    }
                                    unitPoint = new UnitPoint(HorizontalScanDistance + backtrack, offsetShape.CurrentLocation.Top - moving.CurrentLocation.Top);
                                    moving.MoveShape(unitPoint);
                                    if (moving.CurrentLocation.Left > first.CurrentLocation.Left)
                                    {
                                        rectangleF = RectangleF.Union(fixedOutline.CurrentLocation, moving.CurrentLocation);
                                        count = CountFitsOnSheet(rectangleF, SheetRectangle);
                                        if (!(count > bestCount) && rectangleF.Area() < bestBounds.Area())
                                        {
                                            break;
                                        }
                                    }
                                    continue;
                                }
                                return [];
                            }
                            RectangleF pairBounds = RectangleF.Union(offsetShape.CurrentLocation, best.CurrentLocation);
                            UnitPoint offSet = new(0.0 - pairBounds.Left, 0.0 - pairBounds.Top);
                            offsetShape.Move(offSet);
                            offsetShape.DistanceOffset = distanceOffset;
                            offsetShape.UpdateMeasurements();
                            best.Move(offSet);
                            best.DistanceOffset = distanceOffset;
                            best.UpdateMeasurements();
                            UnitPoint centerOffset = offsetShape.BoundingBoxCenter - first.BoundingBoxCenter;
                            bool alignByGravity = false;
                            if (offsetShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOn(offsetShape.BoundingBoxCenter, isAllPoints: false))
                            {
                                centerOffset = offsetShape.CenterOfGravityPoint - first.CenterOfGravityPoint;
                                alignByGravity = true;
                            }
                            first.Move(centerOffset);
                            first.DistanceOffset = new UnitPoint(0.0, 0.0);
                            first.UpdateMeasurements();
                            second.UpdateMeasurements();
                            UnitPoint bestCenter = new(best.CurrentLocation.Left + (best.CurrentLocation.Width / 2.0), best.CurrentLocation.Top + (best.CurrentLocation.Height / 2.0));
                            centerOffset = bestCenter - second.BoundingBoxCenter;
                            if (alignByGravity)
                            {
                                centerOffset = best.CenterOfGravityPoint - second.CenterOfGravityPoint;
                            }
                            second.Move(centerOffset);
                            second.DistanceOffset = new UnitPoint(0.0, 0.0);
                            second.UpdateMeasurements();
                            List<CAMShapeTool> camShapes = [first, second];
                            List<CAMShapeTool> source = camShapes;
                            source = [.. source.OrderBy(shape => shape.CurrentLocation.Location.Y)];
                            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(source);
                            RectangleF currentLocation = source[0].CurrentLocation;
                            double boundsArea = boundingRectangleLight.Width * boundingRectangleLight.Height;
                            double arrayArea = currentLocation.Width * 2.0 * currentLocation.Height;
                            List<CAMShapeTool> lowest = [source[0]];
                            SizeF sizeForCopyAsArray = CopyAsArrayHelper.GetSizeForCopyAsArray(lowest);
                            RectangleF boundingBox = source[0].BoundingBox;
                            if (sizeForCopyAsArray.Width + boundingBox.Width > SheetRectangle.Width)
                            {
                                sizeForCopyAsArray.Width = boundingBox.Width;
                            }
                            if (sizeForCopyAsArray.Height + boundingBox.Height > SheetRectangle.Height)
                            {
                                sizeForCopyAsArray.Height = boundingBox.Height;
                            }
                            arrayArea = (!(sizeForCopyAsArray.Width < sizeForCopyAsArray.Height)) ? (currentLocation.Width * (currentLocation.Height + (sizeForCopyAsArray.Height - (distanceBetweenShapes * 2.0)))) : ((currentLocation.Width + (sizeForCopyAsArray.Width - (distanceBetweenShapes * 2.0))) * currentLocation.Height);
                            if (!(arrayArea.RoundToSmallPrecision() > boundsArea.RoundToSmallPrecision()))
                            {
                                List<CAMShapeTool> single = [first];
                                return single;
                            }
                            return source;
                        }
                        return [];
                    }
                    return [];
                }
                return [];
            }
            return [];
        }

        private static double CountFitsOnSheet(RectangleF part, RectangleF sheet)
        {
            double upright = Math.Floor(sheet.Width / part.Width) * Math.Floor(sheet.Height / part.Height);
            double turned = Math.Floor(sheet.Width / part.Height) * Math.Floor(sheet.Height / part.Width);
            return !(upright > turned) ? turned : upright;
        }

        private static bool TryResolveCollision(CloseShapeTool fixedShape, CloseShapeTool movingShape, CancellationToken cancellationToken)
        {
            ShapeIntersectionResult collision = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(fixedShape, movingShape);
            if (collision.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
            {
                while (collision.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                {
                    if (!cancellationToken.IsCancellationRequested)
                    {
                        movingShape.MoveShape(new UnitPoint(0.0, (collision.VerticalDistance < VerticalScanDistance) ? VerticalScanDistance : collision.VerticalDistance));
                        if (!SheetRectangle.ContainsIn4Precision(movingShape.CurrentLocation))
                        {
                            double nextLeft = movingShape.CurrentLocation.Left + HorizontalScanDistance;
                            PointF location = movingShape.CurrentLocation.Location;
                            UnitPoint offset = new(0.0 - location.X + nextLeft, 0.0 - location.Y + SheetRectangle.Location.Y);
                            movingShape.MoveShape(offset);
                        }
                        if (movingShape.CurrentLocation.Right <= SheetRectangle.Right)
                        {
                            collision = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(fixedShape, movingShape);
                            continue;
                        }
                        return false;
                    }
                    return false;
                }
            }
            return true;
        }

        private static void CompactLeft(CloseShapeTool fixedShape, CloseShapeTool movingShape, double distanceBetweenShapes)
        {
            double step = (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394;
            RectangleF sheetRectangle = SheetRectangle;
            sheetRectangle.Inflate(distanceBetweenShapes, distanceBetweenShapes);
            bool isTouching = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(fixedShape, movingShape).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
            UnitPoint offset;
            while (!isTouching)
            {
                offset = new UnitPoint(0.0 - step, 0.0);
                movingShape.MoveShape(offset);
                if (!sheetRectangle.ContainsIn4Precision(movingShape.CurrentLocation))
                {
                    break;
                }
                isTouching = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(fixedShape, movingShape).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
            }
            offset = new UnitPoint(step, 0.0);
            movingShape.MoveShape(offset);
        }

        private static List<CAMShapeTool> GetPairCandidates(CAMShapeTool source)
        {
            List<CAMShapeTool> list = [];
            List<CAMShapeTool> rotations = GetRealRotation(source);
            FilterRotations(ref rotations, SheetRectangle);
            if (rotations.Count == 0)
            {
                List<CAMShapeTool> single = [source];
                return single;
            }
            rotations.ForEach(rotation =>
            {
                MoveAndUpdateShape(ref rotation, new UnitPoint(0.0 - rotation.CurrentLocation.Left, 0.0 - rotation.CurrentLocation.Top));
            });
            if (rotations.Count == 1)
            {
                List<CAMShapeTool> only = [rotations[0]];
                return only;
            }
            int optimumRotation = FindOptimumRotation(rotations);
            CAMShapeTool optimum = rotations.Find(shape => shape.Rotation == optimumRotation) ?? throw new UnreachableException("The optimum rotation has no shape.");
            list.Add(optimum);
            CAMShapeTool? opposite = rotations.FirstOrDefault(shape => Math.Abs(shape.RotationAngle - optimum.RotationAngle).Round() == 180.0);
            if (opposite != null)
            {
                list.Add(opposite);
            }
            return list;
        }

        public static List<CAMShapeTool> GetRealRotation(CAMShapeTool camShape)
        {
            _ = rotationCache.RemoveAll(entry => entry.Count == 0);
            List<CAMShapeTool>? list = null;
            if (rotationCache.Any(entry => (entry.FirstOrDefault() ?? throw new UnreachableException("FirstOrDefault has no value.")).Id == camShape.Id))
            {
                list = [.. rotationCache.FirstOrDefault(entry => (entry.FirstOrDefault() ?? throw new UnreachableException("FirstOrDefault has no value.")).Id == camShape.Id) ?? throw new UnreachableException("Id has no value.")];
            }
            else
            {
                list = CreateRotations(camShape);
                if (list.Count > 0)
                {
                    rotationCache.Add(list);
                }
            }
            return list;
        }

        public static void FilterRotations(ref List<CAMShapeTool> camShapes, RectangleF sheet)
        {
            camShapes = FilterRotations(camShapes);
            _ = camShapes.RemoveAll(camShape => camShape.BoundingBox.Width > sheet.Width || camShape.BoundingBox.Height > sheet.Height);
        }

        public static List<CAMShapeTool> FilterRotations(List<CAMShapeTool> camShapes)
        {
            ArgumentNullException.ThrowIfNull(camShapes);
            if (camShapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(camShapes[0].CenterOfGravityPoint))
            {
                for (int i = 0; i < camShapes.Count; i++)
                {
                    CAMShapeTool kept = camShapes[i];
                    kept.MoveShape(new UnitPoint(0.0 - kept.CurrentLocation.Left, 0.0 - kept.CurrentLocation.Top));
                    for (int j = i + 1; j < camShapes.Count; j++)
                    {
                        CAMShapeTool other = camShapes[j];
                        other.MoveShape(new UnitPoint(0.0 - other.CurrentLocation.Left, 0.0 - other.CurrentLocation.Top));
                        if (!(PointHelper.Distance(kept.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint, other.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint).Round(3) > 0.1))
                        {
                            _ = camShapes.Remove(other);
                            j = i;
                        }
                    }
                }
            }
            return camShapes;
        }

        public static int FindOptimumRotation(IEnumerable<CAMShapeTool> camShapes)
        {
            IEnumerable<int> byIndex = from shape in camShapes
                                       where shape.ShapeIndex != -1
                                       orderby shape.ShapeIndex, shape.HoleIndex, shape.CenterOfGravityPoint.XWhole, shape.CenterOfGravityPoint.YWhole
                                       select shape.Rotation;
            using (IEnumerator<int> enumerator = byIndex.GetEnumerator())
            {
                if (enumerator.MoveNext())
                {
                    return enumerator.Current;
                }
            }
            IEnumerable<int> byPosition = from shape in camShapes
                                          orderby shape.CenterOfGravityPoint.XWhole.Round(), shape.CenterOfGravityPoint.YWhole.Round()
                                          select shape.Rotation;
            using IEnumerator<int> otherEnumerator = byPosition.GetEnumerator();
            return otherEnumerator.MoveNext() ? otherEnumerator.Current : -1;
        }

        public static List<CAMShapeTool> CreateRotations(CAMShapeTool camShape)
        {
            int rotationAngleDiff = GetRotationAngleDiff();
            return CreateRotations(camShape, rotationAngleDiff);
        }

        public static List<CAMShapeTool> CreateRotations(CAMShapeTool camShape, double angleStep)
        {
            List<CAMShapeTool> list = [];
            ArgumentNullException.ThrowIfNull(camShape);
            UnitPoint boundingBoxCenter = camShape.BoundingBoxCenter;
            double count = 360.0 / angleStep;
            for (int i = 1; i <= count; i++)
            {
                double angle = angleStep * (i - 1);
                if (double.IsNaN(angle))
                {
                    break;
                }
                list.Add(CAMShapeTool.NewRotation(camShape, angle, boundingBoxCenter, i));
            }
            return list;
        }

        public static void AddRotationsToRealShapes(CAMShapeTool camShape)
        {
            List<CAMShapeTool> list = CreateRotations(camShape);
            if (list.Count > 0)
            {
                rotationCache.Add(list);
            }
        }

        public static CAMShapeTool GetBestRotation(CAMShapeTool camShape)
        {
            ArgumentNullException.ThrowIfNull(camShape);
            return GetUprightRotation(camShape);
        }

        private static CAMShapeTool GetUprightRotation(CAMShapeTool camShape)
        {
            if (ApplicationInfo.IsPipeCAM())
            {
                return GetUprightPipeRotation(camShape);
            }
            UnitPoint boundingBoxCenter = camShape.BoundingBoxCenter;
            CAMShapeTool upright = (CAMShapeTool)camShape.Clone();
            RectangleF boundingBox = upright.BoundingBox;
            _ = RectangleHelper.GetRectangleTool(boundingBox);
            _ = upright.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint;
            CloseShapeTool outline = (CloseShapeTool)upright.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            OBBData? orientedBox = CCOMBBGenerator.CreateOrientedBoundingBox(outline.CloseShapeParam.DrawingObjects);
            if (orientedBox?.OBB == null || orientedBox.OBB.Count < 4)
            {
                return upright;
            }

            double firstSide = PointHelper.Distance(orientedBox.OBB[0], orientedBox.OBB[1]);
            double secondSide = PointHelper.Distance(orientedBox.OBB[0], orientedBox.OBB[3]);
            double longSideAngle = !firstSide.GreaterThanInP4(secondSide) ? LineHelper.LineAngle(orientedBox.OBB[0], orientedBox.OBB[3]) : LineHelper.LineAngle(orientedBox.OBB[0], orientedBox.OBB[1]);
            int verticalAngle = 90;
            if (longSideAngle != 90.0)
            {
                double rotationAngleAdjusted = verticalAngle - longSideAngle;
                outline.RotateShape(rotationAngleAdjusted, boundingBoxCenter);
                UnitPoint centerOfGravityPoint = outline.CenterOfGravityPoint;
                outline.RotateShape(180.0, boundingBoxCenter);
                UnitPoint turnedGravity = outline.CenterOfGravityPoint;
                if (centerOfGravityPoint.YWhole.GreaterThanInP4(turnedGravity.YWhole))
                {
                    rotationAngleAdjusted += 180.0;
                }
                upright = CAMShapeTool.NewRotation(camShape, rotationAngleAdjusted, boundingBoxCenter, (int)rotationAngleAdjusted);
                upright.Rotation = 1;
                upright.RotationAngle = 0.0;
                upright.RotationAngleAdjusted = rotationAngleAdjusted;
                upright.UpdateMeasurements();
            }
            return upright;
        }

        private static CAMShapeTool GetUprightPipeRotation(CAMShapeTool camShape)
        {
            UnitPoint boundingBoxCenter = camShape.BoundingBoxCenter;
            CloseShapeTool outline = (CloseShapeTool)camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            UnitPoint centerOfGravityPoint = outline.CenterOfGravityPoint;
            int angle = 0;
            outline.RotateShape(180.0, boundingBoxCenter);
            UnitPoint turnedGravity = outline.CenterOfGravityPoint;
            if (centerOfGravityPoint.YWhole.GreaterThanInP4(turnedGravity.YWhole))
            {
                CAMShapeTool rotated = CAMShapeTool.NewRotation(camShape, angle, boundingBoxCenter, angle);
                rotated.Rotation = 1;
                rotated.RotationAngle = 0.0;
                rotated.RotationAngleAdjusted = angle;
                rotated.UpdateMeasurements();
                return rotated;
            }
            camShape.Rotation = 1;
            camShape.RotationAngle = 0.0;
            camShape.RotationAngleAdjusted = 0.0;
            return camShape;
        }

        public static int GetNumberOfRotationsAllowed()
        {
            return !ApplicationInfo.IsPipeCAM() ? 4 : 2;
        }

        public static int GetRotationAngleDiffInsideBoundingRect()
        {
            return !ApplicationInfo.IsPipeCAM() ? 45 : 180;
        }

        public static int GetRotationAngleDiff()
        {
            return !ApplicationInfo.IsPipeCAM() ? 90 : 180;
        }

    }
}
