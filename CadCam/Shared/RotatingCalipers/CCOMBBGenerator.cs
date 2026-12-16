using System;
using System.Collections.Generic;
using System.Linq;
using NetTopologySuite;
using NetTopologySuite.Geometries;

namespace SteelsCAM.CadCam.RotatingCalipers;

public partial class CCOMBBGenerator
{
	public static OBBData CreateOrientedBoundingBox(List<UnitPoint> list_0)
	{
		try
		{
			return smethod_0(list_0);
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static OBBData smethod_0(List<UnitPoint> list_0)
	{
		OBBData oBBData = new OBBData();
		var coordinates = list_0.Select(point => new Coordinate(point.XWhole, point.YWhole)).ToArray();
		var hull = NtsGeometryServices.Instance.CreateGeometryFactory().CreateMultiPointFromCoords(coordinates).ConvexHull();
		Coordinate[] vertices = hull.Coordinates;
		if (hull is Polygon)
		{
			Array.Resize(ref vertices, vertices.Length - 1);
			Array.Reverse(vertices);
		}
		// CCOMBB walks the hull counterclockwise. Begin at the upper right extremum.
		int start = 0;
		for (int i = 1; i < vertices.Length; i++)
		{
			if (vertices[i].X > vertices[start].X || (vertices[i].X == vertices[start].X && vertices[i].Y > vertices[start].Y))
			{
				start = i;
			}
		}
		var hullPoints = vertices.Skip(start).Concat(vertices.Take(start))
			.Select(point => new UnitPoint(point.X, point.Y)).ToList();
		oBBData.OBB = new CCOMBB().CalcOmbb(hullPoints);
		oBBData.ConvexHULL = null;
		return oBBData;
	}

}
