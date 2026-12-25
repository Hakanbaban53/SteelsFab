using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SkiaSharp;
using SteelsFab.CadCam.CAM.Lead;
using Avalonia;

namespace SteelsFab.CadCam.CAM.Remnants
{
    internal static class RemnantHelper
    {
        internal class RemnantCandidate
        {
            [field: CompilerGenerated]
            public required CloseShapeTool CloseShapeTool_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public required List<CloseShapeTool> List_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private enum Enum19
        {

        }

        private enum Enum20
        {

        }

        private static double double_0 = 10.0 * CommonConstants.MMScan;

        public static List<UnitPoint>? MegerPolyLineWithCloseShape(List<UnitPoint> list0, CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.First() is not PolyLineTool polyLineTool)
            {
                return null;
            }
            List<IDrawObject> lines = PolyLineTool.GetLines(polyLineTool.PolyLineParam.PolylinePoints);
            lines = ShapeHelper.ArrangeShapesInContinuousOrder(lines, CommonEnums.EArc3PDirection.kCCW);
            List<LightLineParameter> list = [.. lines.Select(_ => new LightLineParameter(_.ShapeParam as LineParameter))];
            UnitPoint item = UnitPoint.Empty;
            ArgumentNullException.ThrowIfNull(list0);
            foreach (UnitPoint item2 in list0)
            {
                if (!closeShapeTool0.IsPointInside(item2))
                {
                    item = list0.First();
                    break;
                }
            }
            if (item.IsZero)
            {
                return null;
            }
            int count = list0.IndexOf(item);
            List<UnitPoint> collection = [.. list0.Take(count)];
            list0.RemoveRange(0, count);
            list0.AddRange(collection);
            List<UnitPoint> list2 = [item];
            bool flag = false;
            int num = -1;
            int num2 = -1;
            for (int num3 = 0; num3 < list0.Count - 1; num3++)
            {
                int index = (num3 + 1) % list0.Count;
                UnitPoint p = list0[num3];
                UnitPoint unitPoint = list0[index];
                LightLineParameter fixLine = new(p, unitPoint);
                List<KeyValuePair<int, UnitPoint>> intersectionPoints = GetIntersectionPoints(list, fixLine);
                if (intersectionPoints.Count > 0)
                {
                    foreach (KeyValuePair<int, UnitPoint> item3 in intersectionPoints)
                    {
                        if (flag = !flag)
                        {
                            num = item3.Key;
                            list2.Add(item3.Value);
                            continue;
                        }
                        num2 = item3.Key;
                        if (num2 == num)
                        {
                            list2.Add(item3.Value);
                            continue;
                        }
                        List<UnitPoint> list3 = [item3.Value];
                        while (num2 != num)
                        {
                            num2--;
                            if (num2 < 0)
                            {
                                num2 += list.Count;
                            }
                            num2 %= list.Count;
                            list3.Add(list[num2].Points.Last());
                        }
                        list3.Reverse();
                        list2.AddRange(list3);
                        list2.Add(unitPoint);
                    }
                }
                else if (!flag)
                {
                    list2.Add(unitPoint);
                }
            }
            return list2;
        }

        private static List<KeyValuePair<int, UnitPoint>> GetIntersectionPoints(List<LightLineParameter> movingLines, LightLineParameter fixLine)
        {
            List<KeyValuePair<int, UnitPoint>> list = [];
            for (int i = 0; i < movingLines.Count; i++)
            {
                LightLineParameter lightLineParameter = movingLines[i];
                double ix = 0.0;
                double iy = 0.0;
                if (ShapeIntersectionHelperExtended.LineSegmentsIntersectExtended(fixLine, lightLineParameter, ref ix, ref iy) == ShapeIntersectionHelperExtended.IntersectionResult.Intersection)
                {
                    list.Add(new KeyValuePair<int, UnitPoint>(movingLines.IndexOf(lightLineParameter), new UnitPoint(ix, iy)));
                }
            }
            return list;
        }

        public static List<RemnantTool>? CreateAutoRemnantOptimized(IReadOnlyList<CAMShapeTool> list0, IReadOnlyList<IDrawObject> list1, RectangleF rectangleF0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            double_0 = 10.0 * CommonConstants.MMScan;
            RectangleF rectangleF_1 = rectangleF0;
            Size size_ = new(rectangleF_1.Width, rectangleF_1.Height);
            Configuration configuration = Configuration.GetConfiguration();
            List<UnitPoint>? list = Smethod0(list0, configuration, rectangleF_1);
            if (list == null)
            {
                return null;
            }
            if (list.Last().Y != 0.0)
            {
                list.Reverse();
            }
            CAMShapeTool? cAMShapeTool = list0.Count > 0 ? list0[0] : null;
            UnitPoint unitPoint_ = UnitPoint.Empty;
            if (cAMShapeTool != null)
            {
                unitPoint_ = cAMShapeTool.CenterOfGravityPoint;
            }
            PolyLineTool polyLineTool = Smethod14([.. list], size_, unitPoint_);
            UnitPoint unitPoint = polyLineTool.PolyLineParam.PolylinePoints.First();
            UnitPoint unitPoint_2 = polyLineTool.PolyLineParam.PolylinePoints.Last();
            if (!unitPoint.EqualsInPrecision4(unitPoint_2))
            {
                polyLineTool.PolyLineParam.PolylinePoints.Add(unitPoint);
            }
            List<IDrawObject> list2 = [polyLineTool];
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list2);
            if (closedShapes.Count is not 0 and <= 1)
            {
                CloseShapeTool closeShapeTool_ = closedShapes.First();
                List<UsedPortionTool> list3 = [.. list1.OfType<UsedPortionTool>()];
                List<CAMShapeTool> list4 = [];
                List<CAMShapeTool> list5 = [];
                foreach (UsedPortionTool item in list3)
                {
                    if (ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(item.CAMShapeParam.RequireClosedShapeOuterLayer(), closeShapeTool_).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
                    {
                        if (item.BoundingBox.Right == rectangleF_1.Right)
                        {
                            list5.Add(item);
                        }
                        else
                        {
                            list4.Add(item);
                        }
                    }
                }
                if (list5.Count > 0)
                {
                    foreach (CAMShapeTool item2 in list5)
                    {
                        list = MegerPolyLineWithCloseShape(list, item2.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (list == null)
                        {
                            return null;
                        }
                    }
                }
                if (list == null)
                {
                    return null;
                }
                RemnantTool remnantTool_ = (RemnantTool)ShapeFactory.CreateShape(CommonEnums.EShape.Remnant, new RemnantParameter([.. list]));
                return ResolveRemnants(remnantTool_, null, list3, rectangleF_1, configuration.CuttingOffset);
            }
            return null;
        }

        private static List<UnitPoint>? Smethod0(IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, RectangleF rectangleF_0)
        {
            if (list_0.Count == 0)
            {
                return null;
            }
            double mMScan = CommonConstants.MMScan;
            double double_0 = configuration_0.DistanceBetweenShapes * 2.0;
            IEnumerable<RectangleF> source = list_0.Select(camshapeTool_0 =>
            {
                RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(camshapeTool_0);
                boundingRectangleIncludingBevel.Inflate(double_0, double_0);
                boundingRectangleIncludingBevel.Method_0();
                if (configuration_0.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH)
                {
                    boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(camshapeTool_0);
                    boundingRectangleIncludingBevel.Inflate(double_0, double_0);
                    boundingRectangleIncludingBevel.Method_1(4);
                }
                return boundingRectangleIncludingBevel;
            });
            source = source.Where(rectangleF3 => !rectangleF3.IsZero);
            List<RectangleF> list_1 = [.. source];
            List<UnitPoint> list = [];
            UnitPoint item = Smethod1(ref list_1, rectangleF_0);
            if (!item.IsEmpty)
            {
                list.Add(item);
                Smethod6(item.YWhole, ref list_1);
            }
            while (list_1.Count > 0)
            {
                RectangleF rectangleF_1 = (from rectangleF3 in list_1
                                           orderby rectangleF3.Top, rectangleF3.Right descending
                                           select rectangleF3).FirstOrDefault();
                RectangleF rectangleF = (from rectangleF3 in list_1
                                         where rectangleF3.Top < rectangleF_1.Bottom && rectangleF3.Right > rectangleF_1.Right
                                         orderby rectangleF3.Top, rectangleF3.Right descending
                                         where rectangleF3 != rectangleF_1
                                         select rectangleF3).FirstOrDefault();
                UnitPoint item2 = new(rectangleF_1.Right, rectangleF_1.Top);
                UnitPoint item3 = new(rectangleF_1.Right, rectangleF.Top);
                if (rectangleF.IsZero)
                {
                    item3 = new UnitPoint(rectangleF_1.Right, rectangleF_1.Bottom);
                }
                if (rectangleF.IsZero || rectangleF_1.Bottom.LessOrEqualsInPrecision4(rectangleF.Bottom))
                {
                    _ = list_1.Remove(rectangleF_1);
                }
                Smethod6(item3.YWhole, ref list_1);
                if (item2.X > RemnantHelper.double_0 && item2.Y > RemnantHelper.double_0)
                {
                    list.Add(item2);
                }
                if (item3.X > RemnantHelper.double_0 && item3.Y > RemnantHelper.double_0)
                {
                    list.Add(item3);
                }
                if (list_1.Count == 0 && !rectangleF_1.IsZero)
                {
                    RectangleF rectangleF2 = rectangleF_1;
                    _ = rectangleF2.Left;
                    double num = rectangleF_0.Height - rectangleF2.Bottom;
                    double num2 = rectangleF_0.Width - rectangleF2.Right;
                    UnitPoint item4 = new(rectangleF_0.X, rectangleF2.Bottom);
                    if (num < RemnantHelper.double_0)
                    {
                        item4 = new UnitPoint(rectangleF2.Right, rectangleF_0.Height);
                    }
                    else if (num2 < RemnantHelper.double_0)
                    {
                        item4 = new UnitPoint(rectangleF_0.Width, rectangleF2.Bottom);
                    }
                    list.Add(item4);
                }
            }
            List<UnitPoint> list_2 = [.. list.Distinct()];
            double double_1 = (double_0 - mMScan) / 2.0;
            Smethod8(ref list_2, double_1);
            Smethod10(ref list_2, rectangleF_0);
            if (list_2.Count < 2)
            {
                return null;
            }
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list_2);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                list_2.Reverse();
            }
            return list_2;
        }

        private static UnitPoint Smethod1(ref List<RectangleF> list_0, RectangleF rectangleF_0)
        {
            bool flag = false;
            double double_ = 0.0;
            List<LineParameter> list = [];
            while (list_0.Count > 0)
            {
                RectangleF rectangleF_1 = list_0.OrderByDescending(rectangleF => rectangleF.Right).FirstOrDefault();
                double right = rectangleF_1.Right;
                if (right >= rectangleF_0.Right)
                {
                    flag = true;
                    _ = list_0.Remove(rectangleF_1);
                    _ = list_0.RemoveAll(rectangleF => rectangleF.Left < rectangleF_1.Right && rectangleF.Bottom < rectangleF_1.Bottom);
                    double_ = rectangleF_1.Bottom;
                    continue;
                }
                if (flag)
                {
                    list.Add(new LineParameter(new UnitPoint(rectangleF_0.Right, double_), new UnitPoint(rectangleF_1.Right, double_)));
                }
                break;
            }
            if (flag && list.Count == 0)
            {
                list.Add(new LineParameter(new UnitPoint(rectangleF_0.Right, double_), new UnitPoint(rectangleF_0.Left, double_)));
            }
            UnitPoint result = UnitPoint.Empty;
            if (list.Count > 0)
            {
                result = list.Last().StartPoint;
            }
            return result;
        }

        private static void Smethod6(double double_1, ref List<RectangleF> list_0)
        {
            _ = list_0.RemoveAll(rectangleF => rectangleF.Bottom.LessOrEqualsInPrecision4(double_1));
            for (int num = 0; num < list_0.Count; num++)
            {
                RectangleF rectangleF_ = list_0[num];
                if (rectangleF_.Top.LessThanInP4(double_1))
                {
                    Smethod7(ref rectangleF_, double_1);
                    list_0[num] = rectangleF_;
                }
            }
        }

        private static void Smethod7(ref RectangleF rectangleF_0, double double_1)
        {
            double height = rectangleF_0.Bottom - double_1;
            rectangleF_0.Y = double_1;
            rectangleF_0.Height = height;
        }

        private static void Smethod8(ref List<UnitPoint> list_0, double double_1)
        {
            if (list_0.Count < 4)
            {
                return;
            }
            bool flag;
            do
            {
                flag = false;
                int num = list_0.Count - 2;
                int num2 = num;
                while (num2 > 1)
                {
                    UnitPoint unitPoint = list_0[num2];
                    UnitPoint unitPoint_ = list_0[num2 - 1];
                    if (!unitPoint.IsConnected(unitPoint_, double_1))
                    {
                        num2--;
                        continue;
                    }
                    UnitPoint unitPoint_2 = list_0[num2 + 1];
                    UnitPoint unitPoint_3 = list_0[num2 - 2];
                    UnitPoint item = Smethod9(unitPoint_2, unitPoint_3);
                    list_0.Insert(num2 + 1, item);
                    list_0.RemoveAt(num2);
                    list_0.RemoveAt(num2 - 1);
                    flag = true;
                    break;
                }
            }
            while (flag);
        }

        private static UnitPoint Smethod9(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return new UnitPoint(unitPoint_0.X, unitPoint_1.Y);
        }

        private static void Smethod10(ref List<UnitPoint> list_0, RectangleF rectangleF_0)
        {
            list_0 = Smethod11(rectangleF_0, list_0);
            if (list_0.Count != 0)
            {
                UnitPoint unitPoint_ = list_0.First();
                UnitPoint unitPoint_2 = list_0.Last();
                Smethod12(rectangleF_0, unitPoint_, bool_0: true, ref list_0);
                Smethod12(rectangleF_0, unitPoint_2, bool_0: false, ref list_0);
            }
        }

        private static List<UnitPoint> Smethod11(RectangleF rectangleF_0, List<UnitPoint> list_0)
        {
            List<UnitPoint> list = [];
            List<UnitPoint> list2 = [];
            bool flag = false;
            double num = double_0 - Configuration.GetConfiguration().DistanceBetweenShapes;
            rectangleF_0 = new RectangleF(rectangleF_0.Left + num, rectangleF_0.Top + num, rectangleF_0.Width - (num * 2.0), rectangleF_0.Height - (num * 2.0));
            for (int i = 0; i < list_0.Count; i++)
            {
                UnitPoint unitPoint = list_0[i];
                UnitPoint unitPoint_0 = StickPointInsideRectBorder(rectangleF_0, unitPoint);
                if (!unitPoint_0.IsEqual(unitPoint))
                {
                    if (unitPoint_0.X.EqualsInPrecision4(rectangleF_0.Right))
                    {
                        list.Clear();
                    }
                    if (unitPoint_0.Y.EqualsInPrecision4(rectangleF_0.Bottom))
                    {
                        list.Add(unitPoint_0);
                        break;
                    }
                    if ((unitPoint.Y - unitPoint_0.Y).GreaterThanInP4(double_0))
                    {
                        list.Add(unitPoint_0);
                        break;
                    }
                    list.Add(unitPoint_0);
                    flag = true;
                    list2.Add(unitPoint);
                }
                else
                {
                    if (flag)
                    {
                        flag = false;
                        UnitPoint unitPoint_1 = list2.Last();
                        list.Add(StickPointInsideRectBorder(rectangleF_0, unitPoint_1));
                        list2.Clear();
                    }
                    if (!list.Any(unitPoint_2 => unitPoint_2.EqualsInPrecision4(unitPoint_0)))
                    {
                        list.Add(unitPoint_0);
                    }
                }
            }
            if (list.Count == 1 && (rectangleF_0.Right.EqualsInPrecision4(list[0].X) || rectangleF_0.Left.EqualsInPrecision4(list[0].X)) && (rectangleF_0.Top.EqualsInPrecision4(list[0].Y) || rectangleF_0.Bottom.EqualsInPrecision4(list[0].Y)))
            {
                list.Clear();
            }
            return list;
        }

        private static void Smethod12(RectangleF rectangleF_0, UnitPoint unitPoint_0, bool bool_0, ref List<UnitPoint> list_0)
        {
            double num = unitPoint_0.XWhole - rectangleF_0.Left;
            double num2 = rectangleF_0.Right - unitPoint_0.XWhole;
            double num3 = unitPoint_0.YWhole - rectangleF_0.Top;
            double num4 = rectangleF_0.Bottom - unitPoint_0.YWhole;
            if (bool_0)
            {
                if (!(num3 < 0.0) && num2 >= 0.0)
                {
                    if (num2 <= double_0)
                    {
                        UnitPoint item = unitPoint_0;
                        item.XWhole += num2;
                        list_0.Insert(0, item);
                    }
                    else
                    {
                        UnitPoint item2 = unitPoint_0;
                        item2.YWhole -= num3;
                        list_0.Insert(0, item2);
                    }
                }
                else if (num3 <= 0.0)
                {
                    UnitPoint value = unitPoint_0;
                    value.YWhole -= num3;
                    list_0[0] = value;
                }
                else
                {
                    UnitPoint value2 = unitPoint_0;
                    value2.XWhole += num2;
                    list_0[0] = value2;
                }
            }
            else if (!(num4 < 0.0) && num >= 0.0)
            {
                if (num4 <= double_0)
                {
                    UnitPoint item3 = unitPoint_0;
                    item3.YWhole += num4;
                    list_0.Add(item3);
                }
                else
                {
                    UnitPoint item4 = unitPoint_0;
                    item4.XWhole -= num;
                    list_0.Add(item4);
                }
            }
            else if (num4 <= 0.0)
            {
                UnitPoint value3 = unitPoint_0;
                value3.YWhole += num4;
                list_0[^1] = value3;
            }
            else
            {
                UnitPoint value4 = unitPoint_0;
                value4.XWhole -= num;
                list_0[^1] = value4;
            }
        }

        public static UnitPoint StickPointInsideRectBorder(RectangleF rectangleF0, UnitPoint unitPoint0)
        {
            double num = unitPoint0.XWhole - rectangleF0.Left;
            double num2 = rectangleF0.Right - unitPoint0.XWhole;
            double num3 = unitPoint0.YWhole - rectangleF0.Top;
            double num4 = rectangleF0.Bottom - unitPoint0.YWhole;
            UnitPoint result = unitPoint0;
            if (num3 < 0.0)
            {
                result.YWhole -= num3;
            }
            if (num2 < 0.0)
            {
                result.XWhole += num2;
            }
            if (num4 < 0.0)
            {
                result.YWhole += num4;
            }
            if (num < 0.0)
            {
                result.XWhole -= num;
            }
            return result;
        }

        private static List<UnitPoint> Smethod13(List<UnitPoint> list_0)
        {
            double double_ = 0.001;
            for (int i = 0; i < list_0.ToList().Count; i++)
            {
                UnitPoint item = list_0[i];
                if (item.X.EqualsInPrecision(0.0, double_))
                {
                    int index = (i + 1) % list_0.Count;
                    UnitPoint unitPoint = list_0[index];
                    if (unitPoint.X.EqualsInPrecision(0.0, double_) && unitPoint.Y.LessOrEqualsInPrecision(item.Y, double_))
                    {
                        _ = list_0.Remove(item);
                        _ = Smethod13(list_0);
                    }
                }
            }
            return list_0;
        }

        private static PolyLineTool Smethod14(List<UnitPoint> list_0, Size size_0, UnitPoint unitPoint_0)
        {
            for (int i = 0; i < list_0.Count - 1; i++)
            {
                if (list_0[i].EqualsInPrecision4(list_0[i + 1]))
                {
                    list_0.RemoveAt(i);
                    i--;
                }
            }
            list_0 = Smethod13(list_0);
            UnitPoint unitPoint_1 = list_0.First();
            UnitPoint unitPoint_2 = list_0.Last();
            List<LineTool> list =
            [
                LineTool.GetLine(new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.0, size_0.Height))),
                LineTool.GetLine(new LineParameter(new UnitPoint(0.0, size_0.Height), new UnitPoint(size_0.Width, size_0.Height))),
                LineTool.GetLine(new LineParameter(new UnitPoint(size_0.Width, size_0.Height), new UnitPoint(size_0.Width, 0.0))),
                LineTool.GetLine(new LineParameter(new UnitPoint(size_0.Width, 0.0), new UnitPoint(0.0, 0.0))),
            ];
            List<LineTool> list2 = list;
            List<UnitPoint> list3 = [];
            LineTool? lineTool = list2.FirstOrDefault(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_2, CommonConstants.IntersectionTestTolerance));
            LineTool? lineTool2 = list2.FirstOrDefault(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_1, CommonConstants.IntersectionTestTolerance));
            if (lineTool == lineTool2)
            {
                return PolyLineTool.GetPolyLine(new PolyLineParameter([.. list_0]));
            }
            List<UnitPoint> list4 = [.. list_0, unitPoint_0];
            int num = list2.IndexOf(lineTool ?? throw new UnreachableException("lineTool has no value."));
            int num2 = lineTool2 == null ? -1 : list2.IndexOf(lineTool2);
            list3.Add(lineTool.LineParam.EndPoint);
            int num3 = (num + 1) % list2.Count;
            while (num3 != num && num3 != num2)
            {
                list3.Add(list2[num3].LineParam.EndPoint);
                num3++;
                num3 %= list2.Count;
            }
            list_0.AddRange(list3);
            return PolyLineTool.GetPolyLine(new PolyLineParameter([.. list_0]));
        }

        internal static List<RemnantCandidate>? Smethod19(RectangleF rectangleF_0, List<CAMShapeTool> list_0, List<RemnantTool> list_1, List<UsedPortionTool> list_2)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                double num3 = Math.Max(0.1, Configuration.GetConfiguration().CuttingOffset);
                using SKPath remaining = CreateStockBoundary(GetDrawingBounds(rectangleF_0), list_2, keepCoveredSheet: true);
                foreach (RemnantTool item2 in list_1)
                {
                    if (item2 != null && item2.IsValidRemnant)
                    {
                        using SKPath kerf = CreateRemnantKerf(item2.RemnantParam.Points, num3 / 2.0, CommonConstants.MMScan);
                        ShapeClippingHelper.Exclude(remaining, kerf);
                    }
                }
                List<CloseShapeTool>? list = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(remaining));
                if (list.IsNullOrEmpty())
                {
                    return null;
                }
                list = Smethod62(list);
                if (list.IsNullOrEmpty())
                {
                    return null;
                }
                List<UnitPoint> list_3 = Smethod24(list_0);
                List<CloseShapeTool> list2 = [];
                List<CloseShapeTool> list3 = [];
                foreach (CloseShapeTool item3 in list)
                {
                    if (Smethod23(item3, list_3))
                    {
                        list3.Add(item3);
                    }
                    else
                    {
                        list2.Add(item3);
                    }
                }
                Smethod20(list3, list2);
                List<RemnantCandidate> list4 = [];
                {
                    foreach (CloseShapeTool item4 in list3)
                    {
                        List<CloseShapeTool> list5 = [];
                        foreach (CloseShapeTool item5 in list2)
                        {
                            if (item4.BoundingBox.IntersectsWith(item5.BoundingBox))
                            {
                                list5.Add(item5);
                            }
                        }
                        if (!list5.IsNullOrEmpty())
                        {
                            for (int j = 0; j < list5.Count; j++)
                            {
                                CloseShapeTool closeShapeTool = list5[j];
                                if (closeShapeTool != null)
                                {
                                    CloseShapeTool? closeShapeTool2 = Smethod22(list5[j], num3);
                                    if (closeShapeTool2 != null)
                                    {
                                        closeShapeTool2.FamilyId = list5[j].FamilyId;
                                        list5[j] = closeShapeTool2;
                                    }
                                }
                            }
                        }
                        RemnantCandidate @class = new()
                        {
                            CloseShapeTool_0 = item4,
                            List_0 = list5
                        };
                        RemnantCandidate item = @class;
                        list4.Add(item);
                    }
                    return list4;
                }
            }
            return null;
        }

        private static Rect GetDrawingBounds(RectangleF bounds)
        {
            return new(bounds.Left, -bounds.Bottom, bounds.Width, bounds.Height);
        }

        internal static SKPath CreateStockBoundary(Rect bounds, List<UsedPortionTool>? usedPortions, bool keepCoveredSheet = false)
        {
            SKPath remaining = ShapeClippingHelper.Rectangle(bounds);
            try
            {
                foreach (UsedPortionTool portion in usedPortions ?? [])
                {
                    if (portion == null)
                    {
                        continue;
                    }

                    using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(portion));
                    ShapeClippingHelper.Exclude(remaining, cut);
                }
                if (!keepCoveredSheet || !remaining.IsEmpty)
                {
                    return remaining;
                }
            }
            catch
            {
                remaining.Dispose();
                throw;
            }
            remaining.Dispose();
            return ShapeClippingHelper.Rectangle(bounds);
        }

        private static void Smethod20(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            for (int i = 0; i < list_0.Count; i++)
            {
                CloseShapeTool closeShapeTool = list_0[i];
                if (closeShapeTool == null)
                {
                    continue;
                }
                List<CloseShapeTool> list = [.. list_0.Take(i)];
                list.AddRange([.. list_0.Skip(i + 1)]);
                using SKPath region = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShapeTool));
                for (int j = 0; j < list.Count; j++)
                {
                    CloseShapeTool closeShapeTool2 = list[j];
                    if (closeShapeTool2 != null)
                    {
                        using SKPath other = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShapeTool2));
                        CloseShapeTool? closeShapeTool3 = ShapeClippingHelper.IsInside(region, other) ? closeShapeTool :
                            ShapeClippingHelper.IsInside(other, region) ? closeShapeTool2 : null;
                        if (closeShapeTool3 != null)
                        {
                            _ = list_0.Remove(closeShapeTool3);
                            i--;
                            break;
                        }
                    }
                }
            }
            if (list_0.IsNullOrEmpty() || list_1.IsNullOrEmpty())
            {
                return;
            }
            for (int k = 0; k < list_0.Count; k++)
            {
                CloseShapeTool closeShapeTool4 = list_0[k];
                if (closeShapeTool4 == null)
                {
                    continue;
                }
                using SKPath region = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShapeTool4));
                for (int l = 0; l < list_1.Count; l++)
                {
                    CloseShapeTool closeShapeTool5 = list_1[l];
                    if (closeShapeTool5 != null)
                    {
                        using SKPath other = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShapeTool5));
                        if (ShapeClippingHelper.IsInside(region, other))
                        {
                            k--;
                            _ = list_0.Remove(closeShapeTool4);
                            break;
                        }
                    }
                }
            }
        }

        private static SKPath CreateRemnantKerf(IEnumerable<UnitPoint> points, double width, double extension)
        {
            List<UnitPoint> trace = [.. points.Distinct()];
            if (trace.Count < 2)
            {
                return new SKPath();
            }

            UnitPoint start = trace[0];
            UnitPoint end = trace[^1];
            trace[0] = HitUtil.LineEndpointFloating(start, LineHelper.LineAngleR(trace[1], start, 0.0), extension, bool0: false);
            trace[^1] = HitUtil.LineEndpointFloating(end, LineHelper.LineAngleR(trace[^2], end, 0.0), extension, bool0: false);
            trace.Reverse();
            using SKPath path = new();
            path.AddPoly([.. trace.Select(point => new SKPoint((float)point.XWhole, (float)-point.YWhole))], close: false);
            return ShapeClippingHelper.Widen(path, width);
        }

        private static CloseShapeTool? Smethod22(CloseShapeTool? closeShapeTool_0, double double_1)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            using SKPath region = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShapeTool_0));
            using SKPath stroke = ShapeClippingHelper.Widen(region, double_1 / 2.0);
            using SKPath outlinedPath = stroke.Simplify();
            if (outlinedPath == null || outlinedPath.IsEmpty)
            {
                return null;
            }
            List<CloseShapeTool> list = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(outlinedPath));
            return list != null && list.Count != 0
                ? (from closeShapeTool in list
                   where closeShapeTool != null
                   orderby closeShapeTool.BoundingBox.Height descending
                   select closeShapeTool).FirstOrDefault()
                : null;
        }

        private static bool Smethod23(CloseShapeTool closeShapeTool_0, List<UnitPoint> list_0)
        {
            const double tolerance = 0.01;
            using SKPath region = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShapeTool_0));
            using SKPath edge = ShapeClippingHelper.Widen(region, tolerance * 2, SKStrokeJoin.Round);
            foreach (UnitPoint item in list_0)
            {
                float x = (float)item.XWhole;
                float y = (float)-item.YWhole;
                if (region.Contains(x, y) || edge.Contains(x, y))
                {
                    return false;
                }
            }
            return true;
        }

        private static List<UnitPoint> Smethod24(List<CAMShapeTool> list_0)
        {
            List<UnitPoint> list = [];
            foreach (CAMShapeTool item in list_0)
            {
                UnitPoint firstShapePoint = item.CAMShapeParam.RequireClosedShapeOuterLayer().FirstShapePoint;
                if (!(firstShapePoint == UnitPoint.Empty))
                {
                    list.Add(firstShapePoint);
                }
            }
            return list;
        }

        internal static RemnantTool? Smethod34(CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0)
        {
            if (wpfcamCanvas_0 != null && wpfcamCanvas_0.RemnantShapes != null && !(unitPoint_0 == UnitPoint.Empty))
            {
                foreach (RemnantTool remnantShape in wpfcamCanvas_0.RemnantShapes)
                {
                    if (Smethod35(remnantShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, wpfcamCanvas_0))
                    {
                        return remnantShape;
                    }
                }
                return null;
            }
            return null;
        }

        private static bool Smethod35(UnitPoint[]? ilist_0, UnitPoint unitPoint_0, CamCanvas icanvas_0)
        {
            if (ilist_0 == null)
            {
                return false;
            }
            int num = ilist_0.Length - 1;
            double num2 = icanvas_0.CoOrdinateSys.GetHitWidth();
            if (num2 > 3.0)
            {
                num2 = 3.0;
            }
            int num3 = 0;
            while (true)
            {
                if (num3 < num)
                {
                    if (LineHelper.IsFloatingPointInLine(ilist_0[num3], ilist_0[num3 + 1], unitPoint_0, num2))
                    {
                        break;
                    }
                    num3++;
                    continue;
                }
                return false;
            }
            return true;
        }

        internal static CAMShapeTool? Smethod36(RectangleF rectangleF_0, Avalonia.Media.Color fill)
        {
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(rectangleF_0.Left, rectangleF_0.Top), rectangleF_0.Width, rectangleF_0.Height));
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
            CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapeTool);
            if (cAMShapeTool == null)
            {
                return null;
            }
            cAMShapeTool.DrawingFillColor = fill.ToString("X", null);
            return cAMShapeTool;
        }

        internal static List<CloseShapeTool>? Smethod37(RectangleF rectangleF_0, List<UsedPortionTool> list_0)
        {
            using SKPath remaining = CreateStockBoundary(GetDrawingBounds(rectangleF_0), list_0, keepCoveredSheet: true);
            List<CloseShapeTool> contours = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(remaining));
            return contours.Count == 0 ? null : contours;
        }

        internal static bool Smethod38(RemnantTool remnantTool_0)
        {
            List<UnitPoint> polylinePoints = remnantTool_0.RemnantParam.Remnant.PolyLineParam.PolylinePoints;
            return !polylinePoints.IsNullOrEmpty() && polylinePoints.Count != 1;
        }

        internal static TextTool? CreateStockSizeLabel(SKPath region, RectangleF sheetSize, double scale = 1.0)
        {
            if (region.IsEmpty)
            {
                return null;
            }
            List<CloseShapeTool> list = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(region, scale));
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            SKRect bounds = region.TightBounds;
            RectangleF rectangleF = new(bounds.Left * scale, Math.Abs(bounds.Top * scale),
                bounds.Width * scale, bounds.Height * scale);
            CloseShapeTool? closeShapeTool = list.First();
            if (list.Count > 1)
            {
                closeShapeTool = Smethod61(rectangleF, list);
                if (closeShapeTool == null)
                {
                    return null;
                }
            }
            double mMScan = CommonConstants.MMScan;
            UnitPoint unitPoint_ = closeShapeTool.CenterOfGravity();
            double mMScan2 = CommonConstants.MMScan;
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(0.0), mMScan2, bool0: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(180.0), mMScan2, bool0: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, p2));
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            drawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            List<UnitPoint>? list2 = Smethod44(line, drawingObjects, bool_0: true);
            if (list2.IsNullOrEmpty())
            {
                return null;
            }
            list2 = [.. list2.OrderBy(unitPoint2 => unitPoint2.X)];
            line.LineParam.StartPoint = list2.First();
            line.LineParam.EndPoint = list2.Last();
            unitPoint_ = LineHelper.LineMidpoint(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double num = Math.Min(rectangleF.Width, rectangleF.Height) / (12.0 * mMScan);
            string t = $"{sheetSize.Width.Round()} X {sheetSize.Height.Round()} {Configuration.GetConfiguration().MeasurementUnit}";
            TextParameter textParameter_ = new(new UnitPoint(0.0, num), t, 0.0, 0.0, new CadFont(CadFont.DefaultFamily, 10f), CadFontStyle.Regular, num, 0.0, 1.0);
            TextTool text = TextTool.GetText(textParameter_);
            RectangleF rectangle = text.GetRectangle();
            double num2 = line.LineParam.Length - (10.0 * mMScan);
            if (num2 >= closeShapeTool.BoundingBox.Width)
            {
                num2 = closeShapeTool.BoundingBox.Width / 2.0;
            }
            double num3 = unitPoint_.X - (num2 / 2.0);
            double num4 = num3 - closeShapeTool.BoundingBox.Left;
            if (num4 < 0.0)
            {
                num3 = closeShapeTool.BoundingBox.Left;
                num2 -= Math.Abs(num4);
            }
            double num5 = num3 + num2;
            double num6 = closeShapeTool.BoundingBox.Right - num5;
            if (num6 < 0.0)
            {
                num2 -= Math.Abs(num6);
            }
            double width = rectangle.Width;
            double height = rectangle.Height;
            double num7 = height / width;
            double num8 = num2 * num7;
            if (num8 >= closeShapeTool.BoundingBox.Height)
            {
                num8 = closeShapeTool.BoundingBox.Height / 2.0;
            }
            double num9 = unitPoint_.Y - (num8 / 2.0);
            double num10 = num9 - closeShapeTool.BoundingBox.Top;
            if (num10 < 0.0)
            {
                num9 = closeShapeTool.BoundingBox.Top;
                num8 -= Math.Abs(num10);
            }
            double num11 = num9 + num8;
            double num12 = closeShapeTool.BoundingBox.Bottom - num11;
            if (num12 < 0.0)
            {
                num8 -= Math.Abs(num12);
            }
            double num13 = 80.0 * mMScan * scale;
            double num14 = 35.0 * mMScan * scale;
            if (num8 < num14)
            {
                num8 = num14;
            }
            if (num8 > num13)
            {
                num8 = num13;
            }
            text.TextParam.TextWidth = 0.0;
            text.TextParam.FontSize = num8;
            rectangle = text.GetRectangle();
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangle);
            UnitPoint offSet = new(unitPoint_.X - unitPoint.X, unitPoint_.Y - unitPoint.Y);
            text.Move(offSet);
            text.TextParam.FillText = true;
            return text;
        }

        public static List<UsedPortionTool>? GetExistingUsedPortionTools(CamCanvas? wpfcamCanvas0)
        {
            if (wpfcamCanvas0 == null)
            {
                return null;
            }
            if (wpfcamCanvas0.StockSheetId < 0)
            {
                return [.. wpfcamCanvas0.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
            }
            StockSheetInfo? stockSheetInfo = StockHelper.FindStockSheetInfo(wpfcamCanvas0.StockSheetId);
            return stockSheetInfo is null and not StockUsedSheetInfo
                ? null
                : stockSheetInfo is not StockUsedSheetInfo stockUsedSheetInfo_ ? null : StockHelper.CreateUsedPortionTools(stockUsedSheetInfo_);
        }

        public static List<RemnantTool>? ResolveRemnants(RemnantTool? remnantTool0, IReadOnlyList<RemnantTool>? list0, List<UsedPortionTool>? list1, RectangleF rectangleF0, double double1)
        {
            List<RemnantTool> list = [];
            if (remnantTool0 != null)
            {
                list.Add((RemnantTool)remnantTool0.Clone());
            }
            if (list0 != null)
            {
                list.AddRange([.. list0.Select(remnantTool2 => (RemnantTool)remnantTool2.Clone())]);
            }
            if (list.IsNullOrEmpty())
            {
                return list;
            }
            list.ForEach(remnantTool2 =>
            {
                remnantTool2.IsValidRemnant = false;
            });
            if (list1 != null && list1.Count > 0)
            {
                foreach (RemnantTool item in list.ToList())
                {
                    List<RemnantTool>? list2 = Smethod40(item, list1);
                    if (list2 != null && list2.Count != 0)
                    {
                        int num = list.IndexOf(item);
                        if (num != -1)
                        {
                            list2.ForEach(remnantTool2 =>
                            {
                                remnantTool2.IsValidRemnant = false;
                            });
                            _ = list.Remove(item);
                            list.InsertRange(num, list2);
                        }
                    }
                    else
                    {
                        _ = list.Remove(item);
                    }
                }
                if (list == null || list.Count == 0)
                {
                    return list;
                }
            }
            double piercingHoleRadius = LeadHelper.GetPiercingHoleRadius(double1);
            using SKPath remaining = CreateStockBoundary(GetDrawingBounds(rectangleF0), list1, keepCoveredSheet: true);
            List<List<IDrawObject>> list3 = [.. (list1 ?? [])
                .Select(portion => portion?.CAMShapeParam.ClosedShapeOuterLayer?.CloseShapeParam.DrawingObjects)
                .Where(objects => objects is { Count: > 0 })
                .Select(objects => ShapeHelper.ConvertShapesToLinesAndCurves([.. objects ?? throw new UnreachableException("objects has no value.")]))];
            CAMShapeTool? cAMShapeTool2 = CreateCamShapeFromStock(remaining);
            if (cAMShapeTool2 == null)
            {
                return list;
            }
            CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer();
            List<IDrawObject> drawingObjects = closedShapeOuterLayer.CloseShapeParam.DrawingObjects;
            drawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            for (int num3 = 0; num3 < list.Count; num3++)
            {
                RemnantTool remnantTool_1 = list[num3];
                if (remnantTool_1 != null)
                {
                    List<RemnantTool> list_2 = [.. list.Where(remnantTool2 => remnantTool2 != remnantTool_1)];
                    RemnantTool? remnantTool = Smethod50(remnantTool_1, drawingObjects, list_2, list3, piercingHoleRadius);
                    if (remnantTool != null)
                    {
                        remnantTool.IsValidRemnant = true;
                        list[num3] = remnantTool;
                    }
                }
            }
            if (!list.IsNullOrEmpty())
            {
                Smethod56(list, drawingObjects);
            }
            return list;
        }

        private static List<RemnantTool>? Smethod40(RemnantTool? remnantTool_0, List<UsedPortionTool> list_0)
        {
            if (remnantTool_0 == null)
            {
                return null;
            }
            if (list_0.IsNullOrEmpty())
            {
                List<RemnantTool> list = [remnantTool_0];
                return list;
            }
            PolyLineTool polyLine = remnantTool_0.GetPolyLine();
            if (polyLine == null)
            {
                List<RemnantTool> list2 = [remnantTool_0];
                return list2;
            }
            List<LineTool> list3 = PolylineHelper.DividePolyLineToLines(polyLine);
            if (list3.IsNullOrEmpty())
            {
                List<RemnantTool> list4 = [remnantTool_0];
                return list4;
            }
            List<RemnantTool> list5 = [];
            List<List<LineTool>> list6 = [list3];
            List<List<LineTool>>? list_1 = list6;
            list_1 = Smethod41(list_1, list_0);
            if (list_1.IsNullOrEmpty())
            {
                return list5;
            }
            foreach (List<LineTool> item in list_1)
            {
                _ = item.RemoveAll(lineTool_0 => lineTool_0.LineParam.Length.EqualsInPrecision4(0.0));
                RemnantTool? remnantTool = Smethod49(item);
                if (remnantTool != null)
                {
                    list5.Add(remnantTool);
                }
            }
            return list5;
        }

        private static List<List<LineTool>>? Smethod41(List<List<LineTool>> list_0, List<UsedPortionTool> list_1)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = [];
            for (int i = 0; i < list_1.Count; i++)
            {
                UsedPortionTool usedPortionTool = list_1[i];
                if (usedPortionTool != null && usedPortionTool.CAMShapeParam != null && usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer != null && usedPortionTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects != null)
                {
                    List<IDrawObject> list = ShapeHelper.ConvertShapesToLinesAndCurves(usedPortionTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId());
                    if (list != null && list.Count != 0)
                    {
                        dictionary.Add(usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer, list);
                    }
                }
            }
            for (int j = 0; j < list_0.Count; j++)
            {
                List<LineTool> list2 = list_0[j];
                foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item2 in dictionary)
                {
                    Tuple<bool, List<List<LineTool>>>? tuple = Smethod42(item2.Key, item2.Value, [.. list2]);
                    if (tuple == null)
                    {
                        continue;
                    }
                    List<List<LineTool>> item = tuple.Item2;
                    if (!item.IsNullOrEmpty())
                    {
                        _ = item.RemoveAll(list3 => list3.Count == 0);
                    }
                    if (!item.IsNullOrEmpty())
                    {
                        if (!tuple.Item1)
                        {
                            list2.Clear();
                            list2.AddRange(item.First());
                            continue;
                        }
                        list_0.InsertRange(j, item);
                        _ = list_0.Remove(list2);
                        j--;
                        break;
                    }
                    list_0.RemoveAt(j);
                    j--;
                    break;
                }
            }
            return list_0;
        }

        private static Tuple<bool, List<List<LineTool>>>? Smethod42(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, List<LineTool> list_1)
        {
            if (list_1.IsNullOrEmpty())
            {
                return null;
            }
            bool item = false;
            List<List<LineTool>> list = [];
            foreach (LineTool lineTool_0 in list_1.ToList())
            {
                bool flag = closeShapeTool_0.IsPointInside(lineTool_0.LineParam.StartPoint);
                bool flag2 = closeShapeTool_0.IsPointInside(lineTool_0.LineParam.EndPoint);
                bool flag3 = closeShapeTool_0.IsPointInside(LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint));
                List<UnitPoint>? list2 = Smethod44(lineTool_0, list_0);
                if (list2 == null)
                {
                    continue;
                }
                if (list2.Count == 0)
                {
                    if ((flag || flag2) && flag && flag2 && Smethod43(lineTool_0, list_1, list))
                    {
                        item = true;
                        break;
                    }
                    continue;
                }
                list2 = [.. list2.Distinct()];
                if (list2.Count == 1)
                {
                    UnitPoint unitPoint_ = list2.First();
                    if (unitPoint_.EqualsInPrecision4(lineTool_0.LineParam.StartPoint))
                    {
                        if (!flag2 && !flag3)
                        {
                            continue;
                        }
                        if (flag2 && flag3 && Smethod43(lineTool_0, list_1, list))
                        {
                            item = true;
                            break;
                        }
                    }
                    else if (unitPoint_.EqualsInPrecision4(lineTool_0.LineParam.EndPoint))
                    {
                        if (!flag && !flag3)
                        {
                            continue;
                        }
                        if (flag && flag3 && Smethod43(lineTool_0, list_1, list))
                        {
                            item = true;
                            break;
                        }
                    }
                }
                else if (list2.Count == 2)
                {
                    bool flag4 = list2.Any(unitPoint_2 => unitPoint_2.EqualsInPrecision4(lineTool_0.LineParam.StartPoint));
                    bool flag5 = list2.Any(unitPoint_2 => unitPoint_2.EqualsInPrecision4(lineTool_0.LineParam.EndPoint));
                    if (flag4 && flag5)
                    {
                        if (!flag3)
                        {
                            continue;
                        }
                        if (Smethod43(lineTool_0, list_1, list))
                        {
                            item = true;
                            break;
                        }
                    }
                }
                List<List<LineTool>> list3 = Smethod47(lineTool_0, list_1, list2);
                if (!list3.IsNullOrEmpty())
                {
                    item = true;
                    _ = list3.RemoveAll(list4 => list4.Count == 0);
                    list.AddRange(list3);
                    list_1.Clear();
                    break;
                }
            }
            if (list.Count == 0)
            {
                list.Add(list_1);
            }
            return Tuple.Create(item, list);
        }

        private static bool Smethod43(LineTool lineTool_0, List<LineTool> list_0, List<List<LineTool>> list_1)
        {
            List<List<LineTool>>? list = Smethod46(lineTool_0, list_0);
            if (list.IsNullOrEmpty())
            {
                return false;
            }
            _ = list.RemoveAll(list2 => list2.Count == 0);
            list_1.AddRange(list);
            list_0.Clear();
            return true;
        }

        internal static List<UnitPoint>? Smethod44(LineTool lineTool_0, List<IDrawObject> list_0, bool bool_0 = false)
        {
            if (lineTool_0 != null && list_0 != null)
            {
                List<UnitPoint> list = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    IDrawObject drawObject = list_0[i];
                    if (drawObject != null && drawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        UnitPoint item = LineHelper.FindApparentIntersectPoint(lineTool_0, drawObject as LineTool, bool_0, bool1: false);
                        if (!item.IsEmpty && !item.IsNaN && !item.IsNull)
                        {
                            list.Add(item);
                        }
                    }
                }
                return list;
            }
            return null;
        }

        private static List<UnitPoint> Smethod45(UnitPoint unitPoint_0, List<UnitPoint> list_0)
        {
            Dictionary<UnitPoint, double> dictionary = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                UnitPoint unitPoint = list_0[i];
                if (!dictionary.ContainsKey(unitPoint))
                {
                    dictionary.Add(unitPoint, PointHelper.Distance(unitPoint_0, unitPoint));
                }
            }
            dictionary = dictionary.OrderBy(keyValuePair_0 => keyValuePair_0.Value).ToDictionary(keyValuePair_0 => keyValuePair_0.Key, keyValuePair_0 => keyValuePair_0.Value);
            list_0 = [.. dictionary.Select(keyValuePair_0 => keyValuePair_0.Key)];
            return list_0;
        }

        private static List<List<LineTool>>? Smethod46(LineTool lineTool_0, List<LineTool> list_0)
        {
            if (lineTool_0 != null && list_0 != null)
            {
                List<List<LineTool>> list = [];
                int num = list_0.IndexOf(lineTool_0);
                List<LineTool> list2 = [.. list_0.Take(num).ToList()];
                list.Add(list2);
                list2 = [.. list_0.Skip(num + 1).ToList()];
                list.Add(list2);
                return list;
            }
            return null;
        }

        private static List<List<LineTool>> Smethod47(LineTool lineTool_0, List<LineTool> list_0, List<UnitPoint> list_1)
        {
            List<List<LineTool>> list = [];
            list_1 = Smethod45(lineTool_0.LineParam.StartPoint, list_1);
            if (list_1.IsNullOrEmpty())
            {
                return list;
            }
            list_1.Insert(0, lineTool_0.LineParam.StartPoint);
            list_1.Add(lineTool_0.LineParam.EndPoint);
            list_1 = [.. list_1.Distinct()];
            List<LineTool>? list2 = Smethod48(list_1);
            if (!list2.IsNullOrEmpty())
            {
                int num = list_0.IndexOf(lineTool_0);
                List<LineTool> list3 = [.. list_0.Take(num).ToList(), list2.First()];
                list.Add(list3);
                List<LineTool> list4 = [.. list2.Skip(1).ToList(), .. list_0.Skip(num + 1).ToList()];
                list.Add(list4);
            }
            return list;
        }

        private static List<LineTool>? Smethod48(List<UnitPoint> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<LineTool> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(i, list_0.Count);
                if (nextIndex != 0)
                {
                    UnitPoint p = list_0[i];
                    UnitPoint p2 = list_0[nextIndex];
                    LineTool line = LineTool.GetLine(new LineParameter(p, p2));
                    if (line != null)
                    {
                        list.Add(line);
                    }
                }
            }
            return list;
        }

        private static RemnantTool? Smethod49(List<LineTool> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<UnitPoint> list_1 = [];
            list_0.ForEach(lineTool_0 =>
            {
                list_1.AddRange(lineTool_0.GetPolylinePoints(isAllPoints: true));
            });
            RemnantTool remnantShape = RemnantTool.GetRemnantShape(new RemnantParameter([.. list_1]));
            return !Smethod38(remnantShape) ? null : remnantShape;
        }

        private static RemnantTool? Smethod50(RemnantTool? remnantTool_0, List<IDrawObject> list_0, List<RemnantTool> list_1, List<List<IDrawObject>> list_2, double double_1)
        {
            if (remnantTool_0 == null)
            {
                return null;
            }
            List<LineTool>? list = Smethod59(remnantTool_0);
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            LineTool? lineTool = list.First();
            LineTool? lineTool2 = list.Last();
            while (lineTool != null && lineTool.LineParam.Length.EqualsInPrecision4(0.0))
            {
                _ = list.Remove(lineTool);
                lineTool = list.FirstOrDefault();
            }
            if (lineTool != null && !list.IsNullOrEmpty())
            {
                while (lineTool2 != null && lineTool2.LineParam.Length.EqualsInPrecision4(0.0))
                {
                    _ = list.Remove(lineTool2);
                    lineTool2 = list.LastOrDefault();
                }
                if (lineTool2 != null && !list.IsNullOrEmpty())
                {
                    bool flag = Smethod52(lineTool, list_0, list_2, bool_0: true);
                    bool flag2 = Smethod52(lineTool2, list_0, list_2, bool_0: false);
                    if (flag && flag2)
                    {
                        return remnantTool_0;
                    }
                    if (flag && !flag2)
                    {
                        if (Smethod51(lineTool2, list_1, bool_0: false))
                        {
                            return remnantTool_0;
                        }
                        LineTool? lineTool3 = Smethod55(lineTool2, list_0, double_1, bool_0: false);
                        if (lineTool3 == null)
                        {
                            lineTool3 = Smethod54(lineTool2, list_1, double_1, bool_0: false);
                            if (lineTool3 == null)
                            {
                                return null;
                            }
                        }
                        _ = list.Remove(lineTool2);
                        list.Add(lineTool3);
                    }
                    else if (!flag && flag2)
                    {
                        if (Smethod51(lineTool, list_1, bool_0: true))
                        {
                            return remnantTool_0;
                        }
                        LineTool? lineTool4 = Smethod55(lineTool, list_0, double_1, bool_0: true);
                        if (lineTool4 == null)
                        {
                            lineTool4 = Smethod54(lineTool, list_1, double_1, bool_0: true);
                            if (lineTool4 == null)
                            {
                                return null;
                            }
                        }
                        _ = list.Remove(lineTool);
                        list.Insert(0, lineTool4);
                    }
                    else
                    {
                        bool flag3 = Smethod51(lineTool, list_1, bool_0: true);
                        bool flag4 = Smethod51(lineTool2, list_1, bool_0: false);
                        if (flag3 && flag4)
                        {
                            return remnantTool_0;
                        }
                        if (flag3 && !flag4)
                        {
                            LineTool? lineTool5 = Smethod55(lineTool2, list_0, double_1, bool_0: false);
                            if (lineTool5 == null)
                            {
                                lineTool5 = Smethod54(lineTool2, list_1, double_1, bool_0: false);
                                if (lineTool5 == null)
                                {
                                    return null;
                                }
                            }
                            _ = list.Remove(lineTool2);
                            list.Add(lineTool5);
                        }
                        else if (!flag3 && flag4)
                        {
                            LineTool? lineTool6 = Smethod55(lineTool, list_0, double_1, bool_0: true);
                            if (lineTool6 == null)
                            {
                                lineTool6 = Smethod54(lineTool, list_1, double_1, bool_0: true);
                                if (lineTool6 == null)
                                {
                                    return null;
                                }
                            }
                            _ = list.Remove(lineTool);
                            list.Insert(0, lineTool6);
                        }
                        else
                        {
                            LineTool? lineTool7 = Smethod55(lineTool, list_0, double_1, bool_0: true);
                            if (lineTool7 == null)
                            {
                                lineTool7 = Smethod54(lineTool, list_1, double_1, bool_0: true);
                                if (lineTool7 == null)
                                {
                                    return null;
                                }
                            }
                            LineTool? lineTool8 = Smethod55(lineTool2, list_0, double_1, bool_0: false);
                            if (lineTool8 == null)
                            {
                                lineTool8 = Smethod54(lineTool2, list_1, double_1, bool_0: false);
                                if (lineTool8 == null)
                                {
                                    return null;
                                }
                            }
                            _ = list.Remove(lineTool);
                            list.Insert(0, lineTool7);
                            _ = list.Remove(lineTool2);
                            list.Add(lineTool8);
                        }
                    }
                    return Smethod49(list);
                }
                return null;
            }
            return null;
        }

        private static bool Smethod51(LineTool lineTool_0, List<RemnantTool>? list_0, bool bool_0)
        {
            if (list_0 == null)
            {
                return false;
            }
            foreach (RemnantTool item in list_0)
            {
                if (item != null)
                {
                    List<LineTool>? list = Smethod59(item);
                    if (!list.IsNullOrEmpty() && Smethod53(lineTool_0, [.. list.Cast<IDrawObject>()], bool_0))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool Smethod52(LineTool lineTool_0, List<IDrawObject> list_0, List<List<IDrawObject>> list_1, bool bool_0)
        {
            bool result;
            if (result = Smethod53(lineTool_0, list_0, bool_0))
            {
                return result;
            }
            if (list_1.IsNullOrEmpty())
            {
                return result;
            }
            int num = 0;
            while (true)
            {
                if (num < list_1.Count)
                {
                    List<IDrawObject> list = list_1[num];
                    if (!list.IsNullOrEmpty() && (result = Smethod53(lineTool_0, list, bool_0)))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return result;
            }
            return result;
        }

        private static bool Smethod53(LineTool lineTool_0, List<IDrawObject> list_0, bool bool_0)
        {
            if (lineTool_0 != null && list_0 != null)
            {
                UnitPoint empty = (!bool_0) ? lineTool_0.LineParam.EndPoint : lineTool_0.LineParam.StartPoint;
                foreach (IDrawObject item in list_0)
                {
                    if (item != null && item.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool lineTool = (LineTool)item;
                        if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, empty, 0.0))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
            return false;
        }

        private static LineTool? Smethod54(LineTool lineTool_0, List<RemnantTool>? list_0, double double_1, bool bool_0)
        {
            if (list_0 == null)
            {
                return null;
            }
            foreach (RemnantTool item in list_0)
            {
                if (item == null)
                {
                    continue;
                }
                List<LineTool>? list = Smethod59(item);
                if (!list.IsNullOrEmpty())
                {
                    LineTool? lineTool = Smethod55(lineTool_0, [.. list.Cast<IDrawObject>()], double_1, bool_0);
                    if (lineTool != null)
                    {
                        return lineTool;
                    }
                }
            }
            return null;
        }

        private static LineTool? Smethod55(LineTool lineTool_0, List<IDrawObject> list_0, double double_1, bool bool_0)
        {
            LineTool lineTool_1 = (LineTool)lineTool_0.Clone();
            if (bool_0)
            {
                lineTool_1.ShapeParam.ChangeParameterOrder();
            }
            List<UnitPoint> list = [];
            foreach (IDrawObject item2 in list_0)
            {
                if (item2 == null || item2.ObjectType != CommonEnums.EShape.Line)
                {
                    continue;
                }
                LineTool? lineTool_2 = item2 as LineTool;
                UnitPoint item = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_2, bool0: false, bool1: false);
                if (item.IsEmpty)
                {
                    item = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_2, bool0: true, bool1: false);
                    if (item.IsEmpty)
                    {
                        continue;
                    }
                }
                list.Add(item);
            }
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            Dictionary<UnitPoint, double> dictionary_0 = [];
            list = [.. list.Distinct()];
            list.ForEach(unitPoint_0 =>
            {
                dictionary_0.Add(unitPoint_0, PointHelper.Distance(lineTool_1.LineParam.EndPoint, unitPoint_0));
            });
            UnitPoint key = dictionary_0.OrderBy(keyValuePair_0 => keyValuePair_0.Value).FirstOrDefault().Key;
            if (key == UnitPoint.Empty)
            {
                return null;
            }
            if (!PointHelper.Distance(lineTool_1.LineParam.EndPoint, key, bool0: true).LessOrEqualsInPrecision4(double_1))
            {
                return null;
            }
            lineTool_1.LineParam.EndPoint = key;
            if (bool_0)
            {
                lineTool_1.ShapeParam.ChangeParameterOrder();
            }
            return lineTool_1;
        }

        private static void Smethod56(List<RemnantTool> list_0, List<IDrawObject> list_1)
        {
            List<RemnantTool> list = [.. list_0.Where(remnantTool_0 => remnantTool_0.IsValidRemnant)];
            List<RemnantTool> list2 = [.. list_0.Where(remnantTool_0 => !remnantTool_0.IsValidRemnant)];
            bool flag = false;
            if (list.IsNullOrEmpty() || list2.IsNullOrEmpty())
            {
                return;
            }
            foreach (RemnantTool item in list)
            {
                bool isValidRemnant = item.IsValidRemnant;
                bool flag2 = Smethod57(item, list2, list_1);
                if (isValidRemnant && !flag2)
                {
                    flag = true;
                    item.IsValidRemnant = false;
                    break;
                }
            }
            if (flag)
            {
                flag = false;
                Smethod56(list_0, list_1);
            }
        }

        private static bool Smethod57(RemnantTool? remnantTool_0, List<RemnantTool> list_0, List<IDrawObject> list_1)
        {
            if (remnantTool_0 == null)
            {
                return false;
            }
            List<LineTool>? list = Smethod59(remnantTool_0);
            if (list.IsNullOrEmpty())
            {
                return false;
            }
            LineTool lineTool = list.First();
            LineTool lineTool2 = list.Last();
            bool flag = Smethod53(lineTool, list_1, bool_0: true);
            bool flag2 = Smethod53(lineTool2, list_1, bool_0: false);
            if (flag && flag2)
            {
                return true;
            }
            if (flag && !flag2)
            {
                List<RemnantTool>? list2 = Smethod58(lineTool2.LineParam.EndPoint, list_0);
                return !list2.IsNullOrEmpty() && list2.Any(remnantTool => remnantTool.IsValidRemnant);
            }
            if (!flag && flag2)
            {
                List<RemnantTool>? list3 = Smethod58(lineTool.LineParam.StartPoint, list_0);
                return !list3.IsNullOrEmpty() && list3.Any(remnantTool => remnantTool.IsValidRemnant);
            }
            List<RemnantTool>? list4 = Smethod58(lineTool.LineParam.StartPoint, list_0);
            if (list4.IsNullOrEmpty())
            {
                return false;
            }
            if (!list4.Any(remnantTool => remnantTool.IsValidRemnant))
            {
                return false;
            }
            list4 = Smethod58(lineTool2.LineParam.EndPoint, list_0);
            return !list4.IsNullOrEmpty() && list4.Any(remnantTool => remnantTool.IsValidRemnant);
        }

        private static List<RemnantTool>? Smethod58(UnitPoint unitPoint_0, List<RemnantTool>? list_0)
        {
            if (list_0 == null)
            {
                return null;
            }
            List<RemnantTool> list = [];
            foreach (RemnantTool item in list_0)
            {
                if (item == null)
                {
                    continue;
                }
                List<LineTool>? list2 = Smethod59(item);
                if (list2.IsNullOrEmpty())
                {
                    continue;
                }
                foreach (LineTool item2 in list2)
                {
                    if (LineHelper.IsFloatingPointInLine(item2.LineParam, unitPoint_0, 0.0))
                    {
                        list.Add(item);
                        break;
                    }
                }
            }
            return list;
        }

        private static List<LineTool>? Smethod59(RemnantTool remnantTool_0)
        {
            return remnantTool_0 == null
                ? null
                : remnantTool_0.RemnantParam.Remnant.Clone() is not PolyLineTool polyLineTool_
                ? null
                : PolylineHelper.DividePolyLineToLines(polyLineTool_);
        }

        internal static CAMShapeTool? CreateCamShapeFromStock(SKPath remaining)
        {
            List<CloseShapeTool>? list = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(remaining));
            return list.IsNullOrEmpty() ? null : CAMShapeTool.CreateCAMShape(Smethod62(list), null, null);
        }

        internal static CloseShapeTool? Smethod61(RectangleF rectangleF_0, List<CloseShapeTool> list_0)
        {
            IReadOnlyList<UnitPoint> boundingBoxPoints = RectangleHelper.GetBoundingBoxPoints(rectangleF_0);
            int num = 0;
            CloseShapeTool closeShapeTool;
            while (true)
            {
                if (num < list_0.Count)
                {
                    closeShapeTool = list_0[num];
                    IReadOnlyList<UnitPoint> boundingBoxPoints2 = RectangleHelper.GetBoundingBoxPoints(closeShapeTool.BoundingBox);
                    int num2 = 0;
                    for (int i = 0; i < boundingBoxPoints2.Count; i++)
                    {
                        UnitPoint unitPoint_0 = boundingBoxPoints2[i];
                        if (boundingBoxPoints.Any(unitPoint_1 => unitPoint_1.EqualsInPrecision(unitPoint_0, CommonConstants.MeetTolerance)))
                        {
                            num2++;
                        }
                    }
                    if (num2 >= 2)
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return null;
            }
            return closeShapeTool;
        }

        private static List<CloseShapeTool>? Smethod62(List<CloseShapeTool> list_0)
        {
            double double_ = 0.1;
            for (int i = 0; i < list_0.Count; i++)
            {
                CloseShapeTool closeShapeTool = list_0[i];
                if (closeShapeTool == null || closeShapeTool.BoundingBox.Height.LessOrEqualsInPrecision(double_, 1.0) || closeShapeTool.BoundingBox.Width.LessOrEqualsInPrecision(double_, 1.0))
                {
                    list_0.RemoveAt(i);
                    i--;
                }
            }
            return list_0.IsNullOrEmpty() ? null : list_0;
        }

    }
}
