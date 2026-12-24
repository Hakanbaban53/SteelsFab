using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoMirror(IEnumerable<string> ienumerable0, CommonEnums.eFlipType eFlipType0) : IUndoRedoBase
    {

        [ProtoMember(1, AsReference = true)]
        private readonly List<string> _drawObjectsIds = [.. ienumerable0];

        [ProtoMember(2)]
        private readonly CommonEnums.eFlipType _flipType = eFlipType0;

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
            if (_drawObjectsIds.Count > 0)
            {
                List<IDrawObject> list_0 = [];
                _drawObjectsIds.ForEach(string_0 =>
                {
                    IDrawObject? drawObject = imodel_0.DrawingObjects.Find(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? idrawObject_0.Id.Equals(string_0, StringComparison.OrdinalIgnoreCase) : camShape.UniqueID.Equals(string_0, StringComparison.OrdinalIgnoreCase));
                    if (drawObject != null)
                    {
                        list_0.Add(drawObject);
                    }
                });
                if (list_0.Count > 0)
                {
                    if (list_0[0] is CAMShapeTool)
                    {
                        CanvasCommandHelper.FlipSelectedCAMShapes(list_0, _flipType);
                        list_0.ForEach(idrawObject_0 =>
                        {
                            idrawObject_0.UpdateInRTree();
                        });
                        imodel_0.UpdateRTree();
                    }
                    else
                    {
                        CanvasCommandHelper.HandleFlipForCAD(list_0, _flipType);
                    }
                    return true;
                }
            }
            return false;
        }

        private bool Method_1(IModel imodel_0)
        {
            if (_drawObjectsIds.Count > 0)
            {
                List<IDrawObject> list_0 = [];
                _drawObjectsIds.ForEach(string_0 =>
                {
                    IDrawObject? drawObject = imodel_0.DrawingObjects.Find(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? idrawObject_0.Id.Equals(string_0, StringComparison.OrdinalIgnoreCase) : camShape.UniqueID.Equals(string_0, StringComparison.OrdinalIgnoreCase));
                    if (drawObject != null)
                    {
                        list_0.Add(drawObject);
                    }
                });
                if (list_0.Count > 0)
                {
                    if (list_0[0] is CAMShapeTool)
                    {
                        CanvasCommandHelper.FlipSelectedCAMShapes(list_0, _flipType);
                        list_0.ForEach(idrawObject_0 =>
                        {
                            idrawObject_0.UpdateInRTree();
                        });
                        imodel_0.UpdateRTree();
                    }
                    else
                    {
                        CanvasCommandHelper.HandleFlipForCAD(list_0, _flipType);
                    }
                    return true;
                }
            }
            return false;
        }

    }
}
