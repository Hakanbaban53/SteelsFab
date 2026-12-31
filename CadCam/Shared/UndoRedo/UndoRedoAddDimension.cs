using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoAddDimension(ICanvasLayer canvasLayer, IEnumerable<IDrawObject> items) : IUndoRedoBase
    {
        // Empty lists are not stored, and loading skips the field initializers.
        internal void RestoreEmptyLists()
        {
            _dimensionObjects ??= [];
        }

        private List<IDrawObject> _dimensionObjects = [];

        private readonly List<string> _dimensionObjectsIds = [.. items.Select(drawObject => drawObject.Id)];

        private readonly ICanvasLayer _canvasLayer = canvasLayer;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return RemoveObjects(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (AddObjects(canvas.DataModel))
            {
                _dimensionObjects.Clear();
                return true;
            }
            return false;
        }

        private bool RemoveObjects(IModel model)
        {
            if (!_dimensionObjectsIds.IsNullOrEmpty())
            {
                _dimensionObjects.Clear();
                _dimensionObjectsIds.ForEach(objectId =>
                {
                    IDrawObject? drawObject = _canvasLayer.Objects.FirstOrDefault(otherDrawObject => otherDrawObject.Id.Equals(objectId, StringComparison.Ordinal));
                    if (drawObject != null)
                    {
                        _dimensionObjects.Add(drawObject);
                    }
                });
                if (_dimensionObjects.Count > 0)
                {
                    model.DeleteObjects(_canvasLayer, _dimensionObjects);
                }
            }
            return true;
        }

        private bool AddObjects(IModel model)
        {
            if (!_dimensionObjects.IsNullOrEmpty())
            {
                _dimensionObjects.ForEach(drawObject =>
                {
                    drawObject.IsSelected = false;
                });
                model.AddObjects(_canvasLayer, _dimensionObjects);
            }
            return true;
        }

    }
}
