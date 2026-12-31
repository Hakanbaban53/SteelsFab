using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRotateCAD : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly double _Degree;

        [ProtoMember(2)]
        private readonly UnitPoint _ReferencePoint;

        [ProtoMember(3, AsReference = true)]
        private readonly List<IDrawObject> _DrawingObjects;

        private UndoRedoRotateCAD(double degree, UnitPoint referencePoint)
        {
            _Degree = degree;
            _ReferencePoint = referencePoint;
            _DrawingObjects = [];
        }

        public UndoRedoRotateCAD(double degree, UnitPoint referencePoint, IDrawObject drawObject)
            : this(degree, referencePoint)
        {
            _Degree = degree;
            _ReferencePoint = referencePoint;
            _DrawingObjects.Add(drawObject);
        }

        public UndoRedoRotateCAD(double degree, UnitPoint referencePoint, List<IDrawObject> drawingObjects)
        {
            _Degree = degree;
            _ReferencePoint = referencePoint;
            _DrawingObjects = drawingObjects;
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            double degree = (360.0 - _Degree) % 360.0;
            return RotateObjects(degree, _ReferencePoint, canvas);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return RotateObjects(_Degree, _ReferencePoint, canvas);
        }

        private bool RotateObjects(double degree, UnitPoint unitPoint, ICanvas canvas)
        {
            if (_DrawingObjects.IsNullOrEmpty())
            {
                return false;
            }
            foreach (IDrawObject drawingObject in _DrawingObjects)
            {
                drawingObject.RotateShape(degree, unitPoint);
                drawingObject.UpdateInRTree();
            }
            (canvas as CadCanvas)?.TurnFrames(_DrawingObjects, degree);
            canvas.DataModel.UpdateRTree();
            return true;
        }
    }
}
