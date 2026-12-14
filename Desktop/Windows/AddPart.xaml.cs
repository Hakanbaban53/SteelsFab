using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.Desktop;

public partial class AddPart : WindowBase, IComponentConnector
{
	[CompilerGenerated]
	private sealed class Class73
	{
		public AddPartDataGrid addPartDataGrid_0;

		public double double_0;

		public double double_1;

		public double double_2;

		public AddPart addPart_0;

		public NotifyCollectionChangedEventArgs notifyCollectionChangedEventArgs_0;

		public void method_0()
		{
			new DateTimeOffset(DateTime.Now);
			lock (addPart_0.stopwatch_0)
			{
				switch (notifyCollectionChangedEventArgs_0.Action)
				{
				case NotifyCollectionChangedAction.Add:
				{
					addPartDataGrid_0 = notifyCollectionChangedEventArgs_0.NewItems[0] as AddPartDataGrid;
					CAMShapeTool camshapeTool_2 = addPartDataGrid_0.DrawingShapes.First() as CAMShapeTool;
					camshapeTool_2 = NestingHelper.GetBestRotation(camshapeTool_2, double_2, double_1);
					camshapeTool_2.Data = addPartDataGrid_0.FilePath;
					camshapeTool_2.Rotation = 1;
					if (!(camshapeTool_2.BoundingBox.Width <= CommonConstants.MMScan) && !(camshapeTool_2.BoundingBox.Height <= CommonConstants.MMScan))
					{
						if (addPartDataGrid_0.OffsetDrawingShapes != null && addPartDataGrid_0.OffsetDrawingShapes.Count != 0)
						{
							CAMShapeTool cAMShapeTool = addPartDataGrid_0.OffsetDrawingShapes.First() as CAMShapeTool;
							cAMShapeTool.RotateShape(camshapeTool_2.RotationAngleAdjusted, cAMShapeTool.BoundingBoxCenter);
							cAMShapeTool.Rotation = 1;
							cAMShapeTool.RotationAngle = 0.0;
							cAMShapeTool.RotationAngleAdjusted = camshapeTool_2.RotationAngleAdjusted;
							cAMShapeTool.UpdateMeasurements();
							camshapeTool_2 = cAMShapeTool;
						}
						else
						{
							addPartDataGrid_0.OffsetDrawingShapes.Add(camshapeTool_2);
						}
						NestingHelper.AddRotationsToRealShapes(camshapeTool_2);
						if (addPartDataGrid_0 != null)
						{
							NestingShapeGroup item = new NestingShapeGroup(camshapeTool_2, addPartDataGrid_0.Quantity, double_0, new RectangleF(0.0, 0.0, double_2, double_1));
							addPart_0.list_0.Add(item);
						}
						else
						{
							NestingShapeGroup item2 = new NestingShapeGroup(camshapeTool_2, addPartDataGrid_0.Quantity);
							addPart_0.list_0.Add(item2);
						}
					}
					break;
				}
				case NotifyCollectionChangedAction.Remove:
				{
					addPartDataGrid_0 = notifyCollectionChangedEventArgs_0.OldItems[0] as AddPartDataGrid;
					CAMShapeTool camshapeTool_ = addPartDataGrid_0.DrawingShapes.First() as CAMShapeTool;
					NestingHelper.RemoveRotationsFromRealShapes(camshapeTool_);
					addPart_0.list_0.RemoveAll((NestingShapeGroup nestingShapeGroup_0) => string.Equals(nestingShapeGroup_0.Shapes[0].Data.ToString(), addPartDataGrid_0.FilePath, StringComparison.InvariantCulture));
					break;
				}
				}
			}
			addPart_0.Dispatcher.EnsureUIThreadSync(() =>
			{
				if (addPart_0.bool_3)
				{
					addPart_0.bool_3 = false;
					addPart_0.btnQuickNesting_Click(addPart_0.btnQuickNesting, new RoutedEventArgs());
				}
				else if (addPart_0.bool_4)
				{
					addPart_0.bool_4 = false;
					addPart_0.btnManualNesting_Click(addPart_0.btnManualNesting, new RoutedEventArgs());
				}
				else if (addPart_0.bool_5)
				{
					addPart_0.bool_5 = false;
					addPart_0.btnCancel_Click(addPart_0.btnCancel, new RoutedEventArgs());
				}
			});
		}

		public bool method_1(NestingShapeGroup nestingShapeGroup_0)
		{
			return string.Equals(nestingShapeGroup_0.Shapes[0].Data.ToString(), addPartDataGrid_0.FilePath, StringComparison.InvariantCulture);
		}

		private void method_2()
		{
			if (addPart_0.bool_3)
			{
				addPart_0.bool_3 = false;
				addPart_0.btnQuickNesting_Click(addPart_0.btnQuickNesting, new RoutedEventArgs());
			}
			else if (addPart_0.bool_4)
			{
				addPart_0.bool_4 = false;
				addPart_0.btnManualNesting_Click(addPart_0.btnManualNesting, new RoutedEventArgs());
			}
			else if (addPart_0.bool_5)
			{
				addPart_0.bool_5 = false;
				addPart_0.btnCancel_Click(addPart_0.btnCancel, new RoutedEventArgs());
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class74
	{
		public double double_0;

		public double double_1;

		public double double_2;

		public double double_3;

		public AddPart addPart_0;

		public bool bool_0;

		public void method_0()
		{
			lock (addPart_0.stopwatch_0)
			{
				foreach (AddPartDataGrid item3 in addPart_0.observableCollection_0)
				{
					if (item3 == null)
					{
						return;
					}
					CAMShapeTool cAMShapeTool = item3.DrawingShapes.First() as CAMShapeTool;
					if (cAMShapeTool.BoundingBox.Width <= CommonConstants.MMScan || !(cAMShapeTool.BoundingBox.Height > CommonConstants.MMScan))
					{
						return;
					}
					cAMShapeTool = NestingHelper.GetBestRotation(cAMShapeTool, double_3, double_2);
					cAMShapeTool.Data = item3.FilePath;
					cAMShapeTool.Rotation = 1;
					if (item3.OffsetDrawingShapes.IsNullOrEmpty())
					{
						CAMShapeTool cAMShapeTool2 = new ShapeHelperExtended().OffsetCamShape(double_1 / 2.0, cAMShapeTool.Clone() as CAMShapeTool);
						if (cAMShapeTool2 != null)
						{
							item3.OffsetDrawingShapes.Add(cAMShapeTool2);
						}
						else
						{
							item3.OffsetDrawingShapes.Add(cAMShapeTool.Clone() as CAMShapeTool);
						}
					}
					else
					{
						CAMShapeTool cAMShapeTool3 = item3.OffsetDrawingShapes.First() as CAMShapeTool;
						cAMShapeTool3.RotateShape(cAMShapeTool.RotationAngleAdjusted, cAMShapeTool3.BoundingBoxCenter);
						cAMShapeTool3.Rotation = 1;
						cAMShapeTool3.RotationAngle = 0.0;
						cAMShapeTool3.RotationAngleAdjusted = cAMShapeTool.RotationAngleAdjusted;
						cAMShapeTool3.UpdateMeasurements();
						cAMShapeTool = cAMShapeTool3;
					}
					BevelShapeHelper.ApplyBevelForPipeMode(cAMShapeTool, addPart_0._Canvas as WPFCamCanvas);
					NestingHelper.AddRotationsToRealShapes(cAMShapeTool);
					if (bool_0)
					{
						NestingShapeGroup item = new NestingShapeGroup(cAMShapeTool, item3.Quantity, double_0, new RectangleF(0.0, 0.0, double_3, double_2));
						addPart_0.list_0.Add(item);
					}
					else
					{
						NestingShapeGroup item2 = new NestingShapeGroup(new List<CAMShapeTool> { cAMShapeTool }, item3.Quantity);
						addPart_0.list_0.Add(item2);
					}
				}
			}
			addPart_0.Dispatcher.EnsureUIThreadSync(() =>
			{
				if (addPart_0.bool_3)
				{
					addPart_0.btnQuickNesting_Click(addPart_0.btnQuickNesting, new RoutedEventArgs());
				}
				else if (addPart_0.bool_4)
				{
					addPart_0.btnManualNesting_Click(addPart_0.btnManualNesting, new RoutedEventArgs());
				}
				else if (addPart_0.bool_5)
				{
					addPart_0.bool_5 = false;
					addPart_0.btnCancel_Click(addPart_0.btnCancel, new RoutedEventArgs());
				}
			});
		}

		private void method_1()
		{
			if (addPart_0.bool_3)
			{
				addPart_0.btnQuickNesting_Click(addPart_0.btnQuickNesting, new RoutedEventArgs());
			}
			else if (addPart_0.bool_4)
			{
				addPart_0.btnManualNesting_Click(addPart_0.btnManualNesting, new RoutedEventArgs());
			}
			else if (addPart_0.bool_5)
			{
				addPart_0.bool_5 = false;
				addPart_0.btnCancel_Click(addPart_0.btnCancel, new RoutedEventArgs());
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class75
	{
		public DataGridRow dataGridRow_0;

		public HitTestResultBehavior method_0(HitTestResult hitTestResult_0)
		{
			DataGridRow typedParent = WPFCommon.GetTypedParent<DataGridRow>(hitTestResult_0.VisualHit);
			if (typedParent != null)
			{
				dataGridRow_0 = typedParent;
				return HitTestResultBehavior.Stop;
			}
			return HitTestResultBehavior.Continue;
		}
	}

	[CompilerGenerated]
	private sealed class Class76
	{
		public int int_0;

		public AddPart addPart_0;

		public bool method_0(NestingShapeGroup nestingShapeGroup_0)
		{
			return object.Equals(nestingShapeGroup_0.Shapes[0].Data, addPart_0.observableCollection_0[int_0].FilePath);
		}
	}

	[CompilerGenerated]
	private sealed class Class77
	{
		public string string_0;

		public bool method_0(NestingShape nestingShape_0)
		{
			return nestingShape_0.ShapeFilePath == string_0;
		}

		public bool method_1(NestingShape nestingShape_0)
		{
			return nestingShape_0.ShapeFilePath == string_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class78
	{
		public string string_0;

		public List<IDrawObject> list_0;

		public AddPart addPart_0;

		public void method_0()
		{
			addPart_0.method_27(string_0);
			if (addPart_0.FormClosed)
			{
				return;
			}
			addPart_0.Dispatcher.EnsureUIThreadSync(() =>
			{
				if (addPart_0.busyIndicator.IsBusy)
				{
					addPart_0.busyIndicator.IsBusy = false;
				}
			});
		}

		public void method_1()
		{
			addPart_0.method_28(string_0, list_0);
			if (addPart_0.FormClosed)
			{
				return;
			}
			addPart_0.Dispatcher.EnsureUIThreadSync(() =>
			{
				if (!addPart_0.FormClosed && addPart_0.busyIndicator.IsBusy)
				{
					addPart_0.busyIndicator.IsBusy = false;
				}
			});
		}

		private void method_2()
		{
			if (addPart_0.busyIndicator.IsBusy)
			{
				addPart_0.busyIndicator.IsBusy = false;
			}
		}

		private void method_3()
		{
			if (!addPart_0.FormClosed && addPart_0.busyIndicator.IsBusy)
			{
				addPart_0.busyIndicator.IsBusy = false;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class79
	{
		public AddPart addPart_0;

		public List<string> list_0;

		public void method_0()
		{
			addPart_0.method_26(list_0, bool_9: true);
			if (addPart_0.FormClosed)
			{
				return;
			}
			addPart_0.Dispatcher.EnsureUIThreadSync(() =>
			{
				if (addPart_0.busyIndicator.IsBusy)
				{
					addPart_0.busyIndicator.IsBusy = false;
				}
			});
		}

		private void method_1()
		{
			if (addPart_0.busyIndicator.IsBusy)
			{
				addPart_0.busyIndicator.IsBusy = false;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class80
	{
		public AddPart addPart_0;

		public List<NestingShape> list_0;

		public void method_0()
		{
			foreach (NestingShape item in list_0)
			{
				addPart_0.method_34(item.ShapeFilePath, item.Quantity, item.Notes);
			}
			if (addPart_0.FormClosed)
			{
				return;
			}
			addPart_0.Dispatcher.EnsureUIThreadSync(() =>
			{
				if (addPart_0.busyIndicator.IsBusy)
				{
					addPart_0.busyIndicator.IsBusy = false;
				}
			});
		}

		private void method_1()
		{
			if (addPart_0.busyIndicator.IsBusy)
			{
				addPart_0.busyIndicator.IsBusy = false;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class81
	{
		public AddPart addPart_0;

		public string path;

		public bool method_0(AddPartDataGrid addPartDataGrid_0)
		{
			return addPartDataGrid_0.FilePath.Equals(path, StringComparison.InvariantCultureIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class Class82
	{
		public double double_0;

		public AddPart addPart_0;

		public void method_0()
		{
			double_0 = addPart_0.method_39();
		}
	}

	[CompilerGenerated]
	private sealed class Class83
	{
		public AddPartDataGrid addPartDataGrid_0;

		public AddPart addPart_0;

		public void method_0()
		{
			addPart_0.observableCollection_0.Add(addPartDataGrid_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class84
	{
		public string string_0;

		public bool method_0(IPartInfo ipartInfo_0)
		{
			return string.Equals(ipartInfo_0.Data, string_0, StringComparison.InvariantCulture);
		}
	}

	[CompilerGenerated]
	private sealed class Class85
	{
		public bool bool_0;

		public AddPart addPart_0;

		public List<IDrawObject> list_0;

		public void method_0(int int_0, ParallelLoopState parallelLoopState_0)
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject != null && !addPart_0.method_46(drawObject))
			{
				bool_0 = false;
				parallelLoopState_0.Stop();
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class86
	{
		public bool bool_0;

		public AddPart addPart_0;

		public string string_0;

		public void method_0()
		{
			switch (Common.ShowMessage(addPart_0, CommonFunction.GetUIMessage("CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE"), CommonFunction.GetUIMessage("ERROR_IN_SHAPE"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation))
			{
			default:
				bool_0 = false;
				break;
			case System.Windows.Forms.DialogResult.Yes:
				addPart_0.DxfToEditInCad = string_0;
				addPart_0.IsEditShape = true;
				addPart_0.Hide();
				break;
			case System.Windows.Forms.DialogResult.No:
				bool_0 = true;
				break;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class87
	{
		public string string_0;

		public bool method_0(AddPartDataGrid addPartDataGrid_0)
		{
			return string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_0));
		}

		public bool method_1(AddPartDataGrid addPartDataGrid_0)
		{
			return string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class88
	{
		public List<IDrawObject> list_0;

		public string string_0;

		public void method_0()
		{
			list_0 = WPFStaticCanvas.OpenFile(string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class89
	{
		public List<IDrawObject> list_0;

		public string string_0;

		public void method_0()
		{
			list_0 = WPFStaticCanvas.OpenFile(string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class90
	{
		public string string_0;

		public bool method_0(AddPartDataGrid addPartDataGrid_0)
		{
			return string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_0));
		}

		public bool method_1(AddPartDataGrid addPartDataGrid_0)
		{
			return string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class91
	{
		public IDrawObject[] idrawObject_0;

		public List<IDrawObject> list_0;

		public void method_0(int int_0)
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject.ObjectType == CommonEnums.eShape.Point)
			{
				if (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Marking || drawObject.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)
				{
					idrawObject_0[int_0] = drawObject;
				}
				return;
			}
			double num = Math.Round(Utils.CalculatePerimeter(drawObject), 4);
			if (num != 0.0)
			{
				idrawObject_0[int_0] = drawObject;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class92
	{
		public List<IDrawObject> list_0;

		public double[] double_0;

		public void method_0(int int_0)
		{
			double_0[int_0] = Utils.CalculatePerimeter(list_0[int_0]);
		}
	}

	[CompilerGenerated]
	private sealed class Class93
	{
		public List<IDrawObject> list_0;

		public List<IDrawObject> list_1;

		public void method_0()
		{
			PleaseWaitDialog pleaseWaitDialog = new PleaseWaitDialog
			{
				ShowInTaskbar = false
			};
			Task task = new Task(() =>
			{
				list_0 = ErrorDisplayCommand.CorrectObjectsForCloseshape(list_1, 0.001);
			});
			Stopwatch stopwatch = Stopwatch.StartNew();
			task.Start();
			while (task.Status != TaskStatus.RanToCompletion && stopwatch.Elapsed.Seconds < 5)
			{
			}
			task.Wait();
			pleaseWaitDialog.Close();
		}

		public void method_1()
		{
			list_0 = ErrorDisplayCommand.CorrectObjectsForCloseshape(list_1, 0.001);
		}
	}

	private const string string_0 = "LastNestedJob";

	private bool bool_0 = true;

	private bool bool_1;

	private int int_0;

	private ObservableCollection<AddPartDataGrid> observableCollection_0 = new ObservableCollection<AddPartDataGrid>();

	private List<NestingShapeGroup> list_0 = new List<NestingShapeGroup>();

	private static string string_1 = string.Empty;

	private Stopwatch stopwatch_0 = new Stopwatch();

	private System.Windows.Controls.Button button_0;

	private bool bool_2 = true;

	private readonly string string_2;

	private int int_1;

	private int int_2;

	private bool bool_3;

	private bool bool_4;

	private bool bool_5;

	public bool IsEditShape;

	public List<CAMShapeTool> LstCAMShapes = new List<CAMShapeTool>();

	public string PathOfFileToEdit = string.Empty;

	public CommonEnums.NestingAlgorithm NestingType = CommonEnums.NestingAlgorithm.BestFitAutoNesting;

	private List<IPartInfo> list_1 = new List<IPartInfo>();

	private bool bool_6 = true;

	public string DxfToEditInCad = string.Empty;

	private bool bool_7;

	[CompilerGenerated]
	private WPFCommonCanvas wpfcommonCanvas_0;

	[CompilerGenerated]
	private Configuration configuration_0;

	[CompilerGenerated]
	private bool bool_8;

	[CompilerGenerated]
	private UcOptionDialog ucOptionDialog_0;

	[CompilerGenerated]
	private static Func<AddPartDataGrid, double> func_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, RectangleF> func_2;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_3;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_4;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<IDrawObject>> func_5;

	[CompilerGenerated]
	private static Predicate<CloseShapeTool> predicate_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_6;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_7;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_8;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_9;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_10;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_11;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_12;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_13;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_14;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_15;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_16;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_17;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_18;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_19;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<IDrawObject>> func_20;

	[CompilerGenerated]
	private static Predicate<CAMShapeTool> predicate_1;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_2;

	[CompilerGenerated]
	private static Predicate<CloseShapeTool> predicate_3;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_21;

	[CompilerGenerated]
	private static Func<NestingShape, bool> func_22;

	public List<NestingShapeGroup> lstNestingShapeGroup => list_0;

	private WPFCommonCanvas _Canvas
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

	private Configuration CurrentConfiguration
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

	private bool FormClosed
	{
		[CompilerGenerated]
		get
		{
			return bool_8;
		}
		[CompilerGenerated]
		set
		{
			bool_8 = value;
		}
	}

	public bool IsAddPart
	{
		get
		{
			return bool_1;
		}
		set
		{
			bool_1 = value;
		}
	}

	public List<AddPartDataGrid> SelectedShapes => observableCollection_0.OrderByDescending((AddPartDataGrid addPartDataGrid_0) => addPartDataGrid_0.Width * addPartDataGrid_0.Height).ToList();

	public UcOptionDialog OptionDialog
	{
		[CompilerGenerated]
		get
		{
			return ucOptionDialog_0;
		}
		[CompilerGenerated]
		set
		{
			ucOptionDialog_0 = value;
		}
	}

	public AddPart()
	{
		try
		{
			try
			{
				InitializeComponent();
			}
			catch (Exception)
			{
			}
			dgvShapeDetails.ItemsSource = observableCollection_0;
			UcDesktopFolderBrowser ucDesktopFolderBrowser = wPFExplorerTree1;
			ucDesktopFolderBrowser.SelectedItemChanged = (UcDesktopFolderBrowser.delSelectedItemChanged)Delegate.Combine(ucDesktopFolderBrowser.SelectedItemChanged, new UcDesktopFolderBrowser.delSelectedItemChanged(method_4));
			wPFExplorerTree1.FileExplorer.OnFileDoubleClick += method_5;
			wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected += method_6;
			CurrentConfiguration = Configuration.GetConfiguration();
			txtPartTolerance.Text = CurrentConfiguration.ToleranceValue.ToString();
			string_2 = "Please Wait";
		}
		catch (Exception)
		{
		}
	}

	public AddPart(WPFCommonCanvas wpfcommonCanvas_1, List<IPartInfo> list_2)
		: this()
	{
		list_1 = list_2;
		_Canvas = wpfcommonCanvas_1;
	}

	[Obsolete]
	public AddPart(List<IPartInfo> list_2, List<AddPartDataGrid> list_3, string string_3, bool bool_9)
		: this()
	{
		bool_6 = bool_9;
		list_1 = list_2;
		if (list_1 == null)
		{
			list_1 = new List<IPartInfo>();
		}
		if (list_3 != null && list_3.Count > 0)
		{
			list_3.ForEach((AddPartDataGrid addPartDataGrid_0) =>
			{
				observableCollection_0.Add(addPartDataGrid_0);
			});
		}
	}

	public void AddCorrectedDxfFile(string string_3)
	{
		IsEditShape = false;
		method_27(string_3);
	}

	public void ChangeSelectedDirectory(string string_3)
	{
		if (string.Equals(string_3, wPFExplorerTree1.SelectedImagePath, StringComparison.InvariantCultureIgnoreCase) || string.IsNullOrWhiteSpace(string_3))
		{
			return;
		}
		try
		{
			if (File.Exists(string_3))
			{
				string directoryName = Path.GetDirectoryName(string_3);
				wPFExplorerTree1.SetSelectedFilePath(directoryName);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError("Error in ChangeSelectedDirectory-> path =" + string_3, exception_);
		}
	}

	private void method_1(object sender, NotifyCollectionChangedEventArgs e)
	{
		AddPartDataGrid addPartDataGrid_0 = null;
		double double_0 = ((OptionDialog == null) ? CurrentConfiguration.DistanceBetweenShapes : OptionDialog.DistanceBwShapes);
		double num = ((OptionDialog == null) ? CurrentConfiguration.CuttingOffset : OptionDialog.CuttingOffset);
		double num2 = ((OptionDialog == null) ? CurrentConfiguration.SheetTopMargin : OptionDialog.SheetTopMargin);
		double num3 = ((OptionDialog == null) ? CurrentConfiguration.SheetBottomMargin : OptionDialog.SheetBottomMargin);
		double num4 = ((OptionDialog == null) ? CurrentConfiguration.SheetLeftMargin : OptionDialog.SheetLeftMargin);
		double num5 = ((OptionDialog == null) ? CurrentConfiguration.SheetRightMargin : OptionDialog.SheetRightMargin);
		double double_1 = ((OptionDialog == null) ? (CurrentConfiguration.SheetHeight - num2 - num3 - num) : (OptionDialog.SheetHeight - num2 - num3 - num));
		double double_2 = ((OptionDialog == null) ? (CurrentConfiguration.SheetWidth - num4 - num5 - num) : (OptionDialog.SheetWidth - num4 - num5 - num));
		Task.Factory.StartNew(() =>
		{
			new DateTimeOffset(DateTime.Now);
			lock (stopwatch_0)
			{
				switch (e.Action)
				{
				case NotifyCollectionChangedAction.Add:
				{
					addPartDataGrid_0 = e.NewItems[0] as AddPartDataGrid;
					CAMShapeTool camshapeTool_2 = addPartDataGrid_0.DrawingShapes.First() as CAMShapeTool;
					camshapeTool_2 = NestingHelper.GetBestRotation(camshapeTool_2, double_2, double_1);
					camshapeTool_2.Data = addPartDataGrid_0.FilePath;
					camshapeTool_2.Rotation = 1;
					if (!(camshapeTool_2.BoundingBox.Width <= CommonConstants.MMScan) && !(camshapeTool_2.BoundingBox.Height <= CommonConstants.MMScan))
					{
						if (addPartDataGrid_0.OffsetDrawingShapes != null && addPartDataGrid_0.OffsetDrawingShapes.Count != 0)
						{
							CAMShapeTool cAMShapeTool = addPartDataGrid_0.OffsetDrawingShapes.First() as CAMShapeTool;
							cAMShapeTool.RotateShape(camshapeTool_2.RotationAngleAdjusted, cAMShapeTool.BoundingBoxCenter);
							cAMShapeTool.Rotation = 1;
							cAMShapeTool.RotationAngle = 0.0;
							cAMShapeTool.RotationAngleAdjusted = camshapeTool_2.RotationAngleAdjusted;
							cAMShapeTool.UpdateMeasurements();
							camshapeTool_2 = cAMShapeTool;
						}
						else
						{
							addPartDataGrid_0.OffsetDrawingShapes.Add(camshapeTool_2);
						}
						NestingHelper.AddRotationsToRealShapes(camshapeTool_2);
						if (addPartDataGrid_0 != null)
						{
							NestingShapeGroup item = new NestingShapeGroup(camshapeTool_2, addPartDataGrid_0.Quantity, double_0, new RectangleF(0.0, 0.0, double_2, double_1));
							list_0.Add(item);
						}
						else
						{
							NestingShapeGroup item2 = new NestingShapeGroup(camshapeTool_2, addPartDataGrid_0.Quantity);
							list_0.Add(item2);
						}
					}
					break;
				}
				case NotifyCollectionChangedAction.Remove:
				{
					addPartDataGrid_0 = e.OldItems[0] as AddPartDataGrid;
					CAMShapeTool camshapeTool_ = addPartDataGrid_0.DrawingShapes.First() as CAMShapeTool;
					NestingHelper.RemoveRotationsFromRealShapes(camshapeTool_);
					list_0.RemoveAll((NestingShapeGroup nestingShapeGroup_0) => string.Equals(nestingShapeGroup_0.Shapes[0].Data.ToString(), addPartDataGrid_0.FilePath, StringComparison.InvariantCulture));
					break;
				}
				}
			}
			Dispatcher.EnsureUIThreadSync(() =>
			{
				if (bool_3)
				{
					bool_3 = false;
					btnQuickNesting_Click(btnQuickNesting, new RoutedEventArgs());
				}
				else if (bool_4)
				{
					bool_4 = false;
					btnManualNesting_Click(btnManualNesting, new RoutedEventArgs());
				}
				else if (bool_5)
				{
					bool_5 = false;
					btnCancel_Click(btnCancel, new RoutedEventArgs());
				}
			});
		});
		method_53();
	}

	private void method_2(bool bool_9)
	{
		double double_0 = ((OptionDialog == null) ? CurrentConfiguration.DistanceBetweenShapes : OptionDialog.DistanceBwShapes);
		double double_1 = ((OptionDialog == null) ? CurrentConfiguration.CuttingOffset : OptionDialog.CuttingOffset);
		double num = ((OptionDialog == null) ? CurrentConfiguration.SheetTopMargin : OptionDialog.SheetTopMargin);
		double num2 = ((OptionDialog == null) ? CurrentConfiguration.SheetBottomMargin : OptionDialog.SheetBottomMargin);
		double num3 = ((OptionDialog == null) ? CurrentConfiguration.SheetLeftMargin : OptionDialog.SheetLeftMargin);
		double num4 = ((OptionDialog == null) ? CurrentConfiguration.SheetRightMargin : OptionDialog.SheetRightMargin);
		double double_2 = ((OptionDialog == null) ? (CurrentConfiguration.SheetHeight - num - num2 - double_1) : (OptionDialog.SheetHeight - num - num2 - double_1));
		double double_3 = ((OptionDialog == null) ? (CurrentConfiguration.SheetWidth - num3 - num4 - double_1) : (OptionDialog.SheetWidth - num3 - num4 - double_1));
		Task.Factory.StartNew(() =>
		{
			lock (stopwatch_0)
			{
				foreach (AddPartDataGrid item3 in observableCollection_0)
				{
					if (item3 == null)
					{
						return;
					}
					CAMShapeTool cAMShapeTool = item3.DrawingShapes.First() as CAMShapeTool;
					if (cAMShapeTool.BoundingBox.Width <= CommonConstants.MMScan || !(cAMShapeTool.BoundingBox.Height > CommonConstants.MMScan))
					{
						return;
					}
					cAMShapeTool = NestingHelper.GetBestRotation(cAMShapeTool, double_3, double_2);
					cAMShapeTool.Data = item3.FilePath;
					cAMShapeTool.Rotation = 1;
					if (item3.OffsetDrawingShapes.IsNullOrEmpty())
					{
						CAMShapeTool cAMShapeTool2 = new ShapeHelperExtended().OffsetCamShape(double_1 / 2.0, cAMShapeTool.Clone() as CAMShapeTool);
						if (cAMShapeTool2 != null)
						{
							item3.OffsetDrawingShapes.Add(cAMShapeTool2);
						}
						else
						{
							item3.OffsetDrawingShapes.Add(cAMShapeTool.Clone() as CAMShapeTool);
						}
					}
					else
					{
						CAMShapeTool cAMShapeTool3 = item3.OffsetDrawingShapes.First() as CAMShapeTool;
						cAMShapeTool3.RotateShape(cAMShapeTool.RotationAngleAdjusted, cAMShapeTool3.BoundingBoxCenter);
						cAMShapeTool3.Rotation = 1;
						cAMShapeTool3.RotationAngle = 0.0;
						cAMShapeTool3.RotationAngleAdjusted = cAMShapeTool.RotationAngleAdjusted;
						cAMShapeTool3.UpdateMeasurements();
						cAMShapeTool = cAMShapeTool3;
					}
					BevelShapeHelper.ApplyBevelForPipeMode(cAMShapeTool, _Canvas as WPFCamCanvas);
					NestingHelper.AddRotationsToRealShapes(cAMShapeTool);
					if (bool_9)
					{
						NestingShapeGroup item = new NestingShapeGroup(cAMShapeTool, item3.Quantity, double_0, new RectangleF(0.0, 0.0, double_3, double_2));
						list_0.Add(item);
					}
					else
					{
						NestingShapeGroup item2 = new NestingShapeGroup(new List<CAMShapeTool> { cAMShapeTool }, item3.Quantity);
						list_0.Add(item2);
					}
				}
			}
			Dispatcher.EnsureUIThreadSync(() =>
			{
				if (bool_3)
				{
					btnQuickNesting_Click(btnQuickNesting, new RoutedEventArgs());
				}
				else if (bool_4)
				{
					btnManualNesting_Click(btnManualNesting, new RoutedEventArgs());
				}
				else if (bool_5)
				{
					bool_5 = false;
					btnCancel_Click(btnCancel, new RoutedEventArgs());
				}
			});
		});
	}

	private void method_3(object sender, CancelEventArgs e)
	{
		FormClosed = true;
		if (bool_2)
		{
			Dispose();
		}
		else
		{
			method_62();
		}
	}

	private void WindowBase_ContentRendered(object sender, EventArgs e)
	{
		try
		{
			smethod_6(btnQuickNesting);
			if (wPFExplorerTree1 != null)
			{
				wPFExplorerTree1.SetSelectionMode(System.Windows.Controls.SelectionMode.Extended);
			}
			method_19();
			if (ApplicationInfo.IsPipeCAM() && IsAddPart)
			{
				btnQuickNesting.Visibility = Visibility.Collapsed;
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	protected override void OnPreviewKeyDown(System.Windows.Input.KeyEventArgs e)
	{
		if (FormClosed)
		{
			return;
		}
		base.OnPreviewKeyDown(e);
		switch (e.Key)
		{
		case Key.Escape:
			Close();
			break;
		default:
			int_0 = 0;
			break;
		case Key.Return:
			if (txtPartTolerance.IsKeyboardFocused)
			{
				e.Handled = true;
				CurrentConfiguration.ToleranceValue = txtPartTolerance.Text.ConvertToDoubleSafe();
				Configuration.Save(CurrentConfiguration);
				Configuration.ReadAndUpdateLastJobConfig();
				TraversalRequest request = new TraversalRequest(FocusNavigationDirection.Previous);
				txtPartTolerance.MoveFocus(request);
			}
			int_0++;
			if (e.Source != btnQuickNesting && int_0 > 1)
			{
				smethod_6(btnQuickNesting);
			}
			break;
		}
	}

	private void method_4()
	{
		if (!FormClosed)
		{
			string filter = string.Join("|", SupportedPartFileTypes().Select(FileManager.GetSearchPattern));
			wPFExplorerTree1.FileExplorer.BindFiles(wPFExplorerTree1.SelectedImagePath, filter);
		}
	}

	private static CommonEnums.FileExtension[] SupportedPartFileTypes() =>
		ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam
			? new[] { CommonEnums.FileExtension.DXF, CommonEnums.FileExtension.PIPE }
			: new[] { CommonEnums.FileExtension.DXF };

	private void method_5()
	{
		if (!FormClosed)
		{
			method_24();
		}
	}

	private void method_6()
	{
		if (!FormClosed)
		{
			method_25(wPFExplorerTree1.FileExplorer.SelectedFilePaths);
		}
	}

	private void method_7()
	{
		PathOfFileToEdit = wPFExplorerTree1.FileExplorer.SelectedFilePath;
	}

	private void method_8()
	{
	}

	private void btnManualNesting_Click(object sender, RoutedEventArgs e)
	{
		if (observableCollection_0.IsNullOrEmpty())
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("ADD_FILE"), CommonFunction.GetUIMessage("ADD_FILE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		if (!bool_4)
		{
			method_2(bool_9: false);
		}
		if (bool_4 && smethod_10(stopwatch_0, null))
		{
			NestingType = CommonEnums.NestingAlgorithm.ManualNesting;
			if (!IsAddPart)
			{
				method_15();
			}
			else
			{
				method_17();
			}
			bool_2 = false;
			Close();
		}
		else
		{
			bool_4 = true;
			Dispatcher.EnsureUIThreadSync(() =>
			{
				method_14();
			});
		}
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		bool_3 = false;
		bool_4 = false;
		bool_5 = true;
		NestingType = CommonEnums.NestingAlgorithm.Cancel;
		Close();
	}

	private void btnQuickNesting_Click(object sender, RoutedEventArgs e)
	{
		if (!bool_3)
		{
			method_2(bool_9: true);
		}
		if (bool_3 && smethod_10(stopwatch_0, null))
		{
			if (observableCollection_0.Count != 0)
			{
				NestingType = CommonEnums.NestingAlgorithm.QuickFitAutoNesting;
				method_15();
				bool_2 = false;
				Close();
			}
			else
			{
				Dispatcher.EnsureUIThreadSync(() =>
				{
					busyIndicator.IsBusy = false;
				});
				Common.ShowMessage(CommonFunction.GetUIMessage("ADD_FILE"), CommonFunction.GetUIMessage("ADD_FILE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				bool_3 = false;
			}
			return;
		}
		bool_3 = true;
		if (observableCollection_0.Count != 0)
		{
			Dispatcher.EnsureUIThreadSync(() =>
			{
				method_14();
			});
		}
	}

	private void btnAddShapesFromGallery_Click(object sender, RoutedEventArgs e)
	{
		MyGallery myGallery = new MyGallery(CommonEnums.eMyGalleryMode.OpenFromCAM);
		myGallery.ShowDialog();
		if (!myGallery.IsPerformOperation)
		{
			return;
		}
		List<string> selectedShapesFileNames = myGallery.SelectedShapesFileNames;
		if (selectedShapesFileNames == null)
		{
			return;
		}
		foreach (string item in selectedShapesFileNames)
		{
			method_27(PathOfFileToEdit = item, bool_9: true);
			if (IsEditShape)
			{
				break;
			}
		}
	}

	private void method_9(object sender, RoutedEventArgs e)
	{
		if (!wPFExplorerTree1.FileExplorer.SelectedFilePaths.IsNullOrEmpty())
		{
			method_25(wPFExplorerTree1.FileExplorer.SelectedFilePaths);
		}
	}

	private void btnAddShapes_Click(object sender, RoutedEventArgs e)
	{
		method_24();
	}

	private void btnBrowseFiles_Click(object sender, RoutedEventArgs e)
	{
		string initialDirectory = string.IsNullOrWhiteSpace(wPFExplorerTree1.SelectedImagePath)
			? CurrentConfiguration.OpenFileDialogFolderPath
			: wPFExplorerTree1.SelectedImagePath;
		var files = FileManager.SelectWindowsFiles(this, initialDirectory, SupportedPartFileTypes());
		if (files.Length == 0)
		{
			return;
		}
		string directory = Path.GetDirectoryName(files[0]);
		CurrentConfiguration.OpenFileDialogFolderPath = directory;
		wPFExplorerTree1.SetSelectedFilePath(directory);
		AddFiles(files.ToList());
	}

	private void method_10()
	{
		foreach (AddPartDataGrid item in observableCollection_0)
		{
			item.Quantity = method_11(item.FilePath);
		}
	}

	private int method_11(string string_3)
	{
		string pattern = "-([0-9])+ADET";
		Regex regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Singleline);
		Match match = regex.Match(string_3);
		string s = ((!match.Success) ? "1" : match.Groups[1].Value);
		int result = 1;
		int.TryParse(s, out result);
		return result;
	}

	private void btnAddStandardShape_Click(object sender, RoutedEventArgs e)
	{
		method_32();
	}

	private void cmiSetQtyAllParts_Click(object sender, RoutedEventArgs e)
	{
		if (FormClosed)
		{
			return;
		}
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
		if (FormClosed)
		{
			return;
		}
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

	private void dgvShapeDetails_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (FormClosed)
		{
			return;
		}
		Key key = e.Key;
		if (key == Key.Return)
		{
			if (dgvShapeDetails.IsFocused)
			{
				smethod_6(btnQuickNesting);
			}
			else
			{
				smethod_6(dgvShapeDetails);
			}
		}
	}

	private void dgvShapeDetails_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (FormClosed || dgvShapeDetails.SelectedIndex == -1)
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

	private void dgvShapeDetails_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (FormClosed)
		{
			return;
		}
		System.Windows.Controls.DataGrid dataGrid = sender as System.Windows.Controls.DataGrid;
		Point position = e.GetPosition(dataGrid);
		DataGridRow dataGridRow_0 = null;
		VisualTreeHelper.HitTest(dataGrid, null, (HitTestResult hitTestResult_0) =>
		{
			DataGridRow typedParent = WPFCommon.GetTypedParent<DataGridRow>(hitTestResult_0.VisualHit);
			if (typedParent != null)
			{
				dataGridRow_0 = typedParent;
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

	private void dgvShapeDetails_Loaded(object sender, RoutedEventArgs e)
	{
		System.Windows.Controls.DataGrid dataGrid = sender as System.Windows.Controls.DataGrid;
		DependencyObject dependencyObject = dataGrid;
		while (!(dependencyObject is System.Windows.Controls.Button))
		{
			dependencyObject = VisualTreeHelper.GetChild(dependencyObject, 0);
		}
		button_0 = dependencyObject as System.Windows.Controls.Button;
		button_0.Command = null;
		button_0.Click += smethod_2;
	}

	private static void smethod_2(object sender, RoutedEventArgs e)
	{
		System.Windows.Controls.Button button = sender as System.Windows.Controls.Button;
		DependencyObject dependencyObject = button;
		while (!(dependencyObject is System.Windows.Controls.DataGrid))
		{
			dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
		}
		System.Windows.Controls.DataGrid dataGrid = dependencyObject as System.Windows.Controls.DataGrid;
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

	private void method_12(object sender, DataGridRowEventArgs e)
	{
		e.Row.Header = (e.Row.GetIndex() + 1).ToString();
	}

	private void method_13(AddPartDataGrid addPartDataGrid_0)
	{
		if (ApplicationInfo.IsPipeCAM())
		{
			addPartDataGrid_0?.DrawingShapes.FirstOrDefault();
		}
	}

	private void method_14()
	{
		busyIndicator.DisplayAfter = TimeSpan.Zero;
		busyIndicator.IsBusy = true;
		busyIndicator.ProgressMessageTitle = string_2;
	}

	private void method_15()
	{
		try
		{
			List<CAMShapeTool> list = new List<CAMShapeTool>();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			List<NestingShape> list2 = new List<NestingShape>();
			int int_0 = 0;
			while (true)
			{
				if (int_0 < observableCollection_0.Count)
				{
					NestingShapeGroup nestingShapeGroup = lstNestingShapeGroup.First((NestingShapeGroup nestingShapeGroup_0) => object.Equals(nestingShapeGroup_0.Shapes[0].Data, observableCollection_0[int_0].FilePath));
					string text = nestingShapeGroup.Shapes[0].Data.ToString();
					string shapeName = observableCollection_0[int_0].ShapeName;
					if (File.Exists(text))
					{
						CAMShapeTool cAMShapeTool = nestingShapeGroup.Shapes[0].Clone() as CAMShapeTool;
						if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
						{
							break;
						}
						cAMShapeTool.Data = text;
						cAMShapeTool.ShapeName = shapeName;
						cAMShapeTool.DrawingFillColor = observableCollection_0[int_0].DrawingFillColor;
						cAMShapeTool.RotateShape(0.0 - cAMShapeTool.RotationAngle, cAMShapeTool.CenterOfGravityPoint);
						cAMShapeTool.Rotation = 1;
						list.Add(cAMShapeTool);
						int quantity = observableCollection_0[int_0].Quantity;
						dictionary[cAMShapeTool.Id] = quantity;
						list2.Add(new NestingShape
						{
							ShapeName = shapeName,
							ShapeFilePath = text,
							Quantity = quantity,
							Notes = observableCollection_0[int_0].Notes
						});
						int_0++;
						continue;
					}
					Common.ShowMessageRemoveInFuture("FILE_NOT_FOUND", "SELECT_SHAPE", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				IOrderedEnumerable<CAMShapeTool> orderedEnumerable = list.OrderByDescending((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingArea);
				LstCAMShapes.Clear();
				foreach (CAMShapeTool item in orderedEnumerable)
				{
					int num = dictionary[item.Id];
					CAMShapeTool cAMShapeTool2 = item;
					for (int num2 = 0; num2 < num; num2++)
					{
						CAMShapeTool cAMShapeTool3 = (CAMShapeTool)cAMShapeTool2.Clone();
						cAMShapeTool3.Id = cAMShapeTool2.Id;
						LstCAMShapes.Add(cAMShapeTool3);
					}
				}
				CurrentConfiguration.LastNestingShapes = list2;
				if (!string.IsNullOrEmpty(wPFExplorerTree1.FileExplorer.SelectedFilePath))
				{
					CurrentConfiguration.OpenFileDialogFolderPath = Path.GetDirectoryName(wPFExplorerTree1.FileExplorer.SelectedFilePath);
				}
				Configuration.Save(CurrentConfiguration);
				Configuration.ReadAndUpdateLastJobConfig();
				return;
			}
			Common.ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		catch (Exception)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void method_16(List<NestingShape> list_2)
	{
		string path = ApplicationExtensions.SheetStockHoldingDirectory();
		try
		{
			foreach (NestingShape item in list_2)
			{
				string text = Path.Combine(path, Path.GetFileName(item.ShapeFilePath));
				if (!File.Exists(text))
				{
					File.Copy(item.ShapeFilePath, text);
				}
				item.ShapeFilePath = text;
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_17()
	{
		try
		{
			List<CAMShapeTool> list = new List<CAMShapeTool>();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			List<NestingShape> list2 = new List<NestingShape>();
			RegistryUtil.GetPathRegistry();
			List<NestingShape> lastNestingShapes = CurrentConfiguration.LastNestingShapes;
			if (lastNestingShapes != null && lastNestingShapes.Count > 0)
			{
				list2 = lastNestingShapes;
			}
			int num = 0;
			while (true)
			{
				if (num < observableCollection_0.Count)
				{
					string string_0 = observableCollection_0[num].FilePath;
					string shapeName = observableCollection_0[num].ShapeName;
					if (File.Exists(string_0))
					{
						CAMShapeTool cAMShapeTool = observableCollection_0[num].DrawingShapes.First() as CAMShapeTool;
						if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
						{
							break;
						}
						cAMShapeTool.DrawingFillColor = observableCollection_0[num].DrawingFillColor;
						cAMShapeTool.Data = string_0;
						cAMShapeTool.ShapeName = shapeName;
						list.Add(cAMShapeTool);
						int quantity = observableCollection_0[num].Quantity;
						dictionary[cAMShapeTool.Id] = quantity;
						NestingShape nestingShape = list2.Find((NestingShape nestingShape_0) => nestingShape_0.ShapeFilePath == string_0);
						if (nestingShape == null)
						{
							list2.Add(new NestingShape
							{
								ShapeName = shapeName,
								ShapeFilePath = string_0,
								Quantity = quantity,
								Notes = observableCollection_0[num].Notes
							});
						}
						else
						{
							list2.Find((NestingShape nestingShape_0) => nestingShape_0.ShapeFilePath == string_0).Quantity += quantity;
						}
						num++;
						continue;
					}
					Common.ShowMessageRemoveInFuture("FILE_NOT_FOUND", "SELECT_SHAPE", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				IOrderedEnumerable<CAMShapeTool> orderedEnumerable = list.OrderByDescending((CAMShapeTool camshapeTool_0) => camshapeTool_0.CurrentLocation, new RectangleAreaComparer());
				LstCAMShapes.Clear();
				foreach (CAMShapeTool item in orderedEnumerable)
				{
					int num2 = dictionary[item.Id];
					for (int num3 = 0; num3 < num2; num3++)
					{
						CAMShapeTool cAMShapeTool2 = (CAMShapeTool)item.Clone();
						cAMShapeTool2.Id = item.Id;
						LstCAMShapes.Add(cAMShapeTool2);
					}
				}
				CurrentConfiguration.LastNestingShapes = list2;
				if (!string.IsNullOrEmpty(wPFExplorerTree1.FileExplorer.SelectedFilePath))
				{
					CurrentConfiguration.OpenFileDialogFolderPath = Path.GetDirectoryName(wPFExplorerTree1.FileExplorer.SelectedFilePath);
				}
				Configuration.Save(CurrentConfiguration);
				Configuration.ReadAndUpdateLastJobConfig();
				return;
			}
			Common.ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		catch (Exception)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private bool method_18(List<NestingShape> list_2)
	{
		method_51(list_2);
		if (!IsAddPart && list_2 != null && list_2.Count > 0 && Common.ShowMessage(CommonFunction.GetUIMessage("LoadPrevioiusNestedJob"), CommonFunction.GetUIMessage("Loading"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
		{
			method_52();
			method_33(list_2);
			return true;
		}
		return false;
	}

	private void method_19()
	{
		List<NestingShape> list_ = CurrentConfiguration.LastNestingShapes;
		btnOpenNestFile.Visibility = Visibility.Collapsed;
		wPFExplorerTree1.SetSelectedFilePath(Configuration.GetConfiguration().OpenFileDialogFolderPath);
		if (IsAddPart)
		{
			return;
		}
		btnOpenNestFile.Visibility = Visibility.Visible;
		if (smethod_9(list_) && !bool_5)
		{
			method_51(list_);
			if (Common.ShowMessage(this, CommonFunction.GetUIMessage("LoadPrevioiusNestingShapes"), CommonFunction.GetUIMessage("Loading"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
			{
				smethod_3(ref list_);
				method_33(list_);
			}
			else
			{
				wPFExplorerTree1.SetSelectedFilePath(Configuration.GetConfiguration().OpenFileDialogFolderPath);
			}
		}
	}

	private static void smethod_3(ref List<NestingShape> list_2)
	{
		string instanceBaseDirectoryPath = ApplicationExtensions.GetInstanceBaseDirectoryPath();
		if (string.IsNullOrEmpty(instanceBaseDirectoryPath))
		{
			return;
		}
		string value = instanceBaseDirectoryPath.Substring(instanceBaseDirectoryPath.LastIndexOf("\\") + 1);
		string tmpStandardPartDirectory = ApplicationExtensions.GetTmpStandardPartDirectory();
		List<int> list = new List<int>();
		foreach (NestingShape item in list_2)
		{
			if (item.ShapeFilePath.Contains("StandardPart") && !item.ShapeFilePath.Contains(value))
			{
				string text = Path.Combine(tmpStandardPartDirectory, Path.GetFileName(item.ShapeFilePath));
				File.Copy(item.ShapeFilePath, Path.Combine(tmpStandardPartDirectory, text), overwrite: true);
				item.ShapeFilePath = text;
				int result = -1;
				if (int.TryParse(Path.GetFileNameWithoutExtension(item.ShapeFilePath), out result))
				{
					list.Add(result);
				}
			}
		}
		if (list.Count > 0)
		{
			list.Sort();
			ApplicationExtensions.SetBaseIndex(list[list.Count - 1]);
		}
	}

	private List<CAMShapeTool> method_20(List<CloseShapeTool> list_2)
	{
		List<List<CloseShapeTool>> list = new List<List<CloseShapeTool>>();
		List<CloseShapeTool> list2 = list_2.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingBox.Area()).ToList();
		while (list2.Count > 0)
		{
			CloseShapeTool closeShapeTool = list2[0];
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			list3.Add(closeShapeTool);
			List<CloseShapeTool> list4 = list3;
			list2.RemoveAt(0);
			List<CloseShapeTool> list5 = new List<CloseShapeTool>();
			for (int num = 0; num < list2.Count; num++)
			{
				CloseShapeTool closeShapeTool2 = list2[num];
				if (!closeShapeTool.IsPointInside(closeShapeTool2.CloseShapeParam.Points[0]))
				{
					list5.Add(closeShapeTool2);
					continue;
				}
				list4.Add(closeShapeTool2);
				list2.RemoveAt(num);
				int num2;
				for (num2 = 0; num2 < list2.Count; num2++)
				{
					CloseShapeTool closeShapeTool3 = list2[num2];
					if (closeShapeTool2.IsPointInside(closeShapeTool3.CloseShapeParam.Points[0]))
					{
						list5.Add(closeShapeTool3);
					}
					else
					{
						list4.Add(closeShapeTool3);
					}
					list2.RemoveAt(num2);
					num2--;
				}
				num--;
			}
			list.Add(list4);
			list2 = list5;
		}
		List<CAMShapeTool> list6 = new List<CAMShapeTool>();
		foreach (List<CloseShapeTool> item in list)
		{
			CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(item.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList());
			if (cAMShapeTool != null)
			{
				if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
				{
					list6.Add(cAMShapeTool);
				}
				continue;
			}
			return new List<CAMShapeTool>();
		}
		return list6;
	}

	private List<CAMShapeTool> method_21(List<IDrawObject> list_2)
	{
		List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list_2, CurrentConfiguration.ToleranceValue, bool_0: false, bool_1: false);
		closedShape.RemoveAll((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => Utils.CalculatePerimeter(idrawObject_0)).EqualsInPrecision(0.0, 0.0001));
		if (closedShape.Count == 0)
		{
			return new List<CAMShapeTool>();
		}
		List<CloseShapeTool> openShapes = OpenShapeHelper.GetOpenShapes(list_2.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).ToList());
		List<CloseShapeTool> markingShapes = MarkingHelper.GetMarkingShapes(list_2.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking).ToList());
		closedShape.AddRange(openShapes);
		closedShape.AddRange(markingShapes);
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<CloseShapeTool> list2 = closedShape.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingArea).ToList();
		int num;
		for (num = 0; num < list2.Count; num++)
		{
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			CloseShapeTool closeShapeTool = list2[num];
			if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Circle && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.PolyLine)
			{
				list2.RemoveAt(num);
				num--;
			}
			else
			{
				list3.Add(closeShapeTool);
				for (int num2 = num + 1; num2 < list2.Count; num2++)
				{
					CloseShapeTool closeShapeTool2 = list2[num2];
					if (closeShapeTool.CurrentLocation.IntersectsWith(closeShapeTool2.CurrentLocation) && (closeShapeTool.BoundingBox.Contains(closeShapeTool2.BoundingBox) || closeShapeTool2.BoundingBox.Contains(closeShapeTool.BoundingBox) || closeShapeTool2.OperationMode.Mode != CommonEnums.eOperationMode.Cutting))
					{
						list3.Add(closeShapeTool2);
						list2.RemoveAt(num2);
						num2--;
					}
				}
				list2.RemoveAt(num);
				num--;
				if (list3.Count > 0)
				{
					List<CAMShapeTool> list4 = method_20(list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).ToList());
					if (list4.Count > 0)
					{
						foreach (CAMShapeTool item in list4.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingArea))
						{
							List<CloseShapeTool> list5 = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking).ToList();
							foreach (CloseShapeTool item2 in list5)
							{
								if (item.BoundingBox.Contains(item2.BoundingBox))
								{
									list3.Remove(item2);
									item.CAMShapeParam.MarkingShapes.Add(item2);
								}
							}
							List<CloseShapeTool> list6 = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).ToList();
							foreach (CloseShapeTool item3 in list6)
							{
								if (item.BoundingBox.Contains(item3.BoundingBox))
								{
									list3.Remove(item3);
									item.CAMShapeParam.OpenShapes.Add(item3);
								}
							}
							list.Add(item);
						}
						IEnumerable<CloseShapeTool> collection = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking);
						IEnumerable<CloseShapeTool> collection2 = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape);
						list.Last().CAMShapeParam.MarkingShapes.AddRange(collection);
						list.Last().CAMShapeParam.OpenShapes.AddRange(collection2);
					}
				}
			}
		}
		return list;
	}

	private List<CAMShapeTool> method_22(List<IDrawObject> list_2, out List<IDrawObject> list_3)
	{
		list_3 = new List<IDrawObject>();
		list_2.FilterShapes(out var list, out var list_4, out var list_5);
		CloseShapeHelperV7 closeShapeHelperV = new CloseShapeHelperV7();
		List<CloseShapeTool> closeShapes = closeShapeHelperV.GetCloseShapes(CurrentConfiguration.ToleranceValue, bool_0: false, bool_1: false, list);
		if (closeShapes.IsNullOrEmpty())
		{
			return new List<CAMShapeTool>();
		}
		closeShapes = method_60(closeShapes);
		if (closeShapes.IsNullOrEmpty())
		{
			return new List<CAMShapeTool>();
		}
		List<CloseShapeTool> list_6 = OpenShapeHelper.GetOpenCloseShapes(list_5);
		List<CloseShapeTool> list_7 = MarkingHelper.GetMarkingCloseShapes(list_4);
		closeShapes.AddRange(list_6);
		closeShapes.AddRange(list_7);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		List<CloseShapeTool> list3 = closeShapes.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingArea).ToList();
		int num;
		for (num = 0; num < list3.Count; num++)
		{
			CloseShapeTool closeShapeTool = list3[num];
			if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Circle && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.PolyLine && !closeShapeTool.CloseShapeParam.DrawingObjects[0].IsCloseShape)
			{
				list3.RemoveAt(num);
				num--;
			}
			else
			{
				List<CloseShapeTool> list4 = new List<CloseShapeTool>();
				list4.Add(closeShapeTool);
				List<CloseShapeTool> list5 = list4;
				for (int num2 = num + 1; num2 < list3.Count; num2++)
				{
					CloseShapeTool closeShapeTool2 = list3[num2];
					if (closeShapeTool.CurrentLocation.IntersectsWith(closeShapeTool2.CurrentLocation) && (closeShapeTool2.OperationMode.Mode != CommonEnums.eOperationMode.Cutting || closeShapeTool.BoundingBox.Contains(closeShapeTool2.BoundingBox) || closeShapeTool2.BoundingBox.Contains(closeShapeTool.BoundingBox)))
					{
						list5.Add(closeShapeTool2);
						list3.RemoveAt(num2);
						num2--;
					}
				}
				list3.RemoveAt(num);
				num--;
				if (!list5.IsNullOrEmpty())
				{
					list5.FilterShapes(out closeShapes, out list_7, out list_6);
					List<CAMShapeTool> list6 = method_23(closeShapes);
					if (list6.IsNullOrEmpty())
					{
						list_3.AddRange(closeShapes);
					}
					else
					{
						IOrderedEnumerable<CAMShapeTool> orderedEnumerable = list6.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingArea);
						foreach (CAMShapeTool item in orderedEnumerable)
						{
							RectangleF boundingBox = item.BoundingBox;
							for (int num3 = 0; num3 < list_7.Count; num3++)
							{
								CloseShapeTool closeShapeTool3 = list_7[num3];
								if (boundingBox.Contains(closeShapeTool3.BoundingBox))
								{
									list_7.RemoveAt(num3);
									num3--;
									item.CAMShapeParam.MarkingShapes.Add(closeShapeTool3);
								}
							}
							for (int num4 = 0; num4 < list_6.Count; num4++)
							{
								CloseShapeTool closeShapeTool4 = list_6[num4];
								if (boundingBox.Contains(closeShapeTool4.BoundingBox))
								{
									list_6.RemoveAt(num4);
									num4--;
									item.CAMShapeParam.OpenShapes.Add(closeShapeTool4);
								}
							}
							list2.Add(item);
						}
						if (!list_7.IsNullOrEmpty())
						{
							list2.Last().CAMShapeParam.MarkingShapes.AddRange(list_7);
						}
						if (!list_6.IsNullOrEmpty())
						{
							list2.Last().CAMShapeParam.OpenShapes.AddRange(list_6);
						}
					}
				}
			}
		}
		if (list_3.Count > 0)
		{
			return new List<CAMShapeTool>();
		}
		return list2;
	}

	private List<CAMShapeTool> method_23(List<CloseShapeTool> list_2)
	{
		if (list_2.IsNullOrEmpty())
		{
			return new List<CAMShapeTool>();
		}
		List<List<CloseShapeTool>> list = new List<List<CloseShapeTool>>();
		List<CloseShapeTool> list2 = list_2.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingBox.Area()).ToList();
		while (list2.Count > 0)
		{
			CloseShapeTool closeShapeTool = list2[0];
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			list3.Add(closeShapeTool);
			List<CloseShapeTool> list4 = list3;
			List<CloseShapeTool> list5 = new List<CloseShapeTool>();
			list2.RemoveAt(0);
			for (int num = 0; num < list2.Count; num++)
			{
				CloseShapeTool closeShapeTool2 = list2[num];
				if (!closeShapeTool.IsPointInside(closeShapeTool2.CloseShapeParam.Points[0]))
				{
					list5.Add(closeShapeTool2);
					continue;
				}
				list4.Add(closeShapeTool2);
				list2.RemoveAt(num);
				int num2;
				for (num2 = 0; num2 < list2.Count; num2++)
				{
					CloseShapeTool closeShapeTool3 = list2[num2];
					if (closeShapeTool2.IsPointInside(closeShapeTool3.CloseShapeParam.Points[0]))
					{
						list5.Add(closeShapeTool3);
					}
					else
					{
						list4.Add(closeShapeTool3);
					}
					list2.RemoveAt(num2);
					num2--;
				}
				num--;
			}
			list.Add(list4);
			list2 = list5;
		}
		List<CAMShapeTool> list6 = new List<CAMShapeTool>();
		foreach (List<CloseShapeTool> item in list)
		{
			CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(item.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList());
			if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
			{
				list6.Add(cAMShapeTool);
				continue;
			}
			return new List<CAMShapeTool>();
		}
		return list6;
	}

	private CAMShapeTool ReduceNodes(CAMShapeTool camshapeTool_0)
	{
		double num = CurrentConfiguration.ToleranceValue;
		double num2 = 0.1 * CommonConstants.MMScan;
		if (num > num2)
		{
			num = num2;
		}
		List<IDrawObject> list = smethod_4(camshapeTool_0.GetDrawingObjects());
		CAMShapeTool cAMShapeTool = new CAMShapeTool(list, num, bool_0: true);
		cAMShapeTool.Data = camshapeTool_0.Data;
		CAMShapeTool cAMShapeTool2 = cAMShapeTool;
		if (cAMShapeTool2 != null && cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null)
		{
			return cAMShapeTool2;
		}
		return camshapeTool_0;
	}

	private void method_24() => AddFiles(wPFExplorerTree1.FileExplorer.SelectedFilePaths);

	private void AddFiles(List<string> selectedFilePaths)
	{
		if (selectedFilePaths.IsNullOrEmpty())
		{
			return;
		}
		if (selectedFilePaths.Count > 1)
		{
			method_25(selectedFilePaths);
			return;
		}
		string string_0 = selectedFilePaths[0];
		bool flag = method_35(string_0);
		List<IDrawObject> list_0 = wPFExplorerTree1.GetDrawingObjects(string_0);
		if (list_0.IsNullOrEmpty())
		{
			if (flag)
			{
				Dispatcher.EnsureUIThreadSync(() =>
				{
					method_14();
				});
				Task.Factory.StartNew(() =>
				{
					method_27(string_0);
					if (!FormClosed)
					{
						Dispatcher.EnsureUIThreadSync(() =>
						{
							if (busyIndicator.IsBusy)
							{
								busyIndicator.IsBusy = false;
							}
						});
					}
				});
			}
			else
			{
				method_27(string_0);
				if (!IsEditShape)
				{
				}
			}
		}
		else if (flag)
		{
			Dispatcher.EnsureUIThreadSync(() =>
			{
				method_14();
			});
			Task.Factory.StartNew(() =>
			{
				method_28(string_0, list_0);
				if (!FormClosed)
				{
					Dispatcher.EnsureUIThreadSync(() =>
					{
						if (!FormClosed && busyIndicator.IsBusy)
						{
							busyIndicator.IsBusy = false;
						}
					});
				}
			}).ContinueWith((Task task_0) =>
			{
				Dispatcher.EnsureUIThreadSync(() =>
				{
					method_53();
				});
			});
		}
		else
		{
			method_28(string_0, list_0);
		}
	}

	private void method_25(List<string> list_2)
	{
		bool_0 = true;
		bool flag = false;
		foreach (string item in list_2)
		{
			if (method_35(item))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Dispatcher.EnsureUIThreadSync(() =>
			{
				method_14();
			});
			Task.Factory.StartNew(() =>
			{
				method_26(list_2, bool_9: true);
				if (!FormClosed)
				{
					Dispatcher.EnsureUIThreadSync(() =>
					{
						if (busyIndicator.IsBusy)
						{
							busyIndicator.IsBusy = false;
						}
					});
				}
			});
		}
		else
		{
			method_26(list_2, bool_9: true);
		}
	}

	private void method_26(List<string> list_2, bool bool_9)
	{
		foreach (string item in list_2)
		{
			method_27(item, bool_9);
			if (IsEditShape)
			{
				break;
			}
		}
	}

	private void method_27(string string_3, bool bool_9 = false)
	{
		if (!FormClosed && !method_36(string_3, bool_9))
		{
			CAMShapeTool camshapeTool_ = method_55(string_3, out var list_, bool_9: true);
			if (!FormClosed)
			{
				method_29(string_3, list_, camshapeTool_);
			}
		}
	}

	private void method_28(string string_3, List<IDrawObject> list_2, bool bool_9 = false)
	{
		if (!FormClosed && !method_36(string_3, bool_9))
		{
			CAMShapeToolOptions cAMShapeToolOptions = new CAMShapeToolOptions();
			CAMShapeTool camshapeTool_ = method_57(string_3, list_2, out var list_3, bool_9: true, cAMShapeToolOptions);
			if (cAMShapeToolOptions.IsSelfIntersectionFound)
			{
				camshapeTool_ = null;
			}
			if (!FormClosed)
			{
				method_29(string_3, list_3, camshapeTool_);
			}
		}
	}

	private void method_29(string string_3, List<IDrawObject> list_2, CAMShapeTool camshapeTool_0)
	{
		try
		{
			if (list_2.IsNullOrEmpty())
			{
				return;
			}
			PathOfFileToEdit = string_3;
			if (camshapeTool_0 != null && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer != null)
			{
				if (!(camshapeTool_0.BoundingBox.Width < CommonConstants.MMScan) && camshapeTool_0.BoundingBox.Height >= CommonConstants.MMScan)
				{
					if (method_41(camshapeTool_0) || method_49(camshapeTool_0.Data.ToString()))
					{
						method_30(camshapeTool_0);
					}
					return;
				}
				method_50();
				if (IsEditShape)
				{
					DxfToEditInCad = string_3;
				}
				return;
			}
			if (camshapeTool_0 != null)
			{
				List<CAMShapeTool> list = method_58(string_3, list_2);
				if (list.Count > 0)
				{
					List<CAMShapeTool> list2 = new List<CAMShapeTool>();
					foreach (CAMShapeTool item in list)
					{
						RectangleF boundingBox = item.BoundingBox;
						if (!(boundingBox.Height < CommonConstants.MMScan) && !(boundingBox.Width < CommonConstants.MMScan))
						{
							list2.Add(item);
						}
					}
					if (list2.IsNullOrEmpty())
					{
						method_50();
						if (IsEditShape)
						{
							DxfToEditInCad = string_3;
						}
					}
					else if (list2.Any(method_41) || method_49(list.First().Data.ToString()))
					{
						list.ForEach(method_30);
					}
					return;
				}
			}
			method_61();
			DxfToEditInCad = string_3;
		}
		catch (Exception)
		{
			if (Debugger.IsAttached)
			{
				Debugger.Break();
			}
		}
	}

	private void method_30(CAMShapeTool camshapeTool_0)
	{
		if (!FormClosed && method_37(camshapeTool_0, out var camshapeTool_1))
		{
			method_38(camshapeTool_0, camshapeTool_1, 1, null);
		}
	}

	private void method_31(string string_3, List<IDrawObject> list_2, CAMShapeTool camshapeTool_0)
	{
		PathOfFileToEdit = string_3;
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer == null)
		{
			List<CAMShapeTool> list = method_54(string_3, list_2);
			if (list.Count > 0)
			{
				list.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.BoundingBox.Height < CommonConstants.MMScan || cAMShapeTool.BoundingBox.Width < CommonConstants.MMScan);
				if (list.Count == 0)
				{
					method_50();
					if (IsEditShape)
					{
						DxfToEditInCad = string_3;
					}
				}
				else if (list.Any(method_41) || method_49(list.First().Data.ToString()))
				{
					list.ForEach(method_30);
				}
			}
			else
			{
				method_61();
				DxfToEditInCad = string_3;
			}
		}
		else if (!(camshapeTool_0.BoundingBox.Width < CommonConstants.MMScan) && camshapeTool_0.BoundingBox.Height >= CommonConstants.MMScan)
		{
			if (method_41(camshapeTool_0) || method_49(camshapeTool_0.Data.ToString()))
			{
				method_30(camshapeTool_0);
			}
		}
		else
		{
			method_50();
			if (IsEditShape)
			{
				DxfToEditInCad = string_3;
			}
		}
	}

	private void method_32()
	{
		try
		{
			StandardPartGallery standardPartGallery = new StandardPartGallery(StandardPartWindowMode.CAM);
			standardPartGallery.CurrentCanvas = _Canvas;
			standardPartGallery.ShowDialog();
			Activate();
			standardPartGallery._lstAddedShapes.ToList().ForEach(observableCollection_0.Add);
			standardPartGallery.DisposeResources();
			method_53();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_33(List<NestingShape> list_2)
	{
		bool flag = false;
		for (int i = 0; i < list_2.Count; i++)
		{
			string shapeFilePath = list_2[i].ShapeFilePath;
			if (!File.Exists(shapeFilePath))
			{
				list_2.RemoveAt(i);
				i--;
			}
			else if (flag = method_35(shapeFilePath))
			{
				break;
			}
		}
		if (flag)
		{
			Dispatcher.EnsureUIThreadSync(() =>
			{
				method_14();
			});
			Task.Factory.StartNew(() =>
			{
				foreach (NestingShape item in list_2)
				{
					method_34(item.ShapeFilePath, item.Quantity, item.Notes);
				}
				if (!FormClosed)
				{
					Dispatcher.EnsureUIThreadSync(() =>
					{
						if (busyIndicator.IsBusy)
						{
							busyIndicator.IsBusy = false;
						}
					});
				}
			});
			return;
		}
		foreach (NestingShape item2 in list_2)
		{
			method_34(item2.ShapeFilePath, item2.Quantity, item2.Notes);
		}
	}

	private void method_34(string string_3, int int_3, ExtraInfo extraInfo_0)
	{
		if (FormClosed)
		{
			return;
		}
		try
		{
			CAMShapeTool cAMShapeTool = method_56(string_3, out var _);
			if (!FormClosed && cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
			{
				CAMShapeTool camshapeTool_ = null;
				if (method_37(cAMShapeTool, out camshapeTool_))
				{
					method_38(cAMShapeTool, camshapeTool_, int_3, extraInfo_0);
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private bool method_35(string string_3)
	{
		FileInfo fileInfo = new FileInfo(string_3);
		return fileInfo.Length > 203776L;
	}

	private bool method_36(string string_3, bool bool_9)
	{
		try
		{
			if (observableCollection_0.ToList().Any((AddPartDataGrid addPartDataGrid_0) => addPartDataGrid_0.FilePath.Equals(string_3, StringComparison.InvariantCultureIgnoreCase)))
			{
				if (!bool_9)
				{
					Dispatcher.EnsureUIThreadSync(() =>
					{
						Common.ShowMessage(this, CommonFunction.GetUIMessage("File_Already_Added"), "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					});
				}
				return true;
			}
			return false;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return false;
		}
	}

	private bool method_37(CAMShapeTool camshapeTool_0, out CAMShapeTool camshapeTool_1)
	{
		double double_0 = 0.0;
		Dispatcher.EnsureUIThreadSync(() =>
		{
			double_0 = method_39();
		});
		camshapeTool_1 = new ShapeHelperExtended().OffsetCamShape(double_0, camshapeTool_0.Clone() as CAMShapeTool);
		if (camshapeTool_1 == null)
		{
			Dispatcher.EnsureUIThread(() =>
			{
				Common.ShowMessage(this, CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("Offset_Failure_Warning"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			});
			return false;
		}
		return true;
	}

	private void method_38(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, int int_3, ExtraInfo extraInfo_0)
	{
		if (!FormClosed)
		{
			camshapeTool_0.IsSelected = false;
			string text = camshapeTool_0.Data.ToString();
			SizeF size = camshapeTool_0.GetBoundingRectWOThreshold().Size;
			string empty = string.Empty;
			if (ApplicationInfo.IsPipeCAM())
			{
				empty = ((!(Path.GetExtension(text).ToLowerInvariant() == ".pipe".ToLowerInvariant())) ? "#000000" : camshapeTool_0.DrawingFillColor);
			}
			else
			{
				empty = method_40(text);
			}
			AddPartDataGrid addPartDataGrid_0 = new AddPartDataGrid
			{
				DrawingShapes = new List<IDrawObject> { camshapeTool_0 },
				ShapeName = Path.GetFileNameWithoutExtension(text),
				FilePath = text,
				Quantity = int_3,
				Height = size.Height.Round(2),
				Width = size.Width.Round(2),
				DrawingFillColor = empty,
				Notes = (extraInfo_0 ?? new ExtraInfo())
			};
			addPartDataGrid_0.OffsetDrawingShapes.Add(camshapeTool_1);
			camshapeTool_0.DrawingFillColor = addPartDataGrid_0.DrawingFillColor;
			camshapeTool_1.DrawingFillColor = addPartDataGrid_0.DrawingFillColor;
			method_13(addPartDataGrid_0);
			Dispatcher.EnsureUIThread(() =>
			{
				observableCollection_0.Add(addPartDataGrid_0);
			});
			Dispatcher.EnsureUIThread(() =>
			{
				method_53();
			});
		}
	}

	private double method_39()
	{
		return ((OptionDialog == null) ? CurrentConfiguration.CuttingOffset : OptionDialog.CuttingOffset) / 2.0;
	}

	private string method_40(string string_3)
	{
		if (list_1.Count == 0)
		{
			return ShapeHelper.CreateRandomColor();
		}
		IPartInfo partInfo = list_1.FirstOrDefault((IPartInfo ipartInfo_0) => string.Equals(ipartInfo_0.Data, string_3, StringComparison.InvariantCulture));
		if (partInfo == null)
		{
			return ShapeHelper.CreateRandomColor();
		}
		return partInfo.DrawingFillColor;
	}

	private bool method_41(CAMShapeTool camshapeTool_0)
	{
		return method_42(camshapeTool_0);
	}

	private bool method_42(CAMShapeTool camshapeTool_0)
	{
		if (!method_44(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
		{
			return false;
		}
		if (!method_43(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects))
		{
			return false;
		}
		if (!method_43(camshapeTool_0.CAMShapeParam.OpenShapes))
		{
			return false;
		}
		if (!method_43(camshapeTool_0.CAMShapeParam.MarkingShapes))
		{
			return false;
		}
		if (!method_45(camshapeTool_0.CAMShapeParam.CommonCutObjects))
		{
			return false;
		}
		return true;
	}

	private bool method_43(List<CloseShapeTool> list_2)
	{
		if (list_2.IsNullOrEmpty())
		{
			return true;
		}
		foreach (CloseShapeTool item in list_2)
		{
			if (!method_44(item))
			{
				return false;
			}
		}
		return true;
	}

	private bool method_44(CloseShapeTool closeShapeTool_0)
	{
		return method_45(closeShapeTool_0.CloseShapeParam.DrawingObjects);
	}

	private bool method_45(List<IDrawObject> list_2)
	{
		bool bool_0 = true;
		if (list_2.IsNullOrEmpty())
		{
			return bool_0;
		}
		Parallel.For(0, list_2.Count, (int int_0, ParallelLoopState parallelLoopState_0) =>
		{
			IDrawObject drawObject = list_2[int_0];
			if (drawObject != null && !method_46(drawObject))
			{
				bool_0 = false;
				parallelLoopState_0.Stop();
			}
		});
		return bool_0;
	}

	private bool method_46(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return method_47(idrawObject_0 as PolyLineTool);
		}
		return method_48(Math.Round(Utils.CalculatePerimeter(idrawObject_0), 4));
	}

	private bool method_47(PolyLineTool polyLineTool_0)
	{
		List<LineTool> list = PolylineHelper.DividePolyLineToLines(polyLineTool_0);
		if (list.IsNullOrEmpty())
		{
			return false;
		}
		foreach (LineTool item in list)
		{
			if (!method_48(Math.Round(Utils.CalculatePerimeter(item), 4)))
			{
				return false;
			}
		}
		return true;
	}

	private bool method_48(double double_0)
	{
		if (!(double_0 < 0.01 * CommonConstants.MMScan))
		{
			return true;
		}
		return false;
	}

	private bool method_49(string string_3)
	{
		bool bool_0 = false;
		Dispatcher.EnsureUIThreadSync(() =>
		{
			switch (Common.ShowMessage(this, CommonFunction.GetUIMessage("CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE"), CommonFunction.GetUIMessage("ERROR_IN_SHAPE"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation))
			{
			default:
				bool_0 = false;
				break;
			case System.Windows.Forms.DialogResult.Yes:
				DxfToEditInCad = string_3;
				IsEditShape = true;
				Hide();
				break;
			case System.Windows.Forms.DialogResult.No:
				bool_0 = true;
				break;
			}
		});
		return bool_0;
	}

	private void method_50()
	{
		try
		{
			Dispatcher.EnsureUIThread(() =>
			{
				DialogResult dialogResult = Common.ShowMessage(this, CommonFunction.GetUIMessage("CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE"), CommonFunction.GetUIMessage("ERROR_IN_SHAPE"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
				if (dialogResult == System.Windows.Forms.DialogResult.Yes)
				{
					IsEditShape = true;
					Hide();
				}
			});
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_51(List<NestingShape> list_2)
	{
		if (list_2.IsNullOrEmpty())
		{
			return;
		}
		list_2.Reverse();
		foreach (NestingShape item in list_2)
		{
			if (File.Exists(item.ShapeFilePath))
			{
				string directoryName = Path.GetDirectoryName(item.ShapeFilePath);
				wPFExplorerTree1.SetSelectedFilePath(directoryName);
				break;
			}
		}
	}

	private void method_52()
	{
		observableCollection_0.Clear();
	}

	private void method_53()
	{
		if (dgvShapeDetails.Items.Count > 0)
		{
			dgvShapeDetails.ScrollIntoView(dgvShapeDetails.Items.GetItemAt(dgvShapeDetails.Items.Count - 1));
			dgvShapeDetails.UpdateLayout();
		}
	}

	private List<CAMShapeTool> method_54(string string_3, List<IDrawObject> list_2)
	{
		List<CAMShapeTool> list = method_21(list_2);
		DXFImportExportExtended dXFImportExportExtended = new DXFImportExportExtended();
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_3);
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool camshapeTool_ = list[i];
			string string_4 = ApplicationExtensions.GetUniqueTmpStandardPartFileNameWithPrefix(fileNameWithoutExtension).Replace(CommonFunction.GetUIMessage("CCA_FILE_EXT"), CommonFunction.GetUIMessage("DXF_FILE_EXT"));
			bool flag = observableCollection_0.Any((AddPartDataGrid addPartDataGrid_0) => string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_4)));
			while (flag)
			{
				string_4 = ApplicationExtensions.GetUniqueTmpStandardPartFileNameWithPrefix(fileNameWithoutExtension).Replace(CommonFunction.GetUIMessage("CCA_FILE_EXT"), CommonFunction.GetUIMessage("DXF_FILE_EXT"));
				flag = observableCollection_0.Any((AddPartDataGrid addPartDataGrid_0) => string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_4)));
			}
			if (list.Count == 1)
			{
				string fileName = Path.GetFileName(string_3);
				string_4 = Path.Combine(Path.GetDirectoryName(string_4), fileName);
			}
			camshapeTool_ = ReduceNodes(camshapeTool_);
			List<IDrawObject> list2 = new List<IDrawObject>();
			list2.AddRange(camshapeTool_.GetDrawingObjects());
			dXFImportExportExtended.Save(list2, string_4);
			camshapeTool_.Data = string_4;
			list[i] = camshapeTool_;
		}
		return list;
	}

	private CAMShapeTool method_55(string string_3, out List<IDrawObject> list_2, bool bool_9 = false)
	{
		List<IDrawObject> list_3 = null;
		Dispatcher.EnsureUIThreadSync(() =>
		{
			list_3 = WPFStaticCanvas.OpenFile(string_3);
		});
		if (list_3 == null)
		{
			list_2 = list_3;
			return null;
		}
		list_3 = list_3.FilterIdrawObjectsForInsertTool();
		list_3.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension);
		list_3 = method_59(list_3);
		list_3 = CorrectContourCommand.CorrectShapesForCam(list_3);
		list_3 = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list_3, bool_0: false);
		list_2 = list_3;
		CAMShapeTool cAMShapeTool = new CAMShapeTool(list_3, bool_9);
		cAMShapeTool.Data = string_3;
		CAMShapeTool cAMShapeTool2 = cAMShapeTool;
		if (cAMShapeTool2 != null && cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null)
		{
			double toleranceValue = CurrentConfiguration.ToleranceValue;
			double num = 0.1 * CommonConstants.MMScan;
			if (toleranceValue > num)
			{
				CAMShapeTool cAMShapeTool3 = new CAMShapeTool(cAMShapeTool2.GetDrawingObjects(), num, bool_0: true);
				cAMShapeTool3.Data = cAMShapeTool2.Data;
				cAMShapeTool3.DrawingFillColor = cAMShapeTool2.DrawingFillColor;
				CAMShapeTool cAMShapeTool4 = cAMShapeTool3;
				if (cAMShapeTool4 == null || cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer == null)
				{
					list_3 = smethod_4(cAMShapeTool2.GetDrawingObjects());
					CAMShapeTool cAMShapeTool5 = new CAMShapeTool(list_3, toleranceValue, bool_9);
					cAMShapeTool5.Data = string_3;
					return cAMShapeTool5;
				}
			}
			return cAMShapeTool2;
		}
		return cAMShapeTool2;
	}

	private CAMShapeTool method_56(string string_3, out List<IDrawObject> list_2, bool bool_9 = false)
	{
		List<IDrawObject> list_3 = null;
		Dispatcher.EnsureUIThreadSync(() =>
		{
			list_3 = WPFStaticCanvas.OpenFile(string_3);
		});
		return method_57(string_3, list_3, out list_2, bool_9);
	}

	private CAMShapeTool method_57(string string_3, List<IDrawObject> list_2, out List<IDrawObject> list_3, bool bool_9 = false, CAMShapeToolOptions camshapeToolOptions_0 = null)
	{
		if (list_2.IsNullOrEmpty())
		{
			list_3 = list_2;
			return null;
		}
		list_2 = list_2.FilterIdrawObjectsForInsertTool();
		list_2 = list_2.ExcludeDrawingObjects(CommonEnums.eShape.MText, CommonEnums.eShape.Text, CommonEnums.eShape.Insert, CommonEnums.eShape.Dimension);
		list_2 = method_59(list_2);
		list_2 = ShapeHelper.ConvertSplinesToPolylines(list_2);
		list_2 = CorrectContourCommand.CorrectShapesForCam(list_2);
		list_2 = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list_2, bool_0: false);
		list_3 = list_2;
		CAMShapeTool cAMShapeTool = new CAMShapeTool(list_2, bool_9, camshapeToolOptions_0);
		cAMShapeTool.Data = string_3;
		CAMShapeTool cAMShapeTool2 = cAMShapeTool;
		if (cAMShapeTool2 != null && cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null)
		{
			List<IDrawObject> drawingObjects = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
			if (ShapeHelper.GetDirection(drawingObjects) == CommonEnums.eArc3PDirection.kCCW)
			{
				ShapeHelper.ReverseShapes(ref drawingObjects);
			}
		}
		return cAMShapeTool2;
	}

	private List<CAMShapeTool> method_58(string string_3, List<IDrawObject> list_2)
	{
		List<IDrawObject> list_3 = new List<IDrawObject>();
		List<CAMShapeTool> list = method_22(list_2, out list_3);
		DXFImportExportExtended dXFImportExportExtended = new DXFImportExportExtended();
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_3);
		string uIMessage = CommonFunction.GetUIMessage("CCA_FILE_EXT");
		string uIMessage2 = CommonFunction.GetUIMessage("DXF_FILE_EXT");
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool camshapeTool_ = list[i];
			string string_4 = ApplicationExtensions.GetUniqueTmpStandardPartFileNameWithPrefix(fileNameWithoutExtension).Replace(uIMessage, uIMessage2);
			bool flag = observableCollection_0.Any((AddPartDataGrid addPartDataGrid_0) => string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_4)));
			while (flag)
			{
				string_4 = ApplicationExtensions.GetUniqueTmpStandardPartFileNameWithPrefix(fileNameWithoutExtension).Replace(uIMessage, uIMessage2);
				flag = observableCollection_0.Any((AddPartDataGrid addPartDataGrid_0) => string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_4)));
			}
			if (list.Count == 1)
			{
				string fileName = Path.GetFileName(string_3);
				string_4 = Path.Combine(Path.GetDirectoryName(string_4), fileName);
			}
			camshapeTool_ = ReduceNodes(camshapeTool_);
			List<IDrawObject> drawingObjects = camshapeTool_.GetDrawingObjects();
			dXFImportExportExtended.Save(drawingObjects, string_4);
			camshapeTool_.Data = string_4;
			list[i] = camshapeTool_;
		}
		return list;
	}

	private List<IDrawObject> method_59(List<IDrawObject> list_2)
	{
		if (list_2.IsNullOrEmpty())
		{
			return list_2;
		}
		int count = list_2.Count;
		IDrawObject[] idrawObject_0 = new IDrawObject[count];
		Parallel.For(0, count, (int int_0) =>
		{
			IDrawObject drawObject = list_2[int_0];
			if (drawObject.ObjectType == CommonEnums.eShape.Point)
			{
				if (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Marking || drawObject.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)
				{
					idrawObject_0[int_0] = drawObject;
				}
			}
			else
			{
				double num = Math.Round(Utils.CalculatePerimeter(drawObject), 4);
				if (num != 0.0)
				{
					idrawObject_0[int_0] = drawObject;
				}
			}
		});
		return idrawObject_0.ToList();
	}

	private List<CloseShapeTool> method_60(List<CloseShapeTool> list_2)
	{
		list_2.RemoveAll((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => Utils.CalculatePerimeter(idrawObject_0)).EqualsInPrecision(0.0, 0.0001));
		if (list_2.IsNullOrEmpty())
		{
			return list_2;
		}
		_ = list_2.Count;
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		foreach (CloseShapeTool item in list_2)
		{
			List<IDrawObject> list_3 = item.CloseShapeParam.DrawingObjects;
			if (!list_3.IsNullOrEmpty())
			{
				int count = list_3.Count;
				double[] double_0 = new double[count];
				Parallel.For(0, count, (int int_0) =>
				{
					double_0[int_0] = Utils.CalculatePerimeter(list_3[int_0]);
				});
				double double_1 = double_0.Sum();
				if (!double_1.EqualsInPrecision(0.0, 0.0001))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private static List<IDrawObject> smethod_4(List<IDrawObject> list_2)
	{
		List<IDrawObject> list = null;
		list = ErrorDisplayCommand.CorrectObjectsForCloseshape(list_2, 0.001);
		if (list != null && list.Count > 0)
		{
			return list;
		}
		return list_2;
	}

	private static List<IDrawObject> smethod_5(List<IDrawObject> list_2)
	{
		List<IDrawObject> list_3 = null;
		Task task = new Task(() =>
		{
			PleaseWaitDialog pleaseWaitDialog = new PleaseWaitDialog
			{
				ShowInTaskbar = false
			};
			Task task2 = new Task(() =>
			{
				list_3 = ErrorDisplayCommand.CorrectObjectsForCloseshape(list_2, 0.001);
			});
			Stopwatch stopwatch = Stopwatch.StartNew();
			task2.Start();
			while (task2.Status != TaskStatus.RanToCompletion && stopwatch.Elapsed.Seconds < 5)
			{
			}
			task2.Wait();
			pleaseWaitDialog.Close();
		});
		task.Start();
		task.Wait();
		if (list_3 != null && list_3.Count > 0)
		{
			return list_3;
		}
		return list_2;
	}

	private void method_61()
	{
		Dispatcher.EnsureUIThread(() =>
		{
			if (FormClosed)
			{
				return;
			}
			try
			{
				FrmCAMShapeErrorDialog frmCAMShapeErrorDialog = new FrmCAMShapeErrorDialog();
				DialogHelper.ShowAvaloniaDialog(this, frmCAMShapeErrorDialog);
				if (frmCAMShapeErrorDialog.IsOkClicked)
				{
					IsEditShape = true;
					NestingType = CommonEnums.NestingAlgorithm.IsEditShape;
					Hide();
				}
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
			}
		});
	}

	private static void smethod_6(System.Windows.Controls.Control control_0)
	{
		if (control_0 != null)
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
	}

	public void SaveNestingJob(List<NestingShape> list_2, string string_3)
	{
		string path = ApplicationExtensions.NestedJobsDirectory();
		string uIMessage = CommonFunction.GetUIMessage("CCN_FILE_EXT");
		if (!string_3.ToLowerInvariant().EndsWith(uIMessage.ToLowerInvariant()))
		{
			string_3 += uIMessage;
		}
		while (string_3.StartsWith("\\"))
		{
			string_3 = string_3.Remove(0, 1);
		}
		string path2 = Path.Combine(path, string_3);
		Directory.CreateDirectory(Path.GetDirectoryName(path2));
		if (File.Exists(path2))
		{
			File.Delete(path2);
		}
		SerializationHelper.ProtoSerialize(list_2, path2);
	}

	public List<NestingShape> ReadNestingJob(string string_3)
	{
		List<NestingShape> result = new List<NestingShape>();
		string path = ApplicationExtensions.NestedJobsDirectory();
		string uIMessage = CommonFunction.GetUIMessage("CCN_FILE_EXT");
		if (!string_3.ToLowerInvariant().EndsWith(uIMessage.ToLowerInvariant()))
		{
			string_3 += uIMessage;
		}
		string path2 = Path.Combine(path, string_3);
		if (!File.Exists(path2))
		{
			return result;
		}
		return SerializationHelper.ProtoDeserialize<List<NestingShape>>(path2);
	}

	private static string smethod_7()
	{
		return UcExplorerTree.GetFilesPathSorted(ApplicationExtensions.NestedJobsDirectory(), new string[1] { "LastNestedJob" + CommonFunction.GetUIMessage("CCN_FILE_EXT") }).FirstOrDefault();
	}

	private static string smethod_8(string string_3)
	{
		Configuration configuration = Configuration.GetConfiguration();
		if (Path.HasExtension(string_3))
		{
			string text = Path.GetDirectoryName(string_3).Replace(ApplicationExtensions.NestedJobsDirectory(), string.Empty);
			while (text.StartsWith("\\"))
			{
				text = text.Remove(0, 1);
			}
			string_1 = Path.GetFileName(string_3);
			return Path.Combine(text, string_1);
		}
		string text2 = string_3.Replace(ApplicationExtensions.NestedJobsDirectory(), string.Empty);
		string_1 = Path.GetFileName(string_1);
		if (!Path.HasExtension(string_1))
		{
			string_1 = Path.GetFileName(ApplicationExtensions.GetNestedJobsFileName(configuration.ExportDirectoryPath));
		}
		return text2 + "\\" + string_1;
	}

	private static bool smethod_9(List<NestingShape> list_2)
	{
		if (list_2 != null && list_2.Any())
		{
			return list_2.All((NestingShape nestingShape_0) => File.Exists(nestingShape_0.ShapeFilePath));
		}
		return false;
	}

	private static bool smethod_10(object object_0, Action action_0)
	{
		if (Monitor.TryEnter(object_0))
		{
			action_0?.Invoke();
			Monitor.Exit(object_0);
			return true;
		}
		return false;
	}

	private void method_62()
	{
		if (!IsEditShape)
		{
			_Canvas = null;
			OptionDialog = null;
			if (wPFExplorerTree1 != null)
			{
				wPFExplorerTree1.FileExplorer.OnFileDoubleClick -= method_5;
				wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected -= method_6;
				UcDesktopFolderBrowser ucDesktopFolderBrowser = wPFExplorerTree1;
				ucDesktopFolderBrowser.SelectedItemChanged = (UcDesktopFolderBrowser.delSelectedItemChanged)Delegate.Remove(ucDesktopFolderBrowser.SelectedItemChanged, new UcDesktopFolderBrowser.delSelectedItemChanged(method_4));
				wPFExplorerTree1.Dispose();
				wPFExplorerTree1 = null;
			}
			if (button_0 != null)
			{
				button_0.Click -= smethod_2;
			}
			if (dgvShapeDetails != null)
			{
				dgvShapeDetails.KeyDown -= dgvShapeDetails_KeyDown;
				dgvShapeDetails.PreviewKeyDown -= dgvShapeDetails_PreviewKeyDown;
				dgvShapeDetails.MouseRightButtonDown -= dgvShapeDetails_PreviewMouseRightButtonDown;
				dgvShapeDetails.Loaded -= dgvShapeDetails_Loaded;
				dgvShapeDetails.ItemsSource = null;
				dgvShapeDetails = null;
			}
			if (busyIndicator != null)
			{
				busyIndicator.Dispose();
				busyIndicator = null;
			}
			grdMain.Children.Clear();
		}
	}

	public void Dispose()
	{
		Dispatcher.EnsureUIThreadSync(() =>
		{
			DisposeOnUIThread();
		});
	}

	public void DisposeOnUIThread()
	{
		IsEditShape = false;
		method_62();
		if (observableCollection_0 != null)
		{
			foreach (AddPartDataGrid item in observableCollection_0)
			{
				item?.Dispose();
			}
		}
		observableCollection_0 = null;
		list_0 = null;
		LstCAMShapes = null;
		list_1 = null;
	}

	private void btnOpenNestFile_Click(object sender, RoutedEventArgs e)
	{
		bool_3 = false;
		bool_4 = false;
		bool_5 = false;
		NestingType = CommonEnums.NestingAlgorithm.OpenNestFile;
		Close();
	}

	[CompilerGenerated]
	private static double smethod_11(AddPartDataGrid addPartDataGrid_0)
	{
		return addPartDataGrid_0.Width * addPartDataGrid_0.Height;
	}

	[CompilerGenerated]
	private void method_63(AddPartDataGrid addPartDataGrid_0)
	{
		observableCollection_0.Add(addPartDataGrid_0);
	}

	[CompilerGenerated]
	private void method_64()
	{
		method_14();
	}

	[CompilerGenerated]
	private void method_65()
	{
		method_14();
	}

	[CompilerGenerated]
	private void method_66()
	{
		busyIndicator.IsBusy = false;
	}

	[CompilerGenerated]
	private static double smethod_12(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingArea;
	}

	[CompilerGenerated]
	private static RectangleF smethod_13(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation;
	}

	[CompilerGenerated]
	private static double smethod_14(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Area();
	}

	[CompilerGenerated]
	private static bool smethod_15(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_16(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects;
	}

	[CompilerGenerated]
	private static bool smethod_17(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => Utils.CalculatePerimeter(idrawObject_0)).EqualsInPrecision(0.0, 0.0001);
	}

	[CompilerGenerated]
	private static bool smethod_18(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static bool smethod_19(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static double smethod_20(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingArea;
	}

	[CompilerGenerated]
	private static bool smethod_21(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static double smethod_22(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingArea;
	}

	[CompilerGenerated]
	private static bool smethod_23(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_24(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static bool smethod_25(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_26(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static double smethod_27(IDrawObject idrawObject_0)
	{
		return Utils.CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static double smethod_28(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingArea;
	}

	[CompilerGenerated]
	private static double smethod_29(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingArea;
	}

	[CompilerGenerated]
	private static double smethod_30(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Area();
	}

	[CompilerGenerated]
	private static bool smethod_31(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_32(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects;
	}

	[CompilerGenerated]
	private void method_67()
	{
		method_14();
	}

	[CompilerGenerated]
	private void method_68()
	{
		method_14();
	}

	[CompilerGenerated]
	private void method_69(Task task_0)
	{
		Dispatcher.EnsureUIThreadSync(() =>
		{
			method_53();
		});
	}

	[CompilerGenerated]
	private void method_70()
	{
		method_53();
	}

	[CompilerGenerated]
	private void method_71()
	{
		method_14();
	}

	[CompilerGenerated]
	private static bool smethod_33(CAMShapeTool camshapeTool_0)
	{
		if (!(camshapeTool_0.BoundingBox.Height < CommonConstants.MMScan))
		{
			return camshapeTool_0.BoundingBox.Width < CommonConstants.MMScan;
		}
		return true;
	}

	[CompilerGenerated]
	private void method_72()
	{
		method_14();
	}

	[CompilerGenerated]
	private void method_73()
	{
		Common.ShowMessage(this, CommonFunction.GetUIMessage("File_Already_Added"), "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	[CompilerGenerated]
	private void method_74()
	{
		Common.ShowMessage(this, CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("Offset_Failure_Warning"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
	}

	[CompilerGenerated]
	private void method_75()
	{
		method_53();
	}

	[CompilerGenerated]
	private void method_76()
	{
		DialogResult dialogResult = Common.ShowMessage(this, CommonFunction.GetUIMessage("CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE"), CommonFunction.GetUIMessage("ERROR_IN_SHAPE"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
		if (dialogResult == System.Windows.Forms.DialogResult.Yes)
		{
			IsEditShape = true;
			Hide();
		}
	}

	[CompilerGenerated]
	private static bool smethod_34(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.Dimension;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_35(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => Utils.CalculatePerimeter(idrawObject_0)).EqualsInPrecision(0.0, 0.0001);
	}

	[CompilerGenerated]
	private static double smethod_36(IDrawObject idrawObject_0)
	{
		return Utils.CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private void method_77()
	{
		if (FormClosed)
		{
			return;
		}
		try
		{
			FrmCAMShapeErrorDialog frmCAMShapeErrorDialog = new FrmCAMShapeErrorDialog();
			DialogHelper.ShowAvaloniaDialog(this, frmCAMShapeErrorDialog);
			if (frmCAMShapeErrorDialog.IsOkClicked)
			{
				IsEditShape = true;
				NestingType = CommonEnums.NestingAlgorithm.IsEditShape;
				Hide();
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	[CompilerGenerated]
	private static bool smethod_37(NestingShape nestingShape_0)
	{
		return File.Exists(nestingShape_0.ShapeFilePath);
	}

	[CompilerGenerated]
	private void method_78()
	{
		DisposeOnUIThread();
	}
}
