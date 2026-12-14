using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

internal sealed class StockSheetPreview
{
	internal List<RemnantTextMarkInfo> CloneRemnantMarkingInfo { get; set; }
	internal List<TextMarkTool> RemnantTextTools { get; set; }

	internal void Reset()
	{
		CloneRemnantMarkingInfo = null;
		RemnantTextTools = null;
	}

	internal void LoadRemnantText(StockUsedSheetInfo sheet)
	{
		try
		{
			if (!sheet.RemnantMarkingTexts.IsNullOrEmpty() && RemnantTextTools.IsNullOrEmpty())
			{
				CloneRemnantMarkingInfo = new List<RemnantTextMarkInfo>();
				var origin = sheet.RemainingSheetBoundingBox.Location;
				var offset = new UnitPoint(-origin.X, -origin.Y);
				foreach (var marking in sheet.RemnantMarkingTexts)
				{
					CloneRemnantMarkingInfo.Add(new RemnantTextMarkInfo
					{
						Location = marking.Location + offset,
						TextInputParameter = marking.TextInputParameter,
					});
				}
			}
			if (RemnantTextTools.IsNullOrEmpty())
				RemnantTextTools = GetRemnantTextTools(CloneRemnantMarkingInfo);
		}
		catch (Exception error)
		{
			ExceptionHelper.LogError(error);
		}
	}

	internal RenderTargetBitmap Render(List<UsedPortionTool> usedPortions, double width, double height,
		Size viewport, Vector dpi, bool rotated)
	{
		var pixels = PixelSize.FromSizeWithDpi(viewport, dpi);
		if (pixels.Width <= 0 || pixels.Height <= 0)
			return null;

		double scale = rotated ? Math.Min((viewport.Width - 1) / height, (viewport.Height - 1) / width) :
			Math.Min((viewport.Width - 1) / width, (viewport.Height - 1) / height);
		if (!double.IsFinite(scale) || scale <= 0)
			return null;

		var configuration = Configuration.GetConfiguration();
		var colors = new DisplayColors(configuration, screen: true);
		var sheet = new Rect(0, -height, width, height);
		var geometry = Directx2D.Display.CreateCamSheetGeometry(sheet, usedPortions ?? []);
		var target = new RenderTargetBitmap(pixels, dpi);
		try
		{
			using var context = target.CreateDrawingContext();
			var center = new Point(viewport.Width / 2, viewport.Height / 2);
			var transform = Matrix.CreateTranslation(-sheet.Center.X, -sheet.Center.Y) * Matrix.CreateScale(scale, scale);
			if (rotated)
				transform *= Matrix.CreateRotation(-Math.PI / 2);
			transform *= Matrix.CreateTranslation(center.X, center.Y);
			using var view = context.PushTransform(transform);
			var outline = colors.GetBrush(colors.DrawingColor);
			context.DrawGeometry(colors.GetBrush(colors.SheetColor), new Pen(outline, 1 / scale), geometry);
			if (RemnantTextTools != null)
			{
				var pen = new Pen(colors.GetBrush(colors.MarkingColor), 1 / scale);
				foreach (var text in RemnantTextTools)
					foreach (var shape in text.TextMarkToolParam.TextMarkCloseShapes)
						CanvasObjectDrawing.Draw(context, shape, pen);
			}
			return target;
		}
		catch
		{
			target.Dispose();
			throw;
		}
	}

	internal List<TextMarkTool> GetRemnantTextTools(List<RemnantTextMarkInfo> list_2)
	{
		if (list_2.IsNullOrEmpty())
		{
			return null;
		}
		List<TextMarkTool> list = new List<TextMarkTool>();
		foreach (RemnantTextMarkInfo item in list_2)
		{
			List<CloseShapeTool> list2 = new List<CloseShapeTool>();
			try
			{
				List<IDrawObject> list3 = new List<IDrawObject>();
				UnitPoint location = item.Location;
				VectorTextParam vectorTextParam = new VectorTextParam();
				vectorTextParam.FontAngle = item.TextInputParameter.FontAngle;
				vectorTextParam.FontHeight = item.TextInputParameter.FontHeight;
				vectorTextParam.SkewAngle = item.TextInputParameter.SkewAngle;
				vectorTextParam.Text = item.TextInputParameter.Text;
				vectorTextParam.TextWidth = item.TextInputParameter.TextWidth;
				vectorTextParam.Units = item.TextInputParameter.Units;
				vectorTextParam.VectorTextType = item.TextInputParameter.VectorTextType;
				VectorTextParam vectorTextParam_ = vectorTextParam;
				list3 = method_0(location, vectorTextParam_);
				if (list3.IsNullOrEmpty())
				{
					return null;
				}
				list3.ForEach((IDrawObject idrawObject_0) =>
				{
					idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
				});
				list2 = MarkingHelper.GetMarkingShapes(list3);
				if (!list2.IsNullOrEmpty())
				{
					TextMarkTool textmarkShape = TextMarkTool.GetTextmarkShape(new TextMarkParameters(list2, item.TextInputParameter, location));
					if (textmarkShape != null)
					{
						list.Add(textmarkShape);
					}
				}
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
			}
		}
		return list;
	}

	private List<IDrawObject> method_0(UnitPoint unitPoint_0, VectorTextParam vectorTextParam_0)
	{
		List<IDrawObject> vectorTextDrawObjs = VectorTextCommand.GetVectorTextDrawObjs(unitPoint_0, vectorTextParam_0);
		if (!vectorTextDrawObjs.Any())
		{
			return null;
		}
		return vectorTextDrawObjs;
	}
}
