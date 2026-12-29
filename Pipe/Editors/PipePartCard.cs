using SteelsFab.Pipe.Geometry;
using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;

namespace SteelsFab.Pipe.Editors
{
    /// <summary>The dimensions of one part, with its colour in the views. A collapsible card shows a one-line summary.</summary>
    internal sealed class PipePartCard : Border
    {
        private readonly Control body;
        private readonly TextBlock summary = new() { Classes = { "caption" }, TextWrapping = TextWrapping.Wrap };
        private readonly PathIcon chevron = new() { Width = 16, Height = 16, Margin = new Thickness(6, 0, 0, 0) };
        private readonly StackPanel actions = new()
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 0, 28, 0)
        };
        private readonly bool collapsible;
        private readonly Func<string>? describe;

        internal PipePartCard(string title, int material, Control body, Func<string>? describe = null, bool expanded = true,
            IEnumerable<Button>? actions = null)
        {
            this.body = body;
            this.describe = describe;
            collapsible = describe != null;
            Classes.Add("part-card");

            DockPanel heading = new();
            if (collapsible)
            {
                DockPanel.SetDock(chevron, Dock.Right);
                heading.Children.Add(chevron);
            }

            if (material >= 0)
            {
                Border dot = new() { Width = 10, Height = 10, CornerRadius = new CornerRadius(5), Margin = new Thickness(0, 0, 8, 0) };
                void ApplyColor()
                {
                    System.Drawing.Color color = PipeCatalogArt.Metal(material, dot.ActualThemeVariant == ThemeVariant.Dark);
                    dot.Background = new SolidColorBrush(Color.FromRgb(color.R, color.G, color.B));
                }
                dot.ActualThemeVariantChanged += (_, _) => ApplyColor();
                ApplyColor();
                heading.Children.Add(dot);
            }

            heading.Children.Add(new TextBlock
            {
                Text = title,
                FontWeight = FontWeight.SemiBold,
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center
            });
            Title = new Button { Content = heading, Classes = { "card-title" } };
            AutomationProperties.SetName(Title, title);
            Title.Click += (_, _) =>
            {
                if (collapsible)
                {
                    IsExpanded = !IsExpanded;
                }

                Selected?.Invoke();
            };

            foreach (Button action in actions ?? [])
            {
                this.actions.Children.Add(action);
            }

            // The actions lie over the title, left of its arrow, so that the arrows of all parts line up.
            Panel header = new() { Children = { Title, this.actions } };
            Child = new StackPanel { Children = { header, summary, body } };
            body.GotFocus += (_, _) => Selected?.Invoke();
            IsExpanded = expanded || !collapsible;
        }

        /// <summary>The header, which also opens and closes a collapsible card.</summary>
        internal Button Title { get; }

        internal event Action? Selected;

        internal bool IsExpanded
        {
            get => body.IsVisible;
            set
            {
                body.IsVisible = actions.IsVisible = value;
                summary.IsVisible = !value;
                _ = chevron.Bind(PathIcon.DataProperty, chevron.GetResourceObservable(value ? "IconCollapse" : "IconExpand"));
                Refresh();
            }
        }

        /// <summary>Updates the summary of a collapsed card.</summary>
        internal void Refresh()
        {
            summary.Text = describe?.Invoke();
        }
    }

    /// <summary>Stacks cards in one column, or in two when there is room for two.</summary>
    internal sealed class PipeCardColumns : Panel
    {
        private const double Gap = 9;
        private const double TwoColumnWidth = 600;

        protected override Size MeasureOverride(Size availableSize)
        {
            return Flow(availableSize.Width, arrange: false);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            _ = Flow(finalSize.Width, arrange: true);
            return finalSize;
        }

        private Size Flow(double width, bool arrange)
        {
            int columns = width >= TwoColumnWidth && double.IsFinite(width) ? 2 : 1;
            double column = (width - (Gap * (columns - 1))) / columns;
            double[] heights = new double[columns];
            foreach (Control child in Children)
            {
                if (!child.IsVisible)
                {
                    continue;
                }

                if (!arrange)
                {
                    child.Measure(new Size(column, double.PositiveInfinity));
                }

                int target = columns == 2 && heights[1] < heights[0] ? 1 : 0;
                if (arrange)
                {
                    child.Arrange(new Rect(target * (column + Gap), heights[target], column, child.DesiredSize.Height));
                }

                heights[target] += child.DesiredSize.Height + Gap;
            }

            double height = Math.Max(0, Math.Max(heights[0], heights[^1]) - Gap);
            return new Size(double.IsFinite(width) ? width : 0, height);
        }
    }
}
