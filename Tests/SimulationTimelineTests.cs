using SteelsCAM.Simulator.Core;
using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Storage;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using ProtoBuf;
using SteelsCAM.CadCam.CAM.ImportExport;
using SteelsCAM.Simulator.Visuals;
using Xunit;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using Avalonia;
using System.Collections.Generic;

namespace SteelsCAM.Tests
{
    /// <summary>Simulation timeline tests.</summary>
    public sealed class SimulationTimelineTests
    {
        private static readonly int[] ExpectedTriangles = [70, 71, 0, 0, 71, 1];

        internal static string Fixture(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, "Fixtures", "Simulation", name);
        }

        /// <summary>Simulator reads existing application settings.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void SimulatorReadsExistingApplicationSettings(bool legacy)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelscam-sim-profile-");
            try
            {
                string path = Path.Combine(directory.FullName, "AppConfigSetting.xml");
                ApplicationSettingsFixture settings = new()
                {
                    Width = 120,
                    Units = CommonEnums.EMeasurementUnit.INCH,
                    MaterialId = 42,
                    Bevel = new BevelSetting { WorkDistance = .25 },
                    IsMute = true,
                    UnrelatedSetting = "Existing drawing preference"
                };
                if (legacy)
                {
                    using FileStream output = File.Create(path);
                    output.Write("PB"u8);
                    Serializer.Serialize(output, settings);
                }
                else
                {
                    ConfigurationOverrides.Save(path, settings, new ApplicationSettingsFixture());
                }

                Configuration profile = ConfigurationOverrides.Load(path, Configuration.CreateApplicationDefaults);

                Assert.Equal(120, profile.SimulationSheet.Width);
                Assert.Equal(CommonEnums.EMeasurementUnit.INCH, profile.SimulationMeasurementUnit);
                Assert.Equal(.03937, profile.SimulationUnitScale);
                Assert.Equal(42, profile.MaterialId);
                Assert.Equal(.25, profile.BevelSetting.WorkDistance);
                Assert.True(profile.IsMute);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [ProtoContract]
        private sealed class ApplicationSettingsFixture
        {
            [ProtoMember(28)] public double Width { get; set; }
            [ProtoMember(43)] public int MaterialId { get; set; }
            [ProtoMember(58)] public CommonEnums.EMeasurementUnit Units { get; set; }
            [ProtoMember(74, AsReference = true)] public BevelSetting? Bevel { get; set; }
            [ProtoMember(104)] public bool IsMute { get; set; }
            [ProtoMember(101)] public string? UnrelatedSetting { get; set; }
        }

        /// <summary>Job audio sustains the arc through plasma settling.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void JobAudioSustainsTheArcThroughPlasmaSettling(bool laser)
        {
            string file = Fixture("standard-reference.mpg");
            SimulationDocument document = new(file, File.ReadAllText(file));
            PlaybackParameters parameters = new(3000, 15000, 6350, laser, .1, 3, 12,
                TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(100));
            SimulationTimeline schedule = document.BuildTimeline(parameters);
            SimulationAudioCue[] cues = SimulationAudioCue.FromTimeline(schedule.Steps);

            Assert.Equal(schedule.Steps.Count(step => step.Phase == PlaybackSound.Piercing),
                cues.Count(cue => cue.Phase == PlaybackSound.Piercing));
            Assert.All(cues, cue => Assert.True(cue.Phase is PlaybackSound.Piercing or PlaybackSound.Cutting));
            Assert.All(cues.Where(cue => cue.Phase == PlaybackSound.Piercing), cue => Assert.Equal(!laser, cue.SustainArc));
            foreach (TimelineStep step in schedule.Steps)
            {
                PlaybackSound phase = !laser && step.Phase == PlaybackSound.Settling ? PlaybackSound.Cutting : step.Phase;
                bool sound = phase is PlaybackSound.Piercing or PlaybackSound.Cutting;
                Assert.Equal(sound, cues.Any(cue => cue.Start <= step.Start && cue.End >= step.End && cue.Phase == phase));
                if (!sound)
                {
                    Assert.DoesNotContain(cues, cue => cue.Start < step.End && cue.End > step.Start);
                }
            }
        }

        /// <summary>Plasma arc remains audible after the strike and through settling.</summary>
        [Theory]
        [InlineData(1)]
        [InlineData(4)]
        public void PlasmaArcRemainsAudibleAfterTheStrikeAndThroughSettling(int speed)
        {
            TimelineStep[] steps =
            [
                Step(PlaybackSound.Ignition, 0, 130),
                Step(PlaybackSound.Piercing, 130, 1730),
                Step(PlaybackSound.Settling, 1730, 1885),
                Step(PlaybackSound.Cutting, 1885, 2500),
                Step(PlaybackSound.Postflow, 2500, 2700)
            ];
            SimulationAudioCue[] cues = SimulationAudioCue.FromTimeline(steps);
            int samplesPerMs = SimulationSoundBank.SampleRate / 1000;
            int sampleCount = 2700 * samplesPerMs / speed;
            int blockSize = 10 * samplesPerMs;
            short[] rendered = new short[sampleCount];
            SimulationAudioRenderer renderer = new();
            for (int start = 0; start < rendered.Length; start += blockSize)
            {
                renderer.Render(rendered.AsSpan(start, Math.Min(blockSize, rendered.Length - start)), cues,
                    TimeSpan.FromSeconds((double)start * speed / SimulationSoundBank.SampleRate), speed, 1);
            }

            // The strike sample has ended at either playback rate by this point.
            int latePierce = 1650 * samplesPerMs / speed;
            int afterSettling = 1920 * samplesPerMs / speed;
            for (int start = latePierce; start + blockSize <= afterSettling; start += blockSize)
            {
                Assert.Contains(rendered[start..(start + blockSize)], sample => Math.Abs((int)sample) > 150);
            }

            Assert.All(rendered[..(130 * samplesPerMs / speed)], sample => Assert.Equal(0, sample));
            Assert.All(rendered[(2501 * samplesPerMs / speed)..], sample => Assert.Equal(0, sample));

            static TimelineStep Step(PlaybackSound phase, int start, int end)
            {
                return new()
                {
                    Phase = phase,
                    Start = TimeSpan.FromMilliseconds(start),
                    End = TimeSpan.FromMilliseconds(end)
                };
            }
        }

        /// <summary>Pierce starts promptly at normal and fast playback without changing pitch.</summary>
        [Fact]
        public void PierceStartsPromptlyAtNormalAndFastPlaybackWithoutChangingPitch()
        {
            SimulationAudioCue cue = new(PlaybackSound.Piercing, TimeSpan.Zero, TimeSpan.FromMilliseconds(100));
            short[] normal = new short[SimulationSoundBank.SampleRate / 50];
            short[] fast = new short[normal.Length];
            new SimulationAudioRenderer().Render(normal, [cue], TimeSpan.Zero, 1, 1);
            new SimulationAudioRenderer().Render(fast, [cue], TimeSpan.Zero, 4, 1);

            Assert.Equal(normal, fast);
            Assert.True(normal.Max(sample => Math.Abs((int)sample)) > short.MaxValue / 2);
        }

        /// <summary>Audio keeps adjacent cut motions continuous and leaves gap before next pierce.</summary>
        [Fact]
        public void AudioKeepsAdjacentCutMotionsContinuousAndLeavesGapBeforeNextPierce()
        {
            TimelineStep[] steps =
            [
                Step(PlaybackSound.Cutting, 0, 100),
                Step(PlaybackSound.Cutting, 100, 200),
                Step(PlaybackSound.Postflow, 200, 230),
                Step(PlaybackSound.Traverse, 230, 260),
                Step(PlaybackSound.Piercing, 260, 310)
            ];
            SimulationAudioCue[] cues = SimulationAudioCue.FromTimeline(steps);
            Assert.Equal(2, cues.Length);
            Assert.Equal(steps[1].End, cues[0].End);

            int samplesPerMs = SimulationSoundBank.SampleRate / 1000;
            short[] rendered = new short[320 * samplesPerMs];
            new SimulationAudioRenderer().Render(rendered, cues, TimeSpan.Zero, 1, 1);
            int join = 100 * samplesPerMs;
            double gain = 1.12 + (.52 * (1 - (.2 / .35)));
            Assert.InRange(Math.Abs(rendered[join] - (SimulationSoundBank.Cut[join] * gain)), 0, 1);
            Assert.All(rendered[(201 * samplesPerMs)..(260 * samplesPerMs)], sample => Assert.Equal(0, sample));
            Assert.Contains(rendered[(260 * samplesPerMs)..(280 * samplesPerMs)], sample => Math.Abs((int)sample) > 16000);
            Assert.All(rendered[(311 * samplesPerMs)..], sample => Assert.Equal(0, sample));

            static TimelineStep Step(PlaybackSound phase, int start, int end)
            {
                return new()
                {
                    Phase = phase,
                    Start = TimeSpan.FromMilliseconds(start),
                    End = TimeSpan.FromMilliseconds(end)
                };
            }
        }

        /// <summary>Small hole at four times speed has an audible cut without extending the cue.</summary>
        [Fact]
        public void SmallHoleAtFourTimesSpeedHasAnAudibleCutWithoutExtendingTheCue()
        {
            SimulationAudioCue shortCut = new(PlaybackSound.Cutting, TimeSpan.Zero, TimeSpan.FromMilliseconds(314.5));
            SimulationAudioCue longCut = shortCut with { End = TimeSpan.FromSeconds(2) };
            int samplesPerMs = SimulationSoundBank.SampleRate / 1000;
            short[] brief = new short[100 * samplesPerMs];
            short[] sustained = new short[brief.Length];
            new SimulationAudioRenderer().Render(brief, [shortCut], TimeSpan.Zero, 4, 1);
            new SimulationAudioRenderer().Render(sustained, [longCut], TimeSpan.Zero, 4, 1);

            double briefRms = Rms(brief[(8 * samplesPerMs)..(50 * samplesPerMs)]);
            double sustainedRms = Rms(sustained[(8 * samplesPerMs)..(50 * samplesPerMs)]);
            Assert.True(briefRms > sustainedRms * 1.25);
            Assert.Contains(brief[..(6 * samplesPerMs)], sample => Math.Abs((int)sample) > 1000);
            Assert.All(brief[(79 * samplesPerMs)..], sample => Assert.Equal(0, sample));

            static double Rms(short[] samples)
            {
                return Math.Sqrt(samples.Average(sample => (double)sample * sample));
            }
        }

        /// <summary>Resuming late in pierce does not repeat the strike.</summary>
        [Fact]
        public void ResumingLateInPierceDoesNotRepeatTheStrike()
        {
            SimulationAudioCue cue = new(PlaybackSound.Piercing, TimeSpan.Zero, TimeSpan.FromSeconds(1));
            SimulationAudioRenderer renderer = new();
            short[] samples = new short[SimulationSoundBank.SampleRate / 100];
            renderer.Render(samples, [cue], TimeSpan.Zero, 1, 1);
            Assert.Contains(samples, sample => sample != 0);

            renderer.Reset();
            renderer.Render(samples, [cue], TimeSpan.FromMilliseconds(500), 1, 1);
            Assert.All(samples, sample => Assert.Equal(0, sample));
        }

        /// <summary>Playback clock preserves position across speed changes and seeking.</summary>
        [Fact]
        public void PlaybackClockPreservesPositionAcrossSpeedChangesAndSeeking()
        {
            PlaybackTimeProvider time = new();
            SimulationPlaybackClock clock = new(time) { Duration = TimeSpan.FromSeconds(12) };
            clock.Resume();
            time.Advance(TimeSpan.FromSeconds(2));
            clock.SetSpeed(4);
            Assert.Equal(TimeSpan.FromSeconds(2), clock.Position);

            time.Advance(TimeSpan.FromSeconds(1));
            clock.Pause();
            time.Advance(TimeSpan.FromSeconds(7));
            Assert.Equal(TimeSpan.FromSeconds(6), clock.Position);

            clock.Seek(TimeSpan.FromSeconds(9));
            Assert.Equal(TimeSpan.FromSeconds(9), clock.Position);
            clock.Resume();
            time.Advance(TimeSpan.FromSeconds(1));
            Assert.Equal(clock.Duration, clock.Position);
        }

        private sealed class PlaybackTimeProvider : TimeProvider
        {
            private long timestamp;
            public override long TimestampFrequency => TimeSpan.TicksPerSecond;
            public override long GetTimestamp()
            {
                return timestamp;
            }

            internal void Advance(TimeSpan elapsed)
            {
                timestamp += elapsed.Ticks;
            }
        }

        /// <summary>Contour with a lead in is open only when it never closes a loop.</summary>
        [Theory]
        // lead-in, then a square back to where the lead-in ended
        [InlineData("+10+0\n+100+0\n+0+100\n-100+0\n+0-100", false)]
        // lead-in, the same square, then a lead-out
        [InlineData("+10+0\n+100+0\n+0+100\n-100+0\n+0-100\n+0-10", false)]
        // lead-in, then three sides only
        [InlineData("+10+0\n+100+0\n+0+100\n-100+0", true)]
        public void ContourWithALeadInIsOpenOnlyWhenItNeverClosesALoop(string moves, bool open)
        {
            string code = $"3\nSteel's CAM V0.1.0\nSheet 500X300\n+\n+1\nRepeat by 1 times\nOrigin 0|0\n4\n3\n0+83KA|CAM_kaKIag\n4\n5\n+305+155\n6\n7\n{moves}\n8";

            SimulationDocument document = new("lead-in.mpg", code);

            Assert.Equal([open], document.OpenContours);
        }

        /// <summary>Existing job retains its sheet and contours across cultures.</summary>
        [Theory]
        [InlineData("tr-TR", false)]
        [InlineData("en-US", true)]
        public void ExistingJobRetainsItsSheetAndContoursAcrossCultures(string culture, bool useDecimalComma)
        {
            const string file = "standard-reference.mpg";
            string code = File.ReadAllText(Fixture(file));
            if (useDecimalComma)
            {
                code = code.Replace("100.25X70.5", "100,25X70,5", StringComparison.Ordinal).Replace("1.5|2.5", "1,5|2,5", StringComparison.Ordinal);
            }

            CultureInfo originalCulture = CultureInfo.CurrentCulture;
            SimulationDocument document;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
                document = new SimulationDocument(file, code);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
            Assert.Equal(3, document.Job.Contours.Count);
            Assert.True(document.Job.Contours[0].IsMarking);
            // the second contour is a lead-in followed by a whole circle
            Assert.Equal([false, false, false], document.OpenContours);
            EssiHeaderDetail? header = document.Job.Header;
            Assert.NotNull(header);
            Assert.Equal(1.5, header.OriginPoint.XWhole);
            Assert.Equal(2.5, header.OriginPoint.YWhole);
            Assert.Equal(100.25, document.Sheet.Width);
            Assert.Equal(70.5, document.Sheet.Height);
            SimulationTimeline schedule = document.BuildTimeline(3000);
            Assert.Contains(schedule.Steps, step => step.Contour == 0 && step.Segment >= 0 && step.Phase == PlaybackSound.Silent);
            Assert.Contains(schedule.Steps, step => step.Contour == 2 && step.Phase == PlaybackSound.Piercing);
            Assert.Equal(document.Home, schedule.Steps[^1].To);
        }

        /// <summary>Timeline uses arc length programmed feed and bevel from the file.</summary>
        [Fact]
        public void TimelineUsesArcLengthProgrammedFeedAndBevelFromTheFile()
        {
            const string file = "feed-bevel.mpg";
            SimulationDocument document = new(file, File.ReadAllText(Fixture(file)));
            SimulationTimeline schedule = document.BuildTimeline(3000);
            TimelineStep[] firstContour = [.. schedule.Steps.Where(step => step.Contour == 0)];
            Assert.Equal([ PlaybackSound.Traverse, PlaybackSound.Preflow, PlaybackSound.Ignition, PlaybackSound.Piercing,
                    PlaybackSound.Settling, PlaybackSound.Cutting, PlaybackSound.Postflow ],
                firstContour.Select(step => step.Phase).Where(phase => phase != PlaybackSound.Silent).Distinct());
            TimelineStep[] circle = [.. firstContour.Where(step => step.Segment >= 0)];
            Assert.Equal(2, circle.Length);
            Assert.Equal(circle[0].Line, circle[1].Line);
            Assert.Equal("+0+0+450+0-", document.Lines[circle[0].Line - 1]);
            Assert.Equal(new UnitPoint(120, -240), document.Entry(0));
            UnitPoint[] samples = document.Motions[0][0].Sample(1);
            Assert.Equal(circle[0].From, samples[0]);
            Assert.Equal(circle[0].To, samples[^1]);
            Assert.Contains(samples, sample => Math.Abs(sample.YWhole - circle[0].From.YWhole) > 40);
            Assert.Equal(circle[0].To, circle[1].From);
            Assert.Equal(circle[0].From, circle[1].To);
            Assert.Equal(TimeSpan.FromMinutes(90 * Math.PI / 1600).TotalSeconds, (circle[1].End - circle[0].Start).TotalSeconds, 5);
            Assert.Same(circle[1], SimulationTimeline.StepAt(schedule.Steps, circle[1].Start));

            TimelineStep[] second = [.. schedule.Steps.Where(step => step.Contour == 1 && step.Segment >= 0)];
            Assert.Equal(4, second.Length);
            Assert.Equal(22, second[0].TiltTo);
            Assert.Equal(45, second[0].AzimuthTo);
            Assert.Equal(TimeSpan.FromMilliseconds(200), second[1].End - second[1].Start);
        }

        /// <summary>Truncated job returns only finished contours.</summary>
        [Fact]
        public void TruncatedJobReturnsOnlyFinishedContours()
        {
            using StringReader reader = new("5\n+0+0\n6\n9\n+20+0\n10\n7\n+20+0\n");
            EssiSimulationJob job = EssiSimulationJob.Read(reader);
            Assert.True(job.IsIncomplete);
            EssiSimulationContour contour = Assert.Single(job.Contours);
            Assert.True(contour.IsMarking);
            Assert.Equal(2, Assert.Single(contour.Moves).End.XWhole);
        }

        /// <summary>Cutting trace joins corners and ends at the playback position.</summary>
        [Fact]
        public void CuttingTraceJoinsCornersAndEndsAtThePlaybackPosition()
        {
            UnitPoint[][] paths = [[new(0, 0), new(10, 0), new(10, 10)]];
            (List<Point> positions, List<int> triangles) = SimulationTrace.BuildGeometry(paths, new Avalonia.Vector(-5, 8), 2, 0.75);

            Assert.Equal(8, positions.Count);
            Assert.Equal(new Point(-5, 9), positions[0]);
            Assert.Equal(new Point(4, 13), positions[6]);
            Assert.Equal(new Point(6, 13), positions[7]);
            Assert.Equal([2, 3, 4, 3, 5, 4], triangles.Skip(12));

            SceneMesh mesh = SimulationTrace.BuildMesh(paths, new Avalonia.Vector(-5, 8), 2.5, 2, 0.75);
            Assert.Equal(new Vector3(4, 13, 2.5f), mesh.Vertices[6]);
            Assert.Equal(triangles, mesh.Triangles);
        }

        /// <summary>Small cutting circle follows the programmed arc at close zoom.</summary>
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SmallCuttingCircleFollowsTheProgrammedArcAtCloseZoom(bool counterClockwise)
        {
            UnitPoint start = new(1.9, 0);
            EssiSimulationMove move = new(start, start, new UnitPoint(0, 0), counterClockwise, default, 9);
            DrawingMotion arc = new(move, 0, .5, new UnitPoint(18, -37), CommonEnums.EOperationMode.OpenShape);

            UnitPoint[] points = arc.Sample(1);

            Assert.Equal(61, points.Length);
            for (int i = 0; i < points.Length; i++)
            {
                Assert.Equal(arc.PointAt((double)i / (points.Length - 1)), points[i]);
            }
        }

        /// <summary>Piercing ring closes and stays above the overlapping cut.</summary>
        [Fact]
        public void PiercingRingClosesAndStaysAboveTheOverlappingCut()
        {
            const int size = 160;
            ViewportProjection projection = new(new Vector3(0, 0, 8), -Vector3.UnitZ, Vector3.UnitY,
                new Size(size, size), 45, 4, .5, 20);
            SceneMesh ring = SimulationTrace.BuildPiercingMesh(new UnitPoint(0, 0), default, .1, 1, 1, 1);
            Assert.Equal(new[] { ring.Vertices.Length - 2, ring.Vertices.Length - 1, 0, ring.Vertices.Length - 1, 1, 0 },
                ring.Triangles[^6..]);
            SceneMesh trace = SimulationTrace.BuildMesh([[new(-1.8, 0), new(1.8, 0)]], default, .1, 1);
            SceneMaterial red = SceneMaterial.Emissive(Avalonia.Media.Colors.Red);
            SceneMaterial blue = SceneMaterial.Emissive(Avalonia.Media.Colors.Blue);
            SceneMeshInstance piercing = new(ring, Matrix4x4.Identity, red, red);
            SceneMeshInstance cut = new(trace, Matrix4x4.Identity, blue, blue);
            SceneRasterizer renderer = new();
            uint[] first = new uint[size * size];
            uint[] second = new uint[size * size];

            renderer.Draw(size, size, size, first, projection, [cut, piercing], [], default);
            renderer.Draw(size, size, size, second, projection, [piercing, cut], [], default);

            Assert.Equal(first, second);
            Assert.Equal(0xffff0000u, first[(80 * size) + 110]);
            Assert.Equal(0xff0000ffu, first[(80 * size) + 80]);
        }

        /// <summary>Active motion slices preserve flat triangle order and join across blocks.</summary>
        [Theory]
        [InlineData(31.5)]
        [InlineData(32)]
        [InlineData(33.25)]
        [InlineData(97.25)]
        public void ActiveMotionSlicesPreserveFlatTriangleOrderAndJoinAcrossBlocks(double limit)
        {
            const int segments = 128;
            UnitPoint[] path = [.. Enumerable.Range(0, segments + 1).Select(i => new UnitPoint(Math.Cos(i * .02) * 18, Math.Sin(i * .02) * 18))];
            path[32] = path[31];
            Avalonia.Vector offset = new(-11, 13);
            SceneMesh expected = SimulationTrace.BuildMesh([path], offset, .1, 1.5, limit / segments);
            IEnumerable<SceneMesh> actual = Enumerable.Range(0, (int)Math.Ceiling(limit / 32))
                .Select(block => SimulationTrace.BuildPathSlice(path, offset, .1, 1.5,
                    block * 32, Math.Min((block + 1) * 32, limit)));

            Assert.Equal(expected.Triangles.Select(index => expected.Vertices[index]),
                actual.SelectMany(mesh => mesh.Triangles.Select(index => mesh.Vertices[index])));
        }

        /// <summary>Cutting trace skips zero length segments and keeps disconnected paths separate.</summary>
        [Fact]
        public void CuttingTraceSkipsZeroLengthSegmentsAndKeepsDisconnectedPathsSeparate()
        {
            UnitPoint[][] paths = [[new(0, 0), new(0, 0), new(2, 0)], [new(5, 0), new(6, 0)]];
            (List<Point> positions, List<int> triangles) = SimulationTrace.BuildGeometry(paths, default, 2, 1);
            Assert.Equal(8, positions.Count);
            Assert.Equal(12, triangles.Count);

            (List<Point> Positions, List<int> Triangles) = SimulationTrace.BuildGeometry(paths, default, 2, 0);
            Assert.Empty(Positions);
            Assert.Empty(Triangles);

            SceneMesh emptyMesh = SimulationTrace.BuildMesh(paths, default, 0, 2, 0);
            Assert.Empty(emptyMesh.Vertices);
            Assert.Empty(emptyMesh.Triangles);
        }

        /// <summary>Sheet mesh preserves the cutting surface and back face.</summary>
        [Fact]
        public void SheetMeshPreservesTheCuttingSurfaceAndBackFace()
        {
            (SimulationSheetMesh.Vertex[] Positions, SimulationSheetMesh.Vertex Normal) = SimulationSheetMesh.CreateFace(100, 80, 4, SimulationSheetMesh.Face.Top);
            (SimulationSheetMesh.Vertex[] Positions, SimulationSheetMesh.Vertex Normal) bottom = SimulationSheetMesh.CreateFace(100, 80, 4, SimulationSheetMesh.Face.Bottom);

            Assert.Equal(new SimulationSheetMesh.Vertex(50, -40, 2), Positions[0]);
            Assert.All(Positions, point => Assert.Equal(2, point.Z));
            Assert.All(bottom.Positions, point => Assert.Equal(-2, point.Z));
            Assert.Equal(new SimulationSheetMesh.Vertex(0, 0, 1), Normal);
            Assert.Equal(new SimulationSheetMesh.Vertex(0, 0, -1), bottom.Normal);
            Assert.Equal([2, 1, 0, 0, 3, 2], SimulationSheetMesh.Indices);
            SceneMesh mesh = SimulationSheetMesh.Create(100, 80, 4);
            Assert.Equal(24, mesh.Vertices.Length);
            Assert.Equal(24, mesh.Normals.Length);
            Assert.Equal(36, mesh.Triangles.Length);
            Assert.Equal(new Vector3(50, -40, 2), mesh.Vertices[16]);
            Assert.Equal(new Vector3(0, 0, 1), mesh.Normals[16]);
            Assert.Equal([18, 17, 16, 16, 19, 18], mesh.Triangles.Skip(24).Take(6));
        }

        /// <summary>Viewport strokes keep their screen thickness and depth order.</summary>
        [Theory]
        [InlineData(0, 20)]
        [InlineData(0, 400)]
        [InlineData(200, 400)]
        public void ViewportStrokesKeepTheirScreenThicknessAndDepthOrder(double orthographicWidth, float depth)
        {
            ViewportProjection projection = new(default, -Vector3.UnitZ, Vector3.UnitY, new Size(800, 600),
                45, orthographicWidth, 0.125, 1000);
            Span<Vector3> vertices = stackalloc Vector3[4];
            Vector3 start = new(0, 0, -depth);
            Vector3 end = new(5, 0, -depth);

            Assert.True(projection.TryStroke(start, end, 1.5, 0.001, vertices));
            Assert.True(projection.TryProject(vertices[0], out Point first));
            Assert.True(projection.TryProject(vertices[1], out Point second));
            Assert.Equal(400, first.X, 3);
            Assert.Equal(300, (first.Y + second.Y) / 2, 3);
            Assert.Equal(1.5, Math.Abs(first.Y - second.Y), 3);
            Assert.True(vertices[0].Z > start.Z);
        }

        /// <summary>Viewport clips strokes at the near plane.</summary>
        [Fact]
        public void ViewportClipsStrokesAtTheNearPlane()
        {
            ViewportProjection projection = new(default, -Vector3.UnitZ, Vector3.UnitY, new Size(800, 600),
                45, 0, 1, double.PositiveInfinity);
            Span<Vector3> vertices = stackalloc Vector3[4];
            Vector3 behind = new(0, 0, 1);

            Assert.False(projection.TryStroke(behind, new Vector3(1, 0, 0), 2, 0, vertices));
            Assert.True(projection.TryStroke(behind, new Vector3(1, 0, -2), 2, 0, vertices));
            Assert.Equal(-1, vertices[0].Z, 4);
            Assert.Equal(-2, vertices[2].Z, 4);
        }

        /// <summary>Torch beam mesh keeps its open ends and outward winding.</summary>
        [Fact]
        public void TorchBeamMeshKeepsItsOpenEndsAndOutwardWinding()
        {
            (Vector3[] vertices, int[] triangles) = SimulationBeamMesh.Create();
            Assert.Equal(72, vertices.Length);
            Assert.Equal(216, triangles.Length);
            Assert.Equal(new Vector3(0.5f, -1, 0), vertices[0]);
            Assert.Equal(new Vector3(0.5f, 0, 0), vertices[1]);
            Assert.All(vertices, point => Assert.Equal(0.5, Math.Sqrt((point.X * point.X) + (point.Z * point.Z)), 6));

            Vector3 normal = Vector3.Cross(vertices[triangles[1]] - vertices[triangles[0]], vertices[triangles[2]] - vertices[triangles[0]]);
            Assert.True(normal.X > 0);
            Assert.Equal(0, normal.Y);
            Assert.Equal(ExpectedTriangles, triangles[^6..]);
        }

        /// <summary>Simulation frame keeps the closest triangle regardless of draw order.</summary>
        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public void SimulationFrameKeepsTheClosestTriangleRegardlessOfDrawOrder(double orthographicWidth)
        {
            ViewportProjection projection = new(new Vector3(0, 0, 5), -Vector3.UnitZ, Vector3.UnitY,
                new Size(40, 40), 45, orthographicWidth, 0.5, 20);
            SceneMesh mesh = new([new(-1, -1, 0), new(1, -1, 0), new(0, 1, 0)], [], [0, 1, 2]);
            SceneMeshInstance near = new(mesh, Matrix4x4.CreateTranslation(0, 0, 1),
                new SceneMaterial(default, Vector3.UnitY, default, 0), null);
            SceneMeshInstance far = new(mesh, Matrix4x4.Identity,
                new SceneMaterial(default, Vector3.UnitX, default, 0), null);
            uint[] pixels = new uint[42 * 40];
            SceneRasterizer renderer = new();

            renderer.Draw(40, 40, 42, pixels, projection, [near, far], [], default);
            Assert.Equal(0xff00ff00u, pixels[(20 * 42) + 20]);
            Assert.Equal(0u, pixels[(39 * 42) + 39]);

            renderer.Draw(40, 40, 42, pixels, projection, [far, near], [], default);
            Assert.Equal(0xff00ff00u, pixels[(20 * 42) + 20]);
        }

        /// <summary>Original torch keeps its mount fixed while the head and beam tilt.</summary>
        [Fact]
        public void OriginalTorchKeepsItsMountFixedWhileTheHeadAndBeamTilt()
        {
            SimulationTorch torch = SimulationTorch.Model;
            List<SceneMeshInstance> meshes = [];
            List<SceneLight> lights = [];
            Vector3 position = new(30, 20, 5);
            torch.AddToScene(meshes, lights, position, 210.09, 45, 0, false, .025, .0045);
            Assert.Equal(41, meshes.Count);
            Assert.Equal(12, lights.Count);
            Assert.All(meshes, mesh =>
            {
                Assert.Equal(mesh.Mesh.Vertices.Length, mesh.Mesh.Normals.Length);
                Assert.All(mesh.Mesh.Triangles, index => Assert.InRange(index, 0, mesh.Mesh.Vertices.Length - 1));
            });
            SceneMeshInstance fixedMount = meshes[0];
            SceneMeshInstance straightHead = meshes[18];
            SceneLight fixedWorldLight = lights[0];
            SceneLight straightHeadLight = lights[^1];
            meshes.Clear();
            lights.Clear();

            torch.AddToScene(meshes, lights, position, 210.09, 45, 22, true, .025, .0045);
            Assert.Equal(42, meshes.Count);
            Assert.Equal(fixedMount, meshes[0]);
            Assert.Same(straightHead.Mesh, meshes[18].Mesh);
            Assert.NotEqual(straightHead.Transform, meshes[18].Transform);
            Assert.Equal(fixedWorldLight, lights[0]);
            Assert.NotEqual(straightHeadLight.Direction, lights[^1].Direction);
            Assert.Equal(72, meshes[^1].Mesh.Vertices.Length);
            Assert.Equal(Vector3.Transform(Vector3.Zero, meshes[18].Transform),
                Vector3.Transform(Vector3.Zero, meshes[^1].Transform));
        }

        /// <summary>Pitched torch beam runs through programmed entry and calculated exit.</summary>
        [Theory]
        [InlineData(1.5, 0, 45, 10, 1, 30)]
        [InlineData(1.5, 22, 45, 10, 1, 30)]
        [InlineData(1.5, 45, 45, 10, 1, 30)]
        [InlineData(3, 22, 45, 10, 1, 30)]
        [InlineData(3, 45, 45, 10, 1, 30)]
        [InlineData(3, -45, 45, 10, 1, 30)]
        [InlineData(3, -22, 170, .5, 1, 30)]
        [InlineData(3, 45, -125, 35, 1, 30)]
        [InlineData(3, -22, -60, 10, 1.0 / 25.4, 30)]
        [InlineData(3, 22, 80, 10, 1, 16000)]
        public void PitchedTorchBeamRunsThroughProgrammedEntryAndCalculatedExit(
            double heightMm, double tilt, double azimuth, double thicknessMm, double unitScale, double xMm)
        {
            double thickness = thicknessMm * unitScale;
            double top = thickness / 2;
            double height = heightMm * unitScale;
            double scale = 210.09 * unitScale;
            Point entry = new(xMm * unitScale, -20 * unitScale);
            Avalonia.Vector bodyOffset = SimulationTorch.BodyOffsetAtContact(height, scale, azimuth, tilt);
            Point body = entry + bodyOffset;
            List<SceneMeshInstance> meshes = [];
            List<SceneLight> lights = [];
            SimulationTorch.Model.AddToScene(meshes, lights, new Vector3((float)body.X, (float)body.Y, (float)(top + height)),
                scale, azimuth, tilt, true, top, .0045 * unitScale);
            SceneMeshInstance beam = meshes[^1];
            Assert.Equal(72, beam.Mesh.Vertices.Length);

            Vector3 nozzle = Vector3.Transform(Vector3.Zero, beam.Transform);
            Vector3 axis = Vector3.TransformNormal(-Vector3.UnitY, beam.Transform);
            Point AtPlane(double z)
            {
                double travel = (z - nozzle.Z) / axis.Z;
                return new Point(nozzle.X + (axis.X * travel), nozzle.Y + (axis.Y * travel));
            }

            Rect sheet = new((xMm - 100) * unitScale, -100 * unitScale, 200 * unitScale, 200 * unitScale);
            Point? exit = SimulationController.CutExitPoint(PlaybackSound.Cutting, entry, sheet, thickness,
                SimulationTorch.CutDirection(azimuth, tilt));
            _ = Assert.NotNull(exit);
            double DistanceMm(Point a, Point b)
            {
                return new Avalonia.Vector(a.X - b.X, a.Y - b.Y).Length / unitScale;
            }

            Assert.InRange(DistanceMm(AtPlane(top), entry), 0, .001);
            Assert.InRange(DistanceMm(AtPlane(-top), exit.Value), 0, .001);
            Assert.InRange((beam.Mesh.Vertices.Min(vertex => Vector3.Transform(vertex, beam.Transform).Z) - top) / unitScale,
                -.00001, .003);
        }

        /// <summary>Cut exit rejects incomplete and out of sheet cuts.</summary>
        [Fact]
        public void CutExitRejectsIncompleteAndOutOfSheetCuts()
        {
            Rect face = new(-20, -20, 40, 40);
            Point entry = new(19, 0);
            Vector3 tilt = new(.5f, 0, -1);
            Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Piercing, default, face, 10, tilt));
            Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Postflow, default, face, 10, tilt));
            Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Cutting, entry, face, 10, tilt));
            Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Cutting, new Point(21, 0), face, 10, -tilt));
            Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Cutting, default, face, double.NaN, tilt));
            Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Cutting, default, face, 1, Vector3.UnitX));
            Assert.Equal(new Point(5, 0), SimulationController.CutExitPoint(PlaybackSound.Settling, default, face, 10, tilt));
        }

        /// <summary>Sheet drawing is visible only from above.</summary>
        [Theory]
        [InlineData(0, 6, 1, true)]
        [InlineData(0, 4, -1, false)]
        [InlineData(0, 5, -1, false)]
        [InlineData(80, -10, -1, true)]
        [InlineData(80, 10, 1, false)]
        [InlineData(80, 10, 0, false)]
        public void SheetDrawingIsVisibleOnlyFromAbove(double orthographicWidth, float cameraZ, float lookZ, bool expected)
        {
            ViewportCamera camera = new(new(0, -30, cameraZ), new(0, 30, lookZ), Vector3.UnitZ,
                OrthographicWidth: orthographicWidth);

            Assert.Equal(expected, SimulationController.ShowsSheetDrawing(camera, 5));
        }

        /// <summary>Essi bevel keeps its signed tilt and equivalent azimuth.</summary>
        [Theory]
        [InlineData("+45+22", 45, 22)]
        [InlineData("+225-22", -135, -22)]
        public void EssiBevelKeepsItsSignedTiltAndEquivalentAzimuth(string bevel, double azimuth, double tilt)
        {
            string file = Fixture("feed-bevel.mpg");
            string codes = File.ReadAllText(file).Replace("#+45+22", "#" + bevel, StringComparison.Ordinal);
            SimulationTimeline timeline = new SimulationDocument(file, codes).BuildTimeline(1600);
            TimelineStep motion = Assert.Single(timeline.Steps, step => step.TiltFrom != 0 && step.Segment >= 0);
            Assert.Equal(azimuth, motion.AzimuthFrom);
            Assert.Equal(tilt, motion.TiltFrom);
        }

        /// <summary>Active contour prefixes match joins and keep previously published frames intact.</summary>
        [Fact]
        public void ActiveContourPrefixesMatchJoinsAndKeepPreviouslyPublishedFramesIntact()
        {
            SimulationContourMeshPrefix prefix = new();
            SceneMaterial material = SceneMaterial.Emissive(Avalonia.Media.Colors.Gold);
            SceneMeshInstance Trace(int id)
            {
                return new(new SceneMesh([new(id, 0, 0)], [], []), Matrix4x4.Identity, material, material);
            }

            SceneMeshInstance ring = Trace(-1);
            SceneMeshInstance[][] blocks = [[Trace(1), Trace(2)], [], [Trace(3)], [Trace(4)]];

            ReadOnlyMemory<SceneMeshInstance> AtSegment(SimulationContourMeshPrefix cache, int segment)
            {
                if (cache.Contour != 0)
                {
                    cache.Start(0, ring);
                }

                int count = segment / 32;
                for (int i = cache.BlockCount; i < count; i++)
                {
                    foreach (SceneMeshInstance mesh in blocks[i])
                    {
                        cache.Append(mesh);
                    }

                    cache.EndBlock();
                }
                return cache.Prefix(count);
            }

            ReadOnlyMemory<SceneMeshInstance> published = AtSegment(prefix, 33);
            SceneFrame savedFrame = new(default, [], [], default, [], 0, ContourMeshes: published);
            foreach (int segment in new[] { 31, 32, 33, 63, 64, 65, 97, 127, 128, 65, 32, 31, 97 })
            {
                IEnumerable<SceneMeshInstance> expected = new[] { ring }.Concat(blocks.Take(segment / 32).SelectMany(block => block));
                Assert.Equal(expected, AtSegment(prefix, segment).ToArray());
                Assert.Equal(expected, AtSegment(new SimulationContourMeshPrefix(), segment).ToArray());
            }

            ReadOnlyMemory<SceneMeshInstance> grownPrefix = AtSegment(prefix, 33);
            _ = AtSegment(prefix, 31);
            Assert.Equal(blocks.Length, prefix.BlockCount);
            Assert.True(grownPrefix.Equals(AtSegment(prefix, 33)));
            prefix.Start(1, null);
            Assert.Empty(prefix.Prefix(0).ToArray());
            Assert.Equal(new[] { ring, blocks[0][0], blocks[0][1] }, savedFrame.ContourMeshes.ToArray());
        }

        /// <summary>Simulation guide lines keep their screen thickness and leave the view when clipped.</summary>
        [Fact]
        public void SimulationGuideLinesKeepTheirScreenThicknessAndLeaveTheViewWhenClipped()
        {
            ViewportProjection projection = new(new Vector3(0, 0, 5), -Vector3.UnitZ, Vector3.UnitY,
                new Size(40, 40), 45, 0, .5, 20);
            LinesVisual3DEx line = new()
            {
                Color = Avalonia.Media.Color.FromRgb(139, 191, 227),
                Points = [new(-1, 0, 0), new(1, 0, 0)],
                Thickness = 2
            };
            List<SceneStroke> strokes = [];
            line.AddStroke(strokes);
            SceneMeshInstance stroke = SceneSurface.BuildCpuStroke(projection, Assert.Single(strokes)).GetValueOrDefault();
            Assert.False(stroke.IncludeInFit);
            Assert.True(projection.TryProject(stroke.Mesh.Vertices[0], out Point firstEdge));
            Assert.True(projection.TryProject(stroke.Mesh.Vertices[1], out Point secondEdge));
            Assert.Equal(2, Math.Abs(firstEdge.Y - secondEdge.Y), 3);

            uint[] pixels = new uint[40 * 40];
            new SceneRasterizer().Draw(40, 40, 40, pixels, projection, [stroke], [], default);
            Assert.Equal(0xff8bbfe3u, pixels[(20 * 40) + 20]);

            strokes.Clear();
            line.Offset = new Vector3(0, 0, 6);
            line.AddStroke(strokes);
            Assert.Null(SceneSurface.BuildCpuStroke(projection, Assert.Single(strokes)));
        }

        /// <summary>Guide line snapshots keep their endpoints when the caller reuses an array.</summary>
        [Fact]
        public void GuideLineSnapshotsKeepTheirEndpointsWhenTheCallerReusesAnArray()
        {
            Vector3[] points = [Vector3.Zero, Vector3.UnitX];
            LinesVisual3DEx line = new() { Points = points };
            List<SceneStroke> strokes = [];
            line.AddStroke(strokes);

            points[1] = Vector3.UnitY;
            line.Points = points;
            line.AddStroke(strokes);

            Assert.Equal(Vector3.UnitX, strokes[0].Segments.Endpoints[1]);
            Assert.Equal(Vector3.UnitY, strokes[1].Segments.Endpoints[1]);
        }

        /// <summary>Scene smooths silhouettes without cracks between adjacent triangles.</summary>
        [Fact]
        public void SceneSmoothsSilhouettesWithoutCracksBetweenAdjacentTriangles()
        {
            const int width = 1200;
            const int height = 96;
            ViewportProjection projection = new(new Vector3(0, 0, 4), -Vector3.UnitZ, Vector3.UnitY,
                new Size(width, height), 45, width, .5, 20);
            SceneMesh mesh = new([new(-599.75f, -20.25f, 0), new(596.25f, -20.25f, 0),
                new(596.25f, 20.25f, 0), new(-599.75f, 20.25f, 0)], [], [0, 1, 2, 0, 2, 3]);
            SceneMaterial surface = new(default, Vector3.One, default, 0);
            SceneMeshInstance instance = new(mesh, Matrix4x4.Identity, surface, null);
            uint[] pixels = new uint[width * height];

            new SceneRasterizer().Draw(width, height, width, pixels, projection, [instance], [], default);

            Assert.Equal(0u, pixels[(10 * width) + 300]);
            uint edge = pixels[(27 * width) + 300];
            Assert.Equal(0x40404040u, edge);
            for (int y = 28; y < 68; y++)
            {
                Assert.All(pixels[((y * width) + 1)..((y * width) + 1196)], pixel => Assert.Equal(0xffffffffu, pixel));
            }
        }

        /// <summary>Simulation frame clips geometry at the camera.</summary>
        [Fact]
        public void SimulationFrameClipsGeometryAtTheCamera()
        {
            ViewportProjection projection = new(default, -Vector3.UnitZ, Vector3.UnitY,
                new Size(32, 32), 60, 0, 1, 8);
            SceneMesh mesh = new([new(-1, -1, -3), new(1, -1, -3), new(0, 1, 0)], [], [0, 1, 2]);
            SceneMaterial surface = new(default, Vector3.One, default, 0);
            SceneMeshInstance crossing = new(mesh, Matrix4x4.Identity, surface, surface);
            SceneMeshInstance behind = crossing with { Transform = Matrix4x4.CreateTranslation(0, 0, 5) };
            SceneRasterizer renderer = new();
            uint[] pixels = new uint[32 * 32];

            renderer.Draw(32, 32, 32, pixels, projection, [crossing], [], default);
            Assert.Contains(0xffffffffu, pixels);
            renderer.Draw(32, 32, 32, pixels, projection, [behind], [], default);
            Assert.All(pixels, color => Assert.Equal(0u, color));
        }

        /// <summary>Simulation camera zoom keeps the picked point at the cursor.</summary>
        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public void SimulationCameraZoomKeepsThePickedPointAtTheCursor(double width)
        {
            Size viewport = new(800, 600);
            ViewportCamera camera = new(new(0, 0, 5), new(0, 0, -5), Vector3.UnitY, OrthographicWidth: width);
            Vector3 anchor = new(1, 0.5f, 0);
            Assert.True(camera.Projection(viewport).TryProject(anchor, out Point before));
            Assert.True(camera.Zoom(-0.12, anchor).Projection(viewport).TryProject(anchor, out Point after));
            Assert.Equal(before.X, after.X, 3);
            Assert.Equal(before.Y, after.Y, 3);
        }

        /// <summary>Simulation camera picks the closest mesh and rejects a gap.</summary>
        [Fact]
        public void SimulationCameraPicksTheClosestMeshAndRejectsAGap()
        {
            Size viewport = new(800, 600);
            ViewportCamera camera = new(new(0, 0, 5), new(0, 0, -5), Vector3.UnitY);
            SceneMesh mesh = new([new(-1, -1, 0), new(1, -1, 0), new(0, 1, 0)], [], [0, 1, 2]);
            SceneMeshInstance far = new(mesh, Matrix4x4.Identity, new SceneMaterial(), null);
            SceneMeshInstance near = far with { Transform = Matrix4x4.CreateTranslation(0, 0, 2) };

            Assert.Equal(new Vector3(0, 0, 2), camera.Pick(new Point(400, 300), viewport, [near, far]));
            Assert.Null(camera.Pick(new Point(10, 10), viewport, [near, far]));
            Assert.Null(camera.Pick(new Point(400, 300), viewport, [near with { Front = null }]));
        }

        /// <summary>Simulation view cube selects the visible face.</summary>
        [Fact]
        public void SimulationViewCubeSelectsTheVisibleFace()
        {
            ViewportCamera front = new(new(5, 0, 0), new(-5, 0, 0), Vector3.UnitZ);
            Point center = new(ViewportGizmos.CubeSize / 2, ViewportGizmos.CubeSize / 2);

            Assert.Equal(ViewportGizmos.Front, ViewportGizmos.PickFace(front, center));
            Assert.Equal(ViewportGizmos.Top, ViewportGizmos.PickFace(front.Face(Vector3.UnitZ, Vector3.UnitY), center));
            Assert.Null(ViewportGizmos.PickFace(front, new Point(0, 0)));
        }

        /// <summary>Simulation rectangle zoom centers the selected area.</summary>
        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public void SimulationRectangleZoomCentersTheSelectedArea(double width)
        {
            Size viewport = new(800, 600);
            ViewportCamera camera = new(new(0, 0, 5), new(0, 0, -5), Vector3.UnitY, OrthographicWidth: width);
            Rect area = new(100, 250, 200, 150);
            (Vector3 origin, Vector3 ray) = camera.Projection(viewport).Ray(area.Center);
            Vector3 anchor = origin + (ray * (-origin.Z / ray.Z));

            ViewportCamera zoomed = camera.ZoomToArea(area, viewport);
            Assert.True(zoomed.Projection(viewport).TryProject(anchor, out Point center));
            Assert.Equal(400, center.X, 3);
            Assert.Equal(300, center.Y, 3);
        }
    }
}
