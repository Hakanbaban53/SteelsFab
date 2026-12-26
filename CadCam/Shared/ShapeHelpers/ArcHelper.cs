using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal partial class ArcHelper
    {
        public static bool IsPointInArc(UnitPoint firstUnitPoint, double radius, double startAngle, double endAngle, UnitPoint secondUnitPoint, double hitWidth)
        {
            if (CircleHelper.IsPointInCircle(firstUnitPoint, radius, secondUnitPoint, hitWidth))
            {
                bool result = false;
                if (startAngle >= 360.0)
                {
                    startAngle -= 360.0;
                }
                if (endAngle >= 360.0)
                {
                    endAngle -= 360.0;
                }
                double pointAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(firstUnitPoint, secondUnitPoint, 0.0));
                pointAngle = pointAngle.RoundToThreePrecision();
                if (startAngle > endAngle)
                {
                    if ((pointAngle + 0.009 >= startAngle && pointAngle - 0.009 <= 360.0) || (pointAngle + 0.009 >= 0.0 && pointAngle - 0.009 <= endAngle))
                    {
                        result = true;
                    }
                }
                else if (pointAngle + 0.009 >= startAngle && pointAngle - 0.009 <= endAngle)
                {
                    result = true;
                }
                return result;
            }
            return false;
        }

        public static bool IsPointInsideArcSegment(UnitPoint firstUnitPoint, double radius, double startAngle, double endAngle, UnitPoint secondUnitPoint)
        {
            if (CircleHelper.IsPointInsideCircle(firstUnitPoint, radius, secondUnitPoint))
            {
                bool result = false;
                if (startAngle >= 360.0)
                {
                    startAngle -= 360.0;
                }
                if (endAngle >= 360.0)
                {
                    endAngle -= 360.0;
                }
                double pointAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(firstUnitPoint, secondUnitPoint, 0.0));
                pointAngle = pointAngle.RoundToThreePrecision();
                if (startAngle > endAngle)
                {
                    if ((pointAngle + 0.009 >= startAngle && pointAngle - 0.009 <= 360.0) || (pointAngle + 0.009 >= 0.0 && pointAngle - 0.009 <= endAngle))
                    {
                        result = true;
                    }
                }
                else if (pointAngle + 0.009 >= startAngle && pointAngle - 0.009 <= endAngle)
                {
                    result = true;
                }
                return result;
            }
            return false;
        }

        public static bool IsPointInCurve(UnitPoint firstUnitPoint, double radius, double startAngle, double endAngle, UnitPoint secondUnitPoint, double arrangeTolerance, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            if (CircleHelper.IsPointInCircle(firstUnitPoint, radius, secondUnitPoint, arrangeTolerance))
            {
                bool result = false;
                if (startAngle >= 360.0)
                {
                    startAngle -= 360.0;
                }
                if (endAngle >= 360.0)
                {
                    endAngle -= 360.0;
                }
                double num = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(firstUnitPoint, secondUnitPoint, 0.0));
                if (startAngle > endAngle)
                {
                    switch (eArc3PDirection0)
                    {
                        case CommonEnums.EArc3PDirection.kCW:
                            if (num <= startAngle && num >= endAngle)
                            {
                                result = true;
                            }
                            break;
                        case CommonEnums.EArc3PDirection.kCCW:
                            if ((num >= startAngle && num <= 360.0) || (num >= 0.0 && num <= endAngle))
                            {
                                result = true;
                            }
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    switch (eArc3PDirection0)
                    {
                        case CommonEnums.EArc3PDirection.kCW:
                            if ((num >= endAngle && num <= 360.0) || (num >= 0.0 && num <= startAngle))
                            {
                                result = true;
                            }
                            break;
                        case CommonEnums.EArc3PDirection.kCCW:
                            if (num >= startAngle && num <= endAngle)
                            {
                                result = true;
                            }
                            break;
                        default:
                            break;
                    }
                }
                return result;
            }
            return false;
        }

        public static bool IsPointInCurve(ref double firstXWhole, ref double firstYWhole, ref double radius, ref double startAngle, ref double endAngle, ref UnitPoint unitPoint, double sweepAngle, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            if (CircleHelper.IsPointInCircle(ref firstXWhole, ref firstYWhole, ref radius, ref unitPoint, sweepAngle))
            {
                bool result = false;
                if (startAngle >= 360.0)
                {
                    startAngle -= 360.0;
                }
                if (endAngle >= 360.0)
                {
                    endAngle -= 360.0;
                }
                double xWhole = unitPoint.XWhole;
                double yWhole = unitPoint.YWhole;
                double num = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(firstXWhole, firstYWhole, xWhole, yWhole, 0.0));
                if (startAngle > endAngle)
                {
                    switch (eArc3PDirection0)
                    {
                        case CommonEnums.EArc3PDirection.kCW:
                            if (num <= startAngle && num >= endAngle)
                            {
                                result = true;
                            }
                            break;
                        case CommonEnums.EArc3PDirection.kCCW:
                            if ((num >= startAngle && num <= 360.0) || (num >= 0.0 && num <= endAngle))
                            {
                                result = true;
                            }
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    switch (eArc3PDirection0)
                    {
                        case CommonEnums.EArc3PDirection.kCW:
                            if ((num >= endAngle && num <= 360.0) || (num >= 0.0 && num <= startAngle))
                            {
                                result = true;
                            }
                            break;
                        case CommonEnums.EArc3PDirection.kCCW:
                            if (num >= startAngle && num <= endAngle)
                            {
                                result = true;
                            }
                            break;
                        default:
                            break;
                    }
                }
                return result;
            }
            return false;
        }

        public static bool IsPointOnArc(ArcParameter? arc, UnitPoint point, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(arc);
            double centerDistance = PointHelper.Distance(arc.CenterPoint, point);
            if (Math.Abs(arc.Radius.RoundToThreePrecision() - centerDistance.RoundToThreePrecision()) > tolerance)
            {
                return false;
            }
            tolerance = GetArcSweepAngle(arc.Radius, tolerance);
            double angle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(arc.CenterPoint, point, 0.0)).RoundToSmallPrecision();
            return IsAngleOnArc(arc, angle, tolerance);
        }

        public static bool IsAngleOnArc(ArcParameter arc, double angle, double tolerance)
        {
            angle = angle.RoundToSmallPrecision() % 360.0;
            ArgumentNullException.ThrowIfNull(arc);
            double num = arc.StartAngle % 360.0;
            double normalizedEndAngle = arc.EndAngle % 360.0;
            return num > normalizedEndAngle
                ? (angle.GreaterOrEqualsInPrecision(num, tolerance) && angle.LessOrEqualsInPrecision(360.0, tolerance)) || (angle.GreaterOrEqualsInPrecision(0.0, tolerance) && angle.LessOrEqualsInPrecision(normalizedEndAngle, tolerance))
                : angle.GreaterOrEqualsInPrecision(num, tolerance) && angle.LessOrEqualsInPrecision(normalizedEndAngle, tolerance);
        }

        public static bool IsAngleOnCurve(CurveTool curve, double angle, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(curve);
            ArcTool arcTool = ConvertCurveToArc((CurveTool)curve.Clone());
            return IsAngleOnArc(arcTool.ArcParam, angle, tolerance);
        }

        public static bool IsPointOnArc(ArcParameter? first, UnitPoint iP1)
        {
            ArgumentNullException.ThrowIfNull(first);
            double centerDistance = PointHelper.Distance(first.CenterPoint, iP1);
            if (first.Radius.RoundToThreePrecision() != centerDistance.RoundToThreePrecision())
            {
                return false;
            }
            double pointAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(first.CenterPoint, iP1, 0.0));
            double startAngle = first.StartAngle;
            double endAngle = first.EndAngle;
            return endAngle > 360.0
                ? (pointAngle.GreaterOrEqualsInPrecision4(startAngle) && pointAngle.LessOrEqualsInPrecision4(360.0)) || (pointAngle.GreaterOrEqualsInPrecision4(0.0) && pointAngle.LessOrEqualsInPrecision4(endAngle - 360.0))
                : pointAngle.GreaterOrEqualsInPrecision4(startAngle) && pointAngle.LessOrEqualsInPrecision4(endAngle);
        }

        public static bool IsPointOnCurve(CurveParameter? first, UnitPoint iP1)
        {
            ArgumentNullException.ThrowIfNull(first);
            double centerDistance = PointHelper.Distance(first.CenterPoint, iP1);
            if (first.Radius.RoundToThreePrecision() != centerDistance.RoundToThreePrecision())
            {
                return false;
            }
            double pointAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(first.CenterPoint, iP1, 0.0));
            double num = first.StartAngle % 360.0;
            double normalizedEndAngle = first.EndAngle % 360.0;
            return first.Direction == CommonEnums.EArc3PDirection.kCCW
                ? num > normalizedEndAngle
                    ? (pointAngle.GreaterOrEqualsInPrecision4(num) && pointAngle.LessOrEqualsInPrecision4(360.0)) || (pointAngle.GreaterOrEqualsInPrecision4(0.0) && pointAngle.LessOrEqualsInPrecision4(normalizedEndAngle))
                    : pointAngle.GreaterOrEqualsInPrecision4(num) && pointAngle.LessOrEqualsInPrecision4(normalizedEndAngle)
                : first.Direction == CommonEnums.EArc3PDirection.kCW && (num > normalizedEndAngle
                    ? pointAngle.LessOrEqualsInPrecision4(num) && pointAngle.GreaterOrEqualsInPrecision4(normalizedEndAngle)
                    : (pointAngle.GreaterOrEqualsInPrecision4(normalizedEndAngle) && pointAngle.LessOrEqualsInPrecision4(360.0)) || (pointAngle.GreaterOrEqualsInPrecision4(0.0) && pointAngle.LessOrEqualsInPrecision4(num)));
        }

        public static bool IsPointOnCurve(CurveParameter? first, UnitPoint iP1, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(first);
            double centerDistance = PointHelper.Distance(first.CenterPoint, iP1);
            if (Math.Abs(first.Radius.RoundToThreePrecision() - centerDistance.RoundToThreePrecision()) > tolerance)
            {
                return false;
            }
            tolerance = GetArcSweepAngle(first.Radius, tolerance);
            double pointAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(first.CenterPoint, iP1, 0.0));
            double num = first.StartAngle % 360.0;
            double normalizedEndAngle = first.EndAngle % 360.0;
            return first.Direction == CommonEnums.EArc3PDirection.kCCW
                ? num > normalizedEndAngle
                    ? (pointAngle.GreaterOrEqualsInPrecision(num, tolerance) && pointAngle.LessOrEqualsInPrecision(360.0, tolerance)) || (pointAngle.GreaterOrEqualsInPrecision(0.0, tolerance) && pointAngle.LessOrEqualsInPrecision(normalizedEndAngle, tolerance))
                    : pointAngle.GreaterOrEqualsInPrecision(num, tolerance) && pointAngle.LessOrEqualsInPrecision(normalizedEndAngle, tolerance)
                : first.Direction == CommonEnums.EArc3PDirection.kCW && (num > normalizedEndAngle
                    ? pointAngle.LessOrEqualsInPrecision(num, tolerance) && pointAngle.GreaterOrEqualsInPrecision(normalizedEndAngle, tolerance)
                    : (pointAngle.GreaterOrEqualsInPrecision(normalizedEndAngle, tolerance) && pointAngle.LessOrEqualsInPrecision(360.0, tolerance)) || (pointAngle.GreaterOrEqualsInPrecision(0.0, tolerance) && pointAngle.LessOrEqualsInPrecision(num, tolerance)));
        }

        public static bool IsPointOnCurve(CurveParameter first, UnitPoint iP1, MidpointRounding midpointRounding)
        {
            ArgumentNullException.ThrowIfNull(first);
            double centerDistance = PointHelper.Distance(first.CenterPoint, iP1).RoundToThreePrecision();
            if (first.Radius.RoundUsingMidpointRounding(midpointRounding) != centerDistance.RoundUsingMidpointRounding(midpointRounding))
            {
                return false;
            }
            double pointAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(first.CenterPoint, iP1, 0.0));
            double num = first.StartAngle % 360.0;
            double normalizedEndAngle = first.EndAngle % 360.0;
            return first.Direction == CommonEnums.EArc3PDirection.kCCW
                ? num > normalizedEndAngle
                    ? (pointAngle.GreaterOrEqualsInPrecision4(num) && pointAngle.LessOrEqualsInPrecision4(360.0)) || (pointAngle.GreaterOrEqualsInPrecision4(0.0) && pointAngle.LessOrEqualsInPrecision4(normalizedEndAngle))
                    : pointAngle.GreaterOrEqualsInPrecision4(num) && pointAngle.LessOrEqualsInPrecision4(normalizedEndAngle)
                : first.Direction == CommonEnums.EArc3PDirection.kCW && (num > normalizedEndAngle
                    ? pointAngle.LessOrEqualsInPrecision4(num) && pointAngle.GreaterOrEqualsInPrecision4(normalizedEndAngle)
                    : (pointAngle.GreaterOrEqualsInPrecision4(normalizedEndAngle) && pointAngle.LessOrEqualsInPrecision4(360.0)) || (pointAngle.GreaterOrEqualsInPrecision4(0.0) && pointAngle.LessOrEqualsInPrecision4(num)));
        }

        public static double GetArcLenght(ArcParameter arcParameter)
        {
            ArgumentNullException.ThrowIfNull(arcParameter);
            return Math.PI * 2.0 * arcParameter.Radius * Math.Abs(arcParameter.SweepAngle) / 360.0;
        }

        public static double GetCurveLenght(CurveParameter? curveParameter)
        {
            ArgumentNullException.ThrowIfNull(curveParameter);
            return Math.PI * 2.0 * curveParameter.Radius * Math.Abs(curveParameter.SweepAngle) / 360.0;
        }

        public static double GetCurveLenght(double radius, double sweepAngle)
        {
            return Math.PI * 2.0 * radius * sweepAngle / 360.0;
        }

        public static double GetArcSweepAngle(double radius, double arcLength)
        {
            return arcLength * 360.0 / (Math.PI * 2.0 * radius);
        }

        public static void ConnectCurvesToIntersectPoint(CurveParameter curvePara1, CurveParameter curvePara2, UnitPoint ip)
        {
            ArgumentNullException.ThrowIfNull(curvePara1);
            double num = Math.Abs(GetCurveLenght(new CurveParameter(curvePara1.CenterPoint, curvePara1.Radius, curvePara1.StartPoint, ip, curvePara1.Direction)));
            double absoluteCurveLenght = Math.Abs(GetCurveLenght(new CurveParameter(curvePara1.CenterPoint, curvePara1.Radius, ip, curvePara1.EndPoint, curvePara1.Direction)));
            ArgumentNullException.ThrowIfNull(curvePara2);
            double firstLength = Math.Abs(GetCurveLenght(new CurveParameter(curvePara2.CenterPoint, curvePara2.Radius, curvePara2.StartPoint, ip, curvePara2.Direction)));
            double secondLength = Math.Abs(GetCurveLenght(new CurveParameter(curvePara2.CenterPoint, curvePara2.Radius, ip, curvePara2.EndPoint, curvePara2.Direction)));
            if (num < absoluteCurveLenght)
            {
                curvePara1.StartPoint = ip;
            }
            else
            {
                curvePara1.EndPoint = ip;
            }
            if (firstLength < secondLength)
            {
                curvePara2.StartPoint = ip;
            }
            else
            {
                curvePara2.EndPoint = ip;
            }
        }

        public static ArcParameter GetArcParameter(UnitPoint center, double radius, UnitPoint startPoint, UnitPoint endPoint)
        {
            double sAngle = LineHelper.LineAngle(center, startPoint);
            double eAngle = LineHelper.LineAngle(center, endPoint);
            return new ArcParameter(center, radius, sAngle, eAngle);
        }

        public static ArcTool GetArc(UnitPoint center, double radius, UnitPoint startPoint, UnitPoint endPoint)
        {
            return ArcTool.GetArc(GetArcParameter(center, radius, startPoint, endPoint));
        }

        public static CurveTool ConvertArcToCurve(ArcTool? arcTool0)
        {
            ArgumentNullException.ThrowIfNull(arcTool0);
            CurveTool curveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool0.ArcParam.CenterPoint, arcTool0.ArcParam.Radius, arcTool0.ArcParam.StartPoint, arcTool0.ArcParam.EndPoint, arcTool0.ArcParam.Direction));
            ShapeHelper.AssignExistingFamilyId(arcTool0, curveTool);
            curveTool.SetProperties(arcTool0);
            curveTool.CurveParam.SpExtendedDistance = arcTool0.ArcParam.SpExtendedDistance;
            curveTool.CurveParam.EpExtendedDistance = arcTool0.ArcParam.EpExtendedDistance;
            curveTool.BevelObjects = arcTool0.BevelObjects;
            curveTool.LoopId = arcTool0.LoopId;
            curveTool.ObjectIndex = arcTool0.ObjectIndex;
            return curveTool;
        }

        public static CurveTool ConvertArcToCurve(ArcTool arcTool0, bool keepId)
        {
            if (!keepId)
            {
                return ConvertArcToCurve(arcTool0);
            }
            CurveTool curveTool = ConvertArcToCurve(arcTool0);
            ShapeHelper.AssignExistingObjectId(arcTool0, curveTool);
            return curveTool;
        }

        public static CurveTool ConvertArc3ToCurve(Arc3Tool arc3Tool0, bool keepId)
        {
            ArgumentNullException.ThrowIfNull(arc3Tool0);
            ArcTool arc = ArcTool.GetArc(arc3Tool0.Arc3Param.GetArcParameter());
            if (!keepId)
            {
                return ConvertArcToCurve(arc);
            }
            ShapeHelper.AssignExistingObjectId(arc3Tool0, arc);
            CurveTool curveTool = ConvertArcToCurve(arc);
            ShapeHelper.AssignExistingObjectId(arc, curveTool);
            return curveTool;
        }

        public static CircleTool? ConvertArcToCircle(ArcTool? arcTool0)
        {
            ArgumentNullException.ThrowIfNull(arcTool0);
            if (!arcTool0.ArcParam.StartPoint.EqualsInPrecision4(arcTool0.ArcParam.EndPoint) && !(arcTool0.ArcParam.SweepAngle % 360.0).EqualsInPrecision(360.0, 0.1))
            {
                return null;
            }
            CircleTool circleTool = (CircleTool)ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(arcTool0.ArcParam.CenterPoint, arcTool0.ArcParam.Radius));
            ShapeHelper.AssignExistingFamilyId(arcTool0, circleTool);
            circleTool.SetProperties(arcTool0);
            circleTool.BevelObjects = arcTool0.BevelObjects;
            return circleTool;
        }

        public static ArcTool ConvertCurveToArc(CurveTool curve, bool keepId)
        {
            if (!keepId)
            {
                return ConvertCurveToArc(curve);
            }
            ArcTool arcTool = ConvertCurveToArc(curve);
            ShapeHelper.AssignExistingObjectId(curve, arcTool);
            return arcTool;
        }

        public static ArcTool ConvertCurveToArc(CurveTool curve)
        {
            ArgumentNullException.ThrowIfNull(curve);
            CurveParameter curveParameter = (CurveParameter)curve.ShapeParam;
            if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                curveParameter.ChangeParameterOrder();
            }
            ArcTool arcTool = (ArcTool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartPoint, curveParameter.EndPoint, curveParameter.Direction)
            {
                IsGenerated = curveParameter.IsGenerated,
                IsConvertedToNormal = curveParameter.IsConvertedToNormal,
                IsLastCut = curveParameter.IsLastCut
            });
            ShapeHelper.AssignExistingFamilyId(curve, arcTool);
            arcTool.SetProperties(curve);
            arcTool.ArcParam.SpExtendedDistance = curve.CurveParam.SpExtendedDistance;
            arcTool.ArcParam.EpExtendedDistance = curve.CurveParam.EpExtendedDistance;
            arcTool.BevelObjects = curve.BevelObjects;
            arcTool.LoopId = curve.LoopId;
            arcTool.ObjectIndex = curve.ObjectIndex;
            return arcTool;
        }

        public static bool IsCurveCenterPointInsideShape(CloseShapeTool? closeShape, CurveTool? curve, double tolerance = -1.0)
        {
            if (closeShape != null && curve != null)
            {
                double curveBisectorAngle = curve.CurveParam.GetCurveBisectorAngle();
                double num = curve.CurveParam.Radius + CommonConstants.MMScan;
                if (tolerance != -1.0)
                {
                    num += tolerance;
                }
                UnitPoint unitPoint = CircleHelper.PointOnCircle(curve.CurveParam.CenterPoint, num, curveBisectorAngle, isDegrees: true);
                return !closeShape.IsPointInside(unitPoint);
            }
            return false;
        }

        public static bool IsConvexArc(ArcTool? arcTool0, CloseShapeTool? closeShape)
        {
            return arcTool0 != null && closeShape != null && !IsArcCenterPointInsideShape(closeShape, arcTool0);
        }

        public static bool IsConvexCurve(CurveTool? curve, CloseShapeTool? closeShape)
        {
            return curve != null && closeShape != null && !IsCurveCenterPointInsideShape(closeShape, curve);
        }

        public static bool IsArcCenterPointInsideShape(CloseShapeTool? closeShape, ArcTool? arcTool0, double tolerance = -1.0)
        {
            if (closeShape != null && arcTool0 != null)
            {
                double arcBisectorAngle = arcTool0.ArcParam.GetArcBisectorAngle();
                double num = arcTool0.ArcParam.Radius + CommonConstants.MMScan;
                if (tolerance != -1.0)
                {
                    num += tolerance;
                }
                UnitPoint unitPoint = CircleHelper.PointOnCircle(arcTool0.ArcParam.CenterPoint, num, arcBisectorAngle, isDegrees: true);
                return !closeShape.IsPointInside(unitPoint);
            }
            return false;
        }

        public static UnitPoint[] GetPolylinePoints(CurveTool curveTool0, int samplePoints)
        {
            ArgumentNullException.ThrowIfNull(curveTool0);
            CurveParameter curve = curveTool0.CurveParam;
            return SampleCurve(curve.CenterPoint, curve.Radius, curve.StartPoint, curve.EndPoint,
                curve.StartAngle, curve.EndAngle, curve.SweepAngle, curve.Direction == CommonEnums.EArc3PDirection.kCW, samplePoints);
        }

        [return: NotNullIfNotNull(nameof(arcTool0))]
        public static IReadOnlyList<ArcTool>? BreakArcAtBisectionalAngle(ArcTool? arcTool0)
        {
            if (arcTool0 == null)
            {
                return null;
            }
            double num = arcTool0.ArcParam.StartAngle + (arcTool0.ArcParam.SweepAngle / 2.0);
            ArcParameter arcParameter = new(arcTool0.ArcParam.CenterPoint, arcTool0.ArcParam.Radius, arcTool0.ArcParam.StartAngle, num)
            {
                Bevel = BevelShapeHelper.CloneBevelParameters(arcTool0.ArcParam.Bevel),
                Direction = arcTool0.ArcParam.Direction,
                IsLastCut = arcTool0.ArcParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = arcTool0.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            ArcTool arc = ArcTool.GetArc(arcParameter);
            ArcParameter arcParameter2 = new(arcTool0.ArcParam.CenterPoint, arcTool0.ArcParam.Radius, num, arcTool0.ArcParam.EndAngle)
            {
                Bevel = BevelShapeHelper.CloneBevelParameters(arcTool0.ArcParam.Bevel),
                Direction = arcTool0.ArcParam.Direction,
                IsLastCut = arcTool0.ArcParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = arcTool0.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            ArcTool arc2 = ArcTool.GetArc(arcParameter2);
            ShapeHelper.CopyFamilyId(arcTool0, arc);
            ShapeHelper.CopyFamilyId(arcTool0, arc2);
            List<ArcTool> list = [arc, arc2];
            return list;
        }

        public static List<CurveTool>? BreakCurveAtBisectionalAngle(CurveTool? curveTool0)
        {
            if (curveTool0 == null)
            {
                return null;
            }
            double num = curveTool0.CurveParam.StartAngle + (curveTool0.CurveParam.SweepAngle / 2.0);
            CurveParameter curveParameter = new(curveTool0.CurveParam.CenterPoint, curveTool0.CurveParam.Radius, curveTool0.CurveParam.StartAngle, num)
            {
                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool0.CurveParam.Bevel),
                Direction = curveTool0.CurveParam.Direction,
                IsLastCut = curveTool0.CurveParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = curveTool0.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            CurveTool curve = CurveTool.GetCurve(curveParameter);
            CurveParameter otherCurveParameter = new(curveTool0.CurveParam.CenterPoint, curveTool0.CurveParam.Radius, num, curveTool0.CurveParam.EndAngle)
            {
                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool0.CurveParam.Bevel),
                Direction = curveTool0.CurveParam.Direction,
                IsLastCut = curveTool0.CurveParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = curveTool0.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            CurveTool curve2 = CurveTool.GetCurve(otherCurveParameter);
            ShapeHelper.CopyFamilyId(curveTool0, curve);
            ShapeHelper.CopyFamilyId(curveTool0, curve2);
            List<CurveTool> list = [curve, curve2];
            return list;
        }

        public static bool IsArcBecomeCircle(ArcTool arcTool0, double tolerance = 0.01)
        {
            ArgumentNullException.ThrowIfNull(arcTool0);
            return arcTool0.ArcParam.StartPoint.EqualsInPrecision(arcTool0.ArcParam.EndPoint, tolerance) && (Math.Abs(arcTool0.ArcParam.SweepAngle) % 360.0).EqualsInPrecision(360.0, 0.1);
        }

        public static bool IsCurveBecomeCircle(CurveTool curve, double tolerance = 0.01)
        {
            ArgumentNullException.ThrowIfNull(curve);
            return curve.CurveParam.StartPoint.EqualsInPrecision(curve.CurveParam.EndPoint, tolerance) && (Math.Abs(curve.CurveParam.SweepAngle) % 360.0).EqualsInPrecision(360.0, 0.1);
        }

        public static LineTool GetTangentLineAtBisectorAngle(CurveTool curve)
        {
            ArgumentNullException.ThrowIfNull(curve);
            double length = Math.Abs(PointHelper.Distance(curve.CurveParam.StartPoint, curve.CurveParam.EndPoint)) / 2.0;
            UnitPoint arcCenter = curve.CurveParam.ArcCenter;
            double curveBisectorAngle = curve.CurveParam.GetCurveBisectorAngle();
            UnitPoint p = HitUtil.LineEndpointFloating(arcCenter, ConversionHelper.DegressToRadians(curveBisectorAngle + 90.0), length, roundToWhole: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(arcCenter, ConversionHelper.DegressToRadians(curveBisectorAngle - 90.0), length, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, p2));
            LineTool line2 = LineTool.GetLine(new LineParameter(curve.CurveParam.StartPoint, curve.CurveParam.EndPoint));
            ShapeHelper.OrderShape(line2, line);
            return line;
        }

        public static LineTool GetTangentLineAtGivenAngle(CurveTool curve, double angle, double lineLength)
        {
            double length = lineLength / 2.0;
            ArgumentNullException.ThrowIfNull(curve);
            UnitPoint start = CircleHelper.PointOnCircle(curve.CurveParam.CenterPoint, curve.CurveParam.Radius, angle, isDegrees: true);
            UnitPoint p = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(angle + 90.0), length, roundToWhole: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(angle - 90.0), length, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, p2));
            LineTool line2 = LineTool.GetLine(new LineParameter(curve.CurveParam.StartPoint, curve.CurveParam.EndPoint));
            ShapeHelper.OrderShape(line2, line);
            return line;
        }

        public static UnitPoint GetPointOnCurveAtAngle(CurveParameter? curveParam, double angle, double pointOnShapeTolerance = 0.0)
        {
            if (curveParam == null)
            {
                return UnitPoint.Empty;
            }
            UnitPoint unitPoint = CircleHelper.PointOnCircleAtAngle(curveParam.CenterPoint, curveParam.Radius, angle);
            return unitPoint.IsEmpty
                ? UnitPoint.Empty
                : IsPointOnCurve(curveParam, unitPoint, pointOnShapeTolerance) ? unitPoint : UnitPoint.Empty;
        }

        public static UnitPoint GetPointOnCurveAtAngle(CurveParameter? curveParam, double angle, MidpointRounding midpointRounding)
        {
            if (curveParam == null)
            {
                return UnitPoint.Empty;
            }
            UnitPoint unitPoint = CircleHelper.PointOnCircleAtAngle(curveParam.CenterPoint, curveParam.Radius, angle);
            return unitPoint.IsEmpty ? UnitPoint.Empty : IsPointOnCurve(curveParam, unitPoint, midpointRounding) ? unitPoint : UnitPoint.Empty;
        }

        public static UnitPoint GetCenterPointFrom3Points(UnitPoint first, UnitPoint second, UnitPoint third)
        {
            return GetCenterPointFrom3Points(first, second, third, CommonConstants.MMScan);
        }

        internal static Arc3Parameter ConvertArcParamToArc3Param(CommonEnums.EArc3Type type, ArcParameter param)
        {
            Arc3Parameter arc3Parameter = new(type, param.StartPoint, param.ArcCenter, param.EndPoint)
            {
                CenterPoint = param.CenterPoint,
                Radius = param.Radius,
                StartAngle = param.StartAngle,
                EndAngle = param.EndAngle
            };
            return arc3Parameter;
        }

    }
}
