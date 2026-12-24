using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRemoveImage : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _ImageTools;

        [ProtoMember(2, AsReference = true)]
        private readonly ICanvasLayer _CanvasLayer;

        public UndoRedoRemoveImage(ICanvasLayer icanvasLayer0, IReadOnlyList<IDrawObject> list0)
        {
            _CanvasLayer = icanvasLayer0;
            _ImageTools = [.. list0];
        }

        public UndoRedoRemoveImage(ICanvasLayer icanvasLayer0, IDrawObject idrawObject0)
        {
            _CanvasLayer = icanvasLayer0;
            _ImageTools = [.. new List<IDrawObject> { idrawObject0 }];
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

        private bool Method0(IModel imodel_0)
        {
            if (_ImageTools.IsNullOrEmpty())
            {
                return false;
            }
            _ImageTools.ForEach(idrawObject_0 =>
            {
                idrawObject_0.IsSelected = false;
            });
            imodel_0.AddObjects(_CanvasLayer, _ImageTools);
            return true;
        }

        private bool Method_1(IModel imodel_0)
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
