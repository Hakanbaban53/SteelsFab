using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class CuttingToolParameter : IShapeParameter
    {
        [ProtoMember(1, AsReference = true)]
        private CAMShapeTool mCAMShape;

        public CAMShapeTool CAMShape
        {
            get => mCAMShape; set => mCAMShape = value;
        }

        public override UnitPoint[] Points
        {
            get => CAMShape.CAMShapeParam.Points; set => throw new Exception("The method or operation is not implemented.");
        }

        public override void ChangeParameterOrder()
        {
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            CAMShape.CAMShapeParam.AddOffset(offset);
        }

        public override IShapeParameter CloneParameter()
        {
            CuttingToolParameter cuttingToolParameter = new()
            {
                CAMShape = mCAMShape,
                Points = Points
            };
            return cuttingToolParameter;
        }
    }
}
