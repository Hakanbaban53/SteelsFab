using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoAddDimension(ICanvasLayer icanvasLayer0, IEnumerable<IDrawObject> ienumerable0) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _dimensionObjects = [];

        [ProtoMember(2, AsReference = true)]
        private readonly List<string> _dimensionObjectsIds = [.. ienumerable0.Select(idrawObject_0 => idrawObject_0.Id)];

        [ProtoMember(3, AsReference = true)]
        private readonly ICanvasLayer _canvasLayer = icanvasLayer0;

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
                _dimensionObjects.Clear();
                return true;
            }
            return false;
        }

        private bool method_1(IModel imodel_0)
        {
            if (!_dimensionObjectsIds.IsNullOrEmpty())
            {
                _dimensionObjects.Clear();
                _dimensionObjectsIds.ForEach(string_0 =>
                {
                    IDrawObject? drawObject = _canvasLayer.Objects.FirstOrDefault(idrawObject_0 => idrawObject_0.Id.Equals(string_0, StringComparison.Ordinal));
                    if (drawObject != null)
                    {
                        _dimensionObjects.Add(drawObject);
                    }
                });
                if (_dimensionObjects.Count > 0)
                {
                    imodel_0.DeleteObjects(_canvasLayer, _dimensionObjects);
                }
            }
            return true;
        }

        private bool method_2(IModel imodel_0)
        {
            if (!_dimensionObjects.IsNullOrEmpty())
            {
                _dimensionObjects.ForEach(idrawObject_0 =>
                {
                    idrawObject_0.IsSelected = false;
                });
                imodel_0.AddObjects(_canvasLayer, _dimensionObjects);
            }
            return true;
        }

    }
}
