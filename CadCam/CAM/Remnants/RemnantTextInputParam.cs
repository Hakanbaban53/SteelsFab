using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.CAM.Remnants
{
    internal class RemnantTextInputParam
    {
        public string? Text { get; set; }

        public double FontHeight { get; set; }

        public double TextWidth { get; set; }

        public double SkewAngle { get; set; }

        public double FontAngle { get; set; }

        public VectorTextParam.VectorType VectorTextType { get; set; }

        public CommonEnums.EMeasurementUnit Units { get; set; }

        public bool IsContinuousDrawing => VectorTextType == VectorTextParam.VectorType.Continue;

        public RemnantTextInputParam()
        {
            FontHeight = 10.0;
            FontAngle = 0.0;
            Units = Configuration.GetConfiguration().MeasurementUnit;
        }
    }
}
