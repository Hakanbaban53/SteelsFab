using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.DrawingDialogs;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class AngularDimensionCommand : DimensionBaseCommand
    {
        private IDrawObject? idrawObject_0;

        private IDrawObject? idrawObject_1;

        private IDrawObject? idrawObject_2;

        private IDrawObject? idrawObject_3;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        [CompilerGenerated]
        private UnitPoint unitPoint_2;

        [CompilerGenerated]
        private UnitPoint unitPoint_3;

        private UnitPoint Step1Point
        {
            [CompilerGenerated]
            get => unitPoint_1; [CompilerGenerated]
            set => unitPoint_1 = value;
        }

        private UnitPoint Step2Point
        {
            [CompilerGenerated]
            get => unitPoint_2; [CompilerGenerated]
            set => unitPoint_2 = value;
        }

        private UnitPoint Step3Point
        {
            [CompilerGenerated]
            get => unitPoint_3; [CompilerGenerated]
            set => unitPoint_3 = value;
        }

        public AngularDimensionCommand()
        {
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public AngularDimensionCommand(bool bool4, CompositeDimensionTool dimensionToolV71)
        {
            IsEditMode = bool4;
            ExistingObject = dimensionToolV71;
            CaptureSnapPoint = true;
        }

        internal AngularDimensionCommand(bool bool_4, CompositeDimensionTool dimensionToolV7_1, DrawingProperties form)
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
                method_5();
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
            ResetCommandAndData();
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
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_FIRST_OBJECT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_SECOND_OBJECT");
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
                        method_9(unitPoint_4);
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
                        idrawObject_0 = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                        if (idrawObject_0 != null && idrawObject_0.ObjectType != CommonEnums.eShape.Line)
                        {
                            idrawObject_2 = GetChildDrawingObject(unitPoint_4, idrawObject_0, CurrentCanvas);
                        }
                        if (idrawObject_0 != null)
                        {
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                            Step1Point = unitPoint_4;
                        }
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        idrawObject_1 = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                        if (idrawObject_1 != null && idrawObject_1.ObjectType != CommonEnums.eShape.Line)
                        {
                            idrawObject_3 = GetChildDrawingObject(unitPoint_4, idrawObject_1, CurrentCanvas);
                        }
                        if (idrawObject_1 != null)
                        {
                            method_12(unitPoint_4);
                        }
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        CompleteDimensionTool(CurrentCanvas);
                        method_17();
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
                        method_6(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        method_7(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        method_8(unitPoint_4);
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

        private void method_5()
        {
            try
            {
                LocalDimensionInputParameter = new DimensionInputParameter(ExistingObject.ShapeParam as AngularDimensionParameter);
                SetLocalMembers(LocalDimensionInputParameter);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private void SetLocalMembers(DimensionInputParameter dimensionInputParam)
        {
            UnitPoint step1Point = new(dimensionInputParam.Xs, dimensionInputParam.Ys);
            UnitPoint step2Point = new(dimensionInputParam.Xe, dimensionInputParam.Ye);
            UnitPoint step3Point = new(dimensionInputParam.XLocationPoint, dimensionInputParam.YLocationPoint);
            Step1Point = step1Point;
            Step2Point = step2Point;
            Step3Point = step3Point;
            idrawObject_0 = GetDrawingObjectToMeasure(step1Point, CurrentCanvas);
            if (idrawObject_0 != null && idrawObject_0.ObjectType != CommonEnums.eShape.Line)
            {
                idrawObject_2 = GetChildDrawingObject(step1Point, idrawObject_0, CurrentCanvas);
            }
            idrawObject_1 = GetDrawingObjectToMeasure(step2Point, CurrentCanvas);
            if (idrawObject_1 != null && idrawObject_1.ObjectType != CommonEnums.eShape.Line)
            {
                idrawObject_3 = GetChildDrawingObject(step2Point, idrawObject_1, CurrentCanvas);
            }
        }

        private void method_6(UnitPoint unitPoint_4)
        {
            try
            {
                LocalDimensionInputParameter = GetDataFromPropertyDialog();
                IDrawObject? idrawObject_ = null;
                IDrawObject drawingObjectToMeasure = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                if (drawingObjectToMeasure != null && drawingObjectToMeasure.ObjectType != CommonEnums.eShape.Line)
                {
                    idrawObject_ = GetChildDrawingObject(unitPoint_4, drawingObjectToMeasure, CurrentCanvas);
                }
                if (drawingObjectToMeasure != null && method_11(drawingObjectToMeasure, idrawObject_, idrawObject_1, idrawObject_3) && propertyDialog != null)
                {
                    Step1Point = unitPoint_4;
                    Step2Point = new UnitPoint(LocalDimensionInputParameter.Xe, LocalDimensionInputParameter.Ye);
                    Step3Point = new UnitPoint(LocalDimensionInputParameter.XLocationPoint, LocalDimensionInputParameter.YLocationPoint);
                    idrawObject_0 = drawingObjectToMeasure;
                    idrawObject_2 = idrawObject_;
                    LocalDimensionInputParameter.Xs = unitPoint_4.XWhole;
                    LocalDimensionInputParameter.Ys = unitPoint_4.YWhole;
                    CurrentCanvas.NewDrawingObject = method_13(Step3Point);
                    if (ShowPropertyDialog())
                    {
                        propertyDialog.UpdateAllSelectedItems();
                        ResetCommandAndData();
                    }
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
                IDrawObject? idrawObject_ = null;
                IDrawObject drawingObjectToMeasure = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                if (drawingObjectToMeasure != null && drawingObjectToMeasure.ObjectType != CommonEnums.eShape.Line)
                {
                    idrawObject_ = GetChildDrawingObject(unitPoint_4, drawingObjectToMeasure, CurrentCanvas);
                }
                if (drawingObjectToMeasure != null && method_11(drawingObjectToMeasure, idrawObject_, idrawObject_0, idrawObject_2) && propertyDialog != null)
                {
                    Step1Point = new UnitPoint(LocalDimensionInputParameter.Xs, LocalDimensionInputParameter.Ys);
                    Step2Point = unitPoint_4;
                    Step3Point = new UnitPoint(LocalDimensionInputParameter.XLocationPoint, LocalDimensionInputParameter.YLocationPoint);
                    idrawObject_1 = drawingObjectToMeasure;
                    idrawObject_3 = idrawObject_;
                    LocalDimensionInputParameter.Xe = unitPoint_4.XWhole;
                    LocalDimensionInputParameter.Ye = unitPoint_4.YWhole;
                    CurrentCanvas.NewDrawingObject = method_13(Step3Point);
                    if (ShowPropertyDialog())
                    {
                        propertyDialog.UpdateAllSelectedItems();
                        ResetCommandAndData();
                    }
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
            try
            {
                if (propertyDialog != null)
                {
                    LocalDimensionInputParameter = GetDataFromPropertyDialog();
                    LocalDimensionInputParameter.XLocationPoint = unitPoint_4.XWhole;
                    LocalDimensionInputParameter.YLocationPoint = unitPoint_4.YWhole;
                    Step3Point = unitPoint_4;
                    Step1Point = new UnitPoint(LocalDimensionInputParameter.Xs, LocalDimensionInputParameter.Ys);
                    Step2Point = new UnitPoint(LocalDimensionInputParameter.Xe, LocalDimensionInputParameter.Ye);
                    if (ShowPropertyDialog())
                    {
                        propertyDialog.UpdateAllSelectedItems();
                        ResetCommandAndData();
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                ResetCommandAndData();
            }
        }

        private void method_9(UnitPoint unitPoint_4)
        {
            if (!IsEditMode)
            {
                if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
                {
                    Method15(unitPoint_4);
                }
            }
            else if (CurrentCanvas.NewDrawingObject != null && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
            {
                (CurrentCanvas.NewDrawingObject as CompositeDimensionTool).UpdateDimensionTool(unitPoint_4);
            }
            Step3Point = unitPoint_4;
        }

        private bool method_10()
        {
            if (idrawObject_0 != null && idrawObject_1 != null)
            {
                IDrawObject drawObject = idrawObject_2 ?? idrawObject_0;
                IDrawObject drawObject2 = idrawObject_3 ?? idrawObject_1;
                if (drawObject.ObjectType != CommonEnums.eShape.Line)
                {
                    return false;
                }
                if (drawObject2.ObjectType != CommonEnums.eShape.Line)
                {
                    return false;
                }
                if (drawObject == drawObject2)
                {
                    return false;
                }
                if (AreLinesParallel(drawObject.ShapeParam as LineParameter, drawObject2.ShapeParam as LineParameter))
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("LINES_ARE_PARALLEL"), CommonFunction.GetUIMessage("ANGULAR_DIMENSION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    return false;
                }
                return true;
            }
            return false;
        }

        private bool method_11(IDrawObject idrawObject_4, IDrawObject idrawObject_5, IDrawObject idrawObject_6, IDrawObject idrawObject_7)
        {
            if (idrawObject_4 != null && idrawObject_6 != null)
            {
                IDrawObject drawObject = idrawObject_5 ?? idrawObject_4;
                IDrawObject drawObject2 = idrawObject_7 ?? idrawObject_6;
                if (drawObject.ObjectType != CommonEnums.eShape.Line)
                {
                    return false;
                }
                if (drawObject2.ObjectType != CommonEnums.eShape.Line)
                {
                    return false;
                }
                if (drawObject == drawObject2)
                {
                    return false;
                }
                if (AreLinesParallel(drawObject.ShapeParam as LineParameter, drawObject2.ShapeParam as LineParameter))
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("LINES_ARE_PARALLEL"), CommonFunction.GetUIMessage("ANGULAR_DIMENSION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    return false;
                }
                return true;
            }
            return false;
        }

        private static bool AreLinesParallel(LineParameter targetLineParameter1, LineParameter targetLineParameter2)
        {
            return Convert.ToInt32(targetLineParameter1.Angle) % 180 == Convert.ToInt32(targetLineParameter2.Angle) % 180;
        }

        private void method_12(UnitPoint unitPoint_4)
        {
            if (!method_10())
            {
                method_17();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            AngularDimensionParameter angularDimensionParameter = new(unitPoint_4, idrawObject_0, idrawObject_2, idrawObject_1, idrawObject_3);
            CompositeDimensionTool dimesion = AngularDimensionTool.GetDimesion(angularDimensionParameter);
            if (dimesion != null)
            {
                angularDimensionParameter.Step1point = Step1Point;
                angularDimensionParameter.Step2point = unitPoint_4;
                UnitPoint step3point = Step3Point = unitPoint_4;
                angularDimensionParameter.Step3point = step3point;
                CurrentCanvas.NewDrawingObject = dimesion;
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
            }
        }

        private CompositeDimensionTool? method_13(UnitPoint unitPoint_4)
        {
            CompositeDimensionTool dimesion = AngularDimensionTool.GetDimesion(new AngularDimensionParameter(unitPoint_4, idrawObject_0, idrawObject_2, idrawObject_1, idrawObject_3));
            return dimesion ?? null;
        }

        private bool method_14()
        {
            return method_11(idrawObject_0, idrawObject_2, idrawObject_1, idrawObject_3);
        }

        private void Method15(UnitPoint unitPoint_4)
        {
            if (CurrentCanvas.NewDrawingObject == null)
            {
                method_17();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            }
            else if (CurrentCanvas.NewDrawingObject is not CompositeDimensionTool dimensionToolV)
            {
                method_17();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            }
            else
            {
                dimensionToolV.UpdateDimensionTool(unitPoint_4);
            }
        }

        private void method_17()
        {
            idrawObject_2 = null;
            idrawObject_3 = null;
            idrawObject_0 = null;
            idrawObject_1 = null;
            Step1Point = UnitPoint.Null;
        }

        private bool UpdateLocalMemberIfParameterChanged(UnitPoint step1, UnitPoint step2, UnitPoint step3, DimensionInputParameter newParam)
        {
            UnitPoint step1Point = new(newParam.Xs, newParam.Ys);
            UnitPoint step2Point = new(newParam.Xe, newParam.Ye);
            UnitPoint step3Point = new(newParam.XLocationPoint, newParam.YLocationPoint);
            bool result = false;
            if (IsPointChanged(step1, step1Point))
            {
                IDrawObject? drawObject = null;
                IDrawObject drawingObjectToMeasure = GetDrawingObjectToMeasure(step1Point, CurrentCanvas);
                if (drawingObjectToMeasure != null && drawingObjectToMeasure.ObjectType != CommonEnums.eShape.Line)
                {
                    drawObject = GetChildDrawingObject(step1Point, drawingObjectToMeasure, CurrentCanvas);
                }
                idrawObject_0 = drawingObjectToMeasure;
                idrawObject_2 = drawObject;
                Step1Point = step1Point;
                result = true;
            }
            if (IsPointChanged(step2, step2Point))
            {
                IDrawObject? drawObject2 = null;
                IDrawObject drawingObjectToMeasure2 = GetDrawingObjectToMeasure(step2Point, CurrentCanvas);
                if (drawingObjectToMeasure2 != null && drawingObjectToMeasure2.ObjectType != CommonEnums.eShape.Line)
                {
                    drawObject2 = GetChildDrawingObject(step2Point, drawingObjectToMeasure2, CurrentCanvas);
                }
                idrawObject_1 = drawingObjectToMeasure2;
                idrawObject_3 = drawObject2;
                Step2Point = step2Point;
                result = true;
            }
            if (IsPointChanged(step3, step3Point))
            {
                Step3Point = step3Point;
                result = true;
            }
            return result;
        }

        public void ResetCommandAndData()
        {
            method_17();
            ResetData();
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

        public static void UpdateDimensionPointsOnly(CompositeDimensionTool dimensionToolV71, UnitPoint unitPoint4, UnitPoint unitPoint5, UnitPoint unitPoint6)
        {
            ArgumentNullException.ThrowIfNull(dimensionToolV71);
            AngularDimensionParameter? angularDimensionParameter = dimensionToolV71.ShapeParam as AngularDimensionParameter;
            angularDimensionParameter.Step1point = unitPoint4;
            angularDimensionParameter.Step2point = unitPoint5;
            angularDimensionParameter.Step3point = unitPoint6;
        }

        public void UpdateDimensionToolAndParameter()
        {
            LocalDimensionInputParameter = GetDataFromPropertyDialog();
            _ = UpdateLocalMemberIfParameterChanged(Step1Point, Step2Point, Step3Point, LocalDimensionInputParameter);
            if (method_14())
            {
                newDimensionTool = method_13(Step3Point);
                if (newDimensionTool != null)
                {
                    UpdateDimensionPointsOnly(newDimensionTool, Step1Point, Step2Point, Step3Point);
                    SetUpdatedParameter(newDimensionTool);
                }
            }
        }

        public override void UpdateRuntimeDimensionTool()
        {
            LocalDimensionInputParameter = GetDataFromPropertyDialog();
            if (UpdateLocalMemberIfParameterChanged(Step1Point, Step2Point, Step3Point, LocalDimensionInputParameter) && method_14())
            {
                newDimensionTool = method_13(Step3Point);
                if (newDimensionTool != null)
                {
                    CurrentCanvas.NewDrawingObject = newDimensionTool;
                }
            }
        }
    }
}
