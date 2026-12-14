using System.Windows;
using SteelsCAM.Printing.Views;

namespace SteelsCAM.Printing.ViewModels;

public abstract class AViewModel : DependencyObject, IViewModel
{
	public static readonly DependencyProperty ViewProperty = DependencyProperty.Register("View", typeof(IView), typeof(AViewModel));

	public IView View
	{
		get
		{
			return (IView)GetValue(ViewProperty);
		}
		set
		{
			SetValue(ViewProperty, value);
		}
	}

	protected AViewModel(IView view)
	{
		View = view;
		view.ViewModel = this;
	}
}
