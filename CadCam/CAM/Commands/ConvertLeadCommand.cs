using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    public class ConvertLeadCommand : BaseCommand
    {
        [field: CompilerGenerated]
        private CommonEnums.ApplyOperationMode MApplyOperationMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public ConvertLeadCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus();
            await HandlePointer(mousePoint, commandSenderType).ConfigureAwait(false);
        }

        public override async void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            await HandlePointer(mousePoint, commandSenderType).ConfigureAwait(false);
        }

        private async Task HandlePointer(UnitPoint unitPoint_1, CommandEnums.CommandSenderType commandSenderType_0)
        {
            if (commandSenderType_0 == CommandEnums.CommandSenderType.MouseDown && CanExecute())
            {
                MousePoint = unitPoint_1;
                await ConvertAtPointer().ConfigureAwait(false);
                LeadHelper.Smethod5();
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
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private async Task ConvertAtPointer()
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(wPFCamCanvas, MousePoint);
            if (leadPoint == null || leadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint || leadPoint.OriginalLeadPoint is OpenShapeLeadPoint || leadPoint.OriginalLeadPoint is MarkingShapeLeadPoint || (leadPoint.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint && CommonCutHelper.HasCommonCut(leadPoint.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool)))
            {
                return;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            CommonEnums.ApplyOperationMode mode = await wPFCamCanvas.SelectPartScope(MApplyOperationMode).ConfigureAwait(false);
            if (mode == CommonEnums.ApplyOperationMode.Cancel)
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            MApplyOperationMode = mode;
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
            LeadHelper.SetLeadValidationParameters();
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (MApplyOperationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    Method2(wPFCamCanvas, leadPoint);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    Method4(wPFCamCanvas, leadPoint, bool_3: true);
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    Method4(wPFCamCanvas, leadPoint, bool_3: false);
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }

        private void Method2(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            if (selectedLeadPoint_0.LeadObject is not { } geometry)
            {
                return;
            }

            bool flag;
            CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!selectedLeadPoint_0.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (selectedLeadPoint_0.OriginalLeadPoint is BevelCloseShapeLeadPoint)
            {
                _ = LeadConvertionHelper.ConvertBevelLead(selectedLeadPoint_0.LeadPoint as BevelCloseShapeLeadPoint, selectedLeadPoint_0.ChildLeadPoint as BevelLeadPoint, geometry, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.Smethod69(selectedLeadPoint_0.ChildLeadPoint);
                if (!LeadHelper.Smethod1(selectedLeadPoint_0.ChildLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else if (selectedLeadPoint_0.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
            {
                bool useManualLeadInLeadOutSettings = wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                CloseShapeTool? closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
                BevelCuttingType type = selectedLeadPoint_0.ChildLeadPoint.Type;
                bool isOuterShape = closeShapeTool.IsOuterShape;
                bool flag2 = false;
                if (isOuterShape)
                {
                    flag2 = LeadPoint.Smethod_3(closeShapeTool);
                }
                if (flag2)
                {
                    IDrawObject idrawObject_ = selectedLeadPoint_0.IsLeadOutSelected ? selectedLeadPoint_0.ChildLeadPoint.DrawObjects.Last() : selectedLeadPoint_0.ChildLeadPoint.DrawObjects.First();
                    flag2 = LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_);
                }
                if (isOuterShape && !flag2 && useManualLeadInLeadOutSettings && type == BevelCuttingType.Side)
                {
                    Method3(wpfcamCanvas_0, selectedLeadPoint_0);
                    return;
                }
                _ = LeadConvertionHelper.ConvertLastCutLead(selectedLeadPoint_0.LeadPoint as LastCutCloseShapeLeadPoint, selectedLeadPoint_0.ChildLeadPoint as LastCutEdgeLeadPoint, geometry, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.Smethod69(selectedLeadPoint_0.ChildLeadPoint);
                if (!LeadHelper.Smethod1(selectedLeadPoint_0.ChildLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else if (selectedLeadPoint_0.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
            {
                bool useManualLeadInLeadOutSettings2 = wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                CloseShapeTool? closeShapeTool2 = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
                bool flag3 = false;
                if (closeShapeTool2.IsOuterShape)
                {
                    flag3 = LeadPoint.Smethod_3(closeShapeTool2);
                }
                if (flag3)
                {
                    IDrawObject idrawObject_2 = selectedLeadPoint_0.IsLeadOutSelected ? selectedLeadPoint_0.ChildLeadPoint.DrawObjects.Last() : selectedLeadPoint_0.ChildLeadPoint.DrawObjects.First();
                    flag3 = LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_2);
                }
                if (!flag3 && useManualLeadInLeadOutSettings2)
                {
                    Method3(wpfcamCanvas_0, selectedLeadPoint_0);
                    return;
                }
                _ = LeadConvertionHelper.ConvertMicroJointLead(selectedLeadPoint_0.LeadPoint as MicroJointCloseShapeLeadPoint, selectedLeadPoint_0.ChildLeadPoint as MicroJointLeadPoint, geometry, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.Smethod69(selectedLeadPoint_0.ChildLeadPoint);
                if (!LeadHelper.Smethod1(selectedLeadPoint_0.ChildLeadPoint, checkLeadPointValidation_))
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
                    Method3(wpfcamCanvas_0, selectedLeadPoint_0);
                    return;
                }
                _ = LeadConvertionHelper.ConvertCutEdgeNotCutEdgeLead(selectedLeadPoint_0.LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint, selectedLeadPoint_0.ChildLeadPoint as CutEdgeNotCutEdgeLeadPoint, geometry, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.Smethod69(selectedLeadPoint_0.ChildLeadPoint);
                if (!LeadHelper.Smethod1(selectedLeadPoint_0.ChildLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else
            {
                bool useManualLeadInLeadOutSettings4 = wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                CloseShapeTool? closeShapeTool_ = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
                bool flag4 = false;
                if (selectedLeadPoint_0.OriginalLeadPoint is OuterCloseShapeLeadPoint)
                {
                    flag4 = LeadPoint.Smethod_3(closeShapeTool_);
                }
                if (flag4)
                {
                    IDrawObject idrawObject_3 = selectedLeadPoint_0.IsLeadOutSelected ? selectedLeadPoint_0.LeadPoint.DrawObjects.Last() : selectedLeadPoint_0.LeadPoint.DrawObjects.First();
                    flag4 = LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_3);
                }
                if (!flag4 && useManualLeadInLeadOutSettings4)
                {
                    Method3(wpfcamCanvas_0, selectedLeadPoint_0);
                    return;
                }
                _ = LeadConvertionHelper.ConvertLead(selectedLeadPoint_0.LeadPoint, geometry, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.Smethod69(selectedLeadPoint_0.LeadPoint);
                if (!LeadHelper.Smethod1(selectedLeadPoint_0.LeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            if (!flag)
            {
                return;
            }
            bool flag5;
            if (!(flag5 = Method6(selectedLeadPoint_0)))
            {
                _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                if (Class206.bool_3)
                {
                    flag5 = true;
                }
            }
            if (!flag5)
            {
                if (selectedLeadPoint_0.OriginalLeadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    return;
                }
                LeadHelper.Smethod_4(bool_2: true);
            }
            LeadHelper.Smethod90(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
        }

        private void Method3(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            if (selectedLeadPoint_0.LeadObject is not { } geometry)
            {
                return;
            }

            _ = wpfcamCanvas_0.ConfigurationSettings.DefaultLeadSettings;
            CloseShapeTool? closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
            LeadPoint leadPoint = selectedLeadPoint_0.LeadPoint;
            if (leadPoint is MicroJointCloseShapeLeadPoint or LastCutCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                leadPoint = selectedLeadPoint_0.ChildLeadPoint;
            }
            bool flag = leadPoint.IsModified;
            CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!selectedLeadPoint_0.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (!LeadConvertionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, wpfcamCanvas_0.ConfigurationSettings.DefaultLeadSettings, !selectedLeadPoint_0.IsLeadOutSelected, closeShapeTool.IsOuterShape, flag))
            {
                return;
            }
            bool flag2;
            if (!(flag2 = Method6(selectedLeadPoint_0)))
            {
                _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                if (Class206.bool_3)
                {
                    flag2 = true;
                }
            }
            if (!flag2 && leadPoint is CutEdgeNotCutEdgeLeadPoint)
            {
                LeadHelper.Smethod_4(bool_2: true);
                flag2 = true;
            }
            if (flag2)
            {
                if (LeadHelper.Smethod1(leadPoint, checkLeadPointValidation_))
                {
                    LeadHelper.Smethod90(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
                }
                return;
            }
            if (flag)
            {
                flag = false;
                if (!LeadConvertionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, wpfcamCanvas_0.ConfigurationSettings.DefaultLeadSettings, !selectedLeadPoint_0.IsLeadOutSelected, closeShapeTool.IsOuterShape, bool2: false))
                {
                    return;
                }
                if (!(flag2 = Method6(selectedLeadPoint_0)))
                {
                    _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                    if (Class206.bool_3)
                    {
                        flag2 = true;
                    }
                }
                if (!flag2 && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    LeadHelper.Smethod_4(bool_2: true);
                    flag2 = true;
                }
                if (flag2)
                {
                    if (LeadHelper.Smethod1(leadPoint, checkLeadPointValidation_))
                    {
                        LeadHelper.Smethod90(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
                    }
                    return;
                }
            }
            LeadSettings defaultLeadSettings = wpfcamCanvas_0.ConfigurationSettings.AlternativeLeadSettings;
            if (!LeadConvertionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, defaultLeadSettings, !selectedLeadPoint_0.IsLeadOutSelected, closeShapeTool.IsOuterShape, flag))
            {
                return;
            }
            if (!(flag2 = Method6(selectedLeadPoint_0)))
            {
                _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                if (Class206.bool_3)
                {
                    flag2 = true;
                }
            }
            if (!flag2 && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                LeadHelper.Smethod_4(bool_2: true);
                flag2 = true;
            }
            if (flag2 && LeadHelper.Smethod1(leadPoint, checkLeadPointValidation_))
            {
                LeadHelper.Smethod90(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
            }
        }

        private void Method4(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0, bool bool_3)
        {
            Method2(wpfcamCanvas_0, selectedLeadPoint_0);
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint_0.OriginalLeadPoint.CamShape;
            CloseShapeTool? closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
            List<CloseShapeTool>? list_ = ShapeHelper.Smethod72(camShape, closeShapeTool, selectedLeadPoint_0.Type);
            Method5(wpfcamCanvas_0, toolPath, list_, selectedLeadPoint_0);
            foreach (LeadPoint item in toolPath.ToList())
            {
                if (item is OriginLeadPoint || item is RemnantLeadPoint || selectedLeadPoint_0.Type != item.Type || LeadHelper.Smethod89(selectedLeadPoint_0.OriginalLeadPoint) != LeadHelper.Smethod89(item) || (item.CamShape.UniqueID != camShape.UniqueID && item.CamShape.Id != camShape.Id && Convert.ToString(item.CamShape.Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture)) || camShape == item.CamShape)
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
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_0, item, toolPath, wpfcamCanvas_0);
                    if (selectedLeadPoint != null)
                    {
                        Method2(wpfcamCanvas_0, selectedLeadPoint);
                        List<CloseShapeTool>? list_2 = ShapeHelper.Smethod75(item.CamShape, list_, selectedLeadPoint_0.Type);
                        Method5(wpfcamCanvas_0, toolPath, list_2, selectedLeadPoint_0);
                        ShapeHelper.Smethod79(list_2);
                    }
                }
            }
            ShapeHelper.Smethod79(list_);
        }

        private void Method5(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, List<CloseShapeTool> list_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            if (list_0 == null || list_0.Count == 0)
            {
                return;
            }
            foreach (CloseShapeTool item in list_0)
            {
                LeadPoint? leadPoint = toolPath_0.FindLeadPointByCloseShapeID(item.Id, selectedLeadPoint_0.Type);
                if (leadPoint != null && LeadHelper.Smethod89(selectedLeadPoint_0.OriginalLeadPoint) == LeadHelper.Smethod89(leadPoint))
                {
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_0, leadPoint, toolPath_0, wpfcamCanvas_0);
                    if (selectedLeadPoint != null)
                    {
                        Method2(wpfcamCanvas_0, selectedLeadPoint);
                    }
                }
            }
        }

        private bool Method6(SelectedLeadPoint selectedLeadPoint_0)
        {
            if (selectedLeadPoint_0.OriginalLeadPoint is BevelCloseShapeLeadPoint)
            {
                BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = selectedLeadPoint_0.OriginalLeadPoint as BevelCloseShapeLeadPoint;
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
                    if (Method7(closeShapeTool_, ref leadPoint_, bool_, selectedLeadPoint_0.IsLeadOutSelected))
                    {
                        List<CAMShapeTool> ienumerable_ = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                           where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID
                                                           select camshapeTool_0];
                        return !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_, ienumerable_);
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
                CloseShapeTool? closeShapeTool = MicroJointHelper.Smethod5(selectedLeadPoint_0.LeadPoint as MicroJointCloseShapeLeadPoint, bool_0: true);
                closeShapeTool.IsOuterShape = !flag2;
                if (Method7(closeShapeTool, ref leadPoint_2, flag2, selectedLeadPoint_0.IsLeadOutSelected))
                {
                    List<CAMShapeTool> ienumerable_2 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID
                                                        select camshapeTool_0];
                    return !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_2, ienumerable_2);
                }
                return false;
            }
            if (selectedLeadPoint_0.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                LeadPoint leadPoint_3 = selectedLeadPoint_0.ChildLeadPoint;
                bool flag3 = !(selectedLeadPoint_0.LeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                CloseShapeTool? closeShapeTool2 = CutEdgeNotCutEdgeHelper.Smethod20(selectedLeadPoint_0.LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint);
                closeShapeTool2.IsOuterShape = !flag3;
                if (Method7(closeShapeTool2, ref leadPoint_3, flag3, selectedLeadPoint_0.IsLeadOutSelected))
                {
                    List<CAMShapeTool> ienumerable_3 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID
                                                        select camshapeTool_0];
                    return !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_3, ienumerable_3);
                }
                return false;
            }
            CloseShapeTool closeShapeTool_2 = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint_0.LeadPoint.DrawObjects);
            bool bool_2 = selectedLeadPoint_0.LeadPoint is not OuterCloseShapeLeadPoint;
            LeadPoint leadPoint_4 = selectedLeadPoint_0.LeadPoint;
            if (Method7(closeShapeTool_2, ref leadPoint_4, bool_2, selectedLeadPoint_0.IsLeadOutSelected))
            {
                List<CAMShapeTool> ienumerable_4 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                    where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID
                                                    select camshapeTool_0];
                return !LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint_0.LeadPoint, ienumerable_4);
            }
            return false;
        }

        private static bool Method7(CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_0, bool bool_3, bool bool_4)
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
                    if (!(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead, bool1: true)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag && !(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead, bool1: true)))
                {
                    return false;
                }
            }
            else
            {
                if (flag4)
                {
                    if (!(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead, bool1: true)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag3 && !(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead, bool1: true)))
                {
                    return false;
                }
            }
            return flag5 && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint_0, (CloseShapeTool)closeShapeTool_0.Clone(), !bool_4, bool_4);
        }
    }
}
