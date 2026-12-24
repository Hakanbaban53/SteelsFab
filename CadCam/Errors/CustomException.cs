using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Errors
{
    public class CustomException : Exception
    {
        /// <summary>The shapes the error is about.</summary>
        [field: CompilerGenerated]
        internal List<IDrawObject>? Shapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        internal CustomException(string string0, List<IDrawObject> list1)
            : base(string0)
        {
            Shapes = list1;
        }

        public CustomException(string string0)
            : base(string0)
        {
        }

        public CustomException()
        {
        }

        public CustomException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
