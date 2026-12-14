using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.CAM.Lead;

public class LeadConvertionHelper
{
	public static bool ConvertLead(LeadPoint leadPoint_0, IDrawObject idrawObject_0, bool bool_0)
	{
		if (leadPoint_0.OriginalDrawObject == null)
		{
			return false;
		}
		bool isOuterShape = (leadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
		List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
		CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		if (isOuterShape)
		{
			if (leadPoint_0.IsGeneratedBasedOnNewStrategy)
			{
				return smethod_2(closeShapeTool_, leadPoint_0, idrawObject_0, drawObjects.First(), drawObjects.Last(), bool_0);
			}
			IDrawObject idrawObject_1 = (bool_0 ? drawObjects.First() : drawObjects.Last());
			return smethod_7(closeShapeTool_, leadPoint_0, idrawObject_0, idrawObject_1, bool_0);
		}
		return smethod_8(closeShapeTool_, leadPoint_0, idrawObject_0, drawObjects.First(), drawObjects.Last(), bool_0);
	}

	public static bool ConvertBevelLead(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, BevelLeadPoint bevelLeadPoint_0, IDrawObject idrawObject_0, bool bool_0)
	{
		return LeadConvertionHelperExtended.ConvertBevelLead(bevelCloseShapeLeadPoint_0, bevelLeadPoint_0, idrawObject_0, bool_0);
	}

	public static bool ConvertLastCutLead(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, bool bool_0)
	{
		return LeadConvertionHelperExtended.ConvertLastCutLead(lastCutCloseShapeLeadPoint_0, lastCutEdgeLeadPoint_0, idrawObject_0, bool_0);
	}

	public static bool ConvertMicroJointLead(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, MicroJointLeadPoint microJointLeadPoint_0, IDrawObject idrawObject_0, bool bool_0)
	{
		if (microJointCloseShapeLeadPoint_0.OriginalDrawObject == null)
		{
			return false;
		}
		if (!(microJointCloseShapeLeadPoint_0.OriginalDrawObject is CloseShapeTool closeShapeTool))
		{
			return false;
		}
		Configuration configuration = Configuration.GetConfiguration();
		CloseShapeTool closeShapeTool_ = MicroJointHelper.smethod_5(microJointCloseShapeLeadPoint_0, bool_0: true);
		List<IDrawObject> drawObjects = microJointLeadPoint_0.DrawObjects;
		IDrawObject idrawObject_1 = (bool_0 ? drawObjects.First() : drawObjects.Last());
		if (closeShapeTool.IsOuterShape)
		{
			return smethod_24(closeShapeTool_, microJointLeadPoint_0, idrawObject_0, idrawObject_1, configuration, bool_0);
		}
		return smethod_25(closeShapeTool_, microJointLeadPoint_0, idrawObject_0, idrawObject_1, bool_0);
	}

	public static bool ConvertCutEdgeNotCutEdgeLead(CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0, CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, IDrawObject idrawObject_0, bool bool_0)
	{
		if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0.OriginalDrawObject == null)
		{
			return false;
		}
		if (!(cutEdgeNotCutEdgeCloseShapeLeadPoint_0.OriginalDrawObject is CloseShapeTool closeShapeTool))
		{
			return false;
		}
		Configuration configuration = Configuration.GetConfiguration();
		CloseShapeTool closeShapeTool_ = CutEdgeNotCutEdgeHelper.smethod_20(BevelCuttingType.Side, cutEdgeNotCutEdgeCloseShapeLeadPoint_0);
		List<IDrawObject> drawObjects = cutEdgeNotCutEdgeLeadPoint_0.DrawObjects;
		IDrawObject idrawObject_1 = (bool_0 ? drawObjects.First() : drawObjects.Last());
		bool flag = MicroJointHelper.HasMicroJoint(closeShapeTool);
		if (closeShapeTool.IsOuterShape)
		{
			if (flag)
			{
				return smethod_24(closeShapeTool_, cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1, configuration, bool_0);
			}
			return smethod_35(cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1, bool_0);
		}
		if (flag)
		{
			return smethod_25(closeShapeTool_, cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1, bool_0);
		}
		return smethod_38(cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1, bool_0);
	}

	public static bool ConvertCloseShapeLeadUsingManualSettings(LeadPoint leadPoint_0, IDrawObject idrawObject_0, LeadSettings leadSettings_0, bool bool_0, bool bool_1, bool bool_2)
	{
		if (leadPoint_0.OriginalDrawObject == null)
		{
			return false;
		}
		List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
		CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		IDrawObject idrawObject_1 = (bool_0 ? drawObjects.First() : drawObjects.Last());
		return smethod_30(closeShapeTool_, leadPoint_0, idrawObject_0, idrawObject_1, leadSettings_0, bool_0, bool_1, bool_2);
	}

	private static bool smethod_0(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, bool bool_0, BevelCuttingType bevelCuttingType_0)
	{
		bool flag;
		if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0)))
		{
			flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool_0, bevelCuttingType_0);
		}
		if (flag)
		{
			return smethod_11(bevelCuttingType_0, leadPoint_0 as BevelLeadPoint, idrawObject_0, leadPoint_0.DrawObjects.First(), bool_0);
		}
		CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		return smethod_2(closeShapeTool_1, leadPoint_0, idrawObject_0, leadPoint_0.DrawObjects.First(), leadPoint_0.DrawObjects.Last(), bool_0);
	}

	private static bool smethod_1(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, bool bool_0, BevelCuttingType bevelCuttingType_0)
	{
		bool flag;
		if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0)))
		{
			flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool_0, bevelCuttingType_0);
		}
		if (flag)
		{
			return smethod_14(bevelCuttingType_0, leadPoint_0 as BevelLeadPoint, idrawObject_0, leadPoint_0.DrawObjects.First(), bool_0);
		}
		List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
		CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		return smethod_8(closeShapeTool_1, leadPoint_0, idrawObject_0, drawObjects.First(), drawObjects.Last(), bool_0);
	}

	private static bool smethod_2(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2, bool bool_0)
	{
		if (closeShapeTool_0 != null && leadPoint_0 != null && idrawObject_0 != null && idrawObject_1 != null && idrawObject_2 != null)
		{
			Configuration configuration = Configuration.GetConfiguration();
			switch (idrawObject_1.ObjectType)
			{
			case CommonEnums.eShape.Curve:
				switch (idrawObject_2.ObjectType)
				{
				case CommonEnums.eShape.Curve:
					return smethod_6(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_1 as CurveTool, idrawObject_2 as CurveTool, configuration, bool_0);
				case CommonEnums.eShape.Line:
					return smethod_5(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_1 as CurveTool, idrawObject_2 as LineTool, configuration, bool_0);
				}
				break;
			case CommonEnums.eShape.Line:
				switch (idrawObject_2.ObjectType)
				{
				case CommonEnums.eShape.Curve:
					return smethod_4(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_1 as LineTool, idrawObject_2 as CurveTool, configuration, bool_0);
				case CommonEnums.eShape.Line:
					return smethod_3(leadPoint_0, idrawObject_0, idrawObject_1 as LineTool, idrawObject_2 as LineTool, configuration, bool_0);
				}
				break;
			}
			return false;
		}
		return false;
	}

	private static bool smethod_3(LeadPoint leadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, LineTool lineTool_1, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Line)
		{
			if (bool_0)
			{
				leadPoint_0.IsLeadInAsArcSelected = false;
				double num2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
				double num3 = smethod_42(idrawObject_0);
				double double_ = num2 + 180.0;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num3, double_, bool_0: true);
				leadPoint_0.LeadInLength = num3;
				leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
				smethod_41(leadPoint_0, configuration_0);
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = false;
			double num4 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
			double num5 = smethod_42(idrawObject_0);
			double double_2 = num4;
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num5, double_2, bool_0: true);
			leadPoint_0.LeadOutLength = num5;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
			return true;
		}
		if (bool_0)
		{
			leadPoint_0.IsLeadInAsArcSelected = true;
			double num6 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num7 = smethod_42(idrawObject_0);
			double num8 = 3.0 * num;
			double num9 = 6.28 * num8;
			if (num7 > num9)
			{
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
				num7 = 2.0 * num + extraOffsetDistance;
			}
			double num10 = num7 / (Math.PI * 2.0 * num8) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num8, bool_0: false);
			double num11 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape) - num10;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num8, num11, bool_0: true);
			leadPoint_0.LeadInArcCenterPoint = unitPoint;
			leadPoint_0.LeadInLength = num7;
			leadPoint_0.LeadInRadius = num8;
			leadPoint_0.LeadInAngle = num11;
			smethod_41(leadPoint_0, configuration_0);
			return true;
		}
		leadPoint_0.IsLeadOutAsArcSelected = true;
		double num12 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
		double num13 = smethod_42(idrawObject_0);
		double num14 = 3.0 * num;
		double num15 = 6.28 * num14;
		if (num13 > num15)
		{
			double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_1, leadPoint_0.Type);
			num13 = num + extraOffsetDistance2;
		}
		double num16 = num13 / (Math.PI * 2.0 * num14) * 360.0;
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num12 + 90.0), num14, bool_0: false);
		double num17 = LineHelper.LineAngle(unitPoint2, leadPoint_0.LiloPointOnShape) + num16;
		leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num14, num17, bool_0: true);
		leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
		leadPoint_0.LeadOutLength = num13;
		leadPoint_0.LeadOutRadius = num14;
		leadPoint_0.LeadOutAngle = num17;
		return true;
	}

	private static bool smethod_4(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		bool flag = true;
		if (bool_0)
		{
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
			{
				flag = false;
			}
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				leadPoint_0.IsLeadInAsArcSelected = false;
				double num2 = smethod_42(idrawObject_0);
				double num3 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
				double double_ = num3 + 180.0;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num2, double_, bool_0: true);
				leadPoint_0.LeadInLength = num2;
				leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
				smethod_41(leadPoint_0, configuration_0);
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = true;
			double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
			if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
			{
				num4 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
			double num5 = smethod_42(idrawObject_0);
			double radius = curveTool_0.CurveParam.Radius;
			double num6 = 6.28 * radius;
			if (num5 > num6)
			{
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
				num5 = 1.5 * num + extraOffsetDistance;
			}
			double num7 = num5 / (Math.PI * 2.0 * radius) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), radius, bool_0: false);
			double num8 = num4 + num7 + 180.0;
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, radius, num8, bool_0: true);
			leadPoint_0.LeadOutArcCenterPoint = unitPoint;
			leadPoint_0.LeadOutLength = num5;
			leadPoint_0.LeadOutRadius = radius;
			leadPoint_0.LeadOutAngle = num8;
			return true;
		}
		if (bool_0)
		{
			leadPoint_0.IsLeadInAsArcSelected = true;
			double num9 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num10 = smethod_42(idrawObject_0);
			double num11 = 3.0 * num;
			double num12 = 6.28 * num11;
			if (num10 > num12)
			{
				double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
				num10 = 2.0 * num + extraOffsetDistance2;
			}
			double num13 = num10 / (Math.PI * 2.0 * num11) * 360.0;
			UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num9 + 90.0), num11, bool_0: false);
			double num14 = LineHelper.LineAngle(unitPoint2, leadPoint_0.LiloPointOnShape) - num13;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num11, num14, bool_0: true);
			leadPoint_0.LeadInArcCenterPoint = unitPoint2;
			leadPoint_0.LeadInLength = num10;
			leadPoint_0.LeadInRadius = num11;
			leadPoint_0.LeadInAngle = num14;
			smethod_41(leadPoint_0, configuration_0);
			return true;
		}
		leadPoint_0.IsLeadOutAsArcSelected = false;
		double num15 = smethod_42(idrawObject_0);
		double num16 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
		double double_2 = num16;
		leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num15, double_2, bool_0: true);
		leadPoint_0.LeadOutLength = num15;
		leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LiloPointOnShape);
		return true;
	}

	private static bool smethod_5(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
	{
		bool flag = true;
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		if (bool_0)
		{
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
			{
				flag = false;
			}
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				leadPoint_0.IsLeadInAsArcSelected = true;
				double num2 = smethod_42(idrawObject_0);
				double radius = curveTool_0.CurveParam.Radius;
				double num3 = 6.28 * radius;
				if (num2 > num3)
				{
					double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, leadPoint_0.Type);
					num2 = 2.0 * num + extraOffsetDistance;
				}
				double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
				if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
				{
					num4 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
				double num5 = num2 / (Math.PI * 2.0 * radius) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), radius, bool_0: false);
				double num6 = num4 - num5 + 180.0;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, radius, num6, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint;
				leadPoint_0.LeadInLength = num2;
				leadPoint_0.LeadInRadius = radius;
				leadPoint_0.LeadInAngle = num6;
				smethod_41(leadPoint_0, configuration_0);
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = false;
			double num7 = smethod_42(idrawObject_0);
			double double_ = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num7, double_, bool_0: true);
			leadPoint_0.LeadOutLength = num7;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
			return true;
		}
		if (bool_0)
		{
			leadPoint_0.IsLeadInAsArcSelected = false;
			double num8 = smethod_42(idrawObject_0);
			double num9 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
			double double_2 = num9;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num8, double_2, bool_0: true);
			leadPoint_0.LeadInLength = num8;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
			smethod_41(leadPoint_0, configuration_0);
			return true;
		}
		leadPoint_0.IsLeadOutAsArcSelected = true;
		double num10 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
		double num11 = smethod_42(idrawObject_0);
		double num12 = 3.0 * num;
		double num13 = 6.28 * num12;
		if (num11 > num13)
		{
			double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, leadPoint_0.Type);
			num11 = 1.5 * num + extraOffsetDistance2;
		}
		double num14 = num11 / (Math.PI * 2.0 * num12) * 360.0;
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num10 + 90.0), num12, bool_0: false);
		double num15 = LineHelper.LineAngle(unitPoint2, leadPoint_0.LiloPointOnShape) + num14;
		leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num12, num15, bool_0: true);
		leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
		leadPoint_0.LeadOutLength = num11;
		leadPoint_0.LeadOutRadius = num12;
		leadPoint_0.LeadOutAngle = num15;
		return true;
	}

	private static bool smethod_6(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, CurveTool curveTool_1, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				leadPoint_0.IsLeadInAsArcSelected = true;
				double num2 = smethod_42(idrawObject_0);
				double num3 = num2 * 5.0 / 6.28;
				double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
				if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
				{
					num4 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
				double num5 = num2 / (Math.PI * 2.0 * num3) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), num3, bool_0: false);
				double num6 = num4 - num5 + 180.0;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, num6, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint;
				leadPoint_0.LeadInLength = num2;
				leadPoint_0.LeadInRadius = num3;
				leadPoint_0.LeadInAngle = num6;
				smethod_41(leadPoint_0, configuration_0);
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = true;
			double num7 = smethod_42(idrawObject_0);
			double num8 = 3.0 * num;
			double num9 = 6.28 * num8;
			if (num7 > num9)
			{
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_1, leadPoint_0.Type);
				num7 = 1.5 * num + extraOffsetDistance;
			}
			double num10 = LineHelper.LineAngle(curveTool_1.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
			if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_1))
			{
				num10 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_1.CurveParam.CenterPoint);
			}
			double num11 = num7 / (Math.PI * 2.0 * num8) * 360.0;
			UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num10), num8, bool_0: false);
			double num12 = num10 + num11 + 180.0;
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num8, num12, bool_0: true);
			leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
			leadPoint_0.LeadOutLength = num7;
			leadPoint_0.LeadOutRadius = num8;
			leadPoint_0.LeadOutAngle = num12;
			return true;
		}
		if (bool_0)
		{
			leadPoint_0.IsLeadInAsArcSelected = false;
			double num13 = smethod_42(idrawObject_0);
			double num14 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
			double double_ = num14;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num13, double_, bool_0: true);
			leadPoint_0.LeadInLength = num13;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
			smethod_41(leadPoint_0, configuration_0);
			return true;
		}
		leadPoint_0.IsLeadOutAsArcSelected = false;
		double num15 = smethod_42(idrawObject_0);
		double num16 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
		double double_2 = num16;
		leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num15, double_2, bool_0: true);
		leadPoint_0.LeadOutLength = num15;
		leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LiloPointOnShape);
		return true;
	}

	private static bool smethod_7(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		double num = Class208.smethod_1(configuration, bool_0: true);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				leadPoint_0.IsLeadInAsArcSelected = true;
				double num2 = smethod_42(idrawObject_0);
				double num3 = num2 * 5.0 / 6.28;
				if (num2 != 0.0 && num3 != 0.0)
				{
					if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
					{
						double num4 = num2 / (Math.PI * 2.0 * num3) * 360.0;
						UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians((idrawObject_1 as LineTool).LineParam.Angle + 90.0), num3, bool_0: false);
						double num5 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape);
						double double_ = num5 - num4;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, double_, bool_0: true);
						leadPoint_0.LeadInArcCenterPoint = unitPoint;
						leadPoint_0.LeadInLength = num2;
						leadPoint_0.LeadInRadius = num3;
					}
					else if (idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
					{
						CurveParameter curveParam = (idrawObject_1 as CurveTool).CurveParam;
						double num6 = LineHelper.LineAngle(curveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
						double num7 = BevelShapeHelper.smethod_11(idrawObject_1);
						UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(curveParam.CenterPoint, ConversionHelper.DegressToRadians(num6), curveParam.Radius + num7 + CommonConstants.MMScan, bool_0: false);
						if (closeShapeTool_0.IsPointInside(unitPoint_))
						{
							num6 += 180.0;
						}
						double num8 = num2 / (Math.PI * 2.0 * num3) * 360.0;
						UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num6), num3, bool_0: false);
						double double_2 = num6 - num8 + 180.0;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num3, double_2, bool_0: true);
						leadPoint_0.LeadInArcCenterPoint = unitPoint2;
						leadPoint_0.LeadInLength = num2;
						leadPoint_0.LeadInRadius = num3;
					}
					smethod_41(leadPoint_0, configuration);
					return true;
				}
				leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = true;
			double num9 = smethod_42(idrawObject_0);
			double num10 = 3.0 * num;
			double num11 = 6.28 * num10;
			if (num9 > num11)
			{
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, leadPoint_0.Type);
				num9 = 1.5 * num + extraOffsetDistance;
			}
			if (num9 != 0.0 && num10 != 0.0)
			{
				if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
				{
					double num12 = num9 / (Math.PI * 2.0 * num10) * 360.0;
					UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians((idrawObject_1 as LineTool).LineParam.Angle + 90.0), num10, bool_0: false);
					double num13 = LineHelper.LineAngle(unitPoint3, leadPoint_0.LiloPointOnShape);
					double double_3 = num13 + num12;
					leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, num10, double_3, bool_0: true);
					leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
					leadPoint_0.LeadOutRadius = num10;
				}
				else if (idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveParameter curveParam2 = (idrawObject_1 as CurveTool).CurveParam;
					double num14 = LineHelper.LineAngle(curveParam2.CenterPoint, leadPoint_0.LiloPointOnShape);
					double num15 = BevelShapeHelper.smethod_11(idrawObject_1);
					UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(curveParam2.CenterPoint, ConversionHelper.DegressToRadians(num14), curveParam2.Radius + num15 + CommonConstants.MMScan, bool_0: false);
					if (closeShapeTool_0.IsPointInside(unitPoint_2))
					{
						num14 += 180.0;
					}
					double num16 = num9 / (Math.PI * 2.0 * num10) * 360.0;
					UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num14), num10, bool_0: false);
					double double_4 = num14 + num16 + 180.0;
					leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, num10, double_4, bool_0: true);
					leadPoint_0.LeadOutArcCenterPoint = unitPoint4;
					leadPoint_0.LeadOutRadius = num10;
				}
				return true;
			}
			leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
			leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
			return true;
		}
		if (bool_0)
		{
			leadPoint_0.IsLeadInAsArcSelected = false;
			double num17 = smethod_42(idrawObject_0);
			double num18 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
			double double_5 = num18;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num17, double_5, bool_0: true);
			leadPoint_0.LeadInLength = num17;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
			smethod_41(leadPoint_0, configuration);
			return true;
		}
		leadPoint_0.IsLeadOutAsArcSelected = false;
		double num19 = smethod_42(idrawObject_0);
		double num20 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
		double double_6 = num20;
		leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num19, double_6, bool_0: true);
		leadPoint_0.LeadOutLength = num19;
		leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LiloPointOnShape);
		return true;
	}

	private static bool smethod_8(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2, bool bool_0)
	{
		if (closeShapeTool_0 != null && leadPoint_0 != null && idrawObject_0 != null && idrawObject_1 != null && idrawObject_2 != null)
		{
			Configuration configuration = Configuration.GetConfiguration();
			if (bool_0)
			{
				return smethod_9(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_1, configuration);
			}
			return smethod_10(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_2, configuration);
		}
		return false;
	}

	private static bool smethod_9(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: false);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		switch (idrawObject_1.ObjectType)
		{
		default:
			return false;
		case CommonEnums.eShape.Curve:
		{
			if (flag)
			{
				leadPoint_0.IsLeadInAsArcSelected = true;
				CurveTool curveTool = idrawObject_1 as CurveTool;
				double num10 = smethod_42(idrawObject_0);
				double double_3 = 3.0 * num;
				double_3 = smethod_43(double_3, curveTool);
				double num11 = 6.28 * double_3;
				if (num10 > num11)
				{
					double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, leadPoint_0.Type);
					num10 = double_3 * 2.0 * 3.14 / 5.0 + extraOffsetDistance2;
				}
				double num12 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
				if (!closeShapeTool_0.IsPointInside(curveTool.CurveParam.CenterPoint))
				{
					num12 += 180.0;
				}
				leadPoint_0.LeadInRadius = double_3;
				leadPoint_0.LeadInLength = num10;
				bool flag2 = true;
				while (num10 != 0.0 && double_3 != 0.0)
				{
					double num13 = num10 / (Math.PI * 2.0 * double_3) * 360.0;
					UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num12 + 180.0), double_3, bool_0: false);
					double double_4 = num12 - num13;
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_3, double_4, bool_0: true);
					leadPoint_0.LeadInArcCenterPoint = unitPoint2;
					leadPoint_0.LeadInRadius = double_3;
					if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag2)
					{
						num12 += 180.0;
						flag2 = false;
						continue;
					}
					smethod_41(leadPoint_0, configuration_0);
					return true;
				}
				leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
				return true;
			}
			leadPoint_0.IsLeadInAsArcSelected = false;
			double num14 = smethod_42(idrawObject_0);
			double num15 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
			double double_5 = num15;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num14, double_5, bool_0: true);
			leadPoint_0.LeadInLength = num14;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
			smethod_41(leadPoint_0, configuration_0);
			return true;
		}
		case CommonEnums.eShape.Line:
		{
			if (flag)
			{
				leadPoint_0.IsLeadInAsArcSelected = true;
				LineTool lineTool = idrawObject_1 as LineTool;
				double num2 = smethod_42(idrawObject_0);
				double num3 = 3.0 * num;
				double num4 = 6.28 * num3;
				if (num2 > num4)
				{
					double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, leadPoint_0.Type);
					num2 = num3 * 2.0 * 3.14 / 5.0 + extraOffsetDistance;
				}
				double num5 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
				double num6 = num2 / (Math.PI * 2.0 * num3) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num5 + 90.0), num3, bool_0: false);
				double num7 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape);
				if (num2 != 0.0 && num3 != 0.0)
				{
					double double_ = num7 - num6;
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, double_, bool_0: true);
					leadPoint_0.LeadInArcCenterPoint = unitPoint;
					leadPoint_0.LeadInRadius = num3;
				}
				else
				{
					leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
					leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
				}
				smethod_41(leadPoint_0, configuration_0);
				return true;
			}
			leadPoint_0.IsLeadInAsArcSelected = false;
			double num8 = smethod_42(idrawObject_0);
			double num9 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
			double double_2 = num9;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num8, double_2, bool_0: true);
			leadPoint_0.LeadInLength = num8;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
			smethod_41(leadPoint_0, configuration_0);
			return true;
		}
		}
	}

	private static bool smethod_10(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: false);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			flag = false;
		}
		switch (idrawObject_1.ObjectType)
		{
		default:
			return false;
		case CommonEnums.eShape.Curve:
		{
			if (flag)
			{
				leadPoint_0.IsLeadOutAsArcSelected = false;
				double num10 = smethod_42(idrawObject_0);
				double num11 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
				double double_3 = num11;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num10, double_3, bool_0: true);
				leadPoint_0.LeadOutLength = num10;
				leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LiloPointOnShape);
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = true;
			CurveTool curveTool = idrawObject_1 as CurveTool;
			double num12 = smethod_42(idrawObject_0);
			double double_4 = 3.0 * num;
			double_4 = smethod_43(double_4, curveTool);
			double num13 = 6.28 * double_4;
			if (num12 > num13)
			{
				num12 = CommonConstants.MMScan;
			}
			double num14 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
			if (!closeShapeTool_0.IsPointInside(curveTool.CurveParam.CenterPoint))
			{
				num14 += 180.0;
			}
			leadPoint_0.LeadOutRadius = double_4;
			leadPoint_0.LeadOutLength = num12;
			bool flag2 = true;
			while (num12 != 0.0 && double_4 != 0.0)
			{
				double num15 = num12 / (Math.PI * 2.0 * double_4) * 360.0;
				UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num14 + 180.0), double_4, bool_0: false);
				double double_5 = num14 + num15;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_4, double_5, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
				leadPoint_0.LeadOutRadius = double_4;
				leadPoint_0.LeadOutLength = num12;
				if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag2)
				{
					num14 += 180.0;
					flag2 = false;
					continue;
				}
				return true;
			}
			leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
			leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
			return true;
		}
		case CommonEnums.eShape.Line:
		{
			if (flag)
			{
				leadPoint_0.IsLeadOutAsArcSelected = false;
				double num2 = smethod_42(idrawObject_0);
				double num3 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
				double double_ = num3;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num2, double_, bool_0: true);
				leadPoint_0.LeadOutLength = num2;
				leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LiloPointOnShape);
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = true;
			LineTool lineTool = idrawObject_1 as LineTool;
			double num4 = smethod_42(idrawObject_0);
			double num5 = 3.0 * num;
			double num6 = 6.28 * num5;
			if (num4 > num6)
			{
				num4 = CommonConstants.MMScan;
			}
			double num7 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
			double num8 = num4 / (Math.PI * 2.0 * num5) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), num5, bool_0: false);
			double num9 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape);
			if (num4 != 0.0 && num5 != 0.0)
			{
				double double_2 = num9 + num8;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, num5, double_2, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint;
				leadPoint_0.LeadOutRadius = num5;
				leadPoint_0.LeadOutLength = num4;
			}
			else
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
			}
			return true;
		}
		}
	}

	private static bool smethod_11(BevelCuttingType bevelCuttingType_0, BevelLeadPoint bevelLeadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0)
	{
		if (bevelLeadPoint_0 != null && idrawObject_0 != null && idrawObject_1 != null)
		{
			Configuration configuration = Configuration.GetConfiguration();
			return idrawObject_1.ObjectType switch
			{
				CommonEnums.eShape.Curve => smethod_13(bevelCuttingType_0, bevelLeadPoint_0, idrawObject_0, idrawObject_1 as CurveTool, configuration, bool_0), 
				CommonEnums.eShape.Line => smethod_12(bevelCuttingType_0, bevelLeadPoint_0, idrawObject_0, idrawObject_1 as LineTool, configuration, bool_0), 
				_ => false, 
			};
		}
		return false;
	}

	private static bool smethod_12(BevelCuttingType bevelCuttingType_0, BevelLeadPoint bevelLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Line)
		{
			if (bool_0)
			{
				bevelLeadPoint_0.IsLeadInAsArcSelected = false;
				double num2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
				double num3 = smethod_42(idrawObject_0);
				double double_ = num2 + 180.0;
				bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LiPointOnShape, num3, double_, bool_0: true);
				bevelLeadPoint_0.LeadInLength = num3;
				bevelLeadPoint_0.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint_0.LeadInPoint, bevelLeadPoint_0.LiPointOnShape);
				smethod_41(bevelLeadPoint_0, configuration_0);
				return true;
			}
			bevelLeadPoint_0.IsLeadOutAsArcSelected = false;
			double num4 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num5 = smethod_42(idrawObject_0);
			double double_2 = num4;
			bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LoPointOnShape, num5, double_2, bool_0: true);
			bevelLeadPoint_0.LeadOutLength = num5;
			bevelLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, bevelLeadPoint_0.LeadOutPoint);
			return true;
		}
		if (bool_0)
		{
			bevelLeadPoint_0.IsLeadInAsArcSelected = true;
			double num6 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num7 = smethod_42(idrawObject_0);
			double num8 = 3.0 * num;
			double num9 = 6.28 * num8;
			if (num7 > num9)
			{
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, bevelLeadPoint_0.Type);
				num7 = 2.0 * num + extraOffsetDistance;
			}
			double num10 = num7 / (Math.PI * 2.0 * num8) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num8, bool_0: false);
			double num11 = LineHelper.LineAngle(unitPoint, bevelLeadPoint_0.LiPointOnShape) - num10;
			bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num8, num11, bool_0: true);
			bevelLeadPoint_0.LeadInArcCenterPoint = unitPoint;
			bevelLeadPoint_0.LeadInLength = num7;
			bevelLeadPoint_0.LeadInRadius = num8;
			bevelLeadPoint_0.LeadInAngle = num11;
			smethod_41(bevelLeadPoint_0, configuration_0);
			return true;
		}
		bevelLeadPoint_0.IsLeadOutAsArcSelected = true;
		double num12 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
		double num13 = smethod_42(idrawObject_0);
		double num14 = 3.0 * num;
		double num15 = 6.28 * num14;
		if (num13 > num15)
		{
			double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, bevelLeadPoint_0.Type);
			num13 = num + extraOffsetDistance2;
		}
		double num16 = num13 / (Math.PI * 2.0 * num14) * 360.0;
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(bevelLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num12 + 90.0), num14, bool_0: false);
		double num17 = LineHelper.LineAngle(unitPoint2, bevelLeadPoint_0.LoPointOnShape) + num16;
		bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num14, num17, bool_0: true);
		bevelLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
		bevelLeadPoint_0.LeadOutLength = num13;
		bevelLeadPoint_0.LeadOutRadius = num14;
		bevelLeadPoint_0.LeadOutAngle = num17;
		return true;
	}

	private static bool smethod_13(BevelCuttingType bevelCuttingType_0, BevelLeadPoint bevelLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				bevelLeadPoint_0.IsLeadInAsArcSelected = true;
				double num2 = smethod_42(idrawObject_0);
				double num3 = num2 * 5.0 / 6.28;
				double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LiPointOnShape);
				CloseShapeTool originalSideCloseShape = bevelLeadPoint_0.OriginalSideCloseShape;
				IDrawObject originalSideObject = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
				double double_ = -1.0;
				if (originalSideObject == curveTool_0)
				{
					double_ = BevelShapeHelper.smethod_10(originalSideObject, bevelLeadPoint_0.Type);
				}
				if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
				{
					if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
					{
						num4 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
					}
				}
				else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
				{
					num4 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
				double num5 = num2 / (Math.PI * 2.0 * num3) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4), num3, bool_0: false);
				double num6 = num4 - num5 + 180.0;
				bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, num6, bool_0: true);
				bevelLeadPoint_0.LeadInArcCenterPoint = unitPoint;
				bevelLeadPoint_0.LeadInLength = num2;
				bevelLeadPoint_0.LeadInRadius = num3;
				bevelLeadPoint_0.LeadInAngle = num6;
				smethod_41(bevelLeadPoint_0, configuration_0);
				return true;
			}
			bevelLeadPoint_0.IsLeadOutAsArcSelected = true;
			double num7 = smethod_42(idrawObject_0);
			double num8 = 3.0 * num;
			double num9 = 6.28 * num8;
			if (num7 > num9)
			{
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, bevelLeadPoint_0.Type);
				num7 = 1.5 * num + extraOffsetDistance;
			}
			double num10 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LoPointOnShape);
			CloseShapeTool originalSideCloseShape2 = bevelLeadPoint_0.OriginalSideCloseShape;
			IDrawObject originalSideObject2 = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
			double double_2 = -1.0;
			if (originalSideObject2 == curveTool_0)
			{
				double_2 = BevelShapeHelper.smethod_10(originalSideObject2, bevelLeadPoint_0.Type);
			}
			if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
			{
				if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as CurveTool, double_2))
				{
					num10 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
			}
			else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_2))
			{
				num10 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
			double num11 = num7 / (Math.PI * 2.0 * num8) * 360.0;
			UnitPoint unitPoint2 = HitUtil.LineEndpoint(bevelLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num10), num8, bool_0: false);
			double num12 = num10 + num11 + 180.0;
			bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num8, num12, bool_0: true);
			bevelLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
			bevelLeadPoint_0.LeadOutLength = num7;
			bevelLeadPoint_0.LeadOutRadius = num8;
			bevelLeadPoint_0.LeadOutAngle = num12;
			return true;
		}
		if (bool_0)
		{
			bevelLeadPoint_0.IsLeadInAsArcSelected = false;
			double num13 = smethod_42(idrawObject_0);
			double num14 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, bevelLeadPoint_0.LeadInPoint);
			double double_3 = num14;
			bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LiPointOnShape, num13, double_3, bool_0: true);
			bevelLeadPoint_0.LeadInLength = num13;
			bevelLeadPoint_0.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint_0.LeadInPoint, bevelLeadPoint_0.LiloPointOnShape);
			smethod_41(bevelLeadPoint_0, configuration_0);
			return true;
		}
		bevelLeadPoint_0.IsLeadOutAsArcSelected = false;
		double num15 = smethod_42(idrawObject_0);
		double num16 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, bevelLeadPoint_0.LeadOutPoint);
		double double_4 = num16;
		bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LoPointOnShape, num15, double_4, bool_0: true);
		bevelLeadPoint_0.LeadOutLength = num15;
		bevelLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint_0.LeadOutPoint, bevelLeadPoint_0.LiloPointOnShape);
		return true;
	}

	private static bool smethod_14(BevelCuttingType bevelCuttingType_0, BevelLeadPoint bevelLeadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0)
	{
		if (bevelLeadPoint_0 != null && idrawObject_0 != null && idrawObject_1 != null)
		{
			Configuration configuration = Configuration.GetConfiguration();
			return idrawObject_1.ObjectType switch
			{
				CommonEnums.eShape.Curve => smethod_16(bevelCuttingType_0, bevelLeadPoint_0, idrawObject_0, idrawObject_1 as CurveTool, configuration, bool_0), 
				CommonEnums.eShape.Line => smethod_15(bevelCuttingType_0, bevelLeadPoint_0, idrawObject_0, idrawObject_1 as LineTool, configuration, bool_0), 
				_ => false, 
			};
		}
		return false;
	}

	private static bool smethod_15(BevelCuttingType bevelCuttingType_0, BevelLeadPoint bevelLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
	{
		bool flag = true;
		if (bool_0)
		{
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
			{
				flag = false;
			}
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				bevelLeadPoint_0.IsLeadInAsArcSelected = true;
				LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, bevelCuttingType_0);
				double num = smethod_42(idrawObject_0);
				double num2 = num * 5.0 / 6.28;
				double shapeAngle = ShapeHelper.GetShapeAngle(lineTool_0);
				double num3 = num / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool_0: false);
				double num4 = LineHelper.LineAngle(unitPoint, bevelLeadPoint_0.LiPointOnShape);
				double num5 = num4 - num3;
				bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, num5, bool_0: true);
				bevelLeadPoint_0.LeadInArcCenterPoint = unitPoint;
				bevelLeadPoint_0.LeadInLength = num;
				bevelLeadPoint_0.LeadInRadius = num2;
				bevelLeadPoint_0.LeadInAngle = num5;
				smethod_41(bevelLeadPoint_0, configuration_0);
				return true;
			}
			bevelLeadPoint_0.IsLeadOutAsArcSelected = false;
			double num6 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num7 = smethod_42(idrawObject_0);
			double double_ = num6;
			bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LoPointOnShape, num7, double_, bool_0: true);
			bevelLeadPoint_0.LeadOutLength = num7;
			bevelLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, bevelLeadPoint_0.LeadOutPoint);
			return true;
		}
		if (bool_0)
		{
			bevelLeadPoint_0.IsLeadInAsArcSelected = false;
			double num8 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num9 = smethod_42(idrawObject_0);
			double double_2 = num8 + 180.0;
			bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LiPointOnShape, num9, double_2, bool_0: true);
			bevelLeadPoint_0.LeadInLength = num9;
			bevelLeadPoint_0.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint_0.LeadInPoint, bevelLeadPoint_0.LiPointOnShape);
			smethod_41(bevelLeadPoint_0, configuration_0);
			return true;
		}
		bevelLeadPoint_0.IsLeadOutAsArcSelected = true;
		LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, bevelCuttingType_0);
		double num10 = smethod_42(idrawObject_0);
		double num11 = num10 * 5.0 / 6.28;
		double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool_0);
		double num12 = num10 / (Math.PI * 2.0 * num11) * 360.0;
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(bevelLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), num11, bool_0: false);
		double num13 = LineHelper.LineAngle(unitPoint2, bevelLeadPoint_0.LoPointOnShape);
		double num14 = num13 + num12;
		bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num11, num14, bool_0: true);
		bevelLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
		bevelLeadPoint_0.LeadOutLength = num10;
		bevelLeadPoint_0.LeadOutRadius = num11;
		bevelLeadPoint_0.LeadOutAngle = num14;
		return true;
	}

	private static bool smethod_16(BevelCuttingType bevelCuttingType_0, BevelLeadPoint bevelLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
	{
		bool flag = true;
		if (bool_0)
		{
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
			{
				flag = false;
			}
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				bevelLeadPoint_0.IsLeadInAsArcSelected = true;
				double num = smethod_42(idrawObject_0);
				double num2 = num * 5.0 / 6.28;
				double num3 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LiPointOnShape);
				CloseShapeTool originalSideCloseShape = bevelLeadPoint_0.OriginalSideCloseShape;
				IDrawObject originalSideObject = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
				double double_ = -1.0;
				if (originalSideObject == curveTool_0)
				{
					double_ = BevelShapeHelper.smethod_10(originalSideObject, bevelLeadPoint_0.Type);
				}
				if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
				{
					if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
					{
						num3 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
					}
				}
				else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
				{
					num3 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
				double num4 = num / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(bevelLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num3), num2, bool_0: false);
				double num5 = num3 - num4 + 180.0;
				bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, num5, bool_0: true);
				bevelLeadPoint_0.LeadInArcCenterPoint = unitPoint;
				bevelLeadPoint_0.LeadInLength = num;
				bevelLeadPoint_0.LeadInRadius = num2;
				bevelLeadPoint_0.LeadInAngle = num5;
				smethod_41(bevelLeadPoint_0, configuration_0);
				return true;
			}
			bevelLeadPoint_0.IsLeadOutAsArcSelected = false;
			double num6 = smethod_42(idrawObject_0);
			double num7 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, bevelLeadPoint_0.LeadOutPoint);
			double double_2 = num7;
			bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LoPointOnShape, num6, double_2, bool_0: true);
			bevelLeadPoint_0.LeadOutLength = num6;
			bevelLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(bevelLeadPoint_0.LeadOutPoint, bevelLeadPoint_0.LoPointOnShape);
			return true;
		}
		if (bool_0)
		{
			bevelLeadPoint_0.IsLeadInAsArcSelected = false;
			double num8 = smethod_42(idrawObject_0);
			double num9 = LineHelper.LineAngle(bevelLeadPoint_0.LiPointOnShape, bevelLeadPoint_0.LeadInPoint);
			double double_3 = num9;
			bevelLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(bevelLeadPoint_0.LiPointOnShape, num8, double_3, bool_0: true);
			bevelLeadPoint_0.LeadInLength = num8;
			bevelLeadPoint_0.LeadInAngle = LineHelper.LineAngle(bevelLeadPoint_0.LeadInPoint, bevelLeadPoint_0.LiPointOnShape);
			smethod_41(bevelLeadPoint_0, configuration_0);
			return true;
		}
		bevelLeadPoint_0.IsLeadOutAsArcSelected = true;
		double num10 = smethod_42(idrawObject_0);
		double num11 = num10 * 5.0 / 6.28;
		double num12 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, bevelLeadPoint_0.LoPointOnShape);
		CloseShapeTool originalSideCloseShape2 = bevelLeadPoint_0.OriginalSideCloseShape;
		IDrawObject originalSideObject2 = bevelLeadPoint_0.GetOriginalSideObject(curveTool_0);
		double double_4 = -1.0;
		if (originalSideObject2 == curveTool_0)
		{
			double_4 = BevelShapeHelper.smethod_10(originalSideObject2, bevelLeadPoint_0.Type);
		}
		if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
		{
			if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as CurveTool, double_4))
			{
				num12 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
		}
		else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_4))
		{
			num12 = LineHelper.LineAngle(bevelLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
		}
		double num13 = num10 / (Math.PI * 2.0 * num11) * 360.0;
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(bevelLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num12 + 180.0), num11, bool_0: false);
		double num14 = num12 + num13;
		bevelLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num11, num14, bool_0: true);
		bevelLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
		bevelLeadPoint_0.LeadOutLength = num10;
		bevelLeadPoint_0.LeadOutRadius = num11;
		bevelLeadPoint_0.LeadOutAngle = num14;
		return true;
	}

	private static bool smethod_17(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0)
	{
		if (lastCutEdgeLeadPoint_0 != null && idrawObject_0 != null && idrawObject_1 != null)
		{
			Configuration configuration = Configuration.GetConfiguration();
			return idrawObject_1.ObjectType switch
			{
				CommonEnums.eShape.Curve => smethod_19(lastCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1 as CurveTool, configuration, bool_0), 
				CommonEnums.eShape.Line => smethod_18(lastCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1 as LineTool, configuration, bool_0), 
				_ => false, 
			};
		}
		return false;
	}

	private static bool smethod_18(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Line)
		{
			if (bool_0)
			{
				lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
				double num2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
				double num3 = smethod_42(idrawObject_0);
				double double_ = num2 + 180.0;
				lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LiPointOnShape, num3, double_, bool_0: true);
				lastCutEdgeLeadPoint_0.LeadInLength = num3;
				lastCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LeadInPoint, lastCutEdgeLeadPoint_0.LiPointOnShape);
				smethod_41(lastCutEdgeLeadPoint_0, configuration_0);
				return true;
			}
			lastCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = false;
			double num4 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num5 = smethod_42(idrawObject_0);
			double double_2 = num4;
			lastCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LoPointOnShape, num5, double_2, bool_0: true);
			lastCutEdgeLeadPoint_0.LeadOutLength = num5;
			lastCutEdgeLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, lastCutEdgeLeadPoint_0.LeadOutPoint);
			return true;
		}
		if (bool_0)
		{
			lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
			double num6 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num7 = smethod_42(idrawObject_0);
			double num8 = 3.0 * num;
			double num9 = 6.28 * num8;
			if (num7 > num9)
			{
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, lastCutEdgeLeadPoint_0.Type);
				num7 = 2.0 * num + extraOffsetDistance;
			}
			double num10 = num7 / (Math.PI * 2.0 * num8) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num8, bool_0: false);
			double num11 = LineHelper.LineAngle(unitPoint, lastCutEdgeLeadPoint_0.LiPointOnShape) - num10;
			lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num8, num11, bool_0: true);
			lastCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
			lastCutEdgeLeadPoint_0.LeadInLength = num7;
			lastCutEdgeLeadPoint_0.LeadInRadius = num8;
			lastCutEdgeLeadPoint_0.LeadInAngle = num11;
			smethod_41(lastCutEdgeLeadPoint_0, configuration_0);
			return true;
		}
		lastCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = true;
		double num12 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
		double num13 = smethod_42(idrawObject_0);
		double num14 = 3.0 * num;
		double num15 = 6.28 * num14;
		if (num13 > num15)
		{
			double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, lastCutEdgeLeadPoint_0.Type);
			num13 = num + extraOffsetDistance2;
		}
		double num16 = num13 / (Math.PI * 2.0 * num14) * 360.0;
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num12 + 90.0), num14, bool_0: false);
		double num17 = LineHelper.LineAngle(unitPoint2, lastCutEdgeLeadPoint_0.LoPointOnShape) + num16;
		lastCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num14, num17, bool_0: true);
		lastCutEdgeLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
		lastCutEdgeLeadPoint_0.LeadOutLength = num13;
		lastCutEdgeLeadPoint_0.LeadOutRadius = num14;
		lastCutEdgeLeadPoint_0.LeadOutAngle = num17;
		return true;
	}

	private static bool smethod_19(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
				LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, lastCutEdgeLeadPoint_0.Type);
				double num2 = smethod_42(idrawObject_0);
				double num3 = num2 * 5.0 / 6.28;
				double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, lastCutEdgeLeadPoint_0.LiPointOnShape);
				CloseShapeTool originalSideCloseShape = lastCutEdgeLeadPoint_0.OriginalSideCloseShape;
				IDrawObject originalSideObject = lastCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
				if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
				{
					if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool))
					{
						num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
					}
				}
				else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
				{
					num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
				double num5 = num2 / (Math.PI * 2.0 * num3) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4), num3, bool_0: false);
				double num6 = num4 - num5 + 180.0;
				lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, num6, bool_0: true);
				lastCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
				lastCutEdgeLeadPoint_0.LeadInLength = num2;
				lastCutEdgeLeadPoint_0.LeadInRadius = num3;
				lastCutEdgeLeadPoint_0.LeadInAngle = num6;
				smethod_41(lastCutEdgeLeadPoint_0, configuration_0);
				return true;
			}
			lastCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = true;
			double num7 = smethod_42(idrawObject_0);
			double num8 = 3.0 * num;
			double num9 = 6.28 * num8;
			if (num7 > num9)
			{
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, lastCutEdgeLeadPoint_0.Type);
				num7 = 1.5 * num + extraOffsetDistance;
			}
			double num10 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, lastCutEdgeLeadPoint_0.LoPointOnShape);
			CloseShapeTool originalSideCloseShape2 = lastCutEdgeLeadPoint_0.OriginalSideCloseShape;
			IDrawObject originalSideObject2 = lastCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
			if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
			{
				if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as CurveTool))
				{
					num10 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
			}
			else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool))
			{
				num10 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
			double num11 = num7 / (Math.PI * 2.0 * num8) * 360.0;
			UnitPoint unitPoint2 = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num10), num8, bool_0: false);
			double num12 = num10 + num11 + 180.0;
			lastCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num8, num12, bool_0: true);
			lastCutEdgeLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
			lastCutEdgeLeadPoint_0.LeadOutLength = num7;
			lastCutEdgeLeadPoint_0.LeadOutRadius = num8;
			lastCutEdgeLeadPoint_0.LeadOutAngle = num12;
			return true;
		}
		if (bool_0)
		{
			lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
			double num13 = smethod_42(idrawObject_0);
			double num14 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, lastCutEdgeLeadPoint_0.LeadInPoint);
			double double_ = num14;
			lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LiPointOnShape, num13, double_, bool_0: true);
			lastCutEdgeLeadPoint_0.LeadInLength = num13;
			lastCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LeadInPoint, lastCutEdgeLeadPoint_0.LiloPointOnShape);
			smethod_41(lastCutEdgeLeadPoint_0, configuration_0);
			return true;
		}
		lastCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = false;
		double num15 = smethod_42(idrawObject_0);
		double num16 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LoPointOnShape, lastCutEdgeLeadPoint_0.LeadOutPoint);
		double double_2 = num16;
		lastCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LoPointOnShape, num15, double_2, bool_0: true);
		lastCutEdgeLeadPoint_0.LeadOutLength = num15;
		lastCutEdgeLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LeadOutPoint, lastCutEdgeLeadPoint_0.LiloPointOnShape);
		return true;
	}

	private static bool smethod_20(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0)
	{
		if (lastCutEdgeLeadPoint_0 != null && idrawObject_0 != null && idrawObject_1 != null)
		{
			Configuration configuration = Configuration.GetConfiguration();
			return idrawObject_1.ObjectType switch
			{
				CommonEnums.eShape.Curve => smethod_22(lastCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1 as CurveTool, configuration, bool_0), 
				CommonEnums.eShape.Line => smethod_21(lastCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1 as LineTool, configuration, bool_0), 
				_ => false, 
			};
		}
		return false;
	}

	private static bool smethod_21(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: false);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, lastCutEdgeLeadPoint_0.Type);
				double num2 = 3.0 * num;
				double num3 = num2 * 2.0 * 3.14 / 5.0 + extraOffsetDistance;
				double shapeAngle = ShapeHelper.GetShapeAngle(lineTool_0);
				double num4 = num3 / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool_0: false);
				double num5 = LineHelper.LineAngle(unitPoint, lastCutEdgeLeadPoint_0.LiPointOnShape);
				double num6 = num5 - num4;
				lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, num6, bool_0: true);
				lastCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
				lastCutEdgeLeadPoint_0.LeadInLength = num3;
				lastCutEdgeLeadPoint_0.LeadInRadius = num2;
				lastCutEdgeLeadPoint_0.LeadInAngle = num6;
				smethod_41(lastCutEdgeLeadPoint_0, configuration_0);
				return true;
			}
			return false;
		}
		if (bool_0)
		{
			lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
			double num7 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num8 = smethod_42(idrawObject_0);
			double num9 = num8 * 5.0 / 6.28;
			double num10 = num8 / (Math.PI * 2.0 * num9) * 360.0;
			UnitPoint unitPoint2 = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), num9, bool_0: false);
			double num11 = LineHelper.LineAngle(unitPoint2, lastCutEdgeLeadPoint_0.LiPointOnShape) - num10;
			lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num9, num11, bool_0: true);
			lastCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint2;
			lastCutEdgeLeadPoint_0.LeadInLength = num8;
			lastCutEdgeLeadPoint_0.LeadInRadius = num9;
			lastCutEdgeLeadPoint_0.LeadInAngle = num11;
			smethod_41(lastCutEdgeLeadPoint_0, configuration_0);
			return true;
		}
		return false;
	}

	private static bool smethod_22(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: false);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, lastCutEdgeLeadPoint_0.Type);
				double num2 = 3.0 * num;
				double num3 = num2 * 2.0 * 3.14 / 5.0 + extraOffsetDistance;
				double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, lastCutEdgeLeadPoint_0.LiPointOnShape);
				CloseShapeTool originalSideCloseShape = lastCutEdgeLeadPoint_0.OriginalSideCloseShape;
				IDrawObject originalSideObject = lastCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
				if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
				{
					if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool))
					{
						num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
					}
				}
				else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
				{
					num4 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
				double num5 = num3 / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(lastCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4), num2, bool_0: false);
				double num6 = num4 - num5 + 180.0;
				lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, num6, bool_0: true);
				lastCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
				lastCutEdgeLeadPoint_0.LeadInLength = num3;
				lastCutEdgeLeadPoint_0.LeadInRadius = num2;
				lastCutEdgeLeadPoint_0.LeadInAngle = num6;
				smethod_41(lastCutEdgeLeadPoint_0, configuration_0);
				return true;
			}
			return false;
		}
		if (bool_0)
		{
			lastCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
			double num7 = smethod_42(idrawObject_0);
			double num8 = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LiPointOnShape, lastCutEdgeLeadPoint_0.LeadInPoint);
			double double_ = num8;
			lastCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(lastCutEdgeLeadPoint_0.LiPointOnShape, num7, double_, bool_0: true);
			lastCutEdgeLeadPoint_0.LeadInLength = num7;
			lastCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(lastCutEdgeLeadPoint_0.LeadInPoint, lastCutEdgeLeadPoint_0.LiloPointOnShape);
			smethod_41(lastCutEdgeLeadPoint_0, configuration_0);
			return true;
		}
		return false;
	}

	private static bool smethod_23(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				leadPoint_0.IsLeadInAsArcSelected = true;
				double num2 = smethod_42(idrawObject_0);
				double num3 = num2 * 5.0 / 6.28;
				if (num2 != 0.0 && num3 != 0.0)
				{
					if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
					{
						double num4 = num2 / (Math.PI * 2.0 * num3) * 360.0;
						UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians((idrawObject_1 as LineTool).LineParam.Angle + 90.0), num3, bool_0: false);
						double num5 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
						double double_ = num5 - num4;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, double_, bool_0: true);
						leadPoint_0.LeadInArcCenterPoint = unitPoint;
						leadPoint_0.LeadInLength = num2;
						leadPoint_0.LeadInRadius = num3;
					}
					else if (idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
					{
						CurveParameter curveParam = (idrawObject_1 as CurveTool).CurveParam;
						double num6 = LineHelper.LineAngle(curveParam.CenterPoint, leadPoint_0.LiPointOnShape);
						double num7 = BevelShapeHelper.smethod_11(idrawObject_1);
						UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(curveParam.CenterPoint, ConversionHelper.DegressToRadians(num6), curveParam.Radius + num7 + CommonConstants.MMScan, bool_0: false);
						if (closeShapeTool_0.IsPointInside(unitPoint_))
						{
							num6 += 180.0;
						}
						double num8 = num2 / (Math.PI * 2.0 * num3) * 360.0;
						UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num6), num3, bool_0: false);
						double double_2 = num6 - num8 + 180.0;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num3, double_2, bool_0: true);
						leadPoint_0.LeadInArcCenterPoint = unitPoint2;
						leadPoint_0.LeadInLength = num2;
						leadPoint_0.LeadInRadius = num3;
					}
					smethod_41(leadPoint_0, configuration_0);
					return true;
				}
				leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = true;
			double num9 = smethod_42(idrawObject_0);
			double num10 = 3.0 * num;
			double num11 = 6.28 * num10;
			if (num9 > num11)
			{
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, leadPoint_0.Type);
				num9 = 1.5 * num + extraOffsetDistance;
			}
			if (num9 != 0.0 && num10 != 0.0)
			{
				if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
				{
					double num12 = num9 / (Math.PI * 2.0 * num10) * 360.0;
					UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians((idrawObject_1 as LineTool).LineParam.Angle + 90.0), num10, bool_0: false);
					double num13 = LineHelper.LineAngle(unitPoint3, leadPoint_0.LoPointOnShape);
					double double_3 = num13 + num12;
					leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, num10, double_3, bool_0: true);
					leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
					leadPoint_0.LeadOutLength = num9;
					leadPoint_0.LeadOutRadius = num10;
				}
				else if (idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveParameter curveParam2 = (idrawObject_1 as CurveTool).CurveParam;
					double num14 = LineHelper.LineAngle(curveParam2.CenterPoint, leadPoint_0.LoPointOnShape);
					double num15 = BevelShapeHelper.smethod_11(idrawObject_1);
					UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(curveParam2.CenterPoint, ConversionHelper.DegressToRadians(num14), curveParam2.Radius + num15 + CommonConstants.MMScan, bool_0: false);
					if (closeShapeTool_0.IsPointInside(unitPoint_2))
					{
						num14 += 180.0;
					}
					double num16 = num9 / (Math.PI * 2.0 * num10) * 360.0;
					UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num14), num10, bool_0: false);
					double double_4 = num14 + num16 + 180.0;
					leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, num10, double_4, bool_0: true);
					leadPoint_0.LeadOutArcCenterPoint = unitPoint4;
					leadPoint_0.LeadOutLength = num9;
					leadPoint_0.LeadOutRadius = num10;
				}
				return true;
			}
			leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
			leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
			return true;
		}
		if (bool_0)
		{
			leadPoint_0.IsLeadInAsArcSelected = false;
			double num17 = smethod_42(idrawObject_0);
			double num18 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInPoint);
			double double_5 = num18;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num17, double_5, bool_0: true);
			leadPoint_0.LeadInLength = num17;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
			smethod_41(leadPoint_0, configuration_0);
			return true;
		}
		leadPoint_0.IsLeadOutAsArcSelected = false;
		double num19 = smethod_42(idrawObject_0);
		double num20 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
		double double_6 = num20;
		leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num19, double_6, bool_0: true);
		leadPoint_0.LeadOutLength = num19;
		leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LiloPointOnShape);
		return true;
	}

	private static bool smethod_24(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				leadPoint_0.IsLeadInAsArcSelected = false;
				double num2 = 0.0;
				if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
				{
					num2 = ShapeHelper.GetShapeAngle(idrawObject_1);
				}
				else if (idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
				{
					LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(idrawObject_1 as CurveTool, bool_0: true);
					num2 = lineSegmentFragmentFromCurve.LineParam.Angle;
				}
				double double_ = num2 + 90.0;
				double num3 = smethod_42(idrawObject_0);
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num3, double_, bool_0: true);
				leadPoint_0.LeadInLength = num3;
				leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
				smethod_41(leadPoint_0, configuration_0);
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = false;
			double num4 = 0.0;
			if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
			{
				num4 = ShapeHelper.GetShapeAngle(idrawObject_1);
			}
			else if (idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
			{
				LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(idrawObject_1 as CurveTool, bool_0: false);
				num4 = lineSegmentFragmentFromCurve2.LineParam.Angle;
			}
			double double_2 = num4 + 180.0 - 90.0;
			double num5 = smethod_42(idrawObject_0);
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num5, double_2, bool_0: true);
			leadPoint_0.LeadOutLength = num5;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
			return true;
		}
		if (bool_0)
		{
			leadPoint_0.IsLeadInAsArcSelected = true;
			double num6 = smethod_42(idrawObject_0);
			double num7 = num6 * 5.0 / 6.28;
			if (num6 != 0.0 && num7 != 0.0)
			{
				if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
				{
					double num8 = num6 / (Math.PI * 2.0 * num7) * 360.0;
					UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians((idrawObject_1 as LineTool).LineParam.Angle + 90.0), num7, bool_0: false);
					double num9 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
					double double_3 = num9 - num8;
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num7, double_3, bool_0: true);
					leadPoint_0.LeadInArcCenterPoint = unitPoint;
					leadPoint_0.LeadInLength = num6;
					leadPoint_0.LeadInRadius = num7;
				}
				else if (idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveParameter curveParam = (idrawObject_1 as CurveTool).CurveParam;
					double num10 = LineHelper.LineAngle(curveParam.CenterPoint, leadPoint_0.LiPointOnShape);
					double num11 = BevelShapeHelper.smethod_11(idrawObject_1);
					UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(curveParam.CenterPoint, ConversionHelper.DegressToRadians(num10), curveParam.Radius + num11 + CommonConstants.MMScan, bool_0: false);
					if (closeShapeTool_0.IsPointInside(unitPoint_))
					{
						num10 += 180.0;
					}
					double num12 = num6 / (Math.PI * 2.0 * num7) * 360.0;
					UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num10), num7, bool_0: false);
					double double_4 = num10 - num12 + 180.0;
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num7, double_4, bool_0: true);
					leadPoint_0.LeadInArcCenterPoint = unitPoint2;
					leadPoint_0.LeadInLength = num6;
					leadPoint_0.LeadInRadius = num7;
				}
				smethod_41(leadPoint_0, configuration_0);
				return true;
			}
			leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
			leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
			return true;
		}
		leadPoint_0.IsLeadOutAsArcSelected = true;
		double num13 = smethod_42(idrawObject_0);
		double num14 = 3.0 * num;
		double num15 = 6.28 * num14;
		if (num13 > num15)
		{
			double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, leadPoint_0.Type);
			num13 = 1.5 * num + extraOffsetDistance;
		}
		if (num13 != 0.0 && num14 != 0.0)
		{
			if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
			{
				double num16 = num13 / (Math.PI * 2.0 * num14) * 360.0;
				UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians((idrawObject_1 as LineTool).LineParam.Angle + 90.0), num14, bool_0: false);
				double num17 = LineHelper.LineAngle(unitPoint3, leadPoint_0.LoPointOnShape);
				double double_5 = num17 + num16;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, num14, double_5, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
				leadPoint_0.LeadOutLength = num13;
				leadPoint_0.LeadOutRadius = num14;
			}
			else if (idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
			{
				CurveParameter curveParam2 = (idrawObject_1 as CurveTool).CurveParam;
				double num18 = LineHelper.LineAngle(curveParam2.CenterPoint, leadPoint_0.LoPointOnShape);
				double num19 = BevelShapeHelper.smethod_11(idrawObject_1);
				UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(curveParam2.CenterPoint, ConversionHelper.DegressToRadians(num18), curveParam2.Radius + num19 + CommonConstants.MMScan, bool_0: false);
				if (closeShapeTool_0.IsPointInside(unitPoint_2))
				{
					num18 += 180.0;
				}
				double num20 = num13 / (Math.PI * 2.0 * num14) * 360.0;
				UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num18), num14, bool_0: false);
				double double_6 = num18 + num20 + 180.0;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, num14, double_6, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint4;
				leadPoint_0.LeadOutLength = num13;
				leadPoint_0.LeadOutRadius = num14;
			}
			return true;
		}
		leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
		leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
		return true;
	}

	private static bool smethod_25(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return false;
		}
		if (leadPoint_0 == null)
		{
			return false;
		}
		if (idrawObject_0 == null)
		{
			return false;
		}
		if (idrawObject_1 == null)
		{
			return false;
		}
		Configuration configuration = Configuration.GetConfiguration();
		if (bool_0)
		{
			return smethod_27(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_1, configuration);
		}
		return smethod_29(closeShapeTool_0, leadPoint_0, idrawObject_0, idrawObject_1, configuration);
	}

	private static bool smethod_26(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
	{
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		switch (idrawObject_1.ObjectType)
		{
		default:
			return false;
		case CommonEnums.eShape.Curve:
		{
			if (flag)
			{
				leadPoint_0.IsLeadInAsArcSelected = true;
				CurveTool curveTool = idrawObject_1 as CurveTool;
				double num8 = smethod_42(idrawObject_0);
				double double_3 = num8 * 5.0 / 6.28;
				double_3 = smethod_43(double_3, curveTool);
				double num9 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
				if (!closeShapeTool_0.IsPointInside(curveTool.CurveParam.CenterPoint))
				{
					num9 += 180.0;
				}
				leadPoint_0.LeadInRadius = double_3;
				leadPoint_0.LeadInLength = num8;
				bool flag2 = true;
				while (num8 != 0.0 && double_3 != 0.0)
				{
					double num10 = num8 / (Math.PI * 2.0 * double_3) * 360.0;
					UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num9 + 180.0), double_3, bool_0: false);
					double double_4 = num9 - num10;
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_3, double_4, bool_0: true);
					leadPoint_0.LeadInArcCenterPoint = unitPoint2;
					leadPoint_0.LeadInRadius = double_3;
					leadPoint_0.LeadInLength = num8;
					if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag2)
					{
						num9 += 180.0;
						flag2 = false;
						continue;
					}
					smethod_41(leadPoint_0, configuration_0);
					return true;
				}
				leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
				return true;
			}
			leadPoint_0.IsLeadInAsArcSelected = false;
			double num11 = smethod_42(idrawObject_0);
			double num12 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInPoint);
			double double_5 = num12;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num11, double_5, bool_0: true);
			leadPoint_0.LeadInLength = num11;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
			smethod_41(leadPoint_0, configuration_0);
			return true;
		}
		case CommonEnums.eShape.Line:
		{
			if (flag)
			{
				leadPoint_0.IsLeadInAsArcSelected = true;
				LineTool lineTool = idrawObject_1 as LineTool;
				double num = smethod_42(idrawObject_0);
				double num2 = num * 5.0 / 6.28;
				double num3 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
				double num4 = num / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num3 + 90.0), num2, bool_0: false);
				double num5 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
				if (num != 0.0 && num2 != 0.0)
				{
					double double_ = num5 - num4;
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, double_, bool_0: true);
					leadPoint_0.LeadInArcCenterPoint = unitPoint;
					leadPoint_0.LeadInRadius = num2;
					leadPoint_0.LeadInLength = num;
				}
				else
				{
					leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
					leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
				}
				smethod_41(leadPoint_0, configuration_0);
				return true;
			}
			leadPoint_0.IsLeadInAsArcSelected = false;
			double num6 = smethod_42(idrawObject_0);
			double num7 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInPoint);
			double double_2 = num7;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num6, double_2, bool_0: true);
			leadPoint_0.LeadInLength = num6;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
			smethod_41(leadPoint_0, configuration_0);
			return true;
		}
		}
	}

	private static bool smethod_27(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
	{
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			flag = false;
		}
		switch (idrawObject_1.ObjectType)
		{
		default:
			return false;
		case CommonEnums.eShape.Curve:
		{
			if (flag)
			{
				leadPoint_0.IsLeadInAsArcSelected = false;
				double num7 = smethod_42(idrawObject_0);
				LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(idrawObject_1 as CurveTool, bool_0: true);
				double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
				double double_3 = angle + 90.0;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num7, double_3, bool_0: true);
				leadPoint_0.LeadInLength = num7;
				leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
				smethod_41(leadPoint_0, configuration_0);
				return true;
			}
			leadPoint_0.IsLeadInAsArcSelected = true;
			CurveTool curveTool = idrawObject_1 as CurveTool;
			double num8 = smethod_42(idrawObject_0);
			double double_4 = num8 * 5.0 / 6.28;
			double_4 = smethod_43(double_4, curveTool);
			double num9 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
			if (!closeShapeTool_0.IsPointInside(curveTool.CurveParam.CenterPoint))
			{
				num9 += 180.0;
			}
			leadPoint_0.LeadInRadius = double_4;
			leadPoint_0.LeadInLength = num8;
			bool flag2 = true;
			while (num8 != 0.0 && double_4 != 0.0)
			{
				double num10 = num8 / (Math.PI * 2.0 * double_4) * 360.0;
				UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num9 + 180.0), double_4, bool_0: false);
				double double_5 = num9 - num10;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_4, double_5, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint2;
				leadPoint_0.LeadInRadius = double_4;
				leadPoint_0.LeadInLength = num8;
				if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag2)
				{
					num9 += 180.0;
					flag2 = false;
					continue;
				}
				smethod_41(leadPoint_0, configuration_0);
				return true;
			}
			leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
			leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
			return true;
		}
		case CommonEnums.eShape.Line:
		{
			if (flag)
			{
				leadPoint_0.IsLeadInAsArcSelected = false;
				double num = smethod_42(idrawObject_0);
				double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_1);
				double double_ = shapeAngle + 90.0;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_, bool_0: true);
				leadPoint_0.LeadInLength = num;
				leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
				smethod_41(leadPoint_0, configuration_0);
				return true;
			}
			leadPoint_0.IsLeadInAsArcSelected = true;
			LineTool lineTool = idrawObject_1 as LineTool;
			double num2 = smethod_42(idrawObject_0);
			double num3 = num2 * 5.0 / 6.28;
			double num4 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
			double num5 = num2 / (Math.PI * 2.0 * num3) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4 + 90.0), num3, bool_0: false);
			double num6 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
			if (num2 != 0.0 && num3 != 0.0)
			{
				double double_2 = num6 - num5;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, double_2, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint;
				leadPoint_0.LeadInRadius = num3;
				leadPoint_0.LeadInLength = num2;
			}
			else
			{
				leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
			}
			smethod_41(leadPoint_0, configuration_0);
			return true;
		}
		}
	}

	private static bool smethod_28(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: false);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			flag = false;
		}
		switch (idrawObject_1.ObjectType)
		{
		default:
			return false;
		case CommonEnums.eShape.Curve:
		{
			if (flag)
			{
				leadPoint_0.IsLeadOutAsArcSelected = false;
				double num10 = smethod_42(idrawObject_0);
				double num11 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
				double double_3 = num11;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num10, double_3, bool_0: true);
				leadPoint_0.LeadOutLength = num10;
				leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LoPointOnShape);
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = true;
			CurveTool curveTool = idrawObject_1 as CurveTool;
			double num12 = smethod_42(idrawObject_0);
			double double_4 = 3.0 * num;
			double_4 = smethod_43(double_4, curveTool);
			double num13 = 6.28 * double_4;
			if (num12 > num13)
			{
				num12 = CommonConstants.MMScan;
			}
			double num14 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
			if (!closeShapeTool_0.IsPointInside(curveTool.CurveParam.CenterPoint))
			{
				num14 += 180.0;
			}
			leadPoint_0.LeadOutRadius = double_4;
			leadPoint_0.LeadOutLength = num12;
			bool flag2 = true;
			while (num12 != 0.0 && double_4 != 0.0)
			{
				double num15 = num12 / (Math.PI * 2.0 * double_4) * 360.0;
				UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num14 + 180.0), double_4, bool_0: false);
				double double_5 = num14 + num15;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_4, double_5, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
				leadPoint_0.LeadOutRadius = double_4;
				leadPoint_0.LeadOutLength = num12;
				if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag2)
				{
					num14 += 180.0;
					flag2 = false;
					continue;
				}
				return true;
			}
			leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
			leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
			return true;
		}
		case CommonEnums.eShape.Line:
		{
			if (flag)
			{
				leadPoint_0.IsLeadOutAsArcSelected = false;
				double num2 = smethod_42(idrawObject_0);
				double num3 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
				double double_ = num3;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num2, double_, bool_0: true);
				leadPoint_0.LeadOutLength = num2;
				leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LeadOutPoint, leadPoint_0.LoPointOnShape);
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = true;
			LineTool lineTool = idrawObject_1 as LineTool;
			double num4 = smethod_42(idrawObject_0);
			double num5 = 3.0 * num;
			double num6 = 6.28 * num5;
			if (num4 > num6)
			{
				num4 = CommonConstants.MMScan;
			}
			double num7 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
			double num8 = num4 / (Math.PI * 2.0 * num5) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), num5, bool_0: false);
			double num9 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
			if (num4 != 0.0 && num5 != 0.0)
			{
				double double_2 = num9 + num8;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, num5, double_2, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint;
				leadPoint_0.LeadOutRadius = num5;
				leadPoint_0.LeadOutLength = num4;
			}
			else
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
			}
			return true;
		}
		}
	}

	private static bool smethod_29(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, Configuration configuration_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: false);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			flag = false;
		}
		switch (idrawObject_1.ObjectType)
		{
		default:
			return false;
		case CommonEnums.eShape.Curve:
		{
			if (flag)
			{
				leadPoint_0.IsLeadOutAsArcSelected = false;
				double num9 = smethod_42(idrawObject_0);
				LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(idrawObject_1 as CurveTool, bool_0: false);
				double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
				double double_3 = angle + 180.0 - 90.0;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num9, double_3, bool_0: true);
				leadPoint_0.LeadOutLength = num9;
				leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = true;
			CurveTool curveTool = idrawObject_1 as CurveTool;
			double num10 = smethod_42(idrawObject_0);
			double double_4 = 3.0 * num;
			double_4 = smethod_43(double_4, curveTool);
			double num11 = 6.28 * double_4;
			if (num10 > num11)
			{
				num10 = CommonConstants.MMScan;
			}
			double num12 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
			if (!closeShapeTool_0.IsPointInside(curveTool.CurveParam.CenterPoint))
			{
				num12 += 180.0;
			}
			leadPoint_0.LeadOutRadius = double_4;
			leadPoint_0.LeadOutLength = num10;
			bool flag2 = true;
			while (num10 != 0.0 && double_4 != 0.0)
			{
				double num13 = num10 / (Math.PI * 2.0 * double_4) * 360.0;
				UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num12 + 180.0), double_4, bool_0: false);
				double double_5 = num12 + num13;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_4, double_5, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
				leadPoint_0.LeadOutRadius = double_4;
				leadPoint_0.LeadOutLength = num10;
				if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag2)
				{
					num12 += 180.0;
					flag2 = false;
					continue;
				}
				return true;
			}
			leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
			leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
			return true;
		}
		case CommonEnums.eShape.Line:
		{
			if (flag)
			{
				leadPoint_0.IsLeadOutAsArcSelected = false;
				double num2 = smethod_42(idrawObject_0);
				double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_1);
				double double_ = shapeAngle + 180.0 - 90.0;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num2, double_, bool_0: true);
				leadPoint_0.LeadOutLength = num2;
				leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
				return true;
			}
			leadPoint_0.IsLeadOutAsArcSelected = true;
			LineTool lineTool = idrawObject_1 as LineTool;
			double num3 = smethod_42(idrawObject_0);
			double num4 = 3.0 * num;
			double num5 = 6.28 * num4;
			if (num3 > num5)
			{
				num3 = CommonConstants.MMScan;
			}
			double num6 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
			double num7 = num3 / (Math.PI * 2.0 * num4) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num4, bool_0: false);
			double num8 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
			if (num3 != 0.0 && num4 != 0.0)
			{
				double double_2 = num8 + num7;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, num4, double_2, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint;
				leadPoint_0.LeadOutRadius = num4;
				leadPoint_0.LeadOutLength = num3;
			}
			else
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
			}
			return true;
		}
		}
	}

	private static bool smethod_30(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadSettings leadSettings_0, bool bool_0, bool bool_1, bool bool_2)
	{
		Configuration configuration = Configuration.GetConfiguration();
		if (bool_0)
		{
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
			{
				LineTool lineTool = idrawObject_0 as LineTool;
				double double_ = leadSettings_0.OuterLeadInArcLength;
				double num = leadSettings_0.OuterLeadInArcRadius;
				if (!bool_1)
				{
					double_ = leadSettings_0.InnerLeadInArcLength;
					num = leadSettings_0.InnerLeadInArcRadius;
				}
				if (bool_2)
				{
					double num2 = 6.28 * num;
					double length = lineTool.LineParam.Length;
					if (length < num2)
					{
						double_ = length;
					}
				}
				return smethod_31(closeShapeTool_0, leadPoint_0, idrawObject_1, double_, num, bool_1, configuration);
			}
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
			{
				ArcTool arcTool = idrawObject_0 as ArcTool;
				double double_2 = leadSettings_0.OuterLeadInLength;
				double double_3 = leadSettings_0.OuterLeadInAngle;
				if (!bool_1)
				{
					double_2 = leadSettings_0.InnerLeadInLength;
					double_3 = leadSettings_0.InnerLeadInAngle;
				}
				if (bool_2)
				{
					double_2 = ArcHelper.GetArcLenght(arcTool.ArcParam);
				}
				return smethod_32(closeShapeTool_0, leadPoint_0, idrawObject_1, double_2, double_3, bool_1, configuration);
			}
		}
		else
		{
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
			{
				LineTool lineTool2 = idrawObject_0 as LineTool;
				double double_4 = leadSettings_0.OuterLeadOutArcLength;
				double num3 = leadSettings_0.OuterLeadOutArcRadius;
				if (!bool_1)
				{
					double_4 = leadSettings_0.InnerLeadOutArcLength;
					num3 = leadSettings_0.InnerLeadOutArcRadius;
				}
				if (bool_2)
				{
					double num4 = 6.28 * num3;
					double length2 = lineTool2.LineParam.Length;
					if (length2 < num4)
					{
						double_4 = length2;
					}
				}
				return smethod_33(closeShapeTool_0, leadPoint_0, idrawObject_1, double_4, num3, bool_1);
			}
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
			{
				ArcTool arcTool2 = idrawObject_0 as ArcTool;
				double double_5 = leadSettings_0.OuterLeadOutLength;
				double double_6 = leadSettings_0.OuterLeadOutAngle;
				if (!bool_1)
				{
					double_5 = leadSettings_0.InnerLeadOutLength;
					double_6 = leadSettings_0.InnerLeadOutAngle;
				}
				if (bool_2)
				{
					double_5 = ArcHelper.GetArcLenght(arcTool2.ArcParam);
				}
				return smethod_34(closeShapeTool_0, leadPoint_0, idrawObject_1, double_5, double_6, bool_1);
			}
		}
		return false;
	}

	private static bool smethod_31(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, double double_0, double double_1, bool bool_0, Configuration configuration_0)
	{
		if (double_0 != 0.0 && double_1 != 0.0)
		{
			leadPoint_0.IsLeadInAsArcSelected = true;
			UnitPoint unitPoint = leadPoint_0.LiloPointOnShape;
			if (leadPoint_0.IsLiloPointOnShapeDifferent)
			{
				unitPoint = leadPoint_0.LiPointOnShape;
			}
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
			{
				double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
				double num = double_0 / (Math.PI * 2.0 * double_1) * 360.0;
				UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_1, bool_0: false);
				double num2 = LineHelper.LineAngle(unitPoint2, unitPoint);
				double double_2 = num2 - num;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_1, double_2, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint2;
				leadPoint_0.LeadInRadius = double_1;
				leadPoint_0.LeadInLength = double_0;
			}
			else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
			{
				CurveTool curveTool = idrawObject_0 as CurveTool;
				double num3 = double_0 / (Math.PI * 2.0 * double_1) * 360.0;
				double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
				if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
				{
					num4 = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
				}
				UnitPoint unitPoint3 = HitUtil.LineEndpoint(unitPoint, bool_0 ? ConversionHelper.DegressToRadians(num4) : ConversionHelper.DegressToRadians(num4 + 180.0), double_1, bool_0: false);
				double double_3 = (bool_0 ? (num4 - num3 + 180.0) : (num4 - num3));
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, double_1, double_3, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint3;
				leadPoint_0.LeadInRadius = double_1;
				leadPoint_0.LeadInLength = double_0;
			}
			smethod_41(leadPoint_0, configuration_0);
			return true;
		}
		return false;
	}

	private static bool smethod_32(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, double double_0, double double_1, bool bool_0, Configuration configuration_0)
	{
		if (double_0 == 0.0)
		{
			return false;
		}
		leadPoint_0.IsLeadInAsArcSelected = false;
		UnitPoint unitPoint = leadPoint_0.LiloPointOnShape;
		if (leadPoint_0.IsLiloPointOnShapeDifferent)
		{
			unitPoint = leadPoint_0.LiPointOnShape;
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
			double double_2 = shapeAngle + 180.0 - double_1;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_0, double_2, bool_0: true);
			leadPoint_0.LeadInLength = double_0;
			leadPoint_0.LeadInAngle = double_1;
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveTool curveTool = idrawObject_0 as CurveTool;
			double num = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
			if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
			{
				num = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
			}
			double num2 = 0.0;
			num2 = ((!bool_0) ? (num - 90.0 - double_1) : (num + 90.0 - double_1));
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_0, num2, bool_0: true);
			leadPoint_0.LeadInLength = double_0;
			leadPoint_0.LeadInAngle = double_1;
		}
		smethod_41(leadPoint_0, configuration_0);
		return true;
	}

	private static bool smethod_33(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, double double_0, double double_1, bool bool_0)
	{
		if (double_0 != 0.0 && double_1 != 0.0)
		{
			leadPoint_0.IsLeadOutAsArcSelected = true;
			UnitPoint unitPoint = leadPoint_0.LiloPointOnShape;
			if (leadPoint_0.IsLiloPointOnShapeDifferent)
			{
				unitPoint = leadPoint_0.LoPointOnShape;
			}
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
			{
				double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
				double num = double_0 / (Math.PI * 2.0 * double_1) * 360.0;
				UnitPoint unitPoint2 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_1, bool_0: false);
				double num2 = LineHelper.LineAngle(unitPoint2, unitPoint);
				double double_2 = num2 + num;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_1, double_2, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
				leadPoint_0.LeadOutRadius = double_1;
				leadPoint_0.LeadOutLength = double_0;
			}
			else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
			{
				CurveTool curveTool = idrawObject_0 as CurveTool;
				double num3 = double_0 / (Math.PI * 2.0 * double_1) * 360.0;
				double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
				if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
				{
					num4 = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
				}
				UnitPoint unitPoint3 = HitUtil.LineEndpoint(unitPoint, bool_0 ? ConversionHelper.DegressToRadians(num4) : ConversionHelper.DegressToRadians(num4 + 180.0), double_1, bool_0: false);
				double double_3 = (bool_0 ? (num4 + num3 + 180.0) : (num4 + num3));
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_1, double_3, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
				leadPoint_0.LeadOutRadius = double_1;
				leadPoint_0.LeadOutLength = double_0;
			}
			return true;
		}
		return false;
	}

	private static bool smethod_34(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, IDrawObject idrawObject_0, double double_0, double double_1, bool bool_0)
	{
		if (double_0 == 0.0)
		{
			return false;
		}
		leadPoint_0.IsLeadOutAsArcSelected = false;
		UnitPoint unitPoint = leadPoint_0.LiloPointOnShape;
		if (leadPoint_0.IsLiloPointOnShapeDifferent)
		{
			unitPoint = leadPoint_0.LoPointOnShape;
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
			double num = shapeAngle + double_1;
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_0, num, bool_0: true);
			leadPoint_0.LeadOutLength = double_0;
			leadPoint_0.LeadOutAngle = num;
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveTool curveTool = idrawObject_0 as CurveTool;
			double num2 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint);
			if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
			{
				num2 = LineHelper.LineAngle(unitPoint, curveTool.CurveParam.CenterPoint);
			}
			double num3 = 0.0;
			num3 = ((!bool_0) ? (num2 + 90.0 + double_1) : (num2 - 90.0 + double_1));
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_0, num3, bool_0: true);
			leadPoint_0.LeadOutLength = double_0;
			leadPoint_0.LeadOutAngle = num3;
		}
		return true;
	}

	private static bool smethod_35(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0)
	{
		if (cutEdgeNotCutEdgeLeadPoint_0 == null)
		{
			return false;
		}
		if (idrawObject_0 == null)
		{
			return false;
		}
		if (idrawObject_1 == null)
		{
			return false;
		}
		Configuration configuration = Configuration.GetConfiguration();
		return idrawObject_1.ObjectType switch
		{
			CommonEnums.eShape.Curve => smethod_37(cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1 as CurveTool, configuration, bool_0), 
			CommonEnums.eShape.Line => smethod_36(cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1 as LineTool, configuration, bool_0), 
			_ => false, 
		};
	}

	private static bool smethod_36(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Line)
		{
			if (bool_0)
			{
				cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
				double num2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
				double num3 = smethod_42(idrawObject_0);
				double double_ = num2 + 180.0;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, num3, double_, bool_0: true);
				cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num3;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape);
				smethod_41(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
				return true;
			}
			cutEdgeNotCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = false;
			double num4 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num5 = smethod_42(idrawObject_0);
			double double_2 = num4;
			cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, num5, double_2, bool_0: true);
			cutEdgeNotCutEdgeLeadPoint_0.LeadOutLength = num5;
			cutEdgeNotCutEdgeLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint);
			return true;
		}
		if (bool_0)
		{
			cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
			double num6 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num7 = smethod_42(idrawObject_0);
			double num8 = 3.0 * num;
			double num9 = 6.28 * num8;
			if (num7 > num9)
			{
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
				num7 = 2.0 * num + extraOffsetDistance;
			}
			double num10 = num7 / (Math.PI * 2.0 * num8) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), num8, bool_0: false);
			double num11 = LineHelper.LineAngle(unitPoint, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape) - num10;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num8, num11, bool_0: true);
			cutEdgeNotCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num7;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInRadius = num8;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = num11;
			smethod_41(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
			return true;
		}
		cutEdgeNotCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = true;
		double num12 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
		double num13 = smethod_42(idrawObject_0);
		double num14 = 3.0 * num;
		double num15 = 6.28 * num14;
		if (num13 > num15)
		{
			double extraOffsetDistance2 = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
			num13 = num + extraOffsetDistance2;
		}
		double num16 = num13 / (Math.PI * 2.0 * num14) * 360.0;
		UnitPoint unitPoint2 = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num12 + 90.0), num14, bool_0: false);
		double num17 = LineHelper.LineAngle(unitPoint2, cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape) + num16;
		cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num14, num17, bool_0: true);
		cutEdgeNotCutEdgeLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
		cutEdgeNotCutEdgeLeadPoint_0.LeadOutLength = num13;
		cutEdgeNotCutEdgeLeadPoint_0.LeadOutRadius = num14;
		cutEdgeNotCutEdgeLeadPoint_0.LeadOutAngle = num17;
		return true;
	}

	private static bool smethod_37(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: true);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
				LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
				double num2 = smethod_42(idrawObject_0);
				double num3 = num2 * 5.0 / 6.28;
				double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape);
				CloseShapeTool originalSideCloseShape = cutEdgeNotCutEdgeLeadPoint_0.OriginalSideCloseShape;
				IDrawObject originalSideObject = cutEdgeNotCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
				if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
				{
					if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool))
					{
						num4 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
					}
				}
				else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
				{
					num4 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
				double num5 = num2 / (Math.PI * 2.0 * num3) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4), num3, bool_0: false);
				double num6 = num4 - num5 + 180.0;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num3, num6, bool_0: true);
				cutEdgeNotCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num2;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInRadius = num3;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = num6;
				smethod_41(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
				return true;
			}
			cutEdgeNotCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = true;
			double num7 = smethod_42(idrawObject_0);
			double num8 = 3.0 * num;
			double num9 = 6.28 * num8;
			if (num7 > num9)
			{
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
				num7 = 1.5 * num + extraOffsetDistance;
			}
			double num10 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape);
			CloseShapeTool originalSideCloseShape2 = cutEdgeNotCutEdgeLeadPoint_0.OriginalSideCloseShape;
			IDrawObject originalSideObject2 = cutEdgeNotCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
			if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
			{
				if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as CurveTool))
				{
					num10 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
			}
			else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool))
			{
				num10 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
			double num11 = num7 / (Math.PI * 2.0 * num8) * 360.0;
			UnitPoint unitPoint2 = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num10), num8, bool_0: false);
			double num12 = num10 + num11 + 180.0;
			cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num8, num12, bool_0: true);
			cutEdgeNotCutEdgeLeadPoint_0.LeadOutArcCenterPoint = unitPoint2;
			cutEdgeNotCutEdgeLeadPoint_0.LeadOutLength = num7;
			cutEdgeNotCutEdgeLeadPoint_0.LeadOutRadius = num8;
			cutEdgeNotCutEdgeLeadPoint_0.LeadOutAngle = num12;
			return true;
		}
		if (bool_0)
		{
			cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
			double num13 = smethod_42(idrawObject_0);
			double num14 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint);
			double double_ = num14;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, num13, double_, bool_0: true);
			cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num13;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint, cutEdgeNotCutEdgeLeadPoint_0.LiloPointOnShape);
			smethod_41(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
			return true;
		}
		cutEdgeNotCutEdgeLeadPoint_0.IsLeadOutAsArcSelected = false;
		double num15 = smethod_42(idrawObject_0);
		double num16 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint);
		double double_2 = num16;
		cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint_0.LoPointOnShape, num15, double_2, bool_0: true);
		cutEdgeNotCutEdgeLeadPoint_0.LeadOutLength = num15;
		cutEdgeNotCutEdgeLeadPoint_0.LeadOutAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LeadOutPoint, cutEdgeNotCutEdgeLeadPoint_0.LiloPointOnShape);
		return true;
	}

	private static bool smethod_38(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0)
	{
		if (cutEdgeNotCutEdgeLeadPoint_0 != null && idrawObject_0 != null && idrawObject_1 != null)
		{
			Configuration configuration = Configuration.GetConfiguration();
			return idrawObject_1.ObjectType switch
			{
				CommonEnums.eShape.Curve => smethod_40(cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1 as CurveTool, configuration, bool_0), 
				CommonEnums.eShape.Line => smethod_39(cutEdgeNotCutEdgeLeadPoint_0, idrawObject_0, idrawObject_1 as LineTool, configuration, bool_0), 
				_ => false, 
			};
		}
		return false;
	}

	private static bool smethod_39(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, IDrawObject idrawObject_0, LineTool lineTool_0, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: false);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(lineTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
				double num2 = 3.0 * num;
				double num3 = num2 * 2.0 * 3.14 / 5.0 + extraOffsetDistance;
				double shapeAngle = ShapeHelper.GetShapeAngle(lineTool_0);
				double num4 = num3 / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool_0: false);
				double num5 = LineHelper.LineAngle(unitPoint, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape);
				double num6 = num5 - num4;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, num6, bool_0: true);
				cutEdgeNotCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num3;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInRadius = num2;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = num6;
				smethod_41(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
				return true;
			}
			return false;
		}
		if (bool_0)
		{
			cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
			double num7 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
			double num8 = smethod_42(idrawObject_0);
			double num9 = num8 * 5.0 / 6.28;
			double num10 = num8 / (Math.PI * 2.0 * num9) * 360.0;
			UnitPoint unitPoint2 = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), num9, bool_0: false);
			double num11 = LineHelper.LineAngle(unitPoint2, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape) - num10;
			num11 = num7 + 90.0;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num9, num11, bool_0: true);
			cutEdgeNotCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint2;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num8;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInRadius = num9;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = num11;
			smethod_41(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
			return true;
		}
		return false;
	}

	private static bool smethod_40(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, IDrawObject idrawObject_0, CurveTool curveTool_0, Configuration configuration_0, bool bool_0)
	{
		double num = Class208.smethod_1(configuration_0, bool_0: false);
		bool flag = true;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			flag = false;
		}
		if (flag)
		{
			if (bool_0)
			{
				cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = true;
				double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(curveTool_0, cutEdgeNotCutEdgeLeadPoint_0.Type);
				double num2 = 3.0 * num;
				double num3 = num2 * 2.0 * 3.14 / 5.0 + extraOffsetDistance;
				double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape);
				num4 += 180.0;
				CloseShapeTool originalSideCloseShape = cutEdgeNotCutEdgeLeadPoint_0.OriginalSideCloseShape;
				IDrawObject originalSideObject = cutEdgeNotCutEdgeLeadPoint_0.GetOriginalSideObject(curveTool_0);
				if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
				{
					if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool))
					{
						num4 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
					}
				}
				else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool))
				{
					num4 = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
				double num5 = num3 / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4), num2, bool_0: false);
				double num6 = num4 - num5 + 180.0;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, num6, bool_0: true);
				cutEdgeNotCutEdgeLeadPoint_0.LeadInArcCenterPoint = unitPoint;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num3;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInRadius = num2;
				cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = num6;
				smethod_41(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
				return true;
			}
			return false;
		}
		if (bool_0)
		{
			LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
			cutEdgeNotCutEdgeLeadPoint_0.IsLeadInAsArcSelected = false;
			double num7 = smethod_42(idrawObject_0);
			LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint);
			double double_ = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(cutEdgeNotCutEdgeLeadPoint_0.LiPointOnShape, num7, double_, bool_0: true);
			cutEdgeNotCutEdgeLeadPoint_0.LeadInLength = num7;
			cutEdgeNotCutEdgeLeadPoint_0.LeadInAngle = LineHelper.LineAngle(cutEdgeNotCutEdgeLeadPoint_0.LeadInPoint, cutEdgeNotCutEdgeLeadPoint_0.LiloPointOnShape);
			smethod_41(cutEdgeNotCutEdgeLeadPoint_0, configuration_0);
			return true;
		}
		return false;
	}

	private static void smethod_41(LeadPoint leadPoint_0, Configuration configuration_0)
	{
		if (LeadHelper.smethod_108(leadPoint_0))
		{
			LeadHelper.smethod_110(leadPoint_0, Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead), configuration_0.IsLaserMachine);
		}
	}

	internal static double smethod_42(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return 0.0;
		}
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			CurveParameter curveParameter = idrawObject_0.ShapeParam as CurveParameter;
			return PointHelper.Distance(curveParameter.StartPoint, curveParameter.EndPoint, bool_0: true);
		}
		case CommonEnums.eShape.Line:
			return (idrawObject_0 as LineTool).LineParam.Length;
		default:
			return 0.0;
		case CommonEnums.eShape.Arc:
		{
			ArcParameter arcParameter = idrawObject_0.ShapeParam as ArcParameter;
			return PointHelper.Distance(arcParameter.StartPoint, arcParameter.EndPoint, bool_0: true);
		}
		}
	}

	public static ArcTool GetLeadArcFromLeadLine(LineTool lineTool_0, double double_0, double double_1, double double_2, bool bool_0)
	{
		double num = Math.Sqrt(double_0 * double_0 + double_0 * double_0 - 2.0 * double_0 * double_0 * Math.Cos(ConversionHelper.DegressToRadians(double_2)));
		double num2 = lineTool_0.LineParam.Angle;
		UnitPoint unitPoint = lineTool_0.LineParam.StartPoint;
		if (bool_0)
		{
			unitPoint = lineTool_0.LineParam.EndPoint;
			num2 += 180.0;
		}
		UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(num2), num, bool_0: false);
		double num3 = num / 2.0;
		double double_3 = Math.Sqrt(double_0 * double_0 - num3 * num3);
		double double_4 = num2 + 90.0;
		if (bool_0)
		{
			double_4 = num2 - 90.0;
		}
		UnitPoint unitPoint_ = LineHelper.LineMidpoint(unitPoint, unitPoint2);
		UnitPoint c = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(double_4), double_3, bool_0: false);
		ArcTool arcTool = null;
		if (bool_0)
		{
			return ArcTool.GetArc(new ArcParameter(c, double_0, unitPoint2, unitPoint, CommonEnums.eArc3PDirection.kCCW));
		}
		return ArcTool.GetArc(new ArcParameter(c, double_0, unitPoint, unitPoint2, CommonEnums.eArc3PDirection.kCCW));
	}

	private static double smethod_43(double double_0, IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return double_0;
		}
		double num = Class208.smethod_14(idrawObject_0);
		double num2 = num * 2.0;
		if (num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
		{
			double_0 = num2 / 4.0;
		}
		return double_0;
	}
}
