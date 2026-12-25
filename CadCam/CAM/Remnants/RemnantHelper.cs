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
using SkiaSharp;
using SteelsFab.CadCam.CAM.Lead;
using Avalonia;

namespace SteelsFab.CadCam.CAM.Remnants
{
    internal static class RemnantHelper
    {
        internal class RemnantCandidate
        {
            public required CloseShapeTool CloseShapeTool_0 { get; set; }

            public required List<CloseShapeTool> List_0 { get; set; }
        }

        private enum Enum19
        {

        }

        private enum Enum20
        {

        }

        private static double double_0 = 10.0 * CommonConstants.MMScan;

        public static List<UnitPoint>? MegerPolyLineWithCloseShape(List<UnitPoint> list0, CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            if (closeShape.CloseShapeParam.DrawingObjects.First() is not PolyLineTool polyLineTool)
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
                if (!closeShape.IsPointInside(item2))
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
                if (ShapeIntersectionHelper.LineSegmentsIntersectExtended(fixLine, lightLineParameter, ref ix, ref iy) == ShapeIntersectionHelper.IntersectionResult.Intersection)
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
            RectangleF rectangleF = rectangleF0;
            Size size_ = new(rectangleF.Width, rectangleF.Height);
            Configuration configuration = Configuration.GetConfiguration();
            List<UnitPoint>? list = Smethod0(list0, configuration, rectangleF);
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
            UnitPoint secondUnitPoint = polyLineTool.PolyLineParam.PolylinePoints.Last();
            if (!unitPoint.EqualsInPrecision4(secondUnitPoint))
            {
                polyLineTool.PolyLineParam.PolylinePoints.Add(unitPoint);
            }
            List<IDrawObject> list2 = [polyLineTool];
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list2);
            if (closedShapes.Count is not 0 and <= 1)
            {
                CloseShapeTool closeShapeTool_ = closedShapes.First();
                List<UsedPortionTool> usedPortions = [.. list1.OfType<UsedPortionTool>()];
                List<CAMShapeTool> list4 = [];
                List<CAMShapeTool> list5 = [];
                foreach (UsedPortionTool item in usedPortions)
                {
                    if (ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(item.CAMShapeParam.RequireClosedShapeOuterLayer(), closeShapeTool_).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
                    {
                        if (item.BoundingBox.Right == rectangleF.Right)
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
                    foreach (CAMShapeTool camShape in list5)
                    {
                        list = MegerPolyLineWithCloseShape(list, camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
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
                return ResolveRemnants(remnantTool_, null, usedPortions, rectangleF, configuration.CuttingOffset);
            }
            return null;
        }

        private static List<UnitPoint>? Smethod0(IReadOnlyList<CAMShapeTool> camShapes, Configuration configuration, RectangleF rectangleF_0)
        {
            if (camShapes.Count == 0)
            {
                return null;
            }
            double mMScan = CommonConstants.MMScan;
            double double_0 = configuration.DistanceBetweenShapes * 2.0;
            IEnumerable<RectangleF> source = camShapes.Select(camShape =>
            {
                RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(camShape);
                boundingRectangleIncludingBevel.Inflate(double_0, double_0);
                boundingRectangleIncludingBevel.Method_0();
                if (configuration.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH)
                {
                    boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(camShape);
                    boundingRectangleIncludingBevel.Inflate(double_0, double_0);
                    boundingRectangleIncludingBevel.Method_1(4);
                }
                return boundingRectangleIncludingBevel;
            });
            source = source.Where(rectangleF3 => !rectangleF3.IsZero);
            List<RectangleF> rectangleFs = [.. source];
            List<UnitPoint> list = [];
            UnitPoint item = Smethod1(ref rectangleFs, rectangleF_0);
            if (!item.IsEmpty)
            {
                list.Add(item);
                Smethod6(item.YWhole, ref rectangleFs);
            }
            while (rectangleFs.Count > 0)
            {
                RectangleF rectangleF_1 = (from rectangleF3 in rectangleFs
                                           orderby rectangleF3.Top, rectangleF3.Right descending
                                           select rectangleF3).FirstOrDefault();
                RectangleF rectangleF = (from rectangleF3 in rectangleFs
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
                    _ = rectangleFs.Remove(rectangleF_1);
                }
                Smethod6(item3.YWhole, ref rectangleFs);
                if (item2.X > RemnantHelper.double_0 && item2.Y > RemnantHelper.double_0)
                {
                    list.Add(item2);
                }
                if (item3.X > RemnantHelper.double_0 && item3.Y > RemnantHelper.double_0)
                {
                    list.Add(item3);
                }
                if (rectangleFs.Count == 0 && !rectangleF_1.IsZero)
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
            List<UnitPoint> unitPoints = [.. list.Distinct()];
            double double_1 = (double_0 - mMScan) / 2.0;
            Smethod8(ref unitPoints, double_1);
            Smethod10(ref unitPoints, rectangleF_0);
            if (unitPoints.Count < 2)
            {
                return null;
            }
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(unitPoints);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                unitPoints.Reverse();
            }
            return unitPoints;
        }

        private static UnitPoint Smethod1(ref List<RectangleF> rectangleFs, RectangleF rectangleF_0)
        {
            bool flag = false;
            double double_ = 0.0;
            List<LineParameter> list = [];
            while (rectangleFs.Count > 0)
            {
                RectangleF rectangleF_1 = rectangleFs.OrderByDescending(rectangleF => rectangleF.Right).FirstOrDefault();
                double right = rectangleF_1.Right;
                if (right >= rectangleF_0.Right)
                {
                    flag = true;
                    _ = rectangleFs.Remove(rectangleF_1);
                    _ = rectangleFs.RemoveAll(rectangleF => rectangleF.Left < rectangleF_1.Right && rectangleF.Bottom < rectangleF_1.Bottom);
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

        private static void Smethod6(double yWhole, ref List<RectangleF> rectangleFs)
        {
            _ = rectangleFs.RemoveAll(rectangleF => rectangleF.Bottom.LessOrEqualsInPrecision4(yWhole));
            for (int num = 0; num < rectangleFs.Count; num++)
            {
                RectangleF rectangleF_ = rectangleFs[num];
                if (rectangleF_.Top.LessThanInP4(yWhole))
                {
                    Smethod7(ref rectangleF_, yWhole);
                    rectangleFs[num] = rectangleF_;
                }
            }
        }

        private static void Smethod7(ref RectangleF rectangleF, double y)
        {
            double height = rectangleF.Bottom - y;
            rectangleF.Y = y;
            rectangleF.Height = height;
        }

        private static void Smethod8(ref List<UnitPoint> unitPoints, double double_1)
        {
            if (unitPoints.Count < 4)
            {
                return;
            }
            bool flag;
            do
            {
                flag = false;
                int num = unitPoints.Count - 2;
                int num2 = num;
                while (num2 > 1)
                {
                    UnitPoint unitPoint = unitPoints[num2];
                    UnitPoint unitPoint_ = unitPoints[num2 - 1];
                    if (!unitPoint.IsConnected(unitPoint_, double_1))
                    {
                        num2--;
                        continue;
                    }
                    UnitPoint firstUnitPoint = unitPoints[num2 + 1];
                    UnitPoint secondUnitPoint = unitPoints[num2 - 2];
                    UnitPoint item = Smethod9(firstUnitPoint, secondUnitPoint);
                    unitPoints.Insert(num2 + 1, item);
                    unitPoints.RemoveAt(num2);
                    unitPoints.RemoveAt(num2 - 1);
                    flag = true;
                    break;
                }
            }
            while (flag);
        }

        private static UnitPoint Smethod9(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return new UnitPoint(firstUnitPoint.X, secondUnitPoint.Y);
        }

        private static void Smethod10(ref List<UnitPoint> unitPoints, RectangleF rectangleF)
        {
            unitPoints = Smethod11(rectangleF, unitPoints);
            if (unitPoints.Count != 0)
            {
                UnitPoint unitPoint_ = unitPoints.First();
                UnitPoint unitPoint = unitPoints.Last();
                Smethod12(rectangleF, unitPoint_, bool_0: true, ref unitPoints);
                Smethod12(rectangleF, unitPoint, bool_0: false, ref unitPoints);
            }
        }

        private static List<UnitPoint> Smethod11(RectangleF rectangleF, List<UnitPoint> list_0)
        {
            List<UnitPoint> list = [];
            List<UnitPoint> list2 = [];
            bool flag = false;
            double num = double_0 - Configuration.GetConfiguration().DistanceBetweenShapes;
            rectangleF = new RectangleF(rectangleF.Left + num, rectangleF.Top + num, rectangleF.Width - (num * 2.0), rectangleF.Height - (num * 2.0));
            for (int i = 0; i < list_0.Count; i++)
            {
                UnitPoint unitPoint = list_0[i];
                UnitPoint secondUnitPoint = StickPointInsideRectBorder(rectangleF, unitPoint);
                if (!secondUnitPoint.IsEqual(unitPoint))
                {
                    if (secondUnitPoint.X.EqualsInPrecision4(rectangleF.Right))
                    {
                        list.Clear();
                    }
                    if (secondUnitPoint.Y.EqualsInPrecision4(rectangleF.Bottom))
                    {
                        list.Add(secondUnitPoint);
                        break;
                    }
                    if ((unitPoint.Y - secondUnitPoint.Y).GreaterThanInP4(double_0))
                    {
                        list.Add(secondUnitPoint);
                        break;
                    }
                    list.Add(secondUnitPoint);
                    flag = true;
                    list2.Add(unitPoint);
                }
                else
                {
                    if (flag)
                    {
                        flag = false;
                        UnitPoint unitPoint_1 = list2.Last();
                        list.Add(StickPointInsideRectBorder(rectangleF, unitPoint_1));
                        list2.Clear();
                    }
                    if (!list.Any(unitPoint_2 => unitPoint_2.EqualsInPrecision4(secondUnitPoint)))
                    {
                        list.Add(secondUnitPoint);
                    }
                }
            }
            if (list.Count == 1 && (rectangleF.Right.EqualsInPrecision4(list[0].X) || rectangleF.Left.EqualsInPrecision4(list[0].X)) && (rectangleF.Top.EqualsInPrecision4(list[0].Y) || rectangleF.Bottom.EqualsInPrecision4(list[0].Y)))
            {
                list.Clear();
            }
            return list;
        }

        private static void Smethod12(RectangleF rectangleF, UnitPoint unitPoint_0, bool bool_0, ref List<UnitPoint> unitPoints)
        {
            double num = unitPoint_0.XWhole - rectangleF.Left;
            double num2 = rectangleF.Right - unitPoint_0.XWhole;
            double num3 = unitPoint_0.YWhole - rectangleF.Top;
            double num4 = rectangleF.Bottom - unitPoint_0.YWhole;
            if (bool_0)
            {
                if (!(num3 < 0.0) && num2 >= 0.0)
                {
                    if (num2 <= double_0)
                    {
                        UnitPoint item = unitPoint_0;
                        item.XWhole += num2;
                        unitPoints.Insert(0, item);
                    }
                    else
                    {
                        UnitPoint item2 = unitPoint_0;
                        item2.YWhole -= num3;
                        unitPoints.Insert(0, item2);
                    }
                }
                else if (num3 <= 0.0)
                {
                    UnitPoint value = unitPoint_0;
                    value.YWhole -= num3;
                    unitPoints[0] = value;
                }
                else
                {
                    UnitPoint value2 = unitPoint_0;
                    value2.XWhole += num2;
                    unitPoints[0] = value2;
                }
            }
            else if (!(num4 < 0.0) && num >= 0.0)
            {
                if (num4 <= double_0)
                {
                    UnitPoint item3 = unitPoint_0;
                    item3.YWhole += num4;
                    unitPoints.Add(item3);
                }
                else
                {
                    UnitPoint item4 = unitPoint_0;
                    item4.XWhole -= num;
                    unitPoints.Add(item4);
                }
            }
            else if (num4 <= 0.0)
            {
                UnitPoint value3 = unitPoint_0;
                value3.YWhole += num4;
                unitPoints[^1] = value3;
            }
            else
            {
                UnitPoint value4 = unitPoint_0;
                value4.XWhole -= num;
                unitPoints[^1] = value4;
            }
        }

        public static UnitPoint StickPointInsideRectBorder(RectangleF rectangleF0, UnitPoint unitPoint)
        {
            double num = unitPoint.XWhole - rectangleF0.Left;
            double num2 = rectangleF0.Right - unitPoint.XWhole;
            double num3 = unitPoint.YWhole - rectangleF0.Top;
            double num4 = rectangleF0.Bottom - unitPoint.YWhole;
            UnitPoint result = unitPoint;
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

        private static List<UnitPoint> Smethod13(List<UnitPoint> unitPoints)
        {
            double double_ = 0.001;
            for (int i = 0; i < unitPoints.ToList().Count; i++)
            {
                UnitPoint item = unitPoints[i];
                if (item.X.EqualsInPrecision(0.0, double_))
                {
                    int index = (i + 1) % unitPoints.Count;
                    UnitPoint unitPoint = unitPoints[index];
                    if (unitPoint.X.EqualsInPrecision(0.0, double_) && unitPoint.Y.LessOrEqualsInPrecision(item.Y, double_))
                    {
                        _ = unitPoints.Remove(item);
                        _ = Smethod13(unitPoints);
                    }
                }
            }
            return unitPoints;
        }

        private static PolyLineTool Smethod14(List<UnitPoint> list_0, Size size, UnitPoint unitPoint)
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
                LineTool.GetLine(new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.0, size.Height))),
                LineTool.GetLine(new LineParameter(new UnitPoint(0.0, size.Height), new UnitPoint(size.Width, size.Height))),
                LineTool.GetLine(new LineParameter(new UnitPoint(size.Width, size.Height), new UnitPoint(size.Width, 0.0))),
                LineTool.GetLine(new LineParameter(new UnitPoint(size.Width, 0.0), new UnitPoint(0.0, 0.0))),
            ];
            List<LineTool> lines = list;
            List<UnitPoint> list3 = [];
            LineTool? lineTool = lines.FirstOrDefault(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_2, CommonConstants.IntersectionTestTolerance));
            LineTool? lineTool2 = lines.FirstOrDefault(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_1, CommonConstants.IntersectionTestTolerance));
            if (lineTool == lineTool2)
            {
                return PolyLineTool.GetPolyLine(new PolyLineParameter([.. list_0]));
            }
            List<UnitPoint> list4 = [.. list_0, unitPoint];
            int num = lines.IndexOf(lineTool ?? throw new UnreachableException("lineTool has no value."));
            int num2 = lineTool2 == null ? -1 : lines.IndexOf(lineTool2);
            list3.Add(lineTool.LineParam.EndPoint);
            int num3 = (num + 1) % lines.Count;
            while (num3 != num && num3 != num2)
            {
                list3.Add(lines[num3].LineParam.EndPoint);
                num3++;
                num3 %= lines.Count;
            }
            list_0.AddRange(list3);
            return PolyLineTool.GetPolyLine(new PolyLineParameter([.. list_0]));
        }

        internal static List<RemnantCandidate>? Smethod19(RectangleF rectangleF, List<CAMShapeTool> camShapes, List<RemnantTool> remnants, List<UsedPortionTool> usedPortions)
        {
            if (camShapes != null && camShapes.Count != 0)
            {
                double num3 = Math.Max(0.1, Configuration.GetConfiguration().CuttingOffset);
                using SKPath remaining = CreateStockBoundary(GetDrawingBounds(rectangleF), usedPortions, keepCoveredSheet: true);
                foreach (RemnantTool remnant in remnants)
                {
                    if (remnant != null && remnant.IsValidRemnant)
                    {
                        using SKPath kerf = CreateRemnantKerf(remnant.RemnantParam.Points, num3 / 2.0, CommonConstants.MMScan);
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
                List<UnitPoint> unitPoints = Smethod24(camShapes);
                List<CloseShapeTool> secondCloseShapes = [];
                List<CloseShapeTool> firstCloseShapes = [];
                foreach (CloseShapeTool item3 in list)
                {
                    if (Smethod23(item3, unitPoints))
                    {
                        firstCloseShapes.Add(item3);
                    }
                    else
                    {
                        secondCloseShapes.Add(item3);
                    }
                }
                Smethod20(firstCloseShapes, secondCloseShapes);
                List<RemnantCandidate> remnantCandidates = [];
                {
                    foreach (CloseShapeTool item4 in firstCloseShapes)
                    {
                        List<CloseShapeTool> closeShapes = [];
                        foreach (CloseShapeTool item5 in secondCloseShapes)
                        {
                            if (item4.BoundingBox.IntersectsWith(item5.BoundingBox))
                            {
                                closeShapes.Add(item5);
                            }
                        }
                        if (!closeShapes.IsNullOrEmpty())
                        {
                            for (int j = 0; j < closeShapes.Count; j++)
                            {
                                CloseShapeTool closeShapeTool = closeShapes[j];
                                if (closeShapeTool != null)
                                {
                                    CloseShapeTool? closeShapeTool2 = Smethod22(closeShapes[j], num3);
                                    if (closeShapeTool2 != null)
                                    {
                                        closeShapeTool2.FamilyId = closeShapes[j].FamilyId;
                                        closeShapes[j] = closeShapeTool2;
                                    }
                                }
                            }
                        }
                        RemnantCandidate @class = new()
                        {
                            CloseShapeTool_0 = item4,
                            List_0 = closeShapes
                        };
                        RemnantCandidate item = @class;
                        remnantCandidates.Add(item);
                    }
                    return remnantCandidates;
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

        private static void Smethod20(List<CloseShapeTool> firstCloseShapes, List<CloseShapeTool> secondCloseShapes)
        {
            if (firstCloseShapes.IsNullOrEmpty())
            {
                return;
            }
            for (int i = 0; i < firstCloseShapes.Count; i++)
            {
                CloseShapeTool closeShapeTool = firstCloseShapes[i];
                if (closeShapeTool == null)
                {
                    continue;
                }
                List<CloseShapeTool> list = [.. firstCloseShapes.Take(i)];
                list.AddRange([.. firstCloseShapes.Skip(i + 1)]);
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
                            _ = firstCloseShapes.Remove(closeShapeTool3);
                            i--;
                            break;
                        }
                    }
                }
            }
            if (firstCloseShapes.IsNullOrEmpty() || secondCloseShapes.IsNullOrEmpty())
            {
                return;
            }
            for (int k = 0; k < firstCloseShapes.Count; k++)
            {
                CloseShapeTool closeShapeTool4 = firstCloseShapes[k];
                if (closeShapeTool4 == null)
                {
                    continue;
                }
                using SKPath region = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShapeTool4));
                for (int l = 0; l < secondCloseShapes.Count; l++)
                {
                    CloseShapeTool closeShapeTool5 = secondCloseShapes[l];
                    if (closeShapeTool5 != null)
                    {
                        using SKPath other = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShapeTool5));
                        if (ShapeClippingHelper.IsInside(region, other))
                        {
                            k--;
                            _ = firstCloseShapes.Remove(closeShapeTool4);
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
            trace[0] = HitUtil.LineEndpointFloating(start, LineHelper.LineAngleR(trace[1], start, 0.0), extension, roundToWhole: false);
            trace[^1] = HitUtil.LineEndpointFloating(end, LineHelper.LineAngleR(trace[^2], end, 0.0), extension, roundToWhole: false);
            trace.Reverse();
            using SKPath path = new();
            path.AddPoly([.. trace.Select(point => new SKPoint((float)point.XWhole, (float)-point.YWhole))], close: false);
            return ShapeClippingHelper.Widen(path, width);
        }

        private static CloseShapeTool? Smethod22(CloseShapeTool? closeShape, double double_1)
        {
            if (closeShape == null)
            {
                return null;
            }
            using SKPath region = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShape));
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

        private static bool Smethod23(CloseShapeTool closeShape, List<UnitPoint> unitPoints)
        {
            const double tolerance = 0.01;
            using SKPath region = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShape));
            using SKPath edge = ShapeClippingHelper.Widen(region, tolerance * 2, SKStrokeJoin.Round);
            foreach (UnitPoint item in unitPoints)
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

        private static List<UnitPoint> Smethod24(List<CAMShapeTool> camShapes)
        {
            List<UnitPoint> list = [];
            foreach (CAMShapeTool item in camShapes)
            {
                UnitPoint firstShapePoint = item.CAMShapeParam.RequireClosedShapeOuterLayer().FirstShapePoint;
                if (!(firstShapePoint == UnitPoint.Empty))
                {
                    list.Add(firstShapePoint);
                }
            }
            return list;
        }

        internal static RemnantTool? Smethod34(CamCanvas camCanvas, UnitPoint unitPoint)
        {
            if (camCanvas != null && camCanvas.RemnantShapes != null && !(unitPoint == UnitPoint.Empty))
            {
                foreach (RemnantTool remnantShape in camCanvas.RemnantShapes)
                {
                    if (Smethod35(remnantShape.GetPolylinePoints(isAllPoints: true), unitPoint, camCanvas))
                    {
                        return remnantShape;
                    }
                }
                return null;
            }
            return null;
        }

        private static bool Smethod35(UnitPoint[]? unitPoints, UnitPoint unitPoint, CamCanvas camCanvas)
        {
            if (unitPoints == null)
            {
                return false;
            }
            int num = unitPoints.Length - 1;
            double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            int num3 = 0;
            while (true)
            {
                if (num3 < num)
                {
                    if (LineHelper.IsFloatingPointInLine(unitPoints[num3], unitPoints[num3 + 1], unitPoint, hitWidth))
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

        internal static CAMShapeTool? Smethod36(RectangleF rectangleF, Avalonia.Media.Color fill)
        {
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(rectangleF.Left, rectangleF.Top), rectangleF.Width, rectangleF.Height));
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
            CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapeTool);
            if (cAMShapeTool == null)
            {
                return null;
            }
            cAMShapeTool.DrawingFillColor = fill.ToString("X", null);
            return cAMShapeTool;
        }

        internal static List<CloseShapeTool>? Smethod37(RectangleF rectangleF, List<UsedPortionTool> usedPortions)
        {
            using SKPath remaining = CreateStockBoundary(GetDrawingBounds(rectangleF), usedPortions, keepCoveredSheet: true);
            List<CloseShapeTool> contours = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(remaining));
            return contours.Count == 0 ? null : contours;
        }

        internal static bool Smethod38(RemnantTool remnant)
        {
            List<UnitPoint> polylinePoints = remnant.RemnantParam.Remnant.PolyLineParam.PolylinePoints;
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
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(0.0), mMScan2, roundToWhole: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(180.0), mMScan2, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, p2));
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            drawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            List<UnitPoint>? unitPoints = Smethod44(line, drawingObjects, bool_0: true);
            if (unitPoints.IsNullOrEmpty())
            {
                return null;
            }
            unitPoints = [.. unitPoints.OrderBy(unitPoint2 => unitPoint2.X)];
            line.LineParam.StartPoint = unitPoints.First();
            line.LineParam.EndPoint = unitPoints.Last();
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
            double fontSize = num2 * num7;
            if (fontSize >= closeShapeTool.BoundingBox.Height)
            {
                fontSize = closeShapeTool.BoundingBox.Height / 2.0;
            }
            double num9 = unitPoint_.Y - (fontSize / 2.0);
            double num10 = num9 - closeShapeTool.BoundingBox.Top;
            if (num10 < 0.0)
            {
                num9 = closeShapeTool.BoundingBox.Top;
                fontSize -= Math.Abs(num10);
            }
            double num11 = num9 + fontSize;
            double num12 = closeShapeTool.BoundingBox.Bottom - num11;
            if (num12 < 0.0)
            {
                fontSize -= Math.Abs(num12);
            }
            double num13 = 80.0 * mMScan * scale;
            double num14 = 35.0 * mMScan * scale;
            if (fontSize < num14)
            {
                fontSize = num14;
            }
            if (fontSize > num13)
            {
                fontSize = num13;
            }
            text.TextParam.TextWidth = 0.0;
            text.TextParam.FontSize = fontSize;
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

        public static List<RemnantTool>? ResolveRemnants(RemnantTool? remnantTool0, IReadOnlyList<RemnantTool>? list0, List<UsedPortionTool>? usedPortions, RectangleF rectangleF0, double double1)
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
            if (usedPortions != null && usedPortions.Count > 0)
            {
                foreach (RemnantTool item in list.ToList())
                {
                    List<RemnantTool>? list2 = Smethod40(item, usedPortions);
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
            using SKPath remaining = CreateStockBoundary(GetDrawingBounds(rectangleF0), usedPortions, keepCoveredSheet: true);
            List<List<IDrawObject>> drawObjects = [.. (usedPortions ?? [])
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
            for (int index = 0; index < list.Count; index++)
            {
                RemnantTool remnant = list[index];
                if (remnant != null)
                {
                    List<RemnantTool> list_2 = [.. list.Where(remnantTool2 => remnantTool2 != remnant)];
                    RemnantTool? remnantTool = Smethod50(remnant, drawingObjects, list_2, drawObjects, piercingHoleRadius);
                    if (remnantTool != null)
                    {
                        remnantTool.IsValidRemnant = true;
                        list[index] = remnantTool;
                    }
                }
            }
            if (!list.IsNullOrEmpty())
            {
                Smethod56(list, drawingObjects);
            }
            return list;
        }

        private static List<RemnantTool>? Smethod40(RemnantTool? remnant, List<UsedPortionTool> usedPortions)
        {
            if (remnant == null)
            {
                return null;
            }
            if (usedPortions.IsNullOrEmpty())
            {
                List<RemnantTool> list = [remnant];
                return list;
            }
            PolyLineTool polyLine = remnant.GetPolyLine();
            if (polyLine == null)
            {
                List<RemnantTool> list2 = [remnant];
                return list2;
            }
            List<LineTool> list3 = PolylineHelper.DividePolyLineToLines(polyLine);
            if (list3.IsNullOrEmpty())
            {
                List<RemnantTool> list4 = [remnant];
                return list4;
            }
            List<RemnantTool> list5 = [];
            List<List<LineTool>> list6 = [list3];
            List<List<LineTool>>? list_1 = list6;
            list_1 = Smethod41(list_1, usedPortions);
            if (list_1.IsNullOrEmpty())
            {
                return list5;
            }
            foreach (List<LineTool> item in list_1)
            {
                _ = item.RemoveAll(line => line.LineParam.Length.EqualsInPrecision4(0.0));
                RemnantTool? remnantTool = Smethod49(item);
                if (remnantTool != null)
                {
                    list5.Add(remnantTool);
                }
            }
            return list5;
        }

        private static List<List<LineTool>>? Smethod41(List<List<LineTool>> list_0, List<UsedPortionTool> usedPortions)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = [];
            for (int i = 0; i < usedPortions.Count; i++)
            {
                UsedPortionTool usedPortionTool = usedPortions[i];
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

        private static Tuple<bool, List<List<LineTool>>>? Smethod42(CloseShapeTool closeShape, List<IDrawObject> drawObjects, List<LineTool> list_1)
        {
            if (list_1.IsNullOrEmpty())
            {
                return null;
            }
            bool item = false;
            List<List<LineTool>> list = [];
            foreach (LineTool line in list_1.ToList())
            {
                bool flag = closeShape.IsPointInside(line.LineParam.StartPoint);
                bool flag2 = closeShape.IsPointInside(line.LineParam.EndPoint);
                bool flag3 = closeShape.IsPointInside(LineHelper.LineMidpoint(line.LineParam.StartPoint, line.LineParam.EndPoint));
                List<UnitPoint>? unitPoints = Smethod44(line, drawObjects);
                if (unitPoints == null)
                {
                    continue;
                }
                if (unitPoints.Count == 0)
                {
                    if ((flag || flag2) && flag && flag2 && Smethod43(line, list_1, list))
                    {
                        item = true;
                        break;
                    }
                    continue;
                }
                unitPoints = [.. unitPoints.Distinct()];
                if (unitPoints.Count == 1)
                {
                    UnitPoint unitPoint_ = unitPoints.First();
                    if (unitPoint_.EqualsInPrecision4(line.LineParam.StartPoint))
                    {
                        if (!flag2 && !flag3)
                        {
                            continue;
                        }
                        if (flag2 && flag3 && Smethod43(line, list_1, list))
                        {
                            item = true;
                            break;
                        }
                    }
                    else if (unitPoint_.EqualsInPrecision4(line.LineParam.EndPoint))
                    {
                        if (!flag && !flag3)
                        {
                            continue;
                        }
                        if (flag && flag3 && Smethod43(line, list_1, list))
                        {
                            item = true;
                            break;
                        }
                    }
                }
                else if (unitPoints.Count == 2)
                {
                    bool flag4 = unitPoints.Any(unitPoint_2 => unitPoint_2.EqualsInPrecision4(line.LineParam.StartPoint));
                    bool flag5 = unitPoints.Any(unitPoint_2 => unitPoint_2.EqualsInPrecision4(line.LineParam.EndPoint));
                    if (flag4 && flag5)
                    {
                        if (!flag3)
                        {
                            continue;
                        }
                        if (Smethod43(line, list_1, list))
                        {
                            item = true;
                            break;
                        }
                    }
                }
                List<List<LineTool>> list3 = Smethod47(line, list_1, unitPoints);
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

        private static bool Smethod43(LineTool line, List<LineTool> list_0, List<List<LineTool>> list_1)
        {
            List<List<LineTool>>? list = Smethod46(line, list_0);
            if (list.IsNullOrEmpty())
            {
                return false;
            }
            _ = list.RemoveAll(list2 => list2.Count == 0);
            list_1.AddRange(list);
            list_0.Clear();
            return true;
        }

        internal static List<UnitPoint>? Smethod44(LineTool line, List<IDrawObject> drawObjects, bool bool_0 = false)
        {
            if (line != null && drawObjects != null)
            {
                List<UnitPoint> list = [];
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject drawObject = drawObjects[i];
                    if (drawObject != null && drawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        UnitPoint item = LineHelper.FindApparentIntersectPoint(line, drawObject as LineTool, bool_0, bool1: false);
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

        private static List<UnitPoint> Smethod45(UnitPoint startPoint, List<UnitPoint> unitPoints)
        {
            Dictionary<UnitPoint, double> dictionary = [];
            for (int i = 0; i < unitPoints.Count; i++)
            {
                UnitPoint unitPoint = unitPoints[i];
                if (!dictionary.ContainsKey(unitPoint))
                {
                    dictionary.Add(unitPoint, PointHelper.Distance(startPoint, unitPoint));
                }
            }
            dictionary = dictionary.OrderBy(keyValuePair_0 => keyValuePair_0.Value).ToDictionary(keyValuePair_0 => keyValuePair_0.Key, keyValuePair_0 => keyValuePair_0.Value);
            unitPoints = [.. dictionary.Select(keyValuePair_0 => keyValuePair_0.Key)];
            return unitPoints;
        }

        private static List<List<LineTool>>? Smethod46(LineTool line, List<LineTool> list_0)
        {
            if (line != null && list_0 != null)
            {
                List<List<LineTool>> list = [];
                int num = list_0.IndexOf(line);
                List<LineTool> list2 = [.. list_0.Take(num).ToList()];
                list.Add(list2);
                list2 = [.. list_0.Skip(num + 1).ToList()];
                list.Add(list2);
                return list;
            }
            return null;
        }

        private static List<List<LineTool>> Smethod47(LineTool line, List<LineTool> list_0, List<UnitPoint> unitPoints)
        {
            List<List<LineTool>> list = [];
            unitPoints = Smethod45(line.LineParam.StartPoint, unitPoints);
            if (unitPoints.IsNullOrEmpty())
            {
                return list;
            }
            unitPoints.Insert(0, line.LineParam.StartPoint);
            unitPoints.Add(line.LineParam.EndPoint);
            unitPoints = [.. unitPoints.Distinct()];
            List<LineTool>? list2 = Smethod48(unitPoints);
            if (!list2.IsNullOrEmpty())
            {
                int num = list_0.IndexOf(line);
                List<LineTool> list3 = [.. list_0.Take(num).ToList(), list2.First()];
                list.Add(list3);
                List<LineTool> list4 = [.. list2.Skip(1).ToList(), .. list_0.Skip(num + 1).ToList()];
                list.Add(list4);
            }
            return list;
        }

        private static List<LineTool>? Smethod48(List<UnitPoint> unitPoints)
        {
            if (unitPoints.IsNullOrEmpty())
            {
                return null;
            }
            List<LineTool> list = [];
            for (int i = 0; i < unitPoints.Count; i++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(i, unitPoints.Count);
                if (nextIndex != 0)
                {
                    UnitPoint p = unitPoints[i];
                    UnitPoint p2 = unitPoints[nextIndex];
                    LineTool line = LineTool.GetLine(new LineParameter(p, p2));
                    if (line != null)
                    {
                        list.Add(line);
                    }
                }
            }
            return list;
        }

        private static RemnantTool? Smethod49(List<LineTool> lines)
        {
            if (lines.IsNullOrEmpty())
            {
                return null;
            }
            List<UnitPoint> unitPoints = [];
            lines.ForEach(line =>
            {
                unitPoints.AddRange(line.GetPolylinePoints(isAllPoints: true));
            });
            RemnantTool remnantShape = RemnantTool.GetRemnantShape(new RemnantParameter([.. unitPoints]));
            return !Smethod38(remnantShape) ? null : remnantShape;
        }

        private static RemnantTool? Smethod50(RemnantTool? remnant, List<IDrawObject> firstDrawObjects, List<RemnantTool> remnants, List<List<IDrawObject>> secondDrawObjects, double piercingHoleRadius)
        {
            if (remnant == null)
            {
                return null;
            }
            List<LineTool>? list = Smethod59(remnant);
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
                    bool flag = Smethod52(lineTool, firstDrawObjects, secondDrawObjects, bool_0: true);
                    bool flag2 = Smethod52(lineTool2, firstDrawObjects, secondDrawObjects, bool_0: false);
                    if (flag && flag2)
                    {
                        return remnant;
                    }
                    if (flag && !flag2)
                    {
                        if (Smethod51(lineTool2, remnants, bool_0: false))
                        {
                            return remnant;
                        }
                        LineTool? lineTool3 = Smethod55(lineTool2, firstDrawObjects, piercingHoleRadius, bool_0: false);
                        if (lineTool3 == null)
                        {
                            lineTool3 = Smethod54(lineTool2, remnants, piercingHoleRadius, bool_0: false);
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
                        if (Smethod51(lineTool, remnants, bool_0: true))
                        {
                            return remnant;
                        }
                        LineTool? lineTool4 = Smethod55(lineTool, firstDrawObjects, piercingHoleRadius, bool_0: true);
                        if (lineTool4 == null)
                        {
                            lineTool4 = Smethod54(lineTool, remnants, piercingHoleRadius, bool_0: true);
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
                        bool flag3 = Smethod51(lineTool, remnants, bool_0: true);
                        bool flag4 = Smethod51(lineTool2, remnants, bool_0: false);
                        if (flag3 && flag4)
                        {
                            return remnant;
                        }
                        if (flag3 && !flag4)
                        {
                            LineTool? lineTool5 = Smethod55(lineTool2, firstDrawObjects, piercingHoleRadius, bool_0: false);
                            if (lineTool5 == null)
                            {
                                lineTool5 = Smethod54(lineTool2, remnants, piercingHoleRadius, bool_0: false);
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
                            LineTool? lineTool6 = Smethod55(lineTool, firstDrawObjects, piercingHoleRadius, bool_0: true);
                            if (lineTool6 == null)
                            {
                                lineTool6 = Smethod54(lineTool, remnants, piercingHoleRadius, bool_0: true);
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
                            LineTool? lineTool7 = Smethod55(lineTool, firstDrawObjects, piercingHoleRadius, bool_0: true);
                            if (lineTool7 == null)
                            {
                                lineTool7 = Smethod54(lineTool, remnants, piercingHoleRadius, bool_0: true);
                                if (lineTool7 == null)
                                {
                                    return null;
                                }
                            }
                            LineTool? lineTool8 = Smethod55(lineTool2, firstDrawObjects, piercingHoleRadius, bool_0: false);
                            if (lineTool8 == null)
                            {
                                lineTool8 = Smethod54(lineTool2, remnants, piercingHoleRadius, bool_0: false);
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

        private static bool Smethod51(LineTool line, List<RemnantTool>? remnants, bool bool_0)
        {
            if (remnants == null)
            {
                return false;
            }
            foreach (RemnantTool item in remnants)
            {
                if (item != null)
                {
                    List<LineTool>? list = Smethod59(item);
                    if (!list.IsNullOrEmpty() && Smethod53(line, [.. list.Cast<IDrawObject>()], bool_0))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool Smethod52(LineTool line, List<IDrawObject> firstDrawObjects, List<List<IDrawObject>> secondDrawObjects, bool bool_0)
        {
            bool result;
            if (result = Smethod53(line, firstDrawObjects, bool_0))
            {
                return result;
            }
            if (secondDrawObjects.IsNullOrEmpty())
            {
                return result;
            }
            int num = 0;
            while (true)
            {
                if (num < secondDrawObjects.Count)
                {
                    List<IDrawObject> list = secondDrawObjects[num];
                    if (!list.IsNullOrEmpty() && (result = Smethod53(line, list, bool_0)))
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

        private static bool Smethod53(LineTool line, List<IDrawObject> drawObjects, bool bool_0)
        {
            if (line != null && drawObjects != null)
            {
                UnitPoint empty = (!bool_0) ? line.LineParam.EndPoint : line.LineParam.StartPoint;
                foreach (IDrawObject item in drawObjects)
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

        private static LineTool? Smethod54(LineTool line, List<RemnantTool>? remnants, double piercingHoleRadius, bool bool_0)
        {
            if (remnants == null)
            {
                return null;
            }
            foreach (RemnantTool item in remnants)
            {
                if (item == null)
                {
                    continue;
                }
                List<LineTool>? list = Smethod59(item);
                if (!list.IsNullOrEmpty())
                {
                    LineTool? lineTool = Smethod55(line, [.. list.Cast<IDrawObject>()], piercingHoleRadius, bool_0);
                    if (lineTool != null)
                    {
                        return lineTool;
                    }
                }
            }
            return null;
        }

        private static LineTool? Smethod55(LineTool lineTool, List<IDrawObject> drawObjects, double piercingHoleRadius, bool bool_0)
        {
            LineTool firstLine = (LineTool)lineTool.Clone();
            if (bool_0)
            {
                firstLine.ShapeParam.ChangeParameterOrder();
            }
            List<UnitPoint> list = [];
            foreach (IDrawObject drawObject in drawObjects)
            {
                if (drawObject == null || drawObject.ObjectType != CommonEnums.EShape.Line)
                {
                    continue;
                }
                LineTool? secondLine = drawObject as LineTool;
                UnitPoint item = LineHelper.FindApparentIntersectPoint(firstLine, secondLine, bool0: false, bool1: false);
                if (item.IsEmpty)
                {
                    item = LineHelper.FindApparentIntersectPoint(firstLine, secondLine, bool0: true, bool1: false);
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
            list.ForEach(unitPoint =>
            {
                dictionary_0.Add(unitPoint, PointHelper.Distance(firstLine.LineParam.EndPoint, unitPoint));
            });
            UnitPoint key = dictionary_0.OrderBy(keyValuePair_0 => keyValuePair_0.Value).FirstOrDefault().Key;
            if (key == UnitPoint.Empty)
            {
                return null;
            }
            if (!PointHelper.Distance(firstLine.LineParam.EndPoint, key, bool0: true).LessOrEqualsInPrecision4(piercingHoleRadius))
            {
                return null;
            }
            firstLine.LineParam.EndPoint = key;
            if (bool_0)
            {
                firstLine.ShapeParam.ChangeParameterOrder();
            }
            return firstLine;
        }

        private static void Smethod56(List<RemnantTool> list_0, List<IDrawObject> drawObjects)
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
                bool flag2 = Smethod57(item, list2, drawObjects);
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
                Smethod56(list_0, drawObjects);
            }
        }

        private static bool Smethod57(RemnantTool? remnant, List<RemnantTool> list_0, List<IDrawObject> drawObjects)
        {
            if (remnant == null)
            {
                return false;
            }
            List<LineTool>? list = Smethod59(remnant);
            if (list.IsNullOrEmpty())
            {
                return false;
            }
            LineTool lineTool = list.First();
            LineTool line = list.Last();
            bool flag = Smethod53(lineTool, drawObjects, bool_0: true);
            bool flag2 = Smethod53(line, drawObjects, bool_0: false);
            if (flag && flag2)
            {
                return true;
            }
            if (flag && !flag2)
            {
                List<RemnantTool>? list2 = Smethod58(line.LineParam.EndPoint, list_0);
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
            list4 = Smethod58(line.LineParam.EndPoint, list_0);
            return !list4.IsNullOrEmpty() && list4.Any(remnantTool => remnantTool.IsValidRemnant);
        }

        private static List<RemnantTool>? Smethod58(UnitPoint unitPoint, List<RemnantTool>? remnants)
        {
            if (remnants == null)
            {
                return null;
            }
            List<RemnantTool> list = [];
            foreach (RemnantTool item in remnants)
            {
                if (item == null)
                {
                    continue;
                }
                List<LineTool>? lines = Smethod59(item);
                if (lines.IsNullOrEmpty())
                {
                    continue;
                }
                foreach (LineTool line in lines)
                {
                    if (LineHelper.IsFloatingPointInLine(line.LineParam, unitPoint, 0.0))
                    {
                        list.Add(item);
                        break;
                    }
                }
            }
            return list;
        }

        private static List<LineTool>? Smethod59(RemnantTool remnant)
        {
            return remnant == null
                ? null
                : remnant.RemnantParam.Remnant.Clone() is not PolyLineTool polyLineTool_
                ? null
                : PolylineHelper.DividePolyLineToLines(polyLineTool_);
        }

        internal static CAMShapeTool? CreateCamShapeFromStock(SKPath remaining)
        {
            List<CloseShapeTool>? list = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(remaining));
            return list.IsNullOrEmpty() ? null : CAMShapeTool.CreateCAMShape(Smethod62(list), null, null);
        }

        internal static CloseShapeTool? Smethod61(RectangleF rectangleF, List<CloseShapeTool> closeShapes)
        {
            IReadOnlyList<UnitPoint> boundingBoxPoints = RectangleHelper.GetBoundingBoxPoints(rectangleF);
            int num = 0;
            CloseShapeTool closeShapeTool;
            while (true)
            {
                if (num < closeShapes.Count)
                {
                    closeShapeTool = closeShapes[num];
                    IReadOnlyList<UnitPoint> boundingBoxPoints2 = RectangleHelper.GetBoundingBoxPoints(closeShapeTool.BoundingBox);
                    int num2 = 0;
                    for (int i = 0; i < boundingBoxPoints2.Count; i++)
                    {
                        UnitPoint secondUnitPoint = boundingBoxPoints2[i];
                        if (boundingBoxPoints.Any(unitPoint => unitPoint.EqualsInPrecision(secondUnitPoint, CommonConstants.MeetTolerance)))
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

        private static List<CloseShapeTool>? Smethod62(List<CloseShapeTool> closeShapes)
        {
            double double_ = 0.1;
            for (int i = 0; i < closeShapes.Count; i++)
            {
                CloseShapeTool closeShapeTool = closeShapes[i];
                if (closeShapeTool == null || closeShapeTool.BoundingBox.Height.LessOrEqualsInPrecision(double_, 1.0) || closeShapeTool.BoundingBox.Width.LessOrEqualsInPrecision(double_, 1.0))
                {
                    closeShapes.RemoveAt(i);
                    i--;
                }
            }
            return closeShapes.IsNullOrEmpty() ? null : closeShapes;
        }

    }
}
