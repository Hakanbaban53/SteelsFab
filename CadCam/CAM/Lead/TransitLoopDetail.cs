using SteelsFab.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class TransitLoopDetail
    {
        [field: CompilerGenerated]
        public required IDrawObject CurrentObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required IDrawObject NextObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required LoopSetting LoopSetting
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
