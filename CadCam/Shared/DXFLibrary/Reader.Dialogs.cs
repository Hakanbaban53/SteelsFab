using System;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public partial class Reader
    {
        partial void ReportReadError(Exception error)
        {
            ExceptionHelper.LogError(error);
        }
    }
}
