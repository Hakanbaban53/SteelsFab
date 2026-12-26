using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoMirror(IEnumerable<string> ienumerable0, CommonEnums.EFlipType eFlipType0) : IUndoRedoBase
    {

        [ProtoMember(1, AsReference = true)]
        private readonly List<string> _drawObjectsIds = [.. ienumerable0];

        [ProtoMember(2)]
        private readonly CommonEnums.EFlipType _flipType = eFlipType0;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return ApplyUndo(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return ApplyRedo(canvas.DataModel);
        }

        private bool ApplyUndo(IModel model)
        {
            if (_drawObjectsIds.Count > 0)
            {
                List<IDrawObject> drawObjects = [];
                _drawObjectsIds.ForEach(objectId =>
                {
                    IDrawObject? drawObject = model.DrawingObjects.Find(drawObject2 => (drawObject2 is not CAMShapeTool camShape) ? drawObject2.Id.Equals(objectId, StringComparison.OrdinalIgnoreCase) : camShape.UniqueID.Equals(objectId, StringComparison.OrdinalIgnoreCase));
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
                        drawObjects.ForEach(drawObject3 =>
                        {
                            drawObject3.UpdateInRTree();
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

        private bool ApplyRedo(IModel model)
        {
            if (_drawObjectsIds.Count > 0)
            {
                List<IDrawObject> drawObjects = [];
                _drawObjectsIds.ForEach(objectId =>
                {
                    IDrawObject? drawObject = model.DrawingObjects.Find(drawObject2 => (drawObject2 is not CAMShapeTool camShape) ? drawObject2.Id.Equals(objectId, StringComparison.OrdinalIgnoreCase) : camShape.UniqueID.Equals(objectId, StringComparison.OrdinalIgnoreCase));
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
                        drawObjects.ForEach(drawObject3 =>
                        {
                            drawObject3.UpdateInRTree();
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
