using System.Collections.Generic;

namespace SteelsCAM.CadCam.ExceptionHandling
{
    public class CCException
    {

        public static void ThrowException(string string_0, List<IDrawObject> list_0)
        {
            throw new CustomException(string_0, list_0);
        }
    }
}
