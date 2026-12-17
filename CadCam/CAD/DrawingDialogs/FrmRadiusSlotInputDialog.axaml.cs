using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsCAM.CadCam.Command;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class FrmRadiusSlotInputDialog : Window
{
	private readonly RadiusSlotParameter radiusSlotParameter;
	public bool IsAccepted { get; private set; }

	public FrmRadiusSlotInputDialog()
	{
		InitializeComponent();
		FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
		DialogHelper.ApplyDialogResources(this, "frmradiusslotinputdialog");
	}

	public FrmRadiusSlotInputDialog(RadiusSlotParameter radiusSlotParameter) : this()
	{
		this.radiusSlotParameter = radiusSlotParameter;
		DataContext = radiusSlotParameter;
	}

	private void WindowBase_Loaded(object sender, EventArgs e) => txtOuterRadius.Focus();

	private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (!e.WidthChanged)
			return;

		bool compact = e.NewSize.Width < 650;
		slotLayout.ColumnDefinitions[1].Width = compact ? new GridLength(0) : GridLength.Auto;
		slotLayout.RowDefinitions[1].Height = compact ? GridLength.Auto : new GridLength(0);
		slotLayout.ColumnSpacing = compact ? 0 : 12;
		slotLayout.RowSpacing = compact ? 10 : 0;
		Grid.SetColumn(radiusFields, compact ? 0 : 1);
		Grid.SetRow(radiusFields, compact ? 1 : 0);
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			Close();
		}
	}

	private void btnYes_Click(object sender, RoutedEventArgs e)
	{
		if (method_1())
		{
			IsAccepted = true;
			Close();
		}
	}

	private void btnNo_Click(object sender, RoutedEventArgs e) => Close();

	private bool method_1()
	{
		foreach (var field in new[] { txtOuterRadius, txtInnerRadius, txtStartAngle, txtEndAngle })
		{
			if (!field.TryCommit())
			{
				DialogHelper.ReportInvalidNumber(field);
				return false;
			}
		}

		radiusSlotParameter.OuterRadius = txtOuterRadius.Text.ConvertToDoubleSafe();
		radiusSlotParameter.InnerRadius = txtInnerRadius.Text.ConvertToDoubleSafe();
		radiusSlotParameter.StartAngle = txtStartAngle.Text.ConvertToDoubleSafe();
		radiusSlotParameter.EndAngle = txtEndAngle.Text.ConvertToDoubleSafe();
		if (radiusSlotParameter.OuterRadius.EqualsInPrecision4(0.0))
		{
			method_3("OuterRadiusIsZero");
			return false;
		}
		if (radiusSlotParameter.InnerRadius.EqualsInPrecision4(0.0))
		{
			method_3("InnerRadiusIsZero");
			return false;
		}
		if (radiusSlotParameter.OuterRadius.EqualsInPrecision4(radiusSlotParameter.InnerRadius))
		{
			method_3("BothRadiusAreSame");
			return false;
		}
		if (radiusSlotParameter.InnerRadius.GreaterThanInP4(radiusSlotParameter.OuterRadius))
		{
			method_3("InnerRadiusIsMore");
			return false;
		}
		if (method_2(radiusSlotParameter.StartAngle).EqualsInPrecision(method_2(radiusSlotParameter.EndAngle), 1.0))
		{
			method_3("BothAnglesAreSame");
			return false;
		}
		return true;
	}

	private static double method_2(double angle) => (angle + 360.0) % 360.0;

	private void method_3(string resourceName) =>
		DialogHelper.ShowMessage(this, (string)Resources[resourceName],
			CommonFunction.GetUIMessage("INVALID"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
}
