using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class RepeatLeadOnIdenticalPartsCommand : BaseCommand
    {
        private enum Enum18
        {

        }

        [CompilerGenerated]
        private bool bool_3;

        [CompilerGenerated]
        private bool bool_4;

        [CompilerGenerated]
        private Enum18 enum18_0;

        [CompilerGenerated]
        private List<SelectedLeadPoint> list_0;

        private bool mApplyOnSamePositionParts
        {
            [CompilerGenerated]
            get
            {
                return bool_3;
            }
            [CompilerGenerated]
            set
            {
                bool_3 = value;
            }
        }

        private bool mOperationCompleted
        {
            [CompilerGenerated]
            get
            {
                return bool_4;
            }
            [CompilerGenerated]
            set
            {
                bool_4 = value;
            }
        }

        private Enum18 mOperationMode
        {
            [CompilerGenerated]
            get
            {
                return enum18_0;
            }
            [CompilerGenerated]
            set
            {
                enum18_0 = value;
            }
        }

        private List<SelectedLeadPoint> mSelectedLeadPoints
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public RepeatLeadOnIdenticalPartsCommand()
        {
            mApplyOnSamePositionParts = true;
        }

        public RepeatLeadOnIdenticalPartsCommand(bool bool_5)
        {
            mOperationMode = 0;
            mOperationCompleted = true;
            mApplyOnSamePositionParts = bool_5;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            ShowCommandStatus();
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    if (mOperationCompleted)
                    {
                        method_0(mousePoint);
                    }
                    else
                    {
                        method_1();
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    if (!mOperationCompleted)
                    {
                        Enum18 @enum = mOperationMode;
                        if (@enum == (Enum18)1)
                        {
                            method_4(mousePoint);
                        }
                    }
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
                string_ = string.Format("{0} {1}", CurrentCanvas.GetStatusBarMessage("SELECT_A_NEW_LEAD_IN_LEAD_OUT_POSITION_ON_THE_CONTOUR"), CurrentCanvas.GetStatusBarMessage("NEW_POSITION_WILL_BE_APPLIED_ON_ALL_IDENTICAL_PARTS"));
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private void method_0(UnitPoint unitPoint_1)
        {
            CamCanvas wpfcamCanvas_ = (CamCanvas)CurrentCanvas;
            SelectedLeadPoint leadPoint = LeadSelectionHelper.GetLeadPoint(wpfcamCanvas_, unitPoint_1);
            if (leadPoint != null)
            {
                if (method_2(wpfcamCanvas_, leadPoint))
                {
                    mOperationCompleted = false;
                    mOperationMode = (Enum18)1;
                }
            }
            else
            {
                ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wpfcamCanvas_, unitPoint_1);
                if (@class != null && @class.BevelCuttingType_0 == BevelCuttingType.Side)
                {
                    method_8(wpfcamCanvas_, @class, unitPoint_1);
                }
            }
        }

        private void method_1()
        {
            if (!mOperationCompleted)
            {
                mOperationCompleted = true;
                switch (mOperationMode)
                {
                    case (Enum18)1:
                        method_6();
                        mSelectedLeadPoints.Clear();
                        break;
                    case (Enum18)2:
                        break;
                }
            }
        }

        private bool method_2(CamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            mSelectedLeadPoints = new List<SelectedLeadPoint> { selectedLeadPoint_0 };
            CAMShapeTool camShape = selectedLeadPoint_0.OriginalLeadPoint.CamShape;
            if (camShape == null)
            {
                return false;
            }
            foreach (LeadPoint item in wpfcamCanvas_0.ToolPath)
            {
                if (item is OriginLeadPoint || selectedLeadPoint_0.OriginalLeadPoint == item || selectedLeadPoint_0.Type != item.Type || item is RemnantLeadPoint || (item.CamShape.UniqueID != camShape.UniqueID && item.CamShape.Id != camShape.Id && Convert.ToString(item.CamShape.Data) != Convert.ToString(camShape.Data)))
                {
                    continue;
                }
                if (mApplyOnSamePositionParts)
                {
                    double double_ = item.CamShape.RotationAngle % 360.0;
                    double double_2 = camShape.RotationAngle % 360.0;
                    if (!double_.EqualsInPrecision(double_2, 1.0))
                    {
                        continue;
                    }
                }
                if (selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject.FamilyId == item.OriginalDrawObject.FamilyId)
                {
                    SelectedLeadPoint selectedLeadPoint = method_3(wpfcamCanvas_0.ToolPath, selectedLeadPoint_0, item);
                    if (selectedLeadPoint != null)
                    {
                        mSelectedLeadPoints.Add(selectedLeadPoint);
                    }
                }
            }
            return true;
        }

        private SelectedLeadPoint method_3(ToolPath toolPath_0, SelectedLeadPoint selectedLeadPoint_0, LeadPoint leadPoint_0)
        {
            if (selectedLeadPoint_0.Type == BevelCuttingType.Side)
            {
                LeadPoint leadPoint = leadPoint_0.Clone() as LeadPoint;
                SelectedLeadPoint selectedLeadPoint2 = new();
                selectedLeadPoint2.OriginalLeadPoint = leadPoint_0;
                selectedLeadPoint2.LeadPoint = leadPoint;
                selectedLeadPoint2.LeadObject = selectedLeadPoint_0.IsLeadOutSelected ? leadPoint.LeadOutObject : leadPoint.LeadInObject;
                selectedLeadPoint2.IsLeadOutSelected = selectedLeadPoint_0.IsLeadOutSelected;
                selectedLeadPoint2.LeadPointIndex = toolPath_0.IndexOf(leadPoint_0);
                selectedLeadPoint2.Type = leadPoint.Type;
                return selectedLeadPoint2;
            }
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint_0 as BevelCloseShapeLeadPoint;
            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint2 = bevelCloseShapeLeadPoint.Clone() as LeadPoint as BevelCloseShapeLeadPoint;
            SelectedLeadPoint selectedLeadPoint3 = new();
            selectedLeadPoint3.OriginalLeadPoint = bevelCloseShapeLeadPoint;
            selectedLeadPoint3.OriginalChildLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[selectedLeadPoint_0.ChildLeadPointIndex];
            selectedLeadPoint3.LeadPoint = bevelCloseShapeLeadPoint2;
            selectedLeadPoint3.ChildLeadPoint = bevelCloseShapeLeadPoint2.BevelLeadPoints[selectedLeadPoint_0.ChildLeadPointIndex];
            selectedLeadPoint3.LeadObject = selectedLeadPoint_0.IsLeadOutSelected ? bevelCloseShapeLeadPoint2.BevelLeadPoints[selectedLeadPoint_0.ChildLeadPointIndex].LeadOutObject : bevelCloseShapeLeadPoint2.BevelLeadPoints[selectedLeadPoint_0.ChildLeadPointIndex].LeadInObject;
            selectedLeadPoint3.IsLeadOutSelected = selectedLeadPoint_0.IsLeadOutSelected;
            selectedLeadPoint3.LeadPointIndex = toolPath_0.IndexOf(bevelCloseShapeLeadPoint);
            selectedLeadPoint3.ChildLeadPointIndex = selectedLeadPoint_0.ChildLeadPointIndex;
            selectedLeadPoint3.Type = bevelCloseShapeLeadPoint2.Type;
            return selectedLeadPoint3;
        }

        private void method_4(UnitPoint unitPoint_1)
        {
            if (mSelectedLeadPoints == null || mSelectedLeadPoints.Count == 0)
            {
                return;
            }
            CAMShapeTool camshapeTool_0 = mSelectedLeadPoints.First().OriginalLeadPoint.CamShape;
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
                }
            }
            UnitPoint unitPoint_7 = unitPoint_1;
            CamCanvas camCanvas = CurrentCanvas as CamCanvas;
            CurrentCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                for (int i = 0; i < mSelectedLeadPoints.Count; i++)
                {
                    SelectedLeadPoint selectedLeadPoint = mSelectedLeadPoints[i];
                    if (i > 0)
                    {
                        CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.CamShape;
                        camShape.UpdateMeasurementsAndLocation();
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
                            }
                        }
                        unitPoint_7 = unitPoint;
                    }
                    if (method_5(unitPoint_7, selectedLeadPoint))
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                    }
                }
            });
        }

        private bool method_5(UnitPoint unitPoint_1, SelectedLeadPoint selectedLeadPoint_0)
        {
            if (selectedLeadPoint_0.IsLeadOutSelected)
            {
                selectedLeadPoint_0.LeadObject.PointToEdit = selectedLeadPoint_0.LeadObject.ShapeParam.Points.Count() - 1;
                if (selectedLeadPoint_0.LeadObject is ArcTool)
                {
                    selectedLeadPoint_0.LeadObject.PointToEdit = 3;
                }
            }
            else if (selectedLeadPoint_0.LeadObject is ArcTool)
            {
                selectedLeadPoint_0.LeadObject.PointToEdit = 2;
            }
            selectedLeadPoint_0.LeadObject.OnMouseMove(CurrentCanvas, unitPoint_1);
            if (selectedLeadPoint_0.LeadObject is ArcTool && selectedLeadPoint_0.LeadObject is ArcTool { ArcParam: var arcParam })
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
                selectedLeadPoint_0.LeadObject.ShapeParam = arcParameter;
            }
            if (selectedLeadPoint_0.IsLeadOutSelected)
            {
                if (selectedLeadPoint_0.Type == BevelCuttingType.Side)
                {
                    selectedLeadPoint_0.LeadPoint.LeadOutObject = selectedLeadPoint_0.LeadObject;
                }
                else
                {
                    selectedLeadPoint_0.ChildLeadPoint.LeadOutObject = selectedLeadPoint_0.LeadObject;
                }
            }
            else if (selectedLeadPoint_0.Type == BevelCuttingType.Side)
            {
                selectedLeadPoint_0.LeadPoint.LeadInObject = selectedLeadPoint_0.LeadObject;
                method_9(selectedLeadPoint_0.LeadPoint, CurrentCanvas.ConfigurationSettings);
            }
            else
            {
                selectedLeadPoint_0.ChildLeadPoint.LeadInObject = selectedLeadPoint_0.LeadObject;
                method_9(selectedLeadPoint_0.ChildLeadPoint, CurrentCanvas.ConfigurationSettings);
            }
            return true;
        }

        private void method_6()
        {
            if (mSelectedLeadPoints == null || mSelectedLeadPoints.Count == 0)
            {
                return;
            }
            CamCanvas camCanvas = CurrentCanvas as CamCanvas;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            foreach (SelectedLeadPoint selectedLeadPoint_0 in mSelectedLeadPoints)
            {
                if (selectedLeadPoint_0.Type == BevelCuttingType.Side)
                {
                    CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint_0.LeadPoint.DrawObjects);
                    bool bool_ = !(selectedLeadPoint_0.LeadPoint is OuterCloseShapeLeadPoint);
                    LeadPoint leadPoint_ = selectedLeadPoint_0.LeadPoint;
                    bool flag;
                    if (flag = method_7(closeShapeTool_, selectedLeadPoint_0.IsLeadOutSelected, ref leadPoint_, bool_))
                    {
                        List<CAMShapeTool> ienumerable_ = (from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects
                                                           where camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID
                                                           select camshapeTool_0).ToList();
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
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private bool method_7(CloseShapeTool closeShapeTool_0, bool bool_5, ref LeadPoint leadPoint_0, bool bool_6)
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
                if (flag5 && flag3 && !(_ = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead, bool_1: true)))
                {
                    return false;
                }
                CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!bool_5) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
                flag5 = LeadHelper.CheckLeadPointInsideCanvasForModifyLead(leadPoint_0, checkLeadPointValidation_);
            }
            if (!flag5)
            {
                return false;
            }
            return !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint_0, (CloseShapeTool)closeShapeTool_0.Clone());
        }

        private void method_8(CamCanvas wpfcamCanvas_0, ShapeFinder.Class2133 class2133_0, UnitPoint unitPoint_1)
        {
            IDrawObject iDrawObject_ = class2133_0.IDrawObject_0;
            CAMShapeTool cAMShapeTool_ = class2133_0.CAMShapeTool_0;
            LeadHelper.SetLeadValidationParameters();
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            LeadHelper.SetManualCuttingOrderWithIdenticalParts(iDrawObject_, cAMShapeTool_, unitPoint_1, wpfcamCanvas_0, mApplyOnSamePositionParts);
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void method_9(LeadPoint leadPoint_0, Configuration configuration_0)
        {
            if (LeadHelper.smethod_108(leadPoint_0))
            {
                if (configuration_0 == null)
                {
                    configuration_0 = Configuration.GetConfiguration();
                }
                LeadHelper.smethod_110(leadPoint_0, Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead), configuration_0.IsLaserMachine);
            }
        }
    }
}
