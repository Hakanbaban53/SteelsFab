using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Rendering;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Media;

namespace SteelsCAM.CadCam.CAM.Rendering
{
    internal class InformerCamLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer icanvasLayer0) : CamLayerGeometryBase(target, canvas, icanvasLayer0)
    {
        public override void Draw()
        {
            CanvasRenderTarget renderTargetD2D = RenderTarget;
            float strokeWidth = RenderTarget.StrokeWidth;
            Method4(renderTargetD2D, strokeWidth);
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

        private void Method2(ICanvasLayer icanvasLayer_0)
        {
            icanvasLayer_0.IsDirty = false;
            if (!icanvasLayer_0.Objects.IsNullOrEmpty())
            {
                Method3(icanvasLayer_0);
            }
        }

        private void Method3(ICanvasLayer icanvasLayer_0)
        {
            foreach (CAMShapeTool shape in icanvasLayer_0.Objects.Cast<CAMShapeTool>())
            {
                CacheGeometry(shape);
            }
        }

        private void Method4(CanvasRenderTarget renderTargetD2D_0, float float_0)
        {
            if (layerToDraw.IsDirty)
            {
                Method2(layerToDraw);
            }
            DisplayColors colors = renderTargetD2D_0.DisplayBrush.DisplayColor;
            CamGeometry.DrawLayer(renderTargetD2D_0, GetParts(), float_0,
                (context, shapes) => DrawParts(context, colors, float_0, shapes));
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
