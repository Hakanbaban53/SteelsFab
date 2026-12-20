using System;
using Avalonia.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Command;

namespace DXFLibrary
{
    public partial class Reader
    {
        static partial void ReportReadError(Exception error)
        {
            ExceptionHelper.LogError(error);
        }
    }
}
