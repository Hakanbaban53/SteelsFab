using System;

namespace SteelsCAM.CadCam.Errors
{
    public class DxfElementException : Exception
    {
        public DxfElementException()
            : base("Please contact customer service.")
        {
        }

        public DxfElementException(string message) : base(message)
        {
        }

        public DxfElementException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
