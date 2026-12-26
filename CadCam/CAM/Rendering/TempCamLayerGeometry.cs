using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using RectangleF = System.Drawing.RectangleF;
using Matrix3x2 = System.Numerics.Matrix3x2;
using System;
using System.Collections.Generic;
using System.Linq;
using AvMedia = Avalonia.Media;
using IBrush = Avalonia.Media.IBrush;
using RenderTargetBitmap = Avalonia.Media.Imaging.RenderTargetBitmap;
using Avalonia;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Rendering
{
    internal class TempCamLayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer otherCanvasLayer) : CamLayerGeometryBase(target, canvas, otherCanvasLayer), ITempCamLayerGeometry
    {
        public override void Draw()
        {
            CanvasRenderTarget renderTargetD2D = RenderTarget;
            float strokeWidth = RenderTarget.StrokeWidth;
            RenderLayer(renderTargetD2D, strokeWidth);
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
            CanvasRenderTarget renderTargetD2D = RenderTarget;
            DisplayColors colors = renderTargetD2D.DisplayBrush.DisplayColor;
            float strokeWidth = RenderTarget.StrokeWidth;
            if (layerToDraw.IsDirty && !StopGeometryEditing)
            {
                RebuildLayer(layerToDraw);
            }
            Matrix3x2 transform = renderTargetD2D.Transform;
            Matrix3x2 otherTransform = transform;
            if (DrawingCanvas is CommonCanvas canvas && canvas.CurrentCommand is ManualNestingCommand or MoveCommand)
            {
                MovingCamShapeData manualNestingMovingCamShapeData = canvas.MCommandHelper.ManualNestingMovingCamShapeData;
                UnitPoint movingStartPoint = manualNestingMovingCamShapeData.MovingStartPoint;
                System.Numerics.Vector2 point = RenderTarget.ToScreenPoint(movingStartPoint.XWhole, movingStartPoint.YWhole);
                double num = ConversionHelper.DegressToRadians(0.0 - manualNestingMovingCamShapeData.RotationAngle);
                UnitPoint shadowRotationReferencePoint = manualNestingMovingCamShapeData.ShadowRotationReferencePoint;
                System.Numerics.Vector2 rotationCenter = RenderTarget.ToScreenPoint(shadowRotationReferencePoint.XWhole, shadowRotationReferencePoint.YWhole);
                Matrix3x2 matrix3x = Matrix3x2.CreateRotation((float)num, rotationCenter);
                UnitPoint unitPoint = movingStartPoint + manualNestingMovingCamShapeData.ShadowOffset;
                System.Numerics.Vector2 screenPoint = RenderTarget.ToScreenPoint(unitPoint.XWhole, unitPoint.YWhole);
                Matrix3x2 matrix3x2 = Matrix3x2.CreateTranslation(screenPoint - point);
                otherTransform = transform * matrix3x2 * matrix3x;
            }
            renderTargetD2D.Transform = otherTransform;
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
                RebuildLayer(layerToDraw);
            }
            using AvMedia.DrawingContext.PushedState options = context.PushRenderOptions(new AvMedia.RenderOptions { EdgeMode = AvMedia.EdgeMode.Antialias });
            DrawParts(context, colors, GetGeometrySnapshot().Where(shape => shape.CamShape.IsShadowShape), strokeWidth);
        }

        private void RebuildLayer(ICanvasLayer canvasLayer)
        {
            ClearGeometry();
            canvasLayer.IsDirty = false;
            if (!canvasLayer.Objects.IsNullOrEmpty())
            {
                CacheLayerShapes(canvasLayer);
                StopGeometryEditing = true;
            }
        }

        private void CacheLayerShapes(ICanvasLayer canvasLayer)
        {
            foreach (CAMShapeTool shape in canvasLayer.Objects.Cast<CAMShapeTool>())
            {
                CacheGeometry(shape);
            }
        }

        private void RenderLayer(CanvasRenderTarget canvasRenderTarget, float strokeWidth)
        {
            if (layerToDraw.IsDirty && !StopGeometryEditing)
            {
                RebuildLayer(layerToDraw);
            }
            DrawShapes(canvasRenderTarget, strokeWidth);
            layerToDraw.IsSelectionDirty = false;
            DrawGuideObjects();
        }

        private void DrawShapes(CanvasRenderTarget target, float strokeWidth)
        {
            IEnumerable<CamGeometry> shapes = GetGeometrySnapshot().Where(shape => !shape.CamShape.IsShadowShape);
            CamGeometry.DrawLayer(target, shapes, strokeWidth,
                (context, visible) => DrawParts(context, target.DisplayBrush.DisplayColor, visible, strokeWidth));
        }

        private void DrawParts(AvMedia.DrawingContext context, DisplayColors colors, IEnumerable<CamGeometry> shapes, float strokeWidth)
        {
            Dictionary<string, IBrush> palette = [];
            Configuration settings = DrawingCanvas.ConfigurationSettings;
            bool screen = colors.UsesScreenColors;
            foreach (CamGeometry shape in shapes)
            {
                CAMShapeTool part = shape.CamShape;
                IBrush? fill = part.IsShadowShape || !settings.IsFillPartsWithColor ? null : CamGeometry.PartBrush(palette,
                    part.IsSelected && !screen ? settings.SelectedObjectColor.ToString() : part.DrawingFillColor);
                shape.DrawShape(context, settings, colors, strokeWidth, screen, fill);
            }
        }

        internal RenderTargetBitmap? CreatePreviewBitmap(CanvasRenderTarget target,
            Shared.Graphics.Geometry.RectangleF drawingBounds, out RectangleF previewBounds, bool shadow = false)
        {
            RenderTargetBitmap? bitmap = null;
            try
            {
                if (layerToDraw.IsDirty && !StopGeometryEditing)
                {
                    RebuildLayer(layerToDraw);
                }

                CamGeometry[] shapes = [.. GetGeometrySnapshot().Where(shape => shape.CamShape.IsShadowShape == shadow)];
                previewBounds = RectangleF.Empty;
                foreach (CamGeometry shape in shapes)
                {
                    if (shape.GetGeometryBoundingBox() is not Rect bounds)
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
                Matrix view = Matrix.CreateScale(previewScale, previewScale)
                    * Matrix.CreateTranslation((width / 2) - (center.X * previewScale), (height / 2) + (center.Y * previewScale));
                bitmap = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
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
                RenderTargetBitmap completed = bitmap;
                bitmap = null;
                return completed;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError($"CAM preview bounds: {drawingBounds}", exception);
                previewBounds = RectangleF.Empty;
                return null;
            }
            finally
            {
                bitmap?.Dispose();
            }
        }
    }
}
