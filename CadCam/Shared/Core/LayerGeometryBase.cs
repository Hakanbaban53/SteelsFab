using Avalonia.Media;
using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam
{
    public abstract class LayerGeometryBase
    {
        protected object insertRemoveLock = new();

        protected readonly CanvasRenderTarget renderTarget;
        protected readonly ICanvas drawingCanvas;

        protected ICanvasLayer layerToDraw;

        protected bool LayerGeometryUpdateRequired = true;

        public LayerGeometryBase(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer)
        {
            layerToDraw = layer;
            renderTarget = target;
            drawingCanvas = canvas;
        }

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
