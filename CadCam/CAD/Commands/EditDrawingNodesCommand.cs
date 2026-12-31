using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using Avalonia.Input;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class EditDrawingNodesCommand : BaseCommand
    {
        private sealed class JoinedNodeEdit(NodeEdit selected, IReadOnlyList<NodeEdit> startNeighbors, IReadOnlyList<NodeEdit> endNeighbors)
        {
            public NodeEdit Selected { get; } = selected;
            public IReadOnlyList<NodeEdit> StartNeighbors { get; } = startNeighbors;
            public IReadOnlyList<NodeEdit> EndNeighbors { get; } = endNeighbors;
        }

        private sealed class NodeEdit
        {
            public required int PointIndex { get; init; }
            public required UnitPoint OriginalPoint { get; init; }
            public required IDrawObject DrawingObject { get; init; }
            public required IShapeParameter OriginalParameter { get; init; }
            public required CommonEnums.DrawingObjectPointType PointType { get; init; }
            public CommonEnums.EShape ShapeType => DrawingObject.ObjectType;
        }

        private NodeEdit? singleEdit;
        private JoinedNodeEdit? joinedEdit;
        private UcDrawingInputControlBase? inputControl;
        private IDrawObject? editedDrawing;
        private ICanvasLayer? originalLayer;

        public EditDrawingNodesCommand()
        {
            CaptureSnapPoint = true;
            CanCompleteExecution = true;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                BeginEdit();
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
                        CommitEdit();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        PreviewEdit();
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        // Releasing after a drag places the node; after a plain click it keeps following the pointer.
                        if (HasDraggedNode())
                        {
                            PlaceDraggedNode();
                        }
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            Execute(mousePoint, commandSenderType);
        }

        /// <summary>Commits a dragged node and leaves the shape selected, ready for the next drag.</summary>
        private void PlaceDraggedNode()
        {
            if (editedDrawing is not { } edited)
            {
                return;
            }
            CommitEdit();
            SelectCommand select = new();
            CurrentCanvas.SetCommand(select);
            CurrentCanvas.DataModel.AddObjectToSelectedList(edited);
            select.ShowCommandStatus();
            CurrentCanvas.DoInvalidate();
        }

        private bool HasDraggedNode()
        {
            return (singleEdit ?? joinedEdit?.Selected) is { } node
                && PointHelper.Distance(node.OriginalPoint, MousePoint) > CurrentCanvas.CoOrdinateSys.CurrentSnapHitWidth;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.KeySenderType keySenderType, Key key)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (keySenderType == CommandEnums.KeySenderType.KeyDown)
                {
                    CompleteFromKey(key);
                }
            }
        }

        public override void Complete()
        {
            CompleteFromKey(Key.Enter);
        }

        public override void Cancel()
        {
            if (singleEdit != null)
            {
                RestoreNode(singleEdit);
            }
            else if (joinedEdit != null)
            {
                RestoreNode(joinedEdit.Selected);
                foreach (NodeEdit neighbor in joinedEdit.StartNeighbors)
                {
                    RestoreNode(neighbor);
                }
                foreach (NodeEdit neighbor in joinedEdit.EndNeighbors)
                {
                    RestoreNode(neighbor);
                }
            }
            FinishEdit();
        }

        private void BeginEdit()
        {
            if (editedDrawing != null || CurrentCanvas.NewDrawingObject is not { } drawing
                || CurrentCanvas.SetDrawingInputControl is not { } setInputControl
                || CurrentCanvas.GetDrawingInputControl is not { } getInputControl)
            {
                return;
            }

            if (drawing.ObjectType == CommonEnums.EShape.JoinTool)
            {
                if (drawing.ShapeParam is not JointToolParameter joint || FindJoinedEdit(joint.DrawingObjects) is not { } selected)
                {
                    return;
                }
                joinedEdit = selected;
            }
            else
            {
                singleEdit = CaptureNode(drawing);
            }

            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            setInputControl(drawing.ObjectType, CommonEnums.ECommandType.EditNode, CurrentCommandStatusExtended);
            if (getInputControl() is { } control)
            {
                inputControl = control;
                if (singleEdit != null)
                {
                    ConfigureSingleInput(singleEdit, control);
                }
                else if (joinedEdit != null)
                {
                    ConfigureJoinedInput(joinedEdit.Selected, control);
                }
            }

            editedDrawing = drawing;
            originalLayer = drawing.ShapeParam.Layer;
            originalLayer?.DeleteObject(drawing);
        }

        private void ConfigureSingleInput(NodeEdit node, UcDrawingInputControlBase control)
        {
            switch (node.DrawingObject)
            {
                case { ObjectType: CommonEnums.EShape.Point }:
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                    break;
                case { ObjectType: CommonEnums.EShape.Spline }:
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, node.OriginalPoint, node.DrawingObject);
                    CreateGuideLine(node.OriginalPoint);
                    break;
                case { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line }:
                    {
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, (node.PointIndex == 0) ? line.EndPoint : line.StartPoint, node.DrawingObject);
                        CreateGuideLine(node.DrawingObject.ShapeParam.Points[node.PointIndex]);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle }:
                    {
                        UnitPoint centerPoint = circle.CenterPoint;
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                        CreateGuideLine(centerPoint);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc }:
                    {
                        UnitPoint centerPoint = arc.CenterPoint;
                        switch (node.PointIndex)
                        {
                            case 1:
                                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                                break;
                            case 2:
                                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                                break;
                            case 3:
                                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step4;
                                break;
                            default:
                                break;
                        }
                        control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                        CreateGuideLine(centerPoint);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Rectangle, ShapeParam: RectangleParameter rectangle }:
                    {
                        UnitPoint mousePoint = UnitPoint.Empty;
                        switch (node.PointIndex)
                        {
                            case 0:
                                mousePoint = rectangle.EndPoint;
                                break;
                            case 1:
                            case 2:
                                mousePoint = rectangle.StartPoint;
                                break;
                            case 3:
                                mousePoint = rectangle.FirstPoint;
                                break;
                            case 4:
                                mousePoint = rectangle.SecondPoint;
                                break;
                            default:
                                break;
                        }
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, mousePoint, node.DrawingObject);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Ellipse, ShapeParam: EllipseParameter ellipse }:
                    {
                        UnitPoint centerPoint = ellipse.CenterPoint;
                        CurrentCommandStatusExtended = node.PointIndex == 2 ? CommandEnums.CommandStatusExtended.Step3 : CommandEnums.CommandStatusExtended.Step2;
                        control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.PolyLine }:
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, node.OriginalPoint, node.DrawingObject);
                    CreateGuideLine(node.OriginalPoint);
                    break;
                case { ObjectType: CommonEnums.EShape.Polygon, ShapeParam: PolygonParameter polygon }:
                    {
                        UnitPoint centerPoint = polygon.CenterPoint;
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                        CreateGuideLine(centerPoint);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Arc3, ShapeParam: Arc3Parameter otherArc }:
                    {
                        UnitPoint centerPoint = otherArc.CenterPoint;
                        if (otherArc.IsArc2())
                        {
                            switch (node.PointIndex)
                            {
                                case 0:
                                case 1:
                                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, node.OriginalPoint, node.DrawingObject);
                                    CreateGuideLine(node.OriginalPoint);
                                    break;
                                case 2:
                                case 3:
                                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                                    CreateGuideLine(centerPoint);
                                    break;
                                default:
                                    break;
                            }
                        }
                        else
                        {
                            switch (node.PointIndex)
                            {
                                case 1:
                                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                                    CreateGuideLine(centerPoint);
                                    break;
                                case 0:
                                case 2:
                                case 3:
                                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, node.OriginalPoint, node.DrawingObject);
                                    CreateGuideLine(node.OriginalPoint);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
        }

        private void ConfigureJoinedInput(NodeEdit node, UcDrawingInputControlBase control)
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
            switch (node.DrawingObject)
            {
                case { ObjectType: CommonEnums.EShape.Spline }:
                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, node.OriginalPoint, node.DrawingObject);
                    CreateGuideLine(node.OriginalPoint);
                    break;
                case { ObjectType: CommonEnums.EShape.Line }:
                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, node.OriginalPoint, node.DrawingObject);
                    CreateGuideLine(node.OriginalPoint);
                    break;
                case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle }:
                    {
                        UnitPoint centerPoint = circle.CenterPoint;
                        control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                        CreateGuideLine(centerPoint);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc }:
                    {
                        UnitPoint centerPoint = arc.CenterPoint;
                        switch (node.PointIndex)
                        {
                            case 1:
                                control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                                CreateGuideLine(centerPoint);
                                break;
                            case 2:
                            case 3:
                                control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, node.OriginalPoint, node.DrawingObject);
                                CreateGuideLine(node.OriginalPoint);
                                break;
                            default:
                                break;
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Rectangle }:
                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, node.OriginalPoint, node.DrawingObject);
                    break;
                case { ObjectType: CommonEnums.EShape.Ellipse, ShapeParam: EllipseParameter ellipse }:
                    {
                        UnitPoint centerPoint = ellipse.CenterPoint;
                        control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.PolyLine }:
                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, node.OriginalPoint, node.DrawingObject);
                    CreateGuideLine(node.OriginalPoint);
                    break;
                case { ObjectType: CommonEnums.EShape.Polygon, ShapeParam: PolygonParameter polygon }:
                    {
                        UnitPoint centerPoint = polygon.CenterPoint;
                        control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                        CreateGuideLine(centerPoint);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Arc3, ShapeParam: Arc3Parameter otherArc }:
                    {
                        UnitPoint centerPoint = otherArc.CenterPoint;
                        if (otherArc.IsArc2())
                        {
                            switch (node.PointIndex)
                            {
                                case 0:
                                case 1:
                                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, node.OriginalPoint, node.DrawingObject);
                                    CreateGuideLine(node.OriginalPoint);
                                    break;
                                case 2:
                                case 3:
                                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                                    CreateGuideLine(centerPoint);
                                    break;
                                default:
                                    break;
                            }
                        }
                        else
                        {
                            switch (node.PointIndex)
                            {
                                case 1:
                                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, node.DrawingObject);
                                    CreateGuideLine(centerPoint);
                                    break;
                                case 0:
                                case 2:
                                case 3:
                                    control.OnMouseLeftButtonDown(CurrentCommandStatusExtended, node.OriginalPoint, node.DrawingObject);
                                    CreateGuideLine(node.OriginalPoint);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
        }

        private void CommitEdit()
        {
            if (editedDrawing is not { } drawing)
            {
                return;
            }

            if (singleEdit is { } node)
            {
                CommitSingleEdit(node);
            }
            else if (joinedEdit is { } joined)
            {
                CommitJoinedEdit(joined);
            }

            drawing.ShapeParam.SetDirty(isDirty: true);
            FinishEdit();
        }

        private void CommitSingleEdit(NodeEdit node)
        {
            IDrawObject drawing = node.DrawingObject;
            UnitPoint point = UndoRedoHelper.GetPointToEdit(drawing.ShapeParam, node.PointIndex);
            RoundRadius(drawing);
            if (inputControl is { } control)
            {
                point = control.GetMousePoint(CurrentCommandStatusExtended, MousePoint, drawing);
                _ = drawing.OnMouseDown(CurrentCanvas, point);
            }
            CurrentCanvas.DataModel.SetUndoRedoEditedNode(drawing.Id, node.PointIndex, node.OriginalPoint, point);
            drawing.UpdateInRTree();
        }

        private void CommitJoinedEdit(JoinedNodeEdit joined)
        {
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            NodeEdit node = joined.Selected;
            IDrawObject drawing = node.DrawingObject;
            UnitPoint point = UndoRedoHelper.GetPointToEdit(drawing.ShapeParam, node.PointIndex);
            RoundRadius(drawing);
            if (inputControl is { } control)
            {
                point = control.GetMousePoint(CurrentCommandStatusExtended, MousePoint, drawing);
                ApplyJoinedNode(node, point, commit: true);
            }

            RecordJoinedEdit(node);
            ApplyNeighbors(joined.StartNeighbors, node, CommonEnums.DrawingObjectPointType.StartPoint, point, commit: true);
            ApplyNeighbors(joined.EndNeighbors, node, CommonEnums.DrawingObjectPointType.EndPoint, point, commit: true);
            CurrentCanvas.DataModel.UpdateRTree();
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void PreviewEdit()
        {
            if (editedDrawing is not { } drawing || (singleEdit ?? joinedEdit?.Selected) is not { } node)
            {
                return;
            }

            RoundRadius(node.DrawingObject);
            if (inputControl is { } control)
            {
                MousePoint = control.GetMousePoint(CurrentCommandStatusExtended, MousePoint, node.DrawingObject);
            }
            if (joinedEdit is { } joined)
            {
                ApplyJoinedNode(node, MousePoint, commit: false);
                ApplyNeighbors(joined.StartNeighbors, node, CommonEnums.DrawingObjectPointType.StartPoint, MousePoint, commit: false);
                ApplyNeighbors(joined.EndNeighbors, node, CommonEnums.DrawingObjectPointType.EndPoint, MousePoint, commit: false);
            }
            else
            {
                node.DrawingObject.OnMouseMove(CurrentCanvas, MousePoint);
            }

            // The values read the shape, so they are asked again after it changed.
            _ = inputControl?.GetMousePoint(CurrentCommandStatusExtended, MousePoint, node.DrawingObject);
            UpdateGuideLine(isTemporary: false, MousePoint);
            CurrentCanvas.SetStatusBarMessage(drawing.GetInfoAsString());
            CurrentCanvas.DoInvalidate();
        }

        private void RoundRadius(IDrawObject drawing)
        {
            if (CurrentCanvas is CadCanvas canvas)
            {
                MousePoint = canvas.RoundRadius(drawing, MousePoint);
            }
        }

        private void ApplyNeighbors(IReadOnlyList<NodeEdit> neighbors, NodeEdit selected,
            CommonEnums.DrawingObjectPointType endpoint, UnitPoint point, bool commit)
        {
            if (neighbors.Count == 0)
            {
                return;
            }

            UnitPoint position = point;
            if (selected.PointType == CommonEnums.DrawingObjectPointType.MidPoint && IsArc(selected.ShapeType))
            {
                position = endpoint == CommonEnums.DrawingObjectPointType.StartPoint
                    ? ShapeHelper.GetStartPoint(selected.DrawingObject)
                    : ShapeHelper.GetEndPoint(selected.DrawingObject);
            }

            foreach (NodeEdit node in neighbors)
            {
                ApplyJoinedNode(node, position, commit);
                if (commit)
                {
                    RecordJoinedEdit(node);
                }
            }
        }

        private void ApplyJoinedNode(NodeEdit node, UnitPoint point, bool commit)
        {
            IDrawObject drawing = node.DrawingObject;
            if (node.PointType != CommonEnums.DrawingObjectPointType.MidPoint
                && drawing is { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc })
            {
                drawing.ShapeParam = GetUpdatedArcParameter(node.PointType, point, arc);
            }
            else if (commit)
            {
                _ = drawing.OnMouseDown(CurrentCanvas, point);
            }
            else
            {
                drawing.OnMouseMove(CurrentCanvas, point);
            }
        }

        private void CompleteFromKey(Key key)
        {
            if (key != Key.Enter || inputControl is not { } control || (singleEdit ?? joinedEdit?.Selected) is not { } node)
            {
                return;
            }

            control.OnKeyDown(CurrentCommandStatusExtended, MousePoint, node.DrawingObject, Key.Enter);
            if (control.CanCompleteOnKeyDown())
            {
                CommitEdit();
            }
        }

        private static void RestoreNode(NodeEdit node)
        {
            node.DrawingObject.ShapeParam = node.OriginalParameter;
        }

        private void FinishEdit()
        {
            if (editedDrawing is { } drawing)
            {
                originalLayer?.AddObject(drawing);
            }

            editedDrawing = null;
            originalLayer = null;
            singleEdit = null;
            joinedEdit = null;
            CurrentCanvas.DataModel.ObjectToEdit = null;
            CurrentCanvas.SetCommand(new NoneCommand());
            DeleteGuideLine();
            inputControl = null;
            CurrentCanvas.HideDrawingInputControl?.Invoke();
        }

        private JoinedNodeEdit? FindJoinedEdit(IReadOnlyList<IDrawObject> drawingObjects)
        {
            NodeEdit? selected = FindSelectedChild(drawingObjects);
            if (selected == null)
            {
                return null;
            }

            List<IDrawObject> candidates = [.. drawingObjects];
            _ = candidates.Remove(selected.DrawingObject);
            List<NodeEdit> startNeighbors = [];
            List<NodeEdit> endNeighbors = [];
            switch (selected.PointType)
            {
                case CommonEnums.DrawingObjectPointType.StartPoint:
                    startNeighbors = FindConnectedNodes(selected.OriginalPoint, candidates);
                    break;
                case CommonEnums.DrawingObjectPointType.EndPoint:
                    endNeighbors = FindConnectedNodes(selected.OriginalPoint, candidates);
                    break;
                case CommonEnums.DrawingObjectPointType.MidPoint when IsArc(selected.ShapeType):
                    startNeighbors = FindConnectedNodes(ShapeHelper.GetStartPoint(selected.DrawingObject), candidates);
                    foreach (NodeEdit neighbor in startNeighbors)
                    {
                        _ = candidates.Remove(neighbor.DrawingObject);
                    }
                    endNeighbors = FindConnectedNodes(ShapeHelper.GetEndPoint(selected.DrawingObject), candidates);
                    break;
                case CommonEnums.DrawingObjectPointType.MidPoint:
                case CommonEnums.DrawingObjectPointType.CenterPoint:
                default:
                    break;
            }

            return new JoinedNodeEdit(selected, startNeighbors, endNeighbors);
        }

        private NodeEdit? FindSelectedChild(IReadOnlyList<IDrawObject> drawingObjects)
        {
            foreach (IDrawObject drawing in drawingObjects)
            {
                if (drawing != null && drawing.GetEditPoint(CurrentCanvas, CurrentCanvas.MousePoint) >= 0)
                {
                    return CaptureNode(drawing);
                }
            }
            return null;
        }

        private List<NodeEdit> FindConnectedNodes(UnitPoint point, IReadOnlyList<IDrawObject> drawingObjects)
        {
            List<NodeEdit> nodes = [];
            foreach (IDrawObject drawing in drawingObjects)
            {
                if (drawing != null && (ShapeHelper.IsObjectConnected(point, drawing, atStart: false)
                    || ShapeHelper.IsObjectConnected(point, drawing, atStart: true))
                    && drawing.GetEditPoint(CurrentCanvas, point) >= 0)
                {
                    nodes.Add(CaptureNode(drawing));
                }
            }
            return nodes;
        }

        private static CommonEnums.DrawingObjectPointType ClassifyPoint(UnitPoint point, IDrawObject drawing)
        {
            return ShapeHelper.IsStartPoint(drawing, point)
                ? CommonEnums.DrawingObjectPointType.StartPoint
                : ShapeHelper.IsEndPoint(drawing, point)
                ? CommonEnums.DrawingObjectPointType.EndPoint
                : CommonEnums.DrawingObjectPointType.MidPoint;
        }

        private static bool IsArc(CommonEnums.EShape shape)
        {
            return shape is CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3;
        }

        private static ArcParameter GetUpdatedArcParameter(CommonEnums.DrawingObjectPointType pointToUpdate, UnitPoint newPoint, ArcParameter arcParameter)
        {
            UnitPoint start = UnitPoint.Empty;
            UnitPoint end = UnitPoint.Empty;
            switch (pointToUpdate)
            {
                case CommonEnums.DrawingObjectPointType.StartPoint:
                    start = newPoint;
                    end = arcParameter.EndPoint;
                    break;
                case CommonEnums.DrawingObjectPointType.EndPoint:
                    start = arcParameter.StartPoint;
                    end = newPoint;
                    break;
                case CommonEnums.DrawingObjectPointType.MidPoint:
                case CommonEnums.DrawingObjectPointType.CenterPoint:
                default:
                    break;
            }
            Arc3Parameter arc = new(CommonEnums.EArc3Type.kArc3P132, start, newPoint, end)
            {
                Direction = arcParameter.Direction
            };
            return new ArcParameter(arc.CenterPoint, arc.Radius, arc.P1, arc.P3, arc.Direction);
        }

        private void RecordJoinedEdit(NodeEdit node)
        {
            IDrawObject drawing = node.DrawingObject;
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoNodeMoveMultiple(drawing, node.OriginalParameter, drawing.ShapeParam));
            drawing.UpdateInRTree();
        }

        private static NodeEdit CaptureNode(IDrawObject drawing)
        {
            int pointIndex = drawing.PointToEdit;
            UnitPoint point = UndoRedoHelper.GetPointToEdit(drawing.ShapeParam, pointIndex);
            return new NodeEdit
            {
                PointIndex = pointIndex,
                OriginalPoint = point,
                DrawingObject = drawing,
                OriginalParameter = drawing.ShapeParam.CloneParameter(),
                PointType = ClassifyPoint(point, drawing)
            };
        }
    }
}
