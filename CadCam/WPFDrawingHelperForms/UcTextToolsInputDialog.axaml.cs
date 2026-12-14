using System;
using System.Drawing;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using DrawingFontFamily = System.Drawing.FontFamily;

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
		cbTextStyle.ItemsSource = Enum.GetValues<FontStyle>();
		cbFontFamily.ItemsSource = DrawingFontFamily.Families.Select(family => family.Name)
			.Where(name => !string.IsNullOrEmpty(name)).ToArray();
		cbFontFamily.SelectedItem = input.FontFamily?.Name;
		cbFontFamily.SelectionChanged += FontFamily_SelectionChanged;
		DataContext = input;
	}

	private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e) => FocusControl(txtText);

	private void FontFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (cbFontFamily.SelectedItem is string name && name != input.FontFamily?.Name)
			input.FontFamily = new DrawingFontFamily(name);
	}

	private void btnPickLocation_Click(object sender, RoutedEventArgs e)
	{
		input.IsPickLocationPoint = true;
		OnLocationPickEvent?.Invoke();
	}
}
