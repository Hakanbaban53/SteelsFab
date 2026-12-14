using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public sealed class PartPreviewAxes : ModelVisual3D
{
	private readonly GeometryModel3D cube = new() { Geometry = Cube() };
	private readonly GeometryModel3D xAxis = Axis(Color.FromRgb(219, 102, 120));
	private readonly GeometryModel3D yAxis = Axis(Color.FromRgb(70, 164, 121));
	private readonly GeometryModel3D zAxis = Axis(Color.FromRgb(89, 150, 220));

	public PartPreviewAxes()
	{
		Content = new Model3DGroup { Children = { cube, xAxis, yAxis, zAxis } };
	}

	internal void Update(Point3D origin, Point3D x, Point3D y, Point3D z, double diameter, Brush center)
	{
		cube.Material = new EmissiveMaterial(center);
		cube.BackMaterial = cube.Material;
		var scale = diameter * 1.6;
		cube.Transform = new Transform3DGroup
		{
			Children = { new ScaleTransform3D(scale, scale, scale), new TranslateTransform3D(origin.X, origin.Y, origin.Z) }
		};
		xAxis.Geometry = Arrow(origin, x, diameter);
		yAxis.Geometry = Arrow(origin, y, diameter);
		zAxis.Geometry = Arrow(origin, z, diameter);
	}

	private static GeometryModel3D Axis(Color color)
	{
		var material = new DiffuseMaterial(new SolidColorBrush(color));
		return new GeometryModel3D { Material = material, BackMaterial = material };
	}

	private static MeshGeometry3D Cube()
	{
		var mesh = new MeshGeometry3D();
		for (int i = 0; i < 8; i++)
			mesh.Positions.Add(new Point3D((i & 1) == 0 ? -0.5 : 0.5, (i & 2) == 0 ? -0.5 : 0.5, (i & 4) == 0 ? -0.5 : 0.5));
		mesh.TriangleIndices = new Int32Collection([0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6,
			0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5]);
		mesh.Freeze();
		return mesh;
	}

	private static MeshGeometry3D Arrow(Point3D origin, Point3D tip, double diameter)
	{
		var mesh = new MeshGeometry3D();
		var direction = tip - origin;
		if (direction.LengthSquared <= 0 || diameter <= 0)
			return mesh;

		double length = direction.Length;
		direction /= length;
		var other = Math.Abs(direction.Z) > 0.9 ? new Vector3D(0, 1, 0) : new Vector3D(0, 0, 1);
		var right = Vector3D.CrossProduct(other, direction);
		right.Normalize();
		var up = Vector3D.CrossProduct(direction, right);
		var shoulder = tip - direction * Math.Min(diameter * 3, length);
		const int segments = 36;
		for (int i = 0; i < segments; i++)
		{
			double angle = Math.Tau * i / segments;
			var radial = (Math.Cos(angle) * right + Math.Sin(angle) * up) * (diameter / 2);
			var nextAngle = Math.Tau * (i + 1) / segments;
			var next = (Math.Cos(nextAngle) * right + Math.Sin(nextAngle) * up) * (diameter / 2);
			Triangle(origin + radial, origin + next, shoulder + radial);
			Triangle(shoulder + radial, origin + next, shoulder + next);
			Triangle(shoulder + 2 * radial, shoulder + 2 * next, tip);
			Triangle(shoulder + radial, shoulder + next, shoulder + 2 * radial);
			Triangle(shoulder + 2 * radial, shoulder + next, shoulder + 2 * next);
		}
		mesh.Freeze();
		return mesh;

		void Triangle(Point3D a, Point3D b, Point3D c)
		{
			int index = mesh.Positions.Count;
			mesh.Positions.Add(a);
			mesh.Positions.Add(b);
			mesh.Positions.Add(c);
			mesh.TriangleIndices.Add(index);
			mesh.TriangleIndices.Add(index + 1);
			mesh.TriangleIndices.Add(index + 2);
		}
	}
}
