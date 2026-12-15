using System;
using System.Collections.Generic;
using System.Data;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SteelsCAM.Printing.Extensions;
using SteelsCAM.Printing.ViewModels;
using Unity;

namespace SteelsCAM.Printing.Utils;

public class PrintControlFactory
{
	public static IPrintControlViewModel Create(Size visualSize, Visual visual)
	{
		return Create(BuildGraphVisual(new PageMediaSize(visualSize.Width, visualSize.Height), visual));
	}

	public static IPrintControlViewModel Create(DrawingVisual drawingVisual) => Create(drawingVisual, IntPtr.Zero);

	public static IPrintControlViewModel Create(DrawingVisual drawingVisual, IntPtr ownerHandle)
	{
		UnityContainer unityContainer = new UnityContainer();
		PrintEngineModule.Initialize(unityContainer);
		PrintControlViewModel printControlViewModel = (PrintControlViewModel)unityContainer.Resolve<IPrintControlViewModel>();
		printControlViewModel.DrawingVisual = drawingVisual;
		printControlViewModel.PreviewOwnerHandle = ownerHandle;
		return printControlViewModel;
	}

	public static IPrintControlViewModel Create(FrameworkElement frameworkElement)
	{
		Size visualSize = new Size(frameworkElement.ActualWidth, frameworkElement.ActualHeight);
		return Create(visualSize, frameworkElement);
	}

	public static IPrintControlViewModel Create(DataTable dataTable, List<double> columnWidths)
	{
		UnityContainer unityContainer = new UnityContainer();
		PrintEngineModule.Initialize(unityContainer);
		DataTablePrintControlViewModel dataTablePrintControlViewModel = (DataTablePrintControlViewModel)unityContainer.Resolve<IDataTablePrintControlViewModel>();
		SetupDataTablePrintControlPresenter(dataTable, dataTablePrintControlViewModel, columnWidths, string.Empty);
		return dataTablePrintControlViewModel;
	}

	public static IPrintControlViewModel Create(DataTable dataTable, List<double> columnWidths, string headerTemplate)
	{
		UnityContainer unityContainer = new UnityContainer();
		PrintEngineModule.Initialize(unityContainer);
		DataTablePrintControlViewModel dataTablePrintControlViewModel = (DataTablePrintControlViewModel)unityContainer.Resolve<IDataTablePrintControlViewModel>();
		SetupDataTablePrintControlPresenter(dataTable, dataTablePrintControlViewModel, columnWidths, headerTemplate);
		return dataTablePrintControlViewModel;
	}

	private static void SetupDataTablePrintControlPresenter(DataTable dataTable, DataTablePrintControlViewModel printControlPresenter, List<double> columnWidths, string headerTemplate)
	{
		List<string> list = new List<string>();
		foreach (DataColumn column in dataTable.Columns)
		{
			list.Add(column.ColumnName);
		}
		double num = 0.0;
		foreach (double columnWidth in columnWidths)
		{
			double num2 = columnWidth;
			num += num2;
		}
		Border border = CreateDocument(dataTable, num, columnWidths);
		List<double> rowHeights = CalculateRowHeights(border);
		DrawingVisual drawingVisual = CreateDrawingVisual(border, num, border.ActualHeight);
		PrintTableDefination printTableDefination = new PrintTableDefination();
		printTableDefination.ColumnWidths = columnWidths;
		printTableDefination.RowHeights = rowHeights;
		printTableDefination.HasFooter = false;
		printTableDefination.FooterText = null;
		printTableDefination.ColumnNames = list.ToArray();
		printTableDefination.ColumnHeaderFontSize = 12;
		printTableDefination.ColumnHeaderBrush = Brushes.Black;
		printTableDefination.ColumnHeaderHeight = 22;
		printTableDefination.HeaderTemplate = headerTemplate;
		PrintTableDefination printTableDefination2 = printTableDefination;
		printControlPresenter.PrintTableDefination = printTableDefination2;
		printControlPresenter.DrawingVisual = drawingVisual;
	}

	private static List<double> CalculateRowHeights(Border border)
	{
		List<double> list = new List<double>();
		StackPanel stackPanel = border.Child as StackPanel;
		foreach (Border child in stackPanel.Children)
		{
			list.Add(child.ActualHeight);
		}
		return list;
	}

	private static Border CreateDocument(DataTable dataTable, double pageAcrossWidth, List<double> columnWidths)
	{
		Application.Current.DoEvents();
		Border border = new Border();
		border.BorderBrush = Brushes.Gray;
		border.BorderThickness = new Thickness(0.25);
		border.Background = Brushes.White;
		Border border2 = border;
		StackPanel stackPanel = new StackPanel();
		stackPanel.VerticalAlignment = VerticalAlignment.Top;
		stackPanel.HorizontalAlignment = HorizontalAlignment.Left;
		stackPanel.Orientation = Orientation.Vertical;
		StackPanel stackPanel2 = stackPanel;
		foreach (DataRow row in dataTable.Rows)
		{
			Application.Current.DoEvents();
			Border border3 = new Border();
			border3.Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
			border3.BorderBrush = Brushes.Gray;
			border3.BorderThickness = new Thickness(0.25);
			border3.HorizontalAlignment = HorizontalAlignment.Left;
			border3.VerticalAlignment = VerticalAlignment.Top;
			Border border4 = border3;
			StackPanel stackPanel3 = new StackPanel();
			stackPanel3.Orientation = Orientation.Horizontal;
			stackPanel3.VerticalAlignment = VerticalAlignment.Top;
			stackPanel3.HorizontalAlignment = HorizontalAlignment.Left;
			StackPanel stackPanel4 = stackPanel3;
			int num = 0;
			foreach (DataColumn column in dataTable.Columns)
			{
				Border border5 = new Border();
				border5.BorderBrush = Brushes.Gray;
				border5.BorderThickness = new Thickness(0.25, 0.0, 0.25, 0.0);
				Border border6 = border5;
				double columnWidth = columnWidths[num];
				TextBlock child = CreateCellBlock(row, column, columnWidth, border6);
				border6.Child = child;
				stackPanel4.Children.Add(border6);
				num++;
			}
			border4.Child = stackPanel4;
			stackPanel2.Children.Add(border4);
		}
		border2.Child = stackPanel2;
		UiUtil.UpdateSize(border2, pageAcrossWidth);
		return border2;
	}

	protected static TextBlock CreateCellBlock(DataRow dataRow, DataColumn dataColumn, double columnWidth, Border tbBorder)
	{
		TextBlock textBlock = new TextBlock();
		textBlock.FontSize = 12.0;
		textBlock.Width = columnWidth - 0.5;
		textBlock.TextWrapping = TextWrapping.Wrap;
		textBlock.Padding = new Thickness(5.0);
		TextBlock textBlock2 = textBlock;
		textBlock2.Text = dataRow[dataColumn].ToString();
		return textBlock2;
	}

	public static DrawingVisual BuildGraphVisual(PageMediaSize pageSize, Visual visual)
	{
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			Rect rectangle = new Rect
			{
				X = 0.0,
				Y = 0.0,
				Width = pageSize.Width.Value,
				Height = pageSize.Height.Value
			};
			Stretch stretch = Stretch.None;
			VisualBrush visualBrush = new VisualBrush(visual);
			visualBrush.Stretch = stretch;
			VisualBrush brush = visualBrush;
			drawingContext.DrawRectangle(brush, null, rectangle);
			drawingContext.PushOpacityMask(Brushes.White);
		}
		return drawingVisual;
	}

	public static DrawingVisual CreateDrawingVisual(FrameworkElement visual, double width, double height)
	{
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			VisualBrush visualBrush = new VisualBrush(visual);
			visualBrush.Stretch = Stretch.None;
			VisualBrush brush = visualBrush;
			Rect rectangle = new Rect
			{
				X = 0.0,
				Y = 0.0,
				Width = width,
				Height = height
			};
			drawingContext.DrawRectangle(Brushes.White, null, rectangle);
			drawingContext.DrawRectangle(brush, null, rectangle);
		}
		return drawingVisual;
	}
}
