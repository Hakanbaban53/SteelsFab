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

        private bool MApplyOnSamePositionParts { get; set; }

        private bool MOperationCompleted { get; set; }

        private Enum18 MOperationMode { get; set; }

        private List<SelectedLeadPoint> MSelectedLeadPoints { get; set; } = [];

        public RepeatLeadOnIdenticalPartsCommand()
        {
            MApplyOnSamePositionParts = true;
        }

        public RepeatLeadOnIdenticalPartsCommand(bool bool5)
        {
            MOperationMode = 0;
            MOperationCompleted = true;
            MApplyOnSamePositionParts = bool5;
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
                    if (MOperationCompleted)
                    {
                        SelectLead(canvas, mousePoint);
                    }
                    else
                    {
                        ApplyLeadChanges(canvas);
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    if (!MOperationCompleted)
                    {
                        Enum18 @enum = MOperationMode;
                        if (@enum == (Enum18)1)
                        {
                            Method4(canvas, mousePoint);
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
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = string.Format(CultureInfo.CurrentCulture, "{0} {1}", CurrentCanvas.GetStatusBarMessage("SELECT_A_NEW_LEAD_IN_LEAD_OUT_POSITION_ON_THE_CONTOUR"), CurrentCanvas.GetStatusBarMessage("NEW_POSITION_WILL_BE_APPLIED_ON_ALL_IDENTICAL_PARTS"));
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private void SelectLead(CamCanvas wpfcamCanvas_, UnitPoint unitPoint)
        {
            SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(wpfcamCanvas_, unitPoint);
            if (leadPoint != null)
            {
                if (Method2(wpfcamCanvas_, leadPoint))
                {
                    MOperationCompleted = false;
                    MOperationMode = (Enum18)1;
                }
            }
            else
            {
                ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wpfcamCanvas_, unitPoint);
                if (@class != null && @class.BevelCuttingType_0 == BevelCuttingType.Side)
                {
                    Method8(wpfcamCanvas_, @class, unitPoint);
                }
            }
        }

        private void ApplyLeadChanges(CamCanvas canvas)
        {
            if (!MOperationCompleted)
            {
                MOperationCompleted = true;
                switch (MOperationMode)
                {
                    case (Enum18)1:
                        Method6(canvas);
                        MSelectedLeadPoints.Clear();
                        break;
                    case (Enum18)2:
                        break;
                    default:
                        break;
                }
            }
        }

        private bool Method2(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint)
        {
            MSelectedLeadPoints = [selectedLeadPoint];
            CAMShapeTool? camShape = selectedLeadPoint.OriginalLeadPoint.CamShape;
            if (camShape == null || selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject is not { } originalContour)
            {
                return false;
            }
            foreach (LeadPoint item in camCanvas.ToolPath)
            {
                if (item is OriginLeadPoint or RemnantLeadPoint || ReferenceEquals(selectedLeadPoint.OriginalLeadPoint, item)
                    || selectedLeadPoint.Type != item.Type || item.CamShape is not { } candidatePart
                    || (candidatePart.UniqueID != camShape.UniqueID && candidatePart.Id != camShape.Id
                        && Convert.ToString(candidatePart.Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture)))
                {
                    continue;
                }
                if (MApplyOnSamePositionParts)
                {
                    double double_ = item.RequireCamShape().RotationAngle % 360.0;
                    double double_2 = camShape.RotationAngle % 360.0;
                    if (!double_.EqualsInPrecision(double_2, 1.0))
                    {
                        continue;
                    }
                }
                if (item.OriginalDrawObject is { } candidateContour && originalContour.FamilyId == candidateContour.FamilyId)
                {
                    int? childIndex = selectedLeadPoint.Type == BevelCuttingType.Side ? null : selectedLeadPoint.ChildLeadPointIndex;
                    if ((childIndex == null || item is BevelCloseShapeLeadPoint)
                        && LeadSelectionHelper.CreateSelection(camCanvas.ToolPath, item, selectedLeadPoint.IsLeadOutSelected, childIndex)
                            is { LeadObject: not null } selection)
                    {
                        MSelectedLeadPoints.Add(selection);
                    }
                }
            }
            return true;
        }

        private void Method4(CamCanvas camCanvas, UnitPoint mousePoint)
        {
            if (MSelectedLeadPoints == null || MSelectedLeadPoints.Count == 0)
            {
                return;
            }
            CAMShapeTool? otherCamShape = MSelectedLeadPoints.First().OriginalLeadPoint.CamShape;
            if (otherCamShape == null)
            {
                return;
            }
            otherCamShape.UpdateMeasurementsAndLocation();
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            UnitPoint secondUnitPoint = otherCamShape.CenterOfGravityPoint;
            UnitPoint otherUnitPoint = UnitPoint.Empty;
            UnitPoint thirdUnitPoint = UnitPoint.Empty;
            UnitPoint fourthUnitPoint = UnitPoint.Empty;
            UnitPoint unitPoint_6 = UnitPoint.Empty;
            double rotationAngle = 0.0;
            if (otherCamShape.RotationAngle != 0.0)
            {
                rotationAngle = otherCamShape.RotationAngle;
                otherUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, (double)configurationSettings.FirstRotation - rotationAngle);
                thirdUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, (double)configurationSettings.SecondRotation - rotationAngle);
                fourthUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, (double)configurationSettings.ThirdRotation - rotationAngle);
                unitPoint_6 = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, (double)configurationSettings.FourthRotation - rotationAngle);
            }
            else
            {
                switch (otherCamShape.Rotation)
                {
                    case 0:
                    case 1:
                        rotationAngle = configurationSettings.FirstRotation;
                        otherUnitPoint = mousePoint;
                        thirdUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.SecondRotation - configurationSettings.FirstRotation);
                        fourthUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.ThirdRotation - configurationSettings.FirstRotation);
                        unitPoint_6 = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.FourthRotation - configurationSettings.FirstRotation);
                        break;
                    case 2:
                        rotationAngle = configurationSettings.SecondRotation;
                        otherUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.FirstRotation - configurationSettings.SecondRotation);
                        thirdUnitPoint = mousePoint;
                        fourthUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.ThirdRotation - configurationSettings.SecondRotation);
                        unitPoint_6 = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.FourthRotation - configurationSettings.SecondRotation);
                        break;
                    case 3:
                        rotationAngle = configurationSettings.ThirdRotation;
                        otherUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.FirstRotation - configurationSettings.ThirdRotation);
                        thirdUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.SecondRotation - configurationSettings.ThirdRotation);
                        fourthUnitPoint = mousePoint;
                        unitPoint_6 = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.FourthRotation - configurationSettings.ThirdRotation);
                        break;
                    case 4:
                        rotationAngle = configurationSettings.FourthRotation;
                        otherUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.FirstRotation - configurationSettings.FourthRotation);
                        thirdUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.SecondRotation - configurationSettings.FourthRotation);
                        fourthUnitPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, configurationSettings.ThirdRotation - configurationSettings.FourthRotation);
                        unitPoint_6 = mousePoint;
                        break;
                    default:
                        break;
                }
            }
            UnitPoint unitPoint_7 = mousePoint;
            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                for (int i = 0; i < MSelectedLeadPoints.Count; i++)
                {
                    SelectedLeadPoint selectedLeadPoint = MSelectedLeadPoints[i];
                    if (i > 0)
                    {
                        CAMShapeTool? camShape = selectedLeadPoint.OriginalLeadPoint.CamShape;
                        (camShape ?? throw new UnreachableException("camShape has no value.")).UpdateMeasurementsAndLocation();
                        UnitPoint centerOfGravityPoint = camShape.CenterOfGravityPoint;
                        UnitPoint unitPoint = UnitPoint.Empty;
                        if (otherCamShape == camShape)
                        {
                            unitPoint = mousePoint;
                        }
                        else if (camShape.RotationAngle != 0.0)
                        {
                            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(mousePoint, secondUnitPoint, camShape.RotationAngle - rotationAngle);
                            unitPoint = centerOfGravityPoint + (rotatedPoint - secondUnitPoint);
                        }
                        else
                        {
                            switch (camShape.Rotation)
                            {
                                case 0:
                                case 1:
                                    unitPoint = centerOfGravityPoint + (otherUnitPoint - secondUnitPoint);
                                    break;
                                case 2:
                                    unitPoint = centerOfGravityPoint + (thirdUnitPoint - secondUnitPoint);
                                    break;
                                case 3:
                                    unitPoint = centerOfGravityPoint + (fourthUnitPoint - secondUnitPoint);
                                    break;
                                case 4:
                                    unitPoint = centerOfGravityPoint + (unitPoint_6 - secondUnitPoint);
                                    break;
                                default:
                                    break;
                            }
                        }
                        unitPoint_7 = unitPoint;
                    }
                    if (Method5(unitPoint_7, selectedLeadPoint))
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                    }
                }
            });
        }

        private bool Method5(UnitPoint unitPoint_1, SelectedLeadPoint selectedLeadPoint)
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
            leadObject.OnMouseMove(CurrentCanvas, unitPoint_1);
            if (leadObject is ArcTool { ArcParam: var arcParam })
            {
                UnitPoint unitPoint = selectedLeadPoint.IsLeadOutSelected ? arcParam.StartPoint : arcParam.EndPoint;
                double num = PointHelper.Distance(arcParam.CenterPoint, unitPoint_1);
                double double_ = selectedLeadPoint.IsLeadOutSelected ? arcParam.StartAngle : arcParam.EndAngle;
                double double_2 = ConversionHelper.DegressToRadians(double_);
                UnitPoint otherUnitPoint = CircleHelper.PointOnCircle(arcParam.CenterPoint, num, double_2);
                double num2 = unitPoint.XWhole - otherUnitPoint.XWhole;
                double num3 = unitPoint.YWhole - otherUnitPoint.YWhole;
                UnitPoint c = new(arcParam.CenterPoint.XWhole + num2, arcParam.CenterPoint.YWhole + num3);
                ArcParameter arcParameter = new(c, num, unitPoint_1, unitPoint, arcParam.Direction);
                if (selectedLeadPoint.IsLeadOutSelected)
                {
                    arcParameter = new ArcParameter(c, num, unitPoint, unitPoint_1, arcParam.Direction);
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
                Method9(selectedLeadPoint.LeadPoint, CurrentCanvas.ConfigurationSettings);
            }
            else
            {
                (selectedLeadPoint.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value.")).LeadInObject = leadObject;
                Method9(selectedLeadPoint.ChildLeadPoint, CurrentCanvas.ConfigurationSettings);
            }
            return true;
        }

        private void Method6(CamCanvas camCanvas)
        {
            if (MSelectedLeadPoints == null || MSelectedLeadPoints.Count == 0)
            {
                return;
            }
            UndoRedoBuffer undo = camCanvas.DataModel.UndoRedoBuffer;
            undo.StartNewCommandBunch();
            foreach (SelectedLeadPoint selectedLeadPoint in MSelectedLeadPoints)
            {
                if (selectedLeadPoint.Type == BevelCuttingType.Side)
                {
                    CloseShapeTool? closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint.LeadPoint.DrawObjects);
                    if (closeShapeTool_ is null)
                    {
                        continue;
                    }
                    bool bool_ = selectedLeadPoint.LeadPoint is not OuterCloseShapeLeadPoint;
                    LeadPoint leadPoint_ = selectedLeadPoint.LeadPoint;
                    bool flag;
                    if (flag = Method7(closeShapeTool_, selectedLeadPoint.IsLeadOutSelected, ref leadPoint_, bool_))
                    {
                        List<CAMShapeTool> ienumerable_ = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects
                                                           where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                           select camshapeTool_0];
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint.LeadPoint, ienumerable_))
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
                    if (flag)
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

        private bool Method7(CloseShapeTool closeShape, bool isLeadOutSelected, ref LeadPoint leadPoint, bool bool_6)
        {
            LeadSettings defaultLeadSettings = CurrentCanvas.ConfigurationSettings.DefaultLeadSettings;
            bool flag = (defaultLeadSettings.IsInnerLeadOutAsArcSelected ? defaultLeadSettings.InnerLeadOutArcLength : defaultLeadSettings.InnerLeadOutLength) > 0.0;
            bool flag2 = (defaultLeadSettings.IsInnerLeadInAsArcSelected ? defaultLeadSettings.InnerLeadInArcLength : defaultLeadSettings.InnerLeadInLength) > 0.0;
            bool flag3 = (defaultLeadSettings.IsOuterLeadOutAsArcSelected ? defaultLeadSettings.OuterLeadOutArcLength : defaultLeadSettings.OuterLeadOutLength) > 0.0;
            bool flag4 = (defaultLeadSettings.IsOuterLeadInAsArcSelected ? defaultLeadSettings.OuterLeadInArcLength : defaultLeadSettings.OuterLeadInLength) > 0.0;
            bool isLeadPointValid;
            if (bool_6)
            {
                if (flag2)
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
                if (isLeadPointValid && flag && !(isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead)))
                {
                    return false;
                }
            }
            else
            {
                if (flag4)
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
                if (isLeadPointValid && flag3 && !(_ = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead)))
                {
                    return false;
                }
                CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!isLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
                isLeadPointValid = LeadHelper.CheckLeadPointInsideCanvasForModifyLead(leadPoint, checkLeadPointValidation_);
            }
            return isLeadPointValid && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint, (CloseShapeTool)closeShape.Clone());
        }

        private void Method8(CamCanvas camCanvas, ShapeFinder.ShapeHit class2133_0, UnitPoint unitPoint)
        {
            IDrawObject iDrawObject_ = class2133_0.IDrawObject_0;
            CAMShapeTool cAMShapeTool_ = class2133_0.CAMShapeTool_0;
            LeadHelper.SetLeadValidationParameters();
            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            LeadHelper.SetManualCuttingOrderWithIdenticalParts(iDrawObject_, cAMShapeTool_, unitPoint, camCanvas, MApplyOnSamePositionParts);
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private static void Method9(LeadPoint leadPoint, Configuration configuration)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                configuration ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
            }
        }
    }
}
