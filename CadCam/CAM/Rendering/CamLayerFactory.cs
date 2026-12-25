
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;

namespace SteelsFab.CadCam.CAM.Rendering
{
    internal class CamLayerFactory : ILayerFactory
    {
        public LayerGeometryBase CreateLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer)
        {
            System.ArgumentNullException.ThrowIfNull(layer);
            return layer.Type switch
            {
                CommonEnums.CanvasLayers.BackgroundLayer or CommonEnums.CanvasLayers.ActiveLayer
                    or CommonEnums.CanvasLayers.InActiveLayer or CommonEnums.CanvasLayers.CrossHairLinesLayer
                    or CommonEnums.CanvasLayers.ImageLayer => new CamLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.InformerLayer => new InformerCamLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.SnapPointLayer => new TemporaryTrackingPointLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.DimensionLayer => new DimensionLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.TemporaryLayer => new TempCamLayerGeometry(target, canvas, layer),
                _ => new CamLayerGeometry(target, canvas, layer),
            };
        }
    }
}
