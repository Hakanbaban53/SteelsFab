using System;

namespace SteelsCAM.CadCam.CAM.Lead
{
    /// <summary>A lead could not be created.</summary>
    public class LeadException : Exception
    {
        /// <summary>Creates the exception without a message.</summary>
        public LeadException()
        {
        }

        /// <summary>Creates the exception with a message.</summary>
        public LeadException(string string0)
            : base(string0)
        {
        }

        /// <summary>Creates the exception from its cause.</summary>
        public LeadException(Exception exception0)
            : base((exception0 ?? throw new ArgumentNullException(nameof(exception0))).Message, exception0)
        {
        }

        /// <summary>Creates the exception with a message and its cause.</summary>
        public LeadException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
