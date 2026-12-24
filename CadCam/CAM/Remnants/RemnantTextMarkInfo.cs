using System;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public class RemnantTextMarkInfo
    {
        public RemnantTextInputParam? TextInputParameter { get; set; }

        public UnitPoint Location { get; set; }
    }
}
