using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class EllipseHelper
    {

        public static List<LineTool> ConvertEllipseToLines(EllipseTool ellipse)
        {
            ArgumentNullException.ThrowIfNull(ellipse);
            List<UnitPoint> list = [.. ellipse.GetPolylinePoints(isAllPoints: false)];
            List<LineTool> lines = [];
            for (int i = 0; i < list.Count - 1; i++)
            {
                LineParameter shapeParam = new(list[i], list[i + 1]);
                LineTool item = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam);
                lines.Add(item);
            }
            return lines;
        }

        public static List<IDrawObject> ConvertEllipseToPolyLines(EllipseTool ellipse)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(ellipse);
            UnitPoint[] polylinePoints = ellipse.GetPolylinePoints(isAllPoints: true);
            if (polylinePoints.Length < 2)
            {
                return list;
            }
            if (polylinePoints[0] == polylinePoints[^1])
            {
                List<UnitPoint> unitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                unitPoints.Add(polylinePoints[0]);
                polylinePoints = [.. unitPoints];
            }
            else
            {
                polylinePoints = [.. polylinePoints.Distinct()];
            }
            List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints);
            lines.ForEach(drawObject =>
            {
                drawObject.ShapeParam.IsGenerated = ellipse.ShapeParam.IsGenerated;
                drawObject.OperationMode = ellipse.OperationMode;
                drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ellipse.ShapeParam.Bevel);
                drawObject.ShapeParam.IsLastCut = ellipse.ShapeParam.IsLastCut;
                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = ellipse.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
            });
            list.AddRange(lines);
            return list;
        }

        public static LineTool? GetEllipsePolyLineAtAngle(IReadOnlyList<IDrawObject> drawObjects, double length, UnitPoint unitPoint, double polylineAngle)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(polylineAngle), length, roundToWhole: false);
            LineParameter radialSegment = new(unitPoint, p);
            foreach (IDrawObject segment in drawObjects)
            {
                if (segment is LineTool line &&
                    IntersectionHelper.LineLineIntersection(radialSegment, line.LineParam, CommonConstants.IntersectionTestTolerance).Intersection
                        != CollisionStatus.IntersectionStatus.NoIntersection)
                {
                    return line;
                }
            }
            return null;
        }

        public static UnitPoint GetPointOnEllipseUsingLinearEqn(EllipseParameter ellipseParam, double angleR)
        {
            (double sin, double cos) = Math.SinCos(angleR);
            ArgumentNullException.ThrowIfNull(ellipseParam);
            double radius = PolarRadius(ellipseParam.XRadius, ellipseParam.YRadius, sin, cos);
            (double rotationSin, double rotationCos) = Math.SinCos(ConversionHelper.DegressToRadians(ellipseParam.Angle));
            return new UnitPoint(
                ellipseParam.CenterPoint.XWhole + (radius * ((cos * rotationCos) - (sin * rotationSin))),
                ellipseParam.CenterPoint.YWhole + (radius * ((cos * rotationSin) + (sin * rotationCos))));
        }

        internal static void Scale(EllipseParameter ellipse, UnitPoint origin, double scaleX, double scaleY)
        {
            ellipse.CenterPoint = PointHelper.GetScaledPoint(origin, ellipse.CenterPoint, scaleX, scaleY);
            double xRadius = ellipse.XRadius;
            double yRadius = ellipse.YRadius;
            if (scaleX == scaleY && scaleX > 0)
            {
                ellipse.XRadius *= scaleX;
                ellipse.YRadius *= scaleY;
                return;
            }

            (double sin, double cos) = Math.SinCos(ConversionHelper.DegressToRadians(ellipse.Angle));
            double ux = xRadius * cos * scaleX;
            double uy = xRadius * sin * scaleY;
            double vx = -yRadius * sin * scaleX;
            double vy = yRadius * cos * scaleY;
            double scale = Math.Max(Math.Max(Math.Abs(ux), Math.Abs(uy)), Math.Max(Math.Abs(vx), Math.Abs(vy)));
            ux /= scale;
            uy /= scale;
            vx /= scale;
            vy /= scale;
            // The principal axes are the eigenvectors of the transformed basis times its transpose.
            double xx = (ux * ux) + (vx * vx);
            double yy = (uy * uy) + (vy * vy);
            double xy = (ux * uy) + (vx * vy);
            double semiMajor = Math.Sqrt((xx + yy + double.Hypot(xx - yy, 2 * xy)) / 2);
            double axisAngle = Math.Atan2(2 * xy, xx - yy) / 2;
            (double axisSin, double axisCos) = Math.SinCos(axisAngle);

            if (!ellipse.IsFullEllipse)
            {
                double start = TransformAngle(ellipse.StartAngleR);
                double end = TransformAngle(ellipse.EndAngleR);
                bool mirrored = (scaleX < 0) != (scaleY < 0);
                ellipse.StartAngleR = mirrored ? end : start;
                ellipse.EndAngleR = mirrored ? start : end;
            }
            ellipse.XRadius = semiMajor * scale;
            ellipse.YRadius = Math.Abs((ux * vy) - (uy * vx)) / semiMajor * scale;
            ellipse.Angle = netDxf.MathHelper.NormalizeAngle(axisAngle * (180 / Math.PI));

            double TransformAngle(double angle)
            {
                (double angleSin, double angleCos) = Math.SinCos(angle);
                double radius = PolarRadius(xRadius, yRadius, angleSin, angleCos);
                double x = radius * ((angleCos * cos) - (angleSin * sin)) * scaleX;
                double y = radius * ((angleCos * sin) + (angleSin * cos)) * scaleY;
                double localAngle = Math.Atan2((y * axisCos) - (x * axisSin), (x * axisCos) + (y * axisSin));
                return localAngle < 0 ? localAngle + Math.Tau : localAngle;
            }
        }

        private static double PolarRadius(double xRadius, double yRadius, double sin, double cos)
        {
            return 1 / double.Hypot(cos / xRadius, sin / yRadius);
        }

        public static UnitPoint GetPointOnEllipse(EllipseTool ellipse, double num)
        {
            double angleR = ConversionHelper.DegressToRadians(num % 360.0);
            ArgumentNullException.ThrowIfNull(ellipse);
            return GetPointOnEllipseUsingLinearEqn(ellipse.EllipseParam, angleR);
        }

        public static double GetAngleOnEllipse(EllipseParameter ellipseParam, UnitPoint mousePoint)
        {
            ArgumentNullException.ThrowIfNull(ellipseParam);
            double num = LineHelper.LineAngle(ellipseParam.CenterPoint, mousePoint);
            return (360.0 + num - ellipseParam.Angle) % 360.0;
        }

        public static List<UnitPoint> GetIntersectionPoint(EllipseTool ellipse, IDrawObject otherDrawObject, bool onEllipseOnly, bool onShapeOnly)
        {
            ArgumentNullException.ThrowIfNull(ellipse);
            ArgumentNullException.ThrowIfNull(otherDrawObject);
            IDrawObject drawObject = ToFullShape(otherDrawObject);
            List<LineTool> list = [.. PolyLineTool.GetLines(drawObject.GetPolylinePoints(isAllPoints: false)).Cast<LineTool>()];
            List<UnitPoint> unitPoints = [];
            bool isCloseShape = drawObject.IsCloseShape;
            for (int i = 0; i < list.Count; i++)
            {
                LineTool lineTool = list[i];
                if (list.Count > 1 && i != 0)
                {
                    _ = list.Count;
                }
                List<UnitPoint> otherUnitPoints = IntersectWithLine(ellipse, lineTool.LineParam, onEllipseOnly, isCloseShape);
                if (otherUnitPoints.Count != 0)
                {
                    unitPoints.AddRange(otherUnitPoints);
                }
            }
            if (onShapeOnly)
            {
                double intersectionTestTolerance = CommonConstants.IntersectionTestTolerance;
                for (int j = 0; j < unitPoints.Count; j++)
                {
                    bool flag = true;
                    bool hasHit = false;
                    switch (otherDrawObject.ObjectType)
                    {
                        case CommonEnums.EShape.Curve:
                            flag = ArcHelper.IsPointOnCurve(otherDrawObject.ShapeParam as CurveParameter, unitPoints[j]);
                            break;
                        case CommonEnums.EShape.Arc2:
                        case CommonEnums.EShape.Arc3:
                            {
                                Arc3Tool arc3Tool = (Arc3Tool)otherDrawObject;
                                flag = ArcHelper.IsPointOnArc(arc3Tool.Arc3Param.GetArcParameter(), unitPoints[j]);
                                break;
                            }
                        case CommonEnums.EShape.Line:
                            flag = LineHelper.IsFloatingPointInLine(otherDrawObject.ShapeParam as LineParameter, unitPoints[j], intersectionTestTolerance);
                            break;
                        case CommonEnums.EShape.Arc:
                            flag = ArcHelper.IsPointOnArc(otherDrawObject.ShapeParam as ArcParameter, unitPoints[j]);
                            break;
                        case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                            CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                            CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                            CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                            CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                            CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                            CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                            CommonEnums.EShape.RectangleUsingHeightWidth or
                            CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                            CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                            CommonEnums.EShape.PolygonUsingInputDialog or
                            CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                            CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                            CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                            CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                            CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                            CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                            CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                        default:
                            hasHit = true;
                            break;
                        case CommonEnums.EShape.Ellipse:
                            flag = IsPointOnEllipse(otherDrawObject.ShapeParam as EllipseParameter, unitPoints[j]);
                            break;
                    }
                    if (hasHit)
                    {
                        break;
                    }
                    if (!flag)
                    {
                        unitPoints.RemoveAt(j);
                        j--;
                    }
                }
            }
            return unitPoints;
        }

        public static bool IsPointOnEllipse(EllipseParameter? ellipseParam, UnitPoint point, double tolerance = 0.5)
        {
            ArgumentNullException.ThrowIfNull(ellipseParam);
            double num = LineHelper.LineAngle(ellipseParam.CenterPoint, point);
            double angleDegree = num - ellipseParam.Angle;
            double angleR = angleDegree * (Math.PI / 180.0);
            UnitPoint pointOnEllipse = GetPointOnEllipse(ellipseParam, angleR);
            return ellipseParam.IsFullEllipse
                ? PointHelper.Distance(pointOnEllipse, point).LessOrEqualsInPrecision4(tolerance)
                : IsAngleOnEllipse(ellipseParam, angleDegree) && PointHelper.Distance(pointOnEllipse, point).LessOrEqualsInPrecision4(tolerance);
        }

        public static bool IsAngleOnEllipse(EllipseParameter ellipseParam, double angleDegree)
        {
            double num = 0.0;
            double endDegrees = 360.0;
            ArgumentNullException.ThrowIfNull(ellipseParam);
            if (!ellipseParam.IsFullEllipse)
            {
                num = ellipseParam.StartAngleR * (180.0 / Math.PI);
                endDegrees = ellipseParam.EndAngleR * (180.0 / Math.PI);
            }
            if (endDegrees < num)
            {
                endDegrees += 360.0;
                if (angleDegree < num)
                {
                    angleDegree += 360.0;
                }
            }
            return num.LessOrEqualsInPrecision4(angleDegree) && angleDegree.LessOrEqualsInPrecision4(endDegrees);
        }

        public static bool IsPointInSideEllipse(EllipseParameter ellipseParam, UnitPoint pointToCheck)
        {
            ArgumentNullException.ThrowIfNull(ellipseParam);
            double num = LineHelper.LineAngle(ellipseParam.CenterPoint, pointToCheck);
            num -= ellipseParam.Angle;
            double angleR = num * (Math.PI / 180.0);
            UnitPoint pointOnEllipse = GetPointOnEllipse(ellipseParam, angleR);
            UnitPoint centerPoint = ellipseParam.CenterPoint;
            return (ellipseParam.IsFullEllipse || IsAngleOnEllipse(ellipseParam, num)) && PointHelper.Distance(centerPoint, pointToCheck).LessOrEqualsInPrecision4(PointHelper.Distance(centerPoint, pointOnEllipse));
        }

        public static List<UnitPoint>? GetTangentPoints(EllipseTool ellipse, UnitPoint firstUnitPoint)
        {
            ArgumentNullException.ThrowIfNull(ellipse);
            EllipseParameter ellipseParam = ellipse.EllipseParam;
            List<UnitPoint> focusPoints = GetFocusPoints(ellipseParam);
            UnitPoint secondUnitPoint = focusPoints.First();
            UnitPoint p = focusPoints.Last();
            double num = ellipseParam.XRadius.GreaterThanInP4(ellipseParam.YRadius) ? ellipseParam.XRadius : ellipseParam.YRadius;
            double r = 2.0 * num;
            CircleParameter fixedCircle = new(firstUnitPoint, PointHelper.Distance(firstUnitPoint, secondUnitPoint));
            CircleParameter movingCircle = new(p, r);
            UnitPoint p2 = UnitPoint.Empty;
            UnitPoint p3 = UnitPoint.Empty;
            if (IntersectionHelper.CircleCircleIntersection(fixedCircle, movingCircle, ref p2, ref p3) == 0)
            {
                return null;
            }
            LineParameter otherLineParameter = new(p, p2);
            LineParameter lineParameter = new(p, p3);
            List<UnitPoint> list = IntersectWithLine(ellipse, otherLineParameter, onEllipseOnly: true, isCloseShape: true);
            List<UnitPoint> unitPoints = IntersectWithLine(ellipse, lineParameter, onEllipseOnly: true, isCloseShape: true);
            List<UnitPoint> otherUnitPoints = [];
            if (list != null)
            {
                otherUnitPoints.AddRange([.. list.Distinct()]);
            }
            if (unitPoints != null)
            {
                otherUnitPoints.AddRange([.. unitPoints.Distinct()]);
            }
            _ = (otherUnitPoints?.RemoveAll(unitPoint => unitPoint == UnitPoint.Empty || unitPoint == UnitPoint.Null));
            return otherUnitPoints;
        }

        public static List<UnitPoint>? GetPerpendicularPoints(EllipseTool ellipse, UnitPoint origin)
        {
            ArgumentNullException.ThrowIfNull(ellipse);
            EllipseParameter ellipseParam = ellipse.EllipseParam;
            List<UnitPoint> focusPoints = GetFocusPoints(ellipseParam);
            UnitPoint p = focusPoints.First();
            UnitPoint p2 = focusPoints.Last();
            LineTool line = LineTool.GetLine(new LineParameter(origin, p));
            LineTool otherLine = LineTool.GetLine(new LineParameter(origin, p2));
            double angleBetweenLines = LineHelper.GetAngleBetweenLines(line, otherLine, origin);
            double num = angleBetweenLines / 2.0;
            double normalAngle = line.LineParam.Angle + num;
            if (!LineHelper.IsAngleInBetweenBasedOnDistance(normalAngle, line.LineParam.Angle, otherLine.LineParam.Angle))
            {
                normalAngle = line.LineParam.Angle - num;
            }
            UnitPoint p3 = HitUtil.LineEndpointFloating(origin, ConversionHelper.DegressToRadians(normalAngle), 1.0, roundToWhole: false);
            LineParameter lineParameter = new(origin, p3);
            List<UnitPoint> list = IntersectWithLine(ellipse, lineParameter, onEllipseOnly: true, isCloseShape: false);
            _ = (list?.RemoveAll(unitPoint => unitPoint == UnitPoint.Empty || unitPoint == UnitPoint.Null));
            return list;
        }

        private static List<UnitPoint> IntersectWithLine(EllipseTool ellipse, LineParameter lineParameter, bool onEllipseOnly, bool isCloseShape)
        {
            EllipseTool ellipseTool = (EllipseTool)ellipse.Clone();
            ellipseTool.RotateShape(0.0 - ellipseTool.EllipseParam.Angle, ellipseTool.EllipseParam.CenterPoint);
            LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
            lineTool.RotateShape(0.0 - ellipse.EllipseParam.Angle, ellipse.EllipseParam.CenterPoint);
            lineParameter = lineTool.LineParam;
            UnitPoint unitPoint = ellipseTool.EllipseParam.CenterPoint - new UnitPoint(ellipseTool.EllipseParam.XRadius, ellipseTool.EllipseParam.YRadius);
            RectangleF rectangleF = new(sizeF: new SizeF(ellipseTool.EllipseParam.XRadius * 2.0, ellipseTool.EllipseParam.YRadius * 2.0), pointF: new PointF(unitPoint.XWhole, unitPoint.YWhole));
            List<UnitPoint> list = IntersectRectangleEllipseWithLine(rectangleF, lineParameter.StartPoint, lineParameter.EndPoint, segmentOnly: false);
            if (onEllipseOnly || isCloseShape)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if ((onEllipseOnly && !IsPointOnEllipse(ellipseTool.EllipseParam, list[i])) || (isCloseShape && !LineHelper.IsPointInLine(lineParameter, list[i], CommonConstants.IntersectionTestTolerance)))
                    {
                        list.RemoveAt(i);
                        i--;
                    }
                }
            }
            if (list.Count > 0)
            {
                IEnumerable<UnitPoint> source = list.Select(firstUnitPoint => PointHelper.GetRotatedPoint(firstUnitPoint, ellipse.EllipseParam.CenterPoint, ellipse.EllipseParam.Angle));
                return [.. source];
            }
            return [];
        }

        private static IDrawObject ToFullShape(IDrawObject drawObject)
        {
            switch (drawObject)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        return CircleTool.GetCircle(new CircleParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius));
                    }
                case { ObjectType: CommonEnums.EShape.Arc2 }:
                case { ObjectType: CommonEnums.EShape.Arc3 }:
                    {
                        Arc3Tool arc3Tool = (Arc3Tool)drawObject;
                        return CircleTool.GetCircle(new CircleParameter(arc3Tool.Arc3Param.CenterPoint, arc3Tool.Arc3Param.Radius));
                    }
                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                    {
                        ArcTool arcTool = arc;
                        return CircleTool.GetCircle(new CircleParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius));
                    }
                default:
                    return drawObject;
                case { ObjectType: CommonEnums.EShape.Ellipse }:
                    {
                        EllipseTool ellipseTool = (EllipseTool)drawObject.Clone();
                        ellipseTool.EllipseParam.StartAngleR = 0.0;
                        ellipseTool.EllipseParam.EndAngleR = Math.PI * 2.0;
                        return ellipseTool;
                    }
            }
        }

        private static List<UnitPoint> IntersectRectangleEllipseWithLine(RectangleF rectangleF, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, bool segmentOnly)
        {
            if (rectangleF.Width != 0.0 && rectangleF.Height != 0.0 && (firstUnitPoint.X != secondUnitPoint.X || firstUnitPoint.Y != secondUnitPoint.Y))
            {
                if (rectangleF.Width < 0.0)
                {
                    rectangleF.X = rectangleF.Right;
                    rectangleF.Width = 0.0 - rectangleF.Width;
                }
                if (rectangleF.Height < 0.0)
                {
                    rectangleF.Y = rectangleF.Bottom;
                    rectangleF.Height = 0.0 - rectangleF.Height;
                }
                float num = Convert.ToSingle(rectangleF.Left + (rectangleF.Width / 2.0));
                float rectangleFY = Convert.ToSingle(rectangleF.Top + (rectangleF.Height / 2.0));
                rectangleF.X -= num;
                rectangleF.Y -= rectangleFY;
                firstUnitPoint.X -= num;
                firstUnitPoint.Y -= rectangleFY;
                secondUnitPoint.X -= num;
                secondUnitPoint.Y -= rectangleFY;
                float xRadius = Convert.ToSingle(rectangleF.Width / 2.0);
                float yRadius = Convert.ToSingle(rectangleF.Height / 2.0);
                float quadraticA = Convert.ToSingle(((secondUnitPoint.X - firstUnitPoint.X) * (secondUnitPoint.X - firstUnitPoint.X) / (double)xRadius / (double)xRadius) + ((secondUnitPoint.Y - firstUnitPoint.Y) * (secondUnitPoint.Y - firstUnitPoint.Y) / (double)yRadius / (double)yRadius));
                float quadraticB = Convert.ToSingle((2.0 * firstUnitPoint.X * (secondUnitPoint.X - firstUnitPoint.X) / (double)xRadius / (double)xRadius) + (2.0 * firstUnitPoint.Y * (secondUnitPoint.Y - firstUnitPoint.Y) / (double)yRadius / (double)yRadius));
                float quadraticC = Convert.ToSingle((firstUnitPoint.X * firstUnitPoint.X / (double)xRadius / (double)xRadius) + (firstUnitPoint.Y * firstUnitPoint.Y / (double)yRadius / (double)yRadius) - 1.0);
                List<float> list = [];
                float discriminant = (quadraticB * quadraticB) - (4f * quadraticA * quadraticC);
                if (discriminant == 0f)
                {
                    list.Add((0f - quadraticB) / 2f / quadraticA);
                }
                else if (discriminant > 0f)
                {
                    list.Add((float)(((double)(0f - quadraticB) + Math.Sqrt(discriminant)) / 2.0 / (double)quadraticA));
                    list.Add((float)(((double)(0f - quadraticB) - Math.Sqrt(discriminant)) / 2.0 / (double)quadraticA));
                }
                List<UnitPoint> unitPoints = [];
                {
                    foreach (float item in list)
                    {
                        float candidate = item;
                        if (!segmentOnly || (candidate >= 0f && candidate <= 1f))
                        {
                            float pointX = Convert.ToSingle(firstUnitPoint.X + ((secondUnitPoint.X - firstUnitPoint.X) * (double)candidate) + (double)num);
                            float pointY = Convert.ToSingle(firstUnitPoint.Y + ((secondUnitPoint.Y - firstUnitPoint.Y) * (double)candidate) + (double)rectangleFY);
                            unitPoints.Add(new UnitPoint(pointX, pointY));
                        }
                    }
                    return unitPoints;
                }
            }
            return [];
        }

        private static UnitPoint GetPointOnEllipse(EllipseParameter ellipseParam, double angleR)
        {
            return GetPointOnEllipseUsingLinearEqn(ellipseParam, angleR);
        }

        private static List<UnitPoint> GetFocusPoints(EllipseParameter ellipseParameter)
        {
            double num = ellipseParameter.XRadius;
            double yRadius = ellipseParameter.YRadius;
            if (num.LessThanInP4(yRadius))
            {
                num = ellipseParameter.YRadius;
                yRadius = ellipseParameter.XRadius;
            }
            double length = Math.Sqrt(Math.Pow(num, 2.0) - Math.Pow(yRadius, 2.0));
            UnitPoint item = HitUtil.LineEndpointFloating(ellipseParameter.CenterPoint, ConversionHelper.DegressToRadians(ellipseParameter.Angle), length, roundToWhole: false);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(ellipseParameter.CenterPoint, ConversionHelper.DegressToRadians(ellipseParameter.Angle + 180.0), length, roundToWhole: false);
            List<UnitPoint> list = [item, unitPoint];
            return list;
        }

    }
}
