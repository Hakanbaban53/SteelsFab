using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class LinearDimensionCommand : DimensionBaseCommand
    {
        private sealed record DimensionSelection(IDrawObject? Owner, UnitPoint Point);

        private DimensionSelection? firstPick;

        private DimensionSelection? secondPick;

        private UnitPoint firstPoint;

        private UnitPoint secondPoint;

        private UnitPoint textPoint;

        private bool isTypeAutomatic;

        public LinearDimensionCommand()
        {
            isTypeAutomatic = true;
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        internal LinearDimensionCommand(bool isEditMode, CompositeDimensionTool? compositeDimensionTool, DrawingProperties form)
        {
            IsEditMode = isEditMode;
            ExistingObject = compositeDimensionTool;
            PropertyDialog = form;
            CaptureSnapPoint = true;
            isTypeAutomatic = true;
        }

        public override void Cancel()
        {
            CancelDimensionCommand(CommandEnums.CommandStatusExtended.Step3);
        }

        public override void Execute()
        {
            if (IsEditMode && ExistingObject is { ShapeParam: HorizontalDimensionParameter or VerticalDimensionParameter } existing)
            {
                CurrentCanvas.NewDrawingObject = existing.Clone();
                LoadExisting(existing.ShapeParam);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_START_POINT"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_SECOND_POINT"));
        }

        protected override void OnPlaceClick(UnitPoint mousePoint)
        {
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    if (PickPoint(mousePoint, CommandEnums.CommandStatusExtended.Step1))
                    {
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    if (PickPoint(mousePoint, CommandEnums.CommandStatusExtended.Step2))
                    {
                        PlaceSecondPoint(mousePoint);
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    CompleteDimensionTool(CurrentCanvas);
                    ClearPicks();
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

        protected override void OnMouseMove(UnitPoint mousePoint)
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
            {
                if (!IsEditMode)
                {
                    DragNewLinearDimension(mousePoint);
                }
                else
                {
                    DragEditedDimension(mousePoint);
                }
            }
            textPoint = mousePoint;
        }

        private bool PickPoint(UnitPoint mousePoint, CommandEnums.CommandStatusExtended commandStatusExtended)
        {
            DimensionSelection selection = Select(mousePoint);
            switch (commandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    firstPick = selection;
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    secondPick = selection;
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

        private void PlaceSecondPoint(UnitPoint mousePoint)
        {
            if (firstPick != null && secondPick != null)
            {
                if (firstPick.Point.YWhole > secondPick.Point.YWhole)
                {
                    (secondPick, firstPick) = (firstPick, secondPick);
                }
                firstPoint = firstPick.Point;
                secondPoint = secondPick.Point;
                CommonEnums.DimensionType? onlyAxis = OnlyAxis(firstPoint, secondPoint);
                isTypeAutomatic &= onlyAxis == null;
                CommonEnums.DimensionType dimensionType = onlyAxis ?? CommonEnums.DimensionType.Horizontal;
                ShowNewDimension(dimensionType, mousePoint);
            }
        }

        private void ShowNewDimension(CommonEnums.DimensionType current, UnitPoint mousePoint)
        {
            if (firstPick is not DimensionSelection first || secondPick is not DimensionSelection second)
            {
                return;
            }
            CompositeDimensionTool? dimensionToolV = null;
            switch (current)
            {
                case CommonEnums.DimensionType.Horizontal:
                    {
                        HorizontalDimensionParameter horizontalDimensionParameter = new(mousePoint, firstPoint, secondPoint, first.Owner, second.Owner)
                        {
                            Step1point = firstPoint,
                            Step2point = secondPoint,
                            Step3point = mousePoint
                        };
                        dimensionToolV = HorizontalDimensionTool.GetDimesion(horizontalDimensionParameter);
                        break;
                    }
                case CommonEnums.DimensionType.Vertical:
                    {
                        VerticalDimensionParameter verticalDimensionParameter = new(mousePoint, firstPoint, secondPoint, first.Owner, second.Owner)
                        {
                            Step1point = firstPoint,
                            Step2point = secondPoint,
                            Step3point = mousePoint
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

        private void DragNewLinearDimension(UnitPoint mousePoint)
        {
            if (CurrentCanvas.NewDrawingObject is not CompositeDimensionTool { DimensionType: var dimensionType } dimensionToolV)
            {
                ClearPicks();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            CommonEnums.DimensionType otherDimensionType = TypeForTextAt(dimensionType, mousePoint, firstPoint, secondPoint);
            if (dimensionType == otherDimensionType)
            {
                dimensionToolV.UpdateDimensionTool(mousePoint);
            }
            else
            {
                ShowNewDimension(otherDimensionType, mousePoint);
            }
        }

        private void DragEditedDimension(UnitPoint mousePoint)
        {
            if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool { DimensionType: var dimensionType } dimensionToolV)
            {
                CommonEnums.DimensionType otherDimensionType = TypeForTextAt(dimensionType, mousePoint, firstPoint, secondPoint);
                if (dimensionType == otherDimensionType)
                {
                    dimensionToolV.UpdateDimensionTool(mousePoint);
                    return;
                }
                if (CreateDimensionOfType(otherDimensionType, mousePoint) is CompositeDimensionTool newDrawingObject)
                {
                    CurrentCanvas.NewDrawingObject = newDrawingObject;
                    NewDimensionTool = newDrawingObject;
                }
            }
        }

        private CommonEnums.DimensionType TypeForTextAt(CommonEnums.DimensionType current, UnitPoint mousePoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            if (!isTypeAutomatic)
            {
                return current;
            }
            bool flag = IsBetween(mousePoint.X, firstUnitPoint.X, secondUnitPoint.X);
            bool isBetween = IsBetween(mousePoint.Y, firstUnitPoint.Y, secondUnitPoint.Y);
            return current == CommonEnums.DimensionType.Horizontal && flag
                ? CommonEnums.DimensionType.Horizontal
                : current == CommonEnums.DimensionType.Vertical && isBetween
                ? CommonEnums.DimensionType.Vertical
                : flag ? CommonEnums.DimensionType.Horizontal : CommonEnums.DimensionType.Vertical;
        }

        protected override void ClearPicks()
        {
            firstPick = null;
            secondPick = null;
            firstPoint = UnitPoint.Empty;
            secondPoint = UnitPoint.Empty;
            textPoint = UnitPoint.Empty;
            isTypeAutomatic = true;
        }

        private void LoadExisting(IShapeParameter parameter)
        {
            DimensionInputParameter? input = parameter switch
            {
                HorizontalDimensionParameter first => new DimensionInputParameter(first),
                VerticalDimensionParameter second => new DimensionInputParameter(second),
                _ => null
            };
            if (input != null)
            {
                LocalDimensionInputParameter = input;
                SetLocalMembers(input);
            }
        }

        protected override void EditStartPoint(UnitPoint mousePoint)
        {
            if (LocalDimensionInputParameter is not { } input)
            {
                return;
            }

            firstPoint = mousePoint;
            secondPoint = new UnitPoint(input.Xe, input.Ye);
            textPoint = new UnitPoint(input.XLocationPoint, input.YLocationPoint);
            firstPick = Select(mousePoint);
            input.Xs = mousePoint.XWhole;
            input.Ys = mousePoint.YWhole;
            NewDimensionTool = CreateDimension();
            if (NewDimensionTool != null)
            {
                CurrentCanvas.NewDrawingObject = NewDimensionTool;
            }
            ShowDialogAndFinish();
        }

        protected override void EditEndPoint(UnitPoint mousePoint)
        {
            if (LocalDimensionInputParameter is not { } input)
            {
                return;
            }

            secondPoint = mousePoint;
            firstPoint = new UnitPoint(input.Xs, input.Ys);
            textPoint = new UnitPoint(input.XLocationPoint, input.YLocationPoint);
            secondPick = Select(mousePoint);
            input.Xe = mousePoint.XWhole;
            input.Ye = mousePoint.YWhole;
            NewDimensionTool = CreateDimension();
            if (NewDimensionTool != null)
            {
                CurrentCanvas.NewDrawingObject = NewDimensionTool;
            }
            ShowDialogAndFinish();
        }

        protected override void ReadPoints(DimensionInputParameter input, UnitPoint clicked)
        {
            textPoint = clicked;
            firstPoint = new UnitPoint(input.Xs, input.Ys);
            secondPoint = new UnitPoint(input.Xe, input.Ye);
        }

        private void SetLocalMembers(DimensionInputParameter dimensionInputParam)
        {
            UnitPoint unitPoint = new(dimensionInputParam.Xs, dimensionInputParam.Ys);
            UnitPoint otherSecondPoint = new(dimensionInputParam.Xe, dimensionInputParam.Ye);
            UnitPoint otherTextPoint = new(dimensionInputParam.XLocationPoint, dimensionInputParam.YLocationPoint);
            firstPoint = unitPoint;
            secondPoint = otherSecondPoint;
            textPoint = otherTextPoint;
            firstPick = Select(firstPoint);
            secondPick = Select(secondPoint);
        }

        private DimensionSelection Select(UnitPoint mousePoint)
        {
            IDrawObject? drawingObjectToMeasure = GetDrawingObjectToMeasure(mousePoint, CurrentCanvas);
            IDrawObject? childDrawingObject = GetChildDrawingObject(mousePoint, drawingObjectToMeasure, CurrentCanvas);
            UnitPoint point = ShapeHelper.ProjectPointOntoShape(childDrawingObject ?? drawingObjectToMeasure, mousePoint);
            if (point.IsNullOrEmpty())
            {
                point = mousePoint;
            }
            return new DimensionSelection(drawingObjectToMeasure, point);
        }

        protected override bool TryRefreshPicks(DimensionInputParameter input)
        {
            UnitPoint start = new(input.Xs, input.Ys);
            UnitPoint end = new(input.Xe, input.Ye);
            UnitPoint unitPoint = new(input.XLocationPoint, input.YLocationPoint);
            bool result = false;
            if (IsPointChanged(firstPoint, start))
            {
                firstPick = Select(start);
                firstPoint = start;
                result = true;
            }
            if (IsPointChanged(secondPoint, end))
            {
                secondPick = Select(end);
                secondPoint = end;
                result = true;
            }
            if (IsPointChanged(textPoint, unitPoint))
            {
                textPoint = unitPoint;
                result = true;
            }
            return result;
        }

        private static void RememberSteps(CompositeDimensionTool compositeDimensionTool, UnitPoint mousePoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            if (compositeDimensionTool.ShapeParam is HorizontalDimensionParameter horizontalDimensionParameter)
            {
                horizontalDimensionParameter.Step1point = mousePoint;
                horizontalDimensionParameter.Step2point = firstUnitPoint;
                horizontalDimensionParameter.Step3point = secondUnitPoint;
            }
            else if (compositeDimensionTool.ShapeParam is VerticalDimensionParameter verticalDimensionParameter)
            {
                verticalDimensionParameter.Step1point = mousePoint;
                verticalDimensionParameter.Step2point = firstUnitPoint;
                verticalDimensionParameter.Step3point = secondUnitPoint;
            }
        }

        protected override CompositeDimensionTool? CreateDimension()
        {
            if (firstPick == null || secondPick == null)
            {
                return null;
            }

            if (firstPick.Point.YWhole > secondPick.Point.YWhole)
            {
                (secondPick, firstPick) = (firstPick, secondPick);
            }
            firstPoint = firstPick.Point;
            secondPoint = secondPick.Point;
            CommonEnums.DimensionType current = ExistingObject?.DimensionType ?? CommonEnums.DimensionType.Horizontal;
            return CreateDimensionOfType(TypeForTextAt(current, textPoint, firstPoint, secondPoint), textPoint);
        }

        private CompositeDimensionTool? CreateDimensionOfType(CommonEnums.DimensionType current, UnitPoint mousePoint)
        {
            if (firstPick is not DimensionSelection first || secondPick is not DimensionSelection second)
            {
                return null;
            }
            CompositeDimensionTool? result = null;
            switch (current)
            {
                case CommonEnums.DimensionType.Horizontal:
                    result = HorizontalDimensionTool.GetDimesion(new HorizontalDimensionParameter(mousePoint, firstPoint, secondPoint, first.Owner, second.Owner));
                    break;
                case CommonEnums.DimensionType.Vertical:
                    result = VerticalDimensionTool.GetDimesion(new VerticalDimensionParameter(mousePoint, firstPoint, secondPoint, first.Owner, second.Owner));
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
            if (!TryReadDimensionInput())
            {
                return;
            }

            if (TryRefreshPicks(LocalDimensionInputParameter))
            {
                NewDimensionTool = CreateDimension();
            }
            if (NewDimensionTool != null)
            {
                CurrentCanvas.NewDrawingObject = NewDimensionTool;
                RememberSteps(NewDimensionTool, firstPoint, secondPoint, textPoint);
                if (LocalDimensionInputParameter.DimensionType != NewDimensionTool.DimensionType)
                {
                    LocalDimensionInputParameter.DimensionType = NewDimensionTool.DimensionType;
                }
                SetUpdatedParameter(NewDimensionTool);
            }
            else if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool dimension)
            {
                SetUpdatedParameter(dimension);
            }
        }
    }
}
