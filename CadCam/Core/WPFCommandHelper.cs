using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class WPFCommandHelper
{
	public class PreparedData
	{
		public CloseShapeTool sideShape;

		public CloseShapeTool sideBevelShape;

		public bool checkBothSideShapes;

		public bool shapeHasBottomBevel;
	}

	public class PreparedDataShape
	{
		public PreparedData Outer;

		public List<PreparedData> Inner;
	}

	[CompilerGenerated]
	private sealed class Class2275
	{
		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.Move(unitPoint_0);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.Move(unitPoint_0);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.Move(unitPoint_0);
		}

		public void method_3(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2276
	{
		public WPFCommandHelper wpfcommandHelper_0;

		public double double_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			if (camshapeTool_0.OffsettedPart == null)
			{
				camshapeTool_0.OffsettedPart = camshapeTool_0.OffsetPart(double_0);
				if (camshapeTool_0.OffsettedPart == null)
				{
					camshapeTool_0.OffsettedPart = ShapeHelper.OffsetCloseShapeForMovingPartOnly(double_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
				}
				BevelOffset.OffsetBevelCloseShape(camshapeTool_0.OffsettedPart, BevelCuttingType.Bottom, double_0, bool_3: false);
			}
			UnitPoint unitPoint = camshapeTool_0.CenterOfGravityPoint - camshapeTool_0.OffsettedPart.CenterOfGravityPoint;
			camshapeTool_0.OffsettedPart.Move(unitPoint);
			wpfcommandHelper_0.method_30(camshapeTool_0.OffsettedPart, BevelCuttingType.Bottom, unitPoint);
			camshapeTool_0.UpdateMeasurementsAndLocation();
			camshapeTool_0.OffsettedPart.UpdateMeasurementsAndLocation();
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			if (camshapeTool_0.OffsettedPart == null)
			{
				camshapeTool_0.OffsettedPart = camshapeTool_0.OffsetPart(double_0);
				if (camshapeTool_0.OffsettedPart == null)
				{
					camshapeTool_0.OffsettedPart = ShapeHelper.OffsetCloseShapeForMovingPartOnly(double_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
				}
				BevelOffset.OffsetBevelCloseShape(camshapeTool_0.OffsettedPart, BevelCuttingType.Bottom, double_0, bool_3: false);
			}
			UnitPoint unitPoint = camshapeTool_0.CenterOfGravityPoint - camshapeTool_0.OffsettedPart.CenterOfGravityPoint;
			camshapeTool_0.OffsettedPart.Move(unitPoint);
			wpfcommandHelper_0.method_30(camshapeTool_0.OffsettedPart, BevelCuttingType.Bottom, unitPoint);
			camshapeTool_0.UpdateMeasurementsAndLocation();
			camshapeTool_0.OffsettedPart.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class2277
	{
		private sealed class Class2278
		{
			public Class2277 class2277_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return camshapeTool_1.UniqueID == camshapeTool_0.UniqueID;
			}
		}

		public IEnumerable<CAMShapeTool> ienumerable_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return ienumerable_0.Count((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID == camshapeTool_0.UniqueID) > 1;
		}
	}

	[CompilerGenerated]
	private sealed class Class2279
	{
		private sealed class Class2280
		{
			public Class2279 class2279_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return camshapeTool_1.UniqueID == camshapeTool_0.UniqueID;
			}
		}

		public IEnumerable<CAMShapeTool> ienumerable_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return ienumerable_0.Count((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID == camshapeTool_0.UniqueID) > 1;
		}
	}

	public MovingCamShapeData ManualNestingMovingCamShapeData = new MovingCamShapeData();

	public CopyArrayCommandData CopyArrayMouseMoveCommandData;

	private static readonly object object_0 = new object();

	private List<IDrawObject> list_0 = new List<IDrawObject>();

	private List<DimensionToolV7> list_1 = new List<DimensionToolV7>();

	private List<IDrawObject> list_2 = new List<IDrawObject>();

	private List<DimensionToolV7> list_3 = new List<DimensionToolV7>();

	private List<CAMShapeTool> list_4 = new List<CAMShapeTool>();

	private static List<IDrawObject> list_5 = new List<IDrawObject>();

	private List<CAMShapeTool> list_6 = new List<CAMShapeTool>();

	public List<CAMShapeTool> ShadowCopyOfCAMShapes = new List<CAMShapeTool>();

	private List<CAMShapeTool> list_7 = new List<CAMShapeTool>();

	private UnitPoint unitPoint_0 = UnitPoint.Empty;

	private UnitPoint unitPoint_1 = UnitPoint.Empty;

	private UnitPoint unitPoint_2 = UnitPoint.Empty;

	public WPFCommonCanvas mCanvas;

	private IPartInfo ipartInfo_0;

	private static bool bool_0 = false;

	private static List<PreparedDataShape> list_8;

	private static Dictionary<CloseShapeTool, PreparedDataShape> dictionary_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_1;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_0;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_1;

	[CompilerGenerated]
	private static Action<IDrawObject> action_2;

	[CompilerGenerated]
	private static Action<IDrawObject> action_3;

	[CompilerGenerated]
	private static Action<IDrawObject> action_4;

	[CompilerGenerated]
	private static Converter<CAMShapeTool, IDrawObject> converter_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CAMShapeTool> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, string> func_3;

	[CompilerGenerated]
	private static Action<IDrawObject> action_5;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_4;

	[CompilerGenerated]
	private static Func<CAMShapeTool, PreparedDataShape> func_5;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_6;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_7;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_8;

	public List<IDrawObject> LstOriginals => list_0;

	public List<IDrawObject> LstCopy => list_2;

	public List<CAMShapeTool> OriginalCAMShapes => list_4;

	public List<CAMShapeTool> CopyOfCAMShapes => list_6;

	public IPartInfo LastPartInfo => ipartInfo_0;

	public UnitPoint OriginPoint
	{
		get
		{
			return unitPoint_0;
		}
		set
		{
			unitPoint_0 = value;
		}
	}

	public UnitPoint LastPoint => unitPoint_1;

	public WPFCommandHelper(WPFCommonCanvas wpfcommonCanvas_0)
	{
		mCanvas = wpfcommonCanvas_0;
	}

	public void Reset()
	{
		if (mCanvas is WPFCamCanvas)
		{
			list_4 = new List<CAMShapeTool>();
			list_6 = new List<CAMShapeTool>();
			ShadowCopyOfCAMShapes = new List<CAMShapeTool>();
			list_7 = new List<CAMShapeTool>();
			list_5 = new List<IDrawObject>();
		}
		list_0 = new List<IDrawObject>();
		list_1 = new List<DimensionToolV7>();
		list_2 = new List<IDrawObject>();
		list_3 = new List<DimensionToolV7>();
		unitPoint_0 = new UnitPoint(0.0, 0.0);
		unitPoint_1 = new UnitPoint(0.0, 0.0);
		unitPoint_2 = UnitPoint.Empty;
		ManualNestingMovingCamShapeData = new MovingCamShapeData();
		method_0();
	}

	public bool HandleMouseMoveForManualNestingExtended(ref UnitPoint unitPoint_3)
	{
		if (WPFManualNesting.CurrentShape == null)
		{
			return false;
		}
		double num;
		double num2;
		if (WPFManualNesting.ShapeLastPosition.IsEmpty)
		{
			num = 0.0;
			num2 = 0.0;
			WPFManualNesting.ShapeLastPosition = new UnitPoint(num, num2);
		}
		else
		{
			num = WPFManualNesting.ShapeLastPosition.XWhole;
			num2 = WPFManualNesting.ShapeLastPosition.YWhole;
		}
		double xWhole = unitPoint_3.XWhole;
		double yWhole = unitPoint_3.YWhole;
		RectangleLight rectangleLight = RectangleLight.New(WPFManualNesting.CurrentShapeShadow.CurrentLocation);
		RectangleLight sheetRectangle = WPFManualNesting.SheetRectangle;
		double double_;
		if (xWhole < sheetRectangle.Left)
		{
			double_ = sheetRectangle.Left - rectangleLight.Left;
		}
		else
		{
			double_ = ((!(xWhole > sheetRectangle.Right)) ? (xWhole - num) : (sheetRectangle.Right - rectangleLight.Right));
		}
		double double_2;
		if (yWhole < sheetRectangle.Top)
		{
			double_2 = sheetRectangle.Top - rectangleLight.Top;
		}
		else
		{
			double_2 = ((!(yWhole > sheetRectangle.Bottom)) ? (yWhole - num2) : (sheetRectangle.Bottom - rectangleLight.Bottom));
		}
		UnitPoint unitPoint = new UnitPoint(double_, double_2);
		if (unitPoint.IsZero)
		{
			return false;
		}
		rectangleLight.Offset(double_, double_2);
		WPFManualNesting.CurrentShapeShadow.CAMShapeParam.ClosedShapeOuterLayer.Move(unitPoint);
		WPFManualNesting.CurrentShapeOffsetted.Move(WPFManualNesting.CurrentShapeShadow.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(WPFManualNesting.CurrentShapeOffsetted.BoundingBox));
		rectangleLight = RectangleLight.New(WPFManualNesting.CurrentShapeShadow.BoundingBox);
		UnitPoint offSet = default;
		if (rectangleLight.Left.LessThanInPrecision(sheetRectangle.Left, 3) || rectangleLight.Right.GreaterThanInPrecision(sheetRectangle.Right, 3))
		{
			offSet = new UnitPoint(0.0 - unitPoint.XWhole, 0.0);
			unitPoint.XWhole = 0.0;
		}
		if (rectangleLight.Top.LessThanInPrecision(sheetRectangle.Top, 3) || rectangleLight.Bottom.GreaterThanInPrecision(sheetRectangle.Bottom, 4))
		{
			offSet = new UnitPoint(offSet.XWhole, 0.0 - unitPoint.YWhole);
			unitPoint.YWhole = 0.0;
		}
		WPFManualNesting.CurrentShapeOffsetted.Move(offSet);
		WPFManualNesting.CurrentShapeShadow.CAMShapeParam.ClosedShapeOuterLayer.Move(offSet);
		if (unitPoint == new UnitPoint(0.0, 0.0))
		{
			return false;
		}
		ManualNestingMovingCamShapeData.ShadowOffset += unitPoint;
		rectangleLight = RectangleLight.New(WPFManualNesting.CurrentShapeShadow.BoundingBox);
		WPFManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
		if (!smethod_5(WPFManualNesting.CurrentShape.CAMShapeParam.ClosedShapeOuterLayer, WPFManualNesting.CurrentShapeOffsetted, WPFManualNesting.SheetShapes, rectangleLight, sheetRectangle))
		{
			UnitPoint unitPoint2 = new UnitPoint(WPFManualNesting.CurrentShapeShadow.CurrentLocation.Left - WPFManualNesting.CurrentShape.CurrentLocation.Left, WPFManualNesting.CurrentShapeShadow.CurrentLocation.Top - WPFManualNesting.CurrentShape.CurrentLocation.Top);
			WPFManualNesting.CurrentShape.CAMShapeParam.ClosedShapeOuterLayer.Move(unitPoint2);
			ManualNestingMovingCamShapeData.Offset += unitPoint2;
		}
		else
		{
			method_5(WPFManualNesting.CurrentShape, WPFManualNesting.SheetShapes, unitPoint, sheetRectangle);
		}
		WPFManualNesting.ShapeLastPosition = new UnitPoint(num + unitPoint.XWhole, num2 + unitPoint.YWhole);
		mCanvas.DoInvalidate();
		return true;
	}

	public bool HandleMouseUpForManualNestingExtended(UnitPoint unitPoint_3)
	{
		if (WPFManualNesting.CurrentShape == null)
		{
			return false;
		}
		bool result = false;
		WPFManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
		WPFManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
		RectangleF boundingBox = WPFManualNesting.CurrentShape.BoundingBox;
		if (!smethod_5(WPFManualNesting.CurrentShape.CAMShapeParam.ClosedShapeOuterLayer, WPFManualNesting.CurrentShape.CAMShapeParam.ClosedShapeOuterLayer, WPFManualNesting.SheetShapes, RectangleLight.New(boundingBox), WPFManualNesting.SheetRectangle))
		{
			MoveExceptOuter(WPFManualNesting.CurrentShape, ManualNestingMovingCamShapeData.Offset);
			WPFManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
			MoveExceptOuter(WPFManualNesting.CurrentShapeShadow, ManualNestingMovingCamShapeData.ShadowOffset);
			WPFManualNesting.CurrentShapeShadow.UpdateMeasurementsAndLocation();
			result = true;
			mCanvas.DataModel.DeleteObject(WPFManualNesting.CurrentShapeShadow);
			IDrawObject drawObject = WPFManualNesting.CurrentShape.Clone();
			drawObject.Id = WPFManualNesting.CurrentShape.Id;
			mCanvas.DataModel.DeleteObject(WPFManualNesting.CurrentShape);
			mCanvas.DataModel.AddObject(mCanvas.DataModel.ActiveLayer, drawObject);
			CAMShapeTool cAMShapeTool = (CAMShapeTool)mCanvas.DataModel.DrawingObjects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.Id == WPFManualNesting.CurrentShape.Id);
			if (cAMShapeTool != null)
			{
				cAMShapeTool.IsSelected = false;
				cAMShapeTool.UpdateMeasurements();
				List<CAMShapeTool> list = WPFManualNesting.SheetShapes.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.Id != WPFManualNesting.CurrentShape.Id).ToList();
				for (int num = 0; num < list.Count; num++)
				{
					CAMShapeTool cAMShapeTool2 = list[num];
					int num2 = 0;
					while (num2 < cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Count)
					{
						CloseShapeTool closeShapeTool = cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects[num2];
						if (!closeShapeTool.IsPointInside(cAMShapeTool.CenterOfGravityPoint))
						{
							num2++;
							continue;
						}
						goto IL_01e8;
					}
					continue;
					IL_01e8:
					cAMShapeTool.ShapeIndex = num;
					cAMShapeTool.HoleIndex = num2;
					break;
				}
				cAMShapeTool.UpdateMeasurementsAndLocation();
			}
			WPFManualNesting.ShapeLastPosition = UnitPoint.Empty;
			method_0();
		}
		mCanvas.DoInvalidate();
		return result;
	}

	private void method_0()
	{
		ManualNestingMovingCamShapeData.method_0();
		smethod_4();
	}

	public void ResetMoveOffsetData()
	{
		ManualNestingMovingCamShapeData.method_1();
		smethod_4();
	}

	public static void MoveExceptOuter(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_3)
	{
		camshapeTool_0.DrawingOffset += unitPoint_3;
		camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.Move(unitPoint_3);
		});
		camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.Move(unitPoint_3);
		});
		camshapeTool_0.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.Move(unitPoint_3);
		});
		camshapeTool_0.CAMShapeParam.CommonCutObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.Move(unitPoint_3);
		});
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
		{
			camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Move(unitPoint_3);
		}
		foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
		{
			if (closedShapeInnerObject.TopBevelCloseShape != null)
			{
				closedShapeInnerObject.TopBevelCloseShape.Move(unitPoint_3);
			}
			if (closedShapeInnerObject.BottomBevelCloseShape != null)
			{
				closedShapeInnerObject.BottomBevelCloseShape.Move(unitPoint_3);
			}
		}
	}

	public bool HandleMouseMoveForMove(UnitPoint unitPoint_3)
	{
		if (list_0.Count == 0)
		{
			return false;
		}
		double double_ = unitPoint_3.X - unitPoint_1.X;
		double double_2 = unitPoint_3.Y - unitPoint_1.Y;
		UnitPoint offSet = new UnitPoint(double_, double_2);
		unitPoint_1 = unitPoint_3;
		for (int i = 0; i < list_2.Count; i++)
		{
			list_2[i].Move(offSet);
		}
		return true;
	}

	public bool HandleMouseMoveForMoveQuick(UnitPoint unitPoint_3)
	{
		if (list_2.Count == 0)
		{
			return false;
		}
		unitPoint_1 = unitPoint_3;
		return true;
	}

	public bool HandleMouseMoveCAMShapeForMoveExtended(double double_0, ref UnitPoint unitPoint_3)
	{
		lock (this)
		{
			if (list_6.Count == 0)
			{
				return false;
			}
			list_6.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				if (camshapeTool_0.OffsettedPart == null)
				{
					camshapeTool_0.OffsettedPart = camshapeTool_0.OffsetPart(double_0);
					if (camshapeTool_0.OffsettedPart == null)
					{
						camshapeTool_0.OffsettedPart = ShapeHelper.OffsetCloseShapeForMovingPartOnly(double_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
					}
					BevelOffset.OffsetBevelCloseShape(camshapeTool_0.OffsettedPart, BevelCuttingType.Bottom, double_0, bool_3: false);
				}
				UnitPoint unitPoint5 = camshapeTool_0.CenterOfGravityPoint - camshapeTool_0.OffsettedPart.CenterOfGravityPoint;
				camshapeTool_0.OffsettedPart.Move(unitPoint5);
				method_30(camshapeTool_0.OffsettedPart, BevelCuttingType.Bottom, unitPoint5);
				camshapeTool_0.UpdateMeasurementsAndLocation();
				camshapeTool_0.OffsettedPart.UpdateMeasurementsAndLocation();
			});
			ShadowCopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				if (camshapeTool_0.OffsettedPart == null)
				{
					camshapeTool_0.OffsettedPart = camshapeTool_0.OffsetPart(double_0);
					if (camshapeTool_0.OffsettedPart == null)
					{
						camshapeTool_0.OffsettedPart = ShapeHelper.OffsetCloseShapeForMovingPartOnly(double_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
					}
					BevelOffset.OffsetBevelCloseShape(camshapeTool_0.OffsettedPart, BevelCuttingType.Bottom, double_0, bool_3: false);
				}
				UnitPoint unitPoint5 = camshapeTool_0.CenterOfGravityPoint - camshapeTool_0.OffsettedPart.CenterOfGravityPoint;
				camshapeTool_0.OffsettedPart.Move(unitPoint5);
				method_30(camshapeTool_0.OffsettedPart, BevelCuttingType.Bottom, unitPoint5);
				camshapeTool_0.UpdateMeasurementsAndLocation();
				camshapeTool_0.OffsettedPart.UpdateMeasurementsAndLocation();
			});
			WPFCamCanvas sheetRectange = (WPFCamCanvas)mCanvas;
			RectangleLight rectangleLight = SetSheetRectange(sheetRectange);
			double xWhole = unitPoint_3.XWhole;
			double yWhole = unitPoint_3.YWhole;
			double left = rectangleLight.Left;
			double right = rectangleLight.Right;
			RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(ShadowCopyOfCAMShapes);
			double double_1;
			if (unitPoint_3.X < left)
			{
				double_1 = left - boundingRectangleLightCachedIncludingBevel.Left;
			}
			else
			{
				double_1 = ((!(xWhole > right)) ? (xWhole - unitPoint_1.X) : (right - boundingRectangleLightCachedIncludingBevel.Right));
			}
			double top = rectangleLight.Top;
			double bottom = rectangleLight.Bottom;
			double double_2;
			if (yWhole < top)
			{
				double_2 = top - boundingRectangleLightCachedIncludingBevel.Top;
			}
			else
			{
				double_2 = ((!(yWhole > bottom)) ? (yWhole - unitPoint_1.Y) : (bottom - boundingRectangleLightCachedIncludingBevel.Bottom));
			}
			UnitPoint unitPoint = new UnitPoint(double_1, double_2);
			if (unitPoint.IsZero)
			{
				return false;
			}
			boundingRectangleLightCachedIncludingBevel.Offset(unitPoint.XWhole, unitPoint.YWhole);
			method_28(ref ShadowCopyOfCAMShapes, unitPoint);
			ManualNestingMovingCamShapeData.ShadowOffset += unitPoint;
			unitPoint_1.XWhole += unitPoint.XWhole;
			unitPoint_1.YWhole += unitPoint.YWhole;
			boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(ShadowCopyOfCAMShapes);
			if (boundingRectangleLightCachedIncludingBevel.Left.RoundToThreePrecision() < rectangleLight.Left.RoundToThreePrecision() || boundingRectangleLightCachedIncludingBevel.Right.RoundToThreePrecision() > rectangleLight.Right.RoundToThreePrecision())
			{
				UnitPoint unitPoint2 = new UnitPoint(0.0 - unitPoint.XWhole, 0.0);
				method_28(ref ShadowCopyOfCAMShapes, unitPoint2);
				ManualNestingMovingCamShapeData.ShadowOffset += unitPoint2;
				unitPoint_1.XWhole += unitPoint2.XWhole;
				unitPoint_1.YWhole += unitPoint2.YWhole;
				unitPoint.XWhole = 0.0;
			}
			if (boundingRectangleLightCachedIncludingBevel.Top.RoundToThreePrecision() < rectangleLight.Top.RoundToThreePrecision() || boundingRectangleLightCachedIncludingBevel.Bottom.RoundToThreePrecision() > rectangleLight.Bottom.RoundToThreePrecision())
			{
				UnitPoint unitPoint3 = new UnitPoint(0.0, 0.0 - unitPoint.YWhole);
				method_28(ref ShadowCopyOfCAMShapes, unitPoint3);
				ManualNestingMovingCamShapeData.ShadowOffset += unitPoint3;
				unitPoint_1.XWhole += unitPoint3.XWhole;
				unitPoint_1.YWhole += unitPoint3.YWhole;
				unitPoint.YWhole = 0.0;
			}
			bool flag = false;
			boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(ShadowCopyOfCAMShapes);
			foreach (CAMShapeTool shadowCopyOfCAMShape in ShadowCopyOfCAMShapes)
			{
				if (smethod_5(shadowCopyOfCAMShape.CAMShapeParam.ClosedShapeOuterLayer, shadowCopyOfCAMShape.OffsettedPart, list_7, boundingRectangleLightCachedIncludingBevel, rectangleLight))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				RectangleLight boundingRectangleLightCachedIncludingBevel2 = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list_6);
				UnitPoint unitPoint4 = new UnitPoint(boundingRectangleLightCachedIncludingBevel.Left - boundingRectangleLightCachedIncludingBevel2.Left, boundingRectangleLightCachedIncludingBevel.Top - boundingRectangleLightCachedIncludingBevel2.Top);
				if (!method_1(ref list_6, unitPoint4, rectangleLight))
				{
					return false;
				}
				ManualNestingMovingCamShapeData.Offset += unitPoint4;
			}
			else
			{
				ManualNestingMovingCamShapeData.Offset += method_3(ref list_6, unitPoint, rectangleLight);
			}
			return true;
		}
	}

	private static void smethod_0(ref List<CAMShapeTool> list_9, UnitPoint unitPoint_3)
	{
		for (int i = 0; i < list_9.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_9[i];
			cAMShapeTool.OffsettedPart.Move(unitPoint_3);
			cAMShapeTool.Move(unitPoint_3);
			cAMShapeTool.OffsettedPart.UpdateShapeLocation();
			cAMShapeTool.UpdateShapeLocation();
		}
	}

	private bool method_1(ref List<CAMShapeTool> list_9, UnitPoint unitPoint_3, RectangleLight rectangleLight_0)
	{
		bool result = true;
		for (int i = 0; i < list_9.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_9[i];
			cAMShapeTool.OffsettedPart.Move(unitPoint_3);
			method_30(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom, unitPoint_3);
			cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Move(unitPoint_3);
			method_30(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom, unitPoint_3);
			cAMShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
			cAMShapeTool.UpdateMeasurementsAndLocation();
			if (smethod_5(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool.OffsettedPart, list_7, RectangleHelper.GetBoundingRectangleLightIncludingBevel(cAMShapeTool), rectangleLight_0))
			{
				UnitPoint unitPoint = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
				for (int j = 0; j <= i; j++)
				{
					CAMShapeTool cAMShapeTool2 = list_9[j];
					cAMShapeTool2.OffsettedPart.Move(unitPoint);
					method_30(cAMShapeTool2.OffsettedPart, BevelCuttingType.Bottom, unitPoint);
					cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Move(unitPoint);
					method_30(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom, unitPoint_3);
					cAMShapeTool2.UpdateMeasurementsAndLocation();
					cAMShapeTool2.OffsettedPart.UpdateMeasurementsAndLocation();
				}
				result = false;
				break;
			}
		}
		return result;
	}

	private bool method_2(ref List<CAMShapeTool> list_9, UnitPoint unitPoint_3, RectangleLight rectangleLight_0)
	{
		bool result = true;
		for (int i = 0; i < list_9.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_9[i];
			cAMShapeTool.OffsettedPart.Move(unitPoint_3);
			method_30(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom, unitPoint_3);
			cAMShapeTool.Move(unitPoint_3);
			cAMShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
			cAMShapeTool.UpdateMeasurementsAndLocation();
			if (smethod_5(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool.OffsettedPart, list_7, RectangleHelper.GetBoundingRectangleLightIncludingBevel(cAMShapeTool), rectangleLight_0))
			{
				UnitPoint unitPoint = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
				for (int j = 0; j <= i; j++)
				{
					CAMShapeTool cAMShapeTool2 = list_9[j];
					cAMShapeTool2.OffsettedPart.Move(unitPoint);
					method_30(cAMShapeTool2.OffsettedPart, BevelCuttingType.Bottom, unitPoint);
					cAMShapeTool2.Move(unitPoint);
					cAMShapeTool2.UpdateMeasurementsAndLocation();
					cAMShapeTool2.OffsettedPart.UpdateMeasurementsAndLocation();
				}
				result = false;
				break;
			}
		}
		return result;
	}

	private UnitPoint method_3(ref List<CAMShapeTool> list_9, UnitPoint unitPoint_3, RectangleLight rectangleLight_0)
	{
		UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
		unitPoint += method_26(ref list_9, unitPoint_3, rectangleLight_0, 0);
		unitPoint += method_26(ref list_9, unitPoint_3, rectangleLight_0, 1);
		return unitPoint + method_26(ref list_9, unitPoint_3, rectangleLight_0, 2);
	}

	private void method_4(ref List<CAMShapeTool> list_9, UnitPoint unitPoint_3, RectangleLight rectangleLight_0, int int_0)
	{
		list_9.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.UpdateShapeLocation();
		});
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_9);
		RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(ShadowCopyOfCAMShapes);
		unitPoint_3 = new UnitPoint(boundingRectangle2.Left - boundingRectangle.Left, boundingRectangle2.Top - boundingRectangle.Top);
		UnitPoint unitPoint = unitPoint_3;
		switch (int_0)
		{
		case 1:
			unitPoint_3 = new UnitPoint(unitPoint_3.XWhole, 0.0);
			break;
		case 2:
			unitPoint_3 = new UnitPoint(0.0, unitPoint_3.YWhole);
			break;
		}
		bool flag = false;
		while (!flag)
		{
			flag = true;
			for (int num = 0; num < list_9.Count; num++)
			{
				CAMShapeTool cAMShapeTool = list_9[num];
				cAMShapeTool.OffsettedPart.Move(cAMShapeTool.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(cAMShapeTool.OffsettedPart.BoundingBox));
				cAMShapeTool.OffsettedPart.Move(unitPoint_3);
				cAMShapeTool.Move(unitPoint_3);
				if (smethod_1(cAMShapeTool.OffsettedPart, list_7, RectangleHelper.GetBoundingRectangleLight(cAMShapeTool), rectangleLight_0))
				{
					UnitPoint offSet = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
					for (int num2 = 0; num2 <= num; num2++)
					{
						CAMShapeTool cAMShapeTool2 = list_9[num2];
						cAMShapeTool2.OffsettedPart.Move(offSet);
						cAMShapeTool2.Move(offSet);
					}
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				unitPoint_3 = new UnitPoint(unitPoint_3.XWhole / 2.0, unitPoint_3.YWhole / 2.0);
			}
			if (Math.Abs(unitPoint_3.X) < 0.001)
			{
				unitPoint_3.X = 0.0;
			}
			if (Math.Abs(unitPoint_3.Y) < 0.001)
			{
				unitPoint_3.Y = 0.0;
			}
			if (unitPoint_3.IsZero || Math.Abs(unitPoint_3.X) > Math.Abs(unitPoint.X) || Math.Abs(unitPoint_3.Y) > Math.Abs(unitPoint.Y))
			{
				break;
			}
		}
		double num3 = ((Math.Abs(unitPoint_3.X.RoundToThreePrecision()) < 0.001) ? 0.0 : unitPoint_3.X);
		double num4 = ((Math.Abs(unitPoint_3.Y.RoundToThreePrecision()) < 0.001) ? 0.0 : unitPoint_3.Y);
		while (flag && (num3 != 0.0 || num4 != 0.0))
		{
			unitPoint_3 += new UnitPoint(num3, num4);
			if (Math.Abs(unitPoint_3.X) >= Math.Abs(unitPoint.X))
			{
				unitPoint_3.X = 0.0;
			}
			if (Math.Abs(unitPoint_3.Y) >= Math.Abs(unitPoint.Y))
			{
				unitPoint_3.Y = 0.0;
			}
			if ((unitPoint_3.X == 0.0 && num4 == 0.0) || (unitPoint_3.Y == 0.0 && num3 == 0.0))
			{
				break;
			}
			for (int num5 = 0; num5 < list_9.Count; num5++)
			{
				CAMShapeTool cAMShapeTool3 = list_9[num5];
				cAMShapeTool3.Move(unitPoint_3);
				cAMShapeTool3.OffsettedPart.Move(unitPoint_3);
				if (smethod_1(cAMShapeTool3.OffsettedPart, list_7, RectangleHelper.GetBoundingRectangleLight(cAMShapeTool3), rectangleLight_0))
				{
					UnitPoint offSet2 = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
					for (int num6 = 0; num6 <= num5; num6++)
					{
						CAMShapeTool cAMShapeTool4 = list_9[num6];
						cAMShapeTool4.OffsettedPart.Move(offSet2);
						cAMShapeTool4.Move(offSet2);
					}
					flag = false;
					break;
				}
			}
			if (Math.Abs(unitPoint_3.X) < 0.001 && Math.Abs(unitPoint_3.Y) < 0.001)
			{
				break;
			}
		}
		list_9.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.UpdateMeasurements();
		});
	}

	private void method_5(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_9, UnitPoint unitPoint_3, RectangleLight rectangleLight_0)
	{
		method_24(camshapeTool_0, list_9, unitPoint_3, rectangleLight_0, 0);
		method_24(camshapeTool_0, list_9, unitPoint_3, rectangleLight_0, 1);
		method_24(camshapeTool_0, list_9, unitPoint_3, rectangleLight_0, 2);
	}

	private void method_6(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_9, UnitPoint unitPoint_3, RectangleLight rectangleLight_0, int int_0)
	{
		unitPoint_3 = WPFManualNesting.CurrentShapeShadow.BoundingBoxCenter - camshapeTool_0.BoundingBoxCenter;
		switch (int_0)
		{
		case 1:
			unitPoint_3 = new UnitPoint(unitPoint_3.XWhole, 0.0);
			break;
		case 2:
			unitPoint_3 = new UnitPoint(0.0, unitPoint_3.YWhole);
			break;
		}
		bool flag = false;
		UnitPoint unitPoint = unitPoint_3;
		while (!flag)
		{
			flag = true;
			CloseShapeTool offsettedPart = camshapeTool_0.OffsettedPart;
			offsettedPart.Move(camshapeTool_0.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(offsettedPart.BoundingBox));
			camshapeTool_0.Move(unitPoint_3);
			offsettedPart.Move(unitPoint_3);
			if (smethod_1(offsettedPart, list_9, RectangleHelper.GetBoundingRectangleLight(camshapeTool_0), rectangleLight_0))
			{
				UnitPoint offSet = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
				camshapeTool_0.Move(offSet);
				offsettedPart.Move(offSet);
				flag = false;
			}
			if (!flag)
			{
				unitPoint_3 = new UnitPoint(unitPoint_3.XWhole / 2.0, unitPoint_3.YWhole / 2.0);
			}
			if (Math.Abs(unitPoint_3.X) < 0.001)
			{
				unitPoint_3.X = 0.0;
			}
			if (Math.Abs(unitPoint_3.Y) < 0.001)
			{
				unitPoint_3.Y = 0.0;
			}
			if (unitPoint_3.IsZero || Math.Abs(unitPoint_3.X) > Math.Abs(unitPoint.X) || Math.Abs(unitPoint_3.Y) > Math.Abs(unitPoint.Y))
			{
				break;
			}
		}
		double num = ((unitPoint_3.X < 0.001) ? 0.0 : unitPoint_3.X);
		double num2 = ((unitPoint_3.Y < 0.001) ? 0.0 : unitPoint_3.Y);
		while (flag)
		{
			unitPoint_3 += new UnitPoint(num, num2);
			if (Math.Abs(unitPoint_3.X) >= Math.Abs(unitPoint.X))
			{
				unitPoint_3.X = 0.0;
			}
			if (Math.Abs(unitPoint_3.Y) >= Math.Abs(unitPoint.Y))
			{
				unitPoint_3.Y = 0.0;
			}
			if ((unitPoint_3.X == 0.0 && num2 == 0.0) || (unitPoint_3.Y == 0.0 && num == 0.0))
			{
				break;
			}
			CloseShapeTool offsettedPart2 = camshapeTool_0.OffsettedPart;
			camshapeTool_0.Move(unitPoint_3);
			offsettedPart2.Move(unitPoint_3);
			if (smethod_1(offsettedPart2, list_9, RectangleHelper.GetBoundingRectangleLight(camshapeTool_0), rectangleLight_0))
			{
				UnitPoint offSet2 = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
				camshapeTool_0.Move(offSet2);
				offsettedPart2.Move(offSet2);
				flag = false;
			}
			if (Math.Abs(unitPoint_3.X) < 0.001 && Math.Abs(unitPoint_3.Y) < 0.001)
			{
				break;
			}
		}
		camshapeTool_0.UpdateMeasurements();
	}

	public void HandleCancelMove()
	{
		method_7();
	}

	private void method_7()
	{
		switch (mCanvas.Type)
		{
		case CommonEnums.CanvasType.CAD:
			foreach (IDrawObject item in list_0)
			{
				mCanvas.DataModel.AddObjectToSelectedList(item);
			}
			list_0.Clear();
			list_0 = new List<IDrawObject>();
			mCanvas.DataModel.ClearTemporaryLayer();
			list_2.Clear();
			list_2 = new List<IDrawObject>();
			break;
		case CommonEnums.CanvasType.CAM:
			foreach (CAMShapeTool item2 in list_4)
			{
				mCanvas.DataModel.AddObjectToSelectedList(item2);
			}
			list_4.Clear();
			list_4 = new List<CAMShapeTool>();
			foreach (CAMShapeTool item3 in list_6)
			{
				mCanvas.DataModel.DeleteObject(item3);
			}
			list_6.Clear();
			list_6 = new List<CAMShapeTool>();
			foreach (CAMShapeTool shadowCopyOfCAMShape in ShadowCopyOfCAMShapes)
			{
				mCanvas.DataModel.DeleteObject(shadowCopyOfCAMShape);
			}
			ShadowCopyOfCAMShapes.Clear();
			ShadowCopyOfCAMShapes = new List<CAMShapeTool>();
			method_0();
			break;
		}
		list_1 = new List<DimensionToolV7>();
		list_3 = new List<DimensionToolV7>();
		if (WPFManualNesting.CurrentShape != null)
		{
			MoveExceptOuter(WPFManualNesting.CurrentShape, ManualNestingMovingCamShapeData.Offset);
			WPFManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
		}
		mCanvas.DataModel.DeleteObject(WPFManualNesting.CurrentShape);
		mCanvas.DataModel.DeleteObject(WPFManualNesting.CurrentShapeShadow);
		WPFManualNesting.ClearAll();
		list_7.Clear();
		list_7 = new List<CAMShapeTool>();
		DimensionUpdateHelper.ClearOriginalCloneObjectMapping();
	}

	public void HandleMouseDownForMove(UnitPoint unitPoint_3, CommonEnums.eCommandType eCommandType_0)
	{
		if (eCommandType_0 == CommonEnums.eCommandType.Copy)
		{
			if (list_2.Count == 0)
			{
				method_13(unitPoint_3);
			}
			else
			{
				method_16(unitPoint_3);
			}
		}
		else if (list_0.Count == 0)
		{
			method_9(unitPoint_3);
		}
		else
		{
			method_12(unitPoint_3);
		}
	}

	private void method_8(UnitPoint unitPoint_3)
	{
		List<IDrawObject> list = mCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension).ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			IDrawObject drawObject2 = drawObject.Clone();
			List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(mCanvas, drawObject);
			if (!list2.IsNullOrEmpty())
			{
				for (int j = 0; j < list2.Count; j++)
				{
					DimensionToolV7 dimensionToolV = list2[j];
					int num = list_1.IndexOf(dimensionToolV);
					if (num < 0)
					{
						DimensionToolV7 dimensionToolV2 = dimensionToolV.Clone() as DimensionToolV7;
						dimensionToolV2.UpdateOwnerObject(drawObject, drawObject2);
						list_1.Add(dimensionToolV);
						list_3.Add(dimensionToolV2);
					}
					else
					{
						list_3.ElementAtOrDefault(num)?.UpdateOwnerObject(drawObject, drawObject2);
					}
				}
			}
			list_0.Add(drawObject);
			list_2.Add(drawObject2);
			mCanvas.DataModel.AddObject(mCanvas.DataModel.BackgroundLayer, drawObject2);
		}
		mCanvas.DataModel.RemoveSelectedObjects();
		unitPoint_0 = unitPoint_3;
		unitPoint_1 = unitPoint_3;
	}

	private void method_9(UnitPoint unitPoint_3)
	{
		List<IDrawObject> list = mCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension).ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		list_0 = list;
		list_2 = list.ToList();
		List<DimensionToolV7> allDimensionShapes = mCanvas.GetAllDimensionShapes();
		if (!allDimensionShapes.IsNullOrEmpty())
		{
			Dictionary<DimensionToolV7, object> dictionary = new Dictionary<DimensionToolV7, object>();
			foreach (IDrawObject item in list_0)
			{
				List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(item, allDimensionShapes);
				if (list2.IsNullOrEmpty())
				{
					continue;
				}
				foreach (DimensionToolV7 item2 in list2)
				{
					if (!dictionary.ContainsKey(item2))
					{
						dictionary.Add(item2, null);
					}
				}
			}
			if (!dictionary.IsNullOrEmpty())
			{
				list_1.AddRange(dictionary.Keys);
				dictionary.Clear();
				dictionary = new Dictionary<DimensionToolV7, object>();
			}
		}
		(mCanvas.DataModel.TemporaryLayer.LayerGeometry as TemporaryLayerGeometry).ImportObjects(list_2);
		unitPoint_0 = unitPoint_3;
		unitPoint_1 = unitPoint_3;
	}

	private void method_10(UnitPoint unitPoint_3)
	{
		List<IDrawObject> list = mCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension).ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			IDrawObject item = drawObject.Clone();
			list_0.Add(drawObject);
			list_2.Add(item);
		}
		list.Clear();
		list = new List<IDrawObject>();
		List<DimensionToolV7> allDimensionShapes = mCanvas.GetAllDimensionShapes();
		if (!allDimensionShapes.IsNullOrEmpty())
		{
			Dictionary<DimensionToolV7, object> dictionary = new Dictionary<DimensionToolV7, object>();
			foreach (IDrawObject item2 in list_0)
			{
				List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(item2, allDimensionShapes);
				if (list2.IsNullOrEmpty())
				{
					continue;
				}
				foreach (DimensionToolV7 item3 in list2)
				{
					if (!dictionary.ContainsKey(item3))
					{
						dictionary.Add(item3, null);
					}
				}
			}
			if (!dictionary.IsNullOrEmpty())
			{
				list_1.AddRange(dictionary.Keys);
				dictionary.Clear();
				dictionary = new Dictionary<DimensionToolV7, object>();
			}
		}
		list_2.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.IsSelected = false;
		});
		mCanvas.DataModel.AddObjects(mCanvas.DataModel.TemporaryLayer, list_2);
		unitPoint_0 = unitPoint_3;
		unitPoint_1 = unitPoint_3;
	}

	private void method_11(UnitPoint unitPoint_3)
	{
		double double_ = unitPoint_3.X - unitPoint_0.X;
		double double_2 = unitPoint_3.Y - unitPoint_0.Y;
		UnitPoint offSet = new UnitPoint(double_, double_2);
		double degree = 0.0;
		UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleLight(list_2));
		MoveCommand moveCommand = null;
		if (mCanvas.CurrentCommand is MoveCommand)
		{
			moveCommand = mCanvas.CurrentCommand as MoveCommand;
			degree = moveCommand.RotationAngle;
			referencePoint += moveCommand.OffsetToMaintainReferencePointLocation;
		}
		mCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			if (drawObject.ObjectType == CommonEnums.eShape.Image)
			{
				int num = mCanvas.DataModel.ImageLayer.Objects.ToList().IndexOf(drawObject);
				if (num > -1)
				{
					IDrawObject drawObject2 = list_2[i];
					mCanvas.DataModel.RemoveAt(mCanvas.DataModel.ImageLayer, num);
					drawObject2.IsRotateObject = false;
					mCanvas.DataModel.DeleteObject(drawObject2);
					mCanvas.DataModel.Insert(mCanvas.DataModel.ImageLayer, num, drawObject2);
					mCanvas.DataModel.AddObjectToSelectedList(drawObject2);
					list_0.RemoveAt(i);
					list_2.RemoveAt(i);
					i--;
					continue;
				}
			}
			foreach (ICanvasLayer canvasLayer in mCanvas.DataModel.CanvasLayers)
			{
				int num2 = canvasLayer.Objects.ToList().IndexOf(drawObject);
				if (num2 == -1)
				{
					continue;
				}
				IDrawObject drawObject3 = list_2[i];
				List<DimensionToolV7> list = DimensionHelper.FindAssociatedDimensions(drawObject3, list_3);
				List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(drawObject, list_1);
				if (!list.IsNullOrEmpty())
				{
					for (int j = 0; j < list.Count; j++)
					{
						DimensionToolV7 dimensionToolV = list[j];
						dimensionToolV.MoveDimension(offSet);
						if (drawObject3.IsRotateObject)
						{
							dimensionToolV.RotateDimension(degree, referencePoint);
						}
					}
				}
				mCanvas.DataModel.RemoveAt(canvasLayer, num2);
				if (!list2.IsNullOrEmpty())
				{
					list2.ForEach((DimensionToolV7 dimensionToolV7_0) =>
					{
						mCanvas.DataModel.DeleteObject(mCanvas.DataModel.DimensionLayer, dimensionToolV7_0);
					});
				}
				drawObject3.IsRotateObject = false;
				mCanvas.DataModel.DeleteObject(drawObject3);
				mCanvas.DataModel.Insert(canvasLayer, num2, drawObject3);
				mCanvas.DataModel.AddObjectToSelectedList(drawObject3);
				if (!list.IsNullOrEmpty())
				{
					mCanvas.DataModel.AddObjects(mCanvas.DataModel.DimensionLayer, list.Cast<IDrawObject>().ToList());
					list.ForEach((DimensionToolV7 dimensionToolV7_0) =>
					{
						list_3.Remove(dimensionToolV7_0);
					});
				}
			}
		}
		mCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		list_0.Clear();
		list_1.Clear();
		list_2.Clear();
		list_3.Clear();
		if (moveCommand != null)
		{
			moveCommand.RotationAngle = 0.0;
			moveCommand.RotationReferencePoint = UnitPoint.Empty;
			moveCommand.MousePointAtTypeOfRotation = UnitPoint.Empty;
		}
	}

	private void method_12(UnitPoint unitPoint_3)
	{
		double double_ = unitPoint_3.X - unitPoint_0.X;
		double double_2 = unitPoint_3.Y - unitPoint_0.Y;
		UnitPoint offSet = new UnitPoint(double_, double_2);
		mCanvas.DataModel.ClearTemporaryLayer();
		foreach (IDrawObject item in list_0)
		{
			item.Move(offSet);
			item.UpdateInRTree();
			mCanvas.DataModel.AddObjectToSelectedList(item);
		}
		foreach (DimensionToolV7 item2 in list_1)
		{
			item2.MoveDimension(offSet);
			item2.UpdateInRTree();
		}
		mCanvas.DataModel.UpdateRTree();
		mCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		mCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMove(offSet, list_0));
		if (!list_1.IsNullOrEmpty())
		{
			mCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveDimensionV7(offSet, list_1));
		}
		mCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		list_0 = new List<IDrawObject>();
		list_1 = new List<DimensionToolV7>();
		list_2 = new List<IDrawObject>();
	}

	private void method_13(UnitPoint unitPoint_3)
	{
		List<IDrawObject> list = mCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension).ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		list_2 = list;
		List<DimensionToolV7> allDimensionShapes = mCanvas.GetAllDimensionShapes();
		if (!allDimensionShapes.IsNullOrEmpty())
		{
			Dictionary<DimensionToolV7, object> dictionary = new Dictionary<DimensionToolV7, object>();
			foreach (IDrawObject item in list)
			{
				List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(item, allDimensionShapes);
				if (list2.IsNullOrEmpty())
				{
					continue;
				}
				foreach (DimensionToolV7 item2 in list2)
				{
					if (!dictionary.ContainsKey(item2))
					{
						dictionary.Add(item2, null);
					}
				}
			}
			if (!dictionary.IsNullOrEmpty())
			{
				list_3.AddRange(dictionary.Keys);
				dictionary.Clear();
				dictionary = new Dictionary<DimensionToolV7, object>();
			}
		}
		list_2.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.IsSelected = false;
		});
		(mCanvas.DataModel.TemporaryLayer.LayerGeometry as TemporaryLayerGeometry).ImportObjects(list_2);
		unitPoint_0 = unitPoint_3;
		unitPoint_1 = unitPoint_3;
	}

	private void method_14(UnitPoint unitPoint_3)
	{
		List<IDrawObject> list = mCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension).ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			IDrawObject item = drawObject.Clone();
			list_2.Add(item);
		}
		List<DimensionToolV7> allDimensionShapes = mCanvas.GetAllDimensionShapes();
		if (!allDimensionShapes.IsNullOrEmpty())
		{
			Dictionary<DimensionToolV7, DimensionToolV7> dictionary = new Dictionary<DimensionToolV7, DimensionToolV7>();
			for (int j = 0; j < list.Count; j++)
			{
				IDrawObject idrawObject_ = list[j];
				List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(idrawObject_, allDimensionShapes);
				if (list2.IsNullOrEmpty())
				{
					continue;
				}
				IDrawObject idrawObject_2 = list_2[j];
				foreach (DimensionToolV7 item2 in list2)
				{
					DimensionToolV7 value = null;
					if (dictionary.TryGetValue(item2, out value))
					{
						value.UpdateOwnerObject(idrawObject_, idrawObject_2);
						continue;
					}
					value = item2.Clone() as DimensionToolV7;
					value.UpdateOwnerObject(idrawObject_, idrawObject_2);
					dictionary.Add(item2, value);
				}
			}
			if (!dictionary.IsNullOrEmpty())
			{
				list_3.AddRange(dictionary.Values);
			}
		}
		list.Clear();
		list = new List<IDrawObject>();
		list_2.ForEach((IDrawObject drawObject2) =>
		{
			drawObject2.IsSelected = false;
		});
		mCanvas.DataModel.AddObjects(mCanvas.DataModel.TemporaryLayer, list_2);
		unitPoint_0 = unitPoint_3;
		unitPoint_1 = unitPoint_3;
	}

	private void method_15(UnitPoint unitPoint_3)
	{
		double double_ = unitPoint_3.X - unitPoint_0.X;
		double double_2 = unitPoint_3.Y - unitPoint_0.Y;
		UnitPoint offSet = new UnitPoint(double_, double_2);
		double degree = 0.0;
		UnitPoint referencePoint = UnitPoint.Empty;
		MoveCommand moveCommand = null;
		if (mCanvas.CurrentCommand is MoveCommand)
		{
			moveCommand = mCanvas.CurrentCommand as MoveCommand;
			degree = moveCommand.RotationAngle;
			referencePoint = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(list_2));
		}
		List<DimensionToolV7> list = new List<DimensionToolV7>();
		mCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		mCanvas.DataModel.RemoveSelectedObjects();
		for (int i = 0; i < list_2.Count; i++)
		{
			IDrawObject drawObject = list_2[i];
			IDrawObject drawObject2 = drawObject.Clone();
			if (drawObject.ObjectType == CommonEnums.eShape.Image)
			{
				drawObject2.IsSelected = false;
				mCanvas.DataModel.AddObject(mCanvas.DataModel.ImageLayer, drawObject2);
				continue;
			}
			List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(drawObject, list_3);
			if (!list2.IsNullOrEmpty())
			{
				for (int j = 0; j < list2.Count; j++)
				{
					DimensionToolV7 dimensionToolV = list2[j];
					List<DimensionToolV7> list3 = DimensionHelper.FindAssociatedDimensions(drawObject, list);
					if (list3.IsNullOrEmpty())
					{
						dimensionToolV.MoveDimension(offSet);
						if (drawObject.IsRotateObject)
						{
							dimensionToolV.RotateDimension(degree, referencePoint);
						}
						DimensionToolV7 dimensionToolV2 = dimensionToolV.Clone() as DimensionToolV7;
						dimensionToolV2.UpdateOwnerObject(drawObject, drawObject2);
						list.Add(dimensionToolV2);
					}
					else
					{
						for (int k = 0; k < list3.Count; k++)
						{
							list3[k].UpdateOwnerObject(drawObject, drawObject2);
						}
					}
					drawObject.IsRotateObject = false;
					drawObject2.IsRotateObject = false;
				}
			}
			drawObject2.IsSelected = false;
			mCanvas.DataModel.AddObject(mCanvas.DataModel.ActiveLayer, drawObject2);
		}
		if (!list.IsNullOrEmpty())
		{
			mCanvas.DataModel.AddObjects(mCanvas.DataModel.DimensionLayer, list.Cast<IDrawObject>().ToList());
		}
		mCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		list.Clear();
		if (moveCommand != null)
		{
			moveCommand.RotationAngle = 0.0;
			moveCommand.RotationReferencePoint = UnitPoint.Empty;
			moveCommand.MousePointAtTypeOfRotation = UnitPoint.Empty;
		}
		unitPoint_0 = unitPoint_3;
	}

	private void method_16(UnitPoint unitPoint_3)
	{
		double double_ = unitPoint_3.X - unitPoint_0.X;
		double double_2 = unitPoint_3.Y - unitPoint_0.Y;
		UnitPoint offSet = new UnitPoint(double_, double_2);
		Dictionary<IDrawObject, IDrawObject> dictionary = new Dictionary<IDrawObject, IDrawObject>();
		Dictionary<IDrawObject, IDrawObject> dictionary2 = new Dictionary<IDrawObject, IDrawObject>();
		Dictionary<DimensionToolV7, DimensionToolV7> dictionary3 = new Dictionary<DimensionToolV7, DimensionToolV7>();
		for (int i = 0; i < list_2.Count; i++)
		{
			IDrawObject drawObject = list_2[i];
			IDrawObject drawObject2 = drawObject.Clone();
			drawObject2.Move(offSet);
			drawObject2.IsSelected = false;
			if (drawObject.ObjectType == CommonEnums.eShape.Image)
			{
				dictionary2.Add(drawObject, drawObject2);
			}
			else
			{
				dictionary.Add(drawObject, drawObject2);
			}
		}
		if (!list_3.IsNullOrEmpty())
		{
			foreach (KeyValuePair<IDrawObject, IDrawObject> item in dictionary2)
			{
				List<DimensionToolV7> list = DimensionHelper.FindAssociatedDimensions(item.Key, list_3);
				if (list.IsNullOrEmpty())
				{
					continue;
				}
				IDrawObject value = item.Value;
				foreach (DimensionToolV7 item2 in list)
				{
					DimensionToolV7 value2 = null;
					if (dictionary3.TryGetValue(item2, out value2))
					{
						value2.UpdateOwnerObject(item.Key, value);
						continue;
					}
					value2 = item2.Clone() as DimensionToolV7;
					value2.MoveDimension(offSet);
					value2.UpdateOwnerObject(item.Key, value);
					dictionary3.Add(item2, value2);
				}
			}
			foreach (KeyValuePair<IDrawObject, IDrawObject> item3 in dictionary)
			{
				List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(item3.Key, list_3);
				if (list2.IsNullOrEmpty())
				{
					continue;
				}
				IDrawObject value3 = item3.Value;
				foreach (DimensionToolV7 item4 in list2)
				{
					DimensionToolV7 value4 = null;
					if (dictionary3.TryGetValue(item4, out value4))
					{
						value4.UpdateOwnerObject(item3.Key, value3);
						continue;
					}
					value4 = item4.Clone() as DimensionToolV7;
					value4.MoveDimension(offSet);
					value4.UpdateOwnerObjects(item3.Key, value3);
					dictionary3.Add(item4, value4);
				}
			}
		}
		mCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		if (!dictionary2.IsNullOrEmpty())
		{
			mCanvas.DataModel.AddObjects(mCanvas.DataModel.ImageLayer, dictionary2.Values.ToList());
		}
		if (!dictionary.IsNullOrEmpty())
		{
			mCanvas.DataModel.AddObjects(mCanvas.DataModel.ActiveLayer, dictionary.Values.ToList());
		}
		if (!dictionary3.IsNullOrEmpty())
		{
			mCanvas.DataModel.AddObjects(mCanvas.DataModel.DimensionLayer, dictionary3.Values.Cast<IDrawObject>().ToList());
		}
		mCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		dictionary = new Dictionary<IDrawObject, IDrawObject>();
		dictionary2 = new Dictionary<IDrawObject, IDrawObject>();
		dictionary3 = new Dictionary<DimensionToolV7, DimensionToolV7>();
	}

	private void method_17(UnitPoint unitPoint_3)
	{
		double double_ = unitPoint_3.X - unitPoint_0.X;
		double double_2 = unitPoint_3.Y - unitPoint_0.Y;
		UnitPoint offSet = new UnitPoint(double_, double_2);
		Dictionary<IDrawObject, IDrawObject> dictionary = new Dictionary<IDrawObject, IDrawObject>();
		Dictionary<IDrawObject, IDrawObject> dictionary2 = new Dictionary<IDrawObject, IDrawObject>();
		Dictionary<DimensionToolV7, DimensionToolV7> dictionary3 = new Dictionary<DimensionToolV7, DimensionToolV7>();
		for (int i = 0; i < list_2.Count; i++)
		{
			IDrawObject drawObject = list_2[i];
			IDrawObject drawObject2 = drawObject.Clone();
			drawObject2.Move(offSet);
			drawObject2.IsSelected = false;
			if (drawObject.ObjectType == CommonEnums.eShape.Image)
			{
				dictionary2.Add(drawObject, drawObject2);
			}
			else
			{
				dictionary.Add(drawObject, drawObject2);
			}
		}
		if (!list_3.IsNullOrEmpty())
		{
			foreach (KeyValuePair<IDrawObject, IDrawObject> item in dictionary2)
			{
				List<DimensionToolV7> list = DimensionHelper.FindAssociatedDimensions(item.Key, list_3);
				if (list.IsNullOrEmpty())
				{
					continue;
				}
				IDrawObject value = item.Value;
				foreach (DimensionToolV7 item2 in list)
				{
					DimensionToolV7 value2 = null;
					if (dictionary3.TryGetValue(item2, out value2))
					{
						value2.UpdateOwnerObject(item.Key, value);
						continue;
					}
					item2.MoveDimension(offSet);
					value2 = item2.Clone() as DimensionToolV7;
					value2.UpdateOwnerObject(item.Key, value);
					dictionary3.Add(item2, value2);
				}
			}
			foreach (KeyValuePair<IDrawObject, IDrawObject> item3 in dictionary)
			{
				List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(item3.Key, list_3);
				if (list2.IsNullOrEmpty())
				{
					continue;
				}
				IDrawObject value3 = item3.Value;
				foreach (DimensionToolV7 item4 in list2)
				{
					DimensionToolV7 value4 = null;
					if (dictionary3.TryGetValue(item4, out value4))
					{
						value4.UpdateOwnerObject(item3.Key, value3);
						continue;
					}
					item4.MoveDimension(offSet);
					value4 = item4.Clone() as DimensionToolV7;
					value4.UpdateOwnerObject(item3.Key, value3);
					dictionary3.Add(item4, value4);
				}
			}
		}
		mCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		if (!dictionary2.IsNullOrEmpty())
		{
			mCanvas.DataModel.AddObjects(mCanvas.DataModel.ImageLayer, dictionary2.Values.ToList());
		}
		if (!dictionary.IsNullOrEmpty())
		{
			mCanvas.DataModel.AddObjects(mCanvas.DataModel.ActiveLayer, dictionary.Values.ToList());
		}
		if (!dictionary3.IsNullOrEmpty())
		{
			mCanvas.DataModel.AddObjects(mCanvas.DataModel.DimensionLayer, dictionary3.Values.Cast<IDrawObject>().ToList());
		}
		mCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		dictionary = new Dictionary<IDrawObject, IDrawObject>();
		dictionary2 = new Dictionary<IDrawObject, IDrawObject>();
		dictionary3 = new Dictionary<DimensionToolV7, DimensionToolV7>();
	}

	public bool HandleMouseDownForMoveCAMShapesExtended(List<IDrawObject> list_9, ref UnitPoint unitPoint_3, CommonEnums.eCommandType eCommandType_0, WPFCamCanvas wpfcamCanvas_0, IPartInfo ipartInfo_1 = null)
	{
		bool result = false;
		if (ipartInfo_1 != null)
		{
			ipartInfo_0 = ipartInfo_1;
		}
		if (list_4.Count == 0)
		{
			method_18(eCommandType_0, unitPoint_3, list_9);
		}
		else if (!method_19())
		{
			list_6.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				MoveExceptOuter(camshapeTool_0, ManualNestingMovingCamShapeData.Offset);
				camshapeTool_0.UpdateMeasurementsAndLocation();
			});
			ShadowCopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				MoveExceptOuter(camshapeTool_0, ManualNestingMovingCamShapeData.ShadowOffset);
				camshapeTool_0.UpdateMeasurementsAndLocation();
			});
			result = true;
			if (eCommandType_0 == CommonEnums.eCommandType.Copy || eCommandType_0 == CommonEnums.eCommandType.GroupObjects || eCommandType_0 == CommonEnums.eCommandType.ConnectObjects)
			{
				method_21(eCommandType_0, unitPoint_3);
			}
			if (eCommandType_0 == CommonEnums.eCommandType.Move)
			{
				method_20(unitPoint_3);
			}
			if (eCommandType_0 != CommonEnums.eCommandType.Copy)
			{
				list_4.Clear();
				list_1 = new List<DimensionToolV7>();
				list_3 = new List<DimensionToolV7>();
				foreach (CAMShapeTool item in list_6)
				{
					mCanvas.DataModel.DeleteObject(item);
				}
				foreach (CAMShapeTool shadowCopyOfCAMShape in ShadowCopyOfCAMShapes)
				{
					mCanvas.DataModel.DeleteObject(shadowCopyOfCAMShape);
				}
				list_7.Clear();
			}
			IEnumerable<CAMShapeTool> ienumerable_0 = mCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>();
			IEnumerable<CAMShapeTool> enumerable = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => ienumerable_0.Count((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID == camshapeTool_0.UniqueID) > 1).Distinct(new CAMShapeIDComparer());
			foreach (CAMShapeTool item2 in enumerable)
			{
				mCanvas.DataModel.DeleteObject(item2);
			}
			method_0();
		}
		return result;
	}

	public bool HandleMouseDownForMoveCAMShapesAcrossSheetsExtended(ref UnitPoint unitPoint_3, CommonEnums.eCommandType eCommandType_0, CrossSheetCommands crossSheetCommands_0, WPFCamCanvas wpfcamCanvas_0)
	{
		UnitPoint unitPoint = unitPoint_3;
		bool result = false;
		if (list_4.Count == 0)
		{
			foreach (CAMShapeTool shape in crossSheetCommands_0.Shapes)
			{
				list_4.Add(shape);
				CAMShapeTool cAMShapeTool = (CAMShapeTool)shape.Clone();
				list_6.Add(cAMShapeTool);
				mCanvas.DataModel.AddObject(cAMShapeTool);
			}
			foreach (IDrawObject drawingObject in mCanvas.DataModel.DrawingObjects)
			{
				if (drawingObject is CAMShapeTool && !drawingObject.IsSelected)
				{
					list_7.Add((CAMShapeTool)drawingObject.Clone());
				}
				if (mCanvas.CommandType == CommonEnums.eCommandType.Copy)
				{
					list_7.AddRange(list_4);
				}
			}
			unitPoint_0 = unitPoint;
			unitPoint_1 = unitPoint;
			unitPoint_2 = unitPoint;
		}
		else
		{
			double double_ = unitPoint.X - unitPoint_0.X;
			double double_2 = unitPoint.Y - unitPoint_0.Y;
			UnitPoint offset = new UnitPoint(double_, double_2);
			bool flag = false;
			if (list_7.Count > 0)
			{
				RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_6);
				RectangleLight rectangleLight_ = SetSheetRectange(wpfcamCanvas_0);
				foreach (CAMShapeTool item in list_6)
				{
					if (item.OffsettedPart == null)
					{
						Configuration configuration = Configuration.GetConfiguration();
						double double_3 = configuration.DistanceBetweenShapes + configuration.CuttingOffset / 2.0;
						item.OffsettedPart = item.OffsetPart(double_3);
					}
					item.OffsettedPart.UpdateShapeLocation();
					if (flag = smethod_1(item.OffsettedPart, list_7, boundingRectangleLight, rectangleLight_))
					{
						break;
					}
				}
			}
			if (!flag)
			{
				result = true;
				if (eCommandType_0 == CommonEnums.eCommandType.Copy)
				{
					mCanvas.DataModel.CopyObjects(offset, list_4.ConvertAll((Converter<CAMShapeTool, IDrawObject>)((CAMShapeTool camshapeTool_0) => camshapeTool_0)));
				}
				if (eCommandType_0 == CommonEnums.eCommandType.Move)
				{
					foreach (CAMShapeTool item2 in list_6)
					{
						item2.IsSelected = false;
						mCanvas.DataModel.AddObject(item2);
						item2.UpdateShapeLocation();
					}
				}
				list_4.Clear();
				list_6.Clear();
				list_7.Clear();
				IEnumerable<CAMShapeTool> ienumerable_0 = mCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>();
				IEnumerable<CAMShapeTool> enumerable = ienumerable_0.Where((CAMShapeTool camshapeTool_0) => ienumerable_0.Count((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.UniqueID == camshapeTool_0.UniqueID) > 1).Distinct(new CAMShapeIDComparer());
				foreach (CAMShapeTool item3 in enumerable)
				{
					mCanvas.DataModel.DeleteObject(item3);
				}
				if (crossSheetCommands_0 != null)
				{
					crossSheetCommands_0.OperationStatus = CrossSheetCommands.Status.Completed;
				}
				mCanvas.SetCommand(CommonEnums.eCommandType.Select);
			}
		}
		mCanvas.DoInvalidate();
		return result;
	}

	private void method_18(CommonEnums.eCommandType eCommandType_0, UnitPoint unitPoint_3, List<IDrawObject> list_9)
	{
		list_6.ForEach(mCanvas.DataModel.DeleteObject);
		ShadowCopyOfCAMShapes.ForEach(mCanvas.DataModel.DeleteObject);
		list_7.Clear();
		list_6.Clear();
		ShadowCopyOfCAMShapes.Clear();
		ManualNestingMovingCamShapeData.method_1();
		for (int i = 0; i < list_9.Count; i++)
		{
			IDrawObject drawObject = list_9[i];
			if (!(drawObject is CAMShapeTool))
			{
				continue;
			}
			CAMShapeTool cAMShapeTool = drawObject as CAMShapeTool;
			CAMShapeTool cAMShapeTool2 = cAMShapeTool.Clone() as CAMShapeTool;
			CAMShapeTool cAMShapeTool3 = cAMShapeTool.Clone() as CAMShapeTool;
			cAMShapeTool3.IsShadowShape = true;
			List<DimensionToolV7> list = DimensionHelper.FindAssociatedDimensions(mCanvas, cAMShapeTool);
			if (!list.IsNullOrEmpty())
			{
				for (int j = 0; j < list.Count; j++)
				{
					DimensionToolV7 dimensionToolV = list[j];
					int num = list_1.IndexOf(dimensionToolV);
					if (num < 0)
					{
						DimensionToolV7 dimensionToolV2 = dimensionToolV.Clone() as DimensionToolV7;
						dimensionToolV2.UpdateOwnerObject(cAMShapeTool, cAMShapeTool2);
						list_1.Add(dimensionToolV);
						list_3.Add(dimensionToolV2);
					}
					else
					{
						list_3.ElementAtOrDefault(num)?.UpdateOwnerObject(cAMShapeTool, cAMShapeTool2);
					}
				}
			}
			list_4.Add(cAMShapeTool);
			list_6.Add(cAMShapeTool2);
			ShadowCopyOfCAMShapes.Add(cAMShapeTool3);
			mCanvas.DataModel.AddObject(mCanvas.DataModel.TemporaryLayer, cAMShapeTool2);
			mCanvas.DataModel.AddObject(mCanvas.DataModel.TemporaryLayer, cAMShapeTool3);
		}
		for (int k = 0; k < mCanvas.DataModel.DrawingObjects.Count; k++)
		{
			IDrawObject drawObject2 = mCanvas.DataModel.DrawingObjects[k];
			if (drawObject2 is CAMShapeTool && !drawObject2.IsSelected)
			{
				list_7.Add((CAMShapeTool)drawObject2.Clone());
			}
		}
		if (eCommandType_0 == CommonEnums.eCommandType.Copy)
		{
			list_7.AddRange(list_4);
		}
		unitPoint_0 = unitPoint_3;
		unitPoint_1 = unitPoint_3;
		unitPoint_2 = unitPoint_3;
		ManualNestingMovingCamShapeData.MovingStartPoint = unitPoint_3;
	}

	private bool method_19()
	{
		if (list_7.IsNullOrEmpty())
		{
			return false;
		}
		RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list_6);
		RectangleLight rectangleLight_ = SetSheetRectange(mCanvas);
		int num = 0;
		while (true)
		{
			if (num < list_6.Count)
			{
				CAMShapeTool cAMShapeTool = list_6[num];
				if (cAMShapeTool.OffsettedPart == null)
				{
					Configuration configuration = Configuration.GetConfiguration();
					double double_ = configuration.DistanceBetweenShapes + configuration.CuttingOffset / 2.0;
					cAMShapeTool.OffsettedPart = cAMShapeTool.OffsetPart(double_);
					BevelOffset.OffsetBevelCloseShape(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom, double_, bool_3: false);
				}
				if (cAMShapeTool.OffsettedPart != null)
				{
					cAMShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
					if (smethod_5(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool.OffsettedPart, list_7, boundingRectangleLightCachedIncludingBevel, rectangleLight_))
					{
						break;
					}
					num++;
					continue;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private void method_20(UnitPoint unitPoint_3)
	{
		WPFCamCanvas wPFCamCanvas = mCanvas as WPFCamCanvas;
		List<CAMShapeTool> list = list_4.Cast<CAMShapeTool>().ToList();
		mCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleIncludingBevel(list_4));
		double num = list_6[0].RotationAngle - list_4[0].RotationAngle;
		if (num.Round(1) != 0.0)
		{
			RotationHelper.RotateParts(mCanvas as WPFCamCanvas, list, num, unitPoint, bool_0: true);
		}
		RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list_6);
		RectangleLight boundingRectangleLightCachedIncludingBevel2 = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0).ToList());
		UnitPoint offSet = new UnitPoint(boundingRectangleLightCachedIncludingBevel.Left - boundingRectangleLightCachedIncludingBevel2.Left, boundingRectangleLightCachedIncludingBevel.Top - boundingRectangleLightCachedIncludingBevel2.Top);
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			CAMShapeTool cAMShapeTool = list[num2];
			List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(cAMShapeTool, list_1);
			if (!list2.IsNullOrEmpty())
			{
				for (int num3 = 0; num3 < list2.Count; num3++)
				{
					DimensionToolV7 dimensionToolV = list2[num3];
					dimensionToolV.MoveDimension(offSet);
					wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveDimensionSingle(offSet, dimensionToolV.Id));
					dimensionToolV.UpdateInRTree();
					list_1.Remove(dimensionToolV);
				}
			}
			cAMShapeTool.Move(offSet);
			cAMShapeTool.UpdateMeasurementsAndLocation();
			wPFCamCanvas.ToolPath.MoveLeadPoint(cAMShapeTool, offSet);
			wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveSingle(offSet, cAMShapeTool.UniqueID));
			cAMShapeTool.IsSelected = false;
			cAMShapeTool.UpdateInRTree();
		}
		wPFCamCanvas.DataModel.UpdateRTree();
		mCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	private void method_21(CommonEnums.eCommandType eCommandType_0, UnitPoint unitPoint_3)
	{
		double double_ = unitPoint_1.X - unitPoint_0.X;
		double double_2 = unitPoint_1.Y - unitPoint_0.Y;
		UnitPoint offSet = new UnitPoint(double_, double_2);
		CommonCutBySelectionCommand.UpdateCommonCutGroupID(list_6);
		MoveCommand moveCommand = null;
		bool flag = false;
		double degree = 0.0;
		UnitPoint referencePoint = UnitPoint.Empty;
		CAMShapeTool cAMShapeTool = list_4.FirstOrDefault();
		CAMShapeTool cAMShapeTool2 = list_6.FirstOrDefault();
		if (cAMShapeTool != null && cAMShapeTool2 != null && cAMShapeTool.RotationAngle != cAMShapeTool2.RotationAngle)
		{
			flag = true;
		}
		if (flag && mCanvas.CurrentCommand is MoveCommand)
		{
			moveCommand = mCanvas.CurrentCommand as MoveCommand;
			degree = moveCommand.RotationAngle;
			referencePoint = moveCommand.RotationReferencePoint;
			if (!referencePoint.IsEmpty)
			{
				UnitPoint mousePointAtTypeOfRotation = moveCommand.MousePointAtTypeOfRotation;
				UnitPoint unitPoint = new UnitPoint(referencePoint.X - mousePointAtTypeOfRotation.X, referencePoint.Y - mousePointAtTypeOfRotation.Y);
				UnitPoint unitPoint2 = new UnitPoint(unitPoint_3.X - mousePointAtTypeOfRotation.X, unitPoint_3.Y - mousePointAtTypeOfRotation.Y);
				referencePoint += unitPoint2;
				referencePoint += unitPoint;
			}
		}
		List<DimensionToolV7> list = new List<DimensionToolV7>();
		mCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		for (int i = 0; i < list_6.Count; i++)
		{
			CAMShapeTool cAMShapeTool3 = list_6[i];
			CAMShapeTool cAMShapeTool4 = ShadowCopyOfCAMShapes[i];
			cAMShapeTool3.UpdateMeasurementsAndLocation();
			cAMShapeTool4.UpdateMeasurementsAndLocation();
			CAMShapeTool cAMShapeTool5 = cAMShapeTool3.Clone() as CAMShapeTool;
			if (eCommandType_0 == CommonEnums.eCommandType.Copy)
			{
				List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(cAMShapeTool3, list_3);
				if (!list2.IsNullOrEmpty())
				{
					for (int j = 0; j < list2.Count; j++)
					{
						DimensionToolV7 dimensionToolV = list2[j];
						List<DimensionToolV7> list3 = DimensionHelper.FindAssociatedDimensions(cAMShapeTool3, list);
						if (list3.IsNullOrEmpty())
						{
							dimensionToolV.MoveDimension(offSet);
							if (flag)
							{
								dimensionToolV.RotateDimension(degree, referencePoint);
							}
							DimensionToolV7 dimensionToolV2 = dimensionToolV.Clone() as DimensionToolV7;
							dimensionToolV2.UpdateOwnerObject(cAMShapeTool3, cAMShapeTool5);
							list.Add(dimensionToolV2);
						}
						else
						{
							for (int k = 0; k < list3.Count; k++)
							{
								list3[k].UpdateOwnerObject(cAMShapeTool3, cAMShapeTool5);
							}
						}
						cAMShapeTool3.IsRotateObject = false;
						cAMShapeTool5.IsRotateObject = false;
					}
				}
			}
			cAMShapeTool5.IsSelected = false;
			mCanvas.DataModel.AddObject(mCanvas.DataModel.ActiveLayer, cAMShapeTool5);
		}
		if (!list.IsNullOrEmpty())
		{
			mCanvas.DataModel.AddObjects(mCanvas.DataModel.DimensionLayer, list.Cast<IDrawObject>().ToList());
		}
		mCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		list.Clear();
		int num = mCanvas.DataModel.ActiveDrawingObjects.Count - list_6.Count;
		for (int l = num; l < mCanvas.DataModel.ActiveDrawingObjects.Count; l++)
		{
			list_7.Add(mCanvas.DataModel.ActiveDrawingObjects[l] as CAMShapeTool);
		}
		unitPoint_0 = unitPoint_1;
		if (moveCommand != null)
		{
			moveCommand.RotationAngle = 0.0;
			moveCommand.RotationReferencePoint = UnitPoint.Empty;
			moveCommand.MousePointAtTypeOfRotation = UnitPoint.Empty;
		}
	}

	public static RectangleLight SetSheetRectange(WPFCommonCanvas wpfcommonCanvas_0)
	{
		double double_ = wpfcommonCanvas_0.CanvasRect.X + wpfcommonCanvas_0.ConfigurationSettings.SheetLeftMargin;
		double double_2 = wpfcommonCanvas_0.CanvasRect.Y + wpfcommonCanvas_0.ConfigurationSettings.SheetTopMargin;
		double double_3 = wpfcommonCanvas_0.CanvasRect.Width - wpfcommonCanvas_0.ConfigurationSettings.SheetLeftMargin - wpfcommonCanvas_0.ConfigurationSettings.SheetRightMargin;
		double double_4 = wpfcommonCanvas_0.CanvasRect.Height - wpfcommonCanvas_0.ConfigurationSettings.SheetBottomMargin - wpfcommonCanvas_0.ConfigurationSettings.SheetTopMargin;
		return RectangleLight.New(double_, double_2, double_3, double_4);
	}

	private static bool smethod_1(CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_9, RectangleLight rectangleLight_0, RectangleLight rectangleLight_1)
	{
		if (!Utils.IsInsideSheet(rectangleLight_0, rectangleLight_1))
		{
			return true;
		}
		if (list_9 == null)
		{
			return false;
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		for (int i = 0; i < list_9.Count; i++)
		{
			list.Add(list_9[i]);
		}
		for (int j = 0; j < list.Count; j++)
		{
			CAMShapeTool cAMShapeTool = list[j];
			bool flag;
			ManualNestingCollisionResult manualNestingCollisionResult = ((flag = cAMShapeTool.BoundingArea < closeShapeTool_0.BoundingArea) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_0, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, closeShapeTool_0));
			switch (manualNestingCollisionResult.IntersectionResult)
			{
			case IntersectionDetectionHelper.IntersectionResult.IsInside:
				if (!flag)
				{
					bool flag2 = false;
					for (int k = 0; k < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; k++)
					{
						CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[k];
						ManualNestingCollisionResult manualNestingCollisionResult2 = ((flag = closeShapeTool.BoundingArea < closeShapeTool_0.BoundingArea) ? ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(closeShapeTool_0, closeShapeTool) : ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(closeShapeTool, closeShapeTool_0));
						switch (manualNestingCollisionResult2.IntersectionResult)
						{
						case IntersectionDetectionHelper.IntersectionResult.IsInside:
							if (!flag)
							{
								list.Remove(cAMShapeTool);
								j = -1;
								flag2 = true;
								break;
							}
							return true;
						case IntersectionDetectionHelper.IntersectionResult.Intersection:
							return true;
						}
						if (flag2)
						{
							break;
						}
					}
					if (!flag2)
					{
						return true;
					}
					break;
				}
				return true;
			case IntersectionDetectionHelper.IntersectionResult.Intersection:
				return true;
			}
		}
		return false;
	}

	public void ScaleObjects(SizeF sizeF_0, UnitPoint unitPoint_3)
	{
		foreach (IDrawObject selectedObject in mCanvas.DataModel.SelectedObjects)
		{
			if (selectedObject.ObjectType == CommonEnums.eShape.Polygon || selectedObject.ObjectType == CommonEnums.eShape.Arc || selectedObject.ObjectType == CommonEnums.eShape.Circle)
			{
				sizeF_0 = ((!(sizeF_0.Height <= sizeF_0.Width)) ? new SizeF(sizeF_0.Width, sizeF_0.Width) : new SizeF(sizeF_0.Height, sizeF_0.Height));
			}
			selectedObject.ScaleShape(sizeF_0, unitPoint_3);
		}
	}

	public bool HandleMouseDown(UnitPoint unitPoint_3, ref bool bool_1)
	{
		bool_1 = false;
		if (mCanvas.DataModel.SelectedCount > 0)
		{
			foreach (IDrawObject selectedObject in mCanvas.DataModel.SelectedObjects)
			{
				int editPoint = selectedObject.GetEditPoint(mCanvas, unitPoint_3);
				if (editPoint < 0)
				{
					mCanvas.DataModel.ObjectToEdit = null;
					continue;
				}
				mCanvas.DataModel.ObjectToEdit = selectedObject;
				mCanvas.DataModel.ObjectToEdit.PointToDraw = editPoint;
				bool_1 = true;
				mCanvas.DoInvalidate();
				return true;
			}
		}
		return false;
	}

	public void HandleRotate(double double_0, UnitPoint unitPoint_3)
	{
		HandleRotate(double_0, unitPoint_3, mCanvas.DataModel.SelectedObjects);
		mCanvas.DataModel.SetUndoRedoRotatedShapes(mCanvas.DataModel.SelectedObjects.Select((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? idrawObject_0.Id : (idrawObject_0 as CAMShapeTool).UniqueID).ToList(), double_0, unitPoint_3);
	}

	public void HandleRotate(double double_0, UnitPoint unitPoint_3, IEnumerable<IDrawObject> ienumerable_0)
	{
		bool flag = true;
		foreach (IDrawObject item in ienumerable_0)
		{
			flag = true;
			item.RotateShape(double_0, unitPoint_3);
			if (mCanvas is WPFCamCanvas && item is CAMShapeTool)
			{
				flag = method_22(double_0, unitPoint_3, item as CAMShapeTool);
			}
			if (!flag)
			{
				item.RotateShape(0.0 - double_0, unitPoint_3);
			}
		}
	}

	private bool method_22(double double_0, UnitPoint unitPoint_3, CAMShapeTool camshapeTool_0)
	{
		bool result = true;
		if (mCanvas is WPFCamCanvas)
		{
			WPFCamCanvas wPFCamCanvas = (WPFCamCanvas)mCanvas;
			result = wPFCamCanvas.ToolPath.RotateLeadPoint(camshapeTool_0, double_0, unitPoint_3, wPFCamCanvas);
		}
		return result;
	}

	public bool HandleRotateForCAM(double double_0, UnitPoint unitPoint_3)
	{
		bool flag = true;
		foreach (CAMShapeTool selectedObject in mCanvas.DataModel.SelectedObjects)
		{
			flag = true;
			selectedObject.RotateShape(double_0, unitPoint_3);
			if (mCanvas is WPFCamCanvas && selectedObject != null)
			{
				flag = method_22(double_0, unitPoint_3, selectedObject);
			}
			if (!flag)
			{
				selectedObject.RotateShape(0.0 - double_0, unitPoint_3);
			}
			selectedObject.UpdateMeasurementsAndLocation();
		}
		return true;
	}

	public bool HandleRotateWithAngleForCAM(double double_0, UnitPoint unitPoint_3, List<CAMShapeTool> list_9)
	{
		return true;
	}

	public void HandleFlipForCAMWithoutIntersection(List<IDrawObject> list_9, CommonEnums.eFlipType eFlipType_0)
	{
		if (list_9.Count > 0)
		{
			FlipSelectedCAMShapes(list_9, eFlipType_0);
		}
	}

	public void HandleFlipForCAMWithoutIntersection(List<CAMShapeTool> list_9, CommonEnums.eFlipType eFlipType_0)
	{
		if (list_9.Count > 0)
		{
			smethod_2(list_9, eFlipType_0);
		}
	}

	public static void HandleFlipForCAD(List<IDrawObject> list_9, CommonEnums.eFlipType eFlipType_0)
	{
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_9);
		PointF location = boundingRectangle.Location;
		double double_ = ((eFlipType_0 == CommonEnums.eFlipType.XFlip) ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + boundingRectangle.Width, location.Y)).X : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + boundingRectangle.Height)).Y);
		MirrorHelper.MirrorDrawingObjects(double_, list_9, eFlipType_0);
	}

	public static void HandleFlipForCAD(List<IDrawObject> list_9, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
	{
		PointF location = rectangleF_0.Location;
		double double_ = ((eFlipType_0 == CommonEnums.eFlipType.XFlip) ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + rectangleF_0.Width, location.Y)).X : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + rectangleF_0.Height)).Y);
		MirrorHelper.MirrorDrawingObjects(double_, list_9, eFlipType_0);
	}

	public static void HandleFlipForCADV2(List<IDrawObject> list_9, UnitPoint unitPoint_3)
	{
		foreach (IDrawObject item in list_9)
		{
			item.IsRotateObject = false;
			item.RotateShape(180.0, unitPoint_3);
			item.UpdateInRTree();
		}
	}

	public static void FlipSelectedCAMShapes(List<IDrawObject> list_9, CommonEnums.eFlipType eFlipType_0)
	{
		list_9.ForEach((IDrawObject idrawObject_0) =>
		{
			if (idrawObject_0 is CAMShapeTool)
			{
				(idrawObject_0 as CAMShapeTool).UpdateMeasurementsAndLocation();
			}
			else if (idrawObject_0 is CloseShapeTool)
			{
				(idrawObject_0 as CloseShapeTool).UpdateMeasurementsAndLocation();
			}
		});
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_9.Where((IDrawObject idrawObject_0) => idrawObject_0 is CAMShapeTool).ToList());
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
		double double_ = (DimensionUpdateHelper.AxisForFlip = ((eFlipType_0 == CommonEnums.eFlipType.XFlip) ? unitPoint.X : unitPoint.Y));
		foreach (IDrawObject item in list_9)
		{
			if (item.ObjectType == CommonEnums.eShape.CAMShape)
			{
				MirrorHelper.MirrorCamShapeV2(double_, eFlipType_0, (CAMShapeTool)item);
				continue;
			}
			CloseShapeTool closeShapeTool = (CloseShapeTool)item;
			MirrorHelper.MirrorCloseShape(double_, closeShapeTool, eFlipType_0);
			closeShapeTool.CloseShapeGeometry = null;
		}
	}

	private static void smethod_2(List<CAMShapeTool> list_9, CommonEnums.eFlipType eFlipType_0)
	{
		RectangleF rectangleF_ = list_9[0].GetBoundingRectWOThreshold();
		for (int i = 1; i < list_9.Count; i++)
		{
			rectangleF_ = RectangleF.Union(rectangleF_, list_9[i].GetBoundingRectWOThreshold());
		}
		PointF location = rectangleF_.Location;
		double num = 0.0;
		num = ((eFlipType_0 != CommonEnums.eFlipType.XFlip) ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + rectangleF_.Height)).Y : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + rectangleF_.Width, location.Y)).X);
		foreach (CAMShapeTool item in list_9)
		{
			MirrorHelper.MirrorCamShape(num, eFlipType_0, item);
		}
	}

	private bool method_23(List<CAMShapeTool> list_9, List<CAMShapeTool> list_10)
	{
		return false;
	}

	public static UnitPoint GetAngleSnapPoints(UnitPoint unitPoint_3, UnitPoint unitPoint_4)
	{
		double num = LineHelper.LineAngle(unitPoint_3, unitPoint_4) % 360.0;
		double double_ = PointHelper.Distance(unitPoint_3, unitPoint_4);
		double double_2 = num;
		if ((num > 0.0 && num <= 45.0) || (num >= 315.0 && num <= 360.0))
		{
			double_2 = 0.0;
		}
		else if (num >= 45.0 && num <= 135.0)
		{
			double_2 = 90.0;
		}
		else if (num >= 135.0 && num <= 225.0)
		{
			double_2 = 180.0;
		}
		else if (num >= 225.0 && num <= 315.0)
		{
			double_2 = 270.0;
		}
		return HitUtil.LineEndpointFloating(unitPoint_3, ConversionHelper.DegressToRadians(double_2), double_, bool_0: false);
	}

	public static UnitPoint GetAngleSnapPointsAtInterval(UnitPoint unitPoint_3, UnitPoint unitPoint_4, double double_0)
	{
		double num = LineHelper.LineAngle(unitPoint_3, unitPoint_4) % 360.0;
		double double_1 = num - num % double_0;
		double double_2 = PointHelper.Distance(unitPoint_3, unitPoint_4);
		return HitUtil.LineEndpointFloating(unitPoint_3, ConversionHelper.DegressToRadians(double_1), double_2, bool_0: true);
	}

	private static bool smethod_3(CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_9, RectangleLight rectangleLight_0, RectangleLight rectangleLight_1)
	{
		if (!Utils.IsInsideSheet(rectangleLight_0, rectangleLight_1))
		{
			return true;
		}
		if (list_9 == null)
		{
			return false;
		}
		List<CAMShapeTool> list = list_9.ToList();
		CloseShapeTool closeShapeTool = closeShapeTool_0;
		if (BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom))
		{
			closeShapeTool = closeShapeTool_0.BottomBevelCloseShape;
			BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0);
		}
		foreach (CAMShapeTool item in list.ToList())
		{
			CloseShapeTool closeShapeTool2 = item.CAMShapeParam.ClosedShapeOuterLayer;
			if (BevelShapeHelper.HasBevelCloseShape(item.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
			{
				closeShapeTool2 = item.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape;
			}
			bool flag;
			ManualNestingCollisionResult manualNestingCollisionResult = ((flag = closeShapeTool2.BoundingArea < closeShapeTool.BoundingArea) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool, closeShapeTool2) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool2, closeShapeTool));
			switch (manualNestingCollisionResult.IntersectionResult)
			{
			case IntersectionDetectionHelper.IntersectionResult.IsInside:
				if (!flag)
				{
					bool flag2 = false;
					foreach (CloseShapeTool closedShapeInnerObject in item.CAMShapeParam.ClosedShapeInnerObjects)
					{
						CloseShapeTool closeShapeTool3 = closedShapeInnerObject;
						if (BevelShapeHelper.HasBevelCloseShape(closedShapeInnerObject, BevelCuttingType.Bottom))
						{
							closeShapeTool3 = closedShapeInnerObject.BottomBevelCloseShape;
						}
						ManualNestingCollisionResult manualNestingCollisionResult2 = ((flag = closeShapeTool3.BoundingArea < closeShapeTool.BoundingArea) ? ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(closeShapeTool, closeShapeTool3) : ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(closeShapeTool3, closeShapeTool));
						switch (manualNestingCollisionResult2.IntersectionResult)
						{
						case IntersectionDetectionHelper.IntersectionResult.IsInside:
							if (!flag)
							{
								list.Remove(item);
								flag2 = true;
								goto default;
							}
							return true;
						default:
							if (!flag2)
							{
								continue;
							}
							break;
						case IntersectionDetectionHelper.IntersectionResult.Intersection:
							return true;
						}
						break;
					}
					if (!flag2)
					{
						return true;
					}
					break;
				}
				return true;
			case IntersectionDetectionHelper.IntersectionResult.Intersection:
				return true;
			}
		}
		return false;
	}

	private static void smethod_4()
	{
		bool_0 = false;
		list_8 = null;
		dictionary_0 = null;
	}

	public static PreparedDataShape PrepareSideData(CAMShapeTool camshapeTool_0)
	{
		PreparedDataShape preparedDataShape = new PreparedDataShape();
		CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
		CloseShapeTool sideBevelShape = null;
		bool checkBothSideShapes = false;
		bool shapeHasBottomBevel;
		if (shapeHasBottomBevel = BevelShapeHelper.HasBevelCloseShape(closedShapeOuterLayer, BevelCuttingType.Bottom))
		{
			sideBevelShape = closedShapeOuterLayer.BottomBevelCloseShape;
			checkBothSideShapes = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closedShapeOuterLayer);
		}
		PreparedData preparedData = new PreparedData();
		preparedData.sideShape = closedShapeOuterLayer;
		preparedData.sideBevelShape = sideBevelShape;
		preparedData.checkBothSideShapes = checkBothSideShapes;
		preparedData.shapeHasBottomBevel = shapeHasBottomBevel;
		preparedDataShape.Outer = preparedData;
		preparedDataShape.Inner = new List<PreparedData>();
		foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
		{
			CloseShapeTool closeShapeTool = closedShapeInnerObject;
			CloseShapeTool sideBevelShape2 = null;
			bool checkBothSideShapes2 = false;
			bool shapeHasBottomBevel2;
			if (shapeHasBottomBevel2 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom))
			{
				sideBevelShape2 = closeShapeTool.BottomBevelCloseShape;
				checkBothSideShapes2 = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool);
			}
			PreparedData preparedData2 = new PreparedData();
			preparedData2.sideShape = closeShapeTool;
			preparedData2.sideBevelShape = sideBevelShape2;
			preparedData2.checkBothSideShapes = checkBothSideShapes2;
			preparedData2.shapeHasBottomBevel = shapeHasBottomBevel2;
			preparedDataShape.Inner.Add(preparedData2);
		}
		return preparedDataShape;
	}

	private static bool smethod_5(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_9, RectangleLight rectangleLight_0, RectangleLight rectangleLight_1)
	{
		if (!Utils.IsInsideSheet(rectangleLight_0, rectangleLight_1))
		{
			return true;
		}
		if (list_9 == null)
		{
			return false;
		}
		List<CAMShapeTool> source = list_9.ToList();
		CloseShapeTool closeShapeTool = closeShapeTool_1;
		CloseShapeTool closeShapeTool2 = null;
		bool flag = false;
		bool flag2 = false;
		if (!bool_0)
		{
			list_8 = source.Select((CAMShapeTool camshapeTool_0) => PrepareSideData(camshapeTool_0)).ToList();
			bool_0 = true;
		}
		if (dictionary_0 == null)
		{
			dictionary_0 = new Dictionary<CloseShapeTool, PreparedDataShape>();
		}
		if (!dictionary_0.TryGetValue(closeShapeTool_1, out var value))
		{
			if (flag2 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_1, BevelCuttingType.Bottom))
			{
				closeShapeTool2 = closeShapeTool.BottomBevelCloseShape;
				flag = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool_0);
			}
			PreparedData preparedData = new PreparedData();
			preparedData.sideShape = closeShapeTool;
			preparedData.sideBevelShape = closeShapeTool2;
			preparedData.checkBothSideShapes = flag;
			preparedData.shapeHasBottomBevel = flag2;
			PreparedData outer = preparedData;
			PreparedDataShape preparedDataShape = new PreparedDataShape();
			preparedDataShape.Outer = outer;
			value = preparedDataShape;
			dictionary_0.Add(closeShapeTool_1, value);
		}
		else
		{
			closeShapeTool = closeShapeTool_1;
			closeShapeTool2 = closeShapeTool.BottomBevelCloseShape;
			flag = value.Outer.checkBothSideShapes;
			flag2 = value.Outer.shapeHasBottomBevel;
		}
		List<PreparedDataShape> list = list_8.ToList();
		for (int num = 0; num < list.Count; num++)
		{
			PreparedDataShape preparedDataShape2 = list[num];
			PreparedData outer2 = preparedDataShape2.Outer;
			switch (CheckIntersection(closeShapeTool, closeShapeTool2, outer2.sideShape, outer2.sideBevelShape, flag, flag2, outer2.checkBothSideShapes, outer2.shapeHasBottomBevel))
			{
			case IntersectionDetectionHelper.IntersectionResult.IsInside:
			{
				bool flag3 = false;
				foreach (PreparedData item in preparedDataShape2.Inner)
				{
					IntersectionDetectionHelper.IntersectionResult intersectionResult = CheckIntersection(closeShapeTool, closeShapeTool2, item.sideShape, item.sideBevelShape, flag, flag2, item.checkBothSideShapes, item.shapeHasBottomBevel);
					switch (intersectionResult)
					{
					case IntersectionDetectionHelper.IntersectionResult.IsInside:
						list.RemoveAt(num);
						num = -1;
						flag3 = true;
						goto default;
					default:
						if (!flag3 && intersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside)
						{
							continue;
						}
						break;
					case IntersectionDetectionHelper.IntersectionResult.Intersection:
						return true;
					}
					break;
				}
				if (!flag3)
				{
					return true;
				}
				break;
			}
			case IntersectionDetectionHelper.IntersectionResult.Intersection:
				return true;
			}
		}
		return false;
	}

	private static bool smethod_6(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_9, RectangleLight rectangleLight_0, RectangleLight rectangleLight_1)
	{
		if (!Utils.IsInsideSheet(rectangleLight_0, rectangleLight_1))
		{
			return true;
		}
		if (list_9 == null)
		{
			return false;
		}
		List<CAMShapeTool> source = list_9.ToList();
		CloseShapeTool closeShapeTool_2 = null;
		bool bool_ = false;
		bool bool_2;
		if (bool_2 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_1, BevelCuttingType.Bottom))
		{
			closeShapeTool_2 = closeShapeTool_1.BottomBevelCloseShape;
			bool_ = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool_0);
		}
		foreach (CAMShapeTool item in source.ToList())
		{
			CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.ClosedShapeOuterLayer;
			CloseShapeTool closeShapeTool_3 = null;
			bool bool_3 = false;
			bool bool_4;
			if (bool_4 = BevelShapeHelper.HasBevelCloseShape(closedShapeOuterLayer, BevelCuttingType.Bottom))
			{
				closeShapeTool_3 = closedShapeOuterLayer.BottomBevelCloseShape;
				bool_3 = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closedShapeOuterLayer);
			}
			switch (CheckIntersection(closeShapeTool_1, closeShapeTool_2, closedShapeOuterLayer, closeShapeTool_3, bool_, bool_2, bool_3, bool_4))
			{
			case IntersectionDetectionHelper.IntersectionResult.IsInside:
			{
				bool flag = false;
				foreach (CloseShapeTool closedShapeInnerObject in item.CAMShapeParam.ClosedShapeInnerObjects)
				{
					CloseShapeTool closeShapeTool = closedShapeInnerObject;
					CloseShapeTool closeShapeTool_4 = null;
					bool bool_5 = false;
					bool bool_6;
					if (bool_6 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom))
					{
						closeShapeTool_4 = closeShapeTool.BottomBevelCloseShape;
						bool_5 = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool);
					}
					switch (CheckIntersection(closeShapeTool_1, closeShapeTool_2, closeShapeTool, closeShapeTool_4, bool_, bool_2, bool_5, bool_6))
					{
					case IntersectionDetectionHelper.IntersectionResult.Intersection:
						return true;
					case IntersectionDetectionHelper.IntersectionResult.IsInside:
						goto end_IL_0132;
					}
					continue;
					end_IL_0132:
					break;
				}
				if (!flag)
				{
					return true;
				}
				break;
			}
			case IntersectionDetectionHelper.IntersectionResult.Intersection:
				return true;
			}
		}
		return false;
	}

	private static bool smethod_7(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_9, RectangleLight rectangleLight_0, RectangleLight rectangleLight_1)
	{
		if (!Utils.IsInsideSheet(rectangleLight_0, rectangleLight_1))
		{
			return true;
		}
		if (list_9 == null)
		{
			return false;
		}
		List<CAMShapeTool> list = list_9.ToList();
		CloseShapeTool closeShapeTool_2 = null;
		bool bool_ = false;
		bool bool_2;
		if (bool_2 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_1, BevelCuttingType.Bottom))
		{
			closeShapeTool_2 = closeShapeTool_1.BottomBevelCloseShape;
			bool_ = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool_0);
		}
		foreach (CAMShapeTool item in list.ToList())
		{
			CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.ClosedShapeOuterLayer;
			CloseShapeTool closeShapeTool_3 = null;
			bool bool_3 = false;
			bool bool_4;
			if (bool_4 = BevelShapeHelper.HasBevelCloseShape(closedShapeOuterLayer, BevelCuttingType.Bottom))
			{
				closeShapeTool_3 = closedShapeOuterLayer.BottomBevelCloseShape;
				bool_3 = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closedShapeOuterLayer);
			}
			switch (CheckIntersection(closeShapeTool_1, closeShapeTool_2, closedShapeOuterLayer, closeShapeTool_3, bool_, bool_2, bool_3, bool_4))
			{
			case IntersectionDetectionHelper.IntersectionResult.IsInside:
			{
				bool flag = false;
				foreach (CloseShapeTool closedShapeInnerObject in item.CAMShapeParam.ClosedShapeInnerObjects)
				{
					CloseShapeTool closeShapeTool = closedShapeInnerObject;
					CloseShapeTool closeShapeTool_4 = null;
					bool bool_5 = false;
					bool bool_6;
					if (bool_6 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom))
					{
						closeShapeTool_4 = closeShapeTool.BottomBevelCloseShape;
						bool_5 = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool);
					}
					switch (CheckIntersection(closeShapeTool_1, closeShapeTool_2, closeShapeTool, closeShapeTool_4, bool_, bool_2, bool_5, bool_6))
					{
					case IntersectionDetectionHelper.IntersectionResult.IsInside:
						list.Remove(item);
						flag = true;
						goto default;
					default:
						if (!flag)
						{
							continue;
						}
						break;
					case IntersectionDetectionHelper.IntersectionResult.Intersection:
						return true;
					}
					break;
				}
				if (!flag)
				{
					return true;
				}
				break;
			}
			case IntersectionDetectionHelper.IntersectionResult.Intersection:
				return true;
			}
		}
		return false;
	}

	public static IntersectionDetectionHelper.IntersectionResult CheckIntersection(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, CloseShapeTool closeShapeTool_2, CloseShapeTool closeShapeTool_3, bool bool_1, bool bool_2, bool bool_3, bool bool_4)
	{
		IntersectionDetectionHelper.IntersectionResult intersectionResult = IntersectionDetectionHelper.IntersectionResult.NoIntersection;
		bool flag = false;
		bool flag2 = false;
		if (bool_1)
		{
			if (bool_3)
			{
				flag = true;
				flag2 = true;
				intersectionResult = smethod_8(closeShapeTool_1, closeShapeTool_3, bool_1: true, bool_2: true);
				if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					flag2 = false;
					intersectionResult = smethod_8(closeShapeTool_1, closeShapeTool_2, flag, bool_2: false);
				}
				if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					flag = false;
					flag2 = true;
					intersectionResult = smethod_8(closeShapeTool_0, closeShapeTool_3, bool_1: false, bool_2: true);
					if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						flag = false;
						flag2 = false;
						intersectionResult = smethod_8(closeShapeTool_0, closeShapeTool_2, bool_1: false, bool_2: false);
					}
				}
			}
			else
			{
				flag2 = false;
				if (bool_4)
				{
					flag = true;
					intersectionResult = smethod_8(closeShapeTool_1, closeShapeTool_3, bool_1: true, flag2);
					if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						flag = false;
						intersectionResult = smethod_8(closeShapeTool_0, closeShapeTool_3, bool_1: false, flag2);
					}
				}
				else
				{
					flag = true;
					IntersectionDetectionHelper.IntersectionResult intersectionResult2 = smethod_8(closeShapeTool_1, closeShapeTool_2, bool_1: true, flag2);
					flag = false;
					IntersectionDetectionHelper.IntersectionResult intersectionResult3 = smethod_8(closeShapeTool_0, closeShapeTool_2, bool_1: false, flag2);
					intersectionResult = ((intersectionResult2 != IntersectionDetectionHelper.IntersectionResult.NoIntersection || intersectionResult3 != IntersectionDetectionHelper.IntersectionResult.NoIntersection) ? ((intersectionResult2 != IntersectionDetectionHelper.IntersectionResult.IsInside || intersectionResult3 != IntersectionDetectionHelper.IntersectionResult.IsInside) ? IntersectionDetectionHelper.IntersectionResult.Intersection : IntersectionDetectionHelper.IntersectionResult.IsInside) : IntersectionDetectionHelper.IntersectionResult.NoIntersection);
				}
			}
		}
		else
		{
			flag = false;
			if (bool_2)
			{
				if (bool_3)
				{
					flag2 = true;
					intersectionResult = smethod_8(closeShapeTool_1, closeShapeTool_3, flag, bool_2: true);
					if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						flag2 = false;
						intersectionResult = smethod_8(closeShapeTool_1, closeShapeTool_2, flag, bool_2: false);
					}
				}
				else
				{
					flag2 = false;
					intersectionResult = ((!bool_4) ? smethod_8(closeShapeTool_1, closeShapeTool_2, flag, flag2) : smethod_8(closeShapeTool_1, closeShapeTool_3, flag, flag2));
				}
			}
			else if (bool_3)
			{
				flag2 = true;
				intersectionResult = smethod_8(closeShapeTool_0, closeShapeTool_3, flag, bool_2: true);
				if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					flag2 = false;
					intersectionResult = smethod_8(closeShapeTool_0, closeShapeTool_2, flag, bool_2: false);
				}
			}
			else
			{
				flag2 = false;
				intersectionResult = ((!bool_4) ? smethod_8(closeShapeTool_0, closeShapeTool_2, flag, flag2) : smethod_8(closeShapeTool_0, closeShapeTool_3, flag, flag2));
			}
		}
		return intersectionResult;
	}

	private static IntersectionDetectionHelper.IntersectionResult smethod_8(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, bool bool_1, bool bool_2)
	{
		bool flag;
		ManualNestingCollisionResult manualNestingCollisionResult = ((flag = closeShapeTool_1.BoundingArea < closeShapeTool_0.BoundingArea) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_0, closeShapeTool_1, bool_1, bool_2) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_1, closeShapeTool_0, bool_2, bool_1));
		switch (manualNestingCollisionResult.IntersectionResult)
		{
		default:
			return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
		case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
			return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
		case IntersectionDetectionHelper.IntersectionResult.Intersection:
			return IntersectionDetectionHelper.IntersectionResult.Intersection;
		case IntersectionDetectionHelper.IntersectionResult.IsInside:
			if (flag)
			{
				return IntersectionDetectionHelper.IntersectionResult.Intersection;
			}
			return IntersectionDetectionHelper.IntersectionResult.IsInside;
		}
	}

	private void method_24(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_9, UnitPoint unitPoint_3, RectangleLight rectangleLight_0, int int_0)
	{
		unitPoint_3 = WPFManualNesting.CurrentShapeShadow.BoundingBoxCenter - camshapeTool_0.BoundingBoxCenter;
		switch (int_0)
		{
		case 1:
			unitPoint_3 = new UnitPoint(unitPoint_3.XWhole, 0.0);
			break;
		case 2:
			unitPoint_3 = new UnitPoint(0.0, unitPoint_3.YWhole);
			break;
		}
		bool flag = false;
		UnitPoint unitPoint = unitPoint_3;
		UnitPoint unitPoint2 = new UnitPoint(0.0, 0.0);
		CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
		CloseShapeTool offsettedPart = camshapeTool_0.OffsettedPart;
		while (!flag)
		{
			flag = true;
			offsettedPart.Move(unitPoint_3 + RectangleHelper.RectangleCenterPoint(closedShapeOuterLayer.BoundingBox) - RectangleHelper.RectangleCenterPoint(offsettedPart.BoundingBox));
			closedShapeOuterLayer.Move(unitPoint_3);
			unitPoint2 += unitPoint_3;
			offsettedPart.UpdateMeasurementsAndLocation();
			if (smethod_5(closedShapeOuterLayer, offsettedPart, list_9, RectangleHelper.GetBoundingRectangleLight(closedShapeOuterLayer), rectangleLight_0))
			{
				UnitPoint unitPoint3 = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
				closedShapeOuterLayer.Move(unitPoint3);
				offsettedPart.Move(unitPoint3);
				unitPoint2 += unitPoint3;
				flag = false;
			}
			if (!flag)
			{
				unitPoint_3 = new UnitPoint(unitPoint_3.XWhole / 2.0, unitPoint_3.YWhole / 2.0);
			}
			if (Math.Abs(unitPoint_3.XWhole) < 0.001)
			{
				unitPoint_3.XWhole = 0.0;
			}
			if (Math.Abs(unitPoint_3.YWhole) < 0.001)
			{
				unitPoint_3.YWhole = 0.0;
			}
			if (unitPoint_3.IsZero || Math.Abs(unitPoint_3.XWhole) > Math.Abs(unitPoint.XWhole) || Math.Abs(unitPoint_3.YWhole) > Math.Abs(unitPoint.YWhole))
			{
				break;
			}
		}
		double num = ((unitPoint_3.XWhole < 0.001) ? 0.0 : unitPoint_3.XWhole);
		double num2 = ((unitPoint_3.YWhole < 0.001) ? 0.0 : unitPoint_3.YWhole);
		while (flag)
		{
			unitPoint_3 += new UnitPoint(num, num2);
			if (Math.Abs(unitPoint_3.XWhole) >= Math.Abs(unitPoint.XWhole))
			{
				unitPoint_3.XWhole = 0.0;
			}
			if (Math.Abs(unitPoint_3.YWhole) >= Math.Abs(unitPoint.YWhole))
			{
				unitPoint_3.YWhole = 0.0;
			}
			if ((unitPoint_3.X == 0.0 && num2 == 0.0) || (unitPoint_3.Y == 0.0 && num == 0.0) || !rectangleLight_0.Contains(unitPoint2.XWhole, unitPoint2.YWhole))
			{
				break;
			}
			closedShapeOuterLayer.Move(unitPoint_3);
			offsettedPart.Move(unitPoint_3);
			unitPoint2 += unitPoint_3;
			if (smethod_5(closedShapeOuterLayer, offsettedPart, list_9, RectangleHelper.GetBoundingRectangleLight(closedShapeOuterLayer), rectangleLight_0))
			{
				UnitPoint unitPoint4 = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
				closedShapeOuterLayer.Move(unitPoint4);
				offsettedPart.Move(unitPoint4);
				unitPoint2 += unitPoint4;
				flag = false;
			}
			if (Math.Abs(unitPoint_3.XWhole) < 0.001 && Math.Abs(unitPoint_3.YWhole) < 0.001)
			{
				break;
			}
		}
		ManualNestingMovingCamShapeData.Offset += unitPoint2;
	}

	private void method_25(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_9, UnitPoint unitPoint_3, RectangleLight rectangleLight_0, int int_0)
	{
		unitPoint_3 = WPFManualNesting.CurrentShapeShadow.BoundingBoxCenter - camshapeTool_0.BoundingBoxCenter;
		switch (int_0)
		{
		case 1:
			unitPoint_3 = new UnitPoint(unitPoint_3.XWhole, 0.0);
			break;
		case 2:
			unitPoint_3 = new UnitPoint(0.0, unitPoint_3.YWhole);
			break;
		}
		bool flag = false;
		UnitPoint unitPoint = unitPoint_3;
		UnitPoint unitPoint2 = new UnitPoint(0.0, 0.0);
		while (!flag)
		{
			flag = true;
			CloseShapeTool offsettedPart = camshapeTool_0.OffsettedPart;
			offsettedPart.Move(unitPoint_3 + camshapeTool_0.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(offsettedPart.BoundingBox));
			camshapeTool_0.Move(unitPoint_3);
			unitPoint2 += unitPoint_3;
			if (smethod_5(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, offsettedPart, list_9, RectangleHelper.GetBoundingRectangleLight(camshapeTool_0), rectangleLight_0))
			{
				UnitPoint unitPoint3 = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
				camshapeTool_0.Move(unitPoint3);
				offsettedPart.Move(unitPoint3);
				unitPoint2 += unitPoint3;
				flag = false;
			}
			if (!flag)
			{
				unitPoint_3 = new UnitPoint(unitPoint_3.XWhole / 2.0, unitPoint_3.YWhole / 2.0);
			}
			if (Math.Abs(unitPoint_3.XWhole) < 0.001)
			{
				unitPoint_3.XWhole = 0.0;
			}
			if (Math.Abs(unitPoint_3.YWhole) < 0.001)
			{
				unitPoint_3.YWhole = 0.0;
			}
			if (unitPoint_3.IsZero || Math.Abs(unitPoint_3.XWhole) > Math.Abs(unitPoint.XWhole) || Math.Abs(unitPoint_3.YWhole) > Math.Abs(unitPoint.YWhole))
			{
				break;
			}
		}
		double num = ((unitPoint_3.XWhole < 0.001) ? 0.0 : unitPoint_3.XWhole);
		double num2 = ((unitPoint_3.YWhole < 0.001) ? 0.0 : unitPoint_3.YWhole);
		while (flag)
		{
			unitPoint_3 += new UnitPoint(num, num2);
			if (Math.Abs(unitPoint_3.XWhole) >= Math.Abs(unitPoint.XWhole))
			{
				unitPoint_3.XWhole = 0.0;
			}
			if (Math.Abs(unitPoint_3.YWhole) >= Math.Abs(unitPoint.YWhole))
			{
				unitPoint_3.YWhole = 0.0;
			}
			if ((unitPoint_3.X == 0.0 && num2 == 0.0) || (unitPoint_3.Y == 0.0 && num == 0.0) || !rectangleLight_0.Contains(unitPoint2.XWhole, unitPoint2.YWhole))
			{
				break;
			}
			CloseShapeTool offsettedPart2 = camshapeTool_0.OffsettedPart;
			camshapeTool_0.Move(unitPoint_3);
			offsettedPart2.Move(unitPoint_3);
			unitPoint2 += unitPoint_3;
			if (smethod_5(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, offsettedPart2, list_9, RectangleHelper.GetBoundingRectangleLight(camshapeTool_0), rectangleLight_0))
			{
				UnitPoint unitPoint4 = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
				camshapeTool_0.Move(unitPoint4);
				offsettedPart2.Move(unitPoint4);
				unitPoint2 += unitPoint4;
				flag = false;
			}
			if (Math.Abs(unitPoint_3.XWhole) < 0.001 && Math.Abs(unitPoint_3.YWhole) < 0.001)
			{
				break;
			}
		}
		ManualNestingMovingCamShapeData.Offset += unitPoint2;
	}

	private UnitPoint method_26(ref List<CAMShapeTool> list_9, UnitPoint unitPoint_3, RectangleLight rectangleLight_0, int int_0)
	{
		RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(list_9);
		RectangleF boundingRectangleIncludingBevel2 = RectangleHelper.GetBoundingRectangleIncludingBevel(ShadowCopyOfCAMShapes);
		unitPoint_3 = new UnitPoint(boundingRectangleIncludingBevel2.Left - boundingRectangleIncludingBevel.Left, boundingRectangleIncludingBevel2.Top - boundingRectangleIncludingBevel.Top);
		UnitPoint unitPoint = unitPoint_3;
		UnitPoint result = new UnitPoint(0.0, 0.0);
		switch (int_0)
		{
		case 1:
			unitPoint_3 = new UnitPoint(unitPoint_3.XWhole, 0.0);
			break;
		case 2:
			unitPoint_3 = new UnitPoint(0.0, unitPoint_3.YWhole);
			break;
		}
		bool flag = false;
		while (!flag)
		{
			flag = true;
			for (int i = 0; i < list_9.Count; i++)
			{
				CAMShapeTool cAMShapeTool = list_9[i];
				cAMShapeTool.OffsettedPart.Move(cAMShapeTool.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(cAMShapeTool.OffsettedPart.BoundingBox));
				cAMShapeTool.OffsettedPart.Move(unitPoint_3);
				if (BevelShapeHelper.HasBevelCloseShape(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom) && !BevelShapeHelper.IsBevelAppliedOnEdges(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))
				{
					UnitPoint unitPoint_4 = RectangleHelper.RectangleCenterPoint(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.BoundingBox) - RectangleHelper.RectangleCenterPoint(cAMShapeTool.OffsettedPart.BottomBevelCloseShape.BoundingBox);
					method_30(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom, unitPoint_4);
				}
				method_30(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom, unitPoint_3);
				cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Move(unitPoint_3);
				method_30(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom, unitPoint_3);
				cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.UpdateMeasurementsAndLocation();
				cAMShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
				if (smethod_5(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool.OffsettedPart, list_7, RectangleHelper.GetBoundingRectangleLightIncludingBevel(cAMShapeTool), rectangleLight_0))
				{
					UnitPoint unitPoint2 = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
					for (int j = 0; j <= i; j++)
					{
						CAMShapeTool cAMShapeTool2 = list_9[j];
						cAMShapeTool2.OffsettedPart.Move(unitPoint2);
						method_30(cAMShapeTool2.OffsettedPart, BevelCuttingType.Bottom, unitPoint2);
						cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Move(unitPoint2);
						method_30(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom, unitPoint2);
						cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.UpdateMeasurementsAndLocation();
						cAMShapeTool2.OffsettedPart.UpdateMeasurementsAndLocation();
					}
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				unitPoint_3 = new UnitPoint(unitPoint_3.XWhole / 2.0, unitPoint_3.YWhole / 2.0);
			}
			if (Math.Abs(unitPoint_3.X) < 0.001)
			{
				unitPoint_3.X = 0.0;
			}
			if (Math.Abs(unitPoint_3.Y) < 0.001)
			{
				unitPoint_3.Y = 0.0;
			}
			if (unitPoint_3.IsZero || Math.Abs(unitPoint_3.X) > Math.Abs(unitPoint.X) || Math.Abs(unitPoint_3.Y) > Math.Abs(unitPoint.Y))
			{
				break;
			}
		}
		result += unitPoint_3;
		double num = ((Math.Abs(unitPoint_3.X.RoundToThreePrecision()) < 0.001) ? 0.0 : unitPoint_3.X);
		double num2 = ((Math.Abs(unitPoint_3.Y.RoundToThreePrecision()) < 0.001) ? 0.0 : unitPoint_3.Y);
		while (flag && (num != 0.0 || num2 != 0.0))
		{
			unitPoint_3 += new UnitPoint(num, num2);
			if (Math.Abs(unitPoint_3.X) >= Math.Abs(unitPoint.X))
			{
				unitPoint_3.X = 0.0;
			}
			if (Math.Abs(unitPoint_3.Y) >= Math.Abs(unitPoint.Y))
			{
				unitPoint_3.Y = 0.0;
			}
			if ((unitPoint_3.X == 0.0 && num2 == 0.0) || (unitPoint_3.Y == 0.0 && num == 0.0))
			{
				break;
			}
			for (int k = 0; k < list_9.Count; k++)
			{
				CAMShapeTool cAMShapeTool3 = list_9[k];
				cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.Move(unitPoint_3);
				cAMShapeTool3.OffsettedPart.Move(unitPoint_3);
				method_30(cAMShapeTool3.OffsettedPart, BevelCuttingType.Bottom, unitPoint_3);
				method_30(cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom, unitPoint_3);
				cAMShapeTool3.OffsettedPart.UpdateMeasurementsAndLocation();
				cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.UpdateMeasurementsAndLocation();
				if (smethod_5(cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool3.OffsettedPart, list_7, RectangleHelper.GetBoundingRectangleLightIncludingBevel(cAMShapeTool3), rectangleLight_0))
				{
					UnitPoint unitPoint3 = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
					for (int l = 0; l <= k; l++)
					{
						CAMShapeTool cAMShapeTool4 = list_9[l];
						cAMShapeTool4.OffsettedPart.Move(unitPoint3);
						method_30(cAMShapeTool4.OffsettedPart, BevelCuttingType.Bottom, unitPoint3);
						cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer.Move(unitPoint3);
						method_30(cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom, unitPoint3);
						cAMShapeTool4.OffsettedPart.UpdateMeasurementsAndLocation();
						cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer.UpdateMeasurementsAndLocation();
					}
					flag = false;
					break;
				}
			}
			if (flag)
			{
				result += unitPoint_3;
			}
			if (Math.Abs(unitPoint_3.X) < 0.001 && Math.Abs(unitPoint_3.Y) < 0.001)
			{
				break;
			}
		}
		return result;
	}

	private UnitPoint method_27(ref List<CAMShapeTool> list_9, UnitPoint unitPoint_3, RectangleLight rectangleLight_0, int int_0)
	{
		list_9.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.UpdateMeasurementsAndLocation();
		});
		ShadowCopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.UpdateMeasurementsAndLocation();
		});
		RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(list_9);
		RectangleF boundingRectangleIncludingBevel2 = RectangleHelper.GetBoundingRectangleIncludingBevel(ShadowCopyOfCAMShapes);
		unitPoint_3 = new UnitPoint(boundingRectangleIncludingBevel2.Left - boundingRectangleIncludingBevel.Left, boundingRectangleIncludingBevel2.Top - boundingRectangleIncludingBevel.Top);
		UnitPoint unitPoint = unitPoint_3;
		UnitPoint result = new UnitPoint(0.0, 0.0);
		switch (int_0)
		{
		case 1:
			unitPoint_3 = new UnitPoint(unitPoint_3.XWhole, 0.0);
			break;
		case 2:
			unitPoint_3 = new UnitPoint(0.0, unitPoint_3.YWhole);
			break;
		}
		bool flag = false;
		while (!flag)
		{
			flag = true;
			for (int num = 0; num < list_9.Count; num++)
			{
				CAMShapeTool cAMShapeTool = list_9[num];
				cAMShapeTool.OffsettedPart.Move(cAMShapeTool.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(cAMShapeTool.OffsettedPart.BoundingBox));
				cAMShapeTool.OffsettedPart.Move(unitPoint_3);
				if (BevelShapeHelper.HasBevelCloseShape(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom) && !BevelShapeHelper.IsBevelAppliedOnEdges(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))
				{
					UnitPoint unitPoint_4 = RectangleHelper.RectangleCenterPoint(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.BoundingBox) - RectangleHelper.RectangleCenterPoint(cAMShapeTool.OffsettedPart.BottomBevelCloseShape.BoundingBox);
					method_30(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom, unitPoint_4);
				}
				method_30(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom, unitPoint_3);
				cAMShapeTool.Move(unitPoint_3);
				cAMShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
				cAMShapeTool.UpdateMeasurementsAndLocation();
				if (smethod_5(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool.OffsettedPart, list_7, RectangleHelper.GetBoundingRectangleLightIncludingBevel(cAMShapeTool), rectangleLight_0))
				{
					UnitPoint unitPoint2 = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
					for (int num2 = 0; num2 <= num; num2++)
					{
						CAMShapeTool cAMShapeTool2 = list_9[num2];
						cAMShapeTool2.OffsettedPart.Move(unitPoint2);
						method_30(cAMShapeTool2.OffsettedPart, BevelCuttingType.Bottom, unitPoint2);
						cAMShapeTool2.Move(unitPoint2);
						cAMShapeTool2.OffsettedPart.UpdateMeasurementsAndLocation();
						cAMShapeTool2.UpdateMeasurementsAndLocation();
					}
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				unitPoint_3 = new UnitPoint(unitPoint_3.XWhole / 2.0, unitPoint_3.YWhole / 2.0);
			}
			if (Math.Abs(unitPoint_3.X) < 0.001)
			{
				unitPoint_3.X = 0.0;
			}
			if (Math.Abs(unitPoint_3.Y) < 0.001)
			{
				unitPoint_3.Y = 0.0;
			}
			if (unitPoint_3.IsZero || Math.Abs(unitPoint_3.X) > Math.Abs(unitPoint.X) || Math.Abs(unitPoint_3.Y) > Math.Abs(unitPoint.Y))
			{
				break;
			}
		}
		result += unitPoint_3;
		double num3 = ((Math.Abs(unitPoint_3.X.RoundToThreePrecision()) < 0.001) ? 0.0 : unitPoint_3.X);
		double num4 = ((Math.Abs(unitPoint_3.Y.RoundToThreePrecision()) < 0.001) ? 0.0 : unitPoint_3.Y);
		while (flag && (num3 != 0.0 || num4 != 0.0))
		{
			unitPoint_3 += new UnitPoint(num3, num4);
			if (Math.Abs(unitPoint_3.X) >= Math.Abs(unitPoint.X))
			{
				unitPoint_3.X = 0.0;
			}
			if (Math.Abs(unitPoint_3.Y) >= Math.Abs(unitPoint.Y))
			{
				unitPoint_3.Y = 0.0;
			}
			if ((unitPoint_3.X == 0.0 && num4 == 0.0) || (unitPoint_3.Y == 0.0 && num3 == 0.0))
			{
				break;
			}
			for (int num5 = 0; num5 < list_9.Count; num5++)
			{
				CAMShapeTool cAMShapeTool3 = list_9[num5];
				cAMShapeTool3.Move(unitPoint_3);
				cAMShapeTool3.OffsettedPart.Move(unitPoint_3);
				method_30(cAMShapeTool3.OffsettedPart, BevelCuttingType.Bottom, unitPoint_3);
				cAMShapeTool3.OffsettedPart.UpdateMeasurementsAndLocation();
				cAMShapeTool3.UpdateMeasurementsAndLocation();
				if (smethod_5(cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool3.OffsettedPart, list_7, RectangleHelper.GetBoundingRectangleLightIncludingBevel(cAMShapeTool3), rectangleLight_0))
				{
					UnitPoint unitPoint3 = new UnitPoint(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
					for (int num6 = 0; num6 <= num5; num6++)
					{
						CAMShapeTool cAMShapeTool4 = list_9[num6];
						cAMShapeTool4.OffsettedPart.Move(unitPoint3);
						method_30(cAMShapeTool4.OffsettedPart, BevelCuttingType.Bottom, unitPoint3);
						cAMShapeTool4.Move(unitPoint3);
						cAMShapeTool4.OffsettedPart.UpdateMeasurementsAndLocation();
						cAMShapeTool4.UpdateMeasurementsAndLocation();
					}
					flag = false;
					break;
				}
			}
			if (flag)
			{
				result += unitPoint_3;
			}
			if (Math.Abs(unitPoint_3.X) < 0.001 && Math.Abs(unitPoint_3.Y) < 0.001)
			{
				break;
			}
		}
		list_9.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.UpdateMeasurements();
		});
		return result;
	}

	private void method_28(ref List<CAMShapeTool> list_9, UnitPoint unitPoint_3)
	{
		foreach (CAMShapeTool item in list_9)
		{
			item.OffsettedPart.Move(unitPoint_3);
			item.CAMShapeParam.ClosedShapeOuterLayer.Move(unitPoint_3);
			method_30(item.OffsettedPart, BevelCuttingType.Bottom, unitPoint_3);
			method_30(item.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom, unitPoint_3);
			item.OffsettedPart.UpdateMeasurementsAndLocation();
			item.UpdateMeasurementsAndLocation();
		}
	}

	private void method_29(ref List<CAMShapeTool> list_9, UnitPoint unitPoint_3)
	{
		foreach (CAMShapeTool item in list_9)
		{
			item.OffsettedPart.Move(unitPoint_3);
			item.Move(unitPoint_3);
			method_30(item.OffsettedPart, BevelCuttingType.Bottom, unitPoint_3);
			item.OffsettedPart.UpdateMeasurementsAndLocation();
			item.UpdateMeasurementsAndLocation();
		}
	}

	private void method_30(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, UnitPoint unitPoint_3)
	{
		if (closeShapeTool_0 != null && BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, bevelCuttingType_0))
		{
			switch (bevelCuttingType_0)
			{
			case BevelCuttingType.Top:
				closeShapeTool_0.TopBevelCloseShape.Move(unitPoint_3);
				closeShapeTool_0.TopBevelCloseShape.UpdateMeasurementsAndLocation();
				break;
			case BevelCuttingType.Bottom:
				closeShapeTool_0.BottomBevelCloseShape.Move(unitPoint_3);
				closeShapeTool_0.BottomBevelCloseShape.UpdateMeasurementsAndLocation();
				break;
			}
		}
	}

	[CompilerGenerated]
	private static bool smethod_9(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Id == WPFManualNesting.CurrentShape.Id;
	}

	[CompilerGenerated]
	private static bool smethod_10(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Id != WPFManualNesting.CurrentShape.Id;
	}

	[CompilerGenerated]
	private static void smethod_11(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateShapeLocation();
	}

	[CompilerGenerated]
	private static void smethod_12(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurements();
	}

	[CompilerGenerated]
	private static void smethod_13(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}

	[CompilerGenerated]
	private void method_31(DimensionToolV7 dimensionToolV7_0)
	{
		mCanvas.DataModel.DeleteObject(mCanvas.DataModel.DimensionLayer, dimensionToolV7_0);
	}

	[CompilerGenerated]
	private void method_32(DimensionToolV7 dimensionToolV7_0)
	{
		list_3.Remove(dimensionToolV7_0);
	}

	[CompilerGenerated]
	private static void smethod_14(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}

	[CompilerGenerated]
	private static void smethod_15(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}

	[CompilerGenerated]
	private void method_33(CAMShapeTool camshapeTool_0)
	{
		MoveExceptOuter(camshapeTool_0, ManualNestingMovingCamShapeData.Offset);
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private void method_34(CAMShapeTool camshapeTool_0)
	{
		MoveExceptOuter(camshapeTool_0, ManualNestingMovingCamShapeData.ShadowOffset);
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static IDrawObject smethod_16(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_17(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0;
	}

	[CompilerGenerated]
	private static string smethod_18(IDrawObject idrawObject_0)
	{
		if (!(idrawObject_0 is CAMShapeTool))
		{
			return idrawObject_0.Id;
		}
		return (idrawObject_0 as CAMShapeTool).UniqueID;
	}

	[CompilerGenerated]
	private static void smethod_19(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 is CAMShapeTool)
		{
			(idrawObject_0 as CAMShapeTool).UpdateMeasurementsAndLocation();
		}
		else if (idrawObject_0 is CloseShapeTool)
		{
			(idrawObject_0 as CloseShapeTool).UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private static bool smethod_20(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is CAMShapeTool;
	}

	[CompilerGenerated]
	private static PreparedDataShape smethod_21(CAMShapeTool camshapeTool_0)
	{
		return PrepareSideData(camshapeTool_0);
	}

	[CompilerGenerated]
	private static void smethod_22(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_23(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_24(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurements();
	}
}
