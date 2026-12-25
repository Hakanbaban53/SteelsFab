using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class AlignDimensionCommand : DimensionBaseCommand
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

        internal AlignDimensionCommand(bool bool_4, CompositeDimensionTool? dimensionToolV7_1, DrawingProperties form)
        {
            IsEditMode = bool_4;
            ExistingObject = dimensionToolV7_1;
            PropertyDialog = form;
            CaptureSnapPoint = true;
        }

        public override void Execute()
        {
            if (IsEditMode && ExistingObject is { ShapeParam: AlignDimensionParameter } existing)
            {
                CurrentCanvas.NewDrawingObject = existing.Clone();
                Method13(existing.ShapeParam);
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            Method3(mousePoint, commandSenderType);
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            Method3(mousePoint, commandSenderType);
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

        private void Method3(UnitPoint unitPoint_4, CommandEnums.CommandSenderType commandSenderType_0)
        {
            if (CanExecute())
            {
                switch (commandSenderType_0)
                {
                    case CommandEnums.CommandSenderType.MouseMove:
                        Method8(unitPoint_4);
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        Method4(unitPoint_4);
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

        private void Method4(UnitPoint unitPoint_4)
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
                        Method9(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        Method_12();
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
                        Method5(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        Method6(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        Method7(unitPoint_4);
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

        private void Method5(UnitPoint unitPoint_4)
        {
            try
            {
                if (!TryReadDimensionInput())
                {
                    return;
                }

                unitPoint_1 = unitPoint_4;
                unitPoint_2 = new UnitPoint(LocalDimensionInputParameter.Xe, LocalDimensionInputParameter.Ye);
                unitPoint_3 = new UnitPoint(LocalDimensionInputParameter.XLocationPoint, LocalDimensionInputParameter.YLocationPoint);
                unitPoint_1 = unitPoint_4;
                idrawObject_0 = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                LocalDimensionInputParameter.Xs = unitPoint_4.XWhole;
                LocalDimensionInputParameter.Ys = unitPoint_4.YWhole;
                CurrentCanvas.NewDrawingObject = NewDimensionTool = Method10(unitPoint_3);
                if (ShowPropertyDialog())
                {
                    PropertyDialog?.UpdateAllSelectedItems();
                    ResetCommandAndData();
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                ResetCommandAndData();
            }
        }

        private void Method6(UnitPoint unitPoint_4)
        {
            try
            {
                if (!TryReadDimensionInput())
                {
                    return;
                }

                unitPoint_2 = unitPoint_4;
                unitPoint_1 = new UnitPoint(LocalDimensionInputParameter.Xs, LocalDimensionInputParameter.Ys);
                unitPoint_3 = new UnitPoint(LocalDimensionInputParameter.XLocationPoint, LocalDimensionInputParameter.YLocationPoint);
                unitPoint_2 = unitPoint_4;
                idrawObject_1 = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                LocalDimensionInputParameter.Xe = unitPoint_4.XWhole;
                LocalDimensionInputParameter.Ye = unitPoint_4.YWhole;
                CurrentCanvas.NewDrawingObject = NewDimensionTool = Method10(unitPoint_3);
                if (ShowPropertyDialog())
                {
                    PropertyDialog?.UpdateAllSelectedItems();
                    ResetCommandAndData();
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                ResetCommandAndData();
            }
        }

        private void Method7(UnitPoint unitPoint_4)
        {
            try
            {
                if (!TryReadDimensionInput())
                {
                    return;
                }

                LocalDimensionInputParameter.XLocationPoint = unitPoint_4.XWhole;
                LocalDimensionInputParameter.YLocationPoint = unitPoint_4.YWhole;
                unitPoint_3 = unitPoint_4;
                unitPoint_1 = new UnitPoint(LocalDimensionInputParameter.Xs, LocalDimensionInputParameter.Ys);
                unitPoint_2 = new UnitPoint(LocalDimensionInputParameter.Xe, LocalDimensionInputParameter.Ye);
                if (ShowPropertyDialog())
                {
                    PropertyDialog?.UpdateAllSelectedItems();
                    ResetCommandAndData();
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                ResetCommandAndData();
            }
        }

        private void Method8(UnitPoint unitPoint_4)
        {
            if (!IsEditMode)
            {
                if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
                {
                    Method11(unitPoint_4);
                }
            }
            else if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool dimension && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
            {
                dimension.UpdateDimensionTool(unitPoint_4);
                unitPoint_3 = unitPoint_4;
            }
        }

        private void Method9(UnitPoint unitPoint_4)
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
                Method_12();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            }
        }

        private CompositeDimensionTool Method10(UnitPoint unitPoint_4)
        {
            return AlignDimensionTool.GetDimesion(new AlignDimensionParameter(unitPoint_4, unitPoint_1, unitPoint_2, idrawObject_0, idrawObject_1));
        }

        private void Method11(UnitPoint unitPoint_4)
        {
            if (CurrentCanvas.NewDrawingObject == null)
            {
                Method_12();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            }
            else if (CurrentCanvas.NewDrawingObject is not CompositeDimensionTool dimensionToolV)
            {
                Method_12();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            }
            else
            {
                dimensionToolV.UpdateDimensionTool(unitPoint_4);
            }
        }

        private void Method_12()
        {
            unitPoint_1 = UnitPoint.Empty;
            unitPoint_2 = UnitPoint.Empty;
            unitPoint_3 = UnitPoint.Empty;
            idrawObject_0 = null;
            idrawObject_1 = null;
        }

        private void Method13(IShapeParameter parameter)
        {
            if (parameter is AlignDimensionParameter dimension)
            {
                DimensionInputParameter input = new(dimension);
                LocalDimensionInputParameter = input;
                SetLocalMembers(input);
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
            if (PropertyDialog == null)
            {
                return false;
            }
            bool value;
            if (!(value = PropertyDialog.ShowModal()))
            {
                if (!PropertyDialog.IsHidden && PropertyDialog.ResumeEmbedded == null)
                {
                    ResetCommandAndData();
                }
                return value;
            }
            return value;
        }

        public void ResetCommandAndData()
        {
            Method_12();
            ResetData();
        }

        public void UpdateDimensionToolAndParameter()
        {
            if (!TryReadDimensionInput())
            {
                return;
            }

            if (UpdateLocalMemberIfParameterChanged(unitPoint_1, unitPoint_2, unitPoint_3, LocalDimensionInputParameter))
            {
                NewDimensionTool = Method10(unitPoint_3);
            }
            if (NewDimensionTool != null)
            {
                Method14(NewDimensionTool, unitPoint_1, unitPoint_2, unitPoint_3);
                SetUpdatedParameter(NewDimensionTool);
            }
            else if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool dimension)
            {
                SetUpdatedParameter(dimension);
            }
        }

        private static void Method14(CompositeDimensionTool dimensionToolV7_1, UnitPoint unitPoint_4, UnitPoint unitPoint_5, UnitPoint unitPoint_6)
        {
            AlignDimensionParameter alignDimensionParameter = (AlignDimensionParameter)dimensionToolV7_1.ShapeParam;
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
            if (!TryReadDimensionInput())
            {
                return;
            }

            if (UpdateLocalMemberIfParameterChanged(unitPoint_1, unitPoint_2, unitPoint_3, LocalDimensionInputParameter))
            {
                NewDimensionTool = Method10(unitPoint_3);
                if (NewDimensionTool != null)
                {
                    CurrentCanvas.NewDrawingObject = NewDimensionTool;
                }
            }
        }
    }
}
