using System;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAD.Canvases
{
    /// <summary>Pulling a handle inside a corner of the selected rectangle rounds all four corners.</summary>
    internal sealed class CornerRadiusDrag
    {
        private readonly CadCanvas canvas;
        private readonly IDrawObject original;
        private readonly RectangleF bounds;
        private readonly double startRadius;
        private readonly UnitPoint pressedAt;
        private readonly int inwardX;
        private readonly int inwardY;
        private IDrawObject current;
        private double radius;

        private CornerRadiusDrag(CadCanvas canvas, IDrawObject shape, RectangleF bounds, double radius, UnitPoint pointer, int inwardX, int inwardY)
        {
            this.canvas = canvas;
            original = current = shape;
            this.bounds = bounds;
            this.radius = startRadius = radius;
            this.inwardX = inwardX;
            this.inwardY = inwardY;
            pressedAt = canvas.PlaceOnGrid(pointer);
        }

        /// <summary>One handle for each corner of the one selected rectangle; none when it is too small on screen.</summary>
        public static (UnitPoint At, int InwardX, int InwardY)[] Handles(CadCanvas canvas, out IDrawObject? shape, out RectangleF bounds, out double radius)
        {
            shape = canvas.CurrentCommand is SelectCommand or NoneCommand && canvas.DataModel.SelectedCount == 1
                ? canvas.DataModel.SelectedObjects.First()
                : null;
            bounds = RectangleF.Null;
            radius = 0;
            if (shape is not { CanEditInCad: true } || !RoundedRectangle.TryRead(shape, out bounds, out radius))
            {
                return [];
            }

            double reach = Reach(canvas);
            if (Math.Min(bounds.Width, bounds.Height) < 5 * reach)
            {
                return [];
            }

            // Kept clear of the corner itself, which has its own handle.
            double inset = Math.Max(radius, 2 * reach);
            double left = bounds.X + inset, right = bounds.X + bounds.Width - inset;
            double bottom = bounds.Y + inset, top = bounds.Y + bounds.Height - inset;
            return [(new UnitPoint(left, bottom), 1, 1), (new UnitPoint(right, bottom), -1, 1),
                (new UnitPoint(right, top), -1, -1), (new UnitPoint(left, top), 1, -1)];
        }

        /// <summary>How close the pointer has to be; wider for a finger.</summary>
        private static double Reach(CadCanvas canvas)
        {
            return Math.Max(1.5 * canvas.CoOrdinateSys.GetHitWidth(), canvas.DirectXCanvas?.CanvasD2D.TouchReach ?? 0);
        }

        public static CornerRadiusDrag? Start(CadCanvas canvas, UnitPoint pointer)
        {
            (UnitPoint At, int InwardX, int InwardY)[] handles = Handles(canvas, out IDrawObject? shape, out RectangleF bounds, out double radius);
            double reach = Reach(canvas);
            foreach ((UnitPoint at, int inwardX, int inwardY) in handles)
            {
                if (PointHelper.Distance(at, pointer) <= reach)
                {
                    return new CornerRadiusDrag(canvas, shape!, bounds, radius, pointer, inwardX, inwardY);
                }
            }
            return null;
        }

        /// <summary>Shows the shape with the radius under the pointer; nothing is recorded yet.</summary>
        public void Move(UnitPoint pointer)
        {
            UnitPoint to = canvas.PlaceOnGrid(pointer);
            double pulled = ((inwardX * (to.XWhole - pressedAt.XWhole)) + (inwardY * (to.YWhole - pressedAt.YWhole))) / 2;
            double next = Math.Clamp(startRadius + pulled, 0, Math.Min(bounds.Width, bounds.Height) / 2);
            if (Math.Abs(next - radius) < 1e-6)
            {
                return;
            }

            radius = next;
            IDrawObject shown = Math.Abs(next - startRadius) < 1e-6 ? original : RoundedRectangle.Create(bounds, next, original);
            canvas.ReplaceShape(current, shown, recordUndo: false);
            current = shown;
        }

        /// <summary>Keeps the result as a single undo step.</summary>
        public void Finish(UnitPoint pointer)
        {
            Move(pointer);
            if (current != original)
            {
                IDrawObject result = current;
                Cancel();
                canvas.ReplaceShape(original, result);
            }
        }

        public void Cancel()
        {
            if (current != original)
            {
                canvas.ReplaceShape(current, original, recordUndo: false);
                current = original;
                radius = startRadius;
            }
        }
    }
}
