using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Avalonia;
using Avalonia.Media;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Scene3D;

namespace SteelsCAM.Simulator;

public partial class SimulationController
{
	private readonly SimulationPlaybackClock playbackClock = new(TimeProvider.System);

	private static TimeSpan PlaybackTime(double seconds) =>
		TimeSpan.FromTicks((long)Math.Round(seconds * TimeSpan.TicksPerSecond));

	private int PlaybackLine { get; set; }
	private PlaybackSound CurrentProcess { get; set; }
	private TimeSpan phaseStart;
	private UnitPoint[][][] tracePoints;
	private StreamGeometry[][] torchPaths;
	private TraceMesh[][] finishedContours;
	private TraceMesh[][][] traceBlocks;
	private SceneMesh[] piercings;
	private readonly List<TraceMesh> contourTrace = [];
	private const int TraceBlockSize = 32;
	private int finishedContourCount;

	private readonly record struct TraceMesh(SceneMesh Mesh, CommonEnums.eOperationMode? Operation);

	private void UpdateProcessFeedback(TimeSpan time)
	{
		SynchronizeAudio(time);
		SynchronizeProcessEffects();
	}

	private void SynchronizeAudio(TimeSpan? time = null)
	{
		bool silent = playbackState != PlaybackState.Playing || playbackControls.btnMute.IsChecked == true;
		var sound = silent ? PlaybackSound.Silent : CurrentProcess;
		var position = (time ?? CurrentPlaybackTime) - phaseStart;
		double speed = PlaybackSpeed;
		audioPlayer_0.SetPlaying(sound == PlaybackSound.Cutting, silent);
		audioPlayer_1.SetPlaying(sound == PlaybackSound.Piercing, silent, position, speed);
		traverseAudio.SetPlaying(sound == PlaybackSound.Traverse, silent);
		gasAudio.SetPlaying(sound is PlaybackSound.Preflow or PlaybackSound.Ignition or PlaybackSound.Piercing
			or PlaybackSound.Settling or PlaybackSound.Cutting or PlaybackSound.Postflow, silent);
		ignitionAudio?.SetPlaying(sound == PlaybackSound.Ignition, silent, position, speed);
		audioMixer.StartIfNeeded();
	}

	private void SetPlaybackState(PlaybackState state)
	{
		playbackState = state;
		playbackControls.btnPlayPause.Classes.Set("playing", state == PlaybackState.Playing);
		playbackControls.btnPlayPause.Content = Window.Resources[state switch
		{
			PlaybackState.Playing => "Pause",
			PlaybackState.Paused => "Resume",
			_ => "Play"
		}];
		UpdateProcessFeedback(CurrentPlaybackTime);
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
			return;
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
			ResumePlayback();
		else
			UpdatePlaybackPosition();
	}

	private void AdvancePlayback()
	{
		if (playbackState != PlaybackState.Playing || changingProgressWithPointer)
			return;
		var time = CurrentPlaybackTime;
		if (time >= jobDuration)
			CompletePlayback();
		else
			RenderPlaybackFrame(time);
	}

	private void RemovePlaybackClock() => playbackClock.Seek(TimeSpan.Zero);

	private Avalonia.Point torchPosition;
	private double torchDepth = 3;

	private void SetTorchPosition(UnitPoint point)
	{
		var previous = torchPosition;
		torchPosition = new Avalonia.Point(point.X, point.Y);
		if (!previous.X.Equals(torchPosition.X))
			class59_0.SetTorchX(torchPosition.X);
		if (!previous.Y.Equals(torchPosition.Y))
			class59_0.SetTorchY(torchPosition.Y);
	}

	private void SetTorchDepth(double depth)
	{
		if (torchDepth.Equals(depth))
			return;
		torchDepth = depth;
		class59_0.SetTorchDepth(depth);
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
		double spacing = UnitScale * double_20;
		var motions = document.Motions;
		tracePoints = motions.Select(contour => contour.Select(motion => motion.Sample(spacing)).ToArray()).ToArray();
		torchPaths = tracePoints.Select(contour => new StreamGeometry[contour.Length]).ToArray();
		finishedContours = new TraceMesh[motions.Length][];
		traceBlocks = tracePoints.Select(contour => new TraceMesh[(contour.Length + TraceBlockSize - 1) / TraceBlockSize][]).ToArray();
		piercings = new SceneMesh[motions.Length];
		for (int contour = 0; contour < motions.Length; contour++)
		{
			if (document.Operations[contour] != CommonEnums.eOperationMode.Marking)
				piercings[contour] = SimulationTrace.BuildPiercingMesh(document.Entry(contour), SheetOrigin,
					TraceHeight, UnitScale, double_25, double_26);
		}
	}

	private double TraceHeight => SheetTopZ + .1 * UnitScale;

	private SceneMesh BuildTraceMesh(IEnumerable<UnitPoint[]> paths, double fraction = 1)
	{
		return SimulationTrace.BuildMesh(paths, SheetOrigin, TraceHeight, double_26, fraction);
	}

	private TraceMesh[] BuildTraceRange(int contour, int start, int count)
	{
		var group = new List<TraceMesh>();
		var pathsByMode = Enumerable.Range(start, count)
			.Where(segment => document.Motions[contour][segment].Operation != CommonEnums.eOperationMode.CommoncutIgnore)
			.GroupBy(segment => document.Motions[contour][segment].Operation);
		foreach (var paths in pathsByMode)
		{
			var mesh = BuildTraceMesh(paths.Select(segment => tracePoints[contour][segment]));
			if (mesh.Vertices.Length > 0)
				group.Add(new TraceMesh(mesh, paths.Key));
		}
		return group.ToArray();
	}

	private TraceMesh[] GetTraceBlock(int contour, int block)
	{
		int start = block * TraceBlockSize;
		int length = Math.Min(TraceBlockSize, tracePoints[contour].Length - start);
		return traceBlocks[contour][block] ??= BuildTraceRange(contour, start, length);
	}

	private TraceMesh[] GetFinishedContour(int contour)
	{
		if (finishedContours[contour] != null)
			return finishedContours[contour];
		var group = new List<TraceMesh>();
		for (int block = 0; block < traceBlocks[contour].Length; block++)
			group.AddRange(GetTraceBlock(contour, block));
		if (piercings[contour] is { } piercing)
			group.Add(new TraceMesh(piercing, null));
		return finishedContours[contour] = group.ToArray();
	}

	private void UpdateSceneMeshes(ViewportProjection projection)
	{
		var meshes = viewPort.Meshes;
		var lights = viewPort.Lights;
		meshes.Clear();
		lights.Clear();
		viewPort.AmbientLight = SimulationTorch.Model.Ambient;
		if (class59_0 != null)
		{
			var offset = class59_0.TorchOffset;
			SimulationTorch.Model.AddToScene(meshes, lights, new Vector3((float)offset.X, (float)offset.Y, (float)offset.Z),
				TorchScale, TorchZAxisRotationAngle, Torch1RotationAngle, HasVisibleBeam, torchBeamLength, TorchBeamDiameter);
		}
		if (class59_0?.SheetMesh is { } sheet)
			meshes.Add(new SceneMeshInstance(sheet, Matrix4x4.Identity, scenePalette.Sheet, null));
		PlannedTravel.AddMesh(projection, meshes);
		PlannedTrace.AddMesh(projection, meshes);
		sheetOutline.AddMesh(projection, meshes);
		processSparks.AddMesh(projection, meshes);
		processCore.AddMesh(projection, meshes);
		for (int contour = 0; contour < finishedContourCount; contour++)
			foreach (var trace in GetFinishedContour(contour))
				AddTrace(trace);
		foreach (var trace in contourTrace)
			AddTrace(trace);
		if (activeTrace != null)
			AddTrace(new TraceMesh(activeTrace, activeTraceOperation));

		void AddTrace(TraceMesh trace)
		{
			if (trace.Mesh.Vertices.Length == 0)
				return;
			var material = scenePalette.TraceFor(trace.Operation);
			meshes.Add(new SceneMeshInstance(trace.Mesh, Matrix4x4.Identity, material, material));
		}
	}

	private void ShowContourPrefix(int contour, int segment)
	{
		if (piercings[contour] is { } piercing)
			contourTrace.Add(new TraceMesh(piercing, null));
		int completeBlocks = segment / TraceBlockSize;
		for (int block = 0; block < completeBlocks; block++)
			contourTrace.AddRange(GetTraceBlock(contour, block));
		int tail = segment % TraceBlockSize;
		if (tail > 0)
			contourTrace.AddRange(BuildTraceRange(contour, completeBlocks * TraceBlockSize, tail));
	}

	private void UpdateTraceModels(TimelineStep previous, TimelineStep step)
	{
		bool nextSegment = previous != null && previous.Contour == step.Contour && previous.Segment >= 0
			&& step.Segment == previous.Segment + 1 && step.Segment % TraceBlockSize != 0;
		if (nextSegment)
		{
			if (activeTraceOperation is { } operation)
			{
				var mesh = BuildTraceMesh([tracePoints[previous.Contour][previous.Segment]]);
				contourTrace.Add(new TraceMesh(mesh, operation));
			}
		}
		else
		{
			contourTrace.Clear();
			if (step.Segment >= 0)
				ShowContourPrefix(step.Contour, step.Segment);
			else if (step.Phase == PlaybackSound.Settling && piercings[step.Contour] is { } piercing)
				contourTrace.Add(new TraceMesh(piercing, null));
		}

		activeTrace = null;
		activeTraceOperation = null;
		activePath = null;
		if (step.Segment < 0)
			return;
		var motion = document.Motions[step.Contour][step.Segment];
		var points = tracePoints[step.Contour][step.Segment];
		if (!motion.IsLine)
			activePath = torchPaths[step.Contour][step.Segment] ??= CreateTorchPath(points, step.From, step.To);
		if (motion.Operation != CommonEnums.eOperationMode.CommoncutIgnore)
			activeTraceOperation = motion.Operation;
	}

	private static StreamGeometry CreateTorchPath(UnitPoint[] points, UnitPoint start, UnitPoint end)
	{
		var path = new StreamGeometry();
		using var geometry = path.Open();
		geometry.BeginFigure(new Point(start.X, start.Y), isFilled: false);
		if (points.Length < 2)
			geometry.LineTo(new Point(end.X, end.Y));
		else
			for (int index = 1; index < points.Length; index++)
				geometry.LineTo(new Point(points[index].X, points[index].Y));
		geometry.EndFigure(isClosed: false);
		return path;
	}
}
