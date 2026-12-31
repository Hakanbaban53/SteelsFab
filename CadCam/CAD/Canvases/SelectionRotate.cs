using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAD.Canvases
{
    /// <summary>A round handle above the selection. Pulling it around turns the selected shapes about the middle of their frame.</summary>
    internal sealed class SelectionRotate
    {
        private const double HoldEvery = 15;
        private const double CatchDegrees = 2;
        private readonly CadCanvas canvas;
        private readonly List<IDrawObject> originals;
        private readonly SelectionFrame frame;
        private readonly int side;
        private readonly double pressedAt;
        private List<IDrawObject> current;

        private SelectionRotate(CadCanvas canvas, SelectionFrame frame, int side, UnitPoint pointer)
        {
            this.canvas = canvas;
            originals = current = [.. canvas.DataModel.SelectedObjects];
            this.frame = frame;
            this.side = side;
            pressedAt = Direction(pointer);
        }

        /// <summary>How far the shapes are turned, in degrees, counter-clockwise.</summary>
        public double Angle { get; private set; }

        /// <summary>The frame of the shapes as they are turned now.</summary>
        public SelectionFrame Frame => frame with { Angle = frame.Angle + Angle };

        /// <summary>The handle goes around with the shapes.</summary>
        public (UnitPoint At, UnitPoint Edge, UnitPoint Pivot) Current => Place(canvas, Frame, side);

        private UnitPoint Pivot => frame.Center;

        /// <summary>
        /// Where the handle is and the middle of the frame edge it stands on; null when there is nothing to turn. It stands on the top
        /// of the frame, or on another side when there is no room on the screen.
        /// </summary>
        public static (UnitPoint At, UnitPoint Edge, UnitPoint Pivot)? Handle(CadCanvas canvas)
        {
            return Find(canvas) is { } found ? Place(canvas, found.Frame, found.Side) : null;
        }

        public static SelectionRotate? Start(CadCanvas canvas, UnitPoint pointer)
        {
            return Find(canvas) is { } found && PointHelper.Distance(Place(canvas, found.Frame, found.Side).At, pointer) <= canvas.HandleReach
                ? new SelectionRotate(canvas, found.Frame, found.Side, pointer)
                : null;
        }

        private static (SelectionFrame Frame, int Side)? Find(CadCanvas canvas)
        {
            if (canvas.CurrentCommand is not (SelectCommand or NoneCommand) || canvas.IsMultiSelecting ||
                canvas.DirectXCanvas?.CanvasD2D is not { } surface || canvas.DataModel.SelectedCount is 0 or >= 100)
            {
                return null;
            }

            List<IDrawObject> shapes = [.. canvas.DataModel.SelectedObjects];
            if (shapes.Exists(shape => !shape.CanEditInCad || shape is DimensionTool or CompositeDimensionTool) || shapes is [CircleTool])
            {
                return null;
            }

            SelectionFrame frame = SelectionFrame.Of(shapes, canvas.TurnedShape);
            double margin = 12 * surface.CanvasRenderTarget.Density;
            int[] sides = [0, 2, 1, 3];
            int free = Array.FindIndex(sides, side =>
            {
                UnitPoint at = Place(canvas, frame, side).At;
                System.Numerics.Vector2 screen = surface.GetScreenPointFromCanvasPoint(new System.Numerics.Vector2((float)at.XWhole, (float)at.YWhole));
                return screen.X >= margin && screen.Y >= margin && screen.X <= (surface.Bounds.Width * surface.CanvasRenderTarget.Density) - margin &&
                    screen.Y <= (surface.Bounds.Height * surface.CanvasRenderTarget.Density) - margin;
            });
            return (frame, free < 0 ? 2 : sides[free]);
        }

        /// <summary>The side counts quarter turns counter-clockwise from the top of the frame.</summary>
        private static (UnitPoint At, UnitPoint Edge, UnitPoint Pivot) Place(CadCanvas canvas, SelectionFrame frame, int side)
        {
            DrawingCanvasSurface surface = canvas.DirectXCanvas!.CanvasD2D;
            double unit = surface.CanvasRenderTarget.Density / surface.ViewScale;
            UnitPoint edge = side switch { 0 => frame.At(0, 1), 1 => frame.At(-1, 0), 2 => frame.At(0, -1), _ => frame.At(1, 0) };
            (double sin, double cos) = Math.SinCos((frame.Angle + (90 * side) + 90) * Math.PI / 180);
            // Far enough from the edge for a finger to tell it from the handle in the middle of that edge; further below, where the size stands.
            double above = surface.IsTouchInput ? 42 : 26;
            double arm = (above + ((52 - above) * Math.Max(0, -sin))) * unit;
            return (new UnitPoint(edge.XWhole + (arm * cos), edge.YWhole + (arm * sin)), edge, frame.Center);
        }

        /// <summary>Shows the shapes turned to the pointer; nothing is recorded yet.</summary>
        public void Move(UnitPoint pointer)
        {
            if (PointHelper.Distance(Pivot, pointer) <= 0)
            {
                return;
            }

            double next = Settle(Math.IEEERemainder(Direction(pointer) - pressedAt, 360));
            if (next == Angle)
            {
                return;
            }

            Angle = next;
            List<IDrawObject> shown = next == 0 ? originals : [.. originals.Select(Turned)];
            canvas.ReplaceShapes(current, shown, recordUndo: false);
            current = shown;
        }

        /// <summary>Keeps the result as a single undo step.</summary>
        public void Finish(UnitPoint pointer)
        {
            Move(pointer);
            double angle = Angle;
            Cancel();
            if (angle != 0)
            {
                RotateCadCommand.Rotate(canvas, originals, angle, Pivot);
                canvas.TurnedShape = (originals.MaxBy(shape => shape.GetBoundingRectWOThreshold() is var box ? (double)box.Width * box.Height : 0)!, frame.Angle + angle);
            }
        }

        public void Cancel()
        {
            if (current != originals)
            {
                canvas.ReplaceShapes(current, originals, recordUndo: false);
                current = originals;
            }
            Angle = 0;
        }

        private IDrawObject Turned(IDrawObject original)
        {
            IDrawObject turned = original.Clone();
            turned.RotateShape(Angle, Pivot);
            return turned;
        }

        private double Direction(UnitPoint pointer)
        {
            return Math.Atan2(pointer.YWhole - Pivot.YWhole, pointer.XWhole - Pivot.XWhole) * 180 / Math.PI;
        }

        /// <summary>Whole degrees, held for a moment at every 15; a tenth of a degree when snapping is off.</summary>
        private double Settle(double angle)
        {
            if (!canvas.IsAnySnapPointActive)
            {
                return Math.Round(angle, 1);
            }

            double step = Math.Round(angle / HoldEvery) * HoldEvery;
            return Math.Abs(angle - step) <= CatchDegrees ? step : Math.Round(angle);
        }
    }
}
