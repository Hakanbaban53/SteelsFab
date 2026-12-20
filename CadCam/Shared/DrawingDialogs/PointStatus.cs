using System;
using System.ComponentModel;
using System.Threading;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public class PointStatus : INotifyPropertyChanged
    {
        private CommandEnums.InputPropertyStatus inputPropertyStatus_0;

        private CommandEnums.InputPropertyStatus inputPropertyStatus_1;

        private PropertyChangedEventHandler propertyChangedEventHandler_0;

        public CommandEnums.InputPropertyStatus XStatus
        {
            get
            {
                return inputPropertyStatus_0;
            }
            set
            {
                inputPropertyStatus_0 = value;
                OnPropertyChanged("XStatus");
            }
        }

        public CommandEnums.InputPropertyStatus YStatus
        {
            get
            {
                return inputPropertyStatus_1;
            }
            set
            {
                inputPropertyStatus_1 = value;
                OnPropertyChanged("YStatus");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
            remove
            {
                PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
        }

        public PointStatus()
        {
            Reset();
        }

        public PointStatus(CommandEnums.InputPropertyStatus inputPropertyStatus_2, CommandEnums.InputPropertyStatus inputPropertyStatus_3)
        {
            XStatus = inputPropertyStatus_2;
            YStatus = inputPropertyStatus_3;
        }

        protected void OnPropertyChanged(string string_0)
        {
            if (propertyChangedEventHandler_0 != null)
            {
                propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_0));
            }
        }

        public void Reset()
        {
            XStatus = CommandEnums.InputPropertyStatus.Unlocked;
            YStatus = CommandEnums.InputPropertyStatus.Unlocked;
        }
    }
}
