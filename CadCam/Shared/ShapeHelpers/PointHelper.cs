using System;
using System.Collections.Generic;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public partial class PointHelper
    {

        public static UnitPoint GetRotatedPoint(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0)
        {
            double num = ConversionHelper.DegressToRadians(double_0);
            double num2 = unitPoint_0.XWhole - unitPoint_1.XWhole;
            double num3 = unitPoint_0.YWhole - unitPoint_1.YWhole;
            double double_1 = Math.Cos(num) * num2 - Math.Sin(num) * num3 + unitPoint_1.XWhole;
            double double_2 = Math.Sin(num) * num2 + Math.Cos(num) * num3 + unitPoint_1.YWhole;
            return new UnitPoint(double_1, double_2);
        }

        public static UnitPoint GetScallingOffset(UnitPoint unitPoint_0, SizeF sizeF_0, UnitPoint unitPoint_1)
        {
            UnitPoint unitPoint = unitPoint_0;
            unitPoint -= unitPoint_1;
            unitPoint *= sizeF_0;
            return unitPoint + unitPoint_1;
        }

        public static UnitPoint GetScaledPoint(UnitPoint unitPoint_0, double double_0, double double_1)
        {
            return new UnitPoint(unitPoint_0.XWhole * double_0, unitPoint_0.YWhole * double_1);
        }

        public static UnitPoint GetScaledPoint(UnitPoint origin, UnitPoint point, double scaleX, double scaleY)
        {
            return origin + GetScaledPoint(point - origin, scaleX, scaleY);
        }

        public static UnitPoint GetNearestPoint(UnitPoint unitPoint_0, List<UnitPoint> list_0)
        {
            UnitPoint result = default;
            if (list_0.Count > 0)
            {
                result = list_0[0];
                double num = Distance(unitPoint_0, list_0[0]);
                for (int i = 1; i < list_0.Count; i++)
                {
                    double num2 = Distance(unitPoint_0, list_0[i]);
                    if (num2 < num)
                    {
                        result = list_0[i];
                        num = num2;
                    }
                }
            }
            return result;
        }

        public static UnitPoint GetSkewPoint(UnitPoint unitPoint_0, double double_0)
        {
            double num = Math.Tan(ConversionHelper.DegressToRadians(double_0));
            return new UnitPoint(unitPoint_0.XWhole + num * unitPoint_0.YWhole, unitPoint_0.YWhole);
        }

        public static CommonEnums.PointDirection GetDirection(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            double num = (unitPoint_1.Y - unitPoint_0.Y) * (unitPoint_2.X - unitPoint_1.X) - (unitPoint_2.Y - unitPoint_1.Y) * (unitPoint_1.X - unitPoint_0.X);
            if (num == 0.0)
            {
                return CommonEnums.PointDirection.Collinear;
            }
            if (num > 0.0)
            {
                return CommonEnums.PointDirection.CW;
            }
            if (num < 0.0)
            {
                return CommonEnums.PointDirection.CCW;
            }
            return CommonEnums.PointDirection.Collinear;
        }

        public static void SwapPoints(ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1)
        {
            UnitPoint unitPoint = unitPoint_1;
            unitPoint_1 = unitPoint_0;
            unitPoint_0 = unitPoint;
        }

        public static double L2Norm_Squared_Double(double[] double_0, double[] double_1)
        {
            double num = 0.0;
            for (int i = 0; i < double_0.Length; i++)
            {
                num += (double_0[i] - double_1[i]) * (double_0[i] - double_1[i]);
            }
            return num;
        }

        public static UnitPoint GetRoundToThreePrecisionUnitPoint(UnitPoint unitPoint_0)
        {
            if (!unitPoint_0.IsNullOrEmpty() && !unitPoint_0.IsNaN)
            {
                return new UnitPoint(unitPoint_0.X.RoundToThreePrecision(), unitPoint_0.Y.RoundToThreePrecision());
            }
            return new UnitPoint(0.0, 0.0);
        }
    }
}
