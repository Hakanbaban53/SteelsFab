using System;

namespace SteelsCAM.CadCam.CAM.Lead
{
    internal class LeadException : Exception
    {
        public LeadException()
        {
        }

        public LeadException(string string0)
            : base(string0)
        {
        }

        public LeadException(Exception exception0)
            : base((exception0 ?? throw new ArgumentNullException(nameof(exception0))).Message, exception0)
        {
        }

        public LeadException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
