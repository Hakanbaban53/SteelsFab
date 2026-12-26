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
        public static void RotateSelectedOnly(CommonCanvas commonCanvas, double rotationAngle)
        {
            ArgumentNullException.ThrowIfNull(commonCanvas);
            commonCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight([.. commonCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()]);
            UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
            RotateParts(commonCanvas, [.. commonCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()], rotationAngle);
            commonCanvas.DataModel.SetUndoRedoRotatedShapes([.. from camShape in commonCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()
                                                                 select camShape.UniqueID], rotationAngle, referencePoint);
            DimensionUpdateHelper.RotationAngle = rotationAngle;
            DimensionUpdateHelper.ReferencePoint = referencePoint;
            commonCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        public static void RotateParts(CommonCanvas commonCanvas, IReadOnlyList<CAMShapeTool> camShapes, double rotationAngle)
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
            ArgumentNullException.ThrowIfNull(commonCanvas);
            commonCanvas.MCommandHelper.HandleRotate(rotationAngle, unitPoint, list);
            boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
            UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            UnitPoint thirdUnitPoint = unitPoint - otherUnitPoint;
            list.ForEach(secondDrawObject =>
            {
                secondDrawObject.Move(thirdUnitPoint);
            });
            if (commonCanvas is CamCanvas wPFCamCanvas)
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

        public static void RotateParts(CamCanvas? camCanvas, List<CAMShapeTool> camShapes, double rotationAngle, UnitPoint referencePoint, bool isUndoable, bool includeLeads = false, bool keepSelection = true)
        {
            if (camShapes.IsNullOrEmpty())
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(camCanvas);
            bool isCommandBunchStarted = camCanvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted;
            if (isUndoable && !isCommandBunchStarted)
            {
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            }
            List<CompositeDimensionTool> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                cAMShapeTool.UpdateMeasurementsAndLocation();
                List<CompositeDimensionTool> associatedDimensions = DimensionHelper.FindAssociatedDimensions(cAMShapeTool, list);
                if (associatedDimensions.IsNullOrEmpty())
                {
                    associatedDimensions = DimensionHelper.FindAssociatedDimensions(camCanvas, cAMShapeTool);
                    if (!associatedDimensions.IsNullOrEmpty())
                    {
                        for (int j = 0; j < associatedDimensions.Count; j++)
                        {
                            CompositeDimensionTool dimensionToolV = associatedDimensions[j];
                            dimensionToolV.RotateDimension(rotationAngle, referencePoint);
                            if (isUndoable)
                            {
                                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimensionToolV.Id, rotationAngle, referencePoint));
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
                    camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(cAMShapeTool.UniqueID, rotationAngle, referencePoint, rotateLeadPoint: false));
                }
                cAMShapeTool.UpdateMeasurementsAndLocation();
                if (!camCanvas.ToolPath.RotateLeadPoints(camCanvas, cAMShapeTool, rotationAngle, referencePoint, isUndoable, keepSelection))
                {
                    camCanvas.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool);
                }
            }

            if (includeLeads)
            {
                RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(camShapes);
                UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
                UnitPoint empty = referencePoint - unitPoint;
                if (camCanvas.CurrentCommand is MoveCommand moveCommand)
                {
                    moveCommand.OffsetToMaintainReferencePointLocation = empty;
                }
                for (int k = 0; k < list.Count; k++)
                {
                    CompositeDimensionTool otherDimensionToolV = list[k];
                    otherDimensionToolV.MoveDimension(empty);
                    if (isUndoable)
                    {
                        camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveDimensionSingle(empty, otherDimensionToolV.Id));
                    }
                }
                for (int l = 0; l < camShapes.Count; l++)
                {
                    CAMShapeTool camShapeTool = camShapes[l];
                    camShapeTool.Move(empty);
                    camShapeTool.UpdateMeasurementsAndLocation();
                    camCanvas.ToolPath.MoveLeadPoint(camShapeTool, empty);
                    if (isUndoable)
                    {
                        camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveSingle(empty, camShapeTool.UniqueID));
                    }
                }
            }
            LoopHelper.RemoveIntersectingLoops(camCanvas, camShapes);
            if (isUndoable && !isCommandBunchStarted)
            {
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            foreach (CAMShapeTool item in camShapes)
            {
                item.UpdateInRTree();
            }
            foreach (CompositeDimensionTool compositeDimension in list)
            {
                compositeDimension.UpdateInRTree();
            }
            camCanvas.DataModel.UpdateRTree();
        }

        public static void RotateParts(CamCanvas? camCanvas, List<CAMShapeTool> camShapes, double degree, bool isUndoable, bool includeLeads = false)
        {
            if (!camShapes.IsNullOrEmpty())
            {
                RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(camShapes);
                UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangleLight);
                ArgumentNullException.ThrowIfNull(camCanvas);
                if (camCanvas.CurrentCommand is MoveCommand moveCommand)
                {
                    moveCommand.RotationReferencePoint = unitPoint;
                    moveCommand.MousePointAtTypeOfRotation = camCanvas.MousePoint;
                }
                RotateParts(camCanvas, camShapes, degree, unitPoint, isUndoable, includeLeads);
            }
        }

        public static void RotateWholeSheet(double degree, RectangleF rectangle, IReadOnlyList<UsedPortionTool> usedPortions, List<CAMShapeTool> camShapes, CamCanvas camCanvas)
        {
            UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(rectangle);
            RectangleF rectangleF = RectangleHelper.Rotate(degree, otherUnitPoint, rectangle);
            List<UnitPoint> rectanglePoints = RectangleHelper.GetRectanglePoints(rectangleF);
            UnitPoint unitPoint = (from corner in rectanglePoints
                                   orderby corner.X, corner.Y
                                   select corner).FirstOrDefault();
            UnitPoint thirdUnitPoint = new UnitPoint(rectangle.Location) - unitPoint;
            string fileName = SheetHelper.GetFileName();
            _ = SheetHelper.SaveSheet(camCanvas, fileName);
            ArgumentNullException.ThrowIfNull(camCanvas);
            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                camCanvas.DataModel.UndoRedoBuffer.Clear();
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(camCanvas.OriginPoint, otherUnitPoint, degree);
                if (!thirdUnitPoint.IsEmpty)
                {
                    rotatedPoint += thirdUnitPoint;
                }
                camCanvas.UpdateOriginPoint(rotatedPoint);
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
                camCanvas.DataModel.InformerLayer.DeleteAll();
                camCanvas.DataModel.InformerLayer.AddObject([.. usedPortions.Cast<IDrawObject>()]);
                if (!camShapes.IsNullOrEmpty())
                {
                    LeadPoint? leadPoint = camCanvas.ToolPath.FirstOrDefault();
                    if (leadPoint is not null and OriginLeadPoint)
                    {
                        if (leadPoint.Clone() is OriginLeadPoint originLeadPoint)
                        {
                            originLeadPoint.ChangeOrigin(camCanvas.OriginPoint);
                            LeadHelper.ReplaceLeadPointWithUndo(camCanvas, camCanvas.ToolPath, leadPoint, originLeadPoint, 0);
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
                            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints = GetRotatedLeadPoints(cAMShapeTool, camShapes, camCanvas.ToolPath, camCanvas.ConfigurationSettings, degree, otherUnitPoint);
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
                                    LeadHelper.ReplaceLeadPointsWithUndo(camCanvas, camCanvas.ToolPath, rotatedLeadPoints.Item2, recordUndo: false);
                                }
                            }
                            else
                            {
                                camCanvas.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool);
                            }
                            cAMShapeTool.UpdateMeasurementsAndLocation();
                        }
                    }
                    camCanvas.DataModel.ActiveLayer.DeleteAll();
                    camCanvas.DataModel.ActiveLayer.AddObject([.. camShapes.Cast<IDrawObject>()]);
                    camCanvas.ToolPath.UpdateToolPathDrawing();
                }
                if (!camCanvas.RemnantShapes.IsNullOrEmpty())
                {
                    List<RemnantTool> list = [.. camCanvas.RemnantShapes];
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
                            Tuple<bool, Dictionary<int, LeadPoint>> otherRotatedLeadPoints = GetRotatedLeadPoints(remnantTool, camCanvas.ToolPath, degree, otherUnitPoint);
                            if (otherRotatedLeadPoints.Item1)
                            {
                                if (!otherRotatedLeadPoints.Item2.IsNullOrEmpty())
                                {
                                    if (!thirdUnitPoint.IsEmpty)
                                    {
                                        foreach (KeyValuePair<int, LeadPoint> rotatedEntry in otherRotatedLeadPoints.Item2)
                                        {
                                            _ = rotatedEntry.Value.Move(thirdUnitPoint);
                                        }
                                    }
                                    LeadHelper.ReplaceLeadPointsWithUndo(camCanvas, camCanvas.ToolPath, otherRotatedLeadPoints.Item2, recordUndo: false);
                                }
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
                    List<TextMarkTool> textMarks = [.. camCanvas.RemanantMarkingTexts];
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
                            Tuple<bool, Dictionary<int, LeadPoint>> secondRotatedLeadPoints = GetRotatedLeadPoints(textMarkTool, camCanvas.ToolPath, degree, otherUnitPoint);
                            if (secondRotatedLeadPoints.Item1 && !secondRotatedLeadPoints.Item2.IsNullOrEmpty())
                            {
                                if (!thirdUnitPoint.IsEmpty)
                                {
                                    foreach (KeyValuePair<int, LeadPoint> secondRotatedEntry in secondRotatedLeadPoints.Item2)
                                    {
                                        _ = secondRotatedEntry.Value.Move(thirdUnitPoint);
                                    }
                                }
                                LeadHelper.ReplaceLeadPointsWithUndo(camCanvas, camCanvas.ToolPath, secondRotatedLeadPoints.Item2, recordUndo: false);
                            }
                        }
                    }
                }
            });
            camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoWholeSheet(fileName));
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(CAMShapeTool camShapeTool, List<CAMShapeTool> camShapes, ToolPath toolPath, Configuration configuration, double degree, UnitPoint unitPoint)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ArgumentNullException.ThrowIfNull(toolPath);
            if (toolPath.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            camShapes = [.. camShapes.Where(cAMShapeTool => cAMShapeTool.UniqueID != camShapeTool.UniqueID)];
            int num = -1;
            ArgumentNullException.ThrowIfNull(camShapeTool);
            foreach (LeadPoint item in toolPath.FindAllLeadPoint(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()))
            {
                num = toolPath.IndexOf(item);
                if (num == -1)
                {
                    continue;
                }
                LeadPoint leadPoint = item;
                if (leadPoint is LastCutCloseShapeLeadPoint otherLastCutCloseShapeLeadPoint)
                {
                    LeadPoint? transformedLastCutLead = LastCutCloseShapeLeadPoint.CreateTransformedLastCutLead(camShapeTool, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), ShapeHelper.CloneCloseShapeWithSameId(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), includeBevels: true), configuration, allowIntersection: false, camShapes, otherLastCutCloseShapeLeadPoint);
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
                        LeadPoint? transformedMicroJointLead = MicroJointCloseShapeLeadPoint.CreateTransformedMicroJointLead(camShapeTool, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), configuration, isCopy: false, camShapes);
                        if (transformedMicroJointLead == null)
                        {
                            return result;
                        }
                        transformedMicroJointLead.SetLeadObject();
                        dictionary.Add(num, transformedMicroJointLead);
                    }
                    else if (leadPoint is OuterCloseShapeLeadPoint)
                    {
                        LeadPoint? transformedOuterLead = OuterCloseShapeLeadPoint.CreateTransformedOuterLead(camShapeTool, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), configuration, camShapes);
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
                    if (LeadHelper.CloneLeadPoint(toolPath[num]) is not { } otherLeadPoint
                        || !LeadHelper.RotateLeadPoint(otherLeadPoint, degree, unitPoint))
                    {
                        return result;
                    }
                    dictionary.Add(num, otherLeadPoint);
                }
            }
            if (camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape is { } topBevelCloseShape)
            {
                int index = toolPath.FindIndex(secondLeadPoint => secondLeadPoint.OriginalDrawObject != null && secondLeadPoint.RequireOriginalDrawObject().Id == topBevelCloseShape.Id);
                if (index != -1)
                {
                    BevelCloseShapeLeadPoint? secondBevelCloseShapeLeadPoint = toolPath[index] as BevelCloseShapeLeadPoint;
                    LeadPoint? transformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Top, camShapeTool, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), topBevelCloseShape, configuration, isInner: false, camShapes, secondBevelCloseShapeLeadPoint);
                    if (transformedBevelLead == null)
                    {
                        return result;
                    }
                    transformedBevelLead.SetLeadObject();
                    dictionary.Add(index, transformedBevelLead);
                }
            }
            if (camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape is { } bottomBevelCloseShape)
            {
                int sideIndex = toolPath.FindIndex(fifthLeadPoint => fifthLeadPoint.OriginalDrawObject != null && fifthLeadPoint.RequireOriginalDrawObject().Id == bottomBevelCloseShape.Id);
                if (sideIndex != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = toolPath[sideIndex] as BevelCloseShapeLeadPoint;
                    LeadPoint? otherTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Bottom, camShapeTool, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), bottomBevelCloseShape, configuration, isInner: false, camShapes, bevelCloseShapeLeadPoint);
                    if (otherTransformedBevelLead == null)
                    {
                        return result;
                    }
                    otherTransformedBevelLead.SetLeadObject();
                    dictionary.Add(sideIndex, otherTransformedBevelLead);
                }
            }
            foreach (CloseShapeTool closeShape in camShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (LeadPoint thirdLeadPoint in toolPath.FindAllLeadPoint(closeShape))
                {
                    num = toolPath.IndexOf(thirdLeadPoint);
                    if (num == -1)
                    {
                        continue;
                    }
                    LeadPoint fourthLeadPoint = thirdLeadPoint;
                    if (fourthLeadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                    {
                        LeadPoint? otherTransformedLastCutLead = LastCutCloseShapeLeadPoint.CreateTransformedLastCutLead(camShapeTool, closeShape, ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true), configuration, allowIntersection: true, [], lastCutCloseShapeLeadPoint);
                        if (otherTransformedLastCutLead == null)
                        {
                            return result;
                        }
                        otherTransformedLastCutLead.SetLeadObject();
                        dictionary.Add(num, otherTransformedLastCutLead);
                    }
                    else if (fourthLeadPoint is MicroJointCloseShapeLeadPoint)
                    {
                        LeadPoint? otherTransformedMicroJointLead = MicroJointCloseShapeLeadPoint.CreateTransformedMicroJointLead(camShapeTool, closeShape, configuration, isCopy: true, camShapes);
                        if (otherTransformedMicroJointLead == null)
                        {
                            return result;
                        }
                        otherTransformedMicroJointLead.SetLeadObject();
                        dictionary.Add(num, otherTransformedMicroJointLead);
                    }
                    else
                    {
                        if (LeadHelper.CloneLeadPoint(toolPath[num]) is not { } sixthLeadPoint
                            || !LeadHelper.RotateLeadPoint(sixthLeadPoint, degree, unitPoint))
                        {
                            return result;
                        }
                        dictionary.Add(num, sixthLeadPoint);
                    }
                }
                if (closeShape.TopBevelCloseShape != null)
                {
                    int secondSideIndex = toolPath.FindIndex(seventhLeadPoint => seventhLeadPoint.OriginalDrawObject != null && seventhLeadPoint.RequireOriginalDrawObject().Id == closeShape.TopBevelCloseShape.Id);
                    if (secondSideIndex != -1)
                    {
                        BevelCloseShapeLeadPoint? otherBevelCloseShapeLeadPoint = toolPath[secondSideIndex] as BevelCloseShapeLeadPoint;
                        LeadPoint? thirdTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Top, camShapeTool, closeShape, closeShape.TopBevelCloseShape, configuration, isInner: true, [], otherBevelCloseShapeLeadPoint);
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
                int thirdSideIndex = toolPath.FindIndex(eighthLeadPoint => eighthLeadPoint.OriginalDrawObject != null && eighthLeadPoint.RequireOriginalDrawObject().Id == closeShape.BottomBevelCloseShape.Id);
                if (thirdSideIndex != -1)
                {
                    BevelCloseShapeLeadPoint? thirdBevelCloseShapeLeadPoint = toolPath[thirdSideIndex] as BevelCloseShapeLeadPoint;
                    LeadPoint? fourthTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Bottom, camShapeTool, closeShape, closeShape.BottomBevelCloseShape, configuration, isInner: true, [], thirdBevelCloseShapeLeadPoint);
                    if (fourthTransformedBevelLead == null)
                    {
                        return result;
                    }
                    fourthTransformedBevelLead.SetLeadObject();
                    dictionary.Add(thirdSideIndex, fourthTransformedBevelLead);
                }
            }
            foreach (CloseShapeTool markingShape in camShapeTool.CAMShapeParam.MarkingShapes)
            {
                LeadPoint? ninthLeadPoint = toolPath.FindLeadPoint(markingShape);
                if (ninthLeadPoint != null)
                {
                    if (LeadHelper.CloneLeadPoint(ninthLeadPoint) is not { } tenthLeadPoint
                        || !LeadHelper.RotateLeadPoint(tenthLeadPoint, degree, unitPoint))
                    {
                        return result;
                    }
                    dictionary.Add(toolPath.IndexOf(ninthLeadPoint), tenthLeadPoint);
                }
            }
            foreach (CloseShapeTool openShape in camShapeTool.CAMShapeParam.OpenShapes)
            {
                LeadPoint? eleventhLeadPoint = toolPath.FindLeadPoint(openShape);
                if (eleventhLeadPoint != null)
                {
                    if (LeadHelper.CloneLeadPoint(eleventhLeadPoint) is not { } twelfthLeadPoint
                        || !LeadHelper.RotateLeadPoint(twelfthLeadPoint, degree, unitPoint))
                    {
                        return result;
                    }
                    dictionary.Add(toolPath.IndexOf(eleventhLeadPoint), twelfthLeadPoint);
                }
            }
            foreach (IDrawObject commonCutObject in camShapeTool.CAMShapeParam.CommonCutObjects)
            {
                LeadPoint? leadPoint18 = toolPath.FindLeadPoint(commonCutObject);
                if (leadPoint18 != null)
                {
                    if (LeadHelper.CloneLeadPoint(leadPoint18) is not { } leadPoint19
                        || !LeadHelper.RotateLeadPoint(leadPoint19, degree, unitPoint))
                    {
                        return result;
                    }
                    dictionary.Add(toolPath.IndexOf(leadPoint18), leadPoint19);
                }
            }
            return Tuple.Create(item1: true, dictionary);
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(RemnantTool remnantTool, ToolPath toolPath, double degree, UnitPoint unitPoint)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ArgumentNullException.ThrowIfNull(toolPath);
            if (toolPath.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            LeadPoint? leadPoint = toolPath.FindLeadPoint(remnantTool);
            if (leadPoint == null)
            {
                return result;
            }
            if (LeadHelper.CloneLeadPoint(leadPoint) is not { } otherLeadPoint || !otherLeadPoint.Rotate(degree, unitPoint))
            {
                return result;
            }
            dictionary.Add(toolPath.IndexOf(leadPoint), otherLeadPoint);
            return Tuple.Create(item1: true, dictionary);
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetRotatedLeadPoints(TextMarkTool textMarkTool, ToolPath toolPath, double degree, UnitPoint unitPoint)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ArgumentNullException.ThrowIfNull(toolPath);
            if (toolPath.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            ArgumentNullException.ThrowIfNull(textMarkTool);
            foreach (CloseShapeTool textMarkCloseShape in textMarkTool.TextMarkToolParam.TextMarkCloseShapes)
            {
                LeadPoint? leadPoint = toolPath.FindLeadPoint(textMarkCloseShape);
                if (leadPoint != null)
                {
                    if (LeadHelper.CloneLeadPoint(leadPoint) is { } otherLeadPoint && otherLeadPoint.Rotate(degree, unitPoint))
                    {
                        dictionary.Add(toolPath.IndexOf(leadPoint), otherLeadPoint);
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
