using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.WindowControlBox;

public static class WindowControlBox
{
	private static class Class2335
	{
		[DllImport("user32.dll")]
		internal static extern int GetWindowLong(IntPtr intptr_0, int int_0);

		[DllImport("user32.dll")]
		internal static extern int SetWindowLong(IntPtr intptr_0, int int_0, int int_1);
	}

	private const int int_0 = -16;

	private const int int_1 = -20;

	private const int int_2 = 65536;

	private const int int_3 = 131072;

	private const int int_4 = 1024;

	public static readonly DependencyProperty HasHelpButtonProperty = DependencyProperty.RegisterAttached("HasHelpButton", typeof(bool), typeof(WindowControlBox), new UIPropertyMetadata(false, smethod_0));

	public static readonly DependencyProperty HasMaximizeButtonProperty = DependencyProperty.RegisterAttached("HasMaximizeButton", typeof(bool), typeof(WindowControlBox), new UIPropertyMetadata(true, smethod_0));

	public static readonly DependencyProperty HasMinimizeButtonProperty = DependencyProperty.RegisterAttached("HasMinimizeButton", typeof(bool), typeof(WindowControlBox), new UIPropertyMetadata(true, smethod_0));

	[AttachedPropertyBrowsableForType(typeof(Window))]
	public static bool GetHasHelpButton(Window window_0)
	{
		return (bool)window_0.GetValue(HasHelpButtonProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(Window))]
	public static void SetHasHelpButton(Window window_0, bool bool_0)
	{
		window_0.SetValue(HasHelpButtonProperty, bool_0);
	}

	[AttachedPropertyBrowsableForType(typeof(Window))]
	public static bool GetHasMaximizeButton(Window window_0)
	{
		return (bool)window_0.GetValue(HasMaximizeButtonProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(Window))]
	public static void SetHasMaximizeButton(Window window_0, bool bool_0)
	{
		window_0.SetValue(HasMaximizeButtonProperty, bool_0);
	}

	[AttachedPropertyBrowsableForType(typeof(Window))]
	public static bool GetHasMinimizeButton(Window window_0)
	{
		return (bool)window_0.GetValue(HasMinimizeButtonProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(Window))]
	public static void SetHasMinimizeButton(Window window_0, bool bool_0)
	{
		window_0.SetValue(HasMinimizeButtonProperty, bool_0);
	}

	private static void smethod_0(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		if (dependencyObject_0 is Window window)
		{
			IntPtr handle = new WindowInteropHelper(window).Handle;
			if (handle == IntPtr.Zero)
			{
				window.SourceInitialized += smethod_1;
				return;
			}
			smethod_2(window, handle);
			smethod_3(window, handle);
		}
	}

	private static void smethod_1(object sender, EventArgs e)
	{
		Window window = (Window)sender;
		IntPtr handle = new WindowInteropHelper(window).Handle;
		smethod_2(window, handle);
		smethod_3(window, handle);
		window.SourceInitialized -= smethod_1;
	}

	private static void smethod_2(Window window_0, IntPtr intptr_0)
	{
		int windowLong = Class2335.GetWindowLong(intptr_0, -16);
		windowLong = ((!GetHasMaximizeButton(window_0)) ? (windowLong & -65537) : (windowLong | 0x10000));
		windowLong = ((!GetHasMinimizeButton(window_0)) ? (windowLong & -131073) : (windowLong | 0x20000));
		Class2335.SetWindowLong(intptr_0, -16, windowLong);
	}

	private static void smethod_3(Window window_0, IntPtr intptr_0)
	{
		int windowLong = Class2335.GetWindowLong(intptr_0, -20);
		windowLong = ((!GetHasHelpButton(window_0)) ? (windowLong & 0x401) : (windowLong | 0x400));
		Class2335.SetWindowLong(intptr_0, -20, windowLong);
	}
}
