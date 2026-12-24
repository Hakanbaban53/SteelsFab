
using SteelsCAM.CadCam.Shared.Rendering;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class TemporaryTrackingPointLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer icanvasLayer0) : LayerGeometryBase(target, canvas, icanvasLayer0)
    {
        public override void Draw()
        {
            foreach (IDrawObject @object in layerToDraw.Objects)
            {
                @object.DrawDx(RenderTarget, DrawingCanvas);
            }
        }

        internal override void DrawOnBitmap(Avalonia.Media.DrawingContext context, DisplayColors colors, float strokeWidth)
        {
        }

        public override void DeleteDrawObject(IDrawObject objectToDelete, bool createOrUpdateGeometry = true)
        {
        }

        public override void Clear()
        {
        }
    }
}
