using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Rendering;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Controls.RulerControl;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using RectangleF = System.Drawing.RectangleF;
using Vector2 = System.Numerics.Vector2;
using Matrix3x2 = System.Numerics.Matrix3x2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using SteelsFab.Appearance;
using AvRect = Avalonia.Rect;
using Bitmap = Avalonia.Media.Imaging.Bitmap;
using DrawingGroup = Avalonia.Media.DrawingGroup;
using AvPoint = Avalonia.Point;
using Avalonia;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Canvases
{
    internal partial class CamCanvasControl : DrawingCanvasControl
    {
        private bool _previewFitsInViewport;

        private readonly float _previewOpacity = 1f;

        private float _rulerThickness = 50f;

        private RectangleF _previewRect;

        private AvRect _horizontalRulerBounds;

        private AvRect _verticalRulerBounds;

        private RectangleF _movingPreviewRect;

        private RectangleF _shadowPreviewRect;

        private DrawingGroup? horizontalRuler;

        private DrawingGroup? verticalRuler;

        private UnitPoint rulerOrigin;

        internal event Action<CommonEnums.EFlipType>? SheetMirrorRequested;
        internal event Action<CommonEnums.ERotationDirection>? SheetRotationRequested;

        internal void SetSheetControlsVisible(bool visible)
        {
            gridSheetControlPanel.IsVisible = visible;
        }

        private void OnMirrorSheetHClick(object sender, RoutedEventArgs e)
        {
            SheetMirrorRequested?.Invoke(CommonEnums.EFlipType.YFlip);
        }

        private void OnMirrorSheetVClick(object sender, RoutedEventArgs e)
        {
            SheetMirrorRequested?.Invoke(CommonEnums.EFlipType.XFlip);
        }

        private void OnRotateSheetCWClick(object sender, RoutedEventArgs e)
        {
            SheetRotationRequested?.Invoke(CommonEnums.ERotationDirection.CW);
        }

        private void OnRotateSheetCCWClick(object sender, RoutedEventArgs e)
        {
            SheetRotationRequested?.Invoke(CommonEnums.ERotationDirection.CCW);
        }

        private readonly Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> _layerGeometries = [];


        public CamCanvasControl()
        {
            InitializeComponent();
            CanvasD2D.AppMode = "CAM";
            AttachDrawingSurface(host, camDxBusyIndicator);
            cursorImage.IsCam = true;
            AttachCursorOverlay(cursorImage);
            Loaded -= CamCanvasControl_Loaded;
            Loaded += CamCanvasControl_Loaded;
            DataContext = this;
        }

        private void CamCanvasControl_Loaded(object? sender, RoutedEventArgs e)
        {
            if (CurrentCanvas != null)
            {
                rulerOrigin = default;
                CanvasD2D.IsReadyForRendering = false;
                if (CanvasD2D.CanvasRenderTarget.IsReady)
                {
                    CanvasD2D.SetDefaultTransform(default);
                    CanvasD2D.SetFitToWindow(new SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF(0.0, 0.0, CurrentCanvas.Width, CurrentCanvas.Height));
                    CanvasD2D.ForceRenderTargetUpdate();
                }
                UpdateRuler();
                CanvasD2D.IsReadyForRendering = true;
            }
        }

        protected override void CanvasD2DOnRender(CanvasRenderTarget renderTarget, DrawingCanvasSurface.Bitmaps bitmaps)
        {
            if (!Design.IsDesignMode && CreateResourcesIfNeeded(renderTarget))
            {
                RenderScene(renderTarget, bitmaps);
            }
        }

        protected override void CanvasD2DOnMouseRightDown(object? sender, EventArgs e)
        {
            _ = CurrentCanvas.OnMouseRightButtonDown(UpdatePointerPosition());
        }

        protected override void CanvasD2DOnMouseMiddleDown(object? sender, EventArgs e)
        {
            if (CanvasD2D.IsPanning && CanvasD2D.PanImage == null)
            {
                UpdateRuler(isPanning: true);
                if (CurrentCanvas.GetAllLayerObjects().Count != 0)
                {
                    CanvasD2D.PanImage = GeneratePanningImage((CamCanvas)CurrentCanvas);
                }
            }
        }

        protected override void CanvasD2DOnMouseMiddleDownDoubleClick(object? sender, EventArgs e)
        {
            CanvasD2D.SetFitToWindow(new SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF(0f - _rulerThickness, 0f - _rulerThickness, CurrentCanvas.Width + _rulerThickness, CurrentCanvas.Height + _rulerThickness));
            UpdateViewPort();
            DoInvalidate();
        }

        protected override void CanvasD2DOnFrameBuffersReleased(CanvasRenderTarget renderTarget)
        {
            base.CanvasD2DOnFrameBuffersReleased(renderTarget);
            ResetRuler();
        }

        protected override void CanvasD2DOnRenderTargetChanged(CanvasRenderTarget renderTarget)
        {
            base.CanvasD2DOnRenderTargetChanged(renderTarget);
            UpdateViewPort();
        }

        private void RenderScene(CanvasRenderTarget surface, DrawingCanvasSurface.Bitmaps bitmaps)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || CurrentCanvas == null || surface?.IsReady != true || bitmaps == null)
            {
                return;
            }
            try
            {
                CanvasRenderTarget renderTarget = surface;
                CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
                float pixelSize = 1f / renderTarget.Transform.M11;
                Avalonia.Media.Color background = surface.DisplayBrush.DisplayColor.BackgroundColor;
                if (CanvasD2D.IsPanning && CanvasD2D.PanImage is Bitmap panImage)
                {
                    renderTarget.Clear(background);
                    Display.DrawImage(surface, panImage, CanvasD2D.PanRect, 1f);
                    if (CurrentCanvas.CanDrawNewDrawingObject())
                    {
                        (CurrentCanvas.NewDrawingObject ?? throw new UnreachableException("NewDrawingObject has no value.")).DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                    }
                    Display.DrawSnapPoint(CanvasD2D.CanvasRenderTarget, new OriginSnapPoint(SheetOriginPointOffset));
                    DrawRulers(surface, pixelSize, camCanvas);
                    return;
                }
                if (CanvasD2D.IsPanning)
                {
                    UpdateViewPort();
                    _IsBitmapRefreshRequired = true;
                }
                Vector2 scale = new(renderTarget.Transform.M11, renderTarget.Transform.M22);
                bool scaleChanged = IsScalingChanged(scale, BitmapScaling);
                bool layersChanged = CanvasLayerState.NeedsRedraw(CurrentCanvas.DataModel);
                ICanvasLayer temporaryLayer = CurrentCanvas.DataModel.TemporaryLayer;
                if (scaleChanged || _IsBitmapRefreshRequired)
                {
                    temporaryLayer.LayerGeometry ??= LayerFactory.CreateLayerGeometry(CanvasD2D.CanvasRenderTarget, CurrentCanvas, temporaryLayer);
                }
                if (temporaryLayer.LayerGeometry is TempCamLayerGeometry geometry && geometry.CanDraw())
                {
                    if (scaleChanged || _IsBitmapRefreshRequired || bitmaps.TemporaryLayerBitmap == null || !geometry.StopGeometryEditing)
                    {
                        bitmaps.TemporaryLayerBitmap?.Dispose();
                        bitmaps.TemporaryLayerBitmap = CreateTemporaryBitmap();
                        TempLayerBitmapTranslation = renderTarget.Transform.Translation;
                        if (CurrentCanvas.CurrentCommand is MoveCommand or ManualNestingCommand)
                        {
                            bitmaps.TemporaryLayerBitmapShadow?.Dispose();
                            bitmaps.TemporaryLayerBitmapShadow = CreateShadowBitmap();
                        }
                    }
                }
                else
                {
                    bitmaps.TemporaryLayerBitmap?.Dispose();
                    bitmaps.TemporaryLayerBitmapShadow?.Dispose();
                    bitmaps.TemporaryLayerBitmap = null;
                    bitmaps.TemporaryLayerBitmapShadow = null;
                }
                Bitmap? bitmap = bitmaps.ActiveLayerBitmap;
                if (scaleChanged || layersChanged || _IsBitmapRefreshRequired || bitmap == null)
                {
                    Avalonia.Media.Imaging.RenderTargetBitmap snapshot = renderTarget.Capture(() =>
                    {
                        Display.DrawCamSheet(renderTarget, CamSheetRectangle(camCanvas), GetUsedPortions(camCanvas), pixelSize);
                        if (CurrentCanvas.DataModel.ImageLayer != null)
                        {
                            DrawImageLayer(CurrentCanvas.DataModel.ImageLayer);
                        }
                        DrawLayers();
                    });
                    bitmap?.Dispose();
                    bitmap = bitmaps.ActiveLayerBitmap = snapshot;
                    _IsBitmapRefreshRequired = false;
                    BitmapTranslation = renderTarget.Transform.Translation;
                    BitmapScaling = scale;
                }
                if (bitmap != null)
                {
                    renderTarget.Clear(background);
                    Matrix3x2 transform = renderTarget.Transform;
                    try
                    {
                        renderTarget.Transform = Matrix3x2.CreateTranslation(transform.Translation - BitmapTranslation);
                        renderTarget.DrawBitmap(bitmap, new RectangleF(0, 0, bitmap.PixelSize.Width, bitmap.PixelSize.Height));
                    }
                    finally
                    {
                        renderTarget.Transform = transform;
                    }
                }
                if (CurrentCanvas.DataModel.TemporaryLayer != null)
                {
                    Matrix3x2 transform2 = renderTarget.Transform;
                    ICommand currentCommand = CurrentCanvas.CurrentCommand;
                    if (_previewFitsInViewport)
                    {
                        _previewRect = _movingPreviewRect;
                    }
                    if (bitmaps.TemporaryLayerBitmap != null)
                    {
                        if (currentCommand is not MoveCommand and not ManualNestingCommand)
                        {
                            if (currentCommand is CopyAsArrayCommand)
                            {
                                Dictionary<Vector2, int>? bitmapOffsets = (CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData ?? throw new UnreachableException("CopyArrayMouseMoveCommandData has no value.")).BitmapOffsets;
                                if (bitmapOffsets != null && bitmapOffsets.Count > 0)
                                {
                                    foreach (Vector2 key in bitmapOffsets.Keys)
                                    {
                                        RectangleF rectangleF = _previewRect;
                                        rectangleF.Offset(key.X, key.Y);
                                        Display.DrawImage(surface, bitmaps.TemporaryLayerBitmap, rectangleF, _previewOpacity);
                                    }
                                }
                            }
                            else if (currentCommand is RotateCommand)
                            {
                                if (CurrentCanvas.DataModel.TemporaryLayer.IsDirty && !((TempCamLayerGeometry)(CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value."))).StopGeometryEditing)
                                {
                                    CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.CommitOffset();
                                }
                                MovingCamShapeData manualNestingMovingCamShapeData = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData;
                                UnitPoint movingStartPoint = manualNestingMovingCamShapeData.MovingStartPoint;
                                AvPoint point = PointToScreen(new AvPoint(movingStartPoint.XWhole, movingStartPoint.YWhole));
                                double num = ConversionHelper.DegressToRadians(0.0 - manualNestingMovingCamShapeData.RotationAngle);
                                UnitPoint rotationReferencePoint = manualNestingMovingCamShapeData.RotationReferencePoint;
                                AvPoint otherPoint = PointToScreen(new AvPoint(rotationReferencePoint.XWhole, rotationReferencePoint.YWhole));
                                Matrix3x2 matrix3x = Matrix3x2.CreateRotation((float)num, new Vector2((float)otherPoint.X, (float)otherPoint.Y));
                                UnitPoint unitPoint = movingStartPoint + manualNestingMovingCamShapeData.Offset;
                                AvPoint thirdPoint = PointToScreen(new AvPoint(unitPoint.XWhole, unitPoint.YWhole));
                                AvPoint vector = thirdPoint - point;
                                Matrix3x2 matrix3x2 = Matrix3x2.CreateTranslation((float)vector.X, (float)vector.Y);
                                Matrix3x2 transform3 = transform2 * matrix3x2 * matrix3x;
                                renderTarget.Transform = transform3;
                                Display.DrawImage(surface, bitmaps.TemporaryLayerBitmap, _previewRect, _previewOpacity);
                                renderTarget.Transform = transform2;
                                (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value.")).DrawGuideObjects();
                            }
                            else
                            {
                                Display.DrawImage(surface, bitmaps.TemporaryLayerBitmap, _previewRect, _previewOpacity);
                            }
                        }
                        else if (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry != null)
                        {
                            if (CurrentCanvas.DataModel.TemporaryLayer.IsDirty && !((TempCamLayerGeometry)CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry).StopGeometryEditing)
                            {
                                CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.CommitOffset();
                            }
                            MovingCamShapeData manualNestingMovingCamShapeData2 = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData;
                            UnitPoint movingStartPoint2 = manualNestingMovingCamShapeData2.MovingStartPoint;
                            AvPoint fourthPoint = PointToScreen(new AvPoint(movingStartPoint2.XWhole, movingStartPoint2.YWhole));
                            double num2 = ConversionHelper.DegressToRadians(0.0 - manualNestingMovingCamShapeData2.RotationAngle);
                            if (_previewFitsInViewport)
                            {
                                UnitPoint shadowRotationReferencePoint = manualNestingMovingCamShapeData2.ShadowRotationReferencePoint;
                                AvPoint point5 = PointToScreen(new AvPoint(shadowRotationReferencePoint.XWhole, shadowRotationReferencePoint.YWhole));
                                Matrix3x2 matrix3x3 = Matrix3x2.CreateRotation((float)num2, new Vector2((float)point5.X, (float)point5.Y));
                                UnitPoint otherUnitPoint = movingStartPoint2 + manualNestingMovingCamShapeData2.ShadowOffset;
                                Vector2 vector2;
                                if (_shadowPreviewRect != RectangleF.Empty)
                                {
                                    UnitPoint thirdUnitPoint = new((double)_shadowPreviewRect.Left - movingStartPoint2.XWhole, (double)(0f - _shadowPreviewRect.Bottom) - movingStartPoint2.YWhole);
                                    vector2 = new Vector2((float)(otherUnitPoint.XWhole + thirdUnitPoint.XWhole), 0f - (float)(otherUnitPoint.YWhole + (double)_shadowPreviewRect.Height + thirdUnitPoint.YWhole));
                                }
                                else
                                {
                                    vector2 = new Vector2((float)otherUnitPoint.XWhole, 0f - (float)(otherUnitPoint.YWhole + (double)_shadowPreviewRect.Height));
                                }
                                RectangleF rectangleF2 = new(vector2.X, vector2.Y, _shadowPreviewRect.Width, _shadowPreviewRect.Height);
                                Matrix3x2 transform4 = transform2 * matrix3x3;
                                UnitPoint rotationReferencePoint2 = manualNestingMovingCamShapeData2.RotationReferencePoint;
                                AvPoint point6 = PointToScreen(new AvPoint(rotationReferencePoint2.XWhole, rotationReferencePoint2.YWhole));
                                Matrix3x2 matrix3x4 = Matrix3x2.CreateRotation((float)num2, new Vector2((float)point6.X, (float)point6.Y));
                                UnitPoint fourthUnitPoint = movingStartPoint2 + manualNestingMovingCamShapeData2.Offset;
                                Vector2 vector3;
                                if (_movingPreviewRect != RectangleF.Empty)
                                {
                                    UnitPoint unitPoint5 = new((double)_movingPreviewRect.Left - movingStartPoint2.XWhole, (double)(0f - _movingPreviewRect.Bottom) - movingStartPoint2.YWhole);
                                    vector3 = new Vector2((float)(fourthUnitPoint.XWhole + unitPoint5.XWhole), 0f - (float)(fourthUnitPoint.YWhole + (double)_movingPreviewRect.Height + unitPoint5.YWhole));
                                }
                                else
                                {
                                    vector3 = new Vector2((float)fourthUnitPoint.XWhole, 0f - (float)(fourthUnitPoint.YWhole + (double)_movingPreviewRect.Height));
                                }
                                RectangleF rectangleF3 = new(vector3.X, vector3.Y, _movingPreviewRect.Width, _movingPreviewRect.Height);
                                Matrix3x2 transform5 = transform2 * matrix3x4;
                                renderTarget.Transform = transform5;
                                Display.DrawImage(surface, bitmaps.TemporaryLayerBitmap, rectangleF3, _previewOpacity);
                                renderTarget.Transform = transform4;
                                bitmaps.TemporaryLayerBitmapShadow ??= CreateShadowBitmap();
                                if (bitmaps.TemporaryLayerBitmapShadow != null)
                                {
                                    Display.DrawImage(surface, bitmaps.TemporaryLayerBitmapShadow, rectangleF2, _previewOpacity);
                                }
                            }
                            else
                            {
                                UnitPoint shadowRotationReferencePoint2 = manualNestingMovingCamShapeData2.ShadowRotationReferencePoint;
                                AvPoint point7 = PointToScreen(new AvPoint(shadowRotationReferencePoint2.XWhole, shadowRotationReferencePoint2.YWhole));
                                Matrix3x2 matrix3x5 = Matrix3x2.CreateRotation((float)num2, new Vector2((float)point7.X, (float)point7.Y));
                                UnitPoint unitPoint6 = movingStartPoint2 + manualNestingMovingCamShapeData2.ShadowOffset;
                                AvPoint point8 = PointToScreen(new AvPoint(unitPoint6.XWhole, unitPoint6.YWhole));
                                AvPoint vector4 = point8 - fourthPoint;
                                Matrix3x2 matrix3x6 = Matrix3x2.CreateTranslation((float)vector4.X, (float)vector4.Y);
                                Matrix3x2 transform6 = transform2 * matrix3x6 * matrix3x5;
                                UnitPoint rotationReferencePoint3 = manualNestingMovingCamShapeData2.RotationReferencePoint;
                                AvPoint point9 = PointToScreen(new AvPoint(rotationReferencePoint3.XWhole, rotationReferencePoint3.YWhole));
                                Matrix3x2 matrix3x7 = Matrix3x2.CreateRotation((float)num2, new Vector2((float)point9.X, (float)point9.Y));
                                UnitPoint unitPoint7 = movingStartPoint2 + manualNestingMovingCamShapeData2.Offset;
                                AvPoint point10 = PointToScreen(new AvPoint(unitPoint7.XWhole, unitPoint7.YWhole));
                                AvPoint vector5 = point10 - fourthPoint;
                                Matrix3x2 matrix3x8 = Matrix3x2.CreateTranslation((float)vector5.X, (float)vector5.Y);
                                Matrix3x2 transform7 = transform2 * matrix3x8 * matrix3x7;
                                renderTarget.Transform = transform7;
                                Display.DrawImage(surface, bitmaps.TemporaryLayerBitmap, _previewRect, _previewOpacity);
                                renderTarget.Transform = transform6;
                                Display.DrawImage(surface, bitmaps.TemporaryLayerBitmapShadow, _previewRect, _previewOpacity);
                            }
                            renderTarget.Transform = transform2;
                            (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value.")).DrawGuideObjects();
                        }
                    }
                    else if (CurrentCanvas.DataModel.TemporaryLayer.Objects.Any() || CurrentCanvas.DataModel.TemporaryLayer.GuideObjects.Count != 0)
                    {
                        renderTarget.Transform = transform2;
                        (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value.")).Draw();
                    }
                }
                DrawSelectedBevelEdges(camCanvas, pixelSize);
                if (CurrentCanvas.CanDrawNewDrawingObject())
                {
                    (CurrentCanvas.NewDrawingObject ?? throw new UnreachableException("NewDrawingObject has no value.")).DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                }
                if (CurrentCanvas.SnapPoint != null)
                {
                    Display.DrawSnapPoint(CanvasD2D.CanvasRenderTarget, CurrentCanvas.SnapPoint);
                }
                if (camCanvas.SuggestedSnapPoint != null)
                {
                    Display.DrawSnapPoint(CanvasD2D.CanvasRenderTarget, camCanvas.SuggestedSnapPoint);
                }
                if (camCanvas.RemnantShape is { } remnant)
                {
                    DrawingGroup drawing = new();
                    using (Avalonia.Media.DrawingContext context = drawing.Open())
                    {
                        remnant.DrawOverview(context, surface.DisplayBrush.DisplayColor, pixelSize, renderTarget.Transform.M11);
                    }

                    surface.DrawAvaloniaLayer(drawing, pixelSize);
                }
                DrawSelectionRectangle(surface, pixelSize);
                Display.DrawSnapPoint(CanvasD2D.CanvasRenderTarget, new OriginSnapPoint(SheetOriginPointOffset));
                DrawRulers(surface, pixelSize, camCanvas);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                DrawFallbackFrame(surface, exception);
            }
        }

        private void DrawSelectedBevelEdges(CamCanvas canvas, float strokeWidth)
        {
            if (!canvas.IsBevelEdgeSelectionModeOn || canvas.DataModel == null || canvas.DataModel.SelectedCount == 0)
            {
                return;
            }

            CanvasRenderTarget target = CanvasD2D.CanvasRenderTarget;
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            float width = strokeWidth * 1.75f;
            DrawingGroup drawing = CanvasObjectDrawing.Record(canvas.DataModel.SelectedObjects.Where(item => item is not CAMShapeTool),
                colors.GetBrush(colors.OriginPointColor), width);
            target.DrawAvaloniaLayer(drawing, width, Avalonia.Media.EdgeMode.Antialias);
        }

        private static RectangleF CamSheetRectangle(CamCanvas canvas)
        {
            return new(0, -(float)canvas.Height, (float)canvas.Width, (float)canvas.Height);
        }

        private static List<UsedPortionTool> GetUsedPortions(CamCanvas canvas)
        {
            return [.. canvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
        }

        private void DrawImageLayer(ICanvasLayer layer)
        {
            foreach (IDrawObject drawingObject in layer.Objects)
            {
                drawingObject?.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
            }
            layer.IsDirty = false;
            layer.IsSelectionDirty = false;
        }

        protected override void UpdateViewPort()
        {
            if (CanvasD2D.CanvasRenderTarget.IsReady && CanvasD2D.CanvasRenderTarget.Transform.M11 != 0f)
            {
                base.UpdateViewPort();
                UpdateRuler();
            }
        }

        private void DrawRulers(CanvasRenderTarget renderTarget, float strokeWidth, CamCanvas canvas)
        {
            if (canvas.ConfigurationSettings.IsRulerVisible)
            {
                DrawSheetRulers(renderTarget, strokeWidth, canvas, CanvasD2D.IsPanning && CanvasD2D.PanImage != null);
            }
        }

        public override void UpdateFromConfigurationSettings(Configuration configuration)
        {
            base.UpdateFromConfigurationSettings(configuration);
            UpdateRuler(CanvasD2D.IsPanning);
        }

        private UnitPoint GetPreviewAnchor()
        {
            if (CurrentCanvas != null && CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData != null && CurrentCanvas.CurrentCommand is MoveCommand)
            {
                return CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.MovingStartPoint;
            }
            if ((CurrentCanvas ?? throw new UnreachableException("CurrentCanvas has no value.")).CurrentCommand is ManualNestingCommand && ManualNesting.CurrentShape is { } currentShape)
            {
                return new UnitPoint(currentShape.CurrentLocation.Left - currentShape.GeometryOffset.XWhole, currentShape.CurrentLocation.Top - currentShape.GeometryOffset.YWhole);
            }
            if (CurrentCanvas != null && CurrentCanvas.DataModel.SelectedCount > 0)
            {
                SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(CurrentCanvas.DataModel.SelectedObjects.ToList());
                return RectangleHelper.RectangleCenterPoint(boundingRectangle);
            }
            return MousePoint;
        }

        private IEnumerable<CAMShapeTool> GetTemporaryShapes(bool shadow)
        {
            return CurrentCanvas.DataModel.TemporaryLayer.Objects.OfType<CAMShapeTool>().Where(shape => shape.IsShadowShape == shadow);
        }

        private bool FitsInTemporaryPreview(bool shadow)
        {
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(GetTemporaryShapes(shadow).Cast<IDrawObject>().ToList());
            _previewFitsInViewport = boundingRectangle.Width < (double)_previewRect.Width && boundingRectangle.Height < (double)_previewRect.Height;
            return _previewFitsInViewport;
        }

        protected static bool IsScalingChanged(Vector2 scale, Vector2 previousScale)
        {
            return scale.X != previousScale.X || scale.Y != previousScale.Y;
        }

        private Bitmap? GeneratePanningImage(CamCanvas canvas)
        {
            try
            {
                RectangleF viewport = CalculateViewportForPan(MousePoint, out RectangleF panRect, allowRotation: false);
                CanvasD2D.PanRect = panRect;
                List<IDrawObject>? newObjects = (canvas.CurrentCommand as DrawCommand)?.NewAddedObjects;
                return CanvasImageEncoder.CreateCamPanBitmap(CanvasD2D.CanvasRenderTarget, CamSheetRectangle(canvas),
                    GetUsedPortions(canvas), _layerGeometries, newObjects, canvas.DataModel.ImageLayer, viewport);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return null;
            }
        }

        private RenderTargetBitmap? CreateMovingPreview()
        {
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel([.. GetTemporaryShapes(shadow: false)]);
            _ = new RectangleF((float)boundingRectangleIncludingBevel.Left, (float)boundingRectangleIncludingBevel.Top, (float)boundingRectangleIncludingBevel.Width, (float)boundingRectangleIncludingBevel.Height);
            TempCamLayerGeometry? tempCamLayerGeometry = CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry as TempCamLayerGeometry;
            return tempCamLayerGeometry?.CreatePreviewBitmap(CanvasD2D.CanvasRenderTarget, boundingRectangleIncludingBevel, out _movingPreviewRect);
        }

        private Bitmap? CreateTemporaryBitmap()
        {
            RectangleF rectangleF = CalculateViewportForPan(GetPreviewAnchor(), out _previewRect);
            if (FitsInTemporaryPreview(shadow: false))
            {
                return CreateMovingPreview();
            }
            Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> dictionary = new()
            {
                { CommonEnums.CanvasLayers.TemporaryLayer, CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value.") }
            };
            return CanvasImageEncoder.CreatePanBitmap(CanvasD2D.CanvasRenderTarget, dictionary, null, null, rectangleF);
        }

        private RenderTargetBitmap? CreateShadowPreview(TempCamLayerGeometry geometry)
        {
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel([.. GetTemporaryShapes(shadow: true)]);
            _ = new RectangleF((float)boundingRectangleIncludingBevel.Left, (float)boundingRectangleIncludingBevel.Top, (float)boundingRectangleIncludingBevel.Width, (float)boundingRectangleIncludingBevel.Height);
            return geometry.CreatePreviewBitmap(CanvasD2D.CanvasRenderTarget, boundingRectangleIncludingBevel, out _shadowPreviewRect, shadow: true);
        }

        private Bitmap? CreateShadowBitmap()
        {
            RectangleF rectangleF = CalculateViewportForPan(GetPreviewAnchor(), out _previewRect);
            bool fitsInPreview = FitsInTemporaryPreview(shadow: true);
            return CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry switch
            {
                TempCamLayerGeometry geometry when fitsInPreview => CreateShadowPreview(geometry),
                TempCamLayerGeometry geometry => CanvasImageEncoder.CreateShadowBitmap(CanvasD2D.CanvasRenderTarget, geometry, rectangleF),
                _ => null
            };
        }

        private void CacheLayerGeometry(ICanvasLayer canvasLayer)
        {
            canvasLayer.LayerGeometry ??= LayerFactory.CreateLayerGeometry(CanvasD2D.CanvasRenderTarget, CurrentCanvas, canvasLayer);
            if (!_layerGeometries.TryGetValue(canvasLayer.Type, out LayerGeometryBase? value))
            {
                _layerGeometries.Add(canvasLayer.Type, canvasLayer.LayerGeometry);
            }
            else if (value == null)
            {
                _layerGeometries[canvasLayer.Type] = canvasLayer.LayerGeometry;
            }
        }

        private void DrawLayers()
        {
            if (CurrentCanvas.DataModel == null)
            {
                return;
            }
            if (CurrentCanvas.DataModel.BackgroundLayer != null)
            {
                CacheLayerGeometry(CurrentCanvas.DataModel.BackgroundLayer);
            }
            foreach (ICanvasLayer layer in CurrentCanvas.DataModel.CanvasLayers)
            {
                CacheLayerGeometry(layer);
            }
            if (CurrentCanvas.DataModel.DimensionLayer != null)
            {
                CacheLayerGeometry(CurrentCanvas.DataModel.DimensionLayer);
            }
            foreach (KeyValuePair<CommonEnums.CanvasLayers, LayerGeometryBase> item in _layerGeometries)
            {
                item.Value?.Draw();
            }
        }

        private void ClearLayerGeometries()
        {
            foreach (KeyValuePair<CommonEnums.CanvasLayers, LayerGeometryBase> item in _layerGeometries)
            {
                item.Value?.Clear();
            }
            _layerGeometries.Clear();
        }

        internal void SetRulerOrigin(UnitPoint origin)
        {
            rulerOrigin = origin;
            UpdateRuler();
        }

        public void UpdateRuler(bool isPanning = false)
        {
            ResetRuler();
            float zoom = CanvasD2D.CanvasRenderTarget.Transform.M11;
            if (CurrentCanvas is not CamCanvas canvas || !canvas.ConfigurationSettings.IsRulerVisible ||
                !CanvasD2D.CanvasRenderTarget.IsReady || !CanvasViewport.IsValidScale(zoom))
            {
                return;
            }

            Configuration settings = canvas.ConfigurationSettings;
            ThemeColors colors = new(ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark);
            Avalonia.Media.Color rulerBackground = Avalonia.Media.Color.FromUInt32(0xFF000000 | colors.Surface);
            Avalonia.Media.Color rulerForeground = Avalonia.Media.Color.FromUInt32(0xFF000000 | colors.Muted);
            Avalonia.Media.Typeface typeface = new(FontFamily,
                weight: Avalonia.Media.FontWeight.Thin);
            double fontSize = settings.RulerStyle == CommonEnums.RulerStyle.Thick ? 12 : 11;
            int rulerSize = settings.GetRulerSize();
            _rulerThickness = rulerSize / zoom;

            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF viewport = canvas.ViewPort;
            if (isPanning)
            {
                viewport = new SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF(viewport.Left - viewport.Width, viewport.Top - viewport.Height,
                    viewport.Width * 3, viewport.Height * 3);
            }

            double left = Math.Max(viewport.Left, 0);
            double right = Math.Min(viewport.Right, canvas.Width);
            double top = Math.Max(viewport.Top, 0);
            double bottom = Math.Min(viewport.Bottom, canvas.Height);
            Matrix scale = Matrix.CreateScale(1.0 / zoom, 1.0 / zoom);
            if (viewport.Top <= 0 && right > left)
            {
                _horizontalRulerBounds = new AvRect(left, 0, right - left, _rulerThickness);
                SheetRulerDrawing ruler = new(new Size(canvas.Width, rulerSize),
                    RulerOrientation.orHorizontal, RulerAlignment.raTopOrLeft, zoom, rulerOrigin.X,
                    5, typeface, fontSize, rulerBackground, rulerForeground);
                horizontalRuler = RecordRuler(ruler, _horizontalRulerBounds, scale);
            }
            if (viewport.Left <= 0 && bottom > top)
            {
                _verticalRulerBounds = new AvRect(-_rulerThickness, -bottom, _rulerThickness, bottom - top);
                SheetRulerDrawing ruler = new(new Size(rulerSize, canvas.Height),
                    RulerOrientation.orVertical, RulerAlignment.raBottomOrRight, zoom, rulerOrigin.Y,
                    5, typeface, fontSize, rulerBackground, rulerForeground);
                Matrix position = Matrix.CreateTranslation(-_rulerThickness, -canvas.Height);
                verticalRuler = RecordRuler(ruler, _verticalRulerBounds, scale * position);
            }

            DrawingGroup RecordRuler(SheetRulerDrawing ruler, AvRect bounds, Matrix transform)
            {
                DrawingGroup drawing = new();
                using Avalonia.Media.DrawingContext context = drawing.Open();
                using Avalonia.Media.DrawingContext.PushedState clip = context.PushClip(bounds);
                using Avalonia.Media.DrawingContext.PushedState view = context.PushTransform(transform);
                ruler.Draw(context, viewport);
                return drawing;
            }
        }

        private void ResetRuler()
        {
            horizontalRuler = null;
            verticalRuler = null;
        }

        private void DrawSheetRulers(CanvasRenderTarget target, float strokeWidth, CamCanvas canvas, bool panning)
        {
            if (target.Transform.M11 <= 0f)
            {
                return;
            }

            UnitPoint origin = SheetOriginPointOffset;
            if (horizontalRuler != null)
            {
                target.DrawAvaloniaLayer(_horizontalRulerBounds, horizontalRuler.Draw, Avalonia.Media.EdgeMode.Antialias);
                DrawRulerBorder(_horizontalRulerBounds);
                AvRect bounds = new(_horizontalRulerBounds.Left, -_rulerThickness, _horizontalRulerBounds.Width, _rulerThickness);
                DrawRulerBand(target, strokeWidth, bounds, RulerOrientation.orHorizontal, origin.X, MousePoint.X);
            }
            if (verticalRuler != null)
            {
                target.DrawAvaloniaLayer(_verticalRulerBounds, verticalRuler.Draw, Avalonia.Media.EdgeMode.Antialias);
                DrawRulerBorder(_verticalRulerBounds);
                AvRect bounds = new(-_rulerThickness, 0.0, _rulerThickness, canvas.Height);
                DrawRulerBand(target, strokeWidth, bounds, RulerOrientation.orVertical, origin.Y, MousePoint.Y);
            }
            RectangleF viewport = CanvasD2D.ViewPort;
            if (panning || (viewport.Left < 0f && viewport.Top < 0f))
            {
                DrawRulerBorder(new AvRect(-_rulerThickness, 0f, _rulerThickness, _rulerThickness), fillBackground: true);
            }

            void DrawRulerBorder(AvRect rect, bool fillBackground = false)
            {
                DisplayColors colors = target.DisplayBrush.DisplayColor;
                Avalonia.Media.Pen pen = new(colors.GetBrush(colors.DrawingColor), strokeWidth);
                target.DrawAvaloniaLayer(rect.Inflate(strokeWidth), context =>
                {
                    context.DrawRectangle(pen, rect);
                    if (fillBackground)
                    {
                        context.FillRectangle(colors.GetBrush(colors.BackgroundColor), rect);
                    }
                }, Avalonia.Media.EdgeMode.Antialias);
            }
        }

        private static void DrawRulerBand(CanvasRenderTarget target, float strokeWidth, AvRect bounds, RulerOrientation orientation, double origin, double pointer)
        {
            AvRect band = RulerTracking.GetBand(bounds, orientation, origin, pointer);
            if (band.Width <= 0 || band.Height <= 0)
            {
                return;
            }

            AvRect rectangle = new(band.Left, -band.Bottom, band.Width, band.Height);
            Avalonia.Media.ISolidColorBrush brush = pointer < origin ? target.DisplayBrush.RulerNegativeBrush : target.DisplayBrush.RulerPositiveBrush;
            Avalonia.Media.Pen pen = new(new Avalonia.Media.Immutable.ImmutableSolidColorBrush(brush.Color), strokeWidth);
            target.DrawAvaloniaLayer(rectangle.Inflate(strokeWidth), context =>
            {
                context.DrawRectangle(pen, rectangle);
                context.FillRectangle(brush, rectangle);
            }, Avalonia.Media.EdgeMode.Antialias);
        }

        public override void ResetToNew()
        {
            ClearLayerGeometries();
            CanvasD2D.LayerBitmaps.DisposeAll();
        }

        internal void UpdateSheetViewport()
        {
            UpdateViewPort();
        }
    }
}
