using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAMHelper;
using Vector2 = System.Numerics.Vector2;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class EllipseToArcsHelper
{
	private class Class1265
	{
		[CompilerGenerated]
		private Vector2 vector2_0;

		[CompilerGenerated]
		private float float_0;

		public Vector2 Vector2_0
		{
			[CompilerGenerated]
			get
			{
				return vector2_0;
			}
			[CompilerGenerated]
			set
			{
				vector2_0 = value;
			}
		}

		public float Single_0
		{
			[CompilerGenerated]
			get
			{
				return float_0;
			}
			[CompilerGenerated]
			set
			{
				float_0 = value;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1266
	{
		public UnitPoint unitPoint_0;

		public double double_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_0);
			idrawObject_0.RotateShape(double_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private static Func<LineTool, IDrawObject> func_0;

	[CompilerGenerated]
	private static Func<LineTool, IDrawObject> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_2;

	private static List<IDrawObject> smethod_0(EllipseTool ellipseTool_0)
	{
		List<LineTool> source = PolylineHelper.DividePolyLineToLines(ellipseTool_0.GetPolyLine());
		return ((IEnumerable<LineTool>)source).Select((Func<LineTool, IDrawObject>)((LineTool lineTool_0) => lineTool_0)).ToList();
	}

	private static List<IDrawObject> ConvertToArcs(EllipseTool ellipseTool_0)
	{
		double num = 0.1;
		List<UnitPoint> list_ = ellipseTool_0.GetPolylinePoints(isAllPoints: true).ToList();
		List<UnitPoint> list = DouglasPeucker.DouglasPeuckerReduction(list_, num);
		if (num > 0.0)
		{
			return Class202.smethod_1(list);
		}
		List<IDrawObject> list2 = new List<IDrawObject>();
		for (int i = 0; i < list.Count - 1; i++)
		{
			list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list[i], list[i + 1], isGenerated: false)));
		}
		return list2;
	}

	public static List<IDrawObject> ExplodeToArcs(EllipseTool ellipseTool_0)
	{
		EllipseParameter ellipseParam = ellipseTool_0.EllipseParam;
		int num = Configuration.GetConfiguration().RotationAngle.ConvertToInt32Safe();
		Vector2[] vector2_ = new Vector2[num + 1];
		Vector2[] vector2_2 = new Vector2[num];
		float[] float_ = new float[num];
		float float_2 = (float)ellipseParam.XRadius;
		float float_3 = (float)ellipseParam.YRadius;
		List<IDrawObject> list = new List<IDrawObject>();
		List<IDrawObject> list2;
		if (smethod_7(float_2, float_3, num, ref vector2_, ref vector2_2, ref float_))
		{
			for (int i = 0; i < num; i++)
			{
				IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(new UnitPoint(vector2_2[i].X, vector2_2[i].Y), A1: new UnitPoint(vector2_[i].X, vector2_[i].Y), A2: new UnitPoint(vector2_[i + 1].X, vector2_[i + 1].Y), R1: float_[i], dir: CommonEnums.eArc3PDirection.kCCW));
				list.Add(item);
			}
			UnitPoint unitPoint_0 = ellipseParam.CenterPoint;
			double double_0 = ellipseParam.Angle;
			list2 = smethod_1(list);
			list2.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.Move(unitPoint_0);
				idrawObject_0.RotateShape(double_0, unitPoint_0);
			});
		}
		else
		{
			list2 = ((IEnumerable<LineTool>)PolylineHelper.DividePolyLineToLines(ellipseTool_0.GetPolyLine())).Select((Func<LineTool, IDrawObject>)((LineTool lineTool_0) => lineTool_0)).ToList();
		}
		return list2;
	}

	private static List<IDrawObject> smethod_1(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = smethod_2(list_0, CommonEnums.eFlipType.YFlip);
		list.InsertRange(0, list_0);
		List<IDrawObject> list2 = smethod_2(list, CommonEnums.eFlipType.XFlip);
		list2.InsertRange(0, list);
		return list2;
	}

	private static List<IDrawObject> smethod_2(List<IDrawObject> list_0, CommonEnums.eFlipType eFlipType_0)
	{
		List<IDrawObject> list = list_0.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
		smethod_3(list, eFlipType_0);
		return list;
	}

	private static void smethod_3(List<IDrawObject> list_0, CommonEnums.eFlipType eFlipType_0)
	{
		double double_ = 0.0;
		MirrorHelper.MirrorDrawingObjects(double_, list_0, eFlipType_0);
	}

	private static bool smethod_6(Vector2 vector2_0, Vector2 vector2_1, Vector2 vector2_2, Class1265 class1265_0)
	{
		Vector2 vector = vector2_0 - vector2_2;
		Vector2 vector2 = vector2_1 - vector2_2;
		float num = Vector2.Dot(vector, vector);
		float num2 = Vector2.Dot(vector, vector2);
		float num3 = Vector2.Dot(vector2, vector2);
		float num4 = num * num3 - num2 * num2;
		if (num4 != 0f)
		{
			float num5 = 0.5f / num4;
			float num6 = num5 * num3 * (num - num2);
			float num7 = num5 * num * (num3 - num2);
			Vector2 vector3 = Vector2.Multiply(vector, num6) + Vector2.Multiply(vector2, num7);
			class1265_0.Vector2_0 = vector2_2 + vector3;
			class1265_0.Single_0 = vector3.Length();
			return true;
		}
		return false;
	}

	private static bool smethod_7(float float_0, float float_1, int int_0, ref Vector2[] vector2_0, ref Vector2[] vector2_1, ref float[] float_2)
	{
		if (int_0 >= 2 && float_0 != float_1)
		{
			float num = float_0 * float_0;
			float num2 = float_1 * float_1;
			float num3 = float_0 * float_1;
			float num4 = 1f / (num2 - num);
			ref Vector2 reference = ref vector2_0[0];
			reference = new Vector2(float_0, 0f);
			ref Vector2 reference2 = ref vector2_0[int_0];
			reference2 = new Vector2(0f, float_1);
			float num5 = float_0 / num2;
			float num6 = float_1 / num;
			float num7 = 1f / (float)int_0;
			for (int i = 1; i < int_0; i++)
			{
				float num8 = (float)i * num7;
				float num9 = 1f - num8;
				float num10 = num9 * num5 + num8 * num6;
				float num11 = (float)Math.Pow(num3 / num10, 2.0 / 3.0);
				float x = (float)((double)float_0 * Math.Sqrt(Math.Abs((num11 - num) * num4)));
				float y = (float)((double)float_1 * Math.Sqrt(Math.Abs((num11 - num2) * num4)));
				ref Vector2 reference3 = ref vector2_0[i];
				reference3 = new Vector2(x, y);
			}
			Class1265 @class = new Class1265();
			Vector2 vector2_2 = vector2_0[0];
			Vector2 vector2_3 = vector2_0[1];
			if (!smethod_6(new Vector2(vector2_3.X, 0f - vector2_3.Y), vector2_2, vector2_3, @class))
			{
				return false;
			}
			ref Vector2 reference4 = ref vector2_1[0];
			reference4 = @class.Vector2_0;
			float_2[0] = @class.Single_0;
			int num12 = int_0 - 1;
			Vector2 vector2_4 = vector2_0[num12];
			Vector2 vector2_5 = vector2_0[int_0];
			if (!smethod_6(new Vector2(0f - vector2_4.X, vector2_4.Y), vector2_5, vector2_4, @class))
			{
				return false;
			}
			ref Vector2 reference5 = ref vector2_1[num12];
			reference5 = @class.Vector2_0;
			float_2[num12] = @class.Single_0;
			int num13 = 0;
			int num14 = 1;
			int num15 = 2;
			while (num14 < num12)
			{
				smethod_6(vector2_0[num13], vector2_0[num14], vector2_0[num15], @class);
				ref Vector2 reference6 = ref vector2_1[num14];
				reference6 = @class.Vector2_0;
				float_2[num14] = @class.Single_0;
				num13++;
				num14++;
				num15++;
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_8(LineTool lineTool_0)
	{
		return lineTool_0;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_9(LineTool lineTool_0)
	{
		return lineTool_0;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_10(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}
}
