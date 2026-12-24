using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Diagnostics;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    internal class CuttingToolParameter : IShapeParameter
    {
        [ProtoMember(1, AsReference = true)]
        private CAMShapeTool? mCAMShape;

        public CAMShapeTool CAMShape
        {
            get => mCAMShape ?? throw new UnreachableException("The cutting tool has no shape."); set => mCAMShape = value;
        }

        public override UnitPoint[] Points
        {
            get => CAMShape.CAMShapeParam.Points; set => throw new NotSupportedException("The method or operation is not supported.");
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
                mCAMShape = mCAMShape
            };
            return cuttingToolParameter;
        }
    }
}
