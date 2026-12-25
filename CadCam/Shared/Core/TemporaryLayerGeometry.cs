using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class TemporaryLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer) : LayerGeometryBase(target, canvas, layer)
    {
        private readonly CanvasOperationPaths paths = new();
        private List<IDrawObject> importedObjects = [];

        public override void Draw()
        {
            CanvasRenderTarget target = RenderTarget;
            DrawPreview(target, target.ViewTransform, 1f);
        }

        internal override void DrawOnBitmap(DrawingContext context, DisplayColors colors, float strokeWidth)
        {
            if (layerToDraw.IsDirty)
            {
                UpdatePaths();
            }

            using DrawingContext.PushedState options = context.PushRenderOptions(new RenderOptions { EdgeMode = EdgeMode.Antialias });
            DrawPaths(context, colors, strokeWidth);
            layerToDraw.IsSelectionDirty = false;
        }

        public override void DeleteDrawObject(IDrawObject objectToDelete, bool createOrUpdateGeometry = true)
        {
            layerToDraw.IsDirty = true;
        }

        public override void Clear()
        {
            paths.Clear();
            layerToDraw.ClearSelectedObjects();
            importedObjects = [];
        }

        public override bool CanDraw()
        {
            return layerToDraw.Objects.Any() || importedObjects.Count > 0;
        }

        public void ImportObjects(List<IDrawObject> objects)
        {
            if (objects is not { Count: > 0 })
            {
                return;
            }

            importedObjects = objects;
            layerToDraw.IsDirty = true;
        }

        internal void DrawPreview(CanvasRenderTarget target, Matrix viewTransform, float opacity)
        {
            if (layerToDraw.IsDirty)
            {
                UpdatePaths();
            }

            float strokeWidth = target.StrokeWidth;
            if (paths.GetBounds(strokeWidth) is not Rect bounds)
            {
                return;
            }

            DisplayColors colors = target.DisplayBrush.DisplayColor;
            target.DrawAvaloniaLayer(bounds, context => DrawPaths(context, colors, strokeWidth),
                EdgeMode.Antialias, viewTransform, opacity);
            layerToDraw.IsSelectionDirty = false;
        }

        private void DrawPaths(DrawingContext context, DisplayColors colors, double strokeWidth)
        {
            paths.Draw(context, strokeWidth, colors.GetBrush(colors.SelectedObjectColor),
                colors.GetBrush(colors.MarkingColor), colors.GetBrush(colors.OpenShapeColor));
        }

        private void UpdatePaths()
        {
            paths.Clear();
            foreach (IDrawObject item in layerToDraw.Objects.Concat(importedObjects))
            {
                GeometryGroup? group = paths.GetGroup(item.OperationMode.Mode);
                if (group == null)
                {
                    continue;
                }

                try
                {
                    if (CanvasContour.CreateGeometry(item) is { } geometry)
                    {
                        group.Children.Add(geometry);
                    }

                    item.ShapeParam.SetDirty(isDirty: false);
                }
                catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                {
                    ExceptionHelper.LogError(exception);
                }
            }
            layerToDraw.IsDirty = false;
        }
    }
}
