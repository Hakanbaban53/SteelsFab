using SteelsFab.CadCam.Shared.Core;
using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoAddErrorTool(ICanvasLayer icanvasLayer0, IEnumerable<IDrawObject> ienumerable0) : IUndoRedoBase
    {
        // Empty lists are not stored, and loading skips the field initializers.
        [OnDeserialized]
        private void RestoreEmptyLists(StreamingContext context)
        {
            _ErrorTools ??= [];
        }

        [ProtoMember(1, AsReference = true)]
        private readonly List<string> _ErrorToolIds = [.. ienumerable0.Select(drawObject => drawObject.Id)];

        [ProtoMember(2, AsReference = true)]
        private List<IDrawObject> _ErrorTools = [];

        [ProtoMember(3, AsReference = true)]
        private readonly ICanvasLayer _CanvasLayer = icanvasLayer0;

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
                    IDrawObject? drawObject = _CanvasLayer.Objects.FirstOrDefault(drawObject2 => drawObject2.Id.Equals(objectId, StringComparison.Ordinal));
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
