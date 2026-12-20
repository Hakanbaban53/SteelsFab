using RectangleF = System.Drawing.RectangleF;
using Vector2 = System.Numerics.Vector2;
using Matrix3x2 = System.Numerics.Matrix3x2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using Bitmap = Avalonia.Media.Imaging.Bitmap;
using Point = Avalonia.Point;
using Avalonia.Media;

namespace SteelsCAM.CadCam.Rendering
{
    public partial class CadCanvasControl : DrawingCanvasControl
    {
        private Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> dictionary_0 = new();

        private IModel renderedModel;

        private float float_0 = 1f;

        public UcImageOpacity ImageOpacityControl => ucImageOpacity;
        internal UcDrawingInputControlBase DrawingInputControl => drawingInputHost.Content as UcDrawingInputControlBase;

        public void SetDrawingInput(UcDrawingInputControlBase control)
        {
            UcDrawingInputControlBase previous = DrawingInputControl;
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
                CanvasD2D.Focus();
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

        private void CadCanvasControl_Loaded(object sender, RoutedEventArgs e)
        {
            CanvasD2D.IsReadyForRendering = false;
            if (CurrentCanvas is CadCanvas canvas)
            {
                UpdateViewPort();
                TemporaryTrackSnapPointHelper.InitializeCursorCrossHairLines(canvas);
            }
            CanvasD2D.IsReadyForRendering = true;
        }

        protected override void CanvasD2D_OnRender(CanvasRenderTarget renderTarget, DrawingCanvasSurface.Bitmaps bitmaps)
        {
            if (!Design.IsDesignMode && CreateResourcesIfNeeded(renderTarget))
            {
                IModel model = CurrentCanvas?.DataModel;
                if (!ReferenceEquals(renderedModel, model))
                {
                    renderedModel = model;
                    dictionary_0.Clear();
                    bitmaps.method_0();
                    CanvasD2D.PanImage?.Dispose();
                    CanvasD2D.PanImage = null;
                }
                method_3(renderTarget, bitmaps);
            }
        }

        protected override void CanvasD2D_OnMouseMiddleDown(object sender, EventArgs e)
        {
            if (CanvasD2D.IsPanning && CanvasD2D.PanImage == null)
            {
                List<IDrawObject> allLayerObjects = CurrentCanvas.GetAllLayerObjects();
                if (allLayerObjects.Count != 0)
                {
                    CanvasD2D.PanImage = GeneratePanningImage(allLayerObjects, dictionary_0);
                }
            }
        }

        protected Bitmap GeneratePanningImage(List<IDrawObject> list_0, Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> dictionary_1)
        {
            try
            {
                RectangleF panRect = default;
                RectangleF rectangleF = CalculateViewportForPan(MousePoint, out panRect, allowRotation: false);
                CanvasD2D.PanRect = panRect;
                if (CurrentCanvas.CurrentCommand is DrawCommand)
                {
                    list_0 = (CurrentCanvas.CurrentCommand as DrawCommand).NewAddedObjects;
                }
                else
                {
                    list_0.Clear();
                }
                return CanvasImageEncoder.CreatePanBitmap(CanvasD2D.CanvasRenderTarget, dictionary_1, list_0, CurrentCanvas.DataModel.ImageLayer, rectangleF);
            }
            catch
            {
                return null;
            }
        }

        private static void DrawViewportBackground(CanvasRenderTarget target)
        {
            target.Clear(target.DisplayBrush.DisplayColor.BackgroundColor);
            target.DrawGrid();
        }

        private void method_3(CanvasRenderTarget renderTargetD2D_0, DrawingCanvasSurface.Bitmaps bitmaps_0)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || CurrentCanvas == null)
            {
                return;
            }
            try
            {
                CanvasRenderTarget renderTarget = renderTargetD2D_0;
                float float_ = 1f / renderTarget.Transform.M11;
                if (CanvasD2D.PanImage != null)
                {
                    DrawViewportBackground(renderTargetD2D_0);
                    Display.Instance.DrawImage(renderTargetD2D_0, CanvasD2D.PanImage, CanvasD2D.PanRect, 1f);
                    if (CurrentCanvas.CanDrawNewDrawingObject())
                    {
                        CurrentCanvas.NewDrawingObject.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                    }
                    DrawOrientationIndicator(renderTargetD2D_0);
                    return;
                }
                Vector2 scale = new(renderTarget.Transform.M11, renderTarget.Transform.M22);
                bool flag = method_9(scale, BitmapScaling);
                bool flag3 = method_12();
                Bitmap activeLayerBitmap = bitmaps_0.ActiveLayerBitmap;
                if (flag || flag3 || _IsBitmapRefreshRequired || activeLayerBitmap == null)
                {
                    Avalonia.Media.Imaging.RenderTargetBitmap snapshot = renderTarget.Capture(() =>
                    {
                        if (CurrentCanvas.DataModel.ImageLayer != null)
                        {
                            DrawLayerObjects(CurrentCanvas.DataModel.ImageLayer);
                        }
                        method_14();
                    });
                    activeLayerBitmap?.Dispose();
                    activeLayerBitmap = bitmaps_0.ActiveLayerBitmap = snapshot;
                    _IsBitmapRefreshRequired = false;
                    BitmapTranslation = renderTarget.Transform.Translation;
                    BitmapScaling = scale;
                }
                if (activeLayerBitmap != null)
                {
                    DrawViewportBackground(renderTargetD2D_0);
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
                DrawTemporaryLayer(renderTargetD2D_0, float_0);
                if (CurrentCanvas.DataModel.CrossHairLinesLayer != null)
                {
                    DrawLayerObjects(CurrentCanvas.DataModel.CrossHairLinesLayer);
                }
                if (CurrentCanvas.CurrentCommand is DrawCommand)
                {
                    (CurrentCanvas.CurrentCommand as DrawCommand).NewAddedObjects.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                    });
                }
                foreach (IDrawObject mouseHoverObject in CurrentCanvas.DataModel.MouseHoverObjects)
                {
                    mouseHoverObject.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                }
                DrawOrientationIndicator(renderTargetD2D_0);
                DrawSelectionRectangle(renderTargetD2D_0, float_);
                if (CurrentCanvas.CanDrawNewDrawingObject())
                {
                    CurrentCanvas.NewDrawingObject.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                }
                if (CurrentCanvas is CadCanvas cadCanvas)
                {
                    cadCanvas.DrawSnapPoints(point => Display.DrawSnapPoint(renderTarget, point));
                }
                if (!(CurrentCanvas is CadCanvas { TemporaryTrackPointData: not null } wPFCadCanvas))
                {
                    return;
                }
                List<ISnapPoint> list = new();
                for (int num2 = 0; num2 < wPFCadCanvas.TemporaryTrackPointData.Count; num2++)
                {
                    TemporaryTrackPointData temporaryTrackPointData = wPFCadCanvas.TemporaryTrackPointData[num2];
                    if (temporaryTrackPointData == null || temporaryTrackPointData.TemporaryTrackPoints.IsNullOrEmpty())
                    {
                        continue;
                    }
                    List<ISnapPoint> temporaryTrackPoints = temporaryTrackPointData.TemporaryTrackPoints;
                    for (int num3 = 0; num3 < temporaryTrackPoints.Count; num3++)
                    {
                        ISnapPoint isnapPoint_0 = temporaryTrackPoints[num3];
                        if (isnapPoint_0 != null && !list.Exists((ISnapPoint snapPoint) => snapPoint.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint)))
                        {
                            isnapPoint_0.IsAcquired = false;
                            if (wPFCadCanvas.SnapPoint != null && isnapPoint_0.SnapPoint.EqualsInPrecision4(wPFCadCanvas.SnapPoint.SnapPoint))
                            {
                                isnapPoint_0.IsAcquired = wPFCadCanvas.SnapPoint.IsAcquired;
                            }
                            Display.DrawSnapPoint(CanvasD2D.CanvasRenderTarget, isnapPoint_0);
                            list.Add(isnapPoint_0);
                        }
                    }
                }
            }
            catch (Exception exception_)
            {
                if (Debugger.IsAttached)
                {
                    Debugger.Break();
                }
                DrawFallbackFrame(renderTargetD2D_0, exception_);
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

            Color color = target.UsesScreenColors ? target.DisplayBrush.DisplayColor.SnapPointColor : Avalonia.Media.Colors.Blue;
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
                if (command is MoveCommand or CopyCommand)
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

        private bool method_9(Vector2 vector2_3, Vector2 vector2_4)
        {
            if (vector2_3.X == vector2_4.X)
            {
                return vector2_3.Y != vector2_4.Y;
            }
            return true;
        }

        private void method_10(List<ICanvasLayer> list_0)
        {
            ICanvasLayer canvasLayer = null;
            foreach (ICanvasLayer item in list_0)
            {
                if (item.Type == CommonEnums.CanvasLayers.BackgroundLayer)
                {
                    canvasLayer = item;
                }
                else
                {
                    method_11(item);
                }
            }
            if (canvasLayer != null)
            {
                method_11(canvasLayer);
            }
        }

        private void method_11(ICanvasLayer icanvasLayer_0)
        {
            if (icanvasLayer_0.LayerGeometry == null)
            {
                icanvasLayer_0.LayerGeometry = LayerFactory.CreateLayerGeometry(CanvasD2D.CanvasRenderTarget, CurrentCanvas, icanvasLayer_0);
            }
            if (!dictionary_0.TryGetValue(icanvasLayer_0.Type, out LayerGeometryBase value))
            {
                dictionary_0.Add(icanvasLayer_0.Type, icanvasLayer_0.LayerGeometry);
            }
            else if (value == null)
            {
                dictionary_0[icanvasLayer_0.Type] = icanvasLayer_0.LayerGeometry;
            }
        }

        private bool method_12()
        {
            if (CurrentCanvas.DataModel == null)
            {
                return false;
            }
            if (method_13(CurrentCanvas.DataModel.ImageLayer))
            {
                return true;
            }
            if (method_13(CurrentCanvas.DataModel.DimensionLayer))
            {
                return true;
            }
            if (method_13(CurrentCanvas.DataModel.BackgroundLayer))
            {
                return true;
            }
            foreach (ICanvasLayer canvasLayer in CurrentCanvas.DataModel.CanvasLayers)
            {
                if (canvasLayer.IsDirty || canvasLayer.IsSelectionDirty)
                {
                    return true;
                }
            }
            return false;
        }

        private bool method_13(ICanvasLayer icanvasLayer_0)
        {
            if (icanvasLayer_0 != null)
            {
                if (!icanvasLayer_0.IsDirty)
                {
                    return icanvasLayer_0.IsSelectionDirty;
                }
                return true;
            }
            return false;
        }

        private void method_14()
        {
            if (CurrentCanvas.DataModel == null || CurrentCanvas.DataModel.CanvasLayers.Count <= 0)
            {
                return;
            }
            method_10(CurrentCanvas.DataModel.CanvasLayers);
            if (CurrentCanvas.DataModel.DimensionLayer != null)
            {
                method_11(CurrentCanvas.DataModel.DimensionLayer);
            }
            if (CurrentCanvas.DataModel.BackgroundLayer != null)
            {
                method_11(CurrentCanvas.DataModel.BackgroundLayer);
            }
            foreach (KeyValuePair<CommonEnums.CanvasLayers, LayerGeometryBase> item in dictionary_0)
            {
                if (item.Value != null)
                {
                    item.Value.Draw();
                }
            }
        }

        private void method_15()
        {
            foreach (KeyValuePair<CommonEnums.CanvasLayers, LayerGeometryBase> item in dictionary_0)
            {
                if (item.Value != null)
                {
                    item.Value.Clear();
                }
            }
            dictionary_0.Clear();
        }

        public override void ResetToNew()
        {
            method_15();
            CanvasD2D.bitmaps.method_0();
        }

    }
}
