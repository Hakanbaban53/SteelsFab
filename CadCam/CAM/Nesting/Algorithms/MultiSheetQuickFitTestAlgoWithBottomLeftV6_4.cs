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

public class MultiSheetQuickFitTestAlgoWithBottomLeftV6_4 : INestingAlgorithm, INestingAlgorithmV6
{
	private enum Enum7
	{

	}

	private class Class469
	{
		private List<Class470> list_0 = new List<Class470>();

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

		public List<Class470> List_0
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

		public void method_0(List<Class470> list_1)
		{
			list_1.ForEach(method_1);
		}

		public void method_1(Class470 class470_0)
		{
			list_0.Add(class470_0);
			RectangleF_0 = ((list_0.Count == 1) ? class470_0.RectangleF_0 : RectangleF.Union(RectangleF_0, class470_0.RectangleF_0));
		}
	}

	private class Class470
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

		public Class470 method_2()
		{
			Class470 @class = new Class470();
			@class.method_0(shapes);
			return @class;
		}
	}

	[CompilerGenerated]
	private sealed class Class471
	{
		public List<CAMShapeTool> list_0;
	}

	[CompilerGenerated]
	private sealed class Class472
	{
		public Class471 class471_0;

		public int int_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.Id == class471_0.list_0[int_0].Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class473
	{
		public Class472 class472_0;

		public Class471 class471_0;

		public RectangleF rectangleF_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.BoundingBox.Width * closeShapeTool_0.BoundingBox.Height >= rectangleF_0.Width * rectangleF_0.Height;
		}
	}

	[CompilerGenerated]
	private sealed class Class474
	{
		public Class473 class473_0;

		public Class472 class472_0;

		public Class471 class471_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class475
	{
		public Class474 class474_0;

		public Class473 class473_0;

		public Class472 class472_0;

		public Class471 class471_0;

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
	private sealed class Class476
	{
		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class477
	{
		public Class476 class476_0;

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
	private sealed class Class478
	{
		public Class477 class477_0;

		public Class476 class476_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class479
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
	private sealed class Class480
	{
		public double double_0;

		public double double_1;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public UnitPoint unitPoint_2;

		public UnitPoint unitPoint_3;

		public UnitPoint unitPoint_4;

		public double double_2;

		public double double_3;

		public double double_4;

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
			closeShapeTool_0.MoveShape(new UnitPoint(0.0, double_0));
		}

		public void method_7(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_1);
		}

		public void method_8(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_1);
		}

		public void method_9(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(new UnitPoint(double_1, 0.0));
		}

		public void method_10(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_2);
		}
	}

	[CompilerGenerated]
	private sealed class Class481
	{
		public Class480 class480_0;

		public int int_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			double double_ = ((int_0 > 1) ? (class480_0.double_3 - class480_0.double_4) : 0.0);
			closeShapeTool_0.MoveShape(new UnitPoint(double_, class480_0.double_2 * (double)int_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class482
	{
		public Class481 class481_0;

		public Class480 class480_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.MoveShape(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class483
	{
		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.Move(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class484
	{
		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.Move(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class485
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
	private sealed class Class486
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
	private sealed class Class487
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class488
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
	private sealed class Class489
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
	private sealed class Class490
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
	private sealed class Class491
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
		}
	}

	[CompilerGenerated]
	private sealed class Class492
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(Class469 class469_0)
		{
			return class469_0.RectangleF_0.Contains(camshapeTool_0.BoundingBox.Location);
		}
	}

	[CompilerGenerated]
	private sealed class Class493
	{
		public Class492 class492_0;

		public Class470 class470_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return string.Equals(camshapeTool_0.Id, class470_0.List_0[0].Id, StringComparison.InvariantCulture);
		}
	}

	[CompilerGenerated]
	private sealed class Class494
	{
		public WPFCamCanvas camCanvas;

		public void method_0()
		{
			Common.ShowMessage(camCanvas.Parent as Window, CommonFunction.GetUIMessage("SHAPE_OUT_OF_SHEET"), CommonFunction.GetUIMessage("OUT_OF_SHEET"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	[CompilerGenerated]
	private sealed class Class495
	{
		private sealed class Class496
		{
			public Class495 class495_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class497
		{
			public Class495 class495_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class498
		{
			public Class495 class495_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class499
		{
			public Class495 class495_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class500
		{
			public Class495 class495_0;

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
	private sealed class Class501
	{
		public Class495 class495_0;

		public List<CAMShapeTool> shapes;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			shapes.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class502
	{
		private sealed class Class503
		{
			public Class502 class502_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class504
		{
			public Class502 class502_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class505
		{
			public Class502 class502_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class506
		{
			public Class502 class502_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class507
		{
			public Class502 class502_0;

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
	private sealed class Class508
	{
		public Class502 class502_0;

		public List<CAMShapeTool> shapes;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			shapes.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class509
	{
		public double double_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, 0.0 - double_0, 0.0 - double_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class510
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

		public void method_5(Class469 class469_0)
		{
			class469_0.List_0.ForEach((Class470 class470_0) =>
			{
				class470_0.List_0.ForEach((CAMShapeTool camshapeTool_1) =>
				{
					if (camshapeTool_1.Id == camshapeTool_0.Id)
					{
						int_0++;
					}
				});
			});
		}

		public bool method_6(NestingShapeGroup nestingShapeGroup_0)
		{
			return nestingShapeGroup_0.Shapes[0].Id == camshapeTool_0.Id;
		}

		public void method_7(Class470 class470_0)
		{
			class470_0.List_0.ForEach((CAMShapeTool camshapeTool_1) =>
			{
				if (camshapeTool_1.Id == camshapeTool_0.Id)
				{
					int_0++;
				}
			});
		}

		public void method_8(CAMShapeTool camshapeTool_1)
		{
			if (camshapeTool_1.Id == camshapeTool_0.Id)
			{
				int_0++;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class511
	{
		public Class510 class510_0;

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
	private sealed class Class512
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
	private sealed class Class513
	{
		public Class512 class512_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class514
	{
		public Class513 class513_0;

		public Class512 class512_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class515
	{
		public Class514 class514_0;

		public Class513 class513_0;

		public Class512 class512_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class516
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(Class469 class469_0)
		{
			return class469_0.List_0[0].List_0[0].Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class517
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
	private sealed class Class518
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
	private sealed class Class519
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
	private sealed class Class520
	{
		public Class519 class519_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class521
	{
		public Class520 class520_0;

		public Class519 class519_0;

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
	private sealed class Class522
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
	private sealed class Class523
	{
		public Class522 class522_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class524
	{
		public Class523 class523_0;

		public Class522 class522_0;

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
	private sealed class Class525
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
	private sealed class Class526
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
	private sealed class Class527
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<CAMShapeTool> list_0)
		{
			return list_0.First().Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class528
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<CAMShapeTool> list_0)
		{
			return list_0.First().Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class529
	{
		public CAMShapeTool camshapeTool_0;

		public RectangleF rectangleF_0;

		public double double_0;

		public List<CAMShapeTool> list_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.BoundingArea > rectangleF_0.Area();
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_2(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Area() > double_0;
		}

		public void method_3(List<CAMShapeTool> list_1)
		{
			list_0.AddRange(list_1);
		}

		public void method_4(CAMShapeTool camshapeTool_1)
		{
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_1, rectangleF_0.Left, rectangleF_0.Top);
		}
	}

	[CompilerGenerated]
	private sealed class Class530
	{
		public Class529 class529_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class531
	{
		public Class529 class529_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class532
	{
		private sealed class Class533
		{
			public Class532 class532_0;

			public Class531 class531_0;

			public Class529 class529_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return camshapeTool_1.Rotation == camshapeTool_0.Rotation;
			}
		}

		public Class531 class531_0;

		public Class529 class529_0;

		public List<CAMShapeTool> list_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			Class531 class531_0 = this.class531_0;
			Class529 class529_0 = this.class529_0;
			return list_0.FirstOrDefault((CAMShapeTool cAMShapeTool) => cAMShapeTool.Rotation == camshapeTool_0.Rotation) != null;
		}
	}

	[CompilerGenerated]
	private sealed class Class534
	{
		public Class532 class532_0;

		public Class531 class531_0;

		public Class529 class529_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Rotation == camshapeTool_0.Rotation;
		}
	}

	[CompilerGenerated]
	private sealed class Class535
	{
		public List<CAMShapeTool> list_0;

		public CAMShapeTool camshapeTool_0;

		public RectangleF rectangleF_0;

		public double double_0;

		public List<CAMShapeTool> list_1;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.BoundingArea > rectangleF_0.Area();
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_2(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Area() > double_0;
		}

		public void method_3(List<CAMShapeTool> list_2)
		{
			list_1.AddRange(list_2);
		}

		public void method_4(CAMShapeTool camshapeTool_1)
		{
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_1, rectangleF_0.Left, rectangleF_0.Top);
		}
	}

	[CompilerGenerated]
	private sealed class Class536
	{
		public Class535 class535_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class537
	{
		public Class535 class535_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class538
	{
		private sealed class Class539
		{
			public Class538 class538_0;

			public Class537 class537_0;

			public Class535 class535_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return camshapeTool_1.Rotation == camshapeTool_0.Rotation;
			}
		}

		public Class537 class537_0;

		public Class535 class535_0;

		public CAMShapeTool camshapeTool_0;

		public List<CAMShapeTool> list_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return string.Equals(camshapeTool_1.Id, camshapeTool_0.Id);
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			Class537 class537_0 = this.class537_0;
			Class535 class535_0 = this.class535_0;
			return list_0.FirstOrDefault((CAMShapeTool cAMShapeTool) => cAMShapeTool.Rotation == camshapeTool_1.Rotation) != null;
		}

		public bool method_2(CAMShapeTool camshapeTool_1)
		{
			return string.Equals(camshapeTool_1.Id, camshapeTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class540
	{
		public Class538 class538_0;

		public Class537 class537_0;

		public Class535 class535_0;

		public CAMShapeTool camshapeTool_0;

		public CAMShapeTool camshapeTool_1;

		public CAMShapeTool camshapeTool_2;

		public bool method_0(CAMShapeTool camshapeTool_3)
		{
			return camshapeTool_3.Rotation == camshapeTool_0.Rotation;
		}
	}

	[CompilerGenerated]
	private sealed class Class541
	{
		public Class540 class540_0;

		public Class538 class538_0;

		public Class537 class537_0;

		public Class535 class535_0;

		public double double_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.RotateShape(double_0, class540_0.camshapeTool_2.BoundingBoxCenter);
		}
	}

	[CompilerGenerated]
	private sealed class Class542
	{
		private sealed class Class543
		{
			public Class542 class542_0;

			public Class540 class540_0;

			public Class538 class538_0;

			public Class537 class537_0;

			public Class535 class535_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return string.Equals(camshapeTool_1.Id, camshapeTool_0.Id);
			}
		}

		public Class540 class540_0;

		public Class538 class538_0;

		public Class537 class537_0;

		public Class535 class535_0;

		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			Class540 class540_0 = this.class540_0;
			Class538 class538_0 = this.class538_0;
			Class537 class537_0 = this.class537_0;
			Class535 class535_0 = this.class535_0;
			camshapeTool_0.MoveShape(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
			this.class540_0.camshapeTool_1 = this.class535_0.list_0.First((CAMShapeTool cAMShapeTool) => string.Equals(cAMShapeTool.Id, camshapeTool_0.Id));
			this.class535_0.list_0.Remove(this.class540_0.camshapeTool_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class544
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
	private sealed class Class545
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class546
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
	private sealed class Class547
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class548
	{
		public string string_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return string.Equals(camshapeTool_0.Id, string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class549
	{
		public Class548 class548_0;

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
	private sealed class Class550
	{
		public Class548 class548_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class551
	{
		public string string_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return string.Equals(camshapeTool_0.Id, string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class552
	{
		public Class551 class551_0;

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
	private sealed class Class553
	{
		public Class551 class551_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class554
	{
		public string string_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return !string.Equals(camshapeTool_0.Id, string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class555
	{
		public Class554 class554_0;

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
	private sealed class Class556
	{
		public Class554 class554_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class557
	{
		public Class554 class554_0;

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
	private sealed class Class558
	{
		public MultiSheetQuickFitTestAlgoWithBottomLeftV6_4 multiSheetQuickFitTestAlgoWithBottomLeftV6_4_0;

		public WPFCamCanvas wpfcamCanvas_0;

		public RectangleF rectangleF_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, rectangleF_0.Left, rectangleF_0.Top);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			multiSheetQuickFitTestAlgoWithBottomLeftV6_4_0.method_2(wpfcamCanvas_0, camshapeTool_0);
			multiSheetQuickFitTestAlgoWithBottomLeftV6_4_0.method_19(camshapeTool_0);
		}
	}

	private int int_0;

	private int int_1;

	private NestingTaskContext nestingTaskContext_0;

	private bool bool_0 = true;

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

	private List<NestingShapeGroup> list_1 = new List<NestingShapeGroup>();

	private List<List<CAMShapeTool>> list_2 = new List<List<CAMShapeTool>>();

	private List<List<CAMShapeTool>> list_3 = new List<List<CAMShapeTool>>();

	private List<CAMShapeTool> list_4 = new List<CAMShapeTool>();

	private readonly List<List<CAMShapeTool>> list_5 = new List<List<CAMShapeTool>>();

	private readonly List<List<CAMShapeTool>> list_6 = new List<List<CAMShapeTool>>();

	private readonly List<Class469> list_7 = new List<Class469>();

	private readonly List<Class469> list_8 = new List<Class469>();

	private readonly List<CAMShapeTool> list_9 = new List<CAMShapeTool>();

	[CompilerGenerated]
	private RectangleF rectangleF_1;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_0;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_2;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_3;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_4;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_5;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_6;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_7;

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
	private static Func<CAMShapeTool, double> func_13;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_14;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_15;

	[CompilerGenerated]
	private static Predicate<NestingShapeGroup> predicate_0;

	[CompilerGenerated]
	private static Predicate<NestingShapeGroup> predicate_1;

	[CompilerGenerated]
	private static Predicate<NestingShapeGroup> predicate_2;

	[CompilerGenerated]
	private static Predicate<NestingShapeGroup> predicate_3;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_16;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_17;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_18;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_2;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_19;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_3;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_4;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_20;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_5;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_21;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_22;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_23;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_24;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_25;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_26;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_27;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_28;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_29;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_30;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_31;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_32;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_33;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_34;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_35;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_6;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_7;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_8;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_9;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_10;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_36;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_37;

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

	private void method_0(int int_5, string string_0 = null, string string_1 = null)
	{
		if (bool_0)
		{
			int_1 += int_5;
			nestingTaskContext_0.ReportProgress((double)int_1 / (double)int_0 * 100.0, string_0, string_1);
		}
	}

	private void method_1(WPFCamCanvas wpfcamCanvas_0)
	{
		if (bool_0 && nestingTaskContext_0.CancellationToken.IsCancellationRequested)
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
		return new List<CAMShapeTool>();
	}

	private NestingShapeGroup method_4(List<CAMShapeTool> list_10, double double_14, IEnumerable<CAMShapeTool> ienumerable_0)
	{
		CAMShapeTool cAMShapeTool = new CAMShapeTool();
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<CAMShapeTool> list2 = ienumerable_0.ToList();
		CAMShapeTool camshapeTool_ = list_10[0].Clone() as CAMShapeTool;
		NestingHelper.MoveAndUpdateShape(ref camshapeTool_, new UnitPoint(0.0 - camshapeTool_.CurrentLocation.Left, 0.0 - camshapeTool_.CurrentLocation.Top));
		List<CAMShapeTool> list_11 = new List<CAMShapeTool> { camshapeTool_ };
		cAMShapeTool = camshapeTool_;
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		CAMShapeTool item = method_39(camshapeTool_).First();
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
					CAMShapeTool cAMShapeTool3 = method_38(camshapeTool_2).First();
					if (cAMShapeTool3.BoundingArea > closeShapeTool_.BoundingArea)
					{
						continue;
					}
					NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
					List<CAMShapeTool> list7 = method_38(cAMShapeTool3);
					list7.ForEach((CAMShapeTool camshapeTool_6) =>
					{
						NestingHelper.MoveAndUpdateShape(ref camshapeTool_6, new UnitPoint(0.0 - camshapeTool_6.CurrentLocation.Left, 0.0 - camshapeTool_6.CurrentLocation.Top));
					});
					NestingHelper.FilterRotations(ref list7, this.rectangleF_0);
					CAMShapeTool camshapeTool_3 = new CAMShapeTool();
					CAMShapeTool[] array = new CAMShapeTool[list7.Count];
					bool flag = true;
					while (flag)
					{
						List<CAMShapeTool> list8 = new List<CAMShapeTool>();
						for (int num3 = 0; num3 < list7.Count; num3++)
						{
							CAMShapeTool camshapeTool_4 = list7[num3].Clone() as CAMShapeTool;
							camshapeTool_4.UpdateMeasurementsAndLocation();
							if (camshapeTool_3.Data == null)
							{
								NestingHelper.MoveShapeTo(ref camshapeTool_4, ref closeShapeTool_);
							}
							else if (array[num3] != null)
							{
								NestingHelper.MoveShapeTo(ref camshapeTool_4, ref array[num3]);
							}
							else
							{
								NestingHelper.MoveShapeTo(ref camshapeTool_4, ref camshapeTool_3);
							}
							NestingHelper.MoveAndUpdateShape(ref camshapeTool_4, camshapeTool_4.DistanceOffset);
							if (!FitInsideShapeHoleQuicklyExtendedForExcluded(camshapeTool_4, closeShapeTool_, list5, int_0, num))
							{
								array[num3] = camshapeTool_4;
								continue;
							}
							camshapeTool_4.ShapeIndex = int_0;
							camshapeTool_4.HoleIndex = num;
							NestingHelper.MoveAndUpdateShape(ref camshapeTool_4, camshapeTool_4.DistanceOffset);
							list8.Add(camshapeTool_4);
							array[num3] = camshapeTool_4;
						}
						if (list8.Count == 0)
						{
							flag = false;
							continue;
						}
						CAMShapeTool cAMShapeTool4 = list8.OrderBy((CAMShapeTool cAMShapeTool6) => cAMShapeTool6.CenterOfGravityPoint.XWhole).First();
						camshapeTool_3 = cAMShapeTool4;
						list4.Add(cAMShapeTool4);
						CAMShapeTool camshapeTool_5 = camshapeTool_2.Clone() as CAMShapeTool;
						if (camshapeTool_5.Rotation != cAMShapeTool4.Rotation)
						{
							camshapeTool_5.RotateShape(cAMShapeTool4.RotationAngle, camshapeTool_5.CenterOfGravityPoint);
							camshapeTool_5.Rotation = cAMShapeTool4.Rotation;
							camshapeTool_5.UpdateMeasurements();
						}
						UnitPoint unitPoint = cAMShapeTool4.BoundingBoxCenter - camshapeTool_5.BoundingBoxCenter;
						NestingHelper.MoveAndUpdateShape(ref camshapeTool_5, unitPoint);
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
		smethod_4(ienumerable_0, nestingShapeGroup);
		return nestingShapeGroup;
	}

	private static List<CAMShapeTool> smethod_0(List<CAMShapeTool> list_10, int int_5, RectangleF rectangleF_2, WPFCamCanvas wpfcamCanvas_0, out SizeF sizeF_0)
	{
		sizeF_0 = default;
		List<CAMShapeTool> list = smethod_1(list_10, int_5, rectangleF_2, wpfcamCanvas_0, out sizeF_0);
		if (list.Count > 0)
		{
			return list;
		}
		if (list_10.Count == 1)
		{
			return list;
		}
		list_10.RemoveAt(1);
		return smethod_1(list_10, int_5, rectangleF_2, wpfcamCanvas_0, out sizeF_0);
	}

	private static List<CAMShapeTool> smethod_1(List<CAMShapeTool> list_10, int int_5, RectangleF rectangleF_2, WPFCamCanvas wpfcamCanvas_0, out SizeF sizeF_0)
	{
		if (int_5 < list_10.Count)
		{
			list_10 = list_10.Take(int_5).ToList();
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
			sizeF_0 = smethod_3(list_11, wpfcamCanvas_0, rectangleF_2.Size);
			int num2 = (int)(rectangleF_2.Height / sizeF_0.Height);
			int num3 = (int)(rectangleF_2.Width / sizeF_0.Width);
			num = num2 * num3;
		}
		int int_6;
		for (int_6 = 1; int_6 < 4; int_6++)
		{
			List<CAMShapeTool> list_12 = new List<CAMShapeTool>();
			list_10.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				list_12.Add(camshapeTool_0.Clone() as CAMShapeTool);
			});
			smethod_6(list_12, int_6 * 90, wpfcamCanvas_0);
			list_12.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				camshapeTool_0.Rotation += int_6;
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
			NestingHelper.MoveShapesToZeroLocation(list_12);
			SizeF sizeF = smethod_3(list_12, wpfcamCanvas_0, rectangleF_2.Size);
			if (sizeF_0.IsZero)
			{
				list_11 = list_12;
				sizeF_0 = sizeF;
				continue;
			}
			int num2 = (int)Math.Floor(rectangleF_2.Height / sizeF.Height);
			if (num2 == 0)
			{
				continue;
			}
			int num4 = (int)Math.Floor(rectangleF_2.Width / sizeF.Width);
			int num5 = num2 * num4;
			if (num5 == num)
			{
				int num6 = (int)Math.Floor(rectangleF_2.Height / sizeF_0.Height);
				int num7 = (int)Math.Floor(rectangleF_2.Width / sizeF_0.Width);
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

	private static SizeF smethod_3(IEnumerable<CAMShapeTool> ienumerable_0, ICanvas icanvas_0, SizeF sizeF_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		double double_0 = configuration.VerticalScanDistance;
		double double_1 = configuration.HorizontalScanDistance;
		List<double> list = new List<double>();
		WPFCamCanvas wPFCamCanvas = (WPFCamCanvas)icanvas_0;
		if (wPFCamCanvas == null)
		{
			return default;
		}
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(0.0, 0.0 - double_0);
		UnitPoint unitPoint_1 = default;
		ref UnitPoint reference2 = ref unitPoint_1;
		reference2 = new UnitPoint(0.0 - double_1, 0.0);
		UnitPoint unitPoint_2 = default;
		ref UnitPoint reference3 = ref unitPoint_2;
		reference3 = new UnitPoint(double_1, 0.0);
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		List<CloseShapeTool> list3 = new List<CloseShapeTool>();
		List<CloseShapeTool> list4 = new List<CloseShapeTool>();
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		List<CloseShapeTool> list6 = new List<CloseShapeTool>();
		double num = wPFCamCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0 + 0.0001;
		foreach (CAMShapeTool item3 in ienumerable_0)
		{
			item3.UpdateMeasurementsAndLocation();
			CAMShapeTool cAMShapeTool = (CAMShapeTool)item3.Clone();
			CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(num);
			closeShapeTool.UpdateMeasurementsAndLocation();
			item3.OffsettedPart = closeShapeTool;
			list6.Add(closeShapeTool);
			CloseShapeTool item = (CloseShapeTool)closeShapeTool.Clone();
			CloseShapeTool item2 = (CloseShapeTool)closeShapeTool.Clone();
			list2.Add(item2);
			list3.Add(item);
			list4.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool);
			list5.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool);
		}
		RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list6);
		UnitPoint unitPoint_3 = default;
		ref UnitPoint reference4 = ref unitPoint_3;
		reference4 = new UnitPoint(0.0, boundingRectangleLightCached.Height);
		UnitPoint unitPoint_4 = default;
		ref UnitPoint reference5 = ref unitPoint_4;
		reference5 = new UnitPoint(boundingRectangleLightCached.Width, 0.0);
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_3);
		});
		list3.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_4);
		});
		list4.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_3);
		});
		list5.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(unitPoint_4);
		});
		double double_2 = boundingRectangleLightCached.Height;
		while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list6, list2))
		{
			double_2 -= double_0;
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_0);
			});
			list4.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_0);
			});
		}
		double_2 += double_0;
		list2.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(new UnitPoint(0.0, double_0));
		});
		double num2 = double_2;
		double num3 = num2;
		int num4 = (int)(sizeF_0.Height / num3);
		double double_3 = boundingRectangleLightCached.Width;
		while (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list6, list3))
		{
			double_3 -= double_1;
			list3.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_1);
			});
			list5.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.MoveShape(unitPoint_1);
			});
		}
		double_3 += double_1;
		list3.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.MoveShape(new UnitPoint(double_1, 0.0));
		});
		double num5 = double_3;
		double num6 = num5;
		list.Add(double_3);
		double double_4 = double_3;
		List<CloseShapeTool> source = list3.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool).ToList();
		int int_0;
		UnitPoint unitPoint_5 = default;
		for (int_0 = 1; int_0 <= num4; int_0++)
		{
			ref UnitPoint reference6 = ref unitPoint_5;
			reference6 = new UnitPoint(0.0, double_2);
			List<CloseShapeTool> list7 = source.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool).ToList();
			list7.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				double num7 = ((int_0 > 1) ? (double_3 - double_4) : 0.0);
				closeShapeTool_0.MoveShape(new UnitPoint(num7, double_2 * (double)int_0));
			});
			list3.AddRange(list7);
			if (int_0 > 1)
			{
				list2.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					closeShapeTool_0.MoveShape(unitPoint_5);
				});
			}
			bool flag = false;
			while (ShapeIntersectionRemovalHelper.IsShapeIntersection(list6.Union(list2).ToList(), list3))
			{
				double_3 += double_1;
				list3.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					closeShapeTool_0.MoveShape(unitPoint_2);
				});
				flag = true;
			}
			if (!flag)
			{
				break;
			}
			list.Add(double_3);
		}
		num6 = double_3;
		return new SizeF((float)num6, (float)num3);
	}

	private void method_5(double double_14, double double_15, IEnumerable<CAMShapeTool> ienumerable_0, WPFCamCanvas wpfcamCanvas_0, ref int int_5)
	{
		RectangleF rectangleF = default;
		NestingHelper.MoveShapesToZeroLocation(ienumerable_0);
		List<CAMShapeTool> list = (from camshapeTool_0 in ienumerable_0
			orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
			select camshapeTool_0).ToList();
		double num = Math.Ceiling(rectangleF_0.Width / double_15);
		for (int num2 = 0; (double)num2 < num; num2++)
		{
			int num3 = 0;
			RectangleF rectangleF2 = default;
			Class469 @class = new Class469();
			while (true)
			{
				UnitPoint offSet = new UnitPoint(double_15 * (double)num2, double_14 * (double)num3);
				int count = list_4.Count;
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				Class470 class2 = new Class470();
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					CAMShapeTool cAMShapeTool = list[num4];
					if (!(cAMShapeTool.Clone() is CAMShapeTool cAMShapeTool2))
					{
						continue;
					}
					cAMShapeTool2.Move(offSet);
					cAMShapeTool2.UpdateMeasurementsAndLocation();
					if (!(rectangleF_0.Height < cAMShapeTool2.CurrentLocation.Bottom) && !(rectangleF_0.Right < cAMShapeTool2.CurrentLocation.Right))
					{
						method_2(wpfcamCanvas_0, cAMShapeTool2);
						method_19(cAMShapeTool2);
						int_5--;
						rectangleF2 = ((!(rectangleF2 == rectangleF)) ? RectangleF.Union(rectangleF2, cAMShapeTool2.CurrentLocation) : cAMShapeTool2.CurrentLocation);
						list2.Add(cAMShapeTool2);
						class2.method_1(cAMShapeTool2);
						if (int_5 <= 0)
						{
							method_20(list2, list.Count);
							@class.method_1(class2);
							list_8.Add(@class);
							return;
						}
					}
				}
				method_20(list2, list.Count);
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

	private bool method_6(ref WPFCamCanvas wpfcamCanvas_0, ref List<CAMShapeTool> list_10, ref int int_5, RectangleF rectangleF_2, SizeF sizeF_0)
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
		double num = Math.Floor(rectangleF_2.Width / width);
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		if (int_5 < currentSheetReplicateCount)
		{
			return false;
		}
		int num2 = 0;
		for (int num3 = 0; (double)num3 < num; num3++)
		{
			int num4 = 0;
			RectangleF rectangleF2 = default;
			Class469 @class = new Class469();
			if (num3 == 0)
			{
				num2 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count;
			}
			while (true)
			{
				UnitPoint offSet2 = new UnitPoint(width * (double)num3, height * (double)num4);
				int count = list_4.Count;
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				Class470 class2 = new Class470();
				for (int num5 = 0; num5 < list.Count; num5++)
				{
					CAMShapeTool cAMShapeTool = list[num5];
					if (!(cAMShapeTool.Clone() is CAMShapeTool cAMShapeTool2))
					{
						continue;
					}
					cAMShapeTool2.Move(offSet2);
					cAMShapeTool2.UpdateMeasurementsAndLocation();
					if (num5 == 0 && int_5 == 1 && @class.List_0.Count > 0 && list.Count > 1)
					{
						RectangleF rectangleF3 = @class.List_0.Last().RectangleF_0;
						NestingHelper.MoveShapeToAbosoluteLocation(cAMShapeTool2, rectangleF3.Left, rectangleF3.Bottom + double_6 * 2.0);
					}
					if (rectangleF_2.Bottom < cAMShapeTool2.CurrentLocation.Bottom || rectangleF_2.Right < cAMShapeTool2.CurrentLocation.Right)
					{
						continue;
					}
					method_2(wpfcamCanvas_0, cAMShapeTool2);
					method_19(cAMShapeTool2);
					if (int_5 >= currentSheetReplicateCount)
					{
						int_5 -= currentSheetReplicateCount;
					}
					else
					{
						int_5 = 0;
					}
					rectangleF2 = ((!(rectangleF2 == rectangleF)) ? RectangleF.Union(rectangleF2, cAMShapeTool2.CurrentLocation) : cAMShapeTool2.CurrentLocation);
					list2.Add(cAMShapeTool2);
					class2.method_1(cAMShapeTool2);
					if (int_5 < currentSheetReplicateCount)
					{
						if (num3 == 0 && wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count > num2)
						{
							List<CAMShapeTool> list_11 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Skip(num2).Cast<CAMShapeTool>().ToList();
							List<CAMShapeTool> list_12 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Take(num2).Cast<CAMShapeTool>().ToList();
							method_25(list_11, list_12, double_6 * 2.0);
						}
						method_20(list2, list.Count);
						@class.method_1(class2);
						list_8.Add(@class);
						return true;
					}
				}
				method_20(list2, list.Count);
				if (class2.List_0.Count > 0)
				{
					@class.method_1(class2);
				}
				if (count == list_4.Count)
				{
					break;
				}
				num4++;
			}
			if (num3 == 0 && wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count > num2)
			{
				List<CAMShapeTool> list_13 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Skip(num2).Cast<CAMShapeTool>().ToList();
				List<CAMShapeTool> list_14 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Take(num2).Cast<CAMShapeTool>().ToList();
				UnitPoint unitPoint_0 = method_25(list_13, list_14, double_6 * 2.0);
				if (!unitPoint_0.IsEmpty)
				{
					list.ForEach((CAMShapeTool camshapeTool_0) =>
					{
						camshapeTool_0.Move(unitPoint_0);
						camshapeTool_0.UpdateMeasurementsAndLocation();
					});
				}
			}
			if (@class.List_0.Count > 0)
			{
				list_8.Add(@class);
			}
		}
		return true;
	}

	private bool method_7(ref WPFCamCanvas wpfcamCanvas_0, ref List<CAMShapeTool> list_10, ref int int_5, RectangleF rectangleF_2, SizeF sizeF_0)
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
		Math.Floor(rectangleF_2.Width / width);
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		if (int_5 < currentSheetReplicateCount)
		{
			return false;
		}
		int num = 0;
		int num2 = -1;
		bool flag;
		do
		{
			num2++;
			int num3 = 0;
			RectangleF rectangleF2 = default;
			Class469 @class = new Class469();
			if (num2 == 0)
			{
				num = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count;
			}
			flag = false;
			while (true)
			{
				UnitPoint offSet2 = new UnitPoint(width * (double)num2, height * (double)num3);
				int count = list_4.Count;
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				Class470 class2 = new Class470();
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					CAMShapeTool cAMShapeTool = list[num4];
					if (!(cAMShapeTool.Clone() is CAMShapeTool cAMShapeTool2))
					{
						continue;
					}
					cAMShapeTool2.Move(offSet2);
					cAMShapeTool2.UpdateMeasurementsAndLocation();
					if (num4 == 0 && int_5 == 1 && @class.List_0.Count > 0 && list.Count > 1)
					{
						RectangleF rectangleF3 = @class.List_0.Last().RectangleF_0;
						NestingHelper.MoveShapeToAbosoluteLocation(cAMShapeTool2, rectangleF3.Left, rectangleF3.Bottom + double_6 * 2.0);
					}
					if (rectangleF_2.Bottom < cAMShapeTool2.CurrentLocation.Bottom)
					{
						continue;
					}
					if (rectangleF_2.Right < cAMShapeTool2.CurrentLocation.Right)
					{
						flag = true;
						continue;
					}
					method_2(wpfcamCanvas_0, cAMShapeTool2);
					method_19(cAMShapeTool2);
					if (int_5 >= currentSheetReplicateCount)
					{
						int_5 -= currentSheetReplicateCount;
					}
					else
					{
						int_5 = 0;
					}
					rectangleF2 = ((!(rectangleF2 == rectangleF)) ? RectangleF.Union(rectangleF2, cAMShapeTool2.CurrentLocation) : cAMShapeTool2.CurrentLocation);
					list2.Add(cAMShapeTool2);
					class2.method_1(cAMShapeTool2);
					if (int_5 < currentSheetReplicateCount)
					{
						if (num2 == 0 && wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count > num)
						{
							List<CAMShapeTool> list_11 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Skip(num).Cast<CAMShapeTool>().ToList();
							List<CAMShapeTool> list_12 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Take(num).Cast<CAMShapeTool>().ToList();
							method_25(list_11, list_12, double_6 * 2.0);
						}
						method_20(list2, list.Count);
						@class.method_1(class2);
						list_8.Add(@class);
						return true;
					}
				}
				method_20(list2, list.Count);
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
			if (num2 == 0 && wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count > num)
			{
				List<CAMShapeTool> list_13 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Skip(num).Cast<CAMShapeTool>().ToList();
				List<CAMShapeTool> list_14 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Take(num).Cast<CAMShapeTool>().ToList();
				UnitPoint unitPoint_0 = method_25(list_13, list_14, double_6 * 2.0);
				if (!unitPoint_0.IsEmpty)
				{
					list.ForEach((CAMShapeTool camshapeTool_0) =>
					{
						camshapeTool_0.Move(unitPoint_0);
						camshapeTool_0.UpdateMeasurementsAndLocation();
					});
				}
			}
			if (@class.List_0.Count > 0)
			{
				list_8.Add(@class);
			}
		}
		while (!flag);
		return true;
	}

	private void method_8(int int_5, NestingShapeGroup nestingShapeGroup_0, ref IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list = ienumerable_0.ToList();
		int num = nestingShapeGroup_0.PossibleQuantity - int_5;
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
		method_10(ienumerable_0);
		list_0.RemoveAll((NestingShapeGroup nestingShapeGroup) => nestingShapeGroup.PossibleQuantity <= 0);
	}

	private void method_9(int int_5, NestingShapeGroup nestingShapeGroup_0, ref IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list = ienumerable_0.ToList();
		int num = nestingShapeGroup_0.PossibleQuantity - int_5;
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
		method_10(ienumerable_0);
		list_0.RemoveAll((NestingShapeGroup nestingShapeGroup) => nestingShapeGroup.PossibleQuantity <= 0);
	}

	private void method_10(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		foreach (NestingShapeGroup item in list_0)
		{
			smethod_4(ienumerable_0, item);
		}
	}

	private static void smethod_4(IEnumerable<CAMShapeTool> ienumerable_0, NestingShapeGroup nestingShapeGroup_0)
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

	private static void smethod_5(IEnumerable<CAMShapeTool> ienumerable_0, NestingShapeGroup nestingShapeGroup_0)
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

	private int method_11(WPFCamCanvas wpfcamCanvas_0, ref IEnumerable<CAMShapeTool> ienumerable_0)
	{
		try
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
					IEnumerable<CAMShapeTool> source = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
					func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
					int num2 = source.Count(func);
					num2 *= wpfcamCanvas_0.CurrentSheetReplicateCount;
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
			List<CAMShapeTool> list2 = ienumerable_0.ToList();
			using (List<CAMShapeTool>.Enumerator enumerator2 = list.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Func<CAMShapeTool, bool> func3 = null;
					Func<CAMShapeTool, bool> func4 = null;
					Predicate<CAMShapeTool> predicate = null;
					CAMShapeTool camshapeTool_1 = enumerator2.Current;
					IEnumerable<CAMShapeTool> source3 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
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
			method_10(ienumerable_0);
			return num;
		}
		catch (Exception)
		{
			throw;
		}
	}

	private static void smethod_6(List<CAMShapeTool> list_10, double double_14, WPFCamCanvas wpfcamCanvas_0)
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

	public bool FitInsideShapeHoleQuicklyExtended(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_10, int int_5, int int_6)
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
						NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, verticalDistance, double_9);
						if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool_0))
						{
							NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, camshapeTool_0.CurrentLocation.Left + double_8, currentLocation.Location.Y);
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
						if (cAMShapeTool.ShapeIndex != int_5 || cAMShapeTool.HoleIndex != int_6 || !cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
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
							NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, shapeIntersectionResult2.VerticalDistance, double_9);
							if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool_0))
							{
								NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, (int)(camshapeTool_0.CurrentLocation.Left + double_8), currentLocation.Location.Y);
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

	public bool FitInsideShapeHoleQuicklyExtendedForExcluded(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_10, int int_5, int int_6)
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
						shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, num);
						double verticalDistance = shapeIntersectionResult.VerticalDistance;
						NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, verticalDistance, double_9);
						if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool_0))
						{
							NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, camshapeTool_0.CurrentLocation.Left + double_8, currentLocation.Location.Y);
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
							NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, shapeIntersectionResult2.VerticalDistance, double_9);
							if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool_0))
							{
								NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, camshapeTool_0.CurrentLocation.Left + double_8, currentLocation.Location.Y);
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

	private bool method_12(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_5)
	{
		RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(ilist_0.ToList());
		double num = double_6 * 2.0;
		RectangleF rectangleF = rectangleF_0;
		rectangleF.Inflate(num * 2.0, num * 2.0);
		boundingRectangleCached.Inflate(num * 2.0, num * 2.0);
		double num2 = Math.Min(boundingRectangleCached.Right, rectangleF_0.Right) + 0.1 * CommonConstants.MMScan;
		double num3 = camshapeTool_0.BoundingBox.Height;
		double num4 = camshapeTool_0.BoundingBox.Width;
		if (boundingRectangleCached.Right + num4 > rectangleF_0.Right)
		{
			num3 = num4;
		}
		if (boundingRectangleCached.Right + num3 > rectangleF_0.Right)
		{
			num4 = num3;
		}
		double num5 = Math.Min(num4, num3);
		if (num2 + num5 > rectangleF_0.Right + num)
		{
			num2 = rectangleF_0.Right;
		}
		double num6 = rectangleF_0.Height + num * 2.0;
		RectangleF rectangleF_ = new RectangleF(0.0 - num, 0.0 - num, num2 - (0.0 - num), num6);
		if (rectangleF_.Right < camshapeTool_0.BoundingBox.Right)
		{
			return false;
		}
		if (int_5 == -1)
		{
			int_5 = 0;
		}
		UnitPoint unitPoint = FullScanBottomLeftQuickly(ilist_0, camshapeTool_0, int_5, rectangleF_);
		if (unitPoint == UnitPoint.Empty)
		{
			return false;
		}
		NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, unitPoint.XWhole, unitPoint.YWhole);
		camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
		int num7 = int_5;
		while (true)
		{
			if (num7 < ilist_0.Count)
			{
				CAMShapeTool cAMShapeTool = ilist_0[num7];
				if (cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
				{
					ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_.Height);
					if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
					{
						shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_.Height);
						while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
						{
							if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide)
							{
								shapeIntersectionResult.VerticalDistance = camshapeTool_0.CurrentLocation.Height - double_6 * 2.0;
							}
							NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, shapeIntersectionResult.VerticalDistance, double_9);
							if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
							{
								double num8 = camshapeTool_0.CurrentLocation.Left + double_8;
								NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num8, rectangleF_.Location.Y);
							}
							if (camshapeTool_0.CurrentLocation.Right <= rectangleF.Right)
							{
								shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_.Height);
								continue;
							}
							return false;
						}
						num7 = -1;
					}
					else
					{
						if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
						{
							double num9 = camshapeTool_0.CurrentLocation.Left + double_8;
							NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num9, rectangleF_.Location.Y);
							num7 = -1;
						}
						if (!(camshapeTool_0.CurrentLocation.Right <= rectangleF.Right))
						{
							break;
						}
					}
				}
				num7++;
				continue;
			}
			if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
			{
				return false;
			}
			return method_22(rectangleF_, camshapeTool_0, ilist_0.ToList());
		}
		return false;
	}

	public UnitPoint FullScanBottomLeftQuickly(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_5, RectangleF rectangleF_2)
	{
		CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		if (int_5 == -1)
		{
			int_5 = 0;
		}
		double num = cAMShapeTool.BoundingBox.Left;
		double num2 = method_26(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
		_ = Configuration.GetConfiguration().MeasurementUnit;
		int num3 = int_5;
		while (true)
		{
			if (num3 < ilist_0.Count)
			{
				CAMShapeTool cAMShapeTool2 = ilist_0[num3];
				if (cAMShapeTool2.CurrentLocation.IntersectsWith(cAMShapeTool.CurrentLocation))
				{
					ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
					if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
					{
						while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
						{
							if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide)
							{
								shapeIntersectionResult.VerticalDistance = cAMShapeTool.CurrentLocation.Height - double_6 * 2.0;
							}
							NestingHelper.MoveShapeToResolveIntersection(cAMShapeTool, shapeIntersectionResult.VerticalDistance, double_9);
							if (rectangleF_2.Bottom < cAMShapeTool.CurrentLocation.Bottom)
							{
								double num4 = cAMShapeTool.CurrentLocation.Left + num2;
								NestingHelper.MoveShapeToAbosoluteLocation(cAMShapeTool, num4, rectangleF_2.Location.Y);
							}
							if (cAMShapeTool.CurrentLocation.Right.RoundToThreePrecision() <= rectangleF_0.Right.RoundToThreePrecision())
							{
								shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
								continue;
							}
							return UnitPoint.Empty;
						}
						num3 = -1;
					}
					else if (cAMShapeTool.CurrentLocation.Right.RoundToThreePrecision() > rectangleF_2.Right.RoundToThreePrecision() && !method_22(rectangleF_2, cAMShapeTool, ilist_0.ToList()))
					{
						break;
					}
				}
				num3++;
				continue;
			}
			UnitPoint unitPoint = method_13(ilist_0, cAMShapeTool);
			if (num < unitPoint.XWhole - num2)
			{
				num = unitPoint.XWhole - num2;
			}
			return new UnitPoint(num, unitPoint.YWhole);
		}
		return UnitPoint.Empty;
	}

	private UnitPoint method_13(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0)
	{
		CAMShapeTool camshapeTool_1 = camshapeTool_0.Clone() as CAMShapeTool;
		double num = ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 0.03 : 0.0394);
		double num2 = double_6 * 2.0;
		RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(ilist_0.ToList());
		boundingRectangleCached.Inflate(num2 * 2.0, num2 * 2.0);
		double num3 = Math.Min(boundingRectangleCached.Right, rectangleF_0.Right);
		RectangleF rectangleF = new RectangleF(0.0 - num2, 0.0 - num2, num3 - (0.0 - num2), rectangleF_0.Bottom);
		UnitPoint unitPoint = UnitPoint.Empty;
		bool flag = ilist_0.Any((CAMShapeTool cAMShapeTool) => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
		while (!flag)
		{
			unitPoint = new UnitPoint(camshapeTool_1.BoundingBox.Left - num, camshapeTool_1.BoundingBox.Top);
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_1, unitPoint.XWhole, unitPoint.YWhole);
			if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_1))
			{
				break;
			}
			flag = ilist_0.Any((CAMShapeTool cAMShapeTool) => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
		}
		unitPoint = new UnitPoint(camshapeTool_1.BoundingBox.Left + num, camshapeTool_1.BoundingBox.Top);
		NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_1, unitPoint.XWhole, unitPoint.YWhole);
		UnitPoint result = new UnitPoint(camshapeTool_1.BoundingBox.Left, camshapeTool_1.BoundingBox.Top);
		return result;
	}

	private RectangleF method_14(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, RectangleF rectangleF_2, double double_14, double double_15)
	{
		CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
		ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
		while (true)
		{
			if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
			{
				if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide)
				{
					shapeIntersectionResult.VerticalDistance = camshapeTool_2.CurrentLocation.Height - double_6 * 2.0;
				}
				NestingHelper.MoveShapeToResolveIntersection(camshapeTool_2, shapeIntersectionResult.VerticalDistance, double_9);
				if (rectangleF_2.Bottom < camshapeTool_2.CurrentLocation.Bottom)
				{
					double num = camshapeTool_2.CurrentLocation.Left + double_14;
					bool flag;
					if (flag = camshapeTool_2.BoundingBox.Right + double_14 > rectangleF_2.Right)
					{
						double num2 = double_14;
						while (flag && !(num2 <= 0.1))
						{
							num2 /= 2.0;
							num = camshapeTool_2.CurrentLocation.Left + num2;
							flag = camshapeTool_2.BoundingBox.Right + num2 > rectangleF_2.Right;
						}
						if (flag)
						{
							return camshapeTool_2.BoundingBox;
						}
						NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_2, num, rectangleF_2.Location.Y);
					}
					else
					{
						NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_2, num, rectangleF_2.Location.Y);
					}
				}
				if (camshapeTool_2.CurrentLocation.Right <= rectangleF_2.Right)
				{
					Class469 @class = list_7.Where((Class469 class469_0) => class469_0.RectangleF_0.Contains(camshapeTool_2.BoundingBox.Location)).FirstOrDefault();
					if (@class != null)
					{
						Class470 class470_0 = @class.List_0.Last();
						List<CAMShapeTool> list = class470_0.List_0.Where((CAMShapeTool cAMShapeTool) => string.Equals(cAMShapeTool.Id, class470_0.List_0[0].Id, StringComparison.InvariantCulture)).ToList();
						RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
						if (camshapeTool_2.BoundingBox.Top < boundingRectangle.Bottom)
						{
							NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_2, camshapeTool_2.BoundingBox.Left, boundingRectangle.Bottom + double_15);
						}
						if (rectangleF_2.Bottom < camshapeTool_2.CurrentLocation.Bottom)
						{
							double num3 = camshapeTool_2.CurrentLocation.Left + double_14;
							bool flag2;
							if (flag2 = camshapeTool_2.BoundingBox.Right + double_14 > rectangleF_2.Right)
							{
								double num4 = double_14;
								while (flag2 && !(num4 <= 0.1))
								{
									num4 /= 2.0;
									num3 = camshapeTool_2.CurrentLocation.Left + num4;
									flag2 = camshapeTool_2.BoundingBox.Right + num4 > rectangleF_2.Right;
								}
								if (flag2)
								{
									break;
								}
								NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_2, num3, rectangleF_2.Location.Y);
							}
							else
							{
								NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_2, num3, rectangleF_2.Location.Y);
							}
						}
					}
					shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
					continue;
				}
				return camshapeTool_2.BoundingBox;
			}
			return camshapeTool_2.BoundingBox;
		}
		return camshapeTool_2.BoundingBox;
	}

	private static List<UnitPoint> smethod_7(CAMShapeTool camshapeTool_0, LineParameter lineParameter_0)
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

	private static List<UnitPoint> smethod_8(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		LineParameter lineParameter_ = new LineParameter(new UnitPoint(closeShapeTool_1.CurrentLocation.Left, closeShapeTool_1.CurrentLocation.Top), new UnitPoint(closeShapeTool_1.CurrentLocation.Left, closeShapeTool_0.CurrentLocation.Bottom));
		return smethod_9(closeShapeTool_0, lineParameter_);
	}

	private static List<UnitPoint> smethod_9(CloseShapeTool closeShapeTool_0, LineParameter lineParameter_0)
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

	private string method_15(WPFCamCanvas wpfcamCanvas_0)
	{
		string path = string.Format("{0}_{1}{2}", DateTime.Now.Ticks, int_4, ".CCM");
		string text = Path.Combine(ApplicationExtensions.MultiSheetDirectory(), path);
		SheetHelper.SaveSheet(wpfcamCanvas_0, text);
		return text;
	}

	private void method_16(string string_0, WPFCamCanvas wpfcamCanvas_0)
	{
		SheetHelper.SaveSheet(wpfcamCanvas_0, string_0);
	}

	private List<CAMShapeTool> method_17(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list = method_18(ienumerable_0);
		list.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
		});
		return list;
	}

	private List<CAMShapeTool> method_18(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		return NestingShapesOrderManager.GetUniqueOrderedParts(ienumerable_0);
	}

	private void method_19(CAMShapeTool camshapeTool_0)
	{
		list_4.Add(camshapeTool_0);
	}

	private void method_20(List<CAMShapeTool> list_10, int int_5)
	{
		if (list_10.Count != 0)
		{
			if (list_10.Count < int_5)
			{
				list_6.Add(list_10);
			}
			else
			{
				list_5.Add(list_10);
			}
		}
	}

	private bool method_21(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10)
	{
		List<CAMShapeTool> list = method_18(list_10);
		foreach (CAMShapeTool item in list)
		{
			if ((!(item.BoundingBox.Width > rectangleF_0.Height) || !(item.BoundingBox.Height > rectangleF_0.Height)) && (!(item.BoundingBox.Width > rectangleF_0.Width) || !(item.BoundingBox.Height > rectangleF_0.Width)) && (!(item.BoundingBox.Width > rectangleF_0.Height) || !(item.BoundingBox.Width > rectangleF_0.Width)) && (!(item.BoundingBox.Height > rectangleF_0.Height) || item.BoundingBox.Height <= rectangleF_0.Width))
			{
				continue;
			}
			if (!wpfcamCanvas_0.CheckAccess())
			{
				wpfcamCanvas_0.Dispatcher.Invoke(DispatcherPriority.Send, (Action)(() =>
				{
					Common.ShowMessage(wpfcamCanvas_0.Parent as Window, CommonFunction.GetUIMessage("SHAPE_OUT_OF_SHEET"), CommonFunction.GetUIMessage("OUT_OF_SHEET"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}));
			}
			else
			{
				Common.ShowMessage(wpfcamCanvas_0.Parent as Window, CommonFunction.GetUIMessage("SHAPE_OUT_OF_SHEET"), CommonFunction.GetUIMessage("OUT_OF_SHEET"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			if (wpfcamCanvas_0.IsAddPart)
			{
				string currentSheetName = wpfcamCanvas_0.CurrentSheetName;
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				int num = 1;
				SheetHelper.LoadSheet(currentSheetName, out var sheetInfo_);
				list2.AddRange(sheetInfo_.GetAllCamShapes());
				num = sheetInfo_.ReplicationCount;
				wpfcamCanvas_0.CurrentSheetName = currentSheetName;
				wpfcamCanvas_0.CurrentSheetReplicateCount = num;
				wpfcamCanvas_0.DataModel.DeleteAllObject();
				foreach (CAMShapeTool item2 in list2)
				{
					item2.IsSelected = false;
					wpfcamCanvas_0.DataModel.AddObject(item2);
				}
				wpfcamCanvas_0.DoInvalidate();
			}
			return false;
		}
		return true;
	}

	private bool method_22(RectangleF rectangleF_2, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_10)
	{
		RectangleF boundingBox = camshapeTool_0.BoundingBox;
		if (rectangleF_2.ContainsIn4Precision(boundingBox))
		{
			return true;
		}
		if (!rectangleF_2.IntersectsWith(boundingBox))
		{
			return false;
		}
		new RectangleF(boundingBox.Left, boundingBox.Top, rectangleF_2.Right - boundingBox.Left, boundingBox.Height);
		new RectangleF(rectangleF_2.Right, rectangleF_2.Top, boundingBox.Right - rectangleF_2.Right, boundingBox.Top - rectangleF_2.Top);
		double num = list_10.Sum((CAMShapeTool cAMShapeTool) => cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Area());
		double num2 = num / rectangleF_2.Area() * 100.0;
		RectangleF rectangleF = RectangleF.Union(rectangleF_2, boundingBox);
		double num3 = num + camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Area();
		double num4 = num3 / rectangleF.Area() * 100.0;
		return num4 > num2;
	}

	public List<CAMShapeTool> StartNestingMain(List<NestingShapeGroup> lstNestingShapeGroup, List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext)
	{
		WPFCamCanvas wPFCamCanvas = canvas as WPFCamCanvas;
		bool isAddPart = wPFCamCanvas.IsAddPart;
		List<string> multiSheetFileNames = wPFCamCanvas.MultiSheetFileNames;
		int num = 0;
		nestingTaskContext_0 = nestingTaskContext;
		int_0 = lstCloseShapes.Count;
		method_29(canvas);
		if (!isAddPart)
		{
			wPFCamCanvas.MultiSheetFileNames.Clear();
		}
		if (!method_21(wPFCamCanvas, lstCloseShapes))
		{
			nestingTaskContext.NestingCompletedEventArg.IsOutOfSheet = true;
			return lstCloseShapes;
		}
		List<CAMShapeTool> list = null;
		if (isAddPart)
		{
			if (wPFCamCanvas.SelectedPanel != null)
			{
				num = multiSheetFileNames.IndexOf(wPFCamCanvas.SelectedPanel.Name);
			}
			int_4 = num + 1;
			list = method_27(canvas, lstNestingShapeGroup, lstCloseShapes, nestingTaskContext, multiSheetFileNames, num);
		}
		else
		{
			list = method_23(canvas, lstNestingShapeGroup, lstCloseShapes, nestingTaskContext);
		}
		NestingHelper.ResetClass();
		return list;
	}

	private List<CAMShapeTool> method_23(ICanvas icanvas_0, List<NestingShapeGroup> list_10, IEnumerable<CAMShapeTool> ienumerable_0, NestingTaskContext nestingTaskContext_1)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = true;
		WPFCamCanvas wpfcamCanvas_ = icanvas_0 as WPFCamCanvas;
		if (wpfcamCanvas_ == null)
		{
			return new List<CAMShapeTool>();
		}
		if (!wpfcamCanvas_.IsAddPart && !wpfcamCanvas_.isManualNesting)
		{
			wpfcamCanvas_.MultiSheetFileNames.ForEach(File.Delete);
			wpfcamCanvas_.MultiSheetFileNames.Clear();
		}
		list_0.Clear();
		wpfcamCanvas_.ClearAll();
		wpfcamCanvas_.PartsCollection.Clear();
		list_10 = NestingShapesOrderManager.GetOrderedShapesGroup(list_10);
		list_0.AddRange(list_10);
		icanvas_0.DataModel.Clear();
		nestingTaskContext_0 = nestingTaskContext_1;
		int_0 = ienumerable_0.Count();
		double num = double_6 * 2.0;
		SizeF sizeF_ = default;
		wpfcamCanvas_.CurrentSheetReplicateCount = 1;
		List<CAMShapeTool> list_11 = method_17(ienumerable_0);
		method_28(list_11);
		bool flag5 = true;
		while (ienumerable_0.Count() > 0)
		{
			if (list_11.Count == 0)
			{
				list_11 = method_17(ienumerable_0);
				method_28(list_11);
			}
			if (flag5 && wpfcamCanvas_.DataModel.ActiveDrawingObjects.Count == 0)
			{
				wpfcamCanvas_.InitNewSheet();
			}
			list_4.AddRange(wpfcamCanvas_.DataModel.InformerDrawingObjects.Cast<CAMShapeTool>());
			Dictionary<int, RectangleF> dictionary_ = new Dictionary<int, RectangleF>();
			while (list_11.Count > 0)
			{
				for (int i = 0; i < list_10.Count; i++)
				{
					method_1(wpfcamCanvas_);
					list_5.Clear();
					list_6.Clear();
					list_8.Clear();
					bool flag6 = true;
					NestingShapeGroup nestingShapeGroup_ = list_10[i];
					list_1.Add(nestingShapeGroup_);
					smethod_4(ienumerable_0, nestingShapeGroup_);
					if (nestingShapeGroup_.PossibleQuantity == 0)
					{
						continue;
					}
					List<CAMShapeTool> shapes = new List<CAMShapeTool>();
					nestingShapeGroup_.Shapes.ForEach((CAMShapeTool camshapeTool_0) =>
					{
						shapes.Add(camshapeTool_0.Clone() as CAMShapeTool);
					});
					if (wpfcamCanvas_.ActiveWithInformerDrawingObjects.Count == 0)
					{
						int int_ = nestingShapeGroup_.PossibleQuantity;
						shapes = nestingShapeGroup_.Shapes.ToList();
						sizeF_ = nestingShapeGroup_.ArrayOffset;
						if (shapes.Count == 0)
						{
							list_11 = method_17(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
							{
								list_11.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
							});
							continue;
						}
						if (shapes.Count == 1 && shapes[0].CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
						{
							shapes = method_51(wpfcamCanvas_, shapes[0], rectangleF_0, int_);
						}
						shapes = smethod_0(shapes, nestingShapeGroup_.PossibleQuantity, rectangleF_0, wpfcamCanvas_, out sizeF_);
						method_5(sizeF_.Height, sizeF_.Width, shapes, wpfcamCanvas_, ref int_);
						flag6 = false;
						method_8(int_, nestingShapeGroup_, ref ienumerable_0);
						wpfcamCanvas_.DoInvalidate();
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
						if (nestingShapeGroup_.PossibleQuantity <= 0)
						{
							list_11 = method_17(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
							{
								list_11.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
							});
						}
						dictionary_[i] = RectangleF.Null;
					}
					if (nestingShapeGroup_.PossibleQuantity > 0 && flag6)
					{
						int int_ = nestingShapeGroup_.PossibleQuantity;
						method_32(ref nestingShapeGroup_, wpfcamCanvas_, ref int_);
						wpfcamCanvas_.DoInvalidate();
						method_8(int_, nestingShapeGroup_, ref ienumerable_0);
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
					}
					if (nestingShapeGroup_.PossibleQuantity > 0 && flag6)
					{
						RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_4);
						method_24(ref dictionary_, i, boundingRectangleCached);
						double num2 = boundingRectangleCached.Right + num;
						RectangleF rectangleF_ = new RectangleF(num2, rectangleF_0.Top, rectangleF_0.Right - num2, rectangleF_0.Height);
						int int_ = nestingShapeGroup_.PossibleQuantity;
						if (shapes.Count == 1 && shapes[0].CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
						{
							shapes = method_51(wpfcamCanvas_, shapes[0], rectangleF_, int_);
						}
						shapes = smethod_0(shapes, int_, rectangleF_, wpfcamCanvas_, out sizeF_);
						_ = wpfcamCanvas_.DataModel.ActiveDrawingObjects.Count;
						if (!method_7(ref wpfcamCanvas_, ref shapes, ref int_, rectangleF_, sizeF_))
						{
							list_11 = method_17(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
							{
								list_11.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
							});
						}
						method_8(int_, nestingShapeGroup_, ref ienumerable_0);
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
						wpfcamCanvas_.DoInvalidate();
					}
					method_34(wpfcamCanvas_, ref ienumerable_0, num);
					wpfcamCanvas_.DoInvalidate();
					list_11 = method_17(ienumerable_0);
					list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
					{
						list_11.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
					});
					List<CAMShapeTool> list = ienumerable_0.ToList();
					if (flag)
					{
						method_46(wpfcamCanvas_, list, sizeF_.Height, sizeF_.Width);
					}
					else if (flag2)
					{
						method_47(wpfcamCanvas_, list, sizeF_.Height, sizeF_.Width);
					}
					else if (flag3)
					{
						method_48(wpfcamCanvas_, list, sizeF_.Height, sizeF_.Width);
					}
					else if (flag4)
					{
						method_49(wpfcamCanvas_, list, sizeF_.Height, sizeF_.Width);
					}
					else
					{
						method_45(wpfcamCanvas_, list, sizeF_.Height, sizeF_.Width);
					}
					ienumerable_0 = list;
					list_11 = method_17(ienumerable_0);
					list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
					{
						list_11.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
					});
					if (list_8.Count > 0)
					{
						list_7.AddRange(list_8);
					}
				}
			}
			for (int num3 = 0; num3 < list_10.Count; num3++)
			{
				if (dictionary_.TryGetValue(num3, out var value))
				{
					bool flag7 = true;
					NestingShapeGroup nestingShapeGroup_2 = list_10[num3];
					list_1.Add(nestingShapeGroup_2);
					smethod_4(ienumerable_0, nestingShapeGroup_2);
					if (nestingShapeGroup_2.PossibleQuantity != 0 && nestingShapeGroup_2.PossibleQuantity > 0 && flag7)
					{
						int int_2 = nestingShapeGroup_2.PossibleQuantity;
						method_33(ref nestingShapeGroup_2, wpfcamCanvas_, ref int_2, value);
						wpfcamCanvas_.DoInvalidate();
						method_8(int_2, nestingShapeGroup_2, ref ienumerable_0);
						nestingShapeGroup_2.PossibleQuantity -= nestingShapeGroup_2.PossibleQuantity - int_2;
					}
				}
			}
			if (wpfcamCanvas_.DataModel.ActiveDrawingObjects.Count > 0)
			{
				wpfcamCanvas_.CurrentSheetReplicateCount = method_11(wpfcamCanvas_, ref ienumerable_0);
				method_0(wpfcamCanvas_.DataModel.ActiveDrawingObjects.Count * (wpfcamCanvas_.CurrentSheetReplicateCount - 1));
				wpfcamCanvas_.DataModel.DeselectedAllShapes();
				List<CAMShapeTool> list2 = method_30(ref wpfcamCanvas_, ref ienumerable_0, out var list_12, out var list_13);
				NestingHelper.MoveShapesBySheetLeftBottomMargins(wpfcamCanvas_, unitPoint_0, bool_0: false);
				wpfcamCanvas_.CurrentSheetName = method_15(wpfcamCanvas_);
				int_4++;
				if (list_0.Count <= 0)
				{
					break;
				}
				list_4.Clear();
				list_7.Clear();
				list_9.Clear();
				wpfcamCanvas_.ToolPath.Clear();
				if (ienumerable_0.Count() > 0)
				{
					wpfcamCanvas_.DataModel.DeleteAllObject(includeInformerlayer: false);
					wpfcamCanvas_.CurrentSheetReplicateCount = 1;
				}
				if (list2.Count != 0)
				{
					wpfcamCanvas_.DataModel.DeleteAllObject(includeInformerlayer: false);
					wpfcamCanvas_.CurrentSheetReplicateCount = 1;
					method_3(wpfcamCanvas_, list2);
					list2.ForEach(method_19);
					list_7.AddRange(list_12);
					list_9.AddRange(list_13);
					list_11 = method_17(ienumerable_0);
					if (ienumerable_0.Count() == 0)
					{
						wpfcamCanvas_.DataModel.DeselectedAllShapes();
						NestingHelper.MoveShapesBySheetLeftBottomMargins(wpfcamCanvas_, unitPoint_0, bool_0: false);
						wpfcamCanvas_.CurrentSheetName = method_15(wpfcamCanvas_);
						int_4++;
						break;
					}
				}
			}
			else
			{
				flag5 = false;
				wpfcamCanvas_.ClearAll();
			}
		}
		return ienumerable_0.ToList();
	}

	private void method_24(ref Dictionary<int, RectangleF> dictionary_0, int int_5, RectangleF rectangleF_2)
	{
		double num = double_6 * 4.0;
		rectangleF_2.Inflate(num, num);
		dictionary_0[int_5] = rectangleF_2;
	}

	private UnitPoint method_25(List<CAMShapeTool> list_10, List<CAMShapeTool> list_11, double double_14)
	{
		if (list_10.Count == 0)
		{
			return UnitPoint.Empty;
		}
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		for (int i = 0; i < list_10.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_10[i];
			CAMShapeTool cAMShapeTool2 = method_36(cAMShapeTool);
			CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer;
			UnitPoint offSet = cAMShapeTool.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(closedShapeOuterLayer.BoundingBox);
			closedShapeOuterLayer.Move(offSet);
			closedShapeOuterLayer.UpdateMeasurementsAndLocation();
			list.Add(closedShapeOuterLayer);
		}
		double num = method_26(list[0]);
		double num2 = 0.0;
		RectangleF rectangleF = rectangleF_0;
		rectangleF.Inflate(double_14 * 2.0, double_14 * 2.0);
		while (num > 0.001)
		{
			bool flag = true;
			for (int j = 0; j < list.Count; j++)
			{
				CloseShapeTool closeShapeTool = list[j];
				closeShapeTool.Move(new UnitPoint(0.0 - num, 0.0));
				closeShapeTool.UpdateMeasurementsAndLocation();
				if (rectangleF.ContainsIn4Precision(closeShapeTool.BoundingBox))
				{
					for (int k = 0; k < list_11.Count; k++)
					{
						CAMShapeTool cAMShapeTool3 = list_11[k];
						ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer, closeShapeTool, (int)rectangleF_0.Height);
						if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
						{
							flag = false;
							break;
						}
					}
				}
				else
				{
					flag = false;
				}
				if (!flag)
				{
					for (int l = 0; l < j + 1; l++)
					{
						CloseShapeTool closeShapeTool2 = list[l];
						closeShapeTool2.Move(new UnitPoint(num, 0.0));
						closeShapeTool2.UpdateMeasurementsAndLocation();
					}
					num /= 2.0;
					break;
				}
			}
			if (flag)
			{
				num2 += num;
			}
		}
		UnitPoint unitPoint = new UnitPoint(0.0 - num2, 0.0);
		if (num2 > 0.001)
		{
			for (int m = 0; m < list_10.Count; m++)
			{
				CAMShapeTool cAMShapeTool4 = list_10[m];
				cAMShapeTool4.Move(unitPoint);
				cAMShapeTool4.UpdateMeasurementsAndLocation();
			}
		}
		return unitPoint;
	}

	private double method_26(CloseShapeTool closeShapeTool_0)
	{
		double num = closeShapeTool_0.BoundingBox.Width * 0.2;
		if (num < 25.0)
		{
			num = closeShapeTool_0.BoundingBox.Width;
		}
		else
		{
			if (num > closeShapeTool_0.BoundingBox.Width)
			{
				num = closeShapeTool_0.BoundingBox.Width;
			}
			if (num > 100.0)
			{
				num = 100.0;
			}
		}
		return num;
	}

	private List<CAMShapeTool> method_27(ICanvas icanvas_0, List<NestingShapeGroup> list_10, IEnumerable<CAMShapeTool> ienumerable_0, NestingTaskContext nestingTaskContext_1, List<string> list_11, int int_5)
	{
		WPFCamCanvas wpfcamCanvas_ = icanvas_0 as WPFCamCanvas;
		if (wpfcamCanvas_ == null)
		{
			return new List<CAMShapeTool>();
		}
		list_0.Clear();
		wpfcamCanvas_.ClearAll();
		list_10 = NestingShapesOrderManager.GetOrderedShapesGroup(list_10);
		list_0.AddRange(list_10);
		icanvas_0.DataModel.Clear();
		nestingTaskContext_0 = nestingTaskContext_1;
		int_0 = ienumerable_0.Count();
		double num = double_6 * 2.0;
		SizeF sizeF_ = default;
		wpfcamCanvas_.CurrentSheetReplicateCount = 1;
		List<CAMShapeTool> list_12 = method_17(ienumerable_0);
		method_28(list_12);
		bool flag = true;
		while (ienumerable_0.Count() > 0)
		{
			if (list_12.Count == 0)
			{
				list_12 = method_17(ienumerable_0);
				method_28(list_12);
			}
			if (int_4 <= list_11.Count)
			{
				wpfcamCanvas_.DataModel.DeleteAllObject();
				wpfcamCanvas_.ClearAll();
				if (flag)
				{
					wpfcamCanvas_.InitNewSheet();
				}
				list_4.Clear();
				wpfcamCanvas_.DataModel.DeleteAllObject();
				string text = list_11[int_4 - 1];
				int num2 = 1;
				SheetHelper.LoadSheet(text, out var sheetInfo_);
				list_4.AddRange(sheetInfo_.GetAllCamShapes());
				num2 = sheetInfo_.ReplicationCount;
				wpfcamCanvas_.CurrentSheetName = text;
				wpfcamCanvas_.CurrentSheetReplicateCount = num2;
				UnitPoint unitPoint = new UnitPoint(0.0 - double_2, 0.0 - double_3);
				foreach (CAMShapeTool item in list_4)
				{
					item.MoveShape(unitPoint);
					item.UpdateMeasurementsAndLocation();
					if (item is IStaticObject)
					{
						wpfcamCanvas_.DataModel.InformerLayer.AddObject(item);
						continue;
					}
					wpfcamCanvas_.DataModel.AddObject(item);
					list_9.Add(item);
				}
				wpfcamCanvas_.DoInvalidate();
			}
			else
			{
				wpfcamCanvas_.CurrentSheetReplicateCount = 1;
			}
			list_7.Clear();
			Dictionary<int, RectangleF> dictionary_ = new Dictionary<int, RectangleF>();
			while (list_12.Count > 0)
			{
				for (int i = 0; i < list_10.Count; i++)
				{
					method_1(wpfcamCanvas_);
					list_5.Clear();
					list_6.Clear();
					list_8.Clear();
					bool flag2 = true;
					NestingShapeGroup nestingShapeGroup_ = list_10[i];
					list_1.Add(nestingShapeGroup_);
					smethod_4(ienumerable_0, nestingShapeGroup_);
					if (nestingShapeGroup_.PossibleQuantity == 0 || nestingShapeGroup_.BoundingRect.Width > rectangleF_0.Width || nestingShapeGroup_.BoundingRect.Width > rectangleF_0.Width)
					{
						continue;
					}
					List<CAMShapeTool> shapes = new List<CAMShapeTool>();
					nestingShapeGroup_.Shapes.ForEach((CAMShapeTool camshapeTool_0) =>
					{
						shapes.Add(camshapeTool_0.Clone() as CAMShapeTool);
					});
					if (list_4.Count == 0)
					{
						wpfcamCanvas_.ToolPath.Clear();
						int int_6 = nestingShapeGroup_.PossibleQuantity;
						shapes = nestingShapeGroup_.Shapes.ToList();
						sizeF_ = nestingShapeGroup_.ArrayOffset;
						if (shapes.Count == 0)
						{
							list_12 = method_17(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
							{
								list_12.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
							});
							continue;
						}
						if (shapes.Count == 1 && shapes[0].CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
						{
							shapes = method_51(wpfcamCanvas_, shapes[0], rectangleF_0, int_6);
						}
						shapes = smethod_0(shapes, nestingShapeGroup_.PossibleQuantity, rectangleF_0, wpfcamCanvas_, out sizeF_);
						method_5(sizeF_.Height, sizeF_.Width, shapes, wpfcamCanvas_, ref int_6);
						flag2 = false;
						method_8(int_6, nestingShapeGroup_, ref ienumerable_0);
						wpfcamCanvas_.DoInvalidate();
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_6;
						if (nestingShapeGroup_.PossibleQuantity <= 0)
						{
							list_12 = method_17(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
							{
								list_12.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
							});
						}
						dictionary_[i] = RectangleF.Null;
					}
					if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
					{
						int int_6 = nestingShapeGroup_.PossibleQuantity;
						method_32(ref nestingShapeGroup_, wpfcamCanvas_, ref int_6);
						wpfcamCanvas_.DoInvalidate();
						method_8(int_6, nestingShapeGroup_, ref ienumerable_0);
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_6;
					}
					if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
					{
						RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_4);
						method_24(ref dictionary_, i, boundingRectangleCached);
						double num3 = boundingRectangleCached.Right + num;
						RectangleF rectangleF_ = new RectangleF(num3, rectangleF_0.Top, rectangleF_0.Right - num3, rectangleF_0.Height);
						int int_6 = nestingShapeGroup_.PossibleQuantity;
						if (shapes.Count == 1 && shapes[0].CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
						{
							shapes = method_51(wpfcamCanvas_, shapes[0], rectangleF_, int_6);
						}
						shapes = smethod_0(shapes, int_6, rectangleF_, wpfcamCanvas_, out sizeF_);
						if (!method_6(ref wpfcamCanvas_, ref shapes, ref int_6, rectangleF_, sizeF_))
						{
							list_12 = method_17(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
							{
								list_12.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
							});
						}
						method_8(int_6, nestingShapeGroup_, ref ienumerable_0);
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_6;
						wpfcamCanvas_.DoInvalidate();
					}
					method_34(wpfcamCanvas_, ref ienumerable_0, num);
					wpfcamCanvas_.DoInvalidate();
					list_12 = method_17(ienumerable_0);
					list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
					{
						list_12.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
					});
					List<CAMShapeTool> list = ienumerable_0.ToList();
					method_45(wpfcamCanvas_, list, sizeF_.Height, sizeF_.Width);
					ienumerable_0 = list;
					list_12 = method_17(ienumerable_0);
					list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
					{
						list_12.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
					});
					if (list_8.Count > 0)
					{
						list_7.AddRange(list_8);
					}
				}
			}
			for (int num4 = 0; num4 < list_10.Count; num4++)
			{
				if (dictionary_.TryGetValue(num4, out var value))
				{
					bool flag3 = true;
					NestingShapeGroup nestingShapeGroup_2 = list_10[num4];
					list_1.Add(nestingShapeGroup_2);
					smethod_4(ienumerable_0, nestingShapeGroup_2);
					if (nestingShapeGroup_2.PossibleQuantity != 0 && nestingShapeGroup_2.PossibleQuantity > 0 && flag3)
					{
						int int_7 = nestingShapeGroup_2.PossibleQuantity;
						method_33(ref nestingShapeGroup_2, wpfcamCanvas_, ref int_7, value);
						wpfcamCanvas_.DoInvalidate();
						method_8(int_7, nestingShapeGroup_2, ref ienumerable_0);
						nestingShapeGroup_2.PossibleQuantity -= nestingShapeGroup_2.PossibleQuantity - int_7;
					}
				}
			}
			if (wpfcamCanvas_.DataModel.ActiveDrawingObjects.Count > 0)
			{
				NestingHelper.MoveShapesBySheetLeftBottomMargins(wpfcamCanvas_, unitPoint_0, bool_0: true);
				wpfcamCanvas_.CurrentSheetReplicateCount = method_11(wpfcamCanvas_, ref ienumerable_0);
				method_0(wpfcamCanvas_.DataModel.ActiveDrawingObjects.Count * (wpfcamCanvas_.CurrentSheetReplicateCount - 1));
				wpfcamCanvas_.DataModel.DeselectedAllShapes();
				if (list_11.Count > int_4 - 1)
				{
					method_16(list_11[int_4 - 1], wpfcamCanvas_);
					wpfcamCanvas_.CurrentSheetName = list_11[int_4 - 1];
				}
				else
				{
					wpfcamCanvas_.CurrentSheetName = method_15(wpfcamCanvas_);
				}
				int_4++;
				if (list_0.Count <= 0 || ienumerable_0.Count() == 0)
				{
					break;
				}
				if (int_4 > list_11.Count)
				{
					NestingHelper.MoveShapesToZeroLocation(wpfcamCanvas_.ActiveWithInformerDrawingObjects.Cast<CAMShapeTool>());
					List<CAMShapeTool> list2 = method_30(ref wpfcamCanvas_, ref ienumerable_0, out var list_13, out var list_14);
					NestingHelper.MoveShapesToZeroLocation(list2);
					list_4.Clear();
					list_7.Clear();
					list_9.Clear();
					wpfcamCanvas_.DataModel.DeleteAllObject();
					wpfcamCanvas_.CurrentSheetReplicateCount = 1;
					method_3(wpfcamCanvas_, list2);
					list2.ForEach(method_19);
					list_7.AddRange(list_13);
					list_9.AddRange(list_14);
				}
				else
				{
					list_4.Clear();
					list_7.Clear();
					list_9.Clear();
				}
				list_12 = method_17(ienumerable_0);
				list_1.Clear();
				if (ienumerable_0.Count() == 0)
				{
					NestingHelper.MoveShapesBySheetLeftBottomMargins(wpfcamCanvas_, unitPoint_0, bool_0: true);
					wpfcamCanvas_.DataModel.DeselectedAllShapes();
					wpfcamCanvas_.CurrentSheetName = method_15(wpfcamCanvas_);
					int_4++;
					break;
				}
			}
			else
			{
				flag = false;
				wpfcamCanvas_.ClearAll();
			}
		}
		return ienumerable_0.ToList();
	}

	private void method_28(List<CAMShapeTool> list_10)
	{
		list_10.ForEach((CAMShapeTool camshapeTool_2) =>
		{
			camshapeTool_2.RotateShape(0.0 - camshapeTool_2.RotationAngle, camshapeTool_2.BoundingBoxCenter);
			camshapeTool_2.Rotation = 1;
			NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
		});
		double double_0 = double_6 * 2.0;
		list_3.Clear();
		list_2.Clear();
		foreach (CAMShapeTool item in list_10)
		{
			CAMShapeTool camshapeTool_ = new ShapeHelperExtended().OffsetCamShape(item.Clone() as CAMShapeTool, double_0, out var _, bool_1: true);
			List<CAMShapeTool> list = NestingHelper.CreateRotations(camshapeTool_);
			list.ForEach((CAMShapeTool camshapeTool_2) =>
			{
				NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_2, 0.0 - double_0, 0.0 - double_0);
			});
			list_2.Add(list);
			List<CAMShapeTool> list2 = NestingHelper.CreateRotations(item.Clone() as CAMShapeTool);
			list2.ForEach((CAMShapeTool camshapeTool_2) =>
			{
				NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
			});
			list_3.Add(list2);
		}
	}

	private void method_29(ICanvas icanvas_0)
	{
		if (icanvas_0 is WPFCamCanvas wPFCamCanvas)
		{
			double_3 = wPFCamCanvas.ConfigurationSettings.SheetTopMargin;
			double_2 = wPFCamCanvas.ConfigurationSettings.SheetLeftMargin;
			double_4 = wPFCamCanvas.ConfigurationSettings.SheetBottomMargin;
			double_5 = wPFCamCanvas.ConfigurationSettings.SheetRightMargin;
			unitPoint_0 = new UnitPoint(double_2, double_4);
			double_0 = wPFCamCanvas.ConfigurationSettings.SheetHeight - double_3 - double_4;
			double_1 = wPFCamCanvas.ConfigurationSettings.SheetWidth - double_2 - double_5;
			double_6 = wPFCamCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0;
			double_7 = wPFCamCanvas.ConfigurationSettings.CuttingOffset / 2.0;
			int_2 = wPFCamCanvas.ConfigurationSettings.NoOfRotations;
			double_10 = wPFCamCanvas.ConfigurationSettings.FirstRotation;
			double_11 = wPFCamCanvas.ConfigurationSettings.SecondRotation;
			double_12 = wPFCamCanvas.ConfigurationSettings.ThirdRotation;
			double_13 = wPFCamCanvas.ConfigurationSettings.FourthRotation;
			double_8 = wPFCamCanvas.ConfigurationSettings.HorizontalScanDistance;
			double_9 = wPFCamCanvas.ConfigurationSettings.VerticalScanDistance;
			rectangleF_0 = new RectangleF(0.0, 0.0, double_1, double_0);
			int_3 = ((wPFCamCanvas.ConfigurationSettings.ShapesDisplayCount == 0) ? 1 : wPFCamCanvas.ConfigurationSettings.ShapesDisplayCount);
			IDrawObject.BoundingRectCount = 0;
			CanvasRectangle = wPFCamCanvas.CanvasRect;
			wPFCamCanvas.DataModel.DeleteAllObject();
		}
	}

	private List<CAMShapeTool> method_30(ref WPFCamCanvas wpfcamCanvas_0, ref IEnumerable<CAMShapeTool> ienumerable_0, out List<Class469> list_10, out List<CAMShapeTool> list_11)
	{
		List<CAMShapeTool> list = ienumerable_0.ToList();
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		list_10 = new List<Class469>();
		list_11 = new List<CAMShapeTool>();
		list_1.Clear();
		List<CAMShapeTool> source = method_18(wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList());
		source = source.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.Clone() as CAMShapeTool).ToList();
		source.ForEach((CAMShapeTool cAMShapeTool) =>
		{
			cAMShapeTool.RotateShape(cAMShapeTool.RotationAngle, cAMShapeTool.BoundingBoxCenter);
		});
		source = method_18(source);
		for (int num = 0; num < source.Count; num++)
		{
			CAMShapeTool camshapeTool_0 = source[num];
			int num2 = Enumerable.Count(list, (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
			if (num2 == 0)
			{
				break;
			}
			bool flag = false;
			int int_0 = Enumerable.Count(list_9, (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
			if (int_0 > num2)
			{
				int_0 = num2;
				flag = true;
			}
			if (int_0 > 0)
			{
				IEnumerable<CAMShapeTool> collection = from cAMShapeTool in list_9.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id).Take(int_0)
					select cAMShapeTool.Clone() as CAMShapeTool;
				list_11.AddRange(collection);
				list2.AddRange(collection);
				List<CAMShapeTool> list3 = list.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id).ToList();
				list.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
				list3.RemoveRange(0, int_0);
				list.AddRange(list3);
				if (flag)
				{
					break;
				}
				num2 -= int_0;
			}
			List<Class469> list4 = smethod_10(list_7, camshapeTool_0);
			list4.ForEach((Class469 class469_0) =>
			{
				class469_0.List_0.ForEach((Class470 class470_0) =>
				{
					class470_0.List_0.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						if (cAMShapeTool.Id == camshapeTool_0.Id)
						{
							int_0++;
						}
					});
				});
			});
			foreach (Class469 item in list4)
			{
				Class469 @class = new Class469();
				foreach (Class470 item2 in item.List_0)
				{
					Class470 class2 = new Class470();
					for (int num3 = 0; num3 < item2.List_0.Count; num3++)
					{
						CAMShapeTool camshapeTool_1 = item2.List_0[num3];
						if (Enumerable.Count(list, (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id) == 0)
						{
							break;
						}
						class2.method_1(camshapeTool_1.Clone() as CAMShapeTool);
						list.Remove(list.First((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id));
						list2.Add(camshapeTool_1.Clone() as CAMShapeTool);
						if (camshapeTool_1.Id == camshapeTool_0.Id)
						{
							num2--;
						}
						if (num2 == 0 && num3 < item2.List_0.Count - 1 && item2.List_0[num3 + 1].Id == camshapeTool_0.Id)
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
						flag = num2 == 0;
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
		NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
		int num = 0;
		List<CAMShapeTool> list = list_10.Where((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id).ToList();
		List<CAMShapeTool> list2 = method_17(list_11);
		list2.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id);
		while (num < list.Count)
		{
			list2.Insert(0, camshapeTool_0);
			NestingShapeGroup nestingShapeGroup = method_4(list2.ToList(), double_14, list_11);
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
			smethod_5(list_11, nestingShapeGroup2);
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
				smethod_6(list_13, cAMShapeTool.RotationAngle, wpfcamCanvas_0);
				NestingHelper.MoveShapesCenterToSpecificLocation(ref list_13, cAMShapeTool.BoundingBoxCenter);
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
			list2 = method_17(list_11);
			list2.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id);
		}
	}

	private static List<Class469> smethod_10(List<Class469> list_10, CAMShapeTool camshapeTool_0)
	{
		List<Class469> list = new List<Class469>();
		return list_10.Where((Class469 class469_0) => class469_0.List_0[0].List_0[0].Id == camshapeTool_0.Id).ToList();
	}

	private void method_32(ref NestingShapeGroup nestingShapeGroup_0, WPFCamCanvas wpfcamCanvas_0, ref int int_5)
	{
		double num = double_6 * 2.0;
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		if (currentSheetReplicateCount > int_5)
		{
			return;
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		nestingShapeGroup_0.Shapes.ForEach(list.Add);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list[i];
			CAMShapeTool cAMShapeTool2 = method_36(cAMShapeTool);
			cAMShapeTool2.Move(cAMShapeTool.BoundingBoxCenter - cAMShapeTool2.BoundingBoxCenter);
			cAMShapeTool2.UpdateMeasurements();
			list2.Add(cAMShapeTool2);
		}
		CAMShapeTool camshapeTool_ = list2.First().Clone() as CAMShapeTool;
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		List<CAMShapeTool> source = method_38(camshapeTool_);
		NestingHelper.FilterRotations(ref source, this.rectangleF_0);
		List<CAMShapeTool> list4 = source.ToList();
		int_5 = nestingShapeGroup_0.PossibleQuantity;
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
					NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_3, 0.0 - num, 0.0 - num);
				}
				else if (array[j] != null)
				{
					NestingHelper.MoveShapeTo(ref camshapeTool_3, ref array[j]);
				}
				else
				{
					NestingHelper.MoveShapeTo(ref camshapeTool_3, ref camshapeTool_2);
				}
				NestingHelper.MoveAndUpdateShape(ref camshapeTool_3, camshapeTool_3.DistanceOffset);
				if (!method_12(list_4, camshapeTool_3, 0))
				{
					array[j] = camshapeTool_3;
					continue;
				}
				NestingHelper.MoveAndUpdateShape(ref camshapeTool_3, camshapeTool_3.DistanceOffset);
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
			List<CAMShapeTool> list_0 = new List<CAMShapeTool>();
			list2.ForEach((CAMShapeTool cAMShapeTool12) =>
			{
				list_0.Add(cAMShapeTool12.Clone() as CAMShapeTool);
			});
			List<CAMShapeTool> list_1 = new List<CAMShapeTool>();
			list.ForEach((CAMShapeTool cAMShapeTool12) =>
			{
				list_1.Add(cAMShapeTool12.Clone() as CAMShapeTool);
			});
			int num2 = cAMShapeTool3.Rotation - list_0[0].Rotation;
			if (num2 < 0)
			{
				num2 = 4 + num2;
			}
			if (num2 != 0)
			{
				RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list2);
				UnitPoint referencePoint = new UnitPoint(boundingRectangleLightCached.Left + boundingRectangleLightCached.Width / 2.0, boundingRectangleLightCached.Top + boundingRectangleLightCached.Height / 2.0);
				for (int num3 = 0; num3 < list_0.Count; num3++)
				{
					CAMShapeTool cAMShapeTool4 = list_0[num3];
					cAMShapeTool4.RotateShape(num2 * 90, referencePoint);
					cAMShapeTool4.Rotation += num2;
					if (cAMShapeTool4.Rotation > 4)
					{
						cAMShapeTool4.Rotation -= 4;
					}
					CAMShapeTool cAMShapeTool5 = list_1[num3];
					cAMShapeTool5.RotateShape(num2 * 90, referencePoint);
					cAMShapeTool5.Rotation += num2;
					if (cAMShapeTool5.Rotation > 4)
					{
						cAMShapeTool5.Rotation -= 4;
					}
				}
			}
			CAMShapeTool cAMShapeTool6 = list_0.First();
			UnitPoint offSet = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - cAMShapeTool6.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - cAMShapeTool6.CurrentLocation.Top);
			for (int num4 = 0; num4 < list_0.Count; num4++)
			{
				CAMShapeTool cAMShapeTool7 = list_0[num4];
				cAMShapeTool7.Move(offSet);
				cAMShapeTool7.UpdateMeasurements();
				CAMShapeTool cAMShapeTool8 = list_1[num4];
				cAMShapeTool8.Move(cAMShapeTool7.BoundingBoxCenter - cAMShapeTool8.BoundingBoxCenter);
				cAMShapeTool8.UpdateMeasurements();
			}
			List<CAMShapeTool> list_2 = new List<CAMShapeTool>();
			RectangleLight boundingRectangleLightCached2 = RectangleHelper.GetBoundingRectangleLightCached(list_4);
			double num5 = ((boundingRectangleLightCached2.Left == double_2) ? 0.0 : boundingRectangleLightCached2.Left);
			double num6 = Math.Min(boundingRectangleLightCached2.Right, this.rectangleF_0.Right);
			ref RectangleF reference = ref rectangleF_0;
			reference = new RectangleF(num5, boundingRectangleLightCached2.Bottom + num, num6 + double_6, this.rectangleF_0.Bottom - boundingRectangleLightCached2.Bottom);
			for (int num7 = 0; num7 < list_0.Count; num7++)
			{
				CAMShapeTool cAMShapeTool9 = list_0[num7];
				CAMShapeTool camshapeTool_4 = list_1[num7];
				if (!rectangleF_0.Contains(camshapeTool_4.CurrentLocation))
				{
					continue;
				}
				bool flag2 = false;
				for (int num8 = 0; num8 < list_4.Count; num8++)
				{
					CAMShapeTool cAMShapeTool10 = list_4[num8];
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
					NestingHelper.MoveAndUpdateShape(ref camshapeTool_4, camshapeTool_4.DistanceOffset);
					list_2.Add(camshapeTool_4);
				}
			}
			if (list_2.Count == 0)
			{
				CAMShapeTool cAMShapeTool11 = method_37(cAMShapeTool3);
				cAMShapeTool11.Move(cAMShapeTool3.BoundingBoxCenter - cAMShapeTool11.BoundingBoxCenter);
				cAMShapeTool11.UpdateMeasurements();
				method_2(wpfcamCanvas_0, cAMShapeTool11);
				method_19(cAMShapeTool11);
				list_9.Add(cAMShapeTool11);
				int_5 -= currentSheetReplicateCount;
				if (int_5 >= currentSheetReplicateCount)
				{
					list3.Add(cAMShapeTool3);
					continue;
				}
				break;
			}
			bool bool_0 = rectangleF_0.Height > cAMShapeTool3.CurrentLocation.Height && rectangleF_0.Width > cAMShapeTool3.CurrentLocation.Width;
			if (bool_0)
			{
				Parallel.ForEach(list_4, (CAMShapeTool cAMShapeTool12, ParallelLoopState parallelLoopState_0) =>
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
					list_2 = smethod_0(list_2, int_5, rectangleF_0, wpfcamCanvas_0, out sizeF_);
					int num9 = int_5;
					if (method_6(ref wpfcamCanvas_0, ref list_2, ref int_5, rectangleF_0, sizeF_))
					{
						if (int_5 <= 0 || num9 == int_5)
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
			foreach (CAMShapeTool item in list_2)
			{
				method_2(wpfcamCanvas_0, item);
				method_19(item);
				list_9.Add(item);
				if (int_5 >= currentSheetReplicateCount)
				{
					int_5 -= currentSheetReplicateCount;
				}
				else
				{
					int_5 = 0;
				}
				if (int_5 < currentSheetReplicateCount)
				{
					break;
				}
			}
			if (int_5 >= currentSheetReplicateCount)
			{
				continue;
			}
			break;
		}
	}

	private void method_33(ref NestingShapeGroup nestingShapeGroup_0, WPFCamCanvas wpfcamCanvas_0, ref int int_5, RectangleF rectangleF_2)
	{
		double num = double_6 * 2.0;
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		if (currentSheetReplicateCount > int_5)
		{
			return;
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		nestingShapeGroup_0.Shapes.ForEach(list.Add);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list[i];
			CAMShapeTool cAMShapeTool2 = method_36(cAMShapeTool);
			cAMShapeTool2.Move(cAMShapeTool.BoundingBoxCenter - cAMShapeTool2.BoundingBoxCenter);
			cAMShapeTool2.UpdateMeasurements();
			list2.Add(cAMShapeTool2);
		}
		CAMShapeTool camshapeTool_ = list2.First().Clone() as CAMShapeTool;
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		List<CAMShapeTool> source = method_38(camshapeTool_);
		NestingHelper.FilterRotations(ref source, rectangleF_0);
		List<CAMShapeTool> list4 = source.ToList();
		int_5 = nestingShapeGroup_0.PossibleQuantity;
		list3 = new List<CAMShapeTool>();
		bool flag = true;
		CAMShapeTool camshapeTool_2 = new CAMShapeTool();
		CAMShapeTool[] array = new CAMShapeTool[list4.Count];
		RectangleF rectangleF_3 = default;
		while (flag)
		{
			List<CAMShapeTool> list5 = new List<CAMShapeTool>();
			for (int j = 0; j < list4.Count; j++)
			{
				method_1(wpfcamCanvas_0);
				CAMShapeTool camshapeTool_3 = list4[j].Clone() as CAMShapeTool;
				if (list3.Count == 0)
				{
					if (rectangleF_2 == RectangleF.Null)
					{
						NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_3, 0.0 - num, 0.0 - num);
					}
					else
					{
						NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_3, rectangleF_2.Right, rectangleF_2.Top);
					}
				}
				else if (array[j] != null)
				{
					NestingHelper.MoveShapeTo(ref camshapeTool_3, ref array[j]);
				}
				else
				{
					NestingHelper.MoveShapeTo(ref camshapeTool_3, ref camshapeTool_2);
				}
				NestingHelper.MoveAndUpdateShape(ref camshapeTool_3, camshapeTool_3.DistanceOffset);
				if (!method_12(list_4, camshapeTool_3, 0))
				{
					array[j] = camshapeTool_3;
					continue;
				}
				NestingHelper.MoveAndUpdateShape(ref camshapeTool_3, camshapeTool_3.DistanceOffset);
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
			List<CAMShapeTool> list_0 = new List<CAMShapeTool>();
			list2.ForEach((CAMShapeTool cAMShapeTool12) =>
			{
				list_0.Add(cAMShapeTool12.Clone() as CAMShapeTool);
			});
			List<CAMShapeTool> list_1 = new List<CAMShapeTool>();
			list.ForEach((CAMShapeTool cAMShapeTool12) =>
			{
				list_1.Add(cAMShapeTool12.Clone() as CAMShapeTool);
			});
			int num2 = cAMShapeTool3.Rotation - list_0[0].Rotation;
			if (num2 < 0)
			{
				num2 = 4 + num2;
			}
			if (num2 != 0)
			{
				RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list2);
				UnitPoint referencePoint = new UnitPoint(boundingRectangleLightCached.Left + boundingRectangleLightCached.Width / 2.0, boundingRectangleLightCached.Top + boundingRectangleLightCached.Height / 2.0);
				for (int num3 = 0; num3 < list_0.Count; num3++)
				{
					CAMShapeTool cAMShapeTool4 = list_0[num3];
					cAMShapeTool4.RotateShape(num2 * 90, referencePoint);
					cAMShapeTool4.Rotation += num2;
					if (cAMShapeTool4.Rotation > 4)
					{
						cAMShapeTool4.Rotation -= 4;
					}
					CAMShapeTool cAMShapeTool5 = list_1[num3];
					cAMShapeTool5.RotateShape(num2 * 90, referencePoint);
					cAMShapeTool5.Rotation += num2;
					if (cAMShapeTool5.Rotation > 4)
					{
						cAMShapeTool5.Rotation -= 4;
					}
				}
			}
			CAMShapeTool cAMShapeTool6 = list_0.First();
			UnitPoint offSet = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - cAMShapeTool6.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - cAMShapeTool6.CurrentLocation.Top);
			for (int num4 = 0; num4 < list_0.Count; num4++)
			{
				CAMShapeTool cAMShapeTool7 = list_0[num4];
				cAMShapeTool7.Move(offSet);
				cAMShapeTool7.UpdateMeasurements();
				CAMShapeTool cAMShapeTool8 = list_1[num4];
				cAMShapeTool8.Move(cAMShapeTool7.BoundingBoxCenter - cAMShapeTool8.BoundingBoxCenter);
				cAMShapeTool8.UpdateMeasurements();
			}
			List<CAMShapeTool> list_2 = new List<CAMShapeTool>();
			RectangleLight boundingRectangleLightCached2 = RectangleHelper.GetBoundingRectangleLightCached(list_4);
			double num5 = ((boundingRectangleLightCached2.Left == double_2) ? 0.0 : boundingRectangleLightCached2.Left);
			double num6 = Math.Min(boundingRectangleLightCached2.Right, rectangleF_0.Right);
			ref RectangleF reference = ref rectangleF_3;
			reference = new RectangleF(num5, boundingRectangleLightCached2.Bottom + num, num6 + double_6, rectangleF_0.Bottom - boundingRectangleLightCached2.Bottom);
			for (int num7 = 0; num7 < list_0.Count; num7++)
			{
				CAMShapeTool cAMShapeTool9 = list_0[num7];
				CAMShapeTool camshapeTool_4 = list_1[num7];
				if (!rectangleF_3.Contains(camshapeTool_4.CurrentLocation))
				{
					continue;
				}
				bool flag2 = false;
				for (int num8 = 0; num8 < list_4.Count; num8++)
				{
					CAMShapeTool cAMShapeTool10 = list_4[num8];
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
					NestingHelper.MoveAndUpdateShape(ref camshapeTool_4, camshapeTool_4.DistanceOffset);
					list_2.Add(camshapeTool_4);
				}
			}
			if (list_2.Count == 0)
			{
				CAMShapeTool cAMShapeTool11 = method_37(cAMShapeTool3);
				cAMShapeTool11.Move(cAMShapeTool3.BoundingBoxCenter - cAMShapeTool11.BoundingBoxCenter);
				cAMShapeTool11.UpdateMeasurements();
				method_2(wpfcamCanvas_0, cAMShapeTool11);
				method_19(cAMShapeTool11);
				list_9.Add(cAMShapeTool11);
				int_5 -= currentSheetReplicateCount;
				if (int_5 >= currentSheetReplicateCount)
				{
					list3.Add(cAMShapeTool3);
					continue;
				}
				break;
			}
			bool bool_0 = rectangleF_3.Height > cAMShapeTool3.CurrentLocation.Height && rectangleF_3.Width > cAMShapeTool3.CurrentLocation.Width;
			if (bool_0)
			{
				Parallel.ForEach(list_4, (CAMShapeTool cAMShapeTool12, ParallelLoopState parallelLoopState_0) =>
				{
					if (rectangleF_3.IntersectsWith(cAMShapeTool12.CurrentLocation))
					{
						bool_0 = false;
						parallelLoopState_0.Stop();
					}
				});
				if (bool_0)
				{
					SizeF sizeF_ = default;
					list_2 = smethod_0(list_2, int_5, rectangleF_3, wpfcamCanvas_0, out sizeF_);
					int num9 = int_5;
					if (method_6(ref wpfcamCanvas_0, ref list_2, ref int_5, rectangleF_3, sizeF_))
					{
						if (int_5 <= 0 || num9 == int_5)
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
			foreach (CAMShapeTool item in list_2)
			{
				method_2(wpfcamCanvas_0, item);
				method_19(item);
				list_9.Add(item);
				if (int_5 >= currentSheetReplicateCount)
				{
					int_5 -= currentSheetReplicateCount;
				}
				else
				{
					int_5 = 0;
				}
				if (int_5 < currentSheetReplicateCount)
				{
					break;
				}
			}
			if (int_5 >= currentSheetReplicateCount)
			{
				continue;
			}
			break;
		}
	}

	private void method_34(WPFCamCanvas wpfcamCanvas_0, ref IEnumerable<CAMShapeTool> ienumerable_0, double double_14)
	{
		if (wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count == 0)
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
		NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
		int num = 0;
		List<CAMShapeTool> list = list_4.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id).ToList();
		List<CAMShapeTool> list2 = method_17(ienumerable_0);
		list2.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
		while (num < list.Count)
		{
			list2.Insert(0, camshapeTool_0);
			NestingShapeGroup nestingShapeGroup = method_4(list2.ToList(), double_14, ienumerable_0);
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
			smethod_5(ienumerable_0, nestingShapeGroup2);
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
				smethod_6(list_1, shape.RotationAngle, wpfcamCanvas_0);
				IEnumerable<CAMShapeTool> enumerable = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => !string.Equals(idrawObject_0.Id, shape.Id)).Cast<CAMShapeTool>();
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
				NestingHelper.MoveShapesCenterToSpecificLocation(ref list_1, shape.BoundingBoxCenter);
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
			method_9(num2, nestingShapeGroup2, ref ienumerable_0);
			list2 = method_17(ienumerable_0);
			list2.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
		}
	}

	private void method_35(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10, ref IEnumerable<CAMShapeTool> ienumerable_0, double double_14)
	{
		if (wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count == 0)
		{
			return;
		}
		CAMShapeTool camshapeTool_0 = list_4.Last().Clone() as CAMShapeTool;
		if (camshapeTool_0 == null || camshapeTool_0.Id != list_1.Last().Shapes[0].Id)
		{
			return;
		}
		camshapeTool_0.RotateShape(0.0 - camshapeTool_0.RotationAngle, camshapeTool_0.BoundingBoxCenter);
		camshapeTool_0.UpdateMeasurements();
		camshapeTool_0.Rotation = 0;
		NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
		int num = 0;
		List<CAMShapeTool> list = method_17(ienumerable_0);
		list.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
		while (num < list_10.Count)
		{
			list.Insert(0, camshapeTool_0);
			NestingShapeGroup nestingShapeGroup = method_4(list.ToList(), double_14, ienumerable_0);
			if (nestingShapeGroup.Shapes.Count < 2)
			{
				break;
			}
			List<CAMShapeTool> list_11 = new List<CAMShapeTool>();
			nestingShapeGroup.Shapes.Skip(1).ToList().ForEach((CAMShapeTool cAMShapeTool) =>
			{
				list_11.Add(cAMShapeTool.Clone() as CAMShapeTool);
			});
			NestingShapeGroup nestingShapeGroup2 = new NestingShapeGroup(list_11, double_14);
			smethod_5(ienumerable_0, nestingShapeGroup2);
			int num2 = (nestingShapeGroup2.PossibleQuantity = Math.Floor(nestingShapeGroup2.PossibleQuantity.ConvertToSingleSafe() / wpfcamCanvas_0.CurrentSheetReplicateCount.ConvertToSingleSafe()).ConvertToInt32Safe());
			if (num2 == 0)
			{
				break;
			}
			int num4 = num2;
			for (int num5 = num; num5 < list_10.Count; num5++)
			{
				CAMShapeTool shape = list_10[num5];
				List<CAMShapeTool> list_12 = new List<CAMShapeTool>();
				nestingShapeGroup.Shapes.ForEach((CAMShapeTool cAMShapeTool) =>
				{
					list_12.Add(cAMShapeTool.Clone() as CAMShapeTool);
				});
				smethod_6(list_12, shape.RotationAngle, wpfcamCanvas_0);
				IEnumerable<CAMShapeTool> enumerable = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => !string.Equals(idrawObject_0.Id, shape.Id)).Cast<CAMShapeTool>();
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
				NestingHelper.MoveShapesCenterToSpecificLocation(ref list_12, shape.BoundingBoxCenter);
				list_12.RemoveAt(0);
				method_3(wpfcamCanvas_0, list_12);
				num2--;
				num++;
				if (num5 == list_10.Count - 1 || num2 == 0)
				{
					break;
				}
			}
			wpfcamCanvas_0.DoInvalidate();
			int num6 = (num4 - num2) * wpfcamCanvas_0.CurrentSheetReplicateCount;
			num2 = nestingShapeGroup2.PossibleQuantity - num6;
			method_9(num2, nestingShapeGroup2, ref ienumerable_0);
			list = method_17(ienumerable_0);
			list.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
		}
	}

	private CAMShapeTool method_36(CAMShapeTool camshapeTool_0)
	{
		return list_2.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id).First((CAMShapeTool cAMShapeTool) => cAMShapeTool.Rotation == camshapeTool_0.Rotation).Clone() as CAMShapeTool;
	}

	private CAMShapeTool method_37(CAMShapeTool camshapeTool_0)
	{
		return list_3.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id).First((CAMShapeTool cAMShapeTool) => cAMShapeTool.Rotation == camshapeTool_0.Rotation).Clone() as CAMShapeTool;
	}

	private List<CAMShapeTool> method_38(CAMShapeTool camshapeTool_0)
	{
		return (from cAMShapeTool in list_2.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id)
			select cAMShapeTool.Clone() as CAMShapeTool).ToList();
	}

	private List<CAMShapeTool> method_39(CAMShapeTool camshapeTool_0)
	{
		return (from cAMShapeTool in list_3.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id)
			select cAMShapeTool.Clone() as CAMShapeTool).ToList();
	}

	private void method_40(ref CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
	{
		RectangleF boundingBox = camshapeTool_1.BoundingBox;
		if (!boundingBox.IntersectsWith(camshapeTool_0.CurrentLocation))
		{
			return;
		}
		LineParameter lineParameter_ = new LineParameter(new UnitPoint(rectangleF_0.Left, camshapeTool_0.CurrentLocation.Top + 1.0), new UnitPoint(rectangleF_0.Right, camshapeTool_0.CurrentLocation.Top + 1.0));
		List<UnitPoint> list = smethod_7(camshapeTool_0, lineParameter_);
		if (list.Count == 0)
		{
			return;
		}
		UnitPoint unitPoint = list.OrderBy((UnitPoint unitPoint_1) => unitPoint_1.YWhole).First();
		List<UnitPoint> list2 = new List<UnitPoint>();
		LineParameter lineParameter_2 = new LineParameter(new UnitPoint(unitPoint.XWhole, unitPoint.YWhole), new UnitPoint(unitPoint.XWhole, boundingBox.Bottom));
		list2.AddRange(smethod_7(camshapeTool_1, lineParameter_2));
		if (list2.Count == 0)
		{
			lineParameter_2 = new LineParameter(new UnitPoint(camshapeTool_0.CurrentLocation.Left, camshapeTool_0.CurrentLocation.Top), new UnitPoint(camshapeTool_0.CurrentLocation.Left, boundingBox.Bottom));
			list2.AddRange(smethod_7(camshapeTool_1, lineParameter_2));
			if (list2.Count == 0)
			{
				lineParameter_2 = new LineParameter(new UnitPoint(camshapeTool_0.CurrentLocation.Left, camshapeTool_0.CurrentLocation.Top), new UnitPoint(camshapeTool_0.CurrentLocation.Left, boundingBox.Bottom));
				list2.AddRange(smethod_7(camshapeTool_1, lineParameter_2));
				if (list2.Count == 0)
				{
					return;
				}
			}
		}
		double yWhole = list2.OrderByDescending((UnitPoint unitPoint_1) => unitPoint_1.YWhole).First().YWhole;
		if (yWhole > camshapeTool_0.CurrentLocation.Top)
		{
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, camshapeTool_0.CurrentLocation.Left, yWhole);
		}
		if (camshapeTool_0.CurrentLocation.Bottom > rectangleF_0.Bottom)
		{
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, camshapeTool_0.CurrentLocation.Left + double_8, rectangleF_0.Top);
		}
	}

	private List<CAMShapeTool> method_41(List<CAMShapeTool> list_10, double double_14, double double_15, int int_5, List<CAMShapeTool> list_11, bool bool_1, bool bool_2)
	{
		RectangleF rectangleF_ = rectangleF_0;
		rectangleF_.Inflate(double_6 * 4.0, double_6 * 4.0);
		List<List<CAMShapeTool>> list = new List<List<CAMShapeTool>>();
		RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_10);
		UnitPoint unitPoint = new UnitPoint(boundingRectangleCached.Width / 2.0, boundingRectangleCached.Height / 2.0);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		int num = (bool_1 ? 1 : 2);
		int num2 = (bool_2 ? 1 : 2);
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				UnitPoint unitPoint2 = new UnitPoint((double)i * double_14 + unitPoint.XWhole, (double)j * double_15 + unitPoint.YWhole);
				List<CAMShapeTool> list_12 = new List<CAMShapeTool>();
				list_10.ForEach((CAMShapeTool cAMShapeTool2) =>
				{
					list_12.Add(cAMShapeTool2.Clone() as CAMShapeTool);
				});
				NestingHelper.MoveShapesCenterToSpecificLocation(ref list_12, unitPoint2);
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_12);
				if (!(boundingRectangle.Bottom > rectangleF_0.Height) && !(boundingRectangle.Right > rectangleF_0.Width))
				{
					list.Add(list_12);
					list2.AddRange(list_12);
				}
			}
		}
		CAMShapeTool camshapeTool_0 = list.First().First();
		RectangleF rectangleF_2 = RectangleHelper.GetBoundingRectangle(list.First());
		rectangleF_2.Inflate(double_6 * 4.0, double_6 * 4.0);
		List<CAMShapeTool> list3 = method_18(list_11);
		list3.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.BoundingArea > rectangleF_2.Area());
		list3.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id);
		double double_16 = RectangleHelper.GetBoundingRectangle(list2).Area() - camshapeTool_0.Area();
		list3.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Area() > double_16);
		List<CAMShapeTool> list_13 = new List<CAMShapeTool>();
		list.ForEach((List<CAMShapeTool> collection) =>
		{
			list_13.AddRange(collection);
		});
		int count = list_13.Count;
		foreach (CAMShapeTool camshapeTool_1 in list3)
		{
			CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
			List<CAMShapeTool> list_14 = method_39(camshapeTool_2);
			List<CAMShapeTool> list4 = method_38(camshapeTool_2);
			list_14 = NestingHelper.CreateRotations(list_14[0], 45.0);
			list4 = NestingHelper.CreateRotations(list4[0], 45.0);
			list_14 = NestingHelper.FilterRotations(list_14);
			list4 = list4.Where((CAMShapeTool cAMShapeTool2) => list_14.FirstOrDefault((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Rotation == cAMShapeTool2.Rotation) != null).ToList();
			list4.ForEach((CAMShapeTool camshapeTool_4) =>
			{
				NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_4, rectangleF_2.Left, rectangleF_2.Top);
			});
			bool flag = true;
			int num3 = Enumerable.Count(list_11, (CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_1.Id);
			num3 /= int_5;
			while (flag)
			{
				List<CAMShapeTool> list5 = new List<CAMShapeTool>();
				for (int num4 = 0; num4 < list4.Count; num4++)
				{
					CAMShapeTool cAMShapeTool = list4[num4];
					if (method_43(list_13, cAMShapeTool, 0, rectangleF_2, rectangleF_) && (!bool_1 || !(cAMShapeTool.BoundingBox.Right > rectangleF_2.Right)))
					{
						if (list5.Count <= num4)
						{
							list5.Add(cAMShapeTool);
						}
						else
						{
							list5[num4] = cAMShapeTool;
						}
					}
				}
				if (flag = list5.Count > 0)
				{
					CAMShapeTool camshapeTool_3 = (from cAMShapeTool2 in list5
						orderby cAMShapeTool2.CenterOfGravityPoint.XWhole, cAMShapeTool2.CenterOfGravityPoint.YWhole
						select cAMShapeTool2).First();
					camshapeTool_2 = list_14.First((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Rotation == camshapeTool_3.Rotation).Clone() as CAMShapeTool;
					UnitPoint unitPoint3 = camshapeTool_3.CenterOfGravityPoint - camshapeTool_2.CenterOfGravityPoint;
					NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, unitPoint3);
					list_13.Add(camshapeTool_2);
					num3 -= int_5;
					if (num3 < int_5)
					{
						break;
					}
				}
			}
		}
		return list_13.Skip(count).ToList();
	}

	private List<CAMShapeTool> method_42(List<CAMShapeTool> list_10, double double_14, double double_15, int int_5, List<CAMShapeTool> list_11, bool bool_1, bool bool_2)
	{
		List<CAMShapeTool> list_12 = list_11.ToList();
		RectangleF rectangleF_ = rectangleF_0;
		rectangleF_.Inflate(double_6 * 4.0, double_6 * 4.0);
		List<List<CAMShapeTool>> list = new List<List<CAMShapeTool>>();
		RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_10);
		UnitPoint unitPoint = new UnitPoint(boundingRectangleCached.Width / 2.0, boundingRectangleCached.Height / 2.0);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		int num = (bool_1 ? 1 : 2);
		int num2 = (bool_2 ? 1 : 2);
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				UnitPoint unitPoint2 = new UnitPoint((double)i * double_14 + unitPoint.XWhole, (double)j * double_15 + unitPoint.YWhole);
				List<CAMShapeTool> list_13 = new List<CAMShapeTool>();
				list_10.ForEach((CAMShapeTool cAMShapeTool3) =>
				{
					list_13.Add(cAMShapeTool3.Clone() as CAMShapeTool);
				});
				NestingHelper.MoveShapesCenterToSpecificLocation(ref list_13, unitPoint2);
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_13);
				if (!(boundingRectangle.Bottom > rectangleF_0.Height) && !(boundingRectangle.Right > rectangleF_0.Width))
				{
					list.Add(list_13);
					list2.AddRange(list_13);
				}
			}
		}
		CAMShapeTool camshapeTool_0 = list.First().First();
		RectangleF rectangleF_2 = RectangleHelper.GetBoundingRectangle(list.First());
		rectangleF_2.Inflate(double_6 * 4.0, double_6 * 4.0);
		List<CAMShapeTool> list3 = method_18(list_12);
		list3.RemoveAll((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.BoundingArea > rectangleF_2.Area());
		list3.RemoveAll((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Id == camshapeTool_0.Id);
		double double_16 = RectangleHelper.GetBoundingRectangle(list2).Area() - camshapeTool_0.Area();
		list3.RemoveAll((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Area() > double_16);
		List<CAMShapeTool> list_14 = new List<CAMShapeTool>();
		list.ForEach((List<CAMShapeTool> collection) =>
		{
			list_14.AddRange(collection);
		});
		int count = list_14.Count;
		foreach (CAMShapeTool camshapeTool_1 in list3)
		{
			CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
			if (Enumerable.Count(list_12, (CAMShapeTool cAMShapeTool3) => string.Equals(cAMShapeTool3.Id, camshapeTool_2.Id)) == 0)
			{
				continue;
			}
			List<CAMShapeTool> list_15 = method_39(camshapeTool_2);
			List<CAMShapeTool> list4 = method_38(camshapeTool_2);
			list_15 = NestingHelper.CreateRotations(list_15[0], 45.0);
			list4 = NestingHelper.CreateRotations(list4[0], 45.0);
			list_15 = NestingHelper.FilterRotations(list_15);
			list4 = list4.Where((CAMShapeTool cAMShapeTool3) => list_15.FirstOrDefault((CAMShapeTool cAMShapeTool4) => cAMShapeTool4.Rotation == cAMShapeTool3.Rotation) != null).ToList();
			list4.ForEach((CAMShapeTool camshapeTool_6) =>
			{
				NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_6, rectangleF_2.Left, rectangleF_2.Top);
			});
			bool flag = true;
			int num3 = Enumerable.Count(list_12, (CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Id == camshapeTool_1.Id);
			num3 /= int_5;
			CAMShapeTool cAMShapeTool = null;
			NestingShapeGroup nestingShapeGroup = null;
			while (flag)
			{
				List<CAMShapeTool> list5 = new List<CAMShapeTool>();
				for (int num4 = 0; num4 < list4.Count; num4++)
				{
					CAMShapeTool cAMShapeTool2 = list4[num4];
					if (method_43(list_14, cAMShapeTool2, 0, rectangleF_2, rectangleF_) && (!bool_1 || !(cAMShapeTool2.BoundingBox.Right > rectangleF_2.Right)))
					{
						if (list5.Count <= num4)
						{
							list5.Add(cAMShapeTool2);
						}
						else
						{
							list5[num4] = cAMShapeTool2;
						}
					}
				}
				if (!(flag = list5.Count > 0))
				{
					continue;
				}
				CAMShapeTool camshapeTool_3 = (from cAMShapeTool3 in list5
					orderby cAMShapeTool3.CenterOfGravityPoint.XWhole, cAMShapeTool3.CenterOfGravityPoint.YWhole
					select cAMShapeTool3).First();
				camshapeTool_2 = list_15.First((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Rotation == camshapeTool_3.Rotation).Clone() as CAMShapeTool;
				UnitPoint unitPoint3 = camshapeTool_3.CenterOfGravityPoint - camshapeTool_2.CenterOfGravityPoint;
				NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, unitPoint3);
				list_14.Add(camshapeTool_2);
				num3 -= int_5;
				CAMShapeTool camshapeTool_4 = list_12.First((CAMShapeTool cAMShapeTool3) => string.Equals(cAMShapeTool3.Id, camshapeTool_2.Id));
				list_12.Remove(camshapeTool_4);
				double double_17 = double_6 * 2.0;
				List<CAMShapeTool> list6 = new List<CAMShapeTool>();
				CAMShapeTool camshapeTool_5 = null;
				if (cAMShapeTool != null && string.Equals(cAMShapeTool.Id, camshapeTool_3.Id) && nestingShapeGroup != null && nestingShapeGroup.PossibleQuantity > 0)
				{
					List<CAMShapeTool> list7 = nestingShapeGroup.Shapes.ToList();
					camshapeTool_5 = list7.First();
					double double_18 = camshapeTool_3.RotationAngle - camshapeTool_5.RotationAngle;
					if (double_18 > 0.0)
					{
						list7.ForEach((CAMShapeTool cAMShapeTool3) =>
						{
							cAMShapeTool3.RotateShape(double_18, camshapeTool_5.BoundingBoxCenter);
						});
					}
					list6 = (from cAMShapeTool3 in list7.Skip(1)
						select cAMShapeTool3.Clone() as CAMShapeTool).ToList();
				}
				else
				{
					List<CAMShapeTool> list8 = list3.ToList();
					if (list8.Count > 0)
					{
						list8.Insert(0, camshapeTool_2);
						nestingShapeGroup = method_4(list8, double_17, list_12);
						if (nestingShapeGroup.Shapes.Count > 1)
						{
							smethod_5(list_12, nestingShapeGroup);
							list6 = (from cAMShapeTool3 in nestingShapeGroup.Shapes.Skip(1)
								select cAMShapeTool3.Clone() as CAMShapeTool).ToList();
							camshapeTool_5 = nestingShapeGroup.Shapes.First().Clone() as CAMShapeTool;
						}
					}
				}
				if (list6.Count > 0)
				{
					UnitPoint unitPoint_0 = camshapeTool_2.BoundingBoxCenter - camshapeTool_5.BoundingBoxCenter;
					list6.ForEach((CAMShapeTool cAMShapeTool3) =>
					{
						cAMShapeTool3.MoveShape(unitPoint_0);
						cAMShapeTool3.UpdateMeasurementsAndLocation();
						camshapeTool_4 = list_12.First((CAMShapeTool cAMShapeTool4) => string.Equals(cAMShapeTool4.Id, cAMShapeTool3.Id));
						list_12.Remove(camshapeTool_4);
					});
					nestingShapeGroup.PossibleQuantity--;
					list_14.AddRange(list6);
				}
				cAMShapeTool = camshapeTool_3;
				if (num3 < int_5)
				{
					break;
				}
			}
		}
		return list_14.Skip(count).ToList();
	}

	private bool method_43(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_5, RectangleF rectangleF_2, RectangleF rectangleF_3)
	{
		double num = method_26(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
		double num2 = 1.0 * CommonConstants.MMScan;
		_ = rectangleF_2.Right;
		double num3 = rectangleF_2.Bottom - double_6 * 2.0;
		num3 = RectangleHelper.GetBoundingRectangle(ilist_0.ToList()).Height;
		if (int_5 == -1)
		{
			int_5 = 0;
		}
		for (int i = int_5; i < ilist_0.Count; i++)
		{
			CAMShapeTool cAMShapeTool = ilist_0[i];
			if (!cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
			{
				continue;
			}
			ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
			if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.NotIntersect)
			{
				continue;
			}
			while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
			{
				if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide)
				{
					shapeIntersectionResult.VerticalDistance = camshapeTool_0.CurrentLocation.Height - double_6 * 2.0;
				}
				NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, shapeIntersectionResult.VerticalDistance, num2);
				if (!(camshapeTool_0.CurrentLocation.Top < rectangleF_2.Bottom))
				{
					double num4 = camshapeTool_0.CurrentLocation.Left + num;
					NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num4, rectangleF_2.Location.Y);
					shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
				}
				if (camshapeTool_0.CurrentLocation.Left <= rectangleF_2.Right)
				{
					shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
					continue;
				}
				return false;
			}
			i = -1;
		}
		if (!(camshapeTool_0.CurrentLocation.Top < num3))
		{
			return false;
		}
		if (!NestingHelper.IsShapeInsideSheet(ref rectangleF_3, camshapeTool_0))
		{
			return false;
		}
		return method_44(ilist_0, camshapeTool_0, int_5, rectangleF_2, rectangleF_3);
	}

	private bool method_44(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_5, RectangleF rectangleF_2, RectangleF rectangleF_3)
	{
		double mMScan = CommonConstants.MMScan;
		double mMScan2 = CommonConstants.MMScan;
		double right = rectangleF_2.Right;
		double bottom = rectangleF_2.Bottom;
		if (int_5 == -1)
		{
			int_5 = 0;
		}
		int num = int_5;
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
							if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide)
							{
								shapeIntersectionResult.VerticalDistance = camshapeTool_0.CurrentLocation.Height - double_6 * 2.0;
							}
							NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, shapeIntersectionResult.VerticalDistance, mMScan2);
							if (camshapeTool_0.CurrentLocation.Top > rectangleF_2.Bottom)
							{
								double num2 = camshapeTool_0.CurrentLocation.Left + mMScan;
								NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num2, rectangleF_2.Location.Y);
								shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
							}
							if (camshapeTool_0.CurrentLocation.Left <= rectangleF_2.Right)
							{
								shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
								continue;
							}
							return false;
						}
						num = -1;
					}
					else if (!(camshapeTool_0.CurrentLocation.Left <= right))
					{
						break;
					}
				}
				num++;
				continue;
			}
			if (camshapeTool_0.CurrentLocation.Top > bottom)
			{
				return false;
			}
			if (!NestingHelper.IsShapeInsideSheet(ref rectangleF_3, camshapeTool_0))
			{
				return false;
			}
			method_13(ilist_0, camshapeTool_0);
			return true;
		}
		return false;
	}

	private void method_45(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10, double double_14, double double_15)
	{
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		List<CAMShapeTool> list = null;
		for (int i = 0; i < list_8.Count; i++)
		{
			List<Class470> list2 = list_8[i].List_0;
			int num = 0;
			while (num < list2.Count)
			{
				Class470 @class = list2[num];
				int count = @class.List_0.Count;
				List<CAMShapeTool> list3 = new List<CAMShapeTool>();
				list3.AddRange(@class.List_0);
				SizeF sizeF = smethod_2(@class.List_0, wpfcamCanvas_0);
				double_14 = sizeF.Height;
				double_15 = sizeF.Width;
				bool bool_ = list_8.Count == 1;
				bool bool_2 = list2.Count == 1;
				list = method_41(list3, double_15, double_14, currentSheetReplicateCount, list_10, bool_, bool_2);
				if (list.Count == 0)
				{
					return;
				}
				List<CAMShapeTool> list4 = list.ToList();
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
				if (num2 > list2.Count - num)
				{
					num2 = list2.Count - num;
				}
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list4);
				UnitPoint unitPoint = new UnitPoint(boundingRectangle.Left, boundingRectangle.Top);
				while (true)
				{
					Class470 class2 = list2[num];
					RectangleF rectangleF = class2.RectangleF_0;
					UnitPoint unitPoint2 = new UnitPoint(rectangleF.Left - boundingRectangle.Left, rectangleF.Top - boundingRectangle.Top);
					if (list2[num].List_0.Count != count)
					{
						break;
					}
					List<CAMShapeTool> list6 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
					list6.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						cAMShapeTool.UpdateMeasurementsAndLocation();
					});
					foreach (CAMShapeTool item in list4)
					{
						CAMShapeTool camshapeTool_1 = item.Clone() as CAMShapeTool;
						int num5 = list_10.FindIndex((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id);
						if (num5 != -1)
						{
							NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint2);
							NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint);
							if (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list6, new List<CAMShapeTool> { camshapeTool_1 }) && NestingHelper.IsShapeInsideSheet(ref rectangleF_0, camshapeTool_1) && (i != list_8.Count - 1 || !(list2[num].RectangleF_0.Right < camshapeTool_1.BoundingBox.Right)))
							{
								list6.Add(camshapeTool_1);
								method_2(wpfcamCanvas_0, camshapeTool_1);
								list_10.RemoveRange(num5, currentSheetReplicateCount);
								list2[num].method_1(camshapeTool_1);
								list_4.Add(camshapeTool_1);
								wpfcamCanvas_0.DoInvalidate();
							}
							continue;
						}
						list = null;
						num2 = 0;
						break;
					}
					if (num2 == 0)
					{
						break;
					}
					num++;
					if (num >= list2.Count)
					{
						break;
					}
					if (list_10.Count == 0)
					{
						return;
					}
				}
				if (list_10.Count == 0)
				{
					return;
				}
			}
		}
	}

	private void method_46(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10, double double_14, double double_15)
	{
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		List<CAMShapeTool> list = null;
		for (int i = 0; i < list_8.Count; i++)
		{
			List<Class470> list2 = list_8[i].List_0;
			int num = 0;
			while (num < list2.Count)
			{
				Class470 @class = list2[num];
				int count = @class.List_0.Count;
				List<CAMShapeTool> list3 = new List<CAMShapeTool>();
				list3.AddRange(@class.List_0);
				SizeF sizeF = smethod_2(@class.List_0, wpfcamCanvas_0);
				double_14 = sizeF.Height;
				double_15 = sizeF.Width;
				bool bool_ = list_8.Count == 1;
				bool bool_2 = list2.Count == 1;
				list = method_41(list3, double_15, double_14, currentSheetReplicateCount, list_10, bool_, bool_2);
				if (list.Count == 0)
				{
					return;
				}
				List<CAMShapeTool> list4 = list.ToList();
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
				if (num2 > list2.Count - num)
				{
					num2 = list2.Count - num;
				}
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list4);
				UnitPoint unitPoint = new UnitPoint(boundingRectangle.Left, boundingRectangle.Top);
				bool flag;
				do
				{
					Class470 class2 = list2[num];
					RectangleF rectangleF = class2.RectangleF_0;
					UnitPoint unitPoint2 = new UnitPoint(rectangleF.Left - boundingRectangle.Left, rectangleF.Top - boundingRectangle.Top);
					if (list2[num].List_0.Count != count)
					{
						break;
					}
					List<CAMShapeTool> list6 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
					list6.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						cAMShapeTool.UpdateMeasurementsAndLocation();
					});
					flag = false;
					foreach (CAMShapeTool item in list4)
					{
						CAMShapeTool camshapeTool_1 = item.Clone() as CAMShapeTool;
						int num5 = list_10.FindIndex((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id);
						if (num5 == -1)
						{
							flag = true;
							continue;
						}
						NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint2);
						NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint);
						if (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list6, new List<CAMShapeTool> { camshapeTool_1 }) && NestingHelper.IsShapeInsideSheet(ref rectangleF_0, camshapeTool_1) && (i != list_8.Count - 1 || !(list2[num].RectangleF_0.Right < camshapeTool_1.BoundingBox.Right)))
						{
							list6.Add(camshapeTool_1);
							method_2(wpfcamCanvas_0, camshapeTool_1);
							list_10.RemoveRange(num5, currentSheetReplicateCount);
							list2[num].method_1(camshapeTool_1);
							list_4.Add(camshapeTool_1);
							wpfcamCanvas_0.DoInvalidate();
						}
					}
					if (num2 == 0)
					{
						break;
					}
					num++;
					if (num >= list2.Count)
					{
						break;
					}
					if (list_10.Count == 0)
					{
						return;
					}
				}
				while (!flag);
				if (list_10.Count == 0)
				{
					return;
				}
			}
		}
	}

	private void method_47(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10, double double_14, double double_15)
	{
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		List<CAMShapeTool> list = null;
		for (int i = 0; i < list_8.Count; i++)
		{
			List<Class470> list2 = list_8[i].List_0;
			int num = 0;
			while (num < list2.Count)
			{
				Class470 @class = list2[num];
				int count = @class.List_0.Count;
				List<CAMShapeTool> list3 = new List<CAMShapeTool>();
				string string_0 = @class.List_0[0].Id;
				list3.AddRange(@class.List_0.Where((CAMShapeTool cAMShapeTool) => string.Equals(cAMShapeTool.Id, string_0)).ToList());
				SizeF sizeF = smethod_2(@class.List_0, wpfcamCanvas_0);
				double_14 = sizeF.Height;
				double_15 = sizeF.Width;
				bool bool_ = list_8.Count == 1;
				bool bool_2 = list2.Count == 1;
				list = method_41(list3, double_15, double_14, currentSheetReplicateCount, list_10, bool_, bool_2);
				if (list.Count == 0)
				{
					return;
				}
				List<CAMShapeTool> list4 = list.ToList();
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
				if (num2 > list2.Count - num)
				{
					num2 = list2.Count - num;
				}
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list4);
				UnitPoint unitPoint = new UnitPoint(boundingRectangle.Left, boundingRectangle.Top);
				bool flag;
				do
				{
					Class470 class2 = list2[num];
					RectangleF rectangleF = class2.RectangleF_0;
					UnitPoint unitPoint2 = new UnitPoint(rectangleF.Left - boundingRectangle.Left, rectangleF.Top - boundingRectangle.Top);
					if (list2[num].List_0.Count != count)
					{
						break;
					}
					List<CAMShapeTool> list6 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
					list6.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						cAMShapeTool.UpdateMeasurementsAndLocation();
					});
					flag = false;
					foreach (CAMShapeTool item in list4)
					{
						CAMShapeTool camshapeTool_1 = item.Clone() as CAMShapeTool;
						int num5 = list_10.FindIndex((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id);
						if (num5 == -1)
						{
							flag = true;
							continue;
						}
						NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint2);
						NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint);
						if (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list6, new List<CAMShapeTool> { camshapeTool_1 }) && NestingHelper.IsShapeInsideSheet(ref rectangleF_0, camshapeTool_1) && (i != list_8.Count - 1 || !(list2[num].RectangleF_0.Right < camshapeTool_1.BoundingBox.Right)))
						{
							list6.Add(camshapeTool_1);
							method_2(wpfcamCanvas_0, camshapeTool_1);
							list_10.RemoveRange(num5, currentSheetReplicateCount);
							list2[num].method_1(camshapeTool_1);
							list_4.Add(camshapeTool_1);
							wpfcamCanvas_0.DoInvalidate();
						}
					}
					if (num2 == 0)
					{
						break;
					}
					num++;
					if (num >= list2.Count)
					{
						break;
					}
					if (list_10.Count == 0)
					{
						return;
					}
				}
				while (!flag);
				if (list_10.Count == 0)
				{
					return;
				}
			}
		}
	}

	private void method_48(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10, double double_14, double double_15)
	{
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		List<CAMShapeTool> list = null;
		for (int i = 0; i < list_8.Count; i++)
		{
			List<Class470> list2 = list_8[i].List_0;
			if (list2.Count == 1)
			{
				continue;
			}
			int num = 0;
			while (num < list2.Count)
			{
				Class470 @class = list2[num];
				int count = @class.List_0.Count;
				List<CAMShapeTool> list3 = new List<CAMShapeTool>();
				string string_0 = @class.List_0[0].Id;
				list3.AddRange(@class.List_0.Where((CAMShapeTool cAMShapeTool) => string.Equals(cAMShapeTool.Id, string_0)).ToList());
				SizeF sizeF = smethod_2(@class.List_0, wpfcamCanvas_0);
				double_14 = sizeF.Height;
				double_15 = sizeF.Width;
				bool bool_ = list_8.Count == 1;
				bool bool_2 = list2.Count == 1;
				list = method_41(list3, double_15, double_14, currentSheetReplicateCount, list_10, bool_, bool_2);
				if (list.Count == 0)
				{
					return;
				}
				List<CAMShapeTool> list4 = list.ToList();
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
				if (num2 > list2.Count - num)
				{
					num2 = list2.Count - num;
				}
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list4);
				UnitPoint unitPoint = new UnitPoint(boundingRectangle.Left, boundingRectangle.Top);
				while (true)
				{
					Class470 class2 = list2[num];
					RectangleF rectangleF = class2.RectangleF_0;
					UnitPoint unitPoint2 = new UnitPoint(rectangleF.Left - boundingRectangle.Left, rectangleF.Top - boundingRectangle.Top);
					if (list2[num].List_0.Count != count)
					{
						break;
					}
					List<CAMShapeTool> list6 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
					list6.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						cAMShapeTool.UpdateMeasurementsAndLocation();
					});
					foreach (CAMShapeTool item in list4)
					{
						CAMShapeTool camshapeTool_1 = item.Clone() as CAMShapeTool;
						int num5 = list_10.FindIndex((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id);
						if (num5 != -1)
						{
							NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint2);
							NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint);
							if (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list6, new List<CAMShapeTool> { camshapeTool_1 }) && NestingHelper.IsShapeInsideSheet(ref rectangleF_0, camshapeTool_1) && (i != list_8.Count - 1 || !(list2[num].RectangleF_0.Right < camshapeTool_1.BoundingBox.Right)))
							{
								list6.Add(camshapeTool_1);
								method_2(wpfcamCanvas_0, camshapeTool_1);
								list_10.RemoveRange(num5, currentSheetReplicateCount);
								list2[num].method_1(camshapeTool_1);
								list_4.Add(camshapeTool_1);
								wpfcamCanvas_0.DoInvalidate();
							}
							continue;
						}
						list = null;
						num2 = 0;
						num++;
						break;
					}
					if (num2 == 0)
					{
						break;
					}
					num++;
					if (num >= list2.Count)
					{
						break;
					}
					if (list_10.Count == 0)
					{
						return;
					}
				}
				if (list_10.Count == 0)
				{
					return;
				}
			}
		}
	}

	private void method_49(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_10, double double_14, double double_15)
	{
		int currentSheetReplicateCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
		List<CAMShapeTool> list = null;
		string text = string.Empty;
		bool flag = false;
		for (int i = 0; i < list_8.Count; i++)
		{
			List<Class470> list2 = list_8[i].List_0;
			int num = 0;
			while (num < list2.Count)
			{
				Class470 @class = list2[num];
				int count = @class.List_0.Count;
				List<CAMShapeTool> list3 = new List<CAMShapeTool>();
				string string_0 = @class.List_0[0].Id;
				list3.AddRange(@class.List_0);
				if (string.IsNullOrEmpty(text) || !string.Equals(text, string_0))
				{
					text = string_0;
					flag = true;
				}
				if (flag || list == null || list.Count == 0)
				{
					if (i == 0 && num == 0)
					{
						SizeF sizeF = smethod_2(@class.List_0, wpfcamCanvas_0);
						double_14 = sizeF.Height;
						double_15 = sizeF.Width;
					}
					bool bool_ = list_8.Count == 1;
					bool bool_2 = list2.Count == 1;
					if (flag || list == null || list.Count == 0)
					{
						list = method_41(list3, double_15, double_14, currentSheetReplicateCount, list_10, bool_, bool_2);
					}
					if (list.Count == 0)
					{
						return;
					}
					flag = false;
				}
				List<CAMShapeTool> collection = @class.List_0.Where((CAMShapeTool cAMShapeTool) => !string.Equals(cAMShapeTool.Id, string_0)).ToList();
				List<CAMShapeTool> list4 = list.ToList();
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
				if (num2 > list2.Count - num)
				{
					num2 = list2.Count - num;
				}
				RectangleHelper.GetBoundingRectangle(list4);
				UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
				while (true)
				{
					Class470 class2 = list2[num];
					RectangleF rectangleF = class2.RectangleF_0;
					UnitPoint unitPoint2 = new UnitPoint(rectangleF.Left - unitPoint.X, rectangleF.Top - unitPoint.Y);
					if (list2[num].List_0.Count != count)
					{
						break;
					}
					List<CAMShapeTool> list6 = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
					list6.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						cAMShapeTool.UpdateMeasurementsAndLocation();
					});
					foreach (CAMShapeTool item in list4)
					{
						CAMShapeTool camshapeTool_1 = item.Clone() as CAMShapeTool;
						int num5 = list_10.FindIndex((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id);
						if (num5 != -1)
						{
							NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint2);
							if (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list6, new List<CAMShapeTool> { camshapeTool_1 }) && rectangleF.Bottom > camshapeTool_1.BoundingBox.Top && rectangleF.Right > camshapeTool_1.BoundingBox.Left && NestingHelper.IsShapeInsideSheet(ref rectangleF_0, camshapeTool_1) && (i != list_8.Count - 1 || !(list2[num].RectangleF_0.Right < camshapeTool_1.BoundingBox.Right)))
							{
								list6.Add(camshapeTool_1);
								method_2(wpfcamCanvas_0, camshapeTool_1);
								list_10.RemoveRange(num5, currentSheetReplicateCount);
								list2[num].method_1(camshapeTool_1);
								list_4.Add(camshapeTool_1);
								wpfcamCanvas_0.DoInvalidate();
							}
							continue;
						}
						list = null;
						num2 = 0;
						num++;
						break;
					}
					if (num2 == 0)
					{
						break;
					}
					num++;
					if (num >= list2.Count)
					{
						break;
					}
					if (list_10.Count == 0)
					{
						return;
					}
				}
				if (list_10.Count == 0)
				{
					return;
				}
				if (num2 == 0)
				{
					flag = true;
					continue;
				}
				list4.InsertRange(0, collection);
				list5 = list4.Distinct(new CAMShapeIDComparer()).ToList();
				using (List<CAMShapeTool>.Enumerator enumerator3 = list5.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						Func<CAMShapeTool, bool> func3 = null;
						Func<CAMShapeTool, bool> func4 = null;
						CAMShapeTool camshapeTool_2 = enumerator3.Current;
						func3 = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_2.Id;
						int num6 = Enumerable.Count(list_10, func3);
						int num7 = num6;
						func4 = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_2.Id;
						num6 = num7 / Enumerable.Count(list4, func4);
						if (num2 == -1 || num2 > num6)
						{
							num2 = num6;
						}
					}
				}
				if (num2 == 0)
				{
					flag = true;
					list = null;
				}
			}
		}
	}

	private void method_50(WPFCamCanvas wpfcamCanvas_0, RectangleF rectangleF_2, CAMShapeTool camshapeTool_0, ref int int_5)
	{
		List<CAMShapeTool> list = NestingHelper.CreateRotations(camshapeTool_0, 90.0);
		list.ForEach((CAMShapeTool camshapeTool_2) =>
		{
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_2, rectangleF_2.Left, rectangleF_2.Top);
		});
		NestingHelper.FilterRotations(ref list, rectangleF_2);
		CAMShapeTool cAMShapeTool = (from cAMShapeTool4 in list
			orderby cAMShapeTool4.CenterOfGravityPoint.Y.RoundToThreePrecision(), cAMShapeTool4.CenterOfGravityPoint.X.RoundToThreePrecision()
			select cAMShapeTool4).First();
		cAMShapeTool.UpdateMeasurementsAndLocation();
		CAMShapeTool cAMShapeTool2 = cAMShapeTool.Clone() as CAMShapeTool;
		cAMShapeTool2 = cAMShapeTool2.Offset(double_6 * 2.0, isInsideOffset: false, cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer) as CAMShapeTool;
		RectangleF rectangleF = rectangleF_2;
		CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool;
		CloseShapeTool closeShapeTool_ = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool;
		CloseShapeTool closeShapeTool2 = null;
		double num = double_8;
		double num2 = double_6 * 2.0;
		UnitPoint unitPoint = new UnitPoint(closeShapeTool.BoundingBox.Left - num2, closeShapeTool.BoundingBox.Bottom + num2);
		UnitPoint unitPoint2 = new UnitPoint(unitPoint.XWhole - closeShapeTool_.BoundingBox.Left, unitPoint.YWhole - closeShapeTool_.BoundingBox.Top);
		NestingHelper.MoveAndUpdateShape(ref closeShapeTool_, unitPoint2);
		ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool, closeShapeTool_);
		while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			closeShapeTool_.MoveShape(new UnitPoint(0.0, 0.0 - num));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closeShapeTool);
		}
		closeShapeTool_.MoveShape(new UnitPoint(0.0, num));
		CloseShapeTool closeShapeTool3 = closeShapeTool_.Clone() as CloseShapeTool;
		closeShapeTool3.Move(closeShapeTool_.DistanceOffset);
		closeShapeTool3.DistanceOffset = new UnitPoint(0.0, 0.0);
		closeShapeTool3.UpdateMeasurements();
		RectangleF rectangleF2 = RectangleF.Union(closeShapeTool.CurrentLocation, closeShapeTool3.CurrentLocation);
		closeShapeTool2 = closeShapeTool3;
		rectangleF = rectangleF2;
		closeShapeTool_ = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool;
		unitPoint = new UnitPoint(closeShapeTool.BoundingBox.Right + num2, closeShapeTool.BoundingBox.Top - num2);
		unitPoint2 = new UnitPoint(unitPoint.XWhole - closeShapeTool_.BoundingBox.Left, unitPoint.YWhole - closeShapeTool_.BoundingBox.Top);
		NestingHelper.MoveAndUpdateShape(ref closeShapeTool_, unitPoint2);
		manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool, closeShapeTool_);
		while (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
		{
			closeShapeTool_.MoveShape(new UnitPoint(0.0 - num, 0.0));
			manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closeShapeTool);
		}
		closeShapeTool_.MoveShape(new UnitPoint(0.0, num));
		CloseShapeTool closeShapeTool4 = closeShapeTool_.Clone() as CloseShapeTool;
		closeShapeTool4.Move(closeShapeTool_.DistanceOffset);
		closeShapeTool4.DistanceOffset = new UnitPoint(0.0, 0.0);
		closeShapeTool4.UpdateMeasurements();
		rectangleF2 = RectangleF.Union(closeShapeTool.CurrentLocation, closeShapeTool4.CurrentLocation);
		if (rectangleF2.Area() < rectangleF.Area())
		{
			closeShapeTool2 = closeShapeTool3;
			rectangleF = rectangleF2;
		}
		closeShapeTool_ = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool;
		unitPoint = new UnitPoint(closeShapeTool.BoundingBox.Left - num2, closeShapeTool.BoundingBox.Top);
		unitPoint2 = new UnitPoint(unitPoint.XWhole - closeShapeTool_.BoundingBox.Left, unitPoint.YWhole - closeShapeTool_.BoundingBox.Top);
		NestingHelper.MoveAndUpdateShape(ref closeShapeTool_, unitPoint2);
		manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool, closeShapeTool_);
		while (closeShapeTool.BoundingBox.Right >= closeShapeTool_.BoundingBox.Left)
		{
			ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool, closeShapeTool_, (int)rectangleF_2.Height);
			while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
			{
				if (shapeIntersectionResult.VerticalDistance == 0.0)
				{
					shapeIntersectionResult.VerticalDistance = CommonConstants.MMScan;
				}
				NestingHelper.MoveAndUpdateShape(ref closeShapeTool_, new UnitPoint(0.0, shapeIntersectionResult.VerticalDistance));
				shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool, closeShapeTool_, (int)rectangleF_2.Height);
			}
			closeShapeTool_.UpdateMeasurementsAndLocation();
			if (closeShapeTool_.BoundingBox.Right < rectangleF_2.Right)
			{
				List<IDrawObject> list2 = new List<IDrawObject>();
				list2.Add(closeShapeTool);
				list2.Add(closeShapeTool_);
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
				if (rectangleF.Area().RoundToThreePrecision() > boundingRectangle.Area().RoundToThreePrecision())
				{
					rectangleF = boundingRectangle;
					closeShapeTool2 = closeShapeTool_.Clone() as CloseShapeTool;
				}
			}
			NestingHelper.MoveAndUpdateShape(ref closeShapeTool_, new UnitPoint(CommonConstants.MMScan, closeShapeTool.BoundingBox.Top - closeShapeTool_.BoundingBox.Top - num2));
		}
		if (closeShapeTool2 == null)
		{
			return;
		}
		UnitPoint unitPoint3 = closeShapeTool2.CenterOfGravityPoint - closeShapeTool.CenterOfGravityPoint;
		bool flag = rectangleF_2.Right < closeShapeTool.BoundingBox.Right || rectangleF_2.Bottom < closeShapeTool.BoundingBox.Bottom;
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		CAMShapeTool camshapeTool_1 = cAMShapeTool.Clone() as CAMShapeTool;
		bool flag2 = false;
		SizeF sizeF = default;
		int num3 = 0;
		Class469 @class = new Class469();
		List<CAMShapeTool> list4 = new List<CAMShapeTool>();
		while (!flag)
		{
			CAMShapeTool cAMShapeTool3 = camshapeTool_1.Clone() as CAMShapeTool;
			list3.Add(cAMShapeTool3);
			list4.Add(cAMShapeTool3);
			Class470 class2 = new Class470();
			class2.method_1(cAMShapeTool3);
			@class.method_1(class2);
			int_5--;
			if (int_5 != 0)
			{
				NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint3);
				if (rectangleF_2.Bottom < camshapeTool_1.BoundingBox.Bottom)
				{
					RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list3);
					if (!flag2)
					{
						sizeF = smethod_2(list3, wpfcamCanvas_0);
						flag2 = true;
					}
					num3++;
					NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_1, rectangleF_2.Left + sizeF.Width * (double)num3, boundingRectangle2.Top);
					method_20(list4, 1);
					list_8.Add(@class);
					@class = new Class469();
					list4 = new List<CAMShapeTool>();
				}
				flag = rectangleF_2.Right < camshapeTool_1.BoundingBox.Right;
				continue;
			}
			method_20(list4, 1);
			list_8.Add(@class);
			break;
		}
		list3.ForEach((CAMShapeTool camshapeTool_2) =>
		{
			method_2(wpfcamCanvas_0, camshapeTool_2);
			method_19(camshapeTool_2);
		});
	}

	private List<CAMShapeTool> method_51(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, RectangleF rectangleF_2, int int_5)
	{
		Configuration configuration = Configuration.GetConfiguration();
		double offsetBy = configuration.DistanceBetweenShapes / 2.0 + 0.0001;
		CAMShapeTool cAMShapeTool = camshapeTool_0.Offset(offsetBy, isInsideOffset: false, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer) as CAMShapeTool;
		double height = cAMShapeTool.BoundingBox.Height;
		double width = cAMShapeTool.BoundingBox.Width;
		double num = Math.Floor(rectangleF_2.Height / height);
		double num2 = Math.Floor(rectangleF_2.Width / width);
		double num3 = num * num2;
		RectangleF rectangleF = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, num2 * width, num * height);
		if (num3 > (double)int_5)
		{
			num3 = int_5;
			num2 = Math.Ceiling(num3 / num);
			if (Convert.ToInt32(num2) == 1)
			{
				num = int_5;
			}
			rectangleF = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, num2 * width, num * height);
		}
		CircleTool circleTool = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects[0] as CircleTool;
		UnitPoint centerPoint = circleTool.CircleParam.CenterPoint;
		double num4 = ConversionHelper.DegressToRadians(60.0);
		UnitPoint unitPoint = HitUtil.LineEndpointFloating(centerPoint, num4, circleTool.CircleParam.Radius * 2.0, bool_0: false);
		double num5 = unitPoint.YWhole - centerPoint.YWhole;
		double num6 = unitPoint.XWhole - centerPoint.XWhole;
		CAMShapeTool item = camshapeTool_0.Clone() as CAMShapeTool;
		CAMShapeTool cAMShapeTool2 = camshapeTool_0.Clone() as CAMShapeTool;
		cAMShapeTool2.Move(new UnitPoint(num6, num5));
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		list.Add(item);
		list.Add(cAMShapeTool2);
		List<CAMShapeTool> list2 = list;
		NestingHelper.MoveShapesToZeroLocation(list2);
		SizeF sizeF_ = default;
		smethod_0(list2, int_5, rectangleF_0, wpfcamCanvas_0, out sizeF_);
		double num7 = Math.Floor(rectangleF_2.Width / sizeF_.Width);
		double num8 = Math.Floor(rectangleF_2.Height / sizeF_.Height);
		double num9 = num7 * num8 * 2.0;
		RectangleF rectangleF2 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, num7 * sizeF_.Width, num8 * sizeF_.Height);
		if (num9 > (double)int_5)
		{
			num9 = int_5;
			num7 = Math.Ceiling(num9 / (num8 * 2.0));
			if (Convert.ToInt32(num7) == 1)
			{
				num8 = Math.Floor((double)int_5 / 2.0);
			}
			rectangleF2 = new RectangleF(rectangleF_2.Left, rectangleF_2.Top, num7 * sizeF_.Width, num8 * sizeF_.Height);
		}
		if ((num3 == (double)int_5 && rectangleF.Area() < rectangleF2.Area()) || num9 < num3)
		{
			list2.Clear();
			list2.Add(camshapeTool_0);
		}
		return list2;
	}

	[CompilerGenerated]
	private static void smethod_11(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.IsSelected = false;
	}

	[CompilerGenerated]
	private static double smethod_12(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Width * camshapeTool_0.BoundingBox.Height;
	}

	[CompilerGenerated]
	private static void smethod_13(CAMShapeTool camshapeTool_0)
	{
		NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static double smethod_14(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_15(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_16(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_17(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_18(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_19(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_20(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static double smethod_21(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_22(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_23(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_24(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_25(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_26(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_27(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_28(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static bool smethod_29(NestingShapeGroup nestingShapeGroup_0)
	{
		return nestingShapeGroup_0.PossibleQuantity <= 0;
	}

	[CompilerGenerated]
	private static bool smethod_30(NestingShapeGroup nestingShapeGroup_0)
	{
		return nestingShapeGroup_0.PossibleQuantity <= 0;
	}

	[CompilerGenerated]
	private static bool smethod_31(NestingShapeGroup nestingShapeGroup_0)
	{
		return nestingShapeGroup_0.PossibleQuantity <= 0;
	}

	[CompilerGenerated]
	private static bool smethod_32(NestingShapeGroup nestingShapeGroup_0)
	{
		return nestingShapeGroup_0.PossibleQuantity <= 0;
	}

	[CompilerGenerated]
	private static double smethod_33(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Area();
	}

	[CompilerGenerated]
	private static double smethod_34(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_35(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static void smethod_36(CAMShapeTool camshapeTool_0)
	{
		NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static double smethod_37(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Area();
	}

	[CompilerGenerated]
	private static void smethod_38(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.RotateShape(0.0 - camshapeTool_0.RotationAngle, camshapeTool_0.BoundingBoxCenter);
		camshapeTool_0.Rotation = 1;
		NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static void smethod_39(CAMShapeTool camshapeTool_0)
	{
		NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_40(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static void smethod_41(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.RotateShape(camshapeTool_0.RotationAngle, camshapeTool_0.BoundingBoxCenter);
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_42(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static double smethod_43(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_44(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_45(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_46(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_47(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_48(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static double smethod_49(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_50(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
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
	private static double smethod_53(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_54(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_55(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_56(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static void smethod_57(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_58(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_59(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_60(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_61(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static double smethod_62(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.Y.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_63(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.X.RoundToThreePrecision();
	}
}
