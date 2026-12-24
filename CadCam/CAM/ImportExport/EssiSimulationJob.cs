using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.IO;

namespace SteelsCAM.CadCam.CAM.ImportExport
{
    internal sealed class EssiSimulationJob
    {
        private readonly List<EssiSimulationContour> contours = [];

        public EssiHeaderDetail? Header { get; private set; }
        public IReadOnlyList<EssiSimulationContour> Contours => contours;
        public bool IsIncomplete { get; private set; }
        internal bool IsGCode { get; init; }
        internal bool IsAjan { get; init; }
        internal void Add(EssiSimulationContour contour)
        {
            contours.Add(contour);
        }

        public static EssiSimulationJob Read(TextReader input)
        {
            ArgumentNullException.ThrowIfNull(input);
            EssiSimulationJob job = new();
            UnitPoint position = new(0, 0);
            UnitPoint current = position;
            UnitPoint leadIn = new(0, 0);
            int lineNumber = 0;
            int travelLine = 0;
            double feed = -1;
            string shapeId = string.Empty;
            string? command;
            while ((command = ReadLine()) != null)
            {
                switch (command.Trim())
                {
                    case "3":
                        EssiHeaderDetail? header = ESSIImportExport.ReadEssiComment(input, ref command, ref lineNumber, ref shapeId);
                        if (header != null)
                        {
                            job.Header = header;
                            current = position = header.OriginPoint;
                        }
                        if (command == null)
                        {
                            return Incomplete();
                        }

                        break;
                    case "5":
                        travelLine = lineNumber + 1;
                        while ((command = ReadLine()) != null && command.Trim() != "6")
                        {
                            List<UnitPoint> points = ESSIImportExport.ReadMove(command, ref position, out _);
                            if (points.Count > 0)
                            {
                                current = points[^1];
                                leadIn = position;
                            }
                        }
                        if (command == null)
                        {
                            return Incomplete();
                        }

                        break;
                    case "7":
                    case "9":
                        bool marking = command.Trim() == "9";
                        EssiSimulationContour contour = new(marking, shapeId, feed, travelLine, leadIn);
                        if (!ReadContour(contour, marking ? "10" : "8"))
                        {
                            return Incomplete();
                        }

                        if (contour.Moves.Count == 0)
                        {
                            break;
                        }

                        job.contours.Add(contour);
                        shapeId = string.Empty;
                        leadIn = new UnitPoint(0, 0);
                        travelLine = 0;
                        break;
                    case "39":
                        string? programmedFeed = ReadLine();
                        if (programmedFeed == null)
                        {
                            return Incomplete();
                        }

                        _ = ESSIImportExport.TryReadNumber(programmedFeed, out feed);
                        break;
                    default:
                        break;
                }
            }
            return job;

            string? ReadLine()
            {
                string? line = input.ReadLine();
                if (line != null)
                {
                    lineNumber++;
                }

                return line;
            }

            bool ReadContour(EssiSimulationContour contour, string endCommand)
            {
                int entryAttempts = 0;
                string? line;
                while ((line = ReadLine()) != null && line.Trim() != endCommand)
                {
                    // The existing simulator treats up to two leading rows as the lead-in.
                    bool entry = contour.Moves.Count == 0 && entryAttempts++ < 2;
                    List<UnitPoint> points = ESSIImportExport.ReadMove(line, ref position, out UnitPoint bevel);
                    if (points.Count == 0)
                    {
                        if (!entry && !contour.IsMarking && line.Trim().ConvertToInt32Safe() == 39)
                        {
                            string? programmedFeed = ReadLine();
                            if (programmedFeed == null)
                            {
                                return false;
                            }

                            _ = ESSIImportExport.TryReadNumber(programmedFeed, out double feedValue);
                            int overrideFeed = feedValue.ConvertToInt32Safe();
                            contour.Add(new EssiSimulationMove(position, position, null, false, UnitPoint.Empty, lineNumber, overrideFeed));
                        }
                        continue;
                    }

                    UnitPoint end = points[0];
                    UnitPoint? center = (entry ? points.Count > 1 : points.Count == 2) ? points[1] : null;
                    bool counterClockwise = center.HasValue && line.Split('#')[0].TrimEnd() is [.., '+'];
                    if (entry)
                    {
                        contour.Contact = end;
                        if (center.HasValue)
                        {
                            contour.LeadInArcCenter = center.Value;
                        }
                    }
                    else
                    {
                        contour.LeadOut = end;
                        contour.LeadOutArcCenter = center ?? new UnitPoint(0, 0);
                    }

                    if (!entry || center.HasValue || !current.IsEqual(end))
                    {
                        // In a marking block the legacy reader keeps the bevel only for an entry circle.
                        if (contour.IsMarking && (!entry || !center.HasValue || !current.IsEqual(end)))
                        {
                            bevel = UnitPoint.Empty;
                        }

                        contour.Add(new EssiSimulationMove(current, end, center, counterClockwise, bevel, lineNumber));
                        if (center.HasValue && current.IsEqual(end) && (!contour.IsMarking || entry))
                        {
                            contour.CircleCounterClockwise = counterClockwise;
                        }
                    }
                    current = end;
                }
                if (contour.IsMarking)
                {
                    contour.Contact = contour.LeadIn;
                }

                return line != null;
            }

            EssiSimulationJob Incomplete()
            {
                job.IsIncomplete = true;
                return job;
            }
        }
    }

    internal sealed class EssiSimulationContour
    {
        private readonly List<EssiSimulationMove> moves = [];

        internal EssiSimulationContour(bool marking, string shapeId, double feedRate, int travelLine, UnitPoint leadIn)
        {
            IsMarking = marking;
            ShapeId = shapeId;
            FeedRate = feedRate;
            TravelLine = travelLine;
            LeadIn = leadIn;
        }

        public bool IsMarking { get; }
        internal ProgramMotionKind? ProgramMotion { get; init; }
        public string ShapeId { get; }
        public double FeedRate { get; }
        public int TravelLine { get; }
        public UnitPoint LeadIn { get; }
        public UnitPoint LeadOut { get; internal set; }
        public UnitPoint Contact { get; internal set; }
        public UnitPoint LeadInArcCenter { get; internal set; }
        public UnitPoint LeadOutArcCenter { get; internal set; }
        internal bool? CircleCounterClockwise { get; set; }
        public IReadOnlyList<EssiSimulationMove> Moves => moves;

        internal void Add(EssiSimulationMove move)
        {
            moves.Add(move);
        }
    }

    internal readonly struct EssiSimulationMove : IEquatable<EssiSimulationMove>
    {
        internal EssiSimulationMove(UnitPoint start, UnitPoint end, UnitPoint? center, bool counterClockwise,
            UnitPoint bevel, int line, int? feedOverride = null)
        {
            Start = start;
            End = end;
            Center = center;
            CounterClockwise = counterClockwise;
            Bevel = bevel;
            Line = line;
            FeedOverride = feedOverride;
        }

        public UnitPoint Start { get; }
        public UnitPoint End { get; }
        public UnitPoint? Center { get; }
        public bool CounterClockwise { get; }
        public UnitPoint Bevel { get; }
        public int Line { get; }
        public int? FeedOverride { get; }
        public bool IsCircle => Center.HasValue && Start.XWhole == End.XWhole && Start.YWhole == End.YWhole;
        public double Radius => Center.HasValue ? PointHelper.Distance(End, Center.Value) : 0;

        public double Length => Center.HasValue ? Radius * Math.Abs(Sweep) : PointHelper.Distance(Start, End);

        public UnitPoint At(double fraction)
        {
            if (fraction <= 0)
            {
                return Start;
            }

            if (fraction >= 1)
            {
                return End;
            }

            if (!Center.HasValue)
            {
                return Start + ((End - Start) * fraction);
            }

            UnitPoint center = Center.Value;
            double angle = StartAngle(center) + (Sweep * fraction);
            double radius = Radius;
            return new UnitPoint(center.XWhole + (radius * Math.Cos(angle)), center.YWhole + (radius * Math.Sin(angle)));
        }

        public double Sweep
        {
            get
            {
                if (!Center.HasValue)
                {
                    return 0;
                }

                if (IsCircle)
                {
                    return CounterClockwise ? Math.PI * 2 : -Math.PI * 2;
                }

                UnitPoint center = Center.Value;
                double delta = Math.Atan2(End.YWhole - center.YWhole, End.XWhole - center.XWhole) - StartAngle(center);
                if (CounterClockwise && delta < 0)
                {
                    delta += Math.PI * 2;
                }
                else if (!CounterClockwise && delta > 0)
                {
                    delta -= Math.PI * 2;
                }

                return delta;
            }
        }

        private double StartAngle(UnitPoint center)
        {
            return Math.Atan2(Start.YWhole - center.YWhole, Start.XWhole - center.XWhole);
        }

        public override bool Equals(object? obj)
        {
            return obj is EssiSimulationMove move && Equals(move);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Coordinates(Start), Coordinates(End), CenterCoordinates, CounterClockwise,
                Coordinates(Bevel), Line, FeedOverride);
        }

        public static bool operator ==(EssiSimulationMove left, EssiSimulationMove right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(EssiSimulationMove left, EssiSimulationMove right)
        {
            return !(left == right);
        }

        public bool Equals(EssiSimulationMove other)
        {
            return Coordinates(Start).Equals(Coordinates(other.Start))
                && Coordinates(End).Equals(Coordinates(other.End))
                && Nullable.Equals(CenterCoordinates, other.CenterCoordinates)
                && CounterClockwise == other.CounterClockwise
                && Coordinates(Bevel).Equals(Coordinates(other.Bevel))
                && Line == other.Line
                && FeedOverride == other.FeedOverride;
        }

        private (double X, double Y)? CenterCoordinates => Center.HasValue ? Coordinates(Center.Value) : null;

        private static (double X, double Y) Coordinates(UnitPoint point)
        {
            return (point.XWhole, point.YWhole);
        }
    }
}
