namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LeadPointValidityInput(bool bool0)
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
