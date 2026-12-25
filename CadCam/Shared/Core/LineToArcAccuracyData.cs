using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class LineToArcAccuracyData
    {
        [LocCategory("Accuracy")]
        [LocalizedDisplayName("Accuracy")]
        [LocalizedDescription("Specify_Accuracy_value")]
        [DefaultValue(25)]
        public double Accuracy { get; set; }
    }
}
