using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoRemoveImage : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _ImageTools;

        [ProtoMember(2, AsReference = true)]
        private readonly ICanvasLayer _CanvasLayer;

        public UndoRedoRemoveImage(ICanvasLayer icanvasLayer_0, List<IDrawObject> list_0)
        {
            _CanvasLayer = icanvasLayer_0;
            _ImageTools = new List<IDrawObject>();
            _ImageTools.AddRange(list_0);
        }

        public UndoRedoRemoveImage(ICanvasLayer icanvasLayer_0, IDrawObject idrawObject_0)
        {
            _CanvasLayer = icanvasLayer_0;
            _ImageTools = new List<IDrawObject>();
            _ImageTools.AddRange(new List<IDrawObject> { idrawObject_0 });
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

        private bool method_0(IModel imodel_0)
        {
            if (_ImageTools.IsNullOrEmpty())
            {
                return false;
            }
            _ImageTools.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.IsSelected = false;
            });
            imodel_0.AddObjects(_CanvasLayer, _ImageTools);
            return true;
        }

        private bool method_1(IModel imodel_0)
        {
            if (_ImageTools.IsNullOrEmpty())
            {
                return false;
            }
            imodel_0.DeleteObjects(_CanvasLayer, _ImageTools);
            return true;
        }

    }
}
