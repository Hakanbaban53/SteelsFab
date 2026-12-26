using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoCommonCut(UnitPoint offset, IEnumerable<IDrawObject> items, IEnumerable<IDrawObject> otherItems, IEnumerable<IDrawObject> secondItems, int oldGroupId, int newGroupId) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly int _oldGroupId = oldGroupId;

        [ProtoMember(2)]
        private readonly int _newGroupId = newGroupId;

        [ProtoMember(3)]
        private readonly List<IDrawObject> _drawObjects = [.. items];

        [ProtoMember(4)]
        private readonly List<IDrawObject> _commonObjectsConsider = [.. otherItems];

        [ProtoMember(5)]
        private readonly List<IDrawObject> _commonObjectsIgnore = [.. secondItems];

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
                    list.ForEach(otherCamShape =>
                    {
                        otherCamShape.CommoncutGroupId = _oldGroupId;
                    });
                    _commonObjectsConsider.ToList().ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    });
                    _commonObjectsIgnore.ToList().ForEach(otherDrawObject =>
                    {
                        otherDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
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
                    list.ForEach(otherCamShape =>
                    {
                        otherCamShape.CommoncutGroupId = _newGroupId;
                    });
                    _commonObjectsConsider.ToList().ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                    });
                    _commonObjectsIgnore.ToList().ForEach(otherDrawObject =>
                    {
                        otherDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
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
