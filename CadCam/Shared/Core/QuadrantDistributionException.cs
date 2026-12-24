using System;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class QuadrantDistributionException : Exception
    {
        public QuadrantDistributionException()
        {
        }

        public QuadrantDistributionException(string string0)
            : base(string0)
        {
        }

        public QuadrantDistributionException(Exception exception0)
            : base((exception0 ?? throw new ArgumentNullException(nameof(exception0))).Message, exception0)
        {
        }

        public QuadrantDistributionException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
