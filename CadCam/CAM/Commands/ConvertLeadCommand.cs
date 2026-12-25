using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.CommonCut;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ConvertLeadCommand : BaseCommand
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
            await HandlePointer(mousePoint, commandSenderType).ConfigureAwait(true);
        }

        public override async void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            await HandlePointer(mousePoint, commandSenderType).ConfigureAwait(true);
        }

        private async Task HandlePointer(UnitPoint unitPoint_1, CommandEnums.CommandSenderType commandSenderType_0)
        {
            if (commandSenderType_0 == CommandEnums.CommandSenderType.MouseDown && CanExecute())
            {
                MousePoint = unitPoint_1;
                await ConvertAtPointer().ConfigureAwait(true);
                LeadHelper.ShowLeadDistortionWarning();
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
            CommonEnums.ApplyOperationMode mode = await wPFCamCanvas.SelectPartScope(MApplyOperationMode).ConfigureAwait(true);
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
                if (selectedLeadPoint_0.LeadPoint is not BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint
                    || selectedLeadPoint_0.ChildLeadPoint is not BevelLeadPoint bevelLeadPoint)
                {
                    return;
                }
                _ = LeadConversionHelper.ConvertBevelLead(bevelCloseShapeLeadPoint, bevelLeadPoint, geometry, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.TryApplyLeadBevels(bevelLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(bevelLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else if (selectedLeadPoint_0.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
            {
                bool useManualLeadInLeadOutSettings = wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                if (selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool
                    || selectedLeadPoint_0.ChildLeadPoint is not LastCutEdgeLeadPoint lastCutEdgeLeadPoint)
                {
                    return;
                }
                BevelCuttingType type = lastCutEdgeLeadPoint.Type;
                bool isOuterShape = closeShapeTool.IsOuterShape;
                bool flag2 = false;
                if (isOuterShape)
                {
                    flag2 = LeadPoint.HasSideAndBevelTransition(closeShapeTool);
                }
                if (flag2)
                {
                    IDrawObject idrawObject_ = selectedLeadPoint_0.IsLeadOutSelected ? lastCutEdgeLeadPoint.DrawObjects.Last() : lastCutEdgeLeadPoint.DrawObjects.First();
                    flag2 = LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_);
                }
                if (isOuterShape && !flag2 && useManualLeadInLeadOutSettings && type == BevelCuttingType.Side)
                {
                    Method3(wpfcamCanvas_0, selectedLeadPoint_0);
                    return;
                }
                if (selectedLeadPoint_0.LeadPoint is not LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                {
                    return;
                }
                _ = LeadConversionHelper.ConvertLastCutLead(lastCutCloseShapeLeadPoint, lastCutEdgeLeadPoint, geometry, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.TryApplyLeadBevels(lastCutEdgeLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(lastCutEdgeLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else if (selectedLeadPoint_0.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
            {
                bool useManualLeadInLeadOutSettings2 = wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                if (selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool2
                    || selectedLeadPoint_0.ChildLeadPoint is not MicroJointLeadPoint microJointLeadPoint)
                {
                    return;
                }
                bool flag3 = false;
                if (closeShapeTool2.IsOuterShape)
                {
                    flag3 = LeadPoint.HasSideAndBevelTransition(closeShapeTool2);
                }
                if (flag3)
                {
                    IDrawObject idrawObject_2 = selectedLeadPoint_0.IsLeadOutSelected ? microJointLeadPoint.DrawObjects.Last() : microJointLeadPoint.DrawObjects.First();
                    flag3 = LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_2);
                }
                if (!flag3 && useManualLeadInLeadOutSettings2)
                {
                    Method3(wpfcamCanvas_0, selectedLeadPoint_0);
                    return;
                }
                if (selectedLeadPoint_0.LeadPoint is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                {
                    return;
                }
                _ = LeadConversionHelper.ConvertMicroJointLead(microJointCloseShapeLeadPoint, microJointLeadPoint, geometry, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.TryApplyLeadBevels(microJointLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(microJointLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else if (selectedLeadPoint_0.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                if (selectedLeadPoint_0.LeadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeCloseShapeLeadPoint
                    || selectedLeadPoint_0.ChildLeadPoint is not CutEdgeNotCutEdgeLeadPoint cutEdgeLeadPoint)
                {
                    return;
                }
                bool useManualLeadInLeadOutSettings3 = wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                _ = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject;
                if (useManualLeadInLeadOutSettings3)
                {
                    Method3(wpfcamCanvas_0, selectedLeadPoint_0);
                    return;
                }
                _ = LeadConversionHelper.ConvertCutEdgeNotCutEdgeLead(cutEdgeCloseShapeLeadPoint, cutEdgeLeadPoint, geometry, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.TryApplyLeadBevels(cutEdgeLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(cutEdgeLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else
            {
                bool useManualLeadInLeadOutSettings4 = wpfcamCanvas_0.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                CloseShapeTool closeShapeTool_ = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
                bool flag4 = false;
                if (selectedLeadPoint_0.OriginalLeadPoint is OuterCloseShapeLeadPoint)
                {
                    flag4 = LeadPoint.HasSideAndBevelTransition(closeShapeTool_);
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
                _ = LeadConversionHelper.ConvertLead(selectedLeadPoint_0.LeadPoint, geometry, !selectedLeadPoint_0.IsLeadOutSelected);
                flag = LeadStrategyHelper.TryApplyLeadBevels(selectedLeadPoint_0.LeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(selectedLeadPoint_0.LeadPoint, checkLeadPointValidation_))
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
                if (LeadPartCheckState.bool_3)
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
                LeadHelper.SetLeadDistortionWarning(bool_2: true);
            }
            LeadHelper.ReplaceSelectedLeadPoint(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
        }

        private void Method3(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            if (selectedLeadPoint_0.LeadObject is not { } geometry)
            {
                return;
            }

            _ = wpfcamCanvas_0.ConfigurationSettings.DefaultLeadSettings;
            CloseShapeTool closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
            LeadPoint leadPoint = selectedLeadPoint_0.LeadPoint;
            if (leadPoint is MicroJointCloseShapeLeadPoint or LastCutCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                leadPoint = selectedLeadPoint_0.RequireChildLeadPoint();
            }
            bool flag = leadPoint.IsModified;
            CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!selectedLeadPoint_0.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (!LeadConversionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, wpfcamCanvas_0.ConfigurationSettings.DefaultLeadSettings, !selectedLeadPoint_0.IsLeadOutSelected, closeShapeTool.IsOuterShape, flag))
            {
                return;
            }
            bool flag2;
            if (!(flag2 = Method6(selectedLeadPoint_0)))
            {
                _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                if (LeadPartCheckState.bool_3)
                {
                    flag2 = true;
                }
            }
            if (!flag2 && leadPoint is CutEdgeNotCutEdgeLeadPoint)
            {
                LeadHelper.SetLeadDistortionWarning(bool_2: true);
                flag2 = true;
            }
            if (flag2)
            {
                if (LeadHelper.AreLeadPointsInsideSheet(leadPoint, checkLeadPointValidation_))
                {
                    LeadHelper.ReplaceSelectedLeadPoint(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
                }
                return;
            }
            if (flag)
            {
                flag = false;
                if (!LeadConversionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, wpfcamCanvas_0.ConfigurationSettings.DefaultLeadSettings, !selectedLeadPoint_0.IsLeadOutSelected, closeShapeTool.IsOuterShape, bool2: false))
                {
                    return;
                }
                if (!(flag2 = Method6(selectedLeadPoint_0)))
                {
                    _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                    if (LeadPartCheckState.bool_3)
                    {
                        flag2 = true;
                    }
                }
                if (!flag2 && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    LeadHelper.SetLeadDistortionWarning(bool_2: true);
                    flag2 = true;
                }
                if (flag2)
                {
                    if (LeadHelper.AreLeadPointsInsideSheet(leadPoint, checkLeadPointValidation_))
                    {
                        LeadHelper.ReplaceSelectedLeadPoint(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
                    }
                    return;
                }
            }
            LeadSettings defaultLeadSettings = wpfcamCanvas_0.ConfigurationSettings.AlternativeLeadSettings;
            if (!LeadConversionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, defaultLeadSettings, !selectedLeadPoint_0.IsLeadOutSelected, closeShapeTool.IsOuterShape, flag))
            {
                return;
            }
            if (!(flag2 = Method6(selectedLeadPoint_0)))
            {
                _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                if (LeadPartCheckState.bool_3)
                {
                    flag2 = true;
                }
            }
            if (!flag2 && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                LeadHelper.SetLeadDistortionWarning(bool_2: true);
                flag2 = true;
            }
            if (flag2 && LeadHelper.AreLeadPointsInsideSheet(leadPoint, checkLeadPointValidation_))
            {
                LeadHelper.ReplaceSelectedLeadPoint(wpfcamCanvas_0, wpfcamCanvas_0.ToolPath, selectedLeadPoint_0);
            }
        }

        private void Method4(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0, bool bool_3)
        {
            Method2(wpfcamCanvas_0, selectedLeadPoint_0);
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint_0.OriginalLeadPoint.RequireCamShape();
            CloseShapeTool closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException();
            List<CloseShapeTool>? list_ = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, selectedLeadPoint_0.Type);
            Method5(wpfcamCanvas_0, toolPath, list_, selectedLeadPoint_0);
            foreach (LeadPoint item in toolPath.ToList())
            {
                if (item is OriginLeadPoint || item is RemnantLeadPoint || selectedLeadPoint_0.Type != item.Type || LeadHelper.GetLeadPointType(selectedLeadPoint_0.OriginalLeadPoint) != LeadHelper.GetLeadPointType(item) || (item.RequireCamShape().UniqueID != camShape.UniqueID && item.RequireCamShape().Id != camShape.Id && Convert.ToString(item.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture)) || camShape == item.CamShape)
                {
                    continue;
                }
                if (bool_3)
                {
                    double double_ = item.RequireCamShape().RotationAngle % 360.0;
                    double double_2 = camShape.RotationAngle % 360.0;
                    if (!double_.EqualsInPrecision(double_2, 1.0))
                    {
                        continue;
                    }
                }
                if (item.RequireOriginalDrawObject().FamilyId == closeShapeTool.FamilyId)
                {
                    item.RequireCamShape().UpdateMeasurementsAndLocation();
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_0, item, toolPath, wpfcamCanvas_0);
                    if (selectedLeadPoint != null)
                    {
                        Method2(wpfcamCanvas_0, selectedLeadPoint);
                        List<CloseShapeTool>? list_2 = ShapeHelper.ApplyRotationToInnerContours(item.RequireCamShape(), list_, selectedLeadPoint_0.Type);
                        Method5(wpfcamCanvas_0, toolPath, list_2, selectedLeadPoint_0);
                        ShapeHelper.ResetRotationAngles(list_2);
                    }
                }
            }
            ShapeHelper.ResetRotationAngles(list_);
        }

        private void Method5(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, List<CloseShapeTool>? list_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            if (list_0 == null || list_0.Count == 0)
            {
                return;
            }
            foreach (CloseShapeTool item in list_0)
            {
                LeadPoint? leadPoint = toolPath_0.FindLeadPointByCloseShapeID(item.Id, selectedLeadPoint_0.Type);
                if (leadPoint != null && LeadHelper.GetLeadPointType(selectedLeadPoint_0.OriginalLeadPoint) == LeadHelper.GetLeadPointType(leadPoint))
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
            if (selectedLeadPoint_0.OriginalLeadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                bool flag;
                if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)))
                {
                    flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, selectedLeadPoint_0.Type);
                }
                if (!flag)
                {
                    bool bool_ = !bevelCloseShapeLeadPoint.RequireOriginalSideCloseShape().IsOuterShape;
                    LeadPoint childLeadPoint = selectedLeadPoint_0.RequireChildLeadPoint();
                    CloseShapeTool? closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(childLeadPoint.DrawObjects);
                    if (closeShapeTool_ is null)
                    {
                        return false;
                    }
                    LeadPoint leadPoint_ = childLeadPoint;
                    if (Method7(closeShapeTool_, ref leadPoint_, bool_, selectedLeadPoint_0.IsLeadOutSelected))
                    {
                        List<CAMShapeTool> ienumerable_ = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                           where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.RequireCamShape().UniqueID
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
                LeadPoint leadPoint_2 = selectedLeadPoint_0.RequireChildLeadPoint();
                bool flag2 = !(selectedLeadPoint_0.LeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException()).IsOuterShape;
                CloseShapeTool? closeShapeTool = MicroJointHelper.Smethod5(selectedLeadPoint_0.LeadPoint as MicroJointCloseShapeLeadPoint, bool_0: true);
                if (closeShapeTool == null)
                {
                    return false;
                }
                closeShapeTool.IsOuterShape = !flag2;
                if (Method7(closeShapeTool, ref leadPoint_2, flag2, selectedLeadPoint_0.IsLeadOutSelected))
                {
                    List<CAMShapeTool> ienumerable_2 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.RequireCamShape().UniqueID
                                                        select camshapeTool_0];
                    return !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_2, ienumerable_2);
                }
                return false;
            }
            if (selectedLeadPoint_0.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                LeadPoint leadPoint_3 = selectedLeadPoint_0.RequireChildLeadPoint();
                bool flag3 = !(selectedLeadPoint_0.LeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException()).IsOuterShape;
                CloseShapeTool? closeShapeTool2 = CutEdgeNotCutEdgeHelper.ToCloseShape(selectedLeadPoint_0.LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint);
                if (closeShapeTool2 == null)
                {
                    return false;
                }
                closeShapeTool2.IsOuterShape = !flag3;
                if (Method7(closeShapeTool2, ref leadPoint_3, flag3, selectedLeadPoint_0.IsLeadOutSelected))
                {
                    List<CAMShapeTool> ienumerable_3 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.RequireCamShape().UniqueID
                                                        select camshapeTool_0];
                    return !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_3, ienumerable_3);
                }
                return false;
            }
            CloseShapeTool? closeShapeTool_2 = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint_0.LeadPoint.DrawObjects);
            if (closeShapeTool_2 is null)
            {
                return false;
            }
            bool bool_2 = selectedLeadPoint_0.LeadPoint is not OuterCloseShapeLeadPoint;
            LeadPoint leadPoint_4 = selectedLeadPoint_0.LeadPoint;
            if (Method7(closeShapeTool_2, ref leadPoint_4, bool_2, selectedLeadPoint_0.IsLeadOutSelected))
            {
                List<CAMShapeTool> ienumerable_4 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                    where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.RequireCamShape().UniqueID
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
                    if (!(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag && !(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead)))
                {
                    return false;
                }
            }
            else
            {
                if (flag4)
                {
                    if (!(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag3 && !(flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead)))
                {
                    return false;
                }
            }
            return flag5 && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint_0, (CloseShapeTool)closeShapeTool_0.Clone(), !bool_4, bool_4);
        }
    }
}
