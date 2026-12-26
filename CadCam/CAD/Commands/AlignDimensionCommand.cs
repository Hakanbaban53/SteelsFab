using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class AlignDimensionCommand : DimensionBaseCommand
    {
        private UnitPoint firstPoint;

        private UnitPoint secondPoint;

        private UnitPoint textPoint;

        private IDrawObject? firstObject;

        private IDrawObject? secondObject;

        public AlignDimensionCommand()
        {
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        internal AlignDimensionCommand(bool isEditMode, CompositeDimensionTool? compositeDimensionTool, DrawingProperties form)
        {
            IsEditMode = isEditMode;
            ExistingObject = compositeDimensionTool;
            PropertyDialog = form;
            CaptureSnapPoint = true;
        }

        public override void Execute()
        {
            if (IsEditMode && ExistingObject is { ShapeParam: AlignDimensionParameter } existing)
            {
                CurrentCanvas.NewDrawingObject = existing.Clone();
                LoadExisting(existing.ShapeParam);
            }
        }

        public override void Cancel()
        {
            CancelDimensionCommand(CommandEnums.CommandStatusExtended.Step3);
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
                    firstPoint = mousePoint;
                    firstObject = GetDrawingObjectToMeasure(mousePoint, CurrentCanvas);
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    secondPoint = mousePoint;
                    secondObject = GetDrawingObjectToMeasure(mousePoint, CurrentCanvas);
                    PlaceSecondPoint(mousePoint);
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    ClearPicks();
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

        protected override void EditStartPoint(UnitPoint mousePoint)
        {
            if (LocalDimensionInputParameter is not { } input)
            {
                return;
            }

            firstPoint = mousePoint;
            secondPoint = new UnitPoint(input.Xe, input.Ye);
            textPoint = new UnitPoint(input.XLocationPoint, input.YLocationPoint);
            firstObject = GetDrawingObjectToMeasure(mousePoint, CurrentCanvas);
            input.Xs = mousePoint.XWhole;
            input.Ys = mousePoint.YWhole;
            CurrentCanvas.NewDrawingObject = NewDimensionTool = CreateDimension();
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
            secondObject = GetDrawingObjectToMeasure(mousePoint, CurrentCanvas);
            input.Xe = mousePoint.XWhole;
            input.Ye = mousePoint.YWhole;
            CurrentCanvas.NewDrawingObject = NewDimensionTool = CreateDimension();
            ShowDialogAndFinish();
        }

        protected override void ReadPoints(DimensionInputParameter input, UnitPoint clicked)
        {
            textPoint = clicked;
            firstPoint = new UnitPoint(input.Xs, input.Ys);
            secondPoint = new UnitPoint(input.Xe, input.Ye);
        }

        protected override void OnMouseMove(UnitPoint mousePoint)
        {
            if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step3)
            {
                return;
            }

            if (!IsEditMode)
            {
                DragNewDimension(mousePoint);
            }
            else if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool dimension)
            {
                dimension.UpdateDimensionTool(mousePoint);
                textPoint = mousePoint;
            }
        }

        private void PlaceSecondPoint(UnitPoint mousePoint)
        {
            if (!firstPoint.IsEmpty && !secondPoint.IsEmpty)
            {
                AlignDimensionParameter alignDimensionParameter = new(mousePoint, firstPoint, secondPoint, firstObject, secondObject)
                {
                    Step1point = firstPoint,
                    Step2point = secondPoint,
                    Step3point = textPoint = mousePoint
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
                ClearPicks();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            }
        }

        protected override CompositeDimensionTool CreateDimension()
        {
            return AlignDimensionTool.GetDimesion(new AlignDimensionParameter(textPoint, firstPoint, secondPoint, firstObject, secondObject));
        }

        protected override void ClearPicks()
        {
            firstPoint = UnitPoint.Empty;
            secondPoint = UnitPoint.Empty;
            textPoint = UnitPoint.Empty;
            firstObject = null;
            secondObject = null;
        }

        private void LoadExisting(IShapeParameter parameter)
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
            UnitPoint otherSecondPoint = new(dimensionInputParam.Xe, dimensionInputParam.Ye);
            UnitPoint otherTextPoint = new(dimensionInputParam.XLocationPoint, dimensionInputParam.YLocationPoint);
            textPoint = otherTextPoint;
            firstPoint = unitPoint;
            firstObject = GetDrawingObjectToMeasure(unitPoint, CurrentCanvas);
            secondPoint = otherSecondPoint;
            secondObject = GetDrawingObjectToMeasure(otherSecondPoint, CurrentCanvas);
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
                RememberSteps(NewDimensionTool, firstPoint, secondPoint, textPoint);
                SetUpdatedParameter(NewDimensionTool);
            }
            else if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool dimension)
            {
                SetUpdatedParameter(dimension);
            }
        }

        private static void RememberSteps(CompositeDimensionTool compositeDimensionTool, UnitPoint mousePoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            AlignDimensionParameter alignDimensionParameter = (AlignDimensionParameter)compositeDimensionTool.ShapeParam;
            alignDimensionParameter.Step1point = mousePoint;
            alignDimensionParameter.Step2point = firstUnitPoint;
            alignDimensionParameter.Step3point = secondUnitPoint;
        }

        protected override bool TryRefreshPicks(DimensionInputParameter input)
        {
            UnitPoint unitPoint = new(input.Xs, input.Ys);
            UnitPoint otherSecondPoint = new(input.Xe, input.Ye);
            UnitPoint otherTextPoint = new(input.XLocationPoint, input.YLocationPoint);
            bool result = false;
            if (IsPointChanged(firstPoint, unitPoint))
            {
                firstPoint = unitPoint;
                firstObject = GetDrawingObjectToMeasure(unitPoint, CurrentCanvas);
                result = true;
            }
            if (IsPointChanged(secondPoint, otherSecondPoint))
            {
                secondPoint = otherSecondPoint;
                secondObject = GetDrawingObjectToMeasure(otherSecondPoint, CurrentCanvas);
                result = true;
            }
            if (IsPointChanged(textPoint, otherTextPoint))
            {
                textPoint = otherTextPoint;
                result = true;
            }
            return result;
        }
    }
}
