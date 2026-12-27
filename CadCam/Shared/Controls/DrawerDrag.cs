using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace SteelsFab.CadCam.Shared.Controls
{
    /// <summary>
    /// Drags a bottom drawer by its handle. Releasing settles it on one of the stops (closed, half open, full), and a tap opens
    /// or closes it.
    /// </summary>
    internal sealed class DrawerDrag
    {
        private const double Tap = 8;
        private readonly Func<double> height;
        private readonly Action<double> resize;
        private readonly Func<double[]> stops;
        private readonly Action<double> settle;
        private (double Pointer, double Height)? drag;
        private double travel; // How far up the pointer is from where it was pressed.
        private bool dragged;

        /// <param name="handle">The control that starts the drag.</param>
        /// <param name="height">The current height of the drawer.</param>
        /// <param name="resize">Applies a height while the pointer moves.</param>
        /// <param name="stops">The resting heights in ascending order: closed, half open and full.</param>
        /// <param name="settle">Applies the stop chosen on release.</param>
        internal DrawerDrag(Control handle, Func<double> height, Action<double> resize, Func<double[]> stops, Action<double> settle)
        {
            this.height = height;
            this.resize = resize;
            this.stops = stops;
            this.settle = settle;
            handle.PointerPressed += Pressed;
            handle.PointerMoved += Moved;
            handle.PointerCaptureLost += (_, _) => Finish();
        }

        private void Pressed(object? sender, PointerPressedEventArgs e)
        {
            Visual? root = TopLevel.GetTopLevel(sender as Visual);
            if (sender is not IInputElement handle || !e.GetCurrentPoint(root).Properties.IsLeftButtonPressed)
            {
                return;
            }

            drag = (e.GetPosition(root).Y, height());
            (travel, dragged) = (0, false);
            e.Pointer.Capture(handle);
            e.Handled = true;
        }

        private void Moved(object? sender, PointerEventArgs e)
        {
            if (drag is not { } start)
            {
                return;
            }

            double[] heights = stops();
            double pointer = e.GetPosition(TopLevel.GetTopLevel(sender as Visual)).Y;
            travel = start.Pointer - pointer;
            dragged |= Math.Abs(travel) >= Tap;
            resize(Math.Clamp(start.Height + travel, heights[0], heights[^1]));
        }

        private void Finish()
        {
            if (drag is not { } start)
            {
                return;
            }

            drag = null;
            const double slack = 40;
            double current = height();
            double[] heights = stops();
            // The pointer decides what was meant: the height does not change when an open drawer is pushed further open.
            settle(!dragged ? (start.Height > heights[0] ? heights[0] : heights[1])
                : travel > 0 ? heights.First(stop => stop >= Math.Max(current - slack, Math.Min(start.Height, heights[^1])))
                : heights.Last(stop => stop <= Math.Min(current + slack, start.Height)));
        }
    }
}
