using Avalonia.Media;
using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam
{
    public abstract class LayerGeometryBase(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer)
    {
        protected object insertRemoveLock = new();

        protected readonly CanvasRenderTarget renderTarget = target;
        protected readonly ICanvas drawingCanvas = canvas;

        protected ICanvasLayer layerToDraw = layer;

        protected bool LayerGeometryUpdateRequired = true;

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
                guideObject.DrawDx(renderTarget, drawingCanvas);
            }
        }

        public virtual void ForceUpdateGeometry()
        {
        }

        public void SetLayerGeometryUpdateRequired(bool bool_0)
        {
            LayerGeometryUpdateRequired = bool_0;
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
