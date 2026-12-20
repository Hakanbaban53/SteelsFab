using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Canvases;

using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoMove : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _drawObjects = new();

        [ProtoMember(2)]
        private UnitPoint _offset;

        public UndoRedoMove(UnitPoint unitPoint_0, IEnumerable<IDrawObject> ienumerable_0)
        {
            _drawObjects = new List<IDrawObject>(ienumerable_0);
            _offset = unitPoint_0;
        }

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
            if (method_0(canvas.DataModel))
            {
                UnitPoint unitPoint_0 = default;
                ref UnitPoint reference = ref unitPoint_0;
                reference = new UnitPoint(0.0 - _offset.X, 0.0 - _offset.Y);
                CamCanvas camCanvas = canvas as CamCanvas;
                if (camCanvas != null)
                {
                    List<CAMShapeTool> list = _drawObjects.OfType<CAMShapeTool>().ToList();
                    list.ForEach((CAMShapeTool camshapeTool_0) =>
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
            if (method_1(canvas.DataModel))
            {
                CamCanvas camCanvas = canvas as CamCanvas;
                if (camCanvas != null)
                {
                    List<CAMShapeTool> list = _drawObjects.OfType<CAMShapeTool>().ToList();
                    list.ForEach((CAMShapeTool camshapeTool_0) =>
                    {
                        camCanvas.ToolPath.MoveLeadPoint(camshapeTool_0, _offset);
                    });
                }
                return true;
            }
            return false;
        }

        private bool method_0(IModel imodel_0)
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

        private bool method_1(IModel imodel_0)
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
