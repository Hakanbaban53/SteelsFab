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
    internal class UndoRedoCommonCut(UnitPoint unitPoint0, IEnumerable<IDrawObject> ienumerable0, IEnumerable<IDrawObject> ienumerable1, IEnumerable<IDrawObject> ienumerable2, int int0, int int1) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly int _oldGroupId = int0;

        [ProtoMember(2)]
        private readonly int _newGroupId = int1;

        [ProtoMember(3)]
        private readonly List<IDrawObject> _drawObjects = [.. ienumerable0];

        [ProtoMember(4)]
        private readonly List<IDrawObject> _commonObjectsConsider = [.. ienumerable1];

        [ProtoMember(5)]
        private readonly List<IDrawObject> _commonObjectsIgnore = [.. ienumerable2];

        [ProtoMember(6)]
        private UnitPoint _offset = unitPoint0;

        public bool DoUndo(ICanvas canvas)
        {
            if (Method0())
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
            if (Method_1())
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

        private bool Method0()
        {
            UnitPoint offSet = new(0.0 - _offset.X, 0.0 - _offset.Y);
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(offSet);
            }
            return true;
        }

        private bool Method_1()
        {
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(_offset);
            }
            return true;
        }

    }
}
