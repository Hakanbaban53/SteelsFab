using System;

namespace SteelsCAM.CadCam
{
    public class QuadrantDistributionException : Exception
    {
        public QuadrantDistributionException()
        {
        }

        public QuadrantDistributionException(string string_0)
            : base(string_0)
        {
        }

        public QuadrantDistributionException(Exception exception_0)
            : base(exception_0.Message, exception_0)
        {
        }
    }
}
