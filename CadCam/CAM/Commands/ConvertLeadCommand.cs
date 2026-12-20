using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class ConvertLeadCommand : BaseCommand
    {
        [CompilerGenerated]
        private CommonEnums.ApplyOperationMode applyOperationMode_0;

        private CommonEnums.ApplyOperationMode mApplyOperationMode
        {
            [CompilerGenerated]
            get
            {
                return applyOperationMode_0;
            }
            [CompilerGenerated]
            set
            {
                applyOperationMode_0 = value;
            }
        }

        public ConvertLeadCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus();
            await HandlePointer(mousePoint, commandSenderType);
        }

        public override async void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            await HandlePointer(mousePoint, commandSenderType);
        }

        private async Task HandlePointer(UnitPoint unitPoint_1, CommandEnums.CommandSenderType commandSenderType_0)
        {
            if (commandSenderType_0 == CommandEnums.CommandSenderType.MouseDown && CanExecute())
            {
                MousePoint = unitPoint_1;
                await ConvertAtPointer();
                LeadHelper.smethod_5();
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_LEAD_IN_LEAD_OUT_TO_CONVERT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_APPLICATION_ON_THE_WINDOW");
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private async Task ConvertAtPointer()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            SelectedLeadPoint leadPoint = LeadSelectionHelper.GetLeadPoint(wPFCamCanvas, MousePoint);
            if (leadPoint == null || leadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint || leadPoint.OriginalLeadPoint is OpenShapeLeadPoint || leadPoint.OriginalLeadPoint is MarkingShapeLeadPoint || (leadPoint.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint && CommonCutHelper.HasCommonCut(leadPoint.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool)))
            {
                return;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            CommonEnums.ApplyOperationMode mode = await wPFCamCanvas.SelectPartScope(mApplyOperationMode);
            if (mode == CommonEnums.ApplyOperationMode.Cancel)
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            mApplyOperationMode = mode;
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
            LeadHelper.SetLeadValidationParameters();
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (mApplyOperationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    method_2(wPFCamCanvas, leadPoint);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    method_4(wPFCamCanvas, leadPoint, bool_3: true);
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    method_4(wPFCamCanvas, leadPoint, bool_3: false);
                    break;
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }

        private void method_2(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            bool flag;
            CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!selectedLeadPoint_0.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (selectedLeadPoint_0.OriginalLeadPoint is BevelCloseShapeLeadPoint)
            {
                LeadConvertionHelper.ConvertBevelLead(selectedLeadPoint_0.LeadPoint as BevelCloseShapeLeadPoint, selectedLeadPoint_0.ChildLeadPoint as BevelLeadPoint, selectedLeadPoint_0.LeadObject, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.smethod_69(selectedLeadPoint_0.ChildLeadPoint);
                if (!LeadHelper.smethod_1(selectedLeadPoint_0.ChildLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else if (selectedLeadPoint_0.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
            {
                bool useManualLeadInLeadOutSettings = wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                CloseShapeTool closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
                BevelCuttingType type = selectedLeadPoint_0.ChildLeadPoint.Type;
                bool isOuterShape = closeShapeTool.IsOuterShape;
                bool flag2 = false;
                if (isOuterShape)
                {
                    flag2 = LeadPoint.smethod_3(closeShapeTool);
                }
                if (flag2)
                {
                    IDrawObject idrawObject_ = selectedLeadPoint_0.IsLeadOutSelected ? selectedLeadPoint_0.ChildLeadPoint.DrawObjects.Last() : selectedLeadPoint_0.ChildLeadPoint.DrawObjects.First();
                    flag2 = LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_);
                }
                if (isOuterShape && !flag2 && useManualLeadInLeadOutSettings && type == BevelCuttingType.Side)
                {
                    method_3(wpfcamCanvas_0, selectedLeadPoint_0);
                    return;
                }
                LeadConvertionHelper.ConvertLastCutLead(selectedLeadPoint_0.LeadPoint as LastCutCloseShapeLeadPoint, selectedLeadPoint_0.ChildLeadPoint as LastCutEdgeLeadPoint, selectedLeadPoint_0.LeadObject, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.smethod_69(selectedLeadPoint_0.ChildLeadPoint);
                if (!LeadHelper.smethod_1(selectedLeadPoint_0.ChildLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else if (selectedLeadPoint_0.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
            {
                bool useManualLeadInLeadOutSettings2 = wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                CloseShapeTool closeShapeTool2 = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
                bool flag3 = false;
                if (closeShapeTool2.IsOuterShape)
                {
                    flag3 = LeadPoint.smethod_3(closeShapeTool2);
                }
                if (flag3)
                {
                    IDrawObject idrawObject_2 = selectedLeadPoint_0.IsLeadOutSelected ? selectedLeadPoint_0.ChildLeadPoint.DrawObjects.Last() : selectedLeadPoint_0.ChildLeadPoint.DrawObjects.First();
                    flag3 = LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_2);
                }
                if (!flag3 && useManualLeadInLeadOutSettings2)
                {
                    method_3(wpfcamCanvas_0, selectedLeadPoint_0);
                    return;
                }
                LeadConvertionHelper.ConvertMicroJointLead(selectedLeadPoint_0.LeadPoint as MicroJointCloseShapeLeadPoint, selectedLeadPoint_0.ChildLeadPoint as MicroJointLeadPoint, selectedLeadPoint_0.LeadObject, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.smethod_69(selectedLeadPoint_0.ChildLeadPoint);
                if (!LeadHelper.smethod_1(selectedLeadPoint_0.ChildLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else if (selectedLeadPoint_0.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                bool useManualLeadInLeadOutSettings3 = wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                _ = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject;
                if (useManualLeadInLeadOutSettings3)
                {
                    method_3(wpfcamCanvas_0, selectedLeadPoint_0);
                    return;
                }
                LeadConvertionHelper.ConvertCutEdgeNotCutEdgeLead(selectedLeadPoint_0.LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint, selectedLeadPoint_0.ChildLeadPoint as CutEdgeNotCutEdgeLeadPoint, selectedLeadPoint_0.LeadObject, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.smethod_69(selectedLeadPoint_0.ChildLeadPoint);
                if (!LeadHelper.smethod_1(selectedLeadPoint_0.ChildLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else
            {
                bool useManualLeadInLeadOutSettings4 = wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                CloseShapeTool closeShapeTool_ = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
                bool flag4 = false;
                if (selectedLeadPoint_0.OriginalLeadPoint is OuterCloseShapeLeadPoint)
                {
                    flag4 = LeadPoint.smethod_3(closeShapeTool_);
                }
                if (flag4)
                {
                    IDrawObject idrawObject_3 = selectedLeadPoint_0.IsLeadOutSelected ? selectedLeadPoint_0.LeadPoint.DrawObjects.Last() : selectedLeadPoint_0.LeadPoint.DrawObjects.First();
                    flag4 = LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_3);
                }
                if (!flag4 && useManualLeadInLeadOutSettings4)
                {
                    method_3(wpfcamCanvas_0, selectedLeadPoint_0);
                    return;
                }
                LeadConvertionHelper.ConvertLead(selectedLeadPoint_0.LeadPoint, selectedLeadPoint_0.LeadObject, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.smethod_69(selectedLeadPoint_0.LeadPoint);
                if (!LeadHelper.smethod_1(selectedLeadPoint_0.LeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            if (!flag)
            {
                return;
            }
            bool flag5;
            if (!(flag5 = method_6(selectedLeadPoint_0)))
            {
                LeadHelper.WarnLeadIntersectsWithNestedShapes();
                if (Class206.bool_3)
                {
                    flag5 = true;
                }
            }
            if (!flag5)
            {
                if (!(selectedLeadPoint_0.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint))
                {
                    return;
                }
                LeadHelper.smethod_4(bool_2: true);
            }
            LeadHelper.smethod_90(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
        }

        private void method_3(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            LeadSettings defaultLeadSettings = wpfcamCanvas_0.ConfigurationSettings.DefaultLeadSettings;
            CloseShapeTool closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
            LeadPoint leadPoint = selectedLeadPoint_0.LeadPoint;
            if (leadPoint is MicroJointCloseShapeLeadPoint || leadPoint is LastCutCloseShapeLeadPoint || leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                leadPoint = selectedLeadPoint_0.ChildLeadPoint;
            }
            bool flag = leadPoint.IsModified;
            CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!selectedLeadPoint_0.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (!LeadConvertionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, selectedLeadPoint_0.LeadObject, wpfcamCanvas_0.ConfigurationSettings.DefaultLeadSettings, !selectedLeadPoint_0.IsLeadOutSelected, closeShapeTool.IsOuterShape, flag))
            {
                return;
            }
            bool flag2;
            if (!(flag2 = method_6(selectedLeadPoint_0)))
            {
                LeadHelper.WarnLeadIntersectsWithNestedShapes();
                if (Class206.bool_3)
                {
                    flag2 = true;
                }
            }
            if (!flag2 && leadPoint is CutEdgeNotCutEdgeLeadPoint)
            {
                LeadHelper.smethod_4(bool_2: true);
                flag2 = true;
            }
            if (flag2)
            {
                if (LeadHelper.smethod_1(leadPoint, checkLeadPointValidation_))
                {
                    LeadHelper.smethod_90(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
                }
                return;
            }
            if (flag)
            {
                flag = false;
                if (!LeadConvertionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, selectedLeadPoint_0.LeadObject, wpfcamCanvas_0.ConfigurationSettings.DefaultLeadSettings, !selectedLeadPoint_0.IsLeadOutSelected, closeShapeTool.IsOuterShape, bool_2: false))
                {
                    return;
                }
                if (!(flag2 = method_6(selectedLeadPoint_0)))
                {
                    LeadHelper.WarnLeadIntersectsWithNestedShapes();
                    if (Class206.bool_3)
                    {
                        flag2 = true;
                    }
                }
                if (!flag2 && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    LeadHelper.smethod_4(bool_2: true);
                    flag2 = true;
                }
                if (flag2)
                {
                    if (LeadHelper.smethod_1(leadPoint, checkLeadPointValidation_))
                    {
                        LeadHelper.smethod_90(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
                    }
                    return;
                }
            }
            defaultLeadSettings = wpfcamCanvas_0.ConfigurationSettings.AlternativeLeadSettings;
            if (!LeadConvertionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, selectedLeadPoint_0.LeadObject, defaultLeadSettings, !selectedLeadPoint_0.IsLeadOutSelected, closeShapeTool.IsOuterShape, flag))
            {
                return;
            }
            if (!(flag2 = method_6(selectedLeadPoint_0)))
            {
                LeadHelper.WarnLeadIntersectsWithNestedShapes();
                if (Class206.bool_3)
                {
                    flag2 = true;
                }
            }
            if (!flag2 && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                LeadHelper.smethod_4(bool_2: true);
                flag2 = true;
            }
            if (flag2 && LeadHelper.smethod_1(leadPoint, checkLeadPointValidation_))
            {
                LeadHelper.smethod_90(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
            }
        }

        private void method_4(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0, bool bool_3)
        {
            method_2(wpfcamCanvas_0, selectedLeadPoint_0);
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint_0.OriginalLeadPoint.CamShape;
            CloseShapeTool closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
            List<CloseShapeTool> list_ = ShapeHelper.smethod_72(camShape, closeShapeTool, selectedLeadPoint_0.Type);
            method_5(wpfcamCanvas_0, toolPath, list_, selectedLeadPoint_0);
            foreach (LeadPoint item in toolPath.ToList())
            {
                if (item is OriginLeadPoint || item is RemnantLeadPoint || selectedLeadPoint_0.Type != item.Type || LeadHelper.smethod_89(selectedLeadPoint_0.OriginalLeadPoint) != LeadHelper.smethod_89(item) || (item.CamShape.UniqueID != camShape.UniqueID && item.CamShape.Id != camShape.Id && Convert.ToString(item.CamShape.Data) != Convert.ToString(camShape.Data)) || camShape == item.CamShape)
                {
                    continue;
                }
                if (bool_3)
                {
                    double double_ = item.CamShape.RotationAngle % 360.0;
                    double double_2 = camShape.RotationAngle % 360.0;
                    if (!double_.EqualsInPrecision(double_2, 1.0))
                    {
                        continue;
                    }
                }
                if (item.OriginalDrawObject.FamilyId == closeShapeTool.FamilyId)
                {
                    item.CamShape.UpdateMeasurementsAndLocation();
                    SelectedLeadPoint selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_0, item, toolPath, wpfcamCanvas_0);
                    if (selectedLeadPoint != null)
                    {
                        method_2(wpfcamCanvas_0, selectedLeadPoint);
                        List<CloseShapeTool> list_2 = ShapeHelper.smethod_75(item.CamShape, list_, selectedLeadPoint_0.Type);
                        method_5(wpfcamCanvas_0, toolPath, list_2, selectedLeadPoint_0);
                        ShapeHelper.smethod_79(list_2);
                    }
                }
            }
            ShapeHelper.smethod_79(list_);
        }

        private void method_5(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, List<CloseShapeTool> list_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            if (list_0 == null || list_0.Count == 0)
            {
                return;
            }
            foreach (CloseShapeTool item in list_0)
            {
                LeadPoint leadPoint = toolPath_0.FindLeadPointByCloseShapeID(item.Id, selectedLeadPoint_0.Type);
                if (leadPoint != null && LeadHelper.smethod_89(selectedLeadPoint_0.OriginalLeadPoint) == LeadHelper.smethod_89(leadPoint))
                {
                    SelectedLeadPoint selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_0, leadPoint, toolPath_0, wpfcamCanvas_0);
                    if (selectedLeadPoint != null)
                    {
                        method_2(wpfcamCanvas_0, selectedLeadPoint);
                    }
                }
            }
        }

        private bool method_6(SelectedLeadPoint selectedLeadPoint_0)
        {
            if (selectedLeadPoint_0.OriginalLeadPoint is BevelCloseShapeLeadPoint)
            {
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = selectedLeadPoint_0.OriginalLeadPoint as BevelCloseShapeLeadPoint;
                bool flag;
                if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)))
                {
                    flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, selectedLeadPoint_0.Type);
                }
                if (!flag)
                {
                    bool bool_ = !bevelCloseShapeLeadPoint.OriginalSideCloseShape.IsOuterShape;
                    CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint_0.ChildLeadPoint.DrawObjects);
                    LeadPoint leadPoint_ = selectedLeadPoint_0.ChildLeadPoint;
                    if (method_7(closeShapeTool_, ref leadPoint_, bool_, selectedLeadPoint_0.IsLeadOutSelected))
                    {
                        List<CAMShapeTool> ienumerable_ = (from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                           where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID
                                                           select camshapeTool_0).ToList();
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_, ienumerable_))
                        {
                            return false;
                        }
                        return true;
                    }
                    return false;
                }
                return true;
            }
            if (selectedLeadPoint_0.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
            {
                return true;
            }
            if (selectedLeadPoint_0.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
            {
                LeadPoint leadPoint_2 = selectedLeadPoint_0.ChildLeadPoint;
                bool flag2 = !(selectedLeadPoint_0.LeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                CloseShapeTool closeShapeTool = MicroJointHelper.smethod_5(selectedLeadPoint_0.LeadPoint as MicroJointCloseShapeLeadPoint, bool_0: true);
                closeShapeTool.IsOuterShape = !flag2;
                if (method_7(closeShapeTool, ref leadPoint_2, flag2, selectedLeadPoint_0.IsLeadOutSelected))
                {
                    List<CAMShapeTool> ienumerable_2 = (from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID
                                                        select camshapeTool_0).ToList();
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_2, ienumerable_2))
                    {
                        return false;
                    }
                    return true;
                }
                return false;
            }
            if (selectedLeadPoint_0.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                LeadPoint leadPoint_3 = selectedLeadPoint_0.ChildLeadPoint;
                bool flag3 = !(selectedLeadPoint_0.LeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                CloseShapeTool closeShapeTool2 = CutEdgeNotCutEdgeHelper.smethod_20(selectedLeadPoint_0.LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint);
                closeShapeTool2.IsOuterShape = !flag3;
                if (method_7(closeShapeTool2, ref leadPoint_3, flag3, selectedLeadPoint_0.IsLeadOutSelected))
                {
                    List<CAMShapeTool> ienumerable_3 = (from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID
                                                        select camshapeTool_0).ToList();
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_3, ienumerable_3))
                    {
                        return false;
                    }
                    return true;
                }
                return false;
            }
            CloseShapeTool closeShapeTool_2 = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint_0.LeadPoint.DrawObjects);
            bool bool_2 = !(selectedLeadPoint_0.LeadPoint is OuterCloseShapeLeadPoint);
            LeadPoint leadPoint_4 = selectedLeadPoint_0.LeadPoint;
            if (method_7(closeShapeTool_2, ref leadPoint_4, bool_2, selectedLeadPoint_0.IsLeadOutSelected))
            {
                List<CAMShapeTool> ienumerable_4 = (from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                    where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID
                                                    select camshapeTool_0).ToList();
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint_0.LeadPoint, ienumerable_4))
                {
                    return false;
                }
                return true;
            }
            return false;
        }

        private bool method_7(CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_0, bool bool_3, bool bool_4)
        {
            _ = Configuration.GetConfiguration().DefaultLeadSettings;
            bool flag = leadPoint_0.LeadOutLength > 0.0;
            bool flag2 = leadPoint_0.LeadInLength > 0.0;
            bool flag3 = leadPoint_0.LeadOutLength > 0.0;
            bool flag4 = leadPoint_0.LeadInLength > 0.0;
            bool flag5;
            if (bool_3)
            {
                if (flag2)
                {
                    if (!(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead, bool_1: true)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag && !(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead, bool_1: true)))
                {
                    return false;
                }
            }
            else
            {
                if (flag4)
                {
                    if (!(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead, bool_1: true)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag3 && !(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead, bool_1: true)))
                {
                    return false;
                }
            }
            if (!flag5)
            {
                return false;
            }
            return !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint_0, (CloseShapeTool)closeShapeTool_0.Clone(), !bool_4, bool_4);
        }
    }
}
