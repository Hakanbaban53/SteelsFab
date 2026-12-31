using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAD.Canvases
{
    /// <summary>
    /// Several selected shapes read as one piece with a handle at each corner. Pulling one scales them together, so holes stay round
    /// and the opposite corner keeps its place.
    /// </summary>
    internal sealed class SelectionResize
    {
        private readonly CadCanvas canvas;
        private readonly List<IDrawObject> originals;
        private readonly RectangleF bounds;
        private readonly UnitPoint grabOffset;
        private readonly bool right;
        private readonly bool top;
        private List<IDrawObject> current;
        private double factor = 1;

        private SelectionResize(CadCanvas canvas, List<IDrawObject> shapes, RectangleF bounds, UnitPoint handle, UnitPoint pointer)
        {
            this.canvas = canvas;
            originals = current = shapes;
            this.bounds = bounds;
            right = handle.XWhole > bounds.X + (bounds.Width / 2);
            top = handle.YWhole > bounds.Y + (bounds.Height / 2);
            // A finger seldom meets the middle of the handle; the corner must not jump to it.
            grabOffset = new UnitPoint(handle.XWhole - pointer.XWhole, handle.YWhole - pointer.YWhole);
        }

        /// <summary>The corners of the selection; none for a single shape, which has its own handles, or when they would lie on each other.</summary>
        public static UnitPoint[] Handles(CadCanvas canvas, out RectangleF bounds)
        {
            bounds = RectangleF.Null;
            if (canvas.CurrentCommand is not (SelectCommand or NoneCommand) || canvas.IsMultiSelecting ||
                !CanResize([.. canvas.DataModel.SelectedObjects]))
            {
                return [];
            }

            bounds = RectangleHelper.GetExactBounds([.. canvas.DataModel.SelectedObjects]);
            if (Math.Max(bounds.Width, bounds.Height) < 2 * canvas.HandleReach)
            {
                return [];
            }

            double farX = bounds.X + bounds.Width, farY = bounds.Y + bounds.Height;
            return [new UnitPoint(bounds.X, bounds.Y), new UnitPoint(farX, bounds.Y), new UnitPoint(farX, farY), new UnitPoint(bounds.X, farY)];
        }

        /// <summary>Whether the shapes can change together; dimensions follow what they measure instead.</summary>
        public static bool CanResize(IReadOnlyList<IDrawObject> shapes)
        {
            return shapes.Count is > 1 and < 100 && shapes.All(shape => shape.CanEditInCad && shape is not (DimensionTool or CompositeDimensionTool));
        }

        public static SelectionResize? Start(CadCanvas canvas, UnitPoint pointer)
        {
            UnitPoint[] handles = Handles(canvas, out RectangleF bounds);
            if (handles.Length == 0)
            {
                return null;
            }

            UnitPoint nearest = handles.MinBy(handle => PointHelper.Distance(handle, pointer));
            return PointHelper.Distance(nearest, pointer) <= canvas.HandleReach
                ? new SelectionResize(canvas, [.. canvas.DataModel.SelectedObjects], bounds, nearest, pointer)
                : null;
        }

        /// <summary>Shows the shapes at the size under the pointer; nothing is recorded yet.</summary>
        public void Move(UnitPoint pointer)
        {
            UnitPoint anchor = new(right ? bounds.X : bounds.X + bounds.Width, top ? bounds.Y : bounds.Y + bounds.Height);
            UnitPoint corner = canvas.PlaceOnGrid(new UnitPoint(pointer.XWhole + grabOffset.XWhole, pointer.YWhole + grabOffset.YWhole));
            double width = (right ? 1 : -1) * (corner.XWhole - anchor.XWhole);
            double height = (top ? 1 : -1) * (corner.YWhole - anchor.YWhole);
            // The side pulled further decides, so that side gets a round size.
            double next = Math.Max(bounds.Width > 0 ? width / bounds.Width : 0, bounds.Height > 0 ? height / bounds.Height : 0);
            if (next <= 0 || Math.Abs(next - factor) < 1e-9)
            {
                return;
            }

            factor = next;
            List<IDrawObject> shown = Math.Abs(next - 1) < 1e-9 ? originals : ScaleCommand.ScaleShapes(originals, anchor, next, next);
            canvas.ReplaceShapes(current, shown, recordUndo: false);
            current = shown;
        }

        /// <summary>Keeps the result as a single undo step.</summary>
        public void Finish(UnitPoint pointer)
        {
            Move(pointer);
            if (current != originals)
            {
                List<IDrawObject> result = current;
                Cancel();
                canvas.ReplaceShapes(originals, result);
            }
        }

        public void Cancel()
        {
            if (current != originals)
            {
                canvas.ReplaceShapes(current, originals, recordUndo: false);
                current = originals;
                factor = 1;
            }
        }
    }
}
