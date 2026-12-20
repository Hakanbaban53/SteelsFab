using RectangleF = System.Drawing.RectangleF;
using Vector2 = System.Numerics.Vector2;
using Matrix3x2 = System.Numerics.Matrix3x2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.Appearance;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Controls.RulerControl;
using AvRect = Avalonia.Rect;
using Bitmap = Avalonia.Media.Imaging.Bitmap;
using DrawingGroup = Avalonia.Media.DrawingGroup;
using AvPoint = Avalonia.Point;
using Avalonia;

namespace SteelsCAM.CadCam.Rendering
{
    public partial class CamCanvasControl : DrawingCanvasControl
    {
        private bool bool_2;

        private float float_0 = 1f;

        private float float_1 = 50f;

        private RectangleF rectangleF_0;

        private AvRect rectangleF_1;

        private AvRect rectangleF_2;

        private RectangleF rectangleF_4;

        private RectangleF rectangleF_5;

        private DrawingGroup horizontalRuler;

        private DrawingGroup verticalRuler;

        private UnitPoint rulerOrigin;

        internal event Action<CommonEnums.eFlipType> SheetMirrorRequested;
        internal event Action<CommonEnums.eRotationDirection> SheetRotationRequested;

        internal void SetSheetControlsVisible(bool visible) => gridSheetControlPanel.IsVisible = visible;

        private void btnMirrorSheetH_Click(object sender, RoutedEventArgs e) => SheetMirrorRequested?.Invoke(CommonEnums.eFlipType.YFlip);
        private void btnMirrorSheetV_Click(object sender, RoutedEventArgs e) => SheetMirrorRequested?.Invoke(CommonEnums.eFlipType.XFlip);
        private void btnRotateSheetCW_Click(object sender, RoutedEventArgs e) => SheetRotationRequested?.Invoke(CommonEnums.eRotationDirection.CW);
        private void btnRotateSheetCCW_Click(object sender, RoutedEventArgs e) => SheetRotationRequested?.Invoke(CommonEnums.eRotationDirection.CCW);

        private Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> dictionary_0 = new();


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

        private void CamCanvasControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentCanvas != null)
            {
                rulerOrigin = default;
                CanvasD2D.IsReadyForRendering = false;
                if (CanvasD2D.CanvasRenderTarget.IsReady)
                {
                    CanvasD2D.SetDefaultTransform(default);
                    CanvasD2D.SetFitToWindow(new DrawingGeometry.RectangleF(0.0, 0.0, CurrentCanvas.Width, CurrentCanvas.Height));
                    CanvasD2D.ForceRenderTargetUpdate();
                }
                UpdateRuler();
                CanvasD2D.IsReadyForRendering = true;
            }
        }

        protected override void CanvasD2D_OnRender(CanvasRenderTarget renderTarget, DrawingCanvasSurface.Bitmaps bitmaps)
        {
            if (!Design.IsDesignMode && CreateResourcesIfNeeded(renderTarget))
            {
                method_3(renderTarget, bitmaps);
            }
        }

        protected override void CanvasD2D_OnMouseRightDown(object sender, EventArgs e)
        {
            CurrentCanvas.OnMouseRightButtonDown(UpdatePointerPosition());
        }

        protected override void CanvasD2D_OnMouseMiddleDown(object sender, EventArgs e)
        {
            if (CanvasD2D.IsPanning && CanvasD2D.PanImage == null)
            {
                UpdateRuler(bool_4: true);
                if (CurrentCanvas.GetAllLayerObjects().Count != 0)
                {
                    CanvasD2D.PanImage = GeneratePanningImage((CamCanvas)CurrentCanvas);
                }
            }
        }

        protected override void CanvasD2D_OnMouseMiddleDownDoubleClick(object sender, EventArgs e)
        {
            CanvasD2D.SetFitToWindow(new DrawingGeometry.RectangleF(0f - float_1, 0f - float_1, CurrentCanvas.Width + float_1, CurrentCanvas.Height + float_1));
            UpdateViewPort();
            DoInvalidate();
        }

        protected override void CanvasD2D_OnFrameBuffersReleased(CanvasRenderTarget renderTarget)
        {
            base.CanvasD2D_OnFrameBuffersReleased(renderTarget);
            ResetRuler();
        }

        protected override void CanvasD2D_OnRenderTargetChanged(CanvasRenderTarget renderTarget)
        {
            base.CanvasD2D_OnRenderTargetChanged(renderTarget);
            UpdateViewPort();
        }

        private void method_3(CanvasRenderTarget renderTargetD2D_0, DrawingCanvasSurface.Bitmaps bitmaps_0)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || CurrentCanvas == null || renderTargetD2D_0?.IsReady != true || bitmaps_0 == null)
            {
                return;
            }
            try
            {
                CanvasRenderTarget renderTarget = renderTargetD2D_0;
                CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
                float float_ = 1f / renderTarget.Transform.M11;
                Avalonia.Media.Color background = renderTargetD2D_0.DisplayBrush.DisplayColor.BackgroundColor;
                if (CanvasD2D.IsPanning && CanvasD2D.PanImage is Bitmap panImage)
                {
                    renderTarget.Clear(background);
                    Display.Instance.DrawImage(renderTargetD2D_0, panImage, CanvasD2D.PanRect, 1f);
                    if (CurrentCanvas.CanDrawNewDrawingObject())
                    {
                        CurrentCanvas.NewDrawingObject.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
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
                bool layersChanged = method_21();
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
                        bitmaps_0.TemporaryLayerBitmap = method_14();
                        TempLayerBitmapTranslation = renderTarget.Transform.Translation;
                        if (CurrentCanvas.CurrentCommand is MoveCommand or ManualNestingCommand)
                        {
                            bitmaps_0.TemporaryLayerBitmapShadow?.Dispose();
                            bitmaps_0.TemporaryLayerBitmapShadow = method_16();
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
                Bitmap bitmap = bitmaps_0.ActiveLayerBitmap;
                if (scaleChanged || layersChanged || _IsBitmapRefreshRequired || bitmap == null)
                {
                    Avalonia.Media.Imaging.RenderTargetBitmap snapshot = renderTarget.Capture(() =>
                    {
                        Display.Instance.DrawCamSheet(renderTarget, CamSheetRectangle(wPFCamCanvas), GetUsedPortions(wPFCamCanvas), float_);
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
                        if (!(currentCommand is MoveCommand) && !(currentCommand is ManualNestingCommand))
                        {
                            if (currentCommand is CopyAsArrayCommand)
                            {
                                Dictionary<Vector2, int> bitmapOffsets = CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData.BitmapOffsets;
                                if (bitmapOffsets != null && bitmapOffsets.Count > 0)
                                {
                                    foreach (Vector2 key in bitmapOffsets.Keys)
                                    {
                                        RectangleF rectangleF = rectangleF_0;
                                        rectangleF.Offset(key.X, key.Y);
                                        Display.Instance.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmap, rectangleF, float_0);
                                    }
                                }
                            }
                            else if (currentCommand is RotateCommand)
                            {
                                if (CurrentCanvas.DataModel.TemporaryLayer.IsDirty && !(CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry as TempCamLayerGeometry).StopGeometryEditing)
                                {
                                    CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.method_1();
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
                                Display.Instance.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmap, rectangleF_0, float_0);
                                renderTarget.Transform = transform2;
                                CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry.DrawGuideObjects();
                            }
                            else
                            {
                                Display.Instance.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmap, rectangleF_0, float_0);
                            }
                        }
                        else if (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry != null)
                        {
                            if (CurrentCanvas.DataModel.TemporaryLayer.IsDirty && !(CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry as TempCamLayerGeometry).StopGeometryEditing)
                            {
                                CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.method_1();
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
                                Display.Instance.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmap, rectangleF3, float_0);
                                renderTarget.Transform = transform4;
                                if (bitmaps_0.TemporaryLayerBitmapShadow == null)
                                {
                                    bitmaps_0.TemporaryLayerBitmapShadow = method_16();
                                }
                                if (bitmaps_0.TemporaryLayerBitmapShadow != null)
                                {
                                    Display.Instance.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmapShadow, rectangleF2, float_0);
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
                                Display.Instance.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmap, rectangleF_0, float_0);
                                renderTarget.Transform = transform6;
                                Display.Instance.DrawImage(renderTargetD2D_0, bitmaps_0.TemporaryLayerBitmapShadow, rectangleF_0, float_0);
                            }
                            renderTarget.Transform = transform2;
                            CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry.DrawGuideObjects();
                        }
                    }
                    else if (CurrentCanvas.DataModel.TemporaryLayer.Objects.Any() || CurrentCanvas.DataModel.TemporaryLayer.GuideObjects.Any())
                    {
                        renderTarget.Transform = transform2;
                        CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry.Draw();
                    }
                }
                DrawSelectedBevelEdges(wPFCamCanvas, float_);
                if (CurrentCanvas.CanDrawNewDrawingObject())
                {
                    CurrentCanvas.NewDrawingObject.DrawDx(CanvasD2D.CanvasRenderTarget, CurrentCanvas);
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
            catch (Exception exception_)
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

        private static RectangleF CamSheetRectangle(CamCanvas canvas) =>
            new(0, -(float)canvas.Height, (float)canvas.Width, (float)canvas.Height);

        private static List<UsedPortionTool> GetUsedPortions(CamCanvas canvas) =>
            canvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList();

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

        private UnitPoint method_9()
        {
            if (CurrentCanvas != null && CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData != null && CurrentCanvas.CurrentCommand is MoveCommand)
            {
                return CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.MovingStartPoint;
            }
            if (CurrentCanvas.CurrentCommand is ManualNestingCommand && ManualNesting.CurrentShape != null)
            {
                return new UnitPoint(ManualNesting.CurrentShape.CurrentLocation.Left - ManualNesting.CurrentShape.GeometryOffset.XWhole, ManualNesting.CurrentShape.CurrentLocation.Top - ManualNesting.CurrentShape.GeometryOffset.YWhole);
            }
            if (CurrentCanvas != null && CurrentCanvas.DataModel.SelectedCount > 0)
            {
                DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(CurrentCanvas.DataModel.SelectedObjects.ToList());
                return RectangleHelper.RectangleCenterPoint(boundingRectangle);
            }
            return MousePoint;
        }

        private IEnumerable<CAMShapeTool> GetTemporaryShapes(bool shadow) =>
            CurrentCanvas.DataModel.TemporaryLayer.Objects.OfType<CAMShapeTool>().Where(shape => shape.IsShadowShape == shadow);

        private bool FitsInTemporaryPreview(bool shadow)
        {
            DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(GetTemporaryShapes(shadow).Cast<IDrawObject>().ToList());
            bool_2 = boundingRectangle.Width < (double)rectangleF_0.Width && boundingRectangle.Height < (double)rectangleF_0.Height;
            return bool_2;
        }

        protected bool IsScalingChanged(Vector2 vector2_3, Vector2 vector2_4)
        {
            if (vector2_3.X == vector2_4.X)
            {
                return vector2_3.Y != vector2_4.Y;
            }
            return true;
        }

        private Bitmap GeneratePanningImage(CamCanvas canvas)
        {
            try
            {
                RectangleF viewport = CalculateViewportForPan(MousePoint, out RectangleF panRect, allowRotation: false);
                CanvasD2D.PanRect = panRect;
                List<IDrawObject> newObjects = (canvas.CurrentCommand as DrawCommand)?.NewAddedObjects;
                return CanvasImageEncoder.CreateCamPanBitmap(CanvasD2D.CanvasRenderTarget, CamSheetRectangle(canvas),
                    GetUsedPortions(canvas), dictionary_0, newObjects, canvas.DataModel.ImageLayer, viewport);
            }
            catch
            {
                return null;
            }
        }

        private Bitmap method_13()
        {
            DrawingGeometry.RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(GetTemporaryShapes(shadow: false).ToList());
            RectangleF rectangleF = new((float)boundingRectangleIncludingBevel.Left, (float)boundingRectangleIncludingBevel.Top, (float)boundingRectangleIncludingBevel.Width, (float)boundingRectangleIncludingBevel.Height);
            TempCamLayerGeometry tempCamLayerGeometry = CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry as TempCamLayerGeometry;
            return tempCamLayerGeometry.CreatePreviewBitmap(CanvasD2D.CanvasRenderTarget, boundingRectangleIncludingBevel, out rectangleF_4);
        }

        private Bitmap method_14()
        {
            RectangleF rectangleF = CalculateViewportForPan(method_9(), out rectangleF_0);
            if (FitsInTemporaryPreview(shadow: false))
            {
                return method_13();
            }
            Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> dictionary = new();
            dictionary.Add(CommonEnums.CanvasLayers.TemporaryLayer, CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry);
            return CanvasImageEncoder.CreatePanBitmap(CanvasD2D.CanvasRenderTarget, dictionary, null, null, rectangleF);
        }

        private Bitmap method_15()
        {
            DrawingGeometry.RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(GetTemporaryShapes(shadow: true).ToList());
            RectangleF rectangleF = new((float)boundingRectangleIncludingBevel.Left, (float)boundingRectangleIncludingBevel.Top, (float)boundingRectangleIncludingBevel.Width, (float)boundingRectangleIncludingBevel.Height);
            TempCamLayerGeometry tempCamLayerGeometry = CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry as TempCamLayerGeometry;
            return tempCamLayerGeometry.CreatePreviewBitmap(CanvasD2D.CanvasRenderTarget, boundingRectangleIncludingBevel, out rectangleF_5, shadow: true);
        }

        private Bitmap method_16()
        {
            RectangleF rectangleF = CalculateViewportForPan(method_9(), out rectangleF_0);
            if (FitsInTemporaryPreview(shadow: true))
            {
                return method_15();
            }
            TempCamLayerGeometry tempCamLayerGeometry_ = CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry as TempCamLayerGeometry;
            return CanvasImageEncoder.CreateShadowBitmap(CanvasD2D.CanvasRenderTarget, tempCamLayerGeometry_, rectangleF);
        }

        private void method_18(ICanvasLayer icanvasLayer_0)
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

        private void DrawLayers()
        {
            if (CurrentCanvas.DataModel == null)
            {
                return;
            }
            if (CurrentCanvas.DataModel.BackgroundLayer != null)
            {
                method_18(CurrentCanvas.DataModel.BackgroundLayer);
            }
            foreach (ICanvasLayer layer in CurrentCanvas.DataModel.CanvasLayers)
            {
                method_18(layer);
            }
            if (CurrentCanvas.DataModel.DimensionLayer != null)
            {
                method_18(CurrentCanvas.DataModel.DimensionLayer);
            }
            foreach (KeyValuePair<CommonEnums.CanvasLayers, LayerGeometryBase> item in dictionary_0)
            {
                if (item.Value != null)
                {
                    item.Value.Draw();
                }
            }
        }

        private void method_20()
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

        private bool method_21()
        {
            if (CurrentCanvas.DataModel == null)
            {
                return false;
            }
            if (method_22(CurrentCanvas.DataModel.ImageLayer))
            {
                return true;
            }
            if (method_22(CurrentCanvas.DataModel.DimensionLayer))
            {
                return true;
            }
            if (method_22(CurrentCanvas.DataModel.BackgroundLayer))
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

        private bool method_22(ICanvasLayer icanvasLayer_0)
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

        internal void SetRulerOrigin(UnitPoint origin)
        {
            rulerOrigin = origin;
            UpdateRuler();
        }

        public void UpdateRuler(bool bool_4 = false)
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

            DrawingGeometry.RectangleF viewport = canvas.ViewPort;
            if (bool_4)
            {
                viewport = new DrawingGeometry.RectangleF(viewport.Left - viewport.Width, viewport.Top - viewport.Height,
                    viewport.Width * 3, viewport.Height * 3);
            }

            double left = Math.Max(viewport.Left, 0);
            double right = Math.Min(viewport.Right, canvas.Width);
            double top = Math.Max(viewport.Top, 0);
            double bottom = Math.Min(viewport.Bottom, canvas.Height);
            Matrix scale = Avalonia.Matrix.CreateScale(1.0 / zoom, 1.0 / zoom);
            if (viewport.Top <= 0 && right > left)
            {
                rectangleF_1 = new AvRect(left, 0, right - left, float_1);
                SheetRulerDrawing ruler = new(new Avalonia.Size(canvas.Width, rulerSize),
                    enumOrientation.orHorizontal, enumRulerAlignment.raTopOrLeft, zoom, rulerOrigin.X,
                    5, typeface, fontSize, rulerBackground, rulerForeground);
                horizontalRuler = RecordRuler(ruler, rectangleF_1, scale);
            }
            if (viewport.Left <= 0 && bottom > top)
            {
                rectangleF_2 = new AvRect(-float_1, -bottom, float_1, bottom - top);
                SheetRulerDrawing ruler = new(new Avalonia.Size(rulerSize, canvas.Height),
                    enumOrientation.orVertical, enumRulerAlignment.raBottomOrRight, zoom, rulerOrigin.Y,
                    5, typeface, fontSize, rulerBackground, rulerForeground);
                Matrix position = Avalonia.Matrix.CreateTranslation(-float_1, -canvas.Height);
                verticalRuler = RecordRuler(ruler, rectangleF_2, scale * position);
            }

            DrawingGroup RecordRuler(SheetRulerDrawing ruler, AvRect bounds, Avalonia.Matrix transform)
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
                DrawRulerBand(target, strokeWidth, bounds, enumOrientation.orHorizontal, origin.X, MousePoint.X);
            }
            if (verticalRuler != null)
            {
                target.DrawAvaloniaLayer(rectangleF_2, verticalRuler.Draw, Avalonia.Media.EdgeMode.Antialias);
                DrawRulerBorder(rectangleF_2);
                AvRect bounds = new(-float_1, 0.0, float_1, canvas.Height);
                DrawRulerBand(target, strokeWidth, bounds, enumOrientation.orVertical, origin.Y, MousePoint.Y);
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

        private static void DrawRulerBand(CanvasRenderTarget target, float strokeWidth, AvRect bounds, enumOrientation orientation, double origin, double pointer)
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
            method_20();
            CanvasD2D.bitmaps.method_0();
        }

        internal void UpdateSheetViewport() => UpdateViewPort();

    }
}
