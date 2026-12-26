using SteelsFab.CadCam.Shared.Core;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Threading;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base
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

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected static void FocusControl(Control control, DispatcherPriority priority)
        {
            Dispatcher.UIThread.Post(() => control.Focus(), priority);
        }
    }
}
