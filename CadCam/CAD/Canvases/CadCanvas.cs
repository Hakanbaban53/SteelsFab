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
            bool capturing = DataModel.UndoRedoBuffer.CanCapture;
            DataModel.UndoRedoBuffer.CanCapture = recordUndo;
            if (recordUndo)
            {
                DataModel.UndoRedoBuffer.StartNewCommandBunch();
            }
            DataModel.RemoveSelectedObjects();
            DataModel.DeleteObjects(DataModel.ActiveLayer, [old]);
            DataModel.AddObject(DataModel.ActiveLayer, replacement);
            if (recordUndo)
            {
                DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            DataModel.UndoRedoBuffer.CanCapture = capturing;
            DataModel.UpdateRTree();
            DataModel.AddObjectToSelectedList(replacement);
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
                .Select(shape => shape.Clone())];
        }

        /// <summary>Adds the shapes a little down and to the right, selected, and returns where the next copy starts from.</summary>
        private List<IDrawObject> AddBeside(List<IDrawObject> shapes)
        {
            if (shapes.Count == 0)
            {
                return shapes;
            }

            double step = CoOrdinateHelper.GridInterval(CoOrdinateSys.CurrentSnapHitWidth * 2);
            List<IDrawObject> added = [.. shapes.Select(shape => shape.Clone())];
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
            return [.. added.Select(shape => shape.Clone())];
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
