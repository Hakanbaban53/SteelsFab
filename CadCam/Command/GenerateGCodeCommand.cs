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

public class GenerateGCodeCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2066
	{
		public string string_0;

		public string string_1;

		public GenerateGCodeCommand generateGCodeCommand_0;

		public void method_0(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0)
		{
			if (sheetInfo_0.ReplicationCount != 0)
			{
				string string_ = Path.Combine(string_0, $"{string_1}.cam");
				if (bool_0)
				{
					string_ = Path.Combine(string_0, $"{string_1}{int_0 + 1}.cam");
				}
				generateGCodeCommand_0.GenerateGCodeWithLeadInLeadOutWithOriginalShapes(string_, sheetInfo_0.ToolPath);
			}
		}

		public void method_1(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0)
		{
			if (sheetInfo_0.ReplicationCount != 0)
			{
				string string_ = Path.Combine(string_0, $"{string_1}{int_0 + 1}.cam");
				generateGCodeCommand_0.GenerateGCodeWithLeadInLeadOutWithOriginalShapes(string_, sheetInfo_0.ToolPath);
			}
		}
	}

	[CompilerGenerated]
	private WPFCamCanvas wpfcamCanvas_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private bool bool_3;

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
				method_0();
				CamCanvas.EnableMouseMove();
			}
		}
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas != null && CurrentCanvas is WPFCamCanvas)
		{
			return CurrentCanvas.DataModel.DrawingObjects.Count > 0;
		}
		return false;
	}

	private void method_0()
	{
		CamCanvas.NewDrawingObject = null;
		CamCanvas.MCommandHelper.HandleCancelMove();
		Configuration configuration = Configuration.GetConfiguration();
		string string_0 = CommonFunction.GetOutputDirectory(CommandEnums.OutputFileType.GCode, string.Empty);
		string string_1 = configuration.OutputFilePrefix;
		if (!IsQuickExport)
		{
			if (!CommonFunction.GetOutputDirectory(CommandEnums.OutputFileType.GCode, configuration.ExportDirectoryPath, ref string_0, ref string_1))
			{
				return;
			}
		}
		else
		{
			string_0 = ExportDirectory;
			string_1 = ExportFileNameOnly;
		}
		SheetHelper.ExecuteOnSheets(CamCanvas, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0) =>
		{
			if (sheetInfo_0.ReplicationCount != 0)
			{
				string string_2 = Path.Combine(string_0, $"{string_1}.cam");
				if (bool_0)
				{
					string_2 = Path.Combine(string_0, $"{string_1}{int_0 + 1}.cam");
				}
				GenerateGCodeWithLeadInLeadOutWithOriginalShapes(string_2, sheetInfo_0.ToolPath);
			}
		}, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0) =>
		{
			if (sheetInfo_0.ReplicationCount != 0)
			{
				string string_2 = Path.Combine(string_0, $"{string_1}{int_0 + 1}.cam");
				GenerateGCodeWithLeadInLeadOutWithOriginalShapes(string_2, sheetInfo_0.ToolPath);
			}
		}, bool_0: true);
		Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
		DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
	}

	public void GenerateGCodeWithLeadInLeadOutWithOriginalShapes(string string_2, ToolPath toolPath_0)
	{
		using FileStream fileStream = new FileStream(string_2, FileMode.Create);
		if (!File.Exists(string_2))
		{
			return;
		}
		using (StreamWriter streamWriter = new StreamWriter(fileStream))
		{
			method_1(streamWriter, "G21");
			method_1(streamWriter, "G90");
			method_1(streamWriter, "G41");
			method_1(streamWriter, "M03");
			List<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(toolPath_0);
			foreach (LeadPoint item in leadPointsForExport)
			{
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
					method_1(streamWriter, "G00 X" + Math.Round(item.LeadInPoint.X, 1) + " Y" + Math.Round(item.LeadInPoint.Y, 1));
					method_1(streamWriter, "M09");
					CloseShapeTool.CreateCloseShapeFromShapes(item.DrawObjects).GetGCodeEntity(streamWriter);
					method_1(streamWriter, "M10");
					method_1(streamWriter, "G01 X" + Math.Round(item.LeadOutPoint.X, 1) + " Y" + Math.Round(item.LeadOutPoint.Y, 1));
					continue;
				}
				if (item.OperationMode != CommonEnums.eOperationMode.OpenShape)
				{
					UnitPoint unitPoint_ = (item.IsLiloPointOnShapeDifferent ? item.LiPointOnShape : item.LiloPointOnShape);
					if (item.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						if (item.IsLeadInAsArcSelected)
						{
							PointHelper.Distance(item.LeadInArcCenterPoint, unitPoint_);
							method_1(streamWriter, "G00 X" + Math.Round(item.LeadInPoint.X, 1) + " Y" + Math.Round(item.LeadInPoint.Y, 1));
						}
						else
						{
							method_1(streamWriter, Math.Round(item.LeadInPoint.X, 1) + " Y" + Math.Round(item.LeadInPoint.Y, 1));
						}
					}
					else if (item.IsLeadInAsArcSelected)
					{
						PointHelper.Distance(item.LeadInArcCenterPoint, unitPoint_);
						method_1(streamWriter, "G00 X" + Math.Round(item.LeadInPoint.X, 1) + " Y" + Math.Round(item.LeadInPoint.Y, 1));
					}
					else
					{
						method_1(streamWriter, "G00 X" + Math.Round(item.LeadInPoint.X, 1) + " Y" + Math.Round(item.LeadInPoint.Y, 1));
					}
				}
				method_1(streamWriter, "M07");
				if (item.OperationMode != CommonEnums.eOperationMode.OpenShape)
				{
					if (item.IsLeadInAsArcSelected)
					{
						UnitPoint unitPoint2 = (item.IsLiloPointOnShapeDifferent ? item.LiPointOnShape : item.LiloPointOnShape);
						UnitPoint unitPoint3 = item.LeadInArcCenterPoint.Subtract(item.LeadInPoint);
						method_1(streamWriter, "G03 X" + Math.Round(unitPoint2.X, 1) + " Y" + Math.Round(unitPoint2.Y, 1) + " I" + Math.Round(unitPoint3.X, 1) + " J" + Math.Round(unitPoint3.Y, 1));
					}
					else
					{
						method_1(streamWriter, "G01 X" + Math.Round(item.LiloPointOnShape.X, 1) + " Y" + Math.Round(item.LiloPointOnShape.Y, 1));
					}
				}
				CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item.DrawObjects);
				List<IDrawObject> drawingObjects = ((CloseShapeParameter)closeShapeTool.ShapeParam).DrawingObjects;
				for (int i = 0; i < drawingObjects.Count; i++)
				{
					UnitPoint unitPoint_2 = (item.IsLiloPointOnShapeDifferent ? item.LiPointOnShape : item.LiloPointOnShape);
					if (drawingObjects[i].ObjectType == CommonEnums.eShape.Circle)
					{
						method_1(streamWriter, "G01 X" + Math.Round(unitPoint_2.X, 1) + " Y" + Math.Round(unitPoint_2.Y, 1));
						CircleTool circleTool = (CircleTool)drawingObjects[i];
						string text = ((item.CuttingDirection == CommonEnums.eRotationDirection.CCW) ? "G03 X" : "G02 X");
						double num = LineHelper.LineAngleR(circleTool.CircleParam.CenterPoint, unitPoint_2, 0.0);
						double double_ = num + ConversionHelper.DegressToRadians(180.0);
						double value = PointHelper.Distance(unitPoint_2, circleTool.CircleParam.CenterPoint);
						UnitPoint unitPoint4 = CircleHelper.PointOnCircle(circleTool.CircleParam.CenterPoint, Math.Round(value, 1), double_);
						UnitPoint unitPoint5 = circleTool.CircleParam.CenterPoint.Subtract(unitPoint_2);
						method_1(streamWriter, text + Math.Round(unitPoint4.X, 1) + " Y" + Math.Round(unitPoint4.Y, 1) + " I" + Math.Round(unitPoint5.X, 1) + " J" + Math.Round(unitPoint5.Y, 1));
						unitPoint5 = circleTool.CircleParam.CenterPoint.Subtract(unitPoint4);
						method_1(streamWriter, text + Math.Round(unitPoint_2.X, 1) + " Y" + Math.Round(unitPoint_2.Y, 1) + " I" + Math.Round(unitPoint5.X, 1) + " J" + Math.Round(unitPoint5.Y, 1));
					}
					else
					{
						drawingObjects[i].GetGCodeEntity(streamWriter);
					}
				}
				method_1(streamWriter, "M08");
				UnitPoint unitPoint_3 = (item.IsLiloPointOnShapeDifferent ? item.LoPointOnShape : item.LiloPointOnShape);
				if (item.OperationMode == CommonEnums.eOperationMode.OpenShape)
				{
					continue;
				}
				if (item.CuttingDirection == CommonEnums.eRotationDirection.CCW)
				{
					if (item.IsLeadOutAsArcSelected)
					{
						PointHelper.Distance(item.LeadOutArcCenterPoint, unitPoint_3);
						UnitPoint unitPoint6 = item.LeadOutArcCenterPoint.Subtract(unitPoint_3);
						method_1(streamWriter, "G03 X" + Math.Round(item.LeadOutPoint.X, 1) + " Y" + Math.Round(item.LeadOutPoint.Y, 1) + " I" + Math.Round(unitPoint6.X, 1) + " J" + Math.Round(unitPoint6.Y, 1));
					}
					else
					{
						method_1(streamWriter, "G01 X" + Math.Round(item.LeadOutPoint.X, 1) + " Y" + Math.Round(item.LeadOutPoint.Y, 1));
					}
				}
				else if (item.IsLeadOutAsArcSelected)
				{
					PointHelper.Distance(item.LeadOutArcCenterPoint, unitPoint_3);
					UnitPoint unitPoint7 = item.LeadOutArcCenterPoint.Subtract(unitPoint_3);
					method_1(streamWriter, "G03 X" + Math.Round(item.LeadOutPoint.X, 1) + " Y" + Math.Round(item.LeadOutPoint.Y, 1) + " I" + Math.Round(unitPoint7.X, 1) + " J" + Math.Round(unitPoint7.Y, 1));
				}
				else
				{
					method_1(streamWriter, "G01 X" + Math.Round(item.LeadOutPoint.X, 1) + " Y" + Math.Round(item.LeadOutPoint.Y, 1));
				}
			}
			method_1(streamWriter, "M05");
			streamWriter.Close();
		}
		fileStream.Close();
	}

	private void method_1(StreamWriter streamWriter_0, string string_2)
	{
		streamWriter_0.WriteGcodeLine(string_2);
	}
}
