using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmDetectErrorDialog : Window
{
	private readonly DetectErrorInputParam input;
	private readonly bool usesInches;
	private CommandEnums.ErrorDisplayCommandType commandType;

	public bool IsOkClicked { get; private set; }

	public FrmDetectErrorDialog() : this(new DetectErrorInputParam())
	{
	}

	public FrmDetectErrorDialog(DetectErrorInputParam input)
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "frmdetecterrordialog");
		this.input = input;
		DataContext = input;
		usesInches = Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.INCH;
		tbMeasurementUnit.Text = usesInches ? "in" : "mm";
		txtTolerance.Text = input.Tolerance.ToString(CultureInfo.CurrentCulture);
		txtTolerance.AddHandler(TextInputEvent, Tolerance_TextInput, RoutingStrategies.Tunnel);
	}

	public DetectErrorInputParam GetModifiedData() => input;

	public CommandEnums.ErrorDisplayCommandType GetCommandType() => commandType;

	private void WindowBase_Loaded(object sender, EventArgs e)
	{
		var hint = (string)Resources["ToleranceDesc"];
		txtToleranceHint.Text = usesInches ? hint.Replace("0.1 mm", "0.004 in").Replace("0,1 mm", "0,004 in") : hint;
		txtTolerance.Focus();
		txtTolerance.SelectAll();
	}

	private void btnStartDetecting_Click(object sender, RoutedEventArgs e) => Complete(CommandEnums.ErrorDisplayCommandType.Detect);

	private void btnFixError_Click(object sender, RoutedEventArgs e) => Complete(CommandEnums.ErrorDisplayCommandType.Fix);

	private void btnNo_Click(object sender, RoutedEventArgs e) => Close();

	private void Tolerance_TextChanged(object sender, TextChangedEventArgs e) => DialogHelper.ClearInvalidNumber((TextBox)sender);

	private void Tolerance_LostFocus(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrEmpty(txtTolerance.Text))
			txtTolerance.Text = "1";
	}

	private void Tolerance_TextInput(object sender, TextInputEventArgs e)
	{
		if (string.IsNullOrEmpty(e.Text))
			return;
		var text = txtTolerance.Text ?? string.Empty;
		int start = Math.Min(txtTolerance.SelectionStart, txtTolerance.SelectionEnd);
		int length = Math.Abs(txtTolerance.SelectionStart - txtTolerance.SelectionEnd);
		var candidate = text.Remove(start, length).Insert(start, e.Text);
		var separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
		e.Handled = candidate != separator && (!double.TryParse(candidate, NumberStyles.Float,
			CultureInfo.CurrentCulture, out double value) || !double.IsFinite(value) || value < 0);
	}

	private void Complete(CommandEnums.ErrorDisplayCommandType action)
	{
		if (!double.TryParse(txtTolerance.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double tolerance)
			|| !double.IsFinite(tolerance) || tolerance <= 0)
		{
			DialogHelper.ReportInvalidNumber(txtTolerance);
			return;
		}
		input.Tolerance = tolerance;
		commandType = action;
		IsOkClicked = true;
		Close();
	}
}
