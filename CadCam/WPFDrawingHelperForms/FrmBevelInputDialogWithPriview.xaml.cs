using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFCustomControlsLib.NumericTextBox;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.Data.Providers;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmBevelInputDialogWithPriview : WindowBase, IComponentConnector
{
	private class Class2421
	{
		[CompilerGenerated]
		private double double_0;

		[CompilerGenerated]
		private double double_1;

		[CompilerGenerated]
		private double double_2;

		[CompilerGenerated]
		private double double_3;

		public double Double_0
		{
			[CompilerGenerated]
			get
			{
				return double_0;
			}
			[CompilerGenerated]
			set
			{
				double_0 = value;
			}
		}

		public double Double_1
		{
			[CompilerGenerated]
			get
			{
				return double_1;
			}
			[CompilerGenerated]
			set
			{
				double_1 = value;
			}
		}

		public double Double_2
		{
			[CompilerGenerated]
			get
			{
				return double_2;
			}
			[CompilerGenerated]
			set
			{
				double_2 = value;
			}
		}

		public double Double_3
		{
			[CompilerGenerated]
			get
			{
				return double_3;
			}
			[CompilerGenerated]
			set
			{
				double_3 = value;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2422
	{
		public FrmBevelInputDialogWithPriview frmBevelInputDialogWithPriview_0;

		public bool bool_0;

		public void method_0(Task task_0)
		{
			if (frmBevelInputDialogWithPriview_0.bool_3)
			{
				bool_0 = false;
				frmBevelInputDialogWithPriview_0.method_12(bool_0);
			}
		}

		public void method_1()
		{
			frmBevelInputDialogWithPriview_0.Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, (Action)(() =>
			{
				if (bool_0)
				{
					frmBevelInputDialogWithPriview_0.txtTopAngle.Focus();
				}
			}));
			frmBevelInputDialogWithPriview_0.bool_3 = false;
			frmBevelInputDialogWithPriview_0.method_13(bool_0);
			frmBevelInputDialogWithPriview_0.Dispatcher.EnsureUIThreadSync(() =>
			{
				if (frmBevelInputDialogWithPriview_0.method_15())
				{
					if (frmBevelInputDialogWithPriview_0.method_16())
					{
						frmBevelInputDialogWithPriview_0.method_18();
						foreach (MeshGeometry3D item in frmBevelInputDialogWithPriview_0.list_1)
						{
							ModelVisual3D value = Preview3DBevelHelper.CreateModelVisual3D(item, frmBevelInputDialogWithPriview_0.CurrentMaterial, frmBevelInputDialogWithPriview_0.CurrentMaterial);
							frmBevelInputDialogWithPriview_0.viewPort.Scene.Add(value);
						}
						frmBevelInputDialogWithPriview_0.viewPort.ZoomExtents();
						frmBevelInputDialogWithPriview_0.method_5(bool_7: true);
					}
				}
				else if (!frmBevelInputDialogWithPriview_0.bool_3)
				{
					frmBevelInputDialogWithPriview_0.method_14();
				}
				if (frmBevelInputDialogWithPriview_0.list_1 != null)
				{
					frmBevelInputDialogWithPriview_0.list_1.Clear();
				}
			});
		}

		public void method_2()
		{
			if (bool_0)
			{
				frmBevelInputDialogWithPriview_0.txtTopAngle.Focus();
			}
		}

		private void method_3()
		{
			if (frmBevelInputDialogWithPriview_0.method_15())
			{
				if (frmBevelInputDialogWithPriview_0.method_16())
				{
					frmBevelInputDialogWithPriview_0.method_18();
					foreach (MeshGeometry3D item in frmBevelInputDialogWithPriview_0.list_1)
					{
						ModelVisual3D value = Preview3DBevelHelper.CreateModelVisual3D(item, frmBevelInputDialogWithPriview_0.CurrentMaterial, frmBevelInputDialogWithPriview_0.CurrentMaterial);
						frmBevelInputDialogWithPriview_0.viewPort.Scene.Add(value);
					}
					frmBevelInputDialogWithPriview_0.viewPort.ZoomExtents();
					frmBevelInputDialogWithPriview_0.method_5(bool_7: true);
				}
			}
			else if (!frmBevelInputDialogWithPriview_0.bool_3)
			{
				frmBevelInputDialogWithPriview_0.method_14();
			}
			if (frmBevelInputDialogWithPriview_0.list_1 != null)
			{
				frmBevelInputDialogWithPriview_0.list_1.Clear();
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2423
	{
		public bool bool_0;

		public FrmBevelInputDialogWithPriview frmBevelInputDialogWithPriview_0;

		public void method_0()
		{
			bool_0 = frmBevelInputDialogWithPriview_0.ConfirmBevelDistortion();
		}
	}

	private Configuration configuration_0;

	private bool bool_0;

	private bool bool_1;

	private bool bool_2;

	private bool bool_3;

	private WPFCommonCanvas wpfcommonCanvas_0;

	private Task task_0;

	private Class2421 class2421_0;

	private Timer timer_0;

	private double double_0;

	private double double_1;

	private double double_2;

	private double double_3;

	private double double_4;

	private double double_5;

	private int int_0;

	private List<Visual3D> list_0;

	private List<MeshGeometry3D> list_1;

	private bool bool_4;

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
	private Material material_0;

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

	public Material CurrentMaterial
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

	public FrmBevelInputDialogWithPriview(WPFCommonCanvas wpfcommonCanvas_1, BevelOffsetInput bevelOffsetInput_1, CAMShapeTool camshapeTool_0, double double_6, List<string> list_2, BevelCuttingSequence bevelCuttingSequence_0)
	{
		try
		{
			InitializeComponent();
			viewPort.AddDefaultLights();
			method_3(wpfcommonCanvas_1, bevelOffsetInput_1, double_6, bevelCuttingSequence_0);
			Preview3DBevelHelper.Initialize3DPreview(wpfcommonCanvas_1, camshapeTool_0, BevelOffsetInput.Mode, double_6, list_2, configuration_0.CuttingOffset);
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_1(List<BevelCuttingType> list_2)
	{
		if (wpfcommonCanvas_0 != null)
		{
			wpfcommonCanvas_0.ConfigurationSettings.BevelSetting.BevelCuttingSequence = list_2;
			ucBevelCuttingSequence.UpdateControl();
			Configuration.Save(wpfcommonCanvas_0.ConfigurationSettings);
			Configuration.ReadAndUpdateLastJobConfig();
		}
	}

	private void WindowBase_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			method_5(bool_7: false);
			method_17();
			method_20();
			if (BevelOffsetInput != null)
			{
				txtTopAngle.Text = BevelOffsetInput.TopAngle.ToString();
				txtTopHeight.Text = BevelOffsetInput.TopHeight.ToString();
				txtSideHeight.Text = BevelOffsetInput.SideHeight.ToString();
				txtBottomAngle.Text = BevelOffsetInput.BottomAngle.ToString();
				txtBottomHeight.Text = BevelOffsetInput.BottomHeight.ToString();
				ddlMode.SelectedIndex = BevelOffsetInput.Mode;
				class2421_0 = new Class2421
				{
					Double_0 = BevelOffsetInput.TopAngle,
					Double_1 = BevelOffsetInput.TopHeight,
					Double_2 = BevelOffsetInput.BottomAngle,
					Double_3 = BevelOffsetInput.BottomHeight
				};
			}
			txtTopAngle.TextChanged += txtBottomHeight_TextChanged;
			txtTopHeight.TextChanged += txtBottomHeight_TextChanged;
			txtBottomAngle.TextChanged += txtBottomHeight_TextChanged;
			txtBottomHeight.TextChanged += txtBottomHeight_TextChanged;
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
				empty3 = ((configurationSettings.MeasurementUnit != CommonEnums.eMeasurementUnit.MM) ? $"{ConfigMeasurementUnitConverter.InchToMm(num)} {CommonEnums.eMeasurementUnit.MM}" : $"{ConfigMeasurementUnitConverter.MmToInch(num)} {CommonEnums.eMeasurementUnit.INCH}");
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

	private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		switch (e.Key)
		{
		case Key.Escape:
			IsCancel = true;
			Close();
			break;
		case Key.Return:
			e.Handled = true;
			Apply();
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

	private void btnApply_Click(object sender, RoutedEventArgs e)
	{
		Apply();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		IsCancel = true;
		Close();
	}

	private void tbTopAngle_MouseDown(object sender, MouseButtonEventArgs e)
	{
		method_7(tbTopAngle, txtTopAngle, "Top_Bevel_Angle");
	}

	private void tbTopHeight_MouseDown(object sender, MouseButtonEventArgs e)
	{
		method_7(tbTopHeight, txtTopHeight, "Top_Bevel_Height");
	}

	private void tbSideHeight_MouseDown(object sender, MouseButtonEventArgs e)
	{
		method_7(tbSideHeight, txtSideHeight, "Side_Height");
	}

	private void tbBottomAngle_MouseDown(object sender, MouseButtonEventArgs e)
	{
		method_7(tbBottomAngle, txtBottomAngle, "Bottom_Bevel_Angle");
	}

	private void tbBottomHeight_MouseDown(object sender, MouseButtonEventArgs e)
	{
		method_7(tbBottomHeight, txtBottomHeight, "Bottom_Bevel_Height");
	}

	private void tbMode_MouseDown(object sender, MouseButtonEventArgs e)
	{
		method_7(tbMode, ddlMode, "Bevel_Mode");
	}

	private void BevelInputDialog_Closing(object sender, CancelEventArgs e)
	{
		wpfcommonCanvas_0 = null;
		Preview3DBevelHelper.Dispose();
		IsCancel = true;
		if (busyIndicator != null)
		{
			busyIndicator.Dispose();
			busyIndicator = null;
		}
		if (task_0 != null)
		{
			if (task_0.Status == TaskStatus.RanToCompletion || task_0.Status == TaskStatus.Faulted || task_0.Status == TaskStatus.Canceled)
			{
				task_0.Dispose();
			}
			task_0 = null;
		}
		if (timer_0 != null)
		{
			timer_0.Tick -= timer_0_Tick;
			timer_0.Dispose();
			timer_0 = null;
		}
		if (txtTopAngle != null)
		{
			txtTopAngle.TextChanged -= txtBottomHeight_TextChanged;
		}
		if (txtTopHeight != null)
		{
			txtTopHeight.TextChanged -= txtBottomHeight_TextChanged;
		}
		if (txtBottomAngle != null)
		{
			txtBottomAngle.TextChanged -= txtBottomHeight_TextChanged;
		}
		if (txtBottomHeight != null)
		{
			txtBottomHeight.TextChanged -= txtBottomHeight_TextChanged;
		}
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

	private new void TextInput(object sender, TextCompositionEventArgs e)
	{
		NumericTextBox numericTextBox = sender as NumericTextBox;
		string string_ = $"{numericTextBox.Text}{e.Text}";
		e.Handled = !method_2(string_);
	}

	private bool method_2(string string_0)
	{
		double result = -1.0;
		return double.TryParse(string_0, out result);
	}

	private void method_3(WPFCommonCanvas wpfcommonCanvas_1, BevelOffsetInput bevelOffsetInput_1, double double_6, BevelCuttingSequence bevelCuttingSequence_0)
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

	private string method_4(string string_0)
	{
		object obj = FindResource(string_0);
		return obj.ToString();
	}

	private void method_5(bool bool_7)
	{
		if (btnApply != null)
		{
			btnApply.IsEnabled = bool_7;
		}
	}

	private void Apply()
	{
		if (btnApply == null || !btnApply.IsEnabled)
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
			BevelOffsetInput.TopAngle = (string.IsNullOrEmpty(txtTopAngle.Text.Trim()) ? 0.0 : txtTopAngle.Text.ConvertToDoubleSafe());
			BevelOffsetInput.TopHeight = (string.IsNullOrEmpty(txtTopHeight.Text.Trim()) ? 0.0 : txtTopHeight.Text.ConvertToDoubleSafe());
			BevelOffsetInput.SideHeight = (string.IsNullOrEmpty(txtSideHeight.Text.Trim()) ? 0.0 : txtSideHeight.Text.ConvertToDoubleSafe());
			BevelOffsetInput.BottomAngle = (string.IsNullOrEmpty(txtBottomAngle.Text.Trim()) ? 0.0 : txtBottomAngle.Text.ConvertToDoubleSafe());
			BevelOffsetInput.BottomHeight = (string.IsNullOrEmpty(txtBottomHeight.Text.Trim()) ? 0.0 : txtBottomHeight.Text.ConvertToDoubleSafe());
			BevelOffsetInput.Mode = ddlMode.SelectedIndex;
		}
		ucBevelCuttingSequence.SaveBevelCuttingSequesnce();
		wpfcommonCanvas_0.CuttingSequence = ucBevelCuttingSequence.CuttingSequence;
		FrmBevelPartsSelectionDialog frmBevelPartsSelectionDialog = BevelShapeHelper.ShowSelectOperationDialog(wpfcommonCanvas_0.CurrentCommand, BevelOffsetInput, CommonEnums.ApplyOperationMode.Cancel, this);
		if (!frmBevelPartsSelectionDialog.Applied)
		{
			IsInputTaken = false;
			ApplyOperationMode = CommonEnums.ApplyOperationMode.Cancel;
		}
		else
		{
			ApplyOperationMode = frmBevelPartsSelectionDialog.ApplyOperationMode;
			ApplyBehaviour = frmBevelPartsSelectionDialog.SelectionBehaviour;
			Close();
		}
	}

	private void method_6()
	{
		tbTopAngle.Background = (Brush)new BrushConverter().ConvertFrom("#FFFFFF");
		tbTopAngle.Foreground = Brushes.Black;
		tbTopHeight.Background = (Brush)new BrushConverter().ConvertFrom("#FFFFFF");
		tbTopHeight.Foreground = Brushes.Black;
		tbSideHeight.Background = (Brush)new BrushConverter().ConvertFrom("#FFFFFF");
		tbSideHeight.Foreground = Brushes.Black;
		tbBottomAngle.Background = (Brush)new BrushConverter().ConvertFrom("#FFFFFF");
		tbBottomAngle.Foreground = Brushes.Black;
		tbBottomHeight.Background = (Brush)new BrushConverter().ConvertFrom("#FFFFFF");
		tbBottomHeight.Foreground = Brushes.Black;
		tbMode.Background = (Brush)new BrushConverter().ConvertFrom("#FFFFFF");
		tbMode.Foreground = Brushes.Black;
	}

	private void method_7(TextBlock textBlock_0, System.Windows.Controls.Control control_0, string string_0)
	{
		method_6();
		control_0.Focus();
		tbPropertyName.Text = Resources[string_0].ToString();
		textBlock_0.Background = (Brush)new BrushConverter().ConvertFrom("#3699FF");
		textBlock_0.Foreground = Brushes.White;
	}

	private void method_8(TextBlock textBlock_0, string string_0)
	{
		method_6();
		tbPropertyName.Text = Resources[string_0].ToString();
		textBlock_0.Background = (Brush)new BrushConverter().ConvertFrom("#3699FF");
		textBlock_0.Foreground = Brushes.White;
	}

	private void txtBottomHeight_TextChanged(object sender, TextChangedEventArgs e)
	{
		method_5(bool_7: false);
		if (method_10())
		{
			bool_3 = true;
			method_22();
		}
	}

	private void method_9()
	{
		if (txtTopAngle != null && txtBottomAngle != null)
		{
			double num = txtTopAngle.Text.ConvertToDoubleSafe() % 360.0;
			double num2 = txtBottomAngle.Text.ConvertToDoubleSafe() % 360.0;
			if (num < 0.0 || !(num <= 45.0))
			{
				txtTopAngle.Text = double_1.ToString();
				return;
			}
			if (num2 < 0.0 || !(num2 <= 45.0))
			{
				txtBottomAngle.Text = double_4.ToString();
				return;
			}
			double_1 = num;
			double_4 = num2;
		}
		if (txtTopHeight != null && txtBottomHeight != null)
		{
			double num3 = txtTopHeight.Text.ConvertToDoubleSafe();
			double num4 = txtBottomHeight.Text.ConvertToDoubleSafe();
			double num5 = (double_0 - (num3 + num4)).RoundToSystemPrecision();
			if (num5 < 0.0)
			{
				txtTopHeight.Text = double_2.ToString();
				txtBottomHeight.Text = double_5.ToString();
				return;
			}
			double_2 = num3;
			double_5 = num4;
		}
		double_3 = double_0 - (double_2 + double_5);
		if (txtSideHeight != null)
		{
			txtSideHeight.Text = double_3.RoundToSmallPrecision().ToString();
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
		try
		{
			if (task_0 == null || task_0.Status == TaskStatus.RanToCompletion)
			{
				method_12(bool_7);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		finally
		{
			Dispatcher.EnsureUIThreadSync(() =>
			{
				if (busyIndicator.IsBusy)
				{
					busyIndicator.IsBusy = false;
				}
			});
		}
	}

	private void method_12(bool bool_7)
	{
		try
		{
			task_0 = Task.Factory.StartNew(() =>
			{
				Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, (Action)(() =>
				{
					if (bool_7)
					{
						txtTopAngle.Focus();
					}
				}));
				bool_3 = false;
				method_13(bool_7);
				Dispatcher.EnsureUIThreadSync(() =>
				{
					if (method_15())
					{
						if (method_16())
						{
							method_18();
							foreach (MeshGeometry3D item in list_1)
							{
								ModelVisual3D value = Preview3DBevelHelper.CreateModelVisual3D(item, CurrentMaterial, CurrentMaterial);
								viewPort.Scene.Add(value);
							}
							viewPort.ZoomExtents();
							method_5(bool_7: true);
						}
					}
					else if (!bool_3)
					{
						method_14();
					}
					if (list_1 != null)
					{
						list_1.Clear();
					}
				});
			}).ContinueWith((Task task_0) =>
			{
				if (bool_3)
				{
					bool_7 = false;
					method_12(bool_7);
				}
			});
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_13(bool bool_7 = false)
	{
		try
		{
			if (!bool_7)
			{
				BevelVGroove bevelVGroove = new BevelVGroove();
				bevelVGroove.TopAngle = double_1;
				bevelVGroove.TopHeight = double_2;
				bevelVGroove.SideHeight = double_3;
				bevelVGroove.BottomAngle = double_4;
				bevelVGroove.BottomHeight = double_5;
				bevelVGroove.AppliedOn = int_0;
				BevelVGroove ibevel_ = bevelVGroove;
				Preview3DBevelHelper.GeneratePreviewDataOnDemand(ibevel_);
			}
			if (method_15())
			{
				method_19();
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_14()
	{
		if (wpfcommonCanvas_0 != null)
		{
			wpfcommonCanvas_0.ShowBevelErrorMessage(!Preview3DBevelHelper.IsTopBevelProper, this);
		}
	}

	private bool method_15()
	{
		if (Preview3DBevelHelper.IsTopBevelProper)
		{
			return Preview3DBevelHelper.IsBottomBevelProper;
		}
		return false;
	}

	private bool method_16()
	{
		if (!bool_1)
		{
			return bool_2;
		}
		if (Preview3DBevelHelper.ValidAdjacentEdges)
		{
			return true;
		}
		bool confirmed = true;
		Dispatcher.EnsureUIThreadSync(() => confirmed = ConfirmBevelDistortion());
		return confirmed;
	}

	private bool ConfirmBevelDistortion()
	{
		string message = CommonFunction.GetUIMessage("BEVEL_SHAPE_DISTORT_DUE_TO_SELECTED_BEVEL_EDGES") + " " +
			CommonFunction.GetUIMessage("DO_YOU_WANT_TO_CONTINUE");
		bool_2 = Common.ConfirmWithVerification(this, message, CommonFunction.GetUIMessage("BEVEL"),
			CommonFunction.GetUIMessage("DO_NOT_SHOW_THIS_MESSAGE_AGAIN"), out bool doNotShowAgain);
		bool_1 = !doNotShowAgain;
		return bool_2;
	}

	private void method_17()
	{
		DiffuseMaterial currentMaterial = Resources["sheetMaterial"] as DiffuseMaterial;
		CurrentMaterial = currentMaterial;
	}

	private void method_18()
	{
		if (viewPort != null)
		{
			viewPort.Scene.Clear();
		}
		foreach (Visual3D item in list_0)
		{
			viewPort.Scene.Add(item);
		}
	}

	private void method_19()
	{
		list_1 = Preview3DBevelHelper.Get3DMeshGeometries();
	}

	private void method_20()
	{
		list_0 = new List<Visual3D>();
		foreach (Visual3D child in viewPort.Scene)
		{
			list_0.Add(child);
		}
	}

	private void method_21()
	{
		timer_0 = new Timer();
		timer_0.Interval = 1200;
		timer_0.Enabled = true;
		timer_0.Tick -= timer_0_Tick;
		timer_0.Tick += timer_0_Tick;
	}

	private void method_22()
	{
		if (timer_0 != null)
		{
			timer_0.Stop();
			timer_0.Start();
		}
	}

	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (timer_0.Enabled && bool_3)
		{
			method_11();
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_23(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}

	[CompilerGenerated]
	private void method_24()
	{
		if (busyIndicator.IsBusy)
		{
			busyIndicator.IsBusy = false;
		}
	}
}
