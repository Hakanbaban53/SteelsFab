using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>
    /// A heading followed by tools in <see cref="Columns"/> columns: one in the side rail, a grid on phones. The undo and redo
    /// pair takes two columns.
    /// </summary>
    internal sealed class ToolGroupPanel : Panel
    {
        public static readonly StyledProperty<int> ColumnsProperty = AvaloniaProperty.Register<ToolGroupPanel, int>(nameof(Columns), 1);

        static ToolGroupPanel()
        {
            AffectsMeasure<ToolGroupPanel>(ColumnsProperty);
        }

        public int Columns
        {
            get => GetValue(ColumnsProperty);
            set => SetValue(ColumnsProperty, value);
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            double width = availableSize.Width;
            double height = 0;
            double used = 0;
            foreach ((Control child, Rect cell) in Cells(width, measure: true))
            {
                height = Math.Max(height, cell.Bottom);
                used = Math.Max(used, child.DesiredSize.Width);
            }

            return new Size(double.IsInfinity(width) ? used : width, height);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            foreach ((Control child, Rect cell) in Cells(finalSize.Width, measure: false))
            {
                child.Arrange(cell);
            }

            return finalSize;
        }

        private List<(Control, Rect)> Cells(double width, bool measure)
        {
            List<(Control, Rect)> cells = [];
            Control[] visible = [.. Children.Where(child => child.IsVisible)];
            if (visible.Length == 0)
            {
                return cells;
            }

            int columns = Math.Max(1, Columns);
            double cellWidth = width / columns;
            double top = 0;
            double rowHeight = 0;
            int column = 0;
            foreach (Control child in visible)
            {
                int span = columns == 1 ? 1 : child is TextBlock ? columns : child is UniformGrid ? 2 : 1;
                if (column + span > columns)
                {
                    top += rowHeight;
                    rowHeight = 0;
                    column = 0;
                }

                if (measure)
                {
                    child.Measure(new Size(cellWidth * span, double.PositiveInfinity));
                }

                double height = child.DesiredSize.Height;
                cells.Add((child, new Rect(double.IsInfinity(cellWidth) ? 0 : column * cellWidth, top,
                    double.IsInfinity(cellWidth) ? child.DesiredSize.Width : cellWidth * span, height)));
                rowHeight = Math.Max(rowHeight, height);
                column += span;
            }

            return cells;
        }
    }
}
