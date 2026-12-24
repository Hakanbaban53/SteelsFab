using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class SmartDimensionCommand : DimensionBaseCommand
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
                if (drawingObjectToMeasure.ObjectType == CommonEnums.EShape.CAMShape)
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
                case CommonEnums.EShape.Circle:
                    Method11(unitPoint_4, idrawObject_2, idrawObject_3);
                    break;
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.Rectangle:
                case CommonEnums.EShape.PolyLine:
                case CommonEnums.EShape.Polygon:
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
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                case CommonEnums.EShape.Curve:
                    Method10(unitPoint_4, idrawObject_2, idrawObject_3);
                    break;
                case CommonEnums.EShape.Ellipse or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                    CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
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
                case CommonEnums.EShape.Circle:
                    Method11(unitPoint_4, idrawObject_2, idrawObject_3);
                    break;
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.Rectangle:
                case CommonEnums.EShape.PolyLine:
                case CommonEnums.EShape.Polygon:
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
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                case CommonEnums.EShape.Curve:
                    Method10(unitPoint_4, idrawObject_2, idrawObject_3);
                    break;
                case CommonEnums.EShape.Ellipse or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                    CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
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
                CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.CAMShape or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Curve or CommonEnums.EShape.JoinTool => true,
                CommonEnums.EShape.Ellipse
                    or CommonEnums.EShape.Text
                    or CommonEnums.EShape.ClosedShape
                    or CommonEnums.EShape.LeadInLeadOut
                    or CommonEnums.EShape.CuttingTool
                    or CommonEnums.EShape.BezierCurve
                    or CommonEnums.EShape.PolyBezierCurve
                    or CommonEnums.EShape.Remnant
                    or CommonEnums.EShape.Dimension
                    or CommonEnums.EShape.Insert
                    or CommonEnums.EShape.Spline
                    or CommonEnums.EShape.MText
                    or CommonEnums.EShape.RectangleUsingHeightWidth
                    or CommonEnums.EShape.RectangleUsingStartPointEndPoint
                    or CommonEnums.EShape.LineUsingInputDialog
                    or CommonEnums.EShape.CircleUsingInputDialog
                    or CommonEnums.EShape.PolygonUsingInputDialog
                    or CommonEnums.EShape.EllipseUsingInputDialog
                    or CommonEnums.EShape.ErrorTool
                    or CommonEnums.EShape.Point
                    or CommonEnums.EShape.Oval
                    or CommonEnums.EShape.RadiusSlot
                    or CommonEnums.EShape.CommonCutGuide
                    or CommonEnums.EShape.CommonCutLeadGuide
                    or CommonEnums.EShape.CommonCutLeadDirectionGuide
                    or CommonEnums.EShape.Square
                    or CommonEnums.EShape.EquilateralTriangle
                    or CommonEnums.EShape.Triangle
                    or CommonEnums.EShape.IrregularShape
                    or CommonEnums.EShape.Image
                    or CommonEnums.EShape.TextMark => false,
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
