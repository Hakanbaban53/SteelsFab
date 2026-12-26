using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Bevel
{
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
            double angle = 0.0;
            cuttingSpeed = 0.0;
            double mMScan = CommonConstants.MMScan;
            double thickness = TopHeight + SideHeight + BottomHeight;
            double num;
            double grooveOffset;
            double effectiveThickness;
            double topAngleRadians;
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
                        double otherCuttingOffset = BevelOffset.GetCuttingOffset(num, angle, config, mMScan, out cuttingSpeed);
                        result = calculatedOffset = otherCuttingOffset / 2.0;
                        break;
                    }
                case BevelCuttingType.Top:
                    {
                        num = effectiveThickness = thickness;
                        angle = TopAngle;
                        topAngleRadians = ConversionHelper.DegressToRadians(TopAngle);
                        double otherCuttingOffset = BevelOffset.GetCuttingOffset(num, angle, config, mMScan, out cuttingSpeed);
                        grooveOffset = GetGrooveOffset(angle, cuttingAmperage, mMScan);
                        result = (Math.Tan(topAngleRadians) * (effectiveThickness + (workDistance - grooveOffset + (otherCuttingOffset / 2.0 * (Math.Cos(topAngleRadians) - (1.0 * mMScan)) / Math.Cos(topAngleRadians))))) - (otherCuttingOffset / 2.0) + (1.0 * mMScan);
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
                        thickness = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(this, bevelCuttingType, config.BevelSetting);
                        cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(TopAngle, thickness);
                        break;
                    }
                case BevelCuttingType.Bottom:
                    {
                        effectiveThickness = TopHeight + SideHeight;
                        num = effectiveThickness + BottomHeight;
                        angle = BottomAngle;
                        topAngleRadians = ConversionHelper.DegressToRadians(BottomAngle);
                        double otherCuttingOffset = BevelOffset.GetCuttingOffset(num, angle, config, mMScan, out cuttingSpeed);
                        grooveOffset = GetGrooveOffset(angle, cuttingAmperage, mMScan);
                        result = (Math.Tan(topAngleRadians) * (workDistance - grooveOffset)) + (otherCuttingOffset / 2.0 / Math.Cos(topAngleRadians)) + (1.0 * mMScan);
                        if (angle > 40.0)
                        {
                            result += 0.5 * mMScan;
                        }
                        calculatedOffset = result;
                        double rootWidth = thickness / Math.Tan(ConversionHelper.DegressToRadians(90.0 - angle));
                        result += rootWidth / 2.0;
                        result = (result + (1.0 * mMScan)) * 2.0;
                        result -= cuttingOffset;
                        result /= 2.0;
                        thickness = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(this, bevelCuttingType, config.BevelSetting);
                        cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(BottomAngle, thickness);
                        break;
                    }
                default:
                    break;
            }
            return result;
        }

        private static double GetGrooveOffset(double angle, double cuttingAmperage, double mMScan)
        {
            double result = 0.0;
            double num = ConversionHelper.DegressToRadians(angle);
            if (cuttingAmperage is 200.0 or 260.0)
            {
                result = (!(angle < 48.0)) ? ((Math.Cos(num) * (17.72 * mMScan)) - (Math.Sin(num) * (14.46 * mMScan))) : ((Math.Cos(num) * (5.5 * mMScan)) - (Math.Sin(num) * (3.5 * mMScan)));
            }
            else if (cuttingAmperage == 130.0)
            {
                result = (!(angle < 41.5)) ? ((Math.Cos(num) * (17.15 * mMScan)) - (Math.Sin(num) * (14.1 * mMScan))) : ((Math.Cos(num) * (10.0 * mMScan)) - (Math.Sin(num) * (6.0 * mMScan)));
            }
            return result;
        }
    }
}
