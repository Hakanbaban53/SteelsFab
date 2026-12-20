using System;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadException : Exception
    {
        public LeadException()
        {
        }

        public LeadException(string string_0)
            : base(string_0)
        {
        }

        public LeadException(Exception exception_0)
            : base(exception_0.Message, exception_0)
        {
        }
    }
}
