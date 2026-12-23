using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    public class SmartDimensionCommand : DimensionBaseCommand
    {
        private IDrawObject? idrawObject_0;

        private IDrawObject? idrawObject_1;

        private UnitPoint unitPoint_1;

        private UnitPoint unitPoint_2;

        private UnitPoint unitPoint_3;

        private bool bool_4;

        public SmartDimensionCommand()
        {
            bool_4 = true;
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        internal SmartDimensionCommand(bool bool_5, CompositeDimensionTool? dimensionToolV7_1, DrawingProperties form)
        {
            IsEditMode = bool_5;
            ExistingObject = dimensionToolV7_1;
            PropertyDialog = form;
            CaptureSnapPoint = true;
            bool_4 = false;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            Method3(mousePoint, commandSenderType);
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            Method3(mousePoint, commandSenderType);
        }

        public override void Execute()
        {
            if (IsEditMode && ExistingObject is { ShapeParam: DiameterDimensionParameter or RadiusDimensionParameter } existing)
            {
                CurrentCanvas.NewDrawingObject = existing.Clone();
                Method18(existing.ShapeParam);
            }
        }

        public override void Cancel()
        {
            CancelDimensionCommand(CommandEnums.CommandStatusExtended.Step2);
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
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_OBJECT");
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    string_ = string.Empty;
                    empty = string.Empty;
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step2:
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
                        Method5(unitPoint_4);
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
                        Method6(unitPoint_4);
                        break;
                    case CommandEnums.CommandStatusExtended.Step2:
                        CompleteDimensionTool(CurrentCanvas);
                        Method17();
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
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
            }
            else
            {
                CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
                if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
                {
                    Method19(unitPoint_4);
                }
            }
        }

        private void Method5(UnitPoint unitPoint_4)
        {
            if (!IsEditMode)
            {
                if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
                {
                    Method_12(unitPoint_4);
                }
            }
            else if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool dimension && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                dimension.UpdateDimensionTool(unitPoint_4);
                unitPoint_3 = unitPoint_4;
            }
        }

        private void Method6(UnitPoint unitPoint_4)
        {
            IDrawObject? drawingObjectToMeasure = GetDrawingObjectToMeasure(unitPoint_4, CurrentCanvas);
            if (Method15(drawingObjectToMeasure))
            {
                IDrawObject? childDrawingObject = GetChildDrawingObject(unitPoint_4, drawingObjectToMeasure, CurrentCanvas);
                if (drawingObjectToMeasure.ObjectType == CommonEnums.eShape.CAMShape)
                {
                    Method7(unitPoint_4, drawingObjectToMeasure, childDrawingObject);
                }
                else
                {
                    Method8(unitPoint_4, drawingObjectToMeasure, childDrawingObject);
                }
            }
        }

        private void Method7(UnitPoint unitPoint_4, IDrawObject idrawObject_2, IDrawObject? idrawObject_3)
        {
            if (idrawObject_3 == null)
            {
                return;
            }
            switch (idrawObject_3.ObjectType)
            {
                case CommonEnums.eShape.Circle:
                    Method11(unitPoint_4, idrawObject_2, idrawObject_3);
                    break;
                case CommonEnums.eShape.Line:
                case CommonEnums.eShape.Rectangle:
                case CommonEnums.eShape.PolyLine:
                case CommonEnums.eShape.Polygon:
                    {
                        idrawObject_0 = idrawObject_2;
                        idrawObject_1 = idrawObject_3;
                        unitPoint_1 = ShapeHelper.GetStartPoint(idrawObject_1);
                        unitPoint_2 = ShapeHelper.GetEndPoint(idrawObject_1);
                        Method16(ref unitPoint_1, ref unitPoint_2);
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
                        Method9(dimensionType_, unitPoint_4, idrawObject_2, idrawObject_3);
                        break;
                    }
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Arc2:
                case CommonEnums.eShape.Arc3:
                case CommonEnums.eShape.Curve:
                    Method10(unitPoint_4, idrawObject_2, idrawObject_3);
                    break;
                case CommonEnums.eShape.Ellipse or CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                    CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                    CommonEnums.eShape.CuttingTool or CommonEnums.eShape.BezierCurve or
                    CommonEnums.eShape.PolyBezierCurve or CommonEnums.eShape.Remnant or
                    CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or CommonEnums.eShape.Spline or
                    CommonEnums.eShape.MText or CommonEnums.eShape.RectangleUsingHeightWidth or
                    CommonEnums.eShape.RectangleUsingStartPointEndPoint or CommonEnums.eShape.LineUsingInputDialog or
                    CommonEnums.eShape.CircleUsingInputDialog or CommonEnums.eShape.PolygonUsingInputDialog or
                    CommonEnums.eShape.EllipseUsingInputDialog or CommonEnums.eShape.ErrorTool or
                    CommonEnums.eShape.Point or CommonEnums.eShape.Oval or CommonEnums.eShape.RadiusSlot or
                    CommonEnums.eShape.CommonCutGuide or CommonEnums.eShape.CommonCutLeadGuide or
                    CommonEnums.eShape.CommonCutLeadDirectionGuide or CommonEnums.eShape.JoinTool or
                    CommonEnums.eShape.Square or CommonEnums.eShape.EquilateralTriangle or
                    CommonEnums.eShape.Triangle or CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                    CommonEnums.eShape.TextMark:
                default:
                    break;
            }
        }

        private void Method8(UnitPoint unitPoint_4, IDrawObject idrawObject_2, IDrawObject? idrawObject_3)
        {
            IDrawObject drawObject = idrawObject_3 ?? idrawObject_2;
            idrawObject_0 = idrawObject_2;
            idrawObject_1 = idrawObject_3;
            switch (drawObject.ObjectType)
            {
                case CommonEnums.eShape.Circle:
                    Method11(unitPoint_4, idrawObject_2, idrawObject_3);
                    break;
                case CommonEnums.eShape.Line:
                case CommonEnums.eShape.Rectangle:
                case CommonEnums.eShape.PolyLine:
                case CommonEnums.eShape.Polygon:
                    {
                        unitPoint_1 = ShapeHelper.GetStartPoint(drawObject);
                        unitPoint_2 = ShapeHelper.GetEndPoint(drawObject);
                        Method16(ref unitPoint_1, ref unitPoint_2);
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
                        Method9(dimensionType_, unitPoint_4, idrawObject_2, idrawObject_3);
                        break;
                    }
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Arc2:
                case CommonEnums.eShape.Arc3:
                case CommonEnums.eShape.Curve:
                    Method10(unitPoint_4, idrawObject_2, idrawObject_3);
                    break;
                case CommonEnums.eShape.Ellipse or CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                    CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                    CommonEnums.eShape.CuttingTool or CommonEnums.eShape.BezierCurve or
                    CommonEnums.eShape.PolyBezierCurve or CommonEnums.eShape.Remnant or
                    CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or CommonEnums.eShape.Spline or
                    CommonEnums.eShape.MText or CommonEnums.eShape.RectangleUsingHeightWidth or
                    CommonEnums.eShape.RectangleUsingStartPointEndPoint or CommonEnums.eShape.LineUsingInputDialog or
                    CommonEnums.eShape.CircleUsingInputDialog or CommonEnums.eShape.PolygonUsingInputDialog or
                    CommonEnums.eShape.EllipseUsingInputDialog or CommonEnums.eShape.ErrorTool or
                    CommonEnums.eShape.Point or CommonEnums.eShape.Oval or CommonEnums.eShape.RadiusSlot or
                    CommonEnums.eShape.CommonCutGuide or CommonEnums.eShape.CommonCutLeadGuide or
                    CommonEnums.eShape.CommonCutLeadDirectionGuide or CommonEnums.eShape.JoinTool or
                    CommonEnums.eShape.Square or CommonEnums.eShape.EquilateralTriangle or
                    CommonEnums.eShape.Triangle or CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                    CommonEnums.eShape.TextMark:
                default:
                    break;
            }
        }

        private void Method9(CommonEnums.DimensionType dimensionType_0, UnitPoint unitPoint_4, IDrawObject? idrawObject_2, IDrawObject? idrawObject_3)
        {
            if (idrawObject_2 is null)
            {
                return;
            }
            CompositeDimensionTool? dimensionToolV = null;
            switch (dimensionType_0)
            {
                case CommonEnums.DimensionType.Horizontal:
                    {
                        HorizontalDimensionParameter horizontalDimensionParameter = new(unitPoint_4, idrawObject_2, idrawObject_3)
                        {
                            Step1point = unitPoint_1,
                            Step2point = unitPoint_2
                        };
                        dimensionToolV = HorizontalDimensionTool.GetDimesion(horizontalDimensionParameter);
                        break;
                    }
                case CommonEnums.DimensionType.Vertical:
                    {
                        VerticalDimensionParameter verticalDimensionParameter = new(unitPoint_4, idrawObject_2, idrawObject_3)
                        {
                            Step1point = unitPoint_1,
                            Step2point = unitPoint_2,
                            Step3point = unitPoint_4
                        };
                        dimensionToolV = VerticalDimensionTool.GetDimesion(verticalDimensionParameter);
                        break;
                    }
                case CommonEnums.DimensionType.Align:
                    {
                        AlignDimensionParameter alignDimensionParameter = new(unitPoint_4, idrawObject_2, idrawObject_3)
                        {
                            Step1point = unitPoint_1,
                            Step2point = unitPoint_2,
                            Step3point = unitPoint_4
                        };
                        dimensionToolV = AlignDimensionTool.GetDimesion(alignDimensionParameter);
                        break;
                    }
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Angular:
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            if (dimensionToolV != null)
            {
                CurrentCanvas.NewDrawingObject = dimensionToolV;
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
            }
        }

        private void Method10(UnitPoint unitPoint_4, IDrawObject idrawObject_2, IDrawObject? idrawObject_3 = null)
        {
            RadiusDimensionParameter radiusDimensionParameter = new(unitPoint_4, idrawObject_2, idrawObject_3)
            {
                Step1point = unitPoint_4,
                Step3point = unitPoint_4
            };
            CompositeDimensionTool dimesion = RadiusDimensionTool.GetDimesion(radiusDimensionParameter);
            if (dimesion != null)
            {
                CurrentCanvas.NewDrawingObject = dimesion;
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
            }
        }

        private void Method11(UnitPoint unitPoint_4, IDrawObject idrawObject_2, IDrawObject? idrawObject_3 = null)
        {
            DiameterDimensionParameter diameterDimensionParameter = new(unitPoint_4, idrawObject_2, idrawObject_3);
            CompositeDimensionTool dimesion = DiameterDimensionTool.GetDimesion(diameterDimensionParameter);
            diameterDimensionParameter.Step3point = unitPoint_4;
            if (dimesion != null)
            {
                CurrentCanvas.NewDrawingObject = dimesion;
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
            }
        }

        private void Method_12(UnitPoint unitPoint_4)
        {
            if (CurrentCanvas.NewDrawingObject == null)
            {
                Method17();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            if (CurrentCanvas.NewDrawingObject is not CompositeDimensionTool { DimensionType: var dimensionType } dimensionToolV)
            {
                Method17();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            CommonEnums.DimensionType dimensionType2 = Method13(dimensionType, unitPoint_4, unitPoint_1, unitPoint_2);
            if (dimensionType == dimensionType2)
            {
                dimensionToolV.UpdateDimensionTool(unitPoint_4);
            }
            else
            {
                Method9(dimensionType2, unitPoint_4, idrawObject_0, idrawObject_1);
            }
        }

        private CommonEnums.DimensionType Method13(CommonEnums.DimensionType dimensionType_0, UnitPoint unitPoint_4, UnitPoint unitPoint_5, UnitPoint unitPoint_6)
        {
            if (!bool_4)
            {
                return dimensionType_0;
            }
            if (dimensionType_0 is not CommonEnums.DimensionType.Radius and not CommonEnums.DimensionType.Diameter)
            {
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
                    : dimensionType_0 == CommonEnums.DimensionType.Align && Method14(unitPoint_4, unitPoint_5, unitPoint_6)
                    ? CommonEnums.DimensionType.Align
                    : flag ? CommonEnums.DimensionType.Horizontal : flag2 ? CommonEnums.DimensionType.Vertical : CommonEnums.DimensionType.Align;
            }
            return dimensionType_0;
        }

        private static bool Method14(UnitPoint unitPoint_4, UnitPoint unitPoint_5, UnitPoint unitPoint_6)
        {
            double num = LineHelper.LineAngle(unitPoint_5, unitPoint_6);
            double double_ = (num + 90.0 + 360.0) % 360.0;
            double double_2 = (num - 90.0 + 360.0) % 360.0;
            double double_3 = LineHelper.LineAngle(unitPoint_5, unitPoint_4);
            bool flag;
            if (!(flag = LineHelper.IsAngleInBetween(double_3, double_2, num)))
            {
                flag = LineHelper.IsAngleInBetween(double_3, num, double_);
            }
            double num2 = LineHelper.LineAngle(unitPoint_6, unitPoint_5) % 360.0;
            double double_4 = (num2 + 90.0 + 360.0) % 360.0;
            double double_5 = (num2 - 90.0 + 360.0) % 360.0;
            double double_6 = LineHelper.LineAngle(unitPoint_6, unitPoint_4) % 360.0;
            bool flag2;
            if (!(flag2 = LineHelper.IsAngleInBetween(double_6, double_5, num2)))
            {
                flag2 = LineHelper.IsAngleInBetween(double_6, num2, double_4);
            }
            return flag && flag2;
        }

        private static bool Method15([NotNullWhen(true)] IDrawObject? idrawObject_2)
        {
            return idrawObject_2 != null && idrawObject_2.ObjectType switch
            {
                CommonEnums.eShape.Line or CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or CommonEnums.eShape.Rectangle or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or CommonEnums.eShape.CAMShape or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or CommonEnums.eShape.Curve or CommonEnums.eShape.JoinTool => true,
                CommonEnums.eShape.Ellipse => throw new NotImplementedException(),
                CommonEnums.eShape.Text => throw new NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new NotImplementedException(),
                CommonEnums.eShape.Insert => throw new NotImplementedException(),
                CommonEnums.eShape.Spline => throw new NotImplementedException(),
                CommonEnums.eShape.MText => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new NotImplementedException(),
                CommonEnums.eShape.Point => throw new NotImplementedException(),
                CommonEnums.eShape.Oval => throw new NotImplementedException(),
                CommonEnums.eShape.RadiusSlot => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new NotImplementedException(),
                CommonEnums.eShape.Square => throw new NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new NotImplementedException(),
                CommonEnums.eShape.Image => throw new NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new NotImplementedException(),
                _ => false,
            };
        }

        private static void Method16(ref UnitPoint unitPoint_4, ref UnitPoint unitPoint_5)
        {
            if (unitPoint_4.YWhole > unitPoint_5.YWhole)
            {
                (unitPoint_5, unitPoint_4) = (unitPoint_4, unitPoint_5);
            }
        }

        private void Method17()
        {
            idrawObject_1 = null;
            idrawObject_0 = null;
            unitPoint_1 = UnitPoint.Empty;
            unitPoint_2 = UnitPoint.Empty;
            bool_4 = true;
            unitPoint_3 = UnitPoint.Empty;
        }

        private void Method18(IShapeParameter parameter)
        {
            DimensionInputParameter? input = parameter switch
            {
                DiameterDimensionParameter first => new DimensionInputParameter(first),
                RadiusDimensionParameter second => new DimensionInputParameter(second),
                _ => null
            };
            if (input != null)
            {
                LocalDimensionInputParameter = input;
                SetLocalMembers(input);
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
            IDrawObject? drawingObjectToMeasure = GetDrawingObjectToMeasure(unitPoint_1, CurrentCanvas);
            _ = Method15(drawingObjectToMeasure);
        }

        private void Method19(UnitPoint unitPoint_4)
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
            Method17();
            ResetData();
        }

        public void UpdateDimensionToolAndParameter()
        {
            if (!TryReadDimensionInput())
            {
                return;
            }

            bool flag = UpdateLocalMemberIfParameterChanged(unitPoint_3, LocalDimensionInputParameter);
            if (CurrentCanvas.NewDrawingObject is not CompositeDimensionTool dimension)
            {
                return;
            }

            if (flag)
            {
                NewDimensionTool = dimension;
                dimension.UpdateDimensionTool(unitPoint_3);
                Method20(dimension, unitPoint_3);
            }
            SetUpdatedParameter(dimension);
        }

        public override void UpdateRuntimeDimensionTool()
        {
            if (!TryReadDimensionInput())
            {
                return;
            }

            if (UpdateLocalMemberIfParameterChanged(unitPoint_3, LocalDimensionInputParameter) && NewDimensionTool != null)
            {
                NewDimensionTool.UpdateDimensionTool(unitPoint_3);
                CurrentCanvas.NewDrawingObject = NewDimensionTool;
            }
        }

        private bool UpdateLocalMemberIfParameterChanged(UnitPoint step3Point, DimensionInputParameter newParam)
        {
            UnitPoint unitPoint = new(newParam.XLocationPoint, newParam.YLocationPoint);
            bool result = false;
            if (IsPointChanged(step3Point, unitPoint))
            {
                unitPoint_3 = unitPoint;
                result = true;
            }
            return result;
        }

        private static void Method20(CompositeDimensionTool dimensionToolV7_1, UnitPoint unitPoint_6)
        {
            if (dimensionToolV7_1.ShapeParam is RadiusDimensionParameter radiusDimensionParameter)
            {
                radiusDimensionParameter.Step3point = unitPoint_6;
            }
            if (dimensionToolV7_1.ShapeParam is DiameterDimensionParameter diameterDimensionParameter)
            {
                diameterDimensionParameter.Step3point = unitPoint_6;
            }
        }
    }
}
