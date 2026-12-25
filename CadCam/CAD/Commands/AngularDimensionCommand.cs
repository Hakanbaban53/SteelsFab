using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class AngularDimensionCommand : DimensionBaseCommand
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

        internal AngularDimensionCommand(bool bool_4, CompositeDimensionTool? dimensionToolV7_1, DrawingProperties form)
        {
            IsEditMode = bool_4;
            ExistingObject = dimensionToolV7_1;
            PropertyDialog = form;
            CaptureSnapPoint = true;
        }

        public override void Execute()
        {
            if (IsEditMode && ExistingObject is { ShapeParam: AngularDimensionParameter } existing)
            {
                CurrentCanvas.NewDrawingObject = existing.Clone();
                Method5(existing.ShapeParam);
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

        private void Method3(UnitPoint unitPoint_4, CommandEnums.CommandSenderType commandSenderType_0)
        {
            if (CanExecute())
            {
                switch (commandSenderType_0)
                {
                    case CommandEnums.CommandSenderType.MouseMove:
                        Method9(unitPoint_4);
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
                        idrawObject_0 = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                        if (idrawObject_0 != null && idrawObject_0.ObjectType != CommonEnums.EShape.Line)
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
                        if (idrawObject_1 != null && idrawObject_1.ObjectType != CommonEnums.EShape.Line)
                        {
                            idrawObject_3 = GetChildDrawingObject(unitPoint_4, idrawObject_1, CurrentCanvas);
                        }
                        if (idrawObject_1 != null)
                        {
                            Method_12(unitPoint_4);
                        }
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        CompleteDimensionTool(CurrentCanvas);
                        Method17();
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
                        Method6(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        Method7(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        Method8(unitPoint_4);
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

        private void Method5(IShapeParameter parameter)
        {
            if (parameter is AngularDimensionParameter dimension)
            {
                DimensionInputParameter input = new(dimension);
                LocalDimensionInputParameter = input;
                SetLocalMembers(input);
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
            if (idrawObject_0 != null && idrawObject_0.ObjectType != CommonEnums.EShape.Line)
            {
                idrawObject_2 = GetChildDrawingObject(step1Point, idrawObject_0, CurrentCanvas);
            }
            idrawObject_1 = GetDrawingObjectToMeasure(step2Point, CurrentCanvas);
            if (idrawObject_1 != null && idrawObject_1.ObjectType != CommonEnums.EShape.Line)
            {
                idrawObject_3 = GetChildDrawingObject(step2Point, idrawObject_1, CurrentCanvas);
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

                IDrawObject? idrawObject_ = null;
                IDrawObject? drawingObjectToMeasure = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                if (drawingObjectToMeasure != null && drawingObjectToMeasure.ObjectType != CommonEnums.EShape.Line)
                {
                    idrawObject_ = GetChildDrawingObject(unitPoint_4, drawingObjectToMeasure, CurrentCanvas);
                }
                if (drawingObjectToMeasure != null && Method11(drawingObjectToMeasure, idrawObject_, idrawObject_1, idrawObject_3) && PropertyDialog != null)
                {
                    Step1Point = unitPoint_4;
                    Step2Point = new UnitPoint(LocalDimensionInputParameter.Xe, LocalDimensionInputParameter.Ye);
                    Step3Point = new UnitPoint(LocalDimensionInputParameter.XLocationPoint, LocalDimensionInputParameter.YLocationPoint);
                    idrawObject_0 = drawingObjectToMeasure;
                    idrawObject_2 = idrawObject_;
                    LocalDimensionInputParameter.Xs = unitPoint_4.XWhole;
                    LocalDimensionInputParameter.Ys = unitPoint_4.YWhole;
                    if (Method13(Step3Point) is CompositeDimensionTool dimension)
                    {
                        CurrentCanvas.NewDrawingObject = dimension;
                    }
                    if (ShowPropertyDialog())
                    {
                        PropertyDialog?.UpdateAllSelectedItems();
                        ResetCommandAndData();
                    }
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

                IDrawObject? idrawObject_ = null;
                IDrawObject? drawingObjectToMeasure = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
                if (drawingObjectToMeasure != null && drawingObjectToMeasure.ObjectType != CommonEnums.EShape.Line)
                {
                    idrawObject_ = GetChildDrawingObject(unitPoint_4, drawingObjectToMeasure, CurrentCanvas);
                }
                if (drawingObjectToMeasure != null && Method11(drawingObjectToMeasure, idrawObject_, idrawObject_0, idrawObject_2) && PropertyDialog != null)
                {
                    Step1Point = new UnitPoint(LocalDimensionInputParameter.Xs, LocalDimensionInputParameter.Ys);
                    Step2Point = unitPoint_4;
                    Step3Point = new UnitPoint(LocalDimensionInputParameter.XLocationPoint, LocalDimensionInputParameter.YLocationPoint);
                    idrawObject_1 = drawingObjectToMeasure;
                    idrawObject_3 = idrawObject_;
                    LocalDimensionInputParameter.Xe = unitPoint_4.XWhole;
                    LocalDimensionInputParameter.Ye = unitPoint_4.YWhole;
                    if (Method13(Step3Point) is CompositeDimensionTool dimension)
                    {
                        CurrentCanvas.NewDrawingObject = dimension;
                    }
                    if (ShowPropertyDialog())
                    {
                        PropertyDialog?.UpdateAllSelectedItems();
                        ResetCommandAndData();
                    }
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
            try
            {
                if (PropertyDialog != null)
                {
                    if (!TryReadDimensionInput())
                    {
                        return;
                    }

                    LocalDimensionInputParameter.XLocationPoint = unitPoint_4.XWhole;
                    LocalDimensionInputParameter.YLocationPoint = unitPoint_4.YWhole;
                    Step3Point = unitPoint_4;
                    Step1Point = new UnitPoint(LocalDimensionInputParameter.Xs, LocalDimensionInputParameter.Ys);
                    Step2Point = new UnitPoint(LocalDimensionInputParameter.Xe, LocalDimensionInputParameter.Ye);
                    if (ShowPropertyDialog())
                    {
                        PropertyDialog?.UpdateAllSelectedItems();
                        ResetCommandAndData();
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                ResetCommandAndData();
            }
        }

        private void Method9(UnitPoint unitPoint_4)
        {
            if (!IsEditMode)
            {
                if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
                {
                    Method15(unitPoint_4);
                }
            }
            else if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool dimension && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
            {
                dimension.UpdateDimensionTool(unitPoint_4);
            }
            Step3Point = unitPoint_4;
        }

        private bool Method10()
        {
            return Method11(idrawObject_0, idrawObject_2, idrawObject_1, idrawObject_3);
        }

        private bool Method11(IDrawObject? firstOwner, IDrawObject? firstChild, IDrawObject? secondOwner, IDrawObject? secondChild)
        {
            IDrawObject? firstEdge = firstChild ?? firstOwner;
            IDrawObject? secondEdge = secondChild ?? secondOwner;
            if (firstOwner is null || secondOwner is null || firstEdge == secondEdge ||
                firstEdge is not { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter firstLine } ||
                secondEdge is not { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter secondLine })
            {
                return false;
            }
            if (AreLinesParallel(firstLine, secondLine))
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("LINES_ARE_PARALLEL"), CommonFunction.GetUIMessage("ANGULAR_DIMENSION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private static bool AreLinesParallel(LineParameter targetLineParameter1, LineParameter targetLineParameter2)
        {
            return Convert.ToInt32(targetLineParameter1.Angle) % 180 == Convert.ToInt32(targetLineParameter2.Angle) % 180;
        }

        private void Method_12(UnitPoint unitPoint_4)
        {
            if (idrawObject_0 is not IDrawObject firstOwner || idrawObject_1 is not IDrawObject secondOwner || !Method10())
            {
                Method17();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            AngularDimensionParameter angularDimensionParameter = new(unitPoint_4, firstOwner, idrawObject_2, secondOwner, idrawObject_3);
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

        private CompositeDimensionTool? Method13(UnitPoint unitPoint_4)
        {
            return idrawObject_0 is IDrawObject firstOwner && idrawObject_1 is IDrawObject secondOwner
                ? AngularDimensionTool.GetDimesion(new AngularDimensionParameter(unitPoint_4, firstOwner, idrawObject_2, secondOwner, idrawObject_3))
                : null;
        }

        private bool Method14()
        {
            return Method11(idrawObject_0, idrawObject_2, idrawObject_1, idrawObject_3);
        }

        private void Method15(UnitPoint unitPoint_4)
        {
            if (CurrentCanvas.NewDrawingObject == null)
            {
                Method17();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            }
            else if (CurrentCanvas.NewDrawingObject is not CompositeDimensionTool dimensionToolV)
            {
                Method17();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            }
            else
            {
                dimensionToolV.UpdateDimensionTool(unitPoint_4);
            }
        }

        private void Method17()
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
                IDrawObject? drawingObjectToMeasure = GetDrawingObjectToMeasure(step1Point, CurrentCanvas);
                if (drawingObjectToMeasure != null && drawingObjectToMeasure.ObjectType != CommonEnums.EShape.Line)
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
                IDrawObject? drawingObjectToMeasure2 = GetDrawingObjectToMeasure(step2Point, CurrentCanvas);
                if (drawingObjectToMeasure2 != null && drawingObjectToMeasure2.ObjectType != CommonEnums.EShape.Line)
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
            Method17();
            ResetData();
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

        public static void UpdateDimensionPointsOnly(CompositeDimensionTool dimensionToolV71, UnitPoint unitPoint4, UnitPoint unitPoint5, UnitPoint unitPoint6)
        {
            ArgumentNullException.ThrowIfNull(dimensionToolV71);
            AngularDimensionParameter angularDimensionParameter = (AngularDimensionParameter)dimensionToolV71.ShapeParam;
            angularDimensionParameter.Step1point = unitPoint4;
            angularDimensionParameter.Step2point = unitPoint5;
            angularDimensionParameter.Step3point = unitPoint6;
        }

        public void UpdateDimensionToolAndParameter()
        {
            if (!TryReadDimensionInput())
            {
                return;
            }

            _ = UpdateLocalMemberIfParameterChanged(Step1Point, Step2Point, Step3Point, LocalDimensionInputParameter);
            if (Method14())
            {
                NewDimensionTool = Method13(Step3Point);
                if (NewDimensionTool != null)
                {
                    UpdateDimensionPointsOnly(NewDimensionTool, Step1Point, Step2Point, Step3Point);
                    SetUpdatedParameter(NewDimensionTool);
                }
            }
        }

        public override void UpdateRuntimeDimensionTool()
        {
            if (!TryReadDimensionInput())
            {
                return;
            }

            if (UpdateLocalMemberIfParameterChanged(Step1Point, Step2Point, Step3Point, LocalDimensionInputParameter) && Method14())
            {
                NewDimensionTool = Method13(Step3Point);
                if (NewDimensionTool != null)
                {
                    CurrentCanvas.NewDrawingObject = NewDimensionTool;
                }
            }
        }
    }
}
