using System;

namespace SteelsCAM.CadCam.CAM.Lead
{
    internal class LeadPointFailedException : LeadException
    {
        public LeadPointFailedException()
        {
        }

        public LeadPointFailedException(Exception exception0)
            : base(exception0)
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
