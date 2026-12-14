using System;
using System.Globalization;
using System.Windows.Data;

namespace SteelsCAM.CadCam.Converters;

public class PartSizeToString : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Format(value, parameter == null || bool.Parse(parameter as string));
	}

	internal static string Format(object value, bool brackets)
	{
		if (value is CAMShapeTool cAMShapeTool && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
		{
			if (brackets)
			{
				return $"[{Math.Round(cAMShapeTool.BoundingBox.Width, 2).ToString()} X {Math.Round(cAMShapeTool.BoundingBox.Height, 2).ToString()}]";
			}
			return $"{Math.Round(cAMShapeTool.BoundingBox.Width, 2).ToString()} X {Math.Round(cAMShapeTool.BoundingBox.Height, 2).ToString()}";
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value as CAMShapeTool;
	}
}
