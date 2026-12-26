using System;

namespace SteelsFab.CadCam.Errors
{
    /// <summary>Shapes could not be distributed into quadrants.</summary>
    public class QuadrantDistributionException : Exception
    {
        /// <summary>Creates the exception without a message.</summary>
        public QuadrantDistributionException()
        {
        }

        /// <summary>Creates the exception with a message.</summary>
        public QuadrantDistributionException(string message)
            : base(message)
        {
        }

        /// <summary>Creates the exception from its cause.</summary>
        public QuadrantDistributionException(Exception exception)
            : base((exception ?? throw new ArgumentNullException(nameof(exception))).Message, exception)
        {
        }

        /// <summary>Creates the exception with a message and its cause.</summary>
        public QuadrantDistributionException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
