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
        private enum Enum18
        {

        }

        private bool ApplyOnSamePositionParts { get; set; }

        private bool OperationCompleted { get; set; }

        private Enum18 MOperationMode { get; set; }

        private List<SelectedLeadPoint> SelectedLeads { get; set; } = [];

        public RepeatLeadOnIdenticalPartsCommand()
        {
            ApplyOnSamePositionParts = true;
        }

        public RepeatLeadOnIdenticalPartsCommand(bool samePositionOnly)
        {
            MOperationMode = 0;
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
                        Enum18 @enum = MOperationMode;
                        if (@enum == (Enum18)1)
                        {
                            PreviewLeads(canvas, mousePoint);
                        }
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
            string message = string.Empty;
            string title = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                message = string.Format(CultureInfo.CurrentCulture, "{0} {1}", CurrentCanvas.GetStatusBarMessage("SELECT_A_NEW_LEAD_IN_LEAD_OUT_POSITION_ON_THE_CONTOUR"), CurrentCanvas.GetStatusBarMessage("NEW_POSITION_WILL_BE_APPLIED_ON_ALL_IDENTICAL_PARTS"));
            }
            CurrentCanvas.SetStatusBarMessage(title, message);
        }

        private void SelectLead(CamCanvas camCanvas, UnitPoint point)
        {
            SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(camCanvas, point);
            if (leadPoint != null)
            {
                if (CollectIdenticalLeads(camCanvas, leadPoint))
                {
                    OperationCompleted = false;
                    MOperationMode = (Enum18)1;
                }
            }
            else
            {
                ShapeFinder.ShapeHit? hit = ShapeFinder.FindBorderHit(camCanvas, point);
                if (hit != null && hit.BevelCuttingType_0 == BevelCuttingType.Side)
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
                switch (MOperationMode)
                {
                    case (Enum18)1:
                        CommitLeads(canvas);
                        SelectedLeads.Clear();
                        break;
                    case (Enum18)2:
                        break;
                    default:
                        break;
                }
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
            UnitPoint firstPoint = UnitPoint.Empty;
            UnitPoint secondPoint = UnitPoint.Empty;
            UnitPoint thirdPoint = UnitPoint.Empty;
            UnitPoint fourthPoint = UnitPoint.Empty;
            double baseRotation = 0.0;
            if (draggedPart.RotationAngle != 0.0)
            {
                baseRotation = draggedPart.RotationAngle;
                firstPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, (double)configurationSettings.FirstRotation - baseRotation);
                secondPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, (double)configurationSettings.SecondRotation - baseRotation);
                thirdPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, (double)configurationSettings.ThirdRotation - baseRotation);
                fourthPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, (double)configurationSettings.FourthRotation - baseRotation);
            }
            else
            {
                switch (draggedPart.Rotation)
                {
                    case 0:
                    case 1:
                        baseRotation = configurationSettings.FirstRotation;
                        firstPoint = mousePoint;
                        secondPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.SecondRotation - configurationSettings.FirstRotation);
                        thirdPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.ThirdRotation - configurationSettings.FirstRotation);
                        fourthPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.FourthRotation - configurationSettings.FirstRotation);
                        break;
                    case 2:
                        baseRotation = configurationSettings.SecondRotation;
                        firstPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.FirstRotation - configurationSettings.SecondRotation);
                        secondPoint = mousePoint;
                        thirdPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.ThirdRotation - configurationSettings.SecondRotation);
                        fourthPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.FourthRotation - configurationSettings.SecondRotation);
                        break;
                    case 3:
                        baseRotation = configurationSettings.ThirdRotation;
                        firstPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.FirstRotation - configurationSettings.ThirdRotation);
                        secondPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.SecondRotation - configurationSettings.ThirdRotation);
                        thirdPoint = mousePoint;
                        fourthPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.FourthRotation - configurationSettings.ThirdRotation);
                        break;
                    case 4:
                        baseRotation = configurationSettings.FourthRotation;
                        firstPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.FirstRotation - configurationSettings.FourthRotation);
                        secondPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.SecondRotation - configurationSettings.FourthRotation);
                        thirdPoint = PointHelper.GetRotatedPoint(mousePoint, draggedCenter, configurationSettings.ThirdRotation - configurationSettings.FourthRotation);
                        fourthPoint = mousePoint;
                        break;
                    default:
                        break;
                }
            }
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
                if (selectedLeadPoint.Type == BevelCuttingType.Side)
                {
                    CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint.LeadPoint.DrawObjects);
                    if (contour is null)
                    {
                        continue;
                    }
                    bool isInner = selectedLeadPoint.LeadPoint is not OuterCloseShapeLeadPoint;
                    LeadPoint leadPoint = selectedLeadPoint.LeadPoint;
                    bool isAccepted;
                    if (isAccepted = IsLeadAccepted(contour, selectedLeadPoint.IsLeadOutSelected, ref leadPoint, isInner))
                    {
                        List<CAMShapeTool> otherParts = [.. from CAMShapeTool shape in CurrentCanvas.DataModel.DrawingObjects
                                                           where shape.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                           select shape];
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint.LeadPoint, otherParts))
                        {
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                            });
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                            continue;
                        }
                        if (!LeadHelper.WarnLeadIntersectsWithNestedShapes())
                        {
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                            });
                            continue;
                        }
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                    });
                    if (isAccepted)
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                    }
                }
                else
                {
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                    });
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                }
            }
            undo.CompleteCommandBunch();
        }

        private bool IsLeadAccepted(CloseShapeTool closeShape, bool isLeadOutSelected, ref LeadPoint leadPoint, bool isInner)
        {
            LeadSettings defaultLeadSettings = CurrentCanvas.ConfigurationSettings.DefaultLeadSettings;
            bool hasInnerLeadOut = (defaultLeadSettings.IsInnerLeadOutAsArcSelected ? defaultLeadSettings.InnerLeadOutArcLength : defaultLeadSettings.InnerLeadOutLength) > 0.0;
            bool hasInnerLeadIn = (defaultLeadSettings.IsInnerLeadInAsArcSelected ? defaultLeadSettings.InnerLeadInArcLength : defaultLeadSettings.InnerLeadInLength) > 0.0;
            bool hasOuterLeadOut = (defaultLeadSettings.IsOuterLeadOutAsArcSelected ? defaultLeadSettings.OuterLeadOutArcLength : defaultLeadSettings.OuterLeadOutLength) > 0.0;
            bool hasOuterLeadIn = (defaultLeadSettings.IsOuterLeadInAsArcSelected ? defaultLeadSettings.OuterLeadInArcLength : defaultLeadSettings.OuterLeadInLength) > 0.0;
            bool isLeadPointValid;
            if (isInner)
            {
                if (hasInnerLeadIn)
                {
                    if (!(isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    isLeadPointValid = true;
                }
                if (isLeadPointValid && hasInnerLeadOut && !(isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead)))
                {
                    return false;
                }
            }
            else
            {
                if (hasOuterLeadIn)
                {
                    if (!(isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    isLeadPointValid = true;
                }
                if (isLeadPointValid && hasOuterLeadOut && !(_ = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead)))
                {
                    return false;
                }
                CommonEnums.CheckLeadPointValidation check = (!isLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
                isLeadPointValid = LeadHelper.CheckLeadPointInsideCanvasForModifyLead(leadPoint, check);
            }
            return isLeadPointValid && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint, (CloseShapeTool)closeShape.Clone());
        }

        private void SetLeadOnIdenticalParts(CamCanvas camCanvas, ShapeFinder.ShapeHit hit, UnitPoint point)
        {
            IDrawObject hitObject = hit.IDrawObject_0;
            CAMShapeTool camShape = hit.CAMShapeTool_0;
            LeadHelper.SetLeadValidationParameters();
            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            LeadHelper.SetManualCuttingOrderWithIdenticalParts(hitObject, camShape, point, camCanvas, ApplyOnSamePositionParts);
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private static void SetPiercingHole(LeadPoint leadPoint, Configuration configuration)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                configuration ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
            }
        }
    }
}
