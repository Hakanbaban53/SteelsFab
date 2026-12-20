using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class AutoLoopCommand : BaseCommand
    {
        private bool bool_3 = true;

        public override async void Execute()
        {
            if (CurrentCanvas is not CamCanvas canvas)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                await canvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (!bool_3 && LoopHelper.IsToolPathExist(canvas))
            {
                await canvas.ShowCommandMessage(canvas.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), canvas.GetUIMessage("INVALID_OPERATION"), MessageBoxIcon.Information);
                canvas.DataModel.RemoveSelectedObjects();
                canvas.DoInvalidate();
                return;
            }
            Configuration configuration = Configuration.GetConfiguration();
            bool accepted = await canvas.EditLoopSettings(configuration.LoopSetting);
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
                    method_0();
                }
                else
                {
                    method_2();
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

        private void method_0()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
            List<CAMShapeTool> selectedCAMShapes = wPFCamCanvas.GetSelectedCAMShapes();
            IEnumerable<CAMShapeTool> camShapes = wPFCamCanvas.GetCamShapes();
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            using (List<CAMShapeTool>.Enumerator enumerator = selectedCAMShapes.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool> func = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID;
                    List<CAMShapeTool> list_ = camShapes.Where(func).ToList();
                    CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
                    method_1(wPFCamCanvas, camshapeTool_0, list_, closedShapeOuterLayer, loopSetting);
                }
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
        }

        private bool method_1(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, CloseShapeTool closeShapeTool_0, LoopSetting loopSetting_0)
        {
            bool flag2 = false;
            bool flag3 = false;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            bool flag4 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Top);
            bool flag5 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom);
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
            if (flag4)
            {
                List<IDrawObject> collection2 = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection2);
            }
            if (flag5)
            {
                List<IDrawObject> collection3 = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection3);
            }
            bool flag = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0, loopSetting_0, list_0);
            if (flag4)
            {
                flag2 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0.TopBevelCloseShape, loopSetting_0, list_0);
            }
            if (flag5)
            {
                flag3 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0.BottomBevelCloseShape, loopSetting_0, list_0);
            }
            ShapeHelper.ConvertCurveToArc(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool_0: true);
            if (flag4)
            {
                ShapeHelper.ConvertCurveToArc(closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
            }
            if (flag5)
            {
                ShapeHelper.ConvertCurveToArc(closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
            }
            if (flag && !flag4 && !flag5)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camshapeTool_0.UniqueID, closeShapeTool_0.Id, drawingObjects));
            }
            else if (!flag2 && !flag3)
            {
                if (flag && (flag4 || flag5) && !flag2 && !flag3)
                {
                    wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                }
            }
            else
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            camshapeTool_0.UpdateMeasurementsAndLocation();
            camshapeTool_0.InvalidateOverlayGeometry();
            if (!flag && !flag2 && !flag3)
            {
                return false;
            }
            return true;
        }

        private void method_2()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
            List<CAMShapeTool> selectedCAMShapes = wPFCamCanvas.GetSelectedCAMShapes();
            IEnumerable<CAMShapeTool> camShapes = wPFCamCanvas.GetCamShapes();
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            using (List<CAMShapeTool>.Enumerator enumerator = selectedCAMShapes.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool> func = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID;
                    List<CAMShapeTool> list_ = camShapes.Where(func).ToList();
                    CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
                    method_3(wPFCamCanvas, camshapeTool_0, list_, closedShapeOuterLayer, loopSetting);
                }
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
        }

        private bool method_3(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, CloseShapeTool closeShapeTool_0, LoopSetting loopSetting_0)
        {
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            LeadPoint leadPoint = toolPath.FindLeadPoint(closeShapeTool_0);
            LeadPoint leadPoint2 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_0.TopBevelCloseShape, BevelCuttingType.Top);
            LeadPoint leadPoint3 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_0.BottomBevelCloseShape, BevelCuttingType.Bottom);
            if (leadPoint == null && leadPoint2 == null && leadPoint3 == null)
            {
                return method_1(wpfcamCanvas_0, camshapeTool_0, list_0, closeShapeTool_0, loopSetting_0);
            }
            LeadPoint leadPoint4 = LeadHelper.smethod_94(leadPoint);
            LeadPoint leadPoint5 = LeadHelper.smethod_94(leadPoint2);
            LeadPoint leadPoint6 = LeadHelper.smethod_94(leadPoint3);
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            if (leadPoint4 is LastCutCloseShapeLeadPoint)
            {
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint4 as LastCutCloseShapeLeadPoint;
                foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                {
                    if (!lastCutEdgeLeadPoint.HasLastCut)
                    {
                        CloseShapeTool closeShapeTool_1 = null;
                        if (method_4(lastCutEdgeLeadPoint, ref closeShapeTool_1, loopSetting_0, list_0, bool_4: true))
                        {
                            flag2 = true;
                            LoopHelper.smethod_39(lastCutEdgeLeadPoint, closeShapeTool_1, lastCutEdgeLeadPoint.Type, bool_0: false);
                        }
                    }
                }
            }
            else if (leadPoint4 is MicroJointCloseShapeLeadPoint)
            {
                MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = leadPoint4 as MicroJointCloseShapeLeadPoint;
                foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                {
                    CloseShapeTool closeShapeTool_2 = null;
                    if (method_4(microJointLeadPoint, ref closeShapeTool_2, loopSetting_0, list_0, bool_4: true))
                    {
                        flag2 = true;
                        LoopHelper.smethod_39(microJointLeadPoint, closeShapeTool_2, microJointLeadPoint.Type);
                    }
                }
                LoopHelper.smethod_43(microJointCloseShapeLeadPoint);
            }
            else if (leadPoint4 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint4 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                {
                    CloseShapeTool closeShapeTool_3 = null;
                    if (method_4(cutEdgeNotCutEdgeLeadPoint, ref closeShapeTool_3, loopSetting_0, list_0, bool_4: true))
                    {
                        flag2 = true;
                        LoopHelper.smethod_39(cutEdgeNotCutEdgeLeadPoint, closeShapeTool_3, cutEdgeNotCutEdgeLeadPoint.Type);
                    }
                }
                LoopHelper.smethod_43(cutEdgeNotCutEdgeCloseShapeLeadPoint);
            }
            else if (leadPoint4 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint4 as AutoOrderedCommonCutCloseShapeLeadPoint;
                foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                {
                    CloseShapeTool closeShapeTool_4 = null;
                    if (method_4(autoOrderedCommonCutLeadPoint, ref closeShapeTool_4, loopSetting_0, list_0, bool_4: true))
                    {
                        flag2 = true;
                        LoopHelper.smethod_39(autoOrderedCommonCutLeadPoint, closeShapeTool_4, autoOrderedCommonCutLeadPoint.Type);
                    }
                }
            }
            else
            {
                CloseShapeTool closeShapeTool_5 = null;
                if (method_4(leadPoint4, ref closeShapeTool_5, loopSetting_0, list_0, bool_4: false))
                {
                    flag2 = true;
                    LoopHelper.smethod_39(leadPoint4, closeShapeTool_5, leadPoint4.Type);
                }
            }
            if (leadPoint5 != null && !flag)
            {
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint5 as BevelCloseShapeLeadPoint;
                foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                {
                    CloseShapeTool closeShapeTool_6 = null;
                    if (method_4(bevelLeadPoint, ref closeShapeTool_6, loopSetting_0, list_0, bool_4: false))
                    {
                        flag3 = true;
                        LoopHelper.smethod_39(bevelLeadPoint, closeShapeTool_6, bevelLeadPoint.Type);
                    }
                }
            }
            if (leadPoint6 != null && !flag)
            {
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint2 = leadPoint6 as BevelCloseShapeLeadPoint;
                foreach (BevelLeadPoint bevelLeadPoint2 in bevelCloseShapeLeadPoint2.BevelLeadPoints)
                {
                    CloseShapeTool closeShapeTool_7 = null;
                    if (method_4(bevelLeadPoint2, ref closeShapeTool_7, loopSetting_0, list_0, bool_4: false))
                    {
                        flag4 = true;
                        LoopHelper.smethod_39(bevelLeadPoint2, closeShapeTool_7, bevelLeadPoint2.Type);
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
            if (flag2 && leadPoint != null)
            {
                int int_ = toolPath.IndexOf(leadPoint);
                LeadHelper.smethod_91(wpfcamCanvas_0, toolPath, leadPoint, leadPoint4, int_);
            }
            if (flag3 && leadPoint2 != null)
            {
                int int_2 = toolPath.IndexOf(leadPoint2);
                LeadHelper.smethod_91(wpfcamCanvas_0, toolPath, leadPoint2, leadPoint5, int_2);
            }
            if (flag4 && leadPoint3 != null)
            {
                int int_3 = toolPath.IndexOf(leadPoint3);
                LeadHelper.smethod_91(wpfcamCanvas_0, toolPath, leadPoint3, leadPoint6, int_3);
            }

            bool flag6 = false;
            bool flag7 = false;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            bool flag8 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Top);
            bool flag9 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom);
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
            if (flag8)
            {
                List<IDrawObject> collection2 = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection2);
            }
            if (flag9)
            {
                List<IDrawObject> collection3 = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection3);
            }
            bool flag5 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0, loopSetting_0, list_0);
            if (flag8)
            {
                if (leadPoint != null && leadPoint.LeadPointType != CommonEnums.LeadPointType.TransitBevelLeadpoint)
                {
                    flag6 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0.TopBevelCloseShape, loopSetting_0, list_0);
                }
                else if (leadPoint == null)
                {
                    flag6 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0.TopBevelCloseShape, loopSetting_0, list_0);
                }
            }
            if (flag9)
            {
                if (leadPoint != null && leadPoint.LeadPointType != CommonEnums.LeadPointType.TransitBevelLeadpoint)
                {
                    flag7 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0.BottomBevelCloseShape, loopSetting_0, list_0);
                }
                else if (leadPoint == null)
                {
                    flag7 = LoopHelper.CreateLoopsAutomatic(closeShapeTool_0.BottomBevelCloseShape, loopSetting_0, list_0);
                }
            }
            ShapeHelper.ConvertCurveToArc(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool_0: true);
            if (flag8)
            {
                ShapeHelper.ConvertCurveToArc(closeShapeTool_0.TopBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
            }
            if (flag9)
            {
                ShapeHelper.ConvertCurveToArc(closeShapeTool_0.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
            }
            if (flag5 && !flag8 && !flag9)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camshapeTool_0.UniqueID, closeShapeTool_0.Id, drawingObjects));
            }
            else if (flag6 || flag7)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            camshapeTool_0.UpdateMeasurementsAndLocation();
            camshapeTool_0.InvalidateOverlayGeometry();
            if (!flag5 && !flag6 && !flag7)
            {
                return false;
            }
            return true;
        }

        private bool method_4(LeadPoint leadPoint_0, ref CloseShapeTool closeShapeTool_0, LoopSetting loopSetting_0, List<CAMShapeTool> list_0, bool bool_4)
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
                ShapeHelper.ConvertArcToCurve(closeShapeTool_0.CloseShapeParam.DrawingObjects, bool_0: true);
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShapeTool_0);
                if (loopDetails == null || loopDetails.Count == 0)
                {
                    return false;
                }
                foreach (LoopDetails item in loopDetails)
                {
                    if (!LoopHelper.smethod_42(item, leadPoint_0))
                    {
                        LoopHelper.DeleteLoopsManually(leadPoint_0.Type, closeShapeTool_0, item.Loop);
                    }
                }
            }
            return result;
        }
    }
}
