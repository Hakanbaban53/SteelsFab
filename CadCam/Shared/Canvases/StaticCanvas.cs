using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Threading;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SkiaSharp;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.Canvases
{
    internal static class StaticCanvas
    {
        public static List<IDrawObject> OpenFile(string data)
        {
            return DrawingFileFormats.ForPath(data).Open(data);
        }

        public static List<IDrawObject> OpenFile(string fileName, CancellationToken cancellationToken1)
        {
            return DrawingFileFormats.ForCancellableUse(fileName, cancellationToken1).Open(fileName);
        }

        public static CAMShapeTool GetCamShapeFromFile(string data)
        {
            List<IDrawObject> drawing = OpenFile(data);
            drawing = [.. drawing.FilterIdrawObjectsForInsertTool().Where(shape => shape.ObjectType is not
                (CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension or CommonEnums.EShape.ErrorTool))];
            drawing = ShapeHelper.ConvertSplinesToPolylines(drawing);
            if (Path.GetExtension(data).Equals(".dxf", StringComparison.OrdinalIgnoreCase))
            {
                drawing = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing);
            }
            if (drawing.Count == 1 && drawing[0] is CAMShapeTool single)
            {
                return single;
            }
            drawing = CorrectContourCommand.CorrectShapesForCam(drawing);
            return new CAMShapeTool(drawing);
        }

        internal static Bitmap GetBitmapImageFromCamShapesForPdf(CamCanvas canvas,
            Size imageSize, SizeF sheetSize, PdfExportSettings settings, bool showDimensions)
        {
            RenderTargetBitmap? bitmap = null;
            try
            {
                double margin = showDimensions ? 100 * CommonConstants.MMScan : 0;
                double width = sheetSize.Width + margin;
                double height = sheetSize.Height + margin;
                double scale = Math.Min(imageSize.Width / width, imageSize.Height / height);
                double bottom = height * scale;
                PixelSize pixels = new((int)imageSize.Width,
                    (int)(bottom > 0 && bottom < imageSize.Height ? bottom + 1 : imageSize.Height));
                bitmap = new RenderTargetBitmap(pixels, new Vector(96, 96));
                Matrix transform = Matrix.CreateScale(scale, scale) *
                    Matrix.CreateTranslation(margin * scale, bottom - (margin * scale));
                float strokeWidth = (float)(1 / scale);
                DisplayColors colors = new(canvas.ConfigurationSettings);
                Pen partPen = new(colors.GetBrush(colors.DrawingColor), strokeWidth);
                Pen sheetPen = new(Brushes.Black, strokeWidth);
                ToolPath toolPath = canvas.ToolPath;
                List<CAMShapeTool> parts = [.. canvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()];
                List<SinglePartInfo> partIndices = [.. PartPanelHelper.GetSinglePartInfosFromCamShapes(
                    [.. parts.Distinct(new CAMShapeToolDataComparer())], toolPath?.ParentCamCanvas ?? canvas).Keys];
                List<UsedPortionTool> usedPortions = [.. (canvas.DataModel.InformerDrawingObjects ?? []).OfType<UsedPortionTool>()];
                Rect sheet = new(0, -sheetSize.Height, sheetSize.Width, sheetSize.Height);

                using DrawingContext context = bitmap.CreateDrawingContext();
                context.FillRectangle(Brushes.White, new Rect(pixels.ToSizeWithDpi(bitmap.Dpi)));
                using (context.PushTransform(transform))
                {
                    context.DrawGeometry(Brushes.White, sheetPen,
                        Display.CreateCamSheetGeometry(sheet, usedPortions));
                    context.DrawRectangle(sheetPen, sheet);

                    foreach (RemnantTool remnant in canvas.RemnantShapes ?? [])
                    {
                        if (remnant is { IsValidRemnant: true })
                        {
                            remnant.DrawOverview(context, colors, strokeWidth, (float)scale);
                        }
                    }
                }

                if (canvas.RemnantShapes != null)
                {
                    List<RemnantHelper.RemnantCandidate>? regions = RemnantHelper.FindRemnantCandidates(new RectangleF(0, 0, sheetSize.Width, sheetSize.Height),
                        parts, canvas.RemnantShapes, usedPortions);
                    DrawingBrush hatch = CreateReportHatch();
                    Pen hatchOutline = new(Brushes.Black, 1);
                    foreach (RemnantHelper.RemnantCandidate region in regions ?? [])
                    {
                        using SKPath outline = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(region.Contour));
                        foreach (UsedPortionTool used in usedPortions)
                        {
                            using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(used));
                            if (ShapeClippingHelper.IsInside(cut, outline))
                            {
                                ShapeClippingHelper.Exclude(outline, cut);
                            }
                        }

                        Geometry regionPath = ShapeClippingHelper.ToGeometry(outline);
                        regionPath.Transform = new MatrixTransform(transform);
                        context.DrawGeometry(hatch, hatchOutline, regionPath);
                    }
                }

                HashSet<string> drawnSliceParts = [];
                foreach (CAMShapeTool part in parts)
                {
                    if (drawnSliceParts.Contains(part.UniqueID))
                    {
                        continue;
                    }

                    LeadPoint? lead = toolPath?.FirstOrDefault(point => point.CamShape?.UniqueID == part.UniqueID);
                    lead ??= toolPath?.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>().FirstOrDefault(point =>
                        point.IsSliceCut && point.ParticipatedCamShapesUniqueIds?.Contains(part.UniqueID) == true);
                    if ((settings.ShowOnlyLeadGeneratedParts ?? true) && lead == null)
                    {
                        continue;
                    }

                    if (lead is AutoOrderedCommonCutCloseShapeLeadPoint { IsSliceCut: true, CamShape: { } slice })
                    {
                        foreach (CAMShapeTool slicePart in parts.Where(item => item.CommoncutGroupId == slice.CommoncutGroupId))
                        {
                            _ = drawnSliceParts.Add(slicePart.UniqueID);
                            DrawPart(slicePart, hasLead: true);
                        }
                    }
                    else
                    {
                        DrawPart(part, lead != null);
                    }
                }

                if (settings.IsDrawToolPathAllowed)
                {
                    using DrawingContext.PushedState view = context.PushTransform(transform);
                    toolPath?.GetToolPathGeometryDrawingObjects()?.CreateDrawing(colors, strokeWidth,
                        canvas.ConfigurationSettings.LeadInOutThickness).Draw(context);
                }

                Point origin = CanvasContour.ToContourPoint(canvas.OriginPoint).Transform(transform);
                using (context.PushTransform(Matrix.CreateTranslation(origin.X, origin.Y)))
                {
                    IBrush ink = colors.GetBrush(colors.OriginPointColor);
                    context.DrawGeometry(ink, new Pen(ink),
                        CanvasMarkerGeometry.OriginSnapPoint);
                }
                if (showDimensions)
                {
                    DrawReportDimensions(context, canvas, width, height, margin, scale, bottom);
                }

                RenderTargetBitmap completed = bitmap;
                bitmap = null;
                return completed;

                void DrawPart(CAMShapeTool part, bool hasLead)
                {
                    using (context.PushTransform(transform))
                    {
                        SolidColorBrush? uncutFill = hasLead ? null : new SolidColorBrush(Color.FromRgb(244, 247, 252));
                        CanvasObjectDrawing.DrawCamPart(context, part, partPen, settings.IsFillColorAllowed, colors, uncutFill);
                    }
                    if (!settings.IsAddNumbersAllowed)
                    {
                        return;
                    }

                    CamCanvas parent = toolPath?.ParentCamCanvas ?? canvas;
                    IPartInfo? partInfo = PartPanelHelper.GetPartInfoFromData(part.Data as string, parent);
                    if (partInfo is CommonCutPartInfo and not ConnectedPartInfo)
                    {
                        partInfo = PartPanelHelper.GetSingleParts(partInfo, 1).First().Key;
                    }

                    int index = partIndices.FindIndex(candidate => candidate == partInfo);
                    if (index < 0)
                    {
                        return;
                    }

                    UnitPoint center = part.CenterOfGravityPoint;
                    RectangleF bounds = part.BoundingBox;
                    bool centerFits = part.ContainsMaterialPoint(center);
                    if (!centerFits)
                    {
                        center = PdfImageHelper.GetInnerPointToDrawText(part, out double labelWidth, out double labelHeight);
                        bounds.Width = labelWidth;
                        bounds.Height = labelHeight;
                    }
                    if (!center.IsEmpty)
                    {
                        DrawReportPartNumber(context, bounds, center, index + 1, settings, scale, transform, centerFits);
                    }

                    List<CompositeDimensionTool> dimensions = DimensionHelper.FindAssociatedDimensions(canvas, part);
                    if (!dimensions.IsNullOrEmpty())
                    {
                        using DrawingContext.PushedState view = context.PushTransform(transform);
                        Pen pen = new(colors.GetBrush(colors.DimensionColor), strokeWidth);
                        foreach (CompositeDimensionTool dimension in dimensions)
                        {
                            CanvasObjectDrawing.Draw(context, dimension, pen);
                        }
                    }
                }
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                return CreateEmptyReportImage();
            }
            finally
            {
                bitmap?.Dispose();
            }
        }

        private static DrawingBrush CreateReportHatch()
        {
            const int tileSize = 8;
            DrawingGroup drawing = new();
            using (DrawingContext context = drawing.Open())
            {
                context.FillRectangle(Brushes.White, new Rect(0, 0, tileSize, tileSize));
                for (int y = 0; y < tileSize; y++)
                {
                    context.FillRectangle(Brushes.Lime, new Rect((tileSize - y) % tileSize, y, 1, 1));
                }
            }
            return new DrawingBrush
            {
                Drawing = drawing,
                TileMode = TileMode.Tile,
                DestinationRect = new RelativeRect(new Rect(0, 0, tileSize, tileSize), RelativeUnit.Absolute)
            };
        }

        private static void DrawReportPartNumber(DrawingContext context, RectangleF bounds, UnitPoint point,
            int partNumber, PdfExportSettings settings, double scale, Matrix transform, bool centerFits)
        {
            double width = bounds.Width * scale;
            double height = bounds.Height * scale;
            SolidColorBrush ink = new(settings.NumbersFillColor);
            FormattedText label = FormatReportText(partNumber.ToString(CultureInfo.CurrentCulture), 22, ink);
            bool tooLarge = centerFits ? width * height < label.Width * label.Height
                : height < width ? height < label.Height : width < label.Width;
            if (tooLarge)
            {
                label = FormatReportText(partNumber.ToString(CultureInfo.CurrentCulture), Math.Min(width, height) * 0.8, ink);
            }

            Point anchor = CanvasContour.ToContourPoint(point).Transform(transform);
            context.DrawText(label, new Point(anchor.X - (label.Width / 2), anchor.Y - (label.Height / 2)));
        }

        private static void DrawReportDimensions(DrawingContext context, CamCanvas canvas,
            double width, double height, double margin, double scale, double bottom)
        {
            // The report measures from the boundary of the first remnant.
            RemnantTool? remnant = canvas.RemnantShapes?.FirstOrDefault();
            RectangleF extent = remnant?.GetBoundingRect() ?? RectangleF.Empty;
            double right = remnant == null ? 0 : extent.Right + margin;
            double top = remnant == null ? 0 : extent.Bottom + margin;
            double arrowOrigin = margin * scale / 2;
            double arrowTip = arrowOrigin / 2;
            Pen pen = new(Brushes.Black, 2);
            using DrawingContext.PushedState offset = context.PushTransform(Matrix.CreateTranslation(0, bottom));
            FormattedText lengthLabel = FormatReportDimension(right, margin, width, height, scale, vertical: false, out Point lengthPoint);
            if (lengthPoint.X > arrowOrigin)
            {
                context.DrawLine(pen, new Point(arrowOrigin, -arrowOrigin), new Point(lengthPoint.X, -arrowOrigin));
                context.DrawLine(pen, new Point(lengthPoint.X - arrowTip, -arrowOrigin + arrowTip), new Point(lengthPoint.X, -arrowOrigin));
                context.DrawLine(pen, new Point(lengthPoint.X - arrowTip, -arrowOrigin - arrowTip), new Point(lengthPoint.X, -arrowOrigin));
            }
            context.DrawText(lengthLabel, lengthPoint);

            FormattedText widthLabel = FormatReportDimension(top, margin, width, height, scale, vertical: true, out Point widthPoint);
            if (widthPoint.Y < -arrowOrigin)
            {
                context.DrawLine(pen, new Point(arrowOrigin, -arrowOrigin), new Point(arrowOrigin, widthPoint.Y));
                context.DrawLine(pen, new Point(arrowOrigin - arrowTip, widthPoint.Y + arrowTip), new Point(arrowOrigin, widthPoint.Y));
                context.DrawLine(pen, new Point(arrowOrigin + arrowTip, widthPoint.Y + arrowTip), new Point(arrowOrigin, widthPoint.Y));
            }
            using DrawingContext.PushedState rotation = context.PushTransform(Matrix.CreateRotation(-Math.PI / 2, widthPoint));
            context.DrawText(widthLabel, widthPoint);
        }

        private static FormattedText FormatReportDimension(double extent, double margin, double width,
            double height, double scale, bool vertical, out Point origin)
        {
            int digits = Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM ? 1 : 2;
            string measurement = ReportHelper.AppendUnit(Math.Round(extent - margin, digits).ToString(CultureInfo.CurrentCulture));
            string text = $" {CommonFunction.GetUIMessage(vertical ? "WIDTH" : "LENGTH")} : {measurement}";
            double fontSize = margin / 2 * scale;
            FormattedText label = FormatReportText(text, fontSize, Brushes.Black);
            double availableWidth = width - (1.2 * margin);
            if (availableWidth < 0)
            {
                availableWidth = width - margin;
            }

            double availableHeight = height - (1.2 * margin);
            if (availableHeight < 0)
            {
                availableHeight = height - margin;
            }

            double fit = vertical && availableHeight * scale < label.Width ? availableHeight : availableWidth;
            if (fit * scale < label.Width)
            {
                label = FormatReportText(text, fontSize * fit * scale / label.Width, Brushes.Black);
            }

            double midMargin = margin * scale / 2;
            double x = vertical ? midMargin - (label.Height / 2) : Math.Min(extent * scale, (width * scale) - label.Width);
            double y = vertical ? Math.Min(extent * scale, (height * scale) - label.Width) : midMargin + (label.Height / 2);
            if (!vertical && x < margin)
            {
                x = midMargin * 3;
            }

            if (vertical && y < margin)
            {
                y = midMargin * 3;
            }

            origin = new Point(x, -y);
            return label;
        }

        private static FormattedText FormatReportText(string text, double size, IBrush ink)
        {
            return new(text, Thread.CurrentThread.CurrentUICulture, FlowDirection.LeftToRight,
                new Typeface("Verdana"), Math.Max(0.01, size), ink);
        }

        internal static Bitmap GetBitmapImageFromCamShapeForPdf(CAMShapeTool part, PixelSize pixels, bool fill)
        {
            RenderTargetBitmap? bitmap = null;
            try
            {
                RectangleF bounds = RectangleHelper.GetBoundingRectangle(part);
                double scale = Math.Min(pixels.Width / (bounds.Width + 10), pixels.Height / (bounds.Height + 10));
                UnitPoint center = RectangleHelper.RectangleCenterPoint(bounds);
                Matrix transform = Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(
                    (pixels.Width / 2.0) - (center.X * scale), (pixels.Height / 2.0) + (center.Y * scale));
                DisplayColors colors = new(Configuration.GetConfiguration());
                bitmap = new RenderTargetBitmap(pixels, new Vector(96, 96));
                using DrawingContext context = bitmap.CreateDrawingContext();
                context.FillRectangle(Brushes.White, new Rect(pixels.ToSizeWithDpi(bitmap.Dpi)));
                using DrawingContext.PushedState view = context.PushTransform(transform);
                CanvasObjectDrawing.DrawCamPart(context, part,
                    new Pen(colors.GetBrush(colors.DrawingColor), 1 / scale), fill, colors);
                return bitmap;
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                bitmap?.Dispose();
                ExceptionHelper.LogError(error);
                return CreateEmptyReportImage();
            }
        }

        private static RenderTargetBitmap CreateEmptyReportImage()
        {
            RenderTargetBitmap bitmap = new(new PixelSize(1, 1), new Vector(96, 96));
            using DrawingContext context = bitmap.CreateDrawingContext();
            context.FillRectangle(Brushes.White, new Rect(0, 0, 1, 1));
            return bitmap;
        }
    }
}
