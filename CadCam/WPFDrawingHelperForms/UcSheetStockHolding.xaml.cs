using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.CadCam.Compat;
using Microsoft.Win32;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcSheetStockHolding : UserControlBase, IComponentConnector, IStyleConnector
{
	[CompilerGenerated]
	private sealed class Class2413
	{
		public string string_0;

		public string method_0(SheetStockDetails sheetStockDetails_0)
		{
			return Path.Combine(string_0, Path.GetFileName(sheetStockDetails_0.SheetFilePath));
		}
	}

	[CompilerGenerated]
	private sealed class Class2414
	{
		public Microsoft.Win32.OpenFileDialog openFileDialog_0;

		public string string_0;

		public string string_1;

		public string string_2;

		public UcSheetStockHolding ucSheetStockHolding_0;

		public void method_0(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
		{
			ucSheetStockHolding_0.Dispatcher.EnsureUIThread(() =>
			{
				Directory.Delete(string_2, recursive: true);
				ucSheetStockHolding_0.method_9();
				Common.ShowMessage(ucSheetStockHolding_0._ParentWindow, ucSheetStockHolding_0.FindResource("SheetStocksImported").ToString(), string_0, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				ucSheetStockHolding_0.method_0();
				ucSheetStockHolding_0.method_10(bool_1: true);
			});
		}

		public void method_1()
		{
			ucSheetStockHolding_0.Dispatcher.EnsureUIThread(() =>
			{
				ucSheetStockHolding_0.busyIndicator.MessageTitle = string_1;
			});
			if (Directory.Exists(string_2))
			{
				Directory.Delete(string_2, recursive: true);
			}
			using (ZipFile zipFile = new ZipFile(openFileDialog_0.FileName))
			{
				zipFile.ExtractAll(string_2, ExtractExistingFileAction.OverwriteSilently);
			}
			ucSheetStockHolding_0.Dispatcher.EnsureUIThread(() =>
			{
				ucSheetStockHolding_0.busyIndicator.IsIndeterminate = false;
			});
			ucSheetStockHolding_0.method_6(string_2);
		}

		public void method_2()
		{
			Directory.Delete(string_2, recursive: true);
			ucSheetStockHolding_0.method_9();
			Common.ShowMessage(ucSheetStockHolding_0._ParentWindow, ucSheetStockHolding_0.FindResource("SheetStocksImported").ToString(), string_0, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			ucSheetStockHolding_0.method_0();
			ucSheetStockHolding_0.method_10(bool_1: true);
		}

		public void method_3()
		{
			ucSheetStockHolding_0.busyIndicator.MessageTitle = string_1;
		}

		private void method_4()
		{
			ucSheetStockHolding_0.busyIndicator.IsIndeterminate = false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2415
	{
		public string string_0;

		public List<FileInfo> list_0;

		public Microsoft.Win32.SaveFileDialog saveFileDialog_0;

		public int int_0;

		public int int_1;

		public string string_1;

		public UcSheetStockHolding ucSheetStockHolding_0;

		public void method_0(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
		{
			ucSheetStockHolding_0.Dispatcher.EnsureUIThread(() =>
			{
				ucSheetStockHolding_0.method_9();
				ucSheetStockHolding_0.method_10(bool_1: true);
				Common.ShowMessage(ucSheetStockHolding_0._ParentWindow, ucSheetStockHolding_0.FindResource("SheetStocksExported").ToString(), string_0, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			});
		}

		public void method_1()
		{
			using ZipFile zipFile = new ZipFile();
			foreach (FileInfo item in list_0)
			{
				ucSheetStockHolding_0.IsCancellationRequested(ucSheetStockHolding_0.nestingTaskContext_0);
				ucSheetStockHolding_0.nestingTaskContext_0.ReportProgress((int_0 + 1) * 100 / int_1, Path.GetFileName(item.FullName), string_1);
				zipFile.AddFile(item.FullName, string.Empty);
				int_0++;
			}
			ucSheetStockHolding_0.Dispatcher.EnsureUIThread(() =>
			{
				ucSheetStockHolding_0.busyIndicator.ProgressPercentage = 0.0;
				ucSheetStockHolding_0.busyIndicator.IsIndeterminate = true;
				ucSheetStockHolding_0.busyIndicator.ProgressMessageContent = string.Empty;
			});
			zipFile.Save(saveFileDialog_0.FileName);
		}

		public void method_2()
		{
			ucSheetStockHolding_0.method_9();
			ucSheetStockHolding_0.method_10(bool_1: true);
			Common.ShowMessage(ucSheetStockHolding_0._ParentWindow, ucSheetStockHolding_0.FindResource("SheetStocksExported").ToString(), string_0, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		private void method_3()
		{
			ucSheetStockHolding_0.busyIndicator.ProgressPercentage = 0.0;
			ucSheetStockHolding_0.busyIndicator.IsIndeterminate = true;
			ucSheetStockHolding_0.busyIndicator.ProgressMessageContent = string.Empty;
		}
	}

	public static readonly DependencyProperty CanDeleteRowProperty = DependencyProperty.Register("CanDeleteRow", typeof(bool), typeof(UcSheetStockHolding), new UIPropertyMetadata(true));

	public static readonly DependencyProperty PreviewSheetProperty = DependencyProperty.Register("PreviewSheet", typeof(bool), typeof(UcSheetStockHolding), new UIPropertyMetadata(true));

	public Window _ParentWindow;

	private string string_0;

	private NestingTaskContext nestingTaskContext_0;

	private ObservableCollection<SheetStockDetails> observableCollection_0 = new ObservableCollection<SheetStockDetails>();

	private SheetStockDetails sheetStockDetails_0;

	private WPFCamCanvas wpfcamCanvas_0;

	private bool bool_0;

	[CompilerGenerated]
	private List<SheetStockDetails> list_0;

	[CompilerGenerated]
	private static Func<FileInfo, DateTime> func_0;

	[CompilerGenerated]
	private static Action action_0;

	[CompilerGenerated]
	private static Action action_1;

	public bool CanDeleteRow
	{
		get
		{
			return (bool)GetValue(CanDeleteRowProperty);
		}
		set
		{
			SetValue(CanDeleteRowProperty, value);
		}
	}

	public bool PreviewSheet
	{
		get
		{
			return (bool)GetValue(PreviewSheetProperty);
		}
		set
		{
			SetValue(PreviewSheetProperty, value);
		}
	}

	public List<SheetStockDetails> SelectedSheetStockList
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		private set
		{
			list_0 = value;
		}
	}

	public UcSheetStockHolding()
	{
		InitializeComponent();
		method_0();
	}

	public UcSheetStockHolding(WPFCamCanvas wpfcamCanvas_1)
	{
		InitializeComponent();
		wpfcamCanvas_0 = wpfcamCanvas_1;
		string_0 = busyIndicator.MessageTitle;
		_ParentWindow = ((wpfcamCanvas_1 == null) ? null : WPFCommon.GetParentWindow(wpfcamCanvas_1));
		method_0();
	}

	public List<string> GetSelectedSheets()
	{
		if (dgSheetStock.SelectedIndex < 0)
		{
			return null;
		}
		sheetStockDetails_0 = dgSheetStock.SelectedItem as SheetStockDetails;
		SelectedSheetStockList = new List<SheetStockDetails>();
		foreach (object selectedItem in dgSheetStock.SelectedItems)
		{
			SelectedSheetStockList.Add(selectedItem as SheetStockDetails);
		}
		if (SelectedSheetStockList.IsNullOrEmpty())
		{
			return null;
		}
		string string_0 = ApplicationExtensions.SheetStockHoldingDirectory();
		return SelectedSheetStockList.Select((SheetStockDetails sheetStockDetails_0) => Path.Combine(string_0, Path.GetFileName(sheetStockDetails_0.SheetFilePath))).ToList();
	}

	public int GetMaterialThicknessId()
	{
		if (sheetStockDetails_0 == null)
		{
			return -1;
		}
		return sheetStockDetails_0.MaterialThicknessId;
	}

	private void method_0()
	{
		observableCollection_0 = new ObservableCollection<SheetStockDetails>();
		Task.Factory.StartNew(() =>
		{
			Dispatcher.EnsureUIThreadSync(() =>
			{
				busyIndicator.DisplayAfter = TimeSpan.Zero;
				busyIndicator.IsBusy = true;
			});
			List<SheetStockDetails> list = smethod_0();
			list.ForEach((SheetStockDetails sheetStockDetails_1) =>
			{
				observableCollection_0.Add(sheetStockDetails_1);
			});
			Dispatcher.EnsureUIThread(() =>
			{
				dgSheetStock.ItemsSource = observableCollection_0;
			});
			Dispatcher.EnsureUIThreadSync(() =>
			{
				busyIndicator.IsBusy = false;
			});
		});
	}

	private void UserControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		if (dgSheetStock != null)
		{
			dgSheetStock.SelectedIndex = 0;
		}
		dgSheetStock.Columns[0].Visibility = ((!CanDeleteRow) ? Visibility.Collapsed : Visibility.Visible);
		gbPreview.Visibility = ((!PreviewSheet) ? Visibility.Collapsed : Visibility.Visible);
		System.Windows.Controls.Button button = btnImport;
		Visibility visibility = (btnExport.Visibility = ((!PreviewSheet) ? Visibility.Collapsed : Visibility.Visible));
		button.Visibility = visibility;
	}

	private void method_1(object sender, RoutedEventArgs e)
	{
		method_2();
	}

	private void method_2()
	{
		if (dgSheetStock.SelectedIndex < 0 || dgSheetStock.SelectedItem == null)
		{
			return;
		}
		DialogResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("DELETE_SHEET_ARE_YOU_SURE"), FindResource("SheetStockHolding").ToString(), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (dialogResult != DialogResult.No && dialogResult != DialogResult.Cancel)
		{
			int num = dgSheetStock.SelectedIndex;
			string path = ApplicationExtensions.SheetStockHoldingDirectory();
			File.Delete(Path.Combine(path, Path.GetFileName(sheetStockDetails_0.SheetFilePath)));
			File.Delete(Path.Combine(path, sheetStockDetails_0.Code + ".SSH".ToLower()));
			observableCollection_0.Remove(dgSheetStock.SelectedItem as SheetStockDetails);
			if (num > observableCollection_0.Count - 1)
			{
				num--;
			}
			dgSheetStock.SelectedIndex = num;
		}
	}

	private void dgSheetStock_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (dgSheetStock.SelectedItem == null)
		{
			if (imgPreviewCanvas != null)
			{
				imgPreviewCanvas.ClearPreview();
			}
		}
		else
		{
			sheetStockDetails_0 = dgSheetStock.SelectedItem as SheetStockDetails;
			method_3();
		}
	}

	private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		switch (e.Key)
		{
		case Key.Return:
			e.Handled = true;
			break;
		case Key.Delete:
			method_2();
			break;
		case Key.Up:
			if (dgSheetStock.SelectedIndex > 0)
			{
				dgSheetStock.SelectedIndex--;
				dgSheetStock.ScrollIntoView(dgSheetStock.SelectedItem);
			}
			break;
		case Key.Down:
			if (dgSheetStock.SelectedIndex < dgSheetStock.Items.Count - 1)
			{
				dgSheetStock.SelectedIndex++;
				dgSheetStock.ScrollIntoView(dgSheetStock.SelectedItem);
			}
			break;
		}
		e.Handled = true;
	}

	private void btnImport_Click(object sender, RoutedEventArgs e)
	{
		method_4();
	}

	private void btnExport_Click(object sender, RoutedEventArgs e)
	{
		method_5();
	}

	private void method_3()
	{
		try
		{
			if (!PreviewSheet)
			{
				return;
			}
			using (new OverrideCursor(CursorHelper.GetCursor(CommonEnums.CursorType.HourGlass)))
			{
				string text = Path.Combine(ApplicationExtensions.SheetStockHoldingDirectory(), Path.GetFileName(sheetStockDetails_0.SheetFilePath));
				if (SheetHelper.LoadSheet(text, out var sheetInfo_))
				{
					if (sheetInfo_.ToolPath != null && wpfcamCanvas_0 != null)
					{
						sheetInfo_.ToolPath.ParentCamCanvas = wpfcamCanvas_0;
					}
					imgPreviewCanvas.SetPreview(sheetInfo_);
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	private static List<SheetStockDetails> smethod_0()
	{
		string path = ApplicationExtensions.SheetStockHoldingDirectory();
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		List<FileInfo> list = (from fileInfo_0 in directoryInfo.GetFiles(string.Format("*{0}", ".SSH".ToLower()))
			orderby fileInfo_0.LastWriteTime
			select fileInfo_0).ToList();
		List<SheetStockDetails> list2 = new List<SheetStockDetails>();
		foreach (FileInfo item in list)
		{
			if (File.Exists(item.FullName))
			{
				SheetStockDetails sheetStockDetails = smethod_1(item.FullName);
				if (sheetStockDetails != null)
				{
					list2.Add(sheetStockDetails);
				}
			}
		}
		return list2;
	}

	private static SheetStockDetails smethod_1(string string_1)
	{
		return SerializationHelper.ProtoDeserialize<SheetStockDetails>(string_1);
	}

	private void method_4()
	{
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog_0 = new Microsoft.Win32.OpenFileDialog
			{
				Multiselect = false,
				Filter = "Zip Archive (*.zip)|*.zip"
			};
			if (!openFileDialog_0.ShowDialog().Value)
			{
				return;
			}
			method_10(bool_1: false);
			string string_0 = FindResource("Import").ToString();
			string string_1 = FindResource("ImportInProgress").ToString();
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(openFileDialog_0.FileName);
			string string_2 = ApplicationExtensions.GetTempSheetStocksDirectoryPath(fileNameWithoutExtension);
			NestingTaskContext.Dispose(nestingTaskContext_0);
			nestingTaskContext_0 = new NestingTaskContext(TaskScheduler.FromCurrentSynchronizationContext());
			nestingTaskContext_0.NestingProgressChanged += method_11;
			nestingTaskContext_0.NestingCompleted += (NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0) =>
			{
				Dispatcher.EnsureUIThread(() =>
				{
					Directory.Delete(string_2, recursive: true);
					method_9();
					Common.ShowMessage(_ParentWindow, FindResource("SheetStocksImported").ToString(), string_0, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					method_0();
					method_10(bool_1: true);
				});
			};
			nestingTaskContext_0.NestingCancelled += method_12;
			nestingTaskContext_0.NestingErrorOccured += method_13;
			busyIndicator.IsBusy = true;
			nestingTaskContext_0.ReportProgress(0.0, null, null);
			nestingTaskContext_0.StartNestingTask(() =>
			{
				Dispatcher.EnsureUIThread(() =>
				{
					busyIndicator.MessageTitle = string_1;
				});
				if (Directory.Exists(string_2))
				{
					Directory.Delete(string_2, recursive: true);
				}
				using (ZipFile zipFile = new ZipFile(openFileDialog_0.FileName))
				{
					zipFile.ExtractAll(string_2, ExtractExistingFileAction.OverwriteSilently);
				}
				Dispatcher.EnsureUIThread(() =>
				{
					busyIndicator.IsIndeterminate = false;
				});
				method_6(string_2);
			});
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_5()
	{
		string string_0 = FindResource("Export").ToString();
		string path = ApplicationExtensions.SheetStockHoldingDirectory();
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		List<FileInfo> list_0 = directoryInfo.GetFiles().ToList();
		if (list_0.IsNullOrEmpty())
		{
			Common.ShowMessage(_ParentWindow, FindResource("NoSheetStocksFound").ToString(), string_0, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		Microsoft.Win32.SaveFileDialog saveFileDialog_0 = new Microsoft.Win32.SaveFileDialog
		{
			DefaultExt = ".zip",
			FileName = string.Format("SheetStockHolding_{0}.zip", DateTime.Now.ToString("ddMMyyy_HHmmss")),
			Filter = "Zip Archive (*.zip)|*.zip"
		};
		if (!saveFileDialog_0.ShowDialog().Value)
		{
			return;
		}
		method_10(bool_1: false);
		NestingTaskContext.Dispose(nestingTaskContext_0);
		nestingTaskContext_0 = new NestingTaskContext(TaskScheduler.FromCurrentSynchronizationContext());
		nestingTaskContext_0.NestingProgressChanged += method_11;
		nestingTaskContext_0.NestingCompleted += (NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0) =>
		{
			Dispatcher.EnsureUIThread(() =>
			{
				method_9();
				method_10(bool_1: true);
				Common.ShowMessage(_ParentWindow, FindResource("SheetStocksExported").ToString(), string_0, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			});
		};
		nestingTaskContext_0.NestingCancelled += method_12;
		nestingTaskContext_0.NestingErrorOccured += method_13;
		busyIndicator.IsBusy = true;
		busyIndicator.IsIndeterminate = false;
		int int_0 = 0;
		int int_1 = list_0.Count;
		string string_1 = FindResource("ExportInProgress").ToString();
		nestingTaskContext_0.ReportProgress(0.0, null, null);
		nestingTaskContext_0.StartNestingTask(() =>
		{
			using ZipFile zipFile = new ZipFile();
			foreach (FileInfo item in list_0)
			{
				IsCancellationRequested(nestingTaskContext_0);
				nestingTaskContext_0.ReportProgress((int_0 + 1) * 100 / int_1, Path.GetFileName(item.FullName), string_1);
				zipFile.AddFile(item.FullName, string.Empty);
				int_0++;
			}
			Dispatcher.EnsureUIThread(() =>
			{
				busyIndicator.ProgressPercentage = 0.0;
				busyIndicator.IsIndeterminate = true;
				busyIndicator.ProgressMessageContent = string.Empty;
			});
			zipFile.Save(saveFileDialog_0.FileName);
		});
	}

	private void method_6(string string_1)
	{
		string text = ApplicationExtensions.SheetStockHoldingDirectory();
		DirectoryInfo directoryInfo = new DirectoryInfo(string_1);
		List<FileInfo> list = directoryInfo.GetFiles(string.Format("*{0}", ".SSH".ToLower())).ToList();
		int num = 0;
		int count = list.Count;
		foreach (FileInfo item in list)
		{
			SheetStockDetails sheetStockDetails = smethod_1(item.FullName);
			if (sheetStockDetails == null)
			{
				num++;
				continue;
			}
			string text2 = Path.GetFileName(item.FullName);
			IsCancellationRequested(nestingTaskContext_0);
			nestingTaskContext_0.ReportProgress((num + 1) * 100 / count, text2, string.Empty);
			string text3 = Path.GetFileName(sheetStockDetails.SheetFilePath);
			string text4 = Path.Combine(string_1, text3);
			if (!File.Exists(text4))
			{
				num++;
				continue;
			}
			if (File.Exists(Path.Combine(text, text3)))
			{
				text3 = method_7(text3, text);
			}
			string destFileName = Path.Combine(text, text3);
			File.Copy(text4, destFileName);
			if (File.Exists(Path.Combine(text, text2)))
			{
				text2 = method_7(text2, text);
				sheetStockDetails.Code = Path.GetFileNameWithoutExtension(text2);
			}
			sheetStockDetails.SheetFilePath = text3;
			string text5 = Path.Combine(text, text2);
			SerializationHelper.ProtoSerialize(sheetStockDetails, text5);
			num++;
		}
	}

	private string method_7(string string_1, string string_2)
	{
		int num = 1;
		string extension = Path.GetExtension(string_1);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_1);
		string text = method_8(1, fileNameWithoutExtension, extension);
		while (File.Exists(Path.Combine(string_2, text)))
		{
			num++;
			text = method_8(num, fileNameWithoutExtension, extension);
		}
		return text;
	}

	private string method_8(int int_0, string string_1, string string_2)
	{
		return Path.ChangeExtension(string_1 + "-" + int_0, string_2);
	}

	private void method_9()
	{
		busyIndicator.IsBusy = false;
		busyIndicator.ProgressPercentage = 0.0;
		busyIndicator.IsIndeterminate = true;
		busyIndicator.ProgressMessageTitle = string_0;
		busyIndicator.ProgressMessageContent = string.Empty;
	}

	private void method_10(bool bool_1)
	{
		btnImport.IsEnabled = bool_1;
		btnExport.IsEnabled = bool_1;
	}

	private void method_11(double double_0, string string_1, string string_2)
	{
		busyIndicator.ProgressPercentage = double_0;
		if (!string.IsNullOrEmpty(string_1))
		{
			busyIndicator.ProgressMessageContent = string_1;
		}
		if (!string.IsNullOrEmpty(string_2))
		{
			busyIndicator.ProgressMessageTitle = string_2;
		}
	}

	private void method_12()
	{
		Dispatcher.EnsureUIThread(() =>
		{
			busyIndicator.IsBusy = false;
			method_10(bool_1: true);
		});
		Dispatcher.BeginInvoke((Action)(() =>
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("OperationCancelled"));
		}));
	}

	private void method_13(Exception exception_0)
	{
		Dispatcher.EnsureUIThread(() =>
		{
			busyIndicator.IsBusy = false;
			method_10(bool_1: true);
		});
		Dispatcher.BeginInvoke((Action)(() =>
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("OperationCancelled"));
		}));
		if (exception_0 != null)
		{
			ExceptionHelper.LogError(exception_0);
		}
	}

	protected void IsCancellationRequested(NestingTaskContext nestingTaskContext_1)
	{
		if (nestingTaskContext_1 != null && nestingTaskContext_1.CancellationToken.IsCancellationRequested && nestingTaskContext_1.NestingTask.Status != TaskStatus.Canceled)
		{
			nestingTaskContext_1.CancellationToken.ThrowIfCancellationRequested();
		}
	}

	public void Dispose()
	{
		NestingTaskContext.Dispose(nestingTaskContext_0);
		if (busyIndicator != null)
		{
			busyIndicator.Dispose();
			busyIndicator = null;
		}
		if (imgPreviewCanvas != null)
		{
			imgPreviewCanvas.Dispose();
			imgPreviewCanvas = null;
		}
		if (dgSheetStock != null)
		{
			dgSheetStock.SelectionChanged -= dgSheetStock_SelectionChanged;
			dgSheetStock.ItemsSource = null;
			dgSheetStock = null;
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_14(Type type_0, string string_1)
	{
		return Delegate.CreateDelegate(type_0, this, string_1);
	}

	[CompilerGenerated]
	private void method_15()
	{
		Dispatcher.EnsureUIThreadSync(() =>
		{
			busyIndicator.DisplayAfter = TimeSpan.Zero;
			busyIndicator.IsBusy = true;
		});
		List<SheetStockDetails> list = smethod_0();
		list.ForEach((SheetStockDetails sheetStockDetails_1) =>
		{
			observableCollection_0.Add(sheetStockDetails_1);
		});
		Dispatcher.EnsureUIThread(() =>
		{
			dgSheetStock.ItemsSource = observableCollection_0;
		});
		Dispatcher.EnsureUIThreadSync(() =>
		{
			busyIndicator.IsBusy = false;
		});
	}

	[CompilerGenerated]
	private void method_16()
	{
		busyIndicator.DisplayAfter = TimeSpan.Zero;
		busyIndicator.IsBusy = true;
	}

	[CompilerGenerated]
	private void method_17(SheetStockDetails sheetStockDetails_1)
	{
		observableCollection_0.Add(sheetStockDetails_1);
	}

	[CompilerGenerated]
	private void method_18()
	{
		dgSheetStock.ItemsSource = observableCollection_0;
	}

	[CompilerGenerated]
	private void method_19()
	{
		busyIndicator.IsBusy = false;
	}

	[CompilerGenerated]
	private static DateTime smethod_2(FileInfo fileInfo_0)
	{
		return fileInfo_0.LastWriteTime;
	}

	[CompilerGenerated]
	private void method_20()
	{
		busyIndicator.IsBusy = false;
		method_10(bool_1: true);
	}

	[CompilerGenerated]
	private static void smethod_3()
	{
		Common.ShowMessage(CommonFunction.GetUIMessage("OperationCancelled"));
	}

	[CompilerGenerated]
	private void method_21()
	{
		busyIndicator.IsBusy = false;
		method_10(bool_1: true);
	}

	[CompilerGenerated]
	private static void smethod_4()
	{
		Common.ShowMessage(CommonFunction.GetUIMessage("OperationCancelled"));
	}
}
