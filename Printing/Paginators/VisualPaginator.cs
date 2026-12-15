using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace SteelsCAM.Printing.Paginators;

internal sealed class VisualPaginator(DrawingVisual source, Size printSize, Thickness printerMargins) : DocumentPaginator
{
	private const double PageNumberFooterHeight = 24.0;

	private readonly List<DrawingVisual> _pages = new();
	private Rect _contentFrame;
	private bool _showPageMarkers;

	public int HorizontalPageCount { get; private set; }
	public override int PageCount => _pages.Count;
	public override bool IsPageCountValid => true;
	public override IDocumentPaginatorSource Source => null;

	public override Size PageSize
	{
		get => printSize;
		set { }
	}

	public void Initialize(bool isMarkPageNumbers)
	{
		_showPageMarkers = isMarkPageNumbers;
		Thickness margins = GetContentMargins(printerMargins, isMarkPageNumbers);
		var contentSize = new Size(printSize.Width - (margins.Left + margins.Right),
			printSize.Height - (margins.Top + margins.Bottom));
		_contentFrame = new Rect(new Point(margins.Left, margins.Top), contentSize);
		Rect bounds = source.Drawing.Bounds;
		HorizontalPageCount = GetTileCount(bounds.Width, contentSize.Width);
		int verticalPageCount = GetTileCount(bounds.Height, contentSize.Height);
		var framePen = new Pen(Brushes.Black, 0.0);

		_pages.Clear();
		for (int row = 0; row < verticalPageCount; row++)
		{
			float top = (float)(row * contentSize.Height);
			for (int column = 0; column < HorizontalPageCount; column++)
			{
				float left = (float)(column * contentSize.Width);
				var pageBounds = new Rect(new Point(left, top), contentSize);
				var visual = new DrawingVisual();
				using (DrawingContext context = visual.RenderOpen())
				{
					context.DrawRectangle(null, framePen, _contentFrame);
					context.PushTransform(new TranslateTransform(margins.Left - left, margins.Top - top));
					context.PushClip(new RectangleGeometry(pageBounds));
					context.DrawDrawing(source.Drawing);
				}
				_pages.Add(visual);
			}
		}
	}

	internal static Thickness GetContentMargins(Thickness margins, bool showPageNumbers)
	{
		if (showPageNumbers)
		{
			margins.Bottom += PageNumberFooterHeight;
		}
		return margins;
	}

	private static int GetTileCount(double content, double printable)
	{
		// WPF visual bounds can round a drawing fitted to the page slightly past the paper edge.
		const double layoutTolerance = 1.0 / 1024.0;
		return Math.Max(1, (int)Math.Ceiling((content - layoutTolerance) / printable));
	}

	public override DocumentPage GetPage(int pageNumber)
	{
		if (pageNumber < 0 || pageNumber >= PageCount)
		{
			return DocumentPage.Missing;
		}

		DrawingVisual visual = _pages[pageNumber];
		if (_showPageMarkers)
		{
			var numbered = new DrawingVisual();
			using (DrawingContext context = numbered.RenderOpen())
			{
				context.DrawDrawing(visual.Drawing);
				var label = new FormattedText($"{pageNumber + 1}/{PageCount}", CultureInfo.CurrentCulture,
					FlowDirection.LeftToRight, new Typeface("Verdana"), 15.0, Brushes.Black, 1.0);
				var position = new Point(Math.Max(_contentFrame.Left, _contentFrame.Right - label.Width),
					_contentFrame.Bottom + (PageNumberFooterHeight - label.Height) / 2.0);
				context.DrawText(label, position);
			}
			visual = numbered;
		}
		return new DocumentPage(visual, PageSize, _contentFrame, _contentFrame);
	}
}
