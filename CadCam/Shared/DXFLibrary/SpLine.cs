using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;

namespace DXFLibrary;

public class SpLine : Entity
{
	[CompilerGenerated]
	private short short_0;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private double double_1;

	[CompilerGenerated]
	private List<float> list_0;

	[CompilerGenerated]
	private List<SteelsCAM.DrawingGeometry.PointF> list_1;

	[CompilerGenerated]
	private List<float> weightList;

	[CompilerGenerated]
	private double double_2;

	[CompilerGenerated]
	private double double_3;

	[CompilerGenerated]
	private double double_4;

	public short Color
	{
		[CompilerGenerated]
		get
		{
			return short_0;
		}
		[CompilerGenerated]
		set
		{
			short_0 = value;
		}
	}

	public int Degree
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public double KnotPointCount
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

	public double ControlPointCount
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	public List<float> KnotPoints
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

	public List<SteelsCAM.DrawingGeometry.PointF> ControlPoints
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

	public List<float> Weights
	{
		[CompilerGenerated]
		get
		{
			return weightList;
		}
		[CompilerGenerated]
		set
		{
			weightList = value;
		}
	}

	public double ExtrusionX
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = value;
		}
	}

	public double ExtrusionY
	{
		[CompilerGenerated]
		get
		{
			return double_3;
		}
		[CompilerGenerated]
		set
		{
			double_3 = value;
		}
	}

	public double ExtrusionZ
	{
		[CompilerGenerated]
		get
		{
			return double_4;
		}
		[CompilerGenerated]
		set
		{
			double_4 = value;
		}
	}

	public SpLine(short short_1, int int_1, int int_2, int int_3, List<float> list_2, List<SteelsCAM.DrawingGeometry.PointF> list_3, double double_5, double double_6, double double_7)
	{
		Color = short_1;
		Degree = int_1;
		KnotPointCount = int_2;
		ControlPointCount = int_3;
		KnotPoints = list_2;
		ControlPoints = list_3;
		Weights = new List<float>();
		ExtrusionX = double_5;
		ExtrusionY = double_6;
		ExtrusionZ = double_7;
	}

	public SpLine(double double_5, int int_1, int int_2, List<float> list_2, List<SteelsCAM.DrawingGeometry.PointF> list_3, string string_3, double double_6, double double_7, double double_8)
		: this(double_5, int_1, int_2, list_2, list_3, string_3)
	{
		method_5(new Data(210, double_6));
		method_5(new Data(220, double_7));
		method_5(new Data(230, double_8));
	}

	public SpLine(double double_5, int int_1, int int_2, List<float> list_2, List<SteelsCAM.DrawingGeometry.PointF> list_3, string string_3, List<float> weights = null)
		: base(CommonEnums.eDXFSections.SPLINE.ToString(), string_3)
	{
		dataAcceptanceList.AddRange(new int[21]
		{
			39, 10, 20, 30, 11, 21, 31, 210, 220, 230,
			40, 41, 42, 43, 44, 70, 71, 72, 73, 74,
			100
		});
		data.Add(new Data(100, "AcDbSpline"));
		data.Add(new Data(70, 4));
		data.Add(new Data(71, double_5));
		Weights = weights == null ? new List<float>() : new List<float>(weights);
		if (Weights.Count != 0 && Weights.Count != list_3.Count)
		{
			throw new ArgumentException("A SPLINE weight must be provided for every control point.", nameof(weights));
		}
		if (Weights.Exists(weight => !float.IsFinite(weight) || weight <= 0f))
		{
			throw new ArgumentException("SPLINE weights must be finite positive numbers.", nameof(weights));
		}
		if (Weights.Count == 0)
		{
			Weights.AddRange(new float[list_3.Count]);
			for (int i = 0; i < Weights.Count; i++)
			{
				Weights[i] = 1f;
			}
		}
		for (int i = 0; i < list_2.Count; i++)
		{
			AddData(40, list_2[i]);
		}
		for (int j = 0; j < list_3.Count; j++)
		{
			SteelsCAM.DrawingGeometry.PointF pointF = list_3[j];
			AddData(41, Weights[j]);
			AddData(10, pointF.X);
			AddData(20, pointF.Y);
			AddData(30, 0.0);
		}
	}

	public static SpLine DxfSpLineReadEx(Reader reader_0)
	{
		List<SteelsCAM.DrawingGeometry.PointF> list = new List<SteelsCAM.DrawingGeometry.PointF>();
		List<float> list2 = new List<float>();
		List<float> weights = new List<float>();
		string string_ = string.Empty;
		double double_ = 0.0;
		int int_ = 0;
		int int_2 = 0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 1.0;
		while (true)
		{
			if (!Regex.IsMatch(reader_0.CurrentLineString, "^\\d*$") || !Enum.IsDefined(typeof(CommonEnums.eDXFCodes), Convert.ToInt32(reader_0.CurrentLineString)))
			{
				if (reader_0.IsExtendedData())
				{
					reader_0.IncreaseCurrentLineNumberBy2();
					continue;
				}
				if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
				{
					break;
				}
				reader_0.IncreaseCurrentLineNumberBy1();
				continue;
			}
			switch (reader_0.CurrentLineString)
			{
			case "8":
			{
				string layerName = reader_0.GetLayerName();
				if (layerName != string.Empty)
				{
					string_ = layerName;
				}
				else
				{
					reader_0.IncreaseCurrentLineNumberBy1();
				}
				goto IL_037a;
			}
			case "210":
				reader_0.IncreaseCurrentLineNumberBy1();
				double_2 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_037a;
			case "220":
				reader_0.IncreaseCurrentLineNumberBy1();
				double_3 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_037a;
			case "230":
				reader_0.IncreaseCurrentLineNumberBy1();
				double_4 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_037a;
			case "70":
			case "71":
				reader_0.IncreaseCurrentLineNumberBy1();
				double_ = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_037a;
			case "72":
				reader_0.IncreaseCurrentLineNumberBy1();
				int_ = reader_0.CurrentLineString.ConvertToInt32Safe();
				goto IL_037a;
			case "73":
				reader_0.IncreaseCurrentLineNumberBy1();
				int_2 = reader_0.CurrentLineString.ConvertToInt32Safe();
				goto IL_037a;
			case "74":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_037a;
			case "41":
				reader_0.IncreaseCurrentLineNumberBy1();
				weights.Add(ReadWeight(reader_0.CurrentLineString));
				goto IL_037a;
			case "42":
			case "43":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_037a;
			case "62":
				if (reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.COLOR_62)))
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					Convert.ToInt16(reader_0.CurrentLineString);
				}
				else
				{
					reader_0.IncreaseCurrentLineNumberBy1();
				}
				goto IL_037a;
			case "5":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_037a;
			case "6":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_037a;
			case "40":
				reader_0.IncreaseCurrentLineNumberBy1();
				list2.Add(reader_0.CurrentLineString.ConvertToSingleSafe());
				goto IL_037a;
			case "10":
			{
				System.Drawing.PointF startXY = reader_0.GetStartXY();
						SteelsCAM.DrawingGeometry.PointF empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!empty.IsEmpty)
				{
					list.Add(empty);
				}
				break;
			}
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_037a;
			case "0":
				{
					return CreateReadSpline(double_, int_, int_2, list2, list, weights, string_, double_2, double_3, double_4);
				}
				IL_037a:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in SpLine...");
	}

	public static SpLine DxfSpLineRead(Reader reader_0)
	{
		short short_ = 0;
		int int_ = 0;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 1.0;
		int int_2 = 0;
		int int_3 = 0;
		List<SteelsCAM.DrawingGeometry.PointF> list = new List<SteelsCAM.DrawingGeometry.PointF>();
		List<float> list2 = new List<float>();
		List<float> weights = new List<float>();
		while (true)
		{
			if (!Expressions.NumericRegex.IsMatch(reader_0.CurrentLineString) || !Enum.IsDefined(typeof(CommonEnums.eDXFCodes), Convert.ToInt32(reader_0.CurrentLineString)))
			{
				if (reader_0.IsExtendedData())
				{
					reader_0.IncreaseCurrentLineNumberBy2();
					continue;
				}
				if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
				{
					break;
				}
				reader_0.IncreaseCurrentLineNumberBy1();
				continue;
			}
			switch (reader_0.CurrentLineString)
			{
			case "8":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0349;
			case "210":
				reader_0.IncreaseCurrentLineNumberBy1();
				double_ = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_0349;
			case "220":
				reader_0.IncreaseCurrentLineNumberBy1();
				double_2 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_0349;
			case "230":
				reader_0.IncreaseCurrentLineNumberBy1();
				double_3 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_0349;
			case "70":
			case "71":
				reader_0.IncreaseCurrentLineNumberBy1();
				int_ = reader_0.CurrentLineString.ConvertToInt32Safe();
				goto IL_0349;
			case "72":
				reader_0.IncreaseCurrentLineNumberBy1();
				int_2 = reader_0.CurrentLineString.ConvertToInt32Safe();
				goto IL_0349;
			case "73":
				reader_0.IncreaseCurrentLineNumberBy1();
				int_3 = reader_0.CurrentLineString.ConvertToInt32Safe();
				goto IL_0349;
			case "74":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0349;
			case "41":
				reader_0.IncreaseCurrentLineNumberBy1();
				weights.Add(ReadWeight(reader_0.CurrentLineString));
				goto IL_0349;
			case "42":
			case "43":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0349;
			case "62":
				if (reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.COLOR_62)))
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					short_ = Convert.ToInt16(reader_0.CurrentLineString);
				}
				else
				{
					reader_0.IncreaseCurrentLineNumberBy1();
				}
				goto IL_0349;
			case "5":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0349;
			case "6":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0349;
			case "40":
				reader_0.IncreaseCurrentLineNumberBy1();
				list2.Add(reader_0.CurrentLineString.ConvertToSingleSafe());
				goto IL_0349;
			case "10":
			{
				System.Drawing.PointF startXY = reader_0.GetStartXY();
				SteelsCAM.DrawingGeometry.PointF item = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!item.IsEmpty)
				{
					list.Add(item);
				}
				break;
			}
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0349;
			case "0":
				{
					if (weights.Count != 0 && weights.Count != list.Count)
					{
						throw new InvalidDataException($"SPLINE at line {reader_0.FileLineNumber} contains {weights.Count} weights for {list.Count} control points.");
					}
					var spline = new SpLine(short_, int_, int_2, int_3, list2, list, double_, double_2, double_3)
					{
						Weights = weights
					};
					return spline;
				}
				IL_0349:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in SpLine...");
	}

	private static SpLine CreateReadSpline(double degree, int knotCount, int controlPointCount, List<float> knots, List<SteelsCAM.DrawingGeometry.PointF> controlPoints, List<float> weights, string layer, double extrusionX, double extrusionY, double extrusionZ)
	{
		if (weights.Count != 0 && weights.Count != controlPoints.Count)
		{
			throw new InvalidDataException($"SPLINE contains {weights.Count} weights for {controlPoints.Count} control points.");
		}
		var spline = new SpLine(degree, knotCount, controlPointCount, knots, controlPoints, layer, extrusionX, extrusionY, extrusionZ)
		{
			Weights = weights
		};
		return spline;
	}

	private static float ReadWeight(string value)
	{
		float weight = value.ConvertToSingleSafe();
		if (!float.IsFinite(weight) || weight <= 0f)
		{
			throw new InvalidDataException($"SPLINE weight '{value}' must be a finite positive number.");
		}
		return weight;
	}
}
