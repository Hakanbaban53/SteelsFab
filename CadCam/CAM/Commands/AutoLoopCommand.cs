using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class AutoLoopCommand : BaseCommand
    {
        public override async void Execute()
        {
            if (CurrentCanvas is not CamCanvas canvas)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                await canvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error).ConfigureAwait(true);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            bool accepted = await canvas.EditLoopSettings(configuration.LoopSetting).ConfigureAwait(true);
            if (canvas.CurrentCommand != this)
            {
                return;
            }

            if (accepted)
            {
                Configuration.Save(configuration);
                Configuration.ReadAndUpdateLastJobConfig();
                ForEachSelectedShape(canvas, AddLoopsToLeadPoints);
                CurrentCanvas.DataModel.RemoveSelectedObjects();
            }
            else
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private static void ForEachSelectedShape(CamCanvas canvas, Func<CamCanvas, CAMShapeTool, List<CAMShapeTool>, CloseShapeTool, LoopSetting, bool> addLoops)
        {
            LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
            IEnumerable<CAMShapeTool> shapes = canvas.GetCamShapes();
            canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            foreach (CAMShapeTool shape in canvas.GetSelectedCAMShapes())
            {
                List<CAMShapeTool> others = [.. shapes.Where(other => other.UniqueID != shape.UniqueID)];
                _ = addLoops(canvas, shape, others, shape.CAMShapeParam.RequireClosedShapeOuterLayer(), loopSetting);
            }
            canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            canvas.DoInvalidate();
        }

        private static bool AddLoopsToContours(CamCanvas camCanvas, CAMShapeTool camShape, List<CAMShapeTool> camShapes, CloseShapeTool closeShape, LoopSetting loopSetting)
        {
            bool topLoopsCreated = false;
            bool bottomLoopsCreated = false;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            CloseShapeTool? topContour = closeShape.TopBevelCloseShape;
            CloseShapeTool? bottomContour = closeShape.BottomBevelCloseShape;
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(collection);
            if (topContour != null)
            {
                List<IDrawObject> otherCollection = ShapeHelper.ArrangeShapesInContinuousOrder(topContour.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                topContour.CloseShapeParam.DrawingObjects.Clear();
                topContour.CloseShapeParam.DrawingObjects.AddRange(otherCollection);
            }
            if (bottomContour != null)
            {
                List<IDrawObject> secondCollection = ShapeHelper.ArrangeShapesInContinuousOrder(bottomContour.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                bottomContour.CloseShapeParam.DrawingObjects.Clear();
                bottomContour.CloseShapeParam.DrawingObjects.AddRange(secondCollection);
            }
            bool flag = LoopHelper.CreateLoopsAutomatic(closeShape, loopSetting, camShapes);
            if (topContour != null)
            {
                topLoopsCreated = LoopHelper.CreateLoopsAutomatic(closeShape.TopBevelCloseShape, loopSetting, camShapes);
            }
            if (bottomContour != null)
            {
                bottomLoopsCreated = LoopHelper.CreateLoopsAutomatic(closeShape.BottomBevelCloseShape, loopSetting, camShapes);
            }
            ShapeHelper.ConvertCurveToArc(closeShape.CloseShapeParam.DrawingObjects, keepIds: true);
            if (topContour != null && closeShape.TopBevelCloseShape is { } topLoopContour)
            {
                ShapeHelper.ConvertCurveToArc(topLoopContour.CloseShapeParam.DrawingObjects, keepIds: true);
            }
            if (bottomContour != null && closeShape.BottomBevelCloseShape is { } bottomLoopContour)
            {
                ShapeHelper.ConvertCurveToArc(bottomLoopContour.CloseShapeParam.DrawingObjects, keepIds: true);
            }
            if (flag && topContour == null && bottomContour == null)
            {
                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camShape.UniqueID, closeShape.Id, drawingObjects));
            }
            else if (!topLoopsCreated && !bottomLoopsCreated)
            {
                if (flag && (topContour != null || bottomContour != null))
                {
                    camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                }
            }
            else
            {
                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            camShape.UpdateMeasurementsAndLocation();
            camShape.InvalidateOverlayGeometry();
            return flag || topLoopsCreated || bottomLoopsCreated;
        }

        private static bool AddLoopsToLeadPoints(CamCanvas camCanvas, CAMShapeTool camShape, List<CAMShapeTool> camShapes, CloseShapeTool closeShape, LoopSetting loopSetting)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            LeadPoint? leadPoint = toolPath.FindLeadPoint(closeShape);
            LeadPoint? leadPointByCloseShapeID = toolPath.FindLeadPointByCloseShapeID(closeShape.TopBevelCloseShape, BevelCuttingType.Top);
            LeadPoint? otherLeadPointByCloseShapeID = toolPath.FindLeadPointByCloseShapeID(closeShape.BottomBevelCloseShape, BevelCuttingType.Bottom);
            if (leadPoint == null && leadPointByCloseShapeID == null && otherLeadPointByCloseShapeID == null)
            {
                return AddLoopsToContours(camCanvas, camShape, camShapes, closeShape, loopSetting);
            }
            LeadPoint? otherLeadPoint = LeadHelper.CloneLeadPoint(leadPoint);
            LeadPoint? secondLeadPoint = LeadHelper.CloneLeadPoint(leadPointByCloseShapeID);
            LeadPoint? otherSecondLeadPoint = LeadHelper.CloneLeadPoint(otherLeadPointByCloseShapeID);
            bool flag = false;
            bool lastCutEdgeHandled = false;
            bool microJointHandled = false;
            bool loopCreated = false;
            if (otherLeadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
            {
                foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                {
                    if (!lastCutEdgeLeadPoint.HasLastCut)
                    {
                        CloseShapeTool? otherCloseShape = null;
                        if (TryCreateLoopContour(lastCutEdgeLeadPoint, ref otherCloseShape, loopSetting, camShapes, isLeadIn: true))
                        {
                            lastCutEdgeHandled = true;
                            LoopHelper.UpdateLeadDrawing(lastCutEdgeLeadPoint, otherCloseShape, lastCutEdgeLeadPoint.Type, includeBevel: false);
                        }
                    }
                }
            }
            else if (otherLeadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                {
                    CloseShapeTool? thirdCloseShape = null;
                    if (TryCreateLoopContour(microJointLeadPoint, ref thirdCloseShape, loopSetting, camShapes, isLeadIn: true))
                    {
                        lastCutEdgeHandled = true;
                        LoopHelper.UpdateLeadDrawing(microJointLeadPoint, thirdCloseShape, microJointLeadPoint.Type);
                    }
                }
                LoopHelper.RebuildChildLeadLoops(microJointCloseShapeLeadPoint);
            }
            else if (otherLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                {
                    CloseShapeTool? fourthCloseShape = null;
                    if (TryCreateLoopContour(cutEdgeNotCutEdgeLeadPoint, ref fourthCloseShape, loopSetting, camShapes, isLeadIn: true))
                    {
                        lastCutEdgeHandled = true;
                        LoopHelper.UpdateLeadDrawing(cutEdgeNotCutEdgeLeadPoint, fourthCloseShape, cutEdgeNotCutEdgeLeadPoint.Type);
                    }
                }
                LoopHelper.RebuildChildLeadLoops(cutEdgeNotCutEdgeCloseShapeLeadPoint);
            }
            else if (otherLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                {
                    CloseShapeTool? contour = null;
                    if (TryCreateLoopContour(autoOrderedCommonCutLeadPoint, ref contour, loopSetting, camShapes, isLeadIn: true))
                    {
                        lastCutEdgeHandled = true;
                        LoopHelper.UpdateLeadDrawing(autoOrderedCommonCutLeadPoint, contour, autoOrderedCommonCutLeadPoint.Type);
                    }
                }
            }
            else
            {
                CloseShapeTool? otherContour = null;
                if (TryCreateLoopContour(otherLeadPoint, ref otherContour, loopSetting, camShapes, isLeadIn: false))
                {
                    lastCutEdgeHandled = true;
                    LoopHelper.UpdateLeadDrawing(otherLeadPoint, otherContour, otherLeadPoint.Type);
                }
            }
            if (secondLeadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint && !flag)
            {
                foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                {
                    CloseShapeTool? secondContour = null;
                    if (TryCreateLoopContour(bevelLeadPoint, ref secondContour, loopSetting, camShapes, isLeadIn: false))
                    {
                        microJointHandled = true;
                        LoopHelper.UpdateLeadDrawing(bevelLeadPoint, secondContour, bevelLeadPoint.Type);
                    }
                }
            }
            if (otherSecondLeadPoint is BevelCloseShapeLeadPoint otherBevelCloseShapeLeadPoint && !flag)
            {
                foreach (BevelLeadPoint otherBevelLeadPoint in otherBevelCloseShapeLeadPoint.BevelLeadPoints)
                {
                    CloseShapeTool? thirdContour = null;
                    if (TryCreateLoopContour(otherBevelLeadPoint, ref thirdContour, loopSetting, camShapes, isLeadIn: false))
                    {
                        loopCreated = true;
                        LoopHelper.UpdateLeadDrawing(otherBevelLeadPoint, thirdContour, otherBevelLeadPoint.Type);
                    }
                }
            }
            if (flag)
            {
                if (!lastCutEdgeHandled)
                {
                    return false;
                }
            }
            else if (leadPoint != null && !lastCutEdgeHandled && leadPointByCloseShapeID != null && !microJointHandled && otherLeadPointByCloseShapeID != null && !loopCreated)
            {
                return false;
            }
            if (lastCutEdgeHandled && leadPoint != null && otherLeadPoint != null)
            {
                int leadIndex = toolPath.IndexOf(leadPoint);
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, leadPoint, otherLeadPoint, leadIndex);
            }
            if (microJointHandled && leadPointByCloseShapeID != null && secondLeadPoint != null)
            {
                int leadPointByCloseShapeIDIndex = toolPath.IndexOf(leadPointByCloseShapeID);
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, leadPointByCloseShapeID, secondLeadPoint, leadPointByCloseShapeIDIndex);
            }
            if (loopCreated && otherLeadPointByCloseShapeID != null && otherSecondLeadPoint != null)
            {
                int otherLeadPointByCloseShapeIDIndex = toolPath.IndexOf(otherLeadPointByCloseShapeID);
                LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, otherLeadPointByCloseShapeID, otherSecondLeadPoint, otherLeadPointByCloseShapeIDIndex);
            }

            bool topLoopsCreated = false;
            bool bottomLoopsCreated = false;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            CloseShapeTool? topContour = closeShape.TopBevelCloseShape;
            CloseShapeTool? bottomContour = closeShape.BottomBevelCloseShape;
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(collection);
            if (topContour != null)
            {
                List<IDrawObject> otherCollection = ShapeHelper.ArrangeShapesInContinuousOrder(topContour.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                topContour.CloseShapeParam.DrawingObjects.Clear();
                topContour.CloseShapeParam.DrawingObjects.AddRange(otherCollection);
            }
            if (bottomContour != null)
            {
                List<IDrawObject> secondCollection = ShapeHelper.ArrangeShapesInContinuousOrder(bottomContour.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                bottomContour.CloseShapeParam.DrawingObjects.Clear();
                bottomContour.CloseShapeParam.DrawingObjects.AddRange(secondCollection);
            }
            bool loopsAutomatic = LoopHelper.CreateLoopsAutomatic(closeShape, loopSetting, camShapes);
            if (topContour != null && leadPoint?.LeadPointType != CommonEnums.LeadPointType.TransitBevelLeadpoint)
            {
                topLoopsCreated = LoopHelper.CreateLoopsAutomatic(closeShape.TopBevelCloseShape, loopSetting, camShapes);
            }
            if (bottomContour != null && leadPoint?.LeadPointType != CommonEnums.LeadPointType.TransitBevelLeadpoint)
            {
                bottomLoopsCreated = LoopHelper.CreateLoopsAutomatic(closeShape.BottomBevelCloseShape, loopSetting, camShapes);
            }
            ShapeHelper.ConvertCurveToArc(closeShape.CloseShapeParam.DrawingObjects, keepIds: true);
            if (topContour != null && closeShape.TopBevelCloseShape is { } topLoopContour)
            {
                ShapeHelper.ConvertCurveToArc(topLoopContour.CloseShapeParam.DrawingObjects, keepIds: true);
            }
            if (bottomContour != null && closeShape.BottomBevelCloseShape is { } bottomLoopContour)
            {
                ShapeHelper.ConvertCurveToArc(bottomLoopContour.CloseShapeParam.DrawingObjects, keepIds: true);
            }
            if (loopsAutomatic && topContour == null && bottomContour == null)
            {
                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camShape.UniqueID, closeShape.Id, drawingObjects));
            }
            else if (topLoopsCreated || bottomLoopsCreated)
            {
                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            camShape.UpdateMeasurementsAndLocation();
            camShape.InvalidateOverlayGeometry();
            return loopsAutomatic || topLoopsCreated || bottomLoopsCreated;
        }

        private static bool TryCreateLoopContour([NotNullWhen(true)] LeadPoint? leadPoint, [NotNullWhen(true)] ref CloseShapeTool? closeShape, LoopSetting loopSetting, List<CAMShapeTool> camShapes, bool isLeadIn)
        {
            if (leadPoint == null)
            {
                return false;
            }
            closeShape = ShapeHelper.CloneCloseShapeWithSameId(leadPoint.OriginalDrawObject as CloseShapeTool);
            if (closeShape == null)
            {
                return false;
            }
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(leadPoint.DrawObjects);
            bool result;
            if (result = LoopHelper.CreateLoopsAutomaticOnLeadPoint(closeShape, loopSetting, camShapes, isLeadIn))
            {
                ShapeHelper.ConvertArcToCurve(closeShape.CloseShapeParam.DrawingObjects, keepIds: true);
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShape);
                if (loopDetails == null || loopDetails.Count == 0)
                {
                    return false;
                }
                foreach (LoopDetails item in loopDetails)
                {
                    if (!LoopHelper.IsLoopAtLeadPoint(item, leadPoint))
                    {
                        _ = LoopHelper.DeleteLoopsManually(leadPoint.Type, closeShape, item.Loop);
                    }
                }
            }
            return result;
        }
    }
}
