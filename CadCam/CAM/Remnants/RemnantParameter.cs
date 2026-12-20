using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class RemnantParameter : IShapeParameter
    {
        [ProtoMember(1, AsReference = true)]
        private PolyLineTool mRemnant;

        public PolyLineTool Remnant
        {
            get
            {
                return mRemnant;
            }
            set
            {
                mRemnant = value;
            }
        }

        public override UnitPoint[] Points
        {
            get
            {
                return Remnant.ShapeParam.Points;
            }
            set
            {
                Remnant.ShapeParam.Points = value;
            }
        }

        private RemnantParameter(PolyLineTool polyLineTool_0)
        {
            mRemnant = polyLineTool_0;
        }

        public RemnantParameter(UnitPoint[] points)
        {
            mRemnant = PolyLineTool.GetPolyLine(new PolyLineParameter(points));
        }

        public override void ChangeParameterOrder()
        {
            mRemnant.ShapeParam.ChangeParameterOrder();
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
