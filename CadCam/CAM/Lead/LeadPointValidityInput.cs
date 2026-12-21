namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadPointValidityInput(bool bool0)
    {
        public bool IsCheckIntersectionWithOtherShapes = bool0;

        public bool? IsValid;

        public bool IsAllowedToContinue { get; set; } = true;

        public static LeadPointValidityInput DisableValidationConditions()
        {
            return new LeadPointValidityInput(bool0: false);
        }

        public static LeadPointValidityInput EnableValidationConditions()
        {
            return new LeadPointValidityInput(bool0: true);
        }
    }
}
