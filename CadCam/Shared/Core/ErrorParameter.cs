using System;
using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class ErrorParameter : IShapeParameter
    {
        public List<IDrawObject> ShapesToDrawError { get; set; }

        public List<IDrawObject> ShapesToCheckError { get; set; }

        public List<string> ShapeIds { get; set; } = [];

        public override UnitPoint[] Points
        {
            get
            {
                List<UnitPoint> listPoints = [];
                ShapesToDrawError.ForEach(p =>
                {
                    listPoints.AddRange(p.ShapeParam.Points);
                });
                return [.. listPoints];
            }

            set => throw new NotImplementedException();
        }

        public ErrorParameter()
        {
        }

        public ErrorParameter(List<IDrawObject> shapesToDraw, List<IDrawObject> shapesToCheck)
        {
            ArgumentNullException.ThrowIfNull(shapesToDraw);
            shapesToDraw.ForEach(p =>
            {
                p.IsSelected = false;
            });
            ShapesToDrawError = shapesToDraw;
            ShapesToCheckError = shapesToCheck;
            ShapesToCheckError.ForEach(p =>
            {
                ShapeIds.Add(p.Id);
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
            ShapesToDrawError.ForEach(p =>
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
