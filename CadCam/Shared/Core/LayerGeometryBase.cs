using SteelsFab.CadCam.Shared.Rendering;
using Avalonia.Media;

namespace SteelsFab.CadCam.Shared.Core
{
    internal abstract class LayerGeometryBase(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer)
    {
        protected object insertRemoveLock = new();

        protected CanvasRenderTarget RenderTarget { get; } = target;
        protected ICanvas DrawingCanvas { get; } = canvas;

        protected ICanvasLayer layerToDraw = layer;

        protected bool LayerGeometryUpdateRequired { get; set; } = true;

        public abstract void Draw();

        internal abstract void DrawOnBitmap(DrawingContext context, DisplayColors colors, float strokeWidth);

        public abstract void DeleteDrawObject(IDrawObject objectToDelete, bool createOrUpdateGeometry = true);

        public abstract void Clear();

        public virtual void CreateOrUpdateGeometry()
        {
        }

        public virtual bool CanDraw()
        {
            return true;
        }

        public virtual void DrawGuideObjects()
        {
            foreach (IDrawObject guideObject in layerToDraw.GuideObjects)
            {
                guideObject.DrawDx(RenderTarget, DrawingCanvas);
            }
        }

        public virtual void ForceUpdateGeometry()
        {
        }

        public void SetLayerGeometryUpdateRequired(bool layerGeometryUpdateRequired)
        {
            LayerGeometryUpdateRequired = layerGeometryUpdateRequired;
        }

        public void UpdateGeometry()
        {
            if (LayerGeometryUpdateRequired)
            {
                CreateOrUpdateGeometry();
            }
        }
    }
}
