using SteelsFab.CadCam.Errors;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.ExceptionHandling
{
    internal static class CCException
    {

        public static void ThrowException(string string0, List<IDrawObject> list0)
        {
            throw new CustomException(string0, list0);
        }
    }
}
