using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using PropertyType = SteelsCAM.CadCam.CommonEnums.PropertyGridUserControlType;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmPropertyGridDialog : Window
{
	private readonly object input;
	private bool accepted;

	public FrmPropertyGridDialog()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "frmpropertygriddialog");
	}

	public FrmPropertyGridDialog(PropertyType type, object input, bool useApplyButton = false) : this()
	{
		this.input = input;
		if (Resources.TryGetResource(type.ToString(), ActualThemeVariant, out var title))
			Title = title as string;

		PropertyDialogPanel panel = type switch
		{
			PropertyType.TextSettings => new UcTextToolsInputDialog((TextToolInputData)input),
			PropertyType.SheetMargins => new UcSheetMarginsInputDialog((SheetMargins)input),
			PropertyType.SheetSize => new UcSheetSizeInputDialog((NewSheetSize)input),
			PropertyType.OffsetCAD => new UcOffsetInputDialog((OffsetShapeCadParam)input),
			PropertyType.SaveNesting => new UcSaveNestingInputDialog((SheetFileName)input),
			PropertyType.RotateWithAngle => new UcRotateByAngleInputDialog((Rotation)input),
			PropertyType.ConnectPartManually => new UcConnectPartInputDialog((ConnectPartCommandHelper)input),
			PropertyType.ReduceNodes => new UcReduceNodesInputDialog((ReduceNodesInputParam)input),
			PropertyType.ConvertToArcs => new UcConvertToArcsInputDialog((ConvertToArcsInputParam)input),
			PropertyType.LeadLength => new UcLeadLengthInputDialog((LeadLengthInputParam)input),
			PropertyType.MoveOrigin => new UcMoveOriginInputDialog((OriginDetails)input),
			PropertyType.Chamfer => new UcChamferInputDialog((DistanceInputParam)input),
			PropertyType.StepLine => new UcStepLineInputDialog((DistanceInputParam)input),
			PropertyType.RoundCorner => new UcRoundedCornerInputDialog((DistanceInputParam)input),
			PropertyType.PipeSheetMargins => new UcPipeMarginInputDialog((SheetMargins)input),
			PropertyType.PipeSheetSize => new UcPipeSizeInputDialog((NewSheetSize)input),
			_ => null
		};
		if (panel is UcTextToolsInputDialog textPanel)
			textPanel.OnLocationPickEvent += Accept;
		controlContainer.Content = panel;
		btnOk.IsVisible = btnOk.IsDefault = !useApplyButton;
		btnApply.IsVisible = btnApply.IsDefault = useApplyButton;
	}

	public bool ShowModal(System.Windows.Window owner = null)
	{
		DialogHelper.ShowAvaloniaDialog(owner, this);
		return accepted;
	}

	public object GetModifiedData() => input;

	internal void SetDescription(string name, string description)
	{
		helpName.Text = name;
		helpDescription.Text = description;
		propertyHelp.IsVisible = !string.IsNullOrEmpty(description);
	}

	internal void Accept()
	{
		foreach (var editor in controlContainer.GetVisualDescendants().OfType<PropertyInputBox>())
		{
			if (editor.IsEffectivelyVisible && editor.IsEffectivelyEnabled && !editor.IsReadOnly && !editor.TryCommit())
			{
				DialogHelper.ReportInvalidNumber(editor);
				return;
			}
		}

		accepted = true;
		Close();
	}

	private void btnApply_Click(object sender, RoutedEventArgs e) => Accept();

	private void btnNo_Click(object sender, RoutedEventArgs e) => Close();

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			Close();
		}
	}
}
