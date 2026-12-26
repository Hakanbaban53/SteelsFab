using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;

using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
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
            if (ApplyUndo(canvas.DataModel))
            {
                UnitPoint unitPoint = default;
                ref UnitPoint reference = ref unitPoint;
                reference = new UnitPoint(0.0 - _offset.X, 0.0 - _offset.Y);
                if (canvas is CamCanvas camCanvas)
                {
                    List<CAMShapeTool> list = [.. _drawObjects.OfType<CAMShapeTool>()];
                    list.ForEach(camShape =>
                    {
                        camCanvas.ToolPath.MoveLeadPoint(camShape, unitPoint);
                    });
                }
                return true;
            }
            return false;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (ApplyRedo(canvas.DataModel))
            {
                if (canvas is CamCanvas camCanvas)
                {
                    List<CAMShapeTool> list = [.. _drawObjects.OfType<CAMShapeTool>()];
                    list.ForEach(camShape =>
                    {
                        camCanvas.ToolPath.MoveLeadPoint(camShape, _offset);
                    });
                }
                return true;
            }
            return false;
        }

        private bool ApplyUndo(IModel model)
        {
            UnitPoint offSet = new(0.0 - _offset.X, 0.0 - _offset.Y);
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(offSet);
                drawObject.UpdateInRTree();
            }
            model.UpdateRTree();
            return true;
        }

        private bool ApplyRedo(IModel model)
        {
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(_offset);
                drawObject.UpdateInRTree();
            }
            model.UpdateRTree();
            return true;
        }
    }
}
