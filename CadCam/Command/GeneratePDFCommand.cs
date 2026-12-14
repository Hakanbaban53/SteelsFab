using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Forms;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command;

public class GeneratePDFCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2067
	{
		public string string_0;

		public Configuration configuration_0;

		public string[] string_1;

		public GeneratePDFCommand generatePDFCommand_0;

		public string directory;

		public void method_0(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0)
		{
			string text = Path.Combine(directory, $"{string_0}.mpg");
			if (bool_0)
			{
				wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
				wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
				wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
				generatePDFCommand_0.camCanvas.RebuildCanvasGeometry();
				text = Path.Combine(directory, $"{string_0}{int_0 + 1}.mpg");
			}
			if (configuration_0.RoundESSI)
			{
				generatePDFCommand_0.method_3(text);
			}
			else
			{
				generatePDFCommand_0.method_4(text);
			}
			string_1[int_0] = text;
		}

		public void method_1(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0)
		{
			wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
			wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
			wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
			generatePDFCommand_0.camCanvas.RebuildCanvasGeometry();
			string text = Path.Combine(directory, $"{string_0}{int_0 + 1}.mpg");
			if (configuration_0.RoundESSI)
			{
				generatePDFCommand_0.method_3(text);
			}
			else
			{
				generatePDFCommand_0.method_4(text);
			}
			string_1[int_0] = text;
		}
	}

	private WPFCamCanvas camCanvas;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private bool bool_4;

	[CompilerGenerated]
	private static Func<IPartInfo, bool> func_0;

	public string ExportDirectory
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public string ExportFileNameOnly
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public bool IsQuickExport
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

	private bool ExportToExcel
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	public override void Execute()
	{
		if (CanExecute())
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			CurrentCanvas.DisableMouseMove();
			camCanvas = (WPFCamCanvas)CurrentCanvas;
			if (camCanvas.ToolPath.Count < 2)
			{
				Window parentWindow = WPFCommon.GetParentWindow(CurrentCanvas);
				Common.ShowMessage(parentWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"), CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (ExportHelper.IsValidToExport(camCanvas))
			{
				method_1();
				CurrentCanvas.EnableMouseMove();
			}
		}
	}

	public GeneratePDFCommand()
	{
	}

	public GeneratePDFCommand(bool bool_5)
	{
		ExportToExcel = bool_5;
	}

	private void method_0()
	{
		Configuration configuration = Configuration.GetConfiguration();
		PdfExportSettings pdfExportSettings = configuration.PdfExportSettings;
		FrmPdfExportSettingsDialog frmPdfExportSettingsDialog = new FrmPdfExportSettingsDialog(camCanvas.GetCurrentCamShapes(), camCanvas.DataModel.InformerDrawingObjects, camCanvas.ToolPath, camCanvas.RemnantShape, new SizeF(camCanvas.Width, camCanvas.Height), camCanvas.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is SinglePartInfo).ToList(), pdfExportSettings);
		if (frmPdfExportSettingsDialog.ShowDialog() != true)
		{
			return;
		}
		pdfExportSettings = (configuration.PdfExportSettings = frmPdfExportSettingsDialog.viewModel.PdfExportSettings);
		Configuration.Save(configuration);
		camCanvas.NewDrawingObject = null;
		camCanvas.MCommandHelper.HandleCancelMove();
		string text = string.Empty;
		if (frmPdfExportSettingsDialog.viewModel.ExportToExcel)
		{
			text = Path.Combine(ExportDirectory, ExportFileNameOnly + ".xlsx");
		}
		else if (!IsQuickExport)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files .pdf|*.PDF";
			using SaveFileDialog saveFileDialog2 = saveFileDialog;
			if (saveFileDialog2.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			text = saveFileDialog2.FileName;
		}
		else
		{
			text = Path.Combine(ExportDirectory, ExportFileNameOnly + ".PDF");
		}
		Path.GetDirectoryName(text);
		List<string> list = new List<string>();
		for (int num = 0; num < camCanvas.MultiSheetFileNames.Count; num++)
		{
			list.Add(text);
		}
		List<string> list_ = list;
		camCanvas.DataModel.RemoveSelectedObjects();
		camCanvas.SetFitToScreen();
		string name = camCanvas.SelectedPanel.Name;
		bool flag = ReportHelper.CreateSheetReport(name, text, camCanvas, list_, pdfExportSettings, configuration.ExcelExportSettings, frmPdfExportSettingsDialog.viewModel.ExportToExcel);
		Window parentWindow = WPFCommon.GetParentWindow(CurrentCanvas);
		if (flag)
		{
			Common.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			Common.ShowMessage(parentWindow, CommonFunction.GetUIMessage("OPERATION_FAILED"), string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void method_1()
	{
		Configuration configuration = Configuration.GetConfiguration();
		PdfExportSettings pdfExportSettings = configuration.PdfExportSettings;
		_ = pdfExportSettings.FileNamePrefix;
		_ = pdfExportSettings.FileCounter;
		string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration, CommonEnums.FileExtension.PDF);
		bool flag = fileNameSuggestion.ToUpper().Equals(ExportFileNameOnly.Trim().ToUpper());
		camCanvas.NewDrawingObject = null;
		camCanvas.MCommandHelper.HandleCancelMove();
		string text = string.Empty;
		if (ExportToExcel)
		{
			text = Path.Combine(ExportDirectory, ExportFileNameOnly + ".xlsx");
		}
		else if (!IsQuickExport)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files .pdf|*.PDF";
			using SaveFileDialog saveFileDialog2 = saveFileDialog;
			if (saveFileDialog2.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			text = saveFileDialog2.FileName;
		}
		else
		{
			text = Path.Combine(ExportDirectory, ExportFileNameOnly + ".PDF");
		}
		Path.GetDirectoryName(text);
		List<string> list = new List<string>();
		for (int i = 0; i < camCanvas.MultiSheetFileNames.Count; i++)
		{
			list.Add(text);
		}
		List<string> list_ = list;
		camCanvas.DataModel.RemoveSelectedObjects();
		camCanvas.SetFitToScreen();
		string name = camCanvas.SelectedPanel.Name;
		bool flag2 = ReportHelper.CreateSheetReport(name, text, camCanvas, list_, pdfExportSettings, configuration.ExcelExportSettings, ExportToExcel);
		Window parentWindow = WPFCommon.GetParentWindow(CurrentCanvas);
		if (flag2)
		{
			if (flag)
			{
				configuration.PdfExportSettings.FileCounter++;
			}
			Configuration.Save(configuration);
			Common.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			Common.ShowMessage(parentWindow, CommonFunction.GetUIMessage("OPERATION_FAILED"), string.Empty, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private List<string> method_2(string string_2, string string_3)
	{
		string string_4 = Path.GetFileNameWithoutExtension(string_3);
		Configuration configuration_0 = Configuration.GetConfiguration();
		camCanvas.SaveShapesToMultiSheetDirectory();
		string[] string_5 = new string[camCanvas.MultiSheetFileNames.Count];
		SheetHelper.ExecuteOnSheets(camCanvas, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0) =>
		{
			string text = Path.Combine(string_2, $"{string_4}.mpg");
			if (bool_0)
			{
				wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
				wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
				wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
				camCanvas.RebuildCanvasGeometry();
				text = Path.Combine(string_2, $"{string_4}{int_0 + 1}.mpg");
			}
			if (configuration_0.RoundESSI)
			{
				method_3(text);
			}
			else
			{
				method_4(text);
			}
			string_5[int_0] = text;
		}, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0) =>
		{
			wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
			wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
			wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
			camCanvas.RebuildCanvasGeometry();
			string text = Path.Combine(string_2, $"{string_4}{int_0 + 1}.mpg");
			if (configuration_0.RoundESSI)
			{
				method_3(text);
			}
			else
			{
				method_4(text);
			}
			string_5[int_0] = text;
		}, bool_0: true);
		return string_5.ToList();
	}

	private void method_3(string string_2)
	{
		GenerateESSICommand generateESSICommand = new GenerateESSICommand();
		generateESSICommand.CurrentCanvas = camCanvas;
		generateESSICommand.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(string_2);
	}

	private void method_4(string string_2)
	{
		GenerateESSICommand generateESSICommand = new GenerateESSICommand();
		generateESSICommand.CurrentCanvas = camCanvas;
		generateESSICommand.GenerateEssiCodeAsPerV6OrV7(string_2);
	}

	[CompilerGenerated]
	private static bool smethod_0(IPartInfo ipartInfo_0)
	{
		return ipartInfo_0 is SinglePartInfo;
	}
}
