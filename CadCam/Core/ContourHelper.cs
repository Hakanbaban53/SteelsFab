using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam;

public class ContourHelper
{
	public enum CorrectContourResult
	{
		Failure,
		Success,
		NoMatchedPairWithinTolerance
	}

	public class ObjectForCorrectContour
	{
		public IDrawObject Shape;

		public UnitPoint StartPoint = UnitPoint.Empty;

		public UnitPoint EndPoint = UnitPoint.Empty;

		public UnitPoint Point = UnitPoint.Empty;

		public bool ChangeStartPoint;

		public static ObjectForCorrectContour Create(IDrawObject idrawObject_0, bool bool_0)
		{
			ObjectForCorrectContour objectForCorrectContour = new ObjectForCorrectContour();
			objectForCorrectContour.ChangeStartPoint = bool_0;
			objectForCorrectContour.Shape = idrawObject_0;
			objectForCorrectContour.StartPoint = idrawObject_0.ShapeParam.Points[0];
			objectForCorrectContour.EndPoint = idrawObject_0.ShapeParam.Points[idrawObject_0.ShapeParam.Points.Length - 1];
			return objectForCorrectContour;
		}
	}

	public class MeetShapesPair
	{
		public ObjectForCorrectContour First;

		public ObjectForCorrectContour Second;

		public static MeetShapesPair Create(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
		{
			MeetShapesPair meetShapesPair = new MeetShapesPair();
			meetShapesPair.First = objectForCorrectContour_0;
			meetShapesPair.Second = objectForCorrectContour_1;
			return meetShapesPair;
		}

		public static MeetShapesPair Create(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, bool bool_1)
		{
			MeetShapesPair meetShapesPair = new MeetShapesPair();
			meetShapesPair.First = ObjectForCorrectContour.Create(idrawObject_0, bool_0);
			meetShapesPair.Second = ObjectForCorrectContour.Create(idrawObject_1, bool_1);
			return meetShapesPair;
		}
	}

	private static CorrectContoursOperationData smethod_0(double double_0)
	{
		CorrectContoursOperationData correctContoursOperationData = new CorrectContoursOperationData();
		correctContoursOperationData.CorrectionTolerance = double_0;
		CorrectContoursOperationData dialogInput = DialogHelper.GetDialogInput(correctContoursOperationData);
		CorrectContoursOperationData correctContoursOperationData2 = dialogInput;
		if (correctContoursOperationData2 == null)
		{
			CorrectContoursOperationData correctContoursOperationData3 = new CorrectContoursOperationData();
			correctContoursOperationData3.CorrectionTolerance = double_0;
			correctContoursOperationData2 = correctContoursOperationData3;
		}
		return correctContoursOperationData2;
	}

	private static List<ObjectForCorrectContour> smethod_1(List<IDrawObject> list_0, double double_0)
	{
		List<ObjectForCorrectContour> list = new List<ObjectForCorrectContour>();
		List<ObjectForCorrectContour> list2 = new List<ObjectForCorrectContour>();
		foreach (IDrawObject item2 in list_0)
		{
			if (!item2.IsCloseShape)
			{
				ObjectForCorrectContour objectForCorrectContour = new ObjectForCorrectContour();
				objectForCorrectContour.Shape = item2;
				objectForCorrectContour.StartPoint = item2.ShapeParam.Points[0];
				objectForCorrectContour.EndPoint = item2.ShapeParam.Points[item2.ShapeParam.Points.Length - 1];
				ObjectForCorrectContour item = objectForCorrectContour;
				list.Add(item);
			}
		}
		bool flag = false;
		int num = list.Count - 1;
		for (int i = 0; i <= num; i++)
		{
			flag = false;
			for (int j = 0; j <= num; j++)
			{
				if (i != j && (UnitPoint.IsConnected(list[i].StartPoint, list[j].StartPoint, double_0) || UnitPoint.IsConnected(list[i].StartPoint, list[j].EndPoint, double_0)))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ObjectForCorrectContour objectForCorrectContour2 = list[i];
				ObjectForCorrectContour objectForCorrectContour3 = new ObjectForCorrectContour();
				objectForCorrectContour3.Shape = objectForCorrectContour2.Shape;
				objectForCorrectContour3.StartPoint = objectForCorrectContour2.StartPoint;
				objectForCorrectContour3.EndPoint = objectForCorrectContour2.EndPoint;
				objectForCorrectContour3.ChangeStartPoint = true;
				ObjectForCorrectContour objectForCorrectContour4 = objectForCorrectContour3;
				objectForCorrectContour4.Point = objectForCorrectContour2.StartPoint;
				list2.Add(objectForCorrectContour4);
			}
		}
		for (int num2 = num; num2 >= 0; num2--)
		{
			flag = false;
			int num3 = num;
			while (num3 >= 0)
			{
				if (num2 == num3 || (!UnitPoint.IsConnected(list[num2].EndPoint, list[num3].StartPoint, double_0) && !UnitPoint.IsConnected(list[num2].EndPoint, list[num3].EndPoint, double_0)))
				{
					num3--;
					continue;
				}
				flag = true;
				break;
			}
			if (!flag)
			{
				ObjectForCorrectContour objectForCorrectContour5 = list[num2];
				ObjectForCorrectContour objectForCorrectContour6 = new ObjectForCorrectContour();
				objectForCorrectContour6.Shape = objectForCorrectContour5.Shape;
				objectForCorrectContour6.StartPoint = objectForCorrectContour5.StartPoint;
				objectForCorrectContour6.EndPoint = objectForCorrectContour5.EndPoint;
				objectForCorrectContour6.ChangeStartPoint = false;
				ObjectForCorrectContour objectForCorrectContour7 = objectForCorrectContour6;
				objectForCorrectContour7.Point = objectForCorrectContour5.EndPoint;
				list2.Add(objectForCorrectContour7);
			}
		}
		return list2;
	}

	public static CorrectContourResult RunCorrectContours(double double_0, double double_1, List<IDrawObject> list_0)
	{
		List<ObjectForCorrectContour> list_1 = smethod_1(list_0, double_1);
		return RunCorrectContours(double_0, list_1);
	}

	public static CorrectContourResult RunCorrectContours(double double_0, List<ObjectForCorrectContour> list_0)
	{
		ObjectForCorrectContour objectForCorrectContour = null;
		ObjectForCorrectContour objectForCorrectContour2 = null;
		int num = -1;
		double num2 = 0.0;
		List<MeetShapesPair> list = new List<MeetShapesPair>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num3 = 0;
		while (true)
		{
			if (num3 < list_0.Count)
			{
				if (!dictionary.ContainsKey(num3))
				{
					objectForCorrectContour = list_0[num3];
					num2 = double.MinValue;
					num = -1;
					for (int i = 0; i < list_0.Count; i++)
					{
						if (num3 == i || dictionary.ContainsKey(i))
						{
							continue;
						}
						objectForCorrectContour2 = list_0[i];
						if (UnitPoint.IsConnected(objectForCorrectContour.Point, objectForCorrectContour2.Point, double_0))
						{
							double num4 = PointHelper.Distance(objectForCorrectContour.Point, objectForCorrectContour2.Point);
							if (double.MinValue == num2 || num4 < num2)
							{
								num = i;
								num2 = num4;
							}
						}
					}
					if (num == -1)
					{
						break;
					}
					MeetShapesPair meetShapesPair = new MeetShapesPair();
					meetShapesPair.First = objectForCorrectContour;
					meetShapesPair.Second = list_0[num];
					list.Add(meetShapesPair);
					dictionary.Add(num3, num3);
					dictionary.Add(num, num);
				}
				num3++;
				continue;
			}
			if (list.Count == 0 && list_0.Count != 0)
			{
				return CorrectContourResult.NoMatchedPairWithinTolerance;
			}
			bool flag = false;
			foreach (MeetShapesPair item in list)
			{
				if (!RunMeetShape(item.First, item.Second))
				{
					flag = true;
				}
			}
			list.Clear();
			dictionary.Clear();
			list_0.Clear();
			if (flag)
			{
				return CorrectContourResult.Failure;
			}
			return CorrectContourResult.Success;
		}
		return CorrectContourResult.NoMatchedPairWithinTolerance;
	}

	public static CorrectContourResult RunCorrectContours(List<IDrawObject> list_0, bool bool_0, OffsetHelper.DisconnectedPoints[] disconnectedPoints_0)
	{
		if (list_0.Count < 2)
		{
			return CorrectContourResult.Failure;
		}
		ObjectForCorrectContour objectForCorrectContour = null;
		ObjectForCorrectContour objectForCorrectContour2 = null;
		IDrawObject drawObject = null;
		List<MeetShapesPair> list = new List<MeetShapesPair>();
		int num = list_0.Count - 1;
		bool bool_1 = false;
		bool bool_2 = false;
		if (bool_0)
		{
			for (int i = 0; i < num; i++)
			{
				SetChangeEndpoints(disconnectedPoints_0[i], ref bool_1, ref bool_2);
				drawObject = list_0[i];
				ObjectForCorrectContour objectForCorrectContour3 = new ObjectForCorrectContour();
				objectForCorrectContour3.ChangeStartPoint = bool_1;
				objectForCorrectContour3.Shape = drawObject;
				objectForCorrectContour3.StartPoint = drawObject.ShapeParam.Points[0];
				objectForCorrectContour3.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
				objectForCorrectContour = objectForCorrectContour3;
				drawObject = list_0[i + 1];
				ObjectForCorrectContour objectForCorrectContour4 = new ObjectForCorrectContour();
				objectForCorrectContour4.ChangeStartPoint = bool_2;
				objectForCorrectContour4.Shape = drawObject;
				objectForCorrectContour4.StartPoint = drawObject.ShapeParam.Points[0];
				objectForCorrectContour4.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
				objectForCorrectContour2 = objectForCorrectContour4;
				list.Add(new MeetShapesPair
				{
					First = objectForCorrectContour,
					Second = objectForCorrectContour2
				});
			}
			SetChangeEndpoints(disconnectedPoints_0[num], ref bool_1, ref bool_2);
			drawObject = list_0[num];
			ObjectForCorrectContour objectForCorrectContour5 = new ObjectForCorrectContour();
			objectForCorrectContour5.ChangeStartPoint = bool_1;
			objectForCorrectContour5.Shape = drawObject;
			objectForCorrectContour5.StartPoint = drawObject.ShapeParam.Points[0];
			objectForCorrectContour5.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
			objectForCorrectContour = objectForCorrectContour5;
			drawObject = list_0[0];
			ObjectForCorrectContour objectForCorrectContour6 = new ObjectForCorrectContour();
			objectForCorrectContour6.ChangeStartPoint = bool_2;
			objectForCorrectContour6.Shape = drawObject;
			objectForCorrectContour6.StartPoint = drawObject.ShapeParam.Points[0];
			objectForCorrectContour6.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
			objectForCorrectContour2 = objectForCorrectContour6;
			list.Add(new MeetShapesPair
			{
				First = objectForCorrectContour,
				Second = objectForCorrectContour2
			});
		}
		else
		{
			for (int num2 = num; num2 > 0; num2--)
			{
				SetChangeEndpoints(disconnectedPoints_0[num2], ref bool_1, ref bool_2);
				drawObject = list_0[num2];
				ObjectForCorrectContour objectForCorrectContour7 = new ObjectForCorrectContour();
				objectForCorrectContour7.ChangeStartPoint = bool_1;
				objectForCorrectContour7.Shape = drawObject;
				objectForCorrectContour7.StartPoint = drawObject.ShapeParam.Points[0];
				objectForCorrectContour7.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
				objectForCorrectContour = objectForCorrectContour7;
				drawObject = list_0[num2 - 1];
				ObjectForCorrectContour objectForCorrectContour8 = new ObjectForCorrectContour();
				objectForCorrectContour8.ChangeStartPoint = bool_2;
				objectForCorrectContour8.Shape = drawObject;
				objectForCorrectContour8.StartPoint = drawObject.ShapeParam.Points[0];
				objectForCorrectContour8.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
				objectForCorrectContour2 = objectForCorrectContour8;
				list.Add(new MeetShapesPair
				{
					First = objectForCorrectContour,
					Second = objectForCorrectContour2
				});
			}
			SetChangeEndpoints(disconnectedPoints_0[0], ref bool_1, ref bool_2);
			drawObject = list_0[0];
			ObjectForCorrectContour objectForCorrectContour9 = new ObjectForCorrectContour();
			objectForCorrectContour9.ChangeStartPoint = bool_1;
			objectForCorrectContour9.Shape = drawObject;
			objectForCorrectContour9.StartPoint = drawObject.ShapeParam.Points[0];
			objectForCorrectContour9.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
			objectForCorrectContour = objectForCorrectContour9;
			drawObject = list_0[num];
			ObjectForCorrectContour objectForCorrectContour10 = new ObjectForCorrectContour();
			objectForCorrectContour10.ChangeStartPoint = bool_2;
			objectForCorrectContour10.Shape = drawObject;
			objectForCorrectContour10.StartPoint = drawObject.ShapeParam.Points[0];
			objectForCorrectContour10.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
			objectForCorrectContour2 = objectForCorrectContour10;
			list.Add(new MeetShapesPair
			{
				First = objectForCorrectContour,
				Second = objectForCorrectContour2
			});
		}
		bool flag = false;
		foreach (MeetShapesPair item in list)
		{
			if (!RunMeetShape(item.First, item.Second))
			{
				flag = true;
			}
		}
		list.Clear();
		if (flag)
		{
			return CorrectContourResult.Failure;
		}
		return CorrectContourResult.Success;
	}

	public static CorrectContourResult RunCorrectContours(List<IDrawObject> list_0, bool bool_0, OffsetHelper.DisconnectedPoints[] disconnectedPoints_0, CloseShapeTool closeShapeTool_0, List<UnitPoint> list_1, ref List<IDrawObject> list_2)
	{
		if (list_0.Count < 2)
		{
			return CorrectContourResult.Failure;
		}
		ObjectForCorrectContour objectForCorrectContour = null;
		ObjectForCorrectContour objectForCorrectContour2 = null;
		IDrawObject drawObject = null;
		List<MeetShapesPair> list = new List<MeetShapesPair>();
		int num = list_0.Count - 1;
		bool bool_1 = false;
		bool bool_2 = false;
		if (bool_0)
		{
			for (int i = 0; i < num; i++)
			{
				SetChangeEndpoints(disconnectedPoints_0[i], ref bool_1, ref bool_2);
				drawObject = list_0[i];
				ObjectForCorrectContour objectForCorrectContour3 = new ObjectForCorrectContour();
				objectForCorrectContour3.ChangeStartPoint = bool_1;
				objectForCorrectContour3.Shape = drawObject;
				objectForCorrectContour3.StartPoint = drawObject.ShapeParam.Points[0];
				objectForCorrectContour3.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
				objectForCorrectContour = objectForCorrectContour3;
				drawObject = list_0[i + 1];
				ObjectForCorrectContour objectForCorrectContour4 = new ObjectForCorrectContour();
				objectForCorrectContour4.ChangeStartPoint = bool_2;
				objectForCorrectContour4.Shape = drawObject;
				objectForCorrectContour4.StartPoint = drawObject.ShapeParam.Points[0];
				objectForCorrectContour4.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
				objectForCorrectContour2 = objectForCorrectContour4;
				list.Add(new MeetShapesPair
				{
					First = objectForCorrectContour,
					Second = objectForCorrectContour2
				});
			}
			SetChangeEndpoints(disconnectedPoints_0[num], ref bool_1, ref bool_2);
			drawObject = list_0[num];
			ObjectForCorrectContour objectForCorrectContour5 = new ObjectForCorrectContour();
			objectForCorrectContour5.ChangeStartPoint = bool_1;
			objectForCorrectContour5.Shape = drawObject;
			objectForCorrectContour5.StartPoint = drawObject.ShapeParam.Points[0];
			objectForCorrectContour5.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
			objectForCorrectContour = objectForCorrectContour5;
			drawObject = list_0[0];
			ObjectForCorrectContour objectForCorrectContour6 = new ObjectForCorrectContour();
			objectForCorrectContour6.ChangeStartPoint = bool_2;
			objectForCorrectContour6.Shape = drawObject;
			objectForCorrectContour6.StartPoint = drawObject.ShapeParam.Points[0];
			objectForCorrectContour6.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
			objectForCorrectContour2 = objectForCorrectContour6;
			list.Add(new MeetShapesPair
			{
				First = objectForCorrectContour,
				Second = objectForCorrectContour2
			});
		}
		else
		{
			for (int num2 = num; num2 > 0; num2--)
			{
				SetChangeEndpoints(disconnectedPoints_0[num2], ref bool_1, ref bool_2);
				drawObject = list_0[num2];
				ObjectForCorrectContour objectForCorrectContour7 = new ObjectForCorrectContour();
				objectForCorrectContour7.ChangeStartPoint = bool_1;
				objectForCorrectContour7.Shape = drawObject;
				objectForCorrectContour7.StartPoint = drawObject.ShapeParam.Points[0];
				objectForCorrectContour7.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
				objectForCorrectContour = objectForCorrectContour7;
				drawObject = list_0[num2 - 1];
				ObjectForCorrectContour objectForCorrectContour8 = new ObjectForCorrectContour();
				objectForCorrectContour8.ChangeStartPoint = bool_2;
				objectForCorrectContour8.Shape = drawObject;
				objectForCorrectContour8.StartPoint = drawObject.ShapeParam.Points[0];
				objectForCorrectContour8.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
				objectForCorrectContour2 = objectForCorrectContour8;
				list.Add(new MeetShapesPair
				{
					First = objectForCorrectContour,
					Second = objectForCorrectContour2
				});
			}
			SetChangeEndpoints(disconnectedPoints_0[0], ref bool_1, ref bool_2);
			drawObject = list_0[0];
			ObjectForCorrectContour objectForCorrectContour9 = new ObjectForCorrectContour();
			objectForCorrectContour9.ChangeStartPoint = bool_1;
			objectForCorrectContour9.Shape = drawObject;
			objectForCorrectContour9.StartPoint = drawObject.ShapeParam.Points[0];
			objectForCorrectContour9.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
			objectForCorrectContour = objectForCorrectContour9;
			drawObject = list_0[num];
			ObjectForCorrectContour objectForCorrectContour10 = new ObjectForCorrectContour();
			objectForCorrectContour10.ChangeStartPoint = bool_2;
			objectForCorrectContour10.Shape = drawObject;
			objectForCorrectContour10.StartPoint = drawObject.ShapeParam.Points[0];
			objectForCorrectContour10.EndPoint = drawObject.ShapeParam.Points[drawObject.ShapeParam.Points.Length - 1];
			objectForCorrectContour2 = objectForCorrectContour10;
			list.Add(new MeetShapesPair
			{
				First = objectForCorrectContour,
				Second = objectForCorrectContour2
			});
		}
		bool flag = false;
		int num3 = 0;
		foreach (MeetShapesPair item in list)
		{
			if (!RunMeetShape(item.First, item.Second))
			{
				UnitPoint unitPoint = (item.First.ChangeStartPoint ? item.First.Shape.ShapeParam.Points[0] : item.First.Shape.ShapeParam.Points[item.First.Shape.ShapeParam.Points.Length - 1]);
				UnitPoint unitPoint2 = (item.Second.ChangeStartPoint ? item.Second.Shape.ShapeParam.Points[0] : item.Second.Shape.ShapeParam.Points[item.Second.Shape.ShapeParam.Points.Length - 1]);
				double num4 = PointHelper.Distance(unitPoint, unitPoint2);
				UnitPoint c = LineHelper.LineMidpoint(unitPoint, unitPoint2);
				ArcParameter arcParameter = new ArcParameter(c, num4 / 2.0);
				ArcParameter arcParameter2 = new ArcParameter(c, num4 / 2.0);
				arcParameter.StartPoint = unitPoint2;
				arcParameter.EndPoint = unitPoint;
				arcParameter2.StartPoint = unitPoint;
				arcParameter2.EndPoint = unitPoint2;
				if (closeShapeTool_0.IsPointInside(arcParameter.ArcCenter))
				{
					list_2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter2));
				}
				else if (closeShapeTool_0.IsPointInside(arcParameter2.ArcCenter))
				{
					list_2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter));
				}
				else
				{
					double num5 = PointHelper.Distance(list_1[num3], arcParameter.ArcCenter);
					double num6 = PointHelper.Distance(list_1[num3], arcParameter2.ArcCenter);
					if (num5 > num6)
					{
						list_2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter));
					}
					else
					{
						list_2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter2));
					}
				}
				flag = true;
			}
			num3++;
		}
		list.Clear();
		if (flag)
		{
			return CorrectContourResult.Failure;
		}
		return CorrectContourResult.Success;
	}

	public static void SetChangeEndpoints(OffsetHelper.DisconnectedPoints disconnectedPoints_0, ref bool bool_0, ref bool bool_1)
	{
		switch (disconnectedPoints_0)
		{
		case OffsetHelper.DisconnectedPoints.S1S2:
			bool_0 = true;
			bool_1 = true;
			break;
		case OffsetHelper.DisconnectedPoints.E1E2:
			bool_0 = false;
			bool_1 = false;
			break;
		case OffsetHelper.DisconnectedPoints.S1E2:
			bool_0 = true;
			bool_1 = false;
			break;
		case OffsetHelper.DisconnectedPoints.E1S2:
			bool_0 = false;
			bool_1 = true;
			break;
		}
	}

	public static bool RunMeetShape(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line)
		{
			return MeetLineToLine(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return MeetPolyLineToPolyLine(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return MeetLineToPolyLine(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		if (objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return MeetLineToPolyLine(objectForCorrectContour_1, objectForCorrectContour_0);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc)
		{
			return MeetLineToArc(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line)
		{
			return MeetLineToArc(objectForCorrectContour_1, objectForCorrectContour_0);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc)
		{
			return MeetPolyLineToArc(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return MeetPolyLineToArc(objectForCorrectContour_1, objectForCorrectContour_0);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc)
		{
			return MeetArcToArc(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		return false;
	}

	public static bool MeetArcToArc(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		ArcParameter arcParameter = objectForCorrectContour_0.Shape.ShapeParam as ArcParameter;
		ArcParameter arcParameter2 = objectForCorrectContour_1.Shape.ShapeParam as ArcParameter;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		UnitPoint unitPoint;
		UnitPoint unitPoint2;
		if (arcParameter.Radius == arcParameter2.Radius && arcParameter.CenterPoint == arcParameter2.CenterPoint)
		{
			unitPoint = objectForCorrectContour_0.StartPoint;
			unitPoint2 = objectForCorrectContour_0.EndPoint;
		}
		else
		{
			int num = CircleHelper.CircleCirlceIntersection(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, arcParameter2.CenterPoint.X, arcParameter2.CenterPoint.Y, arcParameter2.Radius, ref double_, ref double_2, ref double_3, ref double_4);
			if (num != 1)
			{
				return false;
			}
			unitPoint = new UnitPoint(double_, double_2);
			unitPoint2 = new UnitPoint(double_3, double_4);
			if (unitPoint.IsEmpty || unitPoint2.IsEmpty)
			{
				return false;
			}
		}
		UnitPoint unitPoint_ = (objectForCorrectContour_0.ChangeStartPoint ? objectForCorrectContour_0.StartPoint : objectForCorrectContour_0.EndPoint);
		double num2 = PointHelper.Distance(unitPoint_, unitPoint);
		double num3 = PointHelper.Distance(unitPoint_, unitPoint2);
		unitPoint_ = ((!(num2 < num3)) ? unitPoint2 : unitPoint);
		if (objectForCorrectContour_0.ChangeStartPoint)
		{
			arcParameter.StartPoint = unitPoint_;
		}
		else
		{
			arcParameter.EndPoint = unitPoint_;
		}
		arcParameter.UpdatePointFromRAndPoints();
		if (objectForCorrectContour_1.ChangeStartPoint)
		{
			arcParameter2.StartPoint = unitPoint_;
		}
		else
		{
			arcParameter2.EndPoint = unitPoint_;
		}
		arcParameter2.UpdatePointFromRAndPoints();
		return true;
	}

	public static bool MeetLineToArc(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		LineParameter lineParameter = objectForCorrectContour_0.Shape.ShapeParam as LineParameter;
		ArcParameter arcParameter = objectForCorrectContour_1.Shape.ShapeParam as ArcParameter;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref double_, ref double_2, ref double_3, ref double_4))
		{
		case 0:
			return false;
		case 1:
			if (objectForCorrectContour_0.ChangeStartPoint)
			{
				lineParameter.StartPoint = new UnitPoint(double_, double_2);
			}
			else
			{
				lineParameter.EndPoint = new UnitPoint(double_, double_2);
			}
			if (objectForCorrectContour_1.ChangeStartPoint)
			{
				arcParameter.StartPoint = new UnitPoint(double_, double_2);
			}
			else
			{
				arcParameter.EndPoint = new UnitPoint(double_, double_2);
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		case 2:
		{
			UnitPoint unitPoint_ = (objectForCorrectContour_0.ChangeStartPoint ? objectForCorrectContour_0.StartPoint : objectForCorrectContour_0.EndPoint);
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			double num = PointHelper.Distance(unitPoint, unitPoint_);
			double num2 = PointHelper.Distance(unitPoint2, unitPoint_);
			unitPoint_ = ((!(num < num2)) ? unitPoint2 : unitPoint);
			if (objectForCorrectContour_0.ChangeStartPoint)
			{
				lineParameter.StartPoint = unitPoint_;
			}
			else
			{
				lineParameter.EndPoint = unitPoint_;
			}
			if (objectForCorrectContour_1.ChangeStartPoint)
			{
				arcParameter.StartPoint = unitPoint_;
			}
			else
			{
				arcParameter.EndPoint = unitPoint_;
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		}
		}
		return true;
	}

	public static bool MeetPolyLineToArc(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		PolyLineParameter polyLineParameter = objectForCorrectContour_0.Shape.ShapeParam as PolyLineParameter;
		ArcParameter arcParameter = objectForCorrectContour_1.Shape.ShapeParam as ArcParameter;
		UnitPoint[] points = polyLineParameter.Points;
		LineParameter lineParameter = ((!objectForCorrectContour_0.ChangeStartPoint) ? new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 2], polyLineParameter.Points[polyLineParameter.Points.Length - 1]) : new LineParameter(polyLineParameter.Points[1], polyLineParameter.Points[0]));
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref double_, ref double_2, ref double_3, ref double_4))
		{
		case 0:
			return false;
		case 1:
			if (objectForCorrectContour_0.ChangeStartPoint)
			{
				ref UnitPoint reference = ref points[0];
				reference = new UnitPoint(double_, double_2);
			}
			else
			{
				ref UnitPoint reference2 = ref points[points.Length - 1];
				reference2 = new UnitPoint(double_, double_2);
			}
			polyLineParameter.Points = points;
			if (objectForCorrectContour_1.ChangeStartPoint)
			{
				arcParameter.StartPoint = new UnitPoint(double_, double_2);
			}
			else
			{
				arcParameter.EndPoint = new UnitPoint(double_, double_2);
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		case 2:
		{
			UnitPoint unitPoint_ = (objectForCorrectContour_0.ChangeStartPoint ? lineParameter.StartPoint : lineParameter.EndPoint);
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			double num = PointHelper.Distance(unitPoint, unitPoint_);
			double num2 = PointHelper.Distance(unitPoint2, unitPoint_);
			unitPoint_ = ((!(num < num2)) ? unitPoint2 : unitPoint);
			if (objectForCorrectContour_0.ChangeStartPoint)
			{
				points[0] = unitPoint_;
			}
			else
			{
				points[points.Length - 1] = unitPoint_;
			}
			polyLineParameter.Points = points;
			if (objectForCorrectContour_1.ChangeStartPoint)
			{
				arcParameter.StartPoint = unitPoint_;
			}
			else
			{
				arcParameter.EndPoint = unitPoint_;
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		}
		}
		return true;
	}

	public static bool MeetLineToLine(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		LineParameter lineParameter = objectForCorrectContour_0.Shape.ShapeParam as LineParameter;
		LineParameter lineParameter2 = objectForCorrectContour_1.Shape.ShapeParam as LineParameter;
		LineParameter lineParameter3 = ((!objectForCorrectContour_0.ChangeStartPoint) ? new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint) : new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint));
		LineParameter lineParameter4 = ((!objectForCorrectContour_1.ChangeStartPoint) ? new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint) : new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint));
		UnitPoint unitPoint_ = new UnitPoint(lineParameter3.StartPoint);
		UnitPoint unitPoint_2 = new UnitPoint(lineParameter3.EndPoint);
		UnitPoint unitPoint_3 = new UnitPoint(lineParameter4.StartPoint);
		UnitPoint unitPoint_4 = new UnitPoint(lineParameter4.EndPoint);
		UnitPoint unitPoint = LineHelper.LinesIntersectPoint(unitPoint_, unitPoint_2, unitPoint_3, unitPoint_4);
		if (unitPoint == UnitPoint.Empty)
		{
			UnitPoint unitPoint2 = LineHelper.FindApparentIntersectPoint(unitPoint_, unitPoint_2, unitPoint_3, unitPoint_4, bool_0: true, bool_1: true);
			if (unitPoint2 == UnitPoint.Empty)
			{
				return false;
			}
			lineParameter3.ExtendLineToPoint(unitPoint2, extendToStartPoint: false);
			lineParameter4.ExtendLineToPoint(unitPoint2, extendToStartPoint: false);
		}
		else
		{
			lineParameter3.AdjustEndPointsToInsterSection(objectForCorrectContour_0.StartPoint, unitPoint, extendToStartPoint: false);
			lineParameter4.AdjustEndPointsToInsterSection(objectForCorrectContour_1.StartPoint, unitPoint, extendToStartPoint: false);
		}
		if (objectForCorrectContour_0.ChangeStartPoint)
		{
			lineParameter.StartPoint = lineParameter3.EndPoint;
		}
		else
		{
			lineParameter.EndPoint = lineParameter3.EndPoint;
		}
		if (objectForCorrectContour_1.ChangeStartPoint)
		{
			lineParameter2.StartPoint = lineParameter4.EndPoint;
		}
		else
		{
			lineParameter2.EndPoint = lineParameter4.EndPoint;
		}
		return true;
	}

	public static bool MeetPolyLineToPolyLine(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		PolyLineParameter polyLineParameter = objectForCorrectContour_0.Shape.ShapeParam as PolyLineParameter;
		LineParameter lineParameter = ((!objectForCorrectContour_0.ChangeStartPoint) ? new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 1], polyLineParameter.Points[polyLineParameter.Points.Length - 2]) : new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]));
		PolyLineParameter polyLineParameter2 = objectForCorrectContour_1.Shape.ShapeParam as PolyLineParameter;
		LineParameter lineParameter2 = ((!objectForCorrectContour_1.ChangeStartPoint) ? new LineParameter(polyLineParameter2.Points[polyLineParameter2.Points.Length - 1], polyLineParameter2.Points[polyLineParameter2.Points.Length - 2]) : new LineParameter(polyLineParameter2.Points[0], polyLineParameter2.Points[1]));
		LineParameter lineParameter3 = ((!objectForCorrectContour_0.ChangeStartPoint) ? new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint) : new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint));
		LineParameter lineParameter4 = ((!objectForCorrectContour_1.ChangeStartPoint) ? new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint) : new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint));
		UnitPoint unitPoint_ = new UnitPoint(lineParameter3.StartPoint);
		UnitPoint unitPoint_2 = new UnitPoint(lineParameter3.EndPoint);
		UnitPoint unitPoint_3 = new UnitPoint(lineParameter4.StartPoint);
		UnitPoint unitPoint_4 = new UnitPoint(lineParameter4.EndPoint);
		UnitPoint unitPoint = LineHelper.LinesIntersectPoint(unitPoint_, unitPoint_2, unitPoint_3, unitPoint_4);
		if (unitPoint == UnitPoint.Empty)
		{
			UnitPoint unitPoint2 = LineHelper.FindApparentIntersectPoint(unitPoint_, unitPoint_2, unitPoint_3, unitPoint_4, bool_0: true, bool_1: true);
			if (unitPoint2 == UnitPoint.Empty)
			{
				return false;
			}
			lineParameter3.ExtendLineToPoint(unitPoint2, extendToStartPoint: false);
			lineParameter4.ExtendLineToPoint(unitPoint2, extendToStartPoint: false);
		}
		else
		{
			lineParameter3.AdjustEndPointsToInsterSection(objectForCorrectContour_0.StartPoint, unitPoint, extendToStartPoint: false);
			lineParameter4.AdjustEndPointsToInsterSection(objectForCorrectContour_1.StartPoint, unitPoint, extendToStartPoint: false);
		}
		UnitPoint[] points = polyLineParameter.Points;
		if (objectForCorrectContour_0.ChangeStartPoint)
		{
			ref UnitPoint reference = ref points[0];
			reference = lineParameter3.EndPoint;
		}
		else
		{
			ref UnitPoint reference2 = ref points[points.Length - 1];
			reference2 = lineParameter3.EndPoint;
		}
		polyLineParameter.Points = points;
		UnitPoint[] points2 = polyLineParameter2.Points;
		if (objectForCorrectContour_1.ChangeStartPoint)
		{
			ref UnitPoint reference3 = ref points2[0];
			reference3 = lineParameter4.EndPoint;
		}
		else
		{
			ref UnitPoint reference4 = ref points2[points2.Length - 1];
			reference4 = lineParameter4.EndPoint;
		}
		polyLineParameter2.Points = points2;
		return true;
	}

	public static bool MeetLineToPolyLine(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		LineParameter lineParameter = objectForCorrectContour_0.Shape.ShapeParam as LineParameter;
		PolyLineParameter polyLineParameter = objectForCorrectContour_1.Shape.ShapeParam as PolyLineParameter;
		LineParameter lineParameter2 = ((!objectForCorrectContour_1.ChangeStartPoint) ? new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 1], polyLineParameter.Points[polyLineParameter.Points.Length - 2]) : new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]));
		LineParameter lineParameter3 = ((!objectForCorrectContour_0.ChangeStartPoint) ? new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint) : new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint));
		LineParameter lineParameter4 = ((!objectForCorrectContour_1.ChangeStartPoint) ? new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint) : new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint));
		UnitPoint unitPoint_ = new UnitPoint(lineParameter3.StartPoint);
		UnitPoint unitPoint_2 = new UnitPoint(lineParameter3.EndPoint);
		UnitPoint unitPoint_3 = new UnitPoint(lineParameter4.StartPoint);
		UnitPoint unitPoint_4 = new UnitPoint(lineParameter4.EndPoint);
		UnitPoint unitPoint = LineHelper.LinesIntersectPoint(unitPoint_, unitPoint_2, unitPoint_3, unitPoint_4);
		if (unitPoint == UnitPoint.Empty)
		{
			UnitPoint unitPoint2 = LineHelper.FindApparentIntersectPoint(unitPoint_, unitPoint_2, unitPoint_3, unitPoint_4, bool_0: true, bool_1: true);
			if (unitPoint2 == UnitPoint.Empty)
			{
				return false;
			}
			lineParameter3.ExtendLineToPoint(unitPoint2, extendToStartPoint: false);
			lineParameter4.ExtendLineToPoint(unitPoint2, extendToStartPoint: false);
		}
		else
		{
			lineParameter3.AdjustEndPointsToInsterSection(objectForCorrectContour_0.StartPoint, unitPoint, extendToStartPoint: false);
			lineParameter4.AdjustEndPointsToInsterSection(objectForCorrectContour_1.StartPoint, unitPoint, extendToStartPoint: false);
		}
		if (objectForCorrectContour_0.ChangeStartPoint)
		{
			lineParameter.StartPoint = lineParameter3.EndPoint;
		}
		else
		{
			lineParameter.EndPoint = lineParameter3.EndPoint;
		}
		UnitPoint[] points = polyLineParameter.Points;
		if (objectForCorrectContour_1.ChangeStartPoint)
		{
			ref UnitPoint reference = ref points[0];
			reference = lineParameter4.EndPoint;
		}
		else
		{
			ref UnitPoint reference2 = ref points[polyLineParameter.Points.Length - 1];
			reference2 = lineParameter4.EndPoint;
		}
		polyLineParameter.Points = points;
		return true;
	}
}
