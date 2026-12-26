using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Errors
{
    /// <summary>An error raised by drawing or nesting operations.</summary>
    public class CustomException : Exception
    {
        /// <summary>The shapes the error is about.</summary>
        internal List<IDrawObject>? Shapes { get; set; }

        internal CustomException(string string0, List<IDrawObject> shapes)
            : base(string0)
        {
            Shapes = shapes;
        }

        /// <summary>Creates the exception with a message.</summary>
        public CustomException(string string0)
            : base(string0)
        {
        }

        /// <summary>Creates the exception without a message.</summary>
        public CustomException()
        {
        }

        /// <summary>Creates the exception with a message and its cause.</summary>
        public CustomException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
