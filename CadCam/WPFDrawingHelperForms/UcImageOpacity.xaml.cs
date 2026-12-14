using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcImageOpacity : UserControlBase, IComponentConnector
{
	public delegate void ImageOpacitySliderValueChangedDelegate(double double_0);

	public delegate void ApplyResetImageOpacityDelegate(bool bool_0);

	private ImageOpacitySliderValueChangedDelegate imageOpacitySliderValueChangedDelegate_0;

	private ApplyResetImageOpacityDelegate applyResetImageOpacityDelegate_0;

	private bool bool_0;

	public event ImageOpacitySliderValueChangedDelegate HandleImageOpacitySliderValueChanged
	{
		add
		{
			ImageOpacitySliderValueChangedDelegate imageOpacitySliderValueChangedDelegate = imageOpacitySliderValueChangedDelegate_0;
			ImageOpacitySliderValueChangedDelegate imageOpacitySliderValueChangedDelegate2;
			do
			{
				imageOpacitySliderValueChangedDelegate2 = imageOpacitySliderValueChangedDelegate;
				ImageOpacitySliderValueChangedDelegate value2 = (ImageOpacitySliderValueChangedDelegate)Delegate.Combine(imageOpacitySliderValueChangedDelegate2, value);
				imageOpacitySliderValueChangedDelegate = Interlocked.CompareExchange(ref imageOpacitySliderValueChangedDelegate_0, value2, imageOpacitySliderValueChangedDelegate2);
			}
			while ((object)imageOpacitySliderValueChangedDelegate != imageOpacitySliderValueChangedDelegate2);
		}
		remove
		{
			ImageOpacitySliderValueChangedDelegate imageOpacitySliderValueChangedDelegate = imageOpacitySliderValueChangedDelegate_0;
			ImageOpacitySliderValueChangedDelegate imageOpacitySliderValueChangedDelegate2;
			do
			{
				imageOpacitySliderValueChangedDelegate2 = imageOpacitySliderValueChangedDelegate;
				ImageOpacitySliderValueChangedDelegate value2 = (ImageOpacitySliderValueChangedDelegate)Delegate.Remove(imageOpacitySliderValueChangedDelegate2, value);
				imageOpacitySliderValueChangedDelegate = Interlocked.CompareExchange(ref imageOpacitySliderValueChangedDelegate_0, value2, imageOpacitySliderValueChangedDelegate2);
			}
			while ((object)imageOpacitySliderValueChangedDelegate != imageOpacitySliderValueChangedDelegate2);
		}
	}

	public event ApplyResetImageOpacityDelegate HandleApplyResetImageOpacityDelegate
	{
		add
		{
			ApplyResetImageOpacityDelegate applyResetImageOpacityDelegate = applyResetImageOpacityDelegate_0;
			ApplyResetImageOpacityDelegate applyResetImageOpacityDelegate2;
			do
			{
				applyResetImageOpacityDelegate2 = applyResetImageOpacityDelegate;
				ApplyResetImageOpacityDelegate value2 = (ApplyResetImageOpacityDelegate)Delegate.Combine(applyResetImageOpacityDelegate2, value);
				applyResetImageOpacityDelegate = Interlocked.CompareExchange(ref applyResetImageOpacityDelegate_0, value2, applyResetImageOpacityDelegate2);
			}
			while ((object)applyResetImageOpacityDelegate != applyResetImageOpacityDelegate2);
		}
		remove
		{
			ApplyResetImageOpacityDelegate applyResetImageOpacityDelegate = applyResetImageOpacityDelegate_0;
			ApplyResetImageOpacityDelegate applyResetImageOpacityDelegate2;
			do
			{
				applyResetImageOpacityDelegate2 = applyResetImageOpacityDelegate;
				ApplyResetImageOpacityDelegate value2 = (ApplyResetImageOpacityDelegate)Delegate.Remove(applyResetImageOpacityDelegate2, value);
				applyResetImageOpacityDelegate = Interlocked.CompareExchange(ref applyResetImageOpacityDelegate_0, value2, applyResetImageOpacityDelegate2);
			}
			while ((object)applyResetImageOpacityDelegate != applyResetImageOpacityDelegate2);
		}
	}

	public UcImageOpacity()
	{
		InitializeComponent();
	}

	private void method_0(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (btnReset != null)
		{
			btnReset.IsEnabled = true;
		}
		if (imageOpacitySliderValueChangedDelegate_0 != null)
		{
			imageOpacitySliderValueChangedDelegate_0(e.NewValue);
		}
	}

	private void btnApply_Click(object sender, RoutedEventArgs e)
	{
		if (btnReset != null)
		{
			btnReset.IsEnabled = false;
		}
		if (applyResetImageOpacityDelegate_0 != null)
		{
			applyResetImageOpacityDelegate_0(bool_0: true);
		}
	}

	private void btnReset_Click(object sender, RoutedEventArgs e)
	{
		if (btnReset != null)
		{
			btnReset.IsEnabled = false;
		}
		if (applyResetImageOpacityDelegate_0 != null)
		{
			applyResetImageOpacityDelegate_0(bool_0: false);
		}
	}

	public void SetSliderValue(double double_0)
	{
		sliderOpacity.Value = double_0;
		if (btnReset != null)
		{
			btnReset.IsEnabled = false;
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_1(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
