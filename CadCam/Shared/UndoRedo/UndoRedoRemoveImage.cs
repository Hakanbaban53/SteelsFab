using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRemoveImage : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _ImageTools;

        [ProtoMember(2, AsReference = true)]
        private readonly ICanvasLayer _CanvasLayer;

        public UndoRedoRemoveImage(ICanvasLayer icanvasLayer0, IReadOnlyList<IDrawObject> drawObjects)
        {
            _CanvasLayer = icanvasLayer0;
            _ImageTools = [.. drawObjects];
        }

        public UndoRedoRemoveImage(ICanvasLayer icanvasLayer0, IDrawObject idrawObject0)
        {
            _CanvasLayer = icanvasLayer0;
            _ImageTools = [.. new List<IDrawObject> { idrawObject0 }];
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return AddObjects(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return RemoveObjects(canvas.DataModel);
        }

        private bool AddObjects(IModel model)
        {
            if (_ImageTools.IsNullOrEmpty())
            {
                return false;
            }
            _ImageTools.ForEach(drawObject =>
            {
                drawObject.IsSelected = false;
            });
            model.AddObjects(_CanvasLayer, _ImageTools);
            return true;
        }

        private bool RemoveObjects(IModel model)
        {
            if (_ImageTools.IsNullOrEmpty())
            {
                return false;
            }
            model.DeleteObjects(_CanvasLayer, _ImageTools);
            return true;
        }

    }
}
