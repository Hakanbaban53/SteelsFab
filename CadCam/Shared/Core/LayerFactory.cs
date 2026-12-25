
using SteelsFab.CadCam.CAD.Core;
using SteelsFab.CadCam.CAM.Rendering;
using SteelsFab.CadCam.Shared.Rendering;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class LayerFactory
    {
        public static LayerGeometryBase CreateLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer)
        {
            System.ArgumentNullException.ThrowIfNull(canvas);
            ILayerFactory factory = canvas.Type == CommonEnums.CanvasType.CAM ? new CamLayerFactory() : new CadLayerFactory();
            return factory.CreateLayerGeometry(target, canvas, layer);
        }
    }
}
