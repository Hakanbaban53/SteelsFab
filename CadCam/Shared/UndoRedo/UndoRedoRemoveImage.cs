using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoRemoveImage : IUndoRedoBase
    {
        private readonly List<IDrawObject> _ImageTools;

        private readonly ICanvasLayer _CanvasLayer;

        public UndoRedoRemoveImage(ICanvasLayer canvasLayer, IReadOnlyList<IDrawObject> drawObjects)
        {
            _CanvasLayer = canvasLayer;
            _ImageTools = [.. drawObjects];
        }

        public UndoRedoRemoveImage(ICanvasLayer canvasLayer, IDrawObject drawObject)
        {
            _CanvasLayer = canvasLayer;
            _ImageTools = [.. new List<IDrawObject> { drawObject }];
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return AddObjects(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return RemoveObjects(canvas.DataModel);
        }

        private bool AddObjects(IModel model)
        {
            if (_ImageTools.IsNullOrEmpty())
            {
                return false;
            }
            _ImageTools.ForEach(drawObject =>
            {
                drawObject.IsSelected = false;
            });
            model.AddObjects(_CanvasLayer, _ImageTools);
            return true;
        }

        private bool RemoveObjects(IModel model)
        {
            if (_ImageTools.IsNullOrEmpty())
            {
                return false;
            }
            model.DeleteObjects(_CanvasLayer, _ImageTools);
            return true;
        }

    }
}
