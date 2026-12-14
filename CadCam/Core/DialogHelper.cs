using System;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using Avalonia;
using Avalonia.Styling;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms;

namespace SteelsCAM.CadCam;

public partial class DialogHelper
{
	public static T GetDialogInput<T>(T gparam_0, string string_0 = null) where T : class
	{
		FrmInputDialog frmInputDialog = new FrmInputDialog();
		frmInputDialog.PropInputDialog.SelectedObject = gparam_0;
		FrmInputDialog frmInputDialog2 = frmInputDialog;
		if (!string.IsNullOrEmpty(string_0))
		{
			frmInputDialog2.Title = string_0;
		}
		frmInputDialog2.ShowDialog();
		if (frmInputDialog2.IsOkClicked)
		{
			return (T)frmInputDialog2.PropInputDialog.SelectedObject;
		}
		return null;
	}

	public static T GetDialogInputV2<T>(T gparam_0, bool bool_0 = true, string string_0 = null) where T : class
	{
		FrmInputDialogV2 frmInputDialogV = new FrmInputDialogV2(gparam_0, bool_0);
		if (!string.IsNullOrEmpty(string_0))
		{
			frmInputDialogV.Title = string_0;
		}
		if (frmInputDialogV.ShowDialog() == true)
		{
			return (T)frmInputDialogV.SelectedObject;
		}
		return null;
	}

	// The main window still supplies the native owner while its dialogs move to Avalonia.
	public static void ShowAvaloniaDialog(System.Windows.Window owner, Avalonia.Controls.Window dialog)
	{
		owner ??= ApplicationExtensions.BaseOwner;
		var ownerHandle = AttachAvaloniaOwner(owner, dialog);
		var frame = new DispatcherFrame();
		dialog.Closed += (_, _) => frame.Continue = false;

		bool restoreOwner = !EnableWindow(ownerHandle, false);
		try
		{
			dialog.Show();
			if (dialog.IsVisible)
				System.Windows.Threading.Dispatcher.PushFrame(frame);
		}
		finally
		{
			if (restoreOwner)
				EnableWindow(ownerHandle, true);
			owner.Activate();
		}
	}

	internal static void ShowAvaloniaWindow(System.Windows.Window owner, Avalonia.Controls.Window window)
	{
		owner ??= ApplicationExtensions.BaseOwner;
		if (owner != null)
		{
			AttachAvaloniaOwner(owner, window);
			void CloseWindow(object sender, EventArgs args) => window.Close();
			owner.Closed += CloseWindow;
			window.Closed += (_, _) => owner.Closed -= CloseWindow;
		}
		window.Show();
	}

	private static nint AttachAvaloniaOwner(System.Windows.Window owner, Avalonia.Controls.Window window)
	{
		var ownerHandle = new System.Windows.Interop.WindowInteropHelper(owner).Handle;
		SetWindowLongPtr(window.TryGetPlatformHandle().Handle, -8, ownerHandle); // GWLP_HWNDPARENT
		if (window.WindowStartupLocation == Avalonia.Controls.WindowStartupLocation.CenterOwner)
		{
			window.Opened += (_, _) =>
			{
				var center = owner.PointToScreen(new System.Windows.Point(owner.ActualWidth / 2, owner.ActualHeight / 2));
				window.Position = new PixelPoint((int)(center.X - window.Bounds.Width * window.RenderScaling / 2),
					(int)(center.Y - window.Bounds.Height * window.RenderScaling / 2));
			};
		}
		return ownerHandle;
	}

	public static void ApplyDialogResources(Avalonia.Controls.Window window, string section)
	{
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

	internal static void ApplyThemeResources(Avalonia.Controls.Control control, Func<string, object> findResource = null)
	{
		findResource ??= System.Windows.Application.Current.TryFindResource;
		foreach (string key in new[] { "ThemeSurface", "ThemeRaised", "ThemeText", "ThemeMuted",
			"ThemeBorder", "ThemeHover", "ThemeSelected", "ThemeAccent", "ThemeAccentFill", "ThemeDisabled", "ThemeInput",
			"ThemeWindow", "ThemeSheet", "ThemePreviewSheet", "ThemeCanvas", "ThemeSuccess", "ThemeDanger", "ThemeWarning", "ThemeOnAccent" })
		{
			if (findResource(key) is System.Windows.Media.SolidColorBrush brush)
			{
				var color = brush.Color;
				control.Resources[key] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromArgb(color.A, color.R, color.G, color.B));
			}
		}
	}

	internal static void ReportInvalidNumber(Avalonia.Controls.TextBox input)
	{
		input.Classes.Set("invalid", true);
		Avalonia.Controls.ToolTip.SetTip(input, CommonFunction.GetUIMessage("INVALID_PROPERTY_VALUE_MESSAGE"));
		input.Focus();
		input.SelectAll();
	}

	internal static void ClearInvalidNumber(Avalonia.Controls.TextBox input)
	{
		input.Classes.Set("invalid", false);
		Avalonia.Controls.ToolTip.SetTip(input, null);
	}

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
	private static extern nint SetWindowLongPtr(nint window, int index, nint value);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnableWindow(nint window, [MarshalAs(UnmanagedType.Bool)] bool enable);
}
