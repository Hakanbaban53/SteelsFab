using System;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;

namespace SteelsFab.CadCam.Shared.Controls
{
    /// <summary>
    /// The edge between a side panel and the view next to it: drag it to resize the panel, press its button to close or
    /// open the panel. It sits in the view's column, so it stays when the panel is closed.
    /// </summary>
    internal sealed class PanelEdge
    {
        private const double MinPanelWidth = 260;
        private const double MaxPanelWidth = 600;
        private readonly ColumnDefinition column;
        private readonly bool panelOnRight;
        private readonly GridSplitter splitter;
        private readonly Button? toggle;
        private readonly Path chevron = new() { Width = 5, Height = 10, Stretch = Stretch.Uniform, StrokeThickness = 1.5 };
        private double? chosenWidth;
        private bool visible = true;

        /// <param name="grid">The grid that holds the panel and the view; the edge must be its direct child.</param>
        /// <param name="viewColumn">The column of the view, next to the panel.</param>
        /// <param name="panelColumn">The column that holds the panel.</param>
        /// <param name="name">What the panel holds, for the tooltip of the button.</param>
        /// <param name="row">The only row the edge spans, or null for all of them.</param>
        /// <param name="closable">False where the panel already has its own button, so the edge only resizes.</param>
        public PanelEdge(Grid grid, int viewColumn, int panelColumn, string name = "", int? row = null, bool closable = true)
        {
            column = grid.ColumnDefinitions[panelColumn];
            panelOnRight = panelColumn > viewColumn;
            HorizontalAlignment side = panelOnRight ? HorizontalAlignment.Right : HorizontalAlignment.Left;
            splitter = new GridSplitter
            {
                Width = 6,
                Background = Brushes.Transparent,
                ResizeDirection = GridResizeDirection.Columns,
                ResizeBehavior = panelOnRight ? GridResizeBehavior.CurrentAndNext : GridResizeBehavior.PreviousAndCurrent,
                HorizontalAlignment = side,
                ZIndex = 2
            };
            splitter.DragCompleted += (_, _) => chosenWidth = column.Width.Value;
            if (closable)
            {
                toggle = new Button
                {
                    Classes = { "application-dialog" },
                    Width = 16,
                    MinWidth = 0,
                    Height = 56,
                    MinHeight = 0,
                    Padding = default,
                    HorizontalAlignment = side,
                    VerticalAlignment = VerticalAlignment.Center,
                    Content = chevron,
                    ZIndex = 3
                };
                _ = chevron.Bind(Shape.StrokeProperty, chevron.GetResourceObservable("ThemeText"));
                toggle.Click += (_, _) =>
                {
                    IsOpen = !IsOpen;
                    ShowState();
                    Changed?.Invoke();
                };
            }

            foreach (Control? part in new Control?[] { splitter, toggle })
            {
                if (part == null)
                {
                    continue;
                }

                Grid.SetColumn(part, viewColumn);
                Grid.SetRow(part, row ?? 0);
                Grid.SetRowSpan(part, row == null ? Math.Max(1, grid.RowDefinitions.Count) : 1);
                grid.Children.Add(part);
            }

            Describe(name);
            ShowState();
        }

        /// <summary>Raised when the button opens or closes the panel, so the owner lays out again.</summary>
        public event Action? Changed;

        public bool IsOpen { get; private set; } = true;

        /// <summary>Whether the layout has a side panel at all.</summary>
        public bool IsVisible
        {
            get => visible;
            set
            {
                visible = value;
                ShowState();
            }
        }

        internal void Describe(string name)
        {
            if (toggle != null)
            {
                ToolTip.SetTip(toggle, name);
                AutomationProperties.SetName(toggle, name);
            }
        }

        /// <summary>
        /// Gives the panel's column its width: the one the user dragged to, or <paramref name="width"/>. A dragged width
        /// takes at most half of <paramref name="available"/>, so a smaller window keeps its view.
        /// </summary>
        internal void Apply(double width, double available)
        {
            double widest = Math.Clamp(available / 2, width, Math.Max(width, MaxPanelWidth));
            column.MinWidth = IsOpen ? Math.Min(MinPanelWidth, width) : 0;
            column.MaxWidth = IsOpen ? widest : 0;
            column.Width = new GridLength(IsOpen ? Math.Min(chosenWidth ?? width, widest) : 0);
        }

        /// <summary>Takes the panel's column away, for a layout without a side panel.</summary>
        internal void Collapse()
        {
            column.MinWidth = 0;
            column.Width = new GridLength(0);
        }

        private void ShowState()
        {
            // The chevron points where pressing moves the edge.
            bool pointsRight = panelOnRight == IsOpen;
            chevron.Data = Geometry.Parse(pointsRight ? "M 0,0 L 5,5 L 0,10" : "M 5,0 L 0,5 L 5,10");
            if (toggle != null)
            {
                toggle.IsVisible = visible;
            }
            splitter.IsVisible = visible && IsOpen;
        }
    }
}
