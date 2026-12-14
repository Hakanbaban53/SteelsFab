using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmStockSheetSaveDialog : WindowBase, IComponentConnector
{
	[CompilerGenerated]
	private sealed class Class2428
	{
		public CommonEnums.eFlipType eFlipType_0;

		public RectangleF rectangleF_0;

		public List<UnitPoint> method_0(List<UnitPoint> list_0)
		{
			return MirrorHelper.MirrorPoints(list_0, eFlipType_0, rectangleF_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2429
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

	public static readonly DependencyProperty SelectedStockSheetInfoProperty = DependencyProperty.Register("SelectedStockSheetInfo", typeof(StockUsedSheetInfo), typeof(FrmStockSheetSaveDialog), new UIPropertyMetadata(null));

	private bool bool_0;

	public StockUsedSheetInfo SelectedStockSheetInfo
	{
		get
		{
			return (StockUsedSheetInfo)GetValue(SelectedStockSheetInfoProperty);
		}
		set
		{
			SetValue(SelectedStockSheetInfoProperty, value);
		}
	}

	public FrmStockSheetSaveDialog(StockUsedSheetInfo stockUsedSheetInfo_0)
	{
		SelectedStockSheetInfo = stockUsedSheetInfo_0;
		InitializeComponent();
	}

	private void frmMain_Loaded(object sender, RoutedEventArgs e)
	{
		txtSheetCode.Focus();
	}

	private void btnOK_Click(object sender, RoutedEventArgs e)
	{
		if (ValidateWindow())
		{
			DialogResult = true;
			Close();
		}
	}

	private void btnMirrorH_Click(object sender, RoutedEventArgs e)
	{
		method_1(rectangleF_0: new RectangleF(0.0, 0.0, SelectedStockSheetInfo.Width, SelectedStockSheetInfo.Height), stockUsedPortionInfo_0: SelectedStockSheetInfo.UsedPortionInfo, eFlipType_0: CommonEnums.eFlipType.YFlip);
		imgPrev.Invalidate();
	}

	private void btnMirrorV_Click(object sender, RoutedEventArgs e)
	{
		method_1(rectangleF_0: new RectangleF(0.0, 0.0, SelectedStockSheetInfo.Width, SelectedStockSheetInfo.Height), stockUsedPortionInfo_0: SelectedStockSheetInfo.UsedPortionInfo, eFlipType_0: CommonEnums.eFlipType.XFlip);
		imgPrev.Invalidate();
	}

	private void btnRotateCW_Click(object sender, RoutedEventArgs e)
	{
		UnitPoint unitPoint_ = new UnitPoint(0.0, SelectedStockSheetInfo.Width);
		double width = SelectedStockSheetInfo.Width;
		SelectedStockSheetInfo.Width = SelectedStockSheetInfo.Height;
		SelectedStockSheetInfo.Height = width;
		method_2(SelectedStockSheetInfo.UsedPortionInfo, -90.0, unitPoint_);
		imgPrev.Invalidate();
	}

	private void btnRotateCCW_Click(object sender, RoutedEventArgs e)
	{
		UnitPoint unitPoint_ = new UnitPoint(SelectedStockSheetInfo.Height, 0.0);
		double width = SelectedStockSheetInfo.Width;
		SelectedStockSheetInfo.Width = SelectedStockSheetInfo.Height;
		SelectedStockSheetInfo.Height = width;
		method_2(SelectedStockSheetInfo.UsedPortionInfo, 90.0, unitPoint_);
		imgPrev.Invalidate();
	}

	private void method_1(StockUsedPortionInfo stockUsedPortionInfo_0, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
	{
		MirrorHelper.MirrorDrawingObjects(stockUsedPortionInfo_0.GetUsedSheetDrawObjs(), eFlipType_0, rectangleF_0);
		stockUsedPortionInfo_0.UsedSheetPoints = stockUsedPortionInfo_0.UsedSheetPoints.Select((List<UnitPoint> list_0) => MirrorHelper.MirrorPoints(list_0, eFlipType_0, rectangleF_0)).ToList();
	}

	private void method_2(StockUsedPortionInfo stockUsedPortionInfo_0, double double_0, UnitPoint unitPoint_0)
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

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_3(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
