using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using WpfControl = System.Windows.Controls.Control;
using WpfContextMenu = System.Windows.Controls.ContextMenuService;
using WpfPanel = System.Windows.Controls.Panel;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFCustomControlsLib.BusyIndicator.Implementation;
using SteelsCAM.CadCam.WPFCustomControlsLib.NumericTextBox;
using SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;
using SteelsCAM.CadCam.WPFCustomControlsLib.ToggleButton;
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;
using SteelsCAM.CommonResources.Properties;
using SteelsCAM.Data;
using SteelsCAM.Data.Providers;
using SteelsCAM.DrawingGeometry;
using Fluent;

namespace SteelsCAM.Desktop;

public partial class MainWindowV5 : RibbonWindow, IComponentConnector, INotifyPropertyChanged, IStyleConnector
{
	[CompilerGenerated]
	private sealed class Class96
	{
		public List<CAMShapeTool> list_0;

		public MainWindowV5 mainWindowV5_0;

		public WPFCamCanvas camCanvas;

		private static Action<CAMShapeTool> action_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
			cAMShapeTool.UpdateMeasurementsAndLocation();
			list_0.Add(cAMShapeTool);
		}

		public void method_1(object sender, EventArgs e)
		{
			if (sender == null)
			{
				return;
			}
			if (camCanvas.MCommandHelper.LastPartInfo is GroupedPartInfo groupedPartInfo)
			{
				groupedPartInfo.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
				WPFManualNesting.ClearAll();
				List<CAMShapeTool> list = sender as List<CAMShapeTool>;
				list.ForEach((CAMShapeTool camshapeTool_0) =>
				{
					camshapeTool_0.UpdateMeasurementsAndLocation();
				});
				mainWindowV5_0.method_45(groupedPartInfo, camCanvas, list);
			}
			else
			{
				WPFManualNesting.ClearAll();
			}
		}

		private static void smethod_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class97
	{
		public MainWindowV5 mainWindowV5_0;

		public WPFCamCanvas camCanvas;

		public void method_0(object sender, EventArgs e)
		{
			if (sender != null)
			{
				if (camCanvas.MCommandHelper.LastPartInfo is ConnectedPartInfo connectedPartInfo)
				{
					connectedPartInfo.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
					WPFManualNesting.ClearAll();
					CAMShapeTool cAMShapeTool = (sender as List<CAMShapeTool>)[0];
					cAMShapeTool.UpdateMeasurementsAndLocation();
					mainWindowV5_0.method_46(connectedPartInfo, camCanvas, cAMShapeTool);
				}
				else
				{
					WPFManualNesting.ClearAll();
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class98
	{
		public MainWindowV5 mainWindowV5_0;

		public WPFCamCanvas camCanvas;

		public void method_0(object sender, EventArgs e)
		{
			if (sender != null)
			{
				if (camCanvas.MCommandHelper.LastPartInfo is CommonCutPartInfo commonCutPartInfo)
				{
					commonCutPartInfo.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
					WPFManualNesting.ClearAll();
					CAMShapeTool cAMShapeTool = (sender as List<CAMShapeTool>)[0];
					cAMShapeTool.UpdateMeasurementsAndLocation();
					mainWindowV5_0.method_47(commonCutPartInfo, camCanvas, cAMShapeTool);
				}
				else
				{
					WPFManualNesting.ClearAll();
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class99
	{
		public string string_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return string.Equals(camshapeTool_0.Data.ToString(), string_0, StringComparison.InvariantCulture);
		}
	}

	[CompilerGenerated]
	private sealed class Class100
	{
		public FrmOptionDialog frmOptionDialog_0;

		public Configuration configuration_0;

		public MainWindowV5 mainWindowV5_0;

		public void method_0(object sender, EventArgs e)
		{
			mainWindowV5_0.ucOptionDialog = frmOptionDialog_0.ucOptionDialog;
			mainWindowV5_0.method_100();
			frmOptionDialog_0.RemoveEventHandlers();
			if (configuration_0.MeasurementUnit != Configuration.GetConfiguration().MeasurementUnit)
			{
				mainWindowV5_0.method_189(configuration_0.MeasurementUnit);
			}
			mainWindowV5_0.camCanvas.IsAddPart = false;
			if (!mainWindowV5_0.camCanvas.FileName.Equals(mainWindowV5_0.camCanvas.GetUIMessage("DEFAULT_FILE_NAME")))
			{
				mainWindowV5_0.camCanvas.NewFile();
			}
			mainWindowV5_0.method_53(configuration_0);
			mainWindowV5_0.method_11();
		}
	}

	[CompilerGenerated]
	private sealed class Class101
	{
		public FrmPipeOptionDialog frmPipeOptionDialog_0;

		public Configuration configuration_0;

		public MainWindowV5 mainWindowV5_0;

		public void method_0(object sender, EventArgs e)
		{
			mainWindowV5_0.ucPipeOptionDialog_0 = frmPipeOptionDialog_0.ucPipesOptionDialog;
			mainWindowV5_0.method_100();
			frmPipeOptionDialog_0.RemoveEventHandlers();
			if (configuration_0.MeasurementUnit != Configuration.GetConfiguration().MeasurementUnit)
			{
				mainWindowV5_0.method_189(configuration_0.MeasurementUnit);
			}
			mainWindowV5_0.camCanvas.IsAddPart = false;
			if (!mainWindowV5_0.camCanvas.FileName.Equals(mainWindowV5_0.camCanvas.GetUIMessage("DEFAULT_FILE_NAME")))
			{
				mainWindowV5_0.camCanvas.NewFile();
			}
			mainWindowV5_0.method_53(configuration_0);
			mainWindowV5_0.method_11();
		}
	}

	[CompilerGenerated]
	private sealed class Class102
	{
		public SinglePartInfo singlePartInfo_0;

		public string string_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			if (camshapeTool_0.Data.ToString().Equals(string_0, StringComparison.InvariantCultureIgnoreCase))
			{
				camshapeTool_0.DrawingFillColor = singlePartInfo_0.DrawingFillColor;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class103
	{
		public MainWindowV5 mainWindowV5_0;

		public AddPart addPart_0;

		public void method_0()
		{
			if (ApplicationInfo.IsPipeCAM())
			{
				addPart_0.LstCAMShapes = NestingAlgorithmHelper.GetPipeNestingAlgorithmV6().StartNestingMain(addPart_0.lstNestingShapeGroup, addPart_0.LstCAMShapes, mainWindowV5_0.camCanvas, mainWindowV5_0.nestingTaskContext_0);
			}
			else
			{
				addPart_0.LstCAMShapes = NestingAlgorithmHelper.GetQuickNestingAlgorithmV6().StartNestingMain(addPart_0.lstNestingShapeGroup, addPart_0.LstCAMShapes, mainWindowV5_0.camCanvas, mainWindowV5_0.nestingTaskContext_0);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class104
	{
		public Class103 class103_0;

		public List<CAMShapeTool> shapes;

		public IPartInfo ipartInfo_0;

		public bool method_0(IPartInfo ipartInfo_1)
		{
			return ipartInfo_1.Data.Equals(shapes[0].Data.ToString(), StringComparison.InvariantCulture);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.DrawingFillColor = ipartInfo_0.DrawingFillColor;
		}
	}

	[CompilerGenerated]
	private sealed class Class105
	{
		public AddPart addPart_0;

		public MainWindowV5 mainWindowV5_0;

		public NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0;

		public void method_0()
		{
			mainWindowV5_0.method_60(addPart_0, nestingCompletedEventArgument_0.StopWatch.Elapsed, nestingCompletedEventArgument_0.IsOutOfSheet);
		}
	}

	[CompilerGenerated]
	private sealed class Class106
	{
		public string string_0;

		public void method_0()
		{
			Common.ShowMessage(string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class107
	{
		public List<string> list_0;

		public MainWindowV5 mainWindowV5_0;

		public void method_0()
		{
			mainWindowV5_0.pnlMultiSheet.Children.Clear();
			if (list_0.Count == 0)
			{
				Configuration configuration = Configuration.GetConfiguration();
				new System.Windows.Size(configuration.SheetWidth, configuration.SheetHeight);
				mainWindowV5_0.method_71();
				mainWindowV5_0.method_77(mainWindowV5_0.pnlMultiSheet.Children[0] as UcSheetInfo);
			}
			else
			{
				mainWindowV5_0.method_73(list_0.ToArray());
			}
			mainWindowV5_0.pnlMultiSheet.IsVisible = true;
		}
	}

	[CompilerGenerated]
	private sealed class Class108
	{
		public List<CAMShapeTool> list_0;

		public List<NestingShapeGroup> list_1;

		public TaskScheduler taskScheduler_0;

		public MainWindowV5 mainWindowV5_0;

		public void method_0(Task task_0)
		{
			if (list_0.Count == 0)
			{
				mainWindowV5_0.Dispatcher.EnsureUIThreadSync(() =>
				{
					mainWindowV5_0.ibusyIndicator_1.IsBusy = false;
					mainWindowV5_0.btnAutonestRemaningShape.IsEnabled = true;
				});
				return;
			}
			mainWindowV5_0.Dispatcher.EnsureUIThreadSync(() =>
			{
				mainWindowV5_0.method_326();
			});
			Stopwatch stopwatch = new Stopwatch();
			mainWindowV5_0.nestingTaskContext_0 = new NestingTaskContext(taskScheduler_0);
			mainWindowV5_0.nestingTaskContext_0.NestingProgressChanged += mainWindowV5_0.method_56;
			mainWindowV5_0.nestingTaskContext_0.NestingCompleted += mainWindowV5_0.method_64;
			mainWindowV5_0.nestingTaskContext_0.NestingErrorOccured += mainWindowV5_0.method_55;
			mainWindowV5_0.nestingTaskContext_0.NestingCompletedEventArg = new NestingTaskContext.NestingCompletedEventArgument(list_0, stopwatch);
			mainWindowV5_0.nestingTaskContext_0.OnResetProgressBar += () =>
			{
				mainWindowV5_0.Dispatcher.EnsureUIThreadSync(() =>
				{
					mainWindowV5_0.ibusyIndicator_1.Reset();
				});
			};
			mainWindowV5_0.camCanvas.isManualNesting = false;
			mainWindowV5_0.ibusyIndicator_1.OnCancel -= mainWindowV5_0.ibusyIndicator_1_OnCancel;
			mainWindowV5_0.ibusyIndicator_1.OnCancel += mainWindowV5_0.ibusyIndicator_1_OnCancel;
			stopwatch.Start();
			mainWindowV5_0.nestingTaskContext_0.StartNestingTask(() =>
			{
				NestingAlgorithmHelper.GetQuickNestingAlgorithmV6().StartNestingMain(list_1, list_0, mainWindowV5_0.camCanvas, mainWindowV5_0.nestingTaskContext_0);
			});
		}

		public void method_1()
		{
			foreach (IPartInfo item2 in mainWindowV5_0.camCanvas.PartsCollection)
			{
				if (!(item2 is SinglePartInfo))
				{
					continue;
				}
				SinglePartInfo singlePartInfo = item2 as SinglePartInfo;
				if (!singlePartInfo.Exclude && singlePartInfo.RemainingParts != 0)
				{
					CAMShapeTool cAMShapeTool = singlePartInfo.Part.Clone() as CAMShapeTool;
					cAMShapeTool.Data = singlePartInfo.Data;
					Configuration configurationSettings = mainWindowV5_0.camCanvas.ConfigurationSettings;
					double double_ = configurationSettings.SheetHeight - configurationSettings.SheetTopMargin - configurationSettings.SheetBottomMargin - configurationSettings.CuttingOffset;
					double double_2 = configurationSettings.SheetWidth - configurationSettings.SheetLeftMargin - configurationSettings.SheetRightMargin - configurationSettings.CuttingOffset;
					cAMShapeTool = NestingHelper.GetBestRotation(cAMShapeTool, double_2, double_);
					NestingShapeGroup item = new NestingShapeGroup(cAMShapeTool, singlePartInfo.RemainingParts);
					list_1.Add(item);
					for (int i = singlePartInfo.NestedParts; i < singlePartInfo.TotalParts; i++)
					{
						list_0.Add(cAMShapeTool);
					}
				}
			}
		}

		private void method_2()
		{
			mainWindowV5_0.ibusyIndicator_1.IsBusy = false;
			mainWindowV5_0.btnAutonestRemaningShape.IsEnabled = true;
		}

		private void method_3()
		{
			mainWindowV5_0.method_326();
		}

		private void method_4()
		{
			mainWindowV5_0.Dispatcher.EnsureUIThreadSync(() =>
			{
				mainWindowV5_0.ibusyIndicator_1.Reset();
			});
		}

		public void method_5()
		{
			NestingAlgorithmHelper.GetQuickNestingAlgorithmV6().StartNestingMain(list_1, list_0, mainWindowV5_0.camCanvas, mainWindowV5_0.nestingTaskContext_0);
		}

		private void method_6()
		{
			mainWindowV5_0.ibusyIndicator_1.Reset();
		}
	}

	[CompilerGenerated]
	private sealed class Class109
	{
		public List<string> list_0;

		public MainWindowV5 mainWindowV5_0;

		public void method_0()
		{
			mainWindowV5_0.pnlMultiSheet.Children.Clear();
			if (list_0.Count == 0)
			{
				Configuration configuration = Configuration.GetConfiguration();
				System.Windows.Size size_ = new System.Windows.Size(configuration.SheetWidth, configuration.SheetHeight);
				mainWindowV5_0.method_72(size_);
				mainWindowV5_0.method_77(mainWindowV5_0.pnlMultiSheet.Children[0] as UcSheetInfo);
			}
			else
			{
				mainWindowV5_0.method_73(list_0.ToArray());
				if (list_0.Count > 0)
				{
					mainWindowV5_0.pnlMultiSheet.IsVisible = true;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class110
	{
		public List<string> list_0;

		public MainWindowV5 mainWindowV5_0;

		public void method_0()
		{
			mainWindowV5_0.pnlMultiSheet.Children.Clear();
			if (list_0.Count == 0)
			{
				Configuration configuration = Configuration.GetConfiguration();
				System.Windows.Size size_ = new System.Windows.Size(configuration.SheetWidth, configuration.SheetHeight);
				mainWindowV5_0.method_72(size_);
				mainWindowV5_0.method_77(mainWindowV5_0.pnlMultiSheet.Children[0] as UcSheetInfo);
			}
			else
			{
				mainWindowV5_0.method_73(list_0.ToArray());
				if (list_0.Count > 0)
				{
					mainWindowV5_0.pnlMultiSheet.IsVisible = true;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class111
	{
		public Class110 class110_0;

		public IPartInfo ipartInfo_0;

		public bool method_0(KeyValuePair<SinglePartInfo, int> keyValuePair_0)
		{
			return keyValuePair_0.Key.Data.Equals(ipartInfo_0.Data, StringComparison.InvariantCultureIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class Class112
	{
		public Dictionary<SinglePartInfo, int> dictionary_0;

		public MainWindowV5 mainWindowV5_0;

		public NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0;

		public void method_0()
		{
			mainWindowV5_0.method_63(dictionary_0, nestingCompletedEventArgument_0);
			mainWindowV5_0.btnAutonestRemaningShape.IsEnabled = true;
		}
	}

	[CompilerGenerated]
	private sealed class Class113
	{
		public Dictionary<SinglePartInfo, int> dictionary_0;

		public MainWindowV5 mainWindowV5_0;

		public NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0;

		public void method_0()
		{
			mainWindowV5_0.method_63(dictionary_0, nestingCompletedEventArgument_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class114
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class115
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class116
	{
		public MainWindowV5 mainWindowV5_0;

		public List<CAMShapeTool> list_0;

		public List<NestingShapeGroup> list_1;

		public void method_0()
		{
			NestingAlgorithmHelper.GetQuickNestingAlgorithmV6().StartNestingMain(list_1, list_0, mainWindowV5_0.camCanvas, mainWindowV5_0.nestingTaskContext_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class117
	{
		public SinglePartInfo singlePartInfo_0;

		public string string_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			if (camshapeTool_0.Data.ToString().Equals(string_0, StringComparison.InvariantCultureIgnoreCase))
			{
				camshapeTool_0.DrawingFillColor = singlePartInfo_0.DrawingFillColor;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class120
	{
		public SharedResourceDictionary sharedResourceDictionary_0;

		public MainWindowV5 mainWindowV5_0;

		public void method_0()
		{
			mainWindowV5_0.method_143(mainWindowV5_0.Resources, sharedResourceDictionary_0, "MainWindow");
		}
	}

	[CompilerGenerated]
	private sealed class Class121
	{
		public string string_0;

		public bool method_0(string string_1)
		{
			return Path.GetFileNameWithoutExtension(string_1).Equals(string_0, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class Class122
	{
		public float float_0;

		public MainWindowV5 mainWindowV5_0;
	}

	[CompilerGenerated]
	private sealed class Class123
	{
		public Class122 class122_0;

		public List<IDrawObject> list_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			list_0.AddRange(FPSimplifyHelper.DouglasPeuckerSimplify(closeShapeTool_0.CloseShapeParam.DrawingObjects, class122_0.float_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class124
	{
		public List<string> list_0;

		public void method_0(string string_0)
		{
			CAMShapeTool cAMShapeTool = smethod_2(string_0);
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
			{
				list_0.Add(string_0);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class125
	{
		public IPartInfo ipartInfo_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			if (camshapeTool_0.Data != null)
			{
				return camshapeTool_0.Data.Equals(ipartInfo_0.Data);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class126
	{
		public ToolPath toolPath_0;
	}

	[CompilerGenerated]
	private sealed class Class127
	{
		public Class126 class126_0;

		public List<LeadPoint> list_0;

		public void method_0()
		{
			list_0.ForEach((LeadPoint leadPoint_0) =>
			{
				class126_0.toolPath_0.Remove(leadPoint_0);
			});
		}

		public void method_1(LeadPoint leadPoint_0)
		{
			class126_0.toolPath_0.Remove(leadPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class128
	{
		public FrmOptionDialog frmOptionDialog_0;

		public MainWindowV5 mainWindowV5_0;

		public void method_0(object sender, EventArgs e)
		{
			mainWindowV5_0.method_100();
			frmOptionDialog_0.RemoveEventHandlers();
		}
	}

	[CompilerGenerated]
	private sealed class Class129
	{
		public FrmOptionDialog frmOptionDialog_0;

		public CommonEnums.eMeasurementUnit eMeasurementUnit_0;

		public MainWindowV5 mainWindowV5_0;

		public void method_0(object sender, EventArgs e)
		{
			mainWindowV5_0.method_100();
			frmOptionDialog_0.RemoveEventHandlers();
			if (eMeasurementUnit_0 != Configuration.GetConfiguration().MeasurementUnit)
			{
				mainWindowV5_0.method_189(eMeasurementUnit_0);
			}
			if (!mainWindowV5_0.cadCanvas.ConfigurationSettings.SnapPointSettings.TemporaryTrackSnapPointEnable)
			{
				TemporaryTrackSnapPointHelper.ClearTemporaryTrackingPointsAndObjects(mainWindowV5_0.cadCanvas);
			}
			if (!mainWindowV5_0.cadCanvas.ConfigurationSettings.IsCrossHairLinesVisible)
			{
				TemporaryTrackSnapPointHelper.ClearCrossHairLines(mainWindowV5_0.cadCanvas);
			}
			else
			{
				TemporaryTrackSnapPointHelper.InitializeCursorCrossHairLines(mainWindowV5_0.cadCanvas);
			}
			if (mainWindowV5_0.ucDrawingInputControlBase_0 != null)
			{
				mainWindowV5_0.ucDrawingInputControlBase_0.SetLanguangeDictionary();
			}
			mainWindowV5_0.method_25();
			if (frmOptionDialog_0.ucOptionDialog.IsShowBevelSideChanged || frmOptionDialog_0.ucOptionDialog.IsShowBevelTopChanged || frmOptionDialog_0.ucOptionDialog.IsShowBevelBottomChanged)
			{
				mainWindowV5_0.camCanvas.ToolPath.UpdateToolPathDrawing();
				mainWindowV5_0.camCanvas.DataModel.ActiveLayer.IsDirty = true;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class130
	{
		public MainWindowV5 mainWindowV5_0;

		public string string_0;

		public void method_0()
		{
			mainWindowV5_0.drawingStatusBar.SetPopupStatus(string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class131
	{
		public Tuple<string, string> tuple_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.Id == tuple_0.Item1;
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.DrawingFillColor = tuple_0.Item2;
		}
	}

	[CompilerGenerated]
	private sealed class Class132
	{
		public MainWindowV5 mainWindowV5_0;

		public bool bool_0;

		private static Func<IPartInfo, string> func_0;

		private static Func<IPartInfo, string> func_1;

		public void method_0()
		{
			List<IPartInfo> list = null;
			list = ((!bool_0) ? mainWindowV5_0.camCanvas.PartsCollection.OrderByNaturalDescending((IPartInfo ipartInfo_0) => ipartInfo_0.Title).ToList() : mainWindowV5_0.camCanvas.PartsCollection.OrderByNatural((IPartInfo ipartInfo_0) => ipartInfo_0.Title).ToList());
			if (list != null && list.Count > 0)
			{
				mainWindowV5_0.camCanvas.PartsCollection.Clear();
				list.ForEach((IPartInfo ipartInfo_0) =>
				{
					mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
				});
			}
		}

		private static string smethod_0(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0.Title;
		}

		private static string smethod_1(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0.Title;
		}

		private void method_1(IPartInfo ipartInfo_0)
		{
			mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class133
	{
		public MainWindowV5 mainWindowV5_0;

		public bool bool_0;

		private static Func<Tuple<IPartInfo, double, double>, double> func_0;

		private static Func<Tuple<IPartInfo, double, double>, double> func_1;

		private static Func<Tuple<IPartInfo, double, double>, IPartInfo> func_2;

		private static Func<Tuple<IPartInfo, double, double>, double> func_3;

		private static Func<Tuple<IPartInfo, double, double>, double> func_4;

		private static Func<Tuple<IPartInfo, double, double>, IPartInfo> func_5;

		public void method_0()
		{
			List<Tuple<IPartInfo, double, double>> list = new List<Tuple<IPartInfo, double, double>>();
			List<IPartInfo> list2 = new List<IPartInfo>();
			for (int i = 0; i < mainWindowV5_0.camCanvas.PartsCollection.Count; i++)
			{
				IPartInfo partInfo = mainWindowV5_0.camCanvas.PartsCollection[i];
				if (partInfo != null)
				{
					if (partInfo.Part is CAMShapeTool { CAMShapeParam: not null } cAMShapeTool && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
					{
						list.Add(Tuple.Create(partInfo, cAMShapeTool.BoundingBox.Width, cAMShapeTool.BoundingBox.Height));
					}
					else
					{
						list2.Add(partInfo);
					}
				}
			}
			List<IPartInfo> list3 = new List<IPartInfo>();
			if (list != null && list.Count > 0)
			{
				list3 = ((!bool_0) ? (from tuple_0 in list
					orderby tuple_0.Item2 descending, tuple_0.Item3 descending
					select tuple_0.Item1).ToList() : (from tuple_0 in list
					orderby tuple_0.Item2, tuple_0.Item3
					select tuple_0.Item1).ToList());
			}
			if (list2 != null && list2.Count > 0)
			{
				list3.AddRange(list2);
			}
			if (list3 != null && list3.Count > 0)
			{
				mainWindowV5_0.camCanvas.PartsCollection.Clear();
				list3.ForEach((IPartInfo ipartInfo_0) =>
				{
					mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
				});
			}
		}

		private static double smethod_0(Tuple<IPartInfo, double, double> tuple_0)
		{
			return tuple_0.Item2;
		}

		private static double smethod_1(Tuple<IPartInfo, double, double> tuple_0)
		{
			return tuple_0.Item3;
		}

		private static IPartInfo smethod_2(Tuple<IPartInfo, double, double> tuple_0)
		{
			return tuple_0.Item1;
		}

		private static double smethod_3(Tuple<IPartInfo, double, double> tuple_0)
		{
			return tuple_0.Item2;
		}

		private static double smethod_4(Tuple<IPartInfo, double, double> tuple_0)
		{
			return tuple_0.Item3;
		}

		private static IPartInfo smethod_5(Tuple<IPartInfo, double, double> tuple_0)
		{
			return tuple_0.Item1;
		}

		private void method_1(IPartInfo ipartInfo_0)
		{
			mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class134
	{
		public MainWindowV5 mainWindowV5_0;

		public bool bool_0;

		private static Func<IPartInfo, bool> func_0;

		private static Func<IPartInfo, bool> func_1;

		private static Func<IPartInfo, int> func_2;

		private static Func<IPartInfo, int> func_3;

		public void method_0()
		{
			List<IPartInfo> list = null;
			List<IPartInfo> list2 = mainWindowV5_0.camCanvas.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is ConnectedPartInfo).ToList();
			List<IPartInfo> source = mainWindowV5_0.camCanvas.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is SinglePartInfo).ToList();
			list = ((!bool_0) ? source.OrderByDescending((IPartInfo ipartInfo_0) => ipartInfo_0.TotalParts).ToList() : source.OrderBy((IPartInfo ipartInfo_0) => ipartInfo_0.TotalParts).ToList());
			if (list == null || list.Count <= 0)
			{
				return;
			}
			mainWindowV5_0.camCanvas.PartsCollection.Clear();
			list.ForEach((IPartInfo ipartInfo_0) =>
			{
				mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
			});
			if (list2 != null && list2.Count > 0)
			{
				list2.ForEach((IPartInfo ipartInfo_0) =>
				{
					mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
				});
			}
		}

		private static bool smethod_0(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0 is ConnectedPartInfo;
		}

		private static bool smethod_1(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0 is SinglePartInfo;
		}

		private static int smethod_2(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0.TotalParts;
		}

		private static int smethod_3(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0.TotalParts;
		}

		private void method_1(IPartInfo ipartInfo_0)
		{
			mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
		}

		private void method_2(IPartInfo ipartInfo_0)
		{
			mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class135
	{
		public MainWindowV5 mainWindowV5_0;

		public bool bool_0;

		private static Func<IPartInfo, bool> func_0;

		private static Func<IPartInfo, bool> func_1;

		private static Func<IPartInfo, int> func_2;

		private static Func<IPartInfo, int> func_3;

		public void method_0()
		{
			List<IPartInfo> list = null;
			List<IPartInfo> list2 = mainWindowV5_0.camCanvas.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is ConnectedPartInfo).ToList();
			List<IPartInfo> source = mainWindowV5_0.camCanvas.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is SinglePartInfo).ToList();
			list = ((!bool_0) ? source.OrderByDescending((IPartInfo ipartInfo_0) => ipartInfo_0.RemainingParts).ToList() : source.OrderBy((IPartInfo ipartInfo_0) => ipartInfo_0.RemainingParts).ToList());
			if (list == null || list.Count <= 0)
			{
				return;
			}
			mainWindowV5_0.camCanvas.PartsCollection.Clear();
			list.ForEach((IPartInfo ipartInfo_0) =>
			{
				mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
			});
			if (list2 != null && list2.Count > 0)
			{
				list2.ForEach((IPartInfo ipartInfo_0) =>
				{
					mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
				});
			}
		}

		private static bool smethod_0(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0 is ConnectedPartInfo;
		}

		private static bool smethod_1(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0 is SinglePartInfo;
		}

		private static int smethod_2(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0.RemainingParts;
		}

		private static int smethod_3(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0.RemainingParts;
		}

		private void method_1(IPartInfo ipartInfo_0)
		{
			mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
		}

		private void method_2(IPartInfo ipartInfo_0)
		{
			mainWindowV5_0.camCanvas.PartsCollection.Add(ipartInfo_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class136
	{
		public List<CAMShapeTool> list_0;

		public List<NestingShapeGroup> list_1;

		public MainWindowV5 mainWindowV5_0;

		public void method_0()
		{
			NestingAlgorithmHelper.GetQuickNestingAlgorithmV6().StartNestingMain(list_1, list_0, mainWindowV5_0.camCanvas, mainWindowV5_0.nestingTaskContext_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class137
	{
		public Dictionary<SinglePartInfo, int> dictionary_0;

		public MainWindowV5 mainWindowV5_0;

		public NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0;

		public void method_0()
		{
			mainWindowV5_0.method_63(dictionary_0, nestingCompletedEventArgument_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class138
	{
		public double double_0;

		public void method_0(ImageTool imageTool_0)
		{
			imageTool_0.UpdateOpacity(double_0);
		}
	}

	private const double double_0 = 16.387064;

	private const double double_1 = 25.4;

	private const double double_2 = 0.05;

	private const double double_3 = 1.6;

	private List<UcSheetInfo> list_0;

	private bool bool_0;

	private IEnumerable<BasePopup> ienumerable_0;

	private IBusyIndicator ibusyIndicator_0;

	private IBusyIndicator ibusyIndicator_1;

	private PersistToggleButton persistToggleButton_0;

	public static readonly DependencyProperty RulerSizeProperty = DependencyProperty.Register("RulerSize", typeof(double), typeof(MainWindowV5));

	private AddPart addPart_0;

	private System.Windows.Forms.PropertyGrid propertyGrid_0 = new System.Windows.Forms.PropertyGrid();

	private readonly BackgroundWorker backgroundWorker_0 = new BackgroundWorker();

	private bool bool_1 = true;

	private NestingTaskContext nestingTaskContext_0;

	private List<string> list_1;

	private UcOptionDialog ucOptionDialog;

	private UcPipeOptionDialog ucPipeOptionDialog_0;

	private UcCursorImage ucCursorImage_0;

	private UcCursorImage ucCursorImage_1;

	private UcCursorToolTip ucCursorToolTip_0;

	private UcCursorToolTip ucCursorToolTip_1;

	private UcDrawingInputControlBase ucDrawingInputControlBase_0;

	private CommonEnums.DrawingInputControlLocation drawingInputControlLocation_0;

	private CommonEnums.eLanguare eLanguare_0 = Configuration.GetConfiguration().CurrentLanguage;

	private CommonEnums.eMeasurementUnit eMeasurementUnit_0 = Configuration.GetConfiguration().MeasurementUnit;

	private Dictionary<SinglePartInfo, int> dictionary_0;

	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	private string string_0;

	public static readonly DependencyProperty DistanceBwShapesProperty = DependencyProperty.Register("DistanceBwShapes", typeof(string), typeof(MainWindowV5), new UIPropertyMetadata("0"));

	public static readonly DependencyProperty LeftSheetMarginProperty = DependencyProperty.Register("LeftSheetMargin", typeof(string), typeof(MainWindowV5), new UIPropertyMetadata("0"));

	public static readonly DependencyProperty TopSheetMarginProperty = DependencyProperty.Register("TopSheetMargin", typeof(string), typeof(MainWindowV5), new UIPropertyMetadata("0"));

	public static readonly DependencyProperty RightSheetMarginProperty = DependencyProperty.Register("RightSheetMargin", typeof(string), typeof(MainWindowV5), new UIPropertyMetadata("0"));

	public static readonly DependencyProperty BottomSheetMarginProperty = DependencyProperty.Register("BottomSheetMargin", typeof(string), typeof(MainWindowV5), new UIPropertyMetadata("0"));

	public static readonly DependencyProperty CurrentAppModeProperty = DependencyProperty.Register(nameof(CurrentAppMode),
		typeof(CommonEnums.eApplicationMode), typeof(MainWindowV5),
		new PropertyMetadata(CommonEnums.eApplicationMode.CAD, (sender, _) =>
		{
			var window = (MainWindowV5)sender;
			window.method_0(nameof(IsPipeCamPanel));
			window.RefreshCamSheetActionCaptions();
			window.ResetBottomCoordinates();
			window.UpdateBottomZoom();
		}));

	private bool startupDrawingTipHandled;

	private int int_0;

	private Stack<double> stack_0 = new Stack<double>();

	private Stack<double> stack_1 = new Stack<double>();

	private Stack<double> stack_2 = new Stack<double>();

	private Stack<double> stack_3 = new Stack<double>();

	private bool bool_4;

	private bool bool_5;

	[CompilerGenerated]
	private IEnumerable<RibbonGroupsContainer> ienumerable_1;

	[CompilerGenerated]
	private IEnumerable<GalleryPanel> ienumerable_2;

	[CompilerGenerated]
	private IEnumerable<System.Windows.Controls.TextBox> ienumerable_3;

	[CompilerGenerated]
	private IEnumerable<RibbonTabControl> ienumerable_4;

	[CompilerGenerated]
	private UcSheetInfo ucSheetInfo_0;

	[CompilerGenerated]
	private double double_4;

	[CompilerGenerated]
	private static Action<string> action_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_1;

	[CompilerGenerated]
	private static Func<IPartInfo, bool> func_0;

	[CompilerGenerated]
	private static Func<SinglePartInfo, bool> func_1;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_0;

	[CompilerGenerated]
	private static Converter<IDrawObject, CAMShapeTool> converter_0;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_2;

	[CompilerGenerated]
	private static Action<IDrawObject> action_3;

	[CompilerGenerated]
	private static Func<RemnantTool, bool> func_2;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_3;

	[CompilerGenerated]
	private static Func<IPartInfo, bool> func_4;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_5;

	[CompilerGenerated]
	private static Func<IDrawObject, CAMShapeTool> func_6;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_7;

	[CompilerGenerated]
	private static Func<AddPartDataGrid, List<IDrawObject>> func_8;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_9;

	[CompilerGenerated]
	private static Func<IPartInfo, bool> func_10;

	[CompilerGenerated]
	private static Func<IPartInfo, bool> func_11;

	[CompilerGenerated]
	private static Func<Window, bool> func_12;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_13;

	[CompilerGenerated]
	private static Action<ImageTool> action_4;

	[CompilerGenerated]
	private static Action<ImageTool> action_5;

	public double RulerSize
	{
		get
		{
			return (double)GetValue(RulerSizeProperty);
		}
		set
		{
			SetValue(RulerSizeProperty, value);
		}
	}

	public string SheetInfoToopTip
	{
		get
		{
			return string_0;
		}
		set
		{
			string_0 = value;
			method_0("SheetInfoToopTip");
		}
	}

	private string camJobSummary = string.Empty;
	private bool camPartSpacingError;
	private bool camPartSpacingApplying;

	public string CamJobSummary
	{
		get => camJobSummary;
		private set
		{
			camJobSummary = value;
			method_0(nameof(CamJobSummary));
		}
	}

	public bool CamPartSpacingError
	{
		get => camPartSpacingError;
		private set
		{
			camPartSpacingError = value;
			method_0(nameof(CamPartSpacingError));
		}
	}

	public string CamPanelUnit => CommonConstants.CurrentMeasurementUnit == CommonEnums.eMeasurementUnit.INCH ? "in" : "mm";

	public bool IsPipeCamPanel => CurrentAppMode == CommonEnums.eApplicationMode.PipeCam;

	public string DistanceBwShapes
	{
		get
		{
			return GetValue(DistanceBwShapesProperty).ToString();
		}
		set
		{
			SetValue(DistanceBwShapesProperty, value);
			method_0(nameof(DistanceBwShapes));
			CamPartSpacingError = false;
		}
	}

	public string LeftSheetMargin
	{
		get
		{
			return GetValue(LeftSheetMarginProperty).ToString();
		}
		set
		{
			SetValue(LeftSheetMarginProperty, value);
		}
	}

	public string TopSheetMargin
	{
		get
		{
			return GetValue(TopSheetMarginProperty).ToString();
		}
		set
		{
			SetValue(TopSheetMarginProperty, value);
		}
	}

	public string RightSheetMargin
	{
		get
		{
			return GetValue(RightSheetMarginProperty).ToString();
		}
		set
		{
			SetValue(RightSheetMarginProperty, value);
		}
	}

	public string BottomSheetMargin
	{
		get
		{
			return GetValue(BottomSheetMarginProperty).ToString();
		}
		set
		{
			SetValue(BottomSheetMarginProperty, value);
		}
	}

	public CommonEnums.eApplicationMode CurrentAppMode
	{
		get
		{
			return (CommonEnums.eApplicationMode)GetValue(CurrentAppModeProperty);
		}
		set
		{
			SetValue(CurrentAppModeProperty, value);
		}
	}

	private SteelsCAM.CadCam.Command.ICommand CurrentCommand
	{
		get
		{
			if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
			{
				return cadCanvas.CurrentCommand;
			}
			return camCanvas.CurrentCommand;
		}
	}

	public IEnumerable<RibbonGroupsContainer> RibbonGroupsContainers
	{
		[CompilerGenerated]
		get
		{
			return ienumerable_1;
		}
		[CompilerGenerated]
		private set
		{
			ienumerable_1 = value;
		}
	}

	public IEnumerable<GalleryPanel> GalleryPanels
	{
		[CompilerGenerated]
		get
		{
			return ienumerable_2;
		}
		[CompilerGenerated]
		private set
		{
			ienumerable_2 = value;
		}
	}

	public IEnumerable<System.Windows.Controls.TextBox> MicroJointpopUpTextBoxes
	{
		[CompilerGenerated]
		get
		{
			return ienumerable_3;
		}
		[CompilerGenerated]
		set
		{
			ienumerable_3 = value;
		}
	}

	public IEnumerable<RibbonTabControl> RibbonTabControl
	{
		[CompilerGenerated]
		get
		{
			return ienumerable_4;
		}
		[CompilerGenerated]
		private set
		{
			ienumerable_4 = value;
		}
	}

	public UcSheetInfo SelectedPanel
	{
		[CompilerGenerated]
		get
		{
			return ucSheetInfo_0;
		}
		[CompilerGenerated]
		set
		{
			ucSheetInfo_0 = value;
			method_0(nameof(SelectedPanel));
			method_0(nameof(CanAddCamPart));
		}
	}

	private double _ExistingPartSpacing
	{
		[CompilerGenerated]
		get
		{
			return double_4;
		}
		[CompilerGenerated]
		set
		{
			double_4 = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	private void method_0([CallerMemberName] string string_1 = "")
	{
		if (propertyChangedEventHandler_0 != null)
		{
			propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_1));
		}
	}

	private void method_1(SteelsCAM.CadCam.Command.ICommand icommand_0)
	{
		method_190();
		method_197();
		method_292();
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.DataModel.ClearTemporaryLayer();
			cadCanvas.SetCommand(icommand_0);
			method_286(cadCanvas.CurrentCommand);
		}
		else
		{
			camCanvas.SetCommand(icommand_0);
		}
	}

	private void method_2(SteelsCAM.CadCam.Command.ICommand icommand_0, CommonEnums.eShape eShape_0)
	{
		method_190();
		method_197();
		method_292();
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.DataModel.ClearTemporaryLayer();
			cadCanvas.SetDrawingShape(eShape_0);
			cadCanvas.SetCommand(icommand_0);
			cadCanvas.CurrentCommand.Execute();
			method_286(cadCanvas.CurrentCommand);
		}
		else
		{
			camCanvas.SetDrawingShape(eShape_0);
			camCanvas.SetCommand(icommand_0);
		}
	}

	private void method_3()
	{
		btnNoneLeftMenu.IsChecked = true;
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			btnNoneCAD.IsChecked = true;
		}
		else
		{
			btnNoneCAM.IsChecked = true;
		}
		CloseCommandDrawers();
	}

	private readonly WPFCadCanvasDirect2D cadCanvasDx;
	private readonly WPFCamCanvasDirect2D camCanvasDx;

	public MainWindowV5()
	{
		method_8();
		InitializeComponent();
		cadCanvasDx = new WPFCadCanvasDirect2D { CurrentCanvas = cadCanvas };
		camCanvasDx = new WPFCamCanvasDirect2D { CurrentCanvas = camCanvas };
		cadCanvas.DirectXCanvas = cadCanvasDx;
		camCanvas.DirectXCanvas = camCanvasDx;
		hruler.DrawingCanvas = vruler.DrawingCanvas = cadCanvasDx;
		cadCanvasDxHost.Child = new WpfAvaloniaHost(cadCanvasDx);
		camCanvasDxHost.Child = new WpfAvaloniaHost(camCanvasDx);
		InitializeStatusBar();
		InitializeCamWorkspacePanel();
		InitializeResponsiveCommands();
		CloseLeftPopupAfterClick(LeftFileActions, qabtnSaveAs, qabtnPrint);
		CloseLeftPopupAfterClick(LeftMirrorCam, qabtnHMirror, qabtnVMirror);
		CloseLeftPopupAfterClick(LeftDimensions, qabtnSmartDimension, qabtnLinearDimension, qabtnHDimension,
			qabtnVDimension, qabtnAlignedDimension, qabtnAngularDimension, qabtnDiameterDimension);
		CloseLeftPopupAfterClick(LeftCutEdge, btnCutEdge, btnNotCutEdge);
		CamZoomControl.ZoomCanvas = camCanvas;
		pipeHost.PropertyMap.Remove(nameof(Background));
		ApplicationExtensions.BaseOwner = this;
		list_0 = new List<UcSheetInfo>();
		cadCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.eApplicationMode.CAD);
		UpdateThemeMenu();
		AppTheme.Changed += OnAppThemeChanged;
		Closed += (_, _) =>
		{
			AppTheme.Changed -= OnAppThemeChanged;
			pipeHost.Dispose();
		};
		method_24();
		method_26();
		method_27();
		method_29();
		cadCanvas.UpdateConfiguration();
		UpdateCanvasTheme();
		camCanvas.OnManualNestingPartRemoved += camCanvas_OnManualNestingPartRemoved;
		camCanvas.OnUpdateSheetPreview += method_80;
		ucBevelCuttingSequence.OnChangeCuttingSequence += method_4;
		method_7();
		method_144(cadCanvas.ConfigurationSettings.CurrentLanguage);
		method_259(camCanvas.ConfigurationSettings.SheetPosition);
		Configuration configuration = Configuration.GetConfiguration();
		string text = ApplicationExtensions.NestedJobsDirectory(camCanvas.ConfigurationSettings.ExportDirectoryPath);
		if (text != camCanvas.ConfigurationSettings.ExportDirectoryPath)
		{
			camCanvas.ConfigurationSettings.ExportDirectoryPath = text;
			Configuration.Save(camCanvas.ConfigurationSettings);
			Configuration.ReadAndUpdateLastJobConfig();
		}
		DataContext = this;
		cadCanvas.OnCanvasInvalidated += cadCanvas_OnCanvasInvalidated;
		cadCanvasDx.OnMeasurementChange += method_6;
		camCanvasDx.OnMeasurementChange += UpdateBottomZoom;
		cadCanvasDx.ViewportPanned += CadViewportPanned;
		SizeChanged += (_, args) => UpdateBottomPanelWidth(args.NewSize.Width);
		UpdateBottomPanelWidth(ActualWidth);
		InitializeBottomPanel();
		camCanvas.OnCanvasInvalidated += camCanvas_OnCanvasInvalidated;
		UpdateSimulationAvailability();
		method_5();
		camCanvas.CuttingSequence = new BevelCuttingSequence(new KeyValuePair<BevelCuttingType, string>(configuration.BevelSetting.BevelCuttingSequence[0], configuration.BevelSetting.BevelCuttingSequence[0].ToString()), new KeyValuePair<BevelCuttingType, string>(configuration.BevelSetting.BevelCuttingSequence[1], configuration.BevelSetting.BevelCuttingSequence[1].ToString()), new KeyValuePair<BevelCuttingType, string>(configuration.BevelSetting.BevelCuttingSequence[2], configuration.BevelSetting.BevelCuttingSequence[2].ToString()));
		btnCost.Visibility = Visibility.Collapsed;
	}

	private void method_4(List<BevelCuttingType> list_2)
	{
		camCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence = list_2;
		Configuration.Save(camCanvas.ConfigurationSettings);
		Configuration.ReadAndUpdateLastJobConfig();
	}

	private static readonly DependencyProperty IsCamBusyProperty = DependencyProperty.Register(
		nameof(IsCamBusy), typeof(bool), typeof(MainWindowV5),
		new PropertyMetadata(false, (owner, _) =>
		{
			var window = (MainWindowV5)owner;
			window.method_0(nameof(IsCamBusy));
			window.method_0(nameof(CanAddCamPart));
		}));

	public bool IsCamBusy => (bool)GetValue(IsCamBusyProperty);

	public bool CanAddCamPart => SelectedPanel != null && !IsCamBusy;

	private void method_5()
	{
		ibusyIndicator_0 = new BusyIndicatorManager(cadDxBusyIndicator);
		ibusyIndicator_1 = new BusyIndicatorManager(camDxBusyIndicator);
		var busy = new System.Windows.Data.MultiBinding
		{
			Converter = new SteelsCAM.CadCam.Converters.MultipleBoolConverter(),
			Mode = System.Windows.Data.BindingMode.OneWay
		};
		busy.Bindings.Add(new System.Windows.Data.Binding(nameof(camBusyIndicator.IsBusy)) { Source = camBusyIndicator });
		busy.Bindings.Add(new System.Windows.Data.Binding(nameof(camDxBusyIndicator.IsBusy)) { Source = camDxBusyIndicator });
		SetBinding(IsCamBusyProperty, busy);
		btnAddPart.SetBinding(IsEnabledProperty, new System.Windows.Data.Binding(nameof(CanAddCamPart)) { Source = this });
	}

	private void method_6()
	{
		UpdateBottomZoom();
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			RefreshCadRulers();
			return;
		}
		camCanvas.DoInvalidate();
		if (camCanvas.ViewPortSP.X <= 0.0)
		{
			CamVruler.ForceRulerReDraw();
			CamVruler.InvalidateVisual();
		}
		if (camCanvas.ViewPortSP.Y >= 0.0)
		{
			CamHruler.ForceRulerReDraw();
			CamHruler.InvalidateVisual();
		}
	}

	private void cadCanvas_OnCanvasInvalidated(object sender, EventArgs e)
	{
		cadCanvasDx.DoInvalidate();
	}

	private void camCanvas_OnCanvasInvalidated(object sender, EventArgs e)
	{
		if (Dispatcher.CheckAccess())
		{
			UpdateSimulationAvailability();
		}
		camCanvasDx.DoInvalidate();
	}

	private void UpdateSimulationAvailability()
	{
		btnSimulation.IsEnabled = camCanvas?.ToolPath?.Count > 1;
	}

	private void method_7()
	{
		foreach (QuickAccessMenuItem quickAccessItem in ribbonMain1.QuickAccessItems)
		{
			quickAccessItem.IsChecked = true;
		}
	}

	private void method_8()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		string[] array = commandLineArgs;
		foreach (string text in array)
		{
			if (text.Split("=".ToCharArray())[0].ToLower() != "/u")
			{
				continue;
			}
			string text2 = text.Split("=".ToCharArray())[1];
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.System);
			ProcessStartInfo startInfo = new ProcessStartInfo(folderPath + "\\msiexec.exe", "/x " + text2);
			Process.Start(startInfo);
			Close();
			try
			{
				if (Directory.Exists("MyGallery"))
				{
					Directory.Delete("MyGallery", recursive: true);
				}
			}
			catch
			{
			}
			System.Windows.Forms.Application.Exit();
			Environment.Exit(0);
		}
	}

	private CommonEnums.eApplicationMode method_9()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		string[] array = commandLineArgs;
		int num = 0;
		while (true)
		{
			if (num < array.Length)
			{
				string text = array[num];
				if (!string.IsNullOrEmpty(text) && text.ToString().ToUpperInvariant().Equals(CommonEnums.eApplicationMode.PipeCam.ToString().ToUpperInvariant()))
				{
					break;
				}
				num++;
				continue;
			}
			return CommonEnums.eApplicationMode.CAD;
		}
		return CommonEnums.eApplicationMode.PipeCam;
	}

	private void method_10()
	{
		propertyGrid_0.TabStop = true;
		propertyGrid_0.AllowDrop = true;
		propertyGrid_0.Enabled = true;
		propertyGrid_0.CausesValidation = false;
		propertyGrid_0.PropertyValueChanged += propertyGrid_0_PropertyValueChanged;
		propertyGrid_0.BackColor = System.Drawing.Color.FromArgb(204, 217, 234);
		propertyGrid_0.HelpBackColor = System.Drawing.Color.FromArgb(204, 217, 234);
	}

	private void propertyGrid_0_PropertyValueChanged(object sender, PropertyValueChangedEventArgs e)
	{
		propertyGrid_0.Refresh();
		if ((e.ChangedItem.Label == "Angle" || e.ChangedItem.Label == "Start Angle" || e.ChangedItem.Label == "End Angle") && !smethod_0(Convert.ToSingle(e.ChangedItem.Value)))
		{
			e.ChangedItem.PropertyDescriptor.SetValue(propertyGrid_0.SelectedObject, e.OldValue);
			Common.ShowMessage(this, CommonFunction.GetUIMessage(SteelsCAM.CommonResources.Properties.Resources.ANGLE_VALUE_MESSAGE), CommonFunction.GetUIMessage(SteelsCAM.CommonResources.Properties.Resources.ERROR), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if (e.ChangedItem.Label == "Sides" && !smethod_1((int)e.ChangedItem.Value))
		{
			e.ChangedItem.PropertyDescriptor.SetValue(propertyGrid_0.SelectedObject, e.OldValue);
			Common.ShowMessage(this, CommonFunction.GetUIMessage("SIDES_VALUE_MESSAGE"), CommonFunction.GetUIMessage(SteelsCAM.CommonResources.Properties.Resources.ERROR), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else
		{
			cadCanvas.DoInvalidate();
		}
		cadCanvas.Focus();
	}

	private static bool smethod_0(float float_0)
	{
		if (float_0 >= 0f)
		{
			return float_0 <= 360f;
		}
		return false;
	}

	private static bool smethod_1(int int_1)
	{
		if (int_1 >= 3)
		{
			return int_1 <= 360;
		}
		return false;
	}

	private string startupFilePath;

	public MainWindowV5(string string_1)
		: this()
	{
		startupFilePath = string_1;
	}

	private void MainWindow1_Loaded(object sender, RoutedEventArgs e)
	{
		Configuration configuration = Configuration.GetConfiguration();
		zoomControl.SetValue(ZoomControl.TranslateXProperty, zoomControl.TranslateX + 50.0);
		zoomControl.SetValue(ZoomControl.TranslateYProperty, zoomControl.TranslateY + zoomControl.ActualHeight - 50.0);
		zoomControl.CalculateScaleFactorOnMouseWheel = method_290;
		CamZoomControl.CalculateScaleFactorOnMouseWheel = method_290;
		method_100(bool_6: true);
		method_12(CommonEnums.eApplicationMode.CAD);
		TemporaryTrackSnapPointHelper.InitializeCursorCrossHairLines(cadCanvas);
		ucImageOpacity.HandleImageOpacitySliderValueChanged += method_302;
		ucImageOpacity.HandleApplyResetImageOpacityDelegate += method_303;
		cadCanvas.HandleMouseLeftButtonUpCallBack += method_301;
		method_304();
		cadCanvasDx.CustomMouseMove += method_13;
		cadCanvasDx.OpenCADContextMenu = OpenCADContextMenu;
		camCanvasDx.CustomMouseMove += method_13;
		camCanvasDx.OpenCADContextMenu = OpenCAMContextMenu;
		BevelOffset.CurrentCanvas = camCanvas;
		var applicationProperties = System.Windows.Application.Current.Properties;
		if (applicationProperties["ArbitraryArgName"] is string path)
		{
			applicationProperties.Remove("ArbitraryArgName");
			startupFilePath ??= path;
		}
	}

	private void OpenStartupFile(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		switch (Path.GetExtension(path).ToUpperInvariant())
		{
		case ".DXF":
			method_150(path);
			break;
		case ".CCA":
		case ".NEST":
			SheetInfo sheet = SheetHelper.LoadSheet(path);
			if (sheet?.ActiveLayer == null || sheet.InformerLayer == null || sheet.SheetSize.Width <= 0 || sheet.SheetSize.Height <= 0)
			{
				method_152(path);
				break;
			}
			method_316(CommonEnums.eApplicationMode.CAM);
			OpenNestingSheets(new List<SheetInfo> { sheet }, camCanvas.ConfigurationSettings.MaterialThicknessId, new List<SheetStockDetails>());
			UpdateDocumentTitle();
			method_17();
			break;
		}
	}

	private void method_11()
	{
		try
		{
			DataSet dataSet = new MaterialMaster().FetchByMaterialID(camCanvas.ConfigurationSettings.MaterialId);
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				return;
			}
			string string_ = Convert.ToString(dataSet.Tables[0].Rows[0]["MaterialName"]);
			DataSet dataSet2 = new MaterialThickness().FetchByMaterialThicknessID(camCanvas.ConfigurationSettings.MaterialThicknessId);
			if (dataSet2.Tables[0].Rows.Count == 0)
			{
				return;
			}
			string string_2 = dataSet2.Tables[0].Rows[0]["Thickness"].ToString();
			DataSet dataSet3 = new MaterialType().FetchByMaterialTypeID(camCanvas.ConfigurationSettings.MaterialTypeId);
			if (dataSet3.Tables[0].Rows.Count != 0)
			{
				string string_3 = Convert.ToString(dataSet3.Tables[0].Rows[0]["MaterialTypeName"]);
				DataSet dataSet4 = new MachineMaster().FetchByMachineID(camCanvas.ConfigurationSettings.MachineId);
				if (dataSet4.Tables[0].Rows.Count != 0)
				{
					string string_4 = dataSet4.Tables[0].Rows[0]["MachineType"].ToString();
					method_182(string_4, string_, string_3, string_2);
				}
			}
		}
		catch
		{
			CamJobSummary = string.Empty;
			SheetInfoToopTip = string.Empty;
		}
	}

	private void method_12(CommonEnums.eApplicationMode eApplicationMode_0)
	{
		switch (eApplicationMode_0)
		{
		case CommonEnums.eApplicationMode.CAD:
			cursorTooltipPopup.Child = ucCursorToolTip_0;
			cursorImagePopup.Child = ucCursorImage_0;
			break;
		case CommonEnums.eApplicationMode.CAM:
		case CommonEnums.eApplicationMode.PipeCam:
			cursorTooltipPopup.Child = ucCursorToolTip_1;
			cursorImagePopup.Child = ucCursorImage_1;
			break;
		case CommonEnums.eApplicationMode.PipeCad:
			break;
		}
	}

	private void method_13(object sender, EventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			Dispatcher.BeginInvoke((Action)(() =>
			{
				double double_3 = Math.Round(cadCanvasDx.CurrentCanvas.MousePoint.X, 3);
				double double_4 = Math.Round(cadCanvasDx.CurrentCanvas.MousePoint.Y, 3);
				method_14(double_3, double_4, cadCanvas.ConfigurationSettings.MeasurementUnit);
				if (hruler.Visibility == Visibility.Visible)
				{
					hruler.UpdateRuler();
				}
				if (vruler.Visibility == Visibility.Visible)
				{
					vruler.UpdateRuler();
				}
			}), DispatcherPriority.Input, null);
		}
		else
		{
			double double_ = Math.Round(camCanvasDx.MousePoint.X - camCanvasDx.SheetOriginPointOffset.X, 3);
			double double_2 = Math.Round(camCanvasDx.MousePoint.Y - camCanvasDx.SheetOriginPointOffset.Y, 3);
			method_14(double_, double_2, camCanvas.ConfigurationSettings.MeasurementUnit);
		}
	}

	private void CamVruler_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			return;
		}
		var snap = camCanvas.SnapPoint;
		var position = snap == null || snap.SnapPoint.IsEmpty ? e.GetPosition(camCanvas) : snap.SnapPoint.DrawingPoint;
		CamHruler.MouseTrackLine = CamHruler.ScaleMode == enumScaleMode.smCentimetres ? DipHelper.DipToCm(position.X) : DipHelper.DipToInch(position.X);
		CamVruler.MouseTrackLine = CamVruler.ScaleMode == enumScaleMode.smCentimetres ? DipHelper.DipToCm(position.Y) : DipHelper.DipToInch(position.Y);
		double x = Math.Round(camCanvas.MousePoint.X - camCanvas.OriginPoint.X, 3);
		double y = Math.Round(camCanvas.MousePoint.Y - camCanvas.OriginPoint.Y, 3);
		method_14(x, y, camCanvas.ConfigurationSettings.MeasurementUnit);
	}

	private void method_14(double double_5, double double_6, CommonEnums.eMeasurementUnit eMeasurementUnit_1)
	{
		drawingStatusBar.SetCoordinates(double_5.ToString("0.###", CultureInfo.CurrentUICulture), double_6.ToString("0.###", CultureInfo.CurrentUICulture), eMeasurementUnit_1 == CommonEnums.eMeasurementUnit.INCH ? "in" : "mm");
	}

	private void method_15(object sender, EventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvasDx.DoInvalidate();
			RefreshCadRulers();
			UpdateBottomZoom();
			return;
		}
		camCanvas.DoInvalidate();
		if (camCanvas.ViewPortSP.X <= 0.0)
		{
			CamVruler.ForceRulerReDraw();
			CamVruler.InvalidateVisual();
		}
		if (camCanvas.ViewPortSP.Y >= 0.0)
		{
			CamHruler.ForceRulerReDraw();
			CamHruler.InvalidateVisual();
		}
	}

	private void RefreshCadRulers()
	{
		if (hruler.Visibility != Visibility.Visible)
		{
			return;
		}
		hruler.ZoomFactor = vruler.ZoomFactor = cadCanvasDx.GetZoomValue();
		hruler.ForceRulerReDraw();
		vruler.ForceRulerReDraw();
		hruler.UpdateRuler();
		vruler.UpdateRuler();
	}

	private void method_16(object sender, EventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.DoInvalidate();
		}
		else
		{
			camCanvas.DoInvalidate();
		}
	}

	private void method_17()
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			if (cadCanvasDx.CanvasD2D.RenderTargetD2D != null)
			{
				cadCanvasDx.FitToWindow(cadCanvas.GetObjectsForFitToWindow());
				cadCanvasDx.DoInvalidate();
			}
		}
		else if (camCanvasDx.CanvasD2D.RenderTargetD2D != null)
		{
			camCanvasDx.FitToWindow(new SteelsCAM.DrawingGeometry.RectangleF(0.0, 0.0, camCanvas.Width, camCanvas.Height));
			camCanvasDx.DoInvalidate();
		}
	}

	private void stbtnFitToWindow_Click(object sender, RoutedEventArgs e)
	{
		method_17();
	}

	private void stbtnZoomWindow_Click(object sender, RoutedEventArgs e)
	{
		ZoomWindowCommand icommand_ = new ZoomWindowCommand();
		method_1(icommand_);
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.EnableMouseMove();
		}
	}

	private void method_18(object sender, RoutedEventArgs e)
	{
		zoomSlider.Value += Convert.ToDouble(FindResource("ZoomFactor"));
	}

	private void method_19(object sender, RoutedEventArgs e)
	{
		zoomSlider.Value -= Convert.ToDouble(FindResource("ZoomFactor"));
	}

	private void method_20(object sender, RoutedEventArgs e)
	{
		method_22(bool_6: true, e);
	}

	private void method_21(object sender, RoutedEventArgs e)
	{
		method_22(bool_6: false, e);
	}

	private void method_22(bool bool_6, RoutedEventArgs routedEventArgs_0)
	{
		Visibility visibility = ((!bool_6) ? Visibility.Collapsed : Visibility.Visible);
		if (hruler != null && vruler != null)
		{
			hruler.Visibility = visibility;
			vruler.Visibility = visibility;
		}
		if (CamHruler != null && CamVruler != null)
		{
			CamHruler.Visibility = visibility;
			CamVruler.Visibility = visibility;
			method_15(this, routedEventArgs_0);
		}
	}

	protected override void OnPreviewKeyDown(System.Windows.Input.KeyEventArgs e)
	{
		base.OnPreviewKeyDown(e);
		if ((camWorkspacePanelHost?.Child as System.Windows.Interop.IKeyboardInputSink)?.HasFocusWithin() == true)
		{
			return;
		}
		if (LeftCamAngle?.IsKeyboardFocusWithin == true)
		{
			if (e.Key == Key.Escape)
			{
				LeftRotateCam.IsDropDownOpen = false;
				LeftRotateCam.Focus();
				e.Handled = true;
			}
			return;
		}
		if (IsPipeWorkspaceSelected)
		{
			return;
		}
		if (e.Key == Key.Escape)
		{
			method_292();
			if (magnifier.Visibility == Visibility.Visible)
			{
				magnifier.Visibility = Visibility.Hidden;
				stbtnMagnifier.IsChecked = false;
				e.Handled = true;
			}
			if (spDynamicControl.Visibility == Visibility.Visible)
			{
				method_196();
			}
			method_3();
			if (cadCanvasDxHost.ContextMenu != null)
			{
				cadCanvasDxHost.ContextMenu.IsOpen = false;
				cadCanvasDxHost.ContextMenu = null;
			}
			if (camCanvasDxHost.ContextMenu != null)
			{
				camCanvasDxHost.ContextMenu.IsOpen = false;
				camCanvasDxHost.ContextMenu = null;
			}
		}
		else if (e.Key == Key.Z && Keyboard.Modifiers == ModifierKeys.Control)
		{
			method_164();
			e.Handled = true;
		}
		else if (e.Key == Key.Z)
		{
			if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
			{
				if (cadCanvas.CurrentCommand is ZoomCommand)
				{
					method_1(new SelectCommand());
				}
				else
				{
					method_1(new ZoomCommand(zoomControl));
				}
			}
			else if (camCanvas.CurrentCommand is ZoomCommand)
			{
				method_1(new SelectCommand());
			}
			else
			{
				method_1(new ZoomCommand(CamZoomControl));
			}
			e.Handled = true;
		}
		else if (e.Key == Key.U && Keyboard.Modifiers == ModifierKeys.Control)
		{
			method_164();
			e.Handled = true;
		}
		else if (e.Key == Key.Y && Keyboard.Modifiers == ModifierKeys.Control)
		{
			method_165();
			e.Handled = true;
		}
		else if (e.Key == Key.R && Keyboard.Modifiers == ModifierKeys.Control)
		{
			method_165();
			e.Handled = true;
		}
		else if (e.Key == Key.F4)
		{
			btnShapeProperty_Click(this, null);
		}
		else if (e.Key == Key.N && Keyboard.Modifiers == ModifierKeys.Control)
		{
			qabtnNew_Click(this, null);
		}
		else if (e.Key == Key.O && Keyboard.Modifiers == ModifierKeys.Control)
		{
			qabtnOpen_Click(this, null);
		}
		else if (e.Key == Key.P && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
		{
			qabtnPrint_Click(this, null);
		}
		else if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
		{
			qabtnSave_Click(this, null);
		}
		else if (e.Key == Key.S && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
		{
			qabtnSaveAs_Click(this, null);
		}
		else if (e.Key == Key.F1)
		{
			string helpFilePath = Common.GetHelpFilePath();
			if (!File.Exists(helpFilePath))
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("FILE_NOT_FOUND"));
				return;
			}
			Help.ShowHelp(null, helpFilePath);
		}
		if (e.Key == Key.Return)
		{
			e.Handled = false;
		}
		if (!e.Handled && CurrentAppMode == CommonEnums.eApplicationMode.CAD && ucDrawingInputControlBase_0 != null && method_23(e))
		{
			return;
		}
		if (!e.Handled)
		{
			if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
			{
				cadCanvas.OnKeyDownHandle(e);
				if (e.Key == Key.Escape || e.Key == Key.Delete || (e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.Control))
				{
					method_304();
				}
				method_286(cadCanvas.CurrentCommand);
			}
			else
			{
				camCanvas.OnKeyDownHandle(e);
			}
			if (e.Key == Key.Return)
			{
				e.Handled = true;
				CurrentCommand.CurrentCanvas.Focus();
			}
		}
		if (e.Key == Key.Prior && Keyboard.Modifiers == ModifierKeys.Control)
		{
			btnTestSimulation.Visibility = Visibility.Visible;
		}
		else if (e.Key == Key.Next && Keyboard.Modifiers == ModifierKeys.Control)
		{
			btnTestSimulation.Visibility = Visibility.Collapsed;
		}
	}

	private bool method_23(System.Windows.Input.KeyEventArgs keyEventArgs_0)
	{
		switch (keyEventArgs_0.Key)
		{
		default:
			return true;
		case Key.System:
			if (keyEventArgs_0.SystemKey == Key.F10)
			{
				return false;
			}
			return true;
		case Key.Return:
		case Key.Escape:
		case Key.F8:
		case Key.F9:
		case Key.LeftShift:
		case Key.RightShift:
			return false;
		}
	}

	protected override void OnPreviewKeyUp(System.Windows.Input.KeyEventArgs keyEventArgs_0)
	{
		base.OnPreviewKeyUp(keyEventArgs_0);
		if (!keyEventArgs_0.Handled)
		{
			if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
			{
				cadCanvas.OnKeyUpHandle(keyEventArgs_0);
			}
			else
			{
				camCanvas.OnKeyUpHandle(keyEventArgs_0);
			}
		}
	}

	private void method_24()
	{
		method_25();
		CamZoomControl.SetBinding(ZoomControl.RulerSizeProperty, new System.Windows.Data.Binding("RulerSize")
		{
			Source = this
		});
		hruler.ForceRulerReDraw();
		hruler.InvalidateVisual();
		vruler.ForceRulerReDraw();
		vruler.InvalidateVisual();
		zoomSlider.Value = zoomControl.Zoom * 100.0;
		CamHruler.ZoomCanvas = camCanvas;
		CamVruler.ZoomCanvas = camCanvas;
		CamHruler.ForceRulerReDraw();
		CamHruler.InvalidateVisual();
		CamVruler.ForceRulerReDraw();
		CamVruler.InvalidateVisual();
	}

	private void method_25()
	{
		CommonEnums.RulerStyle rulerStyle = cadCanvas.ConfigurationSettings.RulerStyle;
		RulerSize = method_28(rulerStyle);
		hruler.SetFontSize(rulerStyle);
		vruler.SetFontSize(rulerStyle);
		CamHruler.SetFontSize(rulerStyle);
		CamVruler.SetFontSize(rulerStyle);
	}

	private void method_26()
	{
		ucCursorImage_0 = new UcCursorImage(CommonEnums.eApplicationMode.CAD, cadCanvas)
		{
			Visibility = Visibility.Collapsed
		};
		ucCursorToolTip_0 = new UcCursorToolTip
		{
			Visibility = Visibility.Collapsed
		};
		if (cadCanvas.ShowCursorImage == null)
		{
			WPFCadCanvas wPFCadCanvas = cadCanvas;
			wPFCadCanvas.ShowCursorImage = (WPFCommonCanvas.DelegateShowCursorImage)Delegate.Combine(wPFCadCanvas.ShowCursorImage, new WPFCommonCanvas.DelegateShowCursorImage(method_260));
		}
		if (cadCanvas.HideCursorImage == null)
		{
			WPFCadCanvas wPFCadCanvas2 = cadCanvas;
			wPFCadCanvas2.HideCursorImage = (WPFCommonCanvas.DelegateHideCursorImage)Delegate.Combine(wPFCadCanvas2.HideCursorImage, new WPFCommonCanvas.DelegateHideCursorImage(method_264));
		}
		if (cadCanvas.SetCursorImage == null)
		{
			WPFCadCanvas wPFCadCanvas3 = cadCanvas;
			wPFCadCanvas3.SetCursorImage = (WPFCommonCanvas.DelegateSetCursorImage)Delegate.Combine(wPFCadCanvas3.SetCursorImage, new WPFCommonCanvas.DelegateSetCursorImage(method_267));
		}
		if (cadCanvas.ShowCursorToolTip == null)
		{
			WPFCadCanvas wPFCadCanvas4 = cadCanvas;
			wPFCadCanvas4.ShowCursorToolTip = (WPFCadCanvas.DelegateShowCursorToolTip)Delegate.Combine(wPFCadCanvas4.ShowCursorToolTip, new WPFCadCanvas.DelegateShowCursorToolTip(method_270));
		}
		if (cadCanvas.HideCursorToolTip == null)
		{
			WPFCadCanvas wPFCadCanvas5 = cadCanvas;
			wPFCadCanvas5.HideCursorToolTip = (WPFCommonCanvas.DelegateHideCursorToolTip)Delegate.Combine(wPFCadCanvas5.HideCursorToolTip, new WPFCommonCanvas.DelegateHideCursorToolTip(method_273));
		}
		ucCursorImage_1 = new UcCursorImage(CommonEnums.eApplicationMode.CAM, camCanvas)
		{
			Visibility = Visibility.Collapsed
		};
		ucCursorToolTip_1 = new UcCursorToolTip
		{
			Visibility = Visibility.Collapsed
		};
		if (camCanvas.ShowCursorImage == null)
		{
			WPFCamCanvas wPFCamCanvas = camCanvas;
			wPFCamCanvas.ShowCursorImage = (WPFCommonCanvas.DelegateShowCursorImage)Delegate.Combine(wPFCamCanvas.ShowCursorImage, new WPFCommonCanvas.DelegateShowCursorImage(method_261));
		}
		if (camCanvas.HideCursorImage == null)
		{
			WPFCamCanvas wPFCamCanvas2 = camCanvas;
			wPFCamCanvas2.HideCursorImage = (WPFCommonCanvas.DelegateHideCursorImage)Delegate.Combine(wPFCamCanvas2.HideCursorImage, new WPFCommonCanvas.DelegateHideCursorImage(method_265));
		}
		if (camCanvas.SetCursorImage == null)
		{
			WPFCamCanvas wPFCamCanvas3 = camCanvas;
			wPFCamCanvas3.SetCursorImage = (WPFCommonCanvas.DelegateSetCursorImage)Delegate.Combine(wPFCamCanvas3.SetCursorImage, new WPFCommonCanvas.DelegateSetCursorImage(method_268));
		}
	}

	private void method_27()
	{
		if (cadCanvas.SetDrawingInputControl == null)
		{
			WPFCadCanvas wPFCadCanvas = cadCanvas;
			wPFCadCanvas.SetDrawingInputControl = (WPFCommonCanvas.DelegateSetDrawingInputControl)Delegate.Combine(wPFCadCanvas.SetDrawingInputControl, new WPFCommonCanvas.DelegateSetDrawingInputControl(method_280));
		}
		if (cadCanvas.SetOtherInputControl == null)
		{
			WPFCadCanvas wPFCadCanvas2 = cadCanvas;
			wPFCadCanvas2.SetOtherInputControl = (WPFCommonCanvas.DelegateSetOtherInputControl)Delegate.Combine(wPFCadCanvas2.SetOtherInputControl, new WPFCommonCanvas.DelegateSetOtherInputControl(method_279));
		}
		if (cadCanvas.GetDrawingInputControl == null)
		{
			WPFCadCanvas wPFCadCanvas3 = cadCanvas;
			wPFCadCanvas3.GetDrawingInputControl = (WPFCommonCanvas.DelegateGetDrawingInputControl)Delegate.Combine(wPFCadCanvas3.GetDrawingInputControl, new WPFCommonCanvas.DelegateGetDrawingInputControl(method_282));
		}
		if (cadCanvas.ShowDrawingInputControl == null)
		{
			WPFCadCanvas wPFCadCanvas4 = cadCanvas;
			wPFCadCanvas4.ShowDrawingInputControl = (WPFCommonCanvas.DelegateShowDrawingInputControl)Delegate.Combine(wPFCadCanvas4.ShowDrawingInputControl, new WPFCommonCanvas.DelegateShowDrawingInputControl(method_284));
		}
		if (cadCanvas.HideDrawingInputControl == null)
		{
			WPFCadCanvas wPFCadCanvas5 = cadCanvas;
			wPFCadCanvas5.HideDrawingInputControl = (WPFCommonCanvas.DelegateHideDrawingInputControl)Delegate.Combine(wPFCadCanvas5.HideDrawingInputControl, new WPFCommonCanvas.DelegateHideDrawingInputControl(method_285));
		}
	}

	private double method_28(CommonEnums.RulerStyle rulerStyle_0)
	{
		return rulerStyle_0 switch
		{
			CommonEnums.RulerStyle.Thin => 30.0, 
			CommonEnums.RulerStyle.Thick => 50.0, 
			_ => 50.0, 
		};
	}

	private void method_29()
	{
		cadCanvas.SetCommand(new NoneCommand());
		cadCanvas.OperationStatus = UpdateStatusMessage;
		camCanvas.OperationStatus = UpdateStatusMessage;
		cadCanvas.MPropertyGrid = propertyGrid_0;
		ribbonMain1.ShowQuickAccessToolBarAboveRibbon = false;
		if (pnlMultiSheet.Children.Count == 0)
		{
			Configuration configuration = Configuration.GetConfiguration();
			System.Windows.Size size_ = new System.Windows.Size(configuration.SheetWidth, configuration.SheetHeight);
			UcSheetInfo ucSheetInfo = method_72(size_);
			ucSheetInfo.IsSelected = true;
			SelectedPanel = ucSheetInfo;
			method_77(ucSheetInfo);
		}
	}

	private void btnLine_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.Line, btnLine);
	}

	private void btnRectangle_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.Rectangle, btnRectangle);
	}

	private void btnCircle_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.Circle, btnCircle);
	}

	private void btnArc_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.Arc, btnArc);
	}

	private void btnArc2_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.Arc2, btnArc2);
	}

	private void btnArc3_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.Arc3, btnArc3);
	}

	private void btnPolygon_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.Polygon, btnPolygon);
	}

	private void method_30(object sender, RoutedEventArgs e)
	{
		method_2(new DrawCommand(), CommonEnums.eShape.PolyLine);
	}

	private void btnPoint_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.Point, btnPoint);
	}

	private void btnEllipse_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.Ellipse, btnEllipse);
	}

	private void method_31(object sender, RoutedEventArgs e)
	{
		method_2(new DrawCommand(), CommonEnums.eShape.EllipseUsingInputDialog);
	}

	private void btnOval_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.Oval, btnOval);
	}

	private void btnRadiusSlot_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.RadiusSlot, btnRadiusSlot);
	}

	private void method_32(CommonEnums.eShape eShape_0, PersistToggleButton persistToggleButton_1)
	{
		method_311(persistToggleButton_1);
		method_280(eShape_0, CommonEnums.eCommandType.Draw);
		method_2(new DrawCommand(ucDrawingInputControlBase_0), eShape_0);
		cadCanvas.SetCurrentCommandPostfixResourceKey(persistToggleButton_1.HeaderResourceKey);
	}

	private void qabtnSelectShape_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnSelectShape);
		method_1(new SelectCommand());
		cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnSelectShape.HeaderResourceKey);
	}

	private void qabtnCopyShape_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnCopyShape);
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			method_279(CommonEnums.eCommandType.Copy);
			method_1(new MoveCommand(CommonEnums.eCommandType.Copy, ucDrawingInputControlBase_0));
			cadCanvas.EnableMouseMove();
			cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnCopyShape.HeaderResourceKey);
		}
		else
		{
			MoveCommand moveCommand = new MoveCommand(CommonEnums.eCommandType.Copy);
			moveCommand.OnManualNestingPartCopied += method_87;
			method_1(moveCommand);
		}
	}

	private void qabtnDeleteShape_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnDeleteShape);
		method_1(new DeleteCommand(camCanvas_OnManualNestingPartRemoved));
		CurrentCommand.Execute();
		method_161();
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.EnableMouseMove();
			cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnDeleteShape.HeaderResourceKey);
			method_304();
		}
	}

	private void btnText_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnText);
		method_1(new TextCommand(TextCommand.TextToolsCommandType.TextTool));
		CurrentCommand.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnText.HeaderResourceKey);
	}

	private void method_33(object sender, RoutedEventArgs e)
	{
		method_1(new TextCommand(TextCommand.TextToolsCommandType.VectorTextTool));
		CurrentCommand.Execute();
	}

	private void btnTextVector_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnTextVector);
		method_1(new TextToVectorCommand());
		CurrentCommand.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnTextVector.HeaderResourceKey);
	}

	private void btnConvertToArcs_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnConvertToArcs);
		ConvertToArcsCommandV7 convertToArcsCommandV = new ConvertToArcsCommandV7(cadCanvas.ConfigurationSettings.ConvertToArcsTolerance, ibusyIndicator_0);
		method_1(convertToArcsCommandV);
		convertToArcsCommandV.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnConvertToArcs.HeaderResourceKey);
	}

	private void method_34()
	{
		cadBusyIndicator.Dispatcher.EnsureUIThread(() =>
		{
			cadBusyIndicator.IsBusy = false;
			cadBusyIndicator.ProgressPercentage = 0.0;
		});
	}

	private void method_35(object sender, RoutedEventArgs e)
	{
		method_1(new LineToArcCommand());
		CurrentCommand.Execute();
		method_161();
	}

	private void btnTrimExtended_Click(object sender, RoutedEventArgs e)
	{
		method_1(new TrimExtendCommand());
		camCanvas.SetCurrentOperationStatus(CommonEnums.eOperationStatus.TrimExtendStarted);
	}

	private void btnTrim_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnTrim);
		method_1(new TrimCommand());
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnTrim.HeaderResourceKey);
	}

	private void btnExtended_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnExtended);
		method_1(new ExtendCommand());
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnExtended.HeaderResourceKey);
	}

	private void method_36(object sender, RoutedEventArgs e)
	{
		method_1(new MeetLinesCommand());
		cadCanvas.SetCurrentOperationStatus(CommonEnums.eOperationStatus.MeetLinesStarted);
	}

	private void btnScale_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnScale);
		method_1(new ScaleCommand());
		CurrentCommand.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnScale.HeaderResourceKey);
	}

	private void btnChamferLines_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnChamferLines);
		method_1(new ChamferLinesCommand());
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnChamferLines.HeaderResourceKey);
	}

	private void btnStepLines_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnStepLines);
		method_1(new StepLinesCommand());
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnStepLines.HeaderResourceKey);
	}

	private void btnRoundCornerLines_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnRoundCornerLines);
		method_1(new RoundCornerCommand());
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnRoundCornerLines.HeaderResourceKey);
	}

	private void btnExplode_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnExplode);
		method_1(new ExplodeCommand());
		CurrentCommand.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnExplode.HeaderResourceKey);
	}

	private void btnJoin_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnJoin);
		method_1(new JoinCommand());
		CurrentCommand.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnJoin.HeaderResourceKey);
	}

	private void qabtnRotateWithAngleCAD_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnRotateWithAngleCAD);
		method_279(CommonEnums.eCommandType.Rotate);
		method_1(new RotateCadCommand(ucDrawingInputControlBase_0));
		CurrentCommand.Execute();
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.EnableMouseMove();
			cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnRotateWithAngleCAD.HeaderResourceKey);
		}
	}

	private void method_37(object sender, RoutedEventArgs e)
	{
		cadCanvas.SetCurrentOperationStatus(CommonEnums.eOperationStatus.OffsetStarted);
	}

	private void btnOffsetShape_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnOffsetShape);
		method_1(new OffsetCadCommand());
		cadCanvas.CurrentCommand.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnOffsetShape.HeaderResourceKey);
	}

	private void btnCheckShape_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnCheckShape);
		if (cadCanvas.DataModel.SelectedCount == 0)
		{
			Common.ShowMessage(this, CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			method_161();
		}
		else
		{
			method_38();
			cadCanvas.SetCurrentCommandPostfixResourceKey(btnCheckShape.HeaderResourceKey);
		}
	}

	private void btnCorrectContour_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnCorrectContour);
		CorrectContourCommand correctContourCommand = new CorrectContourCommand(ibusyIndicator_0);
		correctContourCommand.Tolerance = cadCanvas.ConfigurationSettings.ReduceNodesTolerance;
		CorrectContourCommand correctContourCommand2 = correctContourCommand;
		TaskScheduler taskScheduler_ = TaskScheduler.FromCurrentSynchronizationContext();
		method_326();
		nestingTaskContext_0 = new NestingTaskContext(taskScheduler_);
		nestingTaskContext_0.NestingProgressChanged += (double double_5, string string_1, string string_2) =>
		{
			if (!string.IsNullOrEmpty(string_1))
			{
				ibusyIndicator_0.SetMessage(string_1);
			}
			if (!string.IsNullOrEmpty(string_2))
			{
				ibusyIndicator_0.SetTitle(string_2);
			}
		};
		nestingTaskContext_0.NestingCompleted += (NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0) =>
		{
			cadBusyIndicator.Dispatcher.EnsureUIThread(() =>
			{
				ibusyIndicator_0.IsBusy = false;
			});
		};
		nestingTaskContext_0.NestingCancelled += () =>
		{
			ibusyIndicator_0.IsBusy = false;
			cadCanvas.EnableMouseMove();
			method_59(CommonFunction.GetUIMessage("OperationCancelled"));
		};
		nestingTaskContext_0.NestingErrorOccured += (Exception exception_0) =>
		{
			ibusyIndicator_0.IsBusy = false;
			cadCanvas.EnableMouseMove();
			method_59(CommonFunction.GetUIMessage("OperationCancelled"));
			if (exception_0 != null)
			{
				ExceptionHelper.LogError(exception_0);
			}
		};
		correctContourCommand2.CorrectContourTaskContext = nestingTaskContext_0;
		method_1(correctContourCommand2);
		if (!(cadCanvas.CurrentCommand is CorrectContourCommand))
		{
			return;
		}
		correctContourCommand2.CalculateContoursAndNodes();
		ReduceNodesInputParam reduceNodesInputParam = new ReduceNodesInputParam();
		reduceNodesInputParam.NodesCount = correctContourCommand2.NodesCount;
		reduceNodesInputParam.ContoursCount = correctContourCommand2.ContourCount;
		reduceNodesInputParam.Tolerance = correctContourCommand2.Tolerance;
		ReduceNodesInputParam object_ = reduceNodesInputParam;
		FrmPropertyGridDialog frmPropertyGridDialog = new FrmPropertyGridDialog(CommonEnums.PropertyGridUserControlType.ReduceNodes, object_, useApplyButton: true);
		if (!frmPropertyGridDialog.ShowModal(this))
		{
			CurrentCommand.CurrentCanvas.SetCommand(new SelectCommand());
			correctContourCommand2.ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
			return;
		}
		ReduceNodesInputParam reduceNodesInputParam2 = (ReduceNodesInputParam)frmPropertyGridDialog.GetModifiedData();
		if (reduceNodesInputParam2 == null)
		{
			CurrentCommand.CurrentCanvas.SetCommand(new SelectCommand());
			correctContourCommand2.ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
			return;
		}
		cadCanvas.ConfigurationSettings.ReduceNodesTolerance = reduceNodesInputParam2.Tolerance;
		Configuration.Save(cadCanvas.ConfigurationSettings);
		Configuration.ReadAndUpdateLastJobConfig();
		correctContourCommand2.Tolerance = reduceNodesInputParam2.Tolerance;
		correctContourCommand2.ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
		ibusyIndicator_0.OnCancel -= ibusyIndicator_0_OnCancel;
		ibusyIndicator_0.OnCancel += ibusyIndicator_0_OnCancel;
		CurrentCommand.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnCorrectContour.HeaderResourceKey);
	}

	private void ibusyIndicator_0_OnCancel(object sender, EventArgs e)
	{
		if (nestingTaskContext_0 != null)
		{
			nestingTaskContext_0.CancelTask();
		}
	}

	private void ibusyIndicator_1_OnCancel(object sender, EventArgs e)
	{
		if (nestingTaskContext_0 != null)
		{
			nestingTaskContext_0.CancelTask();
		}
	}

	private void method_38()
	{
		string statusBarMessage = cadCanvas.GetStatusBarMessage("DETECT_ERROR_FIX_ERROR");
		cadCanvas.SetStatusBarMessage(statusBarMessage);
		DetectErrorInputParam detectErrorInputParam = new DetectErrorInputParam();
		detectErrorInputParam.Tolerance = camCanvas.ConfigurationSettings.ToleranceValue;
		DetectErrorInputParam detectErrorInputParam_ = detectErrorInputParam;
		FrmDetectErrorDialog frmDetectErrorDialog = new FrmDetectErrorDialog(detectErrorInputParam_);
		DialogHelper.ShowAvaloniaDialog(this, frmDetectErrorDialog);
		if (!frmDetectErrorDialog.IsOkClicked)
		{
			return;
		}
		CommandEnums.ErrorDisplayCommandType commandType = frmDetectErrorDialog.GetCommandType();
		DetectErrorInputParam modifiedData = frmDetectErrorDialog.GetModifiedData();
		if (modifiedData == null)
		{
			return;
		}
		camCanvas.ConfigurationSettings.ToleranceValue = modifiedData.Tolerance;
		Configuration.Save(cadCanvas.ConfigurationSettings);
		Configuration.ReadAndUpdateLastJobConfig();
		switch (commandType)
		{
		case CommandEnums.ErrorDisplayCommandType.Detect:
		{
			TaskScheduler taskScheduler_2 = TaskScheduler.FromCurrentSynchronizationContext();
			method_326();
			nestingTaskContext_0 = new NestingTaskContext(taskScheduler_2);
			nestingTaskContext_0.NestingProgressChanged += (double double_5, string string_1, string string_2) =>
			{
				ibusyIndicator_0.SetProgress((int)double_5);
				if (!string.IsNullOrEmpty(string_1))
				{
					ibusyIndicator_0.SetMessage(string_1);
				}
				if (!string.IsNullOrEmpty(string_2))
				{
					ibusyIndicator_0.SetTitle(string_2);
				}
			};
			nestingTaskContext_0.NestingCompleted += (NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0) =>
			{
				cadBusyIndicator.Dispatcher.EnsureUIThread(() =>
				{
					ibusyIndicator_0.IsBusy = false;
				});
			};
			nestingTaskContext_0.NestingCancelled += () =>
			{
				ibusyIndicator_0.IsBusy = false;
				cadCanvas.EnableMouseMove();
				method_59(CommonFunction.GetUIMessage("OperationCancelled"));
			};
			nestingTaskContext_0.NestingErrorOccured += (Exception exception_0) =>
			{
				ibusyIndicator_0.IsBusy = false;
				cadCanvas.EnableMouseMove();
				method_59(CommonFunction.GetUIMessage("OperationCancelled"));
				if (exception_0 != null)
				{
					ExceptionHelper.LogError(exception_0);
				}
			};
			ibusyIndicator_0.OnCancel -= ibusyIndicator_0_OnCancel;
			ibusyIndicator_0.OnCancel += ibusyIndicator_0_OnCancel;
			DetectErrorCommand detectErrorCommand = new DetectErrorCommand(modifiedData.Tolerance, ibusyIndicator_0);
			detectErrorCommand.ErrorDisplayTaskContext = nestingTaskContext_0;
			DetectErrorCommand icommand_2 = detectErrorCommand;
			method_1(icommand_2);
			CurrentCommand.Execute();
			break;
		}
		case CommandEnums.ErrorDisplayCommandType.Fix:
		{
			TaskScheduler taskScheduler_ = TaskScheduler.FromCurrentSynchronizationContext();
			method_326();
			nestingTaskContext_0 = new NestingTaskContext(taskScheduler_);
			nestingTaskContext_0.NestingProgressChanged += (double double_5, string string_1, string string_2) =>
			{
				ibusyIndicator_0.SetProgress((int)double_5);
				if (!string.IsNullOrEmpty(string_1))
				{
					ibusyIndicator_0.SetMessage(string_1);
				}
				if (!string.IsNullOrEmpty(string_2))
				{
					ibusyIndicator_0.SetTitle(string_2);
				}
			};
			nestingTaskContext_0.NestingCompleted += (NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0) =>
			{
				cadBusyIndicator.Dispatcher.EnsureUIThread(() =>
				{
					ibusyIndicator_0.IsBusy = false;
				});
			};
			nestingTaskContext_0.NestingCancelled += () =>
			{
				ibusyIndicator_0.IsBusy = false;
				cadCanvas.EnableMouseMove();
				method_59(CommonFunction.GetUIMessage("OperationCancelled"));
			};
			nestingTaskContext_0.NestingErrorOccured += (Exception exception_0) =>
			{
				ibusyIndicator_0.IsBusy = false;
				cadCanvas.EnableMouseMove();
				method_59(CommonFunction.GetUIMessage("OperationCancelled"));
				if (exception_0 != null)
				{
					ExceptionHelper.LogError(exception_0);
				}
			};
			ibusyIndicator_0.OnCancel -= ibusyIndicator_0_OnCancel;
			ibusyIndicator_0.OnCancel += ibusyIndicator_0_OnCancel;
			FixErrorCommand fixErrorCommand = new FixErrorCommand(modifiedData.Tolerance, ibusyIndicator_0);
			fixErrorCommand.ErrorDisplayTaskContext = nestingTaskContext_0;
			FixErrorCommand icommand_ = fixErrorCommand;
			method_1(icommand_);
			CurrentCommand.Execute();
			break;
		}
		}
	}

	private void btnMarking_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnMarking);
		method_1(new MarkCommand());
		CurrentCommand.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnMarking.HeaderResourceKey);
	}

	private void btnOpenShape_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnOpenShape);
		method_1(new OpenShapeCommand());
		CurrentCommand.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnOpenShape.HeaderResourceKey);
	}

	private void method_39(object sender, RoutedEventArgs e)
	{
		method_124();
	}

	private void method_40(object sender, RoutedEventArgs e)
	{
		ImportDXFCommand importDXFCommand = new ImportDXFCommand();
		method_1(importDXFCommand);
		importDXFCommand.Execute();
	}

	private void method_41(object sender, RoutedEventArgs e)
	{
		method_148();
	}

	private void qabtnSmartDimension_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnSmartDimension);
		method_1(new SmartDimensionCommand());
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.EnableMouseMove();
			cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnSmartDimension.HeaderResourceKey);
		}
	}

	private void qabtnLinearDimension_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnSmartDimension);
		method_1(new LinearDimensionCommand());
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.EnableMouseMove();
			cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnSmartDimension.HeaderResourceKey);
		}
	}

	private void qabtnHDimension_Click(object sender, RoutedEventArgs e)
	{
		DimensionCommand dimensionCommand = new DimensionCommand(CommandEnums.CommandType.DimensionHorizontal);
		method_1(dimensionCommand);
		dimensionCommand.SetCurrentCommandStatusInitially();
	}

	private void qabtnVDimension_Click(object sender, RoutedEventArgs e)
	{
		DimensionCommand dimensionCommand = new DimensionCommand(CommandEnums.CommandType.DimensionVertical);
		method_1(dimensionCommand);
		dimensionCommand.SetCurrentCommandStatusInitially();
	}

	private void qabtnAlignedDimension_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnAlignedDimension);
		method_1(new AlignDimensionCommand());
		cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnAlignedDimension.HeaderResourceKey);
	}

	private void qabtnAngularDimension_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnAngularDimension);
		method_1(new AngularDimensionCommand());
		cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnAngularDimension.HeaderResourceKey);
	}

	private void qabtnDiameterDimension_Click(object sender, RoutedEventArgs e)
	{
		DimensionCommand dimensionCommand = new DimensionCommand(CommandEnums.CommandType.DimensionDiameter);
		method_1(dimensionCommand);
		dimensionCommand.SetCurrentCommandStatusInitially();
	}

	private void btnShapeDimension_Click(object sender, RoutedEventArgs e)
	{
		method_1(new ShapeDimensionCommand());
		cadCanvas.CurrentCommand.Execute();
	}

	private void method_42(object sender, RoutedEventArgs e)
	{
		cadCanvas.DoInvalidate();
	}

	private void qabtnMoveShape_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnMoveShape);
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			method_279(CommonEnums.eCommandType.Move);
			method_1(new MoveCommand(CommonEnums.eCommandType.Move, ucDrawingInputControlBase_0));
			cadCanvas.EnableMouseMove();
			cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnMoveShape.HeaderResourceKey);
		}
		else
		{
			method_1(new MoveCommand(CommonEnums.eCommandType.Move));
		}
	}

	private bool IsPipeWorkspaceSelected => tabPipe != null && ribbonMain1.SelectedTabItem == tabPipe;

	private void ribbonMain1_SelectedTabChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ribbonMain1 == null || cadCanvas == null || camCanvas == null)
		{
			return;
		}
		if (pipeHost == null || PipeWorkspacePanel == null || DrawingWorkspace == null)
		{
			return;
		}
		if (IsPipeWorkspaceSelected)
		{
			CloseCommandDrawers();
			if (pipeHost.Child == null)
			{
				var workspace = new SteelsCAM.Pipe.PipeWorkspace((string)FindResource("PipeCatalogTitle"), AppTheme.IsDark);
				pipeHost.Child = workspace;
				PipeWorkspacePanel.DataContext = workspace;
			}
			DrawingWorkspace.Visibility = Visibility.Collapsed;
			PipeWorkspacePanel.Visibility = Visibility.Visible;
			UseOpaquePipeClientArea();
			return;
		}
		int selectedIndex = ribbonMain1.SelectedTabIndex;
		if (selectedIndex != 0 && selectedIndex != 1)
		{
			return;
		}
		var mode = selectedIndex == 0 ? CommonEnums.eApplicationMode.CAD : CommonEnums.eApplicationMode.CAM;
		bool modeChanged = mode != CurrentAppMode;
		bool returningFromPipe = PipeWorkspacePanel.Visibility == Visibility.Visible;
		PipeWorkspacePanel.Visibility = Visibility.Collapsed;
		if (returningFromPipe && !modeChanged)
		{
			DrawingWorkspace.Visibility = Visibility.Visible;
			return;
		}
		bool switchingToCam = modeChanged && mode == CommonEnums.eApplicationMode.CAM;
		ApplicationInfo.ApplicationMode = mode;
		bool resizeWasDisabled = CanvasDirect2D.DisableResize;
		if (switchingToCam)
		{
			CanvasDirect2D.DisableResize = true;
		}
		try
		{
			if (modeChanged)
			{
				if (switchingToCam)
				{
					camCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(mode);
				}
				else
				{
					cadCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(mode);
				}
			}
			ApplyRibbonMode(selectedIndex, e);
			DrawingWorkspace.Visibility = Visibility.Visible;
		}
		finally
		{
			if (switchingToCam)
			{
				CanvasDirect2D.DisableResize = resizeWasDisabled;
			}
		}
		if (switchingToCam)
		{
			if (btnBevelOperations.Visibility != Visibility.Visible)
			{
				btnBevelOperations.IsDropDownOpen = false;
			}
			CanvasDirect2D.InitializeRendering(camCanvas.DirectXCanvas.CanvasD2D);
			method_11();
		}
	}

	private void PipePageTabs_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
		BringPipeTabIntoView((System.Windows.Controls.TabControl)sender);

	private void PipePageTabs_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (e.WidthChanged)
			BringPipeTabIntoView((System.Windows.Controls.TabControl)sender);
	}

	private void BringPipeTabIntoView(System.Windows.Controls.TabControl tabs)
	{
		Dispatcher.InvokeAsync(() =>
		{
			if (tabs.ItemContainerGenerator.ContainerFromItem(tabs.SelectedItem) is FrameworkElement selectedTab)
			{
				selectedTab.BringIntoView();
			}
		}, DispatcherPriority.Loaded);
	}

	private void PipeCloseEditor_Click(object sender, RoutedEventArgs e)
	{
		(pipeHost.Child as SteelsCAM.Pipe.PipeWorkspace)?.CloseSelectedPage();
		if (PipePageTabs.ItemContainerGenerator.ContainerFromItem(PipePageTabs.SelectedItem) is TabItem selectedTab)
		{
			selectedTab.Focus();
		}
		else
		{
			PipeCatalogButton.Focus();
		}
	}

	private void PipeCatalogButton_Click(object sender, RoutedEventArgs e)
	{
		(pipeHost.Child as SteelsCAM.Pipe.PipeWorkspace)?.ShowCatalog();
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct FrameMargins
	{
		public int Left;
		public int Right;
		public int Top;
		public int Bottom;
	}

	[DllImport("dwmapi.dll")]
	private static extern int DwmExtendFrameIntoClientArea(IntPtr window, ref FrameMargins margins);

	private void UseOpaquePipeClientArea()
	{
		IntPtr handle = new WindowInteropHelper(this).Handle;
		if (handle == IntPtr.Zero)
		{
			return;
		}
		// The hosted WinForms and OpenGL surfaces draw opaque pixels without a
		// glass alpha channel. Reapply zero client margins after caption changes.
		var margins = new FrameMargins();
		DwmExtendFrameIntoClientArea(handle, ref margins);
	}

	private void ApplyRibbonMode(int selectedIndex, SelectionChangedEventArgs e)
	{
		switch (selectedIndex)
		{
		case 0:
		{
			cadCanvas.SetStatusBarMessage(cadCanvas.GetStatusBarMessage("IDLE_MODE"));
			CurrentAppMode = CommonEnums.eApplicationMode.CAD;
			CamDockPanel.Visibility = Visibility.Collapsed;
			CadDockPanel.Visibility = Visibility.Visible;
			System.Windows.Data.Binding binding = new System.Windows.Data.Binding("ZoomPercentage");
			binding.ConverterParameter = zoomControl;
			binding.Converter = new ZoomPercentageConverter();
			binding.Source = zoomControl;
			binding.Mode = BindingMode.TwoWay;
			zoomSlider.BeginInit();
			zoomSlider.SetBinding(RangeBase.ValueProperty, binding);
			zoomSlider.EndInit();
			method_15(this, e);
			UpdateDocumentTitle();
			UpdateLeftToolsForMode(isCam: false);
			cadCanvas.SetCursorAndImage();
			method_314();
			method_12(CurrentAppMode);
			method_100();
			break;
		}
		case 1:
		{
			camCanvas.SetStatusBarMessage(camCanvas.GetStatusBarMessage("IDLE_MODE"));
			CurrentAppMode = CommonEnums.eApplicationMode.CAM;
			CadDockPanel.Visibility = Visibility.Collapsed;
			CamDockPanel.Visibility = Visibility.Visible;
			System.Windows.Data.Binding binding = new System.Windows.Data.Binding("ZoomPercentage");
			binding.ConverterParameter = CamZoomControl;
			binding.Converter = new ZoomPercentageConverter();
			binding.Source = CamZoomControl;
			binding.Mode = BindingMode.TwoWay;
			zoomSlider.BeginInit();
			zoomSlider.SetBinding(RangeBase.ValueProperty, binding);
			zoomSlider.EndInit();
			CamHruler.ForceRulerReDraw();
			CamVruler.ForceRulerReDraw();
			if (camCanvas.DataModel.DrawingObjects.Count > 0)
			{
				method_134(bool_6: true);
			}
			else if (camCanvas.ActivePartsCollection.Count > 0)
			{
				method_134(bool_6: true);
			}
			else
			{
				method_134(bool_6: false);
			}
			UpdateDocumentTitle();
			qabtnRotateWithAngleCAM.IsEnabled = true;
			qabtnMakeGroup.IsEnabled = true;
			qabtnCopyAsArray.IsEnabled = true;
			UpdateLeftToolsForMode(isCam: true);
			camCanvas.SetCursorAndImage();
			method_314();
			method_12(CurrentAppMode);
			method_100();
			method_17();
			break;
		}
		}
	}

	private void UpdateLeftToolsForMode(bool isCam)
	{
		CloseCommandDrawers();
		LeftFileActions.IsDropDownOpen = LeftRotateCam.IsDropDownOpen = LeftMirrorCam.IsDropDownOpen =
			LeftDimensions.IsDropDownOpen = LeftCutEdge.IsDropDownOpen = false;
		Visibility cad = isCam ? Visibility.Collapsed : Visibility.Visible;
		Visibility cam = isCam ? Visibility.Visible : Visibility.Collapsed;
		bool pipeCam = ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam;
		qabtnNew.Visibility = qabtnSaveAs.Visibility = qabtnRotateWithAngleCAD.Visibility = qabtnVMirrorCad.Visibility = cad;
		btnNewJob.Visibility = LeftRotateCam.Visibility = LeftMirrorCam.Visibility = LeftNestingTools.Visibility = LeftCuttingTools.Visibility = cam;
		btnAutonestRemaningShape.Visibility = btnTextMarkCam.Visibility = pipeCam ? Visibility.Collapsed : cam;
		TopCadTools.Visibility = cad;
		grpCamTools.Visibility = cam;
		UpdateSimulationAvailability();
		if (commandLayout != CommandLayout.Desktop)
		{
			PopulateTouchRibbon(isCam);
		}
		LeftToolScroll.ScrollToTop();
	}

	private static void CloseLeftPopupAfterClick(DropDownButton popup, params PersistToggleButton[] buttons)
	{
		foreach (PersistToggleButton button in buttons)
		{
			button.Click += (_, _) => popup.IsDropDownOpen = false;
		}
	}

	private enum CommandLayout { Desktop, Tablet, Phone }
	private CommandLayout commandLayout;
	private bool desktopToolsCompact;
	private bool tabletToolsCompact = true;
	private (WpfControl Tool, WpfPanel Origin, int Index, ContentControl Slot)[] bottomCommands;

	private void InitializeResponsiveCommands()
	{
		bottomCommands = new[]
		{
			RememberPlacement(qabtnSelectShape, BottomSelect),
			RememberPlacement(qabtnMoveShape, BottomMove),
			RememberPlacement(qabtnRotateWithAngleCAD, BottomCadRotate),
			RememberPlacement(LeftRotateCam, BottomCamRotate),
			RememberPlacement(LeftDimensions, BottomDimensions)
		};
		LeftToolsCompact.Click += (_, _) =>
		{
			if (commandLayout == CommandLayout.Tablet)
				tabletToolsCompact = LeftToolsCompact.IsChecked == true;
			else if (commandLayout == CommandLayout.Desktop)
				desktopToolsCompact = LeftToolsCompact.IsChecked == true;
		};
		TopFullTools.AddHandler(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, new RoutedEventHandler(CommandDrawerItem_Click));
		gridButtonGalleryContainer.AddHandler(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, new RoutedEventHandler(CommandDrawerItem_Click));
		Deactivated += (_, _) => CloseCommandDrawers();
		Loaded += (_, _) => ApplyResponsiveCommandLayout(ActualWidth);
	}

	private static (WpfControl Tool, WpfPanel Origin, int Index, ContentControl Slot) RememberPlacement(WpfControl tool, ContentControl slot)
	{
		var origin = (WpfPanel)tool.Parent;
		return (tool, origin, origin.Children.IndexOf(tool), slot);
	}

	private void ApplyResponsiveCommandLayout(double width)
	{
		if (width <= 0 || bottomCommands == null)
		{
			return;
		}
		CommandLayout next = width < 690 ? CommandLayout.Phone : width < 1220 ? CommandLayout.Tablet : CommandLayout.Desktop;
		TopToolsSurface.Width = Math.Min(760, Math.Max(1, width - 12));
		BottomToolsSurface.Width = Math.Min(390, Math.Max(1, width - 12));
		BottomToolsSurface.MaxHeight = Math.Max(85, Math.Min(440, ActualHeight - 146));
		if (next == commandLayout)
		{
			return;
		}
		CloseCommandDrawers();
		bool wasPhone = commandLayout == CommandLayout.Phone;
		commandLayout = next;
		bool desktop = next == CommandLayout.Desktop;
		bool phone = next == CommandLayout.Phone;
		TopFullHost.Content = null;
		TopPopupHost.Content = null;
		(desktop ? TopFullHost : TopPopupHost).Content = TopFullTools;
		TopTouchStrip.Visibility = desktop ? Visibility.Collapsed : Visibility.Visible;
		TouchGroupSizing(desktop);
		if (!desktop)
		{
			PopulateTouchRibbon(CurrentAppMode != CommonEnums.eApplicationMode.CAD);
		}
		if (wasPhone != phone)
		{
			MoveBottomCommands(phone);
		}
		LeftToolsCompact.Visibility = phone ? Visibility.Collapsed : Visibility.Visible;
		LeftToolsCompact.IsChecked = next == CommandLayout.Tablet ? tabletToolsCompact : desktop && desktopToolsCompact;
		if (phone)
		{
			gridButtonGalleryContainer.Width = double.NaN;
		}
		else
		{
			gridButtonGalleryContainer.ClearValue(WidthProperty);
		}
		foreach (WpfControl control in GetCommandControls(LeftToolScroll))
		{
			if (control is PersistToggleButton || control is DropDownButton)
			{
				if (desktop) control.ClearValue(HeightProperty);
				else control.Height = 44;
			}
		}
		PipeCatalogButton.Height = PipeCloseButton.Height = desktop ? 32 : 44;
		PipeCloseButton.Width = desktop ? 32 : 44;
	}

	private void TouchGroupSizing(bool desktop)
	{
		object topStyle = TryFindResource("TopCommandButton");
		object menuStyle = TryFindResource("LeftMenuButtonStyle");
		object primaryStyle = TryFindResource("TopPrimaryCommand");
		foreach (WpfControl control in GetCommandControls(TopFullTools))
		{
			if (ReferenceEquals(control.Style, topStyle) || ReferenceEquals(control.Style, menuStyle) || ReferenceEquals(control.Style, primaryStyle))
			{
				if (desktop) control.ClearValue(HeightProperty);
				else control.Height = 44;
			}
		}
	}

	private static IEnumerable<WpfControl> GetCommandControls(DependencyObject parent)
	{
		foreach (var child in LogicalTreeHelper.GetChildren(parent).OfType<DependencyObject>())
		{
			if (child is WpfControl control)
			{
				yield return control;
			}
			foreach (var nested in GetCommandControls(child))
			{
				yield return nested;
			}
		}
	}

	private void MoveBottomCommands(bool phone)
	{
		foreach (var (tool, origin, index, slot) in bottomCommands)
		{
			if (phone)
			{
				origin.Children.Remove(tool);
				slot.Content = tool;
			}
			else
			{
				slot.Content = null;
				origin.Children.Insert(index, tool);
			}
			tool.SetResourceReference(StyleProperty, phone ? "TouchCommandButton" : "LeftMenuButtonStyle");
			tool.ClearValue(HeightProperty);
			if (tool is PersistToggleButton)
			{
				tool.SetResourceReference(WpfControl.TemplateProperty, phone ? "TouchToggleTemplate" : "LeftPanelButtonControlTemplate");
			}
		}
		LeftDockHost.Content = null;
		BottomPopupHost.Content = null;
		(phone ? BottomPopupHost : LeftDockHost).Content = gridButtonGalleryContainer;
		BottomTools.Visibility = phone ? Visibility.Visible : Visibility.Collapsed;
	}

	private void PopulateTouchRibbon(bool isCam)
	{
		TopTouchStrip.Children.Clear();
		if (isCam)
		{
			AddTouchCommand(btnAutoToolPah, "TopCutPathGroup", "auto-toolpath");
			AddTouchMenu(btnCommonCuts, "TopCommon", "commoncutbyselection");
			if (commandLayout == CommandLayout.Tablet)
			{
				AddTouchMenu(btnConnectPart, "TopConnect", "connect-parts-automatically");
				AddTouchMenu(btnMicroJoints, "TopMicro", "micro-joint");
			}
			AddTouchCommand(btnSimulation, "Simulation", "simulation");
		}
		else
		{
			AddTouchCommand(btnLine, "Line", "line");
			AddTouchCommand(btnRectangle, "Rectangle", "rectangle");
			AddTouchCommand(btnCircle, "Circle", "circle");
			if (commandLayout == CommandLayout.Tablet)
			{
				AddTouchMenu(TopArc, "Arc", "arc");
				AddTouchCommand(btnTrim, "Trim", "trim");
			}
		}
		AddTouchButton("TopAllTools", "setting", (_, _) =>
		{
			BottomToolsPopup.IsOpen = false;
			TopToolsPopup.IsOpen = !TopToolsPopup.IsOpen;
		});
	}

	private void AddTouchCommand(WpfControl command, string label, string icon)
	{
		Fluent.Button shortcut = AddTouchButton(label, icon, (_, _) =>
		{
			CloseCommandDrawers();
			if (command is PersistToggleButton toggle)
				toggle.InvokeClick();
			else
				command.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
		});
		shortcut.SetBinding(IsEnabledProperty, new System.Windows.Data.Binding(nameof(IsEnabled)) { Source = command });
		if (ReferenceEquals(command, btnAutoToolPah))
		{
			shortcut.SetResourceReference(StyleProperty, "TouchPrimaryCommand");
		}
	}

	private void AddTouchMenu(DropDownButton menu, string label, string icon)
	{
		AddTouchButton(label, icon, (sender, _) =>
		{
			BottomToolsPopup.IsOpen = false;
			TopToolsPopup.IsOpen = true;
			WpfContextMenu.SetPlacementTarget(menu, (Fluent.Button)sender);
			menu.IsDropDownOpen = true;
		});
	}

	private Fluent.Button AddTouchButton(string label, string icon, RoutedEventHandler click)
	{
		var shortcut = new Fluent.Button { Icon = SvgCommandIcons.Get(icon, 16) };
		shortcut.SetResourceReference(Fluent.Button.HeaderProperty, label);
		shortcut.SetResourceReference(ToolTipProperty, label);
		shortcut.SetResourceReference(System.Windows.Automation.AutomationProperties.NameProperty, label);
		shortcut.SetResourceReference(StyleProperty, "TouchCommandButton");
		shortcut.SetResourceReference(WpfControl.TemplateProperty, "TouchActionTemplate");
		shortcut.Click += click;
		TopTouchStrip.Children.Add(shortcut);
		return shortcut;
	}

	private void BottomMore_Click(object sender, RoutedEventArgs e)
	{
		TopToolsPopup.IsOpen = false;
		BottomToolsPopup.IsOpen = !BottomToolsPopup.IsOpen;
	}

	private void CommandDrawerItem_Click(object sender, RoutedEventArgs e)
	{
		if (e.OriginalSource is Fluent.Button || e.OriginalSource is PersistToggleButton)
		{
			CloseCommandDrawers();
		}
	}

	private void CloseCommandDrawers()
	{
		if (TopToolsPopup == null)
		{
			return;
		}
		TopToolsPopup.IsOpen = BottomToolsPopup.IsOpen = false;
		foreach (var menu in WPFCommon.GetTypedLogicalChild<DropDownButton>(TopFullTools))
		{
			menu.IsDropDownOpen = false;
			menu.ClearValue(WpfContextMenu.PlacementTargetProperty);
		}
	}

	private void method_44(IPartInfo ipartInfo_0, WPFCamCanvas wpfcamCanvas_0)
	{
		if (ipartInfo_0.RemainingParts > 0 && !ipartInfo_0.Exclude)
		{
			WPFManualNesting.SetCommand(wpfcamCanvas_0);
			if (PartPanelHelper.LoadPartObjectsToCanvasForManualNesting(ipartInfo_0, wpfcamCanvas_0))
			{
				WPFManualNesting.PartFile = ipartInfo_0.Data;
				wpfcamCanvas_0.isManualNesting = true;
				ManualNestingCommand manualNestingCommand = new ManualNestingCommand();
				manualNestingCommand.CurrentCanvas = wpfcamCanvas_0;
				manualNestingCommand.OnManualNestingPartAdded = (EventHandler)Delegate.Combine(manualNestingCommand.OnManualNestingPartAdded, new EventHandler(method_85));
				method_1(manualNestingCommand);
			}
		}
	}

	private void method_45(GroupedPartInfo groupedPartInfo_0, WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_2 = null)
	{
		bool flag = false;
		if (!PartPanelHelper.IsValidGroupPartForNesting(groupedPartInfo_0, ref flag))
		{
			if (flag)
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("PART_IS_EXCLUDED"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			method_161();
			return;
		}
		wpfcamCanvas_0.DataModel.DeselectedAllShapes();
		List<CAMShapeTool> list_3 = new List<CAMShapeTool>();
		List<CAMShapeTool> list = list_2;
		if (list == null)
		{
			list = new CCAImportExport().OpenCamShapes(groupedPartInfo_0.Data);
			if (list == null)
			{
				return;
			}
		}
		list.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
			cAMShapeTool.UpdateMeasurementsAndLocation();
			list_3.Add(cAMShapeTool);
		});
		Configuration configuration = Configuration.GetConfiguration();
		RectangleLight boundingRectangleLightIncludingBevel = RectangleHelper.GetBoundingRectangleLightIncludingBevel(list_3);
		UnitPoint unitPoint_ = new UnitPoint(configuration.SheetLeftMargin, configuration.SheetBottomMargin);
		UnitPoint offSet = new UnitPoint(configuration.SheetLeftMargin - boundingRectangleLightIncludingBevel.Left, configuration.SheetBottomMargin - boundingRectangleLightIncludingBevel.Top);
		foreach (CAMShapeTool item in list_3)
		{
			item.UpdateMeasurementsAndLocation();
			item.Move(offSet);
			item.DistanceOffset = new UnitPoint(0.0, 0.0);
			item.UpdateMeasurementsAndLocation();
			item.IsSelected = true;
			wpfcamCanvas_0.DataModel.AddObjectToSelectedList(item);
		}
		MoveCommand moveCommand = new MoveCommand(CommonEnums.eCommandType.GroupObjects);
		moveCommand.OnGroupingCompleted += (object sender, EventArgs e) =>
		{
			if (sender != null)
			{
				if (wpfcamCanvas_0.MCommandHelper.LastPartInfo is GroupedPartInfo groupedPartInfo)
				{
					groupedPartInfo.UpdateNestedPartQuantity(1, wpfcamCanvas_0.CurrentSheetReplicateCount);
					WPFManualNesting.ClearAll();
					List<CAMShapeTool> list2 = sender as List<CAMShapeTool>;
					list2.ForEach((CAMShapeTool camshapeTool_0) =>
					{
						camshapeTool_0.UpdateMeasurementsAndLocation();
					});
					method_45(groupedPartInfo, wpfcamCanvas_0, list2);
				}
				else
				{
					WPFManualNesting.ClearAll();
				}
			}
		};
		method_1(moveCommand);
		wpfcamCanvas_0.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended(list_3.Cast<IDrawObject>().ToList(), ref unitPoint_, CommonEnums.eCommandType.GroupObjects, wpfcamCanvas_0, groupedPartInfo_0);
	}

	private void method_46(ConnectedPartInfo connectedPartInfo_0, WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0 = null)
	{
		bool flag = false;
		if (!PartPanelHelper.IsValidConnectedPartForNesting(connectedPartInfo_0, ref flag))
		{
			if (flag)
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("PART_IS_EXCLUDED"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			method_161();
			return;
		}
		wpfcamCanvas_0.DataModel.DeselectedAllShapes();
		CAMShapeTool cAMShapeTool = null;
		if (camshapeTool_0 == null)
		{
			List<IDrawObject> list = new CCAImportExport().Open(connectedPartInfo_0.Data.ToString());
			cAMShapeTool = list[0].Clone() as CAMShapeTool;
		}
		else
		{
			cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		}
		if (cAMShapeTool == null)
		{
			return;
		}
		Configuration configuration = Configuration.GetConfiguration();
		SteelsCAM.DrawingGeometry.RectangleF boundingBox = cAMShapeTool.BoundingBox;
		cAMShapeTool.UpdateMeasurementsAndLocation();
		cAMShapeTool.MoveShape(new SteelsCAM.DrawingGeometry.PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), boundingBox);
		cAMShapeTool.Move(cAMShapeTool.DistanceOffset);
		cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		cAMShapeTool.IsSelected = true;
		wpfcamCanvas_0.DataModel.AddObjectToSelectedList(cAMShapeTool);
		MoveCommand moveCommand = new MoveCommand(CommonEnums.eCommandType.ConnectObjects);
		moveCommand.OnConnectedShapeFittingCompleted += (object sender, EventArgs e) =>
		{
			if (sender != null)
			{
				if (wpfcamCanvas_0.MCommandHelper.LastPartInfo is ConnectedPartInfo connectedPartInfo)
				{
					connectedPartInfo.UpdateNestedPartQuantity(1, wpfcamCanvas_0.CurrentSheetReplicateCount);
					WPFManualNesting.ClearAll();
					CAMShapeTool cAMShapeTool2 = (sender as List<CAMShapeTool>)[0];
					cAMShapeTool2.UpdateMeasurementsAndLocation();
					method_46(connectedPartInfo, wpfcamCanvas_0, cAMShapeTool2);
				}
				else
				{
					WPFManualNesting.ClearAll();
				}
			}
		};
		method_1(moveCommand);
		UnitPoint unitPoint_ = new UnitPoint(configuration.SheetLeftMargin, configuration.SheetBottomMargin);
		wpfcamCanvas_0.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended(new List<IDrawObject> { cAMShapeTool }, ref unitPoint_, CommonEnums.eCommandType.ConnectObjects, wpfcamCanvas_0, connectedPartInfo_0);
	}

	private void method_47(CommonCutPartInfo commonCutPartInfo_0, WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0 = null)
	{
		bool flag = false;
		if (!PartPanelHelper.IsValidCommonCutPartForNesting(commonCutPartInfo_0, ref flag))
		{
			if (flag)
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("PART_IS_EXCLUDED"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			method_161();
			return;
		}
		wpfcamCanvas_0.DataModel.DeselectedAllShapes();
		CAMShapeTool cAMShapeTool = null;
		if (camshapeTool_0 == null)
		{
			List<IDrawObject> list = new CCAImportExport().Open(commonCutPartInfo_0.Data.ToString());
			cAMShapeTool = list[0].Clone() as CAMShapeTool;
		}
		else
		{
			cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		}
		if (cAMShapeTool == null)
		{
			return;
		}
		Configuration configuration = Configuration.GetConfiguration();
		SteelsCAM.DrawingGeometry.RectangleF boundingBox = cAMShapeTool.BoundingBox;
		cAMShapeTool.UpdateMeasurementsAndLocation();
		cAMShapeTool.MoveShape(new SteelsCAM.DrawingGeometry.PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), boundingBox);
		cAMShapeTool.Move(cAMShapeTool.DistanceOffset);
		cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		cAMShapeTool.IsSelected = true;
		wpfcamCanvas_0.DataModel.AddObjectToSelectedList(cAMShapeTool);
		MoveCommand moveCommand = new MoveCommand(CommonEnums.eCommandType.ConnectObjects);
		moveCommand.OnConnectedShapeFittingCompleted += (object sender, EventArgs e) =>
		{
			if (sender != null)
			{
				if (wpfcamCanvas_0.MCommandHelper.LastPartInfo is CommonCutPartInfo commonCutPartInfo)
				{
					commonCutPartInfo.UpdateNestedPartQuantity(1, wpfcamCanvas_0.CurrentSheetReplicateCount);
					WPFManualNesting.ClearAll();
					CAMShapeTool cAMShapeTool2 = (sender as List<CAMShapeTool>)[0];
					cAMShapeTool2.UpdateMeasurementsAndLocation();
					method_47(commonCutPartInfo, wpfcamCanvas_0, cAMShapeTool2);
				}
				else
				{
					WPFManualNesting.ClearAll();
				}
			}
		};
		method_1(moveCommand);
		UnitPoint unitPoint_ = new UnitPoint(configuration.SheetLeftMargin, configuration.SheetBottomMargin);
		wpfcamCanvas_0.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended(new List<IDrawObject> { cAMShapeTool }, ref unitPoint_, CommonEnums.eCommandType.ConnectObjects, wpfcamCanvas_0, commonCutPartInfo_0);
	}

	private void method_48(IPartInfo ipartInfo_0, bool bool_6 = false)
	{
		if (!bool_6)
		{
			WPFManualNesting.ClearAll();
			WPFManualNesting.SetSheetRectange(camCanvas);
		}
		if (ipartInfo_0 is SinglePartInfo)
		{
			method_44(ipartInfo_0, camCanvas);
		}
		else if (ipartInfo_0 is GroupedPartInfo)
		{
			method_45(ipartInfo_0 as GroupedPartInfo, camCanvas);
		}
		else if (ipartInfo_0 is ConnectedPartInfo)
		{
			method_46(ipartInfo_0 as ConnectedPartInfo, camCanvas);
		}
		else if (ipartInfo_0 is CommonCutPartInfo)
		{
			method_47(ipartInfo_0 as CommonCutPartInfo, camCanvas);
		}
		camCanvas.DoInvalidate();
	}

	private void method_49(IPartInfo ipartInfo_0)
	{
		method_48(ipartInfo_0);
	}

	private void method_50(IPartInfo ipartInfo_0)
	{
		if (ipartInfo_0 != null)
		{
			ipartInfo_0.IsVisible = false;
			camCanvas.ActivePartsCollection.Remove(ipartInfo_0);
		}
	}

	private void method_51(AddPart addPart_1, bool bool_6)
	{
		List<AddPartDataGrid> selectedShapes = addPart_1.SelectedShapes;
		if (!camCanvas.IsAddPart)
		{
			camCanvas.PartsCollection.Clear();
		}
		for (int i = 0; i < selectedShapes.Count; i++)
		{
			AddPartDataGrid addPartDataGrid = selectedShapes[i];
			_ = addPartDataGrid.ShapeName;
			string string_0 = addPartDataGrid.FilePath;
			if (!File.Exists(string_0))
			{
				continue;
			}
			bool flag = false;
			foreach (IPartInfo item in camCanvas.PartsCollection)
			{
				if ((item != null || item is SinglePartInfo) && item.Data.Equals(string_0, StringComparison.InvariantCultureIgnoreCase))
				{
					item.TotalParts += addPartDataGrid.Quantity;
					if (bool_6 && !camCanvas.IsCancelNesting)
					{
						item.NestedParts += addPartDataGrid.Quantity;
					}
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			CAMShapeTool cAMShapeTool = addPartDataGrid.DrawingShapes.First() as CAMShapeTool;
			cAMShapeTool.RotateShape(0.0 - cAMShapeTool.RotationAngleAdjusted, cAMShapeTool.BoundingBoxCenter);
			CAMShapeTool cAMShapeTool2 = addPartDataGrid.OffsetDrawingShapes.First() as CAMShapeTool;
			cAMShapeTool2.RotateShape(0.0 - cAMShapeTool2.RotationAngleAdjusted, cAMShapeTool2.BoundingBoxCenter);
			SinglePartInfo singlePartInfo = PartPanelHelper.CreateSinglePart(cAMShapeTool, cAMShapeTool2, addPartDataGrid.Quantity, addPartDataGrid.ShapeName, string_0, addPartDataGrid.DrawingFillColor, addPartDataGrid.Notes);
			if (singlePartInfo == null)
			{
				continue;
			}
			if (bool_6 && !camCanvas.IsCancelNesting)
			{
				int num = Enumerable.Count(addPart_1.LstCAMShapes, (CAMShapeTool camshapeTool_0) => string.Equals(camshapeTool_0.Data.ToString(), string_0, StringComparison.InvariantCulture));
				singlePartInfo.NestedParts = singlePartInfo.TotalParts - num;
			}
			camCanvas.PartsCollection.Add(singlePartInfo);
		}
	}

	private void btnNewJob_Click(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAM)
		{
			if (addPart_0 != null)
			{
				addPart_0 = null;
			}
			BevelOffset.ClearMaterialThicknessDetails();
			CommonCutLeadPatternSelectionHelper.ClearCommonCutPattern();
			ucOptionDialog = null;
			List<CommonEnums.OptionDialogTabs> list = new List<CommonEnums.OptionDialogTabs>();
			list.Add(CommonEnums.OptionDialogTabs.SheetSize);
			list.Add(CommonEnums.OptionDialogTabs.SheetMargins);
			list.Add(CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy);
			list.Add(CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy);
			List<CommonEnums.OptionDialogTabs> list2 = list;
			FrmOptionDialog frmOptionDialog_0 = new FrmOptionDialog(list2)
			{
				CamCanvas = camCanvas,
				DialogMode = Mode.NewJobDialog
			};
			frmOptionDialog_0.SetResourceReference(TitleProperty, "NewJob");
			Configuration configuration_0 = Configuration.Clone();
			frmOptionDialog_0.SettingsChanged += (object obj, EventArgs e2) =>
			{
				ucOptionDialog = frmOptionDialog_0.ucOptionDialog;
				method_100();
				frmOptionDialog_0.RemoveEventHandlers();
				if (configuration_0.MeasurementUnit != Configuration.GetConfiguration().MeasurementUnit)
				{
					method_189(configuration_0.MeasurementUnit);
				}
				camCanvas.IsAddPart = false;
				if (!camCanvas.FileName.Equals(camCanvas.GetUIMessage("DEFAULT_FILE_NAME")))
				{
					camCanvas.NewFile();
				}
				method_53(configuration_0);
				method_11();
			};
			frmOptionDialog_0.ShowDialog();
			txtMicroJointLenght.Text = Math.Round(camCanvas.ConfigurationSettings.MicroJointLength, (camCanvas.ConfigurationSettings.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 2 : 3).ToString();
			method_259(camCanvas.ConfigurationSettings.SheetPosition);
		}
		else
		{
			if (CurrentAppMode != CommonEnums.eApplicationMode.PipeCam)
			{
				return;
			}
			if (addPart_0 != null)
			{
				addPart_0 = null;
			}
			BevelOffset.ClearMaterialThicknessDetails();
			CommonCutLeadPatternSelectionHelper.ClearCommonCutPattern();
			ucPipeOptionDialog_0 = null;
			List<CommonEnums.PipeOptionDialogTabs> list3 = new List<CommonEnums.PipeOptionDialogTabs>();
			list3.Add(CommonEnums.PipeOptionDialogTabs.PipeSheetSize);
			list3.Add(CommonEnums.PipeOptionDialogTabs.PipeSheetMargins);
			list3.Add(CommonEnums.PipeOptionDialogTabs.PipeCuttingPathStrategy);
			list3.Add(CommonEnums.PipeOptionDialogTabs.PipeSimulation);
			List<CommonEnums.PipeOptionDialogTabs> list4 = list3;
			FrmPipeOptionDialog frmPipeOptionDialog_0 = new FrmPipeOptionDialog(list4)
			{
				CamCanvas = camCanvas,
				DialogMode = Mode.NewPipeJobDialog
			};
			Configuration configuration_1 = Configuration.Clone();
			frmPipeOptionDialog_0.SettingsChanged += (object obj, EventArgs e2) =>
			{
				ucPipeOptionDialog_0 = frmPipeOptionDialog_0.ucPipesOptionDialog;
				method_100();
				frmPipeOptionDialog_0.RemoveEventHandlers();
				if (configuration_1.MeasurementUnit != Configuration.GetConfiguration().MeasurementUnit)
				{
					method_189(configuration_1.MeasurementUnit);
				}
				camCanvas.IsAddPart = false;
				if (!camCanvas.FileName.Equals(camCanvas.GetUIMessage("DEFAULT_FILE_NAME")))
				{
					camCanvas.NewFile();
				}
				method_53(configuration_1);
				method_11();
			};
			frmPipeOptionDialog_0.ShowDialog();
			method_259(camCanvas.ConfigurationSettings.SheetPosition);
		}
	}

	private void btnAddPart_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedPanel == null || camBusyIndicator.IsBusy || camDxBusyIndicator.IsBusy)
		{
			return;
		}
		camWorkspacePanel.ShowParts();
		if (addPart_0 != null)
		{
			addPart_0 = null;
		}
		AddPart addPart = new AddPart(camCanvas, camCanvas.PartsCollection.ToList());
		addPart.IsAddPart = true;
		camCanvas.IsAddPart = true;
		list_1 = new List<string>();
		addPart.ShowDialog();
		camCanvas.SelectedPanel = SelectedPanel;
		if (addPart.IsEditShape)
		{
			method_115(addPart);
		}
		else if (addPart.LstCAMShapes != null && addPart.LstCAMShapes.Count > 0)
		{
			if (camCanvas.PartsCollection.Count > 0)
			{
				foreach (IPartInfo item2 in camCanvas.PartsCollection)
				{
					if (!(item2 is SinglePartInfo))
					{
						continue;
					}
					SinglePartInfo singlePartInfo_0 = item2 as SinglePartInfo;
					string string_0 = singlePartInfo_0.Data.ToLowerInvariant();
					addPart.LstCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
					{
						if (camshapeTool_0.Data.ToString().Equals(string_0, StringComparison.InvariantCultureIgnoreCase))
						{
							camshapeTool_0.DrawingFillColor = singlePartInfo_0.DrawingFillColor;
						}
					});
				}
			}
			camCanvas.SaveShapesToMultiSheetDirectory();
			Path.GetFileNameWithoutExtension(SheetHelper.GetFileName());
			camCanvas.MultiSheetFileNames.ForEach((string text) =>
			{
				string item = SheetHelper.TakeSheetBackup(camCanvas, text);
				list_1.Add(item);
			});
			camCanvas.LstCamShapes = camCanvas.GetCurrentCamShapes();
			method_54(addPart);
		}
		UpdateDocumentTitle();
	}

	private void method_53(Configuration configuration_0)
	{
		try
		{
			if (nestingTaskContext_0 != null && nestingTaskContext_0.GetNestingTaskStaus() == TaskStatus.Running)
			{
				Common.ShowMessage(this, CommonFunction.GetUIMessage("NESTING_IN_PROGRESS"), string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			AddPart addPart = new AddPart(camCanvas, camCanvas.PartsCollection.ToList());
			if (ucOptionDialog != null)
			{
				addPart.OptionDialog = ucOptionDialog;
			}
			addPart.ShowDialog();
			switch (addPart.NestingType)
			{
			default:
				Configuration.TryCommitJobSettings(CurrentAppMode, configuration_0);
				ucOptionDialog = null;
				ucPipeOptionDialog_0 = null;
				method_100();
				break;
			case CommonEnums.NestingAlgorithm.ManualNesting:
			case CommonEnums.NestingAlgorithm.BestFitAutoNesting:
			case CommonEnums.NestingAlgorithm.QuickFitAutoNesting:
				if (addPart.LstCAMShapes != null && addPart.LstCAMShapes.Count > 0)
				{
					if (ucOptionDialog != null && ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.CAM)
					{
						ucOptionDialog = null;
						addPart.OptionDialog = null;
						camCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.eApplicationMode.CAM);
						method_100();
					}
					else if (ucPipeOptionDialog_0 != null && ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
					{
						ucPipeOptionDialog_0 = null;
						camCanvas.ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.eApplicationMode.PipeCam);
						method_100();
					}
					_ = camCanvas.IsAddPart;
					if (!camCanvas.IsAddPart)
					{
						FileManager.DeleteFiles(ApplicationExtensions.MultiSheetDirectory());
						FileManager.CheckDirectoryExistsOrCreate(ApplicationExtensions.GroupPartsDirectory());
						FileManager.DeleteFiles(ApplicationExtensions.GroupPartsDirectory());
						pnlMultiSheet.Children.Clear();
						camCanvas.DataModel.Clear();
						camCanvas.ClearAll();
					}
					if (pnlMultiSheet.IsVisible)
					{
						pnlMultiSheet.IsVisible = false;
					}
					camCanvas.DoInvalidate();
					method_54(addPart);
				}
				else
				{
					Configuration.TryCommitJobSettings(CurrentAppMode, configuration_0);
					ucOptionDialog = null;
					ucPipeOptionDialog_0 = null;
					method_100();
				}
				break;
			case CommonEnums.NestingAlgorithm.IsEditShape:
				method_115(addPart);
				break;
			case CommonEnums.NestingAlgorithm.OpenNestFile:
				if (!Configuration.TryCommitJobSettings(CurrentAppMode, configuration_0))
				{
					return;
				}
				method_106(new CommonEnums.FileExtension[2]
				{
					CommonEnums.FileExtension.CCA,
					CommonEnums.FileExtension.ESSI
				});
				break;
			}
			UpdateDocumentTitle();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_54(AddPart addPart_1)
	{
		method_161();
		camCanvas.DisableMouseMove();
		method_146(cadCanvas.ConfigurationSettings.CurrentLanguage);
		camBusyIndicator.MessageContent = string.Empty;
		Stopwatch stopwatch = new Stopwatch();
		TaskScheduler taskScheduler_ = TaskScheduler.FromCurrentSynchronizationContext();
		method_326();
		nestingTaskContext_0 = new NestingTaskContext(taskScheduler_);
		nestingTaskContext_0.NestingProgressChanged += method_56;
		nestingTaskContext_0.NestingCompleted += method_58;
		nestingTaskContext_0.NestingErrorOccured += method_55;
		nestingTaskContext_0.NestingCompletedEventArg = new NestingTaskContext.NestingCompletedEventArgument(addPart_1, stopwatch);
		nestingTaskContext_0.OnResetProgressBar += () =>
		{
			Dispatcher.EnsureUIThreadSync(() =>
			{
				ibusyIndicator_1.Reset();
			});
		};
		switch (addPart_1.NestingType)
		{
		case CommonEnums.NestingAlgorithm.ManualNesting:
			camCanvas.isManualNesting = true;
			if (!camCanvas.IsAddPart)
			{
				camCanvas.MultiSheetFileNames.ForEach((string string_1) =>
				{
					if (File.Exists(string_1))
					{
						File.Delete(string_1);
					}
				});
				camCanvas.MultiSheetFileNames.Clear();
				UcSheetInfo ucSheetInfo = method_71();
				camCanvas.MultiSheetFileNames.Add(ucSheetInfo.Name);
				camCanvas.CurrentSheetIndex = 0;
			}
			method_60(addPart_1, TimeSpan.Zero);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case CommonEnums.NestingAlgorithm.QuickFitAutoNesting:
			ibusyIndicator_1.OnCancel -= ibusyIndicator_1_OnCancel;
			ibusyIndicator_1.OnCancel += ibusyIndicator_1_OnCancel;
			ibusyIndicator_1.IsBusy = true;
			camCanvas.isManualNesting = false;
			if (!camCanvas.IsAddPart)
			{
				camCanvas.SetDefaultOriginPoint();
			}
			foreach (NestingShapeGroup item in addPart_1.lstNestingShapeGroup)
			{
				List<CAMShapeTool> shapes = item.Shapes;
				IPartInfo ipartInfo_0 = camCanvas.PartsCollection.FirstOrDefault((IPartInfo partInfo) => partInfo.Data.Equals(shapes[0].Data.ToString(), StringComparison.InvariantCulture));
				if (ipartInfo_0 != null)
				{
					shapes.ForEach((CAMShapeTool camshapeTool_0) =>
					{
						camshapeTool_0.DrawingFillColor = ipartInfo_0.DrawingFillColor;
					});
				}
			}
			stopwatch.Start();
			nestingTaskContext_0.StartNestingTask(() =>
			{
				if (ApplicationInfo.IsPipeCAM())
				{
					addPart_1.LstCAMShapes = NestingAlgorithmHelper.GetPipeNestingAlgorithmV6().StartNestingMain(addPart_1.lstNestingShapeGroup, addPart_1.LstCAMShapes, camCanvas, nestingTaskContext_0);
				}
				else
				{
					addPart_1.LstCAMShapes = NestingAlgorithmHelper.GetQuickNestingAlgorithmV6().StartNestingMain(addPart_1.lstNestingShapeGroup, addPart_1.LstCAMShapes, camCanvas, nestingTaskContext_0);
				}
			});
			break;
		}
	}

	private void method_55(Exception exception_0)
	{
		ibusyIndicator_1.IsBusy = false;
		Dispatcher.EnsureUIThread(() =>
		{
			btnAutonestRemaningShape.IsEnabled = true;
		});
		camCanvas.EnableMouseMove();
		SetNestingFailure(exception_0);
		if (exception_0 != null)
		{
			ExceptionHelper.LogError(exception_0);
		}
	}

	private void method_56(double double_5, string string_1, string string_2)
	{
		method_57(double_5, string_1, string_2);
	}

	private void method_57(double double_5, string string_1, string string_2)
	{
		int num = Convert.ToInt32(double_5);
		if (num <= 100)
		{
			ibusyIndicator_1.SetProgress(num);
		}
		if (!string.IsNullOrEmpty(string_1))
		{
			ibusyIndicator_1.SetMessage(string_1);
		}
		if (!string.IsNullOrEmpty(string_2))
		{
			ibusyIndicator_1.SetTitle(string_2);
		}
	}

	private void method_58(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
	{
		ibusyIndicator_1.IsBusy = false;
		AddPart addPart_0 = nestingCompletedEventArgument_0.AddedCamShapes as AddPart;
		if (addPart_0 != null)
		{
			nestingCompletedEventArgument_0.StopWatch.Stop();
			camCanvas.EnableMouseMove();
			camBusyIndicator.Dispatcher.EnsureUIThread(() =>
			{
				method_60(addPart_0, nestingCompletedEventArgument_0.StopWatch.Elapsed, nestingCompletedEventArgument_0.IsOutOfSheet);
			}, DispatcherPriority.Send);
		}
	}

	private void method_59(string string_1)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			Common.ShowMessage(string_1);
		}));
	}

	private void SetNestingResult(bool cancelled, bool outOfSheet = false, TimeSpan elapsed = default)
	{
		string key = cancelled ? "NESTING_CANCELED" : outOfSheet ? "SHAPE_OUT_OF_SHEET" : "NESTING_COMPLETED";
		string message = CommonFunction.GetUIMessage(key);
		camCanvas.SetStatusBarMessage(message);
		Debug.WriteLine($"{message} ({elapsed.TotalSeconds:F2} s)");
	}

	private void SetNestingFailure(Exception error)
	{
		if (error == null || nestingTaskContext_0?.CancellationToken.IsCancellationRequested == true)
		{
			SetNestingResult(cancelled: true);
		}
		else
		{
			camCanvas.SetStatusBarMessage(CommonFunction.GetUIMessage("OPERATION_FAILED"));
		}
	}

	private void method_60(AddPart addPart_1, TimeSpan timeSpan_0, bool outOfSheet = false)
	{
		bool_1 = false;
		method_134(bool_6: true);
		method_161();
		camCanvas.EnableMouseMove();
		if (!Directory.Exists(ApplicationExtensions.MultiSheetDirectory()))
		{
			addPart_1.Dispose();
			return;
		}
		bool flag = !camCanvas.isManualNesting;
		if (!camCanvas.isManualNesting && camCanvas.IsCancelNesting)
		{
			camCanvas.DataModel.DeleteAllObject();
			camCanvas.MultiSheetFileNames.ForEach(File.Delete);
			camCanvas.MultiSheetFileNames.Clear();
			if (camCanvas.IsAddPart)
			{
				camCanvas.MultiSheetFileNames.AddRange(list_1);
				camCanvas.CurrentSheetIndex = 0;
				SheetHelper.LoadSheetToCanvas(list_1[camCanvas.CurrentSheetIndex], camCanvas);
			}
		}
		else if (list_1 != null)
		{
			list_1.ForEach(File.Delete);
			list_1.Clear();
		}
		List<string> list_0 = camCanvas.MultiSheetFileNames.ToList();
		Dispatcher.Invoke(() =>
		{
			pnlMultiSheet.Children.Clear();
			if (list_0.Count == 0)
			{
				Configuration configuration = Configuration.GetConfiguration();
				new System.Windows.Size(configuration.SheetWidth, configuration.SheetHeight);
				method_71();
				method_77(pnlMultiSheet.Children[0] as UcSheetInfo);
			}
			else
			{
				method_73(list_0.ToArray());
			}
			pnlMultiSheet.IsVisible = true;
		});
		method_51(addPart_1, flag);
		if (!flag)
		{
			List<TextMarkTool> remanantMarkingTexts = camCanvas.RemanantMarkingTexts;
			if (!camCanvas.IsAddPart)
			{
				method_66();
			}
			camCanvas.RemanantMarkingTexts = remanantMarkingTexts;
			if (!camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
			{
				camCanvas.DataModel.ActiveLayer.IsDirty = true;
				camCanvas.DoInvalidate();
			}
		}
		if (flag && camCanvas.IsCancelNesting)
		{
			camCanvas.IsCancelNesting = false;
			method_161();
			SetNestingResult(cancelled: true);
			addPart_1.Dispose();
			return;
		}
		camWorkspaceChanged = true;
		if (flag)
		{
			if (ApplicationInfo.IsPipeCAM())
			{
				camCanvas.DataModel.ActiveDrawingObjects.ForEach((IDrawObject idrawObject_0) =>
				{
					idrawObject_0.ShapeParam.SetDirty(isDirty: true);
				});
				camCanvas.DoInvalidate();
			}
		}
		addPart_1.Dispose();
		method_81();
		if (flag)
		{
			SetNestingResult(cancelled: false, outOfSheet, timeSpan_0);
		}
	}

	private void method_61()
	{
		if (camCanvas == null || camCanvas.PartsCollection.Count == 0 || !camCanvas.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is SinglePartInfo).Cast<SinglePartInfo>().ToList()
			.Any((SinglePartInfo singlePartInfo_0) => singlePartInfo_0.RemainingParts > 0))
		{
			return;
		}
		btnAutonestRemaningShape.IsEnabled = false;
		ibusyIndicator_1.IsBusy = true;
		camCanvas.IsAddPart = true;
		this.list_1 = new List<string>();
		camCanvas.SelectedPanel = SelectedPanel;
		camCanvas.SaveShapesToMultiSheetDirectory();
		Path.GetFileNameWithoutExtension(SheetHelper.GetFileName());
		camCanvas.MultiSheetFileNames.ForEach((string string_1) =>
		{
			string item = SheetHelper.TakeSheetBackup(camCanvas, string_1);
			this.list_1.Add(item);
		});
		method_161();
		NestingHelper.ResetClass();
		camCanvas.DisableMouseMove();
		method_146(cadCanvas.ConfigurationSettings.CurrentLanguage);
		List<CAMShapeTool> list_0 = new List<CAMShapeTool>();
		List<NestingShapeGroup> list_1 = new List<NestingShapeGroup>();
		TaskScheduler taskScheduler_0 = TaskScheduler.FromCurrentSynchronizationContext();
		if (camCanvas.PartsCollection.Count <= 0)
		{
			return;
		}
		Task.Factory.StartNew(() =>
		{
			foreach (IPartInfo item2 in camCanvas.PartsCollection)
			{
				if (item2 is SinglePartInfo)
				{
					SinglePartInfo singlePartInfo = item2 as SinglePartInfo;
					if (!singlePartInfo.Exclude && singlePartInfo.RemainingParts != 0)
					{
						CAMShapeTool cAMShapeTool = singlePartInfo.Part.Clone() as CAMShapeTool;
						cAMShapeTool.Data = singlePartInfo.Data;
						Configuration configurationSettings = camCanvas.ConfigurationSettings;
						double num = configurationSettings.SheetHeight - configurationSettings.SheetTopMargin - configurationSettings.SheetBottomMargin - configurationSettings.CuttingOffset;
						double num2 = configurationSettings.SheetWidth - configurationSettings.SheetLeftMargin - configurationSettings.SheetRightMargin - configurationSettings.CuttingOffset;
						cAMShapeTool = NestingHelper.GetBestRotation(cAMShapeTool, num2, num);
						NestingShapeGroup item = new NestingShapeGroup(cAMShapeTool, singlePartInfo.RemainingParts);
						list_1.Add(item);
						for (int i = singlePartInfo.NestedParts; i < singlePartInfo.TotalParts; i++)
						{
							list_0.Add(cAMShapeTool);
						}
					}
				}
			}
		}).ContinueWith((Task task_0) =>
		{
			if (list_0.Count == 0)
			{
				Dispatcher.EnsureUIThreadSync(() =>
				{
					ibusyIndicator_1.IsBusy = false;
					btnAutonestRemaningShape.IsEnabled = true;
				});
			}
			else
			{
				Dispatcher.EnsureUIThreadSync(() =>
				{
					method_326();
				});
				Stopwatch stopwatch = new Stopwatch();
				nestingTaskContext_0 = new NestingTaskContext(taskScheduler_0);
				nestingTaskContext_0.NestingProgressChanged += method_56;
				nestingTaskContext_0.NestingCompleted += method_64;
				nestingTaskContext_0.NestingErrorOccured += method_55;
				nestingTaskContext_0.NestingCompletedEventArg = new NestingTaskContext.NestingCompletedEventArgument(list_0, stopwatch);
				nestingTaskContext_0.OnResetProgressBar += () =>
				{
					Dispatcher.EnsureUIThreadSync(() =>
					{
						ibusyIndicator_1.Reset();
					});
				};
				camCanvas.isManualNesting = false;
				ibusyIndicator_1.OnCancel -= ibusyIndicator_1_OnCancel;
				ibusyIndicator_1.OnCancel += ibusyIndicator_1_OnCancel;
				stopwatch.Start();
				nestingTaskContext_0.StartNestingTask(() =>
				{
					NestingAlgorithmHelper.GetQuickNestingAlgorithmV6().StartNestingMain(list_1, list_0, camCanvas, nestingTaskContext_0);
				});
			}
		});
	}

	private void method_62(TimeSpan timeSpan_0)
	{
		bool_1 = false;
		method_134(bool_6: true);
		method_161();
		camCanvas.EnableMouseMove();
		if (!Directory.Exists(ApplicationExtensions.MultiSheetDirectory()))
		{
			return;
		}
		bool flag = !camCanvas.isManualNesting;
		if (!camCanvas.isManualNesting && camCanvas.IsCancelNesting)
		{
			camCanvas.DataModel.DeleteAllObject();
			camCanvas.MultiSheetFileNames.ForEach(File.Delete);
			camCanvas.MultiSheetFileNames.Clear();
			if (camCanvas.IsAddPart)
			{
				camCanvas.MultiSheetFileNames.AddRange(list_1);
				camCanvas.CurrentSheetIndex = 0;
				SheetHelper.LoadSheetToCanvas(list_1[camCanvas.CurrentSheetIndex], camCanvas);
			}
		}
		else if (list_1 != null)
		{
			list_1.ForEach(File.Delete);
			list_1.Clear();
		}
		List<string> list_0 = camCanvas.MultiSheetFileNames.ToList();
		Dispatcher.Invoke(() =>
		{
			pnlMultiSheet.Children.Clear();
			if (list_0.Count == 0)
			{
				Configuration configuration = Configuration.GetConfiguration();
				System.Windows.Size size_ = new System.Windows.Size(configuration.SheetWidth, configuration.SheetHeight);
				method_72(size_);
				method_77(pnlMultiSheet.Children[0] as UcSheetInfo);
			}
			else
			{
				method_73(list_0.ToArray());
				if (list_0.Count > 0)
				{
					pnlMultiSheet.IsVisible = true;
				}
			}
		});
		foreach (IPartInfo item in camCanvas.PartsCollection)
		{
			if (item is SinglePartInfo)
			{
				SinglePartInfo singlePartInfo = item as SinglePartInfo;
				singlePartInfo.NestedParts += singlePartInfo.RemainingParts;
			}
		}
		if (!flag && !camCanvas.IsAddPart)
		{
			method_66();
		}
		if (flag && camCanvas.IsCancelNesting)
		{
			camCanvas.IsCancelNesting = false;
			method_161();
			SetNestingResult(cancelled: true);
		}
		else if (flag)
		{
			SetNestingResult(cancelled: false, elapsed: timeSpan_0);
		}
	}

	private void method_63(Dictionary<SinglePartInfo, int> dictionary_1, NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
	{
		bool_1 = false;
		method_134(bool_6: true);
		method_161();
		camCanvas.EnableMouseMove();
		if (!Directory.Exists(ApplicationExtensions.MultiSheetDirectory()))
		{
			return;
		}
		bool flag = !camCanvas.isManualNesting;
		if (!camCanvas.isManualNesting && camCanvas.IsCancelNesting)
		{
			camCanvas.DataModel.DeleteAllObject();
			camCanvas.MultiSheetFileNames.ForEach(File.Delete);
			camCanvas.MultiSheetFileNames.Clear();
			if (camCanvas.IsAddPart)
			{
				camCanvas.MultiSheetFileNames.AddRange(list_1);
				camCanvas.CurrentSheetIndex = 0;
				SheetHelper.LoadSheetToCanvas(list_1[camCanvas.CurrentSheetIndex], camCanvas);
				DistanceBwShapes = camCanvas.ConfigurationSettings.DistanceBetweenShapes.ToString();
				if (dictionary_0 != null && dictionary_0.Count > 0)
				{
					foreach (KeyValuePair<SinglePartInfo, int> item in dictionary_0)
					{
						item.Key.NestedParts = item.Value;
					}
					dictionary_0.Clear();
				}
			}
		}
		else if (list_1 != null)
		{
			list_1.ForEach(File.Delete);
			list_1.Clear();
		}
		List<string> list_0 = camCanvas.MultiSheetFileNames.ToList();
		Dispatcher.Invoke(() =>
		{
			pnlMultiSheet.Children.Clear();
			if (list_0.Count == 0)
			{
				Configuration configuration = Configuration.GetConfiguration();
				System.Windows.Size size_ = new System.Windows.Size(configuration.SheetWidth, configuration.SheetHeight);
				method_72(size_);
				method_77(pnlMultiSheet.Children[0] as UcSheetInfo);
			}
			else
			{
				method_73(list_0.ToArray());
				if (list_0.Count > 0)
				{
					pnlMultiSheet.IsVisible = true;
				}
			}
		});
		if (!nestingCompletedEventArgument_0.IsOutOfSheet && !camCanvas.IsCancelNesting)
		{
			foreach (IPartInfo ipartInfo_0 in camCanvas.PartsCollection)
			{
				if (ipartInfo_0 is SinglePartInfo)
				{
					KeyValuePair<SinglePartInfo, int> keyValuePair = dictionary_1.SingleOrDefault((KeyValuePair<SinglePartInfo, int> keyValuePair_0) => keyValuePair_0.Key.Data.Equals(ipartInfo_0.Data, StringComparison.InvariantCultureIgnoreCase));
					if (keyValuePair.Key != null)
					{
						ipartInfo_0.NestedParts += keyValuePair.Value;
					}
				}
			}
		}
		if (!flag)
		{
			List<TextMarkTool> remanantMarkingTexts = camCanvas.RemanantMarkingTexts;
			if (!camCanvas.IsAddPart)
			{
				method_66();
			}
			camCanvas.RemanantMarkingTexts = remanantMarkingTexts;
			if (!camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
			{
				camCanvas.DataModel.ActiveLayer.IsDirty = true;
				camCanvas.DoInvalidate();
			}
		}
		if (flag && camCanvas.IsCancelNesting)
		{
			camCanvas.IsCancelNesting = false;
			method_161();
			SetNestingResult(cancelled: true);
		}
		else if (flag)
		{
			camWorkspaceChanged = true;
			SetNestingResult(cancelled: false, nestingCompletedEventArgument_0.IsOutOfSheet,
				nestingCompletedEventArgument_0.StopWatch.Elapsed);
		}
	}

	private void method_64(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
	{
		ibusyIndicator_1.IsBusy = false;
		if (nestingCompletedEventArgument_0.AddedCamShapes is List<CAMShapeTool> list)
		{
			nestingCompletedEventArgument_0.StopWatch.Stop();
			Dictionary<SinglePartInfo, int> dictionary_0 = PartPanelHelper.GetSinglePartInfosFromCamShapes(list, camCanvas);
			camCanvas.EnableMouseMove();
			camBusyIndicator.Dispatcher.EnsureUIThread(() =>
			{
				method_63(dictionary_0, nestingCompletedEventArgument_0);
				btnAutonestRemaningShape.IsEnabled = true;
			}, DispatcherPriority.Send);
		}
	}

	private void method_65(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
	{
		ibusyIndicator_1.IsBusy = false;
		if (nestingCompletedEventArgument_0.AddedCamShapes is List<CAMShapeTool> list)
		{
			nestingCompletedEventArgument_0.StopWatch.Stop();
			Dictionary<SinglePartInfo, int> dictionary_0 = PartPanelHelper.GetSinglePartInfosFromCamShapes(list, camCanvas);
			camCanvas.EnableMouseMove();
			camBusyIndicator.Dispatcher.EnsureUIThread(() =>
			{
				method_63(dictionary_0, nestingCompletedEventArgument_0);
			});
		}
	}

	private static CAMShapeTool smethod_2(string string_1)
	{
		List<IDrawObject> list = WPFStaticCanvas.OpenFile(string_1);
		list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension);
		return new CAMShapeTool(list);
	}

	private void method_66()
	{
		camCanvas.ClearAllExceptInformerLayer();
		WPFManualNesting.ClearAll();
		WPFManualNesting.SetCommand(camCanvas);
		WPFManualNesting.SetSheetRectange(camCanvas);
	}

	private void method_67(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode != CommonEnums.eApplicationMode.CAD)
		{
			Configuration configuration = Configuration.GetConfiguration();
			NewSheetInputParam newSheetInputParam = new NewSheetInputParam();
			newSheetInputParam.Height = configuration.SheetHeight;
			newSheetInputParam.Width = configuration.SheetWidth;
			NewSheetInputParam gparam_ = newSheetInputParam;
			gparam_ = DialogHelper.GetDialogInputV2(gparam_, bool_0: false, (string)FindResource("AddSheet"));
			if (gparam_ != null)
			{
				method_68(gparam_.SelectedStockSheetInfo, gparam_.Width, gparam_.Height);
			}
		}
	}

	private void btnStockManagment_Click(object sender, RoutedEventArgs e)
	{
		FrmStockSheetSelection frmStockSheetSelection = new FrmStockSheetSelection();
		DialogHelper.ShowAvaloniaDialog(this, frmStockSheetSelection);
		if (frmStockSheetSelection.Accepted)
		{
			StockSheetInfo selectedStockSheetInfo = frmStockSheetSelection.SelectedStockSheetInfo;
			method_68(selectedStockSheetInfo, selectedStockSheetInfo.Width, selectedStockSheetInfo.Height);
			camCanvas.DoInvalidate();
		}
	}

	private void method_68(StockSheetInfo stockSheetInfo_0, double double_5, double double_6)
	{
		method_78();
		StockManager.RemoveSelection();
		camCanvas.StockSheetId = -1;
		camCanvas.IsStockSheetQtyUpdated = false;
		if (stockSheetInfo_0 != null)
		{
			StockManager.SelectedSheetInfo = stockSheetInfo_0;
		}
		System.Windows.Size empty = System.Windows.Size.Empty;
		empty = ((stockSheetInfo_0 == null) ? new System.Windows.Size(double_5, double_6) : new System.Windows.Size(stockSheetInfo_0.Width, stockSheetInfo_0.Height));
		camCanvas.SetSizeOfCanvas(empty);
		Configuration.ReadAndUpdateLastJobConfig();
		UcSheetInfo ucSheetInfo = method_71();
		camWorkspaceChanged = true;
		ucSheetInfo.SheetSize = new SteelsCAM.DrawingGeometry.SizeF(empty.Width, empty.Height);
		method_79(ucSheetInfo);
		camCanvas.RebuildCanvasGeometry();
		camCanvas.CalculateRemnantSheetArea();
		list_0.Clear();
		StockManager.RemoveSelection();
		method_17();
	}

	private void method_69(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD || SelectedPanel == null || pnlMultiSheet.Children.Count == 0)
		{
			return;
		}
		int count = bool_0 ? list_0.Append(SelectedPanel).Distinct().Count() : 1;
		bool multiple = count > 1;
		string target = string.Format(CultureInfo.CurrentUICulture,
			(string)FindResource(multiple ? "CamDeleteSheetCount" : "CamDeleteSheetIndex"),
			multiple ? count : pnlMultiSheet.Children.IndexOf(SelectedPanel) + 1);
		string prompt = camCanvas.GetUIMessage(multiple ? "DELETE_SHEETS_ARE_YOU_SURE" : "DELETE_SHEET_ARE_YOU_SURE");
		string title = camCanvas.GetUIMessage(multiple ? "DELETE_SHEETS" : "DELETE_SHEET");
		if (Common.ShowMessage(this, prompt + Environment.NewLine + target, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
			!= System.Windows.Forms.DialogResult.Yes)
		{
			return;
		}
		CommonCutLeadPatternSelectionHelper.DeleteCommonCutPattern(camCanvas, camCanvas.GetCurrentCamShapes());
		camWorkspaceChanged = true;
		if (bool_0)
		{
			foreach (UcSheetInfo item in list_0)
			{
				SheetHelper.LoadSheet(item.Name, out var sheetInfo_);
				List<CAMShapeTool> list = sheetInfo_.ActiveLayer.Objects.Cast<CAMShapeTool>().ToList();
				for (int i = 0; i < list.Count; i++)
				{
					CAMShapeTool cAMShapeTool = list[i];
					string text = Convert.ToString(cAMShapeTool.Data);
					IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
					if (partInfoFromData != null)
					{
						if (partInfoFromData.NestedParts != 0)
						{
							partInfoFromData.UpdateNestedPartQuantity(-1, sheetInfo_.ReplicationCount);
						}
						continue;
					}
					return;
				}
				pnlMultiSheet.Children.Remove(item);
				camCanvas.MultiSheetFileNames.Remove(item.Name);
				FileManager.DeleteFile(item.Name);
			}
			pnlMultiSheet.Children.Remove(SelectedPanel);
			camCanvas.MultiSheetFileNames.Remove(SelectedPanel.Name);
			FileManager.DeleteFile(SelectedPanel.Name);
			camCanvas_OnManualNestingPartRemoved(camCanvas.GetCurrentCamShapes(), null);
			camCanvas.ClearAll();
			list_0 = new List<UcSheetInfo>();
			bool_0 = false;
		}
		else
		{
			pnlMultiSheet.Children.Remove(SelectedPanel);
			camCanvas.MultiSheetFileNames.Remove(SelectedPanel.Name);
			FileManager.DeleteFile(SelectedPanel.Name);
			camCanvas_OnManualNestingPartRemoved(camCanvas.GetCurrentCamShapes(), null);
			camCanvas.ClearAll();
		}
		if (pnlMultiSheet.Children.Count == 0)
		{
			Configuration configuration = Configuration.GetConfiguration();
			System.Windows.Size size_ = new System.Windows.Size(configuration.SheetWidth, configuration.SheetHeight);
			UcSheetInfo ucSheetInfo = method_72(size_);
			ucSheetInfo.IsSelected = true;
			method_77(ucSheetInfo);
			camCanvas.RebuildCanvasGeometry();
			camCanvas.CalculateRemnantSheetArea();
		}
		else
		{
			UcSheetInfo ucSheetInfo_ = pnlMultiSheet.Children[pnlMultiSheet.Children.Count - 1] as UcSheetInfo;
			method_70(ucSheetInfo_);
			method_81();
		}
	}

	private void method_70(UcSheetInfo ucSheetInfo_1)
	{
		camWorkspaceChanged |= camCanvas.DataModel.UndoRedoBuffer.Dirty;
		if (SheetHelper.LoadSheetToCanvas(ucSheetInfo_1.Name, camCanvas))
		{
			camCanvas.DataModel.UndoRedoBuffer.Dirty = false;
			WPFManualNesting.SetSheetRectange(camCanvas);
			ucSheetInfo_1.IsSelected = true;
			SelectedPanel = ucSheetInfo_1;
			camCanvas.SelectedPanel = SelectedPanel;
			camCanvas.CurrentSheetName = SelectedPanel.Name;
			camCanvas.RebuildCanvasGeometry();
			camCanvas.CalculateRemnantSheetArea();
		}
	}

	private UcSheetInfo method_71()
	{
		camCanvas.ClearAll();
		camCanvas.CurrentSheetReplicateCount = 1;
		camCanvas.InitNewSheet();
		camCanvas.SetDefaultOriginPoint();
		string fileName = SheetHelper.GetFileName();
		SheetHelper.SaveEmptyObjectsToFile(fileName, camCanvas);
		UcSheetInfo ucSheetInfo = new UcSheetInfo(fileName, ref camCanvas);
		method_74(ucSheetInfo, fileName);
		pnlMultiSheet.Children.Add(ucSheetInfo);
		ucSheetInfo.SetDynamicSheetImage();
		return ucSheetInfo;
	}

	private UcSheetInfo method_72(System.Windows.Size size_0)
	{
		string fileName = SheetHelper.GetFileName();
		SheetHelper.SaveEmptyObjectsToFile(fileName, new System.Drawing.SizeF((float)size_0.Width, (float)size_0.Height));
		UcSheetInfo ucSheetInfo = new UcSheetInfo(fileName, ref camCanvas);
		method_74(ucSheetInfo, fileName);
		pnlMultiSheet.Children.Add(ucSheetInfo);
		ucSheetInfo.SetDynamicSheetImage();
		return ucSheetInfo;
	}

	private void method_73(string[] string_1)
	{
		for (int i = 0; i < string_1.Length; i++)
		{
			string text = string_1[i];
			UcSheetInfo ucSheetInfo = new UcSheetInfo(text, ref camCanvas);
			method_74(ucSheetInfo, text);
			if (!string.IsNullOrEmpty(camCanvas.CurrentSheetName) && text == camCanvas.CurrentSheetName)
			{
				SelectedPanel = ucSheetInfo;
				ucSheetInfo.IsSelected = true;
			}
			else if (camCanvas.isManualNesting && !camCanvas.IsAddPart && i == string_1.Length - 1)
			{
				SelectedPanel = ucSheetInfo;
				ucSheetInfo.IsSelected = true;
			}
			pnlMultiSheet.Children.Add(ucSheetInfo);
		}
		camCanvas.SelectedPanel = SelectedPanel;
		SelectedPanel.SetDynamicSheetImage();
	}

	private void method_74(UcSheetInfo ucSheetInfo_1, string string_1)
	{
		if (ucSheetInfo_1 != null)
		{
			ucSheetInfo_1.Name = string_1;
			ucSheetInfo_1.SheetSelected += method_76;
			ucSheetInfo_1.SheetDragEnter += method_83;
			ucSheetInfo_1.SheetDragDrop += method_82;
			ucSheetInfo_1.SheetRepeatCountChanged += method_75;
		}
	}

	private void method_75(UcSheetInfo ucSheetInfo_1)
	{
		if (SelectedPanel == ucSheetInfo_1)
		{
			List<CAMShapeTool> list = camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().Distinct(new CAMShapeIDComparer()).ToList();
			int sheetRepeatCount = ucSheetInfo_1.SheetRepeatCount - camCanvas.CurrentSheetReplicateCount;
			camWorkspaceChanged |= sheetRepeatCount != 0;
			using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Func<IDrawObject, bool> func = null;
					CAMShapeTool camshapeTool_0 = enumerator.Current;
					IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(camshapeTool_0.Data.ToString(), camCanvas);
					List<IDrawObject> drawingObjects = camCanvas.DataModel.DrawingObjects;
					func = (IDrawObject idrawObject_0) => idrawObject_0.Id == camshapeTool_0.Id;
					int quantity = drawingObjects.Where(func).Count();
					partInfoFromData?.UpdateNestedPartQuantity(quantity, sheetRepeatCount);
				}
			}
			camCanvas.CurrentSheetReplicateCount = ucSheetInfo_1.SheetRepeatCount;
			camCanvas.UpdateShapesToMultiSheetDirectory();
		}
		else
		{
			if (!SheetHelper.LoadSheet(ucSheetInfo_1.Name, out var sheetInfo_))
			{
				return;
			}
			int sheetRepeatCount2 = ucSheetInfo_1.SheetRepeatCount - sheetInfo_.ReplicationCount;
			List<CAMShapeTool> allCamShapes = sheetInfo_.GetAllCamShapes();
			List<CAMShapeTool> list2 = allCamShapes.Distinct(new CAMShapeIDComparer()).ToList();
			using (List<CAMShapeTool>.Enumerator enumerator2 = list2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Func<CAMShapeTool, bool> func2 = null;
					CAMShapeTool camshapeTool_1 = enumerator2.Current;
					IPartInfo partInfoFromData2 = PartPanelHelper.GetPartInfoFromData(camshapeTool_1.Data.ToString(), camCanvas);
					func2 = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id;
					int quantity2 = allCamShapes.Where(func2).Count();
					partInfoFromData2?.UpdateNestedPartQuantity(quantity2, sheetRepeatCount2);
				}
			}
			sheetInfo_.ReplicationCount = ucSheetInfo_1.SheetRepeatCount;
			camWorkspaceChanged |= sheetRepeatCount2 != 0;
			SheetHelper.SaveSheet(sheetInfo_);
		}
	}

	private void method_76(UcSheetInfo ucSheetInfo_1, Avalonia.Input.KeyModifiers modifiers)
	{
		if (ucSheetInfo_1 == null)
		{
			return;
		}
		camCanvas.CrossSheetCommandHelper = null;
		if ((modifiers & Avalonia.Input.KeyModifiers.Control) == 0)
		{
			bool_0 = false;
			list_0.Clear();
			method_77(ucSheetInfo_1);
		}
		else if (ucSheetInfo_1 == SelectedPanel)
		{
			if (pnlMultiSheet.Children.Count != 1)
			{
				ucSheetInfo_1.IsSelected = false;
				UcSheetInfo ucSheetInfo;
				if (list_0.Count > 0)
				{
					ucSheetInfo = list_0.Last();
					list_0.Remove(ucSheetInfo);
				}
				else
				{
					ucSheetInfo = pnlMultiSheet.Children[pnlMultiSheet.Children.Count - 1] as UcSheetInfo;
				}
				method_70(ucSheetInfo);
				method_81();
				camCanvas.DoInvalidate();
			}
		}
		else if (list_0.Contains(ucSheetInfo_1))
		{
			list_0.Remove(ucSheetInfo_1);
			ucSheetInfo_1.IsSelected = false;
			if (list_0.Count == 1)
			{
				method_79(list_0[0]);
			}
		}
		else
		{
			list_0.Add(ucSheetInfo_1);
			ucSheetInfo_1.IsSelected = true;
			bool_0 = true;
		}
	}

	private void method_77(UcSheetInfo ucSheetInfo_1)
	{
		method_78();
		method_79(ucSheetInfo_1);
		if (camCanvas.ViewPortSP.X <= 0.0)
		{
			CamVruler.ForceRulerReDraw();
			CamVruler.InvalidateVisual();
		}
		if (camCanvas.ViewPortSP.Y >= 0.0)
		{
			CamHruler.ForceRulerReDraw();
			CamHruler.InvalidateVisual();
		}
		camCanvas.CalculateRemnantSheetArea();
		camCanvas.ClearStatusBarMessage();
	}

	private void method_78()
	{
		camWorkspaceChanged |= camCanvas.DataModel.UndoRedoBuffer.Dirty;
		if (SelectedPanel != null)
		{
			SelectedPanel.IsSelected = false;
		}
		List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
		for (int i = 0; i < currentCamShapes.Count; i++)
		{
			CAMShapeTool cAMShapeTool = currentCamShapes[i];
			if (camCanvas.MCommandHelper.CopyOfCAMShapes.Contains(cAMShapeTool))
			{
				camCanvas.DataModel.DeleteObject(cAMShapeTool);
			}
			cAMShapeTool.IsSelected = false;
		}
		if (WPFManualNesting.CurrentShape != null)
		{
			camCanvas.DataModel.DeleteObject(WPFManualNesting.CurrentShape);
		}
		camCanvas.DataModel.ClearAllRTree();
		camCanvas.SetCommand(CommonEnums.eCommandType.Select);
		SheetHelper.SaveSheet(camCanvas, SelectedPanel.Name);
		SelectedPanel.SetStaticSheetImage();
	}

	private void method_79(UcSheetInfo ucSheetInfo_1)
	{
		foreach (object child in pnlMultiSheet.Children)
		{
			UcSheetInfo ucSheetInfo = child as UcSheetInfo;
			ucSheetInfo.IsSelected = false;
		}
		SelectedPanel = ucSheetInfo_1;
		camCanvas.SelectedPanel = SelectedPanel;
		camCanvas.CurrentSheetName = SelectedPanel.Name;
		SelectedPanel.IsSelected = true;
		if (SheetHelper.LoadSheetToCanvas(SelectedPanel.Name, camCanvas))
		{
			camCanvas.DataModel.UndoRedoBuffer.Dirty = false;
			WPFManualNesting.SetSheetRectange(camCanvas);
			SelectedPanel.SheetRepeatCount = camCanvas.CurrentSheetReplicateCount;
			SelectedPanel.SetDynamicSheetImage();
			DistanceBwShapes = camCanvas.ConfigurationSettings.DistanceBetweenShapes.ToString();
			method_134(bool_6: true);
			method_81();
			camCanvas.DoInvalidate();
		}
	}

	private void method_80(object sender, UpdateSheetPreviewEventArgs e)
	{
		if (e.SheetIndexInPanel >= 0 && e.SheetIndexInPanel < pnlMultiSheet.Children.Count && pnlMultiSheet.Children[e.SheetIndexInPanel] is UcSheetInfo ucSheetInfo)
		{
			ucSheetInfo.SetDynamicSheetImage();
		}
	}

	private void method_81()
	{
		gridSheetControlPanelPopup.IsOpen = false;
		gridSheetControlPanelPopup.IsInUse = false;
		if (!camCanvas.DataModel.InformerDrawingObjects.IsNullOrEmpty())
		{
			gridSheetControlPanelPopup.HorizontalOffset = camCanvasDxHost.ActualWidth - gridSheetControlPanel.ActualWidth - 10.0;
			gridSheetControlPanelPopup.VerticalOffset = camCanvasDxHost.ActualHeight / 2.0 - 86.0;
			gridSheetControlPanelPopup.IsOpen = true;
			gridSheetControlPanelPopup.IsInUse = true;
			if (double.IsNaN(gridSheetControlPanelPopup.Height))
			{
				gridSheetControlPanelPopup.Height = gridSheetControlPanel.ActualHeight;
			}
			if (double.IsNaN(gridSheetControlPanelPopup.Width))
			{
				gridSheetControlPanelPopup.Width = gridSheetControlPanel.ActualWidth;
			}
		}
	}

	private void method_82(UcSheetInfo ucSheetInfo_1)
	{
		if (camCanvas.CrossSheetCommandHelper != null)
		{
			method_77(ucSheetInfo_1);
			camCanvas.CrossSheetCommandHelper = null;
		}
	}

	private void method_83(UcSheetInfo ucSheetInfo_1)
	{
		method_84(ucSheetInfo_1);
	}

	private void method_84(UcSheetInfo ucSheetInfo_1)
	{
		if (ucSheetInfo_1 != null && SelectedPanel.Name == ucSheetInfo_1.Name)
		{
			return;
		}
		if (SelectedPanel != null)
		{
			SelectedPanel.IsSelected = false;
		}
		if (camCanvas.CrossSheetCommandHelper == null)
		{
			camCanvas.CrossSheetCommandHelper = new CrossSheetCommands
			{
				OperationStatus = CrossSheetCommands.Status.InProgress,
				OriginSheetName = SelectedPanel.Name,
				ReplicationCount = camCanvas.CurrentSheetReplicateCount,
				Shapes = camCanvas.DataModel.SelectedObjects.ToList().ConvertAll((IDrawObject idrawObject_0) => (CAMShapeTool)idrawObject_0)
			};
		}
		else if (camCanvas.CrossSheetCommandHelper.OriginSheetName == ucSheetInfo_1.Name)
		{
			camCanvas.CrossSheetCommandHelper = null;
			camCanvas.SetCommand(CommonEnums.eCommandType.Select);
		}
		camCanvas.DataModel.RemoveSelectedObjects();
		SheetHelper.SaveSheet(camCanvas, SelectedPanel.Name);
		SelectedPanel.SetStaticSheetImage();
		SelectedPanel = ucSheetInfo_1;
		SelectedPanel.IsSelected = true;
		camCanvas.ClearObjectsWithoutSelection();
		if (SheetHelper.LoadSheetToCanvas(SelectedPanel.Name, camCanvas))
		{
			WPFManualNesting.SetSheetRectange(camCanvas);
			bool_1 = false;
			method_134(bool_6: true);
			camCanvas.DoInvalidate();
			SelectedPanel.SetDynamicSheetImage();
		}
	}

	private void camCanvas_OnManualNestingPartRemoved(object sender, EventArgs e)
	{
		if (sender == null)
		{
			return;
		}
		List<CAMShapeTool> list = (List<CAMShapeTool>)sender;
		int num = 0;
		while (true)
		{
			if (num < list.Count)
			{
				CAMShapeTool cAMShapeTool = list[num];
				string text = Convert.ToString(cAMShapeTool.Data);
				if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
				{
					IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
					if (partInfoFromData == null)
					{
						break;
					}
					if (partInfoFromData.NestedParts != 0)
					{
						partInfoFromData.UpdateNestedPartQuantity(-1, camCanvas.CurrentSheetReplicateCount);
					}
				}
				else
				{
					foreach (CAMShapeTool participantCamShape in cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes)
					{
						text = Convert.ToString(participantCamShape.Data);
						IPartInfo partInfoFromData2 = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
						if (partInfoFromData2 != null && partInfoFromData2.NestedParts != 0)
						{
							partInfoFromData2.UpdateNestedPartQuantity(-1, camCanvas.CurrentSheetReplicateCount);
						}
					}
				}
				num++;
				continue;
			}
			camCanvas.MCommandHelper.HandleCancelMove();
			WPFManualNesting.ClearAll();
			break;
		}
	}

	private void method_85(object sender, EventArgs e)
	{
		IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(WPFManualNesting.PartFile, camCanvas);
		if (partInfoFromData != null && partInfoFromData.NestedParts != partInfoFromData.TotalParts)
		{
			partInfoFromData.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
		}
		camCanvas.LstCamShapes = camCanvas.GetCamShapes().ToList();
		if (partInfoFromData.RemainingParts > 0)
		{
			method_48(partInfoFromData, bool_6: true);
			return;
		}
		WPFManualNesting.ClearAll();
		camCanvas.LstCamShapes.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.IsSelected = false;
		});
		method_161();
	}

	private void method_86(object sender, EventArgs e)
	{
		List<IDrawObject> list = camCanvas.DataModel.SelectedObjects.ToList();
		int num = 0;
		while (true)
		{
			if (num < list.Count)
			{
				CAMShapeTool cAMShapeTool = (CAMShapeTool)list[num];
				string text = Convert.ToString(cAMShapeTool.Data);
				IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
				if (partInfoFromData != null)
				{
					if (partInfoFromData.NestedParts != 0)
					{
						partInfoFromData.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
					}
					num++;
					continue;
				}
				break;
			}
			WPFManualNesting.ClearAll();
			break;
		}
	}

	private void method_87(object sender, EventArgs e)
	{
		if (sender == null)
		{
			return;
		}
		List<CAMShapeTool> list = (List<CAMShapeTool>)sender;
		int num = 0;
		while (true)
		{
			if (num < list.Count)
			{
				CAMShapeTool cAMShapeTool = list[num];
				string text = Convert.ToString(cAMShapeTool.Data);
				IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(text, camCanvas);
				if (partInfoFromData != null)
				{
					partInfoFromData.UpdateNestedPartQuantity(1, camCanvas.CurrentSheetReplicateCount);
					num++;
					continue;
				}
				break;
			}
			WPFManualNesting.ClearAll();
			break;
		}
	}

	private void stbtnMagnifier_Click(object sender, RoutedEventArgs e)
	{
		magnifier.ZoomFactor = 0.1;
		if (stbtnMagnifier.IsChecked == true)
		{
			magnifier.Visibility = Visibility.Visible;
		}
		else
		{
			magnifier.Visibility = Visibility.Hidden;
		}
	}

	private void CamZoomControl_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (stbtnMagnifier.IsChecked == true)
		{
			magnifier.Visibility = Visibility.Visible;
		}
		object target = typeof(KeyboardNavigation).InvokeMember("Current", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetProperty, null, null, null);
		object obj = typeof(KeyboardNavigation).InvokeMember("GetActiveElement", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, target, new object[1] { zoomControl });
		if (obj is IInputElement element)
		{
			Keyboard.Focus(element);
		}
		else if (ucDrawingInputControlBase_0 != null)
		{
			Keyboard.Focus(ucDrawingInputControlBase_0);
		}
		else
		{
			Keyboard.Focus(e.Source as IInputElement);
		}
	}

	private void CamZoomControl_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
	{
		magnifier.Visibility = Visibility.Hidden;
	}

	private void btnAutoToolPah_Click(object sender, RoutedEventArgs e)
	{
		if (!method_317())
		{
			return;
		}
		CommonEnums.SheetOperationMode selectedSheetOperationMode = ToolPathDialogWindow.GetSelectedSheetOperationMode(this);
		if (selectedSheetOperationMode == CommonEnums.SheetOperationMode.Cancel)
		{
			return;
		}
		using (new OverrideCursor(camCanvas.GetHourGlassCursor()))
		{
			method_1(new AutoToolPathCommand(selectedSheetOperationMode));
			CurrentCommand.Execute();
			bool_1 = true;
			method_134(bool_6: true);
			method_161();
		}
	}

	private void btnManualCutOrer_Click(object sender, RoutedEventArgs e)
	{
		method_2(new ManualToolPathCommand
		{
			CurrentOperationStatus = CommandEnums.CommandStatus.ManualCuttingOrder
		}, CommonEnums.eShape.LeadInLeadOut);
		bool_1 = true;
		method_134(bool_6: true);
		LeadHelper.InitializeLeadValidationParameters(camCanvas);
	}

	private void btnManualPartCutOrer_Click(object sender, RoutedEventArgs e)
	{
		method_2(new ManuallyAutoToolPathForPartCommand
		{
			CurrentOperationStatus = CommandEnums.CommandStatus.ManuallyAutotoolpathForPart
		}, CommonEnums.eShape.LeadInLeadOut);
		bool_1 = true;
		method_134(bool_6: true);
		LeadHelper.InitializeLeadValidationParameters(camCanvas);
	}

	private void btnManualCommonCutPartCutOrer_Click(object sender, RoutedEventArgs e)
	{
		method_2(new ManualCommonCutCuttingOrderCommand(), CommonEnums.eShape.LeadInLeadOut);
		bool_1 = true;
		method_134(bool_6: true);
	}

	private void btnAutoCommonCutPartCutOrer_Click(object sender, RoutedEventArgs e)
	{
		method_1(new AutoCommonCutPartCuttingCommand());
		CurrentCommand.Execute();
		bool_1 = true;
		method_134(bool_6: true);
	}

	private void btnDeleteLoop_Click(object sender, RoutedEventArgs e)
	{
		camCanvas.ClearStatusBarMessage();
		method_1(new DeleteLoopCommand());
	}

	private void btnDeleteLoops_Click(object sender, RoutedEventArgs e)
	{
		camCanvas.ClearStatusBarMessage();
		method_1(new DeleteLoopAllCommand());
		CurrentCommand.Execute();
	}

	private void btnManualLoop_Click(object sender, RoutedEventArgs e)
	{
		method_1(new ManualLoopCommand());
		CurrentCommand.Execute();
		bool_1 = true;
		method_134(bool_6: true);
	}

	private void btnAutoLoop_Click(object sender, RoutedEventArgs e)
	{
		camCanvas.ClearStatusBarMessage();
		method_1(new AutoLoopCommand());
		CurrentCommand.Execute();
		bool_1 = true;
		method_134(bool_6: true);
	}

	private void btnModifyLoop_Click(object sender, RoutedEventArgs e)
	{
		camCanvas.ClearStatusBarMessage();
		method_1(new ModifyLoopCommand());
		CurrentCommand.Execute();
	}

	private void btnCleanToolPath_Click(object sender, RoutedEventArgs e)
	{
		if (!camCanvas.ToolPath.Any())
		{
			return;
		}
		CommonEnums.SheetOperationMode selectedSheetOperationMode = ToolPathDialogWindow.GetSelectedSheetOperationMode(this);
		if (selectedSheetOperationMode == CommonEnums.SheetOperationMode.Cancel)
		{
			return;
		}
		using (new OverrideCursor(camCanvas.GetHourGlassCursor()))
		{
			method_1(new ClearToolPathCommand(selectedSheetOperationMode));
			CurrentCommand.Execute();
			bool_1 = false;
			method_134(bool_6: true);
			LeadHelper.InitializeLeadValidationParameters(camCanvas);
		}
	}

	private void btnToolPathCuttingStrategy_Click(object sender, RoutedEventArgs e)
	{
		if (!method_317())
		{
			return;
		}
		CommonEnums.CuttingPathStragtegyMode selectedStrategyOperationMode = ToolPathCuttingPathStrategyWindow.GetSelectedStrategyOperationMode(this);
		if (selectedStrategyOperationMode == CommonEnums.CuttingPathStragtegyMode.Cancel)
		{
			return;
		}
		using (new OverrideCursor(camCanvas.GetHourGlassCursor()))
		{
			method_1(new CuttingPathStrategyCommand(selectedStrategyOperationMode));
			CurrentCommand.Execute();
			bool_1 = true;
			method_134(bool_6: true);
			method_161();
		}
	}

	private void btnRepeatOnIdenicalParts_Click(object sender, RoutedEventArgs e)
	{
		method_2(new RepeatLeadOnIdenticalPartsCommand(), CommonEnums.eShape.LeadInLeadOut);
		LeadHelper.InitializeLeadValidationParameters(camCanvas);
	}

	private void btnMoveLead_Click(object sender, RoutedEventArgs e)
	{
		camCanvas.SetCurrentOperationStatus(CommonEnums.eOperationStatus.MoveLeadInLeadOut);
		method_2(new MoveLeadCommand(), CommonEnums.eShape.LeadInLeadOut);
		LeadHelper.InitializeLeadValidationParameters(camCanvas);
	}

	private void btnModifyLead_Click(object sender, RoutedEventArgs e)
	{
		method_1(new ModifyLeadParentCommand());
	}

	private void method_88(object sender, RoutedEventArgs e)
	{
		if (cadCanvas != null)
		{
			btnShapeProperty_Click(cadCanvas, null);
		}
	}

	private void btnSelectBevelEdge_Click(object sender, RoutedEventArgs e)
	{
		if (camCanvas != null)
		{
			if (!(camCanvas.CurrentCommand is SelectCommand))
			{
				method_1(new SelectCommand());
			}
			else if (camCanvas.CurrentCommand is SelectCommand || camCanvas.CurrentCommand is CutEdgeNotCutEdgeCommandV2)
			{
				(camCanvas.CurrentCommand as SelectCommand).ParentCommand = null;
			}
			camCanvas.IsBevelEdgeSelectionModeOn = !camCanvas.IsBevelEdgeSelectionModeOn;
		}
	}

	private void method_89(CAMShapeTool camshapeTool_0)
	{
		if (camshapeTool_0 == null)
		{
			return;
		}
		List<IDrawObject> list = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId().ToList();
		foreach (CloseShapeTool item in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ToList())
		{
			list.AddRange(item.CloseShapeParam.DrawingObjects.CloneWithSameId().ToList());
		}
		CurrentAppMode = CommonEnums.eApplicationMode.CAD;
		ApplicationInfo.ApplicationMode = CurrentAppMode;
		method_316(CurrentAppMode);
		cadCanvas.DataModel.DeleteAllObject();
		cadCanvas.DataModel.UndoRedoBuffer.Clear();
		if (!list.IsNullOrEmpty())
		{
			list.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.IsSelected = false;
			});
			cadCanvas.SetShapes(list, bool_6: false);
		}
		method_17();
		cadCanvas.DoInvalidate();
	}

	private void btnModifyLeadWithDialog_Click(object sender, RoutedEventArgs e)
	{
		method_1(new ModifyLeadWithDialogBoxOnCanvasCommand());
	}

	private void btnDeleteLead_Click(object sender, RoutedEventArgs e)
	{
		DeleteLeadInLeadOutCommand deleteLeadInLeadOutCommand = new DeleteLeadInLeadOutCommand();
		deleteLeadInLeadOutCommand.CurrentOperationStatus = CommandEnums.CommandStatus.DeleteLeadsAndAutoGenerate;
		DeleteLeadInLeadOutCommand icommand_ = deleteLeadInLeadOutCommand;
		method_2(icommand_, CommonEnums.eShape.LeadInLeadOut);
	}

	private void MainWindow1_DragEnter(object sender, System.Windows.DragEventArgs e)
	{
		e.Effects = !IsPipeWorkspaceSelected && e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop)
			? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None;
	}

	private void MainWindow1_Drop(object sender, System.Windows.DragEventArgs e)
	{
		if (IsPipeWorkspaceSelected)
		{
			return;
		}
		if (e.Data.GetData(System.Windows.DataFormats.FileDrop) is string[] { Length: > 0 } files)
			OpenDroppedFile(files[0]);
	}

	private void OpenDroppedFile(string text)
	{
		if (File.Exists(text))
		{
			switch (Path.GetExtension(text).ToLower())
			{
			case ".dxf":
				method_150(text);
				break;
			case ".jpeg":
			case ".jpg":
			case ".gif":
			case ".png":
			case ".bmp":
				method_151(text);
				break;
			}
		}
	}

	private void btnRotateShape_Click(object sender, RoutedEventArgs e)
	{
		method_1(new RotateCommand(bool_4: true));
	}

	private void btnRotateWithAngle_Click(object sender, RoutedEventArgs e)
	{
		method_1(new RotateCommand(bool_4: false));
		CurrentCommand.Execute();
		method_161();
	}

	private void qabtnRotateWithAngleCAM_Click(object sender, RoutedEventArgs e)
	{
		if (!double.TryParse(LeftCamAngle.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double angle)
			|| double.IsNaN(angle) || double.IsInfinity(angle))
		{
			LeftCamAngleError.Visibility = Visibility.Visible;
			LeftCamAngle.Focus();
			return;
		}

		if (!camCanvas.ConfigurationSettings.RotationAngle.EqualsInPrecision4(angle))
		{
			camCanvas.ConfigurationSettings.RotationAngle = angle;
			Configuration.Save(camCanvas.ConfigurationSettings);
			Configuration.ReadAndUpdateLastJobConfig();
		}
		LeftCamAngleError.Visibility = Visibility.Collapsed;
		LeftRotateCam.IsDropDownOpen = false;
		method_1(new RotateCommand(bool_4: false));
		CurrentCommand.Execute();
		method_161();
	}

	private void method_90(object sender, RoutedEventArgs e)
	{
	}

	private void LeftCamAngle_Loaded(object sender, RoutedEventArgs e)
	{
		LeftCamAngle.Text = camCanvas.ConfigurationSettings.RotationAngle.ToString(CultureInfo.CurrentCulture);
		LeftCamAngleError.Visibility = Visibility.Collapsed;
	}

	private void LeftCamAngle_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Enter)
		{
			e.Handled = true;
			qabtnRotateWithAngleCAM_Click(sender, e);
		}
	}

	private void qabtnVMirrorCad_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnVMirrorCad);
		method_1(new MirrorCadCommand(CommonEnums.eFlipType.YFlip));
		CurrentCommand.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnVMirrorCad.HeaderResourceKey);
	}

	private void qabtnVMirror_Click(object sender, RoutedEventArgs e)
	{
		MirrorCommand mirrorCommand = new MirrorCommand(CommonEnums.eFlipType.XFlip);
		mirrorCommand.CurrentCanvas = camCanvas;
		mirrorCommand.Execute();
	}

	private void qabtnHMirror_Click(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode != CommonEnums.eApplicationMode.CAM && CurrentAppMode != CommonEnums.eApplicationMode.PipeCam)
		{
			method_1(new MirrorCadCommand(CommonEnums.eFlipType.YFlip));
			CurrentCommand.Execute();
		}
		else
		{
			MirrorCommand mirrorCommand = new MirrorCommand(CommonEnums.eFlipType.YFlip);
			mirrorCommand.CurrentCanvas = camCanvas;
			mirrorCommand.Execute();
		}
	}

	private void qabtnCopyAsArray_Click(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode != CommonEnums.eApplicationMode.CAM && CurrentAppMode != CommonEnums.eApplicationMode.PipeCam)
		{
			method_311(qabtnCopyAsArray);
			CopyAsArrayByOptionCadCommand icommand_ = new CopyAsArrayByOptionCadCommand();
			method_1(icommand_);
			CurrentCommand.Execute();
			cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnCopyAsArray.HeaderResourceKey);
		}
		else
		{
			CopyAsArrayCommand copyAsArrayCommand = new CopyAsArrayCommand();
			copyAsArrayCommand.OnManualNestingPartCopyAsArray += method_86;
			method_1(copyAsArrayCommand);
			CurrentCommand.Execute();
		}
	}

	private void qabtnMakeGroup_Click(object sender, RoutedEventArgs e)
	{
		MakePartGroupCommand icommand_ = new MakePartGroupCommand();
		method_1(icommand_);
		CurrentCommand.Execute();
		method_161();
	}

	private void qabtnChangeCuttingDirection_Click(object sender, RoutedEventArgs e)
	{
		camCanvas.ClearStatusBarMessage();
		method_1(new ToggleCuttingDirectionCommand());
		CurrentCommand.Execute();
		method_134(bool_6: true);
	}

	private void btnCommonCutByPattern_Click(object sender, RoutedEventArgs e)
	{
		CommonCutLeadPatternSelectionCommand icommand_ = new CommonCutLeadPatternSelectionCommand();
		method_1(icommand_);
		camCanvas.DataModel.RemoveSelectedObjects();
	}

	private void btnCommonCutByPatternPathRemove_Click(object sender, RoutedEventArgs e)
	{
		CommonCutLeadPatternRemoveCommand commonCutLeadPatternRemoveCommand = new CommonCutLeadPatternRemoveCommand(bool_4: false);
		method_1(commonCutLeadPatternRemoveCommand);
		commonCutLeadPatternRemoveCommand.Execute();
	}

	private void btnCommonCutByPatternRemove_Click(object sender, RoutedEventArgs e)
	{
		CommonCutLeadPatternRemoveCommand commonCutLeadPatternRemoveCommand = new CommonCutLeadPatternRemoveCommand(bool_4: true);
		method_1(commonCutLeadPatternRemoveCommand);
		commonCutLeadPatternRemoveCommand.Execute();
		method_1(new NoneCommand());
	}

	private void btnCommonCutExplode_Click(object sender, RoutedEventArgs e)
	{
		CommonCutBySelectionCommand commonCutBySelectionCommand = new CommonCutBySelectionCommand();
		method_1(commonCutBySelectionCommand);
		commonCutBySelectionCommand.ExplodeSelectedCommoncutShapes();
		method_1(new NoneCommand());
	}

	private void btnCommonCutBySelectionToolPath_Click(object sender, RoutedEventArgs e)
	{
		List<CommonEnums.OptionDialogTabs> list = new List<CommonEnums.OptionDialogTabs>();
		list.Add(CommonEnums.OptionDialogTabs.CuttingPathStrategyWithCommonCut);
		List<CommonEnums.OptionDialogTabs> list2 = list;
		FrmOptionDialog frmOptionDialog = new FrmOptionDialog(list2);
		frmOptionDialog.ShowDialog();
	}

	private void method_91(object sender, RoutedEventArgs e)
	{
		List<CommonEnums.OptionDialogTabs> list = new List<CommonEnums.OptionDialogTabs>();
		list.Add(CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy);
		list.Add(CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy);
		List<CommonEnums.OptionDialogTabs> list2 = list;
		FrmOptionDialog frmOptionDialog = new FrmOptionDialog(list2);
		frmOptionDialog.ShowDialog();
	}

	private void btnCommonCutBySelection_Click(object sender, RoutedEventArgs e)
	{
		CommonCutBySelectionCommand icommand_ = new CommonCutBySelectionCommand();
		method_1(icommand_);
		camCanvas.DataModel.RemoveSelectedObjects();
	}

	private void btnRectangularCommonCut_Click(object sender, RoutedEventArgs e)
	{
		RectangularCommonCutCommand rectangularCommonCutCommand = new RectangularCommonCutCommand();
		rectangularCommonCutCommand.AutoCommonCutEventHandler += method_92;
		method_1(rectangularCommonCutCommand);
		CurrentCommand.Execute();
	}

	private void btnCommonCut_Click(object sender, RoutedEventArgs e)
	{
		CommonCutCommand commonCutCommand = new CommonCutCommand();
		commonCutCommand.AutoCommonCutEventHandler += method_92;
		method_1(commonCutCommand);
		CurrentCommand.Execute();
	}

	private void method_92()
	{
		bool_1 = true;
		method_134(bool_6: true);
	}

	private void btnAutoCommonCut_Click(object sender, RoutedEventArgs e)
	{
		if (camCanvas.PartsCollection.Count == 0)
		{
			return;
		}
		CommonCutInput commonCutInput = new CommonCutInput();
		DialogHelper.ShowAvaloniaDialog(this, commonCutInput);
		if (commonCutInput.SelectedCommonCutType == CommonEnums.CommonCutType.None)
		{
			return;
		}
		Configuration configuration = Configuration.GetConfiguration();
		configuration.CommonCutStrategy = commonCutInput.SelectedCommonCutType;
		Configuration.Save(configuration);
		Configuration.ReadAndUpdateLastJobConfig();
		List<NestingShapeGroup> list = new List<NestingShapeGroup>();
		double distanceBetweenShapes = configuration.DistanceBetweenShapes;
		double sheetWidth = configuration.SheetWidth;
		double sheetHeight = configuration.SheetHeight;
		CommonEnums.CommonCutType selectedCommonCutType = commonCutInput.SelectedCommonCutType;
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		List<IPartInfo> list3 = new List<IPartInfo>();
		foreach (SinglePartInfo item3 in camCanvas.PartsCollection.OfType<SinglePartInfo>().ToList())
		{
			if (((IPartInfo)item3).RemainingParts < 2 || ((IPartInfo)item3).Exclude)
			{
				continue;
			}
			CAMShapeTool cAMShapeTool = ((IPartInfo)item3).Part as CAMShapeTool;
			if (((IPartInfo)item3).Data == null)
			{
				continue;
			}
			cAMShapeTool.Data = ((IPartInfo)item3).Data;
			AutomaticCommonCut automaticCommonCut = new AutomaticCommonCut();
			automaticCommonCut.CurrentCanvas = camCanvas;
			automaticCommonCut.SelectedCommonCutType = selectedCommonCutType;
			automaticCommonCut.ShapeToCommonCut = cAMShapeTool;
			AutomaticCommonCut automaticCommonCut2 = automaticCommonCut;
			automaticCommonCut2.Execute();
			if (automaticCommonCut2.CommonCutShape == null)
			{
				continue;
			}
			int num = ((IPartInfo)item3).RemainingParts / 2;
			CAMShapeTool commonCutShape = automaticCommonCut2.CommonCutShape;
			NestingHelper.AddRotationsToRealShapes(commonCutShape);
			NestingShapeGroup item = new NestingShapeGroup(commonCutShape, num, distanceBetweenShapes, new SteelsCAM.DrawingGeometry.RectangleF(0.0, 0.0, sheetWidth, sheetHeight));
			list.Add(item);
			for (int i = 0; i < num; i++)
			{
				list2.Add(automaticCommonCut2.CommonCutShape.Clone() as CAMShapeTool);
			}
			if (num != 0)
			{
				int num2 = 1;
				List<object> list4 = new List<object>();
				int num3 = 2;
				string item2 = cAMShapeTool.Data as string;
				if (cAMShapeTool.CAMShapeParam.CommonCutObjects.Count > 0)
				{
					CommonCutPartInfo commonCutPartInfo = PartPanelHelper.GetPartInfoFromData(cAMShapeTool.Data as string, camCanvas) as CommonCutPartInfo;
					num2 = commonCutPartInfo.ParentParts.Values.ElementAt(0);
					item2 = commonCutPartInfo.ParentParts.Keys.Last().Data;
				}
				for (int j = 0; j < num3 * num2; j++)
				{
					list4.Add(item2);
				}
				CommonCutPartInfo commonCutPartInfo2 = PartPanelHelper.CreateCommonCutPart(automaticCommonCut2.CommonCutShape, list4, automaticCommonCut2.CommonCutTypes, camCanvas);
				commonCutPartInfo2.NestedParts = num;
				list3.Add(commonCutPartInfo2);
			}
		}
		list3.ForEach(camCanvas.PartsCollection.Add);
		method_93(list2, list);
	}

	private void method_93(List<CAMShapeTool> list_2, List<NestingShapeGroup> list_3)
	{
		camCanvas.IsAddPart = true;
		list_1 = new List<string>();
		camCanvas.SelectedPanel = SelectedPanel;
		camCanvas.SaveShapesToMultiSheetDirectory();
		Path.GetFileNameWithoutExtension(SheetHelper.GetFileName());
		camCanvas.MultiSheetFileNames.ForEach((string string_1) =>
		{
			string item = SheetHelper.TakeSheetBackup(camCanvas, string_1);
			list_1.Add(item);
		});
		method_161();
		method_146(cadCanvas.ConfigurationSettings.CurrentLanguage);
		if (list_2.Count != 0)
		{
			camCanvas.DisableMouseMove();
			Stopwatch stopwatch = new Stopwatch();
			TaskScheduler taskScheduler_ = TaskScheduler.FromCurrentSynchronizationContext();
			method_326();
			nestingTaskContext_0 = new NestingTaskContext(taskScheduler_);
			nestingTaskContext_0.NestingProgressChanged += method_56;
			nestingTaskContext_0.NestingCompleted += method_65;
			nestingTaskContext_0.NestingErrorOccured += method_55;
			nestingTaskContext_0.NestingCompletedEventArg = new NestingTaskContext.NestingCompletedEventArgument(list_2, stopwatch);
			camCanvas.isManualNesting = false;
			stopwatch.Start();
			ibusyIndicator_1.OnCancel -= ibusyIndicator_1_OnCancel;
			ibusyIndicator_1.OnCancel += ibusyIndicator_1_OnCancel;
			ibusyIndicator_1.IsBusy = true;
			nestingTaskContext_0.StartNestingTask(() =>
			{
				NestingAlgorithmHelper.GetQuickNestingAlgorithmV6().StartNestingMain(list_3, list_2, camCanvas, nestingTaskContext_0);
			});
		}
	}

	private void btnDeleteConnectedParts_Click(object sender, RoutedEventArgs e)
	{
		method_1(new DeletePartConnectionCommand
		{
			CurrentCanvas = camCanvas
		});
	}

	private void btnConnectPartsManually_Click(object sender, RoutedEventArgs e)
	{
		ConnectPartsManuallyCommand connectPartsManuallyCommand = new ConnectPartsManuallyCommand();
		connectPartsManuallyCommand.CurrentCanvas = camCanvas;
		connectPartsManuallyCommand.CurrentOperationStatus = CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManually_SelectShape1;
		connectPartsManuallyCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
		ConnectPartsManuallyCommand icommand_ = connectPartsManuallyCommand;
		method_1(icommand_);
		CurrentCommand.Execute();
	}

	private void btnConnectPartsAutomatically_Click(object sender, RoutedEventArgs e)
	{
		if (camCanvas.DataModel.DrawingObjects.Count == 0)
		{
			return;
		}
		ConnectPartsAutomaticallyCommand connectPartsAutomaticallyCommand = new ConnectPartsAutomaticallyCommand();
		connectPartsAutomaticallyCommand.CurrentCanvas = camCanvas;
		connectPartsAutomaticallyCommand.CurrentOperationStatus = CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManually_SelectShape1;
		connectPartsAutomaticallyCommand.SelectedShapes = camCanvas.DataModel.SelectedObjects.Cast<CAMShapeTool>().ToList();
		ConnectPartsAutomaticallyCommand connectPartsAutomaticallyCommand2 = connectPartsAutomaticallyCommand;
		if (!connectPartsAutomaticallyCommand2.CanExecute())
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		method_1(connectPartsAutomaticallyCommand2);
		TaskScheduler taskScheduler_ = TaskScheduler.FromCurrentSynchronizationContext();
		method_326();
		nestingTaskContext_0 = new NestingTaskContext(taskScheduler_);
		nestingTaskContext_0.NestingProgressChanged += method_56;
		nestingTaskContext_0.NestingCompleted += (NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0) =>
		{
			ibusyIndicator_1.IsBusy = false;
		};
		nestingTaskContext_0.NestingErrorOccured += (Exception exception_0) =>
		{
			ibusyIndicator_1.IsBusy = false;
			camCanvas.EnableMouseMove();
			method_59(CommonFunction.GetUIMessage("OperationCancelled"));
			if (exception_0 != null)
			{
				ExceptionHelper.LogError(exception_0);
			}
		};
		ibusyIndicator_1.OnCancel -= ibusyIndicator_1_OnCancel;
		ibusyIndicator_1.OnCancel += ibusyIndicator_1_OnCancel;
		nestingTaskContext_0.OnShowProgressbar = () =>
		{
			Dispatcher.EnsureUIThread(() =>
			{
				ibusyIndicator_1.IsBusy = true;
			});
		};
		nestingTaskContext_0.OnHideProgressbar = () =>
		{
			Dispatcher.EnsureUIThread(() =>
			{
				ibusyIndicator_1.IsBusy = false;
			});
		};
		connectPartsAutomaticallyCommand2.ConnectPartTaskContext = nestingTaskContext_0;
		CurrentCommand.Execute();
	}

	private void btnAutoRemnant_Click(object sender, RoutedEventArgs e)
	{
		using (new OverrideCursor(camCanvas.GetHourGlassCursor()))
		{
			camCanvas.ClearStatusBarMessage();
			method_1(new RemnantCommand(CommandEnums.CommandType.RemnantAuto));
			CurrentCommand.Execute();
			bool_1 = true;
			method_134(bool_6: true);
			method_161();
		}
	}

	private void btnManualRemnant_Click(object sender, RoutedEventArgs e)
	{
		method_1(new RemnantCommand(CommandEnums.CommandType.RemnantManual));
		CurrentCommand.Execute();
	}

	private void btnSaveRemnant_Click(object sender, RoutedEventArgs e)
	{
		camCanvas.ClearStatusBarMessage();
		method_1(new RemnantCommand(CommandEnums.CommandType.RemnantSave));
		CurrentCommand.Execute();
		method_161();
	}

	private void btnDeleteRemnant_Click(object sender, RoutedEventArgs e)
	{
		camCanvas.ClearStatusBarMessage();
		method_1(new RemnantCommand(CommandEnums.CommandType.RemnantDelete));
	}

	private void btnDeleteRemnantAll_Click(object sender, RoutedEventArgs e)
	{
		using (new OverrideCursor(camCanvas.GetHourGlassCursor()))
		{
			camCanvas.ClearStatusBarMessage();
			method_1(new RemnantCommand(CommandEnums.CommandType.RemnantDeleteAll));
			CurrentCommand.Execute();
			method_161();
		}
	}

	private void btnDeleteTextMark_Click(object sender, RoutedEventArgs e)
	{
		method_1(new TextCommandCAM(TextCommand.TextToolsCommandType.TextTool, CommonEnums.TextMarkOperationType.DeleteTextMark));
	}

	private void method_94(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode != CommonEnums.eApplicationMode.CAD && pnlMultiSheet.Children.Count != 0)
		{
			method_1(new GenerateDXFCommand());
			CurrentCommand.Execute();
		}
	}

	private void method_95(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode != CommonEnums.eApplicationMode.CAD && pnlMultiSheet.Children.Count != 0)
		{
			method_1(new GenerateESSICommand());
			CurrentCommand.Execute();
			method_100();
		}
	}

	private void method_96(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD || pnlMultiSheet.Children.Count == 0)
		{
			return;
		}
		method_1(new GeneratePDFCommand());
		try
		{
			CurrentCommand.Execute();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_97(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode != CommonEnums.eApplicationMode.CAD && pnlMultiSheet.Children.Count != 0)
		{
			method_1(new GenerateGCodeCommand());
			CurrentCommand.Execute();
		}
	}

	private void method_98(object sender, RoutedEventArgs e)
	{
		method_154();
	}

	private void btnMaterialMgmt_Click(object sender, RoutedEventArgs e)
	{
		new MaterialManagementV5().ShowDialog();
	}

	private void method_99(object sender, RoutedEventArgs e)
	{
		List<CommonEnums.OptionDialogTabs> list = new List<CommonEnums.OptionDialogTabs>();
		list.Add(CommonEnums.OptionDialogTabs.SheetSize);
		list.Add(CommonEnums.OptionDialogTabs.SheetMargins);
		list.Add(CommonEnums.OptionDialogTabs.LeadInLeadOut);
		list.Add(CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy);
		list.Add(CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy);
		list.Add(CommonEnums.OptionDialogTabs.BevelCut);
		List<CommonEnums.OptionDialogTabs> list2 = list;
		FrmOptionDialog frmOptionDialog = new FrmOptionDialog(list2);
		frmOptionDialog.ShowDialog();
		method_100();
	}

	private void method_100(bool bool_6 = false)
	{
		try
		{
			Configuration configuration = Configuration.GetConfiguration();
			txtExportDirectoryPath.Text = configuration.ExportDirectoryPath;
			camCanvas.UpdateConfiguration();
			if (camCanvas.MCanvasSize.Height != configuration.SheetHeight || camCanvas.MCanvasSize.Width != configuration.SheetWidth)
			{
				WPFManualNesting.SetSheetRectange(camCanvas);
				if (SelectedPanel != null)
				{
					SelectedPanel.SheetSize = new SteelsCAM.DrawingGeometry.SizeF(camCanvas.MCanvasSize.Width, camCanvas.MCanvasSize.Height);
				}
			}
			if (configuration.MeasurementUnit != eMeasurementUnit_0 || bool_6)
			{
				method_162(configuration.MeasurementUnit, bool_6);
				eMeasurementUnit_0 = configuration.MeasurementUnit;
			}
			DistanceBwShapes = camCanvas.ConfigurationSettings.DistanceBetweenShapes.ToString();
			method_101(configuration);
			txtRotationAngle.Text = configuration.RotationAngle.ToString();
			if (configuration.IsRulerVisible)
			{
				method_20(this, null);
			}
			else
			{
				method_21(this, null);
			}
			SteelsCAM.CadCam.WPFCanvas.Display.ResetDrawingColors();
			UpdateCanvasTheme();

			RefreshInterfaceLanguage();
			chkUseMicroJointThicknessFromDatabase.IsChecked = !configuration.DoNotUseMicroJointThicknessFromDatabase;
			txtMicroJointLenght.Text = Math.Round(configuration.MicroJointLength, (configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 2 : 3).ToString();
			txtMicroJointLenght.IsEnabled = configuration.DoNotUseMicroJointThicknessFromDatabase;
			cadCanvas.SetSnapPointStatus();
			camCanvas.SetSnapPointStatus();
			cadCanvasDx.UpdateFromConfigurationSettings(configuration);
			if (CurrentAppMode == CommonEnums.eApplicationMode.CAM || CurrentAppMode == CommonEnums.eApplicationMode.PipeCam)
			{
				camCanvasDx.UpdateFromConfigurationSettings(configuration);
			}
			camCanvas.DoInvalidate();
			cadCanvas.DoInvalidate();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_101(Configuration configuration_0)
	{
		LeftSheetMargin = configuration_0.SheetLeftMargin.ToString();
		TopSheetMargin = configuration_0.SheetTopMargin.ToString();
		RightSheetMargin = configuration_0.SheetRightMargin.ToString();
		BottomSheetMargin = configuration_0.SheetBottomMargin.ToString();
	}

	private void btnExportDirctoryBrowse_Click(object sender, RoutedEventArgs e)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		Configuration configuration = Configuration.GetConfiguration();
		folderBrowserDialog.ShowNewFolderButton = false;
		folderBrowserDialog.SelectedPath = configuration.ExportDirectoryPath;
		if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK && Directory.Exists(folderBrowserDialog.SelectedPath))
		{
			configuration.ExportDirectoryPath = folderBrowserDialog.SelectedPath;
			txtExportDirectoryPath.Text = folderBrowserDialog.SelectedPath;
			Configuration.Save(configuration);
		}
	}

	private void btnLeadSettings_Click(object sender, RoutedEventArgs e)
	{
		List<CommonEnums.OptionDialogTabs> list = new List<CommonEnums.OptionDialogTabs>();
		list.Add(CommonEnums.OptionDialogTabs.LeadInLeadOut);
		list.Add(CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy);
		list.Add(CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy);
		list.Add(CommonEnums.OptionDialogTabs.BevelCut);
		List<CommonEnums.OptionDialogTabs> list2 = list;
		FrmOptionDialog frmOptionDialog = new FrmOptionDialog(list2);
		frmOptionDialog.ShowDialog();
	}

	private void method_102(Gallery gallery_0)
	{
		if (gallery_0 != null)
		{
			gallery_0.BeginInit();
			gallery_0.InvalidateArrange();
			gallery_0.InvalidateMeasure();
			gallery_0.InvalidateVisual();
			gallery_0.UpdateLayout();
			gallery_0.EndInit();
		}
	}

	private void method_103(string string_1)
	{
		try
		{
			string text = Path.Combine(AppContext.BaseDirectory, "Simulator", ProductIdentity.SimulatorExecutable);
			if (File.Exists(text))
			{
				string arguments = method_105(string_1);
				using var owner = Process.GetCurrentProcess();
				arguments += FormattableString.Invariant($" ownerpid {owner.Id} ownerstart {owner.StartTime.ToUniversalTime().Ticks}");
				using var process = Process.Start(text, arguments);
			}
		}
		catch (Exception ex)
		{
			ExceptionHelper.LogError(ex);
			Common.ShowMessage(ex.Message, ProductIdentity.Name);
		}
	}

	private string method_105(string string_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CurrentCulture".ToLowerInvariant());
		stringBuilder.Append(" ");
		stringBuilder.Append(Thread.CurrentThread.CurrentUICulture.Name);
		stringBuilder.Append(" ");
		stringBuilder.Append("filepath".ToLowerInvariant());
		stringBuilder.Append(" ");
		stringBuilder.Append("\"" + string_1 + "\"");
		return stringBuilder.ToString();
	}

	private void btnSimulation_Click(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			return;
		}
		if (camCanvas.DataModel.DrawingObjects.Count == 0)
		{
			Common.ShowMessage(this, CommonFunction.GetUIMessage("NO_PARTS_AVAILABLE_ON_SHEET"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		if (camCanvas.ToolPath.Count < 2)
		{
			Common.ShowMessage(this, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_SIMULATION"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		method_1(new SimulationCommand());
		CurrentCommand.Execute();
		SimulationCommand simulationCommand = (SimulationCommand)CurrentCommand;
		using (new OverrideCursor(camCanvas.GetHourGlassCursor()))
		{
			method_103(simulationCommand.simulationFileName);
			method_161();
		}
	}

	private void btnSimulationEssi_Click(object sender, RoutedEventArgs e)
	{
		string file = FileManager.SelectWindowsFile(CommonEnums.FileExtension.ESSI);
		if (file == null)
		{
			return;
		}

		using (new OverrideCursor(camCanvas.GetHourGlassCursor()))
		{
			method_103(file);
			method_161();
		}
	}

	private void qabtnNew_Click(object sender, RoutedEventArgs e)
	{
		method_113();
		if (addPart_0 != null)
		{
			addPart_0 = null;
		}
	}

	private void qabtnOpen_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnOpen);
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnOpen.HeaderResourceKey);
		}
		method_106();
	}

	private void method_106(CommonEnums.FileExtension[] fileExtension_0 = null)
	{
		OpenFileCommand openFileCommand = new OpenFileCommand(fileExtension_0);
		openFileCommand.EssiImported += method_107;
		openFileCommand.OpenNesting += method_181;
		method_1(openFileCommand);
		openFileCommand.Execute();
		UpdateDocumentTitle();
		if (openFileCommand.CurrentCanvas is WPFCamCanvas)
		{
			method_17();
			if ((openFileCommand.CurrentCanvas as WPFCamCanvas).ToolPath.Count > 0)
			{
				bool_1 = true;
			}
			method_134(bool_6: true);
		}
	}

	private void method_107(object sender, OpenFileCommand.EssiImportEventArgs e)
	{
		string fileName = e.FileName;
		bool isNewSheet = e.IsNewSheet;
		bool isAllowAddPartsToPanel = e.IsAllowAddPartsToPanel;
		bool_1 = true;
		UpdateSimulationAvailability();
		fileName = (isNewSheet ? SheetHelper.GetFileName() : SelectedPanel.Name);
		camCanvas.CurrentSheetName = fileName;
		SheetHelper.SaveSheet(camCanvas);
		if (isNewSheet)
		{
			UcSheetInfo ucSheetInfo = new UcSheetInfo(fileName, ref camCanvas);
			method_74(ucSheetInfo, fileName);
			pnlMultiSheet.Children.Add(ucSheetInfo);
			SelectedPanel.SetStaticSheetImage();
			SelectedPanel.IsSelected = false;
			SelectedPanel = ucSheetInfo;
		}
		else
		{
			SelectedPanel.SheetSize = new SteelsCAM.DrawingGeometry.SizeF(camCanvas.MCanvasSize.Width, camCanvas.MCanvasSize.Height);
		}
		camCanvas.SelectedPanel = SelectedPanel;
		if (isAllowAddPartsToPanel)
		{
			Dispatcher.EnsureUIThread(() =>
			{
				PartPanelHelper.LoadPartsToCamCanvas(camCanvas.GetCurrentCamShapes(), camCanvas, bool_0: false);
			});
		}
		SelectedPanel.IsSelected = true;
		SelectedPanel.SetDynamicSheetImage();
		UpdateDocumentTitle();
		method_17();
	}

	private void qabtnSave_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnSave);
		method_117();
		cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnSave.HeaderResourceKey);
	}

	private void qabtnSaveAs_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnSaveAs);
		method_118();
		cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnSaveAs.HeaderResourceKey);
	}

	private void method_108(object sender, RoutedEventArgs e)
	{
		method_123();
	}

	private void method_109(object sender, RoutedEventArgs e)
	{
		method_120();
	}

	private void method_110(object sender, RoutedEventArgs e)
	{
		method_123();
	}

	private void qabtnPrint_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnPrint);
		cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnPrint.HeaderResourceKey);
		method_1(new PrintCommand());
		CurrentCommand.Execute();
		method_161();
	}

	private void qabtnExit_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void method_111()
	{
		if (cadCanvas != null && camCanvas != null)
		{
			SteelsCAM.CadCam.WPFCanvas.Display.ResetDrawingColors();
			UpdateCanvasTheme();
		}
	}

	private void method_112(object sender, RoutedEventArgs e)
	{
		method_111();
	}

	private void method_113()
	{
		switch (CurrentAppMode)
		{
		case CommonEnums.eApplicationMode.CAD:
			method_119();
			break;
		case CommonEnums.eApplicationMode.CAM:
		case CommonEnums.eApplicationMode.PipeCam:
			method_69(this, null);
			break;
		}
		UpdateDocumentTitle();
		MemoryManager.Clean();
	}

	private void method_114()
	{
		switch (CurrentAppMode)
		{
		case CommonEnums.eApplicationMode.CAD:
			cadCanvas.Open();
			break;
		case CommonEnums.eApplicationMode.CAM:
		case CommonEnums.eApplicationMode.PipeCam:
			camCanvas.OpenCam();
			if (camCanvas.ToolPath.Count > 0)
			{
				bool_1 = true;
			}
			method_134(bool_6: true);
			break;
		}
		UpdateDocumentTitle();
	}

	private void method_115(AddPart addPart_1)
	{
		addPart_0 = addPart_1;
		CurrentAppMode = CommonEnums.eApplicationMode.CAD;
		ApplicationInfo.ApplicationMode = CurrentAppMode;
		method_316(CurrentAppMode);
		cadCanvas.DataModel.DeleteAllObject();
		cadCanvas.FileName = addPart_1.DxfToEditInCad;
		cadCanvas.DataModel.UndoRedoBuffer.Clear();
		cadCanvas.SetShapes(cadCanvas.DataModel.Open(addPart_1.PathOfFileToEdit), bool_6: false);
		method_161();
		Activate();
		cadCanvas.DataModel.DrawingObjects.ForEach(cadCanvas.DataModel.AddObjectToSelectedList);
		method_17();
		cadCanvas.DoInvalidate();
		method_38();
	}

	private void method_116(string string_1)
	{
		if (addPart_0 == null)
		{
			return;
		}
		method_113();
		cadCanvas.DataModel.DeleteAllObject();
		cadCanvas.DataModel.UndoRedoBuffer.Clear();
		CurrentAppMode = CommonEnums.eApplicationMode.CAM;
		method_316(CurrentAppMode);
		method_161();
		Activate();
		method_17();
		camCanvas.DoInvalidate();
		list_1 = new List<string>();
		AddPart addPart = addPart_0;
		addPart.AddCorrectedDxfFile(string_1);
		addPart.ChangeSelectedDirectory(string_1);
		addPart.ShowDialog();
		addPart_0 = null;
		if (addPart.IsEditShape)
		{
			method_115(addPart);
		}
		else if (addPart.LstCAMShapes != null && addPart.LstCAMShapes.Count > 0)
		{
			if (camCanvas.PartsCollection.Count > 0)
			{
				foreach (IPartInfo item2 in camCanvas.PartsCollection)
				{
					if (!(item2 is SinglePartInfo))
					{
						continue;
					}
					SinglePartInfo singlePartInfo_0 = item2 as SinglePartInfo;
					string string_2 = singlePartInfo_0.Data.ToLowerInvariant();
					addPart.LstCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
					{
						if (camshapeTool_0.Data.ToString().Equals(string_2, StringComparison.InvariantCultureIgnoreCase))
						{
							camshapeTool_0.DrawingFillColor = singlePartInfo_0.DrawingFillColor;
						}
					});
				}
			}
			camCanvas.SaveShapesToMultiSheetDirectory();
			Path.GetFileNameWithoutExtension(SheetHelper.GetFileName());
			camCanvas.MultiSheetFileNames.ForEach((string text) =>
			{
				string item = SheetHelper.TakeSheetBackup(camCanvas, text);
				list_1.Add(item);
			});
			camCanvas.LstCamShapes = camCanvas.GetCurrentCamShapes();
			method_54(addPart);
		}
		UpdateDocumentTitle();
	}

	private void method_117()
	{
		try
		{
			switch (CurrentAppMode)
			{
			case CommonEnums.eApplicationMode.CAD:
			{
				TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
				string text = Path.GetExtension(cadCanvas.FileName).ToUpperInvariant();
				bool flag = false;
				if (text == cadCanvas.GetUIMessage("DXF_FILE_EXT"))
				{
					flag = cadCanvas.SaveDXF(bool_6: true, addPart_0 == null);
				}
				else if (text == cadCanvas.GetUIMessage("CCA_FILE_EXT"))
				{
					flag = cadCanvas.Save();
				}
				else
				{
					method_118();
				}
				if (flag)
				{
					cadCanvas.IsDirty = false;
					Common.ShowMessage(this, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					method_116(cadCanvas.FileName);
				}
				break;
			}
			case CommonEnums.eApplicationMode.CAM:
			case CommonEnums.eApplicationMode.PipeCam:
			{
				string text = Path.GetExtension(camCanvas.FileName).ToUpperInvariant();
				if (text == camCanvas.GetUIMessage("ESSI_FILE_EXT"))
				{
					camCanvas.SaveEssi();
					camCanvas.IsDirty = false;
				}
				else if (text == camCanvas.GetUIMessage("CCM_FILE_EXT"))
				{
					camCanvas.SaveCam();
					camCanvas.IsDirty = false;
				}
				else
				{
					method_118();
				}
				break;
			}
			}
			UpdateDocumentTitle();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private bool method_118()
	{
		bool flag = false;
		try
		{
			Configuration configuration = Configuration.GetConfiguration();
			switch (CurrentAppMode)
			{
			case CommonEnums.eApplicationMode.CAD:
			{
				if (cadCanvas.DataModel.DrawingObjects.Count == 0)
				{
					return false;
				}
				string string_ = string.Empty;
				TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
				if (cadCanvas.DataModel.SelectedCount != 0)
				{
					IEnumerable<IDrawObject> selectedObjects = cadCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Image);
					if (!selectedObjects.IsNullOrEmpty())
					{
						flag = cadCanvas.SaveCadCommon(ref string_, selectedObjects.ToList(), addPart_0 != null);
					}
				}
				else
				{
					flag = cadCanvas.SaveCadCommon(ref string_, null, addPart_0 != null);
				}
				if (flag)
				{
					if (!string.IsNullOrEmpty(string_))
					{
						string directoryName = Path.GetDirectoryName(string_);
						configuration.OpenFileDialogFolderPath = directoryName;
						Configuration.Save(configuration);
						Configuration.ReadAndUpdateLastJobConfig();
					}
					Common.ShowMessage(this, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					cadCanvas.IsDirty = false;
					method_116(string_);
				}
				break;
			}
			case CommonEnums.eApplicationMode.CAM:
			case CommonEnums.eApplicationMode.PipeCam:
			{
				if (pnlMultiSheet.Children.Count == 0)
				{
					return false;
				}
				if (camCanvas.RemnantShapes != null && camCanvas.RemnantShapes.Count > 0)
				{
					List<RemnantTool> list = camCanvas.RemnantShapes.Where((RemnantTool remnantTool_0) => remnantTool_0.IsValidRemnant).ToList();
					if (list != null && list.Count > 0)
					{
						bool flag2 = false;
						if (Enumerable.Count(camCanvas.ToolPath, (LeadPoint leadPoint_0) => leadPoint_0 is RemnantLeadPoint) == 0)
						{
							flag2 = true;
						}
						if (!flag2)
						{
							foreach (RemnantTool item in list)
							{
								int num = camCanvas.ToolPath.FindLeadPointIndex(item);
								if (num == -1)
								{
									flag2 = true;
									break;
								}
							}
						}
						if (flag2)
						{
							DialogResult dialogResult = Common.ShowMessage(this, string.Format("{0} {1}", CommonFunction.GetUIMessage("REMNANT_HAS_NO_TOOLPATH"), CommonFunction.GetUIMessage("DO_YOU_WANT_TO_SAVE_IT")), CommonFunction.GetUIMessage("SAVE"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
							if (dialogResult != System.Windows.Forms.DialogResult.Yes)
							{
								return false;
							}
						}
					}
				}
				flag = SaveCamWorkspace(CurrentAppMode, closing: false);
				break;
			}
			}
			UpdateDocumentTitle();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return flag;
	}

	private void method_119()
	{
		if (cadCanvas.DataModel.DrawingObjects.Count > 0 && cadCanvas.IsDirty)
		{
			switch (Common.ShowMessage(cadCanvas.GetUIMessage("DO_YOU_WANT_TO_SAVE_FILE"), cadCanvas.GetUIMessage("SAVE_FILE"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case System.Windows.Forms.DialogResult.Cancel:
				return;
			case System.Windows.Forms.DialogResult.Yes:
				if (Path.GetExtension(cadCanvas.FileName).ToUpperInvariant() == cadCanvas.GetUIMessage("DXF_FILE_EXT"))
				{
					method_117();
				}
				else
				{
					method_118();
				}
				break;
			}
		}
		TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
		cadCanvas.CurrentCommand.Cancel();
		cadCanvas.DataModel.ClearAllRTree();
		cadCanvas.DataModel.DeleteAllObject();
		cadCanvas.DataModel.UndoRedoBuffer.Clear();
		cadCanvas.DataModel.UndoRedoBuffer.Dirty = false;
		cadCanvas.IsDirty = false;
		cadCanvas.SetCommand(new NoneCommand());
		cadCanvasDx.ResetToNew();
		cadCanvas.DoInvalidate();
		cadCanvas.FileName = cadCanvas.GetUIMessage("DEFAULT_FILE_NAME");
		method_304();
		method_17();
		IDrawObject.ResetToNewFile();
	}

	private void method_120()
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.SaveDXF(bool_6: true);
		}
		UpdateDocumentTitle();
	}

	private void method_121()
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.ReadDXF();
			method_17();
		}
		UpdateDocumentTitle();
	}

	private void method_122()
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			if (cadCanvas.DataModel.DrawingObjects.Count != 0)
			{
				cadCanvas.SaveGCode();
			}
		}
		else if (camCanvas.DataModel.DrawingObjects.Count != 0)
		{
			camCanvas.SaveGCode();
		}
	}

	private void method_123()
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			MyGallery myGallery = new MyGallery(CommonEnums.eMyGalleryMode.SAVE);
			myGallery.ShowDialog();
			if (myGallery.IsPerformOperation)
			{
				cadCanvas.SaveToMyGallery(myGallery.MyGalleryFileName);
				cadCanvas.IsDirty = false;
				UpdateDocumentTitle();
			}
		}
	}

	private void method_124()
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			MyGallery myGallery = new MyGallery(CommonEnums.eMyGalleryMode.OPEN);
			myGallery.ShowDialog();
			if (myGallery.IsPerformOperation)
			{
				cadCanvas.OpenFromMyGallery(myGallery.MyGalleryFileName);
				UpdateDocumentTitle();
				method_17();
			}
		}
	}

	private void UpdateDocumentTitle()
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.PipeCad)
		{
			return;
		}

		string path = CurrentAppMode == CommonEnums.eApplicationMode.CAD ? cadCanvas.FileName : camCanvas.FileName;
		string productTitle = ProductIdentity.Name;
		Title = string.IsNullOrEmpty(path) || path == camCanvas.GetUIMessage("DEFAULT_FILE_NAME")
			? productTitle
			: $"{productTitle} - [{Path.GetFileName(path)}]";
	}

	private bool camWorkspaceChanged;

	private void MainWindow1_Closing(object sender, CancelEventArgs e)
	{
		if (cadBusyIndicator.IsBusy || camBusyIndicator.IsBusy)
		{
			e.Cancel = Common.ShowMessage(this, (string)FindResource("AppCloseConfirmationMessageForPendingTask"),
				ProductIdentity.Name, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != System.Windows.Forms.DialogResult.Yes;
			return;
		}

		bool saveCad = cadCanvas.DataModel.UndoRedoBuffer.Dirty;
		bool saveCam = camWorkspaceChanged || camCanvas.DataModel.UndoRedoBuffer.Dirty;
		if (!saveCad && !saveCam)
		{
			return;
		}

		DialogResult answer = Common.ShowMessage(this, (string)FindResource("AppCloseConfirmationMessage"),
			ProductIdentity.Name, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
		if (answer == System.Windows.Forms.DialogResult.No)
		{
			return;
		}

		e.Cancel = true;
		if (answer != System.Windows.Forms.DialogResult.Yes)
		{
			return;
		}

		try
		{
			if (saveCad && !SaveCadOnClose())
			{
				return;
			}
			var camMode = CurrentAppMode == CommonEnums.eApplicationMode.PipeCam
				? CurrentAppMode : CommonEnums.eApplicationMode.CAM;
			e.Cancel = saveCam && !SaveCamWorkspace(camMode, closing: true);
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private bool SaveCadOnClose()
	{
		TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
		string originalPath = cadCanvas.FileName;
		string savedPath = string.Empty;
		if (!cadCanvas.SaveCadCommon(ref savedPath))
		{
			cadCanvas.FileName = originalPath;
			return false;
		}
		cadCanvas.IsDirty = false;
		UpdateDocumentTitle();
		return true;
	}

	private bool SaveCamWorkspace(CommonEnums.eApplicationMode mode, bool closing)
	{
		var command = new SaveFileCommandV7(mode)
		{
			WorkspaceOnly = closing,
			SaveNesting = name => SaveCamNesting(name, showSuccess: !closing)
		};
		camCanvas.SetCommand(command);
		command.Execute();
		if (command.WorkspaceSaved)
		{
			camWorkspaceChanged = false;
			camCanvas.DataModel.UndoRedoBuffer.Dirty = false;
			camCanvas.IsDirty = false;
		}
		return command.WorkspaceSaved;
	}

	private void btnAbout_Click(object sender, RoutedEventArgs e)
	{
		DialogHelper.ShowAvaloniaDialog(this, new About());
	}

	private void btnReportError_Click(object sender, RoutedEventArgs e)
	{
		FrmReportError frmReportError = new FrmReportError();
		DialogHelper.ShowAvaloniaDialog(this, frmReportError);
	}

	private void method_130(object sender, RoutedEventArgs e)
	{
		if (camCanvas.DataModel.DrawingObjects.Count == 0)
		{
			List<IDrawObject> list = new DXFImportExportExtended().Open("D:\\03May2012\\example2\\camur eleme suzgeci.dxf");
			CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
			cAMShapeTool.Move(new UnitPoint(0.0 - cAMShapeTool.CurrentLocation.Left, 0.0 - cAMShapeTool.CurrentLocation.Top));
			cAMShapeTool.UpdateMeasurements();
			CAMShapeTool cAMShapeTool2 = cAMShapeTool.Clone() as CAMShapeTool;
			CAMShapeTool cAMShapeTool3 = cAMShapeTool.Clone() as CAMShapeTool;
			CAMShapeTool cAMShapeTool4 = cAMShapeTool.Clone() as CAMShapeTool;
			CAMShapeTool cAMShapeTool5 = cAMShapeTool.Clone() as CAMShapeTool;
			CAMShapeTool cAMShapeTool6 = cAMShapeTool.Clone() as CAMShapeTool;
			cAMShapeTool2.Move(new UnitPoint(10.0, 10.0));
			cAMShapeTool3.Move(new UnitPoint(10.0, 500.0));
			cAMShapeTool4.Move(new UnitPoint(500.0, 10.0));
			cAMShapeTool5.Move(new UnitPoint(500.0, 500.0));
			cAMShapeTool6.Move(new UnitPoint(1000.0, 10.0));
			cAMShapeTool2.UpdateMeasurementsAndLocation();
			cAMShapeTool3.UpdateMeasurementsAndLocation();
			cAMShapeTool4.UpdateMeasurementsAndLocation();
			cAMShapeTool5.UpdateMeasurementsAndLocation();
			cAMShapeTool6.UpdateMeasurementsAndLocation();
			cAMShapeTool.Move(new UnitPoint(10.0, 10.0));
			cAMShapeTool.UpdateMeasurements();
			camCanvas.DataModel.AddObject(cAMShapeTool2);
			camCanvas.DataModel.AddObject(cAMShapeTool3);
			camCanvas.DataModel.AddObject(cAMShapeTool4);
			camCanvas.DataModel.AddObject(cAMShapeTool5);
			camCanvas.DataModel.AddObject(cAMShapeTool6);
			camCanvas.DoInvalidate();
		}
		else
		{
			if (camCanvas.DataModel.SelectedCount == 0)
			{
				camCanvas.DataModel.AddObjectToSelectedList(camCanvas.DataModel.DrawingObjects.FirstOrDefault());
			}
			CAMShapeTool cAMShapeTool7 = camCanvas.DataModel.SelectedObjects.First() as CAMShapeTool;
			UnitPoint unitPoint_ = new UnitPoint(cAMShapeTool7.CurrentLocation.Left, cAMShapeTool7.CurrentLocation.Top);
			CommonEnums.eCommandType eCommandType_ = CommonEnums.eCommandType.Move;
			camCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended(camCanvas.DataModel.SelectedObjects.ToList(), ref unitPoint_, CommonEnums.eCommandType.Move, camCanvas);
			double xWhole = unitPoint_.XWhole;
			double yWhole = unitPoint_.YWhole;
			for (int i = 1; i < 100; i++)
			{
				unitPoint_ = ((i >= 50) ? new UnitPoint(xWhole, yWhole + (double)(10 * i)) : new UnitPoint(xWhole + (double)(10 * i), yWhole));
				camCanvas.MCommandHelper.HandleMouseMoveCAMShapeForMoveExtended(camCanvas.ConfigurationSettings.DistanceBetweenShapes, ref unitPoint_);
				Thread.Sleep(100);
				camCanvas.DoInvalidate();
			}
			if (camCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended(camCanvas.DataModel.SelectedObjects.ToList(), ref unitPoint_, eCommandType_, camCanvas))
			{
				camCanvas.DataModel.RemoveSelectedObjects();
			}
			camCanvas.DoInvalidate();
		}
	}

	private void btnTutoruial_Click(object sender, RoutedEventArgs e)
	{
		string helpFilePath = Common.GetHelpFilePath();
		if (File.Exists(helpFilePath))
		{
			Help.ShowHelp(null, helpFilePath);
		}
		else
		{
			Common.ShowMessage(SteelsCAM.Localization.LocalizedText.Get("MainWindow.TutorialsUnavailable"), SteelsCAM.Localization.LocalizedText.Get("Common.NotAvailable"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}


	private void btnWelcomeDialog_Click(object sender, RoutedEventArgs e)
	{
		WelcomeDialog welcomeDialog = new WelcomeDialog();
		DialogHelper.ShowAvaloniaDialog(this, welcomeDialog);
	}

	private void method_131(object sender, RoutedEventArgs e)
	{
		ImportDXFCommand importDXFCommand = new ImportDXFCommand();
		method_1(importDXFCommand);
		importDXFCommand.Execute();
	}

	private void method_132(object sender, RoutedEventArgs e)
	{
		method_148();
	}

	private void method_133(object sender, RoutedEventArgs e)
	{
		method_154();
	}

	private void btnShapeProperty_Click(object sender, RoutedEventArgs e)
	{
		PropertyCommand propertyCommand = new PropertyCommand(cadCanvas);
		method_1(propertyCommand);
		propertyCommand.Execute();
	}

	private void method_134(bool bool_6)
	{
		UpdateSimulationAvailability();
		if (bool_1)
		{
			btnAutoToolPah.IsEnabled = true;
			btnRepeatOnIdenicalParts.IsEnabled = true;
			btnMoveLead.IsEnabled = true;
			btnDeleteLead.IsEnabled = true;
		}
		else
		{
			btnAutoToolPah.IsEnabled = false;
			btnRepeatOnIdenicalParts.IsEnabled = false;
			btnMoveLead.IsEnabled = false;
			btnDeleteLead.IsEnabled = false;
		}
		btnAutonestRemaningShape.IsEnabled = bool_6;
		btnAutoToolPah.IsEnabled = bool_6;
		btnManualCutOrer.IsEnabled = bool_6;
		btnManualPartCutOrer.IsEnabled = bool_6;
		btnCleanToolPath.IsEnabled = bool_6;
		btnMoveLead.IsEnabled = bool_6;
		btnDeleteLead.IsEnabled = bool_6;
		btnRepeatOnIdenicalParts.IsEnabled = bool_6;
		btnModifyLead.IsEnabled = bool_6;
		btnConvertLead.IsEnabled = bool_6;
		btnAutoRemnant.IsEnabled = bool_6;
		btnManualRemnant.IsEnabled = bool_6;
		btnDeleteRemnant.IsEnabled = bool_6;
		btnDeleteRemnantAll.IsEnabled = bool_6;
		btnSaveRemnant.IsEnabled = bool_6;
		btnManualCutOrer.IsEnabled = bool_6;
		btnManualPartCutOrer.IsEnabled = bool_6;
		btnConnectPartsAutomatically.IsEnabled = bool_6;
		btnConnectPartsManually.IsEnabled = bool_6;
		btnDeleteConnectedParts.IsEnabled = bool_6;
		btnDeleteConnectedPartsAll.IsEnabled = bool_6;
		btnCommonCut.IsEnabled = bool_6;
		btnAutoCommonCut.IsEnabled = bool_6;
		btnAutoCommonCutPartCutOrer.IsEnabled = bool_6;
		btnAutoLoop.IsEnabled = bool_6;
		btnManualLoop.IsEnabled = bool_6;
		btnDeleteLoop.IsEnabled = bool_6;
		btnDeleteLoops.IsEnabled = bool_6;
		btnMicroJoint.IsEnabled = bool_6;
		btnDeleteMicroJoint.IsEnabled = bool_6;
		btnDeleteMicroJointAll.IsEnabled = bool_6;
		btnCommonCutBySelection.IsEnabled = bool_6;
		btnCommonCutExplode.IsEnabled = bool_6;
		btnCommonCutByPattern.IsEnabled = bool_6;
		btnCommonCutByPatternPathRemove.IsEnabled = bool_6;
		btnCommonCutByPatternRemove.IsEnabled = bool_6;
		btnCommonCutBySelectionToolPath.IsEnabled = bool_6;
		btnRectangularCommonCut.IsEnabled = bool_6;
		btnBevel.IsEnabled = bool_6;
		btnBevelDelete.IsEnabled = bool_6;
		btnSelectBevelEdge.IsEnabled = bool_6;
		btnLastCutEdge.IsEnabled = bool_6;
		btnBevelPiercing.IsEnabled = bool_6;
		btnManualCutOnlyBevelEdge.IsEnabled = bool_6;
		btnModifyLoop.IsEnabled = bool_6;
		btnToolPathCuttingStrategy.IsEnabled = bool_6;
		if (!camCanvas.FileName.Equals(camCanvas.GetUIMessage("DEFAULT_FILE_NAME")))
		{
			string text = Path.GetExtension(camCanvas.FileName).ToUpperInvariant();
			if (text == camCanvas.GetUIMessage("ESSI_FILE_EXT"))
			{
				btnRepeatOnIdenicalParts.IsEnabled = false;
				btnMakeGroup.IsEnabled = false;
			}
		}
		btnDeleteTextMark.IsEnabled = bool_6;
	}

	private void ThemeMenu_Click(object sender, RoutedEventArgs e)
	{
		AppTheme.Select(sender == themeDark ? AppThemeMode.Dark
			: sender == themeLight ? AppThemeMode.Light : AppThemeMode.System);
		UpdateThemeMenu();
	}

	private void UpdateThemeMenu()
	{
		themeSystem.IsChecked = AppTheme.Mode == AppThemeMode.System;
		themeLight.IsChecked = AppTheme.Mode == AppThemeMode.Light;
		themeDark.IsChecked = AppTheme.Mode == AppThemeMode.Dark;

		var selected = themeDark.IsChecked ? themeDark : themeLight.IsChecked ? themeLight : themeSystem;
		themeGlyph.Data = (System.Windows.Media.Geometry)selected.Tag;
		string labelResource = "Appearance" + AppTheme.Mode;
		themeTooltipMode.SetResourceReference(System.Windows.Documents.Run.TextProperty, labelResource);
		themeMenu.SetResourceReference(System.Windows.Automation.AutomationProperties.ItemStatusProperty, labelResource);
	}

	private void OnAppThemeChanged(object sender, EventArgs e)
	{
		UpdateCanvasTheme();
		RefreshStatusBarResources();
		RefreshCamWorkspaceResources();
		camPartStrip.RefreshPreviews();
		camSheetStrip.RefreshPreviews();
		if (IsPipeWorkspaceSelected)
		{
			UseOpaquePipeClientArea();
		}
		(pipeHost.Child as SteelsCAM.Pipe.PipeWorkspace)?.ApplyTheme(AppTheme.IsDark);
	}

	private void UpdateCanvasTheme()
	{
		var cadSettings = cadCanvas.ConfigurationSettings;
		var camSettings = camCanvas.ConfigurationSettings;
		zoomControl.Background = CanvasTheme.BackgroundBrush(cadSettings);
		CamZoomControl.Background = CanvasTheme.BackgroundBrush(camSettings);
		hruler.TrackLineColor = vruler.TrackLineColor = CanvasTheme.Ink(cadSettings.CrossHairLinesColor, cadSettings);
		CamHruler.TrackLineColor = CamVruler.TrackLineColor = CanvasTheme.Ink(camSettings.CrossHairLinesColor, camSettings);
		cadCanvasDx.RefreshTheme();
		camCanvasDx.RefreshTheme();
		cadCanvas.DoInvalidate();
		camCanvas.DoInvalidate();
	}

	private void RefreshInterfaceLanguage()
	{
		var language = Configuration.GetConfiguration().CurrentLanguage;
		if (language == eLanguare_0)
		{
			return;
		}

		method_142();
		RefreshStatusBarResources();
		RefreshCamWorkspaceResources();
		foreach (Gallery item in WPFCommon.GetTypedLogicalChild<Gallery>(grpCamTools))
		{
			foreach (GalleryPanel panel in WPFCommon.GetTypedChild<GalleryPanel>(item))
			{
				panel.ResumeUpdatesRefresh();
			}
		}
		glryPnlMicroJointLen.ResumeUpdatesRefresh();
		ucBevelCuttingSequence.UpdateControl();
		ribbonMain1.InvalidateVisual();
		method_102(pnlHelpToolsTitleBar);
		ucImageOpacity.SetLanguangeDictionary();
		eLanguare_0 = language;
	}

	private void method_142()
	{
		if (cadCanvas != null)
		{
			Configuration configuration = Configuration.GetConfiguration();
			SharedResourceDictionary sharedResourceDictionary_ = new SharedResourceDictionary();
			method_145(configuration.CurrentLanguage, sharedResourceDictionary_);
			if (cadCanvas != null)
			{
				cadCanvas.UpdateConfiguration();
			}
			method_143(Resources, sharedResourceDictionary_, "MainWindow");
		}
	}

	private void method_143(ResourceDictionary resourceDictionary_0, SharedResourceDictionary sharedResourceDictionary_0, string string_1)
	{
		resourceDictionary_0.BeginInit();
		try
		{
			foreach (ResourceDictionary item in resourceDictionary_0.MergedDictionaries.ToList())
			{
				if (item is SharedResourceDictionary)
				{
					SharedResourceDictionary sharedResourceDictionary = item as SharedResourceDictionary;
					Uri source = sharedResourceDictionary.Source;
					if (source.ToString().Contains(string_1))
					{
						resourceDictionary_0.MergedDictionaries.Remove(item);
					}
				}
				else
				{
					Uri source2 = item.Source;
					if (source2.ToString().Contains(string_1))
					{
						resourceDictionary_0.MergedDictionaries.Remove(item);
					}
				}
			}
		}
		catch (Exception)
		{
			if (Debugger.IsAttached)
			{
				Debugger.Break();
			}
			else
			{
				ExceptionHelper.LogError(new Exception("MainWindow: Failed to merge Resource - " + string_1));
			}
		}
		resourceDictionary_0.MergedDictionaries.Add(sharedResourceDictionary_0);
		resourceDictionary_0.EndInit();
		method_11();
	}

	private void method_144(CommonEnums.eLanguare eLanguare_1)
	{
		SharedResourceDictionary sharedResourceDictionary_0 = new SharedResourceDictionary();
		method_145(eLanguare_1, sharedResourceDictionary_0);
		Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, (ThreadStart)(() =>
		{
			method_143(Resources, sharedResourceDictionary_0, "MainWindow");
		}));
	}

	private void method_145(CommonEnums.eLanguare eLanguare_1, SharedResourceDictionary sharedResourceDictionary_0)
	{
		switch (eLanguare_1)
		{
		default:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
			sharedResourceDictionary_0.Source = new Uri("pack://application:,,,/Resources/MainWindow/MainWindow.xaml");
			break;
		case CommonEnums.eLanguare.Turkey:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("tr-TR");
			sharedResourceDictionary_0.Source = new Uri("pack://application:,,,/Resources/MainWindow/MainWindow.tr-TR.xaml");
			break;
		case CommonEnums.eLanguare.Russian:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("ru-RU");
			sharedResourceDictionary_0.Source = new Uri("pack://application:,,,/Resources/MainWindow/MainWindow.ru-RU.xaml");
			break;
		case CommonEnums.eLanguare.Hungarian:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("hu-HU");
			sharedResourceDictionary_0.Source = new Uri("pack://application:,,,/Resources/MainWindow/MainWindow.hu-HU.xaml");
			break;
		case CommonEnums.eLanguare.Polish:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("pl-PL");
			sharedResourceDictionary_0.Source = new Uri("pack://application:,,,/Resources/MainWindow/MainWindow.pl-PL.xaml");
			break;
		case CommonEnums.eLanguare.Arabic:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-AE");
			sharedResourceDictionary_0.Source = new Uri("pack://application:,,,/Resources/MainWindow/MainWindow.ar-AE.xaml");
			break;
		case CommonEnums.eLanguare.Portugese:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("pt-PT");
			sharedResourceDictionary_0.Source = new Uri("pack://application:,,,/Resources/MainWindow/MainWindow.pt-PT.xaml");
			break;
		case CommonEnums.eLanguare.Spanish:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");
			sharedResourceDictionary_0.Source = new Uri("pack://application:,,,/Resources/MainWindow/MainWindow.es-ES.xaml");
			break;
		case CommonEnums.eLanguare.German:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("de-DE");
			sharedResourceDictionary_0.Source = new Uri("pack://application:,,,/Resources/MainWindow/MainWindow.de-DE.xaml");
			break;
		}
	}

	private void method_146(CommonEnums.eLanguare eLanguare_1)
	{
		switch (eLanguare_1)
		{
		default:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
			break;
		case CommonEnums.eLanguare.Turkey:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("tr-TR");
			break;
		case CommonEnums.eLanguare.Russian:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("ru-RU");
			break;
		case CommonEnums.eLanguare.Hungarian:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("hu-HU");
			break;
		case CommonEnums.eLanguare.Polish:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("pl-PL");
			break;
		case CommonEnums.eLanguare.Arabic:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-AE");
			break;
		case CommonEnums.eLanguare.Portugese:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("pt-PT");
			break;
		case CommonEnums.eLanguare.Spanish:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");
			break;
		case CommonEnums.eLanguare.German:
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("de-DE");
			break;
		}
	}

	private void method_147(object sender, RoutedEventArgs e)
	{
		method_154();
	}

	private void method_148()
	{
		string text = FileManager.SelectWindowsFile(CommonEnums.FileExtension.ESSI);
		if (text == null)
		{
			return;
		}
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			List<IDrawObject> list = new ESSIImportExport().Open(text);
			cadCanvas.DataModel.DeleteAllObject();
			foreach (IDrawObject item in list)
			{
				cadCanvas.DataModel.AddObject(item);
			}
			cadCanvas.DoInvalidate();
		}
		else
		{
			bool flag = false;
			if (camCanvas.DataModel.DrawingObjects.Count > 0)
			{
				SheetHelper.SaveSheet(camCanvas);
				flag = true;
			}
			bool flag2 = false;
			if (!new ESSIImportExport().Open(text, ref camCanvas, ref flag2))
			{
				camCanvas.DoInvalidate();
			}
			else
			{
				bool_1 = true;
				UpdateSimulationAvailability();
				text = (flag ? SheetHelper.GetFileName() : SelectedPanel.Name);
				camCanvas.CurrentSheetName = text;
				SheetHelper.SaveSheet(camCanvas);
				if (flag)
				{
					UcSheetInfo ucSheetInfo = new UcSheetInfo(text, ref camCanvas);
					method_74(ucSheetInfo, text);
					pnlMultiSheet.Children.Add(ucSheetInfo);
					SelectedPanel.SetStaticSheetImage();
					SelectedPanel.IsSelected = false;
					SelectedPanel = ucSheetInfo;
				}
				camCanvas.SelectedPanel = SelectedPanel;
				if (flag2)
				{
					PartPanelHelper.LoadPartsToCamCanvas(camCanvas.GetCurrentCamShapes(), camCanvas, bool_0: false);
				}
				SelectedPanel.IsSelected = true;
				SelectedPanel.SetDynamicSheetImage();
			}
		}
		UpdateDocumentTitle();
		method_17();
	}

	private void method_149()
	{
		string path = FileManager.SelectWindowsFile(CommonEnums.FileExtension.DXF);
		if (path == null)
		{
			return;
		}
		StreamReader streamReader = new StreamReader(path, Encoding.ASCII);
		new BinaryReader(streamReader.BaseStream, streamReader.CurrentEncoding);
		char[] array = streamReader.ReadToEnd().ToCharArray();
		StringBuilder stringBuilder = new StringBuilder();
		char[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			char utf = array2[i];
			double result = 0.0;
			if (double.TryParse(utf.ToString(), out result))
			{
				stringBuilder.Append(result);
			}
			else
			{
				stringBuilder.Append(char.ConvertFromUtf32(utf));
			}
		}
		Common.ShowMessage(array.ToString());
		Common.ShowMessage(stringBuilder.ToString());
	}

	private void method_150(string string_1)
	{
		cadCanvas.ReadDXF(string_1);
		UpdateDocumentTitle();
		method_17();
	}

	private void method_151(string string_1)
	{
		cadCanvas.ReadImageFile(string_1);
		UpdateDocumentTitle();
		method_17();
	}

	private void method_152(string string_1)
	{
		cadCanvas.ReadCCA(string_1);
		UpdateDocumentTitle();
		method_17();
	}

	private void method_153(object sender, RoutedEventArgs e)
	{
		method_154();
	}

	private void method_154()
	{
		Common.ShowMessage(this, CommonFunction.GetUIMessage("FEATURE_UNDER_DEVELOPMENT"), CommonFunction.GetUIMessage("FEATURE_DEVELOPMENT_ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void method_157(object sender, RoutedEventArgs e)
	{
		method_2(new DrawCommand(), CommonEnums.eShape.RectangleUsingHeightWidth);
	}

	private void method_158(object sender, RoutedEventArgs e)
	{
		method_2(new DrawCommand(), CommonEnums.eShape.LineUsingInputDialog);
	}

	private void method_159(object sender, RoutedEventArgs e)
	{
		method_2(new DrawCommand(), CommonEnums.eShape.CircleUsingInputDialog);
	}

	private void method_160(object sender, RoutedEventArgs e)
	{
		method_2(new DrawCommand(), CommonEnums.eShape.PolygonUsingInputDialog);
	}

	private void method_161()
	{
		method_1(new NoneCommand());
	}

	private void method_162(CommonEnums.eMeasurementUnit eMeasurementUnit_1, bool bool_6)
	{
		CommonEnums.eMeasurementUnit currentMeasurementUnit = CommonConstants.CurrentMeasurementUnit;
		method_163(eMeasurementUnit_1);
		WPFCommonCanvas wPFCommonCanvas;
		ZoomControl camZoomControl;
		ZoomControl camZoomControl2;
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			wPFCommonCanvas = cadCanvas;
			camZoomControl = zoomControl;
			camZoomControl2 = CamZoomControl;
		}
		else
		{
			wPFCommonCanvas = camCanvas;
			camZoomControl = CamZoomControl;
			camZoomControl2 = zoomControl;
		}
		switch (eMeasurementUnit_1)
		{
		case CommonEnums.eMeasurementUnit.MM:
			if (currentMeasurementUnit == CommonEnums.eMeasurementUnit.INCH)
			{
				System.Drawing.Point point2 = cadCanvasDx.PointToScreen(new System.Drawing.Point(0, 0));
				float zoomValue = cadCanvasDx.GetZoomValue();
				float num = (zoomValue - 1f) / zoomValue * 100f;
				cadCanvasDx.Zoom(point2.X, point2.Y, 0f - num);
			}
			camZoomControl.ScaleByFactor = 0.05;
			camZoomControl2.ScaleByFactor = 0.05;
			if (!bool_6)
			{
				System.Windows.Point point_2 = wPFCommonCanvas.TranslatePoint(new System.Windows.Point(0.0, 0.0), camZoomControl);
				camZoomControl.DoZoomByMeasurementFactor(point_2, 0.06102374409473229);
				camZoomControl2.DoZoomByMeasurementFactor(point_2, 0.06102374409473229);
				camZoomControl.MinZoom /= 25.4;
				camZoomControl.MaxZoom /= 25.4;
				camZoomControl2.MinZoom /= 25.4;
				camZoomControl2.MaxZoom /= 25.4;
			}
			MaterialDataProvider.SetDbForMm();
			cadCanvas.DoInvalidate();
			camCanvas.DoInvalidate();
			break;
		case CommonEnums.eMeasurementUnit.INCH:
		{
			if (currentMeasurementUnit == CommonEnums.eMeasurementUnit.MM)
			{
				System.Drawing.Point point = cadCanvasDx.PointToScreen(new System.Drawing.Point(0, 0));
				cadCanvasDx.Zoom(point.X, point.Y, 2540f);
			}
			System.Windows.Point point_ = wPFCommonCanvas.TranslatePoint(new System.Windows.Point(0.0, 0.0), camZoomControl);
			camZoomControl.DoZoomByMeasurementFactor(point_, 16.387064);
			camZoomControl2.DoZoomByMeasurementFactor(point_, 16.387064);
			camZoomControl.ScaleByFactor = 1.6;
			camZoomControl2.ScaleByFactor = 1.6;
			camZoomControl.MinZoom *= 25.4;
			camZoomControl.MaxZoom *= 25.4;
			camZoomControl2.MinZoom *= 25.4;
			camZoomControl2.MaxZoom *= 25.4;
			MaterialDataProvider.SetDbForInch();
			cadCanvas.DoInvalidate();
			camCanvas.DoInvalidate();
			break;
		}
		}
	}

	private void method_163(CommonEnums.eMeasurementUnit eMeasurementUnit_1)
	{
		CommonConstants.Update(eMeasurementUnit_1);
		method_0(nameof(CamPanelUnit));
		if (camWorkspacePanel != null)
			camWorkspacePanel.Resources["CamPanelUnit"] = CamPanelUnit;
	}

	private void qabtnUndo_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnUndo);
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnUndo.HeaderResourceKey);
		}
		method_164();
	}

	private void qabtnRedo_Click(object sender, RoutedEventArgs e)
	{
		method_311(qabtnRedo);
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.SetCurrentCommandPostfixResourceKey(qabtnRedo.HeaderResourceKey);
		}
		method_165();
	}

	private void method_164()
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD && cadCanvas.CurrentCommand is DrawCommand)
		{
			(cadCanvas.CurrentCommand as DrawCommand).UpdateLayerGeometry();
			if (!cadCanvas.DataModel.CanUndo())
			{
				return;
			}
			if (cadCanvas.DataModel.UndoRedoBuffer.GetLastUndoCommand() is UndoRedoAdd undoRedoAdd && cadCanvas.NewDrawingObject != null)
			{
				IDrawObject firstDrawingObject = undoRedoAdd.GetFirstDrawingObject();
				if (firstDrawingObject == null)
				{
					return;
				}
				UnitPoint point = firstDrawingObject.ShapeParam.Points.First();
				cadCanvas.NewDrawingObject.ShapeParam.SetPoint(0, point);
			}
			TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(cadCanvas);
			cadCanvas.DataModel.DoUndo(cadCanvas);
			cadCanvas.DoInvalidate();
		}
		else
		{
			method_166(CommonEnums.eCommandType.Undo);
		}
	}

	private void method_165()
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD && cadCanvas.CurrentCommand is DrawCommand)
		{
			if (!cadCanvas.DataModel.CanRedo())
			{
				return;
			}
			if (cadCanvas.DataModel.UndoRedoBuffer.GetLastRedoCommand() is UndoRedoAdd undoRedoAdd && cadCanvas.NewDrawingObject != null)
			{
				IDrawObject firstDrawingObject = undoRedoAdd.GetFirstDrawingObject();
				if (firstDrawingObject == null)
				{
					return;
				}
				UnitPoint point = firstDrawingObject.ShapeParam.Points.Last();
				cadCanvas.NewDrawingObject.ShapeParam.SetPoint(0, point);
			}
			cadCanvas.DataModel.DoRedo(cadCanvas);
			cadCanvas.DoInvalidate();
		}
		else
		{
			method_166(CommonEnums.eCommandType.Redo);
		}
	}

	private void method_166(CommonEnums.eCommandType eCommandType_0)
	{
		method_1(new UndoRedoCommand(eCommandType_0));
		CurrentCommand.Execute();
		method_101(Configuration.GetConfiguration());
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAM || CurrentAppMode == CommonEnums.eApplicationMode.PipeCam)
		{
			camCanvas.SetCurrentCommandFromPreviousCommand();
		}
	}

	private void method_167(object sender, RoutedEventArgs e)
	{
		nestingTaskContext_0.CancelTask();
	}

	private void method_168(object sender, RoutedEventArgs e)
	{
		if (ibusyIndicator_0 != null)
		{
			ibusyIndicator_0.Cancel();
		}
	}

	private void method_169(object sender, RoutedEventArgs e)
	{
		if (ibusyIndicator_1 != null)
		{
			ibusyIndicator_1.Cancel();
		}
	}

	private void method_171(object sender, RoutedEventArgs e)
	{
		if (cadCanvas.DataModel.SelectedCount == 0)
		{
			Common.ShowMessage(SteelsCAM.Localization.LocalizedText.Get("Common.SelectionError"));
			return;
		}
		List<IDrawObject> list = cadCanvas.DataModel.SelectedObjects.ToList();
		list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.MText);
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
		float float_0 = 0.1f;
		double num = 0.5;
		if (cAMShapeTool != null)
		{
			CAMShapeTool cAMShapeTool2 = FPSimplifyHelper.DouglasPeuckerSimplify(cAMShapeTool, float_0);
			cadCanvas.DataModel.DeleteAllObject();
			cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ForEach(cadCanvas.DataModel.AddObject);
			cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(cadCanvas.DataModel.AddObject);
			});
			cAMShapeTool2.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(cadCanvas.DataModel.AddObject);
			});
			cAMShapeTool2.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(cadCanvas.DataModel.AddObject);
			});
		}
		else
		{
			List<CloseShapeTool> list2 = FPSimplifyHelper.ArrangeShapesInSequence(list, num);
			List<IDrawObject> list_0 = new List<IDrawObject>();
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				list_0.AddRange(FPSimplifyHelper.DouglasPeuckerSimplify(closeShapeTool_0.CloseShapeParam.DrawingObjects, float_0));
			});
			cadCanvas.DataModel.DeleteAllObject();
			cadCanvas.DataModel.AddObject(list_0);
		}
		cadCanvas.DoInvalidate();
	}

	private void method_172(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			List<string> list_0 = new List<string>();
			List<string> list = Directory.GetFiles("D:\\Shapes", "*.dxf", SearchOption.AllDirectories).ToList();
			list.ForEach((string string_0) =>
			{
				CAMShapeTool cAMShapeTool = smethod_2(string_0);
				if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
				{
					list_0.Add(string_0);
				}
			});
			StreamWriter streamWriter = File.CreateText("invalidDXFFiles.txt");
			list_0.ForEach(streamWriter.WriteLine);
			streamWriter.Close();
			Common.ShowMessage(string.Format(SteelsCAM.Localization.LocalizedText.Get("Diagnostics.ProcessedWithFailures"), list_0.Count));
		}
		else
		{
			(from idrawObject_0 in camCanvas.DataModel.SelectedObjects
				where idrawObject_0.ObjectType == CommonEnums.eShape.CAMShape
				select (CAMShapeTool)idrawObject_0).ToList();
		}
	}

	private void method_173(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			return;
		}
		if (camCanvas.DataModel.DrawingObjects.Count == 0)
		{
			List<IDrawObject> list = new DXFImportExportExtended().Open("D:\\Projects\\V4Errors\\May\\03May2012\\example2\\camur eleme suzgeci.dxf");
			CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
			cAMShapeTool.Move(new UnitPoint(0.0 - cAMShapeTool.CurrentLocation.Left, 0.0 - cAMShapeTool.CurrentLocation.Top));
			cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
			cAMShapeTool.UpdateMeasurements();
			CAMShapeTool drawObject = cAMShapeTool.Clone() as CAMShapeTool;
			CAMShapeTool cAMShapeTool2 = cAMShapeTool.Clone() as CAMShapeTool;
			cAMShapeTool2.Move(new UnitPoint(500.0, 500.0));
			cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
			cAMShapeTool.UpdateMeasurements();
			camCanvas.DataModel.AddObject(drawObject);
			camCanvas.DataModel.AddObject(cAMShapeTool2);
			camCanvas.DoInvalidate();
		}
		else if (camCanvas.DataModel.SelectedCount != 0)
		{
			CAMShapeTool cAMShapeTool3 = camCanvas.DataModel.SelectedObjects.First() as CAMShapeTool;
			UnitPoint unitPoint_ = new UnitPoint(cAMShapeTool3.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top);
			camCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended(camCanvas.DataModel.SelectedObjects.ToList(), ref unitPoint_, CommonEnums.eCommandType.Move, camCanvas);
			unitPoint_ = new UnitPoint(unitPoint_.XWhole + 100.0, unitPoint_.YWhole + 100.0);
			camCanvas.MCommandHelper.HandleMouseMoveCAMShapeForMoveExtended(camCanvas.ConfigurationSettings.DistanceBetweenShapes, ref unitPoint_);
			if (camCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended(camCanvas.DataModel.SelectedObjects.ToList(), ref unitPoint_, CommonEnums.eCommandType.Move, camCanvas))
			{
				camCanvas.DataModel.RemoveSelectedObjects();
			}
			camCanvas.DoInvalidate();
		}
	}

	private static bool smethod_3(string string_1)
	{
		int num = 0;
		while (true)
		{
			if (num < string_1.Length)
			{
				char c = string_1[num];
				if (c != '.' && !char.IsNumber(c))
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	private void txtRotationAngle_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !smethod_3(e.Text);
		base.OnPreviewTextInput(e);
	}

	private void method_174(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (e.Source is System.Windows.Controls.TextBox textBox && string.IsNullOrEmpty(textBox.Text))
		{
			textBox.Text = "0";
		}
	}

	private void txtRotationAngle_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (double.TryParse(txtRotationAngle.Text, out var result))
		{
			cadCanvas.ConfigurationSettings.RotationAngle = result;
			Configuration.Save(cadCanvas.ConfigurationSettings);
			Configuration.ReadAndUpdateLastJobConfig();
		}
		else
		{
			txtRotationAngle.Text = cadCanvas.ConfigurationSettings.RotationAngle.ToString();
		}
	}

	private void txtMicroJointLenght_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (double.TryParse(txtMicroJointLenght.Text, out var result) && result > 0.0)
		{
			camCanvas.ConfigurationSettings.MicroJointLength = result;
			Configuration.Save(camCanvas.ConfigurationSettings);
			Configuration.ReadAndUpdateLastJobConfig();
		}
		else
		{
			txtMicroJointLenght.Text = Math.Round(camCanvas.ConfigurationSettings.MicroJointLength, (camCanvas.ConfigurationSettings.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 2 : 3).ToString();
		}
	}

	private void btnAutonestRemaningShape_Click(object sender, RoutedEventArgs e)
	{
		method_61();
	}

	private void method_175(object sender, RoutedEventArgs e)
	{
		method_1(new RedefineSheetSizeCommand());
		CurrentCommand.Execute();
	}

	private void btnSaveSheetStock_Click(object sender, RoutedEventArgs e)
	{
	}

	private bool SaveCamNesting(string name, bool showSuccess)
	{
		if (!method_177(camCanvas, name))
		{
			Common.ShowMessage(this, CommonFunction.GetUIMessage("FAILED_TO_SAVE_SHEET"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (showSuccess)
		{
			Common.ShowMessage(this, CommonFunction.GetUIMessage("SHEET_NESTING_SAVED"), "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		return true;
	}

	private bool method_177(WPFCamCanvas canvas, string name)
	{
		string directory = ApplicationExtensions.SheetStockHoldingDirectory();
		Directory.CreateDirectory(directory);
		canvas.SaveShapesToMultiSheetDirectory();
		int activeIndex = canvas.CurrentSheetIndex;
		string previousGroup = canvas.NestingGroupId;
		bool multipleSheets = canvas.MultiSheetFileNames.Count > 1;
		try
		{
			canvas.NestingGroupId = Guid.NewGuid().ToString();
			for (int i = 0; i < canvas.MultiSheetFileNames.Count; i++)
			{
				if (multipleSheets)
				{
					if (!SheetHelper.LoadSheet(canvas.MultiSheetFileNames[i], out var sheet))
					{
						return false;
					}
					canvas.ClearAll();
					SheetHelper.LoadCanvasFromSheetInfo(sheet, canvas);
					SheetHelper.SetCanvasSize(canvas, sheet);
				}
				string stockName = method_178(name, ".ssh", directory, i + 1);
				if (!method_179(stockName, Path.Combine(directory, stockName + ".ssh"), canvas))
				{
					return false;
				}
			}
			return true;
		}
		finally
		{
			if (multipleSheets)
			{
				RestoreStockSaveSheet(canvas, activeIndex);
			}
			canvas.NestingGroupId = previousGroup;
		}
	}

	private static void RestoreStockSaveSheet(WPFCamCanvas canvas, int index)
	{
		if (SheetHelper.LoadSheet(canvas.MultiSheetFileNames[index], out var sheet))
		{
			canvas.ClearAll();
			SheetHelper.LoadCanvasFromSheetInfo(sheet, canvas);
			SheetHelper.SetCanvasSize(canvas, sheet);
			canvas.DoInvalidate();
		}
	}

	private string method_178(string string_1, string string_2, string string_3, int int_1)
	{
		int num = 0;
		string text = ((int_1 < 0) ? string_1 : (string_1 + "-" + int_1));
		string text2 = text;
		string path = Path.Combine(string_3, text2 + string_2);
		while (File.Exists(path))
		{
			num++;
			text2 = text + "-" + num;
			path = Path.Combine(string_3, text2 + string_2);
		}
		return text2;
	}

	private bool method_179(string stockName, string metadataPath, WPFCamCanvas canvas)
	{
		var settings = canvas.ConfigurationSettings;
		DataSet machine = new MachineMaster().FetchByMachineID(settings.MachineId);
		if (machine.Tables[0].Rows.Count == 0)
		{
			return false;
		}
		DataSet material = new MaterialMaster().FetchByMaterialID(settings.MaterialId);
		DataSet materialType = new MaterialType().FetchByMaterialTypeID(settings.MaterialTypeId);
		DataSet thickness = new MaterialThickness().FetchByMaterialThicknessID(settings.MaterialThicknessId);
		string nestPath = Path.Combine(Path.GetDirectoryName(metadataPath), Guid.NewGuid().ToString("N") + ".nest");
		var stock = new SheetStockDetails
		{
			MachineId = settings.MachineId,
			MachineName = machine.Tables[0].Rows[0]["MachineType"].ToString(),
			StockSheetId = canvas.StockSheetId,
			Code = stockName,
			Height = settings.SheetHeight,
			Width = settings.SheetWidth,
			MaterialId = settings.MaterialId,
			MaterialName = Convert.ToString(material.Tables[0].Rows[0]["MaterialName"]),
			MaterialTypeId = settings.MaterialTypeId,
			MaterialThicknessId = settings.MaterialThicknessId,
			MaterialTypeName = Convert.ToString(materialType.Tables[0].Rows[0]["MaterialTypeName"]),
			MaterialThicknessName = thickness.Tables[0].Rows[0]["Thickness"].ToString().ConvertToDoubleSafe(),
			MeasurementUnit = settings.MeasurementUnit,
			Quantity = canvas.CurrentSheetReplicateCount,
			SheetFilePath = Path.GetFileName(nestPath),
			IsRemnant = canvas.RemnantShape != null || !canvas.RemnantShapes.IsNullOrEmpty()
		};
		string temporaryMetadata = Path.ChangeExtension(nestPath, ".tmp");
		bool saved = false;
		try
		{
			if (!SheetHelper.SaveNestedSheet(canvas, nestPath) || !SerializationHelper.ProtoSerialize(stock, temporaryMetadata))
			{
				return false;
			}
			File.Move(temporaryMetadata, metadataPath);
			saved = true;
			return true;
		}
		finally
		{
			if (!saved)
			{
				File.Delete(temporaryMetadata);
				File.Delete(nestPath);
			}
		}
	}

	private void btnOpenSheetStock_Click(object sender, RoutedEventArgs e)
	{
	}

	private void method_181(object sender, OpenFileCommand.OpenNestingEventArgs e)
	{
		var sheets = e.SelectedFiles.Select(SheetHelper.LoadSheet).ToList();
		OpenNestingSheets(sheets, e.MaterialThicknessId, e.SelectedSSHFiles);
	}

	private void OpenNestingSheets(List<SheetInfo> sheets, int materialThicknessId, List<SheetStockDetails> selectedStock)
	{
		bool hasToolPathOrRemnants = sheets.Any(sheet =>
			sheet.ToolPath?.Count > 1 || sheet.RemnantTool != null || !sheet.RemnantTools.IsNullOrEmpty());
		bool flag2 = false;
		if (hasToolPathOrRemnants)
		{
			DialogResult dialogResult = Common.ShowMessage(this, CommonFunction.GetUIMessage("DO_YOU_WANT_TO_LOAD_REMANT_TOOLPATH"), CommonFunction.GetUIMessage("OPEN_NESTING_CAPTION"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dialogResult == System.Windows.Forms.DialogResult.Yes)
			{
				flag2 = true;
			}
		}
		foreach (SheetInfo item in sheets)
		{
			if (!flag2)
			{
				item.RemnantTool = null;
				item.RemnantTools = null;
				item.ToolPath.Clear();
			}
			if (!string.IsNullOrEmpty(item.NestingGroupId))
			{
				bool flag3 = false;
				if (camCanvas.PartsCollection.Count == 0)
				{
					method_183(selectedStock);
				}
				foreach (string multiSheetFileName in camCanvas.MultiSheetFileNames)
				{
					SheetHelper.LoadSheet(multiSheetFileName, out var sheetInfo_2);
					if (sheetInfo_2 == null || string.IsNullOrEmpty(sheetInfo_2.NestingGroupId) || !sheetInfo_2.NestingGroupId.Equals(item.NestingGroupId))
					{
						continue;
					}
					foreach (IPartInfo item2 in item.PartsColletion)
					{
						if (item2 is GroupedPartInfo)
						{
							continue;
						}
						foreach (IPartInfo item3 in camCanvas.PartsCollection)
						{
							if (!(item3 is GroupedPartInfo) && item3.Part.Id.Equals(item2.Part.Id))
							{
								item3.NestedParts += item2.NestedParts * item.ReplicationCount;
							}
						}
					}
					flag3 = true;
					break;
				}
				if (flag3)
				{
					method_184(camCanvas, item);
				}
				else
				{
					method_185(camCanvas, item, materialThicknessId);
				}
			}
			else
			{
				method_185(camCanvas, item, materialThicknessId);
			}
			SheetHelper.LoadSheetMarginsToCanvas(camCanvas, item);
			SheetHelper.LoadPartSpacingToCanvas(camCanvas, item);
			int num = 1;
			string path = camCanvas.MultiSheetFileNames.Count + 1 + ".CCM";
			string text = Path.Combine(ApplicationExtensions.MultiSheetDirectory(), path);
			while (File.Exists(text))
			{
				num++;
				path = camCanvas.MultiSheetFileNames.Count + num + ".CCM";
				text = Path.Combine(ApplicationExtensions.MultiSheetDirectory(), path);
			}
			item.FileName = text;
			SheetHelper.SaveSheet(item);
			UcSheetInfo ucSheetInfo = new UcSheetInfo(text, ref camCanvas);
			method_74(ucSheetInfo, text);
			pnlMultiSheet.Children.Add(ucSheetInfo);
			SelectedPanel.IsSelected = false;
			SelectedPanel = ucSheetInfo;
			camCanvas.SelectedPanel = SelectedPanel;
			camCanvas.CurrentSheetName = SelectedPanel.Name;
			SelectedPanel.IsSelected = true;
			WPFManualNesting.SetSheetRectange(camCanvas);
			SelectedPanel.SheetRepeatCount = camCanvas.CurrentSheetReplicateCount;
			SelectedPanel.SetDynamicSheetImage();
			method_134(bool_6: true);
		}
		ObjectDataProvider objectDataProvider = new ObjectDataProvider();
		using (objectDataProvider.DeferRefresh())
		{
			objectDataProvider.ObjectInstance = MachineMasterDataProvider.GetMachineMasterDataProvider();
			objectDataProvider.MethodName = "GetMachineType";
			objectDataProvider.MethodParameters.Add(camCanvas.ConfigurationSettings.MachineId);
		}
		string text2 = ((objectDataProvider.Data == null) ? string.Empty : objectDataProvider.Data.ToString().ToUpper());
		camCanvas.ConfigurationSettings.IsLaserMachine = CommonConstants.MachineTypes.IsLaserMachine(text2);
		camCanvas.CalculateRemnantSheetArea();
		method_81();
		method_161();
	}

	private void method_182(string string_1, string string_2, string string_3, string string_4)
	{
		string text = FindResource("Machine").ToString();
		string text2 = FindResource("Material").ToString();
		string text3 = FindResource("MaterialType").ToString();
		string text4 = FindResource("Thickness").ToString();
		if (double.TryParse(string_4, NumberStyles.Float, CultureInfo.InvariantCulture, out double thickness))
		{
			string_4 = thickness.ToString(CultureInfo.CurrentUICulture) + " " + CamPanelUnit;
		}
		CamJobSummary = string.Join(" · ", new[] { string_1, string_2, string_3, string_4 }
			.Where(value => !string.IsNullOrWhiteSpace(value)));
		SheetInfoToopTip = "  " + text + ": " + string_1 + Environment.NewLine + "  " + text2 + ": " + string_2 + Environment.NewLine + "  " + text3 + ": " + string_3 + Environment.NewLine + "  " + text4 + ": " + string_4;
	}

	private void method_183(List<SheetStockDetails> list_2)
	{
		CamJobSummary = string.Empty;
		SheetInfoToopTip = "";
		try
		{
			SheetStockDetails sheetStockDetails = list_2.FirstOrDefault();
			if (sheetStockDetails != null)
			{
				string materialName = sheetStockDetails.MaterialName;
				string string_ = sheetStockDetails.MaterialThicknessName.ToString();
				string materialTypeName = sheetStockDetails.MaterialTypeName;
				string string_2;
				if (sheetStockDetails.MachineName == null)
				{
					MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
					string machineId = materialMasterDataProvider.GetMachineId(sheetStockDetails.MaterialId);
					int machineId2 = Convert.ToInt32(machineId);
					MachineMasterDataProvider machineMasterDataProvider = MachineMasterDataProvider.GetMachineMasterDataProvider();
					string_2 = machineMasterDataProvider.GetMachineType(machineId2);
					sheetStockDetails.MachineId = machineId2;
				}
				else
				{
					string_2 = sheetStockDetails.MachineName;
				}
				method_182(string_2, materialName, materialTypeName, string_);
				Configuration configuration = Configuration.GetConfiguration();
				configuration.MaterialId = sheetStockDetails.MaterialId;
				configuration.MaterialThicknessId = sheetStockDetails.MaterialThicknessId;
				configuration.MaterialTypeId = sheetStockDetails.MaterialTypeId;
				configuration.MachineId = sheetStockDetails.MachineId;
				Configuration.Save(configuration);
				Configuration.ReadAndUpdateLastJobConfig();
			}
		}
		catch
		{
			CamJobSummary = string.Empty;
			SheetInfoToopTip = string.Empty;
		}
	}

	private void method_184(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0)
	{
		wpfcamCanvas_0.SaveShapesToMultiSheetDirectory();
		wpfcamCanvas_0.ClearAll();
		wpfcamCanvas_0.OriginPoint = sheetInfo_0.OriginPoint;
		wpfcamCanvas_0.NestingGroupId = sheetInfo_0.NestingGroupId;
		wpfcamCanvas_0.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
		wpfcamCanvas_0.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
		List<DimensionToolV7> allDimensionShapes = sheetInfo_0.GetAllDimensionShapes();
		if (!allDimensionShapes.IsNullOrEmpty())
		{
			wpfcamCanvas_0.DataModel.DimensionLayer.AddObject(allDimensionShapes.Cast<IDrawObject>().ToList());
		}
		wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
		wpfcamCanvas_0.StockSheetId = sheetInfo_0.StockSheetId;
		SheetHelper.SetCanvasSize(wpfcamCanvas_0, sheetInfo_0);
		wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
		wpfcamCanvas_0.RebuildCanvasGeometry();
		wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
		foreach (IPartInfo ipartInfo_0 in sheetInfo_0.PartsColletion)
		{
			if (ipartInfo_0 is GroupedPartInfo)
			{
				continue;
			}
			foreach (IPartInfo item in wpfcamCanvas_0.PartsCollection)
			{
				if (item is GroupedPartInfo || !item.Part.Id.Equals(ipartInfo_0.Part.Id))
				{
					continue;
				}
				List<CAMShapeTool> list = (from camshapeTool_0 in wpfcamCanvas_0.GetCamShapes()
					where camshapeTool_0.Data != null && camshapeTool_0.Data.Equals(ipartInfo_0.Data)
					select camshapeTool_0).ToList();
				foreach (CAMShapeTool item2 in list)
				{
					item2.Data = item.Data;
				}
				ipartInfo_0.Data = item.Data;
			}
		}
		method_186();
		wpfcamCanvas_0.DoInvalidate();
	}

	private void method_185(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_1)
	{
		double num = Convert.ToDouble(new MaterialThickness().GetOffSetValueforSelectedThicknessId(int_1));
		if (wpfcamCanvas_0.MultiSheetFileNames.Count == 0)
		{
			pnlMultiSheet.Children.Clear();
		}
		else
		{
			wpfcamCanvas_0.SaveShapesToMultiSheetDirectory();
		}
		wpfcamCanvas_0.ClearAll();
		wpfcamCanvas_0.OriginPoint = sheetInfo_0.OriginPoint;
		wpfcamCanvas_0.NestingGroupId = sheetInfo_0.NestingGroupId;
		wpfcamCanvas_0.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
		wpfcamCanvas_0.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
		List<DimensionToolV7> allDimensionShapes = sheetInfo_0.GetAllDimensionShapes();
		if (!allDimensionShapes.IsNullOrEmpty())
		{
			wpfcamCanvas_0.DataModel.DimensionLayer.AddObject(allDimensionShapes.Cast<IDrawObject>().ToList());
		}
		wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
		wpfcamCanvas_0.StockSheetId = sheetInfo_0.StockSheetId;
		SheetHelper.SetCanvasSize(wpfcamCanvas_0, sheetInfo_0);
		if (sheetInfo_0.PartsColletion != null)
		{
			PartPanelHelper.MergePartsCollection(sheetInfo_0.PartsColletion, wpfcamCanvas_0, num);
			wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
			wpfcamCanvas_0.RebuildCanvasGeometry();
			wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
		}
		method_186();
		wpfcamCanvas_0.DoInvalidate();
	}

	private void method_186()
	{
		List<UsedPortionTool> existingUsedPortionTools = RemnantHelper.GetExistingUsedPortionTools(camCanvas);
		List<RemnantTool> list = RemnantHelper.ResolveRemnants(null, camCanvas.RemnantShapes, existingUsedPortionTools, camCanvas.CanvasRect, camCanvas.ConfigurationSettings.LeadCuttingOffset);
		if (list == null || camCanvas.RemnantShapes == null)
		{
			return;
		}
		bool flag = false;
		ToolPath toolPath_0 = camCanvas.ToolPath;
		if (toolPath_0 != null)
		{
			List<LeadPoint> list_0 = toolPath_0.Where((LeadPoint leadPoint_0) => leadPoint_0 is RemnantLeadPoint).ToList();
			if (list_0 != null && list_0.Count > 0)
			{
				flag = true;
				camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					list_0.ForEach((LeadPoint leadPoint_0) =>
					{
						toolPath_0.Remove(leadPoint_0);
					});
				});
			}
		}
		camCanvas.DeleteAllRemnant();
		camCanvas.AddRemnants(list);
		if (flag && camCanvas.RemnantShapes != null && camCanvas.RemnantShapes.Count > 0)
		{
			LeadHelper.InitializeLeadValidationParameters(camCanvas);
			LeadHelper.SetLeadValidationParameters();
			camCanvas.ToolPath.GenerateToolPathAsPerSequence();
		}
	}

	private void method_187(object sender, RoutedEventArgs e)
	{
		List<CommonEnums.OptionDialogTabs> list = new List<CommonEnums.OptionDialogTabs>();
		list.Add(CommonEnums.OptionDialogTabs.SheetSize);
		list.Add(CommonEnums.OptionDialogTabs.SheetMargins);
		list.Add(CommonEnums.OptionDialogTabs.LeadInLeadOut);
		list.Add(CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy);
		list.Add(CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy);
		list.Add(CommonEnums.OptionDialogTabs.BevelCut);
		List<CommonEnums.OptionDialogTabs> list2 = list;
		FrmOptionDialog frmOptionDialog_0 = new FrmOptionDialog(list2);
		frmOptionDialog_0.DialogMode = Mode.OptionDialog;
		frmOptionDialog_0.SettingsChanged += (object obj, EventArgs e2) =>
		{
			method_100();
			frmOptionDialog_0.RemoveEventHandlers();
		};
		frmOptionDialog_0.ShowDialog();
	}

	private void btnCost_Click(object sender, RoutedEventArgs e)
	{
		DialogHelper.ShowAvaloniaDialog(this, new FrmConsumableCostManagment());
	}

	private void method_188(object sender, RoutedEventArgs e)
	{
		CommonEnums.SheetPosition sheetPosition = camCanvas.ConfigurationSettings.SheetPosition;
		CommonEnums.eMeasurementUnit measurementUnit = camCanvas.ConfigurationSettings.MeasurementUnit;
		bool isFillPartsWithColor = camCanvas.ConfigurationSettings.IsFillPartsWithColor;
		List<CommonEnums.OptionDialogTabs> list = new List<CommonEnums.OptionDialogTabs>();
		list.Add(CommonEnums.OptionDialogTabs.Display);
		list.Add(CommonEnums.OptionDialogTabs.ObjectSnap);
		List<CommonEnums.OptionDialogTabs> list2 = list;
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAM || CurrentAppMode == CommonEnums.eApplicationMode.PipeCam)
		{
			list2.Add(CommonEnums.OptionDialogTabs.PDFSettings);
			list2.Add(CommonEnums.OptionDialogTabs.LeadInLeadOut);
			list2.Add(CommonEnums.OptionDialogTabs.BevelCut);
			list2.Add(CommonEnums.OptionDialogTabs.SheetPosition);
			list2.Add(CommonEnums.OptionDialogTabs.FileManagement);
			list2.Add(CommonEnums.OptionDialogTabs.ExcelExportSetting);
		}
		list2.Add(CommonEnums.OptionDialogTabs.Tolerances);
		List<IPartInfo> list_ = camCanvas.ActivePartsCollection.ToList();
		FrmOptionDialog frmOptionDialog_0 = new FrmOptionDialog(list2, list_, autosave: true)
		{
			DialogMode = Mode.OptionDialog,
			CamCanvas = ((CurrentAppMode == CommonEnums.eApplicationMode.CAM || CurrentAppMode == CommonEnums.eApplicationMode.PipeCam) ? camCanvas : null)
		};
		CommonEnums.eMeasurementUnit eMeasurementUnit_0 = camCanvas.ConfigurationSettings.MeasurementUnit;
		frmOptionDialog_0.LanguageChanged += (sender, args) =>
		{
			RefreshInterfaceLanguage();
			ucDrawingInputControlBase_0?.SetLanguangeDictionary();
		};
		frmOptionDialog_0.SettingsChanged += (object obj, EventArgs e2) =>
		{
			method_100();
			frmOptionDialog_0.RemoveEventHandlers();
			if (eMeasurementUnit_0 != Configuration.GetConfiguration().MeasurementUnit)
			{
				method_189(eMeasurementUnit_0);
			}
			if (!cadCanvas.ConfigurationSettings.SnapPointSettings.TemporaryTrackSnapPointEnable)
			{
				TemporaryTrackSnapPointHelper.ClearTemporaryTrackingPointsAndObjects(cadCanvas);
			}
			if (!cadCanvas.ConfigurationSettings.IsCrossHairLinesVisible)
			{
				TemporaryTrackSnapPointHelper.ClearCrossHairLines(cadCanvas);
			}
			else
			{
				TemporaryTrackSnapPointHelper.InitializeCursorCrossHairLines(cadCanvas);
			}
			if (ucDrawingInputControlBase_0 != null)
			{
				ucDrawingInputControlBase_0.SetLanguangeDictionary();
			}
			method_25();
			if (frmOptionDialog_0.ucOptionDialog.IsShowBevelSideChanged || frmOptionDialog_0.ucOptionDialog.IsShowBevelTopChanged || frmOptionDialog_0.ucOptionDialog.IsShowBevelBottomChanged)
			{
				camCanvas.ToolPath.UpdateToolPathDrawing();
				camCanvas.DataModel.ActiveLayer.IsDirty = true;
			}
		};
		frmOptionDialog_0.ShowDialog();
		if ((CurrentAppMode != CommonEnums.eApplicationMode.CAM && CurrentAppMode != CommonEnums.eApplicationMode.PipeCam) || camCanvas == null)
		{
			return;
		}
		if (camCanvas.ToolPath != null)
		{
			camCanvas.ToolPath.UpdateToolPathDrawing();
		}
		if (sheetPosition != camCanvas.ConfigurationSettings.SheetPosition)
		{
			method_259(camCanvas.ConfigurationSettings.SheetPosition);
		}
		if (measurementUnit != camCanvas.ConfigurationSettings.MeasurementUnit)
		{
			camCanvas.RebuildCanvasGeometry();
		}
		if (isFillPartsWithColor != camCanvas.ConfigurationSettings.IsFillPartsWithColor)
		{
			SteelsCAM.CadCam.WPFCanvas.Display.IsFillCamShapes = camCanvas.ConfigurationSettings.IsFillPartsWithColor;
			List<IPartInfo> list3 = camCanvas.PartsCollection.ToList();
			camCanvas.PartsCollection.Clear();
			list3.ForEach((IPartInfo ipartInfo_0) =>
			{
				camCanvas.PartsCollection.Add(ipartInfo_0);
			});
		}
		if (SelectedPanel != null)
		{
			SelectedPanel.SetDynamicSheetImage();
		}
		camCanvas.DoInvalidate();
	}

	private void method_189(CommonEnums.eMeasurementUnit eMeasurementUnit_1)
	{
		try
		{
			double factorForMeasurementUnitConversion = ConversionHelper.GetFactorForMeasurementUnitConversion(eMeasurementUnit_1);
			if (pnlMultiSheet != null)
			{
				foreach (object child in pnlMultiSheet.Children)
				{
					if (child is UcSheetInfo)
					{
						UcSheetInfo ucSheetInfo = child as UcSheetInfo;
						ucSheetInfo.UpdateSheetSize(ucSheetInfo.SheetSize.Width * factorForMeasurementUnitConversion, ucSheetInfo.SheetSize.Height * factorForMeasurementUnitConversion);
						string name = ucSheetInfo.Name;
						if (SheetHelper.LoadSheet(name, out var sheetInfo_) && sheetInfo_ != null)
						{
							sheetInfo_.SheetSize = new System.Drawing.SizeF((float)ucSheetInfo.SheetSize.Width, (float)ucSheetInfo.SheetSize.Height);
							SheetHelper.SaveSheet(sheetInfo_);
						}
					}
				}
				return;
			}
			if (SelectedPanel != null)
			{
				SelectedPanel.SetDynamicSheetImage();
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_190()
	{
		dynamicControlContainer.Content = null;
		spDynamicControl.Visibility = Visibility.Collapsed;
	}

	private void method_191()
	{
		btnNewJob_Click(null, null);
	}

	private void btnStandardShapeLib_Click(object sender, RoutedEventArgs e)
	{
		method_311(btnStandardShapeLib);
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.SetCurrentCommandPostfixResourceKey(btnStandardShapeLib.HeaderResourceKey);
			method_195();
		}
	}

	private void method_195()
	{
		try
		{
			camCanvas.SetStatusBarMessage(cadCanvas.GetStatusBarMessage("SHAPELIBRARY"), cadCanvas.GetStatusBarMessage("SELECT_SHAPE"));
			StandardPartGallery standardPartGallery = new StandardPartGallery(StandardPartWindowMode.CAD);
			standardPartGallery.CurrentCanvas = cadCanvas;
			StandardPartGallery standardPartGallery2 = standardPartGallery;
			standardPartGallery2.ShowDialog();
			Activate();
			List<List<IDrawObject>> list = standardPartGallery2._lstAddedShapes.Select((AddPartDataGrid addPartDataGrid_0) => addPartDataGrid_0.DrawingShapes).ToList();
			standardPartGallery2.DisposeResources();
			if (list.IsNullOrEmpty())
			{
				return;
			}
			cadCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			list.ForEach((List<IDrawObject> list_2) =>
			{
				list_2.ForEach((IDrawObject idrawObject_0) =>
				{
					SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(cadCanvas.DataModel.DrawingObjects);
					CAMShapeTool cAMShapeTool = idrawObject_0 as CAMShapeTool;
					SteelsCAM.DrawingGeometry.RectangleF boundingBox = cAMShapeTool.BoundingBox;
					UnitPoint unitPoint_ = new UnitPoint(boundingRectangle.X - boundingBox.X, boundingRectangle.Bottom - boundingBox.Top);
					cAMShapeTool.MoveShape(unitPoint_);
					cAMShapeTool.UpdateMeasurementsAndLocation();
					List<CloseShapeTool> allCloseShapes = ShapeHelper.GetAllCloseShapes(cAMShapeTool.CAMShapeParam, CommonEnums.eArc3PDirection.kCW);
					allCloseShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
					{
						closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject drawObject) =>
						{
							drawObject.IsSelected = false;
							cadCanvas.DataModel.AddObject(cadCanvas.DataModel.ActiveLayer, drawObject);
						});
					});
				});
			});
			cadCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			method_17();
			cadCanvas.SetStatusBarMessage(cadCanvas.GetStatusBarMessage("IDLE_MODE"));
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_196()
	{
		Dispatcher.EnsureUIThread(() =>
		{
			dynamicControlContainer.Content = null;
			spDynamicControl.Visibility = Visibility.Collapsed;
			CurrentCommand.CurrentCanvas.SetCommand(new SelectCommand());
		});
	}

	private void method_197()
	{
		Dispatcher.EnsureUIThread(() =>
		{
			drawingStatusBar.SetPopupStatus(string.Empty);
		});
	}

	private void method_198(string string_1)
	{
		Dispatcher.EnsureUIThread(() =>
		{
			drawingStatusBar.SetPopupStatus(string_1);
		});
	}

	private void method_199(object sender, SizeChangedEventArgs e)
	{
		Configuration configuration = Configuration.GetConfiguration();
		if (configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH)
		{
			method_17();
		}
	}

	private void CamAddSheet_Click(object sender, RoutedEventArgs e)
	{
		if (IsPipeCamPanel)
		{
			method_321(sender, e);
		}
		else
		{
			method_67(sender, e);
		}
	}

	private void CamSheetSize_Click(object sender, RoutedEventArgs e)
	{
		if (IsPipeCamPanel)
		{
			method_322(sender, e);
		}
		else
		{
			method_175(sender, e);
		}
	}

	private void CamSheetMargins_Click(object sender, RoutedEventArgs e)
	{
		if (IsPipeCamPanel)
		{
			method_323(sender, e);
		}
		else
		{
			method_242(sender, e);
		}
	}

	private void CamCuttingStrategy_Click(object sender, RoutedEventArgs e)
	{
		if (IsPipeCamPanel)
		{
			method_325(sender, e);
		}
		else
		{
			method_91(sender, e);
		}
	}

	private void btnMicroJoint_Click(object sender, RoutedEventArgs e)
	{
		method_1(new MicroJointCommand());
	}

	private void btnDeleteMicroJoint_Click(object sender, RoutedEventArgs e)
	{
		camCanvas.ClearStatusBarMessage();
		method_1(new DeleteMicroJointCommand());
	}

	private void btnSpline_Click(object sender, RoutedEventArgs e)
	{
		method_32(CommonEnums.eShape.Spline, btnSpline);
	}

	private void btnDeleteMicroJointAll_Click(object sender, RoutedEventArgs e)
	{
		camCanvas.ClearStatusBarMessage();
		method_1(new DeleteMicroJointAllCommand());
		camCanvas.CurrentCommand.Execute();
	}

	private void btnDeleteConnectedPartsAll_Click(object sender, RoutedEventArgs e)
	{
		camCanvas.ClearStatusBarMessage();
		method_1(new DeletePartConnectionAllCommand());
		camCanvas.CurrentCommand.Execute();
	}

	public void OpenCADContextMenu()
	{
		drawingInputControlPopup.DisableFocus();
		cadCanvasDxHost.ContextMenu = null;
		bool bool_ = CurrentCommand != null && !(CurrentCommand is NoneCommand) && !(CurrentCommand is SelectCommand);
		cadCanvasDxHost.ContextMenu = method_203(bool_);
		if (cadCanvasDxHost.ContextMenu == null)
		{
			cadCanvas.EnableMouseMove();
			drawingInputControlPopup.EnableFocus();
			drawingInputControlPopup.FocusControl();
		}
		else
		{
			cadCanvas.DisableMouseMove();
			cadCanvasDxHost.ContextMenu.Closed += method_200;
			cadCanvasDxHost.ContextMenu.PlacementTarget = cadCanvasDxHost;
			cadCanvasDxHost.ContextMenu.Placement = PlacementMode.MousePoint;
			cadCanvasDxHost.ContextMenu.IsOpen = true;
		}
	}

	public void OpenCAMContextMenu()
	{
		camCanvasDxHost.ContextMenu = null;
		if (CurrentCommand != null && !(CurrentCommand is MoveCommand) && !(CurrentCommand is RotateCommand) && !(CurrentCommand is ManualNestingCommand) && !(CurrentCommand is CopyCommand) && !(CurrentCommand is CopyAsArrayCommand) && !(CurrentCommand is ZoomCommand))
		{
			if (CurrentCommand is NoneCommand)
			{
				method_1(new SelectCommand());
			}
			bool bool_ = method_202();
			camCanvasDxHost.ContextMenu = method_204(bool_);
			if (camCanvasDxHost.ContextMenu == null)
			{
				camCanvas.EnableMouseMove();
				return;
			}
			camCanvas.DisableMouseMove();
			camCanvasDxHost.ContextMenu.Closed += method_201;
			camCanvasDxHost.ContextMenu.PlacementTarget = camCanvasDxHost;
			camCanvasDxHost.ContextMenu.Placement = PlacementMode.MousePoint;
			camCanvasDxHost.ContextMenu.IsOpen = true;
		}
	}

	private void method_200(object sender, RoutedEventArgs e)
	{
		cadCanvas.EnableMouseMove();
		drawingInputControlPopup.EnableFocus();
		drawingInputControlPopup.FocusControl();
	}

	private void method_201(object sender, RoutedEventArgs e)
	{
		camCanvas.EnableMouseMove();
	}

	private void zoomControl_ContextMenuOpening(object sender, ContextMenuEventArgs e)
	{
		cadCanvas.ContextMenu = null;
		bool bool_ = CurrentCommand != null && !(CurrentCommand is NoneCommand) && !(CurrentCommand is SelectCommand);
		cadCanvas.ContextMenu = method_203(bool_);
		cadCanvas.DisableMouseMove();
		e.Handled = true;
	}

	private void camCanvas_ContextMenuOpening(object sender, ContextMenuEventArgs e)
	{
		camCanvas.ContextMenu = null;
		if (CurrentCommand != null && !(CurrentCommand is MoveCommand) && !(CurrentCommand is RotateCommand) && !(CurrentCommand is ManualNestingCommand) && !(CurrentCommand is CopyCommand) && !(CurrentCommand is CopyAsArrayCommand) && !(CurrentCommand is ZoomCommand))
		{
			if (CurrentCommand is NoneCommand)
			{
				method_1(new SelectCommand());
			}
			bool bool_ = method_202();
			camCanvas.ContextMenu = method_204(bool_);
			e.Handled = true;
		}
	}

	private bool method_202()
	{
		if (camCanvas == null)
		{
			return false;
		}
		if (camCanvas.ToolPath.Where((LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint)).Count() > 0)
		{
			return true;
		}
		return false;
	}

	private System.Windows.Controls.ContextMenu method_203(bool bool_6)
	{
		Fluent.ContextMenu contextMenu = new Fluent.ContextMenu();
		contextMenu.IsOpen = true;
		Fluent.ContextMenu contextMenu2 = contextMenu;
		contextMenu2.Closed += method_206;
		if (bool_6)
		{
			Fluent.MenuItem menuItem = new Fluent.MenuItem();
			menuItem.IsEnabled = bool_6 && cadCanvas.CurrentCommand.CanCompleteExecution;
			menuItem.Header = FindResource("Enter").ToString();
			menuItem.Click += method_228;
			contextMenu2.Items.Add(menuItem);
			Fluent.MenuItem menuItem2 = new Fluent.MenuItem();
			menuItem2.IsEnabled = bool_6 && cadCanvas.CurrentCommand.CanCancelExecution;
			menuItem2.Header = FindResource("Cancel").ToString();
			menuItem2.Click += CancelCommand;
			contextMenu2.Items.Add(menuItem2);
			contextMenu2.Items.Add(new Separator());
		}
		if (!bool_6 && persistToggleButton_0 != null)
		{
			Fluent.MenuItem menuItem3 = new Fluent.MenuItem();
			menuItem3.Header = string.Format("{0} {1}", FindResource("Repeat").ToString(), FindResource(persistToggleButton_0.HeaderResourceKey).ToString()).Trim();
			menuItem3.Click += method_229;
			contextMenu2.Items.Add(menuItem3);
			contextMenu2.Items.Add(new Separator());
		}
		Fluent.MenuItem menuItem4 = new Fluent.MenuItem();
		menuItem4.IsEnabled = !bool_6;
		menuItem4.Header = FindResource("LPB_DeleteShape").ToString();
		menuItem4.Icon = CreateCommandMenuIcon("deletered");
		menuItem4.Click += qabtnDeleteShape_Click;
		contextMenu2.Items.Add(menuItem4);
		Fluent.MenuItem menuItem5 = new Fluent.MenuItem();
		menuItem5.IsEnabled = !bool_6;
		menuItem5.Header = FindResource("ZoomWindowContextMenu").ToString();
		menuItem5.Icon = CreateCommandMenuIcon("zoomwindow");
		menuItem5.Click += stbtnZoomWindow_Click;
		contextMenu2.Items.Add(menuItem5);
		Fluent.MenuItem menuItem6 = new Fluent.MenuItem();
		menuItem6.IsEnabled = !bool_6;
		menuItem6.Header = FindResource("Undo").ToString();
		menuItem6.Icon = CreateCommandMenuIcon("undo");
		menuItem6.Click += qabtnUndo_Click;
		contextMenu2.Items.Add(menuItem6);
		Fluent.MenuItem menuItem7 = new Fluent.MenuItem();
		menuItem7.IsEnabled = !bool_6;
		menuItem7.Header = FindResource("Redo").ToString();
		menuItem7.Icon = CreateCommandMenuIcon("redo");
		menuItem7.Click += qabtnRedo_Click;
		contextMenu2.Items.Add(menuItem7);
		Fluent.MenuItem menuItem8 = new Fluent.MenuItem();
		menuItem8.IsEnabled = !bool_6;
		menuItem8.Header = FindResource("LPB_MoveShape").ToString();
		menuItem8.Icon = CreateCommandMenuIcon("move");
		menuItem8.Click += qabtnMoveShape_Click;
		contextMenu2.Items.Add(menuItem8);
		Fluent.MenuItem menuItem9 = new Fluent.MenuItem();
		menuItem9.IsEnabled = !bool_6;
		menuItem9.Header = FindResource("CopyShapeContextMenu").ToString();
		menuItem9.Icon = CreateCommandMenuIcon("copy-shape");
		menuItem9.Click += qabtnCopyShape_Click;
		contextMenu2.Items.Add(menuItem9);
		Fluent.MenuItem menuItem10 = new Fluent.MenuItem();
		menuItem10.IsEnabled = !bool_6;
		menuItem10.Header = FindResource("LPB_RotateShape").ToString();
		menuItem10.Icon = CreateCommandMenuIcon("rotate");
		menuItem10.Click += qabtnRotateWithAngleCAD_Click;
		contextMenu2.Items.Add(menuItem10);
		Fluent.MenuItem menuItem11 = new Fluent.MenuItem();
		menuItem11.IsEnabled = !bool_6;
		menuItem11.Header = FindResource("SmartDimensionContextMenu").ToString();
		menuItem11.Icon = CreateCommandMenuIcon("smart-dimensions");
		menuItem11.Click += qabtnSmartDimension_Click;
		contextMenu2.Items.Add(menuItem11);
		Fluent.MenuItem menuItem12 = new Fluent.MenuItem();
		menuItem12.IsEnabled = !bool_6;
		menuItem12.Header = FindResource("Calculator").ToString();
		menuItem12.Icon = CreateCommandMenuIcon("calculator");
		menuItem12.Click += method_231;
		contextMenu2.Items.Add(menuItem12);
		contextMenu2.Items.Add(new Separator());
		Fluent.MenuItem menuItem13 = new Fluent.MenuItem();
		menuItem13.IsEnabled = !bool_6;
		menuItem13.Header = string.Format("{0} : {1}", FindResource("ObjectSnap").ToString(), cadCanvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable ? FindResource("On").ToString() : FindResource("Off").ToString());
		menuItem13.Click += method_230;
		contextMenu2.Items.Add(menuItem13);
		Fluent.MenuItem menuItem14 = new Fluent.MenuItem();
		menuItem14.IsEnabled = cadCanvas.DataModel.SelectedCount > 0;
		menuItem14.Header = FindResource("Properties").ToString();
		menuItem14.Click += method_88;
		contextMenu2.Items.Add(menuItem14);
		return contextMenu2;
	}

	private System.Windows.Controls.ContextMenu method_204(bool bool_6)
	{
		bool flag = true;
		Fluent.ContextMenu contextMenu = new Fluent.ContextMenu();
		contextMenu.IsOpen = true;
		Fluent.ContextMenu contextMenu2 = contextMenu;
		method_205(contextMenu2);
		Fluent.MenuItem menuItem = new Fluent.MenuItem();
		menuItem.IsEnabled = !bool_6;
		menuItem.Header = (camCanvas.IsBevelEdgeSelectionModeOn ? FindResource("SelectObject").ToString() : FindResource("SelectEdge").ToString());
		menuItem.Icon = CreateCommandMenuIcon("mouse-right-click");
		menuItem.Click += btnSelectBevelEdge_Click;
		contextMenu2.Items.Add(menuItem);
		Fluent.MenuItem menuItem2 = new Fluent.MenuItem();
		menuItem2.IsEnabled = bool_6;
		menuItem2.Header = btnModifyLead.Header;
		menuItem2.Icon = new System.Windows.Controls.Image { Source = (ImageSource)btnModifyLead.Icon };
		menuItem2.Click += btnModifyLead_Click;
		contextMenu2.Items.Add(menuItem2);
		Fluent.MenuItem menuItem3 = new Fluent.MenuItem();
		menuItem3.IsEnabled = bool_6;
		menuItem3.Header = FindResource("ConvertToLineArc").ToString();
		menuItem3.Icon = CreateCommandMenuIcon("convert-to-line-arc");
		menuItem3.Click += method_235;
		contextMenu2.Items.Add(menuItem3);
		Fluent.MenuItem menuItem4 = new Fluent.MenuItem();
		menuItem4.IsEnabled = bool_6;
		menuItem4.Header = FindResource("DeleteLeadInOut").ToString();
		menuItem4.Icon = new System.Windows.Controls.Image { Source = (ImageSource)btnDeleteLead.Icon };
		menuItem4.Click += btnDeleteLead_Click;
		contextMenu2.Items.Add(menuItem4);
		if (flag)
		{
			Fluent.MenuItem menuItem5 = new Fluent.MenuItem();
			menuItem5.IsEnabled = bool_6;
			menuItem5.Header = FindResource("LastCutEdge").ToString();
			menuItem5.Icon = CreateCommandMenuIcon("last-cut-edge");
			menuItem5.Click += method_236;
			contextMenu2.Items.Add(menuItem5);
		}
		if (flag)
		{
			Fluent.MenuItem menuItem6 = new Fluent.MenuItem();
			menuItem6.Header = FindResource("OnlyEdgeBevel").ToString();
			menuItem6.Icon = CreateCommandMenuIcon("bevel-edge-lead");
			menuItem6.Click += btnManualCutOnlyBevelEdge_Click;
			contextMenu2.Items.Add(menuItem6);
		}
		return contextMenu2;
	}

	private void method_205(Fluent.ContextMenu contextMenu_0)
	{
		if (contextMenu_0 != null && PartSelectionHelper.IsCommandEligible(camCanvas.CurrentCommand))
		{
			Fluent.MenuItem menuItem = new Fluent.MenuItem();
			menuItem.Header = FindResource("SelectionMode");
			Fluent.MenuItem menuItem2 = new Fluent.MenuItem();
			menuItem2.Header = FindResource("Part");
			menuItem2.Click += method_207;
			menuItem.Items.Add(menuItem2);
			Fluent.MenuItem menuItem3 = new Fluent.MenuItem();
			menuItem3.Header = FindResource("Contour");
			menuItem3.Click += method_208;
			menuItem.Items.Add(menuItem3);
			Fluent.MenuItem menuItem4 = new Fluent.MenuItem();
			menuItem4.Header = FindResource("Edge");
			menuItem4.Click += method_209;
			menuItem.Items.Add(menuItem4);
			contextMenu_0.Items.Add(menuItem);
			contextMenu_0.Items.Add(new Separator());
		}
	}

	private void method_206(object sender, RoutedEventArgs e)
	{
		cadCanvas.EnableMouseMove();
	}

	private void method_207(object sender, RoutedEventArgs e)
	{
		PartSelectionHelper.ChangeSelectionMode(CommonEnums.SelectionMode.Part, camCanvas.CurrentCommand);
	}

	private void method_208(object sender, RoutedEventArgs e)
	{
		PartSelectionHelper.ChangeSelectionMode(CommonEnums.SelectionMode.Contour, camCanvas.CurrentCommand);
	}

	private void method_209(object sender, RoutedEventArgs e)
	{
		PartSelectionHelper.ChangeSelectionMode(CommonEnums.SelectionMode.Edge, camCanvas.CurrentCommand);
	}

	private static System.Windows.Controls.Image CreateCommandMenuIcon(string name)
	{
		return new System.Windows.Controls.Image { Source = SvgCommandIcons.Get(name, 16) };
	}

	private void method_221(object sender, RoutedEventArgs e)
	{
		if (camCanvas.PartsCollection.Count == 0)
		{
			return;
		}
		List<IPartInfo> list = camCanvas.PartsCollection.Where((IPartInfo ipartInfo_0) => !ipartInfo_0.IsVisible).ToList();
		List<IPartInfo> list_ = camCanvas.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0.IsVisible).ToList();
		FrmSortPartsDialog frmSortPartsDialog = new FrmSortPartsDialog(list_, camCanvas.ConfigurationSettings);
		frmSortPartsDialog.Owner = this;
		FrmSortPartsDialog frmSortPartsDialog2 = frmSortPartsDialog;
		if (!frmSortPartsDialog2.ShowDialog().Value)
		{
			return;
		}
		List<IPartInfo> sortedPartsCollection = frmSortPartsDialog2.GetSortedPartsCollection();
		if (sortedPartsCollection == null || sortedPartsCollection.Count == 0)
		{
			return;
		}
		List<IPartInfo> deletedPartsCollection = frmSortPartsDialog2.GetDeletedPartsCollection();
		camCanvas.SetPartSort(WPFCamCanvas.PartSort.Manual);
		camCanvas.PartsCollection.Clear();
		sortedPartsCollection.ForEach((IPartInfo ipartInfo_0) =>
		{
			camCanvas.PartsCollection.Add(ipartInfo_0);
		});
		if (deletedPartsCollection != null && deletedPartsCollection.Count > 0)
		{
			deletedPartsCollection.ForEach((IPartInfo ipartInfo_0) =>
			{
				ipartInfo_0.IsVisible = false;
				camCanvas.PartsCollection.Add(ipartInfo_0);
			});
		}
		if (list != null && list.Count > 0)
		{
			list.ForEach((IPartInfo ipartInfo_0) =>
			{
				camCanvas.PartsCollection.Add(ipartInfo_0);
			});
		}
		List<Tuple<string, string>> updatedPartsColorCollection = frmSortPartsDialog2.GetUpdatedPartsColorCollection();
		if (updatedPartsColorCollection != null && updatedPartsColorCollection.Count > 0)
		{
			if (camCanvas.MultiSheetFileNames.Count > 1)
			{
				for (int num = 0; num < camCanvas.MultiSheetFileNames.Count; num++)
				{
					string value = camCanvas.MultiSheetFileNames[num];
					if (!camCanvas.SelectedPanel.Name.Equals(value, StringComparison.InvariantCultureIgnoreCase) && SheetHelper.LoadSheet(value, out var sheetInfo_) && method_222(sheetInfo_.ActiveLayer.Objects.OfType<CAMShapeTool>().ToList(), updatedPartsColorCollection))
					{
						SheetHelper.SaveSheet(sheetInfo_);
					}
				}
			}
			if (camCanvas.DataModel.ActiveDrawingObjects != null && camCanvas.DataModel.ActiveDrawingObjects.Count > 0)
			{
				method_222(camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().ToList(), updatedPartsColorCollection);
			}
		}
		SelectedPanel.SetDynamicSheetImage();
		camCanvas.DoInvalidate();
	}

	private bool method_222(List<CAMShapeTool> list_2, List<Tuple<string, string>> list_3)
	{
		if (list_2 != null && list_2.Count != 0)
		{
			bool result = false;
			for (int i = 0; i < list_3.Count; i++)
			{
				Tuple<string, string> tuple_0 = list_3[i];
				if (tuple_0 == null)
				{
					continue;
				}
				List<CAMShapeTool> list = list_2.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == tuple_0.Item1).ToList();
				if (list != null && list.Count != 0)
				{
					list.ForEach((CAMShapeTool camshapeTool_0) =>
					{
						camshapeTool_0.DrawingFillColor = tuple_0.Item2;
					});
					result = true;
				}
			}
			return result;
		}
		return false;
	}

	private void method_228(object sender, RoutedEventArgs e)
	{
		cadCanvas.CurrentCommand.Complete();
		cadCanvas.EnableMouseMove();
		method_286(cadCanvas.CurrentCommand);
	}

	private void method_229(object sender, RoutedEventArgs e)
	{
		if (persistToggleButton_0 != null)
		{
			persistToggleButton_0.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
		}
		cadCanvas.EnableMouseMove();
	}

	private void CancelCommand(object sender, RoutedEventArgs e)
	{
		OnPreviewKeyDown(new System.Windows.Input.KeyEventArgs(InputManager.Current.PrimaryKeyboardDevice, new HwndSource(0, 0, 0, 0, 0, string.Empty, IntPtr.Zero), 0, Key.Escape)
		{
			RoutedEvent = Keyboard.KeyDownEvent
		});
		cadCanvas.EnableMouseMove();
		method_286(cadCanvas.CurrentCommand);
	}

	private void method_230(object sender, RoutedEventArgs e)
	{
		cadCanvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable = !cadCanvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable;
		Configuration.Save(cadCanvas.ConfigurationSettings);
		Configuration.ReadAndUpdateLastJobConfig();
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.EnableMouseMove();
		}
	}

	private void method_231(object sender, RoutedEventArgs e)
	{
		try
		{
			Process process = new Process();
			process.StartInfo.FileName = "Calc.exe";
			process.Start();
		}
		catch
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("CALCULATOR_NOT_FOUND"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvas.EnableMouseMove();
		}
	}

	private void method_232(object sender, RoutedEventArgs e)
	{
		method_234(bool_6: true);
	}

	private void method_233(object sender, RoutedEventArgs e)
	{
		method_234(bool_6: false);
	}

	private void method_234(bool bool_6)
	{
		try
		{
			method_2(new RepeatLeadOnIdenticalPartsCommand(bool_6), CommonEnums.eShape.LeadInLeadOut);
			LeadHelper.InitializeLeadValidationParameters(camCanvas);
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void btnConvertLead_Click(object sender, RoutedEventArgs e)
	{
		method_235(sender, e);
	}

	private void method_235(object sender, RoutedEventArgs e)
	{
		ConvertLeadCommand icommand_ = new ConvertLeadCommand();
		method_2(icommand_, CommonEnums.eShape.LeadInLeadOut);
		LeadHelper.InitializeLeadValidationParameters(camCanvas);
	}

	private void btnLastCutEdge_Click(object sender, RoutedEventArgs e)
	{
		method_236(sender, e);
	}

	private void method_236(object sender, RoutedEventArgs e)
	{
		method_1(new LastCutEdgeCommand());
		LeadHelper.InitializeLeadValidationParameters(camCanvas);
	}

	private void btnBevelPiercing_Click(object sender, RoutedEventArgs e)
	{
		method_237(sender, e);
	}

	private void method_237(object sender, RoutedEventArgs e)
	{
		method_1(new BevelPiercingCommand());
	}

	private void btnBevel_Click(object sender, RoutedEventArgs e)
	{
		BevelCommand bevelCommand = new BevelCommand();
		method_1(bevelCommand);
		camCanvas.CurrentCommand.Execute();
		if (!bevelCommand.IsCanceled)
		{
			ucBevelCuttingSequence.UpdateControl();
		}
	}

	private void btnBevelDelete_Click(object sender, RoutedEventArgs e)
	{
		method_1(new DeleteBevelCommand());
		camCanvas.CurrentCommand.Execute();
	}

	private void btnExtendBevel_Click(object sender, RoutedEventArgs e)
	{
		method_1(new ExtendBevelCommand());
	}

	private void btnManualCutOnlyBevelEdge_Click(object sender, RoutedEventArgs e)
	{
		method_1(new ManualBevelEdgeCutCommand());
		LeadHelper.InitializeLeadValidationParameters(camCanvas);
		camCanvas.CurrentCommand.Execute();
		bool_1 = true;
	}

	private void btnCutEdge_Click(object sender, RoutedEventArgs e)
	{
		method_1(new CutEdgeNotCutEdgeCommandV2(bool_6: true));
		camCanvas.CurrentCommand.Execute();
	}

	private void btnNotCutEdge_Click(object sender, RoutedEventArgs e)
	{
		method_1(new CutEdgeNotCutEdgeCommandV2(bool_6: false));
		camCanvas.CurrentCommand.Execute();
	}

	private void btnMoveOrigin_Click(object sender, RoutedEventArgs e)
	{
		MoveOriginCommand moveOriginCommand = new MoveOriginCommand();
		method_1(moveOriginCommand);
		moveOriginCommand.Execute();
	}

	private void chkUseMicroJointThicknessFromDatabase_Unchecked(object sender, RoutedEventArgs e)
	{
		if (chkUseMicroJointThicknessFromDatabase.IsChecked == true)
		{
			MaterialThickness materialThickness = new MaterialThickness();
			float microJointThicknessValueByThicknessIdAndTypeId = materialThickness.GetMicroJointThicknessValueByThicknessIdAndTypeId(camCanvas.ConfigurationSettings.MaterialTypeId, camCanvas.ConfigurationSettings.MaterialThicknessId);
			txtMicroJointLenght.Text = microJointThicknessValueByThicknessIdAndTypeId.ToString();
			txtMicroJointLenght.IsEnabled = false;
			camCanvas.ConfigurationSettings.MicroJointLength = microJointThicknessValueByThicknessIdAndTypeId;
			camCanvas.ConfigurationSettings.DoNotUseMicroJointThicknessFromDatabase = false;
		}
		else
		{
			camCanvas.ConfigurationSettings.DoNotUseMicroJointThicknessFromDatabase = true;
			txtMicroJointLenght.IsEnabled = true;
		}
		if (ApplicationInfo.ApplicationMode != CommonEnums.eApplicationMode.CAD)
		{
			Configuration.Save(camCanvas.ConfigurationSettings);
			Configuration.ReadAndUpdateLastJobConfig();
		}
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
	}

	private void MainWindow1_ContentRendered(object sender, EventArgs e)
	{
		string path = startupFilePath;
		startupFilePath = null;
		OpenStartupFile(path);
		ShowStartupDrawingTip();
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvasDx.FitToWindow(cadCanvas.DataModel.ActiveDrawingObjects);
		}
	}

	private void method_238()
	{
		if (!IsVisible)
		{
			Show();
		}
		if (WindowState == WindowState.Minimized)
		{
			WindowState = WindowState.Maximized;
		}
		Activate();
		Topmost = true;
		Topmost = false;
		Focus();
	}

	private bool method_239()
	{
		if (Enumerable.Count(System.Windows.Application.Current.Windows.OfType<Window>().ToList(), (Window window_0) => window_0.GetType().Namespace.StartsWith("SteelsCAM") && window_0.IsVisible) <= 1 && (ibusyIndicator_0 == null || !ibusyIndicator_0.IsBusy) && (ibusyIndicator_1 == null || !ibusyIndicator_1.IsBusy))
		{
			return false;
		}
		return true;
	}

	private void ShowStartupDrawingTip()
	{
		if (startupDrawingTipHandled)
		{
			return;
		}
		startupDrawingTipHandled = true;
		if (IsPipeWorkspaceSelected)
		{
			return;
		}
		bool isCam = CurrentAppMode is CommonEnums.eApplicationMode.CAM or CommonEnums.eApplicationMode.PipeCam;
		WPFCommonCanvas canvas = isCam ? camCanvas : cadCanvas;
		var settings = canvas.ConfigurationSettings;
		if ((isCam ? settings.CAMMouseRightClickTipShow : settings.CADMouseRightClickTipShow) != true)
		{
			return;
		}
		DialogHelper.ShowAvaloniaDialog(this, new UcMouseRightClickTip(canvas));
		if (isCam)
		{
			method_17();
		}
		Focus();
	}

	private void method_242(object sender, RoutedEventArgs e)
	{
		method_243();
	}

	private void method_243()
	{
		Configuration configuration = Configuration.GetConfiguration();
		SheetMargins sheetMargins = new SheetMargins();
		sheetMargins.Left = configuration.SheetLeftMargin;
		sheetMargins.Top = configuration.SheetTopMargin;
		sheetMargins.Right = configuration.SheetRightMargin;
		sheetMargins.Bottom = configuration.SheetBottomMargin;
		SheetMargins sheetMargins_ = sheetMargins;
		SheetMargins sheetMargins2 = new SheetMargins();
		sheetMargins2.Left = configuration.SheetLeftMargin;
		sheetMargins2.Top = configuration.SheetTopMargin;
		sheetMargins2.Right = configuration.SheetRightMargin;
		sheetMargins2.Bottom = configuration.SheetBottomMargin;
		SheetMargins object_ = sheetMargins2;
		FrmPropertyGridDialog frmPropertyGridDialog = new FrmPropertyGridDialog(CommonEnums.PropertyGridUserControlType.SheetMargins, object_);
		if (!frmPropertyGridDialog.ShowModal(this))
		{
			return;
		}
		SheetMargins sheetMargins3 = (SheetMargins)frmPropertyGridDialog.GetModifiedData();
		if (sheetMargins3 == null)
		{
			return;
		}
		SheetMargins sheetMargins4 = new SheetMargins();
		sheetMargins4.Left = sheetMargins3.Left;
		sheetMargins4.Top = sheetMargins3.Top;
		sheetMargins4.Right = sheetMargins3.Right;
		sheetMargins4.Bottom = sheetMargins3.Bottom;
		SheetMargins sheetMargins5 = sheetMargins4;
		if (!method_246(sheetMargins_, sheetMargins5))
		{
			camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			bool flag = method_245(camCanvas, sheetMargins_, sheetMargins5, bool_6: true);
			camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			if (flag)
			{
				configuration.SheetLeftMargin = sheetMargins5.Left;
				configuration.SheetTopMargin = sheetMargins5.Top;
				configuration.SheetRightMargin = sheetMargins5.Right;
				configuration.SheetBottomMargin = sheetMargins5.Bottom;
				Configuration.Save(configuration);
				Configuration.ReadAndUpdateLastJobConfig();
				WPFManualNesting.SetSheetRectange(camCanvas);
				camCanvas.DoInvalidate();
			}
		}
	}

	private void method_244()
	{
		Configuration configuration = Configuration.GetConfiguration();
		SheetMargins sheetMargins = new SheetMargins();
		sheetMargins.Left = configuration.SheetLeftMargin;
		sheetMargins.Right = configuration.SheetRightMargin;
		SheetMargins sheetMargins_ = sheetMargins;
		SheetMargins sheetMargins2 = new SheetMargins();
		sheetMargins2.Left = configuration.SheetLeftMargin;
		sheetMargins2.Right = configuration.SheetRightMargin;
		SheetMargins object_ = sheetMargins2;
		FrmPropertyGridDialog frmPropertyGridDialog = new FrmPropertyGridDialog(CommonEnums.PropertyGridUserControlType.PipeSheetMargins, object_);
		if (!frmPropertyGridDialog.ShowModal(this))
		{
			return;
		}
		SheetMargins sheetMargins3 = (SheetMargins)frmPropertyGridDialog.GetModifiedData();
		if (sheetMargins3 == null)
		{
			return;
		}
		SheetMargins sheetMargins4 = new SheetMargins();
		sheetMargins4.Left = sheetMargins3.Left;
		sheetMargins4.Right = sheetMargins3.Right;
		SheetMargins sheetMargins5 = sheetMargins4;
		if (!method_246(sheetMargins_, sheetMargins5))
		{
			camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			bool flag = method_245(camCanvas, sheetMargins_, sheetMargins5, bool_6: true);
			camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			if (flag)
			{
				configuration.SheetLeftMargin = sheetMargins5.Left;
				configuration.SheetRightMargin = sheetMargins5.Right;
				Configuration.Save(configuration);
				Configuration.ReadAndUpdateLastJobConfig();
				WPFManualNesting.SetSheetRectange(camCanvas);
				camCanvas.DoInvalidate();
			}
		}
	}

	private bool method_245(WPFCamCanvas wpfcamCanvas_0, SheetMargins sheetMargins_0, SheetMargins sheetMargins_1, bool bool_6)
	{
		if (wpfcamCanvas_0 == null)
		{
			return false;
		}
		List<CAMShapeTool> list = wpfcamCanvas_0.GetCamShapes().ToList();
		if (list != null && list.Count != 0)
		{
			RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list);
			RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(boundingRectangleLightCachedIncludingBevel.Left, boundingRectangleLightCachedIncludingBevel.Top), new UnitPoint(boundingRectangleLightCachedIncludingBevel.Right, boundingRectangleLightCachedIncludingBevel.Bottom), new UnitPoint(boundingRectangleLightCachedIncludingBevel.Left, boundingRectangleLightCachedIncludingBevel.Bottom), new UnitPoint(boundingRectangleLightCachedIncludingBevel.Right, boundingRectangleLightCachedIncludingBevel.Top), 0));
			double num = sheetMargins_1.Left - sheetMargins_0.Left;
			double num2 = sheetMargins_1.Top - sheetMargins_0.Top;
			UnitPoint unitPoint = new UnitPoint(num, num2);
			SteelsCAM.DrawingGeometry.RectangleF canvasRect = wpfcamCanvas_0.CanvasRect;
			RectangleTool rectangle2 = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(canvasRect.X + sheetMargins_1.Left, canvasRect.Y + sheetMargins_1.Top), new UnitPoint(canvasRect.X + canvasRect.Width - sheetMargins_1.Right, canvasRect.Y + canvasRect.Height - sheetMargins_1.Bottom)));
			SteelsCAM.DrawingGeometry.RectangleF rectangle3 = rectangle2.GetRectangle();
			bool flag;
			if (flag = unitPoint != UnitPoint.Empty && unitPoint != UnitPoint.Null && unitPoint != new UnitPoint(0.0, 0.0))
			{
				rectangle.Move(unitPoint);
			}
			List<UsedPortionTool> list2 = wpfcamCanvas_0.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList();
			bool flag2;
			if ((flag2 = rectangle3.Contains(rectangle.GetRectangle())) && list2.Count > 0)
			{
				bool flag3 = false;
				foreach (CAMShapeTool item in list)
				{
					bool flag4 = false;
					bool flag5 = false;
					CloseShapeTool closeShapeTool = null;
					CloseShapeTool closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(item.CAMShapeParam.ClosedShapeOuterLayer, bool_0: true);
					if (BevelShapeHelper.HasBevelCloseShape(closeShapeTool2, BevelCuttingType.Bottom))
					{
						flag5 = true;
						closeShapeTool = closeShapeTool2.BottomBevelCloseShape;
						flag4 = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool2);
					}
					if (flag)
					{
						closeShapeTool2.Move(unitPoint);
						closeShapeTool?.Move(unitPoint);
					}
					foreach (UsedPortionTool item2 in list2)
					{
						CloseShapeTool closedShapeOuterLayer = item2.CAMShapeParam.ClosedShapeOuterLayer;
						if (WPFCommandHelper.CheckIntersection(closeShapeTool2, closeShapeTool, closedShapeOuterLayer, null, flag4, flag5, bool_3: false, bool_4: false) != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
						{
							flag3 = true;
							break;
						}
					}
					if (flag3)
					{
						break;
					}
				}
				if (flag3)
				{
					flag2 = false;
				}
			}
			if (!flag2)
			{
				if (!method_248())
				{
					return false;
				}
				flag2 = true;
			}
			wpfcamCanvas_0.DeleteAllRemnant();
			if (flag2 && !flag)
			{
				if (bool_6)
				{
					method_247(wpfcamCanvas_0, sheetMargins_0, sheetMargins_1);
				}
				return true;
			}
			ToolPath toolPath = wpfcamCanvas_0.ToolPath;
			foreach (CAMShapeTool item3 in list)
			{
				item3.Move(unitPoint);
				if (toolPath.Count > 1)
				{
					toolPath.MoveLeadPoint(item3, unitPoint);
				}
				else
				{
					item3.UpdateMeasurementsAndLocation();
				}
			}
			if (bool_6)
			{
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMove(unitPoint, list));
				method_247(wpfcamCanvas_0, sheetMargins_0, sheetMargins_1);
			}
			return true;
		}
		if (bool_6)
		{
			method_247(wpfcamCanvas_0, sheetMargins_0, sheetMargins_1);
		}
		return true;
	}

	private bool method_246(SheetMargins sheetMargins_0, SheetMargins sheetMargins_1)
	{
		if (sheetMargins_0.Top == sheetMargins_1.Top && sheetMargins_0.Left == sheetMargins_1.Left && sheetMargins_0.Right == sheetMargins_1.Right && sheetMargins_0.Bottom == sheetMargins_1.Bottom)
		{
			return true;
		}
		return false;
	}

	private void method_247(WPFCamCanvas wpfcamCanvas_0, SheetMargins sheetMargins_0, SheetMargins sheetMargins_1)
	{
		foreach (var command in UndoRedoSheetMargin.Changes(sheetMargins_0, sheetMargins_1))
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(command);
	}

	private bool method_248()
	{
		DialogResult dialogResult = Common.ShowMessage(this, string.Format("{0} {1}", FindResource("ShapeWillBeOutOfSheet").ToString(), CommonFunction.GetUIMessage("DO_YOU_WANT_TO_CONTINUE")), FindResource("InvalidSheetMargin").ToString(), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
		if (dialogResult == System.Windows.Forms.DialogResult.Yes)
		{
			return true;
		}
		return false;
	}

	internal static bool TryParseCamPartSpacing(string text, CultureInfo culture, out double value)
	{
		return (double.TryParse(text, NumberStyles.Float, culture, out value) ||
			double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) &&
			value >= 0 && !double.IsInfinity(value);
	}

	private void CommitCamPartSpacing(Avalonia.Controls.TextBox field)
	{
		if (camPartSpacingApplying)
		{
			return;
		}

		CamPartSpacingError = !TryParseCamPartSpacing(field.Text, CultureInfo.CurrentUICulture, out double spacing);
		if (CamPartSpacingError)
		{
			return;
		}

		double previousSpacing = Configuration.GetConfiguration().DistanceBetweenShapes;
		if (spacing != previousSpacing)
		{
			Configuration draft = Configuration.Clone();
			draft.DistanceBetweenShapes = spacing;
			camPartSpacingApplying = true;
			try
			{
				if (!Configuration.TryCommitJobSettings(CurrentAppMode, draft))
				{
					field.SetCurrentValue(Avalonia.Controls.TextBox.TextProperty, DistanceBwShapes);
					return;
				}
				_ExistingPartSpacing = previousSpacing;
			}
			finally
			{
				camPartSpacingApplying = false;
			}
		}
		DistanceBwShapes = spacing.ToString(CultureInfo.CurrentUICulture);
		field.SetCurrentValue(Avalonia.Controls.TextBox.TextProperty, DistanceBwShapes);
	}

	private void method_250(double double_5, Configuration configuration_0 = null)
	{
		if (configuration_0 == null)
		{
			configuration_0 = Configuration.GetConfiguration();
		}
		configuration_0.DistanceBetweenShapes = double_5;
		Configuration.Save(configuration_0);
		Configuration.ReadAndUpdateLastJobConfig();
	}

	private void method_252()
	{
		DistanceBwShapes = _ExistingPartSpacing.ToString();
		_ExistingPartSpacing = -1.0;
	}

	private void method_253(double double_5)
	{
		method_250(double_5);
		method_252();
	}

	private void method_254(double double_5, Configuration configuration_0)
	{
		if (camCanvas == null)
		{
			return;
		}
		List<string> multiSheetFileNames = camCanvas.MultiSheetFileNames;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		string name = camCanvas.SelectedPanel.Name;
		if (camCanvas.GetCamShapes().Count() > 0)
		{
			if (!method_258())
			{
				method_253(_ExistingPartSpacing);
				return;
			}
			flag2 = true;
			flag = true;
		}
		SheetInfo sheetInfo_;
		if (!flag)
		{
			foreach (string item2 in multiSheetFileNames)
			{
				if (!flag3 && !name.Equals(item2, StringComparison.InvariantCultureIgnoreCase))
				{
					continue;
				}
				flag3 = true;
				if (!SheetHelper.LoadSheet(item2, out sheetInfo_))
				{
					continue;
				}
				List<CAMShapeTool> allCamShapes = sheetInfo_.GetAllCamShapes();
				if (allCamShapes != null && allCamShapes.Count != 0)
				{
					if (!method_258())
					{
						method_253(_ExistingPartSpacing);
						return;
					}
					flag2 = true;
					flag = true;
					break;
				}
			}
			flag3 = false;
		}
		SheetHelper.SaveSheet(camCanvas, SelectedPanel.Name);
		method_250(double_5, configuration_0);
		Dictionary<SinglePartInfo, int> dictionary = new Dictionary<SinglePartInfo, int>();
		list_1 = new List<string>();
		dictionary_0 = new Dictionary<SinglePartInfo, int>();
		foreach (string item3 in multiSheetFileNames)
		{
			if (!SheetHelper.LoadSheet(item3, out sheetInfo_))
			{
				continue;
			}
			if (flag2)
			{
				string item = SheetHelper.TakeSheetBackup(camCanvas, item3);
				list_1.Add(item);
			}
			if (!flag3 && !name.Equals(item3, StringComparison.InvariantCultureIgnoreCase))
			{
				continue;
			}
			flag3 = true;
			List<CAMShapeTool> allCamShapes2 = sheetInfo_.GetAllCamShapes();
			if (allCamShapes2 != null && allCamShapes2.Count > 0)
			{
				Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(allCamShapes2, camCanvas);
				if (singlePartInfosFromCamShapes == null || singlePartInfosFromCamShapes.Count == 0)
				{
					continue;
				}
				foreach (KeyValuePair<SinglePartInfo, int> item4 in singlePartInfosFromCamShapes)
				{
					if (dictionary_0.ContainsKey(item4.Key))
					{
						int value = dictionary_0[item4.Key] + item4.Key.NestedParts;
						dictionary_0[item4.Key] = value;
					}
					else
					{
						dictionary_0.Add(item4.Key, item4.Key.NestedParts);
					}
					int num = item4.Value * sheetInfo_.ReplicationCount;
					item4.Key.NestedParts -= num;
					if (dictionary.ContainsKey(item4.Key))
					{
						int value2 = dictionary[item4.Key] + num;
						dictionary[item4.Key] = value2;
					}
					else
					{
						dictionary.Add(item4.Key, num);
					}
				}
				sheetInfo_.ActiveLayer.DeleteAll();
				sheetInfo_.RemnantTool = null;
				sheetInfo_.RemnantTools = null;
				sheetInfo_.ToolPath.Clear();
			}
			sheetInfo_.DistanceBetweenShapes = double_5;
			SheetHelper.SaveSheet(sheetInfo_);
		}
		if (dictionary != null && dictionary.Count != 0)
		{
			camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				camCanvas.DataModel.DeleteAllObject();
			});
			method_255(dictionary);
		}
	}

	private void method_255(Dictionary<SinglePartInfo, int> dictionary_1)
	{
		ibusyIndicator_1.IsBusy = true;
		method_161();
		NestingHelper.ResetClass();
		camCanvas.SelectedPanel = SelectedPanel;
		camCanvas.IsAddPart = true;
		camCanvas.DisableMouseMove();
		method_146(cadCanvas.ConfigurationSettings.CurrentLanguage);
		List<CAMShapeTool> list_0 = new List<CAMShapeTool>();
		List<NestingShapeGroup> list_1 = new List<NestingShapeGroup>();
		Configuration configurationSettings = camCanvas.ConfigurationSettings;
		double num = configurationSettings.SheetHeight - configurationSettings.SheetTopMargin - configurationSettings.SheetBottomMargin - configurationSettings.CuttingOffset;
		double num2 = configurationSettings.SheetWidth - configurationSettings.SheetLeftMargin - configurationSettings.SheetRightMargin - configurationSettings.CuttingOffset;
		foreach (KeyValuePair<SinglePartInfo, int> item2 in dictionary_1)
		{
			SinglePartInfo key = item2.Key;
			if (!key.Exclude && key.RemainingParts != 0)
			{
				CAMShapeTool cAMShapeTool = key.Part.Clone() as CAMShapeTool;
				cAMShapeTool.Data = key.Data;
				cAMShapeTool = NestingHelper.GetBestRotation(cAMShapeTool, num2, num);
				NestingShapeGroup item = new NestingShapeGroup(cAMShapeTool, item2.Value);
				list_1.Add(item);
				for (int i = key.NestedParts; i < item2.Value; i++)
				{
					list_0.Add(cAMShapeTool);
				}
			}
		}
		if (list_0.Count == 0)
		{
			ibusyIndicator_1.IsBusy = false;
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		TaskScheduler taskScheduler_ = TaskScheduler.FromCurrentSynchronizationContext();
		method_326();
		nestingTaskContext_0 = new NestingTaskContext(taskScheduler_);
		nestingTaskContext_0.NestingProgressChanged += method_56;
		nestingTaskContext_0.NestingCompleted += method_256;
		nestingTaskContext_0.NestingErrorOccured += method_257;
		nestingTaskContext_0.NestingCompletedEventArg = new NestingTaskContext.NestingCompletedEventArgument(list_0, stopwatch);
		camCanvas.isManualNesting = false;
		ibusyIndicator_1.OnCancel -= ibusyIndicator_1_OnCancel;
		ibusyIndicator_1.OnCancel += ibusyIndicator_1_OnCancel;
		stopwatch.Start();
		nestingTaskContext_0.StartNestingTask(() =>
		{
			NestingAlgorithmHelper.GetQuickNestingAlgorithmV6().StartNestingMain(list_1, list_0, camCanvas, nestingTaskContext_0);
		});
	}

	private void method_256(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
	{
		ibusyIndicator_1.IsBusy = false;
		if (nestingCompletedEventArgument_0.AddedCamShapes is List<CAMShapeTool> list)
		{
			nestingCompletedEventArgument_0.StopWatch.Stop();
			Dictionary<SinglePartInfo, int> dictionary_0 = PartPanelHelper.GetSinglePartInfosFromCamShapes(list, camCanvas);
			camCanvas.EnableMouseMove();
			camBusyIndicator.Dispatcher.EnsureUIThread(() =>
			{
				method_63(dictionary_0, nestingCompletedEventArgument_0);
			});
		}
	}

	private void method_257(Exception exception_0)
	{
		ibusyIndicator_1.IsBusy = false;
		camCanvas.EnableMouseMove();
		method_250(_ExistingPartSpacing);
		method_252();
		SetNestingFailure(exception_0);
		if (exception_0 != null)
		{
			ExceptionHelper.LogError(exception_0);
		}
	}

	private bool method_258()
	{
		DialogResult dialogResult = Common.ShowMessage(this, string.Format("{0} {1}", CommonFunction.GetUIMessage("RENESTING_REQUIRED"), CommonFunction.GetUIMessage("DO_YOU_WANT_TO_CONTINUE")), CommonFunction.GetUIMessage("PART_SPACING"), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
		if (dialogResult != System.Windows.Forms.DialogResult.Yes)
		{
			return false;
		}
		return true;
	}

	private void method_259(CommonEnums.SheetPosition sheetPosition_0)
	{
		if (CamZoomControl != null)
		{
			RotateTransform rotateTransformForSheetPosition = SheetHelper.GetRotateTransformForSheetPosition(sheetPosition_0);
			CamZoomControl.LayoutTransform = rotateTransformForSheetPosition;
			CamZoomControl.Mode = ZoomControlModes.Fill;
			CamZoomControl.ZoomToFill();
		}
	}

	private void method_260(CommonEnums.eApplicationMode eApplicationMode_0, System.Windows.Point point_0, string string_1)
	{
		if (ucCursorImage_0 == null)
		{
			ucCursorImage_0 = new UcCursorImage(CommonEnums.eApplicationMode.CAD, cadCanvas);
		}
		if (eApplicationMode_0 == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvasDx.SetCursor(CommonEnums.CursorType.Blank);
		}
		else
		{
			camCanvasDx.SetCursor(CommonEnums.CursorType.Blank);
		}
		if (ucCursorToolTip_0 != null && ucCursorToolTip_0.Visibility == Visibility.Visible)
		{
			method_273();
		}
		point_0 = cadCanvasDx.PointToScreen(new System.Windows.Point(point_0.X, 0.0 - point_0.Y));
		method_275();
		cursorImagePopup.HorizontalOffset = point_0.X - ucCursorImage_0.WidthCenter;
		cursorImagePopup.VerticalOffset = point_0.Y - ucCursorImage_0.HeightCenter;
		ucCursorImage_0.Visibility = Visibility.Visible;
		ucCursorImage_0.SetToolTip(string_1);
	}

	private void method_261(CommonEnums.eApplicationMode eApplicationMode_0, System.Windows.Point point_0, string string_1)
	{
		if (ucCursorImage_1 == null)
		{
			ucCursorImage_1 = new UcCursorImage(CommonEnums.eApplicationMode.CAM, camCanvas);
		}
		if (eApplicationMode_0 == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvasDx.SetCursor(CommonEnums.CursorType.Blank);
		}
		else
		{
			camCanvasDx.SetCursor(CommonEnums.CursorType.Blank);
		}
		if (ucCursorToolTip_1 != null && ucCursorToolTip_1.Visibility == Visibility.Visible)
		{
			method_274();
		}
		point_0 = camCanvasDx.PointToScreen(new System.Windows.Point(point_0.X, 0.0 - point_0.Y));
		method_275();
		if (int_0 == 0)
		{
			int_0 = camCanvas.ConfigurationSettings.GetRulerSize();
		}
		cursorImagePopup.HorizontalOffset = point_0.X - ucCursorImage_1.WidthCenter - (double)(CommonConstants.IsRulerVisibleOnStartup ? int_0 : 0);
		cursorImagePopup.VerticalOffset = point_0.Y - ucCursorImage_1.HeightCenter;
		ucCursorImage_1.Visibility = Visibility.Visible;
		ucCursorImage_1.SetToolTip(string_1);
	}

	private void method_262(CommonEnums.eApplicationMode eApplicationMode_0, System.Windows.Point point_0, string string_1)
	{
		if (ucCursorImage_1 == null)
		{
			ucCursorImage_1 = new UcCursorImage(CommonEnums.eApplicationMode.CAM, camCanvas);
		}
		if (eApplicationMode_0 == CommonEnums.eApplicationMode.CAD)
		{
			cadCanvasDx.SetCursor(CommonEnums.CursorType.Blank);
		}
		else
		{
			camCanvasDx.SetCursor(CommonEnums.CursorType.Blank);
		}
		if (ucCursorToolTip_1 != null && ucCursorToolTip_1.Visibility == Visibility.Visible)
		{
			method_274();
		}
		point_0 = camCanvasDx.PointToScreen(new System.Windows.Point(point_0.X, 0.0 - point_0.Y));
		method_275();
		cursorImagePopup.HorizontalOffset = point_0.X - ucCursorImage_1.WidthCenter;
		cursorImagePopup.VerticalOffset = point_0.Y - ucCursorImage_1.HeightCenter;
		ucCursorImage_1.Visibility = Visibility.Visible;
		ucCursorImage_1.SetToolTip(string_1);
	}

	private void method_263(CommonEnums.eApplicationMode eApplicationMode_0, System.Windows.Point point_0, string string_1)
	{
		if (ucCursorImage_1 == null)
		{
			ucCursorImage_1 = new UcCursorImage(CommonEnums.eApplicationMode.CAM, camCanvas);
		}
		point_0 = camCanvas.TranslatePoint(point_0, this);
		System.Windows.Point point = cursorCanvas.TranslatePoint(default, this);
		Canvas.SetLeft(ucCursorImage_1, point_0.X - point.X - ucCursorImage_1.WidthCenter);
		Canvas.SetTop(ucCursorImage_1, point_0.Y - point.Y - ucCursorImage_1.HeightCenter);
		camCanvas.Cursor = System.Windows.Input.Cursors.None;
		if (ucCursorToolTip_1 != null && ucCursorToolTip_1.Visibility == Visibility.Visible)
		{
			ucCursorToolTip_1.Visibility = Visibility.Collapsed;
		}
		ucCursorImage_1.Visibility = Visibility.Visible;
		ucCursorImage_1.SetToolTip(string_1);
	}

	private void method_264()
	{
		method_276();
		ucCursorImage_0.Visibility = Visibility.Collapsed;
		CommonEnums.CursorType cursorType = cadCanvas.GetCursorType();
		cadCanvasDx.SetCursor(cursorType);
	}

	private void method_265()
	{
		method_276();
		ucCursorImage_1.Visibility = Visibility.Collapsed;
		CommonEnums.CursorType cursorType = camCanvas.GetCursorType();
		camCanvasDx.SetCursor(cursorType);
	}

	private void method_266()
	{
		ucCursorImage_1.Visibility = Visibility.Collapsed;
		CommonEnums.CursorType cursorType = camCanvas.GetCursorType();
		camCanvas.SetCursor(cursorType);
	}

	private void method_267(CommonEnums.CursorType cursorType_0)
	{
		if (ucCursorImage_0 != null)
		{
			ucCursorImage_0.SetCursorImage(cursorType_0);
		}
	}

	private void method_268(CommonEnums.CursorType cursorType_0)
	{
		if (ucCursorImage_1 != null)
		{
			ucCursorImage_1.SetCursorImage(cursorType_0);
		}
	}

	private void method_269(System.Windows.Point point_0, string string_1)
	{
		if (ucCursorToolTip_0 == null)
		{
			ucCursorToolTip_0 = new UcCursorToolTip();
		}
		if (ucCursorImage_0 != null && ucCursorImage_0.Visibility == Visibility.Visible)
		{
			ucCursorToolTip_0.Visibility = Visibility.Collapsed;
			return;
		}
		point_0 = cadCanvas.TranslatePoint(point_0, this);
		System.Windows.Point point = cursorCanvas.TranslatePoint(default, this);
		Canvas.SetLeft(ucCursorToolTip_0, point_0.X - point.X);
		Canvas.SetTop(ucCursorToolTip_0, point_0.Y - point.Y);
		ucCursorToolTip_0.SetToolTip(string_1);
		ucCursorToolTip_0.Visibility = Visibility.Visible;
	}

	private void method_270(System.Windows.Point point_0, string string_1)
	{
		if (ucCursorToolTip_0 == null)
		{
			ucCursorToolTip_0 = new UcCursorToolTip();
		}
		if (ucCursorImage_0 != null && ucCursorImage_0.Visibility == Visibility.Visible)
		{
			method_273();
			return;
		}
		point_0 = cadCanvasDx.PointToScreen(new System.Windows.Point(point_0.X, 0.0 - point_0.Y));
		method_277();
		cursorTooltipPopup.HorizontalOffset = point_0.X;
		cursorTooltipPopup.VerticalOffset = point_0.Y;
		ucCursorToolTip_0.SetToolTip(string_1);
		ucCursorToolTip_0.Visibility = Visibility.Visible;
	}

	private void method_271(System.Windows.Point point_0, string string_1)
	{
		if (ucCursorToolTip_1 == null)
		{
			ucCursorToolTip_1 = new UcCursorToolTip();
		}
		if (ucCursorImage_0 != null && ucCursorImage_1.Visibility == Visibility.Visible)
		{
			method_274();
			return;
		}
		point_0 = camCanvasDx.PointToScreen(new System.Windows.Point(point_0.X, 0.0 - point_0.Y));
		method_277();
		cursorTooltipPopup.HorizontalOffset = point_0.X;
		cursorTooltipPopup.VerticalOffset = point_0.Y;
		ucCursorToolTip_1.SetToolTip(string_1);
		ucCursorToolTip_1.Visibility = Visibility.Visible;
	}

	private void method_272()
	{
		ucCursorToolTip_0.Visibility = Visibility.Collapsed;
	}

	private void method_273()
	{
		method_278();
		ucCursorToolTip_0.Visibility = Visibility.Collapsed;
	}

	private void method_274()
	{
		method_278();
		ucCursorToolTip_1.Visibility = Visibility.Collapsed;
	}

	private void method_275()
	{
		cursorImagePopup.IsOpen = true;
		cursorImagePopup.IsInUse = true;
	}

	private void method_276()
	{
		cursorImagePopup.IsOpen = false;
		cursorImagePopup.IsInUse = false;
	}

	private void method_277()
	{
		cursorTooltipPopup.IsOpen = true;
		cursorTooltipPopup.IsInUse = true;
	}

	private void method_278()
	{
		cursorTooltipPopup.IsOpen = false;
		cursorTooltipPopup.IsInUse = false;
	}

	private void method_279(CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0 = CommandEnums.CommandStatusExtended.Step1)
	{
		ucDrawingInputControlBase_0 = DrawingInputControlHelper.GetOtherInputControl(eCommandType_0, commandStatusExtended_0);
		if (ucDrawingInputControlBase_0 != null)
		{
			method_281();
		}
	}

	private void method_280(CommonEnums.eShape eShape_0, CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0 = CommandEnums.CommandStatusExtended.Step1)
	{
		ucDrawingInputControlBase_0 = DrawingInputControlHelper.GetDrawingInputControl(eShape_0, eCommandType_0, commandStatusExtended_0);
		if (ucDrawingInputControlBase_0 != null)
		{
			method_281();
		}
	}

	private void method_281()
	{
		if (ucDrawingInputControlBase_0 != null)
		{
			ucDrawingInputControlBase_0.Focus();
			ucDrawingInputControlBase_0.HandlePreviewKeyDown += OnPreviewKeyDown;
			drawingInputControlPopup.IsOpen = true;
			drawingInputControlPopup.IsInUse = true;
			drawingInputControlPopup.Child = ucDrawingInputControlBase_0;
		}
	}

	private UcDrawingInputControlBase method_282()
	{
		return ucDrawingInputControlBase_0;
	}

	private void method_283(System.Windows.Point point_0)
	{
		if (ucDrawingInputControlBase_0 != null && CurrentAppMode == CommonEnums.eApplicationMode.CAD && DrawingInputControlHelper.CanShowDrawingInputControl(cadCanvas.CurrentCommand))
		{
			point_0 = cadCanvasDx.PointToScreen(new System.Windows.Point(point_0.X, 0.0 - point_0.Y));
			int num = 10;
			SteelsCAM.DrawingGeometry.RectangleF rectangleF = new SteelsCAM.DrawingGeometry.RectangleF(point_0.X + 10.0, point_0.Y - ucDrawingInputControlBase_0.ActualHeight - 10.0, ucDrawingInputControlBase_0.ActualWidth, ucDrawingInputControlBase_0.ActualHeight);
			System.Windows.Point point = new System.Windows.Point(cadCanvasDxHost.ActualWidth, 0.0);
			bool flag = rectangleF.Right >= point.X;
			bool flag2 = rectangleF.Top <= point.Y;
			double num2 = 0.0;
			double num3 = 0.0;
			if (flag && flag2)
			{
				num2 = point_0.X - (ucDrawingInputControlBase_0.ActualWidth + (double)num);
				num3 = point_0.Y + (double)num;
			}
			else if (flag && !flag2)
			{
				num2 = point_0.X - (ucDrawingInputControlBase_0.ActualWidth + (double)num);
				num3 = point_0.Y - (ucDrawingInputControlBase_0.ActualHeight + (double)num);
			}
			else if (!flag && flag2)
			{
				num2 = point_0.X + (double)num;
				num3 = point_0.Y + (double)num;
			}
			else
			{
				num2 = point_0.X + (double)num;
				num3 = point_0.Y - (ucDrawingInputControlBase_0.ActualHeight + (double)num);
			}
			drawingInputControlPopup.HorizontalOffset = num2;
			drawingInputControlPopup.VerticalOffset = num3;
			ucDrawingInputControlBase_0.Visibility = Visibility.Visible;
		}
	}

	private void method_284(System.Windows.Point point_0)
	{
		if (ucDrawingInputControlBase_0 == null || CurrentAppMode != CommonEnums.eApplicationMode.CAD || !DrawingInputControlHelper.CanShowDrawingInputControl(cadCanvas.CurrentCommand))
		{
			return;
		}
		point_0 = cadCanvasDx.PointToScreen(new System.Windows.Point(point_0.X, 0.0 - point_0.Y));
		int num = 10;
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = SteelsCAM.DrawingGeometry.RectangleF.Null;
		double actualHeight = ucDrawingInputControlBase_0.ActualHeight;
		double actualWidth = ucDrawingInputControlBase_0.ActualWidth;
		double actualWidth2 = cadCanvasDxHost.ActualWidth;
		switch (drawingInputControlLocation_0)
		{
		case CommonEnums.DrawingInputControlLocation.LeftTopCorner:
			if (new SteelsCAM.DrawingGeometry.RectangleF(0.0, 0.0, actualWidth + (double)num, actualHeight + (double)num).ContainsInPrecision(point_0.X, point_0.Y, 1))
			{
				drawingInputControlLocation_0 = CommonEnums.DrawingInputControlLocation.RightTopCorner;
				drawingInputControlPopup.HorizontalOffset = actualWidth2 - actualWidth;
			}
			break;
		case CommonEnums.DrawingInputControlLocation.RightTopCorner:
			if (new SteelsCAM.DrawingGeometry.RectangleF(actualWidth2 - actualWidth - (double)num, 0.0, actualWidth, actualHeight + (double)num).ContainsInPrecision(point_0.X, point_0.Y, 1))
			{
				drawingInputControlLocation_0 = CommonEnums.DrawingInputControlLocation.LeftTopCorner;
				drawingInputControlPopup.HorizontalOffset -= drawingInputControlPopup.HorizontalOffset;
			}
			break;
		}
		ucDrawingInputControlBase_0.Visibility = Visibility.Visible;
	}

	private void method_285()
	{
		ucDrawingInputControlBase_0 = null;
		drawingInputControlPopup.IsOpen = false;
		drawingInputControlPopup.IsInUse = false;
		drawingInputControlPopup.Child = null;
	}

	private void method_286(SteelsCAM.CadCam.Command.ICommand icommand_0)
	{
		if (!DrawingInputControlHelper.CanShowDrawingInputControl(icommand_0))
		{
			method_285();
		}
	}

	private void method_287()
	{
		if (ucDrawingInputControlBase_0 != null)
		{
			if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
			{
				ucDrawingInputControlBase_0.Visibility = Visibility.Visible;
			}
			else
			{
				ucDrawingInputControlBase_0.Visibility = Visibility.Collapsed;
			}
		}
	}

	private void btnZoomWindowZoomIn_Click(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			System.Windows.Point point = cadCanvasDx.PointToScreen(new System.Windows.Point(cadCanvasDx.LastMouseWheelPoint.X, cadCanvasDx.LastMouseWheelPoint.Y));
			cadCanvasDx.Zoom((float)point.X, (float)point.Y);
		}
		else if (CurrentAppMode != CommonEnums.eApplicationMode.CAM && CurrentAppMode != CommonEnums.eApplicationMode.PipeCam)
		{
			ZoomControl zoomControl = ((CurrentAppMode == CommonEnums.eApplicationMode.CAD) ? this.zoomControl : CamZoomControl);
			method_289(zoomControl, bool_6: true);
			double num = zoomControl.ScaleByFactor * 100.0 * zoomControl.MeasurementFactor;
			if (!(zoomControl.ZoomPercentage >= 5000.0))
			{
				zoomControl.ZoomPercentage += num;
			}
		}
		else
		{
			System.Windows.Point point2 = camCanvasDx.PointToScreen(new System.Windows.Point(camCanvasDx.LastMouseWheelPoint.X, camCanvasDx.LastMouseWheelPoint.Y));
			camCanvasDx.Zoom((float)point2.X, (float)point2.Y);
		}
	}

	private void btnZoomWindowZoomOut_Click(object sender, RoutedEventArgs e)
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			System.Windows.Point point = cadCanvasDx.PointToScreen(new System.Windows.Point(cadCanvasDx.LastMouseWheelPoint.X, cadCanvasDx.LastMouseWheelPoint.Y));
			cadCanvasDx.Zoom((float)point.X, (float)point.Y, -40f);
		}
		else if (CurrentAppMode != CommonEnums.eApplicationMode.CAM && CurrentAppMode != CommonEnums.eApplicationMode.PipeCam)
		{
			ZoomControl zoomControl = ((CurrentAppMode == CommonEnums.eApplicationMode.CAD) ? this.zoomControl : CamZoomControl);
			method_289(zoomControl, bool_6: false);
			double num = zoomControl.ScaleByFactor * 100.0 * zoomControl.MeasurementFactor;
			if (!(zoomControl.ZoomPercentage <= num))
			{
				zoomControl.ZoomPercentage -= num;
			}
		}
		else
		{
			System.Windows.Point point2 = camCanvasDx.PointToScreen(new System.Windows.Point(camCanvasDx.LastMouseWheelPoint.X, camCanvasDx.LastMouseWheelPoint.Y));
			camCanvasDx.Zoom((float)point2.X, (float)point2.Y, -40f);
		}
	}

	private bool method_288()
	{
		if (!Keyboard.IsKeyDown(Key.LeftCtrl))
		{
			return Keyboard.IsKeyDown(Key.RightCtrl);
		}
		return true;
	}

	private void method_289(ZoomControl zoomControl_0, bool bool_6)
	{
		int zoomFactor = zoomControl_0.ZoomCanvas.ConfigurationSettings.ZoomFactor;
		Stack<double> stack = ((CurrentAppMode == CommonEnums.eApplicationMode.CAD) ? stack_0 : stack_2);
		Stack<double> stack2 = ((CurrentAppMode == CommonEnums.eApplicationMode.CAD) ? stack_1 : stack_3);
		if (method_288())
		{
			bool_4 = true;
			zoomControl_0.ScaleByFactor = 0.05;
			return;
		}
		if (bool_6)
		{
			if (stack.Count > 0)
			{
				zoomControl_0.ScaleByFactor = stack.Pop();
			}
			else if (stack2.Count == 0)
			{
				stack2.Push(zoomControl_0.ScaleByFactor);
			}
			else if (zoomControl_0.Zoom < zoomControl_0.MaxZoom)
			{
				double num = zoomControl_0.ScaleByFactor;
				if (bool_4)
				{
					num = stack2.First();
				}
				double num2 = num + num * (double)zoomFactor / 100.0;
				if (num2 > zoomControl_0.MaxZoom)
				{
					num2 = zoomControl_0.MaxZoom;
				}
				zoomControl_0.ScaleByFactor = num2;
				stack2.Push(zoomControl_0.ScaleByFactor);
			}
		}
		else if (stack2.Count > 0)
		{
			zoomControl_0.ScaleByFactor = stack2.Pop();
		}
		else if (stack.Count == 0)
		{
			stack.Push(zoomControl_0.ScaleByFactor);
		}
		else if (zoomControl_0.Zoom > zoomControl_0.MinZoom)
		{
			double num3 = zoomControl_0.ScaleByFactor;
			if (bool_4)
			{
				num3 = stack.First();
			}
			double num4 = num3 + num3 * (double)zoomFactor / 100.0;
			if (num4 < zoomControl_0.MinZoom)
			{
				num4 = zoomControl_0.MinZoom;
			}
			zoomControl_0.ScaleByFactor = num4;
			stack.Push(zoomControl_0.ScaleByFactor);
		}
		bool_4 = false;
	}

	private void method_290(ZoomControl zoomControl_0, int int_1)
	{
		bool bool_ = method_291(int_1, zoomControl_0.ZoomCanvas.ConfigurationSettings.IsReverseZoom);
		method_289(zoomControl_0, bool_);
	}

	private bool method_291(int int_1, bool bool_6)
	{
		bool flag = int_1 < 0;
		if (bool_6)
		{
			return !flag;
		}
		return flag;
	}

	private void method_292()
	{
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			if (stack_0.Count > 0)
			{
				zoomControl.ScaleByFactor = stack_0.Last();
			}
			else if (stack_1.Count > 0)
			{
				zoomControl.ScaleByFactor = stack_1.Last();
			}
			stack_0.Clear();
			stack_1.Clear();
		}
		else
		{
			if (stack_2.Count > 0)
			{
				CamZoomControl.ScaleByFactor = stack_2.Last();
			}
			else if (stack_3.Count > 0)
			{
				CamZoomControl.ScaleByFactor = stack_3.Last();
			}
			stack_2.Clear();
			stack_3.Clear();
		}
	}

	private void method_294(object sender, MouseButtonEventArgs e)
	{
		method_297(bool_6: true);
		CanvasDirect2D.DisableResizing();
	}

	private void method_295(object sender, DragCompletedEventArgs e)
	{
		method_297(bool_6: false);
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAD)
		{
			CanvasDirect2D.EnableResizing(cadCanvasDx.CanvasD2D);
			cadCanvasDx.DoInvalidate();
		}
		else
		{
			CanvasDirect2D.EnableResizing(camCanvasDx.CanvasD2D);
			camCanvasDx.DoInvalidate();
		}
	}


	private void method_297(bool bool_6)
	{
		try
		{
			bool isHitTestVisible = !bool_6;
			zoomControl.IsHitTestVisible = isHitTestVisible;
			CamZoomControl.IsHitTestVisible = isHitTestVisible;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void btnMirrorSheetH_Click(object sender, RoutedEventArgs e)
	{
		method_298(CommonEnums.eFlipType.YFlip);
	}

	private void btnMirrorSheetV_Click(object sender, RoutedEventArgs e)
	{
		method_298(CommonEnums.eFlipType.XFlip);
	}

	private void btnRotateSheetCW_Click(object sender, RoutedEventArgs e)
	{
		method_299(CommonEnums.eRotationDirection.CW);
	}

	private void btnRotateSheetCCW_Click(object sender, RoutedEventArgs e)
	{
		method_299(CommonEnums.eRotationDirection.CCW);
	}

	private void method_298(CommonEnums.eFlipType eFlipType_0)
	{
		using (new OverrideCursor(camCanvas.GetHourGlassCursor()))
		{
			List<UsedPortionTool> list = camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList();
			if (!list.IsNullOrEmpty())
			{
				MirrorHelper.MirrorWholeSheet(eFlipType_0, camCanvas.CanvasRect, list, camCanvas.GetCurrentCamShapes(), camCanvas);
				CAxisHelper.ShowInvalidCAxisWarningMessage(camCanvas);
				WPFManualNesting.SetSheetRectange(camCanvas);
				SelectedPanel.SetDynamicSheetImage();
				if (method_300())
				{
					camCanvas.ClearSuggestedSnapPoint();
					camCanvas.SetCommand(new NoneCommand());
				}
				camCanvas.DoInvalidate();
			}
		}
	}

	private void method_299(CommonEnums.eRotationDirection eRotationDirection_0)
	{
		using (new OverrideCursor(camCanvas.GetHourGlassCursor()))
		{
			List<UsedPortionTool> list = camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList();
			if (!list.IsNullOrEmpty())
			{
				double num = 0.0;
				num = ((eRotationDirection_0 != CommonEnums.eRotationDirection.CW) ? 90.0 : (-90.0));
				RotationHelper.RotateWholeSheet(num, camCanvas.CanvasRect, list, camCanvas.GetCurrentCamShapes(), camCanvas);
				CAxisHelper.ShowInvalidCAxisWarningMessage(camCanvas);
				camCanvas.SetSizeOfCanvas(new System.Windows.Size(camCanvas.CanvasRect.Height, camCanvas.CanvasRect.Width));
				camCanvas.RebuildCanvasGeometry();
				SelectedPanel.SheetSize = new SteelsCAM.DrawingGeometry.SizeF(camCanvas.MCanvasSize.Width, camCanvas.MCanvasSize.Height);
				WPFManualNesting.SetSheetRectange(camCanvas);
				SelectedPanel.SetDynamicSheetImage();
				if (method_300())
				{
					camCanvas.ClearSuggestedSnapPoint();
					camCanvas.SetCommand(new NoneCommand());
				}
				camCanvas.DoInvalidate();
			}
		}
	}

	private bool method_300()
	{
		if (camCanvas.CurrentCommand is MoveOriginCommand)
		{
			return true;
		}
		return false;
	}

	private void method_301()
	{
		method_304();
	}

	private void method_302(double double_5)
	{
		method_308(double_5);
	}

	private void method_303(bool bool_6)
	{
		try
		{
			if (bool_6)
			{
				method_309();
				return;
			}
			method_310();
			method_307();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_304()
	{
		if (method_306())
		{
			imageOpacityPopup.IsOpen = true;
			imageOpacityPopup.IsInUse = true;
			ucImageOpacity.Visibility = Visibility.Visible;
		}
		else
		{
			imageOpacityPopup.IsOpen = false;
			imageOpacityPopup.IsInUse = false;
			ucImageOpacity.Visibility = Visibility.Collapsed;
		}
		method_307();
	}

	private void method_305()
	{
		if (imageOpacityPopup.IsOpen && imageOpacityPopup.Child != null && imageOpacityPopup.PlacementTarget is FrameworkElement frameworkElement)
		{
			FrameworkElement frameworkElement2 = imageOpacityPopup.Child as FrameworkElement;
			imageOpacityPopup.HorizontalOffset = frameworkElement.ActualWidth - frameworkElement2.ActualWidth;
			imageOpacityPopup.VerticalOffset = frameworkElement.ActualHeight - frameworkElement2.ActualHeight;
		}
	}

	private bool method_306()
	{
		if (cadCanvas.DataModel.SelectedCount == 0)
		{
			return false;
		}
		if (!(cadCanvas.CurrentCommand is SelectCommand) && !(cadCanvas.CurrentCommand is MoveCommand))
		{
			return false;
		}
		if (cadCanvas.DataModel.SelectedObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Image))
		{
			return true;
		}
		return false;
	}

	private void method_307()
	{
		if (ucImageOpacity.Visibility != Visibility.Collapsed)
		{
			ImageTool imageTool = cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>().FirstOrDefault();
			if (imageTool != null)
			{
				ucImageOpacity.SetSliderValue(imageTool.ImageParameter.Opacity);
			}
		}
	}

	private void method_308(double double_5)
	{
		List<ImageTool> list = cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>().ToList();
		if (!list.IsNullOrEmpty())
		{
			list.ForEach((ImageTool imageTool_0) =>
			{
				imageTool_0.UpdateOpacity(double_5);
			});
			cadCanvas.DoInvalidate();
		}
	}

	private void method_309()
	{
		List<ImageTool> list = cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>().ToList();
		if (!list.IsNullOrEmpty())
		{
			list.ForEach((ImageTool imageTool_0) =>
			{
				imageTool_0.CommitOpacity();
			});
			cadCanvas.DoInvalidate();
		}
	}

	private void method_310()
	{
		List<ImageTool> list = cadCanvas.DataModel.SelectedObjects.OfType<ImageTool>().ToList();
		if (!list.IsNullOrEmpty())
		{
			list.ForEach((ImageTool imageTool_0) =>
			{
				imageTool_0.ResetOpacity();
			});
			cadCanvas.DoInvalidate();
		}
	}

	private void ucImageOpacity_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		method_305();
	}

	private void method_311(PersistToggleButton persistToggleButton_1)
	{
		persistToggleButton_0 = persistToggleButton_1;
	}

	private void MainWindow1_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		ApplyResponsiveCommandLayout(e.NewSize.Width);
		if (ribbonMain1 != null && e.WidthChanged)
		{
			bool compact = e.NewSize.Width < 420;
			foreach (var tab in ribbonMain1.Tabs)
			{
				if (compact)
					tab.MinWidth = 64;
				else
					tab.ClearValue(MinWidthProperty);
			}
		}
		if (!IsLoaded || IsPipeWorkspaceSelected)
		{
			return;
		}
		System.Windows.Point point_ = cadCanvasDx.PointFromScreen(new System.Windows.Point(cadCanvasDxHost.ActualWidth / 2.0, cadCanvasDxHost.ActualHeight / 2.0));
		point_.Y = 0.0 - point_.Y;
		method_284(point_);
		method_305();
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAM || CurrentAppMode == CommonEnums.eApplicationMode.PipeCam)
		{
			if (WindowState == WindowState.Minimized)
			{
				gridSheetControlPanelPopup.OnWindowStateChanged(WindowState);
			}
			else
			{
				method_81();
			}
		}
	}

	private void MainWindow1_StateChanged(object sender, EventArgs e)
	{
		if (!IsLoaded)
		{
			return;
		}
		if (IsPipeWorkspaceSelected)
		{
			if (WindowState != WindowState.Minimized)
			{
				UseOpaquePipeClientArea();
			}
			return;
		}
		IEnumerable<BasePopup> enumerable = method_315();
		if (enumerable.IsNullOrEmpty())
		{
			return;
		}
		foreach (BasePopup item in enumerable)
		{
			item.OnWindowStateChanged(WindowState);
		}
		if (CurrentAppMode == CommonEnums.eApplicationMode.CAM || CurrentAppMode == CommonEnums.eApplicationMode.PipeCam)
		{
			if (WindowState == WindowState.Minimized)
			{
				gridSheetControlPanelPopup.OnWindowStateChanged(WindowState);
			}
			else
			{
				method_81();
			}
		}
	}

	private void method_312(bool bool_6, BusyIndicatorPopup busyIndicatorPopup_0)
	{
		if (!IsPipeWorkspaceSelected && busyIndicatorPopup_0 != null && busyIndicatorPopup_0.Child != null && busyIndicatorPopup_0.IsInUse)
		{
			method_313(bool_6, busyIndicatorPopup_0);
		}
	}

	private void method_313(bool bool_6, Popup popup_0)
	{
		popup_0.SetCurrentValue(Popup.IsOpenProperty, bool_6);
		if (popup_0.IsOpen)
		{
			popup_0.Child.Focus();
		}
	}

	private void method_314()
	{
		if (!IsLoaded || IsPipeWorkspaceSelected)
		{
			return;
		}
		IEnumerable<BasePopup> enumerable = method_315();
		if (enumerable.IsNullOrEmpty())
		{
			return;
		}
		foreach (BasePopup item in enumerable)
		{
			if (item.IsEligible())
			{
				if (!item.IsOpen)
				{
					item.SetCurrentValue(Popup.IsOpenProperty, true);
					item.Child.Focus();
				}
			}
			else if (item.IsOpen)
			{
				item.SetCurrentValue(Popup.IsOpenProperty, false);
			}
		}
	}

	private IEnumerable<BasePopup> method_315()
	{
		if (ienumerable_0.IsNullOrEmpty())
		{
			ienumerable_0 = WPFCommon.GetTypedChild<BasePopup>(this);
		}
		return ienumerable_0;
	}

	private void method_316(CommonEnums.eApplicationMode eApplicationMode_0)
	{
		switch (eApplicationMode_0)
		{
		case CommonEnums.eApplicationMode.CAD:
		case CommonEnums.eApplicationMode.PipeCad:
			ribbonMain1.SelectedTabIndex = 0;
			break;
		case CommonEnums.eApplicationMode.CAM:
		case CommonEnums.eApplicationMode.PipeCam:
			if (ribbonMain1.SelectedTabIndex == 1)
			{
				ribbonMain1.SelectedTabIndex = -1;
			}
			ribbonMain1.SelectedTabIndex = 1;
			break;
		}
	}

	private bool method_317()
	{
		return camCanvas.DataModel.ActiveDrawingObjects.Any();
	}

	private void method_318()
	{
		if (nestingTaskContext_0 == null)
		{
			return;
		}
		if (nestingTaskContext_0.NestingCompletedEventArg != null)
		{
			object addedCamShapes = nestingTaskContext_0.NestingCompletedEventArg.AddedCamShapes;
			if (addedCamShapes != null && addedCamShapes is AddPart && addedCamShapes is AddPart addPart)
			{
				addPart.Dispose();
			}
		}
		nestingTaskContext_0.Dispose();
	}

	private void qabtnMark_Click(object sender, RoutedEventArgs e)
	{
		MarkingOptionCommand markingOptionCommand = new MarkingOptionCommand(CurrentAppMode);
		method_1(markingOptionCommand);
		markingOptionCommand.Execute();
	}

	private void method_319(object sender, RoutedEventArgs e)
	{
	}

	private void method_320(object sender, RoutedEventArgs e)
	{
	}

	private void method_321(object sender, RoutedEventArgs e)
	{
		Configuration configuration = Configuration.GetConfiguration();
		NewPipeSheetSize newPipeSheetSize = new NewPipeSheetSize();
		newPipeSheetSize.Diameter = configuration.PipeDiameter;
		newPipeSheetSize.Width = configuration.SheetWidth;
		NewPipeSheetSize gparam_ = newPipeSheetSize;
		gparam_ = DialogHelper.GetDialogInputV2(gparam_, bool_0: false);
		if (gparam_ != null)
		{
			System.Windows.Size size = gparam_.GetSize();
			method_68(null, size.Width, size.Height);
		}
	}

	private void method_322(object sender, RoutedEventArgs e)
	{
		method_1(new PipeSheetSizeCommand());
		CurrentCommand.Execute();
	}

	private void method_323(object sender, RoutedEventArgs e)
	{
		method_244();
	}

	private void method_325(object sender, RoutedEventArgs e)
	{
		List<CommonEnums.PipeOptionDialogTabs> list = new List<CommonEnums.PipeOptionDialogTabs>();
		list.Add(CommonEnums.PipeOptionDialogTabs.PipeCuttingPathStrategy);
		List<CommonEnums.PipeOptionDialogTabs> list2 = list;
		FrmPipeOptionDialog frmPipeOptionDialog = new FrmPipeOptionDialog(list2);
		frmPipeOptionDialog.ShowDialog();
	}

	private void btnTextMarkCam_Click(object sender, RoutedEventArgs e)
	{
		method_1(new TextCommandCAM(TextCommand.TextToolsCommandType.VectorTextTool, CommonEnums.TextMarkOperationType.InsertTextMark));
		CurrentCommand.Execute();
		cadCanvas.SetCurrentCommandPostfixResourceKey(btnText.HeaderResourceKey);
	}

	private void btnTestSimulation_Click(object sender, RoutedEventArgs e)
	{
		string file = FileManager.SelectWindowsFile(CommonEnums.FileExtension.ESSI);
		if (file != null)
		{
			new GenerateEssiCommandV7().TestsimulationFile(file);
		}
	}

	private void method_326()
	{
		method_318();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_327(Type type_0, string string_1)
	{
		return Delegate.CreateDelegate(type_0, this, string_1);
	}

	[CompilerGenerated]
	private void method_328()
	{
		double double_ = Math.Round(cadCanvasDx.CurrentCanvas.MousePoint.X, 3);
		double double_2 = Math.Round(cadCanvasDx.CurrentCanvas.MousePoint.Y, 3);
		method_14(double_, double_2, cadCanvas.ConfigurationSettings.MeasurementUnit);
		if (hruler.Visibility == Visibility.Visible)
		{
			hruler.UpdateRuler();
		}
		if (vruler.Visibility == Visibility.Visible)
		{
			vruler.UpdateRuler();
		}
	}

	[CompilerGenerated]
	private void method_329()
	{
		cadBusyIndicator.IsBusy = false;
		cadBusyIndicator.ProgressPercentage = 0.0;
	}

	[CompilerGenerated]
	private void method_330(double double_5, string string_1, string string_2)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			ibusyIndicator_0.SetMessage(string_1);
		}
		if (!string.IsNullOrEmpty(string_2))
		{
			ibusyIndicator_0.SetTitle(string_2);
		}
	}

	[CompilerGenerated]
	private void method_331(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
	{
		cadBusyIndicator.Dispatcher.EnsureUIThread(() =>
		{
			ibusyIndicator_0.IsBusy = false;
		});
	}

	[CompilerGenerated]
	private void method_332()
	{
		ibusyIndicator_0.IsBusy = false;
		cadCanvas.EnableMouseMove();
		method_59(CommonFunction.GetUIMessage("OperationCancelled"));
	}

	[CompilerGenerated]
	private void method_333(Exception exception_0)
	{
		ibusyIndicator_0.IsBusy = false;
		cadCanvas.EnableMouseMove();
		method_59(CommonFunction.GetUIMessage("OperationCancelled"));
		if (exception_0 != null)
		{
			ExceptionHelper.LogError(exception_0);
		}
	}

	[CompilerGenerated]
	private void method_334()
	{
		ibusyIndicator_0.IsBusy = false;
	}

	[CompilerGenerated]
	private void method_335(double double_5, string string_1, string string_2)
	{
		ibusyIndicator_0.SetProgress((int)double_5);
		if (!string.IsNullOrEmpty(string_1))
		{
			ibusyIndicator_0.SetMessage(string_1);
		}
		if (!string.IsNullOrEmpty(string_2))
		{
			ibusyIndicator_0.SetTitle(string_2);
		}
	}

	[CompilerGenerated]
	private void method_336(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
	{
		cadBusyIndicator.Dispatcher.EnsureUIThread(() =>
		{
			ibusyIndicator_0.IsBusy = false;
		});
	}

	[CompilerGenerated]
	private void method_337()
	{
		ibusyIndicator_0.IsBusy = false;
		cadCanvas.EnableMouseMove();
		method_59(CommonFunction.GetUIMessage("OperationCancelled"));
	}

	[CompilerGenerated]
	private void method_338(Exception exception_0)
	{
		ibusyIndicator_0.IsBusy = false;
		cadCanvas.EnableMouseMove();
		method_59(CommonFunction.GetUIMessage("OperationCancelled"));
		if (exception_0 != null)
		{
			ExceptionHelper.LogError(exception_0);
		}
	}

	[CompilerGenerated]
	private void method_339(double double_5, string string_1, string string_2)
	{
		ibusyIndicator_0.SetProgress((int)double_5);
		if (!string.IsNullOrEmpty(string_1))
		{
			ibusyIndicator_0.SetMessage(string_1);
		}
		if (!string.IsNullOrEmpty(string_2))
		{
			ibusyIndicator_0.SetTitle(string_2);
		}
	}

	[CompilerGenerated]
	private void method_340(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
	{
		cadBusyIndicator.Dispatcher.EnsureUIThread(() =>
		{
			ibusyIndicator_0.IsBusy = false;
		});
	}

	[CompilerGenerated]
	private void method_341()
	{
		ibusyIndicator_0.IsBusy = false;
		cadCanvas.EnableMouseMove();
		method_59(CommonFunction.GetUIMessage("OperationCancelled"));
	}

	[CompilerGenerated]
	private void method_342(Exception exception_0)
	{
		ibusyIndicator_0.IsBusy = false;
		cadCanvas.EnableMouseMove();
		method_59(CommonFunction.GetUIMessage("OperationCancelled"));
		if (exception_0 != null)
		{
			ExceptionHelper.LogError(exception_0);
		}
	}

	[CompilerGenerated]
	private void method_343()
	{
		ibusyIndicator_0.IsBusy = false;
	}

	[CompilerGenerated]
	private void method_344()
	{
		ibusyIndicator_0.IsBusy = false;
	}

	[CompilerGenerated]
	private void method_345(string string_1)
	{
		string item = SheetHelper.TakeSheetBackup(camCanvas, string_1);
		list_1.Add(item);
	}

	[CompilerGenerated]
	private void method_346()
	{
		Dispatcher.EnsureUIThreadSync(() =>
		{
			ibusyIndicator_1.Reset();
		});
	}

	[CompilerGenerated]
	private static void smethod_4(string string_1)
	{
		if (File.Exists(string_1))
		{
			File.Delete(string_1);
		}
	}

	[CompilerGenerated]
	private void method_347()
	{
		Dispatcher.EnsureUIThreadSend(() =>
		{
			ibusyIndicator_1.IsBusy = true;
		});
	}

	[CompilerGenerated]
	private void method_348()
	{
		Dispatcher.EnsureUIThreadSend(() =>
		{
			ibusyIndicator_1.IsBusy = false;
		});
	}

	[CompilerGenerated]
	private void method_349()
	{
		ibusyIndicator_1.Reset();
	}

	[CompilerGenerated]
	private void method_350()
	{
		ibusyIndicator_1.IsBusy = true;
	}

	[CompilerGenerated]
	private void method_351()
	{
		ibusyIndicator_1.IsBusy = false;
	}

	[CompilerGenerated]
	private void method_352()
	{
		btnAutonestRemaningShape.IsEnabled = true;
	}

	[CompilerGenerated]
	private static void smethod_5(IDrawObject idrawObject_0)
	{
		idrawObject_0.ShapeParam.SetDirty(isDirty: true);
	}

	[CompilerGenerated]
	private static bool smethod_6(IPartInfo ipartInfo_0)
	{
		return ipartInfo_0 is SinglePartInfo;
	}

	[CompilerGenerated]
	private static bool smethod_7(SinglePartInfo singlePartInfo_0)
	{
		return singlePartInfo_0.RemainingParts > 0;
	}

	[CompilerGenerated]
	private void method_353(string string_1)
	{
		string item = SheetHelper.TakeSheetBackup(camCanvas, string_1);
		list_1.Add(item);
	}

	[CompilerGenerated]
	private static bool smethod_8(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.Dimension;
		}
		return true;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_9(IDrawObject idrawObject_0)
	{
		return (CAMShapeTool)idrawObject_0;
	}

	[CompilerGenerated]
	private static void smethod_10(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.IsSelected = false;
	}

	[CompilerGenerated]
	private static void smethod_11(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}

	[CompilerGenerated]
	private void method_354(string string_1)
	{
		string item = SheetHelper.TakeSheetBackup(camCanvas, string_1);
		list_1.Add(item);
	}

	[CompilerGenerated]
	private void method_355(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
	{
		ibusyIndicator_1.IsBusy = false;
	}

	[CompilerGenerated]
	private void method_356(Exception exception_0)
	{
		ibusyIndicator_1.IsBusy = false;
		camCanvas.EnableMouseMove();
		method_59(CommonFunction.GetUIMessage("OperationCancelled"));
		if (exception_0 != null)
		{
			ExceptionHelper.LogError(exception_0);
		}
	}

	[CompilerGenerated]
	private void method_357()
	{
		Dispatcher.EnsureUIThread(() =>
		{
			ibusyIndicator_1.IsBusy = true;
		});
	}

	[CompilerGenerated]
	private void method_358()
	{
		Dispatcher.EnsureUIThread(() =>
		{
			ibusyIndicator_1.IsBusy = false;
		});
	}

	[CompilerGenerated]
	private void method_359()
	{
		ibusyIndicator_1.IsBusy = true;
	}

	[CompilerGenerated]
	private void method_360()
	{
		ibusyIndicator_1.IsBusy = false;
	}

	[CompilerGenerated]
	private void method_361()
	{
		PartPanelHelper.LoadPartsToCamCanvas(camCanvas.GetCurrentCamShapes(), camCanvas, bool_0: false);
	}

	[CompilerGenerated]
	private void method_362(string string_1)
	{
		string item = SheetHelper.TakeSheetBackup(camCanvas, string_1);
		list_1.Add(item);
	}

	[CompilerGenerated]
	private static bool smethod_12(RemnantTool remnantTool_0)
	{
		return remnantTool_0.IsValidRemnant;
	}

	[CompilerGenerated]
	private static bool smethod_13(LeadPoint leadPoint_0)
	{
		return leadPoint_0 is RemnantLeadPoint;
	}

	[CompilerGenerated]
	private static bool smethod_14(IPartInfo ipartInfo_0)
	{
		return ipartInfo_0.NestedParts > 0;
	}

	[CompilerGenerated]
	private static bool smethod_15(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.MText;
		}
		return true;
	}

	[CompilerGenerated]
	private void method_364(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(cadCanvas.DataModel.AddObject);
	}

	[CompilerGenerated]
	private void method_365(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(cadCanvas.DataModel.AddObject);
	}

	[CompilerGenerated]
	private void method_366(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(cadCanvas.DataModel.AddObject);
	}

	[CompilerGenerated]
	private static bool smethod_16(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.CAMShape;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_17(IDrawObject idrawObject_0)
	{
		return (CAMShapeTool)idrawObject_0;
	}

	[CompilerGenerated]
	private static bool smethod_18(LeadPoint leadPoint_0)
	{
		return leadPoint_0 is RemnantLeadPoint;
	}

	[CompilerGenerated]
	private void method_367(IPartInfo ipartInfo_0)
	{
		camCanvas.PartsCollection.Add(ipartInfo_0);
	}

	[CompilerGenerated]
	private static List<IDrawObject> smethod_19(AddPartDataGrid addPartDataGrid_0)
	{
		return addPartDataGrid_0.DrawingShapes;
	}

	[CompilerGenerated]
	private void method_368(List<IDrawObject> list_2)
	{
		list_2.ForEach((IDrawObject idrawObject_0) =>
		{
			SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(cadCanvas.DataModel.DrawingObjects);
			CAMShapeTool cAMShapeTool = idrawObject_0 as CAMShapeTool;
			SteelsCAM.DrawingGeometry.RectangleF boundingBox = cAMShapeTool.BoundingBox;
			UnitPoint unitPoint_ = new UnitPoint(boundingRectangle.X - boundingBox.X, boundingRectangle.Bottom - boundingBox.Top);
			cAMShapeTool.MoveShape(unitPoint_);
			cAMShapeTool.UpdateMeasurementsAndLocation();
			List<CloseShapeTool> allCloseShapes = ShapeHelper.GetAllCloseShapes(cAMShapeTool.CAMShapeParam, CommonEnums.eArc3PDirection.kCW);
			allCloseShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject drawObject) =>
				{
					drawObject.IsSelected = false;
					cadCanvas.DataModel.AddObject(cadCanvas.DataModel.ActiveLayer, drawObject);
				});
			});
		});
	}

	[CompilerGenerated]
	private void method_369(IDrawObject idrawObject_0)
	{
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(cadCanvas.DataModel.DrawingObjects);
		CAMShapeTool cAMShapeTool = idrawObject_0 as CAMShapeTool;
		SteelsCAM.DrawingGeometry.RectangleF boundingBox = cAMShapeTool.BoundingBox;
		UnitPoint unitPoint_ = new UnitPoint(boundingRectangle.X - boundingBox.X, boundingRectangle.Bottom - boundingBox.Top);
		cAMShapeTool.MoveShape(unitPoint_);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		List<CloseShapeTool> allCloseShapes = ShapeHelper.GetAllCloseShapes(cAMShapeTool.CAMShapeParam, CommonEnums.eArc3PDirection.kCW);
		allCloseShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject drawObject) =>
			{
				drawObject.IsSelected = false;
				cadCanvas.DataModel.AddObject(cadCanvas.DataModel.ActiveLayer, drawObject);
			});
		});
	}

	[CompilerGenerated]
	private void method_370(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.IsSelected = false;
			cadCanvas.DataModel.AddObject(cadCanvas.DataModel.ActiveLayer, idrawObject_0);
		});
	}

	[CompilerGenerated]
	private void method_371(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
		cadCanvas.DataModel.AddObject(cadCanvas.DataModel.ActiveLayer, idrawObject_0);
	}

	[CompilerGenerated]
	private void method_372()
	{
		dynamicControlContainer.Content = null;
		spDynamicControl.Visibility = Visibility.Collapsed;
		CurrentCommand.CurrentCanvas.SetCommand(new SelectCommand());
	}

	[CompilerGenerated]
	private void method_373()
	{
		drawingStatusBar.SetPopupStatus(string.Empty);
	}

	[CompilerGenerated]
	private static bool smethod_20(LeadPoint leadPoint_0)
	{
		return !(leadPoint_0 is OriginLeadPoint);
	}

	[CompilerGenerated]
	private static bool smethod_21(IPartInfo ipartInfo_0)
	{
		return !ipartInfo_0.IsVisible;
	}

	[CompilerGenerated]
	private static bool smethod_22(IPartInfo ipartInfo_0)
	{
		return ipartInfo_0.IsVisible;
	}

	[CompilerGenerated]
	private void method_374(IPartInfo ipartInfo_0)
	{
		camCanvas.PartsCollection.Add(ipartInfo_0);
	}

	[CompilerGenerated]
	private void method_375(IPartInfo ipartInfo_0)
	{
		ipartInfo_0.IsVisible = false;
		camCanvas.PartsCollection.Add(ipartInfo_0);
	}

	[CompilerGenerated]
	private void method_376(IPartInfo ipartInfo_0)
	{
		camCanvas.PartsCollection.Add(ipartInfo_0);
	}

	[CompilerGenerated]
	private static bool smethod_23(Window window_0)
	{
		if (window_0.GetType().Namespace.StartsWith("SteelsCAM"))
		{
			return window_0.IsVisible;
		}
		return false;
	}

	[CompilerGenerated]
	private void method_377()
	{
		camCanvas.DataModel.DeleteAllObject();
	}

	[CompilerGenerated]
	private static bool smethod_24(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Image;
	}

	[CompilerGenerated]
	private static void smethod_25(ImageTool imageTool_0)
	{
		imageTool_0.CommitOpacity();
	}

	[CompilerGenerated]
	private static void smethod_26(ImageTool imageTool_0)
	{
		imageTool_0.ResetOpacity();
	}
}
