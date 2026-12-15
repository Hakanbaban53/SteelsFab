using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Threading;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.Data;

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

	internal static CommonEnums.MessageBoxResult ShowMessage(Window owner, string text, string title = null,
		CommonEnums.MessageBoxButtons buttons = CommonEnums.MessageBoxButtons.Ok,
		CommonEnums.MessageBoxIcon icon = CommonEnums.MessageBoxIcon.None)
	{
		if (!Dispatcher.UIThread.CheckAccess())
			return Dispatcher.UIThread.Invoke(() => ShowMessage(owner, text, title, buttons, icon));

		var dialog = new FrmMessageBoxExtended(text, title ?? ProductIdentity.Name, buttons, icon);
		ApplyDialogResources(dialog);
		ShowAvaloniaDialog(owner, dialog);
		return dialog.Outcome;
	}

	public static void ShowAvaloniaDialog(Window owner, Window dialog)
	{
		if (owner is not { IsVisible: true }
			&& Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
		{
			owner = desktop.Windows.FirstOrDefault(window => window.IsActive && window.IsVisible) ?? desktop.MainWindow;
		}

		ShowOwnedAvaloniaDialog(owner is { IsVisible: true } ? owner : null, dialog);
	}

	internal static void ShowOwnedAvaloniaDialog(Window owner, Window dialog, bool allowHide = false)
	{
		var frame = new DispatcherFrame();
		void EndFrameOnClose(object sender, EventArgs e) => frame.Continue = false;
		void EndFrameOnHide(object sender, AvaloniaPropertyChangedEventArgs e)
		{
			if (e.Property == Window.IsVisibleProperty && !dialog.IsVisible)
				frame.Continue = false;
		}

		dialog.Closed += EndFrameOnClose;
		if (allowHide)
			dialog.PropertyChanged += EndFrameOnHide;
		try
		{
			if (owner == null)
			{
				dialog.Show();
				if (dialog.IsVisible)
					Dispatcher.UIThread.PushFrame(frame);
				return;
			}

			var completion = dialog.ShowDialog(owner);
			if (dialog.IsVisible && !completion.IsCompleted)
				Dispatcher.UIThread.PushFrame(frame);
			if (!allowHide || completion.IsCompleted)
				completion.GetAwaiter().GetResult();
		}
		finally
		{
			dialog.Closed -= EndFrameOnClose;
			if (allowHide)
				dialog.PropertyChanged -= EndFrameOnHide;
		}
	}
}
