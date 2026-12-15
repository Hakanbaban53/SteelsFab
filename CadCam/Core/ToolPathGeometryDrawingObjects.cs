using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Media;
using SteelsCAM.CadCam.Directx2D;
using static SteelsCAM.CadCam.CanvasContour;

namespace SteelsCAM.CadCam;

public class ToolPathGeometryDrawingObjects
{
	[CompilerGenerated]
	private List<IDrawObject> list_0;

	[CompilerGenerated]
	private List<IDrawObject> list_1;

	[CompilerGenerated]
	private List<IDrawObject> list_2;

	[CompilerGenerated]
	private List<IDrawObject> list_3;

	[CompilerGenerated]
	private List<IDrawObject> list_4;

	[CompilerGenerated]
	private List<IDrawObject> list_5;

	public List<IDrawObject> ToolPathGeometry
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

	public List<IDrawObject> LeadInDrawObjects
	{
		[CompilerGenerated]
		get
		{
			return list_1;
		}
		[CompilerGenerated]
		set
		{
			list_1 = value;
		}
	}

	public List<IDrawObject> LeadOutDrawObjects
	{
		[CompilerGenerated]
		get
		{
			return list_2;
		}
		[CompilerGenerated]
		set
		{
			list_2 = value;
		}
	}

	public List<IDrawObject> PiercingHoleDrawObjects
	{
		[CompilerGenerated]
		get
		{
			return list_3;
		}
		[CompilerGenerated]
		set
		{
			list_3 = value;
		}
	}

	public List<IDrawObject> BevelPiercingHoleDrawObjects
	{
		[CompilerGenerated]
		get
		{
			return list_4;
		}
		[CompilerGenerated]
		set
		{
			list_4 = value;
		}
	}

	public List<IDrawObject> ZeroLeadInPiercingHoleDrawObjects
	{
		[CompilerGenerated]
		get
		{
			return list_5;
		}
		[CompilerGenerated]
		set
		{
			list_5 = value;
		}
	}

	public ToolPathGeometryDrawingObjects()
	{
		ToolPathGeometry = new List<IDrawObject>();
		LeadInDrawObjects = new List<IDrawObject>();
		LeadOutDrawObjects = new List<IDrawObject>();
		PiercingHoleDrawObjects = new List<IDrawObject>();
		BevelPiercingHoleDrawObjects = new List<IDrawObject>();
		ZeroLeadInPiercingHoleDrawObjects = new List<IDrawObject>();
	}

	internal DrawingGroup CreateDrawing(DisplayColors colors, float strokeWidth, double leadThickness, bool retainFigures = false)
	{
		float leadWidth = leadThickness > 0.0 ? (float)leadThickness * strokeWidth : strokeWidth;
		var drawing = new DrawingGroup();

		AddPiercingHoles(ZeroLeadInPiercingHoleDrawObjects, colors.ZeroPiercingHoleColor);
		AddPiercingHoles(PiercingHoleDrawObjects, colors.PiercingHoleColor);
		AddPiercingHoles(BevelPiercingHoleDrawObjects, colors.BevelPiercingHoleColor);
		AddStrokes(ToolPathGeometry, colors.ToolPathColor, strokeWidth);
		AddStrokes(LeadInDrawObjects, colors.LeadInColor, leadWidth);
		AddStrokes(LeadOutDrawObjects, colors.LeadOutColor, leadWidth);
		return drawing;

		void AddPiercingHoles(List<IDrawObject> objects, Color color)
		{
			if (objects.Count == 0)
				return;
			var fill = colors.GetBrush(color);
			foreach (var hole in objects.Cast<CircleTool>())
				AddGeometry(fill, null, DescribeCircle(hole.CircleParam).CreateGeometry(retainFigures));
		}

		void AddStrokes(List<IDrawObject> objects, Color color, float width)
		{
			if (objects.Count == 0)
				return;
			var paths = objects.Select(item => CreateToolPathGeometry(item, retainFigures)).ToArray();
			if (colors.GetStrokeCasing(color) is { } casing)
			{
				width = Math.Max(width, 2f * strokeWidth);
				var casingPen = new Pen(casing, width + 2f * strokeWidth);
				foreach (var path in paths)
					AddGeometry(null, casingPen, path);
			}
			var pen = new Pen(colors.GetBrush(color), width);
			foreach (var path in paths)
				AddGeometry(null, pen, path);
		}

		void AddGeometry(IBrush brush, IPen pen, Geometry geometry) =>
			drawing.Children.Add(new GeometryDrawing { Brush = brush, Pen = pen, Geometry = geometry });
	}

	private static Geometry CreateToolPathGeometry(IDrawObject item, bool retainFigures)
	{
		if (item is LineTool line)
			return new LineGeometry(ToContourPoint(line.LineParam.StartPoint), ToContourPoint(line.LineParam.EndPoint));
		return DescribeArc(((ArcTool)item).ArcParam).CreateGeometry(retainFigures);
	}
}
