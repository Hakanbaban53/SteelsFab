using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;

using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoMove(UnitPoint unitPoint0, IEnumerable<IDrawObject> ienumerable0) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _drawObjects = [.. ienumerable0];

        [ProtoMember(2)]
        private UnitPoint _offset = unitPoint0;

        internal void Apply(bool undo)
        {
            UnitPoint offset = undo ? new UnitPoint(-_offset.XWhole, -_offset.YWhole) : _offset;
            foreach (IDrawObject shape in _drawObjects)
            {
                shape.Move(offset);
            }
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (Method0(canvas.DataModel))
            {
                UnitPoint unitPoint_0 = default;
                ref UnitPoint reference = ref unitPoint_0;
                reference = new UnitPoint(0.0 - _offset.X, 0.0 - _offset.Y);
                if (canvas is CamCanvas camCanvas)
                {
                    List<CAMShapeTool> list = [.. _drawObjects.OfType<CAMShapeTool>()];
                    list.ForEach(camshapeTool_0 =>
                    {
                        camCanvas.ToolPath.MoveLeadPoint(camshapeTool_0, unitPoint_0);
                    });
                }
                return true;
            }
            return false;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (Method_1(canvas.DataModel))
            {
                if (canvas is CamCanvas camCanvas)
                {
                    List<CAMShapeTool> list = [.. _drawObjects.OfType<CAMShapeTool>()];
                    list.ForEach(camshapeTool_0 =>
                    {
                        camCanvas.ToolPath.MoveLeadPoint(camshapeTool_0, _offset);
                    });
                }
                return true;
            }
            return false;
        }

        private bool Method0(IModel imodel_0)
        {
            UnitPoint offSet = new(0.0 - _offset.X, 0.0 - _offset.Y);
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(offSet);
                drawObject.UpdateInRTree();
            }
            imodel_0.UpdateRTree();
            return true;
        }

        private bool Method_1(IModel imodel_0)
        {
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(_offset);
                drawObject.UpdateInRTree();
            }
            imodel_0.UpdateRTree();
            return true;
        }
    }
}
