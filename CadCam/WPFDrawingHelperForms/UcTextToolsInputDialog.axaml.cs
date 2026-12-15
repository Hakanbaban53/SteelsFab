using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcTextToolsInputDialog : PropertyDialogPanel
{
	private readonly TextToolInputData input;

	public event Action OnLocationPickEvent;

	public UcTextToolsInputDialog()
	{
		InitializeComponent();
		LoadText();
	}

	public UcTextToolsInputDialog(TextToolInputData input) : this()
	{
		this.input = input;
		cbVectorType.ItemsSource = Enum.GetValues<VectorTextParam.VectorType>();
		cbTextStyle.ItemsSource = Enum.GetValues<CadFontStyle>();
		cbFontFamily.ItemsSource = TextHelper.SystemFontNames(input.FontFamily);
		cbFontFamily.SelectedItem = input.FontFamily;
		cbFontFamily.SelectionChanged += FontFamily_SelectionChanged;
		DataContext = input;
	}

	private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e) => FocusControl(txtText);

	private void FontFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (cbFontFamily.SelectedItem is string name && name != input.FontFamily)
			input.FontFamily = name;
	}

	private void btnPickLocation_Click(object sender, RoutedEventArgs e)
	{
		input.IsPickLocationPoint = true;
		OnLocationPickEvent?.Invoke();
	}
}
