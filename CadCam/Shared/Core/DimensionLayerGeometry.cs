using Avalonia;
using Avalonia.Media;
using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam
{
    public class DimensionLayerGeometry : LayerGeometryBase
    {
        private readonly GeometryGroup lines = new();
        private readonly GeometryGroup lettering = new() { FillRule = FillRule.EvenOdd };
        private readonly GeometryGroup arrows = new() { FillRule = FillRule.EvenOdd };

        public DimensionLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer) : base(target, canvas, layer)
        {
        }

        public override void Draw()
        {
            if (layerToDraw.IsDirty)
            {
                CreateOrUpdateGeometry();
                layerToDraw.IsDirty = false;
                layerToDraw.IsSelectionDirty = false;
            }
            DrawOnCanvas(renderTarget, renderTarget.StrokeWidth);
            foreach (IDrawObject item in layerToDraw.SelectedObjects)
            {
                item.DrawDx(renderTarget, drawingCanvas);
            }
        }

        internal override void DrawOnBitmap(DrawingContext context, DisplayColors colors, float strokeWidth)
        {
            using DrawingContext.PushedState options = context.PushRenderOptions(new RenderOptions { EdgeMode = EdgeMode.Antialias });
            Draw(context, new Pen(colors.GetBrush(colors.DimensionColor), strokeWidth));
        }

        private void DrawOnCanvas(CanvasRenderTarget target, float strokeWidth)
        {
            Rect? bounds = null;
            if (lines.Children.Count != 0)
            {
                bounds = CanvasOperationPaths.IncludeStrokeBounds(null, lines, strokeWidth);
            }

            if (lettering.Children.Count != 0)
            {
                bounds = CanvasOperationPaths.IncludeStrokeBounds(bounds, lettering, strokeWidth);
            }

            if (arrows.Children.Count != 0)
            {
                bounds = CanvasOperationPaths.IncludeStrokeBounds(bounds, arrows, strokeWidth);
            }

            if (bounds is not Rect area)
            {
                return;
            }

            DisplayColors colors = target.DisplayBrush.DisplayColor;
            IBrush ink = colors.GetBrush(colors.DimensionColor);
            target.DrawAvaloniaLayer(area, context => Draw(context, new Pen(ink, strokeWidth)), EdgeMode.Antialias);
        }

        internal void Draw(DrawingContext context, IPen pen)
        {
            context.DrawGeometry(null, pen, lines);
            context.DrawGeometry(pen.Brush, null, lettering);
            context.DrawGeometry(pen.Brush, null, arrows);
        }

        public override void DeleteDrawObject(IDrawObject objectToDelete, bool createOrUpdateGeometry = true)
        {
            if (objectToDelete is CompositeDimensionTool dimension && createOrUpdateGeometry && LayerGeometryUpdateRequired)
            {
                Rebuild(dimension);
            }
        }

        public override void CreateOrUpdateGeometry() => Rebuild(null);

        private void Rebuild(CompositeDimensionTool removed)
        {
            Clear();
            foreach (IDrawObject item in layerToDraw.Objects)
            {
                if (item.IsDxfHidden || item is not CompositeDimensionTool dimension || ReferenceEquals(dimension, removed)
                    || dimension.DimensionParameter.DimensionObjects is not { Count: > 0 } objects)
                {
                    continue;
                }

                foreach (IDrawObject part in objects)
                {
                    if (CanvasContour.CreateGeometry(part) is not { } geometry)
                    {
                        continue;
                    }

                    GeometryGroup group = part switch
                    {
                        CloseShapeTool => arrows,
                        TextTool => lettering,
                        _ => lines,
                    };
                    group.Children.Add(geometry);
                }
                dimension.ShapeParam.SetDirty(isDirty: false);
            }
        }

        public override void Clear()
        {
            lines.Children.Clear();
            lettering.Children.Clear();
            arrows.Children.Clear();
        }
    }
}
