using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead;

[Serializable]
[ProtoContract]
public class InnerCloseShapeLeadPoint : CloseShapeLeadPoint
{
	[CompilerGenerated]
	private sealed class Class1648
	{
		public List<IDrawObject> list_0;
	}

	[CompilerGenerated]
	private sealed class Class1649
	{
		public Class1648 class1648_0;

		public int int_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id == class1648_0.list_0[int_0].Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1650
	{
		public List<IDrawObject> list_0;
	}

	[CompilerGenerated]
	private sealed class Class1651
	{
		public Class1650 class1650_0;

		public int int_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id == class1650_0.list_0[int_0].Id;
		}
	}

	private static LeadPoint mOldLeadPoint { get; set; }

	public InnerCloseShapeLeadPoint()
	{
	}

	public InnerCloseShapeLeadPoint(LeadPoint leadPoint_0)
		: base(leadPoint_0)
	{
	}

	public InnerCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0)
		: base(newLeadPointInput_0.GetLeadSettings(), bool_0: true)
	{
		CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
		List<CAMShapeTool> nestedShapes = newLeadPointInput_0.NestedShapes;
		bool isAllowedToValidate = newLeadPointInput_0.IsAllowedToValidate;
		OriginalDrawObject = closeShapeTool;
		DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool, newLeadPointInput_0.NestedShapes);
		bool bool_ = LeadPoint.smethod_3(closeShapeTool);
		CamShape = targetCamShape;
		IsOuterLead = false;
		bool useManualLeadInLeadOutSettings = newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings;
		bool flag = false;
		newLeadPointInput_0.IsValid = ((!useManualLeadInLeadOutSettings) ? LeadStrategyHelper.GetInnerCloseShapeLeadPoint(newLeadPointInput_0.BevelType, this, nestedShapes, newLeadPointInput_0.Configuration, newLeadPointInput_0.WarnIntersectionAction, isAllowedToValidate, newLeadPointInput_0.CanUseAlternativeLeadSettings, bool_) : ManualLeadStrategyHelper.GetInnerCloseShapeLeadPoint(this, nestedShapes, isAllowedToValidate, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction, bool_));
		newLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
		if ((!newLeadPointInput_0.IsValid) ?? false)
		{
			throw new LeadPointFailedException();
		}
	}

	public InnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0 = false)
	{
		CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
		List<CAMShapeTool> nestedShapes = updateLeadPointInput_0.NestedShapes;
		bool isAllowedToValidate = updateLeadPointInput_0.IsAllowedToValidate;
		OriginalDrawObject = closeShapeTool;
		DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
		CamShape = targetCamShape;
		IsOuterLead = false;
		bool useManualLeadInLeadOutSettings = updateLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings;
		bool flag = false;
		if (!bool_0)
		{
			flag = ((!useManualLeadInLeadOutSettings) ? LeadStrategyHelper.GetInnerCloseShapeLeadPoint(updateLeadPointInput_0.BevelType, this, nestedShapes, updateLeadPointInput_0.Configuration, updateLeadPointInput_0.WarnIntersectionAction, isAllowedToValidate, bool_1: false) : ManualLeadStrategyHelper.GetInnerCloseShapeLeadPoint(this, nestedShapes, isAllowedToValidate, bool_1: false, updateLeadPointInput_0.WarnIntersectionAction));
		}
		else
		{
			mOldLeadPoint = updateLeadPointInput_0.OldLeadPoint;
			if (mOldLeadPoint.IsModified)
			{
				CopyValuesFromLeadPoint(mOldLeadPoint);
			}
			LiloPointOnShape = updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape;
			SetManualCuttingDirectionSettings(updateLeadPointInput_0);
			LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
			flag = LeadStrategyHelper.GetInnerCloseShapeLeadPointForObjects(updateLeadPointInput_0, this, nestedShapes, updateLeadPointInput_0.Configuration, updateLeadPointInput_0.WarnIntersectionAction, updateLeadPointInput_0.IsAllowedToValidate, bool_1: false);
			mOldLeadPoint = null;
		}
		updateLeadPointInput_0.IsValid = flag;
		updateLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
		if ((!updateLeadPointInput_0.IsValid) ?? false)
		{
			throw new LeadPointFailedException();
		}
	}

	public InnerCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
		: base(newLeadPointInput_0.GetLeadSettings(), bool_0: true)
	{
		CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
		List<CAMShapeTool> nestedShapes = newLeadPointInput_0.NestedShapes;
		bool isAllowedToValidate = newLeadPointInput_0.IsAllowedToValidate;
		OriginalDrawObject = closeShapeTool;
		DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
		CamShape = targetCamShape;
		IsOuterLead = false;
		bool innerCloseShapeLeadPoint = LeadStrategyHelper.GetInnerCloseShapeLeadPoint(newLeadPointInput_0.BevelType, this, null, nestedShapes, int_0, unitPoint_0, newLeadPointInput_0.Configuration, newLeadPointInput_0.WarnIntersectionAction, isAllowedToValidate, newLeadPointInput_0.CanUseAlternativeLeadSettings);
		newLeadPointInput_0.IsValid = innerCloseShapeLeadPoint;
		newLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
		if ((!newLeadPointInput_0.IsValid) ?? false)
		{
			throw new LeadPointFailedException();
		}
	}

	public InnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
	{
		CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
		List<CAMShapeTool> nestedShapes = updateLeadPointInput_0.NestedShapes;
		bool isAllowedToValidate = updateLeadPointInput_0.IsAllowedToValidate;
		OriginalDrawObject = closeShapeTool;
		DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
		CamShape = targetCamShape;
		IsOuterLead = false;
		mOldLeadPoint = updateLeadPointInput_0.OldLeadPoint;
		bool innerCloseShapeLeadPoint = LeadStrategyHelper.GetInnerCloseShapeLeadPoint(updateLeadPointInput_0.BevelType, this, mOldLeadPoint, nestedShapes, int_0, unitPoint_0, updateLeadPointInput_0.Configuration, updateLeadPointInput_0.WarnIntersectionAction, isAllowedToValidate, bool_1: false);
		mOldLeadPoint = null;
		updateLeadPointInput_0.IsValid = innerCloseShapeLeadPoint;
		updateLeadPointInput_0.IsAllowedToValidate = isAllowedToValidate;
		if ((!updateLeadPointInput_0.IsValid) ?? false)
		{
			throw new LeadPointFailedException();
		}
	}

	public InnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, double double_0)
		: base(updateLeadPointInput_0, bool_0: true, double_0)
	{
	}

	public InnerCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput_0, double double_0)
		: base(newLeadPointManuallyInput_0, bool_0: true, double_0)
	{
	}

	protected override LeadPoint CloneMember()
	{
		return new InnerCloseShapeLeadPoint(this);
	}

	private static bool smethod_28(UnitPoint[] unitPoint_0, LeadPoint leadPoint_0, List<CAMShapeTool> list_0, bool bool_0)
	{
		CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
		double leadInAngle = leadPoint_0.LeadInAngle;
		double leadOutAngle = leadPoint_0.LeadOutAngle;
		double leadInLength = leadPoint_0.LeadInLength;
		double leadOutLength = leadPoint_0.LeadOutLength;
		double leadInRadius = leadPoint_0.LeadInRadius;
		double leadOutRadius = leadPoint_0.LeadOutRadius;
		double leadInLength2 = leadPoint_0.LeadInLength;
		double leadOutLength2 = leadPoint_0.LeadOutLength;
		bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
		bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
		List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
		ShapeHelper.ConnectShapes(ref list_1);
		if (ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop }) == CommonEnums.eArc3PDirection.kCW)
		{
			ShapeHelper.ReverseShapes(ref list_1);
		}
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_1);
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
		int count = list_1.Count;
		List<IDrawObject> list_2 = CuttingOrderHelper.GetBottomRightObjects(closeShapeTool_, list_1);
		list_2 = list_2.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking).ToList();
		if (list_2.Count == 0)
		{
			list_2 = list_1;
		}
		count = list_2.Count;
		int int_0;
		for (int_0 = 0; int_0 < count; int_0++)
		{
			int num = closeShapeTool.CloseShapeParam.DrawingObjects.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id == list_2[int_0].Id);
			IDrawObject drawObject = list_1[num];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool = (CurveTool)drawObject;
				double num9 = curveTool.CurveParam.GetCurveBisectorAngle();
				UnitPoint arcCenter = curveTool.CurveParam.ArcCenter;
				leadPoint_0.LiloPointOnShape = arcCenter;
				bool flag2 = false;
				if (!closeShapeTool.IsPointInside(curveTool.CurveParam.CenterPoint))
				{
					num9 += 180.0;
					flag2 = true;
				}
				if (isLeadInAsArcSelected)
				{
					bool flag3 = true;
					while (true)
					{
						double num10 = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
						UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num9 + 180.0), leadInRadius, bool_0: false);
						double double_7 = num9 - num10;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, leadInRadius, double_7, bool_0: true);
						leadPoint_0.LeadInArcCenterPoint = unitPoint3;
						if (closeShapeTool.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) || !flag3)
						{
							break;
						}
						num9 += 180.0;
						flag3 = false;
					}
				}
				else
				{
					double num11 = num9 - 90.0 - leadInAngle;
					if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
					{
						num11 += 180.0;
					}
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength, num11, bool_0: true);
					if (!closeShapeTool.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead))
					{
						num11 += 180.0;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength, num11, bool_0: true);
					}
				}
				if (isLeadOutAsArcSelected)
				{
					if (leadOutLength2 != 0.0 && leadOutRadius != 0.0)
					{
						bool flag4 = true;
						while (true)
						{
							double num12 = leadOutLength2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
							UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num9 + 180.0), leadOutRadius, bool_0: false);
							double double_8 = num9 + num12;
							leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, leadOutRadius, double_8, bool_0: true);
							leadPoint_0.LeadOutArcCenterPoint = unitPoint4;
							if (closeShapeTool.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead) || !flag4)
							{
								break;
							}
							num9 += 180.0;
							flag4 = false;
						}
					}
					else
					{
						leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
						leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
					}
				}
				else
				{
					double num13 = num9 + 90.0 + leadOutAngle;
					if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
					{
						num13 += 180.0;
					}
					leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadOutLength, num13, bool_0: true);
					if (!closeShapeTool.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead))
					{
						num13 += 180.0;
						leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadOutLength, num13, bool_0: true);
					}
				}
				bool flag5 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0: true);
				if (bool_0 && flag5)
				{
					flag5 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0);
				}
				if (flag5 || int_0 == count - 1)
				{
					if (flag2)
					{
						num9 -= 180.0;
					}
					num9 = curveTool.CurveParam.GetCurveBisectorAngle();
					closeShapeTool.CloseShapeParam.DrawingObjects.RemoveAt(num);
					CurveParameter curveParameter3 = new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num9, curveTool.CurveParam.EndAngle);
					curveParameter3.Direction = curveTool.CurveParam.Direction;
					CurveParameter shapeParam3 = curveParameter3;
					closeShapeTool.CloseShapeParam.DrawingObjects.Insert(num, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam3));
					CurveParameter curveParameter4 = new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, num9);
					curveParameter4.Direction = curveTool.CurveParam.Direction;
					CurveParameter shapeParam4 = curveParameter4;
					closeShapeTool.CloseShapeParam.DrawingObjects.Insert(num, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam4));
					List<IDrawObject> list = closeShapeTool.CloseShapeParam.DrawingObjects.Skip(num + 1).ToList();
					list.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects.Take(num + 1));
					closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
					closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
					leadPoint_0.DrawObjects.Clear();
					leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
					return flag5;
				}
				continue;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
				int num2 = -45;
				int num3 = 45;
				int num4 = 8;
				int num5 = 0;
				while (num5 < num4)
				{
					leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num2, bool_0: true);
					if (isLeadInAsArcSelected)
					{
						double num6 = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
						UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num2 + 180), leadInRadius, bool_0: false);
						double double_ = (double)num2 - num6;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, double_, bool_0: true);
						leadPoint_0.LeadInArcCenterPoint = unitPoint;
					}
					else
					{
						double double_2 = (double)(num2 - 90) - leadInAngle;
						double double_3 = leadInLength;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, double_3, double_2, bool_0: true);
					}
					if (isLeadOutAsArcSelected)
					{
						if (leadOutLength2 == 0.0 || leadOutRadius == 0.0)
						{
							leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
							leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
							return LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0: true);
						}
						double num7 = leadOutLength2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
						UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num2 + 180), leadOutRadius, bool_0: false);
						double double_4 = (double)num2 + num7;
						leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, double_4, bool_0: true);
						leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
					}
					else
					{
						double double_5 = (double)(num2 + 90) + leadOutAngle;
						double double_6 = leadOutLength;
						leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, double_6, double_5, bool_0: true);
					}
					bool flag = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0: true);
					if (bool_0 && flag)
					{
						flag = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0);
					}
					if (!flag)
					{
						if (num2 != 315)
						{
							num5++;
							continue;
						}
						num2 += num3;
					}
					if ((double)num2 == 0.0)
					{
						leadPoint_0.DrawObjects.Clear();
						leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
						return true;
					}
					closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
					double num8 = (double)num2 + 180.0;
					CurveParameter curveParameter = new CurveParameter(circleParameter.CenterPoint, circleParameter.Radius, num2, num8);
					curveParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
					CurveParameter shapeParam = curveParameter;
					closeShapeTool.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
					CurveParameter curveParameter2 = new CurveParameter(circleParameter.CenterPoint, circleParameter.Radius, num8, num2);
					curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
					CurveParameter shapeParam2 = curveParameter2;
					closeShapeTool.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
					leadPoint_0.DrawObjects.Clear();
					leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
					return flag;
				}
				continue;
			}
			}
			LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
			leadPoint_0.LiloPointOnShape = LineHelper.LineMidpoint(lineParameter.StartPoint, lineParameter.EndPoint);
			double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
			if (isLeadInAsArcSelected)
			{
				double num14 = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
				UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool_0: false);
				double num15 = LineHelper.LineAngle(unitPoint5, leadPoint_0.LiloPointOnShape);
				double double_9 = num15 - num14;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint5, leadInRadius, double_9, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint5;
			}
			else
			{
				double double_10 = shapeAngle + 180.0 - leadInAngle;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength, double_10, bool_0: true);
			}
			if (isLeadOutAsArcSelected)
			{
				if (leadOutLength2 != 0.0 && leadOutRadius != 0.0)
				{
					double num16 = leadOutLength2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
					UnitPoint unitPoint6 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, bool_0: false);
					double num17 = LineHelper.LineAngle(unitPoint6, leadPoint_0.LiloPointOnShape);
					double double_11 = num17 + num16;
					leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint6, leadOutRadius, double_11, bool_0: true);
					leadPoint_0.LeadOutArcCenterPoint = unitPoint6;
				}
				else
				{
					leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
					leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
				}
			}
			else
			{
				double double_12 = shapeAngle + leadOutAngle;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadOutLength, double_12, bool_0: true);
			}
			bool flag6 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0: true);
			if (bool_0 && flag6)
			{
				flag6 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0);
			}
			if (flag6 || int_0 == count - 1)
			{
				closeShapeTool.CloseShapeParam.DrawingObjects.RemoveAt(num);
				LineParameter shapeParam5 = new LineParameter(leadPoint_0.LiloPointOnShape, lineParameter.EndPoint);
				LineParameter shapeParam6 = new LineParameter(lineParameter.StartPoint, leadPoint_0.LiloPointOnShape);
				closeShapeTool.CloseShapeParam.DrawingObjects.Insert(num, ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam5));
				closeShapeTool.CloseShapeParam.DrawingObjects.Insert(num, ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam6));
				List<IDrawObject> list2 = closeShapeTool.CloseShapeParam.DrawingObjects.Skip(num + 1).ToList();
				list2.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects.Take(num + 1));
				closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
				closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list2);
				leadPoint_0.DrawObjects.Clear();
				leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
				return flag6;
			}
		}
		throw new LeadPointFailedException();
	}

	private static bool smethod_29(UnitPoint[] unitPoint_0, LeadPoint leadPoint_0, List<CAMShapeTool> list_0, Configuration configuration_0, bool bool_0, bool bool_1)
	{
		CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
		double num = leadPoint_0.LeadInRadius;
		double num2 = leadPoint_0.LeadOutRadius;
		double num3 = leadPoint_0.LeadInLength;
		double num4 = leadPoint_0.LeadOutLength;
		double num5 = Class208.smethod_1(configuration_0, bool_0: false);
		leadPoint_0.IsLeadInAsArcSelected = true;
		leadPoint_0.IsLeadOutAsArcSelected = true;
		List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
		ShapeHelper.ConnectShapes(ref list_1);
		if (ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop }) == CommonEnums.eArc3PDirection.kCW)
		{
			ShapeHelper.ReverseShapes(ref list_1);
		}
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_1);
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
		int count = list_1.Count;
		List<IDrawObject> list_2 = CuttingOrderHelper.GetBottomRightObjects(closeShapeTool_, list_1);
		list_2 = list_2.Where((IDrawObject drawObject2) => drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.Marking).ToList();
		if (list_2.Count == 0)
		{
			list_2 = list_1;
		}
		count = list_2.Count;
		if (!bool_1)
		{
			num = 3.0 * num5;
			num3 = num * 2.0 * 3.14 / 5.0;
			num4 = 0.0;
			num2 = 0.0;
			leadPoint_0.LeadInRadius = num;
			leadPoint_0.LeadOutRadius = num2;
			leadPoint_0.LeadInLength = num3;
			leadPoint_0.LeadOutLength = num4;
		}
		_ = LeadHelper.MaterialThickness;
		int int_0;
		for (int_0 = 0; int_0 < count; int_0++)
		{
			int num6 = closeShapeTool.CloseShapeParam.DrawingObjects.FindIndex((IDrawObject drawObject2) => drawObject2.Id == list_2[int_0].Id);
			IDrawObject drawObject = list_1[num6];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool = (CurveTool)drawObject;
				double num24 = curveTool.CurveParam.GetCurveBisectorAngle();
				UnitPoint arcCenter = curveTool.CurveParam.ArcCenter;
				leadPoint_0.LiloPointOnShape = arcCenter;
				bool flag3 = false;
				if (!closeShapeTool.IsPointInside(curveTool.CurveParam.CenterPoint))
				{
					num24 += 180.0;
					flag3 = true;
				}
				double num25 = curveTool.CurveParam.Radius * 2.0;
				if (!bool_1 && num25.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
				{
					num = num25 / 4.0;
					num3 = 0.79 * num25;
					leadPoint_0.LeadInRadius = num;
					leadPoint_0.LeadInLength = num3;
				}
				bool flag4 = true;
				while (true)
				{
					if (num3 == 0.0 || num == 0.0)
					{
						leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
						leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
					}
					else
					{
						double num26 = num3 / (Math.PI * 2.0 * num) * 360.0;
						UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num24 + 180.0), num, bool_0: false);
						double double_3 = num24 - num26;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint5, num, double_3, bool_0: true);
						leadPoint_0.LeadInArcCenterPoint = unitPoint5;
					}
					if (closeShapeTool.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) || !flag4)
					{
						break;
					}
					num24 += 180.0;
					flag4 = false;
				}
				if (num4 != 0.0 && num2 != 0.0)
				{
					flag4 = true;
					while (true)
					{
						double num27 = num4 / (Math.PI * 2.0 * num2) * 360.0;
						UnitPoint unitPoint6 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num24 + 180.0), num2, bool_0: false);
						double double_4 = num24 + num27;
						leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint6, num2, double_4, bool_0: true);
						leadPoint_0.LeadOutArcCenterPoint = unitPoint6;
						if (closeShapeTool.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead) || !flag4)
						{
							break;
						}
						num24 += 180.0;
						flag4 = false;
					}
				}
				else
				{
					leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
					leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
				}
				bool flag5 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0: true);
				if (bool_0 && flag5)
				{
					flag5 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0);
				}
				if (flag5 || int_0 == count - 1)
				{
					if (flag3)
					{
						num24 -= 180.0;
					}
					num24 = curveTool.CurveParam.GetCurveBisectorAngle();
					closeShapeTool.CloseShapeParam.DrawingObjects.RemoveAt(num6);
					CurveParameter curveParameter3 = new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num24, curveTool.CurveParam.EndAngle);
					curveParameter3.Direction = curveTool.CurveParam.Direction;
					CurveParameter shapeParam3 = curveParameter3;
					closeShapeTool.CloseShapeParam.DrawingObjects.Insert(num6, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam3));
					CurveParameter curveParameter4 = new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, num24);
					curveParameter4.Direction = curveTool.CurveParam.Direction;
					CurveParameter shapeParam4 = curveParameter4;
					closeShapeTool.CloseShapeParam.DrawingObjects.Insert(num6, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam4));
					List<IDrawObject> list3 = closeShapeTool.CloseShapeParam.DrawingObjects.Skip(num6 + 1).ToList();
					list3.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects.Take(num6 + 1));
					closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
					closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list3);
					leadPoint_0.DrawObjects.Clear();
					leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
					if (flag5)
					{
						smethod_30(leadPoint_0, configuration_0);
					}
					return flag5;
				}
				continue;
			}
			case CommonEnums.eShape.Ellipse:
			{
				EllipseTool ellipseTool = drawObject as EllipseTool;
				List<IDrawObject> list = new List<IDrawObject>();
				list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
				list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCCW);
				double num15 = ((ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius);
				num15 += CommonConstants.MMScan;
				for (int num16 = -45; num16 < 360; num16 += 45)
				{
					if (num16 == -45)
					{
						num16 = 315;
					}
					IDrawObject ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num15, ellipseTool.EllipseParam.CenterPoint, num16);
					if (ellipsePolyLineAtAngle == null)
					{
						continue;
					}
					IDrawObject idrawObject_ = ellipsePolyLineAtAngle;
					int num17 = list.IndexOf(ellipsePolyLineAtAngle);
					if (num17 != -1)
					{
						num17 = ((num17 == 0) ? (list.Count - 1) : (num17 - 1));
						idrawObject_ = list[num17];
					}
					leadPoint_0.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
					double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_);
					double num18 = num3 / (Math.PI * 2.0 * num) * 360.0;
					UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num, bool_0: false);
					double num19 = LineHelper.LineAngle(unitPoint3, leadPoint_0.LiloPointOnShape);
					if (num3 != 0.0 && num != 0.0)
					{
						double num20 = num19 - num18;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, num, num20, bool_0: true);
						leadPoint_0.LeadInArcCenterPoint = unitPoint3;
						leadPoint_0.LeadInLength = num3;
						leadPoint_0.LeadInRadius = num;
						leadPoint_0.LeadInAngle = num20;
					}
					else
					{
						leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
						leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
					}
					if (num4 != 0.0 && num2 != 0.0)
					{
						double num21 = num4 / (Math.PI * 2.0 * num2) * 360.0;
						UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool_0: false);
						num19 = LineHelper.LineAngle(unitPoint4, leadPoint_0.LiloPointOnShape);
						double num22 = num19 + num21;
						leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, num2, num22, bool_0: true);
						leadPoint_0.LeadOutArcCenterPoint = unitPoint4;
						leadPoint_0.LeadOutLength = num4;
						leadPoint_0.LeadOutRadius = num2;
						leadPoint_0.LeadOutAngle = num22;
					}
					else
					{
						leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
						leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
					}
					bool flag2 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0: true);
					if (bool_0 && flag2)
					{
						flag2 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0);
					}
					if (flag2)
					{
						List<IDrawObject> list2 = new List<IDrawObject>();
						int num23 = list.IndexOf(ellipsePolyLineAtAngle);
						list2.Add(ellipsePolyLineAtAngle);
						if (num23 != list.Count - 1)
						{
							list2.AddRange(list.Skip(num23 + 1));
						}
						if (num23 > 0)
						{
							list2.AddRange(list.Take(num23));
						}
						closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
						closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list2);
						leadPoint_0.DrawObjects.Clear();
						leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
						smethod_30(leadPoint_0, configuration_0);
						if (num16 == 315)
						{
							num16 = -45;
						}
						return flag2;
					}
				}
				continue;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
				double num7 = circleParameter.Radius * 2.0;
				if (!bool_1 && num7.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
				{
					num = num7 / 4.0;
					num3 = 0.79 * num7;
					leadPoint_0.LeadInRadius = num;
					leadPoint_0.LeadInLength = num3;
				}
				int num8 = -45;
				int num9 = 45;
				int num10 = 8;
				for (int num11 = 0; num11 < num10; num11++)
				{
					if (num8 == -45)
					{
						num8 = 315;
					}
					leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num8, bool_0: true);
					if (num3 != 0.0 && num != 0.0)
					{
						double num12 = num3 / (Math.PI * 2.0 * num) * 360.0;
						UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num8 + 180), num, bool_0: false);
						double double_ = (double)num8 - num12;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num, double_, bool_0: true);
						leadPoint_0.LeadInArcCenterPoint = unitPoint;
					}
					else
					{
						leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
						leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
					}
					if (num4 != 0.0 && num2 != 0.0)
					{
						double num13 = num4 / (Math.PI * 2.0 * num2) * 360.0;
						UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num8 + 180), num2, bool_0: false);
						double double_2 = (double)num8 + num13;
						leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num2, double_2, bool_0: true);
						leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
					}
					else
					{
						leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
						leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
					}
					bool flag = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0: true);
					if (bool_0 && flag)
					{
						flag = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0);
					}
					if (flag || num8 == 315)
					{
						if ((double)num8 == 0.0)
						{
							leadPoint_0.DrawObjects.Clear();
							leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
							smethod_30(leadPoint_0, configuration_0);
							return true;
						}
						closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
						double num14 = ((double)num8 + 180.0) % 360.0;
						CurveParameter curveParameter = new CurveParameter(circleParameter.CenterPoint, circleParameter.Radius, num8, num14);
						curveParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
						CurveParameter shapeParam = curveParameter;
						closeShapeTool.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
						CurveParameter curveParameter2 = new CurveParameter(circleParameter.CenterPoint, circleParameter.Radius, num14, num8);
						curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
						CurveParameter shapeParam2 = curveParameter2;
						closeShapeTool.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
						leadPoint_0.DrawObjects.Clear();
						leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
						if (flag)
						{
							smethod_30(leadPoint_0, configuration_0);
						}
						if (num8 == 315)
						{
							num8 = -45;
						}
						num8 += num9;
						return flag;
					}
				}
				continue;
			}
			}
			LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
			leadPoint_0.LiloPointOnShape = LineHelper.LineMidpoint(lineParameter.StartPoint, lineParameter.EndPoint);
			double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject);
			double num28 = num3 / (Math.PI * 2.0 * num) * 360.0;
			UnitPoint unitPoint7 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), num, bool_0: false);
			double num29 = LineHelper.LineAngle(unitPoint7, leadPoint_0.LiloPointOnShape);
			if (num3 != 0.0 && num != 0.0)
			{
				double double_5 = num29 - num28;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint7, num, double_5, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint7;
			}
			else
			{
				leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
			}
			if (num4 != 0.0 && num2 != 0.0)
			{
				double num30 = num4 / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint8 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), num2, bool_0: false);
				num29 = LineHelper.LineAngle(unitPoint8, leadPoint_0.LiloPointOnShape);
				double double_6 = num29 + num30;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint8, num2, double_6, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint8;
			}
			else
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
			}
			bool flag6 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0: true);
			if (bool_0 && flag6)
			{
				flag6 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0);
			}
			if (flag6 || int_0 == count - 1)
			{
				closeShapeTool.CloseShapeParam.DrawingObjects.RemoveAt(num6);
				LineParameter shapeParam5 = new LineParameter(leadPoint_0.LiloPointOnShape, lineParameter.EndPoint);
				LineParameter shapeParam6 = new LineParameter(lineParameter.StartPoint, leadPoint_0.LiloPointOnShape);
				closeShapeTool.CloseShapeParam.DrawingObjects.Insert(num6, ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam5));
				closeShapeTool.CloseShapeParam.DrawingObjects.Insert(num6, ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam6));
				List<IDrawObject> list4 = closeShapeTool.CloseShapeParam.DrawingObjects.Skip(num6 + 1).ToList();
				list4.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects.Take(num6 + 1));
				closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
				closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list4);
				leadPoint_0.DrawObjects.Clear();
				leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
				if (flag6)
				{
					smethod_30(leadPoint_0, configuration_0);
				}
				return flag6;
			}
		}
		throw new LeadPointFailedException();
	}

	public static bool IsValidDefaultLeadLength(LeadPoint leadPoint_0)
	{
		if (!(leadPoint_0.OriginalDrawObject is CloseShapeTool closeShapeTool))
		{
			return false;
		}
		double leadInLength = leadPoint_0.LeadInLength;
		double leadOutLength = leadPoint_0.LeadOutLength;
		double leadInRadius = leadPoint_0.LeadInRadius;
		double leadOutRadius = leadPoint_0.LeadOutRadius;
		bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
		bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
		List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
		if (drawingObjects.Count == 1 && drawingObjects[0] is CircleTool)
		{
			CircleParameter circleParam = (drawingObjects[0] as CircleTool).CircleParam;
			double radius = circleParam.Radius;
			if (isLeadInAsArcSelected)
			{
				if (radius < leadInRadius)
				{
					return false;
				}
			}
			else if (radius < leadInLength)
			{
				return false;
			}
			if (isLeadOutAsArcSelected)
			{
				if (radius < leadOutRadius)
				{
					return false;
				}
			}
			else if (radius < leadOutLength)
			{
				return false;
			}
			return true;
		}
		int num = drawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).Count();
		if (num != drawingObjects.Count)
		{
			return true;
		}
		RectangleF boundingBox = closeShapeTool.BoundingBox;
		if (!RectangleHelper.RectangleCenterPoint(boundingBox).IsEqual(closeShapeTool.CenterOfGravityPoint))
		{
			return true;
		}
		List<UnitPoint> list = new List<UnitPoint>();
		list.Add(new UnitPoint(boundingBox.Left, boundingBox.Top));
		list.Add(new UnitPoint(boundingBox.Left, boundingBox.Bottom));
		list.Add(new UnitPoint(boundingBox.Right, boundingBox.Bottom));
		list.Add(new UnitPoint(boundingBox.Right, boundingBox.Top));
		foreach (UnitPoint item in list)
		{
			if (!closeShapeTool.IsPointOn(item, bool_0: false))
			{
				return false;
			}
		}
		double num2 = boundingBox.Width / 2.0;
		if (boundingBox.Width < boundingBox.Height)
		{
			num2 = boundingBox.Height / 2.0;
		}
		if (isLeadInAsArcSelected)
		{
			if (num2 < leadInRadius)
			{
				return false;
			}
		}
		else if (num2 < leadInLength)
		{
			return false;
		}
		if (isLeadOutAsArcSelected)
		{
			if (num2 < leadOutRadius)
			{
				return false;
			}
		}
		else if (num2 < leadOutLength)
		{
			return false;
		}
		return true;
	}

	private static void smethod_30(LeadPoint leadPoint_0, Configuration configuration_0)
	{
		if (LeadHelper.smethod_108(leadPoint_0))
		{
			if (configuration_0 == null)
			{
				configuration_0 = Configuration.GetConfiguration();
			}
			LeadHelper.smethod_110(leadPoint_0, Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead), configuration_0.IsLaserMachine);
		}
	}

	public override void DeleteLead(WPFCamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
	{
		ToolPath toolPath = camCanvas.ToolPath;
		if (deleteLeadIn)
		{
			DeleteLeadInLeadOutHelper.DeleteLeadIn(toolPath, this);
			return;
		}
		int int_ = toolPath.IndexOf(this);
		InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = (Clone() as LeadPoint) as InnerCloseShapeLeadPoint;
		if (DeleteLeadInLeadOutHelper.DeleteLeadOut(innerCloseShapeLeadPoint))
		{
			LeadHelper.smethod_91(camCanvas, toolPath, this, innerCloseShapeLeadPoint, int_);
		}
	}

	[CompilerGenerated]
	private static bool smethod_31(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_32(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_33(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
	}
}
