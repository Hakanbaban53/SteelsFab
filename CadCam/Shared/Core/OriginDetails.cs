using System;
using System.ComponentModel;
using System.Threading;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class OriginDetails : INotifyPropertyChanged
    {
        private PropertyChangedEventHandler? propertyChanged;

        private UnitPoint currentOriginPoint;

        private UnitPoint newOriginPoint;

        private UnitPoint CurrentOriginPointState
        {
            get => currentOriginPoint;
            set => currentOriginPoint = value;
        }

        private UnitPoint NewOriginPointState
        {
            get => newOriginPoint;
            set => newOriginPoint = value;
        }

        public bool PickOriginPoint { get; set; }

        public UnitPoint CurrentOriginPoint
        {
            get => CurrentOriginPointState;
            set
            {
                CurrentOriginPointState = value;
                OnPropertyChanged(nameof(CurrentOriginPoint));
            }
        }

        public UnitPoint NewOriginPoint
        {
            get => NewOriginPointState;
            set
            {
                NewOriginPointState = value;
                OnPropertyChanged(nameof(NewOriginPoint));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler? handler = propertyChanged;
                PropertyChangedEventHandler? previous;
                do
                {
                    previous = handler;
                    PropertyChangedEventHandler? combined = (PropertyChangedEventHandler?)Delegate.Combine(previous, value);
                    handler = Interlocked.CompareExchange(ref propertyChanged, combined, previous);
                }
                while ((object?)handler != previous);
            }
            remove
            {
                PropertyChangedEventHandler? handler = propertyChanged;
                PropertyChangedEventHandler? previous;
                do
                {
                    previous = handler;
                    PropertyChangedEventHandler? combined = (PropertyChangedEventHandler?)Delegate.Remove(previous, value);
                    handler = Interlocked.CompareExchange(ref propertyChanged, combined, previous);
                }
                while ((object?)handler != previous);
            }
        }

        public OriginDetails(UnitPoint origin)
        {
            CurrentOriginPoint = origin;
            NewOriginPoint = origin;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            propertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
