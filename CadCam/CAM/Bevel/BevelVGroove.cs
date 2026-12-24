using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Bevel
{
    [Serializable]
    [ProtoContract]
    internal class BevelVGroove : IBevel
    {
        public override BevelType Type => BevelType.VGroove;

        public override IBevel Clone()
        {
            BevelVGroove bevelVGroove = new()
            {
                TopAngle = TopAngle,
                TopHeight = TopHeight,
                BottomAngle = BottomAngle,
                BottomHeight = BottomHeight,
                SideHeight = SideHeight,
                OffsetFailed = OffsetFailed,
                AppliedOn = AppliedOn,
                OffsetTopBevel = OffsetTopBevel,
                OffsetBottomBevel = OffsetBottomBevel,
                CAxisStartAngle = CAxisStartAngle,
                CAxisEndAngle = CAxisEndAngle,
                FeedRate = FeedRate,
                TopOffsetValue = TopOffsetValue,
                BottomOffsetValue = BottomOffsetValue,
                IsTemp = IsTemp
            };
            return bevelVGroove;
        }

        public override double GetKerf(BevelCuttingType bevelCuttingType, double cuttingOffset, double cuttingAmperage, double workDistance, Configuration config, out double cuttingSpeed)
        {
            return GetKerf(bevelCuttingType, cuttingOffset, cuttingAmperage, workDistance, config, out cuttingSpeed, out _);
        }

        public override double GetKerf(BevelCuttingType bevelCuttingType, double cuttingOffset, double cuttingAmperage, double workDistance, Configuration config, out double cuttingSpeed, out double calculatedOffset)
        {
            ArgumentNullException.ThrowIfNull(config);
            double result = 0.0;
            calculatedOffset = 0.0;
            double double_ = 0.0;
            cuttingSpeed = 0.0;
            double mMScan = CommonConstants.MMScan;
            double num5 = TopHeight + SideHeight + BottomHeight;
            double num;
            double num2;
            double num3;
            double num4;
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Side:
                    {
                        num = _ = TopHeight + SideHeight + BottomHeight;
                        ArgumentNullException.ThrowIfNull(config);
                        if (config.BevelSetting.BevelCuttingSequence != null && config.BevelSetting.BevelCuttingSequence.Count > 0 && config.BevelSetting.BevelCuttingSequence[0] == BevelCuttingType.Bottom && config.BevelSetting.BevelCuttingSequence[1] == BevelCuttingType.Side && config.BevelSetting.BevelCuttingSequence[2] == BevelCuttingType.Top && BottomHeight != 0.0)
                        {
                            num = _ = TopHeight + SideHeight;
                        }
                        double cuttingOffset2 = BevelOffset.GetCuttingOffset(num, double_, config, mMScan, out cuttingSpeed);
                        result = calculatedOffset = cuttingOffset2 / 2.0;
                        break;
                    }
                case BevelCuttingType.Top:
                    {
                        num = num3 = num5;
                        double_ = TopAngle;
                        num4 = ConversionHelper.DegressToRadians(TopAngle);
                        double cuttingOffset2 = BevelOffset.GetCuttingOffset(num, double_, config, mMScan, out cuttingSpeed);
                        num2 = Method0(double_, cuttingAmperage, mMScan);
                        result = (Math.Tan(num4) * (num3 + (workDistance - num2 + (cuttingOffset2 / 2.0 * (Math.Cos(num4) - (1.0 * mMScan)) / Math.Cos(num4))))) - (cuttingOffset2 / 2.0) + (1.0 * mMScan);
                        double topAngle = TopAngle;
                        if (topAngle >= 40.0 && cuttingAmperage < 260.0)
                        {
                            result += 1.0 * mMScan;
                        }
                        if (topAngle >= 40.0 && cuttingAmperage == 260.0)
                        {
                            result += 0.548 * mMScan;
                        }
                        if (topAngle < 30.0)
                        {
                            result -= 0.5 * mMScan;
                        }
                        if (topAngle == 30.0 && cuttingAmperage == 260.0)
                        {
                            result -= 0.5 * mMScan;
                        }
                        calculatedOffset = result;
                        result += cuttingOffset;
                        result /= 2.0;
                        ArgumentNullException.ThrowIfNull(config);
                        num5 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(this, bevelCuttingType, config.BevelSetting);
                        cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(TopAngle, num5);
                        break;
                    }
                case BevelCuttingType.Bottom:
                    {
                        num3 = TopHeight + SideHeight;
                        num = num3 + BottomHeight;
                        double_ = BottomAngle;
                        num4 = ConversionHelper.DegressToRadians(BottomAngle);
                        double cuttingOffset2 = BevelOffset.GetCuttingOffset(num, double_, config, mMScan, out cuttingSpeed);
                        num2 = Method0(double_, cuttingAmperage, mMScan);
                        result = (Math.Tan(num4) * (workDistance - num2)) + (cuttingOffset2 / 2.0 / Math.Cos(num4)) + (1.0 * mMScan);
                        if (double_ > 40.0)
                        {
                            result += 0.5 * mMScan;
                        }
                        calculatedOffset = result;
                        double num6 = num5 / Math.Tan(ConversionHelper.DegressToRadians(90.0 - double_));
                        result += num6 / 2.0;
                        result = (result + (1.0 * mMScan)) * 2.0;
                        result -= cuttingOffset;
                        result /= 2.0;
                        num5 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(this, bevelCuttingType, config.BevelSetting);
                        cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(BottomAngle, num5);
                        break;
                    }
                default:
                    break;
            }
            return result;
        }

        private static double Method0(double double_0, double double_1, double double_2)
        {
            double result = 0.0;
            double num = ConversionHelper.DegressToRadians(double_0);
            if (double_1 is 200.0 or 260.0)
            {
                result = (!(double_0 < 48.0)) ? ((Math.Cos(num) * (17.72 * double_2)) - (Math.Sin(num) * (14.46 * double_2))) : ((Math.Cos(num) * (5.5 * double_2)) - (Math.Sin(num) * (3.5 * double_2)));
            }
            else if (double_1 == 130.0)
            {
                result = (!(double_0 < 41.5)) ? ((Math.Cos(num) * (17.15 * double_2)) - (Math.Sin(num) * (14.1 * double_2))) : ((Math.Cos(num) * (10.0 * double_2)) - (Math.Sin(num) * (6.0 * double_2)));
            }
            return result;
        }
    }
}
