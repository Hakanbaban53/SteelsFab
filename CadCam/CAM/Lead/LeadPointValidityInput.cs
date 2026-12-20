namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadPointValidityInput(bool bool_0)
    {
        public bool IsCheckIntersectionWithOtherShapes = bool_0;

        public bool? IsValid;

        public bool IsAllowedToContinue = true;

        public static LeadPointValidityInput DisableValidationConditions()
        {
            return new LeadPointValidityInput(bool_0: false);
        }

        public static LeadPointValidityInput EnableValidationConditions()
        {
            return new LeadPointValidityInput(bool_0: true);
        }
    }
}
