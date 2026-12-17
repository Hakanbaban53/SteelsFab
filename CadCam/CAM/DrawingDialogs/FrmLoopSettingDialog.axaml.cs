using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class FrmLoopSettingDialog : Window
{
	private readonly LoopSetting loopSetting;

	public bool IsOkClicked { get; private set; }

	public FrmLoopSettingDialog() : this(new LoopSetting())
	{
	}

	public FrmLoopSettingDialog(LoopSetting loopSetting)
	{
		InitializeComponent();
		FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
		DialogHelper.ApplyDialogResources(this, "frmloopsettingdialog");
		this.loopSetting = loopSetting;
		txtRadius.Text = loopSetting.Radius.ToString(CultureInfo.CurrentCulture);
		rbtnStrategy1.IsChecked = loopSetting.IsArc;
		rbtnStrategy2.IsChecked = !loopSetting.IsArc;
		txtRadius.AddHandler(TextInputEvent, txtRadius_PreviewTextInput, RoutingStrategies.Tunnel);
	}

	private void WindowBase_Loaded(object sender, EventArgs e) => txtRadius.Focus();

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		if (!double.TryParse(txtRadius.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double radius)
			|| !double.IsFinite(radius) || radius < 0)
		{
			DialogHelper.ReportInvalidNumber(txtRadius);
			return;
		}
		loopSetting.IsArc = rbtnStrategy1.IsChecked == true;
		loopSetting.Radius = radius;
		IsOkClicked = true;
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();

	private void txtRadius_PreviewTextInput(object sender, TextInputEventArgs e)
	{
		if (e.Text is not { Length: > 0 } text)
			return;
		var separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
		foreach (char character in text)
		{
			if (!char.IsDigit(character) && !separator.Contains(character))
			{
				e.Handled = true;
				break;
			}
		}
	}

	private void txtRadius_LostKeyboardFocus(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrEmpty(txtRadius.Text))
			txtRadius.Text = "0";
	}

	private void Radius_TextChanged(object sender, TextChangedEventArgs e) => DialogHelper.ClearInvalidNumber((TextBox)sender);
}
