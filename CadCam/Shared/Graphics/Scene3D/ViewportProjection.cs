using System;
using Vector3 = System.Numerics.Vector3;
using Avalonia;

namespace SteelsCAM.CadCam.Scene3D;

internal readonly record struct ViewportProjection
{
	private readonly Vector3 position;
	private readonly Vector3 forward;
	private readonly Vector3 right;
	private readonly Vector3 up;
	private readonly Point center;
	private readonly double unitsPerPixel;
	private readonly double nearPlane;
	private readonly double farPlane;
	private readonly bool perspective;

	internal ViewportProjection(Vector3 position, Vector3 direction, Vector3 up, Size viewport,
		double horizontalFieldOfView, double orthographicWidth, double near, double far)
	{
		this.position = position;
		forward = Vector3.Normalize(direction);
		right = Vector3.Normalize(Vector3.Cross(forward, up));
		this.up = Vector3.Cross(right, forward);
		center = new Point(viewport.Width / 2, viewport.Height / 2);
		perspective = orthographicWidth <= 0;
		unitsPerPixel = perspective
			? Math.Tan(horizontalFieldOfView * Math.PI / 360) / center.X
			: orthographicWidth / viewport.Width;
		nearPlane = Math.Max(near, 1e-6);
		farPlane = !perspective && double.IsPositiveInfinity(far) ? nearPlane * 100000 : far;
	}

	internal float NearPlane => (float)nearPlane;
	internal float FarPlane => (float)farPlane;
	internal bool Perspective => perspective;
	internal Vector3 DirectionToCamera(Vector3 point) => perspective ? position - point : -forward;

	internal Vector3 ViewPoint(Vector3 point)
	{
		var delta = point - position;
		return new Vector3(Vector3.Dot(delta, right), Vector3.Dot(delta, up), Vector3.Dot(delta, forward));
	}

	internal Point ProjectView(Vector3 point)
	{
		double scale = UnitsAtDepth(point.Z);
		return new Point(center.X + point.X / scale, center.Y - point.Y / scale);
	}

	internal (Vector3 Origin, Vector3 Direction) Ray(Point pixel)
	{
		if (!perspective)
			return (Unproject(pixel, nearPlane), forward);

		var point = Unproject(pixel, nearPlane);
		return (position, Vector3.Normalize(point - position));
	}

	internal bool IsValid => center.X > 0 && center.Y > 0 && unitsPerPixel > 0 && double.IsFinite(unitsPerPixel)
		&& float.IsFinite(right.LengthSquared());

	internal bool TryProject(Vector3 point, out Point screenPoint)
	{
		double depth = ViewDepth(point);
		screenPoint = Project(point, depth);
		return (!perspective || depth > 0) && double.IsFinite(screenPoint.X) && double.IsFinite(screenPoint.Y);
	}

	internal bool TryStroke(Vector3 start, Vector3 end, double thickness, double depthOffset, Span<Vector3> vertices)
	{
		double startDepth = ViewDepth(start);
		double endDepth = ViewDepth(end);
		if (startDepth < nearPlane && endDepth < nearPlane)
			return false;
		if (startDepth < nearPlane)
		{
			start = Vector3.Lerp(start, end, (float)((nearPlane - startDepth) / (endDepth - startDepth)));
			startDepth = nearPlane;
		}
		else if (endDepth < nearPlane)
		{
			end = Vector3.Lerp(end, start, (float)((nearPlane - endDepth) / (startDepth - endDepth)));
			endDepth = nearPlane;
		}

		Point a = Project(start, startDepth);
		Point b = Project(end, endDepth);
		Vector direction = b - a;
		double half = thickness / 2;
		double length = direction.Length;
		Vector normal;
		if (length == 0)
		{
			normal = new Vector(0, half);
			a -= new Vector(half, 0);
			b += new Vector(half, 0);
		}
		else
		{
			normal = new Vector(-direction.Y, direction.X) * (half / length);
		}

		startDepth = ApplyDepthOffset(startDepth, depthOffset);
		endDepth = ApplyDepthOffset(endDepth, depthOffset);
		vertices[0] = Unproject(a + normal, startDepth);
		vertices[1] = Unproject(a - normal, startDepth);
		vertices[2] = Unproject(b + normal, endDepth);
		vertices[3] = Unproject(b - normal, endDepth);
		return true;
	}

	private double ViewDepth(Vector3 point) => Vector3.Dot(point - position, forward);

	private Point Project(Vector3 point, double depth)
	{
		Vector3 delta = point - position;
		double scale = UnitsAtDepth(depth);
		return new Point(center.X + Vector3.Dot(delta, right) / scale, center.Y - Vector3.Dot(delta, up) / scale);
	}

	private Vector3 Unproject(Point point, double depth)
	{
		double scale = UnitsAtDepth(depth);
		return position + forward * (float)depth + right * (float)((point.X - center.X) * scale)
			+ up * (float)((center.Y - point.Y) * scale);
	}

	private double UnitsAtDepth(double depth) => perspective ? unitsPerPixel * depth : unitsPerPixel;

	// The offset is applied in clip space so paths retain their ordering against the sheet.
	private double ApplyDepthOffset(double depth, double offset)
	{
		if (!perspective)
			return depth - offset * (farPlane - nearPlane);

		double nearScale = double.IsPositiveInfinity(farPlane) ? nearPlane : nearPlane * farPlane / (farPlane - nearPlane);
		return depth * nearScale / (nearScale + offset);
	}
}
