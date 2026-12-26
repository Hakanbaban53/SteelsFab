using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Avalonia;
using Avalonia.Media;
using SkiaSharp;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal sealed class StockSheetPreview
    {
        internal List<RemnantTextMarkInfo>? CloneRemnantMarkingInfo { get; set; }
        internal List<TextMarkTool>? RemnantTextTools { get; set; }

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
                    CloneRemnantMarkingInfo = [];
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
                    RemnantTextTools = GetRemnantTextTools(CloneRemnantMarkingInfo ?? []);
                }
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
            }
        }

        internal DrawingImage? Render(List<UsedPortionTool>? usedPortions, double width, double height,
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

        private static void DrawSheetSize(DrawingContext context, IBrush brush, SKPath remaining,
            double width, double height, double scale)
        {
            TextTool? label = RemnantHelper.CreateStockSizeLabel(remaining, new RectangleF(0, 0, width, height), scale);
            if (label == null || CanvasContour.CreateGeometry(label) is not { } geometry)
            {
                return;
            }

            using DrawingContext.PushedState unscaled = context.PushTransform(Matrix.CreateScale(1 / scale, 1 / scale));
            context.DrawGeometry(brush, null, geometry);
        }

        internal static List<TextMarkTool>? GetRemnantTextTools(IReadOnlyList<RemnantTextMarkInfo>? remnantTextMarkInfos)
        {
            if (remnantTextMarkInfos.IsNullOrEmpty())
            {
                return null;
            }
            List<TextMarkTool> list = [];
            foreach (RemnantTextMarkInfo item in remnantTextMarkInfos)
            {
                List<CloseShapeTool> closeShapes = [];
                try
                {
                    List<IDrawObject>? drawObjects = [];
                    UnitPoint location = item.Location;
                    VectorTextParam vectorTextParam = new()
                    {
                        FontAngle = (item.TextInputParameter ?? throw new UnreachableException("TextInputParameter has no value.")).FontAngle,
                        FontHeight = item.TextInputParameter.FontHeight,
                        SkewAngle = item.TextInputParameter.SkewAngle,
                        Text = item.TextInputParameter.Text ?? throw new UnreachableException("Text has no value."),
                        TextWidth = item.TextInputParameter.TextWidth,
                        Units = item.TextInputParameter.Units,
                        VectorTextType = item.TextInputParameter.VectorTextType
                    };
                    VectorTextParam otherVectorTextParam = vectorTextParam;
                    drawObjects = CreateTextObjects(location, otherVectorTextParam);
                    if (drawObjects.IsNullOrEmpty())
                    {
                        return null;
                    }
                    drawObjects.ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                    });
                    closeShapes = MarkingHelper.GetMarkingShapes(drawObjects);
                    if (!closeShapes.IsNullOrEmpty())
                    {
                        TextMarkTool textmarkShape = TextMarkTool.GetTextmarkShape(new TextMarkParameters(closeShapes, item.TextInputParameter, location));
                        if (textmarkShape != null)
                        {
                            list.Add(textmarkShape);
                        }
                    }
                }
                catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                {
                    ExceptionHelper.LogError(exception);
                }
            }
            return list;
        }

        private static List<IDrawObject>? CreateTextObjects(UnitPoint unitPoint, VectorTextParam vectorTextParam)
        {
            List<IDrawObject> vectorTextDrawObjs = VectorTextCommand.GetVectorTextDrawObjs(unitPoint, vectorTextParam);
            return vectorTextDrawObjs.Count == 0 ? null : vectorTextDrawObjs;
        }
    }
}
