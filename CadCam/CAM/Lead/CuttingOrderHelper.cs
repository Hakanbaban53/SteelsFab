using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.CAM.Lead;

public class CuttingOrderHelper
{
	internal class Class1565
	{
		[CompilerGenerated]
		private UnitPoint unitPoint_0;

		[CompilerGenerated]
		private IDrawObject idrawObject_0;

		[CompilerGenerated]
		private double double_0;

		public UnitPoint UnitPoint_0
		{
			[CompilerGenerated]
			get
			{
				return unitPoint_0;
			}
			[CompilerGenerated]
			set
			{
				unitPoint_0 = value;
			}
		}

		public IDrawObject IDrawObject_0
		{
			[CompilerGenerated]
			get
			{
				return idrawObject_0;
			}
			[CompilerGenerated]
			set
			{
				idrawObject_0 = value;
			}
		}

		public double Double_0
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
	}

	private class Class1566 : IComparer<UnitPoint>
	{
		[CompilerGenerated]
		private CommonEnums.LeadLocationStrategy leadLocationStrategy_0;

		private CommonEnums.LeadLocationStrategy LeadLocationStrategy_0
		{
			[CompilerGenerated]
			get
			{
				return leadLocationStrategy_0;
			}
			[CompilerGenerated]
			set
			{
				leadLocationStrategy_0 = value;
			}
		}

		public Class1566(CommonEnums.LeadLocationStrategy leadLocationStrategy_1)
		{
			LeadLocationStrategy_0 = leadLocationStrategy_1;
		}

		public int Compare(UnitPoint x, UnitPoint y)
		{
			if (x.EqualsInPrecision4(y))
			{
				return -1;
			}
			switch (LeadLocationStrategy_0)
			{
			default:
				return -1;
			case CommonEnums.LeadLocationStrategy.BottomRight:
				if (x.Y.EqualsInPrecision4(y.Y))
				{
					if (x.X.GreaterThanInP4(y.X))
					{
						return -1;
					}
					return 1;
				}
				if (x.Y.LessThanInP4(y.Y) && x.X.GreaterThanInP4(y.X))
				{
					return -1;
				}
				return 1;
			case CommonEnums.LeadLocationStrategy.RightBottom:
				if (x.X.EqualsInPrecision4(y.X))
				{
					if (x.Y.LessThanInP4(y.Y))
					{
						return -1;
					}
					return 1;
				}
				if (x.X.GreaterThanInP4(y.X) && x.Y.LessThanInP4(y.Y))
				{
					return -1;
				}
				return 1;
			case CommonEnums.LeadLocationStrategy.BottomLeft:
				if (x.Y.EqualsInPrecision4(y.Y))
				{
					if (x.X.LessThanInP4(y.X))
					{
						return -1;
					}
					return 1;
				}
				if (x.Y.LessThanInP4(y.Y) && x.X.LessThanInP4(y.X))
				{
					return -1;
				}
				return 1;
			case CommonEnums.LeadLocationStrategy.LeftBottom:
				if (x.X.EqualsInPrecision4(y.X))
				{
					if (x.Y.LessThanInP4(y.Y))
					{
						return -1;
					}
					return 1;
				}
				if (x.X.LessThanInP4(y.X) && x.Y.LessThanInP4(y.Y))
				{
					return -1;
				}
				return 1;
			case CommonEnums.LeadLocationStrategy.TopLeft:
				if (x.Y.EqualsInPrecision4(y.Y))
				{
					if (x.X.LessThanInP4(y.X))
					{
						return -1;
					}
					return 1;
				}
				if (x.Y.GreaterThanInP4(y.Y) && x.X.LessThanInP4(y.X))
				{
					return -1;
				}
				return 1;
			case CommonEnums.LeadLocationStrategy.LeftTop:
				if (x.X.EqualsInPrecision4(y.X))
				{
					if (x.Y.GreaterThanInP4(y.Y))
					{
						return -1;
					}
					return 1;
				}
				if (x.X.LessThanInP4(y.X) && x.Y.GreaterThanInP4(y.Y))
				{
					return -1;
				}
				return 1;
			case CommonEnums.LeadLocationStrategy.TopRight:
				if (x.Y.EqualsInPrecision4(y.Y))
				{
					if (x.X.GreaterThanInP4(y.X))
					{
						return -1;
					}
					return 1;
				}
				if (x.Y.GreaterThanInP4(y.Y) && x.X.GreaterThanInP4(y.X))
				{
					return -1;
				}
				return 1;
			case CommonEnums.LeadLocationStrategy.RightTop:
				if (x.X.EqualsInPrecision4(y.X))
				{
					if (x.Y.GreaterThanInP4(y.Y))
					{
						return -1;
					}
					return 1;
				}
				if (x.X.GreaterThanInP4(y.X) && x.Y.GreaterThanInP4(y.Y))
				{
					return -1;
				}
				return 1;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1567
	{
		public List<CloseShapeTool> list_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			list_0.Remove(closeShapeTool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1568
	{
		public CAMShapeTool camshapeTool_0;

		public CloseShapeTool closeShapeTool_0;

		public IEnumerable<CloseShapeTool> method_0(CAMShapeTool camshapeTool_1)
		{
			return from closeShapeTool_1 in camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects
				where closeShapeTool_1.BoundingBox.ContainsIn4Precision(camshapeTool_0.BoundingBox)
				where closeShapeTool_0 == null || closeShapeTool_0.BoundingBox.ContainsIn4Precision(closeShapeTool_1.BoundingBox)
				select closeShapeTool_1;
		}

		public bool method_1(CloseShapeTool closeShapeTool_1)
		{
			return closeShapeTool_1.BoundingBox.ContainsIn4Precision(camshapeTool_0.BoundingBox);
		}

		public bool method_2(CloseShapeTool closeShapeTool_1)
		{
			if (closeShapeTool_0 != null)
			{
				return closeShapeTool_0.BoundingBox.ContainsIn4Precision(closeShapeTool_1.BoundingBox);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1569
	{
		public CAMShapeTool shape;
	}

	[CompilerGenerated]
	private sealed class Class1570
	{
		public Class1569 class1569_0;

		public CloseShapeTool closeShapeTool_0;

		public IEnumerable<CloseShapeTool> method_0(CAMShapeTool camshapeTool_0)
		{
			return from closeShapeTool_1 in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects
				where closeShapeTool_1.BoundingBox.ContainsIn4Precision(class1569_0.shape.BoundingBox)
				where closeShapeTool_0 == null || closeShapeTool_0.BoundingBox.ContainsIn4Precision(closeShapeTool_1.BoundingBox)
				select closeShapeTool_1;
		}

		public bool method_1(CloseShapeTool closeShapeTool_1)
		{
			return closeShapeTool_1.BoundingBox.ContainsIn4Precision(class1569_0.shape.BoundingBox);
		}

		public bool method_2(CloseShapeTool closeShapeTool_1)
		{
			if (closeShapeTool_0 != null)
			{
				return closeShapeTool_0.BoundingBox.ContainsIn4Precision(closeShapeTool_1.BoundingBox);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1571
	{
		public RectangleF rectangleF_0;

		public List<IDrawObject> list_0;

		public Dictionary<string, UnitPoint[]> dictionary_0;

		private static Func<UnitPoint, double> func_0;

		private static Func<UnitPoint, double> func_1;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return Math.Abs(unitPoint_0.Y - rectangleF_0.Top) < CommonConstants.MMScan;
		}

		public double method_1(IDrawObject idrawObject_0)
		{
			return dictionary_0[idrawObject_0.Id].Min((UnitPoint unitPoint_0) => unitPoint_0.Y.RoundToThreePrecision());
		}

		public double method_2(IDrawObject idrawObject_0)
		{
			return dictionary_0[idrawObject_0.Id].Max((UnitPoint unitPoint_0) => unitPoint_0.X.RoundToThreePrecision());
		}

		public void method_3(IDrawObject idrawObject_0)
		{
			if (!list_0.Contains(idrawObject_0))
			{
				list_0.Add(idrawObject_0);
			}
		}

		private static double smethod_0(UnitPoint unitPoint_0)
		{
			return unitPoint_0.Y.RoundToThreePrecision();
		}

		private static double smethod_1(UnitPoint unitPoint_0)
		{
			return unitPoint_0.X.RoundToThreePrecision();
		}
	}

	[CompilerGenerated]
	private sealed class Class1572
	{
		public UnitPoint unitPoint_0;

		public bool method_0(Tuple<IDrawObject, List<UnitPoint>> tuple_0)
		{
			return tuple_0.Item2.Exists((UnitPoint unitPoint_1) => unitPoint_1.EqualsInPrecision4(unitPoint_0));
		}

		public bool method_1(UnitPoint unitPoint_1)
		{
			return unitPoint_1.EqualsInPrecision4(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1573
	{
		public int int_0;

		public double method_0(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.YWhole, int_0);
		}

		public double method_1(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.XWhole, int_0);
		}

		public double method_2(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.XWhole, int_0);
		}

		public double method_3(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.YWhole, int_0);
		}

		public double method_4(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.YWhole, int_0);
		}

		public double method_5(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.XWhole, int_0);
		}

		public double method_6(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.XWhole, int_0);
		}

		public double method_7(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.YWhole, int_0);
		}

		public double method_8(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.YWhole, int_0);
		}

		public double method_9(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.XWhole, int_0);
		}

		public double method_10(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.XWhole, int_0);
		}

		public double method_11(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.YWhole, int_0);
		}

		public double method_12(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.YWhole, int_0);
		}

		public double method_13(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.XWhole, int_0);
		}

		public double method_14(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.XWhole, int_0);
		}

		public double method_15(UnitPoint unitPoint_0)
		{
			return smethod_48(unitPoint_0.YWhole, int_0);
		}
	}

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_2;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_3;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_4;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_5;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_6;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_7;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_8;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_9;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_10;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_11;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_12;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_13;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_14;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_15;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_16;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_17;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_18;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_19;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_20;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_21;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_22;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_23;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_24;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_25;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_26;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_27;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_28;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_29;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_30;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_31;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_32;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_33;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_34;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_35;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_36;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_37;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_38;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_39;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_40;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_41;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_42;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_43;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_44;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_45;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_46;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_47;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_48;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_49;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_50;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_51;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_52;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_53;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_54;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_55;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_56;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_57;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_58;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_59;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_60;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_61;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_62;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_63;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_64;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_65;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_66;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_67;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_68;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_69;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_70;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_71;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_72;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_73;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_74;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_75;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_76;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_77;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_78;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_79;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_80;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_81;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_82;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_83;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_84;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_85;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_86;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_87;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_88;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_89;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_90;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_91;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_92;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_93;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_94;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_95;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_96;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_97;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_98;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_99;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_100;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_101;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_102;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_103;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_104;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_105;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_106;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_107;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_108;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_109;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_110;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_111;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_112;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_113;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_114;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_115;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_116;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_117;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_118;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_119;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_120;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_121;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_122;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_123;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_124;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_125;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_126;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_127;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_128;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_129;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_130;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_131;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_132;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_133;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_134;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_135;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_136;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_137;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_138;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_139;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_140;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_141;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_142;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_143;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_144;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_145;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_146;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_147;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_148;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_149;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_150;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_151;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_152;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_153;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_154;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_155;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_156;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_157;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_158;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_159;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_160;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_161;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_162;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_163;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_164;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_165;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_166;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_167;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_168;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_169;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_170;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_171;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_172;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_173;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_174;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_175;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_176;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_177;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_178;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_179;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_180;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_181;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_182;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_183;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_184;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_185;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_186;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_187;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_188;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, CloseShapeTool> func_189;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_190;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_191;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_192;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_193;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_194;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_195;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_196;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_197;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_198;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_199;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_200;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_201;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_202;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_203;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_204;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_205;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_206;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_207;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_208;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_209;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_210;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_211;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_212;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_213;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_214;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_215;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_216;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_217;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_218;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_219;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_220;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_221;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_222;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_223;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_224;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_225;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_226;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_227;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_228;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_229;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_230;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_231;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_232;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_233;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_234;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_235;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_236;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_237;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, CloseShapeTool> func_238;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_239;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_240;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_241;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_242;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_243;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_244;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_245;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_246;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_247;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_248;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_249;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_250;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_251;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_252;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_253;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_254;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_255;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_256;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_257;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_258;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_259;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_260;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_261;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_262;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_263;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_264;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_265;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_266;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_267;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_268;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_269;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_270;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_271;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_272;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_273;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_274;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_275;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_276;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_277;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_278;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_279;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_280;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_281;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_282;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_283;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_284;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_285;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_286;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, CloseShapeTool> func_287;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_288;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_289;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_290;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_291;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_292;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_293;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_294;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_295;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_296;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_297;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_298;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_299;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_300;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_301;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_302;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_303;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_304;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_305;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_306;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_307;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_308;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_309;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_310;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_311;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_312;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_313;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_314;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_315;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_316;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_317;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_318;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_319;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_320;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_321;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_322;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_323;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_324;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_325;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_326;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_327;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_328;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_329;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_330;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_331;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_332;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_333;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_334;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_335;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, CloseShapeTool> func_336;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_337;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_338;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_339;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_340;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_341;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_342;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_343;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_344;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_345;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_346;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_347;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_348;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_349;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_350;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_351;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_352;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_353;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_354;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_355;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_356;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_357;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_358;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_359;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_360;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_361;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_362;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_363;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_364;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_365;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_366;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_367;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, double> func_368;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, CloseShapeTool> func_369;

	[CompilerGenerated]
	private static Func<CuttingOrderLeadPointData, CloseShapeTool> func_370;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_371;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_372;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_373;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_374;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_375;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, List<UnitPoint>>, IDrawObject> func_376;

	[CompilerGenerated]
	private static Func<Tuple<Tuple<IDrawObject, List<UnitPoint>>, double>, double> func_377;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_378;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_379;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_380;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_381;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_382;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_383;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_384;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_385;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_386;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_387;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_388;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_389;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_390;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_391;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_392;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_393;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_0;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_1;

	public static List<CloseShapeTool> GetInnerCloseShapesInCuttingOrder(IEnumerable<CloseShapeTool> ienumerable_0, Configuration configuration_0)
	{
		new List<CAMShapeTool>();
		foreach (CloseShapeTool item in ienumerable_0)
		{
			item.Children.Clear();
		}
		return smethod_16(configuration_0.InnerCuttingStrategy, configuration_0.InnerXAxisDirection, configuration_0.InnerYAxisDirection, ienumerable_0);
	}

	public static List<CloseShapeTool> OrderShapesAccordingToNearestNeighborAlgorithm(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, List<CloseShapeTool> list_0)
	{
		return smethod_26(axisDirection_0, axisDirection_1, list_0);
	}

	public static List<CloseShapeTool> GetShapesInChildToParentOrder(List<CloseShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count != 0 && list_0.Count != 1)
		{
			list_0 = list_0.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingBox.Area()).ToList();
			foreach (CloseShapeTool item in list_0.ToList())
			{
				List<CloseShapeTool> list = smethod_0(item, list_0);
				if (list.Count != 0)
				{
					if (list.Count > 1)
					{
						list = GetShapesInChildToParentOrder(list);
					}
					list.ForEach((CloseShapeTool closeShapeTool_0) =>
					{
						list_0.Remove(closeShapeTool_0);
					});
					int index = list_0.IndexOf(item);
					list_0.InsertRange(index, list);
				}
			}
			return list_0;
		}
		return list_0;
	}

	private static List<CloseShapeTool> smethod_0(CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0)
	{
		double tolerance = 0.1;
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		foreach (CloseShapeTool item in list_0)
		{
			if (closeShapeTool_0 != item && closeShapeTool_0.CurrentLocation.IntersectsWith(item.CurrentLocation))
			{
				IntersectionDetail intersectionDetail = closeShapeTool_0.CloseShapeGeometry.FillContainsWithDetail(item.CloseShapeGeometry, tolerance, ToleranceType.Absolute);
				if (intersectionDetail == IntersectionDetail.FullyContains)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	internal static List<CAMShapeTool> smethod_1(List<CAMShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			List<CAMShapeTool> list = new List<CAMShapeTool>();
			List<CAMShapeTool> list2 = list_0.Where((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.HasHoles).ToList();
			for (int num = 0; num < list2.Count; num++)
			{
				CAMShapeTool cAMShapeTool = list2[num];
				if (cAMShapeTool == null)
				{
					continue;
				}
				List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
				if (closedShapeInnerObjects != null && closedShapeInnerObjects.Count != 0)
				{
					for (int num2 = 0; num2 < closedShapeInnerObjects.Count; num2++)
					{
						closedShapeInnerObjects[num2]?.Children.Clear();
					}
				}
			}
			for (int num3 = 0; num3 < list_0.Count; num3++)
			{
				CAMShapeTool camshapeTool_0 = list_0[num3];
				if (camshapeTool_0 == null)
				{
					continue;
				}
				CloseShapeTool closeShapeTool_0 = null;
				foreach (CloseShapeTool item in list2.SelectMany((CAMShapeTool cAMShapeTool2) => from closeShapeTool in cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects
					where closeShapeTool.BoundingBox.ContainsIn4Precision(camshapeTool_0.BoundingBox)
					where closeShapeTool_0 == null || closeShapeTool_0.BoundingBox.ContainsIn4Precision(closeShapeTool.BoundingBox)
					select closeShapeTool))
				{
					closeShapeTool_0 = item;
				}
				if (closeShapeTool_0 != null)
				{
					closeShapeTool_0.Children.Add(camshapeTool_0);
				}
				else
				{
					list.Add(camshapeTool_0);
				}
			}
			return list;
		}
		return null;
	}

	public static List<CAMShapeTool> GetShapesInCuttingOrder(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		if (ienumerable_0 != null && ienumerable_0.Count() != 0)
		{
			Configuration configuration = Configuration.GetConfiguration();
			List<CAMShapeTool> list = new List<CAMShapeTool>();
			foreach (CAMShapeTool item in ienumerable_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.HasHoles))
			{
				foreach (CloseShapeTool closedShapeInnerObject in item.CAMShapeParam.ClosedShapeInnerObjects)
				{
					closedShapeInnerObject.Children.Clear();
				}
				list.Add(item);
			}
			List<CAMShapeTool> list2 = new List<CAMShapeTool>();
			foreach (CAMShapeTool shape in ienumerable_0)
			{
				CloseShapeTool closeShapeTool_0 = null;
				foreach (CloseShapeTool item2 in list.SelectMany((CAMShapeTool camshapeTool_0) => from closeShapeTool in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects
					where closeShapeTool.BoundingBox.ContainsIn4Precision(shape.BoundingBox)
					where closeShapeTool_0 == null || closeShapeTool_0.BoundingBox.ContainsIn4Precision(closeShapeTool.BoundingBox)
					select closeShapeTool))
				{
					closeShapeTool_0 = item2;
				}
				if (closeShapeTool_0 != null)
				{
					closeShapeTool_0.Children.Add(shape);
				}
				else
				{
					list2.Add(shape);
				}
			}
			list2 = SetShapesInOrder(list2, configuration);
			List<CAMShapeTool> list_ = new List<CAMShapeTool>();
			GetShapes(list2, ref list_);
			return list_;
		}
		return new List<CAMShapeTool>();
	}

	[Obsolete]
	public static List<CAMShapeTool> SetShapesInOrder_Backup(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
	{
		List<CAMShapeTool> list;
		if (configuration_0.CuttingStrategy == CommonEnums.CuttingStrategy.Strategy2)
		{
			list = smethod_8(ienumerable_0, configuration_0);
			{
				foreach (CAMShapeTool item in list.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0))
				{
					List<CloseShapeTool> list2 = smethod_20(item.CAMShapeParam.ClosedShapeInnerObjects, configuration_0);
					item.CAMShapeParam.ClosedShapeInnerObjects.Clear();
					item.CAMShapeParam.ClosedShapeInnerObjects.AddRange(list2);
					foreach (CloseShapeTool item2 in list2.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Children.Count > 0))
					{
						List<CAMShapeTool> collection = SetShapesInOrder(item2.Children, configuration_0);
						item2.Children.Clear();
						item2.Children.AddRange(collection);
					}
				}
				return list;
			}
		}
		if (configuration_0.CuttingStrategy == CommonEnums.CuttingStrategy.Strategy3)
		{
			list = smethod_10(ienumerable_0, configuration_0);
			{
				foreach (CAMShapeTool item3 in list.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0))
				{
					List<CloseShapeTool> list3 = smethod_21(item3.CAMShapeParam.ClosedShapeInnerObjects, configuration_0);
					item3.CAMShapeParam.ClosedShapeInnerObjects.Clear();
					item3.CAMShapeParam.ClosedShapeInnerObjects.AddRange(list3);
					foreach (CloseShapeTool item4 in list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Children.Count > 0))
					{
						List<CAMShapeTool> collection2 = SetShapesInOrder(item4.Children, configuration_0);
						item4.Children.Clear();
						item4.Children.AddRange(collection2);
					}
				}
				return list;
			}
		}
		if (configuration_0.CuttingStrategy == CommonEnums.CuttingStrategy.Strategy4)
		{
			list = smethod_12(ienumerable_0, configuration_0);
			{
				foreach (CAMShapeTool item5 in list.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0))
				{
					List<CloseShapeTool> list4 = smethod_24(item5.CAMShapeParam.ClosedShapeInnerObjects, configuration_0);
					item5.CAMShapeParam.ClosedShapeInnerObjects.Clear();
					item5.CAMShapeParam.ClosedShapeInnerObjects.AddRange(list4);
					foreach (CloseShapeTool item6 in list4.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Children.Count > 0))
					{
						List<CAMShapeTool> collection3 = SetShapesInOrder(item6.Children, configuration_0);
						item6.Children.Clear();
						item6.Children.AddRange(collection3);
					}
				}
				return list;
			}
		}
		list = smethod_6(ienumerable_0, configuration_0);
		foreach (CAMShapeTool item7 in list.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0))
		{
			List<CloseShapeTool> list5 = smethod_17(item7.CAMShapeParam.ClosedShapeInnerObjects, configuration_0);
			item7.CAMShapeParam.ClosedShapeInnerObjects.Clear();
			item7.CAMShapeParam.ClosedShapeInnerObjects.AddRange(list5);
			foreach (CloseShapeTool item8 in list5.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Children.Count > 0))
			{
				List<CAMShapeTool> collection4 = SetShapesInOrder(item8.Children, configuration_0);
				item8.Children.Clear();
				item8.Children.AddRange(collection4);
			}
		}
		return list;
	}

	public static List<CAMShapeTool> SetShapesInOrder(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
	{
		if (!ienumerable_0.Any())
		{
			return ienumerable_0.ToList();
		}
		List<CAMShapeTool> list = null;
		switch (configuration_0.CuttingStrategy)
		{
		case CommonEnums.CuttingStrategy.Strategy1:
			list = smethod_6(ienumerable_0, configuration_0);
			break;
		case CommonEnums.CuttingStrategy.Strategy2:
			list = smethod_8(ienumerable_0, configuration_0);
			break;
		case CommonEnums.CuttingStrategy.Strategy3:
			list = smethod_10(ienumerable_0, configuration_0);
			break;
		case CommonEnums.CuttingStrategy.Strategy4:
			list = smethod_12(ienumerable_0, configuration_0);
			break;
		}
		foreach (CAMShapeTool item in list.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0))
		{
			List<CloseShapeTool> list2 = smethod_16(configuration_0.InnerCuttingStrategy, configuration_0.InnerXAxisDirection, configuration_0.InnerYAxisDirection, item.CAMShapeParam.ClosedShapeInnerObjects);
			item.CAMShapeParam.ClosedShapeInnerObjects.Clear();
			item.CAMShapeParam.ClosedShapeInnerObjects.AddRange(list2);
			foreach (CloseShapeTool item2 in list2.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Children.Count > 0))
			{
				List<CAMShapeTool> collection = SetShapesInOrder(item2.Children, configuration_0);
				item2.Children.Clear();
				item2.Children.AddRange(collection);
			}
			List<CloseShapeTool> collection2 = smethod_16(CommonEnums.CuttingStrategy.Strategy5, configuration_0.InnerXAxisDirection, configuration_0.InnerYAxisDirection, item.CAMShapeParam.MarkingShapes);
			item.CAMShapeParam.MarkingShapes.Clear();
			item.CAMShapeParam.MarkingShapes.AddRange(collection2);
			List<CloseShapeTool> collection3 = smethod_16(CommonEnums.CuttingStrategy.Strategy5, configuration_0.InnerXAxisDirection, configuration_0.InnerYAxisDirection, item.CAMShapeParam.OpenShapes);
			item.CAMShapeParam.OpenShapes.Clear();
			item.CAMShapeParam.OpenShapes.AddRange(collection3);
		}
		return list;
	}

	internal static List<CAMShapeTool> smethod_2(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, List<CAMShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count >= 2)
		{
			List<CAMShapeTool> result = null;
			switch (cuttingStrategy_0)
			{
			case CommonEnums.CuttingStrategy.Strategy1:
				result = smethod_7(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy2:
				result = smethod_9(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy3:
				result = smethod_11(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy4:
				result = smethod_13(axisDirection_0, axisDirection_1, list_0);
				break;
			}
			return result;
		}
		return list_0;
	}

	internal static List<CAMShapeTool> smethod_3(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, List<CAMShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count >= 2)
		{
			List<CAMShapeTool> result = null;
			switch (cuttingStrategy_0)
			{
			case CommonEnums.CuttingStrategy.Strategy1:
				result = smethod_7(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy2:
				result = smethod_9(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy3:
				result = smethod_11(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy4:
				result = smethod_13(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy5:
				result = smethod_15(axisDirection_0, axisDirection_1, list_0);
				break;
			}
			return result;
		}
		return list_0;
	}

	internal static List<CloseShapeTool> smethod_4(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, List<CloseShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count >= 2)
		{
			List<CloseShapeTool> result = null;
			switch (cuttingStrategy_0)
			{
			case CommonEnums.CuttingStrategy.Strategy1:
				result = smethod_18(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy2:
				result = SetCloseShapesAsStrategy2(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy3:
				result = smethod_22(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy4:
				result = SetCloseShapesAsStrategy4(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy5:
				result = smethod_26(axisDirection_0, axisDirection_1, list_0);
				break;
			}
			return result;
		}
		return list_0;
	}

	internal static List<CloseShapeTool> smethod_5(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, List<CloseShapeTool> list_0)
	{
		if (list_0 != null && list_0.Count >= 2)
		{
			List<CloseShapeTool> result = null;
			switch (cuttingStrategy_0)
			{
			case CommonEnums.CuttingStrategy.Strategy1:
				result = smethod_19(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy2:
				result = SetCloseShapesAsStrategy2ForLeadPoint(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy3:
				result = smethod_23(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy4:
				result = SetCloseShapesAsStrategy4ForLeadPoint(axisDirection_0, axisDirection_1, list_0);
				break;
			case CommonEnums.CuttingStrategy.Strategy5:
				result = smethod_27(axisDirection_0, axisDirection_1, list_0);
				break;
			}
			return result;
		}
		return list_0;
	}

	private static List<CAMShapeTool> smethod_6(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
	{
		if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
			{
				return (from camshapeTool_0 in ienumerable_0
					orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
					select camshapeTool_0).ToList();
			}
			return (from camshapeTool_0 in ienumerable_0
				orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Top.Round()
				select camshapeTool_0).ToList();
		}
		if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			return (from camshapeTool_0 in ienumerable_0
				orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round()
				select camshapeTool_0).ToList();
		}
		return (from camshapeTool_0 in ienumerable_0
			orderby camshapeTool_0.BoundingBox.Bottom.Round() descending
			orderby camshapeTool_0.BoundingBox.Right.Round() descending
			select camshapeTool_0).ToList();
	}

	private static List<CAMShapeTool> smethod_7(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CAMShapeTool> ienumerable_0)
	{
		if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
		{
			if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
			{
				return (from camshapeTool_0 in ienumerable_0
					orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
					select camshapeTool_0).ToList();
			}
			return (from camshapeTool_0 in ienumerable_0
				orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Top.Round()
				select camshapeTool_0).ToList();
		}
		if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			return (from camshapeTool_0 in ienumerable_0
				orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round()
				select camshapeTool_0).ToList();
		}
		return (from camshapeTool_0 in ienumerable_0
			orderby camshapeTool_0.BoundingBox.Bottom.Round() descending
			orderby camshapeTool_0.BoundingBox.Right.Round() descending
			select camshapeTool_0).ToList();
	}

	private static List<CAMShapeTool> smethod_8(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
	{
		List<CAMShapeTool> list2;
		if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
			{
				List<CAMShapeTool> list = new List<CAMShapeTool>();
				list2 = ienumerable_0.ToList();
				bool flag = false;
				while (true)
				{
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
						select camshapeTool_0).ToList();
					if ((list.Count == 0 || flag) && list2.Any())
					{
						flag = false;
						list.Add(list2[0]);
						list2.RemoveAt(0);
					}
					while (true)
					{
						if (list2.Count > 0)
						{
							int num = 0;
							while (num < list2.Count)
							{
								CAMShapeTool cAMShapeTool = list2[0];
								if (!(cAMShapeTool.BoundingBox.Y < list[list.Count - 1].BoundingBox.Y))
								{
									list.Add(cAMShapeTool);
									list2.Remove(cAMShapeTool);
									num = -1;
									num = 0;
									continue;
								}
								goto IL_00fa;
							}
							if (list2.Count != 0)
							{
								goto IL_00fa;
							}
						}
						return list;
						IL_00fa:
						list2 = (from camshapeTool_0 in list2
							orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending
							select camshapeTool_0).ToList();
						list.Add(list2[0]);
						list2.RemoveAt(0);
						for (int num2 = 0; num2 < list2.Count; num2 = 0)
						{
							CAMShapeTool cAMShapeTool2 = list2[0];
							if (!(cAMShapeTool2.BoundingBox.Bottom <= list[list.Count - 1].BoundingBox.Bottom))
							{
								goto end_IL_01b6;
							}
							list.Add(cAMShapeTool2);
							list2.Remove(cAMShapeTool2);
							num2 = -1;
						}
						continue;
						end_IL_01b6:
						break;
					}
					flag = true;
				}
			}
			List<CAMShapeTool> list3 = new List<CAMShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending
					select camshapeTool_0).ToList();
				if (list3.Count == 0)
				{
					list3.Add(list2[0]);
					list2.RemoveAt(0);
				}
				while (true)
				{
					if (list2.Count > 0)
					{
						int num3 = 0;
						while (num3 < list2.Count)
						{
							CAMShapeTool cAMShapeTool3 = list2[0];
							if (!(cAMShapeTool3.BoundingBox.Y > list3[list3.Count - 1].BoundingBox.Y))
							{
								list3.Add(cAMShapeTool3);
								list2.Remove(cAMShapeTool3);
								num3 = -1;
								num3 = 0;
								continue;
							}
							goto IL_02c4;
						}
						if (list2.Count != 0)
						{
							goto IL_02c4;
						}
					}
					return list3;
					IL_02c4:
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
						select camshapeTool_0).ToList();
					list3.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num4 = 0; num4 < list2.Count; num4 = 0)
					{
						CAMShapeTool cAMShapeTool4 = list2[0];
						if (cAMShapeTool4.BoundingBox.Bottom < list3[list3.Count - 1].BoundingBox.Bottom)
						{
							goto end_IL_0387;
						}
						list3.Add(cAMShapeTool4);
						list2.Remove(cAMShapeTool4);
						num4 = -1;
					}
					continue;
					end_IL_0387:
					break;
				}
			}
		}
		if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			List<CAMShapeTool> list4 = new List<CAMShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round()
					select camshapeTool_0).ToList();
				list4.Add(list2[0]);
				list2.RemoveAt(0);
				while (true)
				{
					if (list2.Count > 0)
					{
						int num5 = 0;
						while (num5 < list2.Count)
						{
							CAMShapeTool cAMShapeTool5 = list2[0];
							if (!(cAMShapeTool5.BoundingBox.Y < list4[list4.Count - 1].BoundingBox.Y))
							{
								list4.Add(cAMShapeTool5);
								list2.Remove(cAMShapeTool5);
								num5 = -1;
								num5 = 0;
								continue;
							}
							goto IL_048e;
						}
						if (list2.Count != 0)
						{
							goto IL_048e;
						}
					}
					return list4;
					IL_048e:
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round() descending
						select camshapeTool_0).ToList();
					list4.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num6 = 0; num6 < list2.Count; num6 = 0)
					{
						CAMShapeTool cAMShapeTool6 = list2[0];
						if (cAMShapeTool6.BoundingBox.Bottom > list4[list4.Count - 1].BoundingBox.Bottom)
						{
							goto end_IL_0551;
						}
						list4.Add(cAMShapeTool6);
						list2.Remove(cAMShapeTool6);
						num6 = -1;
					}
					continue;
					end_IL_0551:
					break;
				}
			}
		}
		List<CAMShapeTool> list5 = new List<CAMShapeTool>();
		list2 = ienumerable_0.ToList();
		while (true)
		{
			list2 = (from camshapeTool_0 in list2
				orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round() descending
				select camshapeTool_0).ToList();
			if (list5.Count == 0)
			{
				list5.Add(list2[0]);
				list2.RemoveAt(0);
			}
			while (true)
			{
				if (list2.Count > 0)
				{
					int num7 = 0;
					while (num7 < list2.Count)
					{
						CAMShapeTool cAMShapeTool7 = list2[0];
						if (!(cAMShapeTool7.BoundingBox.Y > list5[list5.Count - 1].BoundingBox.Y))
						{
							list5.Add(cAMShapeTool7);
							list2.Remove(cAMShapeTool7);
							num7 = -1;
							num7 = 0;
							continue;
						}
						goto IL_0659;
					}
					if (list2.Count != 0)
					{
						goto IL_0659;
					}
				}
				return list5;
				IL_0659:
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round()
					select camshapeTool_0).ToList();
				list5.Add(list2[0]);
				list2.RemoveAt(0);
				for (int num8 = 0; num8 < list2.Count; num8 = 0)
				{
					CAMShapeTool cAMShapeTool8 = list2[0];
					if (cAMShapeTool8.BoundingBox.Bottom < list5[list5.Count - 1].BoundingBox.Bottom)
					{
						goto end_IL_071c;
					}
					list5.Add(cAMShapeTool8);
					list2.Remove(cAMShapeTool8);
					num8 = -1;
				}
				continue;
				end_IL_071c:
				break;
			}
		}
	}

	private static List<CAMShapeTool> smethod_9(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list2;
		if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
		{
			if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
			{
				List<CAMShapeTool> list = new List<CAMShapeTool>();
				list2 = ienumerable_0.ToList();
				bool flag = false;
				while (true)
				{
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
						select camshapeTool_0).ToList();
					if (list.Count == 0 || flag)
					{
						flag = false;
						list.Add(list2[0]);
						list2.RemoveAt(0);
					}
					while (true)
					{
						if (list2.Count > 0)
						{
							int num = 0;
							while (num < list2.Count)
							{
								CAMShapeTool cAMShapeTool = list2[0];
								if (!(cAMShapeTool.BoundingBox.Y < list[list.Count - 1].BoundingBox.Y))
								{
									list.Add(cAMShapeTool);
									list2.Remove(cAMShapeTool);
									num = -1;
									num = 0;
									continue;
								}
								goto IL_00e5;
							}
							if (list2.Count != 0)
							{
								goto IL_00e5;
							}
						}
						return list;
						IL_00e5:
						list2 = (from camshapeTool_0 in list2
							orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending
							select camshapeTool_0).ToList();
						list.Add(list2[0]);
						list2.RemoveAt(0);
						for (int num2 = 0; num2 < list2.Count; num2 = 0)
						{
							CAMShapeTool cAMShapeTool2 = list2[0];
							if (!(cAMShapeTool2.BoundingBox.Bottom <= list[list.Count - 1].BoundingBox.Bottom))
							{
								goto end_IL_01a1;
							}
							list.Add(cAMShapeTool2);
							list2.Remove(cAMShapeTool2);
							num2 = -1;
						}
						continue;
						end_IL_01a1:
						break;
					}
					flag = true;
				}
			}
			List<CAMShapeTool> list3 = new List<CAMShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round() descending
					select camshapeTool_0).ToList();
				if (list3.Count == 0)
				{
					list3.Add(list2[0]);
					list2.RemoveAt(0);
				}
				while (true)
				{
					if (list2.Count > 0)
					{
						int num3 = 0;
						while (num3 < list2.Count)
						{
							CAMShapeTool cAMShapeTool3 = list2[0];
							if (!(cAMShapeTool3.BoundingBox.Y > list3[list3.Count - 1].BoundingBox.Y))
							{
								list3.Add(cAMShapeTool3);
								list2.Remove(cAMShapeTool3);
								num3 = -1;
								num3 = 0;
								continue;
							}
							goto IL_02af;
						}
						if (list2.Count != 0)
						{
							goto IL_02af;
						}
					}
					return list3;
					IL_02af:
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
						select camshapeTool_0).ToList();
					list3.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num4 = 0; num4 < list2.Count; num4 = 0)
					{
						CAMShapeTool cAMShapeTool4 = list2[0];
						if (cAMShapeTool4.BoundingBox.Bottom < list3[list3.Count - 1].BoundingBox.Bottom)
						{
							goto end_IL_0372;
						}
						list3.Add(cAMShapeTool4);
						list2.Remove(cAMShapeTool4);
						num4 = -1;
					}
					continue;
					end_IL_0372:
					break;
				}
			}
		}
		if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			List<CAMShapeTool> list4 = new List<CAMShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round()
					select camshapeTool_0).ToList();
				list4.Add(list2[0]);
				list2.RemoveAt(0);
				while (true)
				{
					if (list2.Count > 0)
					{
						int num5 = 0;
						while (num5 < list2.Count)
						{
							CAMShapeTool cAMShapeTool5 = list2[0];
							if (!(cAMShapeTool5.BoundingBox.Y < list4[list4.Count - 1].BoundingBox.Y))
							{
								list4.Add(cAMShapeTool5);
								list2.Remove(cAMShapeTool5);
								num5 = -1;
								num5 = 0;
								continue;
							}
							goto IL_0474;
						}
						if (list2.Count != 0)
						{
							goto IL_0474;
						}
					}
					return list4;
					IL_0474:
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round() descending
						select camshapeTool_0).ToList();
					list4.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num6 = 0; num6 < list2.Count; num6 = 0)
					{
						CAMShapeTool cAMShapeTool6 = list2[0];
						if (cAMShapeTool6.BoundingBox.Bottom > list4[list4.Count - 1].BoundingBox.Bottom)
						{
							goto end_IL_0537;
						}
						list4.Add(cAMShapeTool6);
						list2.Remove(cAMShapeTool6);
						num6 = -1;
					}
					continue;
					end_IL_0537:
					break;
				}
			}
		}
		List<CAMShapeTool> list5 = new List<CAMShapeTool>();
		list2 = ienumerable_0.ToList();
		while (true)
		{
			list2 = (from camshapeTool_0 in list2
				orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Bottom.Round() descending
				select camshapeTool_0).ToList();
			if (list5.Count == 0)
			{
				list5.Add(list2[0]);
				list2.RemoveAt(0);
			}
			while (true)
			{
				if (list2.Count > 0)
				{
					int num7 = 0;
					while (num7 < list2.Count)
					{
						CAMShapeTool cAMShapeTool7 = list2[0];
						if (!(cAMShapeTool7.BoundingBox.Y > list5[list5.Count - 1].BoundingBox.Y))
						{
							list5.Add(cAMShapeTool7);
							list2.Remove(cAMShapeTool7);
							num7 = -1;
							num7 = 0;
							continue;
						}
						goto IL_063f;
					}
					if (list2.Count != 0)
					{
						goto IL_063f;
					}
				}
				return list5;
				IL_063f:
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Top.Round()
					select camshapeTool_0).ToList();
				list5.Add(list2[0]);
				list2.RemoveAt(0);
				for (int num8 = 0; num8 < list2.Count; num8 = 0)
				{
					CAMShapeTool cAMShapeTool8 = list2[0];
					if (cAMShapeTool8.BoundingBox.Bottom < list5[list5.Count - 1].BoundingBox.Bottom)
					{
						goto end_IL_0702;
					}
					list5.Add(cAMShapeTool8);
					list2.Remove(cAMShapeTool8);
					num8 = -1;
				}
				continue;
				end_IL_0702:
				break;
			}
		}
	}

	private static List<CAMShapeTool> smethod_10(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
	{
		if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
			{
				return (from camshapeTool_0 in ienumerable_0
					orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
					select camshapeTool_0).ToList();
			}
			return (from camshapeTool_0 in ienumerable_0
				orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Top.Round()
				select camshapeTool_0).ToList();
		}
		if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			return (from camshapeTool_0 in ienumerable_0
				orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
				select camshapeTool_0).ToList();
		}
		return (from camshapeTool_0 in ienumerable_0
			orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
			select camshapeTool_0).ToList();
	}

	private static List<CAMShapeTool> smethod_11(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CAMShapeTool> ienumerable_0)
	{
		if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
		{
			if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
			{
				return (from camshapeTool_0 in ienumerable_0
					orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
					select camshapeTool_0).ToList();
			}
			return (from camshapeTool_0 in ienumerable_0
				orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Top.Round()
				select camshapeTool_0).ToList();
		}
		if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			return (from camshapeTool_0 in ienumerable_0
				orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
				select camshapeTool_0).ToList();
		}
		return (from camshapeTool_0 in ienumerable_0
			orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending, camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round()
			select camshapeTool_0).ToList();
	}

	private static List<CAMShapeTool> smethod_12(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
	{
		List<CAMShapeTool> list2;
		if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
			{
				List<CAMShapeTool> list = new List<CAMShapeTool>();
				list2 = ienumerable_0.ToList();
				bool flag = false;
				while (true)
				{
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
						select camshapeTool_0).ToList();
					if (list.Count == 0 || flag)
					{
						flag = false;
						list.Add(list2[0]);
						list2.RemoveAt(0);
					}
					while (true)
					{
						if (list2.Count > 0)
						{
							int num = 0;
							while (num < list2.Count)
							{
								CAMShapeTool cAMShapeTool = list2[0];
								if (!(cAMShapeTool.BoundingBox.X < list[list.Count - 1].BoundingBox.X))
								{
									list.Add(cAMShapeTool);
									list2.Remove(cAMShapeTool);
									num = -1;
									num = 0;
									continue;
								}
								goto IL_00ef;
							}
							if (list2.Count != 0)
							{
								goto IL_00ef;
							}
						}
						return list;
						IL_00ef:
						list2 = (from camshapeTool_0 in list2
							orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
							select camshapeTool_0).ToList();
						list.Add(list2[0]);
						list2.RemoveAt(0);
						for (int num2 = 0; num2 < list2.Count; num2 = 0)
						{
							CAMShapeTool cAMShapeTool2 = list2[0];
							if (!(cAMShapeTool2.BoundingBox.Right <= list[list.Count - 1].BoundingBox.Right))
							{
								goto end_IL_01ab;
							}
							list.Add(cAMShapeTool2);
							list2.Remove(cAMShapeTool2);
							num2 = -1;
						}
						continue;
						end_IL_01ab:
						break;
					}
					flag = true;
				}
			}
			List<CAMShapeTool> list3 = new List<CAMShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
					select camshapeTool_0).ToList();
				if (list3.Count == 0)
				{
					list3.Add(list2[0]);
					list2.RemoveAt(0);
				}
				while (true)
				{
					if (list2.Count > 0)
					{
						int num3 = 0;
						while (num3 < list2.Count)
						{
							CAMShapeTool cAMShapeTool3 = list2[0];
							if (!(cAMShapeTool3.BoundingBox.X < list3[list3.Count - 1].BoundingBox.X))
							{
								list3.Add(cAMShapeTool3);
								list2.Remove(cAMShapeTool3);
								num3 = -1;
								num3 = 0;
								continue;
							}
							goto IL_02b9;
						}
						if (list2.Count != 0)
						{
							goto IL_02b9;
						}
					}
					return list3;
					IL_02b9:
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
						select camshapeTool_0).ToList();
					list3.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num4 = 0; num4 < list2.Count; num4 = 0)
					{
						CAMShapeTool cAMShapeTool4 = list2[0];
						if (cAMShapeTool4.BoundingBox.Right > list3[list3.Count - 1].BoundingBox.Right)
						{
							goto end_IL_037c;
						}
						list3.Add(cAMShapeTool4);
						list2.Remove(cAMShapeTool4);
						num4 = -1;
					}
					continue;
					end_IL_037c:
					break;
				}
			}
		}
		if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			List<CAMShapeTool> list4 = new List<CAMShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
					select camshapeTool_0).ToList();
				list4.Add(list2[0]);
				list2.RemoveAt(0);
				while (true)
				{
					if (list2.Count > 0)
					{
						int num5 = 0;
						while (num5 < list2.Count)
						{
							CAMShapeTool cAMShapeTool5 = list2[0];
							if (!(cAMShapeTool5.BoundingBox.Right > list4[list4.Count - 1].BoundingBox.Right))
							{
								list4.Add(cAMShapeTool5);
								list2.Remove(cAMShapeTool5);
								num5 = -1;
								num5 = 0;
								continue;
							}
							goto IL_0483;
						}
						if (list2.Count != 0)
						{
							goto IL_0483;
						}
					}
					return list4;
					IL_0483:
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
						select camshapeTool_0).ToList();
					list4.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num6 = 0; num6 < list2.Count; num6 = 0)
					{
						CAMShapeTool cAMShapeTool6 = list2[0];
						if (cAMShapeTool6.BoundingBox.X < list4[list4.Count - 1].BoundingBox.X)
						{
							goto end_IL_0546;
						}
						list4.Add(cAMShapeTool6);
						list2.Remove(cAMShapeTool6);
						num6 = -1;
					}
					continue;
					end_IL_0546:
					break;
				}
			}
		}
		List<CAMShapeTool> list5 = new List<CAMShapeTool>();
		list2 = ienumerable_0.ToList();
		while (true)
		{
			list2 = (from camshapeTool_0 in list2
				orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
				select camshapeTool_0).ToList();
			if (list5.Count == 0)
			{
				list5.Add(list2[0]);
				list2.RemoveAt(0);
			}
			while (true)
			{
				if (list2.Count > 0)
				{
					int num7 = 0;
					while (num7 < list2.Count)
					{
						CAMShapeTool cAMShapeTool7 = list2[0];
						if (!(cAMShapeTool7.BoundingBox.Right > list5[list5.Count - 1].BoundingBox.Right))
						{
							list5.Add(cAMShapeTool7);
							list2.Remove(cAMShapeTool7);
							num7 = -1;
							num7 = 0;
							continue;
						}
						goto IL_064e;
					}
					if (list2.Count != 0)
					{
						goto IL_064e;
					}
				}
				return list5;
				IL_064e:
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
					select camshapeTool_0).ToList();
				list5.Add(list2[0]);
				list2.RemoveAt(0);
				for (int num8 = 0; num8 < list2.Count; num8 = 0)
				{
					CAMShapeTool cAMShapeTool8 = list2[0];
					if (cAMShapeTool8.BoundingBox.X < list5[list5.Count - 1].BoundingBox.X)
					{
						goto end_IL_0711;
					}
					list5.Add(cAMShapeTool8);
					list2.Remove(cAMShapeTool8);
					num8 = -1;
				}
				continue;
				end_IL_0711:
				break;
			}
		}
	}

	private static List<CAMShapeTool> smethod_13(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list2;
		if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
		{
			if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
			{
				List<CAMShapeTool> list = new List<CAMShapeTool>();
				list2 = ienumerable_0.ToList();
				bool flag = false;
				while (true)
				{
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
						select camshapeTool_0).ToList();
					if (list.Count == 0 || flag)
					{
						flag = false;
						list.Add(list2[0]);
						list2.RemoveAt(0);
					}
					while (true)
					{
						if (list2.Count > 0)
						{
							int num = 0;
							while (num < list2.Count)
							{
								CAMShapeTool cAMShapeTool = list2[0];
								if (!(cAMShapeTool.BoundingBox.X < list[list.Count - 1].BoundingBox.X))
								{
									list.Add(cAMShapeTool);
									list2.Remove(cAMShapeTool);
									num = -1;
									num = 0;
									continue;
								}
								goto IL_00e5;
							}
							if (list2.Count != 0)
							{
								goto IL_00e5;
							}
						}
						return list;
						IL_00e5:
						list2 = (from camshapeTool_0 in list2
							orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
							select camshapeTool_0).ToList();
						list.Add(list2[0]);
						list2.RemoveAt(0);
						for (int num2 = 0; num2 < list2.Count; num2 = 0)
						{
							CAMShapeTool cAMShapeTool2 = list2[0];
							if (!(cAMShapeTool2.BoundingBox.Right <= list[list.Count - 1].BoundingBox.Right))
							{
								goto end_IL_01a1;
							}
							list.Add(cAMShapeTool2);
							list2.Remove(cAMShapeTool2);
							num2 = -1;
						}
						continue;
						end_IL_01a1:
						break;
					}
					flag = true;
				}
			}
			List<CAMShapeTool> list3 = new List<CAMShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
					select camshapeTool_0).ToList();
				if (list3.Count == 0)
				{
					list3.Add(list2[0]);
					list2.RemoveAt(0);
				}
				while (true)
				{
					if (list2.Count > 0)
					{
						int num3 = 0;
						while (num3 < list2.Count)
						{
							CAMShapeTool cAMShapeTool3 = list2[0];
							if (!(cAMShapeTool3.BoundingBox.X < list3[list3.Count - 1].BoundingBox.X))
							{
								list3.Add(cAMShapeTool3);
								list2.Remove(cAMShapeTool3);
								num3 = -1;
								num3 = 0;
								continue;
							}
							goto IL_02af;
						}
						if (list2.Count != 0)
						{
							goto IL_02af;
						}
					}
					return list3;
					IL_02af:
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
						select camshapeTool_0).ToList();
					list3.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num4 = 0; num4 < list2.Count; num4 = 0)
					{
						CAMShapeTool cAMShapeTool4 = list2[0];
						if (cAMShapeTool4.BoundingBox.Right > list3[list3.Count - 1].BoundingBox.Right)
						{
							goto end_IL_0372;
						}
						list3.Add(cAMShapeTool4);
						list2.Remove(cAMShapeTool4);
						num4 = -1;
					}
					continue;
					end_IL_0372:
					break;
				}
			}
		}
		if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			List<CAMShapeTool> list4 = new List<CAMShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
					select camshapeTool_0).ToList();
				list4.Add(list2[0]);
				list2.RemoveAt(0);
				while (true)
				{
					if (list2.Count > 0)
					{
						int num5 = 0;
						while (num5 < list2.Count)
						{
							CAMShapeTool cAMShapeTool5 = list2[0];
							if (!(cAMShapeTool5.BoundingBox.Right > list4[list4.Count - 1].BoundingBox.Right))
							{
								list4.Add(cAMShapeTool5);
								list2.Remove(cAMShapeTool5);
								num5 = -1;
								num5 = 0;
								continue;
							}
							goto IL_0474;
						}
						if (list2.Count != 0)
						{
							goto IL_0474;
						}
					}
					return list4;
					IL_0474:
					list2 = (from camshapeTool_0 in list2
						orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
						select camshapeTool_0).ToList();
					list4.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num6 = 0; num6 < list2.Count; num6 = 0)
					{
						CAMShapeTool cAMShapeTool6 = list2[0];
						if (cAMShapeTool6.BoundingBox.X < list4[list4.Count - 1].BoundingBox.X)
						{
							goto end_IL_0537;
						}
						list4.Add(cAMShapeTool6);
						list2.Remove(cAMShapeTool6);
						num6 = -1;
					}
					continue;
					end_IL_0537:
					break;
				}
			}
		}
		List<CAMShapeTool> list5 = new List<CAMShapeTool>();
		list2 = ienumerable_0.ToList();
		while (true)
		{
			list2 = (from camshapeTool_0 in list2
				orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
				select camshapeTool_0).ToList();
			if (list5.Count == 0)
			{
				list5.Add(list2[0]);
				list2.RemoveAt(0);
			}
			while (true)
			{
				if (list2.Count > 0)
				{
					int num7 = 0;
					while (num7 < list2.Count)
					{
						CAMShapeTool cAMShapeTool7 = list2[0];
						if (!(cAMShapeTool7.BoundingBox.Right > list5[list5.Count - 1].BoundingBox.Right))
						{
							list5.Add(cAMShapeTool7);
							list2.Remove(cAMShapeTool7);
							num7 = -1;
							num7 = 0;
							continue;
						}
						goto IL_063f;
					}
					if (list2.Count != 0)
					{
						goto IL_063f;
					}
				}
				return list5;
				IL_063f:
				list2 = (from camshapeTool_0 in list2
					orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
					select camshapeTool_0).ToList();
				list5.Add(list2[0]);
				list2.RemoveAt(0);
				for (int num8 = 0; num8 < list2.Count; num8 = 0)
				{
					CAMShapeTool cAMShapeTool8 = list2[0];
					if (cAMShapeTool8.BoundingBox.X < list5[list5.Count - 1].BoundingBox.X)
					{
						goto end_IL_0702;
					}
					list5.Add(cAMShapeTool8);
					list2.Remove(cAMShapeTool8);
					num8 = -1;
				}
				continue;
				end_IL_0702:
				break;
			}
		}
	}

	private static List<CAMShapeTool> smethod_14(IEnumerable<CAMShapeTool> ienumerable_0, Configuration configuration_0)
	{
		List<CAMShapeTool> source = ienumerable_0.ToList();
		if (configuration_0.XAxisDirection != CommonEnums.AxisDirection.Positive)
		{
			source = ((configuration_0.YAxisDirection != CommonEnums.AxisDirection.Positive) ? (from camshapeTool_0 in source
				orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
				select camshapeTool_0).ToList() : (from camshapeTool_0 in source
				orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
				select camshapeTool_0).ToList());
		}
		else
		{
			source = ((configuration_0.YAxisDirection != CommonEnums.AxisDirection.Positive) ? (from camshapeTool_0 in source
				orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
				select camshapeTool_0).ToList() : (from camshapeTool_0 in source
				orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
				select camshapeTool_0).ToList());
		}
		if (source.Count <= 2)
		{
			return source;
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		CAMShapeTool cAMShapeTool = null;
		double num = 0.0;
		int num2 = 0;
		CAMShapeTool cAMShapeTool2 = source[0];
		list.Add(cAMShapeTool2);
		source.RemoveAt(0);
		while (source.Count > 0)
		{
			for (; num2 < source.Count; num2++)
			{
				CAMShapeTool cAMShapeTool3 = source[num2];
				double num3 = PointHelper.Distance(cAMShapeTool2.CenterOfGravityPoint, cAMShapeTool3.CenterOfGravityPoint);
				if (num == 0.0 || num > num3)
				{
					num = num3;
					cAMShapeTool = cAMShapeTool3;
				}
			}
			source.Remove(cAMShapeTool);
			list.Add(cAMShapeTool);
			cAMShapeTool2 = cAMShapeTool;
			num = 0.0;
			num2 = 0;
			if (source.Count == 0)
			{
				break;
			}
		}
		return list;
	}

	private static List<CAMShapeTool> smethod_15(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> source = ienumerable_0.ToList();
		if (axisDirection_0 != CommonEnums.AxisDirection.Positive)
		{
			source = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from camshapeTool_0 in source
				orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
				select camshapeTool_0).ToList() : (from camshapeTool_0 in source
				orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
				select camshapeTool_0).ToList());
		}
		else
		{
			source = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from camshapeTool_0 in source
				orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
				select camshapeTool_0).ToList() : (from camshapeTool_0 in source
				orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
				select camshapeTool_0).ToList());
		}
		if (source.Count <= 2)
		{
			return source;
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		CAMShapeTool cAMShapeTool = null;
		double num = 0.0;
		int num2 = 0;
		CAMShapeTool cAMShapeTool2 = source[0];
		list.Add(cAMShapeTool2);
		source.RemoveAt(0);
		while (source.Count > 0)
		{
			for (; num2 < source.Count; num2++)
			{
				CAMShapeTool cAMShapeTool3 = source[num2];
				double num3 = PointHelper.Distance(cAMShapeTool2.CenterOfGravityPoint, cAMShapeTool3.CenterOfGravityPoint);
				if (num == 0.0 || num > num3)
				{
					num = num3;
					cAMShapeTool = cAMShapeTool3;
				}
			}
			source.Remove(cAMShapeTool);
			list.Add(cAMShapeTool);
			cAMShapeTool2 = cAMShapeTool;
			num = 0.0;
			num2 = 0;
			if (source.Count == 0)
			{
				break;
			}
		}
		return list;
	}

	private static List<CloseShapeTool> smethod_16(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		return cuttingStrategy_0 switch
		{
			CommonEnums.CuttingStrategy.Strategy1 => smethod_18(axisDirection_0, axisDirection_1, ienumerable_0), 
			CommonEnums.CuttingStrategy.Strategy2 => SetCloseShapesAsStrategy2(axisDirection_0, axisDirection_1, ienumerable_0), 
			CommonEnums.CuttingStrategy.Strategy3 => smethod_22(axisDirection_0, axisDirection_1, ienumerable_0), 
			CommonEnums.CuttingStrategy.Strategy4 => SetCloseShapesAsStrategy4(axisDirection_0, axisDirection_1, ienumerable_0), 
			CommonEnums.CuttingStrategy.Strategy5 => smethod_26(axisDirection_0, axisDirection_1, ienumerable_0), 
			_ => smethod_18(axisDirection_0, axisDirection_1, ienumerable_0), 
		};
	}

	private static List<CloseShapeTool> smethod_17(IEnumerable<CloseShapeTool> ienumerable_0, Configuration configuration_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
			{
				return (from closeShapeTool_0 in ienumerable_0
					orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
					select closeShapeTool_0).ToList();
			}
			return (from closeShapeTool_0 in ienumerable_0
				orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Top.Round()
				select closeShapeTool_0).ToList();
		}
		if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			return (from closeShapeTool_0 in ienumerable_0
				orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
				select closeShapeTool_0).ToList();
		}
		return (from closeShapeTool_0 in ienumerable_0
			orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending
			orderby closeShapeTool_0.BoundingBox.Right.Round() descending
			select closeShapeTool_0).ToList();
	}

	private static List<CloseShapeTool> smethod_18(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
		{
			if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
			{
				return (from closeShapeTool_0 in ienumerable_0
					orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
					select closeShapeTool_0).ToList();
			}
			return (from closeShapeTool_0 in ienumerable_0
				orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Top.Round()
				select closeShapeTool_0).ToList();
		}
		if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			return (from closeShapeTool_0 in ienumerable_0
				orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
				select closeShapeTool_0).ToList();
		}
		return (from closeShapeTool_0 in ienumerable_0
			orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending
			orderby closeShapeTool_0.BoundingBox.Right.Round() descending
			select closeShapeTool_0).ToList();
	}

	private static List<CloseShapeTool> smethod_19(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CuttingOrderLeadPointData> list = new List<CuttingOrderLeadPointData>();
		foreach (CloseShapeTool item in ienumerable_0.ToList())
		{
			IEnumerable<UnitPoint> shapePoints = ShapeHelper.GetShapePoints(item.CloseShapeParam.DrawingObjects, false);
			IEnumerable<UnitPoint> ienumerable_1 = (shapePoints.First().EqualsInPrecision4(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
			CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(ienumerable_1);
			UnitPoint unitPoint_ = ((direction == CommonEnums.eArc3PDirection.kCCW) ? shapePoints.Last() : shapePoints.First());
			list.Add(new CuttingOrderLeadPointData(unitPoint_, item));
		}
		if (axisDirection_0 != CommonEnums.AxisDirection.Positive)
		{
			list = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending
				orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending
				select cuttingOrderLeadPointData_0).ToList() : (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.Y.Round()
				select cuttingOrderLeadPointData_0).ToList());
		}
		else
		{
			list = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round()
				select cuttingOrderLeadPointData_0).ToList() : (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round(), cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round()
				select cuttingOrderLeadPointData_0).ToList());
		}
		return list.Select((CuttingOrderLeadPointData cuttingOrderLeadPointData_0) => cuttingOrderLeadPointData_0.CloseShape).ToList();
	}

	private static List<CloseShapeTool> smethod_20(IEnumerable<CloseShapeTool> ienumerable_0, Configuration configuration_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CloseShapeTool> list2;
		if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
			{
				List<CloseShapeTool> list = new List<CloseShapeTool>();
				list2 = ienumerable_0.ToList();
				while (true)
				{
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
						select closeShapeTool_0).ToList();
					if (list.Count == 0)
					{
						list.Add(list2[0]);
						list2.RemoveAt(0);
					}
					while (true)
					{
						if (list2.Count > 0)
						{
							int num = 0;
							while (num < list2.Count)
							{
								CloseShapeTool closeShapeTool = list2[0];
								if (!(closeShapeTool.BoundingBox.Y < list[list.Count - 1].BoundingBox.Y))
								{
									list.Add(closeShapeTool);
									list2.Remove(closeShapeTool);
									num = -1;
									num = 0;
									continue;
								}
								goto IL_00f3;
							}
							if (list2.Count != 0)
							{
								goto IL_00f3;
							}
						}
						return list;
						IL_00f3:
						list2 = (from closeShapeTool_0 in list2
							orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending
							select closeShapeTool_0).ToList();
						list.Add(list2[0]);
						list2.RemoveAt(0);
						for (int num2 = 0; num2 < list2.Count; num2 = 0)
						{
							CloseShapeTool closeShapeTool2 = list2[0];
							if (closeShapeTool2.BoundingBox.Bottom > list[list.Count - 1].BoundingBox.Bottom)
							{
								goto end_IL_01b2;
							}
							list.Add(closeShapeTool2);
							list2.Remove(closeShapeTool2);
							num2 = -1;
						}
						continue;
						end_IL_01b2:
						break;
					}
				}
			}
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending
					select closeShapeTool_0).ToList();
				if (list3.Count == 0)
				{
					list3.Add(list2[0]);
					list2.RemoveAt(0);
				}
				while (true)
				{
					if (list2.Count > 0)
					{
						int num3 = 0;
						while (num3 < list2.Count)
						{
							CloseShapeTool closeShapeTool3 = list2[0];
							if (!(closeShapeTool3.BoundingBox.Y > list3[list3.Count - 1].BoundingBox.Y))
							{
								list3.Add(closeShapeTool3);
								list2.Remove(closeShapeTool3);
								num3 = -1;
								num3 = 0;
								continue;
							}
							goto IL_02b9;
						}
						if (list2.Count != 0)
						{
							goto IL_02b9;
						}
					}
					return list3;
					IL_02b9:
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
						select closeShapeTool_0).ToList();
					list3.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num4 = 0; num4 < list2.Count; num4 = 0)
					{
						CloseShapeTool closeShapeTool4 = list2[0];
						if (closeShapeTool4.BoundingBox.Bottom < list3[list3.Count - 1].BoundingBox.Bottom)
						{
							goto end_IL_037c;
						}
						list3.Add(closeShapeTool4);
						list2.Remove(closeShapeTool4);
						num4 = -1;
					}
					continue;
					end_IL_037c:
					break;
				}
			}
		}
		if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			List<CloseShapeTool> list4 = new List<CloseShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
					select closeShapeTool_0).ToList();
				list4.Add(list2[0]);
				list2.RemoveAt(0);
				while (true)
				{
					if (list2.Count > 0)
					{
						int num5 = 0;
						while (num5 < list2.Count)
						{
							CloseShapeTool closeShapeTool5 = list2[0];
							if (!(closeShapeTool5.BoundingBox.Y < list4[list4.Count - 1].BoundingBox.Y))
							{
								list4.Add(closeShapeTool5);
								list2.Remove(closeShapeTool5);
								num5 = -1;
								num5 = 0;
								continue;
							}
							goto IL_0483;
						}
						if (list2.Count != 0)
						{
							goto IL_0483;
						}
					}
					return list4;
					IL_0483:
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Bottom.Round() descending
						select closeShapeTool_0).ToList();
					list4.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num6 = 0; num6 < list2.Count; num6 = 0)
					{
						CloseShapeTool closeShapeTool6 = list2[0];
						if (closeShapeTool6.BoundingBox.Bottom > list4[list4.Count - 1].BoundingBox.Bottom)
						{
							goto end_IL_0546;
						}
						list4.Add(closeShapeTool6);
						list2.Remove(closeShapeTool6);
						num6 = -1;
					}
					continue;
					end_IL_0546:
					break;
				}
			}
		}
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		list2 = ienumerable_0.ToList();
		while (true)
		{
			list2 = (from closeShapeTool_0 in list2
				orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Bottom.Round() descending
				select closeShapeTool_0).ToList();
			if (list5.Count == 0)
			{
				list5.Add(list2[0]);
				list2.RemoveAt(0);
			}
			while (true)
			{
				if (list2.Count > 0)
				{
					int num7 = 0;
					while (num7 < list2.Count)
					{
						CloseShapeTool closeShapeTool7 = list2[0];
						if (!(closeShapeTool7.BoundingBox.Y > list5[list5.Count - 1].BoundingBox.Y))
						{
							list5.Add(closeShapeTool7);
							list2.Remove(closeShapeTool7);
							num7 = -1;
							num7 = 0;
							continue;
						}
						goto IL_064e;
					}
					if (list2.Count != 0)
					{
						goto IL_064e;
					}
				}
				return list5;
				IL_064e:
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
					select closeShapeTool_0).ToList();
				list5.Add(list2[0]);
				list2.RemoveAt(0);
				for (int num8 = 0; num8 < list2.Count; num8 = 0)
				{
					CloseShapeTool closeShapeTool8 = list2[0];
					if (closeShapeTool8.BoundingBox.Bottom < list5[list5.Count - 1].BoundingBox.Bottom)
					{
						goto end_IL_0711;
					}
					list5.Add(closeShapeTool8);
					list2.Remove(closeShapeTool8);
					num8 = -1;
				}
				continue;
				end_IL_0711:
				break;
			}
		}
	}

	public static List<CloseShapeTool> SetCloseShapesAsStrategy2(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CloseShapeTool> list2;
		if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
		{
			if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
			{
				List<CloseShapeTool> list = new List<CloseShapeTool>();
				list2 = ienumerable_0.ToList();
				while (true)
				{
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
						select closeShapeTool_0).ToList();
					if (list.Count == 0)
					{
						list.Add(list2[0]);
						list2.RemoveAt(0);
					}
					while (true)
					{
						if (list2.Count > 0)
						{
							int num = 0;
							while (num < list2.Count)
							{
								CloseShapeTool closeShapeTool = list2[0];
								if (!(closeShapeTool.BoundingBox.Y < list[list.Count - 1].BoundingBox.Y))
								{
									list.Add(closeShapeTool);
									list2.Remove(closeShapeTool);
									num = -1;
									num = 0;
									continue;
								}
								goto IL_00e9;
							}
							if (list2.Count != 0)
							{
								goto IL_00e9;
							}
						}
						return list;
						IL_00e9:
						list2 = (from closeShapeTool_0 in list2
							orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending
							select closeShapeTool_0).ToList();
						list.Add(list2[0]);
						list2.RemoveAt(0);
						for (int num2 = 0; num2 < list2.Count; num2 = 0)
						{
							CloseShapeTool closeShapeTool2 = list2[0];
							if (closeShapeTool2.BoundingBox.Bottom > list[list.Count - 1].BoundingBox.Bottom)
							{
								goto end_IL_01a8;
							}
							list.Add(closeShapeTool2);
							list2.Remove(closeShapeTool2);
							num2 = -1;
						}
						continue;
						end_IL_01a8:
						break;
					}
				}
			}
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round() descending
					select closeShapeTool_0).ToList();
				if (list3.Count == 0)
				{
					list3.Add(list2[0]);
					list2.RemoveAt(0);
				}
				while (true)
				{
					if (list2.Count > 0)
					{
						int num3 = 0;
						while (num3 < list2.Count)
						{
							CloseShapeTool closeShapeTool3 = list2[0];
							if (!(closeShapeTool3.BoundingBox.Y > list3[list3.Count - 1].BoundingBox.Y))
							{
								list3.Add(closeShapeTool3);
								list2.Remove(closeShapeTool3);
								num3 = -1;
								num3 = 0;
								continue;
							}
							goto IL_02af;
						}
						if (list2.Count != 0)
						{
							goto IL_02af;
						}
					}
					return list3;
					IL_02af:
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
						select closeShapeTool_0).ToList();
					list3.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num4 = 0; num4 < list2.Count; num4 = 0)
					{
						CloseShapeTool closeShapeTool4 = list2[0];
						if (closeShapeTool4.BoundingBox.Bottom < list3[list3.Count - 1].BoundingBox.Bottom)
						{
							goto end_IL_0372;
						}
						list3.Add(closeShapeTool4);
						list2.Remove(closeShapeTool4);
						num4 = -1;
					}
					continue;
					end_IL_0372:
					break;
				}
			}
		}
		if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			List<CloseShapeTool> list4 = new List<CloseShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
					select closeShapeTool_0).ToList();
				list4.Add(list2[0]);
				list2.RemoveAt(0);
				while (true)
				{
					if (list2.Count > 0)
					{
						int num5 = 0;
						while (num5 < list2.Count)
						{
							CloseShapeTool closeShapeTool5 = list2[0];
							if (!(closeShapeTool5.BoundingBox.Y < list4[list4.Count - 1].BoundingBox.Y))
							{
								list4.Add(closeShapeTool5);
								list2.Remove(closeShapeTool5);
								num5 = -1;
								num5 = 0;
								continue;
							}
							goto IL_0474;
						}
						if (list2.Count != 0)
						{
							goto IL_0474;
						}
					}
					return list4;
					IL_0474:
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Bottom.Round() descending
						select closeShapeTool_0).ToList();
					list4.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num6 = 0; num6 < list2.Count; num6 = 0)
					{
						CloseShapeTool closeShapeTool6 = list2[0];
						if (closeShapeTool6.BoundingBox.Bottom > list4[list4.Count - 1].BoundingBox.Bottom)
						{
							goto end_IL_0537;
						}
						list4.Add(closeShapeTool6);
						list2.Remove(closeShapeTool6);
						num6 = -1;
					}
					continue;
					end_IL_0537:
					break;
				}
			}
		}
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		list2 = ienumerable_0.ToList();
		while (true)
		{
			list2 = (from closeShapeTool_0 in list2
				orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Bottom.Round() descending
				select closeShapeTool_0).ToList();
			if (list5.Count == 0)
			{
				list5.Add(list2[0]);
				list2.RemoveAt(0);
			}
			while (true)
			{
				if (list2.Count > 0)
				{
					int num7 = 0;
					while (num7 < list2.Count)
					{
						CloseShapeTool closeShapeTool7 = list2[0];
						if (!(closeShapeTool7.BoundingBox.Y > list5[list5.Count - 1].BoundingBox.Y))
						{
							list5.Add(closeShapeTool7);
							list2.Remove(closeShapeTool7);
							num7 = -1;
							num7 = 0;
							continue;
						}
						goto IL_063f;
					}
					if (list2.Count != 0)
					{
						goto IL_063f;
					}
				}
				return list5;
				IL_063f:
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Top.Round()
					select closeShapeTool_0).ToList();
				list5.Add(list2[0]);
				list2.RemoveAt(0);
				for (int num8 = 0; num8 < list2.Count; num8 = 0)
				{
					CloseShapeTool closeShapeTool8 = list2[0];
					if (closeShapeTool8.BoundingBox.Bottom < list5[list5.Count - 1].BoundingBox.Bottom)
					{
						goto end_IL_0702;
					}
					list5.Add(closeShapeTool8);
					list2.Remove(closeShapeTool8);
					num8 = -1;
				}
				continue;
				end_IL_0702:
				break;
			}
		}
	}

	public static List<CloseShapeTool> SetCloseShapesAsStrategy2ForLeadPoint(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CuttingOrderLeadPointData> list = new List<CuttingOrderLeadPointData>();
		foreach (CloseShapeTool item in ienumerable_0.ToList())
		{
			IEnumerable<UnitPoint> shapePoints = ShapeHelper.GetShapePoints(item.CloseShapeParam.DrawingObjects, false);
			IEnumerable<UnitPoint> ienumerable_1 = (shapePoints.First().EqualsInPrecision4(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
			CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(ienumerable_1);
			UnitPoint unitPoint_ = ((direction == CommonEnums.eArc3PDirection.kCCW) ? shapePoints.Last() : shapePoints.First());
			list.Add(new CuttingOrderLeadPointData(unitPoint_, item));
		}
		if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
		{
			if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
			{
				List<CuttingOrderLeadPointData> list2 = new List<CuttingOrderLeadPointData>();
				while (true)
				{
					IL_00bb:
					list = (from cuttingOrderLeadPointData_0 in list
						orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round()
						select cuttingOrderLeadPointData_0).ToList();
					if (list2.Count == 0)
					{
						list2.Add(list[0]);
						list.RemoveAt(0);
					}
					while (list.Count > 0)
					{
						int num = 0;
						while (num < list.Count)
						{
							CuttingOrderLeadPointData cuttingOrderLeadPointData = list[0];
							if (!(cuttingOrderLeadPointData.LeadPoint.Y < list2[list2.Count - 1].LeadPoint.Y))
							{
								list2.Add(cuttingOrderLeadPointData);
								list.Remove(cuttingOrderLeadPointData);
								num = -1;
								num = 0;
								continue;
							}
							goto IL_0189;
						}
						if (list.Count == 0)
						{
							break;
						}
						goto IL_0189;
						IL_0189:
						list = (from cuttingOrderLeadPointData_0 in list
							orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending
							select cuttingOrderLeadPointData_0).ToList();
						list2.Add(list[0]);
						list.RemoveAt(0);
						for (int num2 = 0; num2 < list.Count; num2 = 0)
						{
							CuttingOrderLeadPointData cuttingOrderLeadPointData2 = list[0];
							if (cuttingOrderLeadPointData2.LeadPoint.Y > list2[list2.Count - 1].LeadPoint.Y)
							{
								goto IL_00bb;
							}
							list2.Add(cuttingOrderLeadPointData2);
							list.Remove(cuttingOrderLeadPointData2);
							num2 = -1;
						}
					}
					break;
				}
				list = list2;
			}
			else
			{
				List<CuttingOrderLeadPointData> list3 = new List<CuttingOrderLeadPointData>();
				while (true)
				{
					IL_027f:
					list = (from cuttingOrderLeadPointData_0 in list
						orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending
						select cuttingOrderLeadPointData_0).ToList();
					if (list3.Count == 0)
					{
						list3.Add(list[0]);
						list.RemoveAt(0);
					}
					while (list.Count > 0)
					{
						int num3 = 0;
						while (num3 < list.Count)
						{
							CuttingOrderLeadPointData cuttingOrderLeadPointData3 = list[0];
							if (!(cuttingOrderLeadPointData3.LeadPoint.Y > list3[list3.Count - 1].LeadPoint.Y))
							{
								list3.Add(cuttingOrderLeadPointData3);
								list.Remove(cuttingOrderLeadPointData3);
								num3 = -1;
								num3 = 0;
								continue;
							}
							goto IL_034d;
						}
						if (list.Count == 0)
						{
							break;
						}
						goto IL_034d;
						IL_034d:
						list = (from cuttingOrderLeadPointData_0 in list
							orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round()
							select cuttingOrderLeadPointData_0).ToList();
						list3.Add(list[0]);
						list.RemoveAt(0);
						for (int num4 = 0; num4 < list.Count; num4 = 0)
						{
							CuttingOrderLeadPointData cuttingOrderLeadPointData4 = list[0];
							if (cuttingOrderLeadPointData4.LeadPoint.Y < list3[list3.Count - 1].LeadPoint.Y)
							{
								goto IL_027f;
							}
							list3.Add(cuttingOrderLeadPointData4);
							list.Remove(cuttingOrderLeadPointData4);
							num4 = -1;
						}
					}
					break;
				}
				list = list3;
			}
		}
		else if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			List<CuttingOrderLeadPointData> list4 = new List<CuttingOrderLeadPointData>();
			while (true)
			{
				IL_0449:
				list = (from cuttingOrderLeadPointData_0 in list
					orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.Y.Round()
					select cuttingOrderLeadPointData_0).ToList();
				list4.Add(list[0]);
				list.RemoveAt(0);
				while (list.Count > 0)
				{
					int num5 = 0;
					while (num5 < list.Count)
					{
						CuttingOrderLeadPointData cuttingOrderLeadPointData5 = list[0];
						if (!(cuttingOrderLeadPointData5.LeadPoint.Y < list4[list4.Count - 1].LeadPoint.Y))
						{
							list4.Add(cuttingOrderLeadPointData5);
							list.Remove(cuttingOrderLeadPointData5);
							num5 = -1;
							num5 = 0;
							continue;
						}
						goto IL_050b;
					}
					if (list.Count == 0)
					{
						break;
					}
					goto IL_050b;
					IL_050b:
					list = (from cuttingOrderLeadPointData_0 in list
						orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending
						select cuttingOrderLeadPointData_0).ToList();
					list4.Add(list[0]);
					list.RemoveAt(0);
					for (int num6 = 0; num6 < list.Count; num6 = 0)
					{
						CuttingOrderLeadPointData cuttingOrderLeadPointData6 = list[0];
						if (cuttingOrderLeadPointData6.LeadPoint.Y > list4[list4.Count - 1].LeadPoint.Y)
						{
							goto IL_0449;
						}
						list4.Add(cuttingOrderLeadPointData6);
						list.Remove(cuttingOrderLeadPointData6);
						num6 = -1;
					}
				}
				break;
			}
			list = list4;
		}
		else
		{
			List<CuttingOrderLeadPointData> list5 = new List<CuttingOrderLeadPointData>();
			while (true)
			{
				IL_0601:
				list = (from cuttingOrderLeadPointData_0 in list
					orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending
					select cuttingOrderLeadPointData_0).ToList();
				if (list5.Count == 0)
				{
					list5.Add(list[0]);
					list.RemoveAt(0);
				}
				while (list.Count > 0)
				{
					int num7 = 0;
					while (num7 < list.Count)
					{
						CuttingOrderLeadPointData cuttingOrderLeadPointData7 = list[0];
						if (!(cuttingOrderLeadPointData7.LeadPoint.Y > list5[list5.Count - 1].LeadPoint.Y))
						{
							list5.Add(cuttingOrderLeadPointData7);
							list.Remove(cuttingOrderLeadPointData7);
							num7 = -1;
							num7 = 0;
							continue;
						}
						goto IL_06cf;
					}
					if (list.Count == 0)
					{
						break;
					}
					goto IL_06cf;
					IL_06cf:
					list = (from cuttingOrderLeadPointData_0 in list
						orderby cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.Y.Round()
						select cuttingOrderLeadPointData_0).ToList();
					list5.Add(list[0]);
					list.RemoveAt(0);
					for (int num8 = 0; num8 < list.Count; num8 = 0)
					{
						CuttingOrderLeadPointData cuttingOrderLeadPointData8 = list[0];
						if (cuttingOrderLeadPointData8.LeadPoint.Y < list5[list5.Count - 1].LeadPoint.Y)
						{
							goto IL_0601;
						}
						list5.Add(cuttingOrderLeadPointData8);
						list.Remove(cuttingOrderLeadPointData8);
						num8 = -1;
					}
				}
				break;
			}
			list = list5;
		}
		return list.Select((CuttingOrderLeadPointData cuttingOrderLeadPointData_0) => cuttingOrderLeadPointData_0.CloseShape).ToList();
	}

	private static List<CloseShapeTool> smethod_21(IEnumerable<CloseShapeTool> ienumerable_0, Configuration configuration_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
			{
				return (from closeShapeTool_0 in ienumerable_0
					orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
					select closeShapeTool_0).ToList();
			}
			return (from closeShapeTool_0 in ienumerable_0
				orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Top.Round()
				select closeShapeTool_0).ToList();
		}
		if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			return (from closeShapeTool_0 in ienumerable_0
				orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
				select closeShapeTool_0).ToList();
		}
		return (from closeShapeTool_0 in ienumerable_0
			orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
			select closeShapeTool_0).ToList();
	}

	private static List<CloseShapeTool> smethod_22(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
		{
			if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
			{
				return (from closeShapeTool_0 in ienumerable_0
					orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
					select closeShapeTool_0).ToList();
			}
			return (from closeShapeTool_0 in ienumerable_0
				orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Right.Round(), closeShapeTool_0.BoundingBox.Top.Round()
				select closeShapeTool_0).ToList();
		}
		if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			return (from closeShapeTool_0 in ienumerable_0
				orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Bottom.Round()
				select closeShapeTool_0).ToList();
		}
		return (from closeShapeTool_0 in ienumerable_0
			orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending, closeShapeTool_0.BoundingBox.Left.Round(), closeShapeTool_0.BoundingBox.Top.Round()
			select closeShapeTool_0).ToList();
	}

	private static List<CloseShapeTool> smethod_23(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CuttingOrderLeadPointData> list = new List<CuttingOrderLeadPointData>();
		foreach (CloseShapeTool item in ienumerable_0.ToList())
		{
			IEnumerable<UnitPoint> shapePoints = ShapeHelper.GetShapePoints(item.CloseShapeParam.DrawingObjects, false);
			IEnumerable<UnitPoint> ienumerable_1 = (shapePoints.First().EqualsInPrecision4(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
			CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(ienumerable_1);
			UnitPoint unitPoint_ = ((direction == CommonEnums.eArc3PDirection.kCCW) ? shapePoints.Last() : shapePoints.First());
			list.Add(new CuttingOrderLeadPointData(unitPoint_, item));
		}
		if (axisDirection_0 != CommonEnums.AxisDirection.Positive)
		{
			list = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round()
				select cuttingOrderLeadPointData_0).ToList() : (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round(), cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round()
				select cuttingOrderLeadPointData_0).ToList());
		}
		else
		{
			list = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round()
				select cuttingOrderLeadPointData_0).ToList() : (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round(), cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.X.Round(), cuttingOrderLeadPointData_0.LeadPoint.Y.Round()
				select cuttingOrderLeadPointData_0).ToList());
		}
		return list.Select((CuttingOrderLeadPointData cuttingOrderLeadPointData_0) => cuttingOrderLeadPointData_0.CloseShape).ToList();
	}

	private static List<CloseShapeTool> smethod_24(IEnumerable<CloseShapeTool> ienumerable_0, Configuration configuration_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CloseShapeTool> list2;
		if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
			{
				List<CloseShapeTool> list = new List<CloseShapeTool>();
				list2 = ienumerable_0.ToList();
				while (true)
				{
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
						select closeShapeTool_0).ToList();
					if (list.Count == 0)
					{
						list.Add(list2[0]);
						list2.RemoveAt(0);
					}
					while (true)
					{
						if (list2.Count > 0)
						{
							int num = 0;
							while (num < list2.Count)
							{
								CloseShapeTool closeShapeTool = list2[0];
								if (!(closeShapeTool.BoundingBox.X < list[list.Count - 1].BoundingBox.X))
								{
									list.Add(closeShapeTool);
									list2.Remove(closeShapeTool);
									num = -1;
									num = 0;
									continue;
								}
								goto IL_00f3;
							}
							if (list2.Count != 0)
							{
								goto IL_00f3;
							}
						}
						return list;
						IL_00f3:
						list2 = (from closeShapeTool_0 in list2
							orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
							select closeShapeTool_0).ToList();
						list.Add(list2[0]);
						list2.RemoveAt(0);
						for (int num2 = 0; num2 < list2.Count; num2 = 0)
						{
							CloseShapeTool closeShapeTool2 = list2[0];
							if (closeShapeTool2.BoundingBox.Right > list[list.Count - 1].BoundingBox.Right)
							{
								goto end_IL_01b2;
							}
							list.Add(closeShapeTool2);
							list2.Remove(closeShapeTool2);
							num2 = -1;
						}
						continue;
						end_IL_01b2:
						break;
					}
				}
			}
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
					select closeShapeTool_0).ToList();
				if (list3.Count == 0)
				{
					list3.Add(list2[0]);
					list2.RemoveAt(0);
				}
				while (true)
				{
					if (list2.Count > 0)
					{
						int num3 = 0;
						while (num3 < list2.Count)
						{
							CloseShapeTool closeShapeTool3 = list2[0];
							if (!(closeShapeTool3.BoundingBox.X < list3[list3.Count - 1].BoundingBox.X))
							{
								list3.Add(closeShapeTool3);
								list2.Remove(closeShapeTool3);
								num3 = -1;
								num3 = 0;
								continue;
							}
							goto IL_02b9;
						}
						if (list2.Count != 0)
						{
							goto IL_02b9;
						}
					}
					return list3;
					IL_02b9:
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
						select closeShapeTool_0).ToList();
					list3.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num4 = 0; num4 < list2.Count; num4 = 0)
					{
						CloseShapeTool closeShapeTool4 = list2[0];
						if (closeShapeTool4.BoundingBox.Right > list3[list3.Count - 1].BoundingBox.Right)
						{
							goto end_IL_037c;
						}
						list3.Add(closeShapeTool4);
						list2.Remove(closeShapeTool4);
						num4 = -1;
					}
					continue;
					end_IL_037c:
					break;
				}
			}
		}
		if (configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			List<CloseShapeTool> list4 = new List<CloseShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
					select closeShapeTool_0).ToList();
				list4.Add(list2[0]);
				list2.RemoveAt(0);
				while (true)
				{
					if (list2.Count > 0)
					{
						int num5 = 0;
						while (num5 < list2.Count)
						{
							CloseShapeTool closeShapeTool5 = list2[0];
							if (!(closeShapeTool5.BoundingBox.Right > list4[list4.Count - 1].BoundingBox.Right))
							{
								list4.Add(closeShapeTool5);
								list2.Remove(closeShapeTool5);
								num5 = -1;
								num5 = 0;
								continue;
							}
							goto IL_0483;
						}
						if (list2.Count != 0)
						{
							goto IL_0483;
						}
					}
					return list4;
					IL_0483:
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
						select closeShapeTool_0).ToList();
					list4.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num6 = 0; num6 < list2.Count; num6 = 0)
					{
						CloseShapeTool closeShapeTool6 = list2[0];
						if (closeShapeTool6.BoundingBox.X < list4[list4.Count - 1].BoundingBox.X)
						{
							goto end_IL_0546;
						}
						list4.Add(closeShapeTool6);
						list2.Remove(closeShapeTool6);
						num6 = -1;
					}
					continue;
					end_IL_0546:
					break;
				}
			}
		}
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		list2 = ienumerable_0.ToList();
		while (true)
		{
			list2 = (from closeShapeTool_0 in list2
				orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
				select closeShapeTool_0).ToList();
			if (list5.Count == 0)
			{
				list5.Add(list2[0]);
				list2.RemoveAt(0);
			}
			while (true)
			{
				if (list2.Count > 0)
				{
					int num7 = 0;
					while (num7 < list2.Count)
					{
						CloseShapeTool closeShapeTool7 = list2[0];
						if (!(closeShapeTool7.BoundingBox.Right > list5[list5.Count - 1].BoundingBox.Right))
						{
							list5.Add(closeShapeTool7);
							list2.Remove(closeShapeTool7);
							num7 = -1;
							num7 = 0;
							continue;
						}
						goto IL_064e;
					}
					if (list2.Count != 0)
					{
						goto IL_064e;
					}
				}
				return list5;
				IL_064e:
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
					select closeShapeTool_0).ToList();
				list5.Add(list2[0]);
				list2.RemoveAt(0);
				for (int num8 = 0; num8 < list2.Count; num8 = 0)
				{
					CloseShapeTool closeShapeTool8 = list2[0];
					if (closeShapeTool8.BoundingBox.X < list5[list5.Count - 1].BoundingBox.X)
					{
						goto end_IL_0711;
					}
					list5.Add(closeShapeTool8);
					list2.Remove(closeShapeTool8);
					num8 = -1;
				}
				continue;
				end_IL_0711:
				break;
			}
		}
	}

	public static List<CloseShapeTool> SetCloseShapesAsStrategy4(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CloseShapeTool> list2;
		if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
		{
			if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
			{
				List<CloseShapeTool> list = new List<CloseShapeTool>();
				list2 = ienumerable_0.ToList();
				while (true)
				{
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
						select closeShapeTool_0).ToList();
					if (list.Count == 0)
					{
						list.Add(list2[0]);
						list2.RemoveAt(0);
					}
					while (true)
					{
						if (list2.Count > 0)
						{
							int num = 0;
							while (num < list2.Count)
							{
								CloseShapeTool closeShapeTool = list2[0];
								if (!(closeShapeTool.BoundingBox.X < list[list.Count - 1].BoundingBox.X))
								{
									list.Add(closeShapeTool);
									list2.Remove(closeShapeTool);
									num = -1;
									num = 0;
									continue;
								}
								goto IL_00e9;
							}
							if (list2.Count != 0)
							{
								goto IL_00e9;
							}
						}
						return list;
						IL_00e9:
						list2 = (from closeShapeTool_0 in list2
							orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
							select closeShapeTool_0).ToList();
						list.Add(list2[0]);
						list2.RemoveAt(0);
						for (int num2 = 0; num2 < list2.Count; num2 = 0)
						{
							CloseShapeTool closeShapeTool2 = list2[0];
							if (closeShapeTool2.BoundingBox.Right > list[list.Count - 1].BoundingBox.Right)
							{
								goto end_IL_01a8;
							}
							list.Add(closeShapeTool2);
							list2.Remove(closeShapeTool2);
							num2 = -1;
						}
						continue;
						end_IL_01a8:
						break;
					}
				}
			}
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
					select closeShapeTool_0).ToList();
				if (list3.Count == 0)
				{
					list3.Add(list2[0]);
					list2.RemoveAt(0);
				}
				while (true)
				{
					if (list2.Count > 0)
					{
						int num3 = 0;
						while (num3 < list2.Count)
						{
							CloseShapeTool closeShapeTool3 = list2[0];
							if (!(closeShapeTool3.BoundingBox.X < list3[list3.Count - 1].BoundingBox.X))
							{
								list3.Add(closeShapeTool3);
								list2.Remove(closeShapeTool3);
								num3 = -1;
								num3 = 0;
								continue;
							}
							goto IL_02af;
						}
						if (list2.Count != 0)
						{
							goto IL_02af;
						}
					}
					return list3;
					IL_02af:
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
						select closeShapeTool_0).ToList();
					list3.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num4 = 0; num4 < list2.Count; num4 = 0)
					{
						CloseShapeTool closeShapeTool4 = list2[0];
						if (closeShapeTool4.BoundingBox.Right > list3[list3.Count - 1].BoundingBox.Right)
						{
							goto end_IL_0372;
						}
						list3.Add(closeShapeTool4);
						list2.Remove(closeShapeTool4);
						num4 = -1;
					}
					continue;
					end_IL_0372:
					break;
				}
			}
		}
		if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			List<CloseShapeTool> list4 = new List<CloseShapeTool>();
			list2 = ienumerable_0.ToList();
			while (true)
			{
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
					select closeShapeTool_0).ToList();
				list4.Add(list2[0]);
				list2.RemoveAt(0);
				while (true)
				{
					if (list2.Count > 0)
					{
						int num5 = 0;
						while (num5 < list2.Count)
						{
							CloseShapeTool closeShapeTool5 = list2[0];
							if (!(closeShapeTool5.BoundingBox.Right > list4[list4.Count - 1].BoundingBox.Right))
							{
								list4.Add(closeShapeTool5);
								list2.Remove(closeShapeTool5);
								num5 = -1;
								num5 = 0;
								continue;
							}
							goto IL_0474;
						}
						if (list2.Count != 0)
						{
							goto IL_0474;
						}
					}
					return list4;
					IL_0474:
					list2 = (from closeShapeTool_0 in list2
						orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
						select closeShapeTool_0).ToList();
					list4.Add(list2[0]);
					list2.RemoveAt(0);
					for (int num6 = 0; num6 < list2.Count; num6 = 0)
					{
						CloseShapeTool closeShapeTool6 = list2[0];
						if (closeShapeTool6.BoundingBox.X < list4[list4.Count - 1].BoundingBox.X)
						{
							goto end_IL_0537;
						}
						list4.Add(closeShapeTool6);
						list2.Remove(closeShapeTool6);
						num6 = -1;
					}
					continue;
					end_IL_0537:
					break;
				}
			}
		}
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		list2 = ienumerable_0.ToList();
		while (true)
		{
			list2 = (from closeShapeTool_0 in list2
				orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
				select closeShapeTool_0).ToList();
			if (list5.Count == 0)
			{
				list5.Add(list2[0]);
				list2.RemoveAt(0);
			}
			while (true)
			{
				if (list2.Count > 0)
				{
					int num7 = 0;
					while (num7 < list2.Count)
					{
						CloseShapeTool closeShapeTool7 = list2[0];
						if (!(closeShapeTool7.BoundingBox.Right > list5[list5.Count - 1].BoundingBox.Right))
						{
							list5.Add(closeShapeTool7);
							list2.Remove(closeShapeTool7);
							num7 = -1;
							num7 = 0;
							continue;
						}
						goto IL_063f;
					}
					if (list2.Count != 0)
					{
						goto IL_063f;
					}
				}
				return list5;
				IL_063f:
				list2 = (from closeShapeTool_0 in list2
					orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
					select closeShapeTool_0).ToList();
				list5.Add(list2[0]);
				list2.RemoveAt(0);
				for (int num8 = 0; num8 < list2.Count; num8 = 0)
				{
					CloseShapeTool closeShapeTool8 = list2[0];
					if (closeShapeTool8.BoundingBox.X < list5[list5.Count - 1].BoundingBox.X)
					{
						goto end_IL_0702;
					}
					list5.Add(closeShapeTool8);
					list2.Remove(closeShapeTool8);
					num8 = -1;
				}
				continue;
				end_IL_0702:
				break;
			}
		}
	}

	public static List<CloseShapeTool> SetCloseShapesAsStrategy4ForLeadPoint(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CuttingOrderLeadPointData> list = new List<CuttingOrderLeadPointData>();
		foreach (CloseShapeTool item in ienumerable_0.ToList())
		{
			IEnumerable<UnitPoint> shapePoints = ShapeHelper.GetShapePoints(item.CloseShapeParam.DrawingObjects, false);
			IEnumerable<UnitPoint> ienumerable_1 = (shapePoints.First().EqualsInPrecision4(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
			CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(ienumerable_1);
			UnitPoint unitPoint_ = ((direction == CommonEnums.eArc3PDirection.kCCW) ? shapePoints.Last() : shapePoints.First());
			list.Add(new CuttingOrderLeadPointData(unitPoint_, item));
		}
		if (axisDirection_0 == CommonEnums.AxisDirection.Positive)
		{
			if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
			{
				List<CuttingOrderLeadPointData> list2 = new List<CuttingOrderLeadPointData>();
				while (true)
				{
					IL_00bb:
					list = (from cuttingOrderLeadPointData_0 in list
						orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round(), cuttingOrderLeadPointData_0.LeadPoint.X.Round()
						select cuttingOrderLeadPointData_0).ToList();
					if (list2.Count == 0)
					{
						list2.Add(list[0]);
						list.RemoveAt(0);
					}
					while (list.Count > 0)
					{
						int num = 0;
						while (num < list.Count)
						{
							CuttingOrderLeadPointData cuttingOrderLeadPointData = list[0];
							if (!(cuttingOrderLeadPointData.LeadPoint.X < list2[list2.Count - 1].LeadPoint.X))
							{
								list2.Add(cuttingOrderLeadPointData);
								list.Remove(cuttingOrderLeadPointData);
								num = -1;
								num = 0;
								continue;
							}
							goto IL_0189;
						}
						if (list.Count == 0)
						{
							break;
						}
						goto IL_0189;
						IL_0189:
						list = (from cuttingOrderLeadPointData_0 in list
							orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round(), cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending
							select cuttingOrderLeadPointData_0).ToList();
						list2.Add(list[0]);
						list.RemoveAt(0);
						for (int num2 = 0; num2 < list.Count; num2 = 0)
						{
							CuttingOrderLeadPointData cuttingOrderLeadPointData2 = list[0];
							if (cuttingOrderLeadPointData2.LeadPoint.X > list2[list2.Count - 1].LeadPoint.X)
							{
								goto IL_00bb;
							}
							list2.Add(cuttingOrderLeadPointData2);
							list.Remove(cuttingOrderLeadPointData2);
							num2 = -1;
						}
					}
					break;
				}
				list = list2;
			}
			else
			{
				List<CuttingOrderLeadPointData> list3 = new List<CuttingOrderLeadPointData>();
				while (true)
				{
					IL_027f:
					list = (from cuttingOrderLeadPointData_0 in list
						orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.X.Round()
						select cuttingOrderLeadPointData_0).ToList();
					if (list3.Count == 0)
					{
						list3.Add(list[0]);
						list.RemoveAt(0);
					}
					while (list.Count > 0)
					{
						int num3 = 0;
						while (num3 < list.Count)
						{
							CuttingOrderLeadPointData cuttingOrderLeadPointData3 = list[0];
							if (!(cuttingOrderLeadPointData3.LeadPoint.X < list3[list3.Count - 1].LeadPoint.X))
							{
								list3.Add(cuttingOrderLeadPointData3);
								list.Remove(cuttingOrderLeadPointData3);
								num3 = -1;
								num3 = 0;
								continue;
							}
							goto IL_034d;
						}
						if (list.Count == 0)
						{
							break;
						}
						goto IL_034d;
						IL_034d:
						list = (from cuttingOrderLeadPointData_0 in list
							orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending
							select cuttingOrderLeadPointData_0).ToList();
						list3.Add(list[0]);
						list.RemoveAt(0);
						for (int num4 = 0; num4 < list.Count; num4 = 0)
						{
							CuttingOrderLeadPointData cuttingOrderLeadPointData4 = list[0];
							if (cuttingOrderLeadPointData4.LeadPoint.X > list3[list3.Count - 1].LeadPoint.X)
							{
								goto IL_027f;
							}
							list3.Add(cuttingOrderLeadPointData4);
							list.Remove(cuttingOrderLeadPointData4);
							num4 = -1;
						}
					}
					break;
				}
				list = list3;
			}
		}
		else if (axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			List<CuttingOrderLeadPointData> list4 = new List<CuttingOrderLeadPointData>();
			while (true)
			{
				IL_0449:
				list = (from cuttingOrderLeadPointData_0 in list
					orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round(), cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending
					select cuttingOrderLeadPointData_0).ToList();
				list4.Add(list[0]);
				list.RemoveAt(0);
				while (list.Count > 0)
				{
					int num5 = 0;
					while (num5 < list.Count)
					{
						CuttingOrderLeadPointData cuttingOrderLeadPointData5 = list[0];
						if (!(cuttingOrderLeadPointData5.LeadPoint.X > list4[list4.Count - 1].LeadPoint.X))
						{
							list4.Add(cuttingOrderLeadPointData5);
							list.Remove(cuttingOrderLeadPointData5);
							num5 = -1;
							num5 = 0;
							continue;
						}
						goto IL_050b;
					}
					if (list.Count == 0)
					{
						break;
					}
					goto IL_050b;
					IL_050b:
					list = (from cuttingOrderLeadPointData_0 in list
						orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round(), cuttingOrderLeadPointData_0.LeadPoint.X.Round()
						select cuttingOrderLeadPointData_0).ToList();
					list4.Add(list[0]);
					list.RemoveAt(0);
					for (int num6 = 0; num6 < list.Count; num6 = 0)
					{
						CuttingOrderLeadPointData cuttingOrderLeadPointData6 = list[0];
						if (cuttingOrderLeadPointData6.LeadPoint.X < list4[list4.Count - 1].LeadPoint.X)
						{
							goto IL_0449;
						}
						list4.Add(cuttingOrderLeadPointData6);
						list.Remove(cuttingOrderLeadPointData6);
						num6 = -1;
					}
				}
				break;
			}
			list = list4;
		}
		else
		{
			List<CuttingOrderLeadPointData> list5 = new List<CuttingOrderLeadPointData>();
			while (true)
			{
				IL_0601:
				list = (from cuttingOrderLeadPointData_0 in list
					orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending
					select cuttingOrderLeadPointData_0).ToList();
				if (list5.Count == 0)
				{
					list5.Add(list[0]);
					list.RemoveAt(0);
				}
				while (list.Count > 0)
				{
					int num7 = 0;
					while (num7 < list.Count)
					{
						CuttingOrderLeadPointData cuttingOrderLeadPointData7 = list[0];
						if (!(cuttingOrderLeadPointData7.LeadPoint.X > list5[list5.Count - 1].LeadPoint.X))
						{
							list5.Add(cuttingOrderLeadPointData7);
							list.Remove(cuttingOrderLeadPointData7);
							num7 = -1;
							num7 = 0;
							continue;
						}
						goto IL_06cf;
					}
					if (list.Count == 0)
					{
						break;
					}
					goto IL_06cf;
					IL_06cf:
					list = (from cuttingOrderLeadPointData_0 in list
						orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.X.Round()
						select cuttingOrderLeadPointData_0).ToList();
					list5.Add(list[0]);
					list.RemoveAt(0);
					for (int num8 = 0; num8 < list.Count; num8 = 0)
					{
						CuttingOrderLeadPointData cuttingOrderLeadPointData8 = list[0];
						if (cuttingOrderLeadPointData8.LeadPoint.X < list5[list5.Count - 1].LeadPoint.X)
						{
							goto IL_0601;
						}
						list5.Add(cuttingOrderLeadPointData8);
						list.Remove(cuttingOrderLeadPointData8);
						num8 = -1;
					}
				}
				break;
			}
			list = list5;
		}
		return list.Select((CuttingOrderLeadPointData cuttingOrderLeadPointData_0) => cuttingOrderLeadPointData_0.CloseShape).ToList();
	}

	private static List<CloseShapeTool> smethod_25(IEnumerable<CloseShapeTool> ienumerable_0, Configuration configuration_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CloseShapeTool> source = ienumerable_0.ToList();
		if (configuration_0.XAxisDirection != CommonEnums.AxisDirection.Positive)
		{
			source = ((configuration_0.YAxisDirection != CommonEnums.AxisDirection.Positive) ? (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
				select closeShapeTool_0).ToList() : (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
				select closeShapeTool_0).ToList());
		}
		else
		{
			source = ((configuration_0.YAxisDirection != CommonEnums.AxisDirection.Positive) ? (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
				select closeShapeTool_0).ToList() : (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
				select closeShapeTool_0).ToList());
		}
		if (source.Count <= 2)
		{
			return source;
		}
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		CloseShapeTool closeShapeTool = null;
		double num = 0.0;
		int num2 = 0;
		CloseShapeTool closeShapeTool2 = source[0];
		list.Add(closeShapeTool2);
		source.RemoveAt(0);
		while (source.Count > 0)
		{
			for (; num2 < source.Count; num2++)
			{
				CloseShapeTool closeShapeTool3 = source[num2];
				UnitPoint unitPoint_ = RectangleHelper.RectangleCenterPoint(closeShapeTool2.BoundingBox);
				UnitPoint unitPoint_2 = RectangleHelper.RectangleCenterPoint(closeShapeTool3.BoundingBox);
				double num3 = PointHelper.Distance(unitPoint_, unitPoint_2);
				if (num == 0.0 || num > num3)
				{
					num = num3;
					closeShapeTool = closeShapeTool3;
				}
			}
			source.Remove(closeShapeTool);
			list.Add(closeShapeTool);
			closeShapeTool2 = closeShapeTool;
			num = 0.0;
			num2 = 0;
			if (source.Count == 0)
			{
				break;
			}
		}
		return list;
	}

	private static List<CloseShapeTool> smethod_26(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		return smethod_29(axisDirection_0, axisDirection_1, ienumerable_0);
	}

	private static List<CloseShapeTool> smethod_27(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		return smethod_30(axisDirection_0, axisDirection_1, ienumerable_0);
	}

	private static List<CloseShapeTool> smethod_28(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CloseShapeTool> source = ienumerable_0.ToList();
		if (axisDirection_0 != CommonEnums.AxisDirection.Positive)
		{
			source = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
				select closeShapeTool_0).ToList() : (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
				select closeShapeTool_0).ToList());
		}
		else
		{
			source = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
				select closeShapeTool_0).ToList() : (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
				select closeShapeTool_0).ToList());
		}
		if (source.Count <= 2)
		{
			return source;
		}
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		CloseShapeTool closeShapeTool = null;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Dictionary<string, UnitPoint> dictionary2 = new Dictionary<string, UnitPoint>();
		double num = 0.0;
		short num2 = 0;
		short num3 = 0;
		double num4 = Configuration.GetConfiguration().DistanceBetweenShapes * CommonConstants.MMScan;
		double num5 = num4;
		RTreeNode[] array = new RTreeNode[source.Count];
		for (int num6 = 0; num6 < source.Count; num6++)
		{
			CloseShapeTool closeShapeTool2 = source[num6];
			Envelope envelope = closeShapeTool2.GetEnvelope();
			RTreeNode rTreeNode = new RTreeNode(closeShapeTool2, envelope);
			array[num6] = rTreeNode;
		}
		RTree rTree = new RTree(bool_1: false);
		rTree.Insert(array);
		CloseShapeTool closeShapeTool3 = source[0];
		list.Add(closeShapeTool3);
		dictionary.Add(closeShapeTool3.Id, closeShapeTool3.Id);
		source.RemoveAt(0);
		while (source.Count > 0)
		{
			UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(closeShapeTool3.BoundingBox);
			Envelope envelope2 = closeShapeTool3.RTreeNode.Envelope;
			Envelope envelope_ = new Envelope(envelope2.X1 - num4, envelope2.Y1 - num4, envelope2.X2 + num4, envelope2.Y2 + num4);
			List<RTreeNode> list2 = rTree.SearchIntersecting(envelope_, dictionary).ToList();
			if (list2.Count > 0 && list2.Count < 100)
			{
				num3 = 0;
			}
			else if (list2.Count > 100)
			{
				num3++;
				num4 = smethod_31(num4, num3, num5, bool_0: true);
			}
			for (int num7 = 0; num7 < list2.Count; num7++)
			{
				CloseShapeTool closeShapeTool4 = (CloseShapeTool)list2[num7].Data;
				if (closeShapeTool4.Id == closeShapeTool3.Id)
				{
					continue;
				}
				UnitPoint value;
				if (!dictionary2.ContainsKey(closeShapeTool4.Id))
				{
					value = RectangleHelper.RectangleCenterPoint(closeShapeTool4.BoundingBox);
					dictionary2.Add(closeShapeTool4.Id, value);
				}
				else
				{
					value = dictionary2[closeShapeTool4.Id];
				}
				double num8 = PointHelper.Distance(unitPoint.XWhole, unitPoint.YWhole, value.XWhole, value.YWhole, bool_0: true);
				if (closeShapeTool == null)
				{
					num = num8;
					closeShapeTool = closeShapeTool4;
				}
				else if (num.Round() == num8.Round())
				{
					if (unitPoint.XWhole.GreaterThanInP4(value.XWhole))
					{
						num = num8;
						closeShapeTool = closeShapeTool4;
					}
					else if (unitPoint.XWhole.EqualsInPrecision4(value.XWhole) && unitPoint.YWhole.GreaterThanInP4(value.YWhole))
					{
						num = num8;
						closeShapeTool = closeShapeTool4;
					}
				}
				else if (num == 0.0 || num > num8)
				{
					num = num8;
					closeShapeTool = closeShapeTool4;
				}
			}
			if (closeShapeTool != null && !dictionary.ContainsKey(closeShapeTool.Id))
			{
				num2 = 0;
				source.Remove(closeShapeTool);
				list.Add(closeShapeTool);
				dictionary.Add(closeShapeTool.Id, closeShapeTool.Id);
				closeShapeTool3 = closeShapeTool;
			}
			else
			{
				num2++;
				num4 = smethod_31(num4, num2, num5);
				if (num5 < num4)
				{
					num5 = num4;
				}
				if (num4 >= 100000.0)
				{
					break;
				}
			}
			num = 0.0;
			closeShapeTool = null;
			if (source.Count == 0)
			{
				break;
			}
		}
		return list;
	}

	private static List<CloseShapeTool> smethod_29(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CloseShapeTool> source = ienumerable_0.ToList();
		if (axisDirection_0 != CommonEnums.AxisDirection.Positive)
		{
			source = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
				select closeShapeTool_0).ToList() : (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
				select closeShapeTool_0).ToList());
		}
		else
		{
			source = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
				select closeShapeTool_0).ToList() : (from closeShapeTool_0 in source
				orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
				select closeShapeTool_0).ToList());
		}
		if (source.Count <= 2)
		{
			return source;
		}
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		CloseShapeTool closeShapeTool = null;
		Dictionary<string, UnitPoint> dictionary = new Dictionary<string, UnitPoint>();
		double num = 0.0;
		int num2 = 0;
		CloseShapeTool closeShapeTool2 = source[0];
		list.Add(closeShapeTool2);
		source.RemoveAt(0);
		while (source.Count > 0)
		{
			UnitPoint unitPoint = smethod_32(closeShapeTool2, dictionary);
			for (; num2 < source.Count; num2++)
			{
				CloseShapeTool closeShapeTool3 = source[num2];
				UnitPoint unitPoint2 = UnitPoint.Null;
				if (dictionary.ContainsKey(closeShapeTool3.Id))
				{
					unitPoint2 = dictionary[closeShapeTool3.Id];
				}
				else
				{
					unitPoint2 = RectangleHelper.RectangleCenterPoint(closeShapeTool3.BoundingBox);
					dictionary.Add(closeShapeTool3.Id, unitPoint2);
				}
				double num3 = PointHelper.Distance(unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, bool_0: true);
				if (closeShapeTool == null)
				{
					num = num3;
					closeShapeTool = closeShapeTool3;
				}
				else if (num.Round() == num3.Round())
				{
					if (unitPoint.XWhole.GreaterThanInP4(unitPoint2.XWhole))
					{
						num = num3;
						closeShapeTool = closeShapeTool3;
					}
					else if (unitPoint.XWhole.EqualsInPrecision4(unitPoint2.XWhole) && unitPoint.YWhole.GreaterThanInP4(unitPoint2.YWhole))
					{
						num = num3;
						closeShapeTool = closeShapeTool3;
					}
				}
				else if (num == 0.0 || num > num3)
				{
					num = num3;
					closeShapeTool = closeShapeTool3;
				}
			}
			source.Remove(closeShapeTool);
			list.Add(closeShapeTool);
			closeShapeTool2 = closeShapeTool;
			closeShapeTool = null;
			num = 0.0;
			num2 = 0;
			if (source.Count == 0)
			{
				break;
			}
		}
		return list;
	}

	private static List<CloseShapeTool> smethod_30(CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, IEnumerable<CloseShapeTool> ienumerable_0)
	{
		if (ienumerable_0.Count() == 0)
		{
			return ienumerable_0.ToList();
		}
		List<CuttingOrderLeadPointData> list = new List<CuttingOrderLeadPointData>();
		foreach (CloseShapeTool item in ienumerable_0.ToList())
		{
			IEnumerable<UnitPoint> shapePoints = ShapeHelper.GetShapePoints(item.CloseShapeParam.DrawingObjects, false);
			IEnumerable<UnitPoint> ienumerable_1 = (shapePoints.First().EqualsInPrecision4(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
			CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(ienumerable_1);
			UnitPoint unitPoint_ = ((direction == CommonEnums.eArc3PDirection.kCCW) ? shapePoints.Last() : shapePoints.First());
			list.Add(new CuttingOrderLeadPointData(unitPoint_, item));
		}
		if (axisDirection_0 != CommonEnums.AxisDirection.Positive)
		{
			list = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending
				select cuttingOrderLeadPointData_0).ToList() : (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round(), cuttingOrderLeadPointData_0.LeadPoint.X.Round() descending
				select cuttingOrderLeadPointData_0).ToList());
		}
		else
		{
			list = ((axisDirection_1 != CommonEnums.AxisDirection.Positive) ? (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round() descending, cuttingOrderLeadPointData_0.LeadPoint.X.Round()
				select cuttingOrderLeadPointData_0).ToList() : (from cuttingOrderLeadPointData_0 in list
				orderby cuttingOrderLeadPointData_0.LeadPoint.Y.Round(), cuttingOrderLeadPointData_0.LeadPoint.X.Round()
				select cuttingOrderLeadPointData_0).ToList());
		}
		if (list.Count <= 2)
		{
			return list.Select((CuttingOrderLeadPointData cuttingOrderLeadPointData_0) => cuttingOrderLeadPointData_0.CloseShape).ToList();
		}
		List<CuttingOrderLeadPointData> list2 = new List<CuttingOrderLeadPointData>();
		CuttingOrderLeadPointData cuttingOrderLeadPointData = null;
		Dictionary<string, UnitPoint> dictionary = new Dictionary<string, UnitPoint>();
		double num = 0.0;
		int num2 = 0;
		CuttingOrderLeadPointData cuttingOrderLeadPointData2 = list[0];
		list2.Add(cuttingOrderLeadPointData2);
		list.RemoveAt(0);
		while (list.Count > 0)
		{
			UnitPoint unitPoint = smethod_32(cuttingOrderLeadPointData2.CloseShape, dictionary);
			for (; num2 < list.Count; num2++)
			{
				CuttingOrderLeadPointData cuttingOrderLeadPointData3 = list[num2];
				CloseShapeTool closeShape = cuttingOrderLeadPointData3.CloseShape;
				UnitPoint unitPoint2 = UnitPoint.Null;
				if (dictionary.ContainsKey(closeShape.Id))
				{
					unitPoint2 = dictionary[closeShape.Id];
				}
				else
				{
					unitPoint2 = RectangleHelper.RectangleCenterPoint(closeShape.BoundingBox);
					dictionary.Add(closeShape.Id, unitPoint2);
				}
				double num3 = PointHelper.Distance(unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, bool_0: true);
				if (cuttingOrderLeadPointData == null)
				{
					num = num3;
					cuttingOrderLeadPointData = cuttingOrderLeadPointData3;
				}
				else if (num.Round() == num3.Round())
				{
					if (unitPoint.XWhole.GreaterThanInP4(unitPoint2.XWhole))
					{
						num = num3;
						cuttingOrderLeadPointData = cuttingOrderLeadPointData3;
					}
					else if (unitPoint.XWhole.EqualsInPrecision4(unitPoint2.XWhole) && unitPoint.YWhole.GreaterThanInP4(unitPoint2.YWhole))
					{
						num = num3;
						cuttingOrderLeadPointData = cuttingOrderLeadPointData3;
					}
				}
				else if (num == 0.0 || num > num3)
				{
					num = num3;
					cuttingOrderLeadPointData = cuttingOrderLeadPointData3;
				}
			}
			list.Remove(cuttingOrderLeadPointData);
			list2.Add(cuttingOrderLeadPointData);
			cuttingOrderLeadPointData2 = cuttingOrderLeadPointData;
			cuttingOrderLeadPointData = null;
			num = 0.0;
			num2 = 0;
			if (list.Count == 0)
			{
				break;
			}
		}
		return list2.Select((CuttingOrderLeadPointData cuttingOrderLeadPointData_0) => cuttingOrderLeadPointData_0.CloseShape).ToList();
	}

	private static double smethod_31(double double_0, short short_0, double double_1, bool bool_0 = false)
	{
		double num = 0.1;
		if (!bool_0)
		{
			switch (short_0)
			{
			default:
				num = 1.0;
				break;
			case 1:
				num = ((double_0 > 100.0) ? 0.1 : 0.5);
				break;
			case 2:
				num = ((double_0 > 100.0) ? 0.5 : 1.0);
				break;
			case 3:
				num = ((double_0 > 100.0) ? 1 : 2);
				break;
			case 4:
				if (double_0 < double_1)
				{
					return double_1;
				}
				num = 2.0;
				break;
			}
			double_0 += Math.Round(double_0 * num, 0, MidpointRounding.AwayFromZero);
		}
		else
		{
			double_0 -= Math.Round(double_0 * short_0 switch
			{
				1 => 0.1, 
				2 => 0.25, 
				_ => 0.5, 
			}, 0, MidpointRounding.AwayFromZero);
		}
		return double_0;
	}

	private static UnitPoint smethod_32(CloseShapeTool closeShapeTool_0, Dictionary<string, UnitPoint> dictionary_0)
	{
		if (dictionary_0.ContainsKey(closeShapeTool_0.Id))
		{
			return dictionary_0[closeShapeTool_0.Id];
		}
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(closeShapeTool_0.BoundingBox);
		dictionary_0.Add(closeShapeTool_0.Id, unitPoint);
		return unitPoint;
	}

	public static void GetShapes(IEnumerable<CAMShapeTool> ienumerable_0, ref List<CAMShapeTool> list_0)
	{
		foreach (CAMShapeTool item in ienumerable_0)
		{
			if (!item.HasHoles)
			{
				list_0.Add(item);
				continue;
			}
			for (int i = 0; i < item.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
			{
				GetShapes(item.CAMShapeParam.ClosedShapeInnerObjects[i].Children, ref list_0);
			}
			list_0.Add(item);
		}
	}

	public static List<IDrawObject> GetBottomRightObjects(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, bool bool_0 = false)
	{
		if (bool_0)
		{
			list_0 = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList();
		}
		if (list_0.Count == 1 && list_0[0].ObjectType == CommonEnums.eShape.Circle)
		{
			return list_0;
		}
		RectangleF rectangleF_0 = RectangleHelper.GetBoundingRectangleCached(list_0);
		List<UnitPoint> source = (from unitPoint_0 in closeShapeTool_0.GetPolylinePoints(isAllPoints: true)
			where Math.Abs(unitPoint_0.Y - rectangleF_0.Top) < CommonConstants.MMScan
			select unitPoint_0).ToList();
		List<UnitPoint> list = source.OrderByDescending((UnitPoint unitPoint_0) => unitPoint_0.XWhole).ToList();
		List<IDrawObject> list_1 = new List<IDrawObject>();
		foreach (UnitPoint item in list)
		{
			foreach (IDrawObject item2 in list_0)
			{
				if (list_1.Contains(item2))
				{
					continue;
				}
				switch (item2.ObjectType)
				{
				case CommonEnums.eShape.Curve:
					if (ArcHelper.IsPointOnCurve((item2 as CurveTool).CurveParam, item, 4.0))
					{
						list_1.Add(item2);
					}
					break;
				case CommonEnums.eShape.Line:
					if (LineHelper.IsPointInLine((item2 as LineTool).LineParam, item, 4.0))
					{
						list_1.Add(item2);
					}
					break;
				case CommonEnums.eShape.Circle:
				{
					CircleParameter circleParam = (item2 as CircleTool).CircleParam;
					if (CircleHelper.IsPointInCircle(circleParam.CenterPoint, circleParam.Radius, item, 4.0))
					{
						list_1.Add(item2);
					}
					break;
				}
				case CommonEnums.eShape.Arc:
					if (ArcHelper.IsPointOnArc((item2 as ArcTool).ArcParam, item, 4.0))
					{
						list_1.Add(item2);
					}
					break;
				}
			}
		}
		bool flag = false;
		if (list_1.Count == 0)
		{
			flag = true;
			list_1.AddRange(list_0);
		}
		Dictionary<string, UnitPoint[]> dictionary_0 = new Dictionary<string, UnitPoint[]>();
		foreach (IDrawObject item3 in list_1)
		{
			dictionary_0.Add(item3.Id, item3.GetPolylinePoints(isAllPoints: true));
		}
		list_1 = (from idrawObject_0 in list_1
			orderby dictionary_0[idrawObject_0.Id].Min((UnitPoint unitPoint_0) => unitPoint_0.Y.RoundToThreePrecision()), dictionary_0[idrawObject_0.Id].Max((UnitPoint unitPoint_0) => unitPoint_0.X.RoundToThreePrecision()) descending
			select idrawObject_0).ToList();
		if (!flag)
		{
			list_0.ForEach((IDrawObject idrawObject_0) =>
			{
				if (!list_1.Contains(idrawObject_0))
				{
					list_1.Add(idrawObject_0);
				}
			});
		}
		return list_1;
	}

	public static List<IDrawObject> GetRightBottomObjects(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, bool bool_0 = false)
	{
		return smethod_39(CommonEnums.LeadLocationStrategy.BottomRight, list_0, bool_0);
	}

	public static UnitPoint GetRightBottomPoint(IDrawObject idrawObject_0, bool bool_0 = false)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
			if (bool_0)
			{
				list.Add((idrawObject_0 as CurveTool).CurveParam.StartPoint);
				list.Add((idrawObject_0 as CurveTool).CurveParam.EndPoint);
			}
			else if (idrawObject_0.ShapeParam.IsGeneratedObject())
			{
				list.Add((idrawObject_0 as CurveTool).CurveParam.StartPoint);
				list.Add((idrawObject_0 as CurveTool).CurveParam.EndPoint);
			}
			else
			{
				list.Add((idrawObject_0 as CurveTool).CurveParam.ArcCenter);
			}
			break;
		case CommonEnums.eShape.Line:
			list.Add((idrawObject_0 as LineTool).LineParam.StartPoint);
			list.Add((idrawObject_0 as LineTool).LineParam.EndPoint);
			break;
		}
		List<UnitPoint> source = (from unitPoint_0 in list
			orderby unitPoint_0.Y.RoundToThreePrecision(), unitPoint_0.X.RoundToThreePrecision() descending
			select unitPoint_0).ToList();
		return source.FirstOrDefault();
	}

	internal static bool smethod_33(bool bool_0, bool bool_1)
	{
		if (bool_0)
		{
			return bool_1;
		}
		return false;
	}

	internal static CommonEnums.LeadLocationStrategy smethod_34()
	{
		return CommonEnums.LeadLocationStrategy.BottomRight;
	}

	internal static CommonEnums.LeadLocationStrategy smethod_35(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0)
	{
		if (bool_0 && !unitPoint_0.IsEmpty && !(unitPoint_0 == UnitPoint.Empty))
		{
			return smethod_40(cuttingStrategy_0, axisDirection_0, axisDirection_1, unitPoint_0, unitPoint_1);
		}
		return smethod_34();
	}

	internal static UnitPoint smethod_36(CloseShapeTool closeShapeTool_0)
	{
		RectangleF boundingRect = closeShapeTool_0.GetBoundingRect();
		return new UnitPoint(boundingRect.Left, boundingRect.Top);
	}

	internal static UnitPoint smethod_37(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, IDrawObject idrawObject_0, CommonEnums.TryLeadAt tryLeadAt_0, bool bool_0 = false)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			if (bool_0)
			{
				list.Add((idrawObject_0 as CurveTool).CurveParam.StartPoint);
				list.Add((idrawObject_0 as CurveTool).CurveParam.EndPoint);
				break;
			}
			if (idrawObject_0.ShapeParam.IsGeneratedObject())
			{
				list.Add((idrawObject_0 as CurveTool).CurveParam.StartPoint);
				list.Add((idrawObject_0 as CurveTool).CurveParam.EndPoint);
				break;
			}
			CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
			switch (tryLeadAt_0)
			{
			case CommonEnums.TryLeadAt.PointAt315Angle:
			{
				UnitPoint unitPoint = smethod_38(leadLocationStrategy_0, idrawObject_0);
				if (unitPoint != UnitPoint.Empty)
				{
					return unitPoint;
				}
				break;
			}
			case CommonEnums.TryLeadAt.MidPoint:
				return (idrawObject_0 as CurveTool).CurveParam.ArcCenter;
			}
			list.Add(curveParam.StartPoint);
			list.Add(curveParam.EndPoint);
			break;
		}
		case CommonEnums.eShape.Line:
			list.Add((idrawObject_0 as LineTool).LineParam.StartPoint);
			list.Add((idrawObject_0 as LineTool).LineParam.EndPoint);
			break;
		}
		list = smethod_41(leadLocationStrategy_0, list);
		return list.FirstOrDefault();
	}

	internal static UnitPoint smethod_38(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return UnitPoint.Empty;
		}
		RectangleF boundingRect = idrawObject_0.GetBoundingRect();
		Tuple<double, LineTool> tuple = smethod_49(leadLocationStrategy_0, boundingRect);
		double item = tuple.Item1;
		LineTool item2 = tuple.Item2;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			return LineHelper.FindApparentIntersectPoint(idrawObject_0 as LineTool, item2, bool_0: false, bool_1: false);
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveTool curveTool = idrawObject_0 as CurveTool;
			UnitPoint startPoint = curveTool.CurveParam.StartPoint;
			UnitPoint endPoint = curveTool.CurveParam.EndPoint;
			double double_ = 0.01;
			UnitPoint pointOnCurveAtAngle = ArcHelper.GetPointOnCurveAtAngle(curveTool.CurveParam, item, MidpointRounding.AwayFromZero);
			if (pointOnCurveAtAngle.IsEmpty && !(pointOnCurveAtAngle != UnitPoint.Empty))
			{
				UnitPoint unitPoint_ = UnitPoint.Empty;
				UnitPoint unitPoint_2 = UnitPoint.Empty;
				if (IntersectionHelper.CurveLineIntersection(curveTool, item2, ref unitPoint_, ref unitPoint_2, bool_0: false) == 0)
				{
					return UnitPoint.Empty;
				}
				if (!ArcHelper.IsPointOnCurve(curveTool.CurveParam, unitPoint_, MidpointRounding.AwayFromZero))
				{
					unitPoint_ = UnitPoint.Empty;
				}
				if (!ArcHelper.IsPointOnCurve(curveTool.CurveParam, unitPoint_2, MidpointRounding.AwayFromZero))
				{
					unitPoint_2 = UnitPoint.Empty;
				}
				if ((!unitPoint_.IsEmpty && !(unitPoint_ == UnitPoint.Empty)) || (!unitPoint_2.IsEmpty && !(unitPoint_2 == UnitPoint.Empty)))
				{
					if ((!unitPoint_.IsEmpty && !(unitPoint_ == UnitPoint.Empty)) || (unitPoint_2.IsEmpty && !(unitPoint_2 != UnitPoint.Empty)))
					{
						if ((unitPoint_.IsEmpty && !(unitPoint_ != UnitPoint.Empty)) || (!unitPoint_2.IsEmpty && !(unitPoint_2 == UnitPoint.Empty)))
						{
							if (unitPoint_.EqualsInPrecision4(unitPoint_2))
							{
								return unitPoint_;
							}
							pointOnCurveAtAngle = ((!(PointHelper.Distance(item2.LineParam.StartPoint, unitPoint_) < PointHelper.Distance(item2.LineParam.StartPoint, unitPoint_2))) ? unitPoint_2 : unitPoint_);
							if (startPoint.EqualsInPrecision(pointOnCurveAtAngle, double_))
							{
								return startPoint;
							}
							if (endPoint.EqualsInPrecision(pointOnCurveAtAngle, double_))
							{
								return endPoint;
							}
							return pointOnCurveAtAngle;
						}
						return unitPoint_;
					}
					return unitPoint_2;
				}
				return UnitPoint.Empty;
			}
			if (startPoint.EqualsInPrecision(pointOnCurveAtAngle, double_))
			{
				return startPoint;
			}
			if (endPoint.EqualsInPrecision(pointOnCurveAtAngle, double_))
			{
				return endPoint;
			}
			return pointOnCurveAtAngle;
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Circle)
		{
			CircleParameter circleParameter = idrawObject_0.ShapeParam as CircleParameter;
			return CircleHelper.PointOnCircleAtAngle(circleParameter.CenterPoint, circleParameter.Radius, item);
		}
		return UnitPoint.Empty;
	}

	internal static List<IDrawObject> smethod_39(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<IDrawObject> list_0, bool bool_0 = false)
	{
		if (!list_0.IsNullOrEmpty() && list_0.Count != 1)
		{
			if (bool_0)
			{
				list_0 = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList();
			}
			List<UnitPoint> list = new List<UnitPoint>();
			List<Tuple<IDrawObject, List<UnitPoint>>> list2 = new List<Tuple<IDrawObject, List<UnitPoint>>>();
			for (int num = 0; num < list_0.Count; num++)
			{
				IDrawObject drawObject = list_0[num];
				if (drawObject != null)
				{
					UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: false);
					if (polylinePoints != null && polylinePoints.Count() != 0)
					{
						list.AddRange(polylinePoints.ToList());
						list2.Add(Tuple.Create(drawObject, polylinePoints.ToList()));
					}
				}
			}
			if (list != null && list.Count != 0)
			{
				list = list.Distinct().ToList();
				list = smethod_42(leadLocationStrategy_0, list);
				List<IDrawObject> list3 = new List<IDrawObject>();
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					UnitPoint unitPoint_0 = list[num2];
					if (unitPoint_0.IsEmpty || unitPoint_0 == UnitPoint.Empty)
					{
						continue;
					}
					List<Tuple<IDrawObject, List<UnitPoint>>> list4 = list2.Where((Tuple<IDrawObject, List<UnitPoint>> tuple_0) => tuple_0.Item2.Exists((UnitPoint unitPoint_3) => unitPoint_3.EqualsInPrecision4(unitPoint_0))).ToList();
					if (list4 == null || list4.Count == 0)
					{
						continue;
					}
					if (list4.Count == 1)
					{
						Tuple<IDrawObject, List<UnitPoint>> tuple = list4.First();
						list3.Add(tuple.Item1);
						list2.Remove(tuple);
						continue;
					}
					RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list4.Select((Tuple<IDrawObject, List<UnitPoint>> tuple_0) => tuple_0.Item1).ToList());
					Tuple<double, LineTool> tuple2 = smethod_49(leadLocationStrategy_0, boundingRectangleCached);
					LineTool item = tuple2.Item2;
					List<Tuple<IDrawObject, List<UnitPoint>>> list5 = new List<Tuple<IDrawObject, List<UnitPoint>>>();
					for (int num3 = 0; num3 < list4.Count; num3++)
					{
						Tuple<IDrawObject, List<UnitPoint>> tuple3 = list4[num3];
						if (tuple3 == null)
						{
							continue;
						}
						if (tuple3.Item1.ObjectType == CommonEnums.eShape.Line)
						{
							UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(tuple3.Item1 as LineTool, item, bool_0: false, bool_1: false);
							if (unitPoint.IsEmpty || unitPoint == UnitPoint.Empty)
							{
								LineTool lineTool = tuple3.Item1 as LineTool;
								if (!(PointHelper.Distance(lineTool.LineParam.StartPoint, item.LineParam.EndPoint) <= CommonConstants.ConnectionTolerance) && !(PointHelper.Distance(lineTool.LineParam.EndPoint, item.LineParam.EndPoint) <= CommonConstants.ConnectionTolerance))
								{
									continue;
								}
							}
							list5.Add(tuple3);
						}
						else if (tuple3.Item1.ObjectType == CommonEnums.eShape.Curve)
						{
							UnitPoint unitPoint_1 = UnitPoint.Empty;
							UnitPoint unitPoint_2 = UnitPoint.Empty;
							if (IntersectionHelper.CurveLineIntersection(tuple3.Item1 as CurveTool, item, ref unitPoint_1, ref unitPoint_2, bool_0: false) != 0)
							{
								list5.Add(tuple3);
							}
						}
					}
					if (list5 != null && list5.Count != 0)
					{
						if (list5.Count == 1)
						{
							Tuple<IDrawObject, List<UnitPoint>> tuple4 = list5.First();
							list3.Add(tuple4.Item1);
							list2.Remove(tuple4);
							continue;
						}
						List<Tuple<Tuple<IDrawObject, List<UnitPoint>>, double>> list6 = new List<Tuple<Tuple<IDrawObject, List<UnitPoint>>, double>>();
						for (int num4 = 0; num4 < list5.Count; num4++)
						{
							Tuple<IDrawObject, List<UnitPoint>> tuple5 = list5[num4];
							double item2 = PointHelper.Distance(unitPoint_0, ShapeHelper.GetStartPoint(tuple5.Item1));
							list6.Add(Tuple.Create(tuple5, item2));
						}
						Tuple<Tuple<IDrawObject, List<UnitPoint>>, double> tuple6 = list6.OrderBy((Tuple<Tuple<IDrawObject, List<UnitPoint>>, double> tuple_0) => tuple_0.Item2).FirstOrDefault();
						if (tuple6 != null)
						{
							list3.Add(tuple6.Item1.Item1);
							list2.Remove(tuple6.Item1);
						}
					}
					else
					{
						Tuple<IDrawObject, List<UnitPoint>> tuple7 = list4.First();
						list3.Add(tuple7.Item1);
						list2.Remove(tuple7);
					}
				}
				if (list3 != null && list3.Count != 0)
				{
					return list3;
				}
				return list_0;
			}
			return list_0;
		}
		return list_0;
	}

	private static CommonEnums.LeadLocationStrategy smethod_40(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		if (axisDirection_0 == CommonEnums.AxisDirection.Positive && axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			switch (cuttingStrategy_0)
			{
			case CommonEnums.CuttingStrategy.Strategy1:
				return CommonEnums.LeadLocationStrategy.TopRight;
			case CommonEnums.CuttingStrategy.Strategy2:
				if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
				{
					double double_2 = unitPoint_0.Y - unitPoint_1.Y;
					if (double_2.GreaterThanInP4(0.0))
					{
						return CommonEnums.LeadLocationStrategy.TopRight;
					}
					return CommonEnums.LeadLocationStrategy.BottomRight;
				}
				return CommonEnums.LeadLocationStrategy.TopRight;
			case CommonEnums.CuttingStrategy.Strategy3:
				return CommonEnums.LeadLocationStrategy.BottomRight;
			case CommonEnums.CuttingStrategy.Strategy4:
				if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
				{
					double double_ = unitPoint_0.X - unitPoint_1.X;
					if (double_.GreaterThanInP4(0.0))
					{
						return CommonEnums.LeadLocationStrategy.BottomRight;
					}
					return CommonEnums.LeadLocationStrategy.BottomLeft;
				}
				return CommonEnums.LeadLocationStrategy.BottomRight;
			}
		}
		else if (axisDirection_0 == CommonEnums.AxisDirection.Positive && axisDirection_1 == CommonEnums.AxisDirection.Negetive)
		{
			switch (cuttingStrategy_0)
			{
			case CommonEnums.CuttingStrategy.Strategy1:
				return CommonEnums.LeadLocationStrategy.BottomRight;
			case CommonEnums.CuttingStrategy.Strategy2:
				if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
				{
					double double_4 = unitPoint_1.Y - unitPoint_0.Y;
					if (double_4.GreaterThanInP4(0.0))
					{
						return CommonEnums.LeadLocationStrategy.BottomRight;
					}
					return CommonEnums.LeadLocationStrategy.TopRight;
				}
				return CommonEnums.LeadLocationStrategy.BottomRight;
			case CommonEnums.CuttingStrategy.Strategy3:
				return CommonEnums.LeadLocationStrategy.BottomRight;
			case CommonEnums.CuttingStrategy.Strategy4:
				if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
				{
					double double_3 = unitPoint_0.X - unitPoint_1.X;
					if (double_3.GreaterThanInP4(0.0))
					{
						return CommonEnums.LeadLocationStrategy.BottomRight;
					}
					return CommonEnums.LeadLocationStrategy.BottomLeft;
				}
				return CommonEnums.LeadLocationStrategy.BottomRight;
			}
		}
		else if (axisDirection_0 == CommonEnums.AxisDirection.Negetive && axisDirection_1 == CommonEnums.AxisDirection.Positive)
		{
			switch (cuttingStrategy_0)
			{
			case CommonEnums.CuttingStrategy.Strategy1:
				return CommonEnums.LeadLocationStrategy.TopRight;
			case CommonEnums.CuttingStrategy.Strategy2:
				if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
				{
					double double_6 = unitPoint_0.Y - unitPoint_1.Y;
					if (double_6.GreaterThanInP4(0.0))
					{
						return CommonEnums.LeadLocationStrategy.TopRight;
					}
					return CommonEnums.LeadLocationStrategy.BottomRight;
				}
				return CommonEnums.LeadLocationStrategy.TopRight;
			case CommonEnums.CuttingStrategy.Strategy3:
				return CommonEnums.LeadLocationStrategy.BottomLeft;
			case CommonEnums.CuttingStrategy.Strategy4:
				if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
				{
					double double_5 = unitPoint_1.X - unitPoint_0.X;
					if (double_5.GreaterThanInP4(0.0))
					{
						return CommonEnums.LeadLocationStrategy.BottomLeft;
					}
					return CommonEnums.LeadLocationStrategy.BottomRight;
				}
				return CommonEnums.LeadLocationStrategy.BottomLeft;
			}
		}
		else if (axisDirection_0 == CommonEnums.AxisDirection.Negetive && axisDirection_1 == CommonEnums.AxisDirection.Negetive)
		{
			switch (cuttingStrategy_0)
			{
			case CommonEnums.CuttingStrategy.Strategy1:
				return CommonEnums.LeadLocationStrategy.BottomRight;
			case CommonEnums.CuttingStrategy.Strategy2:
				if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
				{
					double double_8 = unitPoint_1.Y - unitPoint_0.Y;
					if (double_8.GreaterThanInP4(0.0))
					{
						return CommonEnums.LeadLocationStrategy.BottomRight;
					}
					return CommonEnums.LeadLocationStrategy.TopRight;
				}
				return CommonEnums.LeadLocationStrategy.BottomRight;
			case CommonEnums.CuttingStrategy.Strategy3:
				return CommonEnums.LeadLocationStrategy.BottomLeft;
			case CommonEnums.CuttingStrategy.Strategy4:
				if (!unitPoint_1.IsEmpty && !(unitPoint_1 == UnitPoint.Empty))
				{
					double double_7 = unitPoint_1.X - unitPoint_0.X;
					if (double_7.GreaterThanInP4(0.0))
					{
						return CommonEnums.LeadLocationStrategy.BottomLeft;
					}
					return CommonEnums.LeadLocationStrategy.BottomRight;
				}
				return CommonEnums.LeadLocationStrategy.BottomLeft;
			}
		}
		return CommonEnums.LeadLocationStrategy.BottomRight;
	}

	private static List<UnitPoint> smethod_41(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			list_0 = smethod_43(leadLocationStrategy_0, list_0);
			return list_0;
		}
		return list_0;
	}

	private static List<UnitPoint> smethod_42(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			list_0 = smethod_45(leadLocationStrategy_0, list_0);
			return list_0;
		}
		return list_0;
	}

	private static List<UnitPoint> smethod_43(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
	{
		return smethod_44(leadLocationStrategy_0, list_0);
	}

	private static List<UnitPoint> smethod_44(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
	{
		return leadLocationStrategy_0 switch
		{
			CommonEnums.LeadLocationStrategy.BottomRight => (from unitPoint_0 in list_0
				orderby smethod_47(unitPoint_0.YWhole), smethod_47(unitPoint_0.XWhole) descending
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.RightBottom => (from unitPoint_0 in list_0
				orderby smethod_47(unitPoint_0.XWhole) descending, smethod_47(unitPoint_0.YWhole)
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.BottomLeft => (from unitPoint_0 in list_0
				orderby smethod_47(unitPoint_0.YWhole), smethod_47(unitPoint_0.XWhole)
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.LeftBottom => (from unitPoint_0 in list_0
				orderby smethod_47(unitPoint_0.XWhole), smethod_47(unitPoint_0.YWhole)
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.TopLeft => (from unitPoint_0 in list_0
				orderby smethod_47(unitPoint_0.YWhole) descending, smethod_47(unitPoint_0.XWhole)
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.LeftTop => (from unitPoint_0 in list_0
				orderby smethod_47(unitPoint_0.XWhole), smethod_47(unitPoint_0.YWhole) descending
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.TopRight => (from unitPoint_0 in list_0
				orderby smethod_47(unitPoint_0.YWhole) descending, smethod_47(unitPoint_0.XWhole) descending
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.RightTop => (from unitPoint_0 in list_0
				orderby smethod_47(unitPoint_0.XWhole) descending, smethod_47(unitPoint_0.YWhole) descending
				select unitPoint_0).ToList(), 
			_ => list_0, 
		};
	}

	private static List<UnitPoint> smethod_45(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
	{
		return smethod_46(leadLocationStrategy_0, list_0);
	}

	private static List<UnitPoint> smethod_46(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, List<UnitPoint> list_0)
	{
		int int_0 = 6;
		return leadLocationStrategy_0 switch
		{
			CommonEnums.LeadLocationStrategy.BottomRight => (from unitPoint_0 in list_0
				orderby smethod_48(unitPoint_0.YWhole, int_0), smethod_48(unitPoint_0.XWhole, int_0) descending
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.RightBottom => (from unitPoint_0 in list_0
				orderby smethod_48(unitPoint_0.XWhole, int_0) descending, smethod_48(unitPoint_0.YWhole, int_0)
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.BottomLeft => (from unitPoint_0 in list_0
				orderby smethod_48(unitPoint_0.YWhole, int_0), smethod_48(unitPoint_0.XWhole, int_0)
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.LeftBottom => (from unitPoint_0 in list_0
				orderby smethod_48(unitPoint_0.XWhole, int_0), smethod_48(unitPoint_0.YWhole, int_0)
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.TopLeft => (from unitPoint_0 in list_0
				orderby smethod_48(unitPoint_0.YWhole, int_0) descending, smethod_48(unitPoint_0.XWhole, int_0)
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.LeftTop => (from unitPoint_0 in list_0
				orderby smethod_48(unitPoint_0.XWhole, int_0), smethod_48(unitPoint_0.YWhole, int_0) descending
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.TopRight => (from unitPoint_0 in list_0
				orderby smethod_48(unitPoint_0.YWhole, int_0) descending, smethod_48(unitPoint_0.XWhole, int_0) descending
				select unitPoint_0).ToList(), 
			CommonEnums.LeadLocationStrategy.RightTop => (from unitPoint_0 in list_0
				orderby smethod_48(unitPoint_0.XWhole, int_0) descending, smethod_48(unitPoint_0.YWhole, int_0) descending
				select unitPoint_0).ToList(), 
			_ => list_0, 
		};
	}

	private static double smethod_47(double double_0)
	{
		return double_0.Round();
	}

	private static double smethod_48(double double_0, int int_0)
	{
		return double_0.Round(int_0);
	}

	private static Tuple<double, LineTool> smethod_49(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, RectangleF rectangleF_0)
	{
		double double_ = Math.Sqrt(rectangleF_0.Width * rectangleF_0.Width + rectangleF_0.Height * rectangleF_0.Height);
		UnitPoint unitPoint = UnitPoint.Empty;
		UnitPoint p = UnitPoint.Empty;
		double item = 0.0;
		switch (leadLocationStrategy_0)
		{
		case CommonEnums.LeadLocationStrategy.BottomRight:
		case CommonEnums.LeadLocationStrategy.RightBottom:
			item = 315.0;
			unitPoint = new UnitPoint(rectangleF_0.Right, rectangleF_0.Top);
			p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(135.0), double_, bool_0: false);
			break;
		case CommonEnums.LeadLocationStrategy.BottomLeft:
		case CommonEnums.LeadLocationStrategy.LeftBottom:
			item = 225.0;
			unitPoint = new UnitPoint(rectangleF_0.Left, rectangleF_0.Top);
			p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(45.0), double_, bool_0: false);
			break;
		case CommonEnums.LeadLocationStrategy.TopLeft:
		case CommonEnums.LeadLocationStrategy.LeftTop:
			item = 135.0;
			unitPoint = new UnitPoint(rectangleF_0.Left, rectangleF_0.Bottom);
			p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(315.0), double_, bool_0: false);
			break;
		case CommonEnums.LeadLocationStrategy.TopRight:
		case CommonEnums.LeadLocationStrategy.RightTop:
			item = 45.0;
			unitPoint = new UnitPoint(rectangleF_0.Right, rectangleF_0.Bottom);
			p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(225.0), double_, bool_0: false);
			break;
		}
		LineTool line = LineTool.GetLine(new LineParameter(unitPoint, p));
		return Tuple.Create(item, line);
	}

	public static List<IDrawObject> ArrangeLineObjectsAccordingToWiderAngle(bool bool_0, List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return list_0;
		}
		double num = -1.0;
		IDrawObject item = null;
		IDrawObject item2 = null;
		for (int i = 0; i < list_0.Count; i++)
		{
			int previousIndex = ShapeHelper.GetPreviousIndex(i, list_0.Count);
			IDrawObject drawObject = list_0[i];
			IDrawObject drawObject2 = list_0[previousIndex];
			LineTool lineTool = null;
			LineTool lineTool2 = null;
			if (drawObject.ObjectType == CommonEnums.eShape.Line && drawObject2.ObjectType == CommonEnums.eShape.Line)
			{
				lineTool = drawObject as LineTool;
				lineTool2 = drawObject2 as LineTool;
			}
			else if (drawObject.ObjectType == CommonEnums.eShape.Line && drawObject2.ObjectType == CommonEnums.eShape.Curve)
			{
				if (drawObject2.ShapeParam.IsGeneratedObject())
				{
					IDrawObject drawObject3 = ShapeHelper.smethod_64(drawObject2, list_0);
					if (drawObject3.ObjectType == CommonEnums.eShape.Line)
					{
						lineTool = drawObject as LineTool;
						lineTool2 = drawObject3 as LineTool;
					}
				}
			}
			else if (drawObject.ObjectType == CommonEnums.eShape.Curve && drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject.ShapeParam.IsGeneratedObject())
			{
				IDrawObject drawObject4 = ShapeHelper.smethod_65(drawObject, list_0);
				if (drawObject4.ObjectType == CommonEnums.eShape.Line)
				{
					lineTool = drawObject4 as LineTool;
					lineTool2 = drawObject2 as LineTool;
				}
			}
			if (lineTool != null && lineTool2 != null && !lineTool.LineParam.Angle.LessOrEqualsInPrecision(lineTool2.LineParam.Angle, 2.0))
			{
				UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(lineTool, lineTool2);
				double num2 = -1.0;
				num2 = ((!connectionPoint.IsEmpty) ? LineHelper.GetAngleBetweenLines(bool_0, bool_1: true, connectionPoint, lineTool, lineTool2) : LineHelper.GetAngleBetweenLines(bool_0, bool_1: true, lineTool, lineTool2));
				if (!(num2 < 0.0) && (num < 0.0 || num2.GreaterThanInPrecision(num, 1)))
				{
					num = num2;
					item = lineTool2;
					item2 = lineTool;
				}
			}
		}
		if (num < 0.0)
		{
			return list_0;
		}
		int num3 = list_0.IndexOf(item2);
		int num4 = list_0.IndexOf(item);
		List<IDrawObject> list = new List<IDrawObject>();
		if (num3 < num4)
		{
			list.AddRange(list_0.Skip(num3).Take(num4).ToList());
			list.AddRange(list_0.Skip(num4).ToList());
			list.AddRange(list_0.Skip(0).Take(num3).ToList());
		}
		else
		{
			list.AddRange(list_0.Skip(num3).ToList());
			list.AddRange(list_0.Skip(0).Take(num4 + 1).ToList());
			list.AddRange(list_0.Skip(num4 + 1).Take(num3 - num4 - 1).ToList());
		}
		return list;
	}

	public static List<IDrawObject> ArrangeDrawingObjectsAccordingToConvexArcOrCurve(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, bool bool_0 = true)
	{
		if (closeShapeTool_0 != null && !list_0.IsNullOrEmpty())
		{
			if (!list_0.Exists((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Arc2 || idrawObject_0.ObjectType == CommonEnums.eShape.Arc3 || idrawObject_0.ObjectType == CommonEnums.eShape.Curve))
			{
				return list_0;
			}
			int num = -1;
			for (int num2 = 0; num2 < list_0.Count; num2++)
			{
				IDrawObject drawObject = list_0[num2];
				if (drawObject != null && (!bool_0 || !drawObject.ShapeParam.IsGeneratedObject()))
				{
					bool flag = false;
					if (drawObject.ObjectType == CommonEnums.eShape.Arc)
					{
						flag = ArcHelper.IsConvexArc(drawObject as ArcTool, closeShapeTool_0);
					}
					else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
					{
						flag = ArcHelper.IsConvexCurve(drawObject as CurveTool, closeShapeTool_0);
					}
					if (flag)
					{
						num = num2;
						break;
					}
				}
			}
			if (num < 0)
			{
				return list_0;
			}
			return ShapeHelper.ReOrderShapes(num, list_0);
		}
		return list_0;
	}

	public static List<IDrawObject> ArrangeDrawingObjectsAccordingToLongestLine(List<IDrawObject> list_0, bool bool_0 = true)
	{
		if (list_0.IsNullOrEmpty())
		{
			return list_0;
		}
		if (!list_0.Exists((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line))
		{
			return list_0;
		}
		double num = -1.0;
		int num2 = -1;
		for (int num3 = 0; num3 < list_0.Count; num3++)
		{
			IDrawObject drawObject = list_0[num3];
			if (drawObject != null && drawObject.ObjectType == CommonEnums.eShape.Line && (!bool_0 || !drawObject.ShapeParam.IsGeneratedObject()))
			{
				double length = (drawObject.ShapeParam as LineParameter).Length;
				if (length.GreaterThanInP4(num))
				{
					num2 = num3;
					num = length;
				}
			}
		}
		if (!(num < 0.0) && num2 >= 0)
		{
			return ShapeHelper.ReOrderShapes(num2, list_0);
		}
		return list_0;
	}

	[CompilerGenerated]
	private static double smethod_50(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Area();
	}

	[CompilerGenerated]
	private static bool smethod_51(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.HasHoles;
	}

	[CompilerGenerated]
	private static bool smethod_52(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.HasHoles;
	}

	[CompilerGenerated]
	private static bool smethod_53(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0;
	}

	[CompilerGenerated]
	private static bool smethod_54(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Children.Count > 0;
	}

	[CompilerGenerated]
	private static bool smethod_55(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0;
	}

	[CompilerGenerated]
	private static bool smethod_56(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Children.Count > 0;
	}

	[CompilerGenerated]
	private static bool smethod_57(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0;
	}

	[CompilerGenerated]
	private static bool smethod_58(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Children.Count > 0;
	}

	[CompilerGenerated]
	private static bool smethod_59(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0;
	}

	[CompilerGenerated]
	private static bool smethod_60(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Children.Count > 0;
	}

	[CompilerGenerated]
	private static bool smethod_61(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count > 0;
	}

	[CompilerGenerated]
	private static bool smethod_62(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Children.Count > 0;
	}

	[CompilerGenerated]
	private static double smethod_63(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_64(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_65(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_66(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_67(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_68(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_69(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_70(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_71(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_72(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_73(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_74(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_75(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_76(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_77(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_78(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_79(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_80(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_81(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_82(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_83(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_84(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_85(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_86(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_87(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_88(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_89(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_90(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_91(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_92(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_93(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_94(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_95(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_96(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_97(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_98(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_99(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_100(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_101(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_102(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_103(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_104(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_105(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_106(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_107(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_108(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_109(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_110(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_111(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_112(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_113(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_114(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_115(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_116(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_117(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_118(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_119(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_120(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_121(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_122(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_123(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_124(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_125(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_126(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_127(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_128(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_129(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_130(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_131(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_132(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_133(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_134(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_135(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_136(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_137(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_138(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_139(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_140(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_141(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_142(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_143(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_144(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_145(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_146(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_147(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_148(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_149(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_150(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_151(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_152(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_153(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_154(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_155(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_156(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_157(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_158(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_159(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_160(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_161(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_162(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_163(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_164(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_165(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_166(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_167(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_168(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_169(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_170(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_171(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_172(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_173(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_174(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_175(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_176(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_177(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_178(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_179(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_180(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_181(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_182(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_183(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_184(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_185(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_186(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_187(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_188(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_189(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_190(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_191(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_192(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_193(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_194(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_195(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_196(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_197(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_198(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_199(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_200(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_201(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_202(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_203(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_204(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_205(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_206(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_207(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_208(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_209(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_210(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_211(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_212(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_213(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_214(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_215(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_216(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_217(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_218(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_219(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_220(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_221(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_222(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_223(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_224(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_225(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_226(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_227(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_228(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_229(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_230(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_231(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_232(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_233(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_234(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_235(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_236(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_237(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_238(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_239(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.CloseShape;
	}

	[CompilerGenerated]
	private static double smethod_240(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_241(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_242(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_243(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_244(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_245(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_246(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_247(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_248(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_249(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_250(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_251(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_252(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_253(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_254(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_255(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_256(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_257(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_258(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_259(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_260(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_261(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_262(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_263(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_264(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_265(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_266(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_267(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_268(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_269(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_270(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_271(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_272(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_273(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_274(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_275(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_276(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_277(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_278(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_279(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_280(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_281(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_282(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_283(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_284(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_285(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_286(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_287(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_288(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.CloseShape;
	}

	[CompilerGenerated]
	private static double smethod_289(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_290(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_291(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_292(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_293(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_294(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_295(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_296(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_297(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_298(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_299(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_300(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_301(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_302(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_303(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_304(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_305(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_306(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_307(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_308(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_309(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_310(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_311(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_312(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_313(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_314(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_315(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_316(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_317(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_318(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_319(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_320(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_321(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_322(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_323(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_324(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_325(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_326(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_327(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_328(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_329(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_330(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_331(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_332(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_333(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_334(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_335(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_336(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_337(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.CloseShape;
	}

	[CompilerGenerated]
	private static double smethod_338(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_339(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_340(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_341(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_342(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_343(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_344(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_345(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_346(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_347(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_348(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_349(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_350(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_351(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_352(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_353(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_354(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_355(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_356(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_357(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_358(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_359(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_360(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_361(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_362(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_363(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_364(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_365(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_366(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_367(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_368(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_369(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_370(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_371(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_372(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_373(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_374(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_375(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_376(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_377(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_378(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_379(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_380(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_381(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_382(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_383(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_384(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_385(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_386(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.CloseShape;
	}

	[CompilerGenerated]
	private static double smethod_387(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_388(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_389(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_390(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_391(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_392(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_393(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_394(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_395(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_396(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_397(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_398(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_399(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_400(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_401(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_402(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_403(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_404(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_405(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_406(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_407(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_408(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_409(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_410(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_411(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_412(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_413(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_414(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_415(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_416(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static double smethod_417(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.Y.Round();
	}

	[CompilerGenerated]
	private static double smethod_418(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.LeadPoint.X.Round();
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_419(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.CloseShape;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_420(CuttingOrderLeadPointData cuttingOrderLeadPointData_0)
	{
		return cuttingOrderLeadPointData_0.CloseShape;
	}

	[CompilerGenerated]
	private static bool smethod_421(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static double smethod_422(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_423(UnitPoint unitPoint_0)
	{
		return unitPoint_0.Y.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_424(UnitPoint unitPoint_0)
	{
		return unitPoint_0.X.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static bool smethod_425(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_426(Tuple<IDrawObject, List<UnitPoint>> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static double smethod_427(Tuple<Tuple<IDrawObject, List<UnitPoint>>, double> tuple_0)
	{
		return tuple_0.Item2;
	}

	[CompilerGenerated]
	private static double smethod_428(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static double smethod_429(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.XWhole);
	}

	[CompilerGenerated]
	private static double smethod_430(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.XWhole);
	}

	[CompilerGenerated]
	private static double smethod_431(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static double smethod_432(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static double smethod_433(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.XWhole);
	}

	[CompilerGenerated]
	private static double smethod_434(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.XWhole);
	}

	[CompilerGenerated]
	private static double smethod_435(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static double smethod_436(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static double smethod_437(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.XWhole);
	}

	[CompilerGenerated]
	private static double smethod_438(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.XWhole);
	}

	[CompilerGenerated]
	private static double smethod_439(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static double smethod_440(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static double smethod_441(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.XWhole);
	}

	[CompilerGenerated]
	private static double smethod_442(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.XWhole);
	}

	[CompilerGenerated]
	private static double smethod_443(UnitPoint unitPoint_0)
	{
		return smethod_47(unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static bool smethod_444(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Arc && idrawObject_0.ObjectType != CommonEnums.eShape.Arc2 && idrawObject_0.ObjectType != CommonEnums.eShape.Arc3)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.Curve;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_445(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
	}
}
