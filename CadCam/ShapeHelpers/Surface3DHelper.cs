using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Numerics;
using SteelsCAM.CadCam.Scene3D;
using TriangleNet.Geometry;
using TriangleNet.Meshing;
using TriangleNet.Topology;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class Surface3DHelper
{
	public class Surface3DHelperData
	{
		[CompilerGenerated]
		private Surface surface_0;

		[CompilerGenerated]
		private List<Surface> list_0;

		[CompilerGenerated]
		private double double_0;

		public Surface OuterSurface
		{
			[CompilerGenerated]
			get
			{
				return surface_0;
			}
			[CompilerGenerated]
			set
			{
				surface_0 = value;
			}
		}

		public List<Surface> InnerSurfaces
		{
			[CompilerGenerated]
			get
			{
				return list_0;
			}
			[CompilerGenerated]
			set
			{
				list_0 = value;
			}
		}

		public double ZValue
		{
			[CompilerGenerated]
			get
			{
				return double_0;
			}
			[CompilerGenerated]
			set
			{
				double_0 = value;
			}
		}

		public Surface3DHelperData()
		{
			InnerSurfaces = new List<Surface>();
			OuterSurface = new Surface();
			ZValue = 0.0;
		}

		public Surface3DHelperData(List<System.Windows.Point> list_1, List<List<System.Windows.Point>> list_2, double double_1)
		{
			Action<List<System.Windows.Point>> action = null;
			InnerSurfaces = new List<Surface>();
			OuterSurface = new Surface();
			OuterSurface.SetPoints(list_1);
			action = (List<System.Windows.Point> list_3) =>
			{
				InnerSurfaces.Add(Surface.Create(list_3));
			};
			list_2.ForEach(action);
			ZValue = double_1;
		}

		[CompilerGenerated]
		private void method_0(List<System.Windows.Point> list_1)
		{
			InnerSurfaces.Add(Surface.Create(list_1));
		}
	}

	public class Surface
	{
		[CompilerGenerated]
		private List<System.Windows.Point> list_0;

		public List<System.Windows.Point> Points
		{
			[CompilerGenerated]
			get
			{
				return list_0;
			}
			[CompilerGenerated]
			set
			{
				list_0 = value;
			}
		}

		public Surface()
		{
			Points = new List<System.Windows.Point>();
		}

		public Surface(List<System.Windows.Point> list_1)
		{
			Points = list_1;
		}

		public void SetPoints(List<System.Windows.Point> list_1)
		{
			Points = list_1;
		}

		public static Surface Create(List<System.Windows.Point> list_1)
		{
			return new Surface(list_1);
		}
	}

	internal SceneMesh CreateSurface(Surface3DHelperData surface3DHelperData_0)
	{
		try
		{
			List<System.Windows.Point> points = surface3DHelperData_0.OuterSurface.Points;
			int boundary = 0;
			TriangleNet.Geometry.Polygon polygon = new TriangleNet.Geometry.Polygon(points.Count);
			foreach (System.Windows.Point item in points)
			{
				polygon.Add(new Vertex(item.X, item.Y));
			}
			for (int i = 0; i < points.Count - 1; i++)
			{
				polygon.Segments.Add(new TriangleNet.Geometry.Segment(polygon.Points[i], polygon.Points[i + 1], boundary));
			}
			polygon.Segments.Add(new TriangleNet.Geometry.Segment(polygon.Points[points.Count - 1], polygon.Points[0], boundary));
			method_0(polygon, surface3DHelperData_0);
			GenericMesher genericMesher = new GenericMesher();
			IMesh mesh = genericMesher.Triangulate(polygon);
			List<Vector3> positions = new(mesh.Vertices.Count);
			foreach (Vertex vertex in mesh.Vertices)
			{
				positions.Add(new Vector3((float)vertex.X, (float)vertex.Y, (float)surface3DHelperData_0.ZValue));
			}
			List<int> indices = new(mesh.Triangles.Count * 3);
			foreach (TriangleNet.Topology.Triangle triangle in mesh.Triangles)
			{
				indices.Add(triangle.GetVertexID(0));
				indices.Add(triangle.GetVertexID(1));
				indices.Add(triangle.GetVertexID(2));
			}
			return new SceneMesh(positions.ToArray(), [], indices.ToArray());
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return null;
		}
	}

	private void method_0(TriangleNet.Geometry.Polygon polygon_0, Surface3DHelperData surface3DHelperData_0)
	{
		int num = surface3DHelperData_0.OuterSurface.Points.Count;
		int num2 = 1;
		foreach (Surface innerSurface in surface3DHelperData_0.InnerSurfaces)
		{
			List<System.Windows.Point> points = innerSurface.Points;
			if (points.Count != 0)
			{
				method_1(polygon_0, num, points, num2);
				num += points.Count;
				num2++;
				continue;
			}
			break;
		}
	}

	private void method_1(TriangleNet.Geometry.Polygon polygon_0, int int_0, List<System.Windows.Point> list_0, int int_1)
	{
		foreach (System.Windows.Point item in list_0)
		{
			polygon_0.Add(new Vertex(item.X, item.Y));
		}
		int num = int_0 + list_0.Count - 1;
		for (int i = int_0; i < num; i++)
		{
			polygon_0.Segments.Add(new TriangleNet.Geometry.Segment(polygon_0.Points[i], polygon_0.Points[i + 1], int_1));
		}
		polygon_0.Segments.Add(new TriangleNet.Geometry.Segment(polygon_0.Points[num], polygon_0.Points[int_0], int_1));
		System.Windows.Point anyPointInside = GeometryHelper.GetAnyPointInside(list_0.ToList());
		polygon_0.Holes.Add(new TriangleNet.Geometry.Point(anyPointInside.X, anyPointInside.Y));
	}

}
