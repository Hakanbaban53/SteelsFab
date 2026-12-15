using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.Desktop;

public partial class StandardPartGallery : Window
{
	public ObservableCollection<AddPartDataGrid> _lstAddedShapes = new();

	public StandardPartWindowMode WindowMode { get; set; }

	public WPFCommonCanvas CurrentCanvas { get; set; }

	public StandardPartGallery() : this(StandardPartWindowMode.CAD)
	{
	}

	public StandardPartGallery(StandardPartWindowMode mode)
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "addstandardpart");
		WindowMode = mode;
		method_1();
		Closed += (_, _) => method_12();
	}

	private void method_1()
	{
		Configuration configuration = Configuration.GetConfiguration();
		string units = configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH ? "INCH" : "MM";
		string directory = Path.Combine(StandardPartLibHelper.Stdpartpath, units);
		foreach (string file in Directory.GetFiles(directory, "*.cca").OrderBy(method_2))
		{
			var card = new UcStandardPartInfo(file);
			card.PointerPressed += method_3;
			mainPanel.Children.Add(card);
		}
	}

	private static int method_2(string file)
	{
		string name = Path.GetFileNameWithoutExtension(file).ToLowerInvariant().Replace("shape", " ");
		return int.TryParse(name.Trim(), out int result) ? result : 0;
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		DisposeResources();
		Close();
	}

	private void method_3(object sender, PointerPressedEventArgs e)
	{
		if (sender is not UcStandardPartInfo card || !e.GetCurrentPoint(card).Properties.IsLeftButtonPressed)
			return;

		foreach (UcStandardPartInfo child in mainPanel.Children)
			child.Classes.Set("selected", ReferenceEquals(child, card));

		CurrentCanvas.SetStatusBarMessage(CurrentCanvas.GetStatusBarMessage("SHAPELIBRARY"), CurrentCanvas.GetStatusBarMessage("INPUT_THE_DIMENSION"));
		bool added = false;
		var editor = new AddStandardPart(card.FilePath)
		{
			AddStandradPartToList = shape =>
			{
				method_10(shape.Data.ToString(), 1);
				added = true;
			}
		};
		DialogHelper.ShowOwnedAvaloniaDialog(this, editor);
		CurrentCanvas.SetStatusBarMessage(CurrentCanvas.GetStatusBarMessage("SHAPELIBRARY"), CurrentCanvas.GetStatusBarMessage("SELECT_SHAPE"));
		if (added)
			Close();
	}

	private void method_10(string string_0, int int_0)
	{
		try
		{
			CAMShapeTool cAMShapeTool = smethod_5(string_0);
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
			{
				return;
			}
			IDrawObject drawObject = null;
			if (WindowMode == StandardPartWindowMode.CAM)
			{
				double double_ = Configuration.GetConfiguration().CuttingOffset / 2.0;
				drawObject = cAMShapeTool.Offset(double_, bool_0: false, bool_1: true);
				if (drawObject == null)
				{
					DialogHelper.ShowMessage(this, CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"),
						CommonFunction.GetUIMessage("Offset_Failure_Warning"), MessageBoxButtons.Ok,
						MessageBoxIcon.None);
					return;
				}
				CAMShapeTool cAMShapeTool2 = drawObject as CAMShapeTool;
				cAMShapeTool2.Data = string_0;
			}
			cAMShapeTool.IsSelected = false;
			SizeF size = cAMShapeTool.GetBoundingRectWOThreshold().Size;
			AddPartDataGrid addPartDataGrid = new AddPartDataGrid();
			addPartDataGrid.DrawingShapes = new List<IDrawObject> { cAMShapeTool };
			addPartDataGrid.ShapeName = Path.GetFileNameWithoutExtension(string_0);
			addPartDataGrid.FilePath = string_0;
			addPartDataGrid.Quantity = int_0;
			addPartDataGrid.Height = size.Height.Round(3);
			addPartDataGrid.Width = size.Width.Round(3);
			addPartDataGrid.DrawingFillColor = ShapeHelper.CreateRandomColor();
			addPartDataGrid.Notes = new ExtraInfo();
			AddPartDataGrid addPartDataGrid2 = addPartDataGrid;
			cAMShapeTool.DrawingFillColor = addPartDataGrid2.DrawingFillColor;
			if (drawObject != null)
			{
				(drawObject as CAMShapeTool).DrawingFillColor = cAMShapeTool.DrawingFillColor;
				addPartDataGrid2.OffsetDrawingShapes.Add(drawObject);
			}
			_lstAddedShapes.Add(addPartDataGrid2);
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private static CAMShapeTool smethod_5(string string_0)
	{
		List<IDrawObject> list = WPFStaticCanvas.OpenFile(string_0);
		list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension);
		for (int num = 0; num < list.Count; num++)
		{
			IDrawObject drawObject = list[num];
			if (drawObject.ObjectType == CommonEnums.eShape.Rectangle)
			{
				list[num] = drawObject.GetPolyLine();
			}
		}
		list = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list, bool_0: false);
		return new CAMShapeTool(list);
	}

	public void DisposeResources()
	{
		method_12();
		_lstAddedShapes = new ObservableCollection<AddPartDataGrid>();
		CurrentCanvas = null;
	}

	private void method_12()
	{
		foreach (UcStandardPartInfo card in mainPanel.Children)
		{
			card.PointerPressed -= method_3;
			card.DisposeResources();
		}
		mainPanel.Children.Clear();
	}
}
