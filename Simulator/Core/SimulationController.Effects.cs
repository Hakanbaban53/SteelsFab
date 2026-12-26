using SteelsFab.CadCam.Shared.Core;
using System;
using Avalonia;
using SteelsFab.Simulator.Visuals;
using SceneColor = Avalonia.Media.Color;
using Vector3 = System.Numerics.Vector3;

namespace SteelsFab.Simulator.Core
{
    internal sealed partial class SimulationController
    {
        private readonly LinesVisual3DEx processSparks = new() { Color = SceneColor.FromRgb(255, 153, 45), Thickness = 1, IsDynamic = true };
        private readonly LinesVisual3DEx processCore = new() { Color = SceneColor.FromRgb(255, 243, 221), Thickness = 1.6 };
        private readonly LinesVisual3DEx cutExitCore = new() { Color = SceneColor.FromRgb(255, 205, 114), Thickness = 2.1, IsVisible = false };
        private readonly LinesVisual3DEx cutExitSparks = new() { Color = SceneColor.FromRgb(237, 111, 36), Thickness = 1.1, IsDynamic = true, IsVisible = false };
        private Vector3[] contactGlow = [];
        private Vector3 cutExitDirection;
        private long lastSparkFrame = -1;
        private Point? previousSparkPosition;

        private bool HasCuttingArc => CurrentProcess is PlaybackSound.Piercing or PlaybackSound.Settling or PlaybackSound.Cutting;
        private bool HasVisibleBeam => playbackState != PlaybackState.Ready && HasCuttingArc;
        private bool ShowSparks => playbackState == PlaybackState.Playing
            && (HasCuttingArc || CurrentProcess == PlaybackSound.Ignition);

        private void InitializeProcessEffects()
        {
            float size = (float)((simulationProfile.IsLaserMachine ? .8 : 1.5) * UnitScale);
            contactGlow = [new(-size, 0, 0), new(size, 0, 0), new(0, -size, 0), new(0, size, 0)];
        }

        private void SynchronizeProcessEffects()
        {
            processCore.Points = HasVisibleBeam ? contactGlow : emptyTrace;
            if (!HasVisibleBeam || !HasCutExit(CurrentProcess))
            {
                cutExitCore.IsVisible = cutExitSparks.IsVisible = false;
            }

            if (!ShowSparks)
            {
                processSparks.Points = emptyTrace;
                cutExitSparks.IsVisible = false;
                previousSparkPosition = null;
                lastSparkFrame = -1;
            }
        }

        private void DrawProcessEffects(UnitPoint cutPoint, TimeSpan time)
        {
            bool sparksOn = ShowSparks;
            if (!HasVisibleBeam && !sparksOn)
            {
                return;
            }

            Point contact = new Point(cutPoint.X, cutPoint.Y) + SheetOrigin;
            Vector3 surfaceContact = new((float)contact.X, (float)contact.Y, (float)(SheetTopZ + (.35 * UnitScale)));
            processCore.Offset = surfaceContact;
            processSparks.Offset = surfaceContact;
            UpdateCutExit(contact, sparksOn);

            long frame = time.Ticks / (33 * TimeSpan.TicksPerMillisecond);
            if (!sparksOn || frame == lastSparkFrame)
            {
                return;
            }

            lastSparkFrame = frame;

            bool laser = simulationProfile.IsLaserMachine;
            bool pierce = CurrentProcess == PlaybackSound.Piercing;
            bool ignition = CurrentProcess == PlaybackSound.Ignition;
            int count = ignition ? 3 : laser ? (pierce ? 7 : 3) : (pierce ? 14 : 6);
            double radius = (laser ? 4 : 8) * (pierce ? 1.6 : 1) * UnitScale;
            if (ignition)
            {
                radius *= .5;
            }

            Vector trail = previousSparkPosition.GetValueOrDefault(contact) - contact;
            if (trail.SquaredLength > 1e-12)
            {
                trail /= trail.Length;
            }

            previousSparkPosition = contact;

            Vector3[] sparks = new Vector3[count * 2];
            for (int i = 0; i < count; i++)
            {
                double angle = ((i * 2.399963) + (frame * .545)) % (2 * Math.PI);
                double length = radius * (.32 + (.68 * (((i * 17) + (frame * 11)) % 37) / 36));
                Vector velocity = new Vector(Math.Cos(angle) * length, Math.Sin(angle) * length) + (trail * (pierce ? 0 : length * .45));
                double velocityZ = length * (pierce ? .45 : .12);
                double distance = ((i * 13) + (frame * 3)) % 19 / 19d;
                Vector start = velocity * distance;
                Vector end = velocity * (distance + .25);
                sparks[i * 2] = new Vector3((float)start.X, (float)start.Y, (float)(velocityZ * distance));
                sparks[(i * 2) + 1] = new Vector3((float)end.X, (float)end.Y, (float)(velocityZ * (distance + .25)));
            }
            processSparks.Points = sparks;
            if (cutExitSparks.IsVisible)
            {
                cutExitSparks.Points = CreateCutExitSparks(frame, laser, trail);
            }
        }

        private static bool HasCutExit(PlaybackSound phase)
        {
            return phase is PlaybackSound.Settling or PlaybackSound.Cutting;
        }

        internal static Point? CutExitPoint(PlaybackSound phase, Point entry, Rect sheet, double thickness, Vector3 direction)
        {
            if (!HasCutExit(phase) || !double.IsFinite(thickness) || thickness <= 0 || !(direction.Z < -.0001f) || !sheet.Contains(entry))
            {
                return null;
            }

            Point exit = entry + (new Vector(direction.X, direction.Y) * (-thickness / direction.Z));
            return sheet.Contains(exit) ? exit : null;
        }

        private void UpdateCutExit(Point entry, bool sparksOn)
        {
            Vector3 direction = HasCutExit(CurrentProcess)
                ? SimulationTorch.CutDirection(TorchZAxisRotationAngle, Torch1RotationAngle) : default;
            Point? exit = CutExitPoint(CurrentProcess, entry, SheetTopBounds, otherThickness, direction);
            cutExitCore.IsVisible = HasVisibleBeam && exit.HasValue;
            bool showSparks = cutExitCore.IsVisible && sparksOn;
            if (showSparks && !cutExitSparks.IsVisible)
            {
                lastSparkFrame = -1;
            }

            cutExitSparks.IsVisible = showSparks;
            if (!cutExitCore.IsVisible)
            {
                return;
            }

            Vector3 contact = new((float)exit!.Value.X, (float)exit.Value.Y, (float)-SheetTopZ);
            cutExitCore.Offset = cutExitSparks.Offset = contact + (direction * (float)(.25 * UnitScale));
            if (direction != cutExitDirection)
            {
                cutExitDirection = direction;
                float length = (float)((simulationProfile.IsLaserMachine ? 1.8 : 3.6) * UnitScale);
                cutExitCore.Points = [Vector3.Zero, direction * length];
            }
        }

        private Vector3[] CreateCutExitSparks(long frame, bool laser, Vector trail)
        {
            int count = laser ? 4 : 7;
            float reach = (float)((laser ? 4 : 9) * UnitScale);
            float spread = reach * .32f;
            Vector3[] sparks = new Vector3[count * 2];
            for (int i = 0; i < count; i++)
            {
                double angle = (i * 2.399963) + (frame * .545);
                Vector3 velocity = (cutExitDirection * reach) + new Vector3(
                    (float)(Math.Cos(angle) + trail.X) * spread, (float)(Math.Sin(angle) + trail.Y) * spread, 0);
                float distance = .16f + (.64f * (((i * 13) + (frame * 3)) % 19) / 18);
                sparks[i * 2] = velocity * distance;
                sparks[(i * 2) + 1] = velocity * (distance + .18f);
            }
            return sparks;
        }
    }
}
