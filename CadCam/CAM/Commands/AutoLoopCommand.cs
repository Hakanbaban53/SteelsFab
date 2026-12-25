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
        private readonly bool bool_3 = true;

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
            if (!bool_3 && LoopHelper.IsToolPathExist(canvas))
            {
                await canvas.ShowCommandMessage(canvas.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), canvas.GetUIMessage("INVALID_OPERATION"), MessageBoxIcon.Information).ConfigureAwait(true);
                canvas.DataModel.RemoveSelectedObjects();
                canvas.DoInvalidate();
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
                if (!bool_3)
                {
                    Method0(canvas);
                }
                else
                {
                    Method2(canvas);
                }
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

        private static void Method0(CamCanvas wPFCamCanvas)
        {
            LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
            List<CAMShapeTool> selectedCAMShapes = wPFCamCanvas.GetSelectedCAMShapes();
            IEnumerable<CAMShapeTool> camShapes = wPFCamCanvas.GetCamShapes();
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            using (List<CAMShapeTool>.Enumerator enumerator = selectedCAMShapes.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    func = cAMShapeTool => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID;
                    List<CAMShapeTool> list_ = [.. camShapes.Where(func)];
                    CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
                    _ = Method_1(wPFCamCanvas, camshapeTool_0, list_, closedShapeOuterLayer, loopSetting);
                }
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
        }

        private static bool Method_1(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, CloseShapeTool closeShapeTool_0, LoopSetting loopSetting_0)
        {
            bool flag2 = false;
            bool flag3 = false;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool0: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            CloseShapeTool? topContour = closeShapeTool_0.TopBevelCloseShape;
            CloseShapeTool? bottomContour = closeShapeTool_0.BottomBevelCloseShape;
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
            if (topContour != null)
            {
                List<IDrawObject> collection2 = ShapeHelper.ArrangeShapesInContinuousOrder(topContour.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                topContour.CloseShapeParam.DrawingObjects.Clear();
                topContour.CloseShapeParam.DrawingObjects.AddRange(collection2);
            }
            if (bottomContour != null)
            {
                List<IDrawObject> collection3 = ShapeHelper.ArrangeShapesInContinuousOrder(bottomContour.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                bottomContour.CloseShapeParam.DrawingObjects.Clear();
                bottomContour.CloseShapeParam.DrawingObjects.AddRange(collection3);
            }
            bool flag = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0, loopSetting_0, list_0);
            if (topContour != null)
            {
                flag2 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0.TopBevelCloseShape, loopSetting_0, list_0);
            }
            if (bottomContour != null)
            {
                flag3 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0.BottomBevelCloseShape, loopSetting_0, list_0);
            }
            ShapeHelper.ConvertCurveToArc(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool0: true);
            if (topContour != null && closeShapeTool_0.TopBevelCloseShape is { } topLoopContour)
            {
                ShapeHelper.ConvertCurveToArc(topLoopContour.CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (bottomContour != null && closeShapeTool_0.BottomBevelCloseShape is { } bottomLoopContour)
            {
                ShapeHelper.ConvertCurveToArc(bottomLoopContour.CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (flag && topContour == null && bottomContour == null)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camshapeTool_0.UniqueID, closeShapeTool_0.Id, drawingObjects));
            }
            else if (!flag2 && !flag3)
            {
                if (flag && (topContour != null || bottomContour != null))
                {
                    wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                }
            }
            else
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            camshapeTool_0.UpdateMeasurementsAndLocation();
            camshapeTool_0.InvalidateOverlayGeometry();
            return flag || flag2 || flag3;
        }

        private static void Method2(CamCanvas wPFCamCanvas)
        {
            LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
            List<CAMShapeTool> selectedCAMShapes = wPFCamCanvas.GetSelectedCAMShapes();
            IEnumerable<CAMShapeTool> camShapes = wPFCamCanvas.GetCamShapes();
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            using (List<CAMShapeTool>.Enumerator enumerator = selectedCAMShapes.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    func = cAMShapeTool => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID;
                    List<CAMShapeTool> list_ = [.. camShapes.Where(func)];
                    CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
                    _ = Method3(wPFCamCanvas, camshapeTool_0, list_, closedShapeOuterLayer, loopSetting);
                }
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
        }

        private static bool Method3(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, CloseShapeTool closeShapeTool_0, LoopSetting loopSetting_0)
        {
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            LeadPoint? leadPoint = toolPath.FindLeadPoint(closeShapeTool_0);
            LeadPoint? leadPoint2 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_0.TopBevelCloseShape, BevelCuttingType.Top);
            LeadPoint? leadPoint3 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_0.BottomBevelCloseShape, BevelCuttingType.Bottom);
            if (leadPoint == null && leadPoint2 == null && leadPoint3 == null)
            {
                return Method_1(wpfcamCanvas_0, camshapeTool_0, list_0, closeShapeTool_0, loopSetting_0);
            }
            LeadPoint? leadPoint4 = LeadHelper.CloneLeadPoint(leadPoint);
            LeadPoint? leadPoint5 = LeadHelper.CloneLeadPoint(leadPoint2);
            LeadPoint? leadPoint6 = LeadHelper.CloneLeadPoint(leadPoint3);
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            if (leadPoint4 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
            {
                foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                {
                    if (!lastCutEdgeLeadPoint.HasLastCut)
                    {
                        CloseShapeTool? closeShapeTool_1 = null;
                        if (Method4(lastCutEdgeLeadPoint, ref closeShapeTool_1, loopSetting_0, list_0, bool_4: true))
                        {
                            flag2 = true;
                            LoopHelper.UpdateLeadDrawing(lastCutEdgeLeadPoint, closeShapeTool_1, lastCutEdgeLeadPoint.Type, bool_0: false);
                        }
                    }
                }
            }
            else if (leadPoint4 is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                {
                    CloseShapeTool? closeShapeTool_2 = null;
                    if (Method4(microJointLeadPoint, ref closeShapeTool_2, loopSetting_0, list_0, bool_4: true))
                    {
                        flag2 = true;
                        LoopHelper.UpdateLeadDrawing(microJointLeadPoint, closeShapeTool_2, microJointLeadPoint.Type);
                    }
                }
                LoopHelper.RebuildChildLeadLoops(microJointCloseShapeLeadPoint);
            }
            else if (leadPoint4 is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                {
                    CloseShapeTool? closeShapeTool_3 = null;
                    if (Method4(cutEdgeNotCutEdgeLeadPoint, ref closeShapeTool_3, loopSetting_0, list_0, bool_4: true))
                    {
                        flag2 = true;
                        LoopHelper.UpdateLeadDrawing(cutEdgeNotCutEdgeLeadPoint, closeShapeTool_3, cutEdgeNotCutEdgeLeadPoint.Type);
                    }
                }
                LoopHelper.RebuildChildLeadLoops(cutEdgeNotCutEdgeCloseShapeLeadPoint);
            }
            else if (leadPoint4 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                {
                    CloseShapeTool? closeShapeTool_4 = null;
                    if (Method4(autoOrderedCommonCutLeadPoint, ref closeShapeTool_4, loopSetting_0, list_0, bool_4: true))
                    {
                        flag2 = true;
                        LoopHelper.UpdateLeadDrawing(autoOrderedCommonCutLeadPoint, closeShapeTool_4, autoOrderedCommonCutLeadPoint.Type);
                    }
                }
            }
            else
            {
                CloseShapeTool? closeShapeTool_5 = null;
                if (Method4(leadPoint4, ref closeShapeTool_5, loopSetting_0, list_0, bool_4: false))
                {
                    flag2 = true;
                    LoopHelper.UpdateLeadDrawing(leadPoint4, closeShapeTool_5, leadPoint4.Type);
                }
            }
            if (leadPoint5 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint && !flag)
            {
                foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                {
                    CloseShapeTool? closeShapeTool_6 = null;
                    if (Method4(bevelLeadPoint, ref closeShapeTool_6, loopSetting_0, list_0, bool_4: false))
                    {
                        flag3 = true;
                        LoopHelper.UpdateLeadDrawing(bevelLeadPoint, closeShapeTool_6, bevelLeadPoint.Type);
                    }
                }
            }
            if (leadPoint6 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint2 && !flag)
            {
                foreach (BevelLeadPoint bevelLeadPoint2 in bevelCloseShapeLeadPoint2.BevelLeadPoints)
                {
                    CloseShapeTool? closeShapeTool_7 = null;
                    if (Method4(bevelLeadPoint2, ref closeShapeTool_7, loopSetting_0, list_0, bool_4: false))
                    {
                        flag4 = true;
                        LoopHelper.UpdateLeadDrawing(bevelLeadPoint2, closeShapeTool_7, bevelLeadPoint2.Type);
                    }
                }
            }
            if (flag)
            {
                if (!flag2)
                {
                    return false;
                }
            }
            else if (leadPoint != null && !flag2 && leadPoint2 != null && !flag3 && leadPoint3 != null && !flag4)
            {
                return false;
            }
            if (flag2 && leadPoint != null && leadPoint4 != null)
            {
                int int_ = toolPath.IndexOf(leadPoint);
                LeadHelper.ReplaceLeadPointWithUndo(wpfcamCanvas_0, toolPath, leadPoint, leadPoint4, int_);
            }
            if (flag3 && leadPoint2 != null && leadPoint5 != null)
            {
                int int_2 = toolPath.IndexOf(leadPoint2);
                LeadHelper.ReplaceLeadPointWithUndo(wpfcamCanvas_0, toolPath, leadPoint2, leadPoint5, int_2);
            }
            if (flag4 && leadPoint3 != null && leadPoint6 != null)
            {
                int int_3 = toolPath.IndexOf(leadPoint3);
                LeadHelper.ReplaceLeadPointWithUndo(wpfcamCanvas_0, toolPath, leadPoint3, leadPoint6, int_3);
            }

            bool flag6 = false;
            bool flag7 = false;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool0: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            CloseShapeTool? topContour = closeShapeTool_0.TopBevelCloseShape;
            CloseShapeTool? bottomContour = closeShapeTool_0.BottomBevelCloseShape;
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
            if (topContour != null)
            {
                List<IDrawObject> collection2 = ShapeHelper.ArrangeShapesInContinuousOrder(topContour.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                topContour.CloseShapeParam.DrawingObjects.Clear();
                topContour.CloseShapeParam.DrawingObjects.AddRange(collection2);
            }
            if (bottomContour != null)
            {
                List<IDrawObject> collection3 = ShapeHelper.ArrangeShapesInContinuousOrder(bottomContour.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                bottomContour.CloseShapeParam.DrawingObjects.Clear();
                bottomContour.CloseShapeParam.DrawingObjects.AddRange(collection3);
            }
            bool flag5 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0, loopSetting_0, list_0);
            if (topContour != null && leadPoint?.LeadPointType != CommonEnums.LeadPointType.TransitBevelLeadpoint)
            {
                flag6 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0.TopBevelCloseShape, loopSetting_0, list_0);
            }
            if (bottomContour != null && leadPoint?.LeadPointType != CommonEnums.LeadPointType.TransitBevelLeadpoint)
            {
                flag7 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0.BottomBevelCloseShape, loopSetting_0, list_0);
            }
            ShapeHelper.ConvertCurveToArc(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool0: true);
            if (topContour != null && closeShapeTool_0.TopBevelCloseShape is { } topLoopContour)
            {
                ShapeHelper.ConvertCurveToArc(topLoopContour.CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (bottomContour != null && closeShapeTool_0.BottomBevelCloseShape is { } bottomLoopContour)
            {
                ShapeHelper.ConvertCurveToArc(bottomLoopContour.CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (flag5 && topContour == null && bottomContour == null)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camshapeTool_0.UniqueID, closeShapeTool_0.Id, drawingObjects));
            }
            else if (flag6 || flag7)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            camshapeTool_0.UpdateMeasurementsAndLocation();
            camshapeTool_0.InvalidateOverlayGeometry();
            return flag5 || flag6 || flag7;
        }

        private static bool Method4([NotNullWhen(true)] LeadPoint? leadPoint_0, [NotNullWhen(true)] ref CloseShapeTool? closeShapeTool_0, LoopSetting loopSetting_0, List<CAMShapeTool> list_0, bool bool_4)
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
            bool result;
            if (result = LoopHelper.CreateLoopsAutomaticOnLeadPoint(closeShapeTool_0, loopSetting_0, list_0, bool_4))
            {
                ShapeHelper.ConvertArcToCurve(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool0: true);
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShapeTool_0);
                if (loopDetails == null || loopDetails.Count == 0)
                {
                    return false;
                }
                foreach (LoopDetails item in loopDetails)
                {
                    if (!LoopHelper.IsLoopAtLeadPoint(item, leadPoint_0))
                    {
                        _ = LoopHelper.DeleteLoopsManually(leadPoint_0.Type, closeShapeTool_0, item.Loop);
                    }
                }
            }
            return result;
        }
    }
}
