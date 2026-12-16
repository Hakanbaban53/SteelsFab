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
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class GenerateDXFCommandV7 : GenerateFileBaseCommand
{
	[CompilerGenerated]
	private sealed class Class1008
	{
		public string string_0;

		public string string_1;

		public GenerateDXFCommandV7 generateDXFCommandV7_0;

		public void method_0(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0)
		{
			string string_ = Path.Combine(string_0, $"{string_1}.dxf");
			if (bool_0)
			{
				SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
				generateDXFCommandV7_0.camCanvas.RebuildCanvasGeometry();
				string_ = generateDXFCommandV7_0.GenerateFileNameToSave(wpfcamCanvas_0, string_1, int_0, bool_0, "dxf", sheetInfo_0);
			}
			generateDXFCommandV7_0.method_3(wpfcamCanvas_0, string_);
		}

		public void method_1(WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0)
		{
			SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
			generateDXFCommandV7_0.camCanvas.RebuildCanvasGeometry();
			bool bool_ = wpfcamCanvas_0.MultiSheetFileNames.Count > 1;
			string string_ = generateDXFCommandV7_0.GenerateFileNameToSave(wpfcamCanvas_0, string_1, int_0, bool_, "dxf", sheetInfo_0);
			generateDXFCommandV7_0.method_3(wpfcamCanvas_0, string_);
		}
	}

	[CompilerGenerated]
	private sealed class Class1009
	{
		public List<IDrawObject> list_0;

		public void method_0(RemnantTool remnantTool_0)
		{
			list_0.Add(remnantTool_0);
		}
	}

	private WPFCamCanvas camCanvas;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, IEnumerable<IDrawObject>> func_2;

	public override void Execute()
	{
		if (CanExecute())
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			camCanvas = CurrentCanvas as WPFCamCanvas;
			camCanvas.DisableMouseMove();
			method_2(IsQuickExport);
			camCanvas.EnableMouseMove();
		}
	}

	private void method_2(bool bool_4 = false)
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
				SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
				camCanvas.RebuildCanvasGeometry();
				string_3 = GenerateFileNameToSave(wpfcamCanvas_0, string_1, int_0, flag, "dxf", sheetInfo_0);
			}
			method_3(wpfcamCanvas_0, string_3);
		}, (WPFCamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0) =>
		{
			SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
			camCanvas.RebuildCanvasGeometry();
			bool bool_5 = wpfcamCanvas_0.MultiSheetFileNames.Count > 1;
			string string_3 = GenerateFileNameToSave(wpfcamCanvas_0, string_1, int_0, bool_5, "dxf", sheetInfo_0);
			method_3(wpfcamCanvas_0, string_3);
		}, bool_0: true);
		Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
		DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
	}

	private void method_3(WPFCamCanvas wpfcamCanvas_0, string string_3)
	{
		if (wpfcamCanvas_0.CurrentSheetReplicateCount == 0 || string.IsNullOrEmpty(string_3))
		{
			return;
		}
		lock (this)
		{
			List<IDrawObject> list_0 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0 is CAMShapeTool).SelectMany((IDrawObject idrawObject_0) =>
			{
				CAMShapeTool cAMShapeTool = idrawObject_0 as CAMShapeTool;
				List<IDrawObject> drawingObjects = cAMShapeTool.GetDrawingObjects();
				drawingObjects.AddRange(BevelShapeHelper.smethod_15(cAMShapeTool));
				return drawingObjects;
			}).ToList();
			if (!wpfcamCanvas_0.DataModel.DimensionLayer.Objects.IsNullOrEmpty())
			{
				list_0.AddRange(wpfcamCanvas_0.DataModel.DimensionLayer.Objects.ToList());
			}
			if (wpfcamCanvas_0.RemnantShapes != null)
			{
				wpfcamCanvas_0.RemnantShapes.ForEach((RemnantTool remnantTool_0) =>
				{
					list_0.Add(remnantTool_0);
				});
			}
			if (File.Exists(string_3))
			{
				File.Delete(string_3);
			}
			wpfcamCanvas_0.DataModel.Save(string_3, list_0);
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
