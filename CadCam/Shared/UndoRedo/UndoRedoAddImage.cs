using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoAddImage(ICanvasLayer icanvasLayer0, IEnumerable<IDrawObject> ienumerable0) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<string> _ImageToolIds = [.. ienumerable0.Select(idrawObject_0 => idrawObject_0.Id)];

        [ProtoMember(2, AsReference = true)]
        private readonly List<IDrawObject> _ImageTools = [];

        [ProtoMember(3, AsReference = true)]
        private readonly ICanvasLayer _CanvasLayer = icanvasLayer0;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return method_1(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (method_2(canvas.DataModel))
            {
                _ImageTools.Clear();
                return true;
            }
            return false;
        }

        private bool method_1(IModel imodel_0)
        {
            if (!_ImageToolIds.IsNullOrEmpty())
            {
                _ImageTools.Clear();
                _ImageToolIds.ForEach(string_0 =>
                {
                    IDrawObject? drawObject = _CanvasLayer.Objects.FirstOrDefault(idrawObject_0 => idrawObject_0.Id.Equals(string_0, StringComparison.Ordinal));
                    if (drawObject != null)
                    {
                        _ImageTools.Add(drawObject);
                    }
                });
                if (_ImageTools.Count > 0)
                {
                    imodel_0.DeleteObjects(_CanvasLayer, _ImageTools);
                }
            }
            return true;
        }

        private bool method_2(IModel imodel_0)
        {
            if (!_ImageTools.IsNullOrEmpty())
            {
                _ImageTools.ForEach(idrawObject_0 =>
                {
                    idrawObject_0.IsSelected = false;
                });
                imodel_0.AddObjects(_CanvasLayer, _ImageTools);
            }
            return true;
        }

    }
}
