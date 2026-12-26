using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRemoveErrorTool : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _ErrorTools;

        [ProtoMember(2, AsReference = true)]
        private readonly ICanvasLayer _CanvasLayer;

        public UndoRedoRemoveErrorTool(ICanvasLayer canvasLayer, IReadOnlyList<IDrawObject> drawObjects)
        {
            _CanvasLayer = canvasLayer;
            _ErrorTools = [.. drawObjects];
        }

        public UndoRedoRemoveErrorTool(ICanvasLayer canvasLayer, IDrawObject drawObject)
        {
            _CanvasLayer = canvasLayer;
            _ErrorTools = [.. new List<IDrawObject> { drawObject }];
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
            if (_ErrorTools.IsNullOrEmpty())
            {
                return false;
            }
            _ErrorTools.ForEach(drawObject =>
            {
                drawObject.IsSelected = false;
            });
            model.AddObjects(_CanvasLayer, _ErrorTools);
            return true;
        }

        private bool RemoveObjects(IModel model)
        {
            if (_ErrorTools.IsNullOrEmpty())
            {
                return false;
            }
            model.DeleteObjects(_CanvasLayer, _ErrorTools);
            return true;
        }

    }
}
