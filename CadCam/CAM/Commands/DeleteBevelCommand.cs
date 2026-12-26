using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class DeleteBevelCommand : BaseCommand
    {

        private int selectionKind;

        private int removalType = -1;

        private string selectedPartId = string.Empty;

        private Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>>? closeShapeBevelShapeIndexMapping;

        private Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>>? innerCloseShapeBevelShapeIndexMapping;

        public Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>> CloseShapeBevelShapeIndexMapping
        {
            get => closeShapeBevelShapeIndexMapping ?? throw new UnreachableException("CloseShapeBevelShapeIndexMapping has no value."); set => closeShapeBevelShapeIndexMapping = value;
        }

        public Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> InnerCloseShapeBevelShapeIndexMapping
        {
            get => innerCloseShapeBevelShapeIndexMapping ?? throw new UnreachableException("InnerCloseShapeBevelShapeIndexMapping has no value."); set => innerCloseShapeBevelShapeIndexMapping = value;
        }

        public DeleteBevelCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            CamCanvas? camCanvas = CurrentCanvas as CamCanvas;
            bool flag = false;
            CAMShapeTool? camShape = null;
            List<string> edgeIds = [];
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    if (CurrentCanvas.DataModel.SelectedCount == 0)
                    {
                        SetEdgeSelectionMode(camCanvas ?? throw new UnreachableException("camCanvas has no value."), isBevelEdgeSelectionModeOn: true);
                        camCanvas.IsBevelEdgeSelectionModeOn = true;
                        return;
                    }
                    if ((camCanvas ?? throw new UnreachableException("camCanvas has no value.")).DataModel.SelectedCount > 1)
                    {
                        camCanvas.IsBevelEdgeSelectionModeOn = false;
                        SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn: false);
                        return;
                    }
                    if (camCanvas.DataModel.SelectedObjects.First() is CAMShapeTool)
                    {
                        flag = false;
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        CAMShapeTool? cAMShapeTool = (camCanvas ?? throw new UnreachableException("camCanvas has no value.")).DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
                        if (cAMShapeTool == null && camCanvas.DataModel.SelectedObjects.Any())
                        {
                            flag = true;
                            break;
                        }
                        flag = false;
                        camShape = cAMShapeTool;
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            bool isBevelEdgeSelectionModeOn = (camCanvas ?? throw new UnreachableException("camCanvas has no value.")).IsBevelEdgeSelectionModeOn;
            if (flag)
            {
                if (!HasAnyBevel([.. camCanvas.DataModel.SelectedObjects]))
                {
                    FinishEdgeSelection();
                    await CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL"), CurrentCanvas.GetUIMessage("BEVEL"), MessageBoxIcon.Information).ConfigureAwait(true);
                    return;
                }
                camShape = (from camShapeTool in camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                            where camShapeTool.UniqueID == camCanvas.CurrentBevelCamShapeId
                            select camShapeTool).FirstOrDefault();
                camCanvas.DataModel.SelectedObjects.ToList().ForEach(drawObject =>
                {
                    edgeIds.Add(drawObject.Id);
                });
                selectionKind = 0;
            }
            else
            {
                camShape = camCanvas.DataModel.SelectedObjects.First() as CAMShapeTool;
                if (!BevelShapeHelper.HasAnyBevelCloseShape(camShape))
                {
                    FinishEdgeSelection();
                    await CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL"), CurrentCanvas.GetUIMessage("BEVEL"), MessageBoxIcon.Information).ConfigureAwait(true);
                    return;
                }
                selectionKind = 2;
            }
            if (camShape == null)
            {
                SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            selectedPartId = camShape.UniqueID;
            DeleteBevelInput form = new(removalType);
            await camCanvas.EditBevelRemoval(form).ConfigureAwait(true);
            if (form.Result == CommonEnums.ApplyOperationMode.Cancel)
            {
                SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn);
                camCanvas.IsBevelEdgeSelectionModeOn = isBevelEdgeSelectionModeOn;
                return;
            }
            removalType = form.RemovalType;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (selectionKind)
            {
                case 0:
                    DeleteSelectedEdges(form.Result, camShape, edgeIds, removalType, camCanvas);
                    break;
                case 2:
                    switch (form.Result)
                    {
                        case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                            if (DeleteBevelFromPart(camCanvas, camShape, removalType))
                            {
                                RefreshPartAfterDelete(camShape);
                            }
                            break;
                        case CommonEnums.ApplyOperationMode.SamePositionParts:
                            if (DeleteBevelFromPart(camCanvas, camShape, removalType))
                            {
                                RefreshPartAfterDelete(camShape);
                                List<CAMShapeTool> camShapes = [.. from camShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                             where camShapeTool.UniqueID != camShape.UniqueID
                                                             select camShapeTool];
                                _ = DeleteBevelFromParts(camShapes, camShape, sameRotationOnly: true, removalType, camCanvas);
                            }
                            break;
                        case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                            if (DeleteBevelFromPart(camCanvas, camShape, removalType))
                            {
                                RefreshPartAfterDelete(camShape);
                                List<CAMShapeTool> otherCamShapes = [.. from camShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                             where camShapeTool.UniqueID != camShape.UniqueID
                                                             select camShapeTool];
                                _ = DeleteBevelFromParts(otherCamShapes, camShape, sameRotationOnly: false, removalType, camCanvas);
                            }
                            break;
                        case CommonEnums.ApplyOperationMode.Cancel:
                        default:
                            break;
                    }
                    break;
                default:
                    break;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            SetEdgeSelectionMode(camCanvas, isBevelEdgeSelectionModeOn: false);
            CurrentCanvas.DoInvalidate();
        }

        private void DeleteTopBevel(CAMShapeTool? camShape, bool useCopy = true)
        {
            if (camShape == null)
            {
                return;
            }
            if (BevelShapeHelper.HasBevelCloseShape(camShape.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Top))
            {
                DeleteBevelFromContour(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), removalType, camShape.UniqueID, useCopy);
                BevelOffset.CurrentCanvas = CurrentCanvas;
                _ = BevelOffset.RemoveBevel(camShape.CAMShapeParam.ClosedShapeOuterLayer, recordUndo: false, camShape.UniqueID, resolveLoops: true);
                camShape.CAMShapeParam.RequireClosedShapeOuterLayer().SetTopBevelCloseShape();
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (BevelShapeHelper.HasBevelCloseShape(closedShapeInnerObject, BevelCuttingType.Top))
                {
                    DeleteBevelFromContour(closedShapeInnerObject, removalType, camShape.UniqueID, useCopy);
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    _ = BevelOffset.RemoveBevel(closedShapeInnerObject, recordUndo: false, camShape.UniqueID, resolveLoops: true);
                    closedShapeInnerObject.SetTopBevelCloseShape();
                }
            }
        }

        private void DeleteBottomBevel(CAMShapeTool? camShape)
        {
            if (camShape == null)
            {
                return;
            }
            if (BevelShapeHelper.HasBevelCloseShape(camShape.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
            {
                DeleteBevelFromContour(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), removalType, camShape.UniqueID);
                BevelOffset.CurrentCanvas = CurrentCanvas;
                _ = BevelOffset.RemoveBevel(camShape.CAMShapeParam.ClosedShapeOuterLayer, recordUndo: false, camShape.UniqueID, resolveLoops: true);
                camShape.CAMShapeParam.RequireClosedShapeOuterLayer().SetBottomBevelCloseShape();
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (BevelShapeHelper.HasBevelCloseShape(closedShapeInnerObject, BevelCuttingType.Bottom))
                {
                    DeleteBevelFromContour(closedShapeInnerObject, removalType, camShape.UniqueID);
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    _ = BevelOffset.RemoveBevel(closedShapeInnerObject, recordUndo: false, camShape.UniqueID, resolveLoops: true);
                    closedShapeInnerObject.SetBottomBevelCloseShape();
                }
            }
        }

        public void DeleteBothBevelForBevelCommand(CAMShapeTool camShapeTool)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            removalType = 3;
            selectionKind = 2;
            DeleteTopBevel(camShapeTool, useCopy: false);
            DeleteBottomBevel(camShapeTool);
            RefreshPartAfterDelete(camShapeTool);
        }

        private static bool HasBevelForMode(CloseShapeTool closeShape, int removalType)
        {
            switch (removalType)
            {
                case 0:
                    return BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Top);
                default:
                    return false;
                case 2:
                    return BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Bottom);
                case 3:
                    if (BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Top))
                    {
                        return true;
                    }
                    return BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Bottom);
            }
        }

        private void DeleteBevelFromContour(CloseShapeTool closeShape, int removalType, string uniqueID, bool useCopy = true)
        {
            if (useCopy)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(uniqueID, closeShape.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                DeleteBevelFromEdge(drawingObject, closeShape, removalType, uniqueID);
            }
        }

        private void DeleteBevelFromEdge(IDrawObject drawObject, CloseShapeTool closeShape, int removalType, string uniqueID, bool useCopy = false)
        {
            if (useCopy)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(uniqueID, closeShape.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            if (drawObject.ShapeParam.Bevel == null)
            {
                return;
            }
            switch (removalType)
            {
                case 0:
                    {
                        drawObject.ShapeParam.Bevel.SideHeight += drawObject.ShapeParam.Bevel.TopHeight;
                        bool hasTopBevel = drawObject.ShapeParam.Bevel.TopAngle > 0.0 && drawObject.ShapeParam.Bevel.TopHeight > 0.0;
                        drawObject.ShapeParam.Bevel.OffsetTopBevel = true;
                        drawObject.ShapeParam.Bevel.TopAngle = 0.0;
                        drawObject.ShapeParam.Bevel.TopHeight = 0.0;
                        drawObject.BevelObjects.TopBevelObject = null;
                        drawObject.BevelObjects.TopBevelAttachedObjects = [];
                        if (drawObject.ShapeParam.Bevel.BottomAngle != 0.0 && drawObject.ShapeParam.Bevel.BottomHeight != 0.0)
                        {
                            if (hasTopBevel)
                            {
                                drawObject.ShapeParam.Bevel.OffsetBottomBevel = true;
                            }
                        }
                        else
                        {
                            drawObject.BevelObjects.BottomBevelObject = null;
                            drawObject.BevelObjects.BottomBevelAttachedObjects = [];
                            drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                        }
                        break;
                    }
                case 1:
                    drawObject.ShapeParam.Bevel.SideHeight = 0.0;
                    break;
                case 2:
                    {
                        drawObject.ShapeParam.Bevel.SideHeight += drawObject.ShapeParam.Bevel.BottomHeight;
                        bool flag = drawObject.ShapeParam.Bevel.BottomAngle > 0.0 && drawObject.ShapeParam.Bevel.BottomHeight > 0.0;
                        drawObject.ShapeParam.Bevel.OffsetBottomBevel = true;
                        drawObject.ShapeParam.Bevel.BottomAngle = 0.0;
                        drawObject.ShapeParam.Bevel.BottomHeight = 0.0;
                        drawObject.BevelObjects.BottomBevelObject = null;
                        drawObject.BevelObjects.BottomBevelAttachedObjects = [];
                        if (drawObject.ShapeParam.Bevel.TopAngle != 0.0 && drawObject.ShapeParam.Bevel.TopHeight != 0.0)
                        {
                            if (flag)
                            {
                                drawObject.ShapeParam.Bevel.OffsetTopBevel = true;
                            }
                        }
                        else
                        {
                            drawObject.BevelObjects.TopBevelObject = null;
                            drawObject.BevelObjects.TopBevelAttachedObjects = [];
                            drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                        }
                        break;
                    }
                case 3:
                    drawObject.ShapeParam.Bevel.SideHeight += drawObject.ShapeParam.Bevel.TopHeight;
                    drawObject.ShapeParam.Bevel.SideHeight += drawObject.ShapeParam.Bevel.BottomHeight;
                    drawObject.ShapeParam.Bevel.TopAngle = 0.0;
                    drawObject.ShapeParam.Bevel.TopHeight = 0.0;
                    drawObject.ShapeParam.Bevel.BottomAngle = 0.0;
                    drawObject.ShapeParam.Bevel.BottomHeight = 0.0;
                    drawObject.BevelObjects.TopBevelObject = null;
                    drawObject.BevelObjects.TopBevelAttachedObjects = [];
                    drawObject.BevelObjects.BottomBevelObject = null;
                    drawObject.BevelObjects.BottomBevelAttachedObjects = [];
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
                    break;
                default:
                    break;
            }
            if (selectionKind == 0)
            {
                drawObject.ShapeParam.Bevel.AppliedOn = 0;
            }
            RemoveGeneratedShapes(drawObject, closeShape, removalType);
        }

        private static void RemoveGeneratedShapes(IDrawObject edge, CloseShapeTool closeShape, int removalType)
        {
            if (edge.ShapeParam.IsGenerated)
            {
                return;
            }
            List<IDrawObject> list = [.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.ShapeParam.IsGeneratedObject())];
            if (list.IsNullOrEmpty())
            {
                list = [.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.ShapeParam.IsReplacementObject)];
                if (list.IsNullOrEmpty())
                {
                    return;
                }
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(edge);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(edge);
            List<IDrawObject> firstDrawObjects = [];
            List<IDrawObject> secondDrawObjects = [];
            foreach (IDrawObject item in list)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    continue;
                }
                UnitPoint otherStartPoint = ShapeHelper.GetStartPoint(item);
                UnitPoint otherEndPoint = ShapeHelper.GetEndPoint(item);
                if (!startPoint.IsConnected(otherStartPoint, CommonConstants.ConnectionTolerance) && !startPoint.IsConnected(otherEndPoint, CommonConstants.ConnectionTolerance) && !endPoint.IsConnected(otherStartPoint, CommonConstants.ConnectionTolerance) && !endPoint.IsConnected(otherEndPoint, CommonConstants.ConnectionTolerance))
                {
                    continue;
                }
                item.ShapeParam.Bevel = edge.ShapeParam.Bevel;
                if (edge.BevelObjects == null)
                {
                    continue;
                }
                switch (removalType)
                {
                    case 0:
                        if (edge.BevelObjects.TopBevelObject == null && item.BevelObjects.TopBevelObject != null)
                        {
                            firstDrawObjects.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.TopBevelObject));
                        }
                        if (edge.BevelObjects.TopBevelAttachedObjects == null && item.BevelObjects.TopBevelAttachedObjects != null)
                        {
                            firstDrawObjects.AddRange(item.BevelObjects.TopBevelAttachedObjects.CloneWithSameId());
                        }
                        if (edge.BevelObjects.TopBevelObject == null)
                        {
                            item.BevelObjects.TopBevelObject = null;
                        }
                        if (edge.BevelObjects.TopBevelAttachedObjects == null)
                        {
                            item.BevelObjects.TopBevelAttachedObjects = [];
                        }
                        break;
                    case 2:
                        if (edge.BevelObjects.BottomBevelObject == null && item.BevelObjects.BottomBevelObject != null)
                        {
                            secondDrawObjects.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.BottomBevelObject));
                        }
                        if (edge.BevelObjects.BottomBevelAttachedObjects == null && item.BevelObjects.BottomBevelAttachedObjects != null)
                        {
                            secondDrawObjects.AddRange(item.BevelObjects.BottomBevelAttachedObjects.CloneWithSameId());
                        }
                        if (edge.BevelObjects.BottomBevelObject == null)
                        {
                            item.BevelObjects.BottomBevelObject = null;
                        }
                        if (edge.BevelObjects.BottomBevelAttachedObjects == null)
                        {
                            item.BevelObjects.BottomBevelAttachedObjects = [];
                        }
                        break;
                    case 3:
                        if (edge.BevelObjects.TopBevelObject == null && item.BevelObjects.TopBevelObject != null)
                        {
                            firstDrawObjects.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.TopBevelObject));
                        }
                        if (edge.BevelObjects.TopBevelAttachedObjects == null && item.BevelObjects.TopBevelAttachedObjects != null)
                        {
                            firstDrawObjects.AddRange(item.BevelObjects.TopBevelAttachedObjects.CloneWithSameId());
                        }
                        if (edge.BevelObjects.TopBevelObject == null)
                        {
                            item.BevelObjects.TopBevelObject = null;
                        }
                        if (edge.BevelObjects.TopBevelAttachedObjects == null)
                        {
                            item.BevelObjects.TopBevelAttachedObjects = [];
                        }
                        if (edge.BevelObjects.BottomBevelObject == null && item.BevelObjects.BottomBevelObject != null)
                        {
                            secondDrawObjects.Add(ShapeHelper.CloneDrawingObjectWithSameId(item.BevelObjects.BottomBevelObject));
                        }
                        if (edge.BevelObjects.BottomBevelAttachedObjects == null && item.BevelObjects.BottomBevelAttachedObjects != null)
                        {
                            secondDrawObjects.AddRange(item.BevelObjects.BottomBevelAttachedObjects.CloneWithSameId());
                        }
                        if (edge.BevelObjects.BottomBevelObject == null)
                        {
                            item.BevelObjects.BottomBevelObject = null;
                        }
                        if (edge.BevelObjects.BottomBevelAttachedObjects == null)
                        {
                            item.BevelObjects.BottomBevelAttachedObjects = [];
                        }
                        break;
                    default:
                        break;
                }
            }
            ClearBevelReferences(closeShape, firstDrawObjects, secondDrawObjects);
        }

        private static void ClearBevelReferences(CloseShapeTool closeShape, List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            if (firstDrawObjects != null && firstDrawObjects.Count > 0)
            {
                foreach (IDrawObject item in firstDrawObjects)
                {
                    foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
                    {
                        if (drawingObject.BevelObjects == null)
                        {
                            continue;
                        }
                        if (drawingObject.BevelObjects.TopBevelObject == null || !(drawingObject.BevelObjects.TopBevelObject.Id == item.Id))
                        {
                            bool flag = false;
                            if (drawingObject.BevelObjects.TopBevelAttachedObjects == null)
                            {
                                continue;
                            }
                            for (int i = 0; i < drawingObject.BevelObjects.TopBevelAttachedObjects.ToList().Count; i++)
                            {
                                IDrawObject drawObject = drawingObject.BevelObjects.TopBevelAttachedObjects[i];
                                if (!(item.Id != drawObject.Id))
                                {
                                    _ = drawingObject.BevelObjects.TopBevelAttachedObjects.Remove(drawObject);
                                    flag = true;
                                    break;
                                }
                            }
                            if (flag)
                            {
                                break;
                            }
                            continue;
                        }
                        drawingObject.BevelObjects.TopBevelObject = null;
                        break;
                    }
                }
            }
            if (secondDrawObjects == null || secondDrawObjects.Count <= 0)
            {
                return;
            }
            foreach (IDrawObject otherDrawObject in secondDrawObjects)
            {
                foreach (IDrawObject otherDrawingObject in closeShape.CloseShapeParam.DrawingObjects)
                {
                    if (otherDrawingObject.BevelObjects == null)
                    {
                        continue;
                    }
                    if (otherDrawingObject.BevelObjects.BottomBevelObject == null || !(otherDrawingObject.BevelObjects.BottomBevelObject.Id == otherDrawObject.Id))
                    {
                        bool removedReference = false;
                        if (otherDrawingObject.BevelObjects.BottomBevelAttachedObjects == null)
                        {
                            continue;
                        }
                        for (int j = 0; j < otherDrawingObject.BevelObjects.BottomBevelAttachedObjects.ToList().Count; j++)
                        {
                            IDrawObject thirdDrawObject = otherDrawingObject.BevelObjects.BottomBevelAttachedObjects[j];
                            if (!(otherDrawObject.Id != thirdDrawObject.Id))
                            {
                                _ = otherDrawingObject.BevelObjects.BottomBevelAttachedObjects.Remove(thirdDrawObject);
                                removedReference = true;
                                break;
                            }
                        }
                        if (removedReference)
                        {
                            break;
                        }
                        continue;
                    }
                    otherDrawingObject.BevelObjects.BottomBevelObject = null;
                    break;
                }
            }
        }

        private static void UpdateToolPath(CamCanvas camCanvas, CloseShapeTool closeShape, int removalType)
        {
            if (camCanvas.ToolPath.Count == 0)
            {
                return;
            }
            switch (removalType)
            {
                case 0:
                    RebuildBevelLead(camCanvas, closeShape, BevelCuttingType.Top);
                    break;
                case 2:
                    RebuildBevelLead(camCanvas, closeShape, BevelCuttingType.Bottom);
                    break;
                case 3:
                    RebuildBevelLead(camCanvas, closeShape, BevelCuttingType.Top);
                    RebuildBevelLead(camCanvas, closeShape, BevelCuttingType.Bottom);
                    break;
                default:
                    break;
            }
            if (HasCuttingMicroJoint(closeShape))
            {
                LeadPoint? leadPoint = camCanvas.ToolPath.FindLeadPoint(closeShape);
                if (leadPoint != null)
                {
                    _ = camCanvas.ToolPath.Remove(leadPoint);
                }
            }
        }

        private static void RebuildBevelLead(CamCanvas camCanvas, CloseShapeTool closeShape, BevelCuttingType bevelCuttingType)
        {
            CloseShapeTool? bevelCloseShape = BevelShapeHelper.GetBevelCloseShape(closeShape, bevelCuttingType);
            if (bevelCloseShape == null)
            {
                return;
            }
            LeadPoint? leadPoint = null;
            if (bevelCuttingType != BevelCuttingType.Side)
            {
                List<IDrawObject> drawingObjects = bevelCloseShape.CloseShapeParam.DrawingObjects;
                foreach (IDrawObject item in drawingObjects)
                {
                    if (LeadPoint.IsSideAndBevelTransitionApplicable(item))
                    {
                        leadPoint = camCanvas.ToolPath.FindLeadPointByCloseShapeID(closeShape.Id, BevelCuttingType.Side);
                        if (leadPoint != null)
                        {
                            _ = camCanvas.ToolPath.Remove(leadPoint);
                            break;
                        }
                    }
                }
            }
            leadPoint = camCanvas.ToolPath.FindLeadPointByCloseShapeID(closeShape, BevelCuttingType.Side);
            if (leadPoint is not null and LastCutCloseShapeLeadPoint)
            {
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = (LastCutCloseShapeLeadPoint)leadPoint.Clone();
                _ = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.RemoveAll(otherLastCutEdgeLeadPoint => otherLastCutEdgeLeadPoint.Type == bevelCuttingType);
                bool flag = true;
                foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                {
                    if (lastCutEdgeLeadPoint.Type != BevelCuttingType.Side)
                    {
                        flag = false;
                        break;
                    }
                }
                if (flag)
                {
                    _ = camCanvas.ToolPath.Remove(leadPoint);
                }
                else
                {
                    _ = camCanvas.ToolPath.Remove(leadPoint);
                    camCanvas.ToolPath.Add(lastCutCloseShapeLeadPoint);
                }
            }
            leadPoint = camCanvas.ToolPath.FindLeadPointByCloseShapeID(bevelCloseShape.Id, bevelCuttingType);
            if (leadPoint != null)
            {
                _ = camCanvas.ToolPath.Remove(leadPoint);
            }
        }

        private static bool HasCuttingMicroJoint(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return false;
            }
            if (!MicroJointHelper.HasMicroJoint(closeShape))
            {
                return false;
            }
            List<IDrawObject> source = [.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)];
            return source.Any(MicroJointHelper.IsMicroJointUsedForBevel);
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null;
        }

        private void SetEdgeSelectionMode(CamCanvas camCanvas, bool isBevelEdgeSelectionModeOn)
        {
            if (isBevelEdgeSelectionModeOn)
            {
                camCanvas.SetCommand(new SelectCommand
                {
                    ParentCommand = this
                });
            }
            else
            {
                camCanvas.SetCommand(new SelectCommand());
            }
        }

        private bool DeleteBevelFromPart(CamCanvas camCanvas, CAMShapeTool camShape, int removalType)
        {
            try
            {
                UpdateToolPath(camCanvas, camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), this.removalType);
                foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    UpdateToolPath(camCanvas, closedShapeInnerObject, this.removalType);
                }
                switch (removalType)
                {
                    case 0:
                        DeleteTopBevel(camShape);
                        break;
                    case 2:
                        DeleteBottomBevel(camShape);
                        break;
                    case 3:
                        DeleteTopBevel(camShape);
                        DeleteBottomBevel(camShape);
                        break;
                    case 1:
                        break;
                    default:
                        break;
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return false;
            }
            return true;
        }

        private List<string> DeleteBevelFromParts(List<CAMShapeTool> camShapes, CAMShapeTool camShape, bool sameRotationOnly, int removalType, CamCanvas camCanvas)
        {
            List<string> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                try
                {
                    if (BevelShapeHelper.IsValidPart(cAMShapeTool, camShape, sameRotationOnly) && DeleteBevelFromPart(camCanvas, cAMShapeTool, removalType))
                    {
                        RefreshPartAfterDelete(cAMShapeTool);
                        if (!list.Contains(cAMShapeTool.UniqueID))
                        {
                            list.Add(cAMShapeTool.UniqueID);
                        }
                    }
                }
                catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                {
                    ExceptionHelper.LogError(exception);
                }
            }
            return list;
        }

        private void RefreshPartAfterDelete(CAMShapeTool camShape)
        {
            BevelShapeHelper.EnableSideCutting(camShape);
            if (BevelShapeHelper.HasBevelParameters(camShape.CAMShapeParam.ClosedShapeOuterLayer))
            {
                if (LoopHelper.HasLoops(camShape.CAMShapeParam.RequireClosedShapeOuterLayer()))
                {
                    LoopHelper.CreateLoopsAutomaticOnBevelOperation(CurrentCanvas, camShape);
                }
            }
            else
            {
                bool flag;
                if (flag = LoopHelper.HasLoops(camShape.CAMShapeParam.RequireClosedShapeOuterLayer()))
                {
                    ShapeHelper.ConvertArcToCurve(camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects, keepIds: true);
                    _ = LoopHelper.DeleteLoopsAutomatic(camShape.CAMShapeParam.ClosedShapeOuterLayer);
                }
                GeneratedCurveAddRemoveHelper.AddGeneratedCurvesExtended(camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), CurrentCanvas.ConfigurationSettings.CuttingOffset);
                BevelShapeHelper.RestoreGenerated(camShape.CAMShapeParam.ClosedShapeOuterLayer);
                if (flag)
                {
                    LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
                    List<CAMShapeTool> ids = [.. from cAMShapeTool in ((CamCanvas)CurrentCanvas).GetCamShapes()
                                                where cAMShapeTool.UniqueID != camShape.UniqueID
                                                select cAMShapeTool];
                    CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(collection);
                    _ = LoopHelper.CreateLoopsAutomatic(closedShapeOuterLayer, loopSetting, ids);
                    ShapeHelper.ConvertCurveToArc(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, keepIds: true);
                }
            }
            camShape.UpdateMeasurementsAndLocation();
            camShape.SetDirtyFlagOn();
        }

        private void DeleteSelectedEdges(CommonEnums.ApplyOperationMode applyOperationMode, CAMShapeTool camShape, List<string> edgeIds, int removalType, CamCanvas camCanvas)
        {
            CloseShapeBevelShapeIndexMapping = [];
            InnerCloseShapeBevelShapeIndexMapping = [];
            Dictionary<CloseShapeTool, List<IDrawObject>> edgesByContour = BevelOffset.GetEdgesByContour(camShape, edgeIds);
            MapSelectedEdges(edgesByContour);
            switch (applyOperationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    if (DeleteOuterEdgeBevels(camShape, removalType, camCanvas))
                    {
                        RefreshPartAfterDelete(camShape);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    if (DeleteOuterEdgeBevels(camShape, removalType, camCanvas))
                    {
                        _ = DeleteInnerEdgeBevels(camShape, removalType, camCanvas);
                        RefreshPartAfterDelete(camShape);
                        List<CAMShapeTool> camShapes = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camShape.UniqueID
                                                     select cAMShapeTool];
                        _ = DeleteEdgesFromSimilarParts(camShapes, camShape, sameRotationOnly: true, removalType, camCanvas);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    if (DeleteOuterEdgeBevels(camShape, removalType, camCanvas))
                    {
                        _ = DeleteInnerEdgeBevels(camShape, removalType, camCanvas);
                        RefreshPartAfterDelete(camShape);
                        List<CAMShapeTool> otherCamShapes = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where cAMShapeTool.UniqueID != camShape.UniqueID
                                                     select cAMShapeTool];
                        _ = DeleteEdgesFromSimilarParts(otherCamShapes, camShape, sameRotationOnly: false, removalType, camCanvas);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                    break;
                default:
                    break;
            }
        }

        private bool DeleteOuterEdgeBevels(CAMShapeTool camShape, int removalType, CamCanvas camCanvas)
        {
            CloseShapeTool? closeShapeTool = null;
            try
            {
                foreach (KeyValuePair<CloseShapeTool, Dictionary<int, IDrawObject>> item in CloseShapeBevelShapeIndexMapping)
                {
                    closeShapeTool = item.Key;
                    Dictionary<int, IDrawObject> value = item.Value;
                    if (!BevelShapeHelper.HasBevelParameters(closeShapeTool))
                    {
                        continue;
                    }
                    _ = value.Select(entry => entry.Value.Id).ToList();
                    List<IDrawObject> list = [.. value.Select(otherEntry => otherEntry.Value)];
                    if (!HasBevelForMode(closeShapeTool, removalType))
                    {
                        continue;
                    }
                    UpdateToolPath(camCanvas, closeShapeTool, removalType);
                    foreach (IDrawObject drawObject in list)
                    {
                        DeleteBevelFromEdge(drawObject, closeShapeTool, removalType, camShape.UniqueID, useCopy: true);
                    }
                    bool flag = true;
                    bool allRemoved = true;
                    if (removalType is 0 or 2)
                    {
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Top;
                        if (removalType == 2)
                        {
                            bevelCuttingType = BevelCuttingType.Bottom;
                        }
                        BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, bevelCuttingType, isOffset: true);
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                if (closeShapeTool.CloseShapeParam.DrawingObjects.Any(edge => edge.ShapeParam.Bevel != null && edge.ShapeParam.Bevel.OffsetBottomBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Bottom, isOffset: true);
                                }
                                else
                                {
                                    allRemoved = false;
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (closeShapeTool.CloseShapeParam.DrawingObjects.Any(edge => edge.ShapeParam.Bevel != null && edge.ShapeParam.Bevel.OffsetTopBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Top, isOffset: true);
                                }
                                else
                                {
                                    flag = false;
                                }
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                    }
                    if (removalType == 3)
                    {
                        BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Top, isOffset: true);
                        BevelShapeHelper.UpdateOffsetBevelProperty(closeShapeTool, BevelCuttingType.Bottom, isOffset: true);
                    }
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    _ = BevelOffset.RemoveBevel(closeShapeTool, recordUndo: false, camShape.UniqueID, resolveLoops: true);
                    closeShapeTool.IsTopBevelDirty = false;
                    if (flag)
                    {
                        closeShapeTool.SetTopBevelCloseShape();
                    }
                    closeShapeTool.IsBottomBevelDirty = false;
                    if (allRemoved)
                    {
                        closeShapeTool.SetBottomBevelCloseShape();
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return false;
            }
            return true;
        }

        private bool DeleteInnerEdgeBevels(CAMShapeTool camShape, int removalType, CamCanvas camCanvas)
        {
            CloseShapeTool closeShapeTool;
            try
            {
                Dictionary<CloseShapeTool, List<string>> dictionary = [];
                foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> item in InnerCloseShapeBevelShapeIndexMapping)
                {
                    closeShapeTool = item.Key;
                    Dictionary<IDrawObject, UnitPoint> value = item.Value;
                    _ = new List<IDrawObject>();
                    if (closeShapeTool.IsOuterShape)
                    {
                        continue;
                    }
                    List<UnitPoint> list = BevelCommand.MapPointsBetweenParts(value, camShape, camShape);
                    List<string> pointMatches = EdgeIdsAtPoints(closeShapeTool, list, closeShapeTool);
                    if (!pointMatches.IsNullOrEmpty() && !dictionary.ContainsKey(closeShapeTool))
                    {
                        dictionary[closeShapeTool] = pointMatches;
                    }
                    List<CloseShapeTool>? ids = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, BevelCuttingType.Side);
                    List<CloseShapeTool>? closeShapes = ShapeHelper.ApplyRotationToInnerContours(camShape, ids, BevelCuttingType.Side);
                    if (!closeShapes.IsNullOrEmpty())
                    {
                        Dictionary<CloseShapeTool, List<string>>? midpointMatches = MatchEdgesByMidpoint(closeShapes, list, closeShapeTool);
                        if (!midpointMatches.IsNullOrEmpty())
                        {
                            foreach (KeyValuePair<CloseShapeTool, List<string>> match in midpointMatches)
                            {
                                CloseShapeTool key = match.Key;
                                if (!dictionary.TryGetValue(key, out List<string>? existingIds))
                                {
                                    existingIds = match.Value;
                                    dictionary[key] = existingIds;
                                    continue;
                                }

                                existingIds.AddRange(match.Value);
                                dictionary[key] = existingIds;
                            }
                        }
                    }
                    ShapeHelper.ResetRotationAngles(ids);
                }
                if (dictionary.Count > 0)
                {
                    return DeleteEdgesFromPart(camShape.UniqueID, dictionary, removalType, camCanvas);
                }
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return false;
            }
            return true;
        }

        private List<string> DeleteEdgesFromSimilarParts(List<CAMShapeTool> camShapes, CAMShapeTool camShape, bool sameRotationOnly, int removalType, CamCanvas camCanvas)
        {
            List<string> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                try
                {
                    if (!BevelShapeHelper.IsValidPart(cAMShapeTool, camShape, sameRotationOnly))
                    {
                        continue;
                    }
                    CloseShapeTool? closeShape = null;
                    foreach (KeyValuePair<CloseShapeTool, Dictionary<int, IDrawObject>> item in CloseShapeBevelShapeIndexMapping)
                    {
                        closeShape = item.Key;
                        Dictionary<int, IDrawObject> value = item.Value;
                        _ = new List<IDrawObject>();
                        Dictionary<CloseShapeTool, List<string>>? dictionary = [];
                        _ = value.Select(entry => entry.Value).ToList();
                        List<CloseShapeTool> closeShapes = [cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()];
                        List<CloseShapeTool> otherCloseShapes = closeShapes;
                        dictionary = MatchEdgesByIndex(otherCloseShapes, value);
                        if ((dictionary ?? throw new UnreachableException("dictionary has no value.")).Count > 0 && DeleteEdgesFromPart(cAMShapeTool.UniqueID, dictionary, removalType, camCanvas))
                        {
                            RefreshPartAfterDelete(cAMShapeTool);
                        }
                    }
                    foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> innerEdges in InnerCloseShapeBevelShapeIndexMapping)
                    {
                        closeShape = innerEdges.Key;
                        Dictionary<IDrawObject, UnitPoint> edgePoints = innerEdges.Value;
                        Dictionary<CloseShapeTool, List<string>> otherDictionary = [];
                        _ = edgePoints.Select(otherEntry => otherEntry.Key.Id).ToList();
                        if (!closeShape.IsOuterShape)
                        {
                            CloseShapeTool? closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(otherCloseShapeTool => otherCloseShapeTool.FamilyId == closeShape.FamilyId);
                            List<UnitPoint> unitPoints = BevelCommand.MapPointsBetweenParts(edgePoints, camShape, cAMShapeTool);
                            List<string> pointMatches = EdgeIdsAtPoints(closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value."), unitPoints, closeShapeTool);
                            if (!pointMatches.IsNullOrEmpty() && !otherDictionary.ContainsKey(closeShapeTool))
                            {
                                otherDictionary[closeShapeTool] = pointMatches;
                            }
                            List<CloseShapeTool>? otherInnerContours = ShapeHelper.GetOtherInnerContours(camShape, closeShape, BevelCuttingType.Side);
                            List<CloseShapeTool>? thirdCloseShapes = ShapeHelper.ApplyRotationToInnerContours(cAMShapeTool, otherInnerContours, BevelCuttingType.Side);
                            if (!thirdCloseShapes.IsNullOrEmpty())
                            {
                                unitPoints = BevelCommand.MapPointsBetweenParts(edgePoints, camShape, cAMShapeTool);
                                Dictionary<CloseShapeTool, List<string>>? midpointMatches = MatchEdgesByMidpoint(thirdCloseShapes, unitPoints, closeShapeTool);
                                if (!midpointMatches.IsNullOrEmpty())
                                {
                                    foreach (KeyValuePair<CloseShapeTool, List<string>> match in midpointMatches)
                                    {
                                        CloseShapeTool key = match.Key;
                                        if (!otherDictionary.TryGetValue(key, out List<string>? existingIds))
                                        {
                                            existingIds = match.Value;
                                            otherDictionary[key] = existingIds;
                                            continue;
                                        }

                                        existingIds.AddRange(match.Value);
                                        otherDictionary[key] = existingIds;
                                    }
                                }
                            }
                            ShapeHelper.ResetRotationAngles(otherInnerContours);
                            ShapeHelper.ResetRotationAngles(thirdCloseShapes);
                        }
                        if (otherDictionary.Count > 0 && DeleteEdgesFromPart(cAMShapeTool.UniqueID, otherDictionary, removalType, camCanvas))
                        {
                            RefreshPartAfterDelete(cAMShapeTool);
                        }
                    }
                    if (!list.Contains(cAMShapeTool.UniqueID))
                    {
                        list.Add(cAMShapeTool.UniqueID);
                    }
                }
                catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                {
                    ExceptionHelper.LogError(exception);
                }
            }
            return list;
        }

        private bool DeleteEdgesFromPart(string uniqueID, Dictionary<CloseShapeTool, List<string>> dictionary, int removalType, CamCanvas camCanvas)
        {
            try
            {
                foreach (KeyValuePair<CloseShapeTool, List<string>> item in dictionary)
                {
                    CloseShapeTool key = item.Key;
                    List<string> selectedIds = item.Value;
                    if (!BevelShapeHelper.HasBevelParameters(key))
                    {
                        continue;
                    }
                    IEnumerable<IDrawObject> enumerable = key.CloseShapeParam.DrawingObjects.Where(edge => selectedIds.Contains(edge.Id));
                    if (!HasBevelForMode(key, removalType))
                    {
                        continue;
                    }
                    UpdateToolPath(camCanvas, key, removalType);
                    foreach (IDrawObject drawObject in enumerable)
                    {
                        DeleteBevelFromEdge(drawObject, key, removalType, uniqueID, useCopy: true);
                    }
                    bool flag = true;
                    bool allRemoved = true;
                    if (removalType is 0 or 2)
                    {
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Top;
                        if (removalType == 2)
                        {
                            bevelCuttingType = BevelCuttingType.Bottom;
                        }
                        BevelShapeHelper.UpdateOffsetBevelProperty(key, bevelCuttingType, isOffset: true);
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Top:
                                if (key.CloseShapeParam.DrawingObjects.Any(edge => edge.ShapeParam.Bevel != null && edge.ShapeParam.Bevel.OffsetBottomBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Bottom, isOffset: true);
                                }
                                else
                                {
                                    allRemoved = false;
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (key.CloseShapeParam.DrawingObjects.Any(edge => edge.ShapeParam.Bevel != null && edge.ShapeParam.Bevel.OffsetTopBevel))
                                {
                                    BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Top, isOffset: true);
                                }
                                else
                                {
                                    flag = false;
                                }
                                break;
                            case BevelCuttingType.Side:
                            default:
                                break;
                        }
                    }
                    if (removalType == 3)
                    {
                        BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Top, isOffset: true);
                        BevelShapeHelper.UpdateOffsetBevelProperty(key, BevelCuttingType.Bottom, isOffset: true);
                    }
                    BevelOffset.CurrentCanvas = CurrentCanvas;
                    _ = BevelOffset.RemoveBevel(key, recordUndo: false, uniqueID, resolveLoops: true);
                    key.IsTopBevelDirty = false;
                    if (flag)
                    {
                        key.SetTopBevelCloseShape();
                    }
                    key.IsBottomBevelDirty = false;
                    if (allRemoved)
                    {
                        key.SetBottomBevelCloseShape();
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return false;
            }
            return true;
        }

        private static Dictionary<int, IDrawObject> IndexSelectedEdges(CloseShapeTool closeShape, List<string> selectedIds)
        {
            Dictionary<int, IDrawObject> dictionary = [];
            for (int i = 0; i < closeShape.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects[i];
                if (selectedIds.Contains(drawObject.Id))
                {
                    dictionary.Add(i, drawObject);
                }
            }
            return dictionary;
        }

        private void MapSelectedEdges(Dictionary<CloseShapeTool, List<IDrawObject>> edgesByIndex)
        {
            _ = new Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>>();
            foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in edgesByIndex)
            {
                CloseShapeTool key = item.Key;
                List<string> ids = [.. item.Value.Select(drawObject => drawObject.Id)];
                dynamic val;
                if (key.IsOuterShape)
                {
                    val = new Dictionary<int, IDrawObject>();
                    val = IndexSelectedEdges(key, ids);
                }
                else
                {
                    val = new Dictionary<IDrawObject, UnitPoint>();
                    val = MapEdgeMidpoints(key, ids);
                }
                if (key.IsOuterShape)
                {
                    if (!CloseShapeBevelShapeIndexMapping.ContainsKey(key))
                    {
                        CloseShapeBevelShapeIndexMapping.Add(key, val);
                    }
                }
                else if (!InnerCloseShapeBevelShapeIndexMapping.ContainsKey(key))
                {
                    InnerCloseShapeBevelShapeIndexMapping.Add(key, val);
                }
            }
        }

        private static Dictionary<IDrawObject, UnitPoint> MapEdgeMidpoints(CloseShapeTool closeShape, List<string> selectedIds)
        {
            Dictionary<IDrawObject, UnitPoint> dictionary = [];
            for (int i = 0; i < closeShape.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects[i];
                if (selectedIds.Contains(drawObject.Id))
                {
                    UnitPoint midPoint = ShapeHelper.GetMidPoint(drawObject);
                    dictionary.Add(drawObject, midPoint);
                }
            }
            return dictionary;
        }

        private static Dictionary<CloseShapeTool, List<string>>? MatchEdgesByIndex(List<CloseShapeTool> closeShapes, Dictionary<int, IDrawObject> edgesByIndex)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            Dictionary<CloseShapeTool, List<string>> dictionary = [];
            List<string> list = [];
            for (int i = 0; i < closeShapes.Count; i++)
            {
                List<string> matchedIds = [];
                CloseShapeTool closeShapeTool = closeShapes[i];
                List<string> indexMatches = EdgeIdsAtIndexes(closeShapeTool, edgesByIndex);
                if (!indexMatches.IsNullOrEmpty())
                {
                    matchedIds.AddRange(indexMatches);
                }
                if (!matchedIds.IsNullOrEmpty())
                {
                    List<string> newIds = [.. matchedIds.Except(list)];
                    if (!newIds.IsNullOrEmpty())
                    {
                        list.AddRange(newIds);
                    }
                    if (!dictionary.ContainsKey(closeShapeTool))
                    {
                        dictionary[closeShapeTool] = list;
                    }
                }
            }
            return dictionary;
        }

        private Dictionary<CloseShapeTool, List<string>>? MatchEdgesByMidpoint(List<CloseShapeTool> closeShapes, List<UnitPoint> unitPoints, CloseShapeTool closeShape)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            Dictionary<CloseShapeTool, List<string>> dictionary = [];
            List<string> list = [];
            for (int i = 0; i < closeShapes.Count; i++)
            {
                List<string> matchedIds = [];
                CloseShapeTool closeShapeTool = closeShapes[i];
                List<string> pointMatches = EdgeIdsAtPoints(closeShapeTool, unitPoints, closeShape);
                if (!pointMatches.IsNullOrEmpty())
                {
                    matchedIds.AddRange(pointMatches);
                }
                if (!matchedIds.IsNullOrEmpty())
                {
                    List<string> newIds = [.. matchedIds.Except(list)];
                    if (!newIds.IsNullOrEmpty())
                    {
                        list.AddRange(newIds);
                    }
                    if (!dictionary.ContainsKey(closeShapeTool))
                    {
                        dictionary[closeShapeTool] = list;
                    }
                }
            }
            return dictionary;
        }

        private static List<string> EdgeIdsAtIndexes(CloseShapeTool closeShape, Dictionary<int, IDrawObject> edgesByIndex)
        {
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            List<string> list = [];
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                IDrawObject drawObject = drawingObjects[i];
                if (edgesByIndex.TryGetValue(i, out IDrawObject? otherDrawObject))
                {
                    if (otherDrawObject != null && otherDrawObject.ObjectType == drawObject.ObjectType)
                    {
                        list.Add(drawObject.Id);
                    }
                }
            }
            return list;
        }

        private static bool HasAnyBevel(List<IDrawObject> drawObjects)
        {
            return !drawObjects.IsNullOrEmpty() && drawObjects.Any(drawObject => drawObject.ShapeParam.HasBevel());
        }

        private List<string> EdgeIdsAtPoints(CloseShapeTool firstCloseShape, List<UnitPoint> unitPoints, CloseShapeTool secondCloseShape)
        {
            List<IDrawObject> drawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
            _ = ((CamCanvas)CurrentCanvas).CoOrdinateSys.GetHitWidth();
            double hitWidth = 0.1;
            List<string> list = [];
            if (!secondCloseShape.IsOuterShape && !firstCloseShape.IsOuterShape)
            {
                foreach (UnitPoint otherUnitPoint in unitPoints)
                {
                    UnitPoint unitPoint = otherUnitPoint;
                    UnitPoint thirdUnitPoint = firstCloseShape.CenterOfGravityPoint - secondCloseShape.CenterOfGravityPoint;
                    UnitPoint firstUnitPoint = unitPoint;
                    if (!ReferenceEquals(secondCloseShape, firstCloseShape) && !firstCloseShape.RotationAngle.EqualsInPrecision4(0.0))
                    {
                        firstUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, secondCloseShape.CenterOfGravityPoint, 0.0 - firstCloseShape.RotationAngle);
                    }
                    UnitPoint liloPointOnShape = firstUnitPoint + thirdUnitPoint;
                    Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(drawingObjects, liloPointOnShape, hitWidth);
                    if (tuple != null)
                    {
                        int item = tuple.Item1;
                        if (item != -1)
                        {
                            IDrawObject drawObject = tuple.Item2;
                            list.Add(drawObject.Id);
                        }
                    }
                }
            }
            return list;
        }

        private void FinishEdgeSelection()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.");
            SetEdgeSelectionMode(wPFCamCanvas, isBevelEdgeSelectionModeOn: true);
            wPFCamCanvas.IsBevelEdgeSelectionModeOn = false;
            wPFCamCanvas.CurrentBevelCamShapeId = string.Empty;
            wPFCamCanvas.IsBevelEdgeSelectionModeOn = true;
        }

    }
}
