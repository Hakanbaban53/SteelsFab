using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.Pipe.Geometry
{
    internal sealed class PipeDevelopment
    {
        internal PipeDevelopment(string name, ArrayList geometry, ArrayList index, int modelPartIndex = -1)
        {
            Name = name;
            ModelPartIndex = modelPartIndex;
            Lines = new Line[index.Count];
            double left = double.PositiveInfinity;
            double right = double.NegativeInfinity;
            double bottom = double.PositiveInfinity;
            double top = double.NegativeInfinity;
            bool hasCut = false;
            for (int i = 0; i < index.Count; i++)
            {
                if (index[i] is not DrawingObject item || item.indexNo < 0 || item.indexNo >= geometry.Count
                    || geometry[item.indexNo] is not Line line)
                {
                    return;
                }

                Lines[i] = line;
                double x1 = line.GetStartPointX;
                double y1 = line.GetStartPointY;
                double x2 = line.GetEndPointX;
                double y2 = line.GetEndPointY;
                if (!PipeEditorText.IsFinite(x1) || !PipeEditorText.IsFinite(y1)
                    || !PipeEditorText.IsFinite(x2) || !PipeEditorText.IsFinite(y2))
                {
                    return;
                }

                left = Math.Min(left, Math.Min(x1, x2));
                right = Math.Max(right, Math.Max(x1, x2));
                bottom = Math.Min(bottom, Math.Min(y1, y2));
                top = Math.Max(top, Math.Max(y1, y2));
                hasCut |= PipeCalculations.IsCutLine(line);
            }
            if (!hasCut)
            {
                return;
            }

            MinX = left;
            MaxX = right;
            MinY = bottom;
            MaxY = top;
            IsValid = PipeEditorText.IsFinite(Width) && PipeEditorText.IsFinite(Height) && (Width > 0 || Height > 0);
        }

        public string Name { get; }
        internal int ModelPartIndex { get; }
        internal Line[] Lines { get; }
        internal bool IsValid { get; }

        /// <summary>
        /// Whether the cut lines form closed outlines on the flat pattern, as a sheet part must. A pipe end that is cut by
        /// turning the pipe leaves the outline open.
        /// </summary>
        internal bool IsClosed
        {
            get
            {
                Dictionary<(long, long), int> ends = [];
                foreach (Line line in Lines.Where(PipeCalculations.IsCutLine))
                {
                    Count(line.GetStartPointX, line.GetStartPointY);
                    Count(line.GetEndPointX, line.GetEndPointY);
                }
                return ends.Count > 0 && ends.Values.All(count => count % 2 == 0);

                void Count(double x, double y)
                {
                    (long, long) key = ((long)Math.Round(x * 100), (long)Math.Round(y * 100));
                    ends[key] = ends.GetValueOrDefault(key) + 1;
                }
            }
        }
        internal double MinX { get; }
        internal double MaxX { get; }
        internal double MinY { get; }
        internal double MaxY { get; }
        internal double Width => MaxX - MinX;
        internal double Height => MaxY - MinY;
    }
}
