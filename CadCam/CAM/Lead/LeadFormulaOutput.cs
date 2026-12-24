using System.Diagnostics;

namespace SteelsCAM.CadCam.CAM.Lead
{
    internal class LeadFormulaOutput
    {
        // a formula only fills the sides it was asked for
        private LeadMeasurement? leadIn;
        private LeadMeasurement? leadOut;

        public LeadMeasurement LeadIn
        {
            get => leadIn ?? throw new UnreachableException("The formula has no lead-in.");
            set => leadIn = value;
        }

        public LeadMeasurement LeadOut
        {
            get => leadOut ?? throw new UnreachableException("The formula has no lead-out.");
            set => leadOut = value;
        }
    }
}
