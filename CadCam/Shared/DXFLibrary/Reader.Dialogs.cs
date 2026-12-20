using System;
using Avalonia.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Command;

namespace DXFLibrary
{
    public partial class Reader
    {
        static partial void ReportInvalidFormat()
        {
            Dispatcher.UIThread.Post(() =>
            Common.ShowMessage(CommonFunction.GetUIMessage("Input_String_Was_Not_In_Correct_Format"), "DXF_FILE_IMPORT"),
            DispatcherPriority.Background);
        }

        static partial void ReportReadError(Exception error)
        {
            ExceptionHelper.LogError(error);
        }
    }
}
