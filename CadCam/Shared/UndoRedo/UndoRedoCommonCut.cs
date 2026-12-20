using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoCommonCut(UnitPoint unitPoint_0, IEnumerable<IDrawObject> ienumerable_0, IEnumerable<IDrawObject> ienumerable_1, IEnumerable<IDrawObject> ienumerable_2, int int_0, int int_1) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly int _oldGroupId = int_0;

        [ProtoMember(2)]
        private readonly int _newGroupId = int_1;

        [ProtoMember(3)]
        private readonly List<IDrawObject> _drawObjects = [.. ienumerable_0];

        [ProtoMember(4)]
        private readonly List<IDrawObject> _commonObjectsConsider = [.. ienumerable_1];

        [ProtoMember(5)]
        private readonly List<IDrawObject> _commonObjectsIgnore = [.. ienumerable_2];

        [ProtoMember(6)]
        private UnitPoint _offset = unitPoint_0;

        public bool DoUndo(ICanvas canvas)
        {
            if (method_0())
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
                    list.ForEach(camshapeTool_0 =>
                    {
                        camshapeTool_0.CommoncutGroupId = _oldGroupId;
                    });
                    _commonObjectsConsider.ToList().ForEach(idrawObject_0 =>
                    {
                        idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
                    });
                    _commonObjectsIgnore.ToList().ForEach(idrawObject_0 =>
                    {
                        idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
                    });
                }
                return true;
            }
            return false;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (method_1())
            {
                if (canvas is CamCanvas camCanvas)
                {
                    List<CAMShapeTool> list = [.. _drawObjects.OfType<CAMShapeTool>()];
                    list.ForEach(camshapeTool_0 =>
                    {
                        camCanvas.ToolPath.MoveLeadPoint(camshapeTool_0, _offset);
                    });
                    list.ForEach(camshapeTool_0 =>
                    {
                        camshapeTool_0.CommoncutGroupId = _newGroupId;
                    });
                    _commonObjectsConsider.ToList().ForEach(idrawObject_0 =>
                    {
                        idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
                    });
                    _commonObjectsIgnore.ToList().ForEach(idrawObject_0 =>
                    {
                        idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
                    });
                }
                return true;
            }
            return false;
        }

        private bool method_0()
        {
            UnitPoint offSet = new(0.0 - _offset.X, 0.0 - _offset.Y);
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(offSet);
            }
            return true;
        }

        private bool method_1()
        {
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(_offset);
            }
            return true;
        }

    }
}
