using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoRemoveDimension : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _dimensionObjects;

        [ProtoMember(2, AsReference = true)]
        private readonly ICanvasLayer _canvasLayer;

        public UndoRedoRemoveDimension(ICanvasLayer icanvasLayer_0, List<IDrawObject> list_0)
        {
            _canvasLayer = icanvasLayer_0;
            _dimensionObjects = new List<IDrawObject>();
            _dimensionObjects.AddRange(list_0);
        }

        public UndoRedoRemoveDimension(ICanvasLayer icanvasLayer_0, IDrawObject idrawObject_0)
        {
            _canvasLayer = icanvasLayer_0;
            _dimensionObjects = new List<IDrawObject>();
            _dimensionObjects.AddRange(new List<IDrawObject> { idrawObject_0 });
        }

        private bool method_0(IModel imodel_0)
        {
            if (_dimensionObjects.IsNullOrEmpty())
            {
                return false;
            }
            _dimensionObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.IsSelected = false;
            });
            imodel_0.AddObjects(_canvasLayer, _dimensionObjects);
            return true;
        }

        private bool method_1(IModel imodel_0)
        {
            if (_dimensionObjects.IsNullOrEmpty())
            {
                return false;
            }
            imodel_0.DeleteObjects(_canvasLayer, _dimensionObjects);
            return true;
        }

        public bool DoUndo(ICanvas canvas)
        {
            if (method_0(canvas.DataModel))
            {
                return true;
            }
            return false;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (method_1(canvas.DataModel))
            {
                return true;
            }
            return false;
        }

    }
}
