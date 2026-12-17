using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using ProtoBuf;
using SteelsCAM.CadCam;
using SteelsCAM.Simulator;
using SteelsCAM.Simulator.Visuals;
using Xunit;
using SteelsCAM.CadCam.Scene3D;

namespace SteelsCAM.Tests;

public sealed class SimulationTimelineTests
{
    internal static string Fixture(string name) => Path.Combine(AppContext.BaseDirectory, "Fixtures", "Simulation", name);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SimulatorReadsExistingApplicationSettings(bool legacy)
    {
        var directory = Directory.CreateTempSubdirectory("steelscam-sim-profile-");
        try
        {
            string path = Path.Combine(directory.FullName, "AppConfigSetting.xml");
            var settings = new ApplicationSettingsFixture
            {
                Width = 120,
                Units = CommonEnums.eMeasurementUnit.INCH,
                MaterialId = 42,
                Bevel = new BevelSetting { WorkDistance = .25 },
                IsMute = true,
                UnrelatedSetting = "Existing drawing preference"
            };
            if (legacy)
            {
                using var output = File.Create(path);
                output.Write("PB"u8);
                Serializer.Serialize(output, settings);
            }
            else
                ConfigurationOverrides.Save(path, settings, new ApplicationSettingsFixture());

            var profile = ConfigurationOverrides.Load(path, Configuration.CreateApplicationDefaults);

            Assert.Equal(120, profile.SimulationSheet.Width);
            Assert.Equal(CommonEnums.eMeasurementUnit.INCH, profile.SimulationMeasurementUnit);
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
        [ProtoMember(58)] public CommonEnums.eMeasurementUnit Units { get; set; }
        [ProtoMember(74, AsReference = true)] public BevelSetting Bevel { get; set; }
        [ProtoMember(104)] public bool IsMute { get; set; }
        [ProtoMember(101)] public string UnrelatedSetting { get; set; }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void JobAudioSustainsTheArcThroughPlasmaSettling(bool laser)
    {
        string file = Fixture("standard-reference.mpg");
        var document = new SimulationDocument(file, File.ReadAllText(file));
        var parameters = new PlaybackParameters(3000, 15000, 6350, laser, .1, 3, 12,
            TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(100));
        var schedule = document.BuildTimeline(parameters);
        var cues = SimulationAudioCue.FromTimeline(schedule.Steps);

        Assert.Equal(schedule.Steps.Count(step => step.Phase == PlaybackSound.Piercing),
            cues.Count(cue => cue.Phase == PlaybackSound.Piercing));
        Assert.All(cues, cue => Assert.True(cue.Phase is PlaybackSound.Piercing or PlaybackSound.Cutting));
        Assert.All(cues.Where(cue => cue.Phase == PlaybackSound.Piercing), cue => Assert.Equal(!laser, cue.SustainArc));
        foreach (var step in schedule.Steps)
        {
            var phase = !laser && step.Phase == PlaybackSound.Settling ? PlaybackSound.Cutting : step.Phase;
            bool sound = phase is PlaybackSound.Piercing or PlaybackSound.Cutting;
            Assert.Equal(sound, cues.Any(cue => cue.Start <= step.Start && cue.End >= step.End && cue.Phase == phase));
            if (!sound)
                Assert.DoesNotContain(cues, cue => cue.Start < step.End && cue.End > step.Start);
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public void PlasmaArcRemainsAudibleAfterTheStrikeAndThroughSettling(int speed)
    {
        var steps = new[]
        {
            Step(PlaybackSound.Ignition, 0, 130),
            Step(PlaybackSound.Piercing, 130, 1730),
            Step(PlaybackSound.Settling, 1730, 1885),
            Step(PlaybackSound.Cutting, 1885, 2500),
            Step(PlaybackSound.Postflow, 2500, 2700)
        };
        var cues = SimulationAudioCue.FromTimeline(steps);
        int samplesPerMs = SimulationSoundBank.SampleRate / 1000;
        int sampleCount = 2700 * samplesPerMs / speed;
        int blockSize = 10 * samplesPerMs;
        var rendered = new short[sampleCount];
        var renderer = new SimulationAudioRenderer();
        for (int start = 0; start < rendered.Length; start += blockSize)
            renderer.Render(rendered.AsSpan(start, Math.Min(blockSize, rendered.Length - start)), cues,
                TimeSpan.FromSeconds((double)start * speed / SimulationSoundBank.SampleRate), speed, 1);

        // The strike sample has ended at either playback rate by this point.
        int latePierce = 1650 * samplesPerMs / speed;
        int afterSettling = 1920 * samplesPerMs / speed;
        for (int start = latePierce; start + blockSize <= afterSettling; start += blockSize)
            Assert.Contains(rendered[start..(start + blockSize)], sample => Math.Abs((int)sample) > 150);
        Assert.All(rendered[..(130 * samplesPerMs / speed)], sample => Assert.Equal(0, sample));
        Assert.All(rendered[(2501 * samplesPerMs / speed)..], sample => Assert.Equal(0, sample));

        static TimelineStep Step(PlaybackSound phase, int start, int end) => new()
        {
            Phase = phase, Start = TimeSpan.FromMilliseconds(start), End = TimeSpan.FromMilliseconds(end)
        };
    }

    [Fact]
    public void PierceStartsPromptlyAtNormalAndFastPlaybackWithoutChangingPitch()
    {
        var cue = new SimulationAudioCue(PlaybackSound.Piercing, TimeSpan.Zero, TimeSpan.FromMilliseconds(100));
        var normal = new short[SimulationSoundBank.SampleRate / 50];
        var fast = new short[normal.Length];
        new SimulationAudioRenderer().Render(normal, [cue], TimeSpan.Zero, 1, 1);
        new SimulationAudioRenderer().Render(fast, [cue], TimeSpan.Zero, 4, 1);

        Assert.Equal(normal, fast);
        Assert.True(normal.Max(sample => Math.Abs((int)sample)) > short.MaxValue / 2);
    }

    [Fact]
    public void AudioKeepsAdjacentCutMotionsContinuousAndLeavesGapBeforeNextPierce()
    {
        var steps = new[]
        {
            Step(PlaybackSound.Cutting, 0, 100),
            Step(PlaybackSound.Cutting, 100, 200),
            Step(PlaybackSound.Postflow, 200, 230),
            Step(PlaybackSound.Traverse, 230, 260),
            Step(PlaybackSound.Piercing, 260, 310)
        };
        var cues = SimulationAudioCue.FromTimeline(steps);
        Assert.Equal(2, cues.Length);
        Assert.Equal(steps[1].End, cues[0].End);

        int samplesPerMs = SimulationSoundBank.SampleRate / 1000;
        var rendered = new short[320 * samplesPerMs];
        new SimulationAudioRenderer().Render(rendered, cues, TimeSpan.Zero, 1, 1);
        int join = 100 * samplesPerMs;
        double gain = 1.12 + .52 * (1 - .2 / .35);
        Assert.InRange(Math.Abs(rendered[join] - SimulationSoundBank.Cut[join] * gain), 0, 1);
        Assert.All(rendered[(201 * samplesPerMs)..(260 * samplesPerMs)], sample => Assert.Equal(0, sample));
        Assert.Contains(rendered[(260 * samplesPerMs)..(280 * samplesPerMs)], sample => Math.Abs((int)sample) > 16000);
        Assert.All(rendered[(311 * samplesPerMs)..], sample => Assert.Equal(0, sample));

        static TimelineStep Step(PlaybackSound phase, int start, int end) => new()
        {
            Phase = phase, Start = TimeSpan.FromMilliseconds(start), End = TimeSpan.FromMilliseconds(end)
        };
    }

    [Fact]
    public void SmallHoleAtFourTimesSpeedHasAnAudibleCutWithoutExtendingTheCue()
    {
        var shortCut = new SimulationAudioCue(PlaybackSound.Cutting, TimeSpan.Zero, TimeSpan.FromMilliseconds(314.5));
        var longCut = shortCut with { End = TimeSpan.FromSeconds(2) };
        int samplesPerMs = SimulationSoundBank.SampleRate / 1000;
        var brief = new short[100 * samplesPerMs];
        var sustained = new short[brief.Length];
        new SimulationAudioRenderer().Render(brief, [shortCut], TimeSpan.Zero, 4, 1);
        new SimulationAudioRenderer().Render(sustained, [longCut], TimeSpan.Zero, 4, 1);

        double briefRms = Rms(brief[(8 * samplesPerMs)..(50 * samplesPerMs)]);
        double sustainedRms = Rms(sustained[(8 * samplesPerMs)..(50 * samplesPerMs)]);
        Assert.True(briefRms > sustainedRms * 1.25);
        Assert.Contains(brief[..(6 * samplesPerMs)], sample => Math.Abs((int)sample) > 1000);
        Assert.All(brief[(79 * samplesPerMs)..], sample => Assert.Equal(0, sample));

        static double Rms(short[] samples) => Math.Sqrt(samples.Average(sample => (double)sample * sample));
    }

    [Fact]
    public void ResumingLateInPierceDoesNotRepeatTheStrike()
    {
        var cue = new SimulationAudioCue(PlaybackSound.Piercing, TimeSpan.Zero, TimeSpan.FromSeconds(1));
        var renderer = new SimulationAudioRenderer();
        var samples = new short[SimulationSoundBank.SampleRate / 100];
        renderer.Render(samples, [cue], TimeSpan.Zero, 1, 1);
        Assert.Contains(samples, sample => sample != 0);

        renderer.Reset();
        renderer.Render(samples, [cue], TimeSpan.FromMilliseconds(500), 1, 1);
        Assert.All(samples, sample => Assert.Equal(0, sample));
    }

    [Fact]
    public void PlaybackClockPreservesPositionAcrossSpeedChangesAndSeeking()
    {
        var time = new PlaybackTimeProvider();
        var clock = new SimulationPlaybackClock(time) { Duration = TimeSpan.FromSeconds(12) };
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
        public override long GetTimestamp() => timestamp;
        internal void Advance(TimeSpan elapsed) => timestamp += elapsed.Ticks;
    }

    [Theory]
    [InlineData("tr-TR", false)]
    [InlineData("en-US", true)]
    public void ExistingJobRetainsItsSheetAndContoursAcrossCultures(string culture, bool useDecimalComma)
    {
        const string file = "standard-reference.mpg";
        string code = File.ReadAllText(Fixture(file));
        if (useDecimalComma)
            code = code.Replace("100.25X70.5", "100,25X70,5").Replace("1.5|2.5", "1,5|2,5");

        var originalCulture = CultureInfo.CurrentCulture;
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
        Assert.Equal(new[] { false, true, false }, document.OpenContours);
        Assert.Equal(1.5, document.Job.Header.OriginPoint.XWhole);
        Assert.Equal(2.5, document.Job.Header.OriginPoint.YWhole);
        Assert.Equal(100.25, document.Sheet.Width);
        Assert.Equal(70.5, document.Sheet.Height);
        var schedule = document.BuildTimeline(3000);
        Assert.Contains(schedule.Steps, step => step.Contour == 0 && step.Segment >= 0 && step.Phase == PlaybackSound.Silent);
        Assert.Contains(schedule.Steps, step => step.Contour == 2 && step.Phase == PlaybackSound.Piercing);
        Assert.Equal(document.Home, schedule.Steps[^1].To);
    }

    [Fact]
    public void TimelineUsesArcLengthProgrammedFeedAndBevelFromTheFile()
    {
        const string file = "feed-bevel.mpg";
        var document = new SimulationDocument(file, File.ReadAllText(Fixture(file)));
        var schedule = document.BuildTimeline(3000);
        var firstContour = schedule.Steps.Where(step => step.Contour == 0).ToArray();
        Assert.Equal(new[] { PlaybackSound.Traverse, PlaybackSound.Preflow, PlaybackSound.Ignition, PlaybackSound.Piercing,
                PlaybackSound.Settling, PlaybackSound.Cutting, PlaybackSound.Postflow },
            firstContour.Select(step => step.Phase).Where(phase => phase != PlaybackSound.Silent).Distinct());
        var circle = firstContour.Where(step => step.Segment >= 0).ToArray();
        Assert.Equal(2, circle.Length);
        Assert.Equal(circle[0].Line, circle[1].Line);
        Assert.Equal("+0+0+450+0-", document.Lines[circle[0].Line - 1]);
        Assert.Equal(new UnitPoint(120, -240), document.Entry(0));
        var samples = document.Motions[0][0].Sample(1);
        Assert.Equal(circle[0].From, samples[0]);
        Assert.Equal(circle[0].To, samples[^1]);
        Assert.Contains(samples, sample => Math.Abs(sample.YWhole - circle[0].From.YWhole) > 40);
        Assert.Equal(circle[0].To, circle[1].From);
        Assert.Equal(circle[0].From, circle[1].To);
        Assert.Equal(TimeSpan.FromMinutes(90 * Math.PI / 1600).TotalSeconds, (circle[1].End - circle[0].Start).TotalSeconds, 5);
        Assert.Same(circle[1], SimulationTimeline.StepAt(schedule.Steps, circle[1].Start));

        var second = schedule.Steps.Where(step => step.Contour == 1 && step.Segment >= 0).ToArray();
        Assert.Equal(4, second.Length);
        Assert.Equal(22, second[0].TiltTo);
        Assert.Equal(45, second[0].AzimuthTo);
        Assert.Equal(TimeSpan.FromMilliseconds(200), second[1].End - second[1].Start);
    }

    [Fact]
    public void TruncatedJobReturnsOnlyFinishedContours()
    {
        using var reader = new StringReader("5\n+0+0\n6\n9\n+20+0\n10\n7\n+20+0\n");
        var job = EssiSimulationJob.Read(reader);
        Assert.True(job.IsIncomplete);
        var contour = Assert.Single(job.Contours);
        Assert.True(contour.IsMarking);
        Assert.Equal(2, Assert.Single(contour.Moves).End.XWhole);
    }

    [Fact]
    public void CuttingTraceJoinsCornersAndEndsAtThePlaybackPosition()
    {
        UnitPoint[][] paths = [[new(0, 0), new(10, 0), new(10, 10)]];
        var (positions, triangles) = SimulationTrace.BuildGeometry(paths, new Avalonia.Vector(-5, 8), 2, 0.75);

        Assert.Equal(8, positions.Count);
        Assert.Equal(new Avalonia.Point(-5, 9), positions[0]);
        Assert.Equal(new Avalonia.Point(4, 13), positions[6]);
        Assert.Equal(new Avalonia.Point(6, 13), positions[7]);
        Assert.Equal(new[] { 2, 3, 4, 3, 5, 4 }, triangles.Skip(12));

        var mesh = SimulationTrace.BuildMesh(paths, new Avalonia.Vector(-5, 8), 2.5, 2, 0.75);
        Assert.Equal(new System.Numerics.Vector3(4, 13, 2.5f), mesh.Vertices[6]);
        Assert.Equal(triangles, mesh.Triangles);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SmallCuttingCircleFollowsTheProgrammedArcAtCloseZoom(bool counterClockwise)
    {
        var start = new UnitPoint(1.9, 0);
        var move = new EssiSimulationMove(start, start, new UnitPoint(0, 0), counterClockwise, default, 9);
        var arc = new DrawingMotion(move, 0, .5, new UnitPoint(18, -37), CommonEnums.eOperationMode.OpenShape);

        var points = arc.Sample(1);

        Assert.Equal(61, points.Length);
        for (int i = 0; i < points.Length; i++)
            Assert.Equal(arc.PointAt((double)i / (points.Length - 1)), points[i]);
    }

    [Fact]
    public void PiercingRingClosesAndStaysAboveTheOverlappingCut()
    {
        const int size = 160;
        var projection = new ViewportProjection(new Vector3(0, 0, 8), -Vector3.UnitZ, Vector3.UnitY,
            new Avalonia.Size(size, size), 45, 4, .5, 20);
        var ring = SimulationTrace.BuildPiercingMesh(new UnitPoint(0, 0), default, .1, 1, 1, 1);
        Assert.Equal(new[] { ring.Vertices.Length - 2, ring.Vertices.Length - 1, 0, ring.Vertices.Length - 1, 1, 0 },
            ring.Triangles[^6..]);
        var trace = SimulationTrace.BuildMesh([[new(-1.8, 0), new(1.8, 0)]], default, .1, 1);
        var red = SceneMaterial.Emissive(Avalonia.Media.Colors.Red);
        var blue = SceneMaterial.Emissive(Avalonia.Media.Colors.Blue);
        var piercing = new SceneMeshInstance(ring, Matrix4x4.Identity, red, red);
        var cut = new SceneMeshInstance(trace, Matrix4x4.Identity, blue, blue);
        var renderer = new SceneRasterizer();
        uint[] first = new uint[size * size];
        uint[] second = new uint[size * size];

        renderer.Draw(size, size, size, first, projection, [cut, piercing], [], default);
        renderer.Draw(size, size, size, second, projection, [piercing, cut], [], default);

        Assert.Equal(first, second);
        Assert.Equal(0xffff0000u, first[80 * size + 110]);
        Assert.Equal(0xff0000ffu, first[80 * size + 80]);
    }

    [Theory]
    [InlineData(31.5)]
    [InlineData(32)]
    [InlineData(33.25)]
    [InlineData(97.25)]
    public void ActiveMotionSlicesPreserveFlatTriangleOrderAndJoinAcrossBlocks(double limit)
    {
        const int segments = 128;
        var path = Enumerable.Range(0, segments + 1)
            .Select(i => new UnitPoint(Math.Cos(i * .02) * 18, Math.Sin(i * .02) * 18)).ToArray();
        path[32] = path[31];
        var offset = new Avalonia.Vector(-11, 13);
        var expected = SimulationTrace.BuildMesh([path], offset, .1, 1.5, limit / segments);
        var actual = Enumerable.Range(0, (int)Math.Ceiling(limit / 32))
            .Select(block => SimulationTrace.BuildPathSlice(path, offset, .1, 1.5,
                block * 32, Math.Min((block + 1) * 32, limit)));

        Assert.Equal(expected.Triangles.Select(index => expected.Vertices[index]),
            actual.SelectMany(mesh => mesh.Triangles.Select(index => mesh.Vertices[index])));
    }

    [Fact]
    public void CuttingTraceSkipsZeroLengthSegmentsAndKeepsDisconnectedPathsSeparate()
    {
        UnitPoint[][] paths = [[new(0, 0), new(0, 0), new(2, 0)], [new(5, 0), new(6, 0)]];
        var (positions, triangles) = SimulationTrace.BuildGeometry(paths, default, 2, 1);
        Assert.Equal(8, positions.Count);
        Assert.Equal(12, triangles.Count);

        var empty = SimulationTrace.BuildGeometry(paths, default, 2, 0);
        Assert.Empty(empty.Positions);
        Assert.Empty(empty.Triangles);

        var emptyMesh = SimulationTrace.BuildMesh(paths, default, 0, 2, 0);
        Assert.Empty(emptyMesh.Vertices);
        Assert.Empty(emptyMesh.Triangles);
    }

    [Fact]
    public void SheetMeshPreservesTheCuttingSurfaceAndBackFace()
    {
        var top = SimulationSheetMesh.CreateFace(100, 80, 4, SimulationSheetMesh.Face.Top);
        var bottom = SimulationSheetMesh.CreateFace(100, 80, 4, SimulationSheetMesh.Face.Bottom);

        Assert.Equal(new SimulationSheetMesh.Vertex(50, -40, 2), top.Positions[0]);
        Assert.All(top.Positions, point => Assert.Equal(2, point.Z));
        Assert.All(bottom.Positions, point => Assert.Equal(-2, point.Z));
        Assert.Equal(new SimulationSheetMesh.Vertex(0, 0, 1), top.Normal);
        Assert.Equal(new SimulationSheetMesh.Vertex(0, 0, -1), bottom.Normal);
        Assert.Equal(new[] { 2, 1, 0, 0, 3, 2 }, SimulationSheetMesh.Indices);
        var mesh = SimulationSheetMesh.Create(100, 80, 4);
        Assert.Equal(24, mesh.Vertices.Length);
        Assert.Equal(24, mesh.Normals.Length);
        Assert.Equal(36, mesh.Triangles.Length);
        Assert.Equal(new System.Numerics.Vector3(50, -40, 2), mesh.Vertices[16]);
        Assert.Equal(new System.Numerics.Vector3(0, 0, 1), mesh.Normals[16]);
        Assert.Equal(new[] { 18, 17, 16, 16, 19, 18 }, mesh.Triangles.Skip(24).Take(6));
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(0, 400)]
    [InlineData(200, 400)]
    public void ViewportStrokesKeepTheirScreenThicknessAndDepthOrder(double orthographicWidth, float depth)
    {
        var projection = new ViewportProjection(default, -Vector3.UnitZ, Vector3.UnitY, new Avalonia.Size(800, 600),
            45, orthographicWidth, 0.125, 1000);
        Span<Vector3> vertices = stackalloc Vector3[4];
        var start = new Vector3(0, 0, -depth);
        var end = new Vector3(5, 0, -depth);

        Assert.True(projection.TryStroke(start, end, 1.5, 0.001, vertices));
        Assert.True(projection.TryProject(vertices[0], out var first));
        Assert.True(projection.TryProject(vertices[1], out var second));
        Assert.Equal(400, first.X, 3);
        Assert.Equal(300, (first.Y + second.Y) / 2, 3);
        Assert.Equal(1.5, Math.Abs(first.Y - second.Y), 3);
        Assert.True(vertices[0].Z > start.Z);
    }

    [Fact]
    public void ViewportClipsStrokesAtTheNearPlane()
    {
        var projection = new ViewportProjection(default, -Vector3.UnitZ, Vector3.UnitY, new Avalonia.Size(800, 600),
            45, 0, 1, double.PositiveInfinity);
        Span<Vector3> vertices = stackalloc Vector3[4];
        var behind = new Vector3(0, 0, 1);

        Assert.False(projection.TryStroke(behind, new Vector3(1, 0, 0), 2, 0, vertices));
        Assert.True(projection.TryStroke(behind, new Vector3(1, 0, -2), 2, 0, vertices));
        Assert.Equal(-1, vertices[0].Z, 4);
        Assert.Equal(-2, vertices[2].Z, 4);
    }

    [Fact]
    public void TorchBeamMeshKeepsItsOpenEndsAndOutwardWinding()
    {
        var (vertices, triangles) = SimulationBeamMesh.Create();
        Assert.Equal(72, vertices.Length);
        Assert.Equal(216, triangles.Length);
        Assert.Equal(new Vector3(0.5f, -1, 0), vertices[0]);
        Assert.Equal(new Vector3(0.5f, 0, 0), vertices[1]);
        Assert.All(vertices, point => Assert.Equal(0.5, Math.Sqrt(point.X * point.X + point.Z * point.Z), 6));

        var normal = Vector3.Cross(vertices[triangles[1]] - vertices[triangles[0]], vertices[triangles[2]] - vertices[triangles[0]]);
        Assert.True(normal.X > 0);
        Assert.Equal(0, normal.Y);
        Assert.Equal(new[] { 70, 71, 0, 0, 71, 1 }, triangles[^6..]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void SimulationFrameKeepsTheClosestTriangleRegardlessOfDrawOrder(double orthographicWidth)
    {
        var projection = new ViewportProjection(new Vector3(0, 0, 5), -Vector3.UnitZ, Vector3.UnitY,
            new Avalonia.Size(40, 40), 45, orthographicWidth, 0.5, 20);
        var mesh = new SceneMesh([new(-1, -1, 0), new(1, -1, 0), new(0, 1, 0)], [], [0, 1, 2]);
        var near = new SceneMeshInstance(mesh, Matrix4x4.CreateTranslation(0, 0, 1),
            new SceneMaterial(default, Vector3.UnitY, default, 0), null);
        var far = new SceneMeshInstance(mesh, Matrix4x4.Identity,
            new SceneMaterial(default, Vector3.UnitX, default, 0), null);
        uint[] pixels = new uint[42 * 40];
        var renderer = new SceneRasterizer();

        renderer.Draw(40, 40, 42, pixels, projection, [near, far], [], default);
        Assert.Equal(0xff00ff00u, pixels[20 * 42 + 20]);
        Assert.Equal(0u, pixels[39 * 42 + 39]);

        renderer.Draw(40, 40, 42, pixels, projection, [far, near], [], default);
        Assert.Equal(0xff00ff00u, pixels[20 * 42 + 20]);
    }

    [Fact]
    public void OriginalTorchKeepsItsMountFixedWhileTheHeadAndBeamTilt()
    {
        var torch = SimulationTorch.Model;
        var meshes = new System.Collections.Generic.List<SceneMeshInstance>();
        var lights = new System.Collections.Generic.List<SceneLight>();
        var position = new Vector3(30, 20, 5);
        torch.AddToScene(meshes, lights, position, 210.09, 45, 0, false, .025, .0045);
        Assert.Equal(41, meshes.Count);
        Assert.Equal(12, lights.Count);
        Assert.All(meshes, mesh =>
        {
            Assert.Equal(mesh.Mesh.Vertices.Length, mesh.Mesh.Normals.Length);
            Assert.All(mesh.Mesh.Triangles, index => Assert.InRange(index, 0, mesh.Mesh.Vertices.Length - 1));
        });
        var fixedMount = meshes[0];
        var straightHead = meshes[18];
        var fixedWorldLight = lights[0];
        var straightHeadLight = lights[^1];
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
        var entry = new Avalonia.Point(xMm * unitScale, -20 * unitScale);
        var bodyOffset = SimulationTorch.BodyOffsetAtContact(height, scale, azimuth, tilt);
        var body = entry + bodyOffset;
        var meshes = new System.Collections.Generic.List<SceneMeshInstance>();
        var lights = new System.Collections.Generic.List<SceneLight>();
        SimulationTorch.Model.AddToScene(meshes, lights, new Vector3((float)body.X, (float)body.Y, (float)(top + height)),
            scale, azimuth, tilt, true, top, .0045 * unitScale);
        var beam = meshes[^1];
        Assert.Equal(72, beam.Mesh.Vertices.Length);

        var nozzle = Vector3.Transform(Vector3.Zero, beam.Transform);
        var axis = Vector3.TransformNormal(-Vector3.UnitY, beam.Transform);
        Avalonia.Point AtPlane(double z)
        {
            double travel = (z - nozzle.Z) / axis.Z;
            return new Avalonia.Point(nozzle.X + axis.X * travel, nozzle.Y + axis.Y * travel);
        }

        var sheet = new Avalonia.Rect((xMm - 100) * unitScale, -100 * unitScale, 200 * unitScale, 200 * unitScale);
        var exit = SimulationController.CutExitPoint(PlaybackSound.Cutting, entry, sheet, thickness,
            SimulationTorch.CutDirection(azimuth, tilt));
        Assert.NotNull(exit);
        double DistanceMm(Avalonia.Point a, Avalonia.Point b) => new Avalonia.Vector(a.X - b.X, a.Y - b.Y).Length / unitScale;
        Assert.InRange(DistanceMm(AtPlane(top), entry), 0, .001);
        Assert.InRange(DistanceMm(AtPlane(-top), exit.Value), 0, .001);
        Assert.InRange((beam.Mesh.Vertices.Min(vertex => Vector3.Transform(vertex, beam.Transform).Z) - top) / unitScale,
            -.00001, .003);
    }

    [Fact]
    public void CutExitRejectsIncompleteAndOutOfSheetCuts()
    {
        var face = new Avalonia.Rect(-20, -20, 40, 40);
        var entry = new Avalonia.Point(19, 0);
        var tilt = new Vector3(.5f, 0, -1);
        Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Piercing, default, face, 10, tilt));
        Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Postflow, default, face, 10, tilt));
        Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Cutting, entry, face, 10, tilt));
        Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Cutting, new Avalonia.Point(21, 0), face, 10, -tilt));
        Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Cutting, default, face, double.NaN, tilt));
        Assert.Null(SimulationController.CutExitPoint(PlaybackSound.Cutting, default, face, 1, Vector3.UnitX));
        Assert.Equal(new Avalonia.Point(5, 0), SimulationController.CutExitPoint(PlaybackSound.Settling, default, face, 10, tilt));
    }

    [Theory]
    [InlineData(0, 6, 1, true)]
    [InlineData(0, 4, -1, false)]
    [InlineData(0, 5, -1, false)]
    [InlineData(80, -10, -1, true)]
    [InlineData(80, 10, 1, false)]
    [InlineData(80, 10, 0, false)]
    public void SheetDrawingIsVisibleOnlyFromAbove(double orthographicWidth, float cameraZ, float lookZ, bool expected)
    {
        var camera = new ViewportCamera(new(0, -30, cameraZ), new(0, 30, lookZ), Vector3.UnitZ,
            OrthographicWidth: orthographicWidth);

        Assert.Equal(expected, SimulationController.ShowsSheetDrawing(camera, 5));
    }

    [Theory]
    [InlineData("+45+22", 45, 22)]
    [InlineData("+225-22", -135, -22)]
    public void EssiBevelKeepsItsSignedTiltAndEquivalentAzimuth(string bevel, double azimuth, double tilt)
    {
        string file = Fixture("feed-bevel.mpg");
        string codes = File.ReadAllText(file).Replace("#+45+22", "#" + bevel, StringComparison.Ordinal);
        var timeline = new SimulationDocument(file, codes).BuildTimeline(1600);
        var motion = Assert.Single(timeline.Steps, step => step.TiltFrom != 0 && step.Segment >= 0);
        Assert.Equal(azimuth, motion.AzimuthFrom);
        Assert.Equal(tilt, motion.TiltFrom);
    }

    [Fact]
    public void ActiveContourPrefixesMatchJoinsAndKeepPreviouslyPublishedFramesIntact()
    {
        var prefix = new SimulationContourMeshPrefix();
        var material = SceneMaterial.Emissive(Avalonia.Media.Colors.Gold);
        SceneMeshInstance Trace(int id) => new(new SceneMesh([new(id, 0, 0)], [], []), Matrix4x4.Identity, material, material);
        var ring = Trace(-1);
        var blocks = new[] { new[] { Trace(1), Trace(2) }, [], new[] { Trace(3) }, new[] { Trace(4) } };

        ReadOnlyMemory<SceneMeshInstance> AtSegment(SimulationContourMeshPrefix cache, int segment)
        {
            if (cache.Contour != 0)
                cache.Start(0, ring);
            int count = segment / 32;
            for (int i = cache.BlockCount; i < count; i++)
            {
                foreach (var mesh in blocks[i])
                    cache.Append(mesh);
                cache.EndBlock();
            }
            return cache.Prefix(count);
        }

        var published = AtSegment(prefix, 33);
        var savedFrame = new SceneFrame(default, [], [], default, [], 0, ContourMeshes: published);
        foreach (int segment in new[] { 31, 32, 33, 63, 64, 65, 97, 127, 128, 65, 32, 31, 97 })
        {
            var expected = new[] { ring }.Concat(blocks.Take(segment / 32).SelectMany(block => block));
            Assert.Equal(expected, AtSegment(prefix, segment).ToArray());
            Assert.Equal(expected, AtSegment(new SimulationContourMeshPrefix(), segment).ToArray());
        }

        var grownPrefix = AtSegment(prefix, 33);
        AtSegment(prefix, 31);
        Assert.Equal(blocks.Length, prefix.BlockCount);
        Assert.True(grownPrefix.Equals(AtSegment(prefix, 33)));
        prefix.Start(1, null);
        Assert.Empty(prefix.Prefix(0).ToArray());
        Assert.Equal(new[] { ring, blocks[0][0], blocks[0][1] }, savedFrame.ContourMeshes.ToArray());
    }

    [Fact]
    public void SimulationGuideLinesKeepTheirScreenThicknessAndLeaveTheViewWhenClipped()
    {
        var projection = new ViewportProjection(new Vector3(0, 0, 5), -Vector3.UnitZ, Vector3.UnitY,
            new Avalonia.Size(40, 40), 45, 0, .5, 20);
        var line = new LinesVisual3DEx
        {
            Color = Avalonia.Media.Color.FromRgb(139, 191, 227),
            Points = [new(-1, 0, 0), new(1, 0, 0)],
            Thickness = 2
        };
        var strokes = new System.Collections.Generic.List<SceneStroke>();
        line.AddStroke(strokes);
        var stroke = SceneSurface.BuildCpuStroke(projection, Assert.Single(strokes)).GetValueOrDefault();
        Assert.False(stroke.IncludeInFit);
        Assert.True(projection.TryProject(stroke.Mesh.Vertices[0], out var firstEdge));
        Assert.True(projection.TryProject(stroke.Mesh.Vertices[1], out var secondEdge));
        Assert.Equal(2, Math.Abs(firstEdge.Y - secondEdge.Y), 3);

        var pixels = new uint[40 * 40];
        new SceneRasterizer().Draw(40, 40, 40, pixels, projection, [stroke], [], default);
        Assert.Equal(0xff8bbfe3u, pixels[20 * 40 + 20]);

        strokes.Clear();
        line.Offset = new Vector3(0, 0, 6);
        line.AddStroke(strokes);
        Assert.Null(SceneSurface.BuildCpuStroke(projection, Assert.Single(strokes)));
    }

    [Fact]
    public void GuideLineSnapshotsKeepTheirEndpointsWhenTheCallerReusesAnArray()
    {
        var points = new[] { Vector3.Zero, Vector3.UnitX };
        var line = new LinesVisual3DEx { Points = points };
        var strokes = new System.Collections.Generic.List<SceneStroke>();
        line.AddStroke(strokes);

        points[1] = Vector3.UnitY;
        line.Points = points;
        line.AddStroke(strokes);

        Assert.Equal(Vector3.UnitX, strokes[0].Segments.Endpoints[1]);
        Assert.Equal(Vector3.UnitY, strokes[1].Segments.Endpoints[1]);
    }

    [Fact]
    public void SceneSmoothsSilhouettesWithoutCracksBetweenAdjacentTriangles()
    {
        const int width = 1200;
        const int height = 96;
        var projection = new ViewportProjection(new Vector3(0, 0, 4), -Vector3.UnitZ, Vector3.UnitY,
            new Avalonia.Size(width, height), 45, width, .5, 20);
        var mesh = new SceneMesh([new(-599.75f, -20.25f, 0), new(596.25f, -20.25f, 0),
            new(596.25f, 20.25f, 0), new(-599.75f, 20.25f, 0)], [], [0, 1, 2, 0, 2, 3]);
        var surface = new SceneMaterial(default, Vector3.One, default, 0);
        var instance = new SceneMeshInstance(mesh, Matrix4x4.Identity, surface, null);
        var pixels = new uint[width * height];

        new SceneRasterizer().Draw(width, height, width, pixels, projection, [instance], [], default);

        Assert.Equal(0u, pixels[10 * width + 300]);
        var edge = pixels[27 * width + 300];
        Assert.Equal(0x40404040u, edge);
        for (int y = 28; y < 68; y++)
            Assert.All(pixels[(y * width + 1)..(y * width + 1196)], pixel => Assert.Equal(0xffffffffu, pixel));
    }

    [Fact]
    public void SimulationFrameClipsGeometryAtTheCamera()
    {
        var projection = new ViewportProjection(default, -Vector3.UnitZ, Vector3.UnitY,
            new Avalonia.Size(32, 32), 60, 0, 1, 8);
        var mesh = new SceneMesh([new(-1, -1, -3), new(1, -1, -3), new(0, 1, 0)], [], [0, 1, 2]);
        var surface = new SceneMaterial(default, Vector3.One, default, 0);
        var crossing = new SceneMeshInstance(mesh, Matrix4x4.Identity, surface, surface);
        var behind = crossing with { Transform = Matrix4x4.CreateTranslation(0, 0, 5) };
        var renderer = new SceneRasterizer();
        uint[] pixels = new uint[32 * 32];

        renderer.Draw(32, 32, 32, pixels, projection, [crossing], [], default);
        Assert.Contains(0xffffffffu, pixels);
        renderer.Draw(32, 32, 32, pixels, projection, [behind], [], default);
        Assert.All(pixels, color => Assert.Equal(0u, color));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void SimulationCameraZoomKeepsThePickedPointAtTheCursor(double width)
    {
        var viewport = new Avalonia.Size(800, 600);
        var camera = new ViewportCamera(new(0, 0, 5), new(0, 0, -5), Vector3.UnitY, OrthographicWidth: width);
        var anchor = new Vector3(1, 0.5f, 0);
        Assert.True(camera.Projection(viewport).TryProject(anchor, out var before));
        Assert.True(camera.Zoom(-0.12, anchor).Projection(viewport).TryProject(anchor, out var after));
        Assert.Equal(before.X, after.X, 3);
        Assert.Equal(before.Y, after.Y, 3);
    }

    [Fact]
    public void SimulationCameraPicksTheClosestMeshAndRejectsAGap()
    {
        var viewport = new Avalonia.Size(800, 600);
        var camera = new ViewportCamera(new(0, 0, 5), new(0, 0, -5), Vector3.UnitY);
        var mesh = new SceneMesh([new(-1, -1, 0), new(1, -1, 0), new(0, 1, 0)], [], [0, 1, 2]);
        var far = new SceneMeshInstance(mesh, Matrix4x4.Identity, new SceneMaterial(), null);
        var near = far with { Transform = Matrix4x4.CreateTranslation(0, 0, 2) };

        Assert.Equal(new Vector3(0, 0, 2), camera.Pick(new Avalonia.Point(400, 300), viewport, [near, far]));
        Assert.Null(camera.Pick(new Avalonia.Point(10, 10), viewport, [near, far]));
        Assert.Null(camera.Pick(new Avalonia.Point(400, 300), viewport, [near with { Front = null }]));
    }

    [Fact]
    public void SimulationViewCubeSelectsTheVisibleFace()
    {
        var front = new ViewportCamera(new(5, 0, 0), new(-5, 0, 0), Vector3.UnitZ);
        var center = new Avalonia.Point(ViewportGizmos.CubeSize / 2, ViewportGizmos.CubeSize / 2);

        Assert.Equal(ViewportGizmos.Front, ViewportGizmos.PickFace(front, center));
        Assert.Equal(ViewportGizmos.Top, ViewportGizmos.PickFace(front.Face(Vector3.UnitZ, Vector3.UnitY), center));
        Assert.Null(ViewportGizmos.PickFace(front, new Avalonia.Point(0, 0)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void SimulationRectangleZoomCentersTheSelectedArea(double width)
    {
        var viewport = new Avalonia.Size(800, 600);
        var camera = new ViewportCamera(new(0, 0, 5), new(0, 0, -5), Vector3.UnitY, OrthographicWidth: width);
        var area = new Avalonia.Rect(100, 250, 200, 150);
        var (origin, ray) = camera.Projection(viewport).Ray(area.Center);
        var anchor = origin + ray * (-origin.Z / ray.Z);

        var zoomed = camera.ZoomToArea(area, viewport);
        Assert.True(zoomed.Projection(viewport).TryProject(anchor, out var center));
        Assert.Equal(400, center.X, 3);
        Assert.Equal(300, center.Y, 3);
    }
}
