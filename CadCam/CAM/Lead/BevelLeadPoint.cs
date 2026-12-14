using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead;

[Serializable]
[ProtoContract]
public class BevelLeadPoint : LeadPoint
{
	[CompilerGenerated]
	private sealed class Class259
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}
	}

	[ProtoMember(1, AsReference = true)]
	public CloseShapeTool OriginalSideCloseShape;

	[ProtoMember(2)]
	private bool isInnerCloseShape;

	private double cuttingOffset;

	private double mExtraOffsetDistance { get; set; }

	public BevelLeadPoint()
	{
	}

	public BevelLeadPoint(BevelLeadPoint bevelLeadPoint_0)
		: base(bevelLeadPoint_0)
	{
	}

	public BevelLeadPoint(BevelLeadPoint bevelLeadPoint_0, bool bool_0)
		: base(bevelLeadPoint_0, bool_0)
	{
	}

	public BevelLeadPoint(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0)
		: base(newLeadPointInput_0.GetLeadSettings(), !(newLeadPointInput_0.TargetShape as CloseShapeTool).IsOuterShape)
	{
		bool flag;
		if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(newLeadPointInput_0.OriginalSideCloseShape)))
		{
			flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(newLeadPointInput_0.OriginalSideCloseShape, newLeadPointInput_0.BevelType);
		}
		if (BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(newLeadPointInput_0.OriginalSideCloseShape, newLeadPointInput_0.BevelType))
		{
			flag = false;
		}
		OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
		IsLiloPointOnShapeDifferent = false;
		if (flag)
		{
			IsLiloPointOnShapeDifferent = true;
		}
		CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
		Type = newLeadPointInput_0.BevelType;
		isInnerCloseShape = !(newLeadPointInput_0.TargetShape as CloseShapeTool).IsOuterShape;
		IsOuterLead = !isInnerCloseShape;
		CuttingDirection = ((!isInnerCloseShape) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
		LeadCuttingDirection.SetDirection(CuttingDirection);
		OperationMode = CommonEnums.eOperationMode.Cutting;
		DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
		CamShape = targetCamShape;
		OriginalDrawObject = idrawObject_0;
		cuttingOffset = Class208.smethod_1(newLeadPointInput_0.Configuration, IsOuterLead);
		if (flag)
		{
			if (!method_5(newLeadPointInput_0, this))
			{
				throw new LeadPointFailedException();
			}
		}
		else
		{
			bool bool_ = newLeadPointInput_0.IsAllowedToValidate;
			BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = BevelCloseShapeLeadPoint.smethod_25();
			if (bevelCloseShapeLeadPoint != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count == 1)
			{
				BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
				if (bevelLeadPoint != null)
				{
					LastCutEdgeHelper.CopyLastCutParameter(bevelLeadPoint.DrawObjects, DrawObjects);
				}
			}
			bool flag2 = method_21(newLeadPointInput_0, closeShapeTool, this, newLeadPointInput_0.NestedShapes, ref bool_, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.CanUseAlternativeLeadSettings, CuttingDirection);
			newLeadPointInput_0.IsValid = flag2;
			newLeadPointInput_0.IsAllowedToValidate = bool_;
			IsGeneratedBasedOnNewStrategy = true;
			if (!flag2)
			{
				throw new LeadPointFailedException();
			}
		}
		if (newLeadPointInput_0.Configuration.IsLaserMachine)
		{
			LeadStrategyHelper.smethod_70(this);
		}
	}

	public BevelLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0)
	{
		bool flag = false;
		OriginalSideCloseShape = updateLeadPointInput_0.OriginalSideCloseShape;
		IsLiloPointOnShapeDifferent = false;
		CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
		Type = updateLeadPointInput_0.BevelType;
		isInnerCloseShape = !(updateLeadPointInput_0.TargetShape as CloseShapeTool).IsOuterShape;
		IsOuterLead = !isInnerCloseShape;
		CuttingDirection = ((!isInnerCloseShape) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
		OperationMode = CommonEnums.eOperationMode.Cutting;
		DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
		CamShape = targetCamShape;
		OriginalDrawObject = idrawObject_0;
		cuttingOffset = Class208.smethod_1(updateLeadPointInput_0.Configuration, IsOuterLead);
		if (!flag)
		{
			bool bool_1 = updateLeadPointInput_0.IsAllowedToValidate;
			BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = BevelCloseShapeLeadPoint.smethod_25();
			if (bevelCloseShapeLeadPoint != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count == 1)
			{
				BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
				if (bevelLeadPoint != null)
				{
					LastCutEdgeHelper.CopyLastCutParameter(bevelLeadPoint.DrawObjects, DrawObjects);
				}
			}
			bool flag2 = method_22(updateLeadPointInput_0, closeShapeTool, this, updateLeadPointInput_0.NestedShapes, ref bool_1, updateLeadPointInput_0.WarnIntersectionAction, bool_1: false, CuttingDirection, bool_0);
			updateLeadPointInput_0.IsValid = flag2;
			updateLeadPointInput_0.IsAllowedToValidate = bool_1;
			IsGeneratedBasedOnNewStrategy = true;
			if (!flag2)
			{
				throw new LeadPointFailedException();
			}
		}
		if (updateLeadPointInput_0.Configuration.IsLaserMachine)
		{
			LeadStrategyHelper.smethod_70(this);
		}
	}

	public BevelLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0, bool bool_1)
	{
		OriginalSideCloseShape = updateLeadPointInput_0.OriginalSideCloseShape;
		IsLiloPointOnShapeDifferent = false;
		CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
		Type = updateLeadPointInput_0.BevelType;
		isInnerCloseShape = !(updateLeadPointInput_0.TargetShape as CloseShapeTool).IsOuterShape;
		IsOuterLead = !isInnerCloseShape;
		CuttingDirection = ((!isInnerCloseShape) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
		OperationMode = CommonEnums.eOperationMode.Cutting;
		bool flag = closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Circle;
		DrawObjects = ((!bool_1) ? updateLeadPointInput_0.OldLeadPoint.DrawObjects : closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId());
		if (flag)
		{
			DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
		}
		CamShape = targetCamShape;
		OriginalDrawObject = idrawObject_0;
		cuttingOffset = Class208.smethod_1(updateLeadPointInput_0.Configuration, IsOuterLead);
		if (updateLeadPointInput_0.OldLeadPoint.IsModified)
		{
			CopyValuesFromLeadPoint(updateLeadPointInput_0.OldLeadPoint);
		}
		LiloPointOnShape = updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape;
		SetManualCuttingDirectionSettings(updateLeadPointInput_0);
		bool bool_2 = updateLeadPointInput_0.IsAllowedToValidate;
		BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = BevelCloseShapeLeadPoint.smethod_25();
		if (bevelCloseShapeLeadPoint != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count == 1)
		{
			BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
			if (bevelLeadPoint != null)
			{
				LastCutEdgeHelper.CopyLastCutParameter(bevelLeadPoint.DrawObjects, DrawObjects);
			}
		}
		LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
		bool flag2 = method_23(updateLeadPointInput_0, closeShapeTool, this, updateLeadPointInput_0.NestedShapes, ref bool_2, CuttingDirection, bool_0);
		updateLeadPointInput_0.IsValid = flag2;
		updateLeadPointInput_0.IsAllowedToValidate = bool_2;
		IsGeneratedBasedOnNewStrategy = true;
		if (!flag2)
		{
			throw new LeadPointFailedException();
		}
		if (updateLeadPointInput_0.Configuration.IsLaserMachine)
		{
			LeadStrategyHelper.smethod_70(this);
		}
	}

	public BevelLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0, bool bool_1, bool bool_2)
		: base(updateLeadPointInput_0.Configuration.DefaultLeadSettings, bool_2)
	{
		OriginalSideCloseShape = updateLeadPointInput_0.OriginalSideCloseShape;
		IsLiloPointOnShapeDifferent = false;
		if (bool_0)
		{
			IsLiloPointOnShapeDifferent = true;
			CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(updateLeadPointInput_0.OldLeadPoint.DrawObjects, bool_0: true);
			closeShapeTool.IsOuterShape = !bool_2;
			updateLeadPointInput_0.TargetShape = closeShapeTool;
		}
		CloseShapeTool closeShapeTool2 = updateLeadPointInput_0.TargetShape as CloseShapeTool;
		CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
		Type = updateLeadPointInput_0.BevelType;
		isInnerCloseShape = !(updateLeadPointInput_0.TargetShape as CloseShapeTool).IsOuterShape;
		IsOuterLead = !isInnerCloseShape;
		CuttingDirection = ((!isInnerCloseShape) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
		OperationMode = CommonEnums.eOperationMode.Cutting;
		DrawObjects = closeShapeTool2.CloseShapeParam.DrawingObjects.CloneWithSameId();
		CamShape = targetCamShape;
		OriginalDrawObject = idrawObject_0;
		cuttingOffset = Class208.smethod_1(updateLeadPointInput_0.Configuration, IsOuterLead);
		if (updateLeadPointInput_0.OldLeadPoint.IsModified)
		{
			CopyValuesFromLeadPoint(updateLeadPointInput_0.OldLeadPoint);
		}
		SetManualCuttingDirectionSettings(updateLeadPointInput_0);
		LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
		if (bool_0 && !method_6(updateLeadPointInput_0, this))
		{
			throw new LeadPointFailedException();
		}
		if (updateLeadPointInput_0.Configuration.IsLaserMachine)
		{
			LeadStrategyHelper.smethod_70(this);
		}
		updateLeadPointInput_0.IsValid = true;
		updateLeadPointInput_0.IsAllowedToValidate = updateLeadPointInput_0.IsAllowedToValidate;
		IsGeneratedBasedOnNewStrategy = true;
	}

	private bool method_5(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0)
	{
		List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
		bool bool_ = true;
		List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
		ShapeHelper.ConnectShapes(ref list_);
		leadPoint_0.DrawObjects = list_;
		Configuration configuration = Configuration.GetConfiguration();
		IDrawObject idrawObject_ = leadPoint_0.DrawObjects.First();
		IDrawObject drawObject = leadPoint_0.DrawObjects.Last();
		UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_);
		UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
		leadPoint_0.LiPointOnShape = startPoint;
		leadPoint_0.LoPointOnShape = endPoint;
		if (isInnerCloseShape)
		{
			leadPoint_0.IsLeadInAsArcSelected = true;
			leadPoint_0.IsLeadOutAsArcSelected = true;
		}
		return method_7(list_, idrawObject_, drawObject, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput_0.BevelType, ref bool_, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.WarnIntersectionAction);
	}

	private bool method_6(UpdateLeadPointInput updateLeadPointInput_0, LeadPoint leadPoint_0)
	{
		List<IDrawObject> list_ = leadPoint_0.DrawObjects.CloneWithSameId();
		bool bool_ = true;
		List<IDrawObject> list_2 = ShapeHelper.ConvertShapesToLinesAndCurves(list_);
		ShapeHelper.ConnectShapes(ref list_2);
		leadPoint_0.CuttingDrawingObjects = list_2;
		if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
		{
			ShapeHelper.ReverseShapes(ref list_2);
		}
		Configuration configuration = Configuration.GetConfiguration();
		IDrawObject idrawObject_ = leadPoint_0.CuttingDrawingObjects.First();
		IDrawObject drawObject = leadPoint_0.CuttingDrawingObjects.Last();
		UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_);
		UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
		leadPoint_0.LiPointOnShape = startPoint;
		leadPoint_0.LoPointOnShape = endPoint;
		if (isInnerCloseShape)
		{
			leadPoint_0.IsLeadInAsArcSelected = true;
			leadPoint_0.IsLeadOutAsArcSelected = true;
		}
		return method_8(list_2, idrawObject_, drawObject, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, updateLeadPointInput_0.BevelType, ref bool_, updateLeadPointInput_0.NestedShapes, updateLeadPointInput_0.WarnIntersectionAction);
	}

	protected override LeadPoint CloneMember()
	{
		BevelLeadPoint bevelLeadPoint = new BevelLeadPoint(this, bool_0: true);
		bevelLeadPoint.CuttingDirection = CuttingDirection;
		bevelLeadPoint.OriginalSideCloseShape = OriginalSideCloseShape;
		return bevelLeadPoint;
	}

	private bool method_7(List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_1, Func<bool> func_0)
	{
		mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
		leadPoint_0.LiPointOnShape = unitPoint_0;
		if (idrawObject_0 is LineTool)
		{
			method_13(idrawObject_0 as LineTool, leadPoint_0, configuration_0);
		}
		else
		{
			if (!(idrawObject_0 is CurveTool))
			{
				throw new NotImplementedException();
			}
			method_15(idrawObject_0 as CurveTool, leadPoint_0, configuration_0);
		}
		mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
		leadPoint_0.LoPointOnShape = unitPoint_1;
		if (idrawObject_1 is LineTool)
		{
			method_17(idrawObject_1 as LineTool, leadPoint_0, configuration_0);
		}
		else
		{
			if (!(idrawObject_1 is CurveTool))
			{
				throw new NotImplementedException();
			}
			method_19(idrawObject_1 as CurveTool, leadPoint_0, configuration_0);
		}
		if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_1) && func_0 != null)
		{
			func_0();
			if (!Class206.bool_3)
			{
				throw new NotImplementedException();
			}
			bool_1 = false;
		}
		if (!LeadStrategyHelper.smethod_69(leadPoint_0, !bool_0))
		{
			return false;
		}
		CAxisHelper.SetCAxisStatus(bool_2: true);
		if (LeadHelper.smethod_108(leadPoint_0))
		{
			LeadHelper.smethod_110(leadPoint_0, cuttingOffset, configuration_0.IsLaserMachine);
		}
		return true;
	}

	private bool method_8(List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_1, Func<bool> func_0)
	{
		mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
		leadPoint_0.LiPointOnShape = unitPoint_0;
		if (idrawObject_0 is LineTool)
		{
			method_14(idrawObject_0 as LineTool, leadPoint_0, configuration_0);
		}
		else
		{
			if (!(idrawObject_0 is CurveTool))
			{
				throw new NotImplementedException();
			}
			method_16(idrawObject_0 as CurveTool, leadPoint_0, configuration_0);
		}
		mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
		leadPoint_0.LoPointOnShape = unitPoint_1;
		if (idrawObject_1 is LineTool)
		{
			method_18(idrawObject_1 as LineTool, leadPoint_0, configuration_0);
		}
		else
		{
			if (!(idrawObject_1 is CurveTool))
			{
				throw new NotImplementedException();
			}
			method_20(idrawObject_1 as CurveTool, leadPoint_0, configuration_0);
		}
		if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_1) && func_0 != null)
		{
			func_0();
			if (!Class206.bool_3)
			{
				throw new NotImplementedException();
			}
			bool_1 = false;
		}
		bool flag = true;
		bool bool_2 = !bool_0;
		flag = ((leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == leadPoint_0.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_0, leadPoint_0.Type, bool_2, bool_3: false, bool_4: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint_0, leadPoint_0.Type, bool_2, bool_3: false, bool_4: false));
		CAxisHelper.SetCAxisStatus(flag);
		if (LeadHelper.smethod_108(leadPoint_0))
		{
			LeadHelper.smethod_110(leadPoint_0, cuttingOffset, configuration_0.IsLaserMachine);
		}
		return flag;
	}

	private void method_9(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
		bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
		double leadInLength = leadPoint_0.LeadInLength;
		double leadInRadius = leadPoint_0.LeadInRadius;
		double leadInLength2 = leadPoint_0.LeadInLength;
		double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (isLeadInAsArcSelected)
		{
			if (leadInLength != 0.0 && leadInRadius != 0.0)
			{
				leadInRadius = 3.0 * num;
				leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
				double num2 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool_0: false);
				double num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
				if (leadInLength != 0.0 && leadInRadius != 0.0)
				{
					double double_ = num3 - num2;
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, double_, bool_0: true);
					leadPoint_0.LeadInArcCenterPoint = unitPoint;
				}
				else
				{
					leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
					leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
				}
			}
			else
			{
				leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
			}
		}
		else
		{
			double num4 = shapeAngle;
			leadInLength2 = 2.0 * num + mExtraOffsetDistance;
			double double_2 = num4 + 180.0;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength2, double_2, bool_0: true);
			leadPoint_0.LeadInLength = leadInLength2;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
		}
	}

	private void method_10(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
		double num = leadPoint_0.LeadOutLength;
		double num2 = leadPoint_0.LeadOutRadius;
		double num3 = leadPoint_0.LeadOutLength;
		double num4 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (isInnerCloseShape)
		{
			leadPoint_0.IsLeadOutAsArcSelected = false;
			num = CommonConstants.MMScan;
			num2 = CommonConstants.MMScan;
			num3 = CommonConstants.MMScan;
		}
		if (leadPoint_0.IsLeadOutAsArcSelected)
		{
			if (num != 0.0 && num2 != 0.0)
			{
				double num5 = num / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool_0: false);
				double num6 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
				double double_ = num6 + num5;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, num2, double_, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint;
			}
			else
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
			}
		}
		else
		{
			shapeAngle += 180.0;
			double double_2 = shapeAngle + 180.0;
			if (!isInnerCloseShape)
			{
				num3 = num4 + mExtraOffsetDistance;
			}
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num3, double_2, bool_0: true);
			leadPoint_0.LeadOutLength = num3;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
		}
	}

	private void method_11(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		double leadInLength = leadPoint_0.LeadInLength;
		double leadInRadius = leadPoint_0.LeadInRadius;
		double num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
		double num2 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (isInnerCloseShape)
		{
			leadPoint_0.IsLeadInAsArcSelected = true;
			leadInRadius = 3.0 * num2;
			leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
			CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
			IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
			double double_ = -1.0;
			if (originalSideObject == curveTool_0)
			{
				double_ = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
			}
			if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
			{
				if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
				{
					num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
			}
			else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
			{
				num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
			double num3 = curveTool_0.CurveParam.Radius * 2.0;
			if (num3.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
			{
				leadInRadius = num3 / 4.0;
				leadInLength = 0.79 * num3;
				leadPoint_0.LeadInRadius = leadInRadius;
				leadPoint_0.LeadInLength = leadInLength;
			}
			double num4 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadInRadius, bool_0: false);
			double double_2 = num - num4;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, double_2, bool_0: true);
			leadPoint_0.LeadInArcCenterPoint = unitPoint;
			return;
		}
		leadPoint_0.IsLeadInAsArcSelected = true;
		leadInRadius = 3.0 * num2;
		leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
		CloseShapeTool originalSideCloseShape2 = OriginalSideCloseShape;
		if (leadInLength != 0.0 && leadInRadius != 0.0)
		{
			num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
			IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
			double double_3 = -1.0;
			if (originalSideObject2 == curveTool_0)
			{
				double_3 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
			}
			if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
			{
				if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as CurveTool, double_3))
				{
					num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
			}
			else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_3))
			{
				num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
			double num5 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
			UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, bool_0: false);
			double num6 = num - num5 + 180.0;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadInRadius, num6, bool_0: true);
			leadPoint_0.LeadInArcCenterPoint = unitPoint2;
			leadPoint_0.LeadInLength = leadInLength;
			leadPoint_0.LeadInRadius = leadInRadius;
			leadPoint_0.LeadInAngle = num6;
		}
		else
		{
			leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
			leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
		}
	}

	private void method_12(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		double num = leadPoint_0.LeadOutLength;
		double num2 = leadPoint_0.LeadOutRadius;
		double num3 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
		double num4 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (isInnerCloseShape)
		{
			if (isInnerCloseShape)
			{
				leadPoint_0.IsLeadOutAsArcSelected = false;
				num = CommonConstants.MMScan;
				num2 = CommonConstants.MMScan;
			}
			if (num != 0.0 && num2 != 0.0)
			{
				CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
				num3 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
				IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
				double double_ = -1.0;
				if (originalSideObject == curveTool_0)
				{
					double_ = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
				}
				if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
				{
					if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
					{
						num3 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
					}
				}
				else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
				{
					num3 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
				double num5 = num / (Math.PI * 2.0 * num2) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num3 + 180.0), num2, bool_0: false);
				double double_2 = num3 + num5;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, num2, double_2, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint;
			}
			else
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
			}
			return;
		}
		leadPoint_0.IsLeadOutAsArcSelected = true;
		num2 = 3.0 * num4;
		num = 1.5 * num4 + mExtraOffsetDistance;
		if (num != 0.0 && num2 != 0.0)
		{
			CloseShapeTool originalSideCloseShape2 = OriginalSideCloseShape;
			num3 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
			IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
			double double_3 = -1.0;
			if (originalSideObject2 == curveTool_0)
			{
				double_3 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
			}
			if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
			{
				if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as CurveTool, double_3))
				{
					num3 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
			}
			else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_3))
			{
				num3 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
			double num6 = num / (Math.PI * 2.0 * num2) * 360.0;
			UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num3), num2, bool_0: false);
			double num7 = num3 + num6 + 180.0;
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num2, num7, bool_0: true);
			leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
			leadPoint_0.LeadOutLength = num;
			leadPoint_0.LeadOutRadius = num2;
			leadPoint_0.LeadOutAngle = num7;
		}
		else
		{
			leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
			leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
		}
	}

	public IDrawObject GetOriginalSideObject(IDrawObject idrawObject_0)
	{
		if (OriginalSideCloseShape == null)
		{
			return idrawObject_0;
		}
		IDrawObject drawObject = OriginalSideCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id || drawObject2.FamilyId == idrawObject_0.FamilyId);
		if (drawObject == null)
		{
			return idrawObject_0;
		}
		return drawObject;
	}

	private void method_13(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
		leadPoint_0.IsLeadInAsArcSelected = false;
		double leadInRadius = leadPoint_0.LeadInRadius;
		double leadInLength = leadPoint_0.LeadInLength;
		double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (isInnerCloseShape)
		{
			if (leadInLength == 0.0)
			{
				leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
				return;
			}
			leadInRadius = 3.0 * num;
			leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
			double double_ = shapeAngle + 90.0;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_, bool_0: true);
			leadPoint_0.LeadInLength = leadInLength;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
		}
		else
		{
			double num2 = shapeAngle;
			leadInLength = 2.0 * num + mExtraOffsetDistance;
			double double_2 = num2 + 180.0;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_2, bool_0: true);
			leadPoint_0.LeadInLength = leadInLength;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
		}
	}

	private void method_14(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
		leadPoint_0.IsLeadInAsArcSelected = false;
		double leadInRadius = leadPoint_0.LeadInRadius;
		double num = leadPoint_0.LeadInLength;
		double num2 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
		{
			num = (leadPoint_0.LeadInObject.ShapeParam as LineParameter).Length;
		}
		if (isInnerCloseShape)
		{
			if (num == 0.0)
			{
				leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
				return;
			}
			if (!leadPoint_0.IsModified)
			{
				leadInRadius = 3.0 * num2;
				num = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
			}
			double double_ = shapeAngle + 90.0;
			if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
			{
				double_ = shapeAngle - 90.0;
			}
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_, bool_0: true);
			leadPoint_0.LeadInLength = num;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
		}
		else
		{
			double num3 = shapeAngle;
			if (!leadPoint_0.IsModified)
			{
				num = 2.0 * num2 + mExtraOffsetDistance;
			}
			double double_2 = num3 + 180.0;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_2, bool_0: true);
			leadPoint_0.LeadInLength = num;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
		}
	}

	private void method_15(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		leadPoint_0.IsLeadInAsArcSelected = false;
		double leadInRadius = leadPoint_0.LeadInRadius;
		double leadInLength = leadPoint_0.LeadInLength;
		double num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
		double num2 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (isInnerCloseShape)
		{
			leadInRadius = 3.0 * num2;
			leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
			CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
			IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
			double double_ = -1.0;
			if (originalSideObject == curveTool_0)
			{
				double_ = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
			}
			if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
			{
				if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
				{
					num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
			}
			else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
			{
				num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
			double num3 = curveTool_0.CurveParam.Radius * 2.0;
			if (num3.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan) && !leadPoint_0.IsModified)
			{
				leadInRadius = num3 / 4.0;
				leadInLength = (leadPoint_0.LeadInLength = 0.79 * num3);
			}
			double double_2 = num + 180.0;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_2, bool_0: true);
			leadPoint_0.LeadInLength = leadInLength;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
			return;
		}
		leadInLength = 2.0 * num2 + mExtraOffsetDistance;
		CloseShapeTool originalSideCloseShape2 = OriginalSideCloseShape;
		if (leadInLength == 0.0)
		{
			leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
			leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
			return;
		}
		num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
		IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
		double double_3 = -1.0;
		if (originalSideObject2 == curveTool_0)
		{
			double_3 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
		}
		if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
		{
			if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as CurveTool, double_3))
			{
				num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
		}
		else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_3))
		{
			num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
		}
		double double_4 = num;
		leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_4, bool_0: true);
		leadPoint_0.LeadInLength = leadInLength;
		leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
	}

	private void method_16(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		leadPoint_0.IsLeadInAsArcSelected = false;
		double leadInRadius = leadPoint_0.LeadInRadius;
		double num = leadPoint_0.LeadInLength;
		double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
		double num3 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
		{
			num = (leadPoint_0.LeadInObject.ShapeParam as LineParameter).Length;
		}
		if (isInnerCloseShape)
		{
			if (!leadPoint_0.IsModified)
			{
				leadInRadius = 3.0 * num3;
				num = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
			}
			CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
			IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
			double double_ = -1.0;
			if (originalSideObject == curveTool_0)
			{
				double_ = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
			}
			if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
			{
				if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
				{
					num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
			}
			else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
			{
				num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
			double num4 = curveTool_0.CurveParam.Radius * 2.0;
			if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan) && !leadPoint_0.IsModified)
			{
				leadInRadius = num4 / 4.0;
				num = (leadPoint_0.LeadInLength = 0.79 * num4);
			}
			double double_2 = num2 + 180.0;
			if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
			{
				double_2 = num2 - 180.0;
			}
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_2, bool_0: true);
			leadPoint_0.LeadInLength = num;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
			return;
		}
		if (!leadPoint_0.IsModified)
		{
			num = 2.0 * num3 + mExtraOffsetDistance;
		}
		CloseShapeTool originalSideCloseShape2 = OriginalSideCloseShape;
		if (num == 0.0)
		{
			leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
			leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
			return;
		}
		num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
		IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
		double double_3 = -1.0;
		if (originalSideObject2 == curveTool_0)
		{
			double_3 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
		}
		if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
		{
			if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as CurveTool, double_3))
			{
				num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
		}
		else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_3))
		{
			num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
		}
		double double_4 = num2;
		if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
		{
			double_4 = num2 - 45.0;
		}
		leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_4, bool_0: true);
		leadPoint_0.LeadInLength = num;
		leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
	}

	private void method_17(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
		leadPoint_0.IsLeadOutAsArcSelected = false;
		double leadOutLength = leadPoint_0.LeadOutLength;
		double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
		{
			leadOutLength = (leadPoint_0.LeadInObject.ShapeParam as LineParameter).Length;
		}
		if (isInnerCloseShape)
		{
			leadOutLength = CommonConstants.MMScan;
			if (configuration_0.IsLaserMachine)
			{
				LeadStrategyHelper.smethod_71(ref leadOutLength);
				LeadStrategyHelper.smethod_70(leadPoint_0);
			}
			if (leadOutLength == 0.0)
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
				return;
			}
			double double_ = shapeAngle + 45.0;
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_, bool_0: true);
			leadPoint_0.LeadOutLength = leadOutLength;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
		}
		else
		{
			shapeAngle += 180.0;
			double double_2 = shapeAngle + 180.0;
			leadOutLength = num + mExtraOffsetDistance;
			if (configuration_0.IsLaserMachine)
			{
				LeadStrategyHelper.smethod_71(ref leadOutLength);
				LeadStrategyHelper.smethod_70(leadPoint_0);
			}
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_2, bool_0: true);
			leadPoint_0.LeadOutLength = leadOutLength;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
		}
	}

	private void method_18(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
		leadPoint_0.IsLeadOutAsArcSelected = false;
		double double_ = leadPoint_0.LeadOutLength;
		double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
		{
			double_ = (leadPoint_0.LeadOutObject.ShapeParam as LineParameter).Length;
		}
		if (isInnerCloseShape)
		{
			if (!leadPoint_0.IsModified)
			{
				double_ = CommonConstants.MMScan;
			}
			if (configuration_0.IsLaserMachine)
			{
				LeadStrategyHelper.smethod_71(ref double_);
				LeadStrategyHelper.smethod_70(leadPoint_0);
			}
			if (double_ == 0.0)
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
				return;
			}
			double double_2 = shapeAngle + 45.0;
			if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
			{
				double_2 = shapeAngle - 45.0;
			}
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, double_2, bool_0: true);
			leadPoint_0.LeadOutLength = double_;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
		}
		else
		{
			shapeAngle += 180.0;
			double double_3 = shapeAngle + 180.0;
			if (!leadPoint_0.IsModified)
			{
				double_ = num + mExtraOffsetDistance;
			}
			if (configuration_0.IsLaserMachine)
			{
				LeadStrategyHelper.smethod_71(ref double_);
				LeadStrategyHelper.smethod_70(leadPoint_0);
			}
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, double_3, bool_0: true);
			leadPoint_0.LeadOutLength = double_;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
		}
	}

	private void method_19(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		leadPoint_0.IsLeadOutAsArcSelected = false;
		double leadOutLength = leadPoint_0.LeadOutLength;
		double num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
		double num2 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (isInnerCloseShape)
		{
			leadOutLength = CommonConstants.MMScan;
			if (configuration_0.IsLaserMachine)
			{
				LeadStrategyHelper.smethod_71(ref leadOutLength);
				LeadStrategyHelper.smethod_70(leadPoint_0);
			}
			if (leadOutLength == 0.0)
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
				return;
			}
			CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
			num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
			IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
			double double_ = -1.0;
			if (originalSideObject == curveTool_0)
			{
				double_ = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
			}
			if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
			{
				if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
				{
					num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
			}
			else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
			{
				num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
			double double_2 = num + 180.0 - 45.0;
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_2, bool_0: true);
			leadPoint_0.LeadOutLength = leadOutLength;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
			return;
		}
		leadOutLength = num2 + mExtraOffsetDistance;
		if (configuration_0.IsLaserMachine)
		{
			LeadStrategyHelper.smethod_71(ref leadOutLength);
			LeadStrategyHelper.smethod_70(leadPoint_0);
		}
		if (leadOutLength == 0.0)
		{
			leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
			leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
			return;
		}
		CloseShapeTool originalSideCloseShape2 = OriginalSideCloseShape;
		num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
		IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
		double double_3 = -1.0;
		if (originalSideObject2 == curveTool_0)
		{
			double_3 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
		}
		if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
		{
			if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as CurveTool, double_3))
			{
				num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
		}
		else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_3))
		{
			num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
		}
		double double_4 = num - 45.0;
		leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_4, bool_0: true);
		leadPoint_0.LeadOutLength = leadOutLength;
		leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
	}

	private void method_20(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
	{
		leadPoint_0.IsLeadOutAsArcSelected = false;
		double double_ = leadPoint_0.LeadOutLength;
		double num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
		double num2 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
		if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
		{
			double_ = (leadPoint_0.LeadOutObject.ShapeParam as LineParameter).Length;
		}
		if (isInnerCloseShape)
		{
			if (!leadPoint_0.IsModified)
			{
				double_ = CommonConstants.MMScan;
			}
			if (configuration_0.IsLaserMachine)
			{
				LeadStrategyHelper.smethod_71(ref double_);
				LeadStrategyHelper.smethod_70(leadPoint_0);
			}
			if (double_ == 0.0)
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
				return;
			}
			CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
			num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
			IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
			double double_2 = -1.0;
			if (originalSideObject == curveTool_0)
			{
				double_2 = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
			}
			if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
			{
				if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_2))
				{
					num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
			}
			else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_2))
			{
				num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
			double double_3 = num + 180.0 - 45.0;
			if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
			{
				double_3 = num + 180.0 + 45.0;
			}
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, double_3, bool_0: true);
			leadPoint_0.LeadOutLength = double_;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
			return;
		}
		if (!leadPoint_0.IsModified)
		{
			double_ = num2 + mExtraOffsetDistance;
		}
		if (configuration_0.IsLaserMachine)
		{
			LeadStrategyHelper.smethod_71(ref double_);
			LeadStrategyHelper.smethod_70(leadPoint_0);
		}
		if (double_ == 0.0)
		{
			leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
			leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
			return;
		}
		CloseShapeTool originalSideCloseShape2 = OriginalSideCloseShape;
		num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
		IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
		double double_4 = -1.0;
		if (originalSideObject2 == curveTool_0)
		{
			double_4 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
		}
		if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
		{
			if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as CurveTool, double_4))
			{
				num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
			}
		}
		else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, double_4))
		{
			num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
		}
		double double_5 = num - 45.0;
		if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
		{
			double_5 = num;
		}
		leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, double_5, bool_0: true);
		leadPoint_0.LeadOutLength = double_;
		leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
	}

	public override bool Move(UnitPoint offset)
	{
		LiPointOnShape += offset;
		LoPointOnShape += offset;
		return base.Move(offset);
	}

	public override bool Rotate(double degree, UnitPoint refPoint)
	{
		LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
		LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
		bool result;
		if (result = base.Rotate(degree, refPoint))
		{
			CAxisHelper.ReCalculateCAxis(this);
		}
		return result;
	}

	public override bool Rotate(double degree, UnitPoint refPoint, bool validateCAxis)
	{
		LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
		LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
		bool result;
		if ((result = base.Rotate(degree, refPoint)) && validateCAxis)
		{
			CAxisHelper.ReCalculateCAxis(this);
		}
		return result;
	}

	protected override CloseShapeTool GetSideCloseShape()
	{
		return OriginalSideCloseShape;
	}

	private bool method_21(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, Func<bool> func_0, bool bool_1, CommonEnums.eRotationDirection eRotationDirection_0)
	{
		List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
		List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
		ShapeHelper.ConnectShapes(ref list_1);
		CloseShapeTool closeShapeTool = method_24(closeShapeTool_0, ref list_1);
		CloseShapeTool closeShapeTool_1 = method_24(closeShapeTool_0, ref list_1);
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(list_1);
		bool bool_2 = false;
		Configuration configuration = Configuration.GetConfiguration();
		bool flag = false;
		List<IDrawObject> list = new List<IDrawObject>();
		if (!isInnerCloseShape)
		{
			if (newLeadPointInput_0.LeadLocationStrategy != CuttingOrderHelper.smethod_34())
			{
				list = CuttingOrderHelper.smethod_39(newLeadPointInput_0.LeadLocationStrategy, list_1);
			}
			else
			{
				list = CuttingOrderHelper.GetRightBottomObjects(closeShapeTool_1, list_1);
				list = list.Where((IDrawObject idrawObject_0) => !LeadHelper.HasMicroJoint(idrawObject_0)).ToList();
			}
		}
		if (list.Count == 0)
		{
			list = list_1;
		}
		if (isInnerCloseShape)
		{
			for (int num = 0; num < list.Count; num++)
			{
				IDrawObject item = list[num];
				int int_ = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(item);
				bool bevelInnerCloseShapeLeadPointUsingFormulas;
				if (!(bevelInnerCloseShapeLeadPointUsingFormulas = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPointUsingFormulas(newLeadPointInput_0.BevelType, list_1, int_, closeShapeTool_1, closeShapeTool, list_0, configuration, ref leadPoint_0, ref bool_0, ref bool_2, bool_1)))
				{
					if (bool_2 && num == list.Count - 1 && func_0 != null)
					{
						func_0();
						if (Class206.bool_3)
						{
							num = -1;
							bool_0 = false;
						}
					}
					continue;
				}
				return bevelInnerCloseShapeLeadPointUsingFormulas;
			}
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				IDrawObject item2 = list[num2];
				int int_2 = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(item2);
				bool bevelInnerCloseShapeLeadPoint;
				if (!(bevelInnerCloseShapeLeadPoint = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPoint(newLeadPointInput_0.BevelType, list_1, int_2, closeShapeTool_1, closeShapeTool, list_0, configuration, ref leadPoint_0, ref bool_0, ref bool_2, bool_1, UnitPoint.Empty)))
				{
					if (bool_2 && num2 == list.Count - 1 && func_0 != null)
					{
						func_0();
						if (Class206.bool_3)
						{
							num2 = -1;
							bool_0 = false;
						}
					}
					continue;
				}
				return bevelInnerCloseShapeLeadPoint;
			}
		}
		else
		{
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				IDrawObject drawObject = list[num3];
				int int_3 = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
				bool bevelOuterCloseShapeLeadPoint;
				if (!(bevelOuterCloseShapeLeadPoint = LeadStrategyHelper.GetBevelOuterCloseShapeLeadPoint(newLeadPointInput_0.BevelType, list_1, int_3, closeShapeTool_1, closeShapeTool, list_0, ref leadPoint_0, ref bool_0, ref bool_2, bool_1, flag)) && !Class206.bool_3)
				{
					if (drawObject.ObjectType == CommonEnums.eShape.Curve && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop && !drawObject.ShapeParam.IsGeneratedObject())
					{
						if (!flag)
						{
							flag = true;
							num3--;
							continue;
						}
						flag = false;
					}
					if (bool_2 && num3 == list.Count - 1 && func_0 != null)
					{
						func_0();
						if (Class206.bool_3)
						{
							num3 = -1;
							bool_0 = false;
						}
					}
					continue;
				}
				return bevelOuterCloseShapeLeadPoint;
			}
		}
		return false;
	}

	private bool method_22(UpdateLeadPointInput updateLeadPointInput_0, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, Func<bool> func_0, bool bool_1, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2)
	{
		List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
		List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
		ShapeHelper.ConnectShapes(ref list_1);
		CloseShapeTool closeShapeTool_1 = method_24(closeShapeTool_0, ref list_1);
		CloseShapeTool closeShapeTool_2 = method_24(closeShapeTool_0, ref list_1);
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(list_1);
		bool bool_3 = false;
		Configuration configuration = Configuration.GetConfiguration();
		bool bool_4 = false;
		int int_ = 0;
		if (isInnerCloseShape)
		{
			bool flag = false;
			bool flag2 = true;
			if (!updateLeadPointInput_0.MousePoint.IsEmpty && closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1)
			{
				CommonEnums.eShape objectType = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType;
				if (objectType == CommonEnums.eShape.Circle || objectType == CommonEnums.eShape.Ellipse)
				{
					flag2 = false;
				}
			}
			if (flag2 && (flag = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPointUsingFormulas(updateLeadPointInput_0.BevelType, list_1, int_, closeShapeTool_2, closeShapeTool_1, list_0, configuration, ref leadPoint_0, ref bool_0, ref bool_3, bool_1)))
			{
				return flag;
			}
			if (flag = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPoint(updateLeadPointInput_0.BevelType, list_1, int_, closeShapeTool_2, closeShapeTool_1, list_0, configuration, ref leadPoint_0, ref bool_0, ref bool_3, bool_1, updateLeadPointInput_0.MousePoint))
			{
				return flag;
			}
		}
		else
		{
			bool flag3 = false;
			flag3 = ((!bool_2) ? LeadStrategyHelper.GetBevelOuterCloseShapeLeadPoint(updateLeadPointInput_0.BevelType, list_1, int_, closeShapeTool_2, closeShapeTool_1, list_0, ref leadPoint_0, ref bool_0, ref bool_3, bool_1, bool_4) : LeadStrategyHelper.GetBevelOuterCloseShapeLeadPointOnMove(updateLeadPointInput_0.BevelType, list_1, int_, closeShapeTool_2, closeShapeTool_1, list_0, ref leadPoint_0, ref bool_0, ref bool_3, bool_1, bool_4));
			if (flag3)
			{
				return flag3;
			}
		}
		return false;
	}

	private bool method_23(UpdateLeadPointInput updateLeadPointInput_0, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_1)
	{
		List<IDrawObject> list_1 = leadPoint_0.DrawObjects.CloneWithSameId();
		List<IDrawObject> list_2 = ShapeHelper.ConvertShapesToLinesAndCurves(list_1);
		ShapeHelper.ConnectShapes(ref list_2);
		CloseShapeTool closeShapeTool_1 = method_24(closeShapeTool_0, ref list_2);
		CloseShapeTool closeShapeTool_2 = method_24(closeShapeTool_0, ref list_2);
		bool bool_2 = false;
		bool bool_3 = false;
		bool bool_4 = false;
		int int_ = 0;
		if (isInnerCloseShape)
		{
			return LeadStrategyHelper.GetBevelInnerCloseShapeLeadPoint(updateLeadPointInput_0, list_2, int_, closeShapeTool_1, closeShapeTool_2, ref bool_2, ref leadPoint_0, ref bool_0, ref bool_2);
		}
		return LeadStrategyHelper.GetBevelOuterCloseShapeLeadPoint(updateLeadPointInput_0, list_2, int_, closeShapeTool_1, closeShapeTool_2, list_0, ref leadPoint_0, ref bool_0, ref bool_3, bool_2, bool_4);
	}

	private CloseShapeTool method_24(CloseShapeTool closeShapeTool_0, ref List<IDrawObject> list_0)
	{
		if (closeShapeTool_0 == null)
		{
			return null;
		}
		CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
		closeShapeTool.Id = closeShapeTool_0.Id;
		closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_0);
		return closeShapeTool;
	}

	private List<IDrawObject> method_25(bool bool_0, LeadPointInput leadPointInput_0, Configuration configuration_0, List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0)
	{
		if (leadPointInput_0.BevelType == BevelCuttingType.Top && !bool_0 && !BevelShapeHelper.HasBevelCloseShape(leadPointInput_0.OriginalSideCloseShape, BevelCuttingType.Bottom) && !LeadHelper.smethod_43(leadPointInput_0.OriginalSideCloseShape))
		{
			List<IDrawObject> list_1 = list_0.CloneWithSameId();
			CommonEnums.eArc3PDirection eArc3PDirection_ = (bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
			list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_1, eArc3PDirection_, bool_0: true);
			CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
			closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
			closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
			if (LoopHelper.CreateLoopsAutomatic(closeShapeTool, configuration_0.LoopSetting, leadPointInput_0.NestedShapes))
			{
				list_1 = closeShapeTool.CloseShapeParam.DrawingObjects;
				return ShapeHelper.ArrangeShapesInContinuousOrder(list_0, eArc3PDirection_, bool_0: true);
			}
		}
		return list_0;
	}

	public override List<IDrawObject> GetLeadPointDrawingBasedOnCuttingDirection(LeadPoint currentLeadPoint)
	{
		List<IDrawObject> list = currentLeadPoint.DrawObjects.CloneWithSameId();
		if (list != null && currentLeadPoint.LeadCuttingDirection != null && currentLeadPoint.LeadCuttingDirection.ManualCuttingDirection != currentLeadPoint.CuttingDirection)
		{
			bool bool_ = currentLeadPoint.CuttingDirection == CommonEnums.eRotationDirection.CW;
			if (!CAxisHelper.CalculateCAxisForLeadPointV2(currentLeadPoint, currentLeadPoint.Type, bool_, bool_3: false, bool_4: false, bool_5: true))
			{
				return new List<IDrawObject>();
			}
			list = currentLeadPoint.CuttingDrawingObjects;
			currentLeadPoint.CuttingDrawingObjects = null;
		}
		return list;
	}

	[CompilerGenerated]
	private static bool smethod_24(IDrawObject idrawObject_0)
	{
		return !LeadHelper.HasMicroJoint(idrawObject_0);
	}
}
