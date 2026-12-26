using SteelsFab.CadCam.Shared.Core;
using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoAddDimension(ICanvasLayer canvasLayer, IEnumerable<IDrawObject> items) : IUndoRedoBase
    {
        // Empty lists are not stored, and loading skips the field initializers.
        [OnDeserialized]
        private void RestoreEmptyLists(StreamingContext context)
        {
            _dimensionObjects ??= [];
        }

        [ProtoMember(1, AsReference = true)]
        private List<IDrawObject> _dimensionObjects = [];

        [ProtoMember(2, AsReference = true)]
        private readonly List<string> _dimensionObjectsIds = [.. items.Select(drawObject => drawObject.Id)];

        [ProtoMember(3, AsReference = true)]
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
