using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.CAM.Parts;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public class PdfExportPartInfos : INotifyPropertyChanged
{
	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private IPartInfo ipartInfo_0;

	public List<IDrawObject> DrawingShapes
	{
		get
		{
			List<IDrawObject> list = new List<IDrawObject>();
			list.Add(PartInfo.Part);
			return list;
		}
	}

	public string ShapeName => PartInfo.Title;

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public IPartInfo PartInfo
	{
		[CompilerGenerated]
		get
		{
			return ipartInfo_0;
		}
		[CompilerGenerated]
		set
		{
			ipartInfo_0 = value;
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

	public PdfExportPartInfos(IPartInfo ipartInfo_1)
	{
		PartInfo = ipartInfo_1;
	}

	public void OnPropertyChanged(string string_1)
	{
		if (propertyChangedEventHandler_0 != null)
		{
			propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_1));
		}
	}
}
