using System;
using System.ComponentModel;
using System.Threading;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class OriginDetails : INotifyPropertyChanged
    {
        private PropertyChangedEventHandler? propertyChangedEventHandler_0;

        private UnitPoint unitPoint_0;

        private UnitPoint unitPoint_1;

        private UnitPoint CurrentOriginPointState
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        private UnitPoint NewOriginPointState
        {
            get => unitPoint_1;
            set => unitPoint_1 = value;
        }

        public bool PickOriginPoint { get; set; }

        public UnitPoint CurrentOriginPoint
        {
            get => CurrentOriginPointState;
            set
            {
                CurrentOriginPointState = value;
                OnPropertyChanged("CurrentOriginPoint");
            }
        }

        public UnitPoint NewOriginPoint
        {
            get => NewOriginPointState;
            set
            {
                NewOriginPointState = value;
                OnPropertyChanged("NewOriginPoint");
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

        public OriginDetails(UnitPoint unitPoint2)
        {
            CurrentOriginPoint = unitPoint2;
            NewOriginPoint = unitPoint2;
        }

        protected void OnPropertyChanged(string string0)
        {
            propertyChangedEventHandler_0?.Invoke(this, new PropertyChangedEventArgs(string0));
        }
    }
}
