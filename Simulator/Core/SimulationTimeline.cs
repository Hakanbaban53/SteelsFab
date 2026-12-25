using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;

namespace SteelsFab.Simulator.Core
{
    internal enum PlaybackSound { Silent, Traverse, Preflow, Ignition, Piercing, Settling, Cutting, Postflow }

    internal sealed class TimelineStep
    {
        internal TimeSpan Start;
        internal TimeSpan End;
        internal int Contour;
        internal int Segment;
        internal int Line;
        internal UnitPoint From;
        internal UnitPoint To;
        internal double FromDepth;
        internal double ToDepth;
        internal double TiltFrom;
        internal double TiltTo;
        internal double AzimuthFrom;
        internal double AzimuthTo;
        internal PlaybackSound Phase;

        internal double ProgressAt(TimeSpan time)
        {
            return Math.Max(0, Math.Min(1, (time - Start).Ticks / (double)(End - Start).Ticks));
        }
    }

    internal readonly struct PlaybackMotion(UnitPoint from, UnitPoint to, double length, int line,
        bool lineGeometry, bool marking, bool cutting, int feedChange, UnitPoint? bevel, bool rapid = false)
    {
        internal readonly UnitPoint From = from;
        internal readonly UnitPoint To = to;
        internal readonly double Length = length;
        internal readonly int Line = line;
        internal readonly bool IsLine = lineGeometry;
        internal readonly bool IsRapid = rapid;
        internal readonly bool IsMarking = marking;
        internal readonly bool IsCutting = cutting;
        internal readonly int FeedChange = feedChange;
        internal readonly UnitPoint? Bevel = bevel;
    }

    internal sealed class PlaybackContour(PlaybackMotion[] motions, int travelLine, double feed, UnitPoint? entry = null)
    {
        internal PlaybackMotion[] Motions => motions;
        internal int TravelLine => travelLine;
        internal double Feed => feed;
        internal UnitPoint Entry => entry ?? motions[0].From;
    }

    internal readonly struct PlaybackParameters(double speed, double travelSpeed, double markingSpeed, bool laser,
        double pierceSeconds, double cutDepth, double travelDepth, TimeSpan lift, TimeSpan lower)
    {
        internal readonly double Speed = speed;
        internal readonly double TravelSpeed = travelSpeed;
        internal readonly double MarkingSpeed = markingSpeed;
        internal readonly bool Laser = laser;
        internal readonly double PierceSeconds = pierceSeconds;
        internal readonly double CutDepth = cutDepth;
        internal readonly double TravelDepth = travelDepth;
        internal readonly TimeSpan Lift = lift;
        internal readonly TimeSpan Lower = lower;
    }

    internal sealed class SimulationTimeline
    {
        internal List<TimelineStep> Steps { get; } = [];
        internal TimeSpan[] ContourEntryTimes { get; private init; } = [];
        internal TimelineStep?[][] MotionSteps { get; private init; } = [];
        internal TimeSpan Duration { get; private set; }

        internal static SimulationTimeline Build(IReadOnlyList<PlaybackContour> contours, UnitPoint homePosition,
            int lineCount, PlaybackParameters parameters, bool useProgramTravel = false)
        {
            SimulationTimeline result = new()
            {
                ContourEntryTimes = new TimeSpan[contours.Count],
                MotionSteps = new TimelineStep?[contours.Count][]
            };
            if (contours.Count == 0)
            {
                return result;
            }

            bool laser = parameters.Laser;
            TimeSpan pierceTime = TimeSpan.FromSeconds(parameters.PierceSeconds > 0 ? parameters.PierceSeconds : .5);
            UnitPoint cursor = homePosition;
            double feed = parameters.Speed;
            double cutDepth = parameters.CutDepth;
            double travelDepth = parameters.TravelDepth;
            TimelineStep? lastMotion = null;
            for (int contour = 0; contour <= contours.Count; contour++)
            {
                bool home = contour == contours.Count;
                int line = home ? lineCount : contours[contour].TravelLine;
                UnitPoint start = home ? homePosition : contours[contour].Entry;
                if (home && useProgramTravel)
                {
                    break;
                }

                if (!useProgramTravel)
                {
                    TimelineStep? lift = result.AddStep(contour, -1, line, cursor, cursor, cutDepth, travelDepth, parameters.Lift);
                    if (lift != null && lastMotion != null)
                    {
                        lift.TiltFrom = lastMotion.TiltTo;
                        lift.AzimuthFrom = lastMotion.AzimuthTo;
                        lift.AzimuthTo = lift.AzimuthFrom;
                    }
                    _ = result.AddStep(contour, -1, line, cursor, start, travelDepth, travelDepth,
                        TravelTime(PointHelper.Distance(cursor, start), parameters.TravelSpeed), PlaybackSound.Traverse);
                    _ = result.AddStep(contour, -1, line, start, start, travelDepth, cutDepth, parameters.Lower);
                }
                if (home)
                {
                    break;
                }

                result.ContourEntryTimes[contour] = result.Duration;
                PlaybackMotion[] motions = contours[contour].Motions;
                if (contours[contour].Feed > 0)
                {
                    feed = contours[contour].Feed;
                }

                bool cutting = motions[0].IsCutting;
                if (cutting)
                {
                    AddProcess(PlaybackSound.Preflow, TimeSpan.FromMilliseconds(laser ? 240 : 550));
                    if (!laser)
                    {
                        AddProcess(PlaybackSound.Ignition, TimeSpan.FromMilliseconds(130));
                    }

                    AddProcess(PlaybackSound.Piercing, pierceTime);
                    AddProcess(PlaybackSound.Settling, TimeSpan.FromMilliseconds(laser ? 95 : 155));
                }

                result.MotionSteps[contour] = new TimelineStep?[motions.Length];
                cursor = start;
                double previousAzimuth = 0;
                double azimuth = 0;
                int previousLine = -1;
                double tilt = 0;
                lastMotion = null;
                for (int segment = 0; segment < motions.Length; segment++)
                {
                    PlaybackMotion motion = motions[segment];
                    if (motion.FeedChange > 0)
                    {
                        feed = motion.FeedChange;
                    }

                    double speed = motion.IsRapid ? parameters.TravelSpeed : motion.IsMarking && !useProgramTravel ? parameters.MarkingSpeed : feed;
                    TimeSpan duration = TravelTime(motion.Length, speed);
                    if (duration <= TimeSpan.Zero)
                    {
                        continue;
                    }

                    int motionLine = motion.Line;
                    if (motionLine > 0)
                    {
                        line = motionLine;
                    }

                    if (motionLine != previousLine)
                    {
                        previousAzimuth = azimuth;
                        tilt = motion.Bevel?.YWhole ?? 0;
                        if (motion.Bevel is UnitPoint bevel)
                        {
                            azimuth = previousAzimuth + Math.IEEERemainder(bevel.XWhole - previousAzimuth, 360);
                        }

                        previousLine = motionLine;
                    }
                    cursor = motion.To;
                    double depth = motion.IsRapid ? travelDepth : cutDepth;
                    TimelineStep step = result.AddStep(contour, segment, line, motion.From, cursor, depth, depth, duration,
                        motion.IsRapid ? PlaybackSound.Traverse : motion.IsCutting ? PlaybackSound.Cutting : PlaybackSound.Silent)!;
                    step.TiltFrom = step.TiltTo = tilt;
                    step.AzimuthFrom = motion.IsLine || tilt == 0 ? azimuth : previousAzimuth;
                    step.AzimuthTo = azimuth;
                    if (!motion.IsLine && tilt != 0)
                    {
                        if (segment + 1 < motions.Length && motions[segment + 1].Line == motionLine)
                        {
                            step.AzimuthTo = (previousAzimuth + azimuth) / 2;
                        }
                        else if (segment > 0 && motions[segment - 1].Line == motionLine)
                        {
                            step.AzimuthFrom = (previousAzimuth + azimuth) / 2;
                        }
                    }
                    result.MotionSteps[contour][segment] = lastMotion = step;
                }
                if (cutting)
                {
                    TimelineStep postflow = result.AddStep(contour, -1, line, cursor, cursor, cutDepth, cutDepth,
                        TimeSpan.FromMilliseconds(laser ? 180 : 360), PlaybackSound.Postflow)!;
                    if (lastMotion != null)
                    {
                        postflow.TiltFrom = postflow.TiltTo = lastMotion.TiltTo;
                        postflow.AzimuthFrom = postflow.AzimuthTo = lastMotion.AzimuthTo;
                    }
                }

                void AddProcess(PlaybackSound phase, TimeSpan duration)
                {
                    _ = result.AddStep(contour, -1, line, start, start, cutDepth, cutDepth, duration, phase);
                }
            }
            return result;
        }

        internal static TimelineStep StepAt(IReadOnlyList<TimelineStep> steps, TimeSpan time)
        {
            int low = 0;
            int high = steps.Count - 1;
            while (low < high)
            {
                int middle = low + ((high - low) / 2);
                if (time < steps[middle].End)
                {
                    high = middle;
                }
                else
                {
                    low = middle + 1;
                }
            }
            return steps[low];
        }

        private static TimeSpan TravelTime(double distance, double speed)
        {
            double minutes = distance / speed;
            return double.IsNaN(minutes) || minutes <= 0
                ? TimeSpan.Zero
                : minutes >= TimeSpan.MaxValue.TotalMinutes
                ? throw new System.IO.InvalidDataException("The simulated travel time exceeds the supported duration.")
                : TimeSpan.FromMinutes(minutes);
        }

        private TimelineStep? AddStep(int contour, int segment, int line, UnitPoint from, UnitPoint to,
            double fromDepth, double toDepth, TimeSpan duration, PlaybackSound phase = PlaybackSound.Silent)
        {
            if (duration <= TimeSpan.Zero)
            {
                return null;
            }

            TimelineStep step = new()
            {
                Start = Duration,
                End = Duration + duration,
                Contour = contour,
                Segment = segment,
                Line = line,
                From = from,
                To = to,
                FromDepth = fromDepth,
                ToDepth = toDepth,
                Phase = phase
            };
            Steps.Add(step);
            Duration = step.End;
            return step;
        }
    }
}
