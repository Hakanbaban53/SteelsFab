using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Bevel
{
    internal class BevelSetting
    {
        public double WorkDistance { get; set; } = 3.0;

        public double CuttingAmperage { get; set; }

        public bool HeightControl { get; set; } = true;

        public List<BevelCuttingType> BevelCuttingSequence { get; set; } = [
            BevelCuttingType.Bottom,
            BevelCuttingType.Side,
            BevelCuttingType.Top
        ];

        public static BevelSetting DefaultSetting()
        {
            BevelSetting bevelSetting = new()
            {
                WorkDistance = 3.0,
                CuttingAmperage = 0.0,
                HeightControl = true
            };
            return bevelSetting;
        }
    }
}
