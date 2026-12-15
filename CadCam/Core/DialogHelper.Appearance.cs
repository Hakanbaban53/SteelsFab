using System;
using Avalonia.Controls;
using Avalonia.Styling;

namespace SteelsCAM.CadCam;

public partial class DialogHelper
{
	public static void ApplyDialogResources(Window window, string section = null)
	{
		if (section != null)
			ApplyLocalizedResources(window, section);

		void ApplyTheme(object sender, EventArgs args)
		{
			window.RequestedThemeVariant = AppTheme.IsDark ? ThemeVariant.Dark : ThemeVariant.Light;
			ApplyThemeResources(window);
		}
		ApplyTheme(null, EventArgs.Empty);
		AppTheme.Changed += ApplyTheme;
		window.Closed += (_, _) => AppTheme.Changed -= ApplyTheme;
	}

	internal static void ApplyThemeResources(Control control) => AppTheme.ApplyResources(control);
}
