using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SteelsFab.CadCam.CAD.Input.InputParamClasses
{
    internal abstract class ShapeEditInputParameters : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public abstract void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate);

        public virtual void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate, ICanvas iCurrentCanvas)
        {
        }

        protected void OnChange(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected void Notify(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void NotifyAll()
        {
            foreach (string item in from _ in GetType().GetProperties()
                                    select _.Name)
            {
                Notify(item);
            }
        }
    }
}
