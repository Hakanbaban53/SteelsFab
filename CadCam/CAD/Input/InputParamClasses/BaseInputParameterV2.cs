using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;

public abstract class BaseInputParameterV2 : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler PropertyChanged;

	public abstract void UpdateOriginalObjects(List<IDrawObject> shapesToUpdate);

	public virtual void UpdateOriginalObjects(List<IDrawObject> shapesToUpdate, ICanvas iCurrentCanvas)
	{
	}

	protected void OnChange(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	protected void Notify(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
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
