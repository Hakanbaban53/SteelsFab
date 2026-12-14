using System;
using System.Collections.Generic;
using System.Numerics;
using Vector = Avalonia.Vector;
using Avalonia;

namespace SteelsCAM.CadCam.Scene3D;

internal readonly record struct ViewportCamera(Vector3 Position, Vector3 Look, Vector3 Up,
	double FieldOfView = 45, double OrthographicWidth = 0, double Near = 0.125, double Far = double.PositiveInfinity)
{
	internal Vector3 Target => Position + Look;

	internal ViewportProjection Projection(Size viewport) =>
		new(Position, Look, Up, viewport, FieldOfView, OrthographicWidth, Near, Far);

	internal ViewportCamera Zoom(double delta, Vector3 anchor)
	{
		float scale = (float)Math.Pow(2.5, Math.Clamp(delta, -0.5, 0.5));
		return this with
		{
			Position = anchor + (Position - anchor) * scale,
			Look = Look * scale,
			OrthographicWidth = OrthographicWidth * scale
		};
	}

	internal ViewportCamera ChangeFieldOfView(double delta)
	{
		if (OrthographicWidth > 0)
			return this;

		double fieldOfView = Math.Clamp(FieldOfView * (1 + delta / 2), 10, 140);
		var direction = Look * (float)(Math.Tan(FieldOfView * Math.PI / 360) / Math.Tan(fieldOfView * Math.PI / 360));
		return this with { Position = Target - direction, Look = direction, FieldOfView = fieldOfView };
	}

	internal ViewportCamera ZoomToArea(Rect area, Size viewport)
	{
		double scale = Math.Max(area.Width / viewport.Width, area.Height / viewport.Height);
		var (origin, ray) = Projection(viewport).Ray(area.Center);
		var forward = Vector3.Normalize(Look);
		var target = origin + ray * (Vector3.Dot(Target - origin, forward) / Vector3.Dot(ray, forward));
		if (OrthographicWidth > 0)
			return this with { Position = target - Look, OrthographicWidth = OrthographicWidth * scale };

		var direction = ray * (Look.Length() * (float)scale);
		return this with { Position = target - direction, Look = direction };
	}

	internal ViewportCamera Rotate(Vector delta, Vector3 anchor)
	{
		var right = Vector3.Normalize(Vector3.Cross(Look, Up));
		const float radiansPerPixel = -MathF.PI / 360;
		var rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, (float)delta.X * radiansPerPixel)
			* Quaternion.CreateFromAxisAngle(right, (float)delta.Y * radiansPerPixel);
		return this with
		{
			Position = anchor + Vector3.Transform(Position - anchor, rotation),
			Look = Vector3.Transform(Look, rotation),
			Up = Vector3.Transform(Up, rotation)
		};
	}

	internal ViewportCamera Pan(Vector delta, Size viewport, Vector3 anchor)
	{
		var forward = Vector3.Normalize(Look);
		var right = Vector3.Normalize(Vector3.Cross(forward, Up));
		var up = Vector3.Cross(right, forward);
		double width = OrthographicWidth > 0
			? OrthographicWidth
			: 2 * Math.Tan(FieldOfView * Math.PI / 360) * Math.Max(Near, Vector3.Dot(anchor - Position, forward));
		float scale = (float)(width / viewport.Width);
		return this with { Position = Position + ((float)-delta.X * right + (float)delta.Y * up) * scale };
	}

	internal ViewportCamera Fit(Vector3 center, double radius, Size viewport)
	{
		if (radius <= 0 || viewport.Width <= 0 || viewport.Height <= 0)
			return this;
		double aspect = viewport.Width / viewport.Height;
		if (OrthographicWidth > 0)
			return this with { Position = center - Look, OrthographicWidth = 2 * radius * Math.Max(1, aspect) };

		double angle = FieldOfView * Math.PI / 360 / Math.Max(1, aspect);
		var direction = Vector3.Normalize(Look) * (float)(radius / Math.Tan(angle));
		return this with { Position = center - direction, Look = direction };
	}

	internal ViewportCamera Face(Vector3 outward, Vector3 up)
	{
		var direction = -outward * Look.Length();
		return this with { Position = Target - direction, Look = direction, Up = up };
	}

	internal Vector3? Pick(Point point, Size viewport, IReadOnlyList<SceneMeshInstance> scene)
	{
		var (origin, direction) = Projection(viewport).Ray(point);
		float closest = float.PositiveInfinity;
		foreach (var instance in scene)
		{
			var mesh = instance.Mesh;
			if (!Matrix4x4.Invert(instance.Transform, out var inverse))
				continue;

			var localOrigin = Vector3.Transform(origin, inverse);
			var localDirection = Vector3.TransformNormal(direction, inverse);
			for (int i = 2; i < mesh.Triangles.Length; i += 3)
			{
				var a = mesh.Vertices[mesh.Triangles[i - 2]];
				var ab = mesh.Vertices[mesh.Triangles[i - 1]] - a;
				var ac = mesh.Vertices[mesh.Triangles[i]] - a;
				var p = Vector3.Cross(localDirection, ac);
				float det = Vector3.Dot(ab, p);
				if (MathF.Abs(det) < 1e-10f || (det > 0 ? instance.Front is null : instance.Back is null))
					continue;
				var offset = localOrigin - a;
				float u = Vector3.Dot(offset, p) / det;
				if (u < 0 || u > 1)
					continue;
				var q = Vector3.Cross(offset, ab);
				float v = Vector3.Dot(localDirection, q) / det;
				if (v < 0 || u + v > 1)
					continue;
				float distance = Vector3.Dot(ac, q) / det;
				if (distance > 0 && distance < closest)
					closest = distance;
			}
		}
		return float.IsFinite(closest) ? origin + closest * direction : null;
	}
}
