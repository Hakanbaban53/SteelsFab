using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Shapes;
using System.Windows.Threading;
using SteelsCAM.Printing.ViewModels;
using SteelsCAM.Printing.Views;

namespace SteelsCAM.Printing.Controls.WaitScreen;

[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
public partial class SmallWaitScreenView : UserControl, IWaitScreenView, IView, IComponentConnector
{
	public IWaitScreenViewModel WaitScreenViewModel;

	private readonly DispatcherTimer _animationTimer;

	public IViewModel ViewModel
	{
		set
		{
			WaitScreenViewModel = value as IWaitScreenViewModel;
			DataContext = value;
		}
	}

	public SmallWaitScreenView()
	{
		InitializeComponent();
		_animationTimer = new DispatcherTimer(DispatcherPriority.Input, Dispatcher)
		{
			Interval = new TimeSpan(0, 0, 0, 0, 75)
		};
	}

	private void Start()
	{
		_animationTimer.Tick += HandleAnimationTick;
		_animationTimer.Start();
	}

	private void Stop()
	{
		_animationTimer.Stop();
		_animationTimer.Tick -= HandleAnimationTick;
	}

	private void HandleAnimationTick(object sender, EventArgs e)
	{
		SpinnerRotate.Angle = (SpinnerRotate.Angle + 36.0) % 360.0;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		SetPosition(C0, Math.PI, 0.0, Math.PI / 5.0);
		SetPosition(C1, Math.PI, 1.0, Math.PI / 5.0);
		SetPosition(C2, Math.PI, 2.0, Math.PI / 5.0);
		SetPosition(C3, Math.PI, 3.0, Math.PI / 5.0);
		SetPosition(C4, Math.PI, 4.0, Math.PI / 5.0);
		SetPosition(C5, Math.PI, 5.0, Math.PI / 5.0);
		SetPosition(C6, Math.PI, 6.0, Math.PI / 5.0);
		SetPosition(C7, Math.PI, 7.0, Math.PI / 5.0);
		SetPosition(C8, Math.PI, 8.0, Math.PI / 5.0);
	}

	private static void SetPosition(Ellipse ellipse, double offset, double posOffSet, double step)
	{
		ellipse.SetValue(Canvas.LeftProperty, 10.0 + Math.Sin(offset + posOffSet * step) * 10.0);
		ellipse.SetValue(Canvas.TopProperty, 10.0 + Math.Cos(offset + posOffSet * step) * 10.0);
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Stop();
	}

	private void HandleVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if ((bool)e.NewValue)
		{
			Start();
		}
		else
		{
			Stop();
		}
	}

}
