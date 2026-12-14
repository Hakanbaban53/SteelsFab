using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

public class UserControlBase : UserControl
{
	[CompilerGenerated]
	private sealed class Class2356
	{
		public TextBox textBox_0;

		public void method_0()
		{
			textBox_0.Focus();
			textBox_0.SelectAll();
		}
	}

	[CompilerGenerated]
	private sealed class Class2357
	{
		public FrameworkElement frameworkElement_0;

		public void method_0()
		{
			frameworkElement_0.Focus();
		}
	}

	protected static readonly DependencyProperty ResourceNameProperty = DependencyProperty.Register("ResourceName", typeof(string), typeof(UserControlBase), new UIPropertyMetadata(string.Empty));

	protected static readonly DependencyProperty ResourceFilePathProperty = DependencyProperty.Register("ResourceFilePath", typeof(string), typeof(UserControlBase), new UIPropertyMetadata(string.Empty));

	public static readonly DependencyProperty TargetApplicationModeProperty = DependencyProperty.Register("TargetApplicationMode", typeof(CommonEnums.eApplicationMode), typeof(UserControlBase));

	public static readonly DependencyProperty CurrentApplicationModeProperty = DependencyProperty.Register("CurrentApplicationMode", typeof(CommonEnums.eApplicationMode), typeof(UserControlBase));

	protected string ResourceName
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

	protected string ResourceFilePath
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

	public CommonEnums.eApplicationMode TargetApplicationMode
	{
		get
		{
			return (CommonEnums.eApplicationMode)GetValue(TargetApplicationModeProperty);
		}
		set
		{
			SetValue(TargetApplicationModeProperty, value);
		}
	}

	public CommonEnums.eApplicationMode CurrentApplicationMode
	{
		get
		{
			return (CommonEnums.eApplicationMode)GetValue(CurrentApplicationModeProperty);
		}
		set
		{
			SetValue(CurrentApplicationModeProperty, value);
		}
	}

	public UserControlBase()
	{
		Loaded += UserControlBase_Loaded;
		Unloaded += UserControlBase_Unloaded;
	}

	private void UserControlBase_Unloaded(object sender, RoutedEventArgs e)
	{
		Unloaded -= UserControlBase_Unloaded;
	}

	private void UserControlBase_Loaded(object sender, RoutedEventArgs e)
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

	public virtual void SetLanguangeDictionary()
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
				ExceptionHelper.LogError(new Exception("UserControlBase: Failed to merge Resource - " + ResourceName));
			}
		}
		Resources.MergedDictionaries.Add(sharedResourceDictionary);
		Resources.EndInit();
	}

	public void FocusControl(TextBox textBox_0, DispatcherPriority dispatcherPriority_0 = DispatcherPriority.ContextIdle)
	{
		if (textBox_0 != null)
		{
			Dispatcher.BeginInvoke((Action)(() =>
			{
				textBox_0.Focus();
				textBox_0.SelectAll();
			}), dispatcherPriority_0, null);
		}
	}

	public void FocusControl(FrameworkElement frameworkElement_0, DispatcherPriority dispatcherPriority_0 = DispatcherPriority.ContextIdle)
	{
		if (frameworkElement_0 != null)
		{
			Dispatcher.BeginInvoke((Action)(() =>
			{
				frameworkElement_0.Focus();
			}), dispatcherPriority_0, null);
		}
	}
}
