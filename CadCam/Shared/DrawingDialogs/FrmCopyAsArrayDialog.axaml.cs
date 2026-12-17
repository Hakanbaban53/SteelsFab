using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class FrmCopyAsArrayDialog : Window
{
	private readonly CopyAsArrayByOptionCadInputParam inputParameters;

	public bool IsOkClicked { get; private set; }

	public FrmCopyAsArrayDialog() : this(new CopyAsArrayByOptionCadInputParam())
	{
	}

	public FrmCopyAsArrayDialog(CopyAsArrayByOptionCadInputParam inputParameters)
	{
		InitializeComponent();
		FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
		DialogHelper.ApplyDialogResources(this, "frmcopyasarraydialog");
		this.inputParameters = inputParameters;
		foreach (var field in new[] { txtRowQuantity, txtColumnQuantity, txtPartQuantity,
			txtHorizontalDistance, txtVerticalDistance, txtCenterPointX, txtCenterPointY })
		{
			field.GotFocus += (_, _) => field.SelectAll();
			field.LostFocus += (_, _) =>
			{
				if (string.IsNullOrEmpty(field.Text))
					field.Text = IsQuantity(field) ? "1" : "0";
			};
			field.TextChanged += (_, _) => DialogHelper.ClearInvalidNumber(field);
			field.AddHandler(TextInputEvent, NumericField_TextInput, RoutingStrategies.Tunnel);
		}
	}

	private void btnNo_Click(object sender, RoutedEventArgs e) => Close();

	private void btnYes_Click(object sender, RoutedEventArgs e) => Apply(pickCenter: false);

	private void btnPickCenterPoint_Click(object sender, RoutedEventArgs e) => Apply(pickCenter: true);

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			Close();
		}
	}

	private void WindowBase_Loaded(object sender, EventArgs e)
	{
		radioAsRectangularArray.IsChecked = inputParameters.IsRectangularArray;
		radioAsPolarArray.IsChecked = !inputParameters.IsRectangularArray;
		chkOrientElementsAboutAxis.IsChecked = inputParameters.IsOrientElementsAboutAxis;
		txtRowQuantity.Text = inputParameters.RowPartsQty.ToString();
		txtColumnQuantity.Text = inputParameters.ColumnPartsQty.ToString();
		txtHorizontalDistance.Text = inputParameters.HorizontalDistanceBetweenParts.ToString();
		txtVerticalDistance.Text = inputParameters.VerticalDistanceBetweenParts.ToString();
		txtPartQuantity.Text = inputParameters.PartsQty.ToString();
		txtCenterPointX.Text = inputParameters.CenterPointX.ToString();
		txtCenterPointY.Text = inputParameters.CenterPointY.ToString();
		UpdateFields();
	}

	private void radioAsPolarArray_Click(object sender, RoutedEventArgs e) => UpdateFields();

	private void ArrayDialog_SizeChanged(object sender, SizeChangedEventArgs e) => UpdatePanelLayout(e.NewSize);

	private void UpdatePanelLayout(Size size)
	{
		const double sideBySideWidth = 520;
		const double shortHeight = 340;
		bool shortLayout = size.Width >= sideBySideWidth && size.Height < shortHeight;
		bool compact = size.Width < sideBySideWidth || shortLayout;
		bool rectangular = radioAsRectangularArray.IsChecked == true;
		rectangularPanel.IsVisible = !compact || rectangular;
		polarPanel.IsVisible = !compact || !rectangular;
		rectangularPanel.Classes.Set("short", shortLayout);
		polarPanel.Classes.Set("short", shortLayout);
		Grid.SetColumn(polarPanel, compact ? 0 : 1);
		Grid.SetColumnSpan(rectangularPanel, compact ? 2 : 1);
		Grid.SetColumnSpan(polarPanel, compact ? 2 : 1);
	}

	private void UpdateFields()
	{
		bool rectangular = radioAsRectangularArray.IsChecked == true;
		UpdatePanelLayout(ClientSize);
		txtRowQuantity.IsEnabled = rectangular;
		txtColumnQuantity.IsEnabled = rectangular;
		txtHorizontalDistance.IsEnabled = rectangular;
		txtVerticalDistance.IsEnabled = rectangular;
		txtPartQuantity.IsEnabled = !rectangular;
		txtCenterPointX.IsEnabled = !rectangular;
		txtCenterPointY.IsEnabled = !rectangular;
		btnPickCenterPoint.IsEnabled = !rectangular;
		chkOrientElementsAboutAxis.IsEnabled = !rectangular;
		(rectangular ? txtRowQuantity : txtPartQuantity).Focus();
	}

	private void Apply(bool pickCenter)
	{
		bool rectangular = radioAsRectangularArray.IsChecked == true;
		if (rectangular)
		{
			if (!TryReadQuantity(txtRowQuantity, out int rows)
				|| !TryReadQuantity(txtColumnQuantity, out int columns)
				|| !TryReadNumber(txtHorizontalDistance, out double horizontal)
				|| !TryReadNumber(txtVerticalDistance, out double vertical))
				return;
			inputParameters.RowPartsQty = rows;
			inputParameters.ColumnPartsQty = columns;
			inputParameters.HorizontalDistanceBetweenParts = horizontal;
			inputParameters.VerticalDistanceBetweenParts = vertical;
		}
		else
		{
			if (!TryReadQuantity(txtPartQuantity, out int count)
				|| !TryReadNumber(txtCenterPointX, out double x)
				|| !TryReadNumber(txtCenterPointY, out double y))
				return;
			inputParameters.PartsQty = count;
			inputParameters.CenterPointX = x;
			inputParameters.CenterPointY = y;
		}
		inputParameters.IsRectangularArray = rectangular;
		inputParameters.IsOrientElementsAboutAxis = chkOrientElementsAboutAxis.IsChecked == true;
		inputParameters.IsPcikCenterPoint = pickCenter;
		IsOkClicked = true;
		Close();
	}

	private bool IsQuantity(TextBox field) => field == txtRowQuantity || field == txtColumnQuantity || field == txtPartQuantity;

	private void NumericField_TextInput(object sender, TextInputEventArgs e)
	{
		if (sender is not TextBox field || string.IsNullOrEmpty(e.Text))
			return;
		var text = field.Text ?? string.Empty;
		int first = Math.Min(field.SelectionStart, field.SelectionEnd);
		int length = Math.Abs(field.SelectionStart - field.SelectionEnd);
		var candidate = text.Remove(first, length).Insert(first, e.Text);
		if (IsQuantity(field))
		{
			e.Handled = !int.TryParse(candidate, out int count) || count <= 0;
			return;
		}
		var symbols = CultureInfo.CurrentCulture.NumberFormat;
		e.Handled = candidate != symbols.NegativeSign && candidate != symbols.NumberDecimalSeparator
			&& candidate != symbols.NegativeSign + symbols.NumberDecimalSeparator
			&& (!double.TryParse(candidate, out double value) || !double.IsFinite(value));
	}

	private static bool TryReadQuantity(TextBox field, out int value)
	{
		if (int.TryParse(field.Text, out value) && value > 0)
			return true;
		DialogHelper.ReportInvalidNumber(field);
		return false;
	}

	private static bool TryReadNumber(TextBox field, out double value)
	{
		if (double.TryParse(field.Text, out value) && double.IsFinite(value))
			return true;
		DialogHelper.ReportInvalidNumber(field);
		return false;
	}
}
