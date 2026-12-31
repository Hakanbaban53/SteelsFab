using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoAddErrorTool(ICanvasLayer canvasLayer, IEnumerable<IDrawObject> items) : IUndoRedoBase
    {
        // Empty lists are not stored, and loading skips the field initializers.
        internal void RestoreEmptyLists()
        {
            _ErrorTools ??= [];
        }

        private readonly List<string> _ErrorToolIds = [.. items.Select(drawObject => drawObject.Id)];

        private List<IDrawObject> _ErrorTools = [];

        private readonly ICanvasLayer _CanvasLayer = canvasLayer;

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
                _ErrorTools.Clear();
                return true;
            }
            return false;
        }

        private bool RemoveObjects(IModel model)
        {
            if (!_ErrorToolIds.IsNullOrEmpty())
            {
                _ErrorTools.Clear();
                _ErrorToolIds.ForEach(objectId =>
                {
                    IDrawObject? drawObject = _CanvasLayer.Objects.FirstOrDefault(otherDrawObject => otherDrawObject.Id.Equals(objectId, StringComparison.Ordinal));
                    if (drawObject != null)
                    {
                        _ErrorTools.Add(drawObject);
                    }
                });
                if (_ErrorTools.Count > 0)
                {
                    model.DeleteObjects(_CanvasLayer, _ErrorTools);
                }
            }
            return true;
        }

        private bool AddObjects(IModel model)
        {
            if (!_ErrorTools.IsNullOrEmpty())
            {
                _ErrorTools.ForEach(drawObject =>
                {
                    drawObject.IsSelected = false;
                });
                model.AddObjects(_CanvasLayer, _ErrorTools);
            }
            return true;
        }

    }
}
