using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class RotationHelper
    {
        public static void RotateSelectedOnly(CommonCanvas wpfcommonCanvas0, double rotationAngle)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            wpfcommonCanvas0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight([.. wpfcommonCanvas0.DataModel.SelectedObjects.OfType<CAMShapeTool>()]);
            UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
            RotateParts(wpfcommonCanvas0, [.. wpfcommonCanvas0.DataModel.SelectedObjects.OfType<CAMShapeTool>()], rotationAngle);
            wpfcommonCanvas0.DataModel.SetUndoRedoRotatedShapes([.. from camshapeTool_0 in wpfcommonCanvas0.DataModel.SelectedObjects.OfType<CAMShapeTool>()
                                                                 select camshapeTool_0.UniqueID], rotationAngle, referencePoint);
            DimensionUpdateHelper.RotationAngle = rotationAngle;
            DimensionUpdateHelper.ReferencePoint = referencePoint;
            wpfcommonCanvas0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        public static void RotateParts(CommonCanvas wpfcommonCanvas0, IReadOnlyList<CAMShapeTool> camShapes, double rotationAngle)
        {
            ArgumentNullException.ThrowIfNull(camShapes);
            if (camShapes.Count == 0)
            {
                return;
            }
            List<IDrawObject> list = [];
            foreach (CAMShapeTool item in camShapes)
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
            wpfcommonCanvas0.MCommandHelper.HandleRotate(rotationAngle, unitPoint, list);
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
                    if (item2 is CAMShapeTool cAMShape)
                    {
                        wPFCamCanvas.ToolPath.MoveLeadPoint(cAMShape, unitPoint_0);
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

        public static bool RotateShapeExtended(double degree, UnitPoint unitPoint, IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            drawObject.RotateShape(degree, unitPoint);
            return true;
        }

        public static void RotateParts(CamCanvas? wpfcamCanvas0, List<CAMShapeTool> camShapes, double rotationAngle, UnitPoint unitPoint0, bool bool0, bool bool1 = false, bool bool2 = true)
        {
            if (camShapes.IsNullOrEmpty())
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
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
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
                            dimensionToolV.RotateDimension(rotationAngle, unitPoint0);
                            if (bool0)
                            {
                                wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimensionToolV.Id, rotationAngle, unitPoint0));
                            }
                            list.Add(dimensionToolV);
                        }
                    }
                }
                _ = RotateShapeExtended(rotationAngle, unitPoint0, cAMShapeTool);
                if (cAMShapeTool.OffsettedPart != null)
                {
                    cAMShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
                    _ = RotateShapeExtended(rotationAngle, unitPoint0, cAMShapeTool.OffsettedPart);
                    if (cAMShapeTool.OffsettedPart.TopBevelCloseShape != null)
                    {
                        _ = RotateShapeExtended(rotationAngle, unitPoint0, cAMShapeTool.OffsettedPart.TopBevelCloseShape);
                    }
                    if (cAMShapeTool.OffsettedPart.BottomBevelCloseShape != null)
                    {
                        _ = RotateShapeExtended(rotationAngle, unitPoint0, cAMShapeTool.OffsettedPart.BottomBevelCloseShape);
                    }
                }
                if (bool0)
                {
                    wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(cAMShapeTool.UniqueID, rotationAngle, unitPoint0, bool0: false));
                }
                cAMShapeTool.UpdateMeasurementsAndLocation();
                if (!wpfcamCanvas0.ToolPath.RotateLeadPoints(wpfcamCanvas0, cAMShapeTool, rotationAngle, unitPoint0, bool0, bool2))
                {
                    wpfcamCanvas0.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool);
                }
            }

            if (bool1)
            {
                RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(camShapes);
                UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
                UnitPoint empty = unitPoint0 - unitPoint;
                if (wpfcamCanvas0.CurrentCommand is MoveCommand moveCommand)
                {
                    moveCommand.OffsetToMaintainReferencePointLocation = empty;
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
                for (int l = 0; l < camShapes.Count; l++)
                {
                    CAMShapeTool cAMShapeTool2 = camShapes[l];
                    cAMShapeTool2.Move(empty);
                    cAMShapeTool2.UpdateMeasurementsAndLocation();
                    wpfcamCanvas0.ToolPath.MoveLeadPoint(cAMShapeTool2, empty);
                    if (bool0)
                    {
                        wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveSingle(empty, cAMShapeTool2.UniqueID));
                    }
                }
            }
            LoopHelper.RemoveIntersectingLoops(wpfcamCanvas0, camShapes);
            if (bool0 && !isCommandBunchStarted)
            {
                wpfcamCanvas0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            foreach (CAMShapeTool item in camShapes)
            {
                item.UpdateInRTree();
            }
            foreach (CompositeDimensionTool compositeDimension in list)
            {
                compositeDimension.UpdateInRTree();
            }
            wpfcamCanvas0.DataModel.UpdateRTree();
        }

        public static void RotateParts(CamCanvas? wpfcamCanvas0, List<CAMShapeTool> camShapes, double degree, bool bool0, bool bool1 = false)
        {
            if (!camShapes.IsNullOrEmpty())
            {
                RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(camShapes);
                UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
                ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
                if (wpfcamCanvas0.CurrentCommand is MoveCommand moveCommand)
                {
                    moveCommand.RotationReferencePoint = unitPoint;
                    moveCommand.MousePointAtTypeOfRotation = wpfcamCanvas0.MousePoint;
                }
                RotateParts(wpfcamCanvas0, camShapes, degree, unitPoint, bool0, bool1);
            }
        }

        public static void RotateWholeSheet(double degree, RectangleF rectangleF0, IReadOnlyList<UsedPortionTool> usedPortions, List<CAMShapeTool> camShapes, CamCanvas wpfcamCanvas0)
        {
            UnitPoint unitPoint_0 = RectangleHelper.RectangleCenterPoint(rectangleF0);
            RectangleF rectangleF = RectangleHelper.Rotate(degree, unitPoint_0, rectangleF0);
            List<UnitPoint> rectanglePoints = RectangleHelper.GetRectanglePoints(rectangleF);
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
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(wpfcamCanvas0.OriginPoint, unitPoint_0, degree);
                if (!unitPoint_1.IsEmpty)
                {
                    rotatedPoint += unitPoint_1;
                }
                wpfcamCanvas0.UpdateOriginPoint(rotatedPoint);
                for (int i = 0; i < usedPortions.Count; i++)
                {
                    UsedPortionTool usedPortionTool = usedPortions[i];
                    if (usedPortionTool != null)
                    {
                        usedPortionTool.RotateShape(degree, unitPoint_0);
                        if (!unitPoint_1.IsEmpty)
                        {
                            usedPortionTool.Move(unitPoint_1);
                        }
                        usedPortionTool.UpdateMeasurementsAndLocation();
                    }
                }
                wpfcamCanvas0.DataModel.InformerLayer.DeleteAll();
                wpfcamCanvas0.DataModel.InformerLayer.AddObject([.. usedPortions.Cast<IDrawObject>()]);
                if (!camShapes.IsNullOrEmpty())
                {
                    LeadPoint? leadPoint = wpfcamCanvas0.ToolPath.FirstOrDefault();
                    if (leadPoint is not null and OriginLeadPoint)
                    {
                        if (leadPoint.Clone() is OriginLeadPoint originLeadPoint)
                        {
                            originLeadPoint.ChangeOrigin(wpfcamCanvas0.OriginPoint);
                            LeadHelper.ReplaceLeadPointWithUndo(wpfcamCanvas0, wpfcamCanvas0.ToolPath, leadPoint, originLeadPoint, 0);
                        }
                    }
                    for (int j = 0; j < camShapes.Count; j++)
                    {
                        CAMShapeTool cAMShapeTool = camShapes[j];
                        if (cAMShapeTool != null)
                        {
                            cAMShapeTool.RotateShape(degree, unitPoint_0);
                            cAMShapeTool.OffsettedPart?.RotateShape(degree, unitPoint_0);
                            if (!unitPoint_1.IsEmpty)
                            {
                                cAMShapeTool.Move(unitPoint_1);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints = GetRotatedLeadPoints(cAMShapeTool, camShapes, wpfcamCanvas0.ToolPath, wpfcamCanvas0.ConfigurationSettings, degree, unitPoint_0);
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
                                    LeadHelper.ReplaceLeadPointsWithUndo(wpfcamCanvas0, wpfcamCanvas0.ToolPath, rotatedLeadPoints.Item2, bool_2: false);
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
                    wpfcamCanvas0.DataModel.ActiveLayer.AddObject([.. camShapes.Cast<IDrawObject>()]);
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
                            remnantTool.RotateShape(degree, unitPoint_0);
                            if (!unitPoint_1.IsEmpty)
                            {
                                remnantTool.Move(unitPoint_1);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints2 = GetRotatedLeadPoints(remnantTool, wpfcamCanvas0.ToolPath, degree, unitPoint_0);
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
                                    LeadHelper.ReplaceLeadPointsWithUndo(wpfcamCanvas0, wpfcamCanvas0.ToolPath, rotatedLeadPoints2.Item2, bool_2: false);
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
                    List<TextMarkTool> textMarks = [.. wpfcamCanvas0.RemanantMarkingTexts];
                    for (int l = 0; l < textMarks.Count; l++)
                    {
                        TextMarkTool textMarkTool = textMarks[l];
                        if (textMarkTool != null)
                        {
                            textMarkTool.RotateShape(degree, unitPoint_0);
                            if (!unitPoint_1.IsEmpty)
                            {
                                textMarkTool.Move(unitPoint_1);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints3 = GetRotatedLeadPoints(textMarkTool, wpfcamCanvas0.ToolPath, degree, unitPoint_0);
                            if (rotatedLeadPoints3.Item1 && !rotatedLeadPoints3.Item2.IsNullOrEmpty())
                            {
                                if (!unitPoint_1.IsEmpty)
                                {
                                    foreach (KeyValuePair<int, LeadPoint> item3 in rotatedLeadPoints3.Item2)
                                    {
                                        _ = item3.Value.Move(unitPoint_1);
                                    }
                                }
                                LeadHelper.ReplaceLeadPointsWithUndo(wpfcamCanvas0, wpfcamCanvas0.ToolPath, rotatedLeadPoints3.Item2, bool_2: false);
                            }
                        }
                    }
                }
            });
            wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoWholeSheet(fileName));
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(CAMShapeTool camshapeTool0, List<CAMShapeTool> camShapes, ToolPath toolPath0, Configuration configuration0, double degree, UnitPoint unitPoint)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ArgumentNullException.ThrowIfNull(toolPath0);
            if (toolPath0.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            camShapes = [.. camShapes.Where(cAMShapeTool => cAMShapeTool.UniqueID != camshapeTool0.UniqueID)];
            int num = -1;
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            foreach (LeadPoint item in toolPath0.FindAllLeadPoint(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer()))
            {
                num = toolPath0.IndexOf(item);
                if (num == -1)
                {
                    continue;
                }
                LeadPoint leadPoint = item;
                if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_)
                {
                    LeadPoint? leadPoint2 = LastCutCloseShapeLeadPoint.CreateTransformedLastCutLead(camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), ShapeHelper.CloneCloseShapeWithSameId(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), bool0: true), configuration0, bool0: false, camShapes, lastCutCloseShapeLeadPoint_);
                    if (leadPoint2 == null)
                    {
                        return result;
                    }
                    leadPoint2.SetLeadObject();
                    dictionary.Add(num, leadPoint2);
                }
                else if (LeadPoint.IsOuterLeadWithSideBevelTransition(leadPoint))
                {
                    if (leadPoint is MicroJointCloseShapeLeadPoint)
                    {
                        LeadPoint? leadPoint3 = MicroJointCloseShapeLeadPoint.CreateTransformedMicroJointLead(camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), configuration0, bool0: false, camShapes);
                        if (leadPoint3 == null)
                        {
                            return result;
                        }
                        leadPoint3.SetLeadObject();
                        dictionary.Add(num, leadPoint3);
                    }
                    else if (leadPoint is OuterCloseShapeLeadPoint)
                    {
                        LeadPoint? transformedOuterLead = OuterCloseShapeLeadPoint.CreateTransformedOuterLead(camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), configuration0, camShapes);
                        if (transformedOuterLead == null)
                        {
                            return result;
                        }
                        transformedOuterLead.SetLeadObject();
                        dictionary.Add(num, transformedOuterLead);
                    }
                }
                else
                {
                    if (LeadHelper.CloneLeadPoint(toolPath0[num]) is not { } leadPoint5
                        || !LeadHelper.RotateLeadPoint(leadPoint5, degree, unitPoint))
                    {
                        return result;
                    }
                    dictionary.Add(num, leadPoint5);
                }
            }
            if (camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape is { } topBevelCloseShape)
            {
                int num2 = toolPath0.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.RequireOriginalDrawObject().Id == topBevelCloseShape.Id);
                if (num2 != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint_ = toolPath0[num2] as BevelCloseShapeLeadPoint;
                    LeadPoint? leadPoint6 = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Top, camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), topBevelCloseShape, configuration0, bool0: false, camShapes, bevelCloseShapeLeadPoint_);
                    if (leadPoint6 == null)
                    {
                        return result;
                    }
                    leadPoint6.SetLeadObject();
                    dictionary.Add(num2, leadPoint6);
                }
            }
            if (camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape is { } bottomBevelCloseShape)
            {
                int num3 = toolPath0.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.RequireOriginalDrawObject().Id == bottomBevelCloseShape.Id);
                if (num3 != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint_2 = toolPath0[num3] as BevelCloseShapeLeadPoint;
                    LeadPoint? leadPoint7 = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Bottom, camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), bottomBevelCloseShape, configuration0, bool0: false, camShapes, bevelCloseShapeLeadPoint_2);
                    if (leadPoint7 == null)
                    {
                        return result;
                    }
                    leadPoint7.SetLeadObject();
                    dictionary.Add(num3, leadPoint7);
                }
            }
            foreach (CloseShapeTool closeShape in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (LeadPoint item2 in toolPath0.FindAllLeadPoint(closeShape))
                {
                    num = toolPath0.IndexOf(item2);
                    if (num == -1)
                    {
                        continue;
                    }
                    LeadPoint leadPoint8 = item2;
                    if (leadPoint8 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                    {
                        LeadPoint? leadPoint9 = LastCutCloseShapeLeadPoint.CreateTransformedLastCutLead(camshapeTool0, closeShape, ShapeHelper.CloneCloseShapeWithSameId(closeShape, bool0: true), configuration0, bool0: true, [], lastCutCloseShapeLeadPoint);
                        if (leadPoint9 == null)
                        {
                            return result;
                        }
                        leadPoint9.SetLeadObject();
                        dictionary.Add(num, leadPoint9);
                    }
                    else if (leadPoint8 is MicroJointCloseShapeLeadPoint)
                    {
                        LeadPoint? leadPoint10 = MicroJointCloseShapeLeadPoint.CreateTransformedMicroJointLead(camshapeTool0, closeShape, configuration0, bool0: true, camShapes);
                        if (leadPoint10 == null)
                        {
                            return result;
                        }
                        leadPoint10.SetLeadObject();
                        dictionary.Add(num, leadPoint10);
                    }
                    else
                    {
                        if (LeadHelper.CloneLeadPoint(toolPath0[num]) is not { } leadPoint11
                            || !LeadHelper.RotateLeadPoint(leadPoint11, degree, unitPoint))
                        {
                            return result;
                        }
                        dictionary.Add(num, leadPoint11);
                    }
                }
                if (closeShape.TopBevelCloseShape != null)
                {
                    int num4 = toolPath0.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.RequireOriginalDrawObject().Id == closeShape.TopBevelCloseShape.Id);
                    if (num4 != -1)
                    {
                        BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint_3 = toolPath0[num4] as BevelCloseShapeLeadPoint;
                        LeadPoint? leadPoint12 = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Top, camshapeTool0, closeShape, closeShape.TopBevelCloseShape, configuration0, bool0: true, [], bevelCloseShapeLeadPoint_3);
                        if (leadPoint12 == null)
                        {
                            return result;
                        }
                        leadPoint12.SetLeadObject();
                        dictionary.Add(num4, leadPoint12);
                    }
                }
                if (closeShape.BottomBevelCloseShape == null)
                {
                    continue;
                }
                int num5 = toolPath0.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.RequireOriginalDrawObject().Id == closeShape.BottomBevelCloseShape.Id);
                if (num5 != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint_4 = toolPath0[num5] as BevelCloseShapeLeadPoint;
                    LeadPoint? leadPoint13 = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Bottom, camshapeTool0, closeShape, closeShape.BottomBevelCloseShape, configuration0, bool0: true, [], bevelCloseShapeLeadPoint_4);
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
                LeadPoint? leadPoint14 = toolPath0.FindLeadPoint(markingShape);
                if (leadPoint14 != null)
                {
                    if (LeadHelper.CloneLeadPoint(leadPoint14) is not { } leadPoint15
                        || !LeadHelper.RotateLeadPoint(leadPoint15, degree, unitPoint))
                    {
                        return result;
                    }
                    dictionary.Add(toolPath0.IndexOf(leadPoint14), leadPoint15);
                }
            }
            foreach (CloseShapeTool openShape in camshapeTool0.CAMShapeParam.OpenShapes)
            {
                LeadPoint? leadPoint16 = toolPath0.FindLeadPoint(openShape);
                if (leadPoint16 != null)
                {
                    if (LeadHelper.CloneLeadPoint(leadPoint16) is not { } leadPoint17
                        || !LeadHelper.RotateLeadPoint(leadPoint17, degree, unitPoint))
                    {
                        return result;
                    }
                    dictionary.Add(toolPath0.IndexOf(leadPoint16), leadPoint17);
                }
            }
            foreach (IDrawObject commonCutObject in camshapeTool0.CAMShapeParam.CommonCutObjects)
            {
                LeadPoint? leadPoint18 = toolPath0.FindLeadPoint(commonCutObject);
                if (leadPoint18 != null)
                {
                    if (LeadHelper.CloneLeadPoint(leadPoint18) is not { } leadPoint19
                        || !LeadHelper.RotateLeadPoint(leadPoint19, degree, unitPoint))
                    {
                        return result;
                    }
                    dictionary.Add(toolPath0.IndexOf(leadPoint18), leadPoint19);
                }
            }
            return Tuple.Create(item1: true, dictionary);
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(RemnantTool remnantTool0, ToolPath toolPath0, double degree, UnitPoint unitPoint)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ArgumentNullException.ThrowIfNull(toolPath0);
            if (toolPath0.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            LeadPoint? leadPoint = toolPath0.FindLeadPoint(remnantTool0);
            if (leadPoint == null)
            {
                return result;
            }
            if (LeadHelper.CloneLeadPoint(leadPoint) is not { } leadPoint2 || !leadPoint2.Rotate(degree, unitPoint))
            {
                return result;
            }
            dictionary.Add(toolPath0.IndexOf(leadPoint), leadPoint2);
            return Tuple.Create(item1: true, dictionary);
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(TextMarkTool textMarkTool0, ToolPath toolPath0, double degree, UnitPoint unitPoint)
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
                LeadPoint? leadPoint = toolPath0.FindLeadPoint(textMarkCloseShape);
                if (leadPoint != null)
                {
                    if (LeadHelper.CloneLeadPoint(leadPoint) is { } leadPoint2 && leadPoint2.Rotate(degree, unitPoint))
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
