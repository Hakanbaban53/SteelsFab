using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using RectangleF = System.Drawing.RectangleF;
using UnitRectangle = SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF;
using Vector2 = System.Numerics.Vector2;
using Matrix3x2 = System.Numerics.Matrix3x2;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Bitmap = Avalonia.Media.Imaging.Bitmap;
using Point = Avalonia.Point;
using Avalonia.Media;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;
using Avalonia.Layout;
using Avalonia.Threading;

namespace SteelsFab.CadCam.CAD.Canvases
{
    internal partial class CadCanvasControl : DrawingCanvasControl
    {
        private readonly Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> lookup = [];

        private IModel? renderedModel;

        private readonly float otherStrokeWidth = 1f;

        public UcImageOpacity ImageOpacityControl => ucImageOpacity;
        internal UcDrawingInputControlBase? DrawingInputControl => drawingInputHost.Content as UcDrawingInputControlBase;

        public void SetDrawingInput(UcDrawingInputControlBase? control)
        {
            UcDrawingInputControlBase? previous = DrawingInputControl;
            if (previous == control)
            {
                return;
            }

            bool restoreCanvasFocus = control == null && previous?.IsKeyboardFocusWithin == true;
            if (previous != null)
            {
                previous.ValueTyped -= PreviewTypedValue;
            }
            if (control != null)
            {
                control.ValueTyped += PreviewTypedValue;
            }
            drawingInputHost.Content = control;
            PlaceDrawingInput();
            UpdatePointerFocus();
            if (restoreCanvasFocus)
            {
                _ = CanvasD2D.Focus();
            }
        }

        /// <summary>The pointer must not take the focus away while a value is being typed beside the drawing.</summary>
        private void UpdatePointerFocus()
        {
            CanvasD2D.FocusOnPointerEntry = DrawingInputControl == null && tool == null && !inspector.IsKeyboardFocusWithin;
        }

        internal bool IsTypingSelectionValue => inspector.IsKeyboardFocusWithin;

        /// <summary>The values of the running tool, in the side panel or over the drawing.</summary>
        private CadToolSettings? tool;

        internal bool IsTypingToolValue => tool?.IsKeyboardFocusWithin == true;

        private void ShowTool(CadToolSettings? next)
        {
            if (tool == next)
            {
                return;
            }

            bool restoreCanvasFocus = next == null && IsTypingToolValue;
            tool = next;
            PlaceTool();
            UpdatePointerFocus();
            if (restoreCanvasFocus)
            {
                _ = CanvasD2D.Focus();
            }

            Dispatcher.UIThread.Post(FocusTool, DispatcherPriority.Input);
        }

        private void PlaceTool()
        {
            toolCard.Content = null;
            SidePanel.Tool.Child = null;
            bool docked = inspector.IsDocked;
            if (docked)
            {
                SidePanel.Tool.Child = tool;
            }
            else if (tool != null)
            {
                toolTitle.Text = tool.Title;
                toolCard.Content = tool;
            }

            toolFrame.IsVisible = tool != null && !docked;
            PlaceToolFrame(Bounds.Size);
        }

        private void PlaceToolFrame(Avalonia.Size size)
        {
            bool narrow = size.Width < NarrowWidth;
            toolFrame.HorizontalAlignment = narrow ? HorizontalAlignment.Stretch : HorizontalAlignment.Right;
            toolFrame.VerticalAlignment = narrow ? VerticalAlignment.Bottom : VerticalAlignment.Top;
            toolFrame.Width = narrow ? double.NaN : 250;
            toolFrame.MaxHeight = Math.Max(120, narrow ? size.Height * 0.6 : size.Height - 16);
            if (tool != null)
            {
                tool.IsNarrow = SidePanel.IsPhone || (narrow && !inspector.IsDocked);
            }
        }

        /// <summary>Typing goes to the values of the tool, also after a click on the drawing. A phone opens its keyboard only on a tap.</summary>
        private void FocusTool()
        {
            tool?.FocusFirstValue();
            DrawingInputControl?.FocusInput();
        }

        private void AfterClick()
        {
            FollowSelection();
            Dispatcher.UIThread.Post(FocusTool, DispatcherPriority.Input);
        }

        /// <summary>Keeps the selection panel in step with the drawing.</summary>
        private void FollowSelection(object? sender, EventArgs e)
        {
            FollowSelection();
        }

        private void FollowSelection()
        {
            if (Dispatcher.UIThread.CheckAccess() && CurrentCanvas is CadCanvas canvas)
            {
                ShowTool((canvas.CurrentCommand as IToolWithSettings)?.Settings);
                inspector.Follow(canvas);
                if (inspector.IsDocked)
                {
                    SidePanel.Follow(canvas);
                }
            }
        }

        /// <summary>The panel beside the drawing: the values of the selection, or the parts when nothing is selected.</summary>
        internal CadSidePanel SidePanel { get; } = new();

        /// <summary>Moves the values of the selection into the side panel, or back over the drawing.</summary>
        internal void DockInspector(bool docked, bool phone = false)
        {
            bool phoneChanged = SidePanel.IsPhone != phone;
            SidePanel.IsPhone = phone;
            inspector.IsPhone = phone;
            if (inspector.IsDocked == docked)
            {
                if (phoneChanged)
                {
                    PlaceTool();
                    FollowSelection();
                }
                return;
            }

            if (docked)
            {
                _ = Overlay.Children.Remove(inspector);
                inspector.IsDocked = true;
                SidePanel.Values.Child = inspector;
            }
            else
            {
                SidePanel.Values.Child = null;
                inspector.IsDocked = false;
                Overlay.Children.Add(inspector);
                PlaceInspector(Bounds.Width);
            }
            PlaceTool();
            FollowSelection();
        }

        /// <summary>A narrow drawing gets the panel along the bottom, out of the way of the shape.</summary>
        private void PlaceInspector(object? sender, SizeChangedEventArgs e)
        {
            if (!inspector.IsDocked)
            {
                PlaceInspector(e.NewSize.Width);
            }

            PlaceToolFrame(e.NewSize);
            PlaceDrawingInput();
        }

        private const double NarrowWidth = 600;

        // The values are up to 300 wide and must leave the shape visible.
        private const double RoomBesidePointer = 480;

        private Point? pointer;

        private void FollowPointer(object? sender, PointerEventArgs e)
        {
            // A finger covers what is beside it.
            pointer = e.Pointer.Type == PointerType.Touch ? null : e.GetPosition(Overlay);
            PlaceDrawingInput();
        }

        /// <summary>The values of the shape being drawn stand beside the pointer, or above the drawing on touch and on narrow screens.</summary>
        private void PlaceDrawingInput()
        {
            const double gap = 20;
            // Below the angle and distance that tracking writes at the pointer.
            double below = IsCursorToolTipRequested ? 52 : gap;
            Avalonia.Size size = drawingInputHost.DesiredSize;
            bool beside = InputFollowsPointer;
            drawingInputHost.HorizontalAlignment = beside ? HorizontalAlignment.Left : HorizontalAlignment.Center;
            if (!beside)
            {
                drawingInputHost.RenderTransform = null;
                return;
            }

            Point at = pointer!.Value;
            double x = at.X + gap;
            double y = at.Y + below;
            // At the bottom, first use the space beside the pointer rather than covering the
            // last segment with a card above it. At the right edge use the opposite side.
            if (y + size.Height > Overlay.Bounds.Height)
            {
                y = Math.Max(0, Overlay.Bounds.Height - size.Height - gap);
                if (x + size.Width > Overlay.Bounds.Width)
                {
                    x = at.X - gap - size.Width;
                }
            }
            else
            {
                x = Math.Min(x, Overlay.Bounds.Width - size.Width);
            }
            drawingInputHost.RenderTransform = new TranslateTransform(Math.Max(0, x), Math.Max(0, y));
        }

        /// <summary>Whether the values stand beside the pointer. Nodes are edited by clicking into the values, so those stay in place.</summary>
        internal bool InputFollowsPointer => pointer != null && !SidePanel.IsTouch && Bounds.Width >= RoomBesidePointer && DrawingInputControl is { IsVisible: true } &&
            CurrentCanvas?.CurrentCommand is DrawCommand or MoveCommand { CommitsOnRelease: false } or RotateCadCommand;

        private void PlaceInspector(double width)
        {
            bool narrow = width < NarrowWidth;
            inspector.HorizontalAlignment = narrow ? HorizontalAlignment.Stretch : HorizontalAlignment.Right;
            inspector.VerticalAlignment = narrow ? VerticalAlignment.Bottom : VerticalAlignment.Top;
            inspector.MaxWidth = narrow ? double.PositiveInfinity : 190;
        }

        /// <summary>Shows the input panel at its fixed place above the drawing.</summary>
        public void ShowDrawingInput()
        {
            if (DrawingInputControl is { } control)
            {
                control.IsVisible = true;
                PlaceDrawingInput();
            }
        }

        private void PreviewTypedValue(object? sender, EventArgs e)
        {
            if (CurrentCanvas is CadCanvas canvas)
            {
                canvas.CurrentCommand.Execute(canvas.MousePoint, CommandEnums.CommandSenderType.MouseMove);
                canvas.DoInvalidate();
            }
        }

        public CadCanvasControl()
        {
            InitializeComponent();
            AttachDrawingSurface(host, cadDxBusyIndicator);
            CanvasD2D.TouchPlacesOnRelease = () => CurrentCanvas?.CurrentCommand is DrawCommand or MoveCommand { CommitsOnRelease: false };
            CanvasD2D.CoveredTop = () => DrawingInputControl is { IsVisible: true } ? drawingInputHost.Bounds.Bottom : 0;
            AttachCursorOverlay(cursorImage, cursorToolTip);
            Loaded -= CadCanvasControl_Loaded;
            Loaded += CadCanvasControl_Loaded;
            SizeChanged += PlaceInspector;
            AddHandler(PointerMovedEvent, FollowPointer, RoutingStrategies.Bubble, handledEventsToo: true);
            drawingInputHost.SizeChanged += (_, _) => PlaceDrawingInput();
            SidePanel.PartsChosen += (_, _) => _ = CanvasD2D.Focus();
            inspector.GotFocus += (_, _) => UpdatePointerFocus();
            inspector.LostFocus += (_, _) => UpdatePointerFocus();
        }

        private void CadCanvasControl_Loaded(object? sender, RoutedEventArgs e)
        {
            CanvasD2D.IsReadyForRendering = false;
            if (CurrentCanvas is CadCanvas canvas)
            {
                UpdateViewPort();
                TemporaryTrackSnapPointHelper.InitializeCursorCrossHairLines(canvas);
                canvas.OnCanvasInvalidated -= FollowSelection;
                canvas.OnCanvasInvalidated += FollowSelection;
                canvas.CommandChanged -= FollowSelection;
                canvas.CommandChanged += FollowSelection;
                canvas.HandleMouseLeftButtonUpCallBack -= AfterClick;
                canvas.HandleMouseLeftButtonUpCallBack += AfterClick;
            }
            CanvasD2D.IsReadyForRendering = true;
        }

        protected override void CanvasD2DOnRender(CanvasRenderTarget renderTarget, DrawingCanvasSurface.Bitmaps bitmaps)
        {
            if (!Design.IsDesignMode && CreateResourcesIfNeeded(renderTarget))
            {
                ArgumentNullException.ThrowIfNull(bitmaps);
                IModel? model = CurrentCanvas?.DataModel;
                if (!ReferenceEquals(renderedModel, model))
                {
                    renderedModel = model;
                    lookup.Clear();
                    bitmaps.DisposeAll();
                    CanvasD2D.PanImage?.Dispose();
                    CanvasD2D.PanImage = null;
                }
                DrawScene(renderTarget, bitmaps);
            }
        }

        protected override void CanvasD2DOnMouseMiddleDown(object? sender, EventArgs e)
        {
            if (CanvasD2D.IsPanning && CanvasD2D.PanImage == null)
            {
                List<IDrawObject> allLayerObjects = CurrentCanvas.GetAllLayerObjects();
                if (allLayerObjects.Count != 0)
                {
                    CanvasD2D.PanImage = GeneratePanningImage(allLayerObjects, lookup);
                }
            }
        }

        protected Bitmap? GeneratePanningImage(IList<IDrawObject> drawObjects, Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> layers)
        {
            try
            {
                RectangleF rectangleF = CalculateViewportForPan(MousePoint, out RectangleF panRect, allowRotation: false);
                CanvasD2D.PanRect = panRect;
                if (CurrentCanvas.CurrentCommand is DrawCommand drawCommand)
                {
                    drawObjects = drawCommand.NewAddedObjects;
                }
                else
                {
                    ArgumentNullException.ThrowIfNull(drawObjects);
                    drawObjects.Clear();
                }
                return CanvasImageEncoder.CreatePanBitmap(CanvasD2D.CanvasRenderTarget, layers, drawObjects, CurrentCanvas.DataModel.ImageLayer, rectangleF);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return null;
            }
        }

        private static void DrawViewportBackground(CanvasRenderTarget target)
        {
            target.Clear(target.DisplayBrush.DisplayColor.BackgroundColor);
            target.DrawGrid();
        }

        private void DrawScene(CanvasRenderTarget canvasRenderTarget, DrawingCanvasSurface.Bitmaps bitmaps)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || CurrentCanvas == null)
            {
                return;
            }
            try
            {
                CanvasRenderTarget renderTarget = canvasRenderTarget;
                float strokeWidth = renderTarget.StrokeWidth;
                if (CanvasD2D.PanImage != null)
                {
                    DrawViewportBackground(canvasRenderTarget);
                    Display.DrawImage(canvasRenderTarget, CanvasD2D.PanImage, CanvasD2D.PanRect, 1f);
                    if (CurrentCanvas.NewDrawingObject is { } newDrawingObject)
                    {
                        newDrawingObject.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                    }
                    DrawOrientationIndicator(canvasRenderTarget);
                    return;
                }
                Vector2 scale = new(renderTarget.Transform.M11, renderTarget.Transform.M22);
                bool flag = AreDifferent(scale, BitmapScaling);
                bool activeLayerNeedsRedraw = CanvasLayerState.NeedsRedraw(CurrentCanvas.DataModel);
                Bitmap? activeLayerBitmap = bitmaps.ActiveLayerBitmap;
                bool moved = BitmapTranslation != renderTarget.Transform.Translation;
                if (flag || moved || activeLayerNeedsRedraw || _IsBitmapRefreshRequired || activeLayerBitmap == null)
                {
                    Avalonia.Media.Imaging.RenderTargetBitmap snapshot = renderTarget.Capture(() =>
                    {
                        if (CurrentCanvas.DataModel.ImageLayer != null)
                        {
                            DrawLayerObjects(CurrentCanvas.DataModel.ImageLayer);
                        }
                        RebuildGeometries();
                    });
                    activeLayerBitmap?.Dispose();
                    activeLayerBitmap = bitmaps.ActiveLayerBitmap = snapshot;
                    _IsBitmapRefreshRequired = false;
                    BitmapTranslation = renderTarget.Transform.Translation;
                    BitmapScaling = scale;
                }
                if (activeLayerBitmap != null)
                {
                    DrawViewportBackground(canvasRenderTarget);
                    Matrix3x2 transform = renderTarget.Transform;
                    try
                    {
                        renderTarget.Transform = Matrix3x2.CreateTranslation(transform.Translation - BitmapTranslation);
                        renderTarget.DrawBitmap(activeLayerBitmap, new RectangleF(0, 0, activeLayerBitmap.PixelSize.Width, activeLayerBitmap.PixelSize.Height));
                    }
                    finally
                    {
                        renderTarget.Transform = transform;
                    }
                }
                DrawTemporaryLayer(canvasRenderTarget, otherStrokeWidth);
                if (CurrentCanvas.DataModel.CrossHairLinesLayer != null)
                {
                    DrawLayerObjects(CurrentCanvas.DataModel.CrossHairLinesLayer);
                }
                if (CurrentCanvas.CurrentCommand is DrawCommand drawCommand)
                {
                    drawCommand.NewAddedObjects.ForEach(drawObject =>
                    {
                        drawObject.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                    });
                }
                if (CurrentCanvas.CurrentCommand is TrimCommand trimCommand)
                {
                    // Keep the real hover list for hit testing; only highlight the piece to remove.
                    foreach (IDrawObject piece in trimCommand.RemovalPreview)
                    {
                        piece.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                    }
                }
                else
                {
                    foreach (IDrawObject mouseHoverObject in CurrentCanvas.DataModel.MouseHoverObjects)
                    {
                        mouseHoverObject.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                    }
                }
                DrawToolPreview(renderTarget);
                DrawSelection(renderTarget);
                DrawOrientationIndicator(canvasRenderTarget);
                DrawSelectionRectangle(canvasRenderTarget, strokeWidth);
                if (CurrentCanvas.NewDrawingObject is { } drawingObjectToDraw)
                {
                    drawingObjectToDraw.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                }
                if (CurrentCanvas is CadCanvas cadCanvas)
                {
                    DrawGuides(renderTarget, cadCanvas);
                    cadCanvas.DrawSnapPoints(point => Display.DrawSnapPoint(renderTarget, point));
                }
                if (CurrentCanvas is not CadCanvas wPFCadCanvas)
                {
                    return;
                }
                List<ISnapPoint> list = [];
                for (int index = 0; index < wPFCadCanvas.TemporaryTrackPointData.Count; index++)
                {
                    TemporaryTrackPointData temporaryTrackPointData = wPFCadCanvas.TemporaryTrackPointData[index];
                    if (temporaryTrackPointData == null || temporaryTrackPointData.TemporaryTrackPoints.IsNullOrEmpty())
                    {
                        continue;
                    }
                    Collection<ISnapPoint> temporaryTrackPoints = temporaryTrackPointData.TemporaryTrackPoints;
                    for (int trackIndex = 0; trackIndex < temporaryTrackPoints.Count; trackIndex++)
                    {
                        ISnapPoint otherSnapPoint = temporaryTrackPoints[trackIndex];
                        if (otherSnapPoint != null && !list.Exists(snapPoint => snapPoint.SnapPoint.EqualsInPrecision4(otherSnapPoint.SnapPoint)))
                        {
                            otherSnapPoint.IsAcquired = false;
                            if (wPFCadCanvas.SnapPoint != null && otherSnapPoint.SnapPoint.EqualsInPrecision4(wPFCadCanvas.SnapPoint.SnapPoint))
                            {
                                otherSnapPoint.IsAcquired = wPFCadCanvas.SnapPoint.IsAcquired;
                            }
                            Display.DrawSnapPoint(CanvasD2D.CanvasRenderTarget, otherSnapPoint);
                            list.Add(otherSnapPoint);
                        }
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                if (Debugger.IsAttached)
                {
                    Debugger.Break();
                }
                DrawFallbackFrame(canvasRenderTarget, exception);
            }
        }

        /// <summary>Gives the selection its handles and a size label, not only a colour.</summary>
        private void DrawSelection(CanvasRenderTarget target)
        {
            // A finger hides the values above the drawing, so the size also stands beside the shape that is being pulled.
            if (CanvasD2D.IsTouchInput && CurrentCanvas.CurrentCommand is DrawCommand or EditDrawingNodesCommand &&
                CurrentCanvas.NewDrawingObject is { ObjectType: not CommonEnums.EShape.JoinTool } pulled &&
                pulled.GetBoundingRectWOThreshold() is { } size && (size.Width > 0 || size.Height > 0))
            {
                DrawSize(target, [pulled], pulled.GetBoundingRectWOThreshold(), above: true);
            }

            if (CurrentCanvas.CurrentCommand is not (SelectCommand or NoneCommand) ||
                CurrentCanvas.DataModel.SelectedCount is 0 or >= 100)
            {
                return;
            }

            List<IDrawObject> selected = [.. CurrentCanvas.DataModel.SelectedObjects];
            UnitRectangle bounds = selected[0].GetBoundingRectWOThreshold();
            foreach (IDrawObject shape in selected)
            {
                shape.DrawDx(target, CurrentCanvas);
                bounds = UnitRectangle.Union(bounds, shape.GetBoundingRectWOThreshold());
            }

            Avalonia.Matrix view = ScreenView(target);
            Point[] radiusHandles = CurrentCanvas is CadCanvas cad
                ? [.. CornerRadiusDrag.Handles(cad, out _, out _, out _).Select(handle => new Point(handle.At.X, -handle.At.Y).Transform(view))]
                : [];
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            Point[] corners = CurrentCanvas is CadCanvas group
                ? [.. SelectionResize.Handles(group, out _).Select(corner => new Point(corner.X, -corner.Y).Transform(view))]
                : [];
            SelectionRotate? turning = (CurrentCanvas.CurrentCommand as SelectCommand)?.Turning;
            (UnitPoint At, UnitPoint Edge, UnitPoint Pivot)? handle = turning?.Current ?? (CurrentCanvas is CadCanvas turned ? SelectionRotate.Handle(turned) : null);
            Point[] turn = handle is { } rotate
                ? [new Point(rotate.Edge.X, -rotate.Edge.Y).Transform(view), new Point(rotate.At.X, -rotate.At.Y).Transform(view)]
                : [];
            // The size makes way for the handle.
            DrawSize(target, selected, bounds, above: turn.Length > 0 && turn[1].Y > turn[0].Y + 1 && new Point(0, -bounds.Bottom).Transform(view).Y >= 40);
            if (radiusHandles.Length > 0 || selected.Count > 1 || turn.Length > 0)
            {
                IBrush accent = colors.GetBrush(colors.SelectedObjectColor);
                Pen ring = new(accent, 1.5);
                target.DrawAvaloniaLayer(new Avalonia.Rect(0, 0, CanvasD2D.Bounds.Width, CanvasD2D.Bounds.Height), context =>
                {
                    if (turn.Length > 0)
                    {
                        context.DrawLine(new Pen(accent, 1), turn[0], turn[1]);
                        context.DrawEllipse(Brushes.White, ring, turn[1], 9, 9);
                        using DrawingContext.PushedState place = context.PushTransform(Avalonia.Matrix.CreateTranslation(turn[1].X, turn[1].Y));
                        context.DrawGeometry(null, ring, turnArrow);
                    }

                    foreach (Point radius in radiusHandles)
                    {
                        context.DrawEllipse(Brushes.White, ring, radius, 4.5, 4.5);
                    }

                    if (selected.Count > 1)
                    {
                        SelectionFrame frame = turning?.Frame ?? SelectionFrame.Of(selected, (CurrentCanvas as CadCanvas)?.TurnedShape);
                        UnitPoint[] ends = [frame.At(-1, -1), frame.At(1, -1), frame.At(1, 1), frame.At(-1, 1)];
                        context.DrawGeometry(null, new Pen(accent, 1), new PolylineGeometry(ends.Select(end => new Point(end.X, -end.Y).Transform(view)), isFilled: true));
                    }

                    foreach (Point corner in corners)
                    {
                        context.DrawRectangle(Brushes.White, ring, new Avalonia.Rect(corner.X - 4.5, corner.Y - 4.5, 9, 9), 1.5, 1.5);
                    }
                }, EdgeMode.Antialias, Avalonia.Matrix.CreateScale(target.Density, target.Density));
            }
        }

        /// <summary>The size under the shapes, or above them where a finger does not cover it.</summary>
        private void DrawSize(CanvasRenderTarget target, List<IDrawObject> shapes, UnitRectangle bounds, bool above = false)
        {
            Avalonia.Matrix view = ScreenView(target);
            // The view works in contour coordinates, where Y points down.
            Avalonia.Rect frame = new Avalonia.Rect(new Point(bounds.Left, -bounds.Top).Transform(view),
                new Point(bounds.Right, -bounds.Bottom).Transform(view)).Normalize();
            string caption = CurrentCanvas.CurrentCommand is SelectCommand { TurnedBy: { } angle }
                ? Math.Round(angle, 1).ToString(CurrentCanvas.CurrentUICulture) + "°"
                : SelectionSizeText(shapes, bounds, CurrentCanvas.CurrentUICulture);
            FormattedText text = new(caption, CurrentCanvas.CurrentUICulture,
                FlowDirection.LeftToRight, Typeface.Default, 12, Brushes.White);
            Avalonia.Rect label = new(frame.Center.X - (text.Width / 2) - 6, above ? Math.Max(4, frame.Top - text.Height - 14) : frame.Bottom + 10, text.Width + 12, text.Height + 4);
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            target.DrawAvaloniaLayer(label, context =>
            {
                context.DrawRectangle(colors.GetBrush(colors.SelectedObjectColor), null, label, 4, 4);
                context.DrawText(text, new Point(label.X + 6, label.Y + 2));
            }, EdgeMode.Antialias, Avalonia.Matrix.CreateScale(target.Density, target.Density));
        }

        /// <summary>From the drawing to screen units, so that handles and labels are as large on a phone as on a monitor.</summary>
        private static Avalonia.Matrix ScreenView(CanvasRenderTarget target)
        {
            return target.ViewTransform * Avalonia.Matrix.CreateScale(1 / target.Density, 1 / target.Density);
        }

        private readonly Geometry turnArrow = Geometry.Parse("M 3.6,-2.4 A 4.4,4.4 0 1 0 4.4,1 M 4,-5 L 4,-2 L 1,-2");

        /// <summary>Thin lines showing what the pointer lines up with, and the distances between shapes.</summary>
        private void DrawGuides(CanvasRenderTarget target, CadCanvas canvas)
        {
            List<GuideLineSegment> lines = [.. canvas.Guides];
            // With a selection, hovering another shape measures the room between them.
            if (canvas.CurrentCommand is SelectCommand or NoneCommand && canvas.DataModel.SelectedCount is > 0 and < 100 &&
                canvas.DataModel.MouseHoverObjects.FirstOrDefault(shape => !canvas.DataModel.SelectedObjects.Contains(shape)) is { } hovered)
            {
                lines.AddRange(AlignmentGuides.Distances(RectangleHelper.GetBoundingRectangle([.. canvas.DataModel.SelectedObjects]),
                    hovered.GetBoundingRectWOThreshold()));
            }
            if (lines.Count == 0)
            {
                return;
            }

            Avalonia.Matrix view = ScreenView(target);
            Avalonia.Media.SolidColorBrush brush = new(Color.FromRgb(242, 72, 120));
            Pen pen = new(brush, 1);
            target.DrawAvaloniaLayer(new Avalonia.Rect(0, 0, CanvasD2D.Bounds.Width, CanvasD2D.Bounds.Height), context =>
            {
                foreach (GuideLineSegment line in lines)
                {
                    Point from = new Point(line.From.X, -line.From.Y).Transform(view);
                    Point to = new Point(line.To.X, -line.To.Y).Transform(view);
                    context.DrawLine(pen, from, to);
                    if (line.Distance is { } distance)
                    {
                        FormattedText text = new(Math.Round(distance, 2).ToString(canvas.CurrentUICulture), canvas.CurrentUICulture,
                            FlowDirection.LeftToRight, Typeface.Default, 11, Brushes.White);
                        Avalonia.Rect label = new(((from.X + to.X - text.Width) / 2) - 4, ((from.Y + to.Y - text.Height) / 2) - 1,
                            text.Width + 8, text.Height + 2);
                        context.DrawRectangle(brush, null, label, 3, 3);
                        context.DrawText(text, new Point(label.X + 4, label.Y + 1));
                    }
                }
            }, EdgeMode.Antialias, Avalonia.Matrix.CreateScale(target.Density, target.Density));
        }

        /// <summary>A circle reads as a diameter, a line as a length, anything else as width by height.</summary>
        internal static string SelectionSizeText(IReadOnlyList<IDrawObject> selected, UnitRectangle bounds, CultureInfo culture)
        {
            string Format(double value)
            {
                return Math.Round(value, 2).ToString(culture);
            }

            return selected.Count > 1 && SelectionFrame.Of(selected) is { Angle: not 0 } frame
                ? $"{Format(frame.Width)} × {Format(frame.Height)}"
                : selected.Count == 1 && selected[0].ShapeParam is CircleParameter circle
                ? $"Ø {Format(circle.Radius * 2)}"
                : selected.Count == 1 && selected[0].ShapeParam is LineParameter line
                    ? Format(line.Length)
                : selected.Count == 1 && selected[0].ShapeParam is RectangleParameter rectangle
                    ? $"{Format(rectangle.BrowsableWidth)} × {Format(rectangle.BrowsableHeight)}"
                    : $"{Format(Math.Abs(bounds.Width))} × {Format(Math.Abs(bounds.Height))}";
        }

        private void DrawLayerObjects(ICanvasLayer layer)
        {
            foreach (IDrawObject item in layer.Objects)
            {
                item?.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
            }
            layer.IsDirty = false;
            layer.IsSelectionDirty = false;
        }

        private readonly CanvasOperationPaths toolPaths = new();
        private IReadOnlyList<IDrawObject>? previewObjects;

        /// <summary>Build geometry only when a tool replaces its preview, not on every pointer frame.
        /// This never invalidates the cached bitmap of the real drawing (including large imports).</summary>
        private void DrawToolPreview(CanvasRenderTarget target)
        {
            IReadOnlyList<IDrawObject>? objects = (CurrentCanvas.CurrentCommand as IToolWithPreview)?.Preview;
            if (!ReferenceEquals(objects, previewObjects))
            {
                toolPaths.Clear();
                previewObjects = objects;
                if (objects != null)
                {
                    foreach (IDrawObject item in objects)
                    {
                        if (CanvasContour.CreateGeometry(item) is { } geometry)
                        {
                            toolPaths.GetGroup(item.OperationMode.Mode)?.Children.Add(geometry);
                        }
                    }
                }
            }

            if (toolPaths.GetBounds(target.StrokeWidth) is Avalonia.Rect area)
            {
                DisplayColors colors = target.DisplayBrush.DisplayColor;
                target.DrawAvaloniaLayer(area, context => toolPaths.Draw(context, target.StrokeWidth,
                    colors.GetBrush(colors.SelectedObjectColor), colors.GetBrush(colors.MarkingColor),
                    colors.GetBrush(colors.OpenShapeColor)), EdgeMode.Antialias, target.ViewTransform, .7f);
            }
        }

        private static void DrawOrientationIndicator(CanvasRenderTarget target)
        {
            float inset = 12f * target.Density;
            Avalonia.PixelSize size = target.Size;
            if (size.Width < 70f || size.Height < 70f)
            {
                return;
            }

            Color color = target.UsesScreenColors ? target.DisplayBrush.DisplayColor.SnapPointColor : Colors.Blue;
            target.DrawMarker(CanvasMarkerGeometry.OrientationIndicator, color, false, inset, size.Height - inset);
        }

        private void DrawTemporaryLayer(CanvasRenderTarget target, float strokeWidth)
        {
            ICanvasLayer layer = CurrentCanvas.DataModel.TemporaryLayer;
            if (layer == null)
            {
                return;
            }

            layer.LayerGeometry ??= LayerFactory.CreateLayerGeometry(CanvasD2D.CanvasRenderTarget, CurrentCanvas, layer);
            TemporaryLayerGeometry preview = (TemporaryLayerGeometry)layer.LayerGeometry;
            if (preview.CanDraw())
            {
                ICommand command = CurrentCanvas.CurrentCommand;
                Avalonia.Matrix view = target.ViewTransform;
                float opacity = Math.Min(1f, Math.Max(.65f, strokeWidth));
                if (command is MoveCommand)
                {
                    UnitPoint origin = CurrentCanvas.MCommandHelper.OriginPoint;
                    Point start = PointToScreen(new Point(origin.X, origin.Y));
                    MousePoint = CurrentCanvas.MCommandHelper.LastPoint;
                    Point end = PointToScreen(new Point(MousePoint.X, MousePoint.Y));
                    Point offset = end - start;
                    preview.DrawPreview(target, view * Avalonia.Matrix.CreateTranslation(offset.X, offset.Y), opacity);
                }
                else if ((command is RotateCadCommand or MirrorCadCommand) && layer.GuideObjects.FirstOrDefault() is LineTool guide)
                {
                    UnitPoint pivot = guide.LineParam.StartPoint;
                    Point screenPivot = PointToScreen(new Point(pivot.XWhole, pivot.YWhole));
                    double angle = -ConversionHelper.DegressToRadians(guide.LineParam.Angle);
                    if (command is MirrorCadCommand)
                    {
                        angle *= 2;
                    }

                    Avalonia.Matrix rotation = Avalonia.Matrix.CreateRotation(angle, screenPivot);
                    preview.DrawPreview(target, view * rotation, opacity);
                }
                else if (command is FixErrorCommand)
                {
                    preview.DrawPreview(target, view, opacity);
                }
            }
            preview.DrawGuideObjects();
        }

        private static bool AreDifferent(Vector2 vector, Vector2 otherVector)
        {
            return vector.X != otherVector.X || vector.Y != otherVector.Y;
        }

        private void BuildLayerGeometries(List<ICanvasLayer> canvasLayers)
        {
            ICanvasLayer? canvasLayer = null;
            foreach (ICanvasLayer item in canvasLayers)
            {
                if (item.Type == CommonEnums.CanvasLayers.BackgroundLayer)
                {
                    canvasLayer = item;
                }
                else
                {
                    BuildLayerGeometry(item);
                }
            }
            if (canvasLayer != null)
            {
                BuildLayerGeometry(canvasLayer);
            }
        }

        private void BuildLayerGeometry(ICanvasLayer canvasLayer)
        {
            canvasLayer.LayerGeometry ??= LayerFactory.CreateLayerGeometry(CanvasD2D.CanvasRenderTarget, CurrentCanvas, canvasLayer);
            if (!lookup.TryGetValue(canvasLayer.Type, out LayerGeometryBase? value))
            {
                lookup.Add(canvasLayer.Type, canvasLayer.LayerGeometry);
            }
            else if (value == null)
            {
                lookup[canvasLayer.Type] = canvasLayer.LayerGeometry;
            }
        }

        private void RebuildGeometries()
        {
            if (CurrentCanvas.DataModel == null || CurrentCanvas.DataModel.CanvasLayers.Count <= 0)
            {
                return;
            }
            BuildLayerGeometries(CurrentCanvas.DataModel.CanvasLayers);
            if (CurrentCanvas.DataModel.DimensionLayer != null)
            {
                BuildLayerGeometry(CurrentCanvas.DataModel.DimensionLayer);
            }
            if (CurrentCanvas.DataModel.BackgroundLayer != null)
            {
                BuildLayerGeometry(CurrentCanvas.DataModel.BackgroundLayer);
            }
            foreach (KeyValuePair<CommonEnums.CanvasLayers, LayerGeometryBase> item in lookup)
            {
                item.Value?.Draw();
            }
        }

        private void ClearGeometries()
        {
            foreach (KeyValuePair<CommonEnums.CanvasLayers, LayerGeometryBase> item in lookup)
            {
                item.Value?.Clear();
            }
            lookup.Clear();
        }

        public override void ResetToNew()
        {
            ClearGeometries();
            CanvasD2D.LayerBitmaps.DisposeAll();
        }

    }
}
