using RectangleF = System.Drawing.RectangleF;
using Matrix3x2 = System.Numerics.Matrix3x2;
using System;
using System.Collections.Generic;
using System.Linq;
using Av = Avalonia;
using AvMedia = Avalonia.Media;
using IBrush = Avalonia.Media.IBrush;
using RenderTargetBitmap = Avalonia.Media.Imaging.RenderTargetBitmap;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using Avalonia;

namespace SteelsCAM.CadCam
{
    public class TempCamLayerGeometry : CamLayerGeometryBase, ITempCamLayerGeometry
    {
        public TempCamLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer icanvasLayer_0)
            : base(target, canvas, icanvasLayer_0)
        {
        }

        public override void Draw()
        {
            CanvasRenderTarget renderTargetD2D = renderTarget;
            float strokeWidth = renderTarget.StrokeWidth;
            method_5(renderTargetD2D, strokeWidth);
        }

        internal override void DrawOnBitmap(AvMedia.DrawingContext context, DisplayColors colors, float strokeWidth)
        {
            using AvMedia.DrawingContext.PushedState options = context.PushRenderOptions(new AvMedia.RenderOptions { EdgeMode = AvMedia.EdgeMode.Antialias });
            DrawParts(context, colors, GetGeometrySnapshot().Where(shape => !shape.CamShape.IsShadowShape), strokeWidth);
        }

        public override void DeleteDrawObject(IDrawObject objectToDelete, bool createOrUpdateGeometry = true)
        {
            RemoveGeometry(objectToDelete);
            if (createOrUpdateGeometry && LayerGeometryUpdateRequired)
            {
                UpdateGeometry();
            }
        }

        public override void CreateOrUpdateGeometry()
        {
            UpdateGeometry();
        }

        public override void ForceUpdateGeometry()
        {
            StopGeometryEditing = false;
        }

        public override void Clear()
        {
            ClearGeometry();
            layerToDraw.ClearSelectedObjects();
            UpdateGeometry();
        }

        public override bool CanDraw()
        {
            return layerToDraw.Objects.Any();
        }

        public void DrawShadow()
        {
            CanvasRenderTarget renderTargetD2D = renderTarget;
            DisplayColors colors = renderTargetD2D.DisplayBrush.DisplayColor;
            float strokeWidth = renderTarget.StrokeWidth;
            if (layerToDraw.IsDirty && !StopGeometryEditing)
            {
                method_3(layerToDraw);
            }
            Matrix3x2 transform = renderTargetD2D.Transform;
            Matrix3x2 transform2 = transform;
            if (drawingCanvas is CommonCanvas canvas && canvas.CurrentCommand is ManualNestingCommand or MoveCommand)
            {
                MovingCamShapeData manualNestingMovingCamShapeData = canvas.MCommandHelper.ManualNestingMovingCamShapeData;
                UnitPoint movingStartPoint = manualNestingMovingCamShapeData.MovingStartPoint;
                System.Numerics.Vector2 point = renderTarget.ToScreenPoint(movingStartPoint.XWhole, movingStartPoint.YWhole);
                double num = ConversionHelper.DegressToRadians(0.0 - manualNestingMovingCamShapeData.RotationAngle);
                UnitPoint shadowRotationReferencePoint = manualNestingMovingCamShapeData.ShadowRotationReferencePoint;
                System.Numerics.Vector2 point2 = renderTarget.ToScreenPoint(shadowRotationReferencePoint.XWhole, shadowRotationReferencePoint.YWhole);
                Matrix3x2 matrix3x = Matrix3x2.CreateRotation((float)num, point2);
                UnitPoint unitPoint = movingStartPoint + manualNestingMovingCamShapeData.ShadowOffset;
                System.Numerics.Vector2 point3 = renderTarget.ToScreenPoint(unitPoint.XWhole, unitPoint.YWhole);
                Matrix3x2 matrix3x2 = Matrix3x2.CreateTranslation(point3 - point);
                transform2 = transform * matrix3x2 * matrix3x;
            }
            renderTargetD2D.Transform = transform2;
            try
            {
                CamGeometry.DrawLayer(renderTargetD2D, GetGeometrySnapshot().Where(shape => shape.CamShape.IsShadowShape),
                    strokeWidth, (context, shapes) =>
                    {
                        foreach (CamGeometry shape in shapes)
                        {
                            shape.DrawOutline(context, colors, strokeWidth, null);
                        }
                    });
            }
            finally
            {
                renderTargetD2D.Transform = transform;
            }
            layerToDraw.IsSelectionDirty = false;
            DrawGuideObjects();
        }

        internal void DrawShadowOnBitmap(AvMedia.DrawingContext context, DisplayColors colors, float strokeWidth)
        {
            if (layerToDraw.IsDirty && !StopGeometryEditing)
            {
                method_3(layerToDraw);
            }
            using AvMedia.DrawingContext.PushedState options = context.PushRenderOptions(new AvMedia.RenderOptions { EdgeMode = AvMedia.EdgeMode.Antialias });
            DrawParts(context, colors, GetGeometrySnapshot().Where(shape => shape.CamShape.IsShadowShape), strokeWidth);
        }

        private void method_3(ICanvasLayer icanvasLayer_0)
        {
            ClearGeometry();
            icanvasLayer_0.IsDirty = false;
            if (!icanvasLayer_0.Objects.IsNullOrEmpty())
            {
                method_4(icanvasLayer_0);
                StopGeometryEditing = true;
            }
        }

        private void method_4(ICanvasLayer icanvasLayer_0)
        {
            foreach (CAMShapeTool shape in icanvasLayer_0.Objects.Cast<CAMShapeTool>())
            {
                CacheGeometry(shape);
            }
        }

        private void method_5(CanvasRenderTarget renderTargetD2D_0, float float_0)
        {
            if (layerToDraw.IsDirty && !StopGeometryEditing)
            {
                method_3(layerToDraw);
            }
            method_6(renderTargetD2D_0, float_0);
            layerToDraw.IsSelectionDirty = false;
            DrawGuideObjects();
        }

        private void method_6(CanvasRenderTarget target, float strokeWidth)
        {
            IEnumerable<CamGeometry> shapes = GetGeometrySnapshot().Where(shape => !shape.CamShape.IsShadowShape);
            CamGeometry.DrawLayer(target, shapes, strokeWidth,
                (context, visible) => DrawParts(context, target.DisplayBrush.DisplayColor, visible, strokeWidth));
        }

        private void DrawParts(AvMedia.DrawingContext context, DisplayColors colors, IEnumerable<CamGeometry> shapes, float strokeWidth)
        {
            Dictionary<string, IBrush> palette = new();
            Configuration settings = drawingCanvas.ConfigurationSettings;
            bool screen = colors.UsesScreenColors;
            foreach (CamGeometry shape in shapes)
            {
                CAMShapeTool part = shape.CamShape;
                IBrush fill = part.IsShadowShape || !settings.IsFillPartsWithColor ? null : CamGeometry.PartBrush(palette,
                    part.IsSelected && !screen ? settings.SelectedObjectColor.ToString() : part.DrawingFillColor);
                shape.DrawShape(context, settings, colors, strokeWidth, screen, fill);
            }
        }

        internal RenderTargetBitmap CreatePreviewBitmap(CanvasRenderTarget target,
            DrawingGeometry.RectangleF drawingBounds, out RectangleF previewBounds, bool shadow = false)
        {
            RenderTargetBitmap bitmap = null;
            try
            {
                if (layerToDraw.IsDirty && !StopGeometryEditing)
                {
                    method_3(layerToDraw);
                }

                CamGeometry[] shapes = GetGeometrySnapshot().Where(shape => shape.CamShape.IsShadowShape == shadow).ToArray();
                previewBounds = RectangleF.Empty;
                foreach (CamGeometry shape in shapes)
                {
                    if (shape.GetGeometryBoundingBox() is not Av.Rect bounds)
                    {
                        continue;
                    }

                    RectangleF rectangle = new((float)bounds.X, (float)bounds.Y, (float)bounds.Width, (float)bounds.Height);
                    previewBounds = previewBounds == RectangleF.Empty ? rectangle : RectangleF.Union(previewBounds, rectangle);
                }
                if (previewBounds != RectangleF.Empty)
                {
                    drawingBounds.Location = new PointF(previewBounds.Left, -previewBounds.Bottom);
                }

                float scale = target.Transform.M11;
                int width = Convert.ToInt32(Math.Ceiling(drawingBounds.Width * scale));
                int height = Convert.ToInt32(Math.Ceiling(drawingBounds.Height * scale));
                if (width <= 0 || height <= 0)
                {
                    return null;
                }

                double previewScale = Math.Min(width / drawingBounds.Width, height / drawingBounds.Height);
                UnitPoint center = RectangleHelper.RectangleCenterPoint(drawingBounds);
                Matrix view = Av.Matrix.CreateScale(previewScale, previewScale)
                    * Av.Matrix.CreateTranslation(width / 2 - center.X * previewScale, height / 2 + center.Y * previewScale);
                bitmap = new RenderTargetBitmap(new Av.PixelSize(width, height), new Av.Vector(96, 96));
                using (AvMedia.DrawingContext context = bitmap.CreateDrawingContext())
                using (context.PushRenderOptions(new AvMedia.RenderOptions { EdgeMode = AvMedia.EdgeMode.Antialias }))
                using (context.PushTransform(view))
                {
                    DrawParts(context, target.DisplayBrush.DisplayColor, shapes, 2f / scale);
                }

                if (!shadow)
                {
                    layerToDraw.IsSelectionDirty = false;
                    DrawGuideObjects();
                }
                return bitmap;
            }
            catch (Exception exception)
            {
                ExceptionHelper.LogError($"CAM preview bounds: {drawingBounds}", exception);
                previewBounds = RectangleF.Empty;
                return null;
            }
        }
    }
}
