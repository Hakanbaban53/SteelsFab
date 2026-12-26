using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class DimensionCommand : BaseCommand
    {
        private string firstObjectId = string.Empty;

        private string secondObjectId = string.Empty;

        private bool IsDimensionCommandCompleted { get; set; }

        private DimensionParameter CommandParam { get; set; }

        public CommonEnums.DimensionType DimensionType { get; } = CommonEnums.DimensionType.Horizontal;

        public DimensionCommand()
        {
            CaptureSnapPoint = true;
            CommandParam = new DimensionParameter();
        }

        public DimensionCommand(CommandEnums.CommandType commandType)
        {
            CaptureSnapPoint = true;
            CommandParam = new DimensionParameter();
            switch (commandType)
            {
                case CommandEnums.CommandType.DimensionPolar:
                    DimensionType = CommonEnums.DimensionType.Align;
                    break;
                case CommandEnums.CommandType.DimensionAngular:
                    DimensionType = CommonEnums.DimensionType.Angular;
                    break;
                case CommandEnums.CommandType.DimensionDiameter:
                    DimensionType = CommonEnums.DimensionType.Diameter;
                    break;
                case CommandEnums.CommandType.DimensionHorizontal:
                    DimensionType = CommonEnums.DimensionType.Horizontal;
                    break;
                case CommandEnums.CommandType.DimensionVertical:
                    DimensionType = CommonEnums.DimensionType.Vertical;
                    break;
                case CommandEnums.CommandType.DimensionDiagonal or CommandEnums.CommandType.MirrorHorizontal or
                    CommandEnums.CommandType.MirroVertical or CommandEnums.CommandType.RemnantAuto or
                    CommandEnums.CommandType.RemnantManual or CommandEnums.CommandType.RemnantDelete or
                    CommandEnums.CommandType.RemnantDeleteAll or CommandEnums.CommandType.RemnantSave:
                default:
                    break;
            }
        }

        public void SetCurrentCommandStatusInitially()
        {
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                PickPoint();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseMove:
                        PlaceDimension(MousePoint);
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        PickPoint();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseDown:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
                ShowCommandStatus(CurrentCommandStatusExtended);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            Execute(mousePoint, commandSenderType);
        }

        public override void Cancel()
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3 && CurrentCanvas.NewDrawingObject != null && CurrentCanvas.NewDrawingObject.ObjectType == CommonEnums.EShape.Dimension)
            {
                IDrawObject? drawObject = CurrentCanvas.DataModel.BackgroundLayer.Objects.FirstOrDefault(otherDrawObject => otherDrawObject.Id == CurrentCanvas.NewDrawingObject.Id);
                if (drawObject != null)
                {
                    CurrentCanvas.DataModel.DeleteObject(drawObject);
                }
            }
        }

        public override void ShowCommandStatus()
        {
            // While the dimension is being placed the status bar stays empty.
            string? title = CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3 ? null : DimensionType switch
            {
                CommonEnums.DimensionType.Horizontal => "HORIZONTAL_DIMENSION",
                CommonEnums.DimensionType.Vertical => "VERTICAL_DIMENSION",
                CommonEnums.DimensionType.Align => "POLAR_DIMENSION",
                CommonEnums.DimensionType.Angular => "ANGULAR_DIMENSION",
                CommonEnums.DimensionType.Diameter => "DIAMETER_DIMENSION",
                CommonEnums.DimensionType.Diagonal or CommonEnums.DimensionType.Radius => null,
                _ => null,
            };
            (CommandEnums.CommandStatusExtended, string)[] steps = DimensionType switch
            {
                CommonEnums.DimensionType.Horizontal or CommonEnums.DimensionType.Vertical or CommonEnums.DimensionType.Align =>
                [
                    (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                    (CommandEnums.CommandStatusExtended.Step1, "SELECT_START_POINT"),
                    (CommandEnums.CommandStatusExtended.Step2, "SELECT_SECOND_POINT"),
                ],
                CommonEnums.DimensionType.Angular =>
                [
                    (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                    (CommandEnums.CommandStatusExtended.Step1, "SELECT_FIRST_OBJECT"),
                    (CommandEnums.CommandStatusExtended.Step2, "SELECT_SECOND_OBJECT"),
                ],
                CommonEnums.DimensionType.Diameter =>
                [
                    (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                    (CommandEnums.CommandStatusExtended.Step1, "SELECT_OBJECT"),
                ],
                CommonEnums.DimensionType.Diagonal or CommonEnums.DimensionType.Radius => [],
                _ => [],
            };
            ShowStepStatus(title, steps);
        }

        private void PickPoint()
        {
            UnitPoint unitPoint = MousePoint;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    switch (DimensionType)
                    {
                        case CommonEnums.DimensionType.Horizontal:
                        case CommonEnums.DimensionType.Vertical:
                        case CommonEnums.DimensionType.Align:
                            {
                                IDrawObject? pickedObject = FindPickedObject(unitPoint);
                                if (pickedObject != null)
                                {
                                    firstObjectId = pickedObject.Id;
                                }
                                if (CurrentCanvas.SnapPoint != null && CurrentCanvas.SnapPoint.Type != CommonEnums.SnapPointType.GridSnapPoint)
                                {
                                    unitPoint = CurrentCanvas.SnapPoint.SnapPoint;
                                }
                                CommandParam.Point1 = unitPoint;
                                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                                break;
                            }
                        case CommonEnums.DimensionType.Angular:
                            {
                                IDrawObject? otherPickedObject = FindPickedObject(unitPoint);
                                if (otherPickedObject != null)
                                {
                                    firstObjectId = otherPickedObject.Id;
                                    double hitWidth = CurrentCanvas.MCoOrdinateSystem.GetHitWidth();
                                    otherPickedObject = AngularDimensionHelper.GetLineObjectFromIdrawObject(otherPickedObject, unitPoint, hitWidth);
                                    if (otherPickedObject != null)
                                    {
                                        otherPickedObject = ShapeHelper.CloneDrawingObjectWithSameId(otherPickedObject);
                                        CommandParam.Object1 = otherPickedObject;
                                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                                    }
                                }
                                break;
                            }
                        case CommonEnums.DimensionType.Diameter:
                            {
                                IDrawObject? drawObject = FindPickedObject(unitPoint);
                                if (drawObject != null)
                                {
                                    if (drawObject.ObjectType is not CommonEnums.EShape.Arc and not CommonEnums.EShape.Curve and not CommonEnums.EShape.Circle)
                                    {
                                        _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SPECIFY_CURVED_OBJECT"), CommonFunction.GetUIMessage("DIAMETER_DIMENSION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                                        break;
                                    }
                                    drawObject = ShapeHelper.CloneDrawingObjectWithSameId(drawObject);
                                    CommandParam.Object1 = drawObject;
                                    firstObjectId = drawObject.Id;
                                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                                }
                                break;
                            }
                        case CommonEnums.DimensionType.Diagonal:
                            break;
                        case CommonEnums.DimensionType.Radius:
                        default:
                            break;
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    switch (DimensionType)
                    {
                        case CommonEnums.DimensionType.Horizontal:
                        case CommonEnums.DimensionType.Vertical:
                        case CommonEnums.DimensionType.Align:
                            {
                                IDrawObject? thirdPickedObject = FindPickedObject(unitPoint);
                                if (thirdPickedObject != null)
                                {
                                    secondObjectId = thirdPickedObject.Id;
                                }
                                if (CurrentCanvas.SnapPoint != null)
                                {
                                    unitPoint = CurrentCanvas.SnapPoint.SnapPoint;
                                }
                                CommandParam.Point2 = unitPoint;
                                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                                break;
                            }
                        case CommonEnums.DimensionType.Angular:
                            {
                                IDrawObject? fourthPickedObject = FindPickedObject(unitPoint);
                                if (fourthPickedObject != null)
                                {
                                    secondObjectId = fourthPickedObject.Id;
                                    fourthPickedObject = AngularDimensionHelper.GetLineObjectFromIdrawObject(fourthPickedObject, unitPoint, CurrentCanvas.MCoOrdinateSystem.GetHitWidth());
                                    if (fourthPickedObject != null)
                                    {
                                        fourthPickedObject = ShapeHelper.CloneDrawingObjectWithSameId(fourthPickedObject);
                                        CommandParam.Object2 = fourthPickedObject;
                                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                                    }
                                }
                                break;
                            }
                        case CommonEnums.DimensionType.Diagonal:
                            break;
                        case CommonEnums.DimensionType.Diameter:
                        case CommonEnums.DimensionType.Radius:
                        default:
                            break;
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    IsDimensionCommandCompleted = true;
                    CurrentCanvas.NewDrawingObject = null;
                    CurrentCanvas.DataModel.BackgroundLayer.Objects.Where(otherDrawObject => otherDrawObject.ObjectType != CommonEnums.EShape.ErrorTool).ToList().ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
                    PlaceDimension(unitPoint);
                    CurrentCanvas.NewDrawingObject = null;
                    CommandParam = new DimensionParameter();
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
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

        private IDrawObject? FindPickedObject(UnitPoint unitPoint)
        {
            if (CurrentCanvas is CadCanvas)
            {
                foreach (IDrawObject activeDrawingObject in CurrentCanvas.DataModel.ActiveDrawingObjects)
                {
                    if (activeDrawingObject.PointInObject(CurrentCanvas, unitPoint))
                    {
                        return activeDrawingObject;
                    }
                }
            }
            else if (CurrentCanvas is CamCanvas)
            {
                List<IDrawObject> hitObjects = CurrentCanvas.DataModel.GetHitObjects(CurrentCanvas, CurrentCanvas.DataModel.ActiveLayer, unitPoint);
                if (hitObjects.IsNullOrEmpty() || hitObjects[0] is not CAMShapeTool cAMShapeTool)
                {
                    return null;
                }
                foreach (IDrawObject drawingObject in cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
                {
                    if (drawingObject.PointInObject(CurrentCanvas, unitPoint))
                    {
                        return drawingObject;
                    }
                }
                foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    if (!closedShapeInnerObject.PointInObject(CurrentCanvas, unitPoint))
                    {
                        continue;
                    }
                    foreach (IDrawObject otherDrawingObject in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                    {
                        if (otherDrawingObject.PointInObject(CurrentCanvas, unitPoint))
                        {
                            return otherDrawingObject;
                        }
                    }
                }
            }
            return null;
        }

        private void PlaceDimension(UnitPoint unitPoint)
        {
            if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step3)
            {
                CurrentCanvas.DoInvalidate();
                return;
            }
            if (CurrentCanvas.NewDrawingObject != null)
            {
                CurrentCanvas.DataModel.DeleteObject(CurrentCanvas.NewDrawingObject);
            }
            switch (DimensionType)
            {
                case CommonEnums.DimensionType.Horizontal:
                case CommonEnums.DimensionType.Vertical:
                case CommonEnums.DimensionType.Align:
                    {
                        IDrawObject? newDrawingObject = CreateBetweenPoints(unitPoint);
                        if (newDrawingObject == null)
                        {
                            return;
                        }
                        CurrentCanvas.NewDrawingObject = newDrawingObject;
                        break;
                    }
                case CommonEnums.DimensionType.Angular:
                    {
                        IDrawObject? otherNewDrawingObject = CreateFromObjects(unitPoint);
                        if (otherNewDrawingObject == null)
                        {
                            _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("LINES_ARE_PARALLEL"), CommonFunction.GetUIMessage("ANGULAR_DIMENSION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                            CurrentCanvas.SetCommand(new DimensionCommand(CommandEnums.CommandType.DimensionAngular));
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                            SetCurrentCommandStatusInitially();
                            return;
                        }
                        CurrentCanvas.NewDrawingObject = otherNewDrawingObject;
                        break;
                    }
                case CommonEnums.DimensionType.Diameter:
                    {
                        IDrawObject? drawObject = CreateFromObjects(unitPoint);
                        if (drawObject == null)
                        {
                            _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SPECIFY_CURVED_OBJECT"), CommonFunction.GetUIMessage("DIAMETER_DIMENSION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                            CurrentCanvas.SetCommand(new DimensionCommand(CommandEnums.CommandType.DimensionDiameter));
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                            SetCurrentCommandStatusInitially();
                            return;
                        }
                        CurrentCanvas.NewDrawingObject = drawObject;
                        break;
                    }
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            if (IsDimensionCommandCompleted)
            {
                IsDimensionCommandCompleted = false;
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.InactiveLayer, CurrentCanvas.NewDrawingObject ?? throw new UnreachableException("NewDrawingObject has no value."));
            }
            else
            {
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, CurrentCanvas.NewDrawingObject ?? throw new UnreachableException("NewDrawingObject has no value."));
            }
            CurrentCanvas.NewDrawingObject.CompleteDrawingOperation();
            CurrentCanvas.DoInvalidate();
        }

        private IDrawObject? CreateBetweenPoints(UnitPoint textPoint)
        {
            return Create(new Shared.Core.DimensionParameter(CommandParam.Point1, CommandParam.Point2, textPoint, DimensionType));
        }

        private IDrawObject? CreateFromObjects(UnitPoint textPoint)
        {
            Shared.Core.DimensionParameter parameter = new(CommandParam.Object1, CommandParam.Object2, textPoint, DimensionType);
            return parameter.DimensionObjects.IsNullOrEmpty() ? null : Create(parameter);
        }

        private IDrawObject? Create(Shared.Core.DimensionParameter parameter)
        {
            parameter.AssociatedIDrawObjects.AddRange(new[] { firstObjectId, secondObjectId }.Where(id => !string.IsNullOrEmpty(id)));
            parameter.AssociatedIDrawObjects = [.. parameter.AssociatedIDrawObjects.Distinct()];
            return ShapeFactory.CreateShape(CommonEnums.EShape.Dimension, parameter);
        }
    }
}
