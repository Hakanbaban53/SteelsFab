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
                    ConvertOne(wPFCamCanvas, leadPoint);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    ConvertOnIdenticalParts(wPFCamCanvas, leadPoint, samePositionOnly: true);
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    ConvertOnIdenticalParts(wPFCamCanvas, leadPoint, samePositionOnly: false);
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }

        private void ConvertOne(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint)
        {
            if (selectedLeadPoint.LeadObject is not { } geometry)
            {
                return;
            }

            bool converted;
            CommonEnums.CheckLeadPointValidation validation = (!selectedLeadPoint.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (selectedLeadPoint.OriginalLeadPoint is BevelCloseShapeLeadPoint)
            {
                if (selectedLeadPoint.LeadPoint is not BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint
                    || selectedLeadPoint.ChildLeadPoint is not BevelLeadPoint bevelLeadPoint)
                {
                    return;
                }
                _ = LeadConversionHelper.ConvertBevelLead(bevelCloseShapeLeadPoint, bevelLeadPoint, geometry, !selectedLeadPoint.IsLeadOutSelected);
                converted = LeadStrategyHelper.TryApplyLeadBevels(bevelLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(bevelLeadPoint, validation))
                {
                    converted = false;
                }
            }
            else if (selectedLeadPoint.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
            {
                bool useManual = camCanvas.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                if (selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool
                    || selectedLeadPoint.ChildLeadPoint is not LastCutEdgeLeadPoint lastCutEdgeLeadPoint)
                {
                    return;
                }
                BevelCuttingType type = lastCutEdgeLeadPoint.Type;
                bool isOuterShape = closeShapeTool.IsOuterShape;
                bool hasTransition = isOuterShape
                    && HasTransitionAtLeadEnd(closeShapeTool, lastCutEdgeLeadPoint, selectedLeadPoint.IsLeadOutSelected);
                if (isOuterShape && !hasTransition && useManual && type == BevelCuttingType.Side)
                {
                    ConvertWithManualSettings(camCanvas, selectedLeadPoint);
                    return;
                }
                if (selectedLeadPoint.LeadPoint is not LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                {
                    return;
                }
                _ = LeadConversionHelper.ConvertLastCutLead(lastCutCloseShapeLeadPoint, lastCutEdgeLeadPoint, geometry, !selectedLeadPoint.IsLeadOutSelected);
                converted = LeadStrategyHelper.TryApplyLeadBevels(lastCutEdgeLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(lastCutEdgeLeadPoint, validation))
                {
                    converted = false;
                }
            }
            else if (selectedLeadPoint.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
            {
                bool useManual = camCanvas.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                if (selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject is not CloseShapeTool closeShape
                    || selectedLeadPoint.ChildLeadPoint is not MicroJointLeadPoint microJointLeadPoint)
                {
                    return;
                }
                bool hasTransition = closeShape.IsOuterShape
                    && HasTransitionAtLeadEnd(closeShape, microJointLeadPoint, selectedLeadPoint.IsLeadOutSelected);
                if (!hasTransition && useManual)
                {
                    ConvertWithManualSettings(camCanvas, selectedLeadPoint);
                    return;
                }
                if (selectedLeadPoint.LeadPoint is not MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                {
                    return;
                }
                _ = LeadConversionHelper.ConvertMicroJointLead(microJointCloseShapeLeadPoint, microJointLeadPoint, geometry, !selectedLeadPoint.IsLeadOutSelected);
                converted = LeadStrategyHelper.TryApplyLeadBevels(microJointLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(microJointLeadPoint, validation))
                {
                    converted = false;
                }
            }
            else if (selectedLeadPoint.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                if (selectedLeadPoint.LeadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeCloseShapeLeadPoint
                    || selectedLeadPoint.ChildLeadPoint is not CutEdgeNotCutEdgeLeadPoint cutEdgeLeadPoint)
                {
                    return;
                }
                bool useManual = camCanvas.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                _ = selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject;
                if (useManual)
                {
                    ConvertWithManualSettings(camCanvas, selectedLeadPoint);
                    return;
                }
                _ = LeadConversionHelper.ConvertCutEdgeNotCutEdgeLead(cutEdgeCloseShapeLeadPoint, cutEdgeLeadPoint, geometry, !selectedLeadPoint.IsLeadOutSelected);
                converted = LeadStrategyHelper.TryApplyLeadBevels(cutEdgeLeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(cutEdgeLeadPoint, validation))
                {
                    converted = false;
                }
            }
            else
            {
                bool useManual = camCanvas.ConfigurationSettings.UseManualLeadInLeadOutSettings;
                CloseShapeTool outline = selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
                bool hasTransition = selectedLeadPoint.OriginalLeadPoint is OuterCloseShapeLeadPoint
                    && HasTransitionAtLeadEnd(outline, selectedLeadPoint.LeadPoint, selectedLeadPoint.IsLeadOutSelected);
                if (!hasTransition && useManual)
                {
                    ConvertWithManualSettings(camCanvas, selectedLeadPoint);
                    return;
                }
                _ = LeadConversionHelper.ConvertLead(selectedLeadPoint.LeadPoint, geometry, !selectedLeadPoint.IsLeadOutSelected);
                converted = LeadStrategyHelper.TryApplyLeadBevels(selectedLeadPoint.LeadPoint);
                if (!LeadHelper.AreLeadPointsInsideSheet(selectedLeadPoint.LeadPoint, validation))
                {
                    converted = false;
                }
            }
            if (!converted)
            {
                return;
            }
            bool clear = IsAcceptedAmongNestedParts(selectedLeadPoint);
            if (!clear)
            {
                if (selectedLeadPoint.OriginalLeadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    return;
                }
                LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
            }
            LeadHelper.ReplaceSelectedLeadPoint(camCanvas, camCanvas.ToolPath, selectedLeadPoint);
        }

        private void ConvertWithManualSettings(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint)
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
            bool keepModified = leadPoint.IsModified;
            CommonEnums.CheckLeadPointValidation validation = (!selectedLeadPoint.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (!LeadConversionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, camCanvas.ConfigurationSettings.DefaultLeadSettings, !selectedLeadPoint.IsLeadOutSelected, closeShapeTool.IsOuterShape, keepModified))
            {
                return;
            }
            bool clear = IsAcceptedAmongNestedParts(selectedLeadPoint);
            if (!clear && leadPoint is CutEdgeNotCutEdgeLeadPoint)
            {
                LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                clear = true;
            }
            if (clear)
            {
                if (LeadHelper.AreLeadPointsInsideSheet(leadPoint, validation))
                {
                    LeadHelper.ReplaceSelectedLeadPoint(camCanvas, camCanvas.ToolPath, selectedLeadPoint);
                }
                return;
            }
            if (keepModified)
            {
                keepModified = false;
                if (!LeadConversionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, camCanvas.ConfigurationSettings.DefaultLeadSettings, !selectedLeadPoint.IsLeadOutSelected, closeShapeTool.IsOuterShape, keepModified: false))
                {
                    return;
                }
                clear = IsAcceptedAmongNestedParts(selectedLeadPoint);
                if (!clear && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                    clear = true;
                }
                if (clear)
                {
                    if (LeadHelper.AreLeadPointsInsideSheet(leadPoint, validation))
                    {
                        LeadHelper.ReplaceSelectedLeadPoint(camCanvas, camCanvas.ToolPath, selectedLeadPoint);
                    }
                    return;
                }
            }
            LeadSettings defaultLeadSettings = camCanvas.ConfigurationSettings.AlternativeLeadSettings;
            if (!LeadConversionHelper.ConvertCloseShapeLeadUsingManualSettings(leadPoint, geometry, defaultLeadSettings, !selectedLeadPoint.IsLeadOutSelected, closeShapeTool.IsOuterShape, keepModified))
            {
                return;
            }
            clear = IsAcceptedAmongNestedParts(selectedLeadPoint);
            if (!clear && leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                clear = true;
            }
            if (clear && LeadHelper.AreLeadPointsInsideSheet(leadPoint, validation))
            {
                LeadHelper.ReplaceSelectedLeadPoint(camCanvas, camCanvas.ToolPath, selectedLeadPoint);
            }
        }

        private void ConvertOnIdenticalParts(CamCanvas camCanvas, SelectedLeadPoint leadPoint, bool samePositionOnly)
        {
            ConvertOne(camCanvas, leadPoint);
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = leadPoint.OriginalLeadPoint.RequireCamShape();
            CloseShapeTool closeShapeTool = leadPoint.OriginalLeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException();
            List<CloseShapeTool>? contours = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, leadPoint.Type);
            ConvertInnerContours(camCanvas, toolPath, contours, leadPoint);
            foreach (LeadPoint item in toolPath.ToList())
            {
                if (item is OriginLeadPoint || item is RemnantLeadPoint || leadPoint.Type != item.Type || LeadHelper.GetLeadPointType(leadPoint.OriginalLeadPoint) != LeadHelper.GetLeadPointType(item) || (item.RequireCamShape().UniqueID != camShape.UniqueID && item.RequireCamShape().Id != camShape.Id && Convert.ToString(item.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture)) || camShape == item.CamShape)
                {
                    continue;
                }
                if (samePositionOnly)
                {
                    double itemAngle = item.RequireCamShape().RotationAngle % 360.0;
                    double angle = camShape.RotationAngle % 360.0;
                    if (!itemAngle.EqualsInPrecision(angle, 1.0))
                    {
                        continue;
                    }
                }
                if (item.RequireOriginalDrawObject().FamilyId == closeShapeTool.FamilyId)
                {
                    item.RequireCamShape().UpdateMeasurementsAndLocation();
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(leadPoint, item, toolPath, camCanvas);
                    if (selectedLeadPoint != null)
                    {
                        ConvertOne(camCanvas, selectedLeadPoint);
                        List<CloseShapeTool>? closeShapes = ShapeHelper.ApplyRotationToInnerContours(item.RequireCamShape(), contours, leadPoint.Type);
                        ConvertInnerContours(camCanvas, toolPath, closeShapes, leadPoint);
                        ShapeHelper.ResetRotationAngles(closeShapes);
                    }
                }
            }
            ShapeHelper.ResetRotationAngles(contours);
        }

        private void ConvertInnerContours(CamCanvas camCanvas, ToolPath toolPath, List<CloseShapeTool>? closeShapes, SelectedLeadPoint source)
        {
            if (closeShapes == null || closeShapes.Count == 0)
            {
                return;
            }
            foreach (CloseShapeTool item in closeShapes)
            {
                LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(item.Id, source.Type);
                if (leadPoint != null && LeadHelper.GetLeadPointType(source.OriginalLeadPoint) == LeadHelper.GetLeadPointType(leadPoint))
                {
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(source, leadPoint, toolPath, camCanvas);
                    if (selectedLeadPoint != null)
                    {
                        ConvertOne(camCanvas, selectedLeadPoint);
                    }
                }
            }
        }

        private bool IsClearOfOtherParts(SelectedLeadPoint selectedLeadPoint)
        {
            if (selectedLeadPoint.OriginalLeadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                if (BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)
                    || BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, selectedLeadPoint.Type))
                {
                    return true;
                }
                _ = bevelCloseShapeLeadPoint.RequireOriginalSideCloseShape();
                LeadPoint childLeadPoint = selectedLeadPoint.RequireChildLeadPoint();
                CloseShapeTool? leadShape = CloseShapeTool.CreateCloseShapeFromShapes(childLeadPoint.DrawObjects);
                return leadShape is not null && FitsShape(leadShape, childLeadPoint, selectedLeadPoint.IsLeadOutSelected)
                    && !IntersectsOtherParts(childLeadPoint, selectedLeadPoint);
            }
            if (selectedLeadPoint.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
            {
                return true;
            }
            if (selectedLeadPoint.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
            {
                LeadPoint leadPoint = selectedLeadPoint.RequireChildLeadPoint();
                bool isOuter = (selectedLeadPoint.LeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException()).IsOuterShape;
                CloseShapeTool? closeShapeTool = MicroJointHelper.CreateCloseShapeFromLeadPoints(selectedLeadPoint.LeadPoint as MicroJointCloseShapeLeadPoint, keepMicroJoints: true);
                if (closeShapeTool == null)
                {
                    return false;
                }
                closeShapeTool.IsOuterShape = isOuter;
                return FitsShape(closeShapeTool, leadPoint, selectedLeadPoint.IsLeadOutSelected) && !IntersectsOtherParts(leadPoint, selectedLeadPoint);
            }
            if (selectedLeadPoint.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                LeadPoint otherLeadPoint = selectedLeadPoint.RequireChildLeadPoint();
                bool isOuter = (selectedLeadPoint.LeadPoint.RequireOriginalDrawObject() as CloseShapeTool ?? throw new LeadPointFailedException()).IsOuterShape;
                CloseShapeTool? closeShape = CutEdgeNotCutEdgeHelper.ToCloseShape(selectedLeadPoint.LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint);
                if (closeShape == null)
                {
                    return false;
                }
                closeShape.IsOuterShape = isOuter;
                return FitsShape(closeShape, otherLeadPoint, selectedLeadPoint.IsLeadOutSelected) && !IntersectsOtherParts(otherLeadPoint, selectedLeadPoint);
            }
            CloseShapeTool? wholeShape = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint.LeadPoint.DrawObjects);
            return wholeShape is not null && FitsShape(wholeShape, selectedLeadPoint.LeadPoint, selectedLeadPoint.IsLeadOutSelected) && !IntersectsOtherParts(selectedLeadPoint.LeadPoint, selectedLeadPoint);
        }

        private static bool FitsShape(CloseShapeTool closeShape, LeadPoint leadPoint, bool isLeadOutSelected)
        {
            _ = Configuration.GetConfiguration().DefaultLeadSettings;
            return !(leadPoint.LeadInLength > 0.0 && !closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead))
                && !(leadPoint.LeadOutLength > 0.0 && !closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead))
                && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint, (CloseShapeTool)closeShape.Clone(), !isLeadOutSelected, isLeadOutSelected);
        }

        private static bool HasTransitionAtLeadEnd(CloseShapeTool closeShape, LeadPoint leadPoint, bool isLeadOutSelected)
        {
            return LeadPoint.HasSideAndBevelTransition(closeShape)
                && LeadPoint.IsSideAndBevelTransitionApplicable(isLeadOutSelected ? leadPoint.DrawObjects.Last() : leadPoint.DrawObjects.First());
        }

        private bool IsAcceptedAmongNestedParts(SelectedLeadPoint selectedLeadPoint)
        {
            if (IsClearOfOtherParts(selectedLeadPoint))
            {
                return true;
            }
            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
            return LeadPartCheckState.AllowPiercingOverlap;
        }

        private bool IntersectsOtherParts(LeadPoint checkedLead, SelectedLeadPoint selectedLeadPoint)
        {
            List<CAMShapeTool> otherShapes = [.. CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                .Where(other => other.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID)];
            return LeadValidationHelper.CheckLeadPointCamShapeIntersection(checkedLead, otherShapes);
        }
    }
}
