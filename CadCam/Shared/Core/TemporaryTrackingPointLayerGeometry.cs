using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam
{
    public class TemporaryTrackingPointLayerGeometry : LayerGeometryBase
    {
        public TemporaryTrackingPointLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer icanvasLayer_0)
            : base(target, canvas, icanvasLayer_0)
        {
        }

        public override void Draw()
        {
            foreach (IDrawObject @object in layerToDraw.Objects)
            {
                @object.DrawDx(renderTarget, drawingCanvas);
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
