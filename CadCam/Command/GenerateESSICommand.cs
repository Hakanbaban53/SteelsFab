using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
#if WINDOWS
using System.Windows;
#else
using Avalonia;
#endif
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.Data;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class GenerateESSICommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2055
	{
		public Configuration configuration_0;

		public string string_0;

		public int int_0;

		public bool bool_0;

		public string[] string_1;

		public GenerateESSICommand generateESSICommand_0;

		public string directory;

		public string string_2;

		public void method_0(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_1, bool bool_1)
		{
			wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
			wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
			wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
			generateESSICommand_0.camCanvas.RebuildCanvasGeometry();
			string text = Path.Combine(directory, $"{string_2}.mpg");
			if (bool_0)
			{
				int_0++;
				text = Path.Combine(directory, $"{string_0}{int_0}.mpg".Trim()).Trim();
			}
			else if (bool_1)
			{
				string arg = (int_1 + 1).ToString();
				text = Path.Combine(directory, $"{string_2}-{arg}.mpg");
			}
			else
			{
				text = Path.Combine(directory, $"{string_2}.mpg");
			}
			if (configuration_0.RoundESSI)
			{
				generateESSICommand_0.method_4(text);
			}
			else
			{
				generateESSICommand_0.method_5(text);
			}
			string_1[int_1] = text;
		}
	}

	private WPFCamCanvas camCanvas;

	private static string string_0 = string.Empty;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private string string_2;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private bool bool_4;

	public string ExportDirectory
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

	public string ExportFileNameOnly
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = value;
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

	public bool ExportEssiOnly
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
		if (!CanExecute())
		{
			return;
		}
		CurrentCanvas.SetCommand(new NoneCommand());
		CurrentCanvas.DisableMouseMove();
		camCanvas = (WPFCamCanvas)CurrentCanvas;
		if (camCanvas.ToolPath.Count < 2)
		{
			Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
			DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"), CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
		}
		else
		{
			if (!ExportHelper.IsValidToExport(camCanvas))
			{
				return;
			}
			if (!camCanvas.FileName.Equals(camCanvas.GetUIMessage("DEFAULT_FILE_NAME")))
			{
				string text = Path.GetExtension(camCanvas.FileName).ToUpperInvariant();
				if (text == camCanvas.GetUIMessage("ESSI_FILE_EXT"))
				{
					method_3();
				}
			}
			else if (ExportEssiOnly)
			{
				method_1();
			}
			else
			{
				method_0();
			}
			CurrentCanvas.EnableMouseMove();
		}
	}

	private void method_0()
	{
		camCanvas.NewDrawingObject = null;
		camCanvas.MCommandHelper.HandleCancelMove();
		Configuration configuration = Configuration.GetConfiguration();
		string fileNamePrefix = configuration.PdfExportSettings.FileNamePrefix;
		int fileCounter = configuration.PdfExportSettings.FileCounter;
		string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration, CommonEnums.FileExtension.ESSI);
		bool flag = fileNameSuggestion.ToUpper().Equals(ExportFileNameOnly.Trim().ToUpper());
		string exportDirectory = ExportDirectory;
		string exportFileNameOnly = ExportFileNameOnly;
		StockHelper.UpdateSheetStock(camCanvas, bool_0: false);
		List<string> list = method_2(exportDirectory, exportFileNameOnly);
		camCanvas.DataModel.RemoveSelectedObjects();
		camCanvas.SetFitToScreen();
		string name = camCanvas.SelectedPanel.Name;
		string string_ = Path.Combine(exportDirectory, FileManager.GetFileNameWithoutExtension(exportFileNameOnly) + ".pdf");
		if (flag)
		{
			fileCounter++;
			string_ = Path.Combine(exportDirectory, $"{fileNamePrefix}{fileCounter}.pdf".Trim()).Trim();
		}
		else if (list.Count > 1)
		{
			string_ = Path.Combine(exportDirectory, FileManager.GetFileNameWithoutExtension(exportFileNameOnly) + "-1.pdf");
		}
		bool reportSaved = ReportHelper.CreateSheetReport(name, string_, camCanvas, list, configuration.PdfExportSettings, configuration.ExcelExportSettings);
		Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
		DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage(reportSaved ? "FILES_SAVED" : "MPG_SAVED_PDF_FAILED"),
			string.Empty, MessageBoxButtons.Ok, reportSaved ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
	}

	private void method_1()
	{
		camCanvas.NewDrawingObject = null;
		camCanvas.MCommandHelper.HandleCancelMove();
		Configuration.GetConfiguration();
		string exportDirectory = ExportDirectory;
		string exportFileNameOnly = ExportFileNameOnly;
		StockHelper.UpdateSheetStock(camCanvas, bool_0: false);
		method_2(exportDirectory, exportFileNameOnly);
		Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
		DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
	}

	private List<string> method_2(string string_3, string string_4)
	{
		Configuration configuration_0 = Configuration.GetConfiguration();
		camCanvas.SaveShapesToMultiSheetDirectory();
		configuration_0.RoundESSI = false;
		string string_5 = configuration_0.PdfExportSettings.FileNamePrefix;
		int int_0 = configuration_0.PdfExportSettings.FileCounter;
		string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration_0, CommonEnums.FileExtension.ESSI);
		bool bool_0 = fileNameSuggestion.ToUpper().Equals(string_4.Trim().ToUpper());
		string[] string_6 = new string[camCanvas.MultiSheetFileNames.Count];
		SheetHelper.ExecuteOnSheetsInSquence(camCanvas, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int num, bool flag) =>
		{
			wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
			wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
			wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
			camCanvas.RebuildCanvasGeometry();
			string text = Path.Combine(string_3, $"{string_4}.mpg");
			if (bool_0)
			{
				int_0++;
				text = Path.Combine(string_3, $"{string_5}{int_0}.mpg".Trim()).Trim();
			}
			else if (flag)
			{
				string arg = (num + 1).ToString();
				text = Path.Combine(string_3, $"{string_4}-{arg}.mpg");
			}
			else
			{
				text = Path.Combine(string_3, $"{string_4}.mpg");
			}
			if (configuration_0.RoundESSI)
			{
				method_4(text);
			}
			else
			{
				method_5(text);
			}
			string_6[num] = text;
		}, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int num) =>
		{
			wpfcamCanvas_0.ClearAll();
			wpfcamCanvas_0.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
			wpfcamCanvas_0.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
			wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
			wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
			wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
			camCanvas.RebuildCanvasGeometry();
		}, bool_0: true);
		if (bool_0 && configuration_0.PdfExportSettings.FileCounter == int_0)
		{
			configuration_0.PdfExportSettings.FileCounter++;
		}
		else
		{
			configuration_0.PdfExportSettings.FileCounter = int_0;
		}
		Configuration.Save(configuration_0);
		Configuration.ReadAndUpdateLastJobConfig();
		return string_6.ToList();
	}

	private void method_3()
	{
		Configuration configuration = Configuration.GetConfiguration();
		string exportDirectory = ExportDirectory;
		string exportFileNameOnly = ExportFileNameOnly;
		string string_ = Path.Combine(exportDirectory, exportFileNameOnly);
		if (configuration.RoundESSI)
		{
			method_4(string_);
		}
		else
		{
			method_5(string_);
		}
		Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
		DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
	}

	private void method_4(string string_3)
	{
		GenerateESSICommand generateESSICommand = new GenerateESSICommand();
		generateESSICommand.CurrentCanvas = camCanvas;
		generateESSICommand.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(string_3);
	}

	private void method_5(string string_3)
	{
		GenerateESSICommand generateESSICommand = new GenerateESSICommand();
		generateESSICommand.CurrentCanvas = camCanvas;
		generateESSICommand.GenerateEssiCodeAsPerV6OrV7(string_3);
	}

	public void GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(string string_3)
	{
		if (camCanvas == null)
		{
			camCanvas = (WPFCamCanvas)CurrentCanvas;
		}
		if (camCanvas.ToolPath.Count <= 0 || camCanvas.CurrentSheetReplicateCount == 0)
		{
			return;
		}
		Configuration configuration = Configuration.GetConfiguration();
		StringBuilder stringBuilder = new StringBuilder();
		string value = string.Empty;
		string value2 = string.Empty;
		string value3 = string.Empty;
		if (configuration.MaterialId > 0)
		{
			MaterialMaster materialMaster = new MaterialMaster();
			value = materialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
		}
		if (configuration.MaterialTypeId > 0)
		{
			MaterialType materialType = new MaterialType();
			value2 = materialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
		}
		if (configuration.MaterialThicknessId > 0)
		{
			MaterialThickness materialThickness = new MaterialThickness();
			value3 = materialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
		}
		stringBuilder.AppendLine("3");
		stringBuilder.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
		stringBuilder.AppendFormat("Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(value);
		stringBuilder.AppendLine(value2);
		stringBuilder.AppendLine(value3);
		if (camCanvas.CurrentSheetReplicateCount > 1)
		{
			stringBuilder.AppendLine("Repeat by " + camCanvas.CurrentSheetReplicateCount + " times");
		}
		stringBuilder.AppendLine("4");
		UnitPoint unitPoint_ = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		UnitPoint unitPoint = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		double double_ = 0.0;
		double double_2 = 0.0;
		List<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(camCanvas.ToolPath);
		for (int i = 0; i < leadPointsForExport.Count; i++)
		{
			LeadPoint leadPoint = leadPointsForExport[i];
			if (leadPoint.DrawObjects == null || leadPoint.DrawObjects.Count == 0)
			{
				continue;
			}
			if (leadPoint is RemnantLeadPoint)
			{
				LeadPoint leadPoint2 = leadPoint;
				RemnantTool remnantTool = (RemnantTool)leadPoint2.DrawObjects.First();
				stringBuilder.AppendLine("5");
				unitPoint = new UnitPoint(double_, double_2);
				stringBuilder.AppendLine(smethod_0(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2));
				stringBuilder.AppendLine("6");
				stringBuilder.AppendLine("7");
				UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
				for (int j = 0; j < polylinePoints.Length; j++)
				{
					if (!smethod_3(polylinePoints[j], unitPoint))
					{
						stringBuilder.AppendLine(smethod_0(polylinePoints[j], ref unitPoint, ref double_, ref double_2));
					}
				}
				stringBuilder.AppendLine(smethod_0(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
				stringBuilder.AppendLine("8");
				continue;
			}
			CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
			stringBuilder.AppendLine("5");
			unitPoint = new UnitPoint(double_, double_2);
			stringBuilder.AppendLine(smethod_0(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
			stringBuilder.AppendLine("6");
			if (leadPoint.OperationMode == CommonEnums.eOperationMode.Marking)
			{
				stringBuilder.AppendLine("9");
			}
			else
			{
				stringBuilder.AppendLine("7");
			}
			if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
			{
				if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					UnitPoint unitPoint_2 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape);
					UnitPoint unitPoint_3 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder.AppendLine(smethod_0(unitPoint_2, ref unitPoint, ref double_, ref double_2) + smethod_1(leadPoint.LeadInArcCenterPoint, ref unitPoint_3) + "+");
				}
				else
				{
					stringBuilder.AppendLine(smethod_0(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
				}
			}
			else
			{
				UnitPoint unitPoint_4 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape);
				if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					UnitPoint unitPoint_5 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder.AppendLine(smethod_0(unitPoint_4, ref unitPoint, ref double_, ref double_2) + smethod_1(leadPoint.LeadInArcCenterPoint, ref unitPoint_5) + "+");
				}
				else
				{
					stringBuilder.AppendLine(smethod_0(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
				}
			}
			List<IDrawObject> drawingObjects = ((CloseShapeParameter)closeShapeTool.ShapeParam).DrawingObjects;
			for (int k = 0; k < drawingObjects.Count; k++)
			{
				IDrawObject drawObject = drawingObjects[k];
				switch (drawObject.ObjectType)
				{
				case CommonEnums.eShape.Curve:
				{
					CurveTool curveTool = (CurveTool)drawObject;
					double num = Math.Abs(curveTool.CurveParam.SweepAngle);
					double num2 = Math.PI * 2.0 * curveTool.CurveParam.Radius * (num / 360.0);
					if (!(num2 < 0.01))
					{
						if (!smethod_3(curveTool.CurveParam.StartPoint, unitPoint))
						{
							stringBuilder.AppendLine(smethod_0(curveTool.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2));
						}
						UnitPoint unitPoint_9 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						stringBuilder.AppendLine(smethod_0(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_1(curveTool.CurveParam.CenterPoint, ref unitPoint_9) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+"));
					}
					continue;
				}
				case CommonEnums.eShape.Circle:
				{
					CircleTool circleTool = (CircleTool)drawObject;
					UnitPoint unitPoint_7 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape);
					stringBuilder.AppendLine(smethod_0(unitPoint_7, ref unitPoint, ref double_, ref double_2));
					UnitPoint unitPoint_8 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder.AppendLine(smethod_1(unitPoint_, ref unitPoint_) + smethod_1(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+"));
					unitPoint = smethod_2(unitPoint_8);
					continue;
				}
				case CommonEnums.eShape.Arc:
				{
					ArcTool arcTool = (ArcTool)drawObject;
					if (!smethod_3(arcTool.ArcParam.StartPoint, unitPoint))
					{
						stringBuilder.AppendLine(smethod_0(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2));
					}
					UnitPoint unitPoint_6 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder.AppendLine(smethod_0(arcTool.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_1(arcTool.ArcParam.CenterPoint, ref unitPoint_6) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+"));
					continue;
				}
				}
				UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
				for (int l = 0; l < polylinePoints2.Length - 1; l++)
				{
					if (!smethod_3(polylinePoints2[l], unitPoint))
					{
						stringBuilder.AppendLine(smethod_0(polylinePoints2[l], ref unitPoint, ref double_, ref double_2));
					}
				}
				if (k == drawingObjects.Count - 1 && !smethod_3(polylinePoints2[polylinePoints2.Length - 1], unitPoint))
				{
					stringBuilder.AppendLine(smethod_0(polylinePoints2[polylinePoints2.Length - 1], ref unitPoint, ref double_, ref double_2));
				}
			}
			if (leadPoint.OperationMode == CommonEnums.eOperationMode.Marking)
			{
				stringBuilder.AppendLine("10");
				continue;
			}
			if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
			{
				if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					UnitPoint unitPoint_10 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape);
					if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
					{
						if (!smethod_3(unitPoint_10, unitPoint))
						{
							stringBuilder.AppendLine(smethod_0(unitPoint_10, ref unitPoint, ref double_, ref double_2));
						}
						UnitPoint unitPoint_11 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						stringBuilder.AppendLine(smethod_0(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_1(leadPoint.LeadOutArcCenterPoint, ref unitPoint_11) + "+");
					}
				}
				else if (leadPoint.LeadOutLength > 0.0)
				{
					stringBuilder.AppendLine(smethod_0(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
				}
			}
			else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
			{
				UnitPoint unitPoint_12 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape);
				if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
				{
					if (!smethod_3(unitPoint_12, unitPoint))
					{
						stringBuilder.AppendLine(smethod_0(unitPoint_12, ref unitPoint, ref double_, ref double_2));
					}
					UnitPoint unitPoint_13 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder.AppendLine(smethod_0(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_1(leadPoint.LeadOutArcCenterPoint, ref unitPoint_13) + "+");
				}
			}
			else if (leadPoint.LeadOutLength > 0.0)
			{
				stringBuilder.AppendLine(smethod_0(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
			}
			stringBuilder.AppendLine("8");
		}
		using Stream stream = new FileStream(string_3, FileMode.Create);
		if (File.Exists(string_3))
		{
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(stringBuilder.ToString());
			streamWriter.Close();
		}
		stream.Close();
	}

	private static string smethod_0(UnitPoint unitPoint_1, ref UnitPoint unitPoint_2, ref double double_0, ref double double_1)
	{
		UnitPoint unitPoint = unitPoint_1 - unitPoint_2;
		unitPoint_2 = unitPoint_1;
		double num = unitPoint.XWhole.Round(1);
		double num2 = unitPoint.YWhole.Round(1);
		double num3 = num * 10.0;
		double num4 = num2 * 10.0;
		double_0 += num;
		double_1 += num2;
		return ((num3 >= 0.0) ? ("+" + num3) : num3.ToString()) + ((num4 >= 0.0) ? ("+" + num4) : num4.ToString());
	}

	private static string smethod_1(UnitPoint unitPoint_1, ref UnitPoint unitPoint_2)
	{
		UnitPoint unitPoint = unitPoint_1 - unitPoint_2;
		unitPoint_2 = smethod_2(unitPoint_1);
		double num = unitPoint.XWhole.Round(1);
		double num2 = unitPoint.YWhole.Round(1);
		double num3 = num * 10.0;
		double num4 = num2 * 10.0;
		return ((num3 >= 0.0) ? ("+" + num3) : num3.ToString()) + ((num4 >= 0.0) ? ("+" + num4) : num4.ToString());
	}

	private static UnitPoint smethod_2(UnitPoint unitPoint_1)
	{
		return new UnitPoint(Math.Round(unitPoint_1.X, 1), Math.Round(unitPoint_1.Y, 1));
	}

	private static bool smethod_3(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		UnitPoint unitPoint = unitPoint_1 - unitPoint_2;
		double num = smethod_4(unitPoint.X);
		double num2 = smethod_4(unitPoint.Y);
		if (num == 0.0)
		{
			return num2 == 0.0;
		}
		return false;
	}

	private static double smethod_4(double double_0)
	{
		return Math.Round(double_0, 1) * 10.0;
	}

	private static string smethod_5(UnitPoint unitPoint_1, ref UnitPoint unitPoint_2)
	{
		UnitPoint unitPoint = unitPoint_1 - unitPoint_2;
		unitPoint_2 = unitPoint_1;
		double x = unitPoint.X;
		double y = unitPoint.Y;
		double num = x * 10.0;
		double num2 = y * 10.0;
		string text = num.DecimalPlaceNoRounding(5);
		string text2 = num2.DecimalPlaceNoRounding(5);
		return ((num >= 0.0) ? ("+" + text) : text) + ((num2 >= 0.0) ? ("+" + text2) : text2);
	}

	private static string smethod_6(UnitPoint unitPoint_1, ref UnitPoint unitPoint_2, ref double double_0, ref double double_1)
	{
		UnitPoint unitPoint = unitPoint_1 - unitPoint_2;
		unitPoint_2 = unitPoint_1;
		double x = unitPoint.X;
		double y = unitPoint.Y;
		double num = x * 10.0;
		double num2 = y * 10.0;
		double_0 += x;
		double_1 += y;
		string text = num.DecimalPlaceNoRounding(5);
		string text2 = num2.DecimalPlaceNoRounding(5);
		return ((num >= 0.0) ? ("+" + text) : text) + ((num2 >= 0.0) ? ("+" + text2) : text2);
	}

	private static bool smethod_7(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		return unitPoint_1.EqualsInPrecision(unitPoint_2, CommonConstants.EssiPrecision);
	}

	private static void smethod_8(ref StringBuilder stringBuilder_0, string string_3)
	{
		if (!string.IsNullOrEmpty(string_3) && !string.IsNullOrWhiteSpace(string_3))
		{
			stringBuilder_0.AppendLine(string_3);
		}
	}

	public void GenerateEssiCodeAsPerV6OrV7(string string_3)
	{
		if (method_15())
		{
			method_6(string_3);
		}
		else
		{
			method_7(string_3);
		}
	}

	private void method_6(string string_3)
	{
		if (camCanvas == null)
		{
			camCanvas = (WPFCamCanvas)CurrentCanvas;
		}
		if (camCanvas.ToolPath.Count <= 0 || camCanvas.CurrentSheetReplicateCount == 0)
		{
			return;
		}
		Configuration configuration = Configuration.GetConfiguration();
		StringBuilder stringBuilder_ = new StringBuilder();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder_2 = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		string value = string.Empty;
		string value2 = string.Empty;
		string value3 = string.Empty;
		string empty = string.Empty;
		if (configuration.MaterialId > 0)
		{
			MaterialMaster materialMaster = new MaterialMaster();
			value = materialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
		}
		if (configuration.MaterialTypeId > 0)
		{
			MaterialType materialType = new MaterialType();
			value2 = materialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
		}
		if (configuration.MaterialThicknessId > 0)
		{
			MaterialThickness materialThickness = new MaterialThickness();
			value3 = materialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
		}
		empty = configuration.CuttingOffset.ToString();
		stringBuilder_.AppendLine("3");
		stringBuilder_.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
		stringBuilder_.AppendFormat("Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
		stringBuilder_.AppendLine();
		stringBuilder_.AppendLine(value);
		stringBuilder_.AppendLine(value2);
		stringBuilder_.AppendLine(value3);
		stringBuilder_.AppendLine(empty);
		if (camCanvas.CurrentSheetReplicateCount > 1)
		{
			stringBuilder_.AppendLine("Repeat by " + camCanvas.CurrentSheetReplicateCount + " times");
		}
		stringBuilder_.AppendLine("4");
		UnitPoint unitPoint_ = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		UnitPoint unitPoint = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		double double_ = 0.0;
		double double_2 = 0.0;
		string value4 = "88";
		string value5 = "89";
		bool flag = false;
		string_0 = "#+0+0";
		List<LeadPoint> list = new List<LeadPoint>();
		DataSet dataSet = new MaterialThickness().FetchByMaterialThicknessID(configuration.MaterialThicknessId);
		if (dataSet == null || dataSet.Tables.Count == 0)
		{
			return;
		}
		double num = dataSet.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
		double double_3 = -1.0;
		double double_4 = num;
		list = LeadHelper.GetLeadPointsForExport(camCanvas.ToolPath);
		if (list != null && list.Count > 0)
		{
			smethod_9(double_3, double_4, ref stringBuilder_);
		}
		LeadPoint leadPoint = null;
		for (int i = 0; i < list.Count; i++)
		{
			LeadPoint leadPoint2 = list[i];
			if (leadPoint2.DrawObjects.IsNullOrEmpty())
			{
				continue;
			}
			string empty2 = string.Empty;
			double double_5 = 0.0;
			if (leadPoint2.CamShape != null)
			{
				stringBuilder_.AppendLine("3");
				stringBuilder_.AppendLine(leadPoint2.CamShape.Id);
				stringBuilder_.AppendLine("4");
			}
			BevelCuttingType bevelCuttingType = leadPoint2.Type;
			if (bevelCuttingType == BevelCuttingType.Side)
			{
				if (leadPoint2 is RemnantLeadPoint)
				{
					LeadPoint leadPoint3 = leadPoint2;
					RemnantTool remnantTool = (RemnantTool)leadPoint3.DrawObjects.First();
					unitPoint = new UnitPoint(double_, double_2);
					stringBuilder.AppendLine("5");
					stringBuilder_2.AppendLine(smethod_6(leadPoint3.LeadInPoint, ref unitPoint, ref double_, ref double_2));
					stringBuilder2.AppendLine("6");
					method_9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
					stringBuilder.AppendLine("7");
					UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
					for (int j = 0; j < polylinePoints.Length; j++)
					{
						if (!smethod_3(polylinePoints[j], unitPoint))
						{
							stringBuilder_2.AppendLine(smethod_6(polylinePoints[j], ref unitPoint, ref double_, ref double_2));
						}
					}
					if (!smethod_7(leadPoint3.LeadOutPoint, unitPoint))
					{
						stringBuilder_2.AppendLine(smethod_6(leadPoint3.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
					}
					stringBuilder2.AppendLine("8");
					method_9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
					continue;
				}
				bool flag2 = false;
				CloseShapeTool closeShapeTool = leadPoint2.OriginalDrawObject as CloseShapeTool;
				if (closeShapeTool.IsOuterShape)
				{
					flag2 = LeadPoint.smethod_5(leadPoint2.DrawObjects);
				}
				if (!flag2)
				{
					double_4 = num;
					smethod_9(double_3, double_4, ref stringBuilder_);
					if (double_4 > 0.0)
					{
						double_3 = double_4;
					}
					unitPoint = new UnitPoint(double_, double_2);
					stringBuilder.AppendLine("5");
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder.AppendLine("78");
					}
					stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2));
					stringBuilder2.AppendLine("6");
					method_9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
					if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
					{
						stringBuilder.AppendLine("9");
					}
					else
					{
						stringBuilder.AppendLine("7");
					}
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder.AppendLine("77");
					}
					if (leadPoint != null)
					{
						bool flag3 = false;
						if (leadPoint.Type != BevelCuttingType.Side)
						{
							flag3 = true;
						}
						else
						{
							IDrawObject drawObject = leadPoint.DrawObjects.LastOrDefault();
							if (drawObject != null && LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
							{
								flag3 = true;
							}
						}
						if (flag3)
						{
							string text = "+0+0#+0+0";
							string text2 = text;
							if (leadPoint2.LeadInObject != null && leadPoint2.LeadInObject.ShapeParam.Bevel != null)
							{
								double cAxisStartAngle = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
								double cAxisEndAngle = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
								text2 = smethod_12(leadPoint2.LeadInObject, cAxisStartAngle, cAxisEndAngle, bevelCuttingType);
								if (string.IsNullOrEmpty(text2))
								{
									text2 = text;
								}
							}
							smethod_8(ref stringBuilder_2, text2);
						}
					}
					UnitPoint unitPoint_2 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
					BevelCuttingType bevelCuttingType_ = BevelCuttingType.Side;
					double double_6 = 0.0;
					IDrawObject leadInObject = leadPoint2.LeadInObject;
					IDrawObject drawObject2 = null;
					BevelCuttingType bevelCuttingType_2 = BevelCuttingType.Side;
					double double_7 = 0.0;
					if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (method_14(leadPoint2.LeadInObject))
							{
								UnitPoint unitPoint_3 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty2 = smethod_13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
								stringBuilder_2.AppendLine(smethod_6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_3) + "+" + empty2);
							}
						}
						else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
						{
							empty2 = smethod_13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_14(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_4 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty2 = smethod_13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
							stringBuilder_2.AppendLine(smethod_6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_4) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
					{
						empty2 = smethod_13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					List<IDrawObject> list_ = leadPoint2.DrawObjects;
					ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
					double double_8 = 0.0;
					if (leadPoint2.LeadInObject.ShapeParam.Bevel != null)
					{
						double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
						double_8 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
					}
					if (leadPoint2 is MicroJointLeadPoint)
					{
						_ = (leadPoint2.OriginalDrawObject as CloseShapeTool).IsOuterShape;
					}
					if (leadPoint2 is LastCutEdgeLeadPoint)
					{
						_ = (leadPoint2.OriginalDrawObject as CloseShapeTool).IsOuterShape;
					}
					bool flag4 = false;
					for (int k = 0; k < list_.Count; k++)
					{
						IDrawObject drawObject3 = list_[k];
						string value6 = string.Empty;
						bevelCuttingType = BevelCuttingType.Side;
						if (k > 0)
						{
							drawObject2 = list_[k - 1];
							bevelCuttingType_2 = BevelCuttingType.Side;
							double_7 = 0.0;
							if (flag && drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
							{
								if (drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
								{
									if (k + 1 < list_.Count && drawObject2.ObjectType == CommonEnums.eShape.Line)
									{
										if (drawObject3.ObjectType != CommonEnums.eShape.Line)
										{
											value6 = "78";
										}
										else
										{
											IDrawObject drawObject4 = list_[k + 1];
											if (drawObject4.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
											{
												LineParameter lineParameter = drawObject2.ShapeParam as LineParameter;
												LineParameter lineParameter2 = drawObject3.ShapeParam as LineParameter;
												LineParameter lineParameter3 = drawObject4.ShapeParam as LineParameter;
												if (!lineParameter2.Angle.EqualsInPrecision4(lineParameter.Angle) && !lineParameter2.Angle.EqualsInPrecision4(lineParameter3.Angle))
												{
													value6 = "78";
												}
											}
										}
									}
								}
								else
								{
									value6 = "77";
								}
							}
							if (drawObject2 != null && drawObject2.ObjectType == CommonEnums.eShape.Line)
							{
								flag4 = true;
							}
							else
							{
								flag4 = false;
								if (drawObject3.ShapeParam.Bevel != null)
								{
									double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
						}
						switch (drawObject3.ObjectType)
						{
						case CommonEnums.eShape.Curve:
						{
							CurveTool curveTool = (CurveTool)drawObject3;
							if (!smethod_7(curveTool.CurveParam.StartPoint, unitPoint))
							{
								empty2 = smethod_13(curveTool.CurveParam.StartPoint, unitPoint, drawObject2, ref double_7, bevelCuttingType_2);
								stringBuilder_2.AppendLine(smethod_6(curveTool.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (flag4)
								{
									flag4 = false;
									if (drawObject3.ShapeParam.Bevel != null)
									{
										double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
										smethod_9(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_9(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
								}
								if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value6);
								}
							}
							UnitPoint unitPoint_7 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty2 = smethod_10(curveTool, double_5, double_8, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_6(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							continue;
						}
						case CommonEnums.eShape.Circle:
						{
							CircleTool circleTool = (CircleTool)drawObject3;
							UnitPoint unitPoint_6 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
							if (!smethod_7(unitPoint_6, unitPoint))
							{
								empty2 = smethod_14(unitPoint_6, unitPoint, circleTool.ShapeParam.Bevel, ref double_5, bevelCuttingType);
								stringBuilder_2.AppendLine(smethod_6(unitPoint_6, ref unitPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint2 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty2 = smethod_13(unitPoint2, unitPoint2, circleTool, ref double_5, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
							unitPoint = unitPoint2;
							continue;
						}
						case CommonEnums.eShape.Arc:
						{
							ArcTool arcTool = (ArcTool)drawObject3;
							if (!smethod_7(arcTool.ArcParam.StartPoint, unitPoint))
							{
								empty2 = smethod_13(arcTool.ArcParam.StartPoint, unitPoint, drawObject2, ref double_7, bevelCuttingType_2);
								stringBuilder_2.AppendLine(smethod_6(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (flag4)
								{
									flag4 = false;
									if (drawObject3.ShapeParam.Bevel != null)
									{
										double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
										smethod_9(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_9(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
								}
								if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value6);
								}
							}
							UnitPoint unitPoint_5 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty2 = smethod_10(arcTool, double_5, double_8, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_6(arcTool.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							continue;
						}
						}
						UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
						empty2 = string.Empty;
						for (int l = 0; l < polylinePoints2.Length - 1; l++)
						{
							if (smethod_7(polylinePoints2[l], unitPoint))
							{
								continue;
							}
							if (l == 0 && drawObject2 != null)
							{
								empty2 = smethod_14(polylinePoints2[l], unitPoint, drawObject2.ShapeParam.Bevel, ref double_7, bevelCuttingType_2);
							}
							else
							{
								empty2 = ((l <= 0) ? string_0 : smethod_14(polylinePoints2[l], unitPoint, drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType));
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints2[l], ref unitPoint, ref double_, ref double_2) + empty2);
							if (!flag4)
							{
								continue;
							}
							flag4 = false;
							if (drawObject3.ShapeParam.Bevel != null)
							{
								double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
								smethod_9(double_3, double_4, ref stringBuilder_2);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
							else
							{
								double_4 = num;
								smethod_9(double_3, double_4, ref stringBuilder_2);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
						}
						if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
						{
							stringBuilder_2.AppendLine(value6);
						}
						if (k == list_.Count - 1 && !smethod_7(polylinePoints2[polylinePoints2.Length - 1], unitPoint))
						{
							if (drawObject3.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel)
							{
								bevelCuttingType = ((drawObject3.ShapeParam.Bevel.TopHeight > 0.0) ? BevelCuttingType.Top : BevelCuttingType.Bottom);
								double_5 = drawObject3.ShapeParam.Bevel.CAxisEndAngle;
							}
							empty2 = smethod_14(polylinePoints2[polylinePoints2.Length - 1], unitPoint, drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_6(polylinePoints2[polylinePoints2.Length - 1], ref unitPoint, ref double_, ref double_2) + empty2);
						}
					}
					if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
					{
						stringBuilder2.AppendLine("10");
					}
					else
					{
						if (!(leadPoint2 is MarkingShapeLeadPoint) && !(leadPoint2 is OpenShapeLeadPoint))
						{
							UnitPoint unitPoint_8 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape);
							if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
							{
								if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
								{
									if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
									{
										if (!smethod_7(unitPoint_8, unitPoint))
										{
											empty2 = smethod_14(unitPoint_8, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
											stringBuilder_2.AppendLine(smethod_6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
										}
										UnitPoint unitPoint_9 = new UnitPoint
										{
											X = unitPoint.XWhole,
											Y = unitPoint.YWhole
										};
										empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
										stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_9) + "+" + empty2);
									}
								}
								else if (leadPoint2.LeadOutLength > 0.0)
								{
									empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
									stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								}
							}
							else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
							{
								if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
								{
									if (!smethod_7(unitPoint_8, unitPoint))
									{
										empty2 = smethod_14(unitPoint_8, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
										stringBuilder_2.AppendLine(smethod_6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
									}
									UnitPoint unitPoint_10 = new UnitPoint
									{
										X = unitPoint.XWhole,
										Y = unitPoint.YWhole
									};
									empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
									stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_10) + "+" + empty2);
								}
							}
							else if (leadPoint2.LeadOutLength > 0.0)
							{
								empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
							}
						}
						stringBuilder2.AppendLine("8");
					}
					method_9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
				}
				else
				{
					if (leadPoint2.LeadInObject.ShapeParam.Bevel != null && !leadPoint2.LeadInObject.ShapeParam.Bevel.IsTemp)
					{
						double_4 = leadPoint2.LeadInObject.ShapeParam.Bevel.FeedRate;
						smethod_9(double_3, double_4, ref stringBuilder_);
						if (double_4 > 0.0)
						{
							double_3 = double_4;
						}
					}
					else
					{
						double_4 = num;
						smethod_9(double_3, double_4, ref stringBuilder_);
						if (double_4 > 0.0)
						{
							double_3 = double_4;
						}
					}
					unitPoint = new UnitPoint(double_, double_2);
					stringBuilder.AppendLine("5");
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder.AppendLine("78");
					}
					stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2));
					IBevel bevel = ((leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel);
					if (bevel != null && leadPoint2.IsBevelPiercing)
					{
						double cAxisStartAngle2 = bevel.CAxisStartAngle;
						double num2 = ((bevelCuttingType == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
						string text3 = ((cAxisStartAngle2 >= 0.0) ? ("+" + cAxisStartAngle2) : cAxisStartAngle2.ToString());
						string text4 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
						string value7 = "+0+0#" + text3 + text4.ToString();
						stringBuilder_2.AppendLine(value7);
					}
					stringBuilder2.AppendLine("6");
					method_9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
					if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
					{
						stringBuilder.AppendLine("9");
					}
					else
					{
						stringBuilder.AppendLine("7");
					}
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder.AppendLine("77");
					}
					string empty3 = string.Empty;
					UnitPoint unitPoint_11 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
					double num3 = 0.0;
					double num4 = 0.0;
					double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
					double double_9 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
					if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (method_14(leadPoint2.LeadInObject))
							{
								UnitPoint unitPoint_12 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty3 = smethod_17(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
								empty2 = smethod_15(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								stringBuilder_2.AppendLine(smethod_6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_12) + "+" + empty2);
							}
						}
						else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
						{
							empty3 = smethod_17(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
							empty2 = smethod_15(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_14(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_13 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty3 = smethod_17(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
							empty2 = smethod_15(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							stringBuilder_2.AppendLine(smethod_6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_13) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
					{
						empty3 = smethod_17(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
						empty2 = smethod_15(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty3);
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					List<IDrawObject> drawObjects = leadPoint2.DrawObjects;
					bool flag5 = false;
					bool bool_ = true;
					List<IDrawObject> middleLoopObjects = LoopHelper.GetMiddleLoopObjects(drawObjects);
					if (middleLoopObjects.IsNullOrEmpty())
					{
						bool_ = false;
					}
					IDrawObject drawObject5 = null;
					bool flag6 = false;
					for (int m = 0; m < drawObjects.Count; m++)
					{
						IDrawObject drawObject6 = drawObjects[m];
						num3 = double_5;
						num4 = double_9;
						double_5 = drawObject6.ShapeParam.Bevel.CAxisStartAngle;
						double_9 = drawObject6.ShapeParam.Bevel.CAxisEndAngle;
						string value8 = string.Empty;
						if (m > 0)
						{
							drawObject5 = drawObjects[m - 1];
							if (flag && drawObject5.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
							{
								if (drawObject6.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
								{
									if (m + 1 < drawObjects.Count && drawObject5.ObjectType == CommonEnums.eShape.Line)
									{
										if (drawObject6.ObjectType != CommonEnums.eShape.Line)
										{
											value8 = "78";
										}
										else
										{
											IDrawObject drawObject7 = drawObjects[m + 1];
											if (drawObject7.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
											{
												LineParameter lineParameter4 = drawObject5.ShapeParam as LineParameter;
												LineParameter lineParameter5 = drawObject6.ShapeParam as LineParameter;
												LineParameter lineParameter6 = drawObject7.ShapeParam as LineParameter;
												if (!lineParameter5.Angle.EqualsInPrecision4(lineParameter4.Angle) && !lineParameter5.Angle.EqualsInPrecision4(lineParameter6.Angle))
												{
													value8 = "78";
												}
											}
										}
									}
								}
								else
								{
									value8 = "77";
								}
							}
							if (drawObject5 != null && drawObject5.ObjectType == CommonEnums.eShape.Line)
							{
								flag6 = true;
							}
							else
							{
								flag6 = false;
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_9(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_9(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
						}
						switch (drawObject6.ObjectType)
						{
						case CommonEnums.eShape.Curve:
						{
							CurveTool curveTool2 = (CurveTool)drawObject6;
							if (!smethod_7(curveTool2.CurveParam.StartPoint, unitPoint))
							{
								if (drawObject5 == null && m == 0)
								{
									empty3 = smethod_17(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_18(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									stringBuilder_2.AppendLine(smethod_6(curveTool2.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
									if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value8);
									}
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_9(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_9(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_17(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_18(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (flag5 = smethod_20(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_2.AppendLine(value4);
									}
									stringBuilder_2.AppendLine(smethod_6(curveTool2.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
									if (flag5)
									{
										flag5 = false;
										stringBuilder_2.AppendLine(value5);
									}
									if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value8);
									}
								}
							}
							if (flag6)
							{
								flag6 = false;
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_9(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_9(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
							UnitPoint unitPoint_15 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty3 = smethod_17(curveTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_18(curveTool2, double_5, double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							if (flag5 = smethod_20(curveTool2, middleLoopObjects, bool_))
							{
								stringBuilder_2.AppendLine(value4);
							}
							stringBuilder_2.AppendLine(smethod_6(curveTool2.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(curveTool2.CurveParam.CenterPoint, ref unitPoint_15) + ((curveTool2.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							if (flag5)
							{
								flag5 = false;
								stringBuilder_2.AppendLine(value5);
							}
							continue;
						}
						case CommonEnums.eShape.Circle:
						{
							CircleTool circleTool2 = (CircleTool)drawObject6;
							unitPoint_11 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
							empty3 = smethod_17(circleTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_19(circleTool2.ShapeParam.Bevel, double_5, double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							stringBuilder_2.AppendLine(smethod_6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + empty2);
							UnitPoint unitPoint3 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty3 = smethod_17(circleTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_18(circleTool2, double_5, double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							stringBuilder_2.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool2.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
							unitPoint = unitPoint3;
							continue;
						}
						case CommonEnums.eShape.Arc:
						{
							ArcTool arcTool2 = (ArcTool)drawObject6;
							if (!smethod_7(arcTool2.ArcParam.StartPoint, unitPoint))
							{
								if (drawObject5 == null && m == 0)
								{
									empty3 = smethod_17(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_18(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									stringBuilder_2.AppendLine(smethod_6(arcTool2.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
									if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value8);
									}
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_9(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_9(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_17(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_18(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (flag5 = smethod_20(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_2.AppendLine(value4);
									}
									stringBuilder_2.AppendLine(smethod_6(arcTool2.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
									if (flag5)
									{
										flag5 = false;
										stringBuilder_.AppendLine(value5);
									}
									if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value8);
									}
								}
							}
							if (flag6)
							{
								flag6 = false;
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_9(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_9(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
							UnitPoint unitPoint_14 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty3 = smethod_17(arcTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_18(arcTool2, double_5, double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							if (flag5 = smethod_20(arcTool2, middleLoopObjects, bool_))
							{
								stringBuilder_2.AppendLine(value4);
							}
							stringBuilder_2.AppendLine(smethod_6(arcTool2.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(arcTool2.ArcParam.CenterPoint, ref unitPoint_14) + ((arcTool2.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							if (flag5)
							{
								flag5 = false;
								stringBuilder_2.AppendLine(value5);
							}
							continue;
						}
						}
						UnitPoint[] polylinePoints3 = drawObject6.GetPolylinePoints(isAllPoints: true);
						for (int n = 0; n < polylinePoints3.Length - 1; n++)
						{
							if (smethod_7(polylinePoints3[n], unitPoint))
							{
								continue;
							}
							if (n == 0)
							{
								if (drawObject5 == null)
								{
									empty3 = smethod_17(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_18(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_9(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_9(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_17(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_18(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (flag5 = smethod_20(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_2.AppendLine(value4);
									}
								}
							}
							else
							{
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_9(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_9(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								empty3 = smethod_17(drawObject6, num3, num4, bevelCuttingType);
								empty2 = smethod_19(drawObject6.ShapeParam.Bevel, num3, num4, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								if (flag5 = smethod_20(drawObject6, middleLoopObjects, bool_))
								{
									stringBuilder_2.AppendLine(value4);
								}
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints3[n], ref unitPoint, ref double_, ref double_2) + empty2);
							if (flag5)
							{
								flag5 = false;
								stringBuilder_.AppendLine(value5);
							}
						}
						if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
						{
							stringBuilder_2.AppendLine(value8);
						}
						if (m != drawObjects.Count - 1 || smethod_7(polylinePoints3[polylinePoints3.Length - 1], unitPoint))
						{
							continue;
						}
						if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
						{
							double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
							smethod_9(double_3, double_4, ref stringBuilder_2);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
						else
						{
							double_4 = num;
							smethod_9(double_3, double_4, ref stringBuilder_2);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
						empty2 = smethod_19(drawObject6.ShapeParam.Bevel, double_5, double_9, bevelCuttingType);
						empty3 = smethod_17(drawObject6, double_5, double_9, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty3);
						if (flag5 = smethod_20(drawObject6, middleLoopObjects, bool_))
						{
							stringBuilder_2.AppendLine(value4);
						}
						stringBuilder_2.AppendLine(smethod_6(polylinePoints3[polylinePoints3.Length - 1], ref unitPoint, ref double_, ref double_2) + empty2);
						if (flag5)
						{
							flag5 = false;
							stringBuilder_2.AppendLine(value5);
						}
					}
					if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
					{
						stringBuilder2.AppendLine("10");
					}
					else
					{
						UnitPoint unitPoint_16 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape);
						double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
						double_9 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
						if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
						{
							if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
							{
								if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
								{
									if (!smethod_7(unitPoint_16, unitPoint))
									{
										empty2 = smethod_16(unitPoint_16, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
										stringBuilder_2.AppendLine(smethod_6(unitPoint_16, ref unitPoint, ref double_, ref double_2) + empty2);
									}
									UnitPoint unitPoint_17 = new UnitPoint
									{
										X = unitPoint.XWhole,
										Y = unitPoint.YWhole
									};
									empty3 = smethod_17(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
									empty2 = smethod_15(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_17) + "+" + empty2);
								}
							}
							else if (leadPoint2.LeadOutLength > 0.0)
							{
								empty3 = smethod_17(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
								empty2 = smethod_15(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
							}
						}
						else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
							{
								if (!smethod_7(unitPoint_16, unitPoint))
								{
									empty2 = smethod_16(unitPoint_16, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
									stringBuilder_2.AppendLine(smethod_6(unitPoint_16, ref unitPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_18 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty3 = smethod_17(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
								empty2 = smethod_15(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_18) + "+" + empty2);
							}
						}
						else if (leadPoint2.LeadOutLength > 0.0)
						{
							empty3 = smethod_17(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
							empty2 = smethod_15(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
						}
						stringBuilder2.AppendLine("8");
					}
					method_9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
				}
			}
			else
			{
				double_4 = leadPoint2.DrawObjects.First().ShapeParam.Bevel.FeedRate;
				smethod_9(double_3, double_4, ref stringBuilder_);
				if (double_4 > 0.0)
				{
					double_3 = double_4;
				}
				unitPoint = new UnitPoint(double_, double_2);
				stringBuilder.AppendLine("5");
				if (configuration.BevelSetting.HeightControl)
				{
					stringBuilder.AppendLine("78");
				}
				empty2 = smethod_14(leadPoint2.LeadInPoint, unitPoint, new BevelVGroove(), ref double_5, bevelCuttingType);
				stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
				IBevel bevel2 = ((leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel);
				if (bevel2 != null && leadPoint2.IsBevelPiercing)
				{
					double cAxisStartAngle3 = bevel2.CAxisStartAngle;
					double num5 = ((bevelCuttingType == BevelCuttingType.Top) ? bevel2.TopAngle : bevel2.BottomAngle);
					string text5 = ((cAxisStartAngle3 >= 0.0) ? ("+" + cAxisStartAngle3) : cAxisStartAngle3.ToString());
					string text6 = ((num5 >= 0.0) ? ("+" + num5) : num5.ToString());
					string value9 = "+0+0#" + text5 + text6.ToString();
					stringBuilder_2.AppendLine(value9);
				}
				stringBuilder2.AppendLine("6");
				method_9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
				if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
				{
					stringBuilder.AppendLine("9");
				}
				else
				{
					stringBuilder.AppendLine("7");
				}
				if (configuration.BevelSetting.HeightControl)
				{
					stringBuilder.AppendLine("77");
				}
				string empty4 = string.Empty;
				UnitPoint unitPoint_19 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
				double num6 = 0.0;
				double num7 = 0.0;
				double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
				double double_10 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
				if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
				{
					if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_14(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_20 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty4 = smethod_12(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							stringBuilder_2.AppendLine(smethod_6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_20) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
					{
						empty4 = smethod_12(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
						empty2 = smethod_13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
				}
				else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					if (method_14(leadPoint2.LeadInObject))
					{
						UnitPoint unitPoint_21 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						empty4 = smethod_12(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
						empty2 = smethod_13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						stringBuilder_2.AppendLine(smethod_6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_21) + "+" + empty2);
					}
				}
				else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
				{
					empty4 = smethod_12(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
					empty2 = smethod_13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
					smethod_8(ref stringBuilder_2, empty4);
					stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
				}
				List<IDrawObject> drawObjects2 = leadPoint2.DrawObjects;
				bool flag7 = false;
				bool bool_2 = true;
				List<IDrawObject> middleLoopObjects2 = LoopHelper.GetMiddleLoopObjects(drawObjects2);
				if (middleLoopObjects2.IsNullOrEmpty())
				{
					bool_2 = false;
				}
				IDrawObject drawObject8 = null;
				for (int num8 = 0; num8 < drawObjects2.Count; num8++)
				{
					IDrawObject drawObject9 = drawObjects2[num8];
					num6 = double_5;
					num7 = double_10;
					double_5 = drawObject9.ShapeParam.Bevel.CAxisStartAngle;
					double_10 = drawObject9.ShapeParam.Bevel.CAxisEndAngle;
					string value10 = string.Empty;
					if (num8 > 0)
					{
						drawObject8 = drawObjects2[num8 - 1];
						if (flag && drawObject8.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
						{
							if (drawObject9.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
							{
								if (num8 + 1 < drawObjects2.Count && drawObject8.ObjectType == CommonEnums.eShape.Line)
								{
									if (drawObject9.ObjectType != CommonEnums.eShape.Line)
									{
										value10 = "78";
									}
									else
									{
										IDrawObject drawObject10 = drawObjects2[num8 + 1];
										if (drawObject10.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
										{
											LineParameter lineParameter7 = drawObject8.ShapeParam as LineParameter;
											LineParameter lineParameter8 = drawObject9.ShapeParam as LineParameter;
											LineParameter lineParameter9 = drawObject10.ShapeParam as LineParameter;
											if (!lineParameter8.Angle.EqualsInPrecision4(lineParameter7.Angle) && !lineParameter8.Angle.EqualsInPrecision4(lineParameter9.Angle))
											{
												value10 = "78";
											}
										}
									}
								}
							}
							else
							{
								value10 = "77";
							}
						}
					}
					switch (drawObject9.ObjectType)
					{
					case CommonEnums.eShape.Curve:
					{
						CurveTool curveTool3 = (CurveTool)drawObject9;
						if (!smethod_7(curveTool3.CurveParam.StartPoint, unitPoint))
						{
							if (drawObject8 == null && num8 == 0)
							{
								empty4 = smethod_12(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								empty2 = smethod_10(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								stringBuilder_2.AppendLine(smethod_6(curveTool3.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value10);
								}
							}
							else
							{
								empty4 = smethod_12(drawObject8, num6, num7, bevelCuttingType);
								empty2 = smethod_10(drawObject8, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								if (flag7 = smethod_20(drawObject8, middleLoopObjects2, bool_2))
								{
									stringBuilder_2.AppendLine(value4);
								}
								stringBuilder_2.AppendLine(smethod_6(curveTool3.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (flag7)
								{
									flag7 = false;
									stringBuilder_2.AppendLine(value5);
								}
								if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value10);
								}
							}
						}
						UnitPoint unitPoint_23 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						empty4 = smethod_12(curveTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_10(curveTool3, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (flag7 = smethod_20(curveTool3, middleLoopObjects2, bool_2))
						{
							stringBuilder_2.AppendLine(value4);
						}
						stringBuilder_2.AppendLine(smethod_6(curveTool3.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(curveTool3.CurveParam.CenterPoint, ref unitPoint_23) + ((curveTool3.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
						if (flag7)
						{
							flag7 = false;
							stringBuilder_2.AppendLine(value5);
						}
						continue;
					}
					case CommonEnums.eShape.Circle:
					{
						CircleTool circleTool3 = (CircleTool)drawObject9;
						unitPoint_19 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
						empty4 = smethod_12(circleTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_11(circleTool3.ShapeParam.Bevel, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						stringBuilder_2.AppendLine(smethod_6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + empty2);
						UnitPoint unitPoint4 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						empty4 = smethod_12(circleTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_10(circleTool3, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						stringBuilder_2.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool3.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
						unitPoint = unitPoint4;
						continue;
					}
					case CommonEnums.eShape.Arc:
					{
						ArcTool arcTool3 = (ArcTool)drawObject9;
						if (!smethod_7(arcTool3.ArcParam.StartPoint, unitPoint))
						{
							if (drawObject8 == null && num8 == 0)
							{
								empty4 = smethod_12(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								empty2 = smethod_10(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								stringBuilder_2.AppendLine(smethod_6(arcTool3.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value10);
								}
							}
							else
							{
								empty4 = smethod_12(drawObject8, num6, num7, bevelCuttingType);
								empty2 = smethod_10(drawObject8, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								if (flag7 = smethod_20(drawObject8, middleLoopObjects2, bool_2))
								{
									stringBuilder_2.AppendLine(value4);
								}
								stringBuilder_2.AppendLine(smethod_6(arcTool3.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (flag7)
								{
									flag7 = false;
									stringBuilder_2.AppendLine(value5);
								}
								if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value10);
								}
							}
						}
						UnitPoint unitPoint_22 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						empty4 = smethod_12(arcTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_10(arcTool3, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (flag7 = smethod_20(arcTool3, middleLoopObjects2, bool_2))
						{
							stringBuilder_2.AppendLine(value4);
						}
						stringBuilder_2.AppendLine(smethod_6(arcTool3.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(arcTool3.ArcParam.CenterPoint, ref unitPoint_22) + ((arcTool3.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
						if (flag7)
						{
							flag7 = false;
							stringBuilder_2.AppendLine(value5);
						}
						continue;
					}
					}
					UnitPoint[] polylinePoints4 = drawObject9.GetPolylinePoints(isAllPoints: true);
					for (int num9 = 0; num9 < polylinePoints4.Length - 1; num9++)
					{
						if (smethod_7(polylinePoints4[num9], unitPoint))
						{
							continue;
						}
						if (drawObject8 == null && num8 == 0)
						{
							empty4 = smethod_12(drawObject9, num6, num7, bevelCuttingType);
							empty2 = smethod_11(drawObject9.ShapeParam.Bevel, num6, num7, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							if (flag7 = smethod_20(drawObject8, middleLoopObjects2, bool_2))
							{
								stringBuilder_2.AppendLine(value4);
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints4[num9], ref unitPoint, ref double_, ref double_2) + empty2);
							if (flag7)
							{
								flag7 = false;
								stringBuilder_2.AppendLine(value5);
							}
						}
						else
						{
							empty4 = smethod_12(drawObject8, num6, num7, bevelCuttingType);
							empty2 = smethod_11(drawObject8.ShapeParam.Bevel, num6, num7, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							if (flag7 = smethod_20(drawObject8, middleLoopObjects2, bool_2))
							{
								stringBuilder_2.AppendLine(value4);
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints4[num9], ref unitPoint, ref double_, ref double_2) + empty2);
							if (flag7)
							{
								flag7 = false;
								stringBuilder_2.AppendLine(value5);
							}
						}
					}
					if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
					{
						stringBuilder_2.AppendLine(value10);
					}
					if (num8 == drawObjects2.Count - 1 && !smethod_7(polylinePoints4[polylinePoints4.Length - 1], unitPoint))
					{
						empty2 = smethod_11(drawObject9.ShapeParam.Bevel, double_5, double_10, bevelCuttingType);
						empty4 = smethod_12(drawObject9, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (flag7 = smethod_20(drawObject9, middleLoopObjects2, bool_2))
						{
							stringBuilder_2.AppendLine(value4);
						}
						stringBuilder_2.AppendLine(smethod_6(polylinePoints4[polylinePoints4.Length - 1], ref unitPoint, ref double_, ref double_2) + empty2);
						if (flag7)
						{
							flag7 = false;
							stringBuilder_2.AppendLine(value5);
						}
					}
				}
				if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
				{
					stringBuilder2.AppendLine("10");
				}
				else
				{
					UnitPoint unitPoint_24 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape);
					double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
					double_10 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
					if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
							{
								if (!smethod_7(unitPoint_24, unitPoint))
								{
									empty2 = smethod_14(unitPoint_24, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
									stringBuilder_2.AppendLine(smethod_6(unitPoint_24, ref unitPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_25 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty4 = smethod_12(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
								empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_25) + "+" + empty2);
							}
						}
						else if (leadPoint2.LeadOutLength > 0.0)
						{
							empty4 = smethod_12(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
						{
							if (!smethod_7(unitPoint_24, unitPoint))
							{
								empty2 = smethod_14(unitPoint_24, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
								stringBuilder_2.AppendLine(smethod_6(unitPoint_24, ref unitPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint_26 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty4 = smethod_12(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_26) + "+" + empty2);
						}
					}
					else if (leadPoint2.LeadOutLength > 0.0)
					{
						empty4 = smethod_12(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
						empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					stringBuilder2.AppendLine("8");
				}
				method_9(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
			}
			leadPoint = leadPoint2;
		}
		method_10(string_3, stringBuilder_);
	}

	private void method_7(string string_3)
	{
		if (camCanvas == null)
		{
			camCanvas = (WPFCamCanvas)CurrentCanvas;
		}
		if (camCanvas.ToolPath.Count <= 0 || camCanvas.CurrentSheetReplicateCount == 0)
		{
			return;
		}
		Configuration configuration = Configuration.GetConfiguration();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4 = new StringBuilder();
		string value = string.Empty;
		string value2 = string.Empty;
		string value3 = string.Empty;
		string empty = string.Empty;
		if (configuration.MaterialId > 0)
		{
			MaterialMaster materialMaster = new MaterialMaster();
			value = materialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
		}
		if (configuration.MaterialTypeId > 0)
		{
			MaterialType materialType = new MaterialType();
			value2 = materialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
		}
		if (configuration.MaterialThicknessId > 0)
		{
			MaterialThickness materialThickness = new MaterialThickness();
			value3 = materialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
		}
		empty = configuration.CuttingOffset.ToString();
		stringBuilder.AppendLine("3");
		stringBuilder.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
		stringBuilder.AppendFormat("Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(value);
		stringBuilder.AppendLine(value2);
		stringBuilder.AppendLine(value3);
		stringBuilder.AppendLine(empty);
		if (camCanvas.CurrentSheetReplicateCount > 1)
		{
			stringBuilder.AppendLine("Repeat by " + camCanvas.CurrentSheetReplicateCount + " times");
		}
		stringBuilder.AppendLine("4");
		UnitPoint unitPoint_ = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		UnitPoint unitPoint = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		double double_ = 0.0;
		double double_2 = 0.0;
		List<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(camCanvas.ToolPath);
		string empty2 = string.Empty;
		for (int i = 0; i < leadPointsForExport.Count; i++)
		{
			LeadPoint leadPoint = leadPointsForExport[i];
			if (leadPoint.DrawObjects == null || leadPoint.DrawObjects.Count == 0)
			{
				continue;
			}
			if (leadPoint.CamShape != null)
			{
				stringBuilder.AppendLine("3");
				stringBuilder.AppendLine(leadPoint.CamShape.Id);
				stringBuilder.AppendLine("4");
			}
			if (leadPoint is RemnantLeadPoint)
			{
				LeadPoint leadPoint2 = leadPoint;
				RemnantTool remnantTool = (RemnantTool)leadPoint2.DrawObjects.First();
				unitPoint = new UnitPoint(double_, double_2);
				stringBuilder2.AppendLine("5");
				stringBuilder3.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2));
				stringBuilder4.AppendLine("6");
				method_9(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
				stringBuilder2.AppendLine("7");
				UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
				for (int j = 0; j < polylinePoints.Length; j++)
				{
					if (!smethod_3(polylinePoints[j], unitPoint))
					{
						stringBuilder3.AppendLine(smethod_6(polylinePoints[j], ref unitPoint, ref double_, ref double_2));
					}
				}
				if (!smethod_7(leadPoint2.LeadOutPoint, unitPoint))
				{
					stringBuilder3.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
				}
				stringBuilder4.AppendLine("8");
				method_9(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
				continue;
			}
			_ = leadPoint.OriginalDrawObject;
			unitPoint = new UnitPoint(double_, double_2);
			stringBuilder2.AppendLine("5");
			stringBuilder3.AppendLine(smethod_6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
			stringBuilder4.AppendLine("6");
			method_9(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
			if (leadPoint.OperationMode == CommonEnums.eOperationMode.Marking)
			{
				stringBuilder2.AppendLine("9");
			}
			else
			{
				stringBuilder2.AppendLine("7");
			}
			UnitPoint unitPoint_2 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape);
			if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
			{
				if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					if (method_14(leadPoint.LeadInObject))
					{
						UnitPoint unitPoint_3 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						stringBuilder3.AppendLine(smethod_6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadInArcCenterPoint, ref unitPoint_3) + "+" + empty2);
					}
				}
				else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
				{
					stringBuilder3.AppendLine(smethod_6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
				}
			}
			else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
			{
				if (method_14(leadPoint.LeadInObject))
				{
					UnitPoint unitPoint_4 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder3.AppendLine(smethod_6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadInArcCenterPoint, ref unitPoint_4) + "+" + empty2);
				}
			}
			else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
			{
				stringBuilder3.AppendLine(smethod_6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
			}
			List<IDrawObject> list_ = leadPoint.DrawObjects;
			ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
			if (leadPoint is MicroJointLeadPoint)
			{
				_ = (leadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
			}
			if (leadPoint is LastCutEdgeLeadPoint)
			{
				_ = (leadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
			}
			for (int k = 0; k < list_.Count; k++)
			{
				IDrawObject drawObject = list_[k];
				if (k > 0)
				{
					_ = list_[k - 1];
				}
				switch (drawObject.ObjectType)
				{
				case CommonEnums.eShape.Curve:
				{
					CurveTool curveTool = (CurveTool)drawObject;
					if (!smethod_7(curveTool.CurveParam.StartPoint, unitPoint))
					{
						stringBuilder3.AppendLine(smethod_6(curveTool.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					UnitPoint unitPoint_7 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder3.AppendLine(smethod_6(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
					continue;
				}
				case CommonEnums.eShape.Circle:
				{
					CircleTool circleTool = (CircleTool)drawObject;
					UnitPoint unitPoint_6 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape);
					if (!smethod_7(unitPoint_6, unitPoint))
					{
						stringBuilder3.AppendLine(smethod_6(unitPoint_6, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					UnitPoint unitPoint2 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder3.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
					unitPoint = unitPoint2;
					continue;
				}
				case CommonEnums.eShape.Arc:
				{
					ArcTool arcTool = (ArcTool)drawObject;
					if (!smethod_7(arcTool.ArcParam.StartPoint, unitPoint))
					{
						stringBuilder3.AppendLine(smethod_6(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					UnitPoint unitPoint_5 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder3.AppendLine(smethod_6(arcTool.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
					continue;
				}
				}
				UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
				for (int l = 0; l < polylinePoints2.Length - 1; l++)
				{
					if (!smethod_7(polylinePoints2[l], unitPoint))
					{
						stringBuilder3.AppendLine(smethod_6(polylinePoints2[l], ref unitPoint, ref double_, ref double_2) + empty2);
					}
				}
				if (k == list_.Count - 1 && !smethod_7(polylinePoints2[polylinePoints2.Length - 1], unitPoint))
				{
					stringBuilder3.AppendLine(smethod_6(polylinePoints2[polylinePoints2.Length - 1], ref unitPoint, ref double_, ref double_2) + empty2);
				}
			}
			if (leadPoint.OperationMode == CommonEnums.eOperationMode.Marking)
			{
				stringBuilder4.AppendLine("10");
			}
			else
			{
				if (!(leadPoint is MarkingShapeLeadPoint) && !(leadPoint is OpenShapeLeadPoint))
				{
					UnitPoint unitPoint_8 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape);
					if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
							{
								if (!smethod_7(unitPoint_8, unitPoint))
								{
									stringBuilder3.AppendLine(smethod_6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_9 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_9) + "+" + empty2);
							}
						}
						else if (leadPoint.LeadOutLength > 0.0)
						{
							stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
						{
							if (!smethod_7(unitPoint_8, unitPoint))
							{
								stringBuilder3.AppendLine(smethod_6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint_10 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_10) + "+" + empty2);
						}
					}
					else if (leadPoint.LeadOutLength > 0.0)
					{
						stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
				}
				stringBuilder4.AppendLine("8");
			}
			method_9(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
		}
		method_10(string_3, stringBuilder);
	}

	private void method_8(string string_3, string string_4, StringBuilder stringBuilder_0, StringBuilder stringBuilder_1)
	{
		if (!stringBuilder_0.IsNullOrEmpty())
		{
			stringBuilder_1.AppendLine(string_3);
			stringBuilder_1.AppendLine(stringBuilder_0.ToString().Trim());
			stringBuilder_1.AppendLine(string_4);
			stringBuilder_0.Clear();
		}
	}

	private void method_9(StringBuilder stringBuilder_0, StringBuilder stringBuilder_1, StringBuilder stringBuilder_2, StringBuilder stringBuilder_3)
	{
		if (stringBuilder_1.IsNullOrEmpty())
		{
			stringBuilder_0.Clear();
			stringBuilder_2.Clear();
			return;
		}
		if (!stringBuilder_0.IsNullOrEmpty())
		{
			stringBuilder_3.AppendLine(stringBuilder_0.ToString().Trim());
			stringBuilder_0.Clear();
		}
		stringBuilder_3.AppendLine(stringBuilder_1.ToString().Trim());
		if (!stringBuilder_2.IsNullOrEmpty())
		{
			stringBuilder_3.AppendLine(stringBuilder_2.ToString().Trim());
			stringBuilder_2.Clear();
		}
		stringBuilder_1.Clear();
	}

	private void method_10(string string_3, StringBuilder stringBuilder_0)
	{
		if (string.IsNullOrEmpty(string_3) || stringBuilder_0.IsNullOrEmpty())
		{
			return;
		}
		using Stream stream = new FileStream(string_3, FileMode.Create);
		if (File.Exists(string_3))
		{
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(stringBuilder_0.ToString());
			streamWriter.Close();
		}
		stream.Close();
	}

	private void method_11(string string_3)
	{
		if (camCanvas == null)
		{
			camCanvas = (WPFCamCanvas)CurrentCanvas;
		}
		if (camCanvas.ToolPath.Count <= 0 || camCanvas.CurrentSheetReplicateCount == 0)
		{
			return;
		}
		Configuration configuration = Configuration.GetConfiguration();
		StringBuilder stringBuilder_ = new StringBuilder();
		string value = string.Empty;
		string value2 = string.Empty;
		string value3 = string.Empty;
		string empty = string.Empty;
		if (configuration.MaterialId > 0)
		{
			MaterialMaster materialMaster = new MaterialMaster();
			value = materialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
		}
		if (configuration.MaterialTypeId > 0)
		{
			MaterialType materialType = new MaterialType();
			value2 = materialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
		}
		if (configuration.MaterialThicknessId > 0)
		{
			MaterialThickness materialThickness = new MaterialThickness();
			value3 = materialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
		}
		empty = configuration.CuttingOffset.ToString();
		stringBuilder_.AppendLine("3");
		stringBuilder_.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
		stringBuilder_.AppendFormat("Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
		stringBuilder_.AppendLine();
		stringBuilder_.AppendLine(value);
		stringBuilder_.AppendLine(value2);
		stringBuilder_.AppendLine(value3);
		stringBuilder_.AppendLine(empty);
		if (camCanvas.CurrentSheetReplicateCount > 1)
		{
			stringBuilder_.AppendLine("Repeat by " + camCanvas.CurrentSheetReplicateCount + " times");
		}
		stringBuilder_.AppendLine("4");
		UnitPoint unitPoint_ = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		UnitPoint unitPoint = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		double double_ = 0.0;
		double double_2 = 0.0;
		string value4 = "88";
		string value5 = "89";
		bool flag = false;
		string_0 = "#+0+0";
		List<LeadPoint> list = new List<LeadPoint>();
		DataSet dataSet = new MaterialThickness().FetchByMaterialThicknessID(configuration.MaterialThicknessId);
		if (dataSet == null || dataSet.Tables.Count == 0)
		{
			return;
		}
		double num = dataSet.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
		double double_3 = -1.0;
		double double_4 = num;
		list = LeadHelper.GetLeadPointsForExport(camCanvas.ToolPath);
		if (list != null && list.Count > 0)
		{
			smethod_9(double_3, double_4, ref stringBuilder_);
		}
		LeadPoint leadPoint = null;
		for (int i = 0; i < list.Count; i++)
		{
			LeadPoint leadPoint2 = list[i];
			if (leadPoint2.DrawObjects == null || leadPoint2.DrawObjects.Count == 0)
			{
				continue;
			}
			string empty2 = string.Empty;
			double double_5 = 0.0;
			if (leadPoint2.CamShape != null)
			{
				stringBuilder_.AppendLine("3");
				stringBuilder_.AppendLine(leadPoint2.CamShape.Id);
				stringBuilder_.AppendLine("4");
			}
			BevelCuttingType bevelCuttingType = leadPoint2.Type;
			if (bevelCuttingType == BevelCuttingType.Side)
			{
				if (leadPoint2 is RemnantLeadPoint)
				{
					LeadPoint leadPoint3 = leadPoint2;
					RemnantTool remnantTool = (RemnantTool)leadPoint3.DrawObjects.First();
					stringBuilder_.AppendLine("5");
					unitPoint = new UnitPoint(double_, double_2);
					stringBuilder_.AppendLine(smethod_6(leadPoint3.LeadInPoint, ref unitPoint, ref double_, ref double_2));
					stringBuilder_.AppendLine("6");
					stringBuilder_.AppendLine("7");
					UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
					for (int j = 0; j < polylinePoints.Length; j++)
					{
						if (!smethod_3(polylinePoints[j], unitPoint))
						{
							stringBuilder_.AppendLine(smethod_6(polylinePoints[j], ref unitPoint, ref double_, ref double_2));
						}
					}
					if (!smethod_7(leadPoint3.LeadOutPoint, unitPoint))
					{
						stringBuilder_.AppendLine(smethod_6(leadPoint3.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
					}
					stringBuilder_.AppendLine("8");
					continue;
				}
				bool flag2 = false;
				CloseShapeTool closeShapeTool = leadPoint2.OriginalDrawObject as CloseShapeTool;
				if (closeShapeTool.IsOuterShape)
				{
					flag2 = LeadPoint.smethod_5(leadPoint2.DrawObjects);
				}
				if (!flag2)
				{
					double_4 = num;
					smethod_9(double_3, double_4, ref stringBuilder_);
					if (double_4 > 0.0)
					{
						double_3 = double_4;
					}
					stringBuilder_.AppendLine("5");
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder_.AppendLine("78");
					}
					unitPoint = new UnitPoint(double_, double_2);
					stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2));
					stringBuilder_.AppendLine("6");
					if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
					{
						stringBuilder_.AppendLine("9");
					}
					else
					{
						stringBuilder_.AppendLine("7");
					}
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder_.AppendLine("77");
					}
					if (leadPoint != null)
					{
						bool flag3 = false;
						if (leadPoint.Type != BevelCuttingType.Side)
						{
							flag3 = true;
						}
						else
						{
							IDrawObject drawObject = leadPoint.DrawObjects.LastOrDefault();
							if (drawObject != null && LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
							{
								flag3 = true;
							}
						}
						if (flag3)
						{
							string text = "+0+0#+0+0";
							string text2 = text;
							if (leadPoint2.LeadInObject != null && leadPoint2.LeadInObject.ShapeParam.Bevel != null)
							{
								double cAxisStartAngle = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
								double cAxisEndAngle = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
								text2 = smethod_12(leadPoint2.LeadInObject, cAxisStartAngle, cAxisEndAngle, bevelCuttingType);
								if (string.IsNullOrEmpty(text2))
								{
									text2 = text;
								}
							}
							smethod_8(ref stringBuilder_, text2);
						}
					}
					UnitPoint unitPoint_2 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
					BevelCuttingType bevelCuttingType_ = BevelCuttingType.Side;
					double double_6 = 0.0;
					IDrawObject leadInObject = leadPoint2.LeadInObject;
					IDrawObject drawObject2 = null;
					BevelCuttingType bevelCuttingType_2 = BevelCuttingType.Side;
					double double_7 = 0.0;
					if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (method_14(leadPoint2.LeadInObject))
							{
								UnitPoint unitPoint_3 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty2 = smethod_13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
								stringBuilder_.AppendLine(smethod_6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_3) + "+" + empty2);
							}
						}
						else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
						{
							empty2 = smethod_13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
							stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_14(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_4 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty2 = smethod_13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
							stringBuilder_.AppendLine(smethod_6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_4) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
					{
						empty2 = smethod_13(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
						stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					List<IDrawObject> list_ = leadPoint2.DrawObjects;
					ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
					double double_8 = 0.0;
					if (leadPoint2.LeadInObject.ShapeParam.Bevel != null)
					{
						double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
						double_8 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
					}
					if (leadPoint2 is MicroJointLeadPoint)
					{
						_ = (leadPoint2.OriginalDrawObject as CloseShapeTool).IsOuterShape;
					}
					if (leadPoint2 is LastCutEdgeLeadPoint)
					{
						_ = (leadPoint2.OriginalDrawObject as CloseShapeTool).IsOuterShape;
					}
					bool flag4 = false;
					for (int k = 0; k < list_.Count; k++)
					{
						IDrawObject drawObject3 = list_[k];
						string value6 = string.Empty;
						bevelCuttingType = BevelCuttingType.Side;
						if (k > 0)
						{
							drawObject2 = list_[k - 1];
							bevelCuttingType_2 = BevelCuttingType.Side;
							double_7 = 0.0;
							if (flag && drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
							{
								if (drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
								{
									if (k + 1 < list_.Count && drawObject2.ObjectType == CommonEnums.eShape.Line)
									{
										if (drawObject3.ObjectType != CommonEnums.eShape.Line)
										{
											value6 = "78";
										}
										else
										{
											IDrawObject drawObject4 = list_[k + 1];
											if (drawObject4.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
											{
												LineParameter lineParameter = drawObject2.ShapeParam as LineParameter;
												LineParameter lineParameter2 = drawObject3.ShapeParam as LineParameter;
												LineParameter lineParameter3 = drawObject4.ShapeParam as LineParameter;
												if (!lineParameter2.Angle.EqualsInPrecision4(lineParameter.Angle) && !lineParameter2.Angle.EqualsInPrecision4(lineParameter3.Angle))
												{
													value6 = "78";
												}
											}
										}
									}
								}
								else
								{
									value6 = "77";
								}
							}
							if (drawObject2 != null && drawObject2.ObjectType == CommonEnums.eShape.Line)
							{
								flag4 = true;
							}
							else
							{
								flag4 = false;
								if (drawObject3.ShapeParam.Bevel != null)
								{
									double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
						}
						switch (drawObject3.ObjectType)
						{
						case CommonEnums.eShape.Curve:
						{
							CurveTool curveTool = (CurveTool)drawObject3;
							if (!smethod_7(curveTool.CurveParam.StartPoint, unitPoint))
							{
								empty2 = smethod_13(curveTool.CurveParam.StartPoint, unitPoint, drawObject2, ref double_7, bevelCuttingType_2);
								stringBuilder_.AppendLine(smethod_6(curveTool.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (flag4)
								{
									flag4 = false;
									if (drawObject3.ShapeParam.Bevel != null)
									{
										double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
										smethod_9(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_9(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
								}
								if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_.AppendLine(value6);
								}
							}
							UnitPoint unitPoint_7 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty2 = smethod_10(curveTool, double_5, double_8, bevelCuttingType);
							stringBuilder_.AppendLine(smethod_6(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							continue;
						}
						case CommonEnums.eShape.Circle:
						{
							CircleTool circleTool = (CircleTool)drawObject3;
							UnitPoint unitPoint_6 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
							if (!smethod_7(unitPoint_6, unitPoint))
							{
								empty2 = smethod_14(unitPoint_6, unitPoint, circleTool.ShapeParam.Bevel, ref double_5, bevelCuttingType);
								stringBuilder_.AppendLine(smethod_6(unitPoint_6, ref unitPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint2 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty2 = smethod_13(unitPoint2, unitPoint2, circleTool, ref double_5, bevelCuttingType);
							stringBuilder_.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
							unitPoint = unitPoint2;
							continue;
						}
						case CommonEnums.eShape.Arc:
						{
							ArcTool arcTool = (ArcTool)drawObject3;
							if (!smethod_7(arcTool.ArcParam.StartPoint, unitPoint))
							{
								empty2 = smethod_13(arcTool.ArcParam.StartPoint, unitPoint, drawObject2, ref double_7, bevelCuttingType_2);
								stringBuilder_.AppendLine(smethod_6(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (flag4)
								{
									flag4 = false;
									if (drawObject3.ShapeParam.Bevel != null)
									{
										double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
										smethod_9(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_9(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
								}
								if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_.AppendLine(value6);
								}
							}
							UnitPoint unitPoint_5 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty2 = smethod_10(arcTool, double_5, double_8, bevelCuttingType);
							stringBuilder_.AppendLine(smethod_6(arcTool.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							continue;
						}
						}
						UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
						empty2 = string.Empty;
						for (int l = 0; l < polylinePoints2.Length - 1; l++)
						{
							if (smethod_7(polylinePoints2[l], unitPoint))
							{
								continue;
							}
							if (l == 0 && drawObject2 != null)
							{
								empty2 = smethod_14(polylinePoints2[l], unitPoint, drawObject2.ShapeParam.Bevel, ref double_7, bevelCuttingType_2);
							}
							else
							{
								empty2 = ((l <= 0) ? string_0 : smethod_14(polylinePoints2[l], unitPoint, drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType));
							}
							stringBuilder_.AppendLine(smethod_6(polylinePoints2[l], ref unitPoint, ref double_, ref double_2) + empty2);
							if (!flag4)
							{
								continue;
							}
							flag4 = false;
							if (drawObject3.ShapeParam.Bevel != null)
							{
								double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
								smethod_9(double_3, double_4, ref stringBuilder_);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
							else
							{
								double_4 = num;
								smethod_9(double_3, double_4, ref stringBuilder_);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
						}
						if (!string.IsNullOrEmpty(value6) && configuration.BevelSetting.HeightControl)
						{
							stringBuilder_.AppendLine(value6);
						}
						if (k == list_.Count - 1 && !smethod_7(polylinePoints2[polylinePoints2.Length - 1], unitPoint))
						{
							if (drawObject3.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel)
							{
								bevelCuttingType = ((drawObject3.ShapeParam.Bevel.TopHeight > 0.0) ? BevelCuttingType.Top : BevelCuttingType.Bottom);
								double_5 = drawObject3.ShapeParam.Bevel.CAxisEndAngle;
							}
							empty2 = smethod_14(polylinePoints2[polylinePoints2.Length - 1], unitPoint, drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType);
							stringBuilder_.AppendLine(smethod_6(polylinePoints2[polylinePoints2.Length - 1], ref unitPoint, ref double_, ref double_2) + empty2);
						}
					}
					if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
					{
						stringBuilder_.AppendLine("10");
					}
					else
					{
						if (!(leadPoint2 is MarkingShapeLeadPoint) && !(leadPoint2 is OpenShapeLeadPoint))
						{
							UnitPoint unitPoint_8 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape);
							if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
							{
								if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
								{
									if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
									{
										if (!smethod_7(unitPoint_8, unitPoint))
										{
											empty2 = smethod_14(unitPoint_8, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
											stringBuilder_.AppendLine(smethod_6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
										}
										UnitPoint unitPoint_9 = new UnitPoint
										{
											X = unitPoint.XWhole,
											Y = unitPoint.YWhole
										};
										empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
										stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_9) + "+" + empty2);
									}
								}
								else if (leadPoint2.LeadOutLength > 0.0)
								{
									empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
									stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								}
							}
							else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
							{
								if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
								{
									if (!smethod_7(unitPoint_8, unitPoint))
									{
										empty2 = smethod_14(unitPoint_8, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
										stringBuilder_.AppendLine(smethod_6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
									}
									UnitPoint unitPoint_10 = new UnitPoint
									{
										X = unitPoint.XWhole,
										Y = unitPoint.YWhole
									};
									empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
									stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_10) + "+" + empty2);
								}
							}
							else if (leadPoint2.LeadOutLength > 0.0)
							{
								empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
								stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
							}
						}
						stringBuilder_.AppendLine("8");
					}
				}
				else
				{
					if (leadPoint2.LeadInObject.ShapeParam.Bevel != null && !leadPoint2.LeadInObject.ShapeParam.Bevel.IsTemp)
					{
						double_4 = leadPoint2.LeadInObject.ShapeParam.Bevel.FeedRate;
						smethod_9(double_3, double_4, ref stringBuilder_);
						if (double_4 > 0.0)
						{
							double_3 = double_4;
						}
					}
					else
					{
						double_4 = num;
						smethod_9(double_3, double_4, ref stringBuilder_);
						if (double_4 > 0.0)
						{
							double_3 = double_4;
						}
					}
					stringBuilder_.AppendLine("5");
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder_.AppendLine("78");
					}
					unitPoint = new UnitPoint(double_, double_2);
					stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2));
					IBevel bevel = ((leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel);
					if (bevel != null && leadPoint2.IsBevelPiercing)
					{
						double cAxisStartAngle2 = bevel.CAxisStartAngle;
						double num2 = ((bevelCuttingType == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
						string text3 = ((cAxisStartAngle2 >= 0.0) ? ("+" + cAxisStartAngle2) : cAxisStartAngle2.ToString());
						string text4 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
						string value7 = "+0+0#" + text3 + text4.ToString();
						stringBuilder_.AppendLine(value7);
					}
					stringBuilder_.AppendLine("6");
					if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
					{
						stringBuilder_.AppendLine("9");
					}
					else
					{
						stringBuilder_.AppendLine("7");
					}
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder_.AppendLine("77");
					}
					string empty3 = string.Empty;
					UnitPoint unitPoint_11 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
					double num3 = 0.0;
					double num4 = 0.0;
					double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
					double double_9 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
					if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (method_14(leadPoint2.LeadInObject))
							{
								UnitPoint unitPoint_12 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty3 = smethod_17(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
								empty2 = smethod_15(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty3);
								stringBuilder_.AppendLine(smethod_6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_12) + "+" + empty2);
							}
						}
						else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
						{
							empty3 = smethod_17(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
							empty2 = smethod_15(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_14(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_13 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty3 = smethod_17(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
							empty2 = smethod_15(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							stringBuilder_.AppendLine(smethod_6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_13) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
					{
						empty3 = smethod_17(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
						empty2 = smethod_15(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty3);
						stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					List<IDrawObject> drawObjects = leadPoint2.DrawObjects;
					bool flag5 = false;
					bool bool_ = true;
					List<IDrawObject> middleLoopObjects = LoopHelper.GetMiddleLoopObjects(drawObjects);
					if (middleLoopObjects == null || middleLoopObjects.Count == 0)
					{
						bool_ = false;
					}
					IDrawObject drawObject5 = null;
					bool flag6 = false;
					for (int m = 0; m < drawObjects.Count; m++)
					{
						IDrawObject drawObject6 = drawObjects[m];
						num3 = double_5;
						num4 = double_9;
						double_5 = drawObject6.ShapeParam.Bevel.CAxisStartAngle;
						double_9 = drawObject6.ShapeParam.Bevel.CAxisEndAngle;
						string value8 = string.Empty;
						if (m > 0)
						{
							drawObject5 = drawObjects[m - 1];
							if (flag && drawObject5.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
							{
								if (drawObject6.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
								{
									if (m + 1 < drawObjects.Count && drawObject5.ObjectType == CommonEnums.eShape.Line)
									{
										if (drawObject6.ObjectType != CommonEnums.eShape.Line)
										{
											value8 = "78";
										}
										else
										{
											IDrawObject drawObject7 = drawObjects[m + 1];
											if (drawObject7.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
											{
												LineParameter lineParameter4 = drawObject5.ShapeParam as LineParameter;
												LineParameter lineParameter5 = drawObject6.ShapeParam as LineParameter;
												LineParameter lineParameter6 = drawObject7.ShapeParam as LineParameter;
												if (!lineParameter5.Angle.EqualsInPrecision4(lineParameter4.Angle) && !lineParameter5.Angle.EqualsInPrecision4(lineParameter6.Angle))
												{
													value8 = "78";
												}
											}
										}
									}
								}
								else
								{
									value8 = "77";
								}
							}
							if (drawObject5 != null && drawObject5.ObjectType == CommonEnums.eShape.Line)
							{
								flag6 = true;
							}
							else
							{
								flag6 = false;
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
						}
						switch (drawObject6.ObjectType)
						{
						case CommonEnums.eShape.Curve:
						{
							CurveTool curveTool2 = (CurveTool)drawObject6;
							if (!smethod_7(curveTool2.CurveParam.StartPoint, unitPoint))
							{
								if (drawObject5 == null && m == 0)
								{
									empty3 = smethod_17(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_18(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
									stringBuilder_.AppendLine(smethod_6(curveTool2.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
									if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_.AppendLine(value8);
									}
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_9(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_9(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_17(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_18(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
									if (flag5 = smethod_20(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_.AppendLine(value4);
									}
									stringBuilder_.AppendLine(smethod_6(curveTool2.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
									if (flag5)
									{
										flag5 = false;
										stringBuilder_.AppendLine(value5);
									}
									if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_.AppendLine(value8);
									}
								}
							}
							if (flag6)
							{
								flag6 = false;
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
							UnitPoint unitPoint_15 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty3 = smethod_17(curveTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_18(curveTool2, double_5, double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							if (flag5 = smethod_20(curveTool2, middleLoopObjects, bool_))
							{
								stringBuilder_.AppendLine(value4);
							}
							stringBuilder_.AppendLine(smethod_6(curveTool2.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(curveTool2.CurveParam.CenterPoint, ref unitPoint_15) + ((curveTool2.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							if (flag5)
							{
								flag5 = false;
								stringBuilder_.AppendLine(value5);
							}
							continue;
						}
						case CommonEnums.eShape.Circle:
						{
							CircleTool circleTool2 = (CircleTool)drawObject6;
							unitPoint_11 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
							empty3 = smethod_17(circleTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_19(circleTool2.ShapeParam.Bevel, double_5, double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							stringBuilder_.AppendLine(smethod_6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + empty2);
							UnitPoint unitPoint3 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty3 = smethod_17(circleTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_18(circleTool2, double_5, double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							stringBuilder_.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool2.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
							unitPoint = unitPoint3;
							continue;
						}
						case CommonEnums.eShape.Arc:
						{
							ArcTool arcTool2 = (ArcTool)drawObject6;
							if (!smethod_7(arcTool2.ArcParam.StartPoint, unitPoint))
							{
								if (drawObject5 == null && m == 0)
								{
									empty3 = smethod_17(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_18(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
									stringBuilder_.AppendLine(smethod_6(arcTool2.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
									if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_.AppendLine(value8);
									}
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_9(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_9(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_17(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_18(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
									if (flag5 = smethod_20(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_.AppendLine(value4);
									}
									stringBuilder_.AppendLine(smethod_6(arcTool2.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
									if (flag5)
									{
										flag5 = false;
										stringBuilder_.AppendLine(value5);
									}
									if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_.AppendLine(value8);
									}
								}
							}
							if (flag6)
							{
								flag6 = false;
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
							UnitPoint unitPoint_14 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty3 = smethod_17(arcTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_18(arcTool2, double_5, double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							if (flag5 = smethod_20(arcTool2, middleLoopObjects, bool_))
							{
								stringBuilder_.AppendLine(value4);
							}
							stringBuilder_.AppendLine(smethod_6(arcTool2.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(arcTool2.ArcParam.CenterPoint, ref unitPoint_14) + ((arcTool2.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							if (flag5)
							{
								flag5 = false;
								stringBuilder_.AppendLine(value5);
							}
							continue;
						}
						}
						UnitPoint[] polylinePoints3 = drawObject6.GetPolylinePoints(isAllPoints: true);
						for (int n = 0; n < polylinePoints3.Length - 1; n++)
						{
							if (smethod_7(polylinePoints3[n], unitPoint))
							{
								continue;
							}
							if (n == 0)
							{
								if (drawObject5 == null)
								{
									empty3 = smethod_17(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_18(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_9(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_9(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_17(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_18(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
									if (flag5 = smethod_20(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_.AppendLine(value4);
									}
								}
							}
							else
							{
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_9(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								empty3 = smethod_17(drawObject6, num3, num4, bevelCuttingType);
								empty2 = smethod_19(drawObject6.ShapeParam.Bevel, num3, num4, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty3);
								if (flag5 = smethod_20(drawObject6, middleLoopObjects, bool_))
								{
									stringBuilder_.AppendLine(value4);
								}
							}
							stringBuilder_.AppendLine(smethod_6(polylinePoints3[n], ref unitPoint, ref double_, ref double_2) + empty2);
							if (flag5)
							{
								flag5 = false;
								stringBuilder_.AppendLine(value5);
							}
						}
						if (!string.IsNullOrEmpty(value8) && configuration.BevelSetting.HeightControl)
						{
							stringBuilder_.AppendLine(value8);
						}
						if (m != drawObjects.Count - 1 || smethod_7(polylinePoints3[polylinePoints3.Length - 1], unitPoint))
						{
							continue;
						}
						if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
						{
							double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
							smethod_9(double_3, double_4, ref stringBuilder_);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
						else
						{
							double_4 = num;
							smethod_9(double_3, double_4, ref stringBuilder_);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
						empty2 = smethod_19(drawObject6.ShapeParam.Bevel, double_5, double_9, bevelCuttingType);
						empty3 = smethod_17(drawObject6, double_5, double_9, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty3);
						if (flag5 = smethod_20(drawObject6, middleLoopObjects, bool_))
						{
							stringBuilder_.AppendLine(value4);
						}
						stringBuilder_.AppendLine(smethod_6(polylinePoints3[polylinePoints3.Length - 1], ref unitPoint, ref double_, ref double_2) + empty2);
						if (flag5)
						{
							flag5 = false;
							stringBuilder_.AppendLine(value5);
						}
					}
					if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
					{
						stringBuilder_.AppendLine("10");
					}
					else
					{
						UnitPoint unitPoint_16 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape);
						double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
						double_9 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
						if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
						{
							if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
							{
								if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
								{
									if (!smethod_7(unitPoint_16, unitPoint))
									{
										empty2 = smethod_16(unitPoint_16, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
										stringBuilder_.AppendLine(smethod_6(unitPoint_16, ref unitPoint, ref double_, ref double_2) + empty2);
									}
									UnitPoint unitPoint_17 = new UnitPoint
									{
										X = unitPoint.XWhole,
										Y = unitPoint.YWhole
									};
									empty3 = smethod_17(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
									empty2 = smethod_15(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
									stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_17) + "+" + empty2);
								}
							}
							else if (leadPoint2.LeadOutLength > 0.0)
							{
								empty3 = smethod_17(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
								empty2 = smethod_15(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty3);
								stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
							}
						}
						else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
							{
								if (!smethod_7(unitPoint_16, unitPoint))
								{
									empty2 = smethod_16(unitPoint_16, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
									stringBuilder_.AppendLine(smethod_6(unitPoint_16, ref unitPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_18 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty3 = smethod_17(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
								empty2 = smethod_15(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty3);
								stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_18) + "+" + empty2);
							}
						}
						else if (leadPoint2.LeadOutLength > 0.0)
						{
							empty3 = smethod_17(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
							empty2 = smethod_15(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
						}
						stringBuilder_.AppendLine("8");
					}
				}
			}
			else
			{
				double_4 = leadPoint2.DrawObjects.First().ShapeParam.Bevel.FeedRate;
				smethod_9(double_3, double_4, ref stringBuilder_);
				if (double_4 > 0.0)
				{
					double_3 = double_4;
				}
				stringBuilder_.AppendLine("5");
				if (configuration.BevelSetting.HeightControl)
				{
					stringBuilder_.AppendLine("78");
				}
				unitPoint = new UnitPoint(double_, double_2);
				empty2 = smethod_14(leadPoint2.LeadInPoint, unitPoint, new BevelVGroove(), ref double_5, bevelCuttingType);
				stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
				IBevel bevel2 = ((leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel);
				if (bevel2 != null && leadPoint2.IsBevelPiercing)
				{
					double cAxisStartAngle3 = bevel2.CAxisStartAngle;
					double num5 = ((bevelCuttingType == BevelCuttingType.Top) ? bevel2.TopAngle : bevel2.BottomAngle);
					string text5 = ((cAxisStartAngle3 >= 0.0) ? ("+" + cAxisStartAngle3) : cAxisStartAngle3.ToString());
					string text6 = ((num5 >= 0.0) ? ("+" + num5) : num5.ToString());
					string value9 = "+0+0#" + text5 + text6.ToString();
					stringBuilder_.AppendLine(value9);
				}
				stringBuilder_.AppendLine("6");
				if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
				{
					stringBuilder_.AppendLine("9");
				}
				else
				{
					stringBuilder_.AppendLine("7");
				}
				if (configuration.BevelSetting.HeightControl)
				{
					stringBuilder_.AppendLine("77");
				}
				string empty4 = string.Empty;
				UnitPoint unitPoint_19 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
				double num6 = 0.0;
				double num7 = 0.0;
				double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
				double double_10 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
				if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
				{
					if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_14(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_20 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty4 = smethod_12(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty4);
							stringBuilder_.AppendLine(smethod_6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_20) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
					{
						empty4 = smethod_12(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
						empty2 = smethod_13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
				}
				else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					if (method_14(leadPoint2.LeadInObject))
					{
						UnitPoint unitPoint_21 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						empty4 = smethod_12(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
						empty2 = smethod_13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						stringBuilder_.AppendLine(smethod_6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_21) + "+" + empty2);
					}
				}
				else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
				{
					empty4 = smethod_12(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
					empty2 = smethod_13(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
					smethod_8(ref stringBuilder_, empty4);
					stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
				}
				List<IDrawObject> drawObjects2 = leadPoint2.DrawObjects;
				bool flag7 = false;
				bool bool_2 = true;
				List<IDrawObject> middleLoopObjects2 = LoopHelper.GetMiddleLoopObjects(drawObjects2);
				if (middleLoopObjects2 == null || middleLoopObjects2.Count == 0)
				{
					bool_2 = false;
				}
				IDrawObject drawObject8 = null;
				for (int num8 = 0; num8 < drawObjects2.Count; num8++)
				{
					IDrawObject drawObject9 = drawObjects2[num8];
					num6 = double_5;
					num7 = double_10;
					double_5 = drawObject9.ShapeParam.Bevel.CAxisStartAngle;
					double_10 = drawObject9.ShapeParam.Bevel.CAxisEndAngle;
					string value10 = string.Empty;
					if (num8 > 0)
					{
						drawObject8 = drawObjects2[num8 - 1];
						if (flag && drawObject8.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
						{
							if (drawObject9.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
							{
								if (num8 + 1 < drawObjects2.Count && drawObject8.ObjectType == CommonEnums.eShape.Line)
								{
									if (drawObject9.ObjectType != CommonEnums.eShape.Line)
									{
										value10 = "78";
									}
									else
									{
										IDrawObject drawObject10 = drawObjects2[num8 + 1];
										if (drawObject10.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
										{
											LineParameter lineParameter7 = drawObject8.ShapeParam as LineParameter;
											LineParameter lineParameter8 = drawObject9.ShapeParam as LineParameter;
											LineParameter lineParameter9 = drawObject10.ShapeParam as LineParameter;
											if (!lineParameter8.Angle.EqualsInPrecision4(lineParameter7.Angle) && !lineParameter8.Angle.EqualsInPrecision4(lineParameter9.Angle))
											{
												value10 = "78";
											}
										}
									}
								}
							}
							else
							{
								value10 = "77";
							}
						}
					}
					switch (drawObject9.ObjectType)
					{
					case CommonEnums.eShape.Curve:
					{
						CurveTool curveTool3 = (CurveTool)drawObject9;
						if (!smethod_7(curveTool3.CurveParam.StartPoint, unitPoint))
						{
							if (drawObject8 == null && num8 == 0)
							{
								empty4 = smethod_12(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								empty2 = smethod_10(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty4);
								stringBuilder_.AppendLine(smethod_6(curveTool3.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_.AppendLine(value10);
								}
							}
							else
							{
								empty4 = smethod_12(drawObject8, num6, num7, bevelCuttingType);
								empty2 = smethod_10(drawObject8, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty4);
								if (flag7 = smethod_20(drawObject8, middleLoopObjects2, bool_2))
								{
									stringBuilder_.AppendLine(value4);
								}
								stringBuilder_.AppendLine(smethod_6(curveTool3.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (flag7)
								{
									flag7 = false;
									stringBuilder_.AppendLine(value5);
								}
								if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_.AppendLine(value10);
								}
							}
						}
						UnitPoint unitPoint_23 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						empty4 = smethod_12(curveTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_10(curveTool3, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						if (flag7 = smethod_20(curveTool3, middleLoopObjects2, bool_2))
						{
							stringBuilder_.AppendLine(value4);
						}
						stringBuilder_.AppendLine(smethod_6(curveTool3.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(curveTool3.CurveParam.CenterPoint, ref unitPoint_23) + ((curveTool3.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
						if (flag7)
						{
							flag7 = false;
							stringBuilder_.AppendLine(value5);
						}
						continue;
					}
					case CommonEnums.eShape.Circle:
					{
						CircleTool circleTool3 = (CircleTool)drawObject9;
						unitPoint_19 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
						empty4 = smethod_12(circleTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_11(circleTool3.ShapeParam.Bevel, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						stringBuilder_.AppendLine(smethod_6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + empty2);
						UnitPoint unitPoint4 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						empty4 = smethod_12(circleTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_10(circleTool3, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						stringBuilder_.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool3.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
						unitPoint = unitPoint4;
						continue;
					}
					case CommonEnums.eShape.Arc:
					{
						ArcTool arcTool3 = (ArcTool)drawObject9;
						if (!smethod_7(arcTool3.ArcParam.StartPoint, unitPoint))
						{
							if (drawObject8 == null && num8 == 0)
							{
								empty4 = smethod_12(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								empty2 = smethod_10(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty4);
								stringBuilder_.AppendLine(smethod_6(arcTool3.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_.AppendLine(value10);
								}
							}
							else
							{
								empty4 = smethod_12(drawObject8, num6, num7, bevelCuttingType);
								empty2 = smethod_10(drawObject8, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty4);
								if (flag7 = smethod_20(drawObject8, middleLoopObjects2, bool_2))
								{
									stringBuilder_.AppendLine(value4);
								}
								stringBuilder_.AppendLine(smethod_6(arcTool3.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (flag7)
								{
									flag7 = false;
									stringBuilder_.AppendLine(value5);
								}
								if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_.AppendLine(value10);
								}
							}
						}
						UnitPoint unitPoint_22 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						empty4 = smethod_12(arcTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_10(arcTool3, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						if (flag7 = smethod_20(arcTool3, middleLoopObjects2, bool_2))
						{
							stringBuilder_.AppendLine(value4);
						}
						stringBuilder_.AppendLine(smethod_6(arcTool3.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(arcTool3.ArcParam.CenterPoint, ref unitPoint_22) + ((arcTool3.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
						if (flag7)
						{
							flag7 = false;
							stringBuilder_.AppendLine(value5);
						}
						continue;
					}
					}
					UnitPoint[] polylinePoints4 = drawObject9.GetPolylinePoints(isAllPoints: true);
					for (int num9 = 0; num9 < polylinePoints4.Length - 1; num9++)
					{
						if (smethod_7(polylinePoints4[num9], unitPoint))
						{
							continue;
						}
						if (drawObject8 == null && num8 == 0)
						{
							empty4 = smethod_12(drawObject9, num6, num7, bevelCuttingType);
							empty2 = smethod_11(drawObject9.ShapeParam.Bevel, num6, num7, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty4);
							if (flag7 = smethod_20(drawObject8, middleLoopObjects2, bool_2))
							{
								stringBuilder_.AppendLine(value4);
							}
							stringBuilder_.AppendLine(smethod_6(polylinePoints4[num9], ref unitPoint, ref double_, ref double_2) + empty2);
							if (flag7)
							{
								flag7 = false;
								stringBuilder_.AppendLine(value5);
							}
						}
						else
						{
							empty4 = smethod_12(drawObject8, num6, num7, bevelCuttingType);
							empty2 = smethod_11(drawObject8.ShapeParam.Bevel, num6, num7, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty4);
							if (flag7 = smethod_20(drawObject8, middleLoopObjects2, bool_2))
							{
								stringBuilder_.AppendLine(value4);
							}
							stringBuilder_.AppendLine(smethod_6(polylinePoints4[num9], ref unitPoint, ref double_, ref double_2) + empty2);
							if (flag7)
							{
								flag7 = false;
								stringBuilder_.AppendLine(value5);
							}
						}
					}
					if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
					{
						stringBuilder_.AppendLine(value10);
					}
					if (num8 == drawObjects2.Count - 1 && !smethod_7(polylinePoints4[polylinePoints4.Length - 1], unitPoint))
					{
						empty2 = smethod_11(drawObject9.ShapeParam.Bevel, double_5, double_10, bevelCuttingType);
						empty4 = smethod_12(drawObject9, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						if (flag7 = smethod_20(drawObject9, middleLoopObjects2, bool_2))
						{
							stringBuilder_.AppendLine(value4);
						}
						stringBuilder_.AppendLine(smethod_6(polylinePoints4[polylinePoints4.Length - 1], ref unitPoint, ref double_, ref double_2) + empty2);
						if (flag7)
						{
							flag7 = false;
							stringBuilder_.AppendLine(value5);
						}
					}
				}
				if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
				{
					stringBuilder_.AppendLine("10");
				}
				else
				{
					UnitPoint unitPoint_24 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape);
					double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
					double_10 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
					if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
							{
								if (!smethod_7(unitPoint_24, unitPoint))
								{
									empty2 = smethod_14(unitPoint_24, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
									stringBuilder_.AppendLine(smethod_6(unitPoint_24, ref unitPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_25 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty4 = smethod_12(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
								empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty4);
								stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_25) + "+" + empty2);
							}
						}
						else if (leadPoint2.LeadOutLength > 0.0)
						{
							empty4 = smethod_12(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty4);
							stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
						{
							if (!smethod_7(unitPoint_24, unitPoint))
							{
								empty2 = smethod_14(unitPoint_24, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
								stringBuilder_.AppendLine(smethod_6(unitPoint_24, ref unitPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint_26 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty4 = smethod_12(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty4);
							stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_26) + "+" + empty2);
						}
					}
					else if (leadPoint2.LeadOutLength > 0.0)
					{
						empty4 = smethod_12(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
						empty2 = smethod_13(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					stringBuilder_.AppendLine("8");
				}
			}
			leadPoint = leadPoint2;
		}
		using Stream stream = new FileStream(string_3, FileMode.Create);
		if (File.Exists(string_3))
		{
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(stringBuilder_.ToString());
			streamWriter.Close();
		}
		stream.Close();
	}

	private void method_12(string string_3)
	{
		if (camCanvas == null)
		{
			camCanvas = (WPFCamCanvas)CurrentCanvas;
		}
		if (camCanvas.ToolPath.Count <= 0 || camCanvas.CurrentSheetReplicateCount == 0)
		{
			return;
		}
		Configuration configuration = Configuration.GetConfiguration();
		StringBuilder stringBuilder = new StringBuilder();
		string value = string.Empty;
		string value2 = string.Empty;
		string value3 = string.Empty;
		string empty = string.Empty;
		if (configuration.MaterialId > 0)
		{
			MaterialMaster materialMaster = new MaterialMaster();
			value = materialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
		}
		if (configuration.MaterialTypeId > 0)
		{
			MaterialType materialType = new MaterialType();
			value2 = materialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
		}
		if (configuration.MaterialThicknessId > 0)
		{
			MaterialThickness materialThickness = new MaterialThickness();
			value3 = materialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
		}
		empty = configuration.CuttingOffset.ToString();
		stringBuilder.AppendLine("3");
		stringBuilder.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
		stringBuilder.AppendFormat("Sheet {0}X{1}", configuration.SheetWidth, configuration.SheetHeight);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(value);
		stringBuilder.AppendLine(value2);
		stringBuilder.AppendLine(value3);
		stringBuilder.AppendLine(empty);
		if (camCanvas.CurrentSheetReplicateCount > 1)
		{
			stringBuilder.AppendLine("Repeat by " + camCanvas.CurrentSheetReplicateCount + " times");
		}
		stringBuilder.AppendLine("4");
		UnitPoint unitPoint_ = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		UnitPoint unitPoint = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		double double_ = 0.0;
		double double_2 = 0.0;
		List<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(camCanvas.ToolPath);
		string empty2 = string.Empty;
		for (int i = 0; i < leadPointsForExport.Count; i++)
		{
			LeadPoint leadPoint = leadPointsForExport[i];
			if (leadPoint.DrawObjects == null || leadPoint.DrawObjects.Count == 0)
			{
				continue;
			}
			if (leadPoint.CamShape != null)
			{
				stringBuilder.AppendLine("3");
				stringBuilder.AppendLine(leadPoint.CamShape.Id);
				stringBuilder.AppendLine("4");
			}
			if (leadPoint is RemnantLeadPoint)
			{
				LeadPoint leadPoint2 = leadPoint;
				RemnantTool remnantTool = (RemnantTool)leadPoint2.DrawObjects.First();
				stringBuilder.AppendLine("5");
				unitPoint = new UnitPoint(double_, double_2);
				stringBuilder.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2));
				stringBuilder.AppendLine("6");
				stringBuilder.AppendLine("7");
				UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
				for (int j = 0; j < polylinePoints.Length; j++)
				{
					if (!smethod_3(polylinePoints[j], unitPoint))
					{
						stringBuilder.AppendLine(smethod_6(polylinePoints[j], ref unitPoint, ref double_, ref double_2));
					}
				}
				if (!smethod_7(leadPoint2.LeadOutPoint, unitPoint))
				{
					stringBuilder.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2));
				}
				stringBuilder.AppendLine("8");
				continue;
			}
			_ = leadPoint.OriginalDrawObject;
			stringBuilder.AppendLine("5");
			unitPoint = new UnitPoint(double_, double_2);
			stringBuilder.AppendLine(smethod_6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2));
			stringBuilder.AppendLine("6");
			if (leadPoint.OperationMode == CommonEnums.eOperationMode.Marking)
			{
				stringBuilder.AppendLine("9");
			}
			else
			{
				stringBuilder.AppendLine("7");
			}
			UnitPoint unitPoint_2 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape);
			if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
			{
				if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					if (method_14(leadPoint.LeadInObject))
					{
						UnitPoint unitPoint_3 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						stringBuilder.AppendLine(smethod_6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadInArcCenterPoint, ref unitPoint_3) + "+" + empty2);
					}
				}
				else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
				{
					stringBuilder.AppendLine(smethod_6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
				}
			}
			else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
			{
				if (method_14(leadPoint.LeadInObject))
				{
					UnitPoint unitPoint_4 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder.AppendLine(smethod_6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadInArcCenterPoint, ref unitPoint_4) + "+" + empty2);
				}
			}
			else if (!leadPoint.LeadInPoint.EqualsInPrecision4(unitPoint))
			{
				stringBuilder.AppendLine(smethod_6(leadPoint.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
			}
			List<IDrawObject> list_ = leadPoint.DrawObjects;
			ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
			if (leadPoint is MicroJointLeadPoint)
			{
				_ = (leadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
			}
			if (leadPoint is LastCutEdgeLeadPoint)
			{
				_ = (leadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
			}
			for (int k = 0; k < list_.Count; k++)
			{
				IDrawObject drawObject = list_[k];
				if (k > 0)
				{
					_ = list_[k - 1];
				}
				switch (drawObject.ObjectType)
				{
				case CommonEnums.eShape.Curve:
				{
					CurveTool curveTool = (CurveTool)drawObject;
					if (!smethod_7(curveTool.CurveParam.StartPoint, unitPoint))
					{
						stringBuilder.AppendLine(smethod_6(curveTool.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					UnitPoint unitPoint_7 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder.AppendLine(smethod_6(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
					continue;
				}
				case CommonEnums.eShape.Circle:
				{
					CircleTool circleTool = (CircleTool)drawObject;
					UnitPoint unitPoint_6 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape);
					if (!smethod_7(unitPoint_6, unitPoint))
					{
						stringBuilder.AppendLine(smethod_6(unitPoint_6, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					UnitPoint unitPoint2 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
					unitPoint = unitPoint2;
					continue;
				}
				case CommonEnums.eShape.Arc:
				{
					ArcTool arcTool = (ArcTool)drawObject;
					if (!smethod_7(arcTool.ArcParam.StartPoint, unitPoint))
					{
						stringBuilder.AppendLine(smethod_6(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					UnitPoint unitPoint_5 = new UnitPoint
					{
						X = unitPoint.XWhole,
						Y = unitPoint.YWhole
					};
					stringBuilder.AppendLine(smethod_6(arcTool.ArcParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
					continue;
				}
				}
				UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
				for (int l = 0; l < polylinePoints2.Length - 1; l++)
				{
					if (!smethod_7(polylinePoints2[l], unitPoint))
					{
						stringBuilder.AppendLine(smethod_6(polylinePoints2[l], ref unitPoint, ref double_, ref double_2) + empty2);
					}
				}
				if (k == list_.Count - 1 && !smethod_7(polylinePoints2[polylinePoints2.Length - 1], unitPoint))
				{
					stringBuilder.AppendLine(smethod_6(polylinePoints2[polylinePoints2.Length - 1], ref unitPoint, ref double_, ref double_2) + empty2);
				}
			}
			if (leadPoint.OperationMode == CommonEnums.eOperationMode.Marking)
			{
				stringBuilder.AppendLine("10");
				continue;
			}
			if (!(leadPoint is MarkingShapeLeadPoint) && !(leadPoint is OpenShapeLeadPoint))
			{
				UnitPoint unitPoint_8 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape);
				if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
				{
					if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
						{
							if (!smethod_7(unitPoint_8, unitPoint))
							{
								stringBuilder.AppendLine(smethod_6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint_9 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							stringBuilder.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_9) + "+" + empty2);
						}
					}
					else if (leadPoint.LeadOutLength > 0.0)
					{
						stringBuilder.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
				}
				else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
					{
						if (!smethod_7(unitPoint_8, unitPoint))
						{
							stringBuilder.AppendLine(smethod_6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
						}
						UnitPoint unitPoint_10 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						stringBuilder.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_10) + "+" + empty2);
					}
				}
				else if (leadPoint.LeadOutLength > 0.0)
				{
					stringBuilder.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
				}
			}
			stringBuilder.AppendLine("8");
		}
		using Stream stream = new FileStream(string_3, FileMode.Create);
		if (File.Exists(string_3))
		{
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(stringBuilder.ToString());
			streamWriter.Close();
		}
		stream.Close();
	}

	public void IsESSICodeFileValid(string string_3)
	{
		method_13(string_3);
	}

	private void method_13(string string_3)
	{
		if (string.IsNullOrEmpty(string_3) || !File.Exists(string_3))
		{
			return;
		}
		List<int> list = new List<int>();
		using (StreamReader streamReader = new StreamReader(string_3))
		{
			int num = 1;
			int num2 = -1;
			int num3 = -1;
			while (!streamReader.EndOfStream)
			{
				string text = streamReader.ReadLine();
				if (text == null)
				{
					break;
				}
				switch (text.Trim())
				{
				case "6":
				case "8":
				case "10":
					num3 = num;
					break;
				case "5":
				case "7":
				case "9":
					num2 = num;
					break;
				}
				if (num2 != -1 && num3 != -1)
				{
					int num4 = num3 - num2;
					if (num4 <= 1)
					{
						list.Add(num2);
					}
					num2 = -1;
					num3 = -1;
				}
				num++;
			}
		}
		if (list != null && list.Count > 0)
		{
			Common.ShowMessage(string.Format("Invalid codes found at line no(s): {0}", string.Join(",", list)), "Invalid ESSI Codes");
		}
	}

	private static void smethod_9(double double_0, double double_1, ref StringBuilder stringBuilder_0)
	{
		if (double_1 != double_0 && !(double_1 < 1.0))
		{
			stringBuilder_0.AppendLine("39");
			stringBuilder_0.AppendLine(double_1.ToString());
		}
	}

	private static string smethod_10(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
		{
			string result = string_0;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double num = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			if (bevel != null && num != 0.0)
			{
				double num2 = 0.0;
				if (idrawObject_0 is CircleTool)
				{
					num2 = double_1;
				}
				else if (idrawObject_0 is ArcTool)
				{
					num2 = double_1;
				}
				else
				{
					num2 = ((!(idrawObject_0 is CurveTool)) ? double_1 : double_1);
				}
				double num3 = num;
				string text = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
				string text2 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				result = "#" + text + text2.ToString();
			}
			return result;
		}
		return string_0;
	}

	private static string smethod_11(IBevel ibevel_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (bevelCuttingType_0 != BevelCuttingType.Side && ibevel_0 != null)
		{
			double num = ((bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle);
			string result = string_0;
			if (ibevel_0 != null && num != 0.0)
			{
				double num2 = double_1;
				double num3 = num;
				string text = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
				string text2 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				result = "#" + text + text2.ToString();
			}
			return result;
		}
		return string_0;
	}

	private static string smethod_12(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
		{
			string text = "+0+0";
			string text2 = string_0;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double num = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			if (bevel != null && num != 0.0)
			{
				double num2 = 0.0;
				if (idrawObject_0 is CircleTool)
				{
					num2 = double_0;
				}
				else if (idrawObject_0 is ArcTool)
				{
					num2 = double_0;
				}
				else
				{
					num2 = ((!(idrawObject_0 is CurveTool)) ? double_0 : double_0);
				}
				double num3 = num;
				string text3 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
				string text4 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				text2 = "#" + text3 + text4.ToString();
			}
			if (!(text2 == string.Empty))
			{
				return text + text2;
			}
			return text2;
		}
		return string.Empty;
	}

	private static string smethod_13(UnitPoint unitPoint_1, UnitPoint unitPoint_2, IDrawObject idrawObject_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
		{
			string result = string_0;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double num = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			if (bevel != null && num != 0.0)
			{
				double num2 = 0.0;
				if (idrawObject_0 is CircleTool)
				{
					num2 = double_0 + 360.0;
				}
				else if (idrawObject_0 is ArcTool)
				{
					double endAngle = (idrawObject_0.ShapeParam as ArcParameter).EndAngle;
					num2 = double_0 + endAngle;
				}
				else if (idrawObject_0 is CurveTool)
				{
					double endAngle2 = (idrawObject_0.ShapeParam as CurveParameter).EndAngle;
					num2 = double_0 + endAngle2;
				}
				else
				{
					num2 = LineHelper.LineAngle(unitPoint_2, unitPoint_1);
					if (bevelCuttingType_0 == BevelCuttingType.Top)
					{
						num2 = (num2 + 180.0) % 360.0;
					}
					else
					{
						num2 %= 360.0;
					}
				}
				num2 = double_0;
				double num3 = num;
				string text = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
				string text2 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				result = "#" + text + text2.ToString();
			}
			return result;
		}
		return string_0;
	}

	private static string smethod_14(UnitPoint unitPoint_1, UnitPoint unitPoint_2, IBevel ibevel_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
	{
		if (bevelCuttingType_0 != BevelCuttingType.Side && ibevel_0 != null)
		{
			double num = ((bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle);
			string result = string_0;
			if (ibevel_0 != null && num != 0.0)
			{
				double num2 = double_0;
				double num3 = num;
				string text = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
				string text2 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				result = "#" + text + text2.ToString();
			}
			return result;
		}
		return string_0;
	}

	private static string smethod_15(UnitPoint unitPoint_1, UnitPoint unitPoint_2, IDrawObject idrawObject_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
		{
			if (idrawObject_0.ShapeParam.Bevel.TopAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
			{
				double num = 0.0;
				string text = "+" + double_0;
				string text2 = "+" + num;
				return "#" + text + text2.ToString();
			}
			BevelCuttingType transitType = LeadPoint.GetTransitType(idrawObject_0);
			if (transitType == BevelCuttingType.Side)
			{
				return string_0;
			}
			bevelCuttingType_0 = transitType;
			string result = string_0;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double num2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			if (bevel != null && num2 != 0.0)
			{
				double num3 = double_0;
				double num4 = num2;
				string text3 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				string text4 = ((num4 >= 0.0) ? ("+" + num4) : num4.ToString());
				result = "#" + text3 + text4.ToString();
			}
			return result;
		}
		return string_0;
	}

	private static string smethod_16(UnitPoint unitPoint_1, UnitPoint unitPoint_2, IBevel ibevel_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
	{
		if (ibevel_0 == null)
		{
			return string_0;
		}
		if (ibevel_0.TopAngle == 0.0 && ibevel_0.TopHeight == 0.0 && ibevel_0.BottomAngle == 0.0 && ibevel_0.BottomHeight == 0.0)
		{
			double num = 0.0;
			string text = "+" + double_0;
			string text2 = "+" + num;
			return "#" + text + text2.ToString();
		}
		BevelCuttingType transitType = LeadPoint.GetTransitType(ibevel_0);
		if (transitType == BevelCuttingType.Side)
		{
			return string_0;
		}
		bevelCuttingType_0 = transitType;
		double num2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle);
		string result = string_0;
		if (ibevel_0 != null && num2 != 0.0)
		{
			double num3 = double_0;
			double num4 = num2;
			string text3 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
			string text4 = ((num4 >= 0.0) ? ("+" + num4) : num4.ToString());
			result = "#" + text3 + text4.ToString();
		}
		return result;
	}

	private static string smethod_17(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
		{
			string text = "+0+0";
			string result = text + string_0;
			if (idrawObject_0.ShapeParam.Bevel.TopAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
			{
				double num = 0.0;
				string text2 = "+" + double_0;
				string text3 = "+" + num;
				string text4 = "#" + text2 + text3.ToString();
				return text + text4;
			}
			BevelCuttingType transitType = LeadPoint.GetTransitType(idrawObject_0);
			if (transitType == BevelCuttingType.Side)
			{
				return result;
			}
			bevelCuttingType_0 = transitType;
			string text5 = string_0;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double num2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			if (bevel != null && num2 != 0.0)
			{
				double num3 = 0.0;
				if (idrawObject_0 is CircleTool)
				{
					num3 = double_0;
				}
				else if (idrawObject_0 is ArcTool)
				{
					num3 = double_0;
				}
				else
				{
					num3 = ((!(idrawObject_0 is CurveTool)) ? double_0 : double_0);
				}
				double num4 = num2;
				string text6 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				string text7 = ((num4 >= 0.0) ? ("+" + num4) : num4.ToString());
				text5 = "#" + text6 + text7.ToString();
			}
			if (!(text5 == string.Empty))
			{
				return text + text5;
			}
			return text5;
		}
		return string.Empty;
	}

	private static string smethod_18(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
		{
			if (idrawObject_0.ShapeParam.Bevel.TopAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
			{
				double num = 0.0;
				string text = "+" + double_1;
				string text2 = "+" + num;
				return "#" + text + text2.ToString();
			}
			BevelCuttingType transitType = LeadPoint.GetTransitType(idrawObject_0);
			if (transitType == BevelCuttingType.Side)
			{
				return string_0;
			}
			bevelCuttingType_0 = transitType;
			string result = string_0;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double num2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			if (bevel != null && num2 != 0.0)
			{
				double num3 = 0.0;
				if (idrawObject_0 is CircleTool)
				{
					num3 = double_1;
				}
				else if (idrawObject_0 is ArcTool)
				{
					num3 = double_1;
				}
				else
				{
					num3 = ((!(idrawObject_0 is CurveTool)) ? double_1 : double_1);
				}
				double num4 = num2;
				string text3 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				string text4 = ((num4 >= 0.0) ? ("+" + num4) : num4.ToString());
				result = "#" + text3 + text4.ToString();
			}
			return result;
		}
		return string_0;
	}

	private static string smethod_19(IBevel ibevel_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (ibevel_0 == null)
		{
			return string_0;
		}
		if (ibevel_0.TopAngle == 0.0 && ibevel_0.TopHeight == 0.0 && ibevel_0.BottomAngle == 0.0 && ibevel_0.BottomHeight == 0.0)
		{
			double num = 0.0;
			string text = "+" + double_1;
			string text2 = "+" + num;
			return "#" + text + text2.ToString();
		}
		BevelCuttingType transitType = LeadPoint.GetTransitType(ibevel_0);
		if (transitType == BevelCuttingType.Side)
		{
			return string_0;
		}
		bevelCuttingType_0 = transitType;
		double num2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle);
		string result = string_0;
		if (ibevel_0 != null && num2 != 0.0)
		{
			double num3 = double_1;
			double num4 = num2;
			string text3 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
			string text4 = ((num4 >= 0.0) ? ("+" + num4) : num4.ToString());
			result = "#" + text3 + text4.ToString();
		}
		return result;
	}

	private static bool smethod_20(IDrawObject idrawObject_0, List<IDrawObject> list_0, bool bool_5)
	{
		if (!bool_5)
		{
			return false;
		}
		if (idrawObject_0 != null && list_0 != null)
		{
			if (!list_0.Contains(idrawObject_0))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private static void smethod_21(ref string string_3)
	{
	}

	private bool method_14(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return false;
		}
		double num = ShapeHelper.smethod_86(idrawObject_0);
		if (num != -1.0 && !num.EqualsInPrecision4(0.0))
		{
			return true;
		}
		return false;
	}

	private bool method_15()
	{
		if (CurrentCanvas == null)
		{
			return false;
		}
		if (!(CurrentCanvas is WPFCamCanvas wPFCamCanvas))
		{
			return false;
		}
		List<CAMShapeTool> currentCamShapes = wPFCamCanvas.GetCurrentCamShapes();
		if (currentCamShapes == null)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < currentCamShapes.Count)
			{
				CAMShapeTool cAMShapeTool = currentCamShapes[num];
				if (cAMShapeTool != null && BevelShapeHelper.HasAnyBevelCloseShape(cAMShapeTool))
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private void method_16(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0)
	{
		wpfcamCanvas_0.ClearAll();
		wpfcamCanvas_0.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
		wpfcamCanvas_0.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
		wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
		wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
		wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
		camCanvas.RebuildCanvasGeometry();
	}
}
