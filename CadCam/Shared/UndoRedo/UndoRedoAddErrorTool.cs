using SteelsCAM.CadCam.Shared.Core;
using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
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
        private readonly List<string> _ErrorToolIds = [.. ienumerable0.Select(idrawObject_0 => idrawObject_0.Id)];

        [ProtoMember(2, AsReference = true)]
        private List<IDrawObject> _ErrorTools = [];

        [ProtoMember(3, AsReference = true)]
        private readonly ICanvasLayer _CanvasLayer = icanvasLayer0;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method_1(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (Method2(canvas.DataModel))
            {
                _ErrorTools.Clear();
                return true;
            }
            return false;
        }

        private bool Method_1(IModel imodel_0)
        {
            if (!_ErrorToolIds.IsNullOrEmpty())
            {
                _ErrorTools.Clear();
                _ErrorToolIds.ForEach(string_0 =>
                {
                    IDrawObject? drawObject = _CanvasLayer.Objects.FirstOrDefault(idrawObject_0 => idrawObject_0.Id.Equals(string_0, StringComparison.Ordinal));
                    if (drawObject != null)
                    {
                        _ErrorTools.Add(drawObject);
                    }
                });
                if (_ErrorTools.Count > 0)
                {
                    imodel_0.DeleteObjects(_CanvasLayer, _ErrorTools);
                }
            }
            return true;
        }

        private bool Method2(IModel imodel_0)
        {
            if (!_ErrorTools.IsNullOrEmpty())
            {
                _ErrorTools.ForEach(idrawObject_0 =>
                {
                    idrawObject_0.IsSelected = false;
                });
                imodel_0.AddObjects(_CanvasLayer, _ErrorTools);
            }
            return true;
        }

    }
}
