using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;
using SteelsCAM.DrawingGeometry;
using netDxf;
using DXFLibrary;

using SteelsCAM.Data;

namespace SteelsCAM.CadCam;

public class DXFImportExportExtended : Interface0
{
	[CompilerGenerated]
	private sealed class Class2450
	{
		public Entity entity_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			smethod_3(entity_0.Comment, idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2451
	{
		public Insert insert_0;

		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			idrawObject_0.RotateShape(insert_0.RotationAngle, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2452
	{
		public List<UnitPoint> list_0;

		public void method_0(SteelsCAM.DrawingGeometry.PointF pointF_0)
		{
			list_0.Add(new UnitPoint(pointF_0.X, pointF_0.Y));
		}
	}

	[CompilerGenerated]
	private CancellationToken cancellationToken_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_4;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_5;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_6;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_7;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_8;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_9;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_10;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_11;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_12;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<IDrawObject>> func_13;

	public CancellationToken CancellationToken_0
	{
		[CompilerGenerated]
		get
		{
			return cancellationToken_0;
		}
		[CompilerGenerated]
		set
		{
			cancellationToken_0 = value;
		}
	}

	public bool Save_old(List<IDrawObject> list_0, string string_0)
	{
		try
		{
			string path = ((!string_0.ToUpper().EndsWith(".DXF")) ? (string_0 + ".DXF") : (string_0.Substring(0, string_0.Length - 3) + "DXF"));
			Document document = Writer.CreateR12Document();
			foreach (IDrawObject item in list_0)
			{
				if (item is OvalTool)
				{
					OvalTool ovalTool = item as OvalTool;
					ovalTool.GetAllDXFEntity().ForEach(document.add);
					continue;
				}
				document.add(item.GetDXFEntity());
				if (item is DimensionTool)
				{
					document.add(((DimensionTool)item).GetDXFBlock());
				}
				else if (item is InsertTool)
				{
					document.add(((InsertTool)item).GetDXFBlock());
				}
			}
			try
			{
				using Stream stream = new FileStream(path, FileMode.Create);
				Writer.Write(document, stream);
				stream.Close();
			}
			catch (DirectoryNotFoundException)
			{
				string directoryName = Path.GetDirectoryName(path);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				using Stream stream2 = new FileStream(path, FileMode.Create);
				Writer.Write(document, stream2);
				stream2.Close();
			}
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	public bool Save(List<IDrawObject> lstObjects, string FileName)
	{
		string string_ = ((!FileName.ToUpper().EndsWith(".DXF")) ? (FileName + ".DXF") : (FileName.Substring(0, FileName.Length - 3) + "DXF"));
		if (!method_0(lstObjects))
		{
			return SaveInOldFormat(lstObjects, string_);
		}
		return method_1(lstObjects, string_);
	}

	private bool method_0(List<IDrawObject> list_0)
	{
		return list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Spline || idrawObject_0.ObjectType == CommonEnums.eShape.JoinTool || idrawObject_0.ObjectType == CommonEnums.eShape.Ellipse || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension);
	}

	public bool SaveInOldFormat(List<IDrawObject> list_0, string string_0)
	{
		try
		{
			Document document = Writer.CreateR12Document();
			bool flag = false;
			foreach (IDrawObject item in list_0)
			{
				if (item is OvalTool)
				{
					OvalTool ovalTool = item as OvalTool;
					ovalTool.GetAllDXFEntity().ForEach(document.add);
					continue;
				}
				document.add(item.GetDXFEntity());
				if (item is DimensionTool)
				{
					document.add(((DimensionTool)item).GetDXFBlock());
					if (!flag)
					{
						smethod_11(document);
						flag = true;
					}
				}
				else if (item is InsertTool)
				{
					document.add(((InsertTool)item).GetDXFBlock());
				}
			}
			try
			{
				using Stream stream = new FileStream(string_0, FileMode.Create);
				Writer.Write(document, stream);
				stream.Close();
			}
			catch (UnauthorizedAccessException exception_)
			{
				ExceptionHelper.LogError(exception_);
				return false;
			}
			catch (DirectoryNotFoundException)
			{
				string directoryName = Path.GetDirectoryName(string_0);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				using Stream stream2 = new FileStream(string_0, FileMode.Create);
				Writer.Write(document, stream2);
				stream2.Close();
			}
		}
		catch (Exception exception_2)
		{
			ExceptionHelper.LogError(exception_2);
			return false;
		}
		return true;
	}

	private bool method_1(List<IDrawObject> list_0, string string_0)
	{
		try
		{
			DxfDocument dxfDocument = new DxfDocument { BuildDimensionBlocks = false };
			dxfDocument.Comments.Clear();
			dxfDocument.Comments.Add($"Created By {ProductIdentity.Name} Version {ProductIdentity.Version}");
			int num = 1;
			foreach (IDrawObject item in list_0)
			{
				if (item is DimensionTool)
				{
					DimensionTool dimensionTool = (DimensionTool)item;
					dxfDocument.AddEntity(dimensionTool.GetNetDxfDimension("*D" + num));
					num++;
				}
				else if (item is DimensionToolV7)
				{
					DimensionToolV7 dimensionToolV = (DimensionToolV7)item;
					dxfDocument.AddEntity(dimensionToolV.GetNetDxfDimension("*D" + num));
					num++;
				}
				else
				{
					dxfDocument.AddEntity(item.GetNetDXFEntity());
				}
			}
			string directoryName = Path.GetDirectoryName(string_0);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			return DxfExportCompatibility.Save(dxfDocument, string_0);
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return false;
		}
	}

	public List<IDrawObject> Open(string FileName)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		bool bool_ = false;
		Reader reader = new Reader();
		try
		{
			reader.Initialize(FileName);
			reader.ReadDXF(CancellationToken_0);
			if (CancellationToken_0.IsCancelled())
			{
				return new List<IDrawObject>();
			}
			if (!string.IsNullOrEmpty(reader.D.CreatedBy))
			{
				Version result = null;
				if (reader.D.CreatedBy.StartsWith(Common.DXF_CREATED_BY, StringComparison.OrdinalIgnoreCase)
					&& Version.TryParse(reader.D.CreatedBy.Substring(Common.DXF_CREATED_BY.Length), out result)
					&& result < Common.DXFExportFirstpointVersion)
				{
					bool_ = true;
				}
			}
			foreach (Entity entity_0 in reader.D.getEntities().method_12())
			{
				if (entity_0 == null)
				{
					continue;
				}
				if (!CancellationToken_0.IsCancelled())
				{
					IDrawObject drawObject = null;
					string value = entity_0.ToString().Replace("DXFLibrary.", string.Empty);
					switch ((CommonEnums.eDXFSections)Enum.Parse(typeof(CommonEnums.eDXFSections), value, ignoreCase: true))
					{
					case CommonEnums.eDXFSections.LINE:
						drawObject = DrawLineDXF(entity_0);
						break;
					case CommonEnums.eDXFSections.ARC:
						drawObject = DrawArcDXF(entity_0);
						break;
					case CommonEnums.eDXFSections.CIRCLE:
						drawObject = DrawCircleDXF(entity_0);
						break;
					case CommonEnums.eDXFSections.ELLIPSE:
						drawObject = DrawEllipseDxf(entity_0);
						break;
					case CommonEnums.eDXFSections.POLYLINE:
					{
						List<IDrawObject> list2 = DrawPolyLineDxf(entity_0);
						foreach (IDrawObject item in list2)
						{
							item.IsSelected = false;
							list.Add(item);
						}
						break;
					}
					case CommonEnums.eDXFSections.LWPOLYLINE:
					{
						List<IDrawObject> list_ = DrawLWPolyLineDxfNew(entity_0);
						list_ = smethod_2(list_);
						list_.ForEach((IDrawObject idrawObject_0) =>
						{
							smethod_3(entity_0.Comment, idrawObject_0);
						});
						JointToolParameter jointToolParameter = new JointToolParameter();
						jointToolParameter.DrawingObjects.AddRange(list_);
						drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.JoinTool, jointToolParameter);
						if (drawObject != null && !string.IsNullOrEmpty(entity_0.Comment))
						{
							smethod_3(entity_0.Comment, drawObject);
						}
						break;
					}
					case CommonEnums.eDXFSections.TEXT:
						drawObject = DrawTextDxf(entity_0, bool_);
						break;
					case CommonEnums.eDXFSections.SPLINE:
						drawObject = DrawSPLineDXF(entity_0);
						break;
					case CommonEnums.eDXFSections.INSERT:
						drawObject = DrawInsertDXF(entity_0, reader.D.getBlocks(), bool_);
						break;
					case CommonEnums.eDXFSections.DIMENSION:
						drawObject = DrawDimensionDXF(entity_0, reader.D.getBlocks(), reader.D.getTables(), bool_);
						break;
					case CommonEnums.eDXFSections.MTEXT:
						drawObject = DrawMTextDxf(entity_0, bool_);
						break;
					case CommonEnums.eDXFSections.POINT:
						drawObject = DrawPointDXF(entity_0);
						break;
					}
					if (drawObject != null)
					{
						drawObject.IsSelected = false;
						if (drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Marking && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
						{
							drawObject.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
						}
						list.Add(drawObject);
					}
					continue;
				}
				return new List<IDrawObject>();
			}
			return list;
		}
		finally
		{
			reader.CloseFile();
		}
	}

	public List<IDrawObject> Open(string[] FileName)
	{
		throw new Exception("The method or operation is not implemented.");
	}

	private void method_2(Document document_0)
	{
		Blocks blocks = new Blocks();
		blocks.addBlock(new Block());
		document_0.SetBlocks(blocks);
	}

	private static List<IDrawObject> smethod_2(List<IDrawObject> list_0)
	{
		PolyLineParameter polyLineParameter = null;
		List<IDrawObject> list = new List<IDrawObject>();
		int count = list_0.Count;
		short num = 0;
		for (int i = 0; i < count; i++)
		{
			IDrawObject drawObject = list_0[i];
			num = drawObject.OperationMode.ToColorCode();
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Line:
			{
				LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
				if (i != count - 1)
				{
					IDrawObject drawObject2 = list_0[i + 1];
					if (drawObject2.ObjectType == CommonEnums.eShape.Line)
					{
						if (polyLineParameter == null)
						{
							polyLineParameter = new PolyLineParameter(new UnitPoint[1] { lineParameter.StartPoint });
							polyLineParameter.PolylinePoints.Add(lineParameter.EndPoint);
						}
						else
						{
							polyLineParameter.PolylinePoints.Add(lineParameter.EndPoint);
						}
					}
					else if (polyLineParameter == null)
					{
						list.Add(drawObject);
					}
					else
					{
						polyLineParameter.PolylinePoints.Add(lineParameter.EndPoint);
						list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, polyLineParameter, num));
						polyLineParameter = null;
					}
					break;
				}
				if (polyLineParameter == null)
				{
					list.Add(drawObject);
				}
				else
				{
					polyLineParameter.PolylinePoints.Add(lineParameter.EndPoint);
					list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, polyLineParameter, num));
					polyLineParameter = null;
				}
				return list;
			}
			case CommonEnums.eShape.Arc:
				list.Add(drawObject);
				break;
			}
		}
		return list;
	}

	public static IDrawObject DrawPointDXF(Entity entity_0)
	{
		DXFLibrary.Point point = entity_0 as DXFLibrary.Point;
		UnitPoint point2 = OCSToWCSUtil.ConvertOCSToWCS(new UnitPoint(point.X, point.Y), point.ExtrusionX, point.ExtrusionY, point.ExtrusionZ);
		return ShapeFactory.CreateShape(CommonEnums.eShape.Point, new PointParameter(point2, point.Thickness), point.Color);
	}

	public static IDrawObject DrawLineDXF(Entity entity_0)
	{
		Line line = entity_0 as Line;
		IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(line.StartX, line.StartY), new UnitPoint(line.EndX, line.EndY)), line.Color);
		if (drawObject != null && !string.IsNullOrEmpty(line.Comment))
		{
			smethod_3(line.Comment, drawObject);
		}
		return drawObject;
	}

	private static void smethod_3(string string_0, IDrawObject idrawObject_0)
	{
		if (string.IsNullOrEmpty(string_0) || !string_0.Contains("MarkGroupId"))
		{
			return;
		}
		char[] separator = new char[1] { '|' };
		try
		{
			string[] array = string_0.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length > 0)
			{
				string markingGroupId = array[1];
				idrawObject_0.MarkingGroupId = markingGroupId;
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public static IDrawObject DrawArcDXF(Entity entity_0)
	{
		Arc arc = entity_0 as Arc;
		var (center, startAngle, endAngle) = DxfGeometry.ReadArc(arc);
		var arcParameter = new ArcParameter(center, arc.Radius, startAngle, endAngle);
		IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter, arc.Color);
		if (drawObject != null && !string.IsNullOrEmpty(arc.Comment))
		{
			smethod_3(arc.Comment, drawObject);
		}
		return drawObject;
	}

	public static IDrawObject DrawCircleDXF(Entity entity_0)
	{
		Circle circle = entity_0 as Circle;
		UnitPoint p = DxfGeometry.ReadCenter(circle.X, circle.Y, circle.ExtrusionX, circle.ExtrusionY, circle.ExtrusionZ);
		return ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(p, circle.Radius), circle.Color);
	}

	public static List<IDrawObject> DrawPolyLineDxf(Entity entity_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		List<IDrawObject> list2 = new List<IDrawObject>();
		short num = 0;
		PolyLine polyLine = entity_0 as PolyLine;
		short color = polyLine.Color;
		int num2 = 0;
		IDrawObject drawObject;
		while (true)
		{
			if (num2 < polyLine.Vertices.Count)
			{
				Vertex vertex = polyLine.Vertices[num2];
				if (num == polyLine.Vertices.Count - 1)
				{
					if (polyLine.PolyLineFlag != 1)
					{
						break;
					}
					num = -1;
				}
				UnitPoint unitPoint = new UnitPoint(vertex.X, vertex.Y);
				Vertex vertex2 = polyLine.Vertices[num + 1];
				UnitPoint unitPoint2 = new UnitPoint(vertex2.X, vertex2.Y);
				double bulge = vertex.Bulge;
				if (bulge.CompareTo(double.NaN) == 1)
				{
					if (bulge != 0.0)
					{
						drawObject = smethod_4(list, color);
						list.Clear();
						if (drawObject != null)
						{
							list2.Add(drawObject);
						}
						double double_ = 4.0 * Math.Atan(bulge);
						double num3 = Math.Sqrt(Math.Pow(Math.Abs(unitPoint.X - unitPoint2.X), 2.0) + Math.Pow(Math.Abs(unitPoint.Y - unitPoint2.Y), 2.0));
						double num4 = num3 / 2.0 * bulge;
						double value = (Math.Pow(num3 / 2.0, 2.0) + Math.Pow(num4, 2.0)) / (2.0 * num4);
						value = Math.Abs(value);
						UnitPoint unitPoint3 = smethod_5(unitPoint, unitPoint2, bulge, value, double_);
						double sAngle;
						double eAngle;
						if (bulge > 0.0)
						{
							sAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint, 0.0));
							eAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint2, 0.0));
						}
						else
						{
							sAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint2, 0.0));
							eAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint, 0.0));
						}
						IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(unitPoint3, value, sAngle, eAngle), color);
						list2.Add(item);
					}
					else
					{
						list.Add(unitPoint);
						list.Add(unitPoint2);
					}
				}
				else
				{
					list.Add(unitPoint);
					list.Add(unitPoint2);
				}
				num++;
				num2++;
				continue;
			}
			for (int i = 0; i < list.Count; i++)
			{
				list[i] = OCSToWCSUtil.ConvertOCSToWCS(list[i], polyLine.ExtrusionX, polyLine.ExtrusionY, polyLine.ExtrusionZ);
			}
			drawObject = smethod_4(list, color);
			list.Clear();
			if (drawObject != null)
			{
				list2.Add(drawObject);
			}
			return list2;
		}
		drawObject = smethod_4(list, color);
		list.Clear();
		if (drawObject != null)
		{
			list2.Add(drawObject);
		}
		return list2;
	}

	private static IDrawObject smethod_4(List<UnitPoint> list_0, short short_0)
	{
		if (list_0.Count < 2)
		{
			return null;
		}
		List<UnitPoint> list = new List<UnitPoint>();
		list.Add(list_0[0]);
		List<UnitPoint> list2 = list;
		for (int i = 1; i < list_0.Count; i++)
		{
			if (!list_0[i - 1].IsEqual(list_0[i]))
			{
				list2.Add(list_0[i]);
			}
		}
		PolyLineParameter shapeParam = new PolyLineParameter(list2.ToArray());
		return ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, shapeParam, short_0);
	}

	public static IDrawObject DrawLWPolyLineDxf(Entity entity_0)
	{
		UnitPoint unitPoint = default;
		for (int i = 0; i < entity_0.method_11(); i++)
		{
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), entity_0.method_8(i).code.ToString()))
			{
			case CommonEnums.eDXFCodes.Y_20:
				unitPoint.Y = entity_0.method_8(i).data.ConvertToDoubleSafe();
				break;
			case CommonEnums.eDXFCodes.X_10:
				unitPoint.X = entity_0.method_8(i).data.ConvertToDoubleSafe();
				break;
			}
		}
		PolyLineParameter polyLineParameter = null;
		foreach (Element item in entity_0.method_12())
		{
			for (int j = 0; j < item.method_11(); j++)
			{
				switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), item.method_8(j).code.ToString()))
				{
				case CommonEnums.eDXFCodes.Y_20:
					unitPoint.Y = item.method_8(j).data.ConvertToDoubleSafe();
					if (polyLineParameter == null)
					{
						polyLineParameter = new PolyLineParameter(new UnitPoint[1] { unitPoint });
					}
					else
					{
						polyLineParameter.PolylinePoints.Add(unitPoint);
					}
					break;
				case CommonEnums.eDXFCodes.X_10:
					unitPoint = new UnitPoint
					{
						X = item.method_8(j).data.ConvertToDoubleSafe()
					};
					break;
				}
			}
		}
		if (polyLineParameter == null)
		{
			return null;
		}
		if (((LWPolyLine)entity_0).PolyLineFlag == 1)
		{
			polyLineParameter.PolylinePoints.Add(polyLineParameter.PolylinePoints[0]);
		}
		return ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, polyLineParameter);
	}

	public static List<IDrawObject> DrawLWPolyLineDxfNew(Entity entity_0)
	{
		short num = 0;
		List<IDrawObject> list = new List<IDrawObject>();
		LWPolyLine lWPolyLine = entity_0 as LWPolyLine;
		short color = lWPolyLine.Color;
		int num2 = 0;
		while (true)
		{
			if (num2 < lWPolyLine.Bulges.Length)
			{
				Vertex vertex = lWPolyLine.Vertices[num2];
				if (num == lWPolyLine.Bulges.Length - 1)
				{
					if (lWPolyLine.PolyLineFlag != 1)
					{
						break;
					}
					num = -1;
				}
				UnitPoint unitPoint = new UnitPoint(vertex.X, vertex.Y);
				Vertex vertex2 = lWPolyLine.Vertices[num + 1];
				UnitPoint unitPoint2 = new UnitPoint(vertex2.X, vertex2.Y);
				double num3 = lWPolyLine.Bulges[num2];
				if (num3.CompareTo(double.NaN) == 1)
				{
					if (num3 != 0.0)
					{
						UnitPoint unitPoint3 = default;
						double double_ = 4.0 * Math.Atan(num3);
						double num4 = Math.Sqrt(Math.Pow(Math.Abs(unitPoint.X - unitPoint2.X), 2.0) + Math.Pow(Math.Abs(unitPoint.Y - unitPoint2.Y), 2.0));
						double num5 = num4 / 2.0 * num3;
						double value = (Math.Pow(num4 / 2.0, 2.0) + Math.Pow(num5, 2.0)) / (2.0 * num5);
						value = Math.Abs(value);
						unitPoint3 = smethod_5(unitPoint, unitPoint2, num3, value, double_);
						double sAngle;
						double eAngle;
						if (num3 > 0.0)
						{
							sAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint, 0.0));
							eAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint2, 0.0));
						}
						else
						{
							sAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint2, 0.0));
							eAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint, 0.0));
						}
						if (!unitPoint3.IsNaN && !double.IsNaN(value))
						{
							list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(unitPoint3, value, sAngle, eAngle), color));
						}
					}
					else
					{
						list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint2), color));
					}
				}
				else
				{
					list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint2), color));
				}
				num++;
				num2++;
				continue;
			}
			return list;
		}
		return list;
	}

	private static UnitPoint smethod_5(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0, double double_1, double double_2)
	{
		double num = (1.0 / double_0 - double_0) / 2.0;
		double double_3 = (0.0 - (unitPoint_1.Y - unitPoint_0.Y) * num + unitPoint_0.X + unitPoint_1.X) / 2.0;
		double double_4 = ((unitPoint_1.X - unitPoint_0.X) * num + unitPoint_0.Y + unitPoint_1.Y) / 2.0;
		return new UnitPoint(double_3, double_4);
	}

	private static UnitPoint smethod_6(Element element_0)
	{
		UnitPoint result = default;
		for (int i = 0; i < element_0.method_11(); i++)
		{
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), element_0.method_8(i).code.ToString()))
			{
			case CommonEnums.eDXFCodes.Y_20:
				result.Y = element_0.method_8(i).data.ConvertToDoubleSafe();
				break;
			case CommonEnums.eDXFCodes.X_10:
				result.X = element_0.method_8(i).data.ConvertToDoubleSafe();
				break;
			}
		}
		return result;
	}

	private static short smethod_7(Element element_0)
	{
		short result = 0;
		for (int i = 0; i < element_0.method_11(); i++)
		{
			CommonEnums.eDXFCodes eDXFCodes = (CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), element_0.method_8(i).code.ToString());
			CommonEnums.eDXFCodes eDXFCodes2 = eDXFCodes;
			if (eDXFCodes2 == CommonEnums.eDXFCodes.COLOR_62)
			{
				result = element_0.method_8(i).data.ConvertToInt16Safe();
			}
		}
		return result;
	}

	private static double smethod_8(double double_0, double double_1, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		double result = 360.0;
		if (double_0 == double_1)
		{
			return result;
		}
		if (eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCCW)
		{
			result = ((!(double_1 >= double_0)) ? (360.0 - (double_0 - double_1)) : (double_1 - double_0));
		}
		if (eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCW)
		{
			result = ((!(double_1 >= double_0)) ? (0.0 - (double_0 - double_1)) : (0.0 - (360.0 - (double_1 - double_0))));
		}
		return result;
	}

	public static IDrawObject DrawEllipseDxf(Entity entity_0)
	{
		double double_ = 1.0;
		Ellipse ellipse = entity_0 as Ellipse;
		UnitPoint unitPoint = OCSToWCSUtil.ConvertOCSToWCS(new UnitPoint(ellipse.StartX, ellipse.StartY), 0.0, 0.0, double_);
		UnitPoint unitPoint2 = new UnitPoint(unitPoint.XWhole + ellipse.EndX, unitPoint.YWhole + ellipse.EndY);
		double num = PointHelper.Distance(unitPoint2, unitPoint);
		double yRadius = num * ellipse.Ratio;
		EllipseParameter ellipseParameter = new EllipseParameter(unitPoint);
		ellipseParameter.XRadius = num;
		ellipseParameter.YRadius = yRadius;
		ellipseParameter.Angle = LineHelper.LineAngle(unitPoint, unitPoint2);
		ellipseParameter.StartAngleR = GetEllipsePointAngleFromParametricAngle(ellipseParameter, ellipse.StartParameter);
		ellipseParameter.EndAngleR = GetEllipsePointAngleFromParametricAngle(ellipseParameter, ellipse.EndParameter);
		return ShapeFactory.CreateShape(CommonEnums.eShape.Ellipse, ellipseParameter, ellipse.Color);
	}

	private static double GetEllipsePointAngleFromParametricAngle(EllipseParameter ellipseParam, double angleParam)
	{
		UnitPoint unitPoint = CircleHelper.PointOnCircle(ellipseParam.CenterPoint, ellipseParam.XRadius, angleParam);
		return LineHelper.LineAngleR(unitPoint_1: new UnitPoint(double_1: CircleHelper.PointOnCircle(ellipseParam.CenterPoint, ellipseParam.YRadius, angleParam).YWhole, double_0: unitPoint.XWhole), unitPoint_0: ellipseParam.CenterPoint, double_0: 0.0) % (Math.PI * 2.0);
	}

	public static IDrawObject DrawTextDxf(Entity entity_0, bool bool_0)
	{
		Text text = entity_0 as Text;
		string textString = text.TextString;
		UnitPoint unitPoint_ = new UnitPoint(text.X, text.Y);
		UnitPoint unitPoint = new UnitPoint(text.SecondAlignmentX, text.SecondAlignmentY);
		if (string.IsNullOrEmpty(textString))
		{
			return null;
		}
		if (text.HorizontalAlignment != 0 || text.VerticalAlignment != 0)
		{
			unitPoint_ = unitPoint;
		}
		unitPoint_ = OCSToWCSUtil.ConvertOCSToWCS(unitPoint_, text.ExtrusionX, text.ExtrusionY, text.ExtrusionZ);
		double x = OCSToWCSUtil.ConvertOCSToWCS(new UnitPoint(text.Angle, 0.0), text.ExtrusionX, text.ExtrusionY, text.ExtrusionZ).X;
		TextParameter textParameter = new TextParameter(unitPoint_);
		textParameter.Angle = x;
		textParameter.ObliqueAngle = text.ObliqueAngle;
		textParameter.XScaleFactor = text.XScaleFactor;
		textParameter.FontSize = text.Height;
		TextParameter textParameter2 = textParameter;
		textParameter2.Text = Common.DecodeEncodedNonAsciiCharacters(textString);
		if (!bool_0)
		{
			textParameter2.ShiftFirstPointToFourthPoint();
		}
		return ShapeFactory.CreateShape(CommonEnums.eShape.Text, textParameter2, text.Color);
	}

	public static IDrawObject DrawMTextDxf(Entity entity_0, bool bool_0)
	{
		MText mText = entity_0 as MText;
		UnitPoint unitPoint_ = new UnitPoint(mText.X, mText.Y);
		double fontSize = 0.0;
		string textString = mText.TextString;
		if (string.IsNullOrEmpty(textString))
		{
			return null;
		}
		if (!bool_0)
		{
			fontSize = DipHelper.PtToDip(mText.Height * CommonConstants.MMScan);
		}
		unitPoint_ = OCSToWCSUtil.ConvertOCSToWCS(unitPoint_, mText.ExtrusionX, mText.ExtrusionY, mText.ExtrusionZ);
		MTextParameter mTextParameter = new MTextParameter(unitPoint_, textString);
		mTextParameter.Angle = mText.Angle;
		mTextParameter.FontSize = fontSize;
		MTextParameter shapeParam = mTextParameter;
		return ShapeFactory.CreateShape(CommonEnums.eShape.MText, shapeParam, mText.Color);
	}

	public static IDrawObject DrawDimensionDXF(Entity entity_0, Blocks blocks_0, Tables tables_0, bool bool_0)
	{
		Dimension dimension = entity_0 as Dimension;
		List<IDrawObject> list = new List<IDrawObject>();
		UnitPoint unitPoint_ = new UnitPoint(dimension.DimensionLocationPoint.X, dimension.DimensionLocationPoint.Y);
		new UnitPoint(dimension.DimensionTextMidPoint.X, dimension.DimensionTextMidPoint.Y);
		UnitPoint unitPoint_2 = new UnitPoint(dimension.DimensionReferencePoint1.X, dimension.DimensionReferencePoint1.Y);
		UnitPoint unitPoint_3 = new UnitPoint(dimension.DimensionReferencePoint2.X, dimension.DimensionReferencePoint2.Y);
		CommonEnums.DimensionType dimensionType = dimension.DimensionType;
		double extrusionX = dimension.ExtrusionX;
		double extrusionY = dimension.ExtrusionY;
		double extrusionZ = dimension.ExtrusionZ;
		UnitPoint unitPoint_4 = new UnitPoint(dimension.Step1Point.X, dimension.Step1Point.Y);
		UnitPoint unitPoint_5 = new UnitPoint(dimension.Step2Point.X, dimension.Step2Point.Y);
		UnitPoint unitPoint_6 = UnitPoint.Empty;
		if (!dimension.Step3Point.IsEmpty)
		{
			unitPoint_6 = new UnitPoint(dimension.Step3Point.X, dimension.Step3Point.Y);
		}
		if (!string.IsNullOrEmpty(dimension.BlockName))
		{
			foreach (Block item in blocks_0.method_12())
			{
				if (!(item.BlockName == dimension.BlockName))
				{
					continue;
				}
				foreach (object item2 in item.method_12())
				{
					string value = item2.ToString().Replace("DXFLibrary.", string.Empty);
					switch ((CommonEnums.eDXFSections)Enum.Parse(typeof(CommonEnums.eDXFSections), value, ignoreCase: true))
					{
					case CommonEnums.eDXFSections.POLYLINE:
						list.AddRange(DrawPolyLineDxf((PolyLine)item2));
						break;
					case CommonEnums.eDXFSections.LINE:
						list.Add(DrawLineDXF((Line)item2));
						break;
					case CommonEnums.eDXFSections.ARC:
						list.Add(DrawArcDXF((Arc)item2));
						break;
					case CommonEnums.eDXFSections.MTEXT:
					{
						IDrawObject drawObject3 = ConvertDimensionMTextToText((MText)item2);
						if (drawObject3 != null)
						{
							list.Add(drawObject3);
						}
						break;
					}
					case CommonEnums.eDXFSections.INSERT:
					{
						IDrawObject drawObject2 = DrawInsertDXF((Insert)item2, blocks_0, bool_0);
						if (drawObject2 != null)
						{
							list.Add(drawObject2);
						}
						break;
					}
					case CommonEnums.eDXFSections.TEXT:
					{
						IDrawObject drawObject = DrawDimensionTextDxf((Text)item2, tables_0, bool_0);
						if (drawObject != null)
						{
							list.Add(drawObject);
						}
						break;
					}
					}
				}
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		if (dimensionType == CommonEnums.DimensionType.Diameter || dimensionType == CommonEnums.DimensionType.Radius || dimensionType == CommonEnums.DimensionType.Angular)
		{
			unitPoint_ = new UnitPoint(0.0, 0.0);
		}
		unitPoint_2 = OCSToWCSUtil.ConvertOCSToWCS(unitPoint_2, extrusionX, extrusionY, extrusionZ);
		unitPoint_3 = OCSToWCSUtil.ConvertOCSToWCS(unitPoint_3, extrusionX, extrusionY, extrusionZ);
		unitPoint_ = OCSToWCSUtil.ConvertOCSToWCS(unitPoint_, extrusionX, extrusionY, extrusionZ);
		return smethod_9(dimensionType, Common.DecodeEncodedNonAsciiCharacters(dimension.DimensionText), unitPoint_2, unitPoint_3, unitPoint_, list, dimension.Color, unitPoint_4, unitPoint_5, unitPoint_6);
	}

	private static IDrawObject smethod_9(CommonEnums.DimensionType dimensionType_0, string string_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, List<IDrawObject> list_0, short short_0, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5)
	{
		switch (dimensionType_0)
		{
		case CommonEnums.DimensionType.Horizontal:
		{
			HorizontalDimensionParameter horizontalDimensionParameter = new HorizontalDimensionParameter(unitPoint_2, unitPoint_0, unitPoint_1, list_0);
			horizontalDimensionParameter.Step1point = unitPoint_3;
			horizontalDimensionParameter.Step2point = unitPoint_4;
			horizontalDimensionParameter.Step3point = unitPoint_5;
			return HorizontalDimensionTool.GetDimesion(horizontalDimensionParameter);
		}
		case CommonEnums.DimensionType.Vertical:
		{
			VerticalDimensionParameter verticalDimensionParameter = new VerticalDimensionParameter(unitPoint_2, unitPoint_0, unitPoint_1, list_0);
			verticalDimensionParameter.Step1point = unitPoint_3;
			verticalDimensionParameter.Step2point = unitPoint_4;
			verticalDimensionParameter.Step3point = unitPoint_5;
			return VerticalDimensionTool.GetDimesion(verticalDimensionParameter);
		}
		default:
			return null;
		case CommonEnums.DimensionType.Align:
		{
			AlignDimensionParameter alignDimensionParameter = new AlignDimensionParameter(unitPoint_2, unitPoint_0, unitPoint_1, list_0);
			alignDimensionParameter.Step1point = unitPoint_3;
			alignDimensionParameter.Step2point = unitPoint_4;
			alignDimensionParameter.Step3point = unitPoint_5;
			return AlignDimensionTool.GetDimesion(alignDimensionParameter);
		}
		case CommonEnums.DimensionType.Angular:
		{
			AngularDimensionParameter angularDimensionParameter = new AngularDimensionParameter(unitPoint_2, unitPoint_0, unitPoint_1, list_0);
			angularDimensionParameter.Step1point = unitPoint_3;
			angularDimensionParameter.Step2point = unitPoint_4;
			angularDimensionParameter.Step3point = unitPoint_5;
			return AngularDimensionTool.GetDimesion(angularDimensionParameter);
		}
		case CommonEnums.DimensionType.Diameter:
		{
			DiameterDimensionParameter diameterDimensionParameter = new DiameterDimensionParameter(unitPoint_2, unitPoint_0, unitPoint_1, list_0);
			diameterDimensionParameter.SetPointOntarget(unitPoint_3);
			diameterDimensionParameter.Step3point = unitPoint_5;
			return DiameterDimensionTool.GetDimesion(diameterDimensionParameter);
		}
		case CommonEnums.DimensionType.Radius:
		{
			RadiusDimensionParameter radiusDimensionParameter = new RadiusDimensionParameter(unitPoint_2, unitPoint_0, unitPoint_1, list_0);
			radiusDimensionParameter.SetPointOntarget(unitPoint_3);
			radiusDimensionParameter.Step1point = unitPoint_3;
			radiusDimensionParameter.Step3point = unitPoint_5;
			return RadiusDimensionTool.GetDimesion(radiusDimensionParameter);
		}
		}
	}

	public static IDrawObject DrawInsertDXF(Entity entity_0, Blocks blocks_0, bool bool_0)
	{
		Insert insert_0 = entity_0 as Insert;
		string block = insert_0.Block;
		List<IDrawObject> list = new List<IDrawObject>();
		if (!string.IsNullOrEmpty(block))
		{
			foreach (Block item in blocks_0.method_12())
			{
				if (!(item.BlockName == block))
				{
					continue;
				}
				foreach (object item2 in item.method_12())
				{
					string value = item2.ToString().Replace("DXFLibrary.", string.Empty);
					switch ((CommonEnums.eDXFSections)Enum.Parse(typeof(CommonEnums.eDXFSections), value, ignoreCase: true))
					{
					case CommonEnums.eDXFSections.LINE:
						list.Add(DrawLineDXF((Line)item2));
						break;
					case CommonEnums.eDXFSections.ARC:
						list.Add(DrawArcDXF((Arc)item2));
						break;
					case CommonEnums.eDXFSections.CIRCLE:
						list.Add(DrawCircleDXF((Circle)item2));
						break;
					case CommonEnums.eDXFSections.ELLIPSE:
						list.Add(DrawEllipseDxf((Ellipse)item2));
						break;
					case CommonEnums.eDXFSections.POLYLINE:
						list.AddRange(DrawPolyLineDxf((PolyLine)item2));
						break;
					case CommonEnums.eDXFSections.LWPOLYLINE:
					{
						List<IDrawObject> list2 = DrawLWPolyLineDxfNew((LWPolyLine)item2);
						if (list2 != null)
						{
							list.AddRange(list2);
						}
						break;
					}
					case CommonEnums.eDXFSections.TEXT:
					{
						IDrawObject drawObject2 = DrawTextDxf((Text)item2, bool_0);
						string text = ((TextTool)drawObject2).TextParam.Text;
						if (!(text.Trim().ToUpperInvariant() == "NIL"))
						{
							list.Add(drawObject2);
						}
						break;
					}
					case CommonEnums.eDXFSections.SPLINE:
						list.Add(DrawSPLineDXF((SpLine)item2));
						break;
					case CommonEnums.eDXFSections.INSERT:
					{
						IDrawObject drawObject = DrawInsertDXF((Insert)item2, blocks_0, bool_0);
						if (drawObject != null)
						{
							list.Add(drawObject);
						}
						break;
					}
					case CommonEnums.eDXFSections.MTEXT:
						list.Add(DrawMTextDxf((MText)item2, bool_0));
						break;
					case CommonEnums.eDXFSections.POINT:
						list.Add(DrawPointDXF((DXFLibrary.Point)item2));
						break;
					}
				}
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(insert_0.X, insert_0.Y);
		unitPoint_0 = OCSToWCSUtil.ConvertOCSToWCS(unitPoint_0, insert_0.ExtrusionX, insert_0.ExtrusionY, insert_0.ExtrusionZ);
		if (insert_0.XScale != 1.0 || insert_0.YScale != 1.0)
		{
			list = ScaleCommand.ScaleShapes(list, unitPoint_0, insert_0.XScale, insert_0.YScale);
		}
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.Move(unitPoint_0);
		});
		if (insert_0.RotationAngle > 0.0)
		{
			list.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.RotateShape(insert_0.RotationAngle, unitPoint_0);
			});
		}
		return ShapeFactory.CreateShape(CommonEnums.eShape.Insert, new InsertParameter(unitPoint_0.X, unitPoint_0.Y, list, moveObjects: false));
	}

	public static IDrawObject DrawSPLineDXF(Entity entity_0)
	{
		SpLine spLine = entity_0 as SpLine;
		List<UnitPoint> list_0 = new List<UnitPoint>();
		List<float> list = new List<float>();
		spLine.ControlPoints.ForEach((SteelsCAM.DrawingGeometry.PointF pointF_0) =>
		{
			list_0.Add(new UnitPoint(pointF_0.X, pointF_0.Y));
		});
		for (int num = 0; num < spLine.ControlPoints.Count; num++)
		{
			list.Add(1f);
		}
		SplineParameter shapeParam = new SplineParameter(list_0, spLine.KnotPoints, spLine.Degree, 1E-10, 1E-10, list);
		return ShapeFactory.CreateShape(CommonEnums.eShape.Spline, shapeParam, spLine.Color);
	}

	private static double smethod_10(int int_0, int int_1, double double_0, int int_2, List<double> list_0)
	{
		if (int_1 == 1)
		{
			if (list_0[int_0] <= double_0 && double_0 < list_0[int_0 + 1])
			{
				return 1.0;
			}
			return 1.0;
		}
		if (int_0 > int_2)
		{
			return 0.0;
		}
		double num = (double_0 - list_0[int_0]) / (list_0[int_0 + int_1] - list_0[int_0]) * smethod_10(int_0, int_1 - 1, double_0, int_2, list_0);
		double num2 = (list_0[int_0 + int_1 + 1] - double_0) / (list_0[int_0 + int_1 + 1] - list_0[int_0 + 1]) * smethod_10(int_0 + 1, int_1 - 1, double_0, int_2, list_0);
		return num + num2;
	}

	public List<CAMShapeTool> OpenCamShapes(string string_0)
	{
		List<IDrawObject> list_ = Open(string_0);
		Configuration configuration = Configuration.GetConfiguration();
		List<CloseShapeTool> connectedShapes = GetConnectedShapes(list_, configuration.ToleranceValue);
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		List<CloseShapeTool> list3 = new List<CloseShapeTool>();
		List<CloseShapeTool> list4 = new List<CloseShapeTool>();
		foreach (CloseShapeTool item3 in connectedShapes)
		{
			if (item3.OperationMode.Mode == CommonEnums.eOperationMode.Marking)
			{
				item3.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
				{
					idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
				});
				list3.Add(item3);
				continue;
			}
			if (item3.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)
			{
				item3.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
				{
					idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
				});
				list4.Add(item3);
				continue;
			}
			bool flag = false;
			IDrawObject drawObject = item3.CloseShapeParam.DrawingObjects.First().Clone();
			IDrawObject drawObject2 = item3.CloseShapeParam.DrawingObjects.Last().Clone();
			if (item3.CloseShapeParam.DrawingObjects.Count < 3)
			{
				continue;
			}
			item3.CloseShapeParam.DrawingObjects.RemoveAt(0);
			item3.CloseShapeParam.DrawingObjects.RemoveAt(item3.CloseShapeParam.DrawingObjects.Count - 1);
			CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShapes(item3.CloseShapeParam.DrawingObjects).FirstOrDefault();
			if (closeShapeTool != null)
			{
				if ((item3.IsPointInside(drawObject.ShapeParam.Points.First()) && item3.IsPointInside(drawObject.ShapeParam.Points.Last())) || (item3.IsPointInside(drawObject2.ShapeParam.Points.First()) && item3.IsPointInside(drawObject2.ShapeParam.Points.Last())))
				{
					flag = true;
				}
				if (flag)
				{
					list2.Add(closeShapeTool);
					continue;
				}
				CloseShapeTool item = closeShapeTool;
				list2.Add(item);
				CAMShapeTool item2 = CAMShapeTool.CreateCAMShape(list2, list3, list4);
				list2.Clear();
				list3.Clear();
				list4.Clear();
				list.Add(item2);
			}
		}
		foreach (CAMShapeTool item4 in list)
		{
			if (item4.CAMShapeParam.ClosedShapeOuterLayer != null)
			{
				item4.UpdateMeasurementsAndLocation();
			}
			item4.UniqueID = IDrawObject.GenerateNewID("CAM");
		}
		return list;
	}

	public static List<CloseShapeTool> GetConnectedShapes(List<IDrawObject> list_0, double double_0)
	{
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		list_0 = list_0.FilterIdrawObjectsForInsertTool();
		List<IDrawObject> list2 = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension && idrawObject_0.ObjectType != CommonEnums.eShape.ErrorTool).ToList();
		List<IDrawObject> list3 = new List<IDrawObject>();
		for (int num = 0; num < list2.Count; num++)
		{
			IDrawObject drawObject = list2[num];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = (ArcTool)drawObject;
				OperationInfo operationMode = drawObject.OperationMode;
				string id = drawObject.Id;
				drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
				drawObject.Id = id;
				drawObject.OperationMode = operationMode;
				goto default;
			}
			default:
				list3.Add(drawObject);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list4 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list4.Add(polylinePoints[0]);
					polylinePoints = list4.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list3.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		List<IDrawObject> list5 = list3.ToList();
		if (list3.Count == 0)
		{
			return list;
		}
		List<IDrawObject> list6 = new List<IDrawObject>();
		for (int num2 = 0; num2 < list5.Count; num2++)
		{
			IDrawObject drawObject2 = list5[num2];
			UnitPoint[] polylinePoints2 = drawObject2.GetPolylinePoints(isAllPoints: false);
			UnitPoint unitPoint = polylinePoints2[0];
			UnitPoint unitPoint2 = polylinePoints2[polylinePoints2.Length - 1];
			list3.Remove(drawObject2);
			list6.Add(drawObject2);
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				IDrawObject drawObject3 = list3[num3];
				UnitPoint[] polylinePoints3 = drawObject3.GetPolylinePoints(isAllPoints: false);
				UnitPoint unitPoint3 = polylinePoints3[0];
				UnitPoint unitPoint4 = polylinePoints3[polylinePoints3.Length - 1];
				if (unitPoint2.IsConnected(unitPoint3, double_0))
				{
					list6.Add(drawObject3);
					list5.Remove(drawObject3);
					unitPoint2 = unitPoint4;
					list3.Remove(drawObject3);
					num3 = -1;
				}
				else if (unitPoint2.IsConnected(unitPoint4, double_0))
				{
					drawObject3.ShapeParam.ChangeParameterOrder();
					list6.Add(drawObject3);
					list5.Remove(drawObject3);
					unitPoint2 = unitPoint3;
					list3.Remove(drawObject3);
					num3 = -1;
				}
				else if (unitPoint.IsConnected(unitPoint4, double_0))
				{
					list6.Insert(0, drawObject3);
					list5.Remove(drawObject3);
					unitPoint = unitPoint3;
					list3.Remove(drawObject3);
					num3 = -1;
				}
				else if (unitPoint.IsConnected(unitPoint3, double_0))
				{
					drawObject3.ShapeParam.ChangeParameterOrder();
					list6.Insert(0, drawObject3);
					list5.Remove(drawObject3);
					unitPoint = unitPoint4;
					list3.Remove(drawObject3);
					num3 = -1;
				}
			}
			for (int num4 = 0; num4 < list6.Count; num4++)
			{
				IDrawObject drawObject4 = list6[num4];
				if (drawObject4.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveParameter curveParameter = (CurveParameter)drawObject4.ShapeParam;
					if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
					{
						curveParameter.ChangeParameterOrder();
					}
					string id2 = list6[num4].Id;
					OperationInfo operationMode2 = list6[num4].OperationMode;
					list6[num4] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
					list6[num4].Id = id2;
					list6[num4].OperationMode = operationMode2;
				}
			}
			list.Add(CloseShapeTool.CreateCloseShapeFromShapes(list6));
			list6.Clear();
		}
		return list;
	}

	public List<CAMShapeTool> OpenCamShapesWithOutLead(string string_0)
	{
		List<IDrawObject> list = Open(string_0);
		Configuration configuration = Configuration.GetConfiguration();
		List<CloseShapeTool> connectedShapes = GetConnectedShapes(list, configuration.ToleranceValue);
		if (connectedShapes.Count == 0)
		{
			return new List<CAMShapeTool>();
		}
		List<CloseShapeTool> openShapes = OpenShapeHelper.GetOpenShapes(list.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).ToList());
		List<CloseShapeTool> markingShapes = MarkingHelper.GetMarkingShapes(list.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking).ToList());
		connectedShapes.AddRange(openShapes);
		connectedShapes.AddRange(markingShapes);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		List<CloseShapeTool> list3 = connectedShapes.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingArea).ToList();
		int num;
		for (num = 0; num < list3.Count; num++)
		{
			List<CloseShapeTool> list4 = new List<CloseShapeTool>();
			CloseShapeTool closeShapeTool = list3[num];
			list4.Add(closeShapeTool);
			for (int num2 = num + 1; num2 < list3.Count; num2++)
			{
				CloseShapeTool closeShapeTool2 = list3[num2];
				if (closeShapeTool.CurrentLocation.IntersectsWith(closeShapeTool2.CurrentLocation) && (closeShapeTool.BoundingBox.Contains(closeShapeTool2.BoundingBox) || closeShapeTool2.BoundingBox.Contains(closeShapeTool.BoundingBox) || closeShapeTool2.OperationMode.Mode != CommonEnums.eOperationMode.Cutting))
				{
					list4.Add(closeShapeTool2);
					list3.RemoveAt(num2);
					num2--;
				}
			}
			list3.RemoveAt(num);
			num--;
			if (list4.Count > 0)
			{
				List<CAMShapeTool> list5 = method_3(list4.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).ToList());
				if (list5.Count > 0)
				{
					foreach (CAMShapeTool item in list5.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingArea))
					{
						List<CloseShapeTool> list6 = list4.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking).ToList();
						foreach (CloseShapeTool item2 in list6)
						{
							if (item.BoundingBox.Contains(item2.BoundingBox))
							{
								list4.Remove(item2);
								item.CAMShapeParam.MarkingShapes.Add(item2);
							}
						}
						List<CloseShapeTool> list7 = list4.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).ToList();
						foreach (CloseShapeTool item3 in list7)
						{
							if (item.BoundingBox.Contains(item3.BoundingBox))
							{
								list4.Remove(item3);
								item.CAMShapeParam.OpenShapes.Add(item3);
							}
						}
						list2.Add(item);
					}
					IEnumerable<CloseShapeTool> collection = list4.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking);
					IEnumerable<CloseShapeTool> collection2 = list4.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape);
					list2.Last().CAMShapeParam.MarkingShapes.AddRange(collection);
					list2.Last().CAMShapeParam.OpenShapes.AddRange(collection2);
				}
			}
		}
		return list2;
	}

	private List<CAMShapeTool> method_3(List<CloseShapeTool> list_0)
	{
		List<List<CloseShapeTool>> list = new List<List<CloseShapeTool>>();
		List<CloseShapeTool> list2 = list_0.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingBox.Area()).ToList();
		while (list2.Count > 0)
		{
			CloseShapeTool closeShapeTool = list2[0];
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			list3.Add(closeShapeTool);
			List<CloseShapeTool> list4 = list3;
			list2.RemoveAt(0);
			List<CloseShapeTool> list5 = new List<CloseShapeTool>();
			for (int num = 0; num < list2.Count; num++)
			{
				CloseShapeTool closeShapeTool2 = list2[num];
				if (!closeShapeTool.IsPointInside(closeShapeTool2.CloseShapeParam.Points[0]))
				{
					list5.Add(closeShapeTool2);
					continue;
				}
				list4.Add(closeShapeTool2);
				list2.RemoveAt(num);
				int num2;
				for (num2 = 0; num2 < list2.Count; num2++)
				{
					CloseShapeTool closeShapeTool3 = list2[num2];
					if (closeShapeTool2.IsPointInside(closeShapeTool3.CloseShapeParam.Points[0]))
					{
						list5.Add(closeShapeTool3);
					}
					else
					{
						list4.Add(closeShapeTool3);
					}
					list2.RemoveAt(num2);
					num2--;
				}
				num--;
			}
			list.Add(list4);
			list2 = list5;
		}
		List<CAMShapeTool> list6 = new List<CAMShapeTool>();
		foreach (List<CloseShapeTool> item in list)
		{
			CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(item.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList());
			if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
			{
				list6.Add(cAMShapeTool);
			}
		}
		return list6;
	}

	private static void smethod_11(Document document_0)
	{
		Table table = new Table("STYLE");
		table.AddTableEntry(new Style("SerifStyle", bool_0: false, 0.0, 1.0, 0.0, bool_1: false, bool_2: false, 0.0, "Microsoft Sans Serif"));
		Tables tables = new Tables();
		tables.addTable(table);
		document_0.SetTables(tables);
	}

	private static string smethod_12(Tables tables_0, string string_0)
	{
		foreach (Table item in tables_0.method_12())
		{
			foreach (TableEntry item2 in item.method_12())
			{
				if (!(item2.Name == string_0))
				{
					continue;
				}
				for (int i = 0; i < item2.method_11(); i++)
				{
					string text = item2.method_8(i).code.ToString();
					if (text == "3")
					{
						return Convert.ToString(item2.method_8(i).data).Trim();
					}
				}
			}
		}
		return string.Empty;
	}

	public static IDrawObject ConvertDimensionMTextToText(Entity entity_0)
	{
		MText mText = entity_0 as MText;
		string textString = mText.TextString;
		if (string.IsNullOrEmpty(textString))
		{
			return null;
		}
		textString = Common.DecodeEncodedNonAsciiCharacters(textString);
		UnitPoint p = new UnitPoint(mText.X, mText.Y);
		short attachmentPoint = mText.AttachmentPoint;
		TextParameter textParameter = new TextParameter(p, textString);
		textParameter.Angle = mText.Angle;
		textParameter.FontSize = DipHelper.PtToDip(mText.Height * CommonConstants.MMScan);
		TextParameter textParameter2 = textParameter;
		switch (attachmentPoint)
		{
		case 5:
			textParameter2.ShiftFirstPointToMidpoint();
			break;
		default:
			return null;
		case 1:
			break;
		}
		return ShapeFactory.CreateShape(CommonEnums.eShape.Text, textParameter2, mText.Color);
	}

	public static IDrawObject DrawDimensionTextDxf(Entity entity_0, Tables tables_0, bool bool_0)
	{
		Text text = entity_0 as Text;
		string textString = text.TextString;
		if (string.IsNullOrEmpty(textString))
		{
			return null;
		}
		double num = text.Height;
		if (bool_0)
		{
			num *= 0.75;
		}
		UnitPoint unitPoint_ = new UnitPoint(text.X, text.Y);
		UnitPoint unitPoint = new UnitPoint(text.SecondAlignmentX, text.SecondAlignmentY);
		if (text.HorizontalAlignment != 0 || text.VerticalAlignment != 0)
		{
			unitPoint_ = unitPoint;
		}
		unitPoint_ = OCSToWCSUtil.ConvertOCSToWCS(unitPoint_, text.ExtrusionX, text.ExtrusionY, text.ExtrusionZ);
		double x = OCSToWCSUtil.ConvertOCSToWCS(new UnitPoint(text.Angle, 0.0), text.ExtrusionX, text.ExtrusionY, text.ExtrusionZ).X;
		TextParameter textParameter = new TextParameter(unitPoint_, Common.DecodeEncodedNonAsciiCharacters(textString));
		textParameter.Angle = x;
		textParameter.FontSize = num;
		TextParameter textParameter2 = textParameter;
		if (!string.IsNullOrEmpty(text.StyleName))
		{
			string text2 = smethod_12(tables_0, text.StyleName);
			if (!string.IsNullOrEmpty(text2))
			{
				textParameter2.TextFont = new CadFont(text2.Replace(".ttf", string.Empty), (float)num);
			}
		}
		if (!bool_0)
		{
			textParameter2.ShiftFirstPointToFourthPoint();
		}
		return ShapeFactory.CreateShape(CommonEnums.eShape.Text, textParameter2, text.Color);
	}

	[CompilerGenerated]
	private static bool smethod_13(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Spline && idrawObject_0.ObjectType != CommonEnums.eShape.JoinTool && idrawObject_0.ObjectType != CommonEnums.eShape.Ellipse)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.Dimension;
		}
		return true;
	}

	[CompilerGenerated]
	private static void smethod_14(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static void smethod_15(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static bool smethod_16(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension)
		{
			return idrawObject_0.ObjectType != CommonEnums.eShape.ErrorTool;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_17(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static bool smethod_18(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static double smethod_19(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingArea;
	}

	[CompilerGenerated]
	private static bool smethod_20(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static double smethod_21(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingArea;
	}

	[CompilerGenerated]
	private static bool smethod_22(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_23(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static bool smethod_24(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_25(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static double smethod_26(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Area();
	}

	[CompilerGenerated]
	private static bool smethod_27(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_28(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects;
	}
}
