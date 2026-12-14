using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.Desktop;

public partial class StandardPartGallery : WindowBase, IComponentConnector
{
	[CompilerGenerated]
	private sealed class Class167
	{
		public DataGridRow dataGridRow_0;

		public HitTestResultBehavior method_0(HitTestResult hitTestResult_0)
		{
			DataGridRow dataGridRow = smethod_4<DataGridRow>(hitTestResult_0.VisualHit);
			if (dataGridRow != null)
			{
				dataGridRow_0 = dataGridRow;
				return HitTestResultBehavior.Stop;
			}
			return HitTestResultBehavior.Continue;
		}
	}

	public ObservableCollection<AddPartDataGrid> _lstAddedShapes = new ObservableCollection<AddPartDataGrid>();

	private bool bool_0;

	[CompilerGenerated]
	private StandardPartWindowMode standardPartWindowMode_0;

	[CompilerGenerated]
	private WPFCommonCanvas wpfcommonCanvas_0;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_0;

	public StandardPartWindowMode WindowMode
	{
		[CompilerGenerated]
		get
		{
			return standardPartWindowMode_0;
		}
		[CompilerGenerated]
		set
		{
			standardPartWindowMode_0 = value;
		}
	}

	public WPFCommonCanvas CurrentCanvas
	{
		[CompilerGenerated]
		get
		{
			return wpfcommonCanvas_0;
		}
		[CompilerGenerated]
		set
		{
			wpfcommonCanvas_0 = value;
		}
	}

	public StandardPartGallery(StandardPartWindowMode standardPartWindowMode_1)
	{
		InitializeComponent();
		method_1();
		WindowMode = standardPartWindowMode_1;
		dgvShapeDetails.ItemsSource = _lstAddedShapes;
		if (WindowMode == StandardPartWindowMode.CAD)
		{
			dgvShapeDetails.ColumnFromDisplayIndex(2).IsReadOnly = true;
			dgvShapeDetails.ContextMenu = null;
		}
	}

	private void method_1()
	{
		string stdpartpath = StandardPartLibHelper.Stdpartpath;
		Configuration configuration = Configuration.GetConfiguration();
		stdpartpath = ((configuration.MeasurementUnit != CommonEnums.eMeasurementUnit.INCH) ? (stdpartpath + "\\\\MM") : (stdpartpath + "\\\\INCH"));
		List<string> list = (from string_0 in Directory.GetFiles(stdpartpath, "*.cca")
			orderby method_2(string_0)
			select string_0).ToList();
		foreach (string item in list)
		{
			UcStandardPartInfo ucStandardPartInfo = new UcStandardPartInfo(item);
			ucStandardPartInfo.MouseLeftButtonDown += method_3;
			mainPanel.Children.Add(ucStandardPartInfo);
		}
	}

	private int method_2(string string_0)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_0);
		fileNameWithoutExtension = fileNameWithoutExtension.ToLowerInvariant().Replace("shape", " ");
		int result = 0;
		int.TryParse(fileNameWithoutExtension.Trim(), out result);
		return result;
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		DisposeResources();
		Close();
	}

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void method_3(object sender, MouseButtonEventArgs e)
	{
		foreach (UcStandardPartInfo child in mainPanel.Children)
		{
			child.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, "ThemeSurface");
		}
		UcStandardPartInfo ucStandardPartInfo2 = sender as UcStandardPartInfo;
		ucStandardPartInfo2.SetResourceReference(System.Windows.Controls.Control.BackgroundProperty, "ThemeSelected");
		CurrentCanvas.SetStatusBarMessage(CurrentCanvas.GetStatusBarMessage("SHAPELIBRARY"), CurrentCanvas.GetStatusBarMessage("INPUT_THE_DIMENSION"));
		var addStandardPart = new AddStandardPart(ucStandardPartInfo2.FilePath) { AddStandradPartToList = method_4 };
		DialogHelper.ShowAvaloniaDialog(this, addStandardPart);
		CurrentCanvas.SetStatusBarMessage(CurrentCanvas.GetStatusBarMessage("SHAPELIBRARY"), CurrentCanvas.GetStatusBarMessage("SELECT_SHAPE"));
	}

	private void method_4(CAMShapeTool camshapeTool_0)
	{
		method_10(camshapeTool_0.Data.ToString(), 1);
		Close();
	}

	private void method_5(object sender, KeyEventArgs e)
	{
		Key key = e.Key;
		if (key == Key.Return)
		{
			if (dgvShapeDetails.IsFocused)
			{
				smethod_3(btnOk);
			}
			else
			{
				smethod_3(dgvShapeDetails);
			}
		}
	}

	private void method_6(object sender, KeyEventArgs e)
	{
		if (dgvShapeDetails.SelectedIndex == -1)
		{
			return;
		}
		switch (e.Key)
		{
		case Key.Up:
			if (dgvShapeDetails.CommitEdit() && dgvShapeDetails.SelectedIndex != 0)
			{
				dgvShapeDetails.SelectedIndex--;
				dgvShapeDetails.SelectedItem = dgvShapeDetails.Items[dgvShapeDetails.SelectedIndex];
				dgvShapeDetails.CurrentCell = new DataGridCellInfo(dgvShapeDetails.SelectedItem, dgvShapeDetails.Columns[2]);
				dgvShapeDetails.SelectedItem = dgvShapeDetails.CurrentCell.Item;
				dgvShapeDetails.BeginEdit();
			}
			break;
		case Key.Down:
			if (dgvShapeDetails.CommitEdit() && dgvShapeDetails.SelectedIndex != dgvShapeDetails.Items.Count)
			{
				dgvShapeDetails.SelectedIndex++;
				dgvShapeDetails.SelectedItem = dgvShapeDetails.Items[dgvShapeDetails.SelectedIndex];
				dgvShapeDetails.CurrentCell = new DataGridCellInfo(dgvShapeDetails.SelectedItem, dgvShapeDetails.Columns[2]);
				dgvShapeDetails.SelectedItem = dgvShapeDetails.CurrentCell.Item;
				dgvShapeDetails.BeginEdit();
			}
			break;
		case Key.Return:
			e.Handled = true;
			break;
		}
	}

	private void method_7(object sender, MouseButtonEventArgs e)
	{
		DataGrid dataGrid = sender as DataGrid;
		Point position = e.GetPosition(dataGrid);
		DataGridRow dataGridRow_0 = null;
		VisualTreeHelper.HitTest(dataGrid, null, (HitTestResult hitTestResult_0) =>
		{
			DataGridRow dataGridRow = smethod_4<DataGridRow>(hitTestResult_0.VisualHit);
			if (dataGridRow != null)
			{
				dataGridRow_0 = dataGridRow;
				return HitTestResultBehavior.Stop;
			}
			return HitTestResultBehavior.Continue;
		}, new PointHitTestParameters(position));
		if (dataGridRow_0 != null)
		{
			dataGridRow_0.IsSelected = true;
			dgvShapeDetails.CurrentItem = dataGridRow_0.Item;
		}
	}

	private void method_8(object sender, RoutedEventArgs e)
	{
		DataGrid dataGrid = sender as DataGrid;
		DependencyObject dependencyObject = dataGrid;
		while (!(dependencyObject is Button))
		{
			dependencyObject = VisualTreeHelper.GetChild(dependencyObject, 0);
		}
		Button button = dependencyObject as Button;
		button.Command = null;
		button.Click += smethod_2;
	}

	private static void smethod_2(object sender, RoutedEventArgs e)
	{
		Button button = sender as Button;
		DependencyObject dependencyObject = button;
		while (!(dependencyObject is DataGrid))
		{
			dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
		}
		DataGrid dataGrid = dependencyObject as DataGrid;
		if (dataGrid.SelectedItems.Count < dataGrid.Items.Count)
		{
			dataGrid.SelectAll();
			dataGrid.Focus();
		}
		else
		{
			dataGrid.UnselectAll();
		}
		e.Handled = true;
	}

	private void method_9(object sender, DataGridRowEventArgs e)
	{
		e.Row.Header = (e.Row.GetIndex() + 1).ToString();
	}

	private static void smethod_3(Control control_0)
	{
		object target = typeof(KeyboardNavigation).InvokeMember("Current", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetProperty, null, null, null);
		object obj = typeof(KeyboardNavigation).InvokeMember("GetActiveElement", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, target, new object[1] { control_0 });
		if (obj is IInputElement element)
		{
			Keyboard.Focus(element);
		}
		else
		{
			control_0.Focus();
		}
	}

	private static T smethod_4<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		DependencyObject parent = VisualTreeHelper.GetParent(dependencyObject_0);
		if (parent == null)
		{
			return null;
		}
		T val = parent as T;
		return val ?? smethod_4<T>(parent);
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
					Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("Offset_Failure_Warning"));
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

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
	}

	private void cmiSetQtyAllParts_Click(object sender, RoutedEventArgs e)
	{
		dgvShapeDetails.CommitEdit();
		dgvShapeDetails.BeginInit();
		if (!(dgvShapeDetails.SelectedItem is AddPartDataGrid addPartDataGrid))
		{
			return;
		}
		foreach (object item in (IEnumerable)dgvShapeDetails.Items)
		{
			if (item is AddPartDataGrid addPartDataGrid2 && addPartDataGrid2 != addPartDataGrid)
			{
				addPartDataGrid2.Quantity = addPartDataGrid.Quantity;
			}
		}
		dgvShapeDetails.EndInit();
	}

	private void cmiSetQtySelParts_Click(object sender, RoutedEventArgs e)
	{
		dgvShapeDetails.CommitEdit();
		dgvShapeDetails.BeginInit();
		if (!(dgvShapeDetails.CurrentItem is AddPartDataGrid addPartDataGrid))
		{
			return;
		}
		foreach (object selectedItem in dgvShapeDetails.SelectedItems)
		{
			if (selectedItem is AddPartDataGrid addPartDataGrid2)
			{
				addPartDataGrid2.Quantity = addPartDataGrid.Quantity;
			}
		}
		dgvShapeDetails.EndInit();
	}

	public void DisposeResources()
	{
		method_12();
		dgvShapeDetails.ItemsSource = null;
		_lstAddedShapes = new ObservableCollection<AddPartDataGrid>();
		CurrentCanvas = null;
	}

	private void method_11(object sender, CancelEventArgs e)
	{
		method_12();
	}

	private void method_12()
	{
		if (mainPanel == null)
		{
			return;
		}
		foreach (object child in mainPanel.Children)
		{
			if (child is UcStandardPartInfo)
			{
				(child as UcStandardPartInfo).DisposeResources();
			}
		}
		mainPanel.Children.Clear();
	}

	[CompilerGenerated]
	private int method_13(string string_0)
	{
		return method_2(string_0);
	}

	[CompilerGenerated]
	private static bool smethod_6(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.Dimension;
		}
		return true;
	}
}
