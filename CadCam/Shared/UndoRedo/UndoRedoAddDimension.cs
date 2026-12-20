using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoAddDimension(ICanvasLayer icanvasLayer_0, IEnumerable<IDrawObject> ienumerable_0) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private List<IDrawObject> _dimensionObjects = [];

        [ProtoMember(2, AsReference = true)]
        private readonly List<string> _dimensionObjectsIds = [.. ienumerable_0.Select(idrawObject_0 => idrawObject_0.Id)];

        [ProtoMember(3, AsReference = true)]
        private readonly ICanvasLayer _canvasLayer = icanvasLayer_0;

        public bool DoUndo(ICanvas canvas)
        {
            return method_1(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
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
                    IDrawObject drawObject = _canvasLayer.Objects.FirstOrDefault(idrawObject_0 => idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCulture));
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
