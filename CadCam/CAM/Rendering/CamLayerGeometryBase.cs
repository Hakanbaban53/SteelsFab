using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam
{
    public abstract class CamLayerGeometryBase : LayerGeometryBase
    {
        private readonly Dictionary<IDrawObject, CamGeometry> geometries = new();

        public bool StopGeometryEditing { get; set; }

        protected CamLayerGeometryBase(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer) : base(target, canvas, layer)
        {
        }

        public new virtual void UpdateGeometry() => StopGeometryEditing = false;

        protected void CacheGeometry(CAMShapeTool shape)
        {
            lock (insertRemoveLock)
            {
                if (!geometries.ContainsKey(shape) || shape.ShapeParam.IsDirty)
                {
                    CamGeometry geometry = new(shape);
                    geometry.CreateCamGeometry();
                    if (drawingCanvas is CamCanvas canvas)
                    {
                        geometry.SetBevelGeometry(canvas.ToolPath);
                    }

                    geometries[shape] = geometry;
                }
            }
        }

        protected CamGeometry[] GetGeometrySnapshot()
        {
            lock (insertRemoveLock)
            {
                return geometries.Values.ToArray();
            }
        }

        protected void RemoveGeometry(IDrawObject shape)
        {
            if (shape != null)
            {
                lock (insertRemoveLock)
                {
                    geometries.Remove(shape);
                }
            }
        }

        protected void ClearGeometry()
        {
            lock (insertRemoveLock)
            {
                geometries.Clear();
            }
        }
    }
}
