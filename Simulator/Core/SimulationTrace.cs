using System;
using System.Collections.Generic;
using System.Numerics;
using Avalonia;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Scene3D;
using SteelsCAM.CadCam.ShapeHelpers;
using Vector = Avalonia.Vector;

namespace SteelsCAM.Simulator;

internal static class SimulationTrace
{
	internal static SceneMesh BuildPiercingMesh(UnitPoint center, Vector offset, double traceHeight,
		double unitsPerMillimeter, double kerf, double width)
	{
		var ring = CircleHelper.SampleCircle(center, .75 * kerf, 120);
		Array.Resize(ref ring, ring.Length + 1);
		ring[^1] = ring[0];
		// The marker overlaps the entry cut. Give its triangles a separate depth.
		return BuildMesh([ring], offset, traceHeight + .02 * unitsPerMillimeter, width);
	}

	internal static SceneMesh BuildMesh(IEnumerable<UnitPoint[]> paths, Vector offset, double height, double width, double fraction = 1)
	{
		var (positions, triangles) = BuildGeometry(paths, offset, width, fraction);
		var vertices = new Vector3[positions.Count];
		for (int i = 0; i < vertices.Length; i++)
			vertices[i] = new Vector3((float)positions[i].X, (float)positions[i].Y, (float)height);
		return new SceneMesh(vertices, [], triangles.ToArray());
	}

	internal static (List<Point> Positions, List<int> Triangles) BuildGeometry(
		IEnumerable<UnitPoint[]> paths, Vector offset, double width, double fraction)
	{
		var positions = new List<Point>();
		var triangles = new List<int>();
		Point previousEnd = default;
		int lastPair = -1;
		fraction = Math.Clamp(fraction, 0, 1);
		foreach (var path in paths)
		{
			if (path.Length < 2)
				continue;

			int firstPair = positions.Count;
			double limit = (path.Length - 1) * fraction;
			for (int segment = 0; segment < limit; segment++)
			{
				var start = Project(path[segment]);
				var end = Project(path[segment + 1]);
				Vector direction = end - start;
				if (direction.SquaredLength < 1e-16)
					continue;

				if (segment + 1 > limit)
					end = start + direction * (limit - segment);

				var normal = new Vector(-direction.Y, direction.X) * (width * 0.5 / direction.Length);
				int index = positions.Count;
				positions.Add(start + normal);
				positions.Add(start - normal);
				positions.Add(end + normal);
				positions.Add(end - normal);
				AddQuad(index, index + 1, index + 2, index + 3);
				Vector gap = previousEnd - start;
				if (lastPair >= 0 && gap.SquaredLength < 1e-12)
					AddQuad(lastPair, lastPair + 1, index, index + 1);

				lastPair = index + 2;
				previousEnd = end;
			}
			if (lastPair > firstPair + 2 && fraction == 1 && Project(path[0]) == previousEnd)
				AddQuad(lastPair, lastPair + 1, firstPair, firstPair + 1);
		}
		return (positions, triangles);

		Point Project(UnitPoint point) => new Point(point.X, point.Y) + offset;

		void AddQuad(int a, int b, int c, int d)
		{
			triangles.Add(a);
			triangles.Add(b);
			triangles.Add(c);
			triangles.Add(b);
			triangles.Add(d);
			triangles.Add(c);
		}
	}
}
