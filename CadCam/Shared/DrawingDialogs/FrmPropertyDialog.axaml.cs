using System;
using Avalonia.Controls;
using Avalonia.Input;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class FrmPropertyDialog : Window
{
	private readonly UcDrawingPropertyInputControlBase input;

	public FrmPropertyDialog()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this);
		Title = LocalizedText.Get("Common.Properties");
	}

	public FrmPropertyDialog(UcDrawingPropertyInputControlBase input) : this()
	{
		this.input = input;
	}

	internal bool Accepted { get; private set; }

	internal void Accept()
	{
		Accepted = true;
		Close();
	}

	private void Window_Loaded(object sender, EventArgs e)
	{
		inputHost.Content = input;
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
			Close();
	}
}
