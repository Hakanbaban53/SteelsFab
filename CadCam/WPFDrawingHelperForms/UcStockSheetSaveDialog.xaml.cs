using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcStockSheetSaveDialog : UserControlBase, IComponentConnector
{
	[CompilerGenerated]
	private sealed class Class2416
	{
		public List<CloseShapeTool> list_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			list_0.Add(closeShapeTool_0.Clone() as CloseShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class2417
	{
		public CommonEnums.eFlipType eFlipType_0;

		public RectangleF rectangleF_0;

		public List<UnitPoint> method_0(List<UnitPoint> list_0)
		{
			return MirrorHelper.MirrorPoints(list_0, eFlipType_0, rectangleF_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2418
	{
		public double double_0;

		public UnitPoint unitPoint_0;

		public List<UnitPoint> method_0(List<UnitPoint> list_0)
		{
			return list_0.Select((UnitPoint unitPoint_1) =>
			{
				UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, new UnitPoint(0.0, 0.0), double_0);
				return unitPoint_0 + rotatedPoint;
			}).ToList();
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			idrawObject_0.RotateShape(double_0, new UnitPoint(0.0, 0.0));
			idrawObject_0.Move(unitPoint_0);
		}

		public UnitPoint method_2(UnitPoint unitPoint_1)
		{
			UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, new UnitPoint(0.0, 0.0), double_0);
			return unitPoint_0 + rotatedPoint;
		}
	}

	private EventHandler eventHandler_0;

	private EventHandler eventHandler_1;

	private bool bool_0;

	[CompilerGenerated]
	private StockUsedSheetInfo stockUsedSheetInfo_0;

	private StockUsedSheetInfo _SelectedStockSheetInfo
	{
		[CompilerGenerated]
		get
		{
			return stockUsedSheetInfo_0;
		}
		[CompilerGenerated]
		set
		{
			stockUsedSheetInfo_0 = value;
		}
	}

	public event EventHandler ExecuteOkMethod
	{
		add
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler ExecuteCancelMethod
	{
		add
		{
			EventHandler eventHandler = eventHandler_1;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_1;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	protected virtual void OnExecuteOkMethod()
	{
		if (eventHandler_0 != null)
		{
			_SelectedStockSheetInfo.RemnantMarkingTexts = imgPrev.CloneRemnantMarkingInfolist;
			eventHandler_0(this, EventArgs.Empty);
		}
	}

	protected virtual void OnExecuteCancelMethod()
	{
		if (eventHandler_1 != null)
		{
			eventHandler_1(this, EventArgs.Empty);
		}
	}

	public UcStockSheetSaveDialog()
	{
		InitializeComponent();
	}

	public void UpdateStockUsedSheetInfo(StockUsedSheetInfo stockUsedSheetInfo_1)
	{
		_SelectedStockSheetInfo = stockUsedSheetInfo_1;
		if (_SelectedStockSheetInfo != null)
		{
			imgPrev.SheetInfo = _SelectedStockSheetInfo;
		}
	}

	private void frmMain_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = _SelectedStockSheetInfo;
		txtSheetCode.Focus();
	}

	private void btnOK_Click(object sender, RoutedEventArgs e)
	{
		OnExecuteOkMethod();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		OnExecuteCancelMethod();
	}

	private void btnMirrorH_Click(object sender, RoutedEventArgs e)
	{
		RectangleF rectangleF_ = new RectangleF(0.0, 0.0, _SelectedStockSheetInfo.Width, _SelectedStockSheetInfo.Height);
		_ = _SelectedStockSheetInfo.UsedPortionInfo;
		method_2(_SelectedStockSheetInfo.UsedPortionInfo, CommonEnums.eFlipType.YFlip, rectangleF_);
		method_1(_SelectedStockSheetInfo.RemnantMarkingTexts, CommonEnums.eFlipType.YFlip, rectangleF_);
		imgPrev.Invalidate();
	}

	private void btnMirrorV_Click(object sender, RoutedEventArgs e)
	{
		RectangleF rectangleF_ = new RectangleF(0.0, 0.0, _SelectedStockSheetInfo.Width, _SelectedStockSheetInfo.Height);
		method_2(_SelectedStockSheetInfo.UsedPortionInfo, CommonEnums.eFlipType.XFlip, rectangleF_);
		method_1(_SelectedStockSheetInfo.RemnantMarkingTexts, CommonEnums.eFlipType.XFlip, rectangleF_);
		imgPrev.Invalidate();
	}

	private void btnRotateCW_Click(object sender, RoutedEventArgs e)
	{
		int num = -90;
		UnitPoint unitPoint_ = new UnitPoint(0.0, _SelectedStockSheetInfo.Width);
		double width = _SelectedStockSheetInfo.Width;
		_SelectedStockSheetInfo.Width = _SelectedStockSheetInfo.Height;
		_SelectedStockSheetInfo.Height = width;
		method_3(_SelectedStockSheetInfo.UsedPortionInfo, -90.0, unitPoint_);
		if (!_SelectedStockSheetInfo.RemnantMarkingTexts.IsNullOrEmpty())
		{
			method_0(_SelectedStockSheetInfo.RemnantMarkingTexts, num, unitPoint_);
		}
		imgPrev.Invalidate();
	}

	private void btnRotateCCW_Click(object sender, RoutedEventArgs e)
	{
		int num = 90;
		UnitPoint unitPoint_ = new UnitPoint(_SelectedStockSheetInfo.Height, 0.0);
		double width = _SelectedStockSheetInfo.Width;
		_SelectedStockSheetInfo.Width = _SelectedStockSheetInfo.Height;
		_SelectedStockSheetInfo.Height = width;
		method_3(_SelectedStockSheetInfo.UsedPortionInfo, 90.0, unitPoint_);
		if (!_SelectedStockSheetInfo.RemnantMarkingTexts.IsNullOrEmpty())
		{
			method_0(_SelectedStockSheetInfo.RemnantMarkingTexts, num, unitPoint_);
		}
		imgPrev.Invalidate();
	}

	private void method_0(List<RemnantTextMarkInfo> list_0, double double_0, UnitPoint unitPoint_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		List<TextMarkTool> list = imgPrev.RemnantTextTools ?? imgPrev.GetRemnantTextTools(list_0);
		if (list.IsNullOrEmpty())
		{
			return;
		}
		foreach (TextMarkTool item in list)
		{
			item.RotateShape(double_0, new UnitPoint(0.0, 0.0));
			if (!unitPoint_0.IsEmpty)
			{
				item.Move(unitPoint_0);
			}
		}
		imgPrev.RemnantTextTools = list;
	}

	private void method_1(List<RemnantTextMarkInfo> list_0, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		double axisForFlip = MirrorHelper.GetAxisForFlip(eFlipType_0, rectangleF_0);
		List<TextMarkTool> list = imgPrev.RemnantTextTools ?? imgPrev.GetRemnantTextTools(list_0);
		if (list.IsNullOrEmpty())
		{
			return;
		}
		foreach (TextMarkTool item in list)
		{
			if (eFlipType_0 == CommonEnums.eFlipType.YFlip)
			{
				foreach (CloseShapeTool textMarkCloseShape in item.TextMarkToolParam.TextMarkCloseShapes)
				{
					textMarkCloseShape.UpdateMeasurementsAndLocation();
				}
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(item.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
				UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
				List<CloseShapeTool> list_1 = new List<CloseShapeTool>();
				item.TextMarkToolParam.TextMarkCloseShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					list_1.Add(closeShapeTool_0.Clone() as CloseShapeTool);
				});
				foreach (CloseShapeTool item2 in list_1)
				{
					MirrorHelper.MirrorCloseShape(axisForFlip, item2, eFlipType_0);
					item2.UpdateMeasurementsAndLocation();
				}
				RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list_1.Cast<IDrawObject>().ToList());
				UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
				UnitPoint offSet = unitPoint2 - unitPoint;
				foreach (CloseShapeTool textMarkCloseShape2 in item.TextMarkToolParam.TextMarkCloseShapes)
				{
					MirrorHelper.MirrorCloseShapeForHorizontal(textMarkCloseShape2, unitPoint);
					textMarkCloseShape2.Move(offSet);
					textMarkCloseShape2.UpdateMeasurementsAndLocation();
				}
				RectangleF boundingRectangle3 = RectangleHelper.GetBoundingRectangle(item.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
				RectangleHelper.RectangleCenterPoint(boundingRectangle3);
				continue;
			}
			foreach (CloseShapeTool textMarkCloseShape3 in item.TextMarkToolParam.TextMarkCloseShapes)
			{
				MirrorHelper.MirrorCloseShape(axisForFlip, textMarkCloseShape3, eFlipType_0);
				textMarkCloseShape3.UpdateMeasurementsAndLocation();
			}
		}
		imgPrev.RemnantTextTools = list;
	}

	private void method_2(StockUsedPortionInfo stockUsedPortionInfo_0, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
	{
		MirrorHelper.MirrorDrawingObjects(stockUsedPortionInfo_0.GetUsedSheetDrawObjs(), eFlipType_0, rectangleF_0);
		stockUsedPortionInfo_0.UsedSheetPoints = stockUsedPortionInfo_0.UsedSheetPoints.Select((List<UnitPoint> list_0) => MirrorHelper.MirrorPoints(list_0, eFlipType_0, rectangleF_0)).ToList();
	}

	private void method_3(StockUsedPortionInfo stockUsedPortionInfo_0, double double_0, UnitPoint unitPoint_0)
	{
		List<List<UnitPoint>> usedSheetPoints = stockUsedPortionInfo_0.UsedSheetPoints;
		usedSheetPoints = usedSheetPoints.Select((List<UnitPoint> list_0) => list_0.Select((UnitPoint unitPoint_1) =>
		{
			UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, new UnitPoint(0.0, 0.0), double_0);
			return unitPoint_0 + rotatedPoint;
		}).ToList()).ToList();
		stockUsedPortionInfo_0.UsedSheetPoints = usedSheetPoints;
		stockUsedPortionInfo_0.GetUsedSheetDrawObjs().ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.RotateShape(double_0, new UnitPoint(0.0, 0.0));
			idrawObject_0.Move(unitPoint_0);
		});
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_4(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
