using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcReduceNodesInputDialog : PropertyDialogPanel
{
	private bool usesInches;

	public UcReduceNodesInputDialog()
	{
		InitializeComponent();
		LoadText();
	}

	public UcReduceNodesInputDialog(ReduceNodesInputParam input) : this()
	{
		DataContext = input;
	}

	private void ReduceNodes_Loaded(object sender, RoutedEventArgs e)
	{
		usesInches = Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.INCH;
		tbMeasurementUnit.Text = usesInches ? "in" : "mm";
		SetPropertyNameAndDescription(nameof(tbTolerance));
		FocusControl(txtTolerance);
	}

	public override void SetPropertyNameAndDescription(string controlName)
	{
		var resource = controlName switch
		{
			nameof(tbNodesNumber) => "NodesNumberDesc",
			nameof(tbContoursNumber) => "ContoursNymberDesc",
			_ => "ToleranceDesc"
		};
		var hint = (string)Resources[resource];
		txtFieldHint.Text = usesInches
			? hint.Replace("0.1mm", "0.004 in").Replace("0.1MM", "0.004 in").Replace("0.1 mm", "0.004 in").Replace("0,1 mm", "0,004 in")
			: hint;
	}
}
