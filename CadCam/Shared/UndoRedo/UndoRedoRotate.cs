using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRotate : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly double _degree;

        [ProtoMember(2)]
        private readonly UnitPoint _referencePoint;

        [ProtoMember(3, AsReference = true)]
        private readonly IEnumerable<string> _lstshapeIds;

        [ProtoMember(4)]
        internal readonly UnitPoint _offsetPoint;

        public UndoRedoRotate(IEnumerable<string> ienumerable0, double degree, UnitPoint referencePoint)
        {
            _lstshapeIds = ienumerable0;
            _degree = degree;
            _referencePoint = referencePoint;
        }

        public UndoRedoRotate(IEnumerable<string> ienumerable0, double degree, UnitPoint referencePoint, UnitPoint offsetPoint)
        {
            _lstshapeIds = ienumerable0;
            _degree = degree;
            _referencePoint = referencePoint;
            _offsetPoint = offsetPoint;
        }

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CommonCanvas wPFCommonCanvas)
            {
                double degree = (360.0 - _degree) % 360.0;
                wPFCommonCanvas.MCommandHelper.HandleRotate(degree, _referencePoint, wPFCommonCanvas.DataModel.DrawingObjects.FindAll(drawObject => (drawObject is not CAMShapeTool camShape) ? _lstshapeIds.Contains(drawObject.Id) : _lstshapeIds.Contains(camShape.UniqueID)));
                return true;
            }
            ArgumentNullException.ThrowIfNull(canvas);
            return ApplyUndo(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (canvas is CommonCanvas wPFCommonCanvas)
            {
                wPFCommonCanvas.MCommandHelper.HandleRotate(_degree, _referencePoint, wPFCommonCanvas.DataModel.DrawingObjects.FindAll(drawObject => (drawObject is not CAMShapeTool camShape) ? _lstshapeIds.Contains(drawObject.Id) : _lstshapeIds.Contains(camShape.UniqueID)));
                return true;
            }
            ArgumentNullException.ThrowIfNull(canvas);
            return ApplyRedo(canvas.DataModel);
        }

        private bool ApplyUndo(IModel model)
        {
            bool result = false;
            using IEnumerator<string> enumerator = _lstshapeIds.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<IDrawObject>? predicate = null;
                string current = enumerator.Current;
                List<IDrawObject> drawingObjects = model.DrawingObjects;
                predicate = drawObject2 => (drawObject2 is not CAMShapeTool camShape) ? drawObject2.Id.Equals(current, StringComparison.Ordinal) : camShape.UniqueID.Equals(current, StringComparison.OrdinalIgnoreCase);
                IDrawObject? drawObject = drawingObjects.Find(predicate);
                if (drawObject != null)
                {
                    double degree = (360.0 - _degree) % 360.0;
                    drawObject.RotateShape(degree, _referencePoint);
                    result = true;
                }
            }
            return result;
        }

        private bool ApplyRedo(IModel model)
        {
            bool result = false;
            using IEnumerator<string> enumerator = _lstshapeIds.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<IDrawObject>? predicate = null;
                string current = enumerator.Current;
                List<IDrawObject> drawingObjects = model.DrawingObjects;
                predicate = drawObject2 => (drawObject2 is not CAMShapeTool camShape) ? drawObject2.Id.Equals(current, StringComparison.Ordinal) : camShape.UniqueID.Equals(current, StringComparison.OrdinalIgnoreCase);
                IDrawObject? drawObject = drawingObjects.Find(predicate);
                if (drawObject != null)
                {
                    drawObject.RotateShape(_degree, _referencePoint);
                    result = true;
                }
            }
            return result;
        }

    }
}
