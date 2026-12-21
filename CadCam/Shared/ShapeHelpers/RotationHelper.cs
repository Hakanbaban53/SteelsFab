using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public static class RotationHelper
    {
        public static void RotateSelectedOnly(CommonCanvas wpfcommonCanvas0, double double0)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            wpfcommonCanvas0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(wpfcommonCanvas0.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList());
            UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
            RotateParts(wpfcommonCanvas0, [.. wpfcommonCanvas0.DataModel.SelectedObjects.OfType<CAMShapeTool>()], double0);
            wpfcommonCanvas0.DataModel.SetUndoRedoRotatedShapes([.. from camshapeTool_0 in wpfcommonCanvas0.DataModel.SelectedObjects.OfType<CAMShapeTool>()
                                                                 select camshapeTool_0.UniqueID], double0, referencePoint);
            DimensionUpdateHelper.RotationAngle = double0;
            DimensionUpdateHelper.ReferencePoint = referencePoint;
            DimensionUpdateHelper.UpdateDimensions(wpfcommonCanvas0, [.. wpfcommonCanvas0.DataModel.SelectedObjects], CommonEnums.eCommandType.Rotate);
            wpfcommonCanvas0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        public static void RotateParts(CommonCanvas wpfcommonCanvas0, IReadOnlyList<CAMShapeTool> list0, double double0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count == 0)
            {
                return;
            }
            List<IDrawObject> list = [];
            foreach (CAMShapeTool item in list0)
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
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            wpfcommonCanvas0.MCommandHelper.HandleRotate(double0, unitPoint, list);
            boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            UnitPoint unitPoint_0 = unitPoint - unitPoint2;
            list.ForEach(idrawObject_0 =>
            {
                idrawObject_0.Move(unitPoint_0);
            });
            if (wpfcommonCanvas0 is CamCanvas wPFCamCanvas)
            {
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

        public static bool RotateShapeExtended(double double0, UnitPoint unitPoint0, IDrawObject idrawObject0)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            idrawObject0.RotateShape(double0, unitPoint0);
            return true;
        }

        public static void RotateParts(CamCanvas wpfcamCanvas0, List<CAMShapeTool> list0, double double0, UnitPoint unitPoint0, bool bool0, bool bool1 = false, bool bool2 = true)
        {
            if (list0.IsNullOrEmpty())
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            bool isCommandBunchStarted = wpfcamCanvas0.DataModel.UndoRedoBuffer.IsCommandBunchStarted;
            if (bool0 && !isCommandBunchStarted)
            {
                wpfcamCanvas0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            }
            List<CompositeDimensionTool> list = [];
            for (int i = 0; i < list0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list0[i];
                cAMShapeTool.UpdateMeasurementsAndLocation();
                List<CompositeDimensionTool> ienumerable_ = DimensionHelper.FindAssociatedDimensions(cAMShapeTool, list);
                if (ienumerable_.IsNullOrEmpty())
                {
                    ienumerable_ = DimensionHelper.FindAssociatedDimensions(wpfcamCanvas0, cAMShapeTool);
                    if (!ienumerable_.IsNullOrEmpty())
                    {
                        for (int j = 0; j < ienumerable_.Count; j++)
                        {
                            CompositeDimensionTool dimensionToolV = ienumerable_[j];
                            dimensionToolV.RotateDimension(double0, unitPoint0);
                            if (bool0)
                            {
                                wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimensionToolV.Id, double0, unitPoint0));
                            }
                            list.Add(dimensionToolV);
                        }
                    }
                }
                _ = RotateShapeExtended(double0, unitPoint0, cAMShapeTool);
                if (cAMShapeTool.OffsettedPart != null)
                {
                    cAMShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
                    _ = RotateShapeExtended(double0, unitPoint0, cAMShapeTool.OffsettedPart);
                    if (cAMShapeTool.OffsettedPart.TopBevelCloseShape != null)
                    {
                        _ = RotateShapeExtended(double0, unitPoint0, cAMShapeTool.OffsettedPart.TopBevelCloseShape);
                    }
                    if (cAMShapeTool.OffsettedPart.BottomBevelCloseShape != null)
                    {
                        _ = RotateShapeExtended(double0, unitPoint0, cAMShapeTool.OffsettedPart.BottomBevelCloseShape);
                    }
                }
                if (bool0)
                {
                    wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(cAMShapeTool.UniqueID, double0, unitPoint0, bool0: false));
                }
                cAMShapeTool.UpdateMeasurementsAndLocation();
                if (!wpfcamCanvas0.ToolPath.RotateLeadPoints(wpfcamCanvas0, cAMShapeTool, double0, unitPoint0, bool0, bool2))
                {
                    wpfcamCanvas0.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool);
                }
            }

            if (bool1)
            {
                RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list0);
                UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
                UnitPoint empty = unitPoint0 - unitPoint;
                if (wpfcamCanvas0.CurrentCommand is MoveCommand)
                {
                    (wpfcamCanvas0.CurrentCommand as MoveCommand).OffsetToMaintainReferencePointLocation = empty;
                }
                for (int k = 0; k < list.Count; k++)
                {
                    CompositeDimensionTool dimensionToolV2 = list[k];
                    dimensionToolV2.MoveDimension(empty);
                    if (bool0)
                    {
                        wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveDimensionSingle(empty, dimensionToolV2.Id));
                    }
                }
                for (int l = 0; l < list0.Count; l++)
                {
                    CAMShapeTool cAMShapeTool2 = list0[l];
                    cAMShapeTool2.Move(empty);
                    cAMShapeTool2.UpdateMeasurementsAndLocation();
                    wpfcamCanvas0.ToolPath.MoveLeadPoint(cAMShapeTool2, empty);
                    if (bool0)
                    {
                        wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveSingle(empty, cAMShapeTool2.UniqueID));
                    }
                }
            }
            LoopHelper.RemoveIntersectingLoops(wpfcamCanvas0, list0);
            if (bool0 && !isCommandBunchStarted)
            {
                wpfcamCanvas0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            foreach (CAMShapeTool item in list0)
            {
                item.UpdateInRTree();
            }
            foreach (CompositeDimensionTool item2 in list)
            {
                item2.UpdateInRTree();
            }
            wpfcamCanvas0.DataModel.UpdateRTree();
        }

        public static void RotateParts(CamCanvas wpfcamCanvas0, List<CAMShapeTool> list0, double double0, bool bool0, bool bool1 = false)
        {
            if (!list0.IsNullOrEmpty())
            {
                RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list0);
                UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
                ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
                if (wpfcamCanvas0.CurrentCommand is MoveCommand)
                {
                    MoveCommand? moveCommand = wpfcamCanvas0.CurrentCommand as MoveCommand;
                    moveCommand.RotationReferencePoint = unitPoint;
                    moveCommand.MousePointAtTypeOfRotation = wpfcamCanvas0.MousePoint;
                }
                RotateParts(wpfcamCanvas0, list0, double0, unitPoint, bool0, bool1);
            }
        }

        public static void RotateWholeSheet(double double0, RectangleF rectangleF0, IReadOnlyList<UsedPortionTool> list0, List<CAMShapeTool> list1, CamCanvas wpfcamCanvas0)
        {
            UnitPoint unitPoint_0 = RectangleHelper.RectangleCenterPoint(rectangleF0);
            RectangleF rectangleF_1 = RectangleHelper.Rotate(double0, unitPoint_0, rectangleF0);
            List<UnitPoint> rectanglePoints = RectangleHelper.GetRectanglePoints(rectangleF_1);
            UnitPoint unitPoint = (from unitPoint2 in rectanglePoints
                                   orderby unitPoint2.X, unitPoint2.Y
                                   select unitPoint2).FirstOrDefault();
            UnitPoint unitPoint_1 = new UnitPoint(rectangleF0.Location) - unitPoint;
            string fileName = SheetHelper.GetFileName();
            _ = SheetHelper.SaveSheet(wpfcamCanvas0, fileName);
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            wpfcamCanvas0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                wpfcamCanvas0.DataModel.UndoRedoBuffer.Clear();
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(wpfcamCanvas0.OriginPoint, unitPoint_0, double0);
                if (!unitPoint_1.IsEmpty)
                {
                    rotatedPoint += unitPoint_1;
                }
                wpfcamCanvas0.UpdateOriginPoint(rotatedPoint);
                for (int i = 0; i < list0.Count; i++)
                {
                    UsedPortionTool usedPortionTool = list0[i];
                    if (usedPortionTool != null)
                    {
                        usedPortionTool.RotateShape(double0, unitPoint_0);
                        if (!unitPoint_1.IsEmpty)
                        {
                            usedPortionTool.Move(unitPoint_1);
                        }
                        usedPortionTool.UpdateMeasurementsAndLocation();
                    }
                }
                wpfcamCanvas0.DataModel.InformerLayer.DeleteAll();
                wpfcamCanvas0.DataModel.InformerLayer.AddObject([.. list0.Cast<IDrawObject>()]);
                if (!list1.IsNullOrEmpty())
                {
                    LeadPoint? leadPoint = wpfcamCanvas0.ToolPath.FirstOrDefault();
                    if (leadPoint is not null and OriginLeadPoint)
                    {
                        OriginLeadPoint? originLeadPoint = leadPoint.Clone() as OriginLeadPoint;
                        originLeadPoint.ChangeOrigin(wpfcamCanvas0.OriginPoint);
                        LeadHelper.Smethod91(wpfcamCanvas0, wpfcamCanvas0.ToolPath, leadPoint, originLeadPoint, 0);
                    }
                    for (int j = 0; j < list1.Count; j++)
                    {
                        CAMShapeTool cAMShapeTool = list1[j];
                        if (cAMShapeTool != null)
                        {
                            cAMShapeTool.RotateShape(double0, unitPoint_0);
                            cAMShapeTool.OffsettedPart?.RotateShape(double0, unitPoint_0);
                            if (!unitPoint_1.IsEmpty)
                            {
                                cAMShapeTool.Move(unitPoint_1);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints = GetRotatedLeadPoints(cAMShapeTool, list1, wpfcamCanvas0.ToolPath, wpfcamCanvas0.ConfigurationSettings, double0, unitPoint_0);
                            if (rotatedLeadPoints.Item1)
                            {
                                if (!rotatedLeadPoints.Item2.IsNullOrEmpty())
                                {
                                    if (!unitPoint_1.IsEmpty)
                                    {
                                        foreach (KeyValuePair<int, LeadPoint> item in rotatedLeadPoints.Item2)
                                        {
                                            _ = item.Value.Move(unitPoint_1);
                                        }
                                    }
                                    LeadHelper.Smethod92(wpfcamCanvas0, wpfcamCanvas0.ToolPath, rotatedLeadPoints.Item2, bool_2: false);
                                }
                            }
                            else
                            {
                                wpfcamCanvas0.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool);
                            }
                            cAMShapeTool.UpdateMeasurementsAndLocation();
                        }
                    }
                    wpfcamCanvas0.DataModel.ActiveLayer.DeleteAll();
                    wpfcamCanvas0.DataModel.ActiveLayer.AddObject([.. list1.Cast<IDrawObject>()]);
                    wpfcamCanvas0.ToolPath.UpdateToolPathDrawing();
                }
                if (!wpfcamCanvas0.RemnantShapes.IsNullOrEmpty())
                {
                    List<RemnantTool> list = [.. wpfcamCanvas0.RemnantShapes];
                    for (int k = 0; k < list.Count; k++)
                    {
                        RemnantTool remnantTool = list[k];
                        if (remnantTool != null)
                        {
                            remnantTool.RotateShape(double0, unitPoint_0);
                            if (!unitPoint_1.IsEmpty)
                            {
                                remnantTool.Move(unitPoint_1);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints2 = GetRotatedLeadPoints(remnantTool, wpfcamCanvas0.ToolPath, double0, unitPoint_0);
                            if (rotatedLeadPoints2.Item1)
                            {
                                if (!rotatedLeadPoints2.Item2.IsNullOrEmpty())
                                {
                                    if (!unitPoint_1.IsEmpty)
                                    {
                                        foreach (KeyValuePair<int, LeadPoint> item2 in rotatedLeadPoints2.Item2)
                                        {
                                            _ = item2.Value.Move(unitPoint_1);
                                        }
                                    }
                                    LeadHelper.Smethod92(wpfcamCanvas0, wpfcamCanvas0.ToolPath, rotatedLeadPoints2.Item2, bool_2: false);
                                }
                            }
                            else
                            {
                                wpfcamCanvas0.ToolPath.DeleteAllLeadsOfRemnantShape(remnantTool);
                            }
                        }
                    }
                }
                if (!wpfcamCanvas0.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    List<TextMarkTool> list2 = [.. wpfcamCanvas0.RemanantMarkingTexts];
                    for (int l = 0; l < list2.Count; l++)
                    {
                        TextMarkTool textMarkTool = list2[l];
                        if (textMarkTool != null)
                        {
                            textMarkTool.RotateShape(double0, unitPoint_0);
                            if (!unitPoint_1.IsEmpty)
                            {
                                textMarkTool.Move(unitPoint_1);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints3 = GetRotatedLeadPoints(textMarkTool, wpfcamCanvas0.ToolPath, double0, unitPoint_0);
                            if (rotatedLeadPoints3.Item1 && !rotatedLeadPoints3.Item2.IsNullOrEmpty())
                            {
                                if (!unitPoint_1.IsEmpty)
                                {
                                    foreach (KeyValuePair<int, LeadPoint> item3 in rotatedLeadPoints3.Item2)
                                    {
                                        _ = item3.Value.Move(unitPoint_1);
                                    }
                                }
                                LeadHelper.Smethod92(wpfcamCanvas0, wpfcamCanvas0.ToolPath, rotatedLeadPoints3.Item2, bool_2: false);
                            }
                        }
                    }
                }
            });
            wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoWholeSheet(fileName));
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(CAMShapeTool camshapeTool0, List<CAMShapeTool> list0, ToolPath toolPath0, Configuration configuration0, double double0, UnitPoint unitPoint0)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ArgumentNullException.ThrowIfNull(toolPath0);
            if (toolPath0.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            list0 = [.. list0.Where(cAMShapeTool => cAMShapeTool.UniqueID != camshapeTool0.UniqueID)];
            int num = -1;
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            foreach (LeadPoint item in toolPath0.FindAllLeadPoint(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer))
            {
                num = toolPath0.IndexOf(item);
                if (num == -1)
                {
                    continue;
                }
                LeadPoint leadPoint = item;
                if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_)
                {
                    LeadPoint leadPoint2 = LastCutCloseShapeLeadPoint.RotateLastCutCloseShapeLeadPoints(camshapeTool0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, ShapeHelper.CloneCloseShapeWithSameId(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, bool0: true), configuration0, bool0: false, list0, lastCutCloseShapeLeadPoint_);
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
                        LeadPoint leadPoint3 = MicroJointCloseShapeLeadPoint.RotateMicrojointLeadPoints(camshapeTool0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, configuration0, bool0: false, list0);
                        if (leadPoint3 == null)
                        {
                            return result;
                        }
                        leadPoint3.SetLeadObject();
                        dictionary.Add(num, leadPoint3);
                    }
                    else if (leadPoint is OuterCloseShapeLeadPoint)
                    {
                        LeadPoint leadPoint4 = OuterCloseShapeLeadPoint.RotateOuterCloseShapeLeadPoint(camshapeTool0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, configuration0, list0);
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
                    LeadPoint? leadPoint5 = LeadHelper.Smethod94(toolPath0[num]);
                    if (!LeadHelper.RotateLeadPoint(leadPoint5, double0, unitPoint0))
                    {
                        return result;
                    }
                    dictionary.Add(num, leadPoint5);
                }
            }
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                int num2 = toolPath0.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id);
                if (num2 != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint_ = toolPath0[num2] as BevelCloseShapeLeadPoint;
                    LeadPoint leadPoint6 = BevelCloseShapeLeadPoint.RotateBevelLeadPoints(BevelCuttingType.Top, camshapeTool0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, configuration0, bool0: false, list0, bevelCloseShapeLeadPoint_);
                    if (leadPoint6 == null)
                    {
                        return result;
                    }
                    leadPoint6.SetLeadObject();
                    dictionary.Add(num2, leadPoint6);
                }
            }
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                int num3 = toolPath0.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id);
                if (num3 != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint_2 = toolPath0[num3] as BevelCloseShapeLeadPoint;
                    LeadPoint leadPoint7 = BevelCloseShapeLeadPoint.RotateBevelLeadPoints(BevelCuttingType.Bottom, camshapeTool0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, configuration0, bool0: false, list0, bevelCloseShapeLeadPoint_2);
                    if (leadPoint7 == null)
                    {
                        return result;
                    }
                    leadPoint7.SetLeadObject();
                    dictionary.Add(num3, leadPoint7);
                }
            }
            foreach (CloseShapeTool closeShapeTool_0 in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (LeadPoint item2 in toolPath0.FindAllLeadPoint(closeShapeTool_0))
                {
                    num = toolPath0.IndexOf(item2);
                    if (num == -1)
                    {
                        continue;
                    }
                    LeadPoint leadPoint8 = item2;
                    if (leadPoint8 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_2)
                    {
                        LeadPoint leadPoint9 = LastCutCloseShapeLeadPoint.RotateLastCutCloseShapeLeadPoints(camshapeTool0, closeShapeTool_0, ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool0: true), configuration0, bool0: true, [], lastCutCloseShapeLeadPoint_2);
                        if (leadPoint9 == null)
                        {
                            return result;
                        }
                        leadPoint9.SetLeadObject();
                        dictionary.Add(num, leadPoint9);
                    }
                    else if (leadPoint8 is MicroJointCloseShapeLeadPoint)
                    {
                        LeadPoint leadPoint10 = MicroJointCloseShapeLeadPoint.RotateMicrojointLeadPoints(camshapeTool0, closeShapeTool_0, configuration0, bool0: true, list0);
                        if (leadPoint10 == null)
                        {
                            return result;
                        }
                        leadPoint10.SetLeadObject();
                        dictionary.Add(num, leadPoint10);
                    }
                    else
                    {
                        LeadPoint? leadPoint11 = LeadHelper.Smethod94(toolPath0[num]);
                        if (!LeadHelper.RotateLeadPoint(leadPoint11, double0, unitPoint0))
                        {
                            return result;
                        }
                        dictionary.Add(num, leadPoint11);
                    }
                }
                if (closeShapeTool_0.TopBevelCloseShape != null)
                {
                    int num4 = toolPath0.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id);
                    if (num4 != -1)
                    {
                        BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint_3 = toolPath0[num4] as BevelCloseShapeLeadPoint;
                        LeadPoint leadPoint12 = BevelCloseShapeLeadPoint.RotateBevelLeadPoints(BevelCuttingType.Top, camshapeTool0, closeShapeTool_0, closeShapeTool_0.TopBevelCloseShape, configuration0, bool0: true, [], bevelCloseShapeLeadPoint_3);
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
                int num5 = toolPath0.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id);
                if (num5 != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint_4 = toolPath0[num5] as BevelCloseShapeLeadPoint;
                    LeadPoint leadPoint13 = BevelCloseShapeLeadPoint.RotateBevelLeadPoints(BevelCuttingType.Bottom, camshapeTool0, closeShapeTool_0, closeShapeTool_0.BottomBevelCloseShape, configuration0, bool0: true, [], bevelCloseShapeLeadPoint_4);
                    if (leadPoint13 == null)
                    {
                        return result;
                    }
                    leadPoint13.SetLeadObject();
                    dictionary.Add(num5, leadPoint13);
                }
            }
            foreach (CloseShapeTool markingShape in camshapeTool0.CAMShapeParam.MarkingShapes)
            {
                LeadPoint leadPoint14 = toolPath0.FindLeadPoint(markingShape);
                if (leadPoint14 != null)
                {
                    LeadPoint? leadPoint15 = LeadHelper.Smethod94(leadPoint14);
                    if (!LeadHelper.RotateLeadPoint(leadPoint15, double0, unitPoint0))
                    {
                        return result;
                    }
                    dictionary.Add(toolPath0.IndexOf(leadPoint14), leadPoint15);
                }
            }
            foreach (CloseShapeTool openShape in camshapeTool0.CAMShapeParam.OpenShapes)
            {
                LeadPoint leadPoint16 = toolPath0.FindLeadPoint(openShape);
                if (leadPoint16 != null)
                {
                    LeadPoint? leadPoint17 = LeadHelper.Smethod94(leadPoint16);
                    if (!LeadHelper.RotateLeadPoint(leadPoint17, double0, unitPoint0))
                    {
                        return result;
                    }
                    dictionary.Add(toolPath0.IndexOf(leadPoint16), leadPoint17);
                }
            }
            foreach (IDrawObject commonCutObject in camshapeTool0.CAMShapeParam.CommonCutObjects)
            {
                LeadPoint leadPoint18 = toolPath0.FindLeadPoint(commonCutObject);
                if (leadPoint18 != null)
                {
                    LeadPoint? leadPoint19 = LeadHelper.Smethod94(leadPoint18);
                    if (!LeadHelper.RotateLeadPoint(leadPoint19, double0, unitPoint0))
                    {
                        return result;
                    }
                    dictionary.Add(toolPath0.IndexOf(leadPoint18), leadPoint19);
                }
            }
            return Tuple.Create(item1: true, dictionary);
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(RemnantTool remnantTool0, ToolPath toolPath0, double double0, UnitPoint unitPoint0)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ArgumentNullException.ThrowIfNull(toolPath0);
            if (toolPath0.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            LeadPoint leadPoint = toolPath0.FindLeadPoint(remnantTool0);
            if (leadPoint == null)
            {
                return result;
            }
            LeadPoint? leadPoint2 = LeadHelper.Smethod94(leadPoint);
            if (!leadPoint2.Rotate(double0, unitPoint0))
            {
                return result;
            }
            dictionary.Add(toolPath0.IndexOf(leadPoint), leadPoint2);
            return Tuple.Create(item1: true, dictionary);
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(TextMarkTool textMarkTool0, ToolPath toolPath0, double double0, UnitPoint unitPoint0)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ArgumentNullException.ThrowIfNull(toolPath0);
            if (toolPath0.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            ArgumentNullException.ThrowIfNull(textMarkTool0);
            foreach (CloseShapeTool textMarkCloseShape in textMarkTool0.TextMarkToolParam.TextMarkCloseShapes)
            {
                LeadPoint leadPoint = toolPath0.FindLeadPoint(textMarkCloseShape);
                if (leadPoint != null)
                {
                    LeadPoint? leadPoint2 = LeadHelper.Smethod94(leadPoint);
                    if (leadPoint2.Rotate(double0, unitPoint0))
                    {
                        dictionary.Add(toolPath0.IndexOf(leadPoint), leadPoint2);
                        continue;
                    }
                    return result;
                }
                return result;
            }
            return Tuple.Create(item1: true, dictionary);
        }

    }
}
