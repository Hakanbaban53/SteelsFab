using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Interfaces;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;

[Serializable]
[ProtoContract]
public class Merge : IShapeMovement, IRevertConnectionType
{
	[ProtoMember(1)]
	public UnitPoint ConnectionPoint1 { get; set; }

	[ProtoMember(2)]
	public UnitPoint ConnectionPoint2 { get; set; }

	[ProtoMember(3)]
	public RevertConnectionTypes RevertConnectionType { get; set; }

	private bool HasOnlyOneConnection { get; set; }

	public Merge()
	{
		RevertConnectionType = RevertConnectionTypes.Merge;
	}

	public IDrawObject PerformRevert(CAMShapeTool selectedCamshapeToDisconnect, ShapeData shapeData, List<CAMShapeTool> participantCamShapes, LineTool connectionLine1, LineTool connectionLine2)
	{
		List<IDrawObject> list_ = selectedCamshapeToDisconnect.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
		ShapeHelper.ConvertArcToCurve(list_, bool_0: true);
		list_ = ShapeHelper.ArrangeShapesInContinuousOrder(list_, CommonEnums.eArc3PDirection.kCW);
		HasOnlyOneConnection = selectedCamshapeToDisconnect.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Count == 1;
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
		if (!list.IsNullOrEmpty() && list.Count >= 2)
		{
			if (!num.Equals(-1) && !num2.Equals(-1))
			{
				List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_, num, num2);
				List<IDrawObject> objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_, num2, num);
				if (!objectsBetweenIndexes.IsNullOrEmpty() && !objectsBetweenIndexes2.IsNullOrEmpty())
				{
					if (shapeData.EffectiveObject1 != null && shapeData.EffectiveObject2 == null)
					{
						UnitPoint unitPoint_3 = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).First();
						UnitPoint unitPoint_4 = shapeData.EffectiveObject1.GetPolylinePoints(isAllPoints: true).Last();
						bool flag = false;
						foreach (IDrawObject item in objectsBetweenIndexes)
						{
							if (ShapeHelper.smethod_105(item, unitPoint_3, CommonConstants.MeetTolerance) || ShapeHelper.smethod_105(item, unitPoint_4, CommonConstants.MeetTolerance))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							foreach (IDrawObject item2 in objectsBetweenIndexes2)
							{
								if (ShapeHelper.smethod_105(item2, unitPoint_3, CommonConstants.MeetTolerance) || ShapeHelper.smethod_105(item2, unitPoint_4, CommonConstants.MeetTolerance))
								{
									flag = false;
									break;
								}
							}
						}
						if (flag)
						{
							List<IDrawObject> list2 = method_0(objectsBetweenIndexes, connectionLine1, connectionLine2, shapeData.EffectiveObject1);
							if (list2 != null)
							{
								return CloseShapeTool.CreateCloseShapeFromShapes(list2, bool_0: false);
							}
						}
						else
						{
							List<IDrawObject> list3 = method_0(objectsBetweenIndexes2, connectionLine1, connectionLine2, shapeData.EffectiveObject1);
							if (list3 != null)
							{
								return CloseShapeTool.CreateCloseShapeFromShapes(list3, bool_0: false);
							}
						}
					}
					return null;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private List<IDrawObject> method_0(List<IDrawObject> list_0, LineTool lineTool_0, LineTool lineTool_1, IDrawObject idrawObject_0)
	{
		IDrawObject drawObject = list_0.First();
		IDrawObject drawObject2 = ((list_0.Count == 1) ? drawObject : list_0.Last());
		bool flag = false;
		bool flag2 = false;
		if (!(flag = ShapeHelper.IsObjectsConnected(lineTool_0, drawObject)))
		{
			flag = ShapeHelper.IsObjectsConnected(lineTool_0, drawObject2);
		}
		if (!(flag2 = ShapeHelper.IsObjectsConnected(lineTool_1, drawObject)))
		{
			flag2 = ShapeHelper.IsObjectsConnected(lineTool_1, drawObject2);
		}
		if (flag && flag2)
		{
			List<IDrawObject> list = method_1(drawObject, drawObject2);
			if (list.IsNullOrEmpty())
			{
				return null;
			}
			int index = list_0.IndexOf(drawObject);
			list_0.RemoveAt(index);
			list_0.InsertRange(index, list);
			list_0.Remove(drawObject2);
			return list_0;
		}
		return null;
	}

	private List<IDrawObject> method_1(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (idrawObject_0 is CurveTool && idrawObject_1 is CurveTool)
		{
			CurveTool curveTool = idrawObject_0 as CurveTool;
			CurveTool curveTool2 = idrawObject_1 as CurveTool;
			double radius = curveTool.CurveParam.Radius;
			UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
			if (idrawObject_0 == idrawObject_1)
			{
				CircleTool circle = CircleTool.GetCircle(new CircleParameter(centerPoint, radius));
				List<IDrawObject> list = new List<IDrawObject>();
				list.Add(circle);
				return list;
			}
			CurveParameter curveParameter_ = new CurveParameter(centerPoint, radius, curveTool2.CurveParam.StartPoint, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction);
			CurveTool curve = CurveTool.GetCurve(curveParameter_);
			List<IDrawObject> list2 = new List<IDrawObject>();
			list2.Add(curve);
			return list2;
		}
		if (idrawObject_0 is ArcTool && idrawObject_1 is ArcTool)
		{
			ArcTool arcTool = idrawObject_0 as ArcTool;
			ArcTool arcTool2 = idrawObject_1 as ArcTool;
			double radius2 = arcTool.ArcParam.Radius;
			UnitPoint centerPoint2 = arcTool.ArcParam.CenterPoint;
			if (idrawObject_0 == idrawObject_1)
			{
				CircleTool circle2 = CircleTool.GetCircle(new CircleParameter(centerPoint2, radius2));
				List<IDrawObject> list3 = new List<IDrawObject>();
				list3.Add(circle2);
				return list3;
			}
			ArcParameter arcParameter_ = new ArcParameter(centerPoint2, radius2, arcTool2.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction);
			ArcTool arc = ArcTool.GetArc(arcParameter_);
			List<IDrawObject> list4 = new List<IDrawObject>();
			list4.Add(arc);
			return list4;
		}
		if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
		{
			LineTool lineTool = idrawObject_0 as LineTool;
			LineTool lineTool2 = idrawObject_1 as LineTool;
			UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
			UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_1);
			if (LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool2.LineParam.StartPoint).RoundToThreePrecision() == lineTool.LineParam.Angle.RoundToThreePrecision())
			{
				startPoint = lineTool.LineParam.StartPoint;
				endPoint = lineTool2.LineParam.EndPoint;
			}
			else
			{
				startPoint = lineTool2.LineParam.StartPoint;
				endPoint = lineTool.LineParam.EndPoint;
			}
			LineParameter lineParameter_ = new LineParameter(startPoint, endPoint);
			LineTool line = LineTool.GetLine(lineParameter_);
			List<IDrawObject> list5 = new List<IDrawObject>();
			list5.Add(line);
			return list5;
		}
		if ((idrawObject_0 is LineTool && idrawObject_1 is CurveTool) || (idrawObject_1 is LineTool && idrawObject_0 is CurveTool))
		{
			LineTool lineTool3 = idrawObject_0 as LineTool;
			CurveTool curveTool3 = idrawObject_1 as CurveTool;
			if (lineTool3 == null)
			{
				lineTool3 = idrawObject_1 as LineTool;
			}
			if (curveTool3 == null)
			{
				curveTool3 = idrawObject_0 as CurveTool;
			}
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			CurveParameter curveParam = curveTool3.CurveParam;
			LineParameter lineParam = lineTool3.LineParam;
			if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4) == 0)
			{
				return null;
			}
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			UnitPoint startPoint2 = ShapeHelper.GetStartPoint(idrawObject_1);
			UnitPoint unitPoint3 = ((PointHelper.Distance(startPoint2, unitPoint) < PointHelper.Distance(startPoint2, unitPoint2)) ? unitPoint : unitPoint2);
			if (idrawObject_0 is LineTool && idrawObject_1 is CurveTool)
			{
				lineTool3.LineParam.EndPoint = unitPoint3;
				curveTool3.CurveParam.StartPoint = unitPoint3;
			}
			else
			{
				curveTool3.CurveParam.EndPoint = unitPoint3;
				lineTool3.LineParam.StartPoint = unitPoint3;
			}
		}
		return null;
	}

	private List<IDrawObject> method_2(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (idrawObject_0 is CurveTool && idrawObject_1 is CurveTool)
		{
			CurveTool curveTool = idrawObject_0 as CurveTool;
			CurveTool curveTool2 = idrawObject_1 as CurveTool;
			double radius = curveTool.CurveParam.Radius;
			UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
			if (idrawObject_0 == idrawObject_1)
			{
				CircleTool circle = CircleTool.GetCircle(new CircleParameter(centerPoint, radius));
				List<IDrawObject> list = new List<IDrawObject>();
				list.Add(circle);
				return list;
			}
			CurveParameter curveParameter_ = new CurveParameter(centerPoint, radius, curveTool2.CurveParam.StartPoint, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction);
			CurveTool curve = CurveTool.GetCurve(curveParameter_);
			List<IDrawObject> list2 = new List<IDrawObject>();
			list2.Add(curve);
			return list2;
		}
		if (idrawObject_0 is ArcTool && idrawObject_1 is ArcTool)
		{
			ArcTool arcTool = idrawObject_0 as ArcTool;
			ArcTool arcTool2 = idrawObject_1 as ArcTool;
			double radius2 = arcTool.ArcParam.Radius;
			UnitPoint centerPoint2 = arcTool.ArcParam.CenterPoint;
			if (idrawObject_0 == idrawObject_1)
			{
				CircleTool circle2 = CircleTool.GetCircle(new CircleParameter(centerPoint2, radius2));
				List<IDrawObject> list3 = new List<IDrawObject>();
				list3.Add(circle2);
				return list3;
			}
			ArcParameter arcParameter_ = new ArcParameter(centerPoint2, radius2, arcTool2.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction);
			ArcTool arc = ArcTool.GetArc(arcParameter_);
			List<IDrawObject> list4 = new List<IDrawObject>();
			list4.Add(arc);
			return list4;
		}
		if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
		{
			LineTool lineTool = idrawObject_0 as LineTool;
			LineTool lineTool2 = idrawObject_1 as LineTool;
			UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
			UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_1);
			UnitPoint unitPoint = UnitPoint.Empty;
			if (!method_3(lineTool, lineTool2))
			{
				unitPoint = LineHelper.FindApparentIntersectPoint(lineTool2, lineTool, bool_0: true, bool_1: true);
			}
			if (unitPoint.IsNaN)
			{
				if (LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool2.LineParam.StartPoint).RoundToThreePrecision() == lineTool.LineParam.Angle.RoundToThreePrecision())
				{
					startPoint = lineTool.LineParam.StartPoint;
					endPoint = lineTool2.LineParam.EndPoint;
				}
				else
				{
					startPoint = lineTool2.LineParam.StartPoint;
					endPoint = lineTool.LineParam.EndPoint;
				}
				LineParameter lineParameter_ = new LineParameter(startPoint, endPoint);
				LineTool line = LineTool.GetLine(lineParameter_);
				List<IDrawObject> list5 = new List<IDrawObject>();
				list5.Add(line);
				return list5;
			}
			IDrawObject line2;
			if (PointHelper.Distance(lineTool.LineParam.EndPoint, unitPoint) > PointHelper.Distance(lineTool.LineParam.StartPoint, unitPoint))
			{
				LineParameter lineParameter_2 = new LineParameter(lineTool.LineParam.EndPoint, unitPoint);
				line2 = LineTool.GetLine(lineParameter_2);
			}
			else
			{
				LineParameter lineParameter_3 = new LineParameter(lineTool.LineParam.StartPoint, unitPoint);
				line2 = LineTool.GetLine(lineParameter_3);
			}
			IDrawObject line3;
			if (PointHelper.Distance(lineTool2.LineParam.EndPoint, unitPoint) > PointHelper.Distance(lineTool2.LineParam.StartPoint, unitPoint))
			{
				LineParameter lineParameter_4 = new LineParameter(lineTool2.LineParam.EndPoint, unitPoint);
				line3 = LineTool.GetLine(lineParameter_4);
			}
			else
			{
				LineParameter lineParameter_5 = new LineParameter(lineTool2.LineParam.StartPoint, unitPoint);
				line3 = LineTool.GetLine(lineParameter_5);
			}
			List<IDrawObject> list6 = new List<IDrawObject>();
			list6.Add(line3);
			list6.Add(line2);
			return list6;
		}
		if ((idrawObject_0 is LineTool && idrawObject_1 is CurveTool) || (idrawObject_1 is LineTool && idrawObject_0 is CurveTool))
		{
			LineTool lineTool3 = idrawObject_0 as LineTool;
			CurveTool curveTool3 = idrawObject_1 as CurveTool;
			if (lineTool3 == null)
			{
				lineTool3 = idrawObject_1 as LineTool;
			}
			if (curveTool3 == null)
			{
				curveTool3 = idrawObject_0 as CurveTool;
			}
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			CurveParameter curveParam = curveTool3.CurveParam;
			LineParameter lineParam = lineTool3.LineParam;
			if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4) == 0)
			{
				return null;
			}
			UnitPoint unitPoint2 = new UnitPoint(double_, double_2);
			UnitPoint unitPoint3 = new UnitPoint(double_3, double_4);
			UnitPoint startPoint2 = ShapeHelper.GetStartPoint(idrawObject_1);
			UnitPoint unitPoint4 = ((PointHelper.Distance(startPoint2, unitPoint2) < PointHelper.Distance(startPoint2, unitPoint3)) ? unitPoint2 : unitPoint3);
			if (idrawObject_0 is LineTool && idrawObject_1 is CurveTool)
			{
				lineTool3.LineParam.EndPoint = unitPoint4;
				curveTool3.CurveParam.StartPoint = unitPoint4;
			}
			else
			{
				curveTool3.CurveParam.EndPoint = unitPoint4;
				lineTool3.LineParam.StartPoint = unitPoint4;
			}
		}
		return null;
	}

	private bool method_3(LineTool lineTool_0, LineTool lineTool_1)
	{
		if (Math.Abs(lineTool_0.LineParam.Angle % 180.0 - lineTool_1.LineParam.Angle % 180.0) < CommonConstants.MeetTolerance)
		{
			return true;
		}
		return false;
	}

	private List<IDrawObject> method_4(IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2)
	{
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Circle:
			_ = (idrawObject_0 as CircleTool).CircleParam;
			if (idrawObject_1 is ArcTool && idrawObject_1 is ArcTool)
			{
				ArcParameter arcParameter2 = idrawObject_1.ShapeParam as ArcParameter;
				_ = idrawObject_2.ShapeParam;
				_ = arcParameter2.Direction;
			}
			if (idrawObject_1 is ArcTool && idrawObject_1 is ArcTool)
			{
				ArcTool arcTool3 = idrawObject_1 as ArcTool;
				ArcTool arcTool4 = idrawObject_2 as ArcTool;
				double radius3 = arcTool3.ArcParam.Radius;
				UnitPoint centerPoint3 = arcTool3.ArcParam.CenterPoint;
				if (idrawObject_1 == idrawObject_2)
				{
					CircleTool circle3 = CircleTool.GetCircle(new CircleParameter(centerPoint3, radius3));
					List<IDrawObject> list5 = new List<IDrawObject>();
					list5.Add(circle3);
					return list5;
				}
				ArcParameter arcParameter3 = new ArcParameter(centerPoint3, radius3, arcTool3.ArcParam.StartPoint, arcTool4.ArcParam.EndPoint, arcTool3.ArcParam.Direction);
				arcParameter3 = new ArcParameter(centerPoint3, radius3, arcTool4.ArcParam.StartPoint, arcTool3.ArcParam.EndPoint, arcTool3.ArcParam.Direction);
				ArcTool arc2 = ArcTool.GetArc(arcParameter3);
				List<IDrawObject> list6 = new List<IDrawObject>();
				list6.Add(arc2);
				return list6;
			}
			if (idrawObject_1 is CurveTool && idrawObject_1 is CurveTool)
			{
				CurveTool curveTool3 = idrawObject_1 as CurveTool;
				CurveTool curveTool4 = idrawObject_2 as CurveTool;
				double radius4 = curveTool3.CurveParam.Radius;
				UnitPoint centerPoint4 = curveTool3.CurveParam.CenterPoint;
				if (idrawObject_1 == idrawObject_2)
				{
					CircleTool circle4 = CircleTool.GetCircle(new CircleParameter(centerPoint4, radius4));
					List<IDrawObject> list7 = new List<IDrawObject>();
					list7.Add(circle4);
					return list7;
				}
				CurveParameter curveParameter2 = new CurveParameter(centerPoint4, radius4, curveTool3.CurveParam.StartPoint, curveTool4.CurveParam.EndPoint, curveTool3.CurveParam.Direction);
				curveParameter2 = new CurveParameter(centerPoint4, radius4, curveTool4.CurveParam.StartPoint, curveTool3.CurveParam.EndPoint, curveTool3.CurveParam.Direction);
				CurveTool curve2 = CurveTool.GetCurve(curveParameter2);
				List<IDrawObject> list8 = new List<IDrawObject>();
				list8.Add(curve2);
				return list8;
			}
			break;
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Arc2:
		case CommonEnums.eShape.Arc3:
			if (idrawObject_1 is ArcTool && idrawObject_1 is ArcTool)
			{
				ArcTool arcTool = idrawObject_1 as ArcTool;
				ArcTool arcTool2 = idrawObject_2 as ArcTool;
				double radius = arcTool.ArcParam.Radius;
				UnitPoint centerPoint = arcTool.ArcParam.CenterPoint;
				if (idrawObject_1 == idrawObject_2)
				{
					CircleTool circle = CircleTool.GetCircle(new CircleParameter(centerPoint, radius));
					List<IDrawObject> list = new List<IDrawObject>();
					list.Add(circle);
					return list;
				}
				ArcParameter arcParameter = new ArcParameter(centerPoint, radius, arcTool.ArcParam.StartPoint, arcTool2.ArcParam.EndPoint, arcTool.ArcParam.Direction);
				arcParameter = new ArcParameter(centerPoint, radius, arcTool2.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction);
				ArcTool arc = ArcTool.GetArc(arcParameter);
				List<IDrawObject> list2 = new List<IDrawObject>();
				list2.Add(arc);
				return list2;
			}
			if (idrawObject_1 is CurveTool && idrawObject_1 is CurveTool)
			{
				CurveTool curveTool = idrawObject_1 as CurveTool;
				CurveTool curveTool2 = idrawObject_2 as CurveTool;
				double radius2 = curveTool.CurveParam.Radius;
				UnitPoint centerPoint2 = curveTool.CurveParam.CenterPoint;
				if (idrawObject_1 == idrawObject_2)
				{
					CircleTool circle2 = CircleTool.GetCircle(new CircleParameter(centerPoint2, radius2));
					List<IDrawObject> list3 = new List<IDrawObject>();
					list3.Add(circle2);
					return list3;
				}
				CurveParameter curveParameter = new CurveParameter(centerPoint2, radius2, curveTool.CurveParam.StartPoint, curveTool2.CurveParam.EndPoint, curveTool.CurveParam.Direction);
				curveParameter = new CurveParameter(centerPoint2, radius2, curveTool2.CurveParam.StartPoint, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction);
				CurveTool curve = CurveTool.GetCurve(curveParameter);
				List<IDrawObject> list4 = new List<IDrawObject>();
				list4.Add(curve);
				return list4;
			}
			break;
		}
		return null;
	}

	public IRevertConnectionType Clone()
	{
		Merge merge = new Merge();
		merge.ConnectionPoint1 = ConnectionPoint1.clone();
		merge.ConnectionPoint2 = ConnectionPoint2.clone();
		merge.RevertConnectionType = RevertConnectionType;
		return merge;
	}

	public void Rotate(double degree, UnitPoint referencePoint)
	{
		ConnectionPoint1 = PointHelper.GetRotatedPoint(ConnectionPoint1, referencePoint, degree);
		ConnectionPoint2 = PointHelper.GetRotatedPoint(ConnectionPoint2, referencePoint, degree);
	}

	public void AddOffset(UnitPoint referencePoint)
	{
		ConnectionPoint1 += referencePoint;
		ConnectionPoint2 += referencePoint;
	}

	public void Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
	{
		ConnectionPoint1 = MirrorHelper.MirrorPoint(ConnectionPoint1, flipType, axisForFlip);
		ConnectionPoint2 = MirrorHelper.MirrorPoint(ConnectionPoint2, flipType, axisForFlip);
	}
}
