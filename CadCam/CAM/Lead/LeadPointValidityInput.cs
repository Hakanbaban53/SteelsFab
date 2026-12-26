namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LeadPointValidityInput(bool checkIntersection)
    {
        public bool IsCheckIntersectionWithOtherShapes = checkIntersection;

        public bool? IsValid;

        public bool IsAllowedToContinue { get; set; } = true;

        public static LeadPointValidityInput DisableValidationConditions()
        {
            return new LeadPointValidityInput(checkIntersection: false);
        }

        public static LeadPointValidityInput EnableValidationConditions()
        {
            return new LeadPointValidityInput(checkIntersection: true);
        }
    }
}
