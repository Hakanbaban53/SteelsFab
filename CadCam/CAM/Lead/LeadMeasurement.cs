using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadMeasurement
    {
        [field: CompilerGenerated]
        public double Length
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Radius
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public LeadMeasurement(double double2, double double3)
        {
            Length = double2;
            Radius = double3;
        }
    }
}
