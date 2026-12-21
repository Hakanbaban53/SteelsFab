using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.Command
{
    public class LinearDimensionCommand : DimensionBaseCommand
    {
        private class Class981
        {
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [field: CompilerGenerated]
            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public IDrawObject IDrawObject_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public UnitPoint Point
            {
                [CompilerGenerated]
                get => unitPoint_0; [CompilerGenerated]
                set => unitPoint_0 = value;
            }
        }

        private Class981? class981_0;

        private Class981? class981_1;

        private UnitPoint unitPoint_1;

        private UnitPoint unitPoint_2;

        private UnitPoint unitPoint_3;

        private bool bool_4;

        public LinearDimensionCommand()
        {
            bool_4 = true;
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        internal LinearDimensionCommand(bool bool_5, CompositeDimensionTool dimensionToolV7_1, DrawingProperties form)
        {
            IsEditMode = bool_5;
            ExistingObject = dimensionToolV7_1;
            propertyDialog = form;
            CaptureSnapPoint = true;
            bool_4 = true;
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

        public override void Execute()
        {
            if (IsEditMode)
            {
                CurrentCanvas.NewDrawingObject = ExistingObject.Clone();
                method_13();
            }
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
                    string_ = string.Empty;
                    empty = string.Empty;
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
                        method_5(unitPoint_4);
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
                        if (method_6(unitPoint_4, CommandEnums.CommandStatusExtended.Step1))
                        {
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        }
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        if (method_6(unitPoint_4, CommandEnums.CommandStatusExtended.Step2))
                        {
                            method_7(unitPoint_4);
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                        }
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        CompleteDimensionTool(CurrentCanvas);
                        method_12();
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
                        method_14(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        Method15(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step3:
                        method_16(unitPoint_4);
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
            if (!IsEditMode)
            {
                if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
                {
                    method_9(unitPoint_4);
                }
            }
            else if (CurrentCanvas.NewDrawingObject != null && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
            {
                method_10(unitPoint_4);
            }
            unitPoint_3 = unitPoint_4;
        }

        private bool method_6(UnitPoint unitPoint_4, CommandEnums.CommandStatusExtended commandStatusExtended_1)
        {
            IDrawObject drawingObjectToMeasure = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
            IDrawObject childDrawingObject = GetChildDrawingObject(unitPoint_4, drawingObjectToMeasure, CurrentCanvas);
            UnitPoint point = ShapeHelper.Smethod92(childDrawingObject ?? drawingObjectToMeasure, unitPoint_4, 0.0);
            if (point.IsNullOrEmpty())
            {
                point = unitPoint_4;
            }
            Class981 @class = new()
            {
                IDrawObject_0 = drawingObjectToMeasure,
                IDrawObject_1 = childDrawingObject,
                Point = point
            };
            Class981 class2 = @class;
            switch (commandStatusExtended_1)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    class981_0 = class2;
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    class981_1 = class2;
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            return true;
        }

        private void method_7(UnitPoint unitPoint_4)
        {
            if (class981_0 != null && class981_1 != null)
            {
                if (class981_0.Point.YWhole > class981_1.Point.YWhole)
                {
                    (class981_1, class981_0) = (class981_0, class981_1);
                }
                unitPoint_1 = class981_0.Point;
                unitPoint_2 = class981_1.Point;
                CommonEnums.DimensionType dimensionType_ = CommonEnums.DimensionType.Horizontal;
                if (unitPoint_1.X.EqualsInPrecision4(unitPoint_2.X))
                {
                    bool_4 = false;
                    dimensionType_ = CommonEnums.DimensionType.Vertical;
                }
                else if (unitPoint_1.Y.EqualsInPrecision4(unitPoint_2.Y))
                {
                    bool_4 = false;
                    dimensionType_ = CommonEnums.DimensionType.Horizontal;
                }
                method_8(dimensionType_, unitPoint_4);
            }
        }

        private void method_8(CommonEnums.DimensionType dimensionType_0, UnitPoint unitPoint_4)
        {
            CompositeDimensionTool? dimensionToolV = null;
            switch (dimensionType_0)
            {
                case CommonEnums.DimensionType.Horizontal:
                    {
                        HorizontalDimensionParameter horizontalDimensionParameter = new(unitPoint_4, unitPoint_1, unitPoint_2, class981_0.IDrawObject_0, class981_1.IDrawObject_0)
                        {
                            Step1point = unitPoint_1,
                            Step2point = unitPoint_2,
                            Step3point = unitPoint_4
                        };
                        dimensionToolV = HorizontalDimensionTool.GetDimesion(horizontalDimensionParameter);
                        break;
                    }
                case CommonEnums.DimensionType.Vertical:
                    {
                        VerticalDimensionParameter verticalDimensionParameter = new(unitPoint_4, unitPoint_1, unitPoint_2, class981_0.IDrawObject_0, class981_1.IDrawObject_0)
                        {
                            Step1point = unitPoint_1,
                            Step2point = unitPoint_2,
                            Step3point = unitPoint_4
                        };
                        dimensionToolV = VerticalDimensionTool.GetDimesion(verticalDimensionParameter);
                        break;
                    }
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Align:
                case CommonEnums.DimensionType.Angular:
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            if (dimensionToolV != null)
            {
                CurrentCanvas.NewDrawingObject = dimensionToolV;
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
            }
        }

        private void method_9(UnitPoint unitPoint_4)
        {
            if (CurrentCanvas.NewDrawingObject == null)
            {
                method_12();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            if (CurrentCanvas.NewDrawingObject is not CompositeDimensionTool { DimensionType: var dimensionType } dimensionToolV)
            {
                method_12();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            CommonEnums.DimensionType dimensionType2 = method_11(dimensionType, unitPoint_4, unitPoint_1, unitPoint_2);
            if (dimensionType == dimensionType2)
            {
                dimensionToolV.UpdateDimensionTool(unitPoint_4);
            }
            else
            {
                method_8(dimensionType2, unitPoint_4);
            }
        }

        private void method_10(UnitPoint unitPoint_4)
        {
            if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool { DimensionType: var dimensionType } dimensionToolV)
            {
                CommonEnums.DimensionType dimensionType2 = method_11(dimensionType, unitPoint_4, unitPoint_1, unitPoint_2);
                if (dimensionType == dimensionType2)
                {
                    dimensionToolV.UpdateDimensionTool(unitPoint_4);
                    return;
                }
                CompositeDimensionTool newDrawingObject = Method20(dimensionType2, unitPoint_4);
                CurrentCanvas.NewDrawingObject = newDrawingObject;
                newDimensionTool = newDrawingObject;
            }
        }

        private CommonEnums.DimensionType method_11(CommonEnums.DimensionType dimensionType_0, UnitPoint unitPoint_4, UnitPoint unitPoint_5, UnitPoint unitPoint_6)
        {
            if (!bool_4)
            {
                return dimensionType_0;
            }
            bool flag;
            if (!(flag = unitPoint_4.X.GreaterThanInP4(unitPoint_5.X) && unitPoint_4.X.LessThanInP4(unitPoint_6.X)))
            {
                flag = unitPoint_4.X.GreaterThanInP4(unitPoint_6.X) && unitPoint_4.X.LessThanInP4(unitPoint_5.X);
            }
            bool flag2;
            if (!(flag2 = unitPoint_4.Y.GreaterThanInP4(unitPoint_5.Y) && unitPoint_4.Y.LessThanInP4(unitPoint_6.Y)))
            {
                flag2 = unitPoint_4.Y.GreaterThanInP4(unitPoint_6.Y) && unitPoint_4.Y.LessThanInP4(unitPoint_5.Y);
            }
            return dimensionType_0 == CommonEnums.DimensionType.Horizontal && flag
                ? CommonEnums.DimensionType.Horizontal
                : dimensionType_0 == CommonEnums.DimensionType.Vertical && flag2
                ? CommonEnums.DimensionType.Vertical
                : flag ? CommonEnums.DimensionType.Horizontal : CommonEnums.DimensionType.Vertical;
        }

        private void method_12()
        {
            class981_0 = null;
            class981_1 = null;
            unitPoint_1 = UnitPoint.Empty;
            unitPoint_2 = UnitPoint.Empty;
            unitPoint_3 = UnitPoint.Empty;
            bool_4 = true;
        }

        private void method_13()
        {
            try
            {
                LocalDimensionInputParameter = ExistingObject.ShapeParam is HorizontalDimensionParameter
                    ? new DimensionInputParameter(ExistingObject.ShapeParam as HorizontalDimensionParameter)
                    : new DimensionInputParameter(ExistingObject.ShapeParam as VerticalDimensionParameter);
                SetLocalMembers(LocalDimensionInputParameter);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private void method_14(UnitPoint unitPoint_4)
        {
            try
            {
                LocalDimensionInputParameter = GetDataFromPropertyDialog();
                if (propertyDialog != null)
                {
                    unitPoint_1 = unitPoint_4;
                    unitPoint_2 = new UnitPoint(LocalDimensionInputParameter.Xe, LocalDimensionInputParameter.Ye);
                    unitPoint_3 = new UnitPoint(LocalDimensionInputParameter.XLocationPoint, LocalDimensionInputParameter.YLocationPoint);
                    class981_0 = method_17(unitPoint_1);
                    LocalDimensionInputParameter.Xs = unitPoint_4.XWhole;
                    LocalDimensionInputParameter.Ys = unitPoint_4.YWhole;
                    newDimensionTool = Method19(unitPoint_3);
                    if (newDimensionTool != null)
                    {
                        CurrentCanvas.NewDrawingObject = newDimensionTool;
                    }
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

        private void Method15(UnitPoint unitPoint_4)
        {
            try
            {
                LocalDimensionInputParameter = GetDataFromPropertyDialog();
                if (propertyDialog != null)
                {
                    unitPoint_1 = new UnitPoint(LocalDimensionInputParameter.Xs, LocalDimensionInputParameter.Ys);
                    unitPoint_2 = unitPoint_4;
                    unitPoint_3 = new UnitPoint(LocalDimensionInputParameter.XLocationPoint, LocalDimensionInputParameter.YLocationPoint);
                    class981_1 = method_17(unitPoint_2);
                    LocalDimensionInputParameter.Xe = unitPoint_4.XWhole;
                    LocalDimensionInputParameter.Ye = unitPoint_4.YWhole;
                    newDimensionTool = Method19(unitPoint_3);
                    if (newDimensionTool != null)
                    {
                        CurrentCanvas.NewDrawingObject = newDimensionTool;
                    }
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

        private void method_16(UnitPoint unitPoint_4)
        {
            try
            {
                if (propertyDialog != null)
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
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                ResetCommandAndData();
            }
        }

        private void SetLocalMembers(DimensionInputParameter dimensionInputParam)
        {
            UnitPoint unitPoint = new(dimensionInputParam.Xs, dimensionInputParam.Ys);
            UnitPoint unitPoint2 = new(dimensionInputParam.Xe, dimensionInputParam.Ye);
            UnitPoint unitPoint3 = new(dimensionInputParam.XLocationPoint, dimensionInputParam.YLocationPoint);
            unitPoint_1 = unitPoint;
            unitPoint_2 = unitPoint2;
            unitPoint_3 = unitPoint3;
            class981_0 = method_17(unitPoint_1);
            class981_1 = method_17(unitPoint_2);
        }

        private Class981 method_17(UnitPoint unitPoint_4)
        {
            IDrawObject drawingObjectToMeasure = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
            IDrawObject childDrawingObject = GetChildDrawingObject(unitPoint_4, drawingObjectToMeasure, CurrentCanvas);
            UnitPoint point = ShapeHelper.Smethod92(childDrawingObject ?? drawingObjectToMeasure, unitPoint_4, 0.0);
            if (point.IsNullOrEmpty())
            {
                point = unitPoint_4;
            }
            Class981 @class = new()
            {
                IDrawObject_0 = drawingObjectToMeasure,
                IDrawObject_1 = childDrawingObject,
                Point = point
            };
            return @class;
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

        private bool UpdateLocalMemberIfParameterChanged(UnitPoint step1, UnitPoint step2, UnitPoint step3, DimensionInputParameter newParam)
        {
            UnitPoint unitPoint_ = new(newParam.Xs, newParam.Ys);
            UnitPoint unitPoint_2 = new(newParam.Xe, newParam.Ye);
            UnitPoint unitPoint = new(newParam.XLocationPoint, newParam.YLocationPoint);
            bool result = false;
            if (IsPointChanged(step1, unitPoint_))
            {
                class981_0 = method_17(unitPoint_);
                unitPoint_1 = unitPoint_;
                result = true;
            }
            if (IsPointChanged(step2, unitPoint_2))
            {
                class981_1 = method_17(unitPoint_2);
                this.unitPoint_2 = unitPoint_2;
                result = true;
            }
            if (IsPointChanged(step3, unitPoint))
            {
                unitPoint_3 = unitPoint;
                result = true;
            }
            return result;
        }

        private static void method_18(CompositeDimensionTool dimensionToolV7_1, UnitPoint unitPoint_4, UnitPoint unitPoint_5, UnitPoint unitPoint_6)
        {
            if (dimensionToolV7_1.ShapeParam is HorizontalDimensionParameter)
            {
                HorizontalDimensionParameter? horizontalDimensionParameter = dimensionToolV7_1.ShapeParam as HorizontalDimensionParameter;
                horizontalDimensionParameter.Step1point = unitPoint_4;
                horizontalDimensionParameter.Step2point = unitPoint_5;
                horizontalDimensionParameter.Step3point = unitPoint_6;
            }
            else if (dimensionToolV7_1.ShapeParam is VerticalDimensionParameter)
            {
                VerticalDimensionParameter? verticalDimensionParameter = dimensionToolV7_1.ShapeParam as VerticalDimensionParameter;
                verticalDimensionParameter.Step1point = unitPoint_4;
                verticalDimensionParameter.Step2point = unitPoint_5;
                verticalDimensionParameter.Step3point = unitPoint_6;
            }
        }

        private CompositeDimensionTool? Method19(UnitPoint unitPoint_4)
        {
            if (class981_0 != null && class981_1 != null)
            {
                if (class981_0.Point.YWhole > class981_1.Point.YWhole)
                {
                    (class981_1, class981_0) = (class981_0, class981_1);
                }
                unitPoint_1 = class981_0.Point;
                unitPoint_2 = class981_1.Point;
                CommonEnums.DimensionType dimensionType = ExistingObject.DimensionType;
                CommonEnums.DimensionType dimensionType_ = method_11(dimensionType, unitPoint_4, unitPoint_1, unitPoint_2);
                return Method20(dimensionType_, unitPoint_4);
            }
            return null;
        }

        private CompositeDimensionTool Method20(CommonEnums.DimensionType dimensionType_0, UnitPoint unitPoint_4)
        {
            CompositeDimensionTool? result = null;
            switch (dimensionType_0)
            {
                case CommonEnums.DimensionType.Horizontal:
                    result = HorizontalDimensionTool.GetDimesion(new HorizontalDimensionParameter(unitPoint_4, unitPoint_1, unitPoint_2, class981_0.IDrawObject_0, class981_1.IDrawObject_0));
                    break;
                case CommonEnums.DimensionType.Vertical:
                    result = VerticalDimensionTool.GetDimesion(new VerticalDimensionParameter(unitPoint_4, unitPoint_1, unitPoint_2, class981_0.IDrawObject_0, class981_1.IDrawObject_0));
                    break;
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Align:
                case CommonEnums.DimensionType.Angular:
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            return result;
        }

        public void UpdateDimensionToolAndParameter()
        {
            LocalDimensionInputParameter = GetDataFromPropertyDialog();
            if (UpdateLocalMemberIfParameterChanged(unitPoint_1, unitPoint_2, unitPoint_3, LocalDimensionInputParameter))
            {
                newDimensionTool = Method19(unitPoint_3);
            }
            if (newDimensionTool != null)
            {
                CurrentCanvas.NewDrawingObject = newDimensionTool;
                method_18(newDimensionTool, unitPoint_1, unitPoint_2, unitPoint_3);
                if (LocalDimensionInputParameter.DimensionType != newDimensionTool.DimensionType)
                {
                    LocalDimensionInputParameter.DimensionType = newDimensionTool.DimensionType;
                }
                SetUpdatedParameter(newDimensionTool);
            }
            else if (CurrentCanvas.NewDrawingObject != null)
            {
                SetUpdatedParameter(CurrentCanvas.NewDrawingObject as CompositeDimensionTool);
            }
        }

        public override void UpdateRuntimeDimensionTool()
        {
            LocalDimensionInputParameter = GetDataFromPropertyDialog();
            if (UpdateLocalMemberIfParameterChanged(unitPoint_1, unitPoint_2, unitPoint_3, LocalDimensionInputParameter))
            {
                newDimensionTool = Method19(unitPoint_3);
                if (newDimensionTool != null)
                {
                    CurrentCanvas.NewDrawingObject = newDimensionTool;
                }
            }
        }
    }
}
