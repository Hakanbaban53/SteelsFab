using System;
using System.IO;
using System.Security;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using SteelsCAM.Appearance;
using Microsoft.Win32;

namespace SteelsCAM.CadCam;

public enum AppThemeMode
{
	System,
	Light,
	Dark
}

public static class AppTheme
{
	private const string ResourceRoot = "pack://application:,,,/SteelsCAM.CadCam;component/";
	private static ResourceDictionary palette;
	private static Application application;

	public static event EventHandler Changed;
	public static event EventHandler IsDarkChanged
	{
		add => Changed += value;
		remove => Changed -= value;
	}
	public static AppThemeMode Mode { get; private set; }
	public static bool IsDark { get; private set; }

	public static AppThemeMode ReadMode(object value) => value switch
	{
		"Light" => AppThemeMode.Light,
		"Dark" => AppThemeMode.Dark,
		_ => AppThemeMode.System
	};

	public static bool ResolveDark(AppThemeMode mode, object appsUseLightTheme) =>
		WindowsThemeSettings.ResolveDark(mode.ToString(), appsUseLightTheme);

	public static void Initialize(Application app)
	{
		if (application == app)
		{
			return;
		}

		application = app;
		Mode = ReadMode(WindowsThemeSettings.ReadMode());
		app.Resources.MergedDictionaries.Add(Load("pack://application:,,,/Fluent;component/Themes/Generic.xaml"));
		app.Resources.MergedDictionaries.Add(Load(ResourceRoot + "RibbonThemes/Common.xaml"));
		app.Resources.MergedDictionaries.Add(Load(ResourceRoot + "Appearance/Controls.xaml"));
		Apply();

		EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler(WindowLoaded));
		EventManager.RegisterClassHandler(typeof(Image), FrameworkElement.LoadedEvent, new RoutedEventHandler(ThemeIcon.Loaded));
		EventManager.RegisterClassHandler(typeof(Image), FrameworkElement.UnloadedEvent, new RoutedEventHandler(ThemeIcon.Unloaded));
		SystemEvents.UserPreferenceChanged += WindowsPreferenceChanged;
		app.Exit += ApplicationExit;
	}

	public static void Select(AppThemeMode mode)
	{
		if (Mode == mode)
		{
			return;
		}

		try
		{
			WindowsThemeSettings.SaveMode(mode.ToString());
		}
		catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
		{
			ExceptionHelper.LogError(ex);
			return;
		}
		Mode = mode;
		Apply();
	}

	private static void Apply()
	{
		bool dark = ResolveDark(Mode, Mode == AppThemeMode.System ? WindowsThemeSettings.ReadSystemMode() : null);
		if (palette != null && IsDark == dark)
		{
			return;
		}

		var next = CreatePalette(dark);
		var dictionaries = application.Resources.MergedDictionaries;
		if (palette == null)
		{
			dictionaries.Add(next);
		}
		else
		{
			dictionaries[dictionaries.IndexOf(palette)] = next;
		}

		palette = next;
		IsDark = dark;
		SvgCommandIcons.UpdateTheme(dark);
		foreach (Window window in application.Windows)
		{
			if (window.Dispatcher.CheckAccess())
			{
				UpdateCaption(window);
			}
		}
		Changed?.Invoke(null, EventArgs.Empty);
	}

	public static ResourceDictionary CreatePalette(bool dark)
	{
		var resources = new ResourceDictionary();
		string fluentTheme = dark ? "Dark.Blue" : "Light.Blue";
		resources.MergedDictionaries.Add(Load($"pack://application:,,,/Fluent;component/Themes/Themes/{fluentTheme}.xaml"));
		var colors = new ThemeColors(dark);

		SolidColorBrush Add(string key, uint value)
		{
			var color = Color.FromRgb((byte)(value >> 16), (byte)(value >> 8), (byte)value);
			var brush = new SolidColorBrush(color);
			brush.Freeze();
			resources[key] = brush;
			resources[key + "Color"] = color;
			return brush;
		}

		var window = Add("ThemeWindow", colors.Window);
		var surface = Add("ThemeSurface", colors.Surface);
		var raised = Add("ThemeRaised", colors.Raised);
		var input = Add("ThemeInput", colors.Input);
		var text = Add("ThemeText", colors.Text);
		var muted = Add("ThemeMuted", colors.Muted);
		var border = Add("ThemeBorder", colors.Border);
		var hover = Add("ThemeHover", colors.Hover);
		var selected = Add("ThemeSelected", colors.Selected);
		var accent = Add("ThemeAccent", colors.Accent);
		var disabled = Add("ThemeDisabled", colors.Disabled);
		Add("ThemeAccentFill", colors.AccentFill);
		Add("ThemeOnAccent", colors.OnAccent);
		Add("ThemeDanger", colors.Danger);
		Add("ThemeWarning", colors.Warning);
		Add("ThemeSuccess", colors.Success);
		Add("ThemeCanvas", colors.Canvas);
		Add("ThemeSheet", colors.Sheet);
		Add("ThemePreviewSheet", colors.PreviewSheet);
		Add("ThemeGrid", colors.Grid);

		void Alias(Brush brush, params object[] keys)
		{
			foreach (object key in keys)
			{
				resources[key] = brush;
			}
		}

		void FluentBrush(Brush brush, params string[] keys)
		{
			foreach (string key in keys)
			{
				resources["Fluent.Ribbon.Brushes." + key] = brush;
			}
		}

		FluentBrush(window, "RibbonWindow.Background", "ScrollBar.Background");
		FluentBrush(surface, "RibbonTabControl.Content.Background", "DropDown.Background", "ScreenTip.Background",
			"InRibbonGallery.Content.Background", "ColorGallery.Background");
		FluentBrush(raised, "Gallery.Header.Background", "GalleryGroupContainer.Header.Background",
			"DropDown.Resize.Background", "ScrollViewer.Button.Background");
		FluentBrush(input, "TextBox.Background", "ScrollButton.Default.Background");
		FluentBrush(text, "RibbonWindow.TitleForeground", "RibbonTabControl.Content.Foreground",
			"RibbonTabControl.TabsGrid.Foreground", "RibbonTabControl.Foreground", "LabelText", "IdealForeground",
			"RibbonTabItem.Foreground", "RibbonTabItem.Selected.Foreground", "RibbonTabItem.MouseOver.Foreground",
			"RibbonTabItem.Selected.MouseOver.Foreground", "TextBox.Caret");
		FluentBrush(muted, "RibbonGroupBox.Header.Foreground");
		FluentBrush(border, "GroupSeparator.Background", "RibbonTabControl.Content.Border", "DropDown.Border",
			"DropDown.Resize.Border", "ScreenTip.Border", "Control.Border", "TextBox.Border",
			"Button.MouseOver.Border", "Button.Pressed.Border", "ScrollViewer.Button.Border", "Separator.Background", "Separator.Border");
		FluentBrush(disabled, "IdealForegroundDisabled", "DarkIdealForegroundDisabled", "ScrollThumb.Default.Background");
		FluentBrush(hover, "Button.MouseOver.Background", "GalleryItem.MouseOver");
		FluentBrush(selected, "Button.Pressed.Background", "GalleryItem.Selected", "GalleryItem.Pressed");
		FluentBrush(accent, "RibbonTabItem.Border");

		Alias(window, "WindowBackgroundBrush", SystemColors.ControlBrushKey);
		Alias(surface, "QuickAccessToolBarInnerBackgroundBrush", "ContextMenuBarBackgroundBrush", "StatusBarInnerBackgroundBrush",
			SystemColors.MenuBrushKey, SystemColors.InfoBrushKey);
		Alias(raised, "ContextMenuBarResizeBackgoundBrush", SystemColors.ControlLightBrushKey, SystemColors.ControlLightLightBrushKey);
		Alias(input, SystemColors.WindowBrushKey);
		Alias(text, SystemColors.WindowTextBrushKey, SystemColors.ControlTextBrushKey, SystemColors.MenuTextBrushKey,
			SystemColors.InfoTextBrushKey, SystemColors.HighlightTextBrushKey, SystemColors.InactiveSelectionHighlightTextBrushKey,
			SystemColors.ActiveCaptionTextBrushKey);
		Alias(muted, SystemColors.InactiveCaptionTextBrushKey);
		Alias(disabled, SystemColors.GrayTextBrushKey);
		Alias(border, "GroupSeparatorBackgroundBrush", "GroupSeparatorBorderBrush", "ContextMenuBarResizeBorderBrush",
			"ContextMenuBarBorderBrush", "QuickAccessToolBarOutterBorderBrush", "QuickAccessToolBarInnerBorderBrush",
			"StatusBarBorderBrushBrush", "StatusBarInnerBorderBrush", SystemColors.ControlDarkBrushKey);
		Alias(hover, "ButtonHoverOuterBackgroundBrush", "ButtonHoverInnerBackgroundBrush");
		Alias(selected, "ButtonPressedOuterBackgroundBrush", "ButtonPressedInnerBackgroundBrush",
			SystemColors.HighlightBrushKey, SystemColors.InactiveSelectionHighlightBrushKey);
		Alias(accent, "ButtonHoverOuterBorderBrush", "ButtonHoverInnerBorderBrush",
			"ButtonPressedOuterBorderBrush", "ButtonPressedInnerBorderBrush", SystemColors.HotTrackBrushKey);
		return resources;
	}

	private static ResourceDictionary Load(string uri) => new() { Source = new Uri(uri) };

	private static void WindowsPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
	{
		var app = application;
		if (app == null || app.Dispatcher.HasShutdownStarted)
		{
			return;
		}

		app.Dispatcher.BeginInvoke(new Action(() =>
		{
			if (Mode == AppThemeMode.System && application == app)
			{
				Apply();
			}
		}));
	}

	private static void ApplicationExit(object sender, ExitEventArgs e)
	{
		SystemEvents.UserPreferenceChanged -= WindowsPreferenceChanged;
	}

	private static void WindowLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is Window window && ReferenceEquals(sender, e.OriginalSource))
		{
			if (window.ReadLocalValue(Control.BackgroundProperty) == DependencyProperty.UnsetValue)
			{
				window.SetResourceReference(Control.BackgroundProperty, "ThemeWindow");
			}
			if (window.ReadLocalValue(Control.ForegroundProperty) == DependencyProperty.UnsetValue)
			{
				window.SetResourceReference(Control.ForegroundProperty, "ThemeText");
			}
			UpdateCaption(window);
		}
	}

	private static void UpdateCaption(Window window)
	{
		var handle = new WindowInteropHelper(window).Handle;
		if (handle == IntPtr.Zero || window.AllowsTransparency)
		{
			return;
		}

		int background = ToColorRef(((SolidColorBrush)palette["ThemeWindow"]).Color);
		int foreground = ToColorRef(((SolidColorBrush)palette["ThemeText"]).Color);
		WindowsThemeSettings.SetCaption(handle, IsDark, background, foreground);
	}

	private static int ToColorRef(Color color) => color.R | (color.G << 8) | (color.B << 16);

	public static void ThemeHostedControl(System.Windows.Forms.Integration.WindowsFormsHost host)
	{
		void Refresh(object sender, EventArgs e)
		{
			if (host.Child != null)
			{
				WinFormsTheme.Apply(host.Child, IsDark);
			}
		}
		host.Loaded += (_, _) =>
		{
			Refresh(null, EventArgs.Empty);
			Changed += Refresh;
		};
		host.Unloaded += (_, _) => Changed -= Refresh;
	}
}
