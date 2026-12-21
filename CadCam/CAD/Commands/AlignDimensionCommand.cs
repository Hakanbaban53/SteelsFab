using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.Command
{
    public class AlignDimensionCommand : DimensionBaseCommand
    {
        private UnitPoint unitPoint_1;

        private UnitPoint unitPoint_2;

        private UnitPoint unitPoint_3;

        private IDrawObject? idrawObject_0;

        private IDrawObject? idrawObject_1;

        public AlignDimensionCommand()
        {
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        internal AlignDimensionCommand(bool bool_4, CompositeDimensionTool dimensionToolV7_1, DrawingProperties form)
        {
            IsEditMode = bool_4;
            ExistingObject = dimensionToolV7_1;
            propertyDialog = form;
            CaptureSnapPoint = true;
        }

        public override void Execute()
        {
            if (IsEditMode)
            {
                CurrentCanvas.NewDrawingObject = ExistingObject.Clone();
                method_13();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            method_3(mousePoint, commandSenderType);
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            method_3(mousePoint, commandSenderType);
        }

        public override void Cancel()
        {
            CancelDimensionCommand(CommandEnums.CommandStatusExtended.Step3);
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_START_POINT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_SECOND_POINT");
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    empty = string.Empty;
                    string_ = string.Empty;
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private void method_3(UnitPoint unitPoint_4, CommandEnums.CommandSenderType commandSenderType_0)
        {
            if (CanExecute())
            {
                switch (commandSenderType_0)
                {
                    case CommandEnums.CommandSenderType.MouseMove:
                        method_8(unitPoint_4);
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        method_4(unitPoint_4);
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseDown:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        private void method_4(UnitPoint unitPoint_4)
        {
            if (!IsEditMode)
            {
                switch (CurrentCommandStatusExtended)
                {
                    case CommandEnums.CommandStatusExtended.Step1:
                        unitPoint_1 = unitPoint_4;
                        idrawObject_0 = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        unitPoint_2 = unitPoint_4;
                        idrawObject_1 = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                        method_9(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        method_12();
                        CompleteDimensionTool(CurrentCanvas);
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                        break;
                    case CommandEnums.CommandStatusExtended.None:
                    case CommandEnums.CommandStatusExtended.Select:
                    case CommandEnums.CommandStatusExtended.OperationFailed:
                    case CommandEnums.CommandStatusExtended.EditProperty:
                    case CommandEnums.CommandStatusExtended.Step4:
                    default:
                        break;
                }
            }
            else
            {
                switch (CurrentCommandStatusExtended)
                {
                    case CommandEnums.CommandStatusExtended.Step1:
                        method_5(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        method_6(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        method_7(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.None:
                    case CommandEnums.CommandStatusExtended.Select:
                    case CommandEnums.CommandStatusExtended.OperationFailed:
                    case CommandEnums.CommandStatusExtended.EditProperty:
                    case CommandEnums.CommandStatusExtended.Step4:
                    default:
                        break;
                }
            }
        }

        private void method_5(UnitPoint unitPoint_4)
        {
            try
            {
                LocalDimensionInputParameter = GetDataFromPropertyDialog();
                unitPoint_1 = unitPoint_4;
                unitPoint_2 = new UnitPoint(LocalDimensionInputParameter.Xe, LocalDimensionInputParameter.Ye);
                unitPoint_3 = new UnitPoint(LocalDimensionInputParameter.XLocationPoint, LocalDimensionInputParameter.YLocationPoint);
                unitPoint_1 = unitPoint_4;
                idrawObject_0 = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                LocalDimensionInputParameter.Xs = unitPoint_4.XWhole;
                LocalDimensionInputParameter.Ys = unitPoint_4.YWhole;
                CurrentCanvas.NewDrawingObject = newDimensionTool = method_10(unitPoint_3);
                if (ShowPropertyDialog())
                {
                    propertyDialog.UpdateAllSelectedItems();
                    ResetCommandAndData();
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                ResetCommandAndData();
            }
        }

        private void method_6(UnitPoint unitPoint_4)
        {
            try
            {
                LocalDimensionInputParameter = GetDataFromPropertyDialog();
                unitPoint_2 = unitPoint_4;
                unitPoint_1 = new UnitPoint(LocalDimensionInputParameter.Xs, LocalDimensionInputParameter.Ys);
                unitPoint_3 = new UnitPoint(LocalDimensionInputParameter.XLocationPoint, LocalDimensionInputParameter.YLocationPoint);
                unitPoint_2 = unitPoint_4;
                idrawObject_1 = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                LocalDimensionInputParameter.Xe = unitPoint_4.XWhole;
                LocalDimensionInputParameter.Ye = unitPoint_4.YWhole;
                CurrentCanvas.NewDrawingObject = newDimensionTool = method_10(unitPoint_3);
                if (ShowPropertyDialog())
                {
                    propertyDialog.UpdateAllSelectedItems();
                    ResetCommandAndData();
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                ResetCommandAndData();
            }
        }

        private void method_7(UnitPoint unitPoint_4)
        {
            try
            {
                LocalDimensionInputParameter = GetDataFromPropertyDialog();
                LocalDimensionInputParameter.XLocationPoint = unitPoint_4.XWhole;
                LocalDimensionInputParameter.YLocationPoint = unitPoint_4.YWhole;
                unitPoint_3 = unitPoint_4;
                unitPoint_1 = new UnitPoint(LocalDimensionInputParameter.Xs, LocalDimensionInputParameter.Ys);
                unitPoint_2 = new UnitPoint(LocalDimensionInputParameter.Xe, LocalDimensionInputParameter.Ye);
                if (ShowPropertyDialog())
                {
                    propertyDialog.UpdateAllSelectedItems();
                    ResetCommandAndData();
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                ResetCommandAndData();
            }
        }

        private void method_8(UnitPoint unitPoint_4)
        {
            if (!IsEditMode)
            {
                if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
                {
                    method_11(unitPoint_4);
                }
            }
            else if (CurrentCanvas.NewDrawingObject != null && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
            {
                (CurrentCanvas.NewDrawingObject as CompositeDimensionTool).UpdateDimensionTool(unitPoint_4);
                unitPoint_3 = unitPoint_4;
            }
        }

        private void method_9(UnitPoint unitPoint_4)
        {
            if (!unitPoint_1.IsEmpty && !unitPoint_2.IsEmpty)
            {
                AlignDimensionParameter alignDimensionParameter = new(unitPoint_4, unitPoint_1, unitPoint_2, idrawObject_0, idrawObject_1)
                {
                    Step1point = unitPoint_1,
                    Step2point = unitPoint_2,
                    Step3point = unitPoint_3 = unitPoint_4
                };
                CompositeDimensionTool dimesion = AlignDimensionTool.GetDimesion(alignDimensionParameter);
                if (dimesion != null)
                {
                    CurrentCanvas.NewDrawingObject = dimesion;
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                }
            }
            else
            {
                method_12();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            }
        }

        private CompositeDimensionTool method_10(UnitPoint unitPoint_4)
        {
            return AlignDimensionTool.GetDimesion(new AlignDimensionParameter(unitPoint_4, unitPoint_1, unitPoint_2, idrawObject_0, idrawObject_1));
        }

        private void method_11(UnitPoint unitPoint_4)
        {
            if (CurrentCanvas.NewDrawingObject == null)
            {
                method_12();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            }
            else if (CurrentCanvas.NewDrawingObject is not CompositeDimensionTool dimensionToolV)
            {
                method_12();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            }
            else
            {
                dimensionToolV.UpdateDimensionTool(unitPoint_4);
            }
        }

        private void method_12()
        {
            unitPoint_1 = UnitPoint.Empty;
            unitPoint_2 = UnitPoint.Empty;
            unitPoint_3 = UnitPoint.Empty;
            idrawObject_0 = null;
            idrawObject_1 = null;
        }

        private void method_13()
        {
            try
            {
                LocalDimensionInputParameter = new DimensionInputParameter(ExistingObject.ShapeParam as AlignDimensionParameter);
                SetLocalMembers(LocalDimensionInputParameter);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private void SetLocalMembers(DimensionInputParameter dimensionInputParam)
        {
            UnitPoint unitPoint = new(dimensionInputParam.Xs, dimensionInputParam.Ys);
            UnitPoint unitPoint2 = new(dimensionInputParam.Xe, dimensionInputParam.Ye);
            UnitPoint unitPoint3 = new(dimensionInputParam.XLocationPoint, dimensionInputParam.YLocationPoint);
            unitPoint_3 = unitPoint3;
            unitPoint_1 = unitPoint;
            idrawObject_0 = GetDrawingObjectToMeasure(unitPoint, CurrentCanvas);
            unitPoint_2 = unitPoint2;
            idrawObject_1 = GetDrawingObjectToMeasure(unitPoint2, CurrentCanvas);
        }

        public override bool ShowPropertyDialog()
        {
            if (propertyDialog == null)
            {
                return false;
            }
            bool value;
            if (!(value = propertyDialog.ShowModal()))
            {
                if (!propertyDialog.IsHidden && propertyDialog.ResumeEmbedded == null)
                {
                    ResetCommandAndData();
                }
                return value;
            }
            return value;
        }

        public void ResetCommandAndData()
        {
            method_12();
            ResetData();
        }

        public void UpdateDimensionToolAndParameter()
        {
            LocalDimensionInputParameter = GetDataFromPropertyDialog();
            if (UpdateLocalMemberIfParameterChanged(unitPoint_1, unitPoint_2, unitPoint_3, LocalDimensionInputParameter))
            {
                newDimensionTool = method_10(unitPoint_3);
            }
            if (newDimensionTool != null)
            {
                method_14(newDimensionTool, unitPoint_1, unitPoint_2, unitPoint_3);
                SetUpdatedParameter(newDimensionTool);
            }
            else if (CurrentCanvas.NewDrawingObject != null)
            {
                SetUpdatedParameter(CurrentCanvas.NewDrawingObject as CompositeDimensionTool);
            }
        }

        private static void method_14(CompositeDimensionTool dimensionToolV7_1, UnitPoint unitPoint_4, UnitPoint unitPoint_5, UnitPoint unitPoint_6)
        {
            AlignDimensionParameter? alignDimensionParameter = dimensionToolV7_1.ShapeParam as AlignDimensionParameter;
            alignDimensionParameter.Step1point = unitPoint_4;
            alignDimensionParameter.Step2point = unitPoint_5;
            alignDimensionParameter.Step3point = unitPoint_6;
        }

        private bool UpdateLocalMemberIfParameterChanged(UnitPoint step1, UnitPoint step2, UnitPoint step3, DimensionInputParameter newParam)
        {
            UnitPoint unitPoint = new(newParam.Xs, newParam.Ys);
            UnitPoint unitPoint2 = new(newParam.Xe, newParam.Ye);
            UnitPoint unitPoint3 = new(newParam.XLocationPoint, newParam.YLocationPoint);
            bool result = false;
            if (IsPointChanged(step1, unitPoint))
            {
                unitPoint_1 = unitPoint;
                idrawObject_0 = GetDrawingObjectToMeasure(unitPoint, CurrentCanvas);
                result = true;
            }
            if (IsPointChanged(step2, unitPoint2))
            {
                unitPoint_2 = unitPoint2;
                idrawObject_1 = GetDrawingObjectToMeasure(unitPoint2, CurrentCanvas);
                result = true;
            }
            if (IsPointChanged(step3, unitPoint3))
            {
                unitPoint_3 = unitPoint3;
                result = true;
            }
            return result;
        }

        public override void UpdateRuntimeDimensionTool()
        {
            LocalDimensionInputParameter = GetDataFromPropertyDialog();
            if (UpdateLocalMemberIfParameterChanged(unitPoint_1, unitPoint_2, unitPoint_3, LocalDimensionInputParameter))
            {
                newDimensionTool = method_10(unitPoint_3);
                if (newDimensionTool != null)
                {
                    CurrentCanvas.NewDrawingObject = newDimensionTool;
                }
            }
        }
    }
}
