using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Media;

namespace SteelsFab.CadCam.CAM.Rendering
{
    internal class InformerCamLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer otherCanvasLayer) : CamLayerGeometryBase(target, canvas, otherCanvasLayer)
    {
        public override void Draw()
        {
            CanvasRenderTarget renderTargetD2D = RenderTarget;
            float strokeWidth = RenderTarget.StrokeWidth;
            RenderLayer(renderTargetD2D, strokeWidth);
        }

        internal override void DrawOnBitmap(DrawingContext context, DisplayColors colors, float strokeWidth)
        {
            using DrawingContext.PushedState options = context.PushRenderOptions(new RenderOptions { EdgeMode = EdgeMode.Antialias });
            DrawParts(context, colors, strokeWidth, GetParts());
        }

        public override void DeleteDrawObject(IDrawObject objectToDelete, bool createOrUpdateGeometry = true)
        {
            RemoveGeometry(objectToDelete);
        }

        public override void Clear()
        {
            ClearGeometry();
            layerToDraw.ClearSelectedObjects();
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
            foreach (CAMShapeTool shape in canvasLayer.Objects.Cast<CAMShapeTool>())
            {
                CacheGeometry(shape);
            }
        }

        private void RenderLayer(CanvasRenderTarget canvasRenderTarget, float strokeWidth)
        {
            if (layerToDraw.IsDirty)
            {
                RebuildLayer(layerToDraw);
            }
            DisplayColors colors = canvasRenderTarget.DisplayBrush.DisplayColor;
            CamGeometry.DrawLayer(canvasRenderTarget, GetParts(), strokeWidth,
                (context, shapes) => DrawParts(context, colors, strokeWidth, shapes));
            layerToDraw.IsSelectionDirty = false;
            DrawGuideObjects();
        }

        private IEnumerable<CamGeometry> GetParts()
        {
            return GetGeometrySnapshot().Where(shape => shape.CamShape is not UsedPortionTool || shape.CloseShape == null);
        }

        private void DrawParts(DrawingContext context, DisplayColors colors, float strokeWidth, IEnumerable<CamGeometry> shapes)
        {
            Dictionary<string, IBrush> palette = [];
            foreach (CamGeometry shape in shapes)
            {
                CAMShapeTool part = shape.CamShape;
                IBrush? fill = part.IsShadowShape || shape.CloseShape == null ? null : CamGeometry.PartBrush(palette,
                    part.IsSelected ? DrawingCanvas.ConfigurationSettings.SelectedObjectColor.ToString() : part.DrawingFillColor);
                shape.DrawOutline(context, colors, strokeWidth, fill);
            }
        }
    }
}
