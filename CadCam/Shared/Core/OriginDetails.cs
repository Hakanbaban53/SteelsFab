using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;

namespace SteelsCAM.CadCam
{
    public class OriginDetails : INotifyPropertyChanged
    {
        private PropertyChangedEventHandler propertyChangedEventHandler_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        [CompilerGenerated]
        private bool bool_0;

        private UnitPoint _CurrentOriginPoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }

        private UnitPoint _NewOriginPoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_1;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_1 = value;
            }
        }

        public bool PickOriginPoint
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public UnitPoint CurrentOriginPoint
        {
            get
            {
                return _CurrentOriginPoint;
            }
            set
            {
                _CurrentOriginPoint = value;
                OnPropertyChanged("CurrentOriginPoint");
            }
        }

        public UnitPoint NewOriginPoint
        {
            get
            {
                return _NewOriginPoint;
            }
            set
            {
                _NewOriginPoint = value;
                OnPropertyChanged("NewOriginPoint");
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

        public OriginDetails(UnitPoint unitPoint_2)
        {
            CurrentOriginPoint = unitPoint_2;
            NewOriginPoint = unitPoint_2;
        }

        protected void OnPropertyChanged(string string_0)
        {
            if (propertyChangedEventHandler_0 != null)
            {
                propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_0));
            }
        }
    }
}
