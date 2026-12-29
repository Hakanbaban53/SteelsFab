using SteelsFab.CadCam.Shared.Core;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;

namespace SteelsFab.Simulator.Core
{
    internal sealed partial class SimulationController
    {
        private readonly SimulationPlaybackClock playbackClock = new(TimeProvider.System);

        private static TimeSpan PlaybackTime(double seconds)
        {
            return TimeSpan.FromTicks((long)Math.Round(seconds * TimeSpan.TicksPerSecond));
        }

        private int PlaybackLine { get; set; }
        private PlaybackSound CurrentProcess { get; set; }
        private UnitPoint[][][] tracePoints = [];
        private StreamGeometry[][] torchPaths = [];
        private ArrayBufferWriter<SceneMeshInstance> completedMeshes = new();
        private readonly List<int> completedMeshEnds = [0];
        private ReadOnlyMemory<SceneMeshInstance> contourMeshes;
        private bool contourMeshesChanged;
        private TraceMesh[][][] traceBlocks = [];
        private SceneMesh[] piercings = [];
        private SimulationContourMeshPrefix activeContourPrefix = new();
        private TimelineStep? contourStep;
        private TraceMesh[] contourTail = [];
        private readonly List<SceneMesh> activeMotionBlocks = [];
        private int activeMotionBlockCount;
        private readonly object activeTraceBuffer = new();
        private const int TraceBlockSize = 32;
        private int finishedContourCount;

        private readonly record struct TraceMesh(SceneMesh Mesh, CommonEnums.EOperationMode? Operation, bool RetainBuffer = false);

        private void SynchronizeAudio()
        {
            audioMixer.SetPlaying(playbackState == PlaybackState.Playing && PlaybackControls.btnMute.IsChecked != true);
        }

        internal void PauseInBackground()
        {
            if (playbackState == PlaybackState.Playing)
            {
                PausePlayback();
            }
        }

        private void SetPlaybackState(PlaybackState state)
        {
            playbackState = state;
            PlaybackControls.btnPlayPause.Classes.Set("playing", state == PlaybackState.Playing);
            object? action = workspace.Resources[state switch
            {
                PlaybackState.Playing => "Pause",
                PlaybackState.Paused => "Resume",
                PlaybackState.Ready => "Play",
                _ => "Play"
            }];
            ToolTip.SetTip(PlaybackControls.btnPlayPause, action);
            AutomationProperties.SetName(PlaybackControls.btnPlayPause, action as string);
            SynchronizeAudio();
            SynchronizeProcessEffects();
            if (state == PlaybackState.Playing)
            {
                sceneTimer.Start();
            }
            else
            {
                sceneTimer.Stop();
            }

            RequestSceneFrame();
        }

        private void PausePlayback()
        {
            playbackClock.Pause();
            if (CurrentPlaybackTime >= jobDuration)
            {
                CompletePlayback();
                return;
            }
            RenderPlaybackFrame(CurrentPlaybackTime);
            SetPlaybackState(PlaybackState.Paused);
            UpdatePlaybackPosition();
        }

        private void ResumePlayback()
        {
            playbackClock.SetSpeed(PlaybackSpeed);
            playbackClock.Resume();
            SetPlaybackState(PlaybackState.Playing);
            UpdatePlaybackPosition();
        }

        private void SeekToTime(TimeSpan time, bool resume)
        {
            if (timeline.Count == 0)
            {
                return;
            }

            if (time >= jobDuration)
            {
                CompletePlayback();
                return;
            }
            if (time <= TimeSpan.Zero && !resume)
            {
                ResetPlayback();
                return;
            }

            SetPlaybackState(PlaybackState.Paused);
            workspaceCompleted = false;
            playbackClock.Seek(time);
            RenderPlaybackFrame(time);
            if (resume)
            {
                ResumePlayback();
            }
            else
            {
                UpdatePlaybackPosition();
            }
        }

        private void AdvancePlayback()
        {
            if (playbackState != PlaybackState.Playing || changingProgressWithPointer)
            {
                return;
            }

            TimeSpan time = CurrentPlaybackTime;
            if (time >= jobDuration)
            {
                CompletePlayback();
            }
            else if (IsSceneVisible)
            {
                RenderPlaybackFrame(time);
            }
        }

        private void RemovePlaybackClock()
        {
            playbackClock.Seek(TimeSpan.Zero);
        }

        private Point torchPosition;
        private double torchDepth = 3;

        private void SetTorchPosition(UnitPoint point)
        {
            Point previous = torchPosition;
            torchPosition = new Point(point.X, point.Y);
            if (previous.X != torchPosition.X)
            {
                torchRig.SetTorchX(torchPosition.X);
            }

            if (previous.Y != torchPosition.Y)
            {
                torchRig.SetTorchY(torchPosition.Y);
            }
        }

        private void SetTorchDepth(double depth)
        {
            if (torchDepth.Equals(depth))
            {
                return;
            }

            torchDepth = depth;
            torchRig.SetTorchDepth(depth);
        }

        private UnitPoint HomePosition => document.Home;

        private void CompletePlayback()
        {
            SetPlaybackState(PlaybackState.Ready);
            RemovePlaybackClock();
            workspaceCompleted = true;
            ResetRenderedFrame(complete: true);
            UpdatePlaybackPosition();
        }

        private void BuildPlaybackGeometry()
        {
            double spacing = UnitScale * lastSmoothnessFactor;
            DrawingMotion[][] motions = document.Motions;
            tracePoints = [.. motions.Select(contour => contour.Select(motion => motion.Sample(spacing)).ToArray())];
            torchPaths = [.. tracePoints.Select(contour => new StreamGeometry[contour.Length])];
            contourStep = null;
            contourTail = [];
            InvalidateTraceMaterials();
            traceBlocks = [.. tracePoints.Select(contour => new TraceMesh[(contour.Length + TraceBlockSize - 1) / TraceBlockSize][])];
            viewPort.BufferScope = traceBlocks;
            piercings = new SceneMesh[motions.Length];
            for (int contour = 0; contour < motions.Length; contour++)
            {
                if (document.Operations[contour] != CommonEnums.EOperationMode.Marking)
                {
                    piercings[contour] = SimulationTrace.BuildPiercingMesh(document.Entry(contour), SheetOrigin,
                        TraceHeight, UnitScale, otherUnitScale, otherWidth);
                }
            }
        }

        private double TraceHeight => SheetTopZ + (.1 * UnitScale);

        private SceneMesh BuildTraceMesh(IEnumerable<UnitPoint[]> paths, double fraction = 1)
        {
            return SimulationTrace.BuildMesh(paths, SheetOrigin, TraceHeight, otherWidth, fraction);
        }

        private TraceMesh[] BuildTraceRange(int contour, int start, int count, bool retainBuffer = false)
        {
            List<TraceMesh> group = [];
            IEnumerable<IGrouping<CommonEnums.EOperationMode, int>> pathsByMode = Enumerable.Range(start, count)
                .Where(segment => document.Motions[contour][segment].Operation != CommonEnums.EOperationMode.CommoncutIgnore)
                .GroupBy(segment => document.Motions[contour][segment].Operation);
            foreach (IGrouping<CommonEnums.EOperationMode, int> paths in pathsByMode)
            {
                SceneMesh mesh = BuildTraceMesh(paths.Select(segment => tracePoints[contour][segment]));
                if (mesh.Vertices.Length > 0)
                {
                    group.Add(new TraceMesh(mesh, paths.Key, retainBuffer));
                }
            }
            return [.. group];
        }

        private TraceMesh[] GetTraceBlock(int contour, int block)
        {
            int start = block * TraceBlockSize;
            int length = Math.Min(TraceBlockSize, tracePoints[contour].Length - start);
            return traceBlocks[contour][block] ??= BuildTraceRange(contour, start, length, retainBuffer: true);
        }

        private void InvalidateTraceMaterials()
        {
            completedMeshes = new ArrayBufferWriter<SceneMeshInstance>();
            completedMeshEnds.Clear();
            completedMeshEnds.Add(0);
            activeContourPrefix = new SimulationContourMeshPrefix();
            contourMeshesChanged = true;
        }

        private ReadOnlyMemory<SceneMeshInstance> CompletedMeshPrefix()
        {
            // Published prefixes can outlive this update. Only append after the last
            // published element, including when playback rewinds and advances again.
            for (int contour = completedMeshEnds.Count - 1; contour < finishedContourCount; contour++)
            {
                for (int block = 0; block < traceBlocks[contour].Length; block++)
                {
                    foreach (TraceMesh trace in GetTraceBlock(contour, block))
                    {
                        Append(trace);
                    }
                }

                if (piercings[contour] is { } piercing)
                {
                    Append(new TraceMesh(piercing, null, RetainBuffer: true));
                }

                completedMeshEnds.Add(completedMeshes.WrittenCount);
            }
            return completedMeshes.WrittenMemory[..completedMeshEnds[finishedContourCount]];

            void Append(TraceMesh trace)
            {
                completedMeshes.GetSpan(1)[0] = TraceInstance(trace);
                completedMeshes.Advance(1);
            }
        }

        private ReadOnlyMemory<SceneMeshInstance> ActiveContourPrefix()
        {
            if (contourStep == null || (contourStep.Segment < 0 && contourStep.Phase != PlaybackSound.Settling))
            {
                return default;
            }

            int contour = contourStep.Contour;
            if (activeContourPrefix.Contour != contour)
            {
                SceneMeshInstance? piercing = piercings[contour] is { } mesh
                    ? TraceInstance(new TraceMesh(mesh, null, RetainBuffer: true)) : null;
                activeContourPrefix.Start(contour, piercing);
            }
            int blocks = Math.Max(0, contourStep.Segment) / TraceBlockSize;
            for (int block = activeContourPrefix.BlockCount; block < blocks; block++)
            {
                foreach (TraceMesh trace in GetTraceBlock(contour, block))
                {
                    activeContourPrefix.Append(TraceInstance(trace));
                }

                activeContourPrefix.EndBlock();
            }
            return activeContourPrefix.Prefix(blocks);
        }

        private SceneMeshInstance TraceInstance(TraceMesh trace, object? dynamicBufferOwner = null)
        {
            SceneMaterial material = scenePalette.TraceFor(trace.Operation);
            return new SceneMeshInstance(trace.Mesh, Matrix4x4.Identity, material, material, RetainBuffer: trace.RetainBuffer,
                DynamicBufferOwner: dynamicBufferOwner);
        }

        internal static bool ShowsSheetDrawing(ViewportCamera camera, double sheetTopZ)
        {
            return camera.OrthographicWidth > 0 ? camera.Look.Z < 0 : camera.Position.Z > sheetTopZ;
        }

        private void UpdateSceneMeshes()
        {
            List<SceneMeshInstance> meshes = viewPort.Meshes;
            List<SceneLight> lights = viewPort.Lights;
            List<SceneStroke> strokes = viewPort.Strokes;
            meshes.Clear();
            lights.Clear();
            strokes.Clear();
            viewPort.AmbientLight = SimulationTorch.Model.Ambient;
            if (torchRig != null)
            {
                (double X, double Y, double Z) = torchRig.TorchOffset;
                Avalonia.Vector offset = SimulationTorch.BodyOffsetAtContact(Z - SheetTopZ, TorchScale, torchAzimuth, torchTilt);
                Vector3 position = new((float)(X + offset.X), (float)(Y + offset.Y), (float)Z);
                SimulationTorch.Model.AddToScene(meshes, lights, position,
                    TorchScale, torchAzimuth, torchTilt, HasVisibleBeam, SheetTopZ, TorchBeamDiameter);
            }
            if (torchRig?.SheetMesh is { } sheet)
            {
                meshes.Add(new SceneMeshInstance(sheet, Matrix4x4.Identity, scenePalette.Sheet, null));
            }

            viewPort.StrokeInsertionIndex = meshes.Count;
            bool showSheetDrawing = ShowsSheetDrawing(viewPort.Pose, SheetTopZ);
            if (showSheetDrawing)
            {
                PlannedTravel.AddStroke(strokes);
                PlannedTrace.AddStroke(strokes);
                sheetOutline.AddStroke(strokes);
            }
            ViewportView.PlannedTraceLegend.IsVisible = showSheetDrawing && PlannedTrace.IsVisible;
            processSparks.AddStroke(strokes);
            processCore.AddStroke(strokes);
            cutExitCore.AddStroke(strokes);
            cutExitSparks.AddStroke(strokes);
            ReadOnlyMemory<SceneMeshInstance> completed = CompletedMeshPrefix();
            viewPort.CompletedMeshes = showSheetDrawing ? completed : default;
            if (contourMeshesChanged)
            {
                contourMeshes = ActiveContourPrefix();
                contourMeshesChanged = false;
            }
            viewPort.ContourMeshes = showSheetDrawing ? contourMeshes : default;
            if (!showSheetDrawing)
            {
                return;
            }

            foreach (TraceMesh trace in contourTail)
            {
                meshes.Add(TraceInstance(trace));
            }

            for (int block = 0; block < activeMotionBlockCount; block++)
            {
                if (activeMotionBlocks[block].Triangles.Length != 0)
                {
                    meshes.Add(TraceInstance(new TraceMesh(activeMotionBlocks[block], activeTraceOperation)));
                }
            }

            if (activeTrace is { Vertices.Length: > 0 })
            {
                meshes.Add(TraceInstance(new TraceMesh(activeTrace, activeTraceOperation), activeTraceBuffer));
            }
        }

        private void UpdateTraceModels(TimelineStep step)
        {
            contourMeshesChanged = true;
            contourStep = step;
            int tail = step.Segment % TraceBlockSize;
            contourTail = tail > 0 ? BuildTraceRange(step.Contour, step.Segment - tail, tail) : [];

            activeMotionBlocks.Clear();
            activeTrace = null;
            activeTraceOperation = null;
            activePath = null;
            if (step.Segment < 0)
            {
                return;
            }

            DrawingMotion motion = document.Motions[step.Contour][step.Segment];
            UnitPoint[] points = tracePoints[step.Contour][step.Segment];
            if (!motion.IsLine)
            {
                activePath = torchPaths[step.Contour][step.Segment] ??= CreateTorchPath(points, step.From, step.To);
            }

            if (motion.Operation != CommonEnums.EOperationMode.CommoncutIgnore)
            {
                activeTraceOperation = motion.Operation;
            }
        }

        private void UpdateActiveTrace(TimelineStep step, double fraction)
        {
            activeMotionBlockCount = 0;
            activeTrace = null;
            if (activeTraceOperation == null || fraction <= 0)
            {
                return;
            }

            UnitPoint[] path = tracePoints[step.Contour][step.Segment];
            if (path.Length <= TraceBlockSize + 1 || fraction >= 1)
            {
                activeTrace = BuildTraceMesh([path], fraction);
                return;
            }
            double limit = (path.Length - 1) * fraction;
            activeMotionBlockCount = (int)limit / TraceBlockSize;
            for (int block = activeMotionBlocks.Count; block < activeMotionBlockCount; block++)
            {
                activeMotionBlocks.Add(SimulationTrace.BuildPathSlice(path, SheetOrigin, TraceHeight, otherWidth,
                    block * TraceBlockSize, (block + 1) * TraceBlockSize));
            }

            int first = activeMotionBlockCount * TraceBlockSize;
            if (first < limit)
            {
                activeTrace = SimulationTrace.BuildPathSlice(path, SheetOrigin, TraceHeight, otherWidth, first, limit);
            }
        }

        private static StreamGeometry CreateTorchPath(UnitPoint[] points, UnitPoint start, UnitPoint end)
        {
            StreamGeometry path = new();
            using StreamGeometryContext geometry = path.Open();
            geometry.BeginFigure(new Point(start.X, start.Y), isFilled: false);
            if (points.Length < 2)
            {
                geometry.LineTo(new Point(end.X, end.Y));
            }
            else
            {
                for (int index = 1; index < points.Length; index++)
                {
                    geometry.LineTo(new Point(points[index].X, points[index].Y));
                }
            }

            geometry.EndFigure(isClosed: false);
            return path;
        }
    }
}
