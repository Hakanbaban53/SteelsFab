using System;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract]
public class BevelVGroove : IBevel
{
	public override BevelType Type => BevelType.VGroove;

	public override IBevel Clone()
	{
		BevelVGroove bevelVGroove = new BevelVGroove();
		bevelVGroove.TopAngle = TopAngle;
		bevelVGroove.TopHeight = TopHeight;
		bevelVGroove.BottomAngle = BottomAngle;
		bevelVGroove.BottomHeight = BottomHeight;
		bevelVGroove.SideHeight = SideHeight;
		bevelVGroove.OffsetFailed = OffsetFailed;
		bevelVGroove.AppliedOn = AppliedOn;
		bevelVGroove.OffsetTopBevel = OffsetTopBevel;
		bevelVGroove.OffsetBottomBevel = OffsetBottomBevel;
		bevelVGroove.CAxisStartAngle = CAxisStartAngle;
		bevelVGroove.CAxisEndAngle = CAxisEndAngle;
		bevelVGroove.FeedRate = FeedRate;
		bevelVGroove.TopOffsetValue = TopOffsetValue;
		bevelVGroove.BottomOffsetValue = BottomOffsetValue;
		bevelVGroove.IsTemp = IsTemp;
		return bevelVGroove;
	}

#if FULL_CADCAM
	public double GetKerfOld(BevelCuttingType bevelCuttingType_0, double double_0, double double_1, double double_2, Configuration configuration_0, out double double_3)
	{
		double result = 0.0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double double_4 = 0.0;
		double num4 = 0.0;
		double_3 = 0.0;
		double mMScan = CommonConstants.MMScan;
		double double_5 = TopHeight + SideHeight + BottomHeight;
		switch (bevelCuttingType_0)
		{
		case BevelCuttingType.Side:
		{
			num = (num3 = TopHeight + SideHeight + BottomHeight);
			if (configuration_0.BevelSetting.BevelCuttingSequence != null && configuration_0.BevelSetting.BevelCuttingSequence.Count > 0 && configuration_0.BevelSetting.BevelCuttingSequence[0] == BevelCuttingType.Bottom && configuration_0.BevelSetting.BevelCuttingSequence[1] == BevelCuttingType.Side && configuration_0.BevelSetting.BevelCuttingSequence[2] == BevelCuttingType.Top && BottomHeight != 0.0)
			{
				num = (num3 = TopHeight + SideHeight);
			}
			double cuttingOffset = BevelOffset.GetCuttingOffset(num, double_4, double_0, configuration_0, mMScan, out double_3);
			result = cuttingOffset / 2.0;
			break;
		}
		case BevelCuttingType.Top:
		{
			num = (num3 = TopHeight);
			double_4 = TopAngle;
			num4 = ConversionHelper.DegressToRadians(TopAngle);
			double cuttingOffset = BevelOffset.GetCuttingOffset(num, double_4, double_0, configuration_0, mMScan, out double_3);
			num2 = method_0(double_4, double_1, mMScan);
			result = Math.Tan(num4) * (num3 + (double_2 - num2 + cuttingOffset / 2.0 * (Math.Cos(num4) - 1.0 * mMScan) / Math.Cos(num4))) - cuttingOffset / 2.0 + 1.0 * mMScan;
			double_3 = BevelOffset.GetBevelCuttingSpeed(TopAngle, TopHeight, configuration_0);
			break;
		}
		case BevelCuttingType.Bottom:
		{
			num3 = TopHeight + SideHeight;
			num = num3 + BottomHeight;
			double_4 = BottomAngle;
			num4 = ConversionHelper.DegressToRadians(BottomAngle);
			double cuttingOffset = BevelOffset.GetCuttingOffset(num, double_4, double_0, configuration_0, mMScan, out double_3);
			num2 = method_0(double_4, double_1, mMScan);
			result = Math.Tan(num4) * (num3 + (double_2 - num2)) + cuttingOffset / 2.0 / Math.Cos(num4) + 1.0 * mMScan;
			double_3 = BevelOffset.GetBevelCuttingSpeed(BottomAngle, double_5, configuration_0);
			break;
		}
		}
		return result;
	}

	public override double GetKerf(BevelCuttingType bevelCuttingType, double cuttingOffset, double cuttingAmperage, double workDistance, Configuration config, out double cuttingSpeed)
	{
		double calculatedOffset = 0.0;
		return GetKerf(bevelCuttingType, cuttingOffset, cuttingAmperage, workDistance, config, out cuttingSpeed, out calculatedOffset);
	}

	public override double GetKerf(BevelCuttingType bevelCuttingType, double cuttingOffset, double cuttingAmperage, double workDistance, Configuration config, out double cuttingSpeed, out double calculatedOffset)
	{
		double result = 0.0;
		calculatedOffset = 0.0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double double_ = 0.0;
		double num4 = 0.0;
		cuttingSpeed = 0.0;
		double mMScan = CommonConstants.MMScan;
		double num5 = TopHeight + SideHeight + BottomHeight;
		switch (bevelCuttingType)
		{
		case BevelCuttingType.Side:
		{
			num = (num3 = TopHeight + SideHeight + BottomHeight);
			if (config.BevelSetting.BevelCuttingSequence != null && config.BevelSetting.BevelCuttingSequence.Count > 0 && config.BevelSetting.BevelCuttingSequence[0] == BevelCuttingType.Bottom && config.BevelSetting.BevelCuttingSequence[1] == BevelCuttingType.Side && config.BevelSetting.BevelCuttingSequence[2] == BevelCuttingType.Top && BottomHeight != 0.0)
			{
				num = (num3 = TopHeight + SideHeight);
			}
			double cuttingOffset2 = BevelOffset.GetCuttingOffset(num, double_, cuttingOffset, config, mMScan, out cuttingSpeed);
			result = (calculatedOffset = cuttingOffset2 / 2.0);
			break;
		}
		case BevelCuttingType.Top:
		{
			num = (num3 = num5);
			double_ = TopAngle;
			num4 = ConversionHelper.DegressToRadians(TopAngle);
			double cuttingOffset2 = BevelOffset.GetCuttingOffset(num, double_, cuttingOffset, config, mMScan, out cuttingSpeed);
			num2 = method_0(double_, cuttingAmperage, mMScan);
			result = Math.Tan(num4) * (num3 + (workDistance - num2 + cuttingOffset2 / 2.0 * (Math.Cos(num4) - 1.0 * mMScan) / Math.Cos(num4))) - cuttingOffset2 / 2.0 + 1.0 * mMScan;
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
			num5 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(this, bevelCuttingType, config.BevelSetting);
			cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(TopAngle, num5, config);
			break;
		}
		case BevelCuttingType.Bottom:
		{
			num3 = TopHeight + SideHeight;
			num = num3 + BottomHeight;
			double_ = BottomAngle;
			num4 = ConversionHelper.DegressToRadians(BottomAngle);
			double cuttingOffset2 = BevelOffset.GetCuttingOffset(num, double_, cuttingOffset, config, mMScan, out cuttingSpeed);
			num2 = method_0(double_, cuttingAmperage, mMScan);
			result = Math.Tan(num4) * (workDistance - num2) + cuttingOffset2 / 2.0 / Math.Cos(num4) + 1.0 * mMScan;
			if (double_ > 40.0)
			{
				result += 0.5 * mMScan;
			}
			calculatedOffset = result;
			double num6 = num5 / Math.Tan(ConversionHelper.DegressToRadians(90.0 - double_));
			result += num6 / 2.0;
			result = (result + 1.0 * mMScan) * 2.0;
			result -= cuttingOffset;
			result /= 2.0;
			num5 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(this, bevelCuttingType, config.BevelSetting);
			cuttingSpeed = BevelOffset.GetBevelCuttingSpeed(BottomAngle, num5, config);
			break;
		}
		}
		return result;
	}

	private double method_0(double double_0, double double_1, double double_2)
	{
		double result = 0.0;
		double num = ConversionHelper.DegressToRadians(double_0);
		if (double_1 == 200.0 || double_1 == 260.0)
		{
			result = ((!(double_0 < 48.0)) ? (Math.Cos(num) * (17.72 * double_2) - Math.Sin(num) * (14.46 * double_2)) : (Math.Cos(num) * (5.5 * double_2) - Math.Sin(num) * (3.5 * double_2)));
		}
		else if (double_1 == 130.0)
		{
			result = ((!(double_0 < 41.5)) ? (Math.Cos(num) * (17.15 * double_2) - Math.Sin(num) * (14.1 * double_2)) : (Math.Cos(num) * (10.0 * double_2) - Math.Sin(num) * (6.0 * double_2)));
		}
		return result;
	}
#endif
}
