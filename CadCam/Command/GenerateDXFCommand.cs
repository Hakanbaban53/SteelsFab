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

public class GenerateDXFCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2052
	{
		public string string_0;

		public string string_1;

		public GenerateDXFCommand generateDXFCommand_0;

		public void method_0(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0)
		{
			string string_ = Path.Combine(string_0, $"{string_1}.dxf");
			if (bool_0)
			{
				wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
				wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
				wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
				generateDXFCommand_0.camCanvas.RebuildCanvasGeometry();
				string_ = Path.Combine(string_0, $"{string_1}{int_0 + 1}.dxf");
			}
			generateDXFCommand_0.method_2(string_);
		}

		public void method_1(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0)
		{
			wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
			wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
			wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
			generateDXFCommand_0.camCanvas.RebuildCanvasGeometry();
			string string_ = Path.Combine(string_0, $"{string_1}{int_0 + 1}.dxf");
			generateDXFCommand_0.method_2(string_);
		}
	}

	[CompilerGenerated]
	private sealed class Class2053
	{
		public List<IDrawObject> list_0;

		public void method_0(RemnantTool remnantTool_0)
		{
			list_0.Add(remnantTool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2054
	{
		public List<IDrawObject> list_0;

		public void method_0(RemnantTool remnantTool_0)
		{
			list_0.Add(remnantTool_0);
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
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, IEnumerable<IDrawObject>> func_1;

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
			camCanvas = CurrentCanvas as WPFCamCanvas;
			camCanvas.DisableMouseMove();
			method_0(IsQuickExport);
			camCanvas.EnableMouseMove();
		}
	}

	private void method_0(bool bool_4 = false)
	{
		camCanvas.NewDrawingObject = null;
		camCanvas.MCommandHelper.HandleCancelMove();
		camCanvas.SaveShapesToMultiSheetDirectory();
		Configuration configuration = Configuration.GetConfiguration();
		string string_1 = configuration.OutputFilePrefix;
		string string_2;
		if (!bool_4)
		{
			string_2 = CommonFunction.GetOutputDirectory(CommandEnums.OutputFileType.DXF, string.Empty);
			if (!CommonFunction.GetOutputDirectory(CommandEnums.OutputFileType.DXF, configuration.ExportDirectoryPath, ref string_2, ref string_1))
			{
				return;
			}
		}
		else
		{
			string_2 = ExportDirectory;
			string_1 = ExportFileNameOnly;
		}
		SheetHelper.ExecuteOnSheets(camCanvas, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool flag) =>
		{
			string string_3 = Path.Combine(string_2, $"{string_1}.dxf");
			if (flag)
			{
				wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
				wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
				wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
				camCanvas.RebuildCanvasGeometry();
				string_3 = Path.Combine(string_2, $"{string_1}{int_0 + 1}.dxf");
			}
			method_2(string_3);
		}, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0) =>
		{
			wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
			wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
			wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
			camCanvas.RebuildCanvasGeometry();
			string string_3 = Path.Combine(string_2, $"{string_1}{int_0 + 1}.dxf");
			method_2(string_3);
		}, bool_0: true);
		Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
		DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
	}

	[Obsolete]
	private void method_1(string string_2)
	{
		if (camCanvas.CurrentSheetReplicateCount == 0 || camCanvas.ToolPath.Count < 2)
		{
			return;
		}
		lock (this)
		{
			List<LeadPoint> list = new List<LeadPoint>();
			List<IDrawObject> list_0 = new List<IDrawObject>();
			List<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(camCanvas.ToolPath);
			foreach (LeadPoint item9 in leadPointsForExport)
			{
				if (item9.DrawObjects == null || item9.DrawObjects.Count == 0)
				{
					continue;
				}
				if (item9 is RemnantLeadPoint)
				{
					list.Add(item9);
					continue;
				}
				if (item9 is BevelLeadPoint)
				{
					if (item9.IsLeadInAsArcSelected)
					{
						UnitPoint p = (item9.IsLiloPointOnShapeDifferent ? item9.LiPointOnShape : item9.LiloPointOnShape);
						ArcParameter arcParameter = item9.LeadInObject.ShapeParam as ArcParameter;
						if (arcParameter == null)
						{
							arcParameter = new ArcParameter(item9.LeadInArcCenterPoint, item9.LeadInPoint, p);
						}
						IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter);
						list_0.Add(item);
					}
					else
					{
						UnitPoint p2 = (item9.IsLiloPointOnShapeDifferent ? item9.LiPointOnShape : item9.LiloPointOnShape);
						IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(item9.LeadInPoint, p2));
						list_0.Add(item2);
					}
					foreach (IDrawObject drawObject in item9.DrawObjects)
					{
						drawObject.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
						list_0.Add(drawObject);
					}
					UnitPoint unitPoint = (item9.IsLiloPointOnShapeDifferent ? item9.LoPointOnShape : item9.LiloPointOnShape);
					if (item9.IsLeadOutAsArcSelected)
					{
						ArcParameter arcParameter2 = item9.LeadOutObject.ShapeParam as ArcParameter;
						if (arcParameter2 == null)
						{
							arcParameter2 = new ArcParameter(item9.LeadOutArcCenterPoint, unitPoint, item9.LeadOutPoint);
						}
						IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter2);
						list_0.Add(item3);
					}
					else
					{
						IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, item9.LeadOutPoint));
						list_0.Add(item2);
					}
					continue;
				}
				if (item9.OperationMode == CommonEnums.eOperationMode.Marking)
				{
					foreach (IDrawObject drawObject2 in item9.DrawObjects)
					{
						drawObject2.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
						list_0.Add(drawObject2);
					}
					continue;
				}
				if (item9.OperationMode == CommonEnums.eOperationMode.OpenShape)
				{
					foreach (IDrawObject drawObject3 in item9.DrawObjects)
					{
						drawObject3.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
						list_0.Add(drawObject3);
					}
					continue;
				}
				CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item9.DrawObjects);
				if (item9.CuttingDirection == CommonEnums.eRotationDirection.CW)
				{
					if (item9.IsLeadInAsArcSelected)
					{
						UnitPoint p3 = (item9.IsLiloPointOnShapeDifferent ? item9.LiPointOnShape : item9.LiloPointOnShape);
						ArcParameter arcParameter3 = item9.LeadInObject.ShapeParam as ArcParameter;
						if (arcParameter3 == null)
						{
							arcParameter3 = new ArcParameter(item9.LeadInArcCenterPoint, item9.LeadInPoint, p3);
						}
						IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter3);
						list_0.Add(item4);
					}
					else
					{
						UnitPoint p4 = (item9.IsLiloPointOnShapeDifferent ? item9.LiPointOnShape : item9.LiloPointOnShape);
						IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(item9.LeadInPoint, p4));
						list_0.Add(item2);
					}
					List<IDrawObject> drawingObjects = ((CloseShapeParameter)closeShapeTool.ShapeParam).DrawingObjects;
					list_0.AddRange(drawingObjects);
					UnitPoint unitPoint2 = (item9.IsLiloPointOnShapeDifferent ? item9.LoPointOnShape : item9.LiloPointOnShape);
					if (item9.IsLeadOutAsArcSelected)
					{
						ArcParameter arcParameter4 = item9.LeadOutObject.ShapeParam as ArcParameter;
						if (arcParameter4 == null)
						{
							arcParameter4 = new ArcParameter(item9.LeadOutArcCenterPoint, unitPoint2, item9.LeadOutPoint);
						}
						IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter4);
						list_0.Add(item5);
					}
					else
					{
						IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint2, item9.LeadOutPoint));
						list_0.Add(item2);
					}
					continue;
				}
				UnitPoint unitPoint3 = (item9.IsLiloPointOnShapeDifferent ? item9.LiPointOnShape : item9.LiloPointOnShape);
				if (item9.IsLeadInAsArcSelected)
				{
					ArcParameter arcParameter5 = item9.LeadInObject.ShapeParam as ArcParameter;
					if (arcParameter5 == null)
					{
						arcParameter5 = new ArcParameter(item9.LeadInArcCenterPoint, item9.LeadInPoint, unitPoint3);
					}
					IDrawObject item6 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter5);
					list_0.Add(item6);
				}
				else
				{
					IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(item9.LeadInPoint, unitPoint3));
					list_0.Add(item2);
				}
				List<IDrawObject> drawingObjects2 = ((CloseShapeParameter)closeShapeTool.ShapeParam).DrawingObjects;
				list_0.AddRange(drawingObjects2);
				UnitPoint unitPoint4 = (item9.IsLiloPointOnShapeDifferent ? item9.LoPointOnShape : item9.LiloPointOnShape);
				if (item9.IsLeadOutAsArcSelected)
				{
					ArcParameter arcParameter6 = item9.LeadOutObject.ShapeParam as ArcParameter;
					if (arcParameter6 == null)
					{
						arcParameter6 = new ArcParameter(item9.LeadOutArcCenterPoint, unitPoint4, item9.LeadOutPoint);
					}
					IDrawObject item7 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter6);
					list_0.Add(item7);
				}
				else
				{
					IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint4, item9.LeadOutPoint));
					list_0.Add(item2);
				}
			}
			if (list.Count == 1)
			{
				LeadPoint leadPoint = list[0];
				RemnantTool remnantTool = (RemnantTool)leadPoint.DrawObjects.First();
				UnitPoint p5 = (leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape);
				IDrawObject item8 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(leadPoint.LeadInPoint, p5));
				list_0.Add(item8);
				list_0.Add(remnantTool);
				item8 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(remnantTool.RemnantParam.Points.Last(), leadPoint.LeadOutPoint));
				list_0.Add(item8);
			}
			else if (camCanvas.RemnantShapes != null)
			{
				camCanvas.RemnantShapes.ForEach((RemnantTool remnantTool_0) =>
				{
					list_0.Add(remnantTool_0);
				});
			}
			if (File.Exists(string_2))
			{
				File.Delete(string_2);
			}
			camCanvas.DataModel.Save(string_2, list_0);
		}
	}

	private void method_2(string string_2)
	{
		if (camCanvas.CurrentSheetReplicateCount == 0)
		{
			return;
		}
		lock (this)
		{
			List<IDrawObject> list_0 = camCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0 is CAMShapeTool).SelectMany((IDrawObject idrawObject_0) =>
			{
				CAMShapeTool cAMShapeTool = idrawObject_0 as CAMShapeTool;
				List<IDrawObject> drawingObjects = cAMShapeTool.GetDrawingObjects();
				drawingObjects.AddRange(BevelShapeHelper.smethod_15(cAMShapeTool));
				return drawingObjects;
			}).ToList();
			if (camCanvas.RemnantShapes != null)
			{
				camCanvas.RemnantShapes.ForEach((RemnantTool remnantTool_0) =>
				{
					list_0.Add(remnantTool_0);
				});
			}
			if (File.Exists(string_2))
			{
				File.Delete(string_2);
			}
			camCanvas.DataModel.Save(string_2, list_0);
		}
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is CAMShapeTool;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_1(IDrawObject idrawObject_0)
	{
		CAMShapeTool cAMShapeTool = idrawObject_0 as CAMShapeTool;
		List<IDrawObject> drawingObjects = cAMShapeTool.GetDrawingObjects();
		drawingObjects.AddRange(BevelShapeHelper.smethod_15(cAMShapeTool));
		return drawingObjects;
	}
}
