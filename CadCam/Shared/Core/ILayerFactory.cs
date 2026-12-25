
using SteelsFab.CadCam.Shared.Rendering;

namespace SteelsFab.CadCam.Shared.Core
{
    internal interface ILayerFactory
    {
        LayerGeometryBase CreateLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer);
    }
}
