using System;
using System.ComponentModel;
using System.Linq;
using System.Threading;

namespace SteelsCAM.CadCam.DrawingHelperForms
{
    public abstract class BaseInputParam<T>(T gparam0) : INotifyPropertyChanged
    {
        protected T shapeParam = gparam0;

        private PropertyChangedEventHandler? propertyChangedEventHandler_0;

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

        public void NotifyAll()
        {
            foreach (string item in from propertyInfo_0 in GetType().GetProperties()
                                    select propertyInfo_0.Name)
            {
                Notify(item);
            }
        }

        public IShapeParameter? GetUpdatedParameter()
        {
            return (IShapeParameter?)(object?)shapeParam;
        }

        protected void Notify(string string0)
        {
            propertyChangedEventHandler_0?.Invoke(this, new PropertyChangedEventArgs(string0));
        }

    }
}
