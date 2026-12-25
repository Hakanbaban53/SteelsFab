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
        private static readonly List<List<CAMShapeTool>> list_0 = [];
        private static RectangleF rectangleF_0;

        private static double VerticalScanDistance => 1.0 * CommonConstants.MMScan;

        private static double HorizontalScanDistance => 1.0 * CommonConstants.MMScan;

        private static double DistanceBetweenShapes { get; set; }

        private static RectangleF SheetRectangle
        {
            get => rectangleF_0;
            set => rectangleF_0 = value;
        }

        public static void MoveAndUpdateShape(ref CAMShapeTool camshapeTool0, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            camshapeTool0.Move(unitPoint);
            camshapeTool0.DistanceOffset = new UnitPoint(0.0, 0.0);
            camshapeTool0.UpdateMeasurements();
        }

        public static void MoveAndUpdateShape(ref CloseShapeTool closeShape, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            closeShape.Move(unitPoint);
            closeShape.DistanceOffset = new UnitPoint(0.0, 0.0);
            closeShape.UpdateMeasurements();
        }

        public static void MoveShapesToZeroLocation(IEnumerable<CAMShapeTool> ienumerable0)
        {
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight([.. ienumerable0]);
            UnitPoint offSet = new(0.0 - boundingRectangleLight.Left, 0.0 - boundingRectangleLight.Top);
            ArgumentNullException.ThrowIfNull(ienumerable0);
            foreach (CAMShapeTool item in ienumerable0)
            {
                item.Move(offSet);
                item.DistanceOffset = new UnitPoint(0.0, 0.0);
                item.UpdateMeasurements();
            }
        }

        public static void MoveShapeTo(ref CAMShapeTool camshapeTool0, ref CAMShapeTool camshapeTool1)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            RectangleF currentLocation = camshapeTool0.CurrentLocation;
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            RectangleF currentLocation2 = camshapeTool1.CurrentLocation;
            camshapeTool0.MoveShape(new UnitPoint(0.0 - currentLocation.Left + currentLocation2.Left, 0.0 - currentLocation.Top + currentLocation2.Top));
        }

        public static void MoveShapeTo(ref CAMShapeTool camshapeTool0, ref CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            RectangleF currentLocation = camshapeTool0.CurrentLocation;
            ArgumentNullException.ThrowIfNull(closeShape);
            RectangleF currentLocation2 = closeShape.CurrentLocation;
            camshapeTool0.MoveShape(new UnitPoint(0.0 - currentLocation.Left + currentLocation2.Left, 0.0 - currentLocation.Top + currentLocation2.Top));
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

        public static void MoveShapesBySheetLeftBottomMargins(ICanvas icanvas0, UnitPoint unitPoint, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(icanvas0);
            CamCanvas wPFCamCanvas = (CamCanvas)icanvas0;
            List<CAMShapeTool> list = [.. wPFCamCanvas.DataModel.ActiveDrawingObjects.ToList().Cast<CAMShapeTool>()];
            UnitPoint offSet = new(0.0, 0.0);
            if (bool0)
            {
                List<CAMShapeTool> camShapes = [.. wPFCamCanvas.DataModel.InformerDrawingObjects.Cast<CAMShapeTool>()];
                if (camShapes.Count > 0)
                {
                    double num = camShapes.Min(camshapeTool_0 => camshapeTool_0.CurrentLocation.Left);
                    double num2 = camShapes.Min(camshapeTool_0 => camshapeTool_0.CurrentLocation.Top);
                    if (0.0 - offSet.XWhole > num)
                    {
                        offSet.XWhole = 0.0 - num;
                    }
                    if (0.0 - offSet.YWhole > num2)
                    {
                        offSet.YWhole = 0.0 - num2;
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
            if (!bool0)
            {
                return;
            }
            List<UsedPortionTool> usedPortions = [.. wPFCamCanvas.DataModel.InformerDrawingObjects.Cast<UsedPortionTool>()];
            _ = new UnitPoint(wPFCamCanvas.ConfigurationSettings.SheetLeftMargin, wPFCamCanvas.ConfigurationSettings.SheetTopMargin);
            foreach (UsedPortionTool usedPortion in usedPortions)
            {
                usedPortion.Move(unitPoint);
                usedPortion.UpdateMeasurements();
            }
        }

        public static void MoveShapeToAbosoluteLocation(CAMShapeTool camshapeTool0, double double1, double double2)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            PointF location = camshapeTool0.CurrentLocation.Location;
            UnitPoint unitPoint_ = new(0.0 - location.X + double1, 0.0 - location.Y + double2);
            camshapeTool0.MoveShape(unitPoint_);
        }

        public static void MoveShapeToResolveIntersection(CAMShapeTool camshapeTool0, double verticalDistance, double verticalScanDistance)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            camshapeTool0.MoveShape(new UnitPoint(0.0, (verticalDistance < verticalScanDistance) ? verticalScanDistance : verticalDistance));
        }

        public static void ResetClass()
        {
            list_0.Clear();
        }

        public static bool IsShapeInsideSheet(ref RectangleF rectangleF1, CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            return rectangleF1.ContainsIn4Precision(camshapeTool0.CurrentLocation);
        }

        public static List<CAMShapeTool> GetCamshapePair(CAMShapeTool camshapeTool0, double distanceBetweenShapes, RectangleF rectangleF1, int possibleQuantity, CancellationToken cancellationToken0)
        {
            if (possibleQuantity < 2)
            {
                ArgumentNullException.ThrowIfNull(camshapeTool0);
                List<CAMShapeTool> list = [(CAMShapeTool)camshapeTool0.Clone()];
                List<CAMShapeTool> camShapes = list;
                MoveShapesToZeroLocation(camShapes);
                return camShapes;
            }
            DistanceBetweenShapes = distanceBetweenShapes;
            SheetRectangle = rectangleF1;
            List<CAMShapeTool> otherCamShapes = Smethod5(camshapeTool0);
            if (otherCamShapes.Count > 1)
            {
                List<CAMShapeTool> thirdCamShapes = CreatePairWith180Angle(otherCamShapes[0], otherCamShapes[1], DistanceBetweenShapes, cancellationToken0);
                MoveShapesToZeroLocation(thirdCamShapes);
                RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(thirdCamShapes);
                RectangleF rectangleF = new(boundingRectangle.Location, new SizeF(boundingRectangle.Height, boundingRectangle.Width));
                if (!SheetRectangle.Contains(boundingRectangle) && !SheetRectangle.Contains(rectangleF))
                {
                    ArgumentNullException.ThrowIfNull(camshapeTool0);
                    List<CAMShapeTool> fourthCamShapes = [(CAMShapeTool)camshapeTool0.Clone()];
                    return fourthCamShapes;
                }
                return thirdCamShapes;
            }
            MoveShapesToZeroLocation(otherCamShapes);
            return otherCamShapes;
        }

        public static List<CAMShapeTool> CreatePairWith180Angle(CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1, double distanceBetweenShapes, CancellationToken cancellationToken0)
        {
            UnitPoint distanceOffset = new(0.0, 0.0);
            double horizontalScanDistance = HorizontalScanDistance;
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool0.Clone();
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)camshapeTool1.Clone();
            double num = distanceBetweenShapes / 2.0;
            CAMShapeTool cAMShapeTool3 = ShapeOffsetHelper.OffsetCamShapeTest(cAMShapeTool, num, out bool bool_);
            if (!bool_)
            {
                List<CAMShapeTool> list = [cAMShapeTool];
                return list;
            }
            CloseShapeTool closedShapeOuterLayer = cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer();
            CloseShapeTool? closeShapeTool_ = ShapeOffsetHelper.CloseShapeOffsetTestAlgo(num, bool0: false, (CloseShapeTool)cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().Clone(), canResolveLoop: false) as CloseShapeTool;
            UnitPoint unitPoint = new(0.0 - (closeShapeTool_ ?? throw new UnreachableException("closeShapeTool_ has no value.")).CurrentLocation.Left, 0.0 - closeShapeTool_.CurrentLocation.Height);
            closeShapeTool_.Move(unitPoint);
            closeShapeTool_.DistanceOffset = distanceOffset;
            closeShapeTool_.UpdateMeasurements();
            double num2 = (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394;
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
            while (true)
            {
                if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    if (cancellationToken0.IsCancellationRequested)
                    {
                        break;
                    }
                    closeShapeTool_.MoveShape(new UnitPoint(0.0, horizontalScanDistance));
                    manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
                    continue;
                }
                while (true)
                {
                    if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        if (cancellationToken0.IsCancellationRequested)
                        {
                            break;
                        }
                        closeShapeTool_.MoveShape(new UnitPoint(0.0, 0.0 - num2));
                        manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
                        continue;
                    }
                    CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_.Clone();
                    closeShapeTool.Move(closeShapeTool_.DistanceOffset);
                    closeShapeTool.DistanceOffset = distanceOffset;
                    closeShapeTool.UpdateMeasurements();
                    RectangleF firstRectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool.CurrentLocation);
                    CloseShapeTool? closeShape = closeShapeTool;
                    closeShapeTool_.MoveShape(new UnitPoint(cAMShapeTool3.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Height + (cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top)));
                    manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
                    while (true)
                    {
                        if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            if (cancellationToken0.IsCancellationRequested)
                            {
                                break;
                            }
                            closeShapeTool_.MoveShape(new UnitPoint(0.0, 0.0 - horizontalScanDistance));
                            manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
                            continue;
                        }
                        while (true)
                        {
                            if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                            {
                                if (cancellationToken0.IsCancellationRequested)
                                {
                                    break;
                                }
                                closeShapeTool_.MoveShape(new UnitPoint(0.0, num2));
                                manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
                                continue;
                            }
                            CloseShapeTool otherCloseShape = (CloseShapeTool)closeShapeTool_.Clone();
                            otherCloseShape.Move(closeShapeTool_.DistanceOffset);
                            otherCloseShape.DistanceOffset = distanceOffset;
                            otherCloseShape.UpdateMeasurements();
                            RectangleF rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, otherCloseShape.CurrentLocation);
                            if (rectangleF.Area() < firstRectangleF.Area())
                            {
                                closeShape = otherCloseShape;
                                firstRectangleF = rectangleF;
                            }
                            closeShapeTool_.UpdateMeasurements();
                            UnitPoint unitPoint_ = new(cAMShapeTool3.CurrentLocation.Left - closeShapeTool_.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
                            unitPoint_ = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - closeShapeTool_.CurrentLocation.Width, 0.0);
                            MoveAndUpdateShape(ref closeShapeTool_, unitPoint_);
                            double num3 = Smethod1(firstRectangleF, SheetRectangle);
                            double num4 = 0.0;
                            RectangleF otherRectangleF = RectangleF.Null;
                            while (closeShapeTool_.CurrentLocation.Left < cAMShapeTool.CurrentLocation.Right)
                            {
                                if (!cancellationToken0.IsCancellationRequested)
                                {
                                    double left = 0.0;
                                    if (Smethod3(closedShapeOuterLayer, closeShapeTool_, cancellationToken0))
                                    {
                                        left = closeShapeTool_.CurrentLocation.Left;
                                        rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool_.CurrentLocation);
                                        num4 = Smethod1(rectangleF, SheetRectangle);
                                        if (num4 > num3)
                                        {
                                            Smethod4(closedShapeOuterLayer, closeShapeTool_, distanceBetweenShapes);
                                            MoveAndUpdateShape(ref closeShapeTool_, closeShapeTool_.DistanceOffset);
                                            closeShape = (CloseShapeTool)closeShapeTool_.Clone();
                                            firstRectangleF = rectangleF;
                                            num3 = num4;
                                            otherRectangleF = closeShapeTool_.CurrentLocation;
                                        }
                                        else if (rectangleF.Area() < firstRectangleF.Area())
                                        {
                                            Smethod4(closedShapeOuterLayer, closeShapeTool_, distanceBetweenShapes);
                                            MoveAndUpdateShape(ref closeShapeTool_, closeShapeTool_.DistanceOffset);
                                            closeShape = (CloseShapeTool)closeShapeTool_.Clone();
                                            firstRectangleF = rectangleF;
                                            num3 = num4;
                                            otherRectangleF = closeShapeTool_.CurrentLocation;
                                        }
                                    }
                                    double num6 = 0.0;
                                    if (left > closeShapeTool_.CurrentLocation.Left)
                                    {
                                        num6 = left - closeShapeTool_.CurrentLocation.Left;
                                    }
                                    unitPoint = new UnitPoint(HorizontalScanDistance + num6, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
                                    closeShapeTool_.MoveShape(unitPoint);
                                    if (closeShapeTool_.CurrentLocation.Left > cAMShapeTool.CurrentLocation.Left)
                                    {
                                        rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool_.CurrentLocation);
                                        num4 = Smethod1(rectangleF, SheetRectangle);
                                        if (!(num4 > num3) && rectangleF.Area() < firstRectangleF.Area())
                                        {
                                            break;
                                        }
                                    }
                                    continue;
                                }
                                return [];
                            }
                            RectangleF rectangleF2 = RectangleF.Union(cAMShapeTool3.CurrentLocation, closeShape.CurrentLocation);
                            UnitPoint offSet = new(0.0 - rectangleF2.Left, 0.0 - rectangleF2.Top);
                            cAMShapeTool3.Move(offSet);
                            cAMShapeTool3.DistanceOffset = distanceOffset;
                            cAMShapeTool3.UpdateMeasurements();
                            closeShape.Move(offSet);
                            closeShape.DistanceOffset = distanceOffset;
                            closeShape.UpdateMeasurements();
                            UnitPoint offSet2 = cAMShapeTool3.BoundingBoxCenter - cAMShapeTool.BoundingBoxCenter;
                            bool flag = false;
                            if (cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOn(cAMShapeTool3.BoundingBoxCenter, isAllPoints: false))
                            {
                                offSet2 = cAMShapeTool3.CenterOfGravityPoint - cAMShapeTool.CenterOfGravityPoint;
                                flag = true;
                            }
                            cAMShapeTool.Move(offSet2);
                            cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
                            cAMShapeTool.UpdateMeasurements();
                            cAMShapeTool2.UpdateMeasurements();
                            UnitPoint otherUnitPoint = new(closeShape.CurrentLocation.Left + (closeShape.CurrentLocation.Width / 2.0), closeShape.CurrentLocation.Top + (closeShape.CurrentLocation.Height / 2.0));
                            offSet2 = otherUnitPoint - cAMShapeTool2.BoundingBoxCenter;
                            if (flag)
                            {
                                offSet2 = closeShape.CenterOfGravityPoint - cAMShapeTool2.CenterOfGravityPoint;
                            }
                            cAMShapeTool2.Move(offSet2);
                            cAMShapeTool2.DistanceOffset = new UnitPoint(0.0, 0.0);
                            cAMShapeTool2.UpdateMeasurements();
                            List<CAMShapeTool> camShapes = [cAMShapeTool, cAMShapeTool2];
                            List<CAMShapeTool> source = camShapes;
                            source = [.. source.OrderBy(cAMShapeTool4 => cAMShapeTool4.CurrentLocation.Location.Y)];
                            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(source);
                            RectangleF currentLocation = source[0].CurrentLocation;
                            double double_2 = boundingRectangleLight.Width * boundingRectangleLight.Height;
                            double num7 = currentLocation.Width * 2.0 * currentLocation.Height;
                            List<CAMShapeTool> otherCamShapes = [source[0]];
                            SizeF sizeForCopyAsArray = CopyAsArrayHelper.GetSizeForCopyAsArray(otherCamShapes);
                            RectangleF boundingBox = source[0].BoundingBox;
                            if (sizeForCopyAsArray.Width + boundingBox.Width > SheetRectangle.Width)
                            {
                                sizeForCopyAsArray.Width = boundingBox.Width;
                            }
                            if (sizeForCopyAsArray.Height + boundingBox.Height > SheetRectangle.Height)
                            {
                                sizeForCopyAsArray.Height = boundingBox.Height;
                            }
                            num7 = (!(sizeForCopyAsArray.Width < sizeForCopyAsArray.Height)) ? (currentLocation.Width * (currentLocation.Height + (sizeForCopyAsArray.Height - (distanceBetweenShapes * 2.0)))) : ((currentLocation.Width + (sizeForCopyAsArray.Width - (distanceBetweenShapes * 2.0))) * currentLocation.Height);
                            if (!(num7.RoundToSmallPrecision() > double_2.RoundToSmallPrecision()))
                            {
                                List<CAMShapeTool> thirdCamShapes = [cAMShapeTool];
                                return thirdCamShapes;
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

        private static double Smethod1(RectangleF firstRectangleF, RectangleF secondRectangleF)
        {
            double num = Math.Floor(secondRectangleF.Width / firstRectangleF.Width) * Math.Floor(secondRectangleF.Height / firstRectangleF.Height);
            double num2 = Math.Floor(secondRectangleF.Width / firstRectangleF.Height) * Math.Floor(secondRectangleF.Height / firstRectangleF.Width);
            return !(num > num2) ? num2 : num;
        }

        private static bool Smethod3(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, CancellationToken cancellationToken)
        {
            ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(firstCloseShape, secondCloseShape);
            if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
            {
                while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                {
                    if (!cancellationToken.IsCancellationRequested)
                    {
                        secondCloseShape.MoveShape(new UnitPoint(0.0, (shapeIntersectionResult.VerticalDistance < VerticalScanDistance) ? VerticalScanDistance : shapeIntersectionResult.VerticalDistance));
                        if (!SheetRectangle.ContainsIn4Precision(secondCloseShape.CurrentLocation))
                        {
                            double num = secondCloseShape.CurrentLocation.Left + HorizontalScanDistance;
                            PointF location = secondCloseShape.CurrentLocation.Location;
                            UnitPoint unitPoint_ = new(0.0 - location.X + num, 0.0 - location.Y + SheetRectangle.Location.Y);
                            secondCloseShape.MoveShape(unitPoint_);
                        }
                        if (secondCloseShape.CurrentLocation.Right <= SheetRectangle.Right)
                        {
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(firstCloseShape, secondCloseShape);
                            continue;
                        }
                        return false;
                    }
                    return false;
                }
            }
            return true;
        }

        private static void Smethod4(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, double distanceBetweenShapes)
        {
            double num = (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394;
            RectangleF sheetRectangle = SheetRectangle;
            sheetRectangle.Inflate(distanceBetweenShapes, distanceBetweenShapes);
            bool flag = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(firstCloseShape, secondCloseShape).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
            UnitPoint empty;
            while (!flag)
            {
                empty = new UnitPoint(0.0 - num, 0.0);
                secondCloseShape.MoveShape(empty);
                if (!sheetRectangle.ContainsIn4Precision(secondCloseShape.CurrentLocation))
                {
                    break;
                }
                flag = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(firstCloseShape, secondCloseShape).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
            }
            empty = new UnitPoint(num, 0.0);
            secondCloseShape.MoveShape(empty);
        }

        private static List<CAMShapeTool> Smethod5(CAMShapeTool camshapeTool_0)
        {
            List<CAMShapeTool> list = [];
            List<CAMShapeTool> list_ = GetRealRotation(camshapeTool_0);
            FilterRotations(ref list_, SheetRectangle);
            if (list_.Count == 0)
            {
                List<CAMShapeTool> camShapes = [camshapeTool_0];
                return camShapes;
            }
            list_.ForEach(camshapeTool_2 =>
            {
                MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
            });
            if (list_.Count == 1)
            {
                List<CAMShapeTool> otherCamShapes = [list_[0]];
                return otherCamShapes;
            }
            int optimumRotation = FindOptimumRotation(list_);
            CAMShapeTool camShape = list_.Find(cAMShapeTool2 => cAMShapeTool2.Rotation == optimumRotation) ?? throw new UnreachableException("The optimum rotation has no shape.");
            list.Add(camShape);
            CAMShapeTool? cAMShapeTool = list_.FirstOrDefault(cAMShapeTool2 => Math.Abs(cAMShapeTool2.RotationAngle - camShape.RotationAngle).Round() == 180.0);
            if (cAMShapeTool != null)
            {
                list.Add(cAMShapeTool);
            }
            return list;
        }

        public static List<CAMShapeTool> GetRealRotation(CAMShapeTool camshapeTool0)
        {
            _ = list_0.RemoveAll(list_1 => list_1.Count == 0);
            List<CAMShapeTool>? list = null;
            if (list_0.Any(list_0 => (list_0.FirstOrDefault() ?? throw new UnreachableException("FirstOrDefault has no value.")).Id == camshapeTool0.Id))
            {
                list = [.. list_0.FirstOrDefault(list_0 => (list_0.FirstOrDefault() ?? throw new UnreachableException("FirstOrDefault has no value.")).Id == camshapeTool0.Id) ?? throw new UnreachableException("Id has no value.")];
            }
            else
            {
                list = CreateRotations(camshapeTool0);
                if (list.Count > 0)
                {
                    list_0.Add(list);
                }
            }
            return list;
        }

        public static void FilterRotations(ref List<CAMShapeTool> camShapes, RectangleF rectangleF1)
        {
            camShapes = FilterRotations(camShapes);
            _ = camShapes.RemoveAll(camShape => camShape.BoundingBox.Width > rectangleF1.Width || camShape.BoundingBox.Height > rectangleF1.Height);
        }

        public static List<CAMShapeTool> FilterRotations(List<CAMShapeTool> camShapes)
        {
            ArgumentNullException.ThrowIfNull(camShapes);
            if (camShapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(camShapes[0].CenterOfGravityPoint))
            {
                for (int i = 0; i < camShapes.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = camShapes[i];
                    cAMShapeTool.MoveShape(new UnitPoint(0.0 - cAMShapeTool.CurrentLocation.Left, 0.0 - cAMShapeTool.CurrentLocation.Top));
                    for (int j = i + 1; j < camShapes.Count; j++)
                    {
                        CAMShapeTool cAMShapeTool2 = camShapes[j];
                        cAMShapeTool2.MoveShape(new UnitPoint(0.0 - cAMShapeTool2.CurrentLocation.Left, 0.0 - cAMShapeTool2.CurrentLocation.Top));
                        if (!(PointHelper.Distance(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint, cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint).Round(3) > 0.1))
                        {
                            _ = camShapes.Remove(cAMShapeTool2);
                            j = i;
                        }
                    }
                }
            }
            return camShapes;
        }

        public static int FindOptimumRotation(IEnumerable<CAMShapeTool> ienumerable0)
        {
            IEnumerable<int> enumerable = from camshapeTool_0 in ienumerable0
                                          where camshapeTool_0.ShapeIndex != -1
                                          orderby camshapeTool_0.ShapeIndex, camshapeTool_0.HoleIndex, camshapeTool_0.CenterOfGravityPoint.XWhole, camshapeTool_0.CenterOfGravityPoint.YWhole
                                          select camshapeTool_0.Rotation;
            using (IEnumerator<int> enumerator = enumerable.GetEnumerator())
            {
                if (enumerator.MoveNext())
                {
                    return enumerator.Current;
                }
            }
            IEnumerable<int> enumerable2 = from camshapeTool_0 in ienumerable0
                                           orderby camshapeTool_0.CenterOfGravityPoint.XWhole.Round(), camshapeTool_0.CenterOfGravityPoint.YWhole.Round()
                                           select camshapeTool_0.Rotation;
            using IEnumerator<int> otherEnumerator = enumerable2.GetEnumerator();
            return otherEnumerator.MoveNext() ? otherEnumerator.Current : -1;
        }

        public static List<CAMShapeTool> CreateRotations(CAMShapeTool camshapeTool0)
        {
            int rotationAngleDiff = GetRotationAngleDiff();
            return CreateRotations(camshapeTool0, rotationAngleDiff);
        }

        public static List<CAMShapeTool> CreateRotations(CAMShapeTool camshapeTool0, double double1)
        {
            List<CAMShapeTool> list = [];
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            UnitPoint boundingBoxCenter = camshapeTool0.BoundingBoxCenter;
            double num = 360.0 / double1;
            for (int i = 1; i <= num; i++)
            {
                double d = double1 * (i - 1);
                if (double.IsNaN(d))
                {
                    break;
                }
                list.Add(CAMShapeTool.NewRotation(camshapeTool0, d, boundingBoxCenter, i));
            }
            return list;
        }

        public static void AddRotationsToRealShapes(CAMShapeTool camshapeTool0)
        {
            List<CAMShapeTool> list = CreateRotations(camshapeTool0);
            if (list.Count > 0)
            {
                list_0.Add(list);
            }
        }

        public static CAMShapeTool GetBestRotation(CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            return Smethod6(camshapeTool0);
        }

        private static CAMShapeTool Smethod6(CAMShapeTool camShape)
        {
            if (ApplicationInfo.IsPipeCAM())
            {
                return Smethod7(camShape);
            }
            UnitPoint boundingBoxCenter = camShape.BoundingBoxCenter;
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camShape.Clone();
            RectangleF boundingBox = cAMShapeTool.BoundingBox;
            _ = RectangleHelper.GetRectangleTool(boundingBox);
            _ = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint;
            CloseShapeTool closeShapeTool = (CloseShapeTool)cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            OBBData? oBBData = CCOMBBGenerator.CreateOrientedBoundingBox(closeShapeTool.CloseShapeParam.DrawingObjects);
            if (oBBData?.OBB == null || oBBData.OBB.Count < 4)
            {
                return cAMShapeTool;
            }

            double double_3 = PointHelper.Distance(oBBData.OBB[0], oBBData.OBB[1]);
            double double_4 = PointHelper.Distance(oBBData.OBB[0], oBBData.OBB[3]);
            double num = !double_3.GreaterThanInP4(double_4) ? LineHelper.LineAngle(oBBData.OBB[0], oBBData.OBB[3]) : LineHelper.LineAngle(oBBData.OBB[0], oBBData.OBB[1]);
            int num2 = 90;
            if (num != 90.0)
            {
                double rotationAngleAdjusted = num2 - num;
                closeShapeTool.RotateShape(rotationAngleAdjusted, boundingBoxCenter);
                UnitPoint centerOfGravityPoint = closeShapeTool.CenterOfGravityPoint;
                closeShapeTool.RotateShape(180.0, boundingBoxCenter);
                UnitPoint centerOfGravityPoint2 = closeShapeTool.CenterOfGravityPoint;
                if (centerOfGravityPoint.YWhole.GreaterThanInP4(centerOfGravityPoint2.YWhole))
                {
                    rotationAngleAdjusted += 180.0;
                }
                cAMShapeTool = CAMShapeTool.NewRotation(camShape, rotationAngleAdjusted, boundingBoxCenter, (int)rotationAngleAdjusted);
                cAMShapeTool.Rotation = 1;
                cAMShapeTool.RotationAngle = 0.0;
                cAMShapeTool.RotationAngleAdjusted = rotationAngleAdjusted;
                cAMShapeTool.UpdateMeasurements();
            }
            return cAMShapeTool;
        }

        private static CAMShapeTool Smethod7(CAMShapeTool camShape)
        {
            UnitPoint boundingBoxCenter = camShape.BoundingBoxCenter;
            CloseShapeTool closeShapeTool = (CloseShapeTool)camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            UnitPoint centerOfGravityPoint = closeShapeTool.CenterOfGravityPoint;
            int num = 0;
            closeShapeTool.RotateShape(180.0, boundingBoxCenter);
            UnitPoint centerOfGravityPoint2 = closeShapeTool.CenterOfGravityPoint;
            if (centerOfGravityPoint.YWhole.GreaterThanInP4(centerOfGravityPoint2.YWhole))
            {
                CAMShapeTool cAMShapeTool = CAMShapeTool.NewRotation(camShape, num, boundingBoxCenter, num);
                cAMShapeTool.Rotation = 1;
                cAMShapeTool.RotationAngle = 0.0;
                cAMShapeTool.RotationAngleAdjusted = num;
                cAMShapeTool.UpdateMeasurements();
                return cAMShapeTool;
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
