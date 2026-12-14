using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class RotationHelper
{
	[CompilerGenerated]
	private sealed class Class1325
	{
		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1326
	{
		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public double double_0;

		public List<UsedPortionTool> list_0;

		public List<CAMShapeTool> list_1;

		public WPFCamCanvas camCanvas;

		public void method_0()
		{
			camCanvas.DataModel.UndoRedoBuffer.Clear();
			UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(camCanvas.OriginPoint, unitPoint_0, double_0);
			if (!unitPoint_1.IsEmpty)
			{
				rotatedPoint += unitPoint_1;
			}
			camCanvas.UpdateOriginPoint(rotatedPoint);
			for (int i = 0; i < list_0.Count; i++)
			{
				UsedPortionTool usedPortionTool = list_0[i];
				if (usedPortionTool != null)
				{
					usedPortionTool.RotateShape(double_0, unitPoint_0);
					if (!unitPoint_1.IsEmpty)
					{
						usedPortionTool.Move(unitPoint_1);
					}
					usedPortionTool.UpdateMeasurementsAndLocation();
				}
			}
			camCanvas.DataModel.InformerLayer.DeleteAll();
			camCanvas.DataModel.InformerLayer.AddObject(list_0.Cast<IDrawObject>().ToList());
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
					if (cAMShapeTool == null)
					{
						continue;
					}
					cAMShapeTool.RotateShape(double_0, unitPoint_0);
					if (cAMShapeTool.OffsettedPart != null)
					{
						cAMShapeTool.OffsettedPart.RotateShape(double_0, unitPoint_0);
					}
					if (!unitPoint_1.IsEmpty)
					{
						cAMShapeTool.Move(unitPoint_1);
					}
					Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints = GetRotatedLeadPoints(cAMShapeTool, list_1, camCanvas.ToolPath, camCanvas.ConfigurationSettings, double_0, unitPoint_0);
					if (rotatedLeadPoints.Item1)
					{
						if (!rotatedLeadPoints.Item2.IsNullOrEmpty())
						{
							if (!unitPoint_1.IsEmpty)
							{
								foreach (KeyValuePair<int, LeadPoint> item in rotatedLeadPoints.Item2)
								{
									item.Value.Move(unitPoint_1);
								}
							}
							LeadHelper.smethod_92(camCanvas, camCanvas.ToolPath, rotatedLeadPoints.Item2, bool_2: false);
						}
					}
					else
					{
						camCanvas.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool);
					}
					cAMShapeTool.UpdateMeasurementsAndLocation();
				}
				camCanvas.DataModel.ActiveLayer.DeleteAll();
				camCanvas.DataModel.ActiveLayer.AddObject(list_1.Cast<IDrawObject>().ToList());
				camCanvas.ToolPath.UpdateToolPathDrawing();
			}
			if (!camCanvas.RemnantShapes.IsNullOrEmpty())
			{
				List<RemnantTool> list = camCanvas.RemnantShapes.ToList();
				for (int k = 0; k < list.Count; k++)
				{
					RemnantTool remnantTool = list[k];
					if (remnantTool == null)
					{
						continue;
					}
					remnantTool.RotateShape(double_0, unitPoint_0);
					if (!unitPoint_1.IsEmpty)
					{
						remnantTool.Move(unitPoint_1);
					}
					Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints2 = GetRotatedLeadPoints(remnantTool, camCanvas.ToolPath, double_0, unitPoint_0);
					if (rotatedLeadPoints2.Item1)
					{
						if (rotatedLeadPoints2.Item2.IsNullOrEmpty())
						{
							continue;
						}
						if (!unitPoint_1.IsEmpty)
						{
							foreach (KeyValuePair<int, LeadPoint> item2 in rotatedLeadPoints2.Item2)
							{
								item2.Value.Move(unitPoint_1);
							}
						}
						LeadHelper.smethod_92(camCanvas, camCanvas.ToolPath, rotatedLeadPoints2.Item2, bool_2: false);
					}
					else
					{
						camCanvas.ToolPath.DeleteAllLeadsOfRemnantShape(remnantTool);
					}
				}
			}
			if (camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
			{
				return;
			}
			List<TextMarkTool> list2 = camCanvas.RemanantMarkingTexts.ToList();
			for (int l = 0; l < list2.Count; l++)
			{
				TextMarkTool textMarkTool = list2[l];
				if (textMarkTool == null)
				{
					continue;
				}
				textMarkTool.RotateShape(double_0, unitPoint_0);
				if (!unitPoint_1.IsEmpty)
				{
					textMarkTool.Move(unitPoint_1);
				}
				Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints3 = GetRotatedLeadPoints(textMarkTool, camCanvas.ToolPath, double_0, unitPoint_0);
				if (!rotatedLeadPoints3.Item1 || rotatedLeadPoints3.Item2.IsNullOrEmpty())
				{
					continue;
				}
				if (!unitPoint_1.IsEmpty)
				{
					foreach (KeyValuePair<int, LeadPoint> item3 in rotatedLeadPoints3.Item2)
					{
						item3.Value.Move(unitPoint_1);
					}
				}
				LeadHelper.smethod_92(camCanvas, camCanvas.ToolPath, rotatedLeadPoints3.Item2, bool_2: false);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1327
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
	private sealed class Class1328
	{
		public Class1327 class1327_0;

		public CloseShapeTool closeShapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.OriginalDrawObject != null)
			{
				return leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id;
			}
			return false;
		}

		public bool method_1(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.OriginalDrawObject != null)
			{
				return leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private static Func<CAMShapeTool, string> func_0;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_1;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_2;

	public static void RotateSelectedOnly(WPFCommonCanvas wpfcommonCanvas_0, double double_0)
	{
		wpfcommonCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(wpfcommonCanvas_0.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList());
		UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
		RotateParts(wpfcommonCanvas_0, wpfcommonCanvas_0.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList(), double_0);
		wpfcommonCanvas_0.DataModel.SetUndoRedoRotatedShapes((from camshapeTool_0 in wpfcommonCanvas_0.DataModel.SelectedObjects.OfType<CAMShapeTool>()
			select camshapeTool_0.UniqueID).ToList(), double_0, referencePoint);
		DimensionUpdateHelper.RotationAngle = double_0;
		DimensionUpdateHelper.ReferencePoint = referencePoint;
		DimensionUpdateHelper.UpdateDimensions(wpfcommonCanvas_0, wpfcommonCanvas_0.DataModel.SelectedObjects.ToList(), CommonEnums.eCommandType.Rotate);
		wpfcommonCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	public static void RotateParts(WPFCommonCanvas wpfcommonCanvas_0, List<CAMShapeTool> list_0, double double_0)
	{
		if (list_0.Count == 0)
		{
			return;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (CAMShapeTool item in list_0)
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
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
		wpfcommonCanvas_0.MCommandHelper.HandleRotate(double_0, unitPoint, list);
		boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
		UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangle);
		UnitPoint unitPoint_0 = unitPoint - unitPoint2;
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.Move(unitPoint_0);
		});
		if (wpfcommonCanvas_0 is WPFCamCanvas)
		{
			WPFCamCanvas wPFCamCanvas = (WPFCamCanvas)wpfcommonCanvas_0;
			foreach (IDrawObject item2 in list)
			{
				if (item2 is CAMShapeTool)
				{
					wPFCamCanvas.ToolPath.MoveLeadPoint(item2 as CAMShapeTool, unitPoint_0);
				}
			}
		}
		for (int num = 0; num < list.Count; num++)
		{
			IDrawObject drawObject = list[num];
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

	public static bool RotateShapeExtended(double double_0, UnitPoint unitPoint_0, IDrawObject idrawObject_0)
	{
		idrawObject_0.RotateShape(double_0, unitPoint_0);
		return true;
	}

	public static void RotatePartsOld(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_0, double double_0, UnitPoint unitPoint_0, bool bool_0, bool bool_1 = false, bool bool_2 = true)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		bool isCommandBunchStarted = wpfcamCanvas_0.DataModel.UndoRedoBuffer.IsCommandBunchStarted;
		if (bool_0 && !isCommandBunchStarted)
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		}
		foreach (CAMShapeTool item in list_0)
		{
			item.UpdateMeasurementsAndLocation();
			RotateShapeExtended(double_0, unitPoint_0, item);
			if (item.OffsettedPart != null)
			{
				item.OffsettedPart.UpdateMeasurementsAndLocation();
				RotateShapeExtended(double_0, unitPoint_0, item.OffsettedPart);
			}
			if (!wpfcamCanvas_0.ToolPath.RotateLeadPoints(wpfcamCanvas_0, item, double_0, unitPoint_0, bool_0, bool_2))
			{
				wpfcamCanvas_0.ToolPath.DeleteAllLeadsOfCamShape(item);
			}
			if (bool_0)
			{
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(item.UniqueID, double_0, unitPoint_0, bool_0: false));
			}
		}
		UnitPoint unitPoint = UnitPoint.Empty;
		if (bool_1)
		{
			RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_0);
			UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
			unitPoint = unitPoint_0 - unitPoint2;
			foreach (CAMShapeTool item2 in list_0)
			{
				item2.Move(unitPoint);
				wpfcamCanvas_0.ToolPath.MoveLeadPoint(item2, unitPoint);
				if (bool_0)
				{
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveSingle(unitPoint, item2.UniqueID));
				}
			}
		}
		foreach (CAMShapeTool item3 in list_0)
		{
			item3.UpdateMeasurementsAndLocation();
		}
		DimensionUpdateHelper.RotationAngle = double_0;
		DimensionUpdateHelper.ReferencePoint = unitPoint_0;
		DimensionUpdateHelper.UpdateDimensions(wpfcamCanvas_0, list_0.OfType<IDrawObject>().ToList(), CommonEnums.eCommandType.Rotate);
		if (bool_1)
		{
			DimensionUpdateHelper.OffsetPoint = unitPoint;
			DimensionUpdateHelper.UpdateDimensions(wpfcamCanvas_0, list_0.OfType<IDrawObject>().ToList(), CommonEnums.eCommandType.Move);
		}
		LoopHelper.RemoveIntersectingLoops(wpfcamCanvas_0, list_0);
		if (bool_0 && !isCommandBunchStarted)
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		}
	}

	public static void RotatePartsOld2(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_0, double double_0, UnitPoint unitPoint_0, bool bool_0, bool bool_1 = false, bool bool_2 = true)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		bool isCommandBunchStarted = wpfcamCanvas_0.DataModel.UndoRedoBuffer.IsCommandBunchStarted;
		if (bool_0 && !isCommandBunchStarted)
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		}
		foreach (CAMShapeTool item in list_0)
		{
			item.UpdateMeasurementsAndLocation();
			RotateShapeExtended(double_0, unitPoint_0, item);
			if (item.OffsettedPart != null)
			{
				item.OffsettedPart.UpdateMeasurementsAndLocation();
				RotateShapeExtended(double_0, unitPoint_0, item.OffsettedPart);
			}
			if (bool_0)
			{
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(item.UniqueID, double_0, unitPoint_0, bool_0: false));
			}
		}
		foreach (CAMShapeTool item2 in list_0)
		{
			item2.UpdateMeasurementsAndLocation();
			if (!wpfcamCanvas_0.ToolPath.RotateLeadPoints(wpfcamCanvas_0, item2, double_0, unitPoint_0, bool_0, bool_2))
			{
				wpfcamCanvas_0.ToolPath.DeleteAllLeadsOfCamShape(item2);
			}
		}
		UnitPoint unitPoint = UnitPoint.Empty;
		if (bool_1)
		{
			RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_0);
			UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
			unitPoint = unitPoint_0 - unitPoint2;
			foreach (CAMShapeTool item3 in list_0)
			{
				item3.Move(unitPoint);
				wpfcamCanvas_0.ToolPath.MoveLeadPoint(item3, unitPoint);
				if (bool_0)
				{
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveSingle(unitPoint, item3.UniqueID));
				}
			}
		}
		foreach (CAMShapeTool item4 in list_0)
		{
			item4.UpdateMeasurementsAndLocation();
		}
		bool flag = true;
		if (wpfcamCanvas_0.CurrentCommand is MoveCommand && (wpfcamCanvas_0.CurrentCommand as MoveCommand).ParentCommandType == CommonEnums.eCommandType.Copy)
		{
			flag = false;
		}
		if (flag)
		{
			DimensionUpdateHelper.RotationAngle = double_0;
			DimensionUpdateHelper.ReferencePoint = unitPoint_0;
			DimensionUpdateHelper.UpdateDimensions(wpfcamCanvas_0, list_0.OfType<IDrawObject>().ToList(), CommonEnums.eCommandType.Rotate, bool_0);
			if (bool_1)
			{
				DimensionUpdateHelper.OffsetPoint = unitPoint;
				DimensionUpdateHelper.UpdateDimensions(wpfcamCanvas_0, list_0.OfType<IDrawObject>().ToList(), CommonEnums.eCommandType.Move, bool_0);
			}
		}
		LoopHelper.RemoveIntersectingLoops(wpfcamCanvas_0, list_0);
		if (bool_0 && !isCommandBunchStarted)
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		}
	}

	public static void RotateParts(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_0, double double_0, UnitPoint unitPoint_0, bool bool_0, bool bool_1 = false, bool bool_2 = true)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		bool isCommandBunchStarted = wpfcamCanvas_0.DataModel.UndoRedoBuffer.IsCommandBunchStarted;
		if (bool_0 && !isCommandBunchStarted)
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		}
		List<DimensionToolV7> list = new List<DimensionToolV7>();
		for (int i = 0; i < list_0.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_0[i];
			cAMShapeTool.UpdateMeasurementsAndLocation();
			List<DimensionToolV7> ienumerable_ = DimensionHelper.FindAssociatedDimensions(cAMShapeTool, list);
			if (ienumerable_.IsNullOrEmpty())
			{
				ienumerable_ = DimensionHelper.FindAssociatedDimensions(wpfcamCanvas_0, cAMShapeTool);
				if (!ienumerable_.IsNullOrEmpty())
				{
					for (int j = 0; j < ienumerable_.Count; j++)
					{
						DimensionToolV7 dimensionToolV = ienumerable_[j];
						dimensionToolV.RotateDimension(double_0, unitPoint_0);
						if (bool_0)
						{
							wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimensionToolV.Id, double_0, unitPoint_0));
						}
						list.Add(dimensionToolV);
					}
				}
			}
			RotateShapeExtended(double_0, unitPoint_0, cAMShapeTool);
			if (cAMShapeTool.OffsettedPart != null)
			{
				cAMShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
				RotateShapeExtended(double_0, unitPoint_0, cAMShapeTool.OffsettedPart);
				if (cAMShapeTool.OffsettedPart.TopBevelCloseShape != null)
				{
					RotateShapeExtended(double_0, unitPoint_0, cAMShapeTool.OffsettedPart.TopBevelCloseShape);
				}
				if (cAMShapeTool.OffsettedPart.BottomBevelCloseShape != null)
				{
					RotateShapeExtended(double_0, unitPoint_0, cAMShapeTool.OffsettedPart.BottomBevelCloseShape);
				}
			}
			if (bool_0)
			{
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(cAMShapeTool.UniqueID, double_0, unitPoint_0, bool_0: false));
			}
			cAMShapeTool.UpdateMeasurementsAndLocation();
			if (!wpfcamCanvas_0.ToolPath.RotateLeadPoints(wpfcamCanvas_0, cAMShapeTool, double_0, unitPoint_0, bool_0, bool_2))
			{
				wpfcamCanvas_0.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool);
			}
		}
		UnitPoint empty = UnitPoint.Empty;
		if (bool_1)
		{
			RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_0);
			UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
			empty = unitPoint_0 - unitPoint;
			if (wpfcamCanvas_0.CurrentCommand is MoveCommand)
			{
				(wpfcamCanvas_0.CurrentCommand as MoveCommand).OffsetToMaintainReferencePointLocation = empty;
			}
			for (int k = 0; k < list.Count; k++)
			{
				DimensionToolV7 dimensionToolV2 = list[k];
				dimensionToolV2.MoveDimension(empty);
				if (bool_0)
				{
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveDimensionSingle(empty, dimensionToolV2.Id));
				}
			}
			for (int l = 0; l < list_0.Count; l++)
			{
				CAMShapeTool cAMShapeTool2 = list_0[l];
				cAMShapeTool2.Move(empty);
				cAMShapeTool2.UpdateMeasurementsAndLocation();
				wpfcamCanvas_0.ToolPath.MoveLeadPoint(cAMShapeTool2, empty);
				if (bool_0)
				{
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveSingle(empty, cAMShapeTool2.UniqueID));
				}
			}
		}
		LoopHelper.RemoveIntersectingLoops(wpfcamCanvas_0, list_0);
		if (bool_0 && !isCommandBunchStarted)
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		}
		foreach (CAMShapeTool item in list_0)
		{
			item.UpdateInRTree();
		}
		foreach (DimensionToolV7 item2 in list)
		{
			item2.UpdateInRTree();
		}
		wpfcamCanvas_0.DataModel.UpdateRTree();
	}

	public static void RotateParts(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_0, double double_0, bool bool_0, bool bool_1 = false)
	{
		if (!list_0.IsNullOrEmpty())
		{
			RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_0);
			UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
			if (wpfcamCanvas_0.CurrentCommand is MoveCommand)
			{
				MoveCommand moveCommand = wpfcamCanvas_0.CurrentCommand as MoveCommand;
				moveCommand.RotationReferencePoint = unitPoint;
				moveCommand.MousePointAtTypeOfRotation = wpfcamCanvas_0.MousePoint;
			}
			RotateParts(wpfcamCanvas_0, list_0, double_0, unitPoint, bool_0, bool_1);
		}
	}

	public static void RotateWholeSheet(double double_0, RectangleF rectangleF_0, List<UsedPortionTool> list_0, List<CAMShapeTool> list_1, WPFCamCanvas wpfcamCanvas_0)
	{
		UnitPoint unitPoint_0 = RectangleHelper.RectangleCenterPoint(rectangleF_0);
		RectangleF rectangleF_1 = RectangleHelper.Rotate(double_0, unitPoint_0, rectangleF_0);
		List<UnitPoint> rectanglePoints = RectangleHelper.GetRectanglePoints(rectangleF_1);
		UnitPoint unitPoint = (from unitPoint2 in rectanglePoints
			orderby unitPoint2.X, unitPoint2.Y
			select unitPoint2).FirstOrDefault();
		UnitPoint unitPoint_1 = new UnitPoint(rectangleF_0.Location) - unitPoint;
		string fileName = SheetHelper.GetFileName();
		SheetHelper.SaveSheet(wpfcamCanvas_0, fileName);
		wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.Clear();
			UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(wpfcamCanvas_0.OriginPoint, unitPoint_0, double_0);
			if (!unitPoint_1.IsEmpty)
			{
				rotatedPoint += unitPoint_1;
			}
			wpfcamCanvas_0.UpdateOriginPoint(rotatedPoint);
			for (int i = 0; i < list_0.Count; i++)
			{
				UsedPortionTool usedPortionTool = list_0[i];
				if (usedPortionTool != null)
				{
					usedPortionTool.RotateShape(double_0, unitPoint_0);
					if (!unitPoint_1.IsEmpty)
					{
						usedPortionTool.Move(unitPoint_1);
					}
					usedPortionTool.UpdateMeasurementsAndLocation();
				}
			}
			wpfcamCanvas_0.DataModel.InformerLayer.DeleteAll();
			wpfcamCanvas_0.DataModel.InformerLayer.AddObject(list_0.Cast<IDrawObject>().ToList());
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
						cAMShapeTool.RotateShape(double_0, unitPoint_0);
						if (cAMShapeTool.OffsettedPart != null)
						{
							cAMShapeTool.OffsettedPart.RotateShape(double_0, unitPoint_0);
						}
						if (!unitPoint_1.IsEmpty)
						{
							cAMShapeTool.Move(unitPoint_1);
						}
						Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints = GetRotatedLeadPoints(cAMShapeTool, list_1, wpfcamCanvas_0.ToolPath, wpfcamCanvas_0.ConfigurationSettings, double_0, unitPoint_0);
						if (rotatedLeadPoints.Item1)
						{
							if (!rotatedLeadPoints.Item2.IsNullOrEmpty())
							{
								if (!unitPoint_1.IsEmpty)
								{
									foreach (KeyValuePair<int, LeadPoint> item in rotatedLeadPoints.Item2)
									{
										item.Value.Move(unitPoint_1);
									}
								}
								LeadHelper.smethod_92(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, rotatedLeadPoints.Item2, bool_2: false);
							}
						}
						else
						{
							wpfcamCanvas_0.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool);
						}
						cAMShapeTool.UpdateMeasurementsAndLocation();
					}
				}
				wpfcamCanvas_0.DataModel.ActiveLayer.DeleteAll();
				wpfcamCanvas_0.DataModel.ActiveLayer.AddObject(list_1.Cast<IDrawObject>().ToList());
				wpfcamCanvas_0.ToolPath.UpdateToolPathDrawing();
			}
			if (!wpfcamCanvas_0.RemnantShapes.IsNullOrEmpty())
			{
				List<RemnantTool> list = wpfcamCanvas_0.RemnantShapes.ToList();
				for (int k = 0; k < list.Count; k++)
				{
					RemnantTool remnantTool = list[k];
					if (remnantTool != null)
					{
						remnantTool.RotateShape(double_0, unitPoint_0);
						if (!unitPoint_1.IsEmpty)
						{
							remnantTool.Move(unitPoint_1);
						}
						Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints2 = GetRotatedLeadPoints(remnantTool, wpfcamCanvas_0.ToolPath, double_0, unitPoint_0);
						if (rotatedLeadPoints2.Item1)
						{
							if (!rotatedLeadPoints2.Item2.IsNullOrEmpty())
							{
								if (!unitPoint_1.IsEmpty)
								{
									foreach (KeyValuePair<int, LeadPoint> item2 in rotatedLeadPoints2.Item2)
									{
										item2.Value.Move(unitPoint_1);
									}
								}
								LeadHelper.smethod_92(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, rotatedLeadPoints2.Item2, bool_2: false);
							}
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
				List<TextMarkTool> list2 = wpfcamCanvas_0.RemanantMarkingTexts.ToList();
				for (int l = 0; l < list2.Count; l++)
				{
					TextMarkTool textMarkTool = list2[l];
					if (textMarkTool != null)
					{
						textMarkTool.RotateShape(double_0, unitPoint_0);
						if (!unitPoint_1.IsEmpty)
						{
							textMarkTool.Move(unitPoint_1);
						}
						Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints3 = GetRotatedLeadPoints(textMarkTool, wpfcamCanvas_0.ToolPath, double_0, unitPoint_0);
						if (rotatedLeadPoints3.Item1 && !rotatedLeadPoints3.Item2.IsNullOrEmpty())
						{
							if (!unitPoint_1.IsEmpty)
							{
								foreach (KeyValuePair<int, LeadPoint> item3 in rotatedLeadPoints3.Item2)
								{
									item3.Value.Move(unitPoint_1);
								}
							}
							LeadHelper.smethod_92(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, rotatedLeadPoints3.Item2, bool_2: false);
						}
					}
				}
			}
		});
		wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoWholeSheet(fileName));
	}

	public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, ToolPath toolPath_0, Configuration configuration_0, double double_0, UnitPoint unitPoint_0)
	{
		Dictionary<int, LeadPoint> dictionary = new Dictionary<int, LeadPoint>();
		Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
		if (toolPath_0.Count < 2)
		{
			return Tuple.Create(item1: true, dictionary);
		}
		list_0 = list_0.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
		int num = -1;
		foreach (LeadPoint item in toolPath_0.FindAllLeadPoint(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
		{
			num = toolPath_0.IndexOf(item);
			if (num == -1)
			{
				continue;
			}
			LeadPoint leadPoint = item;
			if (leadPoint is LastCutCloseShapeLeadPoint)
			{
				LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_ = leadPoint as LastCutCloseShapeLeadPoint;
				LeadPoint leadPoint2 = LastCutCloseShapeLeadPoint.RotateLastCutCloseShapeLeadPoints(camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, ShapeHelper.CloneCloseShapeWithSameId(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_0: true), configuration_0, bool_0: false, list_0, lastCutCloseShapeLeadPoint_);
				if (leadPoint2 == null)
				{
					return result;
				}
				leadPoint2.SetLeadObject();
				dictionary.Add(num, leadPoint2);
			}
			else if (LeadPoint.smethod_4(leadPoint))
			{
				if (leadPoint is MicroJointCloseShapeLeadPoint)
				{
					LeadPoint leadPoint3 = MicroJointCloseShapeLeadPoint.RotateMicrojointLeadPoints(camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, configuration_0, bool_0: false, list_0);
					if (leadPoint3 == null)
					{
						return result;
					}
					leadPoint3.SetLeadObject();
					dictionary.Add(num, leadPoint3);
				}
				else if (leadPoint is OuterCloseShapeLeadPoint)
				{
					LeadPoint leadPoint4 = OuterCloseShapeLeadPoint.RotateOuterCloseShapeLeadPoint(camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, configuration_0, list_0);
					if (leadPoint4 == null)
					{
						return result;
					}
					leadPoint4.SetLeadObject();
					dictionary.Add(num, leadPoint4);
				}
			}
			else
			{
				LeadPoint leadPoint5 = LeadHelper.smethod_94(toolPath_0[num]);
				if (!LeadHelper.RotateLeadPoint(leadPoint5, double_0, unitPoint_0))
				{
					return result;
				}
				dictionary.Add(num, leadPoint5);
			}
		}
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
		{
			int num2 = toolPath_0.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id);
			if (num2 != -1)
			{
				BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_ = toolPath_0[num2] as BevelCloseShapeLeadPoint;
				LeadPoint leadPoint6 = BevelCloseShapeLeadPoint.RotateBevelLeadPoints(BevelCuttingType.Top, camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, configuration_0, bool_0: false, list_0, bevelCloseShapeLeadPoint_);
				if (leadPoint6 == null)
				{
					return result;
				}
				leadPoint6.SetLeadObject();
				dictionary.Add(num2, leadPoint6);
			}
		}
		if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
		{
			int num3 = toolPath_0.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id);
			if (num3 != -1)
			{
				BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_2 = toolPath_0[num3] as BevelCloseShapeLeadPoint;
				LeadPoint leadPoint7 = BevelCloseShapeLeadPoint.RotateBevelLeadPoints(BevelCuttingType.Bottom, camshapeTool_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, configuration_0, bool_0: false, list_0, bevelCloseShapeLeadPoint_2);
				if (leadPoint7 == null)
				{
					return result;
				}
				leadPoint7.SetLeadObject();
				dictionary.Add(num3, leadPoint7);
			}
		}
		foreach (CloseShapeTool closeShapeTool_0 in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
		{
			foreach (LeadPoint item2 in toolPath_0.FindAllLeadPoint(closeShapeTool_0))
			{
				num = toolPath_0.IndexOf(item2);
				if (num == -1)
				{
					continue;
				}
				LeadPoint leadPoint8 = item2;
				if (leadPoint8 is LastCutCloseShapeLeadPoint)
				{
					LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_2 = leadPoint8 as LastCutCloseShapeLeadPoint;
					LeadPoint leadPoint9 = LastCutCloseShapeLeadPoint.RotateLastCutCloseShapeLeadPoints(camshapeTool_0, closeShapeTool_0, ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true), configuration_0, bool_0: true, new List<CAMShapeTool>(), lastCutCloseShapeLeadPoint_2);
					if (leadPoint9 == null)
					{
						return result;
					}
					leadPoint9.SetLeadObject();
					dictionary.Add(num, leadPoint9);
				}
				else if (leadPoint8 is MicroJointCloseShapeLeadPoint)
				{
					LeadPoint leadPoint10 = MicroJointCloseShapeLeadPoint.RotateMicrojointLeadPoints(camshapeTool_0, closeShapeTool_0, configuration_0, bool_0: true, list_0);
					if (leadPoint10 == null)
					{
						return result;
					}
					leadPoint10.SetLeadObject();
					dictionary.Add(num, leadPoint10);
				}
				else
				{
					LeadPoint leadPoint11 = LeadHelper.smethod_94(toolPath_0[num]);
					if (!LeadHelper.RotateLeadPoint(leadPoint11, double_0, unitPoint_0))
					{
						return result;
					}
					dictionary.Add(num, leadPoint11);
				}
			}
			if (closeShapeTool_0.TopBevelCloseShape != null)
			{
				int num4 = toolPath_0.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id);
				if (num4 != -1)
				{
					BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_3 = toolPath_0[num4] as BevelCloseShapeLeadPoint;
					LeadPoint leadPoint12 = BevelCloseShapeLeadPoint.RotateBevelLeadPoints(BevelCuttingType.Top, camshapeTool_0, closeShapeTool_0, closeShapeTool_0.TopBevelCloseShape, configuration_0, bool_0: true, new List<CAMShapeTool>(), bevelCloseShapeLeadPoint_3);
					if (leadPoint12 == null)
					{
						return result;
					}
					leadPoint12.SetLeadObject();
					dictionary.Add(num4, leadPoint12);
				}
			}
			if (closeShapeTool_0.BottomBevelCloseShape == null)
			{
				continue;
			}
			int num5 = toolPath_0.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id);
			if (num5 != -1)
			{
				BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_4 = toolPath_0[num5] as BevelCloseShapeLeadPoint;
				LeadPoint leadPoint13 = BevelCloseShapeLeadPoint.RotateBevelLeadPoints(BevelCuttingType.Bottom, camshapeTool_0, closeShapeTool_0, closeShapeTool_0.BottomBevelCloseShape, configuration_0, bool_0: true, new List<CAMShapeTool>(), bevelCloseShapeLeadPoint_4);
				if (leadPoint13 == null)
				{
					return result;
				}
				leadPoint13.SetLeadObject();
				dictionary.Add(num5, leadPoint13);
			}
		}
		foreach (CloseShapeTool markingShape in camshapeTool_0.CAMShapeParam.MarkingShapes)
		{
			LeadPoint leadPoint14 = toolPath_0.FindLeadPoint(markingShape);
			if (leadPoint14 != null)
			{
				LeadPoint leadPoint15 = LeadHelper.smethod_94(leadPoint14);
				if (!LeadHelper.RotateLeadPoint(leadPoint15, double_0, unitPoint_0))
				{
					return result;
				}
				dictionary.Add(toolPath_0.IndexOf(leadPoint14), leadPoint15);
			}
		}
		foreach (CloseShapeTool openShape in camshapeTool_0.CAMShapeParam.OpenShapes)
		{
			LeadPoint leadPoint16 = toolPath_0.FindLeadPoint(openShape);
			if (leadPoint16 != null)
			{
				LeadPoint leadPoint17 = LeadHelper.smethod_94(leadPoint16);
				if (!LeadHelper.RotateLeadPoint(leadPoint17, double_0, unitPoint_0))
				{
					return result;
				}
				dictionary.Add(toolPath_0.IndexOf(leadPoint16), leadPoint17);
			}
		}
		foreach (IDrawObject commonCutObject in camshapeTool_0.CAMShapeParam.CommonCutObjects)
		{
			LeadPoint leadPoint18 = toolPath_0.FindLeadPoint(commonCutObject);
			if (leadPoint18 != null)
			{
				LeadPoint leadPoint19 = LeadHelper.smethod_94(leadPoint18);
				if (!LeadHelper.RotateLeadPoint(leadPoint19, double_0, unitPoint_0))
				{
					return result;
				}
				dictionary.Add(toolPath_0.IndexOf(leadPoint18), leadPoint19);
			}
		}
		return Tuple.Create(item1: true, dictionary);
	}

	public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(RemnantTool remnantTool_0, ToolPath toolPath_0, double double_0, UnitPoint unitPoint_0)
	{
		Dictionary<int, LeadPoint> dictionary = new Dictionary<int, LeadPoint>();
		Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
		if (toolPath_0.Count < 2)
		{
			return Tuple.Create(item1: true, dictionary);
		}
		LeadPoint leadPoint = toolPath_0.FindLeadPoint(remnantTool_0);
		if (leadPoint == null)
		{
			return result;
		}
		LeadPoint leadPoint2 = LeadHelper.smethod_94(leadPoint);
		if (!leadPoint2.Rotate(double_0, unitPoint_0))
		{
			return result;
		}
		dictionary.Add(toolPath_0.IndexOf(leadPoint), leadPoint2);
		return Tuple.Create(item1: true, dictionary);
	}

	public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(TextMarkTool textMarkTool_0, ToolPath toolPath_0, double double_0, UnitPoint unitPoint_0)
	{
		Dictionary<int, LeadPoint> dictionary = new Dictionary<int, LeadPoint>();
		Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
		if (toolPath_0.Count < 2)
		{
			return Tuple.Create(item1: true, dictionary);
		}
		foreach (CloseShapeTool textMarkCloseShape in textMarkTool_0.TextMarkToolParam.TextMarkCloseShapes)
		{
			LeadPoint leadPoint = toolPath_0.FindLeadPoint(textMarkCloseShape);
			if (leadPoint != null)
			{
				LeadPoint leadPoint2 = LeadHelper.smethod_94(leadPoint);
				if (leadPoint2.Rotate(double_0, unitPoint_0))
				{
					dictionary.Add(toolPath_0.IndexOf(leadPoint), leadPoint2);
					continue;
				}
				return result;
			}
			return result;
		}
		return Tuple.Create(item1: true, dictionary);
	}

	[CompilerGenerated]
	private static string smethod_0(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.UniqueID;
	}

	[CompilerGenerated]
	private static double smethod_1(UnitPoint unitPoint_0)
	{
		return unitPoint_0.X;
	}

	[CompilerGenerated]
	private static double smethod_2(UnitPoint unitPoint_0)
	{
		return unitPoint_0.Y;
	}
}
