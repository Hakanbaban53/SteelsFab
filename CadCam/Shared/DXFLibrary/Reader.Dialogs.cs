using System;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    public partial class Reader
    {
        static partial void ReportReadError(Exception error)
        {
            ExceptionHelper.LogError(error);
        }
    }
}
