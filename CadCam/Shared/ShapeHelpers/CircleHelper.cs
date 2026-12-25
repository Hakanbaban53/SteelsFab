using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal partial class CircleHelper
    {

        public static bool CircleHitPoint(UnitPoint unitPoint0, double double0, UnitPoint unitPoint1)
        {
            double num = unitPoint0.X - double0;
            double num2 = unitPoint0.X + double0;
            if (!(unitPoint1.X < num) && unitPoint1.X <= num2)
            {
                double num3 = unitPoint0.Y - double0;
                double num4 = unitPoint0.Y + double0;
                return unitPoint1.Y >= num3 && unitPoint1.Y <= num4;
            }
            return false;
        }

        public static bool CircleHitPointFloating(UnitPoint unitPoint0, double double0, UnitPoint unitPoint1)
        {
            double num = unitPoint0.XWhole - double0;
            double num2 = unitPoint0.XWhole + double0;
            if (!(unitPoint1.XWhole < num) && unitPoint1.XWhole <= num2)
            {
                double num3 = unitPoint0.YWhole - double0;
                double num4 = unitPoint0.YWhole + double0;
                return unitPoint1.YWhole >= num3 && unitPoint1.YWhole <= num4;
            }
            return false;
        }

        public static bool CircleHitPointFloating(ref double double0, ref double double1, double double2, ref UnitPoint unitPoint0)
        {
            double num = double0 - double2;
            double num2 = double0 + double2;
            if (!(unitPoint0.XWhole < num) && unitPoint0.XWhole <= num2)
            {
                double num3 = double1 - double2;
                double num4 = double1 + double2;
                return unitPoint0.YWhole >= num3 && unitPoint0.YWhole <= num4;
            }
            return false;
        }

        public static bool CircleHitPointFloating(ref double double0, ref double double1, double double2, ref double double3, ref double double4)
        {
            double num = double0 - double2;
            double num2 = double0 + double2;
            if (!(double3 < num) && double3 <= num2)
            {
                double num3 = double1 - double2;
                double num4 = double1 + double2;
                return double4 >= num3 && double4 <= num4;
            }
            return false;
        }

        public static bool IsPointInCircle(ref double double0, ref double double1, ref double double2, ref UnitPoint unitPoint0, double double3)
        {
            double num = PointHelper.Distance(ref double0, ref double1, ref unitPoint0);
            return num >= double2 - double3 && num <= double2 + double3;
        }

        public static bool IsPointInCircle(UnitPoint unitPoint0, double double0, UnitPoint unitPoint1, double double1)
        {
            double num = PointHelper.Distance(unitPoint0, unitPoint1);
            return num >= double0 - double1 && num <= double0 + double1;
        }

        public static bool IsPointInsideCircle(UnitPoint unitPoint0, double double0, UnitPoint unitPoint1)
        {
            double num = PointHelper.Distance(unitPoint0, unitPoint1);
            return num < double0;
        }

        public static bool IsPointInsideCircle(CircleParameter circle, UnitPoint testPoint)
        {
            ArgumentNullException.ThrowIfNull(circle);
            return IsPointInsideCircle(circle.CenterPoint, circle.Radius, testPoint);
        }

        public static bool IsPointInsideCircle(CircleParameter circle, ref double testPointX, ref double testPointY)
        {
            ArgumentNullException.ThrowIfNull(circle);
            double num = PointHelper.Distance(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, testPointX, testPointY);
            return num < circle.Radius;
        }

        public static bool PointInPoint(UnitPoint unitPoint0, UnitPoint unitPoint1, double double0)
        {
            return !unitPoint0.IsEmpty && !unitPoint1.IsEmpty && unitPoint0.X >= unitPoint1.X - double0 && unitPoint0.X <= unitPoint1.X + double0 && unitPoint0.Y >= unitPoint1.Y - double0 && unitPoint0.Y <= unitPoint1.Y + double0;
        }

        public static UnitPoint NearestPointOnCircle(UnitPoint unitPoint0, double double0, UnitPoint unitPoint1, double double1)
        {
            double num = LineHelper.LineAngleR(unitPoint0, unitPoint1, ConversionHelper.DegressToRadians(double1));
            double num2 = Math.Cos(num) * double0;
            double num3 = Math.Sin(num) * double0;
            return new UnitPoint(unitPoint0.XWhole + num2, unitPoint0.YWhole + num3);
        }

        public static int CircleCirlceIntersects(double double0, double double1, double double2, double double3, double double4, double double5, ref double double6, ref double double7, ref double double8, ref double double9)
        {
            double0 = double0.RoundToSmallPrecision();
            double1 = double1.RoundToSmallPrecision();
            double2 = double2.RoundToSmallPrecision();
            double3 = double3.RoundToSmallPrecision();
            double4 = double4.RoundToSmallPrecision();
            double5 = double5.RoundToSmallPrecision();
            double num = double3 - double0;
            double num2 = double4 - double1;
            double num3 = Math.Sqrt(Math.Pow(num2, 2.0) + Math.Pow(num, 2.0));
            if (num3 == 0.0)
            {
                return double2 == double5 ? 2 : num3.RoundToThreePrecision() < Math.Abs(double2 - double5).RoundToThreePrecision() ? -1 : 0;
            }
            if (num3 > double2 + double5)
            {
                return 0;
            }
            if (num3 < Math.Abs(double2 - double5))
            {
                return -1;
            }
            double num4 = ((double2 * double2) - (double5 * double5) + (num3 * num3)) / (2.0 * num3);
            double num5 = double0 + (num * num4 / num3);
            double num6 = double1 + (num2 * num4 / num3);
            double num7 = Math.Sqrt(Math.Pow(double2, 2.0) - Math.Pow(num4, 2.0));
            double num8 = (0.0 - num2) * (num7 / num3);
            double num9 = num * (num7 / num3);
            double6 = num5 + num8;
            double8 = num5 - num8;
            double7 = num6 + num9;
            double9 = num6 - num9;
            return 1;
        }

        public static int CircleLineIntersects(double double0, double double1, double double2, double double3, double double4, double double5, double double6, ref double double7, ref double double8, ref double double9, ref double double10)
        {
            double num = double5 - double3;
            double num2 = double6 - double4;
            double num3 = double3 - double0;
            double num4 = double4 - double1;
            double num5 = (num * num) + (num2 * num2);
            double num6 = 2.0 * ((num * num3) + (num2 * num4));
            double num7 = (num3 * num3) + (num4 * num4) - (double2 * double2);
            double num8 = (num6 * num6) - (4.0 * num5 * num7);
            if ((num5 <= 0.0001) | (num8 < 0.0))
            {
                return 0;
            }
            if (num8 == 0.0)
            {
                double num9 = (0.0 - num6) / (2.0 * num5);
                double7 = double3 + (num9 * num);
                double8 = double4 + (num9 * num2);
                return 1;
            }
            double num10 = Math.Sqrt(num8);
            double num11 = 2.0 * num5;
            double num12 = (0.0 - num6 + num10) / num11;
            double7 = double3 + (num12 * num);
            double8 = double4 + (num12 * num2);
            double num13 = (0.0 - num6 - num10) / num11;
            if (num12 == num13)
            {
                return 1;
            }
            double9 = double3 + (num13 * num);
            double10 = double4 + (num13 * num2);
            return 2;
        }

        public static int FindLineCircleIntersections(double double0, double double1, double double2, double double3, double double4, double double5, double double6, ref double double7, ref double double8, ref double double9, ref double double10)
        {
            double num = double5 - double3;
            double num2 = double6 - double4;
            double num3 = (num * num) + (num2 * num2);
            double num4 = 2.0 * ((num * (double3 - double0)) + (num2 * (double4 - double1)));
            double num5 = ((double3 - double0) * (double3 - double0)) + ((double4 - double1) * (double4 - double1)) - (double2 * double2);
            double value = (num4 * num4) - (4.0 * num3 * num5);
            value = Math.Round(value, 6);
            if ((num3 <= 1E-07) | (value < 0.0))
            {
                return 0;
            }
            double num6;
            if (value == 0.0)
            {
                num6 = (0.0 - num4) / (2.0 * num3);
                double7 = double3 + (num6 * num);
                double8 = double4 + (num6 * num2);
                return 1;
            }
            num6 = (0.0 - num4 + Math.Sqrt(value)) / (2.0 * num3);
            double7 = double3 + (num6 * num);
            double8 = double4 + (num6 * num2);
            num6 = (0.0 - num4 - Math.Sqrt(value)) / (2.0 * num3);
            double9 = double3 + (num6 * num);
            double10 = double4 + (num6 * num2);
            return 2;
        }

        public static UnitPoint PointOnCircleAtAngle(UnitPoint unitPoint0, double double0, double double1)
        {
            double num = ConversionHelper.DegressToRadians(double1);
            return new UnitPoint
            {
                X = (Math.Cos(num) * double0) + unitPoint0.X,
                Y = (Math.Sin(num) * double0) + unitPoint0.Y
            };
        }

        public static IReadOnlyList<IDrawObject>? ConvertCircleToArcs(CircleTool? circleTool0, bool bool0, int int0)
        {
            if (circleTool0 != null && !(circleTool0.CircleParam.Radius <= 0.0) && int0 != 0)
            {
                List<IDrawObject> list = [];
                CommonEnums.EArc3PDirection eArc3PDirection_ = (!bool0) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                int num = 360 / int0;
                if (num <= 0)
                {
                    return null;
                }
                double num2 = 0.0;
                double double_ = num2 + num;
                UnitPoint a = PointOnCircle(circleTool0.CircleParam.CenterPoint, circleTool0.CircleParam.Radius, ConversionHelper.DegressToRadians(num2));
                for (int i = 0; i < int0; i++)
                {
                    UnitPoint unitPoint = PointOnCircle(circleTool0.CircleParam.CenterPoint, circleTool0.CircleParam.Radius, ConversionHelper.DegressToRadians(double_));
                    ArcParameter arcParameter = new(circleTool0.CircleParam.CenterPoint, circleTool0.CircleParam.Radius, a, unitPoint, CommonEnums.EArc3PDirection.kCCW)
                    {
                        Bevel = BevelShapeHelper.CloneBevelParameters(circleTool0.CircleParam.Bevel),
                        IsLastCut = circleTool0.CircleParam.IsLastCut,
                        CutEdgeNotCutEdgeInfo = circleTool0.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                    };
                    ArcTool arc = ArcTool.GetArc(arcParameter);
                    arc.BevelOperationMode = circleTool0.BevelOperationMode;
                    ShapeHelper.CopyFamilyId(circleTool0, arc);
                    list.Add(arc);
                    num2 += num;
                    double_ = num2 + num;
                    a = unitPoint;
                }
                return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection_);
            }
            return null;
        }

        public static List<IDrawObject>? ConvertCircleToCurves(CircleTool? circleTool0, bool bool0, int int0)
        {
            if (circleTool0 != null && !(circleTool0.CircleParam.Radius <= 0.0) && int0 != 0)
            {
                List<IDrawObject> list = [];
                CommonEnums.EArc3PDirection eArc3PDirection_ = (!bool0) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                int num = 360 / int0;
                if (num <= 0)
                {
                    return null;
                }
                double num2 = 0.0;
                double num3 = num2 + num;
                UnitPoint startPoint = PointOnCircle(circleTool0.CircleParam.CenterPoint, circleTool0.CircleParam.Radius, ConversionHelper.DegressToRadians(num2));
                for (int i = 0; i < int0; i++)
                {
                    UnitPoint unitPoint = PointOnCircle(circleTool0.CircleParam.CenterPoint, circleTool0.CircleParam.Radius, ConversionHelper.DegressToRadians(num3));
                    CurveParameter curveParameter = new(circleTool0.CircleParam.CenterPoint, circleTool0.CircleParam.Radius, startPoint, unitPoint, CommonEnums.EArc3PDirection.kCCW)
                    {
                        IsGenerated = circleTool0.CircleParam.IsGenerated,
                        Bevel = BevelShapeHelper.CloneBevelParameters(circleTool0.CircleParam.Bevel),
                        IsLastCut = circleTool0.CircleParam.IsLastCut,
                        CutEdgeNotCutEdgeInfo = circleTool0.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                    };
                    CurveTool curve = CurveTool.GetCurve(curveParameter);
                    curve.BevelOperationMode = circleTool0.BevelOperationMode;
                    ShapeHelper.CopyFamilyId(circleTool0, curve);
                    list.Add(curve);
                    num2 = (num2 + num) % 360.0;
                    num3 = (num3 + num) % 360.0;
                    startPoint = unitPoint;
                }
                return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection_);
            }
            return null;
        }

        public static List<IDrawObject>? ConvertCircleToCurves(CircleTool circleTool0, bool bool0, int int0, double double0)
        {
            if (circleTool0 != null && !(circleTool0.CircleParam.Radius <= 0.0) && int0 != 0)
            {
                List<IDrawObject> list = [];
                CommonEnums.EArc3PDirection eArc3PDirection_ = (!bool0) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                int num = 360 / int0;
                if (num <= 0)
                {
                    return null;
                }
                double num2 = double0;
                double num3 = num2 + num;
                UnitPoint startPoint = PointOnCircle(circleTool0.CircleParam.CenterPoint, circleTool0.CircleParam.Radius, ConversionHelper.DegressToRadians(num2));
                for (int i = 0; i < int0; i++)
                {
                    UnitPoint unitPoint = PointOnCircle(circleTool0.CircleParam.CenterPoint, circleTool0.CircleParam.Radius, ConversionHelper.DegressToRadians(num3));
                    CurveParameter curveParameter = new(circleTool0.CircleParam.CenterPoint, circleTool0.CircleParam.Radius, startPoint, unitPoint, CommonEnums.EArc3PDirection.kCCW)
                    {
                        IsGenerated = circleTool0.CircleParam.IsGenerated,
                        Bevel = BevelShapeHelper.CloneBevelParameters(circleTool0.CircleParam.Bevel),
                        IsLastCut = circleTool0.CircleParam.IsLastCut,
                        CutEdgeNotCutEdgeInfo = circleTool0.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                    };
                    CurveTool curve = CurveTool.GetCurve(curveParameter);
                    curve.BevelOperationMode = circleTool0.BevelOperationMode;
                    ShapeHelper.CopyFamilyId(circleTool0, curve);
                    list.Add(curve);
                    num2 = (num2 + num) % 360.0;
                    num3 = (num3 + num) % 360.0;
                    startPoint = unitPoint;
                }
                return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection_);
            }
            return null;
        }

        public static UnitPoint[] GetPolylinePoints(CircleTool circleTool0, int int0)
        {
            ArgumentNullException.ThrowIfNull(circleTool0);
            return SampleCircle(circleTool0.CircleParam.CenterPoint, circleTool0.CircleParam.Radius, int0);
        }
    }
}
