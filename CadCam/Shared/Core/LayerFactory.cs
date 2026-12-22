using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam
{
    public static class LayerFactory
    {
        public static LayerGeometryBase CreateLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer)
        {
            System.ArgumentNullException.ThrowIfNull(canvas);
            ILayerFactory factory = canvas.Type == CommonEnums.CanvasType.CAM ? new CamLayerFactory() : new CadLayerFactory();
            return factory.CreateLayerGeometry(target, canvas, layer);
        }
    }
}
