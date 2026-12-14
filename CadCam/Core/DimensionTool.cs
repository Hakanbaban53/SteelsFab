using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract(SkipConstructor = true)]
// The original CCA dimension type is still supported alongside DimensionToolV7.
public class DimensionTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class2460
	{
		public ICanvas icanvas_0;

		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2461
	{
		public int int_0;

		public ICanvas icanvas_0;

		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return (int_0 = idrawObject_0.IsHitPoint(icanvas_0, unitPoint_0)) != -1;
		}
	}

	private static int blockID = -1;

	[ProtoMember(1)]
	public UnitPoint Point1 { get; set; }

	[ProtoMember(2)]
	public UnitPoint Point2 { get; set; }

	[ProtoMember(3)]
	public UnitPoint PointOfDirection { get; set; }

	public DimensionParameter DimensionParam => (DimensionParameter)ShapeParam;

	public override bool IsCloseShape => false;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Dimension;

	public override int MaxDrawingPoints
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public void UpdateDimensionParameter(DimensionParameter dimensionParameter_0)
	{
		DimensionParam.AssociatedIDrawObjects = dimensionParameter_0.AssociatedIDrawObjects;
		DimensionParam.DimensionLocationPoint = dimensionParameter_0.DimensionLocationPoint;
		DimensionParam.DimensionObjects = dimensionParameter_0.DimensionObjects;
		DimensionParam.DimensionReferencePoint1 = dimensionParameter_0.DimensionReferencePoint1;
		DimensionParam.DimensionReferencePoint2 = dimensionParameter_0.DimensionReferencePoint2;
		DimensionParam.DimensionText = dimensionParameter_0.DimensionText;
		DimensionParam.DimensionType = dimensionParameter_0.DimensionType;
		DimensionParam.IsGenerated = dimensionParameter_0.IsGenerated;
		DimensionParam.Object1 = dimensionParameter_0.Object1;
		DimensionParam.Object2 = dimensionParameter_0.Object2;
		DimensionParam.Points = dimensionParameter_0.Points;
	}

	private DimensionTool(DimensionParameter dimensionParameter_0)
	{
		switch (dimensionParameter_0.DimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
		case CommonEnums.DimensionType.Vertical:
		case CommonEnums.DimensionType.Align:
			ShapeParam = new DimensionParameter(dimensionParameter_0)
			{
				AssociatedIDrawObjects = dimensionParameter_0.AssociatedIDrawObjects
			};
			break;
		case CommonEnums.DimensionType.Angular:
			ShapeParam = new DimensionParameter(dimensionParameter_0.Object1, dimensionParameter_0.Object2, dimensionParameter_0.DimensionLocationPoint, dimensionParameter_0.DimensionType, dimensionParameter_0.DimensionObjects, dimensionParameter_0.DimensionText)
			{
				AssociatedIDrawObjects = dimensionParameter_0.AssociatedIDrawObjects,
				ArcCenterPoint = dimensionParameter_0.ArcCenterPoint,
				ReferencedLine1 = dimensionParameter_0.ReferencedLine1,
				ReferencedLine2 = dimensionParameter_0.ReferencedLine2
			};
			break;
		case CommonEnums.DimensionType.Diameter:
			ShapeParam = new DimensionParameter(dimensionParameter_0.Object1, dimensionParameter_0.DimensionLocationPoint, dimensionParameter_0.DimensionType, dimensionParameter_0.DimensionObjects, dimensionParameter_0.DimensionText)
			{
				AssociatedIDrawObjects = dimensionParameter_0.AssociatedIDrawObjects
			};
			break;
		case CommonEnums.DimensionType.Diagonal:
			break;
		}
	}

	public static DimensionTool GetDimesion(DimensionParameter dimensionParameter_0)
	{
		return new DimensionTool(dimensionParameter_0);
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	protected override IDrawObject CloneMembers()
	{
		return new DimensionTool(DimensionParam);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		throw new NotImplementedException();
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		if (DimensionParam.DimensionObjects == null)
		{
			return;
		}
		foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
		{
			dimensionObject.DrawShape(CommonEnums.eDrawingColorType.DimensionColor, canvas);
		}
	}

	private void method_0(TextParameter textParameter_0, ICanvas icanvas_0)
	{
		textParameter_0.lstShapePolyLines.Clear();
		// An unattached visual provides the system DPI used by the legacy text constructor.
		double pixelsPerDip = (float)VisualTreeHelper.GetDpi(new DrawingVisual()).PixelsPerDip;
		Typeface typeface = new Typeface(textParameter_0.TextFont.FontFamily.Name);
		FormattedText formattedText = new FormattedText(textParameter_0.Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, 1.0, System.Windows.Media.Brushes.Yellow, pixelsPerDip);
		double emSize = textParameter_0.FontSize / formattedText.Extent;
		FormattedText formattedText2 = new FormattedText(textParameter_0.Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, emSize, System.Windows.Media.Brushes.Yellow, pixelsPerDip);
		UnitPoint unitPoint = new UnitPoint(icanvas_0.CoOrdinateSys.ToScreenPoint(textParameter_0.FirstPoint));
		Geometry geometry = formattedText2.BuildGeometry(new System.Windows.Point(unitPoint.X, unitPoint.Y));
		PathGeometry flattenedPathGeometry = geometry.GetOutlinedPathGeometry().GetFlattenedPathGeometry();
		Rect bounds = flattenedPathGeometry.Bounds;
		textParameter_0.SecondPoint = new UnitPoint(icanvas_0.CoOrdinateSys.ToUnit(new SteelsCAM.DrawingGeometry.PointF(bounds.Right, bounds.Top)));
		textParameter_0.ThirdPoint = new UnitPoint(icanvas_0.CoOrdinateSys.ToUnit(new SteelsCAM.DrawingGeometry.PointF(bounds.Right, bounds.Bottom)));
		textParameter_0.FourthPoint = new UnitPoint(icanvas_0.CoOrdinateSys.ToUnit(new SteelsCAM.DrawingGeometry.PointF(bounds.Left, bounds.Bottom)));
		UnitPoint item = UnitPoint.Empty;
		foreach (PathFigure figure in flattenedPathGeometry.Figures)
		{
			PathSegmentCollection segments = figure.Segments;
			if (item.IsEmpty)
			{
				item = icanvas_0.CoOrdinateSys.ToUnit(new SteelsCAM.DrawingGeometry.PointF(figure.StartPoint.X, figure.StartPoint.Y));
			}
			foreach (PathSegment item3 in segments)
			{
				if (item3 is PolyLineSegment)
				{
					PointCollection points = ((PolyLineSegment)item3).Points;
					List<UnitPoint> list = new List<UnitPoint>();
					list.Add(item);
					for (int i = 0; i < points.Count; i++)
					{
						UnitPoint item2 = icanvas_0.CoOrdinateSys.ToUnit(new SteelsCAM.DrawingGeometry.PointF(points[i].X, points[i].Y));
						list.Add(item2);
					}
					IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list.ToArray()));
					if (textParameter_0.Angle > 0.0)
					{
						drawObject.RotateShape(Angle, drawObject.GetCenterPoint());
					}
					drawObject.ShowNodePoint = false;
					drawObject.IsSelected = false;
					textParameter_0.lstShapePolyLines.Add(drawObject);
					foreach (IDrawObject lstShapePolyLine in textParameter_0.lstShapePolyLines)
					{
						lstShapePolyLine.Draw(icanvas_0);
					}
					item = list[list.Count - 1];
				}
				else
				{
					Common.ShowMessage(string.Concat("Segment: ", item3, " is not implemented please contact Software Vender"));
				}
			}
			item = UnitPoint.Empty;
		}
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
		{
			dimensionObject.QuickDrawShape(canvas);
		}
	}

	public override string GetInfoAsString()
	{
		return $"{DimensionParam.DimensionType}: First Point:{DimensionParam.DimensionReferencePoint1} Second Point: {DimensionParam.DimensionReferencePoint2} Dimension Value: {DimensionParam.DimensionText}";
	}

	public override SteelsCAM.DrawingGeometry.RectangleF GetRectangle()
	{
		return RectangleHelper.GetFullBoundingRectangle(DimensionParam.DimensionObjects);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_5(DimensionParam.DimensionObjects);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		return DimensionParam.DimensionObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(canvas, point));
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		int int_0 = -1;
		DimensionParam.DimensionObjects.Any((IDrawObject idrawObject_0) => (int_0 = idrawObject_0.IsHitPoint(canvas, pointToCheck)) != -1);
		return int_0;
	}

	public override UnitPoint GetCenterPoint()
	{
		return UnitPoint.Empty;
	}

	public DXFLibrary.Block GetDXFBlock()
	{
		DXFLibrary.Block block = new DXFLibrary.Block();
		block.SetHandle(blockID.ToString());
		block.AddData(100, "AcDbEntity");
		block.SetLayer("Dimensions");
		block.AddData(100, "AcDbBlockBegin");
		block.SetName("*D" + blockID);
		block.AddData(70, (short)65);
		block.AddData(10, 0.0);
		block.AddData(20, 0.0);
		foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
		{
			if (dimensionObject is TextTool)
			{
				TextTool textTool = (TextTool)dimensionObject;
				block.method_0(textTool.GetDimensionDXFEntity());
			}
			else
			{
				block.method_0(dimensionObject.GetDXFEntity());
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ENDBLK\n");
		stringBuilder.Append("5\n");
		stringBuilder.Append(blockID.ToString());
		stringBuilder.Append("\n100\n");
		stringBuilder.Append("AcDbEntity\n");
		stringBuilder.Append("8\n");
		stringBuilder.Append("0\n");
		stringBuilder.Append("100\n");
		stringBuilder.Append("AcDbBlockEnd");
		block.data_1 = new DXFLibrary.Data(0, stringBuilder.ToString());
		return block;
	}

	public override Entity GetDXFEntity()
	{
		blockID++;
		System.Drawing.PointF pointF_ = new System.Drawing.PointF((float)DimensionParam.DimensionReferencePoint1.XWhole, (float)DimensionParam.DimensionReferencePoint1.YWhole);
		System.Drawing.PointF pointF_2 = new System.Drawing.PointF((float)DimensionParam.DimensionReferencePoint2.XWhole, (float)DimensionParam.DimensionReferencePoint2.YWhole);
		System.Drawing.PointF pointF_3 = new System.Drawing.PointF((float)DimensionParam.DimensionLocationPoint.XWhole, (float)DimensionParam.DimensionLocationPoint.YWhole);
		System.Drawing.PointF pointF_4 = new System.Drawing.PointF(0f, 0f);
		string string_ = "*D" + blockID;
		DXFLibrary.Dimension dimension = new DXFLibrary.Dimension("Dimensions", string_, pointF_, pointF_2, pointF_3, pointF_4, DimensionParam.DimensionType, OperationMode.ToColorCode(), DimensionParam.DimensionText, bool_1: false);
		if (DimensionParam.DimensionType == CommonEnums.DimensionType.Angular)
		{
			if (DimensionParam.Object1 is LineTool && DimensionParam.Object2 is LineTool)
			{
				LineTool @object = DimensionParam.Object1 as LineTool;
				LineTool object2 = DimensionParam.Object2 as LineTool;
				dimension.Object1 = @object;
				dimension.Object2 = object2;
				dimension.ArcDefinitionPoint = new SteelsCAM.DrawingGeometry.PointF(DimensionParam.ArcCenterPoint.XWhole, DimensionParam.ArcCenterPoint.YWhole);
				dimension.SetData(DimensionParam.DimensionType);
			}
		}
		else if (DimensionParam.DimensionType == CommonEnums.DimensionType.Diameter)
		{
			if (DimensionParam.DimensionObjects == null || DimensionParam.DimensionObjects.Count < 5)
			{
				return null;
			}
			LineTool lineTool = null;
			if (DimensionParam.DimensionObjects[0] is LineTool)
			{
				lineTool = (LineTool)DimensionParam.DimensionObjects[0];
			}
			else
			{
				if (!(DimensionParam.DimensionObjects[1] is LineTool))
				{
					return null;
				}
				lineTool = (LineTool)DimensionParam.DimensionObjects[1];
			}
			UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
			double num = 0.0;
			if (DimensionParam.Object1 is CircleTool)
			{
				CircleTool circleTool = (CircleTool)DimensionParam.Object1;
				unitPoint = circleTool.CircleParam.CenterPoint;
				num = circleTool.CircleParam.Radius;
			}
			else if (DimensionParam.Object1 is ArcTool)
			{
				ArcTool arcTool = (ArcTool)DimensionParam.Object1;
				unitPoint = arcTool.ArcParam.CenterPoint;
				num = arcTool.ArcParam.Radius;
			}
			else
			{
				if (!(DimensionParam.Object1 is CurveTool))
				{
					return null;
				}
				CurveTool curveTool = (CurveTool)DimensionParam.Object1;
				unitPoint = curveTool.CurveParam.CenterPoint;
				num = curveTool.CurveParam.Radius;
			}
			UnitPoint unitPoint2 = CircleHelper.PointOnCircleAtAngle(unitPoint, 0.0 - num, lineTool.LineParam.Angle);
			dimension.CircumferencePoint = new SteelsCAM.DrawingGeometry.PointF(lineTool.LineParam.EndPoint.XWhole, lineTool.LineParam.EndPoint.YWhole);
			dimension.OppositeCircumferencePoint = new SteelsCAM.DrawingGeometry.PointF(unitPoint2.XWhole, unitPoint2.YWhole);
			dimension.SetData(DimensionParam.DimensionType);
		}
		return dimension;
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		return new UnitPoint[0];
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		return GetPolylinePoints(isAllPoints: false);
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		return UnitPoint.Null;
	}

	public override UnitPoint Minimum()
	{
		return UnitPoint.Null;
	}

	public override UnitPoint Maximum()
	{
		return UnitPoint.Null;
	}

	public override EntityObject GetNetDXFEntity()
	{
		return null;
	}

	public EntityObject GetNetDxfDimension(string string_0)
	{
		netDxf.Blocks.Block block = DxfExportCompatibility.CreateDimensionBlock(string_0);
		foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
		{
			if (dimensionObject is TextTool)
			{
				TextTool textTool = (TextTool)dimensionObject;
				block.Entities.Add(textTool.GetNetDimensionDXFEntity());
			}
			else
			{
				block.Entities.Add(dimensionObject.GetNetDXFEntity());
			}
		}
		switch (DimensionParam.DimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
		case CommonEnums.DimensionType.Vertical:
		{
			LinearDimension linearDimension = new LinearDimension();
			linearDimension.FirstReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint1.XWhole, DimensionParam.DimensionReferencePoint1.YWhole);
			linearDimension.SecondReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint2.XWhole, DimensionParam.DimensionReferencePoint2.YWhole);
			linearDimension.SetDxfDefinitionPoint(new Vector3(DimensionParam.DimensionLocationPoint.XWhole, DimensionParam.DimensionLocationPoint.YWhole, 0.0));
			linearDimension.Rotation = ((DimensionParam.DimensionType == CommonEnums.DimensionType.Vertical) ? 90 : 0);
			linearDimension.Block = block;
			return linearDimension;
		}
		case CommonEnums.DimensionType.Align:
		{
			AlignedDimension alignedDimension = new AlignedDimension();
			alignedDimension.FirstReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint1.XWhole, DimensionParam.DimensionReferencePoint1.YWhole);
			alignedDimension.SecondReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint2.XWhole, DimensionParam.DimensionReferencePoint2.YWhole);
			alignedDimension.SetDxfDefinitionPoint(new Vector3(DimensionParam.DimensionLocationPoint.XWhole, DimensionParam.DimensionLocationPoint.YWhole, 0.0));
			alignedDimension.Block = block;
			return alignedDimension;
		}
		case CommonEnums.DimensionType.Angular:
			if (DimensionParam.Object1 is LineTool && DimensionParam.Object2 is LineTool)
			{
				LineTool lineTool2 = DimensionParam.Object1 as LineTool;
				LineTool lineTool3 = DimensionParam.Object2 as LineTool;
				Angular2LineDimension angular2LineDimension = new Angular2LineDimension(new netDxf.Entities.Line(new Vector2(lineTool2.LineParam.StartPoint.XWhole, lineTool2.LineParam.StartPoint.YWhole), new Vector2(lineTool2.LineParam.EndPoint.XWhole, lineTool2.LineParam.EndPoint.YWhole)), new netDxf.Entities.Line(new Vector2(lineTool3.LineParam.StartPoint.XWhole, lineTool3.LineParam.StartPoint.YWhole), new Vector2(lineTool3.LineParam.EndPoint.XWhole, lineTool3.LineParam.EndPoint.YWhole)), 1.0);
				angular2LineDimension.SetDxfArcDefinitionPoint(new Vector3(DimensionParam.ArcCenterPoint.XWhole, DimensionParam.ArcCenterPoint.YWhole, 0.0));
				angular2LineDimension.SetDxfDefinitionPoint(new Vector3(lineTool3.LineParam.EndPoint.XWhole, lineTool3.LineParam.EndPoint.YWhole, 0.0));
				angular2LineDimension.Block = block;
				return angular2LineDimension;
			}
			goto default;
		default:
			return null;
		case CommonEnums.DimensionType.Diameter:
			if (DimensionParam.DimensionObjects != null && DimensionParam.DimensionObjects.Count >= 5)
			{
				LineTool lineTool = null;
				if (DimensionParam.DimensionObjects[0] is LineTool)
				{
					lineTool = (LineTool)DimensionParam.DimensionObjects[0];
				}
				else
				{
					if (!(DimensionParam.DimensionObjects[1] is LineTool))
					{
						return null;
					}
					lineTool = (LineTool)DimensionParam.DimensionObjects[1];
				}
				UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
				double num = 0.0;
				if (DimensionParam.Object1 is CircleTool)
				{
					CircleTool circleTool = (CircleTool)DimensionParam.Object1;
					unitPoint = circleTool.CircleParam.CenterPoint;
					num = circleTool.CircleParam.Radius;
				}
				else if (DimensionParam.Object1 is ArcTool)
				{
					ArcTool arcTool = (ArcTool)DimensionParam.Object1;
					unitPoint = arcTool.ArcParam.CenterPoint;
					num = arcTool.ArcParam.Radius;
				}
				else
				{
					if (!(DimensionParam.Object1 is CurveTool))
					{
						return null;
					}
					CurveTool curveTool = (CurveTool)DimensionParam.Object1;
					unitPoint = curveTool.CurveParam.CenterPoint;
					num = curveTool.CurveParam.Radius;
				}
				UnitPoint unitPoint2 = CircleHelper.PointOnCircleAtAngle(unitPoint, 0.0 - num, lineTool.LineParam.Angle);
				DiametricDimension diametricDimension = new DiametricDimension();
				diametricDimension.SetDxfDefinitionPoint(new Vector3(unitPoint2.XWhole, unitPoint2.YWhole, 0.0));
				diametricDimension.SetDxfCircumferencePoint(new Vector3(lineTool.LineParam.EndPoint.XWhole, lineTool.LineParam.EndPoint.YWhole, 0.0));
				diametricDimension.Block = block;
				return diametricDimension;
			}
			return null;
		}
	}

	public EntityObject GetNetDxfDimension_2(string string_0)
	{
		netDxf.Blocks.Block block = DxfExportCompatibility.CreateDimensionBlock(string_0);
		foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
		{
			block.Entities.Add(dimensionObject.GetNetDXFEntity());
		}
		switch (DimensionParam.DimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
		case CommonEnums.DimensionType.Vertical:
		{
			LinearDimension linearDimension = new LinearDimension();
			linearDimension.FirstReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint1.XWhole, DimensionParam.DimensionReferencePoint1.YWhole);
			linearDimension.SecondReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint2.XWhole, DimensionParam.DimensionReferencePoint2.YWhole);
			linearDimension.SetDxfDefinitionPoint(new Vector3(DimensionParam.DimensionLocationPoint.XWhole, DimensionParam.DimensionLocationPoint.YWhole, 0.0));
			linearDimension.Rotation = ((DimensionParam.DimensionType == CommonEnums.DimensionType.Vertical) ? 90 : 0);
			linearDimension.Block = block;
			return linearDimension;
		}
		case CommonEnums.DimensionType.Align:
		{
			AlignedDimension alignedDimension = new AlignedDimension();
			alignedDimension.FirstReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint1.XWhole, DimensionParam.DimensionReferencePoint1.YWhole);
			alignedDimension.SecondReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint2.XWhole, DimensionParam.DimensionReferencePoint2.YWhole);
			alignedDimension.SetDxfDefinitionPoint(new Vector3(DimensionParam.DimensionLocationPoint.XWhole, DimensionParam.DimensionLocationPoint.YWhole, 0.0));
			alignedDimension.Block = block;
			return alignedDimension;
		}
		case CommonEnums.DimensionType.Angular:
			if (DimensionParam.Object1 is LineTool && DimensionParam.Object2 is LineTool)
			{
				LineTool lineTool2 = DimensionParam.Object1 as LineTool;
				LineTool lineTool3 = DimensionParam.Object2 as LineTool;
				CurveTool curveTool2 = null;
				double result = 0.0;
				foreach (IDrawObject dimensionObject2 in DimensionParam.DimensionObjects)
				{
					if (dimensionObject2 is CurveTool && curveTool2 == null)
					{
						curveTool2 = (CurveTool)dimensionObject2;
					}
					else if (dimensionObject2 is TextTool)
					{
						TextTool textTool = (TextTool)dimensionObject2;
						double.TryParse(textTool.TextParam.Text.Replace('°', ' ').Trim(), out result);
						break;
					}
				}
				if (curveTool2 != null && result != 0.0)
				{
					UnitPoint unitPoint3 = method_1();
					Angular2LineDimension angular2LineDimension = new Angular2LineDimension(new netDxf.Entities.Line(new Vector2(lineTool2.LineParam.StartPoint.XWhole, lineTool2.LineParam.StartPoint.YWhole), new Vector2(lineTool2.LineParam.EndPoint.XWhole, lineTool2.LineParam.EndPoint.YWhole)), new netDxf.Entities.Line(new Vector2(lineTool3.LineParam.StartPoint.XWhole, lineTool3.LineParam.StartPoint.YWhole), new Vector2(lineTool3.LineParam.EndPoint.XWhole, lineTool3.LineParam.EndPoint.YWhole)), curveTool2.CurveParam.Radius);
					angular2LineDimension.SetDxfArcDefinitionPoint(new Vector3(unitPoint3.XWhole, unitPoint3.YWhole, 0.0));
					angular2LineDimension.SetDxfMidTextPoint(new Vector3(unitPoint3.XWhole, unitPoint3.YWhole, 0.0));
					angular2LineDimension.SetDxfDefinitionPoint(new Vector3(lineTool3.LineParam.EndPoint.XWhole, lineTool3.LineParam.EndPoint.YWhole, 0.0));
					angular2LineDimension.Block = block;
					return angular2LineDimension;
				}
				return null;
			}
			goto default;
		default:
			return null;
		case CommonEnums.DimensionType.Diameter:
			if (DimensionParam.DimensionObjects != null && DimensionParam.DimensionObjects.Count >= 5)
			{
				LineTool lineTool = null;
				if (DimensionParam.DimensionObjects[0] is LineTool)
				{
					lineTool = (LineTool)DimensionParam.DimensionObjects[0];
				}
				else
				{
					if (!(DimensionParam.DimensionObjects[1] is LineTool))
					{
						return null;
					}
					lineTool = (LineTool)DimensionParam.DimensionObjects[1];
				}
				UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
				double num = 0.0;
				if (DimensionParam.Object1 is CircleTool)
				{
					CircleTool circleTool = (CircleTool)DimensionParam.Object1;
					unitPoint = circleTool.CircleParam.CenterPoint;
					num = circleTool.CircleParam.Radius;
				}
				else if (DimensionParam.Object1 is ArcTool)
				{
					ArcTool arcTool = (ArcTool)DimensionParam.Object1;
					unitPoint = arcTool.ArcParam.CenterPoint;
					num = arcTool.ArcParam.Radius;
				}
				else
				{
					if (!(DimensionParam.Object1 is CurveTool))
					{
						return null;
					}
					CurveTool curveTool = (CurveTool)DimensionParam.Object1;
					unitPoint = curveTool.CurveParam.CenterPoint;
					num = curveTool.CurveParam.Radius;
				}
				UnitPoint unitPoint2 = CircleHelper.PointOnCircleAtAngle(unitPoint, 0.0 - num, lineTool.LineParam.Angle);
				DiametricDimension diametricDimension = new DiametricDimension();
				diametricDimension.SetDxfDefinitionPoint(new Vector3(unitPoint2.XWhole, unitPoint2.YWhole, 0.0));
				diametricDimension.SetDxfCircumferencePoint(new Vector3(lineTool.LineParam.EndPoint.XWhole, lineTool.LineParam.EndPoint.YWhole, 0.0));
				diametricDimension.Block = block;
				return diametricDimension;
			}
			return null;
		}
	}

	public EntityObject GetNetDxfDimension_1(string string_0)
	{
		netDxf.Blocks.Block block = DxfExportCompatibility.CreateDimensionBlock(string_0);
		foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
		{
			block.Entities.Add(dimensionObject.GetNetDXFEntity());
		}
		switch (DimensionParam.DimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
		case CommonEnums.DimensionType.Vertical:
		{
			LinearDimension linearDimension = new LinearDimension();
			linearDimension.FirstReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint1.XWhole, DimensionParam.DimensionReferencePoint1.YWhole);
			linearDimension.SecondReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint2.XWhole, DimensionParam.DimensionReferencePoint2.YWhole);
			linearDimension.Rotation = ((DimensionParam.DimensionType == CommonEnums.DimensionType.Vertical) ? 90 : 0);
			linearDimension.Block = block;
			return linearDimension;
		}
		case CommonEnums.DimensionType.Align:
		{
			AlignedDimension alignedDimension = new AlignedDimension();
			alignedDimension.FirstReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint1.XWhole, DimensionParam.DimensionReferencePoint1.YWhole);
			alignedDimension.SecondReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint2.XWhole, DimensionParam.DimensionReferencePoint2.YWhole);
			alignedDimension.Block = block;
			return alignedDimension;
		}
		case CommonEnums.DimensionType.Angular:
			if (DimensionParam.Object1 is LineTool && DimensionParam.Object2 is LineTool)
			{
				LineTool lineTool2 = DimensionParam.Object1 as LineTool;
				LineTool lineTool3 = DimensionParam.Object2 as LineTool;
				CurveTool curveTool = null;
				double result = 0.0;
				foreach (IDrawObject dimensionObject2 in DimensionParam.DimensionObjects)
				{
					if (dimensionObject2 is CurveTool && curveTool == null)
					{
						curveTool = (CurveTool)dimensionObject2;
					}
					else if (dimensionObject2 is TextTool)
					{
						TextTool textTool = (TextTool)dimensionObject2;
						double.TryParse(textTool.TextParam.Text.Replace('°', ' ').Trim(), out result);
						break;
					}
				}
				if (curveTool != null && result != 0.0)
				{
					UnitPoint unitPoint = CircleHelper.PointOnCircle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, result / 2.0);
					Angular2LineDimension angular2LineDimension = new Angular2LineDimension(new netDxf.Entities.Line(new Vector2(lineTool2.LineParam.StartPoint.X, lineTool2.LineParam.StartPoint.Y), new Vector2(lineTool2.LineParam.EndPoint.X, lineTool2.LineParam.EndPoint.Y)), new netDxf.Entities.Line(new Vector2(lineTool3.LineParam.StartPoint.X, lineTool3.LineParam.StartPoint.Y), new Vector2(lineTool3.LineParam.EndPoint.X, lineTool3.LineParam.EndPoint.Y)), curveTool.CurveParam.Radius);
					angular2LineDimension.Block = block;
					angular2LineDimension.SetDxfArcDefinitionPoint(new Vector3(unitPoint.X, unitPoint.Y, 0.0));
					return angular2LineDimension;
				}
				return null;
			}
			goto default;
		case CommonEnums.DimensionType.Diameter:
		{
			if (DimensionParam.DimensionObjects == null || DimensionParam.DimensionObjects.Count < 5)
			{
				break;
			}
			IDrawObject drawObject = DimensionParam.DimensionObjects[DimensionParam.DimensionObjects.Count - 2];
			if (drawObject is LineTool)
			{
				LineTool lineTool = (LineTool)drawObject;
				DiametricDimension diametricDimension = new DiametricDimension();
				diametricDimension.SetDxfCircumferencePoint(new Vector3(lineTool.LineParam.StartPoint.XWhole, lineTool.LineParam.StartPoint.YWhole, 0.0));
				diametricDimension.Block = block;
				return diametricDimension;
			}
			goto default;
		}
		default:
			return null;
		}
		return null;
	}

	private UnitPoint method_1()
	{
		if (DimensionParam.DimensionObjects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Text) is TextTool textTool && !string.IsNullOrEmpty(textTool.TextParam.Text.Trim()))
		{
			TextParameter textParam = textTool.TextParam;
			double dimensionTextSize = CommonDimensionHelper.GetDimensionTextSize();
			Rect textBoundingBox = DimensionParam.GetTextBoundingBox(textParam.Text, dimensionTextSize);
			UnitPoint unitPoint = new UnitPoint(textParam.FirstPoint.X + textBoundingBox.Width / 2.0, textParam.FirstPoint.Y - textBoundingBox.Height / 2.0);
			if (!(DimensionParam.DimensionObjects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Curve) is CurveTool curveTool))
			{
				return unitPoint;
			}
			double double_ = LineHelper.LineAngleR(curveTool.CurveParam.CenterPoint, unitPoint, 0.0);
			return HitUtil.LineEndpointFloating(curveTool.CurveParam.CenterPoint, double_, curveTool.CurveParam.Radius, bool_0: false);
		}
		return UnitPoint.Null;
	}

	protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		if (DimensionParam != null && DimensionParam.DimensionObjects != null)
		{
			List<ISnapPoint> list = new List<ISnapPoint>();
			List<UnitPoint> list2 = new List<UnitPoint>();
			foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
			{
				if (dimensionObject.ObjectType != CommonEnums.eShape.Text)
				{
					list2.Add(ShapeHelper.GetStartPoint(dimensionObject));
					list2.Add(ShapeHelper.GetEndPoint(dimensionObject));
				}
			}
			list2 = list2.Distinct().ToList();
			{
				foreach (UnitPoint item in list2)
				{
					list.Add(new VertextSnapPoint(canvas, this, item));
				}
				return list;
			}
		}
		return null;
	}

	protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		if (DimensionParam == null || DimensionParam.DimensionObjects == null)
		{
			return;
		}
		List<ISnapPoint> list = new List<ISnapPoint>();
		List<UnitPoint> list2 = new List<UnitPoint>();
		foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
		{
			if (dimensionObject.ObjectType != CommonEnums.eShape.Text)
			{
				list2.Add(ShapeHelper.GetStartPoint(dimensionObject));
				list2.Add(ShapeHelper.GetEndPoint(dimensionObject));
			}
		}
		list2 = list2.Distinct().ToList();
		foreach (UnitPoint item in list2)
		{
			list.Add(new VertextSnapPoint(canvas, this, item));
		}
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Text;
	}

	[CompilerGenerated]
	private static bool smethod_1(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Curve;
	}
}
