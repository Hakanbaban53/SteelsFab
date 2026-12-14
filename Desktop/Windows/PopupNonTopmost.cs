using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using SteelsCAM.CadCam;

namespace SteelsCAM.Desktop;

public class PopupNonTopmost : Popup
{
	public struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	public static DependencyProperty TopmostProperty = Window.TopmostProperty.AddOwner(typeof(PopupNonTopmost), new FrameworkPropertyMetadata(false, smethod_0));

	public bool Topmost
	{
		get
		{
			return (bool)GetValue(TopmostProperty);
		}
		set
		{
			SetValue(TopmostProperty, value);
		}
	}

	private static void smethod_0(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		(dependencyObject_0 as PopupNonTopmost).method_3();
	}

	protected override void OnOpened(EventArgs e)
	{
		Window window = Window.GetWindow(this);
		window.SizeChanged += method_0;
		window.LocationChanged += method_1;
		method_3();
		if (ApplicationInfo.ApplicationMode != CommonEnums.eApplicationMode.PipeCam)
		{
			return;
		}
		try
		{
			Grid dependencyObject_ = WPFCommon.GetTypedLogicalChild<Grid>(this).FirstOrDefault();
			List<TextBox> list = WPFCommon.FindVisualChildren<TextBox>(dependencyObject_).ToList();
			if (list == null)
			{
				return;
			}
			foreach (TextBox item in list)
			{
				item.Background = ((ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam) ? Brushes.White : (Resources["TextBoxBackgroundBrush"] as SolidColorBrush));
				item.UpdateLayout();
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		Window window = Window.GetWindow(this);
		window.SizeChanged -= method_0;
		window.LocationChanged -= method_1;
	}

	private void method_0(object sender, EventArgs e)
	{
		method_2();
	}

	private void method_1(object sender, EventArgs e)
	{
		method_2();
	}

	private void method_2()
	{
		Placement = PlacementMode.Relative;
		Placement = PlacementMode.Bottom;
	}

	private void method_3()
	{
		IntPtr handle = ((HwndSource)PresentationSource.FromVisual(Child)).Handle;
		if (GetWindowRect(handle, out var rect_))
		{
			SetWindowPos(handle, Topmost ? (-1) : (-2), rect_.Left, rect_.Top, (int)Width, (int)Height, 0);
		}
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetWindowRect(IntPtr intptr_0, out RECT rect_0);

	[DllImport("user32")]
	private static extern int SetWindowPos(IntPtr intptr_0, int int_0, int int_1, int int_2, int int_3, int int_4, int int_5);
}
