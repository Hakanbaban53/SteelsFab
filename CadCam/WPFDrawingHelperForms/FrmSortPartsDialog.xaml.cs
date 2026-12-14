using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using Fluent;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmSortPartsDialog : WindowBase, IComponentConnector
{
	[CompilerGenerated]
	private sealed class Class2379
	{
		public Tuple<Grid, Border, UcPartPreview> tuple_0;

		public bool method_0(Tuple<int, IPartInfo> tuple_1)
		{
			return tuple_1.Item2 == tuple_0.Item3.PartInfo;
		}
	}

	[CompilerGenerated]
	private sealed class Class2380
	{
		public FrmSortPartsDialog frmSortPartsDialog_0;

		public List<IPartInfo> list_0;

		public void method_0()
		{
			int num = 1;
			int count = frmSortPartsDialog_0.gridPartsContainer.ColumnDefinitions.Count;
			if (frmSortPartsDialog_0.gridPartsContainer.RowDefinitions.Count == 0)
			{
				frmSortPartsDialog_0.gridPartsContainer.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			for (int i = 0; i < list_0.Count; i++)
			{
				IPartInfo partInfo = list_0[i];
				if (partInfo == null)
				{
					continue;
				}
				UcPartPreview ucPartPreview = frmSortPartsDialog_0.method_26(partInfo, bool_4: true);
				if (ucPartPreview == null)
				{
					continue;
				}
				int num2 = frmSortPartsDialog_0.gridPartsContainer.RowDefinitions.Count - 1;
				if (num2 < 0)
				{
					num2 = 0;
				}
				Grid grid = frmSortPartsDialog_0.method_23($"{frmSortPartsDialog_0.string_0}{num2}{i}", ucPartPreview.Height, ucPartPreview.Width);
				if (grid == null)
				{
					continue;
				}
				frmSortPartsDialog_0.method_28(grid);
				Border border = frmSortPartsDialog_0.method_25($"{frmSortPartsDialog_0.string_1}{i}", "BorderStyle");
				if (border != null)
				{
					border.Child = ucPartPreview;
					grid.Children.Add(border);
					if (frmSortPartsDialog_0.gridPartsContainer.RowDefinitions.Count == 1)
					{
						frmSortPartsDialog_0.gridPartsContainer.RowDefinitions.Add(new RowDefinition
						{
							Height = GridLength.Auto
						});
					}
					else if (num >= count)
					{
						num = 1;
						frmSortPartsDialog_0.gridPartsContainer.RowDefinitions.Add(new RowDefinition
						{
							Height = GridLength.Auto
						});
					}
					frmSortPartsDialog_0.gridPartsContainer.Children.Add(grid);
					Grid.SetRow(grid, frmSortPartsDialog_0.gridPartsContainer.RowDefinitions.Count - 1);
					Grid.SetColumn(grid, num);
					num++;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2381
	{
		public IPartInfo ipartInfo_0;

		public bool method_0(Tuple<IPartInfo, string, int, bool> tuple_0)
		{
			return tuple_0.Item1 == ipartInfo_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2382
	{
		public IPartInfo ipartInfo_0;

		public bool method_0(Tuple<IPartInfo, string, int, bool> tuple_0)
		{
			return tuple_0.Item1 == ipartInfo_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2383
	{
		public Grid grid_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == Grid.GetColumn(grid_0);
		}

		public bool method_1(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == Grid.GetRow(grid_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2384
	{
		public Tuple<Grid, Border, UcPartPreview> tuple_0;

		public bool method_0(Tuple<Grid, Border, UcPartPreview> tuple_1)
		{
			return tuple_1.Item1.Name == tuple_0.Item1.Name;
		}

		public bool method_1(Tuple<Grid, Border, UcPartPreview> tuple_1)
		{
			return tuple_1.Item1.Name == tuple_0.Item1.Name;
		}
	}

	[CompilerGenerated]
	private sealed class Class2385
	{
		public Grid grid_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == Grid.GetColumn(grid_0);
		}

		public bool method_1(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == Grid.GetRow(grid_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2386
	{
		public Class2385 class2385_0;

		public IPartInfo ipartInfo_0;

		public bool method_0(Tuple<Grid, Border, UcPartPreview> tuple_0)
		{
			return tuple_0.Item3.PartInfo == ipartInfo_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2387
	{
		public int int_0;

		public int int_1;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == int_0;
		}

		public bool method_1(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == int_1;
		}
	}

	[CompilerGenerated]
	private sealed class Class2388
	{
		public Class2387 class2387_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2389
	{
		public int int_0;

		public int int_1;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == int_0;
		}

		public bool method_1(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == int_1;
		}
	}

	[CompilerGenerated]
	private sealed class Class2390
	{
		public Class2389 class2389_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2391
	{
		public int int_0;

		public int int_1;

		public bool method_0(UIElement uielement_0)
		{
			if (uielement_0 is Grid && Grid.GetRow(uielement_0) == int_0)
			{
				return Grid.GetColumn(uielement_0) == int_1;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2392
	{
		public Class2391 class2391_0;

		public int int_0;

		public int int_1;

		public bool method_0(UIElement uielement_0)
		{
			if (uielement_0 is Grid && Grid.GetRow(uielement_0) == int_0)
			{
				return Grid.GetColumn(uielement_0) == int_1;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2393
	{
		public IPartInfo ipartInfo_0;

		public bool method_0(Tuple<Grid, Border, UcPartPreview> tuple_0)
		{
			return tuple_0.Item3.PartInfo == ipartInfo_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2394
	{
		public List<IPartInfo> list_0;

		public void method_0(Tuple<Grid, Border, UcPartPreview> tuple_0)
		{
			list_0.Add(tuple_0.Item3.PartInfo);
		}
	}

	[CompilerGenerated]
	private sealed class Class2395
	{
		public Class2394 class2394_0;

		public IPartInfo ipartInfo_0;

		public bool method_0(Tuple<Grid, Border, UcPartPreview> tuple_0)
		{
			return tuple_0.Item3.PartInfo == ipartInfo_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2396
	{
		public int int_0;

		public int int_1;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == int_1;
		}
	}

	[CompilerGenerated]
	private sealed class Class2397
	{
		public Class2396 class2396_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			if (Grid.GetRow(uielement_0) == int_0)
			{
				return Grid.GetColumn(uielement_0) == class2396_0.int_0;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2398
	{
		public Class2396 class2396_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2399
	{
		public Class2398 class2398_0;

		public Class2396 class2396_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2400
	{
		public Class2396 class2396_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2401
	{
		public Class2400 class2400_0;

		public Class2396 class2396_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2402
	{
		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == int_0;
		}

		public bool method_1(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2403
	{
		public int int_0;

		public int int_1;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == int_1;
		}
	}

	[CompilerGenerated]
	private sealed class Class2404
	{
		public Class2403 class2403_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			if (Grid.GetRow(uielement_0) == class2403_0.int_0)
			{
				return Grid.GetColumn(uielement_0) == int_0;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2405
	{
		public Class2403 class2403_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2406
	{
		public Class2405 class2405_0;

		public Class2403 class2403_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2407
	{
		public Class2403 class2403_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2408
	{
		public Class2407 class2407_0;

		public Class2403 class2403_0;

		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetRow(uielement_0) == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2409
	{
		public int int_0;

		public bool method_0(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == int_0;
		}

		public bool method_1(UIElement uielement_0)
		{
			return Grid.GetColumn(uielement_0) == int_0;
		}
	}

	private string string_0 = "partGrid";

	private string string_1 = "partBorder";

	private string string_2 = "PartGrid";

	private string string_3 = "cSortGrid";

	private string string_4 = "cSortBorder";

	private string string_5 = "CSortGrid";

	private string string_6 = "rSortGrid";

	private string string_7 = "rSortBorder";

	private string string_8 = "RSortGrid";

	private double double_0 = 190.0;

	private double double_1 = 145.0;

	private DateTime dateTime_0 = DateTime.MinValue;

	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private Configuration configuration_0;

	[CompilerGenerated]
	private List<IPartInfo> list_0;

	[CompilerGenerated]
	private List<Tuple<int, IPartInfo>> list_1;

	[CompilerGenerated]
	private List<Tuple<string, string>> list_2;

	[CompilerGenerated]
	private List<IPartInfo> list_3;

	[CompilerGenerated]
	private List<Tuple<Grid, Border, UcPartPreview>> list_4;

	[CompilerGenerated]
	private List<Tuple<IPartInfo, string, int, bool>> list_5;

	[CompilerGenerated]
	private Canvas canvas_0;

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private Point point_0;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private static Func<Tuple<int, IPartInfo>, int> func_0;

	[CompilerGenerated]
	private static Func<Tuple<int, IPartInfo>, Tuple<int, IPartInfo>> func_1;

	[CompilerGenerated]
	private static Func<Tuple<int, IPartInfo>, IPartInfo> func_2;

	[CompilerGenerated]
	private static Func<Tuple<Grid, Border, UcPartPreview>, int> func_3;

	[CompilerGenerated]
	private static Func<Tuple<Grid, Border, UcPartPreview>, int> func_4;

	[CompilerGenerated]
	private static Func<Tuple<Grid, Border, UcPartPreview>, IPartInfo> func_5;

	[CompilerGenerated]
	private static Predicate<IPartInfo> predicate_0;

	[CompilerGenerated]
	private static Func<Tuple<IPartInfo, int, int>, int> func_6;

	[CompilerGenerated]
	private static Func<Tuple<IPartInfo, int, int>, int> func_7;

	[CompilerGenerated]
	private static Func<Tuple<IPartInfo, int, int>, IPartInfo> func_8;

	public bool _InitialFilPartsWithColor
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

	private Configuration _Configuration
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

	private List<IPartInfo> _PartsCollection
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

	private List<Tuple<int, IPartInfo>> _DeletedPartsCollection
	{
		[CompilerGenerated]
		get
		{
			return list_1;
		}
		[CompilerGenerated]
		set
		{
			list_1 = value;
		}
	}

	private List<Tuple<string, string>> _UpdatedPartsColorDetailsCollection
	{
		[CompilerGenerated]
		get
		{
			return list_2;
		}
		[CompilerGenerated]
		set
		{
			list_2 = value;
		}
	}

	private List<IPartInfo> _SortedPartsCollection
	{
		[CompilerGenerated]
		get
		{
			return list_3;
		}
		[CompilerGenerated]
		set
		{
			list_3 = value;
		}
	}

	private List<Tuple<Grid, Border, UcPartPreview>> _SelectedPartsCollection
	{
		[CompilerGenerated]
		get
		{
			return list_4;
		}
		[CompilerGenerated]
		set
		{
			list_4 = value;
		}
	}

	private List<Tuple<IPartInfo, string, int, bool>> _InitialPartsDetailsCollection
	{
		[CompilerGenerated]
		get
		{
			return list_5;
		}
		[CompilerGenerated]
		set
		{
			list_5 = value;
		}
	}

	private Canvas _MovingCanvas
	{
		[CompilerGenerated]
		get
		{
			return canvas_0;
		}
		[CompilerGenerated]
		set
		{
			canvas_0 = value;
		}
	}

	private bool _DragStart
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	private Point _DragStartPoint
	{
		[CompilerGenerated]
		get
		{
			return point_0;
		}
		[CompilerGenerated]
		set
		{
			point_0 = value;
		}
	}

	private bool _IsMinimumPartsQuantityExist
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	public FrmSortPartsDialog(List<IPartInfo> list_6, Configuration configuration_1)
	{
		InitializeComponent();
		_PartsCollection = list_6;
		_Configuration = configuration_1;
		_IsMinimumPartsQuantityExist = _PartsCollection != null && _PartsCollection.Count >= 6;
		chkFillPartsWithColor.IsChecked = _Configuration.IsFillPartsWithColor;
		int columns = Math.Min(_PartsCollection?.Count ?? 0, 6);
		Width = Math.Min(SystemParameters.WorkArea.Width, Math.Max(480, columns * double_1 + 82));
		PartsScroll.MaxHeight = Math.Min(418, SystemParameters.WorkArea.Height / 2);
		method_17();
	}

	private void WindowBase_Loaded(object sender, RoutedEventArgs e)
	{
		method_16(_PartsCollection);
	}

	private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Escape && PartsColorPicker.IsOpen)
		{
			PartsColorPicker.IsOpen = false;
			e.Handled = true;
			return;
		}
		if (e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.Control)
		{
			method_39();
		}
		else if (e.Key == Key.Escape)
		{
			method_43();
		}
	}

	private void WindowBase_PreviewMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (_DragStart && e.LeftButton != MouseButtonState.Pressed)
		{
			method_38();
		}
	}

	private void method_1(object sender, MouseButtonEventArgs e)
	{
		if (!(sender is Grid) || !(sender is Grid grid_) || !method_56(grid_) || method_59(grid_))
		{
			return;
		}
		_DragStart = true;
		_DragStartPoint = e.GetPosition(null);
		method_40(grid_);
		if (_SelectedPartsCollection != null && _SelectedPartsCollection.Count > 1)
		{
			if (System.Windows.Forms.Control.ModifierKeys != Keys.Control)
			{
				method_32();
			}
		}
		else
		{
			method_31(grid_);
		}
	}

	private void method_2(object sender, MouseButtonEventArgs e)
	{
		if (sender is Grid)
		{
			_DragStart = false;
		}
	}

	private void method_3(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (_DragStart)
		{
			Point position = e.GetPosition(null);
			Vector vector = _DragStartPoint - position;
			if (e.LeftButton == MouseButtonState.Pressed && (Math.Abs(vector.X) > SystemParameters.MinimumHorizontalDragDistance || Math.Abs(vector.Y) > SystemParameters.MinimumVerticalDragDistance) && sender is Grid grid)
			{
				DragDrop.DoDragDrop(grid, grid, System.Windows.DragDropEffects.All);
			}
		}
	}

	private void method_4(object sender, System.Windows.DragEventArgs e)
	{
		if (!_DragStart)
		{
			return;
		}
		if (sender is Grid)
		{
			Grid grid_ = e.Data.GetData(typeof(Grid)) as Grid;
			Grid grid = (Grid)sender;
			bool flag = method_56(grid_);
			bool flag2 = method_56(grid);
			if (flag && flag2)
			{
				if (_SelectedPartsCollection != null && _SelectedPartsCollection.Count > 1)
				{
					method_49(grid_, grid);
				}
				else if (rbSwapParts.IsChecked.Value)
				{
					method_44(grid_, grid);
				}
				else
				{
					method_47(grid_, grid);
				}
			}
			else if (!flag && flag2)
			{
				if (rbSwapParts.IsChecked.Value)
				{
					if (method_58(grid_, bool_4: true))
					{
						method_45(grid_, grid);
					}
					else
					{
						method_46(grid_, grid);
					}
				}
				else if (method_58(grid_, bool_4: true))
				{
					method_50(grid_, grid);
				}
				else
				{
					method_52(grid_, grid);
				}
			}
		}
		method_37();
	}

	private void method_5(object sender, System.Windows.DragEventArgs e)
	{
		if (_DragStart)
		{
			Point position = e.GetPosition(this);
			method_35(position);
			method_14(sender, e);
		}
	}

	private void method_6(object sender, System.Windows.QueryContinueDragEventArgs e)
	{
		if (e.EscapePressed)
		{
			method_38();
			e.Action = System.Windows.DragAction.Cancel;
		}
	}

	private void method_7(object sender, MouseButtonEventArgs e)
	{
		if (sender is Grid && sender is Grid grid)
		{
			_DragStart = true;
			_DragStartPoint = e.GetPosition(null);
			if (grid.Name.Contains(string_3))
			{
				method_33(grid, bool_4: true);
			}
			else
			{
				method_33(grid, bool_4: false);
			}
		}
	}

	private void method_8(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (_DragStart)
		{
			Point position = e.GetPosition(null);
			Vector vector = _DragStartPoint - position;
			if (e.LeftButton == MouseButtonState.Pressed && (Math.Abs(vector.X) > SystemParameters.MinimumHorizontalDragDistance || Math.Abs(vector.Y) > SystemParameters.MinimumVerticalDragDistance) && sender is Grid grid)
			{
				DragDrop.DoDragDrop(grid, grid, System.Windows.DragDropEffects.All);
			}
		}
	}

	private void method_9(object sender, System.Windows.DragEventArgs e)
	{
		if (!_DragStart)
		{
			return;
		}
		if (sender is Grid)
		{
			Grid grid_ = e.Data.GetData(typeof(Grid)) as Grid;
			Grid grid = (Grid)sender;
			bool flag = method_57(grid_);
			bool flag2 = method_57(grid);
			if (flag && flag2)
			{
				if (rbSwapParts.IsChecked.Value)
				{
					if (method_58(grid_, bool_4: true))
					{
						method_45(grid_, grid);
					}
					else
					{
						method_46(grid_, grid);
					}
				}
				else if (method_58(grid_, bool_4: true))
				{
					method_50(grid_, grid);
				}
				else
				{
					method_52(grid_, grid);
				}
			}
		}
		_DragStart = false;
		method_43();
		method_36();
	}

	private void method_10(object sender, System.Windows.DragEventArgs e)
	{
		if (_DragStart)
		{
			Point position = e.GetPosition(this);
			method_35(position);
			method_14(sender, e);
		}
	}

	private void method_11(object sender, System.Windows.QueryContinueDragEventArgs e)
	{
		if (e.EscapePressed)
		{
			method_38();
			e.Action = System.Windows.DragAction.Cancel;
		}
	}

	private void btnRestoreDefaults_Click(object sender, RoutedEventArgs e)
	{
		method_22();
	}

	private void btnApply_Click(object sender, RoutedEventArgs e)
	{
		method_64();
		Configuration.Save(_Configuration);
		Configuration.ReadAndUpdateLastJobConfig();
		DialogResult = true;
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}

	private void SortDialog_Closing(object sender, CancelEventArgs e)
	{
		if (DialogResult != true)
		{
			method_21();
		}
	}

	private void chkFillPartsWithColor_Checked(object sender, RoutedEventArgs e)
	{
		method_54(bool_4: true);
		method_20();
	}

	private void chkFillPartsWithColor_Unchecked(object sender, RoutedEventArgs e)
	{
		method_54(bool_4: false);
		method_20();
	}

	private void method_12(object sender, RoutedEventArgs e)
	{
		method_48(bool_4: true);
	}

	private void method_13(object sender, RoutedEventArgs e)
	{
		method_48(bool_4: false);
	}

	private void method_14(object sender, System.Windows.DragEventArgs e)
	{
		if (!(sender is FrameworkElement frameworkElement))
		{
			return;
		}
		bool flag = (bool)frameworkElement.GetValue(ScrollViewer.CanContentScrollProperty);
		if ((DateTime.UtcNow - dateTime_0).Milliseconds < (flag ? 300 : 20))
		{
			return;
		}
		dateTime_0 = DateTime.UtcNow;
		ScrollViewer typedParent = WPFCommon.GetTypedParent<ScrollViewer>(frameworkElement);
		if (typedParent != null)
		{
			double actualHeight = typedParent.ActualHeight;
			double num = Math.Min(40.0, actualHeight * 0.25);
			double y = e.GetPosition(typedParent).Y;
			double num2 = (flag ? 3.35 : 30.0);
			if (y < num)
			{
				num2 *= (num - y) / num;
				typedParent.ScrollToVerticalOffset(typedParent.VerticalOffset - num2);
			}
			else if (y > actualHeight - num)
			{
				num2 *= (num - (actualHeight - y)) / num;
				typedParent.ScrollToVerticalOffset(typedParent.VerticalOffset + num2);
			}
		}
	}

	private void OpenPartsColor_Click(object sender, RoutedEventArgs e)
	{
		PartsColorPicker.IsOpen = true;
		cpPartsColorGallery.Focus();
	}

	private void cpPartsColorGallery_SelectedColorChanged(object sender, RoutedEventArgs e)
	{
		if (!(sender is ColorGallery colorGallery))
		{
			return;
		}
		if (colorGallery.SelectedColor is not Color selectedColor)
		{
			return;
		}
		method_55(selectedColor);
		if (ReferenceEquals(colorGallery, cpPartsColorGallery))
		{
			PartsColorPicker.IsOpen = false;
		}
		else if (colorGallery.Parent is Fluent.MenuItem menuItem)
		{
			menuItem.IsDropDownOpen = false;
			if (menuItem.Parent is Fluent.ContextMenu menu)
			{
				menu.IsOpen = false;
			}
		}
		e.Handled = true;
	}

	private void gridPartsContainer_ContextMenuOpening(object sender, ContextMenuEventArgs e)
	{
		if (_SelectedPartsCollection != null && _SelectedPartsCollection.Count != 0)
		{
			gridPartsContainer.ContextMenu = method_65();
			e.Handled = true;
		}
		else
		{
			e.Handled = true;
		}
	}

	private void method_15(IPartInfo ipartInfo_0)
	{
		if (ipartInfo_0 == null)
		{
			return;
		}
		Grid grid = method_66(ipartInfo_0);
		if (grid == null)
		{
			return;
		}
		Tuple<Grid, Border, UcPartPreview> tuple_0 = method_63(grid);
		if (tuple_0 == null)
		{
			return;
		}
		if (_DeletedPartsCollection == null)
		{
			_DeletedPartsCollection = new List<Tuple<int, IPartInfo>>();
		}
		if (_DeletedPartsCollection.Exists((Tuple<int, IPartInfo> tuple2) => tuple2.Item2 == tuple_0.Item3.PartInfo))
		{
			return;
		}
		int item = _PartsCollection.IndexOf(tuple_0.Item3.PartInfo);
		_DeletedPartsCollection.Add(Tuple.Create(item, tuple_0.Item3.PartInfo));
		_DeletedPartsCollection = (from result in _DeletedPartsCollection
			orderby result.Item1 descending
			select (result)).ToList();
		_PartsCollection.Remove(tuple_0.Item3.PartInfo);
		grid.Children.Clear();
		List<IPartInfo> list = new List<IPartInfo>();
		foreach (object child in gridPartsContainer.Children)
		{
			if (!(child is Grid) || !(child is Grid grid_) || !method_56(grid_))
			{
				continue;
			}
			Tuple<Grid, Border, UcPartPreview> tuple = method_63(grid_);
			if (tuple != null)
			{
				IPartInfo partInfo = tuple.Item3.PartInfo;
				if (partInfo != null)
				{
					list.Add(tuple.Item3.PartInfo);
				}
			}
		}
		if (list != null && list.Count != 0)
		{
			method_16(list);
		}
	}

	public List<IPartInfo> GetSortedPartsCollection()
	{
		return _SortedPartsCollection;
	}

	public List<IPartInfo> GetDeletedPartsCollection()
	{
		if (_DeletedPartsCollection != null && _DeletedPartsCollection.Count != 0)
		{
			return _DeletedPartsCollection.Select((Tuple<int, IPartInfo> tuple_0) => tuple_0.Item2).ToList();
		}
		return null;
	}

	public List<Tuple<string, string>> GetUpdatedPartsColorCollection()
	{
		if (_UpdatedPartsColorDetailsCollection != null && _UpdatedPartsColorDetailsCollection.Count != 0)
		{
			return _UpdatedPartsColorDetailsCollection;
		}
		return null;
	}

	private void method_16(List<IPartInfo> list_6)
	{
		if (_SelectedPartsCollection != null)
		{
			_SelectedPartsCollection.Clear();
		}
		gridPartsContainer.Children.Clear();
		gridPartsContainer.RowDefinitions.Clear();
		method_18(list_6);
		method_19();
		method_30();
	}

	private void method_17()
	{
		if (_PartsCollection == null || _PartsCollection.Count == 0)
		{
			return;
		}
		if (_InitialPartsDetailsCollection == null)
		{
			_InitialPartsDetailsCollection = new List<Tuple<IPartInfo, string, int, bool>>();
		}
		for (int i = 0; i < _PartsCollection.Count; i++)
		{
			IPartInfo partInfo = _PartsCollection[i];
			if (partInfo != null)
			{
				_InitialPartsDetailsCollection.Add(Tuple.Create(partInfo, partInfo.DrawingFillColor, partInfo.TotalParts, partInfo.Exclude));
			}
		}
		_InitialFilPartsWithColor = _Configuration.IsFillPartsWithColor;
	}

	private void method_18(List<IPartInfo> list_6)
	{
		if (list_6 == null)
		{
			return;
		}
		Dispatcher.EnsureUIThread(() =>
		{
			int num = 1;
			int count = gridPartsContainer.ColumnDefinitions.Count;
			if (gridPartsContainer.RowDefinitions.Count == 0)
			{
				gridPartsContainer.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			for (int i = 0; i < list_6.Count; i++)
			{
				IPartInfo partInfo = list_6[i];
				if (partInfo != null)
				{
					UcPartPreview ucPartPreview = method_26(partInfo, bool_4: true);
					if (ucPartPreview != null)
					{
						int num2 = gridPartsContainer.RowDefinitions.Count - 1;
						if (num2 < 0)
						{
							num2 = 0;
						}
						Grid grid = method_23($"{string_0}{num2}{i}", ucPartPreview.Height, ucPartPreview.Width);
						if (grid != null)
						{
							method_28(grid);
							Border border = method_25($"{string_1}{i}", "BorderStyle");
							if (border != null)
							{
								border.Child = ucPartPreview;
								grid.Children.Add(border);
								if (gridPartsContainer.RowDefinitions.Count == 1)
								{
									gridPartsContainer.RowDefinitions.Add(new RowDefinition
									{
										Height = GridLength.Auto
									});
								}
								else if (num >= count)
								{
									num = 1;
									gridPartsContainer.RowDefinitions.Add(new RowDefinition
									{
										Height = GridLength.Auto
									});
								}
								gridPartsContainer.Children.Add(grid);
								Grid.SetRow(grid, gridPartsContainer.RowDefinitions.Count - 1);
								Grid.SetColumn(grid, num);
								num++;
							}
						}
					}
				}
			}
		});
	}

	private void method_19()
	{
		if (_PartsCollection == null)
		{
			return;
		}
		Dispatcher.EnsureUIThread(() =>
		{
			int count = gridPartsContainer.RowDefinitions.Count;
			int num2 = gridPartsContainer.ColumnDefinitions.Count;
			if (!_IsMinimumPartsQuantityExist)
			{
				num2 = _PartsCollection.Count + 1;
			}
			for (int i = 1; i < num2; i++)
			{
				Grid grid = method_24($"{string_3}0{i}");
				if (grid != null)
				{
					grid.Tag = string_5;
					method_29(grid);
					Border border = method_25($"{string_4}0{i}", "BorderVSortStyle");
					if (border != null)
					{
						var image = CreateSortHandleArrow(column: true);
						if (image != null)
						{
							border.Child = image;
							grid.Children.Add(border);
							gridPartsContainer.Children.Add(grid);
							Grid.SetRow(grid, 0);
							Grid.SetColumn(grid, i);
						}
					}
				}
			}
			for (int j = 1; j < count; j++)
			{
				Grid grid2 = method_24($"{string_6}0{j}");
				if (grid2 != null)
				{
					grid2.Tag = string_8;
					method_29(grid2);
					Border border2 = method_25($"{string_7}0{j}", "BorderHSortStyle");
					if (border2 != null)
					{
						var image2 = CreateSortHandleArrow(column: false);
						if (image2 != null)
						{
							border2.Child = image2;
							grid2.Children.Add(border2);
							gridPartsContainer.Children.Add(grid2);
							Grid.SetRow(grid2, j);
							Grid.SetColumn(grid2, 0);
						}
					}
				}
			}
		});
	}

	private void method_20()
	{
		if (gridPartsContainer == null || gridPartsContainer.RowDefinitions.Count == 0)
		{
			return;
		}
		foreach (object child2 in gridPartsContainer.Children)
		{
			if (child2 is Grid && child2 is Grid grid && method_56(grid) && !method_59(grid) && grid.Children[0] is Border { Child: UcPartPreview child })
			{
				string drawingFillColor = child.PartInfo.DrawingFillColor;
				child.PartInfo.DrawingFillColor = drawingFillColor;
				if (child.PartInfo.Part is CAMShapeTool)
				{
					(child.PartInfo.Part as CAMShapeTool).DrawingFillColor = drawingFillColor;
				}
				child.UpdatePartPreview();
			}
		}
	}

	private void method_21()
	{
		if (_InitialPartsDetailsCollection == null)
		{
			return;
		}

		chkFillPartsWithColor.IsChecked = _InitialFilPartsWithColor;
		_PartsCollection.Clear();
		foreach (var snapshot in _InitialPartsDetailsCollection)
		{
			var part = snapshot.Item1;
			part.DrawingFillColor = snapshot.Item2;
			if (part.Part is CAMShapeTool shape)
			{
				shape.DrawingFillColor = snapshot.Item2;
			}
			part.TotalParts = snapshot.Item3;
			part.Exclude = snapshot.Item4;
			_PartsCollection.Add(part);
		}
		_DeletedPartsCollection?.Clear();
		_UpdatedPartsColorDetailsCollection?.Clear();
		_SortedPartsCollection = null;
		method_54(_InitialFilPartsWithColor);
	}

	private void method_22()
	{
		if (_InitialPartsDetailsCollection != null)
		{
			method_21();
			method_16(_PartsCollection);
		}
	}

	private Grid method_23(string string_9, double double_2, double double_3)
	{
		Grid grid = new Grid();
		grid.Name = string_9;
		grid.AllowDrop = true;
		grid.Background = Brushes.Transparent;
		grid.MinHeight = double_0;
		grid.MinWidth = double_1;
		grid.Height = double_2;
		grid.Width = double_3;
		grid.Tag = string_2;
		grid.HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch;
		grid.VerticalAlignment = VerticalAlignment.Stretch;
		return grid;
	}

	private Grid method_24(string string_9)
	{
		Grid grid = new Grid();
		grid.Name = string_9;
		grid.AllowDrop = true;
		grid.Background = Brushes.Transparent;
		grid.Cursor = System.Windows.Input.Cursors.Hand;
		grid.HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch;
		grid.VerticalAlignment = VerticalAlignment.Stretch;
		return grid;
	}

	private Border method_25(string string_9, string string_10)
	{
		Border border = new Border();
		border.Name = string_9;
		border.Style = FindResource(string_10) as Style;
		return border;
	}

	private UcPartPreview method_26(IPartInfo ipartInfo_0, bool bool_4)
	{
		UcPartPreview ucPartPreview = new UcPartPreview(ipartInfo_0, 100.0, 100.0, bool_1: true, bool_2: true, bool_3: true);
		if (ucPartPreview != null)
		{
			ucPartPreview.Margin = new Thickness(2.0);
			ucPartPreview.DeletePart += method_15;
			if (bool_4)
			{
				ucPartPreview.Cursor = System.Windows.Input.Cursors.Hand;
			}
		}
		return ucPartPreview;
	}

	private static Path CreateSortHandleArrow(bool column)
	{
		var arrow = new Path
		{
			Data = Geometry.Parse(column ? "M 1,2 L 5,6 L 9,2" : "M 2,1 L 6,5 L 2,9"),
			StrokeThickness = 1.5,
			StrokeLineJoin = PenLineJoin.Round,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false
		};
		arrow.SetResourceReference(Shape.StrokeProperty, "ThemeMuted");
		return arrow;
	}

	private void method_28(Grid grid_0)
	{
		grid_0.PreviewMouseLeftButtonDown += method_1;
		grid_0.PreviewMouseLeftButtonUp += method_2;
		grid_0.PreviewMouseMove += method_3;
		grid_0.Drop += method_4;
		grid_0.DragOver += method_5;
		grid_0.QueryContinueDrag += method_6;
	}

	private void method_29(Grid grid_0)
	{
		grid_0.PreviewMouseLeftButtonDown += method_7;
		grid_0.PreviewMouseMove += method_8;
		grid_0.Drop += method_9;
		grid_0.DragOver += method_10;
		grid_0.QueryContinueDrag += method_11;
	}

	private void method_30()
	{
		if (_MovingCanvas == null)
		{
			_MovingCanvas = new Canvas();
		}
		_MovingCanvas.Visibility = Visibility.Collapsed;
		gridPartsContainer.Children.Add(_MovingCanvas);
		Grid.SetRow(_MovingCanvas, 0);
		Grid.SetColumn(_MovingCanvas, 0);
	}

	private void method_31(Grid grid_0)
	{
		if (grid_0 == null || !method_56(grid_0) || !(grid_0.Children[0] is Border { Child: UcPartPreview child }))
		{
			return;
		}
		UcPartPreview ucPartPreview = method_26(child.PartInfo, bool_4: false);
		if (ucPartPreview == null)
		{
			return;
		}
		Grid grid = method_23("movingPartGrid", grid_0.ActualHeight, grid_0.ActualWidth);
		if (grid != null)
		{
			Border border2 = method_25("movingPartBorder", "BorderStyle");
			if (border2 != null)
			{
				border2.SetResourceReference(Border.BackgroundProperty, "ThemeSelected");
				border2.Child = ucPartPreview;
				grid.Children.Add(border2);
				method_34(grid);
			}
		}
	}

	private void method_32()
	{
		if (_SelectedPartsCollection == null || _SelectedPartsCollection.Count == 0 || _SelectedPartsCollection.Count == _PartsCollection.Count)
		{
			return;
		}
		List<int> list = _SelectedPartsCollection.Select((Tuple<Grid, Border, UcPartPreview> tuple_0) => Grid.GetRow(tuple_0.Item1)).ToList();
		List<int> list2 = _SelectedPartsCollection.Select((Tuple<Grid, Border, UcPartPreview> tuple_0) => Grid.GetColumn(tuple_0.Item1)).ToList();
		list.Sort();
		list2.Sort();
		int count = gridPartsContainer.RowDefinitions.Count;
		int count2 = gridPartsContainer.ColumnDefinitions.Count;
		Grid grid = new Grid();
		grid.IsHitTestVisible = false;
		Grid grid2 = grid;
		for (int num = 0; num < count2; num++)
		{
			grid2.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
		}
		for (int num2 = 0; num2 < count; num2++)
		{
			grid2.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
		}
		for (int num3 = 0; num3 < _SelectedPartsCollection.Count; num3++)
		{
			Grid item = _SelectedPartsCollection[num3].Item1;
			if (item == null)
			{
				continue;
			}
			int row = Grid.GetRow(item);
			int column = Grid.GetColumn(item);
			if (!(item.Children[0] is Border { Child: UcPartPreview child }))
			{
				continue;
			}
			UcPartPreview ucPartPreview = method_26(child.PartInfo, bool_4: false);
			if (ucPartPreview == null)
			{
				continue;
			}
			Grid grid3 = method_23($"movingPartGrid{num3}", item.ActualHeight, item.ActualWidth);
			if (grid3 != null)
			{
				Border border2 = method_25("movingPartBorder", "BorderStyle");
				if (border2 != null)
				{
					border2.SetResourceReference(Border.BackgroundProperty, "ThemeSelected");
					border2.Child = ucPartPreview;
					grid3.Children.Add(border2);
					grid3.IsHitTestVisible = false;
					grid2.Children.Add(grid3);
					Grid.SetRow(grid3, row);
					Grid.SetColumn(grid3, column);
				}
			}
		}
		method_34(grid2);
	}

	private void method_33(Grid grid_0, bool bool_4)
	{
		if (grid_0 == null || !method_57(grid_0))
		{
			return;
		}
		List<UIElement> list = null;
		list = ((!bool_4) ? (from uielement_0 in gridPartsContainer.Children.OfType<UIElement>()
			where Grid.GetRow(uielement_0) == Grid.GetRow(grid_0)
			select uielement_0).ToList() : (from uielement_0 in gridPartsContainer.Children.OfType<UIElement>()
			where Grid.GetColumn(uielement_0) == Grid.GetColumn(grid_0)
			select uielement_0).ToList());
		if (list == null || list.Count == 0)
		{
			return;
		}
		int row = Grid.GetRow(grid_0);
		int column = Grid.GetColumn(grid_0);
		Grid grid = new Grid();
		grid.IsHitTestVisible = false;
		Grid grid2 = grid;
		if (bool_4)
		{
			grid2.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
		}
		else
		{
			grid2.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
		}
		for (int num = 0; num < list.Count; num++)
		{
			if (!(list[num] is Grid grid3) || !method_56(grid3))
			{
				continue;
			}
			if (grid3.Children.Count > 0)
			{
				if (!(grid3.Children[0] is Border { Child: UcPartPreview child }))
				{
					continue;
				}
				UcPartPreview ucPartPreview = method_26(child.PartInfo, bool_4: false);
				if (ucPartPreview == null)
				{
					continue;
				}
				string string_ = $"movingPartGrid{Grid.GetRow(grid3)}{column}";
				if (!bool_4)
				{
					string_ = $"movingPartGrid{row}{Grid.GetColumn(grid3)}";
				}
				Grid grid4 = method_23(string_, grid3.ActualHeight, grid3.ActualWidth);
				if (grid4 == null)
				{
					continue;
				}
				Border border2 = method_25("movingPartBorder", "BorderStyle");
				if (border2 != null)
				{
					border2.SetResourceReference(Border.BackgroundProperty, "ThemeSelected");
					border2.Child = ucPartPreview;
					grid4.Children.Add(border2);
					grid4.IsHitTestVisible = false;
					if (bool_4)
					{
						grid2.RowDefinitions.Add(new RowDefinition
						{
							Height = GridLength.Auto
						});
						grid2.Children.Add(grid4);
						Grid.SetRow(grid4, grid2.RowDefinitions.Count - 1);
						Grid.SetColumn(grid4, 0);
					}
					else
					{
						grid2.ColumnDefinitions.Add(new ColumnDefinition
						{
							Width = GridLength.Auto
						});
						grid2.Children.Add(grid4);
						Grid.SetRow(grid4, 0);
						Grid.SetColumn(grid4, grid2.ColumnDefinitions.Count - 1);
					}
				}
				continue;
			}
			string string_2 = $"movingPartGrid{Grid.GetRow(grid3)}{column}";
			if (!bool_4)
			{
				string_2 = $"movingPartGrid{row}{Grid.GetColumn(grid3)}";
			}
			Grid grid5 = method_23(string_2, grid3.ActualHeight, grid3.ActualWidth);
			if (grid5 != null)
			{
				grid5.IsHitTestVisible = false;
				if (bool_4)
				{
					grid2.RowDefinitions.Add(new RowDefinition
					{
						Height = GridLength.Auto
					});
					grid2.Children.Add(grid5);
					Grid.SetRow(grid5, grid2.RowDefinitions.Count - 1);
					Grid.SetColumn(grid5, 0);
				}
				else
				{
					grid2.ColumnDefinitions.Add(new ColumnDefinition
					{
						Width = GridLength.Auto
					});
					grid2.Children.Add(grid5);
					Grid.SetRow(grid5, 0);
					Grid.SetColumn(grid5, grid2.ColumnDefinitions.Count - 1);
				}
			}
		}
		method_34(grid2);
	}

	private void method_34(Grid grid_0)
	{
		grid_0.IsHitTestVisible = false;
		_MovingCanvas.Children.Clear();
		_MovingCanvas.Children.Add(grid_0);
		System.Windows.Controls.Panel.SetZIndex(grid_0, int.MaxValue);
	}

	private void method_35(Point point_1)
	{
		if (_MovingCanvas.Children.Count == 0)
		{
			return;
		}
		UIElement uIElement = _MovingCanvas.Children[0];
		if (uIElement != null)
		{
			Point point = _MovingCanvas.TranslatePoint(default, this);
			if (_MovingCanvas.Visibility == Visibility.Collapsed)
			{
				_MovingCanvas.Visibility = Visibility.Visible;
			}
			Canvas.SetLeft(uIElement, point_1.X - point.X);
			Canvas.SetTop(uIElement, point_1.Y - point.Y);
		}
	}

	private void method_36()
	{
		_MovingCanvas.Children.Clear();
		_MovingCanvas.Visibility = Visibility.Collapsed;
		gridPartsContainer.Children.Remove(_MovingCanvas);
		gridPartsContainer.Children.Add(_MovingCanvas);
		Grid.SetRow(_MovingCanvas, 0);
		Grid.SetColumn(_MovingCanvas, 0);
	}

	private void method_37()
	{
		_DragStart = false;
		method_43();
		method_36();
	}

	private void method_38()
	{
		_DragStart = false;
		method_43();
		method_36();
	}

	private void method_39()
	{
		if (gridPartsContainer == null || gridPartsContainer.RowDefinitions.Count == 0)
		{
			return;
		}
		if (_SelectedPartsCollection == null)
		{
			_SelectedPartsCollection = new List<Tuple<Grid, Border, UcPartPreview>>();
		}
		method_43();
		foreach (object child in gridPartsContainer.Children)
		{
			if (child is Grid && child is Grid grid_ && method_56(grid_))
			{
				Tuple<Grid, Border, UcPartPreview> tuple = method_63(grid_);
				if (tuple != null)
				{
					method_42(tuple);
				}
			}
		}
	}

	private void method_40(Grid grid_0)
	{
		Tuple<Grid, Border, UcPartPreview> tuple_0 = method_63(grid_0);
		if (tuple_0 == null)
		{
			return;
		}
		if (_SelectedPartsCollection == null)
		{
			_SelectedPartsCollection = new List<Tuple<Grid, Border, UcPartPreview>>();
		}
		if (System.Windows.Forms.Control.ModifierKeys == Keys.Control)
		{
			Tuple<Grid, Border, UcPartPreview> tuple = _SelectedPartsCollection.FirstOrDefault((Tuple<Grid, Border, UcPartPreview> tuple2) => tuple2.Item1.Name == tuple_0.Item1.Name);
			if (tuple != null)
			{
				tuple.Item2.Style = FindResource("BorderStyle") as Style;
				_SelectedPartsCollection.Remove(tuple);
				return;
			}
		}
		else
		{
			if (_SelectedPartsCollection.Count > 1 && _SelectedPartsCollection.Exists((Tuple<Grid, Border, UcPartPreview> tuple2) => tuple2.Item1.Name == tuple_0.Item1.Name))
			{
				return;
			}
			method_43();
		}
		method_42(tuple_0);
	}

	private void method_41(Grid grid_0, bool bool_4)
	{
		if (grid_0 == null)
		{
			return;
		}
		if (_SelectedPartsCollection == null)
		{
			_SelectedPartsCollection = new List<Tuple<Grid, Border, UcPartPreview>>();
		}
		if (_SelectedPartsCollection.Count > 0)
		{
			method_43();
		}
		List<UIElement> list = null;
		list = ((!bool_4) ? (from uielement_0 in gridPartsContainer.Children.OfType<UIElement>()
			where Grid.GetRow(uielement_0) == Grid.GetRow(grid_0)
			select uielement_0).ToList() : (from uielement_0 in gridPartsContainer.Children.OfType<UIElement>()
			where Grid.GetColumn(uielement_0) == Grid.GetColumn(grid_0)
			select uielement_0).ToList());
		if (list == null || list.Count == 0)
		{
			return;
		}
		foreach (UIElement item in list)
		{
			if (!(item is Grid) || !(item is Grid grid) || !grid.Name.Contains(string_0))
			{
				continue;
			}
			Tuple<Grid, Border, UcPartPreview> tuple = method_63(grid);
			if (tuple == null)
			{
				continue;
			}
			IPartInfo ipartInfo_0 = tuple.Item3.PartInfo;
			if (ipartInfo_0 != null)
			{
				_SelectedPartsCollection.Exists((Tuple<Grid, Border, UcPartPreview> tuple_0) => tuple_0.Item3.PartInfo == ipartInfo_0);
			}
		}
	}

	private void method_42(Tuple<Grid, Border, UcPartPreview> tuple_0)
	{
		if (tuple_0 != null && _SelectedPartsCollection != null)
		{
			tuple_0.Item2.Style = FindResource("BorderSelectedStyle") as Style;
			_SelectedPartsCollection.Add(tuple_0);
		}
	}

	private void method_43()
	{
		if (_SelectedPartsCollection == null || _SelectedPartsCollection.Count == 0)
		{
			return;
		}
		for (int i = 0; i < _SelectedPartsCollection.Count; i++)
		{
			Tuple<Grid, Border, UcPartPreview> tuple = _SelectedPartsCollection[i];
			if (tuple != null)
			{
				tuple.Item2.Style = FindResource("BorderStyle") as Style;
			}
		}
		_SelectedPartsCollection.Clear();
	}

	private void method_44(Grid grid_0, Grid grid_1)
	{
		if (!method_60(grid_0, grid_1))
		{
			return;
		}
		bool flag = method_59(grid_0);
		bool flag2 = method_59(grid_1);
		if (!flag && !flag2)
		{
			if (grid_0.Children[0] is Border element && grid_1.Children[0] is Border element2)
			{
				grid_0.Children.Clear();
				grid_1.Children.Clear();
				grid_0.Children.Add(element2);
				grid_1.Children.Add(element);
			}
		}
		else if (!flag && flag2)
		{
			if (grid_0.Children[0] is Border element3)
			{
				grid_0.Children.Clear();
				grid_1.Children.Clear();
				grid_1.Children.Add(element3);
			}
		}
		else if (flag && !flag2 && grid_1.Children[0] is Border element4)
		{
			grid_0.Children.Clear();
			grid_1.Children.Clear();
			grid_0.Children.Add(element4);
		}
	}

	private void method_45(Grid grid_0, Grid grid_1)
	{
		if (!method_57(grid_0) || grid_0.Name == grid_1.Name)
		{
			return;
		}
		int int_0 = Grid.GetColumn(grid_0);
		int int_1 = Grid.GetColumn(grid_1);
		if (int_0 == int_1)
		{
			return;
		}
		List<UIElement> list = (from uielement_0 in gridPartsContainer.Children.OfType<UIElement>()
			where Grid.GetColumn(uielement_0) == int_0
			select uielement_0).ToList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		List<UIElement> list2 = (from uielement_0 in gridPartsContainer.Children.OfType<UIElement>()
			where Grid.GetColumn(uielement_0) == int_1
			select uielement_0).ToList();
		if (list2 == null || list2.Count == 0)
		{
			return;
		}
		if (list2.Count > list.Count)
		{
			int_0 = Grid.GetColumn(grid_1);
			int_1 = Grid.GetColumn(grid_0);
			List<UIElement> list3 = list;
			list = list2;
			list2 = list3;
		}
		foreach (UIElement item in list)
		{
			if (item == null || !(item is Grid grid) || !method_56(grid))
			{
				continue;
			}
			int int_2 = Grid.GetRow(item);
			UIElement uIElement = list2.FirstOrDefault((UIElement uielement_0) => Grid.GetRow(uielement_0) == int_2);
			if (uIElement == null)
			{
				if (!(grid.Children[0] is Border element))
				{
					break;
				}
				Grid grid2 = method_23($"{string_0}{int_2}{int_1}", grid.Height, grid.Width);
				if (grid2 != null)
				{
					method_28(grid2);
					grid.Children.Clear();
					grid2.Children.Add(element);
					gridPartsContainer.Children.Add(grid2);
					Grid.SetRow(grid2, int_2);
					Grid.SetColumn(grid2, int_1);
				}
			}
			else if (uIElement is Grid grid3 && method_56(grid3))
			{
				method_44(grid, grid3);
			}
		}
	}

	private void method_46(Grid grid_0, Grid grid_1)
	{
		if (!method_57(grid_0) || grid_0.Name == grid_1.Name)
		{
			return;
		}
		int int_0 = Grid.GetRow(grid_0);
		int int_1 = Grid.GetRow(grid_1);
		if (int_0 == int_1)
		{
			return;
		}
		List<UIElement> list = (from uielement_0 in gridPartsContainer.Children.OfType<UIElement>()
			where Grid.GetRow(uielement_0) == int_0
			select uielement_0).ToList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		List<UIElement> list2 = (from uielement_0 in gridPartsContainer.Children.OfType<UIElement>()
			where Grid.GetRow(uielement_0) == int_1
			select uielement_0).ToList();
		if (list2 == null || list2.Count == 0)
		{
			return;
		}
		if (list2.Count > list.Count)
		{
			int num = int_0;
			int_0 = int_1;
			int_1 = num;
			List<UIElement> list3 = list;
			list = list2;
			list2 = list3;
		}
		foreach (UIElement item in list)
		{
			if (item == null || !(item is Grid grid) || !method_56(grid))
			{
				continue;
			}
			int int_2 = Grid.GetColumn(item);
			UIElement uIElement = list2.FirstOrDefault((UIElement uielement_0) => Grid.GetColumn(uielement_0) == int_2);
			if (uIElement == null)
			{
				if (!(grid.Children[0] is Border element))
				{
					break;
				}
				Grid grid2 = method_23($"{string_0}{int_1}{int_2}", grid.Height, grid.Width);
				if (grid2 != null)
				{
					method_28(grid2);
					grid.Children.Clear();
					grid2.Children.Add(element);
					gridPartsContainer.Children.Add(grid2);
					Grid.SetRow(grid2, int_1);
					Grid.SetColumn(grid2, int_2);
				}
			}
			else if (uIElement is Grid grid3 && method_56(grid3))
			{
				method_44(grid, grid3);
			}
		}
	}

	private void method_47(Grid grid_0, Grid grid_1)
	{
		if (!method_60(grid_0, grid_1))
		{
			return;
		}
		int row = Grid.GetRow(grid_0);
		int column = Grid.GetColumn(grid_0);
		int row2 = Grid.GetRow(grid_1);
		int column2 = Grid.GetColumn(grid_1);
		bool flag = false;
		bool flag2 = false;
		if (row < row2)
		{
			flag = true;
			flag2 = true;
		}
		else if (row > row2)
		{
			flag = false;
			flag2 = false;
		}
		else if (row == row2)
		{
			flag = false;
			flag2 = ((column < column2) ? true : false);
		}
		int count = gridPartsContainer.ColumnDefinitions.Count;
		IEnumerable<UIElement> source = gridPartsContainer.Children.Cast<UIElement>();
		if (!(grid_0.Children[0] is Border element))
		{
			return;
		}
		int int_0 = row;
		int int_1 = column;
		bool flag3 = true;
		while (true)
		{
			if (flag3)
			{
				int int_2 = -1;
				int int_3 = -1;
				if (flag && flag2)
				{
					int_2 = int_0;
					int_3 = int_1 + 1;
					if (int_3 >= count)
					{
						int_2 = int_0 + 1;
						int_3 = 1;
					}
				}
				else if (!flag && !flag2)
				{
					int_2 = int_0;
					int_3 = int_1 - 1;
					if (int_3 < 1)
					{
						int_2 = int_0 - 1;
						int_3 = count - 1;
					}
				}
				else if (!flag)
				{
					int_2 = int_0;
					if (flag2)
					{
						int_3 = int_1 + 1;
					}
					else
					{
						int_3 = int_1 - 1;
					}
				}
				UIElement uIElement = source.FirstOrDefault((UIElement uielement_0) => uielement_0 is Grid && Grid.GetRow(uielement_0) == int_0 && Grid.GetColumn(uielement_0) == int_1);
				if (uIElement == null)
				{
					int_0 = int_2;
					int_1 = int_3;
					if (int_0 == row2 && int_1 == column2)
					{
						flag3 = false;
					}
				}
				else if (uIElement is Grid grid && method_56(grid))
				{
					UIElement uIElement2 = source.FirstOrDefault((UIElement uielement_0) => uielement_0 is Grid && Grid.GetRow(uielement_0) == int_2 && Grid.GetColumn(uielement_0) == int_3);
					if (uIElement2 == null)
					{
						int_0 = int_2;
						int_1 = int_3;
						if (int_0 == row2 && int_1 == column2)
						{
							flag3 = false;
						}
					}
					else if (uIElement2 is Grid grid2 && method_56(grid2))
					{
						if (!method_59(grid2))
						{
							if (!(grid2.Children[0] is Border element2))
							{
								break;
							}
							grid2.Children.Clear();
							grid.Children.Clear();
							grid.Children.Add(element2);
						}
						else
						{
							grid2.Children.Clear();
							grid.Children.Clear();
						}
						int_0 = int_2;
						int_1 = int_3;
						if (int_0 == row2 && int_1 == column2)
						{
							flag3 = false;
						}
					}
					else
					{
						int_0 = int_2;
						int_1 = int_3;
						if (int_0 == row2 && int_1 == column2)
						{
							flag3 = false;
						}
					}
				}
				else
				{
					int_0 = int_2;
					int_1 = int_3;
					if (int_0 == row2 && int_1 == column2)
					{
						flag3 = false;
					}
				}
				continue;
			}
			grid_1.Children.Clear();
			grid_1.Children.Add(element);
			break;
		}
	}

	private void method_48(bool bool_4)
	{
		if (_SelectedPartsCollection == null || _SelectedPartsCollection.Count == 0 || _SelectedPartsCollection.Count == _PartsCollection.Count)
		{
			return;
		}
		List<IPartInfo> list = new List<IPartInfo>();
		foreach (object child in gridPartsContainer.Children)
		{
			if (!(child is Grid) || !(child is Grid grid_) || !method_56(grid_))
			{
				continue;
			}
			Tuple<Grid, Border, UcPartPreview> tuple = method_63(grid_);
			if (tuple != null)
			{
				IPartInfo ipartInfo_0 = tuple.Item3.PartInfo;
				if (ipartInfo_0 != null && !_SelectedPartsCollection.Exists((Tuple<Grid, Border, UcPartPreview> tuple_0) => tuple_0.Item3.PartInfo == ipartInfo_0))
				{
					list.Add(tuple.Item3.PartInfo);
				}
			}
		}
		if (list == null || list.Count == 0)
		{
			return;
		}
		List<IPartInfo> list2 = _SelectedPartsCollection.Select((Tuple<Grid, Border, UcPartPreview> tuple_0) => tuple_0.Item3.PartInfo).ToList();
		if (list2 != null && list2.Count != 0)
		{
			if (bool_4)
			{
				list.InsertRange(0, list2);
			}
			else
			{
				list.AddRange(list2);
			}
			method_16(list);
		}
	}

	private void method_49(Grid grid_0, Grid grid_1)
	{
		if (_SelectedPartsCollection == null || _SelectedPartsCollection.Count == 0 || _SelectedPartsCollection.Count == _PartsCollection.Count || !method_60(grid_0, grid_1))
		{
			return;
		}
		bool flag = true;
		List<IPartInfo> list = new List<IPartInfo>();
		List<IPartInfo> list2 = new List<IPartInfo>();
		foreach (object child in gridPartsContainer.Children)
		{
			if (!(child is Grid) || !(child is Grid grid) || !method_56(grid))
			{
				continue;
			}
			if (grid.Name == grid_1.Name)
			{
				flag = false;
			}
			Tuple<Grid, Border, UcPartPreview> tuple = method_63(grid);
			if (tuple == null)
			{
				if (flag)
				{
					list.Add(null);
				}
				else
				{
					list.Add(null);
				}
				continue;
			}
			IPartInfo ipartInfo_0 = tuple.Item3.PartInfo;
			if (ipartInfo_0 != null && !_SelectedPartsCollection.Exists((Tuple<Grid, Border, UcPartPreview> tuple_0) => tuple_0.Item3.PartInfo == ipartInfo_0))
			{
				if (flag)
				{
					list.Add(tuple.Item3.PartInfo);
				}
				else
				{
					list2.Add(tuple.Item3.PartInfo);
				}
			}
		}
		if ((list != null && list.Count != 0) || (list2 != null && list2.Count != 0))
		{
			List<IPartInfo> list_0 = new List<IPartInfo>();
			if (list != null && list.Count > 0)
			{
				list_0.AddRange(list);
			}
			_SelectedPartsCollection.ForEach((Tuple<Grid, Border, UcPartPreview> tuple_0) =>
			{
				list_0.Add(tuple_0.Item3.PartInfo);
			});
			if (list2 != null && list2.Count > 0)
			{
				list_0.AddRange(list2);
			}
			list_0.RemoveAll((IPartInfo partInfo) => partInfo == null);
			method_16(list_0);
		}
	}

	private void method_50(Grid grid_0, Grid grid_1)
	{
		if (!method_57(grid_0) || grid_0.Name == grid_1.Name)
		{
			return;
		}
		int int_0 = Grid.GetColumn(grid_0);
		int int_1 = Grid.GetColumn(grid_1);
		if (int_0 == int_1)
		{
			return;
		}
		int count = gridPartsContainer.RowDefinitions.Count;
		List<UIElement> source = gridPartsContainer.Children.OfType<UIElement>().ToList();
		Grid grid = new Grid();
		grid?.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		int i;
		for (i = 1; i < count; i++)
		{
			grid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			UIElement uIElement = source.FirstOrDefault((UIElement uielement_0) => Grid.GetRow(uielement_0) == i && Grid.GetColumn(uielement_0) == int_0);
			if (uIElement != null)
			{
				gridPartsContainer.Children.Remove(uIElement);
				grid.Children.Add(uIElement);
				Grid.SetRow(uIElement, i);
				Grid.SetColumn(uIElement, 0);
			}
		}
		List<UIElement> list = grid.Children.OfType<UIElement>().ToList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		if (int_0 < int_1)
		{
			int int_2;
			for (int_2 = int_0 + 1; int_2 <= int_1; int_2++)
			{
				int int_3 = int_2 - 1;
				List<UIElement> list2 = source.Where((UIElement uielement_0) => Grid.GetColumn(uielement_0) == int_3).ToList();
				if (list2 != null && list2.Count != 0)
				{
					List<UIElement> list3 = source.Where((UIElement uielement_0) => Grid.GetColumn(uielement_0) == int_2).ToList();
					if (list3 != null && list3.Count != 0)
					{
						method_51(int_3, count, list2, list3);
					}
				}
			}
		}
		else
		{
			int int_4;
			for (int_4 = int_0 - 1; int_4 >= int_1; int_4--)
			{
				int int_5 = int_4 + 1;
				List<UIElement> list4 = source.Where((UIElement uielement_0) => Grid.GetColumn(uielement_0) == int_5).ToList();
				if (list4 != null && list4.Count != 0)
				{
					List<UIElement> list5 = source.Where((UIElement uielement_0) => Grid.GetColumn(uielement_0) == int_4).ToList();
					if (list5 != null && list5.Count != 0)
					{
						method_51(int_5, count, list4, list5);
					}
				}
			}
		}
		List<UIElement> list6 = source.Where((UIElement uielement_0) => Grid.GetColumn(uielement_0) == int_1).ToList();
		if (list6 != null && list6.Count != 0)
		{
			method_51(int_1, count, list6, list);
		}
	}

	private void method_51(int int_0, int int_1, List<UIElement> list_6, List<UIElement> list_7)
	{
		int i;
		for (i = 1; i < int_1; i++)
		{
			UIElement uIElement = list_6.FirstOrDefault((UIElement uielement_0) => Grid.GetRow(uielement_0) == i);
			UIElement uIElement2 = list_7.FirstOrDefault((UIElement uielement_0) => Grid.GetRow(uielement_0) == i);
			if (uIElement == null && uIElement2 == null)
			{
				continue;
			}
			Grid grid = null;
			Grid grid2 = null;
			if (uIElement != null)
			{
				grid = uIElement as Grid;
			}
			if (uIElement2 != null)
			{
				grid2 = uIElement2 as Grid;
			}
			if (grid != null && grid2 != null)
			{
				bool flag = method_59(grid);
				bool flag2 = method_59(grid2);
				if ((!flag && !flag2) || (flag && !flag2))
				{
					if (!(grid2.Children[0] is Border element))
					{
						break;
					}
					grid.Children.Clear();
					grid2.Children.Clear();
					grid.Children.Add(element);
				}
				else if (!flag && flag2)
				{
					grid.Children.Clear();
					grid2.Children.Clear();
				}
			}
			else if (grid != null && grid2 == null)
			{
				grid.Children.Clear();
			}
			else
			{
				if (grid != null || grid2 == null || method_59(grid2))
				{
					continue;
				}
				Grid grid3 = method_23($"{string_0}{i}{int_0}", grid2.Height, grid2.Width);
				if (grid3 != null)
				{
					method_28(grid3);
					if (!(grid2.Children[0] is Border element2))
					{
						break;
					}
					grid2.Children.Clear();
					grid3.Children.Add(element2);
					gridPartsContainer.Children.Add(grid3);
					Grid.SetRow(grid3, i);
					Grid.SetColumn(grid3, int_0);
				}
			}
		}
	}

	private void method_52(Grid grid_0, Grid grid_1)
	{
		if (!method_57(grid_0) || grid_0.Name == grid_1.Name)
		{
			return;
		}
		int int_0 = Grid.GetRow(grid_0);
		int int_1 = Grid.GetRow(grid_1);
		if (int_0 == int_1)
		{
			return;
		}
		int count = gridPartsContainer.ColumnDefinitions.Count;
		List<UIElement> source = gridPartsContainer.Children.OfType<UIElement>().ToList();
		Grid grid = new Grid();
		grid?.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		int i;
		for (i = 1; i < count; i++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			UIElement uIElement = source.FirstOrDefault((UIElement uielement_0) => Grid.GetRow(uielement_0) == int_0 && Grid.GetColumn(uielement_0) == i);
			if (uIElement != null)
			{
				gridPartsContainer.Children.Remove(uIElement);
				grid.Children.Add(uIElement);
				Grid.SetRow(uIElement, 0);
				Grid.SetColumn(uIElement, i);
			}
		}
		List<UIElement> list = grid.Children.OfType<UIElement>().ToList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		if (int_0 < int_1)
		{
			int int_2;
			for (int_2 = int_0 + 1; int_2 <= int_1; int_2++)
			{
				int int_3 = int_2 - 1;
				List<UIElement> list2 = source.Where((UIElement uielement_0) => Grid.GetRow(uielement_0) == int_3).ToList();
				if (list2 != null && list2.Count != 0)
				{
					List<UIElement> list3 = source.Where((UIElement uielement_0) => Grid.GetRow(uielement_0) == int_2).ToList();
					if (list3 != null && list3.Count != 0)
					{
						method_53(int_3, count, list2, list3);
					}
				}
			}
		}
		else
		{
			int int_4;
			for (int_4 = int_0 - 1; int_4 >= int_1; int_4--)
			{
				int int_5 = int_4 + 1;
				List<UIElement> list4 = source.Where((UIElement uielement_0) => Grid.GetRow(uielement_0) == int_5).ToList();
				if (list4 != null && list4.Count != 0)
				{
					List<UIElement> list5 = source.Where((UIElement uielement_0) => Grid.GetRow(uielement_0) == int_4).ToList();
					if (list5 != null && list5.Count != 0)
					{
						method_53(int_5, count, list4, list5);
					}
				}
			}
		}
		List<UIElement> list6 = source.Where((UIElement uielement_0) => Grid.GetRow(uielement_0) == int_1).ToList();
		if (list6 != null && list6.Count != 0)
		{
			method_53(int_1, count, list6, list);
		}
	}

	private void method_53(int int_0, int int_1, List<UIElement> list_6, List<UIElement> list_7)
	{
		int i;
		for (i = 1; i < int_1; i++)
		{
			UIElement uIElement = list_6.FirstOrDefault((UIElement uielement_0) => Grid.GetColumn(uielement_0) == i);
			UIElement uIElement2 = list_7.FirstOrDefault((UIElement uielement_0) => Grid.GetColumn(uielement_0) == i);
			if (uIElement == null && uIElement2 == null)
			{
				continue;
			}
			Grid grid = null;
			Grid grid2 = null;
			if (uIElement != null)
			{
				grid = uIElement as Grid;
			}
			if (uIElement2 != null)
			{
				grid2 = uIElement2 as Grid;
			}
			if (grid != null && grid2 != null)
			{
				bool flag = method_59(grid);
				bool flag2 = method_59(grid2);
				if ((!flag && !flag2) || (flag && !flag2))
				{
					if (!(grid2.Children[0] is Border element))
					{
						break;
					}
					grid.Children.Clear();
					grid2.Children.Clear();
					grid.Children.Add(element);
				}
				else if (!flag && flag2)
				{
					grid.Children.Clear();
					grid2.Children.Clear();
				}
			}
			else if (grid != null && grid2 == null)
			{
				grid.Children.Clear();
			}
			else
			{
				if (grid != null || grid2 == null || method_59(grid2))
				{
					continue;
				}
				Grid grid3 = method_23($"{string_0}{int_0}{i}", grid2.Height, grid2.Width);
				if (grid3 != null)
				{
					method_28(grid3);
					if (!(grid2.Children[0] is Border element2))
					{
						break;
					}
					grid2.Children.Clear();
					grid3.Children.Add(element2);
					gridPartsContainer.Children.Add(grid3);
					Grid.SetRow(grid3, int_0);
					Grid.SetColumn(grid3, i);
				}
			}
		}
	}

	private void method_54(bool bool_4)
	{
		_Configuration.IsFillPartsWithColor = bool_4;
		Display.IsFillCamShapes = bool_4;
	}

	private void method_55(Color color_0)
	{
		if (_SelectedPartsCollection == null || _SelectedPartsCollection.Count == 0)
		{
			return;
		}
		if (_UpdatedPartsColorDetailsCollection == null)
		{
			_UpdatedPartsColorDetailsCollection = new List<Tuple<string, string>>();
		}
		for (int i = 0; i < _SelectedPartsCollection.Count; i++)
		{
			Tuple<Grid, Border, UcPartPreview> tuple = _SelectedPartsCollection[i];
			if (tuple != null)
			{
				tuple.Item3.PartInfo.DrawingFillColor = color_0.ToString();
				if (tuple.Item3.PartInfo.Part is CAMShapeTool)
				{
					(tuple.Item3.PartInfo.Part as CAMShapeTool).DrawingFillColor = color_0.ToString();
				}
				tuple.Item3.UpdatePartPreview();
				_UpdatedPartsColorDetailsCollection.Add(Tuple.Create(tuple.Item3.PartInfo.Part.Id, color_0.ToString()));
			}
		}
		method_43();
	}

	private bool method_56(Grid grid_0)
	{
		if (grid_0 == null)
		{
			return false;
		}
		if (grid_0.Tag != null && !(grid_0.Tag.ToString() != string_2))
		{
			return true;
		}
		return false;
	}

	private bool method_57(Grid grid_0)
	{
		if (grid_0 == null)
		{
			return false;
		}
		if (grid_0.Tag != null && (!(grid_0.Tag.ToString() != string_8) || !(grid_0.Tag.ToString() != string_5)))
		{
			return true;
		}
		return false;
	}

	private bool method_58(Grid grid_0, bool bool_4)
	{
		if (grid_0 == null)
		{
			return false;
		}
		if (grid_0.Tag == null)
		{
			return false;
		}
		string text = (bool_4 ? string_5 : string_8);
		if (grid_0.Tag.ToString() != text)
		{
			return false;
		}
		return true;
	}

	private bool method_59(Grid grid_0)
	{
		if (grid_0 == null)
		{
			return true;
		}
		if (grid_0.Children != null)
		{
			return grid_0.Children.Count == 0;
		}
		return true;
	}

	private bool method_60(Grid grid_0, Grid grid_1)
	{
		if (!method_56(grid_0))
		{
			return false;
		}
		if (!method_56(grid_1))
		{
			return false;
		}
		if (grid_0.Name == grid_1.Name)
		{
			return false;
		}
		return true;
	}

	private bool method_61(Grid grid_0, Grid grid_1)
	{
		if (!method_58(grid_0, bool_4: true))
		{
			return false;
		}
		if (!method_58(grid_1, bool_4: true))
		{
			return false;
		}
		if (grid_0.Name == grid_1.Name)
		{
			return false;
		}
		return true;
	}

	private bool method_62(Grid grid_0, Grid grid_1)
	{
		if (!method_58(grid_0, bool_4: false))
		{
			return false;
		}
		if (!method_58(grid_1, bool_4: false))
		{
			return false;
		}
		if (grid_0.Name == grid_1.Name)
		{
			return false;
		}
		return true;
	}

	private Tuple<Grid, Border, UcPartPreview> method_63(Grid grid_0)
	{
		if (grid_0 != null && !method_59(grid_0))
		{
			if (!(grid_0.Children[0] is Border border))
			{
				return null;
			}
			if (!(border.Child is UcPartPreview item))
			{
				return null;
			}
			return Tuple.Create(grid_0, border, item);
		}
		return null;
	}

	private void method_64()
	{
		if (gridPartsContainer == null || gridPartsContainer.RowDefinitions.Count == 0)
		{
			return;
		}
		List<Tuple<IPartInfo, int, int>> list = new List<Tuple<IPartInfo, int, int>>();
		foreach (object child2 in gridPartsContainer.Children)
		{
			if (child2 is Grid && child2 is Grid grid && method_56(grid) && !method_59(grid) && grid.Children[0] is Border { Child: UcPartPreview child })
			{
				list.Add(Tuple.Create(child.PartInfo, Grid.GetRow(grid), Grid.GetColumn(grid)));
			}
		}
		if (list != null && list.Count != 0)
		{
			_SortedPartsCollection = (from tuple_0 in list
				orderby tuple_0.Item2, tuple_0.Item3
				select tuple_0.Item1).ToList();
		}
	}

	private Fluent.ContextMenu method_65()
	{
		Fluent.ContextMenu contextMenu = new Fluent.ContextMenu();
		contextMenu.IsOpen = true;
		Fluent.MenuItem menuItem = new Fluent.MenuItem();
		menuItem.Header = FindResource("MoveToTop");
		menuItem.Click += method_12;
		contextMenu.Items.Add(menuItem);
		Fluent.MenuItem menuItem2 = new Fluent.MenuItem();
		menuItem2.Header = FindResource("MoveToLast");
		menuItem2.Click += method_13;
		contextMenu.Items.Add(menuItem2);
		contextMenu.Items.Add(new Separator());
		ColorGallery colorGallery = new ColorGallery();
		colorGallery.IsNoColorButtonVisible = false;
		colorGallery.Resources = new ResourceDictionary
		{
			Source = new Uri("pack://application:,,,/SteelsCAM.CadCam;component/RibbonThemes/Common.xaml", UriKind.RelativeOrAbsolute)
		};
		ColorGallery colorGallery2 = colorGallery;
		colorGallery2.SelectedColorChanged += cpPartsColorGallery_SelectedColorChanged;
		Fluent.MenuItem menuItem3 = new Fluent.MenuItem();
		menuItem3.Header = FindResource("PartColor");
		menuItem3.Items.Add(colorGallery2);
		if (!chkFillPartsWithColor.IsChecked.Value)
		{
			menuItem3.IsEnabled = false;
		}
		contextMenu.Items.Add(menuItem3);
		return contextMenu;
	}

	private Grid method_66(IPartInfo ipartInfo_0)
	{
		if (ipartInfo_0 == null)
		{
			return null;
		}
		if (gridPartsContainer != null && gridPartsContainer.RowDefinitions.Count != 0)
		{
			foreach (object child2 in gridPartsContainer.Children)
			{
				if (child2 is Grid && child2 is Grid grid && method_56(grid) && !method_59(grid) && grid.Children[0] is Border { Child: UcPartPreview child } && child.PartInfo == ipartInfo_0)
				{
					return grid;
				}
			}
			return null;
		}
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_67(Type type_0, string string_9)
	{
		return Delegate.CreateDelegate(type_0, this, string_9);
	}

	[CompilerGenerated]
	private static int smethod_2(Tuple<int, IPartInfo> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static Tuple<int, IPartInfo> smethod_3(Tuple<int, IPartInfo> tuple_0)
	{
		return tuple_0;
	}

	[CompilerGenerated]
	private static IPartInfo smethod_4(Tuple<int, IPartInfo> tuple_0)
	{
		return tuple_0.Item2;
	}

	[CompilerGenerated]
	private void method_68()
	{
		int count = gridPartsContainer.RowDefinitions.Count;
		int num2 = gridPartsContainer.ColumnDefinitions.Count;
		if (!_IsMinimumPartsQuantityExist)
		{
			num2 = _PartsCollection.Count + 1;
		}
		for (int i = 1; i < num2; i++)
		{
			Grid grid = method_24($"{string_3}0{i}");
			if (grid == null)
			{
				continue;
			}
			grid.Tag = string_5;
			method_29(grid);
			Border border = method_25($"{string_4}0{i}", "BorderVSortStyle");
			if (border != null)
			{
				var image = CreateSortHandleArrow(column: true);
				if (image != null)
				{
					border.Child = image;
					grid.Children.Add(border);
					gridPartsContainer.Children.Add(grid);
					Grid.SetRow(grid, 0);
					Grid.SetColumn(grid, i);
				}
			}
		}
		for (int j = 1; j < count; j++)
		{
			Grid grid2 = method_24($"{string_6}0{j}");
			if (grid2 == null)
			{
				continue;
			}
			grid2.Tag = string_8;
			method_29(grid2);
			Border border2 = method_25($"{string_7}0{j}", "BorderHSortStyle");
			if (border2 != null)
			{
				var image2 = CreateSortHandleArrow(column: false);
				if (image2 != null)
				{
					border2.Child = image2;
					grid2.Children.Add(border2);
					gridPartsContainer.Children.Add(grid2);
					Grid.SetRow(grid2, j);
					Grid.SetColumn(grid2, 0);
				}
			}
		}
	}

	[CompilerGenerated]
	private static int smethod_5(Tuple<Grid, Border, UcPartPreview> tuple_0)
	{
		return Grid.GetRow(tuple_0.Item1);
	}

	[CompilerGenerated]
	private static int smethod_6(Tuple<Grid, Border, UcPartPreview> tuple_0)
	{
		return Grid.GetColumn(tuple_0.Item1);
	}

	[CompilerGenerated]
	private static IPartInfo smethod_7(Tuple<Grid, Border, UcPartPreview> tuple_0)
	{
		return tuple_0.Item3.PartInfo;
	}

	[CompilerGenerated]
	private static bool smethod_8(IPartInfo ipartInfo_0)
	{
		return ipartInfo_0 == null;
	}

	[CompilerGenerated]
	private static int smethod_9(Tuple<IPartInfo, int, int> tuple_0)
	{
		return tuple_0.Item2;
	}

	[CompilerGenerated]
	private static int smethod_10(Tuple<IPartInfo, int, int> tuple_0)
	{
		return tuple_0.Item3;
	}

	[CompilerGenerated]
	private static IPartInfo smethod_11(Tuple<IPartInfo, int, int> tuple_0)
	{
		return tuple_0.Item1;
	}
}
