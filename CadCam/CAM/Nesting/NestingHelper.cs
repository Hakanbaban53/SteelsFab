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
using System.Runtime.CompilerServices;
using System.Threading;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal static class NestingHelper
    {
        private static readonly List<List<CAMShapeTool>> list_0 = [];
        [CompilerGenerated]
        private static RectangleF rectangleF_0;

        private static double VerticalScanDistance => 1.0 * CommonConstants.MMScan;

        private static double HorizontalScanDistance => 1.0 * CommonConstants.MMScan;

        [field: CompilerGenerated]
        private static double DistanceBetweenShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        private static RectangleF SheetRectangle
        {
            [CompilerGenerated]
            get => rectangleF_0; [CompilerGenerated]
            set => rectangleF_0 = value;
        }

        public static void MoveAndUpdateShape(ref CAMShapeTool camshapeTool0, UnitPoint unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            camshapeTool0.Move(unitPoint0);
            camshapeTool0.DistanceOffset = new UnitPoint(0.0, 0.0);
            camshapeTool0.UpdateMeasurements();
        }

        public static void MoveAndUpdateShape(ref CloseShapeTool closeShapeTool0, UnitPoint unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            closeShapeTool0.Move(unitPoint0);
            closeShapeTool0.DistanceOffset = new UnitPoint(0.0, 0.0);
            closeShapeTool0.UpdateMeasurements();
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

        public static void MoveShapeTo(ref CAMShapeTool camshapeTool0, ref CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            RectangleF currentLocation = camshapeTool0.CurrentLocation;
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            RectangleF currentLocation2 = closeShapeTool0.CurrentLocation;
            camshapeTool0.MoveShape(new UnitPoint(0.0 - currentLocation.Left + currentLocation2.Left, 0.0 - currentLocation.Top + currentLocation2.Top));
        }

        public static void MoveShapesCenterToSpecificLocation(ref List<CAMShapeTool> list1, UnitPoint unitPoint0)
        {
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list1);
            UnitPoint unitPoint = new(boundingRectangleLight.Left + (boundingRectangleLight.Width / 2.0), boundingRectangleLight.Top + (boundingRectangleLight.Height / 2.0));
            UnitPoint offSet = unitPoint0 - unitPoint;
            List<CAMShapeTool> list = [];
            ArgumentNullException.ThrowIfNull(list1);
            foreach (CAMShapeTool item in list1)
            {
                item.UpdateMeasurements();
                item.Move(offSet);
                item.DistanceOffset = new UnitPoint(0.0, 0.0);
                item.UpdateMeasurements();
                list.Add(item);
            }
        }

        public static void MoveShapesBySheetLeftBottomMargins(ICanvas icanvas0, UnitPoint unitPoint0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(icanvas0);
            CamCanvas wPFCamCanvas = (CamCanvas)icanvas0;
            List<CAMShapeTool> list = [.. wPFCamCanvas.DataModel.ActiveDrawingObjects.ToList().Cast<CAMShapeTool>()];
            UnitPoint offSet = new(0.0, 0.0);
            if (bool0)
            {
                List<CAMShapeTool> list2 = [.. wPFCamCanvas.DataModel.InformerDrawingObjects.Cast<CAMShapeTool>()];
                if (list2.Count > 0)
                {
                    double num = list2.Min(camshapeTool_0 => camshapeTool_0.CurrentLocation.Left);
                    double num2 = list2.Min(camshapeTool_0 => camshapeTool_0.CurrentLocation.Top);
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
                offSet.X = unitPoint0.X;
            }
            if (offSet.Y.Round() == 0.0)
            {
                offSet.Y = unitPoint0.Y;
            }
            foreach (CAMShapeTool item in list)
            {
                item.Move(offSet);
                item.UpdateMeasurements();
            }
            foreach (CAMShapeTool item2 in list)
            {
                item2.CAMShapeParam.SetDirty(isDirty: true);
            }
            if (!bool0)
            {
                return;
            }
            List<UsedPortionTool> list3 = [.. wPFCamCanvas.DataModel.InformerDrawingObjects.Cast<UsedPortionTool>()];
            _ = new UnitPoint(wPFCamCanvas.ConfigurationSettings.SheetLeftMargin, wPFCamCanvas.ConfigurationSettings.SheetTopMargin);
            foreach (UsedPortionTool item3 in list3)
            {
                item3.Move(unitPoint0);
                item3.UpdateMeasurements();
            }
        }

        public static void MoveShapeToAbosoluteLocation(CAMShapeTool camshapeTool0, double double1, double double2)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            PointF location = camshapeTool0.CurrentLocation.Location;
            UnitPoint unitPoint_ = new(0.0 - location.X + double1, 0.0 - location.Y + double2);
            camshapeTool0.MoveShape(unitPoint_);
        }

        public static void MoveShapeToResolveIntersection(CAMShapeTool camshapeTool0, double double1, double double2)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            camshapeTool0.MoveShape(new UnitPoint(0.0, (double1 < double2) ? double2 : double1));
        }

        public static void ResetClass()
        {
            list_0.Clear();
        }

        public static bool IsShapeInsideCanvas(ref RectangleF rectangleF1, CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            return rectangleF1.ContainsIn4Precision(camshapeTool0.BoundingBox);
        }

        public static bool IsShapeInsideSheet(ref RectangleF rectangleF1, CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            return rectangleF1.ContainsIn4Precision(camshapeTool0.CurrentLocation);
        }

        public static List<CAMShapeTool> GetCamshapePair(CAMShapeTool camshapeTool0, double double1, RectangleF rectangleF1, int int0, CancellationToken cancellationToken0)
        {
            if (int0 < 2)
            {
                ArgumentNullException.ThrowIfNull(camshapeTool0);
                List<CAMShapeTool> list = [(CAMShapeTool)camshapeTool0.Clone()];
                List<CAMShapeTool> list2 = list;
                MoveShapesToZeroLocation(list2);
                return list2;
            }
            DistanceBetweenShapes = double1;
            SheetRectangle = rectangleF1;
            List<CAMShapeTool> list3 = Smethod5(camshapeTool0);
            if (list3.Count > 1)
            {
                List<CAMShapeTool> list4 = CreatePairWith180Angle(list3[0], list3[1], DistanceBetweenShapes, cancellationToken0);
                MoveShapesToZeroLocation(list4);
                RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list4);
                RectangleF rectangleF = new(boundingRectangle.Location, new SizeF(boundingRectangle.Height, boundingRectangle.Width));
                if (!SheetRectangle.Contains(boundingRectangle) && !SheetRectangle.Contains(rectangleF))
                {
                    ArgumentNullException.ThrowIfNull(camshapeTool0);
                    List<CAMShapeTool> list5 = [(CAMShapeTool)camshapeTool0.Clone()];
                    return list5;
                }
                return list4;
            }
            MoveShapesToZeroLocation(list3);
            return list3;
        }

        public static List<CAMShapeTool> CreatePairWith180Angle(CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1, double double1, CancellationToken cancellationToken0)
        {
            UnitPoint distanceOffset = new(0.0, 0.0);
            double horizontalScanDistance = HorizontalScanDistance;
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool0.Clone();
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)camshapeTool1.Clone();
            double num = double1 / 2.0;
            CAMShapeTool cAMShapeTool3 = ShapeHelperExtended.OffsetCamShapeTest(cAMShapeTool, num, out bool bool_);
            if (!bool_)
            {
                List<CAMShapeTool> list = [cAMShapeTool];
                return list;
            }
            CloseShapeTool closedShapeOuterLayer = cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer();
            CloseShapeTool? closeShapeTool_ = ShapeHelperExtended.CloseShapeOffsetTestAlgo(num, bool0: false, (CloseShapeTool)cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().Clone(), bool1: false) as CloseShapeTool;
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
                    RectangleF rectangleF_2 = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool.CurrentLocation);
                    CloseShapeTool? closeShapeTool2 = closeShapeTool;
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
                            CloseShapeTool closeShapeTool3 = (CloseShapeTool)closeShapeTool_.Clone();
                            closeShapeTool3.Move(closeShapeTool_.DistanceOffset);
                            closeShapeTool3.DistanceOffset = distanceOffset;
                            closeShapeTool3.UpdateMeasurements();
                            RectangleF rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool3.CurrentLocation);
                            if (rectangleF.Area() < rectangleF_2.Area())
                            {
                                closeShapeTool2 = closeShapeTool3;
                                rectangleF_2 = rectangleF;
                            }
                            closeShapeTool_.UpdateMeasurements();
                            UnitPoint unitPoint_ = new(cAMShapeTool3.CurrentLocation.Left - closeShapeTool_.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
                            unitPoint_ = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - closeShapeTool_.CurrentLocation.Width, 0.0);
                            MoveAndUpdateShape(ref closeShapeTool_, unitPoint_);
                            double num3 = Smethod1(rectangleF_2, SheetRectangle);
                            double num4 = 0.0;
                            RectangleF rectangleF_3 = RectangleF.Null;
                            while (closeShapeTool_.CurrentLocation.Left < cAMShapeTool.CurrentLocation.Right)
                            {
                                if (!cancellationToken0.IsCancellationRequested)
                                {
                                    double num5 = 0.0;
                                    if (Smethod3(closedShapeOuterLayer, closeShapeTool_, cancellationToken0))
                                    {
                                        num5 = closeShapeTool_.CurrentLocation.Left;
                                        rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool_.CurrentLocation);
                                        num4 = Smethod1(rectangleF, SheetRectangle);
                                        if (num4 > num3)
                                        {
                                            Smethod4(closedShapeOuterLayer, closeShapeTool_, double1);
                                            MoveAndUpdateShape(ref closeShapeTool_, closeShapeTool_.DistanceOffset);
                                            closeShapeTool2 = (CloseShapeTool)closeShapeTool_.Clone();
                                            rectangleF_2 = rectangleF;
                                            num3 = num4;
                                            rectangleF_3 = closeShapeTool_.CurrentLocation;
                                        }
                                        else if (rectangleF.Area() < rectangleF_2.Area())
                                        {
                                            Smethod4(closedShapeOuterLayer, closeShapeTool_, double1);
                                            MoveAndUpdateShape(ref closeShapeTool_, closeShapeTool_.DistanceOffset);
                                            closeShapeTool2 = (CloseShapeTool)closeShapeTool_.Clone();
                                            rectangleF_2 = rectangleF;
                                            num3 = num4;
                                            rectangleF_3 = closeShapeTool_.CurrentLocation;
                                        }
                                    }
                                    double num6 = 0.0;
                                    if (num5 > closeShapeTool_.CurrentLocation.Left)
                                    {
                                        num6 = num5 - closeShapeTool_.CurrentLocation.Left;
                                    }
                                    unitPoint = new UnitPoint(HorizontalScanDistance + num6, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
                                    closeShapeTool_.MoveShape(unitPoint);
                                    if (closeShapeTool_.CurrentLocation.Left > cAMShapeTool.CurrentLocation.Left)
                                    {
                                        rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool_.CurrentLocation);
                                        num4 = Smethod1(rectangleF, SheetRectangle);
                                        if (!(num4 > num3) && rectangleF.Area() < rectangleF_2.Area())
                                        {
                                            break;
                                        }
                                    }
                                    continue;
                                }
                                return [];
                            }
                            RectangleF rectangleF2 = RectangleF.Union(cAMShapeTool3.CurrentLocation, closeShapeTool2.CurrentLocation);
                            UnitPoint offSet = new(0.0 - rectangleF2.Left, 0.0 - rectangleF2.Top);
                            cAMShapeTool3.Move(offSet);
                            cAMShapeTool3.DistanceOffset = distanceOffset;
                            cAMShapeTool3.UpdateMeasurements();
                            closeShapeTool2.Move(offSet);
                            closeShapeTool2.DistanceOffset = distanceOffset;
                            closeShapeTool2.UpdateMeasurements();
                            UnitPoint offSet2 = cAMShapeTool3.BoundingBoxCenter - cAMShapeTool.BoundingBoxCenter;
                            bool flag = false;
                            if (cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOn(cAMShapeTool3.BoundingBoxCenter, bool0: false))
                            {
                                offSet2 = cAMShapeTool3.CenterOfGravityPoint - cAMShapeTool.CenterOfGravityPoint;
                                flag = true;
                            }
                            cAMShapeTool.Move(offSet2);
                            cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
                            cAMShapeTool.UpdateMeasurements();
                            cAMShapeTool2.UpdateMeasurements();
                            UnitPoint unitPoint2 = new(closeShapeTool2.CurrentLocation.Left + (closeShapeTool2.CurrentLocation.Width / 2.0), closeShapeTool2.CurrentLocation.Top + (closeShapeTool2.CurrentLocation.Height / 2.0));
                            offSet2 = unitPoint2 - cAMShapeTool2.BoundingBoxCenter;
                            if (flag)
                            {
                                offSet2 = closeShapeTool2.CenterOfGravityPoint - cAMShapeTool2.CenterOfGravityPoint;
                            }
                            cAMShapeTool2.Move(offSet2);
                            cAMShapeTool2.DistanceOffset = new UnitPoint(0.0, 0.0);
                            cAMShapeTool2.UpdateMeasurements();
                            List<CAMShapeTool> list2 = [cAMShapeTool, cAMShapeTool2];
                            List<CAMShapeTool> source = list2;
                            source = [.. source.OrderBy(cAMShapeTool4 => cAMShapeTool4.CurrentLocation.Location.Y)];
                            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(source);
                            RectangleF currentLocation = source[0].CurrentLocation;
                            double double_2 = boundingRectangleLight.Width * boundingRectangleLight.Height;
                            double num7 = currentLocation.Width * 2.0 * currentLocation.Height;
                            List<CAMShapeTool> list3 = [source[0]];
                            SizeF sizeForCopyAsArray = CopyAsArrayHelper.GetSizeForCopyAsArray(list3);
                            RectangleF boundingBox = source[0].BoundingBox;
                            if (sizeForCopyAsArray.Width + boundingBox.Width > SheetRectangle.Width)
                            {
                                sizeForCopyAsArray.Width = boundingBox.Width;
                            }
                            if (sizeForCopyAsArray.Height + boundingBox.Height > SheetRectangle.Height)
                            {
                                sizeForCopyAsArray.Height = boundingBox.Height;
                            }
                            num7 = (!(sizeForCopyAsArray.Width < sizeForCopyAsArray.Height)) ? (currentLocation.Width * (currentLocation.Height + (sizeForCopyAsArray.Height - (double1 * 2.0)))) : ((currentLocation.Width + (sizeForCopyAsArray.Width - (double1 * 2.0))) * currentLocation.Height);
                            if (!(num7.RoundToSmallPrecision() > double_2.RoundToSmallPrecision()))
                            {
                                List<CAMShapeTool> list4 = [cAMShapeTool];
                                return list4;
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

        private static double Smethod1(RectangleF rectangleF_1, RectangleF rectangleF_2)
        {
            double num = Math.Floor(rectangleF_2.Width / rectangleF_1.Width) * Math.Floor(rectangleF_2.Height / rectangleF_1.Height);
            double num2 = Math.Floor(rectangleF_2.Width / rectangleF_1.Height) * Math.Floor(rectangleF_2.Height / rectangleF_1.Width);
            return !(num > num2) ? num2 : num;
        }

        private static bool Smethod3(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, CancellationToken cancellationToken_0)
        {
            ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_0, closeShapeTool_1);
            if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
            {
                while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                {
                    if (!cancellationToken_0.IsCancellationRequested)
                    {
                        closeShapeTool_1.MoveShape(new UnitPoint(0.0, (shapeIntersectionResult.VerticalDistance < VerticalScanDistance) ? VerticalScanDistance : shapeIntersectionResult.VerticalDistance));
                        if (!SheetRectangle.ContainsIn4Precision(closeShapeTool_1.CurrentLocation))
                        {
                            double num = closeShapeTool_1.CurrentLocation.Left + HorizontalScanDistance;
                            PointF location = closeShapeTool_1.CurrentLocation.Location;
                            UnitPoint unitPoint_ = new(0.0 - location.X + num, 0.0 - location.Y + SheetRectangle.Location.Y);
                            closeShapeTool_1.MoveShape(unitPoint_);
                        }
                        if (closeShapeTool_1.CurrentLocation.Right <= SheetRectangle.Right)
                        {
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_0, closeShapeTool_1);
                            continue;
                        }
                        return false;
                    }
                    return false;
                }
            }
            return true;
        }

        private static void Smethod4(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, double double_1)
        {
            double num = (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394;
            RectangleF sheetRectangle = SheetRectangle;
            sheetRectangle.Inflate(double_1, double_1);
            bool flag = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_0, closeShapeTool_1).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
            UnitPoint empty;
            while (!flag)
            {
                empty = new UnitPoint(0.0 - num, 0.0);
                closeShapeTool_1.MoveShape(empty);
                if (!sheetRectangle.ContainsIn4Precision(closeShapeTool_1.CurrentLocation))
                {
                    break;
                }
                flag = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_0, closeShapeTool_1).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
            }
            empty = new UnitPoint(num, 0.0);
            closeShapeTool_1.MoveShape(empty);
        }

        private static List<CAMShapeTool> Smethod5(CAMShapeTool camshapeTool_0)
        {
            List<CAMShapeTool> list = [];
            List<CAMShapeTool> list_ = GetRealRotation(camshapeTool_0);
            FilterRotations(ref list_, SheetRectangle);
            if (list_.Count == 0)
            {
                List<CAMShapeTool> list2 = [camshapeTool_0];
                return list2;
            }
            list_.ForEach(camshapeTool_2 =>
            {
                MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
            });
            if (list_.Count == 1)
            {
                List<CAMShapeTool> list3 = [list_[0]];
                return list3;
            }
            int int_0 = FindOptimumRotation(list_);
            CAMShapeTool camshapeTool_1 = list_.Find(cAMShapeTool2 => cAMShapeTool2.Rotation == int_0) ?? throw new UnreachableException("The optimum rotation has no shape.");
            list.Add(camshapeTool_1);
            CAMShapeTool? cAMShapeTool = list_.FirstOrDefault(cAMShapeTool2 => Math.Abs(cAMShapeTool2.RotationAngle - camshapeTool_1.RotationAngle).Round() == 180.0);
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

        public static void FilterRotations(ref List<CAMShapeTool> list1, RectangleF rectangleF1)
        {
            list1 = FilterRotations(list1);
            _ = list1.RemoveAll(camshapeTool_0 => camshapeTool_0.BoundingBox.Width > rectangleF1.Width || camshapeTool_0.BoundingBox.Height > rectangleF1.Height);
        }

        public static List<CAMShapeTool> FilterRotations(List<CAMShapeTool> list1)
        {
            ArgumentNullException.ThrowIfNull(list1);
            if (list1[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(list1[0].CenterOfGravityPoint))
            {
                for (int i = 0; i < list1.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = list1[i];
                    cAMShapeTool.MoveShape(new UnitPoint(0.0 - cAMShapeTool.CurrentLocation.Left, 0.0 - cAMShapeTool.CurrentLocation.Top));
                    for (int j = i + 1; j < list1.Count; j++)
                    {
                        CAMShapeTool cAMShapeTool2 = list1[j];
                        cAMShapeTool2.MoveShape(new UnitPoint(0.0 - cAMShapeTool2.CurrentLocation.Left, 0.0 - cAMShapeTool2.CurrentLocation.Top));
                        if (!(PointHelper.Distance(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint, cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint).Round(3) > 0.1))
                        {
                            _ = list1.Remove(cAMShapeTool2);
                            j = i;
                        }
                    }
                }
            }
            return list1;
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
            using IEnumerator<int> enumerator2 = enumerable2.GetEnumerator();
            return enumerator2.MoveNext() ? enumerator2.Current : -1;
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

        private static CAMShapeTool Smethod6(CAMShapeTool camshapeTool_0)
        {
            if (ApplicationInfo.IsPipeCAM())
            {
                return Smethod7(camshapeTool_0);
            }
            UnitPoint boundingBoxCenter = camshapeTool_0.BoundingBoxCenter;
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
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
                double num3 = num2 - num;
                closeShapeTool.RotateShape(num3, boundingBoxCenter);
                UnitPoint centerOfGravityPoint = closeShapeTool.CenterOfGravityPoint;
                closeShapeTool.RotateShape(180.0, boundingBoxCenter);
                UnitPoint centerOfGravityPoint2 = closeShapeTool.CenterOfGravityPoint;
                if (centerOfGravityPoint.YWhole.GreaterThanInP4(centerOfGravityPoint2.YWhole))
                {
                    num3 += 180.0;
                }
                cAMShapeTool = CAMShapeTool.NewRotation(camshapeTool_0, num3, boundingBoxCenter, (int)num3);
                cAMShapeTool.Rotation = 1;
                cAMShapeTool.RotationAngle = 0.0;
                cAMShapeTool.RotationAngleAdjusted = num3;
                cAMShapeTool.UpdateMeasurements();
            }
            return cAMShapeTool;
        }

        private static CAMShapeTool Smethod7(CAMShapeTool camshapeTool_0)
        {
            UnitPoint boundingBoxCenter = camshapeTool_0.BoundingBoxCenter;
            CloseShapeTool closeShapeTool = (CloseShapeTool)camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            UnitPoint centerOfGravityPoint = closeShapeTool.CenterOfGravityPoint;
            int num = 0;
            closeShapeTool.RotateShape(180.0, boundingBoxCenter);
            UnitPoint centerOfGravityPoint2 = closeShapeTool.CenterOfGravityPoint;
            if (centerOfGravityPoint.YWhole.GreaterThanInP4(centerOfGravityPoint2.YWhole))
            {
                CAMShapeTool cAMShapeTool = CAMShapeTool.NewRotation(camshapeTool_0, num, boundingBoxCenter, num);
                cAMShapeTool.Rotation = 1;
                cAMShapeTool.RotationAngle = 0.0;
                cAMShapeTool.RotationAngleAdjusted = num;
                cAMShapeTool.UpdateMeasurements();
                return cAMShapeTool;
            }
            camshapeTool_0.Rotation = 1;
            camshapeTool_0.RotationAngle = 0.0;
            camshapeTool_0.RotationAngleAdjusted = 0.0;
            return camshapeTool_0;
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
