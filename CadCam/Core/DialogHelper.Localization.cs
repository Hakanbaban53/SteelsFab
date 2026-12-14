using System.Globalization;
using Avalonia.Controls;
using SteelsCAM.Data;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam;

public partial class DialogHelper
{
	internal static void ApplyLocalizedResources(Control control, string section)
	{
		foreach (var entry in LocalizedText.GetSection("Wpf." + section, CultureInfo.CurrentUICulture))
			control.Resources[entry.Key] = entry.Value.Replace("%PRODUCT%", ProductIdentity.Name);
	}
}
