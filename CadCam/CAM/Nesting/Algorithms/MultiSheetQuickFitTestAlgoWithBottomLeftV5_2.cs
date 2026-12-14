using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.CAM.Nesting.Algorithms;

public class MultiSheetQuickFitTestAlgoWithBottomLeftV5_2 : INestingAlgorithm
{
	private enum Enum17
	{

	}

	private class Class1763
	{
		private List<Class1764> list_0 = new List<Class1764>();

		[CompilerGenerated]
		private RectangleF rectangleF_0;

		public RectangleF RectangleF_0
		{
			[CompilerGenerated]
			get
			{
				return rectangleF_0;
			}
			[CompilerGenerated]
			set
			{
				rectangleF_0 = value;
			}
		}

		public List<Class1764> List_0
		{
			get
			{
				return list_0;
			}
			set
			{
				list_0 = value;
			}
		}

		public void method_0(List<Class1764> list_1)
		{
			list_1.ForEach(method_1);
		}

		public void method_1(Class1764 class1764_0)
		{
			list_0.Add(class1764_0);
			RectangleF_0 = ((list_0.Count == 1) ? class1764_0.RectangleF_0 : RectangleF.Union(RectangleF_0, class1764_0.RectangleF_0));
		}
	}

	private class Class1764
	{
		private List<CAMShapeTool> shapes = new List<CAMShapeTool>();

		[CompilerGenerated]
		private RectangleF rectangleF_0;

		public RectangleF RectangleF_0
		{
			[CompilerGenerated]
			get
			{
				return rectangleF_0;
			}
			[CompilerGenerated]
			set
			{
				rectangleF_0 = value;
			}
		}

		public List<CAMShapeTool> List_0
		{
			get
			{
				return shapes;
			}
			set
			{
				shapes = value;
			}
		}

		public void method_0(List<CAMShapeTool> list_0)
		{
			list_0.ForEach(method_1);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			shapes.Add(camshapeTool_0);
			RectangleF_0 = ((shapes.Count == 1) ? camshapeTool_0.BoundingBox : RectangleF.Union(RectangleF_0, camshapeTool_0.BoundingBox));
		}

		public Class1764 method_2()
		{
			Class1764 @class = new Class1764();
			@class.method_0(shapes);
			return @class;
		}
	}

	[CompilerGenerated]
	private sealed class Class1765
	{
		public WPFCamCanvas camCanvas;

		public void method_0()
		{
			Common.ShowMessage(camCanvas.Parent as Window, CommonFunction.GetUIMessage("SHAPE_OUT_OF_SHEET"), CommonFunction.GetUIMessage("OUT_OF_SHEET"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	[CompilerGenerated]
	private sealed class Class1766
	{
		public WPFCamCanvas camCanvas;

		public void method_0()
		{
			Common.ShowMessage(camCanvas.Parent as Window, CommonFunction.GetUIMessage("SHAPE_OUT_OF_SHEET"), CommonFunction.GetUIMessage("OUT_OF_SHEET"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	[CompilerGenerated]
	private sealed class Class1767
	{
		private sealed class Class1768
		{
			public Class1767 class1767_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class1769
		{
			public Class1767 class1767_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class1770
		{
			public Class1767 class1767_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class1771
		{
			public Class1767 class1767_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class1772
		{
			public Class1767 class1767_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		public List<CAMShapeTool> list_0;

		public void method_0(NestingShapeGroup nestingShapeGroup_0)
		{
			list_0.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}

		public void method_1(NestingShapeGroup nestingShapeGroup_0)
		{
			list_0.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}

		public void method_2(NestingShapeGroup nestingShapeGroup_0)
		{
			list_0.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}

		public void method_3(NestingShapeGroup nestingShapeGroup_0)
		{
			list_0.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}

		public void method_4(NestingShapeGroup nestingShapeGroup_0)
		{
			list_0.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1773
	{
		public Class1767 class1767_0;

		public List<CAMShapeTool> shapes;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			shapes.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1774
	{
		public int int_0;

		public int int_1;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.Rotation == int_0;
		}

		public bool method_1(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.Rotation == int_1;
		}
	}

	[CompilerGenerated]
	private sealed class Class1775
	{
		public List<CAMShapeTool> list_0;
	}

	[CompilerGenerated]
	private sealed class Class1776
	{
		public Class1775 class1775_0;

		public int int_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.Id == class1775_0.list_0[int_0].Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1777
	{
		public Class1776 class1776_0;

		public Class1775 class1775_0;

		public RectangleF rectangleF_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.BoundingBox.Width * closeShapeTool_0.BoundingBox.Height >= rectangleF_0.Width * rectangleF_0.Height;
		}
	}

	[CompilerGenerated]
	private sealed class Class1778
	{
		public Class1777 class1777_0;

		public Class1776 class1776_0;

		public Class1775 class1775_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1779
	{
		public Class1778 class1778_0;

		public Class1777 class1777_0;

		public Class1776 class1776_0;

		public Class1775 class1775_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1780
	{
		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1781
	{
		public Class1780 class1780_0;

		public int int_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.Rotation += int_0;
			if (camshapeTool_0.Rotation > 4)
			{
				camshapeTool_0.Rotation %= 4;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1782
	{
		public Class1781 class1781_0;

		public Class1780 class1780_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1783
	{
		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1784
	{
		public Class1783 class1783_0;

		public int int_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.Rotation += int_0;
			if (camshapeTool_0.Rotation > 4)
			{
				camshapeTool_0.Rotation %= 4;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1785
	{
		public Class1784 class1784_0;

		public Class1783 class1783_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1786
	{
		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public UnitPoint unitPoint_2;

		public UnitPoint unitPoint_3;

		public UnitPoint unitPoint_4;

		public UnitPoint unitPoint_5;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_3);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_4);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_3);
		}

		public void method_3(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_4);
		}

		public void method_4(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_0);
		}

		public void method_5(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_0);
		}

		public void method_6(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_1);
		}

		public void method_7(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_1);
		}

		public void method_8(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_2);
		}

		public void method_9(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_2);
		}

		public void method_10(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_5);
		}

		public void method_11(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_2);
		}

		public void method_12(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_5);
		}

		public void method_13(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_2);
		}
	}

	[CompilerGenerated]
	private sealed class Class1787
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1788
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1789
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1790
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Data.ToString().ToLowerInvariant() == camshapeTool_0.Data.ToString().ToLowerInvariant();
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Data.ToString().ToLowerInvariant() == camshapeTool_0.Data.ToString().ToLowerInvariant();
		}
	}

	[CompilerGenerated]
	private sealed class Class1791
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1792
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_2(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1793
	{
		public RectangleF rectangleF_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			if (!(camshapeTool_0.BoundingBox.Width > rectangleF_0.Width))
			{
				return camshapeTool_0.BoundingBox.Height > rectangleF_0.Height;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1794
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(Class1763 class1763_0)
		{
			return class1763_0.RectangleF_0.Contains(camshapeTool_0.BoundingBox.Location);
		}

		public bool method_1(Class1763 class1763_0)
		{
			return class1763_0.RectangleF_0.Contains(camshapeTool_0.BoundingBox.Location);
		}
	}

	[CompilerGenerated]
	private sealed class Class1795
	{
		private sealed class Class1796
		{
			public Class1795 class1795_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class1797
		{
			public Class1795 class1795_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class1798
		{
			public Class1795 class1795_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class1799
		{
			public Class1795 class1795_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class1800
		{
			public Class1795 class1795_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class1801
		{
			public Class1795 class1795_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		public List<CAMShapeTool> list_0;

		public void method_0(NestingShapeGroup nestingShapeGroup_0)
		{
			list_0.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}

		public void method_1(NestingShapeGroup nestingShapeGroup_0)
		{
			list_0.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}

		public void method_2(NestingShapeGroup nestingShapeGroup_0)
		{
			list_0.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}

		public void method_3(NestingShapeGroup nestingShapeGroup_0)
		{
			list_0.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}

		public void method_4(NestingShapeGroup nestingShapeGroup_0)
		{
			list_0.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}

		public void method_5(NestingShapeGroup nestingShapeGroup_0)
		{
			list_0.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1802
	{
		public Class1795 class1795_0;

		public List<CAMShapeTool> shapes;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			shapes.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1803
	{
		public CAMShapeTool camshapeTool_0;

		public int int_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_2(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_3(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_4(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_5(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public void method_6(Class1763 class1763_0)
		{
			class1763_0.List_0.ForEach((Class1764 class1764_0) =>
			{
				class1764_0.List_0.ForEach((CAMShapeTool camshapeTool_1) =>
				{
					if (camshapeTool_1.Id == camshapeTool_0.Id)
					{
						int_0++;
					}
				});
			});
		}

		public bool method_7(NestingShapeGroup nestingShapeGroup_0)
		{
			return nestingShapeGroup_0.Shapes[0].Id == camshapeTool_0.Id;
		}

		public void method_8(Class1764 class1764_0)
		{
			class1764_0.List_0.ForEach((CAMShapeTool camshapeTool_1) =>
			{
				if (camshapeTool_1.Id == camshapeTool_0.Id)
				{
					int_0++;
				}
			});
		}

		public void method_9(CAMShapeTool camshapeTool_1)
		{
			if (camshapeTool_1.Id == camshapeTool_0.Id)
			{
				int_0++;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1804
	{
		public Class1803 class1803_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1805
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_2(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1806
	{
		public Class1805 class1805_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1807
	{
		public Class1806 class1806_0;

		public Class1805 class1805_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1808
	{
		public Class1807 class1807_0;

		public Class1806 class1806_0;

		public Class1805 class1805_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1809
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(Class1763 class1763_0)
		{
			return class1763_0.List_0[0].List_0[0].Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1810
	{
		public List<CAMShapeTool> list_0;

		public List<CAMShapeTool> list_1;

		public RectangleF rectangleF_0;

		public bool bool_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			list_1.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}

		public void method_2(CAMShapeTool camshapeTool_0, ParallelLoopState parallelLoopState_0)
		{
			if (rectangleF_0.IntersectsWith(camshapeTool_0.CurrentLocation))
			{
				bool_0 = false;
				parallelLoopState_0.Stop();
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1811
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_2(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1812
	{
		public Class1811 class1811_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1813
	{
		public Class1812 class1812_0;

		public Class1811 class1811_0;

		public CAMShapeTool shape;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return !string.Equals(idrawObject_0.Id, shape.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1814
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<CAMShapeTool> list_0)
		{
			return list_0.First().Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Rotation == camshapeTool_0.Rotation;
		}
	}

	[CompilerGenerated]
	private sealed class Class1815
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<CAMShapeTool> list_0)
		{
			return list_0.First().Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Rotation == camshapeTool_0.Rotation;
		}
	}

	[CompilerGenerated]
	private sealed class Class1816
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<CAMShapeTool> list_0)
		{
			return list_0.First().Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1817
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<CAMShapeTool> list_0)
		{
			return list_0.First().Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1818
	{
		public double double_0;

		public List<CAMShapeTool> shapes;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.BoundingArea > shapes[0].BoundingArea;
		}

		public bool method_1(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.Id == shapes[0].Id;
		}

		public void method_2(CAMShapeTool camshapeTool_0)
		{
			double_0 += camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BoundingArea;
		}
	}

	[CompilerGenerated]
	private sealed class Class1819
	{
		public Class1818 class1818_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1820
	{
		public Class1818 class1818_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1821
	{
		public Class1820 class1820_0;

		public Class1818 class1818_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Rotation == camshapeTool_0.Rotation;
		}
	}

	[CompilerGenerated]
	private sealed class Class1822
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1823
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1824
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1825
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1826
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1827
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1828
	{
		public double double_0;

		public List<CAMShapeTool> shapes;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.BoundingArea > shapes[0].BoundingArea;
		}

		public bool method_1(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.Id == shapes[0].Id;
		}

		public void method_2(CAMShapeTool camshapeTool_0)
		{
			double_0 += camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BoundingArea;
		}
	}

	[CompilerGenerated]
	private sealed class Class1829
	{
		public Class1828 class1828_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1830
	{
		public Class1828 class1828_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1831
	{
		public Class1830 class1830_0;

		public Class1828 class1828_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Rotation == camshapeTool_0.Rotation;
		}
	}

	[CompilerGenerated]
	private sealed class Class1832
	{
		public CAMShapeTool camshapeTool_0;

		public CAMShapeTool camshapeTool_1;

		public bool method_0(CAMShapeTool camshapeTool_2)
		{
			return camshapeTool_2.Rotation == camshapeTool_1.Rotation;
		}

		public bool method_1(CAMShapeTool camshapeTool_2)
		{
			return camshapeTool_2.Rotation == camshapeTool_0.Rotation;
		}
	}

	[CompilerGenerated]
	private sealed class Class1833
	{
		public List<CAMShapeTool> list_0;

		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			smethod_7(ref camshapeTool_0, unitPoint_0);
		}
	}

	private int int_0;

	private int int_1;

	private NestingTaskContext nestingTaskContext_0;

	private int int_2 = 4;

	private RectangleF rectangleF_0;

	private UnitPoint unitPoint_0;

	private double double_0;

	private double double_1;

	private double double_2;

	private double double_3;

	private double double_4;

	private double double_5;

	private double double_6 = 1.0;

	private double double_7 = 2.0;

	private double double_8 = 10.0;

	private double double_9 = 10.0;

	private double double_10;

	private double double_11;

	private double double_12;

	private double double_13;

	private int int_3 = 1;

	private int int_4 = 1;

	private readonly List<NestingShapeGroup> list_0 = new List<NestingShapeGroup>();

	private int int_5;

	private List<NestingShapeGroup> list_1 = new List<NestingShapeGroup>();

	private List<List<CAMShapeTool>> list_2 = new List<List<CAMShapeTool>>();

	private List<List<CAMShapeTool>> list_3 = new List<List<CAMShapeTool>>();

	private List<CAMShapeTool> list_4 = new List<CAMShapeTool>();

	private readonly List<List<CAMShapeTool>> list_5 = new List<List<CAMShapeTool>>();

	private readonly List<List<CAMShapeTool>> list_6 = new List<List<CAMShapeTool>>();

	private readonly List<Class1763> list_7 = new List<Class1763>();

	private readonly List<Class1763> list_8 = new List<Class1763>();

	private readonly Dictionary<string, List<List<UnitPoint>>> dictionary_0 = new Dictionary<string, List<List<UnitPoint>>>();

	private readonly List<CAMShapeTool> list_9 = new List<CAMShapeTool>();

	[CompilerGenerated]
	private RectangleF rectangleF_1;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_0;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_1;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_2;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_3;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_4;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_1;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_5;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_2;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_3;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_4;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_5;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_6;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_7;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_8;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_9;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_10;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_11;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_12;

	[CompilerGenerated]
	private static Predicate<NestingShapeGroup> predicate_0;

	[CompilerGenerated]
	private static Predicate<NestingShapeGroup> predicate_1;

	[CompilerGenerated]
	private static Predicate<NestingShapeGroup> predicate_2;

	[CompilerGenerated]
	private static Predicate<NestingShapeGroup> predicate_3;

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
	private static Func<CAMShapeTool, bool> func_18;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_19;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_20;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_21;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_22;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_23;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_24;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_25;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_26;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_27;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_28;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_6;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_29;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_30;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_7;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_8;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_9;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_31;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_32;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_33;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_34;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_35;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_36;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_37;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_38;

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

	public RectangleF CanvasRectangle
	{
		[CompilerGenerated]
		get
		{
			return rectangleF_1;
		}
		[CompilerGenerated]
		set
		{
			rectangleF_1 = value;
		}
	}

	public RectangleF SheetRectangle
	{
		get
		{
			return rectangleF_0;
		}
		set
		{
			rectangleF_0 = value;
		}
	}

	private void method_0(int int_6, string string_0 = null, string string_1 = null)
	{
		int_1 += int_6;
		nestingTaskContext_0.ReportProgress((double)int_1 / (double)int_0 * 100.0, string_0, string_1);
	}

	private void method_1(WPFCamCanvas wpfcamCanvas_0)
	{
		if (nestingTaskContext_0.CancellationToken.IsCancellationRequested)
		{
			wpfcamCanvas_0.IsCancelNesting = true;
			nestingTaskContext_0.CancellationToken.ThrowIfCancellationRequested();
		}
	}

	private void method_2(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.IsSelected = false;
		wpfcamCanvas_0.DataModel.AddObject(camshapeTool_0);
		method_0(wpfcamCanvas_0.CurrentSheetReplicateCount);
	}

	private void method_3(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10)
	{
		list_10.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.IsSelected = false;
		});
		list_10.ForEach(wpfcamCanvas_0.DataModel.AddObject);
		method_0(list_10.Count * wpfcamCanvas_0.CurrentSheetReplicateCount);
	}

	public List<CAMShapeTool> GetNestedShapes(List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext)
	{
		WPFCamCanvas wPFCamCanvas = canvas as WPFCamCanvas;
		bool isAddPart = wPFCamCanvas.IsAddPart;
		List<string> multiSheetFileNames = wPFCamCanvas.MultiSheetFileNames;
		int int_ = 0;
		nestingTaskContext_0 = nestingTaskContext;
		int_0 = lstCloseShapes.Count;
		if (isAddPart)
		{
			if (wPFCamCanvas.SelectedPanel != null)
			{
				int_ = multiSheetFileNames.IndexOf(wPFCamCanvas.SelectedPanel.Name);
			}
			return method_5(lstCloseShapes, canvas, multiSheetFileNames, int_, bool_0: true);
		}
		return method_4(lstCloseShapes, canvas, multiSheetFileNames, int_, bool_0: false);
	}

	private List<CAMShapeTool> method_4(List<CAMShapeTool> list_10, ICanvas icanvas_0, List<string> list_11, int int_6, bool bool_0)
	{
		WPFCamCanvas camCanvas = icanvas_0 as WPFCamCanvas;
		if (camCanvas == null)
		{
			return new List<CAMShapeTool>();
		}
		double_3 = camCanvas.ConfigurationSettings.SheetTopMargin;
		double_2 = camCanvas.ConfigurationSettings.SheetLeftMargin;
		double_4 = camCanvas.ConfigurationSettings.SheetBottomMargin;
		double_5 = camCanvas.ConfigurationSettings.SheetRightMargin;
		unitPoint_0 = new UnitPoint(double_2, double_4);
		double_0 = camCanvas.ConfigurationSettings.SheetHeight - double_3 - double_4;
		double_1 = camCanvas.ConfigurationSettings.SheetWidth - double_2 - double_5;
		double_6 = camCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0;
		double_7 = camCanvas.ConfigurationSettings.CuttingOffset / 2.0;
		int_2 = camCanvas.ConfigurationSettings.NoOfRotations;
		double_10 = camCanvas.ConfigurationSettings.FirstRotation;
		double_11 = camCanvas.ConfigurationSettings.SecondRotation;
		double_12 = camCanvas.ConfigurationSettings.ThirdRotation;
		double_13 = camCanvas.ConfigurationSettings.FourthRotation;
		double_8 = camCanvas.ConfigurationSettings.HorizontalScanDistance;
		double_9 = camCanvas.ConfigurationSettings.VerticalScanDistance;
		rectangleF_0 = new RectangleF(0.0, 0.0, double_1, double_0);
		int_3 = ((camCanvas.ConfigurationSettings.ShapesDisplayCount == 0) ? 1 : camCanvas.ConfigurationSettings.ShapesDisplayCount);
		IDrawObject.BoundingRectCount = 0;
		CanvasRectangle = camCanvas.CanvasRect;
		List<CAMShapeTool> list = method_26(list_10);
		foreach (CAMShapeTool item in list)
		{
			if ((!(item.BoundingBox.Width > SheetRectangle.Height) || !(item.BoundingBox.Height > SheetRectangle.Height)) && (!(item.BoundingBox.Width > SheetRectangle.Width) || !(item.BoundingBox.Height > SheetRectangle.Width)) && (!(item.BoundingBox.Width > SheetRectangle.Height) || !(item.BoundingBox.Width > SheetRectangle.Width)) && (!(item.BoundingBox.Height > SheetRectangle.Height) || item.BoundingBox.Height <= SheetRectangle.Width))
			{
				continue;
			}
			if (!camCanvas.CheckAccess())
			{
				camCanvas.Dispatcher.Invoke(DispatcherPriority.Send, (Action)(() =>
				{
					Common.ShowMessage(camCanvas.Parent as Window, CommonFunction.GetUIMessage("SHAPE_OUT_OF_SHEET"), CommonFunction.GetUIMessage("OUT_OF_SHEET"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}));
			}
			else
			{
				Common.ShowMessage(camCanvas.Parent as Window, CommonFunction.GetUIMessage("SHAPE_OUT_OF_SHEET"), CommonFunction.GetUIMessage("OUT_OF_SHEET"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			return new List<CAMShapeTool>();
		}
		return method_29(camCanvas, list_10);
	}

	private List<CAMShapeTool> method_5(List<CAMShapeTool> list_10, ICanvas icanvas_0, List<string> list_11, int int_6, bool bool_0)
	{
		WPFCamCanvas camCanvas = icanvas_0 as WPFCamCanvas;
		if (camCanvas == null)
		{
			return new List<CAMShapeTool>();
		}
		double_3 = camCanvas.ConfigurationSettings.SheetTopMargin;
		double_2 = camCanvas.ConfigurationSettings.SheetLeftMargin;
		double_4 = camCanvas.ConfigurationSettings.SheetBottomMargin;
		double_5 = camCanvas.ConfigurationSettings.SheetRightMargin;
		unitPoint_0 = new UnitPoint(double_2, double_4);
		double_0 = camCanvas.ConfigurationSettings.SheetHeight - double_3 - double_4;
		double_1 = camCanvas.ConfigurationSettings.SheetWidth - double_2 - double_5;
		double_6 = camCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0;
		double_7 = camCanvas.ConfigurationSettings.CuttingOffset / 2.0;
		int_2 = camCanvas.ConfigurationSettings.NoOfRotations;
		double_10 = camCanvas.ConfigurationSettings.FirstRotation;
		double_11 = camCanvas.ConfigurationSettings.SecondRotation;
		double_12 = camCanvas.ConfigurationSettings.ThirdRotation;
		double_13 = camCanvas.ConfigurationSettings.FourthRotation;
		double_8 = camCanvas.ConfigurationSettings.HorizontalScanDistance;
		double_9 = camCanvas.ConfigurationSettings.VerticalScanDistance;
		rectangleF_0 = new RectangleF(0.0, 0.0, double_1, double_0);
		int_3 = ((camCanvas.ConfigurationSettings.ShapesDisplayCount == 0) ? 1 : camCanvas.ConfigurationSettings.ShapesDisplayCount);
		IDrawObject.BoundingRectCount = 0;
		CanvasRectangle = camCanvas.CanvasRect;
		List<CAMShapeTool> list = method_26(list_10);
		foreach (CAMShapeTool item in list)
		{
			if ((!(item.BoundingBox.Width > SheetRectangle.Height) || !(item.BoundingBox.Height > SheetRectangle.Height)) && (!(item.BoundingBox.Width > SheetRectangle.Width) || !(item.BoundingBox.Height > SheetRectangle.Width)) && (!(item.BoundingBox.Width > SheetRectangle.Height) || !(item.BoundingBox.Width > SheetRectangle.Width)) && (!(item.BoundingBox.Height > SheetRectangle.Height) || item.BoundingBox.Height <= SheetRectangle.Width))
			{
				continue;
			}
			if (!camCanvas.CheckAccess())
			{
				camCanvas.Dispatcher.Invoke(DispatcherPriority.Send, (Action)(() =>
				{
					Common.ShowMessage(camCanvas.Parent as Window, CommonFunction.GetUIMessage("SHAPE_OUT_OF_SHEET"), CommonFunction.GetUIMessage("OUT_OF_SHEET"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}));
			}
			else
			{
				Common.ShowMessage(camCanvas.Parent as Window, CommonFunction.GetUIMessage("SHAPE_OUT_OF_SHEET"), CommonFunction.GetUIMessage("OUT_OF_SHEET"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			string text = list_11[int_6];
			List<CAMShapeTool> list2 = new List<CAMShapeTool>();
			int num = 1;
			SheetHelper.LoadSheet(text, out var sheetInfo_);
			list2.AddRange(sheetInfo_.GetAllCamShapes());
			num = sheetInfo_.ReplicationCount;
			camCanvas.CurrentSheetName = text;
			camCanvas.CurrentSheetReplicateCount = num;
			camCanvas.DataModel.DeleteAllObject();
			foreach (CAMShapeTool item2 in list2)
			{
				method_2(camCanvas, item2);
			}
			camCanvas.DoInvalidate();
			return new List<CAMShapeTool>();
		}
		return method_6(camCanvas, list_10, list_11, int_6);
	}

	private List<CAMShapeTool> method_6(ICanvas icanvas_0, IEnumerable<CAMShapeTool> ienumerable_0, List<string> list_10, int int_6)
	{
		list_0.Clear();
		double num = double_6 * 2.0;
		WPFCamCanvas wpfcamCanvas_ = icanvas_0 as WPFCamCanvas;
		if (wpfcamCanvas_ == null)
		{
			return new List<CAMShapeTool>();
		}
		SizeF sizeF_ = default;
		list_0.Clear();
		list_4.Clear();
		int_4 = int_6 + 1;
		bool flag = true;
		List<CAMShapeTool> list_11 = method_25(ienumerable_0);
		foreach (CAMShapeTool item in list_11)
		{
			CAMShapeTool camshapeTool_ = new ShapeHelperExtended().OffsetCamShape(item.Clone() as CAMShapeTool, num, out var _);
			List<CAMShapeTool> list = method_18(camshapeTool_);
			list.ForEach((CAMShapeTool camshapeTool_2) =>
			{
				smethod_7(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
			});
			list_2.Add(list);
			List<CAMShapeTool> list2 = method_18(item);
			list2.ForEach((CAMShapeTool camshapeTool_2) =>
			{
				smethod_7(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
			});
			list_3.Add(list2);
		}
		while (ienumerable_0.Count() > 0)
		{
			if (int_4 <= list_10.Count)
			{
				string text = list_10[int_4 - 1];
				int num2 = 1;
				SheetHelper.LoadSheet(text, out var sheetInfo_);
				list_4.AddRange(sheetInfo_.GetAllCamShapes());
				num2 = sheetInfo_.ReplicationCount;
				wpfcamCanvas_.CurrentSheetName = text;
				wpfcamCanvas_.CurrentSheetReplicateCount = num2;
				wpfcamCanvas_.DataModel.DeleteAllObject();
				UnitPoint unitPoint = new UnitPoint(0.0 - double_2, 0.0 - double_3);
				foreach (CAMShapeTool item2 in list_4)
				{
					item2.MoveShape(unitPoint);
					item2.UpdateMeasurementsAndLocation();
					wpfcamCanvas_.DataModel.AddObject(item2);
				}
				wpfcamCanvas_.DoInvalidate();
			}
			else
			{
				wpfcamCanvas_.CurrentSheetReplicateCount = 1;
			}
			list_7.Clear();
			while (list_11.Count > 0)
			{
				List<NestingShapeGroup> list3 = new List<NestingShapeGroup>();
				if (flag)
				{
					List<CAMShapeTool> list4 = new List<CAMShapeTool>();
					list4.Add(list_11[0]);
					NestingShapeGroup nestingShapeGroup = new NestingShapeGroup(list4, num);
					smethod_3(ienumerable_0, nestingShapeGroup);
					if (nestingShapeGroup.PossibleQuantity > 1)
					{
						List<CAMShapeTool> list5 = method_7(nestingShapeGroup.Shapes[0]);
						if (list5 != null && list5.Count > 1)
						{
							List<CAMShapeTool> list6 = method_8(wpfcamCanvas_, list5[0], list5[1], double_6);
							if (list6.Count == 2)
							{
								bool flag2 = true;
								RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list6);
								if (!rectangleF_0.ContainsIn4Precision(boundingRectangle))
								{
									RectangleF rectangleF = new RectangleF(boundingRectangle.Left, boundingRectangle.Top, boundingRectangle.Height, boundingRectangle.Width);
									if (!rectangleF_0.ContainsIn4Precision(rectangleF))
									{
										flag2 = false;
									}
								}
								if (flag2)
								{
									nestingShapeGroup = new NestingShapeGroup(list6, num);
								}
							}
						}
					}
					nestingShapeGroup.Shapes.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						if (cAMShapeTool.Rotation == 0)
						{
							cAMShapeTool.Rotation = 1;
						}
					});
					list_0.Add(nestingShapeGroup);
					list3.Add(nestingShapeGroup);
				}
				else
				{
					list3.AddRange(list_0);
				}
				for (int num3 = 0; num3 < list3.Count; num3++)
				{
					method_1(wpfcamCanvas_);
					list_5.Clear();
					list_6.Clear();
					list_8.Clear();
					bool flag3 = true;
					NestingShapeGroup nestingShapeGroup_ = list3[num3];
					list_1.Add(nestingShapeGroup_);
					smethod_3(ienumerable_0, nestingShapeGroup_);
					if (nestingShapeGroup_.PossibleQuantity == 0 || nestingShapeGroup_.BoundingRect.Width > SheetRectangle.Width || nestingShapeGroup_.BoundingRect.Width > SheetRectangle.Width)
					{
						continue;
					}
					List<CAMShapeTool> shapes = new List<CAMShapeTool>();
					nestingShapeGroup_.Shapes.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						shapes.Add(cAMShapeTool.Clone() as CAMShapeTool);
					});
					if (wpfcamCanvas_.DataModel.DrawingObjects.Count == 0)
					{
						int int_7 = nestingShapeGroup_.PossibleQuantity;
						shapes = smethod_0(shapes, int_7, rectangleF_0, wpfcamCanvas_, out sizeF_);
						if (shapes.Count == 0)
						{
							list_11 = method_25(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup2) =>
							{
								list_11.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == nestingShapeGroup2.Shapes[0].Id);
							});
							continue;
						}
						method_10(sizeF_.Height, sizeF_.Width, shapes, wpfcamCanvas_, ref int_7);
						flag3 = false;
						method_12(int_7, nestingShapeGroup_, ref ienumerable_0);
						wpfcamCanvas_.DoInvalidate();
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_7;
						if (nestingShapeGroup_.PossibleQuantity <= 0)
						{
							list_11 = method_25(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup2) =>
							{
								list_11.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == nestingShapeGroup2.Shapes[0].Id);
							});
						}
					}
					if (nestingShapeGroup_.PossibleQuantity > 0 && flag3)
					{
						int int_7 = nestingShapeGroup_.PossibleQuantity;
						method_32(ref nestingShapeGroup_, wpfcamCanvas_, ref int_7);
						wpfcamCanvas_.DoInvalidate();
						method_12(int_7, nestingShapeGroup_, ref ienumerable_0);
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_7;
					}
					if (nestingShapeGroup_.PossibleQuantity > 0 && flag3)
					{
						RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(wpfcamCanvas_.DataModel.DrawingObjects);
						RectangleF rectangleF_ = new RectangleF(boundingRectangle2.Right + num, rectangleF_0.Top, rectangleF_0.Width - boundingRectangle2.Width, rectangleF_0.Height);
						int int_7 = nestingShapeGroup_.PossibleQuantity;
						shapes = smethod_0(shapes, int_7, rectangleF_, wpfcamCanvas_, out sizeF_);
						if (!method_11(ref wpfcamCanvas_, ref shapes, ref int_7, rectangleF_, sizeF_))
						{
							list_11 = method_25(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup2) =>
							{
								list_11.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == nestingShapeGroup2.Shapes[0].Id);
							});
						}
						method_12(int_7, nestingShapeGroup_, ref ienumerable_0);
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_7;
						wpfcamCanvas_.DoInvalidate();
					}
					method_33(wpfcamCanvas_, ref ienumerable_0, num);
					wpfcamCanvas_.DoInvalidate();
					list_11 = method_25(ienumerable_0);
					list_1.ForEach((NestingShapeGroup nestingShapeGroup2) =>
					{
						list_11.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == nestingShapeGroup2.Shapes[0].Id);
					});
					List<CAMShapeTool> list7 = ienumerable_0.ToList();
					method_42(wpfcamCanvas_, list7, sizeF_.Height, sizeF_.Width);
					ienumerable_0 = list7;
					list_11 = method_25(ienumerable_0);
					list_1.ForEach((NestingShapeGroup nestingShapeGroup2) =>
					{
						list_11.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == nestingShapeGroup2.Shapes[0].Id);
					});
					if (list_8.Count > 0)
					{
						list_7.AddRange(list_8);
					}
				}
			}
			if (wpfcamCanvas_.DataModel.DrawingObjects.Count > 0)
			{
				method_17(wpfcamCanvas_);
				wpfcamCanvas_.CurrentSheetReplicateCount = method_15(wpfcamCanvas_, ref ienumerable_0);
				wpfcamCanvas_.DataModel.DeselectedAllShapes();
				if (list_10.Count > int_4 - 1)
				{
					method_24(list_10[int_4 - 1], wpfcamCanvas_);
					wpfcamCanvas_.CurrentSheetName = list_10[int_4 - 1];
				}
				else
				{
					wpfcamCanvas_.CurrentSheetName = method_23(wpfcamCanvas_);
				}
				int_4++;
				if (list_0.Count <= 0 || ienumerable_0.Count() == 0)
				{
					break;
				}
				wpfcamCanvas_.DataModel.DeleteAllObject();
				list_1.Clear();
				list_4.Clear();
				flag = false;
				list_11 = method_25(ienumerable_0);
			}
		}
		return new List<CAMShapeTool>();
	}

	private List<CAMShapeTool> method_7(CAMShapeTool camshapeTool_0)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<CAMShapeTool> list_ = method_37(camshapeTool_0);
		smethod_12(ref list_, SheetRectangle);
		if (list_.Count == 0)
		{
			return null;
		}
		list_.ForEach((CAMShapeTool camshapeTool_1) =>
		{
			smethod_7(ref camshapeTool_1, new UnitPoint(0.0 - camshapeTool_1.CurrentLocation.Left, 0.0 - camshapeTool_1.CurrentLocation.Top));
		});
		int int_0 = smethod_14(list_);
		CAMShapeTool item = list_.Find((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Rotation == int_0);
		list.Add(item);
		int int_1 = int_0 + 2;
		if (int_1 > 4)
		{
			int_1 %= 4;
		}
		CAMShapeTool cAMShapeTool = list_.Find((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Rotation == int_1);
		if (cAMShapeTool == null)
		{
			return list;
		}
		list.Add(cAMShapeTool);
		return list;
	}

	private List<CAMShapeTool> method_8(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, double double_14)
	{
		UnitPoint distanceOffset = new UnitPoint(0.0, 0.0);
		double num = ((wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 1.0 : 0.03937);
		CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		CAMShapeTool cAMShapeTool2 = camshapeTool_1.Clone() as CAMShapeTool;
		CAMShapeTool cAMShapeTool3 = ShapeHelperExtended.OffsetCamShape_Test(cAMShapeTool, double_14, out var _);
		CloseShapeTool closedShapeOuterLayer = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer;
		CloseShapeTool closeShapeTool_ = ShapeHelperExtended.CloseShape_OffsetTestAlgo(double_14, bool_0: false, cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool, bool_1: false) as CloseShapeTool;
		UnitPoint offSet = new UnitPoint(0.0 - closeShapeTool_.CurrentLocation.Left, 0.0 - closeShapeTool_.CurrentLocation.Height);
		closeShapeTool_.Move(offSet);
		closeShapeTool_.DistanceOffset = distanceOffset;
		closeShapeTool_.UpdateMeasurements();
		ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			closeShapeTool_.MoveShape(new UnitPoint(0.0, num));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		}
		closeShapeTool_.MoveShape(new UnitPoint(0.0, 0.0 - num));
		CloseShapeTool closeShapeTool = closeShapeTool_.Clone() as CloseShapeTool;
		closeShapeTool.Move(closeShapeTool_.DistanceOffset);
		closeShapeTool.DistanceOffset = distanceOffset;
		closeShapeTool.UpdateMeasurements();
		RectangleF rectangleF = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool.CurrentLocation);
		CloseShapeTool closeShapeTool2 = closeShapeTool;
		closeShapeTool_.MoveShape(new UnitPoint(cAMShapeTool3.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Height + (cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top)));
		manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			closeShapeTool_.MoveShape(new UnitPoint(0.0, 0.0 - num));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
		}
		closeShapeTool_.MoveShape(new UnitPoint(0.0, num));
		CloseShapeTool closeShapeTool3 = closeShapeTool_.Clone() as CloseShapeTool;
		closeShapeTool3.Move(closeShapeTool_.DistanceOffset);
		closeShapeTool3.DistanceOffset = distanceOffset;
		closeShapeTool3.UpdateMeasurements();
		RectangleF rectangleF2 = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool3.CurrentLocation);
		if (rectangleF2.Area() < rectangleF.Area())
		{
			closeShapeTool2 = closeShapeTool3;
			rectangleF = rectangleF2;
		}
		closeShapeTool_.UpdateMeasurements();
		UnitPoint unitPoint_ = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - closeShapeTool_.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
		smethod_8(ref closeShapeTool_, unitPoint_);
		while (closeShapeTool_.CurrentLocation.Left < cAMShapeTool.CurrentLocation.Right)
		{
			if (method_22(closedShapeOuterLayer, closeShapeTool_, 0))
			{
				rectangleF2 = RectangleF.Union(closedShapeOuterLayer.CurrentLocation, closeShapeTool_.CurrentLocation);
				if (rectangleF2.Area() < rectangleF.Area())
				{
					smethod_8(ref closeShapeTool_, closeShapeTool_.DistanceOffset);
					closeShapeTool2 = closeShapeTool_.Clone() as CloseShapeTool;
					rectangleF = rectangleF2;
				}
			}
			offSet = new UnitPoint(1.0, cAMShapeTool3.CurrentLocation.Top - closeShapeTool_.CurrentLocation.Top);
			closeShapeTool_.MoveShape(offSet);
		}
		RectangleF rectangleF3 = RectangleF.Union(cAMShapeTool3.CurrentLocation, closeShapeTool2.CurrentLocation);
		UnitPoint offSet2 = new UnitPoint(0.0 - rectangleF3.Left, 0.0 - rectangleF3.Top);
		cAMShapeTool3.Move(offSet2);
		cAMShapeTool3.DistanceOffset = distanceOffset;
		cAMShapeTool3.UpdateMeasurements();
		closeShapeTool2.Move(offSet2);
		closeShapeTool2.DistanceOffset = distanceOffset;
		closeShapeTool2.UpdateMeasurements();
		UnitPoint offSet3 = cAMShapeTool3.BoundingBoxCenter - cAMShapeTool.BoundingBoxCenter;
		cAMShapeTool.Move(offSet3);
		cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
		cAMShapeTool.UpdateMeasurements();
		cAMShapeTool2.UpdateMeasurements();
		UnitPoint unitPoint = new UnitPoint(closeShapeTool2.CurrentLocation.Left + closeShapeTool2.CurrentLocation.Width / 2.0, closeShapeTool2.CurrentLocation.Top + closeShapeTool2.CurrentLocation.Height / 2.0);
		offSet3 = unitPoint - cAMShapeTool2.BoundingBoxCenter;
		cAMShapeTool2.Move(offSet3);
		cAMShapeTool2.DistanceOffset = new UnitPoint(0.0, 0.0);
		cAMShapeTool2.UpdateMeasurements();
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		list.Add(cAMShapeTool);
		list.Add(cAMShapeTool2);
		List<CAMShapeTool> source = list;
		source = source.OrderBy((CAMShapeTool cAMShapeTool4) => cAMShapeTool4.CurrentLocation.Location.Y).ToList();
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(source);
		RectangleF currentLocation = source[0].CurrentLocation;
		double num2 = boundingRectangleLight.Width * boundingRectangleLight.Height;
		double num3 = currentLocation.Width * 2.0 * currentLocation.Height;
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		list2.Add(source[0]);
		SizeF sizeF = smethod_2(list2, wpfcamCanvas_0);
		num3 = ((!(sizeF.Width < sizeF.Height)) ? (currentLocation.Width * (currentLocation.Height + (sizeF.Height - double_14 * 2.0))) : ((currentLocation.Width + (sizeF.Width - double_14 * 2.0)) * currentLocation.Height));
		if (!(num3.RoundToSmallPrecision() > num2.RoundToSmallPrecision()))
		{
			List<CAMShapeTool> list3 = new List<CAMShapeTool>();
			list3.Add(source[0]);
			return list3;
		}
		return source;
	}

	private NestingShapeGroup method_9(List<CAMShapeTool> list_10, double double_14, IEnumerable<CAMShapeTool> ienumerable_0)
	{
		CAMShapeTool cAMShapeTool = new CAMShapeTool();
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<CAMShapeTool> list2 = ienumerable_0.ToList();
		CAMShapeTool camshapeTool_ = list_10[0].Clone() as CAMShapeTool;
		smethod_7(ref camshapeTool_, new UnitPoint(0.0 - camshapeTool_.CurrentLocation.Left, 0.0 - camshapeTool_.CurrentLocation.Top));
		List<CAMShapeTool> list_11 = new List<CAMShapeTool> { camshapeTool_ };
		cAMShapeTool = camshapeTool_;
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		CAMShapeTool item = method_37(camshapeTool_).First();
		list3.Add(item);
		int int_0;
		for (int_0 = 0; int_0 < list3.Count; int_0++)
		{
			list_10.RemoveAll((CAMShapeTool cAMShapeTool6) => cAMShapeTool6.Id == list_11[int_0].Id);
			CAMShapeTool cAMShapeTool2 = list3[int_0];
			List<CAMShapeTool> list4 = new List<CAMShapeTool>();
			List<CAMShapeTool> list5 = new List<CAMShapeTool>();
			if (list_10.Count == 0)
			{
				break;
			}
			RectangleF rectangleF_0 = list_10.OrderBy((CAMShapeTool cAMShapeTool6) => cAMShapeTool6.BoundingBox.Width * cAMShapeTool6.BoundingBox.Height).First().BoundingBox;
			List<CloseShapeTool> list6 = cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool) => closeShapeTool.BoundingBox.Width * closeShapeTool.BoundingBox.Height >= rectangleF_0.Width * rectangleF_0.Height).ToList();
			for (int num = 0; num < list6.Count; num++)
			{
				CloseShapeTool closeShapeTool_ = list6[num];
				for (int num2 = 0; num2 < list_10.Count; num2++)
				{
					CAMShapeTool camshapeTool_2 = list_10[num2].Clone() as CAMShapeTool;
					if (Enumerable.Count(list2, (CAMShapeTool cAMShapeTool6) => cAMShapeTool6.Id == camshapeTool_2.Id) == 0)
					{
						continue;
					}
					CAMShapeTool cAMShapeTool3 = method_36(camshapeTool_2).First();
					if (cAMShapeTool3.BoundingArea > closeShapeTool_.BoundingArea)
					{
						continue;
					}
					smethod_7(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
					List<CAMShapeTool> list_12 = method_36(cAMShapeTool3);
					list_12.ForEach((CAMShapeTool camshapeTool_6) =>
					{
						smethod_7(ref camshapeTool_6, new UnitPoint(0.0 - camshapeTool_6.CurrentLocation.Left, 0.0 - camshapeTool_6.CurrentLocation.Top));
					});
					smethod_12(ref list_12, SheetRectangle);
					CAMShapeTool camshapeTool_3 = new CAMShapeTool();
					CAMShapeTool[] array = new CAMShapeTool[list_12.Count];
					bool flag = true;
					while (flag)
					{
						List<CAMShapeTool> list7 = new List<CAMShapeTool>();
						for (int num3 = 0; num3 < list_12.Count; num3++)
						{
							CAMShapeTool camshapeTool_4 = list_12[num3].Clone() as CAMShapeTool;
							camshapeTool_4.UpdateMeasurementsAndLocation();
							if (camshapeTool_3.Data == null)
							{
								smethod_6(ref camshapeTool_4, ref closeShapeTool_);
							}
							else if (array[num3] != null)
							{
								smethod_5(ref camshapeTool_4, ref array[num3]);
							}
							else
							{
								smethod_5(ref camshapeTool_4, ref camshapeTool_3);
							}
							smethod_7(ref camshapeTool_4, camshapeTool_4.DistanceOffset);
							if (!FitInsideShapeHoleQuicklyExtendedForExcluded(camshapeTool_4, closeShapeTool_, list4, int_0, num))
							{
								array[num3] = camshapeTool_4;
								continue;
							}
							camshapeTool_4.ShapeIndex = int_0;
							camshapeTool_4.HoleIndex = num;
							smethod_7(ref camshapeTool_4, camshapeTool_4.DistanceOffset);
							list7.Add(camshapeTool_4);
							array[num3] = camshapeTool_4;
						}
						if (list7.Count == 0)
						{
							flag = false;
							continue;
						}
						CAMShapeTool cAMShapeTool4 = list7.OrderBy((CAMShapeTool cAMShapeTool6) => cAMShapeTool6.CenterOfGravityPoint.XWhole).First();
						camshapeTool_3 = cAMShapeTool4;
						list4.Add(cAMShapeTool4);
						CAMShapeTool camshapeTool_5 = camshapeTool_2.Clone() as CAMShapeTool;
						if (camshapeTool_5.Rotation != cAMShapeTool4.Rotation)
						{
							camshapeTool_5.RotateShape(cAMShapeTool4.RotationAngle, camshapeTool_5.CenterOfGravityPoint);
							camshapeTool_5.Rotation = cAMShapeTool4.Rotation;
							camshapeTool_5.UpdateMeasurements();
						}
						UnitPoint unitPoint_ = cAMShapeTool4.BoundingBoxCenter - camshapeTool_5.BoundingBoxCenter;
						smethod_7(ref camshapeTool_5, unitPoint_);
						list5.Add(camshapeTool_5);
						list_11.Add(camshapeTool_5);
						list3.Add(cAMShapeTool4);
						list6.AddRange(camshapeTool_5.CAMShapeParam.ClosedShapeInnerObjects.ToList());
						list.Clear();
						list.AddRange(list_11);
						CAMShapeTool cAMShapeTool5 = list2.FirstOrDefault((CAMShapeTool cAMShapeTool6) => cAMShapeTool6.Id == camshapeTool_5.Id);
						if (cAMShapeTool5 == null)
						{
							break;
						}
						list2.Remove(cAMShapeTool5);
						if (Enumerable.Count(list2, (CAMShapeTool cAMShapeTool6) => cAMShapeTool6.Id == camshapeTool_5.Id) == 0)
						{
							break;
						}
					}
				}
			}
		}
		if (list.Count == 0)
		{
			list.AddRange(list_11);
		}
		if (list.Count == 0)
		{
			list.Add(cAMShapeTool);
		}
		NestingShapeGroup nestingShapeGroup = new NestingShapeGroup(list, double_14);
		smethod_3(ienumerable_0, nestingShapeGroup);
		return nestingShapeGroup;
	}

	private static List<CAMShapeTool> smethod_0(List<CAMShapeTool> list_10, int int_6, RectangleF rectangleF_2, WPFCamCanvas wpfcamCanvas_0, out SizeF sizeF_0)
	{
		if (int_6 < list_10.Count)
		{
			list_10 = list_10.Take(int_6).ToList();
		}
		List<CAMShapeTool> list_11 = new List<CAMShapeTool>();
		sizeF_0 = default;
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_10);
		int num = 0;
		if (boundingRectangleLight.Height < rectangleF_2.Height && boundingRectangleLight.Width < rectangleF_2.Width)
		{
			list_10.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				list_11.Add(camshapeTool_0.Clone() as CAMShapeTool);
			});
			sizeF_0 = smethod_2(list_11, wpfcamCanvas_0);
			int num2 = (int)(rectangleF_2.Height / sizeF_0.Height);
			int num3 = (int)(rectangleF_2.Width / sizeF_0.Width);
			num = num2 * num3;
		}
		int int_7;
		for (int_7 = 1; int_7 < 4; int_7++)
		{
			List<CAMShapeTool> list_12 = new List<CAMShapeTool>();
			list_10.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				list_12.Add(camshapeTool_0.Clone() as CAMShapeTool);
			});
			smethod_13(list_12, int_7 * 90, wpfcamCanvas_0);
			list_12.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				camshapeTool_0.Rotation += int_7;
				if (camshapeTool_0.Rotation > 4)
				{
					camshapeTool_0.Rotation %= 4;
				}
			});
			boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_12);
			if (boundingRectangleLight.Height > rectangleF_2.Height || boundingRectangleLight.Width > rectangleF_2.Width)
			{
				continue;
			}
			smethod_9(list_12);
			SizeF sizeF = smethod_2(list_12, wpfcamCanvas_0);
			if (sizeF_0.IsZero)
			{
				list_11 = list_12;
				sizeF_0 = sizeF;
				continue;
			}
			int num2 = (int)(rectangleF_2.Height / sizeF.Height);
			if (num2 == 0)
			{
				continue;
			}
			int num4 = (int)(rectangleF_2.Width / sizeF.Width);
			int num5 = num2 * num4;
			if (num5 == num)
			{
				int num6 = Convert.ToInt32(rectangleF_2.Height / sizeF_0.Height);
				int num7 = Convert.ToInt32(rectangleF_2.Width / sizeF_0.Width);
				RectangleF rectangleF = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * (double)num4, sizeF.Height * (double)num2);
				RectangleF rectangleF2 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF_0.Width * (double)num7, sizeF_0.Height * (double)num6);
				if (rectangleF.Width < rectangleF2.Width)
				{
					list_11 = list_12;
					sizeF_0 = sizeF;
				}
			}
			else if (num5 > num)
			{
				num = num5;
				list_11 = list_12;
				sizeF_0 = sizeF;
			}
		}
		return (from camshapeTool_0 in list_11
			orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
			select camshapeTool_0).ToList();
	}

	private static List<CAMShapeTool> smethod_1(List<CAMShapeTool> list_10, int int_6, RectangleF rectangleF_2, WPFCamCanvas wpfcamCanvas_0, out SizeF sizeF_0)
	{
		List<CAMShapeTool> list_11 = new List<CAMShapeTool>();
		sizeF_0 = default;
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_10);
		double num = 0.0;
		if (boundingRectangleLight.Height < rectangleF_2.Height && boundingRectangleLight.Width < rectangleF_2.Width)
		{
			list_10.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				list_11.Add(camshapeTool_0.Clone() as CAMShapeTool);
			});
			sizeF_0 = smethod_2(list_11, wpfcamCanvas_0);
			int num2 = (int)(rectangleF_2.Height / sizeF_0.Height);
			if (num2 > 0)
			{
				int num3 = int_6 / num2;
				num = (double)num3 * sizeF_0.Width;
			}
		}
		int int_7;
		for (int_7 = 1; int_7 < 4; int_7++)
		{
			List<CAMShapeTool> list_12 = new List<CAMShapeTool>();
			list_10.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				list_12.Add(camshapeTool_0.Clone() as CAMShapeTool);
			});
			smethod_13(list_12, int_7 * 90, wpfcamCanvas_0);
			list_12.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				camshapeTool_0.Rotation += int_7;
				if (camshapeTool_0.Rotation > 4)
				{
					camshapeTool_0.Rotation %= 4;
				}
			});
			boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_12);
			if (boundingRectangleLight.Height > rectangleF_2.Height || boundingRectangleLight.Width > rectangleF_2.Width)
			{
				continue;
			}
			smethod_9(list_12);
			SizeF sizeF = smethod_2(list_12, wpfcamCanvas_0);
			int num2 = (int)(rectangleF_2.Height / sizeF.Height);
			if (num2 == 0)
			{
				continue;
			}
			if (num2 > int_6)
			{
				num2 = int_6;
			}
			if (num2 > 0)
			{
				int num3 = int_6 / num2;
				double num4 = (double)num3 * sizeF.Width;
				if (num == 0.0)
				{
					num = num4;
					list_11 = list_12;
					sizeF_0 = sizeF;
				}
				else if (num4 < num)
				{
					list_11 = list_12;
					sizeF_0 = sizeF;
				}
			}
		}
		return list_11;
	}

	private static SizeF smethod_2(IEnumerable<CAMShapeTool> ienumerable_0, ICanvas icanvas_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		double verticalScanDistance = configuration.VerticalScanDistance;
		double horizontalScanDistance = configuration.HorizontalScanDistance;
		WPFCamCanvas wPFCamCanvas = (WPFCamCanvas)icanvas_0;
		if (wPFCamCanvas == null)
		{
			return default;
		}
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(0.0, 0.0 - verticalScanDistance);
		UnitPoint unitPoint_1 = default;
		ref UnitPoint reference2 = ref unitPoint_1;
		reference2 = new UnitPoint(0.0 - horizontalScanDistance, 0.0);
		UnitPoint unitPoint_2 = default;
		ref UnitPoint reference3 = ref unitPoint_2;
		reference3 = new UnitPoint(horizontalScanDistance, 0.0);
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		List<CloseShapeTool> list3 = new List<CloseShapeTool>();
		List<CloseShapeTool> list4 = new List<CloseShapeTool>();
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		double num = wPFCamCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0 + 0.0001;
		foreach (CAMShapeTool item3 in ienumerable_0)
		{
			item3.UpdateMeasurementsAndLocation();
			CAMShapeTool cAMShapeTool = (CAMShapeTool)item3.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(num);
			closeShapeTool.UpdateMeasurementsAndLocation();
			item3.OffsettedPart = closeShapeTool;
			list5.Add(closeShapeTool);
			CloseShapeTool item = (CloseShapeTool)closeShapeTool.Clone();
			CloseShapeTool item2 = (CloseShapeTool)closeShapeTool.Clone();
			list.Add(item2);
			list2.Add(item);
			list3.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool);
			list4.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool);
		}
		RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list5);
		UnitPoint unitPoint_3 = default;
		ref UnitPoint reference4 = ref unitPoint_3;
		reference4 = new UnitPoint(0.0, boundingRectangleLightCached.Height);
		UnitPoint unitPoint_4 = default;
		ref UnitPoint reference5 = ref unitPoint_4;
		reference5 = new UnitPoint(boundingRectangleLightCached.Width, 0.0);
		list.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_3);
		});
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_4);
		});
		list3.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_3);
		});
		list4.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_4);
		});
		double num2 = boundingRectangleLightCached.Height;
		while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list))
		{
			num2 -= verticalScanDistance;
			list.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_0);
			});
			list3.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_0);
			});
		}
		num2 += verticalScanDistance;
		double num3 = num2;
		double num4 = num3;
		double num5 = boundingRectangleLightCached.Width;
		while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
		{
			num5 -= horizontalScanDistance;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_1);
			});
			list4.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_1);
			});
		}
		num5 += horizontalScanDistance;
		double num6 = num5;
		double num7 = num6;
		while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list, list4))
		{
			num5 += horizontalScanDistance;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_2);
			});
			list4.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_2);
			});
		}
		UnitPoint unitPoint_5 = default;
		ref UnitPoint reference6 = ref unitPoint_5;
		reference6 = new UnitPoint(0.0, num2);
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_5);
		});
		while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
		{
			num5 += horizontalScanDistance;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_2);
			});
		}
		ref UnitPoint reference7 = ref unitPoint_5;
		reference7 = new UnitPoint(0.0, num2 * 2.0);
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_5);
		});
		list5.AddRange(list);
		while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list5, list2))
		{
			num5 += horizontalScanDistance;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_2);
			});
		}
		num7 = num5;
		return new SizeF((float)num7, (float)num4);
	}

	private void method_10(double double_14, double double_15, IEnumerable<CAMShapeTool> ienumerable_0, WPFCamCanvas wpfcamCanvas_0, ref int int_6)
	{
		RectangleF rectangleF = default;
		List<CAMShapeTool> list = (from camshapeTool_0 in ienumerable_0
			orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
			select camshapeTool_0).ToList();
		double num = Math.Ceiling(SheetRectangle.Width / double_15);
		for (int num2 = 0; (double)num2 < num; num2++)
		{
			int num3 = 0;
			RectangleF rectangleF2 = default;
			Class1763 @class = new Class1763();
			while (true)
			{
				UnitPoint offSet = new UnitPoint(double_15 * (double)num2, double_14 * (double)num3);
				int count = list_4.Count;
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				Class1764 class2 = new Class1764();
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					CAMShapeTool cAMShapeTool = list[num4];
					if (!(cAMShapeTool.Clone() is CAMShapeTool cAMShapeTool2))
					{
						continue;
					}
					cAMShapeTool2.Move(offSet);
					if (!(SheetRectangle.Height < cAMShapeTool2.CurrentLocation.Bottom) && !(SheetRectangle.Right < cAMShapeTool2.CurrentLocation.Right))
					{
						method_2(wpfcamCanvas_0, cAMShapeTool2);
						method_27(cAMShapeTool2);
						int_6--;
						rectangleF2 = ((!(rectangleF2 == rectangleF)) ? RectangleF.Union(rectangleF2, cAMShapeTool2.CurrentLocation) : cAMShapeTool2.CurrentLocation);
						list2.Add(cAMShapeTool2);
						class2.method_1(cAMShapeTool2);
						if (int_6 <= 0)
						{
							method_28(list2, list.Count);
							@class.method_1(class2);
							list_8.Add(@class);
							return;
						}
					}
				}
				method_28(list2, list.Count);
				if (class2.List_0.Count > 0)
				{
					@class.method_1(class2);
				}
				if (count == list_4.Count)
				{
					break;
				}
				num3++;
			}
			if (@class.List_0.Count > 0)
			{
				list_8.Add(@class);
			}
		}
	}

	private bool method_11(ref WPFCamCanvas wpfcamCanvas_0, ref List<CAMShapeTool> list_10, ref int int_6, RectangleF rectangleF_2, SizeF sizeF_0)
	{
		if (list_10.Count == 0)
		{
			return false;
		}
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_10);
		UnitPoint offSet = new UnitPoint(rectangleF_2.Left - boundingRectangleLight.Left, rectangleF_2.Top - boundingRectangleLight.Top);
		foreach (CAMShapeTool item in list_10)
		{
			item.Move(offSet);
			item.DistanceOffset = new UnitPoint(0.0, 0.0);
			item.UpdateMeasurements();
		}
		RectangleF rectangleF = default;
		List<CAMShapeTool> list = (from camshapeTool_0 in list_10
			orderby camshapeTool_0.CenterOfGravityPoint.XWhole, camshapeTool_0.CenterOfGravityPoint.YWhole
			select camshapeTool_0).ToList();
		double width = sizeF_0.Width;
		double height = sizeF_0.Height;
		double num = Math.Ceiling(rectangleF_2.Width / width);
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		if (int_6 < currentSheetReplicateCount)
		{
			return false;
		}
		for (int num2 = 0; (double)num2 < num; num2++)
		{
			int num3 = 0;
			RectangleF rectangleF2 = default;
			Class1763 @class = new Class1763();
			while (true)
			{
				UnitPoint offSet2 = new UnitPoint(width * (double)num2, height * (double)num3);
				int count = list_4.Count;
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				Class1764 class2 = new Class1764();
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					CAMShapeTool cAMShapeTool = list[num4];
					if (!(cAMShapeTool.Clone() is CAMShapeTool cAMShapeTool2))
					{
						continue;
					}
					cAMShapeTool2.Move(offSet2);
					if (!(rectangleF_2.Bottom < cAMShapeTool2.CurrentLocation.Bottom) && !(rectangleF_2.Right < cAMShapeTool2.CurrentLocation.Right))
					{
						method_2(wpfcamCanvas_0, cAMShapeTool2);
						method_27(cAMShapeTool2);
						if (int_6 >= currentSheetReplicateCount)
						{
							int_6 -= currentSheetReplicateCount;
						}
						else
						{
							int_6 = 0;
						}
						rectangleF2 = ((!(rectangleF2 == rectangleF)) ? RectangleF.Union(rectangleF2, cAMShapeTool2.CurrentLocation) : cAMShapeTool2.CurrentLocation);
						list2.Add(cAMShapeTool2);
						class2.method_1(cAMShapeTool2);
						if (int_6 < currentSheetReplicateCount)
						{
							method_28(list2, list.Count);
							@class.method_1(class2);
							list_8.Add(@class);
							return true;
						}
					}
				}
				method_28(list2, list.Count);
				if (class2.List_0.Count > 0)
				{
					@class.method_1(class2);
				}
				if (count == list_4.Count)
				{
					break;
				}
				num3++;
			}
			if (@class.List_0.Count > 0)
			{
				list_8.Add(@class);
			}
		}
		return true;
	}

	private void method_12(int int_6, NestingShapeGroup nestingShapeGroup_0, ref IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list = ienumerable_0.ToList();
		int num = nestingShapeGroup_0.PossibleQuantity - int_6;
		IEnumerable<CAMShapeTool> enumerable = nestingShapeGroup_0.Shapes.Distinct(new CAMShapeIDComparer());
		using (IEnumerator<CAMShapeTool> enumerator = enumerable.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<CAMShapeTool, bool> func = null;
				Predicate<CAMShapeTool> predicate = null;
				CAMShapeTool camshapeTool_0 = enumerator.Current;
				func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
				List<CAMShapeTool> list2 = list.Where(func).ToList();
				predicate = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
				list.RemoveAll(predicate);
				if (list2.Count > num)
				{
					list2.RemoveRange(0, num);
				}
				else
				{
					list2.RemoveRange(0, list2.Count);
				}
				if (list2.Count > 0)
				{
					list.AddRange(list2);
				}
			}
		}
		ienumerable_0 = list;
		list_0.RemoveAll((NestingShapeGroup nestingShapeGroup) => nestingShapeGroup.PossibleQuantity <= 0);
		method_14(ienumerable_0);
		list_0.RemoveAll((NestingShapeGroup nestingShapeGroup) => nestingShapeGroup.PossibleQuantity <= 0);
	}

	private void method_13(int int_6, NestingShapeGroup nestingShapeGroup_0, ref IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list = ienumerable_0.ToList();
		int num = nestingShapeGroup_0.PossibleQuantity - int_6;
		using (List<CAMShapeTool>.Enumerator enumerator = nestingShapeGroup_0.Shapes.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<CAMShapeTool, bool> func = null;
				Predicate<CAMShapeTool> predicate = null;
				CAMShapeTool camshapeTool_0 = enumerator.Current;
				func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
				List<CAMShapeTool> list2 = list.Where(func).ToList();
				predicate = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
				list.RemoveAll(predicate);
				if (list2.Count > num)
				{
					list2.RemoveRange(0, num);
				}
				else
				{
					list2.RemoveRange(0, list2.Count);
				}
				if (list2.Count > 0)
				{
					list.AddRange(list2);
				}
			}
		}
		ienumerable_0 = list;
		list_0.RemoveAll((NestingShapeGroup nestingShapeGroup) => nestingShapeGroup.PossibleQuantity <= 0);
		method_14(ienumerable_0);
		list_0.RemoveAll((NestingShapeGroup nestingShapeGroup) => nestingShapeGroup.PossibleQuantity <= 0);
	}

	private void method_14(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		foreach (NestingShapeGroup item in list_0)
		{
			smethod_3(ienumerable_0, item);
		}
	}

	private static void smethod_3(IEnumerable<CAMShapeTool> ienumerable_0, NestingShapeGroup nestingShapeGroup_0)
	{
		int num = -1;
		using (List<CAMShapeTool>.Enumerator enumerator = nestingShapeGroup_0.Shapes.ToList().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<CAMShapeTool, bool> func = null;
				CAMShapeTool camshapeTool_0 = enumerator.Current;
				func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
				int num2 = ienumerable_0.Count(func);
				if (num == -1 || num > num2)
				{
					num = num2;
				}
			}
		}
		nestingShapeGroup_0.PossibleQuantity = ((num != -1) ? num : 0);
	}

	private static void smethod_4(IEnumerable<CAMShapeTool> ienumerable_0, NestingShapeGroup nestingShapeGroup_0)
	{
		int num = -1;
		using (List<CAMShapeTool>.Enumerator enumerator = nestingShapeGroup_0.Shapes.Distinct(new CAMShapeIDComparer()).ToList().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<CAMShapeTool, bool> func = null;
				Func<CAMShapeTool, bool> func2 = null;
				CAMShapeTool camshapeTool_0 = enumerator.Current;
				List<CAMShapeTool> shapes = nestingShapeGroup_0.Shapes;
				func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Data.ToString().ToLowerInvariant() == camshapeTool_0.Data.ToString().ToLowerInvariant();
				int num2 = Enumerable.Count(shapes, func);
				func2 = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Data.ToString().ToLowerInvariant() == camshapeTool_0.Data.ToString().ToLowerInvariant();
				int num3 = ienumerable_0.Count(func2);
				int num4 = num3 / num2;
				if (num == -1 || num > num4)
				{
					num = Convert.ToInt32(num4);
				}
			}
		}
		nestingShapeGroup_0.PossibleQuantity = ((num != -1) ? num : 0);
	}

	private int method_15(WPFCamCanvas wpfcamCanvas_0, ref IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list = (from cAMShapeTool in wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().Distinct(new CAMShapeIDComparer())
			orderby cAMShapeTool.Area() descending
			select cAMShapeTool).ToList();
		int num = 0;
		using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<CAMShapeTool, bool> func = null;
				Func<CAMShapeTool, bool> func2 = null;
				CAMShapeTool camshapeTool_0 = enumerator.Current;
				IEnumerable<CAMShapeTool> source = wpfcamCanvas_0.DataModel.DrawingObjects.Cast<CAMShapeTool>();
				func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
				int num2 = source.Count(func);
				IEnumerable<CAMShapeTool> source2 = ienumerable_0;
				func2 = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
				int num3 = source2.Count(func2);
				if (num3 != 0)
				{
					int num4 = Convert.ToInt32(Math.Floor((double)num3 / (double)num2));
					if (num4 != 0)
					{
						if (num == 0 || num > num4)
						{
							num = num4;
						}
						continue;
					}
					return wpfcamCanvas_0.CurrentSheetReplicateCount;
				}
				num = wpfcamCanvas_0.CurrentSheetReplicateCount;
				return num;
			}
		}
		if (num == 0)
		{
			return wpfcamCanvas_0.CurrentSheetReplicateCount;
		}
		if (num > 0)
		{
			StockManager.GetStockSheetInfo(ref num);
		}
		List<CAMShapeTool> list2 = ienumerable_0.ToList();
		using (List<CAMShapeTool>.Enumerator enumerator2 = list.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				Func<CAMShapeTool, bool> func3 = null;
				Func<CAMShapeTool, bool> func4 = null;
				Predicate<CAMShapeTool> predicate = null;
				CAMShapeTool camshapeTool_1 = enumerator2.Current;
				IEnumerable<CAMShapeTool> source3 = wpfcamCanvas_0.DataModel.DrawingObjects.Cast<CAMShapeTool>();
				func3 = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id;
				int num5 = source3.Count(func3);
				func4 = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id;
				List<CAMShapeTool> list3 = list2.Where(func4).ToList();
				predicate = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id;
				list2.RemoveAll(predicate);
				list3.RemoveRange(0, num * num5);
				list2.AddRange(list3);
			}
		}
		ienumerable_0 = list2;
		num++;
		method_14(ienumerable_0);
		return num;
	}

	private static void smethod_5(ref CAMShapeTool camshapeTool_0, ref CAMShapeTool camshapeTool_1)
	{
		RectangleF currentLocation = camshapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = camshapeTool_1.CurrentLocation;
		camshapeTool_0.MoveShape(new UnitPoint(0.0 - currentLocation.Left + currentLocation2.Left, 0.0 - currentLocation.Top + currentLocation2.Top));
	}

	private static void smethod_6(ref CAMShapeTool camshapeTool_0, ref CloseShapeTool closeShapeTool_0)
	{
		RectangleF currentLocation = camshapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_0.CurrentLocation;
		camshapeTool_0.MoveShape(new UnitPoint(0.0 - currentLocation.Left + currentLocation2.Left, 0.0 - currentLocation.Top + currentLocation2.Top));
	}

	private static void smethod_7(ref CAMShapeTool camshapeTool_0, UnitPoint unitPoint_1)
	{
		camshapeTool_0.UpdateMeasurements();
		camshapeTool_0.Move(unitPoint_1);
		camshapeTool_0.DistanceOffset = new UnitPoint(0.0, 0.0);
		camshapeTool_0.UpdateMeasurements();
	}

	private static void smethod_8(ref CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_1)
	{
		closeShapeTool_0.UpdateMeasurements();
		closeShapeTool_0.Move(unitPoint_1);
		closeShapeTool_0.DistanceOffset = new UnitPoint(0.0, 0.0);
		closeShapeTool_0.UpdateMeasurements();
	}

	private void method_16(ref List<CAMShapeTool> list_10, UnitPoint unitPoint_1)
	{
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_10);
		UnitPoint unitPoint = new UnitPoint(boundingRectangleLight.Left + boundingRectangleLight.Width / 2.0, boundingRectangleLight.Top + boundingRectangleLight.Height / 2.0);
		UnitPoint offSet = unitPoint_1 - unitPoint;
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		foreach (CAMShapeTool item in list_10)
		{
			item.UpdateMeasurements();
			item.Move(offSet);
			item.DistanceOffset = new UnitPoint(0.0, 0.0);
			item.UpdateMeasurements();
			list.Add(item);
		}
	}

	private void method_17(ICanvas icanvas_0)
	{
		WPFCamCanvas wPFCamCanvas = (WPFCamCanvas)icanvas_0;
		List<CAMShapeTool> currentCamShapes = wPFCamCanvas.GetCurrentCamShapes();
		double num;
		double num2;
		UnitPoint offSet;
		if (wPFCamCanvas.DataModel.InformerLayer.Objects.Count() > 0)
		{
			num = currentCamShapes.Min((CAMShapeTool camshapeTool_0) => camshapeTool_0.CurrentLocation.Left);
			num2 = currentCamShapes.Min((CAMShapeTool camshapeTool_0) => camshapeTool_0.CurrentLocation.Top);
			offSet = new UnitPoint(0.0, 0.0);
			UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
			if (num == 0.0)
			{
				offSet.XWhole = 0.0 - num;
				unitPoint.XWhole = double_2;
			}
			if (num2 == 0.0)
			{
				offSet.YWhole = 0.0 - num2;
				unitPoint.YWhole = double_4;
			}
			offSet += unitPoint;
			{
				foreach (CAMShapeTool item in currentCamShapes)
				{
					item.Move(offSet);
					item.UpdateMeasurements();
				}
				return;
			}
		}
		num = currentCamShapes.Min((CAMShapeTool camshapeTool_0) => camshapeTool_0.CurrentLocation.Left);
		num2 = currentCamShapes.Min((CAMShapeTool camshapeTool_0) => camshapeTool_0.CurrentLocation.Top);
		offSet = new UnitPoint(0.0 - num, 0.0 - num2);
		offSet += unitPoint_0;
		foreach (CAMShapeTool item2 in currentCamShapes)
		{
			item2.Move(offSet);
			item2.UpdateMeasurements();
		}
	}

	private static void smethod_9(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(ienumerable_0.ToList());
		UnitPoint offSet = new UnitPoint(0.0 - boundingRectangleLight.Left, 0.0 - boundingRectangleLight.Top);
		foreach (CAMShapeTool item in ienumerable_0)
		{
			item.Move(offSet);
			item.DistanceOffset = new UnitPoint(0.0, 0.0);
			item.UpdateMeasurements();
		}
	}

	private static void smethod_10(CAMShapeTool camshapeTool_0, double double_14, double double_15)
	{
		PointF location = camshapeTool_0.CurrentLocation.Location;
		UnitPoint unitPoint = new UnitPoint(0.0 - location.X + double_14, 0.0 - location.Y + double_15);
		camshapeTool_0.MoveShape(unitPoint);
	}

	private static void smethod_11(CAMShapeTool camshapeTool_0, double double_14, double double_15)
	{
		camshapeTool_0.MoveShape(new UnitPoint(0.0, (double_14 < 1.0) ? double_15 : double_14));
	}

	private List<CAMShapeTool> method_18(CAMShapeTool camshapeTool_0)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		UnitPoint boundingBoxCenter = camshapeTool_0.BoundingBoxCenter;
		for (int i = 1; i <= int_2; i++)
		{
			double d = method_19(i);
			if (double.IsNaN(d))
			{
				break;
			}
			list.Add(CAMShapeTool.NewRotation(camshapeTool_0, d, boundingBoxCenter, i));
		}
		return list;
	}

	private double method_19(int int_6)
	{
		return int_6 switch
		{
			1 => double_10, 
			2 => double_11, 
			3 => double_12, 
			4 => double_13, 
			_ => double.NaN, 
		};
	}

	private static void smethod_12(ref List<CAMShapeTool> list_10, RectangleF rectangleF_2)
	{
		if (list_10[0].CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(list_10[0].CenterOfGravityPoint))
		{
			for (int i = 0; i < list_10.Count; i++)
			{
				CAMShapeTool cAMShapeTool = list_10[i];
				cAMShapeTool.MoveShape(new UnitPoint(0.0 - cAMShapeTool.CurrentLocation.Left, 0.0 - cAMShapeTool.CurrentLocation.Top));
				for (int j = i + 1; j < list_10.Count; j++)
				{
					CAMShapeTool cAMShapeTool2 = list_10[j];
					cAMShapeTool2.MoveShape(new UnitPoint(0.0 - cAMShapeTool2.CurrentLocation.Left, 0.0 - cAMShapeTool2.CurrentLocation.Top));
					if (!(PointHelper.Distance(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint, cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint).Round(3) > 0.1))
					{
						list_10.Remove(cAMShapeTool2);
						j = i;
					}
				}
			}
		}
		list_10.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingBox.Width > rectangleF_2.Width || camshapeTool_0.BoundingBox.Height > rectangleF_2.Height);
	}

	private static void smethod_13(List<CAMShapeTool> list_10, double double_14, WPFCamCanvas wpfcamCanvas_0)
	{
		if (list_10.Count == 0)
		{
			return;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (CAMShapeTool item in list_10)
		{
			item.UpdateMeasurementsAndLocation();
			list.Add(item);
			if (item.OffsettedPart != null)
			{
				item.OffsettedPart.UpdateMeasurementsAndLocation();
				list.Add(item.OffsettedPart);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_10);
		UnitPoint unitPoint_ = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
		wpfcamCanvas_0.MCommandHelper.HandleRotate(double_14, unitPoint_, list);
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			if (drawObject is CAMShapeTool)
			{
				((CAMShapeTool)drawObject).UpdateMeasurementsAndLocation();
			}
			else if (drawObject is CloseShapeTool)
			{
				((CloseShapeTool)drawObject).UpdateMeasurementsAndLocation();
			}
		}
	}

	private static int smethod_14(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		IEnumerable<int> enumerable = from camshapeTool_0 in ienumerable_0
			where camshapeTool_0.ShapeIndex != -1
			orderby camshapeTool_0.ShapeIndex, camshapeTool_0.HoleIndex, camshapeTool_0.CenterOfGravityPoint.XWhole, camshapeTool_0.CenterOfGravityPoint.YWhole
			select camshapeTool_0.Rotation;
		using (IEnumerator<int> enumerator = enumerable.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		IEnumerable<int> enumerable2 = from camshapeTool_0 in ienumerable_0
			orderby camshapeTool_0.CenterOfGravityPoint.XWhole, camshapeTool_0.CenterOfGravityPoint.YWhole
			select camshapeTool_0.Rotation;
		using (IEnumerator<int> enumerator2 = enumerable2.GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				return enumerator2.Current;
			}
		}
		return -1;
	}

	public bool FitInsideShapeHoleQuicklyExtended(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_10, int int_6, int int_7)
	{
		bool flag = false;
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		int num = (int)currentLocation.Bottom;
		while (true)
		{
			if (closeShapeTool_0.CurrentLocation.ContainsIn4Precision(camshapeTool_0.CurrentLocation))
			{
				if (closeShapeTool_0.Area() >= camshapeTool_0.Area())
				{
					ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, num);
					if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide && flag)
					{
						break;
					}
					while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.IsInSide)
					{
						double verticalDistance = shapeIntersectionResult.VerticalDistance;
						smethod_11(camshapeTool_0, verticalDistance, double_9);
						if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool_0))
						{
							smethod_10(camshapeTool_0, camshapeTool_0.CurrentLocation.Left + double_8, currentLocation.Location.Y);
						}
						if (camshapeTool_0.CurrentLocation.Right <= currentLocation.Right)
						{
							shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, num);
							continue;
						}
						return false;
					}
					camshapeTool_0.Move(camshapeTool_0.DistanceOffset);
					camshapeTool_0.DistanceOffset = new UnitPoint(0.0, 0.0);
					camshapeTool_0.UpdateMeasurements();
					for (int i = 0; i < list_10.Count; i++)
					{
						CAMShapeTool cAMShapeTool = list_10[i];
						if (cAMShapeTool.ShapeIndex != int_6 || cAMShapeTool.HoleIndex != int_7 || !cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
						{
							continue;
						}
						ShapeIntersectionResult shapeIntersectionResult2 = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, num);
						if (shapeIntersectionResult2.IntersectionResult == CommonEnums.eIntersectionResult.NotIntersect)
						{
							continue;
						}
						while (shapeIntersectionResult2.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
						{
							smethod_11(camshapeTool_0, shapeIntersectionResult2.VerticalDistance, double_9);
							if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool_0))
							{
								smethod_10(camshapeTool_0, (int)(camshapeTool_0.CurrentLocation.Left + double_8), currentLocation.Location.Y);
							}
							if (camshapeTool_0.CurrentLocation.Right <= currentLocation.Right)
							{
								shapeIntersectionResult2 = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, num);
								continue;
							}
							return false;
						}
						i = -1;
					}
					flag = true;
					continue;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	public bool FitInsideShapeHoleQuicklyExtendedForExcluded(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_10, int int_6, int int_7)
	{
		bool flag = false;
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		int num = (int)currentLocation.Bottom;
		while (true)
		{
			if (closeShapeTool_0.CurrentLocation.ContainsIn4Precision(camshapeTool_0.CurrentLocation))
			{
				if (closeShapeTool_0.Area() >= camshapeTool_0.Area())
				{
					ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, num);
					if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide && flag)
					{
						break;
					}
					while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.IsInSide)
					{
						if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.NotIntersect)
						{
							method_20(ref camshapeTool_0, closeShapeTool_0, currentLocation);
						}
						shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, num);
						double verticalDistance = shapeIntersectionResult.VerticalDistance;
						smethod_11(camshapeTool_0, verticalDistance, double_9);
						if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool_0))
						{
							smethod_10(camshapeTool_0, camshapeTool_0.CurrentLocation.Left + double_8, currentLocation.Location.Y);
							method_20(ref camshapeTool_0, closeShapeTool_0, currentLocation);
						}
						if (camshapeTool_0.CurrentLocation.Right > currentLocation.Right)
						{
							double num2 = camshapeTool_0.CurrentLocation.Right - currentLocation.Right;
							double num3 = 0.0 - camshapeTool_0.CurrentLocation.Bottom + currentLocation.Bottom;
							double num4 = num2 * currentLocation.Height;
							double num5 = (camshapeTool_0.CurrentLocation.Width - num2) * num3;
							if (!(num4 <= num5))
							{
								return false;
							}
						}
						shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, num);
					}
					camshapeTool_0.Move(camshapeTool_0.DistanceOffset);
					camshapeTool_0.DistanceOffset = new UnitPoint(0.0, 0.0);
					camshapeTool_0.UpdateMeasurements();
					for (int i = 0; i < list_10.Count; i++)
					{
						CAMShapeTool cAMShapeTool = list_10[i];
						if (!cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
						{
							continue;
						}
						ShapeIntersectionResult shapeIntersectionResult2 = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, num);
						if (shapeIntersectionResult2.IntersectionResult == CommonEnums.eIntersectionResult.NotIntersect)
						{
							continue;
						}
						while (shapeIntersectionResult2.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
						{
							smethod_11(camshapeTool_0, shapeIntersectionResult2.VerticalDistance, double_9);
							if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool_0))
							{
								smethod_10(camshapeTool_0, camshapeTool_0.CurrentLocation.Left + double_8, currentLocation.Location.Y);
							}
							if (camshapeTool_0.CurrentLocation.Right <= currentLocation.Right)
							{
								shapeIntersectionResult2 = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, num);
								continue;
							}
							return false;
						}
						i = -1;
					}
					flag = true;
					continue;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	private void method_20(ref CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, RectangleF rectangleF_2)
	{
	}

	private bool method_21(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_6)
	{
		RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(ilist_0.ToList());
		Configuration configuration = Configuration.GetConfiguration();
		RectangleF rectangleF = new RectangleF(boundingRectangleCached.X - configuration.SheetLeftMargin, boundingRectangleCached.Y - configuration.SheetTopMargin, boundingRectangleCached.Width + configuration.DistanceBetweenShapes, rectangleF_0.Height + configuration.DistanceBetweenShapes);
		if (rectangleF.Right < camshapeTool_0.BoundingBox.Right)
		{
			return false;
		}
		if (int_6 == -1)
		{
			int_6 = 0;
		}
		int num = int_6;
		while (true)
		{
			if (num < ilist_0.Count)
			{
				CAMShapeTool cAMShapeTool = ilist_0[num];
				if (cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
				{
					Class1763 @class = list_7.Where((Class1763 class1763_0) => class1763_0.RectangleF_0.Contains(camshapeTool_0.BoundingBox.Location)).FirstOrDefault();
					if (@class != null)
					{
						smethod_10(camshapeTool_0, camshapeTool_0.BoundingBox.Left, @class.RectangleF_0.Bottom + 1.0);
					}
					ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF.Height);
					if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
					{
						while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
						{
							smethod_11(camshapeTool_0, shapeIntersectionResult.VerticalDistance, double_9);
							if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
							{
								double double_ = camshapeTool_0.CurrentLocation.Left + double_8;
								smethod_10(camshapeTool_0, double_, rectangleF.Location.Y);
							}
							if (camshapeTool_0.CurrentLocation.Right <= rectangleF.Right)
							{
								@class = list_7.Where((Class1763 class1763_0) => class1763_0.RectangleF_0.Contains(camshapeTool_0.BoundingBox.Location)).FirstOrDefault();
								if (@class != null)
								{
									smethod_10(camshapeTool_0, camshapeTool_0.BoundingBox.Left, @class.RectangleF_0.Bottom + 1.0);
									if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
									{
										double double_2 = @class.RectangleF_0.Right + double_8;
										smethod_10(camshapeTool_0, double_2, rectangleF.Location.Y);
									}
								}
								shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF.Height);
								continue;
							}
							return false;
						}
						num = -1;
					}
					else
					{
						if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
						{
							double double_3 = camshapeTool_0.CurrentLocation.Left + double_8;
							smethod_10(camshapeTool_0, double_3, rectangleF.Location.Y);
							num = -1;
						}
						if (!(camshapeTool_0.CurrentLocation.Right <= rectangleF.Right))
						{
							break;
						}
					}
				}
				num++;
				continue;
			}
			if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool method_22(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, int int_6)
	{
		ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_0, closeShapeTool_1, (int)rectangleF_0.Height);
		if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
		{
			while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
			{
				closeShapeTool_1.MoveShape(new UnitPoint(0.0, (shapeIntersectionResult.VerticalDistance < 1.0) ? double_9 : shapeIntersectionResult.VerticalDistance));
				if (!rectangleF_0.ContainsIn4Precision(closeShapeTool_1.CurrentLocation))
				{
					double num = closeShapeTool_1.CurrentLocation.Left + double_8;
					PointF location = closeShapeTool_1.CurrentLocation.Location;
					UnitPoint unitPoint = new UnitPoint(0.0 - location.X + num, 0.0 - location.Y + rectangleF_0.Location.Y);
					closeShapeTool_1.MoveShape(unitPoint);
				}
				if (closeShapeTool_1.CurrentLocation.Right <= rectangleF_0.Right)
				{
					shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_0, closeShapeTool_1, (int)rectangleF_0.Height);
					continue;
				}
				return false;
			}
		}
		return true;
	}

	public static List<UnitPoint> GetLineShapeIntersectingPoints(CAMShapeTool camshapeTool_0, LineParameter lineParameter_0)
	{
		double tolerance = ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 1.0 : 0.03937);
		CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
		LightLineParameter lightLineParameter = new LightLineParameter(lineParameter_0);
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint iP = default;
		UnitPoint iP2 = default;
		if (closedShapeOuterLayer.IsCircle)
		{
			UnitPoint ciP = default;
			UnitPoint ciP2 = default;
			CircleParameter circle = closedShapeOuterLayer.LineCurvesLight[0] as CircleParameter;
			switch (ShapeIntersectionHelperExtended.CircleLineIntersectionExtended(circle, lightLineParameter, tolerance, ref iP, ref iP2, ref ciP, ref ciP2))
			{
			case 0:
				return list;
			case 1:
				list.Add(iP);
				return list;
			default:
				list.Add(iP);
				list.Add(iP2);
				return list;
			}
		}
		List<IShapeParameter> lineCurvesLight = closedShapeOuterLayer.LineCurvesLight;
		foreach (IShapeParameter item in lineCurvesLight)
		{
			if (item is LightCurveParameter)
			{
				LightCurveParameter curve = item as LightCurveParameter;
				switch (ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, lightLineParameter, tolerance, ref iP, ref iP2))
				{
				case 1:
					list.Add(iP);
					break;
				default:
					list.Add((iP.YWhole > iP2.YWhole) ? iP : iP2);
					break;
				case 0:
					break;
				}
			}
			else if (item is LightLineParameter)
			{
				LightLineParameter fixedLine = item as LightLineParameter;
				switch (ShapeIntersectionHelperExtended.LineLineIntersectionExtended(fixedLine, lightLineParameter, tolerance, ref iP))
				{
				case 1:
					list.Add(iP);
					break;
				default:
					list.Add((iP.YWhole > iP2.YWhole) ? iP : iP2);
					break;
				case 0:
					break;
				}
			}
		}
		return list.OrderBy((UnitPoint unitPoint_1) => unitPoint_1.YWhole).ToList();
	}

	public static List<UnitPoint> GetLineShapeIntersectingPoints(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		LineParameter lineParameter_ = new LineParameter(new UnitPoint(closeShapeTool_1.CurrentLocation.Left, closeShapeTool_1.CurrentLocation.Top), new UnitPoint(closeShapeTool_1.CurrentLocation.Left, closeShapeTool_0.CurrentLocation.Bottom));
		return GetLineShapeIntersectingPoints(closeShapeTool_0, lineParameter_);
	}

	public static List<UnitPoint> GetLineShapeIntersectingPoints(CloseShapeTool closeShapeTool_0, LineParameter lineParameter_0)
	{
		LightLineParameter lightLineParameter = new LightLineParameter(lineParameter_0);
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint iP = default;
		UnitPoint iP2 = default;
		if (closeShapeTool_0.IsCircle)
		{
			UnitPoint ciP = default;
			UnitPoint ciP2 = default;
			CircleParameter circle = closeShapeTool_0.LineCurvesLight[0] as CircleParameter;
			switch (ShapeIntersectionHelperExtended.CircleLineIntersectionExtended(circle, lightLineParameter, 0.001, ref iP, ref iP2, ref ciP, ref ciP2))
			{
			case 0:
				return list;
			case 1:
				list.Add(iP);
				return list;
			default:
				list.Add(iP);
				list.Add(iP2);
				return list;
			}
		}
		List<IShapeParameter> lineCurvesLight = closeShapeTool_0.LineCurvesLight;
		foreach (IShapeParameter item in lineCurvesLight)
		{
			if (item is LightCurveParameter)
			{
				LightCurveParameter curve = item as LightCurveParameter;
				switch (ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, lightLineParameter, 0.001, ref iP, ref iP2))
				{
				case 1:
					list.Add(iP);
					break;
				default:
					list.Add((iP.YWhole > iP2.YWhole) ? iP : iP2);
					break;
				case 0:
					break;
				}
			}
			else if (item is LightLineParameter)
			{
				LightLineParameter lightLineParameter2 = item as LightLineParameter;
				switch (ShapeIntersectionHelperExtended.LineLineIntersectionExtended(lightLineParameter2, lightLineParameter, 0.001, ref iP))
				{
				case 1:
					list.Add(iP);
					break;
				default:
					list.Add((lightLineParameter2.Y1 > lightLineParameter2.Y2) ? new UnitPoint(lightLineParameter2.X1, lightLineParameter2.Y1) : new UnitPoint(lightLineParameter2.X2, lightLineParameter2.Y2));
					break;
				case 0:
					break;
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = i + 1; j < list.Count; j++)
			{
				if (list[i].X == list[j].X && list[i].Y == list[j].Y)
				{
					list.RemoveAt(j);
					j--;
				}
			}
		}
		return list.OrderBy((UnitPoint unitPoint_1) => unitPoint_1.YWhole).ToList();
	}

	private string method_23(WPFCamCanvas wpfcamCanvas_0)
	{
		string path = string.Format("{0}_{1}{2}", DateTime.Now.Ticks, int_4, ".CCM");
		string text = Path.Combine(ApplicationExtensions.MultiSheetDirectory(), path);
		SheetHelper.SaveSheet(wpfcamCanvas_0, text);
		return text;
	}

	private void method_24(string string_0, WPFCamCanvas wpfcamCanvas_0)
	{
		SheetHelper.SaveSheet(wpfcamCanvas_0, string_0);
	}

	private List<CAMShapeTool> method_25(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list = method_26(ienumerable_0);
		list.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			smethod_7(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
		});
		return list;
	}

	private List<CAMShapeTool> method_26(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		return (from camshapeTool_0 in ienumerable_0.Distinct(new CAMShapeIDComparer())
			orderby camshapeTool_0.BoundingBox.Width * camshapeTool_0.BoundingBox.Height descending, camshapeTool_0.Area() descending
			select camshapeTool_0).ToList();
	}

	public List<UnitPoint> GetCircleLineIntersectionPoint(CircleParameter fixedCircle, LightLineParameter movingLine, double extraDistance)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (ShapeIntersectionHelperExtended.CircleLineIntersectionExtended(fixedCircle, movingLine, extraDistance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			if (!CircleHelper.IsPointInsideCircle(fixedCircle, ref movingLine.X1, ref movingLine.Y1))
			{
				return list;
			}
			UnitPoint item = ((movingLine.Y1 < movingLine.Y2) ? new UnitPoint(movingLine.X2, movingLine.Y2) : new UnitPoint(movingLine.X1, movingLine.Y1));
			list.Add(item);
			return list;
		}
		list.Add(iP);
		list.Add(iP2);
		return list;
	}

	public List<UnitPoint> GetCircleCurveIntersectionPoint(CircleParameter fixedCircle, LightCurveParameter movingCurve, double extraDistance)
	{
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		List<UnitPoint> list = new List<UnitPoint>();
		int num = ShapeIntersectionHelperExtended.CurveCircleIntersectionExtended(movingCurve, fixedCircle, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
		if (num == 0)
		{
			return list;
		}
		UnitPoint item;
		if (movingCurve.StartAngle < 270.0 && movingCurve.EndAngle > 270.0)
		{
			item = new UnitPoint(movingCurve.CX, movingCurve.CY - movingCurve.Radius);
			list.Add(item);
			return list;
		}
		if (num != -1 && num != 3)
		{
			item = ((iP.YWhole < iP2.YWhole) ? new UnitPoint(iP2.XWhole, iP2.YWhole) : new UnitPoint(iP.XWhole, iP.YWhole));
			list.Add(item);
			return list;
		}
		item = ((movingCurve.Y1 < movingCurve.Y2) ? new UnitPoint(movingCurve.X2, movingCurve.Y2) : new UnitPoint(movingCurve.X1, movingCurve.Y1));
		list.Add(item);
		return list;
	}

	public List<UnitPoint> GetLineCircleIntersectionPoint(LightLineParameter fixedLine, CircleParameter movingCircle, double extraDistance)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		int num = ShapeIntersectionHelperExtended.CircleLineIntersectionExtended(movingCircle, fixedLine, extraDistance, ref iP, ref iP2, ref ciP, ref ciP2);
		UnitPoint item = new UnitPoint(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole - movingCircle.Radius);
		if (num == 0)
		{
			if (CircleHelper.IsPointInsideCircle(movingCircle, new UnitPoint(fixedLine.X1, fixedLine.Y1)))
			{
				double num2 = ((fixedLine.X1 < fixedLine.X2) ? fixedLine.X1 : fixedLine.X2);
				double num3 = ((fixedLine.X1 < num2) ? fixedLine.X2 : fixedLine.X1);
				if (movingCircle.CenterPoint.XWhole > num2 && movingCircle.CenterPoint.XWhole < num3)
				{
					list.Add(item);
					return list;
				}
			}
			UnitPoint item2 = ((fixedLine.X1 < fixedLine.X2) ? new UnitPoint(fixedLine.X2, fixedLine.Y2) : new UnitPoint(fixedLine.X1, fixedLine.Y1));
			list.Add(item2);
			return list;
		}
		list.Add(item);
		return list;
	}

	public List<UnitPoint> GetCurveCircleIntersectionPoint(LightCurveParameter fixedCurve, CircleParameter movingCircle, double extraDistance)
	{
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint c = UnitPoint.Empty;
		UnitPoint c2 = UnitPoint.Empty;
		List<UnitPoint> list = new List<UnitPoint>();
		int num = ShapeIntersectionHelperExtended.CurveCircleIntersectionExtended(fixedCurve, movingCircle, extraDistance, ref iP, ref iP2, ref c, ref c2);
		if (num == 0)
		{
			return list;
		}
		UnitPoint item = new UnitPoint(movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole - movingCircle.Radius);
		switch (num)
		{
		case -1:
			list.Add(item);
			return list;
		case 3:
			if (fixedCurve.StartAngle < 90.0 && fixedCurve.EndAngle > 90.0)
			{
				list.Add(item);
				return list;
			}
			list.Add(new UnitPoint(fixedCurve.X1, fixedCurve.Y1));
			list.Add(new UnitPoint(fixedCurve.X2, fixedCurve.Y2));
			return list;
		default:
			list.Add(new UnitPoint(iP.XWhole, iP.YWhole));
			list.Add(new UnitPoint(iP2.XWhole, iP2.YWhole));
			return list;
		}
	}

	public List<UnitPoint> GetLineLineIntersectionPoint(LightLineParameter fixedLine, LightLineParameter movingLine, double extraDistance)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint iP = UnitPoint.Empty;
		switch (ShapeIntersectionHelperExtended.LineLineIntersectionExtended(movingLine, fixedLine, extraDistance, ref iP))
		{
		case 0:
			return list;
		case 2:
			if (fixedLine.X1.AbsoluteEqualsInPrecision(fixedLine.X2, extraDistance))
			{
				list.Add((fixedLine.Y1 > fixedLine.Y2) ? new UnitPoint(fixedLine.X1, fixedLine.Y1) : new UnitPoint(fixedLine.X2, fixedLine.Y2));
				return list;
			}
			return list;
		default:
			list.Add(iP);
			return list;
		}
	}

	public List<UnitPoint> GetLineCurveIntersectionPoint(LightLineParameter fixedLine, LightCurveParameter movingCurve, double extraDistance)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(movingCurve, fixedLine, extraDistance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			return list;
		}
		list.Add(iP);
		list.Add(iP2);
		return list;
	}

	public List<UnitPoint> GetCurveLineIntersectionPoint(LightCurveParameter fixedCurve, LightLineParameter movingLine, double extraDistance)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(fixedCurve, movingLine, extraDistance, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
		{
			return list;
		}
		list.Add(iP);
		list.Add(iP2);
		return list;
	}

	public List<UnitPoint> GetCurveCurveIntersectionPoint(LightCurveParameter fixedCurve, LightCurveParameter movingCurve, double extraDistance)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		switch (ShapeIntersectionHelperExtended.CurveCurveIntersectionExtended(fixedCurve, movingCurve, extraDistance, ref iP, ref iP2, ref ciP, ref ciP2))
		{
		case 0:
			return list;
		case -1:
			return list;
		case 3:
			if (fixedCurve.StartAngle < 90.0 && fixedCurve.EndAngle > 90.0)
			{
				list.Add(new UnitPoint(fixedCurve.CX, fixedCurve.CY + fixedCurve.Radius));
			}
			return list;
		default:
			list.Add(iP);
			list.Add(iP2);
			return list;
		}
	}

	public List<UnitPoint> GetCircleCircleIntersectionPoint(CircleParameter fixedCircle, CircleParameter movingCircle, double extraDistance)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		switch (CircleHelper.CircleCirlceIntersects(fixedCircle.CenterPoint.XWhole, fixedCircle.CenterPoint.YWhole, fixedCircle.Radius, movingCircle.CenterPoint.XWhole, movingCircle.CenterPoint.YWhole, movingCircle.Radius, ref num, ref num2, ref num3, ref num4))
		{
		case 0:
			return list;
		case -1:
			list.Add(movingCircle.CenterPoint);
			return list;
		default:
			list.Add(movingCircle.CenterPoint);
			return list;
		}
	}

	private void method_27(CAMShapeTool camshapeTool_0)
	{
		list_4.Add(camshapeTool_0);
	}

	private void method_28(List<CAMShapeTool> list_10, int int_6)
	{
		if (list_10.Count != 0)
		{
			if (list_10.Count < int_6)
			{
				list_6.Add(list_10);
			}
			else
			{
				list_5.Add(list_10);
			}
		}
	}

	private List<CAMShapeTool> method_29(ICanvas icanvas_0, IEnumerable<CAMShapeTool> ienumerable_0)
	{
		this.list_0.Clear();
		double num = double_6 * 2.0;
		WPFCamCanvas wpfcamCanvas_ = icanvas_0 as WPFCamCanvas;
		if (wpfcamCanvas_ == null)
		{
			return new List<CAMShapeTool>();
		}
		SizeF sizeF_ = default;
		this.list_0.Clear();
		bool flag = true;
		wpfcamCanvas_.CurrentSheetReplicateCount = 1;
		List<CAMShapeTool> list_0 = method_25(ienumerable_0);
		foreach (CAMShapeTool item2 in list_0)
		{
			CAMShapeTool camshapeTool_ = new ShapeHelperExtended().OffsetCamShape(item2.Clone() as CAMShapeTool, num, out var _);
			List<CAMShapeTool> list = method_18(camshapeTool_);
			list.ForEach((CAMShapeTool camshapeTool_2) =>
			{
				smethod_7(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
			});
			this.list_2.Add(list);
			List<CAMShapeTool> list2 = method_18(item2);
			list2.ForEach((CAMShapeTool camshapeTool_2) =>
			{
				smethod_7(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
			});
			list_3.Add(list2);
		}
		bool flag2 = false;
		while (ienumerable_0.Count() > 0)
		{
			if (!flag2)
			{
				wpfcamCanvas_.InitNewSheet();
			}
			while (list_0.Count > 0)
			{
				List<NestingShapeGroup> list3 = new List<NestingShapeGroup>();
				if (flag)
				{
					CAMShapeTool item = method_37(list_0[0]).First();
					List<CAMShapeTool> list4 = new List<CAMShapeTool>();
					list4.Add(item);
					NestingShapeGroup nestingShapeGroup = new NestingShapeGroup(list4, num);
					smethod_3(ienumerable_0, nestingShapeGroup);
					if (nestingShapeGroup.PossibleQuantity > 1)
					{
						List<CAMShapeTool> list5 = method_7(nestingShapeGroup.Shapes[0]);
						if (list5 != null && list5.Count > 1)
						{
							List<CAMShapeTool> list6 = method_8(wpfcamCanvas_, list5[0], list5[1], double_6);
							if (list6.Count == 2)
							{
								bool flag3 = true;
								RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list6);
								if (!rectangleF_0.ContainsIn4Precision(boundingRectangle))
								{
									RectangleF rectangleF = new RectangleF(boundingRectangle.Left, boundingRectangle.Top, boundingRectangle.Height, boundingRectangle.Width);
									if (!rectangleF_0.ContainsIn4Precision(rectangleF))
									{
										flag3 = false;
									}
								}
								if (flag3)
								{
									smethod_9(list6);
									nestingShapeGroup = new NestingShapeGroup(list6, num);
								}
							}
						}
					}
					nestingShapeGroup.Shapes.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						if (cAMShapeTool.Rotation == 0)
						{
							cAMShapeTool.Rotation = 1;
						}
					});
					this.list_0.Add(nestingShapeGroup);
					list3.Add(nestingShapeGroup);
				}
				else
				{
					list3.AddRange(this.list_0);
				}
				for (int num2 = 0; num2 < list3.Count; num2++)
				{
					method_1(wpfcamCanvas_);
					list_5.Clear();
					list_6.Clear();
					list_8.Clear();
					bool flag4 = true;
					NestingShapeGroup nestingShapeGroup_ = list3[num2];
					this.list_1.Add(nestingShapeGroup_);
					smethod_3(ienumerable_0, nestingShapeGroup_);
					if (nestingShapeGroup_.PossibleQuantity == 0 || nestingShapeGroup_.BoundingRect.Width > SheetRectangle.Width || nestingShapeGroup_.BoundingRect.Width > SheetRectangle.Width)
					{
						continue;
					}
					List<CAMShapeTool> shapes = new List<CAMShapeTool>();
					nestingShapeGroup_.Shapes.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						shapes.Add(cAMShapeTool.Clone() as CAMShapeTool);
					});
					if (wpfcamCanvas_.DataModel.DrawingObjects.Count == 0)
					{
						int int_ = nestingShapeGroup_.PossibleQuantity;
						shapes = smethod_0(shapes, int_, rectangleF_0, wpfcamCanvas_, out sizeF_);
						if (shapes.Count == 0)
						{
							list_0 = method_25(ienumerable_0);
							this.list_1.ForEach((NestingShapeGroup nestingShapeGroup2) =>
							{
								list_0.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == nestingShapeGroup2.Shapes[0].Id);
							});
							continue;
						}
						method_10(sizeF_.Height, sizeF_.Width, shapes, wpfcamCanvas_, ref int_);
						flag4 = false;
						method_12(int_, nestingShapeGroup_, ref ienumerable_0);
						wpfcamCanvas_.DoInvalidate();
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
						if (nestingShapeGroup_.PossibleQuantity <= 0)
						{
							list_0 = method_25(ienumerable_0);
							this.list_1.ForEach((NestingShapeGroup nestingShapeGroup2) =>
							{
								list_0.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == nestingShapeGroup2.Shapes[0].Id);
							});
						}
					}
					if (nestingShapeGroup_.PossibleQuantity > 0 && flag4)
					{
						int int_ = nestingShapeGroup_.PossibleQuantity;
						method_32(ref nestingShapeGroup_, wpfcamCanvas_, ref int_);
						wpfcamCanvas_.DoInvalidate();
						method_12(int_, nestingShapeGroup_, ref ienumerable_0);
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
					}
					if (nestingShapeGroup_.PossibleQuantity > 0 && flag4)
					{
						RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(wpfcamCanvas_.DataModel.DrawingObjects);
						RectangleF rectangleF_ = new RectangleF(boundingRectangleCached.Right + num, rectangleF_0.Top, rectangleF_0.Width - boundingRectangleCached.Width, rectangleF_0.Height);
						int int_ = nestingShapeGroup_.PossibleQuantity;
						shapes = smethod_0(shapes, int_, rectangleF_, wpfcamCanvas_, out sizeF_);
						if (!method_11(ref wpfcamCanvas_, ref shapes, ref int_, rectangleF_, sizeF_))
						{
							list_0 = method_25(ienumerable_0);
							this.list_1.ForEach((NestingShapeGroup nestingShapeGroup2) =>
							{
								list_0.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == nestingShapeGroup2.Shapes[0].Id);
							});
						}
						method_12(int_, nestingShapeGroup_, ref ienumerable_0);
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
						wpfcamCanvas_.DoInvalidate();
					}
					method_33(wpfcamCanvas_, ref ienumerable_0, num);
					wpfcamCanvas_.DoInvalidate();
					list_0 = method_25(ienumerable_0);
					this.list_1.ForEach((NestingShapeGroup nestingShapeGroup2) =>
					{
						list_0.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == nestingShapeGroup2.Shapes[0].Id);
					});
					List<CAMShapeTool> list7 = ienumerable_0.ToList();
					method_44(wpfcamCanvas_, list7, sizeF_.Height, sizeF_.Width);
					ienumerable_0 = list7;
					list_0 = method_25(ienumerable_0);
					this.list_1.ForEach((NestingShapeGroup nestingShapeGroup2) =>
					{
						list_0.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == nestingShapeGroup2.Shapes[0].Id);
					});
					if (list_8.Count > 0)
					{
						list_7.AddRange(list_8);
					}
				}
			}
			if (wpfcamCanvas_.DataModel.DrawingObjects.Count <= 0)
			{
				continue;
			}
			method_17(wpfcamCanvas_);
			wpfcamCanvas_.CurrentSheetReplicateCount = method_15(wpfcamCanvas_, ref ienumerable_0);
			method_0(wpfcamCanvas_.DataModel.DrawingObjects.Count * (wpfcamCanvas_.CurrentSheetReplicateCount - 1));
			wpfcamCanvas_.DataModel.DeselectedAllShapes();
			wpfcamCanvas_.CurrentSheetName = method_23(wpfcamCanvas_);
			int_4++;
			if (this.list_0.Count <= 0 || ienumerable_0.Count() == 0)
			{
				break;
			}
			List<CAMShapeTool> list8 = method_30(ref wpfcamCanvas_, ref ienumerable_0, out var list_1, out var list_2);
			list_4.Clear();
			list_7.Clear();
			list_9.Clear();
			wpfcamCanvas_.DataModel.DeleteAllObject();
			flag2 = false;
			wpfcamCanvas_.CurrentSheetReplicateCount = 1;
			flag = false;
			if (list8.Count > 0)
			{
				int num3 = 0;
				bool flag5;
				if (flag5 = StockHelper.IsStockUsedSheetId(wpfcamCanvas_.StockSheetId))
				{
					num3 = wpfcamCanvas_.StockSheetId;
				}
				wpfcamCanvas_.InitNewSheet();
				if (flag5 && num3 != wpfcamCanvas_.StockSheetId)
				{
					list8.Clear();
					list_1.Clear();
					list_2.Clear();
				}
				flag2 = true;
			}
			method_3(wpfcamCanvas_, list8);
			list8.ForEach(method_27);
			list_7.AddRange(list_1);
			list_9.AddRange(list_2);
			list_0 = method_25(ienumerable_0);
			if (wpfcamCanvas_.DataModel.DrawingObjects.Count > 0)
			{
				this.list_1.ForEach((NestingShapeGroup nestingShapeGroup2) =>
				{
					list_0.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == nestingShapeGroup2.Shapes[0].Id);
				});
			}
			if (ienumerable_0.Count() == 0)
			{
				wpfcamCanvas_.DataModel.DeselectedAllShapes();
				wpfcamCanvas_.CurrentSheetName = method_23(wpfcamCanvas_);
				int_4++;
				break;
			}
		}
		return new List<CAMShapeTool>();
	}

	private List<CAMShapeTool> method_30(ref WPFCamCanvas wpfcamCanvas_0, ref IEnumerable<CAMShapeTool> ienumerable_0, out List<Class1763> list_10, out List<CAMShapeTool> list_11)
	{
		List<CAMShapeTool> list = ienumerable_0.ToList();
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		list_10 = new List<Class1763>();
		list_11 = new List<CAMShapeTool>();
		list_1.Clear();
		List<CAMShapeTool> list3 = method_26(wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>());
		for (int i = 0; i < list3.Count; i++)
		{
			CAMShapeTool camshapeTool_0 = list3[i];
			int num = Enumerable.Count(list, (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
			if (num == 0)
			{
				break;
			}
			bool flag = false;
			int int_0 = Enumerable.Count(list_9, (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
			if (int_0 > num)
			{
				int_0 = num;
				flag = true;
			}
			if (int_0 > 0)
			{
				list_11.AddRange(list_9.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id).Take(int_0));
				list2.AddRange(list_9.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id).Take(int_0));
				List<CAMShapeTool> list4 = list.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id).ToList();
				list.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
				list4.RemoveRange(0, int_0);
				list.AddRange(list4);
				if (flag)
				{
					break;
				}
				num -= int_0;
			}
			List<Class1763> list5 = smethod_15(list_7, camshapeTool_0);
			list5.ForEach((Class1763 class1763_0) =>
			{
				class1763_0.List_0.ForEach((Class1764 class1764_0) =>
				{
					class1764_0.List_0.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						if (cAMShapeTool.Id == camshapeTool_0.Id)
						{
							int_0++;
						}
					});
				});
			});
			foreach (Class1763 item in list5)
			{
				Class1763 @class = new Class1763();
				foreach (Class1764 item2 in item.List_0)
				{
					Class1764 class2 = new Class1764();
					for (int num2 = 0; num2 < item2.List_0.Count; num2++)
					{
						CAMShapeTool camshapeTool_1 = item2.List_0[num2];
						if (Enumerable.Count(list, (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id) == 0)
						{
							break;
						}
						class2.method_1(camshapeTool_1);
						list.Remove(list.First((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id));
						list2.Add(camshapeTool_1);
						if (camshapeTool_1.Id == camshapeTool_0.Id)
						{
							num--;
						}
						if (num == 0 && num2 < item2.List_0.Count - 1 && item2.List_0[num2 + 1].Id == camshapeTool_0.Id)
						{
							flag = true;
							break;
						}
					}
					if (class2.List_0.Count > 0)
					{
						@class.method_1(class2);
					}
					if (!flag)
					{
						flag = num == 0;
					}
					if (flag)
					{
						break;
					}
				}
				if (@class.List_0.Count > 0)
				{
					list_10.Add(@class);
				}
				if (flag)
				{
					break;
				}
			}
			method_31(wpfcamCanvas_0, list2, camshapeTool_0, list, double_6 * 2.0);
			list_1.Add(list_0.First((NestingShapeGroup nestingShapeGroup_0) => nestingShapeGroup_0.Shapes[0].Id == camshapeTool_0.Id));
			if (flag)
			{
				break;
			}
		}
		ienumerable_0 = list;
		return list2;
	}

	private void method_31(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_11, double double_14)
	{
		if (list_10.Count == 0)
		{
			return;
		}
		camshapeTool_0 = camshapeTool_0.Clone() as CAMShapeTool;
		camshapeTool_0.RotateShape(0.0 - camshapeTool_0.RotationAngle, camshapeTool_0.BoundingBoxCenter);
		camshapeTool_0.UpdateMeasurements();
		camshapeTool_0.Rotation = 0;
		smethod_7(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
		int num = 0;
		List<CAMShapeTool> list = list_10.Where((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id).ToList();
		List<CAMShapeTool> list2 = method_25(list_11);
		list2.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id);
		while (num < list.Count)
		{
			list2.Insert(0, camshapeTool_0);
			NestingShapeGroup nestingShapeGroup = method_9(list2.ToList(), double_14, list_11);
			if (nestingShapeGroup.Shapes.Count < 2)
			{
				break;
			}
			List<CAMShapeTool> list_12 = new List<CAMShapeTool>();
			nestingShapeGroup.Shapes.Skip(1).ToList().ForEach((CAMShapeTool cAMShapeTool2) =>
			{
				list_12.Add(cAMShapeTool2.Clone() as CAMShapeTool);
			});
			NestingShapeGroup nestingShapeGroup2 = new NestingShapeGroup(list_12, double_14);
			smethod_4(list_11, nestingShapeGroup2);
			int num2 = nestingShapeGroup2.PossibleQuantity;
			if (num2 == 0)
			{
				break;
			}
			for (int num3 = num; num3 < list.Count; num3++)
			{
				CAMShapeTool cAMShapeTool = list[num3];
				List<CAMShapeTool> list_13 = new List<CAMShapeTool>();
				nestingShapeGroup.Shapes.ForEach((CAMShapeTool cAMShapeTool2) =>
				{
					list_13.Add(cAMShapeTool2.Clone() as CAMShapeTool);
				});
				smethod_13(list_13, cAMShapeTool.RotationAngle, wpfcamCanvas_0);
				method_16(ref list_13, cAMShapeTool.BoundingBoxCenter);
				list_13.RemoveAt(0);
				list_10.AddRange(list_13);
				foreach (CAMShapeTool camshapeTool_1 in list_13)
				{
					list_11.Remove(list_11.First((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_1.Id));
				}
				num2--;
				num++;
				if (num3 == list.Count - 1 || num2 == 0)
				{
					break;
				}
			}
			list2 = method_25(list_11);
			list2.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id);
		}
	}

	private static List<Class1763> smethod_15(List<Class1763> list_10, CAMShapeTool camshapeTool_0)
	{
		List<Class1763> list = new List<Class1763>();
		return list_10.Where((Class1763 class1763_0) => class1763_0.List_0[0].List_0[0].Id == camshapeTool_0.Id).ToList();
	}

	private void method_32(ref NestingShapeGroup nestingShapeGroup_0, WPFCamCanvas wpfcamCanvas_0, ref int int_6)
	{
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		if (currentSheetReplicateCount > int_6)
		{
			return;
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		nestingShapeGroup_0.Shapes.ForEach(list.Add);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list[i];
			CAMShapeTool cAMShapeTool2 = method_34(cAMShapeTool);
			cAMShapeTool2.Move(cAMShapeTool.BoundingBoxCenter - cAMShapeTool2.BoundingBoxCenter);
			cAMShapeTool2.UpdateMeasurements();
			list2.Add(cAMShapeTool2);
		}
		CAMShapeTool camshapeTool_ = list2.First().Clone() as CAMShapeTool;
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		List<CAMShapeTool> list_ = method_36(camshapeTool_);
		smethod_12(ref list_, SheetRectangle);
		List<CAMShapeTool> list4 = list_.ToList();
		int_6 = nestingShapeGroup_0.PossibleQuantity;
		list3 = new List<CAMShapeTool>();
		bool flag = true;
		CAMShapeTool camshapeTool_2 = new CAMShapeTool();
		CAMShapeTool[] array = new CAMShapeTool[list4.Count];
		RectangleF rectangleF_0 = default;
		while (flag)
		{
			List<CAMShapeTool> list5 = new List<CAMShapeTool>();
			for (int j = 0; j < list4.Count; j++)
			{
				method_1(wpfcamCanvas_0);
				CAMShapeTool camshapeTool_3 = list4[j].Clone() as CAMShapeTool;
				if (list3.Count == 0)
				{
					smethod_10(camshapeTool_3, 0.0, 0.0);
				}
				else if (array[j] != null)
				{
					smethod_5(ref camshapeTool_3, ref array[j]);
				}
				else
				{
					smethod_5(ref camshapeTool_3, ref camshapeTool_2);
				}
				smethod_7(ref camshapeTool_3, camshapeTool_3.DistanceOffset);
				if (!method_21(this.list_4, camshapeTool_3, 0))
				{
					array[j] = camshapeTool_3;
					continue;
				}
				smethod_7(ref camshapeTool_3, camshapeTool_3.DistanceOffset);
				list5.Add(camshapeTool_3);
				array[j] = camshapeTool_3;
			}
			if (!(flag = list5.Count > 0))
			{
				continue;
			}
			CAMShapeTool cAMShapeTool3 = (from cAMShapeTool12 in list5
				orderby cAMShapeTool12.CenterOfGravityPoint.XWhole, cAMShapeTool12.CenterOfGravityPoint.YWhole
				select cAMShapeTool12).First();
			camshapeTool_2 = cAMShapeTool3;
			List<CAMShapeTool> list_2 = new List<CAMShapeTool>();
			list2.ForEach((CAMShapeTool cAMShapeTool12) =>
			{
				list_2.Add(cAMShapeTool12.Clone() as CAMShapeTool);
			});
			List<CAMShapeTool> list_3 = new List<CAMShapeTool>();
			list.ForEach((CAMShapeTool cAMShapeTool12) =>
			{
				list_3.Add(cAMShapeTool12.Clone() as CAMShapeTool);
			});
			int num = cAMShapeTool3.Rotation - list_2[0].Rotation;
			if (num < 0)
			{
				num = 4 + num;
			}
			if (num != 0)
			{
				RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list2);
				UnitPoint referencePoint = new UnitPoint(boundingRectangleLightCached.Left + boundingRectangleLightCached.Width / 2.0, boundingRectangleLightCached.Top + boundingRectangleLightCached.Height / 2.0);
				for (int num2 = 0; num2 < list_2.Count; num2++)
				{
					CAMShapeTool cAMShapeTool4 = list_2[num2];
					cAMShapeTool4.RotateShape(num * 90, referencePoint);
					cAMShapeTool4.Rotation += num;
					if (cAMShapeTool4.Rotation > 4)
					{
						cAMShapeTool4.Rotation -= 4;
					}
					CAMShapeTool cAMShapeTool5 = list_3[num2];
					cAMShapeTool5.RotateShape(num * 90, referencePoint);
					cAMShapeTool5.Rotation += num;
					if (cAMShapeTool5.Rotation > 4)
					{
						cAMShapeTool5.Rotation -= 4;
					}
				}
			}
			CAMShapeTool cAMShapeTool6 = list_2.First();
			UnitPoint offSet = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - cAMShapeTool6.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - cAMShapeTool6.CurrentLocation.Top);
			for (int num3 = 0; num3 < list_2.Count; num3++)
			{
				CAMShapeTool cAMShapeTool7 = list_2[num3];
				cAMShapeTool7.Move(offSet);
				cAMShapeTool7.UpdateMeasurements();
				CAMShapeTool cAMShapeTool8 = list_3[num3];
				cAMShapeTool8.Move(cAMShapeTool7.BoundingBoxCenter - cAMShapeTool8.BoundingBoxCenter);
				cAMShapeTool8.UpdateMeasurements();
			}
			List<CAMShapeTool> list_4 = new List<CAMShapeTool>();
			RectangleLight boundingRectangleLightCached2 = RectangleHelper.GetBoundingRectangleLightCached(list_4);
			double num4 = ((boundingRectangleLightCached2.Left == double_2) ? 0.0 : boundingRectangleLightCached2.Left);
			ref RectangleF reference = ref rectangleF_0;
			reference = new RectangleF(num4, boundingRectangleLightCached2.Top, boundingRectangleLightCached2.Width + double_6, SheetRectangle.Bottom - boundingRectangleLightCached2.Top);
			for (int num5 = 0; num5 < list_2.Count; num5++)
			{
				CAMShapeTool cAMShapeTool9 = list_2[num5];
				CAMShapeTool camshapeTool_4 = list_3[num5];
				if (!rectangleF_0.Contains(camshapeTool_4.CurrentLocation))
				{
					continue;
				}
				bool flag2 = false;
				for (int num6 = 0; num6 < this.list_4.Count; num6++)
				{
					CAMShapeTool cAMShapeTool10 = this.list_4[num6];
					ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool10.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool9.CAMShapeParam.ClosedShapeOuterLayer);
					if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					list3.Add(cAMShapeTool9);
					smethod_7(ref camshapeTool_4, camshapeTool_4.DistanceOffset);
					list_4.Add(camshapeTool_4);
				}
			}
			if (list_4.Count == 0)
			{
				CAMShapeTool cAMShapeTool11 = method_35(cAMShapeTool3);
				cAMShapeTool11.Move(cAMShapeTool3.BoundingBoxCenter - cAMShapeTool11.BoundingBoxCenter);
				cAMShapeTool11.UpdateMeasurements();
				method_2(wpfcamCanvas_0, cAMShapeTool11);
				method_27(cAMShapeTool11);
				list_9.Add(cAMShapeTool11);
				int_6 -= currentSheetReplicateCount;
				if (int_6 >= currentSheetReplicateCount)
				{
					list3.Add(cAMShapeTool3);
					continue;
				}
				break;
			}
			bool bool_0 = rectangleF_0.Height > cAMShapeTool3.CurrentLocation.Height;
			if (bool_0)
			{
				Parallel.ForEach(this.list_4, (CAMShapeTool cAMShapeTool12, ParallelLoopState parallelLoopState_0) =>
				{
					if (rectangleF_0.IntersectsWith(cAMShapeTool12.CurrentLocation))
					{
						bool_0 = false;
						parallelLoopState_0.Stop();
					}
				});
				if (bool_0)
				{
					SizeF sizeF_ = default;
					list_4 = smethod_0(list_4, int_6, rectangleF_0, wpfcamCanvas_0, out sizeF_);
					if (method_11(ref wpfcamCanvas_0, ref list_4, ref int_6, rectangleF_0, sizeF_))
					{
						if (int_6 <= 0)
						{
							break;
						}
						continue;
					}
					bool_0 = false;
				}
			}
			if (bool_0)
			{
				continue;
			}
			foreach (CAMShapeTool item in list_4)
			{
				method_2(wpfcamCanvas_0, item);
				method_27(item);
				list_9.Add(item);
				if (int_6 >= currentSheetReplicateCount)
				{
					int_6 -= currentSheetReplicateCount;
				}
				else
				{
					int_6 = 0;
				}
				if (int_6 < currentSheetReplicateCount)
				{
					break;
				}
			}
			if (int_6 >= currentSheetReplicateCount)
			{
				continue;
			}
			break;
		}
	}

	private void method_33(WPFCamCanvas wpfcamCanvas_0, ref IEnumerable<CAMShapeTool> ienumerable_0, double double_14)
	{
		if (wpfcamCanvas_0.DataModel.DrawingObjects.Count == 0)
		{
			return;
		}
		CAMShapeTool camshapeTool_0 = list_4.Last().Clone() as CAMShapeTool;
		if (camshapeTool_0 == null || camshapeTool_0.Id != this.list_1.Last().Shapes[0].Id)
		{
			return;
		}
		camshapeTool_0.RotateShape(0.0 - camshapeTool_0.RotationAngle, camshapeTool_0.BoundingBoxCenter);
		camshapeTool_0.UpdateMeasurements();
		camshapeTool_0.Rotation = 0;
		smethod_7(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
		int num = 0;
		List<CAMShapeTool> list = list_4.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id).ToList();
		List<CAMShapeTool> list2 = method_25(ienumerable_0);
		list2.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
		while (num < list.Count)
		{
			list2.Insert(0, camshapeTool_0);
			NestingShapeGroup nestingShapeGroup = method_9(list2.ToList(), double_14, ienumerable_0);
			if (nestingShapeGroup.Shapes.Count < 2)
			{
				break;
			}
			List<CAMShapeTool> list_0 = new List<CAMShapeTool>();
			nestingShapeGroup.Shapes.Skip(1).ToList().ForEach((CAMShapeTool cAMShapeTool) =>
			{
				list_0.Add(cAMShapeTool.Clone() as CAMShapeTool);
			});
			NestingShapeGroup nestingShapeGroup2 = new NestingShapeGroup(list_0, double_14);
			smethod_4(ienumerable_0, nestingShapeGroup2);
			int num2 = (nestingShapeGroup2.PossibleQuantity = Math.Floor(nestingShapeGroup2.PossibleQuantity.ConvertToSingleSafe() / wpfcamCanvas_0.CurrentSheetReplicateCount.ConvertToSingleSafe()).ConvertToInt32Safe());
			if (num2 == 0)
			{
				break;
			}
			int num4 = num2;
			for (int num5 = num; num5 < list.Count; num5++)
			{
				CAMShapeTool shape = list[num5];
				List<CAMShapeTool> list_1 = new List<CAMShapeTool>();
				nestingShapeGroup.Shapes.ForEach((CAMShapeTool cAMShapeTool) =>
				{
					list_1.Add(cAMShapeTool.Clone() as CAMShapeTool);
				});
				smethod_13(list_1, shape.RotationAngle, wpfcamCanvas_0);
				IEnumerable<CAMShapeTool> enumerable = wpfcamCanvas_0.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => !string.Equals(idrawObject_0.Id, shape.Id)).Cast<CAMShapeTool>();
				bool flag = false;
				foreach (CAMShapeTool item in enumerable)
				{
					if (shape.BoundingArea < item.BoundingArea)
					{
						continue;
					}
					foreach (CloseShapeTool closedShapeInnerObject in shape.CAMShapeParam.ClosedShapeInnerObjects)
					{
						if (!(closedShapeInnerObject.BoundingArea < item.BoundingArea) && closedShapeInnerObject.BoundingBox.Contains(item.BoundingBox))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
				if (flag)
				{
					num++;
					continue;
				}
				method_16(ref list_1, shape.BoundingBoxCenter);
				list_1.RemoveAt(0);
				method_3(wpfcamCanvas_0, list_1);
				num2--;
				num++;
				if (num5 == list.Count - 1 || num2 == 0)
				{
					break;
				}
			}
			wpfcamCanvas_0.DoInvalidate();
			int num6 = (num4 - num2) * wpfcamCanvas_0.CurrentSheetReplicateCount;
			num2 = nestingShapeGroup2.PossibleQuantity - num6;
			method_13(num2, nestingShapeGroup2, ref ienumerable_0);
			list2 = method_25(ienumerable_0);
			list2.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
		}
	}

	private CAMShapeTool method_34(CAMShapeTool camshapeTool_0)
	{
		return list_2.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id).First((CAMShapeTool cAMShapeTool) => cAMShapeTool.Rotation == camshapeTool_0.Rotation).Clone() as CAMShapeTool;
	}

	private CAMShapeTool method_35(CAMShapeTool camshapeTool_0)
	{
		return list_3.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id).First((CAMShapeTool cAMShapeTool) => cAMShapeTool.Rotation == camshapeTool_0.Rotation).Clone() as CAMShapeTool;
	}

	private List<CAMShapeTool> method_36(CAMShapeTool camshapeTool_0)
	{
		return list_2.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id).ToList();
	}

	private List<CAMShapeTool> method_37(CAMShapeTool camshapeTool_0)
	{
		return list_3.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id).ToList();
	}

	private List<CAMShapeTool> method_38(List<CAMShapeTool> list_10, List<CAMShapeTool> list_11, double double_14, double double_15)
	{
		List<List<CAMShapeTool>> list = new List<List<CAMShapeTool>>();
		RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_10);
		UnitPoint unitPoint = new UnitPoint(boundingRectangleCached.Width / 2.0, boundingRectangleCached.Height / 2.0);
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				UnitPoint unitPoint_ = new UnitPoint((double)i * double_15 + unitPoint.XWhole, (double)j * double_14 + unitPoint.YWhole);
				List<CAMShapeTool> list_12 = new List<CAMShapeTool>();
				list_10.ForEach((CAMShapeTool cAMShapeTool3) =>
				{
					list_12.Add(cAMShapeTool3.Clone() as CAMShapeTool);
				});
				method_16(ref list_12, unitPoint_);
				list.Add(list_12);
			}
		}
		List<CAMShapeTool> list2 = method_26(list_11);
		list2.RemoveAll((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.BoundingArea > list_10[0].BoundingArea);
		list2.RemoveAll((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Id == list_10[0].Id);
		RectangleF boundingRectangleCached2 = RectangleHelper.GetBoundingRectangleCached(list[4]);
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		list.ForEach(list3.AddRange);
		List<CAMShapeTool> list4 = new List<CAMShapeTool>();
		list4.AddRange(list[4]);
		double double_16 = 0.0;
		list[4].ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			double_16 += cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.BoundingArea;
		});
		double num = boundingRectangleCached2.Area() - double_16;
		foreach (CAMShapeTool camshapeTool_0 in list2)
		{
			CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
			if (cAMShapeTool.BoundingArea > num)
			{
				continue;
			}
			List<CAMShapeTool> source = method_37(cAMShapeTool);
			List<CAMShapeTool> list5 = method_36(cAMShapeTool);
			bool flag = true;
			int num2 = Enumerable.Count(list_11, (CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Id == camshapeTool_0.Id);
			while (flag)
			{
				List<CAMShapeTool> list6 = new List<CAMShapeTool>();
				for (int num3 = 0; num3 < list5.Count; num3++)
				{
					CAMShapeTool cAMShapeTool2;
					if (list6.Count <= num3)
					{
						cAMShapeTool2 = list5[num3].Clone() as CAMShapeTool;
						smethod_10(cAMShapeTool2, boundingRectangleCached2.Left, boundingRectangleCached2.Top);
					}
					else
					{
						cAMShapeTool2 = list6[num3].Clone() as CAMShapeTool;
					}
					if (method_39(list3, cAMShapeTool2, 0, boundingRectangleCached2))
					{
						if (list6.Count <= num3)
						{
							list6.Add(cAMShapeTool2);
						}
						else
						{
							list6[num3] = cAMShapeTool2;
						}
					}
				}
				if (flag = list6.Count > 0)
				{
					CAMShapeTool camshapeTool_1 = (from cAMShapeTool3 in list6
						orderby cAMShapeTool3.CenterOfGravityPoint.XWhole, cAMShapeTool3.CenterOfGravityPoint.YWhole
						select cAMShapeTool3).First();
					cAMShapeTool = source.First((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Rotation == camshapeTool_1.Rotation).Clone() as CAMShapeTool;
					UnitPoint unitPoint_2 = camshapeTool_1.CenterOfGravityPoint - cAMShapeTool.CenterOfGravityPoint;
					smethod_7(ref cAMShapeTool, unitPoint_2);
					list4.Add(cAMShapeTool);
					list3.Add(cAMShapeTool);
					num2--;
					num -= cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BoundingArea;
					if (num2 == 0)
					{
						break;
					}
				}
			}
		}
		return list4;
	}

	private bool method_39(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_6, RectangleF rectangleF_2)
	{
		if (int_6 == -1)
		{
			int_6 = 0;
		}
		int num = int_6;
		while (true)
		{
			if (num < ilist_0.Count)
			{
				CAMShapeTool cAMShapeTool = ilist_0[num];
				if (cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
				{
					ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
					if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
					{
						while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
						{
							smethod_11(camshapeTool_0, shapeIntersectionResult.VerticalDistance, double_9);
							if (!NestingHelper.IsShapeInsideSheet(ref rectangleF_2, camshapeTool_0))
							{
								double double_ = camshapeTool_0.CurrentLocation.Left + double_8;
								smethod_10(camshapeTool_0, double_, rectangleF_2.Location.Y);
							}
							if (camshapeTool_0.CurrentLocation.Right <= rectangleF_2.Right)
							{
								if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide)
								{
									method_41(ref camshapeTool_0, cAMShapeTool);
								}
								shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
								continue;
							}
							return false;
						}
						num = -1;
					}
					else
					{
						if (!NestingHelper.IsShapeInsideSheet(ref rectangleF_2, camshapeTool_0))
						{
							double double_2 = camshapeTool_0.CurrentLocation.Left + double_8;
							smethod_10(camshapeTool_0, double_2, rectangleF_2.Location.Y);
							num = -1;
						}
						if (!(camshapeTool_0.CurrentLocation.Right <= rectangleF_2.Right))
						{
							break;
						}
					}
				}
				num++;
				continue;
			}
			if (!NestingHelper.IsShapeInsideSheet(ref rectangleF_2, camshapeTool_0))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private void method_40(ref CAMShapeTool camshapeTool_0)
	{
		foreach (Class1763 item in list_7)
		{
			if (!item.RectangleF_0.IntersectsWith(camshapeTool_0.CurrentLocation))
			{
				continue;
			}
			LineParameter lineParameter_ = new LineParameter(new UnitPoint(SheetRectangle.Left, camshapeTool_0.CurrentLocation.Top + 1.0), new UnitPoint(SheetRectangle.Right, camshapeTool_0.CurrentLocation.Top + 1.0));
			camshapeTool_0.UpdateMeasurementsAndLocation();
			List<UnitPoint> lineShapeIntersectingPoints = GetLineShapeIntersectingPoints(camshapeTool_0, lineParameter_);
			if (lineShapeIntersectingPoints.Count == 0)
			{
				break;
			}
			UnitPoint unitPoint = lineShapeIntersectingPoints.OrderBy((UnitPoint unitPoint_1) => unitPoint_1.YWhole).First();
			List<UnitPoint> list = new List<UnitPoint>();
			List<CAMShapeTool> list2 = item.List_0.Last().List_0;
			LineParameter lineParameter_2 = new LineParameter(new UnitPoint(unitPoint.XWhole, unitPoint.YWhole), new UnitPoint(unitPoint.XWhole, SheetRectangle.Bottom));
			foreach (CAMShapeTool item2 in list2)
			{
				list.AddRange(GetLineShapeIntersectingPoints(item2, lineParameter_2));
			}
			if (list.Count == 0)
			{
				lineParameter_2 = new LineParameter(new UnitPoint(camshapeTool_0.CurrentLocation.Left, camshapeTool_0.CurrentLocation.Top), new UnitPoint(camshapeTool_0.CurrentLocation.Left, SheetRectangle.Bottom));
				foreach (CAMShapeTool item3 in list2)
				{
					list.AddRange(GetLineShapeIntersectingPoints(item3, lineParameter_2));
				}
				if (list.Count == 0)
				{
					lineParameter_2 = new LineParameter(new UnitPoint(camshapeTool_0.CurrentLocation.Left, camshapeTool_0.CurrentLocation.Top), new UnitPoint(camshapeTool_0.CurrentLocation.Left, SheetRectangle.Bottom));
					foreach (CAMShapeTool item4 in list2)
					{
						list.AddRange(GetLineShapeIntersectingPoints(item4, lineParameter_2));
					}
					if (list.Count == 0)
					{
						continue;
					}
				}
			}
			double yWhole = list.OrderByDescending((UnitPoint unitPoint_1) => unitPoint_1.YWhole).First().YWhole;
			if (yWhole > camshapeTool_0.CurrentLocation.Top)
			{
				smethod_10(camshapeTool_0, camshapeTool_0.CurrentLocation.Left, yWhole);
			}
			if (camshapeTool_0.CurrentLocation.Bottom > SheetRectangle.Bottom)
			{
				smethod_10(camshapeTool_0, camshapeTool_0.CurrentLocation.Left + double_8, SheetRectangle.Top);
			}
		}
	}

	private void method_41(ref CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
	{
		RectangleF boundingBox = camshapeTool_1.BoundingBox;
		if (!boundingBox.IntersectsWith(camshapeTool_0.CurrentLocation))
		{
			return;
		}
		LineParameter lineParameter_ = new LineParameter(new UnitPoint(SheetRectangle.Left, camshapeTool_0.CurrentLocation.Top + 1.0), new UnitPoint(SheetRectangle.Right, camshapeTool_0.CurrentLocation.Top + 1.0));
		List<UnitPoint> lineShapeIntersectingPoints = GetLineShapeIntersectingPoints(camshapeTool_0, lineParameter_);
		if (lineShapeIntersectingPoints.Count == 0)
		{
			return;
		}
		UnitPoint unitPoint = lineShapeIntersectingPoints.OrderBy((UnitPoint unitPoint_1) => unitPoint_1.YWhole).First();
		List<UnitPoint> list = new List<UnitPoint>();
		LineParameter lineParameter_2 = new LineParameter(new UnitPoint(unitPoint.XWhole, unitPoint.YWhole), new UnitPoint(unitPoint.XWhole, boundingBox.Bottom));
		list.AddRange(GetLineShapeIntersectingPoints(camshapeTool_1, lineParameter_2));
		if (list.Count == 0)
		{
			lineParameter_2 = new LineParameter(new UnitPoint(camshapeTool_0.CurrentLocation.Left, camshapeTool_0.CurrentLocation.Top), new UnitPoint(camshapeTool_0.CurrentLocation.Left, boundingBox.Bottom));
			list.AddRange(GetLineShapeIntersectingPoints(camshapeTool_1, lineParameter_2));
			if (list.Count == 0)
			{
				lineParameter_2 = new LineParameter(new UnitPoint(camshapeTool_0.CurrentLocation.Left, camshapeTool_0.CurrentLocation.Top), new UnitPoint(camshapeTool_0.CurrentLocation.Left, boundingBox.Bottom));
				list.AddRange(GetLineShapeIntersectingPoints(camshapeTool_1, lineParameter_2));
				if (list.Count == 0)
				{
					return;
				}
			}
		}
		double yWhole = list.OrderByDescending((UnitPoint unitPoint_1) => unitPoint_1.YWhole).First().YWhole;
		if (yWhole > camshapeTool_0.CurrentLocation.Top)
		{
			smethod_10(camshapeTool_0, camshapeTool_0.CurrentLocation.Left, yWhole);
		}
		if (camshapeTool_0.CurrentLocation.Bottom > SheetRectangle.Bottom)
		{
			smethod_10(camshapeTool_0, camshapeTool_0.CurrentLocation.Left + double_8, SheetRectangle.Top);
		}
	}

	private void method_42(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10, double double_14, double double_15)
	{
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		for (int i = 0; i < list_8.Count; i++)
		{
			List<Class1764> list = list_8[i].List_0;
			int num = 0;
			while (num < list.Count)
			{
				Class1764 @class = list[num];
				int count = @class.List_0.Count;
				SizeF sizeF = smethod_2(@class.List_0, wpfcamCanvas_0);
				double_14 = sizeF.Height;
				double_15 = sizeF.Width;
				List<CAMShapeTool> list2;
				if (i != 0)
				{
					list2 = ((i != list_8.Count - 1) ? method_45(currentSheetReplicateCount, @class.List_0, list_10, double_14, double_15, (Enum17)2, list_8.Count == 1) : method_45(currentSheetReplicateCount, @class.List_0, list_10, double_14, double_15, (Enum17)1, list_8.Count == 1));
				}
				else
				{
					list2 = method_45(currentSheetReplicateCount, @class.List_0, list_10, double_14, double_15, (Enum17)0, list_8.Count == 1);
				}
				if (list2.Count > @class.List_0.Count)
				{
					List<CAMShapeTool> list3 = list2.Skip(@class.List_0.Count).ToList();
					int num2 = -1;
					List<CAMShapeTool> list4 = list3.Distinct(new CAMShapeIDComparer()).ToList();
					using (List<CAMShapeTool>.Enumerator enumerator = list4.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Func<CAMShapeTool, bool> func = null;
							Func<CAMShapeTool, bool> func2 = null;
							CAMShapeTool camshapeTool_0 = enumerator.Current;
							func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
							int num3 = Enumerable.Count(list_10, func);
							int num4 = num3;
							func2 = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
							num3 = num4 / Enumerable.Count(list3, func2);
							if (num2 == -1 || num2 > num3)
							{
								num2 = num3;
							}
						}
					}
					if (num2 > list.Count - num)
					{
						num2 = list.Count - num;
					}
					while (num2 > 0)
					{
						Class1764 class2 = list[num];
						RectangleF rectangleF = class2.RectangleF_0;
						RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list2);
						UnitPoint unitPoint_ = new UnitPoint(rectangleF.Left - boundingRectangleCached.Left, rectangleF.Top - boundingRectangleCached.Top);
						if (list[num].List_0.Count != count)
						{
							break;
						}
						foreach (CAMShapeTool item in list3)
						{
							CAMShapeTool camshapeTool_1 = item.Clone() as CAMShapeTool;
							int num5 = list_10.FindIndex((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id);
							if (num5 != -1)
							{
								smethod_7(ref camshapeTool_1, unitPoint_);
								method_2(wpfcamCanvas_0, camshapeTool_1);
								list_10.RemoveRange(num5, currentSheetReplicateCount);
								list[num].method_1(camshapeTool_1);
								list_4.Add(camshapeTool_1);
								wpfcamCanvas_0.DoInvalidate();
							}
						}
						num++;
						num2--;
						if (num2 == 0)
						{
							break;
						}
					}
					if (list_10.Count == 0)
					{
						return;
					}
					continue;
				}
				if (i > 0 && i < list_8.Count - 1)
				{
					i = list_8.Count - 2;
				}
				break;
			}
		}
	}

	private void method_43(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10, double double_14, double double_15)
	{
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		for (int i = 0; i < list_8.Count; i++)
		{
			List<Class1764> list = list_8[i].List_0;
			int num = 0;
			while (num < list.Count)
			{
				Class1764 @class = list[num];
				int count = @class.List_0.Count;
				SizeF sizeF = smethod_2(@class.List_0, wpfcamCanvas_0);
				double_14 = sizeF.Height;
				double_15 = sizeF.Width;
				List<CAMShapeTool> list2;
				if (i == 0)
				{
					list2 = method_45(currentSheetReplicateCount, @class.List_0, list_10, double_14, double_15, (Enum17)0, list_8.Count == 1);
				}
				else if (i == list_8.Count - 1)
				{
					@class.List_0.AddRange(list_8[i - 1].List_0[num].List_0);
					list2 = method_45(currentSheetReplicateCount, @class.List_0, list_10, double_14, double_15, (Enum17)1, list_8.Count == 1);
				}
				else
				{
					list2 = method_45(currentSheetReplicateCount, @class.List_0, list_10, double_14, double_15, (Enum17)2, list_8.Count == 1);
				}
				if (list2.Count > @class.List_0.Count)
				{
					List<CAMShapeTool> list3 = list2.Skip(@class.List_0.Count).ToList();
					int num2 = -1;
					List<CAMShapeTool> list4 = list3.Distinct(new CAMShapeIDComparer()).ToList();
					using (List<CAMShapeTool>.Enumerator enumerator = list4.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Func<CAMShapeTool, bool> func = null;
							Func<CAMShapeTool, bool> func2 = null;
							CAMShapeTool camshapeTool_0 = enumerator.Current;
							func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
							int num3 = Enumerable.Count(list_10, func);
							int num4 = num3;
							func2 = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
							num3 = num4 / Enumerable.Count(list3, func2);
							if (num2 == -1 || num2 > num3)
							{
								num2 = num3;
							}
						}
					}
					if (num2 > list.Count - num)
					{
						num2 = list.Count - num;
					}
					while (num2 > 0)
					{
						Class1764 class2 = list[num];
						RectangleF rectangleF = class2.RectangleF_0;
						RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list2);
						UnitPoint unitPoint_ = new UnitPoint(rectangleF.Left - boundingRectangleCached.Left, rectangleF.Top - boundingRectangleCached.Top);
						if (list[num].List_0.Count != count)
						{
							break;
						}
						foreach (CAMShapeTool item in list3)
						{
							CAMShapeTool camshapeTool_1 = item.Clone() as CAMShapeTool;
							int num5 = list_10.FindIndex((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id);
							if (num5 != -1)
							{
								smethod_7(ref camshapeTool_1, unitPoint_);
								method_2(wpfcamCanvas_0, camshapeTool_1);
								list_10.RemoveRange(num5, currentSheetReplicateCount);
								list[num].method_1(camshapeTool_1);
								list_4.Add(camshapeTool_1);
							}
						}
						num++;
						num2--;
						if (num2 == 0)
						{
							break;
						}
					}
					if (list_10.Count == 0)
					{
						return;
					}
					continue;
				}
				if (i < list_8.Count - 1)
				{
					i = list_8.Count - 2;
				}
				break;
			}
		}
	}

	private void method_44(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10, double double_14, double double_15)
	{
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		for (int i = 0; i < list_8.Count; i++)
		{
			List<Class1764> list = list_8[i].List_0;
			int num = 0;
			while (num < list.Count)
			{
				Class1764 @class = list[num];
				int count = @class.List_0.Count;
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				list2.AddRange(@class.List_0);
				SizeF sizeF = smethod_2(@class.List_0, wpfcamCanvas_0);
				double_14 = sizeF.Height;
				double_15 = sizeF.Width;
				List<CAMShapeTool> list3;
				if (i == 0)
				{
					list3 = method_45(currentSheetReplicateCount, list2, list_10, double_14, double_15, (Enum17)0, list_8.Count == 1);
				}
				else if (i == list_8.Count - 1)
				{
					int count2 = list2.Count;
					list2.AddRange(list_8[i - 1].List_0[num].List_0);
					list3 = method_45(currentSheetReplicateCount, list2, list_10, double_14, double_15, (Enum17)1, list_8.Count == 1);
					list3.RemoveRange(count2, list_8[i - 1].List_0[num].List_0.Count);
					list2.RemoveRange(count2, list_8[i - 1].List_0[num].List_0.Count);
				}
				else
				{
					list3 = method_45(currentSheetReplicateCount, list2, list_10, double_14, double_15, (Enum17)2, list_8.Count == 1);
				}
				if (list3.Count > list2.Count)
				{
					List<CAMShapeTool> list4 = list3.Skip(list2.Count).ToList();
					int num2 = -1;
					List<CAMShapeTool> list5 = list4.Distinct(new CAMShapeIDComparer()).ToList();
					using (List<CAMShapeTool>.Enumerator enumerator = list5.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Func<CAMShapeTool, bool> func = null;
							Func<CAMShapeTool, bool> func2 = null;
							CAMShapeTool camshapeTool_0 = enumerator.Current;
							func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
							int num3 = Enumerable.Count(list_10, func);
							int num4 = num3;
							func2 = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
							num3 = num4 / Enumerable.Count(list4, func2);
							if (num2 == -1 || num2 > num3)
							{
								num2 = num3;
							}
						}
					}
					if (num2 > list.Count - num)
					{
						num2 = list.Count - num;
					}
					while (num2 > 0)
					{
						Class1764 class2 = list[num];
						RectangleF rectangleF = class2.RectangleF_0;
						RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list3);
						UnitPoint unitPoint_ = new UnitPoint(rectangleF.Left - boundingRectangleCached.Left, rectangleF.Top - boundingRectangleCached.Top);
						if (list[num].List_0.Count != count)
						{
							break;
						}
						foreach (CAMShapeTool item in list4)
						{
							CAMShapeTool camshapeTool_1 = item.Clone() as CAMShapeTool;
							int num5 = list_10.FindIndex((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id);
							if (num5 != -1)
							{
								smethod_7(ref camshapeTool_1, unitPoint_);
								if (SheetRectangle.Contains(camshapeTool_1.CurrentLocation))
								{
									method_2(wpfcamCanvas_0, camshapeTool_1);
									list_10.RemoveRange(num5, currentSheetReplicateCount);
									list[num].method_1(camshapeTool_1);
									list_4.Add(camshapeTool_1);
								}
							}
						}
						num++;
						num2--;
						if (num2 == 0)
						{
							break;
						}
					}
					if (list_10.Count == 0)
					{
						return;
					}
					continue;
				}
				if (i < list_8.Count - 1)
				{
					i = list_8.Count - 2;
				}
				break;
			}
		}
	}

	private List<CAMShapeTool> method_45(int int_6, List<CAMShapeTool> list_10, List<CAMShapeTool> list_11, double double_14, double double_15, Enum17 enum17_0, bool bool_0)
	{
		List<List<CAMShapeTool>> list = new List<List<CAMShapeTool>>();
		RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_10);
		UnitPoint unitPoint = new UnitPoint(boundingRectangleCached.Width / 2.0, boundingRectangleCached.Height / 2.0);
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				UnitPoint unitPoint_ = new UnitPoint((double)i * double_15 + unitPoint.XWhole, (double)j * double_14 + unitPoint.YWhole);
				List<CAMShapeTool> list_12 = new List<CAMShapeTool>();
				list_10.ForEach((CAMShapeTool cAMShapeTool4) =>
				{
					list_12.Add(cAMShapeTool4.Clone() as CAMShapeTool);
				});
				method_16(ref list_12, unitPoint_);
				list.Add(list_12);
			}
		}
		List<CAMShapeTool> list2 = method_26(list_11);
		list2.RemoveAll((CAMShapeTool cAMShapeTool4) => cAMShapeTool4.BoundingArea > list_10[0].BoundingArea);
		list2.RemoveAll((CAMShapeTool cAMShapeTool4) => cAMShapeTool4.Id == list_10[0].Id);
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		RectangleF rectangleF_;
		if (bool_0)
		{
			if (list_8[0].List_0.Count == 1)
			{
				list.RemoveRange(1, 8);
				list3 = list[0];
				RectangleF boundingRectangleCached2 = RectangleHelper.GetBoundingRectangleCached(list3);
				double left = boundingRectangleCached2.Left;
				double right = boundingRectangleCached2.Right;
				double top = boundingRectangleCached2.Top;
				double bottom = boundingRectangleCached2.Bottom;
				rectangleF_ = new RectangleF(left, top, right - left, bottom - top);
			}
			else
			{
				list.RemoveRange(3, 6);
				list3 = list[1];
				RectangleF boundingRectangleCached3 = RectangleHelper.GetBoundingRectangleCached(list[0]);
				RectangleF boundingRectangleCached4 = RectangleHelper.GetBoundingRectangleCached(list[2]);
				RectangleF boundingRectangleCached2 = RectangleHelper.GetBoundingRectangleCached(list[1]);
				double left = boundingRectangleCached2.Left;
				double right = boundingRectangleCached2.Right;
				double top = boundingRectangleCached2.Top;
				if (boundingRectangleCached3.Bottom > boundingRectangleCached2.Top)
				{
					top = boundingRectangleCached3.Bottom;
				}
				double bottom = boundingRectangleCached2.Bottom;
				if (boundingRectangleCached4.Top < boundingRectangleCached2.Bottom)
				{
					bottom = boundingRectangleCached4.Top;
				}
				if (left > right || !(top <= bottom))
				{
					return new List<CAMShapeTool>();
				}
				rectangleF_ = new RectangleF(left, top, right - left, bottom - top);
			}
		}
		else
		{
			switch (enum17_0)
			{
			default:
			{
				list3 = list[4];
				RectangleF boundingRectangleCached3 = RectangleHelper.GetBoundingRectangleCached(list[3]);
				RectangleF boundingRectangleCached4 = RectangleHelper.GetBoundingRectangleCached(list[5]);
				RectangleF boundingRectangleCached5 = RectangleHelper.GetBoundingRectangleCached(list[1]);
				RectangleF boundingRectangleCached6 = RectangleHelper.GetBoundingRectangleCached(list[7]);
				RectangleF boundingRectangleCached2 = RectangleHelper.GetBoundingRectangleCached(list[4]);
				double left = boundingRectangleCached2.Left;
				if (boundingRectangleCached5.Right > boundingRectangleCached2.Left)
				{
					left = boundingRectangleCached5.Right;
				}
				double right = boundingRectangleCached2.Right;
				if (boundingRectangleCached6.Left < boundingRectangleCached2.Right)
				{
					right = boundingRectangleCached6.Left;
				}
				double top = boundingRectangleCached2.Top;
				if (boundingRectangleCached3.Bottom > boundingRectangleCached2.Top)
				{
					top = boundingRectangleCached3.Bottom;
				}
				double bottom = boundingRectangleCached2.Bottom;
				if (boundingRectangleCached4.Top < boundingRectangleCached2.Bottom)
				{
					bottom = boundingRectangleCached4.Top;
				}
				if (!(left > right) && top <= bottom)
				{
					rectangleF_ = new RectangleF(left, top, right - left, bottom - top);
					break;
				}
				return new List<CAMShapeTool>();
			}
			case (Enum17)0:
			{
				list3 = list[1];
				RectangleF boundingRectangleCached3 = RectangleHelper.GetBoundingRectangleCached(list[0]);
				RectangleF boundingRectangleCached4 = RectangleHelper.GetBoundingRectangleCached(list[2]);
				RectangleF boundingRectangleCached6 = RectangleHelper.GetBoundingRectangleCached(list[4]);
				RectangleF boundingRectangleCached2 = RectangleHelper.GetBoundingRectangleCached(list[1]);
				double left = boundingRectangleCached2.Left;
				double right = boundingRectangleCached2.Right;
				if (boundingRectangleCached6.Left < boundingRectangleCached2.Right)
				{
					right = boundingRectangleCached6.Left;
				}
				double top = boundingRectangleCached2.Top;
				if (boundingRectangleCached3.Bottom > boundingRectangleCached2.Top)
				{
					top = boundingRectangleCached3.Bottom;
				}
				double bottom = boundingRectangleCached2.Bottom;
				if (boundingRectangleCached4.Top < boundingRectangleCached2.Bottom)
				{
					bottom = boundingRectangleCached4.Top;
				}
				if (!(left > right) && top <= bottom)
				{
					rectangleF_ = new RectangleF(left, top, right - left, bottom - top);
					break;
				}
				return new List<CAMShapeTool>();
			}
			case (Enum17)1:
			{
				list3 = list[7];
				RectangleF boundingRectangleCached3 = RectangleHelper.GetBoundingRectangleCached(list[6]);
				RectangleF boundingRectangleCached4 = RectangleHelper.GetBoundingRectangleCached(list[8]);
				RectangleF boundingRectangleCached5 = RectangleHelper.GetBoundingRectangleCached(list[4]);
				RectangleF boundingRectangleCached2 = RectangleHelper.GetBoundingRectangleCached(list[7]);
				double left = boundingRectangleCached2.Left;
				if (boundingRectangleCached5.Right > boundingRectangleCached2.Left)
				{
					left = boundingRectangleCached5.Right;
				}
				double right = boundingRectangleCached2.Right;
				double top = boundingRectangleCached2.Top;
				if (boundingRectangleCached3.Bottom > boundingRectangleCached2.Top)
				{
					top = boundingRectangleCached3.Bottom;
				}
				double bottom = boundingRectangleCached2.Bottom;
				if (boundingRectangleCached4.Top < boundingRectangleCached2.Bottom)
				{
					bottom = boundingRectangleCached4.Top;
				}
				if (!(left > right) && top <= bottom)
				{
					rectangleF_ = new RectangleF(left, top, right - left, bottom - top);
					break;
				}
				return new List<CAMShapeTool>();
			}
			}
		}
		List<CAMShapeTool> list4 = new List<CAMShapeTool>();
		list.ForEach(list4.AddRange);
		List<CAMShapeTool> list5 = new List<CAMShapeTool>();
		list5.AddRange(list3);
		double double_16 = 0.0;
		list3.ForEach((CAMShapeTool cAMShapeTool4) =>
		{
			double_16 += cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer.BoundingArea;
		});
		double num = Math.Abs(rectangleF_.Area() - double_16);
		foreach (CAMShapeTool camshapeTool_0 in list2)
		{
			CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BoundingArea > num)
			{
				continue;
			}
			List<CAMShapeTool> source = method_37(cAMShapeTool);
			List<CAMShapeTool> list_13 = method_36(cAMShapeTool);
			smethod_12(ref list_13, rectangleF_);
			bool flag = true;
			int num2 = Enumerable.Count(list_11, (CAMShapeTool cAMShapeTool4) => cAMShapeTool4.Id == camshapeTool_0.Id);
			num2 = Math.Floor(num2.ConvertToSingleSafe() / int_6.ConvertToSingleSafe()).ConvertToInt32Safe();
			CAMShapeTool cAMShapeTool2 = null;
			while (flag)
			{
				List<CAMShapeTool> list6 = new List<CAMShapeTool>();
				for (int num3 = 0; num3 < list_13.Count; num3++)
				{
					CAMShapeTool cAMShapeTool3;
					if (list6.Count <= num3)
					{
						cAMShapeTool3 = list_13[num3].Clone() as CAMShapeTool;
						smethod_10(cAMShapeTool3, rectangleF_.Left, rectangleF_.Top);
					}
					else
					{
						cAMShapeTool3 = list6[num3].Clone() as CAMShapeTool;
					}
					if (cAMShapeTool2 != null)
					{
						smethod_10(cAMShapeTool3, cAMShapeTool2.BoundingBox.X, cAMShapeTool2.BoundingBox.Y);
					}
					if (method_39(list4, cAMShapeTool3, 0, rectangleF_))
					{
						if (list6.Count <= num3)
						{
							list6.Add(cAMShapeTool3);
						}
						else
						{
							list6[num3] = cAMShapeTool3;
						}
					}
				}
				if (flag = list6.Count > 0)
				{
					CAMShapeTool camshapeTool_1 = (from cAMShapeTool4 in list6
						orderby cAMShapeTool4.CenterOfGravityPoint.XWhole, cAMShapeTool4.CenterOfGravityPoint.YWhole
						select cAMShapeTool4).First();
					cAMShapeTool = source.First((CAMShapeTool cAMShapeTool4) => cAMShapeTool4.Rotation == camshapeTool_1.Rotation).Clone() as CAMShapeTool;
					UnitPoint unitPoint_2 = camshapeTool_1.CenterOfGravityPoint - cAMShapeTool.CenterOfGravityPoint;
					smethod_7(ref cAMShapeTool, unitPoint_2);
					list5.Add(cAMShapeTool);
					list4.Add(cAMShapeTool);
					num2 -= int_6;
					num -= cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BoundingArea;
					cAMShapeTool2 = camshapeTool_1;
					if (num2 < int_6)
					{
						break;
					}
				}
			}
		}
		return list5;
	}

	private List<CAMShapeTool> method_46(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, double double_14, RectangleF rectangleF_2)
	{
		CAMShapeTool camshapeTool_2 = camshapeTool_0.Clone() as CAMShapeTool;
		List<CAMShapeTool> list = method_18(camshapeTool_2);
		CAMShapeTool camshapeTool_3 = ShapeHelperExtended.OffsetCamShape_Test(camshapeTool_2, double_14, out var _);
		List<CAMShapeTool> list2 = method_18(camshapeTool_3);
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		list3.Add(list2[2]);
		list3.Add(list2[3]);
		List<CAMShapeTool> list4 = list3;
		CAMShapeTool camshapeTool_4 = list4[0].Clone() as CAMShapeTool;
		SizeF sizeF = default;
		CAMShapeTool camshapeTool_5 = camshapeTool_0;
		CAMShapeTool camshapeTool_6 = camshapeTool_1;
		double num = PointHelper.Distance(new UnitPoint(0.0, 0.0), camshapeTool_5.CenterOfGravityPoint);
		double num2 = PointHelper.Distance(new UnitPoint(0.0, 0.0), camshapeTool_6.CenterOfGravityPoint);
		if (num > num2)
		{
			CAMShapeTool cAMShapeTool = camshapeTool_5;
			camshapeTool_5 = camshapeTool_6;
			camshapeTool_6 = cAMShapeTool;
		}
		smethod_7(ref camshapeTool_5, new UnitPoint(0.0 - camshapeTool_5.CurrentLocation.Left, 0.0 - camshapeTool_5.CurrentLocation.Top));
		smethod_7(ref camshapeTool_6, new UnitPoint(0.0 - camshapeTool_6.CurrentLocation.Left, 0.0 - camshapeTool_6.CurrentLocation.Top));
		List<CAMShapeTool> list5 = new List<CAMShapeTool>();
		list5.Add(camshapeTool_5);
		list5.Add(camshapeTool_6);
		List<CAMShapeTool> list_ = list5;
		ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_6.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_5.CAMShapeParam.ClosedShapeOuterLayer);
		while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			camshapeTool_6.MoveShape(new UnitPoint(0.0, 1.0));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_6.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_5.CAMShapeParam.ClosedShapeOuterLayer);
		}
		sizeF = smethod_2(list_, wpfcamCanvas_0);
		camshapeTool_4 = camshapeTool_6.Clone() as CAMShapeTool;
		CAMShapeTool camshapeTool_7 = camshapeTool_5.Clone() as CAMShapeTool;
		UnitPoint unitPoint = new UnitPoint(camshapeTool_5.CurrentLocation.Left - camshapeTool_6.CurrentLocation.Left, camshapeTool_5.CurrentLocation.Bottom - camshapeTool_6.CurrentLocation.Top);
		camshapeTool_6.MoveShape(unitPoint);
		manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_6.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_5.CAMShapeParam.ClosedShapeOuterLayer);
		while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			camshapeTool_6.MoveShape(new UnitPoint(0.0, -1.0));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_6.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_5.CAMShapeParam.ClosedShapeOuterLayer);
		}
		smethod_16(ref list_, ref camshapeTool_6, ref rectangleF_2, ref wpfcamCanvas_0, ref camshapeTool_4, ref camshapeTool_7, ref sizeF);
		smethod_7(ref camshapeTool_5, new UnitPoint(0.0 - camshapeTool_5.CurrentLocation.Left, 0.0 - camshapeTool_5.CurrentLocation.Top));
		smethod_7(ref camshapeTool_6, new UnitPoint(0.0 - camshapeTool_6.CurrentLocation.Left, 0.0 - camshapeTool_6.CurrentLocation.Top));
		smethod_7(ref camshapeTool_6, new UnitPoint(camshapeTool_5.CurrentLocation.Left - camshapeTool_6.CurrentLocation.Right, 0.0 - camshapeTool_6.CurrentLocation.Top));
		while (camshapeTool_6.CurrentLocation.Left < camshapeTool_5.CurrentLocation.Right)
		{
			if (method_22(camshapeTool_5.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_6.CAMShapeParam.ClosedShapeOuterLayer, 0))
			{
				SizeF sizeF2 = smethod_2(list_, wpfcamCanvas_0);
				if (sizeF.Width == 0.0)
				{
					sizeF = sizeF2;
					camshapeTool_4 = camshapeTool_6.Clone() as CAMShapeTool;
				}
				else
				{
					smethod_16(ref list_, ref camshapeTool_6, ref rectangleF_2, ref wpfcamCanvas_0, ref camshapeTool_4, ref camshapeTool_7, ref sizeF);
				}
			}
			unitPoint = new UnitPoint(1.0, camshapeTool_5.CurrentLocation.Top - camshapeTool_6.CurrentLocation.Top);
			camshapeTool_6.MoveShape(unitPoint);
		}
		camshapeTool_2 = list.Find((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Rotation == camshapeTool_7.Rotation);
		CAMShapeTool camshapeTool_8 = list.Find((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Rotation == camshapeTool_4.Rotation);
		UnitPoint unitPoint_ = new UnitPoint(camshapeTool_7.CenterOfGravityPoint - camshapeTool_2.CenterOfGravityPoint);
		UnitPoint unitPoint_2 = new UnitPoint(camshapeTool_4.CenterOfGravityPoint - camshapeTool_8.CenterOfGravityPoint);
		smethod_7(ref camshapeTool_2, unitPoint_);
		smethod_7(ref camshapeTool_8, unitPoint_2);
		List<CAMShapeTool> list6 = new List<CAMShapeTool>();
		list6.Add(camshapeTool_2);
		list6.Add(camshapeTool_8);
		List<CAMShapeTool> source = list6;
		source = source.OrderBy((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.CurrentLocation.Location.Y).ToList();
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(source);
		RectangleF currentLocation = source[0].CurrentLocation;
		double num3 = boundingRectangleLight.Width * boundingRectangleLight.Height;
		double num4 = currentLocation.Width * 2.0 * currentLocation.Height;
		List<CAMShapeTool> list7 = new List<CAMShapeTool>();
		list7.Add(source[0]);
		SizeF sizeF3 = smethod_2(list7, wpfcamCanvas_0);
		num4 = ((!(sizeF3.Width < sizeF3.Height)) ? (currentLocation.Width * (currentLocation.Height + (sizeF3.Height - double_14 * 2.0))) : ((currentLocation.Width + (sizeF3.Width - double_14 * 2.0)) * currentLocation.Height));
		if (!(num4.RoundToSmallPrecision() > num3.RoundToSmallPrecision()))
		{
			List<CAMShapeTool> list8 = new List<CAMShapeTool>();
			list8.Add(source[0]);
			return list8;
		}
		return source;
	}

	private void method_47(ref List<CAMShapeTool> list_10, ref CAMShapeTool camshapeTool_0, ref RectangleF rectangleF_2, ref WPFCamCanvas wpfcamCanvas_0, ref CAMShapeTool camshapeTool_1, ref CAMShapeTool camshapeTool_2, ref SizeF sizeF_0)
	{
		SizeF sizeF = smethod_2(list_10, wpfcamCanvas_0);
		double num = Math.Floor(rectangleF_2.Height / sizeF_0.Height);
		double num2 = Math.Floor(rectangleF_2.Width / sizeF_0.Width);
		double num3 = Math.Floor(rectangleF_2.Height / sizeF.Height);
		double num4 = Math.Floor(rectangleF_2.Width / sizeF.Width);
		double num5 = num * num2;
		double num6 = num3 * num4;
		camshapeTool_2 = list_10[0].Clone() as CAMShapeTool;
		if (num6 == num5)
		{
			RectangleF rectangleF = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * num4, sizeF.Height * num3);
			RectangleF rectangleF2 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF_0.Width * num2, sizeF_0.Height * num);
			if (rectangleF.Width < rectangleF2.Width)
			{
				sizeF_0 = sizeF;
				camshapeTool_1 = camshapeTool_0.Clone() as CAMShapeTool;
				method_2(wpfcamCanvas_0, camshapeTool_2);
			}
		}
		else if (num6 > num5)
		{
			sizeF_0 = sizeF;
			camshapeTool_1 = camshapeTool_0.Clone() as CAMShapeTool;
			method_2(wpfcamCanvas_0, camshapeTool_2);
		}
		List<CAMShapeTool> list_11 = new List<CAMShapeTool>();
		list_10.ForEach((CAMShapeTool cAMShapeTool) =>
		{
			list_11.Add(cAMShapeTool.Clone() as CAMShapeTool);
		});
		smethod_13(list_11, 90.0, wpfcamCanvas_0);
		RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_11);
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(0.0 - boundingRectangleCached.Left, 0.0 - boundingRectangleCached.Top);
		list_11.ForEach((CAMShapeTool camshapeTool_3) =>
		{
			smethod_7(ref camshapeTool_3, unitPoint_0);
		});
		sizeF = smethod_2(list_11, wpfcamCanvas_0);
		num = Math.Floor(rectangleF_2.Height / sizeF_0.Height);
		num2 = Math.Floor(rectangleF_2.Width / sizeF_0.Width);
		num3 = Math.Floor(rectangleF_2.Height / sizeF.Height);
		num4 = Math.Floor(rectangleF_2.Width / sizeF.Width);
		num5 = num * num2;
		num6 = num3 * num4;
		if (num6 == num5)
		{
			RectangleF rectangleF3 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * num4, sizeF.Height * num3);
			RectangleF rectangleF4 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF_0.Width * num2, sizeF_0.Height * num);
			if (rectangleF3.Width < rectangleF4.Width)
			{
				sizeF_0 = sizeF;
				camshapeTool_1 = camshapeTool_0.Clone() as CAMShapeTool;
				camshapeTool_2 = list_11[0].Clone() as CAMShapeTool;
				method_2(wpfcamCanvas_0, camshapeTool_2);
			}
		}
		else if (num6 > num5)
		{
			sizeF_0 = sizeF;
			camshapeTool_1 = camshapeTool_0.Clone() as CAMShapeTool;
			camshapeTool_2 = list_11[0].Clone() as CAMShapeTool;
			method_2(wpfcamCanvas_0, camshapeTool_2);
		}
	}

	private List<CAMShapeTool> method_48(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, double double_14, RectangleF rectangleF_2)
	{
		CAMShapeTool camshapeTool_2 = camshapeTool_0.Clone() as CAMShapeTool;
		List<CAMShapeTool> list = method_18(camshapeTool_2);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		list2.Add(list[0]);
		list2.Add(list[1]);
		List<CAMShapeTool> list3 = list2;
		List<CAMShapeTool> list4 = new List<CAMShapeTool>();
		list4.Add(list[2]);
		list4.Add(list[3]);
		List<CAMShapeTool> list5 = list4;
		CAMShapeTool camshapeTool_3 = ShapeHelperExtended.OffsetCamShape_Test(camshapeTool_2, double_14, out var _);
		List<CAMShapeTool> list6 = method_18(camshapeTool_3);
		List<CAMShapeTool> list7 = new List<CAMShapeTool>();
		list7.Add(list6[0]);
		list7.Add(list6[1]);
		List<CAMShapeTool> list8 = list7;
		List<CAMShapeTool> list9 = new List<CAMShapeTool>();
		list9.Add(list6[2]);
		list9.Add(list6[3]);
		List<CAMShapeTool> list10 = list9;
		CAMShapeTool cAMShapeTool = list10[0].Clone() as CAMShapeTool;
		SizeF sizeF = default;
		int index = 0;
		for (int i = 0; i < 2; i++)
		{
			CAMShapeTool camshapeTool_4 = list8[i];
			CAMShapeTool camshapeTool_5 = list10[i];
			double num = PointHelper.Distance(new UnitPoint(0.0, 0.0), camshapeTool_4.CenterOfGravityPoint);
			double num2 = PointHelper.Distance(new UnitPoint(0.0, 0.0), camshapeTool_5.CenterOfGravityPoint);
			if (num > num2)
			{
				CAMShapeTool cAMShapeTool2 = camshapeTool_4;
				camshapeTool_4 = camshapeTool_5;
				camshapeTool_5 = cAMShapeTool2;
				list8[i] = camshapeTool_4;
				list10[i] = camshapeTool_5;
				cAMShapeTool2 = list3[i];
				list3[i] = list5[i];
				list5[i] = cAMShapeTool2;
			}
			smethod_7(ref camshapeTool_4, new UnitPoint(0.0 - camshapeTool_4.CurrentLocation.Left, 0.0 - camshapeTool_4.CurrentLocation.Top));
			smethod_7(ref camshapeTool_5, new UnitPoint(0.0 - camshapeTool_5.CurrentLocation.Left, 0.0 - camshapeTool_5.CurrentLocation.Top));
			List<CAMShapeTool> list11 = new List<CAMShapeTool>();
			list11.Add(camshapeTool_4);
			list11.Add(camshapeTool_5);
			List<CAMShapeTool> ienumerable_ = list11;
			while (camshapeTool_5.CurrentLocation.Left < camshapeTool_4.CurrentLocation.Right)
			{
				if (method_22(camshapeTool_4.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_5.CAMShapeParam.ClosedShapeOuterLayer, 0))
				{
					SizeF sizeF2 = smethod_2(ienumerable_, wpfcamCanvas_0);
					if (sizeF.Width == 0.0)
					{
						sizeF = sizeF2;
						cAMShapeTool = camshapeTool_5.Clone() as CAMShapeTool;
						index = i;
					}
					else
					{
						double num3 = Math.Floor(rectangleF_2.Height / sizeF.Height);
						double num4 = Math.Floor(rectangleF_2.Width / sizeF.Width);
						double num5 = Math.Floor(rectangleF_2.Height / sizeF2.Height);
						double num6 = Math.Floor(rectangleF_2.Width / sizeF2.Width);
						double num7 = num3 * num4;
						double num8 = num5 * num6;
						if (num8 == num7)
						{
							RectangleF rectangleF = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF2.Width * num6, sizeF2.Height * num5);
							RectangleF rectangleF2 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * num4, sizeF.Height * num3);
							if (rectangleF.Width < rectangleF2.Width)
							{
								sizeF = sizeF2;
								cAMShapeTool = camshapeTool_5.Clone() as CAMShapeTool;
								index = i;
							}
						}
						else if (num8 > num7)
						{
							sizeF = sizeF2;
							cAMShapeTool = camshapeTool_5.Clone() as CAMShapeTool;
							index = i;
						}
					}
				}
				UnitPoint unitPoint = new UnitPoint(1.0, camshapeTool_4.CurrentLocation.Top - camshapeTool_5.CurrentLocation.Top);
				camshapeTool_5.MoveShape(unitPoint);
			}
		}
		camshapeTool_2 = list3[index];
		CAMShapeTool camshapeTool_6 = list5[index];
		CAMShapeTool cAMShapeTool3 = list8[index];
		CAMShapeTool cAMShapeTool4 = cAMShapeTool;
		UnitPoint unitPoint_ = new UnitPoint(cAMShapeTool3.CenterOfGravityPoint - camshapeTool_2.CenterOfGravityPoint);
		UnitPoint unitPoint_2 = new UnitPoint(cAMShapeTool4.CenterOfGravityPoint - camshapeTool_6.CenterOfGravityPoint);
		smethod_7(ref camshapeTool_2, unitPoint_);
		smethod_7(ref camshapeTool_6, unitPoint_2);
		List<CAMShapeTool> list12 = new List<CAMShapeTool>();
		list12.Add(camshapeTool_2);
		list12.Add(camshapeTool_6);
		List<CAMShapeTool> source = list12;
		source = source.OrderBy((CAMShapeTool cAMShapeTool5) => cAMShapeTool5.CurrentLocation.Location.Y).ToList();
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(source);
		RectangleF currentLocation = source[0].CurrentLocation;
		double num9 = boundingRectangleLight.Width * boundingRectangleLight.Height;
		double num10 = currentLocation.Width * 2.0 * currentLocation.Height;
		List<CAMShapeTool> list13 = new List<CAMShapeTool>();
		list13.Add(source[0]);
		SizeF sizeF3 = smethod_2(list13, wpfcamCanvas_0);
		num10 = ((!(sizeF3.Width < sizeF3.Height)) ? (currentLocation.Width * (currentLocation.Height + (sizeF3.Height - double_14 * 2.0))) : ((currentLocation.Width + (sizeF3.Width - double_14 * 2.0)) * currentLocation.Height));
		if (!(num10.RoundToSmallPrecision() > num9.RoundToSmallPrecision()))
		{
			List<CAMShapeTool> list14 = new List<CAMShapeTool>();
			list14.Add(source[0]);
			return list14;
		}
		return source;
	}

	private static void smethod_16(ref List<CAMShapeTool> list_10, ref CAMShapeTool camshapeTool_0, ref RectangleF rectangleF_2, ref WPFCamCanvas wpfcamCanvas_0, ref CAMShapeTool camshapeTool_1, ref CAMShapeTool camshapeTool_2, ref SizeF sizeF_0)
	{
		SizeF sizeF = smethod_2(list_10, wpfcamCanvas_0);
		double num = Math.Floor(rectangleF_2.Height / sizeF_0.Height);
		double num2 = Math.Floor(rectangleF_2.Width / sizeF_0.Width);
		double num3 = Math.Floor(rectangleF_2.Height / sizeF.Height);
		double num4 = Math.Floor(rectangleF_2.Width / sizeF.Width);
		double num5 = num * num2;
		double num6 = num3 * num4;
		camshapeTool_2 = list_10[0].Clone() as CAMShapeTool;
		if (num6 == num5)
		{
			RectangleF rectangleF = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * num4, sizeF.Height * num3);
			RectangleF rectangleF2 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF_0.Width * num2, sizeF_0.Height * num);
			if (rectangleF.Width < rectangleF2.Width)
			{
				sizeF_0 = sizeF;
				camshapeTool_1 = camshapeTool_0.Clone() as CAMShapeTool;
			}
		}
		else if (num6 > num5)
		{
			sizeF_0 = sizeF;
			camshapeTool_1 = camshapeTool_0.Clone() as CAMShapeTool;
		}
	}

	private List<CAMShapeTool> method_49(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, RectangleF rectangleF_2, ref SizeF sizeF_0)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		list.Add(camshapeTool_0);
		list.Add(camshapeTool_1);
		List<CAMShapeTool> ienumerable_ = list;
		CAMShapeTool item = camshapeTool_1.Clone() as CAMShapeTool;
		List<List<UnitPoint>> list2 = dictionary_0[camshapeTool_0.Id];
		foreach (List<UnitPoint> item2 in list2)
		{
			foreach (UnitPoint item3 in item2)
			{
				UnitPoint unitPoint_ = new UnitPoint(item3.XWhole - camshapeTool_1.CurrentLocation.Left, item3.YWhole - camshapeTool_1.CurrentLocation.Top);
				smethod_7(ref camshapeTool_1, unitPoint_);
				SizeF sizeF = smethod_2(ienumerable_, wpfcamCanvas_0);
				if (sizeF_0.Width == 0.0)
				{
					sizeF_0 = sizeF;
					item = camshapeTool_1.Clone() as CAMShapeTool;
					continue;
				}
				double num = Math.Floor(rectangleF_2.Height / sizeF_0.Height);
				double num2 = Math.Floor(rectangleF_2.Width / sizeF_0.Width);
				double num3 = Math.Floor(rectangleF_2.Height / sizeF.Height);
				double num4 = Math.Floor(rectangleF_2.Width / sizeF.Width);
				double num5 = num * num2;
				double num6 = num3 * num4;
				if (num6 == num5)
				{
					RectangleF rectangleF = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * num4, sizeF.Height * num3);
					RectangleF rectangleF2 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF_0.Width * num2, sizeF_0.Height * num);
					if (rectangleF.Width < rectangleF2.Width)
					{
						sizeF_0 = sizeF;
						item = camshapeTool_1.Clone() as CAMShapeTool;
					}
				}
				else if (num6 > num5)
				{
					sizeF_0 = sizeF;
					item = camshapeTool_1.Clone() as CAMShapeTool;
				}
			}
		}
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		list3.Add(camshapeTool_0);
		list3.Add(item);
		List<CAMShapeTool> source = list3;
		source = source.OrderBy((CAMShapeTool cAMShapeTool) => cAMShapeTool.CurrentLocation.Location.Y).ToList();
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(source);
		RectangleF currentLocation = source[0].CurrentLocation;
		double num7 = boundingRectangleLight.Width * boundingRectangleLight.Height;
		double num8 = currentLocation.Width * 2.0 * currentLocation.Height;
		List<CAMShapeTool> list4 = new List<CAMShapeTool>();
		list4.Add(source[0]);
		SizeF sizeF2 = smethod_2(list4, wpfcamCanvas_0);
		num8 = ((!(sizeF2.Width < sizeF2.Height)) ? (currentLocation.Width * (currentLocation.Height + (sizeF2.Height - double_6 * 2.0))) : ((currentLocation.Width + (sizeF2.Width - double_6 * 2.0)) * currentLocation.Height));
		if (!(num8.RoundToSmallPrecision() > num7.RoundToSmallPrecision()))
		{
			List<CAMShapeTool> list5 = new List<CAMShapeTool>();
			list5.Add(source[0]);
			return list5;
		}
		return source;
	}

	private void method_50(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, double double_14, RectangleF rectangleF_2)
	{
		CAMShapeTool camshapeTool_1 = camshapeTool_0.Clone() as CAMShapeTool;
		List<CAMShapeTool> list = method_18(camshapeTool_1);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		list2.Add(list[0]);
		list2.Add(list[1]);
		List<CAMShapeTool> list3 = list2;
		List<CAMShapeTool> list4 = new List<CAMShapeTool>();
		list4.Add(list[2]);
		list4.Add(list[3]);
		List<CAMShapeTool> list5 = list4;
		CAMShapeTool cAMShapeTool = ShapeHelperExtended.OffsetCamShape_Test(camshapeTool_1, double_14, out var _);
		List<CAMShapeTool> list6 = method_18(cAMShapeTool);
		List<CAMShapeTool> list7 = new List<CAMShapeTool>();
		list7.Add(list6[0]);
		list7.Add(list6[1]);
		List<CAMShapeTool> list8 = list7;
		List<CAMShapeTool> list9 = new List<CAMShapeTool>();
		list9.Add(list6[2]);
		list9.Add(list6[3]);
		List<CAMShapeTool> list10 = list9;
		CAMShapeTool cAMShapeTool2 = list10[0].Clone() as CAMShapeTool;
		SizeF sizeF = default;
		List<List<UnitPoint>> list11 = new List<List<UnitPoint>>();
		for (int i = 0; i < 2; i++)
		{
			CAMShapeTool camshapeTool_2 = list8[i];
			CAMShapeTool camshapeTool_3 = list10[i];
			double num = PointHelper.Distance(new UnitPoint(0.0, 0.0), camshapeTool_2.CenterOfGravityPoint);
			double num2 = PointHelper.Distance(new UnitPoint(0.0, 0.0), camshapeTool_3.CenterOfGravityPoint);
			if (num > num2)
			{
				CAMShapeTool cAMShapeTool3 = camshapeTool_2;
				camshapeTool_2 = camshapeTool_3;
				camshapeTool_3 = cAMShapeTool3;
				list8[i] = camshapeTool_2;
				list10[i] = camshapeTool_3;
				cAMShapeTool3 = list3[i];
				list3[i] = list5[i];
				list5[i] = cAMShapeTool3;
			}
			List<UnitPoint> list12 = new List<UnitPoint>();
			smethod_7(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
			smethod_7(ref camshapeTool_3, new UnitPoint(0.0 - camshapeTool_3.CurrentLocation.Left, 0.0 - camshapeTool_3.CurrentLocation.Top));
			List<CAMShapeTool> list13 = new List<CAMShapeTool>();
			list13.Add(camshapeTool_2);
			list13.Add(camshapeTool_3);
			List<CAMShapeTool> ienumerable_ = list13;
			while (camshapeTool_3.CurrentLocation.Left < camshapeTool_2.CurrentLocation.Right)
			{
				if (method_22(camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer, 0))
				{
					SizeF sizeF2 = smethod_2(ienumerable_, wpfcamCanvas_0);
					if (sizeF.Width == 0.0)
					{
						sizeF = sizeF2;
						cAMShapeTool2 = camshapeTool_3.Clone() as CAMShapeTool;
					}
					else
					{
						double num3 = Math.Floor(rectangleF_2.Height / sizeF.Height);
						double num4 = Math.Floor(rectangleF_2.Width / sizeF.Width);
						double num5 = Math.Floor(rectangleF_2.Height / sizeF2.Height);
						double num6 = Math.Floor(rectangleF_2.Width / sizeF2.Width);
						double num7 = num3 * num4;
						double num8 = num5 * num6;
						if (num8 == num7)
						{
							RectangleF rectangleF = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF2.Width * num6, sizeF2.Height * num5);
							RectangleF rectangleF2 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * num4, sizeF.Height * num3);
							if (rectangleF.Width < rectangleF2.Width)
							{
								sizeF = sizeF2;
								cAMShapeTool2 = camshapeTool_3.Clone() as CAMShapeTool;
							}
						}
						else if (num8 > num7)
						{
							sizeF = sizeF2;
							cAMShapeTool2 = camshapeTool_3.Clone() as CAMShapeTool;
						}
					}
				}
				UnitPoint unitPoint = new UnitPoint(1.0, camshapeTool_2.CurrentLocation.Top - camshapeTool_3.CurrentLocation.Top);
				camshapeTool_3.MoveShape(unitPoint);
			}
			new UnitPoint(0.0, 0.0);
			smethod_7(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
			smethod_7(ref camshapeTool_3, new UnitPoint(0.0 - camshapeTool_3.CurrentLocation.Left, 0.0 - camshapeTool_3.CurrentLocation.Top));
			ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer);
			while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
			{
				camshapeTool_3.MoveShape(new UnitPoint(0.0, 1.0));
				manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer);
			}
			List<CAMShapeTool> list14 = new List<CAMShapeTool>();
			list14.Add(camshapeTool_2);
			list14.Add(camshapeTool_3);
			List<CAMShapeTool> ienumerable_2 = list14;
			SizeF sizeF3 = smethod_2(ienumerable_2, wpfcamCanvas_0);
			if (sizeF.Width == 0.0)
			{
				sizeF = sizeF3;
				cAMShapeTool2 = camshapeTool_3.Clone() as CAMShapeTool;
				list12.Add(new UnitPoint(RectangleHelper.RectangleCenterPoint(cAMShapeTool2.BoundingBox)));
			}
			else
			{
				double num9 = Math.Floor(rectangleF_2.Height / sizeF.Height);
				double num10 = Math.Floor(rectangleF_2.Width / sizeF.Width);
				double num11 = Math.Floor(rectangleF_2.Height / sizeF3.Height);
				double num12 = Math.Floor(rectangleF_2.Width / sizeF3.Width);
				double num13 = num9 * num10;
				double num14 = num11 * num12;
				if (num14 == num13)
				{
					RectangleF rectangleF3 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF3.Width * num12, sizeF3.Height * num11);
					RectangleF rectangleF4 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * num10, sizeF.Height * num9);
					if (rectangleF3.Width < rectangleF4.Width)
					{
						sizeF = sizeF3;
						cAMShapeTool2 = camshapeTool_3.Clone() as CAMShapeTool;
						list12.Add(new UnitPoint(RectangleHelper.RectangleCenterPoint(cAMShapeTool2.BoundingBox)));
					}
				}
				else if (num14 > num13)
				{
					sizeF = sizeF3;
					cAMShapeTool2 = camshapeTool_3.Clone() as CAMShapeTool;
					list12.Add(new UnitPoint(RectangleHelper.RectangleCenterPoint(cAMShapeTool2.BoundingBox)));
				}
			}
			smethod_7(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
			smethod_7(ref camshapeTool_3, new UnitPoint(0.0 - camshapeTool_3.CurrentLocation.Left, 0.0 - camshapeTool_3.CurrentLocation.Top));
			camshapeTool_3.MoveShape(new UnitPoint(cAMShapeTool.CurrentLocation.Left, cAMShapeTool.CurrentLocation.Height + (cAMShapeTool.CurrentLocation.Top - camshapeTool_3.CurrentLocation.Top)));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer);
			while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
			{
				camshapeTool_3.MoveShape(new UnitPoint(0.0, -1.0));
				manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer);
			}
			List<CAMShapeTool> list15 = new List<CAMShapeTool>();
			list15.Add(camshapeTool_2);
			list15.Add(camshapeTool_3);
			List<CAMShapeTool> ienumerable_3 = list15;
			SizeF sizeF4 = smethod_2(ienumerable_3, wpfcamCanvas_0);
			if (sizeF.Width == 0.0)
			{
				sizeF = sizeF4;
				cAMShapeTool2 = camshapeTool_3.Clone() as CAMShapeTool;
				list12.Add(new UnitPoint(RectangleHelper.RectangleCenterPoint(cAMShapeTool2.BoundingBox)));
			}
			else
			{
				double num15 = Math.Floor(rectangleF_2.Height / sizeF.Height);
				double num16 = Math.Floor(rectangleF_2.Width / sizeF.Width);
				double num17 = Math.Floor(rectangleF_2.Height / sizeF4.Height);
				double num18 = Math.Floor(rectangleF_2.Width / sizeF4.Width);
				double num19 = num15 * num16;
				double num20 = num17 * num18;
				if (num20 == num19)
				{
					RectangleF rectangleF5 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF4.Width * num18, sizeF4.Height * num17);
					RectangleF rectangleF6 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * num16, sizeF.Height * num15);
					if (rectangleF5.Width < rectangleF6.Width)
					{
						sizeF = sizeF3;
						cAMShapeTool2 = camshapeTool_3.Clone() as CAMShapeTool;
						list12.Add(new UnitPoint(RectangleHelper.RectangleCenterPoint(cAMShapeTool2.BoundingBox)));
					}
				}
				else if (num20 > num19)
				{
					sizeF = sizeF3;
					cAMShapeTool2 = camshapeTool_3.Clone() as CAMShapeTool;
					list12.Add(new UnitPoint(RectangleHelper.RectangleCenterPoint(cAMShapeTool2.BoundingBox)));
				}
			}
			list11.Add(list12);
		}
		dictionary_0.Add(camshapeTool_0.Id, list11);
	}

	[CompilerGenerated]
	private static void smethod_17(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.IsSelected = false;
	}

	[CompilerGenerated]
	private static void smethod_18(CAMShapeTool camshapeTool_0)
	{
		smethod_7(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static void smethod_19(CAMShapeTool camshapeTool_0)
	{
		smethod_7(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static void smethod_20(CAMShapeTool camshapeTool_0)
	{
		if (camshapeTool_0.Rotation == 0)
		{
			camshapeTool_0.Rotation = 1;
		}
	}

	[CompilerGenerated]
	private static void smethod_21(CAMShapeTool camshapeTool_0)
	{
		smethod_7(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static double smethod_22(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Location.Y;
	}

	[CompilerGenerated]
	private static double smethod_23(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Width * camshapeTool_0.BoundingBox.Height;
	}

	[CompilerGenerated]
	private static void smethod_24(CAMShapeTool camshapeTool_0)
	{
		smethod_7(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static double smethod_25(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_26(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_27(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_28(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_29(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_30(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_31(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_32(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_33(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_34(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_35(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static bool smethod_36(NestingShapeGroup nestingShapeGroup_0)
	{
		return nestingShapeGroup_0.PossibleQuantity <= 0;
	}

	[CompilerGenerated]
	private static bool smethod_37(NestingShapeGroup nestingShapeGroup_0)
	{
		return nestingShapeGroup_0.PossibleQuantity <= 0;
	}

	[CompilerGenerated]
	private static bool smethod_38(NestingShapeGroup nestingShapeGroup_0)
	{
		return nestingShapeGroup_0.PossibleQuantity <= 0;
	}

	[CompilerGenerated]
	private static bool smethod_39(NestingShapeGroup nestingShapeGroup_0)
	{
		return nestingShapeGroup_0.PossibleQuantity <= 0;
	}

	[CompilerGenerated]
	private static double smethod_40(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Area();
	}

	[CompilerGenerated]
	private static double smethod_41(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Left;
	}

	[CompilerGenerated]
	private static double smethod_42(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Top;
	}

	[CompilerGenerated]
	private static double smethod_43(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Left;
	}

	[CompilerGenerated]
	private static double smethod_44(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Top;
	}

	[CompilerGenerated]
	private static bool smethod_45(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.ShapeIndex != -1;
	}

	[CompilerGenerated]
	private static int smethod_46(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.ShapeIndex;
	}

	[CompilerGenerated]
	private static int smethod_47(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.HoleIndex;
	}

	[CompilerGenerated]
	private static double smethod_48(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_49(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static int smethod_50(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Rotation;
	}

	[CompilerGenerated]
	private static double smethod_51(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_52(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static int smethod_53(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Rotation;
	}

	[CompilerGenerated]
	private static double smethod_54(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_55(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static void smethod_56(CAMShapeTool camshapeTool_0)
	{
		smethod_7(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static double smethod_57(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Width * camshapeTool_0.BoundingBox.Height;
	}

	[CompilerGenerated]
	private static double smethod_58(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Area();
	}

	[CompilerGenerated]
	private static void smethod_59(CAMShapeTool camshapeTool_0)
	{
		smethod_7(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static void smethod_60(CAMShapeTool camshapeTool_0)
	{
		smethod_7(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static void smethod_61(CAMShapeTool camshapeTool_0)
	{
		if (camshapeTool_0.Rotation == 0)
		{
			camshapeTool_0.Rotation = 1;
		}
	}

	[CompilerGenerated]
	private static double smethod_62(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_63(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_64(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_65(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_66(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_67(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_68(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_69(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_70(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_71(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_72(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Location.Y;
	}

	[CompilerGenerated]
	private static double smethod_73(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Location.Y;
	}

	[CompilerGenerated]
	private static double smethod_74(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.Location.Y;
	}
}
