using SteelsFab.Data;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWindowRibbon : UserControl
    {
        private readonly Action about;
        private bool titleBar;
        private PointerPressedEventArgs? pressed;

        internal MainWindowRibbon(Action about)
        {
            this.about = about;
            InitializeComponent();
            ModeTabs.SelectionChanged += (_, _) =>
            {
                RibbonVisibilityButton.IsVisible = !IsPipeSelected;
                SelectedTabChanged?.Invoke(this, EventArgs.Empty);
            };
        }

        internal event EventHandler? SelectedTabChanged;
        internal event EventHandler? VisibilityChanged;
        internal event EventHandler? UpdateRequested;
        internal event EventHandler? SettingsRequested;
        internal event Action<string>? ThemeSelected;

        internal int SelectedTabIndex
        {
            get => ModeTabs.SelectedIndex;
            set => ModeTabs.SelectedIndex = value;
        }

        internal bool IsPipeSelected => tabPipe.IsSelected;
        internal bool IsMinimized => RibbonVisibilityButton.IsChecked == true;

        private void Settings_Click(object? sender, RoutedEventArgs e)
        {
            AppMenuButton.Flyout!.Hide();
            SettingsRequested?.Invoke(this, e);
        }

        private void Updates_Click(object? sender, RoutedEventArgs e)
        {
            AppMenuButton.Flyout!.Hide();
            UpdateRequested?.Invoke(this, e);
        }

        private void ReportErrorButton_Click(object? sender, RoutedEventArgs e)
        {
            AppMenuButton.Flyout!.Hide();
            if (ProductIdentity.RepositoryUri is { } repository)
            {
                _ = OpenBrowser(repository.AbsoluteUri.TrimEnd('/') + "/issues");
            }
        }

        private void AboutButton_Click(object? sender, RoutedEventArgs e)
        {
            AppMenuButton.Flyout!.Hide();
            about();
        }

        internal void SetUpdateAvailable(bool available)
        {
            UpdateBadge.IsVisible = UpdateItemBadge.IsVisible = available;
            AutomationProperties.SetItemStatus(AppMenuButton, available ? Resources["Updates"] as string : null);
        }

        private async Task OpenBrowser(string url)
        {
            try
            {
                TopLevel? topLevel = TopLevel.GetTopLevel(this);
                if (topLevel?.Launcher is { } launcher && await launcher.LaunchUriAsync(new Uri(url)).ConfigureAwait(true))
                {
                    return;
                }

                if (!OperatingSystem.IsAndroid())
                {
                    using Process? browser = Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                Data.CommonHelpers.ExceptionHelper.LogError(exception);
            }
        }

        private void Theme_Click(object? sender, RoutedEventArgs e)
        {
            ThemeSelected?.Invoke((string)((RadioButton)sender!).Tag!);
        }

        internal void UpdateThemeMenu(string mode)
        {
            themeSystem.IsChecked = mode == "System";
            themeLight.IsChecked = mode == "Light";
            themeDark.IsChecked = mode == "Dark";
            string label = $"{Resources["Appearance"]}, {Resources["Settings"]}, {Resources["Help"]}";
            ToolTip.SetTip(AppMenuButton, label);
            AutomationProperties.SetName(AppMenuButton, label);
        }

        internal void UpdateVisibilityTooltip()
        {
            string? label = Resources[IsMinimized ? "ShowRibbonToolTip" : "HideRibbonToolTip"] as string;
            RibbonChevron.Data = (Geometry)Resources[IsMinimized ? "ShowRibbonGlyph" : "HideRibbonGlyph"]!;
            ToolTip.SetTip(RibbonVisibilityButton, label);
            AutomationProperties.SetName(RibbonVisibilityButton, label);
        }

        private void RibbonVisibilityChanged(object? sender, RoutedEventArgs e)
        {
            UpdateVisibilityTooltip();
            VisibilityChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Makes the tab row the title bar of its window and leaves room for the window buttons.</summary>
        internal void SetTitleBar(bool active)
        {
            const double WindowButtons = 3 * 45;
            const double MacWindowButtons = 78;
            // X11 hands the first press on a title bar to the window manager and never sees a double click, so the row moves the window itself there.
            WindowDecorationProperties.SetElementRole(this, !active ? WindowDecorationsElementRole.None
                : OperatingSystem.IsLinux() ? WindowDecorationsElementRole.User : WindowDecorationsElementRole.TitleBar);
            titleBar = active;
            Height = active ? 34 : double.NaN;
            Bar.Margin = !active ? default
                : OperatingSystem.IsMacOS() ? new Thickness(MacWindowButtons, 0, 0, 0)
                : new Thickness(0, 0, WindowButtons, 0);
            DocumentTitle.IsVisible = active;
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            pressed = null;
            if (e.Handled || !titleBar || !OperatingSystem.IsLinux() || TopLevel.GetTopLevel(this) is not Window window
                || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed
                || (e.Source is Visual source && (source == ModeTabs || ModeTabs.IsVisualAncestorOf(source))))
            {
                return;
            }

            if (e.ClickCount == 2)
            {
                window.WindowState = window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            }
            else
            {
                pressed = e;
            }
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            if (pressed is not { } press)
            {
                return;
            }

            Point distance = e.GetPosition(this) - press.GetPosition(this);
            if (Math.Abs(distance.X) + Math.Abs(distance.Y) >= 4 && TopLevel.GetTopLevel(this) is Window window)
            {
                pressed = null;
                window.BeginMoveDrag(press);
            }
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            base.OnPointerReleased(e);
            pressed = null;
        }

        internal void SetCompact(bool compact)
        {
            AppMenu.Classes.Set("touch", compact);
            foreach (TabItem tab in new[] { tabCAD, tabNewCam, tabPipe })
            {
                if (compact)
                {
                    tab.MinWidth = 64;
                }
                else
                {
                    tab.ClearValue(MinWidthProperty);
                }
            }
        }
    }
}
