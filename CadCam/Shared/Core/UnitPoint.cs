using System;
using System.ComponentModel;
using System.Xml;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[LocalizedDescription("Expand_to_see_Line_Points")]
[TypeConverter(typeof(PropertyTypeConvertor))]
[ProtoContract]
public partial struct UnitPoint
{
	[NonSerialized]
	public static UnitPoint Empty;

	[NonSerialized]
	public static UnitPoint Null;

	[ProtoMember(1)]
	private double mdblX;

	[ProtoMember(2)]
	private double mdblY;

	[NonSerialized]
	private static object IsEmptyLocker;

	[NonSerialized]
	private bool? localisEmpty;

	[NonSerialized]
	private static object IsNaNLocker;

	[NonSerialized]
	private bool? localisNaN;

	[NonSerialized]
	private static object IsNullLocker;

	[NonSerialized]
	private bool? localisNull;

	[NonSerialized]
	private static object IsZeroLocker;

	[NonSerialized]
	private bool? localisZero;

	[Browsable(false)]
	public bool IsEmpty
	{
		get
		{
			if (localisEmpty.HasValue)
			{
				return localisEmpty.Value;
			}
			lock (IsEmptyLocker)
			{
				localisEmpty = double.IsNaN(X) && double.IsNaN(Y);
				return localisEmpty.Value;
			}
		}
	}

	[Browsable(false)]
	public bool IsNaN
	{
		get
		{
			if (localisNaN.HasValue)
			{
				return localisNaN.Value;
			}
			lock (IsNaNLocker)
			{
				localisNaN = double.IsNaN(mdblX) && double.IsNaN(mdblY);
				return localisNaN.Value;
			}
		}
	}

	[Browsable(false)]
	public bool IsNull
	{
		get
		{
			if (localisNull.HasValue)
			{
				return localisNull.Value;
			}
			lock (IsNullLocker)
			{
				localisNull = double.IsPositiveInfinity(X) && double.IsPositiveInfinity(Y);
				return localisNull.Value;
			}
		}
	}

	[Browsable(false)]
	public bool IsZero
	{
		get
		{
			if (localisZero.HasValue)
			{
				return localisZero.Value;
			}
			lock (IsZeroLocker)
			{
				localisZero = X == 0.0 && Y == 0.0;
				return localisZero.Value;
			}
		}
	}

	[DisplayName("X")]
	[Bindable(true)]
	[Browsable(true)]
	[LocalizedDescription("X_point_of_line")]
	[TypeConverter(typeof(DecimalValueConverter))]
	public double X
	{
		get
		{
			return Math.Round(mdblX, 6);
		}
		set
		{
			mdblX = value;
			method_0();
		}
	}

	[DisplayName("Y")]
	[TypeConverter(typeof(DecimalValueConverter))]
	[Bindable(true)]
	[LocalizedDescription("Y_point_of_line")]
	[Browsable(true)]
	public double Y
	{
		get
		{
			return Math.Round(mdblY, 6);
		}
		set
		{
			mdblY = value;
			method_0();
		}
	}

	[Browsable(false)]
	[Bindable(true)]
	[LocalizedDisplayName("XWhole")]
	[LocalizedDescription("X_point_of_line_with_full_precision_value")]
	[TypeConverter(typeof(DecimalValueConverter))]
	public double XWhole
	{
		get
		{
			return mdblX;
		}
		set
		{
			mdblX = value;
			method_0();
		}
	}

	[Browsable(false)]
	[LocalizedDescription("Y_point_of_line_with_full_precision_value")]
	[LocalizedDisplayName("YWhole")]
	[TypeConverter(typeof(DecimalValueConverter))]
	[Bindable(true)]
	public double YWhole
	{
		get
		{
			return mdblY;
		}
		set
		{
			mdblY = value;
			method_0();
		}
	}

	[Browsable(false)]
	public PointF Point => new PointF(Math.Round(mdblX, 6), Math.Round(0.0 - mdblY, 6));

	[ProtoAfterDeserialization]
	private void method_0()
	{
		localisEmpty = null;
		localisNaN = null;
		localisNull = null;
		localisZero = null;
	}

	private void method_1()
	{
		localisEmpty = null;
	}

	private void method_2()
	{
		localisNaN = null;
	}

	private void method_3()
	{
		localisNull = null;
	}

	private void method_4()
	{
		localisZero = null;
	}

	internal void method_5()
	{
		localisEmpty = true;
	}

	internal void method_6()
	{
		localisNull = true;
	}

	public static bool operator !=(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		return !(unitPoint_0 == unitPoint_1);
	}

	public static bool operator ==(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		if (unitPoint_0.X == unitPoint_1.X)
		{
			return unitPoint_0.Y == unitPoint_1.Y;
		}
		if (unitPoint_0.IsEmpty && unitPoint_1.IsEmpty)
		{
			return true;
		}
		return false;
	}

	public static UnitPoint operator +(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		unitPoint_0.XWhole += unitPoint_1.XWhole;
		unitPoint_0.YWhole += unitPoint_1.YWhole;
		return unitPoint_0;
	}

	public static UnitPoint operator *(UnitPoint unitPoint_0, SizeF sizeF_0)
	{
		unitPoint_0.X *= sizeF_0.Width;
		unitPoint_0.Y *= sizeF_0.Height;
		return unitPoint_0;
	}

	public static UnitPoint operator *(UnitPoint unitPoint_0, double double_0)
	{
		unitPoint_0.X *= double_0;
		unitPoint_0.Y *= double_0;
		return unitPoint_0;
	}

	public static UnitPoint operator /(UnitPoint unitPoint_0, double double_0)
	{
		unitPoint_0.X /= double_0;
		unitPoint_0.Y /= double_0;
		return unitPoint_0;
	}

	public static UnitPoint operator -(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		unitPoint_0.XWhole -= unitPoint_1.XWhole;
		unitPoint_0.YWhole -= unitPoint_1.YWhole;
		return unitPoint_0;
	}

	static UnitPoint()
	{
		IsEmptyLocker = new object();
		IsNaNLocker = new object();
		IsNullLocker = new object();
		IsZeroLocker = new object();
		Empty = default;
		Empty.mdblX = double.NaN;
		Empty.mdblY = double.NaN;
		Empty.method_5();
		Null = new UnitPoint(double.PositiveInfinity, double.PositiveInfinity);
		Null.method_6();
	}

	public UnitPoint(double double_0, double double_1)
	{
		mdblX = double_0;
		mdblY = double_1;
		localisEmpty = null;
		localisNaN = null;
		localisNull = null;
		localisZero = null;
	}

	public UnitPoint(PointF pointF_0)
	{
		mdblX = pointF_0.X;
		mdblY = pointF_0.Y;
		localisEmpty = null;
		localisNaN = null;
		localisNull = null;
		localisZero = null;
	}

	public UnitPoint(UnitPoint unitPoint_0)
	{
		mdblX = unitPoint_0.XWhole;
		mdblY = unitPoint_0.YWhole;
		localisEmpty = null;
		localisNaN = null;
		localisNull = null;
		localisZero = null;
	}

	public override string ToString()
	{
		return $"{{X={XmlConvert.ToString(Math.Round(X, 6))}, Y={XmlConvert.ToString(Math.Round(Y, 6))}}}";
	}

	public override bool Equals(object obj)
	{
		if (obj is UnitPoint)
		{
			return this == (UnitPoint)obj;
		}
		return false;
	}

	public bool IsEqual(UnitPoint unitPoint_0)
	{
		return this.EqualsInPrecision4(unitPoint_0);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public string PosAsString()
	{
		return $"[{X:f4}, {Y:f4}]";
	}

	public void SetPoint(UnitPoint unitPoint_0)
	{
		mdblX = unitPoint_0.X;
		mdblY = unitPoint_0.Y;
	}

	public bool IsConnected(UnitPoint unitPoint_0)
	{
		if (unitPoint_0.XWhole == XWhole)
		{
			return unitPoint_0.YWhole == YWhole;
		}
		return false;
	}

	public bool IsConnected(UnitPoint unitPoint_0, double double_0)
	{
		return PointHelper.Distance(unitPoint_0.XWhole, unitPoint_0.YWhole, XWhole, YWhole, bool_0: true) <= double_0;
	}

	public static bool IsConnected(double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		return PointHelper.Distance(double_0, double_1, double_2, double_3, bool_0: true) <= double_4;
	}

	public bool IsConnected(UnitPoint unitPoint_0, double double_0, ref double double_1)
	{
		double_1 = PointHelper.Distance(unitPoint_0.XWhole, unitPoint_0.YWhole, XWhole, YWhole, bool_0: true);
		return double_1 <= double_0;
	}

	public static bool IsConnected(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0)
	{
		if (Math.Abs(unitPoint_0.X - unitPoint_1.X) <= double_0)
		{
			return Math.Abs(unitPoint_0.Y - unitPoint_1.Y) <= double_0;
		}
		return false;
	}

	public static bool IsConnected(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0, ref double double_1)
	{
		double num = Math.Abs(unitPoint_0.X - unitPoint_1.X);
		if (num > double_0)
		{
			return false;
		}
		double num2 = Math.Abs(unitPoint_0.Y - unitPoint_1.Y);
		if (num2 > double_0)
		{
			return false;
		}
		double_1 = num * num2;
		return true;
	}

	public static PointF[] GetPoints(UnitPoint[] unitPoint_0)
	{
		PointF[] array = new PointF[unitPoint_0.Length];
		for (int i = 0; i < unitPoint_0.Length; i++)
		{
			ref PointF reference = ref array[i];
			reference = unitPoint_0[i].Point;
		}
		return array;
	}

	public UnitPoint Substract(UnitPoint unitPoint_0)
	{
		return new UnitPoint(XWhole - unitPoint_0.XWhole, YWhole - unitPoint_0.YWhole);
	}

	public UnitPoint Add(UnitPoint unitPoint_0)
	{
		XWhole += unitPoint_0.XWhole;
		YWhole += unitPoint_0.YWhole;
		return this;
	}

	public UnitPoint Subtract(UnitPoint unitPoint_0)
	{
		XWhole -= unitPoint_0.XWhole;
		YWhole -= unitPoint_0.YWhole;
		return this;
	}

	public bool IsNullOrEmpty()
	{
		if (!IsEmpty && !IsNull)
		{
			return false;
		}
		return true;
	}

	public UnitPoint clone()
	{
		return this;
	}

	public UnitPoint normalize()
	{
		double num = length();
		XWhole /= num;
		YWhole /= num;
		return this;
	}

	public void negate()
	{
		XWhole = 0.0 - XWhole;
		YWhole = 0.0 - YWhole;
	}

	public double sqrLength()
	{
		return XWhole * XWhole + YWhole * YWhole;
	}

	public double length()
	{
		return Math.Sqrt(XWhole * XWhole + YWhole * YWhole);
	}

	public void scale(double double_0)
	{
		XWhole *= double_0;
		YWhole *= double_0;
	}

	public void add(UnitPoint unitPoint_0)
	{
		XWhole += unitPoint_0.XWhole;
		YWhole += unitPoint_0.YWhole;
	}

	public void sub(UnitPoint unitPoint_0)
	{
		XWhole -= unitPoint_0.XWhole;
		YWhole -= unitPoint_0.YWhole;
	}

	public UnitPoint diff(UnitPoint unitPoint_0)
	{
		return new UnitPoint(XWhole - unitPoint_0.XWhole, YWhole - unitPoint_0.YWhole);
	}

	public double distance(UnitPoint unitPoint_0)
	{
		double num = XWhole - unitPoint_0.XWhole;
		double num2 = YWhole - unitPoint_0.YWhole;
		return Math.Sqrt(num * num + num2 * num2);
	}

	public double dot(UnitPoint unitPoint_0)
	{
		return XWhole * unitPoint_0.XWhole + YWhole * unitPoint_0.YWhole;
	}

	public bool equals(UnitPoint unitPoint_0)
	{
		if (XWhole.EqualsInPrecision4(unitPoint_0.XWhole))
		{
			return YWhole.EqualsInPrecision4(unitPoint_0.YWhole);
		}
		return false;
	}

	public UnitPoint orthogonal()
	{
		return new UnitPoint(YWhole, 0.0 - XWhole);
	}

	public double distanceToLine(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		double num = unitPoint_1.diff(unitPoint_0).sqrLength();
		double double_ = ((XWhole - unitPoint_0.XWhole) * (unitPoint_1.XWhole - unitPoint_0.XWhole) + (YWhole - unitPoint_0.YWhole) * (unitPoint_1.YWhole - unitPoint_0.YWhole)) / num;
		UnitPoint unitPoint_2 = unitPoint_1.diff(unitPoint_0);
		unitPoint_2.scale(double_);
		UnitPoint unitPoint_3 = unitPoint_0.clone();
		unitPoint_3.add(unitPoint_2);
		return distance(unitPoint_3);
	}

}
