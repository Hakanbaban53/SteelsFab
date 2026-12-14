using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SteelsCAM.Printing.Paginators;

public class VisualPaginator : DocumentPaginator
{
	protected const string DrawingVisualNullMessage = "Drawing Visual Source is null";

	public int HorizontalPageCount;

	private readonly Size _printSize;

	protected Thickness PageMargins;

	private readonly Thickness _originalMargin;

	protected Size ContentSize;

	protected Pen FramePen;

	protected readonly List<double> AdjustedPageWidths = new List<double>();

	protected readonly List<double> AdjustedPageHeights = new List<double>();

	private int _verticalPageCount;

	private const double PageNumberFooterHeight = 24.0;

	private readonly bool _preservePhysicalScale;

	protected Rect FrameRect;

	public List<DrawingVisual> DrawingVisuals;

	private IDocumentPaginatorSource _document;

	protected double PrintablePageWidth;

	public DrawingVisual DrawingVisual;

	protected double PrintablePageHeight;

	public bool ShowPageMarkers;

	protected double HeaderHeight;

	public override bool IsPageCountValid => true;

	public override int PageCount => _verticalPageCount * HorizontalPageCount;

	public sealed override Size PageSize
	{
		get
		{
			return _printSize;
		}
		set
		{
		}
	}

	public override IDocumentPaginatorSource Source => _document;

	public event EventHandler<PageEventArgs> PageCreated;

	public void OnPageCreated(PageEventArgs e)
	{
		PageCreated?.Invoke(this, e);
	}

	public VisualPaginator(DrawingVisual source, Size printSize, Thickness pageMargins, Thickness originalMargin)
		: this(source, printSize, pageMargins, originalMargin, false)
	{
	}

	public VisualPaginator(DrawingVisual source, Size printSize, Thickness pageMargins, Thickness originalMargin, bool preservePhysicalScale)
	{
		_preservePhysicalScale = preservePhysicalScale;
		DrawingVisual = source;
		_printSize = printSize;
		PageMargins = pageMargins;
		_originalMargin = originalMargin;
	}

	public void Initialize(bool isMarkPageNumbers)
	{
		ShowPageMarkers = isMarkPageNumbers;
		if (_preservePhysicalScale)
		{
			PageMargins = GetContentMargins(_originalMargin, isMarkPageNumbers);
		}
		double num = PageMargins.Left + PageMargins.Right;
		double num2 = PageMargins.Top + PageMargins.Bottom;
		PrintablePageWidth = PageSize.Width - num;
		PrintablePageHeight = PageSize.Height - num2;
		ContentSize = new Size(_printSize.Width - num, _printSize.Height - num2);
		FrameRect = new Rect(new Point(PageMargins.Left, PageMargins.Top), new Size(_printSize.Width - num, _printSize.Height - num2));
		FramePen = new Pen(Brushes.Black, 0.0);
		HorizontalPageCount = GetHorizontalPageCount();
		_verticalPageCount = GetVerticalPageCount();
		CreateAllPageVisuals();
	}

	internal static Thickness GetContentMargins(Thickness printerMargins, bool showPageNumbers)
	{
		if (showPageNumbers)
		{
			printerMargins.Bottom += PageNumberFooterHeight;
		}
		return printerMargins;
	}

	private void CreateAllPageVisuals()
	{
		DrawingVisuals = new List<DrawingVisual>();
		for (int i = 0; i < _verticalPageCount; i++)
		{
			for (int j = 0; j < HorizontalPageCount; j++)
			{
				float verticalOffset = (float)((double)i * PrintablePageHeight);
				Rect pageBounds = GetPageBounds(j, i, 0f, verticalOffset);
				DrawingVisual drawingVisual = new DrawingVisual();
				using (DrawingContext drawingContext = drawingVisual.RenderOpen())
				{
					CreatePageVisual(pageBounds, DrawingVisual, IsFooterPage(j), drawingContext);
				}
				DrawingVisuals.Add(drawingVisual);
			}
		}
	}

	protected virtual Rect GetPageBounds(int horizontalPageNumber, int verticalPageNumber, float horizontalOffset, float verticalOffset)
	{
		float num = (float)((double)horizontalPageNumber * PrintablePageWidth);
		return new Rect
		{
			X = num,
			Y = verticalOffset,
			Size = ContentSize
		};
	}

	private static bool IsFooterPage(int horizontalPageNumber)
	{
		return horizontalPageNumber == 0;
	}

	protected virtual int GetVerticalPageCount()
	{
		if (IsDrawingNotNull())
		{
			return GetTileCount(GetDrawingBounds().Height, PrintablePageHeight);
		}
		throw new NullReferenceException("Drawing Visual Source is null");
	}

	private int GetTileCount(double content, double printable)
	{
		if (!_preservePhysicalScale)
		{
			return (int)Math.Ceiling(content / printable);
		}

		// WPF visual bounds can round a drawing fitted to the page slightly past the paper edge.
		const double layoutTolerance = 1.0 / 1024.0;
		return Math.Max(1, (int)Math.Ceiling((content - layoutTolerance) / printable));
	}

	protected virtual Rect GetDrawingBounds()
	{
		return DrawingVisual.Drawing.Bounds;
	}

	protected virtual bool IsDrawingNotNull()
	{
		return DrawingVisual.Drawing != null;
	}

	public override DocumentPage GetPage(int pageNumber)
	{
		if (pageNumber < 0 || pageNumber >= PageCount)
		{
			return DocumentPage.Missing;
		}
		DrawingVisual pageVisual = GetPageVisual(pageNumber);
		DocumentPage documentPage = new DocumentPage(pageVisual, PageSize, FrameRect, FrameRect);
		if (ShowPageMarkers)
		{
			if (_preservePhysicalScale)
			{
				var numberedVisual = new DrawingVisual();
				using (DrawingContext context = numberedVisual.RenderOpen())
				{
					context.DrawDrawing(pageVisual.Drawing);
				}
				documentPage = new DocumentPage(numberedVisual, PageSize, FrameRect, FrameRect);
			}
			InsertPageMarkers(pageNumber + 1, documentPage);
		}
		OnPageCreated(new PageEventArgs(pageNumber));
		return documentPage;
	}

	private DrawingVisual GetPageVisual(int pageNumber)
	{
		if (_preservePhysicalScale)
		{
			return DrawingVisuals[pageNumber];
		}
		double num = _originalMargin.Left + _originalMargin.Right;
		double num2 = _originalMargin.Top + _originalMargin.Bottom;
		double num3 = PageSize.Width - num;
		double num4 = PageSize.Height - num2 - 10.0;
		double val = num3 / PageSize.Width;
		double val2 = num4 / PageSize.Height;
		double num5 = Math.Max(val, val2);
		DrawingVisual drawingVisual = DrawingVisuals[pageNumber];
		TransformGroup transformGroup = new TransformGroup();
		ScaleTransform value = new ScaleTransform(num5, num5);
		TranslateTransform value2 = new TranslateTransform(_originalMargin.Left, _originalMargin.Top);
		transformGroup.Children.Add(value2);
		transformGroup.Children.Add(value);
		drawingVisual.Transform = transformGroup;
		return drawingVisual;
	}

	protected virtual void InsertPageMarkers(int pageNumber, DocumentPage documentPage)
	{
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			string textToFormat = pageNumber + "/" + PageCount;
			FormattedText formattedText = new FormattedText(textToFormat, Thread.CurrentThread.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Verdana"), 15.0, Brushes.Black, 1.0);
			Point position = _preservePhysicalScale
				? new Point(Math.Max(FrameRect.Left, FrameRect.Right - formattedText.Width),
					FrameRect.Bottom + (PageNumberFooterHeight - formattedText.Height) / 2.0)
				: new Point(PageMargins.Left, PageMargins.Top);
			drawingContext.DrawText(formattedText, position);
		}
		DrawingGroup drawingGroup = new DrawingGroup();
		drawingGroup.Children.Add(((DrawingVisual)documentPage.Visual).Drawing);
		drawingGroup.Children.Add(drawingVisual.Drawing);
		DrawingVisual drawingVisual2 = (DrawingVisual)documentPage.Visual;
		using DrawingContext drawingContext2 = drawingVisual2.RenderOpen();
		drawingContext2.DrawDrawing(drawingGroup);
		drawingContext2.PushOpacityMask(Brushes.White);
	}

	public void UpdatePageMarkers(bool showPageMarkers)
	{
		if (_preservePhysicalScale && ShowPageMarkers != showPageMarkers)
		{
			Initialize(showPageMarkers);
		}
		else
		{
			ShowPageMarkers = showPageMarkers;
		}
	}

	public IDocumentPaginatorSource CreateDocumentPaginatorSource()
	{
		FixedDocument fixedDocument = new FixedDocument();
		for (int i = 0; i < PageCount; i++)
		{
			DocumentPage page = GetPage(i);
			FixedPage fixedPage = new FixedPage();
			fixedPage.ContentBox = FrameRect;
			fixedPage.BleedBox = FrameRect;
			fixedPage.Width = page.Size.Width;
			fixedPage.Height = page.Size.Height;
			FixedPage fixedPage2 = fixedPage;
			DrawingBrush drawingBrush = new DrawingBrush(DrawingVisuals[i].Drawing);
			drawingBrush.Stretch = Stretch.Uniform;
			drawingBrush.ViewboxUnits = BrushMappingMode.Absolute;
			drawingBrush.Viewbox = new Rect(page.Size);
			DrawingBrush vb = drawingBrush;
			double num = _originalMargin.Left + _originalMargin.Right;
			double num2 = _originalMargin.Top + _originalMargin.Bottom;
			double width = PageSize.Width - num;
			double height = PageSize.Height - num2 - 10.0;
			Rect rect = new Rect(_originalMargin.Left, _originalMargin.Top, width, height);
			fixedPage2.Children.Add(CreateContentRectangle(vb, rect));
			PageContent pageContent = new PageContent();
			((IAddChild)pageContent).AddChild((object)fixedPage2);
			fixedDocument.Pages.Add(pageContent);
		}
		_document = fixedDocument;
		_document.DocumentPaginator.PageSize = new Size(PageSize.Width, PageSize.Height);
		return _document;
	}

	public List<FixedDocument> CreateFixedDocumentsForEachPage()
	{
		List<FixedDocument> list = new List<FixedDocument>();
		for (int i = 0; i < PageCount; i++)
		{
			FixedDocument fixedDocument = new FixedDocument();
			DocumentPage page = GetPage(i);
			FixedPage fixedPage = new FixedPage();
			fixedPage.ContentBox = FrameRect;
			fixedPage.BleedBox = FrameRect;
			fixedPage.Width = page.Size.Width;
			fixedPage.Height = page.Size.Height;
			FixedPage fixedPage2 = fixedPage;
			DrawingBrush drawingBrush = new DrawingBrush(DrawingVisuals[i].Drawing);
			drawingBrush.Stretch = Stretch.Uniform;
			drawingBrush.ViewboxUnits = BrushMappingMode.Absolute;
			drawingBrush.Viewbox = new Rect(page.Size);
			DrawingBrush vb = drawingBrush;
			double num = _originalMargin.Left + _originalMargin.Right;
			double num2 = _originalMargin.Top + _originalMargin.Bottom;
			double width = PageSize.Width - num;
			double height = PageSize.Height - num2 - 10.0;
			Rect rect = new Rect(_originalMargin.Left, _originalMargin.Top, width, height);
			fixedPage2.Children.Add(CreateContentRectangle(vb, rect));
			PageContent pageContent = new PageContent();
			((IAddChild)pageContent).AddChild((object)fixedPage2);
			fixedDocument.Pages.Add(pageContent);
			list.Add(fixedDocument);
		}
		return list;
	}

	public List<FixedDocument> CreateFixedDocumentsForEachPageWithPageNumber(int startPageNumber, double height, string slideName)
	{
		slideName = GetSlideNameForEntityChartHeader(slideName);
		List<FixedDocument> list = new List<FixedDocument>();
		for (int i = 0; i < PageCount; i++)
		{
			FixedDocument fixedDocument = new FixedDocument();
			DocumentPage page = GetPage(i);
			FixedPage fixedPage = new FixedPage();
			fixedPage.ContentBox = FrameRect;
			fixedPage.BleedBox = FrameRect;
			fixedPage.Width = page.Size.Width;
			fixedPage.Height = page.Size.Height;
			FixedPage fixedPage2 = fixedPage;
			DrawingBrush drawingBrush = new DrawingBrush(DrawingVisuals[i].Drawing);
			drawingBrush.Stretch = Stretch.Uniform;
			drawingBrush.ViewboxUnits = BrushMappingMode.Absolute;
			drawingBrush.Viewbox = new Rect(page.Size);
			DrawingBrush vb = drawingBrush;
			double num = _originalMargin.Left + _originalMargin.Right;
			double num2 = _originalMargin.Top + _originalMargin.Bottom;
			double width = PageSize.Width - num;
			double height2 = height - num2 - 10.0;
			Rect rect = new Rect(_originalMargin.Left, _originalMargin.Top + 50.0, width, height2);
			fixedPage2.Children.Add(CreateContentRectangle(vb, rect));
			InsertEntityChartPageHeader(fixedPage2, startPageNumber++, slideName, i + 1);
			PageContent pageContent = new PageContent();
			((IAddChild)pageContent).AddChild((object)fixedPage2);
			fixedDocument.Pages.Add(pageContent);
			list.Add(fixedDocument);
		}
		return list;
	}

	private string GetSlideNameForEntityChartHeader(string slideName)
	{
		double num = PageSize.Width - 75.0 - 10.0;
		if ((double)slideName.Length > num)
		{
			return $"{slideName.Substring(0, (int)num)}...";
		}
		return slideName;
	}

	private void InsertEntityChartPageHeader(FixedPage fp, int pageNumber, string slideName, int pageIndex)
	{
		double num = PageSize.Width - 150.0;
		TextBlock textBlock = new TextBlock();
		textBlock.Text = string.Format(SteelsCAM.Localization.LocalizedText.Get("PrintPreview.PageNumber"), pageNumber);
		TextBlock element = textBlock;
		FixedPage.SetLeft(element, PageSize.Width - 75.0);
		FixedPage.SetTop(element, 10.0);
		fp.Children.Add(element);
		string text = $"({pageIndex} of {PageCount})";
		FormattedText formattedText = new FormattedText(text, Thread.CurrentThread.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Verdana"), 10.0, Brushes.Black, 1.0);
		double width = formattedText.Width;
		double num2 = num - width;
		formattedText = new FormattedText(slideName, Thread.CurrentThread.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Verdana"), 20.0, Brushes.Black, 1.0);
		double width2 = formattedText.Width;
		double val = ((width2 > num2) ? num2 : width2);
		StackPanel stackPanel = new StackPanel();
		stackPanel.Orientation = Orientation.Horizontal;
		StackPanel stackPanel2 = stackPanel;
		TextBlock textBlock2 = new TextBlock();
		textBlock2.Text = slideName;
		textBlock2.Width = Math.Max(0.0, val);
		textBlock2.FontFamily = new FontFamily("Verdana");
		textBlock2.FontSize = 20.0;
		textBlock2.TextTrimming = TextTrimming.CharacterEllipsis;
		textBlock2.Padding = new Thickness(0.0);
		textBlock2.Margin = new Thickness(0.0);
		textBlock2.VerticalAlignment = VerticalAlignment.Bottom;
		TextBlock element2 = textBlock2;
		TextBlock textBlock3 = new TextBlock();
		textBlock3.Text = text;
		textBlock3.Width = width;
		textBlock3.FontFamily = new FontFamily("Verdana");
		textBlock3.FontSize = 10.0;
		textBlock3.TextTrimming = TextTrimming.None;
		textBlock3.VerticalAlignment = VerticalAlignment.Bottom;
		textBlock3.Padding = new Thickness(0.0, 0.0, 0.0, 2.0);
		textBlock3.Margin = new Thickness(0.0);
		TextBlock element3 = textBlock3;
		stackPanel2.Children.Add(element2);
		stackPanel2.Children.Add(element3);
		Label label = new Label();
		label.Width = num;
		label.Content = stackPanel2;
		label.HorizontalContentAlignment = HorizontalAlignment.Center;
		label.Padding = new Thickness(0.0);
		label.Margin = new Thickness(0.0);
		Label element4 = label;
		FixedPage.SetLeft(element4, 75.0);
		FixedPage.SetTop(element4, 10.0);
		fp.Children.Add(element4);
	}

	private static Rectangle CreateContentRectangle(Brush vb, Rect rect)
	{
		Rectangle rectangle = new Rectangle();
		rectangle.Width = rect.Width;
		rectangle.Height = rect.Height;
		rectangle.Fill = vb;
		Rectangle rectangle2 = rectangle;
		FixedPage.SetLeft(rectangle2, rect.X);
		FixedPage.SetTop(rectangle2, rect.Y);
		FixedPage.SetRight(rectangle2, rect.Width);
		FixedPage.SetBottom(rectangle2, rect.Height);
		return rectangle2;
	}

	protected virtual void CreatePageVisual(Rect pageBounds, DrawingVisual source, bool isFooterPage, DrawingContext drawingContext)
	{
		drawingContext.DrawRectangle(null, FramePen, new Rect
		{
			X = FrameRect.X,
			Y = FrameRect.Y,
			Width = FrameRect.Width,
			Height = FrameRect.Height
		});
		double offsetX = PageMargins.Left - pageBounds.X - (_preservePhysicalScale ? 0.0 : 1.0);
		double num = PageMargins.Top - pageBounds.Y;
		drawingContext.PushTransform(new TranslateTransform(offsetX, num + HeaderHeight));
		Rect rect = new Rect(new Point(pageBounds.X, pageBounds.Y), new Size(pageBounds.Width, pageBounds.Height));
		drawingContext.PushClip(new RectangleGeometry(rect));
		drawingContext.DrawDrawing(source.Drawing);
	}

	protected virtual int GetHorizontalPageCount()
	{
		if (IsDrawingNotNull())
		{
			return GetTileCount(GetDrawingBounds().Width, PrintablePageWidth);
		}
		throw new NullReferenceException("Drawing Visual Source is null");
	}

	public FixedDocument GetDocument(int startIndex, int endIndex)
	{
		FixedDocument fixedDocument = new FixedDocument();
		for (int i = startIndex; i < endIndex; i++)
		{
			FixedPage fixedPage = new FixedPage();
			fixedPage.ContentBox = FrameRect;
			fixedPage.BleedBox = FrameRect;
			FixedPage fixedPage2 = fixedPage;
			DocumentPage page = GetPage(i);
			DrawingBrush drawingBrush = new DrawingBrush(DrawingVisuals[i].Drawing);
			drawingBrush.Stretch = Stretch.Uniform;
			drawingBrush.ViewboxUnits = BrushMappingMode.Absolute;
			drawingBrush.Viewbox = new Rect(page.Size);
			DrawingBrush vb = drawingBrush;
			fixedPage2.Children.Add(CreateContentRectangle(vb, FrameRect));
			PageContent pageContent = new PageContent();
			((IAddChild)pageContent).AddChild((object)fixedPage2);
			fixedDocument.Pages.Add(pageContent);
		}
		fixedDocument.DocumentPaginator.PageSize = new Size(PageSize.Width, PageSize.Height);
		return fixedDocument;
	}
}
