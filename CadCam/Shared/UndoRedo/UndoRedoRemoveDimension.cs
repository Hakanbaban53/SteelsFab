using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRemoveDimension : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _dimensionObjects;

        [ProtoMember(2, AsReference = true)]
        private readonly ICanvasLayer _canvasLayer;

        public UndoRedoRemoveDimension(ICanvasLayer icanvasLayer0, IReadOnlyList<IDrawObject> list0)
        {
            _canvasLayer = icanvasLayer0;
            _dimensionObjects = [.. list0];
        }

        public UndoRedoRemoveDimension(ICanvasLayer icanvasLayer0, IDrawObject idrawObject0)
        {
            _canvasLayer = icanvasLayer0;
            _dimensionObjects = [.. new List<IDrawObject> { idrawObject0 }];
        }

        private bool Method0(IModel imodel_0)
        {
            if (_dimensionObjects.IsNullOrEmpty())
            {
                return false;
            }
            _dimensionObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.IsSelected = false;
            });
            imodel_0.AddObjects(_canvasLayer, _dimensionObjects);
            return true;
        }

        private bool Method_1(IModel imodel_0)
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
            ArgumentNullException.ThrowIfNull(canvas);
            return Method0(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method_1(canvas.DataModel);
        }

    }
}
