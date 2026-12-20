using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadFormulaOutput
    {
        [CompilerGenerated]
        private LeadMeasurement leadMeasurement_0;

        [CompilerGenerated]
        private LeadMeasurement leadMeasurement_1;

        public LeadMeasurement LeadIn
        {
            [CompilerGenerated]
            get
            {
                return leadMeasurement_0;
            }
            [CompilerGenerated]
            set
            {
                leadMeasurement_0 = value;
            }
        }

        public LeadMeasurement LeadOut
        {
            [CompilerGenerated]
            get
            {
                return leadMeasurement_1;
            }
            [CompilerGenerated]
            set
            {
                leadMeasurement_1 = value;
            }
        }
    }
}
