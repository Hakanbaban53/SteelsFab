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
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class RepeatLeadOnIdenticalPartsCommand : BaseCommand
    {
        private enum Enum18
        {

        }

        [field: CompilerGenerated]
        private bool MApplyOnSamePositionParts
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private bool MOperationCompleted
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private Enum18 MOperationMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private List<SelectedLeadPoint> MSelectedLeadPoints
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = [];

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

        private void SelectLead(CamCanvas wpfcamCanvas_, UnitPoint unitPoint_1)
        {
            SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(wpfcamCanvas_, unitPoint_1);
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
                ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wpfcamCanvas_, unitPoint_1);
                if (@class != null && @class.BevelCuttingType_0 == BevelCuttingType.Side)
                {
                    Method8(wpfcamCanvas_, @class, unitPoint_1);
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

        private bool Method2(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            MSelectedLeadPoints = [selectedLeadPoint_0];
            CAMShapeTool? camShape = selectedLeadPoint_0.OriginalLeadPoint.CamShape;
            if (camShape == null || selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject is not { } originalContour)
            {
                return false;
            }
            foreach (LeadPoint item in wpfcamCanvas_0.ToolPath)
            {
                if (item is OriginLeadPoint or RemnantLeadPoint || ReferenceEquals(selectedLeadPoint_0.OriginalLeadPoint, item)
                    || selectedLeadPoint_0.Type != item.Type || item.CamShape is not { } candidatePart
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
                    int? childIndex = selectedLeadPoint_0.Type == BevelCuttingType.Side ? null : selectedLeadPoint_0.ChildLeadPointIndex;
                    if ((childIndex == null || item is BevelCloseShapeLeadPoint)
                        && LeadSelectionHelper.CreateSelection(wpfcamCanvas_0.ToolPath, item, selectedLeadPoint_0.IsLeadOutSelected, childIndex)
                            is { LeadObject: not null } selection)
                    {
                        MSelectedLeadPoints.Add(selection);
                    }
                }
            }
            return true;
        }

        private void Method4(CamCanvas camCanvas, UnitPoint unitPoint_1)
        {
            if (MSelectedLeadPoints == null || MSelectedLeadPoints.Count == 0)
            {
                return;
            }
            CAMShapeTool? camshapeTool_0 = MSelectedLeadPoints.First().OriginalLeadPoint.CamShape;
            if (camshapeTool_0 == null)
            {
                return;
            }
            camshapeTool_0.UpdateMeasurementsAndLocation();
            Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
            UnitPoint unitPoint_2 = camshapeTool_0.CenterOfGravityPoint;
            UnitPoint unitPoint_3 = UnitPoint.Empty;
            UnitPoint unitPoint_4 = UnitPoint.Empty;
            UnitPoint unitPoint_5 = UnitPoint.Empty;
            UnitPoint unitPoint_6 = UnitPoint.Empty;
            double double_0 = 0.0;
            if (camshapeTool_0.RotationAngle != 0.0)
            {
                double_0 = camshapeTool_0.RotationAngle;
                unitPoint_3 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, (double)configurationSettings.FirstRotation - double_0);
                unitPoint_4 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, (double)configurationSettings.SecondRotation - double_0);
                unitPoint_5 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, (double)configurationSettings.ThirdRotation - double_0);
                unitPoint_6 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, (double)configurationSettings.FourthRotation - double_0);
            }
            else
            {
                switch (camshapeTool_0.Rotation)
                {
                    case 0:
                    case 1:
                        double_0 = configurationSettings.FirstRotation;
                        unitPoint_3 = unitPoint_1;
                        unitPoint_4 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.SecondRotation - configurationSettings.FirstRotation);
                        unitPoint_5 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.ThirdRotation - configurationSettings.FirstRotation);
                        unitPoint_6 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.FourthRotation - configurationSettings.FirstRotation);
                        break;
                    case 2:
                        double_0 = configurationSettings.SecondRotation;
                        unitPoint_3 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.FirstRotation - configurationSettings.SecondRotation);
                        unitPoint_4 = unitPoint_1;
                        unitPoint_5 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.ThirdRotation - configurationSettings.SecondRotation);
                        unitPoint_6 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.FourthRotation - configurationSettings.SecondRotation);
                        break;
                    case 3:
                        double_0 = configurationSettings.ThirdRotation;
                        unitPoint_3 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.FirstRotation - configurationSettings.ThirdRotation);
                        unitPoint_4 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.SecondRotation - configurationSettings.ThirdRotation);
                        unitPoint_5 = unitPoint_1;
                        unitPoint_6 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.FourthRotation - configurationSettings.ThirdRotation);
                        break;
                    case 4:
                        double_0 = configurationSettings.FourthRotation;
                        unitPoint_3 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.FirstRotation - configurationSettings.FourthRotation);
                        unitPoint_4 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.SecondRotation - configurationSettings.FourthRotation);
                        unitPoint_5 = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, configurationSettings.ThirdRotation - configurationSettings.FourthRotation);
                        unitPoint_6 = unitPoint_1;
                        break;
                    default:
                        break;
                }
            }
            UnitPoint unitPoint_7 = unitPoint_1;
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
                        if (camshapeTool_0 == camShape)
                        {
                            unitPoint = unitPoint_1;
                        }
                        else if (camShape.RotationAngle != 0.0)
                        {
                            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_2, camShape.RotationAngle - double_0);
                            unitPoint = centerOfGravityPoint + (rotatedPoint - unitPoint_2);
                        }
                        else
                        {
                            switch (camShape.Rotation)
                            {
                                case 0:
                                case 1:
                                    unitPoint = centerOfGravityPoint + (unitPoint_3 - unitPoint_2);
                                    break;
                                case 2:
                                    unitPoint = centerOfGravityPoint + (unitPoint_4 - unitPoint_2);
                                    break;
                                case 3:
                                    unitPoint = centerOfGravityPoint + (unitPoint_5 - unitPoint_2);
                                    break;
                                case 4:
                                    unitPoint = centerOfGravityPoint + (unitPoint_6 - unitPoint_2);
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

        private bool Method5(UnitPoint unitPoint_1, SelectedLeadPoint selectedLeadPoint_0)
        {
            if (selectedLeadPoint_0.LeadObject is not { } leadObject || leadObject.ShapeParam.Points.Length == 0)
            {
                return false;
            }

            if (selectedLeadPoint_0.IsLeadOutSelected)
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
                UnitPoint unitPoint = selectedLeadPoint_0.IsLeadOutSelected ? arcParam.StartPoint : arcParam.EndPoint;
                double num = PointHelper.Distance(arcParam.CenterPoint, unitPoint_1);
                double double_ = selectedLeadPoint_0.IsLeadOutSelected ? arcParam.StartAngle : arcParam.EndAngle;
                double double_2 = ConversionHelper.DegressToRadians(double_);
                UnitPoint unitPoint2 = CircleHelper.PointOnCircle(arcParam.CenterPoint, num, double_2);
                double num2 = unitPoint.XWhole - unitPoint2.XWhole;
                double num3 = unitPoint.YWhole - unitPoint2.YWhole;
                UnitPoint c = new(arcParam.CenterPoint.XWhole + num2, arcParam.CenterPoint.YWhole + num3);
                ArcParameter arcParameter = new(c, num, unitPoint_1, unitPoint, arcParam.Direction);
                if (selectedLeadPoint_0.IsLeadOutSelected)
                {
                    arcParameter = new ArcParameter(c, num, unitPoint, unitPoint_1, arcParam.Direction);
                }
                ShapeHelper.AssignExistingBevelParameter(arcParam, arcParameter);
                leadObject.ShapeParam = arcParameter;
            }
            if (selectedLeadPoint_0.IsLeadOutSelected)
            {
                if (selectedLeadPoint_0.Type == BevelCuttingType.Side)
                {
                    selectedLeadPoint_0.LeadPoint.LeadOutObject = leadObject;
                }
                else
                {
                    (selectedLeadPoint_0.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value.")).LeadOutObject = leadObject;
                }
            }
            else if (selectedLeadPoint_0.Type == BevelCuttingType.Side)
            {
                selectedLeadPoint_0.LeadPoint.LeadInObject = leadObject;
                Method9(selectedLeadPoint_0.LeadPoint, CurrentCanvas.ConfigurationSettings);
            }
            else
            {
                (selectedLeadPoint_0.ChildLeadPoint ?? throw new UnreachableException("ChildLeadPoint has no value.")).LeadInObject = leadObject;
                Method9(selectedLeadPoint_0.ChildLeadPoint, CurrentCanvas.ConfigurationSettings);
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
            foreach (SelectedLeadPoint selectedLeadPoint_0 in MSelectedLeadPoints)
            {
                if (selectedLeadPoint_0.Type == BevelCuttingType.Side)
                {
                    CloseShapeTool? closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint_0.LeadPoint.DrawObjects);
                    if (closeShapeTool_ is null)
                    {
                        continue;
                    }
                    bool bool_ = selectedLeadPoint_0.LeadPoint is not OuterCloseShapeLeadPoint;
                    LeadPoint leadPoint_ = selectedLeadPoint_0.LeadPoint;
                    bool flag;
                    if (flag = Method7(closeShapeTool_, selectedLeadPoint_0.IsLeadOutSelected, ref leadPoint_, bool_))
                    {
                        List<CAMShapeTool> ienumerable_ = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects
                                                           where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.RequireCamShape().UniqueID
                                                           select camshapeTool_0];
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint_0.LeadPoint, ienumerable_))
                        {
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
                            });
                            camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.LeadPoint;
                            continue;
                        }
                        if (!LeadHelper.WarnLeadIntersectsWithNestedShapes())
                        {
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
                            });
                            continue;
                        }
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
                    });
                    if (flag)
                    {
                        camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.LeadPoint;
                    }
                }
                else
                {
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
                    });
                    camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.LeadPoint;
                }
            }
            undo.CompleteCommandBunch();
        }

        private bool Method7(CloseShapeTool closeShapeTool_0, bool bool_5, ref LeadPoint leadPoint_0, bool bool_6)
        {
            LeadSettings defaultLeadSettings = CurrentCanvas.ConfigurationSettings.DefaultLeadSettings;
            bool flag = (defaultLeadSettings.IsInnerLeadOutAsArcSelected ? defaultLeadSettings.InnerLeadOutArcLength : defaultLeadSettings.InnerLeadOutLength) > 0.0;
            bool flag2 = (defaultLeadSettings.IsInnerLeadInAsArcSelected ? defaultLeadSettings.InnerLeadInArcLength : defaultLeadSettings.InnerLeadInLength) > 0.0;
            bool flag3 = (defaultLeadSettings.IsOuterLeadOutAsArcSelected ? defaultLeadSettings.OuterLeadOutArcLength : defaultLeadSettings.OuterLeadOutLength) > 0.0;
            bool flag4 = (defaultLeadSettings.IsOuterLeadInAsArcSelected ? defaultLeadSettings.OuterLeadInArcLength : defaultLeadSettings.OuterLeadInLength) > 0.0;
            bool flag5;
            if (bool_6)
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
                if (flag5 && flag3 && !(_ = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead)))
                {
                    return false;
                }
                CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!bool_5) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
                flag5 = LeadHelper.CheckLeadPointInsideCanvasForModifyLead(leadPoint_0, checkLeadPointValidation_);
            }
            return flag5 && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint_0, (CloseShapeTool)closeShapeTool_0.Clone());
        }

        private void Method8(CamCanvas wpfcamCanvas_0, ShapeFinder.ShapeHit class2133_0, UnitPoint unitPoint_1)
        {
            IDrawObject iDrawObject_ = class2133_0.IDrawObject_0;
            CAMShapeTool cAMShapeTool_ = class2133_0.CAMShapeTool_0;
            LeadHelper.SetLeadValidationParameters();
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            LeadHelper.SetManualCuttingOrderWithIdenticalParts(iDrawObject_, cAMShapeTool_, unitPoint_1, wpfcamCanvas_0, MApplyOnSamePositionParts);
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private static void Method9(LeadPoint leadPoint_0, Configuration configuration_0)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint_0))
            {
                configuration_0 ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint_0, LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead), configuration_0.IsLaserMachine);
            }
        }
    }
}
