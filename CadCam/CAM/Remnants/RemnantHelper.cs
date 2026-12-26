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
            public required CloseShapeTool Contour { get; set; }

            public required List<CloseShapeTool> InnerContours { get; set; }
        }

        private enum Enum19
        {

        }

        private enum Enum20
        {

        }

        private static double borderTolerance = 10.0 * CommonConstants.MMScan;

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
                    foreach (KeyValuePair<int, UnitPoint> intersectionPoint in intersectionPoints)
                    {
                        if (flag = !flag)
                        {
                            num = intersectionPoint.Key;
                            otherUnitPoints.Add(intersectionPoint.Value);
                            continue;
                        }
                        num2 = intersectionPoint.Key;
                        if (num2 == num)
                        {
                            otherUnitPoints.Add(intersectionPoint.Value);
                            continue;
                        }
                        List<UnitPoint> thirdUnitPoints = [intersectionPoint.Value];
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

        public static List<RemnantTool>? CreateAutoRemnantOptimized(IReadOnlyList<CAMShapeTool> camShapes, IReadOnlyList<IDrawObject> drawObjects, RectangleF sheetBounds)
        {
            ArgumentNullException.ThrowIfNull(camShapes);
            borderTolerance = 10.0 * CommonConstants.MMScan;
            RectangleF rectangleF = sheetBounds;
            Size size = new(rectangleF.Width, rectangleF.Height);
            Configuration configuration = Configuration.GetConfiguration();
            List<UnitPoint>? list = TraceRemnantOutline(camShapes, configuration, rectangleF);
            if (list == null)
            {
                return null;
            }
            if (list.Last().Y != 0.0)
            {
                list.Reverse();
            }
            CAMShapeTool? cAMShapeTool = camShapes.Count > 0 ? camShapes[0] : null;
            UnitPoint unitPoint2 = UnitPoint.Empty;
            if (cAMShapeTool != null)
            {
                unitPoint2 = cAMShapeTool.CenterOfGravityPoint;
            }
            PolyLineTool polyLineTool = CloseOutlineAlongSheet([.. list], size, unitPoint2);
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
                CloseShapeTool contour = closedShapes.First();
                List<UsedPortionTool> usedPortions = [.. drawObjects.OfType<UsedPortionTool>()];
                List<CAMShapeTool> otherCamShapes = [];
                List<CAMShapeTool> thirdCamShapes = [];
                foreach (UsedPortionTool item in usedPortions)
                {
                    if (ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(item.CAMShapeParam.RequireClosedShapeOuterLayer(), contour).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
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
                RemnantTool shape = (RemnantTool)ShapeFactory.CreateShape(CommonEnums.EShape.Remnant, new RemnantParameter([.. list]));
                return ResolveRemnants(shape, null, usedPortions, rectangleF, configuration.CuttingOffset);
            }
            return null;
        }

        private static List<UnitPoint>? TraceRemnantOutline(IReadOnlyList<CAMShapeTool> camShapes, Configuration configuration, RectangleF sheet)
        {
            if (camShapes.Count == 0)
            {
                return null;
            }
            double mMScan = CommonConstants.MMScan;
            double margin = configuration.DistanceBetweenShapes * 2.0;
            IEnumerable<RectangleF> source = camShapes.Select(camShape =>
            {
                RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(camShape);
                boundingRectangleIncludingBevel.Inflate(margin, margin);
                boundingRectangleIncludingBevel.Round();
                if (configuration.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH)
                {
                    boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(camShape);
                    boundingRectangleIncludingBevel.Inflate(margin, margin);
                    boundingRectangleIncludingBevel.Round(4);
                }
                return boundingRectangleIncludingBevel;
            });
            source = source.Where(rectangleF3 => !rectangleF3.IsZero);
            List<RectangleF> rectangleFs = [.. source];
            List<UnitPoint> list = [];
            UnitPoint item = NextOutlineCorner(ref rectangleFs, sheet);
            if (!item.IsEmpty)
            {
                list.Add(item);
                DiscardRectanglesAbove(item.YWhole, ref rectangleFs);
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
                DiscardRectanglesAbove(otherUnitPoint.YWhole, ref rectangleFs);
                if (unitPoint.X > RemnantHelper.borderTolerance && unitPoint.Y > RemnantHelper.borderTolerance)
                {
                    list.Add(unitPoint);
                }
                if (otherUnitPoint.X > RemnantHelper.borderTolerance && otherUnitPoint.Y > RemnantHelper.borderTolerance)
                {
                    list.Add(otherUnitPoint);
                }
                if (rectangleFs.Count == 0 && !otherRectangleF.IsZero)
                {
                    RectangleF rectangleF2 = otherRectangleF;
                    _ = rectangleF2.Left;
                    double num = sheet.Height - rectangleF2.Bottom;
                    double num2 = sheet.Width - rectangleF2.Right;
                    UnitPoint thirdUnitPoint = new(sheet.X, rectangleF2.Bottom);
                    if (num < RemnantHelper.borderTolerance)
                    {
                        thirdUnitPoint = new UnitPoint(rectangleF2.Right, sheet.Height);
                    }
                    else if (num2 < RemnantHelper.borderTolerance)
                    {
                        thirdUnitPoint = new UnitPoint(sheet.Width, rectangleF2.Bottom);
                    }
                    list.Add(thirdUnitPoint);
                }
            }
            List<UnitPoint> unitPoints = [.. list.Distinct()];
            double minimumStep = (margin - mMScan) / 2.0;
            RemoveSmallSteps(ref unitPoints, minimumStep);
            ExtendOutlineToBorder(ref unitPoints, sheet);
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

        private static UnitPoint NextOutlineCorner(ref List<RectangleF> rectangleFs, RectangleF sheet)
        {
            bool flag = false;
            double bottom = 0.0;
            List<LineParameter> list = [];
            while (rectangleFs.Count > 0)
            {
                RectangleF otherRectangleF = rectangleFs.OrderByDescending(rectangleF => rectangleF.Right).FirstOrDefault();
                double right = otherRectangleF.Right;
                if (right >= sheet.Right)
                {
                    flag = true;
                    _ = rectangleFs.Remove(otherRectangleF);
                    _ = rectangleFs.RemoveAll(rectangleF => rectangleF.Left < otherRectangleF.Right && rectangleF.Bottom < otherRectangleF.Bottom);
                    bottom = otherRectangleF.Bottom;
                    continue;
                }
                if (flag)
                {
                    list.Add(new LineParameter(new UnitPoint(sheet.Right, bottom), new UnitPoint(otherRectangleF.Right, bottom)));
                }
                break;
            }
            if (flag && list.Count == 0)
            {
                list.Add(new LineParameter(new UnitPoint(sheet.Right, bottom), new UnitPoint(sheet.Left, bottom)));
            }
            UnitPoint result = UnitPoint.Empty;
            if (list.Count > 0)
            {
                result = list.Last().StartPoint;
            }
            return result;
        }

        private static void DiscardRectanglesAbove(double yWhole, ref List<RectangleF> rectangleFs)
        {
            _ = rectangleFs.RemoveAll(rectangleF => rectangleF.Bottom.LessOrEqualsInPrecision4(yWhole));
            for (int num = 0; num < rectangleFs.Count; num++)
            {
                RectangleF rectangleF5 = rectangleFs[num];
                if (rectangleF5.Top.LessThanInP4(yWhole))
                {
                    CutTopAt(ref rectangleF5, yWhole);
                    rectangleFs[num] = rectangleF5;
                }
            }
        }

        private static void CutTopAt(ref RectangleF rectangleF, double y)
        {
            double height = rectangleF.Bottom - y;
            rectangleF.Y = y;
            rectangleF.Height = height;
        }

        private static void RemoveSmallSteps(ref List<UnitPoint> unitPoints, double minimumStep)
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
                    UnitPoint unitPoint2 = unitPoints[num2 - 1];
                    if (!unitPoint.IsConnected(unitPoint2, minimumStep))
                    {
                        num2--;
                        continue;
                    }
                    UnitPoint firstUnitPoint = unitPoints[num2 + 1];
                    UnitPoint secondUnitPoint = unitPoints[num2 - 2];
                    UnitPoint item = CornerBetween(firstUnitPoint, secondUnitPoint);
                    unitPoints.Insert(num2 + 1, item);
                    unitPoints.RemoveAt(num2);
                    unitPoints.RemoveAt(num2 - 1);
                    flag = true;
                    break;
                }
            }
            while (flag);
        }

        private static UnitPoint CornerBetween(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return new UnitPoint(firstUnitPoint.X, secondUnitPoint.Y);
        }

        private static void ExtendOutlineToBorder(ref List<UnitPoint> unitPoints, RectangleF rectangleF)
        {
            unitPoints = ClipOutlineToBorder(rectangleF, unitPoints);
            if (unitPoints.Count != 0)
            {
                UnitPoint unitPoint2 = unitPoints.First();
                UnitPoint unitPoint = unitPoints.Last();
                ExtendEndToBorder(rectangleF, unitPoint2, isStart: true, ref unitPoints);
                ExtendEndToBorder(rectangleF, unitPoint, isStart: false, ref unitPoints);
            }
        }

        private static List<UnitPoint> ClipOutlineToBorder(RectangleF rectangleF, List<UnitPoint> unitPoints)
        {
            List<UnitPoint> list = [];
            List<UnitPoint> otherUnitPoints = [];
            bool flag = false;
            double num = borderTolerance - Configuration.GetConfiguration().DistanceBetweenShapes;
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
                    if ((unitPoint.Y - secondUnitPoint.Y).GreaterThanInP4(borderTolerance))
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
                    if (!list.Any(point4 => point4.EqualsInPrecision4(secondUnitPoint)))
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

        private static void ExtendEndToBorder(RectangleF rectangleF, UnitPoint unitPoint, bool isStart, ref List<UnitPoint> unitPoints)
        {
            double num = unitPoint.XWhole - rectangleF.Left;
            double thirdUnitPointX = rectangleF.Right - unitPoint.XWhole;
            double otherUnitPointY = unitPoint.YWhole - rectangleF.Top;
            double fourthUnitPointY = rectangleF.Bottom - unitPoint.YWhole;
            if (isStart)
            {
                if (!(otherUnitPointY < 0.0) && thirdUnitPointX >= 0.0)
                {
                    if (thirdUnitPointX <= borderTolerance)
                    {
                        UnitPoint item = unitPoint;
                        item.XWhole += thirdUnitPointX;
                        unitPoints.Insert(0, item);
                    }
                    else
                    {
                        UnitPoint otherUnitPoint = unitPoint;
                        otherUnitPoint.YWhole -= otherUnitPointY;
                        unitPoints.Insert(0, otherUnitPoint);
                    }
                }
                else if (otherUnitPointY <= 0.0)
                {
                    UnitPoint value = unitPoint;
                    value.YWhole -= otherUnitPointY;
                    unitPoints[0] = value;
                }
                else
                {
                    UnitPoint thirdUnitPoint = unitPoint;
                    thirdUnitPoint.XWhole += thirdUnitPointX;
                    unitPoints[0] = thirdUnitPoint;
                }
            }
            else if (!(fourthUnitPointY < 0.0) && num >= 0.0)
            {
                if (fourthUnitPointY <= borderTolerance)
                {
                    UnitPoint fourthUnitPoint = unitPoint;
                    fourthUnitPoint.YWhole += fourthUnitPointY;
                    unitPoints.Add(fourthUnitPoint);
                }
                else
                {
                    UnitPoint item4 = unitPoint;
                    item4.XWhole -= num;
                    unitPoints.Add(item4);
                }
            }
            else if (fourthUnitPointY <= 0.0)
            {
                UnitPoint value3 = unitPoint;
                value3.YWhole += fourthUnitPointY;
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

        private static List<UnitPoint> RemoveLeftEdgeBacktracks(List<UnitPoint> unitPoints)
        {
            double tolerance3 = 0.001;
            for (int i = 0; i < unitPoints.ToList().Count; i++)
            {
                UnitPoint item = unitPoints[i];
                if (item.X.EqualsInPrecision(0.0, tolerance3))
                {
                    int index = (i + 1) % unitPoints.Count;
                    UnitPoint unitPoint = unitPoints[index];
                    if (unitPoint.X.EqualsInPrecision(0.0, tolerance3) && unitPoint.Y.LessOrEqualsInPrecision(item.Y, tolerance3))
                    {
                        _ = unitPoints.Remove(item);
                        _ = RemoveLeftEdgeBacktracks(unitPoints);
                    }
                }
            }
            return unitPoints;
        }

        private static PolyLineTool CloseOutlineAlongSheet(List<UnitPoint> unitPoints, Size size, UnitPoint unitPoint)
        {
            for (int i = 0; i < unitPoints.Count - 1; i++)
            {
                if (unitPoints[i].EqualsInPrecision4(unitPoints[i + 1]))
                {
                    unitPoints.RemoveAt(i);
                    i--;
                }
            }
            unitPoints = RemoveLeftEdgeBacktracks(unitPoints);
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
            LineTool? lineTool = lines.FirstOrDefault(lineTool4 => LineHelper.IsPointInLine(lineTool4.LineParam, otherTestPoint, CommonConstants.IntersectionTestTolerance));
            LineTool? line = lines.FirstOrDefault(lineTool5 => LineHelper.IsPointInLine(lineTool5.LineParam, testPoint, CommonConstants.IntersectionTestTolerance));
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

        internal static List<RemnantCandidate>? FindRemnantCandidates(RectangleF rectangleF, List<CAMShapeTool> camShapes, List<RemnantTool> remnants, List<UsedPortionTool> usedPortions)
        {
            if (camShapes != null && camShapes.Count != 0)
            {
                double width = Math.Max(0.1, Configuration.GetConfiguration().CuttingOffset);
                using SKPath remaining = CreateStockBoundary(GetDrawingBounds(rectangleF), usedPortions, keepCoveredSheet: true);
                foreach (RemnantTool remnant in remnants)
                {
                    if (remnant != null && remnant.IsValidRemnant)
                    {
                        using SKPath kerf = CreateRemnantKerf(remnant.RemnantParam.Points, width / 2.0, CommonConstants.MMScan);
                        ShapeClippingHelper.Exclude(remaining, kerf);
                    }
                }
                List<CloseShapeTool>? list = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(remaining));
                if (list.IsNullOrEmpty())
                {
                    return null;
                }
                list = RemoveSliverContours(list);
                if (list.IsNullOrEmpty())
                {
                    return null;
                }
                List<UnitPoint> unitPoints = FirstPointsOfParts(camShapes);
                List<CloseShapeTool> secondCloseShapes = [];
                List<CloseShapeTool> firstCloseShapes = [];
                foreach (CloseShapeTool closeShape in list)
                {
                    if (ContainsNoPoint(closeShape, unitPoints))
                    {
                        firstCloseShapes.Add(closeShape);
                    }
                    else
                    {
                        secondCloseShapes.Add(closeShape);
                    }
                }
                RemoveNestedContours(firstCloseShapes, secondCloseShapes);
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
                                    CloseShapeTool? fourthCloseShape = WidenContour(closeShapes[j], width);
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
                            Contour = otherCloseShape,
                            InnerContours = closeShapes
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

        private static void RemoveNestedContours(List<CloseShapeTool> firstCloseShapes, List<CloseShapeTool> secondCloseShapes)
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

        private static CloseShapeTool? WidenContour(CloseShapeTool? closeShape, double width)
        {
            if (closeShape == null)
            {
                return null;
            }
            using SKPath region = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShape));
            using SKPath stroke = ShapeClippingHelper.Widen(region, width / 2.0);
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

        private static bool ContainsNoPoint(CloseShapeTool closeShape, List<UnitPoint> unitPoints)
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

        private static List<UnitPoint> FirstPointsOfParts(List<CAMShapeTool> camShapes)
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

        internal static RemnantTool? FindRemnantAt(CamCanvas camCanvas, UnitPoint unitPoint)
        {
            if (camCanvas != null && camCanvas.RemnantShapes != null && !(unitPoint == UnitPoint.Empty))
            {
                foreach (RemnantTool remnantShape in camCanvas.RemnantShapes)
                {
                    if (IsOnOutline(remnantShape.GetPolylinePoints(isAllPoints: true), unitPoint, camCanvas))
                    {
                        return remnantShape;
                    }
                }
                return null;
            }
            return null;
        }

        private static bool IsOnOutline(UnitPoint[]? unitPoints, UnitPoint unitPoint, CamCanvas camCanvas)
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

        internal static CAMShapeTool? CreateRectangularPart(RectangleF rectangleF, Avalonia.Media.Color fill)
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

        internal static List<CloseShapeTool>? GetFreeStockContours(RectangleF rectangleF, List<UsedPortionTool> usedPortions)
        {
            using SKPath remaining = CreateStockBoundary(GetDrawingBounds(rectangleF), usedPortions, keepCoveredSheet: true);
            List<CloseShapeTool> contours = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(remaining));
            return contours.Count == 0 ? null : contours;
        }

        internal static bool HasOutline(RemnantTool remnant)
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
                closeShapeTool = FindContourSharingCorners(rectangleF, list);
                if (closeShapeTool == null)
                {
                    return null;
                }
            }
            double mMScan = CommonConstants.MMScan;
            UnitPoint start = closeShapeTool.CenterOfGravity();
            double mMScan2 = CommonConstants.MMScan;
            UnitPoint p = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(0.0), mMScan2, roundToWhole: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(180.0), mMScan2, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, p2));
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            drawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            List<UnitPoint>? unitPoints = FindLineIntersections(line, drawingObjects, extendLine: true);
            if (unitPoints.IsNullOrEmpty())
            {
                return null;
            }
            unitPoints = [.. unitPoints.OrderBy(unitPoint2 => unitPoint2.X)];
            line.LineParam.StartPoint = unitPoints.First();
            line.LineParam.EndPoint = unitPoints.Last();
            start = LineHelper.LineMidpoint(line.LineParam.StartPoint, line.LineParam.EndPoint);
            double num = Math.Min(rectangleF.Width, rectangleF.Height) / (12.0 * mMScan);
            string t = $"{sheetSize.Width.Round()} X {sheetSize.Height.Round()} {Configuration.GetConfiguration().MeasurementUnit}";
            TextParameter textParameter = new(new UnitPoint(0.0, num), t, 0.0, 0.0, new CadFont(CadFont.DefaultFamily, 10f), CadFontStyle.Regular, num, 0.0, 1.0);
            TextTool text = TextTool.GetText(textParameter);
            RectangleF rectangle = text.GetRectangle();
            double num2 = line.LineParam.Length - (10.0 * mMScan);
            if (num2 >= closeShapeTool.BoundingBox.Width)
            {
                num2 = closeShapeTool.BoundingBox.Width / 2.0;
            }
            double num3 = start.X - (num2 / 2.0);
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
            double num9 = start.Y - (fontSize / 2.0);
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
            UnitPoint offSet = new(start.X - unitPoint.X, start.Y - unitPoint.Y);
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
                : stockSheetInfo is not StockUsedSheetInfo stockUsedSheetInfo ? null : StockHelper.CreateUsedPortionTools(stockUsedSheetInfo);
        }

        public static List<RemnantTool>? ResolveRemnants(RemnantTool? remnantTool0, IReadOnlyList<RemnantTool>? remnants, List<UsedPortionTool>? usedPortions, RectangleF bounds, double double1)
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
                    List<RemnantTool>? otherRemnants = TrimRemnantByUsedPortions(item, usedPortions);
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
            using SKPath remaining = CreateStockBoundary(GetDrawingBounds(bounds), usedPortions, keepCoveredSheet: true);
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
                    RemnantTool? remnantTool = ExtendRemnantEnds(remnant, drawingObjects, thirdRemnants, drawObjects, piercingHoleRadius);
                    if (remnantTool != null)
                    {
                        remnantTool.IsValidRemnant = true;
                        list[index] = remnantTool;
                    }
                }
            }
            if (!list.IsNullOrEmpty())
            {
                InvalidateOpenRemnants(list, drawingObjects);
            }
            return list;
        }

        private static List<RemnantTool>? TrimRemnantByUsedPortions(RemnantTool? remnant, List<UsedPortionTool> usedPortions)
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
            thirdLines = CutLinesByUsedPortions(thirdLines, usedPortions);
            if (thirdLines.IsNullOrEmpty())
            {
                return thirdRemnants;
            }
            foreach (List<LineTool> item in thirdLines)
            {
                _ = item.RemoveAll(line => line.LineParam.Length.EqualsInPrecision4(0.0));
                RemnantTool? remnantTool = CreateRemnant(item);
                if (remnantTool != null)
                {
                    thirdRemnants.Add(remnantTool);
                }
            }
            return thirdRemnants;
        }

        private static List<List<LineTool>>? CutLinesByUsedPortions(List<List<LineTool>> thirdLines, List<UsedPortionTool> usedPortions)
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
                    Tuple<bool, List<List<LineTool>>>? tuple = CutLinesByContour(item2.Key, item2.Value, [.. lines]);
                    if (tuple == null)
                    {
                        continue;
                    }
                    List<List<LineTool>> item = tuple.Item2;
                    if (!item.IsNullOrEmpty())
                    {
                        _ = item.RemoveAll(lineTools => lineTools.Count == 0);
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

        private static Tuple<bool, List<List<LineTool>>>? CutLinesByContour(CloseShapeTool closeShape, List<IDrawObject> drawObjects, List<LineTool> lines)
        {
            if (lines.IsNullOrEmpty())
            {
                return null;
            }
            bool item = false;
            List<List<LineTool>> list = [];
            foreach (LineTool line in lines.ToList())
            {
                bool flag = closeShape.IsPointInside(line.LineParam.StartPoint);
                bool isPointInside = closeShape.IsPointInside(line.LineParam.EndPoint);
                bool flag3 = closeShape.IsPointInside(LineHelper.LineMidpoint(line.LineParam.StartPoint, line.LineParam.EndPoint));
                List<UnitPoint>? unitPoints = FindLineIntersections(line, drawObjects);
                if (unitPoints == null)
                {
                    continue;
                }
                if (unitPoints.Count == 0)
                {
                    if ((flag || isPointInside) && flag && isPointInside && SplitAtRemovedLine(line, lines, list))
                    {
                        item = true;
                        break;
                    }
                    continue;
                }
                unitPoints = [.. unitPoints.Distinct()];
                if (unitPoints.Count == 1)
                {
                    UnitPoint point4 = unitPoints.First();
                    if (point4.EqualsInPrecision4(line.LineParam.StartPoint))
                    {
                        if (!isPointInside && !flag3)
                        {
                            continue;
                        }
                        if (isPointInside && flag3 && SplitAtRemovedLine(line, lines, list))
                        {
                            item = true;
                            break;
                        }
                    }
                    else if (point4.EqualsInPrecision4(line.LineParam.EndPoint))
                    {
                        if (!flag && !flag3)
                        {
                            continue;
                        }
                        if (flag && flag3 && SplitAtRemovedLine(line, lines, list))
                        {
                            item = true;
                            break;
                        }
                    }
                }
                else if (unitPoints.Count == 2)
                {
                    bool flag4 = unitPoints.Any(point5 => point5.EqualsInPrecision4(line.LineParam.StartPoint));
                    bool flag5 = unitPoints.Any(point6 => point6.EqualsInPrecision4(line.LineParam.EndPoint));
                    if (flag4 && flag5)
                    {
                        if (!flag3)
                        {
                            continue;
                        }
                        if (SplitAtRemovedLine(line, lines, list))
                        {
                            item = true;
                            break;
                        }
                    }
                }
                List<List<LineTool>> splitLines = SplitAtPoints(line, lines, unitPoints);
                if (!splitLines.IsNullOrEmpty())
                {
                    item = true;
                    _ = splitLines.RemoveAll(lineTools => lineTools.Count == 0);
                    list.AddRange(splitLines);
                    lines.Clear();
                    break;
                }
            }
            if (list.Count == 0)
            {
                list.Add(lines);
            }
            return Tuple.Create(item, list);
        }

        private static bool SplitAtRemovedLine(LineTool line, List<LineTool> lines, List<List<LineTool>> pieces)
        {
            List<List<LineTool>>? list = SplitAroundLine(line, lines);
            if (list.IsNullOrEmpty())
            {
                return false;
            }
            _ = list.RemoveAll(lineTools => lineTools.Count == 0);
            pieces.AddRange(list);
            lines.Clear();
            return true;
        }

        internal static List<UnitPoint>? FindLineIntersections(LineTool line, List<IDrawObject> drawObjects, bool extendLine = false)
        {
            if (line != null && drawObjects != null)
            {
                List<UnitPoint> list = [];
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    IDrawObject drawObject = drawObjects[i];
                    if (drawObject != null && drawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        UnitPoint item = LineHelper.FindApparentIntersectPoint(line, drawObject as LineTool, extendLine, bool1: false);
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

        private static List<UnitPoint> SortByDistance(UnitPoint startPoint, List<UnitPoint> unitPoints)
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
            dictionary = dictionary.OrderBy(entry => entry.Value).ToDictionary(entry2 => entry2.Key, entry3 => entry3.Value);
            unitPoints = [.. dictionary.Select(entry4 => entry4.Key)];
            return unitPoints;
        }

        private static List<List<LineTool>>? SplitAroundLine(LineTool line, List<LineTool> lines)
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

        private static List<List<LineTool>> SplitAtPoints(LineTool line, List<LineTool> lines, List<UnitPoint> unitPoints)
        {
            List<List<LineTool>> list = [];
            unitPoints = SortByDistance(line.LineParam.StartPoint, unitPoints);
            if (unitPoints.IsNullOrEmpty())
            {
                return list;
            }
            unitPoints.Insert(0, line.LineParam.StartPoint);
            unitPoints.Add(line.LineParam.EndPoint);
            unitPoints = [.. unitPoints.Distinct()];
            List<LineTool>? otherLines = ConnectPoints(unitPoints);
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

        private static List<LineTool>? ConnectPoints(List<UnitPoint> unitPoints)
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

        private static RemnantTool? CreateRemnant(List<LineTool> lines)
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
            return !HasOutline(remnantShape) ? null : remnantShape;
        }

        private static RemnantTool? ExtendRemnantEnds(RemnantTool? remnant, List<IDrawObject> firstDrawObjects, List<RemnantTool> remnants, List<List<IDrawObject>> secondDrawObjects, double piercingHoleRadius)
        {
            if (remnant == null)
            {
                return null;
            }
            List<LineTool>? list = GetRemnantLines(remnant);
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
                    bool flag = TouchesAnyShape(lineTool, firstDrawObjects, secondDrawObjects, atStart: true);
                    bool flag2 = TouchesAnyShape(line, firstDrawObjects, secondDrawObjects, atStart: false);
                    if (flag && flag2)
                    {
                        return remnant;
                    }
                    if (flag && !flag2)
                    {
                        if (TouchesAnyRemnant(line, remnants, atStart: false))
                        {
                            return remnant;
                        }
                        LineTool? otherLine = ExtendToLines(line, firstDrawObjects, piercingHoleRadius, atStart: false);
                        if (otherLine == null)
                        {
                            otherLine = ExtendToRemnants(line, remnants, piercingHoleRadius, atStart: false);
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
                        if (TouchesAnyRemnant(lineTool, remnants, atStart: true))
                        {
                            return remnant;
                        }
                        LineTool? thirdLine = ExtendToLines(lineTool, firstDrawObjects, piercingHoleRadius, atStart: true);
                        if (thirdLine == null)
                        {
                            thirdLine = ExtendToRemnants(lineTool, remnants, piercingHoleRadius, atStart: true);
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
                        bool flag3 = TouchesAnyRemnant(lineTool, remnants, atStart: true);
                        bool flag4 = TouchesAnyRemnant(line, remnants, atStart: false);
                        if (flag3 && flag4)
                        {
                            return remnant;
                        }
                        if (flag3 && !flag4)
                        {
                            LineTool? fourthLine = ExtendToLines(line, firstDrawObjects, piercingHoleRadius, atStart: false);
                            if (fourthLine == null)
                            {
                                fourthLine = ExtendToRemnants(line, remnants, piercingHoleRadius, atStart: false);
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
                            LineTool? lineTool6 = ExtendToLines(lineTool, firstDrawObjects, piercingHoleRadius, atStart: true);
                            if (lineTool6 == null)
                            {
                                lineTool6 = ExtendToRemnants(lineTool, remnants, piercingHoleRadius, atStart: true);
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
                            LineTool? lineTool7 = ExtendToLines(lineTool, firstDrawObjects, piercingHoleRadius, atStart: true);
                            if (lineTool7 == null)
                            {
                                lineTool7 = ExtendToRemnants(lineTool, remnants, piercingHoleRadius, atStart: true);
                                if (lineTool7 == null)
                                {
                                    return null;
                                }
                            }
                            LineTool? lineTool8 = ExtendToLines(line, firstDrawObjects, piercingHoleRadius, atStart: false);
                            if (lineTool8 == null)
                            {
                                lineTool8 = ExtendToRemnants(line, remnants, piercingHoleRadius, atStart: false);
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
                    return CreateRemnant(list);
                }
                return null;
            }
            return null;
        }

        private static bool TouchesAnyRemnant(LineTool line, List<RemnantTool>? remnants, bool atStart)
        {
            if (remnants == null)
            {
                return false;
            }
            foreach (RemnantTool item in remnants)
            {
                if (item != null)
                {
                    List<LineTool>? list = GetRemnantLines(item);
                    if (!list.IsNullOrEmpty() && TouchesLines(line, [.. list.Cast<IDrawObject>()], atStart))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool TouchesAnyShape(LineTool line, List<IDrawObject> firstDrawObjects, List<List<IDrawObject>> secondDrawObjects, bool atStart)
        {
            bool result;
            if (result = TouchesLines(line, firstDrawObjects, atStart))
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
                    if (!list.IsNullOrEmpty() && (result = TouchesLines(line, list, atStart)))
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

        private static bool TouchesLines(LineTool line, List<IDrawObject> drawObjects, bool atStart)
        {
            if (line != null && drawObjects != null)
            {
                UnitPoint empty = (!atStart) ? line.LineParam.EndPoint : line.LineParam.StartPoint;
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

        private static LineTool? ExtendToRemnants(LineTool line, List<RemnantTool>? remnants, double piercingHoleRadius, bool atStart)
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
                List<LineTool>? list = GetRemnantLines(item);
                if (!list.IsNullOrEmpty())
                {
                    LineTool? lineTool = ExtendToLines(line, [.. list.Cast<IDrawObject>()], piercingHoleRadius, atStart);
                    if (lineTool != null)
                    {
                        return lineTool;
                    }
                }
            }
            return null;
        }

        private static LineTool? ExtendToLines(LineTool lineTool, List<IDrawObject> drawObjects, double piercingHoleRadius, bool atStart)
        {
            LineTool firstLine = (LineTool)lineTool.Clone();
            if (atStart)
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
            Dictionary<UnitPoint, double> lookup3 = [];
            list = [.. list.Distinct()];
            list.ForEach(unitPoint =>
            {
                lookup3.Add(unitPoint, PointHelper.Distance(firstLine.LineParam.EndPoint, unitPoint));
            });
            UnitPoint key = lookup3.OrderBy(entry => entry.Value).FirstOrDefault().Key;
            if (key == UnitPoint.Empty)
            {
                return null;
            }
            if (!PointHelper.Distance(firstLine.LineParam.EndPoint, key, bool0: true).LessOrEqualsInPrecision4(piercingHoleRadius))
            {
                return null;
            }
            firstLine.LineParam.EndPoint = key;
            if (atStart)
            {
                firstLine.ShapeParam.ChangeParameterOrder();
            }
            return firstLine;
        }

        private static void InvalidateOpenRemnants(List<RemnantTool> remnants, List<IDrawObject> drawObjects)
        {
            List<RemnantTool> list = [.. remnants.Where(remnantTool => remnantTool.IsValidRemnant)];
            List<RemnantTool> otherRemnants = [.. remnants.Where(remnantTool2 => !remnantTool2.IsValidRemnant)];
            bool flag = false;
            if (list.IsNullOrEmpty() || otherRemnants.IsNullOrEmpty())
            {
                return;
            }
            foreach (RemnantTool item in list)
            {
                bool isValidRemnant = item.IsValidRemnant;
                bool isRemnantClosedOff = IsRemnantClosedOff(item, otherRemnants, drawObjects);
                if (isValidRemnant && !isRemnantClosedOff)
                {
                    flag = true;
                    item.IsValidRemnant = false;
                    break;
                }
            }
            if (flag)
            {
                flag = false;
                InvalidateOpenRemnants(remnants, drawObjects);
            }
        }

        private static bool IsRemnantClosedOff(RemnantTool? remnant, List<RemnantTool> remnants, List<IDrawObject> drawObjects)
        {
            if (remnant == null)
            {
                return false;
            }
            List<LineTool>? list = GetRemnantLines(remnant);
            if (list.IsNullOrEmpty())
            {
                return false;
            }
            LineTool lineTool = list.First();
            LineTool line = list.Last();
            bool flag = TouchesLines(lineTool, drawObjects, atStart: true);
            bool flag2 = TouchesLines(line, drawObjects, atStart: false);
            if (flag && flag2)
            {
                return true;
            }
            if (flag && !flag2)
            {
                List<RemnantTool>? otherRemnants = FindRemnantsAt(line.LineParam.EndPoint, remnants);
                return !otherRemnants.IsNullOrEmpty() && otherRemnants.Any(remnantTool => remnantTool.IsValidRemnant);
            }
            if (!flag && flag2)
            {
                List<RemnantTool>? thirdRemnants = FindRemnantsAt(lineTool.LineParam.StartPoint, remnants);
                return !thirdRemnants.IsNullOrEmpty() && thirdRemnants.Any(remnantTool => remnantTool.IsValidRemnant);
            }
            List<RemnantTool>? fourthRemnants = FindRemnantsAt(lineTool.LineParam.StartPoint, remnants);
            if (fourthRemnants.IsNullOrEmpty())
            {
                return false;
            }
            if (!fourthRemnants.Any(remnantTool => remnantTool.IsValidRemnant))
            {
                return false;
            }
            fourthRemnants = FindRemnantsAt(line.LineParam.EndPoint, remnants);
            return !fourthRemnants.IsNullOrEmpty() && fourthRemnants.Any(remnantTool => remnantTool.IsValidRemnant);
        }

        private static List<RemnantTool>? FindRemnantsAt(UnitPoint unitPoint, List<RemnantTool>? remnants)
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
                List<LineTool>? lines = GetRemnantLines(item);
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

        private static List<LineTool>? GetRemnantLines(RemnantTool remnant)
        {
            return remnant == null
                ? null
                : remnant.RemnantParam.Remnant.Clone() is not PolyLineTool polyLineTool
                ? null
                : PolylineHelper.DividePolyLineToLines(polyLineTool);
        }

        internal static CAMShapeTool? CreateCamShapeFromStock(SKPath remaining)
        {
            List<CloseShapeTool>? list = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(remaining));
            return list.IsNullOrEmpty() ? null : CAMShapeTool.CreateCAMShape(RemoveSliverContours(list), null, null);
        }

        internal static CloseShapeTool? FindContourSharingCorners(RectangleF rectangleF, List<CloseShapeTool> closeShapes)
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

        private static List<CloseShapeTool>? RemoveSliverContours(List<CloseShapeTool> closeShapes)
        {
            double value6 = 0.1;
            for (int i = 0; i < closeShapes.Count; i++)
            {
                CloseShapeTool closeShapeTool = closeShapes[i];
                if (closeShapeTool == null || closeShapeTool.BoundingBox.Height.LessOrEqualsInPrecision(value6, 1.0) || closeShapeTool.BoundingBox.Width.LessOrEqualsInPrecision(value6, 1.0))
                {
                    closeShapes.RemoveAt(i);
                    i--;
                }
            }
            return closeShapes.IsNullOrEmpty() ? null : closeShapes;
        }

    }
}
