using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Forms;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;

namespace SteelsCAM.CadCam.Command;

public class SaveFileCommandV7 : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class1140
	{
		public int int_0;

		public bool method_0(string string_0)
		{
			return string_0.Length == int_0;
		}
	}

	private OverrideCursor overrideCursor_0;

	private string string_0 = "";

	private int int_0;

	public bool WorkspaceOnly { get; set; }

	public bool WorkspaceSaved { get; private set; }

	public Func<string, bool> SaveNesting { get; set; }

	[CompilerGenerated]
	private CommonEnums.eApplicationMode eApplicationMode_0;

	[CompilerGenerated]
	private static Func<FileInfo, string> func_0;

	[CompilerGenerated]
	private static Func<FileInfo, bool> func_1;

	[CompilerGenerated]
	private static Func<FileInfo, string> func_2;

	[CompilerGenerated]
	private static Func<string, string> func_3;

	public CommonEnums.eApplicationMode ApplicationMode
	{
		[CompilerGenerated]
		get
		{
			return eApplicationMode_0;
		}
		[CompilerGenerated]
		set
		{
			eApplicationMode_0 = value;
		}
	}

	public override void Execute()
	{
		WorkspaceSaved = false;
		if (CurrentCanvas is WPFCamCanvas)
		{
			method_0(CurrentCanvas as WPFCamCanvas);
		}
	}

	public SaveFileCommandV7(CommonEnums.eApplicationMode eApplicationMode_1)
	{
		ApplicationMode = eApplicationMode_1;
	}

	private void method_0(WPFCamCanvas wpfcamCanvas_0)
	{
		if (wpfcamCanvas_0.SelectedPanel == null)
		{
			return;
		}
		string initialDirectory = wpfcamCanvas_0.ConfigurationSettings.ExportDirectoryPath;
		if (ApplicationMode == CommonEnums.eApplicationMode.CAD)
		{
			initialDirectory = wpfcamCanvas_0.ConfigurationSettings.OpenFileDialogFolderPath;
		}
		else if (ApplicationMode == CommonEnums.eApplicationMode.CAM)
		{
			initialDirectory = wpfcamCanvas_0.ConfigurationSettings.ExportDirectoryPath;
		}
		string path = "";
		bool exportEssiOnly = false;
		string text = "";
		if (wpfcamCanvas_0.MultiSheetFileNames.Count <= 1)
		{
			wpfcamCanvas_0.SaveShapesToMultiSheetDirectory();
		}
		int sheetCount = wpfcamCanvas_0.MultiSheetFileNames.Count;
		SheetInfo sheetInfo = sheetCount == 0 ? null : SheetHelper.LoadSheet(wpfcamCanvas_0.MultiSheetFileNames[0]);
		if (sheetInfo?.ToolPath != null && sheetInfo.ToolPath.ParentCamCanvas == null)
		{
			sheetInfo.ToolPath.ParentCamCanvas = wpfcamCanvas_0;
		}
		bool blankSheet = sheetCount == 1 && !wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Any()
			&& wpfcamCanvas_0.DataModel.DimensionLayer?.Objects.Any() != true
			&& wpfcamCanvas_0.RemnantShape == null && wpfcamCanvas_0.RemnantShapes.IsNullOrEmpty();
		List<CommonEnums.FileExtension> formats = WorkspaceOnly
			? GetSaveFormats(hasToolPath: false, blankSheet: true)
			: GetSaveFormats(wpfcamCanvas_0.ToolPath.Count > 1, blankSheet);
		SaveFileDialogWithPreview saveFileDialogWithPreview = new SaveFileDialogWithPreview(ApplicationMode, formats.ToArray());
		saveFileDialogWithPreview.FileName = "";
		saveFileDialogWithPreview.InitialDirectory = initialDirectory;
		using (SaveFileDialogWithPreview saveFileDialogWithPreview2 = saveFileDialogWithPreview)
		{
			if (CurrentCanvas.ConfigurationSettings.PdfExportSettings.IsAddNumberCounterForFileName)
			{
				saveFileDialogWithPreview2.IsExecuteDefaultConfirmSave = false;
				saveFileDialogWithPreview2.FuncCustomConfirmSave = method_1;
			}
			saveFileDialogWithPreview2.SetStockDestination(ApplicationExtensions.SheetStockHoldingDirectory(), blankSheet);
			if (sheetInfo != null)
			{
				string unit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit == CommonEnums.eMeasurementUnit.MM ? "mm" : "in";
				saveFileDialogWithPreview2.SetOutputPreview(preview => preview.SetPreview(sheetInfo),
					$"{sheetInfo.SheetSize.Width:0.###} × {sheetInfo.SheetSize.Height:0.###} {unit}");
			}
			if (!saveFileDialogWithPreview2.ShowDialog().Value)
			{
				return;
			}
			path = saveFileDialogWithPreview2.GetFilePath();
			exportEssiOnly = saveFileDialogWithPreview2.ExportEssiOnly;
			text = Path.GetExtension(path).ToUpperInvariant();
			string_0 = Path.GetDirectoryName(path);
		}
		try
		{
			if (text == ".MPG" && ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
			{
				Configuration.GetConfiguration().SelectedEssiFileMethodType = EssiGenerationType.GetEssiGenerationType();
			}
			overrideCursor_0 = new OverrideCursor(wpfcamCanvas_0.GetHourGlassCursor());
			switch (text)
			{
			case ".DXF":
			{
				GenerateDXFCommandV7 generateDXFCommandV = new GenerateDXFCommandV7();
				generateDXFCommandV.IsQuickExport = true;
				generateDXFCommandV.ExportDirectory = Path.GetDirectoryName(path);
				generateDXFCommandV.ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path);
				generateDXFCommandV.SetFileNameUsingDialogMethod(method_7);
				generateDXFCommandV.ExistingCounter = int_0;
				wpfcamCanvas_0.SetCommand(generateDXFCommandV);
				wpfcamCanvas_0.CurrentCommand.Execute();
				break;
			}
			case ".MPG":
			{
				GenerateEssiCommandV7 generateEssiCommandV = new GenerateEssiCommandV7();
				generateEssiCommandV.IsQuickExport = false;
				generateEssiCommandV.ExportEssiOnly = exportEssiOnly;
				generateEssiCommandV.ExportDirectory = string_0;
				generateEssiCommandV.ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path);
				generateEssiCommandV.SetFileNameUsingDialogMethod(method_7);
				generateEssiCommandV.ExistingCounter = int_0;
				wpfcamCanvas_0.SetCommand(generateEssiCommandV);
				wpfcamCanvas_0.CurrentCommand.Execute();
				break;
			}
			case ".PDF":
			{
				GeneratePDFCommandV7 generatePDFCommandV2 = new GeneratePDFCommandV7(ApplicationMode);
				generatePDFCommandV2.Cursor = overrideCursor_0;
				generatePDFCommandV2.IsQuickExport = true;
				generatePDFCommandV2.ExportDirectory = Path.GetDirectoryName(path);
				generatePDFCommandV2.ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path);
				wpfcamCanvas_0.SetCommand(generatePDFCommandV2);
				wpfcamCanvas_0.CurrentCommand.Execute();
				break;
			}
			case ".XLSX":
			{
				GeneratePDFCommandV7 generatePDFCommandV = new GeneratePDFCommandV7(ApplicationMode, bool_5: true);
				generatePDFCommandV.IsQuickExport = true;
				generatePDFCommandV.ExportDirectory = Path.GetDirectoryName(path);
				generatePDFCommandV.ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path);
				wpfcamCanvas_0.SetCommand(generatePDFCommandV);
				wpfcamCanvas_0.CurrentCommand.Execute();
				break;
			}
			case ".CAM":
			case ".NC":
			{
				GenerateGCodeCommandV7 generateGCodeCommandV = new GenerateGCodeCommandV7();
				generateGCodeCommandV.IsQuickExport = true;
				generateGCodeCommandV.ExportDirectory = Path.GetDirectoryName(path);
				generateGCodeCommandV.ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path);
				generateGCodeCommandV.SetFileNameUsingDialogMethod(method_7);
				generateGCodeCommandV.ExistingCounter = int_0;
				generateGCodeCommandV.CurrentFileExtension = ((text == ".NC") ? ".NC".Substring(1) : ".CAM".Substring(1));
				wpfcamCanvas_0.SetCommand(generateGCodeCommandV);
				wpfcamCanvas_0.CurrentCommand.Execute();
				break;
			}
			case ".CCA":
			case ".NEST":
				WorkspaceSaved = SaveNesting?.Invoke(Path.GetFileNameWithoutExtension(path)) == true;
				if (!WorkspaceSaved)
				{
					return;
				}
				break;
			case ".LXD":
			{
				GenerateLXDCommand generateLXDCommand = new GenerateLXDCommand();
				generateLXDCommand.IsQuickExport = true;
				generateLXDCommand.ExportDirectory = Path.GetDirectoryName(path);
				generateLXDCommand.ExportFileNameOnly = FileManager.GetFileNameWithoutExtension(path);
				generateLXDCommand.SetFileNameUsingDialogMethod(method_7);
				generateLXDCommand.ExistingCounter = int_0;
				generateLXDCommand.CurrentFileExtension = text;
				wpfcamCanvas_0.SetCommand(generateLXDCommand);
				wpfcamCanvas_0.CurrentCommand.Execute();
				break;
			}
			}
			MostRecentlyUsedList.AddToRecentCategory(path);
			Configuration.Save(wpfcamCanvas_0.ConfigurationSettings);
			Configuration.ReadAndUpdateLastJobConfig();
		}
		catch (IOException ex)
		{
			Common.ShowMessageRemoveInFuture(ex.Message, "EXPORT_ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		catch (Exception ex2)
		{
			ExceptionHelper.LogError(ex2);
			Common.ShowMessageRemoveInFuture(ex2.Message, "EXPORT_ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
			if (overrideCursor_0 != null)
			{
				overrideCursor_0.Dispose();
			}
		}
	}

	private bool method_1(SaveFileDialogWithPreview saveFileDialogWithPreview_0)
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		string filePath = saveFileDialogWithPreview_0.GetFilePath();
		return method_2(saveFileDialogWithPreview_0, wPFCamCanvas.MultiSheetFileNames.Count, filePath, wPFCamCanvas.ConfigurationSettings.PdfExportSettings.SymbolBetweenFileNameAndNumber);
	}

	private bool method_2(SaveFileDialogWithPreview saveFileDialogWithPreview_0, int int_1, string string_1, string string_2)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_1);
		string extension = Path.GetExtension(string_1);
		string directoryName = Path.GetDirectoryName(string_1);
		bool flag = false;
		PdfExportSettings pdfExportSettings = CurrentCanvas.ConfigurationSettings.PdfExportSettings;
		int fileCounterV = pdfExportSettings.FileCounterV7;
		bool flag2 = int_1 > 1;
		string path = string.Empty;
		for (int i = fileCounterV; i <= fileCounterV + int_1; i++)
		{
			if (!flag2 || pdfExportSettings.IsExcludeFirstFileFromCounting)
			{
				path = Path.Combine(directoryName, $"{fileNameWithoutExtension}{extension}");
			}
			else
			{
				path = ((!Path.GetFileNameWithoutExtension(string_1).Equals(pdfExportSettings.FileCounterV7.ToString())) ? Path.Combine(directoryName, $"{fileNameWithoutExtension}{string_2}{i}{extension}") : Path.Combine(directoryName, $"{i}{extension}"));
			}
			if (pdfExportSettings.IsAddNumberCounterForFileName && pdfExportSettings.IsExcludeFirstFileFromCounting)
			{
				path = ((i != fileCounterV) ? Path.Combine(directoryName, $"{fileNameWithoutExtension}{string_2}{i - 1}{extension}") : Path.Combine(directoryName, $"{fileNameWithoutExtension}{extension}"));
			}
			if (File.Exists(path))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return true;
		}
		string fileName = Path.GetFileName(path);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(fileName + " " + saveFileDialogWithPreview_0.FindResource("FileAlreadyExists"));
		stringBuilder.AppendLine(saveFileDialogWithPreview_0.FindResource("DoYouWantToReplaceIt").ToString());
		DialogResult dialogResult = Common.ShowMessage(stringBuilder.ToString(), saveFileDialogWithPreview_0.FindResource("ConfirmSave").ToString(), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (dialogResult == DialogResult.Yes)
		{
			return true;
		}
		dialogResult = Common.ShowMessage(saveFileDialogWithPreview_0.FindResource("AddNumberCounterForFileName").ToString(), saveFileDialogWithPreview_0.FindResource("ConfirmSave").ToString(), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (dialogResult == DialogResult.No)
		{
			return false;
		}
		int_0 = method_3(string_1, string_2);
		return true;
	}

	private int method_3(string string_1, string string_2)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_1);
		string extension = Path.GetExtension(string_1);
		string directoryName = Path.GetDirectoryName(string_1);
		string text = (Regex.IsMatch(fileNameWithoutExtension, "^\\d+") ? $"{string_2}*" : $"{fileNameWithoutExtension}{string_2}*");
		bool flag = Regex.IsMatch(fileNameWithoutExtension, "^\\d+");
		DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
		IEnumerable<FileInfo> source = directoryInfo.EnumerateFiles(text + extension, SearchOption.TopDirectoryOnly).OrderByNaturalDescending((FileInfo fileInfo_0) => fileInfo_0.Name);
		if (flag)
		{
			source = source.Where((FileInfo fileInfo_0) => Regex.IsMatch(Path.GetFileName(fileInfo_0.Name), "^[0-9]+"));
		}
		IEnumerable<string> source2 = source.Select((FileInfo fileInfo_0) => fileInfo_0.FullName);
		IEnumerable<string> source3 = source2.Select(Path.GetFileNameWithoutExtension).Where(method_5);
		if (!source3.Any())
		{
			return -1;
		}
		int int_0 = source3.ElementAt(0).Length;
		IEnumerable<string> source4 = source3.Where((string text2) => text2.Length == int_0);
		string string_3 = source4.OrderBy((string result) => result).Last();
		return method_4(string_3, string_2);
	}

	private int method_4(string string_1, string string_2)
	{
		int result = -1;
		if (!string.IsNullOrEmpty(string_2))
		{
			string s = string_1.Split(string_2.ToArray()).Last();
			int.TryParse(s, out result);
			return result;
		}
		List<char> list = string_1.ToCharArray().ToList();
		string text = string.Empty;
		while (int.TryParse(list.Last().ToString(), out result))
		{
			text += list.Last();
			list.RemoveAt(list.Count - 1);
			if (!list.Any())
			{
				break;
			}
		}
		if (!text.IsNullOrEmpty())
		{
			text = Reverse(text);
			int.TryParse(text, out result);
		}
		return result;
	}

	public string Reverse(string string_1)
	{
		char[] array = string_1.ToCharArray();
		Array.Reverse(array);
		return new string(array);
	}

	private bool method_5(string string_1)
	{
		Regex regex = new Regex("(\\d+)$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
		Match match = regex.Match(string_1);
		return match.Success;
	}

	internal static List<CommonEnums.FileExtension> GetSaveFormats(bool hasToolPath, bool blankSheet)
	{
		if (blankSheet)
		{
			return new List<CommonEnums.FileExtension> { CommonEnums.FileExtension.CCA };
		}
		if (hasToolPath)
		{
			List<CommonEnums.FileExtension> list = new List<CommonEnums.FileExtension>();
			list.Add(CommonEnums.FileExtension.ESSI_PDF);
			list.Add(CommonEnums.FileExtension.ESSI);
			list.Add(CommonEnums.FileExtension.DXF);
			list.Add(CommonEnums.FileExtension.PDF);
			list.Add(CommonEnums.FileExtension.GCODE);
			list.Add(CommonEnums.FileExtension.EXCEL);
			list.Add(CommonEnums.FileExtension.CCA);
			list.Add(CommonEnums.FileExtension.NC);
			list.Add(CommonEnums.FileExtension.LXD);
			return list;
		}
		return new List<CommonEnums.FileExtension> { CommonEnums.FileExtension.CCA, CommonEnums.FileExtension.DXF };
	}

	private string method_7(WPFCamCanvas wpfcamCanvas_0, CommonEnums.FileExtension fileExtension_0, SheetInfo sheetInfo_0)
	{
		string initialDirectory = string_0;
		overrideCursor_0.Dispose();
		string result = string.Empty;
		SaveFileDialogWithPreview saveFileDialogWithPreview = new SaveFileDialogWithPreview(ApplicationMode, fileExtension_0);
		saveFileDialogWithPreview.FileName = "";
		saveFileDialogWithPreview.InitialDirectory = initialDirectory;
		using (SaveFileDialogWithPreview saveFileDialogWithPreview2 = saveFileDialogWithPreview)
		{
			saveFileDialogWithPreview2.cmbFileTypes.IsEnabled = false;
			if (sheetInfo_0 == null)
			{
				saveFileDialogWithPreview2.SetOutputPreview(preview =>
					preview.SetStaticPreview(wpfcamCanvas_0, wpfcamCanvas_0.CanvasRect.Size));
			}
			else
			{
				saveFileDialogWithPreview2.SetOutputPreview(preview => preview.SetPreview(sheetInfo_0));
			}
			bool? flag = saveFileDialogWithPreview2.ShowDialog();
			if (flag.HasValue && flag.Value)
			{
				string filePath = saveFileDialogWithPreview2.GetFilePath();
				string_0 = Path.GetDirectoryName(filePath);
				result = filePath;
			}
		}
		overrideCursor_0 = new OverrideCursor(wpfcamCanvas_0.GetHourGlassCursor());
		return result;
	}

	[CompilerGenerated]
	private static string smethod_0(FileInfo fileInfo_0)
	{
		return fileInfo_0.Name;
	}

	[CompilerGenerated]
	private static bool smethod_1(FileInfo fileInfo_0)
	{
		return Regex.IsMatch(Path.GetFileName(fileInfo_0.Name), "^[0-9]+");
	}

	[CompilerGenerated]
	private static string smethod_2(FileInfo fileInfo_0)
	{
		return fileInfo_0.FullName;
	}

	[CompilerGenerated]
	private static string smethod_3(string string_1)
	{
		return string_1;
	}
}
