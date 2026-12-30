using SteelsFab.Data;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWindowRibbon : UserControl
    {
        private const string ProjectUrl = "https://github.com/Zarestia-Dev/SteelsFab";
        private readonly Action about;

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
            _ = OpenBrowser(ProjectUrl);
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
