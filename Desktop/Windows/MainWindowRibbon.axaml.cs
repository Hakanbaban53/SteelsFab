using SteelsCAM.Data;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SteelsCAM.Desktop.Windows
{
    internal sealed partial class MainWindowRibbon : UserControl
    {
        private const string ProjectUrl = "https://github.com/Zarestia-Dev/SteelsCAM";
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
        internal event Action<string>? ThemeSelected;

        internal int SelectedTabIndex
        {
            get => ModeTabs.SelectedIndex;
            set => ModeTabs.SelectedIndex = value;
        }

        internal bool IsPipeSelected => tabPipe.IsSelected;
        internal bool IsMinimized => RibbonVisibilityButton.IsChecked == true;

        private void Updates_Click(object? sender, RoutedEventArgs e)
        {
            UpdateRequested?.Invoke(this, e);
        }

        private void ReportErrorButton_Click(object? sender, RoutedEventArgs e)
        {
            _ = OpenBrowser(ProjectUrl);
        }

        private void AboutButton_Click(object? sender, RoutedEventArgs e)
        {
            about();
        }

        internal void OpenReportError()
        {
            _ = OpenBrowser(ProjectUrl);
        }

        internal void SetUpdateAvailable(bool available)
        {
            UpdateBadge.IsVisible = available;
            AutomationProperties.SetItemStatus(ribbonHelpMenu, available ? Resources["Updates"] as string : null);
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

        private void ThemeMenu_Click(object? sender, RoutedEventArgs e)
        {
            ThemeSelected?.Invoke((string)((MenuItem)sender!).Tag!);
        }

        internal void UpdateThemeMenu(string mode)
        {
            themeSystem.IsChecked = mode == "System";
            themeLight.IsChecked = mode == "Light";
            themeDark.IsChecked = mode == "Dark";
            string labelKey = "Appearance" + mode;
            themeGlyph.Data = (Geometry)Resources[labelKey + "Glyph"]!;
            string? label = Resources[labelKey] as string;
            ToolTip.SetTip(themeMenu, $"{Resources["Appearance"]} · {label}");
            AutomationProperties.SetItemStatus(themeMenu, label);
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
            ribbonHelpMenu.IsVisible = !compact;
            themeMenu.IsVisible = !compact;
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
