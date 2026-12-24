using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRotateCAD : IUndoRedoBase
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
            _DrawingObjects = [];
        }

        public UndoRedoRotateCAD(double double0, UnitPoint unitPoint0, IDrawObject idrawObject0)
            : this(double0, unitPoint0)
        {
            _Degree = double0;
            _ReferencePoint = unitPoint0;
            _DrawingObjects.Add(idrawObject0);
        }

        public UndoRedoRotateCAD(double double0, UnitPoint unitPoint0, List<IDrawObject> list0)
        {
            _Degree = double0;
            _ReferencePoint = unitPoint0;
            _DrawingObjects = list0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            double double_ = (360.0 - _Degree) % 360.0;
            return Method0(double_, _ReferencePoint, canvas);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method0(_Degree, _ReferencePoint, canvas);
        }

        private bool Method0(double double_0, UnitPoint unitPoint_0, ICanvas icanvas_0)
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
