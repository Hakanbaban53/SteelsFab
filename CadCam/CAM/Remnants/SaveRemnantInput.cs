using SteelsFab.CadCam.CAM.Sheets;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Remnants
{
    internal class SaveRemnantInput
    {
        public string? Code { get; set; }

        public string? UserData { get; set; }

        public double Width { get; set; }

        public double Height { get; set; }

        public StockUsedPortionInfo? UsedPortionInfo { get; set; }

        public List<RemnantTextMarkInfo>? RemnantMarkTextInfos { get; set; }
    }
}
