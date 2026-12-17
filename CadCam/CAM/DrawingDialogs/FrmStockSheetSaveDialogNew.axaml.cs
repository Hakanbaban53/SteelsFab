using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SkiaSharp;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.Rendering;
using AvMedia = Avalonia.Media;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class FrmStockSheetSaveDialogNew : Window
{
	private Avalonia.Matrix previewTransform;
	private bool previewReady;
	private class Class2419
	{
		[CompilerGenerated]
		private CAMShapeTool camshapeTool_0;

		[CompilerGenerated]
		private SKPath geometry_0;

		[CompilerGenerated]
		private List<UsedPortionTool> list_0;

		[CompilerGenerated]
		private StockUsedSheetInfo stockUsedSheetInfo_0;

		[CompilerGenerated]
		private TextTool textTool_0;

		public CAMShapeTool CAMShapeTool_0
		{
			[CompilerGenerated]
			get
			{
				return camshapeTool_0;
			}
			[CompilerGenerated]
			set
			{
				camshapeTool_0 = value;
			}
		}

		public SKPath Geometry_0
		{
			[CompilerGenerated]
			get
			{
				return geometry_0;
			}
			[CompilerGenerated]
			set
			{
				geometry_0 = value;
			}
		}

		public List<UsedPortionTool> List_0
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

		public StockUsedSheetInfo StockUsedSheetInfo_0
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

		public TextTool TextTool_0
		{
			[CompilerGenerated]
			get
			{
				return textTool_0;
			}
			[CompilerGenerated]
			set
			{
				textTool_0 = value;
			}
		}

		public Class2419()
		{
			List_0 = new List<UsedPortionTool>();
		}
	}

	public Command.RemnantCommand.SaveSheetStockDelegate SaveSheetStockDelegate;
	[CompilerGenerated]
	private StockHelper.DummyUsedSheetInfo dummyUsedSheetInfo_0;

	[CompilerGenerated]
	private Class2419 class2419_0;

	[CompilerGenerated]
	private List<Class2419> list_0;

	[CompilerGenerated]
	private UcStockSheetSaveDialog ucStockSheetSaveDialog_0;

	[CompilerGenerated]
	private Configuration configuration_0;

	private StockHelper.DummyUsedSheetInfo _DummyUsedSheetInfo
	{
		[CompilerGenerated]
		get
		{
			return dummyUsedSheetInfo_0;
		}
		[CompilerGenerated]
		set
		{
			dummyUsedSheetInfo_0 = value;
		}
	}

	private Class2419 _SelectedStockSheetDetail
	{
		[CompilerGenerated]
		get
		{
			return class2419_0;
		}
		[CompilerGenerated]
		set
		{
			class2419_0 = value;
		}
	}

	private List<Class2419> _StockSheetDetails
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

	private UcStockSheetSaveDialog ucStockSheetSaveDialog
	{
		[CompilerGenerated]
		get
		{
			return ucStockSheetSaveDialog_0;
		}
		[CompilerGenerated]
		set
		{
			ucStockSheetSaveDialog_0 = value;
		}
	}

	private Configuration _ConfigurationSettings
	{
		[CompilerGenerated]
		get
		{
			return configuration_0;
		}
		[CompilerGenerated]
		set
		{
			configuration_0 = value;
		}
	}

	public FrmStockSheetSaveDialogNew() : this(new StockHelper.DummyUsedSheetInfo())
	{
	}

	public FrmStockSheetSaveDialogNew(StockHelper.DummyUsedSheetInfo dummyUsedSheetInfo_1)
	{
		_DummyUsedSheetInfo = dummyUsedSheetInfo_1;
		InitializeComponent();
		FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? AvMedia.FlowDirection.RightToLeft : AvMedia.FlowDirection.LeftToRight;
		DialogHelper.ApplyDialogResources(this, "frmstocksheetsavedialognew");
	}

	protected void btnOk_Click(object sender, EventArgs e)
	{
		if (ucStockSheetSaveDialog != null)
		{
			if (SaveSheetStockDelegate?.Invoke(_SelectedStockSheetDetail.StockUsedSheetInfo_0, false) == true)
			{
				method_8();
				_SelectedStockSheetDetail.CAMShapeTool_0.DrawingFillColor = AvMedia.Colors.LightYellow.ToString("X", null);
				RefreshPreview();
			}
		}
	}

	protected void btnCancel_Click(object sender, EventArgs e)
	{
		method_8();
	}

	private void frmMain_Loaded(object sender, RoutedEventArgs e)
	{
		_ConfigurationSettings = Configuration.GetConfiguration();
		method_1(_DummyUsedSheetInfo);
		RefreshPreview();
		AppTheme.Changed += ThemeChanged;
	}

	private void btnClose_Click(object sender, RoutedEventArgs e) => Close();

	private void PreviewSizeChanged(object sender, SizeChangedEventArgs e) => RefreshPreview();

	private void ThemeChanged(object sender, EventArgs e) => RefreshPreview();

	protected override void OnClosed(EventArgs e)
	{
		AppTheme.Changed -= ThemeChanged;
		foreach (var detail in _StockSheetDetails ?? [])
			detail.Geometry_0.Dispose();
		base.OnClosed(e);
	}

	private void frmMain_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key != Key.Escape)
			return;

		e.Handled = true;
		if (pnlSaveDialog.IsVisible)
			method_8();
		else
			Close();
	}

	private void PreviewPointerPressed(object sender, PointerPressedEventArgs e)
	{
		if (!previewReady || (e.Pointer.Type != PointerType.Touch && !e.GetCurrentPoint(previewViewport).Properties.IsLeftButtonPressed) ||
			!previewTransform.TryInvert(out var inverse))
			return;

		Point point = e.GetPosition(previewViewport).Transform(inverse);
		var mousePoint = new UnitPoint(point.X, -point.Y);
		Class2419 @class = method_6(mousePoint);
		if (@class != null)
		{
			method_7(@class);
		}
	}

	private void method_1(StockHelper.DummyUsedSheetInfo dummyUsedSheetInfo_1)
	{
		if (dummyUsedSheetInfo_1.LatestStockUsedSheetInfos.IsNullOrEmpty())
		{
			return;
		}
		_StockSheetDetails = new List<Class2419>();
		StockUsedSheetInfo oldStockUsedSheetInfo = dummyUsedSheetInfo_1.OldStockUsedSheetInfo;
		List<StockUsedSheetInfo> latestStockUsedSheetInfos = dummyUsedSheetInfo_1.LatestStockUsedSheetInfos;
		List<CloseShapeTool> reusableCloseShapes = dummyUsedSheetInfo_1.ReusableCloseShapes;
		List<UsedPortionTool> list_ = null;
		if (oldStockUsedSheetInfo != null)
		{
			list_ = StockHelper.CreateUsedPortionTools(oldStockUsedSheetInfo);
		}
		foreach (StockUsedSheetInfo item in latestStockUsedSheetInfos)
		{
			List<UsedPortionTool> list2 = StockHelper.CreateUsedPortionTools(item);
			if (list2 == null)
			{
				return;
			}
			RectangleF remainingSheetBoundingBox = item.RemainingSheetBoundingBox;
			CAMShapeTool cAMShapeTool = RemnantHelper.smethod_36(remainingSheetBoundingBox, _ConfigurationSettings.BackgroundColor);
			if (cAMShapeTool == null)
			{
				continue;
			}
			Class2419 @class = new Class2419();
			@class.CAMShapeTool_0 = cAMShapeTool;
			Class2419 class2 = @class;
			var geometry = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(cAMShapeTool));
			class2.Geometry_0 = geometry;
			class2.StockUsedSheetInfo_0 = item;
			_StockSheetDetails.Add(class2);
			CloseShapeTool closeShapeTool_0 = null;
			int num = latestStockUsedSheetInfos.IndexOf(item);
			if (num != -1 && reusableCloseShapes != null)
			{
				closeShapeTool_0 = reusableCloseShapes[num];
			}
			foreach (UsedPortionTool item2 in list2)
			{
				class2.List_0.Add(item2);
				using var cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(item2));
				ShapeClippingHelper.Exclude(geometry, cut);
			}
			if (closeShapeTool_0 != null)
			{
				List<CloseShapeTool> list3 = reusableCloseShapes.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2 != closeShapeTool_0).ToList();
				if (!list3.IsNullOrEmpty())
				{
					foreach (CloseShapeTool item3 in list3)
					{
						using var cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(item3));
						ShapeClippingHelper.Exclude(geometry, cut);
					}
				}
			}
			List<UsedPortionTool> list4 = method_5(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, list_);
			if (!list4.IsNullOrEmpty())
			{
				class2.List_0.AddRange(list4);
				foreach (UsedPortionTool item4 in list4)
				{
					using var cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(item4));
					ShapeClippingHelper.Exclude(geometry, cut);
				}
				item.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(class2.List_0);
			}
			if (geometry.IsEmpty && list2.IsNullOrEmpty() && list4.IsNullOrEmpty())
			{
				geometry.Dispose();
				class2.Geometry_0 = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(cAMShapeTool));
			}
		}
		foreach (var detail in _StockSheetDetails)
		{
			var contours = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(detail.Geometry_0));
			if (contours.Count == 0)
			{
				continue;
			}
			var stockUsedSheetInfo = detail.StockUsedSheetInfo_0;
			CloseShapeTool closeShapeTool = RemnantHelper.smethod_61(stockUsedSheetInfo.RemainingSheetBoundingBox, contours);
			if (closeShapeTool == null)
			{
				continue;
			}
			CAMShapeTool cAMShapeTool2 = RemnantHelper.smethod_36(stockUsedSheetInfo.RemainingSheetBoundingBox, _ConfigurationSettings.BackgroundColor);
			if (cAMShapeTool2 == null)
			{
				continue;
			}
			using var pathGeometry = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(cAMShapeTool2));
			using var outer = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShapeTool));
			ShapeClippingHelper.Exclude(pathGeometry, outer);
			if (pathGeometry.IsEmpty)
			{
				continue;
			}
			List<CloseShapeTool> list5 = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(pathGeometry));
			if (list5 == null || list5.Count == 0)
			{
				continue;
			}
			List<UsedPortionTool> list6 = StockHelper.CreateUsedPortionTools(stockUsedSheetInfo);
			if (list6 == null)
			{
				continue;
			}
			using var geometry2 = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(cAMShapeTool2));
			foreach (CloseShapeTool item5 in list5)
			{
				UsedPortionTool usedPortionTool = new UsedPortionTool();
				usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = item5;
				usedPortionTool.UpdateShapeLocation();
				list6.Add(usedPortionTool);
				using var cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(item5));
				ShapeClippingHelper.Exclude(geometry2, cut);
			}
			foreach (UsedPortionTool item6 in list6)
			{
				using var cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(item6));
				if (ShapeClippingHelper.IsInside(cut, geometry2))
				{
					ShapeClippingHelper.Exclude(geometry2, cut);
				}
			}
			if (!geometry2.IsEmpty)
			{
				detail.Geometry_0.Dispose();
				detail.Geometry_0 = new SKPath(geometry2);
			}
			stockUsedSheetInfo.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(list6);
		}
		foreach (Class2419 stockSheetDetail in _StockSheetDetails)
		{
			if (!stockSheetDetail.Geometry_0.IsEmpty)
			{
				stockSheetDetail.TextTool_0 = RemnantHelper.CreateStockSizeLabel(stockSheetDetail.Geometry_0,
					stockSheetDetail.StockUsedSheetInfo_0.RemainingSheetBoundingBox);
			}
		}
	}

	private void RefreshPreview()
	{
		if (_StockSheetDetails == null)
			return;

		var viewport = previewViewport.Bounds.Size;
		var sheetBounds = _DummyUsedSheetInfo.SheetRectangle;
		var sheet = new Rect(sheetBounds.Left, -sheetBounds.Bottom, sheetBounds.Width, sheetBounds.Height);
		bool rotated = _ConfigurationSettings.SheetPosition == CommonEnums.SheetPosition.Type2;
		previewTransform = StockSheetPreview.CreateTransform(sheet, viewport, rotated, out var scale);
		previewReady = double.IsFinite(scale) && scale > 0;
		if (!previewReady)
		{
			previewCamCanvas.Source = null;
			return;
		}

		var colors = new DisplayColors(_ConfigurationSettings, screen: true);
		var outline = new AvMedia.Pen(colors.GetBrush(colors.DrawingColor), 1 / scale);
		var marking = new AvMedia.Pen(colors.GetBrush(colors.MarkingColor), 1 / scale);
		var partBrushes = new Dictionary<string, AvMedia.IBrush>();
		var defaultFill = _ConfigurationSettings.BackgroundColor.ToString("X", null);
		var drawing = new AvMedia.DrawingGroup();
		using (var context = drawing.Open())
		{
			var bounds = new Rect(viewport);
			context.FillRectangle(AvMedia.Brushes.Transparent, bounds);
			using var clip = context.PushClip(bounds);
			using var world = context.PushTransform(previewTransform);
			context.DrawRectangle(null, outline, sheet);
			foreach (var stockSheetDetail in _StockSheetDetails)
			{
				var fillColor = stockSheetDetail.CAMShapeTool_0.DrawingFillColor;
				var fill = string.Equals(fillColor, defaultFill, StringComparison.Ordinal)
					? colors.GetBrush(colors.SheetColor)
					: CamGeometry.PartBrush(partBrushes, fillColor);
				if (!stockSheetDetail.Geometry_0.IsEmpty)
					context.DrawGeometry(fill, outline, ShapeClippingHelper.ToGeometry(stockSheetDetail.Geometry_0));
				if (stockSheetDetail.TextTool_0 is { } label)
				{
					var ink = fill is AvMedia.ISolidColorBrush solid
						? CanvasTheme.Ink(colors.DrawingColor, solid.Color)
						: colors.DrawingColor;
					CanvasObjectDrawing.Draw(context, label, new AvMedia.Pen(colors.GetBrush(ink), 1 / scale));
				}
			}
			foreach (var text in _DummyUsedSheetInfo.RemnantMarkingTextInfos ?? [])
			{
				foreach (var contour in text.TextMarkToolParam.TextMarkCloseShapes)
					CanvasObjectDrawing.Draw(context, contour, marking);
			}
		}
		previewCamCanvas.Source = new AvMedia.DrawingImage { Drawing = drawing };
	}

	private StockUsedSheetInfo method_3(StockUsedSheetInfo stockUsedSheetInfo_0)
	{
		if (stockUsedSheetInfo_0 == null)
		{
			return null;
		}
		UnitPoint unitPoint = new UnitPoint(0.0 - stockUsedSheetInfo_0.RemainingSheetBoundingBox.Left, 0.0 - stockUsedSheetInfo_0.RemainingSheetBoundingBox.Top);
		for (int i = 0; i < stockUsedSheetInfo_0.UsedPortionInfo.UsedSheetPoints.Count; i++)
		{
			for (int j = 0; j < stockUsedSheetInfo_0.UsedPortionInfo.UsedSheetPoints[i].Count; j++)
			{
				stockUsedSheetInfo_0.UsedPortionInfo.UsedSheetPoints[i][j] = stockUsedSheetInfo_0.UsedPortionInfo.UsedSheetPoints[i][j] + unitPoint;
			}
		}
		return stockUsedSheetInfo_0;
	}

	private List<UsedPortionTool> method_5(CloseShapeTool closeShapeTool_0, List<UsedPortionTool> list_1)
	{
		if (list_1.IsNullOrEmpty())
		{
			return null;
		}
		List<UsedPortionTool> list = new List<UsedPortionTool>();
		foreach (UsedPortionTool item in list_1)
		{
			RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(item.BoundingBox.Left, item.BoundingBox.Top), item.BoundingBox.Width, item.BoundingBox.Height));
			CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
			if (closeShapeTool != null && CanvasCommandHelper.CheckIntersection(closeShapeTool, null, closeShapeTool_0, null, bool_1: false, bool_2: false, bool_3: false, bool_4: false) != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private Class2419 method_6(UnitPoint unitPoint_0)
	{
		foreach (Class2419 stockSheetDetail in _StockSheetDetails)
		{
			var geometry = stockSheetDetail.Geometry_0;
			if (geometry.Contains((float)unitPoint_0.XWhole, (float)-unitPoint_0.YWhole))
			{
				return stockSheetDetail;
			}
		}
		return null;
	}

	private void method_7(Class2419 class2419_1)
	{
		if (class2419_1 == null)
		{
			return;
		}
		StockUsedPortionInfo stockUsedPortionInfo = null;
		CAMShapeTool cAMShapeTool = RemnantHelper.smethod_36(class2419_1.StockUsedSheetInfo_0.RemainingSheetBoundingBox, AvMedia.Colors.White);
		if (cAMShapeTool != null)
		{
			using var pathGeometry = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(cAMShapeTool));
			ShapeClippingHelper.Exclude(pathGeometry, class2419_1.Geometry_0);
			if (!pathGeometry.IsEmpty)
			{
				List<CloseShapeTool> list = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(pathGeometry));
				if (list != null && list.Count > 0)
				{
					List<UsedPortionTool> list2 = StockHelper.smethod_10(list, null);
					if (list2 != null && list2.Count > 0)
					{
						stockUsedPortionInfo = StockHelper.CreateUsedPortionInfo(list2);
					}
				}
			}
		}
		StockUsedSheetInfo stockUsedSheetInfo = class2419_1.StockUsedSheetInfo_0.Clone() as StockUsedSheetInfo;
		if (stockUsedPortionInfo != null)
		{
			stockUsedSheetInfo.UsedPortionInfo = stockUsedPortionInfo;
		}
		StockUsedSheetInfo stockUsedSheetInfo_ = method_3(stockUsedSheetInfo);
		_SelectedStockSheetDetail = new Class2419
		{
			TextTool_0 = class2419_1.TextTool_0,
			CAMShapeTool_0 = class2419_1.CAMShapeTool_0,
			StockUsedSheetInfo_0 = stockUsedSheetInfo_,
			List_0 = class2419_1.List_0.Select((UsedPortionTool usedPortionTool_0) => usedPortionTool_0.Clone() as UsedPortionTool).ToList()
		};
		if (_SelectedStockSheetDetail != null)
		{
			pnlPreviewCanvas.IsVisible = false;
			pnlSaveDialog.IsVisible = true;
			ucStockSheetSaveDialog = new UcStockSheetSaveDialog();
			ucStockSheetSaveDialog.ExecuteOkMethod += btnOk_Click;
			ucStockSheetSaveDialog.ExecuteCancelMethod += btnCancel_Click;
			ucStockSheetSaveDialog.UpdateStockUsedSheetInfo(_SelectedStockSheetDetail.StockUsedSheetInfo_0);
			pnlSaveDialog.Children.Add(ucStockSheetSaveDialog);
		}
	}

	private void method_8()
	{
		pnlSaveDialog.Children.Clear();
		pnlSaveDialog.IsVisible = false;
		pnlPreviewCanvas.IsVisible = true;
		ucStockSheetSaveDialog = null;
		btnClose.Focus();
	}
}
