using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class CloseShapeParameter : IShapeParameter
    {
        // Empty lists are not stored, and loading skips the field initializers.
        internal void RestoreEmptyLists()
        {
            DrawingObjects ??= [];
        }

        public Dictionary<int, string>? OriginalDrawingObjectMapping { get; set; } = [];

        public override UnitPoint[] Points
        {
            get
            {
                List<UnitPoint> list = [];
                foreach (IDrawObject mlstDrawingObject in DrawingObjects)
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
            DrawingObjects.Add(shape);
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            _ = Parallel.ForEach(DrawingObjects, objDraw =>
            {
                objDraw.ShapeParam.AddOffset(offset);
            });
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
