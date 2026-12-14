using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead;

[Serializable]
[ProtoContract]
public class MicroJointLeadPoint : LeadPoint
{
	public MicroJointLeadPoint()
	{
	}

	public MicroJointLeadPoint(LeadPoint leadPoint_0)
		: base(leadPoint_0)
	{
		OperationMode = CommonEnums.eOperationMode.Cutting;
	}

	public MicroJointLeadPoint(NewLeadPointInput newLeadPointInput_0, bool bool_0, CloseShapeTool closeShapeTool_0, bool bool_1)
		: base(newLeadPointInput_0.GetLeadSettings(), bool_0)
	{
		IsLiloPointOnShapeDifferent = true;
		if (bool_0)
		{
			CuttingDirection = CommonEnums.eRotationDirection.CCW;
		}
		else
		{
			CuttingDirection = CommonEnums.eRotationDirection.CW;
		}
		LeadCuttingDirection.SetDirection(CuttingDirection);
		CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
		List<CAMShapeTool> nestedShapes = newLeadPointInput_0.NestedShapes;
		bool bool_2 = newLeadPointInput_0.IsAllowedToValidate;
		CamShape = targetCamShape;
		DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
		OriginalDrawObject = closeShapeTool;
		IsOuterLead = !bool_0;
		bool useManualLeadInLeadOutSettings = newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings;
		bool flag = false;
		newLeadPointInput_0.IsValid = ((!useManualLeadInLeadOutSettings || bool_1) ? smethod_25(this, nestedShapes, ref bool_2, bool_0, closeShapeTool_0, newLeadPointInput_0.Configuration, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction) : ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(this, closeShapeTool_0, nestedShapes, ref bool_2, newLeadPointInput_0.CanUseAlternativeLeadSettings, !bool_0));
		newLeadPointInput_0.IsAllowedToValidate = bool_2;
		if (!newLeadPointInput_0.IsValid.Value)
		{
			throw new LeadPointFailedException();
		}
	}

	public MicroJointLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0, CloseShapeTool closeShapeTool_0, bool bool_1)
		: base(updateLeadPointInput_0.Configuration.DefaultLeadSettings, bool_0)
	{
		IsLiloPointOnShapeDifferent = true;
		CuttingDirection = ((!bool_0) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
		CloseShapeTool originalDrawObject = updateLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
		List<CAMShapeTool> nestedShapes = updateLeadPointInput_0.NestedShapes;
		bool bool_2 = updateLeadPointInput_0.IsAllowedToValidate;
		CamShape = targetCamShape;
		DrawObjects = updateLeadPointInput_0.OldLeadPoint.DrawObjects;
		OriginalDrawObject = originalDrawObject;
		IsOuterLead = !bool_0;
		SetManualCuttingDirectionSettings(updateLeadPointInput_0);
		LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
		if (updateLeadPointInput_0.OldLeadPoint.IsModified)
		{
			CopyValuesFromLeadPoint(updateLeadPointInput_0.OldLeadPoint);
		}
		bool useManualLeadInLeadOutSettings = updateLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings;
		bool flag = false;
		updateLeadPointInput_0.IsValid = ((!useManualLeadInLeadOutSettings || bool_1) ? smethod_26(this, updateLeadPointInput_0.OldLeadPoint, nestedShapes, ref bool_2, bool_0, closeShapeTool_0, updateLeadPointInput_0.Configuration, updateLeadPointInput_0.OldLeadPoint.IsModified, updateLeadPointInput_0.WarnIntersectionAction) : ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(this, closeShapeTool_0, nestedShapes, ref bool_2, bool_1: false, !bool_0));
		updateLeadPointInput_0.IsAllowedToValidate = bool_2;
		CuttingDrawingObjects = null;
		if (!updateLeadPointInput_0.IsValid.Value)
		{
			throw new LeadPointFailedException();
		}
	}

	public static bool GetMicroJointLeadForCutEdgeNotCutEdge(LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, bool bool_1, CloseShapeTool closeShapeTool_0, Configuration configuration_0, bool bool_2, Func<bool> func_0)
	{
		return smethod_27(leadPoint_0, list_0, ref bool_0, bool_1, closeShapeTool_0, configuration_0, bool_2, func_0);
	}

	internal static bool smethod_24(bool bool_0, bool bool_1, NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0)
	{
		bool flag = false;
		bool bool_2 = newLeadPointInput_0.IsAllowedToValidate;
		if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings && !bool_1)
		{
			return ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(leadPoint_0, closeShapeTool_0, newLeadPointInput_0.NestedShapes, ref bool_2, newLeadPointInput_0.CanUseAlternativeLeadSettings, !bool_0);
		}
		newLeadPointInput_0.CanUseAlternativeLeadSettings = false;
		return smethod_25(leadPoint_0, newLeadPointInput_0.NestedShapes, ref bool_2, bool_0, closeShapeTool_0, newLeadPointInput_0.Configuration, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction);
	}

	protected override LeadPoint CloneMember()
	{
		MicroJointLeadPoint microJointLeadPoint = new MicroJointLeadPoint(this);
		microJointLeadPoint.CuttingDirection = CuttingDirection;
		return microJointLeadPoint;
	}

	public override bool Move(UnitPoint offset)
	{
		LiPointOnShape += offset;
		LoPointOnShape += offset;
		return base.Move(offset);
	}

	public override bool Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
	{
		LiPointOnShape = LeadPoint.GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
		LoPointOnShape = LeadPoint.GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
		UnitPoint liPointOnShape = LiPointOnShape;
		LiPointOnShape = LoPointOnShape;
		LoPointOnShape = liPointOnShape;
		return base.Mirror(axisForFlip, flipType);
	}

	private static bool smethod_25(LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, bool bool_1, CloseShapeTool closeShapeTool_0, Configuration configuration_0, bool bool_2, Func<bool> func_0)
	{
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		leadPoint_0.DrawObjects.Any((IDrawObject drawObject2) => drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
		string id = closeShapeTool.Id;
		List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
		List<IDrawObject> list = new List<IDrawObject>();
		list.AddRange(drawingObjects);
		CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
		closeShapeTool2.Id = id;
		closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list);
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(list);
		list = list.Where((IDrawObject idrawObject_2) => !LeadHelper.HasMicroJoint(idrawObject_2)).ToList();
		IDrawObject idrawObject_ = list.First();
		IDrawObject drawObject = list.Last();
		UnitPoint unitPoint_ = smethod_28(idrawObject_);
		UnitPoint unitPoint_2 = smethod_29(drawObject);
		bool flag;
		if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShapeTool_0, leadPoint_0, unitPoint_, unitPoint_2, bool_1, configuration_0, bool_2)) && func_0 != null)
		{
			func_0();
			if (Class206.bool_3)
			{
				flag = true;
			}
		}
		if (flag && configuration_0.UseManualLeadInLeadOutSettings && !bool_1)
		{
			bool flag2 = !LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_);
			bool flag3 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject);
			bool bool_3 = false;
			if (flag2)
			{
				flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, idrawObject_, closeShapeTool_0, configuration_0, list_0, bool_0: true, bool_0, ref bool_3, bool_2);
			}
			if (flag3)
			{
				flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, drawObject, closeShapeTool_0, configuration_0, list_0, bool_0: false, bool_0, ref bool_3, bool_2);
			}
		}
		if (flag)
		{
			if (!LeadStrategyHelper.smethod_69(leadPoint_0, !bool_1))
			{
				return false;
			}
			if (bool_0 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0) && func_0 != null)
			{
				func_0();
				if (!Class206.bool_3)
				{
					return false;
				}
				flag = true;
				bool_0 = false;
			}
			smethod_30(leadPoint_0, configuration_0);
			return true;
		}
		return false;
	}

	private static bool smethod_26(LeadPoint leadPoint_0, LeadPoint leadPoint_1, List<CAMShapeTool> list_0, ref bool bool_0, bool bool_1, CloseShapeTool closeShapeTool_0, Configuration configuration_0, bool bool_2, Func<bool> func_0)
	{
		List<IDrawObject> list_1 = leadPoint_0.DrawObjects.CloneWithSameId();
		if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
		{
			ShapeHelper.ReverseShapes(ref list_1);
		}
		leadPoint_0.CuttingDrawingObjects.Clear();
		leadPoint_0.CuttingDrawingObjects.AddRange(list_1);
		list_1 = list_1.Where((IDrawObject idrawObject_2) => !LeadHelper.HasMicroJoint(idrawObject_2)).ToList();
		IDrawObject idrawObject_ = list_1.First();
		IDrawObject drawObject = list_1.Last();
		UnitPoint unitPoint_ = smethod_28(idrawObject_);
		UnitPoint unitPoint_2 = smethod_29(drawObject);
		if (bool_2)
		{
			if (leadPoint_1.LeadInObject is LineTool)
			{
				leadPoint_0.LeadInLength = (leadPoint_1.LeadInObject.ShapeParam as LineParameter).Length;
			}
			if (leadPoint_1.LeadInObject is ArcTool)
			{
				leadPoint_0.LeadInRadius = (leadPoint_1.LeadInObject.ShapeParam as ArcParameter).Radius;
			}
		}
		bool flag;
		if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShapeTool_0, leadPoint_0, unitPoint_, unitPoint_2, bool_1, configuration_0, bool_2)) && func_0 != null)
		{
			func_0();
			if (Class206.bool_3)
			{
				flag = true;
			}
		}
		if (flag && configuration_0.UseManualLeadInLeadOutSettings && !bool_1)
		{
			bool flag2 = !LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_);
			bool flag3 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject);
			bool bool_3 = false;
			if (flag2)
			{
				flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, idrawObject_, closeShapeTool_0, configuration_0, list_0, bool_0: true, bool_0, ref bool_3, bool_2);
			}
			if (flag3)
			{
				flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, drawObject, closeShapeTool_0, configuration_0, list_0, bool_0: false, bool_0, ref bool_3, bool_2);
			}
		}
		if (flag)
		{
			if (!LeadStrategyHelper.smethod_69(leadPoint_0, !bool_1))
			{
				return false;
			}
			if (bool_0 && LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_0, list_0) && func_0 != null)
			{
				func_0();
				if (!Class206.bool_3)
				{
					return false;
				}
				flag = true;
				bool_0 = false;
			}
			smethod_30(leadPoint_0, configuration_0);
			return true;
		}
		return false;
	}

	private static bool smethod_27(LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, bool bool_1, CloseShapeTool closeShapeTool_0, Configuration configuration_0, bool bool_2, Func<bool> func_0)
	{
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		leadPoint_0.DrawObjects.Any((IDrawObject drawObject2) => drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
		string id = closeShapeTool.Id;
		List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
		leadPoint_0.IsOuterLead = !bool_1;
		List<IDrawObject> list = new List<IDrawObject>();
		list.AddRange(drawingObjects);
		CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
		closeShapeTool2.Id = id;
		closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list);
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(list);
		list = list.Where((IDrawObject idrawObject_2) => !LeadHelper.HasMicroJoint(idrawObject_2)).ToList();
		IDrawObject idrawObject_ = list.First();
		IDrawObject drawObject = list.Last();
		UnitPoint unitPoint_ = smethod_28(idrawObject_);
		UnitPoint unitPoint_2 = smethod_29(drawObject);
		bool flag;
		if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShapeTool_0, leadPoint_0, unitPoint_, unitPoint_2, bool_1, configuration_0, bool_2)) && func_0 != null)
		{
			func_0();
			if (Class206.bool_3)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			LeadHelper.smethod_4(bool_2: true);
		}
		flag = true;
		if (configuration_0.UseManualLeadInLeadOutSettings && !bool_1)
		{
			bool flag2 = !LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_);
			bool flag3 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject);
			bool bool_3 = false;
			if (flag2)
			{
				flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, idrawObject_, closeShapeTool_0, configuration_0, list_0, bool_0: true, bool_0, ref bool_3, bool_2);
			}
			if (flag3)
			{
				flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, drawObject, closeShapeTool_0, configuration_0, list_0, bool_0: false, bool_0, ref bool_3, bool_2);
			}
		}
		if (flag)
		{
			if (!LeadStrategyHelper.smethod_69(leadPoint_0, !bool_1))
			{
				return false;
			}
			if (bool_0 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
			{
				LeadHelper.WarnLeadIntersectsWithNestedShapes();
				if (!Class206.bool_3)
				{
					throw new NotImplementedException();
				}
				bool_0 = false;
			}
			smethod_30(leadPoint_0, configuration_0);
			return true;
		}
		return false;
	}

	public static bool GenerateMicroJointLeadForCutEdgeNotCutEdgeV2(LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, bool bool_1, CloseShapeTool closeShapeTool_0, Configuration configuration_0, bool bool_2, Func<bool> func_0)
	{
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.CuttingDrawingObjects);
		_ = closeShapeTool.Id;
		List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
		leadPoint_0.IsOuterLead = !bool_1;
		List<IDrawObject> list = new List<IDrawObject>();
		list.AddRange(drawingObjects);
		list = list.Where((IDrawObject idrawObject_2) => !LeadHelper.HasMicroJoint(idrawObject_2)).ToList();
		IDrawObject idrawObject_ = list.First();
		IDrawObject drawObject = list.Last();
		UnitPoint unitPoint_ = smethod_28(idrawObject_);
		UnitPoint unitPoint_2 = smethod_29(drawObject);
		bool flag;
		if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShapeTool_0, leadPoint_0, unitPoint_, unitPoint_2, bool_1, configuration_0, bool_2)) && func_0 != null)
		{
			func_0();
			if (Class206.bool_3)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			LeadHelper.smethod_4(bool_2: true);
		}
		flag = true;
		if (configuration_0.UseManualLeadInLeadOutSettings && !bool_1)
		{
			bool flag2 = !LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_);
			bool flag3 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject);
			bool bool_3 = false;
			if (flag2)
			{
				flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, idrawObject_, closeShapeTool_0, configuration_0, list_0, bool_0: true, bool_0, ref bool_3, bool_2);
			}
			if (flag3)
			{
				flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, drawObject, closeShapeTool_0, configuration_0, list_0, bool_0: false, bool_0, ref bool_3, bool_2);
			}
		}
		if (flag)
		{
			if (!LeadStrategyHelper.smethod_69(leadPoint_0, !bool_1))
			{
				return false;
			}
			if (bool_0 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
			{
				LeadHelper.WarnLeadIntersectsWithNestedShapes();
				if (!Class206.bool_3)
				{
					throw new NotImplementedException();
				}
				bool_0 = false;
			}
			smethod_30(leadPoint_0, configuration_0);
			return true;
		}
		return false;
	}

	public static bool GetLeadInOut(IDrawObject idrawObject_0, IDrawObject idrawObject_1, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, bool bool_1)
	{
		leadPoint_0.LiPointOnShape = unitPoint_0;
		leadPoint_0.IsOuterLead = !bool_0;
		if (!(idrawObject_0 is LineTool) && !(idrawObject_0 is CurveTool))
		{
			throw new NotImplementedException();
		}
		smethod_31(idrawObject_0, closeShapeTool_0, leadPoint_0, bool_0, configuration_0, bool_1);
		leadPoint_0.LoPointOnShape = unitPoint_1;
		if (!(idrawObject_1 is LineTool) && !(idrawObject_1 is CurveTool))
		{
			throw new NotImplementedException();
		}
		smethod_32(idrawObject_1, closeShapeTool_0, leadPoint_0, bool_0, configuration_0, bool_1);
		return LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_0, bool_0);
	}

	public static void GetCurveLeadIn(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0, bool bool_1)
	{
		double num = leadPoint_0.LeadInLength;
		double num2 = leadPoint_0.LeadInRadius;
		double num3 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		leadPoint_0.IsLeadInAsArcSelected = true;
		leadPoint_0.IsOuterLead = !bool_0;
		if (!bool_1 && configuration_0 != null)
		{
			num2 = 3.0 * num3;
			num = num2 * 2.0 * 3.14 / 5.0;
			leadPoint_0.LeadInRadius = num2;
			leadPoint_0.LeadInLength = num;
		}
		double num4 = 0.0;
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
			double digitOneTolerance = CommonConstants.DigitOneTolerance;
			if (leadPoint_0.LiPointOnShape.X.AbsoluteEqualsInPrecision(curveParam.StartPoint.X, digitOneTolerance) && leadPoint_0.LiPointOnShape.Y.AbsoluteEqualsInPrecision(curveParam.StartPoint.Y, digitOneTolerance))
			{
				leadPoint_0.LiPointOnShape = curveParam.StartPoint;
				num4 = curveParam.StartAngle;
			}
			else
			{
				num4 = LineHelper.LineAngle(curveParam.CenterPoint, leadPoint_0.LiPointOnShape);
			}
			if (bool_0)
			{
				bool flag = true;
				while (true)
				{
					double num6 = num / (Math.PI * 2.0 * num2) * 360.0;
					UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4 + 180.0), num2, bool_0: false);
					double double_2 = num4 - num6;
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num2, double_2, bool_0: true);
					leadPoint_0.LeadInArcCenterPoint = unitPoint2;
					if (!flag)
					{
						num4 -= 180.0;
					}
					if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead) && flag)
					{
						num4 += 180.0;
						flag = false;
						continue;
					}
					break;
				}
			}
			else
			{
				double num7 = BevelShapeHelper.smethod_11(idrawObject_0);
				UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(curveParam.CenterPoint, ConversionHelper.DegressToRadians(num4), curveParam.Radius + num7 + CommonConstants.MMScan, bool_0: false);
				if (closeShapeTool_0.IsPointInside(unitPoint_))
				{
					num4 += 180.0;
				}
				double num8 = num / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num4), num2, bool_0: false);
				double double_3 = num4 - num8 + 180.0;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, num2, double_3, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint3;
			}
			break;
		}
		case CommonEnums.eShape.Line:
		{
			double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
			if (num != 0.0 && num2 != 0.0)
			{
				double num5 = num / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool_0: false);
				num4 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
				double double_ = num4 - num5;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, double_, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint;
			}
			else
			{
				leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
			}
			break;
		}
		}
	}

	public static void GetCurveLeadOut(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0, bool bool_1)
	{
		double num = leadPoint_0.LeadOutLength;
		double double_ = leadPoint_0.LeadOutRadius;
		double num2 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		leadPoint_0.IsLeadOutAsArcSelected = true;
		leadPoint_0.IsOuterLead = !bool_0;
		if (bool_0)
		{
			if (!bool_1 && configuration_0 != null)
			{
				num = CommonConstants.MMScan;
				double_ = CommonConstants.MMScan;
			}
		}
		else if (!bool_1 && configuration_0 != null)
		{
			double_ = 3.0 * num2;
			num = 1.5 * num2;
		}
		if (configuration_0.IsLaserMachine)
		{
			LeadStrategyHelper.smethod_71(ref double_, num);
			LeadStrategyHelper.smethod_70(leadPoint_0);
		}
		leadPoint_0.LeadOutRadius = double_;
		leadPoint_0.LeadOutLength = num;
		double num3 = 0.0;
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
			if (bool_0)
			{
				bool flag = true;
				if (num != 0.0 && double_ != 0.0)
				{
					CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
					double digitOneTolerance = CommonConstants.DigitOneTolerance;
					if (leadPoint_0.LoPointOnShape.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, digitOneTolerance) && leadPoint_0.LoPointOnShape.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, digitOneTolerance))
					{
						leadPoint_0.LoPointOnShape = curveParam.EndPoint;
						num3 = curveParam.EndAngle;
					}
					else
					{
						num3 = LineHelper.LineAngle(curveParam.CenterPoint, leadPoint_0.LoPointOnShape);
					}
					while (true)
					{
						double num5 = num / (Math.PI * 2.0 * double_) * 360.0;
						UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num3 + 180.0), double_, bool_0: false);
						double double_3 = num3 + num5;
						leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_, double_3, bool_0: true);
						leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
						if (!flag)
						{
							num3 -= 180.0;
						}
						if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead) && flag)
						{
							num3 += 180.0;
							flag = false;
							continue;
						}
						break;
					}
				}
				else
				{
					leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
					leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
				}
			}
			else
			{
				CurveParameter curveParam2 = (idrawObject_0 as CurveTool).CurveParam;
				double digitOneTolerance2 = CommonConstants.DigitOneTolerance;
				if (leadPoint_0.LoPointOnShape.X.AbsoluteEqualsInPrecision(curveParam2.EndPoint.X, digitOneTolerance2) && leadPoint_0.LoPointOnShape.Y.AbsoluteEqualsInPrecision(curveParam2.EndPoint.Y, digitOneTolerance2))
				{
					leadPoint_0.LoPointOnShape = curveParam2.EndPoint;
					num3 = curveParam2.EndAngle;
				}
				else
				{
					num3 = LineHelper.LineAngle(curveParam2.CenterPoint, leadPoint_0.LoPointOnShape);
				}
				double num6 = BevelShapeHelper.smethod_11(idrawObject_0);
				UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(curveParam2.CenterPoint, ConversionHelper.DegressToRadians(num3), curveParam2.Radius + num6 + CommonConstants.MMScan, bool_0: false);
				if (closeShapeTool_0.IsPointInside(unitPoint_))
				{
					num3 += 180.0;
				}
				if (num != 0.0 && double_ != 0.0)
				{
					double num7 = num / (Math.PI * 2.0 * double_) * 360.0;
					UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num3), double_, bool_0: false);
					double double_4 = num3 + num7 + 180.0;
					leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_, double_4, bool_0: true);
					leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
				}
				else
				{
					leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
					leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
				}
			}
			break;
		case CommonEnums.eShape.Line:
		{
			double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
			if (num != 0.0 && double_ != 0.0)
			{
				double num4 = num / (Math.PI * 2.0 * double_) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_, bool_0: false);
				num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
				double double_2 = num3 + num4;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_, double_2, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint;
			}
			else
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
			}
			break;
		}
		}
	}

	public static bool IsShapesConnected(IDrawObject idrawObject_0, IDrawObject idrawObject_1, double double_0)
	{
		if (!(idrawObject_0 is CircleTool) && !(idrawObject_1 is CircleTool))
		{
			UnitPoint unitPoint = smethod_28(idrawObject_0);
			UnitPoint unitPoint2 = smethod_29(idrawObject_0);
			UnitPoint unitPoint_ = smethod_28(idrawObject_1);
			UnitPoint unitPoint_2 = smethod_29(idrawObject_1);
			if (!unitPoint.IsConnected(unitPoint_, double_0) && !unitPoint.IsConnected(unitPoint_2, double_0) && !unitPoint2.IsConnected(unitPoint_, double_0))
			{
				return unitPoint2.IsConnected(unitPoint_2, double_0);
			}
			return true;
		}
		return false;
	}

	private static UnitPoint smethod_28(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 is LineTool)
		{
			return (idrawObject_0 as LineTool).LineParam.StartPoint;
		}
		if (idrawObject_0 is CurveTool)
		{
			return (idrawObject_0 as CurveTool).CurveParam.StartPoint;
		}
		if (idrawObject_0 is ArcTool)
		{
			return (idrawObject_0 as ArcTool).ArcParam.StartPoint;
		}
		if (idrawObject_0 is CircleTool)
		{
			return (idrawObject_0 as CircleTool).CircleParam.CenterPoint;
		}
		return UnitPoint.Null;
	}

	private static UnitPoint smethod_29(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 is LineTool)
		{
			return (idrawObject_0 as LineTool).LineParam.EndPoint;
		}
		if (idrawObject_0 is CurveTool)
		{
			return (idrawObject_0 as CurveTool).CurveParam.EndPoint;
		}
		if (idrawObject_0 is ArcTool)
		{
			return (idrawObject_0 as ArcTool).ArcParam.EndPoint;
		}
		if (idrawObject_0 is CircleTool)
		{
			return (idrawObject_0 as CircleTool).CircleParam.CenterPoint;
		}
		return UnitPoint.Null;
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

	private static void smethod_31(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0, bool bool_1)
	{
		double num = leadPoint_0.LeadInLength;
		double num2 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		leadPoint_0.IsLeadInAsArcSelected = false;
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
			if (!bool_1 && configuration_0 != null)
			{
				if (bool_0)
				{
					double num5 = 3.0 * num2;
					num = num5 * 2.0 * 3.14 / 5.0;
					double num6 = curveParam.Radius * 2.0;
					if (!bool_1 && num6.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
					{
						num5 = num6 / 4.0;
						num = 0.79 * num6;
					}
				}
				else
				{
					double num7 = 3.0 * num2;
					num = num7 * 2.0 * 3.14 / 5.0;
				}
				leadPoint_0.LeadInLength = num;
			}
			if (num == 0.0)
			{
				leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
				break;
			}
			double num8 = BevelShapeHelper.smethod_11(idrawObject_0);
			num += num8;
			LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(idrawObject_0 as CurveTool, bool_0: true);
			double shapeAngle = lineSegmentFragmentFromCurve.LineParam.Angle;
			double double_2 = shapeAngle + 90.0;
			if ((leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW && !bool_0) || (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW && bool_0))
			{
				double_2 = shapeAngle - 90.0;
			}
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_2, bool_0: true);
			leadPoint_0.LeadInLength = num;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
			break;
		}
		case CommonEnums.eShape.Line:
		{
			if (!bool_1 && configuration_0 != null)
			{
				if (bool_0)
				{
					double num3 = 3.0 * num2;
					num = num3 * 2.0 * 3.14 / 5.0;
				}
				else
				{
					num = 2.0 * num2;
				}
				leadPoint_0.LeadInLength = num;
			}
			double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
			if (num == 0.0)
			{
				leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
				break;
			}
			double num4 = BevelShapeHelper.smethod_11(idrawObject_0);
			num += num4;
			double double_ = shapeAngle + 90.0;
			if ((leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW && !bool_0) || (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW && bool_0))
			{
				double_ = shapeAngle - 90.0;
			}
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_, bool_0: true);
			leadPoint_0.LeadInLength = num;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
			break;
		}
		}
	}

	private static void smethod_32(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0, bool bool_1)
	{
		double num = leadPoint_0.LeadOutLength;
		leadPoint_0.IsLeadOutAsArcSelected = false;
		if (!bool_1 && configuration_0 != null)
		{
			num = 0.0;
		}
		leadPoint_0.LeadOutLength = num;
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			if (!bool_1 && configuration_0 != null && bool_0 && num > 0.0)
			{
				CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
				double num2 = curveParam.Radius * 2.0;
				if (!bool_1 && num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
				{
					num = 0.79 * num2;
				}
				leadPoint_0.LeadOutLength = num;
			}
			if (num == 0.0)
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
				break;
			}
			LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(idrawObject_0 as CurveTool, bool_0: false);
			double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
			double double_2 = angle + 180.0 - 90.0;
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num, double_2, bool_0: true);
			leadPoint_0.LeadOutLength = num;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
			break;
		}
		case CommonEnums.eShape.Line:
		{
			if (num == 0.0)
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
				break;
			}
			double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
			double double_ = shapeAngle + 180.0 - 90.0;
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num, double_, bool_0: true);
			leadPoint_0.LeadOutLength = num;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
			break;
		}
		}
	}

	private static bool smethod_33(bool bool_0, IDrawObject idrawObject_0, List<IDrawObject> list_0, ref List<IDrawObject> list_1)
	{
		if (idrawObject_0 != null && list_0 != null && list_0.Count != 0)
		{
			double double_ = 0.01;
			UnitPoint unitPoint_ = (bool_0 ? ShapeHelper.GetStartPoint(idrawObject_0) : ShapeHelper.GetEndPoint(idrawObject_0));
			for (int i = 0; i < list_0.Count; i++)
			{
				IDrawObject drawObject = list_0[i];
				if (drawObject != null)
				{
					bool flag;
					if (!(flag = ShapeHelper.GetStartPoint(drawObject).EqualsInPrecision(unitPoint_, double_)))
					{
						flag = ShapeHelper.GetEndPoint(drawObject).EqualsInPrecision(unitPoint_, double_);
					}
					if (flag)
					{
						list_1.Add(drawObject);
					}
				}
			}
			return false;
		}
		return false;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_34(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}

	[CompilerGenerated]
	private static bool smethod_35(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_36(IDrawObject idrawObject_0)
	{
		return !LeadHelper.HasMicroJoint(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_37(IDrawObject idrawObject_0)
	{
		return !LeadHelper.HasMicroJoint(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_38(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_39(IDrawObject idrawObject_0)
	{
		return !LeadHelper.HasMicroJoint(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_40(IDrawObject idrawObject_0)
	{
		return !LeadHelper.HasMicroJoint(idrawObject_0);
	}
}
