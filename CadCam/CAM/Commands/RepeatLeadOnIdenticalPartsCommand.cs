using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class RepeatLeadOnIdenticalPartsCommand : BaseCommand
    {
        // Not used any more, but its name is in drawings written by earlier versions and has to keep binding.
        private enum Enum18
        {

        }

        private bool ApplyOnSamePositionParts { get; set; }

        private bool OperationCompleted { get; set; }

        private List<SelectedLeadPoint> SelectedLeads { get; set; } = [];

        public RepeatLeadOnIdenticalPartsCommand()
        {
            ApplyOnSamePositionParts = true;
            // Waits for the first click to select a lead.
            OperationCompleted = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public RepeatLeadOnIdenticalPartsCommand(bool samePositionOnly)
        {
            OperationCompleted = true;
            ApplyOnSamePositionParts = samePositionOnly;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute() || CurrentCanvas is not CamCanvas canvas)
            {
                return;
            }
            ShowCommandStatus();
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    if (OperationCompleted)
                    {
                        SelectLead(canvas, mousePoint);
                    }
                    else
                    {
                        ApplyLeadChanges(canvas);
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    if (!OperationCompleted)
                    {
                        PreviewLeads(canvas, mousePoint);
                    }
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseUp:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
            CurrentCanvas.DoInvalidate();
        }

        public override void ShowCommandStatus()
        {
            string message = CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1
                ? string.Format(CultureInfo.CurrentCulture, "{0} {1}", CurrentCanvas.GetStatusBarMessage("SELECT_A_NEW_LEAD_IN_LEAD_OUT_POSITION_ON_THE_CONTOUR"), CurrentCanvas.GetStatusBarMessage("NEW_POSITION_WILL_BE_APPLIED_ON_ALL_IDENTICAL_PARTS"))
                : string.Empty;
            CurrentCanvas.SetStatusBarMessage(string.Empty, message);
        }

        private void SelectLead(CamCanvas camCanvas, UnitPoint point)
        {
            SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(camCanvas, point);
            if (leadPoint != null)
            {
                if (CollectIdenticalLeads(camCanvas, leadPoint))
                {
                    OperationCompleted = false;
                }
            }
            else
            {
                ShapeFinder.ShapeHit? hit = ShapeFinder.FindBorderHit(camCanvas, point);
                if (hit != null && hit.BevelType == BevelCuttingType.Side)
                {
                    SetLeadOnIdenticalParts(camCanvas, hit, point);
                }
            }
        }

        private void ApplyLeadChanges(CamCanvas canvas)
        {
            if (!OperationCompleted)
            {
                OperationCompleted = true;
                CommitLeads(canvas);
                SelectedLeads.Clear();
            }
        }

        private bool CollectIdenticalLeads(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint)
        {
            SelectedLeads = [selectedLeadPoint];
            CAMShapeTool? camShape = selectedLeadPoint.OriginalLeadPoint.CamShape;
            if (camShape == null || selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject is not { } originalContour)
            {
                return false;
            }
            foreach (LeadPoint candidate in camCanvas.ToolPath)
            {
                if (candidate is OriginLeadPoint or RemnantLeadPoint || ReferenceEquals(selectedLeadPoint.OriginalLeadPoint, candidate)
                    || selectedLeadPoint.Type != candidate.Type || candidate.CamShape is not { } candidatePart
                    || (candidatePart.UniqueID != camShape.UniqueID && candidatePart.Id != camShape.Id
                        && Convert.ToString(candidatePart.Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture)))
                {
                    continue;
                }
                if (ApplyOnSamePositionParts)
                {
                    double candidateRotation = candidate.RequireCamShape().RotationAngle % 360.0;
                    double partRotation = camShape.RotationAngle % 360.0;
                    if (!candidateRotation.EqualsInPrecision(partRotation, 1.0))
                    {
                        continue;
                    }
                }
                if (candidate.OriginalDrawObject is { } candidateContour && originalContour.FamilyId == candidateContour.FamilyId)
                {
                    int? childIndex = selectedLeadPoint.Type == BevelCuttingType.Side ? null : selectedLeadPoint.ChildLeadPointIndex;
                    if ((childIndex == null || candidate is BevelCloseShapeLeadPoint)
                        && LeadSelectionHelper.CreateSelection(camCanvas.ToolPath, candidate, selectedLeadPoint.IsLeadOutSelected, childIndex)
                            is { LeadObject: not null } selection)
                    {
                        SelectedLeads.Add(selection);
                    }
                }
            }
            return true;
        }

        private void PreviewLeads(CamCanvas camCanvas, UnitPoint mousePoint)
        {
            if (SelectedLeads == null || SelectedLeads.Count == 0)
            {
                return;
            }
            CAMShapeTool? draggedPart = SelectedLeads.First().OriginalLeadPoint.CamShape;
            if (draggedPart == null)
            {
                return;
            }
            draggedPart.UpdateMeasurementsAndLocation();
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            UnitPoint draggedCenter = draggedPart.CenterOfGravityPoint;
            (UnitPoint firstPoint, UnitPoint secondPoint, UnitPoint thirdPoint, UnitPoint fourthPoint) =
                LeadSelectionHelper.GetPointPerRotation(configurationSettings, draggedCenter, mousePoint, draggedPart.RotationAngle, draggedPart.Rotation, out double baseRotation);
            UnitPoint target = mousePoint;
            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                for (int i = 0; i < SelectedLeads.Count; i++)
                {
                    SelectedLeadPoint selectedLeadPoint = SelectedLeads[i];
                    if (i > 0)
                    {
                        CAMShapeTool? camShape = selectedLeadPoint.OriginalLeadPoint.CamShape;
                        (camShape ?? throw new UnreachableException("camShape has no value.")).UpdateMeasurementsAndLocation();
                        UnitPoint centerOfGravityPoint = camShape.CenterOfGravityPoint;
                        UnitPoint moved = UnitPoint.Empty;
                        if (draggedPart == camShape)
                        {
                            moved = mousePoint;
                        }
                        else if (camShape.RotationAngle != 0.0)
                        {
                            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, camShape.RotationAngle - baseRotation);
                            moved = centerOfGravityPoint + (rotatedPoint - draggedCenter);
                        }
                        else
                        {
                            switch (camShape.Rotation)
                            {
                                case 0:
                                case 1:
                                    moved = centerOfGravityPoint + (firstPoint - draggedCenter);
                                    break;
                                case 2:
                                    moved = centerOfGravityPoint + (secondPoint - draggedCenter);
                                    break;
                                case 3:
                                    moved = centerOfGravityPoint + (thirdPoint - draggedCenter);
                                    break;
                                case 4:
                                    moved = centerOfGravityPoint + (fourthPoint - draggedCenter);
                                    break;
                                default:
                                    break;
                            }
                        }
                        target = moved;
                    }
                    if (MoveLeadTo(target, selectedLeadPoint))
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                    }
                }
            });
        }

        private bool MoveLeadTo(UnitPoint point, SelectedLeadPoint selectedLeadPoint)
        {
            if (selectedLeadPoint.LeadObject is not { } leadObject || leadObject.ShapeParam.Points.Length == 0)
            {
                return false;
            }

            if (selectedLeadPoint.IsLeadOutSelected)
            {
                leadObject.PointToEdit = leadObject.ShapeParam.Points.Length - 1;
                if (leadObject is ArcTool)
                {
                    leadObject.PointToEdit = 3;
                }
            }
            else if (leadObject is ArcTool)
            {
                leadObject.PointToEdit = 2;
            }
            leadObject.OnMouseMove(CurrentCanvas, point);
            if (leadObject is ArcTool { ArcParam: var arcParam })
            {
                UnitPoint fixedEnd = selectedLeadPoint.IsLeadOutSelected ? arcParam.StartPoint : arcParam.EndPoint;
                double radius = PointHelper.Distance(arcParam.CenterPoint, point);
                double angle = selectedLeadPoint.IsLeadOutSelected ? arcParam.StartAngle : arcParam.EndAngle;
                double radians = ConversionHelper.DegressToRadians(angle);
                UnitPoint pointOnCircle = CircleHelper.PointOnCircle(arcParam.CenterPoint, radius, radians);
                double dx = fixedEnd.XWhole - pointOnCircle.XWhole;
                double dy = fixedEnd.YWhole - pointOnCircle.YWhole;
                UnitPoint center = new(arcParam.CenterPoint.XWhole + dx, arcParam.CenterPoint.YWhole + dy);
                ArcParameter arcParameter = new(center, radius, point, fixedEnd, arcParam.Direction);
                if (selectedLeadPoint.IsLeadOutSelected)
                {
                    arcParameter = new ArcParameter(center, radius, fixedEnd, point, arcParam.Direction);
                }
                ShapeHelper.AssignExistingBevelParameter(arcParam, arcParameter);
                leadObject.ShapeParam = arcParameter;
            }
            if (selectedLeadPoint.IsLeadOutSelected)
            {
                if (selectedLeadPoint.Type == BevelCuttingType.Side)
                {
                    selectedLeadPoint.LeadPoint.LeadOutObject = leadObject;
                }
                else
                {
                    (selectedLeadPoint.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value.")).LeadOutObject = leadObject;
                }
            }
            else if (selectedLeadPoint.Type == BevelCuttingType.Side)
            {
                selectedLeadPoint.LeadPoint.LeadInObject = leadObject;
                SetPiercingHole(selectedLeadPoint.LeadPoint, CurrentCanvas.ConfigurationSettings);
            }
            else
            {
                (selectedLeadPoint.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value.")).LeadInObject = leadObject;
                SetPiercingHole(selectedLeadPoint.ChildLeadPoint, CurrentCanvas.ConfigurationSettings);
            }
            return true;
        }

        private void CommitLeads(CamCanvas camCanvas)
        {
            if (SelectedLeads == null || SelectedLeads.Count == 0)
            {
                return;
            }
            UndoRedoBuffer undo = camCanvas.DataModel.UndoRedoBuffer;
            undo.StartNewCommandBunch();
            foreach (SelectedLeadPoint selectedLeadPoint in SelectedLeads)
            {
                bool apply = true;
                if (selectedLeadPoint.Type == BevelCuttingType.Side)
                {
                    CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint.LeadPoint.DrawObjects);
                    if (contour is null)
                    {
                        continue;
                    }
                    bool isInner = selectedLeadPoint.LeadPoint is not OuterCloseShapeLeadPoint;
                    apply = IsLeadAccepted(contour, selectedLeadPoint.IsLeadOutSelected, selectedLeadPoint.LeadPoint, isInner);
                    if (apply)
                    {
                        List<CAMShapeTool> otherParts = [.. from CAMShapeTool shape in CurrentCanvas.DataModel.DrawingObjects
                                                           where shape.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                           select shape];
                        apply = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint.LeadPoint, otherParts)
                            || LeadHelper.WarnLeadIntersectsWithNestedShapes();
                    }
                }
                // The preview is taken back without undo, so that undo returns to the lead as it was.
                undo.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                });
                if (apply)
                {
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                }
            }
            undo.CompleteCommandBunch();
        }

        private bool IsLeadAccepted(CloseShapeTool closeShape, bool isLeadOutSelected, LeadPoint leadPoint, bool isInner)
        {
            LeadSettings settings = CurrentCanvas.ConfigurationSettings.DefaultLeadSettings;
            bool hasLeadOut = isInner
                ? (settings.IsInnerLeadOutAsArcSelected ? settings.InnerLeadOutArcLength : settings.InnerLeadOutLength) > 0.0
                : (settings.IsOuterLeadOutAsArcSelected ? settings.OuterLeadOutArcLength : settings.OuterLeadOutLength) > 0.0;
            bool hasLeadIn = isInner
                ? (settings.IsInnerLeadInAsArcSelected ? settings.InnerLeadInArcLength : settings.InnerLeadInLength) > 0.0
                : (settings.IsOuterLeadInAsArcSelected ? settings.OuterLeadInArcLength : settings.OuterLeadInLength) > 0.0;
            return (!hasLeadIn || closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead))
                && (!hasLeadOut || closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead))
                && (isInner || LeadHelper.CheckLeadPointInsideCanvasForModifyLead(leadPoint,
                    isLeadOutSelected ? CommonEnums.CheckLeadPointValidation.LeadOutOnly : CommonEnums.CheckLeadPointValidation.LeadInOnly))
                && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint, (CloseShapeTool)closeShape.Clone());
        }

        private void SetLeadOnIdenticalParts(CamCanvas camCanvas, ShapeFinder.ShapeHit hit, UnitPoint point)
        {
            IDrawObject hitObject = hit.HitObject;
            CAMShapeTool camShape = hit.CamShape;
            LeadHelper.SetLeadValidationParameters();
            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            LeadHelper.SetManualCuttingOrderWithIdenticalParts(hitObject, camShape, point, camCanvas, ApplyOnSamePositionParts);
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private static void SetPiercingHole(LeadPoint leadPoint, Configuration configuration)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
            }
        }
    }
}
