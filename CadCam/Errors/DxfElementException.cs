using System;

namespace SteelsFab.CadCam.Errors
{
    /// <summary>A DXF element could not be processed.</summary>
    public class DxfElementException : Exception
    {
        /// <summary>Creates the exception without a message.</summary>
        public DxfElementException()
            : base("Please contact customer service.")
        {
        }

        /// <summary>Creates the exception with a message.</summary>
        public DxfElementException(string message) : base(message)
        {
        }

        /// <summary>Creates the exception with a message and its cause.</summary>
        public DxfElementException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
