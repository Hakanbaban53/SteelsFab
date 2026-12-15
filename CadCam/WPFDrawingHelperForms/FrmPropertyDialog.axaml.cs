using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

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
		if (input != null)
			gridContainer.Children.Add(input);
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
			Close();
	}

	private void Window_PointerPressed(object sender, PointerPressedEventArgs e)
	{
		if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && e.Source is Visual visual &&
			!visual.GetSelfAndVisualAncestors().Any(control => control is ComboBox or TextBox or Button))
			BeginMoveDrag(e);
	}
}
