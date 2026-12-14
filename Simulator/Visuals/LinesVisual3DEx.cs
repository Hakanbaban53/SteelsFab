using System;
using System.Collections.Generic;
using System.Numerics;
using Avalonia.Media;
using SteelsCAM.CadCam.Scene3D;

namespace SteelsCAM.Simulator.Visuals;

internal sealed class LinesVisual3DEx
{
	private SceneMesh mesh;
	private SceneMaterial material;
	private Color color = Colors.Black;
	private ViewportProjection lastProjection;
	private IReadOnlyList<Vector3> lastPoints;
	private Vector3 lastOffset;

	internal Color Color
	{
		get => color;
		set
		{
			color = value;
			material = SceneMaterial.Emissive(value);
		}
	}

	internal double Thickness { get; init; } = 1;
	internal double DepthOffset { get; init; }
	internal IReadOnlyList<Vector3> Points { get; set; } = [];
	internal Vector3 Offset { get; set; }

	internal void AddMesh(ViewportProjection projection, List<SceneMeshInstance> scene)
	{
		UpdateGeometry(projection);
		if (mesh != null)
			scene.Add(new SceneMeshInstance(mesh, Matrix4x4.Identity, material, material, IncludeInFit: false));
	}

	private void UpdateGeometry(ViewportProjection projection)
	{
		if (projection == lastProjection && lastPoints == Points && Offset == lastOffset)
			return;

		lastProjection = projection;
		lastPoints = Points;
		lastOffset = Offset;

		if (!projection.IsValid || Points.Count < 2 || Thickness <= 0)
		{
			mesh = null;
			return;
		}

		var positions = new List<Vector3>(Points.Count * 2);
		Span<Vector3> vertices = stackalloc Vector3[4];
		for (int i = 1; i < Points.Count; i += 2)
		{
			var start = Points[i - 1] + Offset;
			var end = Points[i] + Offset;
			if (!projection.TryStroke(start, end, Thickness, DepthOffset, vertices))
				continue;

			foreach (var vertex in vertices)
				positions.Add(vertex);
		}

		var triangles = mesh?.Triangles;
		int triangleIndexCount = positions.Count / 4 * 6;
		if (triangles?.Length != triangleIndexCount)
		{
			triangles = new int[triangleIndexCount];
			int i = 0;
			for (int index = 0; index < positions.Count; index += 4)
			{
				triangles[i++] = index + 2;
				triangles[i++] = index + 1;
				triangles[i++] = index;
				triangles[i++] = index + 2;
				triangles[i++] = index + 3;
				triangles[i++] = index + 1;
			}
		}
		mesh = positions.Count > 0 ? new SceneMesh(positions.ToArray(), [], triangles) : null;
	}
}
