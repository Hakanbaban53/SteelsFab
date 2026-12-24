using SteelsCAM.CadCam.Errors;
using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.Shared.ExceptionHandling
{
    internal static class CCException
    {

        public static void ThrowException(string string0, List<IDrawObject> list0)
        {
            throw new CustomException(string0, list0);
        }
    }
}
