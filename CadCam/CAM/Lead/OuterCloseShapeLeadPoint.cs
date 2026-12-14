using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead;

[Serializable]
[ProtoContract]
public class OuterCloseShapeLeadPoint : CloseShapeLeadPoint
{
	public static bool TryAtBisectionalAngle { get; set; }

	public static bool IsClickedOnLoop { get; set; }

	public static double HitWidth { get; set; }

	private static LeadPoint mOldLeadPoint { get; set; }

	public OuterCloseShapeLeadPoint()
	{
	}

	public OuterCloseShapeLeadPoint(LeadPoint leadPoint_0)
		: base(leadPoint_0)
	{
	}

	public OuterCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0)
		: base(newLeadPointInput_0.GetLeadSettings(), bool_0: false)
	{
		CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
		List<CAMShapeTool> nestedShapes = newLeadPointInput_0.NestedShapes;
		bool bool_ = newLeadPointInput_0.IsAllowedToValidate;
		CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
		DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool, newLeadPointInput_0.NestedShapes);
		OriginalDrawObject = closeShapeTool;
		CamShape = targetCamShape;
		IsOuterLead = true;
		bool flag = LeadPoint.smethod_3(closeShapeTool);
		bool useManualLeadInLeadOutSettings = newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings;
		bool flag2 = false;
		if (useManualLeadInLeadOutSettings && !flag)
		{
			flag2 = ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, nestedShapes, ref bool_, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.CanUseAlternativeLeadSettings, TryAtBisectionalAngle, newLeadPointInput_0.LeadLocationStrategy, newLeadPointInput_0.TryLeadAt);
		}
		else
		{
			flag2 = LeadStrategyHelper.GetOuterCloseShapeLeadPoint(newLeadPointInput_0.BevelType, this, nestedShapes, ref bool_, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.LeadLocationStrategy, newLeadPointInput_0.TryLeadAt, newLeadPointInput_0.CanUseAlternativeLeadSettings, TryAtBisectionalAngle, flag);
			if (flag)
			{
				LeadPointType = CommonEnums.LeadPointType.TransitBevelLeadpoint;
			}
		}
		newLeadPointInput_0.IsValid = flag2;
		newLeadPointInput_0.IsAllowedToValidate = bool_;
		IsGeneratedBasedOnNewStrategy = true;
	}

	public OuterCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
		: base(newLeadPointInput_0.GetLeadSettings(), bool_0: false)
	{
		_ = newLeadPointInput_0.TargetShape;
		CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
		List<CAMShapeTool> nestedShapes = newLeadPointInput_0.NestedShapes;
		bool bool_ = newLeadPointInput_0.IsAllowedToValidate;
		CamShape = targetCamShape;
		CloseShapeTool closedShapeOuterLayer = targetCamShape.CAMShapeParam.ClosedShapeOuterLayer;
		DrawObjects = MergeBevelToSideWhileSideIsZero(closedShapeOuterLayer, newLeadPointInput_0.NestedShapes);
		OriginalDrawObject = closedShapeOuterLayer;
		IsOuterLead = true;
		bool flag = LeadPoint.smethod_3(closedShapeOuterLayer);
		bool useManualLeadInLeadOutSettings = newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings;
		bool flag2 = false;
		newLeadPointInput_0.IsValid = ((!useManualLeadInLeadOutSettings || flag) ? LeadStrategyHelper.GetOuterCloseShapeLeadPoint(newLeadPointInput_0.BevelType, this, mOldLeadPoint, nestedShapes, HitWidth, int_0, unitPoint_0, ref bool_, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.CanUseAlternativeLeadSettings, IsClickedOnLoop, TryAtBisectionalAngle, newLeadPointInput_0.TryLeadAt, flag) : ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, mOldLeadPoint, nestedShapes, HitWidth, int_0, unitPoint_0, ref bool_, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.CanUseAlternativeLeadSettings, IsClickedOnLoop, TryAtBisectionalAngle, newLeadPointInput_0.TryLeadAt));
		newLeadPointInput_0.IsAllowedToValidate = bool_;
		IsGeneratedBasedOnNewStrategy = true;
	}

	public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, int int_0, UnitPoint unitPoint_0, double double_0 = 0.0)
	{
		CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
		List<CAMShapeTool> nestedShapes = updateLeadPointInput_0.NestedShapes;
		bool bool_ = updateLeadPointInput_0.IsAllowedToValidate;
		CamShape = targetCamShape;
		CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
		DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool, updateLeadPointInput_0.NestedShapes);
		OriginalDrawObject = closeShapeTool;
		IsOuterLead = true;
		bool flag = LeadPoint.smethod_3(closeShapeTool);
		bool useManualLeadInLeadOutSettings = updateLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings;
		mOldLeadPoint = updateLeadPointInput_0.OldLeadPoint;
		bool flag2 = false;
		bool flag3 = false;
		if (useManualLeadInLeadOutSettings && !flag)
		{
			LeadPoint leadPoint_ = this;
			if (LeadStrategyHelper.smethod_38(this, mOldLeadPoint))
			{
				if (!flag3)
				{
					LeadHelper.smethod_104(ref leadPoint_, updateLeadPointInput_0.Configuration.DefaultLeadSettings);
				}
				else
				{
					LeadHelper.smethod_104(ref leadPoint_, updateLeadPointInput_0.Configuration.AlternativeLeadSettings);
				}
			}
			else
			{
				LeadHelper.smethod_106(ref leadPoint_, mOldLeadPoint, DrawObjects, double_0);
			}
			flag2 = ManualLeadStrategyHelper.GetOuterCloseShapeLeadPoint(this, mOldLeadPoint, nestedShapes, HitWidth, int_0, unitPoint_0, ref bool_, updateLeadPointInput_0.WarnIntersectionAction, flag3, IsClickedOnLoop, TryAtBisectionalAngle, updateLeadPointInput_0.TryLeadAt);
		}
		else
		{
			flag2 = LeadStrategyHelper.GetOuterCloseShapeLeadPoint(updateLeadPointInput_0.BevelType, this, mOldLeadPoint, nestedShapes, HitWidth, int_0, unitPoint_0, ref bool_, updateLeadPointInput_0.WarnIntersectionAction, flag3, IsClickedOnLoop, TryAtBisectionalAngle, updateLeadPointInput_0.TryLeadAt, flag);
		}
		mOldLeadPoint = null;
		updateLeadPointInput_0.IsValid = flag2;
		updateLeadPointInput_0.IsAllowedToValidate = bool_;
		IsGeneratedBasedOnNewStrategy = true;
	}

	public OuterCloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput_0, double double_0)
		: base(newLeadPointManuallyInput_0, bool_0: false, double_0)
	{
	}

	public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, double double_0)
		: base(updateLeadPointInput_0, bool_0: false, double_0)
	{
	}

	public OuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, double double_0, bool bool_0)
		: base(updateLeadPointInput_0.Configuration.DefaultLeadSettings, bool_0: false)
	{
		CAMShapeTool targetCamShape = updateLeadPointInput_0.TargetCamShape;
		CloseShapeTool closeShapeTool = updateLeadPointInput_0.TargetShape as CloseShapeTool;
		CamShape = targetCamShape;
		IsOuterLead = true;
		mOldLeadPoint = updateLeadPointInput_0.OldLeadPoint;
		DrawObjects = mOldLeadPoint.DrawObjects.CloneWithSameId();
		OriginalDrawObject = closeShapeTool;
		bool bool_1 = LeadPoint.smethod_3(closeShapeTool);
		bool bool_2 = false;
		bool bool_3 = false;
		bool bool_4 = false;
		if (mOldLeadPoint.IsModified)
		{
			CopyValuesFromLeadPoint(mOldLeadPoint);
		}
		LiloPointOnShape = mOldLeadPoint.LiloPointOnShape;
		SetManualCuttingDirectionSettings(updateLeadPointInput_0);
		LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
		bool outerCloseShapeLeadPointForCuttingDirection = LeadStrategyHelper.GetOuterCloseShapeLeadPointForCuttingDirection(this, updateLeadPointInput_0, ref bool_2, CuttingOrderHelper.smethod_34(), bool_3, bool_4, double_0, bool_1);
		updateLeadPointInput_0.IsValid = outerCloseShapeLeadPointForCuttingDirection;
		updateLeadPointInput_0.IsAllowedToValidate = updateLeadPointInput_0.IsAllowedToValidate;
		CuttingDrawingObjects = null;
		mOldLeadPoint = null;
	}

	private static bool smethod_28(UnitPoint[] unitPoint_0, LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, Func<bool> func_0, bool bool_1)
	{
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		bool flag = leadPoint_0.DrawObjects.Any((IDrawObject drawObject2) => drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
		string id = closeShapeTool.Id;
		List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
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
		List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
		ShapeHelper.ConnectShapes(ref list_1);
		ShapeHelper.GetShapePoints(list_1);
		CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
		if (direction == CommonEnums.eArc3PDirection.kCCW)
		{
			ShapeHelper.ReverseShapes(ref list_1);
		}
		CloseShapeTool closeShapeTool_ = (CloseShapeTool)closeShapeTool.Clone();
		closeShapeTool_.Id = id;
		closeShapeTool_.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool_.CloseShapeParam.DrawingObjects.AddRange(list_1);
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(list_1);
		int count = list_1.Count;
		bool flag2 = false;
		List<IDrawObject> bottomRightObjects = CuttingOrderHelper.GetBottomRightObjects(closeShapeTool, list_1);
		bottomRightObjects = bottomRightObjects.Where((IDrawObject idrawObject_2) => !LeadHelper.HasMicroJoint(idrawObject_2)).ToList();
		if (bottomRightObjects.Count == 0)
		{
			bottomRightObjects = list_1;
		}
		count = bottomRightObjects.Count;
		int count2 = list_1.Count;
		for (int num = 0; num < count; num++)
		{
			int num2 = closeShapeTool_.CloseShapeParam.DrawingObjects.IndexOf(bottomRightObjects[num]);
			int num3 = num2;
			int index = (count2 + num2 - 1) % count2;
			IDrawObject drawObject = list_1[num3];
			IDrawObject idrawObject_ = list_1[index];
			switch (drawObject.ObjectType)
			{
			default:
			{
				bool flag4 = false;
				bool flag5 = false;
				LineTool lineTool = drawObject as LineTool;
				List<UnitPoint> list = new List<UnitPoint>();
				list.Add(lineTool.LineParam.StartPoint);
				List<UnitPoint> list2 = list;
				UnitPoint unitPoint3 = LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
				if (flag)
				{
					list2.Add(unitPoint3);
				}
				foreach (UnitPoint item in list2)
				{
					if (flag4 = smethod_46(lineTool, idrawObject_, closeShapeTool, leadPoint_0, item))
					{
						if (item.Equals(unitPoint3))
						{
							flag5 = true;
						}
						break;
					}
				}
				if (bool_0 && flag4)
				{
					if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
					{
						flag4 = false;
						flag2 = true;
						goto IL_050e;
					}
					flag4 = true;
				}
				if (flag4 || num == count - 1)
				{
					List<IDrawObject> list4;
					if (flag5)
					{
						UnitPoint unitPoint4 = unitPoint3;
						UnitPoint startPoint = lineTool.LineParam.StartPoint;
						UnitPoint endPoint = lineTool.LineParam.EndPoint;
						List<IDrawObject> list3 = new List<IDrawObject>();
						list3.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint4, endPoint)));
						list3.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(startPoint, unitPoint4)));
						list4 = new List<IDrawObject>();
						list4.Add(list3[0]);
						if (num3 != list_1.Count - 1)
						{
							list4.AddRange(list_1.Skip(num3 + 1));
						}
						if (num3 > 0)
						{
							list4.AddRange(list_1.Take(num3));
						}
						list4.Add(list3[1]);
					}
					else
					{
						list4 = closeShapeTool_.CloseShapeParam.DrawingObjects.Skip(num3).ToList();
						list4.AddRange(closeShapeTool_.CloseShapeParam.DrawingObjects.Take(num3));
					}
					leadPoint_0.DrawObjects.Clear();
					leadPoint_0.DrawObjects.AddRange(list4);
					return flag4;
				}
				goto IL_050e;
			}
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool_ = (CurveTool)drawObject;
				bool flag6 = false;
				flag6 = ((!curveTool_.ShapeParam.IsGeneratedObject()) ? smethod_47(curveTool_, closeShapeTool, ref leadPoint_0, out var double_3) : smethod_43(curveTool_, closeShapeTool, count2, num3, ref leadPoint_0, out double_3));
				if (bool_0 && flag6)
				{
					if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
					{
						flag6 = false;
						flag2 = true;
						goto IL_050e;
					}
					flag6 = true;
				}
				if ((flag6 || num == count - 1) && smethod_44(ref closeShapeTool_, ref curveTool_, ref leadPoint_0, num3, count2, double_3))
				{
					return flag6;
				}
				goto IL_050e;
			}
			case CommonEnums.eShape.Circle:
				{
					CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
					for (int num4 = 0; num4 < 360; num4 += 45)
					{
						leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num4, bool_0: true);
						if (isLeadInAsArcSelected)
						{
							double num5 = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
							num5 = (double)(num4 + 180) - num5;
							UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), leadInRadius, bool_0: false);
							leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num5, bool_0: true);
							leadPoint_0.LeadInArcCenterPoint = unitPoint;
						}
						else
						{
							double double_ = (double)(num4 + 90) - leadInAngle;
							leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength, double_, bool_0: true);
						}
						if (isLeadOutAsArcSelected)
						{
							if (leadOutLength2 != 0.0 && leadOutRadius != 0.0)
							{
								double num6 = leadOutLength2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
								num6 = (double)(num4 - 180) + num6;
								UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), leadOutRadius, bool_0: false);
								leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, num6, bool_0: true);
								leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
							}
							else
							{
								leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
								leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
							}
						}
						else
						{
							double double_2 = (double)(num4 - 90) + leadOutAngle;
							leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadOutLength, double_2, bool_0: true);
						}
						bool flag3 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0: false);
						if (bool_0 && flag3)
						{
							if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
							{
								flag3 = true;
							}
							else
							{
								flag3 = false;
								flag2 = true;
							}
						}
						if (flag3)
						{
							if ((double)num4 == 0.0)
							{
								leadPoint_0.DrawObjects.Clear();
								leadPoint_0.DrawObjects.AddRange(closeShapeTool_.CloseShapeParam.DrawingObjects);
								return true;
							}
							closeShapeTool_.CloseShapeParam.DrawingObjects.Clear();
							double num7 = (double)num4 + 180.0;
							CurveParameter curveParameter = new CurveParameter(circleParameter.CenterPoint, circleParameter.Radius, num4, num7);
							curveParameter.Direction = CommonEnums.eArc3PDirection.kCW;
							CurveParameter shapeParam = curveParameter;
							closeShapeTool_.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
							CurveParameter curveParameter2 = new CurveParameter(circleParameter.CenterPoint, circleParameter.Radius, num7, num4);
							curveParameter2.Direction = CommonEnums.eArc3PDirection.kCW;
							CurveParameter shapeParam2 = curveParameter2;
							closeShapeTool_.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
							leadPoint_0.DrawObjects.Clear();
							leadPoint_0.DrawObjects.AddRange(closeShapeTool_.CloseShapeParam.DrawingObjects);
							return flag3;
						}
					}
					goto IL_050e;
				}
				IL_050e:
				if (flag2 && num == count - 1 && bool_1)
				{
					if (!func_0())
					{
						throw new LeadPointFailedException();
					}
					num = -1;
					bool_0 = false;
				}
				break;
			}
		}
		throw new LeadPointFailedException();
	}

	private static bool smethod_29(LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, Func<bool> func_0, bool bool_1)
	{
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		bool flag = leadPoint_0.DrawObjects.Any((IDrawObject drawObject) => drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
		string id = closeShapeTool.Id;
		List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
		List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
		ShapeHelper.ConnectShapes(ref list_1);
		CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
		if (direction == CommonEnums.eArc3PDirection.kCCW)
		{
			ShapeHelper.ReverseShapes(ref list_1);
		}
		CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
		closeShapeTool2.Id = id;
		closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(list_1);
		closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
		int count = list_1.Count;
		bool bool_2 = false;
		List<LoopDetails> list_2 = new List<LoopDetails>();
		if (flag)
		{
			list_2 = LeadHelper.GetLoopDetails(closeShapeTool2);
			LeadHelper.RemoveLoops(list_2, closeShapeTool2.CloseShapeParam.DrawingObjects);
			LeadHelper.RemoveLoops(list_2, closeShapeTool.CloseShapeParam.DrawingObjects);
			LeadHelper.RemoveLoops(list_2, list_1);
		}
		List<IDrawObject> rightBottomObjects = CuttingOrderHelper.GetRightBottomObjects(closeShapeTool, list_1);
		rightBottomObjects = rightBottomObjects.Where((IDrawObject idrawObject_2) => LeadHelper.HasMicroJoint(idrawObject_2)).ToList();
		if (rightBottomObjects.Count == 0)
		{
			rightBottomObjects = list_1;
		}
		count = rightBottomObjects.Count;
		_ = list_1.Count;
		int num = 0;
		bool result;
		while (true)
		{
			if (num < count)
			{
				IDrawObject idrawObject_ = rightBottomObjects[num];
				LoopDetails loopDetails = null;
				if (flag)
				{
					loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(idrawObject_, list_2);
					LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool2.CloseShapeParam.DrawingObjects);
					LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
					LeadHelper.AddLoops(list_2, loopDetails, list_1);
				}
				int num2 = closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(rightBottomObjects[num]);
				int int_ = num2;
				if (result = smethod_32(list_1, int_, closeShapeTool, closeShapeTool2, list_0, ref leadPoint_0, ref bool_0, ref bool_2, bool_1))
				{
					break;
				}
				if (flag)
				{
					LeadHelper.RemoveLoops(list_2, closeShapeTool2.CloseShapeParam.DrawingObjects);
					LeadHelper.RemoveLoops(list_2, closeShapeTool.CloseShapeParam.DrawingObjects);
					LeadHelper.RemoveLoops(list_2, list_1);
					loopDetails = null;
					LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool2.CloseShapeParam.DrawingObjects);
					LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
					LeadHelper.AddLoops(list_2, loopDetails, list_1);
				}
				if (bool_2 && num == count - 1 && bool_1)
				{
					if (!func_0())
					{
						throw new LeadPointFailedException();
					}
					num = -1;
					bool_0 = false;
				}
				num++;
				continue;
			}
			throw new LeadPointFailedException();
		}
		return result;
	}

	private static bool smethod_30(LeadPoint leadPoint_0, List<CAMShapeTool> list_0, int int_0, UnitPoint unitPoint_0, ref bool bool_0, Func<bool> func_0, bool bool_1)
	{
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		bool flag = leadPoint_0.DrawObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
		string id = closeShapeTool.Id;
		List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
		List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
		ShapeHelper.ConnectShapes(ref list_1);
		CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
		if (direction == CommonEnums.eArc3PDirection.kCCW)
		{
			ShapeHelper.ReverseShapes(ref list_1);
		}
		CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
		closeShapeTool2.Id = id;
		closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(list_1);
		closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
		bool bool_2 = false;
		int num = int_0;
		UnitPoint unitPoint = unitPoint_0;
		if (IsClickedOnLoop && flag)
		{
			List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShapeTool2);
			LoopDetails loopDetails2 = LeadHelper.FindLoopBasedOnPoint(unitPoint_0, loopDetails, HitWidth);
			if (loopDetails2 == null)
			{
				return false;
			}
			LeadHelper.RemoveLoop(loopDetails2, closeShapeTool2.CloseShapeParam.DrawingObjects);
			LeadHelper.RemoveLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
			LeadHelper.RemoveLoop(loopDetails2, list_1);
			unitPoint_0 = loopDetails2.MeetPoint;
			int_0 = smethod_31(list_1, unitPoint_0);
			if (int_0 == -1)
			{
				int_0 = num;
				unitPoint_0 = unitPoint;
				LeadHelper.AddLoop(loopDetails2, closeShapeTool2.CloseShapeParam.DrawingObjects);
				LeadHelper.AddLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
				LeadHelper.AddLoop(loopDetails2, list_1);
				IsClickedOnLoop = false;
				if (list_1[int_0].OperationMode.Mode == CommonEnums.eOperationMode.Loop)
				{
					return false;
				}
			}
		}
		bool result;
		if (!(result = smethod_33(list_1, int_0, unitPoint_0, closeShapeTool, closeShapeTool2, list_0, ref leadPoint_0, ref bool_0, ref bool_2, bool_1)))
		{
			if (bool_2 && bool_1)
			{
				if (!func_0())
				{
					throw new LeadPointFailedException();
				}
				bool_0 = false;
			}
			throw new LeadPointFailedException();
		}
		return result;
	}

	private static int smethod_31(List<IDrawObject> list_0, UnitPoint unitPoint_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
				if (!(drawObject as CurveTool).CurveParam.StartPoint.EqualsInPrecision(unitPoint_0, 0.001))
				{
					if ((drawObject as CurveTool).CurveParam.EndPoint.EqualsInPrecision(unitPoint_0, 0.001))
					{
						return i;
					}
					break;
				}
				return i;
			case CommonEnums.eShape.Line:
				if (!(drawObject as LineTool).LineParam.StartPoint.EqualsInPrecision(unitPoint_0, 0.001))
				{
					if ((drawObject as LineTool).LineParam.EndPoint.EqualsInPrecision(unitPoint_0, 0.001))
					{
						return i;
					}
					break;
				}
				return i;
			}
		}
		return -1;
	}

	private static bool smethod_32(List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, ref LeadPoint leadPoint_0, ref bool bool_0, ref bool bool_1, bool bool_2)
	{
		IDrawObject idrawObject_ = list_0[int_0];
		UnitPoint rightBottomPoint = CuttingOrderHelper.GetRightBottomPoint(idrawObject_);
		return smethod_33(list_0, int_0, rightBottomPoint, closeShapeTool_0, closeShapeTool_1, list_1, ref leadPoint_0, ref bool_0, ref bool_1, bool_2);
	}

	private static bool smethod_33(List<IDrawObject> list_0, int int_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, ref LeadPoint leadPoint_0, ref bool bool_0, ref bool bool_1, bool bool_2)
	{
		Configuration configuration = Configuration.GetConfiguration();
		Class208.smethod_1(configuration, bool_0: true);
		int index = ((int_0 == 0) ? (list_0.Count - 1) : (int_0 - 1));
		int index2 = ((int_0 != list_0.Count - 1) ? (int_0 + 1) : 0);
		IDrawObject drawObject = list_0[index];
		IDrawObject drawObject2 = list_0[int_0];
		IDrawObject drawObject3 = list_0[index2];
		double connectionTolerance = CommonConstants.ConnectionTolerance;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = true;
		if (drawObject2.ObjectType == CommonEnums.eShape.Curve && !drawObject2.ShapeParam.IsGeneratedObject() && unitPoint_0.EqualsInPrecision4((drawObject2 as CurveTool).CurveParam.ArcCenter))
		{
			flag3 = false;
		}
		if (drawObject2.ObjectType != CommonEnums.eShape.Circle && flag3)
		{
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
				if (unitPoint_0.IsConnected(curveParameter.EndPoint, connectionTolerance))
				{
					flag = true;
				}
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
				if (unitPoint_0.IsConnected(lineParameter.EndPoint, connectionTolerance))
				{
					flag = true;
				}
				break;
			}
			}
			if (!flag)
			{
				IDrawObject drawObject4 = drawObject2;
				drawObject2 = drawObject3;
				drawObject = drawObject4;
				int_0 = list_0.IndexOf(drawObject2);
				unitPoint_0 = CuttingOrderHelper.GetRightBottomPoint(drawObject2);
				index2 = ShapeHelper.GetNextIndex(int_0, list_0.Count);
				drawObject3 = list_0[index2];
			}
		}
		if (flag3)
		{
			switch (drawObject2.ObjectType)
			{
			case CommonEnums.eShape.Curve:
				switch (drawObject.ObjectType)
				{
				case CommonEnums.eShape.Curve:
				{
					bool flag5 = true;
					if (drawObject2.ShapeParam.IsGeneratedObject())
					{
						IDrawObject drawObject7 = smethod_35(drawObject2, list_0);
						if (drawObject7.ObjectType == CommonEnums.eShape.Line)
						{
							flag5 = false;
							if (!(flag2 = smethod_37(drawObject7 as LineTool, drawObject as CurveTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_0, bool_0: true, ref bool_0, ref bool_1, bool_2)))
							{
								flag5 = true;
							}
						}
					}
					if (drawObject.ShapeParam.IsGeneratedObject())
					{
						IDrawObject drawObject8 = smethod_34(drawObject, list_0);
						if (drawObject8.ObjectType == CommonEnums.eShape.Line)
						{
							flag5 = false;
							if (!(flag2 = smethod_38(drawObject2 as CurveTool, drawObject8 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_0, bool_0: true, ref bool_0, ref bool_1, bool_2)))
							{
								flag5 = true;
							}
						}
					}
					if (flag5)
					{
						flag2 = smethod_39(drawObject2 as CurveTool, drawObject as CurveTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_0, TryAtBisectionalAngle, ref bool_0, ref bool_1, bool_2);
					}
					break;
				}
				case CommonEnums.eShape.Line:
				{
					bool flag5 = true;
					if (drawObject2.ShapeParam.IsGeneratedObject())
					{
						IDrawObject drawObject6 = smethod_35(drawObject2, list_0);
						if (drawObject6.ObjectType == CommonEnums.eShape.Line)
						{
							flag5 = false;
							if (!(flag2 = smethod_36(drawObject6 as LineTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_0, bool_0: true, ref bool_0, ref bool_1, bool_2)))
							{
								flag5 = true;
							}
						}
						if (drawObject6.ObjectType == CommonEnums.eShape.Curve)
						{
							flag5 = false;
							if (!(flag2 = smethod_38(drawObject6 as CurveTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_0, bool_0: true, ref bool_0, ref bool_1, bool_2)))
							{
								flag5 = true;
							}
						}
					}
					if (flag5)
					{
						flag2 = smethod_38(drawObject2 as CurveTool, drawObject as LineTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_0, bool_0: false, ref bool_0, ref bool_1, bool_2);
					}
					break;
				}
				}
				break;
			case CommonEnums.eShape.Line:
				switch (drawObject.ObjectType)
				{
				case CommonEnums.eShape.Curve:
				{
					bool flag4 = true;
					if (drawObject.ShapeParam.IsGeneratedObject())
					{
						IDrawObject drawObject5 = smethod_34(drawObject, list_0);
						if (drawObject5.ObjectType == CommonEnums.eShape.Line)
						{
							flag4 = false;
							if (!(flag2 = smethod_36(drawObject2 as LineTool, drawObject5 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_0, bool_0: true, ref bool_0, ref bool_1, bool_2)))
							{
								flag4 = true;
							}
						}
						if (drawObject5.ObjectType == CommonEnums.eShape.Curve)
						{
							flag4 = false;
							if (!(flag2 = smethod_37(drawObject2 as LineTool, drawObject5 as CurveTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_0, bool_0: true, ref bool_0, ref bool_1, bool_2)))
							{
								flag4 = true;
							}
						}
					}
					if (flag4)
					{
						flag2 = smethod_37(drawObject2 as LineTool, drawObject as CurveTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_0, bool_0: false, ref bool_0, ref bool_1, bool_2);
					}
					break;
				}
				case CommonEnums.eShape.Line:
					flag2 = smethod_36(drawObject2 as LineTool, drawObject as LineTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_0, bool_0: false, ref bool_0, ref bool_1, bool_2);
					break;
				}
				break;
			case CommonEnums.eShape.Circle:
				flag2 = smethod_40(drawObject2 as CircleTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_0, ref bool_0, ref bool_1, bool_2);
				break;
			case CommonEnums.eShape.Ellipse:
				flag2 = smethod_41(drawObject2 as EllipseTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_0, ref bool_0, ref bool_1, bool_2);
				break;
			}
		}
		else
		{
			TryAtBisectionalAngle = true;
			flag2 = smethod_39(drawObject2 as CurveTool, null, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_0, TryAtBisectionalAngle, ref bool_0, ref bool_1, bool_2);
			TryAtBisectionalAngle = false;
		}
		if (flag2 && drawObject2.ObjectType != CommonEnums.eShape.Circle)
		{
			int count = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
			List<IDrawObject> list = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(count).ToList();
			list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(count));
			leadPoint_0.DrawObjects.Clear();
			leadPoint_0.DrawObjects.AddRange(list);
		}
		if (flag2)
		{
			smethod_49(leadPoint_0, configuration);
		}
		return flag2;
	}

	private static IDrawObject smethod_34(IDrawObject idrawObject_0, List<IDrawObject> list_0)
	{
		int num = list_0.IndexOf(idrawObject_0);
		int index = ((num == 0) ? (list_0.Count - 1) : (num - 1));
		return list_0[index];
	}

	private static IDrawObject smethod_35(IDrawObject idrawObject_0, List<IDrawObject> list_0)
	{
		int num = list_0.IndexOf(idrawObject_0);
		int index = ((num != list_0.Count - 1) ? (num + 1) : 0);
		return list_0[index];
	}

	private static bool smethod_36(LineTool lineTool_0, LineTool lineTool_1, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_0, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double double_ = 0.0;
		double num4 = 0.0;
		double double_2 = 0.0;
		if (bool_3)
		{
			num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
			num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
			num3 = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001);
			double_ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
			num4 = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001);
			double_2 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
		}
		leadPoint_0.LeadInRadius = num3;
		leadPoint_0.LeadOutRadius = num4;
		bool flag = false;
		double num5 = Class208.smethod_1(configuration_0, bool_0: true);
		leadPoint_0.IsLeadInAsArcSelected = false;
		leadPoint_0.IsLeadOutAsArcSelected = false;
		if (bool_0)
		{
			unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
		}
		if (unitPoint_0 != UnitPoint.Empty)
		{
			leadPoint_0.LiloPointOnShape = unitPoint_0;
			bool flag2 = smethod_42(leadPoint_0, mOldLeadPoint);
			if (!bool_3 && flag2)
			{
				num = 2.0 * num5;
				num2 = num5;
			}
			else
			{
				num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
				num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
			}
			double num6 = 0.0;
			double num7 = 0.0;
			LineTool lineTool = lineTool_1.Clone() as LineTool;
			LineTool lineTool2 = lineTool_0.Clone() as LineTool;
			if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_0.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_0.LiloPointOnShape))
			{
				if (bool_0)
				{
					lineTool.LineParam.EndPoint = leadPoint_0.LiloPointOnShape;
					lineTool2.LineParam.StartPoint = leadPoint_0.LiloPointOnShape;
				}
				num7 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool.LineParam.StartPoint);
				num6 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool2.LineParam.EndPoint);
			}
			else
			{
				if (bool_0)
				{
					lineTool.LineParam.StartPoint = leadPoint_0.LiloPointOnShape;
					lineTool2.LineParam.EndPoint = leadPoint_0.LiloPointOnShape;
				}
				num7 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool.LineParam.EndPoint);
				num6 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool2.LineParam.StartPoint);
			}
			double double_3 = num6 + 180.0;
			double double_4 = num7 + 180.0;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num, double_3, bool_0: true);
			leadPoint_0.LeadInLength = num;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num2, double_4, bool_0: true);
			leadPoint_0.LeadOutLength = num2;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
			flag = LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, num3, double_, num4, double_2, ref leadPoint_0);
			if (bool_1 && flag)
			{
				if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
				{
					flag = true;
				}
				else
				{
					flag = false;
					bool_2 = true;
				}
			}
			if (flag && bool_0)
			{
				int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
				double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
				if (smethod_44(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_0, int_1, int_0, curveBisectorAngle))
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	private static bool smethod_37(LineTool lineTool_0, CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_0, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
	{
		double num = 0.0;
		double double_ = 0.0;
		double num2 = 0.0;
		double double_2 = 0.0;
		double leadOutRadius = 0.0;
		double num3 = 0.0;
		if (bool_3)
		{
			num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
			double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
			num2 = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001);
			double_2 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
			leadOutRadius = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001);
			num3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
		}
		leadPoint_0.LeadInRadius = num2;
		leadPoint_0.LeadOutRadius = leadOutRadius;
		bool flag = false;
		double num4 = Class208.smethod_1(configuration_0, bool_0: true);
		leadPoint_0.IsLeadInAsArcSelected = false;
		leadPoint_0.IsLeadOutAsArcSelected = true;
		if (bool_0)
		{
			UnitPoint unitPoint_1 = UnitPoint.Empty;
			UnitPoint unitPoint_2 = UnitPoint.Empty;
			if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: false) == 0)
			{
				return false;
			}
			unitPoint_0 = unitPoint_1;
		}
		if (unitPoint_0 != UnitPoint.Empty)
		{
			leadPoint_0.LiloPointOnShape = unitPoint_0;
			bool flag2 = smethod_42(leadPoint_0, mOldLeadPoint);
			if (!bool_3 && flag2)
			{
				num = 2.0 * num4;
				leadOutRadius = curveTool_0.CurveParam.Radius;
				num3 = 1.5 * num4;
			}
			else
			{
				num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
				leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
				num3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
			}
			LineTool lineTool = lineTool_0.Clone() as LineTool;
			double num5 = 0.0;
			double num6 = 0.0;
			lineTool = lineTool_0.Clone() as LineTool;
			if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_0.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_0.LiloPointOnShape))
			{
				if (bool_0)
				{
					lineTool.LineParam.EndPoint = leadPoint_0.LiloPointOnShape;
				}
				num5 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool.LineParam.StartPoint);
			}
			else
			{
				if (bool_0)
				{
					lineTool.LineParam.StartPoint = leadPoint_0.LiloPointOnShape;
				}
				num5 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool.LineParam.EndPoint);
			}
			num6 = num5 + 180.0;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num, num6, bool_0: true);
			leadPoint_0.LeadInLength = num;
			leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInPoint);
			if (num3 != 0.0 && leadOutRadius != 0.0)
			{
				double num7 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
				if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
				{
					num7 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
				double num8 = num3 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num7), leadOutRadius, bool_0: false);
				double num9 = num7 + num8 + 180.0;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, num9, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint;
				leadPoint_0.LeadOutLength = num3;
				leadPoint_0.LeadOutRadius = leadOutRadius;
				leadPoint_0.LeadOutAngle = num9;
			}
			else
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
				leadOutRadius = 0.0;
			}
			flag = LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, double_, num2, double_2, leadOutRadius, num3, ref leadPoint_0);
			if (bool_1 && flag)
			{
				if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
				{
					flag = true;
				}
				else
				{
					flag = false;
					bool_2 = true;
				}
			}
			if (flag && bool_0)
			{
				int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
				if (smethod_45(ref closeShapeTool_1, ref leadPoint_0, int_1, int_0))
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	private static bool smethod_38(CurveTool curveTool_0, LineTool lineTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_0, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
	{
		double double_ = 0.0;
		double num = 0.0;
		double leadInRadius = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double double_2 = 0.0;
		if (bool_3)
		{
			double_ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
			num = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
			leadInRadius = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001);
			num2 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
			num3 = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001);
			double_2 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
		}
		leadPoint_0.LeadInRadius = leadInRadius;
		leadPoint_0.LeadOutRadius = num3;
		bool flag = false;
		double num4 = Class208.smethod_1(configuration_0, bool_0: true);
		leadPoint_0.IsLeadInAsArcSelected = true;
		leadPoint_0.IsLeadOutAsArcSelected = false;
		if (bool_0)
		{
			UnitPoint unitPoint_1 = UnitPoint.Empty;
			UnitPoint unitPoint_2 = UnitPoint.Empty;
			if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: true) == 0)
			{
				return false;
			}
			unitPoint_0 = unitPoint_1;
		}
		if (unitPoint_0 != UnitPoint.Empty)
		{
			leadPoint_0.LiloPointOnShape = unitPoint_0;
			bool flag2 = smethod_42(leadPoint_0, mOldLeadPoint);
			if (!bool_3 && flag2)
			{
				num2 = 2.0 * num4;
				leadInRadius = curveTool_0.CurveParam.Radius;
				num = 1.5 * num4;
			}
			else
			{
				num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
				leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
				num = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
			}
			double num5 = 0.0;
			double num6 = 0.0;
			LineTool lineTool = lineTool_0.Clone() as LineTool;
			if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_0.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_0.LiloPointOnShape))
			{
				if (bool_0)
				{
					lineTool.LineParam.EndPoint = leadPoint_0.LiloPointOnShape;
				}
				num5 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool.LineParam.StartPoint);
			}
			else
			{
				if (bool_0)
				{
					lineTool.LineParam.StartPoint = leadPoint_0.LiloPointOnShape;
				}
				num5 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool.LineParam.EndPoint);
			}
			num6 = num5 + 180.0;
			if (num2 != 0.0 && leadInRadius != 0.0)
			{
				double num7 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
				if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
				{
					num7 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
				}
				double num8 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
				UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num7), leadInRadius, bool_0: false);
				double num9 = num7 - num8 + 180.0;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num9, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint;
				leadPoint_0.LeadInLength = num2;
				leadPoint_0.LeadInRadius = leadInRadius;
				leadPoint_0.LeadInAngle = num9;
			}
			else
			{
				leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
			}
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num, num6, bool_0: true);
			leadPoint_0.LeadOutLength = num;
			leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutPoint);
			flag = LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, double_, num, leadInRadius, num2, num3, double_2, ref leadPoint_0, num4);
			if (bool_1 && flag)
			{
				if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
				{
					flag = true;
				}
				else
				{
					flag = false;
					bool_2 = true;
				}
			}
			if (flag && bool_0)
			{
				int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
				if (smethod_45(ref closeShapeTool_1, ref leadPoint_0, int_1, int_0))
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	private static bool smethod_39(CurveTool curveTool_0, CurveTool curveTool_1, CurveTool curveTool_2, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_0, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		if (bool_3)
		{
			double_ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
			double_2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
			num = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001);
			num2 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
			num3 = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001);
			num4 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
		}
		leadPoint_0.LeadInRadius = num;
		leadPoint_0.LeadOutRadius = num3;
		bool flag = false;
		double num5 = Class208.smethod_1(configuration_0, bool_0: true);
		leadPoint_0.IsLeadInAsArcSelected = true;
		leadPoint_0.IsLeadOutAsArcSelected = true;
		if (!bool_0)
		{
			if (unitPoint_0 != UnitPoint.Empty)
			{
				leadPoint_0.LiloPointOnShape = unitPoint_0;
				bool flag2 = smethod_42(leadPoint_0, mOldLeadPoint);
				if (!bool_3 && flag2)
				{
					num = 3.0 * num5;
					num2 = num * 2.0 * 3.14 / 5.0;
					num3 = 3.0 * num5;
					num4 = 1.5 * num5;
				}
				else
				{
					num = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
					num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
					num3 = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
					num4 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
				}
				if (num2 != 0.0 && num != 0.0)
				{
					double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
					if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
					{
						num6 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
					}
					double num7 = num2 / (Math.PI * 2.0 * num) * 360.0;
					UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num6), num, bool_0: false);
					double num8 = num6 - num7 + 180.0;
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num, num8, bool_0: true);
					leadPoint_0.LeadInArcCenterPoint = unitPoint;
					leadPoint_0.LeadInLength = num2;
					leadPoint_0.LeadInRadius = num;
					leadPoint_0.LeadInAngle = num8;
				}
				else
				{
					leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
					leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
				}
				if (num4 != 0.0 && num3 != 0.0)
				{
					double num9 = LineHelper.LineAngle(curveTool_1.CurveParam.CenterPoint, leadPoint_0.LiloPointOnShape);
					if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_1))
					{
						num9 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, curveTool_1.CurveParam.CenterPoint);
					}
					double num10 = num4 / (Math.PI * 2.0 * num3) * 360.0;
					UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num9), num3, bool_0: false);
					double num11 = num9 + num10 + 180.0;
					leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, num3, num11, bool_0: true);
					leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
					leadPoint_0.LeadOutLength = num4;
					leadPoint_0.LeadOutRadius = num3;
					leadPoint_0.LeadOutAngle = num11;
				}
				else
				{
					leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
					leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
				}
				flag = LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, double_, double_2, num, num2, num3, num4, ref leadPoint_0);
				if (bool_1 && flag)
				{
					if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
					{
						flag = true;
					}
					else
					{
						flag = false;
						bool_2 = true;
					}
				}
			}
		}
		else
		{
			leadPoint_0.LiloPointOnShape = curveTool_0.CurveParam.ArcCenter;
			if (!bool_3)
			{
				num = 3.0 * num5;
				num2 = num * 2.0 * 3.14 / 5.0;
				num3 = 3.0 * num5;
				num4 = 1.5 * num5;
			}
			double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
			if (num2 != 0.0 && num != 0.0)
			{
				double num12 = num2 / (Math.PI * 2.0 * num) * 360.0;
				UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(curveBisectorAngle), num, bool_0: false);
				double num13 = curveBisectorAngle - num12 + 180.0;
				leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, num, num13, bool_0: true);
				leadPoint_0.LeadInArcCenterPoint = unitPoint3;
				leadPoint_0.LeadInLength = num2;
				leadPoint_0.LeadInRadius = num;
				leadPoint_0.LeadInAngle = num13;
			}
			else
			{
				leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
				leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
			}
			if (num4 != 0.0 && num3 != 0.0)
			{
				double num14 = num4 / (Math.PI * 2.0 * num3) * 360.0;
				UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(curveBisectorAngle), num3, bool_0: false);
				double num15 = curveBisectorAngle + num14 + 180.0;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, num3, num15, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint4;
				leadPoint_0.LeadOutLength = num4;
				leadPoint_0.LeadOutRadius = num3;
				leadPoint_0.LeadOutAngle = num15;
			}
			else
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
			}
			flag = LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, double_, double_2, num, num2, num3, num4, ref leadPoint_0);
			if (bool_1 && flag)
			{
				if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
				{
					flag = true;
				}
				else
				{
					flag = false;
					bool_2 = true;
				}
			}
			if (flag)
			{
				int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
				if (smethod_44(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_0, int_1, int_0, curveBisectorAngle))
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	private static bool smethod_40(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_0, ref bool bool_0, ref bool bool_1, bool bool_2)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double leadInRadius = 0.0;
		double num = 0.0;
		double leadOutRadius = 0.0;
		double num2 = 0.0;
		if (bool_2)
		{
			double_ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
			double_2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
			leadInRadius = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001);
			num = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
			leadOutRadius = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001);
			num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
		}
		leadPoint_0.LeadInRadius = leadInRadius;
		leadPoint_0.LeadOutRadius = leadOutRadius;
		bool flag = false;
		double num3 = Class208.smethod_1(configuration_0, bool_0: true);
		leadPoint_0.IsLeadInAsArcSelected = true;
		leadPoint_0.IsLeadOutAsArcSelected = true;
		bool flag2 = smethod_42(leadPoint_0, mOldLeadPoint);
		if (!bool_2 && flag2)
		{
			leadInRadius = 2.0 * num3;
			num = leadInRadius * 2.0 * 3.14 / 2.0;
			leadOutRadius = 2.0 * num3;
			num2 = leadOutRadius * 2.0 * 3.14 / 4.0;
		}
		else
		{
			leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
			num = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
			leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
			num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
		}
		int num4 = -45;
		int num5 = 45;
		int num6 = 8;
		int num7 = 0;
		while (true)
		{
			if (num7 < num6)
			{
				if (num4 == -45)
				{
					num4 = 315;
				}
				leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, bool_0: true);
				if (num != 0.0 && leadInRadius != 0.0)
				{
					double num8 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
					num8 = (double)(num4 + 180) - num8;
					UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), leadInRadius, bool_0: false);
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num8, bool_0: true);
					leadPoint_0.LeadInArcCenterPoint = unitPoint;
					leadPoint_0.LeadInLength = num;
					leadPoint_0.LeadInRadius = leadInRadius;
					leadPoint_0.LeadInAngle = num8;
				}
				else
				{
					leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
					leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
				}
				if (num2 != 0.0 && leadOutRadius != 0.0)
				{
					double num9 = num2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
					num9 = (double)(num4 - 180) + num9;
					UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), leadOutRadius, bool_0: false);
					leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, num9, bool_0: true);
					leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
					leadPoint_0.LeadOutLength = num2;
					leadPoint_0.LeadOutRadius = leadOutRadius;
					leadPoint_0.LeadOutAngle = num9;
				}
				else
				{
					leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
					leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
				}
				flag = LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, double_, double_2, leadInRadius, num, leadOutRadius, num2, ref leadPoint_0);
				if (bool_0 && flag)
				{
					if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
					{
						flag = true;
					}
					else
					{
						flag = false;
						bool_1 = true;
					}
				}
				if (flag)
				{
					break;
				}
				if (num4 == 315)
				{
					num4 = -45;
				}
				num4 += num5;
				num7++;
				continue;
			}
			return flag;
		}
		if ((double)num4 == 0.0)
		{
			leadPoint_0.DrawObjects.Clear();
			leadPoint_0.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
			return true;
		}
		closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
		double num10 = ((double)num4 + 180.0) % 360.0;
		CurveParameter curveParameter = new CurveParameter(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, num10);
		curveParameter.Direction = CommonEnums.eArc3PDirection.kCW;
		CurveParameter shapeParam = curveParameter;
		closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
		CurveParameter curveParameter2 = new CurveParameter(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num10, num4);
		curveParameter2.Direction = CommonEnums.eArc3PDirection.kCW;
		CurveParameter shapeParam2 = curveParameter2;
		closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
		smethod_49(leadPoint_0, configuration_0);
		return true;
	}

	private static bool smethod_41(EllipseTool ellipseTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_0, ref bool bool_0, ref bool bool_1, bool bool_2)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double leadInRadius = 0.0;
		double num = 0.0;
		double leadOutRadius = 0.0;
		double num2 = 0.0;
		if (bool_2)
		{
			double_ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
			double_2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
			leadInRadius = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001);
			num = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
			leadOutRadius = (LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001);
			num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
		}
		leadPoint_0.LeadInRadius = leadInRadius;
		leadPoint_0.LeadOutRadius = leadOutRadius;
		bool flag = false;
		double num3 = Class208.smethod_1(configuration_0, bool_0: true);
		leadPoint_0.IsLeadInAsArcSelected = true;
		leadPoint_0.IsLeadOutAsArcSelected = true;
		bool flag2 = smethod_42(leadPoint_0, mOldLeadPoint);
		if (!bool_2 && flag2)
		{
			leadInRadius = 3.0 * num3;
			num = leadInRadius * 2.0 * 3.14 / 5.0;
			leadOutRadius = 3.0 * num3;
			num2 = 1.5 * num3;
		}
		else
		{
			leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
			num = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
			leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
			num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
		}
		List<IDrawObject> list = new List<IDrawObject>();
		list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool_0);
		list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW);
		double num4 = ((ellipseTool_0.EllipseParam.XRadius > ellipseTool_0.EllipseParam.YRadius) ? ellipseTool_0.EllipseParam.XRadius : ellipseTool_0.EllipseParam.YRadius);
		num4 += CommonConstants.MMScan;
		int num5 = -45;
		IDrawObject ellipsePolyLineAtAngle;
		while (true)
		{
			if (num5 < 360)
			{
				if (num5 == -45)
				{
					num5 = 315;
				}
				ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num4, ellipseTool_0.EllipseParam.CenterPoint, num5);
				if (ellipsePolyLineAtAngle != null)
				{
					IDrawObject drawObject = ellipsePolyLineAtAngle;
					int num6 = list.IndexOf(ellipsePolyLineAtAngle);
					if (num6 != -1)
					{
						num6 = ((num6 == 0) ? (list.Count - 1) : (num6 - 1));
						drawObject = list[num6];
					}
					leadPoint_0.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
					UnitPoint unitPoint_ = drawObject.ShapeParam.Points[0];
					UnitPoint unitPoint_2 = drawObject.ShapeParam.Points[1];
					double num7 = LineHelper.LineAngle(unitPoint_, unitPoint_2);
					if (num != 0.0 && leadInRadius != 0.0)
					{
						double num8 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
						UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), leadInRadius, bool_0: false);
						double num9 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape);
						double num10 = num9 - num8;
						leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num10, bool_0: true);
						leadPoint_0.LeadInArcCenterPoint = unitPoint;
						leadPoint_0.LeadInLength = num;
						leadPoint_0.LeadInRadius = leadInRadius;
						leadPoint_0.LeadInAngle = num10;
					}
					else
					{
						leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
						leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
					}
					if (leadOutRadius != 0.0 && num2 != 0.0)
					{
						double num11 = num2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
						UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 90.0), leadOutRadius, bool_0: false);
						double num12 = LineHelper.LineAngle(unitPoint2, leadPoint_0.LiloPointOnShape);
						double num13 = num12 + num11;
						leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, num13, bool_0: true);
						leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
						leadPoint_0.LeadOutLength = num2;
						leadPoint_0.LeadOutRadius = leadOutRadius;
						leadPoint_0.LeadOutAngle = num13;
					}
					else
					{
						leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
						leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
					}
					flag = LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, double_, double_2, leadInRadius, num, leadOutRadius, num2, ref leadPoint_0);
					if (bool_0 && flag)
					{
						if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
						{
							flag = true;
						}
						else
						{
							flag = false;
							bool_1 = true;
						}
					}
					if (flag)
					{
						break;
					}
					if (num5 == 315)
					{
						num5 = -45;
					}
				}
				num5 += 45;
				continue;
			}
			return flag;
		}
		List<IDrawObject> list2 = new List<IDrawObject>();
		int num14 = list.IndexOf(ellipsePolyLineAtAngle);
		list2.Add(ellipsePolyLineAtAngle);
		if (num14 != list.Count - 1)
		{
			list2.AddRange(list.Skip(num14 + 1));
		}
		if (num14 > 0)
		{
			list2.AddRange(list.Take(num14));
		}
		closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
		smethod_49(leadPoint_0, configuration_0);
		return true;
	}

	private static bool smethod_42(LeadPoint leadPoint_0, LeadPoint leadPoint_1)
	{
		if (leadPoint_1 == null)
		{
			return true;
		}
		if (!leadPoint_1.IsModified)
		{
			return true;
		}
		if (leadPoint_0.IsLeadInAsArcSelected == leadPoint_1.IsLeadInAsArcSelected && leadPoint_0.IsLeadOutAsArcSelected == leadPoint_1.IsLeadOutAsArcSelected)
		{
			leadPoint_0.IsModified = leadPoint_1.IsModified;
			return false;
		}
		return true;
	}

	private static bool smethod_43(CurveTool curveTool_0, CloseShapeTool closeShapeTool_0, int int_0, int int_1, ref LeadPoint leadPoint_0, out double double_0)
	{
		int num = (int_1 - 1) % int_0;
		int index = (int_1 + 1) % int_0;
		if (num < 0)
		{
			num += int_0;
		}
		if (closeShapeTool_0.CloseShapeParam.DrawingObjects[num] is LineTool && closeShapeTool_0.CloseShapeParam.DrawingObjects[index] is LineTool)
		{
			double_0 = 0.0;
			leadPoint_0.IsLeadInAsArcSelected = false;
			leadPoint_0.IsLeadOutAsArcSelected = false;
			LineTool lineTool = closeShapeTool_0.CloseShapeParam.DrawingObjects[num] as LineTool;
			LineTool lineTool2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[index] as LineTool;
			UnitPoint liloPointOnShape = LineHelper.FindApparentIntersectPoint(lineTool, lineTool2, bool_0: true, bool_1: true);
			if (!liloPointOnShape.IsEqual(UnitPoint.Empty))
			{
				leadPoint_0.LiloPointOnShape = liloPointOnShape;
			}
			if (PointHelper.Distance(lineTool.LineParam.EndPoint, leadPoint_0.LiloPointOnShape) < PointHelper.Distance(lineTool.LineParam.StartPoint, leadPoint_0.LiloPointOnShape))
			{
				lineTool.LineParam.EndPoint = leadPoint_0.LiloPointOnShape;
				lineTool2.LineParam.StartPoint = leadPoint_0.LiloPointOnShape;
				if (!liloPointOnShape.IsEqual(UnitPoint.Empty))
				{
					double num2 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool2.LineParam.EndPoint);
					double double_1 = num2 + 180.0;
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInLength, double_1, bool_0: true);
					double num3 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool.LineParam.StartPoint);
					double double_2 = num3 + 180.0;
					leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutLength, double_2, bool_0: true);
				}
			}
			else
			{
				lineTool.LineParam.StartPoint = leadPoint_0.LiloPointOnShape;
				lineTool2.LineParam.EndPoint = leadPoint_0.LiloPointOnShape;
				if (!liloPointOnShape.IsEqual(UnitPoint.Empty))
				{
					double num4 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool2.LineParam.StartPoint);
					double double_3 = num4 + 180.0;
					leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInLength, double_3, bool_0: true);
					double num5 = LineHelper.LineAngle(leadPoint_0.LiloPointOnShape, lineTool.LineParam.EndPoint);
					double double_4 = num5 + 180.0;
					leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadOutLength, double_4, bool_0: true);
				}
			}
			return LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_0, bool_0: false);
		}
		return smethod_47(curveTool_0, closeShapeTool_0, ref leadPoint_0, out double_0);
	}

	private static bool smethod_44(ref CloseShapeTool closeShapeTool_0, ref CurveTool curveTool_0, ref LeadPoint leadPoint_0, int int_0, int int_1, double double_0)
	{
		if (curveTool_0.CurveParam.IsGenerated && LeadValidationHelper.IsValidForSharpCornerLeadGeneration(closeShapeTool_0, int_0, int_1))
		{
			int num = (int_0 - 1) % int_1;
			int index = (int_0 + 1) % int_1;
			if (num < 0)
			{
				num += int_1;
			}
			if (closeShapeTool_0.CloseShapeParam.DrawingObjects[num] is LineTool && closeShapeTool_0.CloseShapeParam.DrawingObjects[index] is LineTool)
			{
				LineTool lineTool = closeShapeTool_0.CloseShapeParam.DrawingObjects[num] as LineTool;
				LineTool lineTool2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[index] as LineTool;
				UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool, lineTool2, bool_0: true, bool_1: true);
				UnitPoint unitPoint2 = UnitPoint.Empty;
				if (!unitPoint.IsEqual(UnitPoint.Empty))
				{
					unitPoint2 = unitPoint - leadPoint_0.LiloPointOnShape;
					leadPoint_0.LiloPointOnShape = unitPoint;
				}
				if (PointHelper.Distance(lineTool.LineParam.EndPoint, leadPoint_0.LiloPointOnShape) < PointHelper.Distance(lineTool.LineParam.StartPoint, leadPoint_0.LiloPointOnShape))
				{
					lineTool.LineParam.EndPoint = leadPoint_0.LiloPointOnShape;
					lineTool2.LineParam.StartPoint = leadPoint_0.LiloPointOnShape;
				}
				else
				{
					lineTool.LineParam.StartPoint = leadPoint_0.LiloPointOnShape;
					lineTool2.LineParam.EndPoint = leadPoint_0.LiloPointOnShape;
				}
				closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
				if (int_0 != 0)
				{
					List<IDrawObject> collection = closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(num + 1).Select((IDrawObject idrawObject_0) =>
					{
						IDrawObject drawObject = idrawObject_0.Clone();
						drawObject.Id = idrawObject_0.Id;
						return drawObject;
					}).ToList();
					closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
					closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
					leadPoint_0.DrawObjects.Clear();
					leadPoint_0.DrawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
				}
				bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
				bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
				if (!unitPoint2.IsEqual(UnitPoint.Empty))
				{
					if (isLeadInAsArcSelected)
					{
						leadPoint_0.LeadInPoint += unitPoint2;
						leadPoint_0.LeadInArcCenterPoint += unitPoint2;
					}
					else
					{
						leadPoint_0.LeadInPoint += unitPoint2;
					}
					if (isLeadOutAsArcSelected)
					{
						leadPoint_0.LeadOutPoint += unitPoint2;
						leadPoint_0.LeadOutArcCenterPoint += unitPoint2;
					}
					else
					{
						leadPoint_0.LeadOutPoint += unitPoint2;
					}
				}
				return true;
			}
			return false;
		}
		List<IDrawObject> list;
		if (smethod_48(curveTool_0, leadPoint_0.LiloPointOnShape))
		{
			closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
			CurveParameter curveParameter = new CurveParameter(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, double_0, curveTool_0.CurveParam.EndAngle);
			curveParameter.Direction = curveTool_0.CurveParam.Direction;
			CurveParameter shapeParam = curveParameter;
			closeShapeTool_0.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
			CurveParameter curveParameter2 = new CurveParameter(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, curveTool_0.CurveParam.StartAngle, double_0);
			curveParameter2.Direction = curveTool_0.CurveParam.Direction;
			CurveParameter shapeParam2 = curveParameter2;
			closeShapeTool_0.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
			list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Skip(int_0 + 1).ToList();
			list.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
			closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
			closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
			leadPoint_0.DrawObjects.Clear();
			leadPoint_0.DrawObjects.AddRange(list);
			return true;
		}
		list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Skip(int_0).ToList();
		list.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(int_0));
		closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
		leadPoint_0.DrawObjects.Clear();
		leadPoint_0.DrawObjects.AddRange(list);
		return true;
	}

	private static bool smethod_45(ref CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_0, int int_0, int int_1)
	{
		int num = (int_0 - 1) % int_1;
		int index = (int_0 + 1) % int_1;
		if (num < 0)
		{
			num += int_1;
		}
		if (closeShapeTool_0.CloseShapeParam.DrawingObjects[num] is LineTool && closeShapeTool_0.CloseShapeParam.DrawingObjects[index] is CurveTool)
		{
			LineTool lineTool = closeShapeTool_0.CloseShapeParam.DrawingObjects[num] as LineTool;
			CurveTool curveTool = closeShapeTool_0.CloseShapeParam.DrawingObjects[index] as CurveTool;
			if (PointHelper.Distance(lineTool.LineParam.EndPoint, leadPoint_0.LiloPointOnShape) < PointHelper.Distance(lineTool.LineParam.StartPoint, leadPoint_0.LiloPointOnShape))
			{
				lineTool.LineParam.EndPoint = leadPoint_0.LiloPointOnShape;
				curveTool.CurveParam.StartPoint = leadPoint_0.LiloPointOnShape;
			}
			else
			{
				lineTool.LineParam.StartPoint = leadPoint_0.LiloPointOnShape;
				curveTool.CurveParam.EndPoint = leadPoint_0.LiloPointOnShape;
			}
			closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
			if (int_0 != 0)
			{
				List<IDrawObject> collection = closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(num + 1).Select((IDrawObject idrawObject_0) =>
				{
					IDrawObject drawObject = idrawObject_0.Clone();
					drawObject.Id = idrawObject_0.Id;
					return drawObject;
				}).ToList();
				closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
				closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
				leadPoint_0.DrawObjects.Clear();
				leadPoint_0.DrawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
			}
			return true;
		}
		if (closeShapeTool_0.CloseShapeParam.DrawingObjects[num] is CurveTool && closeShapeTool_0.CloseShapeParam.DrawingObjects[index] is LineTool)
		{
			CurveTool curveTool2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[num] as CurveTool;
			LineTool lineTool2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[index] as LineTool;
			if (PointHelper.Distance(lineTool2.LineParam.EndPoint, leadPoint_0.LiloPointOnShape) < PointHelper.Distance(lineTool2.LineParam.StartPoint, leadPoint_0.LiloPointOnShape))
			{
				lineTool2.LineParam.EndPoint = leadPoint_0.LiloPointOnShape;
				curveTool2.CurveParam.StartPoint = leadPoint_0.LiloPointOnShape;
			}
			else
			{
				lineTool2.LineParam.StartPoint = leadPoint_0.LiloPointOnShape;
				curveTool2.CurveParam.EndPoint = leadPoint_0.LiloPointOnShape;
			}
			closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
			if (int_0 != 0)
			{
				List<IDrawObject> collection2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(num + 1).Select((IDrawObject idrawObject_0) =>
				{
					IDrawObject drawObject = idrawObject_0.Clone();
					drawObject.Id = idrawObject_0.Id;
					return drawObject;
				}).ToList();
				closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
				closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection2);
				leadPoint_0.DrawObjects.Clear();
				leadPoint_0.DrawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
			}
			return true;
		}
		return false;
	}

	private static bool smethod_46(LineTool lineTool_0, IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, UnitPoint unitPoint_0)
	{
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
		_ = lineTool_0.LineParam;
		lineTool_0.GetBoundingRect();
		leadPoint_0.LiloPointOnShape = unitPoint_0;
		double shapeAngle = ShapeHelper.GetShapeAngle(lineTool_0);
		double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_0);
		if (isLeadInAsArcSelected)
		{
			double num = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool_0: false);
			double num2 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape);
			double double_ = num2 - num;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, double_, bool_0: true);
			leadPoint_0.LeadInArcCenterPoint = unitPoint;
		}
		else
		{
			double double_2 = shapeAngle + 180.0 - leadInAngle;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength, double_2, bool_0: true);
		}
		if (isLeadOutAsArcSelected)
		{
			if (leadOutLength2 != 0.0 && leadOutRadius != 0.0)
			{
				double num3 = leadOutLength2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
				UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, bool_0: false);
				double num4 = LineHelper.LineAngle(unitPoint2, leadPoint_0.LiloPointOnShape);
				double double_3 = num4 + num3;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, double_3, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
			}
			else
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
			}
		}
		else
		{
			double double_4 = shapeAngle2 + leadOutAngle;
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadOutLength, double_4, bool_0: true);
		}
		return LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_0, bool_0: false);
	}

	private static bool smethod_47(CurveTool curveTool_0, CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_0, out double double_0)
	{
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
		double_0 = curveTool_0.CurveParam.GetCurveBisectorAngle();
		UnitPoint arcCenter = curveTool_0.CurveParam.ArcCenter;
		leadPoint_0.LiloPointOnShape = arcCenter;
		if (isLeadInAsArcSelected)
		{
			double num = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
			UnitPoint unitPoint = HitUtil.LineEndpoint(arcCenter, ConversionHelper.DegressToRadians(double_0), leadInRadius, bool_0: false);
			double double_1 = double_0 - num + 180.0;
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, double_1, bool_0: true);
			leadPoint_0.LeadInArcCenterPoint = unitPoint;
		}
		else
		{
			double num2 = double_0 + 90.0 - leadInAngle;
			if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
			{
				num2 += 180.0;
			}
			leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadInLength, num2, bool_0: true);
		}
		if (isLeadOutAsArcSelected)
		{
			if (leadOutLength2 != 0.0 && leadOutRadius != 0.0)
			{
				double num3 = leadOutLength2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
				UnitPoint unitPoint2 = HitUtil.LineEndpoint(arcCenter, ConversionHelper.DegressToRadians(double_0), leadOutRadius, bool_0: false);
				double double_2 = double_0 + num3 + 180.0;
				leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, double_2, bool_0: true);
				leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
			}
			else
			{
				leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
				leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
			}
		}
		else
		{
			double num4 = double_0 - 90.0 + leadOutAngle;
			if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
			{
				num4 += 180.0;
			}
			leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadOutLength, num4, bool_0: true);
		}
		return LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_0, bool_0: false);
	}

	private static bool smethod_48(CurveTool curveTool_0, UnitPoint unitPoint_0)
	{
		if (PointHelper.Distance(curveTool_0.CurveParam.StartPoint, unitPoint_0).RoundToThreePrecision() != 0.0 && PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_0).RoundToThreePrecision() != 0.0)
		{
			return true;
		}
		return false;
	}

	protected override LeadPoint CloneMember()
	{
		return new OuterCloseShapeLeadPoint(this);
	}

	public static LeadPoint RotateOuterCloseShapeLeadPoint(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, Configuration configuration_0, List<CAMShapeTool> list_0)
	{
		LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
		NewLeadPointInput newLeadPointInput = new NewLeadPointInput(null, camshapeTool_0, null, leadPointValidityInput_, null, configuration_0);
		newLeadPointInput.IsAllowedToValidate = true;
		newLeadPointInput.TargetCamShape = camshapeTool_0;
		newLeadPointInput.TargetShape = closeShapeTool_0;
		newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = true;
		newLeadPointInput.NestedShapes = list_0;
		try
		{
			return new OuterCloseShapeLeadPoint(newLeadPointInput);
		}
		catch (LeadPointFailedException)
		{
			if (!CAxisHelper.GetCAxisStatus())
			{
				CAxisHelper.SetInvalidCAxisWarningMessageStatus();
				CAxisHelper.SetInvalidShape(camshapeTool_0);
			}
			return null;
		}
	}

	public static LeadPoint MirrorOuterCloseShapeLeadPoint(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, Configuration configuration_0, List<CAMShapeTool> list_0)
	{
		LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
		NewLeadPointInput newLeadPointInput = new NewLeadPointInput(null, camshapeTool_0, null, leadPointValidityInput_, null, configuration_0);
		newLeadPointInput.IsAllowedToValidate = true;
		newLeadPointInput.TargetCamShape = camshapeTool_0;
		newLeadPointInput.TargetShape = closeShapeTool_0;
		newLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = true;
		newLeadPointInput.NestedShapes = list_0;
		try
		{
			return new OuterCloseShapeLeadPoint(newLeadPointInput);
		}
		catch (LeadPointFailedException)
		{
			if (!CAxisHelper.GetCAxisStatus())
			{
				CAxisHelper.SetInvalidCAxisWarningMessageStatus();
				CAxisHelper.SetInvalidShape(camshapeTool_0);
			}
			return null;
		}
	}

	private static void smethod_49(LeadPoint leadPoint_0, Configuration configuration_0)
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

	private void method_5(List<IDrawObject> list_0)
	{
		if (list_0 != null)
		{
			list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
			list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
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
		OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = (Clone() as LeadPoint) as OuterCloseShapeLeadPoint;
		if (DeleteLeadInLeadOutHelper.DeleteLeadOut(outerCloseShapeLeadPoint))
		{
			LeadHelper.smethod_91(camCanvas, toolPath, this, outerCloseShapeLeadPoint, int_);
		}
	}

	[CompilerGenerated]
	private static bool smethod_50(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_51(IDrawObject idrawObject_0)
	{
		return !LeadHelper.HasMicroJoint(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_52(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_53(IDrawObject idrawObject_0)
	{
		return LeadHelper.HasMicroJoint(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_54(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_55(IDrawObject idrawObject_0)
	{
		IDrawObject drawObject = idrawObject_0.Clone();
		drawObject.Id = idrawObject_0.Id;
		return drawObject;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_56(IDrawObject idrawObject_0)
	{
		IDrawObject drawObject = idrawObject_0.Clone();
		drawObject.Id = idrawObject_0.Id;
		return drawObject;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_57(IDrawObject idrawObject_0)
	{
		IDrawObject drawObject = idrawObject_0.Clone();
		drawObject.Id = idrawObject_0.Id;
		return drawObject;
	}

	[CompilerGenerated]
	private static bool smethod_58(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_59(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom;
		}
		return false;
	}
}
