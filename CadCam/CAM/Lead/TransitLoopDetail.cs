using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class TransitLoopDetail
    {
        public required IDrawObject CurrentObject { get; set; }

        public required IDrawObject NextObject { get; set; }

        public required LoopSetting LoopSetting { get; set; }
    }
}
