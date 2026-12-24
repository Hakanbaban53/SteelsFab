using SteelsCAM.CadCam.Shared.Core;
using System;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Threading;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
{
    internal class UcDrawingPropertyInputControlBase : UserControl, INotifyPropertyChanged
    {
        public CommonEnums.EShape ShapeType { get; set; }
        public object? InputParameter { get; }

        public UcDrawingPropertyInputControlBase()
        {
        }

        public UcDrawingPropertyInputControlBase(object parameter)
        {
            InputParameter = parameter;
        }

        public new event PropertyChangedEventHandler? PropertyChanged;
        internal event Action<bool>? CompletionRequested;

        public void SetButtonEvents(UcButtonsControl buttons)
        {
            ArgumentNullException.ThrowIfNull(buttons);
            buttons.OnOkButtonClcik -= Accept;
            buttons.OnCancelButtonClcik -= Cancel;
            buttons.OnOkButtonClcik += Accept;
            buttons.OnCancelButtonClcik += Cancel;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected static void FocusControl(Control control, DispatcherPriority priority)
        {
            Dispatcher.UIThread.Post(() => control.Focus(), priority);
        }

        private void Accept()
        {
            CompletionRequested?.Invoke(true);
        }

        private void Cancel()
        {
            CompletionRequested?.Invoke(false);
        }
    }
}
