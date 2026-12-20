using System;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadPointFailedException : LeadException
    {
        public LeadPointFailedException()
        {
        }

        public LeadPointFailedException(Exception exception_0)
            : base(exception_0)
        {
        }
    }
}
