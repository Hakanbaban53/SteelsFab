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
            wpfcommonCanvas0.DataModel.SetUndoRedoRotatedShapes([.. from camShape in wpfcommonCanvas0.DataModel.SelectedObjects.OfType<CAMShapeTool>()
                                                                 select camShape.UniqueID], rotationAngle, referencePoint);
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
            UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            UnitPoint thirdUnitPoint = unitPoint - otherUnitPoint;
            list.ForEach(drawObject2 =>
            {
                drawObject2.Move(thirdUnitPoint);
            });
            if (wpfcommonCanvas0 is CamCanvas wPFCamCanvas)
            {
                foreach (IDrawObject otherDrawObject in list)
                {
                    if (otherDrawObject is CAMShapeTool cAMShape)
                    {
                        wPFCamCanvas.ToolPath.MoveLeadPoint(cAMShape, thirdUnitPoint);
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

        public static void RotateParts(CamCanvas? wpfcamCanvas0, List<CAMShapeTool> camShapes, double rotationAngle, UnitPoint referencePoint, bool isUndoable, bool includeLeads = false, bool keepSelection = true)
        {
            if (camShapes.IsNullOrEmpty())
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            bool isCommandBunchStarted = wpfcamCanvas0.DataModel.UndoRedoBuffer.IsCommandBunchStarted;
            if (isUndoable && !isCommandBunchStarted)
            {
                wpfcamCanvas0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            }
            List<CompositeDimensionTool> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                cAMShapeTool.UpdateMeasurementsAndLocation();
                List<CompositeDimensionTool> associatedDimensions = DimensionHelper.FindAssociatedDimensions(cAMShapeTool, list);
                if (associatedDimensions.IsNullOrEmpty())
                {
                    associatedDimensions = DimensionHelper.FindAssociatedDimensions(wpfcamCanvas0, cAMShapeTool);
                    if (!associatedDimensions.IsNullOrEmpty())
                    {
                        for (int j = 0; j < associatedDimensions.Count; j++)
                        {
                            CompositeDimensionTool dimensionToolV = associatedDimensions[j];
                            dimensionToolV.RotateDimension(rotationAngle, referencePoint);
                            if (isUndoable)
                            {
                                wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimensionToolV.Id, rotationAngle, referencePoint));
                            }
                            list.Add(dimensionToolV);
                        }
                    }
                }
                _ = RotateShapeExtended(rotationAngle, referencePoint, cAMShapeTool);
                if (cAMShapeTool.OffsettedPart != null)
                {
                    cAMShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
                    _ = RotateShapeExtended(rotationAngle, referencePoint, cAMShapeTool.OffsettedPart);
                    if (cAMShapeTool.OffsettedPart.TopBevelCloseShape != null)
                    {
                        _ = RotateShapeExtended(rotationAngle, referencePoint, cAMShapeTool.OffsettedPart.TopBevelCloseShape);
                    }
                    if (cAMShapeTool.OffsettedPart.BottomBevelCloseShape != null)
                    {
                        _ = RotateShapeExtended(rotationAngle, referencePoint, cAMShapeTool.OffsettedPart.BottomBevelCloseShape);
                    }
                }
                if (isUndoable)
                {
                    wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(cAMShapeTool.UniqueID, rotationAngle, referencePoint, rotateLeadPoint: false));
                }
                cAMShapeTool.UpdateMeasurementsAndLocation();
                if (!wpfcamCanvas0.ToolPath.RotateLeadPoints(wpfcamCanvas0, cAMShapeTool, rotationAngle, referencePoint, isUndoable, keepSelection))
                {
                    wpfcamCanvas0.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool);
                }
            }

            if (includeLeads)
            {
                RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(camShapes);
                UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
                UnitPoint empty = referencePoint - unitPoint;
                if (wpfcamCanvas0.CurrentCommand is MoveCommand moveCommand)
                {
                    moveCommand.OffsetToMaintainReferencePointLocation = empty;
                }
                for (int k = 0; k < list.Count; k++)
                {
                    CompositeDimensionTool dimensionToolV2 = list[k];
                    dimensionToolV2.MoveDimension(empty);
                    if (isUndoable)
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
                    if (isUndoable)
                    {
                        wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveSingle(empty, cAMShapeTool2.UniqueID));
                    }
                }
            }
            LoopHelper.RemoveIntersectingLoops(wpfcamCanvas0, camShapes);
            if (isUndoable && !isCommandBunchStarted)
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

        public static void RotateParts(CamCanvas? wpfcamCanvas0, List<CAMShapeTool> camShapes, double degree, bool isUndoable, bool includeLeads = false)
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
                RotateParts(wpfcamCanvas0, camShapes, degree, unitPoint, isUndoable, includeLeads);
            }
        }

        public static void RotateWholeSheet(double degree, RectangleF rectangle, IReadOnlyList<UsedPortionTool> usedPortions, List<CAMShapeTool> camShapes, CamCanvas wpfcamCanvas0)
        {
            UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(rectangle);
            RectangleF rectangleF = RectangleHelper.Rotate(degree, otherUnitPoint, rectangle);
            List<UnitPoint> rectanglePoints = RectangleHelper.GetRectanglePoints(rectangleF);
            UnitPoint unitPoint = (from corner in rectanglePoints
                                   orderby corner.X, corner.Y
                                   select corner).FirstOrDefault();
            UnitPoint thirdUnitPoint = new UnitPoint(rectangle.Location) - unitPoint;
            string fileName = SheetHelper.GetFileName();
            _ = SheetHelper.SaveSheet(wpfcamCanvas0, fileName);
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            wpfcamCanvas0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                wpfcamCanvas0.DataModel.UndoRedoBuffer.Clear();
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(wpfcamCanvas0.OriginPoint, otherUnitPoint, degree);
                if (!thirdUnitPoint.IsEmpty)
                {
                    rotatedPoint += thirdUnitPoint;
                }
                wpfcamCanvas0.UpdateOriginPoint(rotatedPoint);
                for (int i = 0; i < usedPortions.Count; i++)
                {
                    UsedPortionTool usedPortionTool = usedPortions[i];
                    if (usedPortionTool != null)
                    {
                        usedPortionTool.RotateShape(degree, otherUnitPoint);
                        if (!thirdUnitPoint.IsEmpty)
                        {
                            usedPortionTool.Move(thirdUnitPoint);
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
                            cAMShapeTool.RotateShape(degree, otherUnitPoint);
                            cAMShapeTool.OffsettedPart?.RotateShape(degree, otherUnitPoint);
                            if (!thirdUnitPoint.IsEmpty)
                            {
                                cAMShapeTool.Move(thirdUnitPoint);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints = GetRotatedLeadPoints(cAMShapeTool, camShapes, wpfcamCanvas0.ToolPath, wpfcamCanvas0.ConfigurationSettings, degree, otherUnitPoint);
                            if (rotatedLeadPoints.Item1)
                            {
                                if (!rotatedLeadPoints.Item2.IsNullOrEmpty())
                                {
                                    if (!thirdUnitPoint.IsEmpty)
                                    {
                                        foreach (KeyValuePair<int, LeadPoint> item in rotatedLeadPoints.Item2)
                                        {
                                            _ = item.Value.Move(thirdUnitPoint);
                                        }
                                    }
                                    LeadHelper.ReplaceLeadPointsWithUndo(wpfcamCanvas0, wpfcamCanvas0.ToolPath, rotatedLeadPoints.Item2, recordUndo: false);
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
                            remnantTool.RotateShape(degree, otherUnitPoint);
                            if (!thirdUnitPoint.IsEmpty)
                            {
                                remnantTool.Move(thirdUnitPoint);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints2 = GetRotatedLeadPoints(remnantTool, wpfcamCanvas0.ToolPath, degree, otherUnitPoint);
                            if (rotatedLeadPoints2.Item1)
                            {
                                if (!rotatedLeadPoints2.Item2.IsNullOrEmpty())
                                {
                                    if (!thirdUnitPoint.IsEmpty)
                                    {
                                        foreach (KeyValuePair<int, LeadPoint> rotatedEntry in rotatedLeadPoints2.Item2)
                                        {
                                            _ = rotatedEntry.Value.Move(thirdUnitPoint);
                                        }
                                    }
                                    LeadHelper.ReplaceLeadPointsWithUndo(wpfcamCanvas0, wpfcamCanvas0.ToolPath, rotatedLeadPoints2.Item2, recordUndo: false);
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
                            textMarkTool.RotateShape(degree, otherUnitPoint);
                            if (!thirdUnitPoint.IsEmpty)
                            {
                                textMarkTool.Move(thirdUnitPoint);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints3 = GetRotatedLeadPoints(textMarkTool, wpfcamCanvas0.ToolPath, degree, otherUnitPoint);
                            if (rotatedLeadPoints3.Item1 && !rotatedLeadPoints3.Item2.IsNullOrEmpty())
                            {
                                if (!thirdUnitPoint.IsEmpty)
                                {
                                    foreach (KeyValuePair<int, LeadPoint> secondRotatedEntry in rotatedLeadPoints3.Item2)
                                    {
                                        _ = secondRotatedEntry.Value.Move(thirdUnitPoint);
                                    }
                                }
                                LeadHelper.ReplaceLeadPointsWithUndo(wpfcamCanvas0, wpfcamCanvas0.ToolPath, rotatedLeadPoints3.Item2, recordUndo: false);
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
                if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint2)
                {
                    LeadPoint? transformedLastCutLead = LastCutCloseShapeLeadPoint.CreateTransformedLastCutLead(camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), ShapeHelper.CloneCloseShapeWithSameId(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), includeBevels: true), configuration0, allowIntersection: false, camShapes, lastCutCloseShapeLeadPoint2);
                    if (transformedLastCutLead == null)
                    {
                        return result;
                    }
                    transformedLastCutLead.SetLeadObject();
                    dictionary.Add(num, transformedLastCutLead);
                }
                else if (LeadPoint.IsOuterLeadWithSideBevelTransition(leadPoint))
                {
                    if (leadPoint is MicroJointCloseShapeLeadPoint)
                    {
                        LeadPoint? transformedMicroJointLead = MicroJointCloseShapeLeadPoint.CreateTransformedMicroJointLead(camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), configuration0, isCopy: false, camShapes);
                        if (transformedMicroJointLead == null)
                        {
                            return result;
                        }
                        transformedMicroJointLead.SetLeadObject();
                        dictionary.Add(num, transformedMicroJointLead);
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
                    if (LeadHelper.CloneLeadPoint(toolPath0[num]) is not { } otherLeadPoint
                        || !LeadHelper.RotateLeadPoint(otherLeadPoint, degree, unitPoint))
                    {
                        return result;
                    }
                    dictionary.Add(num, otherLeadPoint);
                }
            }
            if (camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape is { } topBevelCloseShape)
            {
                int index = toolPath0.FindIndex(leadPoint4 => leadPoint4.OriginalDrawObject != null && leadPoint4.RequireOriginalDrawObject().Id == topBevelCloseShape.Id);
                if (index != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint2 = toolPath0[index] as BevelCloseShapeLeadPoint;
                    LeadPoint? transformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Top, camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), topBevelCloseShape, configuration0, isInner: false, camShapes, bevelCloseShapeLeadPoint2);
                    if (transformedBevelLead == null)
                    {
                        return result;
                    }
                    transformedBevelLead.SetLeadObject();
                    dictionary.Add(index, transformedBevelLead);
                }
            }
            if (camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape is { } bottomBevelCloseShape)
            {
                int sideIndex = toolPath0.FindIndex(leadPoint5 => leadPoint5.OriginalDrawObject != null && leadPoint5.RequireOriginalDrawObject().Id == bottomBevelCloseShape.Id);
                if (sideIndex != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = toolPath0[sideIndex] as BevelCloseShapeLeadPoint;
                    LeadPoint? otherTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Bottom, camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), bottomBevelCloseShape, configuration0, isInner: false, camShapes, bevelCloseShapeLeadPoint);
                    if (otherTransformedBevelLead == null)
                    {
                        return result;
                    }
                    otherTransformedBevelLead.SetLeadObject();
                    dictionary.Add(sideIndex, otherTransformedBevelLead);
                }
            }
            foreach (CloseShapeTool closeShape in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (LeadPoint thirdLeadPoint in toolPath0.FindAllLeadPoint(closeShape))
                {
                    num = toolPath0.IndexOf(thirdLeadPoint);
                    if (num == -1)
                    {
                        continue;
                    }
                    LeadPoint fourthLeadPoint = thirdLeadPoint;
                    if (fourthLeadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                    {
                        LeadPoint? otherTransformedLastCutLead = LastCutCloseShapeLeadPoint.CreateTransformedLastCutLead(camshapeTool0, closeShape, ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true), configuration0, allowIntersection: true, [], lastCutCloseShapeLeadPoint);
                        if (otherTransformedLastCutLead == null)
                        {
                            return result;
                        }
                        otherTransformedLastCutLead.SetLeadObject();
                        dictionary.Add(num, otherTransformedLastCutLead);
                    }
                    else if (fourthLeadPoint is MicroJointCloseShapeLeadPoint)
                    {
                        LeadPoint? otherTransformedMicroJointLead = MicroJointCloseShapeLeadPoint.CreateTransformedMicroJointLead(camshapeTool0, closeShape, configuration0, isCopy: true, camShapes);
                        if (otherTransformedMicroJointLead == null)
                        {
                            return result;
                        }
                        otherTransformedMicroJointLead.SetLeadObject();
                        dictionary.Add(num, otherTransformedMicroJointLead);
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
                    int secondSideIndex = toolPath0.FindIndex(leadPoint6 => leadPoint6.OriginalDrawObject != null && leadPoint6.RequireOriginalDrawObject().Id == closeShape.TopBevelCloseShape.Id);
                    if (secondSideIndex != -1)
                    {
                        BevelCloseShapeLeadPoint? otherBevelCloseShapeLeadPoint = toolPath0[secondSideIndex] as BevelCloseShapeLeadPoint;
                        LeadPoint? thirdTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Top, camshapeTool0, closeShape, closeShape.TopBevelCloseShape, configuration0, isInner: true, [], otherBevelCloseShapeLeadPoint);
                        if (thirdTransformedBevelLead == null)
                        {
                            return result;
                        }
                        thirdTransformedBevelLead.SetLeadObject();
                        dictionary.Add(secondSideIndex, thirdTransformedBevelLead);
                    }
                }
                if (closeShape.BottomBevelCloseShape == null)
                {
                    continue;
                }
                int thirdSideIndex = toolPath0.FindIndex(leadPoint7 => leadPoint7.OriginalDrawObject != null && leadPoint7.RequireOriginalDrawObject().Id == closeShape.BottomBevelCloseShape.Id);
                if (thirdSideIndex != -1)
                {
                    BevelCloseShapeLeadPoint? thirdBevelCloseShapeLeadPoint = toolPath0[thirdSideIndex] as BevelCloseShapeLeadPoint;
                    LeadPoint? fourthTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Bottom, camshapeTool0, closeShape, closeShape.BottomBevelCloseShape, configuration0, isInner: true, [], thirdBevelCloseShapeLeadPoint);
                    if (fourthTransformedBevelLead == null)
                    {
                        return result;
                    }
                    fourthTransformedBevelLead.SetLeadObject();
                    dictionary.Add(thirdSideIndex, fourthTransformedBevelLead);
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
            if (LeadHelper.CloneLeadPoint(leadPoint) is not { } otherLeadPoint || !otherLeadPoint.Rotate(degree, unitPoint))
            {
                return result;
            }
            dictionary.Add(toolPath0.IndexOf(leadPoint), otherLeadPoint);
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
                    if (LeadHelper.CloneLeadPoint(leadPoint) is { } otherLeadPoint && otherLeadPoint.Rotate(degree, unitPoint))
                    {
                        dictionary.Add(toolPath0.IndexOf(leadPoint), otherLeadPoint);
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
