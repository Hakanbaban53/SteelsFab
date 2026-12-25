using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LeadMeasurement(double double2, double double3)
    {
        [field: CompilerGenerated]
        public double Length
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = double2;

        [field: CompilerGenerated]
        public double Radius
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = double3;
    }
}
