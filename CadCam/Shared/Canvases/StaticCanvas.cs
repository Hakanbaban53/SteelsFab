using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SkiaSharp;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using Av = Avalonia;
using AvImaging = Avalonia.Media.Imaging;
using AvMedia = Avalonia.Media;

namespace SteelsCAM.CadCam.Canvases
{
    public static class StaticCanvas
    {
        public static List<IDrawObject> OpenFile(string string_0)
        {
            return Class2453.smethod_0(string_0).Open(string_0);
        }

        public static List<IDrawObject> OpenFile(string string_0, CancellationToken cancellationToken_1)
        {
            return Class2453.smethod_1(string_0, cancellationToken_1).Open(string_0);
        }

        public static CAMShapeTool GetCamShapeFromFile(string string_0)
        {
            List<IDrawObject> list_ = OpenFile(string_0);
            list_ = list_.FilterIdrawObjectsForInsertTool();
            list_.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool);
            list_ = ShapeHelper.ConvertSplinesToPolylines(list_);
            if (Path.GetExtension(string_0).Equals(".dxf", StringComparison.OrdinalIgnoreCase))
            {
                list_ = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list_);
            }
            if (list_.Count == 1 && list_[0] is CAMShapeTool)
            {
                return list_[0] as CAMShapeTool;
            }
            list_ = CorrectContourCommand.CorrectShapesForCam(list_);
            return new CAMShapeTool(list_);
        }

        internal static AvImaging.Bitmap GetBitmapImageFromCamShapesForPdf(CamCanvas canvas,
            Av.Size imageSize, SizeF sheetSize, PdfExportSettings settings, bool showDimensions)
        {
            AvImaging.RenderTargetBitmap bitmap = null;
            try
            {
                double margin = showDimensions ? 100 * CommonConstants.MMScan : 0;
                double width = sheetSize.Width + margin;
                double height = sheetSize.Height + margin;
                double scale = Math.Min(imageSize.Width / width, imageSize.Height / height);
                double bottom = height * scale;
                PixelSize pixels = new((int)imageSize.Width,
                    (int)(bottom > 0 && bottom < imageSize.Height ? bottom + 1 : imageSize.Height));
                bitmap = new AvImaging.RenderTargetBitmap(pixels, new Av.Vector(96, 96));
                Matrix transform = Av.Matrix.CreateScale(scale, scale) *
                    Av.Matrix.CreateTranslation(margin * scale, bottom - margin * scale);
                float strokeWidth = (float)(1 / scale);
                DisplayColors colors = new(canvas.ConfigurationSettings);
                Pen partPen = new(colors.GetBrush(colors.DrawingColor), strokeWidth);
                Pen sheetPen = new(AvMedia.Brushes.Black, strokeWidth);
                ToolPath toolPath = canvas.ToolPath;
                List<CAMShapeTool> parts = canvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().ToList();
                List<SinglePartInfo> partIndices = PartPanelHelper.GetSinglePartInfosFromCamShapes(
                    parts.Distinct(new CAMShapeToolDataComparer()).ToList(), toolPath?.ParentCamCanvas ?? canvas).Keys.ToList();
                List<UsedPortionTool> usedPortions = (canvas.DataModel.InformerDrawingObjects ?? []).OfType<UsedPortionTool>().ToList();
                Rect sheet = new(0, -sheetSize.Height, sheetSize.Width, sheetSize.Height);

                using DrawingContext context = bitmap.CreateDrawingContext();
                context.FillRectangle(AvMedia.Brushes.White, new Av.Rect(pixels.ToSizeWithDpi(bitmap.Dpi)));
                using (context.PushTransform(transform))
                {
                    context.DrawGeometry(AvMedia.Brushes.White, sheetPen,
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
                    List<RemnantHelper.Class2260> regions = RemnantHelper.smethod_19(new RectangleF(0, 0, sheetSize.Width, sheetSize.Height),
                        parts, canvas.RemnantShapes, usedPortions);
                    DrawingBrush hatch = CreateReportHatch();
                    Pen hatchOutline = new(AvMedia.Brushes.Black, 1);
                    foreach (RemnantHelper.Class2260 region in regions ?? [])
                    {
                        using SKPath outline = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(region.CloseShapeTool_0));
                        foreach (UsedPortionTool used in usedPortions)
                        {
                            using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(used));
                            if (ShapeClippingHelper.IsInside(cut, outline))
                            {
                                ShapeClippingHelper.Exclude(outline, cut);
                            }
                        }

                        Geometry regionPath = ShapeClippingHelper.ToGeometry(outline);
                        regionPath.Transform = new AvMedia.MatrixTransform(transform);
                        context.DrawGeometry(hatch, hatchOutline, regionPath);
                    }
                }

                HashSet<string> drawnSliceParts = new();
                foreach (CAMShapeTool part in parts)
                {
                    if (drawnSliceParts.Contains(part.UniqueID))
                    {
                        continue;
                    }

                    LeadPoint lead = toolPath?.FirstOrDefault(point => point.CamShape?.UniqueID == part.UniqueID);
                    lead ??= toolPath?.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>().FirstOrDefault(point =>
                        point.IsSliceCut && point.ParticipatedCamShapesUniqueIds?.Contains(part.UniqueID) == true);
                    if (settings.ShowOnlyLeadGeneratedParts.Value && lead == null)
                    {
                        continue;
                    }

                    if (lead is AutoOrderedCommonCutCloseShapeLeadPoint { IsSliceCut: true, CamShape: { } slice })
                    {
                        foreach (CAMShapeTool slicePart in parts.Where(item => item.CommoncutGroupId == slice.CommoncutGroupId))
                        {
                            drawnSliceParts.Add(slicePart.UniqueID);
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
                using (context.PushTransform(Av.Matrix.CreateTranslation(origin.X, origin.Y)))
                {
                    IBrush ink = colors.GetBrush(colors.OriginPointColor);
                    context.DrawGeometry(ink, new AvMedia.Pen(ink),
                        CanvasMarkerGeometry.GetSnapPoint(CommonEnums.SnapPointType.OriginSnapPoint));
                }
                if (showDimensions)
                {
                    DrawReportDimensions(context, canvas, width, height, margin, scale, bottom);
                }

                return bitmap;

                void DrawPart(CAMShapeTool part, bool hasLead)
                {
                    using (context.PushTransform(transform))
                    {
                        SolidColorBrush uncutFill = hasLead ? null : new AvMedia.SolidColorBrush(AvMedia.Color.FromRgb(244, 247, 252));
                        CanvasObjectDrawing.DrawCamPart(context, part, partPen, settings.IsFillColorAllowed, colors, uncutFill);
                    }
                    if (!settings.IsAddNumbersAllowed)
                    {
                        return;
                    }

                    CamCanvas parent = toolPath?.ParentCamCanvas ?? canvas;
                    IPartInfo partInfo = PartPanelHelper.GetPartInfoFromData(part.Data as string, parent);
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
            catch (Exception error)
            {
                bitmap?.Dispose();
                ExceptionHelper.LogError(error);
                return CreateEmptyReportImage();
            }
        }

        private static AvMedia.DrawingBrush CreateReportHatch()
        {
            const int tileSize = 8;
            DrawingGroup drawing = new();
            using (DrawingContext context = drawing.Open())
            {
                context.FillRectangle(AvMedia.Brushes.White, new Av.Rect(0, 0, tileSize, tileSize));
                for (int y = 0; y < tileSize; y++)
                {
                    context.FillRectangle(AvMedia.Brushes.Lime, new Av.Rect((tileSize - y) % tileSize, y, 1, 1));
                }
            }
            return new AvMedia.DrawingBrush
            {
                Drawing = drawing,
                TileMode = AvMedia.TileMode.Tile,
                DestinationRect = new Av.RelativeRect(new Av.Rect(0, 0, tileSize, tileSize), Av.RelativeUnit.Absolute)
            };
        }

        private static void DrawReportPartNumber(AvMedia.DrawingContext context, RectangleF bounds, UnitPoint point,
            int partNumber, PdfExportSettings settings, double scale, Av.Matrix transform, bool centerFits)
        {
            double width = bounds.Width * scale;
            double height = bounds.Height * scale;
            SolidColorBrush ink = new(settings.NumbersFillColor);
            FormattedText label = FormatReportText(partNumber.ToString(), 22, ink);
            bool tooLarge = centerFits ? width * height < label.Width * label.Height
                : height < width ? height < label.Height : width < label.Width;
            if (tooLarge)
            {
                label = FormatReportText(partNumber.ToString(), Math.Min(width, height) * 0.8, ink);
            }

            Point anchor = CanvasContour.ToContourPoint(point).Transform(transform);
            context.DrawText(label, new Av.Point(anchor.X - label.Width / 2, anchor.Y - label.Height / 2));
        }

        private static void DrawReportDimensions(AvMedia.DrawingContext context, CamCanvas canvas,
            double width, double height, double margin, double scale, double bottom)
        {
            // The report measures from the boundary of the first remnant.
            RemnantTool remnant = canvas.RemnantShapes?.FirstOrDefault();
            RectangleF extent = remnant?.GetBoundingRect() ?? RectangleF.Empty;
            double right = remnant == null ? 0 : extent.Right + margin;
            double top = remnant == null ? 0 : extent.Bottom + margin;
            double arrowOrigin = margin * scale / 2;
            double arrowTip = arrowOrigin / 2;
            Pen pen = new(AvMedia.Brushes.Black, 2);
            using DrawingContext.PushedState offset = context.PushTransform(Av.Matrix.CreateTranslation(0, bottom));
            FormattedText lengthLabel = FormatReportDimension(right, margin, width, height, scale, vertical: false, out Point lengthPoint);
            if (lengthPoint.X > arrowOrigin)
            {
                context.DrawLine(pen, new Av.Point(arrowOrigin, -arrowOrigin), new Av.Point(lengthPoint.X, -arrowOrigin));
                context.DrawLine(pen, new Av.Point(lengthPoint.X - arrowTip, -arrowOrigin + arrowTip), new Av.Point(lengthPoint.X, -arrowOrigin));
                context.DrawLine(pen, new Av.Point(lengthPoint.X - arrowTip, -arrowOrigin - arrowTip), new Av.Point(lengthPoint.X, -arrowOrigin));
            }
            context.DrawText(lengthLabel, lengthPoint);

            FormattedText widthLabel = FormatReportDimension(top, margin, width, height, scale, vertical: true, out Point widthPoint);
            if (widthPoint.Y < -arrowOrigin)
            {
                context.DrawLine(pen, new Av.Point(arrowOrigin, -arrowOrigin), new Av.Point(arrowOrigin, widthPoint.Y));
                context.DrawLine(pen, new Av.Point(arrowOrigin - arrowTip, widthPoint.Y + arrowTip), new Av.Point(arrowOrigin, widthPoint.Y));
                context.DrawLine(pen, new Av.Point(arrowOrigin + arrowTip, widthPoint.Y + arrowTip), new Av.Point(arrowOrigin, widthPoint.Y));
            }
            using DrawingContext.PushedState rotation = context.PushTransform(Av.Matrix.CreateRotation(-Math.PI / 2, widthPoint));
            context.DrawText(widthLabel, widthPoint);
        }

        private static AvMedia.FormattedText FormatReportDimension(double extent, double margin, double width,
            double height, double scale, bool vertical, out Av.Point origin)
        {
            int digits = Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM ? 1 : 2;
            string measurement = ReportHelper.AppendUnit(Math.Round(extent - margin, digits).ToString());
            string text = $" {CommonFunction.GetUIMessage(vertical ? "WIDTH" : "LENGTH")} : {measurement}";
            double fontSize = margin / 2 * scale;
            FormattedText label = FormatReportText(text, fontSize, AvMedia.Brushes.Black);
            double availableWidth = width - 1.2 * margin;
            if (availableWidth < 0)
            {
                availableWidth = width - margin;
            }

            double availableHeight = height - 1.2 * margin;
            if (availableHeight < 0)
            {
                availableHeight = height - margin;
            }

            double fit = vertical && availableHeight * scale < label.Width ? availableHeight : availableWidth;
            if (fit * scale < label.Width)
            {
                label = FormatReportText(text, fontSize * fit * scale / label.Width, AvMedia.Brushes.Black);
            }

            double midMargin = margin * scale / 2;
            double x = vertical ? midMargin - label.Height / 2 : Math.Min(extent * scale, width * scale - label.Width);
            double y = vertical ? Math.Min(extent * scale, height * scale - label.Width) : midMargin + label.Height / 2;
            if (!vertical && x < margin)
            {
                x = midMargin * 3;
            }

            if (vertical && y < margin)
            {
                y = midMargin * 3;
            }

            origin = new Av.Point(x, -y);
            return label;
        }

        private static AvMedia.FormattedText FormatReportText(string text, double size, AvMedia.IBrush ink) =>
            new(text, Thread.CurrentThread.CurrentUICulture, AvMedia.FlowDirection.LeftToRight,
                new AvMedia.Typeface("Verdana"), Math.Max(0.01, size), ink);

        internal static AvImaging.Bitmap GetBitmapImageFromCamShapeForPdf(CAMShapeTool part, Av.PixelSize pixels, bool fill)
        {
            AvImaging.RenderTargetBitmap bitmap = null;
            try
            {
                RectangleF bounds = RectangleHelper.GetBoundingRectangle(part);
                double scale = Math.Min(pixels.Width / (bounds.Width + 10), pixels.Height / (bounds.Height + 10));
                UnitPoint center = RectangleHelper.RectangleCenterPoint(bounds);
                Matrix transform = Av.Matrix.CreateScale(scale, scale) * Av.Matrix.CreateTranslation(
                    pixels.Width / 2.0 - center.X * scale, pixels.Height / 2.0 + center.Y * scale);
                DisplayColors colors = new(Configuration.GetConfiguration());
                bitmap = new AvImaging.RenderTargetBitmap(pixels, new Av.Vector(96, 96));
                using DrawingContext context = bitmap.CreateDrawingContext();
                context.FillRectangle(AvMedia.Brushes.White, new Av.Rect(pixels.ToSizeWithDpi(bitmap.Dpi)));
                using DrawingContext.PushedState view = context.PushTransform(transform);
                CanvasObjectDrawing.DrawCamPart(context, part,
                    new AvMedia.Pen(colors.GetBrush(colors.DrawingColor), 1 / scale), fill, colors);
                return bitmap;
            }
            catch (Exception error)
            {
                bitmap?.Dispose();
                ExceptionHelper.LogError(error);
                return CreateEmptyReportImage();
            }
        }

        private static AvImaging.Bitmap CreateEmptyReportImage()
        {
            RenderTargetBitmap bitmap = new(new Av.PixelSize(1, 1), new Av.Vector(96, 96));
            using DrawingContext context = bitmap.CreateDrawingContext();
            context.FillRectangle(AvMedia.Brushes.White, new Av.Rect(0, 0, 1, 1));
            return bitmap;
        }
    }
}
