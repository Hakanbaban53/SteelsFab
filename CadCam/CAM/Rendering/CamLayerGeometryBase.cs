using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Rendering
{
    internal abstract class CamLayerGeometryBase(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer) : LayerGeometryBase(target, canvas, layer)
    {
        private readonly Dictionary<IDrawObject, CamGeometry> geometries = [];

        public bool StopGeometryEditing { get; set; }

        public new virtual void UpdateGeometry()
        {
            StopGeometryEditing = false;
        }

        protected void CacheGeometry(CAMShapeTool shape)
        {
            ArgumentNullException.ThrowIfNull(shape);

            lock (insertRemoveLock)
            {
                if (!geometries.ContainsKey(shape) || shape.ShapeParam.IsDirty)
                {
                    CamGeometry geometry = new(shape);
                    geometry.CreateCamGeometry();
                    if (DrawingCanvas is CamCanvas canvas)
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
                return [.. geometries.Values];
            }
        }

        protected void RemoveGeometry(IDrawObject? shape)
        {
            if (shape != null)
            {
                lock (insertRemoveLock)
                {
                    _ = geometries.Remove(shape);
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
