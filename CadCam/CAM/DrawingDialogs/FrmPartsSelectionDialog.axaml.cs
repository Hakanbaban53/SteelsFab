using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using ApplyMode = SteelsCAM.CadCam.CommonEnums.ApplyOperationMode;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class FrmPartsSelectionDialog : Window
{
	public ApplyMode ApplyOperationMode { get; set; }

	public bool Applied { get; private set; }

	public FrmPartsSelectionDialog() : this(ApplyMode.OnlyCurrentPart)
	{
	}

	public FrmPartsSelectionDialog(ApplyMode mode) : this(mode, showDefaultPreviews: true)
	{
	}

	protected FrmPartsSelectionDialog(ApplyMode mode, bool showDefaultPreviews)
	{
		InitializeComponent();
		AddHandler(KeyDownEvent, Window_KeyDown, RoutingStrategies.Tunnel);
		ApplyOperationMode = mode == ApplyMode.Cancel ? ApplyMode.OnlyCurrentPart : mode;
		if (showDefaultPreviews)
		{
			option1.Child = new PartScopePreview(ApplyMode.OnlyCurrentPart);
			option2.Child = new PartScopePreview(ApplyMode.SamePositionParts);
			option3.Child = new PartScopePreview(ApplyMode.AllIdenticalParts);
		}
	}

	private protected void SetPreviews(BevelScopePreview.Operation operation)
	{
		option1.Child = new BevelScopePreview(operation, ApplyMode.OnlyCurrentPart);
		option2.Child = new BevelScopePreview(operation, ApplyMode.SamePositionParts);
		option3.Child = new BevelScopePreview(operation, ApplyMode.AllIdenticalParts);
	}

	private void WindowBase_Loaded(object sender, EventArgs e)
	{
		var selection = ApplyOperationMode switch
		{
			ApplyMode.SamePositionParts => rbtnApplyForSamePositionParts,
			ApplyMode.AllIdenticalParts => rbtnApplyForAllIdenticalParts,
			_ => rbtnApplyForThisPartOnly,
		};
		selection.IsChecked = true;
		selection.Focus();
	}

	private void rbtnApplyForThisPartOnly_Checked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { IsChecked: true })
			ApplyOperationMode = ApplyMode.OnlyCurrentPart;
	}

	private void rbtnApplyForSamePositionParts_Checked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { IsChecked: true })
			ApplyOperationMode = ApplyMode.SamePositionParts;
	}

	private void rbtnApplyForAllIdenticalParts_Checked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { IsChecked: true })
			ApplyOperationMode = ApplyMode.AllIdenticalParts;
	}

	private void btnApply_Click(object sender, RoutedEventArgs e)
	{
		Applied = true;
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Enter)
		{
			e.Handled = true;
			if (btnCancel.IsKeyboardFocusWithin)
				btnCancel_Click(sender, e);
			else
				btnApply_Click(sender, e);
		}
		else if (e.Key == Key.Escape)
		{
			e.Handled = true;
			btnCancel_Click(sender, e);
		}
	}
}
