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

        public static List<UnitPoint>? MegerPolyLineWithCloseShape(List<UnitPoint> unitPoints, CloseShapeTool closeShape)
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
            ArgumentNullException.ThrowIfNull(unitPoints);
            foreach (UnitPoint otherUnitPoint in unitPoints)
            {
                if (!closeShape.IsPointInside(otherUnitPoint))
                {
                    item = unitPoints.First();
                    break;
                }
            }
            if (item.IsZero)
            {
                return null;
            }
            int count = unitPoints.IndexOf(item);
            List<UnitPoint> collection = [.. unitPoints.Take(count)];
            unitPoints.RemoveRange(0, count);
            unitPoints.AddRange(collection);
            List<UnitPoint> otherUnitPoints = [item];
            bool flag = false;
            int num = -1;
            int num2 = -1;
            for (int num3 = 0; num3 < unitPoints.Count - 1; num3++)
            {
                int index = (num3 + 1) % unitPoints.Count;
                UnitPoint p = unitPoints[num3];
                UnitPoint unitPoint = unitPoints[index];
                LightLineParameter fixLine = new(p, unitPoint);
                List<KeyValuePair<int, UnitPoint>> intersectionPoints = GetIntersectionPoints(list, fixLine);
                if (intersectionPoints.Count > 0)
                {
                    foreach (KeyValuePair<int, UnitPoint> item3 in intersectionPoints)
                    {
                        if (flag = !flag)
                        {
                            num = item3.Key;
                            otherUnitPoints.Add(item3.Value);
                            continue;
                        }
                        num2 = item3.Key;
                        if (num2 == num)
                        {
                            otherUnitPoints.Add(item3.Value);
                            continue;
                        }
                        List<UnitPoint> thirdUnitPoints = [item3.Value];
                        while (num2 != num)
                        {
                            num2--;
                            if (num2 < 0)
                            {
                                num2 += list.Count;
                            }
                            num2 %= list.Count;
                            thirdUnitPoints.Add(list[num2].Points.Last());
                        }
                        thirdUnitPoints.Reverse();
                        otherUnitPoints.AddRange(thirdUnitPoints);
                        otherUnitPoints.Add(unitPoint);
                    }
                }
                else if (!flag)
                {
                    otherUnitPoints.Add(unitPoint);
                }
            }
            return otherUnitPoints;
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

        public static List<RemnantTool>? CreateAutoRemnantOptimized(IReadOnlyList<CAMShapeTool> camShapes, IReadOnlyList<IDrawObject> drawObjects, RectangleF rectangleF0)
        {
            ArgumentNullException.ThrowIfNull(camShapes);
            double_0 = 10.0 * CommonConstants.MMScan;
            RectangleF rectangleF = rectangleF0;
            Size size_ = new(rectangleF.Width, rectangleF.Height);
            Configuration configuration = Configuration.GetConfiguration();
            List<UnitPoint>? list = Smethod0(camShapes, configuration, rectangleF);
            if (list == null)
            {
                return null;
            }
            if (list.Last().Y != 0.0)
            {
                list.Reverse();
            }
            CAMShapeTool? cAMShapeTool = camShapes.Count > 0 ? camShapes[0] : null;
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
            List<IDrawObject> otherDrawObjects = [polyLineTool];
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(otherDrawObjects);
            if (closedShapes.Count is not 0 and <= 1)
            {
                CloseShapeTool closeShapeTool_ = closedShapes.First();
                List<UsedPortionTool> usedPortions = [.. drawObjects.OfType<UsedPortionTool>()];
                List<CAMShapeTool> otherCamShapes = [];
                List<CAMShapeTool> thirdCamShapes = [];
                foreach (UsedPortionTool item in usedPortions)
                {
                    if (ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(item.CAMShapeParam.RequireClosedShapeOuterLayer(), closeShapeTool_).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
                    {
                        if (item.BoundingBox.Right == rectangleF.Right)
                        {
                            thirdCamShapes.Add(item);
                        }
                        else
                        {
                            otherCamShapes.Add(item);
                        }
                    }
                }
                if (thirdCamShapes.Count > 0)
                {
                    foreach (CAMShapeTool camShape in thirdCamShapes)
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
                RectangleF otherRectangleF = (from rectangleF3 in rectangleFs
                                              orderby rectangleF3.Top, rectangleF3.Right descending
                                              select rectangleF3).FirstOrDefault();
                RectangleF rectangleF = (from rectangleF3 in rectangleFs
                                         where rectangleF3.Top < otherRectangleF.Bottom && rectangleF3.Right > otherRectangleF.Right
                                         orderby rectangleF3.Top, rectangleF3.Right descending
                                         where rectangleF3 != otherRectangleF
                                         select rectangleF3).FirstOrDefault();
                UnitPoint unitPoint = new(otherRectangleF.Right, otherRectangleF.Top);
                UnitPoint otherUnitPoint = new(otherRectangleF.Right, rectangleF.Top);
                if (rectangleF.IsZero)
                {
                    otherUnitPoint = new UnitPoint(otherRectangleF.Right, otherRectangleF.Bottom);
                }
                if (rectangleF.IsZero || otherRectangleF.Bottom.LessOrEqualsInPrecision4(rectangleF.Bottom))
                {
                    _ = rectangleFs.Remove(otherRectangleF);
                }
                Smethod6(otherUnitPoint.YWhole, ref rectangleFs);
                if (unitPoint.X > RemnantHelper.double_0 && unitPoint.Y > RemnantHelper.double_0)
                {
                    list.Add(unitPoint);
                }
                if (otherUnitPoint.X > RemnantHelper.double_0 && otherUnitPoint.Y > RemnantHelper.double_0)
                {
                    list.Add(otherUnitPoint);
                }
                if (rectangleFs.Count == 0 && !otherRectangleF.IsZero)
                {
                    RectangleF rectangleF2 = otherRectangleF;
                    _ = rectangleF2.Left;
                    double num = rectangleF_0.Height - rectangleF2.Bottom;
                    double num2 = rectangleF_0.Width - rectangleF2.Right;
                    UnitPoint thirdUnitPoint = new(rectangleF_0.X, rectangleF2.Bottom);
                    if (num < RemnantHelper.double_0)
                    {
                        thirdUnitPoint = new UnitPoint(rectangleF2.Right, rectangleF_0.Height);
                    }
                    else if (num2 < RemnantHelper.double_0)
                    {
                        thirdUnitPoint = new UnitPoint(rectangleF_0.Width, rectangleF2.Bottom);
                    }
                    list.Add(thirdUnitPoint);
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
                RectangleF otherRectangleF = rectangleFs.OrderByDescending(rectangleF => rectangleF.Right).FirstOrDefault();
                double right = otherRectangleF.Right;
                if (right >= rectangleF_0.Right)
                {
                    flag = true;
                    _ = rectangleFs.Remove(otherRectangleF);
                    _ = rectangleFs.RemoveAll(rectangleF => rectangleF.Left < otherRectangleF.Right && rectangleF.Bottom < otherRectangleF.Bottom);
                    double_ = otherRectangleF.Bottom;
                    continue;
                }
                if (flag)
                {
                    list.Add(new LineParameter(new UnitPoint(rectangleF_0.Right, double_), new UnitPoint(otherRectangleF.Right, double_)));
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

        private static List<UnitPoint> Smethod11(RectangleF rectangleF, List<UnitPoint> unitPoints)
        {
            List<UnitPoint> list = [];
            List<UnitPoint> otherUnitPoints = [];
            bool flag = false;
            double num = double_0 - Configuration.GetConfiguration().DistanceBetweenShapes;
            rectangleF = new RectangleF(rectangleF.Left + num, rectangleF.Top + num, rectangleF.Width - (num * 2.0), rectangleF.Height - (num * 2.0));
            for (int i = 0; i < unitPoints.Count; i++)
            {
                UnitPoint unitPoint = unitPoints[i];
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
                    otherUnitPoints.Add(unitPoint);
                }
                else
                {
                    if (flag)
                    {
                        flag = false;
                        UnitPoint otherUnitPoint = otherUnitPoints.Last();
                        list.Add(StickPointInsideRectBorder(rectangleF, otherUnitPoint));
                        otherUnitPoints.Clear();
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

        private static void Smethod12(RectangleF rectangleF, UnitPoint unitPoint, bool bool_0, ref List<UnitPoint> unitPoints)
        {
            double num = unitPoint.XWhole - rectangleF.Left;
            double num2 = rectangleF.Right - unitPoint.XWhole;
            double num3 = unitPoint.YWhole - rectangleF.Top;
            double num4 = rectangleF.Bottom - unitPoint.YWhole;
            if (bool_0)
            {
                if (!(num3 < 0.0) && num2 >= 0.0)
                {
                    if (num2 <= double_0)
                    {
                        UnitPoint item = unitPoint;
                        item.XWhole += num2;
                        unitPoints.Insert(0, item);
                    }
                    else
                    {
                        UnitPoint otherUnitPoint = unitPoint;
                        otherUnitPoint.YWhole -= num3;
                        unitPoints.Insert(0, otherUnitPoint);
                    }
                }
                else if (num3 <= 0.0)
                {
                    UnitPoint value = unitPoint;
                    value.YWhole -= num3;
                    unitPoints[0] = value;
                }
                else
                {
                    UnitPoint thirdUnitPoint = unitPoint;
                    thirdUnitPoint.XWhole += num2;
                    unitPoints[0] = thirdUnitPoint;
                }
            }
            else if (!(num4 < 0.0) && num >= 0.0)
            {
                if (num4 <= double_0)
                {
                    UnitPoint fourthUnitPoint = unitPoint;
                    fourthUnitPoint.YWhole += num4;
                    unitPoints.Add(fourthUnitPoint);
                }
                else
                {
                    UnitPoint item4 = unitPoint;
                    item4.XWhole -= num;
                    unitPoints.Add(item4);
                }
            }
            else if (num4 <= 0.0)
            {
                UnitPoint value3 = unitPoint;
                value3.YWhole += num4;
                unitPoints[^1] = value3;
            }
            else
            {
                UnitPoint value4 = unitPoint;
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

        private static PolyLineTool Smethod14(List<UnitPoint> unitPoints, Size size, UnitPoint unitPoint)
        {
            for (int i = 0; i < unitPoints.Count - 1; i++)
            {
                if (unitPoints[i].EqualsInPrecision4(unitPoints[i + 1]))
                {
                    unitPoints.RemoveAt(i);
                    i--;
                }
            }
            unitPoints = Smethod13(unitPoints);
            UnitPoint testPoint = unitPoints.First();
            UnitPoint otherTestPoint = unitPoints.Last();
            List<LineTool> list =
            [
                LineTool.GetLine(new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.0, size.Height))),
                LineTool.GetLine(new LineParameter(new UnitPoint(0.0, size.Height), new UnitPoint(size.Width, size.Height))),
                LineTool.GetLine(new LineParameter(new UnitPoint(size.Width, size.Height), new UnitPoint(size.Width, 0.0))),
                LineTool.GetLine(new LineParameter(new UnitPoint(size.Width, 0.0), new UnitPoint(0.0, 0.0))),
            ];
            List<LineTool> lines = list;
            List<UnitPoint> otherUnitPoints = [];
            LineTool? lineTool = lines.FirstOrDefault(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam, otherTestPoint, CommonConstants.IntersectionTestTolerance));
            LineTool? line = lines.FirstOrDefault(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam, testPoint, CommonConstants.IntersectionTestTolerance));
            if (lineTool == line)
            {
                return PolyLineTool.GetPolyLine(new PolyLineParameter([.. unitPoints]));
            }
            List<UnitPoint> thirdUnitPoints = [.. unitPoints, unitPoint];
            int num = lines.IndexOf(lineTool ?? throw new UnreachableException("lineTool has no value."));
            int num2 = line == null ? -1 : lines.IndexOf(line);
            otherUnitPoints.Add(lineTool.LineParam.EndPoint);
            int num3 = (num + 1) % lines.Count;
            while (num3 != num && num3 != num2)
            {
                otherUnitPoints.Add(lines[num3].LineParam.EndPoint);
                num3++;
                num3 %= lines.Count;
            }
            unitPoints.AddRange(otherUnitPoints);
            return PolyLineTool.GetPolyLine(new PolyLineParameter([.. unitPoints]));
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
                foreach (CloseShapeTool closeShape in list)
                {
                    if (Smethod23(closeShape, unitPoints))
                    {
                        firstCloseShapes.Add(closeShape);
                    }
                    else
                    {
                        secondCloseShapes.Add(closeShape);
                    }
                }
                Smethod20(firstCloseShapes, secondCloseShapes);
                List<RemnantCandidate> remnantCandidates = [];
                {
                    foreach (CloseShapeTool otherCloseShape in firstCloseShapes)
                    {
                        List<CloseShapeTool> closeShapes = [];
                        foreach (CloseShapeTool thirdCloseShape in secondCloseShapes)
                        {
                            if (otherCloseShape.BoundingBox.IntersectsWith(thirdCloseShape.BoundingBox))
                            {
                                closeShapes.Add(thirdCloseShape);
                            }
                        }
                        if (!closeShapes.IsNullOrEmpty())
                        {
                            for (int j = 0; j < closeShapes.Count; j++)
                            {
                                CloseShapeTool closeShapeTool = closeShapes[j];
                                if (closeShapeTool != null)
                                {
                                    CloseShapeTool? fourthCloseShape = Smethod22(closeShapes[j], num3);
                                    if (fourthCloseShape != null)
                                    {
                                        fourthCloseShape.FamilyId = closeShapes[j].FamilyId;
                                        closeShapes[j] = fourthCloseShape;
                                    }
                                }
                            }
                        }
                        RemnantCandidate @class = new()
                        {
                            CloseShapeTool_0 = otherCloseShape,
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
                    CloseShapeTool closeShape = list[j];
                    if (closeShape != null)
                    {
                        using SKPath other = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShape));
                        CloseShapeTool? otherCloseShape = ShapeClippingHelper.IsInside(region, other) ? closeShapeTool :
                            ShapeClippingHelper.IsInside(other, region) ? closeShape : null;
                        if (otherCloseShape != null)
                        {
                            _ = firstCloseShapes.Remove(otherCloseShape);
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
                CloseShapeTool thirdCloseShape = firstCloseShapes[k];
                if (thirdCloseShape == null)
                {
                    continue;
                }
                using SKPath region = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(thirdCloseShape));
                for (int l = 0; l < secondCloseShapes.Count; l++)
                {
                    CloseShapeTool fourthCloseShape = secondCloseShapes[l];
                    if (fourthCloseShape != null)
                    {
                        using SKPath other = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(fourthCloseShape));
                        if (ShapeClippingHelper.IsInside(region, other))
                        {
                            k--;
                            _ = firstCloseShapes.Remove(thirdCloseShape);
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

        public static List<RemnantTool>? ResolveRemnants(RemnantTool? remnantTool0, IReadOnlyList<RemnantTool>? remnants, List<UsedPortionTool>? usedPortions, RectangleF rectangleF0, double double1)
        {
            List<RemnantTool> list = [];
            if (remnantTool0 != null)
            {
                list.Add((RemnantTool)remnantTool0.Clone());
            }
            if (remnants != null)
            {
                list.AddRange([.. remnants.Select(remnantTool2 => (RemnantTool)remnantTool2.Clone())]);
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
                    List<RemnantTool>? otherRemnants = Smethod40(item, usedPortions);
                    if (otherRemnants != null && otherRemnants.Count != 0)
                    {
                        int num = list.IndexOf(item);
                        if (num != -1)
                        {
                            otherRemnants.ForEach(remnantTool2 =>
                            {
                                remnantTool2.IsValidRemnant = false;
                            });
                            _ = list.Remove(item);
                            list.InsertRange(num, otherRemnants);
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
                    List<RemnantTool> thirdRemnants = [.. list.Where(remnantTool2 => remnantTool2 != remnant)];
                    RemnantTool? remnantTool = Smethod50(remnant, drawingObjects, thirdRemnants, drawObjects, piercingHoleRadius);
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
                List<RemnantTool> remnants = [remnant];
                return remnants;
            }
            List<LineTool> lines = PolylineHelper.DividePolyLineToLines(polyLine);
            if (lines.IsNullOrEmpty())
            {
                List<RemnantTool> otherRemnants = [remnant];
                return otherRemnants;
            }
            List<RemnantTool> thirdRemnants = [];
            List<List<LineTool>> otherLines = [lines];
            List<List<LineTool>>? thirdLines = otherLines;
            thirdLines = Smethod41(thirdLines, usedPortions);
            if (thirdLines.IsNullOrEmpty())
            {
                return thirdRemnants;
            }
            foreach (List<LineTool> item in thirdLines)
            {
                _ = item.RemoveAll(line => line.LineParam.Length.EqualsInPrecision4(0.0));
                RemnantTool? remnantTool = Smethod49(item);
                if (remnantTool != null)
                {
                    thirdRemnants.Add(remnantTool);
                }
            }
            return thirdRemnants;
        }

        private static List<List<LineTool>>? Smethod41(List<List<LineTool>> thirdLines, List<UsedPortionTool> usedPortions)
        {
            if (thirdLines.IsNullOrEmpty())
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
            for (int j = 0; j < thirdLines.Count; j++)
            {
                List<LineTool> lines = thirdLines[j];
                foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item2 in dictionary)
                {
                    Tuple<bool, List<List<LineTool>>>? tuple = Smethod42(item2.Key, item2.Value, [.. lines]);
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
                            lines.Clear();
                            lines.AddRange(item.First());
                            continue;
                        }
                        thirdLines.InsertRange(j, item);
                        _ = thirdLines.Remove(lines);
                        j--;
                        break;
                    }
                    thirdLines.RemoveAt(j);
                    j--;
                    break;
                }
            }
            return thirdLines;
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
                List<List<LineTool>> lines = Smethod47(line, list_1, unitPoints);
                if (!lines.IsNullOrEmpty())
                {
                    item = true;
                    _ = lines.RemoveAll(list4 => list4.Count == 0);
                    list.AddRange(lines);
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

        private static List<List<LineTool>>? Smethod46(LineTool line, List<LineTool> lines)
        {
            if (line != null && lines != null)
            {
                List<List<LineTool>> list = [];
                int num = lines.IndexOf(line);
                List<LineTool> otherLines = [.. lines.Take(num).ToList()];
                list.Add(otherLines);
                otherLines = [.. lines.Skip(num + 1).ToList()];
                list.Add(otherLines);
                return list;
            }
            return null;
        }

        private static List<List<LineTool>> Smethod47(LineTool line, List<LineTool> lines, List<UnitPoint> unitPoints)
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
            List<LineTool>? otherLines = Smethod48(unitPoints);
            if (!otherLines.IsNullOrEmpty())
            {
                int num = lines.IndexOf(line);
                List<LineTool> thirdLines = [.. lines.Take(num).ToList(), otherLines.First()];
                list.Add(thirdLines);
                List<LineTool> fourthLines = [.. otherLines.Skip(1).ToList(), .. lines.Skip(num + 1).ToList()];
                list.Add(fourthLines);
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
            LineTool? line = list.Last();
            while (lineTool != null && lineTool.LineParam.Length.EqualsInPrecision4(0.0))
            {
                _ = list.Remove(lineTool);
                lineTool = list.FirstOrDefault();
            }
            if (lineTool != null && !list.IsNullOrEmpty())
            {
                while (line != null && line.LineParam.Length.EqualsInPrecision4(0.0))
                {
                    _ = list.Remove(line);
                    line = list.LastOrDefault();
                }
                if (line != null && !list.IsNullOrEmpty())
                {
                    bool flag = Smethod52(lineTool, firstDrawObjects, secondDrawObjects, bool_0: true);
                    bool flag2 = Smethod52(line, firstDrawObjects, secondDrawObjects, bool_0: false);
                    if (flag && flag2)
                    {
                        return remnant;
                    }
                    if (flag && !flag2)
                    {
                        if (Smethod51(line, remnants, bool_0: false))
                        {
                            return remnant;
                        }
                        LineTool? otherLine = Smethod55(line, firstDrawObjects, piercingHoleRadius, bool_0: false);
                        if (otherLine == null)
                        {
                            otherLine = Smethod54(line, remnants, piercingHoleRadius, bool_0: false);
                            if (otherLine == null)
                            {
                                return null;
                            }
                        }
                        _ = list.Remove(line);
                        list.Add(otherLine);
                    }
                    else if (!flag && flag2)
                    {
                        if (Smethod51(lineTool, remnants, bool_0: true))
                        {
                            return remnant;
                        }
                        LineTool? thirdLine = Smethod55(lineTool, firstDrawObjects, piercingHoleRadius, bool_0: true);
                        if (thirdLine == null)
                        {
                            thirdLine = Smethod54(lineTool, remnants, piercingHoleRadius, bool_0: true);
                            if (thirdLine == null)
                            {
                                return null;
                            }
                        }
                        _ = list.Remove(lineTool);
                        list.Insert(0, thirdLine);
                    }
                    else
                    {
                        bool flag3 = Smethod51(lineTool, remnants, bool_0: true);
                        bool flag4 = Smethod51(line, remnants, bool_0: false);
                        if (flag3 && flag4)
                        {
                            return remnant;
                        }
                        if (flag3 && !flag4)
                        {
                            LineTool? fourthLine = Smethod55(line, firstDrawObjects, piercingHoleRadius, bool_0: false);
                            if (fourthLine == null)
                            {
                                fourthLine = Smethod54(line, remnants, piercingHoleRadius, bool_0: false);
                                if (fourthLine == null)
                                {
                                    return null;
                                }
                            }
                            _ = list.Remove(line);
                            list.Add(fourthLine);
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
                            LineTool? lineTool8 = Smethod55(line, firstDrawObjects, piercingHoleRadius, bool_0: false);
                            if (lineTool8 == null)
                            {
                                lineTool8 = Smethod54(line, remnants, piercingHoleRadius, bool_0: false);
                                if (lineTool8 == null)
                                {
                                    return null;
                                }
                            }
                            _ = list.Remove(lineTool);
                            list.Insert(0, lineTool7);
                            _ = list.Remove(line);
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

        private static void Smethod56(List<RemnantTool> remnants, List<IDrawObject> drawObjects)
        {
            List<RemnantTool> list = [.. remnants.Where(remnantTool_0 => remnantTool_0.IsValidRemnant)];
            List<RemnantTool> otherRemnants = [.. remnants.Where(remnantTool_0 => !remnantTool_0.IsValidRemnant)];
            bool flag = false;
            if (list.IsNullOrEmpty() || otherRemnants.IsNullOrEmpty())
            {
                return;
            }
            foreach (RemnantTool item in list)
            {
                bool isValidRemnant = item.IsValidRemnant;
                bool flag2 = Smethod57(item, otherRemnants, drawObjects);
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
                Smethod56(remnants, drawObjects);
            }
        }

        private static bool Smethod57(RemnantTool? remnant, List<RemnantTool> remnants, List<IDrawObject> drawObjects)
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
                List<RemnantTool>? otherRemnants = Smethod58(line.LineParam.EndPoint, remnants);
                return !otherRemnants.IsNullOrEmpty() && otherRemnants.Any(remnantTool => remnantTool.IsValidRemnant);
            }
            if (!flag && flag2)
            {
                List<RemnantTool>? thirdRemnants = Smethod58(lineTool.LineParam.StartPoint, remnants);
                return !thirdRemnants.IsNullOrEmpty() && thirdRemnants.Any(remnantTool => remnantTool.IsValidRemnant);
            }
            List<RemnantTool>? fourthRemnants = Smethod58(lineTool.LineParam.StartPoint, remnants);
            if (fourthRemnants.IsNullOrEmpty())
            {
                return false;
            }
            if (!fourthRemnants.Any(remnantTool => remnantTool.IsValidRemnant))
            {
                return false;
            }
            fourthRemnants = Smethod58(line.LineParam.EndPoint, remnants);
            return !fourthRemnants.IsNullOrEmpty() && fourthRemnants.Any(remnantTool => remnantTool.IsValidRemnant);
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
