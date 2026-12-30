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
            UpdatePointerFocus();
            if (restoreCanvasFocus)
            {
                _ = CanvasD2D.Focus();
            }
        }

        /// <summary>The pointer must not take the focus away while a value is being typed beside the drawing.</summary>
        private void UpdatePointerFocus()
        {
            CanvasD2D.FocusOnPointerEntry = DrawingInputControl == null && !inspector.IsKeyboardFocusWithin;
        }

        internal bool IsTypingSelectionValue => inspector.IsKeyboardFocusWithin;

        /// <summary>Keeps the selection panel in step with the drawing.</summary>
        private void FollowSelection(object? sender, EventArgs e)
        {
            FollowSelection();
        }

        private void FollowSelection()
        {
            if (Dispatcher.UIThread.CheckAccess() && CurrentCanvas is CadCanvas canvas)
            {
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
        internal void DockInspector(bool docked)
        {
            if (inspector.IsDocked == docked)
            {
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
            FollowSelection();
        }

        /// <summary>A narrow drawing gets the panel along the bottom, out of the way of the shape.</summary>
        private void PlaceInspector(object? sender, SizeChangedEventArgs e)
        {
            if (!inspector.IsDocked)
            {
                PlaceInspector(e.NewSize.Width);
            }
        }

        private void PlaceInspector(double width)
        {
            bool narrow = width < 600;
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
            CanvasD2D.TouchPlacesOnRelease = () => CurrentCanvas?.CurrentCommand is DrawCommand or MoveCommand;
            AttachCursorOverlay(cursorImage, cursorToolTip);
            Loaded -= CadCanvasControl_Loaded;
            Loaded += CadCanvasControl_Loaded;
            SizeChanged += PlaceInspector;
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
                canvas.HandleMouseLeftButtonUpCallBack -= FollowSelection;
                canvas.HandleMouseLeftButtonUpCallBack += FollowSelection;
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
                float strokeWidth = 1f / renderTarget.Transform.M11;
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

            Avalonia.Matrix view = target.ViewTransform;
            Point[] radiusHandles = CurrentCanvas is CadCanvas cad
                ? [.. CornerRadiusDrag.Handles(cad, out _, out _, out _).Select(handle => new Point(handle.At.X, -handle.At.Y).Transform(view))]
                : [];
            // The view works in contour coordinates, where Y points down.
            Point first = new Point(bounds.Left, -bounds.Top).Transform(view);
            Point second = new Point(bounds.Right, -bounds.Bottom).Transform(view);
            FormattedText text = new(SelectionSizeText(selected, bounds, CurrentCanvas.CurrentUICulture), CurrentCanvas.CurrentUICulture,
                FlowDirection.LeftToRight, Typeface.Default, 12, Brushes.White);
            Avalonia.Rect label = new(((first.X + second.X - text.Width) / 2) - 6, Math.Max(first.Y, second.Y) + 10, text.Width + 12, text.Height + 4);
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            target.DrawAvaloniaLayer(label, context =>
            {
                context.DrawRectangle(colors.GetBrush(colors.SelectedObjectColor), null, label, 4, 4);
                context.DrawText(text, new Point(label.X + 6, label.Y + 2));
            }, EdgeMode.Antialias, Avalonia.Matrix.Identity);
            if (radiusHandles.Length > 0)
            {
                Pen ring = new(colors.GetBrush(colors.SelectedObjectColor), 1.5);
                target.DrawAvaloniaLayer(new Avalonia.Rect(0, 0, CanvasD2D.Bounds.Width, CanvasD2D.Bounds.Height), context =>
                {
                    foreach (Point handle in radiusHandles)
                    {
                        context.DrawEllipse(Brushes.White, ring, handle, 4.5, 4.5);
                    }
                }, EdgeMode.Antialias, Avalonia.Matrix.Identity);
            }
        }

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

            Avalonia.Matrix view = target.ViewTransform;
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
            }, EdgeMode.Antialias, Avalonia.Matrix.Identity);
        }

        /// <summary>A circle reads as a diameter, a line as a length, anything else as width by height.</summary>
        internal static string SelectionSizeText(IReadOnlyList<IDrawObject> selected, UnitRectangle bounds, CultureInfo culture)
        {
            string Format(double value)
            {
                return Math.Round(value, 2).ToString(culture);
            }

            return selected.Count == 1 && selected[0].ShapeParam is CircleParameter circle
                ? $"Ø {Format(circle.Radius * 2)}"
                : selected.Count == 1 && selected[0].ShapeParam is LineParameter line
                    ? Format(line.Length)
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

        private static void DrawOrientationIndicator(CanvasRenderTarget target)
        {
            const float inset = 12f;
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
