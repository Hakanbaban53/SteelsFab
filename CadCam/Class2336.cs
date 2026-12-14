using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;

public class Class2336 : ContentPresenter
{
	private ContentSizeChangedHandler contentSizeChangedHandler_0;

	private Size size_0;

	public Size Size_0
	{
		get
		{
			return size_0;
		}
		set
		{
			if (!(value == size_0))
			{
				size_0 = value;
				if (contentSizeChangedHandler_0 != null)
				{
					contentSizeChangedHandler_0(this, size_0);
				}
			}
		}
	}

	[SpecialName]
	public void method_0(ContentSizeChangedHandler contentSizeChangedHandler_1)
	{
		ContentSizeChangedHandler contentSizeChangedHandler = contentSizeChangedHandler_0;
		ContentSizeChangedHandler contentSizeChangedHandler2;
		do
		{
			contentSizeChangedHandler2 = contentSizeChangedHandler;
			ContentSizeChangedHandler value = (ContentSizeChangedHandler)Delegate.Combine(contentSizeChangedHandler2, contentSizeChangedHandler_1);
			contentSizeChangedHandler = Interlocked.CompareExchange(ref contentSizeChangedHandler_0, value, contentSizeChangedHandler2);
		}
		while ((object)contentSizeChangedHandler != contentSizeChangedHandler2);
	}

	[SpecialName]
	public void method_1(ContentSizeChangedHandler contentSizeChangedHandler_1)
	{
		ContentSizeChangedHandler contentSizeChangedHandler = contentSizeChangedHandler_0;
		ContentSizeChangedHandler contentSizeChangedHandler2;
		do
		{
			contentSizeChangedHandler2 = contentSizeChangedHandler;
			ContentSizeChangedHandler value = (ContentSizeChangedHandler)Delegate.Remove(contentSizeChangedHandler2, contentSizeChangedHandler_1);
			contentSizeChangedHandler = Interlocked.CompareExchange(ref contentSizeChangedHandler_0, value, contentSizeChangedHandler2);
		}
		while ((object)contentSizeChangedHandler != contentSizeChangedHandler2);
	}

	protected override Size MeasureOverride(Size constraint)
	{
		base.MeasureOverride(new Size(double.PositiveInfinity, double.PositiveInfinity));
		int num = 1000000000;
		double width = (double.IsInfinity(constraint.Width) ? ((double)num) : constraint.Width);
		double height = (double.IsInfinity(constraint.Height) ? ((double)num) : constraint.Height);
		return new Size(width, height);
	}

	protected override Size ArrangeOverride(Size arrangeBounds)
	{
		UIElement uIElement = ((VisualChildrenCount > 0) ? (VisualTreeHelper.GetChild(this, 0) as UIElement) : null);
		if (uIElement == null)
		{
			return arrangeBounds;
		}
		Size_0 = uIElement.DesiredSize;
		uIElement.Arrange(new Rect(uIElement.DesiredSize));
		return arrangeBounds;
	}
}
