using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class ScaleCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2011
	{
		public UnitPoint unitPoint_0;

		public double double_0;

		public double double_1;

		public IDrawObject method_0(IDrawObject idrawObject_0)
		{
			return smethod_0(idrawObject_0, unitPoint_0, double_0, double_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class2012
	{
		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public double double_0;

		public double double_1;

		public IDrawObject method_0(IDrawObject idrawObject_0)
		{
			return smethod_0(idrawObject_0, unitPoint_1, double_0, double_1);
		}

		public UnitPoint method_1(UnitPoint unitPoint_2)
		{
			return smethod_1(unitPoint_0, unitPoint_2, double_0, double_1);
		}

		public UnitPoint method_2(UnitPoint unitPoint_2)
		{
			return smethod_1(unitPoint_0, unitPoint_2, double_0, double_1);
		}

		public UnitPoint method_3(UnitPoint unitPoint_2)
		{
			return smethod_1(unitPoint_0, unitPoint_2, double_0, double_1);
		}

		public UnitPoint method_4(UnitPoint unitPoint_2)
		{
			return smethod_1(unitPoint_0, unitPoint_2, double_0, double_1);
		}

		public UnitPoint method_5(UnitPoint unitPoint_2)
		{
			return smethod_1(unitPoint_0, unitPoint_2, double_0, double_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class2013
	{
		public double double_0;

		public double double_1;

		public UnitPoint method_0(UnitPoint unitPoint_0)
		{
			return PointHelper.GetScaledPoint(unitPoint_0, double_0, double_1);
		}

		public UnitPoint method_1(UnitPoint unitPoint_0)
		{
			return PointHelper.GetScaledPoint(unitPoint_0, double_0, double_1);
		}

		public UnitPoint method_2(UnitPoint unitPoint_0)
		{
			return PointHelper.GetScaledPoint(unitPoint_0, double_0, double_1);
		}

		public UnitPoint method_3(UnitPoint unitPoint_0)
		{
			return PointHelper.GetScaledPoint(unitPoint_0, double_0, double_1);
		}

		public UnitPoint method_4(UnitPoint unitPoint_0)
		{
			return PointHelper.GetScaledPoint(unitPoint_0, double_0, double_1);
		}
	}

	private ScaleInputParam scaleInputParam_0;

	[CompilerGenerated]
	private UnitPoint unitPoint_1;

	[CompilerGenerated]
	private static Action<IDrawObject> action_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	public UnitPoint OriginPoint
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_1;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_1 = value;
		}
	}

	public ScaleCommand()
	{
		CaptureSnapPoint = true;
	}

	public override void Execute()
	{
		if (CanExecute())
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
		}
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			MousePoint = mousePoint;
			switch (commandSenderType)
			{
			case CommandEnums.CommandSenderType.MouseDown:
				method_0();
				break;
			case CommandEnums.CommandSenderType.MouseMove:
				CurrentCanvas.DoInvalidate();
				break;
			}
			ShowCommandStatus(CurrentCommandStatusExtended);
		}
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			MousePoint = mousePoint;
			switch (commandSenderType)
			{
			case CommandEnums.CommandSenderType.MouseDown:
				method_0();
				break;
			case CommandEnums.CommandSenderType.MouseMove:
				CurrentCanvas.DoInvalidate();
				break;
			}
			ShowCommandStatus(CurrentCommandStatusExtended);
		}
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string statusBarMessage = CurrentCanvas.GetStatusBarMessage("SCALE");
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.OperationFailed:
			string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
			break;
		case CommandEnums.CommandStatusExtended.Step1:
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			string_ = CurrentCanvas.GetStatusBarMessage("INPUT_SCALE_VALUE");
			break;
		}
		CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas != null && CurrentCanvas is WPFCadCanvas)
		{
			if (CurrentCanvas.DataModel.SelectedCount == 0)
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				CurrentCanvas.SetCommand(new NoneCommand());
				return false;
			}
			return true;
		}
		return false;
	}

	private void method_0()
	{
		if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step1)
		{
			return;
		}
		OriginPoint = MousePoint;
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
		if (scaleInputParam_0 == null)
		{
			ScaleInputParam dialogInputV = DialogHelper.GetDialogInputV2(CurrentCanvas.ConfigurationSettings.ScaleInput);
			if (dialogInputV == null)
			{
				method_1();
				return;
			}
			scaleInputParam_0 = dialogInputV;
			CurrentCanvas.ConfigurationSettings.ScaleInput = scaleInputParam_0;
			Configuration.Save(CurrentCanvas.ConfigurationSettings);
			Configuration.ReadAndUpdateLastJobConfig();
			CurrentCanvas.UpdateConfiguration();
		}
		List<IDrawObject> list = ScaleShapes(CurrentCanvas.DataModel.SelectedObjects, OriginPoint, scaleInputParam_0.ScalingFactor, scaleInputParam_0.ScalingFactor);
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		CurrentCanvas.DataModel.DeleteSelectedObjects();
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.IsSelected = false;
		});
		List<IDrawObject> list2 = list.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Image).ToList();
		if (!list2.IsNullOrEmpty())
		{
			list = list.Except(list2).ToList();
			CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ImageLayer, list2);
		}
		if (!list.IsNullOrEmpty())
		{
			CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list);
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		CurrentCanvas.DoInvalidate();
		method_1();
	}

	private void method_1()
	{
		CurrentCanvas.SetCommand(new NoneCommand());
		ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
	}

	public static List<IDrawObject> ScaleShapes(IEnumerable<IDrawObject> ienumerable_0, UnitPoint unitPoint_2, double double_0, double double_1)
	{
		return ienumerable_0.Select((IDrawObject idrawObject_0) => smethod_0(idrawObject_0, unitPoint_2, double_0, double_1)).ToList();
	}

	private static IDrawObject smethod_0(IDrawObject idrawObject_0, UnitPoint unitPoint_2, double double_0, double double_1)
	{
		UnitPoint unitPoint_3 = unitPoint_2;
		if (idrawObject_0 is JoinTool)
		{
			JoinTool joinTool = (JoinTool)idrawObject_0;
			List<IDrawObject> drawingObjects = joinTool.JointToolParameter.DrawingObjects.Select((IDrawObject idrawObject_1) => smethod_0(idrawObject_1, unitPoint_2, double_0, double_1)).ToList();
			JointToolParameter jointToolParameter = new JointToolParameter();
			jointToolParameter.DrawingObjects = drawingObjects;
			return JoinTool.GetJoinTool(jointToolParameter);
		}
		if (idrawObject_0 is LineTool)
		{
			LineTool lineTool = (LineTool)idrawObject_0.CloneDrawingObjectWithSameId();
			UnitPoint p = smethod_1(unitPoint_3, lineTool.LineParam.StartPoint, double_0, double_1);
			UnitPoint p2 = smethod_1(unitPoint_3, lineTool.LineParam.EndPoint, double_0, double_1);
			return ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2));
		}
		if (idrawObject_0 is ArcTool)
		{
			ArcTool arcTool = (ArcTool)idrawObject_0.CloneDrawingObjectWithSameId();
			ArcParameter arcParam = arcTool.ArcParam;
			UnitPoint centerPoint = smethod_1(unitPoint_3, arcParam.CenterPoint, double_0, double_1);
			double radius = arcParam.Radius * Math.Max(double_0, double_1);
			arcParam.CenterPoint = centerPoint;
			arcParam.Radius = radius;
			return arcTool;
		}
		if (idrawObject_0 is Arc3Tool)
		{
			Arc3Tool arc3Tool = (Arc3Tool)idrawObject_0.CloneDrawingObjectWithSameId();
			Arc3Parameter arc3Param = arc3Tool.Arc3Param;
			UnitPoint p3 = smethod_1(unitPoint_3, arc3Param.P1, double_0, double_1);
			UnitPoint p4 = smethod_1(unitPoint_3, arc3Param.P2, double_0, double_1);
			UnitPoint p5 = smethod_1(unitPoint_3, arc3Param.P3, double_0, double_1);
			arc3Param.P1 = p3;
			arc3Param.P2 = p4;
			arc3Param.P3 = p5;
			return arc3Tool;
		}
		if (idrawObject_0 is CurveTool)
		{
			CurveTool curveTool = (CurveTool)idrawObject_0.CloneDrawingObjectWithSameId();
			CurveParameter curveParam = curveTool.CurveParam;
			curveParam.CenterPoint = smethod_1(unitPoint_3, curveParam.CenterPoint, double_0, double_1);
			curveParam.Radius *= Math.Max(double_0, double_1);
			return curveTool;
		}
		if (idrawObject_0 is CircleTool)
		{
			CircleTool circleTool = (CircleTool)idrawObject_0.CloneDrawingObjectWithSameId();
			CircleParameter circleParam = circleTool.CircleParam;
			circleParam.CenterPoint = smethod_1(unitPoint_3, circleParam.CenterPoint, double_0, double_1);
			circleParam.Radius *= Math.Max(double_0, double_1);
			return circleTool;
		}
		if (idrawObject_0 is RectangleTool)
		{
			RectangleTool rectangleTool = (RectangleTool)idrawObject_0.CloneDrawingObjectWithSameId();
			RectangleParameter rectangleParam = rectangleTool.RectangleParam;
			rectangleParam.Points = rectangleParam.Points.Select((UnitPoint unitPoint_4) => smethod_1(unitPoint_3, unitPoint_4, double_0, double_1)).ToArray();
			return rectangleTool;
		}
		if (idrawObject_0 is PolyLineTool)
		{
			PolyLineTool polyLineTool = (PolyLineTool)idrawObject_0.CloneDrawingObjectWithSameId();
			PolyLineParameter polyLineParam = polyLineTool.PolyLineParam;
			polyLineParam.PolylinePoints = polyLineParam.PolylinePoints.Select((UnitPoint unitPoint_4) => smethod_1(unitPoint_3, unitPoint_4, double_0, double_1)).ToList();
			return polyLineTool;
		}
		if (idrawObject_0 is PolygonTool)
		{
			PolygonTool polygonTool = (PolygonTool)idrawObject_0.CloneDrawingObjectWithSameId();
			PolygonParameter polygonParam = polygonTool.PolygonParam;
			polygonParam.PolygonPoints = polygonParam.PolygonPoints.Select((UnitPoint unitPoint_4) => smethod_1(unitPoint_3, unitPoint_4, double_0, double_1)).ToList();
			polygonParam.CenterPoint = smethod_1(unitPoint_3, polygonParam.CenterPoint, double_0, double_1);
			polygonParam.Radius *= Math.Max(double_0, double_1);
			return polygonTool;
		}
		if (idrawObject_0 is PointTool)
		{
			PointTool pointTool = (PointTool)idrawObject_0.CloneDrawingObjectWithSameId();
			PointParameter pointParam = pointTool.PointParam;
			pointParam.Point = smethod_1(unitPoint_3, pointParam.Point, double_0, double_1);
			return pointTool;
		}
		if (idrawObject_0 is EllipseTool)
		{
			EllipseTool ellipseTool = (EllipseTool)idrawObject_0.CloneDrawingObjectWithSameId();
			EllipseParameter ellipseParam = ellipseTool.EllipseParam;
			ellipseParam.CenterPoint = smethod_1(unitPoint_3, ellipseParam.CenterPoint, double_0, double_1);
			ellipseParam.XRadius *= double_0;
			ellipseParam.YRadius *= double_1;
			return ellipseTool;
		}
		if (idrawObject_0 is TextTool)
		{
			TextTool textTool = (TextTool)idrawObject_0.CloneDrawingObjectWithSameId();
			TextParameter textParam = textTool.TextParam;
			textParam.FontSize *= Math.Max(double_0, double_1);
			textParam.Points = textParam.Points.Select((UnitPoint unitPoint_4) => smethod_1(unitPoint_3, unitPoint_4, double_0, double_1)).ToArray();
			textParam.TextWidth *= Math.Max(double_0, double_1);
			textParam.CalculatePoints();
			return textTool;
		}
		if (idrawObject_0 is SplineTool)
		{
			SplineTool splineTool = (SplineTool)idrawObject_0.CloneDrawingObjectWithSameId();
			UnitPoint[] points = splineTool.SplineParam.Points.Select((UnitPoint unitPoint_4) => smethod_1(unitPoint_3, unitPoint_4, double_0, double_1)).ToArray();
			splineTool.ShapeParam.Points = points;
			return splineTool;
		}
		if (idrawObject_0 is ImageTool)
		{
			ImageTool imageTool = (ImageTool)idrawObject_0.CloneDrawingObjectWithSameId();
			imageTool.Scale(unitPoint_3, double_0, double_1);
			return imageTool;
		}
		return idrawObject_0;
	}

	public static List<IDrawObject> ScaleShapes_old(IEnumerable<IDrawObject> ienumerable_0, UnitPoint unitPoint_2, double double_0, double double_1)
	{
		UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IDrawObject item in ienumerable_0)
		{
			if (item is LineTool)
			{
				LineTool lineTool = item.Clone() as LineTool;
				UnitPoint scaledPoint = PointHelper.GetScaledPoint(lineTool.LineParam.StartPoint, double_0, double_1);
				UnitPoint scaledPoint2 = PointHelper.GetScaledPoint(lineTool.LineParam.EndPoint, double_0, double_1);
				IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(scaledPoint, scaledPoint2));
				drawObject.Id = item.Id;
				list.Add(drawObject);
			}
			else if (item is ArcTool)
			{
				ArcTool arcTool = item.Clone() as ArcTool;
				ArcParameter arcParam = arcTool.ArcParam;
				UnitPoint scaledPoint3 = PointHelper.GetScaledPoint(arcParam.StartPoint, double_0, double_1);
				UnitPoint scaledPoint4 = PointHelper.GetScaledPoint(arcParam.EndPoint, double_0, double_1);
				UnitPoint scaledPoint5 = PointHelper.GetScaledPoint(arcParam.CenterPoint, double_0, double_1);
				double r = arcParam.Radius * Math.Max(double_0, double_1);
				IDrawObject drawObject2 = null;
				drawObject2 = ((double_0 < 0.0 || !(double_1 >= 0.0)) ? (ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(scaledPoint5, r, scaledPoint4, scaledPoint3, arcParam.Direction)) as ArcTool) : (ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(scaledPoint5, r, scaledPoint3, scaledPoint4, arcParam.Direction)) as ArcTool));
				drawObject2.Id = item.Id;
				list.Add(drawObject2);
			}
			else if (item is Arc3Tool)
			{
				Arc3Tool arc3Tool = item.Clone() as Arc3Tool;
				arc3Tool.Move(unitPoint - unitPoint_2);
				Arc3Parameter arc3Param = arc3Tool.Arc3Param;
				UnitPoint scaledPoint6 = PointHelper.GetScaledPoint(arc3Param.P1, double_0, double_1);
				UnitPoint scaledPoint7 = PointHelper.GetScaledPoint(arc3Param.P2, double_0, double_1);
				UnitPoint scaledPoint8 = PointHelper.GetScaledPoint(arc3Param.P3, double_0, double_1);
				Arc3Tool arc3Tool2 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc3, new Arc3Parameter(arc3Param.Arc3Type, scaledPoint6, scaledPoint7, scaledPoint8)) as Arc3Tool;
				arc3Tool2.Move(unitPoint_2);
				arc3Tool2.Id = item.Id;
				list.Add(arc3Tool2);
			}
			else if (item is CurveTool)
			{
				CurveTool curveTool = item.Clone() as CurveTool;
				curveTool.Move(unitPoint - unitPoint_2);
				CurveParameter curveParam = curveTool.CurveParam;
				UnitPoint scaledPoint9 = PointHelper.GetScaledPoint(curveParam.StartPoint, double_0, double_1);
				UnitPoint scaledPoint10 = PointHelper.GetScaledPoint(curveParam.EndPoint, double_0, double_1);
				UnitPoint scaledPoint11 = PointHelper.GetScaledPoint(curveParam.CenterPoint, double_0, double_1);
				double radius = curveParam.Radius * Math.Max(double_0, double_1);
				CurveTool curveTool2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(scaledPoint11, radius, scaledPoint9, scaledPoint10, curveParam.Direction)) as CurveTool;
				curveTool2.Move(unitPoint_2);
				curveTool2.Id = item.Id;
				list.Add(curveTool2);
			}
			else if (item is CircleTool)
			{
				CircleTool circleTool = item.Clone() as CircleTool;
				circleTool.Move(unitPoint - unitPoint_2);
				CircleParameter circleParam = circleTool.CircleParam;
				UnitPoint scaledPoint12 = PointHelper.GetScaledPoint(circleParam.CenterPoint, double_0, double_1);
				double r2 = circleParam.Radius * Math.Max(double_0, double_1);
				IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(scaledPoint12, r2));
				drawObject3.Move(unitPoint_2);
				drawObject3.Id = item.Id;
				list.Add(drawObject3);
			}
			else if (item is RectangleTool)
			{
				RectangleTool rectangleTool = item.Clone() as RectangleTool;
				rectangleTool.Move(unitPoint - unitPoint_2);
				RectangleParameter rectangleParam = rectangleTool.RectangleParam;
				rectangleParam.Points = rectangleParam.Points.Select((UnitPoint unitPoint2) => PointHelper.GetScaledPoint(unitPoint2, double_0, double_1)).ToArray();
				IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Rectangle, rectangleParam);
				drawObject4.Move(unitPoint_2);
				drawObject4.Id = item.Id;
				list.Add(drawObject4);
			}
			else if (item is PolyLineTool)
			{
				PolyLineTool polyLineTool = item.Clone() as PolyLineTool;
				polyLineTool.Move(unitPoint - unitPoint_2);
				_ = polyLineTool.PolyLineParam;
				IEnumerable<UnitPoint> points = polyLineTool.PolyLineParam.PolylinePoints.Select((UnitPoint unitPoint2) => PointHelper.GetScaledPoint(unitPoint2, double_0, double_1));
				IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(points));
				drawObject5.Move(unitPoint_2);
				drawObject5.Id = item.Id;
				list.Add(drawObject5);
			}
			else if (item is PolygonTool)
			{
				PolygonTool polygonTool = item.Clone() as PolygonTool;
				polygonTool.Move(unitPoint - unitPoint_2);
				PolygonParameter polygonParam = polygonTool.PolygonParam;
				UnitPoint[] p = polygonParam.PolygonPoints.Select((UnitPoint unitPoint2) => PointHelper.GetScaledPoint(unitPoint2, double_0, double_1)).ToArray();
				UnitPoint scaledPoint13 = PointHelper.GetScaledPoint(polygonTool.PolygonParam.CenterPoint, double_0, double_1);
				double r3 = polygonTool.PolygonParam.Radius * Math.Max(double_0, double_1);
				IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Polygon, new PolygonParameter(p, scaledPoint13, r3, polygonParam.Sides, polygonParam.InclinedAngle));
				drawObject6.Move(unitPoint_2);
				drawObject6.Id = item.Id;
				list.Add(drawObject6);
			}
			else if (item is PointTool)
			{
				PointTool pointTool = item.Clone() as PointTool;
				pointTool.Move(unitPoint - unitPoint_2);
				PointParameter pointParam = pointTool.PointParam;
				UnitPoint scaledPoint14 = PointHelper.GetScaledPoint(pointParam.Point, double_0, double_1);
				IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.eShape.Point, new PointParameter(scaledPoint14));
				drawObject7.Move(unitPoint_2);
				drawObject7.Id = item.Id;
				list.Add(drawObject7);
			}
			else if (item is EllipseTool)
			{
				EllipseTool ellipseTool = item.Clone() as EllipseTool;
				ellipseTool.Move(unitPoint - unitPoint_2);
				EllipseParameter ellipseParam = ellipseTool.EllipseParam;
				UnitPoint scaledPoint15 = PointHelper.GetScaledPoint(ellipseParam.CenterPoint, double_0, double_1);
				double x = ellipseParam.XRadius * double_0;
				double y = ellipseParam.YRadius * double_1;
				IDrawObject drawObject8 = ShapeFactory.CreateShape(CommonEnums.eShape.Ellipse, new EllipseParameter(scaledPoint15, x, y, ellipseTool.Angle));
				drawObject8.Move(unitPoint_2);
				drawObject8.Id = item.Id;
				list.Add(drawObject8);
			}
			else if (item is TextTool)
			{
				TextTool textTool = item.Clone() as TextTool;
				textTool.Move(unitPoint - unitPoint_2);
				TextParameter textParam = textTool.TextParam;
				textParam.FontSize *= Math.Max(double_0, double_1);
				textParam.Points = textParam.Points.Select((UnitPoint unitPoint2) => PointHelper.GetScaledPoint(unitPoint2, double_0, double_1)).ToArray();
				IDrawObject drawObject9 = ShapeFactory.CreateShape(CommonEnums.eShape.Text, new TextParameter(textParam));
				drawObject9.Move(unitPoint_2);
				drawObject9.Id = item.Id;
				list.Add(drawObject9);
			}
			else if (item is SplineTool)
			{
				SplineTool splineTool = item.Clone() as SplineTool;
				splineTool.Move(unitPoint - unitPoint_2);
				UnitPoint[] points2 = splineTool.SplineParam.Points.Select((UnitPoint unitPoint2) => PointHelper.GetScaledPoint(unitPoint2, double_0, double_1)).ToArray();
				splineTool.ShapeParam.Points = points2;
				splineTool.Move(unitPoint_2);
				splineTool.Id = item.Id;
				list.Add(splineTool);
			}
			else if (item is ImageTool)
			{
				ImageTool imageTool = item.Clone() as ImageTool;
				imageTool.Move(unitPoint - unitPoint_2);
				imageTool.Scale(double_0, double_1);
				imageTool.Move(unitPoint_2);
				imageTool.Id = item.Id;
				list.Add(imageTool);
			}
			else
			{
				list.Add(item.Clone());
			}
		}
		return list;
	}

	private static UnitPoint smethod_1(UnitPoint unitPoint_2, UnitPoint unitPoint_3, double double_0, double double_1)
	{
		return PointHelper.GetScaledPoint(unitPoint_2, unitPoint_3, double_0, double_1);
	}

	[CompilerGenerated]
	private static void smethod_2(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}

	[CompilerGenerated]
	private static bool smethod_3(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Image;
	}
}
