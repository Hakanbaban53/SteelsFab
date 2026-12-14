using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Interfaces;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;

[Serializable]
[ProtoContract]
public class Meet : IShapeMovement, IRevertConnectionType
{
	[ProtoMember(1)]
	public UnitPoint MeetingPoint1 { get; set; }

	[ProtoMember(2)]
	public UnitPoint MeetingPoint2 { get; set; }

	[ProtoMember(3)]
	public RevertConnectionTypes RevertConnectionType { get; set; }

	public Meet()
	{
		RevertConnectionType = RevertConnectionTypes.Meet;
	}

	public IDrawObject PerformRevert(CAMShapeTool selectedCamshapeToDisconnect, ShapeData shapeData, List<CAMShapeTool> participantCamShapes, LineTool connectionLine1, LineTool connectionLine2)
	{
		List<IDrawObject> list_ = selectedCamshapeToDisconnect.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
		ShapeHelper.ConvertArcToCurve(list_, bool_0: true);
		list_ = ShapeHelper.ArrangeShapesInContinuousOrder(list_, CommonEnums.eArc3PDirection.kCW);
		UnitPoint unitPoint_ = LineHelper.LineMidpoint(connectionLine1.LineParam.StartPoint, connectionLine1.LineParam.EndPoint);
		UnitPoint unitPoint_2 = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
		List<IDrawObject> list = new List<IDrawObject>();
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < list_.Count; i++)
		{
			IDrawObject drawObject = list_[i];
			if (num.Equals(-1) && ShapeHelper.smethod_105(drawObject, unitPoint_, CommonConstants.MeetTolerance))
			{
				num = i;
				list.Add(drawObject);
			}
			else if (num2.Equals(-1) && ShapeHelper.smethod_105(drawObject, unitPoint_2, CommonConstants.MeetTolerance))
			{
				num2 = i;
				list.Add(drawObject);
			}
			if (!num.Equals(-1) && !num2.Equals(-1))
			{
				break;
			}
		}
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		if (!num.Equals(-1) && !num2.Equals(-1))
		{
			List<IDrawObject> list2 = ShapeHelper.GetObjectsBetweenIndexes(list_, num, num2).ToList();
			List<IDrawObject> list3 = ShapeHelper.GetObjectsBetweenIndexes(list_, num2, num).ToList();
			if (!list2.IsNullOrEmpty() && !list3.IsNullOrEmpty())
			{
				if (shapeData.EffectiveObject1 != null && shapeData.EffectiveObject2 != null)
				{
					bool flag = false;
					UnitPoint unitPoint_3 = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).Last();
					UnitPoint unitPoint_4 = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).First();
					UnitPoint unitPoint_5 = shapeData.EffectiveObject2.GetPolylinePoints(isAllPoints: true).Last();
					UnitPoint unitPoint_6 = shapeData.EffectiveObject2.GetPolylinePoints(isAllPoints: true).First();
					foreach (IDrawObject item in list2)
					{
						if (ShapeHelper.smethod_105(item, unitPoint_4, CommonConstants.MeetTolerance) || ShapeHelper.smethod_105(item, unitPoint_3, CommonConstants.MeetTolerance))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						foreach (IDrawObject item2 in list2)
						{
							if (ShapeHelper.smethod_105(item2, unitPoint_6, CommonConstants.MeetTolerance) || ShapeHelper.smethod_105(item2, unitPoint_5, CommonConstants.MeetTolerance))
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						foreach (IDrawObject item3 in list3)
						{
							if (ShapeHelper.smethod_105(item3, unitPoint_4, CommonConstants.MeetTolerance) || ShapeHelper.smethod_105(item3, unitPoint_3, CommonConstants.MeetTolerance))
							{
								flag = false;
								break;
							}
						}
					}
					foreach (IDrawObject item4 in list3)
					{
						if (ShapeHelper.smethod_105(item4, unitPoint_6, CommonConstants.MeetTolerance) || ShapeHelper.smethod_105(item4, unitPoint_5, CommonConstants.MeetTolerance))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						List<IDrawObject> list4 = method_1(list2, connectionLine1, connectionLine2, shapeData);
						if (list4 != null)
						{
							ShapeHelper.ConvertCurveToArc(list4, bool_0: true);
							return CloseShapeTool.CreateCloseShapeFromShapes(list4, bool_0: false);
						}
					}
					else
					{
						List<IDrawObject> list5 = method_1(list3, connectionLine1, connectionLine2, shapeData);
						if (list5 != null)
						{
							ShapeHelper.ConvertCurveToArc(list5, bool_0: true);
							return CloseShapeTool.CreateCloseShapeFromShapes(list5, bool_0: false);
						}
					}
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private List<IDrawObject> method_0(List<IDrawObject> list_0, LineTool lineTool_0, LineTool lineTool_1, ShapeData shapeData_0)
	{
		IDrawObject drawObject = list_0.First().Clone();
		IDrawObject drawObject2 = list_0.Last().Clone();
		IDrawObject drawObject3 = list_0.First();
		IDrawObject drawObject4 = ((list_0.Count == 1) ? drawObject3 : list_0.Last());
		bool flag = false;
		bool flag2 = false;
		if (!(flag = ShapeHelper.IsObjectsConnected(lineTool_0, drawObject3)))
		{
			flag = ShapeHelper.IsObjectsConnected(lineTool_0, drawObject4);
			ShapeHelper.GetConnectionPoint(lineTool_0, drawObject4);
		}
		else
		{
			ShapeHelper.GetConnectionPoint(lineTool_0, drawObject3);
		}
		if (!(flag2 = ShapeHelper.IsObjectsConnected(lineTool_1, drawObject3)))
		{
			flag2 = ShapeHelper.IsObjectsConnected(lineTool_1, drawObject4);
			ShapeHelper.GetConnectionPoint(lineTool_1, drawObject4);
		}
		else
		{
			ShapeHelper.GetConnectionPoint(lineTool_1, drawObject3);
		}
		if (flag && flag2)
		{
			if (!shapeData_0.ListOfRemovedObjects.IsNullOrEmpty())
			{
				list_0.AddRange(shapeData_0.ListOfRemovedObjects);
			}
			if (!ShapeHelper.smethod_105(shapeData_0.EffectiveObject1, drawObject.ShapeParam.Points.First(), CommonConstants.MeetTolerance) && !ShapeHelper.smethod_105(shapeData_0.EffectiveObject1, drawObject.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
			{
				if (ShapeHelper.smethod_105(shapeData_0.EffectiveObject1, drawObject2.ShapeParam.Points.First(), CommonConstants.MeetTolerance) || ShapeHelper.smethod_105(shapeData_0.EffectiveObject1, drawObject2.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
				{
					method_3(drawObject4, drawObject3, shapeData_0.EffectiveObject1, MeetingPoint1);
				}
			}
			else
			{
				method_3(drawObject3, drawObject4, shapeData_0.EffectiveObject1, MeetingPoint1);
			}
			if (!ShapeHelper.smethod_105(shapeData_0.EffectiveObject2, drawObject.ShapeParam.Points.First(), CommonConstants.CheckCloseShapeTolerance) && !ShapeHelper.smethod_105(shapeData_0.EffectiveObject2, drawObject.ShapeParam.Points.Last(), CommonConstants.CheckCloseShapeTolerance))
			{
				if (ShapeHelper.smethod_105(shapeData_0.EffectiveObject2, drawObject2.ShapeParam.Points.First(), CommonConstants.MeetTolerance) || ShapeHelper.smethod_105(shapeData_0.EffectiveObject2, drawObject2.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
				{
					method_3(drawObject4, drawObject3, shapeData_0.EffectiveObject2, MeetingPoint2);
				}
			}
			else
			{
				method_3(drawObject3, drawObject4, shapeData_0.EffectiveObject2, MeetingPoint2);
			}
			return list_0;
		}
		return null;
	}

	private List<IDrawObject> method_1(List<IDrawObject> list_0, LineTool lineTool_0, LineTool lineTool_1, ShapeData shapeData_0)
	{
		IDrawObject drawObject = list_0.First().Clone();
		IDrawObject drawObject2 = list_0.Last().Clone();
		IDrawObject drawObject3 = list_0.First();
		IDrawObject idrawObject_ = ((list_0.Count == 1) ? drawObject3 : list_0.Last());
		bool flag = false;
		bool flag2 = false;
		UnitPoint unitPoint_ = UnitPoint.Null;
		UnitPoint unitPoint_2 = UnitPoint.Null;
		if (!(flag = ShapeHelper.IsObjectsConnected(lineTool_0, drawObject3)))
		{
			flag = ShapeHelper.IsObjectsConnected(lineTool_0, idrawObject_);
			unitPoint_2 = ShapeHelper.GetConnectionPoint(lineTool_0, idrawObject_);
		}
		else
		{
			unitPoint_ = ShapeHelper.GetConnectionPoint(lineTool_0, drawObject3);
		}
		if (!(flag2 = ShapeHelper.IsObjectsConnected(lineTool_1, drawObject3)))
		{
			flag2 = ShapeHelper.IsObjectsConnected(lineTool_1, idrawObject_);
			unitPoint_2 = ShapeHelper.GetConnectionPoint(lineTool_1, idrawObject_);
		}
		else
		{
			unitPoint_ = ShapeHelper.GetConnectionPoint(lineTool_1, drawObject3);
		}
		if (flag && flag2)
		{
			if (!shapeData_0.ListOfRemovedObjects.IsNullOrEmpty())
			{
				list_0.AddRange(shapeData_0.ListOfRemovedObjects);
			}
			if (!ShapeHelper.smethod_105(shapeData_0.EffectiveObject1, drawObject.ShapeParam.Points.First(), CommonConstants.MeetTolerance) && !ShapeHelper.smethod_105(shapeData_0.EffectiveObject1, drawObject.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
			{
				if (ShapeHelper.smethod_105(shapeData_0.EffectiveObject1, drawObject2.ShapeParam.Points.First(), CommonConstants.MeetTolerance) || ShapeHelper.smethod_105(shapeData_0.EffectiveObject1, drawObject2.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
				{
					method_4(drawObject3, idrawObject_, shapeData_0.EffectiveObject1, MeetingPoint2, MeetingPoint1, unitPoint_, unitPoint_2);
				}
			}
			else
			{
				method_4(drawObject3, idrawObject_, shapeData_0.EffectiveObject1, MeetingPoint1, MeetingPoint2, unitPoint_, unitPoint_2);
			}
			if (!ShapeHelper.smethod_105(shapeData_0.EffectiveObject2, drawObject.ShapeParam.Points.First(), CommonConstants.CheckCloseShapeTolerance) && !ShapeHelper.smethod_105(shapeData_0.EffectiveObject2, drawObject.ShapeParam.Points.Last(), CommonConstants.CheckCloseShapeTolerance))
			{
				if (ShapeHelper.smethod_105(shapeData_0.EffectiveObject2, drawObject2.ShapeParam.Points.First(), CommonConstants.MeetTolerance) || ShapeHelper.smethod_105(shapeData_0.EffectiveObject2, drawObject2.ShapeParam.Points.Last(), CommonConstants.MeetTolerance))
				{
					method_4(drawObject3, idrawObject_, shapeData_0.EffectiveObject2, MeetingPoint2, MeetingPoint1, unitPoint_, unitPoint_2);
				}
			}
			else
			{
				method_4(drawObject3, idrawObject_, shapeData_0.EffectiveObject2, MeetingPoint2, MeetingPoint1, unitPoint_, unitPoint_2);
			}
			return list_0;
		}
		return null;
	}

	public IRevertConnectionType Clone()
	{
		Meet meet = new Meet();
		meet.MeetingPoint1 = MeetingPoint1.clone();
		meet.MeetingPoint2 = MeetingPoint2.clone();
		meet.RevertConnectionType = RevertConnectionType;
		return meet;
	}

	public void Rotate(double degree, UnitPoint referencePoint)
	{
		MeetingPoint1 = PointHelper.GetRotatedPoint(MeetingPoint1, referencePoint, degree);
		MeetingPoint2 = PointHelper.GetRotatedPoint(MeetingPoint2, referencePoint, degree);
	}

	public void AddOffset(UnitPoint referencePoint)
	{
		MeetingPoint1 += referencePoint;
		MeetingPoint2 += referencePoint;
	}

	public void Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
	{
		MeetingPoint1 = MirrorHelper.MirrorPoint(MeetingPoint1, flipType, axisForFlip);
		MeetingPoint2 = MirrorHelper.MirrorPoint(MeetingPoint2, flipType, axisForFlip);
	}

	private void method_2(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0)
	{
		IDrawObject drawObject = idrawObject_1.CloneDrawingObjectWithSameId();
		if (idrawObject_0 is LineTool && drawObject is LineTool)
		{
			LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
			double num = PointHelper.Distance(unitPoint_0, lineParameter.StartPoint, bool_0: true);
			double num2 = PointHelper.Distance(unitPoint_0, lineParameter.EndPoint, bool_0: true);
			if (num < num2)
			{
				lineParameter.StartPoint = unitPoint_0;
			}
			else
			{
				lineParameter.EndPoint = unitPoint_0;
			}
		}
		else if (idrawObject_0 is CurveTool && drawObject is CurveTool)
		{
			CurveParameter curveParameter = idrawObject_0.ShapeParam as CurveParameter;
			CurveParameter curveParameter2 = drawObject.ShapeParam as CurveParameter;
			if (curveParameter.StartAngle.EqualsInPrecision4Rounded(curveParameter2.StartAngle))
			{
				curveParameter.EndAngle = curveParameter2.EndAngle;
			}
			else if (curveParameter.EndAngle.EqualsInPrecision4Rounded(curveParameter2.EndAngle))
			{
				curveParameter.StartAngle = curveParameter2.StartAngle;
			}
			if (curveParameter.Direction != curveParameter2.Direction)
			{
				curveParameter.SwapDirection();
			}
		}
		else if (idrawObject_0 is ArcTool && drawObject is ArcTool)
		{
			ArcParameter arcParameter = idrawObject_0.ShapeParam as ArcParameter;
			ArcParameter arcParameter2 = drawObject.ShapeParam as ArcParameter;
			if (arcParameter.StartAngle.EqualsInPrecision4Rounded(arcParameter2.StartAngle))
			{
				arcParameter.EndAngle = arcParameter2.EndAngle;
			}
			else if (arcParameter.EndAngle.EqualsInPrecision4Rounded(arcParameter2.EndAngle))
			{
				arcParameter.StartAngle = arcParameter2.StartAngle;
			}
			if (arcParameter.Direction != arcParameter2.Direction)
			{
				arcParameter.SwapDirection();
			}
		}
	}

	private void method_3(IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2, UnitPoint unitPoint_0)
	{
		IDrawObject drawObject = idrawObject_2.CloneDrawingObjectWithSameId();
		if (idrawObject_0 is LineTool && drawObject is LineTool)
		{
			LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
			double num = PointHelper.Distance(unitPoint_0, lineParameter.StartPoint, bool_0: true);
			double num2 = PointHelper.Distance(unitPoint_0, lineParameter.EndPoint, bool_0: true);
			if (num < num2)
			{
				lineParameter.StartPoint = unitPoint_0;
			}
			else
			{
				lineParameter.EndPoint = unitPoint_0;
			}
		}
		else if (idrawObject_0 is CurveTool && drawObject is CurveTool)
		{
			CurveParameter curveParameter = idrawObject_0.ShapeParam as CurveParameter;
			CurveParameter curveParameter2 = drawObject.ShapeParam as CurveParameter;
			if (curveParameter.StartAngle.EqualsInPrecision4Rounded(curveParameter2.StartAngle))
			{
				curveParameter.EndAngle = curveParameter2.EndAngle;
				curveParameter.UpdatePointFromRAndPoints();
			}
			else if (curveParameter.EndAngle.EqualsInPrecision4Rounded(curveParameter2.EndAngle))
			{
				curveParameter.StartAngle = curveParameter2.StartAngle;
				curveParameter.UpdatePointFromRAndPoints();
			}
			else
			{
				method_5(idrawObject_0, idrawObject_1);
			}
			if (curveParameter.Direction != curveParameter2.Direction)
			{
				curveParameter.SwapDirection();
			}
		}
		else if (idrawObject_0 is ArcTool && drawObject is ArcTool)
		{
			ArcParameter arcParameter = idrawObject_0.ShapeParam as ArcParameter;
			ArcParameter arcParameter2 = drawObject.ShapeParam as ArcParameter;
			if (arcParameter.StartAngle.EqualsInPrecision4Rounded(arcParameter2.StartAngle))
			{
				arcParameter.EndAngle = arcParameter2.EndAngle;
			}
			else if (arcParameter.EndAngle.EqualsInPrecision4Rounded(arcParameter2.EndAngle))
			{
				arcParameter.StartAngle = arcParameter2.StartAngle;
			}
			if (arcParameter.Direction != arcParameter2.Direction)
			{
				arcParameter.SwapDirection();
			}
		}
	}

	private void method_4(IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3)
	{
		method_6(idrawObject_0, idrawObject_1, unitPoint_0, unitPoint_1, unitPoint_2, unitPoint_3);
	}

	private void method_5(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if ((!(idrawObject_0 is LineTool) || !(idrawObject_1 is CurveTool)) && (!(idrawObject_1 is LineTool) || !(idrawObject_0 is CurveTool)))
		{
			return;
		}
		LineTool lineTool = idrawObject_0 as LineTool;
		CurveTool curveTool = idrawObject_1 as CurveTool;
		if (lineTool == null)
		{
			lineTool = idrawObject_1 as LineTool;
		}
		if (curveTool == null)
		{
			curveTool = idrawObject_0 as CurveTool;
		}
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		CurveParameter curveParam = curveTool.CurveParam;
		LineParameter lineParam = lineTool.LineParam;
		if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4) != 0)
		{
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_1);
			UnitPoint unitPoint3 = ((PointHelper.Distance(startPoint, unitPoint) < PointHelper.Distance(startPoint, unitPoint2)) ? unitPoint : unitPoint2);
			if (idrawObject_0 is LineTool && idrawObject_1 is CurveTool)
			{
				curveTool.CurveParam.EndPoint = unitPoint3;
			}
			else if (idrawObject_1 is LineTool && idrawObject_0 is CurveTool)
			{
				curveTool.CurveParam.StartPoint = unitPoint3;
			}
		}
	}

	private void method_6(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3)
	{
		if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
		{
			LineTool lineTool = idrawObject_0 as LineTool;
			LineTool lineTool2 = idrawObject_1 as LineTool;
			LineParameter lineParam = lineTool.LineParam;
			LineParameter lineParam2 = lineTool2.LineParam;
			if (lineTool != null && idrawObject_1 is LineTool)
			{
				if (lineParam.StartPoint.EqualsInPrecision4(unitPoint_2))
				{
					lineParam.StartPoint = unitPoint_0;
				}
				else if (lineParam.EndPoint.EqualsInPrecision4(unitPoint_2))
				{
					lineParam.EndPoint = unitPoint_0;
				}
				if (lineParam2.StartPoint.EqualsInPrecision4(unitPoint_3))
				{
					lineParam2.StartPoint = unitPoint_1;
				}
				else if (lineParam2.EndPoint.EqualsInPrecision4(unitPoint_3))
				{
					lineParam2.EndPoint = unitPoint_1;
				}
			}
		}
		if ((idrawObject_0 is LineTool && idrawObject_1 is CurveTool) || (idrawObject_1 is LineTool && idrawObject_0 is CurveTool))
		{
			LineTool lineTool3 = idrawObject_0 as LineTool;
			CurveTool curveTool = idrawObject_1 as CurveTool;
			if (lineTool3 == null)
			{
				lineTool3 = idrawObject_1 as LineTool;
			}
			if (curveTool == null)
			{
				curveTool = idrawObject_0 as CurveTool;
			}
			CurveParameter curveParam = curveTool.CurveParam;
			LineParameter lineParam3 = lineTool3.LineParam;
			if (idrawObject_0 is LineTool && idrawObject_1 is CurveTool)
			{
				if (lineParam3.StartPoint.EqualsInPrecision4(unitPoint_2))
				{
					lineParam3.StartPoint = unitPoint_0;
				}
				else if (lineParam3.EndPoint.EqualsInPrecision4(unitPoint_2))
				{
					lineParam3.EndPoint = unitPoint_0;
				}
				if (curveParam.StartPoint.EqualsInPrecision4(unitPoint_3))
				{
					curveParam.StartPoint = unitPoint_1;
				}
				else if (curveParam.EndPoint.EqualsInPrecision4(unitPoint_3))
				{
					curveParam.EndPoint = unitPoint_1;
				}
			}
			if (idrawObject_0 is CurveTool && idrawObject_1 is LineTool)
			{
				if (curveParam.StartPoint.EqualsInPrecision4(unitPoint_2))
				{
					curveParam.StartPoint = unitPoint_0;
				}
				else if (curveParam.EndPoint.EqualsInPrecision4(unitPoint_2))
				{
					curveParam.EndPoint = unitPoint_0;
				}
				if (lineParam3.StartPoint.EqualsInPrecision4(unitPoint_3))
				{
					lineParam3.StartPoint = unitPoint_1;
				}
				else if (lineParam3.EndPoint.EqualsInPrecision4(unitPoint_3))
				{
					lineParam3.EndPoint = unitPoint_1;
				}
			}
		}
		if (idrawObject_0 is CurveTool && idrawObject_1 is CurveTool)
		{
			CurveTool curveTool2 = idrawObject_0 as CurveTool;
			CurveTool curveTool3 = idrawObject_1 as CurveTool;
			CurveParameter curveParam2 = curveTool2.CurveParam;
			CurveParameter curveParam3 = curveTool3.CurveParam;
			if (curveParam2.StartPoint.EqualsInPrecision4(unitPoint_2))
			{
				curveParam2.StartPoint = unitPoint_0;
			}
			else if (curveParam2.EndPoint.EqualsInPrecision4(unitPoint_2))
			{
				curveParam2.EndPoint = unitPoint_0;
			}
			if (curveParam2.StartPoint.EqualsInPrecision4(unitPoint_3))
			{
				curveParam2.StartPoint = unitPoint_0;
			}
			else if (curveParam2.EndPoint.EqualsInPrecision4(unitPoint_3))
			{
				curveParam2.EndPoint = unitPoint_0;
			}
			if (curveParam3.StartPoint.EqualsInPrecision4(unitPoint_2))
			{
				curveParam3.StartPoint = unitPoint_1;
			}
			else if (curveParam3.EndPoint.EqualsInPrecision4(unitPoint_2))
			{
				curveParam3.EndPoint = unitPoint_1;
			}
			if (curveParam3.StartPoint.EqualsInPrecision4(unitPoint_3))
			{
				curveParam3.StartPoint = unitPoint_1;
			}
			else if (curveParam3.EndPoint.EqualsInPrecision4(unitPoint_3))
			{
				curveParam3.EndPoint = unitPoint_1;
			}
		}
	}
}
