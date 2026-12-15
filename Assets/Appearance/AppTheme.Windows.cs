using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using SteelsCAM.Appearance;

namespace SteelsCAM.CadCam;

public static partial class AppTheme
{
	private const string ResourceRoot = "pack://application:,,,/SteelsCAM.CadCam;component/";
	private static ResourceDictionary windowsPalette;
	private static Application windowsApplication;

	internal static void InitializeWindows(Application app)
	{
		windowsApplication = app;
		app.Resources.MergedDictionaries.Add(Load("pack://application:,,,/Fluent;component/Themes/Generic.xaml"));
		app.Resources.MergedDictionaries.Add(Load(ResourceRoot + "RibbonThemes/Common.xaml"));
		app.Resources.MergedDictionaries.Add(Load(ResourceRoot + "Appearance/Controls.xaml"));
		ApplyWindowsTheme(null, EventArgs.Empty);

		EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler(WindowLoaded));
		Changed += ApplyWindowsTheme;
		app.Exit += ApplicationExit;
	}

	private static void ApplyWindowsTheme(object sender, EventArgs args)
	{
		var next = CreateWindowsPalette(IsDark);
		var dictionaries = windowsApplication.Resources.MergedDictionaries;
		if (windowsPalette == null)
		{
			dictionaries.Add(next);
		}
		else
		{
			dictionaries[dictionaries.IndexOf(windowsPalette)] = next;
		}

		windowsPalette = next;
		SvgCommandIcons.UpdateTheme(IsDark);
		foreach (Window window in windowsApplication.Windows)
		{
			if (window.Dispatcher.CheckAccess())
			{
				UpdateCaption(window);
			}
		}
	}

	private static ResourceDictionary CreateWindowsPalette(bool dark)
	{
		var resources = new ResourceDictionary();
		string fluentTheme = dark ? "Dark.Blue" : "Light.Blue";
		resources.MergedDictionaries.Add(Load($"pack://application:,,,/Fluent;component/Themes/Themes/{fluentTheme}.xaml"));
		foreach (var (key, value) in new ThemeColors(dark).GetResources())
		{
			var color = Color.FromRgb((byte)(value >> 16), (byte)(value >> 8), (byte)value);
			var brush = new SolidColorBrush(color);
			brush.Freeze();
			resources[key] = brush;
			resources[key + "Color"] = color;
		}

		var window = (Brush)resources["ThemeWindow"];
		var surface = (Brush)resources["ThemeSurface"];
		var raised = (Brush)resources["ThemeRaised"];
		var input = (Brush)resources["ThemeInput"];
		var text = (Brush)resources["ThemeText"];
		var muted = (Brush)resources["ThemeMuted"];
		var border = (Brush)resources["ThemeBorder"];
		var hover = (Brush)resources["ThemeHover"];
		var selected = (Brush)resources["ThemeSelected"];
		var accent = (Brush)resources["ThemeAccent"];
		var disabled = (Brush)resources["ThemeDisabled"];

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

	private static void ApplicationExit(object sender, ExitEventArgs e)
	{
		Changed -= ApplyWindowsTheme;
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

		int background = ToColorRef(((SolidColorBrush)windowsPalette["ThemeWindow"]).Color);
		int foreground = ToColorRef(((SolidColorBrush)windowsPalette["ThemeText"]).Color);
		WindowsThemeSettings.SetCaption(handle, IsDark, background, foreground);
	}

	private static int ToColorRef(Color color) => color.R | (color.G << 8) | (color.B << 16);
}
