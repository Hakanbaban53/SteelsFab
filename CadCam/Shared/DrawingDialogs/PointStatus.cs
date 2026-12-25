using System;
using System.ComponentModel;
using System.Threading;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class PointStatus : INotifyPropertyChanged
    {
        private CommandEnums.InputPropertyStatus inputPropertyStatus_0;

        private CommandEnums.InputPropertyStatus inputPropertyStatus_1;

        private PropertyChangedEventHandler? propertyChangedEventHandler_0;

        public CommandEnums.InputPropertyStatus XStatus
        {
            get => inputPropertyStatus_0;
            set
            {
                inputPropertyStatus_0 = value;
                OnPropertyChanged("XStatus");
            }
        }

        public CommandEnums.InputPropertyStatus YStatus
        {
            get => inputPropertyStatus_1;
            set
            {
                inputPropertyStatus_1 = value;
                OnPropertyChanged("YStatus");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler? propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler? propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler? value2 = (PropertyChangedEventHandler?)Delegate.Combine(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object?)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
            remove
            {
                PropertyChangedEventHandler? propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler? propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler? value2 = (PropertyChangedEventHandler?)Delegate.Remove(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object?)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
        }

        public PointStatus()
        {
            Reset();
        }

        public PointStatus(CommandEnums.InputPropertyStatus inputPropertyStatus2, CommandEnums.InputPropertyStatus inputPropertyStatus3)
        {
            XStatus = inputPropertyStatus2;
            YStatus = inputPropertyStatus3;
        }

        protected void OnPropertyChanged(string string0)
        {
            propertyChangedEventHandler_0?.Invoke(this, new PropertyChangedEventArgs(string0));
        }

        public void Reset()
        {
            XStatus = CommandEnums.InputPropertyStatus.Unlocked;
            YStatus = CommandEnums.InputPropertyStatus.Unlocked;
        }
    }
}
