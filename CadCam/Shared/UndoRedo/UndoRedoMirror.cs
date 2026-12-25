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
            return Method0(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method_1(canvas.DataModel);
        }

        private bool Method0(IModel model)
        {
            if (_drawObjectsIds.Count > 0)
            {
                List<IDrawObject> drawObjects = [];
                _drawObjectsIds.ForEach(string_0 =>
                {
                    IDrawObject? drawObject = model.DrawingObjects.Find(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? idrawObject_0.Id.Equals(string_0, StringComparison.OrdinalIgnoreCase) : camShape.UniqueID.Equals(string_0, StringComparison.OrdinalIgnoreCase));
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
                        drawObjects.ForEach(idrawObject_0 =>
                        {
                            idrawObject_0.UpdateInRTree();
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

        private bool Method_1(IModel model)
        {
            if (_drawObjectsIds.Count > 0)
            {
                List<IDrawObject> drawObjects = [];
                _drawObjectsIds.ForEach(string_0 =>
                {
                    IDrawObject? drawObject = model.DrawingObjects.Find(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? idrawObject_0.Id.Equals(string_0, StringComparison.OrdinalIgnoreCase) : camShape.UniqueID.Equals(string_0, StringComparison.OrdinalIgnoreCase));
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
                        drawObjects.ForEach(idrawObject_0 =>
                        {
                            idrawObject_0.UpdateInRTree();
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
