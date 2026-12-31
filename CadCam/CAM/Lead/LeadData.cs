using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LeadData
    {
        public LeadPoint? LeadPoint { get; set; }

        public IDrawObject? OriginalDrawObject => LeadPoint?.OriginalDrawObject;

        public BevelCuttingType Type => (LeadPoint ?? throw new UnreachableException("LeadPoint has no value.")).Type;
    }
}
