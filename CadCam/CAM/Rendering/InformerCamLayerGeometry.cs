using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Rendering;
using Avalonia.Media;

namespace SteelsCAM.CadCam
{
    public class InformerCamLayerGeometry : CamLayerGeometryBase
    {
        public InformerCamLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer icanvasLayer_0)
            : base(target, canvas, icanvasLayer_0)
        {
        }

        public override void Draw()
        {
            CanvasRenderTarget renderTargetD2D = renderTarget;
            float strokeWidth = renderTarget.StrokeWidth;
            method_4(renderTargetD2D, strokeWidth);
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

        private void method_2(ICanvasLayer icanvasLayer_0)
        {
            icanvasLayer_0.IsDirty = false;
            if (!icanvasLayer_0.Objects.IsNullOrEmpty())
            {
                method_3(icanvasLayer_0);
            }
        }

        private void method_3(ICanvasLayer icanvasLayer_0)
        {
            foreach (CAMShapeTool shape in icanvasLayer_0.Objects.Cast<CAMShapeTool>())
            {
                CacheGeometry(shape);
            }
        }

        private void method_4(CanvasRenderTarget renderTargetD2D_0, float float_0)
        {
            if (layerToDraw.IsDirty)
            {
                method_2(layerToDraw);
            }
            DisplayColors colors = renderTargetD2D_0.DisplayBrush.DisplayColor;
            CamGeometry.DrawLayer(renderTargetD2D_0, GetParts(), float_0,
                (context, shapes) => DrawParts(context, colors, float_0, shapes));
            layerToDraw.IsSelectionDirty = false;
            DrawGuideObjects();
        }

        private IEnumerable<CamGeometry> GetParts() =>
            GetGeometrySnapshot().Where(shape => shape.CamShape is not UsedPortionTool || shape.CloseShape == null);

        private void DrawParts(DrawingContext context, DisplayColors colors, float strokeWidth, IEnumerable<CamGeometry> shapes)
        {
            Dictionary<string, IBrush> palette = new();
            foreach (CamGeometry shape in shapes)
            {
                CAMShapeTool part = shape.CamShape;
                IBrush fill = part.IsShadowShape || shape.CloseShape == null ? null : CamGeometry.PartBrush(palette,
                    part.IsSelected ? drawingCanvas.ConfigurationSettings.SelectedObjectColor.ToString() : part.DrawingFillColor);
                shape.DrawOutline(context, colors, strokeWidth, fill);
            }
        }
    }
}
