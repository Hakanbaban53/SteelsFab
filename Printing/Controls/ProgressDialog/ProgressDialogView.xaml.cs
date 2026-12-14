using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SteelsCAM.Printing.Controls.WaitScreen;
using SteelsCAM.Printing.ViewModels;
using SteelsCAM.Printing.Views;

namespace SteelsCAM.Printing.Controls.ProgressDialog;

[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
public partial class ProgressDialogView : UserControl, IProgressDialogView, IWaitScreenView, IView, IComponentConnector
{
	private IProgressDialogViewModel _presenter;

	public IViewModel ViewModel
	{
		set
		{
			_presenter = value as IProgressDialogViewModel;
			DataContext = _presenter;
		}
	}

	public ProgressDialogView()
	{
		InitializeComponent();
	}

}
