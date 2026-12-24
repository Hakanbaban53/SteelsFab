
using SteelsCAM.CadCam.Shared.Rendering;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal interface ILayerFactory
    {
        LayerGeometryBase CreateLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer);
    }
}
