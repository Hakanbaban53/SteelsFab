using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoDrawingPropertyEdit : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IShapeParameter> _oldShapeParam;

        [ProtoMember(2, AsReference = true)]
        private readonly List<IShapeParameter> _newShapeParam;

        public List<ParameterePair> ParameterePairs;

        [ProtoMember(3)]
        private readonly List<string> _shapeIdList;

        public UndoRedoDrawingPropertyEdit(List<string> list0, List<IShapeParameter> list1, List<IShapeParameter> list2)
        {
            _oldShapeParam = list1;
            _newShapeParam = list2;
            _shapeIdList = list0;
            ParameterePairs = [];
            for (int i = 0; i < _shapeIdList.Count; i++)
            {
                string ShapeId = _shapeIdList[i];
                IShapeParameter oldShapeParam = _oldShapeParam[i];
                IShapeParameter newShapeParam = _newShapeParam[i];
                ParameterePair item = new()
                {
                    ShapeId = ShapeId,
                    NewShapeParam = newShapeParam,
                    OldShapeParam = oldShapeParam
                };
                ParameterePairs.Add(item);
            }
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            bool result = Method0(canvas.DataModel);
            canvas.DataModel.UpdateRTree();
            return result;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            bool result = Method_1(canvas.DataModel);
            canvas.DataModel.UpdateRTree();
            return result;
        }

        private bool Method0(IModel imodel_0)
        {
            using List<ParameterePair>.Enumerator enumerator = ParameterePairs.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<IDrawObject>? predicate = null;
                ParameterePair pair = enumerator.Current;
                List<IDrawObject> drawingObjects = imodel_0.DrawingObjects;
                predicate = idrawObject_0 => idrawObject_0.Id.Equals(pair.ShapeId, StringComparison.Ordinal);
                IDrawObject? drawObject = drawingObjects.Find(predicate);
                if (drawObject != null)
                {
                    drawObject.ShapeParam = pair.OldShapeParam;
                    drawObject.UpdateInRTree();
                }
                else if (!imodel_0.DimensionLayer.Objects.IsNullOrEmpty())
                {
                    drawObject = imodel_0.DimensionLayer.Objects.FirstOrDefault(idrawObject_0 => idrawObject_0.Id.Equals(pair.ShapeId, StringComparison.Ordinal));
                    if (drawObject != null)
                    {
                        drawObject.ShapeParam = pair.OldShapeParam;
                        drawObject.UpdateInRTree();
                    }
                }
            }
            return true;
        }

        private bool Method_1(IModel imodel_0)
        {
            using List<ParameterePair>.Enumerator enumerator = ParameterePairs.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<IDrawObject>? predicate = null;
                ParameterePair pair = enumerator.Current;
                List<IDrawObject> drawingObjects = imodel_0.DrawingObjects;
                predicate = idrawObject_0 => idrawObject_0.Id.Equals(pair.ShapeId, StringComparison.Ordinal);
                IDrawObject? drawObject = drawingObjects.Find(predicate);
                if (drawObject != null)
                {
                    drawObject.ShapeParam = pair.NewShapeParam;
                    drawObject.UpdateInRTree();
                }
                else if (!imodel_0.DimensionLayer.Objects.IsNullOrEmpty())
                {
                    drawObject = imodel_0.DimensionLayer.Objects.FirstOrDefault(idrawObject_0 => idrawObject_0.Id.Equals(pair.ShapeId, StringComparison.Ordinal));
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
