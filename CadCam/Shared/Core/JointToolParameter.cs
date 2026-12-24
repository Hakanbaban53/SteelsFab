using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    internal partial class JointToolParameter : IShapeParameter
    {
        public override UnitPoint[] Points
        {
            get
            {
                List<UnitPoint> list = [];
                for (int i = 0; i < mDrawingObjects.Count; i++)
                {
                    list.AddRange(mDrawingObjects[i].ShapeParam.Points);
                }
                return [.. list];
            }
            set
            {
            }
        }

        public JointToolParameter()
        {
        }

        public JointToolParameter(IDrawObject idrawObject0)
        {
            mDrawingObjects.Add(idrawObject0);
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            _ = Parallel.ForEach(mDrawingObjects, idrawObject_0 =>
            {
                idrawObject_0.ShapeParam.AddOffset(offset);
            });
            SetDirty(isDirty: true);
        }

        public override IShapeParameter CloneParameter()
        {
            JointToolParameter clone = new()
            {
                DrawingObjects = DrawingObjects.ConvertAll(drawingObject => drawingObject.Clone())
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
