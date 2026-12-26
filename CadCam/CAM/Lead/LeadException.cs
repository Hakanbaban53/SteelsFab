using System;

namespace SteelsFab.CadCam.CAM.Lead
{
    /// <summary>A lead could not be created.</summary>
    public class LeadException : Exception
    {
        /// <summary>Creates the exception without a message.</summary>
        public LeadException()
        {
        }

        /// <summary>Creates the exception with a message.</summary>
        public LeadException(string message)
            : base(message)
        {
        }

        /// <summary>Creates the exception from its cause.</summary>
        public LeadException(Exception exception)
            : base((exception ?? throw new ArgumentNullException(nameof(exception))).Message, exception)
        {
        }

        /// <summary>Creates the exception with a message and its cause.</summary>
        public LeadException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
