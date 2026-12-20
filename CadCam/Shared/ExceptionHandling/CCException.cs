using System.Collections.Generic;

namespace SteelsCAM.CadCam.ExceptionHandling
{
    public static class CCException
    {

        public static void ThrowException(string string0, List<IDrawObject> list0)
        {
            throw new CustomException(string0, list0);
        }
    }
}
