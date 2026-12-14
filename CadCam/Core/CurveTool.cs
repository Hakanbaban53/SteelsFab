using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class CurveTool : IDrawObject
{
	public CurveParameter CurveParam => (CurveParameter)ShapeParam;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Curve;

	public override int MaxDrawingPoints => 5;

	public override bool IsCloseShape => false;

	public static CurveTool GetCurve(CurveParameter curveParameter_0)
	{
		CurveTool curveTool = new CurveTool(curveParameter_0);
		curveParameter_0.CloneExtraPropertiesTo(curveTool.CurveParam);
		return curveTool;
	}

	public static CurveTool GetCurve(UnitPoint unitPoint_0)
	{
		return new CurveTool(unitPoint_0);
	}

	private CurveTool(CurveParameter curveParameter_0)
	{
		ShapeParam = new CurveParameter(curveParameter_0);
	}

	private CurveTool(UnitPoint unitPoint_0)
	{
		ShapeParam = new CurveParameter(unitPoint_0, 0.0);
	}

	protected override IDrawObject CloneMembers()
	{
		CurveTool curve = GetCurve(CurveParam);
		curve.CurveParam.OriginalDrawing = CurveParam.OriginalDrawing;
		return curve;
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		if (PointToDraw >= 4)
		{
			return CommonEnums.eDrawObjectMouseDown.Done;
		}
		return CommonEnums.eDrawObjectMouseDown.Continue;
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		CurveParameter curveParam = CurveParam;
		if (CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
		{
			SteelsCAM.CadCam.WPFCanvas.Display.DrawArc(curveParam.EndPoint.DrawingPoint, curveParam.StartPoint.DrawingPoint, curveParam.Radius, CommonEnums.eArc3PDirection.kCCW, curveParam.SweepAngle, colorType);
		}
		SteelsCAM.CadCam.WPFCanvas.Display.DrawArc(curveParam.StartPoint.DrawingPoint, curveParam.EndPoint.DrawingPoint, curveParam.Radius, curveParam.Direction, curveParam.SweepAngle, colorType);
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		if (CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
		{
			SteelsCAM.CadCam.Directx2D.Display.Instance.DrawArc(target, lineBrush, strokeStyle, strokeWidth, CurveParam.EndPoint, CurveParam.StartPoint, (float)CurveParam.Radius, (float)CurveParam.SweepAngle);
		}
		else
		{
			SteelsCAM.CadCam.Directx2D.Display.Instance.DrawArc(target, lineBrush, strokeStyle, strokeWidth, CurveParam.StartPoint, CurveParam.EndPoint, (float)CurveParam.Radius, (float)CurveParam.SweepAngle);
		}
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		CurveParameter curveParam = CurveParam;
		if (CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
		{
			SteelsCAM.CadCam.WPFCanvas.Display.QuickDrawArc(curveParam.EndPoint.DrawingPoint, curveParam.StartPoint.DrawingPoint, curveParam.Radius, CommonEnums.eArc3PDirection.kCCW, curveParam.SweepAngle);
		}
		SteelsCAM.CadCam.WPFCanvas.Display.QuickDrawArc(curveParam.StartPoint.DrawingPoint, curveParam.EndPoint.DrawingPoint, curveParam.Radius, curveParam.Direction, curveParam.SweepAngle);
	}

	public override string GetInfoAsString()
	{
		return string.Format(CustomResourceManager.GetUIMessage("CURVE") + ": " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("START_POINT") + "={2} : {3} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={4} : {5} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={6} | SA={7} - {8} | Direction: {9} ", CurveParam.CenterPoint.Point.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), CurveParam.CenterPoint.Point.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), CurveParam.StartPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), CurveParam.StartPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), CurveParam.EndPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), CurveParam.EndPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), CurveParam.Radius.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), CurveParam.StartAngle.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), CurveParam.EndAngle.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), CurveParam.Direction);
	}

	public override RectangleF GetRectangle()
	{
		return ScreenUtils.GetRect(CurveParam.StartPoint, CurveParam.EndPoint, CurveParam.StartAngle, CurveParam.EndAngle, CurveParam.CenterPoint, CurveParam.Radius, CurveParam.Direction);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.GetEnvelope(CurveParam);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		return ArcHelper.IsPointInCurve(CurveParam.CenterPoint, CurveParam.Radius, CurveParam.StartAngle, CurveParam.EndAngle, point, canvas.CoOrdinateSys.GetHitWidth(), CurveParam.Direction);
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		PointToEdit = -1;
		if (CircleHelper.PointInPoint(CurveParam.StartPoint, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
		{
			PointToEdit = 2;
			return PointToEdit;
		}
		if (CircleHelper.PointInPoint(CurveParam.EndPoint, pointToCheck, canvas.CoOrdinateSys.GetHitWidth()))
		{
			PointToEdit = 3;
			return PointToEdit;
		}
		if (PointToEdit == -1 && ArcHelper.IsPointInCurve(CurveParam.CenterPoint, CurveParam.Radius, CurveParam.StartAngle, CurveParam.EndAngle, pointToCheck, canvas.CoOrdinateSys.GetHitWidth(), CurveParam.Direction))
		{
			PointToEdit = 1;
			return PointToEdit;
		}
		return PointToEdit;
	}

	public override UnitPoint GetCenterPoint()
	{
		return CurveParam.CenterPoint;
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
		UnitPoint[] array2 = ShapeParam.Points.ToArray();
		if (CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
		{
			array2 = array2.Reverse().ToArray();
		}
		for (int i = 0; i < array2.Length; i++)
		{
			ref UnitPoint reference = ref array[i];
			reference = PointHelper.GetRotatedPoint(array2[i], referencePoint, degree);
		}
		ShapeParam.Points = array;
		UnitPoint unitPoint_ = array[0];
		UnitPoint unitPoint_2 = array[1];
		UnitPoint unitPoint_3 = array[2];
		CurveParam.StartAngle = LineHelper.LineAngle(unitPoint_2, unitPoint_);
		CurveParam.EndAngle = LineHelper.LineAngle(unitPoint_2, unitPoint_3);
	}

	public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
	{
		UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
		for (int i = 1; i <= ShapeParam.Points.Length; i++)
		{
			ref UnitPoint reference = ref array[i - 1];
			reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
		}
		CurveParam.Radius = PointHelper.Distance(array[0], array[1]);
		ShapeParam.Points = array;
	}

	public UnitPoint[] GetPolylinePointsBackup(bool bool_0)
	{
		double x = CurveParam.CenterPoint.X;
		double y = CurveParam.CenterPoint.Y;
		double radius = CurveParam.Radius;
		List<UnitPoint> list = new List<UnitPoint>();
		int num = 8;
		double num2 = Math.Abs(CurveParam.StartAngle - CurveParam.EndAngle);
		if (bool_0)
		{
			num = (int)num2;
		}
		double num3 = Math.Round(num2);
		num3 = ((num3 == 0.0) ? 1.0 : num3);
		double num4 = num3 / (double)(num - 2) * (Math.PI / 180.0);
		if (num4 < 0.0)
		{
			num4 = 1.0;
		}
		double num5 = CurveParam.StartAngle * (Math.PI / 180.0);
		double num6 = CurveParam.EndAngle * (Math.PI / 180.0);
		UnitPoint item = new UnitPoint
		{
			X = Math.Cos(num5) * radius + x,
			Y = Math.Sin(num5) * radius + y
		};
		list.Add(item);
		if (CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
		{
			if (CurveParam.StartAngle < CurveParam.EndAngle)
			{
				num6 = 0.0;
			}
			for (double num7 = num5 - num4; num7 > num6; num7 -= num4)
			{
				item = new UnitPoint
				{
					X = Math.Cos(num7) * radius + x,
					Y = Math.Sin(num7) * radius + y
				};
				list.Add(item);
			}
			if (CurveParam.StartAngle < CurveParam.EndAngle)
			{
				num6 = CurveParam.EndAngle * (Math.PI / 180.0);
				for (double num8 = Math.PI * 2.0; num8 > num6; num8 -= num4)
				{
					item = new UnitPoint
					{
						X = Math.Cos(num8) * radius + x,
						Y = Math.Sin(num8) * radius + y
					};
					list.Add(item);
				}
			}
		}
		else
		{
			if (CurveParam.EndAngle < CurveParam.StartAngle)
			{
				num6 = Math.PI * 2.0;
			}
			for (double num9 = num5 + num4; num9 < num6; num9 += num4)
			{
				item = new UnitPoint
				{
					X = Math.Cos(num9) * radius + x,
					Y = Math.Sin(num9) * radius + y
				};
				list.Add(item);
			}
			if (CurveParam.EndAngle < CurveParam.StartAngle)
			{
				num6 = CurveParam.EndAngle * (Math.PI / 180.0);
				for (double num10 = 0.0; num10 < num6; num10 += num4)
				{
					item = new UnitPoint
					{
						X = Math.Cos(num10) * radius + x,
						Y = Math.Sin(num10) * radius + y
					};
					list.Add(item);
				}
			}
		}
		item = new UnitPoint
		{
			X = Math.Cos(num6) * radius + x,
			Y = Math.Sin(num6) * radius + y
		};
		list.Add(item);
		if (list.Count <= 2)
		{
			return list.ToArray();
		}
		UnitPoint unitPoint_ = LineHelper.LineMidpoint(list[1], list[2]);
		double num11 = Math.Abs(PointHelper.Distance(unitPoint_, CurveParam.CenterPoint));
		double num12 = CurveParam.Radius * CurveParam.Radius / num11 - CurveParam.Radius;
		List<UnitPoint> list2 = new List<UnitPoint>();
		int num13 = list.Count - 1;
		for (int i = 1; i < num13; i++)
		{
			UnitPoint unitPoint = list[i] - CurveParam.CenterPoint;
			double double_ = num12 * unitPoint.X / CurveParam.Radius;
			double double_2 = num12 * unitPoint.Y / CurveParam.Radius;
			list2.Add(list[i] + new UnitPoint(double_, double_2));
		}
		list2.Insert(0, list.First());
		list2.Add(list.Last());
		return list2.ToArray();
	}

	public UnitPoint[] GetPolylinePoints_back(bool bool_0)
	{
		double x = CurveParam.CenterPoint.X;
		double y = CurveParam.CenterPoint.Y;
		double radius = CurveParam.Radius;
		double num = CurveParam.StartAngle;
		double num2 = CurveParam.EndAngle;
		if (num < 0.0)
		{
			num += 360.0;
		}
		if (num2 < 0.0)
		{
			num2 += 360.0;
		}
		num %= 360.0;
		num2 %= 360.0;
		List<UnitPoint> list = new List<UnitPoint>();
		int num3 = 8;
		double num4 = Math.Abs(num - num2);
		if (bool_0)
		{
			num3 = (int)num4;
		}
		double num5 = Math.Round(num4);
		num5 = ((num5 == 0.0) ? 1.0 : num5);
		double num6 = num5 / (double)(num3 - 2) * (Math.PI / 180.0);
		if (num6 < 0.0)
		{
			num6 = 1.0;
		}
		double num7 = num * (Math.PI / 180.0);
		double num8 = num2 * (Math.PI / 180.0);
		UnitPoint item = new UnitPoint
		{
			X = Math.Cos(num7) * radius + x,
			Y = Math.Sin(num7) * radius + y
		};
		list.Add(item);
		if (CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
		{
			if (num < num2)
			{
				for (double num9 = num7 - num6; num9 >= 0.0; num9 -= num6)
				{
					item = new UnitPoint
					{
						X = Math.Cos(num9) * radius + x,
						Y = Math.Sin(num9) * radius + y
					};
					list.Add(item);
				}
				for (double num10 = Math.PI * 2.0 - num6; num10 > num8; num10 -= num6)
				{
					item = new UnitPoint
					{
						X = Math.Cos(num10) * radius + x,
						Y = Math.Sin(num10) * radius + y
					};
					list.Add(item);
				}
			}
			else
			{
				for (double num11 = num7 - num6; num11 > num8; num11 -= num6)
				{
					item = new UnitPoint
					{
						X = Math.Cos(num11) * radius + x,
						Y = Math.Sin(num11) * radius + y
					};
					list.Add(item);
				}
			}
		}
		else if (num > num2)
		{
			for (double num12 = num7 + num6; num12 <= Math.PI * 2.0; num12 += num6)
			{
				item = new UnitPoint
				{
					X = Math.Cos(num12) * radius + x,
					Y = Math.Sin(num12) * radius + y
				};
				list.Add(item);
			}
			for (double num13 = num6; num13 < num8; num13 += num6)
			{
				item = new UnitPoint
				{
					X = Math.Cos(num13) * radius + x,
					Y = Math.Sin(num13) * radius + y
				};
				list.Add(item);
			}
		}
		else
		{
			for (double num14 = num7 + num6; num14 < num8; num14 += num6)
			{
				item = new UnitPoint
				{
					X = Math.Cos(num14) * radius + x,
					Y = Math.Sin(num14) * radius + y
				};
				list.Add(item);
			}
		}
		item = new UnitPoint
		{
			X = Math.Cos(num8) * radius + x,
			Y = Math.Sin(num8) * radius + y
		};
		list.Add(item);
		if (list.Count <= 2)
		{
			return list.ToArray();
		}
		UnitPoint unitPoint_ = LineHelper.LineMidpoint(list[1], list[2]);
		double num15 = Math.Abs(PointHelper.Distance(unitPoint_, CurveParam.CenterPoint));
		double num16 = CurveParam.Radius * CurveParam.Radius / num15 - CurveParam.Radius;
		List<UnitPoint> list2 = new List<UnitPoint>();
		int num17 = list.Count - 1;
		for (int i = 1; i < num17; i++)
		{
			UnitPoint unitPoint = list[i] - CurveParam.CenterPoint;
			double double_ = num16 * unitPoint.X / CurveParam.Radius;
			double double_2 = num16 * unitPoint.Y / CurveParam.Radius;
			list2.Add(list[i] + new UnitPoint(double_, double_2));
		}
		list2.Insert(0, list.First());
		list2.Add(list.Last());
		return list2.ToArray();
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		double xWhole = CurveParam.CenterPoint.XWhole;
		double yWhole = CurveParam.CenterPoint.YWhole;
		double radius = CurveParam.Radius;
		double num = CurveParam.StartAngle;
		double num2 = CurveParam.EndAngle;
		if (num < 0.0)
		{
			num += 360.0;
		}
		if (num2 < 0.0)
		{
			num2 += 360.0;
		}
		num %= 360.0;
		num2 %= 360.0;
		List<UnitPoint> list = new List<UnitPoint>();
		double num3 = Math.Abs(CurveParam.SweepAngle);
		double num4 = num3 / 10.0;
		if (num3 < 10.0)
		{
			num4 = num3;
		}
		double num5 = num3;
		if (isAllPoints)
		{
			num4 = (int)num5;
		}
		double num6 = Math.Round(num5);
		num6 = ((num6 == 0.0) ? 1.0 : num6);
		double num7 = num6 / (num4 - 2.0) * (Math.PI / 180.0);
		if (num7 < 0.0)
		{
			num7 = Math.PI / 180.0;
		}
		double num8 = num * (Math.PI / 180.0);
		double num9 = num2 * (Math.PI / 180.0);
		UnitPoint item = new UnitPoint
		{
			X = Math.Cos(num8) * radius + xWhole,
			Y = Math.Sin(num8) * radius + yWhole
		};
		list.Add(item);
		if (CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
		{
			if (num < num2)
			{
				for (double num10 = num8 - num7; num10 >= 0.0; num10 -= num7)
				{
					item = new UnitPoint
					{
						X = Math.Cos(num10) * radius + xWhole,
						Y = Math.Sin(num10) * radius + yWhole
					};
					list.Add(item);
				}
				for (double num11 = Math.PI * 2.0 - num7; num11 > num9; num11 -= num7)
				{
					item = new UnitPoint
					{
						X = Math.Cos(num11) * radius + xWhole,
						Y = Math.Sin(num11) * radius + yWhole
					};
					list.Add(item);
				}
			}
			else
			{
				for (double num12 = num8 - num7; num12 > num9; num12 -= num7)
				{
					item = new UnitPoint
					{
						X = Math.Cos(num12) * radius + xWhole,
						Y = Math.Sin(num12) * radius + yWhole
					};
					list.Add(item);
				}
			}
		}
		else if (num > num2)
		{
			for (double num13 = num8 + num7; num13 <= Math.PI * 2.0; num13 += num7)
			{
				item = new UnitPoint
				{
					X = Math.Cos(num13) * radius + xWhole,
					Y = Math.Sin(num13) * radius + yWhole
				};
				list.Add(item);
			}
			for (double num14 = num7; num14 < num9; num14 += num7)
			{
				item = new UnitPoint
				{
					X = Math.Cos(num14) * radius + xWhole,
					Y = Math.Sin(num14) * radius + yWhole
				};
				list.Add(item);
			}
		}
		else
		{
			for (double num15 = num8 + num7; num15 < num9; num15 += num7)
			{
				item = new UnitPoint
				{
					X = Math.Cos(num15) * radius + xWhole,
					Y = Math.Sin(num15) * radius + yWhole
				};
				list.Add(item);
			}
		}
		item = new UnitPoint
		{
			X = Math.Cos(num9) * radius + xWhole,
			Y = Math.Sin(num9) * radius + yWhole
		};
		list.Add(item);
		if (list.Count <= 2)
		{
			return list.ToArray();
		}
		UnitPoint unitPoint_ = LineHelper.LineMidpoint(list[1], list[2]);
		double num16 = PointHelper.Distance(unitPoint_, CurveParam.CenterPoint);
		double num17 = CurveParam.Radius * CurveParam.Radius / num16 - CurveParam.Radius;
		List<UnitPoint> list2 = new List<UnitPoint>();
		int num18 = list.Count - 1;
		for (int i = 1; i < num18; i++)
		{
			UnitPoint unitPoint = list[i] - CurveParam.CenterPoint;
			double double_ = num17 * unitPoint.XWhole / CurveParam.Radius;
			double double_2 = num17 * unitPoint.YWhole / CurveParam.Radius;
			list2.Add(list[i] + new UnitPoint(double_, double_2));
		}
		list2.Insert(0, list.First());
		list2.Add(list.Last());
		return list2.ToArray();
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		double xWhole = CurveParam.CenterPoint.XWhole;
		double yWhole = CurveParam.CenterPoint.YWhole;
		double radius = CurveParam.Radius;
		double num = CurveParam.StartAngle;
		if (num < 0.0)
		{
			num += 360.0;
		}
		double num2 = CurveParam.EndAngle;
		if (num2 < 0.0)
		{
			num2 += 360.0;
		}
		num %= 360.0;
		num2 %= 360.0;
		List<UnitPoint> list = new List<UnitPoint>();
		double a = Math.Abs(CurveParam.SweepAngle);
		int num3 = 4;
		double num4 = Math.Round(a);
		num4 = ((num4 == 0.0) ? 1.0 : num4);
		double num5 = num4 / (double)(num3 - 2) * (Math.PI / 180.0);
		if (num5 < 0.0)
		{
			num5 = Math.PI / 180.0;
		}
		double num6 = num * (Math.PI / 180.0);
		double num7 = num2 * (Math.PI / 180.0);
		UnitPoint item = new UnitPoint
		{
			X = Math.Cos(num6) * radius + xWhole,
			Y = Math.Sin(num6) * radius + yWhole
		};
		list.Add(item);
		if (CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
		{
			if (num < num2)
			{
				for (double num8 = num6 - num5; num8 >= 0.0; num8 -= num5)
				{
					item = new UnitPoint
					{
						X = Math.Cos(num8) * radius + xWhole,
						Y = Math.Sin(num8) * radius + yWhole
					};
					list.Add(item);
				}
				for (double num9 = Math.PI * 2.0 - num5; num9 > num7; num9 -= num5)
				{
					item = new UnitPoint
					{
						X = Math.Cos(num9) * radius + xWhole,
						Y = Math.Sin(num9) * radius + yWhole
					};
					list.Add(item);
				}
			}
			else
			{
				for (double num10 = num6 - num5; num10 > num7; num10 -= num5)
				{
					item = new UnitPoint
					{
						X = Math.Cos(num10) * radius + xWhole,
						Y = Math.Sin(num10) * radius + yWhole
					};
					list.Add(item);
				}
			}
		}
		else if (num > num2)
		{
			for (double num11 = num6 + num5; num11 <= Math.PI * 2.0; num11 += num5)
			{
				item = new UnitPoint
				{
					X = Math.Cos(num11) * radius + xWhole,
					Y = Math.Sin(num11) * radius + yWhole
				};
				list.Add(item);
			}
			for (double num12 = num5; num12 < num7; num12 += num5)
			{
				item = new UnitPoint
				{
					X = Math.Cos(num12) * radius + xWhole,
					Y = Math.Sin(num12) * radius + yWhole
				};
				list.Add(item);
			}
		}
		else
		{
			for (double num13 = num6 + num5; num13 < num7; num13 += num5)
			{
				item = new UnitPoint
				{
					X = Math.Cos(num13) * radius + xWhole,
					Y = Math.Sin(num13) * radius + yWhole
				};
				list.Add(item);
			}
		}
		item = new UnitPoint
		{
			X = Math.Cos(num7) * radius + xWhole,
			Y = Math.Sin(num7) * radius + yWhole
		};
		list.Add(item);
		if (list.Count <= 2)
		{
			return list.ToArray();
		}
		UnitPoint unitPoint_ = LineHelper.LineMidpoint(list[1], list[2]);
		double num14 = PointHelper.Distance(unitPoint_, CurveParam.CenterPoint);
		double num15 = CurveParam.Radius * CurveParam.Radius / num14 - CurveParam.Radius;
		List<UnitPoint> list2 = new List<UnitPoint>();
		int num16 = list.Count - 1;
		for (int i = 1; i < num16; i++)
		{
			UnitPoint unitPoint = list[i] - CurveParam.CenterPoint;
			double double_ = num15 * unitPoint.XWhole / CurveParam.Radius;
			double double_2 = num15 * unitPoint.YWhole / CurveParam.Radius;
			list2.Add(list[i] + new UnitPoint(double_, double_2));
		}
		list2.Insert(0, list.First());
		list2.Add(list.Last());
		return list2.ToArray();
	}

	public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
	{
		CurveParameter curveParameter = OffsetHelper.OffsetCurve(CurveParam, offsetBy, isInsideOffset, closeShape);
		if (!(curveParameter.Radius < CommonConstants.MMScan))
		{
			return ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
		}
		return null;
	}

	public override UnitPoint[] OffsetEndPoints(double offsetBy)
	{
		CurveTool curveTool = (CurveTool)Clone();
		double newRadius = curveTool.CurveParam.Radius + offsetBy;
		curveTool.CurveParam.ChangeRadius(newRadius);
		return new UnitPoint[2]
		{
			curveTool.CurveParam.StartPoint,
			curveTool.CurveParam.EndPoint
		};
	}

	public override Entity GetDXFEntity()
	{
		if (CurveParam.Direction != CommonEnums.eArc3PDirection.kCW)
		{
			return new DXFLibrary.Arc(CurveParam.CenterPoint.XWhole, CurveParam.CenterPoint.YWhole, CurveParam.Radius, CurveParam.StartAngle, CurveParam.EndAngle, "0", OperationMode.ToColorCode());
		}
		return new DXFLibrary.Arc(CurveParam.CenterPoint.XWhole, CurveParam.CenterPoint.YWhole, CurveParam.Radius, CurveParam.EndAngle, CurveParam.StartAngle, "0", OperationMode.ToColorCode());
	}

	public void GetGCodeEntityBackup(StreamWriter streamWriter_0)
	{
		streamWriter_0.WriteLine("G01 X" + Math.Round(CurveParam.StartPoint.X, 1) + " Y" + Math.Round(CurveParam.StartPoint.Y, 1) + "\n");
		string text = ((CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW) ? "G03 X" : "G02 X");
		streamWriter_0.WriteLine(text + Math.Round(CurveParam.EndPoint.X, 1) + " Y" + Math.Round(CurveParam.EndPoint.Y, 1) + " R" + Math.Round(CurveParam.Radius, 1) + "\n");
	}

	public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		double num = CurveParam.StartAngle % 360.0;
		double num2 = CurveParam.EndAngle % 360.0;
		if (CurveParam.Direction != CommonEnums.eArc3PDirection.kCCW || num2 >= num)
		{
		}
		string text = string.Empty;
		string empty = string.Empty;
		double num3 = (ShapeParam.HasBevel() ? ShapeParam.Bevel.CAxisEndAngle : double.NaN);
		if (ShapeParam.HasBevel())
		{
			num3 = ShapeParam.Bevel.CAxisEndAngle;
			text = GenerateGCodeCommandV7.GetBevelString(ShapeParam.Bevel, num3, bevelCutting);
		}
		if (string.IsNullOrEmpty(text) && hasBevelLead && bevelCutting == BevelCuttingType.Side)
		{
			text = string.Format(GenerateGCodeCommandV7.mDefaultBevelString, "+0", "+0");
		}
		string text2 = ((CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW) ? "G03 X" : "G02 X");
		UnitPoint unitPoint = CurveParam.CenterPoint.Subtract(CurveParam.StartPoint);
		empty = (text2 + Math.Round(CurveParam.EndPoint.X, 1) + " Y" + Math.Round(CurveParam.EndPoint.Y, 1) + " I" + Math.Round(unitPoint.X, 1) + " J" + Math.Round(unitPoint.Y, 1) + text).Trim();
		sr.WriteGcodeLine(empty);
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		double angle = (CurveParam.StartAngle + CurveParam.EndAngle) / 2.0;
		return CurveParam.AnglePoint(angle);
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		List<EndPointsInfo> list = new List<EndPointsInfo>();
		list.Add(new EndPointsInfo(CurveParam.StartPoint, CurveParam.EndPoint, CommonEnums.eShape.Curve));
		return list;
	}

	public override UnitPoint CenterOfGravity()
	{
		UnitPoint unitPoint_ = LineHelper.LineMidpoint(CurveParam.StartPoint, CurveParam.EndPoint);
		return LineHelper.LineMidpoint(unitPoint_, CurveParam.ArcCenter);
	}

	public override double Area()
	{
		double sweepAngle = CurveParam.SweepAngle;
		return CurveParam.Radius * CurveParam.Radius / 2.0 * (Math.PI / 180.0 * sweepAngle - Math.Sin(ConversionHelper.DegressToRadians(sweepAngle)));
	}

	public override UnitPoint Minimum()
	{
		double double_;
		if (CurveParam.IsAngleOnCurve(180.0, CommonConstants.IntersectionTestTolerance))
		{
			double_ = CurveParam.CenterPoint.XWhole - CurveParam.Radius;
		}
		else
		{
			double_ = ((CurveParam.StartPoint.XWhole < CurveParam.EndPoint.XWhole) ? CurveParam.StartPoint.XWhole : CurveParam.EndPoint.XWhole);
		}
		double double_2;
		if (CurveParam.IsAngleOnCurve(270.0, CommonConstants.IntersectionTestTolerance))
		{
			double_2 = CurveParam.CenterPoint.YWhole - CurveParam.Radius;
		}
		else
		{
			double_2 = ((CurveParam.StartPoint.YWhole < CurveParam.EndPoint.YWhole) ? CurveParam.StartPoint.YWhole : CurveParam.EndPoint.YWhole);
		}
		return new UnitPoint(double_, double_2);
	}

	public override UnitPoint Maximum()
	{
		double double_;
		if (CurveParam.IsAngleOnCurve(180.0, CommonConstants.IntersectionTestTolerance))
		{
			double_ = CurveParam.CenterPoint.XWhole + CurveParam.Radius;
		}
		else
		{
			double_ = ((CurveParam.StartPoint.XWhole > CurveParam.EndPoint.XWhole) ? CurveParam.StartPoint.XWhole : CurveParam.EndPoint.XWhole);
		}
		double double_2;
		if (CurveParam.IsAngleOnCurve(270.0, CommonConstants.IntersectionTestTolerance))
		{
			double_2 = CurveParam.CenterPoint.YWhole + CurveParam.Radius;
		}
		else
		{
			double_2 = ((CurveParam.StartPoint.YWhole > CurveParam.EndPoint.YWhole) ? CurveParam.StartPoint.YWhole : CurveParam.EndPoint.YWhole);
		}
		return new UnitPoint(double_, double_2);
	}

	public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
	{
		LXDEntity lXDEntity = new LXDEntity(CommonEnums.eShape.Curve);
		double double_ = ConversionHelper.CalculateBulge(CurveParam.Direction == CommonEnums.eArc3PDirection.kCW, CurveParam.StartAngle, CurveParam.EndAngle);
		lXDEntity.AddCordinate(CurveParam.StartPoint, double_);
		lXDEntity.AddCordinate(CurveParam.EndPoint);
		list.Add(lXDEntity);
	}

	public override EntityObject GetNetDXFEntity()
	{
		if (CurveParam.Direction != CommonEnums.eArc3PDirection.kCW)
		{
			netDxf.Entities.Arc arc = new netDxf.Entities.Arc(new Vector2(CurveParam.CenterPoint.XWhole, CurveParam.CenterPoint.YWhole), CurveParam.Radius, CurveParam.StartAngle, CurveParam.EndAngle);
			arc.Color = new AciColor(OperationMode.ToColorCode());
			return arc;
		}
		netDxf.Entities.Arc arc2 = new netDxf.Entities.Arc(new Vector2(CurveParam.CenterPoint.XWhole, CurveParam.CenterPoint.YWhole), CurveParam.Radius, CurveParam.EndAngle, CurveParam.StartAngle);
		arc2.Color = new AciColor(OperationMode.ToColorCode());
		return arc2;
	}
}
