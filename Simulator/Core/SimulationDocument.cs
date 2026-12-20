using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.Localization;

namespace SteelsCAM.Simulator
{
    internal sealed class SimulationDocument
    {
        private readonly PlaybackContour[] playback;
        private readonly UnitPoint plotOffset;

        internal SimulationDocument(string name, string codes, RectangleF canvas = default, RectangleF fallbackSheet = default)
        {
            Name = name;
            Contents = codes;
            Job = GCodeProgram.ReadFile(name, codes);
            using StringReader commands = new(codes);
            List<string> lines = [];
            for (string line = commands.ReadLine(); line != null; line = commands.ReadLine())
            {
                lines.Add(line);
            }

            Lines = [.. lines];

            ESSIImportExport.EssiHeaderDetail header = Job.Header;
            UnitPoint origin = header?.OriginPoint ?? default;
            if (header != null)
            {
                canvas = RectangleF.FromLTRB(canvas.Left, canvas.Top, header.SheetWidth.GetValueOrDefault(), header.SheetHeight.GetValueOrDefault());
            }

            if (canvas.IsZero && Job.Contours.Count > 0)
            {
                UnitPoint[] points = [.. Job.Contours.SelectMany(contour => contour.Moves.SelectMany(Extents)
                    .Append(contour.LeadIn).Append(contour.LeadOut))];
                canvas = RectangleF.FromLTRB(points.Min(point => point.XWhole), points.Min(point => point.YWhole),
                    points.Max(point => point.XWhole) + 10, points.Max(point => point.YWhole) + 10);
                canvas.Width += canvas.X;
                canvas.Height += canvas.Y;
            }
            Sheet = canvas.IsZero ? fallbackSheet : canvas;
            plotOffset = new UnitPoint(0, -(Sheet.Height + Sheet.Y));
            Home = Job.IsGCode ? Job.Contours[0].LeadIn + plotOffset
                : new UnitPoint(origin.XWhole, origin.YWhole - Sheet.Height);

            Motions = new DrawingMotion[Job.Contours.Count][];
            OpenContours = new bool[Job.Contours.Count];
            Operations = new CommonEnums.eOperationMode[Job.Contours.Count];
            playback = new PlaybackContour[Job.Contours.Count];
            double previousFeed = -1;
            for (int i = 0; i < Job.Contours.Count; i++)
            {
                EssiSimulationContour contour = Job.Contours[i];
                OpenContours[i] = !contour.IsMarking && !IsClosed(contour.Moves);
                bool lastOpenLinearContour = i == Job.Contours.Count - 1 && contour.Moves.All(move => !move.Center.HasValue);
                CommonEnums.eOperationMode operation = contour.IsMarking ? CommonEnums.eOperationMode.Marking
                    : OpenContours[i] && !lastOpenLinearContour ? CommonEnums.eOperationMode.OpenShape
                    : CommonEnums.eOperationMode.Cutting;
                operation = contour.ProgramMotion switch
                {
                    ProgramMotionKind.Rapid => CommonEnums.eOperationMode.CommoncutIgnore,
                    ProgramMotionKind.Feed => CommonEnums.eOperationMode.Loop,
                    ProgramMotionKind.Cut => CommonEnums.eOperationMode.Cutting,
                    ProgramMotionKind.Mark => throw new NotImplementedException(),
                    null => throw new NotImplementedException(),
                    _ => operation
                };
                Operations[i] = operation;
                int travelLine = contour.TravelLine > 0 ? contour.TravelLine : contour.Moves[0].Line;
                Motions[i] = [.. ExpandMoves(contour, operation)];
                double feed = 0;
                if (contour.FeedRate > 0 && contour.FeedRate != previousFeed)
                {
                    feed = contour.FeedRate;
                    previousFeed = feed;
                }
                PlaybackMotion[] motions = [.. Motions[i].Select(move => new PlaybackMotion(move.PointAt(0), move.PointAt(1), move.Length, move.Line,
                    move.IsLine, contour.IsMarking, move.IsCutting, move.Move.FeedOverride ?? 0,
                    Job.IsGCode ? (move.Move.Bevel.IsEmpty ? null : move.Move.Bevel) : ReadBevel(move.Line),
                    contour.ProgramMotion == ProgramMotionKind.Rapid))];
                playback[i] = new PlaybackContour(motions, travelLine, feed, contour.LeadIn + plotOffset);
            }
        }

        internal string Name { get; }
        internal string Contents { get; }
        internal string[] Lines { get; }
        internal RectangleF Sheet { get; }
        internal EssiSimulationJob Job { get; }
        internal DrawingMotion[][] Motions { get; }
        internal bool[] OpenContours { get; }
        internal CommonEnums.eOperationMode[] Operations { get; }
        internal UnitPoint Home { get; }

        internal string ProgramContourTitle(int contour)
        {
            return Job.Contours[contour].ProgramMotion switch
            {
                ProgramMotionKind.Rapid => LocalizedText.Get("Program.Rapid"),
                ProgramMotionKind.Feed => LocalizedText.Get("Program.Feed"),
                ProgramMotionKind.Cut => throw new NotImplementedException(),
                ProgramMotionKind.Mark => throw new NotImplementedException(),
                null => throw new NotImplementedException(),
                _ => null
            };
        }

        internal UnitPoint Entry(int contour)
        {
            return playback[contour].Entry;
        }

        internal UnitPoint PreviewExit(int contour)
        {
            return Job.Contours[contour].LeadOut + plotOffset;
        }

        internal SimulationTimeline BuildTimeline(PlaybackParameters parameters)
        {
            return SimulationTimeline.Build(playback, Home, Lines.Length, parameters, Job.IsGCode);
        }

        internal SimulationTimeline BuildTimeline(double speed)
        {
            return BuildTimeline(new PlaybackParameters(speed, 15000, 6350, false, .5, 3, 12,
                TimeSpan.FromSeconds(1.2), TimeSpan.FromSeconds(1.2)));
        }

        private IEnumerable<DrawingMotion> ExpandMoves(EssiSimulationContour contour, CommonEnums.eOperationMode operation)
        {
            foreach (EssiSimulationMove move in contour.Moves)
            {
                CommonEnums.eOperationMode mode = move.FeedOverride.HasValue ? CommonEnums.eOperationMode.CommoncutIgnore : operation;
                if (Math.Abs(move.Sweep) > Math.PI + 1e-8)
                {
                    yield return new DrawingMotion(move, 0, .5, plotOffset, mode);
                    yield return new DrawingMotion(move, .5, 1, plotOffset, mode);
                }
                else
                {
                    yield return new DrawingMotion(move, 0, 1, plotOffset, mode);
                }
            }
        }

        private UnitPoint? ReadBevel(int line)
        {
            string command = Lines[line - 1];
            int delimiter = command.LastIndexOf('#');
            if (delimiter < 0)
            {
                return null;
            }

            ReadOnlySpan<char> angles = command.AsSpan(delimiter + 1);
            int sign = Math.Max(angles.LastIndexOf('+'), angles.LastIndexOf('-'));
            return sign > 0 &&
                double.TryParse(angles[..sign], NumberStyles.Float, CultureInfo.InvariantCulture, out double azimuth) &&
                double.TryParse(angles[sign..], NumberStyles.Float, CultureInfo.InvariantCulture, out double tilt)
                ? new UnitPoint(azimuth, tilt)
                : null;
        }

        private static IEnumerable<UnitPoint> Extents(EssiSimulationMove move)
        {
            yield return move.Start;
            yield return move.End;
            if (move.Center is not { } center || move.Sweep == 0)
            {
                yield break;
            }

            double start = Math.Atan2(move.Start.YWhole - center.YWhole, move.Start.XWhole - center.XWhole);
            double sweep = move.Sweep;
            for (int i = 0; i < 4; i++)
            {
                double angle = i * Math.PI / 2;
                double offset = sweep > 0 ? angle - start : start - angle;
                offset = ((offset % Math.Tau) + Math.Tau) % Math.Tau;
                if (offset < Math.Abs(sweep))
                {
                    yield return new UnitPoint(center.XWhole + (move.Radius * Math.Cos(angle)), center.YWhole + (move.Radius * Math.Sin(angle)));
                }
            }
        }

        private static bool IsClosed(IReadOnlyList<EssiSimulationMove> moves)
        {
            UnitPoint? first = null;
            UnitPoint? last = null;
            bool closed = false;
            foreach (EssiSimulationMove move in moves)
            {
                if (move.IsCircle)
                {
                    closed = true;
                    continue;
                }
                if (move.Length <= 0)
                {
                    continue;
                }

                if (!last.HasValue || !last.Value.IsConnected(move.Start, .1))
                {
                    if (first.HasValue && !last.Value.IsConnected(first.Value, .1))
                    {
                        return false;
                    }

                    first = move.Start;
                }
                last = move.End;
                if (last.Value.IsConnected(first.Value, .1))
                {
                    closed = true;
                    first = last = null;
                }
            }
            return closed && !first.HasValue;
        }
    }

    internal readonly struct DrawingMotion(EssiSimulationMove move, double from, double to, UnitPoint offset,
        CommonEnums.eOperationMode operation)
    {
        internal EssiSimulationMove Move => move;
        internal CommonEnums.eOperationMode Operation => operation;
        internal int Line => move.Line;
        internal double Length => move.Length * (to - from);
        internal bool IsLine => !move.Center.HasValue;
        internal bool IsCutting => operation is CommonEnums.eOperationMode.Cutting or CommonEnums.eOperationMode.OpenShape;
        internal UnitPoint PointAt(double progress)
        {
            return move.At(from + ((to - from) * progress)) + offset;
        }

        internal UnitPoint[] Sample(double distance)
        {
            UnitPoint start = PointAt(0);
            UnitPoint end = PointAt(1);
            if (IsLine)
            {
                return [start, end];
            }

            double sweepDegrees = Math.Abs(move.Sweep) * (to - from) * 180 / Math.PI;
            double sectionsByDistance = Math.Ceiling(Length / distance);
            int sections = (int)Math.Max(1, Math.Clamp(sectionsByDistance,
                Math.Ceiling(sweepDegrees / 3), Math.Ceiling(sweepDegrees)));
            UnitPoint[] points = new UnitPoint[sections + 1];
            points[0] = start;
            points[^1] = end;
            for (int i = 1; i < sections; i++)
            {
                points[i] = PointAt((double)i / sections);
            }

            return points;
        }
    }
}
