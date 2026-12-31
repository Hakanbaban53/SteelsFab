using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Input;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Lead;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class SelectCommand : BaseCommand
    {

        public override CommonCanvas CurrentCanvas
        {
            get => base.CurrentCanvas;
            set
            {
                base.CurrentCanvas = value;
                EnableSnapOnCad();
            }
        }

        private List<IDrawObject>? HitList { get; set; }

        private IDrawObject? dragShape;

        private UnitPoint dragPressedAt;

        private UnitPoint dragFrom;

        private CornerRadiusDrag? radiusDrag;
        private SelectionResize? resize;

        public ICommand? ParentCommand { get; set; }

        public SelectCommand()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.Select;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Select;
            ParentCommand = null;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                ExecuteSelectionStep();
                ShowCommandStatus();
            }
        }

        public override void Execute(UnitPoint mousePoint)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                ExecuteSelectionStep();
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        private void ExecuteSelectionStep()
        {
            CommandEnums.CommandStatus status = CurrentOperationStatus;
            if (status == CommandEnums.CommandStatus.SelectStart)
            {
                HandlePointerDown();
            }
            else if (status == CommandEnums.CommandStatus.SelectMove)
            {
                UpdateSelectionRectangle();
            }
            else if (status == CommandEnums.CommandStatus.SelectEnd)
            {
                HandlePointerUp();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        HandlePointerDown();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        UpdateSelectionRectangle();
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        HandlePointerUp();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                HitList = hitList;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        HandlePointerDown();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        UpdateSelectionRectangle();
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        HandlePointerUp();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        /// <summary>How far the selection is being turned right now; null when it is not.</summary>
        internal double? TurnedBy => Turning?.Angle;

        /// <summary>The turn going on right now, for its frame and handle.</summary>
        internal SelectionRotate? Turning { get; private set; }

        /// <summary>Puts back what is being dragged; the selection stays.</summary>
        internal void GiveUpDrag()
        {
            radiusDrag?.Cancel();
            radiusDrag = null;
            resize?.Cancel();
            resize = null;
            Turning?.Cancel();
            Turning = null;
            dragShape = null;
        }

        public override void Cancel()
        {
            GiveUpDrag();
            CurrentCanvas.DataModel.DeselectedAllShapes();
            CurrentCanvas.DoInvalidate();
        }

        public override void ShowCommandStatus()
        {
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("SELECTSHAPE");
            string empty;
            if (CurrentCanvas is CamCanvas)
            {
                empty = (!((CamCanvas)CurrentCanvas).IsBevelEdgeSelectionModeOn) ? CurrentCanvas.GetStatusBarMessage("SELECT_OBJECT_PRESS_CTRL_FOR_MULTI_SELECTION_OR_RIGHT_CLICK_FOR_EDGE_SELECTION_MODE") : CurrentCanvas.GetStatusBarMessage("SELECT_EDGE_PRESS_CTRL_FOR_MULTI_SELECTION_OR_RIGHT_CLICK_FOR_OBJECT_SELECTION_MODE");
            }
            else
            {
                empty = CurrentCanvas.GetStatusBarMessage("SELECT_OBJECT_PRESS_CTRL_FOR_MULTI_SELECTION");
                if (CurrentCanvas.DataModel.SelectedCount == 1)
                {
                    IDrawObject drawObject = CurrentCanvas.DataModel.SelectedObjects.First();
                    statusBarMessage = string.Empty;
                    empty = (drawObject.ObjectType != CommonEnums.EShape.PolyLine) ? drawObject.GetInfoAsString() : ((PolyLineTool)drawObject).GetPointInfoAsString();
                }
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, empty);
        }

        private void EnableSnapOnCad()
        {
            if (CurrentCanvas is CadCanvas)
            {
                CaptureSnapPoint = true;
            }
        }

        /// <summary>Remembers the shape under the pointer, so that moving away with the button down drags it.</summary>
        private bool ArmDrag()
        {
            if (CurrentCanvas is not CadCanvas || CurrentCanvas.InputModifiers != KeyModifiers.None)
            {
                return false;
            }
            dragShape = CurrentCanvas.DataModel.GetHitObjects(CurrentCanvas, MousePoint).FirstOrDefault(shape => shape.CanEditInCad);
            dragFrom = ((CadCanvas)CurrentCanvas).PlaceOnGrid(MousePoint);
            return dragShape != null;
        }

        private bool HasDragged()
        {
            return PointHelper.Distance(dragPressedAt, MousePoint) > CurrentCanvas.CoOrdinateSys.CurrentSnapHitWidth;
        }

        private void StartDrag(IDrawObject shape, CommandEnums.CommandSenderType senderType)
        {
            dragShape = null;
            // Ask the selection list: a shape's own flag can be set without being in it, and moving needs it there.
            if (!CurrentCanvas.DataModel.SelectedObjects.Contains(shape))
            {
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                CurrentCanvas.DataModel.AddObjectToSelectedList(shape);
            }
            // Moving by whole grid steps keeps shapes drawn on the grid aligned to it.
            CadCanvas canvas = (CadCanvas)CurrentCanvas;
            UnitPoint to = canvas.PlaceOnGrid(MousePoint);
            MoveCommand move = new(CommonEnums.ECommandType.Move) { CommitsOnRelease = true };
            canvas.SetCommand(move);
            move.Execute(dragFrom, CommandEnums.CommandSenderType.MouseDown);
            move.Execute(to, senderType);
        }

        private void HandlePointerDown()
        {
            bool flag = false;
            bool isBevelEdgeSelectionModeOn = false;
            dragPressedAt = MousePoint;
            if (CurrentCanvas is CamCanvas wPFCamCanvas)
            {
                isBevelEdgeSelectionModeOn = wPFCamCanvas.IsBevelEdgeSelectionModeOn;
            }
            if (CurrentCanvas is CadCanvas cadCanvas && CurrentCanvas.InputModifiers == KeyModifiers.None &&
                ((radiusDrag = CornerRadiusDrag.Start(cadCanvas, MousePoint)) != null || (resize = SelectionResize.Start(cadCanvas, MousePoint)) != null ||
                (Turning = SelectionRotate.Start(cadCanvas, MousePoint)) != null))
            {
                CurrentOperationStatus = CommandEnums.CommandStatus.SelectMove;
                return;
            }
            if (!isBevelEdgeSelectionModeOn)
            {
                if (CurrentCanvas is CadCanvas && CurrentCanvas.MCommandHelper.HandleMouseDown(MousePoint, ref flag) && CurrentCanvas.InputModifiers != KeyModifiers.Control)
                {
                    if (CurrentCanvas.DataModel.ObjectToEdit is { ObjectType: not CommonEnums.EShape.Dimension } drawingObject)
                    {
                        if (CurrentCanvas.SetDrawingInputControl != null && CurrentCanvas.GetDrawingInputControl != null)
                        {
                            CurrentCanvas.SetCommand(new EditDrawingNodesCommand());
                            CurrentCanvas.NewDrawingObject = drawingObject;
                            CurrentCanvas.CurrentCommand.Execute();
                        }
                        else
                        {
                            CurrentCanvas.SetCommand(new EditNodeCommand());
                            CurrentCanvas.NewDrawingObject = drawingObject;
                        }
                    }
                }
                else if (!ArmDrag() && CurrentCanvas.SelectionRectangle == null)
                {
                    CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint);
                }
            }
            else if (CurrentCanvas.SelectionRectangle == null)
            {
                CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint);
            }
            CurrentOperationStatus = CommandEnums.CommandStatus.SelectMove;
        }

        private void UpdateSelectionRectangle()
        {
            if (radiusDrag != null)
            {
                radiusDrag.Move(MousePoint);
                return;
            }
            if (resize != null)
            {
                resize.Move(MousePoint);
                return;
            }
            if (Turning != null)
            {
                Turning.Move(MousePoint);
                return;
            }
            if (dragShape is { } shape && HasDragged())
            {
                StartDrag(shape, CommandEnums.CommandSenderType.MouseMove);
                return;
            }
            CurrentCanvas.SelectionRectangle?.SetMousePoint(new UnitPoint(MousePoint));
        }

        private void HandlePointerUp()
        {
            if (radiusDrag != null)
            {
                radiusDrag.Finish(MousePoint);
                radiusDrag = null;
                return;
            }
            if (resize != null)
            {
                resize.Finish(MousePoint);
                resize = null;
                return;
            }
            if (Turning != null)
            {
                Turning.Finish(MousePoint);
                Turning = null;
                return;
            }
            // A touch drag can arrive as a press and a release without moves in between.
            if (dragShape is { } shape && HasDragged())
            {
                StartDrag(shape, CommandEnums.CommandSenderType.MouseMove);
                CurrentCanvas.CurrentCommand.Execute(MousePoint, CommandEnums.CommandSenderType.MouseUp);
                return;
            }
            dragShape = null;
            CompleteSelection();
            if (CurrentCanvas.DataModel.SelectedCount == 1)
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
            }
            if (CurrentCanvas.DataModel.SelectedCount > 0 && CurrentCanvas is CamCanvas)
            {
                if (CurrentCanvas.InputModifiers != KeyModifiers.Control)
                {
                    if (IsSelectingBevelEdges() && ParentCommand == null)
                    {
                        RectangleF rectangleF = CurrentCanvas.SelectionRectangle?.ScreenRect() ?? RectangleF.Empty;
                        if (rectangleF != RectangleF.Empty)
                        {
                            CurrentCanvas.DataModel.RemoveSelectedObjects();
                        }
                        else if (rectangleF == RectangleF.Empty && CurrentCanvas.InputModifiers != KeyModifiers.Control)
                        {
                            CurrentCanvas.SetCommand(new BevelCommand());
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                            CurrentCanvas.CurrentCommand.Execute();
                        }
                    }
                    else if (ParentCommand is not null and DeleteBevelCommand)
                    {
                        CurrentCanvas.DoInvalidate();
                        ParentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        ParentCommand.Execute();
                    }
                    else
                    {
                        CurrentCanvas.SetCommand(new MoveCommand(CommonEnums.ECommandType.Move) { ReadiedBySelection = true });
                    }
                }
                CurrentCanvas.SelectionRectangle = null;
            }
            else if (ParentCommand != null && ParentCommand is SetEdgeCutModeCommand && !((SetEdgeCutModeCommand)ParentCommand).SelectedEdges.IsNullOrEmpty())
            {
                ParentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                ParentCommand.Execute();
            }
        }

        private void FinishSelectionRectangle()
        {
            _ = HitList;
            if (CurrentCanvas.SelectionRectangle != null)
            {
                _ = CurrentCanvas.SelectionRectangle.ScreenRect();
                ApplyRectangleSelection();
            }
        }

        private void CompleteSelection()
        {
            if (IsSelectingBevelEdges() && ParentCommand == null)
            {
                ApplyRectangleSelection();
            }
            else if (ParentCommand is not null and SetEdgeCutModeCommand)
            {
                if (CurrentCanvas.SelectionRectangle != null)
                {
                    RectangleF rectangleF = CurrentCanvas.SelectionRectangle.ScreenRect();
                    if (rectangleF != RectangleF.Empty)
                    {
                        List<IDrawObject>? list = GetBevelEdgeHits();
                        if (!list.IsNullOrEmpty())
                        {
                            ((SetEdgeCutModeCommand)ParentCommand).SelectedEdges = list;
                        }
                    }
                    else
                    {
                        ((SetEdgeCutModeCommand)ParentCommand).Execute(MousePoint, CommandEnums.CommandSenderType.MouseDown);
                    }
                    CurrentCanvas.SelectionRectangle = null;
                }
            }
            else if (IsSelectingBevelEdges() && ParentCommand is DeleteBevelCommand && CurrentCanvas.SelectionRectangle != null && CurrentCanvas.SelectionRectangle.ScreenRect() != RectangleF.Empty)
            {
                FinishSelectionRectangle();
            }
            else
            {
                if (HitList == null)
                {
                    return;
                }
                ZoomToErrorPart();
                ZoomToContourError();
                UpdateSelection([.. HitList.Distinct()]);
            }
            HitList = null;
        }

        private void ApplyRectangleSelection()
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas || CurrentCanvas.SelectionRectangle == null || !wPFCamCanvas.IsBevelEdgeSelectionModeOn)
            {
                return;
            }
            List<IDrawObject>? otherDrawObjects = null;
            if (CurrentCanvas.SelectionRectangle == null)
            {
                return;
            }
            RectangleF empty = CurrentCanvas.SelectionRectangle.ScreenRect();
            if (empty != RectangleF.Empty)
            {
                if (!HitList.IsNullOrEmpty())
                {
                    CommonEnums.SelectionRectangleType type = CurrentCanvas.SelectionRectangle.Type;
                    List<CAMShapeTool> list = [.. HitList.OfType<CAMShapeTool>()];
                    otherDrawObjects = (type != CommonEnums.SelectionRectangleType.LeftToRight) ? [.. CuttingOrderHelper.OrderCamShapesByStrategy(CommonEnums.CuttingStrategy.Strategy2, CommonEnums.AxisDirection.Negetive, CommonEnums.AxisDirection.Positive, list).OfType<IDrawObject>()] : [.. CuttingOrderHelper.OrderCamShapesByStrategy(CommonEnums.CuttingStrategy.Strategy2, CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Positive, list).OfType<IDrawObject>()];
                    empty = CurrentCanvas.SelectionRectangle.ScreenRect();
                }
                else
                {
                    GetRectangleHits(ref otherDrawObjects, ref empty);
                }
                if (!otherDrawObjects.IsNullOrEmpty())
                {
                    foreach (IDrawObject item in otherDrawObjects)
                    {
                        CAMShapeTool? cAMShapeTool = item as CAMShapeTool;
                        if (!string.IsNullOrEmpty(wPFCamCanvas.CurrentBevelCamShapeId) && wPFCamCanvas.CurrentBevelCamShapeId != (cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).UniqueID)
                        {
                            continue;
                        }
                        SelectEdgesInRectangle([.. (cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects], empty);
                        foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                        {
                            List<IDrawObject> drawObjects = [.. closedShapeInnerObject.CloseShapeParam.DrawingObjects];
                            SelectEdgesInRectangle(drawObjects, empty);
                        }
                        if (CurrentCanvas.DataModel.SelectedCount > 0 && wPFCamCanvas.CurrentBevelCamShapeId != cAMShapeTool.UniqueID)
                        {
                            IDrawObject drawObject = CurrentCanvas.DataModel.SelectedObjects.First();
                            UnitPoint midPoint = ShapeHelper.GetMidPoint(drawObject);
                            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(CurrentCanvas as CamCanvas, midPoint, includeBevels: false);
                            if (@class != null)
                            {
                                wPFCamCanvas.CurrentBevelCamShapeId = @class.CamShape.UniqueID;
                            }
                        }
                    }
                    if (CurrentCanvas.DataModel.SelectedCount == 0)
                    {
                        wPFCamCanvas.CurrentBevelCamShapeId = string.Empty;
                    }
                }
                else if (empty != RectangleF.Empty)
                {
                    CurrentCanvas.DataModel.RemoveSelectedObjects();
                    wPFCamCanvas.CurrentBevelCamShapeId = string.Empty;
                }
            }
            if (empty == RectangleF.Empty)
            {
                if (HitList.IsNullOrEmpty())
                {
                    ShapeFinder.ShapeHit? class2 = ShapeFinder.FindBorderHit(CurrentCanvas as CamCanvas, MousePoint, includeBevels: false);
                    if (class2 == null)
                    {
                        return;
                    }
                    HitList = [class2.CamShape];
                }
                CAMShapeTool? camShape = HitList.First() as CAMShapeTool;
                ToggleEdgeSelection(camShape);
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                CurrentCanvas.SelectionRectangle = null;
            }
            HitList = null;
        }

        private void SelectEdgesInRectangle(List<IDrawObject> drawObjects, RectangleF rectangleF)
        {
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (!IsSelectableEdge(drawObject) || !drawObject.GetBoundingRect().IntersectsWith(rectangleF))
                {
                    continue;
                }
                Envelope envelope = new(rectangleF.X, rectangleF.Y, rectangleF.Right, rectangleF.Bottom);
                Envelope otherEnvelope = drawObject.GetEnvelope();
                if (RTreeExternalSearchMethods.IsDrawObjectIntersectsWithEnvelopeForSelection(drawObject, envelope, includeInner: true) || envelope.Contains(otherEnvelope))
                {
                    if (!((DataModel)CurrentCanvas.DataModel).IsObjectSelected(drawObject))
                    {
                        CurrentCanvas.DataModel.AddObjectToSelectedList(drawObject);
                    }
                    else
                    {
                        CurrentCanvas.DataModel.RemoveFromSelectedObjectList(drawObject);
                    }
                    CurrentCanvas.DoInvalidate();
                }
            }
        }

        private void GetRectangleHits(ref List<IDrawObject>? drawObjects, ref RectangleF rectangleF)
        {
            if (CurrentCanvas.SelectionRectangle != null)
            {
                rectangleF = CurrentCanvas.SelectionRectangle.ScreenRect();
                CommonEnums.SelectionRectangleType type = CurrentCanvas.SelectionRectangle.Type;
                drawObjects = [.. CurrentCanvas.DataModel.GetHitObjects(rectangleF, CommonEnums.SelectionRectangleType.RightToLeft, isSearchInnerEdgeInRange: true)];
                List<CAMShapeTool> list = [.. drawObjects.OfType<CAMShapeTool>()];
                drawObjects = type == CommonEnums.SelectionRectangleType.LeftToRight
                    ? [.. CuttingOrderHelper.OrderCamShapesByStrategy(CommonEnums.CuttingStrategy.Strategy2, CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Positive, list).OfType<IDrawObject>()]
                    : [.. CuttingOrderHelper.OrderCamShapesByStrategy(CommonEnums.CuttingStrategy.Strategy2, CommonEnums.AxisDirection.Negetive, CommonEnums.AxisDirection.Positive, list).OfType<IDrawObject>()];
            }
        }

        private List<IDrawObject>? GetBevelEdgeHits()
        {
            if (CurrentCanvas is CamCanvas wPFCamCanvas && CurrentCanvas.SelectionRectangle != null)
            {
                List<IDrawObject>? otherDrawObjects = null;
                RectangleF rectangleF = RectangleF.Empty;
                List<IDrawObject> drawObjects = [];
                if (!HitList.IsNullOrEmpty())
                {
                    if (CurrentCanvas.SelectionRectangle == null)
                    {
                        return null;
                    }
                    _ = CurrentCanvas.SelectionRectangle.Type;
                    rectangleF = CurrentCanvas.SelectionRectangle.ScreenRect();
                    otherDrawObjects = HitList;
                }
                else
                {
                    TakeSelectionRectangle(ref otherDrawObjects, ref rectangleF);
                }
                if (!otherDrawObjects.IsNullOrEmpty())
                {
                    foreach (IDrawObject item in otherDrawObjects)
                    {
                        CAMShapeTool? cAMShapeTool = item as CAMShapeTool;
                        PartSelectionHelper.HandleRectangleSelectionWithEdges([.. (cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects], rectangleF, ref drawObjects);
                        foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                        {
                            List<IDrawObject> list = [.. closedShapeInnerObject.CloseShapeParam.DrawingObjects];
                            PartSelectionHelper.HandleRectangleSelectionWithEdges(list, rectangleF, ref drawObjects);
                        }
                        if (CurrentCanvas.DataModel.SelectedCount > 0 && wPFCamCanvas.CurrentBevelCamShapeId != cAMShapeTool.UniqueID)
                        {
                            IDrawObject drawObject = CurrentCanvas.DataModel.SelectedObjects.First();
                            UnitPoint midPoint = ShapeHelper.GetMidPoint(drawObject);
                            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(CurrentCanvas as CamCanvas, midPoint, includeBevels: false);
                            if (@class != null)
                            {
                                wPFCamCanvas.CurrentBevelCamShapeId = @class.CamShape.UniqueID;
                            }
                        }
                    }
                    if (CurrentCanvas.DataModel.SelectedCount == 0)
                    {
                        wPFCamCanvas.CurrentBevelCamShapeId = string.Empty;
                    }
                }
                HitList = null;
                return drawObjects;
            }
            return null;
        }

        private void TakeSelectionRectangle(ref List<IDrawObject>? drawObjects, ref RectangleF rectangleF)
        {
            if (CurrentCanvas.SelectionRectangle != null)
            {
                rectangleF = CurrentCanvas.SelectionRectangle.ScreenRect();
                _ = CurrentCanvas.SelectionRectangle.Type;
                CurrentCanvas.SelectionRectangle = null;
                drawObjects = [.. CurrentCanvas.DataModel.GetHitObjects(rectangleF, CommonEnums.SelectionRectangleType.RightToLeft, isSearchInnerEdgeInRange: true)];
            }
        }

        private void UpdateSelection(ICollection<IDrawObject> drawObjects)
        {
            bool flag = CurrentCanvas.InputModifiers == KeyModifiers.Shift;
            bool isControlPressed = CurrentCanvas.InputModifiers == KeyModifiers.Control;
            int num = 0;
            if (drawObjects != null)
            {
                num = drawObjects.Count;
            }
            bool hadSelection = CurrentCanvas.DataModel.SelectedObjects.Any();
            if (isControlPressed && num > 0)
            {
                DataModel? dataModel = CurrentCanvas.DataModel as DataModel;
                // A box drawn by a finger only adds, so that a second box does not undo the first.
                bool onlyAdds = CurrentCanvas.IsMultiSelecting && HasDragged();
                foreach (IDrawObject item in drawObjects ?? throw new UnreachableException("drawObjects has no value."))
                {
                    if ((dataModel ?? throw new UnreachableException("dataModel has no value.")).IsObjectSelected(item))
                    {
                        if (!onlyAdds)
                        {
                            dataModel.RemoveFromSelectedObjectList(item);
                        }
                    }
                    else
                    {
                        dataModel.AddObjectToSelectedList(item);
                    }
                }
            }
            if (flag && num > 0)
            {
                foreach (IDrawObject drawobject in drawObjects ?? throw new UnreachableException("drawObjects has no value."))
                {
                    CurrentCanvas.DataModel.AddObjectToSelectedList(drawobject);
                }
            }
            if (!flag && !isControlPressed && num == 1 && CurrentCanvas.DataModel.SelectedCount == 1 &&
                (drawObjects ?? throw new UnreachableException("drawObjects has no value.")).First() == CurrentCanvas.DataModel.SelectedObjects.First())
            {
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                return;
            }
            if (!flag && !isControlPressed && num > 0)
            {
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                foreach (IDrawObject drawObject in drawObjects ?? throw new UnreachableException("drawObjects has no value."))
                {
                    CurrentCanvas.DataModel.AddObjectToSelectedList(drawObject);
                }
            }
            if (!flag && !isControlPressed && num == 0 && hadSelection)
            {
                CurrentCanvas.DataModel.RemoveSelectedObjects();
            }
        }

        private bool IsSelectingBevelEdges()
        {
            return CurrentCanvas is CamCanvas wPFCamCanvas && wPFCamCanvas.IsBevelEdgeSelectionModeOn;
        }

        private void ToggleEdgeSelection(CAMShapeTool? camShape)
        {
            IDrawObject? drawObject = FindEdgeAt(camShape, MousePoint);
            if (drawObject != null)
            {
                if (((DataModel)CurrentCanvas.DataModel).IsObjectSelected(drawObject))
                {
                    CurrentCanvas.DataModel.RemoveFromSelectedObjectList(drawObject);
                }
                else
                {
                    CurrentCanvas.DataModel.AddObjectToSelectedList(drawObject);
                }
                CurrentCanvas.DoInvalidate();
            }
        }

        private IDrawObject? FindEdgeAt(CAMShapeTool? camShape, UnitPoint unitPoint)
        {
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            if (!(wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).IsBevelEdgeSelectionModeOn)
            {
                return camShape;
            }
            if (!string.IsNullOrEmpty(wPFCamCanvas.CurrentBevelCamShapeId) && CurrentCanvas.DataModel.SelectedCount > 0 && (camShape ?? throw new UnreachableException("camShape has no value.")).UniqueID != wPFCamCanvas.CurrentBevelCamShapeId)
            {
                return null;
            }
            wPFCamCanvas.CurrentBevelCamShapeId = (camShape ?? throw new UnreachableException("camShape has no value.")).UniqueID;
            foreach (IDrawObject drawingObject in camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                if (IsSelectableEdge(drawingObject) && drawingObject.PointInObject(wPFCamCanvas, unitPoint))
                {
                    return drawingObject;
                }
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject otherDrawingObject in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    if (IsSelectableEdge(otherDrawingObject) && otherDrawingObject.PointInObject(wPFCamCanvas, unitPoint))
                    {
                        return otherDrawingObject;
                    }
                }
            }
            return null;
        }

        private static bool IsSelectableEdge(IDrawObject drawObject)
        {
            return drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop && (!LeadHelper.HasMicroJoint(drawObject) || LeadHelper.IsBevelMicroJoint(drawObject));
        }

        private void ZoomToErrorPart()
        {
            if (CurrentCanvas is null or not CadCanvas)
            {
                return;
            }
            CAMShapeTool? cAMShapeTool = FindErrorPartAtMouse();
            if (cAMShapeTool != null)
            {
                ZoomWindowCommand zoomWindowCommand = new()
                {
                    CurrentCanvas = CurrentCanvas
                };
                RectangleF boundingBox = cAMShapeTool.BoundingBox;
                boundingBox.Inflate(boundingBox.Width * 2.0, boundingBox.Height * 2.0);
                zoomWindowCommand.ZoomParticularBoundingArea(boundingBox);
            }
        }

        private void ZoomToContourError()
        {
            if (CurrentCanvas is null or not CadCanvas)
            {
                return;
            }
            ContourErrorTool? errorToolV = FindContourErrorAtMouse();
            if (errorToolV != null)
            {
                ZoomWindowCommand zoomWindowCommand = new()
                {
                    CurrentCanvas = CurrentCanvas
                };
                RectangleF boundingRect = errorToolV.GetBoundingRect();
                boundingRect.Inflate(boundingRect.Width * 2.0, boundingRect.Height * 2.0);
                zoomWindowCommand.ZoomParticularBoundingArea(boundingRect);
            }
        }

        private ContourErrorTool? FindContourErrorAtMouse()
        {
            List<ContourErrorTool> list = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ContourErrorTool>()];
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            int num = 0;
            ContourErrorTool errorToolV;
            while (true)
            {
                if (num < list.Count)
                {
                    errorToolV = list[num];
                    if (errorToolV?.ErrorParameter.OverlayGeometry?.FillContains(CanvasContour.ToContourPoint(MousePoint)) == true)
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return null;
            }
            return errorToolV;
        }

        private CAMShapeTool? FindErrorPartAtMouse()
        {
            List<ErrorTool> list = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ErrorTool>()];
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            for (int i = 0; i < list.Count; i++)
            {
                ErrorTool errorTool = list[i];
                if (errorTool == null || errorTool.ErrorParam.ShapesToDrawError.IsNullOrEmpty())
                {
                    continue;
                }
                List<CAMShapeTool> camShapes = [.. errorTool.ErrorParam.ShapesToDrawError.OfType<CAMShapeTool>()];
                if (camShapes.IsNullOrEmpty())
                {
                    continue;
                }
                for (int j = 0; j < camShapes.Count; j++)
                {
                    CAMShapeTool cAMShapeTool = camShapes[j];
                    if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInsideContour(MousePoint))
                    {
                        return cAMShapeTool;
                    }
                }
            }
            return null;
        }
    }
}
