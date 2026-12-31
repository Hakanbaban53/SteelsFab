using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAD.Canvases
{
    internal enum CadAlign { Left, Center, Right, SpreadAcross, Top, Middle, Bottom, SpreadDown }

    /// <summary>
    /// Lines up the selected pieces within the area they take together, so a hole selected with its plate goes to the edge or the
    /// middle of that plate. Lines that touch stay together as one piece.
    /// </summary>
    internal static class CadAlignment
    {
        private sealed record Piece(IReadOnlyList<IDrawObject> Shapes, double Start, double Size);

        public static void Apply(CadCanvas canvas, CadAlign how)
        {
            bool across = how is CadAlign.Left or CadAlign.Center or CadAlign.Right or CadAlign.SpreadAcross;
            List<Piece> pieces = [.. DrawingParts.Pieces(canvas.DataModel.SelectedObjects).Select(shapes =>
            {
                RectangleF bounds = RectangleHelper.GetExactBounds(shapes);
                return across ? new Piece(shapes, bounds.X, bounds.Width) : new Piece(shapes, bounds.Y, bounds.Height);
            }).OrderBy(piece => piece.Start + (piece.Size / 2))];
            if (pieces.Count < Needed(how))
            {
                return;
            }

            double start = pieces.Min(piece => piece.Start);
            double end = pieces.Max(piece => piece.Start + piece.Size);
            double[] places = how is CadAlign.SpreadAcross or CadAlign.SpreadDown ? Spread(pieces)
                : [.. pieces.Select(piece => how switch
                {
                    CadAlign.Left or CadAlign.Bottom => start,
                    CadAlign.Right or CadAlign.Top => end - piece.Size,
                    CadAlign.Center or CadAlign.Middle or CadAlign.SpreadAcross or CadAlign.SpreadDown or _ => (start + end - piece.Size) / 2
                })];
            if (pieces.Zip(places).All(move => Math.Abs(move.First.Start - move.Second) < 1e-6))
            {
                return;
            }

            List<IDrawObject> before = [];
            List<IDrawObject> after = [];
            foreach ((Piece piece, double place) in pieces.Zip(places))
            {
                double by = place - piece.Start;
                before.AddRange(piece.Shapes);
                after.AddRange(Moved(piece.Shapes, across ? new UnitPoint(by, 0) : new UnitPoint(0, by)));
            }

            canvas.ReplaceShapes(before, after);
        }

        /// <summary>How many pieces it takes; two always have the same room between them.</summary>
        public static int Needed(CadAlign how)
        {
            return how is CadAlign.SpreadAcross or CadAlign.SpreadDown ? 3 : 2;
        }

        /// <summary>Copies at another place, for an edit that keeps the originals for undo.</summary>
        public static IEnumerable<IDrawObject> Moved(IEnumerable<IDrawObject> shapes, UnitPoint offset)
        {
            foreach (IDrawObject shape in shapes)
            {
                IDrawObject moved = shape.CloneDrawingObjectWithSameId();
                moved.Move(offset);
                yield return moved;
            }
        }

        /// <summary>The first and the last piece stay; the room between all of them becomes the same.</summary>
        private static double[] Spread(List<Piece> pieces)
        {
            Piece last = pieces[^1];
            double gap = (last.Start + last.Size - pieces[0].Start - pieces.Sum(piece => piece.Size)) / (pieces.Count - 1);
            double[] places = new double[pieces.Count];
            double next = pieces[0].Start;
            for (int i = 0; i < pieces.Count; i++)
            {
                places[i] = next;
                next += pieces[i].Size + gap;
            }

            return places;
        }
    }
}
