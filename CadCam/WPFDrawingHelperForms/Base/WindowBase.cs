using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

public class WindowBase : Window
{
	public static readonly DependencyProperty ResourceNameProperty = DependencyProperty.Register("ResourceName", typeof(string), typeof(WindowBase), new UIPropertyMetadata(string.Empty));

	public static readonly DependencyProperty ResourceFilePathProperty = DependencyProperty.Register("ResourceFilePath", typeof(string), typeof(WindowBase), new UIPropertyMetadata(string.Empty));

	public string ResourceName
	{
		get
		{
			return GetValue(ResourceNameProperty).ToString();
		}
		set
		{
			SetValue(ResourceNameProperty, value);
		}
	}

	public string ResourceFilePath
	{
		get
		{
			return GetValue(ResourceFilePathProperty).ToString();
		}
		set
		{
			SetValue(ResourceFilePathProperty, value);
		}
	}

	public bool IsInDesignMode => DesignerProperties.GetIsInDesignMode(this);

	public WindowBase()
	{
		Icon = new BitmapImage(new Uri("pack://application:,,,/SteelsCAM.CadCam;component/WpfDrawingHelperForms/Images/Logo128.ico"));
		ResizeMode = ResizeMode.NoResize;
		WindowStartupLocation = WindowStartupLocation.CenterScreen;
		Loaded += WindowBase_Loaded;
		Closed += WindowBase_Closed;
		if (!IsInDesignMode)
		{
			if (ApplicationExtensions.BaseOwner?.TryGetPlatformHandle() is { } handle)
				new System.Windows.Interop.WindowInteropHelper(this).Owner = handle.Handle;
		}
	}

	private void WindowBase_Closed(object sender, EventArgs e)
	{
		method_0();
	}

	private void WindowBase_Loaded(object sender, RoutedEventArgs e)
	{
		if (!IsInDesignMode)
		{
			if (string.IsNullOrEmpty(ResourceName))
			{
				ResourceName = GetType().Name;
			}
			SetLanguangeDictionary();
		}
	}

	protected virtual void SetLanguangeDictionary()
	{
		if (string.IsNullOrEmpty(ResourceFilePath))
		{
			return;
		}
		SharedResourceDictionary sharedResourceDictionary = new SharedResourceDictionary();
		string format = ResourceFilePath + (ResourceFilePath.EndsWith("/") ? "" : "/") + ResourceName + "{0}.xaml";
		string cultureName = Thread.CurrentThread.CurrentUICulture.TextInfo.CultureName;
		sharedResourceDictionary.Source = new Uri(string.Format(format, (cultureName == "en-US") ? "" : ("." + cultureName)));
		Resources.BeginInit();
		try
		{
			foreach (ResourceDictionary item in Resources.MergedDictionaries.ToList())
			{
				if (item is SharedResourceDictionary)
				{
					SharedResourceDictionary sharedResourceDictionary2 = item as SharedResourceDictionary;
					Uri source = sharedResourceDictionary2.Source;
					if (source.ToString().Contains(ResourceName))
					{
						Resources.MergedDictionaries.Remove(item);
					}
				}
				else
				{
					Uri source2 = item.Source;
					if (source2.ToString().Contains(ResourceName))
					{
						Resources.MergedDictionaries.Remove(item);
					}
				}
			}
		}
		catch (Exception)
		{
			if (Debugger.IsAttached)
			{
				Debugger.Break();
			}
			else
			{
				ExceptionHelper.LogError(new Exception("WindowBase: Failed to merge Resource - " + ResourceName));
			}
		}
		Resources.MergedDictionaries.Add(sharedResourceDictionary);
		Resources.EndInit();
	}

	protected void textboxNumericCheck_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !smethod_0(e.Text);
		base.OnPreviewTextInput(e);
	}

	protected void textboxNumericCheck_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			e.Handled = true;
		}
		base.OnPreviewKeyDown(e);
	}

	private static bool smethod_0(string string_0)
	{
		int num = 0;
		while (true)
		{
			if (num < string_0.Length)
			{
				char c = string_0[num];
				if (c != '.' && !char.IsNumber(c))
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	private static bool smethod_1(char char_0)
	{
		string text = new string(char_0, 1);
		NumberFormatInfo numberFormat = CultureInfo.CurrentUICulture.NumberFormat;
		return (text == numberFormat.CurrencyDecimalSeparator) | (text == numberFormat.CurrencyGroupSeparator) | (text == numberFormat.CurrencySymbol) | (text == numberFormat.NegativeSign) | (text == numberFormat.NegativeInfinitySymbol) | (text == numberFormat.NumberDecimalSeparator) | (text == numberFormat.NumberGroupSeparator) | (text == numberFormat.PercentDecimalSeparator) | (text == numberFormat.PercentGroupSeparator) | (text == numberFormat.PercentSymbol) | (text == numberFormat.PerMilleSymbol) | (text == numberFormat.PositiveInfinitySymbol) | (text == numberFormat.PositiveSign);
	}

	protected void textboxNullCheck_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (e.Source is TextBox textBox && string.IsNullOrEmpty(textBox.Text))
		{
			textBox.Text = "0";
		}
	}

	protected void textbox_GotFocus(object sender, RoutedEventArgs e)
	{
		TextBox textBox = e.OriginalSource as TextBox;
		textBox.SelectAll();
	}

	protected bool ValidateWindow()
	{
		return WPFCommon.IsValid(this);
	}

	private void method_0()
	{
		if (Icon != null)
		{
			if (Icon is BitmapImage)
			{
				(Icon as BitmapImage).Dispose();
			}
			Icon = null;
		}
	}
}
