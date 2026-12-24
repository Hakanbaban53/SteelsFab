using SteelsCAM.CadCam.Shared.Core;
using System;

namespace SteelsCAM.CadCam.CAM.Remnants
{
    [Serializable]
    internal class RemnantTextMarkInfo
    {
        public RemnantTextInputParam? TextInputParameter { get; set; }

        public UnitPoint Location { get; set; }
    }
}
