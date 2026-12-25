using SteelsFab.CadCam.Shared.Core;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Canvases
{
    internal static class CanvasLayerState
    {
        public static bool NeedsRedraw(IModel? model)
        {
            return model != null
                && (IsDirty(model.ImageLayer) || IsDirty(model.DimensionLayer) || IsDirty(model.BackgroundLayer)
                    || model.CanvasLayers.Any(layer => layer.IsDirty || layer.IsSelectionDirty));
        }

        private static bool IsDirty(ICanvasLayer? layer)
        {
            return layer != null && (layer.IsDirty || layer.IsSelectionDirty);
        }
    }
}
