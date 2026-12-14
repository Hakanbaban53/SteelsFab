using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SteelsCAM.Appearance;
using SteelsCAM.CadCam.Command;
using WinForms = System.Windows.Forms;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmDeleteBevelInputDialog : Window
{
	private readonly bool deleteBevel;

	public bool IsCancel { get; private set; }
	public bool IsInputTaken { get; private set; }
	public BevelOffsetInput BevelOffsetInput { get; }
	public CommonEnums.ApplyOperationMode ApplyOperationMode { get; private set; }

	public FrmDeleteBevelInputDialog() : this(new BevelOffsetInput())
	{
	}

	public FrmDeleteBevelInputDialog(BevelOffsetInput bevelOffsetInput, bool deleteBevel = false)
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "frmdeletebevelinputdialog");
		BevelOffsetInput = bevelOffsetInput;
		this.deleteBevel = deleteBevel;
		method_2();
	}

	private async void btnApply_Click(object sender, RoutedEventArgs e) => await method_1();

	private async Task method_1()
	{
		IsCancel = false;
		IsInputTaken = true;
		if (BevelOffsetInput != null)
		{
			BevelOffsetInput.TopAngle = (string.IsNullOrEmpty(txtTopAngle.Text?.Trim()) ? 0.0 : txtTopAngle.Text.ConvertToDoubleSafe());
			BevelOffsetInput.TopHeight = (string.IsNullOrEmpty(txtTopHeight.Text?.Trim()) ? 0.0 : txtTopHeight.Text.ConvertToDoubleSafe());
			BevelOffsetInput.SideHeight = (string.IsNullOrEmpty(txtSideHeight.Text?.Trim()) ? 0.0 : txtSideHeight.Text.ConvertToDoubleSafe());
			BevelOffsetInput.BottomAngle = (string.IsNullOrEmpty(txtBottomAngle.Text?.Trim()) ? 0.0 : txtBottomAngle.Text.ConvertToDoubleSafe());
			BevelOffsetInput.BottomHeight = (string.IsNullOrEmpty(txtBottomHeight.Text?.Trim()) ? 0.0 : txtBottomHeight.Text.ConvertToDoubleSafe());
			BevelOffsetInput.Mode = ddlMode.SelectedIndex;
			BevelOffsetInput.Type = ddlType.SelectedIndex;
		}
		BevelVGroove bevelVGroove = new BevelVGroove();
		bevelVGroove.TopAngle = BevelOffsetInput.TopAngle % 360.0;
		bevelVGroove.TopHeight = BevelOffsetInput.TopHeight;
		bevelVGroove.SideHeight = BevelOffsetInput.SideHeight;
		bevelVGroove.BottomAngle = BevelOffsetInput.BottomAngle % 360.0;
		bevelVGroove.BottomHeight = BevelOffsetInput.BottomHeight;
		BevelVGroove bevelVGroove2 = bevelVGroove;
		Configuration configuration = Configuration.GetConfiguration();
		double cuttingSpeed = 0.0;
		if (bevelVGroove2.TopAngle > 0.0 && bevelVGroove2.TopHeight > 0.0)
		{
			double kerf = bevelVGroove2.GetKerf(BevelCuttingType.Top, configuration.CuttingOffset, configuration.BevelSetting.CuttingAmperage, configuration.BevelSetting.WorkDistance, configuration, out cuttingSpeed);
			if (kerf < 0.0)
			{
				NativeDialogs.Show(TryGetPlatformHandle().Handle, CommonFunction.GetUIMessage("TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"),
					CommonFunction.GetUIMessage("BEVEL"), WinForms.MessageBoxButtons.OK, WinForms.MessageBoxIcon.Exclamation);
				return;
			}
		}
		if (bevelVGroove2.BottomAngle > 0.0 && bevelVGroove2.BottomHeight > 0.0)
		{
			double kerf2 = bevelVGroove2.GetKerf(BevelCuttingType.Bottom, configuration.CuttingOffset, configuration.BevelSetting.CuttingAmperage, configuration.BevelSetting.WorkDistance, configuration, out cuttingSpeed);
			if (kerf2 < 0.0)
			{
				NativeDialogs.Show(TryGetPlatformHandle().Handle, CommonFunction.GetUIMessage("BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"),
					CommonFunction.GetUIMessage("BEVEL"), WinForms.MessageBoxButtons.OK, WinForms.MessageBoxIcon.Exclamation);
				return;
			}
		}
		DeleteBevelCommand icommand_ = new DeleteBevelCommand();
		FrmBevelPartsSelectionDialog frmBevelPartsSelectionDialog = new FrmBevelPartsSelectionDialog(icommand_, BevelOffsetInput, CommonEnums.ApplyOperationMode.Cancel);
		await frmBevelPartsSelectionDialog.ShowDialog(this);
		if (!frmBevelPartsSelectionDialog.Applied)
		{
			IsInputTaken = false;
			ApplyOperationMode = CommonEnums.ApplyOperationMode.Cancel;
		}
		else
		{
			ApplyOperationMode = frmBevelPartsSelectionDialog.ApplyOperationMode;
			Close();
		}
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		IsCancel = true;
		Close();
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		switch (e.Key)
		{
		case Key.Escape:
			IsCancel = true;
			Close();
			break;
		case Key.Enter:
			e.Handled = true;
			btnApply_Click(this, e);
			break;
		}
	}

	private void WindowBase_Loaded(object sender, EventArgs e)
	{
		if (!deleteBevel)
		{
			method_4(tbTopAngle, txtTopAngle, "Top_Bevel_Angle");
		}
		if (BevelOffsetInput != null)
		{
			txtTopAngle.Text = BevelOffsetInput.TopAngle.ToString();
			txtTopHeight.Text = BevelOffsetInput.TopHeight.ToString();
			txtSideHeight.Text = BevelOffsetInput.SideHeight.ToString();
			txtBottomAngle.Text = BevelOffsetInput.BottomAngle.ToString();
			txtBottomHeight.Text = BevelOffsetInput.BottomHeight.ToString();
			ddlMode.SelectedIndex = BevelOffsetInput.Mode;
			ddlType.SelectedIndex = BevelOffsetInput.Type;
		}
		if (deleteBevel)
			method_4(tbType, ddlType, "Type");
	}

	private void method_2()
	{
		if (!deleteBevel)
		{
			propertyGrid.RowDefinitions[6].Height = new GridLength(0.0);
			tbType.IsVisible = false;
			ddlType.IsVisible = false;
			return;
		}
		for (int row = 0; row < 5; row++)
			propertyGrid.RowDefinitions[row].Height = new GridLength(0.0);
		tbTopAngle.IsVisible = false;
		txtTopAngle.IsVisible = false;
		tbTopHeight.IsVisible = false;
		txtTopHeight.IsVisible = false;
		tbSideHeight.IsVisible = false;
		txtSideHeight.IsVisible = false;
		tbBottomAngle.IsVisible = false;
		txtBottomAngle.IsVisible = false;
		tbBottomHeight.IsVisible = false;
		txtBottomHeight.IsVisible = false;
	}

	private void method_4(TextBlock label, Control control, string resourceName)
	{
		control.Focus();
		method_5(label, resourceName);
	}

	private void method_5(TextBlock selected, string resourceName)
	{
		foreach (var label in new[] { tbTopAngle, tbTopHeight, tbSideHeight, tbBottomAngle, tbBottomHeight, tbMode, tbType })
			label.Classes.Set("property-focused", label == selected);
		tbPropertyName.Text = (string)Resources[resourceName];
	}

	private void tbTopAngle_MouseDown(object sender, PointerPressedEventArgs e)
	{
		if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			method_4(tbTopAngle, txtTopAngle, "Top_Bevel_Angle");
	}

	private void tbTopHeight_MouseDown(object sender, PointerPressedEventArgs e)
	{
		if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			method_4(tbTopHeight, txtTopHeight, "Top_Bevel_Height");
	}

	private void tbSideHeight_MouseDown(object sender, PointerPressedEventArgs e)
	{
		if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			method_4(tbSideHeight, txtSideHeight, "Side_Height");
	}

	private void tbBottomAngle_MouseDown(object sender, PointerPressedEventArgs e)
	{
		if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			method_4(tbBottomAngle, txtBottomAngle, "Bottom_Bevel_Angle");
	}

	private void tbBottomHeight_MouseDown(object sender, PointerPressedEventArgs e)
	{
		if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			method_4(tbBottomHeight, txtBottomHeight, "Bottom_Bevel_Height");
	}

	private void tbMode_MouseDown(object sender, PointerPressedEventArgs e)
	{
		if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			method_4(tbMode, ddlMode, "Bevel_Mode");
	}

	private void BevelInputDialog_Closing(object sender, WindowClosingEventArgs e)
	{
		IsCancel = true;
	}

	private void txtTopAngle_GotFocus(object sender, RoutedEventArgs e)
	{
		method_5(tbTopAngle, "Top_Bevel_Angle");
	}

	private void txtTopHeight_GotFocus(object sender, RoutedEventArgs e)
	{
		method_5(tbTopHeight, "Top_Bevel_Height");
	}

	private void txtSideHeight_GotFocus(object sender, RoutedEventArgs e)
	{
		method_5(tbSideHeight, "Side_Height");
	}

	private void txtBottomAngle_GotFocus(object sender, RoutedEventArgs e)
	{
		method_5(tbBottomAngle, "Bottom_Bevel_Angle");
	}

	private void txtBottomHeight_GotFocus(object sender, RoutedEventArgs e)
	{
		method_5(tbBottomHeight, "Bottom_Bevel_Height");
	}

	private void ddlMode_GotFocus(object sender, RoutedEventArgs e)
	{
		method_5(tbMode, "Bevel_Mode");
	}

	private void ddlType_GotFocus(object sender, RoutedEventArgs e)
	{
		method_5(tbType, "Type");
	}

	private void tbType_MouseDown(object sender, PointerPressedEventArgs e)
	{
		if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			method_4(tbType, ddlType, "Type");
	}
}
