using SteelsCAM.Pipe.Geometry;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using SteelsCAM.Appearance;

namespace SteelsCAM.Pipe.Editors
{
    internal sealed partial class PipeModelPane : UserControl
    {
        private readonly string instructions = PipeEditorText.PipeText("DragToOrbitShiftDragTo");
        private (string Name, int Material)[] parts = [];

        internal PipePreviewControl Preview { get; }

        internal PipeModelPane(PipePreviewControl preview)
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            Preview = preview;
            heading.Text = PipeEditorText.PipeText("3DAssembly");
            viewport.Child = new Border { CornerRadius = new CornerRadius(5), ClipToBounds = true, Child = preview };
            AutomationProperties.SetName(views, PipeEditorText.PipeText("3DViewDirection"));
            views.ItemsSource = new ViewPreset[]
            {
                new(PipeEditorText.PipeText("FreeView"), 0, 0),
                new(PipeEditorText.PipeText("Isometric"), PipePreviewControl.IsometricElevation, PipePreviewControl.IsometricAzimuth),
                new(PipeEditorText.PipeText("Front"), 0, 0),
                new(PipeEditorText.PipeText("Rear"), 0, 180),
                new(PipeEditorText.PipeText("Top"), 90, 0),
                new(PipeEditorText.PipeText("Side"), 0, 90)
            };
            views.SelectedIndex = 1;
            views.SelectionChanged += (_, _) =>
            {
                if (views.SelectedIndex > 0 && views.SelectedItem is ViewPreset preset)
                {
                    preview.SetView(preset.Elevation, preset.Azimuth);
                }
            };
            preview.OrbitChanged += () => views.SelectedIndex = 0;
            AutomationProperties.SetName(zoomOut, PipeEditorText.PipeText("ZoomOut"));
            AutomationProperties.SetName(zoomIn, PipeEditorText.PipeText("ZoomIn"));
            zoomOut.Click += (_, _) => preview.ZoomBy(1 / 1.18f);
            zoomIn.Click += (_, _) => preview.ZoomBy(1.18f);
            fit.Content = PipeEditorText.PipeText("Fit");
            fit.Click += (_, _) => preview.Fit();
            wire.Content = PipeEditorText.PipeText("Wireframe");
            wire.IsCheckedChanged += (_, _) => preview.SetWireframe(wire.IsChecked == true);
            reference.Content = PipeEditorText.PipeText("OrientationGuides");
            reference.IsChecked = preview.ShowOrientation;
            AutomationProperties.SetHelpText(reference, PipeEditorText.PipeText("ShowsTheDashedRotationReferenceOn"));
            reference.IsCheckedChanged += (_, _) => preview.SetOrientation(reference.IsChecked == true);
            SetOutdated(false);
            preview.ViewChanged += UpdateOrientation;
            UpdateOrientation();
            SizeChanged += (_, e) => Classes.Set("short", PipeEditorLayout.ShouldUsePreviewSideTools(e.NewSize));
            ActualThemeVariantChanged += (_, _) => ApplyPalette();
            ApplyPalette();

            void UpdateOrientation()
            {
                orientation.Text =
                $"{PipeEditorText.PipeText("Azimuth")} \u2066{preview.Azimuth:0}°\u2069  ·  {PipeEditorText.PipeText("Elevation")} \u2066{preview.Elevation:0}°\u2069";
            }
        }

        private void ApplyPalette()
        {
            ThemeColors colors = new(ActualThemeVariant == ThemeVariant.Dark);
            Resources["PipePaneSurface"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Surface));
            Resources["PipePaneCanvas"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Canvas));
            Resources["PipePaneBorder"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Border));
            Resources["PipePaneInput"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Input));
            Resources["PipePaneText"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Text));
            Resources["PipePaneMuted"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Muted));
            Resources["PipePaneAccent"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(ThemeColors.AccentFill));
            UpdatePartLegend();
        }

        internal void SetPartLegend(IEnumerable<(string Name, int Material)> parts)
        {
            this.parts = [.. parts];
            UpdatePartLegend();
        }

        private void UpdatePartLegend()
        {
            bool dark = ActualThemeVariant == ThemeVariant.Dark;
            legend.Children.Clear();
            foreach ((string name, int material) in parts)
            {
                System.Drawing.Color color = PipeCatalogArt.Metal(material, dark);
                legend.Children.Add(new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 5, 8, 0),
                    Spacing = 6,
                    Children =
                    {
                        new Border { Width = 4, Background = new SolidColorBrush(Color.FromRgb(color.R, color.G, color.B)) },
                        new TextBlock { Text = name }
                    }
                });
            }
        }

        internal void SetOutdated(bool value)
        {
            Classes.Set("outdated", value);
            status.Text = value ? PipeEditorText.PipeText("ShowingTheLastCalculatedAssembly") : instructions;
        }

        private sealed record ViewPreset(string Name, float Elevation, float Azimuth)
        {
            public override string ToString()
            {
                return Name;
            }
        }
    }
}
