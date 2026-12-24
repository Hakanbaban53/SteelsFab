
using SteelsCAM.CadCam.CAD.Core;
using SteelsCAM.CadCam.CAM.Rendering;
using SteelsCAM.CadCam.Shared.Rendering;

namespace SteelsCAM.CadCam.Shared.Core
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
