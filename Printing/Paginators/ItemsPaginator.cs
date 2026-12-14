using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using SteelsCAM.Printing.Utils;

namespace SteelsCAM.Printing.Paginators;

public class ItemsPaginator : VisualPaginator
{
	protected PrintTableDefination PrintTableDefination;

	protected IList<int> ColumnCount;

	public ItemsPaginator(DrawingVisual source, Size printSize, Thickness pageMargins, PrintTableDefination printTableDefination)
		: base(source, printSize, pageMargins, pageMargins)
	{
		PrintTableDefination = printTableDefination;
		ColumnCount = new List<int>();
		CalculateHeaderHeight();
	}

	private void CalculateHeaderHeight()
	{
		FrameworkElement frameworkElement = XamlReader.Parse(PrintTableDefination.HeaderTemplate) as FrameworkElement;
		UiUtil.UpdateSize(frameworkElement, PrintablePageWidth);
		HeaderHeight = frameworkElement.ActualHeight + PageMargins.Top + (double)PrintTableDefination.ColumnHeaderHeight;
	}

	protected override int GetVerticalPageCount()
	{
		int num = 0;
		double num2 = 0.0;
		double item = 0.0;
		for (int i = 0; i < PrintTableDefination.RowHeights.Count; i++)
		{
			item = num2 + PrintTableDefination.RowHeights[i];
			if (num2 + PrintTableDefination.RowHeights[i] <= PrintablePageHeight - HeaderHeight)
			{
				num2 += PrintTableDefination.RowHeights[i];
				continue;
			}
			num++;
			AdjustedPageHeights.Add(num2);
			num2 = 0.0;
			i--;
		}
		AdjustedPageHeights.Add(item);
		return num + 1;
	}

	protected override Rect GetPageBounds(int horizontalPageNumber, int verticalPageNumber, float horizontalOffset, float verticalOffset)
	{
		verticalOffset = 0f;
		for (int i = 0; i < horizontalPageNumber; i++)
		{
			horizontalOffset += (float)GetPageWidth(i);
		}
		for (int j = 0; j < verticalPageNumber; j++)
		{
			verticalOffset += (float)AdjustedPageHeights[j];
		}
		return new Rect
		{
			X = horizontalOffset,
			Y = verticalOffset,
			Size = new Size(GetPageWidth(horizontalPageNumber) + 2.0, AdjustedPageHeights[verticalPageNumber] + 2.0)
		};
	}

	protected virtual double GetPageWidth(int pageNumber)
	{
		return PrintablePageWidth;
	}

	public override DocumentPage GetPage(int pageNumber)
	{
		DocumentPage page = base.GetPage(pageNumber);
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			int num = pageNumber % HorizontalPageCount;
			double pageWidth = GetPageWidth(num);
			CreateHeader(num, drawingContext, pageNumber + 1);
			if (PrintTableDefination.HasFooter)
			{
				FormattedText formattedText = new FormattedText(PrintTableDefination.FooterText, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 12.0, Brushes.Black, 1.0);
				drawingContext.DrawText(formattedText, new Point(PageMargins.Left, PageSize.Height - PageMargins.Bottom - formattedText.Height));
			}
			double num2 = PageMargins.Top + HeaderHeight;
			SolidColorBrush gray = Brushes.Gray;
			Pen pen = new Pen(gray, 0.5);
			if (PrintTableDefination.ColumnNames != null)
			{
				drawingContext.DrawRectangle(Brushes.Transparent, pen, new Rect(PageMargins.Left - 1.0, num2 - (double)PrintTableDefination.ColumnHeaderHeight, pageWidth, PrintTableDefination.ColumnHeaderHeight));
				drawingContext.DrawRectangle(gray, pen, new Rect(PageMargins.Left - 1.0, num2 - 2.0, pageWidth, 2.0));
				int num3 = 0;
				double num4 = PageMargins.Left - 1.0;
				int num5 = ((num == HorizontalPageCount - 1) ? (ColumnCount[num] - 1) : ColumnCount[num]);
				for (int i = 0; i < num; i++)
				{
					num3 += ColumnCount[i];
				}
				for (int j = num3; j < num3 + num5; j++)
				{
					double num6 = PrintTableDefination.ColumnWidths[j];
					string text = PrintTableDefination.ColumnNames[j];
					if (text == string.Empty)
					{
						drawingContext.DrawRectangle(gray, pen, new Rect(num4, num2 - (double)PrintTableDefination.ColumnHeaderHeight, num6, PrintTableDefination.ColumnHeaderHeight));
					}
					else
					{
						FormattedText formattedText2 = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Arial"), PrintTableDefination.ColumnHeaderFontSize, PrintTableDefination.ColumnHeaderBrush, 1.0);
						formattedText2.MaxTextWidth = num6;
						formattedText2.MaxLineCount = 1;
						formattedText2.Trimming = TextTrimming.CharacterEllipsis;
						FormattedText formattedText3 = formattedText2;
						drawingContext.DrawText(formattedText3, new Point(num4 + 5.0, num2 - (double)PrintTableDefination.ColumnHeaderHeight));
					}
					num4 += num6;
					drawingContext.DrawRectangle(gray, pen, new Rect(num4, num2 - (double)PrintTableDefination.ColumnHeaderHeight, 0.5, PrintTableDefination.ColumnHeaderHeight));
				}
				if (num == HorizontalPageCount - 1)
				{
					double num6 = PrintTableDefination.ColumnWidths[num3 + ColumnCount[num] - 1];
					string text = PrintTableDefination.ColumnNames[num3 + ColumnCount[num] - 1];
					if (text == string.Empty)
					{
						drawingContext.DrawRectangle(gray, pen, new Rect(num4, num2 - (double)PrintTableDefination.ColumnHeaderHeight - 2.0, num6, PrintTableDefination.ColumnHeaderHeight));
					}
					else
					{
						FormattedText formattedText4 = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Arial"), PrintTableDefination.ColumnHeaderFontSize, Brushes.Black, 1.0);
						formattedText4.MaxTextWidth = num6;
						formattedText4.MaxLineCount = 1;
						formattedText4.Trimming = TextTrimming.CharacterEllipsis;
						FormattedText formattedText3 = formattedText4;
						drawingContext.DrawText(formattedText3, new Point(num4 + 5.0, num2 - (double)PrintTableDefination.ColumnHeaderHeight));
					}
				}
			}
			if (ShowPageMarkers)
			{
				FormattedText formattedText5 = new FormattedText($"{pageNumber + 1}", CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 12.0, gray, 1.0);
				drawingContext.DrawText(formattedText5, new Point(PageMargins.Left + 5.0, PrintablePageHeight - formattedText5.Height + 15.0));
			}
			drawingContext.PushOpacityMask(Brushes.White);
		}
		DrawingGroup drawingGroup = new DrawingGroup();
		drawingGroup.Children.Add(((DrawingVisual)page.Visual).Drawing);
		drawingGroup.Children.Add(drawingVisual.Drawing);
		DrawingVisual drawingVisual2 = (DrawingVisual)page.Visual;
		drawingVisual2.Transform = new TranslateTransform(PageMargins.Left, PageMargins.Top);
		DrawingContext drawingContext2 = drawingVisual2.RenderOpen();
		drawingContext2.DrawDrawing(drawingGroup);
		drawingContext2.PushOpacityMask(Brushes.White);
		drawingContext2.Close();
		DocumentPage documentPage = new DocumentPage(drawingVisual2, PageSize, FrameRect, FrameRect);
		OnGetPageCompleted(new GetPageCompletedEventArgs(documentPage, pageNumber, null, cancelled: false, null));
		return documentPage;
	}

	private void CreateHeader(int index, DrawingContext drawingContext, int pageNumber)
	{
		if (!string.IsNullOrEmpty(PrintTableDefination.HeaderTemplate) && index == 0)
		{
			string xamlText = PrintTableDefination.HeaderTemplate.Replace("@PageNumber", pageNumber.ToString());
			FrameworkElement frameworkElement = XamlReader.Parse(xamlText) as FrameworkElement;
			frameworkElement.Width = PrintablePageWidth;
			UiUtil.UpdateSize(frameworkElement, PrintablePageWidth);
			drawingContext.DrawRectangle(new VisualBrush(frameworkElement)
			{
				Stretch = Stretch.None
			}, null, new Rect(PageMargins.Left, PageMargins.Top, PrintablePageWidth, frameworkElement.ActualHeight));
		}
	}

	protected override void InsertPageMarkers(int pageNumber, DocumentPage documentPage)
	{
	}
}
