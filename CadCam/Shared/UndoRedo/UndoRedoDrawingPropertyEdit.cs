using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoDrawingPropertyEdit : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IShapeParameter> _oldShapeParam;

        [ProtoMember(2, AsReference = true)]
        private readonly List<IShapeParameter> _newShapeParam;

        public List<ParameterePair> ParameterePairs;

        [ProtoMember(3)]
        private readonly List<string> _shapeIdList;

        public UndoRedoDrawingPropertyEdit(List<string> list_0, List<IShapeParameter> list_1, List<IShapeParameter> list_2)
        {
            _oldShapeParam = list_1;
            _newShapeParam = list_2;
            _shapeIdList = list_0;
            ParameterePairs = new List<ParameterePair>();
            for (int i = 0; i < _shapeIdList.Count; i++)
            {
                string shapeId = _shapeIdList[i];
                IShapeParameter oldShapeParam = _oldShapeParam[i];
                IShapeParameter newShapeParam = _newShapeParam[i];
                ParameterePair item = new()
                {
                    shapeId = shapeId,
                    NewShapeParam = newShapeParam,
                    OldShapeParam = oldShapeParam
                };
                ParameterePairs.Add(item);
            }
        }

        public bool DoUndo(ICanvas canvas)
        {
            bool result = method_0(canvas.DataModel);
            canvas.DataModel.UpdateRTree();
            return result;
        }

        public bool DoRedo(ICanvas canvas)
        {
            bool result = method_1(canvas.DataModel);
            canvas.DataModel.UpdateRTree();
            return result;
        }

        private bool method_0(IModel imodel_0)
        {
            using (List<ParameterePair>.Enumerator enumerator = ParameterePairs.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Predicate<IDrawObject> predicate = null;
                    ParameterePair pair = enumerator.Current;
                    List<IDrawObject> drawingObjects = imodel_0.DrawingObjects;
                    predicate = (IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(pair.shapeId);
                    IDrawObject drawObject = drawingObjects.Find(predicate);
                    if (drawObject != null)
                    {
                        drawObject.ShapeParam = pair.OldShapeParam;
                        drawObject.UpdateInRTree();
                    }
                    else if (!imodel_0.DimensionLayer.Objects.IsNullOrEmpty())
                    {
                        drawObject = imodel_0.DimensionLayer.Objects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(pair.shapeId));
                        if (drawObject != null)
                        {
                            drawObject.ShapeParam = pair.OldShapeParam;
                            drawObject.UpdateInRTree();
                        }
                    }
                }
            }
            return true;
        }

        private bool method_1(IModel imodel_0)
        {
            using (List<ParameterePair>.Enumerator enumerator = ParameterePairs.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Predicate<IDrawObject> predicate = null;
                    ParameterePair pair = enumerator.Current;
                    List<IDrawObject> drawingObjects = imodel_0.DrawingObjects;
                    predicate = (IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(pair.shapeId);
                    IDrawObject drawObject = drawingObjects.Find(predicate);
                    if (drawObject != null)
                    {
                        drawObject.ShapeParam = pair.NewShapeParam;
                        drawObject.UpdateInRTree();
                    }
                    else if (!imodel_0.DimensionLayer.Objects.IsNullOrEmpty())
                    {
                        drawObject = imodel_0.DimensionLayer.Objects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(pair.shapeId));
                        if (drawObject != null)
                        {
                            drawObject.ShapeParam = pair.NewShapeParam;
                            drawObject.UpdateInRTree();
                        }
                    }
                }
            }
            return true;
        }
    }
}
