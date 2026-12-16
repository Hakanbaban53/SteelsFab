using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.Printing.Utils;

namespace SteelsCAM.CadCam.Command;

public class PrintCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2086
	{
		public List<IDrawObject> list_0;

		public void method_0(RemnantTool remnantTool_0)
		{
			list_0.Add(remnantTool_0);
		}

		public void method_1(TextMarkTool textMarkTool_0)
		{
			list_0.Add(textMarkTool_0);
		}
	}

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	public override void Execute()
	{
		if (CanExecute())
		{
			method_0();
		}
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas != null)
		{
			return CurrentCanvas.DataModel.DrawingObjects.Count > 0;
		}
		return false;
	}

	private void method_0()
	{
		CurrentCanvas.SetCommand(new NoneCommand());
		RectangleF rectangleF = default;
		List<IDrawObject> list_0 = new List<IDrawObject>();
		if (CurrentCanvas is WPFCamCanvas)
		{
			WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
			list_0.AddRange(CurrentCanvas.DataModel.DrawingObjects);
			bool flag = list_0.Any((IDrawObject idrawObject_0) => BevelShapeHelper.HasAnyBevelCloseShape(idrawObject_0 as CAMShapeTool));
			IEnumerable<IDrawObject> objects = CurrentCanvas.DataModel.DimensionLayer.Objects;
			if (!objects.IsNullOrEmpty())
			{
				list_0.AddRange(objects);
			}
			if (wPFCamCanvas.RemnantShapes != null)
			{
				wPFCamCanvas.RemnantShapes.ForEach((RemnantTool remnantTool_0) =>
				{
					list_0.Add(remnantTool_0);
				});
			}
			if (!wPFCamCanvas.RemanantMarkingTexts.IsNullOrEmpty())
			{
				wPFCamCanvas.RemanantMarkingTexts.ForEach((TextMarkTool textMarkTool_0) =>
				{
					list_0.Add(textMarkTool_0);
				});
			}
			if (flag)
			{
				rectangleF = method_2(list_0);
			}
			else
			{
				rectangleF = RectangleHelper.GetFullBoundingRectangle(list_0);
				rectangleF.Inflate(15.0 * CommonConstants.MMScan, 15.0 * CommonConstants.MMScan);
			}
		}
		else
		{
			list_0.AddRange(CurrentCanvas.DataModel.DrawingObjects);
			IEnumerable<IDrawObject> objects2 = CurrentCanvas.DataModel.DimensionLayer.Objects;
			if (!objects2.IsNullOrEmpty())
			{
				list_0.AddRange(objects2);
			}
			if (!CurrentCanvas.DataModel.BackgroundLayer.Objects.IsNullOrEmpty())
			{
				list_0.AddRange(CurrentCanvas.DataModel.BackgroundLayer.Objects);
			}
			rectangleF = RectangleHelper.GetFullBoundingRectangle(list_0);
		}
		var (drawing, size) = CanvasObjectDrawing.RecordPrint(list_0, (CurrentCanvas as WPFCamCanvas)?.ToolPath,
			rectangleF, CurrentCanvas.ConfigurationSettings);
		var preview = PrintControlFactory.Create(drawing, size, SelectPrintOutput);
		preview.Icon = ApplicationExtensions.BaseOwner?.Icon;
		DialogHelper.ApplyDialogResources(preview);
		DialogHelper.ShowAvaloniaDialog(null, preview);
	}

	private string SelectPrintOutput(Window owner, string extension)
	{
		var format = extension switch
		{
			"pdf" => CommonEnums.FileExtension.PDF,
			"xps" => CommonEnums.FileExtension.XPS,
			_ => CommonEnums.FileExtension.PRN
		};
		string fileName = CurrentCanvas.FileName;
		using var dialog = new SaveFileDialogWithPreview(CurrentCanvas.CurrentApplicationMode, format)
		{
			SelectPathOnly = true,
			InitialDirectory = Path.GetDirectoryName(fileName),
			FileName = Path.GetFileNameWithoutExtension(fileName)
		};
		return dialog.ShowForSave(owner) ? dialog.GetFilePath() : null;
	}

	private RectangleF method_2(List<IDrawObject> list_0)
	{
		RectangleF rectangleF = RectangleHelper.GetFullBoundingRectangle(list_0);
		try
		{
			List<CAMShapeTool> list = list_0.OfType<CAMShapeTool>().ToList();
			foreach (CAMShapeTool item in list)
			{
				CAMShapeTool cAMShapeTool = item;
				if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
				{
					List<IDrawObject> list2 = new List<IDrawObject>();
					list2.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape);
					RectangleF fullBoundingRectangle = RectangleHelper.GetFullBoundingRectangle(list2);
					rectangleF = RectangleF.Union(rectangleF, fullBoundingRectangle);
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return rectangleF;
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return BevelShapeHelper.HasAnyBevelCloseShape(idrawObject_0 as CAMShapeTool);
	}
}
