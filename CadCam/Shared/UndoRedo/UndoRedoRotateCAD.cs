using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoRotateCAD : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly double _Degree;

        [ProtoMember(2)]
        private readonly UnitPoint _ReferencePoint;

        [ProtoMember(3, AsReference = true)]
        private readonly List<IDrawObject> _DrawingObjects;

        private UndoRedoRotateCAD(double double_0, UnitPoint unitPoint_0)
        {
            _Degree = double_0;
            _ReferencePoint = unitPoint_0;
            _DrawingObjects = new List<IDrawObject>();
        }

        public UndoRedoRotateCAD(double double_0, UnitPoint unitPoint_0, IDrawObject idrawObject_0)
            : this(double_0, unitPoint_0)
        {
            _Degree = double_0;
            _ReferencePoint = unitPoint_0;
            _DrawingObjects.Add(idrawObject_0);
        }

        public UndoRedoRotateCAD(double double_0, UnitPoint unitPoint_0, List<IDrawObject> list_0)
        {
            _Degree = double_0;
            _ReferencePoint = unitPoint_0;
            _DrawingObjects = list_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            double double_ = (360.0 - _Degree) % 360.0;
            return method_0(double_, _ReferencePoint, canvas);
        }

        public bool DoRedo(ICanvas canvas)
        {
            return method_0(_Degree, _ReferencePoint, canvas);
        }

        private bool method_0(double double_0, UnitPoint unitPoint_0, ICanvas icanvas_0)
        {
            if (_DrawingObjects.IsNullOrEmpty())
            {
                return false;
            }
            foreach (IDrawObject drawingObject in _DrawingObjects)
            {
                drawingObject.RotateShape(double_0, unitPoint_0);
                drawingObject.UpdateInRTree();
            }
            icanvas_0.DataModel.UpdateRTree();
            return true;
        }
    }
}
