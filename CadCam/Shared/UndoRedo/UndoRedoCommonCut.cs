using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoCommonCut(UnitPoint offset, IEnumerable<IDrawObject> ienumerable0, IEnumerable<IDrawObject> ienumerable1, IEnumerable<IDrawObject> ienumerable2, int oldGroupId, int newGroupId) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly int _oldGroupId = oldGroupId;

        [ProtoMember(2)]
        private readonly int _newGroupId = newGroupId;

        [ProtoMember(3)]
        private readonly List<IDrawObject> _drawObjects = [.. ienumerable0];

        [ProtoMember(4)]
        private readonly List<IDrawObject> _commonObjectsConsider = [.. ienumerable1];

        [ProtoMember(5)]
        private readonly List<IDrawObject> _commonObjectsIgnore = [.. ienumerable2];

        [ProtoMember(6)]
        private UnitPoint _offset = offset;

        public bool DoUndo(ICanvas canvas)
        {
            if (ApplyUndo())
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
                    list.ForEach(camShape5 =>
                    {
                        camShape5.CommoncutGroupId = _oldGroupId;
                    });
                    _commonObjectsConsider.ToList().ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    });
                    _commonObjectsIgnore.ToList().ForEach(drawObject2 =>
                    {
                        drawObject2.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    });
                }
                return true;
            }
            return false;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (ApplyRedo())
            {
                if (canvas is CamCanvas camCanvas)
                {
                    List<CAMShapeTool> list = [.. _drawObjects.OfType<CAMShapeTool>()];
                    list.ForEach(camShape =>
                    {
                        camCanvas.ToolPath.MoveLeadPoint(camShape, _offset);
                    });
                    list.ForEach(camShape5 =>
                    {
                        camShape5.CommoncutGroupId = _newGroupId;
                    });
                    _commonObjectsConsider.ToList().ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                    });
                    _commonObjectsIgnore.ToList().ForEach(drawObject2 =>
                    {
                        drawObject2.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
                    });
                }
                return true;
            }
            return false;
        }

        private bool ApplyUndo()
        {
            UnitPoint offSet = new(0.0 - _offset.X, 0.0 - _offset.Y);
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(offSet);
            }
            return true;
        }

        private bool ApplyRedo()
        {
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(_offset);
            }
            return true;
        }

    }
}
