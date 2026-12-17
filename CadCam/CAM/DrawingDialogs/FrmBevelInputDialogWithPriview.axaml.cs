using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Scene3D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.Data.Providers;
using SteelsCAM.Localization;
using CompilerGenerated = System.Runtime.CompilerServices.CompilerGeneratedAttribute;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class FrmBevelInputDialogWithPriview : Window
{
	private Configuration configuration_0;

	private bool bool_0;

	private bool bool_1;

	private bool bool_2;

	private bool bool_3;

	private CommonCanvas wpfcommonCanvas_0;

	private Task task_0;

	private readonly DispatcherTimer timer_0 = new() { Interval = TimeSpan.FromMilliseconds(1200) };
	private bool closePending;
	private bool applying;

	private double double_0;

	private double double_1;

	private double double_2;

	private double double_3;

	private double double_4;

	private double double_5;

	private int int_0;



	private List<SceneMesh> list_1;
	[CompilerGenerated]
	private bool bool_5;

	[CompilerGenerated]
	private bool bool_6;

	[CompilerGenerated]
	private BevelOffsetInput bevelOffsetInput_0;

	[CompilerGenerated]
	private CommonEnums.ApplyOperationMode applyOperationMode_0;

	[CompilerGenerated]
	private CommonEnums.SelectionMode selectionMode_0;

	[CompilerGenerated]
	private SceneMaterial material_0;

	public bool IsCancel
	{
		[CompilerGenerated]
		get
		{
			return bool_5;
		}
		[CompilerGenerated]
		set
		{
			bool_5 = value;
		}
	}

	public bool IsInputTaken
	{
		[CompilerGenerated]
		get
		{
			return bool_6;
		}
		[CompilerGenerated]
		set
		{
			bool_6 = value;
		}
	}

	public BevelOffsetInput BevelOffsetInput
	{
		[CompilerGenerated]
		get
		{
			return bevelOffsetInput_0;
		}
		[CompilerGenerated]
		set
		{
			bevelOffsetInput_0 = value;
		}
	}

	public CommonEnums.ApplyOperationMode ApplyOperationMode
	{
		[CompilerGenerated]
		get
		{
			return applyOperationMode_0;
		}
		[CompilerGenerated]
		set
		{
			applyOperationMode_0 = value;
		}
	}

	public CommonEnums.SelectionMode ApplyBehaviour
	{
		[CompilerGenerated]
		get
		{
			return selectionMode_0;
		}
		[CompilerGenerated]
		set
		{
			selectionMode_0 = value;
		}
	}

	private SceneMaterial CurrentMaterial
	{
		[CompilerGenerated]
		get
		{
			return material_0;
		}
		[CompilerGenerated]
		set
		{
			material_0 = value;
		}
	}

	public FrmBevelInputDialogWithPriview()
	{
		InitializeComponent();
		FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
		DialogHelper.ApplyDialogResources(this, "frmbevelinputdialogwithpriview");
		Resources["PreparingPreview"] = LocalizedText.Get("Common.PreparingPreview");
		viewPort.Pose = new ViewportCamera(new(315.4f, -237.3f, 128.3f), new(-315.4f, 237.3f, -113.3f),
			new(-0.2f, 0.2f, 1), FieldOfView: 60);
		viewPort.ShowCameraTarget = true;
		viewPort.RememberInitialPose();
		viewPort.CameraChanged += (_, _) => viewPort.UpdateFrame();
		viewPort.SizeChanged += (_, _) => viewPort.UpdateFrame();
		viewPort.AddDefaultLights();
		foreach (var field in new[] { txtTopAngle, txtTopHeight, txtSideHeight, txtBottomAngle, txtBottomHeight })
			field.AddHandler(TextInputEvent, TextInput, RoutingStrategies.Tunnel);
	}

	public FrmBevelInputDialogWithPriview(CommonCanvas wpfcommonCanvas_1, BevelOffsetInput bevelOffsetInput_1, CAMShapeTool camshapeTool_0, double double_6, List<string> list_2, BevelCuttingSequence bevelCuttingSequence_0)
		: this()
	{
		try
		{
			method_3(wpfcommonCanvas_1, bevelOffsetInput_1, double_6, bevelCuttingSequence_0);
			Preview3DBevelHelper.Initialize3DPreview(wpfcommonCanvas_1, camshapeTool_0, BevelOffsetInput.Mode, double_6, list_2, configuration_0.CuttingOffset);
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void BevelWindow_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (!e.WidthChanged)
			return;

		const double sideBySideWidth = 580;
		bool stacked = e.NewSize.Width < sideBySideWidth;
		bevelLayout.ColumnDefinitions[1].Width = stacked ? new GridLength(0) : new GridLength(300);
		bevelLayout.RowDefinitions[1].Height = stacked ? new GridLength(1.5, GridUnitType.Star) : new GridLength(0);
		Grid.SetRow(bevelForm, stacked ? 1 : 0);
		Grid.SetColumn(bevelForm, stacked ? 0 : 1);
		Grid.SetRow(propertyGrid, stacked ? 0 : 1);
		Grid.SetRow(dimensionDrawing, stacked ? 1 : 0);
	}

	private void WindowBase_Loaded(object sender, EventArgs e)
	{
		try
		{
			method_5(bool_7: false);
			if (configuration_0 == null)
				return;
			method_17();
			viewPort.CoordinateSystemLabelForeground = ((ISolidColorBrush)Resources["ThemeText"]).Color;
			if (BevelOffsetInput != null)
			{
				txtTopAngle.Text = BevelOffsetInput.TopAngle.ToString();
				txtTopHeight.Text = BevelOffsetInput.TopHeight.ToString();
				txtSideHeight.Text = BevelOffsetInput.SideHeight.ToString();
				txtBottomAngle.Text = BevelOffsetInput.BottomAngle.ToString();
				txtBottomHeight.Text = BevelOffsetInput.BottomHeight.ToString();
				ddlMode.SelectedIndex = BevelOffsetInput.Mode;
			}
			txtTopAngle.TextChanging += txtBottomHeight_TextChanged;
			txtTopHeight.TextChanging += txtBottomHeight_TextChanged;
			txtBottomAngle.TextChanging += txtBottomHeight_TextChanged;
			txtBottomHeight.TextChanging += txtBottomHeight_TextChanged;
			if (wpfcommonCanvas_0 != null)
			{
				Configuration configurationSettings = wpfcommonCanvas_0.ConfigurationSettings;
				MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
				string materialName = materialMasterDataProvider.GetMaterialName(configurationSettings.MaterialId);
				MaterialTypeDataProvider materialTypeDataProvider = MaterialTypeDataProvider.GetMaterialTypeDataProvider();
				string materialTypeName = materialTypeDataProvider.GetMaterialTypeName(configurationSettings.MaterialTypeId);
				double num = 0.0;
				MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
				Dictionary<int, double> materialThicknessValue = materialThicknessDataProvider.GetMaterialThicknessValue(configurationSettings.MaterialThicknessId);
				if (materialThicknessValue.Count > 0)
				{
					num = materialThicknessValue.Values.First();
				}
				txtMetarialType.Text = materialName;
				txtAmperage.Text = materialTypeName;
				string empty = string.Empty;
				string empty2 = string.Empty;
				if (configurationSettings.MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
				{
					empty = $"{ConfigMeasurementUnitConverter.MmToInch(configurationSettings.SheetWidth)} {CommonEnums.eMeasurementUnit.INCH}";
					empty2 = $"{ConfigMeasurementUnitConverter.MmToInch(configurationSettings.SheetHeight)} {CommonEnums.eMeasurementUnit.INCH}";
				}
				else
				{
					empty = $"{ConfigMeasurementUnitConverter.InchToMm(configurationSettings.SheetWidth)} {CommonEnums.eMeasurementUnit.MM}";
					empty2 = $"{ConfigMeasurementUnitConverter.InchToMm(configurationSettings.SheetHeight)} {CommonEnums.eMeasurementUnit.MM}";
				}
				_ = $"{configurationSettings.SheetWidth} {CommonEnums.eMeasurementUnit.MM}";
				_ = $"{configurationSettings.SheetHeight} {CommonEnums.eMeasurementUnit.MM}";
				txtSheetSize.Text = $"{configurationSettings.SheetWidth} {configurationSettings.MeasurementUnit.ToString()} X {configurationSettings.SheetHeight} {configurationSettings.MeasurementUnit.ToString() + Environment.NewLine}({empty} X {empty2})";
				string empty3 = string.Empty;
				empty3 = (configurationSettings.MeasurementUnit != CommonEnums.eMeasurementUnit.MM) ? $"{ConfigMeasurementUnitConverter.InchToMm(num)} {CommonEnums.eMeasurementUnit.MM}" : $"{ConfigMeasurementUnitConverter.MmToInch(num)} {CommonEnums.eMeasurementUnit.INCH}";
				txtSheetThicness.Text = $"{num} {configurationSettings.MeasurementUnit} ({empty3})";
			}
			method_10();
			method_11(bool_7: true);
			timer_0.Start();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private async void Window_KeyDown(object sender, KeyEventArgs e)
	{
		switch (e.Key)
		{
		case Key.Escape:
			IsCancel = true;
			Close();
			break;
		case Key.Enter:
			e.Handled = true;
			await Apply();
			break;
		}
	}

	private void btnPreview_Click(object sender, RoutedEventArgs e)
	{
		if (bool_0)
		{
			method_11();
		}
	}

	private async void btnApply_Click(object sender, RoutedEventArgs e) => await Apply();

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		IsCancel = true;
		Close();
	}

	private void tbTopAngle_MouseDown(object sender, PointerPressedEventArgs e)
	{
		method_7(tbTopAngle, txtTopAngle, "Top_Bevel_Angle");
	}

	private void tbTopHeight_MouseDown(object sender, PointerPressedEventArgs e)
	{
		method_7(tbTopHeight, txtTopHeight, "Top_Bevel_Height");
	}

	private void tbSideHeight_MouseDown(object sender, PointerPressedEventArgs e)
	{
		method_7(tbSideHeight, txtSideHeight, "Side_Height");
	}

	private void tbBottomAngle_MouseDown(object sender, PointerPressedEventArgs e)
	{
		method_7(tbBottomAngle, txtBottomAngle, "Bottom_Bevel_Angle");
	}

	private void tbBottomHeight_MouseDown(object sender, PointerPressedEventArgs e)
	{
		method_7(tbBottomHeight, txtBottomHeight, "Bottom_Bevel_Height");
	}

	private void tbMode_MouseDown(object sender, PointerPressedEventArgs e)
	{
		method_7(tbMode, ddlMode, "Bevel_Mode");
	}

	private void BevelInputDialog_Closing(object sender, WindowClosingEventArgs e)
	{
		timer_0.Stop();
		if (task_0 is { IsCompleted: false })
		{
			closePending = true;
			e.Cancel = true;
			return;
		}

		Preview3DBevelHelper.Dispose();
		viewPort.Dispose();
		IsCancel = true;
		txtTopAngle.TextChanging -= txtBottomHeight_TextChanged;
		txtTopHeight.TextChanging -= txtBottomHeight_TextChanged;
		txtBottomAngle.TextChanging -= txtBottomHeight_TextChanged;
		txtBottomHeight.TextChanging -= txtBottomHeight_TextChanged;
	}

	private void txtTopAngle_GotFocus(object sender, RoutedEventArgs e)
	{
		method_8(tbTopAngle, "Top_Bevel_Angle");
	}

	private void txtTopHeight_GotFocus(object sender, RoutedEventArgs e)
	{
		method_8(tbTopHeight, "Top_Bevel_Height");
	}

	private void txtSideHeight_GotFocus(object sender, RoutedEventArgs e)
	{
		method_8(tbSideHeight, "Side_Height");
	}

	private void txtBottomAngle_GotFocus(object sender, RoutedEventArgs e)
	{
		method_8(tbBottomAngle, "Bottom_Bevel_Angle");
	}

	private void txtBottomHeight_GotFocus(object sender, RoutedEventArgs e)
	{
		method_8(tbBottomHeight, "Bottom_Bevel_Height");
	}

	private void ddlMode_GotFocus(object sender, RoutedEventArgs e)
	{
		method_8(tbMode, "Bevel_Mode");
	}

	private void ddlMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ddlMode != null && BevelOffsetInput != null && ddlMode.SelectedIndex >= 0)
		{
			method_5(bool_7: false);
			method_10();
		}
	}

	private new void TextInput(object sender, TextInputEventArgs e)
	{
		var field = (TextBox)sender;
		string text = field.Text ?? string.Empty;
		int start = Math.Min(field.SelectionStart, field.SelectionEnd);
		int length = Math.Abs(field.SelectionEnd - field.SelectionStart);
		e.Handled = !method_2(text.Remove(start, length).Insert(start, e.Text ?? string.Empty));
	}

	private bool method_2(string string_0)
	{
		return double.TryParse(string_0, out _);
	}

	private void method_3(CommonCanvas wpfcommonCanvas_1, BevelOffsetInput bevelOffsetInput_1, double double_6, BevelCuttingSequence bevelCuttingSequence_0)
	{
		bool_0 = true;
		bool_1 = true;
		bool_2 = true;
		IsCancel = false;
		BevelOffsetInput = bevelOffsetInput_1;
		double_0 = double_6;
		wpfcommonCanvas_0 = wpfcommonCanvas_1;
		configuration_0 = wpfcommonCanvas_0.ConfigurationSettings;
		ucBevelCuttingSequence.Configuration = configuration_0;
		if (bevelCuttingSequence_0 == null)
		{
			ucBevelCuttingSequence.CuttingSequence = wpfcommonCanvas_0.CuttingSequence;
		}
		else
		{
			ucBevelCuttingSequence.CuttingSequence = bevelCuttingSequence_0;
		}
		method_21();
	}

	private void method_5(bool bool_7)
	{
		if (btnApply != null)
		{
			btnApply.IsEnabled = bool_7;
		}
	}

	private async Task Apply()
	{
		if (applying || closePending || !btnApply.IsEnabled)
		{
			return;
		}
		if (!method_15())
		{
			method_14();
			return;
		}
		IsCancel = false;
		IsInputTaken = true;
		if (BevelOffsetInput != null)
		{
			BevelOffsetInput.TopAngle = string.IsNullOrEmpty(txtTopAngle.Text?.Trim()) ? 0.0 : txtTopAngle.Text.ConvertToDoubleSafe();
			BevelOffsetInput.TopHeight = string.IsNullOrEmpty(txtTopHeight.Text?.Trim()) ? 0.0 : txtTopHeight.Text.ConvertToDoubleSafe();
			BevelOffsetInput.SideHeight = string.IsNullOrEmpty(txtSideHeight.Text?.Trim()) ? 0.0 : txtSideHeight.Text.ConvertToDoubleSafe();
			BevelOffsetInput.BottomAngle = string.IsNullOrEmpty(txtBottomAngle.Text?.Trim()) ? 0.0 : txtBottomAngle.Text.ConvertToDoubleSafe();
			BevelOffsetInput.BottomHeight = string.IsNullOrEmpty(txtBottomHeight.Text?.Trim()) ? 0.0 : txtBottomHeight.Text.ConvertToDoubleSafe();
			BevelOffsetInput.Mode = ddlMode.SelectedIndex;
		}
		ucBevelCuttingSequence.SaveBevelCuttingSequesnce();
		wpfcommonCanvas_0.CuttingSequence = ucBevelCuttingSequence.CuttingSequence;
		applying = true;
		try
		{
			var dialog = new FrmBevelPartsSelectionDialog(wpfcommonCanvas_0.CurrentCommand, BevelOffsetInput, CommonEnums.ApplyOperationMode.Cancel);
			DialogHelper.FitToWorkingArea(this, dialog);
			await dialog.ShowDialog(this);
			if (!dialog.Applied)
			{
				IsInputTaken = false;
				ApplyOperationMode = CommonEnums.ApplyOperationMode.Cancel;
				return;
			}

			ApplyOperationMode = dialog.ApplyOperationMode;
			ApplyBehaviour = dialog.SelectionBehaviour;
			Close();
		}
		finally
		{
			applying = false;
		}
	}

	private void method_6()
	{
		var background = (IBrush)Resources["ThemeSurface"];
		var foreground = (IBrush)Resources["ThemeText"];
		foreach (var label in new[] { tbTopAngle, tbTopHeight, tbSideHeight, tbBottomAngle, tbBottomHeight, tbMode })
		{
			label.Background = background;
			label.Foreground = foreground;
		}
	}

	private void method_7(TextBlock textBlock_0, Control control_0, string string_0)
	{
		method_6();
		control_0.Focus();
		tbPropertyName.Text = Resources[string_0].ToString();
		textBlock_0.Background = (IBrush)Resources["ThemeSelected"];
		textBlock_0.Foreground = (IBrush)Resources["ThemeText"];
	}

	private void method_8(TextBlock textBlock_0, string string_0)
	{
		method_6();
		tbPropertyName.Text = Resources[string_0].ToString();
		textBlock_0.Background = (IBrush)Resources["ThemeSelected"];
		textBlock_0.Foreground = (IBrush)Resources["ThemeText"];
	}

	private void txtBottomHeight_TextChanged(object sender, TextChangingEventArgs e)
	{
		method_5(bool_7: false);
		if (method_10())
		{
			bool_3 = true;
			method_22();
		}
	}

	private bool method_10()
	{
		if (!bool_0)
		{
			return false;
		}
		if (txtTopAngle != null && txtTopHeight != null && txtSideHeight != null && txtBottomAngle != null && txtBottomHeight != null && ddlMode != null && configuration_0 != null)
		{
			int_0 = ddlMode.SelectedIndex;
			double num = txtTopAngle.Text.ConvertToDoubleSafe();
			double num2 = txtBottomAngle.Text.ConvertToDoubleSafe();
			if (!(num < 0.0) && num <= 45.0)
			{
				if (!(num2 < 0.0) && num2 <= 45.0)
				{
					double_1 = num % 360.0;
					double_4 = num2 % 360.0;
					double num3 = txtTopHeight.Text.ConvertToDoubleSafe();
					double num4 = txtBottomHeight.Text.ConvertToDoubleSafe();
					double num5 = (double_0 - (num3 + num4)).RoundToSystemPrecision();
					if (num5 < 0.0)
					{
						txtTopHeight.Text = double_2.ToString();
						txtBottomHeight.Text = double_5.ToString();
						return false;
					}
					double_2 = num3;
					double_5 = num4;
					double_3 = double_0 - (double_2 + double_5);
					if (txtSideHeight != null)
					{
						txtSideHeight.Text = double_3.RoundToSmallPrecision().ToString();
					}
					return true;
				}
				txtBottomAngle.Text = double_4.ToString();
				return false;
			}
			txtTopAngle.Text = double_1.ToString();
			return false;
		}
		return false;
	}

	private void method_11(bool bool_7 = false)
	{
		if (!closePending && (task_0 == null || task_0.IsCompleted))
			task_0 = method_12(bool_7);
	}

	private async Task method_12(bool bool_7)
	{
		bool_3 = false;
		if (bool_7)
			txtTopAngle.Focus();

		var input = bool_7 ? null : new BevelVGroove
		{
			TopAngle = double_1,
			TopHeight = double_2,
			SideHeight = double_3,
			BottomAngle = double_4,
			BottomHeight = double_5,
			AppliedOn = int_0
		};
		try
		{
			await Task.Run(() => method_13(input));
			if (closePending || bool_3)
				return;

			if (!method_15())
			{
				method_14();
				return;
			}
			if (!await method_16() || closePending)
				return;

			method_18();
			foreach (var item in list_1)
				viewPort.AddMesh(item, CurrentMaterial);
			viewPort.ZoomExtents();
			viewPort.UpdateFrame();
			method_5(bool_7: true);
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		finally
		{
			list_1?.Clear();
			if (closePending)
				Dispatcher.UIThread.Post(Close);
		}
	}

	private void method_13(BevelVGroove input)
	{
		if (input != null)
			Preview3DBevelHelper.GeneratePreviewDataOnDemand(input);
		if (method_15())
			method_19();
	}

	private void method_14()
	{
		string key = Preview3DBevelHelper.IsTopBevelProper
			? "BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"
			: "TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS";
		DialogHelper.ShowMessage(this, CommonFunction.GetUIMessage(key),
			CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
	}

	private bool method_15()
	{
		if (Preview3DBevelHelper.IsTopBevelProper)
		{
			return Preview3DBevelHelper.IsBottomBevelProper;
		}
		return false;
	}

	private async Task<bool> method_16()
	{
		if (!bool_1)
		{
			return bool_2;
		}
		if (Preview3DBevelHelper.ValidAdjacentEdges)
		{
			return true;
		}
		return await ConfirmBevelDistortion();
	}

	private async Task<bool> ConfirmBevelDistortion()
	{
		string message = CommonFunction.GetUIMessage("BEVEL_SHAPE_DISTORT_DUE_TO_SELECTED_BEVEL_EDGES") + " " +
			CommonFunction.GetUIMessage("DO_YOU_WANT_TO_CONTINUE");
		var dialog = new FrmMessageBoxExtended(message, CommonFunction.GetUIMessage("BEVEL"),
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
			CommonFunction.GetUIMessage("DO_NOT_SHOW_THIS_MESSAGE_AGAIN"));
		DialogHelper.ApplyDialogResources(dialog);
		DialogHelper.FitToWorkingArea(this, dialog);
		await dialog.ShowDialog(this);
		bool_2 = dialog.Outcome == CommonEnums.MessageBoxResult.Yes;
		bool_1 = !dialog.IsDoNotShowChecked;
		return bool_2;
	}

	private void method_17()
	{
		CurrentMaterial = new SceneMaterial(SceneMaterial.LinearRgb(Colors.LightPink), default, default, 0);
	}

	private void method_18()
	{
		viewPort.Meshes.Clear();
	}

	private void method_19()
	{
		list_1 = Preview3DBevelHelper.Get3DMeshGeometries();
	}

	private void method_21() => timer_0.Tick += timer_0_Tick;

	private void method_22()
	{
		timer_0.Stop();
		timer_0.Start();
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (bool_3)
			method_11();
	}
}
