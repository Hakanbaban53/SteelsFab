using System.Diagnostics;
using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    internal partial class CloseShapeParameter : IShapeParameter
    {
        // Empty lists are not stored, and loading skips the field initializers.
        [OnDeserialized]
        private void RestoreEmptyLists(StreamingContext context)
        {
            mlstDrawingObjects ??= [];
        }

        public Dictionary<int, string>? OriginalDrawingObjectMapping
        {
            get => originalDrawingObjectMapping; set => originalDrawingObjectMapping = value;
        }

        public override UnitPoint[] Points
        {
            get
            {
                List<UnitPoint> list = [];
                foreach (IDrawObject mlstDrawingObject in mlstDrawingObjects)
                {
                    list.AddRange(mlstDrawingObject.ShapeParam.Points);
                }
                return [.. list];
            }

            set => throw new NotSupportedException("CloseShapeParameter does not support setting Points.");
        }

        public CloseShapeParameter()
        {
        }

        internal List<CloseShapeTool> RequireMarkingMappingShapes()
        {
            return MarkingMappingShapes ?? throw new UnreachableException("MarkingMappingShapes has no value.");
        }

        public CloseShapeParameter(IDrawObject shape)
        {
            mlstDrawingObjects.Add(shape);
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            if (Common.AllowParallelOffset)
            {
                _ = Parallel.ForEach(mlstDrawingObjects, objDraw =>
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
                DrawingObjects = DrawingObjects.ConvertAll(drawingObject => drawingObject.Clone()),
                OriginalDrawingObjectMapping = OriginalDrawingObjectMapping == null
                    ? null
                    : new Dictionary<int, string>(OriginalDrawingObjectMapping),
                MarkingMappingShapes = MarkingMappingShapes == null
                    ? null
                    : [.. MarkingMappingShapes]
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
