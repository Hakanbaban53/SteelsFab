using System;
using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class ErrorParameter : IShapeParameter
    {
        private List<string> _shapeIds = new();

        public List<IDrawObject> ShapesToDrawError { get; set; }

        public List<IDrawObject> ShapesToCheckError { get; set; }

        public List<string> ShapeIds
        {
            get
            {
                return _shapeIds;
            }
            set
            {
                _shapeIds = value;
            }
        }

        public override UnitPoint[] Points
        {
            get
            {
                List<UnitPoint> listPoints = new();
                ShapesToDrawError.ForEach((IDrawObject p) =>
                {
                    listPoints.AddRange(p.ShapeParam.Points);
                });
                return listPoints.ToArray();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public ErrorParameter()
        {
        }

        public ErrorParameter(List<IDrawObject> shapesToDraw, List<IDrawObject> shapesToCheck)
        {
            shapesToDraw.ForEach((IDrawObject p) =>
            {
                p.IsSelected = false;
            });
            ShapesToDrawError = shapesToDraw;
            ShapesToCheckError = shapesToCheck;
            ShapesToCheckError.ForEach((IDrawObject p) =>
            {
                _shapeIds.Add(p.Id);
            });
        }

        public override void ChangeParameterOrder()
        {
            throw new NotImplementedException();
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            throw new NotImplementedException();
        }

        public override void AddOffset(UnitPoint offset)
        {
            ShapesToDrawError.ForEach((IDrawObject p) =>
            {
                p.ShapeParam.AddOffset(offset);
            });
        }

        public override IShapeParameter CloneParameter()
        {
            ErrorParameter errorParameter = new(ShapesToDrawError, ShapesToCheckError);
            CloneExtraPropertiesTo(errorParameter);
            return errorParameter;
        }
    }
}
