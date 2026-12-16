using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
#if WINDOWS
using System.Windows;
#else
using Avalonia;
#endif
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class GenerateGCodeCommandV7 : GenerateFileBaseCommand
{
	[CompilerGenerated]
	private sealed class Class1011
	{
		public string string_0;

		public GenerateGCodeCommandV7 generateGCodeCommandV7_0;

		public void method_0(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0)
		{
			if (sheetInfo_0.ReplicationCount != 0 && !sheetInfo_0.ToolPath.IsNullOrEmpty())
			{
				string string_ = generateGCodeCommandV7_0.GenerateFileNameToSave(wpfcamCanvas_0, string_0, int_0, bool_0, generateGCodeCommandV7_0.CurrentFileExtension, sheetInfo_0);
				generateGCodeCommandV7_0.method_3(string_, sheetInfo_0.ToolPath);
			}
		}

		public void method_1(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0)
		{
			if (sheetInfo_0.ReplicationCount != 0 && !sheetInfo_0.ToolPath.IsNullOrEmpty())
			{
				bool bool_ = wpfcamCanvas_0.MultiSheetFileNames.Count > 1;
				string string_ = generateGCodeCommandV7_0.GenerateFileNameToSave(wpfcamCanvas_0, string_0, int_0, bool_, generateGCodeCommandV7_0.CurrentFileExtension, sheetInfo_0);
				generateGCodeCommandV7_0.method_3(string_, sheetInfo_0.ToolPath);
			}
		}
	}

	public static string mDefaultBevelString = " C{0} D{1}";

	[CompilerGenerated]
	private WPFCamCanvas wpfcamCanvas_0;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_1;

	private WPFCamCanvas CamCanvas
	{
		[CompilerGenerated]
		get
		{
			return wpfcamCanvas_0;
		}
		[CompilerGenerated]
		set
		{
			wpfcamCanvas_0 = value;
		}
	}

	public GenerateGCodeCommandV7()
	{
		CurrentFileExtension = ".CAM".ToLower().Substring(1);
	}

	public override void Execute()
	{
		if (CanExecute())
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			CamCanvas = (WPFCamCanvas)CurrentCanvas;
			if (CamCanvas.ToolPath.Count < 2)
			{
				Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
				DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"), CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			}
			else if (ExportHelper.IsValidToExport(CamCanvas))
			{
				CamCanvas.DisableMouseMove();
				method_2();
				CamCanvas.EnableMouseMove();
			}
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
		CamCanvas.NewDrawingObject = null;
		CamCanvas.MCommandHelper.HandleCancelMove();
		Configuration.GetConfiguration();
		_ = ExportDirectory;
		string string_0 = ExportFileNameOnly;
		SheetHelper.ExecuteOnSheets(CamCanvas, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0) =>
		{
			if (sheetInfo_0.ReplicationCount != 0 && !sheetInfo_0.ToolPath.IsNullOrEmpty())
			{
				string string_1 = GenerateFileNameToSave(wpfcamCanvas_0, string_0, int_0, bool_0, CurrentFileExtension, sheetInfo_0);
				method_3(string_1, sheetInfo_0.ToolPath);
			}
		}, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0) =>
		{
			if (sheetInfo_0.ReplicationCount != 0 && !sheetInfo_0.ToolPath.IsNullOrEmpty())
			{
				bool bool_ = wpfcamCanvas_0.MultiSheetFileNames.Count > 1;
				string string_1 = GenerateFileNameToSave(wpfcamCanvas_0, string_0, int_0, bool_, CurrentFileExtension, sheetInfo_0);
				method_3(string_1, sheetInfo_0.ToolPath);
			}
		}, bool_0: true);
		Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
		DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
	}

	private void method_3(string string_3, ToolPath toolPath_0)
	{
		if (string.IsNullOrEmpty(string_3) || toolPath_0.IsNullOrEmpty())
		{
			return;
		}
		using FileStream fileStream = new FileStream(string_3, FileMode.Create);
		if (!File.Exists(string_3))
		{
			return;
		}
		using (StreamWriter streamWriter = new StreamWriter(fileStream))
		{
			method_4(streamWriter, "G90");
			if (toolPath_0.FirstOrDefault() is OriginLeadPoint originLeadPoint)
			{
				method_4(streamWriter, $"G00 X{originLeadPoint.LeadInPoint.X} Y{originLeadPoint.LeadInPoint.Y}");
			}
			else
			{
				method_4(streamWriter, $"G00 X{0} Y{0}");
			}
			string text = string.Empty;
			double num = double.NaN;
			List<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(toolPath_0);
			bool flag = leadPointsForExport.Any((LeadPoint leadPoint_0) => leadPoint_0 is BevelLeadPoint);
			foreach (LeadPoint item in leadPointsForExport)
			{
				BevelCuttingType type = item.Type;
				if (item.DrawObjects == null || item.DrawObjects.Count == 0)
				{
					continue;
				}
				if (item is RemnantLeadPoint)
				{
					RemnantTool remnantTool = item.DrawObjects.First() as RemnantTool;
					streamWriter.Write("G00 X" + Math.Round(item.LeadInPoint.X, 1) + " Y" + Math.Round(item.LeadInPoint.Y, 1) + "\n");
					streamWriter.Write("M07 \n");
					remnantTool.GetGCodeEntity(streamWriter);
					streamWriter.Write("M08 \n");
					UnitPoint unitPoint = remnantTool.RemnantParam.Points.Last();
					streamWriter.Write("G01 X" + Math.Round(unitPoint.X, 1) + " Y" + Math.Round(unitPoint.Y, 1) + "\n");
					streamWriter.Write("G01 X" + Math.Round(item.LeadOutPoint.X, 1) + " Y" + Math.Round(item.LeadOutPoint.Y, 1) + "\n");
					continue;
				}
				if (item.OperationMode == CommonEnums.eOperationMode.Marking)
				{
					method_4(streamWriter, "G00 X" + Math.Round(item.LeadInPoint.X, 1) + " Y" + Math.Round(item.LeadInPoint.Y, 1));
					method_4(streamWriter, "M09");
					CloseShapeTool.CreateCloseShapeFromShapes(item.DrawObjects).GetGCodeEntity(streamWriter);
					method_4(streamWriter, "M10");
					method_4(streamWriter, "G01 X" + Math.Round(item.LeadOutPoint.X, 1) + " Y" + Math.Round(item.LeadOutPoint.Y, 1));
					continue;
				}
				UnitPoint unitPoint_ = (item.IsLiloPointOnShapeDifferent ? item.LiPointOnShape : item.LiloPointOnShape);
				if (item.LeadInObject != null && item.LeadInObject.ShapeParam.HasBevel())
				{
					double cAxisStartAngle = item.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
					num = cAxisStartAngle;
					text = GetBevelString(item.LeadInObject.ShapeParam.Bevel, cAxisStartAngle, type);
				}
				else
				{
					if (!(num >= 0.0))
					{
						_ = "-" + Math.Abs(num);
					}
					else
					{
						_ = "+" + num;
					}
					text = smethod_0(text, flag, type);
				}
				if (string.IsNullOrEmpty(text))
				{
					text = smethod_0(text, flag, type);
				}
				string empty = string.Empty;
				if (item.CuttingDirection == CommonEnums.eRotationDirection.CCW)
				{
					if (item.IsLeadInAsArcSelected)
					{
						PointHelper.Distance(item.LeadInArcCenterPoint, unitPoint_);
						method_4(streamWriter, "G00 X" + Math.Round(item.LeadInPoint.X, 1) + " Y" + Math.Round(item.LeadInPoint.Y, 1) + text);
					}
					else
					{
						empty = "G00 X" + Math.Round(item.LeadInPoint.X, 1) + " Y" + Math.Round(item.LeadInPoint.Y, 1) + text;
						method_4(streamWriter, empty.Trim());
					}
				}
				else if (item.IsLeadInAsArcSelected)
				{
					PointHelper.Distance(item.LeadInArcCenterPoint, unitPoint_);
					empty = "G00 X" + Math.Round(item.LeadInPoint.X, 1) + " Y" + Math.Round(item.LeadInPoint.Y, 1) + text;
					method_4(streamWriter, empty);
				}
				else
				{
					empty = "G00 X" + Math.Round(item.LeadInPoint.X, 1) + " Y" + Math.Round(item.LeadInPoint.Y, 1) + text;
					method_4(streamWriter, empty);
				}
				method_4(streamWriter, "M07");
				string empty2 = string.Empty;
				UnitPoint unitPoint2 = (item.IsLiloPointOnShapeDifferent ? item.LiPointOnShape : item.LiloPointOnShape);
				if (item.IsLeadInAsArcSelected)
				{
					UnitPoint unitPoint3 = item.LeadInArcCenterPoint - item.LeadInPoint;
					if (item.LeadInObject is ArcTool)
					{
						ArcTool arcTool = item.LeadInObject as ArcTool;
						if (arcTool.ArcParam.SweepAngle > 0.0)
						{
							empty2 = "G03 X" + Math.Round(unitPoint2.X, 1) + " Y" + Math.Round(unitPoint2.Y, 1) + " I" + Math.Round(unitPoint3.X, 1) + " J" + Math.Round(unitPoint3.Y, 1) + text;
							method_4(streamWriter, empty2);
						}
					}
				}
				else
				{
					empty2 = "G01 X" + Math.Round(unitPoint2.X, 1) + " Y" + Math.Round(unitPoint2.Y, 1) + text;
					method_4(streamWriter, empty2);
				}
				CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item.DrawObjects);
				List<IDrawObject> drawingObjects = ((CloseShapeParameter)closeShapeTool.ShapeParam).DrawingObjects;
				for (int num2 = 0; num2 < drawingObjects.Count; num2++)
				{
					UnitPoint unitPoint4 = (item.IsLiloPointOnShapeDifferent ? item.LiPointOnShape : item.LiloPointOnShape);
					if (drawingObjects[num2].ObjectType == CommonEnums.eShape.Circle)
					{
						method_4(streamWriter, "G01 X" + Math.Round(unitPoint4.X, 1) + " Y" + Math.Round(unitPoint4.Y, 1));
						CircleTool circleTool = (CircleTool)drawingObjects[num2];
						string text2 = ((item.CuttingDirection == CommonEnums.eRotationDirection.CCW) ? "G03 X" : "G02 X");
						double num3 = LineHelper.LineAngleR(circleTool.CircleParam.CenterPoint, unitPoint4, 0.0);
						double double_ = num3 + ConversionHelper.DegressToRadians(180.0);
						double value = PointHelper.Distance(unitPoint4, circleTool.CircleParam.CenterPoint);
						UnitPoint unitPoint5 = CircleHelper.PointOnCircle(circleTool.CircleParam.CenterPoint, Math.Round(value, 1), double_);
						UnitPoint unitPoint6 = circleTool.CircleParam.CenterPoint - unitPoint4;
						method_4(streamWriter, text2 + Math.Round(unitPoint5.X, 1) + " Y" + Math.Round(unitPoint5.Y, 1) + " I" + Math.Round(unitPoint6.X, 1) + " J" + Math.Round(unitPoint6.Y, 1));
						unitPoint6 = circleTool.CircleParam.CenterPoint - unitPoint5;
						method_4(streamWriter, text2 + Math.Round(unitPoint4.X, 1) + " Y" + Math.Round(unitPoint4.Y, 1) + " I" + Math.Round(unitPoint6.X, 1) + " J" + Math.Round(unitPoint6.Y, 1));
					}
					else
					{
						if (drawingObjects[num2].ShapeParam.HasBevel())
						{
							num = drawingObjects[num2].ShapeParam.Bevel.CAxisEndAngle;
						}
						drawingObjects[num2].GetGCodeEntity(streamWriter, flag, type);
					}
				}
				method_4(streamWriter, "M08");
				UnitPoint unitPoint7 = (item.IsLiloPointOnShapeDifferent ? item.LoPointOnShape : item.LiloPointOnShape);
				string empty3 = string.Empty;
				text = string.Empty;
				if (item.LeadOutObject != null && item.LeadInObject.ShapeParam.HasBevel())
				{
					double cAxisStartAngle2 = item.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
					num = cAxisStartAngle2;
					text = GetBevelString(item.LeadOutObject.ShapeParam.Bevel, cAxisStartAngle2, type);
				}
				else
				{
					if (!(num >= 0.0))
					{
						_ = "-" + Math.Abs(num);
					}
					else
					{
						_ = "+" + num;
					}
					text = smethod_0(text, flag, type);
				}
				if (string.IsNullOrEmpty(text))
				{
					text = smethod_0(text, flag, type);
				}
				if (item.CuttingDirection == CommonEnums.eRotationDirection.CCW)
				{
					if (item.IsLeadOutAsArcSelected)
					{
						PointHelper.Distance(item.LeadOutArcCenterPoint, unitPoint7);
						if (item.LeadInObject is ArcTool)
						{
							ArcTool arcTool2 = item.LeadInObject as ArcTool;
							if (arcTool2.ArcParam.SweepAngle > 0.0)
							{
								UnitPoint unitPoint8 = item.LeadOutArcCenterPoint - unitPoint7;
								empty3 = "G03 X" + Math.Round(item.LeadOutPoint.X, 1) + " Y" + Math.Round(item.LeadOutPoint.Y, 1) + " I" + Math.Round(unitPoint8.X, 1) + " J" + Math.Round(unitPoint8.Y, 1) + text;
								method_4(streamWriter, empty3);
							}
						}
					}
					else
					{
						empty3 = "G01 X" + Math.Round(item.LeadOutPoint.X, 1) + " Y" + Math.Round(item.LeadOutPoint.Y, 1) + text;
						method_4(streamWriter, empty3);
					}
				}
				else if (item.IsLeadOutAsArcSelected)
				{
					PointHelper.Distance(item.LeadOutArcCenterPoint, unitPoint7);
					if (item.LeadInObject is ArcTool)
					{
						ArcTool arcTool3 = item.LeadInObject as ArcTool;
						if (arcTool3.ArcParam.SweepAngle > 0.0)
						{
							UnitPoint leadOutArcCenterPoint = item.LeadOutArcCenterPoint;
							UnitPoint unitPoint9 = leadOutArcCenterPoint - unitPoint7;
							empty3 = "G03 X" + Math.Round(item.LeadOutPoint.X, 1) + " Y" + Math.Round(item.LeadOutPoint.Y, 1) + " I" + Math.Round(unitPoint9.X, 1) + " J" + Math.Round(unitPoint9.Y, 1) + text;
							method_4(streamWriter, empty3);
						}
					}
				}
				else
				{
					empty3 = "G01 X" + Math.Round(item.LeadOutPoint.X, 1) + " Y" + Math.Round(item.LeadOutPoint.Y, 1) + text;
					method_4(streamWriter, empty3);
				}
			}
			streamWriter.Close();
		}
		fileStream.Close();
	}

	private static string smethod_0(string string_3, bool bool_4, BevelCuttingType bevelCuttingType_0)
	{
		if (string.IsNullOrEmpty(string_3) && bool_4 && bevelCuttingType_0 == BevelCuttingType.Side)
		{
			string_3 = string.Format(mDefaultBevelString, "+0", "+0");
		}
		return string_3;
	}

	public static string GetBevelString(IBevel ibevel_0, double double_0, BevelCuttingType bevelCuttingType_0)
	{
		if (bevelCuttingType_0 != BevelCuttingType.Side && ibevel_0 != null)
		{
			double double_1 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle);
			double_1 = BevelDAngleRange.ValidateDAngle(double_1);
			string result = string.Empty;
			if (ibevel_0 != null && double_1 != 0.0)
			{
				double num = double_0;
				double num2 = double_1;
				string arg = ((num >= 0.0) ? ("+" + num) : ("-" + Math.Abs(num)));
				string arg2 = ((num2 >= 0.0) ? ("+" + num2) : ("-" + Math.Abs(num2)));
				result = string.Format(mDefaultBevelString, arg, arg2);
			}
			return result;
		}
		return string.Empty;
	}

	private void method_4(StreamWriter streamWriter_0, string string_3)
	{
		streamWriter_0.WriteGcodeLine(string_3);
	}

	private void method_5(StringWriter stringWriter_0, string string_3)
	{
		stringWriter_0.WriteLine(string_3);
	}

	[CompilerGenerated]
	private static bool smethod_1(LeadPoint leadPoint_0)
	{
		return leadPoint_0 is BevelLeadPoint;
	}
}
