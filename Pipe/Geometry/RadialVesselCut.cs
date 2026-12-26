using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.Pipe.Geometry
{
    internal sealed class RadialVesselCut(double radius, VesselRadialPipes branch)
    {
        internal const double Revolution = 2 * Math.PI;
        internal double Radius { get; } = radius;
        internal double BranchRadius { get; } = branch.B * .5;
        internal double Extension { get; } = branch.C;
        internal double Station { get; } = branch.D;
        internal double Angle { get; } = (branch.Ang == 0 ? 90 : branch.Ang) * Math.PI / 180;
        internal double Azimuth { get; } = Normalize(branch.Vz * Math.PI / 180);
        internal double HalfOpening => Math.Asin(Math.Min(1, BranchRadius / Radius));
        internal double FreeEnd => (Radius / Math.Sin(Angle)) + Extension;

        internal (double Station, double Azimuth, double Contact) Sample(double phase)
        {
            double tangential = BranchRadius * Math.Cos(phase);
            double normal = BranchRadius * Math.Sin(phase);
            double bodyRadial = Math.Sqrt(Math.Max(0, (Radius * Radius) - (tangential * tangential)));
            double contact = (bodyRadial - (normal * Math.Cos(Angle))) / Math.Sin(Angle);
            double station = Station + (normal * Math.Sin(Angle)) - (contact * Math.Cos(Angle));
            return (station, Azimuth + Math.Atan2(tangential, bodyRadial), contact);
        }

        internal bool Fits(double length)
        {
            for (int i = 0; i < 360; i++)
            {
                (double Station, double Azimuth, double Contact) section = Sample(Revolution * i / 360);
                if (section.Station < -1e-6 || section.Station > length + 1e-6 || section.Contact >= FreeEnd)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Whether this opening and another one cut into each other on the vessel surface.</summary>
        internal bool Overlaps(RadialVesselCut other)
        {
            (double X, double Y)[] first = Opening(Azimuth, 0);
            double offset = Turn(other.Azimuth - Azimuth) * Radius;
            (double X, double Y)[] second = other.Opening(other.Azimuth, offset);
            return first.Any(point => Contains(second, point)) || second.Any(point => Contains(first, point));

            static bool Contains((double X, double Y)[] outline, (double X, double Y) point)
            {
                bool inside = false;
                for (int i = 0, j = outline.Length - 1; i < outline.Length; j = i++)
                {
                    (double X, double Y) a = outline[i], b = outline[j];
                    if ((a.Y > point.Y) != (b.Y > point.Y) && point.X < a.X + ((point.Y - a.Y) * (b.X - a.X) / (b.Y - a.Y)))
                    {
                        inside = !inside;
                    }
                }
                return inside;
            }
        }

        // The opening unrolled around its own centre, so that it never splits at the seam.
        private (double X, double Y)[] Opening(double centre, double offset)
        {
            return [.. Enumerable.Range(0, 90).Select(i => Sample(Revolution * i / 90))
                .Select(point => (point.Station, offset + (Turn(point.Azimuth - centre) * Radius)))];
        }

        // The shortest signed angle.
        private static double Turn(double angle)
        {
            double normalized = Normalize(angle);
            return normalized > Math.PI ? normalized - Revolution : normalized;
        }

        internal static double Normalize(double angle)
        {
            double remainder = angle % Revolution;
            return remainder < 0 ? remainder + Revolution : remainder;
        }

        internal static double SheetSeam(IReadOnlyList<RadialVesselCut> cuts)
        {
            if (cuts.Count == 0)
            {
                return 0;
            }

            List<(double Start, double End)> covered = [];
            foreach (RadialVesselCut cut in cuts)
            {
                double start = cut.Azimuth - cut.HalfOpening;
                double end = cut.Azimuth + cut.HalfOpening;
                covered.Add((Math.Max(0, start), Math.Min(Revolution, end)));
                if (start < 0)
                {
                    covered.Add((start + Revolution, Revolution));
                }

                if (end > Revolution)
                {
                    covered.Add((0, end - Revolution));
                }
            }

            (double Start, double End)[] intervals = [.. covered.OrderBy(interval => interval.Start)];
            double firstStart = intervals[0].Start;
            double previousEnd = intervals[0].End;
            double largestGap = 0;
            double seam = 0;
            foreach ((double, double) interval in intervals.Skip(1).Append((firstStart + Revolution, firstStart + Revolution)))
            {
                double gap = interval.Item1 - previousEnd;
                if (gap > largestGap)
                {
                    largestGap = gap;
                    seam = Normalize(previousEnd + (gap * .5));
                }
                previousEnd = Math.Max(previousEnd, interval.Item2);
            }
            return seam;
        }

        internal void Develop(double seam, int samples, ArrayList tube, ArrayList tubeIndex, ArrayList leg, ArrayList legIndex)
        {
            (double Station, double Azimuth, double Contact)[] outline = [.. Enumerable.Range(0, samples).Select(i => Sample(Revolution * i / samples))];
            double datum = outline.Min(point => point.Contact);
            double wrap = Revolution * Radius;
            for (int i = 0; i < outline.Length; i++)
            {
                (double Station, double Azimuth, double Contact) from = outline[i];
                (double Station, double Azimuth, double Contact) to = outline[(i + 1) % outline.Length];
                double y1 = Normalize(from.Azimuth - seam) * Radius;
                double y2 = Normalize(to.Azimuth - seam) * Radius;
                double x1 = -from.Station;
                double x2 = -to.Station;
                if (Math.Abs(y1 - y2) > wrap * .5)
                {
                    bool increasing = y1 > y2;
                    double boundary = increasing ? wrap : 0;
                    double unwrapped = y2 + (increasing ? wrap : -wrap);
                    double crossing = x1 + ((x2 - x1) * (boundary - y1) / (unwrapped - y1));
                    Add(tube, tubeIndex, x1, y1, crossing, boundary);
                    Add(tube, tubeIndex, crossing, wrap - boundary, x2, y2);
                }
                else
                {
                    Add(tube, tubeIndex, x1, y1, x2, y2);
                }
                Add(leg, legIndex, datum - from.Contact, Revolution * BranchRadius * i / samples,
                    datum - to.Contact, Revolution * BranchRadius * (i + 1) / samples);
            }
            double free = datum - FreeEnd;
            double section = Revolution * BranchRadius;
            double cutAtSeam = datum - outline[0].Contact;
            Add(leg, legIndex, cutAtSeam, section, free, section, 1);
            Add(leg, legIndex, free, section, free, 0);
            Add(leg, legIndex, free, 0, cutAtSeam, 0, 1);
        }

        internal static void Add(ArrayList lines, ArrayList index, double x1, double y1, double x2, double y2, int color = 0)
        {
            if (x1 != x2 || y1 != y2)
            {
                _ = index.Add(new DrawingObject(2, lines.Add(new Line(x1, y1, x2, y2, color))));
            }
        }
    }
}
