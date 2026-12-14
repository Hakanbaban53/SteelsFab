using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFCanvas;

public class WPFCadCanvas : WPFCommonCanvas
{
	public delegate void DelegateShowCursorToolTip(Point point_0, string string_0);

	[CompilerGenerated]
	private sealed class Class2297
	{
		public ISnapPoint isnapPoint_0;

		public bool method_0(ISnapPoint isnapPoint_1)
		{
			return isnapPoint_1.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint);
		}
	}

	[CompilerGenerated]
	private sealed class Class2298
	{
		public ISnapPoint isnapPoint_0;

		public bool method_0(ISnapPoint isnapPoint_1)
		{
			return isnapPoint_1.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint);
		}
	}

	public DelegateShowCursorToolTip ShowCursorToolTip;

	[CompilerGenerated]
	private List<TemporaryTrackPointData> list_0;

	[CompilerGenerated]
	private Cursor cursor_1;

	[CompilerGenerated]
	private Cursor cursor_2;

	[CompilerGenerated]
	private static Converter<UnitPoint, Point> converter_0;

	public override CommonEnums.CanvasType Type => CommonEnums.CanvasType.CAD;

	public List<TemporaryTrackPointData> TemporaryTrackPointData
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}

	private Cursor _CrossHairCursor
	{
		[CompilerGenerated]
		get
		{
			return cursor_1;
		}
		[CompilerGenerated]
		set
		{
			cursor_1 = value;
		}
	}

	private Cursor _ArrowWithSquareCursor
	{
		[CompilerGenerated]
		get
		{
			return cursor_2;
		}
		[CompilerGenerated]
		set
		{
			cursor_2 = value;
		}
	}

	public void AddCadImage(string string_4, RectangleF rectangleF_2)
	{
		ImageTool imageTool = ImageTool.GetImageTool(new ImageParameter(string_4, rectangleF_2));
		if (imageTool != null)
		{
			imageTool.IsSelected = false;
			DataModel.AddObject(DataModel.ImageLayer, imageTool);
		}
	}

	public WPFCadCanvas()
	{
		_CrossHairCursor = CursorHelper.GetCursor(CommonEnums.CursorType.Crosshair);
		_ArrowWithSquareCursor = CursorHelper.GetCursor(CommonEnums.CursorType.ArrowWithSquare);
	}

	protected override void OnRender(DrawingContext drawingContext)
	{
		base.OnRender(drawingContext);
		using var screenColors = Display.UseScreenColors(ConfigurationSettings);
		Display.SetDrawingContext(ref drawingContext);
		if (Parent is ZoomControl { ScaleTransform: not null } zoomControl)
		{
			Transform transform_ = zoomControl.ScaleTransform.Inverse as Transform;
			Display.PushTransform(transform_);
		}
		UpdateViewPort();
		smethod_23(drawingContext);
		DrawLayersAndObjects();
		if (SnapPoint != null)
		{
			SnapPoint.DrawGeometry(this);
		}
		if (SuggestedSnapPoint != null)
		{
			SuggestedSnapPoint.DrawGeometry(this);
		}
		if (SelectionRectangle != null)
		{
			SelectionRectangle.Draw();
		}
		if (TemporaryTrackPointData != null)
		{
			List<ISnapPoint> list = new List<ISnapPoint>();
			for (int i = 0; i < TemporaryTrackPointData.Count; i++)
			{
				TemporaryTrackPointData temporaryTrackPointData = TemporaryTrackPointData[i];
				if (temporaryTrackPointData == null || temporaryTrackPointData.TemporaryTrackPoints.IsNullOrEmpty())
				{
					continue;
				}
				List<ISnapPoint> temporaryTrackPoints = temporaryTrackPointData.TemporaryTrackPoints;
				for (int j = 0; j < temporaryTrackPoints.Count; j++)
				{
					ISnapPoint isnapPoint_0 = temporaryTrackPoints[j];
					if (isnapPoint_0 != null && !list.Exists((ISnapPoint snapPoint) => snapPoint.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint)))
					{
						isnapPoint_0.IsAcquired = false;
						if (SnapPoint != null && isnapPoint_0.SnapPoint.EqualsInPrecision4(SnapPoint.SnapPoint))
						{
							isnapPoint_0.IsAcquired = SnapPoint.IsAcquired;
						}
						isnapPoint_0.DrawGeometry(this);
						list.Add(isnapPoint_0);
					}
				}
			}
		}
		DrawIfNewObject();
		Display.PopTransform();
	}

	public void DrawSnapPointsDirect2d(Action<ISnapPoint> action_0)
	{
		if (SnapPoint != null)
		{
			action_0(SnapPoint);
		}
		if (SuggestedSnapPoint != null)
		{
			action_0(SuggestedSnapPoint);
		}
		if (TemporaryTrackPointData == null)
		{
			return;
		}
		List<ISnapPoint> list = new List<ISnapPoint>();
		for (int i = 0; i < TemporaryTrackPointData.Count; i++)
		{
			TemporaryTrackPointData temporaryTrackPointData = TemporaryTrackPointData[i];
			if (temporaryTrackPointData == null || temporaryTrackPointData.TemporaryTrackPoints.IsNullOrEmpty())
			{
				continue;
			}
			List<ISnapPoint> temporaryTrackPoints = temporaryTrackPointData.TemporaryTrackPoints;
			for (int j = 0; j < temporaryTrackPoints.Count; j++)
			{
				ISnapPoint isnapPoint_0 = temporaryTrackPoints[j];
				if (isnapPoint_0 != null && !list.Exists((ISnapPoint snapPoint) => snapPoint.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint)))
				{
					isnapPoint_0.IsAcquired = false;
					if (SnapPoint != null && isnapPoint_0.SnapPoint.EqualsInPrecision4(SnapPoint.SnapPoint))
					{
						isnapPoint_0.IsAcquired = SnapPoint.IsAcquired;
					}
					action_0(isnapPoint_0);
					list.Add(isnapPoint_0);
				}
			}
		}
	}

	private static void smethod_23(DrawingContext drawingContext_0)
	{
		_ = Brushes.Blue;
		Pen pen = new Pen(Brushes.Blue, 1.0);
		Rect rectangle = new Rect(0.0, 0.0, 0.0, 0.0);
		new Point(0.0, 0.0);
		Point point = new Point(-5.0, 0.0);
		Point point2 = new Point(100.0, 0.0);
		Point point3 = new Point(90.0, -10.0);
		Point point4 = new Point(90.0, 10.0);
		Point point5 = new Point(105.0, 10.0);
		Point point6 = new Point(125.0, -10.0);
		Point point7 = new Point(0.0, 5.0);
		Point point8 = new Point(0.0, -100.0);
		Point point9 = new Point(-10.0, -90.0);
		Point point10 = new Point(10.0, -90.0);
		Point point11 = new Point(105.0, -10.0);
		Point point12 = new Point(125.0, 10.0);
		Point point13 = new Point(0.0, -120.0);
		Point point14 = new Point(-10.0, -130.0);
		Point point15 = new Point(0.0, -120.0);
		Point point16 = new Point(10.0, -130.0);
		Point point17 = new Point(0.0, -120.0);
		Point point18 = new Point(0.0, -102.0);
		rectangle.Inflate(5.0, 5.0);
		drawingContext_0.DrawRectangle(null, pen, rectangle);
		drawingContext_0.DrawLine(pen, point, point2);
		drawingContext_0.DrawLine(pen, point2, point3);
		drawingContext_0.DrawLine(pen, point2, point4);
		drawingContext_0.DrawLine(pen, point5, point6);
		drawingContext_0.DrawLine(pen, point11, point12);
		drawingContext_0.DrawLine(pen, point7, point8);
		drawingContext_0.DrawLine(pen, point8, point9);
		drawingContext_0.DrawLine(pen, point8, point10);
		drawingContext_0.DrawLine(pen, point13, point14);
		drawingContext_0.DrawLine(pen, point15, point16);
		drawingContext_0.DrawLine(pen, point17, point18);
	}

	internal override void OnMouseLeftButtonDownDoubleClick(PointF position)
	{
		if (!(CurrentCommand is NoneCommand) && !(CurrentCommand is SelectCommand))
		{
			base.OnMouseLeftButtonDownDoubleClick(position);
			return;
		}
		MMouseDownPoint = position;
		UnitPoint point = MCoOrdinateSystem.ToUnit(MMouseDownPoint);
		List<IDrawObject> hitObjects = DataModel.GetHitObjects(this, point);
		if (hitObjects.Count != 0)
		{
			PropertyCommand propertyCommand = new PropertyCommand(this);
			SetCommand(propertyCommand);
			propertyCommand.UpdateProperty(this, hitObjects);
			if (!(CurrentCommand is DimensionBaseCommand))
			{
				SetCommand(new SelectCommand());
			}
		}
	}

	internal override bool OnMouseRightButtonDown(PointF position)
	{
		return true;
	}

	protected override void SetPreviousCommand(SteelsCAM.CadCam.Command.ICommand newCurrentCommand)
	{
		if (CurrentCommand is DrawCommand)
		{
			if (newCurrentCommand is DrawCommand)
			{
				(newCurrentCommand as DrawCommand).NewAddedObjects.AddRange((CurrentCommand as DrawCommand).NewAddedObjects);
			}
			else
			{
				CurrentCommand.Cancel();
			}
		}
	}

	public override SteelsCAM.CadCam.Command.ICommand GetCurrentCommand()
	{
		return CurrentCommand;
	}

	public override void SetCursor(CommonEnums.CursorType cursorType)
	{
		SetCursorDx(cursorType);
	}

	public override void SetCursorAndImage()
	{
		if (HideCursorImage != null)
		{
			HideCursorImage();
		}
		if (!(CurrentCommand is OpenFileCommand) && !(CurrentCommand is UndoRedoCommand))
		{
			CommonEnums.CursorType cursorType = GetCursorType();
			SetCursor(cursorType);
			if (SetCursorImage != null)
			{
				SetCursorImage(cursorType);
			}
		}
	}

	public override CommonEnums.CursorType GetCursorType()
	{
		if (!(CurrentCommand is DrawCommand) && !(CurrentCommand is EditNodeCommandV7))
		{
			return CommonEnums.CursorType.ArrowWithSquare;
		}
		return CommonEnums.CursorType.Crosshair;
	}

	public override SnapPointData GetSnapPoint(UnitPoint mousePoint)
	{
		List<IDrawObject> list = DataModel.MouseHoverObjects.ToList();
		if (list.IsNullOrEmpty())
		{
			list = ShapeFinder.smethod_20(this, DataModel.ImageLayer.Objects, mousePoint);
		}
		if (list == null)
		{
			list = new List<IDrawObject>();
		}
		bool flag = method_46();
		SnapPointSettings snapPointSettings = ConfigurationSettings.SnapPointSettings;
		if (flag && !list.Exists((IDrawObject idrawObject_0) => idrawObject_0 == NewDrawingObject))
		{
			list.Add(NewDrawingObject);
		}
		if (CurrentCommand is DrawCommand && (snapPointSettings.TemporaryTrackSnapPointEnable || snapPointSettings.ExtensionSnapPointEnable))
		{
			List<IDrawObject> list2 = ShapeFinder.smethod_19(this, DataModel.SnapPointLayer, mousePoint);
			if (!list2.IsNullOrEmpty())
			{
				list.AddRange(list2);
			}
		}
		if (!flag)
		{
			list.Remove(NewDrawingObject);
		}
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		List<SnapPointData> list3 = new List<SnapPointData>();
		for (int num = 0; num < list.Count; num++)
		{
			IDrawObject drawObject = list[num];
			if (drawObject == null)
			{
				continue;
			}
			CommonEnums.SnapPointMode snapPointMode = GetSnapPointMode(drawObject);
			List<ISnapPoint> snapPoints = drawObject.GetSnapPoints(snapPointMode, this, snapPointSettings, mousePoint, NewDrawingObject);
			if (snapPoints.IsNullOrEmpty())
			{
				continue;
			}
			if (flag && NewDrawingObject.Id == drawObject.Id)
			{
				ISnapPoint snapPoint = snapPoints.FirstOrDefault((ISnapPoint isnapPoint_2) => isnapPoint_2.SnapPoint.EqualsInPrecision4(MousePoint));
				if (snapPoint == null)
				{
					continue;
				}
				snapPoints.Remove(snapPoint);
				if (snapPoints.IsNullOrEmpty())
				{
					continue;
				}
			}
			for (int num2 = 0; num2 < snapPoints.Count; num2++)
			{
				ISnapPoint snapPoint2 = snapPoints[num2];
				if (snapPoint2 != null)
				{
					list3.Add(new SnapPointData
					{
						Mode = snapPointMode,
						SnapPoint = snapPoint2
					});
				}
			}
		}
		if (list3.IsNullOrEmpty())
		{
			return null;
		}
		return SnapPointHelper.smethod_7(list3, mousePoint);
	}

	public bool CanDrawNonCalculativeSnapPoints(IDrawObject idrawObject_0)
	{
		if (CurrentCommand is DrawCommand && NewDrawingObject != null && idrawObject_0 == NewDrawingObject)
		{
			return true;
		}
		if ((CurrentCommand is EditNodeCommand || CurrentCommand is EditNodeCommandV7) && NewDrawingObject != null && idrawObject_0 == NewDrawingObject)
		{
			return true;
		}
		CommonEnums.SnapPointMode snapPointMode = GetSnapPointMode(idrawObject_0);
		if (snapPointMode == CommonEnums.SnapPointMode.NonCalculative)
		{
			return true;
		}
		return false;
	}

	public override CommonEnums.SnapPointMode GetSnapPointMode(IDrawObject drawingObject)
	{
		bool isSelected = drawingObject.IsSelected;
		if (CurrentCommand is NoneCommand && isSelected)
		{
			return CommonEnums.SnapPointMode.NonCalculative;
		}
		if (CurrentCommand is SelectCommand && isSelected)
		{
			return CommonEnums.SnapPointMode.NonCalculative;
		}
		if ((CurrentCommand is DrawCommand || CurrentCommand is EditNodeCommand || CurrentCommand is EditNodeCommandV7) && isSelected && drawingObject.ObjectType == CommonEnums.eShape.Spline)
		{
			return CommonEnums.SnapPointMode.NonCalculative;
		}
		return CommonEnums.SnapPointMode.Calculative;
	}

	public void ShowTrackingObjectDetails(double double_0, double double_1, string string_4)
	{
		string text = string.Empty;
		if (double_1.GreaterThanInP4(0.0))
		{
			text = $"{string_4}: {double_1.ToString()} {ConfigurationSettings.MeasurementUnit.ToString()}";
		}
		if (!double.IsNaN(double_0))
		{
			text = ((!string.IsNullOrEmpty(text)) ? string.Format("{0} | {1}: {2}{3}", text, CommonFunction.GetUIMessage("ANGLE"), double_0.ToString(), '°') : string.Format("{0}: {1}{2}", CommonFunction.GetUIMessage("ANGLE"), double_0.ToString(), '°'));
		}
		if (ShowCursorToolTip != null && !string.IsNullOrEmpty(text))
		{
			ShowCursorToolTip(MousePoint.DrawingPoint, text);
		}
	}

	private bool method_46()
	{
		if (!(CurrentCommand is EditNodeCommand) && !(CurrentCommand is EditNodeCommandV7) && !(CurrentCommand is DrawCommand))
		{
			return false;
		}
		if (NewDrawingObject == null)
		{
			return false;
		}
		if (NewDrawingObject.ObjectType != CommonEnums.eShape.Spline && NewDrawingObject.ObjectType != CommonEnums.eShape.PolyLine)
		{
			return false;
		}
		return true;
	}

	public bool CanDrawCADSnapPoints()
	{
		if (!IsAnySnapPointActive)
		{
			return false;
		}
		if (DataModel.SelectedCount < 100)
		{
			return MCommandHelper.LstCopy.Count < 100;
		}
		return false;
	}

	public void UpdateViewPort()
	{
		ViewPort = method_47();
	}

	private RectangleF method_47()
	{
		return DirectXCanvas.GetViewPort();
	}

	private void method_48()
	{
		UnitPoint p = new UnitPoint(ViewPort.X, ViewPort.Y);
		UnitPoint p2 = new UnitPoint(ViewPort.X + ViewPort.Width, ViewPort.Y + ViewPort.Height);
		if (ShapeFactory.CreateShape(CommonEnums.eShape.Rectangle, new RectangleParameter(p, p2)) is RectangleTool rectangleTool)
		{
			List<Point> list = rectangleTool.ShapeParam.Points.ToList().ConvertAll((UnitPoint unitPoint_1) => unitPoint_1.DrawingPoint);
			Point point = list.Last();
			Display.FillRectangle(point.X, point.Y, rectangleTool.RectangleParam.Width, rectangleTool.RectangleParam.Height, Brushes.LightGreen);
			Display.DrawRectangle(list, CommonEnums.eDrawingColorType.SelectedObjectColor);
		}
	}

	[CompilerGenerated]
	private bool method_49(IDrawObject idrawObject_0)
	{
		return idrawObject_0 == NewDrawingObject;
	}

	[CompilerGenerated]
	private bool method_50(ISnapPoint isnapPoint_2)
	{
		return isnapPoint_2.SnapPoint.EqualsInPrecision4(MousePoint);
	}

	[CompilerGenerated]
	private static Point smethod_24(UnitPoint unitPoint_1)
	{
		return unitPoint_1.DrawingPoint;
	}
}
