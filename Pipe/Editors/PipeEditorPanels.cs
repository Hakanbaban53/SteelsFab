using SteelsFab.CadCam.Shared.Controls;
using System;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using static SteelsFab.Pipe.Geometry.PipeEditorText;

namespace SteelsFab.Pipe.Editors
{
    /// <summary>
    /// Arranges the dimensions, the 3D assembly and the development: three columns on wide screens, a side panel next to one
    /// view in between, and one view over a bottom drawer on narrow screens.
    /// </summary>
    internal sealed class PipeEditorPanels : Grid
    {
        private const int SidePanelWidth = 900;
        private const int ThreeColumnWidth = 1240;
        // Below this the view selector and the preview only pile up, so the drawer covers both.
        private const double MinPreviewHeight = 220;
        private readonly ScrollViewer dimensions;
        private readonly PipeModelPane model;
        private readonly PipeDevelopmentPane development;
        private readonly Border switcher;
        private readonly Border handle;
        private readonly PanelEdge partsEdge;
        private readonly PanelEdge developmentEdge;
        private DockPanel? diagramPage;
        private bool showModel = true;
        private int drawerStop = 1;

        internal PipeEditorPanels(Control parameters, PipeModelPane model, PipeDevelopmentPane development)
        {
            this.model = model;
            this.development = development;
            Name = "PipeEditorPanels";
            Uri styles = new("avares://SteelsFab.Pipe/Editors/PipeStyles.axaml");
            Styles.Add(new StyleInclude(styles) { Source = styles });
            _ = Bind(BackgroundProperty, this.GetResourceObservable("ThemeStudioEdge"));
            ColumnDefinitions = new ColumnDefinitions("0,*,0");
            RowDefinitions = new RowDefinitions("Auto,*,Auto,Auto");
            dimensions = new ScrollViewer
            {
                Name = "PipeDimensions",
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Content = parameters,
                TabIndex = 1
            };
            _ = dimensions.Bind(BackgroundProperty, dimensions.GetResourceObservable("ThemeSurface"));

            RadioButton modelButton = ViewButton("ShowPipeAssembly", PipeText("3DAssembly"), assembly: true);
            RadioButton developmentButton = ViewButton("ShowPipeDevelopment", PipeText("2DPattern"), assembly: false);
            modelButton.IsChecked = true;
            switcher = new Border
            {
                Name = "PipeViewSelector",
                Classes = { "floating" },
                Padding = new Thickness(3),
                Margin = new Thickness(8, 8, 8, 2),
                HorizontalAlignment = HorizontalAlignment.Center,
                Child = new StackPanel { Orientation = Orientation.Horizontal, Children = { modelButton, developmentButton } }
            };

            Border grabber = new() { Width = 44, Height = 5, CornerRadius = new CornerRadius(3), Opacity = 0.5 };
            _ = grabber.Bind(Border.BackgroundProperty, grabber.GetResourceObservable("ThemeMuted"));
            handle = new Border { Name = "drawerHandle", Height = 24, Cursor = new Cursor(StandardCursorType.SizeNorthSouth), Child = grabber };
            AutomationProperties.SetAutomationId(handle, "PipeDrawerHandle");
            _ = new DrawerDrag(handle, () => dimensions.IsVisible ? dimensions.Height : 0, ResizeDrawer, DrawerStops, SettleDrawer);

            AutomationProperties.SetAutomationId(model, "PipeModelHost");
            AutomationProperties.SetAutomationId(development, "PipeDevelopmentHost");
            PipeEditorLayout.Add(this, switcher, 1, 0);
            PipeEditorLayout.Add(this, model, 1, 1);
            PipeEditorLayout.Add(this, development, 1, 1);
            PipeEditorLayout.Add(this, handle, 0, 2);
            PipeEditorLayout.Add(this, dimensions, 0, 3);
            SetColumnSpan(handle, 3);
            partsEdge = new PanelEdge(this, viewColumn: 1, panelColumn: 0, PipeText("Parts"));
            developmentEdge = new PanelEdge(this, viewColumn: 1, panelColumn: 2, PipeText("2DPattern"));
            partsEdge.Changed += Reflow;
            developmentEdge.Changed += Reflow;

            SizeChanged += (_, _) => Reflow();
            development.DraftStateChanged += model.SetOutdated;
            Reflow();
        }

        private RadioButton ViewButton(string name, string title, bool assembly)
        {
            RadioButton button = new() { Name = name, Content = title, Classes = { "segment" }, Padding = new Thickness(14, 3) };
            AutomationProperties.SetAutomationId(button, name);
            button.Click += (_, _) =>
            {
                showModel = assembly;
                Reflow();
            };
            return button;
        }

        internal bool IsOutdated => development.IsOutdated;

        internal void ShowDiagram(string title, ScrollViewer diagram)
        {
            if (diagramPage != null || TopLevel.GetTopLevel(this) is not { } topLevel)
            {
                return;
            }

            IInputElement? previousFocus = topLevel.FocusManager?.GetFocusedElement();
            Button close = PipeEditorLayout.Button(PipeText("CloseDiagram"), (_, _) => CloseDiagram(restoreFocus: true));
            close.MinHeight = 44;
            close.Margin = new Thickness(6);
            AutomationProperties.SetAutomationId(close, "ClosePipeDiagram");
            TextBlock heading = new()
            {
                Text = title,
                FontSize = 16,
                FontWeight = FontWeight.SemiBold,
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12, 6)
            };
            DockPanel header = new();
            DockPanel.SetDock(close, Dock.Right);
            header.Children.Add(close);
            header.Children.Add(heading);

            diagramPage = new DockPanel
            {
                FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
            };
            diagram.FlowDirection = FlowDirection.LeftToRight;
            DockPanel.SetDock(header, Dock.Top);
            diagramPage.Children.Add(header);
            diagramPage.Children.Add(diagram);
            KeyboardNavigation.SetTabNavigation(diagramPage, KeyboardNavigationMode.Cycle);
            diagramPage.KeyDown += (_, e) =>
            {
                if (e.Key != Key.Escape)
                {
                    return;
                }

                e.Handled = true;
                CloseDiagram(restoreFocus: true);
            };
            SetColumnSpan(diagramPage, ColumnDefinitions.Count);
            SetRowSpan(diagramPage, RowDefinitions.Count);
            topLevel.BackRequested += OnBack;
            DetachedFromVisualTree += OnDetached;
            Children.Add(diagramPage);
            Reflow();
            _ = close.Focus();

            void OnBack(object? sender, RoutedEventArgs e)
            {
                if (!IsEffectivelyVisible)
                {
                    return;
                }

                e.Handled = true;
                CloseDiagram(restoreFocus: true);
            }

            void OnDetached(object? sender, VisualTreeAttachmentEventArgs e)
            {
                CloseDiagram(restoreFocus: false);
            }

            void CloseDiagram(bool restoreFocus)
            {
                topLevel.BackRequested -= OnBack;
                DetachedFromVisualTree -= OnDetached;
                if (diagramPage != null)
                {
                    _ = Children.Remove(diagramPage);
                }

                diagramPage = null;
                Reflow();
                if (restoreFocus)
                {
                    _ = (previousFocus?.Focus());
                }
            }
        }

        internal event Action<bool> DraftStateChanged
        {
            add => development.DraftStateChanged += value;
            remove => development.DraftStateChanged -= value;
        }

        private double[] DrawerStops()
        {
            double half = Math.Clamp(Bounds.Height * 0.42, 180, 560);
            return [0, half, Math.Max(half, Bounds.Height - handle.Height)];
        }

        private void ResizeDrawer(double height)
        {
            dimensions.Height = height;
            dimensions.IsVisible = height > 0;
            ShowViews();
        }

        private void SettleDrawer(double height)
        {
            drawerStop = Array.IndexOf(DrawerStops(), height);
            Reflow();
        }

        private void Reflow()
        {
            double width = Bounds.Width;
            bool wide = width >= ThreeColumnWidth;
            // A short landscape screen has no height for a drawer, so it keeps the side panel.
            bool stacked = width < SidePanelWidth && !(Bounds.Height < 480 && width >= 600);
            bool showingDiagram = diagramPage != null;
            Classes.Set("stacked", stacked);

            partsEdge.IsVisible = !stacked && !showingDiagram;
            developmentEdge.IsVisible = wide && !showingDiagram;
            if (stacked)
            {
                partsEdge.Collapse();
            }
            else
            {
                partsEdge.Apply(wide ? 340 : Math.Min(310, width / 2), width);
            }

            if (wide)
            {
                developmentEdge.Apply(Math.Clamp(width * 0.3, 360, 460), width);
            }
            else
            {
                developmentEdge.Collapse();
            }

            Place(dimensions, column: 0, columns: stacked ? 3 : 1, row: stacked ? 3 : 0, rows: stacked ? 1 : 4);
            dimensions.Height = stacked ? DrawerStops()[drawerStop] : double.NaN;
            dimensions.IsVisible = !showingDiagram && (stacked ? drawerStop > 0 : partsEdge.IsOpen);
            handle.IsVisible = stacked && !showingDiagram;

            int previewColumn = stacked ? 0 : 1;
            int previewColumns = stacked ? 3 : 1;
            int previewRows = stacked ? 1 : 3;
            development.Classes.Set("switched", !wide);
            Place(switcher, previewColumn, previewColumns, row: 0, rows: 1);
            Place(model, previewColumn, previewColumns, row: 1, previewRows);
            if (wide)
            {
                Place(development, column: 2, columns: 1, row: 0, rows: 4);
            }
            else
            {
                Place(development, previewColumn, previewColumns, row: 1, previewRows);
            }

            ShowViews();
        }

        private void ShowViews()
        {
            bool wide = Bounds.Width >= ThreeColumnWidth;
            bool covered = handle.IsVisible && dimensions.IsVisible && Bounds.Height - dimensions.Height - handle.Height < MinPreviewHeight;
            bool views = diagramPage == null && !covered;
            switcher.IsVisible = views && !wide;
            model.IsVisible = views && (wide || showModel);
            development.IsVisible = views && (wide ? developmentEdge.IsOpen : !showModel);
        }

        private static void Place(Control control, int column, int columns, int row, int rows)
        {
            SetColumn(control, column);
            SetColumnSpan(control, columns);
            SetRow(control, row);
            SetRowSpan(control, rows);
        }
    }
}
