using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.CustomGrid;

public class CustomGrid : Grid
{
	public enum GridLinesVisibilityEnum
	{
		Both,
		Vertical,
		Horizontal,
		None
	}

	public static readonly DependencyProperty ShowCustomGridLinesProperty;

	public static readonly DependencyProperty GridLinesVisibilityProperty;

	public static readonly DependencyProperty GridLineBrushProperty;

	public static readonly DependencyProperty GridLineThicknessProperty;

	public bool ShowCustomGridLines
	{
		get
		{
			return (bool)GetValue(ShowCustomGridLinesProperty);
		}
		set
		{
			SetValue(ShowCustomGridLinesProperty, value);
		}
	}

	public GridLinesVisibilityEnum GridLinesVisibility
	{
		get
		{
			return (GridLinesVisibilityEnum)GetValue(GridLinesVisibilityProperty);
		}
		set
		{
			SetValue(GridLinesVisibilityProperty, value);
		}
	}

	public Brush GridLineBrush
	{
		get
		{
			return (Brush)GetValue(GridLineBrushProperty);
		}
		set
		{
			SetValue(GridLineBrushProperty, value);
		}
	}

	public double GridLineThickness
	{
		get
		{
			return (double)GetValue(GridLineThicknessProperty);
		}
		set
		{
			SetValue(GridLineThicknessProperty, value);
		}
	}

	protected override void OnRender(DrawingContext dc)
	{
		if (ShowCustomGridLines)
		{
			if (GridLinesVisibility == GridLinesVisibilityEnum.Both)
			{
				foreach (RowDefinition item in (IEnumerable<RowDefinition>)RowDefinitions)
				{
					dc.DrawLine(new Pen(GridLineBrush, GridLineThickness), new Point(0.0, item.Offset), new Point(ActualWidth, item.Offset));
				}
				foreach (ColumnDefinition item2 in (IEnumerable<ColumnDefinition>)ColumnDefinitions)
				{
					dc.DrawLine(new Pen(GridLineBrush, GridLineThickness), new Point(item2.Offset, 0.0), new Point(item2.Offset, ActualHeight));
				}
				dc.DrawRectangle(Brushes.Transparent, new Pen(GridLineBrush, GridLineThickness), new Rect(0.0, 0.0, ActualWidth, ActualHeight));
			}
			else if (GridLinesVisibility == GridLinesVisibilityEnum.Vertical)
			{
				foreach (ColumnDefinition item3 in (IEnumerable<ColumnDefinition>)ColumnDefinitions)
				{
					dc.DrawLine(new Pen(GridLineBrush, GridLineThickness), new Point(item3.Offset, 0.0), new Point(item3.Offset, ActualHeight));
				}
				dc.DrawRectangle(Brushes.Transparent, new Pen(GridLineBrush, GridLineThickness), new Rect(0.0, 0.0, ActualWidth, ActualHeight));
			}
			else if (GridLinesVisibility == GridLinesVisibilityEnum.Horizontal)
			{
				foreach (RowDefinition item4 in (IEnumerable<RowDefinition>)RowDefinitions)
				{
					dc.DrawLine(new Pen(GridLineBrush, GridLineThickness), new Point(0.0, item4.Offset), new Point(ActualWidth, item4.Offset));
				}
				dc.DrawRectangle(Brushes.Transparent, new Pen(GridLineBrush, GridLineThickness), new Rect(0.0, 0.0, ActualWidth, ActualHeight));
			}
		}
		base.OnRender(dc);
	}

	static CustomGrid()
	{
		ShowCustomGridLinesProperty = DependencyProperty.Register("ShowCustomGridLines", typeof(bool), typeof(CustomGrid), new UIPropertyMetadata(false));
		GridLinesVisibilityProperty = DependencyProperty.Register("GridLinesVisibility", typeof(GridLinesVisibilityEnum), typeof(CustomGrid), new UIPropertyMetadata(GridLinesVisibilityEnum.Both));
		GridLineBrushProperty = DependencyProperty.Register("GridLineBrush", typeof(Brush), typeof(CustomGrid), new UIPropertyMetadata(Brushes.Black));
		GridLineThicknessProperty = DependencyProperty.Register("GridLineThickness", typeof(double), typeof(CustomGrid), new UIPropertyMetadata(1.0));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CustomGrid), new FrameworkPropertyMetadata(typeof(CustomGrid)));
	}
}
