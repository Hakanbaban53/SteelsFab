using System;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using SteelsFab.Appearance;
using static SteelsFab.Pipe.Geometry.PipeEditorText;

namespace SteelsFab.Pipe.Editors
{
    internal sealed class PipeEditorPanels : Grid
    {
        private const int TabletWidth = 730;
        private const int DesktopWidth = 1240;
        private readonly ScrollViewer dimensions;
        private readonly PipeModelPane model;
        private readonly PipeDevelopmentPane development;
        private readonly Grid previews;
        private readonly WrapPanel navigation;
        private readonly ToggleButton dimensionsButton;
        private readonly ToggleButton modelButton;
        private readonly ToggleButton developmentButton;
        private DockPanel? diagramPage;
        private bool showDimensions = true;
        private bool showModel = true;

        internal PipeEditorPanels(Control parameters, PipeModelPane model, PipeDevelopmentPane development)
        {
            this.model = model;
            this.development = development;
            Name = "PipeEditorPanels";
            ColumnDefinitions = new ColumnDefinitions("0,*");
            RowDefinitions = new RowDefinitions("Auto,*");
            dimensions = new ScrollViewer
            {
                Name = "PipeDimensions",
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Content = parameters,
                Padding = new Thickness(0, 0, 0, 3),
                TabIndex = 1
            };
            navigation = new WrapPanel { Name = "PipeViewSelector", MinHeight = 44 };
            dimensionsButton = ModeButton("ShowPipeDimensions", PipeText("Dimensions"), () => showDimensions = true);
            modelButton = ModeButton("ShowPipeAssembly", PipeText("3DAssembly"), () => { showDimensions = false; showModel = true; });
            developmentButton = ModeButton("ShowPipeDevelopment", PipeText("2DPattern"), () => { showDimensions = false; showModel = false; });
            navigation.Children.Add(dimensionsButton);
            navigation.Children.Add(modelButton);
            navigation.Children.Add(developmentButton);

            previews = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*") };
            AutomationProperties.SetAutomationId(model, "PipeModelHost");
            AutomationProperties.SetAutomationId(development, "PipeDevelopmentHost");
            PipeEditorLayout.Add(previews, model, 0, 0);
            PipeEditorLayout.Add(previews, development, 1, 0);
            PipeEditorLayout.Add(this, navigation, 1, 0);
            PipeEditorLayout.Add(this, dimensions, 0, 1);
            PipeEditorLayout.Add(this, previews, 1, 1);

            SizeChanged += (_, args) => { if (args.WidthChanged) { Reflow(); } };
            ActualThemeVariantChanged += (_, _) => ApplyPalette();
            development.DraftStateChanged += model.SetOutdated;
            ApplyPalette();
            Reflow();
        }

        private ToggleButton ModeButton(string name, string title, Action select)
        {
            ToggleButton button = new()
            {
                Name = name,
                Content = title,
                MinHeight = 32,
                Padding = new Thickness(8, 3),
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 3, 4, 3),
                CornerRadius = new CornerRadius(6)
            };
            AutomationProperties.SetAutomationId(button, name);
            button.Click += (_, _) =>
            {
                select();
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

        private void ApplyPalette()
        {
            ThemeColors colors = new(ActualThemeVariant == ThemeVariant.Dark);
            Background = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Canvas));
        }

        private void Reflow()
        {
            double width = Bounds.Width + Margin.Left + Margin.Right;
            bool narrow = width < TabletWidth;
            bool wide = width >= DesktopWidth;
            int gutter = narrow ? 8 : 12;
            double sidebarWidth = narrow ? 0 : Math.Clamp((width - (2 * gutter)) * 0.28, 310, 368);

            Margin = new Thickness(gutter);
            ColumnDefinitions[0].Width = new GridLength(narrow ? 0 : sidebarWidth + gutter);
            SetColumn(dimensions, narrow ? 1 : 0);
            SetRow(dimensions, narrow ? 1 : 0);
            SetRowSpan(dimensions, narrow ? 1 : 2);
            dimensions.Margin = narrow ? default : new Thickness(0, 0, gutter, 0);
            bool showingDiagram = diagramPage != null;
            navigation.IsVisible = !showingDiagram && !wide;
            previews.IsVisible = !showingDiagram;
            dimensionsButton.MinHeight = modelButton.MinHeight = developmentButton.MinHeight = narrow ? 44 : 32;
            dimensionsButton.IsVisible = narrow;
            dimensions.IsVisible = !showingDiagram && (!narrow || showDimensions);
            model.IsVisible = wide || ((!narrow || !showDimensions) && showModel);
            development.IsVisible = wide || ((!narrow || !showDimensions) && !showModel);
            SetColumn(development, wide ? 1 : 0);
            SetColumnSpan(model, wide ? 1 : 2);
            SetColumnSpan(development, wide ? 1 : 2);
            model.Margin = wide ? new Thickness(0, 0, gutter / 2.0, 0) : default;
            development.Margin = wide ? new Thickness(gutter / 2.0, 0, 0, 0) : default;
            dimensionsButton.IsChecked = narrow && showDimensions;
            modelButton.IsChecked = (!narrow || !showDimensions) && showModel;
            developmentButton.IsChecked = (!narrow || !showDimensions) && !showModel;
        }
    }
}
