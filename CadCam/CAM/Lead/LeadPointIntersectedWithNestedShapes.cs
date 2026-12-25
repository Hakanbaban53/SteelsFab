namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LeadPointIntersectedWithNestedShapes : LeadException
    {
        public LeadPointIntersectedWithNestedShapes(string message) : base(message)
        {
        }

        public LeadPointIntersectedWithNestedShapes(string message, System.Exception innerException) : base(message, innerException)
        {
        }

        public LeadPointIntersectedWithNestedShapes()
        {
        }
    }
}
