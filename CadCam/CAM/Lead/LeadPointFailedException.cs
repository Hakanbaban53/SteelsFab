using System;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LeadPointFailedException : LeadException
    {
        public LeadPointFailedException()
        {
        }

        public LeadPointFailedException(Exception exception)
            : base(exception)
        {
        }

        public LeadPointFailedException(string message) : base(message)
        {
        }

        public LeadPointFailedException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
