using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using SkiaSharp;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.DrawingDialogs
{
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
                    PointF origin = sheet.RemainingSheetBoundingBox.Location;
                    UnitPoint offset = new(-origin.X, -origin.Y);
                    foreach (RemnantTextMarkInfo marking in sheet.RemnantMarkingTexts)
                    {
                        CloneRemnantMarkingInfo.Add(new RemnantTextMarkInfo
                        {
                            Location = marking.Location + offset,
                            TextInputParameter = marking.TextInputParameter,
                        });
                    }
                }
                if (RemnantTextTools.IsNullOrEmpty())
                {
                    RemnantTextTools = GetRemnantTextTools(CloneRemnantMarkingInfo);
                }
            }
            catch (Exception error)
            {
                ExceptionHelper.LogError(error);
            }
        }

        internal DrawingImage Render(List<UsedPortionTool> usedPortions, double width, double height,
            Size viewport, bool rotated, bool showSheetSize = false)
        {
            Rect sheet = new(0, -height, width, height);
            Matrix transform = CreateTransform(sheet, viewport, rotated, out double scale);
            if (!double.IsFinite(scale) || scale <= 0)
            {
                return null;
            }

            Configuration configuration = Configuration.GetConfiguration();
            DisplayColors colors = new(configuration, screen: true);
            using SKPath remaining = RemnantHelper.CreateStockBoundary(sheet, usedPortions);
            Geometry geometry = ShapeClippingHelper.ToGeometry(remaining);
            DrawingGroup drawing = new();
            using (DrawingContext context = drawing.Open())
            {
                Rect bounds = new(viewport);
                context.FillRectangle(Brushes.Transparent, bounds);
                using DrawingContext.PushedState clip = context.PushClip(bounds);
                using DrawingContext.PushedState view = context.PushTransform(transform);
                IBrush outline = colors.GetBrush(colors.DrawingColor);
                context.DrawGeometry(colors.GetBrush(colors.SheetColor), new Pen(outline, 1 / scale), geometry);
                if (showSheetSize)
                {
                    DrawSheetSize(context, outline, remaining, width, height, scale);
                }

                if (RemnantTextTools != null)
                {
                    Pen pen = new(colors.GetBrush(colors.MarkingColor), 1 / scale);
                    foreach (TextMarkTool text in RemnantTextTools)
                    {
                        foreach (CloseShapeTool shape in text.TextMarkToolParam.TextMarkCloseShapes)
                        {
                            CanvasObjectDrawing.Draw(context, shape, pen);
                        }
                    }
                }
            }
            return new DrawingImage { Drawing = drawing };
        }

        internal static Matrix CreateTransform(Rect sheet, Size viewport, bool rotated, out double scale)
        {
            double width = rotated ? sheet.Height : sheet.Width;
            double height = rotated ? sheet.Width : sheet.Height;
            scale = Math.Min((viewport.Width - 1) / width, (viewport.Height - 1) / height);
            Matrix transform = Matrix.CreateTranslation(-sheet.Center.X, -sheet.Center.Y) * Matrix.CreateScale(scale, scale);
            if (rotated)
            {
                transform *= Matrix.CreateRotation(-Math.PI / 2);
            }

            return transform * Matrix.CreateTranslation(viewport.Width / 2, viewport.Height / 2);
        }

        private static void DrawSheetSize(DrawingContext context, IBrush brush, SkiaSharp.SKPath remaining,
            double width, double height, double scale)
        {
            TextTool label = RemnantHelper.CreateStockSizeLabel(remaining, new RectangleF(0, 0, width, height), scale);
            if (label == null || CanvasContour.CreateGeometry(label) is not { } geometry)
            {
                return;
            }

            using DrawingContext.PushedState unscaled = context.PushTransform(Matrix.CreateScale(1 / scale, 1 / scale));
            context.DrawGeometry(brush, null, geometry);
        }

        internal List<TextMarkTool> GetRemnantTextTools(List<RemnantTextMarkInfo> list_2)
        {
            if (list_2.IsNullOrEmpty())
            {
                return null;
            }
            List<TextMarkTool> list = new();
            foreach (RemnantTextMarkInfo item in list_2)
            {
                List<CloseShapeTool> list2 = new();
                try
                {
                    List<IDrawObject> list3 = new();
                    UnitPoint location = item.Location;
                    VectorTextParam vectorTextParam = new();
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
}
