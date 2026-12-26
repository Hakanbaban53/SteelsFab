using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class AngularDimensionCommand : DimensionBaseCommand
    {
        private IDrawObject? firstObject;

        private IDrawObject? secondObject;

        private IDrawObject? firstChild;

        private IDrawObject? secondChild;

        private UnitPoint Step1Point { get; set; }

        private UnitPoint Step2Point { get; set; }

        private UnitPoint Step3Point { get; set; }

        public AngularDimensionCommand()
        {
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public AngularDimensionCommand(bool isEditMode, CompositeDimensionTool dimensionToolV71)
        {
            IsEditMode = isEditMode;
            ExistingObject = dimensionToolV71;
            CaptureSnapPoint = true;
        }

        internal AngularDimensionCommand(bool isEditMode, CompositeDimensionTool? compositeDimensionTool, DrawingProperties form)
        {
            IsEditMode = isEditMode;
            ExistingObject = compositeDimensionTool;
            PropertyDialog = form;
            CaptureSnapPoint = true;
        }

        public override void Execute()
        {
            if (IsEditMode && ExistingObject is { ShapeParam: AngularDimensionParameter } existing)
            {
                CurrentCanvas.NewDrawingObject = existing.Clone();
                LoadExisting(existing.ShapeParam);
            }
        }

        public override void Cancel()
        {
            CancelDimensionCommand(CommandEnums.CommandStatusExtended.Step3);
            ResetCommandAndData();
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_FIRST_OBJECT"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_SECOND_OBJECT"));
        }

        protected override void OnPlaceClick(UnitPoint mousePoint)
        {
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    firstObject = GetDrawingObjectToMeasure(mousePoint, CurrentCanvas);
                    if (firstObject != null && firstObject.ObjectType != CommonEnums.EShape.Line)
                    {
                        firstChild = GetChildDrawingObject(mousePoint, firstObject, CurrentCanvas);
                    }
                    if (firstObject != null)
                    {
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        Step1Point = mousePoint;
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    secondObject = GetDrawingObjectToMeasure(mousePoint, CurrentCanvas);
                    if (secondObject != null && secondObject.ObjectType != CommonEnums.EShape.Line)
                    {
                        secondChild = GetChildDrawingObject(mousePoint, secondObject, CurrentCanvas);
                    }
                    if (secondObject != null)
                    {
                        PlaceSecondPick(mousePoint);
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

        private void LoadExisting(IShapeParameter parameter)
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
            firstObject = GetDrawingObjectToMeasure(step1Point, CurrentCanvas);
            firstChild = ChildOfCurved(step1Point, firstObject);
            secondObject = GetDrawingObjectToMeasure(step2Point, CurrentCanvas);
            secondChild = ChildOfCurved(step2Point, secondObject);
        }

        protected override void EditStartPoint(UnitPoint mousePoint)
        {
            IDrawObject? picked = GetDrawingObjectToMeasure(mousePoint, CurrentCanvas);
            IDrawObject? child = ChildOfCurved(mousePoint, picked);
            if (LocalDimensionInputParameter is not { } input || picked == null || !LinesAreMeasurable(picked, child, secondObject, secondChild))
            {
                return;
            }

            Step1Point = mousePoint;
            Step2Point = new UnitPoint(input.Xe, input.Ye);
            Step3Point = new UnitPoint(input.XLocationPoint, input.YLocationPoint);
            firstObject = picked;
            firstChild = child;
            input.Xs = mousePoint.XWhole;
            input.Ys = mousePoint.YWhole;
            if (CreateDimension() is CompositeDimensionTool dimension)
            {
                CurrentCanvas.NewDrawingObject = dimension;
            }
            ShowDialogAndFinish();
        }

        protected override void EditEndPoint(UnitPoint mousePoint)
        {
            IDrawObject? picked = GetDrawingObjectToMeasure(mousePoint, CurrentCanvas);
            IDrawObject? child = ChildOfCurved(mousePoint, picked);
            if (LocalDimensionInputParameter is not { } input || picked == null || !LinesAreMeasurable(picked, child, firstObject, firstChild))
            {
                return;
            }

            Step2Point = mousePoint;
            Step1Point = new UnitPoint(input.Xs, input.Ys);
            Step3Point = new UnitPoint(input.XLocationPoint, input.YLocationPoint);
            secondObject = picked;
            secondChild = child;
            input.Xe = mousePoint.XWhole;
            input.Ye = mousePoint.YWhole;
            if (CreateDimension() is CompositeDimensionTool dimension)
            {
                CurrentCanvas.NewDrawingObject = dimension;
            }
            ShowDialogAndFinish();
        }

        protected override void ReadPoints(DimensionInputParameter input, UnitPoint clicked)
        {
            Step3Point = clicked;
            Step1Point = new UnitPoint(input.Xs, input.Ys);
            Step2Point = new UnitPoint(input.Xe, input.Ye);
        }

        protected override void OnMouseMove(UnitPoint mousePoint)
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
            {
                if (!IsEditMode)
                {
                    DragNewDimension(mousePoint);
                }
                else if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool dimension)
                {
                    dimension.UpdateDimensionTool(mousePoint);
                }
            }
            Step3Point = mousePoint;
        }

        /// <summary>The line of a compound object under the mouse; a plain line has none.</summary>
        private IDrawObject? ChildOfCurved(UnitPoint point, IDrawObject? picked)
        {
            return picked == null || picked.ObjectType == CommonEnums.EShape.Line ? null : GetChildDrawingObject(point, picked, CurrentCanvas);
        }

        private bool LinesAreMeasurable(IDrawObject? firstOwner, IDrawObject? firstPart, IDrawObject? secondOwner, IDrawObject? secondPart)
        {
            IDrawObject? firstEdge = firstPart ?? firstOwner;
            IDrawObject? secondEdge = secondPart ?? secondOwner;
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

        private bool PickedLinesAreMeasurable()
        {
            return LinesAreMeasurable(firstObject, firstChild, secondObject, secondChild);
        }

        private static bool AreLinesParallel(LineParameter targetLineParameter1, LineParameter targetLineParameter2)
        {
            return Convert.ToInt32(targetLineParameter1.Angle) % 180 == Convert.ToInt32(targetLineParameter2.Angle) % 180;
        }

        private void PlaceSecondPick(UnitPoint mousePoint)
        {
            if (firstObject is not IDrawObject firstOwner || secondObject is not IDrawObject secondOwner || !PickedLinesAreMeasurable())
            {
                ClearPicks();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            AngularDimensionParameter angularDimensionParameter = new(mousePoint, firstOwner, firstChild, secondOwner, secondChild);
            CompositeDimensionTool dimesion = AngularDimensionTool.GetDimesion(angularDimensionParameter);
            if (dimesion != null)
            {
                angularDimensionParameter.Step1point = Step1Point;
                angularDimensionParameter.Step2point = mousePoint;
                UnitPoint step3point = Step3Point = mousePoint;
                angularDimensionParameter.Step3point = step3point;
                CurrentCanvas.NewDrawingObject = dimesion;
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
            }
        }

        protected override CompositeDimensionTool? CreateDimension()
        {
            return firstObject is IDrawObject firstOwner && secondObject is IDrawObject secondOwner
                ? AngularDimensionTool.GetDimesion(new AngularDimensionParameter(Step3Point, firstOwner, firstChild, secondOwner, secondChild))
                : null;
        }

        protected override void ClearPicks()
        {
            firstChild = null;
            secondChild = null;
            firstObject = null;
            secondObject = null;
            Step1Point = UnitPoint.Null;
        }

        private bool RefreshPicks(DimensionInputParameter input)
        {
            UnitPoint step1Point = new(input.Xs, input.Ys);
            UnitPoint step2Point = new(input.Xe, input.Ye);
            UnitPoint step3Point = new(input.XLocationPoint, input.YLocationPoint);
            bool changed = false;
            if (IsPointChanged(Step1Point, step1Point))
            {
                firstObject = GetDrawingObjectToMeasure(step1Point, CurrentCanvas);
                firstChild = ChildOfCurved(step1Point, firstObject);
                Step1Point = step1Point;
                changed = true;
            }
            if (IsPointChanged(Step2Point, step2Point))
            {
                secondObject = GetDrawingObjectToMeasure(step2Point, CurrentCanvas);
                secondChild = ChildOfCurved(step2Point, secondObject);
                Step2Point = step2Point;
                changed = true;
            }
            if (IsPointChanged(Step3Point, step3Point))
            {
                Step3Point = step3Point;
                changed = true;
            }
            return changed;
        }

        protected override bool TryRefreshPicks(DimensionInputParameter input)
        {
            return RefreshPicks(input) && PickedLinesAreMeasurable();
        }

        private static void UpdateDimensionPointsOnly(CompositeDimensionTool dimensionToolV71, UnitPoint step1Point, UnitPoint step2Point, UnitPoint step3Point)
        {
            ArgumentNullException.ThrowIfNull(dimensionToolV71);
            AngularDimensionParameter angularDimensionParameter = (AngularDimensionParameter)dimensionToolV71.ShapeParam;
            angularDimensionParameter.Step1point = step1Point;
            angularDimensionParameter.Step2point = step2Point;
            angularDimensionParameter.Step3point = step3Point;
        }

        public void UpdateDimensionToolAndParameter()
        {
            if (!TryReadDimensionInput())
            {
                return;
            }

            _ = RefreshPicks(LocalDimensionInputParameter);
            if (PickedLinesAreMeasurable())
            {
                NewDimensionTool = CreateDimension();
                if (NewDimensionTool != null)
                {
                    UpdateDimensionPointsOnly(NewDimensionTool, Step1Point, Step2Point, Step3Point);
                    SetUpdatedParameter(NewDimensionTool);
                }
            }
        }
    }
}
