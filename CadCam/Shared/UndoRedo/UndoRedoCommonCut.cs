using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoCommonCut : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly int _oldGroupId;

        [ProtoMember(2)]
        private readonly int _newGroupId;

        [ProtoMember(3)]
        private readonly List<IDrawObject> _drawObjects = new();

        [ProtoMember(4)]
        private readonly List<IDrawObject> _commonObjectsConsider = new();

        [ProtoMember(5)]
        private readonly List<IDrawObject> _commonObjectsIgnore = new();

        [ProtoMember(6)]
        private UnitPoint _offset;

        public UndoRedoCommonCut(UnitPoint unitPoint_0, IEnumerable<IDrawObject> ienumerable_0, IEnumerable<IDrawObject> ienumerable_1, IEnumerable<IDrawObject> ienumerable_2, int int_0, int int_1)
        {
            _oldGroupId = int_0;
            _newGroupId = int_1;
            _drawObjects = new List<IDrawObject>(ienumerable_0);
            _commonObjectsConsider = new List<IDrawObject>(ienumerable_1);
            _commonObjectsIgnore = new List<IDrawObject>(ienumerable_2);
            _offset = unitPoint_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            if (method_0())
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
                    list.ForEach((CAMShapeTool camshapeTool_0) =>
                    {
                        camshapeTool_0.CommoncutGroupId = _oldGroupId;
                    });
                    _commonObjectsConsider.ToList().ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
                    });
                    _commonObjectsIgnore.ToList().ForEach((IDrawObject idrawObject_0) =>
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
                CamCanvas camCanvas = canvas as CamCanvas;
                if (camCanvas != null)
                {
                    List<CAMShapeTool> list = _drawObjects.OfType<CAMShapeTool>().ToList();
                    list.ForEach((CAMShapeTool camshapeTool_0) =>
                    {
                        camCanvas.ToolPath.MoveLeadPoint(camshapeTool_0, _offset);
                    });
                    list.ForEach((CAMShapeTool camshapeTool_0) =>
                    {
                        camshapeTool_0.CommoncutGroupId = _newGroupId;
                    });
                    _commonObjectsConsider.ToList().ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
                    });
                    _commonObjectsIgnore.ToList().ForEach((IDrawObject idrawObject_0) =>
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
