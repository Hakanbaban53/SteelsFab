using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam
{
    public class CadLayerFactory : ILayerFactory
    {
        public LayerGeometryBase CreateLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer)
        {
            return layer.Type switch
            {
                CommonEnums.CanvasLayers.SnapPointLayer => new TemporaryTrackingPointLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.DimensionLayer => new DimensionLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.TemporaryLayer => new TemporaryLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.BackgroundLayer => new BackgroundLayerGeometry(target, canvas, layer),
                _ => new LayerGeometry(target, canvas, layer),
            };
        }
    }
}
