using System;

namespace SteelsCAM.CadCam.Shared.Rendering
{
    internal interface IBusyIndicator
    {
        bool IsBusy { get; set; }

        bool ShowElapsedTime { get; set; }

        event EventHandler OnCancel;

        void SetTitle(string text);

        void SetMessage(string text);

        void SetProgress(int percentCompleted);

        void Reset();

        void Cancel();
    }
}
