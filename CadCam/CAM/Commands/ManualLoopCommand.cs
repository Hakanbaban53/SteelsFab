using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ManualLoopCommand : BaseCommand
    {
        private readonly bool bool_3 = true;

        public ManualLoopCommand()
        {
            CaptureSnapPoint = true;
        }

        public override async void Execute()
        {
            if (CurrentCanvas is not CamCanvas canvas)
            {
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
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                Configuration.Save(configuration);
                Configuration.ReadAndUpdateLastJobConfig();
            }
            else
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.None;
            }
            ShowCommandStatus(CurrentCommandStatusExtended);
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            MousePoint = mousePoint;
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                if (bool_3)
                {
                    Method_1();
                }
                else
                {
                    Method0();
                }
            }
            if (CaptureSnapPoint)
            {
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = CurrentCanvas.GetStatusBarMessage("CLICK_THE_WANTED_CORNER");
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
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

            LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, MousePoint);
            if (@class == null || @class.Boolean_0)
            {
                return;
            }
            if (!bool_3)
            {
                List<CAMShapeTool> list = [@class.CAMShapeTool_0];
                if (LoopHelper.IsToolPathExist(list, wPFCamCanvas.ToolPath))
                {
                    _ = CurrentCanvas.ShowCommandDialog(CurrentCanvas.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), CurrentCanvas.GetUIMessage("INVALID_OPERATION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    wPFCamCanvas.DataModel.RemoveSelectedObjects();
                    wPFCamCanvas.DoInvalidate();
                    return;
                }
            }
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, MousePoint, wPFCamCanvas, null, num);
            if (class2 == null || class2.Boolean_0)
            {
                return;
            }
            CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
            CloseShapeTool? closeShapeTool = null;
            closeShapeTool = (@class.BevelCuttingType_0 != BevelCuttingType.Side) ? ShapeHelper.CloneCloseShapeWithSameId(@class.IDrawObject_1 as CloseShapeTool, bool0: true) : ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool0: true);
            List<IDrawObject> drawingObjects = (closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool_.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
            closeShapeTool_.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_.CloseShapeParam.DrawingObjects.AddRange(collection);
            int int32_ = class2.Int32_0;
            CAMShapeTool camshapeTool_0 = class2.CAMShapeTool_0;
            List<CAMShapeTool> list_ = [.. from cAMShapeTool in wPFCamCanvas.GetCamShapes()
                                        where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                        select cAMShapeTool];
            int32_ = Smethod0(closeShapeTool_, int32_, MousePoint);
            bool flag = LoopHelper.CreateLoopsManually(@class.BevelCuttingType_0, closeShapeTool_, loopSetting, int32_, list_);
            ShapeHelper.ConvertCurveToArc(closeShapeTool_.CloseShapeParam.DrawingObjects, bool0: true);
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (flag)
            {
                if (@class.BevelCuttingType_0 == BevelCuttingType.Side)
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camshapeTool_0.UniqueID, closeShapeTool_.Id, drawingObjects));
                }
                else
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                }
                camshapeTool_0.InvalidateOverlayGeometry();
            }
            camshapeTool_0.ShapeParam.SetDirty(isDirty: true);
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
        }

        private void Method_1()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            ToolPath toolPath = wPFCamCanvas.ToolPath;
            LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            SelectedLeadPoint? leadPointBasedOnLeadDrawingObjects = LeadSelectionHelper.GetLeadPointBasedOnLeadDrawingObjects(wPFCamCanvas, MousePoint);
            if (leadPointBasedOnLeadDrawingObjects == null)
            {
                Method0();
            }
            else
            {
                if (leadPointBasedOnLeadDrawingObjects.LeadPoint is LastCutCloseShapeLeadPoint && ((LastCutEdgeLeadPoint)(leadPointBasedOnLeadDrawingObjects.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value."))).HasLastCut)
                {
                    return;
                }
                CAMShapeTool? camshapeTool_0 = leadPointBasedOnLeadDrawingObjects.LeadPoint.CamShape;
                ShapeFinder.ShapeHit? @class = LeadSelectionHelper.GetSelectedContour(leadPointBasedOnLeadDrawingObjects, MousePoint);
                if (@class == null || @class.Boolean_0)
                {
                    return;
                }
                bool flag = true;
                bool flag2 = false;
                CloseShapeTool? closeShapeTool = null;
                ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, MousePoint, wPFCamCanvas, null, num);
                if (class2 == null)
                {
                    if (leadPointBasedOnLeadDrawingObjects.LeadPoint is OuterCloseShapeLeadPoint)
                    {
                        CloseShapeTool? closeShapeTool_ = leadPointBasedOnLeadDrawingObjects.LeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (LeadPoint.HasSideAndBevelTransition(closeShapeTool_))
                        {
                            return;
                        }
                    }
                }
                else
                {
                    if (class2.Boolean_0)
                    {
                        return;
                    }
                    closeShapeTool = class2.CloseShapeTool_0;
                    flag2 = true;
                }
                List<CAMShapeTool> list_ = [.. from cAMShapeTool in wPFCamCanvas.GetCamShapes()
                                            where cAMShapeTool.UniqueID != (camshapeTool_0 ?? throw new UnreachableException("camshapeTool_0 has no value.")).UniqueID
                                            select cAMShapeTool];
                if (flag && flag2)
                {
                    bool flag3;
                    if (!(flag3 = Method2(wPFCamCanvas, leadPointBasedOnLeadDrawingObjects, MousePoint, num, list_)))
                    {
                        return;
                    }
                    CloseShapeTool? closeShapeTool2 = null;
                    closeShapeTool2 = (@class.BevelCuttingType_0 != BevelCuttingType.Side) ? ShapeHelper.CloneCloseShapeWithSameId(@class.IDrawObject_1 as CloseShapeTool, bool0: true) : ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, bool0: true);
                    List<IDrawObject> drawingObjects = (closeShapeTool2 ?? throw new UnreachableException("closeShapeTool2 has no value.")).CloseShapeParam.DrawingObjects;
                    CloseShapeTool? topBevelCloseShape = closeShapeTool2.TopBevelCloseShape;
                    CloseShapeTool? bottomBevelCloseShape = closeShapeTool2.BottomBevelCloseShape;
                    List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder((closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(collection);
                    int int32_ = (class2 ?? throw new UnreachableException("class2 has no value.")).Int32_0;
                    int32_ = Smethod0(closeShapeTool, int32_, MousePoint);
                    bool flag4 = LoopHelper.CreateLoopsManually(@class.BevelCuttingType_0, closeShapeTool, loopSetting, int32_, list_);
                    ShapeHelper.ConvertCurveToArc(closeShapeTool.CloseShapeParam.DrawingObjects, bool0: true);
                    wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    if (flag3)
                    {
                        LeadHelper.ReplaceSelectedLeadPoint(wPFCamCanvas, toolPath, leadPointBasedOnLeadDrawingObjects);
                    }
                    if (flag4)
                    {
                        if (@class.BevelCuttingType_0 == BevelCuttingType.Side)
                        {
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify((camshapeTool_0 ?? throw new UnreachableException("camshapeTool_0 has no value.")).UniqueID, closeShapeTool.Id, drawingObjects));
                        }
                        else
                        {
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset((camshapeTool_0 ?? throw new UnreachableException("camshapeTool_0 has no value.")).UniqueID, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                        }
                        camshapeTool_0.InvalidateOverlayGeometry();
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                else if (flag)
                {
                    bool flag5;
                    if (!(flag5 = Method2(wPFCamCanvas, leadPointBasedOnLeadDrawingObjects, MousePoint, num, list_)))
                    {
                        return;
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    if (flag5)
                    {
                        LeadHelper.ReplaceSelectedLeadPoint(wPFCamCanvas, toolPath, leadPointBasedOnLeadDrawingObjects);
                    }
                    wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                wPFCamCanvas.DoInvalidate();
            }
        }

        private static bool Method2(CamCanvas wpfcamCanvas_0, SelectedLeadPoint? selectedLeadPoint_0, UnitPoint unitPoint_1, double double_0, List<CAMShapeTool> list_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return false;
            }
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(selectedLeadPoint_0.LeadPoint.OriginalDrawObject as CloseShapeTool);
            if (closeShapeTool == null)
            {
                return false;
            }

            bool flag = false;
            BevelCuttingType bevelCuttingType;
            if (selectedLeadPoint_0.LeadPoint is not BevelCloseShapeLeadPoint and not LastCutCloseShapeLeadPoint and not MicroJointCloseShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint and not AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                bevelCuttingType = selectedLeadPoint_0.LeadPoint.Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                if (selectedLeadPoint_0.LeadPoint.LeadPointType == CommonEnums.LeadPointType.TransitBevelLeadpoint)
                {
                    closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(((CloseShapeTool)(selectedLeadPoint_0.LeadPoint.OriginalDrawObject ?? throw new UnreachableException("OriginalDrawObject has no value."))).TopBevelCloseShape);
                }
                (closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).CloseShapeParam.DrawingObjects.AddRange(selectedLeadPoint_0.LeadPoint.DrawObjects);
            }
            else
            {
                flag = true;
                bevelCuttingType = (selectedLeadPoint_0.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value.")).Type;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(selectedLeadPoint_0.ChildLeadPoint.DrawObjects);
            }
            int num = ShapeFinder.FindSegmentIndex(closeShapeTool, unitPoint_1, double_0);
            if (num < 0)
            {
                return false;
            }
            num = Smethod0(closeShapeTool, num, unitPoint_1);
            if (flag && !Smethod2(closeShapeTool, num))
            {
                return false;
            }
            bool result;
            if (result = LoopHelper.CreateLoopsManually(bevelCuttingType, closeShapeTool, wpfcamCanvas_0.ConfigurationSettings.LoopSetting, num, list_0))
            {
                if (!LoopHelper.AreSelectedLeadLoopsAtLeadPoint(selectedLeadPoint_0, closeShapeTool))
                {
                    return false;
                }
                ShapeHelper.ConvertArcToCurve(closeShapeTool.CloseShapeParam.DrawingObjects, bool0: true);
                LoopHelper.UpdateSelectedLeadDrawing(selectedLeadPoint_0, closeShapeTool);
                LoopHelper.RebuildChildLeadLoops(selectedLeadPoint_0.LeadPoint);
            }
            return result;
        }

        private static int Smethod0(CloseShapeTool closeShapeTool_0, int int_0, UnitPoint unitPoint_1)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            IDrawObject idrawObject_ = drawingObjects[int_0];
            if (Smethod1(idrawObject_))
            {
                return int_0;
            }
            int num = (int_0 == 0) ? (drawingObjects.Count - 1) : (int_0 - 1);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_);
            double num2 = PointHelper.Distance(startPoint, unitPoint_1);
            double num3 = PointHelper.Distance(endPoint, unitPoint_1);
            if (num2 < num3)
            {
                IDrawObject idrawObject_2 = drawingObjects[num];
                _ = Smethod1(idrawObject_2);
                return num;
            }
            int nextIndex = ShapeHelper.GetNextIndex(int_0, drawingObjects.Count);
            IDrawObject idrawObject_3 = drawingObjects[nextIndex];
            return Smethod1(idrawObject_3) ? nextIndex : int_0;
        }

        private static bool Smethod1(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ShapeParam.IsGeneratedObject() && (idrawObject_0 is CurveTool || idrawObject_0 is ArcTool);
        }

        private static bool Smethod2(CloseShapeTool closeShapeTool_0, int int_0)
        {
            if (closeShapeTool_0 != null && int_0 >= 0)
            {
                IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[int_0];
                if (!drawObject.ShapeParam.IsGenerated)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(int_0, closeShapeTool_0.CloseShapeParam.DrawingObjects.Count);
                    if (nextIndex < 0)
                    {
                        return false;
                    }
                    if (nextIndex == 0 && int_0 == closeShapeTool_0.CloseShapeParam.DrawingObjects.Count - 1)
                    {
                        return false;
                    }
                }
                return true;
            }
            return false;
        }
    }
}
