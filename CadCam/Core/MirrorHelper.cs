using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class MirrorHelper
{
	[CompilerGenerated]
	private sealed class Class2238
	{
		public double double_0;

		public CommonEnums.eFlipType eFlipType_0;

		public RectangleF rectangleF_0;

		public List<UsedPortionTool> list_0;

		public List<CAMShapeTool> list_1;

		public WPFCamCanvas camCanvas;

		public void method_0()
		{
			camCanvas.DataModel.UndoRedoBuffer.Clear();
			UnitPoint mirroredPoint = GetMirroredPoint(camCanvas.OriginPoint, double_0, eFlipType_0);
			camCanvas.UpdateOriginPoint(mirroredPoint);
			for (int i = 0; i < list_0.Count; i++)
			{
				UsedPortionTool usedPortionTool = list_0[i];
				if (usedPortionTool != null)
				{
					MirrorCloseShape(double_0, usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer, eFlipType_0);
					usedPortionTool.UpdateMeasurementsAndLocation();
				}
			}
			camCanvas.DataModel.InformerLayer.DeleteAll();
			camCanvas.DataModel.InformerLayer.AddObject(list_0.Cast<IDrawObject>().ToList());
			List<int> list = new List<int>();
			if (!list_1.IsNullOrEmpty())
			{
				LeadPoint leadPoint = camCanvas.ToolPath.FirstOrDefault();
				if (leadPoint != null && leadPoint is OriginLeadPoint)
				{
					OriginLeadPoint originLeadPoint = leadPoint.Clone() as OriginLeadPoint;
					originLeadPoint.ChangeOrigin(camCanvas.OriginPoint);
					LeadHelper.smethod_91(camCanvas, camCanvas.ToolPath, leadPoint, originLeadPoint, 0);
				}
				for (int j = 0; j < list_1.Count; j++)
				{
					CAMShapeTool cAMShapeTool = list_1[j];
					if (cAMShapeTool != null)
					{
						MirrorCamShape(double_0, eFlipType_0, cAMShapeTool);
					}
				}
				for (int k = 0; k < list_1.Count; k++)
				{
					CAMShapeTool cAMShapeTool2 = list_1[k];
					if (cAMShapeTool2 != null)
					{
						bool bool_;
						if ((bool_ = !list.Contains(cAMShapeTool2.CommoncutGroupId)) && cAMShapeTool2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !CutEdgeNotCutEdgeHelper.smethod_3(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer))
						{
							list.Add(cAMShapeTool2.CommoncutGroupId);
						}
						Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints = GetMirroredLeadPoints(eFlipType_0, cAMShapeTool2, list_1, camCanvas, double_0, bool_);
						if (mirroredLeadPoints.Item1 && !mirroredLeadPoints.Item2.IsNullOrEmpty())
						{
							LeadHelper.smethod_92(camCanvas, camCanvas.ToolPath, mirroredLeadPoints.Item2, bool_2: false);
						}
						else if (!list.Contains(cAMShapeTool2.CommoncutGroupId) || CutEdgeNotCutEdgeHelper.smethod_3(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer))
						{
							camCanvas.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool2);
						}
					}
				}
				camCanvas.DataModel.ActiveLayer.DeleteAll();
				camCanvas.DataModel.ActiveLayer.AddObject(list_1.Cast<IDrawObject>().ToList());
				camCanvas.ToolPath.UpdateToolPathDrawing();
			}
			if (!camCanvas.RemnantShapes.IsNullOrEmpty())
			{
				List<RemnantTool> list2 = camCanvas.RemnantShapes.ToList();
				for (int l = 0; l < list2.Count; l++)
				{
					RemnantTool remnantTool = list2[l];
					if (remnantTool != null)
					{
						MirrorDrawingObject(double_0, eFlipType_0, remnantTool);
						Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints2 = GetMirroredLeadPoints(eFlipType_0, remnantTool, camCanvas, double_0);
						if (mirroredLeadPoints2.Item1 && !mirroredLeadPoints2.Item2.IsNullOrEmpty())
						{
							LeadHelper.smethod_92(camCanvas, camCanvas.ToolPath, mirroredLeadPoints2.Item2, bool_2: false);
						}
						else
						{
							camCanvas.ToolPath.DeleteAllLeadsOfRemnantShape(remnantTool);
						}
					}
				}
			}
			if (!camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
			{
				List<TextMarkTool> list3 = camCanvas.RemanantMarkingTexts.ToList();
				UnitPoint unitPoint_ = RectangleHelper.RectangleCenterPoint(rectangleF_0);
				MirrorRemnantMarkText(double_0, eFlipType_0, list3, unitPoint_);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2239
	{
		public double double_0;

		public CommonEnums.eFlipType eFlipType_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
			if (closeShapeTool_0.TopBevelCloseShape != null)
			{
				MirrorCloseShape(double_0, closeShapeTool_0.TopBevelCloseShape, eFlipType_0);
			}
			if (closeShapeTool_0.BottomBevelCloseShape != null)
			{
				MirrorCloseShape(double_0, closeShapeTool_0.BottomBevelCloseShape, eFlipType_0);
			}
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2240
	{
		public List<CloseShapeTool> list_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			list_0.Add(closeShapeTool_0.Clone() as CloseShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class2241
	{
		public double double_0;

		public CommonEnums.eFlipType eFlipType_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
			if (closeShapeTool_0.TopBevelCloseShape != null)
			{
				MirrorCloseShape(double_0, closeShapeTool_0.TopBevelCloseShape, eFlipType_0);
			}
			if (closeShapeTool_0.BottomBevelCloseShape != null)
			{
				MirrorCloseShape(double_0, closeShapeTool_0.BottomBevelCloseShape, eFlipType_0);
			}
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2242
	{
		public List<CloseShapeTool> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Add(idrawObject_0.Clone() as CloseShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class2243
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.UniqueID != camshapeTool_0.UniqueID;
		}

		public bool method_1(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.OriginalDrawObject != null)
			{
				return leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id;
			}
			return false;
		}

		public bool method_2(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.OriginalDrawObject != null)
			{
				return leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2244
	{
		public Class2243 class2243_0;

		public CloseShapeTool closeShapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			return leadPoint_0.OriginalDrawObject == closeShapeTool_0;
		}

		public bool method_1(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.OriginalDrawObject != null)
			{
				return leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id;
			}
			return false;
		}

		public bool method_2(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.OriginalDrawObject != null)
			{
				return leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2245
	{
		private sealed class Class2246
		{
			public Class2245 class2245_0;

			public Class2244 class2244_0;

			public Class2243 class2243_0;

			public IDrawObject idrawObject_0;

			public bool method_0(IDrawObject idrawObject_1)
			{
				return idrawObject_1.Id == idrawObject_0.Id;
			}
		}

		public Class2244 class2244_0;

		public Class2243 class2243_0;

		public CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			Class2244 class2244_0 = this.class2244_0;
			Class2243 class2243_0 = this.class2243_0;
			return cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints[0].DrawObjects.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class2247
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.UniqueID != camshapeTool_0.UniqueID;
		}

		public bool method_1(LeadPoint leadPoint_0)
		{
			return leadPoint_0.OriginalDrawObject == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
		}

		public bool method_2(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.OriginalDrawObject != null)
			{
				return leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id;
			}
			return false;
		}

		public bool method_3(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.OriginalDrawObject != null)
			{
				return leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2248
	{
		public Class2247 class2247_0;

		public CloseShapeTool closeShapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			return leadPoint_0.OriginalDrawObject == closeShapeTool_0;
		}

		public bool method_1(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.OriginalDrawObject != null)
			{
				return leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id;
			}
			return false;
		}

		public bool method_2(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.OriginalDrawObject != null)
			{
				return leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_0;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, string> func_2;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_1;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_2;

	[CompilerGenerated]
	private static Action<IDrawObject> action_3;

	[CompilerGenerated]
	private static Action<CutEdgeNotCutEdgeLeadPoint> action_4;

	public static void MirrorWholeSheet(CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0, List<UsedPortionTool> list_0, List<CAMShapeTool> list_1, WPFCamCanvas wpfcamCanvas_0)
	{
		double double_0 = GetAxisForFlip(eFlipType_0, rectangleF_0);
		string fileName = SheetHelper.GetFileName();
		SheetHelper.SaveSheet(wpfcamCanvas_0, fileName);
		wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.Clear();
			UnitPoint mirroredPoint = GetMirroredPoint(wpfcamCanvas_0.OriginPoint, double_0, eFlipType_0);
			wpfcamCanvas_0.UpdateOriginPoint(mirroredPoint);
			for (int i = 0; i < list_0.Count; i++)
			{
				UsedPortionTool usedPortionTool = list_0[i];
				if (usedPortionTool != null)
				{
					MirrorCloseShape(double_0, usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer, eFlipType_0);
					usedPortionTool.UpdateMeasurementsAndLocation();
				}
			}
			wpfcamCanvas_0.DataModel.InformerLayer.DeleteAll();
			wpfcamCanvas_0.DataModel.InformerLayer.AddObject(list_0.Cast<IDrawObject>().ToList());
			List<int> list = new List<int>();
			if (!list_1.IsNullOrEmpty())
			{
				LeadPoint leadPoint = wpfcamCanvas_0.ToolPath.FirstOrDefault();
				if (leadPoint != null && leadPoint is OriginLeadPoint)
				{
					OriginLeadPoint originLeadPoint = leadPoint.Clone() as OriginLeadPoint;
					originLeadPoint.ChangeOrigin(wpfcamCanvas_0.OriginPoint);
					LeadHelper.smethod_91(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, leadPoint, originLeadPoint, 0);
				}
				for (int j = 0; j < list_1.Count; j++)
				{
					CAMShapeTool cAMShapeTool = list_1[j];
					if (cAMShapeTool != null)
					{
						MirrorCamShape(double_0, eFlipType_0, cAMShapeTool);
					}
				}
				for (int k = 0; k < list_1.Count; k++)
				{
					CAMShapeTool cAMShapeTool2 = list_1[k];
					if (cAMShapeTool2 != null)
					{
						bool bool_;
						if ((bool_ = !list.Contains(cAMShapeTool2.CommoncutGroupId)) && cAMShapeTool2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !CutEdgeNotCutEdgeHelper.smethod_3(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer))
						{
							list.Add(cAMShapeTool2.CommoncutGroupId);
						}
						Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints = GetMirroredLeadPoints(eFlipType_0, cAMShapeTool2, list_1, wpfcamCanvas_0, double_0, bool_);
						if (mirroredLeadPoints.Item1 && !mirroredLeadPoints.Item2.IsNullOrEmpty())
						{
							LeadHelper.smethod_92(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, mirroredLeadPoints.Item2, bool_2: false);
						}
						else if (!list.Contains(cAMShapeTool2.CommoncutGroupId) || CutEdgeNotCutEdgeHelper.smethod_3(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer))
						{
							wpfcamCanvas_0.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool2);
						}
					}
				}
				wpfcamCanvas_0.DataModel.ActiveLayer.DeleteAll();
				wpfcamCanvas_0.DataModel.ActiveLayer.AddObject(list_1.Cast<IDrawObject>().ToList());
				wpfcamCanvas_0.ToolPath.UpdateToolPathDrawing();
			}
			if (!wpfcamCanvas_0.RemnantShapes.IsNullOrEmpty())
			{
				List<RemnantTool> list2 = wpfcamCanvas_0.RemnantShapes.ToList();
				for (int l = 0; l < list2.Count; l++)
				{
					RemnantTool remnantTool = list2[l];
					if (remnantTool != null)
					{
						MirrorDrawingObject(double_0, eFlipType_0, remnantTool);
						Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints2 = GetMirroredLeadPoints(eFlipType_0, remnantTool, wpfcamCanvas_0, double_0);
						if (mirroredLeadPoints2.Item1 && !mirroredLeadPoints2.Item2.IsNullOrEmpty())
						{
							LeadHelper.smethod_92(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, mirroredLeadPoints2.Item2, bool_2: false);
						}
						else
						{
							wpfcamCanvas_0.ToolPath.DeleteAllLeadsOfRemnantShape(remnantTool);
						}
					}
				}
			}
			if (!wpfcamCanvas_0.RemanantMarkingTexts.IsNullOrEmpty())
			{
				List<TextMarkTool> list_2 = wpfcamCanvas_0.RemanantMarkingTexts.ToList();
				UnitPoint unitPoint_ = RectangleHelper.RectangleCenterPoint(rectangleF_0);
				MirrorRemnantMarkText(double_0, eFlipType_0, list_2, unitPoint_);
			}
		});
		wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoWholeSheet(fileName));
	}

	public static void MirrorCamShapes(List<CAMShapeTool> list_0, CommonEnums.eFlipType eFlipType_0)
	{
		list_0.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0?.UpdateMeasurementsAndLocation();
		});
		RectangleF rectangleF_ = list_0[0].GetBoundingRectWOThreshold();
		for (int num = 1; num < list_0.Count; num++)
		{
			rectangleF_ = RectangleF.Union(rectangleF_, list_0[num].GetBoundingRectWOThreshold());
		}
		MirrorCamShapes(list_0, eFlipType_0, rectangleF_);
	}

	public static void MirrorCamShapes(List<CAMShapeTool> list_0, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
	{
		double axisForFlip = GetAxisForFlip(eFlipType_0, rectangleF_0);
		foreach (CAMShapeTool item in list_0)
		{
			if (eFlipType_0 == CommonEnums.eFlipType.XFlip)
			{
				MirrorCamShape(axisForFlip, eFlipType_0, item);
			}
			else
			{
				MirrorCamShapeV2(axisForFlip, eFlipType_0, item);
			}
		}
	}

	public static void MirrorCamShape(double double_0, CommonEnums.eFlipType eFlipType_0, CAMShapeTool camshapeTool_0)
	{
		if (camshapeTool_0 == null)
		{
			return;
		}
		camshapeTool_0.UpdateMeasurementsAndLocation();
		MirrorCloseShape(double_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, eFlipType_0);
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
		{
			MirrorCloseShape(double_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, eFlipType_0);
		}
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
		{
			MirrorCloseShape(double_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, eFlipType_0);
		}
		camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
			if (closeShapeTool_0.TopBevelCloseShape != null)
			{
				MirrorCloseShape(double_0, closeShapeTool_0.TopBevelCloseShape, eFlipType_0);
			}
			if (closeShapeTool_0.BottomBevelCloseShape != null)
			{
				MirrorCloseShape(double_0, closeShapeTool_0.BottomBevelCloseShape, eFlipType_0);
			}
		});
		camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
		});
		camshapeTool_0.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
		});
		MirrorDrawingObjects(double_0, camshapeTool_0.CAMShapeParam.CommonCutObjects, eFlipType_0);
		if (!camshapeTool_0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			camshapeTool_0.CAMShapeParam.ConnectionDataContainer.Mirror(double_0, eFlipType_0);
		}
		camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.InvalidateContourRegion();
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	public static void MirrorRemnantMarkText(double double_0, CommonEnums.eFlipType eFlipType_0, List<TextMarkTool> list_0, UnitPoint unitPoint_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		foreach (TextMarkTool item in list_0)
		{
			if (eFlipType_0 == CommonEnums.eFlipType.YFlip)
			{
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(item.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
				UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
				List<CloseShapeTool> list_1 = new List<CloseShapeTool>();
				item.TextMarkToolParam.TextMarkCloseShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					list_1.Add(closeShapeTool_0.Clone() as CloseShapeTool);
				});
				foreach (CloseShapeTool item2 in list_1)
				{
					MirrorCloseShape(double_0, item2, eFlipType_0);
					item2.UpdateMeasurementsAndLocation();
				}
				RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list_1.Cast<IDrawObject>().ToList());
				UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
				UnitPoint offSet = unitPoint2 - unitPoint;
				foreach (CloseShapeTool textMarkCloseShape in item.TextMarkToolParam.TextMarkCloseShapes)
				{
					MirrorCloseShapeForHorizontal(textMarkCloseShape, unitPoint);
					textMarkCloseShape.Move(offSet);
					textMarkCloseShape.UpdateMeasurementsAndLocation();
				}
				continue;
			}
			foreach (CloseShapeTool textMarkCloseShape2 in item.TextMarkToolParam.TextMarkCloseShapes)
			{
				MirrorCloseShape(double_0, textMarkCloseShape2, eFlipType_0);
				textMarkCloseShape2.UpdateMeasurementsAndLocation();
			}
		}
	}

	public static void MirrorCamShapeV2(double double_0, CommonEnums.eFlipType eFlipType_0, CAMShapeTool camshapeTool_0)
	{
		if (camshapeTool_0 == null)
		{
			return;
		}
		camshapeTool_0.UpdateMeasurementsAndLocation();
		MirrorCloseShape(double_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, eFlipType_0);
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
		{
			MirrorCloseShape(double_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, eFlipType_0);
		}
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
		{
			MirrorCloseShape(double_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, eFlipType_0);
		}
		camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
			if (closeShapeTool_0.TopBevelCloseShape != null)
			{
				MirrorCloseShape(double_0, closeShapeTool_0.TopBevelCloseShape, eFlipType_0);
			}
			if (closeShapeTool_0.BottomBevelCloseShape != null)
			{
				MirrorCloseShape(double_0, closeShapeTool_0.BottomBevelCloseShape, eFlipType_0);
			}
		});
		List<CloseShapeTool> list = camshapeTool_0.CAMShapeParam.MarkingShapes.Where((CloseShapeTool closeShapeTool_0) => string.IsNullOrEmpty(closeShapeTool_0.MarkingGroupId)).ToList();
		list.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
		});
		smethod_0(camshapeTool_0, double_0, eFlipType_0);
		camshapeTool_0.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			MirrorCloseShape(double_0, closeShapeTool_0, eFlipType_0);
		});
		MirrorDrawingObjects(double_0, camshapeTool_0.CAMShapeParam.CommonCutObjects, eFlipType_0);
		if (!camshapeTool_0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			camshapeTool_0.CAMShapeParam.ConnectionDataContainer.Mirror(double_0, eFlipType_0);
		}
		camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.InvalidateContourRegion();
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	private static void smethod_0(CAMShapeTool camshapeTool_0, double double_0, CommonEnums.eFlipType eFlipType_0)
	{
		try
		{
			IEnumerable<IGrouping<string, IDrawObject>> enumerable = from IDrawObject idrawObject_0 in camshapeTool_0.CAMShapeParam.MarkingShapes
				where !string.IsNullOrEmpty(idrawObject_0.MarkingGroupId)
				group idrawObject_0 by idrawObject_0.MarkingGroupId;
			if (enumerable.IsNullOrEmpty())
			{
				return;
			}
			foreach (IGrouping<string, IDrawObject> item in enumerable)
			{
				List<IDrawObject> list = item.ToList();
				if (list.IsNullOrEmpty())
				{
					continue;
				}
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
				UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
				List<CloseShapeTool> list_0 = new List<CloseShapeTool>();
				list.ForEach((IDrawObject idrawObject_0) =>
				{
					list_0.Add(idrawObject_0.Clone() as CloseShapeTool);
				});
				foreach (CloseShapeTool item2 in list_0)
				{
					MirrorCloseShape(double_0, item2, eFlipType_0);
					item2.UpdateMeasurementsAndLocation();
				}
				RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list_0.Cast<IDrawObject>().ToList());
				UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
				UnitPoint offSet = unitPoint2 - unitPoint;
				foreach (CloseShapeTool item3 in list.Cast<CloseShapeTool>().ToList())
				{
					if (eFlipType_0 != CommonEnums.eFlipType.XFlip)
					{
						MirrorCloseShapeForHorizontal(item3, unitPoint);
					}
					item3.Move(offSet);
					item3.UpdateMeasurementsAndLocation();
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public static void MirrorCloseShapes(List<CloseShapeTool> list_0, CommonEnums.eFlipType eFlipType_0)
	{
		list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0?.UpdateMeasurementsAndLocation();
		});
		RectangleF rectangleF_ = list_0[0].GetBoundingRectWOThreshold();
		for (int num = 1; num < list_0.Count; num++)
		{
			rectangleF_ = RectangleF.Union(rectangleF_, list_0[num].GetBoundingRectWOThreshold());
		}
		MirrorCloseShapes(list_0, eFlipType_0, rectangleF_);
	}

	public static void MirrorCloseShapes(List<CloseShapeTool> list_0, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
	{
		list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0?.UpdateMeasurementsAndLocation();
		});
		double axisForFlip = GetAxisForFlip(eFlipType_0, rectangleF_0);
		foreach (CloseShapeTool item in list_0)
		{
			CloseShapeTool closeShapeTool = item;
			MirrorCloseShape(axisForFlip, closeShapeTool, eFlipType_0);
			closeShapeTool.InvalidateContourRegion();
		}
	}

	public static void MirrorCloseShape(double double_0, CloseShapeTool closeShapeTool_0, CommonEnums.eFlipType eFlipType_0)
	{
		MirrorDrawingObjects(double_0, closeShapeTool_0.CloseShapeParam.DrawingObjects, eFlipType_0);
		closeShapeTool_0.ForceUpdate();
	}

	public static void MirrorCloseShapeForHorizontal(CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0)
	{
		MirrorDrawingObjectsForHorizontal(closeShapeTool_0.CloseShapeParam.DrawingObjects, unitPoint_0);
		closeShapeTool_0.ForceUpdate();
	}

	public static void MirrorDrawingObjects(List<IDrawObject> list_0, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
	{
		double axisForFlip = GetAxisForFlip(eFlipType_0, rectangleF_0);
		MirrorDrawingObjects(axisForFlip, list_0, eFlipType_0);
	}

	public static void MirrorDrawingObjects(double double_0, List<IDrawObject> list_0, CommonEnums.eFlipType eFlipType_0)
	{
		foreach (IDrawObject item in list_0)
		{
			MirrorDrawingObject(double_0, eFlipType_0, item);
		}
	}

	public static void MirrorDrawingObjectsForHorizontal(List<IDrawObject> list_0, UnitPoint unitPoint_0)
	{
		WPFCommandHelper.HandleFlipForCADV2(list_0, unitPoint_0);
	}

	public static void MirrorDrawingObject(double double_0, CommonEnums.eFlipType eFlipType_0, IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return;
		}
		if (idrawObject_0 is JoinTool)
		{
			if (idrawObject_0 is JoinTool { JointToolParameter: not null } joinTool && !joinTool.JointToolParameter.DrawingObjects.IsNullOrEmpty())
			{
				for (int i = 0; i < joinTool.JointToolParameter.DrawingObjects.Count; i++)
				{
					MirrorDrawingObject(double_0, eFlipType_0, joinTool.JointToolParameter.DrawingObjects[i]);
				}
			}
		}
		else if (idrawObject_0 is InsertTool)
		{
			if (idrawObject_0 is InsertTool { InsertParam: not null } insertTool && !insertTool.InsertParam.InsertObjects.IsNullOrEmpty())
			{
				for (int j = 0; j < insertTool.InsertParam.InsertObjects.Count; j++)
				{
					MirrorDrawingObject(double_0, eFlipType_0, insertTool.InsertParam.InsertObjects[j]);
				}
			}
		}
		else if (idrawObject_0 is ArcTool)
		{
			UnitPoint[] array = idrawObject_0.ShapeParam.Points;
			UnitPoint[] array2 = new UnitPoint[array.Length];
			ArcTool arcTool = idrawObject_0 as ArcTool;
			if (arcTool.ArcParam.ClockWise)
			{
				array = array.Reverse().ToArray();
			}
			for (int k = 0; k < array.Length; k++)
			{
				UnitPoint unitPoint = default;
				unitPoint = ((eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(array[k].XWhole, double_0) : new UnitPoint(double_0, array[k].YWhole));
				ref UnitPoint reference = ref array2[array.Length - k - 1];
				reference = PointHelper.GetRotatedPoint(array[k], unitPoint, 180.0);
			}
			idrawObject_0.ShapeParam.Points = array2;
		}
		else
		{
			UnitPoint[] points = idrawObject_0.ShapeParam.Points;
			UnitPoint[] array3 = new UnitPoint[points.Length];
			for (int l = 0; l < points.Length; l++)
			{
				UnitPoint unitPoint2 = default;
				unitPoint2 = ((eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points[l].XWhole, double_0) : new UnitPoint(double_0, points[l].YWhole));
				ref UnitPoint reference2 = ref array3[l];
				reference2 = PointHelper.GetRotatedPoint(points[l], unitPoint2, 180.0);
			}
			idrawObject_0.ShapeParam.Points = array3;
		}
	}

	public static List<UnitPoint> MirrorPoints(List<UnitPoint> list_0, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
	{
		double axisForFlip = GetAxisForFlip(eFlipType_0, rectangleF_0);
		UnitPoint[] array = new UnitPoint[list_0.Count];
		for (int i = 0; i < list_0.Count; i++)
		{
			UnitPoint unitPoint_ = default;
			unitPoint_ = ((eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(list_0[i].XWhole, axisForFlip) : new UnitPoint(axisForFlip, list_0[i].YWhole));
			ref UnitPoint reference = ref array[i];
			reference = PointHelper.GetRotatedPoint(list_0[i], unitPoint_, 180.0);
		}
		return array.ToList();
	}

	public static UnitPoint MirrorPoint(UnitPoint unitPoint_0, CommonEnums.eFlipType eFlipType_0, double double_0)
	{
		UnitPoint unitPoint = default;
		return PointHelper.GetRotatedPoint(unitPoint_1: (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(unitPoint_0.XWhole, double_0) : new UnitPoint(double_0, unitPoint_0.YWhole), unitPoint_0: unitPoint_0, double_0: 180.0);
	}

	public static double GetAxisForFlip(CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
	{
		PointF location = rectangleF_0.Location;
		double num = 0.0;
		if (eFlipType_0 == CommonEnums.eFlipType.XFlip)
		{
			return LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + rectangleF_0.Width, location.Y)).X;
		}
		return LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + rectangleF_0.Height)).Y;
	}

	public static Tuple<bool, Dictionary<int, LeadPoint>> GetMirroredLeadPoints(CommonEnums.eFlipType eFlipType_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, WPFCamCanvas wpfcamCanvas_0, double double_0 = -1.0, bool bool_0 = true)
	{
		Dictionary<int, LeadPoint> dictionary = new Dictionary<int, LeadPoint>();
		Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		if (toolPath.Count < 2)
		{
			return Tuple.Create(item1: true, dictionary);
		}
		Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
		list_0 = list_0.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
		bool bool_1 = true;
		int num = -1;
		List<LeadPoint> list = toolPath.FindAllLeadPoint(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
		foreach (LeadPoint item in list)
		{
			num = toolPath.IndexOf(item);
			LeadPoint leadPoint = null;
			if (num != -1)
			{
				leadPoint = toolPath[num];
			}
			if (leadPoint != null && leadPoint is LastCutCloseShapeLeadPoint)
			{
				LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_ = leadPoint as LastCutCloseShapeLeadPoint;
				LeadPoint leadPoint2 = LastCutCloseShapeLeadPoint.MirrorLastCutCloseShapeLeadPoints(camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, ShapeHelper.CloneCloseShapeWithSameId(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_0: true), configurationSettings, bool_0: false, list_0, lastCutCloseShapeLeadPoint_);
				if (leadPoint2 == null)
				{
					return result;
				}
				leadPoint2.SetLeadObject();
				dictionary.Add(num, leadPoint2);
			}
			else if (leadPoint != null && leadPoint is MicroJointCloseShapeLeadPoint)
			{
				LeadPoint leadPoint3 = MicroJointCloseShapeLeadPoint.MirrorMicrojointLeadPoints(camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, configurationSettings, bool_0: false, list_0);
				if (leadPoint3 == null)
				{
					return result;
				}
				LeadHelper.smethod_126(leadPoint, leadPoint3);
				leadPoint3.SetLeadObject();
				if (!dictionary.ContainsKey(num))
				{
					dictionary.Add(num, leadPoint3);
				}
			}
			else if (leadPoint != null && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
			{
				CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_ = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
				LeadPoint leadPoint4 = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, ShapeHelper.CloneCloseShapeWithSameId(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_0: true), configurationSettings, bool_0: false, list_0, cutEdgeNotCutEdgeCloseShapeLeadPoint_);
				if (leadPoint4 == null)
				{
					return result;
				}
				leadPoint4.SetLeadObject();
				if (!dictionary.ContainsKey(num))
				{
					dictionary.Add(num, leadPoint4);
				}
			}
			else if (leadPoint != null && leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
			{
				if (bool_0)
				{
					AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
					UnitPoint liloPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[0].LiloPointOnShape;
					if (autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)
					{
						liloPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LiloPointOnShape;
					}
					liloPointOnShape = GetMirroredPoint(liloPointOnShape, double_0, eFlipType_0);
					LeadHelper.MirrorLeadPoint(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0, liloPointOnShape, wpfcamCanvas_0, bool_2: false, ref bool_1);
				}
			}
			else
			{
				if (leadPoint == null)
				{
					continue;
				}
				if (LeadPoint.smethod_4(leadPoint) && leadPoint is OuterCloseShapeLeadPoint)
				{
					LeadPoint leadPoint5 = OuterCloseShapeLeadPoint.MirrorOuterCloseShapeLeadPoint(camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, configurationSettings, list_0);
					if (leadPoint5 != null)
					{
						leadPoint5.SetLeadObject();
						dictionary.Add(num, leadPoint5);
						continue;
					}
					return result;
				}
				UnitPoint mirroredPoint = GetMirroredPoint(leadPoint.LiloPointOnShape, double_0, eFlipType_0);
				LeadPointValidityInput leadPointValidityInput_ = new LeadPointValidityInput(bool_1);
				double num2 = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
				if (num2 > 3.0)
				{
					num2 = 3.0;
				}
				LeadPoint leadPoint6 = LeadHelper.smethod_6(leadPoint, camshapeTool_0, mirroredPoint, toolPath, num2, bool_2: false, list_0, leadPointValidityInput_);
				if (leadPoint6 == null)
				{
					return result;
				}
				leadPoint6.SetLeadObject();
				dictionary.Add(num, leadPoint6);
			}
		}
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
		{
			num = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id);
			if (num != -1)
			{
				BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_ = toolPath[num] as BevelCloseShapeLeadPoint;
				LeadPoint leadPoint7 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Top, camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, configurationSettings, bool_0: false, list_0, bevelCloseShapeLeadPoint_);
				if (leadPoint7 == null)
				{
					return result;
				}
				leadPoint7.SetLeadObject();
				if (!dictionary.ContainsKey(num))
				{
					dictionary.Add(num, leadPoint7);
				}
			}
		}
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
		{
			num = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id);
			if (num != -1)
			{
				BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_2 = toolPath[num] as BevelCloseShapeLeadPoint;
				LeadPoint leadPoint8 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Bottom, camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, configurationSettings, bool_0: false, list_0, bevelCloseShapeLeadPoint_2);
				if (leadPoint8 == null)
				{
					return result;
				}
				leadPoint8.SetLeadObject();
				if (!dictionary.ContainsKey(num))
				{
					dictionary.Add(num, leadPoint8);
				}
			}
		}
		foreach (CloseShapeTool closeShapeTool_0 in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
		{
			bool pipeZeroLeadInOut = configurationSettings.PipeZeroLeadInOut;
			list.Clear();
			list = toolPath.FindAllLeadPoint(closeShapeTool_0);
			foreach (LeadPoint item2 in list)
			{
				LeadPoint leadPoint9 = null;
				bool flag = false;
				if (item2.FlyCutData != null)
				{
					configurationSettings.PipeZeroLeadInOut = true;
					flag = true;
					num = FindIndexForFlyCutCommand(toolPath, item2);
				}
				else
				{
					num = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject == closeShapeTool_0);
				}
				if (num != -1)
				{
					leadPoint9 = toolPath[num];
				}
				if (leadPoint9 != null && leadPoint9 is LastCutCloseShapeLeadPoint)
				{
					LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_2 = leadPoint9 as LastCutCloseShapeLeadPoint;
					LeadPoint leadPoint10 = LastCutCloseShapeLeadPoint.MirrorLastCutCloseShapeLeadPoints(camshapeTool_0, closeShapeTool_0, ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true), configurationSettings, bool_0: true, new List<CAMShapeTool>(), lastCutCloseShapeLeadPoint_2);
					if (leadPoint10 == null)
					{
						return result;
					}
					leadPoint10.SetLeadObject();
					if (!dictionary.ContainsKey(num))
					{
						dictionary.Add(num, leadPoint10);
					}
				}
				else if (leadPoint9 != null && leadPoint9 is MicroJointCloseShapeLeadPoint)
				{
					LeadPoint leadPoint11 = MicroJointCloseShapeLeadPoint.MirrorMicrojointLeadPoints(camshapeTool_0, closeShapeTool_0, configurationSettings, bool_0: true, new List<CAMShapeTool>());
					if (leadPoint11 == null)
					{
						return result;
					}
					LeadHelper.smethod_126(leadPoint9, leadPoint11);
					leadPoint11.SetLeadObject();
					if (!dictionary.ContainsKey(num))
					{
						dictionary.Add(num, leadPoint11);
					}
				}
				else if (leadPoint9 != null && leadPoint9 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
				{
					CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_2 = leadPoint9 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
					LeadPoint leadPoint12 = null;
					if (!flag)
					{
						leadPoint12 = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camshapeTool_0, closeShapeTool_0, ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true), configurationSettings, bool_0: true, list_0, cutEdgeNotCutEdgeCloseShapeLeadPoint_2);
					}
					else
					{
						foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
						{
							drawingObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
						}
						List<IDrawObject> list2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => cutEdgeNotCutEdgeCloseShapeLeadPoint_2.CutEdgeNotCutEdgeLeadPoints[0].DrawObjects.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id)).ToList();
						list2.ForEach((IDrawObject idrawObject_0) =>
						{
							idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
						});
						CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(bool_0: true, list2);
						closeShapeTool.IsOuterShape = closeShapeTool_0.IsOuterShape;
						leadPoint12 = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camshapeTool_0, closeShapeTool_0, closeShapeTool_0, configurationSettings, bool_0: true, list_0, cutEdgeNotCutEdgeCloseShapeLeadPoint_2);
						foreach (IDrawObject drawingObject2 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
						{
							drawingObject2.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
						}
						configurationSettings.PipeZeroLeadInOut = pipeZeroLeadInOut;
						if (leadPoint12 != null)
						{
							leadPoint12.FlyCutData = new FlyCutData
							{
								HasLeadGeneratedByFlyCut = true
							};
							if (!(leadPoint12 as CutEdgeNotCutEdgeCloseShapeLeadPoint).CutEdgeNotCutEdgeLeadPoints.IsNullOrEmpty())
							{
								(leadPoint12 as CutEdgeNotCutEdgeCloseShapeLeadPoint).CutEdgeNotCutEdgeLeadPoints.ForEach((CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0) =>
								{
									cutEdgeNotCutEdgeLeadPoint_0.FlyCutData = new FlyCutData
									{
										HasLeadGeneratedByFlyCut = true
									};
								});
							}
						}
					}
					if (leadPoint12 == null)
					{
						return result;
					}
					leadPoint12.SetLeadObject();
					if (!dictionary.ContainsKey(num))
					{
						dictionary.Add(num, leadPoint12);
					}
				}
				else if (leadPoint9 != null)
				{
					UnitPoint mirroredPoint2 = GetMirroredPoint(leadPoint9.LiloPointOnShape, double_0, eFlipType_0);
					LeadPointValidityInput leadPointValidityInput_2 = new LeadPointValidityInput(bool_1);
					double num3 = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
					if (num3 > 3.0)
					{
						num3 = 3.0;
					}
					LeadPoint leadPoint13 = LeadHelper.smethod_6(leadPoint9, camshapeTool_0, mirroredPoint2, toolPath, num3, bool_2: true, new List<CAMShapeTool>(), leadPointValidityInput_2);
					if (leadPoint13 == null)
					{
						return result;
					}
					leadPoint13.SetLeadObject();
					if (!dictionary.ContainsKey(num))
					{
						dictionary.Add(num, leadPoint13);
					}
				}
				if (closeShapeTool_0.TopBevelCloseShape != null)
				{
					num = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id);
					if (num != -1)
					{
						BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_3 = toolPath[num] as BevelCloseShapeLeadPoint;
						LeadPoint leadPoint14 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Top, camshapeTool_0, closeShapeTool_0, closeShapeTool_0.TopBevelCloseShape, configurationSettings, bool_0: true, new List<CAMShapeTool>(), bevelCloseShapeLeadPoint_3);
						if (leadPoint14 == null)
						{
							return result;
						}
						leadPoint14.SetLeadObject();
						if (!dictionary.ContainsKey(num))
						{
							dictionary.Add(num, leadPoint14);
						}
					}
				}
				if (closeShapeTool_0.BottomBevelCloseShape == null)
				{
					continue;
				}
				num = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id);
				if (num != -1)
				{
					BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_4 = toolPath[num] as BevelCloseShapeLeadPoint;
					LeadPoint leadPoint15 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Bottom, camshapeTool_0, closeShapeTool_0, closeShapeTool_0.BottomBevelCloseShape, configurationSettings, bool_0: true, new List<CAMShapeTool>(), bevelCloseShapeLeadPoint_4);
					if (leadPoint15 == null)
					{
						return result;
					}
					leadPoint15.SetLeadObject();
					if (!dictionary.ContainsKey(num))
					{
						dictionary.Add(num, leadPoint15);
					}
				}
			}
		}
		foreach (CloseShapeTool markingShape in camshapeTool_0.CAMShapeParam.MarkingShapes)
		{
			LeadPoint leadPoint16 = toolPath.FindLeadPoint(markingShape);
			if (leadPoint16 != null)
			{
				LeadPoint leadPoint17 = leadPoint16.Clone() as LeadPoint;
				leadPoint17.Mirror(double_0, eFlipType_0);
				if (!dictionary.ContainsKey(toolPath.IndexOf(leadPoint16)))
				{
					dictionary.Add(toolPath.IndexOf(leadPoint16), leadPoint17);
				}
			}
		}
		foreach (CloseShapeTool openShape in camshapeTool_0.CAMShapeParam.OpenShapes)
		{
			LeadPoint leadPoint18 = toolPath.FindLeadPoint(openShape);
			if (leadPoint18 != null)
			{
				LeadPoint leadPoint19 = leadPoint18.Clone() as LeadPoint;
				leadPoint19.Mirror(double_0, eFlipType_0);
				dictionary.Add(toolPath.IndexOf(leadPoint18), leadPoint19);
			}
		}
		return Tuple.Create(item1: true, dictionary);
	}

	public static int FindIndexForFlyCutCommand(ToolPath toolPath_0, LeadPoint leadPoint_0)
	{
		for (int i = 0; i < toolPath_0.Count; i++)
		{
			LeadPoint leadPoint = toolPath_0[i];
			if (leadPoint_0 != leadPoint || !(leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint))
			{
				continue;
			}
			CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
			CloseShapeTool closeShapeTool = cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool;
			foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
			{
				IDrawObject drawObject = cutEdgeNotCutEdgeLeadPoint.DrawObjects[0];
				foreach (IDrawObject drawingObject in closeShapeTool.CloseShapeParam.DrawingObjects)
				{
					if (drawingObject.Id == drawObject.Id)
					{
						return toolPath_0.IndexOf(leadPoint);
					}
				}
			}
		}
		return -1;
	}

	public static Tuple<bool, Dictionary<int, LeadPoint>> GetMirroredLeadPoints_back05Jun2018(CommonEnums.eFlipType eFlipType_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, WPFCamCanvas wpfcamCanvas_0, double double_0 = -1.0, bool bool_0 = true)
	{
		Dictionary<int, LeadPoint> dictionary = new Dictionary<int, LeadPoint>();
		Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		if (toolPath.Count < 2)
		{
			return Tuple.Create(item1: true, dictionary);
		}
		Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
		list_0 = list_0.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
		bool bool_1 = true;
		int num = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
		LeadPoint leadPoint = null;
		if (num != -1)
		{
			leadPoint = toolPath[num];
		}
		if (leadPoint != null && leadPoint is LastCutCloseShapeLeadPoint)
		{
			LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_ = leadPoint as LastCutCloseShapeLeadPoint;
			LeadPoint leadPoint2 = LastCutCloseShapeLeadPoint.MirrorLastCutCloseShapeLeadPoints(camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, ShapeHelper.CloneCloseShapeWithSameId(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_0: true), configurationSettings, bool_0: false, list_0, lastCutCloseShapeLeadPoint_);
			if (leadPoint2 == null)
			{
				return result;
			}
			leadPoint2.SetLeadObject();
			dictionary.Add(num, leadPoint2);
		}
		else if (leadPoint != null && leadPoint is MicroJointCloseShapeLeadPoint)
		{
			LeadPoint leadPoint3 = MicroJointCloseShapeLeadPoint.MirrorMicrojointLeadPoints(camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, configurationSettings, bool_0: false, list_0);
			if (leadPoint3 == null)
			{
				return result;
			}
			LeadHelper.smethod_126(leadPoint, leadPoint3);
			leadPoint3.SetLeadObject();
			dictionary.Add(num, leadPoint3);
		}
		else if (leadPoint != null && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
		{
			CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_ = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
			LeadPoint leadPoint4 = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, ShapeHelper.CloneCloseShapeWithSameId(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_0: true), configurationSettings, bool_0: false, list_0, cutEdgeNotCutEdgeCloseShapeLeadPoint_);
			if (leadPoint4 == null)
			{
				return result;
			}
			leadPoint4.SetLeadObject();
			dictionary.Add(num, leadPoint4);
		}
		else if (leadPoint != null && leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
		{
			if (bool_0)
			{
				AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
				UnitPoint liloPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[0].LiloPointOnShape;
				if (autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)
				{
					liloPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LiloPointOnShape;
				}
				liloPointOnShape = GetMirroredPoint(liloPointOnShape, double_0, eFlipType_0);
				LeadHelper.MirrorLeadPoint(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0, liloPointOnShape, wpfcamCanvas_0, bool_2: false, ref bool_1);
			}
		}
		else if (leadPoint != null)
		{
			if (LeadPoint.smethod_4(leadPoint) && leadPoint is OuterCloseShapeLeadPoint)
			{
				LeadPoint leadPoint5 = OuterCloseShapeLeadPoint.MirrorOuterCloseShapeLeadPoint(camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, configurationSettings, list_0);
				if (leadPoint5 == null)
				{
					return result;
				}
				leadPoint5.SetLeadObject();
				dictionary.Add(num, leadPoint5);
			}
			else
			{
				UnitPoint mirroredPoint = GetMirroredPoint(leadPoint.LiloPointOnShape, double_0, eFlipType_0);
				LeadPointValidityInput leadPointValidityInput_ = new LeadPointValidityInput(bool_1);
				double num2 = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
				if (num2 > 3.0)
				{
					num2 = 3.0;
				}
				LeadPoint leadPoint6 = LeadHelper.smethod_6(leadPoint, camshapeTool_0, mirroredPoint, toolPath, num2, bool_2: false, list_0, leadPointValidityInput_);
				if (leadPoint6 == null)
				{
					return result;
				}
				leadPoint6.SetLeadObject();
				dictionary.Add(num, leadPoint6);
			}
		}
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
		{
			num = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id);
			if (num != -1)
			{
				BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_ = toolPath[num] as BevelCloseShapeLeadPoint;
				LeadPoint leadPoint7 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Top, camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, configurationSettings, bool_0: false, list_0, bevelCloseShapeLeadPoint_);
				if (leadPoint7 == null)
				{
					return result;
				}
				leadPoint7.SetLeadObject();
				dictionary.Add(num, leadPoint7);
			}
		}
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
		{
			num = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id);
			if (num != -1)
			{
				BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_2 = toolPath[num] as BevelCloseShapeLeadPoint;
				LeadPoint leadPoint8 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Bottom, camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, configurationSettings, bool_0: false, list_0, bevelCloseShapeLeadPoint_2);
				if (leadPoint8 == null)
				{
					return result;
				}
				leadPoint8.SetLeadObject();
				dictionary.Add(num, leadPoint8);
			}
		}
		using (List<CloseShapeTool>.Enumerator enumerator = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<LeadPoint, bool> func = null;
				CloseShapeTool closeShapeTool_0 = enumerator.Current;
				LeadPoint leadPoint9 = null;
				func = (LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject == closeShapeTool_0;
				num = toolPath.FindIndex(func);
				if (num != -1)
				{
					leadPoint9 = toolPath[num];
				}
				if (leadPoint9 != null && leadPoint9 is LastCutCloseShapeLeadPoint)
				{
					LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_2 = leadPoint9 as LastCutCloseShapeLeadPoint;
					LeadPoint leadPoint10 = LastCutCloseShapeLeadPoint.MirrorLastCutCloseShapeLeadPoints(camshapeTool_0, closeShapeTool_0, ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true), configurationSettings, bool_0: true, new List<CAMShapeTool>(), lastCutCloseShapeLeadPoint_2);
					if (leadPoint10 == null)
					{
						return result;
					}
					leadPoint10.SetLeadObject();
					dictionary.Add(num, leadPoint10);
				}
				else if (leadPoint9 != null && leadPoint9 is MicroJointCloseShapeLeadPoint)
				{
					LeadPoint leadPoint11 = MicroJointCloseShapeLeadPoint.MirrorMicrojointLeadPoints(camshapeTool_0, closeShapeTool_0, configurationSettings, bool_0: true, new List<CAMShapeTool>());
					if (leadPoint11 == null)
					{
						return result;
					}
					LeadHelper.smethod_126(leadPoint9, leadPoint11);
					leadPoint11.SetLeadObject();
					dictionary.Add(num, leadPoint11);
				}
				else if (leadPoint9 != null && leadPoint9 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
				{
					CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_2 = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
					LeadPoint leadPoint12 = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camshapeTool_0, closeShapeTool_0, ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true), configurationSettings, bool_0: true, list_0, cutEdgeNotCutEdgeCloseShapeLeadPoint_2);
					if (leadPoint12 == null)
					{
						return result;
					}
					leadPoint12.SetLeadObject();
					dictionary.Add(num, leadPoint12);
				}
				else if (leadPoint9 != null)
				{
					UnitPoint mirroredPoint2 = GetMirroredPoint(leadPoint9.LiloPointOnShape, double_0, eFlipType_0);
					LeadPointValidityInput leadPointValidityInput_2 = new LeadPointValidityInput(bool_1);
					double num3 = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
					if (num3 > 3.0)
					{
						num3 = 3.0;
					}
					LeadPoint leadPoint13 = LeadHelper.smethod_6(leadPoint9, camshapeTool_0, mirroredPoint2, toolPath, num3, bool_2: true, new List<CAMShapeTool>(), leadPointValidityInput_2);
					if (leadPoint13 == null)
					{
						return result;
					}
					leadPoint13.SetLeadObject();
					dictionary.Add(num, leadPoint13);
				}
				if (closeShapeTool_0.TopBevelCloseShape != null)
				{
					num = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id);
					if (num != -1)
					{
						BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_3 = toolPath[num] as BevelCloseShapeLeadPoint;
						LeadPoint leadPoint14 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Top, camshapeTool_0, closeShapeTool_0, closeShapeTool_0.TopBevelCloseShape, configurationSettings, bool_0: true, new List<CAMShapeTool>(), bevelCloseShapeLeadPoint_3);
						if (leadPoint14 == null)
						{
							return result;
						}
						leadPoint14.SetLeadObject();
						dictionary.Add(num, leadPoint14);
					}
				}
				if (closeShapeTool_0.BottomBevelCloseShape == null)
				{
					continue;
				}
				num = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id);
				if (num != -1)
				{
					BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_4 = toolPath[num] as BevelCloseShapeLeadPoint;
					LeadPoint leadPoint15 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Bottom, camshapeTool_0, closeShapeTool_0, closeShapeTool_0.BottomBevelCloseShape, configurationSettings, bool_0: true, new List<CAMShapeTool>(), bevelCloseShapeLeadPoint_4);
					if (leadPoint15 == null)
					{
						return result;
					}
					leadPoint15.SetLeadObject();
					dictionary.Add(num, leadPoint15);
				}
			}
		}
		foreach (CloseShapeTool markingShape in camshapeTool_0.CAMShapeParam.MarkingShapes)
		{
			LeadPoint leadPoint16 = toolPath.FindLeadPoint(markingShape);
			if (leadPoint16 != null)
			{
				LeadPoint leadPoint17 = leadPoint16.Clone() as LeadPoint;
				leadPoint17.Mirror(double_0, eFlipType_0);
				dictionary.Add(toolPath.IndexOf(leadPoint16), leadPoint17);
			}
		}
		foreach (CloseShapeTool openShape in camshapeTool_0.CAMShapeParam.OpenShapes)
		{
			LeadPoint leadPoint18 = toolPath.FindLeadPoint(openShape);
			if (leadPoint18 != null)
			{
				LeadPoint leadPoint19 = leadPoint18.Clone() as LeadPoint;
				leadPoint19.Mirror(double_0, eFlipType_0);
				dictionary.Add(toolPath.IndexOf(leadPoint18), leadPoint19);
			}
		}
		return Tuple.Create(item1: true, dictionary);
	}

	public static Tuple<bool, Dictionary<int, LeadPoint>> GetMirroredLeadPoints(CommonEnums.eFlipType eFlipType_0, RemnantTool remnantTool_0, WPFCamCanvas wpfcamCanvas_0, double double_0 = -1.0)
	{
		Dictionary<int, LeadPoint> dictionary = new Dictionary<int, LeadPoint>();
		Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		if (toolPath.Count < 2)
		{
			return Tuple.Create(item1: true, dictionary);
		}
		LeadPoint leadPoint = toolPath.FindLeadPoint(remnantTool_0);
		if (leadPoint == null)
		{
			return result;
		}
		NewLeadPointInput newLeadPointInput_ = new NewLeadPointInput(remnantTool_0, null, null, LeadPointValidityInput.DisableValidationConditions(), null, wpfcamCanvas_0.ConfigurationSettings);
		LeadPoint leadPoint2 = LeadPointFactory.smethod_40(newLeadPointInput_);
		if (leadPoint2 == null)
		{
			return result;
		}
		dictionary.Add(toolPath.IndexOf(leadPoint), leadPoint2);
		return Tuple.Create(item1: true, dictionary);
	}

	public static UnitPoint GetMirroredPoint(UnitPoint unitPoint_0, double double_0, CommonEnums.eFlipType eFlipType_0)
	{
		return PointHelper.GetRotatedPoint(unitPoint_1: (eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(unitPoint_0.XWhole, double_0) : new UnitPoint(double_0, unitPoint_0.YWhole), unitPoint_0: unitPoint_0, double_0: 180.0);
	}

	[CompilerGenerated]
	private static void smethod_1(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0?.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static bool smethod_2(CloseShapeTool closeShapeTool_0)
	{
		return string.IsNullOrEmpty(closeShapeTool_0.MarkingGroupId);
	}

	[CompilerGenerated]
	private static bool smethod_3(IDrawObject idrawObject_0)
	{
		return !string.IsNullOrEmpty(idrawObject_0.MarkingGroupId);
	}

	[CompilerGenerated]
	private static string smethod_4(IDrawObject idrawObject_0)
	{
		return idrawObject_0.MarkingGroupId;
	}

	[CompilerGenerated]
	private static void smethod_5(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0?.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_6(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0?.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_7(IDrawObject idrawObject_0)
	{
		idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
	}

	[CompilerGenerated]
	private static void smethod_8(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0)
	{
		cutEdgeNotCutEdgeLeadPoint_0.FlyCutData = new FlyCutData
		{
			HasLeadGeneratedByFlyCut = true
		};
	}
}
