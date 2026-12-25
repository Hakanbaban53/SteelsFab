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

        public UndoRedoRemoveErrorTool(ICanvasLayer icanvasLayer0, IReadOnlyList<IDrawObject> list0)
        {
            _CanvasLayer = icanvasLayer0;
            _ErrorTools = [.. list0];
        }

        public UndoRedoRemoveErrorTool(ICanvasLayer icanvasLayer0, IDrawObject idrawObject0)
        {
            _CanvasLayer = icanvasLayer0;
            _ErrorTools = [.. new List<IDrawObject> { idrawObject0 }];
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

        private bool Method0(IModel model)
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

        private bool Method_1(IModel model)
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
