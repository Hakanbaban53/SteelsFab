using System;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using Avalonia;
using Avalonia.Styling;
using SteelsCAM.Appearance;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms;

namespace SteelsCAM.CadCam;

public partial class DialogHelper
{
	public static T GetDialogInput<T>(T gparam_0, string string_0 = null) where T : class
	{
		FrmInputDialog frmInputDialog = new FrmInputDialog();
		frmInputDialog.SelectedObject = gparam_0;
		FrmInputDialog frmInputDialog2 = frmInputDialog;
		if (!string.IsNullOrEmpty(string_0))
		{
			frmInputDialog2.Title = string_0;
		}
		frmInputDialog2.ShowModal();
		if (frmInputDialog2.IsOkClicked)
		{
			return (T)frmInputDialog2.SelectedObject;
		}
		return null;
	}

	public static T GetDialogInputV2<T>(T gparam_0, bool bool_0 = true, string string_0 = null,
		Avalonia.Controls.Window owner = null) where T : class
	{
		var frmInputDialogV = new FrmInputDialogV2(gparam_0, bool_0, gparam_0 is NewSheetInputParam);
		ApplyDialogResources(frmInputDialogV, "frminputdialogv2");
		if (!string.IsNullOrEmpty(string_0))
		{
			frmInputDialogV.Title = string_0;
		}
		if (owner == null)
			ShowAvaloniaDialog(null, frmInputDialogV);
		else
			ShowOwnedAvaloniaDialog(owner, frmInputDialogV);
		return frmInputDialogV.Accepted ? gparam_0 : null;
	}

	internal static System.Windows.Forms.DialogResult ShowMessage(Avalonia.Controls.Window owner, string text, string title,
		System.Windows.Forms.MessageBoxButtons buttons, System.Windows.Forms.MessageBoxIcon icon)
	{
		var result = NativeDialogs.Show(owner.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero, text, title, buttons, icon);
		if (owner.IsVisible)
			owner.Activate();
		return result;
	}

	internal static void ShowWpfDialog(Avalonia.Controls.Window owner, System.Windows.Window dialog)
	{
		dialog.Owner = null;
		new System.Windows.Interop.WindowInteropHelper(dialog).Owner = owner.TryGetPlatformHandle().Handle;
		dialog.ShowDialog();
		if (owner.IsVisible)
			owner.Activate();
	}

	// The main window still supplies the native owner while its dialogs move to Avalonia.
	public static void ShowAvaloniaDialog(System.Windows.Window owner, Avalonia.Controls.Window dialog)
	{
		owner ??= ApplicationExtensions.BaseOwner;
		var ownerHandle = AttachAvaloniaOwner(owner, dialog);
		var frame = new DispatcherFrame();
		void EndFrameOnClose(object sender, EventArgs e) => frame.Continue = false;
		void EndFrameOnHide(object sender, AvaloniaPropertyChangedEventArgs e)
		{
			if (e.Property == Avalonia.Controls.Window.IsVisibleProperty && !dialog.IsVisible)
				frame.Continue = false;
		}
		dialog.Closed += EndFrameOnClose;
		dialog.PropertyChanged += EndFrameOnHide;

		bool restoreOwner = !EnableWindow(ownerHandle, false);
		try
		{
			dialog.Show();
			if (dialog.IsVisible)
				System.Windows.Threading.Dispatcher.PushFrame(frame);
		}
		finally
		{
			dialog.Closed -= EndFrameOnClose;
			dialog.PropertyChanged -= EndFrameOnHide;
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

	internal static void ShowOwnedAvaloniaDialog(Avalonia.Controls.Window owner, Avalonia.Controls.Window dialog)
	{
		var frame = new DispatcherFrame();
		dialog.Closed += (_, _) => frame.Continue = false;
		var completion = dialog.ShowDialog(owner);
		if (!completion.IsCompleted)
			System.Windows.Threading.Dispatcher.PushFrame(frame);
		completion.GetAwaiter().GetResult();
	}

	private static nint AttachAvaloniaOwner(System.Windows.Window owner, Avalonia.Controls.Window window)
	{
		var ownerHandle = new System.Windows.Interop.WindowInteropHelper(owner).Handle;
		SetWindowLongPtr(window.TryGetPlatformHandle().Handle, -8, ownerHandle); // GWLP_HWNDPARENT
		if (window.WindowStartupLocation == Avalonia.Controls.WindowStartupLocation.CenterOwner)
		{
			void CenterOnOwner(object sender, EventArgs e)
			{
				window.Opened -= CenterOnOwner;
				var center = owner.PointToScreen(new System.Windows.Point(owner.ActualWidth / 2, owner.ActualHeight / 2));
				window.Position = new PixelPoint((int)(center.X - window.Bounds.Width * window.RenderScaling / 2),
					(int)(center.Y - window.Bounds.Height * window.RenderScaling / 2));
			}
			window.Opened += CenterOnOwner;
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

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
	private static extern nint SetWindowLongPtr(nint window, int index, nint value);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnableWindow(nint window, [MarshalAs(UnmanagedType.Bool)] bool enable);
}
