using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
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

        public UndoRedoRotate(IEnumerable<string> ienumerable0, double double0, UnitPoint unitPoint0)
        {
            _lstshapeIds = ienumerable0;
            _degree = double0;
            _referencePoint = unitPoint0;
        }

        public UndoRedoRotate(IEnumerable<string> ienumerable0, double double0, UnitPoint unitPoint0, UnitPoint unitPoint1)
        {
            _lstshapeIds = ienumerable0;
            _degree = double0;
            _referencePoint = unitPoint0;
            _offsetPoint = unitPoint1;
        }

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is CommonCanvas wPFCommonCanvas)
            {
                double double_ = (360.0 - _degree) % 360.0;
                wPFCommonCanvas.MCommandHelper.HandleRotate(double_, _referencePoint, wPFCommonCanvas.DataModel.DrawingObjects.FindAll(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? _lstshapeIds.Contains(idrawObject_0.Id) : _lstshapeIds.Contains(camShape.UniqueID)));
                return true;
            }
            ArgumentNullException.ThrowIfNull(canvas);
            return Method0(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (canvas is CommonCanvas wPFCommonCanvas)
            {
                wPFCommonCanvas.MCommandHelper.HandleRotate(_degree, _referencePoint, wPFCommonCanvas.DataModel.DrawingObjects.FindAll(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? _lstshapeIds.Contains(idrawObject_0.Id) : _lstshapeIds.Contains(camShape.UniqueID)));
                return true;
            }
            ArgumentNullException.ThrowIfNull(canvas);
            return Method_1(canvas.DataModel);
        }

        private bool Method0(IModel imodel_0)
        {
            bool result = false;
            using IEnumerator<string> enumerator = _lstshapeIds.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<IDrawObject>? predicate = null;
                string string_0 = enumerator.Current;
                List<IDrawObject> drawingObjects = imodel_0.DrawingObjects;
                predicate = idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? idrawObject_0.Id.Equals(string_0, StringComparison.Ordinal) : camShape.UniqueID.Equals(string_0, StringComparison.OrdinalIgnoreCase);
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

        private bool Method_1(IModel imodel_0)
        {
            bool result = false;
            using IEnumerator<string> enumerator = _lstshapeIds.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<IDrawObject>? predicate = null;
                string string_0 = enumerator.Current;
                List<IDrawObject> drawingObjects = imodel_0.DrawingObjects;
                predicate = idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? idrawObject_0.Id.Equals(string_0, StringComparison.Ordinal) : camShape.UniqueID.Equals(string_0, StringComparison.OrdinalIgnoreCase);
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
