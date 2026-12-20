using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam
{
    public class CamLayerFactory : ILayerFactory
    {
        public LayerGeometryBase CreateLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer)
        {
            return layer.Type switch
            {
                CommonEnums.CanvasLayers.BackgroundLayer => new CamLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.InformerLayer => new InformerCamLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.SnapPointLayer => new TemporaryTrackingPointLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.DimensionLayer => new DimensionLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.TemporaryLayer => new TempCamLayerGeometry(target, canvas, layer),
                _ => new CamLayerGeometry(target, canvas, layer),
            };
        }
    }
}
