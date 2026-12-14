using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class NewSheetInputParam
{
	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private double double_1;

	[CompilerGenerated]
	private StockSheetInfo stockSheetInfo_0;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	[LocalizedDisplayName("Length")]
	[MaxDoubleValueLength(7)]
	[LocCategory("")]
	[GreaterThanZeroValue]
	[LocalizedDescription("ENTER_SHEET_SIZE")]
	public double Width
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	[GreaterThanZeroValue]
	[LocalizedDescription("ENTER_SHEET_SIZE")]
	[MaxDoubleValueLength(7)]
	[LocalizedDisplayName("Width")]
	[LocCategory("")]
	public double Height
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	public StockSheetInfo SelectedStockSheetInfo
	{
		[CompilerGenerated]
		get
		{
			return stockSheetInfo_0;
		}
		[CompilerGenerated]
		set
		{
			stockSheetInfo_0 = value;
		}
	}

	public bool HasSheetStock
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public bool IsDXFSheet
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	[LocalizedDisplayName("STOCK_MANAGEMENT")]
	[LocCategory("STOCK_MANAGEMENT")]
	private void method_0(object sender, RoutedEventArgs e)
	{
		Window typedParent = WPFCommon.GetTypedParent<Window>(sender as DependencyObject);
		FrmStockSheetSelection frmStockSheetSelection = new FrmStockSheetSelection();
		DialogHelper.ShowAvaloniaDialog(typedParent, frmStockSheetSelection);
		if (frmStockSheetSelection.Accepted)
		{
			HasSheetStock = true;
			SelectedStockSheetInfo = frmStockSheetSelection.SelectedStockSheetInfo;
			if (typedParent != null)
			{
				typedParent.DialogResult = true;
				typedParent.Close();
			}
		}
	}

	[LocalizedDisplayName("ImportDxf")]
	[LocCategory("ImportDxf")]
	private void method_1(object sender, RoutedEventArgs e)
	{
		Window typedParent = WPFCommon.GetTypedParent<Window>(sender as DependencyObject);
		string path = FileManager.SelectWindowsFile(typedParent, CommonEnums.FileExtension.DXF);
		if (path == null)
		{
			return;
		}
		List<CAMShapeTool> shapes = ImportDxfHelper.RetriveCamShapesFromFilePath(path);
		if (shapes?.Count != 1 || shapes[0].CAMShapeParam.ClosedShapeOuterLayer == null)
		{
			ImportDxfHelper.ShowFailedToLoadDXFSheet();
			return;
		}
		CAMShapeTool cAMShapeTool = shapes[0];
		cAMShapeTool.CAMShapeParam.CommonCutObjects.Clear();
		cAMShapeTool.CAMShapeParam.MarkingShapes.Clear();
		cAMShapeTool.CAMShapeParam.OpenShapes.Clear();
		UnitPoint offSet = new UnitPoint(0.0 - cAMShapeTool.BoundingBox.X, 0.0 - cAMShapeTool.BoundingBox.Y);
		cAMShapeTool.Move(offSet);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		RectangleF rectangleF = new RectangleF(0.0, 0.0 - cAMShapeTool.BoundingBox.Height, cAMShapeTool.BoundingBox.Width, cAMShapeTool.BoundingBox.Height);
		RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0.0, 0.0), rectangleF.Width, rectangleF.Height));
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
		if (closeShapeTool == null)
		{
			return;
		}
		List<CloseShapeTool> usedOuterCloseShapes = ImportDxfHelper.GetUsedOuterCloseShapes(closeShapeTool, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
		List<UsedPortionTool> list2 = new List<UsedPortionTool>();
		for (int i = 0; i < usedOuterCloseShapes.Count; i++)
		{
			CloseShapeTool closeShapeTool_ = usedOuterCloseShapes[i];
			UsedPortionTool item = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_, bool_0: true);
			list2.Add(item);
		}
		for (int j = 0; j < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
		{
			CloseShapeTool closeShapeTool_2 = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[j];
			UsedPortionTool item2 = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_2, bool_0: true);
			list2.Add(item2);
		}
		StockUsedSheetInfo stockUsedSheetInfo = new StockUsedSheetInfo();
		stockUsedSheetInfo.StockSheetInfoId = -1;
		stockUsedSheetInfo.MeasurementUnit = Configuration.GetConfiguration().MeasurementUnit;
		stockUsedSheetInfo.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(list2);
		StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
		RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(new Point(rectangleF.X, rectangleF.Y), new Size(rectangleF.Width, rectangleF.Height)));
		rectangleGeometry.Transform = Display.CurrentTransform as Transform;
		Geometry geometry = rectangleGeometry;
		for (int k = 0; k < list2.Count; k++)
		{
			UsedPortionTool usedPortionTool = list2[k];
			if (usedPortionTool != null)
			{
				Geometry geometry2 = usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry.Clone();
				geometry2.Transform = Display.CurrentTransform as Transform;
				geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
			}
		}
		stockUsedSheetInfo2.Height = geometry.Bounds.Height.Round(2);
		stockUsedSheetInfo2.Width = geometry.Bounds.Width.Round(2);
		stockUsedSheetInfo2.UsedPortionInfo = null;
		StockUsedPortionInfo stockUsedPortionInfo = (stockUsedSheetInfo2.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(list2));
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(stockUsedPortionInfo.UsedSheetDrawObjs.ToList());
		stockUsedSheetInfo2.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
		stockUsedSheetInfo2.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
		SelectedStockSheetInfo = stockUsedSheetInfo2;
		IsDXFSheet = true;
		HasSheetStock = true;
		if (typedParent != null)
		{
			typedParent.DialogResult = true;
			typedParent.Close();
		}
	}
}
