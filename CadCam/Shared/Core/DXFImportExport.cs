using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.ShapeHelpers;
using DXFLibrary;

namespace SteelsCAM.CadCam;

[Obsolete("Obsolated ImportExportDXF. Use Extended version")]
public class DXFImportExport : Interface0
{
	[CompilerGenerated]
	private CancellationToken cancellationToken_0;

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

	public bool Save(List<IDrawObject> lstObjects, string FileName)
	{
		try
		{
			string path = ((!FileName.ToUpper().EndsWith(".DXF")) ? (FileName + ".DXF") : (FileName.Substring(0, FileName.Length - 3) + "DXF"));
			Document document = Writer.CreateR12Document();
			foreach (IDrawObject lstObject in lstObjects)
			{
				document.add(lstObject.GetDXFEntity());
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

	private void method_0(Document document_0)
	{
		Blocks blocks = new Blocks();
		blocks.addBlock(new Block());
		document_0.SetBlocks(blocks);
	}

	public List<IDrawObject> Open(string FileName)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		Reader reader = new Reader();
		try
		{
			reader.Initialize(FileName);
			reader.ReadDXF();
			foreach (Entity item in reader.D.getEntities().method_12())
			{
				if (item == null)
				{
					continue;
				}
				IDrawObject drawObject = null;
				string value = item.ToString().Replace("DXFLibrary.", string.Empty);
				switch ((CommonEnums.eDXFSections)Enum.Parse(typeof(CommonEnums.eDXFSections), value, ignoreCase: true))
				{
				case CommonEnums.eDXFSections.LINE:
					drawObject = DrawLineDXF(item);
					break;
				case CommonEnums.eDXFSections.ARC:
					drawObject = DrawArcDXF(item);
					break;
				case CommonEnums.eDXFSections.CIRCLE:
					drawObject = DrawCircleDXF(item);
					break;
				case CommonEnums.eDXFSections.ELLIPSE:
					drawObject = DrawEllipseDxf(item);
					break;
				case CommonEnums.eDXFSections.POLYLINE:
				{
					List<IDrawObject> list2 = DrawPolyLineDxf(item);
					foreach (IDrawObject item2 in list2)
					{
						item2.IsSelected = false;
						list.Add(item2);
					}
					break;
				}
				case CommonEnums.eDXFSections.LWPOLYLINE:
				{
					List<IDrawObject> list_ = DrawLWPolyLineDxfNew(item);
					list_ = smethod_1(list_);
					foreach (IDrawObject item3 in list_)
					{
						item3.IsSelected = false;
						list.Add(item3);
					}
					break;
				}
				case CommonEnums.eDXFSections.TEXT:
					drawObject = DrawTextDxf(item);
					break;
				}
				if (drawObject != null)
				{
					drawObject.IsSelected = false;
					list.Add(drawObject);
				}
			}
			return list;
		}
		finally
		{
			reader.CloseFile();
		}
	}

	private static List<IDrawObject> smethod_1(List<IDrawObject> list_0)
	{
		PolyLineParameter polyLineParameter = null;
		List<IDrawObject> list = new List<IDrawObject>();
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			IDrawObject drawObject = list_0[i];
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
						list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, polyLineParameter));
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
					list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, polyLineParameter));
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

	public List<IDrawObject> Open(string[] FileName)
	{
		throw new Exception("The method or operation is not implemented.");
	}

	public static IDrawObject DrawLineDXF(Entity entity_0)
	{
		UnitPoint p = default;
		UnitPoint p2 = default;
		for (int i = 0; i < entity_0.method_11(); i++)
		{
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), entity_0.method_8(i).code.ToString()))
			{
			case CommonEnums.eDXFCodes.Y_20:
				p.Y = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.Y_21:
				p2.Y = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.X_10:
				p.X = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.X_11:
				p2.X = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			}
		}
		return ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2));
	}

	public static IDrawObject DrawArcDXF(Entity entity_0)
	{
		UnitPoint c = default;
		double sAngle = 0.0;
		double eAngle = 0.0;
		double r = 0.0;
		for (int i = 0; i < entity_0.method_11(); i++)
		{
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), entity_0.method_8(i).code.ToString()))
			{
			case CommonEnums.eDXFCodes.Y_20:
				c.Y = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.X_10:
				c.X = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.START_ANGLE_50:
				sAngle = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.END_ANGLE_51:
				eAngle = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.RADIUS_40:
				r = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			}
		}
		ArcParameter shapeParam = new ArcParameter(c, r, sAngle, eAngle);
		return ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam);
	}

	public static IDrawObject DrawCircleDXF(Entity entity_0)
	{
		UnitPoint p = default;
		double r = 0.0;
		for (int i = 0; i < entity_0.method_11(); i++)
		{
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), entity_0.method_8(i).code.ToString()))
			{
			case CommonEnums.eDXFCodes.RADIUS_40:
				r = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.Y_20:
				p.Y = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.X_10:
				p.X = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			}
		}
		return ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(p, r));
	}

	public static List<IDrawObject> DrawPolyLineDxf(Entity entity_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		List<IDrawObject> list2 = new List<IDrawObject>();
		short num = 0;
		PolyLine polyLine = (PolyLine)entity_0;
		int num2 = ((polyLine.method_3(polyLine.method_4() - 1).data_0.data.ToString().ToUpper() == "SEQEND") ? (polyLine.method_4() - 2) : (polyLine.method_4() - 1));
		int num3 = 0;
		IDrawObject drawObject;
		while (true)
		{
			if (num3 <= num2)
			{
				Element element = entity_0.method_3(num3);
				if (num == num2)
				{
					if (polyLine.PolyLineFlag != 1)
					{
						break;
					}
					num = -1;
				}
				UnitPoint unitPoint = smethod_4(element);
				double num4 = Convert.ToDouble(element.method_10(42).data);
				Element element_ = entity_0.method_3(num + 1);
				UnitPoint unitPoint2 = smethod_4(element_);
				if (num4.CompareTo(double.NaN) == 1)
				{
					if (num4 != 0.0)
					{
						drawObject = smethod_2(list);
						list.Clear();
						if (drawObject != null)
						{
							list2.Add(drawObject);
						}
						double double_ = 4.0 * Math.Atan(num4);
						double num5 = Math.Sqrt(Math.Pow(Math.Abs(unitPoint.X - unitPoint2.X), 2.0) + Math.Pow(Math.Abs(unitPoint.Y - unitPoint2.Y), 2.0));
						double num6 = num5 / 2.0 * num4;
						double value = (Math.Pow(num5 / 2.0, 2.0) + Math.Pow(num6, 2.0)) / (2.0 * num6);
						value = Math.Abs(value);
						UnitPoint unitPoint3 = smethod_3(unitPoint, unitPoint2, num4, value, double_);
						double sAngle;
						double eAngle;
						if (num4 > 0.0)
						{
							sAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint, 0.0));
							eAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint2, 0.0));
						}
						else
						{
							sAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint2, 0.0));
							eAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint, 0.0));
						}
						IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(unitPoint3, value, sAngle, eAngle));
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
				num3++;
				continue;
			}
			drawObject = smethod_2(list);
			list.Clear();
			if (drawObject != null)
			{
				list2.Add(drawObject);
			}
			return list2;
		}
		drawObject = smethod_2(list);
		list.Clear();
		if (drawObject != null)
		{
			list2.Add(drawObject);
		}
		return list2;
	}

	private static IDrawObject smethod_2(List<UnitPoint> list_0)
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
		return ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, shapeParam);
	}

	public static IDrawObject DrawLWPolyLineDxf(Entity entity_0)
	{
		UnitPoint unitPoint = default;
		for (int i = 0; i < entity_0.method_11(); i++)
		{
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), entity_0.method_8(i).code.ToString()))
			{
			case CommonEnums.eDXFCodes.Y_20:
				unitPoint.Y = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.X_10:
				unitPoint.X = Convert.ToSingle(entity_0.method_8(i).data);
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
					unitPoint.Y = Convert.ToSingle(item.method_8(j).data);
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
						X = Convert.ToSingle(item.method_8(j).data)
					};
					break;
				}
			}
		}
		if (((LWPolyLine)entity_0).PolyLineFlag == 1)
		{
			polyLineParameter.PolylinePoints.Add(polyLineParameter.PolylinePoints[0]);
		}
		return ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, polyLineParameter);
	}

	public static List<IDrawObject> DrawLWPolyLineDxfNew(Entity entity_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		short num = 0;
		LWPolyLine lWPolyLine = (LWPolyLine)entity_0;
		int num2 = lWPolyLine.Bulges.Length - 1;
		int num3 = 0;
		while (true)
		{
			if (num3 <= num2)
			{
				Element element_ = entity_0.method_3(num3);
				if (num == num2)
				{
					if (lWPolyLine.PolyLineFlag != 1)
					{
						break;
					}
					num = -1;
				}
				UnitPoint unitPoint = smethod_4(element_);
				double num4 = lWPolyLine.Bulges[num3];
				Element element_2 = entity_0.method_3(num + 1);
				UnitPoint unitPoint2 = smethod_4(element_2);
				if (num4.CompareTo(double.NaN) == 1)
				{
					if (num4 != 0.0)
					{
						UnitPoint unitPoint3 = default;
						double double_ = 4.0 * Math.Atan(num4);
						double num5 = Math.Sqrt(Math.Pow(Math.Abs(unitPoint.X - unitPoint2.X), 2.0) + Math.Pow(Math.Abs(unitPoint.Y - unitPoint2.Y), 2.0));
						double num6 = num5 / 2.0 * num4;
						double value = (Math.Pow(num5 / 2.0, 2.0) + Math.Pow(num6, 2.0)) / (2.0 * num6);
						value = Math.Abs(value);
						unitPoint3 = smethod_3(unitPoint, unitPoint2, num4, value, double_);
						double sAngle;
						double eAngle;
						if (num4 > 0.0)
						{
							sAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint, 0.0));
							eAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint2, 0.0));
						}
						else
						{
							sAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint2, 0.0));
							eAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint3, unitPoint, 0.0));
						}
						IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(unitPoint3, value, sAngle, eAngle));
						list.Add(item);
					}
					else
					{
						IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint2));
						list.Add(item2);
					}
				}
				else
				{
					IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint2));
					list.Add(item3);
				}
				num++;
				num3++;
				continue;
			}
			return list;
		}
		return list;
	}

	private static UnitPoint smethod_3(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0, double double_1, double double_2)
	{
		double num = (1.0 / double_0 - double_0) / 2.0;
		double double_3 = (0.0 - (unitPoint_1.Y - unitPoint_0.Y) * num + unitPoint_0.X + unitPoint_1.X) / 2.0;
		double double_4 = ((unitPoint_1.X - unitPoint_0.X) * num + unitPoint_0.Y + unitPoint_1.Y) / 2.0;
		return new UnitPoint(double_3, double_4);
	}

	private static UnitPoint smethod_4(Element element_0)
	{
		UnitPoint result = default;
		for (int i = 0; i < element_0.method_11(); i++)
		{
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), element_0.method_8(i).code.ToString()))
			{
			case CommonEnums.eDXFCodes.Y_20:
				result.Y = Convert.ToSingle(element_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.X_10:
				result.X = Convert.ToSingle(element_0.method_8(i).data);
				break;
			}
		}
		return result;
	}

	private static double smethod_5(double double_0, double double_1, CommonEnums.eArc3PDirection eArc3PDirection_0)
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
		UnitPoint unitPoint = default;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		for (int i = 0; i < entity_0.method_11(); i++)
		{
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), entity_0.method_8(i).code.ToString()))
			{
			case CommonEnums.eDXFCodes.RADIUS_40:
				num3 = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.Y_20:
				unitPoint.Y = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.Y_21:
				num2 = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.X_10:
				unitPoint.X = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.X_11:
				num = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			}
		}
		EllipseParameter ellipseParameter = new EllipseParameter(unitPoint);
		ellipseParameter.CenterPoint = unitPoint;
		ellipseParameter.XRadius = PointHelper.Distance(new UnitPoint(num, num2), new UnitPoint(0.0, 0.0));
		ellipseParameter.YRadius = Convert.ToSingle(ellipseParameter.XRadius * num3);
		ellipseParameter.Angle = 180.0 / Math.PI * (double)Convert.ToSingle(Math.Atan(num2 / num));
		return ShapeFactory.CreateShape(CommonEnums.eShape.Ellipse, ellipseParameter);
	}

	public static IDrawObject DrawTextDxf(Entity entity_0)
	{
		UnitPoint p = default;
		string t = string.Empty;
		double angle = 0.0;
		double fontSize = 0.0;
		for (int i = 0; i < entity_0.method_11(); i++)
		{
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), entity_0.method_8(i).code.ToString()))
			{
			case CommonEnums.eDXFCodes.X_10:
				p.X = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.DEFAULT_TEXT_1:
				t = entity_0.method_8(i).data.ToString().Trim();
				break;
			case CommonEnums.eDXFCodes.START_ANGLE_50:
				angle = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.RADIUS_40:
				fontSize = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			case CommonEnums.eDXFCodes.Y_20:
				p.Y = Convert.ToSingle(entity_0.method_8(i).data);
				break;
			}
		}
		TextParameter textParameter = new TextParameter(p, t);
		textParameter.Angle = angle;
		textParameter.FontSize = fontSize;
		return ShapeFactory.CreateShape(CommonEnums.eShape.Text, textParameter);
	}
}
