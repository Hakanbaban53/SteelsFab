using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoDrawingPropertyEdit : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IShapeParameter> _oldShapeParam;

        [ProtoMember(2, AsReference = true)]
        private readonly List<IShapeParameter> _newShapeParam;

        public List<ParameterPair> ParameterPairs;

        [ProtoMember(3)]
        private readonly List<string> _shapeIdList;

        public UndoRedoDrawingPropertyEdit(List<string> shapeIdList, List<IShapeParameter> oldParameters, List<IShapeParameter> newParameters)
        {
            _oldShapeParam = oldParameters;
            _newShapeParam = newParameters;
            _shapeIdList = shapeIdList;
            ParameterPairs = [];
            for (int i = 0; i < _shapeIdList.Count; i++)
            {
                string ShapeId = _shapeIdList[i];
                IShapeParameter oldShapeParam = _oldShapeParam[i];
                IShapeParameter newShapeParam = _newShapeParam[i];
                ParameterPair item = new()
                {
                    ShapeId = ShapeId,
                    NewShapeParam = newShapeParam,
                    OldShapeParam = oldShapeParam
                };
                ParameterPairs.Add(item);
            }
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            bool result = ApplyUndo(canvas.DataModel);
            canvas.DataModel.UpdateRTree();
            return result;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            bool result = ApplyRedo(canvas.DataModel);
            canvas.DataModel.UpdateRTree();
            return result;
        }

        private bool ApplyUndo(IModel model)
        {
            using List<ParameterPair>.Enumerator enumerator = ParameterPairs.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<IDrawObject>? predicate = null;
                ParameterPair pair = enumerator.Current;
                List<IDrawObject> drawingObjects = model.DrawingObjects;
                predicate = otherDrawObject => otherDrawObject.Id.Equals(pair.ShapeId, StringComparison.Ordinal);
                IDrawObject? drawObject = drawingObjects.Find(predicate);
                if (drawObject != null)
                {
                    drawObject.ShapeParam = pair.OldShapeParam;
                    drawObject.UpdateInRTree();
                }
                else if (!model.DimensionLayer.Objects.IsNullOrEmpty())
                {
                    drawObject = model.DimensionLayer.Objects.FirstOrDefault(secondDrawObject => secondDrawObject.Id.Equals(pair.ShapeId, StringComparison.Ordinal));
                    if (drawObject != null)
                    {
                        drawObject.ShapeParam = pair.OldShapeParam;
                        drawObject.UpdateInRTree();
                    }
                }
            }
            return true;
        }

        private bool ApplyRedo(IModel model)
        {
            using List<ParameterPair>.Enumerator enumerator = ParameterPairs.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<IDrawObject>? predicate = null;
                ParameterPair pair = enumerator.Current;
                List<IDrawObject> drawingObjects = model.DrawingObjects;
                predicate = otherDrawObject => otherDrawObject.Id.Equals(pair.ShapeId, StringComparison.Ordinal);
                IDrawObject? drawObject = drawingObjects.Find(predicate);
                if (drawObject != null)
                {
                    drawObject.ShapeParam = pair.NewShapeParam;
                    drawObject.UpdateInRTree();
                }
                else if (!model.DimensionLayer.Objects.IsNullOrEmpty())
                {
                    drawObject = model.DimensionLayer.Objects.FirstOrDefault(secondDrawObject => secondDrawObject.Id.Equals(pair.ShapeId, StringComparison.Ordinal));
                    if (drawObject != null)
                    {
                        drawObject.ShapeParam = pair.NewShapeParam;
                        drawObject.UpdateInRTree();
                    }
                }
            }
            return true;
        }
    }
}
