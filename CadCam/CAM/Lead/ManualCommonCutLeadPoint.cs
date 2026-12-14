using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class ManualCommonCutLeadPoint : CommonCutLeadPoint
{
	public ManualCommonCutLeadPoint(LeadPoint leadPoint_0)
		: base(leadPoint_0)
	{
	}

	public ManualCommonCutLeadPoint(NewLeadPointInput newLeadPointInput_0)
		: base(newLeadPointInput_0.GetLeadSettings())
	{
		method_5(newLeadPointInput_0, bool_0: false);
	}

	public ManualCommonCutLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0)
		: base(updateLeadPointInput_0.OldLeadPoint)
	{
		method_5(updateLeadPointInput_0, bool_0);
	}

	private void method_5(LeadPointInput leadPointInput_0, bool bool_0)
	{
		IDrawObject targetShape = leadPointInput_0.TargetShape;
		CAMShapeTool targetCamShape = leadPointInput_0.TargetCamShape;
		List<CAMShapeTool> nestedShapes = leadPointInput_0.NestedShapes;
		bool isAllowedToValidate = leadPointInput_0.IsAllowedToValidate;
		CamShape = targetCamShape;
		CloseShapeTool closedShapeOuterLayer = targetCamShape.CAMShapeParam.ClosedShapeOuterLayer;
		IDrawObject drawObject = targetShape.Clone();
		drawObject.Id = targetShape.Id;
		List<IDrawObject> list = new List<IDrawObject>();
		list.Add(drawObject);
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list);
		UnitPoint[] polylinePoints = targetShape.GetPolylinePoints(isAllPoints: true);
		if (bool_0)
		{
			closeShapeTool.CloseShapeParam.DrawingObjects.First().ShapeParam.ChangeParameterOrder();
			polylinePoints = closeShapeTool.CloseShapeParam.DrawingObjects.First().GetPolylinePoints(isAllPoints: true);
		}
		closeShapeTool.Id = targetShape.Id;
		DrawObjects = new List<IDrawObject> { targetShape.Clone() };
		OriginalDrawObject = targetShape;
		if (!GetCommonCutLeadPoint(polylinePoints, this, closedShapeOuterLayer, nestedShapes))
		{
			throw new LeadPointFailedException();
		}
		if (isAllowedToValidate)
		{
			LeadPoint leadPoint_ = this;
			leadPointInput_0.IsValid = LeadValidationHelper.IsValidLeadInOutPoints(closedShapeOuterLayer, ref leadPoint_, bool_0: false);
		}
	}

	public static bool GetCommonCutLeadPoint(UnitPoint[] unitPoint_0, LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0)
	{
		UnitPoint liPointOnShape = unitPoint_0.First();
		UnitPoint loPointOnShape = unitPoint_0.Last();
		leadPoint_0.LiPointOnShape = liPointOnShape;
		leadPoint_0.LoPointOnShape = loPointOnShape;
		leadPoint_0.IsLiloPointOnShapeDifferent = true;
		(leadPoint_0 as CommonCutLeadPoint).SetLeadObject();
		return true;
	}

	public static bool GetCommonCutLeadPoint(UnitPoint[] unitPoint_0, LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, bool bool_0, out bool? nullable_0)
	{
		nullable_0 = null;
		UnitPoint liPointOnShape = unitPoint_0.First();
		UnitPoint loPointOnShape = unitPoint_0.Last();
		leadPoint_0.LiPointOnShape = liPointOnShape;
		leadPoint_0.LoPointOnShape = loPointOnShape;
		leadPoint_0.IsLiloPointOnShapeDifferent = true;
		(leadPoint_0 as CommonCutLeadPoint).SetLeadObject();
		if (bool_0)
		{
			if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
			{
				nullable_0 = false;
			}
			if (!LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_0, bool_0: false))
			{
				nullable_0 = false;
			}
		}
		return true;
	}

	protected override LeadPoint CloneMember()
	{
		return new ManualCommonCutLeadPoint(this);
	}
}
