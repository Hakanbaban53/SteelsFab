using System;
using System.Windows;
using System.Windows.Input;
using SteelsCAM.Printing.Controls.WaitScreen;
using SteelsCAM.Printing.Resources;
using SteelsCAM.Printing.ViewModels;

namespace SteelsCAM.Printing.Controls.ProgressDialog;

public class ProgressDialogViewModel : WaitScreenViewModel, IProgressDialogViewModel, IWaitScreenViewModel, IViewModel
{
	private const string ProgressTextFormat = "{0}% Completed";

	public static readonly DependencyProperty DialogTitleProperty = DependencyProperty.Register("DialogTitle", typeof(string), typeof(ProgressDialogViewModel));

	public static readonly DependencyProperty CancelButtonCaptionProperty = DependencyProperty.Register("CancelButtonCaption", typeof(string), typeof(ProgressDialogViewModel), new PropertyMetadata("Cancel"));

	public static readonly DependencyProperty CancelButtonVisibilityProperty = DependencyProperty.Register("CancelButtonVisibility", typeof(Visibility), typeof(ProgressDialogViewModel));

	public static readonly DependencyProperty MaxProgressValueProperty = DependencyProperty.Register("MaxProgressValue", typeof(double), typeof(ProgressDialogViewModel));

	public static readonly DependencyProperty CurrentProgressValueProperty = DependencyProperty.Register("CurrentProgressValue", typeof(double), typeof(ProgressDialogViewModel), new PropertyMetadata(OnPropertyChanged));

	public static readonly DependencyProperty ProgressTextProperty = DependencyProperty.Register("ProgressText", typeof(string), typeof(ProgressDialogViewModel), new UIPropertyMetadata("0% Completed"));

	public string DialogTitle
	{
		get
		{
			return (string)GetValue(DialogTitleProperty);
		}
		set
		{
			SetValue(DialogTitleProperty, value);
		}
	}

	public Visibility CancelButtonVisibility
	{
		get
		{
			return (Visibility)GetValue(CancelButtonVisibilityProperty);
		}
		set
		{
			SetValue(CancelButtonVisibilityProperty, value);
		}
	}

	public ICommand CancelCommand { get; set; }

	public string CancelButtonCaption
	{
		get
		{
			return (string)GetValue(CancelButtonCaptionProperty);
		}
		set
		{
			SetValue(CancelButtonCaptionProperty, value);
		}
	}

	public double MaxProgressValue
	{
		get
		{
			return (double)GetValue(MaxProgressValueProperty);
		}
		set
		{
			SetValue(MaxProgressValueProperty, value);
		}
	}

	public double CurrentProgressValue
	{
		get
		{
			return (double)GetValue(CurrentProgressValueProperty);
		}
		set
		{
			SetValue(CurrentProgressValueProperty, value);
		}
	}

	public string ProgressText
	{
		get
		{
			return (string)GetValue(ProgressTextProperty);
		}
		set
		{
			SetValue(ProgressTextProperty, value);
		}
	}

	public ProgressDialogViewModel(IProgressDialogView view)
		: base(view)
	{
	}

	private static void OnPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		ProgressDialogViewModel progressDialogViewModel = (ProgressDialogViewModel)dependencyObject;
		string name = e.Property.Name;
		if (name != null && name == "CurrentProgressValue")
		{
			progressDialogViewModel.UpdateProgressText();
		}
	}

	private void UpdateProgressText()
	{
		int num = Convert.ToInt32(CurrentProgressValue / MaxProgressValue * 100.0);
		ProgressText = string.Format(SteelsCAM.Localization.LocalizedText.Get("PrintPreview.Progress"), num);
	}

	public void Initialize(ICommand cancelCommand, int maxProgressValue)
	{
		MaxProgressValue = maxProgressValue;
		CurrentProgressValue = 0.0;
		CancelCommand = cancelCommand;
		CancelButtonCaption = StringTable.AbortButtonCaption;
		Message = StringTable.WaitScreenMessage;
	}
}
