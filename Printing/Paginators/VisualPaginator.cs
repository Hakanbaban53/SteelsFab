using System;
using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace SteelsFab.Printing.Paginators
{
    internal sealed class VisualPaginator
    {
        private const double PageNumberFooterHeight = 24.0;
        private readonly Matrix _scaleTransform;

        public Size PageSize { get; }
        public Rect ContentFrame { get; }
        public int HorizontalPageCount { get; }
        public int PageCount { get; }
        public bool ShowPageNumbers { get; }

        public VisualPaginator(Rect sourceBounds, double scale, Size paper, Thickness printerMargins, bool showPageNumbers)
        {
            PageSize = paper;
            ShowPageNumbers = showPageNumbers;
            Thickness margins = GetContentMargins(printerMargins, showPageNumbers);
            Size contentSize = new(paper.Width - margins.Left - margins.Right, paper.Height - margins.Top - margins.Bottom);
            if (!double.IsFinite(scale) || scale <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(scale));
            }

            if (!double.IsFinite(contentSize.Width) || !double.IsFinite(contentSize.Height)
                || contentSize.Width <= 0 || contentSize.Height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(paper));
            }

            ContentFrame = new Rect(new Point(margins.Left, margins.Top), contentSize);
            _scaleTransform = Matrix.CreateTranslation(-sourceBounds.X, -sourceBounds.Y) * Matrix.CreateScale(scale, scale);
            HorizontalPageCount = GetTileCount(sourceBounds.Width * scale, contentSize.Width);
            PageCount = checked(HorizontalPageCount * GetTileCount(sourceBounds.Height * scale, contentSize.Height));
        }

        internal static Thickness GetContentMargins(Thickness margins, bool showPageNumbers)
        {
            return showPageNumbers
            ? new Thickness(margins.Left, margins.Top, margins.Right, margins.Bottom + PageNumberFooterHeight)
            : margins;
        }

        internal Matrix GetSourceTransform(int pageNumber)
        {
            int column = pageNumber % HorizontalPageCount;
            int row = pageNumber / HorizontalPageCount;
            return _scaleTransform * Matrix.CreateTranslation(ContentFrame.Left - (column * ContentFrame.Width),
                ContentFrame.Top - (row * ContentFrame.Height));
        }

        internal Point GetPageNumberOrigin(Size textSize)
        {
            return new(Math.Max(ContentFrame.Left, ContentFrame.Right - textSize.Width),
            ContentFrame.Bottom + ((PageNumberFooterHeight - textSize.Height) / 2));
        }

        internal Drawing CreatePageDrawing(int pageNumber, Drawing source)
        {
            DrawingGroup page = new();
            using DrawingContext context = page.Open();
            using (context.PushClip(ContentFrame))
            using (context.PushTransform(GetSourceTransform(pageNumber)))
            {
                source.Draw(context);
            }

            if (ShowPageNumbers)
            {
                FormattedText label = new($"{pageNumber + 1}/{PageCount}", CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, new Typeface("Verdana"), 15, Brushes.Black);
                context.DrawText(label, GetPageNumberOrigin(new Size(label.Width, label.Height)));
            }
            return page;
        }

        private static int GetTileCount(double content, double printable)
        {
            // A drawing fitted to the page can round slightly past the paper edge.
            const double layoutTolerance = 1.0 / 1024.0;
            return Math.Max(1, checked((int)Math.Ceiling((content - layoutTolerance) / printable)));
        }
    }
}
