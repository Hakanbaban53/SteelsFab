using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class CAxisHelper
{
	[CompilerGenerated]
	private sealed class Class1203
	{
		public IDrawObject edge;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0 == edge;
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0 == edge;
		}
	}

	[CompilerGenerated]
	private sealed class Class1204
	{
		public IDrawObject edge;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0 == edge;
		}
	}

	[CompilerGenerated]
	private sealed class Class1205
	{
		public IDrawObject edge;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0 == edge;
		}
	}

	[CompilerGenerated]
	private sealed class Class1206
	{
		public List<IDrawObject> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1207
	{
		public Class1206 class1206_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1208
	{
		public Class1206 class1206_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1209
	{
		public Class1206 class1206_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}

		public bool method_1(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1210
	{
		public List<IDrawObject> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1211
	{
		public Class1210 class1210_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1212
	{
		public Class1211 class1211_0;

		public Class1210 class1210_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1213
	{
		public Class1210 class1210_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1214
	{
		public Class1213 class1213_0;

		public Class1210 class1210_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1215
	{
		public Class1210 class1210_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}

		public bool method_1(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1216
	{
		public List<IDrawObject> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1217
	{
		public Class1216 class1216_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1218
	{
		public Class1217 class1217_0;

		public Class1216 class1216_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1219
	{
		public Class1216 class1216_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1220
	{
		public Class1219 class1219_0;

		public Class1216 class1216_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1221
	{
		public Class1216 class1216_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}

		public bool method_1(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1222
	{
		public bool bool_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.IsOuterShape = !bool_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1223
	{
		public bool bool_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.IsOuterShape = !bool_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1224
	{
		public bool bool_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.IsOuterShape = !bool_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1225
	{
		public Class1224 class1224_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.Id == idrawObject_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1226
	{
		public bool bool_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.IsOuterShape = !bool_0;
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.IsOuterShape = !bool_0;
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.IsOuterShape = !bool_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1227
	{
		public List<IDrawObject> list_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.FamilyId == list_0.First().FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1228
	{
		public List<IDrawObject> list_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.FamilyId == list_0.First().FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1229
	{
		public List<IDrawObject> list_0;

		public List<IDrawObject> list_1;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.FamilyId == list_1.First().FamilyId;
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1230
	{
		public Class1229 class1229_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}

		public bool method_1(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1231
	{
		public Class1230 class1230_0;

		public Class1229 class1229_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1232
	{
		public Class1229 class1229_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1233
	{
		public List<IDrawObject> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1234
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1235
	{
		public List<IDrawObject> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1236
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}

		public bool method_1(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1237
	{
		public int int_0;
	}

	[CompilerGenerated]
	private sealed class Class1238
	{
		public Class1237 class1237_0;

		public int int_0;

		public int int_1;

		public List<IDrawObject> list_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.FamilyId == list_0[class1237_0.int_0].FamilyId;
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.FamilyId == list_0[int_0].FamilyId;
		}

		public bool method_2(IDrawObject idrawObject_0)
		{
			return idrawObject_0.FamilyId == list_0[class1237_0.int_0].FamilyId;
		}

		public bool method_3(IDrawObject idrawObject_0)
		{
			return idrawObject_0.FamilyId == list_0[int_1].FamilyId;
		}
	}

	private static bool bool_0 = true;

	private static bool bool_1 = false;

	private static CAMShapeTool camshapeTool_0 = null;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_4;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_5;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, IDrawObject>, double> func_6;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, IDrawObject>, int> func_7;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, IDrawObject>, IDrawObject> func_8;

	[CompilerGenerated]
	private static Func<IDrawObject, string> func_9;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_10;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_11;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_12;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_13;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_14;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_15;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_16;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_0;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_17;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_2;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_3;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_18;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_19;

	[CompilerGenerated]
	private static Func<int, int> func_20;

	public static List<IDrawObject> CalculateCAxis(List<IDrawObject> list_0, BevelCuttingType bevelCuttingType_0, bool bool_2, CommonEnums.eRotationDirection eRotationDirection_0, int int_0, ref bool bool_3, bool bool_4 = false, bool bool_5 = true)
	{
		bool flag = false;
		if (bool_2 && eRotationDirection_0 == CommonEnums.eRotationDirection.CCW)
		{
			flag = true;
		}
		else if (!bool_2 && eRotationDirection_0 == CommonEnums.eRotationDirection.CW)
		{
			flag = true;
		}
		bool_2 = eRotationDirection_0 == CommonEnums.eRotationDirection.CW;
		if (bool_4)
		{
			return CalculateCAxisForEdges(list_0, bevelCuttingType_0, bool_2, int_0, ref bool_3, bool_5);
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = false;
		int num6 = ((bevelCuttingType_0 != BevelCuttingType.Top) ? 1 : 0);
		if (flag)
		{
			num6 = ((bevelCuttingType_0 == BevelCuttingType.Top) ? 1 : 0);
		}
		int num7 = (bool_2 ? 2 : 3);
		num = ((num7 != 2) ? 0.0 : 360.0);
		CommonEnums.eArc3PDirection eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
		list_0 = smethod_25(bool_2, list_0);
		list_0 = smethod_26(list_0);
		List<IDrawObject> list = new List<IDrawObject>();
		bool flag5 = true;
		list = smethod_6(list_0);
		List<IDrawObject> list2 = new List<IDrawObject>();
		IDrawObject drawObject = list_0[0];
		int num8 = 0;
		while (true)
		{
			if (num8 < list_0.Count)
			{
				IDrawObject edge = list_0[num8];
				if (!flag5 || list.IsNullOrEmpty() || !list.Exists((IDrawObject idrawObject_0) => idrawObject_0 == edge))
				{
					switch (edge.ObjectType)
					{
					case CommonEnums.eShape.Curve:
					{
						flag4 = false;
						CurveTool curveTool = edge as CurveTool;
						num4 = curveTool.CurveParam.StartAngle;
						num5 = curveTool.CurveParam.EndAngle;
						eArc3PDirection = curveTool.CurveParam.Direction;
						break;
					}
					case CommonEnums.eShape.Line:
					{
						flag4 = true;
						double angle = (edge as LineTool).LineParam.Angle;
						num4 = angle;
						num5 = angle;
						num4 += (double)(180 - num6 * 180);
						num5 += (double)(180 - num6 * 180);
						if (num4 >= 359.9)
						{
							num4 -= 360.0;
						}
						num5 = num4;
						break;
					}
					case CommonEnums.eShape.Circle:
						flag4 = false;
						num4 = 0.0;
						num5 = 360.0;
						eArc3PDirection = ((eRotationDirection_0 != CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
						break;
					case CommonEnums.eShape.Arc:
					{
						flag4 = false;
						ArcTool arcTool = edge as ArcTool;
						num4 = arcTool.ArcParam.StartAngle;
						num5 = arcTool.ArcParam.EndAngle;
						eArc3PDirection = arcTool.ArcParam.Direction;
						break;
					}
					}
					if (!flag4)
					{
						if (eRotationDirection_0 == CommonEnums.eRotationDirection.CCW)
						{
							switch (eArc3PDirection)
							{
							case CommonEnums.eArc3PDirection.kCW:
								if (num5 > num4)
								{
									num4 = (num4 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
								}
								num4 += (double)(90 - num6 * 180);
								num5 += (double)(90 - num6 * 180);
								break;
							case CommonEnums.eArc3PDirection.kCCW:
								if (num5 < num4)
								{
									num5 = (num5 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
								}
								num4 += (double)(270 - num6 * 180);
								num5 += (double)(270 - num6 * 180);
								break;
							}
						}
						else
						{
							switch (eArc3PDirection)
							{
							case CommonEnums.eArc3PDirection.kCW:
								if (num5 > num4)
								{
									num4 = (num4 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
								}
								num4 += (double)(90 - num6 * 180);
								num5 += (double)(90 - num6 * 180);
								break;
							case CommonEnums.eArc3PDirection.kCCW:
								if (num5 < num4)
								{
									num5 = (num5 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
								}
								num4 -= (double)(90 - num6 * 180);
								num5 -= (double)(90 - num6 * 180);
								break;
							}
						}
						if (num4 < 0.0 && num5 < 0.0)
						{
							num4 += 360.0;
							num5 += 360.0;
						}
						if ((num4 >= 360.0 && num5 >= 360.0) || (num4 >= 267.0 && num5 >= 450.0) || (num4 >= 450.0 && num5 >= 267.0))
						{
							num4 -= 360.0;
							num5 -= 360.0;
						}
					}
					num2 = num4.Round(1);
					num3 = num5.Round(1);
					num5 -= num4;
					double value = num4 - num;
					double value2 = num4 + 360.0 - num;
					double value3 = num4 - 360.0 - num;
					if (Math.Abs(value) <= Math.Abs(value2) && Math.Abs(value) <= Math.Abs(value3))
					{
						num = num4;
					}
					else if (Math.Abs(value2) <= Math.Abs(value) && Math.Abs(value2) <= Math.Abs(value3))
					{
						num = num4 + 360.0;
					}
					else if (Math.Abs(value3) <= Math.Abs(value) && Math.Abs(value3) <= Math.Abs(value2))
					{
						num = num4 - 360.0;
					}
					num4 = num;
					if (list_0.Count == 1)
					{
						if (num4 >= -90.0 && num4 <= 450.0 && num5 >= -90.0 && num5 <= 450.0)
						{
							num2 = num4;
						}
					}
					else
					{
						num2 = num4;
					}
					num = num4 + num5;
					num5 = num;
					if (list_0.Count == 1)
					{
						if (num4 >= -90.0 && num4 <= 450.0 && num5 >= -90.0 && num5 <= 450.0)
						{
							num3 = num5;
							num2 = num4;
						}
					}
					else
					{
						num3 = num5;
					}
					bool flag6;
					if ((flag6 = smethod_2(num2, num3)) && !flag4 && !list2.Exists((IDrawObject idrawObject_0) => idrawObject_0 == edge) && edge.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
					{
						switch (edge.ObjectType)
						{
						case CommonEnums.eShape.Curve:
						{
							CurveTool curveTool2 = edge as CurveTool;
							List<CurveTool> list4 = ArcHelper.BreakCurveAtBisectionalAngle(curveTool2);
							if (list4 != null)
							{
								list_0.InsertRange(num8, list4);
								list_0.Remove(curveTool2);
								list2.AddRange(list4);
								num8 = -1;
								num = ((num7 != 2) ? 0.0 : 360.0);
								if (drawObject == edge)
								{
									drawObject = list4.First();
								}
								goto IL_07f8;
							}
							break;
						}
						case CommonEnums.eShape.Arc:
						{
							ArcTool arcTool2 = edge as ArcTool;
							List<ArcTool> list3 = ArcHelper.BreakArcAtBisectionalAngle(arcTool2);
							if (list3 != null)
							{
								list_0.InsertRange(num8, list3);
								list_0.Remove(arcTool2);
								list2.AddRange(list3);
								num8 = -1;
								num = ((num7 != 2) ? 0.0 : 360.0);
								if (drawObject == edge)
								{
									drawObject = list3.First();
								}
								goto IL_07f8;
							}
							break;
						}
						}
					}
					if (!bool_5 && flag6)
					{
						edge.ShapeParam.Bevel.CAxisStartAngle = num2.Round(1);
						edge.ShapeParam.Bevel.CAxisEndAngle = num3.Round(1);
						bool_3 = true;
						return list_0;
					}
					if (bool_5 && flag6)
					{
						if (flag2)
						{
							flag2 = false;
						}
						else if (list_0[0] == drawObject)
						{
							break;
						}
						if (flag3)
						{
							num = ((num7 != 2) ? 0.0 : 360.0);
							List<IDrawObject> list5 = smethod_4(list_0);
							list_0 = list5;
							num8 = -1;
							goto IL_07f8;
						}
					}
					edge.ShapeParam.Bevel.CAxisStartAngle = num2.Round(1);
					edge.ShapeParam.Bevel.CAxisEndAngle = num3.Round(1);
				}
				goto IL_07f8;
			}
			if (flag5)
			{
				SetCAxisForIngoredObjects(list_0, list);
			}
			return list_0;
			IL_07f8:
			num8++;
		}
		flag3 = false;
		bool_3 = true;
		return list_0;
	}

	public static List<IDrawObject> CalculateCAxisForEdges(List<IDrawObject> list_0, BevelCuttingType bevelCuttingType_0, bool bool_2, int int_0, ref bool bool_3, bool bool_4 = true, double double_0 = -1.0)
	{
		list_0 = smethod_25(bool_2, list_0);
		list_0 = smethod_26(list_0);
		bool flag = true;
		List<IDrawObject> list = new List<IDrawObject>();
		list = smethod_6(list_0);
		IDrawObject drawObject = list_0[0];
		bool flag2 = false;
		bool flag3 = false;
		CommonEnums.eArc3PDirection eArc3PDirection_ = ((!bool_2) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
		double double_1 = (bool_2 ? 360.0 : 0.0);
		List<IDrawObject> list2 = new List<IDrawObject>();
		int num = 0;
		while (true)
		{
			if (num < list_0.Count)
			{
				bool bool_5 = false;
				bool bool_6 = false;
				IDrawObject edge = list_0[num];
				if (!flag || list.IsNullOrEmpty() || !list.Exists((IDrawObject idrawObject_0) => idrawObject_0 == edge))
				{
					CommonEnums.eArc3PDirection eArc3PDirection_2 = CommonEnums.eArc3PDirection.kCW;
					switch (edge.ObjectType)
					{
					case CommonEnums.eShape.Curve:
						eArc3PDirection_2 = (edge as CurveTool).CurveParam.Direction;
						break;
					case CommonEnums.eShape.Line:
						eArc3PDirection_2 = ((!bool_2) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
						break;
					case CommonEnums.eShape.Arc:
						eArc3PDirection_2 = (edge as ArcTool).ArcParam.Direction;
						break;
					}
					if (!smethod_0(edge, bevelCuttingType_0, eArc3PDirection_, eArc3PDirection_2, bool_4, list2, int_0, ref double_1, ref bool_5, ref bool_6, double_0))
					{
						if (bool_6)
						{
							switch (edge.ObjectType)
							{
							case CommonEnums.eShape.Curve:
							{
								CurveTool curveTool = edge as CurveTool;
								List<CurveTool> list4 = ArcHelper.BreakCurveAtBisectionalAngle(curveTool);
								if (list4 != null)
								{
									list_0.InsertRange(num, list4);
									list_0.Remove(curveTool);
									list2.AddRange(list4);
								}
								break;
							}
							case CommonEnums.eShape.Arc:
							{
								ArcTool arcTool = edge as ArcTool;
								List<ArcTool> list3 = ArcHelper.BreakArcAtBisectionalAngle(arcTool);
								if (list3 != null)
								{
									list_0.InsertRange(num, list3);
									list_0.Remove(arcTool);
									list2.AddRange(list3);
								}
								break;
							}
							}
							if (!bool_5)
							{
								num = -1;
								goto IL_0211;
							}
						}
						if (!bool_4 && bool_5)
						{
							bool_3 = true;
							return list_0;
						}
						if (bool_5)
						{
							if (flag3)
							{
								flag3 = false;
							}
							else
							{
								if (list_0[0] == drawObject)
								{
									break;
								}
								if (bool_6 && !flag2)
								{
									flag2 = true;
								}
							}
							if (flag2)
							{
								List<IDrawObject> list5 = smethod_4(list_0);
								list_0 = list5;
								num = -1;
							}
						}
					}
				}
				goto IL_0211;
			}
			if (flag)
			{
				SetCAxisForIngoredObjects(list_0, list);
			}
			return list_0;
			IL_0211:
			num++;
		}
		flag2 = false;
		bool_3 = true;
		return list_0;
	}

	private static bool smethod_0(IDrawObject idrawObject_0, BevelCuttingType bevelCuttingType_0, CommonEnums.eArc3PDirection eArc3PDirection_0, CommonEnums.eArc3PDirection eArc3PDirection_1, bool bool_2, List<IDrawObject> list_0, int int_0, ref double double_0, ref bool bool_3, ref bool bool_4, double double_1 = -1.0)
	{
		bool_2 = true;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		bool flag = false;
		int num5 = ((bevelCuttingType_0 != BevelCuttingType.Top) ? 1 : 0);
		if (double_1 != -1.0)
		{
			double_0 = double_1;
		}
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			flag = false;
			CurveTool curveTool = idrawObject_0 as CurveTool;
			num3 = curveTool.CurveParam.StartAngle;
			num4 = curveTool.CurveParam.EndAngle;
			eArc3PDirection_1 = curveTool.CurveParam.Direction;
			break;
		}
		case CommonEnums.eShape.Line:
		{
			flag = true;
			double angle = (idrawObject_0 as LineTool).LineParam.Angle;
			num3 = angle;
			num4 = angle;
			num3 += (double)(180 - num5 * 180);
			num4 += (double)(180 - num5 * 180);
			if (num3 >= 359.9)
			{
				num3 -= 360.0;
			}
			num4 = num3;
			break;
		}
		case CommonEnums.eShape.Arc:
		{
			flag = false;
			ArcTool arcTool = idrawObject_0 as ArcTool;
			num3 = arcTool.ArcParam.StartAngle;
			num4 = arcTool.ArcParam.EndAngle;
			eArc3PDirection_1 = arcTool.ArcParam.Direction;
			break;
		}
		}
		if (!flag)
		{
			if (eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCCW)
			{
				switch (eArc3PDirection_1)
				{
				case CommonEnums.eArc3PDirection.kCW:
					if (num4 > num3)
					{
						num3 = (num3 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
					}
					num3 += (double)(90 - num5 * 180);
					num4 += (double)(90 - num5 * 180);
					break;
				case CommonEnums.eArc3PDirection.kCCW:
					if (num4 < num3)
					{
						num4 = (num4 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
					}
					num3 += (double)(270 - num5 * 180);
					num4 += (double)(270 - num5 * 180);
					break;
				}
			}
			else
			{
				switch (eArc3PDirection_1)
				{
				case CommonEnums.eArc3PDirection.kCW:
					if (num4 > num3)
					{
						num3 = (num3 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
					}
					num3 += (double)(90 - num5 * 180);
					num4 += (double)(90 - num5 * 180);
					break;
				case CommonEnums.eArc3PDirection.kCCW:
					if (num4 < num3)
					{
						num4 = (num4 * Math.PI / 180.0 + Math.PI * 2.0) * 180.0 / Math.PI;
					}
					num3 -= (double)(90 - num5 * 180);
					num4 -= (double)(90 - num5 * 180);
					break;
				}
			}
			if (num3 < 0.0 && num4 < 0.0)
			{
				num3 += 360.0;
				num4 += 360.0;
			}
			if ((num3 >= 360.0 && num4 >= 360.0) || (num3 >= 267.0 && num4 >= 450.0) || (num3 >= 450.0 && num4 >= 267.0))
			{
				num3 -= 360.0;
				num4 -= 360.0;
			}
		}
		num = num3.Round(1);
		num2 = num4.Round(1);
		num4 -= num3;
		double value = num3 - double_0;
		double value2 = num3 + 360.0 - double_0;
		double value3 = num3 - 360.0 - double_0;
		if (Math.Abs(value) <= Math.Abs(value2) && Math.Abs(value) <= Math.Abs(value3))
		{
			double_0 = num3;
		}
		else if (Math.Abs(value2) <= Math.Abs(value) && Math.Abs(value2) <= Math.Abs(value3))
		{
			double_0 = num3 + 360.0;
		}
		else if (Math.Abs(value3) <= Math.Abs(value) && Math.Abs(value3) <= Math.Abs(value2))
		{
			double_0 = num3 - 360.0;
		}
		num3 = double_0;
		if (num3 >= -90.0 && num3 <= 450.0 && num3 + num4 >= -90.0 && num3 + num4 <= 450.0)
		{
			num = num3;
		}
		double_0 = num3 + num4;
		num4 = double_0;
		if (num3 >= -90.0 && num3 <= 450.0 && num4 >= -90.0 && num4 <= 450.0)
		{
			num2 = num4;
			num = num3;
		}
		bool flag2 = smethod_2(num, num2);
		if (bool_2 && flag2)
		{
			bool_4 = false;
			bool_3 = true;
			if (!flag && !list_0.Exists((IDrawObject drawObject) => drawObject == idrawObject_0))
			{
				bool_4 = true;
				bool_3 = false;
			}
			return false;
		}
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			idrawObject_0.ShapeParam.Bevel.CAxisStartAngle = num.Round(1);
			idrawObject_0.ShapeParam.Bevel.CAxisEndAngle = num2.Round(1);
		}
		return true;
	}

	public static void SetCAxisForIngoredObjects(List<IDrawObject> list_0, List<IDrawObject> list_1)
	{
		if (list_1.IsNullOrEmpty())
		{
			return;
		}
		foreach (IDrawObject item in list_1)
		{
			if (item.ShapeParam.Bevel == null)
			{
				continue;
			}
			IDrawObject drawObject = ShapeHelper.smethod_64(item, list_0, bool_0: false);
			IDrawObject drawObject2 = ShapeHelper.smethod_65(item, list_0, bool_0: false);
			if (drawObject != null && drawObject2 != null && drawObject.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel != null)
			{
				if (item.ObjectType == CommonEnums.eShape.Line)
				{
					item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
					item.ShapeParam.Bevel.CAxisEndAngle = drawObject2.ShapeParam.Bevel.CAxisStartAngle;
				}
				else if (item.ObjectType == CommonEnums.eShape.Curve)
				{
					item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
					item.ShapeParam.Bevel.CAxisEndAngle = drawObject2.ShapeParam.Bevel.CAxisStartAngle;
				}
				else if (item.ObjectType == CommonEnums.eShape.Arc)
				{
					item.ShapeParam.Bevel.CAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisEndAngle;
					item.ShapeParam.Bevel.CAxisEndAngle = drawObject2.ShapeParam.Bevel.CAxisStartAngle;
				}
			}
		}
	}

	internal static bool smethod_1(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
		{
			return smethod_2(idrawObject_0.ShapeParam.Bevel.CAxisStartAngle, idrawObject_0.ShapeParam.Bevel.CAxisEndAngle);
		}
		return false;
	}

	private static bool smethod_2(double double_0, double double_1, int int_0 = 1)
	{
		if (Configuration.GetConfiguration().IsNewTorch)
		{
			return false;
		}
		bool result;
		if (!(result = smethod_3(double_0, int_0)))
		{
			result = smethod_3(double_1, int_0);
		}
		return result;
	}

	internal static bool smethod_3(double double_0, int int_0 = 1)
	{
		if (!double_0.GreaterThanInPrecision(450.0, int_0))
		{
			return double_0.LessThanInPrecision(-90.0, int_0);
		}
		return true;
	}

	private static List<IDrawObject> smethod_4(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (list_0.Count == 0)
		{
			return list_0;
		}
		list.Add(list_0.Last());
		if (list_0.Count == 1)
		{
			return list;
		}
		for (int i = 0; i < list_0.Count - 1; i++)
		{
			list.Add(list_0[i]);
		}
		return list;
	}

	public static bool GetCAxisStatus()
	{
		return bool_0;
	}

	public static void SetCAxisStatus(bool bool_2)
	{
		bool_0 = bool_2;
	}

	public static void SetInvalidCAxisWarningMessageStatus()
	{
		bool_1 = true;
	}

	public static void SetInvalidShape(CAMShapeTool camshapeTool_1)
	{
		if (camshapeTool_0 == null)
		{
			camshapeTool_0 = camshapeTool_1;
		}
	}

	public static void ShowInvalidCAxisWarningMessage(WPFCommonCanvas wpfcommonCanvas_0)
	{
		if (bool_1)
		{
			bool_1 = false;
			using (new OverrideCursor(System.Windows.Input.Cursors.Arrow))
			{
				var dialog = new FrmInvalidCAxisMessageBox(wpfcommonCanvas_0.ConfigurationSettings.IsFillPartsWithColor, camshapeTool_0);
				DialogHelper.ShowAvaloniaDialog(System.Windows.Window.GetWindow(wpfcommonCanvas_0), dialog);
			}
			camshapeTool_0 = null;
		}
	}

	public static void ReCalculateCAxis(BevelLeadPoint bevelLeadPoint_0)
	{
		if (bevelLeadPoint_0.DrawObjects != null && bevelLeadPoint_0.DrawObjects.Count != 0 && bevelLeadPoint_0.Type != BevelCuttingType.Side)
		{
			smethod_5(bevelLeadPoint_0, bevelLeadPoint_0.Type, bevelLeadPoint_0.CuttingDirection, bevelLeadPoint_0.OriginalSideCloseShape.IsOuterShape);
		}
	}

	public static void ReCalculateCAxis(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
	{
		if (lastCutEdgeLeadPoint_0.DrawObjects != null && lastCutEdgeLeadPoint_0.DrawObjects.Count != 0 && lastCutEdgeLeadPoint_0.Type != BevelCuttingType.Side)
		{
			smethod_5(lastCutEdgeLeadPoint_0, lastCutEdgeLeadPoint_0.Type, lastCutEdgeLeadPoint_0.CuttingDirection, lastCutEdgeLeadPoint_0.OriginalSideCloseShape.IsOuterShape);
		}
	}

	private static void smethod_5(LeadPoint leadPoint_0, BevelCuttingType bevelCuttingType_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2)
	{
		List<IDrawObject> list = leadPoint_0.DrawObjects.CloneWithSameId();
		bool bool_3 = false;
		List<IDrawObject> list2 = CalculateCAxis(list, bevelCuttingType_0, bool_2, eRotationDirection_0, list.Count, ref bool_3, bool_4: true);
		if (list2 != null)
		{
			leadPoint_0.DrawObjects = list2;
			leadPoint_0.method_1();
		}
	}

	private static List<IDrawObject> smethod_6(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (!LoopHelper.HasLoops(list_0))
		{
			return list;
		}
		List<List<IDrawObject>> loops = LoopHelper.GetLoops(list_0);
		foreach (List<IDrawObject> item in loops)
		{
			if (item.Count == 3)
			{
				list.Add(item[1]);
			}
			else if (item.Count == 5)
			{
				list.Add(item[2]);
			}
		}
		return list;
	}

	public static void UpdateCAxisAngles(LeadPoint leadPoint_0)
	{
		if (leadPoint_0 != null)
		{
			if (leadPoint_0.LeadInObject != null && leadPoint_0.LeadInObject.ShapeParam.Bevel != null)
			{
				leadPoint_0.LeadInObject.ShapeParam.Bevel.CAxisStartAngle = leadPoint_0.LeadInCAxisStartAngle;
				leadPoint_0.LeadInObject.ShapeParam.Bevel.CAxisEndAngle = leadPoint_0.LeadInCAxisEndAngle;
			}
			if (leadPoint_0.LeadOutObject != null && leadPoint_0.LeadOutObject.ShapeParam.Bevel != null)
			{
				leadPoint_0.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle = leadPoint_0.LeadOutCAxisStartAngle;
				leadPoint_0.LeadOutObject.ShapeParam.Bevel.CAxisEndAngle = leadPoint_0.LeadOutCAxisEndAngle;
			}
		}
	}

	public static bool CalculateCAxisForLeadPoint(LeadPoint leadPoint_0, BevelCuttingType bevelCuttingType_0, bool bool_2, bool bool_3, bool bool_4)
	{
		List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
		bool result = false;
		bool bool_5 = false;
		List<IDrawObject> collection = CalculateCAxis(drawObjects.CloneWithSameId(), bevelCuttingType_0, bool_2, leadPoint_0.CuttingDirection, drawObjects.Count, ref bool_5, bool_3, bool_4);
		SetCAxisStatus(bool_2: false);
		if (!bool_5)
		{
			leadPoint_0.DrawObjects.Clear();
			leadPoint_0.DrawObjects.AddRange(collection);
			if (result = LeadStrategyHelper.smethod_69(leadPoint_0, bool_0: true))
			{
				SetCAxisStatus(bool_2: true);
			}
		}
		return result;
	}

	public static bool CalculateCAxisForLeadPointV2(LeadPoint leadPoint_0, BevelCuttingType bevelCuttingType_0, bool bool_2, bool bool_3, bool bool_4, bool bool_5 = false)
	{
		List<IDrawObject> list_ = leadPoint_0.DrawObjects.CloneWithSameId();
		ShapeHelper.ReverseShapes(ref list_);
		bool result = false;
		bool bool_6 = false;
		List<IDrawObject> collection = CalculateCAxis(list_, bevelCuttingType_0, bool_2, leadPoint_0.LeadCuttingDirection.ManualCuttingDirection, list_.Count, ref bool_6, bool_3, bool_4);
		SetCAxisStatus(bool_2: false);
		if (!bool_6)
		{
			if (bool_5)
			{
				if (leadPoint_0.CuttingDrawingObjects == null)
				{
					leadPoint_0.CuttingDrawingObjects = new List<IDrawObject>();
				}
				leadPoint_0.CuttingDrawingObjects.Clear();
				leadPoint_0.CuttingDrawingObjects.AddRange(collection);
			}
			if (result = LeadStrategyHelper.smethod_69(leadPoint_0, bool_0: true))
			{
				SetCAxisStatus(bool_2: true);
			}
		}
		return result;
	}

	public static List<IDrawObject> CalculateCAxisForTranistLeadPointObjects(List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2)
	{
		if (list_0 == null)
		{
			return null;
		}
		bool flag = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
		bool flag2 = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
		if (!flag && !flag2)
		{
			return null;
		}
		bool bool_3 = ((!flag || !flag2) ? true : false);
		return smethod_7(list_0, eRotationDirection_0, bool_2, flag, flag2, bool_3);
	}

	public static List<IDrawObject> CalculateCAxisForTranistLeadPointObjects(List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
	{
		if (list_0 == null)
		{
			return null;
		}
		bool flag = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
		bool flag2 = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
		if (!flag && !flag2)
		{
			return null;
		}
		return smethod_7(list_0, eRotationDirection_0, bool_2, flag, flag2, bool_3);
	}

	public static List<IDrawObject> CalculateCAxisForTranistLeadPointObjectsV2(List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
	{
		if (list_0 == null)
		{
			return null;
		}
		bool flag = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
		bool flag2 = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
		if (!flag && !flag2)
		{
			return null;
		}
		return smethod_8(list_0, eRotationDirection_0, bool_2, flag, flag2, bool_3);
	}

	private static List<IDrawObject> smethod_7(List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3, bool bool_4, bool bool_5)
	{
		bool flag = bool_3 && bool_4;
		List<IDrawObject> list = null;
		List<IDrawObject> list2 = null;
		if (bool_3)
		{
			list = smethod_9(BevelCuttingType.Top, list_0, eRotationDirection_0, bool_2, bool_5);
			if (!flag)
			{
				return list;
			}
			if (flag && list == null)
			{
				return null;
			}
		}
		if (bool_4)
		{
			list2 = smethod_9(BevelCuttingType.Bottom, list_0, eRotationDirection_0, bool_2, bool_5);
			if (!flag)
			{
				return list2;
			}
			if (flag && list2 == null)
			{
				return null;
			}
		}
		if (list != null && list2 != null)
		{
			return smethod_12(list_0, list, list2);
		}
		return null;
	}

	private static List<IDrawObject> smethod_8(List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3, bool bool_4, bool bool_5)
	{
		bool flag = bool_3 && bool_4;
		List<IDrawObject> list = null;
		List<IDrawObject> list2 = null;
		if (bool_3)
		{
			list = smethod_10(BevelCuttingType.Top, list_0, eRotationDirection_0, bool_2, bool_5);
			if (!flag)
			{
				return list;
			}
			if (flag && list == null)
			{
				return null;
			}
		}
		if (bool_4)
		{
			list2 = smethod_10(BevelCuttingType.Bottom, list_0, eRotationDirection_0, bool_2, bool_5);
			if (!flag)
			{
				return list2;
			}
			if (flag && list2 == null)
			{
				return null;
			}
		}
		if (list != null && list2 != null)
		{
			return smethod_13(list_0, list, list2);
		}
		return null;
	}

	private static List<IDrawObject> smethod_9(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
	{
		List<IDrawObject> list = list_0.CloneWithSameId();
		BevelVGroove bevelVGroove = new BevelVGroove();
		bevelVGroove.IsTemp = true;
		BevelVGroove currentBevel = bevelVGroove;
		foreach (IDrawObject item in list)
		{
			if (item.ShapeParam.Bevel != null)
			{
				BevelCuttingType transitType = LeadPoint.GetTransitType(item);
				if (transitType != bevelCuttingType_0 && transitType != BevelCuttingType.Side)
				{
					switch (bevelCuttingType_0)
					{
					case BevelCuttingType.Top:
						item.ShapeParam.Bevel.BottomAngle = 0.0;
						item.ShapeParam.Bevel.BottomHeight = 0.0;
						break;
					case BevelCuttingType.Bottom:
						item.ShapeParam.Bevel.TopAngle = 0.0;
						item.ShapeParam.Bevel.TopHeight = 0.0;
						break;
					}
					item.ShapeParam.Bevel.IsTemp = true;
				}
			}
			else
			{
				item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
			}
		}
		bool bool_4 = false;
		List<IDrawObject> result = CalculateCAxis(list, bevelCuttingType_0, bool_2, eRotationDirection_0, list.Count, ref bool_4, bool_4: false, bool_3);
		SetCAxisStatus(bool_2: false);
		if (bool_4)
		{
			return null;
		}
		SetCAxisStatus(bool_2: true);
		return result;
	}

	private static List<IDrawObject> smethod_10(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
	{
		List<IDrawObject> list_1 = list_0.CloneWithSameId();
		ShapeHelper.ReverseShapes(ref list_1);
		BevelVGroove bevelVGroove = new BevelVGroove();
		bevelVGroove.IsTemp = true;
		BevelVGroove currentBevel = bevelVGroove;
		foreach (IDrawObject item in list_1)
		{
			if (item.ShapeParam.Bevel != null)
			{
				BevelCuttingType transitType = LeadPoint.GetTransitType(item);
				if (transitType != bevelCuttingType_0 && transitType != BevelCuttingType.Side)
				{
					switch (bevelCuttingType_0)
					{
					case BevelCuttingType.Top:
						item.ShapeParam.Bevel.BottomAngle = 0.0;
						item.ShapeParam.Bevel.BottomHeight = 0.0;
						break;
					case BevelCuttingType.Bottom:
						item.ShapeParam.Bevel.TopAngle = 0.0;
						item.ShapeParam.Bevel.TopHeight = 0.0;
						break;
					}
					item.ShapeParam.Bevel.IsTemp = true;
				}
			}
			else
			{
				item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
			}
		}
		bool bool_4 = false;
		List<IDrawObject> result = CalculateCAxis(list_1, bevelCuttingType_0, bool_2, eRotationDirection_0, list_1.Count, ref bool_4, bool_4: false, bool_3);
		SetCAxisStatus(bool_2: false);
		if (bool_4)
		{
			return null;
		}
		SetCAxisStatus(bool_2: true);
		return result;
	}

	private static List<IDrawObject> smethod_11(List<IDrawObject> list_0, List<IDrawObject> list_1, List<IDrawObject> list_2)
	{
		List<List<IDrawObject>> list = smethod_14(list_1, smethod_15);
		List<List<IDrawObject>> list2 = smethod_14(list_2, smethod_15);
		List<IDrawObject> list_3 = list_0.CloneWithSameId();
		BevelVGroove bevelVGroove = new BevelVGroove();
		bevelVGroove.IsTemp = true;
		BevelVGroove currentBevel = bevelVGroove;
		for (int i = 0; i < list_3.Count; i++)
		{
			IDrawObject drawObject = list_3[i];
			if (drawObject != null && drawObject.ShapeParam.Bevel == null)
			{
				drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
			}
		}
		List<List<IDrawObject>> list3 = smethod_14(list_3, smethod_16);
		if (list3 == null)
		{
			return null;
		}
		int num = 0;
		while (true)
		{
			if (num < list3.Count)
			{
				List<IDrawObject> list4 = list3[num];
				int num2 = list_3.IndexOf(list4.FirstOrDefault());
				if (num2 < 0)
				{
					break;
				}
				if (num < list.Count)
				{
					List<IDrawObject> list5 = list[num];
					if (list5 != null)
					{
						for (int j = 0; j < list5.Count; j++)
						{
							IDrawObject idrawObject_0 = list5[j];
							if (idrawObject_0 != null)
							{
								IDrawObject drawObject2 = list_3.FirstOrDefault((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_0.FamilyId);
								if (drawObject2 != null)
								{
									list_3.Remove(drawObject2);
								}
							}
						}
					}
					list_3.InsertRange(num2, list5);
					list4.ForEach((IDrawObject item) =>
					{
						list_3.Remove(item);
					});
				}
				num++;
				continue;
			}
			List<List<IDrawObject>> list6 = smethod_14(list_3, smethod_17);
			if (list6 == null)
			{
				return null;
			}
			int num3 = 0;
			while (true)
			{
				if (num3 < list6.Count)
				{
					List<IDrawObject> list7 = list6[num3];
					int num4 = list_3.IndexOf(list7.FirstOrDefault());
					if (num4 < 0)
					{
						break;
					}
					if (num3 < list2.Count)
					{
						List<IDrawObject> list8 = list2[num3];
						if (list8 != null)
						{
							for (int num5 = 0; num5 < list8.Count; num5++)
							{
								IDrawObject idrawObject_1 = list8[num5];
								if (idrawObject_1 != null)
								{
									IDrawObject drawObject3 = list_3.FirstOrDefault((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_1.FamilyId);
									if (drawObject3 != null)
									{
										list_3.Remove(drawObject3);
									}
								}
							}
						}
						list_3.InsertRange(num4, list8);
						list7.ForEach((IDrawObject item) =>
						{
							list_3.Remove(item);
						});
					}
					num3++;
					continue;
				}
				foreach (IDrawObject idrawObject_2 in list_3)
				{
					if (idrawObject_2.ShapeParam.Bevel != null && !idrawObject_2.ShapeParam.Bevel.IsTemp)
					{
						continue;
					}
					IDrawObject drawObject4 = list_1.FirstOrDefault((IDrawObject drawObject6) => drawObject6.Id == idrawObject_2.Id || drawObject6.FamilyId == idrawObject_2.FamilyId);
					if (drawObject4 == null)
					{
						drawObject4 = list_2.FirstOrDefault((IDrawObject drawObject6) => drawObject6.Id == idrawObject_2.Id || drawObject6.FamilyId == idrawObject_2.FamilyId);
					}
					if (drawObject4 == null)
					{
						IDrawObject drawObject5 = ShapeHelper.smethod_64(idrawObject_2, list_3);
						if (drawObject5 == null)
						{
							continue;
						}
						drawObject4 = drawObject5;
					}
					IBevel bevel = BevelShapeHelper.CloneBevelParameters(drawObject4.ShapeParam.Bevel);
					if (bevel != null)
					{
						bevel.IsTemp = true;
						bevel.TopAngle = 0.0;
						bevel.TopHeight = 0.0;
						bevel.BottomAngle = 0.0;
						bevel.BottomHeight = 0.0;
					}
					idrawObject_2.ShapeParam.Bevel = bevel;
				}
				return list_3;
			}
			return null;
		}
		return null;
	}

	private static List<IDrawObject> smethod_12(List<IDrawObject> list_0, List<IDrawObject> list_1, List<IDrawObject> list_2)
	{
		List<List<IDrawObject>> list = smethod_14(list_1, smethod_15);
		List<List<IDrawObject>> list2 = smethod_14(list_2, smethod_15);
		List<IDrawObject> list_3 = list_0.CloneWithSameId();
		BevelVGroove bevelVGroove = new BevelVGroove();
		bevelVGroove.IsTemp = true;
		BevelVGroove currentBevel = bevelVGroove;
		for (int i = 0; i < list_3.Count; i++)
		{
			IDrawObject drawObject = list_3[i];
			if (drawObject != null && drawObject.ShapeParam.Bevel == null)
			{
				drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
			}
		}
		List<List<IDrawObject>> list3 = smethod_14(list_3, smethod_16);
		if (list3 == null)
		{
			return null;
		}
		int num = 0;
		while (true)
		{
			if (num < list3.Count)
			{
				List<IDrawObject> source = list3[num];
				IDrawObject idrawObject_0 = source.FirstOrDefault();
				int num2 = list_3.IndexOf(idrawObject_0);
				if (num2 < 0)
				{
					break;
				}
				List<IDrawObject> list4 = null;
				for (int j = 0; j < list.Count; j++)
				{
					List<IDrawObject> list5 = list[j];
					if (list5 != null && list5.Exists((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_0.FamilyId))
					{
						list4 = list5;
						break;
					}
				}
				if (list4 != null)
				{
					List<IDrawObject> list6 = new List<IDrawObject>();
					if (list4 != null)
					{
						for (int num3 = 0; num3 < list4.Count; num3++)
						{
							IDrawObject idrawObject_1 = list4[num3];
							if (idrawObject_1 != null)
							{
								IDrawObject drawObject2 = list_3.FirstOrDefault((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_1.FamilyId);
								if (drawObject2 != null)
								{
									list6.Add(drawObject2);
								}
							}
						}
					}
					list_3.InsertRange(num2, list4);
					list6.ForEach((IDrawObject item) =>
					{
						list_3.Remove(item);
					});
					list.Remove(list4);
				}
				num++;
				continue;
			}
			List<List<IDrawObject>> list7 = smethod_14(list_3, smethod_17);
			if (list7 == null)
			{
				return null;
			}
			int num4 = 0;
			while (true)
			{
				if (num4 < list7.Count)
				{
					List<IDrawObject> source2 = list7[num4];
					IDrawObject idrawObject_2 = source2.FirstOrDefault();
					int num5 = list_3.IndexOf(idrawObject_2);
					if (num5 < 0)
					{
						break;
					}
					List<IDrawObject> list8 = null;
					for (int num6 = 0; num6 < list2.Count; num6++)
					{
						List<IDrawObject> list9 = list2[num6];
						if (list9 != null && list9.Exists((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_2.FamilyId))
						{
							list8 = list9;
							break;
						}
					}
					if (list8 != null)
					{
						List<IDrawObject> list10 = new List<IDrawObject>();
						if (list8 != null)
						{
							for (int num7 = 0; num7 < list8.Count; num7++)
							{
								IDrawObject idrawObject_3 = list8[num7];
								if (idrawObject_3 != null)
								{
									IDrawObject drawObject3 = list_3.FirstOrDefault((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_3.FamilyId);
									if (drawObject3 != null)
									{
										list10.Add(drawObject3);
									}
								}
							}
						}
						list_3.InsertRange(num5, list8);
						list10.ForEach((IDrawObject item) =>
						{
							list_3.Remove(item);
						});
						list2.Remove(list8);
					}
					num4++;
					continue;
				}
				foreach (IDrawObject idrawObject_4 in list_3)
				{
					if (idrawObject_4.ShapeParam.Bevel != null && !idrawObject_4.ShapeParam.Bevel.IsTemp)
					{
						continue;
					}
					IDrawObject drawObject4 = list_1.FirstOrDefault((IDrawObject drawObject6) => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
					if (drawObject4 == null)
					{
						drawObject4 = list_2.FirstOrDefault((IDrawObject drawObject6) => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
					}
					if (drawObject4 == null)
					{
						IDrawObject drawObject5 = ShapeHelper.smethod_64(idrawObject_4, list_3);
						if (drawObject5 == null)
						{
							continue;
						}
						drawObject4 = drawObject5;
					}
					IBevel bevel = BevelShapeHelper.CloneBevelParameters(drawObject4.ShapeParam.Bevel);
					if (bevel != null)
					{
						bevel.IsTemp = true;
						bevel.TopAngle = 0.0;
						bevel.TopHeight = 0.0;
						bevel.BottomAngle = 0.0;
						bevel.BottomHeight = 0.0;
					}
					idrawObject_4.ShapeParam.Bevel = bevel;
				}
				return list_3;
			}
			return null;
		}
		return null;
	}

	private static List<IDrawObject> smethod_13(List<IDrawObject> list_0, List<IDrawObject> list_1, List<IDrawObject> list_2)
	{
		List<IDrawObject> list_3 = list_1.CloneWithSameId();
		ShapeHelper.ReverseShapes(ref list_3);
		List<List<IDrawObject>> list = smethod_14(list_3, smethod_15);
		List<IDrawObject> list_4 = list_2.CloneWithSameId();
		ShapeHelper.ReverseShapes(ref list_4);
		List<List<IDrawObject>> list2 = smethod_14(list_4, smethod_15);
		List<IDrawObject> list_5 = list_0.CloneWithSameId();
		ShapeHelper.ReverseShapes(ref list_5);
		BevelVGroove bevelVGroove = new BevelVGroove();
		bevelVGroove.IsTemp = true;
		BevelVGroove currentBevel = bevelVGroove;
		for (int i = 0; i < list_5.Count; i++)
		{
			IDrawObject drawObject = list_5[i];
			if (drawObject != null && drawObject.ShapeParam.Bevel == null)
			{
				drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
			}
		}
		List<List<IDrawObject>> list3 = smethod_14(list_5, smethod_16);
		if (list3 == null)
		{
			return null;
		}
		int num = 0;
		while (true)
		{
			if (num < list3.Count)
			{
				List<IDrawObject> source = list3[num];
				IDrawObject idrawObject_0 = source.FirstOrDefault();
				int num2 = list_5.IndexOf(idrawObject_0);
				if (num2 < 0)
				{
					break;
				}
				List<IDrawObject> list4 = null;
				for (int j = 0; j < list.Count; j++)
				{
					List<IDrawObject> list5 = list[j];
					if (list5 != null && list5.Exists((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_0.FamilyId))
					{
						list4 = list5;
						break;
					}
				}
				if (list4 != null)
				{
					List<IDrawObject> list6 = new List<IDrawObject>();
					if (list4 != null)
					{
						for (int num3 = 0; num3 < list4.Count; num3++)
						{
							IDrawObject idrawObject_1 = list4[num3];
							if (idrawObject_1 != null)
							{
								IDrawObject drawObject2 = list_5.FirstOrDefault((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_1.FamilyId);
								if (drawObject2 != null)
								{
									list6.Add(drawObject2);
								}
							}
						}
					}
					list_5.InsertRange(num2, list4);
					list6.ForEach((IDrawObject item) =>
					{
						list_5.Remove(item);
					});
					list.Remove(list4);
				}
				num++;
				continue;
			}
			List<List<IDrawObject>> list7 = smethod_14(list_5, smethod_17);
			if (list7 == null)
			{
				return null;
			}
			int num4 = 0;
			while (true)
			{
				if (num4 < list7.Count)
				{
					List<IDrawObject> source2 = list7[num4];
					IDrawObject idrawObject_2 = source2.FirstOrDefault();
					int num5 = list_5.IndexOf(idrawObject_2);
					if (num5 < 0)
					{
						break;
					}
					List<IDrawObject> list8 = null;
					for (int num6 = 0; num6 < list2.Count; num6++)
					{
						List<IDrawObject> list9 = list2[num6];
						if (list9 != null && list9.Exists((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_2.FamilyId))
						{
							list8 = list9;
							break;
						}
					}
					if (list8 != null)
					{
						List<IDrawObject> list10 = new List<IDrawObject>();
						if (list8 != null)
						{
							for (int num7 = 0; num7 < list8.Count; num7++)
							{
								IDrawObject idrawObject_3 = list8[num7];
								if (idrawObject_3 != null)
								{
									IDrawObject drawObject3 = list_5.FirstOrDefault((IDrawObject drawObject6) => drawObject6.FamilyId == idrawObject_3.FamilyId);
									if (drawObject3 != null)
									{
										list10.Add(drawObject3);
									}
								}
							}
						}
						list_5.InsertRange(num5, list8);
						list10.ForEach((IDrawObject item) =>
						{
							list_5.Remove(item);
						});
						list2.Remove(list8);
					}
					num4++;
					continue;
				}
				foreach (IDrawObject idrawObject_4 in list_5)
				{
					if (idrawObject_4.ShapeParam.Bevel != null && !idrawObject_4.ShapeParam.Bevel.IsTemp)
					{
						continue;
					}
					IDrawObject drawObject4 = list_1.FirstOrDefault((IDrawObject drawObject6) => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
					if (drawObject4 == null)
					{
						drawObject4 = list_2.FirstOrDefault((IDrawObject drawObject6) => drawObject6.Id == idrawObject_4.Id || drawObject6.FamilyId == idrawObject_4.FamilyId);
					}
					if (drawObject4 == null)
					{
						IDrawObject drawObject5 = ShapeHelper.smethod_64(idrawObject_4, list_5);
						if (drawObject5 == null)
						{
							continue;
						}
						drawObject4 = drawObject5;
					}
					IBevel bevel = BevelShapeHelper.CloneBevelParameters(drawObject4.ShapeParam.Bevel);
					if (bevel != null)
					{
						bevel.IsTemp = true;
						bevel.TopAngle = 0.0;
						bevel.TopHeight = 0.0;
						bevel.BottomAngle = 0.0;
						bevel.BottomHeight = 0.0;
					}
					idrawObject_4.ShapeParam.Bevel = bevel;
				}
				return list_5;
			}
			return null;
		}
		return null;
	}

	private static List<List<IDrawObject>> smethod_14(List<IDrawObject> list_0, Func<IDrawObject, bool> func_21)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		if (list_0.Count == 1)
		{
			List<List<IDrawObject>> list = new List<List<IDrawObject>>();
			list.Add(list_0.ToList());
			return list;
		}
		new List<CloseShapeTool>();
		List<List<IDrawObject>> list2 = new List<List<IDrawObject>>();
		List<IDrawObject> list3 = new List<IDrawObject>();
		foreach (IDrawObject item in list_0)
		{
			if (func_21(item))
			{
				list3.Add(item);
			}
			else if (list3.Count > 0)
			{
				list2.Add(list3.ToList());
				list3.Clear();
			}
		}
		if (list3.Count > 0)
		{
			list2.Add(list3.ToList());
			list3.Clear();
		}
		return list2;
	}

	private static bool smethod_15(IDrawObject idrawObject_0)
	{
		if (!idrawObject_0.ShapeParam.Bevel.IsTemp)
		{
			return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint;
		}
		return false;
	}

	private static bool smethod_16(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null && !idrawObject_0.ShapeParam.Bevel.IsTemp && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top;
		}
		return false;
	}

	private static bool smethod_17(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null && !idrawObject_0.ShapeParam.Bevel.IsTemp && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom;
		}
		return false;
	}

	public static List<CloseShapeTool> GetSplittedCloseShapesAccordingToCAxis(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_3 = false)
	{
		List<IDrawObject> list = smethod_19(list_0, closeShapeTool_0, bevelCuttingType_0, bool_3);
		if (list == null)
		{
			return null;
		}
		bool bool_4 = false;
		bool bool_5 = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0);
		List<CloseShapeTool> list2 = smethod_23(list);
		if (list2 != null)
		{
			list2.ForEach((CloseShapeTool closeShapeTool) =>
			{
				closeShapeTool.IsOuterShape = !bool_2;
			});
			foreach (CloseShapeTool item in list2)
			{
				item.IsOuterShape = !bool_2;
				List<IDrawObject> drawingObjects = item.CloseShapeParam.DrawingObjects;
				List<IDrawObject> collection = CalculateCAxis(drawingObjects.CloneWithSameId(), bevelCuttingType_0, !bool_2, eRotationDirection_0, list_0.Count, ref bool_4, bool_5);
				if (!bool_4)
				{
					item.CloseShapeParam.DrawingObjects.Clear();
					item.CloseShapeParam.DrawingObjects.AddRange(collection);
					continue;
				}
				SetCAxisStatus(bool_2: false);
				return null;
			}
		}
		return list2;
	}

	public static List<CloseShapeTool> GetSplittedCloseShapesAccordingToCAxisV2(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_3, bool bool_4 = false, LeadPoint leadPoint_0 = null)
	{
		BevelShapeHelper.EnableSideCutting(closeShapeTool_0);
		List<IDrawObject> list = smethod_19(list_0, closeShapeTool_0, bevelCuttingType_0, bool_4);
		if (list == null)
		{
			return null;
		}
		bool bool_5 = false;
		BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0);
		List<IDrawObject> list2 = MergeBevelToSideWhileSideIsZero(closeShapeTool_0, null, leadPoint_0);
		List<IDrawObject> list3 = null;
		Dictionary<int, IDrawObject> dictionary = new Dictionary<int, IDrawObject>();
		List<IDrawObject> list4 = list2.ToList();
		for (int i = 0; i < list4.Count; i++)
		{
			IDrawObject drawObject = list4[i];
			if (LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
			{
				dictionary.Add(i, drawObject);
			}
		}
		if (dictionary.Count > 1)
		{
			KeyValuePair<int, IDrawObject> keyValuePair = dictionary.First();
			KeyValuePair<int, IDrawObject> keyValuePair2 = dictionary.Last();
			if (LeadPoint.IsSideAndBevelTransitionApplicable(keyValuePair.Value) == LeadPoint.IsSideAndBevelTransitionApplicable(keyValuePair2.Value))
			{
				dictionary.Remove(keyValuePair.Key);
			}
			Dictionary<int, IDrawObject> dictionary2 = (from keyValuePair_0 in dictionary.ToList()
				orderby ShapeHelper.GetStartPoint(keyValuePair_0.Value).YWhole
				select keyValuePair_0).ToDictionary((KeyValuePair<int, IDrawObject> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<int, IDrawObject> keyValuePair_0) => keyValuePair_0.Value);
			dictionary = dictionary2;
		}
		bool flag = LoopHelper.HasLoops(list2);
		List<IDrawObject> list5 = new List<IDrawObject>();
		int num = -1;
		int num2 = 0;
		foreach (KeyValuePair<int, IDrawObject> item in dictionary)
		{
			num++;
			IDrawObject value = item.Value;
			num2 = ((!flag || num == 0) ? item.Key : list2.IndexOf(value));
			List<IDrawObject> list6 = list2.Skip(num2).ToList();
			list6.AddRange(list2.Take(num2));
			list5.Clear();
			list5.AddRange(list6);
			list3 = CalculateCAxisForTranistLeadPointObjects(list5, eRotationDirection_0, !bool_2, bool_3: false);
			if (list3 != null)
			{
				break;
			}
		}
		if (list3 != null)
		{
			IDrawObject value2 = null;
			Dictionary<string, IDrawObject> dictionary3 = list.ToDictionary((IDrawObject idrawObject_0) => idrawObject_0.Id, (IDrawObject idrawObject_0) => idrawObject_0);
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				IDrawObject drawObject2 = list3[num3];
				if (drawObject2.ShapeParam.HasBevel())
				{
					if (!dictionary3.TryGetValue(drawObject2.Id, out value2))
					{
						drawObject2.ShapeParam.Bevel = null;
						continue;
					}
					value2.ShapeParam.Bevel = drawObject2.ShapeParam.Bevel;
					list3[num3] = value2;
				}
			}
		}
		else
		{
			list3 = CalculateCAxis(list.CloneWithSameId(), bevelCuttingType_0, !bool_2, eRotationDirection_0, list.Count, ref bool_5);
		}
		if (bool_5)
		{
			SetCAxisStatus(bool_2: false);
			return null;
		}
		BevelShapeHelper.DisableSideCutting(closeShapeTool_0);
		if (!bool_3)
		{
			switch (bevelCuttingType_0)
			{
			case BevelCuttingType.Top:
				list3 = list3.Where((IDrawObject idrawObject_0) => BevelShapeHelper.HasTopBevel(idrawObject_0.ShapeParam.Bevel)).ToList();
				break;
			case BevelCuttingType.Bottom:
				list3 = list3.Where((IDrawObject idrawObject_0) => BevelShapeHelper.HasBottomBevel(idrawObject_0.ShapeParam.Bevel)).ToList();
				break;
			}
		}
		List<CloseShapeTool> list7 = smethod_23(list3);
		if (list7 != null)
		{
			list7.ForEach((CloseShapeTool closeShapeTool) =>
			{
				closeShapeTool.IsOuterShape = !bool_2;
			});
			if (bool_3)
			{
				list7 = list7.Where((CloseShapeTool closeShapeTool) => closeShapeTool.CloseShapeParam.DrawingObjects.All((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.HasBevel() && LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_0))).ToList();
			}
		}
		return list7;
	}

	public static List<CloseShapeTool> GetSplittedCloseShapesAccordingToCAxisV3(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_3 = false, LeadPoint leadPoint_0 = null)
	{
		BevelShapeHelper.EnableSideCutting(closeShapeTool_0);
		List<IDrawObject> list = smethod_19(list_0, closeShapeTool_0, bevelCuttingType_0, bool_3);
		if (list == null)
		{
			return null;
		}
		bool bool_4 = false;
		BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0);
		List<IDrawObject> list2 = CalculateCAxisForTranistLeadPointObjects(list, eRotationDirection_0, !bool_2, bool_3: false);
		if (list2 != null)
		{
			using (List<IDrawObject>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Func<IDrawObject, bool> func = null;
					IDrawObject idrawObject_0 = enumerator.Current;
					List<IDrawObject> source = list2;
					func = (IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id;
					IDrawObject drawObject = source.FirstOrDefault(func);
					if (drawObject != null)
					{
						idrawObject_0.ShapeParam.Bevel = drawObject.ShapeParam.Bevel;
					}
				}
			}
			list2.Clear();
			list2.AddRange(list.CloneWithSameId());
		}
		else
		{
			list2 = CalculateCAxis(list.CloneWithSameId(), bevelCuttingType_0, !bool_2, eRotationDirection_0, list.Count, ref bool_4);
		}
		if (bool_4)
		{
			SetCAxisStatus(bool_2: false);
			return null;
		}
		BevelShapeHelper.DisableSideCutting(closeShapeTool_0);
		List<CloseShapeTool> list3 = smethod_23(list2);
		list3?.ForEach((CloseShapeTool closeShapeTool) =>
		{
			closeShapeTool.IsOuterShape = !bool_2;
		});
		return list3;
	}

	public static List<CloseShapeTool> GetSplittedTransitCloseShapesAccordingToCAxis(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
	{
		if (list_0 == null)
		{
			return null;
		}
		bool flag = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top);
		bool flag2 = list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null && LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom);
		if (!flag && !flag2)
		{
			return null;
		}
		bool flag3 = flag && flag2;
		bool bool_4 = true;
		if (flag3)
		{
			bool_4 = false;
		}
		if (!flag3 && list_0.Count > 1 && bool_3)
		{
			bool_4 = false;
		}
		List<IDrawObject> list = null;
		List<IDrawObject> list2 = null;
		List<IDrawObject> list3 = null;
		List<IDrawObject> list4 = null;
		if (flag)
		{
			list = smethod_22(list_0, closeShapeTool_0, BevelCuttingType.Top, bool_2: true);
			if (list == null)
			{
				return null;
			}
			list3 = smethod_18(BevelCuttingType.Top, list, eRotationDirection_0, bool_2, bool_4);
			if (list3 == null)
			{
				return null;
			}
			if (!flag3)
			{
				List<CloseShapeTool> list5 = smethod_24(list3, list_0);
				list5?.ForEach((CloseShapeTool closeShapeTool) =>
				{
					closeShapeTool.IsOuterShape = !bool_2;
				});
				return list5;
			}
		}
		if (flag2)
		{
			list2 = smethod_22(list_0, closeShapeTool_0, BevelCuttingType.Bottom, bool_2: true);
			if (list2 == null)
			{
				return null;
			}
			list4 = smethod_18(BevelCuttingType.Bottom, list2, eRotationDirection_0, bool_2, bool_4);
			if (list4 == null)
			{
				return null;
			}
			if (!flag3)
			{
				List<CloseShapeTool> list6 = smethod_24(list4, list_0);
				list6?.ForEach((CloseShapeTool closeShapeTool) =>
				{
					closeShapeTool.IsOuterShape = !bool_2;
				});
				return list6;
			}
		}
		if (list3 != null && list4 != null)
		{
			List<IDrawObject> list7 = smethod_12(list_0, list3, list4);
			if (list7 == null)
			{
				return null;
			}
			List<CloseShapeTool> list8 = smethod_24(list7, list_0);
			list8?.ForEach((CloseShapeTool closeShapeTool) =>
			{
				closeShapeTool.IsOuterShape = !bool_2;
			});
			return list8;
		}
		return null;
	}

	private static List<IDrawObject> smethod_18(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, CommonEnums.eRotationDirection eRotationDirection_0, bool bool_2, bool bool_3)
	{
		return smethod_9(bevelCuttingType_0, list_0, eRotationDirection_0, !bool_2, bool_3);
	}

	private static List<IDrawObject> smethod_19(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2 = false)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
		list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_1, (!closeShapeTool_0.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
		if (bool_2)
		{
			int num = list_1.IndexOf(list_1.FirstOrDefault((IDrawObject drawObject3) => drawObject3.FamilyId == list_0.First().FamilyId));
			if (num >= 0)
			{
				List<IDrawObject> list = list_1.Skip(num).ToList();
				list.AddRange(list_1.Take(num));
				list_1 = list;
			}
		}
		BevelVGroove bevelVGroove = new BevelVGroove();
		bevelVGroove.IsTemp = true;
		BevelVGroove currentBevel = bevelVGroove;
		foreach (IDrawObject item in list_1)
		{
			if (item.ShapeParam.Bevel == null)
			{
				item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
				continue;
			}
			item.ShapeParam.Bevel.IsTemp = true;
			switch (bevelCuttingType_0)
			{
			case BevelCuttingType.Top:
				item.ShapeParam.Bevel.TopAngle = 0.0;
				item.ShapeParam.Bevel.TopHeight = 0.0;
				break;
			case BevelCuttingType.Bottom:
				item.ShapeParam.Bevel.BottomAngle = 0.0;
				item.ShapeParam.Bevel.BottomHeight = 0.0;
				break;
			}
		}
		List<List<IDrawObject>> loops = LoopHelper.GetLoops(list_0);
		if (!loops.IsNullOrEmpty())
		{
			list_0.RemoveAll((IDrawObject drawObject3) => drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
		}
		List<List<IDrawObject>> loops2 = LoopHelper.GetLoops(list_1);
		if (!loops2.IsNullOrEmpty())
		{
			list_1.RemoveAll((IDrawObject drawObject3) => drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
		}
		for (int num2 = 0; num2 < list_1.Count; num2++)
		{
			IDrawObject gparam_ = list_1[num2];
			Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_106(gparam_, list_0, smethod_21);
			if (tuple != null)
			{
				list_1[num2] = tuple.Item2;
				list_0.RemoveAt(tuple.Item1);
			}
		}
		for (int num3 = 0; num3 < list_1.Count; num3++)
		{
			IDrawObject drawObject = list_1[num3];
			if (drawObject != null && drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.IsTemp && drawObject.ShapeParam.IsGeneratedObject())
			{
				list_1.RemoveAt(num3);
				num3--;
			}
		}
		IEnumerable<IDrawObject> enumerable = list_0.Where((IDrawObject drawObject3) => drawObject3.ShapeParam.IsGeneratedObject());
		if (!enumerable.IsNullOrEmpty())
		{
			foreach (IDrawObject item2 in enumerable)
			{
				if (item2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
				{
					continue;
				}
				List<int> list2 = ShapeHelper.smethod_51(item2, list_1);
				if (list2.IsNullOrEmpty())
				{
					continue;
				}
				int num4 = list2.First();
				IDrawObject drawObject2 = list_1[num4];
				if (drawObject2 != null)
				{
					int num5 = -1;
					num5 = ((!ShapeHelper.IsObjectsConnected(drawObject2, item2, bool_0: true)) ? ShapeHelper.GetNextIndex(num4, list_1.Count) : num4);
					if (num5 >= 0)
					{
						list_1.Insert(num5, item2);
					}
				}
			}
		}
		if (!loops.IsNullOrEmpty())
		{
			foreach (List<IDrawObject> item3 in loops)
			{
				IDrawObject idrawObject_ = item3.First();
				IDrawObject idrawObject_2 = item3.Last();
				List<int> list3 = ShapeHelper.smethod_51(idrawObject_, list_1);
				if (list3.IsNullOrEmpty())
				{
					list3 = ShapeHelper.smethod_51(idrawObject_2, list_1);
					if (!list3.IsNullOrEmpty())
					{
						list_1.InsertRange(list3.First(), item3);
					}
					continue;
				}
				int num6 = list3.First();
				if (num6 == 0)
				{
					num6 = list_1.Count - 1;
				}
				int nextIndex = ShapeHelper.GetNextIndex(num6, list_1.Count);
				if (nextIndex >= 0)
				{
					list_1.InsertRange(nextIndex, item3);
				}
			}
		}
		return list_1;
	}

	private static List<IDrawObject> smethod_20(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2 = false)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
		list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_1, (!closeShapeTool_0.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
		if (bool_2)
		{
			int num = list_1.IndexOf(list_1.FirstOrDefault((IDrawObject drawObject2) => drawObject2.FamilyId == list_0.First().FamilyId));
			if (num >= 0)
			{
				List<IDrawObject> list = list_1.Skip(num).ToList();
				list.AddRange(list_1.Take(num));
				list_1 = list;
			}
		}
		BevelVGroove bevelVGroove = new BevelVGroove();
		bevelVGroove.IsTemp = true;
		BevelVGroove currentBevel = bevelVGroove;
		foreach (IDrawObject item in list_1)
		{
			if (item.ShapeParam.Bevel == null)
			{
				item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
				continue;
			}
			item.ShapeParam.Bevel.IsTemp = true;
			switch (bevelCuttingType_0)
			{
			case BevelCuttingType.Top:
				item.ShapeParam.Bevel.TopAngle = 0.0;
				item.ShapeParam.Bevel.TopHeight = 0.0;
				break;
			case BevelCuttingType.Bottom:
				item.ShapeParam.Bevel.BottomAngle = 0.0;
				item.ShapeParam.Bevel.BottomHeight = 0.0;
				break;
			}
		}
		List<List<IDrawObject>> loops = LoopHelper.GetLoops(list_0);
		if (!loops.IsNullOrEmpty())
		{
			list_0.RemoveAll((IDrawObject drawObject2) => drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
		}
		List<List<IDrawObject>> loops2 = LoopHelper.GetLoops(list_1);
		if (!loops2.IsNullOrEmpty())
		{
			list_1.RemoveAll((IDrawObject drawObject2) => drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
		}
		for (int num2 = 0; num2 < list_1.Count; num2++)
		{
			IDrawObject gparam_ = list_1[num2];
			Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_106(gparam_, list_0, smethod_21);
			if (tuple != null)
			{
				list_1[num2] = tuple.Item2;
				list_0.RemoveAt(tuple.Item1);
			}
		}
		IEnumerable<IDrawObject> enumerable = list_0.Where((IDrawObject drawObject2) => drawObject2.ShapeParam.IsGeneratedObject());
		if (!enumerable.IsNullOrEmpty())
		{
			foreach (IDrawObject item2 in enumerable)
			{
				if (item2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
				{
					continue;
				}
				List<int> list2 = ShapeHelper.smethod_51(item2, list_1);
				if (list2.IsNullOrEmpty())
				{
					continue;
				}
				int num3 = list2.First();
				IDrawObject drawObject = list_1[num3];
				if (drawObject != null)
				{
					int num4 = -1;
					num4 = ((!ShapeHelper.IsObjectsConnected(drawObject, item2, bool_0: true)) ? ShapeHelper.GetNextIndex(num3, list_1.Count) : num3);
					if (num4 >= 0)
					{
						list_1.Insert(num4, item2);
					}
				}
			}
		}
		if (!loops.IsNullOrEmpty())
		{
			foreach (List<IDrawObject> item3 in loops)
			{
				IDrawObject idrawObject_ = item3.First();
				IDrawObject idrawObject_2 = item3.Last();
				List<int> list3 = ShapeHelper.smethod_51(idrawObject_, list_1);
				if (list3.IsNullOrEmpty())
				{
					list3 = ShapeHelper.smethod_51(idrawObject_2, list_1);
					if (!list3.IsNullOrEmpty())
					{
						list_1.InsertRange(list3.First(), item3);
					}
					continue;
				}
				int num5 = list3.First();
				if (num5 == 0)
				{
					num5 = list_1.Count - 1;
				}
				int nextIndex = ShapeHelper.GetNextIndex(num5, list_1.Count);
				if (nextIndex >= 0)
				{
					list_1.InsertRange(nextIndex, item3);
				}
			}
		}
		return list_1;
	}

	private static bool smethod_21(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (!(idrawObject_0.Id == idrawObject_1.Id))
		{
			return idrawObject_0.FamilyId == idrawObject_1.FamilyId;
		}
		return true;
	}

	private static List<IDrawObject> smethod_22(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2 = false)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
		list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_1, (!closeShapeTool_0.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW, bool_0: true);
		if (bool_2)
		{
			IDrawObject idrawObject_0 = null;
			List<IDrawObject> list = new List<IDrawObject>();
			for (int i = 0; i < list_0.Count; i++)
			{
				IDrawObject idrawObject_1 = list_0[i];
				if (idrawObject_1 == null)
				{
					continue;
				}
				int num = list_1.IndexOf(list_1.FirstOrDefault((IDrawObject drawObject2) => drawObject2.FamilyId == idrawObject_1.FamilyId));
				if (num < 0)
				{
					list.Add(ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_1));
					continue;
				}
				idrawObject_0 = idrawObject_1;
				if (list != null && list.Count > 0)
				{
					list_1.InsertRange(num, list);
					list.Clear();
				}
			}
			if (idrawObject_0 == null)
			{
				if (list != null && list.Count > 0)
				{
					list_1.InsertRange(0, list);
					list.Clear();
				}
			}
			else if (list != null && list.Count > 0)
			{
				int num2 = list_1.IndexOf(list_1.FirstOrDefault((IDrawObject drawObject2) => drawObject2.FamilyId == idrawObject_0.FamilyId));
				if (num2 != -1)
				{
					int nextIndex = ShapeHelper.GetNextIndex(num2, list_1.Count);
					if (nextIndex != -1)
					{
						list_1.InsertRange(nextIndex, list);
						list.Clear();
					}
				}
			}
			if (idrawObject_0 != null && list != null && list.Count > 0)
			{
				int num3 = list_1.IndexOf(list_1.FirstOrDefault((IDrawObject drawObject2) => drawObject2.FamilyId == idrawObject_0.FamilyId));
				if (num3 != -1)
				{
					int nextIndex2 = ShapeHelper.GetNextIndex(num3, list_1.Count);
					if (nextIndex2 != -1)
					{
						list_1.InsertRange(nextIndex2, list);
						list.Clear();
					}
				}
			}
			int num4 = list_1.IndexOf(list_1.FirstOrDefault((IDrawObject drawObject2) => drawObject2.FamilyId == list_0.First().FamilyId));
			if (num4 != -1)
			{
				List<IDrawObject> list2 = list_1.Skip(num4).ToList();
				list2.AddRange(list_1.Take(num4));
				list_1 = list2;
			}
		}
		bool flag = LoopHelper.HasLoops(list_1);
		List<List<IDrawObject>> list3 = null;
		if (flag)
		{
			list3 = LoopHelper.GetLoops(list_1);
		}
		BevelVGroove bevelVGroove = new BevelVGroove();
		bevelVGroove.IsTemp = true;
		BevelVGroove currentBevel = bevelVGroove;
		foreach (IDrawObject item in list_1)
		{
			if (item.ShapeParam.Bevel == null)
			{
				item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
				continue;
			}
			item.ShapeParam.Bevel.IsTemp = true;
			switch (bevelCuttingType_0)
			{
			case BevelCuttingType.Top:
				item.ShapeParam.Bevel.TopAngle = 0.0;
				item.ShapeParam.Bevel.TopHeight = 0.0;
				break;
			case BevelCuttingType.Bottom:
				item.ShapeParam.Bevel.BottomAngle = 0.0;
				item.ShapeParam.Bevel.BottomHeight = 0.0;
				break;
			}
		}
		using (List<IDrawObject>.Enumerator enumerator2 = list_1.ToList().GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				Func<IDrawObject, bool> func = null;
				IDrawObject idrawObject_2 = enumerator2.Current;
				List<IDrawObject> source = list_0;
				func = (IDrawObject drawObject2) => drawObject2.Id == idrawObject_2.Id || drawObject2.FamilyId == idrawObject_2.FamilyId;
				IDrawObject drawObject = source.FirstOrDefault(func);
				if (drawObject == null)
				{
					continue;
				}
				List<List<IDrawObject>> list4 = null;
				if (flag)
				{
					list4 = LoopHelper.GetConnectedLoops(list3, idrawObject_2);
				}
				int num5 = list_1.IndexOf(idrawObject_2);
				if (num5 != -1)
				{
					list_1[num5] = drawObject;
				}
				if (list4 == null)
				{
					continue;
				}
				foreach (List<IDrawObject> item2 in list4)
				{
					item2.ForEach((IDrawObject item) =>
					{
						list_1.Remove(item);
					});
					list3.Remove(item2);
				}
			}
		}
		return list_1;
	}

	private static List<CloseShapeTool> smethod_23(List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return new List<CloseShapeTool>();
		}
		if (list_0.Count == 1)
		{
			CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list_0.ToList());
			List<CloseShapeTool> list = new List<CloseShapeTool>();
			list.Add(item);
			return list;
		}
		ShapeHelper.ConvertArcToCurve(list_0, bool_0: true);
		ShapeHelper.ArrangeShapesInStartEndFormat(ref list_0);
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		List<List<IDrawObject>> list3 = new List<List<IDrawObject>>();
		List<IDrawObject> list4 = new List<IDrawObject>();
		foreach (IDrawObject item3 in list_0)
		{
			if (item3.ShapeParam.Bevel != null && !item3.ShapeParam.Bevel.IsTemp)
			{
				list4.Add(item3);
			}
			else if (list4.Count > 0)
			{
				list3.Add(list4.ToList());
				list4.Clear();
			}
		}
		if (list4.Count > 0)
		{
			list3.Add(list4.ToList());
			list4.Clear();
		}
		for (int i = 0; i < list3.Count; i++)
		{
			List<IDrawObject> list_1 = list3[i];
			for (int j = 0; j < list_1.Count; j++)
			{
				int nextIndex = ShapeHelper.GetNextIndex(j, list_1.Count);
				if (nextIndex == 0)
				{
					break;
				}
				IDrawObject idrawObject_ = list_1[j];
				IDrawObject idrawObject_2 = list_1[nextIndex];
				if (!ShapeHelper.IsObjectsConnected(idrawObject_, idrawObject_2, bool_0: false, bool_1: true))
				{
					List<IDrawObject> list5 = list_1.Skip(nextIndex).ToList();
					list5.ForEach((IDrawObject item3) =>
					{
						list_1.Remove(item3);
					});
					int num = list3.IndexOf(list_1);
					int num2 = num + 1;
					if (num2 >= list3.Count)
					{
						list3.Add(list5);
					}
					else
					{
						list3.Insert(num2, list5);
					}
					break;
				}
			}
		}
		for (int num3 = 0; num3 < list3.Count; num3++)
		{
			List<IDrawObject> list6 = list3[num3];
			UnitPoint startPoint = ShapeHelper.GetStartPoint(list6.First());
			UnitPoint endPoint = ShapeHelper.GetEndPoint(list6.Last());
			for (int num4 = num3 + 1; num4 < list3.Count; num4++)
			{
				List<IDrawObject> list7 = list3[num4];
				UnitPoint startPoint2 = ShapeHelper.GetStartPoint(list7.First());
				UnitPoint endPoint2 = ShapeHelper.GetEndPoint(list7.Last());
				if (!endPoint.IsConnected(startPoint2, CommonConstants.MeetTolerance))
				{
					if (startPoint.IsConnected(endPoint2, CommonConstants.MeetTolerance))
					{
						list6.InsertRange(0, list7);
						list3.RemoveAt(num4);
						num3--;
						break;
					}
					continue;
				}
				list6.AddRange(list7);
				list3.RemoveAt(num4);
				num3--;
				break;
			}
		}
		foreach (List<IDrawObject> item4 in list3)
		{
			CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes(item4.ToList());
			list2.Add(item2);
		}
		return list2;
	}

	private static List<CloseShapeTool> smethod_24(List<IDrawObject> list_0, List<IDrawObject> list_1)
	{
		if (list_0.IsNullOrEmpty())
		{
			return new List<CloseShapeTool>();
		}
		if (list_0.Count == 1)
		{
			CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list_0.ToList());
			List<CloseShapeTool> list = new List<CloseShapeTool>();
			list.Add(item);
			return list;
		}
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		List<List<IDrawObject>> list3 = new List<List<IDrawObject>>();
		List<IDrawObject> list4 = new List<IDrawObject>();
		foreach (IDrawObject idrawObject_0 in list_0)
		{
			bool flag;
			if (!(flag = !idrawObject_0.ShapeParam.Bevel.IsTemp) && idrawObject_0.ShapeParam.Bevel.IsTemp && list_1.Exists((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId))
			{
				flag = true;
			}
			if (flag)
			{
				list4.Add(idrawObject_0);
			}
			else if (list4.Count > 0)
			{
				list3.Add(list4.ToList());
				list4.Clear();
			}
		}
		if (list4.Count > 0)
		{
			list3.Add(list4.ToList());
			list4.Clear();
		}
		for (int num = 0; num < list3.Count; num++)
		{
			List<IDrawObject> list_2 = list3[num];
			for (int num2 = 0; num2 < list_2.Count; num2++)
			{
				int nextIndex = ShapeHelper.GetNextIndex(num2, list_2.Count);
				if (nextIndex == 0)
				{
					break;
				}
				IDrawObject idrawObject_1 = list_2[num2];
				IDrawObject idrawObject_2 = list_2[nextIndex];
				if (!ShapeHelper.IsObjectsConnected(idrawObject_1, idrawObject_2, bool_0: false, bool_1: true))
				{
					List<IDrawObject> list5 = list_2.Skip(nextIndex).ToList();
					list5.ForEach((IDrawObject item3) =>
					{
						list_2.Remove(item3);
					});
					int num3 = list3.IndexOf(list_2);
					int num4 = num3 + 1;
					if (num4 >= list3.Count)
					{
						list3.Add(list5);
					}
					else
					{
						list3.Insert(num4, list5);
					}
					break;
				}
			}
		}
		foreach (List<IDrawObject> item3 in list3)
		{
			CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes(item3.ToList());
			list2.Add(item2);
		}
		return list2;
	}

	private static List<IDrawObject> smethod_25(bool bool_2, List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc))
		{
			for (int num = 0; num < list_0.Count; num++)
			{
				IDrawObject drawObject = list_0[num];
				if (drawObject.ObjectType != CommonEnums.eShape.Circle)
				{
					list.Add(drawObject);
					continue;
				}
				List<IDrawObject> list2 = CircleHelper.ConvertCircleToArcs(drawObject as CircleTool, bool_2, 2);
				if (list2 != null && list2.Count == 2)
				{
					list.AddRange(list2);
				}
			}
		}
		else
		{
			for (int num2 = 0; num2 < list_0.Count; num2++)
			{
				IDrawObject drawObject2 = list_0[num2];
				if (drawObject2.ObjectType != CommonEnums.eShape.Circle)
				{
					list.Add(drawObject2);
					continue;
				}
				List<IDrawObject> list3 = CircleHelper.ConvertCircleToCurves(drawObject2 as CircleTool, bool_2, 2);
				if (list3 != null && list3.Count == 2)
				{
					list.AddRange(list3);
				}
			}
		}
		return list;
	}

	private static List<IDrawObject> smethod_26(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			if (drawObject.ObjectType != CommonEnums.eShape.Ellipse)
			{
				list.Add(drawObject);
				continue;
			}
			List<IDrawObject> collection = EllipseHelper.ConvertEllipseToPolyLines(drawObject as EllipseTool);
			list.AddRange(collection);
		}
		return list;
	}

	private static List<IDrawObject> smethod_27(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			default:
				list.Add(drawObject);
				break;
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool = drawObject as CurveTool;
				if (Math.Abs(curveTool.CurveParam.SweepAngle) <= 180.0)
				{
					list.Add(drawObject);
					break;
				}
				List<CurveTool> list3 = ArcHelper.BreakCurveAtBisectionalAngle(curveTool);
				if (list3 != null && list3.Count == 2)
				{
					list.AddRange(list3);
				}
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = drawObject as ArcTool;
				if (Math.Abs(arcTool.ArcParam.SweepAngle) <= 180.0)
				{
					list.Add(drawObject);
					break;
				}
				List<ArcTool> list2 = ArcHelper.BreakArcAtBisectionalAngle(arcTool);
				if (list2 != null && list2.Count == 2)
				{
					list.AddRange(list2);
				}
				break;
			}
			}
		}
		return list;
	}

	public static void ResetCAxisValidParameter()
	{
		SetCAxisStatus(bool_2: true);
		bool_1 = false;
		camshapeTool_0 = null;
	}

	public static List<IDrawObject> MergeBevelToSideWhileSideIsZero(CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0 = null, LeadPoint leadPoint_0 = null)
	{
		List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
		if (!closeShapeTool_0.IsOuterShape)
		{
			return list;
		}
		return MergeBevelToSideWhileSideIsZero(list, closeShapeTool_0, list_0);
	}

	public static List<IDrawObject> MergeBevelToSideWhileSideIsZero(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_1 = null, LeadPoint leadPoint_0 = null)
	{
		try
		{
			List<IDrawObject> list = new List<IDrawObject>();
			List<IDrawObject> list2 = new List<IDrawObject>();
			List<int> list3 = new List<int>();
			List<TransitLoopDetail> list4 = new List<TransitLoopDetail>();
			List<List<IDrawObject>> loops = LoopHelper.GetLoops(list_0);
			bool isOuterShape = closeShapeTool_0.IsOuterShape;
			for (int i = 0; i < list_0.Count; i++)
			{
				IDrawObject idrawObject_0 = list_0[i];
				if (LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_0))
				{
					if (idrawObject_0.ShapeParam.Bevel.TopHeight > 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
					{
						IDrawObject drawObject = closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == idrawObject_0.FamilyId);
						if (drawObject == null)
						{
							continue;
						}
						drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
						int int_ = -1;
						int int_2 = -1;
						LeadPoint.GetValidPrevAndNextObjectsIndex(list_0, i, isOuterShape, out int_, out int_2, out var idrawObject_1, out var idrawObject_2);
						if (idrawObject_1 == null && idrawObject_2 == null)
						{
							list.Add(idrawObject_0);
							continue;
						}
						if (idrawObject_1 != null && (list_0[int_].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[int_].ShapeParam.IsGeneratedOrReplacementObject()) && int_ > -1 && !list3.Contains(int_))
						{
							list3.Add(int_);
							int previousIndex = ShapeHelper.GetPreviousIndex(int_, list_0.Count);
							while (list_0[previousIndex].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[previousIndex].ShapeParam.IsGeneratedOrReplacementObject())
							{
								if (!list3.Contains(previousIndex))
								{
									list3.Add(previousIndex);
								}
								previousIndex = ShapeHelper.GetPreviousIndex(previousIndex, list_0.Count);
							}
						}
						if (idrawObject_2 != null && (list_0[int_2].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[int_2].ShapeParam.IsGeneratedOrReplacementObject()) && int_2 > -1 && int_2 < list_0.Count && !list3.Contains(int_2))
						{
							list3.Add(int_2);
							int nextIndex = ShapeHelper.GetNextIndex(int_2, list_0.Count);
							while (list_0[nextIndex].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[nextIndex].ShapeParam.IsGeneratedOrReplacementObject())
							{
								if (!list3.Contains(nextIndex))
								{
									list3.Add(nextIndex);
								}
								nextIndex = ShapeHelper.GetNextIndex(nextIndex, list_0.Count);
							}
						}
						if (drawObject is LineTool && idrawObject_0 is LineTool && (drawObject.ShapeParam as LineParameter).Angle.Round() != (idrawObject_0.ShapeParam as LineParameter).Angle.Round())
						{
							LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
							UnitPoint startPoint = lineParameter.StartPoint;
							lineParameter.StartPoint = lineParameter.EndPoint;
							lineParameter.EndPoint = startPoint;
						}
						else if (drawObject is ArcTool && idrawObject_0 is CurveTool)
						{
							CurveTool curveTool = idrawObject_0 as CurveTool;
							CurveTool curveTool2 = ArcHelper.ConvertArcToCurve(drawObject as ArcTool);
							if (curveTool2.CurveParam.Direction != curveTool.CurveParam.Direction)
							{
								curveTool2.CurveParam.ChangeParameterOrder();
							}
							drawObject = curveTool2;
						}
						else if (drawObject is CurveTool && idrawObject_0 is CurveTool)
						{
							CurveTool curveTool3 = idrawObject_0 as CurveTool;
							CurveTool curveTool4 = drawObject as CurveTool;
							if (curveTool4.CurveParam.Direction != curveTool3.CurveParam.Direction)
							{
								curveTool4.CurveParam.ChangeParameterOrder();
							}
							drawObject = curveTool4;
						}
						list.Add(drawObject);
						list2.Add(drawObject);
					}
					else if (idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.BottomHeight > 0.0)
					{
						IDrawObject drawObject2 = closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == idrawObject_0.FamilyId);
						if (drawObject2 == null)
						{
							continue;
						}
						drawObject2.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
						int int_3 = -1;
						int int_4 = -1;
						LeadPoint.GetValidPrevAndNextObjectsIndex(list_0, i, isOuterShape, out int_3, out int_4, out var idrawObject_3, out var idrawObject_4);
						if (idrawObject_3 == null && idrawObject_4 == null)
						{
							list.Add(idrawObject_0);
							continue;
						}
						if (idrawObject_3 != null && (list_0[int_3].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[int_3].ShapeParam.IsGeneratedOrReplacementObject()) && int_3 > -1 && !list3.Contains(int_3))
						{
							list3.Add(int_3);
							int previousIndex2 = ShapeHelper.GetPreviousIndex(int_3, list_0.Count);
							while (list_0[previousIndex2].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[previousIndex2].ShapeParam.IsGeneratedOrReplacementObject())
							{
								if (!list3.Contains(previousIndex2))
								{
									list3.Add(previousIndex2);
								}
								previousIndex2 = ShapeHelper.GetPreviousIndex(previousIndex2, list_0.Count);
							}
						}
						if (idrawObject_4 != null && (list_0[int_4].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[int_4].ShapeParam.IsGeneratedOrReplacementObject()) && int_4 > -1 && int_4 < list_0.Count && !list3.Contains(int_4))
						{
							list3.Add(int_4);
							int nextIndex2 = ShapeHelper.GetNextIndex(int_4, list_0.Count);
							while (list_0[nextIndex2].OperationMode.Mode == CommonEnums.eOperationMode.Loop || list_0[nextIndex2].ShapeParam.IsGeneratedOrReplacementObject())
							{
								if (!list3.Contains(nextIndex2))
								{
									list3.Add(nextIndex2);
								}
								nextIndex2 = ShapeHelper.GetNextIndex(nextIndex2, list_0.Count);
							}
						}
						if (drawObject2 is LineTool && idrawObject_0 is LineTool && (drawObject2.ShapeParam as LineParameter).Angle.Round() != (idrawObject_0.ShapeParam as LineParameter).Angle.Round())
						{
							LineParameter lineParameter2 = drawObject2.ShapeParam as LineParameter;
							UnitPoint startPoint2 = lineParameter2.StartPoint;
							lineParameter2.StartPoint = lineParameter2.EndPoint;
							lineParameter2.EndPoint = startPoint2;
						}
						else if (drawObject2 is ArcTool && idrawObject_0 is CurveTool)
						{
							CurveTool curveTool5 = idrawObject_0 as CurveTool;
							CurveTool curveTool6 = ArcHelper.ConvertArcToCurve(drawObject2 as ArcTool);
							if (curveTool6.CurveParam.Direction != curveTool5.CurveParam.Direction)
							{
								curveTool6.CurveParam.ChangeParameterOrder();
							}
							drawObject2 = curveTool6;
						}
						else if (drawObject2 is CurveTool && idrawObject_0 is CurveTool)
						{
							CurveTool curveTool7 = idrawObject_0 as CurveTool;
							CurveTool curveTool8 = drawObject2 as CurveTool;
							if (curveTool8.CurveParam.Direction != curveTool7.CurveParam.Direction)
							{
								curveTool8.CurveParam.ChangeParameterOrder();
							}
							drawObject2 = curveTool8;
						}
						list.Add(drawObject2);
						list2.Add(drawObject2);
					}
					else
					{
						list.Add(idrawObject_0);
					}
				}
				else
				{
					list.Add(idrawObject_0);
				}
			}
			List<int> list5 = (from result in list3.Distinct()
				orderby result descending
				select result).ToList();
			for (int num = 0; num < list5.Count; num++)
			{
				int num2 = list5[num];
				if (num2 <= list.Count - 1)
				{
					IDrawObject drawObject3 = list[num2];
					if (!drawObject3.ShapeParam.HasBevel() && drawObject3.ShapeParam.IsGeneratedOrReplacementObject())
					{
						list.RemoveAt(num2);
					}
					else if (drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
					{
						list.RemoveAt(num2);
					}
				}
			}
			if (list2.Count == 0)
			{
				return list_0;
			}
			for (int int_5 = 0; int_5 < list.Count; int_5++)
			{
				IDrawObject drawObject4 = list[int_5];
				if (drawObject4.BevelOperationMode != CommonEnums.BevelOperationMode.Bevel)
				{
					continue;
				}
				int int_6 = int_5 - 1;
				if (int_6 == -1 && isOuterShape)
				{
					int_6 = list.Count - 1;
				}
				int int_7 = int_5 + 1;
				if (int_7 == list.Count && isOuterShape)
				{
					int_7 = 0;
				}
				bool flag = true;
				List<IDrawObject> list_2 = list.ToList();
				IDrawObject drawObject5 = list_0.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == list_2[int_5].FamilyId);
				if (drawObject5 == null)
				{
					drawObject5 = list_2[int_5];
				}
				if (int_6 > -1)
				{
					IDrawObject drawObject6 = list_0.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == list_2[int_6].FamilyId);
					if (drawObject6 == null)
					{
						drawObject6 = list_2[int_6];
						drawObject5 = drawObject4;
					}
					LeadPoint.MeetingPoint meetingPoint_ = LeadPoint.DecideMeetingPoints(drawObject6, drawObject5);
					if (flag = LeadPoint.PerformTransition(ref list_2, list_2[int_6], list_2[int_5], meetingPoint_))
					{
						LeadPoint.PreparePossibleTransitLoopsData(loops, list4, list_2, drawObject6, drawObject5, list_2[int_6], list_2[int_5]);
					}
					if (!flag)
					{
						LineTool lineTool = LeadPoint.TransitWithSingleLine(ref list_2, list_2[int_6], list_2[int_5], meetingPoint_);
						if (lineTool != null)
						{
							if (lineTool.LineParam.Length.RoundToThreePrecision() > 0.0)
							{
								LeadPoint.SetMicroJointOperationMode(list_2[int_6], list_2[int_5], lineTool);
								list_2.Insert(int_5, lineTool);
								int_5++;
								if (int_7 > 0)
								{
									int_7++;
								}
							}
							flag = true;
						}
					}
				}
				if (flag && int_7 < list_2.Count)
				{
					drawObject5 = list_0.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == list_2[int_5].FamilyId);
					if (drawObject5 == null)
					{
						drawObject5 = list_2[int_5];
					}
					IDrawObject drawObject7 = list_0.FirstOrDefault((IDrawObject drawObject8) => drawObject8.FamilyId == list_2[int_7].FamilyId);
					if (drawObject7 == null)
					{
						drawObject7 = list_2[int_7];
						drawObject5 = drawObject4;
					}
					LeadPoint.MeetingPoint meetingPoint_2 = LeadPoint.DecideMeetingPoints(drawObject5, drawObject7);
					if (flag = LeadPoint.PerformTransition(ref list_2, list_2[int_5], list_2[int_7], meetingPoint_2))
					{
						LeadPoint.PreparePossibleTransitLoopsData(loops, list4, list_2, drawObject5, drawObject7, list_2[int_5], list_2[int_7]);
					}
					if (!flag)
					{
						LineTool lineTool2 = LeadPoint.TransitWithSingleLine(ref list_2, list_2[int_5], list_2[int_7], meetingPoint_2);
						if (lineTool2 != null && lineTool2.LineParam.Length.RoundToThreePrecision() > 0.0)
						{
							LeadPoint.SetMicroJointOperationMode(list_2[int_5], list_2[int_7], lineTool2);
							list_2.Insert(int_7, lineTool2);
							int_5++;
							if (int_7 > 0)
							{
								int_7++;
							}
						}
					}
				}
				list = list_2;
			}
			list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW, bool_0: true);
			LeadPoint.GenerateTranistLoop(list4, ref list);
			if (leadPoint_0 is MicroJointLeadPoint || leadPoint_0 is MicroJointCloseShapeLeadPoint)
			{
				list = ShapeHelper.ConvertShapesToLinesAndCurves(list);
			}
			return list;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError("MergeBevelToSideWhileSideIsZero_New", exception_);
			return list_0;
		}
	}

	public static void ExportDrawingObjectsToCSVTextFile(List<IDrawObject> list_0, List<IDrawObject> list_1)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			if (list_1.Contains(drawObject))
			{
				continue;
			}
			if (drawObject.ObjectType == CommonEnums.eShape.Line)
			{
				LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
				stringBuilder.AppendLine($"{1} | {lineParameter.Angle} | {lineParameter.Angle}");
			}
			else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
			{
				CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
				if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
				{
					stringBuilder.AppendLine($"{2} | {curveParameter.StartAngle} | {curveParameter.EndAngle}");
				}
				else
				{
					stringBuilder.AppendLine($"{3} | {curveParameter.StartAngle} | {curveParameter.EndAngle}");
				}
			}
		}
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		if (!string.IsNullOrEmpty(folderPath))
		{
			string string_ = Path.Combine(folderPath, "C-Axis CSV.txt");
			DebugHelper.WriteToFile(stringBuilder.ToString(), string_, bool_0: true);
		}
	}

	[CompilerGenerated]
	private static bool smethod_28(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_29(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_30(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_31(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_32(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_33(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom;
		}
		return false;
	}

	[CompilerGenerated]
	private static double smethod_34(KeyValuePair<int, IDrawObject> keyValuePair_0)
	{
		return ShapeHelper.GetStartPoint(keyValuePair_0.Value).YWhole;
	}

	[CompilerGenerated]
	private static int smethod_35(KeyValuePair<int, IDrawObject> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_36(KeyValuePair<int, IDrawObject> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static string smethod_37(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Id;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_38(IDrawObject idrawObject_0)
	{
		return idrawObject_0;
	}

	[CompilerGenerated]
	private static bool smethod_39(IDrawObject idrawObject_0)
	{
		return BevelShapeHelper.HasTopBevel(idrawObject_0.ShapeParam.Bevel);
	}

	[CompilerGenerated]
	private static bool smethod_40(IDrawObject idrawObject_0)
	{
		return BevelShapeHelper.HasBottomBevel(idrawObject_0.ShapeParam.Bevel);
	}

	[CompilerGenerated]
	private static bool smethod_41(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects.All((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.HasBevel() && LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_0));
	}

	[CompilerGenerated]
	private static bool smethod_42(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.HasBevel())
		{
			return LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_0);
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_43(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Top;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_44(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return LeadPoint.GetTransitType(idrawObject_0) == BevelCuttingType.Bottom;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_45(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_46(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_47(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.IsGeneratedObject();
	}

	[CompilerGenerated]
	private static bool smethod_48(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_49(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_50(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.IsGeneratedObject();
	}

	[CompilerGenerated]
	private static bool smethod_51(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Arc;
	}

	[CompilerGenerated]
	private static int smethod_52(int int_0)
	{
		return int_0;
	}
}
