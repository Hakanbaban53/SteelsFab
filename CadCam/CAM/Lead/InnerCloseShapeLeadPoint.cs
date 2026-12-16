using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead;

[Serializable]
[ProtoContract]
public class InnerCloseShapeLeadPoint : CloseShapeLeadPoint
{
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
		bool bool_ = smethod_3(closeShapeTool);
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

	public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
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

}
