using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam
{
    public interface ILayerFactory
    {
        LayerGeometryBase CreateLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer);
    }
}
