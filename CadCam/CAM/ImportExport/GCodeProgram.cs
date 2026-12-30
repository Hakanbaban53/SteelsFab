using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.CAM.ImportExport
{
    internal enum ProgramMotionKind { Rapid, Feed, Cut, Mark }

    internal static partial class GCodeProgram
    {
        // Many controllers write a lone percent sign before and after the program.
        private const string TapeMarker = "%";

        [GeneratedRegex(@"\G([A-Z])\s*([+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+))", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
        private static partial Regex Word();

        [GeneratedRegex(@"\([^()]*\)|;.*$", RegexOptions.CultureInvariant)]
        private static partial Regex Comments();

        [GeneratedRegex(@"^N\s*[0-9]+\s*", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
        private static partial Regex LineNumber();

        internal static readonly CommonEnums.FileExtension[] FileTypes =
            [CommonEnums.FileExtension.ESSI, CommonEnums.FileExtension.XyGCode, CommonEnums.FileExtension.GCODE, CommonEnums.FileExtension.NC];

        internal static bool IsProgramExtension(string path)
        {
            return Path.GetExtension(path).ToUpperInvariant() is ".MPG" or ".NC" or ".CAM" or ".GCODE";
        }

        internal static EssiSimulationJob ReadFile(string name, string contents)
        {
            string extension = Path.GetExtension(name).ToUpperInvariant();
            if (extension is ".CAM" or ".GCODE")
            {
                return Read(contents, ajan: extension == ".CAM");
            }

            if (extension == ".NC")
            {
                using StringReader lines = new(contents);
                bool movement = false;
                bool gcode = false;
                bool legacyLayout = false;
                int operationWords = 0;
                bool firstBlock = true;
                while (lines.ReadLine() is { } raw)
                {
                    string block = LineNumber().Replace(Comments().Replace(raw, "").Trim(), "");
                    if (block.Length == 0 || block == TapeMarker)
                    {
                        continue;
                    }

                    if (firstBlock)
                    {
                        legacyLayout = block.Equals("G90", StringComparison.OrdinalIgnoreCase);
                        firstBlock = false;
                    }
                    movement |= block.Length > 1 && block[0] is '+' or '-' && char.IsAsciiDigit(block[1]);
                    if (block.ToUpperInvariant() is "M7" or "M07" or "M8" or "M08" or "M9" or "M09" or "M10")
                    {
                        operationWords++;
                    }

                    for (int index = 0; index < block.Length;)
                    {
                        while (index < block.Length && char.IsWhiteSpace(block[index]))
                        {
                            index++;
                        }

                        Match word = Word().Match(block, index);
                        if (!word.Success)
                        {
                            break;
                        }

                        char letter = char.ToUpperInvariant(word.Groups[1].Value[0]);
                        gcode |= letter == 'G';
                        if (letter == 'F' || (letter == 'G' && word.Groups[2].Value is "17" or "20" or "21"))
                        {
                            legacyLayout = false;
                        }

                        index += word.Length;
                    }
                }
                if (gcode && !movement)
                {
                    return Read(contents, ajan: legacyLayout && operationWords >= 2);
                }

                if (!movement || gcode)
                {
                    throw new InvalidDataException(LocalizedText.Get("Program.UnknownFormat"));
                }
            }
            else if (extension is not (".MPG" or ".CCA"))
            {
                throw new InvalidDataException(LocalizedText.Get("Program.UnknownFormat"));
            }

            using StringReader input = new(contents);
            EssiSimulationJob job = EssiSimulationJob.Read(input);
            return job.IsIncomplete || job.Contours.Count == 0
                ? throw new InvalidDataException(LocalizedText.Get("Program.UnknownFormat"))
                : job;
        }

        /// <summary>Whether both radii, in millimetres, are close enough to describe one arc.</summary>
        internal static bool IsArc(double startRadius, double endRadius, bool ajan, double units = 1)
        {
            // AJAN rounds every word to 0.1 mm, which can move the two radii apart by almost 0.3 mm, even on small lead arcs.
            double tolerance = ajan ? Math.Min(.3 * units, startRadius * .5) : Math.Max(.000002 * units, startRadius * 1e-8);
            return startRadius > 0 && endRadius > 0 && Math.Abs(startRadius - endRadius) <= tolerance;
        }

        internal static EssiSimulationJob Read(string contents, bool ajan)
        {
            using StringReader input = new(contents);
            EssiSimulationJob job = new() { IsGCode = true, IsAjan = ajan };
            UnitPoint position = new(0, 0);
            double units = 1;
            double feed = 0;
            bool incremental = false;
            bool absoluteCenter = false;
            bool ended = false;
            int motion = -1;
            int lineNumber = 0;
            ProgramMotionKind process = ProgramMotionKind.Feed;
            EssiSimulationContour? contour = null;
            while (input.ReadLine() is { } raw)
            {
                lineNumber++;
                string block = Comments().Replace(raw, "").Trim();
                if (block.Length == 0 || block == TapeMarker)
                {
                    continue;
                }

                if (ended)
                {
                    throw Error(raw, "Program.AfterEnd");
                }

                Dictionary<char, double> values = [];
                HashSet<int> modalGroups = [];
                double? machineCode = null;
                for (int index = 0; index < block.Length;)
                {
                    Match word = Word().Match(block, index);
                    if (!word.Success || !double.TryParse(word.Groups[2].Value,
                        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture, out double value) || !double.IsFinite(value))
                    {
                        throw Error(block[index..], "Program.InvalidWord");
                    }

                    char letter = char.ToUpperInvariant(word.Groups[1].Value[0]);
                    index += word.Length;
                    while (index < block.Length && char.IsWhiteSpace(block[index]))
                    {
                        index++;
                    }

                    switch (letter)
                    {
                        case 'G':
                            int group = value switch
                            {
                                0 or 1 or 2 or 3 => 1,
                                17 => 2,
                                20 or 21 => 3,
                                90 or 91 => 4,
                                90.1 or 91.1 => 5,
                                _ => throw Error(word.Value, "Program.Unsupported")
                            };
                            if (!modalGroups.Add(group))
                            {
                                throw Error(word.Value, "Program.Conflict");
                            }

                            switch (group)
                            {
                                case 1: motion = (int)value; break;
                                case 3: units = value == 20 ? 25.4 : 1; break;
                                case 4: incremental = value == 91; break;
                                case 5: absoluteCenter = value == 90.1; break;
                                default:
                                    break;
                            }
                            break;
                        case 'M':
                            if (machineCode.HasValue)
                            {
                                throw Error(word.Value, "Program.Conflict");
                            }

                            machineCode = value;
                            break;
                        case 'N' when value >= 0 && value == Math.Truncate(value):
                        case 'F' when value > 0:
                        case 'X' or 'Y' or 'I' or 'J':
                        case 'C' or 'D' when ajan:
                            if (!values.TryAdd(letter, value))
                            {
                                throw Error(word.Value, "Program.Conflict");
                            }

                            break;
                        default:
                            throw Error(word.Value, "Program.Unsupported");
                    }
                }

                bool hasCoordinates = values.Keys.Any(letter => letter is 'X' or 'Y' or 'I' or 'J');
                if (machineCode is { } code)
                {
                    if (hasCoordinates || modalGroups.Contains(1))
                    {
                        throw Error(block, "Program.Conflict");
                    }

                    contour = null;
                    switch (code)
                    {
                        case 2 or 30 when process == ProgramMotionKind.Feed:
                            ended = true;
                            break;
                        case 7 when ajan && process == ProgramMotionKind.Feed:
                            process = ProgramMotionKind.Cut;
                            break;
                        case 9 when ajan && process == ProgramMotionKind.Feed:
                            process = ProgramMotionKind.Mark;
                            break;
                        case 8 when ajan && process == ProgramMotionKind.Cut:
                        case 10 when ajan && process == ProgramMotionKind.Mark:
                            process = ProgramMotionKind.Feed;
                            break;
                        default:
                            throw Error(block, "Program.Unsupported");
                    }
                }

                if (values.TryGetValue('F', out double programmedFeed))
                {
                    feed = programmedFeed * units;
                    if (!double.IsFinite(feed))
                    {
                        throw Error(block, "Program.InvalidWord");
                    }
                }
                if (!hasCoordinates)
                {
                    continue;
                }

                if (motion < 0 || (motion == 0 && process != ProgramMotionKind.Feed))
                {
                    throw Error(block, "Program.Conflict");
                }

                UnitPoint end = new(Axis('X', position.XWhole, incremental), Axis('Y', position.YWhole, incremental));
                UnitPoint? center = null;
                bool hasCenter = values.ContainsKey('I') || values.ContainsKey('J');
                if (motion >= 2)
                {
                    if (!hasCenter || (absoluteCenter && (!values.ContainsKey('I') || !values.ContainsKey('J'))))
                    {
                        throw Error(block, "Program.InvalidArc");
                    }

                    center = new UnitPoint(Axis('I', position.XWhole, !absoluteCenter), Axis('J', position.YWhole, !absoluteCenter));
                    double startRadius = PointHelper.Distance(position, center.Value);
                    double endRadius = PointHelper.Distance(end, center.Value);
                    if (!IsArc(startRadius, endRadius, ajan, units))
                    {
                        throw Error(block, "Program.InvalidArc");
                    }
                }
                else if (hasCenter)
                {
                    throw Error(block, "Program.InvalidArc");
                }

                ProgramMotionKind kind = motion == 0 ? ProgramMotionKind.Rapid : process;
                UnitPoint bevel = values.ContainsKey('C') || values.ContainsKey('D')
                    ? new UnitPoint(values.GetValueOrDefault('C'), values.GetValueOrDefault('D')) : UnitPoint.Empty;
                EssiSimulationMove move = new(position, end, center, motion == 3, bevel, lineNumber);
                if (!double.IsFinite(move.Length))
                {
                    throw Error(block, "Program.InvalidWord");
                }

                if (move.Length > 0)
                {
                    if (contour == null || contour.ProgramMotion != kind || contour.FeedRate != feed)
                    {
                        contour = new EssiSimulationContour(kind == ProgramMotionKind.Mark, "", feed, lineNumber, position)
                        {
                            ProgramMotion = kind,
                            Contact = position
                        };
                        job.Add(contour);
                    }
                    contour.Add(move);
                    contour.LeadOut = end;
                }
                position = end;

                double Axis(char letter, double previous, bool relative)
                {
                    double coordinate = values.TryGetValue(letter, out double word)
                        ? (word * units) + (relative ? previous : 0) : previous;
                    return !double.IsFinite(coordinate) ? throw Error(block, "Program.InvalidWord") : coordinate;
                }
            }

            return (!ajan && !ended) || process != ProgramMotionKind.Feed || !job.Contours.Any(row =>
                ajan ? row.ProgramMotion is ProgramMotionKind.Cut or ProgramMotionKind.Mark : row.ProgramMotion == ProgramMotionKind.Feed)
                ? throw Error("", "Program.Incomplete")
                : job;
            InvalidDataException Error(string command, string reason)
            {
                return new(string.Format(CultureInfo.CurrentCulture,
                LocalizedText.GetRequired("Program.LineError"), lineNumber, command, LocalizedText.Get(reason)));
            }
        }
    }
}
