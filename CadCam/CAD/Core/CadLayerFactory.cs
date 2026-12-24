
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Rendering;

namespace SteelsCAM.CadCam.CAD.Core
{
    internal class CadLayerFactory : ILayerFactory
    {
        public LayerGeometryBase CreateLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer)
        {
            System.ArgumentNullException.ThrowIfNull(layer);
            return layer.Type switch
            {
                CommonEnums.CanvasLayers.SnapPointLayer => new TemporaryTrackingPointLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.DimensionLayer => new DimensionLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.TemporaryLayer => new TemporaryLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.BackgroundLayer => new BackgroundLayerGeometry(target, canvas, layer),
                CommonEnums.CanvasLayers.ActiveLayer or CommonEnums.CanvasLayers.InformerLayer
                    or CommonEnums.CanvasLayers.InActiveLayer or CommonEnums.CanvasLayers.CrossHairLinesLayer
                    or CommonEnums.CanvasLayers.ImageLayer => new LayerGeometry(target, canvas, layer),
                _ => new LayerGeometry(target, canvas, layer),
            };
        }
    }
}
