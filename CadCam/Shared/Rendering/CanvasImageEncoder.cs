using SteelsFab.CadCam.CAM.Rendering;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using RectangleF = System.Drawing.RectangleF;
using System;
using System.Collections.Generic;
using AvaloniaBitmap = Avalonia.Media.Imaging.Bitmap;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace SteelsFab.CadCam.Shared.Rendering
{
    internal static class CanvasImageEncoder
    {
        internal static AvaloniaBitmap? CreateCamPanBitmap(CanvasRenderTarget target, RectangleF sheet,
            List<UsedPortionTool> usedPortions, Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> layers,
            IList<IDrawObject>? newObjects, ICanvasLayer? imageLayer, RectangleF viewport)
        {
            return RenderViewport(target, viewport, (context, colors, strokeWidth) =>
            {
                Rect bounds = new(sheet.X, sheet.Y, sheet.Width, sheet.Height);
                // Only the sheet edge is aliased, as on the still canvas. An outer option would override the layers' antialiasing.
                using (context.PushRenderOptions(new RenderOptions { EdgeMode = EdgeMode.Aliased }))
                {
                    Display.DrawCamSheet(context, Display.CreateCamSheetGeometry(bounds, usedPortions), colors, strokeWidth);
                }

                DrawLayers(context, colors, strokeWidth, layers, newObjects, imageLayer);
            });
        }

        internal static AvaloniaBitmap? CreatePanBitmap(CanvasRenderTarget target,
            Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase> layers, IList<IDrawObject>? newObjects,
            ICanvasLayer? imageLayer, RectangleF viewport)
        {
            return RenderViewport(target, viewport, (context, colors, strokeWidth) =>
                DrawLayers(context, colors, strokeWidth, layers, newObjects, imageLayer));
        }

        internal static AvaloniaBitmap? CreateShadowBitmap(CanvasRenderTarget target,
            TempCamLayerGeometry temporaryLayer, RectangleF viewport)
        {
            return RenderViewport(target, viewport, temporaryLayer.DrawShadowOnBitmap);
        }

        private static void DrawLayers(DrawingContext context, DisplayColors colors, float strokeWidth,
            Dictionary<CommonEnums.CanvasLayers, LayerGeometryBase>? layers, IList<IDrawObject>? newObjects, ICanvasLayer? imageLayer)
        {
            Pen pen = new(colors.GetBrush(colors.DrawingColor), strokeWidth);
            if (imageLayer != null)
            {
                foreach (IDrawObject item in imageLayer.Objects)
                {
                    CanvasObjectDrawing.Draw(context, item, pen);
                }
            }
            if (layers != null)
            {
                foreach (LayerGeometryBase layer in layers.Values)
                {
                    layer?.DrawOnBitmap(context, colors, strokeWidth);
                }
            }
            if (newObjects != null)
            {
                foreach (IDrawObject item in newObjects)
                {
                    CanvasObjectDrawing.Draw(context, item, pen);
                }
            }
        }

        private static RenderTargetBitmap? RenderViewport(CanvasRenderTarget target, RectangleF viewport,
            Action<DrawingContext, DisplayColors, float> draw)
        {
            float scale = target.Transform.M11;
            if (!CanvasViewport.IsValidScale(scale) || !float.IsFinite(viewport.Width) || !float.IsFinite(viewport.Height) ||
                viewport.Width < 1 || viewport.Height < 1)
            {
                return null;
            }

            RenderTargetBitmap? bitmap = null;
            try
            {
                PixelSize size = new(checked((int)viewport.Width), checked((int)viewport.Height));
                bitmap = new RenderTargetBitmap(size, new Vector(96, 96));
                Matrix view = target.ViewTransform * Matrix.CreateTranslation(-viewport.Left, -viewport.Top);
                using (DrawingContext context = bitmap.CreateDrawingContext())
                using (context.PushTransform(view))
                {
                    draw(context, target.DisplayBrush.DisplayColor, 1f / scale);
                }

                return bitmap;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                bitmap?.Dispose();
                ExceptionHelper.LogError($"Canvas preview viewport: {viewport}", exception);
                return null;
            }
        }
    }
}
