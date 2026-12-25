using SteelsFab.CadCam.CAM.Sheets;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Remnants
{
    internal class SaveRemnantInput
    {
        [field: CompilerGenerated]
        public string? Code
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string? UserData
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Width
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Height
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public StockUsedPortionInfo? UsedPortionInfo
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<RemnantTextMarkInfo>? RemnantMarkTextInfos
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
