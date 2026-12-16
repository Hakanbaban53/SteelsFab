using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
#if WINDOWS
using System.Windows;
#else
using Avalonia;
#endif
using Avalonia.Threading;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.CAM.Nesting.Algorithms;

public class MultiSheetQuickFitTestAlgoWithBottomLeftV6_5_ForPipe : INestingAlgorithm, INestingAlgorithmV6
{
	private class Class297
	{
		private List<Class298> list_0 = new List<Class298>();

		[CompilerGenerated]
		private SteelsCAM.DrawingGeometry.RectangleF rectangleF_0;

		public SteelsCAM.DrawingGeometry.RectangleF RectangleF_0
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

		public List<Class298> List_0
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

		public void method_0(List<Class298> list_1)
		{
			list_1.ForEach(method_1);
		}

		public void method_1(Class298 class298_0)
		{
			list_0.Add(class298_0);
			RectangleF_0 = ((list_0.Count == 1) ? class298_0.RectangleF_0 : SteelsCAM.DrawingGeometry.RectangleF.Union(RectangleF_0, class298_0.RectangleF_0));
		}
	}

	private class Class298
	{
		private List<CAMShapeTool> shapes = new List<CAMShapeTool>();

		[CompilerGenerated]
		private SteelsCAM.DrawingGeometry.RectangleF rectangleF_0;

		public SteelsCAM.DrawingGeometry.RectangleF RectangleF_0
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
			RectangleF_0 = ((shapes.Count == 1) ? camshapeTool_0.BoundingBox : SteelsCAM.DrawingGeometry.RectangleF.Union(RectangleF_0, camshapeTool_0.BoundingBox));
		}

		public Class298 method_2()
		{
			Class298 @class = new Class298();
			@class.method_0(shapes);
			return @class;
		}
	}

	[CompilerGenerated]
	private sealed class Class299
	{
		public List<CAMShapeTool> list_0;
	}

	[CompilerGenerated]
	private sealed class Class300
	{
		public Class299 class299_0;

		public int int_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.Id == class299_0.list_0[int_0].Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class301
	{
		public Class300 class300_0;

		public Class299 class299_0;

		public SteelsCAM.DrawingGeometry.RectangleF rectangleF_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.BoundingBox.Width * closeShapeTool_0.BoundingBox.Height >= rectangleF_0.Width * rectangleF_0.Height;
		}
	}

	[CompilerGenerated]
	private sealed class Class302
	{
		public Class301 class301_0;

		public Class300 class300_0;

		public Class299 class299_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class303
	{
		public Class302 class302_0;

		public Class301 class301_0;

		public Class300 class300_0;

		public Class299 class299_0;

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
	private sealed class Class304
	{
		public List<CAMShapeTool> list_0;

		public int int_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class305
	{
		public Class304 class304_0;

		public int int_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.Rotation += int_0;
			if (camshapeTool_0.Rotation > class304_0.int_0)
			{
				camshapeTool_0.Rotation %= class304_0.int_0;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class306
	{
		public Class305 class305_0;

		public Class304 class304_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class307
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
	private sealed class Class308
	{
		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.Move(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class309
	{
		public CAMShapeTool shape;

		public MultiSheetQuickFitTestAlgoWithBottomLeftV6_5_ForPipe multiSheetQuickFitTestAlgoWithBottomLeftV6_5_ForPipe_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, shape.CAMShapeParam.ClosedShapeOuterLayer, (int)multiSheetQuickFitTestAlgoWithBottomLeftV6_5_ForPipe_0.rectangleF_0.Height).IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect;
		}
	}

	[CompilerGenerated]
	private sealed class Class310
	{
		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.Move(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class311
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
	private sealed class Class312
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
	private sealed class Class313
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class314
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
	private sealed class Class315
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
	private sealed class Class316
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
	private sealed class Class317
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

		public bool method_2(CAMShapeTool camshapeTool_1)
		{
			return ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
		}
	}

	[CompilerGenerated]
	private sealed class Class318
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(Class297 class297_0)
		{
			return class297_0.RectangleF_0.Contains(camshapeTool_0.BoundingBox.Location);
		}
	}

	[CompilerGenerated]
	private sealed class Class319
	{
		public Class318 class318_0;

		public Class298 class298_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return string.Equals(camshapeTool_0.Id, class298_0.List_0[0].Id, StringComparison.InvariantCulture);
		}
	}

	[CompilerGenerated]
	private sealed class Class321
	{
		private sealed class Class322
		{
			public Class321 class321_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class323
		{
			public Class321 class321_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class324
		{
			public Class321 class321_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class325
		{
			public Class321 class321_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class326
		{
			public Class321 class321_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		public WPFCamCanvas camCanvas;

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
	private sealed class Class327
	{
		private sealed class Class328
		{
			public Class327 class327_0;

			public Class321 class321_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		public Class321 class321_0;

		public List<CAMShapeTool> list_0;

		public bool method_0(NestingShapeGroup nestingShapeGroup_0)
		{
			Class321 class321_0 = this.class321_0;
			return list_0.Any((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class329
	{
		public Class327 class327_0;

		public Class321 class321_0;

		public List<CAMShapeTool> shapes;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			shapes.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class330
	{
		private sealed class Class331
		{
			public Class330 class330_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class332
		{
			public Class330 class330_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class333
		{
			public Class330 class330_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class334
		{
			public Class330 class330_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		private sealed class Class335
		{
			public Class330 class330_0;

			public NestingShapeGroup nestingShapeGroup_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.Id == nestingShapeGroup_0.Shapes[0].Id;
			}
		}

		public WPFCamCanvas camCanvas;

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
	private sealed class Class336
	{
		public Class330 class330_0;

		public System.Drawing.SizeF sizeF_0;

		public void method_0()
		{
			class330_0.camCanvas.SetSizeOfCanvas(new SteelsCAM.DrawingGeometry.SizeF(sizeF_0.Width, sizeF_0.Height));
		}
	}

	[CompilerGenerated]
	private sealed class Class337
	{
		public Class330 class330_0;

		public List<CAMShapeTool> shapes;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			shapes.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class338
	{
		public double double_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, 0.0 - double_0, 0.0 - double_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class339
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class340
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

		public void method_5(Class297 class297_0)
		{
			class297_0.List_0.ForEach((Class298 class298_0) =>
			{
				class298_0.List_0.ForEach((CAMShapeTool camshapeTool_1) =>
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

		public void method_7(Class298 class298_0)
		{
			class298_0.List_0.ForEach((CAMShapeTool camshapeTool_1) =>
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
	private sealed class Class341
	{
		public Class340 class340_0;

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
	private sealed class Class342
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

		public void method_5(Class297 class297_0)
		{
			class297_0.List_0.ForEach((Class298 class298_0) =>
			{
				class298_0.List_0.ForEach((CAMShapeTool camshapeTool_1) =>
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

		public void method_7(Class298 class298_0)
		{
			class298_0.List_0.ForEach((CAMShapeTool camshapeTool_1) =>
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
	private sealed class Class343
	{
		public Class342 class342_0;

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
	private sealed class Class344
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
	private sealed class Class345
	{
		public Class344 class344_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class346
	{
		public Class345 class345_0;

		public Class344 class344_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class347
	{
		public Class346 class346_0;

		public Class345 class345_0;

		public Class344 class344_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class348
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(Class297 class297_0)
		{
			return class297_0.List_0[0].List_0[0].Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class349
	{
		public double double_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, 0.0 - double_0, 0.0 - double_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class350
	{
		public Class349 class349_0;

		public List<CAMShapeTool> list_0;

		public List<CAMShapeTool> list_1;

		public SteelsCAM.DrawingGeometry.RectangleF rectangleF_0;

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
	private sealed class Class351
	{
		public List<CAMShapeTool> list_0;

		public List<CAMShapeTool> list_1;

		public SteelsCAM.DrawingGeometry.RectangleF rectangleF_0;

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
	private sealed class Class352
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
	private sealed class Class353
	{
		public Class352 class352_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class354
	{
		public Class353 class353_0;

		public Class352 class352_0;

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
	private sealed class Class355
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
	private sealed class Class356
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
	private sealed class Class357
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<CAMShapeTool> list_0)
		{
			return list_0.First().Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class358
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<CAMShapeTool> list_0)
		{
			return list_0.First().Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class359
	{
		public CAMShapeTool camshapeTool_0;

		public SteelsCAM.DrawingGeometry.RectangleF rectangleF_0;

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
	private sealed class Class360
	{
		public Class359 class359_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class361
	{
		public Class359 class359_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class362
	{
		private sealed class Class363
		{
			public Class362 class362_0;

			public Class361 class361_0;

			public Class359 class359_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return camshapeTool_1.Rotation == camshapeTool_0.Rotation;
			}
		}

		public Class361 class361_0;

		public Class359 class359_0;

		public List<CAMShapeTool> list_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			Class361 class361_0 = this.class361_0;
			Class359 class359_0 = this.class359_0;
			return list_0.FirstOrDefault((CAMShapeTool cAMShapeTool) => cAMShapeTool.Rotation == camshapeTool_0.Rotation) != null;
		}
	}

	[CompilerGenerated]
	private sealed class Class364
	{
		public Class362 class362_0;

		public Class361 class361_0;

		public Class359 class359_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Rotation == camshapeTool_0.Rotation;
		}
	}

	[CompilerGenerated]
	private sealed class Class365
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
	private sealed class Class366
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class367
	{
		public string string_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return !string.Equals(camshapeTool_0.Id, string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class368
	{
		public Class367 class367_0;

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
	private sealed class Class369
	{
		public Class367 class367_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class370
	{
		public Class367 class367_0;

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
	private sealed class Class371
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
	private sealed class Class372
	{
		public Class371 class371_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class373
	{
		public Class372 class372_0;

		public Class371 class371_0;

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
	private sealed class Class374
	{
		public List<CAMShapeTool> list_0;

		public CAMShapeTool camshapeTool_0;

		public SteelsCAM.DrawingGeometry.RectangleF rectangleF_0;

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
	private sealed class Class375
	{
		public Class374 class374_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class376
	{
		public Class374 class374_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class377
	{
		private sealed class Class378
		{
			public Class377 class377_0;

			public Class376 class376_0;

			public Class374 class374_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return camshapeTool_1.Rotation == camshapeTool_0.Rotation;
			}
		}

		public Class376 class376_0;

		public Class374 class374_0;

		public CAMShapeTool camshapeTool_0;

		public List<CAMShapeTool> list_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return string.Equals(camshapeTool_1.Id, camshapeTool_0.Id);
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			Class376 class376_0 = this.class376_0;
			Class374 class374_0 = this.class374_0;
			return list_0.FirstOrDefault((CAMShapeTool cAMShapeTool) => cAMShapeTool.Rotation == camshapeTool_1.Rotation) != null;
		}

		public bool method_2(CAMShapeTool camshapeTool_1)
		{
			return string.Equals(camshapeTool_1.Id, camshapeTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class379
	{
		public Class377 class377_0;

		public Class376 class376_0;

		public Class374 class374_0;

		public CAMShapeTool camshapeTool_0;

		public CAMShapeTool camshapeTool_1;

		public CAMShapeTool camshapeTool_2;

		public bool method_0(CAMShapeTool camshapeTool_3)
		{
			return camshapeTool_3.Rotation == camshapeTool_0.Rotation;
		}
	}

	[CompilerGenerated]
	private sealed class Class380
	{
		public Class379 class379_0;

		public Class377 class377_0;

		public Class376 class376_0;

		public Class374 class374_0;

		public double double_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.RotateShape(double_0, class379_0.camshapeTool_2.BoundingBoxCenter);
		}
	}

	[CompilerGenerated]
	private sealed class Class381
	{
		private sealed class Class382
		{
			public Class381 class381_0;

			public Class379 class379_0;

			public Class377 class377_0;

			public Class376 class376_0;

			public Class374 class374_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return string.Equals(camshapeTool_1.Id, camshapeTool_0.Id);
			}
		}

		public Class379 class379_0;

		public Class377 class377_0;

		public Class376 class376_0;

		public Class374 class374_0;

		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			Class379 class379_0 = this.class379_0;
			Class377 class377_0 = this.class377_0;
			Class376 class376_0 = this.class376_0;
			Class374 class374_0 = this.class374_0;
			camshapeTool_0.MoveShape(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
			this.class379_0.camshapeTool_1 = this.class374_0.list_0.First((CAMShapeTool cAMShapeTool) => string.Equals(cAMShapeTool.Id, camshapeTool_0.Id));
			this.class374_0.list_0.Remove(this.class379_0.camshapeTool_1);
		}
	}

	private int int_0;

	private int int_1;

	private NestingTaskContext nestingTaskContext_0;

	private bool bool_0 = true;

	private WPFCamCanvas wpfcamCanvas_0;

	private SteelsCAM.DrawingGeometry.RectangleF rectangleF_0;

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

	private int int_2 = 1;

	private int int_3 = 1;

	private readonly List<NestingShapeGroup> list_0 = new List<NestingShapeGroup>();

	private List<NestingShapeGroup> list_1 = new List<NestingShapeGroup>();

	private List<List<CAMShapeTool>> list_2 = new List<List<CAMShapeTool>>();

	private List<List<CAMShapeTool>> list_3 = new List<List<CAMShapeTool>>();

	private List<CAMShapeTool> list_4 = new List<CAMShapeTool>();

	private readonly List<List<CAMShapeTool>> list_5 = new List<List<CAMShapeTool>>();

	private readonly List<List<CAMShapeTool>> list_6 = new List<List<CAMShapeTool>>();

	private readonly List<Class297> list_7 = new List<Class297>();

	private readonly List<Class297> list_8 = new List<Class297>();

	private readonly List<CAMShapeTool> list_9 = new List<CAMShapeTool>();

	[CompilerGenerated]
	private SteelsCAM.DrawingGeometry.RectangleF rectangleF_1;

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
	private static Func<CAMShapeTool, double> func_13;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_14;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_15;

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
	private static Func<CAMShapeTool, CAMShapeTool> func_22;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_6;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_23;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_24;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_25;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_26;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_27;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_28;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_29;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_30;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_31;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_32;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_33;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_7;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_8;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_34;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_35;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_36;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_37;

	public SteelsCAM.DrawingGeometry.RectangleF CanvasRectangle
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

	private void method_0(int int_4, string string_0 = null, string string_1 = null)
	{
		if (bool_0)
		{
			int_1 += int_4;
			nestingTaskContext_0.ReportProgress((double)int_1 / (double)int_0 * 100.0, string_0, string_1);
		}
	}

	private void method_1(int int_4, string string_0 = null, string string_1 = null)
	{
		if (bool_0)
		{
			nestingTaskContext_0.ReportProgress(int_4, string_0, string_1);
		}
	}

	private void method_2()
	{
		nestingTaskContext_0.ResetProgress();
	}

	private void method_3()
	{
		method_4(wpfcamCanvas_0);
	}

	private void method_4(WPFCamCanvas wpfcamCanvas_1)
	{
		if (bool_0 && nestingTaskContext_0.CancellationToken.IsCancellationRequested)
		{
			wpfcamCanvas_1.IsCancelNesting = true;
			nestingTaskContext_0.CancellationToken.ThrowIfCancellationRequested();
		}
	}

	private void method_5(WPFCamCanvas wpfcamCanvas_1, CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.IsSelected = false;
		wpfcamCanvas_1.DataModel.AddObject(camshapeTool_0);
		method_0(wpfcamCanvas_1.CurrentSheetReplicateCount);
	}

	private void method_6(WPFCamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_10)
	{
		list_10.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.IsSelected = false;
		});
		list_10.ForEach(wpfcamCanvas_1.DataModel.AddObject);
		method_0(list_10.Count * wpfcamCanvas_1.CurrentSheetReplicateCount);
	}

	public List<CAMShapeTool> GetNestedShapes(List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext)
	{
		return new List<CAMShapeTool>();
	}

	private NestingShapeGroup method_7(List<CAMShapeTool> list_10, double double_10, IEnumerable<CAMShapeTool> ienumerable_0)
	{
		CAMShapeTool cAMShapeTool = new CAMShapeTool();
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<CAMShapeTool> list2 = ienumerable_0.ToList();
		CAMShapeTool camshapeTool_ = list_10[0].Clone() as CAMShapeTool;
		NestingHelper.MoveAndUpdateShape(ref camshapeTool_, new UnitPoint(0.0 - camshapeTool_.CurrentLocation.Left, 0.0 - camshapeTool_.CurrentLocation.Top));
		List<CAMShapeTool> list_11 = new List<CAMShapeTool> { camshapeTool_ };
		cAMShapeTool = camshapeTool_;
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		CAMShapeTool item = method_51(camshapeTool_).First();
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
			SteelsCAM.DrawingGeometry.RectangleF rectangleF_0 = list_10.OrderBy((CAMShapeTool cAMShapeTool6) => cAMShapeTool6.BoundingBox.Width * cAMShapeTool6.BoundingBox.Height).First().BoundingBox;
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
					CAMShapeTool cAMShapeTool3 = method_50(camshapeTool_2).First();
					if (cAMShapeTool3.BoundingArea > closeShapeTool_.BoundingArea)
					{
						continue;
					}
					NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
					List<CAMShapeTool> list7 = method_50(cAMShapeTool3);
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
		NestingShapeGroup nestingShapeGroup = new NestingShapeGroup(list, double_10);
		smethod_1(ienumerable_0, nestingShapeGroup);
		return nestingShapeGroup;
	}

	private List<CAMShapeTool> method_8(List<CAMShapeTool> list_10, int int_4, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, WPFCamCanvas wpfcamCanvas_1, out SteelsCAM.DrawingGeometry.SizeF sizeF_0)
	{
		List<CAMShapeTool> list = method_9(list_10, int_4, rectangleF_2, wpfcamCanvas_1, out sizeF_0);
		if (list.Count > 0)
		{
			return list;
		}
		if (list_10.Count == 1)
		{
			return list;
		}
		list_10.RemoveAt(1);
		return method_9(list_10, int_4, rectangleF_2, wpfcamCanvas_1, out sizeF_0);
	}

	private List<CAMShapeTool> method_9(List<CAMShapeTool> list_10, int int_4, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, WPFCamCanvas wpfcamCanvas_1, out SteelsCAM.DrawingGeometry.SizeF sizeF_0)
	{
		if (int_4 < list_10.Count)
		{
			list_10 = list_10.Take(int_4).ToList();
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
			sizeF_0 = method_10(list_11, wpfcamCanvas_1, rectangleF_2.Size);
			int num2 = (int)(rectangleF_2.Height / sizeF_0.Height);
			int num3 = (int)(rectangleF_2.Width / sizeF_0.Width);
			num = num2 * num3;
		}
		int int_5 = smethod_4();
		int num4 = smethod_6();
		int int_6;
		for (int_6 = 1; int_6 < int_5; int_6++)
		{
			List<CAMShapeTool> list_12 = new List<CAMShapeTool>();
			list_10.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				list_12.Add(camshapeTool_0.Clone() as CAMShapeTool);
			});
			smethod_3(list_12, int_6 * num4, wpfcamCanvas_1);
			list_12.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				camshapeTool_0.Rotation += int_6;
				if (camshapeTool_0.Rotation > int_5)
				{
					camshapeTool_0.Rotation %= int_5;
				}
			});
			boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_12);
			if (boundingRectangleLight.Height > rectangleF_2.Height || boundingRectangleLight.Width > rectangleF_2.Width)
			{
				continue;
			}
			NestingHelper.MoveShapesToZeroLocation(list_12);
			SteelsCAM.DrawingGeometry.SizeF sizeF = method_10(list_12, wpfcamCanvas_1, rectangleF_2.Size);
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
			int num5 = (int)Math.Floor(rectangleF_2.Width / sizeF.Width);
			int num6 = num2 * num5;
			if (num6 == num)
			{
				int num7 = (int)Math.Floor(rectangleF_2.Height / sizeF_0.Height);
				int num8 = (int)Math.Floor(rectangleF_2.Width / sizeF_0.Width);
				SteelsCAM.DrawingGeometry.RectangleF rectangleF = new SteelsCAM.DrawingGeometry.RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF.Width * (double)num5, sizeF.Height * (double)num2);
				SteelsCAM.DrawingGeometry.RectangleF rectangleF2 = new SteelsCAM.DrawingGeometry.RectangleF(rectangleF_2.Left, rectangleF_2.Top, sizeF_0.Width * (double)num8, sizeF_0.Height * (double)num7);
				if (rectangleF.Width < rectangleF2.Width)
				{
					list_11 = list_12;
					sizeF_0 = sizeF;
				}
			}
			else if (num6 > num)
			{
				num = num6;
				list_11 = list_12;
				sizeF_0 = sizeF;
			}
		}
		sizeF_0 = new SteelsCAM.DrawingGeometry.SizeF(sizeF_0.Width.RoundToThreePrecision(), sizeF_0.Height.RoundToThreePrecision());
		return (from camshapeTool_0 in list_11
			orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
			select camshapeTool_0).ToList();
	}

	private static SteelsCAM.DrawingGeometry.SizeF smethod_0(IEnumerable<CAMShapeTool> ienumerable_0, ICanvas icanvas_0)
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
		return new SteelsCAM.DrawingGeometry.SizeF((float)num7, (float)num4);
	}

	private SteelsCAM.DrawingGeometry.SizeF method_10(IEnumerable<CAMShapeTool> ienumerable_0, ICanvas icanvas_0, SteelsCAM.DrawingGeometry.SizeF sizeF_0)
	{
		method_3();
		return CopyAsArrayHelper.GetSizeForCopyAsArray(ienumerable_0, new SteelsCAM.DrawingGeometry.RectangleF(0.0, 0.0, sizeF_0.Width, sizeF_0.Height), method_3);
	}

	private void method_11(double double_10, double double_11, IEnumerable<CAMShapeTool> ienumerable_0, WPFCamCanvas wpfcamCanvas_1, ref int int_4)
	{
		int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
		if (currentSheetReplicateCount > int_4)
		{
			return;
		}
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = default;
		NestingHelper.MoveShapesToZeroLocation(ienumerable_0);
		List<CAMShapeTool> list = (from camshapeTool_0 in ienumerable_0
			orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
			select camshapeTool_0).ToList();
		double num = Math.Ceiling(rectangleF_0.Width / double_11);
		for (int num2 = 0; (double)num2 < num; num2++)
		{
			int num3 = 0;
			SteelsCAM.DrawingGeometry.RectangleF rectangleF2 = default;
			Class297 @class = new Class297();
			while (true)
			{
				UnitPoint offSet = new UnitPoint(double_11 * (double)num2, double_10 * (double)num3);
				int count = list_4.Count;
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				Class298 class2 = new Class298();
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					CAMShapeTool cAMShapeTool = list[num4];
					if (!(cAMShapeTool.Clone() is CAMShapeTool cAMShapeTool2))
					{
						continue;
					}
					cAMShapeTool2.Move(offSet);
					cAMShapeTool2.UpdateMeasurementsAndLocation();
					if (!rectangleF_0.Height.LessThanInPrecision(cAMShapeTool2.CurrentLocation.Bottom, 3) && !rectangleF_0.Right.LessThanInPrecision(cAMShapeTool2.CurrentLocation.Right, 3))
					{
						method_5(wpfcamCanvas_1, cAMShapeTool2);
						method_25(cAMShapeTool2);
						int_4 -= currentSheetReplicateCount;
						rectangleF2 = ((!(rectangleF2 == rectangleF)) ? SteelsCAM.DrawingGeometry.RectangleF.Union(rectangleF2, cAMShapeTool2.CurrentLocation) : cAMShapeTool2.CurrentLocation);
						list2.Add(cAMShapeTool2);
						class2.method_1(cAMShapeTool2);
						if (int_4 < currentSheetReplicateCount)
						{
							method_26(list2, list.Count);
							@class.method_1(class2);
							list_8.Add(@class);
							return;
						}
					}
				}
				method_26(list2, list.Count);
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

	private bool method_12(ref WPFCamCanvas wpfcamCanvas_1, ref List<CAMShapeTool> list_10, ref int int_4, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, SteelsCAM.DrawingGeometry.SizeF sizeF_0)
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
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = default;
		List<CAMShapeTool> list = (from camshapeTool_0 in list_10
			orderby camshapeTool_0.CenterOfGravityPoint.XWhole, camshapeTool_0.CenterOfGravityPoint.YWhole
			select camshapeTool_0).ToList();
		double width = sizeF_0.Width;
		double height = sizeF_0.Height;
		double num = Math.Floor(rectangleF_2.Width / width);
		int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
		if (int_4 < currentSheetReplicateCount)
		{
			return false;
		}
		int num2 = 0;
		for (int num3 = 0; (double)num3 < num; num3++)
		{
			int num4 = 0;
			SteelsCAM.DrawingGeometry.RectangleF rectangleF2 = default;
			Class297 @class = new Class297();
			if (num3 == 0)
			{
				num2 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count;
			}
			while (true)
			{
				UnitPoint offSet2 = new UnitPoint(width * (double)num3, height * (double)num4);
				int count = list_4.Count;
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				Class298 class2 = new Class298();
				for (int num5 = 0; num5 < list.Count; num5++)
				{
					CAMShapeTool cAMShapeTool = list[num5];
					if (!(cAMShapeTool.Clone() is CAMShapeTool cAMShapeTool2))
					{
						continue;
					}
					cAMShapeTool2.Move(offSet2);
					cAMShapeTool2.UpdateMeasurementsAndLocation();
					if (num5 == 0 && int_4 == 1 && @class.List_0.Count > 0 && list.Count > 1)
					{
						SteelsCAM.DrawingGeometry.RectangleF rectangleF3 = @class.List_0.Last().RectangleF_0;
						NestingHelper.MoveShapeToAbosoluteLocation(cAMShapeTool2, rectangleF3.Left, rectangleF3.Bottom + double_6 * 2.0);
					}
					if (rectangleF_2.Bottom < cAMShapeTool2.CurrentLocation.Bottom || rectangleF_2.Right < cAMShapeTool2.CurrentLocation.Right)
					{
						continue;
					}
					method_5(wpfcamCanvas_1, cAMShapeTool2);
					method_25(cAMShapeTool2);
					if (int_4 >= currentSheetReplicateCount)
					{
						int_4 -= currentSheetReplicateCount;
					}
					else
					{
						int_4 = 0;
					}
					rectangleF2 = ((!(rectangleF2 == rectangleF)) ? SteelsCAM.DrawingGeometry.RectangleF.Union(rectangleF2, cAMShapeTool2.CurrentLocation) : cAMShapeTool2.CurrentLocation);
					list2.Add(cAMShapeTool2);
					class2.method_1(cAMShapeTool2);
					if (int_4 < currentSheetReplicateCount)
					{
						if (num3 == 0 && wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count > num2)
						{
							List<CAMShapeTool> list_11 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Skip(num2).Cast<CAMShapeTool>().ToList();
							List<CAMShapeTool> list_12 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Take(num2).Cast<CAMShapeTool>().ToList();
							method_36(list_11, list_12, double_6 * 2.0);
						}
						method_26(list2, list.Count);
						@class.method_1(class2);
						list_8.Add(@class);
						return true;
					}
				}
				method_26(list2, list.Count);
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
			if (num3 == 0 && wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count > num2)
			{
				List<CAMShapeTool> list_13 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Skip(num2).Cast<CAMShapeTool>().ToList();
				List<CAMShapeTool> list_14 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Take(num2).Cast<CAMShapeTool>().ToList();
				UnitPoint unitPoint_0 = method_36(list_13, list_14, double_6 * 2.0);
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

	private bool method_13(ref WPFCamCanvas wpfcamCanvas_1, ref List<CAMShapeTool> list_10, ref int int_4, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, SteelsCAM.DrawingGeometry.SizeF sizeF_0)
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
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = default;
		List<CAMShapeTool> list = (from camshapeTool_0 in list_10
			orderby camshapeTool_0.CenterOfGravityPoint.XWhole, camshapeTool_0.CenterOfGravityPoint.YWhole
			select camshapeTool_0).ToList();
		double width = sizeF_0.Width;
		double height = sizeF_0.Height;
		Math.Floor(rectangleF_2.Width / width);
		int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
		if (int_4 < currentSheetReplicateCount)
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
			SteelsCAM.DrawingGeometry.RectangleF rectangleF2 = default;
			Class297 @class = new Class297();
			if (num2 == 0)
			{
				num = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count;
			}
			flag = false;
			while (true)
			{
				method_4(wpfcamCanvas_1);
				UnitPoint offSet2 = new UnitPoint(width * (double)num2, height * (double)num3);
				int count = list_4.Count;
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				Class298 class2 = new Class298();
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					CAMShapeTool cAMShapeTool = list[num4];
					CAMShapeTool shape = cAMShapeTool.Clone() as CAMShapeTool;
					if (shape == null)
					{
						continue;
					}
					shape.Move(offSet2);
					shape.UpdateMeasurementsAndLocation();
					if (num4 == 0 && int_4 == 1 && @class.List_0.Count > 0 && list.Count > 1)
					{
						SteelsCAM.DrawingGeometry.RectangleF rectangleF3 = @class.List_0.Last().RectangleF_0;
						SteelsCAM.DrawingGeometry.RectangleF boundingBox = shape.BoundingBox;
						NestingHelper.MoveShapeToAbosoluteLocation(shape, rectangleF3.Left, rectangleF3.Bottom + double_6 * 2.0);
						List<CAMShapeTool> source = list_4;
						if (source.Any((CAMShapeTool camshapeTool_0) => ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, shape.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_0.Height).IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect))
						{
							NestingHelper.MoveShapeToAbosoluteLocation(shape, boundingBox.Left, boundingBox.Top);
						}
					}
					if (rectangleF_2.Bottom < shape.CurrentLocation.Bottom)
					{
						continue;
					}
					if (rectangleF_2.Right < shape.CurrentLocation.Right)
					{
						flag = true;
						continue;
					}
					method_5(wpfcamCanvas_1, shape);
					method_25(shape);
					if (int_4 >= currentSheetReplicateCount)
					{
						int_4 -= currentSheetReplicateCount;
					}
					else
					{
						int_4 = 0;
					}
					rectangleF2 = ((!(rectangleF2 == rectangleF)) ? SteelsCAM.DrawingGeometry.RectangleF.Union(rectangleF2, shape.CurrentLocation) : shape.CurrentLocation);
					list2.Add(shape);
					class2.method_1(shape);
					if (int_4 >= currentSheetReplicateCount)
					{
						continue;
					}
					if (num2 == 0 && wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count > num)
					{
						List<CAMShapeTool> list_11 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Skip(num).Cast<CAMShapeTool>().ToList();
						List<CAMShapeTool> list3 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Take(num).Cast<CAMShapeTool>().ToList();
						list3.AddRange(wpfcamCanvas_1.DataModel.InformerDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0 is UsedPortionTool).Cast<UsedPortionTool>().ToList());
						method_36(list_11, list3, double_6 * 2.0);
					}
					method_26(list2, list.Count);
					@class.method_1(class2);
					list_8.Add(@class);
					return true;
				}
				method_26(list2, list.Count);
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
			if (num2 == 0 && wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count > num)
			{
				List<CAMShapeTool> list_12 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Skip(num).Cast<CAMShapeTool>().ToList();
				List<CAMShapeTool> list4 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Take(num).Cast<CAMShapeTool>().ToList();
				list4.AddRange(wpfcamCanvas_1.DataModel.InformerDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0 is UsedPortionTool).Cast<UsedPortionTool>().ToList());
				UnitPoint unitPoint_0 = method_36(list_12, list4, double_6 * 2.0);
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

	private void method_14(int int_4, NestingShapeGroup nestingShapeGroup_0, ref IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list = ienumerable_0.ToList();
		int num = nestingShapeGroup_0.PossibleQuantity - int_4;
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
		method_16(ienumerable_0);
		list_0.RemoveAll((NestingShapeGroup nestingShapeGroup) => nestingShapeGroup.PossibleQuantity <= 0);
	}

	private void method_15(int int_4, NestingShapeGroup nestingShapeGroup_0, ref IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list = ienumerable_0.ToList();
		int num = nestingShapeGroup_0.PossibleQuantity - int_4;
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
		method_16(ienumerable_0);
		list_0.RemoveAll((NestingShapeGroup nestingShapeGroup) => nestingShapeGroup.PossibleQuantity <= 0);
	}

	private void method_16(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		foreach (NestingShapeGroup item in list_0)
		{
			smethod_1(ienumerable_0, item);
		}
	}

	private static void smethod_1(IEnumerable<CAMShapeTool> ienumerable_0, NestingShapeGroup nestingShapeGroup_0)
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

	private static void smethod_2(IEnumerable<CAMShapeTool> ienumerable_0, NestingShapeGroup nestingShapeGroup_0)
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

	private int method_17(WPFCamCanvas wpfcamCanvas_1, ref IEnumerable<CAMShapeTool> ienumerable_0)
	{
		try
		{
			List<CAMShapeTool> list = (from cAMShapeTool in wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().Distinct(new CAMShapeIDComparer())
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
					IEnumerable<CAMShapeTool> source = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
					func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id;
					int num2 = source.Count(func);
					num2 *= wpfcamCanvas_1.CurrentSheetReplicateCount;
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
						return wpfcamCanvas_1.CurrentSheetReplicateCount;
					}
					num = wpfcamCanvas_1.CurrentSheetReplicateCount;
					return num;
				}
			}
			if (num == 0)
			{
				return wpfcamCanvas_1.CurrentSheetReplicateCount;
			}
			num *= wpfcamCanvas_1.CurrentSheetReplicateCount;
			List<CAMShapeTool> list2 = ienumerable_0.ToList();
			using (List<CAMShapeTool>.Enumerator enumerator2 = list.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Func<CAMShapeTool, bool> func3 = null;
					Func<CAMShapeTool, bool> func4 = null;
					Predicate<CAMShapeTool> predicate = null;
					CAMShapeTool camshapeTool_1 = enumerator2.Current;
					IEnumerable<CAMShapeTool> source3 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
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
			num += wpfcamCanvas_1.CurrentSheetReplicateCount;
			method_16(ienumerable_0);
			return num;
		}
		catch (Exception)
		{
			throw;
		}
	}

	private static void smethod_3(List<CAMShapeTool> list_10, double double_10, WPFCamCanvas wpfcamCanvas_1)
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
		wpfcamCanvas_1.MCommandHelper.HandleRotate(double_10, unitPoint_, list);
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

	private static int smethod_4()
	{
		return NestingHelper.GetNumberOfRotationsAllowed();
	}

	private static int smethod_5()
	{
		return NestingHelper.GetRotationAngleDiffInsideBoundingRect();
	}

	private static int smethod_6()
	{
		return NestingHelper.GetRotationAngleDiff();
	}

	public bool FitInsideShapeHoleQuicklyExtended(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_10, int int_4, int int_5)
	{
		bool flag = false;
		SteelsCAM.DrawingGeometry.RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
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
						if (cAMShapeTool.ShapeIndex != int_4 || cAMShapeTool.HoleIndex != int_5 || !cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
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

	public bool FitInsideShapeHoleQuicklyExtendedForExcluded(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_10, int int_4, int int_5)
	{
		bool flag = false;
		SteelsCAM.DrawingGeometry.RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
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
						method_3();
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
						camshapeTool_0.UpdateMeasurementsAndLocation();
						shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, num);
					}
					camshapeTool_0.Move(camshapeTool_0.DistanceOffset);
					camshapeTool_0.DistanceOffset = new UnitPoint(0.0, 0.0);
					camshapeTool_0.UpdateMeasurements();
					for (int i = 0; i < list_10.Count; i++)
					{
						method_3();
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
							method_3();
							NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, shapeIntersectionResult2.VerticalDistance, double_9);
							if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool_0))
							{
								NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, camshapeTool_0.CurrentLocation.Left + double_8, currentLocation.Location.Y);
							}
							if (camshapeTool_0.CurrentLocation.Right <= currentLocation.Right)
							{
								camshapeTool_0.UpdateMeasurementsAndLocation();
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

	private bool method_18(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_4)
	{
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(ilist_0.ToList());
		double num = double_6 * 2.0;
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = rectangleF_0;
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
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_ = new SteelsCAM.DrawingGeometry.RectangleF(0.0 - num, 0.0 - num, num2 - (0.0 - num), num6);
		if (rectangleF_.Right < camshapeTool_0.BoundingBox.Right)
		{
			return false;
		}
		if (int_4 == -1)
		{
			int_4 = 0;
		}
		UnitPoint unitPoint = FullScanBottomLeftQuickly(ilist_0, camshapeTool_0, int_4, rectangleF_);
		if (unitPoint == UnitPoint.Empty)
		{
			return false;
		}
		NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, unitPoint.XWhole, unitPoint.YWhole);
		double num7 = double_8;
		camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
		int num8 = int_4;
		while (true)
		{
			if (num8 < ilist_0.Count)
			{
				CAMShapeTool cAMShapeTool = ilist_0[num8];
				if (cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool_0.CurrentLocation))
				{
					ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_.Height);
					if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
					{
						shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_.Height);
						while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
						{
							method_3();
							if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide)
							{
								shapeIntersectionResult.VerticalDistance = camshapeTool_0.CurrentLocation.Height - double_6 * 2.0;
							}
							NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, shapeIntersectionResult.VerticalDistance, double_9);
							if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
							{
								double num9 = camshapeTool_0.CurrentLocation.Left + num7;
								NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num9, rectangleF_.Location.Y);
							}
							if (camshapeTool_0.CurrentLocation.Right <= rectangleF.Right)
							{
								camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
								shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_.Height);
								continue;
							}
							return false;
						}
						num8 = -1;
					}
					else
					{
						if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
						{
							double num10 = camshapeTool_0.CurrentLocation.Left + num7;
							NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num10, rectangleF_.Location.Y);
							num8 = -1;
						}
						if (!(camshapeTool_0.CurrentLocation.Right <= rectangleF.Right))
						{
							break;
						}
					}
				}
				num8++;
				continue;
			}
			if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_0))
			{
				return false;
			}
			return method_29(rectangleF_, camshapeTool_0, ilist_0.ToList());
		}
		return false;
	}

	public UnitPoint FullScanBottomLeftQuickly(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_4, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2)
	{
		CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Clear();
		cAMShapeTool.CAMShapeParam.MarkingShapes.Clear();
		cAMShapeTool.CAMShapeParam.OpenShapes.Clear();
		if (int_4 == -1)
		{
			int_4 = 0;
		}
		double num = cAMShapeTool.BoundingBox.Left;
		double num2 = method_37(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
		_ = Configuration.GetConfiguration().MeasurementUnit;
		double num3 = 2.0 * ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 0.03 : 0.0394);
		while (num2 > num3)
		{
			for (int i = int_4; i < ilist_0.Count; i++)
			{
				CAMShapeTool cAMShapeTool2 = ilist_0[i];
				if (!cAMShapeTool2.CurrentLocation.IntersectsWith(cAMShapeTool.CurrentLocation))
				{
					continue;
				}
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
							cAMShapeTool.UpdateMeasurementsAndLocation();
							shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, (int)rectangleF_2.Height);
							continue;
						}
						return UnitPoint.Empty;
					}
					i = -1;
				}
				else if (cAMShapeTool.CurrentLocation.Right.RoundToThreePrecision() > rectangleF_2.Right.RoundToThreePrecision() && !method_29(rectangleF_2, cAMShapeTool, ilist_0.ToList()))
				{
					return UnitPoint.Empty;
				}
			}
			if (num2 * 0.2 <= num3)
			{
				break;
			}
			UnitPoint unitPoint = new UnitPoint(cAMShapeTool.BoundingBox.Left - num2, rectangleF_2.Top);
			NestingHelper.MoveShapeToAbosoluteLocation(cAMShapeTool, unitPoint.XWhole, unitPoint.YWhole);
			cAMShapeTool.UpdateMeasurementsAndLocation();
			num2 *= 0.2;
		}
		cAMShapeTool.UpdateMeasurementsAndLocation();
		UnitPoint unitPoint2 = method_19(ilist_0, cAMShapeTool);
		if (num < unitPoint2.XWhole)
		{
			num = unitPoint2.XWhole;
		}
		return new UnitPoint(num, unitPoint2.YWhole);
	}

	private UnitPoint method_19(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0)
	{
		CAMShapeTool camshapeTool_1 = camshapeTool_0.Clone() as CAMShapeTool;
		double num = ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 0.03 : 0.0394);
		double num2 = double_6 * 2.0;
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(ilist_0.ToList());
		boundingRectangleCached.Inflate(num2 * 2.0, num2 * 2.0);
		double num3 = Math.Min(boundingRectangleCached.Right, rectangleF_0.Right);
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = new SteelsCAM.DrawingGeometry.RectangleF(0.0 - num2, 0.0 - num2, num3 - (0.0 - num2), rectangleF_0.Bottom);
		UnitPoint unitPoint = UnitPoint.Empty;
		bool flag = ilist_0.Any((CAMShapeTool cAMShapeTool) => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
		for (double num4 = 10.0 * CommonConstants.MMScan; num4 > num; num4 /= 2.0)
		{
			while (!flag)
			{
				unitPoint = new UnitPoint(camshapeTool_1.BoundingBox.Left - num4, camshapeTool_1.BoundingBox.Top);
				NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_1, unitPoint.XWhole, unitPoint.YWhole);
				camshapeTool_1.UpdateMeasurementsAndLocation();
				if (!NestingHelper.IsShapeInsideSheet(ref rectangleF, camshapeTool_1))
				{
					break;
				}
				flag = ilist_0.Any((CAMShapeTool cAMShapeTool) => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
			}
			unitPoint = new UnitPoint(camshapeTool_1.BoundingBox.Left + num4, camshapeTool_1.BoundingBox.Top);
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_1, unitPoint.XWhole, unitPoint.YWhole);
			camshapeTool_1.UpdateMeasurementsAndLocation();
			flag = ilist_0.Any((CAMShapeTool cAMShapeTool) => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection);
		}
		UnitPoint result = new UnitPoint(camshapeTool_1.BoundingBox.Left, camshapeTool_1.BoundingBox.Top);
		return result;
	}

	private SteelsCAM.DrawingGeometry.RectangleF method_20(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, double double_10, double double_11)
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
					double num = camshapeTool_2.CurrentLocation.Left + double_10;
					bool flag;
					if (flag = camshapeTool_2.BoundingBox.Right + double_10 > rectangleF_2.Right)
					{
						double num2 = double_10;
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
					Class297 @class = list_7.Where((Class297 class297_0) => class297_0.RectangleF_0.Contains(camshapeTool_2.BoundingBox.Location)).FirstOrDefault();
					if (@class != null)
					{
						Class298 class298_0 = @class.List_0.Last();
						List<CAMShapeTool> list = class298_0.List_0.Where((CAMShapeTool cAMShapeTool) => string.Equals(cAMShapeTool.Id, class298_0.List_0[0].Id, StringComparison.InvariantCulture)).ToList();
						SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
						if (camshapeTool_2.BoundingBox.Top < boundingRectangle.Bottom)
						{
							NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_2, camshapeTool_2.BoundingBox.Left, boundingRectangle.Bottom + double_11);
						}
						if (rectangleF_2.Bottom < camshapeTool_2.CurrentLocation.Bottom)
						{
							double num3 = camshapeTool_2.CurrentLocation.Left + double_10;
							bool flag2;
							if (flag2 = camshapeTool_2.BoundingBox.Right + double_10 > rectangleF_2.Right)
							{
								double num4 = double_10;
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

	private string method_21(WPFCamCanvas wpfcamCanvas_1)
	{
		string path = string.Format("{0}_{1}{2}", DateTime.Now.Ticks, int_3, ".CCM");
		string text = Path.Combine(ApplicationExtensions.MultiSheetDirectory(), path);
		SheetHelper.SaveSheet(wpfcamCanvas_1, text);
		return text;
	}

	private void method_22(string string_0, WPFCamCanvas wpfcamCanvas_1)
	{
		SheetHelper.SaveSheet(wpfcamCanvas_1, string_0);
	}

	private List<CAMShapeTool> method_23(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list = method_24(ienumerable_0);
		list.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			NestingHelper.MoveAndUpdateShape(ref camshapeTool_0, new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
		});
		return list;
	}

	private List<CAMShapeTool> method_24(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		return NestingShapesOrderManager.GetUniqueOrderedParts(ienumerable_0);
	}

	private void method_25(CAMShapeTool camshapeTool_0)
	{
		list_4.Add(camshapeTool_0);
	}

	private void method_26(List<CAMShapeTool> list_10, int int_4)
	{
		if (list_10.Count != 0)
		{
			if (list_10.Count < int_4)
			{
				list_6.Add(list_10);
			}
			else
			{
				list_5.Add(list_10);
			}
		}
	}

	private bool method_27(WPFCamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_10)
	{
		List<CAMShapeTool> list = method_24(list_10);
		foreach (CAMShapeTool item in list)
		{
			if (method_28(rectangleF_0, item))
			{
				continue;
			}
			if (wpfcamCanvas_1.IsAddPart)
			{
				string currentSheetName = wpfcamCanvas_1.CurrentSheetName;
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				int num = 1;
				SheetHelper.LoadSheet(currentSheetName, out var sheetInfo_);
				list2.AddRange(sheetInfo_.GetAllCamShapes());
				num = sheetInfo_.ReplicationCount;
				wpfcamCanvas_1.CurrentSheetName = currentSheetName;
				wpfcamCanvas_1.CurrentSheetReplicateCount = num;
				wpfcamCanvas_1.DataModel.DeleteAllObject();
				foreach (CAMShapeTool item2 in list2)
				{
					item2.IsSelected = false;
					if (item2 is UsedPortionTool)
					{
						wpfcamCanvas_1.DataModel.InformerLayer.AddObject(item2);
					}
					else
					{
						wpfcamCanvas_1.DataModel.AddObject(item2);
					}
				}
				wpfcamCanvas_1.DoInvalidate();
			}
			return false;
		}
		return true;
	}

	private bool method_28(SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, CAMShapeTool camshapeTool_0)
	{
		if ((camshapeTool_0.BoundingBox.Width > rectangleF_0.Height && camshapeTool_0.BoundingBox.Height > rectangleF_0.Height) || (camshapeTool_0.BoundingBox.Width > rectangleF_0.Width && !(camshapeTool_0.BoundingBox.Height <= rectangleF_0.Width)))
		{
			return false;
		}
		if (camshapeTool_0.BoundingBox.Width > rectangleF_0.Height && !(camshapeTool_0.BoundingBox.Width <= rectangleF_0.Width))
		{
			return false;
		}
		if (camshapeTool_0.BoundingBox.Height > rectangleF_0.Height)
		{
			return !(camshapeTool_0.BoundingBox.Height > rectangleF_0.Width);
		}
		return true;
	}

	private bool method_29(SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_10)
	{
		SteelsCAM.DrawingGeometry.RectangleF boundingBox = camshapeTool_0.BoundingBox;
		if (rectangleF_2.ContainsIn4Precision(boundingBox))
		{
			return true;
		}
		if (!rectangleF_2.IntersectsWith(boundingBox))
		{
			return false;
		}
		new SteelsCAM.DrawingGeometry.RectangleF(boundingBox.Left, boundingBox.Top, rectangleF_2.Right - boundingBox.Left, boundingBox.Height);
		new SteelsCAM.DrawingGeometry.RectangleF(rectangleF_2.Right, rectangleF_2.Top, boundingBox.Right - rectangleF_2.Right, boundingBox.Top - rectangleF_2.Top);
		double num = list_10.Sum((CAMShapeTool cAMShapeTool) => cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Area());
		double num2 = num / rectangleF_2.Area() * 100.0;
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = SteelsCAM.DrawingGeometry.RectangleF.Union(rectangleF_2, boundingBox);
		double num3 = num + camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Area();
		double num4 = num3 / rectangleF.Area() * 100.0;
		return num4 > num2;
	}

	public List<CAMShapeTool> StartNestingMain(List<NestingShapeGroup> lstNestingShapeGroup, List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext)
	{
		WPFCamCanvas wPFCamCanvas = (wpfcamCanvas_0 = canvas as WPFCamCanvas);
		bool isAddPart = wPFCamCanvas.IsAddPart;
		nestingTaskContext_0 = nestingTaskContext;
		int_0 = lstCloseShapes.Count;
		method_41(canvas);
		if (!isAddPart)
		{
			wPFCamCanvas.MultiSheetFileNames.Clear();
		}
		if (!method_27(wPFCamCanvas, lstCloseShapes))
		{
			nestingTaskContext.NestingCompletedEventArg.IsOutOfSheet = true;
			return lstCloseShapes;
		}
		method_3();
		List<CAMShapeTool> list = null;
		list = method_34(canvas, lstNestingShapeGroup, lstCloseShapes, nestingTaskContext);
		NestingHelper.ResetClass();
		return list;
	}

	private void method_30(bool bool_1)
	{
		if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
		{
			method_31();
			if (bool_1)
			{
				method_32();
			}
		}
	}

	private void method_31()
	{
		double num = double_2;
		double_2 = double_5;
		double_5 = num;
		unitPoint_0 = new UnitPoint(double_2, double_4);
	}

	private void method_32()
	{
		double sheetWidth = wpfcamCanvas_0.ConfigurationSettings.SheetWidth;
		double sheetHeight = wpfcamCanvas_0.ConfigurationSettings.SheetHeight;
		UnitPoint unitPoint = new UnitPoint(sheetWidth / 2.0, sheetHeight / 2.0);
		List<CAMShapeTool> list = wpfcamCanvas_0.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().ToList();
		RotationHelper.RotateParts(wpfcamCanvas_0, list, 180.0, unitPoint, bool_0: false, bool_1: false, bool_2: false);
	}

	private void method_33(List<NestingShapeGroup> list_10, double double_10, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, CancellationToken cancellationToken_0)
	{
		int num = 0;
		int int_ = 0 / list_10.Count;
		string uIMessageByCurrentSettingLanguage = CommonFunction.GetUIMessageByCurrentSettingLanguage("Creating_PAIRS");
		method_1(int_, string.Empty, uIMessageByCurrentSettingLanguage);
		foreach (NestingShapeGroup item in list_10)
		{
			item.CreatePair(double_10, rectangleF_2, cancellationToken_0);
			method_3();
			num++;
			int_ = num * 100 / list_10.Count;
			method_1(int_, string.Empty, uIMessageByCurrentSettingLanguage);
		}
		method_2();
		method_0(0, string.Empty, CommonFunction.GetUIMessage("PLEASE_WAIT"));
	}

	private List<CAMShapeTool> method_34(ICanvas icanvas_0, List<NestingShapeGroup> list_10, IEnumerable<CAMShapeTool> ienumerable_0, NestingTaskContext nestingTaskContext_1)
	{
		WPFCamCanvas camCanvas = icanvas_0 as WPFCamCanvas;
		if (camCanvas == null)
		{
			return new List<CAMShapeTool>();
		}
		if (!camCanvas.IsAddPart && !camCanvas.isManualNesting)
		{
			camCanvas.MultiSheetFileNames.ForEach(File.Delete);
			camCanvas.MultiSheetFileNames.Clear();
		}
		list_0.Clear();
		camCanvas.ClearAll();
		camCanvas.PartsCollection.Clear();
		list_10 = NestingShapesOrderManager.GetOrderedShapesGroup(list_10);
		list_0.AddRange(list_10);
		icanvas_0.DataModel.Clear();
		nestingTaskContext_0 = nestingTaskContext_1;
		int_0 = ienumerable_0.Count();
		double num = double_6 * 2.0;
		SteelsCAM.DrawingGeometry.SizeF sizeF_ = default;
		camCanvas.CurrentSheetReplicateCount = 1;
		List<CAMShapeTool> list_11 = method_23(ienumerable_0);
		method_39(list_11);
		bool flag = true;
		while (true)
		{
			if (ienumerable_0.Any())
			{
				method_30(bool_1: false);
				if (list_11.Count == 0)
				{
					list_11 = method_23(ienumerable_0);
					method_39(list_11);
				}
				if (flag && camCanvas.DataModel.ActiveDrawingObjects.Count == 0)
				{
					camCanvas.InitNewSheet();
				}
				list_4.AddRange(camCanvas.DataModel.InformerDrawingObjects.Cast<CAMShapeTool>());
				Dictionary<int, SteelsCAM.DrawingGeometry.RectangleF> dictionary_ = new Dictionary<int, SteelsCAM.DrawingGeometry.RectangleF>();
				while (list_11.Count > 0)
				{
					for (int i = 0; i < list_10.Count; i++)
					{
						method_4(camCanvas);
						list_5.Clear();
						list_6.Clear();
						list_8.Clear();
						bool flag2 = true;
						NestingShapeGroup nestingShapeGroup_ = list_10[i];
						list_1.Add(nestingShapeGroup_);
						smethod_1(ienumerable_0, nestingShapeGroup_);
						if (nestingShapeGroup_.PossibleQuantity == 0)
						{
							continue;
						}
						List<CAMShapeTool> shapes = new List<CAMShapeTool>();
						nestingShapeGroup_.Shapes.ForEach((CAMShapeTool camshapeTool_0) =>
						{
							shapes.Add(camshapeTool_0.Clone() as CAMShapeTool);
						});
						if (camCanvas.ActiveWithInformerDrawingObjectsCount == 0)
						{
							int int_ = nestingShapeGroup_.PossibleQuantity;
							shapes = nestingShapeGroup_.Shapes.ToList();
							sizeF_ = nestingShapeGroup_.ArrayOffset;
							if (shapes.Count == 0)
							{
								list_11 = method_23(ienumerable_0);
								list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
								{
									list_11.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
								});
								continue;
							}
							if (shapes.Count == 1 && shapes[0].CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
							{
								shapes = method_58(camCanvas, shapes[0], rectangleF_0, int_);
							}
							shapes = method_8(shapes, nestingShapeGroup_.PossibleQuantity, rectangleF_0, camCanvas, out sizeF_);
							method_11(sizeF_.Height, sizeF_.Width, shapes, camCanvas, ref int_);
							flag2 = false;
							method_14(int_, nestingShapeGroup_, ref ienumerable_0);
							camCanvas.DoInvalidate();
							nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
							if (nestingShapeGroup_.PossibleQuantity <= 0)
							{
								list_11 = method_23(ienumerable_0);
								list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
								{
									list_11.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
								});
							}
							dictionary_[i] = SteelsCAM.DrawingGeometry.RectangleF.Null;
						}
						if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
						{
							int int_ = nestingShapeGroup_.PossibleQuantity;
							method_45(ref nestingShapeGroup_, camCanvas, ref int_);
							camCanvas.DoInvalidate();
							method_14(int_, nestingShapeGroup_, ref ienumerable_0);
							nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
						}
						if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
						{
							SteelsCAM.DrawingGeometry.RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_4);
							method_35(ref dictionary_, i, boundingRectangleCached);
							double num2 = boundingRectangleCached.Right + num;
							SteelsCAM.DrawingGeometry.RectangleF rectangleF_ = new SteelsCAM.DrawingGeometry.RectangleF(num2, rectangleF_0.Top, rectangleF_0.Right - num2, rectangleF_0.Height);
							int int_ = nestingShapeGroup_.PossibleQuantity;
							if (shapes.Count == 1 && shapes[0].CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
							{
								shapes = method_58(camCanvas, shapes[0], rectangleF_, int_);
							}
							shapes = method_8(shapes, int_, rectangleF_, camCanvas, out sizeF_);
							_ = camCanvas.DataModel.ActiveDrawingObjects.Count;
							if (!method_13(ref camCanvas, ref shapes, ref int_, rectangleF_, sizeF_))
							{
								list_11 = method_23(ienumerable_0);
								list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
								{
									list_11.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
								});
							}
							method_14(int_, nestingShapeGroup_, ref ienumerable_0);
							nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
							camCanvas.DoInvalidate();
						}
						method_47(camCanvas, ref ienumerable_0, num);
						camCanvas.DoInvalidate();
						list_11 = method_23(ienumerable_0);
						list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
						{
							list_11.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
						});
						List<CAMShapeTool> list = ienumerable_0.ToList();
						method_57(camCanvas, list, sizeF_.Height, sizeF_.Width);
						ienumerable_0 = list;
						list_11 = method_23(ienumerable_0);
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
				List<CAMShapeTool> list_12 = method_24(list_4);
				List<NestingShapeGroup> list2 = list_10.Where((NestingShapeGroup nestingShapeGroup) => list_12.Any((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id)).ToList();
				for (int num3 = 0; num3 < list2.Count; num3++)
				{
					if (dictionary_.TryGetValue(num3, out var value))
					{
						bool flag3 = true;
						NestingShapeGroup nestingShapeGroup_2 = list2[num3];
						list_1.Add(nestingShapeGroup_2);
						smethod_1(ienumerable_0, nestingShapeGroup_2);
						if (nestingShapeGroup_2.PossibleQuantity != 0 && nestingShapeGroup_2.PossibleQuantity > 0 && flag3)
						{
							int int_2 = nestingShapeGroup_2.PossibleQuantity;
							method_46(ref nestingShapeGroup_2, camCanvas, ref int_2, value);
							camCanvas.DoInvalidate();
							method_14(int_2, nestingShapeGroup_2, ref ienumerable_0);
							nestingShapeGroup_2.PossibleQuantity -= nestingShapeGroup_2.PossibleQuantity - int_2;
						}
					}
				}
				if (camCanvas.DataModel.ActiveDrawingObjects.Count <= 0)
				{
					if (int_3 == 1)
					{
						break;
					}
					flag = false;
					camCanvas.ClearAll();
					camCanvas.StockSheetId = -1;
					continue;
				}
				camCanvas.CurrentSheetReplicateCount = method_17(camCanvas, ref ienumerable_0);
				method_0(camCanvas.DataModel.ActiveDrawingObjects.Count * (camCanvas.CurrentSheetReplicateCount - 1));
				camCanvas.DataModel.DeselectedAllShapes();
				List<CAMShapeTool> list3 = method_42(ref camCanvas, list_10, ref ienumerable_0, out var list_13, out var list_14);
				NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, unitPoint_0, bool_0: false);
				method_30(bool_1: true);
				camCanvas.CurrentSheetName = method_21(camCanvas);
				int_3++;
				if (list_0.Count > 0)
				{
					list_4.Clear();
					list_7.Clear();
					list_9.Clear();
					camCanvas.ToolPath.Clear();
					if (ienumerable_0.Count() > 0)
					{
						camCanvas.DataModel.DeleteAllObject(includeInformerlayer: false);
						camCanvas.CurrentSheetReplicateCount = 1;
					}
					if (list3.Count == 0)
					{
						continue;
					}
					camCanvas.DataModel.DeleteAllObject(includeInformerlayer: false);
					camCanvas.CurrentSheetReplicateCount = 1;
					method_6(camCanvas, list3);
					list3.ForEach(method_25);
					list_7.AddRange(list_13);
					list_9.AddRange(list_14);
					list_11 = method_23(ienumerable_0);
					if (ienumerable_0.Count() != 0)
					{
						continue;
					}
					camCanvas.DataModel.DeselectedAllShapes();
					method_30(bool_1: false);
					NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, unitPoint_0, bool_0: false);
					method_30(bool_1: true);
					camCanvas.CurrentSheetName = method_21(camCanvas);
					int_3++;
				}
				else
				{
					camCanvas.DoInvalidate();
				}
			}
			return ienumerable_0.ToList();
		}
		nestingTaskContext_1.NestingCompletedEventArg.IsOutOfSheet = true;
		return ienumerable_0.ToList();
	}

	private void method_35(ref Dictionary<int, SteelsCAM.DrawingGeometry.RectangleF> dictionary_0, int int_4, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2)
	{
		double num = double_6 * 4.0;
		rectangleF_2.Inflate(num, num);
		dictionary_0[int_4] = rectangleF_2;
	}

	private UnitPoint method_36(List<CAMShapeTool> list_10, List<CAMShapeTool> list_11, double double_10)
	{
		if (list_10.Count == 0)
		{
			return UnitPoint.Empty;
		}
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		for (int i = 0; i < list_10.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_10[i];
			CAMShapeTool cAMShapeTool2 = method_48(cAMShapeTool);
			CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer;
			UnitPoint offSet = cAMShapeTool.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(closedShapeOuterLayer.BoundingBox);
			closedShapeOuterLayer.Move(offSet);
			closedShapeOuterLayer.UpdateMeasurementsAndLocation();
			list.Add(closedShapeOuterLayer);
		}
		double num = method_37(list[0]);
		double num2 = 0.0;
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = rectangleF_0;
		rectangleF.Inflate(double_10 * 2.0, double_10 * 2.0);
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
						method_3();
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
						method_3();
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

	private double method_37(CloseShapeTool closeShapeTool_0)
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

	private List<CAMShapeTool> method_38(ICanvas icanvas_0, List<NestingShapeGroup> list_10, IEnumerable<CAMShapeTool> ienumerable_0, NestingTaskContext nestingTaskContext_1, List<string> list_11, int int_4)
	{
		WPFCamCanvas camCanvas = icanvas_0 as WPFCamCanvas;
		if (camCanvas == null)
		{
			return new List<CAMShapeTool>();
		}
		list_0.Clear();
		camCanvas.ClearAll();
		list_10 = NestingShapesOrderManager.GetOrderedShapesGroup(list_10);
		list_0.AddRange(list_10);
		icanvas_0.DataModel.Clear();
		nestingTaskContext_0 = nestingTaskContext_1;
		int_0 = ienumerable_0.Count();
		double num = double_6 * 2.0;
		SteelsCAM.DrawingGeometry.SizeF sizeF_ = default;
		camCanvas.CurrentSheetReplicateCount = 1;
		List<CAMShapeTool> list_12 = method_23(ienumerable_0);
		method_39(list_12);
		bool flag = true;
		while (ienumerable_0.Count() > 0)
		{
			if (list_12.Count == 0)
			{
				list_12 = method_23(ienumerable_0);
				method_39(list_12);
			}
			if (int_3 <= list_11.Count)
			{
				camCanvas.DataModel.DeleteAllObject();
				camCanvas.ClearAll();
				if (flag)
				{
					camCanvas.InitNewSheet();
				}
				list_4.Clear();
				camCanvas.DataModel.DeleteAllObject();
				string text = list_11[int_3 - 1];
				int num2 = 1;
				SheetHelper.LoadSheet(text, out var sheetInfo_);
				foreach (LeadPoint item in sheetInfo_.ToolPath.Skip(0))
				{
					if (item.OriginalDrawObject is CloseShapeTool)
					{
						(item.OriginalDrawObject as CloseShapeTool).LeadPoint = null;
					}
				}
				list_4.AddRange(sheetInfo_.GetAllCamShapes());
				num2 = sheetInfo_.ReplicationCount;
				camCanvas.CurrentSheetName = text;
				camCanvas.CurrentSheetReplicateCount = num2;
				SheetHelper.LoadSheetMarginsToCanvas(camCanvas, sheetInfo_);
				method_40(camCanvas);
				SheetHelper.LoadPartSpacingToCanvas(camCanvas, sheetInfo_);
				if (camCanvas.StockSheetId == -1)
				{
					camCanvas.StockSheetId = sheetInfo_.StockSheetId;
					System.Drawing.SizeF sizeF_2 = sheetInfo_.SheetSize;
					double num3 = (double)sizeF_2.Width - double_2 - double_5;
					double num4 = (double)sizeF_2.Height - double_3 - double_4;
					Dispatcher.UIThread.EnsureUIThreadSync(() =>
					{
						camCanvas.SetSizeOfCanvas(new SteelsCAM.DrawingGeometry.SizeF(sizeF_2.Width, sizeF_2.Height));
					});
					rectangleF_0 = new SteelsCAM.DrawingGeometry.RectangleF(0.0, 0.0, num3, num4);
				}
				UnitPoint offSet = new UnitPoint(0.0 - double_2, 0.0 - double_3);
				foreach (CAMShapeTool item2 in list_4)
				{
					item2.Move(offSet);
					item2.UpdateMeasurementsAndLocation();
					if (item2 is IStaticObject)
					{
						camCanvas.DataModel.InformerLayer.AddObject(item2);
						continue;
					}
					camCanvas.DataModel.AddObject(item2);
					list_9.Add(item2);
				}
				camCanvas.DoInvalidate();
			}
			else
			{
				camCanvas.StockSheetId = -1;
				camCanvas.CurrentSheetReplicateCount = 1;
			}
			Dictionary<int, SteelsCAM.DrawingGeometry.RectangleF> dictionary_ = new Dictionary<int, SteelsCAM.DrawingGeometry.RectangleF>();
			while (list_12.Count > 0)
			{
				for (int num5 = 0; num5 < list_10.Count; num5++)
				{
					method_4(camCanvas);
					list_5.Clear();
					list_6.Clear();
					list_8.Clear();
					bool flag2 = true;
					NestingShapeGroup nestingShapeGroup_ = list_10[num5];
					list_1.Add(nestingShapeGroup_);
					smethod_1(ienumerable_0, nestingShapeGroup_);
					if (nestingShapeGroup_.PossibleQuantity == 0 || !method_28(rectangleF_0, nestingShapeGroup_.Shapes[0]))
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
						camCanvas.ToolPath.Clear();
						int int_5 = nestingShapeGroup_.PossibleQuantity;
						shapes = nestingShapeGroup_.Shapes.ToList();
						sizeF_ = nestingShapeGroup_.ArrayOffset;
						if (shapes.Count == 0)
						{
							list_12 = method_23(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
							{
								list_12.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
							});
							continue;
						}
						if (shapes.Count == 1 && shapes[0].CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
						{
							shapes = method_58(camCanvas, shapes[0], rectangleF_0, int_5);
						}
						shapes = method_8(shapes, nestingShapeGroup_.PossibleQuantity, rectangleF_0, camCanvas, out sizeF_);
						method_11(sizeF_.Height, sizeF_.Width, shapes, camCanvas, ref int_5);
						flag2 = false;
						method_14(int_5, nestingShapeGroup_, ref ienumerable_0);
						camCanvas.DoInvalidate();
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_5;
						if (nestingShapeGroup_.PossibleQuantity <= 0)
						{
							list_12 = method_23(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
							{
								list_12.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
							});
						}
						dictionary_[num5] = SteelsCAM.DrawingGeometry.RectangleF.Null;
					}
					if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
					{
						int int_5 = nestingShapeGroup_.PossibleQuantity;
						method_45(ref nestingShapeGroup_, camCanvas, ref int_5);
						camCanvas.DoInvalidate();
						method_14(int_5, nestingShapeGroup_, ref ienumerable_0);
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_5;
					}
					if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
					{
						SteelsCAM.DrawingGeometry.RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_4);
						method_35(ref dictionary_, num5, boundingRectangleCached);
						double num6 = boundingRectangleCached.Right + num;
						SteelsCAM.DrawingGeometry.RectangleF rectangleF_ = new SteelsCAM.DrawingGeometry.RectangleF(num6, rectangleF_0.Top, rectangleF_0.Right - num6, rectangleF_0.Height);
						int int_5 = nestingShapeGroup_.PossibleQuantity;
						if (shapes.Count == 1 && shapes[0].CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
						{
							shapes = method_58(camCanvas, shapes[0], rectangleF_, int_5);
						}
						shapes = method_8(shapes, int_5, rectangleF_, camCanvas, out sizeF_);
						if (!method_13(ref camCanvas, ref shapes, ref int_5, rectangleF_, sizeF_))
						{
							list_12 = method_23(ienumerable_0);
							list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
							{
								list_12.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
							});
						}
						method_14(int_5, nestingShapeGroup_, ref ienumerable_0);
						nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_5;
						camCanvas.DoInvalidate();
					}
					method_47(camCanvas, ref ienumerable_0, num);
					camCanvas.DoInvalidate();
					list_12 = method_23(ienumerable_0);
					list_1.ForEach((NestingShapeGroup nestingShapeGroup) =>
					{
						list_12.RemoveAll((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
					});
					List<CAMShapeTool> list = ienumerable_0.ToList();
					method_57(camCanvas, list, sizeF_.Height, sizeF_.Width);
					ienumerable_0 = list;
					list_12 = method_23(ienumerable_0);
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
			for (int num7 = 0; num7 < list_10.Count; num7++)
			{
				if (dictionary_.TryGetValue(num7, out var value))
				{
					bool flag3 = true;
					NestingShapeGroup nestingShapeGroup_2 = list_10[num7];
					list_1.Add(nestingShapeGroup_2);
					smethod_1(ienumerable_0, nestingShapeGroup_2);
					if (nestingShapeGroup_2.PossibleQuantity != 0 && nestingShapeGroup_2.PossibleQuantity > 0 && flag3)
					{
						int int_6 = nestingShapeGroup_2.PossibleQuantity;
						method_46(ref nestingShapeGroup_2, camCanvas, ref int_6, value);
						camCanvas.DoInvalidate();
						method_14(int_6, nestingShapeGroup_2, ref ienumerable_0);
						nestingShapeGroup_2.PossibleQuantity -= nestingShapeGroup_2.PossibleQuantity - int_6;
					}
				}
			}
			if (camCanvas.DataModel.ActiveDrawingObjects.Count > 0)
			{
				NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, unitPoint_0, bool_0: true);
				camCanvas.CurrentSheetReplicateCount = method_17(camCanvas, ref ienumerable_0);
				method_0(camCanvas.DataModel.ActiveDrawingObjects.Count * (camCanvas.CurrentSheetReplicateCount - 1));
				camCanvas.DataModel.DeselectedAllShapes();
				bool flag4 = true;
				if (list_11.Count > int_3 - 1)
				{
					method_22(list_11[int_3 - 1], camCanvas);
					camCanvas.CurrentSheetName = list_11[int_3 - 1];
					flag4 = false;
				}
				else
				{
					camCanvas.CurrentSheetName = method_21(camCanvas);
				}
				int_3++;
				if (list_0.Count <= 0 || ienumerable_0.Count() == 0)
				{
					break;
				}
				if (int_3 > list_11.Count)
				{
					List<CAMShapeTool> list2 = new List<CAMShapeTool>();
					List<Class297> list_13 = new List<Class297>();
					List<CAMShapeTool> list_14 = new List<CAMShapeTool>();
					if (flag4)
					{
						NestingHelper.MoveShapesToZeroLocation(camCanvas.ActiveWithInformerDrawingObjects.Cast<CAMShapeTool>());
						list2 = method_42(ref camCanvas, list_10, ref ienumerable_0, out list_13, out list_14);
						NestingHelper.MoveShapesToZeroLocation(list2);
					}
					list_4.Clear();
					list_7.Clear();
					list_9.Clear();
					camCanvas.DataModel.DeleteAllObject();
					camCanvas.CurrentSheetReplicateCount = 1;
					camCanvas.SetDefaultOriginPoint();
					method_6(camCanvas, list2);
					list2.ForEach(method_25);
					list_7.AddRange(list_13);
					list_9.AddRange(list_14);
				}
				else
				{
					list_4.Clear();
					list_7.Clear();
					list_9.Clear();
				}
				list_12 = method_23(ienumerable_0);
				list_1.Clear();
				if (ienumerable_0.Count() == 0)
				{
					NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, unitPoint_0, bool_0: true);
					camCanvas.DataModel.DeselectedAllShapes();
					camCanvas.CurrentSheetName = method_21(camCanvas);
					int_3++;
					break;
				}
			}
			else
			{
				flag = false;
				camCanvas.ClearAll();
				camCanvas.StockSheetId = -1;
				list_4.Clear();
				list_7.Clear();
				list_9.Clear();
				camCanvas.DataModel.DeleteAllObject();
				camCanvas.CurrentSheetReplicateCount = 1;
				list_1.Clear();
				int_3++;
			}
		}
		return ienumerable_0.ToList();
	}

	private void method_39(List<CAMShapeTool> list_10)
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

	private void method_40(WPFCamCanvas wpfcamCanvas_1)
	{
		double_3 = wpfcamCanvas_1.ConfigurationSettings.SheetTopMargin;
		double_2 = wpfcamCanvas_1.ConfigurationSettings.SheetLeftMargin;
		double_4 = wpfcamCanvas_1.ConfigurationSettings.SheetBottomMargin;
		double_5 = wpfcamCanvas_1.ConfigurationSettings.SheetRightMargin;
		unitPoint_0 = new UnitPoint(double_2, double_4);
	}

	private void method_41(ICanvas icanvas_0)
	{
		if (icanvas_0 is WPFCamCanvas wPFCamCanvas)
		{
			method_40(wPFCamCanvas);
			double_0 = wPFCamCanvas.ConfigurationSettings.SheetHeight - double_3 - double_4;
			double_1 = wPFCamCanvas.ConfigurationSettings.SheetWidth - double_2 - double_5;
			double_6 = wPFCamCanvas.ConfigurationSettings.DistanceBetweenShapes / 2.0;
			double_7 = wPFCamCanvas.ConfigurationSettings.CuttingOffset / 2.0;
			double_8 = wPFCamCanvas.ConfigurationSettings.HorizontalScanDistance;
			double_9 = wPFCamCanvas.ConfigurationSettings.VerticalScanDistance;
			rectangleF_0 = new SteelsCAM.DrawingGeometry.RectangleF(0.0, 0.0, double_1, double_0);
			int_2 = ((wPFCamCanvas.ConfigurationSettings.ShapesDisplayCount == 0) ? 1 : wPFCamCanvas.ConfigurationSettings.ShapesDisplayCount);
			IDrawObject.BoundingRectCount = 0;
			CanvasRectangle = wPFCamCanvas.CanvasRect;
			wPFCamCanvas.DataModel.DeleteAllObject();
		}
	}

	private List<CAMShapeTool> method_42(ref WPFCamCanvas wpfcamCanvas_1, List<NestingShapeGroup> list_10, ref IEnumerable<CAMShapeTool> ienumerable_0, out List<Class297> list_11, out List<CAMShapeTool> list_12)
	{
		List<CAMShapeTool> list = ienumerable_0.ToList();
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		list_11 = new List<Class297>();
		list_12 = new List<CAMShapeTool>();
		list_1.Clear();
		List<CAMShapeTool> source = method_24(wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList());
		source = source.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.Clone() as CAMShapeTool).ToList();
		source.ForEach((CAMShapeTool cAMShapeTool) =>
		{
			cAMShapeTool.RotateShape(cAMShapeTool.RotationAngle, cAMShapeTool.BoundingBoxCenter);
		});
		source = method_24(source);
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		foreach (NestingShapeGroup item in list_10)
		{
			CAMShapeTool camshapeTool_0 = item.Shapes[0];
			int num = source.FindIndex((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
			if (num != -1)
			{
				list3.Add(source[num]);
			}
		}
		source = list3.ToList();
		for (int num2 = 0; num2 < source.Count; num2++)
		{
			CAMShapeTool camshapeTool_1 = source[num2];
			int num3 = Enumerable.Count(list, (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id);
			if (num3 == 0)
			{
				break;
			}
			bool flag = false;
			bool flag2 = false;
			int int_0 = Enumerable.Count(list_9, (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id);
			if (int_0 > num3)
			{
				int_0 = num3;
				flag = true;
			}
			if (int_0 > 0 && num2 > 0)
			{
				flag2 = true;
				List<CAMShapeTool> collection = (from cAMShapeTool in list_9.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id).Take(int_0)
					select cAMShapeTool.Clone() as CAMShapeTool).ToList();
				list_12.AddRange(collection);
				list2.AddRange(collection);
				List<CAMShapeTool> list4 = list.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id).ToList();
				list.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id);
				list4.RemoveRange(0, int_0);
				list.AddRange(list4);
				if (flag)
				{
					break;
				}
				num3 -= int_0;
			}
			List<Class297> list5 = smethod_10(list_7, camshapeTool_1);
			list5.ForEach((Class297 class297_0) =>
			{
				class297_0.List_0.ForEach((Class298 class298_0) =>
				{
					class298_0.List_0.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						if (cAMShapeTool.Id == camshapeTool_1.Id)
						{
							int_0++;
						}
					});
				});
			});
			foreach (Class297 item2 in list5)
			{
				Class297 @class = new Class297();
				foreach (Class298 item3 in item2.List_0)
				{
					Class298 class2 = new Class298();
					for (int num4 = 0; num4 < item3.List_0.Count; num4++)
					{
						CAMShapeTool camshapeTool_2 = item3.List_0[num4];
						if (Enumerable.Count(list, (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_2.Id) == 0)
						{
							break;
						}
						flag2 = true;
						class2.method_1(camshapeTool_2.Clone() as CAMShapeTool);
						list.Remove(list.First((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_2.Id));
						list2.Add(camshapeTool_2.Clone() as CAMShapeTool);
						if (camshapeTool_2.Id == camshapeTool_1.Id)
						{
							num3--;
						}
						if (num3 == 0 && num4 < item3.List_0.Count - 1 && item3.List_0[num4 + 1].Id == camshapeTool_1.Id)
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
						flag = num3 == 0;
					}
					if (flag)
					{
						break;
					}
				}
				if (@class.List_0.Count > 0)
				{
					list_11.Add(@class);
				}
				if (flag)
				{
					break;
				}
			}
			if (flag2)
			{
				method_44(wpfcamCanvas_1, list2, camshapeTool_1, list, double_6 * 2.0);
			}
			list_1.Add(list_0.First((NestingShapeGroup nestingShapeGroup_0) => nestingShapeGroup_0.Shapes[0].Id == camshapeTool_1.Id));
			if (flag)
			{
				break;
			}
		}
		ienumerable_0 = list;
		return list2;
	}

	private List<CAMShapeTool> method_43(ref WPFCamCanvas wpfcamCanvas_1, ref IEnumerable<CAMShapeTool> ienumerable_0, out List<Class297> list_10, out List<CAMShapeTool> list_11)
	{
		List<CAMShapeTool> list = ienumerable_0.ToList();
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		list_10 = new List<Class297>();
		list_11 = new List<CAMShapeTool>();
		list_1.Clear();
		List<CAMShapeTool> source = method_24(wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList());
		source = source.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.Clone() as CAMShapeTool).ToList();
		source.ForEach((CAMShapeTool cAMShapeTool) =>
		{
			cAMShapeTool.RotateShape(cAMShapeTool.RotationAngle, cAMShapeTool.BoundingBoxCenter);
		});
		source = method_24(source);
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
			List<Class297> list4 = smethod_10(list_7, camshapeTool_0);
			list4.ForEach((Class297 class297_0) =>
			{
				class297_0.List_0.ForEach((Class298 class298_0) =>
				{
					class298_0.List_0.ForEach((CAMShapeTool cAMShapeTool) =>
					{
						if (cAMShapeTool.Id == camshapeTool_0.Id)
						{
							int_0++;
						}
					});
				});
			});
			foreach (Class297 item in list4)
			{
				Class297 @class = new Class297();
				foreach (Class298 item2 in item.List_0)
				{
					Class298 class2 = new Class298();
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
			method_44(wpfcamCanvas_1, list2, camshapeTool_0, list, double_6 * 2.0);
			list_1.Add(list_0.First((NestingShapeGroup nestingShapeGroup_0) => nestingShapeGroup_0.Shapes[0].Id == camshapeTool_0.Id));
			if (flag)
			{
				break;
			}
		}
		ienumerable_0 = list;
		return list2;
	}

	private void method_44(WPFCamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_10, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_11, double double_10)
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
		List<CAMShapeTool> list2 = method_23(list_11);
		list2.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id);
		while (num < list.Count)
		{
			list2.Insert(0, camshapeTool_0);
			NestingShapeGroup nestingShapeGroup = method_7(list2.ToList(), double_10, list_11);
			if (nestingShapeGroup.Shapes.Count < 2)
			{
				break;
			}
			List<CAMShapeTool> list_12 = new List<CAMShapeTool>();
			nestingShapeGroup.Shapes.Skip(1).ToList().ForEach((CAMShapeTool cAMShapeTool2) =>
			{
				list_12.Add(cAMShapeTool2.Clone() as CAMShapeTool);
			});
			NestingShapeGroup nestingShapeGroup2 = new NestingShapeGroup(list_12, double_10);
			smethod_2(list_11, nestingShapeGroup2);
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
				smethod_3(list_13, cAMShapeTool.RotationAngle, wpfcamCanvas_1);
				NestingHelper.MoveShapesCenterToSpecificLocation(ref list_13, cAMShapeTool.BoundingBoxCenter);
				list_13.RemoveAt(0);
				using (List<CAMShapeTool>.Enumerator enumerator = list_13.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Func<CAMShapeTool, bool> func = null;
						CAMShapeTool camshapeTool_1 = enumerator.Current;
						func = (CAMShapeTool cAMShapeTool2) => ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer).IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection;
						if (!list_10.Any(func))
						{
							list_10.Add(camshapeTool_1);
							list_11.Remove(list_11.First((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_1.Id));
						}
					}
				}
				num2--;
				num++;
				if (num3 == list.Count - 1 || num2 == 0)
				{
					break;
				}
			}
			list2 = method_23(list_11);
			list2.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id);
		}
	}

	private static List<Class297> smethod_10(List<Class297> list_10, CAMShapeTool camshapeTool_0)
	{
		List<Class297> list = new List<Class297>();
		return list_10.Where((Class297 class297_0) => class297_0.List_0[0].List_0[0].Id == camshapeTool_0.Id).ToList();
	}

	private void method_45(ref NestingShapeGroup nestingShapeGroup_0, WPFCamCanvas wpfcamCanvas_1, ref int int_4)
	{
		double double_0 = double_6 * 2.0;
		int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
		if (currentSheetReplicateCount > int_4)
		{
			return;
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		nestingShapeGroup_0.Shapes.ForEach(list.Add);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list[i];
			CAMShapeTool cAMShapeTool2 = method_48(cAMShapeTool);
			cAMShapeTool2.Move(cAMShapeTool.BoundingBoxCenter - cAMShapeTool2.BoundingBoxCenter);
			cAMShapeTool2.UpdateMeasurements();
			list2.Add(cAMShapeTool2);
		}
		CAMShapeTool camshapeTool_ = list2.First().Clone() as CAMShapeTool;
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		List<CAMShapeTool> source = method_50(camshapeTool_);
		NestingHelper.FilterRotations(ref source, this.rectangleF_0);
		List<CAMShapeTool> list4 = source.ToList();
		int_4 = nestingShapeGroup_0.PossibleQuantity;
		list3 = new List<CAMShapeTool>();
		bool flag = true;
		new CAMShapeTool();
		list4.ForEach((CAMShapeTool camshapeTool_4) =>
		{
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_4, 0.0 - double_0, 0.0 - double_0);
		});
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_0 = default;
		while (flag)
		{
			List<CAMShapeTool> list5 = new List<CAMShapeTool>();
			for (int num = 0; num < list4.Count; num++)
			{
				method_4(wpfcamCanvas_1);
				CAMShapeTool camshapeTool_2 = list4[num];
				if (!method_18(list_4, camshapeTool_2, 0))
				{
					list4.RemoveAt(num);
					num--;
				}
				else
				{
					NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, camshapeTool_2.DistanceOffset);
					list5.Add(camshapeTool_2);
				}
			}
			if (!(flag = list5.Count > 0))
			{
				continue;
			}
			CAMShapeTool cAMShapeTool3 = (from cAMShapeTool12 in list5
				orderby cAMShapeTool12.CenterOfGravityPoint.XWhole, cAMShapeTool12.CenterOfGravityPoint.YWhole
				select cAMShapeTool12).First().Clone() as CAMShapeTool;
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
			int num3 = smethod_4();
			if (num2 < 0)
			{
				num2 = num3 + num2;
			}
			if (num2 != 0)
			{
				RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list2);
				UnitPoint referencePoint = new UnitPoint(boundingRectangleLightCached.Left + boundingRectangleLightCached.Width / 2.0, boundingRectangleLightCached.Top + boundingRectangleLightCached.Height / 2.0);
				int num4 = smethod_6();
				for (int num5 = 0; num5 < list_0.Count; num5++)
				{
					CAMShapeTool cAMShapeTool4 = list_0[num5];
					cAMShapeTool4.RotateShape(num2 * num4, referencePoint);
					cAMShapeTool4.Rotation += num2;
					if (cAMShapeTool4.Rotation > num3)
					{
						cAMShapeTool4.Rotation -= num3;
					}
					CAMShapeTool cAMShapeTool5 = list_1[num5];
					cAMShapeTool5.RotateShape(num2 * num4, referencePoint);
					cAMShapeTool5.Rotation += num2;
					if (cAMShapeTool5.Rotation > num3)
					{
						cAMShapeTool5.Rotation -= num3;
					}
				}
			}
			CAMShapeTool cAMShapeTool6 = list_0.First();
			UnitPoint offSet = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - cAMShapeTool6.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - cAMShapeTool6.CurrentLocation.Top);
			for (int num6 = 0; num6 < list_0.Count; num6++)
			{
				CAMShapeTool cAMShapeTool7 = list_0[num6];
				cAMShapeTool7.Move(offSet);
				cAMShapeTool7.UpdateMeasurements();
				CAMShapeTool cAMShapeTool8 = list_1[num6];
				cAMShapeTool8.Move(cAMShapeTool7.BoundingBoxCenter - cAMShapeTool8.BoundingBoxCenter);
				cAMShapeTool8.UpdateMeasurements();
			}
			List<CAMShapeTool> list_2 = new List<CAMShapeTool>();
			RectangleLight boundingRectangleLightCached2 = RectangleHelper.GetBoundingRectangleLightCached(list_4);
			double num7 = ((boundingRectangleLightCached2.Left == double_2) ? 0.0 : boundingRectangleLightCached2.Left);
			double num8 = Math.Min(boundingRectangleLightCached2.Right, this.rectangleF_0.Right);
			num8 = RectangleHelper.GetBoundingRectangle(list_0).Width;
			ref SteelsCAM.DrawingGeometry.RectangleF reference = ref rectangleF_0;
			reference = new SteelsCAM.DrawingGeometry.RectangleF(num7, boundingRectangleLightCached2.Bottom + double_0, num8 + double_6, this.rectangleF_0.Bottom - boundingRectangleLightCached2.Bottom - double_4 - double_3);
			for (int num9 = 0; num9 < list_0.Count; num9++)
			{
				CAMShapeTool cAMShapeTool9 = list_0[num9];
				CAMShapeTool camshapeTool_3 = list_1[num9];
				if (!rectangleF_0.Contains(camshapeTool_3.CurrentLocation))
				{
					continue;
				}
				bool flag2 = false;
				for (int num10 = 0; num10 < list_4.Count; num10++)
				{
					CAMShapeTool cAMShapeTool10 = list_4[num10];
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
					NestingHelper.MoveAndUpdateShape(ref camshapeTool_3, camshapeTool_3.DistanceOffset);
					list_2.Add(camshapeTool_3);
				}
			}
			if (list_2.Count == 0)
			{
				CAMShapeTool cAMShapeTool11 = method_49(cAMShapeTool3);
				cAMShapeTool11.Move(cAMShapeTool3.BoundingBoxCenter - cAMShapeTool11.BoundingBoxCenter);
				cAMShapeTool11.UpdateMeasurements();
				method_5(wpfcamCanvas_1, cAMShapeTool11);
				method_25(cAMShapeTool11);
				list_9.Add(cAMShapeTool11);
				int_4 -= currentSheetReplicateCount;
				if (int_4 >= currentSheetReplicateCount)
				{
					list3.Add(cAMShapeTool3);
					continue;
				}
				break;
			}
			SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_2);
			bool bool_0 = rectangleF_0.Height > boundingRectangle.Height * 2.0 && rectangleF_0.Width > boundingRectangle.Width;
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
					SteelsCAM.DrawingGeometry.SizeF sizeF_ = default;
					list_2 = method_8(list_2, int_4, rectangleF_0, wpfcamCanvas_1, out sizeF_);
					int num11 = int_4;
					if (method_13(ref wpfcamCanvas_1, ref list_2, ref int_4, rectangleF_0, sizeF_))
					{
						if (int_4 <= 0 || num11 == int_4)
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
				method_5(wpfcamCanvas_1, item);
				method_25(item);
				list_9.Add(item);
				if (int_4 >= currentSheetReplicateCount)
				{
					int_4 -= currentSheetReplicateCount;
				}
				else
				{
					int_4 = 0;
				}
				if (int_4 < currentSheetReplicateCount)
				{
					break;
				}
			}
			if (int_4 >= currentSheetReplicateCount)
			{
				continue;
			}
			break;
		}
	}

	private void method_46(ref NestingShapeGroup nestingShapeGroup_0, WPFCamCanvas wpfcamCanvas_1, ref int int_4, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2)
	{
		double num = double_6 * 2.0;
		int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
		if (currentSheetReplicateCount > int_4)
		{
			return;
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		nestingShapeGroup_0.Shapes.ForEach(list.Add);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list[i];
			CAMShapeTool cAMShapeTool2 = method_48(cAMShapeTool);
			cAMShapeTool2.Move(cAMShapeTool.BoundingBoxCenter - cAMShapeTool2.BoundingBoxCenter);
			cAMShapeTool2.UpdateMeasurements();
			list2.Add(cAMShapeTool2);
		}
		CAMShapeTool camshapeTool_ = list2.First().Clone() as CAMShapeTool;
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		List<CAMShapeTool> source = method_50(camshapeTool_);
		NestingHelper.FilterRotations(ref source, rectangleF_0);
		List<CAMShapeTool> list4 = source.ToList();
		int_4 = nestingShapeGroup_0.PossibleQuantity;
		list3 = new List<CAMShapeTool>();
		bool flag = true;
		CAMShapeTool camshapeTool_2 = new CAMShapeTool();
		CAMShapeTool[] array = new CAMShapeTool[list4.Count];
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_3 = default;
		while (flag)
		{
			List<CAMShapeTool> list5 = new List<CAMShapeTool>();
			for (int j = 0; j < list4.Count; j++)
			{
				method_4(wpfcamCanvas_1);
				CAMShapeTool camshapeTool_3 = list4[j].Clone() as CAMShapeTool;
				if (list3.Count == 0)
				{
					if (rectangleF_2 == SteelsCAM.DrawingGeometry.RectangleF.Null)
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
				if (!method_18(list_4, camshapeTool_3, 0))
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
			int num2 = smethod_4();
			int num3 = cAMShapeTool3.Rotation - list_0[0].Rotation;
			if (num3 < 0)
			{
				num3 = num2 + num3;
			}
			if (num3 != 0)
			{
				RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list2);
				UnitPoint referencePoint = new UnitPoint(boundingRectangleLightCached.Left + boundingRectangleLightCached.Width / 2.0, boundingRectangleLightCached.Top + boundingRectangleLightCached.Height / 2.0);
				for (int num4 = 0; num4 < list_0.Count; num4++)
				{
					int num5 = smethod_6();
					CAMShapeTool cAMShapeTool4 = list_0[num4];
					cAMShapeTool4.RotateShape(num3 * num5, referencePoint);
					cAMShapeTool4.Rotation += num3;
					if (cAMShapeTool4.Rotation > num2)
					{
						cAMShapeTool4.Rotation -= num2;
					}
					CAMShapeTool cAMShapeTool5 = list_1[num4];
					cAMShapeTool5.RotateShape(num3 * num5, referencePoint);
					cAMShapeTool5.Rotation += num3;
					if (cAMShapeTool5.Rotation > num2)
					{
						cAMShapeTool5.Rotation -= num2;
					}
				}
			}
			CAMShapeTool cAMShapeTool6 = list_0.First();
			UnitPoint offSet = new UnitPoint(cAMShapeTool3.CurrentLocation.Left - cAMShapeTool6.CurrentLocation.Left, cAMShapeTool3.CurrentLocation.Top - cAMShapeTool6.CurrentLocation.Top);
			for (int num6 = 0; num6 < list_0.Count; num6++)
			{
				CAMShapeTool cAMShapeTool7 = list_0[num6];
				cAMShapeTool7.Move(offSet);
				cAMShapeTool7.UpdateMeasurements();
				CAMShapeTool cAMShapeTool8 = list_1[num6];
				cAMShapeTool8.Move(cAMShapeTool7.BoundingBoxCenter - cAMShapeTool8.BoundingBoxCenter);
				cAMShapeTool8.UpdateMeasurements();
			}
			List<CAMShapeTool> list_2 = new List<CAMShapeTool>();
			RectangleLight boundingRectangleLightCached2 = RectangleHelper.GetBoundingRectangleLightCached(list_4);
			double num7 = ((boundingRectangleLightCached2.Left == double_2) ? 0.0 : boundingRectangleLightCached2.Left);
			double num8 = Math.Min(boundingRectangleLightCached2.Right, rectangleF_0.Right);
			ref SteelsCAM.DrawingGeometry.RectangleF reference = ref rectangleF_3;
			reference = new SteelsCAM.DrawingGeometry.RectangleF(num7, boundingRectangleLightCached2.Bottom + num, num8 + double_6, rectangleF_0.Bottom - boundingRectangleLightCached2.Bottom);
			for (int num9 = 0; num9 < list_0.Count; num9++)
			{
				CAMShapeTool cAMShapeTool9 = list_0[num9];
				CAMShapeTool camshapeTool_4 = list_1[num9];
				if (!rectangleF_3.Contains(camshapeTool_4.CurrentLocation))
				{
					continue;
				}
				bool flag2 = false;
				for (int num10 = 0; num10 < list_4.Count; num10++)
				{
					CAMShapeTool cAMShapeTool10 = list_4[num10];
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
				CAMShapeTool cAMShapeTool11 = method_49(cAMShapeTool3);
				cAMShapeTool11.Move(cAMShapeTool3.BoundingBoxCenter - cAMShapeTool11.BoundingBoxCenter);
				cAMShapeTool11.UpdateMeasurements();
				method_5(wpfcamCanvas_1, cAMShapeTool11);
				method_25(cAMShapeTool11);
				list_9.Add(cAMShapeTool11);
				int_4 -= currentSheetReplicateCount;
				if (int_4 >= currentSheetReplicateCount)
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
					SteelsCAM.DrawingGeometry.SizeF sizeF_ = default;
					list_2 = method_8(list_2, int_4, rectangleF_3, wpfcamCanvas_1, out sizeF_);
					int num11 = int_4;
					if (method_13(ref wpfcamCanvas_1, ref list_2, ref int_4, rectangleF_3, sizeF_))
					{
						if (int_4 <= 0 || num11 == int_4)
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
				method_5(wpfcamCanvas_1, item);
				method_25(item);
				list_9.Add(item);
				if (int_4 >= currentSheetReplicateCount)
				{
					int_4 -= currentSheetReplicateCount;
				}
				else
				{
					int_4 = 0;
				}
				if (int_4 < currentSheetReplicateCount)
				{
					break;
				}
			}
			if (int_4 >= currentSheetReplicateCount)
			{
				continue;
			}
			break;
		}
	}

	private void method_47(WPFCamCanvas wpfcamCanvas_1, ref IEnumerable<CAMShapeTool> ienumerable_0, double double_10)
	{
		if (wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count == 0)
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
		List<CAMShapeTool> list2 = method_23(ienumerable_0);
		list2.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
		while (num < list.Count)
		{
			list2.Insert(0, camshapeTool_0);
			NestingShapeGroup nestingShapeGroup = method_7(list2.ToList(), double_10, ienumerable_0);
			if (nestingShapeGroup.Shapes.Count < 2)
			{
				break;
			}
			List<CAMShapeTool> list_0 = new List<CAMShapeTool>();
			nestingShapeGroup.Shapes.Skip(1).ToList().ForEach((CAMShapeTool cAMShapeTool) =>
			{
				list_0.Add(cAMShapeTool.Clone() as CAMShapeTool);
			});
			NestingShapeGroup nestingShapeGroup2 = new NestingShapeGroup(list_0, double_10);
			smethod_2(ienumerable_0, nestingShapeGroup2);
			int num2 = (nestingShapeGroup2.PossibleQuantity = Math.Floor(nestingShapeGroup2.PossibleQuantity.ConvertToSingleSafe() / wpfcamCanvas_1.CurrentSheetReplicateCount.ConvertToSingleSafe()).ConvertToInt32Safe());
			if (num2 == 0)
			{
				break;
			}
			int num4 = num2;
			for (int num5 = num; num5 < list.Count; num5++)
			{
				method_3();
				CAMShapeTool shape = list[num5];
				List<CAMShapeTool> list_1 = new List<CAMShapeTool>();
				nestingShapeGroup.Shapes.ForEach((CAMShapeTool cAMShapeTool) =>
				{
					list_1.Add(cAMShapeTool.Clone() as CAMShapeTool);
				});
				double double_11 = shape.RotationAngle - list_1[0].RotationAngle;
				double double_12 = shape.RotationAngleAdjusted - list_1[0].RotationAngleAdjusted;
				smethod_3(list_1, double_11, wpfcamCanvas_1);
				smethod_3(list_1, double_12, wpfcamCanvas_1);
				IEnumerable<CAMShapeTool> enumerable = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => !string.Equals(idrawObject_0.Id, shape.Id)).Cast<CAMShapeTool>();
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
				method_6(wpfcamCanvas_1, list_1);
				num2--;
				num++;
				if (num5 == list.Count - 1 || num2 == 0)
				{
					break;
				}
			}
			wpfcamCanvas_1.DoInvalidate();
			int num6 = (num4 - num2) * wpfcamCanvas_1.CurrentSheetReplicateCount;
			num2 = nestingShapeGroup2.PossibleQuantity - num6;
			method_15(num2, nestingShapeGroup2, ref ienumerable_0);
			list2 = method_23(ienumerable_0);
			list2.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
		}
	}

	private CAMShapeTool method_48(CAMShapeTool camshapeTool_0)
	{
		return list_2.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id).First((CAMShapeTool cAMShapeTool) => cAMShapeTool.Rotation == camshapeTool_0.Rotation).Clone() as CAMShapeTool;
	}

	private CAMShapeTool method_49(CAMShapeTool camshapeTool_0)
	{
		return list_3.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id).First((CAMShapeTool cAMShapeTool) => cAMShapeTool.Rotation == camshapeTool_0.Rotation).Clone() as CAMShapeTool;
	}

	private List<CAMShapeTool> method_50(CAMShapeTool camshapeTool_0)
	{
		return (from cAMShapeTool in list_2.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id)
			select cAMShapeTool.Clone() as CAMShapeTool).ToList();
	}

	private List<CAMShapeTool> method_51(CAMShapeTool camshapeTool_0)
	{
		return (from cAMShapeTool in list_3.Find((List<CAMShapeTool> list_0) => list_0.First().Id == camshapeTool_0.Id)
			select cAMShapeTool.Clone() as CAMShapeTool).ToList();
	}

	private void method_52(ref CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
	{
		SteelsCAM.DrawingGeometry.RectangleF boundingBox = camshapeTool_1.BoundingBox;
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

	private List<CAMShapeTool> method_53(List<CAMShapeTool> list_10, double double_10, double double_11, int int_4, List<CAMShapeTool> list_11, bool bool_1, bool bool_2, out List<CAMShapeTool> list_12)
	{
		double num = smethod_5();
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_ = rectangleF_0;
		rectangleF_.Inflate(double_6 * 4.0, double_6 * 4.0);
		List<List<CAMShapeTool>> list = new List<List<CAMShapeTool>>();
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_10);
		UnitPoint unitPoint = new UnitPoint(boundingRectangleCached.Width / 2.0, boundingRectangleCached.Height / 2.0);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		int num2 = (bool_1 ? 1 : 2);
		int num3 = (bool_2 ? 1 : 2);
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num3; j++)
			{
				UnitPoint unitPoint2 = new UnitPoint((double)i * double_10 + unitPoint.XWhole, (double)j * double_11 + unitPoint.YWhole);
				List<CAMShapeTool> list_13 = new List<CAMShapeTool>();
				list_10.ForEach((CAMShapeTool cAMShapeTool2) =>
				{
					list_13.Add(cAMShapeTool2.Clone() as CAMShapeTool);
				});
				NestingHelper.MoveShapesCenterToSpecificLocation(ref list_13, unitPoint2);
				SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_13);
				if (!(boundingRectangle.Bottom > rectangleF_0.Height) && !(boundingRectangle.Right > rectangleF_0.Width))
				{
					list.Add(list_13);
					list2.AddRange(list_13);
				}
			}
		}
		CAMShapeTool camshapeTool_0 = list.First().First();
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_2 = RectangleHelper.GetBoundingRectangle(list.First());
		rectangleF_2.Inflate(double_6 * 4.0, double_6 * 4.0);
		List<CAMShapeTool> list3 = method_24(list_11);
		list3.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.BoundingArea > rectangleF_2.Area());
		list3.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id);
		double double_12 = RectangleHelper.GetBoundingRectangle(list2).Area() - camshapeTool_0.Area();
		list3.RemoveAll((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Area() > double_12);
		List<CAMShapeTool> list_14 = new List<CAMShapeTool>();
		list.ForEach((List<CAMShapeTool> collection) =>
		{
			list_14.AddRange(collection);
		});
		int count = list_14.Count;
		list_12 = new List<CAMShapeTool>();
		foreach (CAMShapeTool camshapeTool_1 in list3)
		{
			CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
			List<CAMShapeTool> list_15 = method_51(camshapeTool_2);
			List<CAMShapeTool> list4 = method_50(camshapeTool_2);
			list_15 = NestingHelper.CreateRotations(list_15[0], num);
			list4 = NestingHelper.CreateRotations(list4[0], num);
			list_15 = NestingHelper.FilterRotations(list_15);
			list4 = list4.Where((CAMShapeTool cAMShapeTool2) => list_15.FirstOrDefault((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Rotation == cAMShapeTool2.Rotation) != null).ToList();
			list4.ForEach((CAMShapeTool camshapeTool_4) =>
			{
				NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_4, rectangleF_2.Left, rectangleF_2.Top);
			});
			bool flag = true;
			int num4 = Enumerable.Count(list_11, (CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_1.Id);
			num4 /= int_4;
			while (flag)
			{
				method_3();
				List<CAMShapeTool> list5 = new List<CAMShapeTool>();
				for (int num5 = 0; num5 < list4.Count; num5++)
				{
					CAMShapeTool cAMShapeTool = list4[num5];
					if (method_54(list_14, cAMShapeTool, 0, rectangleF_2, rectangleF_) && (!bool_1 || !(cAMShapeTool.BoundingBox.Right > rectangleF_2.Right)))
					{
						if (list5.Count <= num5)
						{
							list5.Add(cAMShapeTool);
						}
						else
						{
							list5[num5] = cAMShapeTool;
						}
					}
				}
				if (flag = list5.Count > 0)
				{
					CAMShapeTool camshapeTool_3 = (from cAMShapeTool2 in list5
						orderby cAMShapeTool2.CenterOfGravityPoint.XWhole, cAMShapeTool2.CenterOfGravityPoint.YWhole
						select cAMShapeTool2).First();
					camshapeTool_2 = list_15.First((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Rotation == camshapeTool_3.Rotation).Clone() as CAMShapeTool;
					UnitPoint unitPoint3 = camshapeTool_3.CenterOfGravityPoint - camshapeTool_2.CenterOfGravityPoint;
					NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, unitPoint3);
					list_12.Add(camshapeTool_3.Clone() as CAMShapeTool);
					list_14.Add(camshapeTool_2);
					num4 -= int_4;
					if (num4 < int_4)
					{
						break;
					}
				}
			}
		}
		return list_14.Skip(count).ToList();
	}

	private bool method_54(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_4, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, SteelsCAM.DrawingGeometry.RectangleF rectangleF_3)
	{
		double num = method_37(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
		double num2 = 1.0 * CommonConstants.MMScan;
		_ = rectangleF_2.Right;
		double num3 = rectangleF_2.Bottom - double_6 * 2.0;
		num3 = RectangleHelper.GetBoundingRectangle(ilist_0.ToList()).Height;
		if (int_4 == -1)
		{
			int_4 = 0;
		}
		for (int i = int_4; i < ilist_0.Count; i++)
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
				method_3();
				if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide)
				{
					shapeIntersectionResult.VerticalDistance = camshapeTool_0.CurrentLocation.Height - double_6 * 2.0;
				}
				NestingHelper.MoveShapeToResolveIntersection(camshapeTool_0, shapeIntersectionResult.VerticalDistance, num2);
				if (!(camshapeTool_0.CurrentLocation.Top < rectangleF_2.Bottom) || !(camshapeTool_0.CurrentLocation.Bottom < rectangleF_3.Bottom))
				{
					double num4 = camshapeTool_0.CurrentLocation.Left + num;
					NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num4, rectangleF_2.Location.Y);
				}
				if (!(camshapeTool_0.CurrentLocation.Left > rectangleF_2.Right) && camshapeTool_0.CurrentLocation.Right <= rectangleF_3.Right)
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
		return method_55(ilist_0, camshapeTool_0, int_4, rectangleF_2, rectangleF_3);
	}

	private bool method_55(IList<CAMShapeTool> ilist_0, CAMShapeTool camshapeTool_0, int int_4, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, SteelsCAM.DrawingGeometry.RectangleF rectangleF_3)
	{
		double mMScan = CommonConstants.MMScan;
		double mMScan2 = CommonConstants.MMScan;
		double right = rectangleF_2.Right;
		double bottom = rectangleF_2.Bottom;
		if (int_4 == -1)
		{
			int_4 = 0;
		}
		int num = int_4;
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
							if (!(camshapeTool_0.CurrentLocation.Top < rectangleF_2.Bottom) || !(camshapeTool_0.CurrentLocation.Bottom < rectangleF_3.Bottom))
							{
								double num2 = camshapeTool_0.CurrentLocation.Left + mMScan;
								NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, num2, rectangleF_2.Location.Y);
							}
							if (!(camshapeTool_0.CurrentLocation.Left > rectangleF_2.Right) && camshapeTool_0.CurrentLocation.Right <= rectangleF_3.Right)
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
			UnitPoint unitPoint = method_19(ilist_0, camshapeTool_0);
			NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_0, unitPoint.XWhole, unitPoint.YWhole);
			camshapeTool_0.UpdateMeasurementsAndLocation();
			return true;
		}
		return false;
	}

	private void method_56(WPFCamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_10, double double_10, double double_11)
	{
		int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
		List<CAMShapeTool> list = null;
		List<CAMShapeTool> list_11 = null;
		for (int i = 0; i < list_8.Count; i++)
		{
			List<Class298> list2 = list_8[i].List_0;
			int num = 0;
			while (num < list2.Count)
			{
				Class298 @class = list2[num];
				int count = @class.List_0.Count;
				List<CAMShapeTool> list3 = new List<CAMShapeTool>();
				list3.AddRange(@class.List_0);
				SteelsCAM.DrawingGeometry.SizeF sizeF = smethod_0(@class.List_0, wpfcamCanvas_1);
				double_10 = sizeF.Height;
				double_11 = sizeF.Width;
				bool bool_ = list_8.Count == 1;
				bool bool_2 = list2.Count == 1;
				list = method_53(list3, double_11, double_10, currentSheetReplicateCount, list_10, bool_, bool_2, out list_11);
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
				SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list4);
				UnitPoint unitPoint = new UnitPoint(boundingRectangle.Left, boundingRectangle.Top);
				while (true)
				{
					Class298 class2 = list2[num];
					SteelsCAM.DrawingGeometry.RectangleF rectangleF = class2.RectangleF_0;
					UnitPoint unitPoint2 = new UnitPoint(rectangleF.Left - boundingRectangle.Left, rectangleF.Top - boundingRectangle.Top);
					if (list2[num].List_0.Count != count)
					{
						break;
					}
					List<CAMShapeTool> list6 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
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
								method_5(wpfcamCanvas_1, camshapeTool_1);
								list_10.RemoveRange(num5, currentSheetReplicateCount);
								list2[num].method_1(camshapeTool_1);
								list_4.Add(camshapeTool_1);
								wpfcamCanvas_1.DoInvalidate();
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

	private void method_57(WPFCamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_10, double double_10, double double_11)
	{
		int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
		List<CAMShapeTool> list = null;
		List<CAMShapeTool> list_11 = null;
		string text = string.Empty;
		bool flag = false;
		_ = wpfcamCanvas_1.ConfigurationSettings.DistanceBetweenShapes;
		for (int i = 0; i < list_8.Count; i++)
		{
			List<Class298> list2 = list_8[i].List_0;
			int num = 0;
			while (num < list2.Count)
			{
				Class298 @class = list2[num];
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
						SteelsCAM.DrawingGeometry.SizeF sizeF = smethod_0(@class.List_0, wpfcamCanvas_1);
						double_10 = sizeF.Height;
						double_11 = sizeF.Width;
					}
					bool bool_ = list_8.Count == 1;
					bool bool_2 = list2.Count == 1;
					if (flag || list == null || list.Count == 0)
					{
						list = method_53(list3, double_11, double_10, currentSheetReplicateCount, list_10, bool_, bool_2, out list_11);
					}
					if (list.Count == 0)
					{
						return;
					}
					flag = false;
				}
				List<CAMShapeTool> collection = @class.List_0.Where((CAMShapeTool cAMShapeTool2) => !string.Equals(cAMShapeTool2.Id, string_0)).ToList();
				List<CAMShapeTool> list4 = list.ToList();
				List<CAMShapeTool> list5 = list_11.ToList();
				int num2 = -1;
				List<CAMShapeTool> list6 = list4.Distinct(new CAMShapeIDComparer()).ToList();
				using (List<CAMShapeTool>.Enumerator enumerator = list6.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Func<CAMShapeTool, bool> func = null;
						Func<CAMShapeTool, bool> func2 = null;
						CAMShapeTool camshapeTool_0 = enumerator.Current;
						func = (CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id;
						int num3 = Enumerable.Count(list_10, func);
						int num4 = num3;
						func2 = (CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_0.Id;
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
					Class298 class2 = list2[num];
					SteelsCAM.DrawingGeometry.RectangleF rectangleF = class2.RectangleF_0;
					UnitPoint unitPoint2 = new UnitPoint(rectangleF.Left - unitPoint.X, rectangleF.Top - unitPoint.Y);
					if (list2[num].List_0.Count != count)
					{
						break;
					}
					List<CAMShapeTool> list7 = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
					list7.ForEach((CAMShapeTool cAMShapeTool2) =>
					{
						cAMShapeTool2.UpdateMeasurementsAndLocation();
					});
					for (int num5 = 0; num5 < list4.Count; num5++)
					{
						CAMShapeTool cAMShapeTool = list4[num5];
						CAMShapeTool camshapeTool_1 = cAMShapeTool.Clone() as CAMShapeTool;
						CAMShapeTool camshapeTool_2 = list5[num5].Clone() as CAMShapeTool;
						int num6 = list_10.FindIndex((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_1.Id);
						if (num6 != -1)
						{
							NestingHelper.MoveAndUpdateShape(ref camshapeTool_1, unitPoint2);
							NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, unitPoint2);
							if (!ShapeIntersectionRemovalHelper.IsShapeIntersection(list7, new List<CAMShapeTool> { camshapeTool_2 }) && rectangleF.Bottom > camshapeTool_1.BoundingBox.Top && rectangleF.Right > camshapeTool_1.BoundingBox.Left && NestingHelper.IsShapeInsideSheet(ref rectangleF_0, camshapeTool_1) && (i != list_8.Count - 1 || !(list2[num].RectangleF_0.Right < camshapeTool_1.BoundingBox.Right)))
							{
								list7.Add(camshapeTool_1);
								method_5(wpfcamCanvas_1, camshapeTool_1);
								list_10.RemoveRange(num6, currentSheetReplicateCount);
								list2[num].method_1(camshapeTool_1);
								list_4.Add(camshapeTool_1);
								method_3();
								wpfcamCanvas_1.DoInvalidate();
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
				list6 = list4.Distinct(new CAMShapeIDComparer()).ToList();
				using (List<CAMShapeTool>.Enumerator enumerator2 = list6.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Func<CAMShapeTool, bool> func3 = null;
						Func<CAMShapeTool, bool> func4 = null;
						CAMShapeTool camshapeTool_3 = enumerator2.Current;
						func3 = (CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_3.Id;
						int num7 = Enumerable.Count(list_10, func3);
						int num8 = num7;
						func4 = (CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_3.Id;
						num7 = num8 / Enumerable.Count(list4, func4);
						if (num2 == -1 || num2 > num7)
						{
							num2 = num7;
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

	private List<CAMShapeTool> method_58(WPFCamCanvas wpfcamCanvas_1, CAMShapeTool camshapeTool_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_2, int int_4)
	{
		Configuration configuration = Configuration.GetConfiguration();
		double offsetBy = configuration.DistanceBetweenShapes / 2.0 + 0.0001;
		CAMShapeTool cAMShapeTool = camshapeTool_0.Offset(offsetBy, isInsideOffset: false, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, canResolveLoops: false) as CAMShapeTool;
		double height = cAMShapeTool.BoundingBox.Height;
		double width = cAMShapeTool.BoundingBox.Width;
		double num = Math.Floor(rectangleF_2.Height / height);
		double num2 = Math.Floor(rectangleF_2.Width / width);
		double num3 = num * num2;
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = new SteelsCAM.DrawingGeometry.RectangleF(rectangleF_2.Left, rectangleF_2.Top, num2 * width, num * height);
		if (num3 > (double)int_4)
		{
			num3 = int_4;
			num2 = Math.Ceiling(num3 / num);
			if (Convert.ToInt32(num2) == 1)
			{
				num = int_4;
			}
			rectangleF = new SteelsCAM.DrawingGeometry.RectangleF(rectangleF_2.Left, rectangleF_2.Top, num2 * width, num * height);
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
		SteelsCAM.DrawingGeometry.SizeF sizeF_ = default;
		method_8(list2, int_4, rectangleF_0, wpfcamCanvas_1, out sizeF_);
		double num7 = Math.Floor(rectangleF_2.Width / sizeF_.Width);
		double num8 = Math.Floor(rectangleF_2.Height / sizeF_.Height);
		double num9 = num7 * num8 * 2.0;
		SteelsCAM.DrawingGeometry.RectangleF rectangleF2 = new SteelsCAM.DrawingGeometry.RectangleF(rectangleF_2.Left, rectangleF_2.Top, num7 * sizeF_.Width, num8 * sizeF_.Height);
		if (num9 > (double)int_4)
		{
			num9 = int_4;
			num7 = Math.Ceiling(num9 / (num8 * 2.0));
			if (Convert.ToInt32(num7) == 1)
			{
				num8 = Math.Floor((double)int_4 / 2.0);
			}
			rectangleF2 = new SteelsCAM.DrawingGeometry.RectangleF(rectangleF_2.Left, rectangleF_2.Top, num7 * sizeF_.Width, num8 * sizeF_.Height);
		}
		if ((num3 == (double)int_4 && rectangleF.Area() < rectangleF2.Area()) || num9 < num3)
		{
			list2.Clear();
			list2.Add(camshapeTool_0);
		}
		return list2;
	}

	private void method_59(WPFCamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_10, ref IEnumerable<CAMShapeTool> ienumerable_0, double double_10)
	{
		if (wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Count == 0)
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
		List<CAMShapeTool> list = method_23(ienumerable_0);
		list.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
		while (num < list_10.Count)
		{
			list.Insert(0, camshapeTool_0);
			NestingShapeGroup nestingShapeGroup = method_7(list.ToList(), double_10, ienumerable_0);
			if (nestingShapeGroup.Shapes.Count < 2)
			{
				break;
			}
			List<CAMShapeTool> list_11 = new List<CAMShapeTool>();
			nestingShapeGroup.Shapes.Skip(1).ToList().ForEach((CAMShapeTool cAMShapeTool) =>
			{
				list_11.Add(cAMShapeTool.Clone() as CAMShapeTool);
			});
			NestingShapeGroup nestingShapeGroup2 = new NestingShapeGroup(list_11, double_10);
			smethod_2(ienumerable_0, nestingShapeGroup2);
			int num2 = (nestingShapeGroup2.PossibleQuantity = Math.Floor(nestingShapeGroup2.PossibleQuantity.ConvertToSingleSafe() / wpfcamCanvas_1.CurrentSheetReplicateCount.ConvertToSingleSafe()).ConvertToInt32Safe());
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
				smethod_3(list_12, shape.RotationAngle, wpfcamCanvas_1);
				IEnumerable<CAMShapeTool> enumerable = wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => !string.Equals(idrawObject_0.Id, shape.Id)).Cast<CAMShapeTool>();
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
				method_6(wpfcamCanvas_1, list_12);
				num2--;
				num++;
				if (num5 == list_10.Count - 1 || num2 == 0)
				{
					break;
				}
			}
			wpfcamCanvas_1.DoInvalidate();
			int num6 = (num4 - num2) * wpfcamCanvas_1.CurrentSheetReplicateCount;
			num2 = nestingShapeGroup2.PossibleQuantity - num6;
			method_15(num2, nestingShapeGroup2, ref ienumerable_0);
			list = method_23(ienumerable_0);
			list.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_0.Id);
		}
	}

	private List<CAMShapeTool> method_60(List<CAMShapeTool> list_10, double double_10, double double_11, int int_4, List<CAMShapeTool> list_11, bool bool_1, bool bool_2)
	{
		List<CAMShapeTool> list_12 = list_11.ToList();
		double num = smethod_5();
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_ = rectangleF_0;
		rectangleF_.Inflate(double_6 * 4.0, double_6 * 4.0);
		List<List<CAMShapeTool>> list = new List<List<CAMShapeTool>>();
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_10);
		UnitPoint unitPoint = new UnitPoint(boundingRectangleCached.Width / 2.0, boundingRectangleCached.Height / 2.0);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		int num2 = (bool_1 ? 1 : 2);
		int num3 = (bool_2 ? 1 : 2);
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num3; j++)
			{
				UnitPoint unitPoint2 = new UnitPoint((double)i * double_10 + unitPoint.XWhole, (double)j * double_11 + unitPoint.YWhole);
				List<CAMShapeTool> list_13 = new List<CAMShapeTool>();
				list_10.ForEach((CAMShapeTool cAMShapeTool3) =>
				{
					list_13.Add(cAMShapeTool3.Clone() as CAMShapeTool);
				});
				NestingHelper.MoveShapesCenterToSpecificLocation(ref list_13, unitPoint2);
				SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_13);
				if (!(boundingRectangle.Bottom > rectangleF_0.Height) && !(boundingRectangle.Right > rectangleF_0.Width))
				{
					list.Add(list_13);
					list2.AddRange(list_13);
				}
			}
		}
		CAMShapeTool camshapeTool_0 = list.First().First();
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_2 = RectangleHelper.GetBoundingRectangle(list.First());
		rectangleF_2.Inflate(double_6 * 4.0, double_6 * 4.0);
		List<CAMShapeTool> list3 = method_24(list_12);
		list3.RemoveAll((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.BoundingArea > rectangleF_2.Area());
		list3.RemoveAll((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Id == camshapeTool_0.Id);
		double double_12 = RectangleHelper.GetBoundingRectangle(list2).Area() - camshapeTool_0.Area();
		list3.RemoveAll((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Area() > double_12);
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
			List<CAMShapeTool> list_15 = method_51(camshapeTool_2);
			List<CAMShapeTool> list4 = method_50(camshapeTool_2);
			list_15 = NestingHelper.CreateRotations(list_15[0], num);
			list4 = NestingHelper.CreateRotations(list4[0], num);
			list_15 = NestingHelper.FilterRotations(list_15);
			list4 = list4.Where((CAMShapeTool cAMShapeTool3) => list_15.FirstOrDefault((CAMShapeTool cAMShapeTool4) => cAMShapeTool4.Rotation == cAMShapeTool3.Rotation) != null).ToList();
			list4.ForEach((CAMShapeTool camshapeTool_6) =>
			{
				NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool_6, rectangleF_2.Left, rectangleF_2.Top);
			});
			bool flag = true;
			int num4 = Enumerable.Count(list_12, (CAMShapeTool cAMShapeTool3) => cAMShapeTool3.Id == camshapeTool_1.Id);
			num4 /= int_4;
			CAMShapeTool cAMShapeTool = null;
			NestingShapeGroup nestingShapeGroup = null;
			while (flag)
			{
				List<CAMShapeTool> list5 = new List<CAMShapeTool>();
				for (int num5 = 0; num5 < list4.Count; num5++)
				{
					CAMShapeTool cAMShapeTool2 = list4[num5];
					if (method_54(list_14, cAMShapeTool2, 0, rectangleF_2, rectangleF_) && (!bool_1 || !(cAMShapeTool2.BoundingBox.Right > rectangleF_2.Right)))
					{
						if (list5.Count <= num5)
						{
							list5.Add(cAMShapeTool2);
						}
						else
						{
							list5[num5] = cAMShapeTool2;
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
				num4 -= int_4;
				CAMShapeTool camshapeTool_4 = list_12.First((CAMShapeTool cAMShapeTool3) => string.Equals(cAMShapeTool3.Id, camshapeTool_2.Id));
				list_12.Remove(camshapeTool_4);
				double double_13 = double_6 * 2.0;
				List<CAMShapeTool> list6 = new List<CAMShapeTool>();
				CAMShapeTool camshapeTool_5 = null;
				if (cAMShapeTool != null && string.Equals(cAMShapeTool.Id, camshapeTool_3.Id) && nestingShapeGroup != null && nestingShapeGroup.PossibleQuantity > 0)
				{
					List<CAMShapeTool> list7 = nestingShapeGroup.Shapes.ToList();
					camshapeTool_5 = list7.First();
					double double_14 = camshapeTool_3.RotationAngle - camshapeTool_5.RotationAngle;
					if (double_14 > 0.0)
					{
						list7.ForEach((CAMShapeTool cAMShapeTool3) =>
						{
							cAMShapeTool3.RotateShape(double_14, camshapeTool_5.BoundingBoxCenter);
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
						nestingShapeGroup = method_7(list8, double_13, list_12);
						if (nestingShapeGroup.Shapes.Count > 1)
						{
							smethod_2(list_12, nestingShapeGroup);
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
				if (num4 < int_4)
				{
					break;
				}
			}
		}
		return list_14.Skip(count).ToList();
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
	private static double smethod_19(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Left.Round();
	}

	[CompilerGenerated]
	private static double smethod_20(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Top.Round();
	}

	[CompilerGenerated]
	private static double smethod_21(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Right.Round();
	}

	[CompilerGenerated]
	private static double smethod_22(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingBox.Bottom.Round();
	}

	[CompilerGenerated]
	private static double smethod_23(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_24(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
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
	private static bool smethod_27(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is UsedPortionTool;
	}

	[CompilerGenerated]
	private static bool smethod_28(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is UsedPortionTool;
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
	private static CAMShapeTool smethod_43(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static void smethod_44(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.RotateShape(camshapeTool_0.RotationAngle, camshapeTool_0.BoundingBoxCenter);
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_45(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static double smethod_46(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_47(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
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
	private static CAMShapeTool smethod_50(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_51(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static double smethod_52(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_53(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_54(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_55(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static void smethod_56(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_57(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static double smethod_58(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_59(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CenterOfGravityPoint.YWhole;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_60(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_61(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone() as CAMShapeTool;
	}
}
