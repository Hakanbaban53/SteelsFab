using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;

namespace SteelsFab.Simulator.Core
{
    internal sealed partial class SimulationController
    {
        private readonly List<TimelineStep> timeline = [];
        private TimeSpan[] contourEntryTimes = [];
        private TimelineStep?[][] motionSteps = [];
        private TimeSpan jobDuration;
        private TimelineStep? renderedStep;
        private SceneMesh? activeTrace;
        private CommonEnums.EOperationMode? activeTraceOperation;
        private StreamGeometry? activePath;

        private TimeSpan CurrentPlaybackTime => workspaceCompleted ? jobDuration : playbackClock.Position;

        private void BuildTimeline()
        {
            PlaybackParameters parameters = new(otherCuttingSpeed, travelSpeed, markingSpeed, simulationProfile.IsLaserMachine,
                pierceSeconds, torchRig.CutHeight, torchRig.TravelHeight, torchRig.LiftDuration, torchRig.LowerDuration);
            SimulationTimeline schedule = document.BuildTimeline(parameters);
            timeline.Clear();
            timeline.AddRange(schedule.Steps);
            contourEntryTimes = schedule.ContourEntryTimes;
            motionSteps = schedule.MotionSteps;
            jobDuration = schedule.Duration;
            playbackClock.Duration = jobDuration;
            audioMixer.SetTimeline(schedule.Steps);
        }

        private TimelineStep StepAt(TimeSpan time)
        {
            return renderedStep != null && time >= renderedStep.Start && time < renderedStep.End
                ? renderedStep : SimulationTimeline.StepAt(timeline, time);
        }

        private void RenderPlaybackFrame(TimeSpan time)
        {
            if (timeline.Count == 0)
            {
                return;
            }

            TimelineStep step = StepAt(time);
            double fraction = step.ProgressAt(time);
            TimelineStep? previous = renderedStep;
            if (step != previous)
            {
                renderedStep = step;
                PlaybackLine = step.Line;
                finishedContourCount = step.Contour + (step.Phase == PlaybackSound.Postflow ? 1 : 0);
                UpdateTraceModels(step);
                if (CurrentProcess != step.Phase)
                {
                    CurrentProcess = step.Phase;
                    SynchronizeProcessEffects();
                }
            }

            UnitPoint point = step.From + ((step.To - step.From) * fraction);
            if (activePath != null && activePath.TryGetPointAtDistance(activePath.ContourLength * fraction, out Point sampled))
            {
                point = new UnitPoint(sampled.X, sampled.Y);
            }

            UnitPoint cutPoint = point;
            double azimuth = step.AzimuthFrom + ((step.AzimuthTo - step.AzimuthFrom) * fraction);
            double tilt = step.TiltFrom + ((step.TiltTo - step.TiltFrom) * fraction);
            double height = step.FromDepth + ((step.ToDepth - step.FromDepth) * fraction);
            Torch1RotationAngle = tilt;
            TorchZAxisRotationAngle = azimuth;
            SetTorchPosition(point);
            SetTorchDepth(height);
            DrawProcessEffects(cutPoint, time);
            UpdateActiveTrace(step, fraction);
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
            activeMotionBlocks.Clear();
            activeMotionBlockCount = 0;
            activeTraceOperation = null;
            activePath = null;
            contourStep = null;
            contourTail = [];
            contourMeshesChanged = true;
            finishedContourCount = complete ? document.Motions.Length : 0;
            PlaybackLine = complete ? workspaceCommands.Count : 0;
            CurrentProcess = PlaybackSound.Silent;
            SynchronizeProcessEffects();
            Torch1RotationAngle = 0;
            TorchZAxisRotationAngle = 0;
            SetTorchPosition(HomePosition);
            SetTorchDepth(torchRig.CutHeight);
            RequestSceneFrame();
        }
    }
}
