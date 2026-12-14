using System.Runtime.CompilerServices;
using System.Windows;

namespace SteelsCAM.Desktop;

public class PointAnimator : DependencyObject
{
	public static readonly DependencyProperty NewPointProperty = DependencyProperty.Register("NewPoint", typeof(Point), typeof(PointAnimator), new PropertyMetadata(smethod_0));

	public static readonly DependencyProperty PiercingVisibilityProperty = DependencyProperty.Register("PiercingVisibility", typeof(Visibility), typeof(PointAnimator), new PropertyMetadata(Visibility.Collapsed, smethod_2));

	[CompilerGenerated]
	private PropertyChangedCallback propertyChangedCallback_0;

	[CompilerGenerated]
	private PropertyChangedCallback propertyChangedCallback_1;

	public PropertyChangedCallback ChangedCallBack
	{
		[CompilerGenerated]
		get
		{
			return propertyChangedCallback_0;
		}
		[CompilerGenerated]
		set
		{
			propertyChangedCallback_0 = value;
		}
	}

	public Point NewPoint
	{
		get
		{
			return (Point)GetValue(NewPointProperty);
		}
		set
		{
			SetValue(NewPointProperty, value);
		}
	}

	public PropertyChangedCallback PiercingVisibilityChangedCallBack
	{
		[CompilerGenerated]
		get
		{
			return propertyChangedCallback_1;
		}
		[CompilerGenerated]
		set
		{
			propertyChangedCallback_1 = value;
		}
	}

	public Point PiercingVisibility
	{
		get
		{
			return (Point)GetValue(PiercingVisibilityProperty);
		}
		set
		{
			SetValue(PiercingVisibilityProperty, value);
		}
	}

	private static void smethod_0(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		PointAnimator pointAnimator = (PointAnimator)dependencyObject_0;
		if (pointAnimator.ChangedCallBack != null)
		{
			pointAnimator.ChangedCallBack(dependencyObject_0, dependencyPropertyChangedEventArgs_0);
		}
	}

	private static void smethod_1(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		PointAnimator pointAnimator = (PointAnimator)dependencyObject_0;
		if (pointAnimator.PiercingVisibilityChangedCallBack != null)
		{
			pointAnimator.PiercingVisibilityChangedCallBack(dependencyObject_0, dependencyPropertyChangedEventArgs_0);
		}
	}

	private static void smethod_2(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		PointAnimator pointAnimator = (PointAnimator)dependencyObject_0;
		if (pointAnimator.PiercingVisibilityChangedCallBack != null)
		{
			pointAnimator.PiercingVisibilityChangedCallBack(dependencyObject_0, dependencyPropertyChangedEventArgs_0);
		}
	}
}
