namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadPointValidityInput
    {
        public bool IsCheckIntersectionWithOtherShapes = true;

        public bool? IsValid;

        public bool IsAllowedToContinue = true;

        public LeadPointValidityInput(bool bool_0)
        {
            IsCheckIntersectionWithOtherShapes = bool_0;
        }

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
