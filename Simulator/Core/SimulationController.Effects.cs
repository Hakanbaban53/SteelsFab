using System;
using Avalonia;
using SteelsCAM.CadCam;
using SteelsCAM.Simulator.Visuals;
using SceneColor = Avalonia.Media.Color;
using Vector3 = System.Numerics.Vector3;

namespace SteelsCAM.Simulator;

public partial class SimulationController
{
	private readonly LinesVisual3DEx processSparks = new() { Color = SceneColor.FromRgb(255, 153, 45), Thickness = 1, DepthOffset = .002, IsDynamic = true };
	private readonly LinesVisual3DEx processCore = new() { Color = SceneColor.FromRgb(255, 243, 221), Thickness = 1.6, DepthOffset = .002 };
	private Vector3[] contactGlow;
	private double torchBeamLength;
	private long lastSparkFrame = -1;
	private Point? previousSparkPosition;

	private bool HasCuttingArc => CurrentProcess is PlaybackSound.Piercing or PlaybackSound.Settling or PlaybackSound.Cutting;
	private bool HasVisibleBeam => playbackState != PlaybackState.Ready && HasCuttingArc;
	private bool ShowSparks => playbackState == PlaybackState.Playing
		&& (HasCuttingArc || CurrentProcess == PlaybackSound.Ignition);

	private void InitializeProcessEffects(double beamLength)
	{
		torchBeamLength = beamLength;
		float size = (float)((configuration_0.IsLaserMachine ? .8 : 1.5) * UnitScale);
		contactGlow = [new(-size, 0, 0), new(size, 0, 0), new(0, -size, 0), new(0, size, 0)];
	}

	private void SynchronizeProcessEffects()
	{
		processCore.Points = HasVisibleBeam ? contactGlow : emptyTrace;
		if (!ShowSparks)
		{
			processSparks.Points = emptyTrace;
			previousSparkPosition = null;
			lastSparkFrame = -1;
		}
	}

	private void DrawProcessEffects(UnitPoint cutPoint, TimeSpan time)
	{
		bool sparksOn = ShowSparks;
		if (!HasVisibleBeam && !sparksOn)
			return;

		var contact = new Point(cutPoint.X, cutPoint.Y) + SheetOrigin;
		var surfaceContact = new Vector3((float)contact.X, (float)contact.Y, (float)(SheetTopZ + .35 * UnitScale));
		processCore.Offset = surfaceContact;
		processSparks.Offset = surfaceContact;

		long frame = time.Ticks / (33 * TimeSpan.TicksPerMillisecond);
		if (!sparksOn || frame == lastSparkFrame)
			return;
		lastSparkFrame = frame;

		bool laser = configuration_0.IsLaserMachine;
		bool pierce = CurrentProcess == PlaybackSound.Piercing;
		bool ignition = CurrentProcess == PlaybackSound.Ignition;
		int count = ignition ? 3 : laser ? (pierce ? 7 : 3) : (pierce ? 14 : 6);
		double radius = (laser ? 4 : 8) * (pierce ? 1.6 : 1) * UnitScale;
		if (ignition)
			radius *= .5;

		Vector trail = previousSparkPosition.GetValueOrDefault(contact) - contact;
		if (trail.SquaredLength > 1e-12)
			trail /= trail.Length;
		previousSparkPosition = contact;

		var sparks = new Vector3[count * 2];
		for (int i = 0; i < count; i++)
		{
			double angle = (i * 2.399963 + frame * .545) % (2 * Math.PI);
			double length = radius * (.32 + .68 * ((i * 17 + frame * 11) % 37) / 36);
			var velocity = new Vector(Math.Cos(angle) * length, Math.Sin(angle) * length) + trail * (pierce ? 0 : length * .45);
			double velocityZ = length * (pierce ? .45 : .12);
			double distance = (i * 13 + frame * 3) % 19 / 19d;
			var start = velocity * distance;
			var end = velocity * (distance + .25);
			sparks[i * 2] = new Vector3((float)start.X, (float)start.Y, (float)(velocityZ * distance));
			sparks[i * 2 + 1] = new Vector3((float)end.X, (float)end.Y, (float)(velocityZ * (distance + .25)));
		}
		processSparks.Points = sparks;
	}
}
