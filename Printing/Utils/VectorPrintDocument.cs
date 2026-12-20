using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Skia.Helpers;
using SkiaSharp;
using SteelsCAM.Printing.Paginators;

namespace SteelsCAM.Printing.Utils
{
    internal static class VectorPrintDocument
    {
        internal static async Task WriteAsync(SKDocument document, VisualPaginator layout, Drawing drawing)
        {
            ArgumentNullException.ThrowIfNull(document);
            const double pointsPerDip = 72.0 / 96.0;
            Size pageSize = new(layout.PageSize.Width * pointsPerDip, layout.PageSize.Height * pointsPerDip);
            Rect pageBounds = new(pageSize);
            Rect viewbox = new(layout.PageSize);
            Image pageImage = new() { Stretch = Stretch.Fill };
            for (int page = 0; page < layout.PageCount; page++)
            {
                pageImage.Source = new DrawingImage { Drawing = layout.CreatePageDrawing(page, drawing), Viewbox = viewbox };
                pageImage.Measure(pageSize);
                pageImage.Arrange(pageBounds);
                SKCanvas canvas = document.BeginPage((float)pageSize.Width, (float)pageSize.Height);
                await DrawingContextHelper.RenderAsync(canvas, pageImage, pageBounds, new Vector(72, 72)).ConfigureAwait(false);
                document.EndPage();
            }
            document.Close();
        }
    }
}
