using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using RectangleF = System.Drawing.RectangleF;
using Vector2 = System.Numerics.Vector2;
using Matrix3x2 = System.Numerics.Matrix3x2;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Bitmap = Avalonia.Media.Imaging.Bitmap;
using Point = Avalonia.Point;
using Avalonia.Media;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;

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
            drawingInputHost.Content = control;
            drawingInputHost.IsHitTestVisible = control?.IsHitTestVisible == true;
            CanvasD2D.FocusOnPointerEntry = control == null;
            if (restoreCanvasFocus)
            {
                _ = CanvasD2D.Focus();
            }
        }

        public void PositionDrawingInput(UnitPoint drawingPoint)
        {
            if (DrawingInputControl is not { } control)
            {
                return;
            }

            const double clearance = 10;
            Point point = GetCursorLocation(drawingPoint);
            double panelWidth = drawingInputHost.Bounds.Width;
            if (point.Y <= drawingInputHost.Bounds.Height + clearance)
            {
                if (drawingInputHost.HorizontalAlignment == HorizontalAlignment.Left && point.X <= panelWidth + clearance)
                {
                    drawingInputHost.HorizontalAlignment = HorizontalAlignment.Right;
                }
                else if (drawingInputHost.HorizontalAlignment == HorizontalAlignment.Right && point.X >= Bounds.Width - panelWidth - clearance)
                {
                    drawingInputHost.HorizontalAlignment = HorizontalAlignment.Left;
                }
            }
            control.IsVisible = true;
        }

        public CadCanvasControl()
        {
            InitializeComponent();
            AttachDrawingSurface(host, cadDxBusyIndicator);
            AttachCursorOverlay(cursorImage, cursorToolTip);
            Loaded -= CadCanvasControl_Loaded;
            Loaded += CadCanvasControl_Loaded;
        }

        private void CadCanvasControl_Loaded(object? sender, RoutedEventArgs e)
        {
            CanvasD2D.IsReadyForRendering = false;
            if (CurrentCanvas is CadCanvas canvas)
            {
                UpdateViewPort();
                TemporaryTrackSnapPointHelper.InitializeCursorCrossHairLines(canvas);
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
                if (flag || activeLayerNeedsRedraw || _IsBitmapRefreshRequired || activeLayerBitmap == null)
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
                foreach (IDrawObject mouseHoverObject in CurrentCanvas.DataModel.MouseHoverObjects)
                {
                    mouseHoverObject.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                }
                DrawOrientationIndicator(canvasRenderTarget);
                DrawSelectionRectangle(canvasRenderTarget, strokeWidth);
                if (CurrentCanvas.NewDrawingObject is { } drawingObjectToDraw)
                {
                    drawingObjectToDraw.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                }
                if (CurrentCanvas is CadCanvas cadCanvas)
                {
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
