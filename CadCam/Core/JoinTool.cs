using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
public partial class JoinTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class1364
	{
		public List<UnitPoint> list_0;

		public bool bool_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.AddRange(idrawObject_0.GetPolylinePoints(bool_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class1365
	{
		public JointToolParameter jointToolParameter_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			IDrawObject item = idrawObject_0.Clone();
			jointToolParameter_0.DrawingObjects.Add(item);
		}
	}

	[CompilerGenerated]
	private sealed class Class1366
	{
		public JoinTool joinTool_0;

		public CommonEnums.eDrawingColorType eDrawingColorType_0;

		public ICanvas icanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			IDrawObject drawObject = idrawObject_0.Clone();
			if (!joinTool_0.GeometryOffset.IsZero)
			{
				drawObject.ShapeParam.AddOffset(joinTool_0.GeometryOffset);
			}
			if (drawObject.ObjectType == CommonEnums.eShape.Spline && joinTool_0.IsSelected)
			{
				bool isSelected = drawObject.IsSelected;
				drawObject.IsSelected = true;
				drawObject.DrawShape(eDrawingColorType_0, icanvas_0);
				drawObject.IsSelected = isSelected;
			}
			else
			{
				drawObject.DrawShape(eDrawingColorType_0, icanvas_0);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1368
	{
		public ICanvas icanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.QuickDrawShape(icanvas_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1369
	{
		public StreamWriter streamWriter_0;

		public bool bool_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.GetGCodeEntity(streamWriter_0, bool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1370
	{
		public UnitPoint unitPoint_0;

		public double double_0;

		public bool method_0(LineTool lineTool_0)
		{
			return LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, double_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1371
	{
		public UnitPoint unitPoint_0;

		public double double_0;

		public bool method_0(LineTool lineTool_0)
		{
			return LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, double_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1372
	{
		public JointToolParameter jointToolParameter_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			IDrawObject item = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_0);
			jointToolParameter_0.DrawingObjects.Add(item);
		}
	}

	[CompilerGenerated]
	private sealed class Class1373
	{
		public JointToolParameter jointToolParameter_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			jointToolParameter_0.DrawingObjects.Add(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1374
	{
		public UnitPoint unitPoint_0;

		public CommonEnums.eNearestPointType eNearestPointType_0;

		public UnitPoint method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetNearestPointOnShape(unitPoint_0, eNearestPointType_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1375
	{
		public ISnapPoint isnapPoint_0;

		public bool method_0(ISnapPoint isnapPoint_1)
		{
			return isnapPoint_1.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint);
		}
	}

	[CompilerGenerated]
	private sealed class Class1376
	{
		public ISnapPoint isnapPoint_0;

		public bool method_0(ISnapPoint isnapPoint_1)
		{
			return isnapPoint_1.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint);
		}
	}

	[NonSerialized]
	private RectangleF mBoundingBox = RectangleF.Null;

	[NonSerialized]
	private UnitPoint mCenter = UnitPoint.Null;

	[NonSerialized]
	private double mArea = double.PositiveInfinity;

	[NonSerialized]
	private List<UnitPoint> mPolylinePoints = new List<UnitPoint>();

	[NonSerialized]
	private List<UnitPoint> _mPolylinePointsAll = new List<UnitPoint>();

	public JointToolParameter JointToolParameter => (JointToolParameter)ShapeParam;

	public UnitPoint DistanceOffset
	{
		get
		{
			return mOffset;
		}
		set
		{
			mOffset = value;
		}
	}

	public UnitPoint FirstShapePoint
	{
		get
		{
			if (mFirstShapePoint.IsNull)
			{
				mFirstShapePoint = JointToolParameter.DrawingObjects[0].ShapeParam.Points[0];
			}
			if (!_geometryOffset.IsZero)
			{
				return mFirstShapePoint + _geometryOffset;
			}
			return mFirstShapePoint;
		}
		set
		{
			mFirstShapePoint = value;
		}
	}

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.JoinTool;

	public override int MaxDrawingPoints => -1;

	public override bool IsCloseShape => false;

	public RectangleF BoundingBox
	{
		get
		{
			if (mBoundingBox.IsNull)
			{
				SetBoundingBox();
			}
			if (!_geometryOffset.IsNaN && !_geometryOffset.IsZero)
			{
				return new RectangleF(mBoundingBox.X + _geometryOffset.XWhole, mBoundingBox.Y + _geometryOffset.YWhole, mBoundingBox.Width, mBoundingBox.Height);
			}
			return mBoundingBox;
		}
		set
		{
			mBoundingBox = value;
		}
	}

	public UnitPoint CenterOfGravityPoint
	{
		get
		{
			if (mCenter.IsNull)
			{
				SetCenterOfGravity();
			}
			if (!_geometryOffset.IsZero)
			{
				return mCenter + _geometryOffset;
			}
			return mCenter;
		}
		set
		{
			mCenter = value;
		}
	}

	public double BoundingArea
	{
		get
		{
			if (mArea.IsNull())
			{
				SetArea();
			}
			return mArea;
		}
		set
		{
			mArea = value;
		}
	}

	public List<UnitPoint> PolylinePoints
	{
		get
		{
			if (mPolylinePoints.Count == 0)
			{
				mPolylinePoints.AddRange(GetPolylinePoints(isAllPoints: false));
			}
			if (!_geometryOffset.IsZero)
			{
				return mPolylinePoints.Select((UnitPoint unitPoint_0) => unitPoint_0 + _geometryOffset).ToList();
			}
			return mPolylinePoints;
		}
		set
		{
			mPolylinePoints = value;
			FirstShapePoint = mPolylinePoints.ElementAtOrDefault(0);
		}
	}

	public List<UnitPoint> PolylinePointsDirect
	{
		get
		{
			if (mPolylinePoints.Count == 0)
			{
				mPolylinePoints.AddRange(GetPolylinePoints(isAllPoints: false));
			}
			return mPolylinePoints;
		}
	}

	public List<UnitPoint> PolylinePointsAll
	{
		get
		{
			return _mPolylinePointsAll;
		}
		set
		{
			_mPolylinePointsAll = value;
		}
	}

	public RectangleF CurrentLocation => BoundingBox;

	private JoinTool(JointToolParameter jointToolParameter_0)
	{
		ShapeParam = jointToolParameter_0;
	}

	[ProtoAfterDeserialization]
	private void method_0()
	{
		if (mPolylinePoints == null)
		{
			mPolylinePoints = new List<UnitPoint>();
		}
		if (_mPolylinePointsAll == null)
		{
			_mPolylinePointsAll = new List<UnitPoint>();
		}
	}

	public static JoinTool GetJoinTool(JointToolParameter jointToolParameter_0)
	{
		return new JoinTool(jointToolParameter_0);
	}

	public List<UnitPoint> GetContinuousPoints(bool bool_0)
	{
		List<UnitPoint> list_0 = new List<UnitPoint>();
		JointToolParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			list_0.AddRange(idrawObject_0.GetPolylinePoints(bool_0));
		});
		return list_0;
	}

	protected override IDrawObject CloneMembers()
	{
		JointToolParameter jointToolParameter_0 = new JointToolParameter();
		JointToolParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			IDrawObject item = idrawObject_0.Clone();
			jointToolParameter_0.DrawingObjects.Add(item);
		});
		JoinTool joinTool = new JoinTool(jointToolParameter_0);
		joinTool.FamilyId = FamilyId;
		joinTool.BoundingArea = BoundingArea;
		joinTool.CenterOfGravityPoint = CenterOfGravityPoint - GeometryOffset;
		joinTool.GeometryOffset = GeometryOffset;
		joinTool.OperationMode = OperationMode;
		return joinTool;
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		throw new Exception("The method or operation is not implemented.");
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		JointToolParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			IDrawObject drawObject = idrawObject_0.Clone();
			if (!GeometryOffset.IsZero)
			{
				drawObject.ShapeParam.AddOffset(GeometryOffset);
			}
			if (drawObject.ObjectType == CommonEnums.eShape.Spline && IsSelected)
			{
				bool isSelected = drawObject.IsSelected;
				drawObject.IsSelected = true;
				drawObject.DrawShape(colorType, canvas);
				drawObject.IsSelected = isSelected;
			}
			else
			{
				drawObject.DrawShape(colorType, canvas);
			}
		});
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		JointToolParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			IDrawObject drawObject = idrawObject_0.Clone();
			if (!GeometryOffset.IsZero)
			{
				drawObject.ShapeParam.AddOffset(GeometryOffset);
			}
			if (drawObject.ObjectType == CommonEnums.eShape.Spline && IsSelected)
			{
				bool isSelected = drawObject.IsSelected;
				drawObject.IsSelected = true;
				drawObject.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
				drawObject.IsSelected = isSelected;
			}
			else
			{
				drawObject.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
			}
		});
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		JointToolParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.QuickDrawShape(canvas);
		});
	}

	public override string GetInfoAsString()
	{
		return "Join Tool : Total " + JointToolParameter.DrawingObjects.Count + " Objects";
	}

	public RectangleF GetBoundingRectangle()
	{
		RectangleF rectangleF = JointToolParameter.DrawingObjects[0].GetBoundingRect();
		for (int i = 1; i < JointToolParameter.DrawingObjects.Count; i++)
		{
			rectangleF = RectangleF.Union(rectangleF, JointToolParameter.DrawingObjects[i].GetBoundingRect());
		}
		return rectangleF;
	}

	public override RectangleF GetRectangle()
	{
		return GetBoundingRectangle();
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_5(JointToolParameter.DrawingObjects);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		List<IDrawObject> drawingObjects = JointToolParameter.DrawingObjects;
		int num = 0;
		while (true)
		{
			if (num < drawingObjects.Count)
			{
				IDrawObject drawObject = drawingObjects[num];
				bool pointInShape;
				if (!(pointInShape = drawObject.GetPointInShape(canvas, point)) && drawObject.ObjectType == CommonEnums.eShape.Spline)
				{
					bool isSelected = drawObject.IsSelected;
					drawObject.IsSelected = true;
					pointInShape = drawObject.GetPointInShape(canvas, point);
					drawObject.IsSelected = isSelected;
				}
				if (pointInShape)
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		if (canvas == null)
		{
			throw new ArgumentNullException("canvas");
		}
		PointToEdit = -1;
		int num = 0;
		while (true)
		{
			if (num < JointToolParameter.DrawingObjects.Count)
			{
				PointToEdit = JointToolParameter.DrawingObjects[num].IsHitPoint(canvas, pointToCheck);
				if (PointToEdit >= 0)
				{
					break;
				}
				num++;
				continue;
			}
			return PointToEdit;
		}
		return PointToEdit;
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
		{
			List<UnitPoint> list2 = new List<UnitPoint>(JointToolParameter.DrawingObjects[i].GetPolylinePoints(isAllPoints));
			if (i == 0)
			{
				list.AddRange(list2);
				continue;
			}
			bool flag = false;
			if (smethod_0(list[list.Count - 1], list2[0]))
			{
				flag = true;
			}
			else if (smethod_0(list[list.Count - 1], list2[list2.Count - 1]))
			{
				list2.Reverse();
				flag = true;
			}
			else if (smethod_0(list[0], list2[0]))
			{
				list.Reverse();
				flag = true;
			}
			else if (smethod_0(list[0], list2[list2.Count - 1]))
			{
				list.Reverse();
				list2.Reverse();
				flag = true;
			}
			if (flag)
			{
				list2.RemoveAt(0);
			}
			list.AddRange(list2);
		}
		list.Reverse();
		return list.ToArray();
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		List<UnitPoint> list = new List<UnitPoint>();
		for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
		{
			List<UnitPoint> list2 = new List<UnitPoint>(JointToolParameter.DrawingObjects[i].GetPolyLinePointsForDirection());
			if (i == 0)
			{
				list.AddRange(list2);
				continue;
			}
			bool flag = false;
			if (smethod_0(list[list.Count - 1], list2[0]))
			{
				flag = true;
			}
			else if (smethod_0(list[list.Count - 1], list2[list2.Count - 1]))
			{
				list2.Reverse();
				flag = true;
			}
			else if (smethod_0(list[0], list2[0]))
			{
				list.Reverse();
				flag = true;
			}
			else if (smethod_0(list[0], list2[list2.Count - 1]))
			{
				list.Reverse();
				list2.Reverse();
				flag = true;
			}
			if (flag)
			{
				list2.RemoveAt(0);
			}
			list.AddRange(list2);
		}
		list.Reverse();
		return list.ToArray();
	}

	private static bool smethod_0(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		if (Convert.ToInt32(unitPoint_0.X) == Convert.ToInt32(unitPoint_1.X))
		{
			return Convert.ToInt32(unitPoint_0.Y) == Convert.ToInt32(unitPoint_1.Y);
		}
		return false;
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
		{
			JointToolParameter.DrawingObjects[i].RotateShape(degree, referencePoint);
		}
		mBoundingBox = RectangleF.Null;
		if (!mCenter.IsNull && !mCenter.IsZero)
		{
			mCenter = PointHelper.GetRotatedPoint(mCenter, referencePoint, degree);
		}
		mFirstShapePoint = UnitPoint.Null;
		JointToolParameter.SetDirty(isDirty: true);
	}

	public override UnitPoint GetCenterPoint()
	{
		double num = 0.0;
		double num2 = 0.0;
		UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
		int num3 = polylinePoints.Length - 1;
		for (int i = 0; i < num3; i++)
		{
			num += polylinePoints[i].X;
			num2 += polylinePoints[i].Y;
		}
		return new UnitPoint(num / (double)num3, num2 / (double)num3);
	}

	public override Entity GetDXFEntity()
	{
		return method_11(JointToolParameter.DrawingObjects);
	}

	public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		JointToolParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.GetGCodeEntity(sr, hasBevelLead);
		});
	}

	public List<IDrawObject> GetDrawingObjects()
	{
		return JointToolParameter.DrawingObjects.ToList();
	}

	public bool IsPointOnOrInside(UnitPoint unitPoint_0, bool bool_0, double double_0 = 0.0001)
	{
		for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
		{
			IDrawObject drawObject = JointToolParameter.DrawingObjects[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool = (CurveTool)drawObject;
				if (ArcHelper.IsPointInCurve(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle, unitPoint_0, double_0, curveTool.CurveParam.Direction))
				{
					return true;
				}
				continue;
			}
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool = (LineTool)drawObject;
				if (LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint_0, double_0))
				{
					return true;
				}
				continue;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleTool circleTool = (CircleTool)drawObject;
				if (CircleHelper.IsPointInCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint_0, double_0))
				{
					return true;
				}
				continue;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = (ArcTool)drawObject;
				if (ArcHelper.IsPointInArc(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle, arcTool.ArcParam.EndAngle, unitPoint_0, double_0))
				{
					return true;
				}
				continue;
			}
			}
			UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(bool_0);
			List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool_0: true);
			if (lines.Cast<LineTool>().Any((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, double_0)))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPointOn(UnitPoint unitPoint_0, bool bool_0, double double_0 = 0.001)
	{
		for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
		{
			IDrawObject drawObject = JointToolParameter.DrawingObjects[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool = (CurveTool)drawObject;
				if (ArcHelper.IsPointInCurve(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle, unitPoint_0, double_0, curveTool.CurveParam.Direction))
				{
					return true;
				}
				continue;
			}
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool = (LineTool)drawObject;
				if (LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint_0, double_0))
				{
					return true;
				}
				continue;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleTool circleTool = (CircleTool)drawObject;
				if (CircleHelper.IsPointInCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint_0, double_0))
				{
					return true;
				}
				continue;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = (ArcTool)drawObject;
				if (ArcHelper.IsPointInArc(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle.RoundToThreePrecision(), arcTool.ArcParam.EndAngle.RoundToThreePrecision(), unitPoint_0, double_0))
				{
					return true;
				}
				continue;
			}
			}
			UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(bool_0);
			List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool_0: true);
			if (lines.Cast<LineTool>().Any((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, double_0)))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPointOnOrInside(UnitPoint unitPoint_0)
	{
		return IsPointOnOrInside(unitPoint_0, bool_0: false);
	}

	private static double smethod_1(double double_0, double double_1)
	{
		if (!(double_0 < double_1))
		{
			return double_1;
		}
		return double_0;
	}

	private static double smethod_2(double double_0, double double_1)
	{
		if (!(double_0 > double_1))
		{
			return double_1;
		}
		return double_0;
	}

	public override double Area()
	{
		if (JointToolParameter.DrawingObjects.Count != 1)
		{
			return method_2();
		}
		return JointToolParameter.DrawingObjects[0].Area();
	}

	public double GetNetArea()
	{
		if (JointToolParameter.DrawingObjects.Count != 1)
		{
			return method_1();
		}
		return JointToolParameter.DrawingObjects[0].Area();
	}

	private double method_1()
	{
		List<IDrawObject> drawingObjects = JointToolParameter.DrawingObjects;
		List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
		ShapeHelper.ConnectShapes(ref list_);
		IEnumerable<UnitPoint> enumerable = ShapeHelper.GetShapePoints(list_);
		IEnumerable<UnitPoint> ienumerable_ = (enumerable.First().IsEqual(enumerable.Last()) ? enumerable.Take(enumerable.Count() - 1) : enumerable);
		CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(ienumerable_);
		if (direction == CommonEnums.eArc3PDirection.kCCW)
		{
			enumerable = enumerable.Reverse();
		}
		List<UnitPoint> list = enumerable.ToList();
		list.Add(enumerable.First());
		double num = 0.0;
		for (int i = 1; i < list.Count; i++)
		{
			num += (list[i].X - list[i - 1].X) * (list[i - 1].Y + list[i].Y);
		}
		return Math.Abs(num * 0.5);
	}

	private double method_2()
	{
		int count = PolylinePoints.Count;
		double num = 0.0;
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % count;
			num += PolylinePoints[i].X * PolylinePoints[index].Y;
			num -= PolylinePoints[i].Y * PolylinePoints[index].X;
		}
		num /= 2.0;
		mIsCogAreaPositive = num >= 0.0;
		if (!(num < 0.0))
		{
			return num;
		}
		return 0.0 - num;
	}

	private UnitPoint method_3()
	{
		double num = 0.0;
		double num2 = 0.0;
		int count = PolylinePoints.Count;
		double num3;
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % count;
			num3 = PolylinePoints[i].X * PolylinePoints[index].Y - PolylinePoints[index].X * PolylinePoints[i].Y;
			num += (PolylinePoints[i].X + PolylinePoints[index].X) * num3;
			num2 += (PolylinePoints[i].Y + PolylinePoints[index].Y) * num3;
		}
		double boundingArea = BoundingArea;
		boundingArea = (mIsCogAreaPositive ? boundingArea : (0.0 - boundingArea));
		boundingArea *= 6.0;
		num3 = 1.0 / boundingArea;
		num *= num3;
		num2 *= num3;
		return new UnitPoint(num, num2);
	}

	public override UnitPoint CenterOfGravity()
	{
		if (JointToolParameter.DrawingObjects.Count != 1)
		{
			return method_3();
		}
		return JointToolParameter.DrawingObjects[0].CenterOfGravity();
	}

	public static JoinTool CreateJoinToolFromDrawObject(IDrawObject idrawObject_0)
	{
		JointToolParameter jointToolParameter = new JointToolParameter();
		jointToolParameter.DrawingObjects.Add(idrawObject_0);
		JoinTool joinTool = (JoinTool)ShapeFactory.CreateShape(CommonEnums.eShape.JoinTool, jointToolParameter);
		joinTool.OperationMode = idrawObject_0.OperationMode;
		return joinTool;
	}

	public static JoinTool CreateJoinToolFromShapes(List<IDrawObject> list_0)
	{
		if (list_0.Count == 0)
		{
			return null;
		}
		JointToolParameter jointToolParameter_0 = new JointToolParameter();
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			IDrawObject item = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_0);
			jointToolParameter_0.DrawingObjects.Add(item);
		});
		JoinTool joinTool = (JoinTool)ShapeFactory.CreateShape(CommonEnums.eShape.JoinTool, jointToolParameter_0);
		joinTool.OperationMode = list_0[0].OperationMode;
		joinTool.MarkingGroupId = list_0[0].MarkingGroupId;
		return joinTool;
	}

	public static JoinTool CreateJoinToolFromShapes(List<IDrawObject> list_0, bool bool_0)
	{
		if (!bool_0)
		{
			return CreateJoinToolFromShapes(list_0);
		}
		if (list_0.Count == 0)
		{
			return null;
		}
		JointToolParameter jointToolParameter_0 = new JointToolParameter();
		List<IDrawObject> list = list_0.CloneWithSameId();
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			jointToolParameter_0.DrawingObjects.Add(idrawObject_0);
		});
		JoinTool joinTool = (JoinTool)ShapeFactory.CreateShape(CommonEnums.eShape.JoinTool, jointToolParameter_0);
		joinTool.OperationMode = list_0[0].OperationMode;
		return joinTool;
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		if (type == CommonEnums.eNearestPointType.NearestMidPoint)
		{
			list.AddRange(JointToolParameter.DrawingObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.GetNearestPointOnShape(referencePoint, type)));
			return PointHelper.GetNearestPoint(referencePoint, list);
		}
		return default;
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	public override UnitPoint Minimum()
	{
		UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
		return new UnitPoint(polylinePoints.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), polylinePoints.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public override UnitPoint Maximum()
	{
		UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
		return new UnitPoint(polylinePoints.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), polylinePoints.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		List<IDrawObject> drawingObjects = JointToolParameter.DrawingObjects;
		for (int i = 0; i < drawingObjects.Count; i++)
		{
			IDrawObject drawObject = drawingObjects[i];
			if (drawObject == null)
			{
				continue;
			}
			List<ISnapPoint> snapPoints = drawObject.GetSnapPoints(snapPointMode, canvas, snapPointSettings, mousePoint, newDrawingObject);
			if (snapPoints.IsNullOrEmpty())
			{
				continue;
			}
			for (int j = 0; j < snapPoints.Count; j++)
			{
				ISnapPoint isnapPoint_0 = snapPoints[j];
				if (!list.Exists((ISnapPoint snapPoint) => snapPoint.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint)))
				{
					list.Add(isnapPoint_0);
				}
			}
		}
		return list;
	}

	protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		List<IDrawObject> drawingObjects = JointToolParameter.DrawingObjects;
		for (int i = 0; i < drawingObjects.Count; i++)
		{
			IDrawObject drawObject = drawingObjects[i];
			if (drawObject == null)
			{
				continue;
			}
			List<ISnapPoint> snapPoints = drawObject.GetSnapPoints(CommonEnums.SnapPointMode.NonCalculative, canvas, snapPointSettings, mousePoint, newDrawingObject);
			if (snapPoints.IsNullOrEmpty())
			{
				continue;
			}
			for (int j = 0; j < snapPoints.Count; j++)
			{
				ISnapPoint isnapPoint_0 = snapPoints[j];
				if (!list.Exists((ISnapPoint snapPoint) => snapPoint.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint)))
				{
					list.Add(isnapPoint_0);
				}
			}
		}
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
	}

	private void method_4()
	{
		_mPolylinePointsAll.Clear();
		_mPolylinePointsAll.AddRange(GetPolylinePoints(isAllPoints: true));
	}

	private void method_5()
	{
		mPolylinePoints.Clear();
		mPolylinePoints.AddRange(GetPolylinePoints(isAllPoints: false));
	}

	public void SetBoundingBox()
	{
		mBoundingBox = GetBoundingRectangle();
	}

	public void SetArea()
	{
		mArea = Area();
	}

	public void SetCenterOfGravity()
	{
		mCenter = CenterOfGravity();
	}


	public RectangleF GetLocation()
	{
		if (JointToolParameter.DrawingObjects.Count == 0)
		{
			return RectangleF.Empty;
		}
		IDrawObject drawObject = JointToolParameter.DrawingObjects[0];
		UnitPoint unitPoint = drawObject.Minimum();
		UnitPoint unitPoint2 = drawObject.Maximum();
		double xWhole = unitPoint.XWhole;
		double yWhole = unitPoint.YWhole;
		double xWhole2 = unitPoint2.XWhole;
		double yWhole2 = unitPoint2.YWhole;
		for (int i = 1; i < JointToolParameter.DrawingObjects.Count; i++)
		{
			drawObject = JointToolParameter.DrawingObjects[i];
			UnitPoint unitPoint3 = drawObject.Minimum();
			UnitPoint unitPoint4 = drawObject.Maximum();
			if (unitPoint3.XWhole < xWhole)
			{
				xWhole = unitPoint3.XWhole;
			}
			if (unitPoint3.YWhole < yWhole)
			{
				yWhole = unitPoint3.YWhole;
			}
			if (unitPoint4.XWhole > xWhole2)
			{
				xWhole2 = unitPoint4.XWhole;
			}
			if (unitPoint4.YWhole > yWhole2)
			{
				yWhole2 = unitPoint4.YWhole;
			}
		}
		return new RectangleF(xWhole, yWhole, xWhole2 - xWhole, yWhole2 - yWhole);
	}

	public override EntityObject GetNetDXFEntity()
	{
		return method_6(JointToolParameter.DrawingObjects, bool_0: false);
	}

	private EntityObject method_6(List<IDrawObject> list_0, bool bool_0)
	{
		string markgroupIdInCommentFormat = GetMarkgroupIdInCommentFormat(MarkingGroupId);
		List<IDrawObject> list_1 = method_7(list_0);
		ShapeHelper.ArrangeShapesInStartEndFormat(ref list_1);
		List<Polyline2DVertex> list = list_1.Select((IDrawObject idrawObject_0) => method_8(idrawObject_0, bool_0: true)).ToList();
		list.Add(method_8(list_1.Last(), bool_0: false));
		Polyline2D lwPolyline = new Polyline2D(list, bool_0);
		lwPolyline.Color = new AciColor(OperationMode.ToColorCode());
		lwPolyline.SetDxfComment(markgroupIdInCommentFormat);
		return lwPolyline;
	}

	private List<IDrawObject> method_7(List<IDrawObject> list_0)
	{
		return ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list_0);
	}

	private Polyline2DVertex method_8(IDrawObject idrawObject_0, bool bool_0)
	{
		if (!bool_0)
		{
			UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
			return new Polyline2DVertex(endPoint.X, endPoint.Y);
		}
		UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
		switch (idrawObject_0.ObjectType)
		{
		default:
			return new Polyline2DVertex(startPoint.X, startPoint.Y);
		case CommonEnums.eShape.Curve:
		{
			double double_ = method_10(idrawObject_0);
			return new Polyline2DVertex(startPoint.X, startPoint.Y, method_9(double_));
		}
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Arc2:
		case CommonEnums.eShape.Arc3:
		{
			double double_ = method_10(idrawObject_0);
			return new Polyline2DVertex(startPoint.X, startPoint.Y, method_9(double_));
		}
		}
	}

	private double method_9(double double_0)
	{
		return Math.Tan(ConversionHelper.DegressToRadians(double_0 / 4.0));
	}

	private double method_10(IDrawObject idrawObject_0)
	{
		switch (idrawObject_0.ObjectType)
		{
		default:
			return 0.0;
		case CommonEnums.eShape.Curve:
		{
			CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
			return curveParam.SweepAngle;
		}
		case CommonEnums.eShape.Arc2:
		case CommonEnums.eShape.Arc3:
			return (idrawObject_0 as Arc3Tool).Arc3Param.SweepAngle;
		case CommonEnums.eShape.Arc:
			return (idrawObject_0 as ArcTool).ArcParam.SweepAngle;
		}
	}

	private Entity method_11(List<IDrawObject> list_0)
	{
		string text = "0";
		LWPolyLine lWPolyLine = new LWPolyLine(text, OperationMode.ToColorCode());
		List<IDrawObject> list = method_7(list_0);
		foreach (IDrawObject item in list)
		{
			lWPolyLine.AddVertex(method_12(text, item, bool_0: true));
		}
		lWPolyLine.AddVertex(method_12(text, list.Last(), bool_0: true));
		return lWPolyLine;
	}

	private Vertex method_12(string string_0, IDrawObject idrawObject_0, bool bool_0)
	{
		if (bool_0)
		{
			UnitPoint unitPoint = idrawObject_0.ShapeParam.Points.First();
			return new Vertex(unitPoint.X, unitPoint.Y, string_0);
		}
		UnitPoint unitPoint2 = idrawObject_0.ShapeParam.Points.Last();
		switch (idrawObject_0.ObjectType)
		{
		default:
			return new Vertex(unitPoint2.X, unitPoint2.Y, string_0);
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Arc2:
		case CommonEnums.eShape.Arc3:
		{
			double double_ = method_10(idrawObject_0);
			return new Vertex(unitPoint2.X, unitPoint2.Y, string_0, method_9(double_));
		}
		}
	}

	[CompilerGenerated]
	private UnitPoint method_13(UnitPoint unitPoint_0)
	{
		return unitPoint_0 + _geometryOffset;
	}

	[CompilerGenerated]
	private static double smethod_3(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_4(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_5(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_6(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private Polyline2DVertex method_14(IDrawObject idrawObject_0)
	{
		return method_8(idrawObject_0, bool_0: true);
	}
}
