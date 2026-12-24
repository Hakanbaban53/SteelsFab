using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Rendering;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Controls.RulerControl;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsCAM.Data;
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
using SteelsCAM.Appearance;
using AvRect = Avalonia.Rect;
using Bitmap = Avalonia.Media.Imaging.Bitmap;
using DrawingGroup = Avalonia.Media.DrawingGroup;
using AvPoint = Avalonia.Point;
using Avalonia;
using SteelsCAM.CadCam.CAD.Commands;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Canvases
{
    internal partial class CamCanvasControl : DrawingCanvasControl
    {
        private bool bool_2;

        private readonly float float_0 = 1f;

        private float float_1 = 50f;

        private RectangleF rectangleF_0;

        private AvRect rectangleF_1;

        private AvRect rectangleF_2;

        private RectangleF rectangleF_4;

        private RectangleF rectangleF_5;

        private DrawingGroup? horizontalRuler;

        private DrawingGroup? verticalRuler;

        private UnitPoint rulerOrigin;

        internal event Action<CommonEnums.eFlipType>? SheetMirrorRequested;
        internal event Action<CommonEnums.eRotationDirection>? SheetRotationRequested;

        internal void SetSheetControlsVisible(bool visible)
        {
            gridSheetControlPanel.IsVisible = visible;
        }

        private void OnMirrorSheetHClick(object sender, RoutedEventArgs e)
        {
            SheetMirrorRequested?.Invoke(CommonEnums.eFlipType.YFlip);
        }

        private void OnMirrorSheetVClick(object sender, RoutedEventArgs e)
        {
            SheetMirrorRequested?.Invoke(CommonEnums.eFlipType.XFlip);
        }

        private void OnRotateSheetCWClick(object sender, RoutedEventArgs e)
        {
            SheetRotationRequested?.Invoke(CommonEnums.eRotationDirection.CW);
        }

        private void OnRotateSheetCCWClick(object sender, RoutedEventArgs e)
        {
            SheetRotationRequested?.Invoke(CommonEnums.eRotationDirection.CCW);
        }

        private readonly Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> dictionary_0 = [];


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
                    CanvasD2D.SetFitToWindow(new SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF(0.0, 0.0, CurrentCanvas.Width, CurrentCanvas.Height));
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
                Method3(renderTarget, bitmaps);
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
                UpdateRuler(bool4: true);
                if (CurrentCanvas.GetAllLayerObjects().Count != 0)
                {
                    CanvasD2D.PanImage = GeneratePanningImage((CamCanvas)CurrentCanvas);
                }
            }
        }

        protected override void CanvasD2DOnMouseMiddleDownDoubleClick(object? sender, EventArgs e)
        {
            CanvasD2D.SetFitToWindow(new SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF(0f - float_1, 0f - float_1, CurrentCanvas.Width + float_1, CurrentCanvas.Height + float_1));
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

        private void Method3(CanvasRenderTarget renderTargetD2D_0, DrawingCanvasSurface.Bitmaps bitmaps_0)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || CurrentCanvas == null || renderTargetD2D_0?.IsReady != true || bitmaps_0 == null)
            {
                return;
            }
            try
            {
                CanvasRenderTarget renderTarget = renderTargetD2D_0;
                CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
                float float_ = 1f / renderTarget.Transform.M11;
                Avalonia.Media.Color background = renderTargetD2D_0.DisplayBrush.DisplayColor.BackgroundColor;
                if (CanvasD2D.IsPanning && CanvasD2D.PanImage is Bitmap panImage)
                {
                    renderTarget.Clear(background);
                    Display.DrawImage(renderTargetD2D_0, panImage, CanvasD2D.PanRect, 1f);
                    if (CurrentCanvas.CanDrawNewDrawingObject())
                    {
                        (CurrentCanvas.NewDrawingObject ?? throw new UnreachableException("NewDrawingObject has no value.")).DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                    }
                    Display.DrawSnapPoint(CanvasD2D.CanvasRenderTarget, new OriginSnapPoint(SheetOriginPointOffset));
                    DrawRulers(renderTargetD2D_0, float_, wPFCamCanvas);
                    return;
                }
                if (CanvasD2D.IsPanning)
                {
                    UpdateViewPort();
                    _IsBitmapRefreshRequired = true;
                }
                Vector2 scale = new(renderTarget.Transform.M11, renderTarget.Transform.M22);
                bool scaleChanged = IsScalingChanged(scale, BitmapScaling);
                bool layersChanged = Method21();
                ICanvasLayer temporaryLayer = CurrentCanvas.DataModel.TemporaryLayer;
                if (scaleChanged || _IsBitmapRefreshRequired)
                {
                    temporaryLayer.LayerGeometry ??= LayerFactory.CreateLayerGeometry(CanvasD2D.CanvasRenderTarget, CurrentCanvas, temporaryLayer);
                }
                if (temporaryLayer.LayerGeometry is TempCamLayerGeometry geometry && geometry.CanDraw())
                {
                    if (scaleChanged || _IsBitmapRefreshRequired || bitmaps_0.TemporaryLayerBitmap == null || !geometry.StopGeometryEditing)
                    {
                        bitmaps_0.TemporaryLayerBitmap?.Dispose();
                        bitmaps_0.TemporaryLayerBitmap = Method14();
                        TempLayerBitmapTranslation = renderTarget.Transform.Translation;
                        if (CurrentCanvas.CurrentCommand is MoveCommand or ManualNestingCommand)
                        {
                            bitmaps_0.TemporaryLayerBitmapShadow?.Dispose();
                            bitmaps_0.TemporaryLayerBitmapShadow = Method16();
                        }
                    }
                }
                else
                {
                    bitmaps_0.TemporaryLayerBitmap?.Dispose();
                    bitmaps_0.TemporaryLayerBitmapShadow?.Dispose();
                    bitmaps_0.TemporaryLayerBitmap = null;
                    bitmaps_0.TemporaryLayerBitmapShadow = null;
                }
                Bitmap? bitmap = bitmaps_0.ActiveLayerBitmap;
                if (scaleChanged || layersChanged || _IsBitmapRefreshRequired || bitmap == null)
                {
                    Avalonia.Media.Imaging.RenderTargetBitmap snapshot = renderTarget.Capture(() =>
                    {
                        Display.DrawCamSheet(renderTarget, CamSheetRectangle(wPFCamCanvas), GetUsedPortions(wPFCamCanvas), float_);
                        if (CurrentCanvas.DataModel.ImageLayer != null)
                        {
                            DrawImageLayer(CurrentCanvas.DataModel.ImageLayer);
                        }
                        DrawLayers();
                    });
                    bitmap?.Dispose();
                    bitmap = bitmaps_0.ActiveLayerBitmap = snapshot;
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
                    if (bool_2)
                    {
                        rectangleF_0 = rectangleF_4;
                    }
                    if (bitmaps_0.TemporaryLayerBitmap != null)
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
                                        RectangleF rectangleF = rectangleF_0;
                                        rectangleF.Offset(key.X, key.Y);
                                        Display.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmap, rectangleF, float_0);
                                    }
                                }
                            }
                            else if (currentCommand is RotateCommand)
                            {
                                if (CurrentCanvas.DataModel.TemporaryLayer.IsDirty && !((TempCamLayerGeometry)(CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value."))).StopGeometryEditing)
                                {
                                    CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Method_1();
                                }
                                MovingCamShapeData manualNestingMovingCamShapeData = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData;
                                UnitPoint movingStartPoint = manualNestingMovingCamShapeData.MovingStartPoint;
                                AvPoint point = PointToScreen(new AvPoint(movingStartPoint.XWhole, movingStartPoint.YWhole));
                                double num = ConversionHelper.DegressToRadians(0.0 - manualNestingMovingCamShapeData.RotationAngle);
                                UnitPoint rotationReferencePoint = manualNestingMovingCamShapeData.RotationReferencePoint;
                                AvPoint point2 = PointToScreen(new AvPoint(rotationReferencePoint.XWhole, rotationReferencePoint.YWhole));
                                Matrix3x2 matrix3x = Matrix3x2.CreateRotation((float)num, new Vector2((float)point2.X, (float)point2.Y));
                                UnitPoint unitPoint = movingStartPoint + manualNestingMovingCamShapeData.Offset;
                                AvPoint point3 = PointToScreen(new AvPoint(unitPoint.XWhole, unitPoint.YWhole));
                                AvPoint vector = point3 - point;
                                Matrix3x2 matrix3x2 = Matrix3x2.CreateTranslation((float)vector.X, (float)vector.Y);
                                Matrix3x2 transform3 = transform2 * matrix3x2 * matrix3x;
                                renderTarget.Transform = transform3;
                                Display.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmap, rectangleF_0, float_0);
                                renderTarget.Transform = transform2;
                                (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value.")).DrawGuideObjects();
                            }
                            else
                            {
                                Display.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmap, rectangleF_0, float_0);
                            }
                        }
                        else if (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry != null)
                        {
                            if (CurrentCanvas.DataModel.TemporaryLayer.IsDirty && !((TempCamLayerGeometry)CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry).StopGeometryEditing)
                            {
                                CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Method_1();
                            }
                            MovingCamShapeData manualNestingMovingCamShapeData2 = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData;
                            UnitPoint movingStartPoint2 = manualNestingMovingCamShapeData2.MovingStartPoint;
                            AvPoint point4 = PointToScreen(new AvPoint(movingStartPoint2.XWhole, movingStartPoint2.YWhole));
                            double num2 = ConversionHelper.DegressToRadians(0.0 - manualNestingMovingCamShapeData2.RotationAngle);
                            if (bool_2)
                            {
                                UnitPoint shadowRotationReferencePoint = manualNestingMovingCamShapeData2.ShadowRotationReferencePoint;
                                AvPoint point5 = PointToScreen(new AvPoint(shadowRotationReferencePoint.XWhole, shadowRotationReferencePoint.YWhole));
                                Matrix3x2 matrix3x3 = Matrix3x2.CreateRotation((float)num2, new Vector2((float)point5.X, (float)point5.Y));
                                UnitPoint unitPoint2 = movingStartPoint2 + manualNestingMovingCamShapeData2.ShadowOffset;
                                Vector2 vector2;
                                if (rectangleF_5 != RectangleF.Empty)
                                {
                                    UnitPoint unitPoint3 = new((double)rectangleF_5.Left - movingStartPoint2.XWhole, (double)(0f - rectangleF_5.Bottom) - movingStartPoint2.YWhole);
                                    vector2 = new Vector2((float)(unitPoint2.XWhole + unitPoint3.XWhole), 0f - (float)(unitPoint2.YWhole + (double)rectangleF_5.Height + unitPoint3.YWhole));
                                }
                                else
                                {
                                    vector2 = new Vector2((float)unitPoint2.XWhole, 0f - (float)(unitPoint2.YWhole + (double)rectangleF_5.Height));
                                }
                                RectangleF rectangleF2 = new(vector2.X, vector2.Y, rectangleF_5.Width, rectangleF_5.Height);
                                Matrix3x2 transform4 = transform2 * matrix3x3;
                                UnitPoint rotationReferencePoint2 = manualNestingMovingCamShapeData2.RotationReferencePoint;
                                AvPoint point6 = PointToScreen(new AvPoint(rotationReferencePoint2.XWhole, rotationReferencePoint2.YWhole));
                                Matrix3x2 matrix3x4 = Matrix3x2.CreateRotation((float)num2, new Vector2((float)point6.X, (float)point6.Y));
                                UnitPoint unitPoint4 = movingStartPoint2 + manualNestingMovingCamShapeData2.Offset;
                                Vector2 vector3;
                                if (rectangleF_4 != RectangleF.Empty)
                                {
                                    UnitPoint unitPoint5 = new((double)rectangleF_4.Left - movingStartPoint2.XWhole, (double)(0f - rectangleF_4.Bottom) - movingStartPoint2.YWhole);
                                    vector3 = new Vector2((float)(unitPoint4.XWhole + unitPoint5.XWhole), 0f - (float)(unitPoint4.YWhole + (double)rectangleF_4.Height + unitPoint5.YWhole));
                                }
                                else
                                {
                                    vector3 = new Vector2((float)unitPoint4.XWhole, 0f - (float)(unitPoint4.YWhole + (double)rectangleF_4.Height));
                                }
                                RectangleF rectangleF3 = new(vector3.X, vector3.Y, rectangleF_4.Width, rectangleF_4.Height);
                                Matrix3x2 transform5 = transform2 * matrix3x4;
                                renderTarget.Transform = transform5;
                                Display.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmap, rectangleF3, float_0);
                                renderTarget.Transform = transform4;
                                bitmaps_0.TemporaryLayerBitmapShadow ??= Method16();
                                if (bitmaps_0.TemporaryLayerBitmapShadow != null)
                                {
                                    Display.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmapShadow, rectangleF2, float_0);
                                }
                            }
                            else
                            {
                                UnitPoint shadowRotationReferencePoint2 = manualNestingMovingCamShapeData2.ShadowRotationReferencePoint;
                                AvPoint point7 = PointToScreen(new AvPoint(shadowRotationReferencePoint2.XWhole, shadowRotationReferencePoint2.YWhole));
                                Matrix3x2 matrix3x5 = Matrix3x2.CreateRotation((float)num2, new Vector2((float)point7.X, (float)point7.Y));
                                UnitPoint unitPoint6 = movingStartPoint2 + manualNestingMovingCamShapeData2.ShadowOffset;
                                AvPoint point8 = PointToScreen(new AvPoint(unitPoint6.XWhole, unitPoint6.YWhole));
                                AvPoint vector4 = point8 - point4;
                                Matrix3x2 matrix3x6 = Matrix3x2.CreateTranslation((float)vector4.X, (float)vector4.Y);
                                Matrix3x2 transform6 = transform2 * matrix3x6 * matrix3x5;
                                UnitPoint rotationReferencePoint3 = manualNestingMovingCamShapeData2.RotationReferencePoint;
                                AvPoint point9 = PointToScreen(new AvPoint(rotationReferencePoint3.XWhole, rotationReferencePoint3.YWhole));
                                Matrix3x2 matrix3x7 = Matrix3x2.CreateRotation((float)num2, new Vector2((float)point9.X, (float)point9.Y));
                                UnitPoint unitPoint7 = movingStartPoint2 + manualNestingMovingCamShapeData2.Offset;
                                AvPoint point10 = PointToScreen(new AvPoint(unitPoint7.XWhole, unitPoint7.YWhole));
                                AvPoint vector5 = point10 - point4;
                                Matrix3x2 matrix3x8 = Matrix3x2.CreateTranslation((float)vector5.X, (float)vector5.Y);
                                Matrix3x2 transform7 = transform2 * matrix3x8 * matrix3x7;
                                renderTarget.Transform = transform7;
                                Display.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmap, rectangleF_0, float_0);
                                renderTarget.Transform = transform6;
                                Display.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmapShadow, rectangleF_0, float_0);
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
                DrawSelectedBevelEdges(wPFCamCanvas, float_);
                if (CurrentCanvas.CanDrawNewDrawingObject())
                {
                    (CurrentCanvas.NewDrawingObject ?? throw new UnreachableException("NewDrawingObject has no value.")).DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
                }
                if (CurrentCanvas.SnapPoint != null)
                {
                    Display.DrawSnapPoint(CanvasD2D.CanvasRenderTarget, CurrentCanvas.SnapPoint);
                }
                if (wPFCamCanvas.SuggestedSnapPoint != null)
                {
                    Display.DrawSnapPoint(CanvasD2D.CanvasRenderTarget, wPFCamCanvas.SuggestedSnapPoint);
                }
                if (wPFCamCanvas.RemnantShape is { } remnant)
                {
                    DrawingGroup drawing = new();
                    using (Avalonia.Media.DrawingContext context = drawing.Open())
                    {
                        remnant.DrawOverview(context, renderTargetD2D_0.DisplayBrush.DisplayColor, float_, renderTarget.Transform.M11);
                    }

                    renderTargetD2D_0.DrawAvaloniaLayer(drawing, float_);
                }
                DrawSelectionRectangle(renderTargetD2D_0, float_);
                Display.DrawSnapPoint(CanvasD2D.CanvasRenderTarget, new OriginSnapPoint(SheetOriginPointOffset));
                DrawRulers(renderTargetD2D_0, float_, wPFCamCanvas);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                DrawFallbackFrame(renderTargetD2D_0, exception_);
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

        public override void UpdateFromConfigurationSettings(Configuration configuration0)
        {
            base.UpdateFromConfigurationSettings(configuration0);
            UpdateRuler(CanvasD2D.IsPanning);
        }

        private UnitPoint Method9()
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
                SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(CurrentCanvas.DataModel.SelectedObjects.ToList());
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
            SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(GetTemporaryShapes(shadow).Cast<IDrawObject>().ToList());
            bool_2 = boundingRectangle.Width < (double)rectangleF_0.Width && boundingRectangle.Height < (double)rectangleF_0.Height;
            return bool_2;
        }

        protected static bool IsScalingChanged(Vector2 vector23, Vector2 vector24)
        {
            return vector23.X != vector24.X || vector23.Y != vector24.Y;
        }

        private Bitmap? GeneratePanningImage(CamCanvas canvas)
        {
            try
            {
                RectangleF viewport = CalculateViewportForPan(MousePoint, out RectangleF panRect, allowRotation: false);
                CanvasD2D.PanRect = panRect;
                List<IDrawObject>? newObjects = (canvas.CurrentCommand as DrawCommand)?.NewAddedObjects;
                return CanvasImageEncoder.CreateCamPanBitmap(CanvasD2D.CanvasRenderTarget, CamSheetRectangle(canvas),
                    GetUsedPortions(canvas), dictionary_0, newObjects, canvas.DataModel.ImageLayer, viewport);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return null;
            }
        }

        private RenderTargetBitmap? Method13()
        {
            SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel([.. GetTemporaryShapes(shadow: false)]);
            _ = new RectangleF((float)boundingRectangleIncludingBevel.Left, (float)boundingRectangleIncludingBevel.Top, (float)boundingRectangleIncludingBevel.Width, (float)boundingRectangleIncludingBevel.Height);
            TempCamLayerGeometry? tempCamLayerGeometry = CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry as TempCamLayerGeometry;
            return tempCamLayerGeometry?.CreatePreviewBitmap(CanvasD2D.CanvasRenderTarget, boundingRectangleIncludingBevel, out rectangleF_4);
        }

        private Bitmap? Method14()
        {
            RectangleF rectangleF = CalculateViewportForPan(Method9(), out rectangleF_0);
            if (FitsInTemporaryPreview(shadow: false))
            {
                return Method13();
            }
            Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> dictionary = new()
            {
                { CommonEnums.CanvasLayers.TemporaryLayer, CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value.") }
            };
            return CanvasImageEncoder.CreatePanBitmap(CanvasD2D.CanvasRenderTarget, dictionary, null, null, rectangleF);
        }

        private RenderTargetBitmap? Method15(TempCamLayerGeometry geometry)
        {
            SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel([.. GetTemporaryShapes(shadow: true)]);
            _ = new RectangleF((float)boundingRectangleIncludingBevel.Left, (float)boundingRectangleIncludingBevel.Top, (float)boundingRectangleIncludingBevel.Width, (float)boundingRectangleIncludingBevel.Height);
            return geometry.CreatePreviewBitmap(CanvasD2D.CanvasRenderTarget, boundingRectangleIncludingBevel, out rectangleF_5, shadow: true);
        }

        private Bitmap? Method16()
        {
            RectangleF rectangleF = CalculateViewportForPan(Method9(), out rectangleF_0);
            bool fitsInPreview = FitsInTemporaryPreview(shadow: true);
            return CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry switch
            {
                TempCamLayerGeometry geometry when fitsInPreview => Method15(geometry),
                TempCamLayerGeometry geometry => CanvasImageEncoder.CreateShadowBitmap(CanvasD2D.CanvasRenderTarget, geometry, rectangleF),
                _ => null
            };
        }

        private void Method18(ICanvasLayer icanvasLayer_0)
        {
            icanvasLayer_0.LayerGeometry ??= LayerFactory.CreateLayerGeometry(CanvasD2D.CanvasRenderTarget, CurrentCanvas, icanvasLayer_0);
            if (!dictionary_0.TryGetValue(icanvasLayer_0.Type, out LayerGeometryBase? value))
            {
                dictionary_0.Add(icanvasLayer_0.Type, icanvasLayer_0.LayerGeometry);
            }
            else if (value == null)
            {
                dictionary_0[icanvasLayer_0.Type] = icanvasLayer_0.LayerGeometry;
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
                Method18(CurrentCanvas.DataModel.BackgroundLayer);
            }
            foreach (ICanvasLayer layer in CurrentCanvas.DataModel.CanvasLayers)
            {
                Method18(layer);
            }
            if (CurrentCanvas.DataModel.DimensionLayer != null)
            {
                Method18(CurrentCanvas.DataModel.DimensionLayer);
            }
            foreach (KeyValuePair<CommonEnums.CanvasLayers, LayerGeometryBase> item in dictionary_0)
            {
                item.Value?.Draw();
            }
        }

        private void Method20()
        {
            foreach (KeyValuePair<CommonEnums.CanvasLayers, LayerGeometryBase> item in dictionary_0)
            {
                item.Value?.Clear();
            }
            dictionary_0.Clear();
        }

        private bool Method21()
        {
            if (CurrentCanvas.DataModel == null)
            {
                return false;
            }
            if (Method22(CurrentCanvas.DataModel.ImageLayer))
            {
                return true;
            }
            if (Method22(CurrentCanvas.DataModel.DimensionLayer))
            {
                return true;
            }
            if (Method22(CurrentCanvas.DataModel.BackgroundLayer))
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

        private static bool Method22(ICanvasLayer icanvasLayer_0)
        {
            return icanvasLayer_0 != null && (icanvasLayer_0.IsDirty || icanvasLayer_0.IsSelectionDirty);
        }

        internal void SetRulerOrigin(UnitPoint origin)
        {
            rulerOrigin = origin;
            UpdateRuler();
        }

        public void UpdateRuler(bool bool4 = false)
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
            float_1 = rulerSize / zoom;

            SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF viewport = canvas.ViewPort;
            if (bool4)
            {
                viewport = new SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF(viewport.Left - viewport.Width, viewport.Top - viewport.Height,
                    viewport.Width * 3, viewport.Height * 3);
            }

            double left = Math.Max(viewport.Left, 0);
            double right = Math.Min(viewport.Right, canvas.Width);
            double top = Math.Max(viewport.Top, 0);
            double bottom = Math.Min(viewport.Bottom, canvas.Height);
            Matrix scale = Matrix.CreateScale(1.0 / zoom, 1.0 / zoom);
            if (viewport.Top <= 0 && right > left)
            {
                rectangleF_1 = new AvRect(left, 0, right - left, float_1);
                SheetRulerDrawing ruler = new(new Size(canvas.Width, rulerSize),
                    RulerOrientation.orHorizontal, RulerAlignment.raTopOrLeft, zoom, rulerOrigin.X,
                    5, typeface, fontSize, rulerBackground, rulerForeground);
                horizontalRuler = RecordRuler(ruler, rectangleF_1, scale);
            }
            if (viewport.Left <= 0 && bottom > top)
            {
                rectangleF_2 = new AvRect(-float_1, -bottom, float_1, bottom - top);
                SheetRulerDrawing ruler = new(new Size(rulerSize, canvas.Height),
                    RulerOrientation.orVertical, RulerAlignment.raBottomOrRight, zoom, rulerOrigin.Y,
                    5, typeface, fontSize, rulerBackground, rulerForeground);
                Matrix position = Matrix.CreateTranslation(-float_1, -canvas.Height);
                verticalRuler = RecordRuler(ruler, rectangleF_2, scale * position);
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
                target.DrawAvaloniaLayer(rectangleF_1, horizontalRuler.Draw, Avalonia.Media.EdgeMode.Antialias);
                DrawRulerBorder(rectangleF_1);
                AvRect bounds = new(rectangleF_1.Left, -float_1, rectangleF_1.Width, float_1);
                DrawRulerBand(target, strokeWidth, bounds, RulerOrientation.orHorizontal, origin.X, MousePoint.X);
            }
            if (verticalRuler != null)
            {
                target.DrawAvaloniaLayer(rectangleF_2, verticalRuler.Draw, Avalonia.Media.EdgeMode.Antialias);
                DrawRulerBorder(rectangleF_2);
                AvRect bounds = new(-float_1, 0.0, float_1, canvas.Height);
                DrawRulerBand(target, strokeWidth, bounds, RulerOrientation.orVertical, origin.Y, MousePoint.Y);
            }
            RectangleF viewport = CanvasD2D.ViewPort;
            if (panning || (viewport.Left < 0f && viewport.Top < 0f))
            {
                DrawRulerBorder(new AvRect(-float_1, 0f, float_1, float_1), fillBackground: true);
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
            Method20();
            CanvasD2D.LayerBitmaps.Method_0();
        }

        internal void UpdateSheetViewport()
        {
            UpdateViewPort();
        }
    }
}
