using System;
using System.Collections.Generic;
using Avalonia.Media;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Scene3D;

namespace SteelsCAM.Simulator;

public partial class SimulationController
{
	private readonly List<TimelineStep> timeline = new();
	private TimeSpan[] contourEntryTimes;
	private TimelineStep[][] motionSteps;
	private TimeSpan jobDuration;
	private TimelineStep renderedStep;
	private SceneMesh activeTrace;
	private CommonEnums.eOperationMode? activeTraceOperation;
	private StreamGeometry activePath;

	private TimeSpan CurrentPlaybackTime => workspaceCompleted ? jobDuration : playbackClock.Position;

	private void BuildTimeline()
	{
		var parameters = new PlaybackParameters(double_16, double_18, double_19, configuration_0.IsLaserMachine,
			double_17, class59_0.Double_1, class59_0.Double_2, class59_0.Duration_0, class59_0.Duration_1);
		var schedule = document.BuildTimeline(parameters);
		timeline.Clear();
		timeline.AddRange(schedule.Steps);
		contourEntryTimes = schedule.ContourEntryTimes;
		motionSteps = schedule.MotionSteps;
		jobDuration = schedule.Duration;
		playbackClock.Duration = jobDuration;
		audioMixer.SetTimeline(schedule.Steps);
	}

	private TimelineStep StepAt(TimeSpan time) =>
		renderedStep != null && time >= renderedStep.Start && time < renderedStep.End
			? renderedStep : SimulationTimeline.StepAt(timeline, time);

	private void RenderPlaybackFrame(TimeSpan time)
	{
		if (timeline.Count == 0)
			return;
		var step = StepAt(time);
		double fraction = step.ProgressAt(time);
		var previous = renderedStep;
		if (step != previous)
		{
			renderedStep = step;
			PlaybackLine = step.Line;
			finishedContourCount = step.Contour + (step.Phase == PlaybackSound.Postflow ? 1 : 0);
			UpdateTraceModels(previous, step);
			if (CurrentProcess != step.Phase)
			{
				CurrentProcess = step.Phase;
				SynchronizeProcessEffects();
			}
		}

		UnitPoint point = step.From + (step.To - step.From) * fraction;
		if (activePath != null && activePath.TryGetPointAtDistance(activePath.ContourLength * fraction, out var sampled))
			point = new UnitPoint(sampled.X, sampled.Y);
		var cutPoint = point;
		double azimuth = step.AzimuthFrom + (step.AzimuthTo - step.AzimuthFrom) * fraction;
		double tilt = step.TiltFrom + (step.TiltTo - step.TiltFrom) * fraction;
		if (tilt != 0)
		{
			var offset = method_91(tilt, azimuth);
			point += new UnitPoint(offset.X, offset.Y);
		}
		Torch1RotationAngle = Math.Abs(tilt);
		TorchZAxisRotationAngle = azimuth;
		SetTorchPosition(point);
		SetTorchDepth(step.FromDepth + (step.ToDepth - step.FromDepth) * fraction);
		DrawProcessEffects(cutPoint, time);
		activeTrace = activeTraceOperation != null && fraction > 0
			? BuildTraceMesh([tracePoints[step.Contour][step.Segment]], fraction)
			: null;
		RequestSceneFrame();
	}

	private void RenderScrubPreview(TimeSpan time)
	{
		if (time <= TimeSpan.Zero || time >= jobDuration)
		{
			ResetRenderedFrame(time >= jobDuration);
			UpdatePlaybackInspector(time <= TimeSpan.Zero ? 0 : workspaceCommands.Count);
			return;
		}
		RenderPlaybackFrame(time);
		UpdatePlaybackInspector(PlaybackLine);
	}

	private void ResetRenderedFrame(bool complete)
	{
		renderedStep = null;
		activeTrace = null;
		activeTraceOperation = null;
		activePath = null;
		contourTrace.Clear();
		finishedContourCount = complete ? document.Motions.Length : 0;
		PlaybackLine = complete ? workspaceCommands.Count : 0;
		CurrentProcess = PlaybackSound.Silent;
		SynchronizeProcessEffects();
		Torch1RotationAngle = 0;
		TorchZAxisRotationAngle = 0;
		SetTorchPosition(HomePosition);
		SetTorchDepth(class59_0.Double_1);
		RequestSceneFrame();
	}
}
