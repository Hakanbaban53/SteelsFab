using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class DeleteLoopAllCommand : BaseCommand
    {
        private readonly bool _includeLeadDrawings = true;

        public override void Execute()
        {
            if (!CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"),
                    CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (_includeLeadDrawings)
            {
                DeleteSelectedShapeLoops();
            }
            else
            {
                DeleteSelectedShapeLoopsWithoutLeads();
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void DeleteSelectedShapeLoopsWithoutLeads()
        {
            if (CurrentCanvas is not CamCanvas camCanvas)
            {
                return;
            }
            if (LoopHelper.IsToolPathExist(camCanvas))
            {
                _ = CurrentCanvas.ShowCommandDialog(CurrentCanvas.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"),
                    CurrentCanvas.GetUIMessage("INVALID_OPERATION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                camCanvas.DataModel.RemoveSelectedObjects();
                camCanvas.DoInvalidate();
                return;
            }
            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            List<CAMShapeTool> selectedShapes = camCanvas.GetSelectedCAMShapes();
            foreach (CAMShapeTool camShape in selectedShapes)
            {
                DeleteShapeLoops(camCanvas, camShape);
                if (camShape.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId && !BevelShapeHelper.HasBevelParameters(camShape.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    List<IDrawObject> originalObjects = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
                    _ = new CommonCutBySelectionCommand()
                    {
                        CurrentCanvas = CurrentCanvas
                    };
                    GeneratedCurveAddRemoveHelper.AddGeneratedCurves(camShape, CurrentCanvas.ConfigurationSettings.CuttingOffset);
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, originalObjects));
                }
            }
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            camCanvas.DoInvalidate();
        }

        private static void DeleteShapeLoops(CamCanvas camCanvas, CAMShapeTool camShape)
        {
            CloseShapeTool outerContour = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            bool hasSideLoops = LoopHelper.CanDeleteLoopsFromCloseShape(outerContour);
            bool hasTopLoops = LoopHelper.CanDeleteLoopsFromCloseShape(outerContour.TopBevelCloseShape);
            bool hasBottomLoops = LoopHelper.CanDeleteLoopsFromCloseShape(outerContour.BottomBevelCloseShape);
            if (hasSideLoops || hasTopLoops || hasBottomLoops)
            {
                DeleteLoopsFromContour(hasSideLoops, hasTopLoops, hasBottomLoops, outerContour, camShape, camCanvas);
                camShape.UpdateMeasurementsAndLocation();
                camShape.InvalidateOverlayGeometry();
            }
        }

        private static void DeleteLoopsFromContour(bool hasSideLoops, bool hasTopLoops, bool hasBottomLoops, CloseShapeTool contour, CAMShapeTool camShape, CamCanvas camCanvas)
        {
            CloseShapeTool originalContour = ShapeHelper.CloneCloseShapeWithSameId(contour, bool0: true);
            List<IDrawObject> originalObjects = originalContour.CloseShapeParam.DrawingObjects;
            CloseShapeTool? originalTop = originalContour.TopBevelCloseShape;
            CloseShapeTool? originalBottom = originalContour.BottomBevelCloseShape;
            ArrangeInOrder(contour);
            if (hasTopLoops)
            {
                ArrangeInOrder(contour.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value."));
            }
            if (hasBottomLoops)
            {
                ArrangeInOrder(contour.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value."));
            }
            bool sideDeleted = false;
            bool topDeleted = false;
            bool bottomDeleted = false;
            if (hasSideLoops)
            {
                sideDeleted = TryDeleteLoops(contour);
            }
            if (hasTopLoops)
            {
                topDeleted = TryDeleteLoops(contour.TopBevelCloseShape);
            }
            if (hasBottomLoops)
            {
                bottomDeleted = TryDeleteLoops(contour.BottomBevelCloseShape, BevelCuttingType.Bottom, contour);
            }
            ShapeHelper.ConvertCurveToArc(contour.CloseShapeParam.DrawingObjects, bool0: true);
            if (hasTopLoops)
            {
                ShapeHelper.ConvertCurveToArc((contour.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (hasBottomLoops)
            {
                ShapeHelper.ConvertCurveToArc((contour.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (sideDeleted && !hasTopLoops && !hasBottomLoops)
            {
                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camShape.UniqueID, contour.Id, originalObjects));
            }
            else if (topDeleted || bottomDeleted)
            {
                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, originalTop, originalBottom, originalObjects));
            }
        }

        private static bool TryDeleteLoops(CloseShapeTool? contour, BevelCuttingType bevelCuttingType = BevelCuttingType.Side, CloseShapeTool? parentContour = null)
        {
            bool deleted;
            if (!(deleted = LoopHelper.DeleteLoopsAutomatic(contour, bevelCuttingType, parentContour)))
            {
                return deleted;
            }
            if (!BevelShapeHelper.HasBevelParameters(contour))
            {
                return deleted;
            }
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(contour);
            BevelShapeHelper.ConvertToNormal(contour);
            return deleted;
        }

        private void DeleteSelectedShapeLoops()
        {
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            List<CAMShapeTool> selectedShapes = camCanvas.GetSelectedCAMShapes();
            foreach (CAMShapeTool camShape in selectedShapes)
            {
                DeleteShapeAndLeadLoops(camCanvas, camShape);
                if (camShape.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId && !BevelShapeHelper.HasBevelParameters(camShape.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    List<IDrawObject> originalObjects = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
                    _ = new CommonCutBySelectionCommand()
                    {
                        CurrentCanvas = CurrentCanvas
                    };
                    GeneratedCurveAddRemoveHelper.AddGeneratedCurves(camShape, CurrentCanvas.ConfigurationSettings.CuttingOffset);
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, originalObjects));
                }
            }
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            camCanvas.DoInvalidate();
        }

        private static void DeleteShapeAndLeadLoops(CamCanvas camCanvas, CAMShapeTool camShape)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CloseShapeTool outerContour = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            LeadPoint? sideLead = toolPath.FindLeadPoint(outerContour);
            LeadPoint? topLead = toolPath.FindLeadPointByCloseShapeID(outerContour.TopBevelCloseShape, BevelCuttingType.Top);
            LeadPoint? bottomLead = toolPath.FindLeadPointByCloseShapeID(outerContour.BottomBevelCloseShape, BevelCuttingType.Bottom);
            if (sideLead == null && topLead == null && bottomLead == null)
            {
                DeleteShapeLoops(camCanvas, camShape);
                return;
            }
            LeadPoint? sideLeadCopy = LeadHelper.CloneLeadPoint(sideLead);
            LeadPoint? topLeadCopy = LeadHelper.CloneLeadPoint(topLead);
            LeadPoint? bottomLeadCopy = LeadHelper.CloneLeadPoint(bottomLead);
            bool hasShapeLoops = true;
            bool hasSideLoops = LoopHelper.CanDeleteLoopsFromCloseShape(outerContour);
            bool hasTopLoops = LoopHelper.CanDeleteLoopsFromCloseShape(outerContour.TopBevelCloseShape);
            bool hasBottomLoops = LoopHelper.CanDeleteLoopsFromCloseShape(outerContour.BottomBevelCloseShape);
            if (!hasSideLoops && !hasTopLoops && !hasBottomLoops)
            {
                hasShapeLoops = false;
            }
            bool hasLeadLoops = true;
            bool isLastCut = false;
            CloseShapeTool? sideLeadContour = null;
            CloseShapeTool? topLeadContour = null;
            CloseShapeTool? bottomLeadContour = null;
            if (sideLeadCopy != null)
            {
                if (sideLeadCopy is LastCutCloseShapeLeadPoint)
                {
                    isLastCut = true;
                    sideLeadContour = LeadHelper.GetBevelContour(sideLeadCopy, BevelCuttingType.Side);
                    topLeadContour = LeadHelper.GetBevelContour(sideLeadCopy, BevelCuttingType.Top);
                    bottomLeadContour = LeadHelper.GetBevelContour(sideLeadCopy, BevelCuttingType.Bottom);
                }
                else
                {
                    sideLeadContour = LeadHelper.GetBevelContour(sideLeadCopy, BevelCuttingType.Side);
                }
            }
            if (topLeadCopy != null && !isLastCut)
            {
                topLeadContour = LeadHelper.GetBevelContour(topLeadCopy, BevelCuttingType.Top);
            }
            if (bottomLeadCopy != null && !isLastCut)
            {
                bottomLeadContour = LeadHelper.GetBevelContour(bottomLeadCopy, BevelCuttingType.Bottom);
            }
            bool sideLeadHasLoops = LoopHelper.CanDeleteLoopsFromCloseShape(sideLeadContour);
            bool topLeadHasLoops = LoopHelper.CanDeleteLoopsFromCloseShape(topLeadContour);
            bool bottomLeadHasLoops = LoopHelper.CanDeleteLoopsFromCloseShape(bottomLeadContour);
            if (!sideLeadHasLoops && !topLeadHasLoops && !bottomLeadHasLoops)
            {
                hasLeadLoops = false;
            }
            if (!hasShapeLoops && !hasLeadLoops)
            {
                return;
            }
            if (hasLeadLoops)
            {
                bool sideChanged = false;
                bool topChanged = false;
                bool bottomChanged = false;
                if (sideLeadHasLoops)
                {
                    if (sideLeadCopy is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                    {
                        foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                        {
                            if (!lastCutEdgeLeadPoint.HasLastCut)
                            {
                                CloseShapeTool? edgeContour = null;
                                if (TryGetLoopFreeContour(lastCutEdgeLeadPoint, ref edgeContour))
                                {
                                    sideChanged = true;
                                    LoopHelper.UpdateLeadDrawing(lastCutEdgeLeadPoint, edgeContour, lastCutEdgeLeadPoint.Type);
                                }
                            }
                        }
                    }
                    else if (sideLeadCopy is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                    {
                        foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                        {
                            CloseShapeTool? jointContour = null;
                            if (TryGetLoopFreeContour(microJointLeadPoint, ref jointContour))
                            {
                                sideChanged = true;
                                LoopHelper.UpdateLeadDrawing(microJointLeadPoint, jointContour, microJointLeadPoint.Type);
                            }
                        }
                    }
                    else if (sideLeadCopy is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                        {
                            CloseShapeTool? cutEdgeContour = null;
                            if (TryGetLoopFreeContour(cutEdgeNotCutEdgeLeadPoint, ref cutEdgeContour))
                            {
                                sideChanged = true;
                                LoopHelper.UpdateLeadDrawing(cutEdgeNotCutEdgeLeadPoint, cutEdgeContour, cutEdgeNotCutEdgeLeadPoint.Type);
                            }
                        }
                    }
                    else if (sideLeadCopy is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                    {
                        foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                        {
                            CloseShapeTool? commonCutContour = null;
                            if (TryGetLoopFreeContour(autoOrderedCommonCutLeadPoint, ref commonCutContour))
                            {
                                sideChanged = true;
                                LoopHelper.UpdateLeadDrawing(autoOrderedCommonCutLeadPoint, commonCutContour, autoOrderedCommonCutLeadPoint.Type);
                            }
                        }
                    }
                    else
                    {
                        CloseShapeTool? leadContour = null;
                        if (TryGetLoopFreeContour(sideLeadCopy, ref leadContour))
                        {
                            sideChanged = true;
                            LoopHelper.UpdateLeadDrawing(sideLeadCopy, leadContour, sideLeadCopy.Type);
                        }
                    }
                }
                if (!sideLeadHasLoops && isLastCut && (topLeadHasLoops || topLeadHasLoops))
                {
                    LastCutCloseShapeLeadPoint? lastCutLead = sideLeadCopy as LastCutCloseShapeLeadPoint;
                    foreach (LastCutEdgeLeadPoint edgeLead in (lastCutLead ?? throw new UnreachableException("lastCutCloseShapeLeadPoint2 has no value.")).LastCutEdgeLeadPoints)
                    {
                        if (!edgeLead.HasLastCut)
                        {
                            CloseShapeTool? lastEdgeContour = null;
                            if (TryGetLoopFreeContour(edgeLead, ref lastEdgeContour))
                            {
                                sideChanged = true;
                                LoopHelper.UpdateLeadDrawing(edgeLead, lastEdgeContour, edgeLead.Type);
                            }
                        }
                    }
                }
                if (topLeadHasLoops && !isLastCut)
                {
                    BevelCloseShapeLeadPoint? topBevelLead = topLeadCopy as BevelCloseShapeLeadPoint;
                    foreach (BevelLeadPoint topEdgeLead in (topBevelLead ?? throw new UnreachableException("bevelCloseShapeLeadPoint has no value.")).BevelLeadPoints.ToList())
                    {
                        CloseShapeTool? topContour = null;
                        bool topCleaned;
                        if ((topCleaned = TryGetLoopFreeContour(topEdgeLead, ref topContour)) && (topContour ?? throw new UnreachableException("closeShapeTool_10 has no value.")).CloseShapeParam.DrawingObjects.IsNullOrEmpty())
                        {
                            _ = topBevelLead.BevelLeadPoints.Remove(topEdgeLead);
                            topChanged = true;
                        }
                        else if (topCleaned)
                        {
                            topChanged = true;
                            LoopHelper.UpdateLeadDrawing(topEdgeLead, topContour ?? throw new UnreachableException("closeShapeTool_10 has no value."), topEdgeLead.Type);
                        }
                    }
                    LoopHelper.DeleteLoopCollectionFromParentLeadPoint(topBevelLead);
                }
                if (bottomLeadHasLoops && !isLastCut)
                {
                    BevelCloseShapeLeadPoint? bottomBevelLead = bottomLeadCopy as BevelCloseShapeLeadPoint;
                    foreach (BevelLeadPoint bottomEdgeLead in (bottomBevelLead ?? throw new UnreachableException("bevelCloseShapeLeadPoint2 has no value.")).BevelLeadPoints.ToList())
                    {
                        CloseShapeTool? bottomContour = null;
                        bool bottomCleaned;
                        if ((bottomCleaned = TryGetLoopFreeContour(bottomEdgeLead, ref bottomContour, bottomEdgeLead.Type, outerContour)) && (bottomContour ?? throw new UnreachableException("closeShapeTool_11 has no value.")).CloseShapeParam.DrawingObjects.IsNullOrEmpty())
                        {
                            _ = bottomBevelLead.BevelLeadPoints.Remove(bottomEdgeLead);
                            bottomChanged = true;
                        }
                        else if (bottomCleaned)
                        {
                            bottomChanged = true;
                            LoopHelper.UpdateLeadDrawing(bottomEdgeLead, bottomContour ?? throw new UnreachableException("closeShapeTool_11 has no value."), bottomEdgeLead.Type);
                        }
                    }
                    LoopHelper.DeleteLoopCollectionFromParentLeadPoint(bottomBevelLead);
                }
                if (isLastCut)
                {
                    if (!sideChanged)
                    {
                        return;
                    }
                }
                else if (!sideChanged && !topChanged && !bottomChanged)
                {
                    return;
                }
                if (sideChanged && sideLead != null)
                {
                    int sideIndex = toolPath.IndexOf(sideLead);
                    LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, sideLead, sideLeadCopy, sideIndex);
                }
                if (topChanged && topLead != null)
                {
                    int topIndex = toolPath.IndexOf(topLead);
                    LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, topLead, topLeadCopy, topIndex);
                }
                if (bottomChanged && bottomLead != null)
                {
                    int bottomIndex = toolPath.IndexOf(bottomLead);
                    LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, bottomLead, bottomLeadCopy, bottomIndex);
                }
            }
            if (hasShapeLoops)
            {
                DeleteLoopsFromContour(hasSideLoops, hasTopLoops, hasBottomLoops, outerContour, camShape, camCanvas);
            }
            camShape.UpdateMeasurementsAndLocation();
            camShape.InvalidateOverlayGeometry();
        }

        private static bool TryGetLoopFreeContour([NotNullWhen(true)] LeadPoint? leadPoint, [NotNullWhen(true)] ref CloseShapeTool? contour, BevelCuttingType bevelCuttingType = BevelCuttingType.Side, CloseShapeTool? parentContour = null)
        {
            if (leadPoint == null)
            {
                return false;
            }
            contour = ShapeHelper.CloneCloseShapeWithSameId(leadPoint.OriginalDrawObject as CloseShapeTool);
            if (contour == null)
            {
                return false;
            }
            contour.CloseShapeParam.DrawingObjects.Clear();
            contour.CloseShapeParam.DrawingObjects.AddRange(leadPoint.DrawObjects);
            return !LoopHelper.HasLoops(leadPoint.DrawObjects) || LoopHelper.DeleteLoopsAutomatic(contour, bevelCuttingType, parentContour);
        }

        private static void ArrangeInOrder(CloseShapeTool contour)
        {
            List<IDrawObject> ordered = ShapeHelper.ArrangeShapesInContinuousOrder(contour.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
            contour.CloseShapeParam.DrawingObjects.Clear();
            contour.CloseShapeParam.DrawingObjects.AddRange(ordered);
        }
    }
}
