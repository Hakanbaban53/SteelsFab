using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoMirror(IEnumerable<string> items, CommonEnums.EFlipType flipType) : IUndoRedoBase
    {

        private readonly List<string> _drawObjectsIds = [.. items];

        private readonly CommonEnums.EFlipType _flipType = flipType;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Flip(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Flip(canvas.DataModel);
        }

        /// <summary>Flipping once more brings the shapes back, so undo and redo are the same step.</summary>
        private bool Flip(IModel model)
        {
            if (_drawObjectsIds.Count > 0)
            {
                List<IDrawObject> drawObjects = [];
                _drawObjectsIds.ForEach(objectId =>
                {
                    IDrawObject? drawObject = model.DrawingObjects.Find(otherDrawObject => (otherDrawObject is not CAMShapeTool camShape) ? otherDrawObject.Id.Equals(objectId, StringComparison.OrdinalIgnoreCase) : camShape.UniqueID.Equals(objectId, StringComparison.OrdinalIgnoreCase));
                    if (drawObject != null)
                    {
                        drawObjects.Add(drawObject);
                    }
                });
                if (drawObjects.Count > 0)
                {
                    if (drawObjects[0] is CAMShapeTool)
                    {
                        CanvasCommandHelper.FlipSelectedCAMShapes(drawObjects, _flipType);
                        drawObjects.ForEach(secondDrawObject =>
                        {
                            secondDrawObject.UpdateInRTree();
                        });
                        model.UpdateRTree();
                    }
                    else
                    {
                        CanvasCommandHelper.HandleFlipForCAD(drawObjects, _flipType);
                    }
                    return true;
                }
            }
            return false;
        }

    }
}
