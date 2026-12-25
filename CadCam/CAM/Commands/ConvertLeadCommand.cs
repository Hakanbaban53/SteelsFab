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
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ConvertLeadCommand : BaseCommand
    {
        private CommonEnums.ApplyOperationMode MApplyOperationMode { get; set; }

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

        private async Task HandlePointer(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown && CanExecute())
            {
                MousePoint = mousePoint;
                await ConvertAtPointer().ConfigureAwait(true);
                LeadHelper.ShowLeadDistortionWarning();
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "CLICK_ON_LEAD_IN_LEAD_OUT_TO_CONVERT"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_APPLICATION_ON_THE_WINDOW"));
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

        private void Method2(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint)
        {
            if (selectedLeadPoint.LeadObject is not { } geometry)
            {
                return;
            }

            bool flag;
            CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!selectedLeadPoint.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (selectedLeadPoint.OriginalLeadPoint is BevelCloseShapeLeadPoint)
            {
                if (selectedLeadPoint.LeadPoint is not BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint
                    || selectedLeadPoint.ChildLeadPoint is not BevelLeadPoint bevelLeadPoint)
                {
                    return;
                }
                _ = LeadConversionHelper.ConvertBevelLead(bevelCloseShapeLeadPoint, bevelLeadPoint, geometry, !selectedLeadPoint.IsLeadOutSelected);
                flag = LeadStrategyHelper.TryApplyLeadBevels(bevelLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(bevelLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else if (selectedLeadPoint.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
            {
                bool useManualLeadInLeadOutSettings = camCanvas.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                if (selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool
                    || selectedLeadPoint.ChildLeadPoint is not LastCutEdgeLeadPoint lastCutEdgeLeadPoint)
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
                    IDrawObject idrawObject_ = selectedLeadPoint.IsLeadOutSelected ? lastCutEdgeLeadPoint.DrawObjects.Last() : lastCutEdgeLeadPoint.DrawObjects.First();
                    flag2 = LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_);
                }
                if (isOuterShape && !flag2 && useManualLeadInLeadOutSettings && type == BevelCuttingType.Side)
                {
                    Method3(camCanvas, selectedLeadPoint);
                    return;
                }
                if (selectedLeadPoint.LeadPoint is not LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                {
                    return;
                }
                _ = LeadConversionHelper.ConvertLastCutLead(lastCutCloseShapeLeadPoint, lastCutEdgeLeadPoint, geometry, !selectedLeadPoint.IsLeadOutSelected);
                flag = LeadStrategyHelper.TryApplyLeadBevels(lastCutEdgeLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(lastCutEdgeLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else if (selectedLeadPoint.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
            {
                bool useManualLeadInLeadOutSettings2 = camCanvas.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                if (selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject is not CloseShapeTool closeShape
                    || selectedLeadPoint.ChildLeadPoint is not MicroJointLeadPoint microJointLeadPoint)
                {
                    return;
                }
                bool flag3 = false;
                if (closeShape.IsOuterShape)
                {
                    flag3 = LeadPoint.HasSideAndBevelTransition(closeShape);
                }
                if (flag3)
                {
                    IDrawObject idrawObject_2 = selectedLeadPoint.IsLeadOutSelected ? microJointLeadPoint.DrawObjects.Last() : microJointLeadPoint.DrawObjects.First();
                    flag3 = LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_2);
                }
                if (!flag3 && useManualLeadInLeadOutSettings2)
                {
                    Method3(camCanvas, selectedLeadPoint);
                    return;
                }
                if (selectedLeadPoint.LeadPoint is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                {
                    return;
                }
                _ = LeadConversionHelper.ConvertMicroJointLead(microJointCloseShapeLeadPoint, microJointLeadPoint, geometry, !selectedLeadPoint.IsLeadOutSelected);
                flag = LeadStrategyHelper.TryApplyLeadBevels(microJointLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(microJointLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else if (selectedLeadPoint.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                if (selectedLeadPoint.LeadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeCloseShapeLeadPoint
                    || selectedLeadPoint.ChildLeadPoint is not CutEdgeNotCutEdgeLeadPoint cutEdgeLeadPoint)
                {
                    return;
                }
                bool useManualLeadInLeadOutSettings3 = camCanvas.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                _ = selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject;
                if (useManualLeadInLeadOutSettings3)
                {
                    Method3(camCanvas, selectedLeadPoint);
                    return;
                }
                _ = LeadConversionHelper.ConvertCutEdgeNotCutEdgeLead(cutEdgeCloseShapeLeadPoint, cutEdgeLeadPoint, geometry, !selectedLeadPoint.IsLeadOutSelected);
                flag = LeadStrategyHelper.TryApplyLeadBevels(cutEdgeLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(cutEdgeLeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            else
            {
                bool useManualLeadInLeadOutSettings4 = camCanvas.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                CloseShapeTool closeShapeTool_ = selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
                bool flag4 = false;
                if (selectedLeadPoint.OriginalLeadPoint is OuterCloseShapeLeadPoint)
                {
                    flag4 = LeadPoint.HasSideAndBevelTransition(closeShapeTool_);
                }
                if (flag4)
                {
                    IDrawObject idrawObject_3 = selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.LeadPoint.DrawObjects.Last() : selectedLeadPoint.LeadPoint.DrawObjects.First();
                    flag4 = LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_3);
                }
                if (!flag4 && useManualLeadInLeadOutSettings4)
                {
                    Method3(camCanvas, selectedLeadPoint);
                    return;
                }
                _ = LeadConversionHelper.ConvertLead(selectedLeadPoint.LeadPoint, geometry, !selectedLeadPoint.IsLeadOutSelected);
                flag = LeadStrategyHelper.TryApplyLeadBevels(selectedLeadPoint.LeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(selectedLeadPoint.LeadPoint, checkLeadPointValidation_))
                {
                    flag = false;
                }
            }
            if (!flag)
            {
                return;
            }
            bool flag5;
            if (!(flag5 = Method6(selectedLeadPoint)))
            {
                _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                if (LeadPartCheckState.bool_3)
                {
                    flag5 = true;
                }
            }
            if (!flag5)
            {
                if (selectedLeadPoint.OriginalLeadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    return;
                }
                LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
            }
            LeadHelper.ReplaceSelectedLeadPoint(camCanvas, camCanvas.ToolPath, selectedLeadPoint);
        }

        private void Method3(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint)
        {
            if (selectedLeadPoint.LeadObject is not { } geometry)
            {
                return;
            }

            _ = camCanvas.ConfigurationSettings.DefaultLeadSettings;
            CloseShapeTool closeShapeTool = selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
            LeadPoint leadPoint = selectedLeadPoint.LeadPoint;
            if (leadPoint is MicroJointCloseShapeLeadPoint or LastCutCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                leadPoint = selectedLeadPoint.RequireChildLeadPoint();
            }
            bool flag = leadPoint.IsModified;
            CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!selectedLeadPoint.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (!LeadConversionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, camCanvas.ConfigurationSettings.DefaultLeadSettings, !selectedLeadPoint.IsLeadOutSelected, closeShapeTool.IsOuterShape, flag))
            {
                return;
            }
            bool flag2;
            if (!(flag2 = Method6(selectedLeadPoint)))
            {
                _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                if (LeadPartCheckState.bool_3)
                {
                    flag2 = true;
                }
            }
            if (!flag2 && leadPoint is CutEdgeNotCutEdgeLeadPoint)
            {
                LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                flag2 = true;
            }
            if (flag2)
            {
                if (LeadHelper.AreLeadPointsInsideSheet(leadPoint, checkLeadPointValidation_))
                {
                    LeadHelper.ReplaceSelectedLeadPoint(camCanvas, camCanvas.ToolPath, selectedLeadPoint);
                }
                return;
            }
            if (flag)
            {
                flag = false;
                if (!LeadConversionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, camCanvas.ConfigurationSettings.DefaultLeadSettings, !selectedLeadPoint.IsLeadOutSelected, closeShapeTool.IsOuterShape, bool2: false))
                {
                    return;
                }
                if (!(flag2 = Method6(selectedLeadPoint)))
                {
                    _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                    if (LeadPartCheckState.bool_3)
                    {
                        flag2 = true;
                    }
                }
                if (!flag2 && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                    flag2 = true;
                }
                if (flag2)
                {
                    if (LeadHelper.AreLeadPointsInsideSheet(leadPoint, checkLeadPointValidation_))
                    {
                        LeadHelper.ReplaceSelectedLeadPoint(camCanvas, camCanvas.ToolPath, selectedLeadPoint);
                    }
                    return;
                }
            }
            LeadSettings defaultLeadSettings = camCanvas.ConfigurationSettings.AlternativeLeadSettings;
            if (!LeadConversionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, defaultLeadSettings, !selectedLeadPoint.IsLeadOutSelected, closeShapeTool.IsOuterShape, flag))
            {
                return;
            }
            if (!(flag2 = Method6(selectedLeadPoint)))
            {
                _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                if (LeadPartCheckState.bool_3)
                {
                    flag2 = true;
                }
            }
            if (!flag2 && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                flag2 = true;
            }
            if (flag2 && LeadHelper.AreLeadPointsInsideSheet(leadPoint, checkLeadPointValidation_))
            {
                LeadHelper.ReplaceSelectedLeadPoint(camCanvas, camCanvas.ToolPath, selectedLeadPoint);
            }
        }

        private void Method4(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint_0, bool bool_3)
        {
            Method2(camCanvas, selectedLeadPoint_0);
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint_0.OriginalLeadPoint.RequireCamShape();
            CloseShapeTool closeShapeTool = selectedLeadPoint_0.OriginalLeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException();
            List<CloseShapeTool>? list_ = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, selectedLeadPoint_0.Type);
            Method5(camCanvas, toolPath, list_, selectedLeadPoint_0);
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
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_0, item, toolPath, camCanvas);
                    if (selectedLeadPoint != null)
                    {
                        Method2(camCanvas, selectedLeadPoint);
                        List<CloseShapeTool>? closeShapes = ShapeHelper.ApplyRotationToInnerContours(item.RequireCamShape(), list_, selectedLeadPoint_0.Type);
                        Method5(camCanvas, toolPath, closeShapes, selectedLeadPoint_0);
                        ShapeHelper.ResetRotationAngles(closeShapes);
                    }
                }
            }
            ShapeHelper.ResetRotationAngles(list_);
        }

        private void Method5(CamCanvas camCanvas, ToolPath toolPath, List<CloseShapeTool>? closeShapes, SelectedLeadPoint selectedLeadPoint_0)
        {
            if (closeShapes == null || closeShapes.Count == 0)
            {
                return;
            }
            foreach (CloseShapeTool item in closeShapes)
            {
                LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(item.Id, selectedLeadPoint_0.Type);
                if (leadPoint != null && LeadHelper.GetLeadPointType(selectedLeadPoint_0.OriginalLeadPoint) == LeadHelper.GetLeadPointType(leadPoint))
                {
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_0, leadPoint, toolPath, camCanvas);
                    if (selectedLeadPoint != null)
                    {
                        Method2(camCanvas, selectedLeadPoint);
                    }
                }
            }
        }

        private bool Method6(SelectedLeadPoint selectedLeadPoint)
        {
            if (selectedLeadPoint.OriginalLeadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                bool flag;
                if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)))
                {
                    flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, selectedLeadPoint.Type);
                }
                if (!flag)
                {
                    bool bool_ = !bevelCloseShapeLeadPoint.RequireOriginalSideCloseShape().IsOuterShape;
                    LeadPoint childLeadPoint = selectedLeadPoint.RequireChildLeadPoint();
                    CloseShapeTool? closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(childLeadPoint.DrawObjects);
                    if (closeShapeTool_ is null)
                    {
                        return false;
                    }
                    LeadPoint leadPoint_ = childLeadPoint;
                    if (Method7(closeShapeTool_, ref leadPoint_, bool_, selectedLeadPoint.IsLeadOutSelected))
                    {
                        List<CAMShapeTool> ienumerable_ = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                           where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                           select camshapeTool_0];
                        return !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_, ienumerable_);
                    }
                    return false;
                }
                return true;
            }
            if (selectedLeadPoint.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
            {
                return true;
            }
            if (selectedLeadPoint.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
            {
                LeadPoint leadPoint_2 = selectedLeadPoint.RequireChildLeadPoint();
                bool flag2 = !(selectedLeadPoint.LeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException()).IsOuterShape;
                CloseShapeTool? closeShapeTool = MicroJointHelper.Smethod5(selectedLeadPoint.LeadPoint as MicroJointCloseShapeLeadPoint, bool_0: true);
                if (closeShapeTool == null)
                {
                    return false;
                }
                closeShapeTool.IsOuterShape = !flag2;
                if (Method7(closeShapeTool, ref leadPoint_2, flag2, selectedLeadPoint.IsLeadOutSelected))
                {
                    List<CAMShapeTool> ienumerable_2 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                        select camshapeTool_0];
                    return !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_2, ienumerable_2);
                }
                return false;
            }
            if (selectedLeadPoint.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                LeadPoint leadPoint_3 = selectedLeadPoint.RequireChildLeadPoint();
                bool flag3 = !(selectedLeadPoint.LeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException()).IsOuterShape;
                CloseShapeTool? closeShape = CutEdgeNotCutEdgeHelper.ToCloseShape(selectedLeadPoint.LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint);
                if (closeShape == null)
                {
                    return false;
                }
                closeShape.IsOuterShape = !flag3;
                if (Method7(closeShape, ref leadPoint_3, flag3, selectedLeadPoint.IsLeadOutSelected))
                {
                    List<CAMShapeTool> ienumerable_3 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                        select camshapeTool_0];
                    return !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_3, ienumerable_3);
                }
                return false;
            }
            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint.LeadPoint.DrawObjects);
            if (closeShapeFromShapes is null)
            {
                return false;
            }
            bool bool_2 = selectedLeadPoint.LeadPoint is not OuterCloseShapeLeadPoint;
            LeadPoint leadPoint_4 = selectedLeadPoint.LeadPoint;
            if (Method7(closeShapeFromShapes, ref leadPoint_4, bool_2, selectedLeadPoint.IsLeadOutSelected))
            {
                List<CAMShapeTool> ienumerable_4 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                    where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                    select camshapeTool_0];
                return !LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint.LeadPoint, ienumerable_4);
            }
            return false;
        }

        private static bool Method7(CloseShapeTool closeShape, ref LeadPoint leadPoint, bool bool_3, bool bool_4)
        {
            _ = Configuration.GetConfiguration().DefaultLeadSettings;
            bool flag = leadPoint.LeadOutLength > 0.0;
            bool flag2 = leadPoint.LeadInLength > 0.0;
            bool flag3 = leadPoint.LeadOutLength > 0.0;
            bool flag4 = leadPoint.LeadInLength > 0.0;
            bool flag5;
            if (bool_3)
            {
                if (flag2)
                {
                    if (!(flag5 = closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag && !(flag5 = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead)))
                {
                    return false;
                }
            }
            else
            {
                if (flag4)
                {
                    if (!(flag5 = closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag5 = true;
                }
                if (flag5 && flag3 && !(flag5 = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead)))
                {
                    return false;
                }
            }
            return flag5 && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint, (CloseShapeTool)closeShape.Clone(), !bool_4, bool_4);
        }
    }
}
