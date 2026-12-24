using System;

namespace SteelsCAM.CadCam.Errors
{
    /// <summary>Shapes could not be distributed into quadrants.</summary>
    public class QuadrantDistributionException : Exception
    {
        /// <summary>Creates the exception without a message.</summary>
        public QuadrantDistributionException()
        {
        }

        /// <summary>Creates the exception with a message.</summary>
        public QuadrantDistributionException(string string0)
            : base(string0)
        {
        }

        /// <summary>Creates the exception from its cause.</summary>
        public QuadrantDistributionException(Exception exception0)
            : base((exception0 ?? throw new ArgumentNullException(nameof(exception0))).Message, exception0)
        {
        }

        /// <summary>Creates the exception with a message and its cause.</summary>
        public QuadrantDistributionException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
