using SteelsCAM.CadCam.Shared.Core;
using System;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal partial class Reader
    {
        static partial void ReportReadError(Exception error)
        {
            ExceptionHelper.LogError(error);
        }
    }
}
