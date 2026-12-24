using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Media;
using Avalonia.Skia;
using SkiaSharp;
using SteelsCAM.Printing.Paginators;
using SteelsCAM.Printing.Utils;
using Xunit;

namespace SteelsCAM.Tests
{
    /// <summary>Print layout tests.</summary>
    public sealed class PrintLayoutTests
    {
        /// <summary>Vector print files preserve paper size and vector content.</summary>
        [Fact]
        public async Task VectorPrintFilesPreservePaperSizeAndVectorContent()
        {
            SkiaPlatform.Initialize();
            GeometryDrawing drawing = new()
            {
                Brush = Brushes.Blue,
                Geometry = new RectangleGeometry(new Rect(20, 30, 40, 60))
            };
            VisualPaginator layout = new(new Rect(0, 0, 100, 100), 1,
                new Size(400, 600), new Thickness(10), false);

            using MemoryStream pdf = new();
            using (SKDocument document = SKDocument.CreatePdf(pdf))
            {
                await VectorPrintDocument.WriteAsync(document, layout, drawing).ConfigureAwait(true);
            }

            string pdfContents = Encoding.Latin1.GetString(pdf.ToArray());
            Assert.Contains("/MediaBox [0 0 300 450]", pdfContents, StringComparison.Ordinal);
            Assert.DoesNotContain("/Subtype /Image", pdfContents, StringComparison.Ordinal);

            if (!OperatingSystem.IsWindows())
            {
                return;
            }

            using MemoryStream xps = new();
            using (SKDocument document = SKDocument.CreateXps(xps, 300))
            {
                await VectorPrintDocument.WriteAsync(document, layout, drawing).ConfigureAwait(true);
            }

            xps.Position = 0;
            using ZipArchive archive = new(xps);
            ZipArchiveEntry pageEntry = Assert.Single(archive.Entries, entry => entry.Name.EndsWith(".fpage", StringComparison.Ordinal));
            Stream pageStream = await pageEntry.OpenAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            await using ConfiguredAsyncDisposable pageScope = pageStream.ConfigureAwait(true);
            XElement? page = XDocument.Load(pageStream).Root;
            XNamespace ns = page!.Name.Namespace;
            Assert.Equal("400", (string)page.Attribute("Width")!);
            Assert.Equal("600", (string)page.Attribute("Height")!);
            Assert.Equal("#0000ff", (string)Assert.Single(page.Descendants(ns + "Path")).Attribute("Fill")!);
        }

        /// <summary>Print pages keep the same scale and clip when the drawing starts outside the origin.</summary>
        [Fact]
        public void PrintPagesKeepTheSameScaleAndClipWhenTheDrawingStartsOutsideTheOrigin()
        {
            Rect drawing = new(-30, -20, 200, 70);
            VisualPaginator layout = new(drawing, 2, new Size(180, 100), new Thickness(10, 15, 10, 5), true);

            Assert.Equal(3, layout.HorizontalPageCount);
            Assert.Equal(9, layout.PageCount);
            Assert.Equal(new Rect(10, 15, 160, 56), layout.ContentFrame);
            Assert.Equal(new Point(10, 15), layout.GetSourceTransform(0).Transform(drawing.Position));
            Assert.Equal(new Point(-150, -41), layout.GetSourceTransform(4).Transform(drawing.Position));
            Assert.Equal(new Point(150, 75), layout.GetPageNumberOrigin(new Size(20, 16)));
        }

        /// <summary>Printing at page size reserves space for page numbers without an extra horizontal tile.</summary>
        [Theory]
        [InlineData(false, 1)]
        [InlineData(true, 2)]
        public void PrintingAtPageSizeReservesSpaceForPageNumbersWithoutAnExtraHorizontalTile(bool showPageNumbers, int pageCount)
        {
            Rect drawing = new(0, 0, 160.0001, 80);
            VisualPaginator layout = new(drawing, 1, new Size(180, 100), new Thickness(10), showPageNumbers);

            Assert.Equal(1, layout.HorizontalPageCount);
            Assert.Equal(pageCount, layout.PageCount);
        }

        /// <summary>Print geometry retains arcs and the closed contour.</summary>
        [Fact]
        public void PrintGeometryRetainsArcsAndTheClosedContour()
        {
            CanvasContour contour = new(new Point(0, 0),
                [new(new Point(10, 0)), new(new Point(0, 0), 5, Clockwise: true)], isClosed: true);

            PathGeometry path = Assert.IsType<PathGeometry>(contour.CreateGeometry(retainFigures: true));
            PathFigure figure = Assert.Single(path.Figures!);
            Assert.True(figure.IsClosed);
            Assert.Equal(new Point(10, 0), Assert.IsType<LineSegment>(figure.Segments![0]).Point);
            ArcSegment arc = Assert.IsType<ArcSegment>(figure.Segments[1]);
            Assert.Equal(new Size(5, 5), arc.Size);
            Assert.Equal(SweepDirection.Clockwise, arc.SweepDirection);
        }
    }
}
