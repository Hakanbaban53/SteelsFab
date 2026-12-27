using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Media;

namespace SteelsFab.CadCam.CAM.Rendering
{
    internal class CamLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer otherCanvasLayer) : CamLayerGeometryBase(target, canvas, otherCanvasLayer)
    {
        private HashSet<IDrawObject> drawObjects = [];

        public override void Draw()
        {
            CanvasRenderTarget renderTargetD2D = RenderTarget;
            float strokeWidth = RenderTarget.StrokeWidth;
            RenderLayer(renderTargetD2D, strokeWidth);
        }

        internal override void DrawOnBitmap(DrawingContext context, DisplayColors colors, float strokeWidth)
        {
            CamCanvas canvas = (CamCanvas)DrawingCanvas;
            using (context.PushRenderOptions(new RenderOptions { EdgeMode = EdgeMode.Antialias }))
            {
                DrawParts(context, GetGeometrySnapshot(), canvas.ConfigurationSettings, colors, strokeWidth);
            }

            Pen pen = new(colors.GetBrush(colors.DrawingColor), strokeWidth);
            foreach (IDrawObject item in drawObjects)
            {
                CanvasObjectDrawing.Draw(context, item, pen);
            }

            CreateToolPathDrawing(canvas, colors, strokeWidth)?.Draw(context);
            DrawAnnotations(context, canvas, colors, strokeWidth, 1f / strokeWidth);
        }

        public override void DeleteDrawObject(IDrawObject objectToDelete, bool createOrUpdateGeometry = true)
        {
            if (objectToDelete == null)
            {
                return;
            }
            RemoveGeometry(objectToDelete);
            _ = drawObjects.Remove(objectToDelete);
        }

        public override void Clear()
        {
            ClearGeometry();
            layerToDraw.ClearSelectedObjects();
            drawObjects = [];
        }

        private void RebuildLayer(ICanvasLayer canvasLayer)
        {
            canvasLayer.IsDirty = false;
            if (!canvasLayer.Objects.IsNullOrEmpty())
            {
                CacheLayerShapes(canvasLayer);
            }
        }

        private void CacheLayerShapes(ICanvasLayer canvasLayer)
        {
            foreach (IDrawObject item in canvasLayer.Objects.ToList())
            {
                if (item is CAMShapeTool)
                {
                    CacheGeometry((CAMShapeTool)item);
                    item.ShapeParam.SetDirty(isDirty: false);
                }
                else
                {
                    _ = drawObjects.Add(item);
                }
            }
        }

        private void RenderLayer(CanvasRenderTarget canvasRenderTarget, float strokeWidth)
        {
            if (layerToDraw.IsDirty)
            {
                RebuildLayer(layerToDraw);
            }
            DrawShapes(canvasRenderTarget, strokeWidth);
            layerToDraw.IsSelectionDirty = false;
            DrawGuideObjects();
        }

        private void DrawShapes(CanvasRenderTarget canvasRenderTarget, float strokeWidth)
        {
            DisplayColors colors = canvasRenderTarget.DisplayBrush.DisplayColor;
            CamCanvas canvas = (CamCanvas)DrawingCanvas;
            CamGeometry.DrawLayer(canvasRenderTarget, GetGeometrySnapshot(), strokeWidth,
                (context, shapes) => DrawParts(context, shapes, canvas.ConfigurationSettings, colors, strokeWidth));
            if (drawObjects.Count != 0)
            {
                canvasRenderTarget.DrawAvaloniaLayer(CanvasObjectDrawing.Record(drawObjects, colors.GetBrush(colors.DrawingColor), strokeWidth), strokeWidth);
            }

            Configuration preferences = Configuration.GetConfiguration();
            CurrentToolPath(canvas)?.DrawScreen(canvasRenderTarget, colors, strokeWidth,
                preferences.LeadInOutThickness, preferences.ShowRapidMoves);

            DrawingGroup annotations = new();
            using (DrawingContext context = annotations.Open())
            {
                DrawAnnotations(context, canvas, colors, strokeWidth, canvasRenderTarget.Transform.M11);
            }

            canvasRenderTarget.DrawAvaloniaLayer(annotations, strokeWidth);
        }

        internal static void DrawParts(DrawingContext context, IReadOnlyList<CamGeometry> shapes, Configuration settings,
            DisplayColors colors, float strokeWidth)
        {
            Dictionary<string, IBrush> palette = [];
            bool screen = colors.UsesScreenColors;
            foreach (CamGeometry shape in shapes)
            {
                CAMShapeTool part = shape.CamShape;
                IBrush? fill = part.IsShadowShape || !settings.IsFillPartsWithColor
                    ? null
                    : part.IsSelected && !screen
                        ? colors.GetBrush(colors.SelectedObjectColor)
                        : CamGeometry.PartBrush(palette, part.DrawingFillColor);
                shape.DrawShape(context, settings, colors, strokeWidth, screen, fill);
            }
            foreach (CamGeometry shape in shapes)
            {
                shape.DrawMicroJoints(context, colors, strokeWidth);
            }
        }

        private static DrawingGroup? CreateToolPathDrawing(CamCanvas canvas, DisplayColors colors, float strokeWidth)
        {
            Configuration preferences = Configuration.GetConfiguration();
            return CurrentToolPath(canvas)?.CreateDrawing(colors, strokeWidth,
                preferences.LeadInOutThickness, showRapidMoves: preferences.ShowRapidMoves);
        }

        // A path made before the parts last changed no longer fits them, so it is not drawn.
        private static ToolPathGeometryDrawingObjects? CurrentToolPath(CamCanvas canvas)
        {
            return canvas.IsToolPathCurrent ? canvas.ToolPath.GetToolPathGeometryDrawingObjects() : null;
        }

        private static void DrawAnnotations(DrawingContext context, CamCanvas canvas, DisplayColors colors,
            float strokeWidth, float scale)
        {
            DrawAnnotations(context, canvas.RemnantShapes, canvas.RemanantMarkingTexts, colors, strokeWidth, scale);
        }

        internal static void DrawAnnotations(DrawingContext context, IEnumerable<RemnantTool>? remnants,
            IEnumerable<TextMarkTool>? markings, DisplayColors colors, float strokeWidth, float scale)
        {
            if (remnants != null)
            {
                foreach (RemnantTool remnant in remnants)
                {
                    remnant?.DrawOverview(context, colors, strokeWidth, scale);
                }
            }
            if (markings == null)
            {
                return;
            }

            try
            {
                Pen pen = new(colors.GetBrush(colors.MarkingColor), strokeWidth);
                foreach (TextMarkTool mark in markings)
                {
                    if (mark == null)
                    {
                        continue;
                    }

                    foreach (CloseShapeTool outline in mark.TextMarkToolParam.TextMarkCloseShapes)
                    {
                        if (CanvasContour.CreateGeometry(outline.CloseShapeParam.DrawingObjects) is { } geometry)
                        {
                            context.DrawGeometry(null, pen, geometry);
                        }
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }
    }
}
