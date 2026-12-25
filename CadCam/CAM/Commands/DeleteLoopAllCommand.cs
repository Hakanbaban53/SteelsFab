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

        private static void Method_1(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
        {
            CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
            bool flag = LoopHelper.CanDeleteLoopsFromCloseShape(closedShapeOuterLayer);
            bool flag2 = LoopHelper.CanDeleteLoopsFromCloseShape(closedShapeOuterLayer.TopBevelCloseShape);
            bool flag3 = LoopHelper.CanDeleteLoopsFromCloseShape(closedShapeOuterLayer.BottomBevelCloseShape);
            if (flag || flag2 || flag3)
            {
                Method2(flag, flag2, flag3, closedShapeOuterLayer, camshapeTool_0, wpfcamCanvas_0);
                camshapeTool_0.UpdateMeasurementsAndLocation();
                camshapeTool_0.InvalidateOverlayGeometry();
            }
        }

        private static void Method2(bool bool_4, bool bool_5, bool bool_6, CloseShapeTool closeShapeTool_0, CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0)
        {
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool0: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            Method7(closeShapeTool_0);
            if (bool_5)
            {
                Method7(closeShapeTool_0.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value."));
            }
            if (bool_6)
            {
                Method7(closeShapeTool_0.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value."));
            }
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            if (bool_4)
            {
                flag = Method3(closeShapeTool_0);
            }
            if (bool_5)
            {
                flag2 = Method3(closeShapeTool_0.TopBevelCloseShape);
            }
            if (bool_6)
            {
                flag3 = Method3(closeShapeTool_0.BottomBevelCloseShape, BevelCuttingType.Bottom, closeShapeTool_0);
            }
            ShapeHelper.ConvertCurveToArc(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool0: true);
            if (bool_5)
            {
                ShapeHelper.ConvertCurveToArc((closeShapeTool_0.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (bool_6)
            {
                ShapeHelper.ConvertCurveToArc((closeShapeTool_0.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (flag && !bool_5 && !bool_6)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camshapeTool_0.UniqueID, closeShapeTool_0.Id, drawingObjects));
            }
            else if (flag2 || flag3)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
        }

        private static bool Method3(CloseShapeTool? closeShapeTool_0, BevelCuttingType bevelCuttingType_0 = BevelCuttingType.Side, CloseShapeTool? closeShapeTool_1 = null)
        {
            bool result;
            if (!(result = LoopHelper.DeleteLoopsAutomatic(closeShapeTool_0, bevelCuttingType_0, closeShapeTool_1)))
            {
                return result;
            }
            if (!BevelShapeHelper.HasBevelParameters(closeShapeTool_0))
            {
                return result;
            }
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool_0);
            BevelShapeHelper.Smethod20(closeShapeTool_0);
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

        private static void Method5(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
        {
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
            LeadPoint? leadPoint = toolPath.FindLeadPoint(closedShapeOuterLayer);
            LeadPoint? leadPoint2 = toolPath.FindLeadPointByCloseShapeID(closedShapeOuterLayer.TopBevelCloseShape, BevelCuttingType.Top);
            LeadPoint? leadPoint3 = toolPath.FindLeadPointByCloseShapeID(closedShapeOuterLayer.BottomBevelCloseShape, BevelCuttingType.Bottom);
            if (leadPoint == null && leadPoint2 == null && leadPoint3 == null)
            {
                Method_1(wpfcamCanvas_0, camshapeTool_0);
                return;
            }
            LeadPoint? leadPoint4 = LeadHelper.CloneLeadPoint(leadPoint);
            LeadPoint? leadPoint5 = LeadHelper.CloneLeadPoint(leadPoint2);
            LeadPoint? leadPoint6 = LeadHelper.CloneLeadPoint(leadPoint3);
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
            CloseShapeTool? closeShapeTool_2 = null;
            CloseShapeTool? closeShapeTool_3 = null;
            if (leadPoint4 != null)
            {
                if (leadPoint4 is LastCutCloseShapeLeadPoint)
                {
                    flag6 = true;
                    closeShapeTool_ = LeadHelper.GetBevelContour(leadPoint4, BevelCuttingType.Side);
                    closeShapeTool_2 = LeadHelper.GetBevelContour(leadPoint4, BevelCuttingType.Top);
                    closeShapeTool_3 = LeadHelper.GetBevelContour(leadPoint4, BevelCuttingType.Bottom);
                }
                else
                {
                    closeShapeTool_ = LeadHelper.GetBevelContour(leadPoint4, BevelCuttingType.Side);
                }
            }
            if (leadPoint5 != null && !flag6)
            {
                closeShapeTool_2 = LeadHelper.GetBevelContour(leadPoint5, BevelCuttingType.Top);
            }
            if (leadPoint6 != null && !flag6)
            {
                closeShapeTool_3 = LeadHelper.GetBevelContour(leadPoint6, BevelCuttingType.Bottom);
            }
            bool flag7 = LoopHelper.CanDeleteLoopsFromCloseShape(closeShapeTool_);
            bool flag8 = LoopHelper.CanDeleteLoopsFromCloseShape(closeShapeTool_2);
            bool flag9 = LoopHelper.CanDeleteLoopsFromCloseShape(closeShapeTool_3);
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
                    if (leadPoint4 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                    {
                        foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                        {
                            if (!lastCutEdgeLeadPoint.HasLastCut)
                            {
                                CloseShapeTool? closeShapeTool_4 = null;
                                if (Method6(lastCutEdgeLeadPoint, ref closeShapeTool_4))
                                {
                                    flag10 = true;
                                    LoopHelper.UpdateLeadDrawing(lastCutEdgeLeadPoint, closeShapeTool_4, lastCutEdgeLeadPoint.Type);
                                }
                            }
                        }
                    }
                    else if (leadPoint4 is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                    {
                        foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                        {
                            CloseShapeTool? closeShapeTool_5 = null;
                            if (Method6(microJointLeadPoint, ref closeShapeTool_5))
                            {
                                flag10 = true;
                                LoopHelper.UpdateLeadDrawing(microJointLeadPoint, closeShapeTool_5, microJointLeadPoint.Type);
                            }
                        }
                    }
                    else if (leadPoint4 is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                        {
                            CloseShapeTool? closeShapeTool_6 = null;
                            if (Method6(cutEdgeNotCutEdgeLeadPoint, ref closeShapeTool_6))
                            {
                                flag10 = true;
                                LoopHelper.UpdateLeadDrawing(cutEdgeNotCutEdgeLeadPoint, closeShapeTool_6, cutEdgeNotCutEdgeLeadPoint.Type);
                            }
                        }
                    }
                    else if (leadPoint4 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                    {
                        foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                        {
                            CloseShapeTool? closeShapeTool_7 = null;
                            if (Method6(autoOrderedCommonCutLeadPoint, ref closeShapeTool_7))
                            {
                                flag10 = true;
                                LoopHelper.UpdateLeadDrawing(autoOrderedCommonCutLeadPoint, closeShapeTool_7, autoOrderedCommonCutLeadPoint.Type);
                            }
                        }
                    }
                    else
                    {
                        CloseShapeTool? closeShapeTool_8 = null;
                        if (Method6(leadPoint4, ref closeShapeTool_8))
                        {
                            flag10 = true;
                            LoopHelper.UpdateLeadDrawing(leadPoint4, closeShapeTool_8, leadPoint4.Type);
                        }
                    }
                }
                if (!flag7 && flag6 && (flag8 || flag8))
                {
                    LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint2 = leadPoint4 as LastCutCloseShapeLeadPoint;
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
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = leadPoint5 as BevelCloseShapeLeadPoint;
                    foreach (BevelLeadPoint item in (bevelCloseShapeLeadPoint ?? throw new UnreachableException("bevelCloseShapeLeadPoint has no value.")).BevelLeadPoints.ToList())
                    {
                        CloseShapeTool? closeShapeTool_10 = null;
                        bool flag13;
                        if ((flag13 = Method6(item, ref closeShapeTool_10)) && (closeShapeTool_10 ?? throw new UnreachableException("closeShapeTool_10 has no value.")).CloseShapeParam.DrawingObjects.IsNullOrEmpty())
                        {
                            _ = bevelCloseShapeLeadPoint.BevelLeadPoints.Remove(item);
                            flag11 = true;
                        }
                        else if (flag13)
                        {
                            flag11 = true;
                            LoopHelper.UpdateLeadDrawing(item, closeShapeTool_10 ?? throw new UnreachableException("closeShapeTool_10 has no value."), item.Type);
                        }
                    }
                    LoopHelper.DeleteLoopCollectionFromParentLeadPoint(bevelCloseShapeLeadPoint);
                }
                if (flag9 && !flag6)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint2 = leadPoint6 as BevelCloseShapeLeadPoint;
                    foreach (BevelLeadPoint item2 in (bevelCloseShapeLeadPoint2 ?? throw new UnreachableException("bevelCloseShapeLeadPoint2 has no value.")).BevelLeadPoints.ToList())
                    {
                        CloseShapeTool? closeShapeTool_11 = null;
                        bool flag14;
                        if ((flag14 = Method6(item2, ref closeShapeTool_11, item2.Type, closedShapeOuterLayer)) && (closeShapeTool_11 ?? throw new UnreachableException("closeShapeTool_11 has no value.")).CloseShapeParam.DrawingObjects.IsNullOrEmpty())
                        {
                            _ = bevelCloseShapeLeadPoint2.BevelLeadPoints.Remove(item2);
                            flag12 = true;
                        }
                        else if (flag14)
                        {
                            flag12 = true;
                            LoopHelper.UpdateLeadDrawing(item2, closeShapeTool_11 ?? throw new UnreachableException("closeShapeTool_11 has no value."), item2.Type);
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
                    LeadHelper.ReplaceLeadPointWithUndo(wpfcamCanvas_0, toolPath, leadPoint, leadPoint4, int_);
                }
                if (flag11 && leadPoint2 != null)
                {
                    int int_2 = toolPath.IndexOf(leadPoint2);
                    LeadHelper.ReplaceLeadPointWithUndo(wpfcamCanvas_0, toolPath, leadPoint2, leadPoint5, int_2);
                }
                if (flag12 && leadPoint3 != null)
                {
                    int int_3 = toolPath.IndexOf(leadPoint3);
                    LeadHelper.ReplaceLeadPointWithUndo(wpfcamCanvas_0, toolPath, leadPoint3, leadPoint6, int_3);
                }
            }
            if (flag)
            {
                Method2(flag2, flag3, flag4, closedShapeOuterLayer, camshapeTool_0, wpfcamCanvas_0);
            }
            camshapeTool_0.UpdateMeasurementsAndLocation();
            camshapeTool_0.InvalidateOverlayGeometry();
        }

        private static bool Method6([NotNullWhen(true)] LeadPoint? leadPoint_0, [NotNullWhen(true)] ref CloseShapeTool? closeShapeTool_0, BevelCuttingType bevelCuttingType_0 = BevelCuttingType.Side, CloseShapeTool? closeShapeTool_1 = null)
        {
            if (leadPoint_0 == null)
            {
                return false;
            }
            closeShapeTool_0 = ShapeHelper.CloneCloseShapeWithSameId(leadPoint_0.OriginalDrawObject as CloseShapeTool);
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(leadPoint_0.DrawObjects);
            return !LoopHelper.HasLoops(leadPoint_0.DrawObjects) || LoopHelper.DeleteLoopsAutomatic(closeShapeTool_0, bevelCuttingType_0, closeShapeTool_1);
        }

        private static void Method7(CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
        }
    }
}
