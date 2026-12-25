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
        private readonly bool bool_3 = true;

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
            if (bool_3)
            {
                Method4();
            }
            else
            {
                Method0();
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void Method0()
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            if (LoopHelper.IsToolPathExist(wPFCamCanvas))
            {
                _ = CurrentCanvas.ShowCommandDialog(CurrentCanvas.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"),
                    CurrentCanvas.GetUIMessage("INVALID_OPERATION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                wPFCamCanvas.DataModel.RemoveSelectedObjects();
                wPFCamCanvas.DoInvalidate();
                return;
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            List<CAMShapeTool> selectedCAMShapes = wPFCamCanvas.GetSelectedCAMShapes();
            foreach (CAMShapeTool item in selectedCAMShapes)
            {
                Method_1(wPFCamCanvas, item);
                if (item.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId && !BevelShapeHelper.HasBevelParameters(item.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    List<IDrawObject> list_ = item.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
                    _ = new CommonCutBySelectionCommand()
                    {
                        CurrentCanvas = CurrentCanvas
                    };
                    GeneratedCurveAddRemoveHelper.AddGeneratedCurves(item, CurrentCanvas.ConfigurationSettings.CuttingOffset);
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(item.UniqueID, item.CAMShapeParam.RequireClosedShapeOuterLayer().Id, list_));
                }
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
        }

        private static void Method_1(CamCanvas camCanvas, CAMShapeTool camShape)
        {
            CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            bool flag = LoopHelper.CanDeleteLoopsFromCloseShape(closedShapeOuterLayer);
            bool flag2 = LoopHelper.CanDeleteLoopsFromCloseShape(closedShapeOuterLayer.TopBevelCloseShape);
            bool flag3 = LoopHelper.CanDeleteLoopsFromCloseShape(closedShapeOuterLayer.BottomBevelCloseShape);
            if (flag || flag2 || flag3)
            {
                Method2(flag, flag2, flag3, closedShapeOuterLayer, camShape, camCanvas);
                camShape.UpdateMeasurementsAndLocation();
                camShape.InvalidateOverlayGeometry();
            }
        }

        private static void Method2(bool bool_4, bool bool_5, bool bool_6, CloseShapeTool closeShape, CAMShapeTool camShape, CamCanvas camCanvas)
        {
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShape, bool0: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            Method7(closeShape);
            if (bool_5)
            {
                Method7(closeShape.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value."));
            }
            if (bool_6)
            {
                Method7(closeShape.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value."));
            }
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            if (bool_4)
            {
                flag = Method3(closeShape);
            }
            if (bool_5)
            {
                flag2 = Method3(closeShape.TopBevelCloseShape);
            }
            if (bool_6)
            {
                flag3 = Method3(closeShape.BottomBevelCloseShape, BevelCuttingType.Bottom, closeShape);
            }
            ShapeHelper.ConvertCurveToArc(closeShape.CloseShapeParam.DrawingObjects, bool0: true);
            if (bool_5)
            {
                ShapeHelper.ConvertCurveToArc((closeShape.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (bool_6)
            {
                ShapeHelper.ConvertCurveToArc((closeShape.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (flag && !bool_5 && !bool_6)
            {
                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camShape.UniqueID, closeShape.Id, drawingObjects));
            }
            else if (flag2 || flag3)
            {
                camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, camShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
        }

        private static bool Method3(CloseShapeTool? firstCloseShape, BevelCuttingType bevelCuttingType = BevelCuttingType.Side, CloseShapeTool? secondCloseShape = null)
        {
            bool result;
            if (!(result = LoopHelper.DeleteLoopsAutomatic(firstCloseShape, bevelCuttingType, secondCloseShape)))
            {
                return result;
            }
            if (!BevelShapeHelper.HasBevelParameters(firstCloseShape))
            {
                return result;
            }
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(firstCloseShape);
            BevelShapeHelper.ConvertToNormal(firstCloseShape);
            return result;
        }

        private void Method4()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            List<CAMShapeTool> selectedCAMShapes = wPFCamCanvas.GetSelectedCAMShapes();
            foreach (CAMShapeTool item in selectedCAMShapes)
            {
                Method5(wPFCamCanvas, item);
                if (item.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId && !BevelShapeHelper.HasBevelParameters(item.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    List<IDrawObject> list_ = item.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
                    _ = new CommonCutBySelectionCommand()
                    {
                        CurrentCanvas = CurrentCanvas
                    };
                    GeneratedCurveAddRemoveHelper.AddGeneratedCurves(item, CurrentCanvas.ConfigurationSettings.CuttingOffset);
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(item.UniqueID, item.CAMShapeParam.RequireClosedShapeOuterLayer().Id, list_));
                }
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
        }

        private static void Method5(CamCanvas camCanvas, CAMShapeTool camShape)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            LeadPoint? leadPoint = toolPath.FindLeadPoint(closedShapeOuterLayer);
            LeadPoint? leadPointByCloseShapeID = toolPath.FindLeadPointByCloseShapeID(closedShapeOuterLayer.TopBevelCloseShape, BevelCuttingType.Top);
            LeadPoint? otherLeadPointByCloseShapeID = toolPath.FindLeadPointByCloseShapeID(closedShapeOuterLayer.BottomBevelCloseShape, BevelCuttingType.Bottom);
            if (leadPoint == null && leadPointByCloseShapeID == null && otherLeadPointByCloseShapeID == null)
            {
                Method_1(camCanvas, camShape);
                return;
            }
            LeadPoint? otherLeadPoint = LeadHelper.CloneLeadPoint(leadPoint);
            LeadPoint? thirdLeadPoint = LeadHelper.CloneLeadPoint(leadPointByCloseShapeID);
            LeadPoint? fourthLeadPoint = LeadHelper.CloneLeadPoint(otherLeadPointByCloseShapeID);
            bool flag = true;
            bool flag2 = LoopHelper.CanDeleteLoopsFromCloseShape(closedShapeOuterLayer);
            bool flag3 = LoopHelper.CanDeleteLoopsFromCloseShape(closedShapeOuterLayer.TopBevelCloseShape);
            bool flag4 = LoopHelper.CanDeleteLoopsFromCloseShape(closedShapeOuterLayer.BottomBevelCloseShape);
            if (!flag2 && !flag3 && !flag4)
            {
                flag = false;
            }
            bool flag5 = true;
            bool flag6 = false;
            CloseShapeTool? closeShapeTool_ = null;
            CloseShapeTool? bevelContour = null;
            CloseShapeTool? otherBevelContour = null;
            if (otherLeadPoint != null)
            {
                if (otherLeadPoint is LastCutCloseShapeLeadPoint)
                {
                    flag6 = true;
                    closeShapeTool_ = LeadHelper.GetBevelContour(otherLeadPoint, BevelCuttingType.Side);
                    bevelContour = LeadHelper.GetBevelContour(otherLeadPoint, BevelCuttingType.Top);
                    otherBevelContour = LeadHelper.GetBevelContour(otherLeadPoint, BevelCuttingType.Bottom);
                }
                else
                {
                    closeShapeTool_ = LeadHelper.GetBevelContour(otherLeadPoint, BevelCuttingType.Side);
                }
            }
            if (thirdLeadPoint != null && !flag6)
            {
                bevelContour = LeadHelper.GetBevelContour(thirdLeadPoint, BevelCuttingType.Top);
            }
            if (fourthLeadPoint != null && !flag6)
            {
                otherBevelContour = LeadHelper.GetBevelContour(fourthLeadPoint, BevelCuttingType.Bottom);
            }
            bool flag7 = LoopHelper.CanDeleteLoopsFromCloseShape(closeShapeTool_);
            bool flag8 = LoopHelper.CanDeleteLoopsFromCloseShape(bevelContour);
            bool flag9 = LoopHelper.CanDeleteLoopsFromCloseShape(otherBevelContour);
            if (!flag7 && !flag8 && !flag9)
            {
                flag5 = false;
            }
            if (!flag && !flag5)
            {
                return;
            }
            if (flag5)
            {
                bool flag10 = false;
                bool flag11 = false;
                bool flag12 = false;
                if (flag7)
                {
                    if (otherLeadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                    {
                        foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                        {
                            if (!lastCutEdgeLeadPoint.HasLastCut)
                            {
                                CloseShapeTool? closeShape = null;
                                if (Method6(lastCutEdgeLeadPoint, ref closeShape))
                                {
                                    flag10 = true;
                                    LoopHelper.UpdateLeadDrawing(lastCutEdgeLeadPoint, closeShape, lastCutEdgeLeadPoint.Type);
                                }
                            }
                        }
                    }
                    else if (otherLeadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                    {
                        foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                        {
                            CloseShapeTool? otherCloseShape = null;
                            if (Method6(microJointLeadPoint, ref otherCloseShape))
                            {
                                flag10 = true;
                                LoopHelper.UpdateLeadDrawing(microJointLeadPoint, otherCloseShape, microJointLeadPoint.Type);
                            }
                        }
                    }
                    else if (otherLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                        {
                            CloseShapeTool? thirdCloseShape = null;
                            if (Method6(cutEdgeNotCutEdgeLeadPoint, ref thirdCloseShape))
                            {
                                flag10 = true;
                                LoopHelper.UpdateLeadDrawing(cutEdgeNotCutEdgeLeadPoint, thirdCloseShape, cutEdgeNotCutEdgeLeadPoint.Type);
                            }
                        }
                    }
                    else if (otherLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                    {
                        foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                        {
                            CloseShapeTool? fourthCloseShape = null;
                            if (Method6(autoOrderedCommonCutLeadPoint, ref fourthCloseShape))
                            {
                                flag10 = true;
                                LoopHelper.UpdateLeadDrawing(autoOrderedCommonCutLeadPoint, fourthCloseShape, autoOrderedCommonCutLeadPoint.Type);
                            }
                        }
                    }
                    else
                    {
                        CloseShapeTool? closeShapeTool_8 = null;
                        if (Method6(otherLeadPoint, ref closeShapeTool_8))
                        {
                            flag10 = true;
                            LoopHelper.UpdateLeadDrawing(otherLeadPoint, closeShapeTool_8, otherLeadPoint.Type);
                        }
                    }
                }
                if (!flag7 && flag6 && (flag8 || flag8))
                {
                    LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint2 = otherLeadPoint as LastCutCloseShapeLeadPoint;
                    foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint2 in (lastCutCloseShapeLeadPoint2 ?? throw new UnreachableException("lastCutCloseShapeLeadPoint2 has no value.")).LastCutEdgeLeadPoints)
                    {
                        if (!lastCutEdgeLeadPoint2.HasLastCut)
                        {
                            CloseShapeTool? closeShapeTool_9 = null;
                            if (Method6(lastCutEdgeLeadPoint2, ref closeShapeTool_9))
                            {
                                flag10 = true;
                                LoopHelper.UpdateLeadDrawing(lastCutEdgeLeadPoint2, closeShapeTool_9, lastCutEdgeLeadPoint2.Type);
                            }
                        }
                    }
                }
                if (flag8 && !flag6)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = thirdLeadPoint as BevelCloseShapeLeadPoint;
                    foreach (BevelLeadPoint item in (bevelCloseShapeLeadPoint ?? throw new UnreachableException("bevelCloseShapeLeadPoint has no value.")).BevelLeadPoints.ToList())
                    {
                        CloseShapeTool? firstCloseShape = null;
                        bool flag13;
                        if ((flag13 = Method6(item, ref firstCloseShape)) && (firstCloseShape ?? throw new UnreachableException("closeShapeTool_10 has no value.")).CloseShapeParam.DrawingObjects.IsNullOrEmpty())
                        {
                            _ = bevelCloseShapeLeadPoint.BevelLeadPoints.Remove(item);
                            flag11 = true;
                        }
                        else if (flag13)
                        {
                            flag11 = true;
                            LoopHelper.UpdateLeadDrawing(item, firstCloseShape ?? throw new UnreachableException("closeShapeTool_10 has no value."), item.Type);
                        }
                    }
                    LoopHelper.DeleteLoopCollectionFromParentLeadPoint(bevelCloseShapeLeadPoint);
                }
                if (flag9 && !flag6)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint2 = fourthLeadPoint as BevelCloseShapeLeadPoint;
                    foreach (BevelLeadPoint bevelLeadPoint in (bevelCloseShapeLeadPoint2 ?? throw new UnreachableException("bevelCloseShapeLeadPoint2 has no value.")).BevelLeadPoints.ToList())
                    {
                        CloseShapeTool? otherFirstCloseShape = null;
                        bool flag14;
                        if ((flag14 = Method6(bevelLeadPoint, ref otherFirstCloseShape, bevelLeadPoint.Type, closedShapeOuterLayer)) && (otherFirstCloseShape ?? throw new UnreachableException("closeShapeTool_11 has no value.")).CloseShapeParam.DrawingObjects.IsNullOrEmpty())
                        {
                            _ = bevelCloseShapeLeadPoint2.BevelLeadPoints.Remove(bevelLeadPoint);
                            flag12 = true;
                        }
                        else if (flag14)
                        {
                            flag12 = true;
                            LoopHelper.UpdateLeadDrawing(bevelLeadPoint, otherFirstCloseShape ?? throw new UnreachableException("closeShapeTool_11 has no value."), bevelLeadPoint.Type);
                        }
                    }
                    LoopHelper.DeleteLoopCollectionFromParentLeadPoint(bevelCloseShapeLeadPoint2);
                }
                if (flag6)
                {
                    if (!flag10)
                    {
                        return;
                    }
                }
                else if (!flag10 && !flag11 && !flag12)
                {
                    return;
                }
                if (flag10 && leadPoint != null)
                {
                    int int_ = toolPath.IndexOf(leadPoint);
                    LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, leadPoint, otherLeadPoint, int_);
                }
                if (flag11 && leadPointByCloseShapeID != null)
                {
                    int leadPointByCloseShapeIDIndex = toolPath.IndexOf(leadPointByCloseShapeID);
                    LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, leadPointByCloseShapeID, thirdLeadPoint, leadPointByCloseShapeIDIndex);
                }
                if (flag12 && otherLeadPointByCloseShapeID != null)
                {
                    int otherLeadPointByCloseShapeIDIndex = toolPath.IndexOf(otherLeadPointByCloseShapeID);
                    LeadHelper.ReplaceLeadPointWithUndo(camCanvas, toolPath, otherLeadPointByCloseShapeID, fourthLeadPoint, otherLeadPointByCloseShapeIDIndex);
                }
            }
            if (flag)
            {
                Method2(flag2, flag3, flag4, closedShapeOuterLayer, camShape, camCanvas);
            }
            camShape.UpdateMeasurementsAndLocation();
            camShape.InvalidateOverlayGeometry();
        }

        private static bool Method6([NotNullWhen(true)] LeadPoint? leadPoint, [NotNullWhen(true)] ref CloseShapeTool? firstCloseShape, BevelCuttingType bevelCuttingType = BevelCuttingType.Side, CloseShapeTool? secondCloseShape = null)
        {
            if (leadPoint == null)
            {
                return false;
            }
            firstCloseShape = ShapeHelper.CloneCloseShapeWithSameId(leadPoint.OriginalDrawObject as CloseShapeTool);
            if (firstCloseShape == null)
            {
                return false;
            }
            firstCloseShape.CloseShapeParam.DrawingObjects.Clear();
            firstCloseShape.CloseShapeParam.DrawingObjects.AddRange(leadPoint.DrawObjects);
            return !LoopHelper.HasLoops(leadPoint.DrawObjects) || LoopHelper.DeleteLoopsAutomatic(firstCloseShape, bevelCuttingType, secondCloseShape);
        }

        private static void Method7(CloseShapeTool closeShape)
        {
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShape.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(collection);
        }
    }
}
