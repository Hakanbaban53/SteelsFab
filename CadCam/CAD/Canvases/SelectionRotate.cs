using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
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
        private readonly UnitPoint pivot;
        private readonly double pressedAt;
        private List<IDrawObject> current;

        private SelectionRotate(CadCanvas canvas, UnitPoint pivot, UnitPoint pointer)
        {
            this.canvas = canvas;
            originals = current = [.. canvas.DataModel.SelectedObjects];
            this.pivot = pivot;
            pressedAt = Direction(pointer);
        }

        /// <summary>How far the shapes are turned, in degrees, counter-clockwise.</summary>
        public double Angle { get; private set; }

        /// <summary>
        /// Where the handle is and the middle of the frame edge it stands on; null when there is nothing to turn. It stands above the
        /// shapes, or below their size label when there is no room above.
        /// </summary>
        public static (UnitPoint At, UnitPoint Edge, UnitPoint Pivot)? Handle(CadCanvas canvas)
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

            RectangleF bounds = RectangleHelper.GetExactBounds(shapes);
            double unit = surface.CanvasRenderTarget.Density / surface.ViewScale;
            double x = bounds.X + (bounds.Width / 2), bottom = bounds.Y, top = bounds.Y + bounds.Height;
            UnitPoint pivot = new(x, bottom + (bounds.Height / 2));
            // Far enough from the edge for a finger to tell it from the handle in the middle of that edge.
            double above = top + ((surface.IsTouchInput ? 42 : 26) * unit);
            bool fits = surface.GetScreenPointFromCanvasPoint(new System.Numerics.Vector2((float)x, (float)above)).Y >= 12 * surface.CanvasRenderTarget.Density;
            return fits
                ? (new UnitPoint(x, above), new UnitPoint(x, top), pivot)
                : (new UnitPoint(x, bottom - (52 * unit)), new UnitPoint(x, bottom), pivot);
        }

        public static SelectionRotate? Start(CadCanvas canvas, UnitPoint pointer)
        {
            return Handle(canvas) is { } handle && PointHelper.Distance(handle.At, pointer) <= canvas.HandleReach
                ? new SelectionRotate(canvas, handle.Pivot, pointer)
                : null;
        }

        /// <summary>Shows the shapes turned to the pointer; nothing is recorded yet.</summary>
        public void Move(UnitPoint pointer)
        {
            if (PointHelper.Distance(pivot, pointer) <= 0)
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
                RotateCadCommand.Rotate(canvas, originals, angle, pivot);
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
            turned.RotateShape(Angle, pivot);
            return turned;
        }

        private double Direction(UnitPoint pointer)
        {
            return Math.Atan2(pointer.YWhole - pivot.YWhole, pointer.XWhole - pivot.XWhole) * 180 / Math.PI;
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
