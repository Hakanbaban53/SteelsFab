using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Data;
using Shell32;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

[ValueConversion(typeof(string), typeof(bool))]
public class Shell32HeaderToImageConverter : IValueConverter
{
	public static Shell32HeaderToImageConverter Instance = new Shell32HeaderToImageConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (((FolderItem)value).Path.Split('\\').LastOrDefault().ToLowerInvariant()
			.Equals("desktop"))
		{
			return ExtractIcons.GetDesktopIconImageSource();
		}
		FolderItem folderItem = (FolderItem)value;
		return ExtractIcons.GetIconImageSource(folderItem.Path, folderItem.IsLink, checkDirectory: true);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException("Cannot convert back");
	}
}

public sealed class ShellFileIconConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
		value is string file ? ShellIconCache.GetFileTypeIcon(Path.GetExtension(file)) : ExtractIcons.GetUnknownIconImageSource();

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
		throw new NotSupportedException();
}
