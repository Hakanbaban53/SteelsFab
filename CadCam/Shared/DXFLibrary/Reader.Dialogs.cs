using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal partial class Reader
    {
        static partial void ReportReadError(Exception error)
        {
            ExceptionHelper.LogError(error);
        }
    }
}
