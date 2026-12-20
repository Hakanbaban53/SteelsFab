using System;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public partial class ArcHelper
    {
        public static bool IsPointInArc(UnitPoint unitPoint_0, double double_0, double double_1, double double_2, UnitPoint unitPoint_1, double double_3)
        {
            if (CircleHelper.IsPointInCircle(unitPoint_0, double_0, unitPoint_1, double_3))
            {
                bool result = false;
                if (double_1 >= 360.0)
                {
                    double_1 -= 360.0;
                }
                if (double_2 >= 360.0)
                {
                    double_2 -= 360.0;
                }
                double double_4 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint_0, unitPoint_1, 0.0));
                double_4 = double_4.RoundToThreePrecision();
                if (double_1 > double_2)
                {
                    if ((double_4 + 0.009 >= double_1 && double_4 - 0.009 <= 360.0) || (double_4 + 0.009 >= 0.0 && double_4 - 0.009 <= double_2))
                    {
                        result = true;
                    }
                }
                else if (double_4 + 0.009 >= double_1 && double_4 - 0.009 <= double_2)
                {
                    result = true;
                }
                return result;
            }
            return false;
        }

        public static bool IsPointInsideArcSegment(UnitPoint unitPoint_0, double double_0, double double_1, double double_2, UnitPoint unitPoint_1)
        {
            if (CircleHelper.IsPointInsideCircle(unitPoint_0, double_0, unitPoint_1))
            {
                bool result = false;
                if (double_1 >= 360.0)
                {
                    double_1 -= 360.0;
                }
                if (double_2 >= 360.0)
                {
                    double_2 -= 360.0;
                }
                double double_3 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint_0, unitPoint_1, 0.0));
                double_3 = double_3.RoundToThreePrecision();
                if (double_1 > double_2)
                {
                    if ((double_3 + 0.009 >= double_1 && double_3 - 0.009 <= 360.0) || (double_3 + 0.009 >= 0.0 && double_3 - 0.009 <= double_2))
                    {
                        result = true;
                    }
                }
                else if (double_3 + 0.009 >= double_1 && double_3 - 0.009 <= double_2)
                {
                    result = true;
                }
                return result;
            }
            return false;
        }

        public static bool IsPointInCurve(UnitPoint unitPoint_0, double double_0, double double_1, double double_2, UnitPoint unitPoint_1, double double_3, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            if (CircleHelper.IsPointInCircle(unitPoint_0, double_0, unitPoint_1, double_3))
            {
                bool result = false;
                if (double_1 >= 360.0)
                {
                    double_1 -= 360.0;
                }
                if (double_2 >= 360.0)
                {
                    double_2 -= 360.0;
                }
                double num = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint_0, unitPoint_1, 0.0));
                if (double_1 > double_2)
                {
                    switch (eArc3PDirection_0)
                    {
                        case CommonEnums.eArc3PDirection.kCW:
                            if (num <= double_1 && num >= double_2)
                            {
                                result = true;
                            }
                            break;
                        case CommonEnums.eArc3PDirection.kCCW:
                            if ((num >= double_1 && num <= 360.0) || (num >= 0.0 && num <= double_2))
                            {
                                result = true;
                            }
                            break;
                    }
                }
                else
                {
                    switch (eArc3PDirection_0)
                    {
                        case CommonEnums.eArc3PDirection.kCW:
                            if ((num >= double_2 && num <= 360.0) || (num >= 0.0 && num <= double_1))
                            {
                                result = true;
                            }
                            break;
                        case CommonEnums.eArc3PDirection.kCCW:
                            if (num >= double_1 && num <= double_2)
                            {
                                result = true;
                            }
                            break;
                    }
                }
                return result;
            }
            return false;
        }

        public static bool IsPointInCurve(ref double double_0, ref double double_1, ref double double_2, ref double double_3, ref double double_4, ref UnitPoint unitPoint_0, double double_5, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            if (CircleHelper.IsPointInCircle(ref double_0, ref double_1, ref double_2, ref unitPoint_0, double_5))
            {
                bool result = false;
                if (double_3 >= 360.0)
                {
                    double_3 -= 360.0;
                }
                if (double_4 >= 360.0)
                {
                    double_4 -= 360.0;
                }
                double double_6 = unitPoint_0.XWhole;
                double double_7 = unitPoint_0.YWhole;
                double num = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(ref double_0, ref double_1, ref double_6, ref double_7, 0.0));
                if (double_3 > double_4)
                {
                    switch (eArc3PDirection_0)
                    {
                        case CommonEnums.eArc3PDirection.kCW:
                            if (num <= double_3 && num >= double_4)
                            {
                                result = true;
                            }
                            break;
                        case CommonEnums.eArc3PDirection.kCCW:
                            if ((num >= double_3 && num <= 360.0) || (num >= 0.0 && num <= double_4))
                            {
                                result = true;
                            }
                            break;
                    }
                }
                else
                {
                    switch (eArc3PDirection_0)
                    {
                        case CommonEnums.eArc3PDirection.kCW:
                            if ((num >= double_4 && num <= 360.0) || (num >= 0.0 && num <= double_3))
                            {
                                result = true;
                            }
                            break;
                        case CommonEnums.eArc3PDirection.kCCW:
                            if (num >= double_3 && num <= double_4)
                            {
                                result = true;
                            }
                            break;
                    }
                }
                return result;
            }
            return false;
        }

        public static bool IsPointOnArc(ArcParameter arc, UnitPoint point, double tolerance)
        {
            double double_ = PointHelper.Distance(arc.CenterPoint, point);
            if (Math.Abs(arc.Radius.RoundToThreePrecision() - double_.RoundToThreePrecision()) > tolerance)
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
            double num = arc.StartAngle % 360.0;
            double num2 = arc.EndAngle % 360.0;
            if (num > num2)
            {
                if (angle.GreaterOrEqualsInPrecision(num, tolerance) && angle.LessOrEqualsInPrecision(360.0, tolerance))
                {
                    return true;
                }
                return angle.GreaterOrEqualsInPrecision(0.0, tolerance) ? angle.LessOrEqualsInPrecision(num2, tolerance) : false;
            }
            return angle.GreaterOrEqualsInPrecision(num, tolerance) ? angle.LessOrEqualsInPrecision(num2, tolerance) : false;
        }

        public static bool IsAngleOnCurve(CurveTool curveTool_0, double double_0, double double_1)
        {
            ArcTool arcTool = ConvertCurveToArc(curveTool_0.Clone() as CurveTool);
            return IsAngleOnArc(arcTool.ArcParam, double_0, double_1);
        }

        public static bool IsPointOnArc(ArcParameter first, UnitPoint iP1)
        {
            double double_ = PointHelper.Distance(first.CenterPoint, iP1);
            if (first.Radius.RoundToThreePrecision() != double_.RoundToThreePrecision())
            {
                return false;
            }
            double double_2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(first.CenterPoint, iP1, 0.0));
            double startAngle = first.StartAngle;
            double endAngle = first.EndAngle;
            if (endAngle > 360.0)
            {
                if (double_2.GreaterOrEqualsInPrecision4(startAngle) && double_2.LessOrEqualsInPrecision4(360.0))
                {
                    return true;
                }
                return double_2.GreaterOrEqualsInPrecision4(0.0) ? double_2.LessOrEqualsInPrecision4(endAngle - 360.0) : false;
            }
            return double_2.GreaterOrEqualsInPrecision4(startAngle) ? double_2.LessOrEqualsInPrecision4(endAngle) : false;
        }

        public static bool IsPointOnCurve(CurveParameter first, UnitPoint iP1)
        {
            double double_ = PointHelper.Distance(first.CenterPoint, iP1);
            if (first.Radius.RoundToThreePrecision() != double_.RoundToThreePrecision())
            {
                return false;
            }
            double double_2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(first.CenterPoint, iP1, 0.0));
            double num = first.StartAngle % 360.0;
            double num2 = first.EndAngle % 360.0;
            if (first.Direction == CommonEnums.eArc3PDirection.kCCW)
            {
                if (num > num2)
                {
                    if (double_2.GreaterOrEqualsInPrecision4(num) && double_2.LessOrEqualsInPrecision4(360.0))
                    {
                        return true;
                    }
                    return double_2.GreaterOrEqualsInPrecision4(0.0) ? double_2.LessOrEqualsInPrecision4(num2) : false;
                }
                return double_2.GreaterOrEqualsInPrecision4(num) ? double_2.LessOrEqualsInPrecision4(num2) : false;
            }
            if (first.Direction == CommonEnums.eArc3PDirection.kCW)
            {
                if (num > num2)
                {
                    return double_2.LessOrEqualsInPrecision4(num) ? double_2.GreaterOrEqualsInPrecision4(num2) : false;
                }
                if (double_2.GreaterOrEqualsInPrecision4(num2) && double_2.LessOrEqualsInPrecision4(360.0))
                {
                    return true;
                }
                return double_2.GreaterOrEqualsInPrecision4(0.0) ? double_2.LessOrEqualsInPrecision4(num) : false;
            }
            return false;
        }

        public static bool IsPointOnCurve(CurveParameter first, UnitPoint iP1, double tolerance)
        {
            double double_ = PointHelper.Distance(first.CenterPoint, iP1);
            if (Math.Abs(first.Radius.RoundToThreePrecision() - double_.RoundToThreePrecision()) > tolerance)
            {
                return false;
            }
            tolerance = GetArcSweepAngle(first.Radius, tolerance);
            double double_2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(first.CenterPoint, iP1, 0.0));
            double num = first.StartAngle % 360.0;
            double num2 = first.EndAngle % 360.0;
            if (first.Direction == CommonEnums.eArc3PDirection.kCCW)
            {
                if (num > num2)
                {
                    if (double_2.GreaterOrEqualsInPrecision(num, tolerance) && double_2.LessOrEqualsInPrecision(360.0, tolerance))
                    {
                        return true;
                    }
                    return double_2.GreaterOrEqualsInPrecision(0.0, tolerance) ? double_2.LessOrEqualsInPrecision(num2, tolerance) : false;
                }
                return double_2.GreaterOrEqualsInPrecision(num, tolerance) ? double_2.LessOrEqualsInPrecision(num2, tolerance) : false;
            }
            if (first.Direction == CommonEnums.eArc3PDirection.kCW)
            {
                if (num > num2)
                {
                    return double_2.LessOrEqualsInPrecision(num, tolerance) ? double_2.GreaterOrEqualsInPrecision(num2, tolerance) : false;
                }
                if (double_2.GreaterOrEqualsInPrecision(num2, tolerance) && double_2.LessOrEqualsInPrecision(360.0, tolerance))
                {
                    return true;
                }
                return double_2.GreaterOrEqualsInPrecision(0.0, tolerance) ? double_2.LessOrEqualsInPrecision(num, tolerance) : false;
            }
            return false;
        }

        public static bool IsPointOnCurve(CurveParameter first, UnitPoint iP1, MidpointRounding midpointRounding)
        {
            double double_ = PointHelper.Distance(first.CenterPoint, iP1).RoundToThreePrecision();
            if (first.Radius.RoundUsingMidpointRounding(midpointRounding) != double_.RoundUsingMidpointRounding(midpointRounding))
            {
                return false;
            }
            double double_2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(first.CenterPoint, iP1, 0.0));
            double num = first.StartAngle % 360.0;
            double num2 = first.EndAngle % 360.0;
            if (first.Direction == CommonEnums.eArc3PDirection.kCCW)
            {
                if (num > num2)
                {
                    if (double_2.GreaterOrEqualsInPrecision4(num) && double_2.LessOrEqualsInPrecision4(360.0))
                    {
                        return true;
                    }
                    return double_2.GreaterOrEqualsInPrecision4(0.0) ? double_2.LessOrEqualsInPrecision4(num2) : false;
                }
                return double_2.GreaterOrEqualsInPrecision4(num) ? double_2.LessOrEqualsInPrecision4(num2) : false;
            }
            if (first.Direction == CommonEnums.eArc3PDirection.kCW)
            {
                if (num > num2)
                {
                    return double_2.LessOrEqualsInPrecision4(num) && double_2.GreaterOrEqualsInPrecision4(num2);
                }
                if (double_2.GreaterOrEqualsInPrecision4(num2) && double_2.LessOrEqualsInPrecision4(360.0))
                {
                    return true;
                }
                return double_2.GreaterOrEqualsInPrecision4(0.0) && double_2.LessOrEqualsInPrecision4(num);
            }
            return false;
        }

        public static double GetArcLenght(ArcParameter arcParameter)
        {
            return Math.PI * 2.0 * arcParameter.Radius * Math.Abs(arcParameter.SweepAngle) / 360.0;
        }

        public static double GetCurveLenght(CurveParameter curveParameter)
        {
            return Math.PI * 2.0 * curveParameter.Radius * Math.Abs(curveParameter.SweepAngle) / 360.0;
        }

        public static double GetCurveLenght(double double_0, double double_1)
        {
            return Math.PI * 2.0 * double_0 * double_1 / 360.0;
        }

        public static double GetArcSweepAngle(double double_0, double double_1)
        {
            return double_1 * 360.0 / (Math.PI * 2.0 * double_0);
        }

        public static void ConnectCurvesToIntersectPoint(CurveParameter curvePara1, CurveParameter curvePara2, UnitPoint ip)
        {
            double num = Math.Abs(GetCurveLenght(new CurveParameter(curvePara1.CenterPoint, curvePara1.Radius, curvePara1.StartPoint, ip, curvePara1.Direction)));
            double num2 = Math.Abs(GetCurveLenght(new CurveParameter(curvePara1.CenterPoint, curvePara1.Radius, ip, curvePara1.EndPoint, curvePara1.Direction)));
            double num3 = Math.Abs(GetCurveLenght(new CurveParameter(curvePara2.CenterPoint, curvePara2.Radius, curvePara2.StartPoint, ip, curvePara2.Direction)));
            double num4 = Math.Abs(GetCurveLenght(new CurveParameter(curvePara2.CenterPoint, curvePara2.Radius, ip, curvePara2.EndPoint, curvePara2.Direction)));
            if (num < num2)
            {
                curvePara1.StartPoint = ip;
            }
            else
            {
                curvePara1.EndPoint = ip;
            }
            if (num3 < num4)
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

        public static ArcTool GetArc(UnitPoint unitPoint_0, double double_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            return ArcTool.GetArc(GetArcParameter(unitPoint_0, double_0, unitPoint_1, unitPoint_2));
        }

        public static CurveTool ConvertArcToCurve(ArcTool arcTool_0)
        {
            CurveTool curveTool = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius, arcTool_0.ArcParam.StartPoint, arcTool_0.ArcParam.EndPoint, arcTool_0.ArcParam.Direction)) as CurveTool;
            ShapeHelper.AssignExistingFamilyId(arcTool_0, curveTool);
            curveTool.SetProperties(arcTool_0);
            curveTool.CurveParam.SpExtendedDistance = arcTool_0.ArcParam.SpExtendedDistance;
            curveTool.CurveParam.EpExtendedDistance = arcTool_0.ArcParam.EpExtendedDistance;
            curveTool.BevelObjects = arcTool_0.BevelObjects;
            curveTool.LoopId = arcTool_0.LoopId;
            curveTool.ObjectIndex = arcTool_0.ObjectIndex;
            return curveTool;
        }

        public static CurveTool ConvertArcToCurve(ArcTool arcTool_0, bool bool_0)
        {
            if (!bool_0)
            {
                return ConvertArcToCurve(arcTool_0);
            }
            CurveTool curveTool = ConvertArcToCurve(arcTool_0);
            ShapeHelper.AssignExistingObjectId(arcTool_0, curveTool);
            return curveTool;
        }

        public static CurveTool ConvertArc3ToCurve(Arc3Tool arc3Tool_0, bool bool_0)
        {
            ArcTool arc = ArcTool.GetArc(arc3Tool_0.Arc3Param.GetArcParameter());
            if (!bool_0)
            {
                return ConvertArcToCurve(arc);
            }
            ShapeHelper.AssignExistingObjectId(arc3Tool_0, arc);
            CurveTool curveTool = ConvertArcToCurve(arc);
            ShapeHelper.AssignExistingObjectId(arc, curveTool);
            return curveTool;
        }

        public static CircleTool ConvertArcToCircle(ArcTool arcTool_0)
        {
            if (!arcTool_0.ArcParam.StartPoint.EqualsInPrecision4(arcTool_0.ArcParam.EndPoint) && !(arcTool_0.ArcParam.SweepAngle % 360.0).EqualsInPrecision(360.0, 0.1))
            {
                return null;
            }
            CircleTool circleTool = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius)) as CircleTool;
            ShapeHelper.AssignExistingFamilyId(arcTool_0, circleTool);
            circleTool.SetProperties(arcTool_0);
            circleTool.BevelObjects = arcTool_0.BevelObjects;
            return circleTool;
        }

        public static ArcTool ConvertCurveToArc(CurveTool curveTool_0, bool bool_0)
        {
            if (!bool_0)
            {
                return ConvertCurveToArc(curveTool_0);
            }
            ArcTool arcTool = ConvertCurveToArc(curveTool_0);
            ShapeHelper.AssignExistingObjectId(curveTool_0, arcTool);
            return arcTool;
        }

        public static ArcTool ConvertCurveToArc(CurveTool curveTool_0)
        {
            CurveParameter curveParameter = (CurveParameter)curveTool_0.ShapeParam;
            if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
            {
                curveParameter.ChangeParameterOrder();
            }
            ArcTool arcTool = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartPoint, curveParameter.EndPoint, curveParameter.Direction)
            {
                IsGenerated = curveParameter.IsGenerated,
                IsConvertedToNormal = curveParameter.IsConvertedToNormal,
                IsLastCut = curveParameter.IsLastCut
            }) as ArcTool;
            ShapeHelper.AssignExistingFamilyId(curveTool_0, arcTool);
            arcTool.SetProperties(curveTool_0);
            arcTool.ArcParam.SpExtendedDistance = curveTool_0.CurveParam.SpExtendedDistance;
            arcTool.ArcParam.EpExtendedDistance = curveTool_0.CurveParam.EpExtendedDistance;
            arcTool.BevelObjects = curveTool_0.BevelObjects;
            arcTool.LoopId = curveTool_0.LoopId;
            arcTool.ObjectIndex = curveTool_0.ObjectIndex;
            return arcTool;
        }

        public static bool IsCurveCenterPointInsideShape(CloseShapeTool closeShapeTool_0, CurveTool curveTool_0, double double_0 = -1.0)
        {
            if (closeShapeTool_0 != null && curveTool_0 != null)
            {
                double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                double num = curveTool_0.CurveParam.Radius + CommonConstants.MMScan;
                if (double_0 != -1.0)
                {
                    num += double_0;
                }
                UnitPoint unitPoint_ = CircleHelper.PointOnCircle(curveTool_0.CurveParam.CenterPoint, num, curveBisectorAngle, bool_0: true);
                return !closeShapeTool_0.IsPointInside(unitPoint_);
            }
            return false;
        }

        public static bool IsConvexArc(ArcTool arcTool_0, CloseShapeTool closeShapeTool_0)
        {
            if (arcTool_0 != null && closeShapeTool_0 != null)
            {
                return !IsArcCenterPointInsideShape(closeShapeTool_0, arcTool_0);
            }
            return false;
        }

        public static bool IsConvexCurve(CurveTool curveTool_0, CloseShapeTool closeShapeTool_0)
        {
            if (curveTool_0 != null && closeShapeTool_0 != null)
            {
                return !IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0);
            }
            return false;
        }

        public static bool IsArcCenterPointInsideShape(CloseShapeTool closeShapeTool_0, ArcTool arcTool_0, double double_0 = -1.0)
        {
            if (closeShapeTool_0 != null && arcTool_0 != null)
            {
                double arcBisectorAngle = arcTool_0.ArcParam.GetArcBisectorAngle();
                double num = arcTool_0.ArcParam.Radius + CommonConstants.MMScan;
                if (double_0 != -1.0)
                {
                    num += double_0;
                }
                UnitPoint unitPoint_ = CircleHelper.PointOnCircle(arcTool_0.ArcParam.CenterPoint, num, arcBisectorAngle, bool_0: true);
                return !closeShapeTool_0.IsPointInside(unitPoint_);
            }
            return false;
        }

        public static UnitPoint[] GetPolylinePoints(CurveTool curveTool_0, int int_0)
        {
            CurveParameter curve = curveTool_0.CurveParam;
            return SampleCurve(curve.CenterPoint, curve.Radius, curve.StartPoint, curve.EndPoint,
                curve.StartAngle, curve.EndAngle, curve.SweepAngle, curve.Direction == CommonEnums.eArc3PDirection.kCW, int_0);
        }

        public static List<ArcTool> BreakArcAtBisectionalAngle(ArcTool arcTool_0)
        {
            if (arcTool_0 == null)
            {
                return null;
            }
            double num = arcTool_0.ArcParam.StartAngle + arcTool_0.ArcParam.SweepAngle / 2.0;
            ArcParameter arcParameter = new(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius, arcTool_0.ArcParam.StartAngle, num)
            {
                Bevel = BevelShapeHelper.CloneBevelParameters(arcTool_0.ArcParam.Bevel),
                Direction = arcTool_0.ArcParam.Direction,
                IsLastCut = arcTool_0.ArcParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = arcTool_0.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            ArcTool arc = ArcTool.GetArc(arcParameter);
            ArcParameter arcParameter2 = new(arcTool_0.ArcParam.CenterPoint, arcTool_0.ArcParam.Radius, num, arcTool_0.ArcParam.EndAngle)
            {
                Bevel = BevelShapeHelper.CloneBevelParameters(arcTool_0.ArcParam.Bevel),
                Direction = arcTool_0.ArcParam.Direction,
                IsLastCut = arcTool_0.ArcParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = arcTool_0.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            ArcTool arc2 = ArcTool.GetArc(arcParameter2);
            ShapeHelper.smethod_83(arcTool_0, arc);
            ShapeHelper.smethod_83(arcTool_0, arc2);
            List<ArcTool> list = [arc, arc2];
            return list;
        }

        public static List<CurveTool> BreakCurveAtBisectionalAngle(CurveTool curveTool_0)
        {
            if (curveTool_0 == null)
            {
                return null;
            }
            double num = curveTool_0.CurveParam.StartAngle + curveTool_0.CurveParam.SweepAngle / 2.0;
            CurveParameter curveParameter = new(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, curveTool_0.CurveParam.StartAngle, num)
            {
                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool_0.CurveParam.Bevel),
                Direction = curveTool_0.CurveParam.Direction,
                IsLastCut = curveTool_0.CurveParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = curveTool_0.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            CurveTool curve = CurveTool.GetCurve(curveParameter);
            CurveParameter curveParameter2 = new(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, num, curveTool_0.CurveParam.EndAngle)
            {
                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool_0.CurveParam.Bevel),
                Direction = curveTool_0.CurveParam.Direction,
                IsLastCut = curveTool_0.CurveParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = curveTool_0.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            CurveTool curve2 = CurveTool.GetCurve(curveParameter2);
            ShapeHelper.smethod_83(curveTool_0, curve);
            ShapeHelper.smethod_83(curveTool_0, curve2);
            List<CurveTool> list = [curve, curve2];
            return list;
        }

        public static bool IsArcBecomeCircle(ArcTool arcTool_0, double double_0 = 0.01)
        {
            return arcTool_0.ArcParam.StartPoint.EqualsInPrecision(arcTool_0.ArcParam.EndPoint, double_0) && (Math.Abs(arcTool_0.ArcParam.SweepAngle) % 360.0).EqualsInPrecision(360.0, 0.1);
        }

        public static bool IsCurveBecomeCircle(CurveTool curveTool_0, double double_0 = 0.01)
        {
            return curveTool_0.CurveParam.StartPoint.EqualsInPrecision(curveTool_0.CurveParam.EndPoint, double_0) && (Math.Abs(curveTool_0.CurveParam.SweepAngle) % 360.0).EqualsInPrecision(360.0, 0.1);
        }

        public static LineTool GetTangentLineAtBisectorAngle(CurveTool curveTool_0)
        {
            double double_ = Math.Abs(PointHelper.Distance(curveTool_0.CurveParam.StartPoint, curveTool_0.CurveParam.EndPoint)) / 2.0;
            UnitPoint arcCenter = curveTool_0.CurveParam.ArcCenter;
            double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
            UnitPoint p = HitUtil.LineEndpointFloating(arcCenter, ConversionHelper.DegressToRadians(curveBisectorAngle + 90.0), double_, bool_0: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(arcCenter, ConversionHelper.DegressToRadians(curveBisectorAngle - 90.0), double_, bool_0: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, p2));
            LineTool line2 = LineTool.GetLine(new LineParameter(curveTool_0.CurveParam.StartPoint, curveTool_0.CurveParam.EndPoint));
            ShapeHelper.OrderShape(line2, line);
            return line;
        }

        public static LineTool GetTangentLineAtGivenAngle(CurveTool curveTool_0, double double_0, double double_1)
        {
            double double_2 = double_1 / 2.0;
            UnitPoint unitPoint_ = CircleHelper.PointOnCircle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, double_0, bool_0: true);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(double_0 + 90.0), double_2, bool_0: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(double_0 - 90.0), double_2, bool_0: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, p2));
            LineTool line2 = LineTool.GetLine(new LineParameter(curveTool_0.CurveParam.StartPoint, curveTool_0.CurveParam.EndPoint));
            ShapeHelper.OrderShape(line2, line);
            return line;
        }

        public static UnitPoint GetPointOnCurveAtAngle(CurveParameter curveParam, double angle, double pointOnShapeTolerance = 0.0)
        {
            if (curveParam == null)
            {
                return UnitPoint.Empty;
            }
            UnitPoint unitPoint = CircleHelper.PointOnCircleAtAngle(curveParam.CenterPoint, curveParam.Radius, angle);
            if (unitPoint.IsEmpty)
            {
                return UnitPoint.Empty;
            }
            return IsPointOnCurve(curveParam, unitPoint, pointOnShapeTolerance) ? unitPoint : UnitPoint.Empty;
        }

        public static UnitPoint GetPointOnCurveAtAngle(CurveParameter curveParam, double angle, MidpointRounding midpointRounding)
        {
            if (curveParam == null)
            {
                return UnitPoint.Empty;
            }
            UnitPoint unitPoint = CircleHelper.PointOnCircleAtAngle(curveParam.CenterPoint, curveParam.Radius, angle);
            if (unitPoint.IsEmpty)
            {
                return UnitPoint.Empty;
            }
            return IsPointOnCurve(curveParam, unitPoint, midpointRounding) ? unitPoint : UnitPoint.Empty;
        }

        public static UnitPoint GetCenterPointFrom3Points(UnitPoint first, UnitPoint second, UnitPoint third)
        {
            return GetCenterPointFrom3Points(first, second, third, CommonConstants.MMScan);
        }

        internal static Arc3Parameter ConvertArcParamToArc3Param(CommonEnums.eArc3Type type, ArcParameter param)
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
