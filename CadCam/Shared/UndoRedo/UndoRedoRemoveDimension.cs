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

        public UndoRedoRemoveDimension(ICanvasLayer canvasLayer, IReadOnlyList<IDrawObject> drawObjects)
        {
            _canvasLayer = canvasLayer;
            _dimensionObjects = [.. drawObjects];
        }

        public UndoRedoRemoveDimension(ICanvasLayer canvasLayer, IDrawObject drawObject)
        {
            _canvasLayer = canvasLayer;
            _dimensionObjects = [.. new List<IDrawObject> { drawObject }];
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
