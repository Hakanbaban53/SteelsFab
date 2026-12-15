using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Styling;
using Avalonia.Threading;
using SteelsCAM.Appearance;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using WinForms = System.Windows.Forms;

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

	internal static WinForms.DialogResult ShowMessage(Avalonia.Controls.Window owner, string text, string title,
		WinForms.MessageBoxButtons buttons, WinForms.MessageBoxIcon icon)
	{
		if (!Dispatcher.UIThread.CheckAccess())
			return Dispatcher.UIThread.Invoke(() => ShowMessage(owner, text, title, buttons, icon));

		CommonEnums.MessageBoxButtons? dialogButtons = buttons switch
		{
			WinForms.MessageBoxButtons.OK => CommonEnums.MessageBoxButtons.Ok,
			WinForms.MessageBoxButtons.OKCancel => CommonEnums.MessageBoxButtons.OkCancel,
			WinForms.MessageBoxButtons.YesNo => CommonEnums.MessageBoxButtons.YesNo,
			WinForms.MessageBoxButtons.YesNoCancel => CommonEnums.MessageBoxButtons.YesNoCancel,
			_ => null
		};
		if (dialogButtons == null)
			return NativeDialogs.Show(owner.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero, text, title, buttons, icon);

		var dialogIcon = icon switch
		{
			WinForms.MessageBoxIcon.Information => CommonEnums.MessageBoxIcon.Information,
			WinForms.MessageBoxIcon.Question => CommonEnums.MessageBoxIcon.Question,
			WinForms.MessageBoxIcon.Warning => CommonEnums.MessageBoxIcon.Warning,
			WinForms.MessageBoxIcon.Error => CommonEnums.MessageBoxIcon.Error,
			_ => CommonEnums.MessageBoxIcon.None
		};
		var dialog = new FrmMessageBoxExtended(text, title, dialogButtons.Value, dialogIcon);
		ApplyDialogResources(dialog);
		if (owner.IsVisible)
			ShowOwnedAvaloniaDialog(owner, dialog);
		else
			ShowAvaloniaDialog(null, dialog);

		return dialog.Outcome switch
		{
			CommonEnums.MessageBoxResult.Ok => WinForms.DialogResult.OK,
			CommonEnums.MessageBoxResult.Yes => WinForms.DialogResult.Yes,
			CommonEnums.MessageBoxResult.No => WinForms.DialogResult.No,
			_ => WinForms.DialogResult.Cancel
		};
	}

	internal static Task<string> SelectDirectoryAsync(Avalonia.Controls.Window owner, string title,
		string initialDirectory, bool allowNewFolder = true)
	{
		var dialog = new FolderSelectionDialog(title, initialDirectory, allowNewFolder);
		return dialog.ShowDialog<string>(owner);
	}

	internal static void ShowWpfDialog(Avalonia.Controls.Window owner, System.Windows.Window dialog)
	{
		dialog.Owner = null;
		new System.Windows.Interop.WindowInteropHelper(dialog).Owner = owner.TryGetPlatformHandle().Handle;
		dialog.ShowDialog();
		if (owner.IsVisible)
			owner.Activate();
	}

	public static void ShowAvaloniaDialog(System.Windows.Window owner, Avalonia.Controls.Window dialog)
	{
		if (owner == null && ApplicationExtensions.BaseOwner is { IsVisible: true } main)
		{
			ShowOwnedAvaloniaDialog(main, dialog);
			return;
		}
		var ownerHandle = owner == null ? IntPtr.Zero : AttachAvaloniaOwner(owner, dialog);
		var frame = new DispatcherFrame();
		void EndFrameOnClose(object sender, EventArgs e) => frame.Continue = false;
		void EndFrameOnHide(object sender, AvaloniaPropertyChangedEventArgs e)
		{
			if (e.Property == Avalonia.Controls.Window.IsVisibleProperty && !dialog.IsVisible)
				frame.Continue = false;
		}
		dialog.Closed += EndFrameOnClose;
		dialog.PropertyChanged += EndFrameOnHide;

		bool restoreOwner = ownerHandle != IntPtr.Zero && !EnableWindow(ownerHandle, false);
		try
		{
			dialog.Show();
			if (dialog.IsVisible)
				Dispatcher.UIThread.PushFrame(frame);
		}
		finally
		{
			dialog.Closed -= EndFrameOnClose;
			dialog.PropertyChanged -= EndFrameOnHide;
			if (restoreOwner)
				EnableWindow(ownerHandle, true);
			owner?.Activate();
		}
	}

	internal static void ShowAvaloniaWindow(System.Windows.Window owner, Avalonia.Controls.Window window)
	{
		if (owner == null && ApplicationExtensions.BaseOwner is { IsVisible: true } main)
		{
			window.Show(main);
			return;
		}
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
		void EndFrameOnClose(object sender, EventArgs e) => frame.Continue = false;
		dialog.Closed += EndFrameOnClose;
		try
		{
			var completion = dialog.ShowDialog(owner);
			if (!completion.IsCompleted)
				Dispatcher.UIThread.PushFrame(frame);
			completion.GetAwaiter().GetResult();
		}
		finally
		{
			dialog.Closed -= EndFrameOnClose;
		}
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

	public static void ApplyDialogResources(Avalonia.Controls.Window window, string section = null)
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
