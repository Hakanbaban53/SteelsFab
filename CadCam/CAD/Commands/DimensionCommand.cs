using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class DimensionCommand : BaseCommand
    {
        private string string_0 = string.Empty;

        private string string_1 = string.Empty;

        [field: CompilerGenerated]
        private bool IsDimensionCommandCompleted
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        private DimensionParameter CommandParam { get; set; }

        public CommonEnums.DimensionType DimensionType { get; } = CommonEnums.DimensionType.Horizontal;

        public DimensionCommand()
        {
            CaptureSnapPoint = true;
            CommandParam = new DimensionParameter();
        }

        public DimensionCommand(CommandEnums.CommandType commandType0)
        {
            CaptureSnapPoint = true;
            CommandParam = new DimensionParameter();
            switch (commandType0)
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
                Method0();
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
                        Method2(MousePoint);
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        Method0();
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
            if (CanExecute())
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseMove:
                        Method2(MousePoint);
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        Method0();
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

        public override void Cancel()
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3 && CurrentCanvas.NewDrawingObject != null && CurrentCanvas.NewDrawingObject.ObjectType == CommonEnums.EShape.Dimension)
            {
                IDrawObject? drawObject = CurrentCanvas.DataModel.BackgroundLayer.Objects.FirstOrDefault(idrawObject_0 => idrawObject_0.Id == CurrentCanvas.NewDrawingObject.Id);
                if (drawObject != null)
                {
                    CurrentCanvas.DataModel.DeleteObject(drawObject);
                }
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string string_2 = string.Empty;
            switch (DimensionType)
            {
                case CommonEnums.DimensionType.Horizontal:
                    string_2 = CurrentCanvas.GetStatusBarMessage("HORIZONTAL_DIMENSION");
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
                            string_2 = string.Empty;
                            string_ = string.Empty;
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.DimensionType.Vertical:
                    string_2 = CurrentCanvas.GetStatusBarMessage("VERTICAL_DIMENSION");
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
                            string_2 = string.Empty;
                            string_ = string.Empty;
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.DimensionType.Align:
                    string_2 = CurrentCanvas.GetStatusBarMessage("POLAR_DIMENSION");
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
                            string_2 = string.Empty;
                            string_ = string.Empty;
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.DimensionType.Angular:
                    string_2 = CurrentCanvas.GetStatusBarMessage("ANGULAR_DIMENSION");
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
                            string_ = string.Empty;
                            string_2 = string.Empty;
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.DimensionType.Diameter:
                    string_2 = CurrentCanvas.GetStatusBarMessage("DIAMETER_DIMENSION");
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
                            string_2 = string.Empty;
                            break;
                        case CommandEnums.CommandStatusExtended.None:
                        case CommandEnums.CommandStatusExtended.Select:
                        case CommandEnums.CommandStatusExtended.EditProperty:
                        case CommandEnums.CommandStatusExtended.Step2:
                        case CommandEnums.CommandStatusExtended.Step4:
                        default:
                            break;
                    }
                    break;
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(string_2, string_);
        }

        private void Method0()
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
                                IDrawObject? drawObject3 = Method_1(unitPoint);
                                if (drawObject3 != null)
                                {
                                    string_0 = drawObject3.Id;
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
                                IDrawObject? drawObject2 = Method_1(unitPoint);
                                if (drawObject2 != null)
                                {
                                    string_0 = drawObject2.Id;
                                    double hitWidth = CurrentCanvas.MCoOrdinateSystem.GetHitWidth();
                                    drawObject2 = AngularDimensionHelper.GetLineObjectFromIdrawObject(drawObject2, unitPoint, hitWidth);
                                    if (drawObject2 != null)
                                    {
                                        drawObject2 = ShapeHelper.CloneDrawingObjectWithSameId(drawObject2);
                                        CommandParam.Object1 = drawObject2;
                                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                                    }
                                }
                                break;
                            }
                        case CommonEnums.DimensionType.Diameter:
                            {
                                IDrawObject? drawObject = Method_1(unitPoint);
                                if (drawObject != null)
                                {
                                    if (drawObject.ObjectType is not CommonEnums.EShape.Arc and not CommonEnums.EShape.Curve and not CommonEnums.EShape.Circle)
                                    {
                                        _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SPECIFY_CURVED_OBJECT"), CommonFunction.GetUIMessage("DIAMETER_DIMENSION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                                        break;
                                    }
                                    drawObject = ShapeHelper.CloneDrawingObjectWithSameId(drawObject);
                                    CommandParam.Object1 = drawObject;
                                    string_0 = drawObject.Id;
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
                                IDrawObject? drawObject5 = Method_1(unitPoint);
                                if (drawObject5 != null)
                                {
                                    string_1 = drawObject5.Id;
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
                                IDrawObject? drawObject4 = Method_1(unitPoint);
                                if (drawObject4 != null)
                                {
                                    string_1 = drawObject4.Id;
                                    drawObject4 = AngularDimensionHelper.GetLineObjectFromIdrawObject(drawObject4, unitPoint, CurrentCanvas.MCoOrdinateSystem.GetHitWidth());
                                    if (drawObject4 != null)
                                    {
                                        drawObject4 = ShapeHelper.CloneDrawingObjectWithSameId(drawObject4);
                                        CommandParam.Object2 = drawObject4;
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
                    CurrentCanvas.DataModel.BackgroundLayer.Objects.Where(idrawObject_0 => idrawObject_0.ObjectType != CommonEnums.EShape.ErrorTool).ToList().ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
                    Method2(unitPoint);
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

        private IDrawObject? Method_1(UnitPoint unitPoint_1)
        {
            if (CurrentCanvas is CadCanvas)
            {
                foreach (IDrawObject activeDrawingObject in CurrentCanvas.DataModel.ActiveDrawingObjects)
                {
                    if (activeDrawingObject.PointInObject(CurrentCanvas, unitPoint_1))
                    {
                        return activeDrawingObject;
                    }
                }
            }
            else if (CurrentCanvas is CamCanvas)
            {
                List<IDrawObject> hitObjects = CurrentCanvas.DataModel.GetHitObjects(CurrentCanvas, CurrentCanvas.DataModel.ActiveLayer, unitPoint_1);
                if (hitObjects.IsNullOrEmpty() || hitObjects[0] is not CAMShapeTool cAMShapeTool)
                {
                    return null;
                }
                foreach (IDrawObject drawingObject in cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
                {
                    if (drawingObject.PointInObject(CurrentCanvas, unitPoint_1))
                    {
                        return drawingObject;
                    }
                }
                foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    if (!closedShapeInnerObject.PointInObject(CurrentCanvas, unitPoint_1))
                    {
                        continue;
                    }
                    foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                    {
                        if (drawingObject2.PointInObject(CurrentCanvas, unitPoint_1))
                        {
                            return drawingObject2;
                        }
                    }
                }
            }
            return null;
        }

        private void Method2(UnitPoint unitPoint_1)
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
                        IDrawObject? drawObject3 = Method3(unitPoint_1);
                        if (drawObject3 == null)
                        {
                            return;
                        }
                        CurrentCanvas.NewDrawingObject = drawObject3;
                        break;
                    }
                case CommonEnums.DimensionType.Angular:
                    {
                        IDrawObject? drawObject2 = Method4(unitPoint_1);
                        if (drawObject2 == null)
                        {
                            _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("LINES_ARE_PARALLEL"), CommonFunction.GetUIMessage("ANGULAR_DIMENSION"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                            CurrentCanvas.SetCommand(new DimensionCommand(CommandEnums.CommandType.DimensionAngular));
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                            SetCurrentCommandStatusInitially();
                            return;
                        }
                        CurrentCanvas.NewDrawingObject = drawObject2;
                        break;
                    }
                case CommonEnums.DimensionType.Diameter:
                    {
                        IDrawObject? drawObject = Method4(unitPoint_1);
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

        private IDrawObject? Method3(UnitPoint unitPoint_1)
        {
            Shared.Core.DimensionParameter dimensionParameter = new(CommandParam.Point1, CommandParam.Point2, unitPoint_1, DimensionType);
            if (!string.IsNullOrEmpty(string_0))
            {
                dimensionParameter.AssociatedIDrawObjects.Add(string_0);
            }
            if (!string.IsNullOrEmpty(string_1))
            {
                dimensionParameter.AssociatedIDrawObjects.Add(string_1);
            }
            dimensionParameter.AssociatedIDrawObjects = [.. dimensionParameter.AssociatedIDrawObjects.Distinct()];
            return ShapeFactory.CreateShape(CommonEnums.EShape.Dimension, dimensionParameter);
        }

        private IDrawObject? Method4(UnitPoint unitPoint_1)
        {
            Shared.Core.DimensionParameter dimensionParameter = new(CommandParam.Object1, CommandParam.Object2, unitPoint_1, DimensionType);
            if (dimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                return null;
            }
            if (!string.IsNullOrEmpty(string_0))
            {
                dimensionParameter.AssociatedIDrawObjects.Add(string_0);
            }
            if (!string.IsNullOrEmpty(string_1))
            {
                dimensionParameter.AssociatedIDrawObjects.Add(string_1);
            }
            dimensionParameter.AssociatedIDrawObjects = [.. dimensionParameter.AssociatedIDrawObjects.Distinct()];
            return ShapeFactory.CreateShape(CommonEnums.EShape.Dimension, dimensionParameter);
        }
    }
}
