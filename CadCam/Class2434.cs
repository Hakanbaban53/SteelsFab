using System;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows.Media;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using Shell32;

internal class Class2434 : INotifyPropertyChanged
{
	private FolderItem folderItem_0;

	private ImageSource imageSource_0;

	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	public FolderItem FolderItem_0
	{
		get
		{
			return folderItem_0;
		}
		set
		{
			folderItem_0 = value;
			method_0("FolderItem");
		}
	}

	public ImageSource ImageSource
	{
		get
		{
			return imageSource_0;
		}
		set
		{
			imageSource_0 = value;
			method_0("ImageSource");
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

	public Class2434(FolderItem folderItem_1)
	{
		FolderItem_0 = folderItem_1;
		ImageSource = smethod_0(folderItem_1);
	}

	private static ImageSource smethod_0(FolderItem folderItem_1)
	{
		if (folderItem_1.Path.Split('\\').LastOrDefault().ToLowerInvariant()
			.Equals("desktop"))
		{
			return ExtractIcons.GetDesktopIconImageSource();
		}
		string path = folderItem_1.Path;
		return ExtractIcons.GetIconImageSource(path, folderItem_1.IsLink, checkDirectory: true);
	}

	public void method_0(string string_0)
	{
		if (propertyChangedEventHandler_0 != null)
		{
			propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_0));
		}
	}
}
