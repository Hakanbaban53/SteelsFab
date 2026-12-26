using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRemoveDimension : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _dimensionObjects;

        [ProtoMember(2, AsReference = true)]
        private readonly ICanvasLayer _canvasLayer;

        public UndoRedoRemoveDimension(ICanvasLayer icanvasLayer0, IReadOnlyList<IDrawObject> drawObjects)
        {
            _canvasLayer = icanvasLayer0;
            _dimensionObjects = [.. drawObjects];
        }

        public UndoRedoRemoveDimension(ICanvasLayer icanvasLayer0, IDrawObject idrawObject0)
        {
            _canvasLayer = icanvasLayer0;
            _dimensionObjects = [.. new List<IDrawObject> { idrawObject0 }];
        }

        private bool AddObjects(IModel model)
        {
            if (_dimensionObjects.IsNullOrEmpty())
            {
                return false;
            }
            _dimensionObjects.ForEach(drawObject =>
            {
                drawObject.IsSelected = false;
            });
            model.AddObjects(_canvasLayer, _dimensionObjects);
            return true;
        }

        private bool RemoveObjects(IModel model)
        {
            if (_dimensionObjects.IsNullOrEmpty())
            {
                return false;
            }
            model.DeleteObjects(_canvasLayer, _dimensionObjects);
            return true;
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

    }
}
