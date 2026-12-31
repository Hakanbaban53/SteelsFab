using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Remnants
{
    internal class RemnantParameter(UnitPoint[] points) : IShapeParameter
    {
        public PolyLineTool Remnant { get; set; } = PolyLineTool.GetPolyLine(new PolyLineParameter(points));

        public override UnitPoint[] Points
        {
            get => Remnant.ShapeParam.Points; set => Remnant.ShapeParam.Points = value;
        }

        public override void ChangeParameterOrder()
        {
            Remnant.ShapeParam.ChangeParameterOrder();
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            if (Utils.IsPointOutOfSheet(point))
            {
                Remnant.ShapeParam.SetPoint(pointToChange, point);
            }
        }

        public override void AddOffset(UnitPoint offset)
        {
            Remnant.ShapeParam.AddOffset(offset);
        }

        public override IShapeParameter CloneParameter()
        {
            RemnantParameter remnantParameter = new(Points);
            CloneExtraPropertiesTo(remnantParameter);
            return remnantParameter;
        }
    }
}
