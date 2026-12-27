using SteelsFab.Pipe.Geometry;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;

namespace SteelsFab.Pipe.Editors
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
            viewport.Child = preview;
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
            Describe(zoomOut, PipeEditorText.PipeText("ZoomOut"));
            Describe(zoomIn, PipeEditorText.PipeText("ZoomIn"));
            zoomOut.Click += (_, _) => preview.ZoomBy(1 / 1.18f);
            zoomIn.Click += (_, _) => preview.ZoomBy(1.18f);
            Describe(fit, PipeEditorText.PipeText("Fit"));
            fit.Click += (_, _) => preview.Fit();
            Describe(wire, PipeEditorText.PipeText("Wireframe"));
            wire.IsCheckedChanged += (_, _) => preview.SetWireframe(wire.IsChecked == true);
            Describe(reference, PipeEditorText.PipeText("OrientationGuides"));
            reference.IsChecked = preview.ShowOrientation;
            AutomationProperties.SetHelpText(reference, PipeEditorText.PipeText("ShowsTheDashedRotationReferenceOn"));
            reference.IsCheckedChanged += (_, _) => preview.SetOrientation(reference.IsChecked == true);
            SetOutdated(false);
            preview.ViewChanged += UpdateOrientation;
            // A narrow screen is a touch screen, where the mouse and Shift instructions do not apply.
            SizeChanged += (_, e) =>
            {
                Classes.Set("compact", e.NewSize.Width < 500);
                Classes.Set("narrow", e.NewSize.Width < 370);
            };
            UpdateOrientation();
            ActualThemeVariantChanged += (_, _) => UpdatePartLegend();

            void UpdateOrientation()
            {
                orientation.Text =
                $"{PipeEditorText.PipeText("Azimuth")} \u2066{preview.Azimuth:0}°\u2069  ·  {PipeEditorText.PipeText("Elevation")} \u2066{preview.Elevation:0}°\u2069";
            }
        }

        private static void Describe(Control control, string name)
        {
            ToolTip.SetTip(control, name);
            AutomationProperties.SetName(control, name);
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
                Border dot = new()
                {
                    Width = 9,
                    Height = 9,
                    CornerRadius = new CornerRadius(5),
                    Background = new SolidColorBrush(Color.FromRgb(color.R, color.G, color.B))
                };
                legend.Children.Add(new Border
                {
                    Classes = { "floating", "chip" },
                    Margin = new Thickness(0, 0, 6, 4),
                    Child = new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Spacing = 6,
                        Children = { dot, new TextBlock { Text = name, FontSize = 11 } }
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
