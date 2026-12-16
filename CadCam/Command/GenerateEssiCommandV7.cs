using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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
using SteelsCAM.CadCam.ImportExport;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.Data;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class GenerateEssiCommandV7 : GenerateFileBaseCommand
{
	[CompilerGenerated]
	private sealed class Class1010
	{
		public Configuration configuration_0;

		public string[] string_0;

		public string string_1;

		public GenerateEssiCommandV7 generateEssiCommandV7_0;

		public string string_2;

		public void method_0(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0)
		{
			if (bool_0)
			{
				SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
				generateEssiCommandV7_0.camCanvas.RebuildCanvasGeometry();
			}
			string_1 = generateEssiCommandV7_0.GenerateFileNameToSave(wpfcamCanvas_0, string_2, int_0, bool_0, generateEssiCommandV7_0.CurrentFileExtension.ToLower(), sheetInfo_0);
			if (!string.IsNullOrEmpty(string_1))
			{
				generateEssiCommandV7_0.ExportDirectory = Path.GetDirectoryName(string_1);
				if (configuration_0.RoundESSI)
				{
					generateEssiCommandV7_0.method_6(string_1);
				}
				else
				{
					generateEssiCommandV7_0.method_7(string_1);
				}
			}
			string_0[int_0] = string_1;
		}
	}

	public const double CAngleDifferencePositionCode = 1.2;

	private WPFCamCanvas camCanvas;

	private static string string_3 = string.Empty;

	[CompilerGenerated]
	private bool bool_4;

	[CompilerGenerated]
	private DataTable dataTable_0;

	[CompilerGenerated]
	private static Func<string, bool> func_1;

	[CompilerGenerated]
	private static Func<string, bool> func_2;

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

	public DataTable MaterialThicknessDetails
	{
		[CompilerGenerated]
		get
		{
			return dataTable_0;
		}
		[CompilerGenerated]
		set
		{
			dataTable_0 = value;
		}
	}

	public GenerateEssiCommandV7()
	{
		CurrentFileExtension = ".MPG".ToLower().Substring(1);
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
					method_5();
				}
			}
			else if (ExportEssiOnly)
			{
				method_3();
			}
			else
			{
				method_2();
			}
			CurrentCanvas.EnableMouseMove();
		}
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas != null && CurrentCanvas is WPFCamCanvas)
		{
			return (CurrentCanvas as WPFCamCanvas).ToolPath.Count > 1;
		}
		return false;
	}

	private void method_2()
	{
		camCanvas.NewDrawingObject = null;
		camCanvas.MCommandHelper.HandleCancelMove();
		Configuration configuration = Configuration.GetConfiguration();
		_ = configuration.PdfExportSettings.FileNamePrefix;
		string exportDirectory = ExportDirectory;
		string exportFileNameOnly = ExportFileNameOnly;
		StockHelper.UpdateSheetStock(camCanvas, bool_0: false);
		List<string> list = method_4(exportDirectory, exportFileNameOnly);
		if (!list.All((string string_4) => string.IsNullOrEmpty(string_4)))
		{
			camCanvas.DataModel.RemoveSelectedObjects();
			camCanvas.SetFitToScreen();
			string name = camCanvas.SelectedPanel.Name;
			exportFileNameOnly = list.First((string string_4) => !string.IsNullOrEmpty(string_4));
			string text = Path.Combine(exportDirectory, FileManager.GetFileNameWithoutExtension(exportFileNameOnly) + ".pdf");
			bool reportSaved = ReportHelper.CreateSheetReport(name, text, camCanvas, list, configuration.PdfExportSettings, configuration.ExcelExportSettings);
			Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
			DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage(reportSaved ? "FILES_SAVED" : "MPG_SAVED_PDF_FAILED"),
				string.Empty, MessageBoxButtons.Ok, reportSaved ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
		}
	}

	private void method_3()
	{
		camCanvas.NewDrawingObject = null;
		camCanvas.MCommandHelper.HandleCancelMove();
		Configuration.GetConfiguration();
		string exportDirectory = ExportDirectory;
		string exportFileNameOnly = ExportFileNameOnly;
		method_4(exportDirectory, exportFileNameOnly);
		Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
		DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
	}

	private List<string> method_4(string string_4, string string_5)
	{
		Configuration configuration_0 = Configuration.GetConfiguration();
		camCanvas.SaveShapesToMultiSheetDirectory();
		configuration_0.RoundESSI = false;
		_ = configuration_0.PdfExportSettings.FileNamePrefix;
		string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration_0, CommonEnums.FileExtension.ESSI);
		fileNameSuggestion.ToUpper().Equals(string_5.Trim().ToUpper());
		string[] string_6 = new string[camCanvas.MultiSheetFileNames.Count];
		string string_7 = string.Empty;
		SheetHelper.ExecuteOnSheetsInSquence(camCanvas, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0) =>
		{
			if (bool_0)
			{
				SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
				camCanvas.RebuildCanvasGeometry();
			}
			string_7 = GenerateFileNameToSave(wpfcamCanvas_0, string_5, int_0, bool_0, CurrentFileExtension.ToLower(), sheetInfo_0);
			if (!string.IsNullOrEmpty(string_7))
			{
				ExportDirectory = Path.GetDirectoryName(string_7);
				if (configuration_0.RoundESSI)
				{
					method_6(string_7);
				}
				else
				{
					method_7(string_7);
				}
			}
			string_6[int_0] = string_7;
		}, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_1) =>
		{
			wpfcamCanvas_0.ClearAll();
			SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
			camCanvas.RebuildCanvasGeometry();
		}, bool_0: true);
		UpdateFileCounterV7(string_7, string_6.Length, configuration_0, bool_4: false);
		Configuration.Save(configuration_0);
		Configuration.ReadAndUpdateLastJobConfig();
		return string_6.ToList();
	}

	private void method_5()
	{
		Configuration configuration = Configuration.GetConfiguration();
		string exportDirectory = ExportDirectory;
		string exportFileNameOnly = ExportFileNameOnly;
		string string_ = Path.Combine(exportDirectory, exportFileNameOnly);
		if (configuration.RoundESSI)
		{
			method_6(string_);
		}
		else
		{
			method_7(string_);
		}
		Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
		DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
	}

	private void method_6(string string_4)
	{
		GenerateEssiCommandV7 generateEssiCommandV = new GenerateEssiCommandV7();
		generateEssiCommandV.CurrentCanvas = camCanvas;
		generateEssiCommandV.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(string_4);
	}

	private void method_7(string string_4)
	{
		GenerateEssiCommandV7 generateEssiCommandV = new GenerateEssiCommandV7();
		generateEssiCommandV.CurrentCanvas = camCanvas;
		generateEssiCommandV.GenerateEssiCodeAsPerV6OrV7(string_4);
	}

	public void GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(string string_4)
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
		using Stream stream = new FileStream(string_4, FileMode.Create);
		if (File.Exists(string_4))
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

	private static void smethod_8(ref StringBuilder stringBuilder_0, string string_4)
	{
	}

	private static bool smethod_9(ref StringBuilder stringBuilder_0, string string_4)
	{
		if (!string.IsNullOrEmpty(string_4) && !string.IsNullOrWhiteSpace(string_4))
		{
			string text = "+0+0#+0+0";
			if (string_4 == text)
			{
				return false;
			}
			stringBuilder_0.AppendLine(string_4);
			return true;
		}
		return false;
	}

	private static string smethod_10(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
		{
			if (double_0 == double_1)
			{
				return string.Empty;
			}
			string text = "+0+0";
			string result = text + string_3;
			if (idrawObject_0.ShapeParam.Bevel.TopAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomAngle == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
			{
				double num = 0.0;
				string text2 = "+" + double_1;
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
			string text5 = string_3;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double double_2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			double_2 = smethod_25(double_2);
			double num2 = double_1;
			double num3 = double_2;
			string text6 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
			string text7 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
			text5 = "#" + text6 + text7.ToString();
			if (!(text5 == string.Empty))
			{
				return text + text5;
			}
			return text5;
		}
		return string.Empty;
	}

	private static string smethod_11(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
		{
			if (double_0 == double_1)
			{
				return string.Empty;
			}
			double num = 1.2;
			if (Math.Abs(double_0 - double_1) <= num)
			{
				return string.Empty;
			}
			string text = "+0+0";
			string text2 = string_3;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double double_2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			double_2 = smethod_25(double_2);
			if (double_2 == 0.0)
			{
				double_1 = double_0;
			}
			double num2 = double_1;
			double num3 = double_2;
			string text3 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
			string text4 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
			text2 = "#" + text3 + text4.ToString();
			if (!(text2 == string.Empty))
			{
				return text + text2;
			}
			return text2;
		}
		return string.Empty;
	}

	public void GenerateEssiCodeAsPerV6OrV7(string string_4)
	{
		if (method_31())
		{
			method_8(string_4);
		}
		else
		{
			method_20(string_4);
		}
	}

	public void GetMaterialThicknessDetails()
	{
		try
		{
			DataSet dataSet = new MaterialThickness().FetchByMaterialTypeID(Configuration.GetConfiguration().MaterialTypeId);
			if (dataSet != null && dataSet.Tables.Count != 0)
			{
				MaterialThicknessDetails = dataSet.Tables[0].DefaultView.ToTable("dsMaterialTThicknessDetails", false, "MaterialThicknessId", "Thickness", "Offset", "CuttingSpeed");
				MaterialThicknessDetails.DefaultView.Sort = "Thickness ASC";
				MaterialThicknessDetails = MaterialThicknessDetails.DefaultView.ToTable();
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public double GetBevelCuttingSpeedForSide(double double_0, Configuration configuration_0)
	{
		if (MaterialThicknessDetails != null && MaterialThicknessDetails.Rows.Count != 0)
		{
			DataRow[] array = MaterialThicknessDetails.Select("Thickness >= " + double_0.ToString(CultureInfo.InvariantCulture));
			if (array != null && array.Count() != 0)
			{
				return array.First()["CuttingSpeed"].ConvertToDoubleSafe();
			}
			return MaterialThicknessDetails.Rows[MaterialThicknessDetails.Rows.Count - 1]["CuttingSpeed"].ConvertToDoubleSafe();
		}
		return -1.0;
	}

	private void method_8(string string_4)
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
		string string_5 = string.Empty;
		string string_6 = string.Empty;
		string string_7 = string.Empty;
		string empty = string.Empty;
		if (configuration.MaterialId > 0)
		{
			MaterialMaster materialMaster = new MaterialMaster();
			string_5 = materialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
		}
		if (configuration.MaterialTypeId > 0)
		{
			MaterialType materialType = new MaterialType();
			string_6 = materialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
		}
		if (configuration.MaterialThicknessId > 0)
		{
			MaterialThickness materialThickness = new MaterialThickness();
			string_7 = materialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
		}
		empty = configuration.CuttingOffset.ToString();
		method_23(stringBuilder_, configuration.SheetWidth, configuration.SheetHeight, string_5, string_6, string_7, empty);
		UnitPoint unitPoint_ = camCanvas.OriginPoint;
		UnitPoint originPoint = camCanvas.OriginPoint;
		double double_ = camCanvas.OriginPoint.X;
		double double_2 = camCanvas.OriginPoint.Y;
		string value = "88";
		string value2 = "89";
		bool flag = false;
		string_3 = "#+0+0";
		if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
		{
			string_3 = string.Format("#{0}+0", (configuration.PipeCAxis < 0.0) ? configuration.PipeCAxis.ToString() : ("+" + configuration.PipeCAxis));
		}
		List<LeadPoint> list = new List<LeadPoint>();
		GetMaterialThicknessDetails();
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
			smethod_12(double_3, double_4, ref stringBuilder_);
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
				stringBuilder_.AppendLine($"{leadPoint2.CamShape.Id}|{leadPoint2.CamShape.UniqueID}");
				stringBuilder_.AppendLine("4");
			}
			List<BevelCuttingType> list_ = smethod_28(leadPoint2);
			BevelCuttingType bevelCuttingType = leadPoint2.Type;
			if (bevelCuttingType == BevelCuttingType.Side)
			{
				if (leadPoint2 is RemnantLeadPoint)
				{
					LeadPoint leadPoint3 = leadPoint2;
					RemnantTool remnantTool = (RemnantTool)leadPoint3.DrawObjects.First();
					originPoint = new UnitPoint(double_, double_2);
					stringBuilder.AppendLine("5");
					stringBuilder_2.AppendLine(smethod_6(leadPoint3.LeadInPoint, ref originPoint, ref double_, ref double_2));
					stringBuilder2.AppendLine("6");
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
					stringBuilder.AppendLine("7");
					UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
					for (int j = 0; j < polylinePoints.Length; j++)
					{
						if (!smethod_3(polylinePoints[j], originPoint))
						{
							stringBuilder_2.AppendLine(smethod_6(polylinePoints[j], ref originPoint, ref double_, ref double_2));
						}
					}
					if (!smethod_7(leadPoint3.LeadOutPoint, originPoint))
					{
						stringBuilder_2.AppendLine(smethod_6(leadPoint3.LeadOutPoint, ref originPoint, ref double_, ref double_2));
					}
					stringBuilder2.AppendLine("8");
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
					continue;
				}
				_ = leadPoint2.OriginalDrawObject;
				if (!LeadPoint.smethod_5(leadPoint2.DrawObjects))
				{
					if (leadPoint2.DrawObjects.First().ShapeParam.HasBevel())
					{
						double sheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(leadPoint2.DrawObjects.First().ShapeParam.Bevel, bevelCuttingType, list_);
						double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence, configuration);
					}
					else
					{
						double_4 = num;
					}
					smethod_12(double_3, double_4, ref stringBuilder_);
					if (double_4 > 0.0)
					{
						double_3 = double_4;
					}
					originPoint = new UnitPoint(double_, double_2);
					stringBuilder.AppendLine("5");
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder.AppendLine("78");
					}
					string text = smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2);
					string text2 = smethod_16(leadPoint2.LeadInObject, bevelCuttingType);
					stringBuilder_2.AppendLine(text + text2);
					stringBuilder2.AppendLine("6");
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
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
						bool flag2 = false;
						if (leadPoint.Type != BevelCuttingType.Side)
						{
							flag2 = true;
						}
						else
						{
							IDrawObject drawObject = leadPoint.DrawObjects.LastOrDefault();
							if (drawObject != null && LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
							{
								flag2 = true;
							}
						}
						if (flag2)
						{
							string text3 = "+0+0#+0+0";
							string text4 = text3;
							if (leadPoint2.LeadInObject != null && leadPoint2.LeadInObject.ShapeParam.Bevel != null)
							{
								double cAxisStartAngle = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
								double cAxisEndAngle = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
								text4 = smethod_17(leadPoint2.LeadInObject, cAxisStartAngle, cAxisEndAngle, bevelCuttingType);
								if (string.IsNullOrEmpty(text4))
								{
									text4 = text3;
								}
							}
							smethod_8(ref stringBuilder_2, text4);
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
							if (method_30(leadPoint2.LeadInObject))
							{
								UnitPoint unitPoint_3 = new UnitPoint
								{
									X = originPoint.XWhole,
									Y = originPoint.YWhole
								};
								empty2 = smethod_18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
								ArcParameter arcParameter = leadPoint2.LeadInObject.ShapeParam as ArcParameter;
								stringBuilder_2.AppendLine(smethod_6(unitPoint_2, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_3) + ((arcParameter.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							}
						}
						else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
						{
							empty2 = smethod_18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_30(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_4 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty2 = smethod_18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
							ArcParameter arcParameter2 = leadPoint2.LeadInObject.ShapeParam as ArcParameter;
							stringBuilder_2.AppendLine(smethod_6(unitPoint_2, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_4) + ((arcParameter2.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
					{
						empty2 = smethod_18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
					}
					List<IDrawObject> list_2 = leadPoint2.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint2);
					ShapeHelper.ArrangeShapesInStartEndFormat(ref list_2);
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
					bool flag3 = false;
					for (int k = 0; k < list_2.Count; k++)
					{
						IDrawObject drawObject3 = list_2[k];
						string value3 = string.Empty;
						bevelCuttingType = BevelCuttingType.Side;
						if (k > 0)
						{
							drawObject2 = list_2[k - 1];
							bevelCuttingType_2 = BevelCuttingType.Side;
							double_7 = 0.0;
							if (flag && drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
							{
								if (drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
								{
									if (k + 1 < list_2.Count && drawObject2.ObjectType == CommonEnums.eShape.Line)
									{
										if (drawObject3.ObjectType != CommonEnums.eShape.Line)
										{
											value3 = "78";
										}
										else
										{
											IDrawObject drawObject4 = list_2[k + 1];
											if (drawObject4.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
											{
												LineParameter lineParameter = drawObject2.ShapeParam as LineParameter;
												LineParameter lineParameter2 = drawObject3.ShapeParam as LineParameter;
												LineParameter lineParameter3 = drawObject4.ShapeParam as LineParameter;
												if (!lineParameter2.Angle.EqualsInPrecision4(lineParameter.Angle) && !lineParameter2.Angle.EqualsInPrecision4(lineParameter3.Angle))
												{
													value3 = "78";
												}
											}
										}
									}
								}
								else
								{
									value3 = "77";
								}
							}
							if (drawObject2 != null && drawObject2.ObjectType == CommonEnums.eShape.Line)
							{
								flag3 = true;
							}
							else
							{
								flag3 = false;
								if (drawObject3.ShapeParam.Bevel != null)
								{
									if (drawObject3.ShapeParam.Bevel.FeedRate == 0.0)
									{
										double sheetThicknessBasedOnCurrentCuttingSequence2 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
										double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence2, configuration);
									}
									else
									{
										double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
									}
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									if (drawObject3.ShapeParam.HasBevel())
									{
										double sheetThicknessBasedOnCurrentCuttingSequence3 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
										double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence3, configuration);
									}
									else
									{
										double_4 = num;
									}
									smethod_12(double_3, double_4, ref stringBuilder_);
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
							if (!smethod_7(curveTool.CurveParam.StartPoint, originPoint))
							{
								empty2 = smethod_18(curveTool.CurveParam.StartPoint, originPoint, drawObject2, ref double_7, bevelCuttingType_2);
								stringBuilder_2.AppendLine(smethod_6(curveTool.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (flag3)
								{
									flag3 = false;
									if (drawObject3.ShapeParam.Bevel != null)
									{
										double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										if (drawObject3.ShapeParam.HasBevel())
										{
											double sheetThicknessBasedOnCurrentCuttingSequence5 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
											double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence5, configuration);
										}
										else
										{
											double_4 = num;
										}
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
								}
								if (!string.IsNullOrEmpty(value3) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value3);
								}
							}
							UnitPoint unitPoint_7 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty2 = smethod_13(curveTool, double_5, double_8, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_6(curveTool.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							continue;
						}
						case CommonEnums.eShape.Circle:
						{
							CircleTool circleTool = (CircleTool)drawObject3;
							UnitPoint unitPoint_6 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
							if (!smethod_7(unitPoint_6, originPoint))
							{
								empty2 = smethod_19(unitPoint_6, originPoint, circleTool.ShapeParam.Bevel, ref double_5, bevelCuttingType);
								stringBuilder_2.AppendLine(smethod_6(unitPoint_6, ref originPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty2 = smethod_18(unitPoint, unitPoint, circleTool, ref double_5, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool.CircleParam.CenterPoint, ref originPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
							originPoint = unitPoint;
							continue;
						}
						case CommonEnums.eShape.Arc:
						{
							ArcTool arcTool = (ArcTool)drawObject3;
							if (!smethod_7(arcTool.ArcParam.StartPoint, originPoint))
							{
								empty2 = smethod_18(arcTool.ArcParam.StartPoint, originPoint, drawObject2, ref double_7, bevelCuttingType_2);
								stringBuilder_2.AppendLine(smethod_6(arcTool.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (flag3)
								{
									flag3 = false;
									if (drawObject3.ShapeParam.Bevel != null)
									{
										double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										if (drawObject3.ShapeParam.HasBevel())
										{
											double sheetThicknessBasedOnCurrentCuttingSequence4 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
											double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence4, configuration);
										}
										else
										{
											double_4 = num;
										}
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
								}
								if (!string.IsNullOrEmpty(value3) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value3);
								}
							}
							UnitPoint unitPoint_5 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty2 = smethod_13(arcTool, double_5, double_8, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_6(arcTool.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							continue;
						}
						}
						UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
						empty2 = string.Empty;
						for (int l = 0; l < polylinePoints2.Length - 1; l++)
						{
							if (smethod_7(polylinePoints2[l], originPoint))
							{
								continue;
							}
							if (l == 0 && drawObject2 != null)
							{
								empty2 = smethod_19(polylinePoints2[l], originPoint, drawObject2.ShapeParam.Bevel, ref double_7, bevelCuttingType_2);
							}
							else
							{
								empty2 = ((l <= 0) ? string_3 : smethod_19(polylinePoints2[l], originPoint, drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType));
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints2[l], ref originPoint, ref double_, ref double_2) + empty2);
							if (!flag3)
							{
								continue;
							}
							flag3 = false;
							if (drawObject3.ShapeParam.Bevel != null)
							{
								if (drawObject3.ShapeParam.Bevel.FeedRate == 0.0)
								{
									double sheetThicknessBasedOnCurrentCuttingSequence6 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
									double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence6, configuration);
								}
								else
								{
									double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
								}
								smethod_12(double_3, double_4, ref stringBuilder_2);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
							else
							{
								if (drawObject3.ShapeParam.HasBevel())
								{
									double sheetThicknessBasedOnCurrentCuttingSequence7 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject3.ShapeParam.Bevel, bevelCuttingType, list_);
									double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence7, configuration);
								}
								else
								{
									double_4 = num;
								}
								smethod_12(double_3, double_4, ref stringBuilder_2);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
						}
						if (!string.IsNullOrEmpty(value3) && configuration.BevelSetting.HeightControl)
						{
							stringBuilder_2.AppendLine(value3);
						}
						if (k == list_2.Count - 1 && !smethod_7(polylinePoints2[polylinePoints2.Length - 1], originPoint))
						{
							if (drawObject3.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel)
							{
								bevelCuttingType = ((drawObject3.ShapeParam.Bevel.TopHeight > 0.0) ? BevelCuttingType.Top : BevelCuttingType.Bottom);
								double_5 = drawObject3.ShapeParam.Bevel.CAxisEndAngle;
							}
							empty2 = smethod_19(polylinePoints2[polylinePoints2.Length - 1], originPoint, drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_6(polylinePoints2[polylinePoints2.Length - 1], ref originPoint, ref double_, ref double_2) + empty2);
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
										if (!smethod_7(unitPoint_8, originPoint))
										{
											empty2 = smethod_19(unitPoint_8, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
											stringBuilder_2.AppendLine(smethod_6(unitPoint_8, ref originPoint, ref double_, ref double_2) + empty2);
										}
										UnitPoint unitPoint_9 = new UnitPoint
										{
											X = originPoint.XWhole,
											Y = originPoint.YWhole
										};
										empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
										ArcParameter arcParameter3 = leadPoint2.LeadOutObject.ShapeParam as ArcParameter;
										stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_9) + ((arcParameter3.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
									}
								}
								else if (leadPoint2.LeadOutLength > 0.0)
								{
									empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
									stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
								}
							}
							else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
							{
								if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
								{
									if (!smethod_7(unitPoint_8, originPoint))
									{
										empty2 = smethod_19(unitPoint_8, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
										stringBuilder_2.AppendLine(smethod_6(unitPoint_8, ref originPoint, ref double_, ref double_2) + empty2);
									}
									UnitPoint unitPoint_10 = new UnitPoint
									{
										X = originPoint.XWhole,
										Y = originPoint.YWhole
									};
									empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
									ArcParameter arcParameter4 = leadPoint2.LeadOutObject.ShapeParam as ArcParameter;
									stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_10) + ((arcParameter4.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
								}
							}
							else if (leadPoint2.LeadOutLength > 0.0)
							{
								empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
							}
						}
						stringBuilder2.AppendLine("8");
					}
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
				}
				else
				{
					if (leadPoint2.LeadInObject.ShapeParam.Bevel != null && !leadPoint2.LeadInObject.ShapeParam.Bevel.IsTemp)
					{
						double_4 = leadPoint2.LeadInObject.ShapeParam.Bevel.FeedRate;
						smethod_12(double_3, double_4, ref stringBuilder_);
						if (double_4 > 0.0)
						{
							double_3 = double_4;
						}
					}
					else
					{
						if (leadPoint2.LeadInObject.ShapeParam.HasBevel())
						{
							double sheetThicknessBasedOnCurrentCuttingSequence8 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(leadPoint2.LeadInObject.ShapeParam.Bevel, bevelCuttingType, list_);
							double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence8, configuration);
						}
						else
						{
							double_4 = num;
						}
						smethod_12(double_3, double_4, ref stringBuilder_);
						if (double_4 > 0.0)
						{
							double_3 = double_4;
						}
					}
					originPoint = new UnitPoint(double_, double_2);
					stringBuilder.AppendLine("5");
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder.AppendLine("78");
					}
					UnitPoint unitPoint_11 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
					double double_9 = ((leadPoint2.LeadInObject.ShapeParam.Bevel == null) ? 0.0 : leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle);
					string text5 = smethod_20(unitPoint_11, originPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
					stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + text5);
					IBevel bevel = ((leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel);
					if (bevel != null && leadPoint2.IsBevelPiercing)
					{
						double cAxisStartAngle2 = bevel.CAxisStartAngle;
						double num2 = ((bevelCuttingType == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
						string text6 = ((cAxisStartAngle2 >= 0.0) ? ("+" + cAxisStartAngle2) : cAxisStartAngle2.ToString());
						string text7 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
						string value4 = "+0+0#" + text6 + text7.ToString();
						stringBuilder_2.AppendLine(value4);
					}
					stringBuilder2.AppendLine("6");
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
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
					UnitPoint unitPoint_12 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
					double num3 = 0.0;
					double num4 = 0.0;
					double num5 = 0.0;
					double_5 = ((leadPoint2.LeadInObject.ShapeParam.Bevel == null) ? 0.0 : leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle);
					double double_10 = ((leadPoint2.LeadInObject.ShapeParam.Bevel == null) ? 0.0 : leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle);
					num5 = double_5;
					if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (method_30(leadPoint2.LeadInObject))
							{
								UnitPoint unitPoint_13 = new UnitPoint
								{
									X = originPoint.XWhole,
									Y = originPoint.YWhole
								};
								empty3 = smethod_10(leadPoint2.LeadInObject, num5, double_5, bevelCuttingType);
								empty2 = smethod_20(unitPoint_12, originPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								if (smethod_9(ref stringBuilder_2, empty3))
								{
									num5 = double_10;
								}
								stringBuilder_2.AppendLine(smethod_6(unitPoint_12, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_13) + "+" + empty2);
								num5 = double_10;
							}
						}
						else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
						{
							empty3 = smethod_10(leadPoint2.LeadInObject, num5, double_5, bevelCuttingType);
							empty2 = smethod_20(unitPoint_12, originPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							if (smethod_9(ref stringBuilder_2, empty3))
							{
								num5 = double_10;
							}
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_30(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_14 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty3 = smethod_10(leadPoint2.LeadInObject, num5, double_5, bevelCuttingType);
							empty2 = smethod_20(unitPoint_12, originPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							if (smethod_9(ref stringBuilder_2, empty3))
							{
								num5 = double_10;
							}
							stringBuilder_2.AppendLine(smethod_6(unitPoint_12, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_14) + "+" + empty2);
							num5 = double_10;
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
					{
						empty3 = smethod_10(leadPoint2.LeadInObject, num5, double_5, bevelCuttingType);
						empty2 = smethod_20(unitPoint_12, originPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty3);
						if (smethod_9(ref stringBuilder_2, empty3))
						{
							num5 = double_10;
						}
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
					}
					List<IDrawObject> leadPointDrawingBasedOnCuttingDirection = leadPoint2.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint2);
					bool flag4 = false;
					bool bool_ = true;
					List<IDrawObject> middleLoopObjects = LoopHelper.GetMiddleLoopObjects(leadPointDrawingBasedOnCuttingDirection);
					if (middleLoopObjects.IsNullOrEmpty())
					{
						bool_ = false;
					}
					IDrawObject drawObject5 = null;
					bool flag5 = false;
					for (int m = 0; m < leadPointDrawingBasedOnCuttingDirection.Count; m++)
					{
						IDrawObject drawObject6 = leadPointDrawingBasedOnCuttingDirection[m];
						if (drawObject6.ShapeParam.HasBevel())
						{
							num3 = double_5;
							num4 = double_10;
							double_5 = drawObject6.ShapeParam.Bevel.CAxisStartAngle;
							double_10 = drawObject6.ShapeParam.Bevel.CAxisEndAngle;
							if (drawObject6.ShapeParam.Bevel.TopAngle > 0.0)
							{
								_ = drawObject6.ShapeParam.Bevel.TopAngle;
							}
							else
							{
								_ = drawObject6.ShapeParam.Bevel.BottomAngle;
							}
						}
						else
						{
							num3 = double_5;
							num4 = double_10;
						}
						string value5 = string.Empty;
						if (m > 0)
						{
							drawObject5 = leadPointDrawingBasedOnCuttingDirection[m - 1];
							if (flag && drawObject5.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
							{
								if (drawObject6.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
								{
									if (m + 1 < leadPointDrawingBasedOnCuttingDirection.Count && drawObject5.ObjectType == CommonEnums.eShape.Line)
									{
										if (drawObject6.ObjectType != CommonEnums.eShape.Line)
										{
											value5 = "78";
										}
										else
										{
											IDrawObject drawObject7 = leadPointDrawingBasedOnCuttingDirection[m + 1];
											if (drawObject7.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
											{
												LineParameter lineParameter4 = drawObject5.ShapeParam as LineParameter;
												LineParameter lineParameter5 = drawObject6.ShapeParam as LineParameter;
												LineParameter lineParameter6 = drawObject7.ShapeParam as LineParameter;
												if (!lineParameter5.Angle.EqualsInPrecision4(lineParameter4.Angle) && !lineParameter5.Angle.EqualsInPrecision4(lineParameter6.Angle))
												{
													value5 = "78";
												}
											}
										}
									}
								}
								else
								{
									value5 = "77";
								}
							}
							if (drawObject5 != null && drawObject5.ObjectType == CommonEnums.eShape.Line)
							{
								flag5 = true;
							}
							else
							{
								flag5 = false;
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									if (drawObject6.ShapeParam.HasBevel())
									{
										double sheetThicknessBasedOnCurrentCuttingSequence9 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject6.ShapeParam.Bevel, bevelCuttingType, list_);
										double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence9, configuration);
									}
									else
									{
										double_4 = num;
									}
									smethod_12(double_3, double_4, ref stringBuilder_2);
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
							if (!smethod_7(curveTool2.CurveParam.StartPoint, originPoint))
							{
								if (drawObject5 == null && m == 0)
								{
									empty3 = smethod_10(leadPoint2.LeadInObject, num5, num3, bevelCuttingType);
									empty2 = smethod_23(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (smethod_9(ref stringBuilder_2, empty3))
									{
										num5 = num4;
									}
									stringBuilder_2.AppendLine(smethod_6(curveTool2.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
									if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value5);
									}
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										if (drawObject5.ShapeParam.HasBevel())
										{
											double sheetThicknessBasedOnCurrentCuttingSequence12 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject5.ShapeParam.Bevel, bevelCuttingType, list_);
											double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence12, configuration);
										}
										else
										{
											double_4 = num;
										}
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_10(drawObject5, num5, num3, bevelCuttingType);
									empty2 = smethod_23(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (smethod_9(ref stringBuilder_2, empty3))
									{
										num5 = num4;
									}
									if (flag4 = smethod_26(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_2.AppendLine(value);
									}
									stringBuilder_2.AppendLine(smethod_6(curveTool2.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
									if (flag4)
									{
										flag4 = false;
										stringBuilder_2.AppendLine(value2);
									}
									if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value5);
									}
								}
							}
							if (flag5)
							{
								flag5 = false;
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									if (drawObject6.ShapeParam.HasBevel())
									{
										double sheetThicknessBasedOnCurrentCuttingSequence13 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject6.ShapeParam.Bevel, bevelCuttingType, list_);
										double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence13, configuration);
									}
									else
									{
										double_4 = num;
									}
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
							UnitPoint unitPoint_16 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty3 = smethod_10(curveTool2, num5, double_5, bevelCuttingType);
							empty2 = smethod_23(curveTool2, double_5, double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							if (smethod_9(ref stringBuilder_2, empty3))
							{
								num5 = double_10;
							}
							if (flag4 = smethod_26(curveTool2, middleLoopObjects, bool_))
							{
								stringBuilder_2.AppendLine(value);
							}
							stringBuilder_2.AppendLine(smethod_6(curveTool2.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(curveTool2.CurveParam.CenterPoint, ref unitPoint_16) + ((curveTool2.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							num5 = double_10;
							if (flag4)
							{
								flag4 = false;
								stringBuilder_2.AppendLine(value2);
							}
							continue;
						}
						case CommonEnums.eShape.Circle:
						{
							CircleTool circleTool2 = (CircleTool)drawObject6;
							unitPoint_12 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
							empty3 = smethod_10(circleTool2, num5, double_5, bevelCuttingType);
							empty2 = smethod_24(circleTool2.ShapeParam.Bevel, double_5, double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							if (smethod_9(ref stringBuilder_2, empty3))
							{
								num5 = double_10;
							}
							stringBuilder_2.AppendLine(smethod_6(unitPoint_12, ref originPoint, ref double_, ref double_2) + empty2);
							UnitPoint unitPoint2 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty3 = smethod_10(circleTool2, num5, double_5, bevelCuttingType);
							empty2 = smethod_23(circleTool2, double_5, double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							if (smethod_9(ref stringBuilder_2, empty3))
							{
								num5 = double_10;
							}
							stringBuilder_2.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool2.CircleParam.CenterPoint, ref originPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
							num5 = double_10;
							originPoint = unitPoint2;
							continue;
						}
						case CommonEnums.eShape.Arc:
						{
							ArcTool arcTool2 = (ArcTool)drawObject6;
							if (!smethod_7(arcTool2.ArcParam.StartPoint, originPoint))
							{
								if (drawObject5 == null && m == 0)
								{
									empty3 = smethod_10(leadPoint2.LeadInObject, num5, num3, bevelCuttingType);
									empty2 = smethod_23(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (smethod_9(ref stringBuilder_2, empty3))
									{
										num5 = num4;
									}
									stringBuilder_2.AppendLine(smethod_6(arcTool2.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
									if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value5);
									}
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										if (drawObject5.ShapeParam.HasBevel())
										{
											double sheetThicknessBasedOnCurrentCuttingSequence10 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject5.ShapeParam.Bevel, bevelCuttingType, list_);
											double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence10, configuration);
										}
										else
										{
											double_4 = num;
										}
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_10(drawObject5, num5, num3, bevelCuttingType);
									empty2 = smethod_23(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (smethod_9(ref stringBuilder_2, empty3))
									{
										num5 = num4;
									}
									if (flag4 = smethod_26(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_2.AppendLine(value);
									}
									stringBuilder_2.AppendLine(smethod_6(arcTool2.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
									if (flag4)
									{
										flag4 = false;
										stringBuilder_2.AppendLine(value2);
									}
									if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value5);
									}
								}
							}
							if (flag5)
							{
								flag5 = false;
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									if (drawObject6.ShapeParam.HasBevel())
									{
										double sheetThicknessBasedOnCurrentCuttingSequence11 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject6.ShapeParam.Bevel, bevelCuttingType, list_);
										double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence11, configuration);
									}
									else
									{
										double_4 = num;
									}
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
							UnitPoint unitPoint_15 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty3 = smethod_10(arcTool2, num5, double_5, bevelCuttingType);
							empty2 = smethod_23(arcTool2, double_5, double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							if (smethod_9(ref stringBuilder_2, empty3))
							{
								num5 = double_10;
							}
							if (flag4 = smethod_26(arcTool2, middleLoopObjects, bool_))
							{
								stringBuilder_2.AppendLine(value);
							}
							stringBuilder_2.AppendLine(smethod_6(arcTool2.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(arcTool2.ArcParam.CenterPoint, ref unitPoint_15) + ((arcTool2.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							num5 = double_10;
							if (flag4)
							{
								flag4 = false;
								stringBuilder_2.AppendLine(value2);
							}
							continue;
						}
						}
						UnitPoint[] polylinePoints3 = drawObject6.GetPolylinePoints(isAllPoints: true);
						for (int n = 0; n < polylinePoints3.Length - 1; n++)
						{
							if (smethod_7(polylinePoints3[n], originPoint))
							{
								continue;
							}
							if (n == 0)
							{
								if (drawObject5 == null)
								{
									empty3 = smethod_10(leadPoint2.LeadInObject, num5, num3, bevelCuttingType);
									empty2 = smethod_23(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (smethod_9(ref stringBuilder_2, empty3))
									{
										num5 = num4;
									}
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										if (drawObject5.ShapeParam.HasBevel())
										{
											double sheetThicknessBasedOnCurrentCuttingSequence14 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject5.ShapeParam.Bevel, bevelCuttingType, list_);
											double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence14, configuration);
										}
										else
										{
											double_4 = num;
										}
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_10(drawObject5, num5, num3, bevelCuttingType);
									empty2 = smethod_23(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (smethod_9(ref stringBuilder_2, empty3))
									{
										num5 = num4;
									}
									if (flag4 = smethod_26(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_2.AppendLine(value);
									}
								}
							}
							else
							{
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									if (drawObject6.ShapeParam.HasBevel())
									{
										double sheetThicknessBasedOnCurrentCuttingSequence15 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject6.ShapeParam.Bevel, bevelCuttingType, list_);
										double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence15, configuration);
									}
									else
									{
										double_4 = num;
									}
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								empty3 = smethod_10(drawObject6, num5, num3, bevelCuttingType);
								empty2 = smethod_24(drawObject6.ShapeParam.Bevel, num3, num4, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								if (smethod_9(ref stringBuilder_2, empty3))
								{
									num5 = num4;
								}
								if (flag4 = smethod_26(drawObject6, middleLoopObjects, bool_))
								{
									stringBuilder_2.AppendLine(value);
								}
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints3[n], ref originPoint, ref double_, ref double_2) + empty2);
							if (flag4)
							{
								flag4 = false;
								stringBuilder_2.AppendLine(value2);
							}
						}
						if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
						{
							stringBuilder_2.AppendLine(value5);
						}
						if (m != leadPointDrawingBasedOnCuttingDirection.Count - 1 || smethod_7(polylinePoints3[polylinePoints3.Length - 1], originPoint))
						{
							continue;
						}
						if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
						{
							double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
							smethod_12(double_3, double_4, ref stringBuilder_2);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
						else
						{
							if (drawObject6.ShapeParam.HasBevel())
							{
								double sheetThicknessBasedOnCurrentCuttingSequence16 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject6.ShapeParam.Bevel, bevelCuttingType, list_);
								double_4 = GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence16, configuration);
							}
							else
							{
								double_4 = num;
							}
							smethod_12(double_3, double_4, ref stringBuilder_2);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
						empty2 = smethod_24(drawObject6.ShapeParam.Bevel, double_5, double_10, bevelCuttingType);
						empty3 = smethod_10(drawObject6, num5, double_5, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty3);
						if (smethod_9(ref stringBuilder_2, empty3))
						{
							num5 = double_10;
						}
						if (flag4 = smethod_26(drawObject6, middleLoopObjects, bool_))
						{
							stringBuilder_2.AppendLine(value);
						}
						stringBuilder_2.AppendLine(smethod_6(polylinePoints3[polylinePoints3.Length - 1], ref originPoint, ref double_, ref double_2) + empty2);
						if (flag4)
						{
							flag4 = false;
							stringBuilder_2.AppendLine(value2);
						}
					}
					if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
					{
						stringBuilder2.AppendLine("10");
					}
					else
					{
						UnitPoint unitPoint_17 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape);
						if (leadPoint2.LeadOutObject.ShapeParam.HasBevel())
						{
							double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
							double_10 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
						}
						if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
						{
							if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
							{
								if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
								{
									if (!smethod_7(unitPoint_17, originPoint))
									{
										empty2 = smethod_21(unitPoint_17, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
										stringBuilder_2.AppendLine(smethod_6(unitPoint_17, ref originPoint, ref double_, ref double_2) + empty2);
									}
									UnitPoint unitPoint_18 = new UnitPoint
									{
										X = originPoint.XWhole,
										Y = originPoint.YWhole
									};
									empty3 = smethod_10(leadPoint2.LeadOutObject, num5, double_5, bevelCuttingType);
									empty2 = smethod_20(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (smethod_9(ref stringBuilder_2, empty3))
									{
										num5 = double_10;
									}
									stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_18) + "+" + empty2);
								}
							}
							else if (leadPoint2.LeadOutLength > 0.0)
							{
								empty3 = smethod_10(leadPoint2.LeadOutObject, num5, double_5, bevelCuttingType);
								empty2 = smethod_20(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								if (smethod_9(ref stringBuilder_2, empty3))
								{
									num5 = double_10;
								}
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
							}
						}
						else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
							{
								if (!smethod_7(unitPoint_17, originPoint))
								{
									empty2 = smethod_21(unitPoint_17, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
									stringBuilder_2.AppendLine(smethod_6(unitPoint_17, ref originPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_19 = new UnitPoint
								{
									X = originPoint.XWhole,
									Y = originPoint.YWhole
								};
								empty3 = smethod_10(leadPoint2.LeadOutObject, num5, double_5, bevelCuttingType);
								empty2 = smethod_20(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								if (smethod_9(ref stringBuilder_2, empty3))
								{
									num5 = double_10;
								}
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_19) + "+" + empty2);
							}
						}
						else if (leadPoint2.LeadOutLength > 0.0)
						{
							empty3 = smethod_10(leadPoint2.LeadOutObject, num5, double_5, bevelCuttingType);
							empty2 = smethod_20(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							if (smethod_9(ref stringBuilder_2, empty3))
							{
								num5 = double_10;
							}
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
						}
						stringBuilder2.AppendLine("8");
					}
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
				}
			}
			else
			{
				bool flag6 = false;
				double sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(leadPoint2.DrawObjects.First().ShapeParam.Bevel, bevelCuttingType, list_);
				double double_11 = ((bevelCuttingType == BevelCuttingType.Bottom) ? leadPoint2.DrawObjects.First().ShapeParam.Bevel.BottomAngle : leadPoint2.DrawObjects.First().ShapeParam.Bevel.TopAngle);
				double_4 = BevelOffset.GetBevelCuttingSpeed(double_11, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
				smethod_12(double_3, double_4, ref stringBuilder_);
				if (double_4 > 0.0)
				{
					double_3 = double_4;
				}
				originPoint = new UnitPoint(double_, double_2);
				stringBuilder.AppendLine("5");
				if (configuration.BevelSetting.HeightControl)
				{
					stringBuilder.AppendLine("78");
				}
				double double_12 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
				empty2 = smethod_19(leadPoint2.LeadInPoint, originPoint, leadPoint2.LeadInObject.ShapeParam.Bevel, ref double_12, bevelCuttingType);
				stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
				IBevel bevel2 = ((leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel);
				if (bevel2 != null && leadPoint2.IsBevelPiercing)
				{
					double cAxisStartAngle3 = bevel2.CAxisStartAngle;
					double num6 = ((bevelCuttingType == BevelCuttingType.Top) ? bevel2.TopAngle : bevel2.BottomAngle);
					string text8 = ((cAxisStartAngle3 >= 0.0) ? ("+" + cAxisStartAngle3) : cAxisStartAngle3.ToString());
					string text9 = ((num6 >= 0.0) ? ("+" + num6) : num6.ToString());
					string value6 = "+0+0#" + text8 + text9.ToString();
					stringBuilder_2.AppendLine(value6);
				}
				stringBuilder2.AppendLine("6");
				method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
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
				UnitPoint unitPoint_20 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
				double double_13 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
				num9 = double_5;
				if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
				{
					if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_30(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_21 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty4 = smethod_11(leadPoint2.LeadInObject, num9, double_5, bevelCuttingType);
							empty2 = smethod_18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_13, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							if (smethod_9(ref stringBuilder_2, empty4))
							{
								num9 = double_13;
							}
							stringBuilder_2.AppendLine(smethod_6(unitPoint_20, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_21) + "+" + empty2);
							num9 = double_13;
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
					{
						empty4 = smethod_11(leadPoint2.LeadInObject, num9, double_5, bevelCuttingType);
						empty2 = smethod_18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_13, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (smethod_9(ref stringBuilder_2, empty4))
						{
							num9 = double_13;
						}
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
					}
				}
				else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					if (method_30(leadPoint2.LeadInObject))
					{
						UnitPoint unitPoint_22 = new UnitPoint
						{
							X = originPoint.XWhole,
							Y = originPoint.YWhole
						};
						empty4 = smethod_11(leadPoint2.LeadInObject, num9, double_5, bevelCuttingType);
						empty2 = smethod_18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_13, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (smethod_9(ref stringBuilder_2, empty4))
						{
							num9 = double_13;
						}
						stringBuilder_2.AppendLine(smethod_6(unitPoint_20, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_22) + "+" + empty2);
						num9 = double_13;
					}
				}
				else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
				{
					empty4 = smethod_11(leadPoint2.LeadInObject, num9, double_5, bevelCuttingType);
					empty2 = smethod_18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_13, bevelCuttingType);
					smethod_8(ref stringBuilder_2, empty4);
					if (smethod_9(ref stringBuilder_2, empty4))
					{
						num9 = double_13;
					}
					stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
				}
				List<IDrawObject> leadPointDrawingBasedOnCuttingDirection2 = leadPoint2.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint2);
				bool flag7 = false;
				bool bool_2 = true;
				List<IDrawObject> middleLoopObjects2 = LoopHelper.GetMiddleLoopObjects(leadPointDrawingBasedOnCuttingDirection2);
				if (middleLoopObjects2.IsNullOrEmpty())
				{
					bool_2 = false;
				}
				IDrawObject drawObject8 = null;
				for (int num10 = 0; num10 < leadPointDrawingBasedOnCuttingDirection2.Count; num10++)
				{
					IDrawObject drawObject9 = leadPointDrawingBasedOnCuttingDirection2[num10];
					num7 = double_5;
					num8 = double_13;
					double double_14 = ((bevelCuttingType == BevelCuttingType.Top) ? drawObject9.ShapeParam.Bevel.TopAngle : drawObject9.ShapeParam.Bevel.BottomAngle);
					double_5 = drawObject9.ShapeParam.Bevel.CAxisStartAngle;
					double_13 = drawObject9.ShapeParam.Bevel.CAxisEndAngle;
					string value7 = string.Empty;
					if (num10 > 0)
					{
						drawObject8 = leadPointDrawingBasedOnCuttingDirection2[num10 - 1];
						if (flag && drawObject8.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
						{
							if (drawObject9.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
							{
								if (num10 + 1 < leadPointDrawingBasedOnCuttingDirection2.Count && drawObject8.ObjectType == CommonEnums.eShape.Line)
								{
									if (drawObject9.ObjectType != CommonEnums.eShape.Line)
									{
										value7 = "78";
									}
									else
									{
										IDrawObject drawObject10 = leadPointDrawingBasedOnCuttingDirection2[num10 + 1];
										if (drawObject10.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
										{
											LineParameter lineParameter7 = drawObject8.ShapeParam as LineParameter;
											LineParameter lineParameter8 = drawObject9.ShapeParam as LineParameter;
											LineParameter lineParameter9 = drawObject10.ShapeParam as LineParameter;
											if (!lineParameter8.Angle.EqualsInPrecision4(lineParameter7.Angle) && !lineParameter8.Angle.EqualsInPrecision4(lineParameter9.Angle))
											{
												value7 = "78";
											}
										}
									}
								}
							}
							else
							{
								value7 = "77";
							}
						}
						if (drawObject8 != null && drawObject8.ObjectType == CommonEnums.eShape.Line)
						{
							flag6 = true;
						}
						else
						{
							flag6 = false;
							if (drawObject9.ShapeParam.HasBevel())
							{
								sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
								double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
								smethod_12(double_3, double_4, ref stringBuilder_2);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
						}
					}
					switch (drawObject9.ObjectType)
					{
					case CommonEnums.eShape.Curve:
					{
						CurveTool curveTool3 = (CurveTool)drawObject9;
						if (!smethod_7(curveTool3.CurveParam.StartPoint, originPoint))
						{
							if (drawObject8 == null && num10 == 0)
							{
								empty4 = smethod_11(leadPoint2.LeadInObject, num9, num7, bevelCuttingType);
								empty2 = smethod_13(leadPoint2.LeadInObject, num7, num8, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								if (smethod_9(ref stringBuilder_2, empty4))
								{
									num9 = num8;
								}
								stringBuilder_2.AppendLine(smethod_6(curveTool3.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value7);
								}
							}
							else
							{
								if (flag6)
								{
									flag6 = false;
									if (drawObject9.ShapeParam.HasBevel())
									{
										sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
										double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
								}
								empty4 = smethod_11(drawObject8, num9, num7, bevelCuttingType);
								empty2 = smethod_13(drawObject8, num7, num8, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								if (smethod_9(ref stringBuilder_2, empty4))
								{
									num9 = num8;
								}
								if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
								{
									stringBuilder_2.AppendLine(value);
								}
								stringBuilder_2.AppendLine(smethod_6(curveTool3.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (flag7)
								{
									flag7 = false;
									stringBuilder_2.AppendLine(value2);
								}
								if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value7);
								}
							}
						}
						if (flag6)
						{
							flag6 = false;
							if (drawObject9.ShapeParam.HasBevel())
							{
								sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
								double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
								smethod_12(double_3, double_4, ref stringBuilder_2);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
						}
						UnitPoint unitPoint_24 = new UnitPoint
						{
							X = originPoint.XWhole,
							Y = originPoint.YWhole
						};
						empty4 = smethod_11(curveTool3, num9, double_5, bevelCuttingType);
						empty2 = smethod_13(curveTool3, double_5, double_13, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (smethod_9(ref stringBuilder_2, empty4))
						{
							num9 = double_13;
						}
						if (flag7 = smethod_26(curveTool3, middleLoopObjects2, bool_2))
						{
							stringBuilder_2.AppendLine(value);
						}
						stringBuilder_2.AppendLine(smethod_6(curveTool3.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(curveTool3.CurveParam.CenterPoint, ref unitPoint_24) + ((curveTool3.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
						num9 = double_13;
						if (flag7)
						{
							flag7 = false;
							stringBuilder_2.AppendLine(value2);
						}
						continue;
					}
					case CommonEnums.eShape.Circle:
					{
						CircleTool circleTool3 = (CircleTool)drawObject9;
						unitPoint_20 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
						empty4 = smethod_11(circleTool3, num9, double_5, bevelCuttingType);
						empty2 = smethod_14(circleTool3.ShapeParam.Bevel, double_5, double_13, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (smethod_9(ref stringBuilder_2, empty4))
						{
							num9 = double_13;
						}
						stringBuilder_2.AppendLine(smethod_6(unitPoint_20, ref originPoint, ref double_, ref double_2) + empty2);
						UnitPoint unitPoint3 = new UnitPoint
						{
							X = originPoint.XWhole,
							Y = originPoint.YWhole
						};
						empty4 = smethod_11(circleTool3, num9, double_5, bevelCuttingType);
						empty2 = smethod_13(circleTool3, double_5, double_13, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (smethod_9(ref stringBuilder_2, empty4))
						{
							num9 = double_13;
						}
						stringBuilder_2.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool3.CircleParam.CenterPoint, ref originPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
						num9 = double_13;
						originPoint = unitPoint3;
						continue;
					}
					case CommonEnums.eShape.Arc:
					{
						ArcTool arcTool3 = (ArcTool)drawObject9;
						if (!smethod_7(arcTool3.ArcParam.StartPoint, originPoint))
						{
							if (drawObject8 == null && num10 == 0)
							{
								empty4 = smethod_11(leadPoint2.LeadInObject, num9, num7, bevelCuttingType);
								empty2 = smethod_13(leadPoint2.LeadInObject, num7, num8, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								if (smethod_9(ref stringBuilder_2, empty4))
								{
									num9 = num8;
								}
								stringBuilder_2.AppendLine(smethod_6(arcTool3.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value7);
								}
							}
							else
							{
								if (flag6)
								{
									flag6 = false;
									if (drawObject9.ShapeParam.HasBevel())
									{
										sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
										double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
								}
								empty4 = smethod_11(drawObject8, num9, num7, bevelCuttingType);
								empty2 = smethod_13(drawObject8, num7, num8, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								if (smethod_9(ref stringBuilder_2, empty4))
								{
									num9 = num8;
								}
								if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
								{
									stringBuilder_2.AppendLine(value);
								}
								stringBuilder_2.AppendLine(smethod_6(arcTool3.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (flag7)
								{
									flag7 = false;
									stringBuilder_2.AppendLine(value2);
								}
								if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value7);
								}
							}
						}
						if (flag6)
						{
							flag6 = false;
							if (drawObject9.ShapeParam.HasBevel())
							{
								sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
								double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
								smethod_12(double_3, double_4, ref stringBuilder_2);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
						}
						UnitPoint unitPoint_23 = new UnitPoint
						{
							X = originPoint.XWhole,
							Y = originPoint.YWhole
						};
						empty4 = smethod_11(arcTool3, num9, double_5, bevelCuttingType);
						empty2 = smethod_13(arcTool3, double_5, double_13, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (smethod_9(ref stringBuilder_2, empty4))
						{
							num9 = double_13;
						}
						if (flag7 = smethod_26(arcTool3, middleLoopObjects2, bool_2))
						{
							stringBuilder_2.AppendLine(value);
						}
						stringBuilder_2.AppendLine(smethod_6(arcTool3.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(arcTool3.ArcParam.CenterPoint, ref unitPoint_23) + ((arcTool3.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
						num9 = double_13;
						if (flag7)
						{
							flag7 = false;
							stringBuilder_2.AppendLine(value2);
						}
						continue;
					}
					}
					UnitPoint[] polylinePoints4 = drawObject9.GetPolylinePoints(isAllPoints: true);
					for (int num11 = 0; num11 < polylinePoints4.Length - 1; num11++)
					{
						if (smethod_7(polylinePoints4[num11], originPoint))
						{
							continue;
						}
						if (drawObject8 == null && num10 == 0)
						{
							empty4 = smethod_11(drawObject9, num9, num7, bevelCuttingType);
							empty2 = smethod_14(drawObject9.ShapeParam.Bevel, num7, num8, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							if (smethod_9(ref stringBuilder_2, empty4))
							{
								num9 = num8;
							}
							if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
							{
								stringBuilder_2.AppendLine(value);
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints4[num11], ref originPoint, ref double_, ref double_2) + empty2);
							if (flag7)
							{
								flag7 = false;
								stringBuilder_2.AppendLine(value2);
							}
						}
						else
						{
							empty4 = smethod_11(drawObject8, num9, num7, bevelCuttingType);
							empty2 = smethod_14(drawObject8.ShapeParam.Bevel, num7, num8, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							if (smethod_9(ref stringBuilder_2, empty4))
							{
								num9 = num8;
							}
							if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
							{
								stringBuilder_2.AppendLine(value);
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints4[num11], ref originPoint, ref double_, ref double_2) + empty2);
							if (flag7)
							{
								flag7 = false;
								stringBuilder_2.AppendLine(value2);
							}
						}
						if (!flag6)
						{
							continue;
						}
						flag6 = false;
						if (drawObject9.ShapeParam.HasBevel())
						{
							sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
							double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
							smethod_12(double_3, double_4, ref stringBuilder_2);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
					}
					if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
					{
						stringBuilder_2.AppendLine(value7);
					}
					if (num10 != leadPointDrawingBasedOnCuttingDirection2.Count - 1 || smethod_7(polylinePoints4[polylinePoints4.Length - 1], originPoint))
					{
						continue;
					}
					if (flag6)
					{
						flag6 = false;
						if (drawObject9.ShapeParam.HasBevel())
						{
							sheetThicknessBasedOnCurrentCuttingSequence17 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(drawObject9.ShapeParam.Bevel, bevelCuttingType, list_);
							double_4 = BevelOffset.GetBevelCuttingSpeed(double_14, sheetThicknessBasedOnCurrentCuttingSequence17, configuration);
							smethod_12(double_3, double_4, ref stringBuilder_2);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
					}
					empty2 = smethod_14(drawObject9.ShapeParam.Bevel, double_5, double_13, bevelCuttingType);
					empty4 = smethod_11(drawObject9, num9, double_5, bevelCuttingType);
					smethod_8(ref stringBuilder_2, empty4);
					if (smethod_9(ref stringBuilder_2, empty4))
					{
						num9 = double_13;
					}
					if (flag7 = smethod_26(drawObject9, middleLoopObjects2, bool_2))
					{
						stringBuilder_2.AppendLine(value);
					}
					stringBuilder_2.AppendLine(smethod_6(polylinePoints4[polylinePoints4.Length - 1], ref originPoint, ref double_, ref double_2) + empty2);
					if (flag7)
					{
						flag7 = false;
						stringBuilder_2.AppendLine(value2);
					}
				}
				if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
				{
					stringBuilder2.AppendLine("10");
				}
				else
				{
					UnitPoint unitPoint_25 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape);
					double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
					double_13 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
					if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
							{
								if (!smethod_7(unitPoint_25, originPoint))
								{
									empty2 = smethod_19(unitPoint_25, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
									stringBuilder_2.AppendLine(smethod_6(unitPoint_25, ref originPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_26 = new UnitPoint
								{
									X = originPoint.XWhole,
									Y = originPoint.YWhole
								};
								empty4 = smethod_11(leadPoint2.LeadOutObject, num9, double_5, bevelCuttingType);
								empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_13, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								if (smethod_9(ref stringBuilder_2, empty4))
								{
									num9 = double_13;
								}
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_26) + "+" + empty2);
							}
						}
						else if (leadPoint2.LeadOutLength > 0.0)
						{
							empty4 = smethod_11(leadPoint2.LeadOutObject, num9, double_5, bevelCuttingType);
							empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_13, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							if (smethod_9(ref stringBuilder_2, empty4))
							{
								num9 = double_13;
							}
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
						{
							if (!smethod_7(unitPoint_25, originPoint))
							{
								empty2 = smethod_19(unitPoint_25, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
								stringBuilder_2.AppendLine(smethod_6(unitPoint_25, ref originPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint_27 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty4 = smethod_11(leadPoint2.LeadOutObject, num9, double_5, bevelCuttingType);
							empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_13, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							if (smethod_9(ref stringBuilder_2, empty4))
							{
								num9 = double_13;
							}
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_27) + "+" + empty2);
						}
					}
					else if (leadPoint2.LeadOutLength > 0.0)
					{
						empty4 = smethod_11(leadPoint2.LeadOutObject, num9, double_5, bevelCuttingType);
						empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_13, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (smethod_9(ref stringBuilder_2, empty4))
						{
							num9 = double_13;
						}
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
					}
					stringBuilder2.AppendLine("8");
				}
				method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
			}
			leadPoint = leadPoint2;
		}
		List<string> list_3 = method_12(stringBuilder_);
		list_3 = method_13(list_3);
		list_3 = method_14(list_3);
		list_3 = method_11(list_3);
		string value8 = string.Join(Environment.NewLine, list_3.ToArray());
		StringBuilder stringBuilder_3 = new StringBuilder(value8);
		method_26(string_4, stringBuilder_3);
	}

	public void TestsimulationFile(string string_4)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (StreamReader streamReader = new StreamReader(string_4))
			{
				stringBuilder.Append(streamReader.ReadToEnd());
			}
			List<string> list_ = method_12(stringBuilder);
			list_ = method_13(list_);
			list_ = method_14(list_);
			list_ = method_11(list_);
			string value = string.Join(Environment.NewLine, list_.ToArray());
			StringBuilder stringBuilder_ = new StringBuilder(value);
			string directoryName = Path.GetDirectoryName(string_4);
			string path = Path.GetFileNameWithoutExtension(string_4) + "_Modified_" + DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-tt-fffff") + ".mpg";
			string text = Path.Combine(directoryName, path);
			method_26(text, stringBuilder_);
			Common.ShowMessage(string.Format(SteelsCAM.Localization.LocalizedText.Get("Diagnostics.SavedFile"), text));
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private List<string> method_9(List<string> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		List<string> list = new List<string>();
		try
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				string text = list_0[i];
				string text2 = ((list_0.Count - 1 > i) ? list_0[i + 1] : list_0[i]);
				string text3 = ((i == 0) ? list_0[i] : list_0[i - 1]);
				double result = 0.0;
				double result2 = 0.0;
				if (text.Contains("#") && text2.Contains("#") && text3.Contains("#"))
				{
					string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
					string[] array2 = text3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
					string[] array3 = text2.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length <= 1)
					{
						continue;
					}
					List<string> list2 = ESSIImportExport.ReadLine(array[0]);
					double.TryParse(list2[0], out result);
					double.TryParse(list2[1], out result2);
					if (list2.Count > 2)
					{
						list.Add(text);
					}
					else if (result == 0.0 && result2 == 0.0)
					{
						double num = ESSIImportExport.ExtractCAngleFromEssiCode(array2[1]);
						double num2 = ESSIImportExport.ExtractCAngleFromEssiCode(array3[1]);
						if (!(Math.Abs(num - num2) <= 1.2))
						{
							list.Add(text);
						}
					}
					else
					{
						list.Add(text);
					}
				}
				else
				{
					list.Add(text);
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return list;
	}

	private List<string> method_10(List<string> list_0)
	{
		new List<Dictionary<int, double>>();
		List<List<CAngleData>> list = new List<List<CAngleData>>();
		List<string> list2 = new List<string>();
		List<int> list3 = new List<int>();
		for (int i = 0; i < list_0.Count; i++)
		{
			string text = list_0[i];
			if (!(text.Trim() == "7"))
			{
				continue;
			}
			List<CAngleData> list4 = new List<CAngleData>();
			CAngleData cAngleData = null;
			CAngleData cAngleData2 = method_16(list_0, i);
			list4.Add(cAngleData2);
			while (text.Trim() != "8")
			{
				i++;
				text = list_0[i];
				if (i >= list_0.Count)
				{
					break;
				}
				if (!text.Contains("#"))
				{
					continue;
				}
				string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
				double num = 999.0;
				if (array.Length > 1)
				{
					CAngleData cAngleData3 = new CAngleData();
					cAngleData3.Index = i;
					CAngleData cAngleData4 = cAngleData3;
					num = ESSIImportExport.ExtractCAngleFromEssiCode(array[1]);
					string[] array2 = array[0].Split(new char[2] { '+', '-' }, StringSplitOptions.RemoveEmptyEntries);
					switch (array2.Length)
					{
					case 4:
						cAngleData4.StartAngle = cAngleData?.EndAngle ?? cAngleData2.EndAngle;
						cAngleData4.EndAngle = num;
						cAngleData4.IsArc = true;
						break;
					case 2:
						cAngleData4.StartAngle = num;
						cAngleData4.EndAngle = num;
						cAngleData4.IsArc = false;
						break;
					}
					list4.Add(cAngleData4);
					cAngleData = cAngleData4;
				}
			}
			list.Add(list4);
		}
		for (int j = 0; j < list.Count; j++)
		{
			List<CAngleData> list5 = list[j];
			for (int k = 0; k < list5.Count; k++)
			{
				CAngleData cAngleData5 = list5[k];
				CAngleData cAngleData6 = ((list5.Count - 1 > j) ? list5[j + 1] : list5[j]);
				CAngleData cAngleData7 = ((j == 0) ? list5[j] : list5[j - 1]);
				double result = 0.0;
				double result2 = 0.0;
				if (!cAngleData5.IsArc)
				{
					string text2 = list_0[cAngleData5.Index];
					string[] array3 = text2.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
					List<string> list6 = ESSIImportExport.ReadLine(array3[0]);
					double.TryParse(list6[0], out result);
					double.TryParse(list6[1], out result2);
					if (result == 0.0 && result2 == 0.0 && !cAngleData6.IsArc && cAngleData7.IsArc && Math.Abs(cAngleData7.StartAngle - cAngleData6.EndAngle) <= 1.2 && !list3.Contains(cAngleData5.Index))
					{
						list3.Add(cAngleData5.Index);
					}
				}
			}
		}
		for (int l = 0; l < list_0.Count; l++)
		{
			string item = list_0[l];
			if (!list3.Contains(l))
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	private List<string> method_11(List<string> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < list_0.Count; i++)
			{
				string text = list_0[i];
				double result = 0.0;
				double result2 = 0.0;
				if (text.Contains("#"))
				{
					string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length <= 1)
					{
						continue;
					}
					List<string> list2 = ESSIImportExport.ReadLine(array[0]);
					double.TryParse(list2[0], out result);
					double.TryParse(list2[1], out result2);
					if (result == 0.0 && result2 == 0.0)
					{
						if (list2.Count > 2)
						{
							list.Add(text);
						}
						else if (i + 1 >= list_0.Count || !(list_0[i + 1].Trim() == "8"))
						{
							list.Add(text);
						}
					}
					else
					{
						list.Add(text);
					}
				}
				else
				{
					list.Add(text);
				}
			}
			return list;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return list_0;
		}
	}

	private List<string> method_12(StringBuilder stringBuilder_0)
	{
		List<string> list = stringBuilder_0.ToList();
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		List<string> list2 = new List<string>();
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i];
			if (text.Contains("#"))
			{
				string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
				double num = 999.0;
				if (array.Length > 1)
				{
					num = ESSIImportExport.ExtractDAngleFromEssiCode(array[1]);
					if (num == 0.0)
					{
						string item = $"{array[0]}#+0+0";
						list2.Add(item);
					}
					else
					{
						list2.Add(text);
					}
				}
			}
			else
			{
				list2.Add(text);
			}
		}
		return list2;
	}

	private List<string> method_13(List<string> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		double essiCodeXYTolerance = Configuration.GetConfiguration().EssiCodeXYTolerance;
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < list_0.Count; i++)
			{
				string text = list_0[i];
				double result = 0.0;
				double result2 = 0.0;
				if (text.Contains("#"))
				{
					string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length <= 1)
					{
						continue;
					}
					List<string> list2 = ESSIImportExport.ReadLine(array[0]);
					double.TryParse(list2[0], out result);
					double.TryParse(list2[1], out result2);
					string text2 = ((array.Length > 1) ? array[1] : string.Empty);
					bool flag = Math.Abs(result) > 0.0 && Math.Abs(result) < essiCodeXYTolerance;
					bool flag2 = Math.Abs(result2) > 0.0 && Math.Abs(result2) < essiCodeXYTolerance;
					if (!flag && !flag2)
					{
						list.Add(text);
						continue;
					}
					if (flag2)
					{
						result2 = 0.0;
					}
					if (flag)
					{
						result = 0.0;
					}
					if (list2.Count > 2)
					{
						list.Add(text);
						continue;
					}
					string formattedStringV = ESSIImportExport.GetFormattedStringV1(result, result2, text2);
					list.Add(formattedStringV);
					continue;
				}
				if (!text.StartsWith("-") && !text.StartsWith("+"))
				{
					list.Add(text);
					continue;
				}
				List<string> list3 = ESSIImportExport.ReadLine(text);
				if (list3 != null && list3.Count > 1)
				{
					double.TryParse(list3[0], out result);
					double.TryParse(list3[1], out result2);
					bool flag3 = Math.Abs(result) > 0.0 && Math.Abs(result) < essiCodeXYTolerance;
					bool flag4 = Math.Abs(result2) > 0.0 && Math.Abs(result2) < essiCodeXYTolerance;
					if (!flag3 && !flag4)
					{
						list.Add(text);
						continue;
					}
					if (flag4)
					{
						result2 = 0.0;
					}
					if (flag3)
					{
						result = 0.0;
					}
					if (list3.Count > 2)
					{
						list.Add(text);
						continue;
					}
					string formattedStringV2 = ESSIImportExport.GetFormattedStringV1(result, result2, string.Empty);
					list.Add(formattedStringV2);
				}
				else
				{
					list.Add(text);
				}
			}
			return list;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return list_0;
		}
	}

	private List<string> method_14(List<string> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		new List<Dictionary<int, double>>();
		List<List<CAngleData>> list = new List<List<CAngleData>>();
		List<string> list2 = new List<string>(list_0);
		for (int i = 0; i < list_0.Count; i++)
		{
			string text = list_0[i];
			if (!(text.Trim() == "7"))
			{
				continue;
			}
			List<CAngleData> list3 = new List<CAngleData>();
			CAngleData cAngleData = null;
			CAngleData cAngleData2 = method_16(list_0, i);
			list3.Add(cAngleData2);
			while (text.Trim() != "8")
			{
				i++;
				text = list_0[i];
				if (i >= list_0.Count)
				{
					break;
				}
				if (!text.Contains("#"))
				{
					continue;
				}
				string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
				double num = 999.0;
				if (array.Length > 1)
				{
					CAngleData cAngleData3 = new CAngleData();
					cAngleData3.Index = i;
					CAngleData cAngleData4 = cAngleData3;
					num = ESSIImportExport.ExtractCAngleFromEssiCode(array[1]);
					string[] array2 = array[0].Split(new char[2] { '+', '-' }, StringSplitOptions.RemoveEmptyEntries);
					switch (array2.Length)
					{
					case 4:
						cAngleData4.StartAngle = cAngleData?.EndAngle ?? cAngleData2.EndAngle;
						cAngleData4.EndAngle = num;
						cAngleData4.IsArc = true;
						break;
					case 2:
						cAngleData4.StartAngle = num;
						cAngleData4.EndAngle = num;
						cAngleData4.IsArc = false;
						break;
					}
					list3.Add(cAngleData4);
					cAngleData = cAngleData4;
				}
			}
			list.Add(list3);
		}
		if (CAngleProcessor.Process(list))
		{
			foreach (List<CAngleData> item in list)
			{
				foreach (CAngleData item2 in item)
				{
					if (item2.IsChanged)
					{
						method_15(list2, item2);
					}
				}
				if (item.Count > 1 && item[0].EndAngle != item[1].StartAngle)
				{
					item[0].StartAngle = item[1].StartAngle;
					item[0].EndAngle = item[0].StartAngle;
					method_15(list2, item[0]);
				}
			}
		}
		return list2;
	}

	private void method_15(List<string> list_0, CAngleData cangleData_0)
	{
		int index = cangleData_0.Index;
		if (index != -1)
		{
			double endAngle = cangleData_0.EndAngle;
			string text = list_0[index];
			string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
			string text2 = ((array.Length > 1) ? array[0] : string.Empty);
			List<string> list = ESSIImportExport.ReadLine(array[0]);
			bool flag = list.Count > 2;
			double num = 999.0;
			if (array.Length > 1)
			{
				num = ESSIImportExport.ExtractDAngleFromEssiCode(array[1]);
			}
			if (flag)
			{
				string.Concat(text2.Skip(2));
			}
			string arg = ((endAngle >= 0.0) ? ("+" + endAngle) : endAngle.ToString());
			string arg2 = ((num >= 0.0) ? ("+" + num) : num.ToString());
			text = $"{text2}#{arg}{arg2}";
			list_0[index] = text;
		}
	}

	private CAngleData method_16(List<string> list_0, int int_1)
	{
		CAngleData cAngleData = new CAngleData();
		cAngleData.Index = -1;
		int num = int_1 - 1;
		while (num >= 0)
		{
			string text = list_0[num];
			if (!(text.Trim() == "6"))
			{
				num--;
				continue;
			}
			while (text.Trim() != "5")
			{
				num--;
				if (num < 0)
				{
					break;
				}
				text = list_0[num];
				if (text.Contains("#"))
				{
					string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length > 1)
					{
						cAngleData.Index = num;
						double endAngle = (cAngleData.StartAngle = ESSIImportExport.ExtractCAngleFromEssiCode(array[1]));
						cAngleData.EndAngle = endAngle;
						cAngleData.IsArc = false;
						break;
					}
				}
			}
			break;
		}
		return cAngleData;
	}

	private void method_17(UnitPoint unitPoint_1, ref UnitPoint unitPoint_2, ref double double_0, ref double double_1, StringBuilder stringBuilder_0, string string_4 = null)
	{
		foreach (UnitPoint item in method_18(unitPoint_2, unitPoint_1))
		{
			string text = smethod_6(item, ref unitPoint_2, ref double_0, ref double_1);
			if (string.IsNullOrEmpty(string_4))
			{
				stringBuilder_0.AppendLine(text);
			}
			else
			{
				stringBuilder_0.AppendLine(text + string_4);
			}
		}
	}

	private List<UnitPoint> method_18(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		list.Add(unitPoint_2);
		return list;
	}

	private void method_19(string string_4)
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
		string string_5 = string.Empty;
		string string_6 = string.Empty;
		string string_7 = string.Empty;
		string empty = string.Empty;
		if (configuration.MaterialId > 0)
		{
			MaterialMaster materialMaster = new MaterialMaster();
			string_5 = materialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
		}
		if (configuration.MaterialTypeId > 0)
		{
			MaterialType materialType = new MaterialType();
			string_6 = materialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
		}
		if (configuration.MaterialThicknessId > 0)
		{
			MaterialThickness materialThickness = new MaterialThickness();
			string_7 = materialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
		}
		empty = configuration.CuttingOffset.ToString();
		method_23(stringBuilder_, configuration.SheetWidth, configuration.SheetHeight, string_5, string_6, string_7, empty);
		UnitPoint unitPoint_ = camCanvas.OriginPoint;
		UnitPoint originPoint = camCanvas.OriginPoint;
		double double_ = camCanvas.OriginPoint.X;
		double double_2 = camCanvas.OriginPoint.Y;
		string value = "88";
		string value2 = "89";
		bool flag = false;
		string_3 = "#+0+0";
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
			smethod_12(double_3, double_4, ref stringBuilder_);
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
					originPoint = new UnitPoint(double_, double_2);
					stringBuilder.AppendLine("5");
					stringBuilder_2.AppendLine(smethod_6(leadPoint3.LeadInPoint, ref originPoint, ref double_, ref double_2));
					stringBuilder2.AppendLine("6");
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
					stringBuilder.AppendLine("7");
					UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
					for (int j = 0; j < polylinePoints.Length; j++)
					{
						if (!smethod_3(polylinePoints[j], originPoint))
						{
							stringBuilder_2.AppendLine(smethod_6(polylinePoints[j], ref originPoint, ref double_, ref double_2));
						}
					}
					if (!smethod_7(leadPoint3.LeadOutPoint, originPoint))
					{
						stringBuilder_2.AppendLine(smethod_6(leadPoint3.LeadOutPoint, ref originPoint, ref double_, ref double_2));
					}
					stringBuilder2.AppendLine("8");
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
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
					smethod_12(double_3, double_4, ref stringBuilder_);
					if (double_4 > 0.0)
					{
						double_3 = double_4;
					}
					originPoint = new UnitPoint(double_, double_2);
					stringBuilder.AppendLine("5");
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder.AppendLine("78");
					}
					string text = smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2);
					string text2 = smethod_16(leadPoint2.LeadInObject, bevelCuttingType);
					stringBuilder_2.AppendLine(text + text2);
					stringBuilder2.AppendLine("6");
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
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
							string text3 = "+0+0#+0+0";
							string text4 = text3;
							if (leadPoint2.LeadInObject != null && leadPoint2.LeadInObject.ShapeParam.Bevel != null)
							{
								double cAxisStartAngle = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
								double cAxisEndAngle = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
								text4 = smethod_17(leadPoint2.LeadInObject, cAxisStartAngle, cAxisEndAngle, bevelCuttingType);
								if (string.IsNullOrEmpty(text4))
								{
									text4 = text3;
								}
							}
							smethod_8(ref stringBuilder_2, text4);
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
							if (method_30(leadPoint2.LeadInObject))
							{
								UnitPoint unitPoint_3 = new UnitPoint
								{
									X = originPoint.XWhole,
									Y = originPoint.YWhole
								};
								empty2 = smethod_18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
								stringBuilder_2.AppendLine(smethod_6(unitPoint_2, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_3) + "+" + empty2);
							}
						}
						else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
						{
							empty2 = smethod_18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_30(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_4 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty2 = smethod_18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
							stringBuilder_2.AppendLine(smethod_6(unitPoint_2, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_4) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
					{
						empty2 = smethod_18(unitPoint_2, originPoint, leadInObject, ref double_6, bevelCuttingType_);
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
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
						string value3 = string.Empty;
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
											value3 = "78";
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
													value3 = "78";
												}
											}
										}
									}
								}
								else
								{
									value3 = "77";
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
									smethod_12(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_12(double_3, double_4, ref stringBuilder_);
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
							if (!smethod_7(curveTool.CurveParam.StartPoint, originPoint))
							{
								empty2 = smethod_18(curveTool.CurveParam.StartPoint, originPoint, drawObject2, ref double_7, bevelCuttingType_2);
								stringBuilder_2.AppendLine(smethod_6(curveTool.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (flag4)
								{
									flag4 = false;
									if (drawObject3.ShapeParam.Bevel != null)
									{
										double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
								}
								if (!string.IsNullOrEmpty(value3) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value3);
								}
							}
							UnitPoint unitPoint_7 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty2 = smethod_13(curveTool, double_5, double_8, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_6(curveTool.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							continue;
						}
						case CommonEnums.eShape.Circle:
						{
							CircleTool circleTool = (CircleTool)drawObject3;
							UnitPoint unitPoint_6 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
							if (!smethod_7(unitPoint_6, originPoint))
							{
								empty2 = smethod_19(unitPoint_6, originPoint, circleTool.ShapeParam.Bevel, ref double_5, bevelCuttingType);
								stringBuilder_2.AppendLine(smethod_6(unitPoint_6, ref originPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty2 = smethod_18(unitPoint, unitPoint, circleTool, ref double_5, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool.CircleParam.CenterPoint, ref originPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
							originPoint = unitPoint;
							continue;
						}
						case CommonEnums.eShape.Arc:
						{
							ArcTool arcTool = (ArcTool)drawObject3;
							if (!smethod_7(arcTool.ArcParam.StartPoint, originPoint))
							{
								empty2 = smethod_18(arcTool.ArcParam.StartPoint, originPoint, drawObject2, ref double_7, bevelCuttingType_2);
								stringBuilder_2.AppendLine(smethod_6(arcTool.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (flag4)
								{
									flag4 = false;
									if (drawObject3.ShapeParam.Bevel != null)
									{
										double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
								}
								if (!string.IsNullOrEmpty(value3) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value3);
								}
							}
							UnitPoint unitPoint_5 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty2 = smethod_13(arcTool, double_5, double_8, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_6(arcTool.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							continue;
						}
						}
						UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
						empty2 = string.Empty;
						for (int l = 0; l < polylinePoints2.Length - 1; l++)
						{
							if (smethod_7(polylinePoints2[l], originPoint))
							{
								continue;
							}
							if (l == 0 && drawObject2 != null)
							{
								empty2 = smethod_19(polylinePoints2[l], originPoint, drawObject2.ShapeParam.Bevel, ref double_7, bevelCuttingType_2);
							}
							else
							{
								empty2 = ((l <= 0) ? string_3 : smethod_19(polylinePoints2[l], originPoint, drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType));
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints2[l], ref originPoint, ref double_, ref double_2) + empty2);
							if (!flag4)
							{
								continue;
							}
							flag4 = false;
							if (drawObject3.ShapeParam.Bevel != null)
							{
								double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
								smethod_12(double_3, double_4, ref stringBuilder_2);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
							else
							{
								double_4 = num;
								smethod_12(double_3, double_4, ref stringBuilder_2);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
						}
						if (!string.IsNullOrEmpty(value3) && configuration.BevelSetting.HeightControl)
						{
							stringBuilder_2.AppendLine(value3);
						}
						if (k == list_.Count - 1 && !smethod_7(polylinePoints2[polylinePoints2.Length - 1], originPoint))
						{
							if (drawObject3.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel)
							{
								bevelCuttingType = ((drawObject3.ShapeParam.Bevel.TopHeight > 0.0) ? BevelCuttingType.Top : BevelCuttingType.Bottom);
								double_5 = drawObject3.ShapeParam.Bevel.CAxisEndAngle;
							}
							empty2 = smethod_19(polylinePoints2[polylinePoints2.Length - 1], originPoint, drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType);
							stringBuilder_2.AppendLine(smethod_6(polylinePoints2[polylinePoints2.Length - 1], ref originPoint, ref double_, ref double_2) + empty2);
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
										if (!smethod_7(unitPoint_8, originPoint))
										{
											empty2 = smethod_19(unitPoint_8, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
											stringBuilder_2.AppendLine(smethod_6(unitPoint_8, ref originPoint, ref double_, ref double_2) + empty2);
										}
										UnitPoint unitPoint_9 = new UnitPoint
										{
											X = originPoint.XWhole,
											Y = originPoint.YWhole
										};
										empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
										stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_9) + "+" + empty2);
									}
								}
								else if (leadPoint2.LeadOutLength > 0.0)
								{
									empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
									stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
								}
							}
							else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
							{
								if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
								{
									if (!smethod_7(unitPoint_8, originPoint))
									{
										empty2 = smethod_19(unitPoint_8, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
										stringBuilder_2.AppendLine(smethod_6(unitPoint_8, ref originPoint, ref double_, ref double_2) + empty2);
									}
									UnitPoint unitPoint_10 = new UnitPoint
									{
										X = originPoint.XWhole,
										Y = originPoint.YWhole
									};
									empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
									stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_10) + "+" + empty2);
								}
							}
							else if (leadPoint2.LeadOutLength > 0.0)
							{
								empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
							}
						}
						stringBuilder2.AppendLine("8");
					}
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
				}
				else
				{
					if (leadPoint2.LeadInObject.ShapeParam.Bevel != null && !leadPoint2.LeadInObject.ShapeParam.Bevel.IsTemp)
					{
						double_4 = leadPoint2.LeadInObject.ShapeParam.Bevel.FeedRate;
						smethod_12(double_3, double_4, ref stringBuilder_);
						if (double_4 > 0.0)
						{
							double_3 = double_4;
						}
					}
					else
					{
						double_4 = num;
						smethod_12(double_3, double_4, ref stringBuilder_);
						if (double_4 > 0.0)
						{
							double_3 = double_4;
						}
					}
					originPoint = new UnitPoint(double_, double_2);
					stringBuilder.AppendLine("5");
					if (configuration.BevelSetting.HeightControl)
					{
						stringBuilder.AppendLine("78");
					}
					UnitPoint unitPoint_11 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
					double double_9 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
					string text5 = smethod_20(unitPoint_11, originPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
					stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + text5);
					IBevel bevel = ((leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel);
					if (bevel != null && leadPoint2.IsBevelPiercing)
					{
						double cAxisStartAngle2 = bevel.CAxisStartAngle;
						double num2 = ((bevelCuttingType == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
						string text6 = ((cAxisStartAngle2 >= 0.0) ? ("+" + cAxisStartAngle2) : cAxisStartAngle2.ToString());
						string text7 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
						string value4 = "+0+0#" + text6 + text7.ToString();
						stringBuilder_2.AppendLine(value4);
					}
					stringBuilder2.AppendLine("6");
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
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
					UnitPoint unitPoint_12 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
					double num3 = 0.0;
					double num4 = 0.0;
					double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
					double double_10 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
					if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (method_30(leadPoint2.LeadInObject))
							{
								UnitPoint unitPoint_13 = new UnitPoint
								{
									X = originPoint.XWhole,
									Y = originPoint.YWhole
								};
								empty3 = smethod_22(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
								empty2 = smethod_20(unitPoint_12, originPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								stringBuilder_2.AppendLine(smethod_6(unitPoint_12, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_13) + "+" + empty2);
							}
						}
						else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
						{
							empty3 = smethod_22(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_20(unitPoint_12, originPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_30(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_14 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty3 = smethod_22(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_20(unitPoint_12, originPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							stringBuilder_2.AppendLine(smethod_6(unitPoint_12, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_14) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
					{
						empty3 = smethod_22(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
						empty2 = smethod_20(unitPoint_12, originPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty3);
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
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
						if (drawObject6.ShapeParam.HasBevel())
						{
							num3 = double_5;
							num4 = double_10;
							double_5 = drawObject6.ShapeParam.Bevel.CAxisStartAngle;
							double_10 = drawObject6.ShapeParam.Bevel.CAxisEndAngle;
						}
						else
						{
							num3 = double_5;
							num4 = double_10;
						}
						string value5 = string.Empty;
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
											value5 = "78";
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
													value5 = "78";
												}
											}
										}
									}
								}
								else
								{
									value5 = "77";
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
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_12(double_3, double_4, ref stringBuilder_2);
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
							if (!smethod_7(curveTool2.CurveParam.StartPoint, originPoint))
							{
								if (drawObject5 == null && m == 0)
								{
									empty3 = smethod_22(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_23(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									stringBuilder_2.AppendLine(smethod_6(curveTool2.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
									if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value5);
									}
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_22(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_23(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (flag5 = smethod_26(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_2.AppendLine(value);
									}
									stringBuilder_2.AppendLine(smethod_6(curveTool2.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
									if (flag5)
									{
										flag5 = false;
										stringBuilder_2.AppendLine(value2);
									}
									if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value5);
									}
								}
							}
							if (flag6)
							{
								flag6 = false;
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
							UnitPoint unitPoint_16 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty3 = smethod_22(curveTool2, double_5, double_10, bevelCuttingType);
							empty2 = smethod_23(curveTool2, double_5, double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							if (flag5 = smethod_26(curveTool2, middleLoopObjects, bool_))
							{
								stringBuilder_2.AppendLine(value);
							}
							stringBuilder_2.AppendLine(smethod_6(curveTool2.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(curveTool2.CurveParam.CenterPoint, ref unitPoint_16) + ((curveTool2.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							if (flag5)
							{
								flag5 = false;
								stringBuilder_2.AppendLine(value2);
							}
							continue;
						}
						case CommonEnums.eShape.Circle:
						{
							CircleTool circleTool2 = (CircleTool)drawObject6;
							unitPoint_12 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
							empty3 = smethod_22(circleTool2, double_5, double_10, bevelCuttingType);
							empty2 = smethod_24(circleTool2.ShapeParam.Bevel, double_5, double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							stringBuilder_2.AppendLine(smethod_6(unitPoint_12, ref originPoint, ref double_, ref double_2) + empty2);
							UnitPoint unitPoint2 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty3 = smethod_22(circleTool2, double_5, double_10, bevelCuttingType);
							empty2 = smethod_23(circleTool2, double_5, double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							stringBuilder_2.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool2.CircleParam.CenterPoint, ref originPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
							originPoint = unitPoint2;
							continue;
						}
						case CommonEnums.eShape.Arc:
						{
							ArcTool arcTool2 = (ArcTool)drawObject6;
							if (!smethod_7(arcTool2.ArcParam.StartPoint, originPoint))
							{
								if (drawObject5 == null && m == 0)
								{
									empty3 = smethod_22(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_23(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									stringBuilder_2.AppendLine(smethod_6(arcTool2.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
									if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value5);
									}
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_22(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_23(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (flag5 = smethod_26(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_2.AppendLine(value);
									}
									stringBuilder_2.AppendLine(smethod_6(arcTool2.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
									if (flag5)
									{
										flag5 = false;
										stringBuilder_.AppendLine(value2);
									}
									if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
									{
										stringBuilder_2.AppendLine(value5);
									}
								}
							}
							if (flag6)
							{
								flag6 = false;
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
							}
							UnitPoint unitPoint_15 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty3 = smethod_22(arcTool2, double_5, double_10, bevelCuttingType);
							empty2 = smethod_23(arcTool2, double_5, double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							if (flag5 = smethod_26(arcTool2, middleLoopObjects, bool_))
							{
								stringBuilder_2.AppendLine(value);
							}
							stringBuilder_2.AppendLine(smethod_6(arcTool2.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(arcTool2.ArcParam.CenterPoint, ref unitPoint_15) + ((arcTool2.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							if (flag5)
							{
								flag5 = false;
								stringBuilder_2.AppendLine(value2);
							}
							continue;
						}
						}
						UnitPoint[] polylinePoints3 = drawObject6.GetPolylinePoints(isAllPoints: true);
						for (int n = 0; n < polylinePoints3.Length - 1; n++)
						{
							if (smethod_7(polylinePoints3[n], originPoint))
							{
								continue;
							}
							if (n == 0)
							{
								if (drawObject5 == null)
								{
									empty3 = smethod_22(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_23(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_12(double_3, double_4, ref stringBuilder_2);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_22(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_23(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									if (flag5 = smethod_26(drawObject5, middleLoopObjects, bool_))
									{
										stringBuilder_2.AppendLine(value);
									}
								}
							}
							else
							{
								if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
								{
									double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_12(double_3, double_4, ref stringBuilder_2);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								empty3 = smethod_22(drawObject6, num3, num4, bevelCuttingType);
								empty2 = smethod_24(drawObject6.ShapeParam.Bevel, num3, num4, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								if (flag5 = smethod_26(drawObject6, middleLoopObjects, bool_))
								{
									stringBuilder_2.AppendLine(value);
								}
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints3[n], ref originPoint, ref double_, ref double_2) + empty2);
							if (flag5)
							{
								flag5 = false;
								stringBuilder_.AppendLine(value2);
							}
						}
						if (!string.IsNullOrEmpty(value5) && configuration.BevelSetting.HeightControl)
						{
							stringBuilder_2.AppendLine(value5);
						}
						if (m != drawObjects.Count - 1 || smethod_7(polylinePoints3[polylinePoints3.Length - 1], originPoint))
						{
							continue;
						}
						if (drawObject6.ShapeParam.Bevel != null && !drawObject6.ShapeParam.Bevel.IsTemp)
						{
							double_4 = drawObject6.ShapeParam.Bevel.FeedRate;
							smethod_12(double_3, double_4, ref stringBuilder_2);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
						else
						{
							double_4 = num;
							smethod_12(double_3, double_4, ref stringBuilder_2);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
						empty2 = smethod_24(drawObject6.ShapeParam.Bevel, double_5, double_10, bevelCuttingType);
						empty3 = smethod_22(drawObject6, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty3);
						if (flag5 = smethod_26(drawObject6, middleLoopObjects, bool_))
						{
							stringBuilder_2.AppendLine(value);
						}
						stringBuilder_2.AppendLine(smethod_6(polylinePoints3[polylinePoints3.Length - 1], ref originPoint, ref double_, ref double_2) + empty2);
						if (flag5)
						{
							flag5 = false;
							stringBuilder_2.AppendLine(value2);
						}
					}
					if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
					{
						stringBuilder2.AppendLine("10");
					}
					else
					{
						UnitPoint unitPoint_17 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape);
						if (leadPoint2.LeadOutObject.ShapeParam.HasBevel())
						{
							double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
							double_10 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
						}
						if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
						{
							if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
							{
								if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
								{
									if (!smethod_7(unitPoint_17, originPoint))
									{
										empty2 = smethod_21(unitPoint_17, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
										stringBuilder_2.AppendLine(smethod_6(unitPoint_17, ref originPoint, ref double_, ref double_2) + empty2);
									}
									UnitPoint unitPoint_18 = new UnitPoint
									{
										X = originPoint.XWhole,
										Y = originPoint.YWhole
									};
									empty3 = smethod_22(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
									empty2 = smethod_20(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
									smethod_8(ref stringBuilder_2, empty3);
									stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_18) + "+" + empty2);
								}
							}
							else if (leadPoint2.LeadOutLength > 0.0)
							{
								empty3 = smethod_22(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
								empty2 = smethod_20(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
							}
						}
						else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
							{
								if (!smethod_7(unitPoint_17, originPoint))
								{
									empty2 = smethod_21(unitPoint_17, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
									stringBuilder_2.AppendLine(smethod_6(unitPoint_17, ref originPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_19 = new UnitPoint
								{
									X = originPoint.XWhole,
									Y = originPoint.YWhole
								};
								empty3 = smethod_22(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
								empty2 = smethod_20(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty3);
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_19) + "+" + empty2);
							}
						}
						else if (leadPoint2.LeadOutLength > 0.0)
						{
							empty3 = smethod_22(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_20(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty3);
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
						}
						stringBuilder2.AppendLine("8");
					}
					method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
				}
			}
			else
			{
				double_4 = leadPoint2.DrawObjects.First().ShapeParam.Bevel.FeedRate;
				smethod_12(double_3, double_4, ref stringBuilder_);
				if (double_4 > 0.0)
				{
					double_3 = double_4;
				}
				originPoint = new UnitPoint(double_, double_2);
				stringBuilder.AppendLine("5");
				if (configuration.BevelSetting.HeightControl)
				{
					stringBuilder.AppendLine("78");
				}
				double double_11 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
				empty2 = smethod_19(leadPoint2.LeadInPoint, originPoint, leadPoint2.LeadInObject.ShapeParam.Bevel, ref double_11, bevelCuttingType);
				stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
				IBevel bevel2 = ((leadPoint2.LeadInLength == 0.0) ? leadPoint2.DrawObjects[0].ShapeParam.Bevel : leadPoint2.LeadInObject.ShapeParam.Bevel);
				if (bevel2 != null && leadPoint2.IsBevelPiercing)
				{
					double cAxisStartAngle3 = bevel2.CAxisStartAngle;
					double num5 = ((bevelCuttingType == BevelCuttingType.Top) ? bevel2.TopAngle : bevel2.BottomAngle);
					string text8 = ((cAxisStartAngle3 >= 0.0) ? ("+" + cAxisStartAngle3) : cAxisStartAngle3.ToString());
					string text9 = ((num5 >= 0.0) ? ("+" + num5) : num5.ToString());
					string value6 = "+0+0#" + text8 + text9.ToString();
					stringBuilder_2.AppendLine(value6);
				}
				stringBuilder2.AppendLine("6");
				method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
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
				UnitPoint unitPoint_20 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
				double num6 = 0.0;
				double num7 = 0.0;
				double_5 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
				double double_12 = leadPoint2.LeadInObject.ShapeParam.Bevel.CAxisEndAngle;
				if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
				{
					if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_30(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_21 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty4 = smethod_17(leadPoint2.LeadInObject, double_5, double_12, bevelCuttingType);
							empty2 = smethod_18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_12, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							stringBuilder_2.AppendLine(smethod_6(unitPoint_20, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_21) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
					{
						empty4 = smethod_17(leadPoint2.LeadInObject, double_5, double_12, bevelCuttingType);
						empty2 = smethod_18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_12, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
					}
				}
				else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					if (method_30(leadPoint2.LeadInObject))
					{
						UnitPoint unitPoint_22 = new UnitPoint
						{
							X = originPoint.XWhole,
							Y = originPoint.YWhole
						};
						empty4 = smethod_17(leadPoint2.LeadInObject, double_5, double_12, bevelCuttingType);
						empty2 = smethod_18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_12, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						stringBuilder_2.AppendLine(smethod_6(unitPoint_20, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_22) + "+" + empty2);
					}
				}
				else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(originPoint))
				{
					empty4 = smethod_17(leadPoint2.LeadInObject, double_5, double_12, bevelCuttingType);
					empty2 = smethod_18(unitPoint_20, originPoint, leadPoint2.LeadInObject, ref double_12, bevelCuttingType);
					smethod_8(ref stringBuilder_2, empty4);
					stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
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
					num7 = double_12;
					double_5 = drawObject9.ShapeParam.Bevel.CAxisStartAngle;
					double_12 = drawObject9.ShapeParam.Bevel.CAxisEndAngle;
					string value7 = string.Empty;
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
										value7 = "78";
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
												value7 = "78";
											}
										}
									}
								}
							}
							else
							{
								value7 = "77";
							}
						}
					}
					switch (drawObject9.ObjectType)
					{
					case CommonEnums.eShape.Curve:
					{
						CurveTool curveTool3 = (CurveTool)drawObject9;
						if (!smethod_7(curveTool3.CurveParam.StartPoint, originPoint))
						{
							if (drawObject8 == null && num8 == 0)
							{
								empty4 = smethod_17(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								empty2 = smethod_13(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								stringBuilder_2.AppendLine(smethod_6(curveTool3.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value7);
								}
							}
							else
							{
								empty4 = smethod_17(drawObject8, num6, num7, bevelCuttingType);
								empty2 = smethod_13(drawObject8, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
								{
									stringBuilder_2.AppendLine(value);
								}
								stringBuilder_2.AppendLine(smethod_6(curveTool3.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (flag7)
								{
									flag7 = false;
									stringBuilder_2.AppendLine(value2);
								}
								if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value7);
								}
							}
						}
						UnitPoint unitPoint_24 = new UnitPoint
						{
							X = originPoint.XWhole,
							Y = originPoint.YWhole
						};
						empty4 = smethod_17(curveTool3, double_5, double_12, bevelCuttingType);
						empty2 = smethod_13(curveTool3, double_5, double_12, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (flag7 = smethod_26(curveTool3, middleLoopObjects2, bool_2))
						{
							stringBuilder_2.AppendLine(value);
						}
						stringBuilder_2.AppendLine(smethod_6(curveTool3.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(curveTool3.CurveParam.CenterPoint, ref unitPoint_24) + ((curveTool3.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
						if (flag7)
						{
							flag7 = false;
							stringBuilder_2.AppendLine(value2);
						}
						continue;
					}
					case CommonEnums.eShape.Circle:
					{
						CircleTool circleTool3 = (CircleTool)drawObject9;
						unitPoint_20 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
						empty4 = smethod_17(circleTool3, double_5, double_12, bevelCuttingType);
						empty2 = smethod_14(circleTool3.ShapeParam.Bevel, double_5, double_12, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						stringBuilder_2.AppendLine(smethod_6(unitPoint_20, ref originPoint, ref double_, ref double_2) + empty2);
						UnitPoint unitPoint3 = new UnitPoint
						{
							X = originPoint.XWhole,
							Y = originPoint.YWhole
						};
						empty4 = smethod_17(circleTool3, double_5, double_12, bevelCuttingType);
						empty2 = smethod_13(circleTool3, double_5, double_12, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						stringBuilder_2.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool3.CircleParam.CenterPoint, ref originPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
						originPoint = unitPoint3;
						continue;
					}
					case CommonEnums.eShape.Arc:
					{
						ArcTool arcTool3 = (ArcTool)drawObject9;
						if (!smethod_7(arcTool3.ArcParam.StartPoint, originPoint))
						{
							if (drawObject8 == null && num8 == 0)
							{
								empty4 = smethod_17(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								empty2 = smethod_13(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								stringBuilder_2.AppendLine(smethod_6(arcTool3.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value7);
								}
							}
							else
							{
								empty4 = smethod_17(drawObject8, num6, num7, bevelCuttingType);
								empty2 = smethod_13(drawObject8, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
								{
									stringBuilder_2.AppendLine(value);
								}
								stringBuilder_2.AppendLine(smethod_6(arcTool3.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
								if (flag7)
								{
									flag7 = false;
									stringBuilder_2.AppendLine(value2);
								}
								if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_2.AppendLine(value7);
								}
							}
						}
						UnitPoint unitPoint_23 = new UnitPoint
						{
							X = originPoint.XWhole,
							Y = originPoint.YWhole
						};
						empty4 = smethod_17(arcTool3, double_5, double_12, bevelCuttingType);
						empty2 = smethod_13(arcTool3, double_5, double_12, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (flag7 = smethod_26(arcTool3, middleLoopObjects2, bool_2))
						{
							stringBuilder_2.AppendLine(value);
						}
						stringBuilder_2.AppendLine(smethod_6(arcTool3.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(arcTool3.ArcParam.CenterPoint, ref unitPoint_23) + ((arcTool3.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
						if (flag7)
						{
							flag7 = false;
							stringBuilder_2.AppendLine(value2);
						}
						continue;
					}
					}
					UnitPoint[] polylinePoints4 = drawObject9.GetPolylinePoints(isAllPoints: true);
					for (int num9 = 0; num9 < polylinePoints4.Length - 1; num9++)
					{
						if (smethod_7(polylinePoints4[num9], originPoint))
						{
							continue;
						}
						if (drawObject8 == null && num8 == 0)
						{
							empty4 = smethod_17(drawObject9, num6, num7, bevelCuttingType);
							empty2 = smethod_14(drawObject9.ShapeParam.Bevel, num6, num7, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
							{
								stringBuilder_2.AppendLine(value);
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints4[num9], ref originPoint, ref double_, ref double_2) + empty2);
							if (flag7)
							{
								flag7 = false;
								stringBuilder_2.AppendLine(value2);
							}
						}
						else
						{
							empty4 = smethod_17(drawObject8, num6, num7, bevelCuttingType);
							empty2 = smethod_14(drawObject8.ShapeParam.Bevel, num6, num7, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
							{
								stringBuilder_2.AppendLine(value);
							}
							stringBuilder_2.AppendLine(smethod_6(polylinePoints4[num9], ref originPoint, ref double_, ref double_2) + empty2);
							if (flag7)
							{
								flag7 = false;
								stringBuilder_2.AppendLine(value2);
							}
						}
					}
					if (!string.IsNullOrEmpty(value7) && configuration.BevelSetting.HeightControl)
					{
						stringBuilder_2.AppendLine(value7);
					}
					if (num8 == drawObjects2.Count - 1 && !smethod_7(polylinePoints4[polylinePoints4.Length - 1], originPoint))
					{
						empty2 = smethod_14(drawObject9.ShapeParam.Bevel, double_5, double_12, bevelCuttingType);
						empty4 = smethod_17(drawObject9, double_5, double_12, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						if (flag7 = smethod_26(drawObject9, middleLoopObjects2, bool_2))
						{
							stringBuilder_2.AppendLine(value);
						}
						stringBuilder_2.AppendLine(smethod_6(polylinePoints4[polylinePoints4.Length - 1], ref originPoint, ref double_, ref double_2) + empty2);
						if (flag7)
						{
							flag7 = false;
							stringBuilder_2.AppendLine(value2);
						}
					}
				}
				if (leadPoint2.OperationMode == CommonEnums.eOperationMode.Marking)
				{
					stringBuilder2.AppendLine("10");
				}
				else
				{
					UnitPoint unitPoint_25 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LoPointOnShape : leadPoint2.LiloPointOnShape);
					double_5 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
					double_12 = leadPoint2.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle;
					if (leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
						{
							if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
							{
								if (!smethod_7(unitPoint_25, originPoint))
								{
									empty2 = smethod_19(unitPoint_25, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
									stringBuilder_2.AppendLine(smethod_6(unitPoint_25, ref originPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_26 = new UnitPoint
								{
									X = originPoint.XWhole,
									Y = originPoint.YWhole
								};
								empty4 = smethod_17(leadPoint2.LeadOutObject, double_5, double_12, bevelCuttingType);
								empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_12, bevelCuttingType);
								smethod_8(ref stringBuilder_2, empty4);
								stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_26) + "+" + empty2);
							}
						}
						else if (leadPoint2.LeadOutLength > 0.0)
						{
							empty4 = smethod_17(leadPoint2.LeadOutObject, double_5, double_12, bevelCuttingType);
							empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_12, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
						{
							if (!smethod_7(unitPoint_25, originPoint))
							{
								empty2 = smethod_19(unitPoint_25, originPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
								stringBuilder_2.AppendLine(smethod_6(unitPoint_25, ref originPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint_27 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							empty4 = smethod_17(leadPoint2.LeadOutObject, double_5, double_12, bevelCuttingType);
							empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_12, bevelCuttingType);
							smethod_8(ref stringBuilder_2, empty4);
							stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_27) + "+" + empty2);
						}
					}
					else if (leadPoint2.LeadOutLength > 0.0)
					{
						empty4 = smethod_17(leadPoint2.LeadOutObject, double_5, double_12, bevelCuttingType);
						empty2 = smethod_18(leadPoint2.LeadOutPoint, originPoint, leadPoint2.LeadOutObject, ref double_12, bevelCuttingType);
						smethod_8(ref stringBuilder_2, empty4);
						stringBuilder_2.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
					}
					stringBuilder2.AppendLine("8");
				}
				method_25(stringBuilder, stringBuilder_2, stringBuilder2, stringBuilder_);
			}
			leadPoint = leadPoint2;
		}
		method_26(string_4, stringBuilder_);
	}

	private void method_20(string string_4)
	{
		if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
		{
			method_21(string_4);
			return;
		}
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
		string string_5 = string.Empty;
		string string_6 = string.Empty;
		string string_7 = string.Empty;
		string empty = string.Empty;
		if (configuration.MaterialId > 0)
		{
			MaterialMaster materialMaster = new MaterialMaster();
			string_5 = materialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
		}
		if (configuration.MaterialTypeId > 0)
		{
			MaterialType materialType = new MaterialType();
			string_6 = materialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
		}
		if (configuration.MaterialThicknessId > 0)
		{
			MaterialThickness materialThickness = new MaterialThickness();
			string_7 = materialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
		}
		empty = configuration.CuttingOffset.ToString();
		method_23(stringBuilder, configuration.SheetWidth, configuration.SheetHeight, string_5, string_6, string_7, empty);
		UnitPoint unitPoint_ = camCanvas.OriginPoint;
		UnitPoint originPoint = camCanvas.OriginPoint;
		double double_ = camCanvas.OriginPoint.X;
		double double_2 = camCanvas.OriginPoint.Y;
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
				stringBuilder.AppendLine($"{leadPoint.CamShape.Id}|{leadPoint.CamShape.UniqueID}");
				stringBuilder.AppendLine("4");
			}
			if (leadPoint is RemnantLeadPoint)
			{
				LeadPoint leadPoint2 = leadPoint;
				RemnantTool remnantTool = (RemnantTool)leadPoint2.DrawObjects.First();
				originPoint = new UnitPoint(double_, double_2);
				stringBuilder2.AppendLine("5");
				stringBuilder3.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2));
				stringBuilder4.AppendLine("6");
				method_25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
				stringBuilder2.AppendLine("7");
				UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
				for (int j = 0; j < polylinePoints.Length; j++)
				{
					if (!smethod_3(polylinePoints[j], originPoint))
					{
						stringBuilder3.AppendLine(smethod_6(polylinePoints[j], ref originPoint, ref double_, ref double_2));
					}
				}
				if (!smethod_7(leadPoint2.LeadOutPoint, originPoint))
				{
					stringBuilder3.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2));
				}
				stringBuilder4.AppendLine("8");
				method_25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
				continue;
			}
			_ = leadPoint.OriginalDrawObject;
			originPoint = new UnitPoint(double_, double_2);
			stringBuilder2.AppendLine("5");
			stringBuilder3.AppendLine(smethod_6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2));
			stringBuilder4.AppendLine("6");
			method_25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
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
					if (method_30(leadPoint.LeadInObject))
					{
						UnitPoint unitPoint_3 = new UnitPoint
						{
							X = originPoint.XWhole,
							Y = originPoint.YWhole
						};
						ArcParameter arcParameter = leadPoint.LeadInObject.ShapeParam as ArcParameter;
						stringBuilder3.AppendLine(smethod_6(unitPoint_2, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadInArcCenterPoint, ref unitPoint_3) + ((arcParameter.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
					}
				}
				else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
				{
					stringBuilder3.AppendLine(smethod_6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
				}
			}
			else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
			{
				if (method_30(leadPoint.LeadInObject))
				{
					UnitPoint unitPoint_4 = new UnitPoint
					{
						X = originPoint.XWhole,
						Y = originPoint.YWhole
					};
					ArcParameter arcParameter2 = leadPoint.LeadInObject.ShapeParam as ArcParameter;
					stringBuilder3.AppendLine(smethod_6(unitPoint_2, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadInArcCenterPoint, ref unitPoint_4) + ((arcParameter2.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
				}
			}
			else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
			{
				stringBuilder3.AppendLine(smethod_6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2) + empty2);
			}
			List<IDrawObject> list_ = leadPoint.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint);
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
					if (!smethod_7(curveTool.CurveParam.StartPoint, originPoint))
					{
						stringBuilder3.AppendLine(smethod_6(curveTool.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
					}
					UnitPoint unitPoint_7 = new UnitPoint
					{
						X = originPoint.XWhole,
						Y = originPoint.YWhole
					};
					stringBuilder3.AppendLine(smethod_6(curveTool.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
					continue;
				}
				case CommonEnums.eShape.Circle:
				{
					CircleTool circleTool = (CircleTool)drawObject;
					UnitPoint unitPoint_6 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape);
					if (!smethod_7(unitPoint_6, originPoint))
					{
						stringBuilder3.AppendLine(smethod_6(unitPoint_6, ref originPoint, ref double_, ref double_2) + empty2);
					}
					UnitPoint unitPoint = new UnitPoint
					{
						X = originPoint.XWhole,
						Y = originPoint.YWhole
					};
					stringBuilder3.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool.CircleParam.CenterPoint, ref originPoint) + ((leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
					originPoint = unitPoint;
					continue;
				}
				case CommonEnums.eShape.Arc:
				{
					ArcTool arcTool = (ArcTool)drawObject;
					if (!smethod_7(arcTool.ArcParam.StartPoint, originPoint))
					{
						stringBuilder3.AppendLine(smethod_6(arcTool.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + empty2);
					}
					UnitPoint unitPoint_5 = new UnitPoint
					{
						X = originPoint.XWhole,
						Y = originPoint.YWhole
					};
					stringBuilder3.AppendLine(smethod_6(arcTool.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
					continue;
				}
				}
				UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
				for (int l = 0; l < polylinePoints2.Length - 1; l++)
				{
					if (!smethod_7(polylinePoints2[l], originPoint))
					{
						stringBuilder3.AppendLine(smethod_6(polylinePoints2[l], ref originPoint, ref double_, ref double_2) + empty2);
					}
				}
				if (k == list_.Count - 1 && !smethod_7(polylinePoints2[polylinePoints2.Length - 1], originPoint))
				{
					stringBuilder3.AppendLine(smethod_6(polylinePoints2[polylinePoints2.Length - 1], ref originPoint, ref double_, ref double_2) + empty2);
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
								if (!smethod_7(unitPoint_8, originPoint))
								{
									stringBuilder3.AppendLine(smethod_6(unitPoint_8, ref originPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_9 = new UnitPoint
								{
									X = originPoint.XWhole,
									Y = originPoint.YWhole
								};
								ArcParameter arcParameter3 = leadPoint.LeadOutObject.ShapeParam as ArcParameter;
								stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_9) + ((arcParameter3.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							}
						}
						else if (leadPoint.LeadOutLength > 0.0)
						{
							stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
						{
							if (!smethod_7(unitPoint_8, originPoint))
							{
								stringBuilder3.AppendLine(smethod_6(unitPoint_8, ref originPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint_10 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							ArcParameter arcParameter4 = leadPoint.LeadOutObject.ShapeParam as ArcParameter;
							stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_10) + ((arcParameter4.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
						}
					}
					else if (leadPoint.LeadOutLength > 0.0)
					{
						stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + empty2);
					}
				}
				stringBuilder4.AppendLine("8");
			}
			method_25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
		}
		List<string> list_2 = stringBuilder.ToList();
		list_2 = method_13(list_2);
		string value = string.Join(Environment.NewLine, list_2.ToArray());
		StringBuilder stringBuilder_ = new StringBuilder(value);
		method_26(string_4, stringBuilder_);
	}

	private void method_21(string string_4)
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
		string string_5 = string.Empty;
		string string_6 = string.Empty;
		string string_7 = string.Empty;
		string empty = string.Empty;
		if (configuration.MaterialId > 0)
		{
			MaterialMaster materialMaster = new MaterialMaster();
			string_5 = materialMaster.FetchMaterialNameByMaterialID(configuration.MaterialId);
		}
		if (configuration.MaterialTypeId > 0)
		{
			MaterialType materialType = new MaterialType();
			string_6 = materialType.FetchMaterialTypeNameByMaterialTypeID(configuration.MaterialTypeId);
		}
		if (configuration.MaterialThicknessId > 0)
		{
			MaterialThickness materialThickness = new MaterialThickness();
			string_7 = materialThickness.FetchThicknessByMaterialThicknessID(configuration.MaterialThicknessId);
		}
		empty = configuration.CuttingOffset.ToString();
		method_23(stringBuilder, configuration.SheetWidth, configuration.SheetHeight, string_5, string_6, string_7, empty);
		UnitPoint unitPoint_ = camCanvas.OriginPoint;
		UnitPoint originPoint = camCanvas.OriginPoint;
		double double_ = camCanvas.OriginPoint.X;
		double double_2 = camCanvas.OriginPoint.Y;
		List<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(camCanvas.ToolPath);
		string text = string.Empty;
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
				originPoint = new UnitPoint(double_, double_2);
				stringBuilder2.AppendLine("5");
				stringBuilder3.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref originPoint, ref double_, ref double_2));
				stringBuilder4.AppendLine("6");
				method_25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
				stringBuilder2.AppendLine("7");
				UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
				for (int j = 0; j < polylinePoints.Length; j++)
				{
					if (!smethod_3(polylinePoints[j], originPoint))
					{
						stringBuilder3.AppendLine(smethod_6(polylinePoints[j], ref originPoint, ref double_, ref double_2));
					}
				}
				if (!smethod_7(leadPoint2.LeadOutPoint, originPoint))
				{
					stringBuilder3.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref originPoint, ref double_, ref double_2));
				}
				stringBuilder4.AppendLine("8");
				method_25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
				continue;
			}
			_ = leadPoint.OriginalDrawObject;
			originPoint = new UnitPoint(double_, double_2);
			stringBuilder2.AppendLine("5");
			stringBuilder3.AppendLine(smethod_6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2));
			stringBuilder4.AppendLine("6");
			method_25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
			if (leadPoint.OperationMode == CommonEnums.eOperationMode.Marking)
			{
				stringBuilder2.AppendLine("9");
			}
			else
			{
				stringBuilder2.AppendLine("7");
			}
			UnitPoint unitPoint_2 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape);
			IDrawObject drawObject = null;
			if (leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
			{
				if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					if (method_30(leadPoint.LeadInObject))
					{
						UnitPoint unitPoint_3 = new UnitPoint
						{
							X = originPoint.XWhole,
							Y = originPoint.YWhole
						};
						ArcParameter arcParameter = leadPoint.LeadInObject.ShapeParam as ArcParameter;
						stringBuilder3.AppendLine(smethod_6(unitPoint_2, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadInArcCenterPoint, ref unitPoint_3) + ((arcParameter.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
					}
				}
				else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
				{
					stringBuilder3.AppendLine(smethod_6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2) + text);
				}
			}
			else if (leadPoint.IsLeadInAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
			{
				if (method_30(leadPoint.LeadInObject))
				{
					UnitPoint unitPoint_4 = new UnitPoint
					{
						X = originPoint.XWhole,
						Y = originPoint.YWhole
					};
					ArcParameter arcParameter2 = leadPoint.LeadInObject.ShapeParam as ArcParameter;
					stringBuilder3.AppendLine(smethod_6(unitPoint_2, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadInArcCenterPoint, ref unitPoint_4) + ((arcParameter2.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
				}
			}
			else if (!leadPoint.LeadInPoint.EqualsInPrecision4(originPoint))
			{
				stringBuilder3.AppendLine(smethod_6(leadPoint.LeadInPoint, ref originPoint, ref double_, ref double_2) + text);
			}
			List<IDrawObject> list_ = leadPoint.GetLeadPointDrawingBasedOnCuttingDirection(leadPoint);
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
				IDrawObject drawObject2 = list_[k];
				if (k > 0)
				{
					drawObject = list_[k - 1];
					text = method_22(drawObject);
				}
				switch (drawObject2.ObjectType)
				{
				case CommonEnums.eShape.Curve:
				{
					CurveTool curveTool = (CurveTool)drawObject2;
					if (!smethod_7(curveTool.CurveParam.StartPoint, originPoint))
					{
						stringBuilder3.AppendLine(smethod_6(curveTool.CurveParam.StartPoint, ref originPoint, ref double_, ref double_2) + text);
					}
					UnitPoint unitPoint_7 = new UnitPoint
					{
						X = originPoint.XWhole,
						Y = originPoint.YWhole
					};
					text = method_22(drawObject2);
					stringBuilder3.AppendLine(smethod_6(curveTool.CurveParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
					continue;
				}
				case CommonEnums.eShape.Circle:
				{
					CircleTool circleTool = (CircleTool)drawObject2;
					UnitPoint unitPoint_6 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape);
					if (!smethod_7(unitPoint_6, originPoint))
					{
						stringBuilder3.AppendLine(smethod_6(unitPoint_6, ref originPoint, ref double_, ref double_2) + text);
					}
					UnitPoint unitPoint = new UnitPoint
					{
						X = originPoint.XWhole,
						Y = originPoint.YWhole
					};
					stringBuilder3.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool.CircleParam.CenterPoint, ref originPoint) + ((leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + text);
					originPoint = unitPoint;
					continue;
				}
				case CommonEnums.eShape.Arc:
				{
					ArcTool arcTool = (ArcTool)drawObject2;
					if (!smethod_7(arcTool.ArcParam.StartPoint, originPoint))
					{
						stringBuilder3.AppendLine(smethod_6(arcTool.ArcParam.StartPoint, ref originPoint, ref double_, ref double_2) + text);
					}
					UnitPoint unitPoint_5 = new UnitPoint
					{
						X = originPoint.XWhole,
						Y = originPoint.YWhole
					};
					text = method_22(drawObject2);
					stringBuilder3.AppendLine(smethod_6(arcTool.ArcParam.EndPoint, ref originPoint, ref double_, ref double_2) + smethod_5(arcTool.ArcParam.CenterPoint, ref unitPoint_5) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
					continue;
				}
				}
				UnitPoint[] polylinePoints2 = drawObject2.GetPolylinePoints(isAllPoints: true);
				for (int l = 0; l < polylinePoints2.Length - 1; l++)
				{
					if (!smethod_7(polylinePoints2[l], originPoint))
					{
						stringBuilder3.AppendLine(smethod_6(polylinePoints2[l], ref originPoint, ref double_, ref double_2) + text);
					}
				}
				if (k == list_.Count - 1)
				{
					text = method_22(drawObject2);
					if (!smethod_7(polylinePoints2[polylinePoints2.Length - 1], originPoint))
					{
						stringBuilder3.AppendLine(smethod_6(polylinePoints2[polylinePoints2.Length - 1], ref originPoint, ref double_, ref double_2) + text);
					}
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
								if (!smethod_7(unitPoint_8, originPoint))
								{
									stringBuilder3.AppendLine(smethod_6(unitPoint_8, ref originPoint, ref double_, ref double_2) + text);
								}
								UnitPoint unitPoint_9 = new UnitPoint
								{
									X = originPoint.XWhole,
									Y = originPoint.YWhole
								};
								ArcParameter arcParameter3 = leadPoint.LeadOutObject.ShapeParam as ArcParameter;
								stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_9) + ((arcParameter3.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
							}
						}
						else if (leadPoint.LeadOutLength > 0.0)
						{
							stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + text);
						}
					}
					else if (leadPoint.IsLeadOutAsArcSelected && leadPoint.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (leadPoint.LeadOutRadius > 0.0 && leadPoint.LeadOutLength > 0.0)
						{
							if (!smethod_7(unitPoint_8, originPoint))
							{
								stringBuilder3.AppendLine(smethod_6(unitPoint_8, ref originPoint, ref double_, ref double_2) + text);
							}
							UnitPoint unitPoint_10 = new UnitPoint
							{
								X = originPoint.XWhole,
								Y = originPoint.YWhole
							};
							ArcParameter arcParameter4 = leadPoint.LeadOutObject.ShapeParam as ArcParameter;
							stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + smethod_5(leadPoint.LeadOutArcCenterPoint, ref unitPoint_10) + ((arcParameter4.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + text);
						}
					}
					else if (leadPoint.LeadOutLength > 0.0)
					{
						stringBuilder3.AppendLine(smethod_6(leadPoint.LeadOutPoint, ref originPoint, ref double_, ref double_2) + text);
					}
				}
				stringBuilder4.AppendLine("8");
			}
			method_25(stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder);
		}
		List<string> list = ESSIImportExport.ResolvedESSIFileDAngleData(stringBuilder);
		if (!list.IsNullOrEmpty())
		{
			List<string> cAngleForSideVerticalLines = ESSIImportExport.ProcessXAndYInterpolation(list);
			cAngleForSideVerticalLines = ESSIImportExport.SetCAngleForSideVerticalLines(cAngleForSideVerticalLines);
			string value = string.Join(Environment.NewLine, cAngleForSideVerticalLines.ToArray());
			StringBuilder stringBuilder_ = new StringBuilder(value);
			if (ESSIImportExport.IsDebugFile(string_4))
			{
				string string_8 = ESSIImportExport.GenerateFileNameWithoutDebug(string_4);
				method_26(string_8, stringBuilder_);
				method_26(string_4, stringBuilder);
			}
			else
			{
				method_26(string_4, stringBuilder_);
			}
		}
		else
		{
			method_26(string_4, stringBuilder);
		}
	}

	private string method_22(IDrawObject idrawObject_0)
	{
		int num = 0;
		double num2 = BevelDAngleRange.ValidateDAngle(idrawObject_0.ShapeParam.DAngle);
		string text = "+" + num;
		string text2 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
		return "#" + text + text2;
	}

	private void method_23(StringBuilder stringBuilder_0, double double_0, double double_1, string string_4, string string_5, string string_6, string string_7)
	{
		stringBuilder_0.AppendLine("3");
		stringBuilder_0.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
		stringBuilder_0.AppendFormat("Sheet {0}X{1}", double_0, double_1);
		stringBuilder_0.AppendLine();
		stringBuilder_0.AppendLine(string_4);
		stringBuilder_0.AppendLine(string_5);
		stringBuilder_0.AppendLine($"+{string_6}");
		stringBuilder_0.AppendLine($"+{string_7}");
		if (camCanvas.CurrentSheetReplicateCount > 1)
		{
			stringBuilder_0.AppendLine("Repeat by " + camCanvas.CurrentSheetReplicateCount + " times");
		}
		stringBuilder_0.AppendLine($"Origin {camCanvas.OriginPoint.X}|{camCanvas.OriginPoint.Y}");
		stringBuilder_0.AppendLine("4");
	}

	private void method_24(string string_4, string string_5, StringBuilder stringBuilder_0, StringBuilder stringBuilder_1)
	{
		if (!stringBuilder_0.IsNullOrEmpty())
		{
			stringBuilder_1.AppendLine(string_4);
			stringBuilder_1.AppendLine(stringBuilder_0.ToString().Trim());
			stringBuilder_1.AppendLine(string_5);
			stringBuilder_0.Clear();
		}
	}

	private void method_25(StringBuilder stringBuilder_0, StringBuilder stringBuilder_1, StringBuilder stringBuilder_2, StringBuilder stringBuilder_3)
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

	private void method_26(string string_4, StringBuilder stringBuilder_0)
	{
		if (string.IsNullOrEmpty(string_4) || stringBuilder_0.IsNullOrEmpty())
		{
			return;
		}
		using Stream stream = new FileStream(string_4, FileMode.Create);
		if (File.Exists(string_4))
		{
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(stringBuilder_0.ToString());
			streamWriter.Close();
		}
		stream.Close();
	}

	private void method_27(string string_4)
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
		string_3 = "#+0+0";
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
			smethod_12(double_3, double_4, ref stringBuilder_);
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
					smethod_12(double_3, double_4, ref stringBuilder_);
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
								text2 = smethod_17(leadPoint2.LeadInObject, cAxisStartAngle, cAxisEndAngle, bevelCuttingType);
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
							if (method_30(leadPoint2.LeadInObject))
							{
								UnitPoint unitPoint_3 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty2 = smethod_18(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
								stringBuilder_.AppendLine(smethod_6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_3) + "+" + empty2);
							}
						}
						else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
						{
							empty2 = smethod_18(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
							stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_30(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_4 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty2 = smethod_18(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
							stringBuilder_.AppendLine(smethod_6(unitPoint_2, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_4) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
					{
						empty2 = smethod_18(unitPoint_2, unitPoint, leadInObject, ref double_6, bevelCuttingType_);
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
									smethod_12(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_12(double_3, double_4, ref stringBuilder_);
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
								empty2 = smethod_18(curveTool.CurveParam.StartPoint, unitPoint, drawObject2, ref double_7, bevelCuttingType_2);
								stringBuilder_.AppendLine(smethod_6(curveTool.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (flag4)
								{
									flag4 = false;
									if (drawObject3.ShapeParam.Bevel != null)
									{
										double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_12(double_3, double_4, ref stringBuilder_);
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
							empty2 = smethod_13(curveTool, double_5, double_8, bevelCuttingType);
							stringBuilder_.AppendLine(smethod_6(curveTool.CurveParam.EndPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(curveTool.CurveParam.CenterPoint, ref unitPoint_7) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+") + empty2);
							continue;
						}
						case CommonEnums.eShape.Circle:
						{
							CircleTool circleTool = (CircleTool)drawObject3;
							UnitPoint unitPoint_6 = (leadPoint2.IsLiloPointOnShapeDifferent ? leadPoint2.LiPointOnShape : leadPoint2.LiloPointOnShape);
							if (!smethod_7(unitPoint_6, unitPoint))
							{
								empty2 = smethod_19(unitPoint_6, unitPoint, circleTool.ShapeParam.Bevel, ref double_5, bevelCuttingType);
								stringBuilder_.AppendLine(smethod_6(unitPoint_6, ref unitPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint2 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty2 = smethod_18(unitPoint2, unitPoint2, circleTool, ref double_5, bevelCuttingType);
							stringBuilder_.AppendLine(smethod_5(unitPoint_, ref unitPoint_) + smethod_5(circleTool.CircleParam.CenterPoint, ref unitPoint) + ((leadPoint2.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+") + empty2);
							unitPoint = unitPoint2;
							continue;
						}
						case CommonEnums.eShape.Arc:
						{
							ArcTool arcTool = (ArcTool)drawObject3;
							if (!smethod_7(arcTool.ArcParam.StartPoint, unitPoint))
							{
								empty2 = smethod_18(arcTool.ArcParam.StartPoint, unitPoint, drawObject2, ref double_7, bevelCuttingType_2);
								stringBuilder_.AppendLine(smethod_6(arcTool.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (flag4)
								{
									flag4 = false;
									if (drawObject3.ShapeParam.Bevel != null)
									{
										double_4 = drawObject3.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_12(double_3, double_4, ref stringBuilder_);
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
							empty2 = smethod_13(arcTool, double_5, double_8, bevelCuttingType);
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
								empty2 = smethod_19(polylinePoints2[l], unitPoint, drawObject2.ShapeParam.Bevel, ref double_7, bevelCuttingType_2);
							}
							else
							{
								empty2 = ((l <= 0) ? string_3 : smethod_19(polylinePoints2[l], unitPoint, drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType));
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
								smethod_12(double_3, double_4, ref stringBuilder_);
								if (double_4 > 0.0)
								{
									double_3 = double_4;
								}
							}
							else
							{
								double_4 = num;
								smethod_12(double_3, double_4, ref stringBuilder_);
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
							empty2 = smethod_19(polylinePoints2[polylinePoints2.Length - 1], unitPoint, drawObject3.ShapeParam.Bevel, ref double_5, bevelCuttingType);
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
											empty2 = smethod_19(unitPoint_8, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
											stringBuilder_.AppendLine(smethod_6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
										}
										UnitPoint unitPoint_9 = new UnitPoint
										{
											X = unitPoint.XWhole,
											Y = unitPoint.YWhole
										};
										empty2 = smethod_18(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
										stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_9) + "+" + empty2);
									}
								}
								else if (leadPoint2.LeadOutLength > 0.0)
								{
									empty2 = smethod_18(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
									stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								}
							}
							else if (leadPoint2.IsLeadOutAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
							{
								if (leadPoint2.LeadOutRadius > 0.0 && leadPoint2.LeadOutLength > 0.0)
								{
									if (!smethod_7(unitPoint_8, unitPoint))
									{
										empty2 = smethod_19(unitPoint_8, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
										stringBuilder_.AppendLine(smethod_6(unitPoint_8, ref unitPoint, ref double_, ref double_2) + empty2);
									}
									UnitPoint unitPoint_10 = new UnitPoint
									{
										X = unitPoint.XWhole,
										Y = unitPoint.YWhole
									};
									empty2 = smethod_18(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
									stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_10) + "+" + empty2);
								}
							}
							else if (leadPoint2.LeadOutLength > 0.0)
							{
								empty2 = smethod_18(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_5, bevelCuttingType);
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
						smethod_12(double_3, double_4, ref stringBuilder_);
						if (double_4 > 0.0)
						{
							double_3 = double_4;
						}
					}
					else
					{
						double_4 = num;
						smethod_12(double_3, double_4, ref stringBuilder_);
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
							if (method_30(leadPoint2.LeadInObject))
							{
								UnitPoint unitPoint_12 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty3 = smethod_22(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
								empty2 = smethod_20(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty3);
								stringBuilder_.AppendLine(smethod_6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_12) + "+" + empty2);
							}
						}
						else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
						{
							empty3 = smethod_22(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
							empty2 = smethod_20(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
						}
					}
					else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
					{
						if (method_30(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_13 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty3 = smethod_22(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
							empty2 = smethod_20(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							stringBuilder_.AppendLine(smethod_6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_13) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
					{
						empty3 = smethod_22(leadPoint2.LeadInObject, double_5, double_9, bevelCuttingType);
						empty2 = smethod_20(unitPoint_11, unitPoint, leadPoint2.LeadInObject, ref double_9, bevelCuttingType);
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
									smethod_12(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_12(double_3, double_4, ref stringBuilder_);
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
									empty3 = smethod_22(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_23(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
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
										smethod_12(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_12(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_22(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_23(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
									if (flag5 = smethod_26(drawObject5, middleLoopObjects, bool_))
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
									smethod_12(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_12(double_3, double_4, ref stringBuilder_);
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
							empty3 = smethod_22(curveTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_23(curveTool2, double_5, double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							if (flag5 = smethod_26(curveTool2, middleLoopObjects, bool_))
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
							empty3 = smethod_22(circleTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_24(circleTool2.ShapeParam.Bevel, double_5, double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							stringBuilder_.AppendLine(smethod_6(unitPoint_11, ref unitPoint, ref double_, ref double_2) + empty2);
							UnitPoint unitPoint3 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty3 = smethod_22(circleTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_23(circleTool2, double_5, double_9, bevelCuttingType);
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
									empty3 = smethod_22(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_23(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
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
										smethod_12(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_12(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_22(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_23(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
									if (flag5 = smethod_26(drawObject5, middleLoopObjects, bool_))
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
									smethod_12(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_12(double_3, double_4, ref stringBuilder_);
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
							empty3 = smethod_22(arcTool2, double_5, double_9, bevelCuttingType);
							empty2 = smethod_23(arcTool2, double_5, double_9, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty3);
							if (flag5 = smethod_26(arcTool2, middleLoopObjects, bool_))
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
									empty3 = smethod_22(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									empty2 = smethod_23(leadPoint2.LeadInObject, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
								}
								else
								{
									if (drawObject5.ShapeParam.Bevel != null && !drawObject5.ShapeParam.Bevel.IsTemp)
									{
										double_4 = drawObject5.ShapeParam.Bevel.FeedRate;
										smethod_12(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									else
									{
										double_4 = num;
										smethod_12(double_3, double_4, ref stringBuilder_);
										if (double_4 > 0.0)
										{
											double_3 = double_4;
										}
									}
									empty3 = smethod_22(drawObject5, num3, num4, bevelCuttingType);
									empty2 = smethod_23(drawObject5, num3, num4, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
									if (flag5 = smethod_26(drawObject5, middleLoopObjects, bool_))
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
									smethod_12(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								else
								{
									double_4 = num;
									smethod_12(double_3, double_4, ref stringBuilder_);
									if (double_4 > 0.0)
									{
										double_3 = double_4;
									}
								}
								empty3 = smethod_22(drawObject6, num3, num4, bevelCuttingType);
								empty2 = smethod_24(drawObject6.ShapeParam.Bevel, num3, num4, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty3);
								if (flag5 = smethod_26(drawObject6, middleLoopObjects, bool_))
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
							smethod_12(double_3, double_4, ref stringBuilder_);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
						else
						{
							double_4 = num;
							smethod_12(double_3, double_4, ref stringBuilder_);
							if (double_4 > 0.0)
							{
								double_3 = double_4;
							}
						}
						empty2 = smethod_24(drawObject6.ShapeParam.Bevel, double_5, double_9, bevelCuttingType);
						empty3 = smethod_22(drawObject6, double_5, double_9, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty3);
						if (flag5 = smethod_26(drawObject6, middleLoopObjects, bool_))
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
										empty2 = smethod_21(unitPoint_16, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
										stringBuilder_.AppendLine(smethod_6(unitPoint_16, ref unitPoint, ref double_, ref double_2) + empty2);
									}
									UnitPoint unitPoint_17 = new UnitPoint
									{
										X = unitPoint.XWhole,
										Y = unitPoint.YWhole
									};
									empty3 = smethod_22(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
									empty2 = smethod_20(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
									smethod_8(ref stringBuilder_, empty3);
									stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_17) + "+" + empty2);
								}
							}
							else if (leadPoint2.LeadOutLength > 0.0)
							{
								empty3 = smethod_22(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
								empty2 = smethod_20(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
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
									empty2 = smethod_21(unitPoint_16, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
									stringBuilder_.AppendLine(smethod_6(unitPoint_16, ref unitPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_18 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty3 = smethod_22(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
								empty2 = smethod_20(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty3);
								stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_18) + "+" + empty2);
							}
						}
						else if (leadPoint2.LeadOutLength > 0.0)
						{
							empty3 = smethod_22(leadPoint2.LeadOutObject, double_5, double_9, bevelCuttingType);
							empty2 = smethod_20(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_9, bevelCuttingType);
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
				smethod_12(double_3, double_4, ref stringBuilder_);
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
				empty2 = smethod_19(leadPoint2.LeadInPoint, unitPoint, new BevelVGroove(), ref double_5, bevelCuttingType);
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
						if (method_30(leadPoint2.LeadInObject))
						{
							UnitPoint unitPoint_20 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty4 = smethod_17(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_18(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty4);
							stringBuilder_.AppendLine(smethod_6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_20) + "+" + empty2);
						}
					}
					else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
					{
						empty4 = smethod_17(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
						empty2 = smethod_18(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadInPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
				}
				else if (leadPoint2.IsLeadInAsArcSelected && leadPoint2.OperationMode != CommonEnums.eOperationMode.Marking)
				{
					if (method_30(leadPoint2.LeadInObject))
					{
						UnitPoint unitPoint_21 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						empty4 = smethod_17(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
						empty2 = smethod_18(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						stringBuilder_.AppendLine(smethod_6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadInArcCenterPoint, ref unitPoint_21) + "+" + empty2);
					}
				}
				else if (!leadPoint2.LeadInPoint.EqualsInPrecision4(unitPoint))
				{
					empty4 = smethod_17(leadPoint2.LeadInObject, double_5, double_10, bevelCuttingType);
					empty2 = smethod_18(unitPoint_19, unitPoint, leadPoint2.LeadInObject, ref double_10, bevelCuttingType);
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
								empty4 = smethod_17(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								empty2 = smethod_13(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty4);
								stringBuilder_.AppendLine(smethod_6(curveTool3.CurveParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_.AppendLine(value10);
								}
							}
							else
							{
								empty4 = smethod_17(drawObject8, num6, num7, bevelCuttingType);
								empty2 = smethod_13(drawObject8, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty4);
								if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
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
						empty4 = smethod_17(curveTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_13(curveTool3, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						if (flag7 = smethod_26(curveTool3, middleLoopObjects2, bool_2))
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
						empty4 = smethod_17(circleTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_14(circleTool3.ShapeParam.Bevel, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						stringBuilder_.AppendLine(smethod_6(unitPoint_19, ref unitPoint, ref double_, ref double_2) + empty2);
						UnitPoint unitPoint4 = new UnitPoint
						{
							X = unitPoint.XWhole,
							Y = unitPoint.YWhole
						};
						empty4 = smethod_17(circleTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_13(circleTool3, double_5, double_10, bevelCuttingType);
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
								empty4 = smethod_17(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								empty2 = smethod_13(leadPoint2.LeadInObject, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty4);
								stringBuilder_.AppendLine(smethod_6(arcTool3.ArcParam.StartPoint, ref unitPoint, ref double_, ref double_2) + empty2);
								if (!string.IsNullOrEmpty(value10) && configuration.BevelSetting.HeightControl)
								{
									stringBuilder_.AppendLine(value10);
								}
							}
							else
							{
								empty4 = smethod_17(drawObject8, num6, num7, bevelCuttingType);
								empty2 = smethod_13(drawObject8, num6, num7, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty4);
								if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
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
						empty4 = smethod_17(arcTool3, double_5, double_10, bevelCuttingType);
						empty2 = smethod_13(arcTool3, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						if (flag7 = smethod_26(arcTool3, middleLoopObjects2, bool_2))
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
							empty4 = smethod_17(drawObject9, num6, num7, bevelCuttingType);
							empty2 = smethod_14(drawObject9.ShapeParam.Bevel, num6, num7, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty4);
							if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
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
							empty4 = smethod_17(drawObject8, num6, num7, bevelCuttingType);
							empty2 = smethod_14(drawObject8.ShapeParam.Bevel, num6, num7, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty4);
							if (flag7 = smethod_26(drawObject8, middleLoopObjects2, bool_2))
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
						empty2 = smethod_14(drawObject9.ShapeParam.Bevel, double_5, double_10, bevelCuttingType);
						empty4 = smethod_17(drawObject9, double_5, double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						if (flag7 = smethod_26(drawObject9, middleLoopObjects2, bool_2))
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
									empty2 = smethod_19(unitPoint_24, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
									stringBuilder_.AppendLine(smethod_6(unitPoint_24, ref unitPoint, ref double_, ref double_2) + empty2);
								}
								UnitPoint unitPoint_25 = new UnitPoint
								{
									X = unitPoint.XWhole,
									Y = unitPoint.YWhole
								};
								empty4 = smethod_17(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
								empty2 = smethod_18(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
								smethod_8(ref stringBuilder_, empty4);
								stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_25) + "+" + empty2);
							}
						}
						else if (leadPoint2.LeadOutLength > 0.0)
						{
							empty4 = smethod_17(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_18(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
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
								empty2 = smethod_19(unitPoint_24, unitPoint, leadPoint2.LeadOutObject.ShapeParam.Bevel, ref double_5, bevelCuttingType);
								stringBuilder_.AppendLine(smethod_6(unitPoint_24, ref unitPoint, ref double_, ref double_2) + empty2);
							}
							UnitPoint unitPoint_26 = new UnitPoint
							{
								X = unitPoint.XWhole,
								Y = unitPoint.YWhole
							};
							empty4 = smethod_17(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
							empty2 = smethod_18(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
							smethod_8(ref stringBuilder_, empty4);
							stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + smethod_5(leadPoint2.LeadOutArcCenterPoint, ref unitPoint_26) + "+" + empty2);
						}
					}
					else if (leadPoint2.LeadOutLength > 0.0)
					{
						empty4 = smethod_17(leadPoint2.LeadOutObject, double_5, double_10, bevelCuttingType);
						empty2 = smethod_18(leadPoint2.LeadOutPoint, unitPoint, leadPoint2.LeadOutObject, ref double_10, bevelCuttingType);
						smethod_8(ref stringBuilder_, empty4);
						stringBuilder_.AppendLine(smethod_6(leadPoint2.LeadOutPoint, ref unitPoint, ref double_, ref double_2) + empty2);
					}
					stringBuilder_.AppendLine("8");
				}
			}
			leadPoint = leadPoint2;
		}
		using Stream stream = new FileStream(string_4, FileMode.Create);
		if (File.Exists(string_4))
		{
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(stringBuilder_.ToString());
			streamWriter.Close();
		}
		stream.Close();
	}

	private void method_28(string string_4)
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
					if (method_30(leadPoint.LeadInObject))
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
				if (method_30(leadPoint.LeadInObject))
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
		using Stream stream = new FileStream(string_4, FileMode.Create);
		if (File.Exists(string_4))
		{
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(stringBuilder.ToString());
			streamWriter.Close();
		}
		stream.Close();
	}

	public void IsESSICodeFileValid(string string_4)
	{
		method_29(string_4);
	}

	private void method_29(string string_4)
	{
		if (string.IsNullOrEmpty(string_4) || !File.Exists(string_4))
		{
			return;
		}
		List<int> list = new List<int>();
		using (StreamReader streamReader = new StreamReader(string_4))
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

	private static void smethod_12(double double_0, double double_1, ref StringBuilder stringBuilder_0)
	{
		if (double_1 != double_0 && !(double_1 < 1.0))
		{
			stringBuilder_0.AppendLine("39");
			stringBuilder_0.AppendLine(double_1.ToString());
		}
	}

	private static string smethod_13(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
		{
			string result = string_3;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double double_2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			double_2 = smethod_25(double_2);
			if (bevel != null && double_2 != 0.0)
			{
				double num = 0.0;
				if (idrawObject_0 is CircleTool)
				{
					num = double_1;
				}
				else if (idrawObject_0 is ArcTool)
				{
					num = double_1;
				}
				else
				{
					num = ((!(idrawObject_0 is CurveTool)) ? double_1 : double_1);
				}
				double num2 = double_2;
				string text = ((num >= 0.0) ? ("+" + num) : num.ToString());
				string text2 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
				result = "#" + text + text2.ToString();
			}
			return result;
		}
		return string_3;
	}

	private static string smethod_14(IBevel ibevel_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (bevelCuttingType_0 != BevelCuttingType.Side && ibevel_0 != null)
		{
			double double_2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle);
			double_2 = smethod_25(double_2);
			string result = string_3;
			if (ibevel_0 != null && double_2 != 0.0)
			{
				double num = double_1;
				double num2 = double_2;
				string text = ((num >= 0.0) ? ("+" + num) : num.ToString());
				string text2 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
				result = "#" + text + text2.ToString();
			}
			return result;
		}
		return string_3;
	}

	private static string smethod_15(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		string result = string.Empty;
		if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
		{
			double num = double_0;
			double dAngle = idrawObject_0.ShapeParam.DAngle;
			dAngle = BevelDAngleRange.ValidateDAngle(dAngle);
			string text = ((num >= 0.0) ? ("+" + num) : num.ToString());
			string text2 = ((dAngle >= 0.0) ? ("+" + dAngle) : dAngle.ToString());
			return "#" + text + text2.ToString();
		}
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
		{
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
				string text3 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				string text4 = ((num4 >= 0.0) ? ("+" + num4) : num4.ToString());
				result = "#" + text3 + text4.ToString();
			}
			return result;
		}
		return string.Empty;
	}

	private static string smethod_16(IDrawObject idrawObject_0, BevelCuttingType bevelCuttingType_0)
	{
		string text = "#+0+0";
		string text2 = text;
		if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
		{
			double pipeCAxis = Configuration.GetConfiguration().PipeCAxis;
			double double_ = pipeCAxis;
			text2 = smethod_15(idrawObject_0, pipeCAxis, double_, bevelCuttingType_0);
			if (string.IsNullOrEmpty(text2))
			{
				text2 = text;
			}
		}
		else if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
		{
			double cAxisStartAngle = idrawObject_0.ShapeParam.Bevel.CAxisStartAngle;
			double cAxisEndAngle = idrawObject_0.ShapeParam.Bevel.CAxisEndAngle;
			text2 = smethod_15(idrawObject_0, cAxisStartAngle, cAxisEndAngle, bevelCuttingType_0);
			if (string.IsNullOrEmpty(text2))
			{
				text2 = text;
			}
		}
		return text2;
	}

	private static string smethod_17(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
		{
			string text = "+0+0";
			string text2 = string_3;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double double_2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			double_2 = smethod_25(double_2);
			if (bevel != null && double_2 != 0.0)
			{
				double num = 0.0;
				if (idrawObject_0 is CircleTool)
				{
					num = double_0;
				}
				else if (idrawObject_0 is ArcTool)
				{
					num = double_0;
				}
				else
				{
					num = ((!(idrawObject_0 is CurveTool)) ? double_0 : double_0);
				}
				double num2 = double_2;
				string text3 = ((num >= 0.0) ? ("+" + num) : num.ToString());
				string text4 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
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

	private static string smethod_18(UnitPoint unitPoint_1, UnitPoint unitPoint_2, IDrawObject idrawObject_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null && bevelCuttingType_0 != BevelCuttingType.Side)
		{
			string result = string_3;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double double_1 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			double_1 = smethod_25(double_1);
			if (bevel != null && double_1 != 0.0)
			{
				double num = 0.0;
				if (idrawObject_0 is CircleTool)
				{
					num = double_0 + 360.0;
				}
				else if (idrawObject_0 is ArcTool)
				{
					double endAngle = (idrawObject_0.ShapeParam as ArcParameter).EndAngle;
					num = double_0 + endAngle;
				}
				else if (idrawObject_0 is CurveTool)
				{
					double endAngle2 = (idrawObject_0.ShapeParam as CurveParameter).EndAngle;
					num = double_0 + endAngle2;
				}
				else
				{
					num = LineHelper.LineAngle(unitPoint_2, unitPoint_1);
					if (bevelCuttingType_0 == BevelCuttingType.Top)
					{
						num = (num + 180.0) % 360.0;
					}
					else
					{
						num %= 360.0;
					}
				}
				num = double_0;
				double num2 = double_1;
				string text = ((num >= 0.0) ? ("+" + num) : num.ToString());
				string text2 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
				result = "#" + text + text2.ToString();
			}
			return result;
		}
		return string_3;
	}

	private static string smethod_19(UnitPoint unitPoint_1, UnitPoint unitPoint_2, IBevel ibevel_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
	{
		if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
		{
			string text = string_3;
			double_0 = Configuration.GetConfiguration().PipeCAxis;
			double num = double_0;
			int num2 = 0;
			string text2 = ((num >= 0.0) ? ("+" + num) : num.ToString());
			string text3 = ((num2 >= 0) ? ("+" + num2) : num2.ToString());
			return "#" + text2 + text3.ToString();
		}
		if (bevelCuttingType_0 != BevelCuttingType.Side && ibevel_0 != null)
		{
			double double_1 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle);
			double_1 = smethod_25(double_1);
			string result = string_3;
			if (ibevel_0 != null && double_1 != 0.0)
			{
				double num3 = double_0;
				double num4 = double_1;
				string text4 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				string text5 = ((num4 >= 0.0) ? ("+" + num4) : num4.ToString());
				result = "#" + text4 + text5.ToString();
			}
			return result;
		}
		return string_3;
	}

	private static string smethod_20(UnitPoint unitPoint_1, UnitPoint unitPoint_2, IDrawObject idrawObject_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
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
				return string_3;
			}
			bevelCuttingType_0 = transitType;
			string result = string_3;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double double_1 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			double_1 = smethod_25(double_1);
			if (bevel != null && double_1 != 0.0)
			{
				double num2 = double_0;
				double num3 = double_1;
				string text3 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
				string text4 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				result = "#" + text3 + text4.ToString();
			}
			return result;
		}
		return string_3;
	}

	private static string smethod_21(UnitPoint unitPoint_1, UnitPoint unitPoint_2, IBevel ibevel_0, ref double double_0, BevelCuttingType bevelCuttingType_0)
	{
		if (ibevel_0 == null)
		{
			return string_3;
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
			return string_3;
		}
		bevelCuttingType_0 = transitType;
		double double_1 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle);
		double_1 = smethod_25(double_1);
		string result = string_3;
		if (ibevel_0 != null && double_1 != 0.0)
		{
			double num2 = double_0;
			double num3 = double_1;
			string text3 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
			string text4 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
			result = "#" + text3 + text4.ToString();
		}
		return result;
	}

	private static string smethod_22(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
		{
			string text = "+0+0";
			string result = text + string_3;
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
			string text5 = string_3;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double double_2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			double_2 = smethod_25(double_2);
			if (bevel != null && double_2 != 0.0)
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
				double num3 = double_2;
				string text6 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
				string text7 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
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

	private static string smethod_23(IDrawObject idrawObject_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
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
				return string_3;
			}
			bevelCuttingType_0 = transitType;
			string result = string_3;
			IBevel bevel = idrawObject_0.ShapeParam.Bevel;
			double double_2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? bevel.TopAngle : bevel.BottomAngle);
			double_2 = smethod_25(double_2);
			if (bevel != null && double_2 != 0.0)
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
				double num3 = double_2;
				string text3 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
				string text4 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
				result = "#" + text3 + text4.ToString();
			}
			return result;
		}
		return string_3;
	}

	private static string smethod_24(IBevel ibevel_0, double double_0, double double_1, BevelCuttingType bevelCuttingType_0)
	{
		if (ibevel_0 == null)
		{
			return string_3;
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
			return string_3;
		}
		bevelCuttingType_0 = transitType;
		double double_2 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle);
		double_2 = smethod_25(double_2);
		string result = string_3;
		if (ibevel_0 != null && double_2 != 0.0)
		{
			double num2 = double_1;
			double num3 = double_2;
			string text3 = ((num2 >= 0.0) ? ("+" + num2) : num2.ToString());
			string text4 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
			result = "#" + text3 + text4.ToString();
		}
		return result;
	}

	private static double smethod_25(double double_0)
	{
		if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
		{
			return BevelDAngleRange.ValidateDAngle(double_0);
		}
		return double_0;
	}

	private static bool smethod_26(IDrawObject idrawObject_0, List<IDrawObject> list_0, bool bool_5)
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

	private static void smethod_27(ref string string_4)
	{
	}

	private bool method_30(IDrawObject idrawObject_0)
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

	private bool method_31()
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

	private static List<BevelCuttingType> smethod_28(LeadPoint leadPoint_0)
	{
		return leadPoint_0.GetCuttingSequence();
	}

	[CompilerGenerated]
	private static bool smethod_29(string string_4)
	{
		return string.IsNullOrEmpty(string_4);
	}

	[CompilerGenerated]
	private static bool smethod_30(string string_4)
	{
		return !string.IsNullOrEmpty(string_4);
	}

	[CompilerGenerated]
	private void method_32(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_1)
	{
		wpfcamCanvas_0.ClearAll();
		SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
		camCanvas.RebuildCanvasGeometry();
	}
}
