using SteelsFab.CadCam.CAD.DrawingDialogs;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Canvases
{
    internal class CadCanvas : CommonCanvas
    {
        public override CommonEnums.CanvasType Type => CommonEnums.CanvasType.CAD;

        public Collection<TemporaryTrackPointData> TemporaryTrackPointData { get; } = [];

        /// <summary>The alignment and distance lines to show for the current pointer position.</summary>
        internal IReadOnlyList<GuideLineSegment> Guides { get; set; } = [];

        /// <summary>Lines a box up with the other shapes, leaving out the selected ones when they are the ones moving.</summary>
        internal GuideResult AlignToShapes(RectangleF moving, bool skipSelected)
        {
            // Runs on every pointer move, so the list is made once at its full size.
            List<RectangleF> others = new(DataModel.ActiveDrawingObjectCount);
            others.AddRange(DataModel.ActiveLayer.Objects
                .Where(shape => shape.CanEditInCad && shape is not (CompositeDimensionTool or DimensionTool) &&
                    !(skipSelected && DataModel.SelectedObjects.Contains(shape)))
                .Select(shape => shape.GetBoundingRectWOThreshold()));
            GuideResult result = AlignmentGuides.Align(moving, others, CoOrdinateSys.CurrentSnapHitWidth);
            Guides = result.Lines;
            return result;
        }

        /// <summary>Places a point that sits on no object: level with another shape where one is near, else on the grid.</summary>
        internal UnitPoint PlaceFreePoint(UnitPoint pointer)
        {
            UnitPoint grid = CoOrdinateSys.SnapToGrid(pointer);
            // A drag lines up the moved shapes themselves, not the pointer.
            if (CurrentCommand is MoveCommand { CommitsOnRelease: true })
            {
                return grid;
            }

            GuideResult result = AlignToShapes(new RectangleF(pointer.X, pointer.Y, 0, 0), skipSelected: CurrentCommand is EditDrawingNodesCommand);
            return new UnitPoint(result.OffsetX is { } x ? pointer.X + x : grid.X, result.OffsetY is { } y ? pointer.Y + y : grid.Y);
        }

        /// <summary>How close the pointer has to be to a handle; wider for a finger.</summary>
        internal double HandleReach => Math.Max(1.5 * CoOrdinateSys.GetHitWidth(), DirectXCanvas?.CanvasD2D.TouchReach ?? 0);

        /// <summary>
        /// Whether a shape shows the handles of its own points. Several selected shapes share one frame, and on a shape that is small
        /// on screen the handles would cover it, so that it could no longer be moved.
        /// </summary>
        internal bool ShowsNodes(IDrawObject shape)
        {
            if (shape == NewDrawingObject)
            {
                return true;
            }
            if (IsMultiSelecting || DataModel.SelectedCount > 1)
            {
                return false;
            }

            RectangleF bounds = shape.GetBoundingRectWOThreshold();
            return shape is DimensionTool or CompositeDimensionTool || Math.Max(bounds.Width, bounds.Height) >= 2 * HandleReach;
        }

        /// <summary>How the frames of turned shapes stand, so that the handle stays on its side.</summary>
        private readonly ConditionalWeakTable<IDrawObject, StrongBox<double>> frameAngles = [];

        /// <summary>The frame around shapes, standing the way they were last turned.</summary>
        internal SelectionFrame FrameOf(IReadOnlyList<IDrawObject> shapes)
        {
            return SelectionFrame.Of(shapes, shape => frameAngles.TryGetValue(shape, out StrongBox<double>? angle) ? angle.Value : null);
        }

        /// <summary>Turns the frame along with shapes that were just turned together.</summary>
        internal void SetFrameAngle(IEnumerable<IDrawObject> shapes, double angle)
        {
            foreach (IDrawObject shape in shapes)
            {
                frameAngles.AddOrUpdate(shape, new StrongBox<double>(Math.IEEERemainder(angle, 360)));
            }
        }

        /// <summary>Turns the frames of shapes back or forth again with undo and redo.</summary>
        internal void TurnFrames(IEnumerable<IDrawObject> shapes, double degrees)
        {
            foreach (IDrawObject shape in shapes)
            {
                if (frameAngles.TryGetValue(shape, out StrongBox<double>? angle))
                {
                    angle.Value = Math.IEEERemainder(angle.Value + degrees, 360);
                }
            }
        }

        private IDrawObject Copy(IDrawObject shape)
        {
            IDrawObject copy = shape.Clone();
            KeepFrameAngles([shape], [copy]);
            return copy;
        }

        private void KeepFrameAngles(List<IDrawObject> from, List<IDrawObject> to)
        {
            for (int i = 0; i < Math.Min(from.Count, to.Count); i++)
            {
                if (frameAngles.TryGetValue(from[i], out StrongBox<double>? angle))
                {
                    SetFrameAngle([to[i]], angle.Value);
                }
            }
        }

        /// <summary>The handle of the selection that the pointer is on, in the order in which a press looks for them.</summary>
        internal UnitPoint? HandleUnder(UnitPoint pointer)
        {
            if (CurrentCommand is not (SelectCommand or NoneCommand) || IsMultiSelecting || DataModel.SelectedCount == 0)
            {
                return null;
            }

            IEnumerable<UnitPoint> handles = CornerRadiusDrag.Handles(this, out _, out _, out _).Select(handle => handle.At)
                .Concat(SelectionResize.Handles(this, out _));
            if (SelectionRotate.Handle(this) is { } rotate)
            {
                handles = handles.Append(rotate.At);
            }

            foreach (UnitPoint handle in handles.Where(handle => PointHelper.Distance(handle, pointer) <= HandleReach))
            {
                return handle;
            }

            return DataModel.SelectedCount == 1 ? NodeUnder(DataModel.SelectedObjects.First(), pointer) : null;
        }

        /// <summary>The point to edit a shape at when the pointer is on one of its handles, or null when it is not.</summary>
        internal UnitPoint? NodeUnder(IDrawObject shape, UnitPoint pointer)
        {
            if (!ShowsNodes(shape))
            {
                return null;
            }

            // On a small shape the handles leave room between them to take hold of the shape itself.
            RectangleF bounds = shape.GetBoundingRectWOThreshold();
            double reach = Math.Min(HandleReach, Math.Max(bounds.Width, bounds.Height) / 4);
            // The whole edge of a circle changes its radius, but between the handles a drag is meant to move it.
            UnitPoint[] nodes = shape.ShapeParam is CircleParameter { CenterPoint: var center, Radius: var radius }
                ? [new(center.X + radius, center.Y), new(center.X, center.Y + radius), new(center.X - radius, center.Y), new(center.X, center.Y - radius)]
                : [.. shape.GetSnapPoints(CommonEnums.SnapPointMode.NonCalculative, this, ConfigurationSettings.SnapPointSettings, pointer, null)
                    .Where(node => node != null).Select(node => node.SnapPoint)];
            foreach (UnitPoint node in nodes.Where(node => PointHelper.Distance(node, pointer) <= reach)
                .OrderBy(node => PointHelper.Distance(node, pointer)))
            {
                if (shape.GetEditPoint(this, node) >= 0)
                {
                    return node;
                }
            }

            return shape is not CircleTool && shape.GetEditPoint(this, pointer) >= 0 ? pointer : null;
        }

        /// <summary>Gives the radius of a circle whole grid steps unless the pointer sits on something else.</summary>
        internal UnitPoint RoundRadius(IDrawObject shape, UnitPoint pointer)
        {
            if (shape.ShapeParam is not CircleParameter { CenterPoint: var center })
            {
                return pointer;
            }

            double radius = PointHelper.Distance(center, pointer);
            double rounded = PlaceOnGrid(new UnitPoint(radius, 0)).XWhole;
            if (radius <= 0 || rounded <= 0)
            {
                return pointer;
            }

            // The pointer may be level with another shape, which says nothing about the size of the circle.
            Guides = [];
            return new UnitPoint(center.XWhole + ((pointer.XWhole - center.XWhole) * rounded / radius),
                center.YWhole + ((pointer.YWhole - center.YWhole) * rounded / radius));
        }

        /// <summary>Puts back what is being dragged and keeps it selected.</summary>
        internal void GiveUpDrag()
        {
            if (CurrentCommand is SelectCommand select)
            {
                select.GiveUpDrag();
            }
            else if (CurrentCommand is DrawCommand draw)
            {
                draw.GiveUpDrag();
            }
            else if (CurrentCommand is MoveCommand { CommitsOnRelease: true } or EditDrawingNodesCommand)
            {
                List<IDrawObject> selected = [.. DataModel.SelectedObjects];
                if (DataModel.ObjectToEdit is { } edited && !selected.Contains(edited))
                {
                    selected.Add(edited);
                }

                CurrentCommand.Cancel();
                SetCommand(new SelectCommand());
                DeselectShapes();
                selected.ForEach(DataModel.AddObjectToSelectedList);
            }
        }

        private List<IDrawObject> clipboard = [];

        /// <summary>Keeps copies of the selected shapes for later pasting.</summary>
        internal void CopySelection()
        {
            List<IDrawObject> copies = CopiesOfSelection();
            if (copies.Count > 0)
            {
                clipboard = copies;
            }
        }

        internal void Paste()
        {
            clipboard = AddBeside(clipboard);
        }

        /// <summary>Puts one shape in the place of another, selected; a single undo step unless it is only a preview.</summary>
        internal void ReplaceShape(IDrawObject old, IDrawObject replacement, bool recordUndo = true)
        {
            ReplaceShapes([old], [replacement], recordUndo);
        }

        /// <summary>Puts shapes in the place of others, selected; a single undo step unless it is only a preview.</summary>
        internal void ReplaceShapes(List<IDrawObject> old, List<IDrawObject> replacements, bool recordUndo = true)
        {
            bool capturing = DataModel.UndoRedoBuffer.CanCapture;
            DataModel.UndoRedoBuffer.CanCapture = recordUndo;
            if (recordUndo)
            {
                DataModel.UndoRedoBuffer.StartNewCommandBunch();
            }
            DataModel.RemoveSelectedObjects();
            // The shape under the pointer is drawn on top, also after it left the drawing.
            DataModel.ClearMouseHoverList();
            DataModel.DeleteObjects(DataModel.ActiveLayer, old);
            foreach (IDrawObject replacement in replacements)
            {
                replacement.IsSelected = false;
                DataModel.AddObject(DataModel.ActiveLayer, replacement);
            }
            if (recordUndo)
            {
                DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            DataModel.UndoRedoBuffer.CanCapture = capturing;
            DataModel.UpdateRTree();
            KeepFrameAngles(old, replacements);
            replacements.ForEach(DataModel.AddObjectToSelectedList);
            DoInvalidate();
        }

        internal void DuplicateSelection()
        {
            _ = AddBeside(CopiesOfSelection());
        }

        private List<IDrawObject> CopiesOfSelection()
        {
            return [.. DataModel.SelectedObjects
                .Where(shape => shape.CanEditInCad && shape is not (CompositeDimensionTool or DimensionTool))
                .Select(Copy)];
        }

        /// <summary>Adds the shapes a little down and to the right, selected, and returns where the next copy starts from.</summary>
        private List<IDrawObject> AddBeside(List<IDrawObject> shapes)
        {
            if (shapes.Count == 0)
            {
                return shapes;
            }

            double step = CoOrdinateHelper.GridInterval(CoOrdinateSys.CurrentSnapHitWidth * 2);
            List<IDrawObject> added = [.. shapes.Select(Copy)];
            SetCommand(new SelectCommand());
            DeselectShapes();
            DataModel.UndoRedoBuffer.StartNewCommandBunch();
            foreach (IDrawObject shape in added)
            {
                shape.IsSelected = false;
                shape.Move(new UnitPoint(step, -step));
                DataModel.AddObject(DataModel.ActiveLayer, shape);
            }
            DataModel.UndoRedoBuffer.CompleteCommandBunch();
            DataModel.UpdateRTree();
            added.ForEach(DataModel.AddObjectToSelectedList);
            DoInvalidate();
            return [.. added.Select(Copy)];
        }

        public void AddCadImage(string filePath, RectangleF boundingRectangle)
        {
            ImageTool? pending = ImageTool.GetImageTool(new ImageParameter(filePath, boundingRectangle));
            try
            {
                if (pending != null)
                {
                    pending.IsSelected = false;
                    DataModel.AddObject(DataModel.ImageLayer, pending);
                    pending = null;
                }
            }
            finally
            {
                pending?.Dispose();
            }
        }

        public void DrawSnapPoints(Action<ISnapPoint> action)
        {
            ArgumentNullException.ThrowIfNull(action);
            if (SnapPoint != null)
            {
                action(SnapPoint);
            }
            if (SuggestedSnapPoint != null)
            {
                action(SuggestedSnapPoint);
            }
            List<ISnapPoint> list = [];
            for (int i = 0; i < TemporaryTrackPointData.Count; i++)
            {
                TemporaryTrackPointData temporaryTrackPointData = TemporaryTrackPointData[i];
                if (temporaryTrackPointData == null || temporaryTrackPointData.TemporaryTrackPoints.IsNullOrEmpty())
                {
                    continue;
                }
                Collection<ISnapPoint> temporaryTrackPoints = temporaryTrackPointData.TemporaryTrackPoints;
                for (int j = 0; j < temporaryTrackPoints.Count; j++)
                {
                    ISnapPoint otherSnapPoint = temporaryTrackPoints[j];
                    if (otherSnapPoint != null && !list.Exists(snapPoint => snapPoint.SnapPoint.EqualsInPrecision4(otherSnapPoint.SnapPoint)))
                    {
                        otherSnapPoint.IsAcquired = false;
                        if (SnapPoint != null && otherSnapPoint.SnapPoint.EqualsInPrecision4(SnapPoint.SnapPoint))
                        {
                            otherSnapPoint.IsAcquired = SnapPoint.IsAcquired;
                        }
                        action(otherSnapPoint);
                        list.Add(otherSnapPoint);
                    }
                }
            }
        }

        internal Func<DrawingProperties, Task>? PresentProperties { get; set; }
        internal Func<RadiusSlotInput, Task>? PresentRadiusSlotInput { get; set; }
        internal Func<ScaleInputParam, Task<bool>>? PresentScaleInput { get; set; }

        internal override async void OnMouseLeftButtonDownDoubleClick(PointF position)
        {
            if (CurrentCommand is not NoneCommand and not SelectCommand)
            {
                base.OnMouseLeftButtonDownDoubleClick(position);
                return;
            }
            MMouseDownPoint = position;
            UnitPoint point = CoOrdinateHelper.ToUnit(MMouseDownPoint);
            List<IDrawObject> hitObjects = DataModel.GetHitObjects(this, point);
            _ = hitObjects.RemoveAll(shape => !shape.CanEditInCad);
            if (hitObjects.Count != 0)
            {
                PropertyCommand propertyCommand = new(this);
                SetCommand(propertyCommand);
                await propertyCommand.UpdateProperties(this, hitObjects).ConfigureAwait(true);
                if (CurrentCommand is not DimensionBaseCommand)
                {
                    SetCommand(new SelectCommand());
                }
            }
        }

        internal override bool OnMouseRightButtonDown(PointF position)
        {
            return true;
        }

        protected override void SetPreviousCommand(ICommand newCurrentCommand)
        {
            Guides = [];
            if (CurrentCommand is DimensionBaseCommand dimension && dimension != newCurrentCommand)
            {
                dimension.CloseHiddenPropertyDialog();
            }

            if (CurrentCommand is DrawCommand currentDrawCommand)
            {
                if (newCurrentCommand is DrawCommand drawCommand)
                {
                    drawCommand.NewAddedObjects.AddRange(currentDrawCommand.NewAddedObjects);
                }
                else
                {
                    currentDrawCommand.Cancel();
                }
            }
        }

        public override ICommand GetCurrentCommand()
        {
            return CurrentCommand;
        }

        public override void SetCursor(CommonEnums.CursorType cursorType)
        {
            SetCursorDx(cursorType);
        }

        public override void SetCursorAndImage()
        {
            DirectXCanvas?.HideCursorImage();
            if (CurrentCommand is not OpenFileCommand and not UndoRedoCommand)
            {
                CommonEnums.CursorType cursorType = GetCursorType();
                SetCursor(cursorType);
                DirectXCanvas?.SetCursorImage(cursorType);
            }
        }

        public override CommonEnums.CursorType GetCursorType()
        {
            return CurrentCommand is not DrawCommand and not EditDrawingNodesCommand ? CommonEnums.CursorType.ArrowWithSquare
                : CommonEnums.CursorType.Crosshair;
        }

        public override SnapPointData? FindSnapCandidate(UnitPoint mousePoint)
        {
            // Dragged shapes stay in the layer until release and must not catch their own pointer.
            bool Dragged(IDrawObject shape)
            {
                return CurrentCommand is MoveCommand { CommitsOnRelease: true } && DataModel.SelectedObjects.Contains(shape);
            }
            List<IDrawObject> list = [.. DataModel.MouseHoverObjects.Where(shape => !Dragged(shape))];
            if (list.IsNullOrEmpty())
            {
                list = ShapeFinder.FilterUnderPoint(this, DataModel.ImageLayer.Objects, mousePoint);
            }
            list ??= [];
            // While placing geometry, a corner or a centre that is only close by is caught too.
            bool nearbyOnly = list.Count == 0 && CurrentCommand is DrawCommand or MoveCommand or EditDrawingNodesCommand;
            if (nearbyOnly)
            {
                list = [.. DataModel.ActiveLayer.RTree.Search(mousePoint.XWhole, mousePoint.YWhole, CoOrdinateSys.CurrentSnapHitWidth * 2)
                    .Select(node => node.Data)
                    .OfType<IDrawObject>()
                    .Where(shape => shape.CanEditInCad && !Dragged(shape))];
            }
            bool flag = IsDrawingOrEditingNodes();
            SnapPointSettings snapPointSettings = ConfigurationSettings.SnapPointSettings;
            if (flag && !list.Exists(otherDrawObject => otherDrawObject == NewDrawingObject))
            {
                if (NewDrawingObject is { } newDrawingObject)
                {
                    list.Add(newDrawingObject);
                }
            }
            if (CurrentCommand is DrawCommand && (snapPointSettings.TemporaryTrackSnapPointEnable || snapPointSettings.ExtensionSnapPointEnable))
            {
                List<IDrawObject> layerObjectsAt = ShapeFinder.FindLayerObjectsAt(this, DataModel.SnapPointLayer, mousePoint);
                if (!layerObjectsAt.IsNullOrEmpty())
                {
                    list.AddRange(layerObjectsAt);
                }
            }
            if (!flag)
            {
                if (NewDrawingObject is { } newDrawingObject)
                {
                    _ = list.Remove(newDrawingObject);
                }
            }
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            List<SnapPointData> snapPointDatas = [];
            for (int num = 0; num < list.Count; num++)
            {
                IDrawObject drawObject = list[num];
                if (drawObject == null)
                {
                    continue;
                }
                CommonEnums.SnapPointMode snapPointMode = GetSnapPointMode(drawObject);
                IDrawObject? newDrawingObject = NewDrawingObject;
                List<ISnapPoint> snapPoints = drawObject.GetSnapPoints(snapPointMode, this, snapPointSettings, mousePoint, newDrawingObject);
                if (snapPoints.IsNullOrEmpty())
                {
                    continue;
                }
                if (flag && newDrawingObject?.Id == drawObject.Id)
                {
                    ISnapPoint? snapPoint = snapPoints.FirstOrDefault(otherSnapPoint => otherSnapPoint.SnapPoint.EqualsInPrecision4(MousePoint));
                    if (snapPoint == null)
                    {
                        continue;
                    }
                    _ = snapPoints.Remove(snapPoint);
                    if (snapPoints.IsNullOrEmpty())
                    {
                        continue;
                    }
                }
                for (int index = 0; index < snapPoints.Count; index++)
                {
                    ISnapPoint secondSnapPoint = snapPoints[index];
                    if (secondSnapPoint != null)
                    {
                        snapPointDatas.Add(new SnapPointData
                        {
                            Mode = snapPointMode,
                            SnapPoint = secondSnapPoint
                        });
                    }
                }
            }
            SnapPointData? nearest = snapPointDatas.IsNullOrEmpty() ? null : SnapPointHelper.FindNearestSnapCandidate(snapPointDatas, mousePoint);
            return nearbyOnly && nearest?.SnapPoint is { } point &&
                PointHelper.Distance(point.SnapPoint, mousePoint) > CoOrdinateSys.CurrentSnapHitWidth * 2
                ? null
                : nearest;
        }

        public bool CanDrawNonCalculativeSnapPoints(IDrawObject drawObject)
        {
            if (CurrentCommand is DrawCommand && NewDrawingObject != null && drawObject == NewDrawingObject)
            {
                return true;
            }
            if ((CurrentCommand is EditNodeCommand || CurrentCommand is EditDrawingNodesCommand) && NewDrawingObject != null && drawObject == NewDrawingObject)
            {
                return true;
            }
            CommonEnums.SnapPointMode snapPointMode = GetSnapPointMode(drawObject);
            return snapPointMode == CommonEnums.SnapPointMode.NonCalculative;
        }

        public override CommonEnums.SnapPointMode GetSnapPointMode(IDrawObject drawingObject)
        {
            ArgumentNullException.ThrowIfNull(drawingObject);
            bool isSelected = drawingObject.IsSelected;
            return CurrentCommand is NoneCommand && isSelected
                ? CommonEnums.SnapPointMode.NonCalculative
                : CurrentCommand is SelectCommand && isSelected
                ? CommonEnums.SnapPointMode.NonCalculative
                : (CurrentCommand is DrawCommand || CurrentCommand is EditNodeCommand || CurrentCommand is EditDrawingNodesCommand) && isSelected && drawingObject.ObjectType == CommonEnums.EShape.Spline
                ? CommonEnums.SnapPointMode.NonCalculative
                : CommonEnums.SnapPointMode.Calculative;
        }

        public void ShowTrackingObjectDetails(double naN, double num, string uIMessage)
        {
            string text = string.Empty;
            if (num.GreaterThanInP4(0.0))
            {
                text = $"{uIMessage}: {num.RoundToThreePrecision().ToString(CurrentUICulture)} {ConfigurationSettings.MeasurementUnit}";
            }
            if (!double.IsNaN(naN))
            {
                string angle = naN.RoundToThreePrecision().ToString(CurrentUICulture);
                text = (!string.IsNullOrEmpty(text)) ? string.Format(CurrentUICulture, "{0} | {1}: {2}{3}", text, CommonFunction.GetUIMessage("ANGLE"), angle, '°') : string.Format(CurrentUICulture, "{0}: {1}{2}", CommonFunction.GetUIMessage("ANGLE"), angle, '°');
            }
            if (!string.IsNullOrEmpty(text))
            {
                DirectXCanvas?.ShowCursorToolTip(MousePoint, text);
            }
        }

        internal string? GetDrawingPreviewDetails()
        {
            if (CurrentCommand is not DrawCommand || NewDrawingObject == null)
            {
                return CurrentCommand is DrawCommand ? GetCursorCoordinateDetails() : null;
            }

            try
            {
                string details = NewDrawingObject.GetInfoAsString();
                return string.IsNullOrWhiteSpace(details) ? GetCursorCoordinateDetails() : details;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                // A shape can be incomplete during the first pointer move. The preview
                // must remain interactive even when its informational text is not ready.
                return GetCursorCoordinateDetails();
            }
        }

        private string GetCursorCoordinateDetails()
        {
            string x = Math.Round(MousePoint.X, 3).ToString(CurrentUICulture);
            string y = Math.Round(MousePoint.Y, 3).ToString(CurrentUICulture);
            return $"X={x} | Y={y} {ConfigurationSettings.MeasurementUnit}";
        }

        private bool IsDrawingOrEditingNodes()
        {
            return CurrentCommand is EditNodeCommand or EditDrawingNodesCommand or DrawCommand && NewDrawingObject != null && NewDrawingObject.ObjectType is CommonEnums.EShape.Spline or CommonEnums.EShape.PolyLine;
        }

        public void UpdateViewPort()
        {
            ViewPort = GetCanvasBounds();
        }

        private RectangleF GetCanvasBounds()
        {
            return (DirectXCanvas ?? throw new UnreachableException("DirectXCanvas has no value.")).GetViewPort();
        }

    }
}
