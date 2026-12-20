using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public partial class CloseShapeParameter : IShapeParameter
    {
        public Dictionary<int, string> OriginalDrawingObjectMapping
        {
            get
            {
                return originalDrawingObjectMapping;
            }
            set
            {
                originalDrawingObjectMapping = value;
            }
        }

        public override UnitPoint[] Points
        {
            get
            {
                List<UnitPoint> list = new();
                foreach (IDrawObject mlstDrawingObject in mlstDrawingObjects)
                {
                    list.AddRange(mlstDrawingObject.ShapeParam.Points);
                }
                return list.ToArray();
            }
            set
            {
                throw new Exception("CloseShapeParameter: Set of Points method or operation is not implemented.");
            }
        }

        public CloseShapeParameter()
        {
        }

        public CloseShapeParameter(IDrawObject shape)
        {
            mlstDrawingObjects.Add(shape);
        }

        [ProtoAfterDeserialization]
        private void OnProtoDeserialized()
        {
            if (mlstDrawingObjects == null)
            {
                mlstDrawingObjects = new List<IDrawObject>();
            }
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            if (Common.AllowParallelOffset)
            {
                Parallel.ForEach(mlstDrawingObjects, (IDrawObject objDraw) =>
                {
                    objDraw.ShapeParam.AddOffset(offset);
                });
                return;
            }
            foreach (IDrawObject mlstDrawingObject in mlstDrawingObjects)
            {
                mlstDrawingObject.ShapeParam.AddOffset(offset);
            }
        }

        public override IShapeParameter CloneParameter()
        {
            CloseShapeParameter clone = new()
            {
                DrawingObjects = DrawingObjects?.ConvertAll(drawingObject => drawingObject.Clone()),
                OriginalDrawingObjectMapping = OriginalDrawingObjectMapping == null
                    ? null
                    : new Dictionary<int, string>(OriginalDrawingObjectMapping),
                MarkingMappingShapes = MarkingMappingShapes == null
                    ? null
                    : new List<CloseShapeTool>(MarkingMappingShapes)
            };
            CloneExtraPropertiesTo(clone);
            return clone;
        }

        public override void ChangeParameterOrder()
        {
            for (int i = 0; i < DrawingObjects.Count; i++)
            {
                DrawingObjects[i].ShapeParam.ChangeParameterOrder();
            }
        }
    }
}
