using System;
using System.CodeDom.Compiler;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.Data;
using SteelsCAM.Data.Providers;
using SteelsCAM.Data.Model;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcLeadSettings : UserControlBase, IComponentConnector
{
	private MaterialLeadSettingsDataProvider materialLeadSettingsDataProvider_0;

	private MaterialAlternativeLeadSettingsDataProvider materialAlternativeLeadSettingsDataProvider_0;

	private bool bool_0;

	public static readonly DependencyProperty IsLineArcSelectionVisibleProperty = DependencyProperty.Register("IsLineArcSelectionVisible", typeof(bool), typeof(UcLeadSettings), new UIPropertyMetadata(true));

	private MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingsRow_0;

	private MaterialDataSet.MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow_0;

	internal DataRow GetLeadRow(bool alternative) => alternative ? materialAlternativeLeadSettingsRow_0 : materialLeadSettingsRow_0;

	private bool bool_1;

	[CompilerGenerated]
	private LeadSettings leadSettings_0;

	[CompilerGenerated]
	private LeadSettings leadSettings_1;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private int int_1;

	[CompilerGenerated]
	private int int_2;

	[CompilerGenerated]
	private int int_3;

	public LeadSettings DefaultLeadSettings
	{
		[CompilerGenerated]
		get
		{
			return leadSettings_0;
		}
		[CompilerGenerated]
		set
		{
			leadSettings_0 = value;
		}
	}

	public LeadSettings AlternativeLeadSettings
	{
		[CompilerGenerated]
		get
		{
			return leadSettings_1;
		}
		[CompilerGenerated]
		set
		{
			leadSettings_1 = value;
		}
	}

	public int MaterialThicknessId
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public bool IsUseFromDb
	{
		get
		{
			return bool_0;
		}
		set
		{
			bool_0 = value;
			method_0();
		}
	}

	public int SelectedMachineId
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	public int SelectedMaterialId
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			int_2 = value;
		}
	}

	public int SelectedMaterialTypeId
	{
		[CompilerGenerated]
		get
		{
			return int_3;
		}
		[CompilerGenerated]
		set
		{
			int_3 = value;
		}
	}

	public bool IsLineArcSelectionVisible
	{
		get
		{
			return (bool)GetValue(IsLineArcSelectionVisibleProperty);
		}
		set
		{
			SetValue(IsLineArcSelectionVisibleProperty, value);
		}
	}

	public UcLeadSettings()
	{
		InitializeComponent();
	}

	private void btnRestoreFormulaValues_Click(object sender, RoutedEventArgs e)
	{
		if (RestoreWorkspaceFormulas != null)
		{
			RestoreWorkspaceFormulas();
			return;
		}
		LoadCalculatedLeadValues();
	}

	internal Action RestoreWorkspaceFormulas { get; set; }

	internal void LoadCalculatedLeadValues()
	{
		method_6();
		Configuration configuration = Configuration.GetConfiguration();
		if (LeadStrategyHelper.IsValidConfigurationForInnnerLeadOutZero((SelectedMachineId <= 0) ? configuration.MachineId : SelectedMachineId, (SelectedMaterialId <= 0) ? configuration.MaterialId : SelectedMaterialId, (SelectedMaterialTypeId <= 0) ? configuration.MaterialTypeId : SelectedMaterialTypeId, (MaterialThicknessId <= 0) ? configuration.MaterialThicknessId : MaterialThicknessId))
		{
			txtDefaultInnerLeadOutLineAngle.Text = 0.ToString();
			txtDefaultInnerLeadOutLineLength.Text = 0.ToString();
			txtDefaultInnerLeadOutArcRadius.Text = 0.ToString();
			txtDefaultInnerLeadOutArcLength.Text = 0.ToString();
			txtAlterInnerLeadOutLineAngle.Text = txtDefaultInnerLeadOutLineAngle.Text;
			txtAlterInnerLeadOutLineLength.Text = txtDefaultInnerLeadOutLineLength.Text;
			txtAlterInnerLeadOutArcRadius.Text = txtDefaultInnerLeadOutArcRadius.Text;
			txtAlterInnerLeadOutArcLength.Text = txtDefaultInnerLeadOutArcLength.Text;
		}
	}

	public void Load(LeadSettings leadSettings_2, LeadSettings leadSettings_3, int int_4)
	{
		DefaultLeadSettings = leadSettings_2;
		AlternativeLeadSettings = leadSettings_3;
		MaterialThicknessId = int_4;
		materialLeadSettingsDataProvider_0 = MaterialLeadSettingsDataProvider.GetMaterialLeadSettingsDataProvider();
		materialAlternativeLeadSettingsDataProvider_0 = MaterialAlternativeLeadSettingsDataProvider.GetMaterialAlternativeLeadSettingsDataProvider();
		method_1();
	}

	public void Load(int int_4)
	{
		MaterialThicknessId = int_4;
		materialLeadSettingsDataProvider_0 = MaterialLeadSettingsDataProvider.GetMaterialLeadSettingsDataProvider();
		materialAlternativeLeadSettingsDataProvider_0 = MaterialAlternativeLeadSettingsDataProvider.GetMaterialAlternativeLeadSettingsDataProvider();
		UseLeadSettingFromDatabase();
	}

	public void Load(int int_4, int int_5, int int_6, int int_7)
	{
		MaterialThicknessId = int_7;
		SelectedMachineId = int_4;
		SelectedMaterialId = int_5;
		SelectedMaterialTypeId = int_6;
		materialLeadSettingsDataProvider_0 = MaterialLeadSettingsDataProvider.GetMaterialLeadSettingsDataProvider();
		materialAlternativeLeadSettingsDataProvider_0 = MaterialAlternativeLeadSettingsDataProvider.GetMaterialAlternativeLeadSettingsDataProvider();
		UseLeadSettingFromDatabase();
	}

	public void Save(bool bool_2 = false)
	{
		if (DefaultLeadSettings != null && AlternativeLeadSettings != null)
		{
			LeadSettings leadSettings_ = DefaultLeadSettings.Clone();
			LeadSettings leadSettings_2 = AlternativeLeadSettings.Clone();
			method_2();
			bool flag;
			if (!(flag = method_7(leadSettings_, DefaultLeadSettings)))
			{
				flag = method_7(leadSettings_2, AlternativeLeadSettings);
			}
			if (bool_2 || flag)
			{
				materialLeadSettingsRow_0.IsCalculatedUsingFormulas = true;
				materialAlternativeLeadSettingsRow_0.IsCalculatedUsingFormulas = true;
				method_4();
			}
		}
		else
		{
			materialLeadSettingsRow_0.IsCalculatedUsingFormulas = true;
			materialAlternativeLeadSettingsRow_0.IsCalculatedUsingFormulas = true;
			method_4();
		}
	}

	public bool CheckLeadInLeadOutLength(double double_0)
	{
		bool? isChecked = rbtnDefaultOuterLeadInLine.IsChecked;
		if (isChecked != true || !isChecked.HasValue || !(txtDefaultOuterLeadInLineLength.Text.Trim().ConvertToDoubleSafe() > double_0))
		{
			bool? isChecked2 = rbtnDefaultOuterLeadOutLine.IsChecked;
			if (isChecked2 != true || !isChecked2.HasValue || !(txtDefaultOuterLeadOutLineLength.Text.Trim().ConvertToDoubleSafe() > double_0))
			{
				bool? isChecked3 = rbtnDefaultOuterLeadInArc.IsChecked;
				if (isChecked3 != true || !isChecked3.HasValue || !(txtDefaultOuterLeadInArcLength.Text.Trim().ConvertToDoubleSafe() > double_0))
				{
					bool? isChecked4 = rbtnDefaultOuterLeadOutArc.IsChecked;
					if (isChecked4 != true || !isChecked4.HasValue || !(txtDefaultOuterLeadOutArcLength.Text.Trim().ConvertToDoubleSafe() > double_0))
					{
						bool? isChecked5 = rbtnAlterOuterLeadInLine.IsChecked;
						if (isChecked5 != true || !isChecked5.HasValue || !(txtAlterOuterLeadInLineLength.Text.Trim().ConvertToDoubleSafe() > double_0))
						{
							bool? isChecked6 = rbtnAlterOuterLeadOutLine.IsChecked;
							if (isChecked6 != true || !isChecked6.HasValue || !(txtAlterOuterLeadOutLineLength.Text.Trim().ConvertToDoubleSafe() > double_0))
							{
								bool? isChecked7 = rbtnAlterOuterLeadInArc.IsChecked;
								if (isChecked7 != true || !isChecked7.HasValue || !(txtAlterOuterLeadInArcLength.Text.Trim().ConvertToDoubleSafe() > double_0))
								{
									bool? isChecked8 = rbtnAlterOuterLeadOutArc.IsChecked;
									if (isChecked8 != true || !isChecked8.HasValue || !(txtAlterOuterLeadOutArcLength.Text.Trim().ConvertToDoubleSafe() > double_0))
									{
										return false;
									}
								}
								return true;
							}
						}
						return true;
					}
				}
				return true;
			}
		}
		return true;
	}

	public void UseManualLeadSetting()
	{
		method_1();
	}

	public void UseLeadSettingFromDatabase()
	{
		materialLeadSettingsRow_0 = materialLeadSettingsDataProvider_0.GetMaterialLeadSettingRow(MaterialThicknessId);
		materialAlternativeLeadSettingsRow_0 = materialAlternativeLeadSettingsDataProvider_0.GetMaterialLeadSettingRow(MaterialThicknessId);
		MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingsRow = materialLeadSettingsRow_0;
		if (materialLeadSettingsRow == null)
		{
			return;
		}
		if (!materialLeadSettingsRow.IsCalculatedUsingFormulas)
		{
			method_6();
			return;
		}
		txtDefaultOuterLeadInLineAngle.Text = materialLeadSettingsRow.OuterLeadInLineAngle.ToString();
		txtDefaultOuterLeadInLineLength.Text = materialLeadSettingsRow.OuterLeadInLineLength.ToString();
		txtDefaultOuterLeadInArcRadius.Text = materialLeadSettingsRow.OuterLeadInArcRadius.ToString();
		txtDefaultOuterLeadInArcLength.Text = materialLeadSettingsRow.OuterLeadInArcLength.ToString();
		txtDefaultOuterLeadOutLineAngle.Text = materialLeadSettingsRow.OuterLeadOutLineAngle.ToString();
		txtDefaultOuterLeadOutLineLength.Text = materialLeadSettingsRow.OuterLeadOutLineLength.ToString();
		txtDefaultOuterLeadOutArcRadius.Text = materialLeadSettingsRow.OuterLeadOutArcRadius.ToString();
		txtDefaultOuterLeadOutArcLength.Text = materialLeadSettingsRow.OuterLeadOutArcLength.ToString();
		txtDefaultInnerLeadInLineAngle.Text = materialLeadSettingsRow.InnerLeadInLineAngle.ToString();
		txtDefaultInnerLeadInLineLength.Text = materialLeadSettingsRow.InnerLeadInLineLength.ToString();
		txtDefaultInnerLeadInArcRadius.Text = materialLeadSettingsRow.InnerLeadInArcRadius.ToString();
		txtDefaultInnerLeadInArcLength.Text = materialLeadSettingsRow.InnerLeadInArcLength.ToString();
		txtDefaultInnerLeadOutLineAngle.Text = materialLeadSettingsRow.InnerLeadOutLineAngle.ToString();
		txtDefaultInnerLeadOutLineLength.Text = materialLeadSettingsRow.InnerLeadOutLineLength.ToString();
		txtDefaultInnerLeadOutArcRadius.Text = materialLeadSettingsRow.InnerLeadOutArcRadius.ToString();
		txtDefaultInnerLeadOutArcLength.Text = materialLeadSettingsRow.InnerLeadOutArcLength.ToString();
		MaterialDataSet.MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow = materialAlternativeLeadSettingsRow_0;
		if (materialAlternativeLeadSettingsRow != null && materialAlternativeLeadSettingsRow.IsCalculatedUsingFormulas)
		{
			txtAlterOuterLeadInLineAngle.Text = materialAlternativeLeadSettingsRow.OuterLeadInLineAngle.ToString();
			txtAlterOuterLeadInLineLength.Text = materialAlternativeLeadSettingsRow.OuterLeadInLineLength.ToString();
			txtAlterOuterLeadInArcRadius.Text = materialAlternativeLeadSettingsRow.OuterLeadInArcRadius.ToString();
			txtAlterOuterLeadInArcLength.Text = materialAlternativeLeadSettingsRow.OuterLeadInArcLength.ToString();
			txtAlterOuterLeadOutLineAngle.Text = materialAlternativeLeadSettingsRow.OuterLeadOutLineAngle.ToString();
			txtAlterOuterLeadOutLineLength.Text = materialAlternativeLeadSettingsRow.OuterLeadOutLineLength.ToString();
			txtAlterOuterLeadOutArcRadius.Text = materialAlternativeLeadSettingsRow.OuterLeadOutArcRadius.ToString();
			txtAlterOuterLeadOutArcLength.Text = materialAlternativeLeadSettingsRow.OuterLeadOutArcLength.ToString();
			txtAlterInnerLeadInLineAngle.Text = materialAlternativeLeadSettingsRow.InnerLeadInLineAngle.ToString();
			txtAlterInnerLeadInLineLength.Text = materialAlternativeLeadSettingsRow.InnerLeadInLineLength.ToString();
			txtAlterInnerLeadInArcRadius.Text = materialAlternativeLeadSettingsRow.InnerLeadInArcRadius.ToString();
			txtAlterInnerLeadInArcLength.Text = materialAlternativeLeadSettingsRow.InnerLeadInArcLength.ToString();
			txtAlterInnerLeadOutLineAngle.Text = materialAlternativeLeadSettingsRow.InnerLeadOutLineAngle.ToString();
			txtAlterInnerLeadOutLineLength.Text = materialAlternativeLeadSettingsRow.InnerLeadOutLineLength.ToString();
			txtAlterInnerLeadOutArcRadius.Text = materialAlternativeLeadSettingsRow.InnerLeadOutArcRadius.ToString();
			txtAlterInnerLeadOutArcLength.Text = materialAlternativeLeadSettingsRow.InnerLeadOutArcLength.ToString();
		}
	}

	public void UpdateTextBoxBackground(bool bool_2)
	{
		object obj = (bool_2 ? ColorConverter.ConvertFromString("#A6E3C1") : ColorConverter.ConvertFromString("#FFFFFFFF"));
		SolidColorBrush background = new SolidColorBrush((Color)obj);
		txtDefaultOuterLeadInLineAngle.Background = background;
		txtDefaultOuterLeadInLineLength.Background = background;
		txtDefaultOuterLeadInArcRadius.Background = background;
		txtDefaultOuterLeadInArcLength.Background = background;
		txtDefaultOuterLeadOutLineAngle.Background = background;
		txtDefaultOuterLeadOutLineLength.Background = background;
		txtDefaultOuterLeadOutArcRadius.Background = background;
		txtDefaultOuterLeadOutArcLength.Background = background;
		txtDefaultInnerLeadInLineAngle.Background = background;
		txtDefaultInnerLeadInLineLength.Background = background;
		txtDefaultInnerLeadInArcRadius.Background = background;
		txtDefaultInnerLeadInArcLength.Background = background;
		txtDefaultInnerLeadOutLineAngle.Background = background;
		txtDefaultInnerLeadOutLineLength.Background = background;
		txtDefaultInnerLeadOutArcRadius.Background = background;
		txtDefaultInnerLeadOutArcLength.Background = background;
		txtAlterOuterLeadInLineAngle.Background = background;
		txtAlterOuterLeadInLineLength.Background = background;
		txtAlterOuterLeadInArcRadius.Background = background;
		txtAlterOuterLeadInArcLength.Background = background;
		txtAlterOuterLeadOutLineAngle.Background = background;
		txtAlterOuterLeadOutLineLength.Background = background;
		txtAlterOuterLeadOutArcRadius.Background = background;
		txtAlterOuterLeadOutArcLength.Background = background;
		txtAlterInnerLeadInLineAngle.Background = background;
		txtAlterInnerLeadInLineLength.Background = background;
		txtAlterInnerLeadInArcRadius.Background = background;
		txtAlterInnerLeadInArcLength.Background = background;
		txtAlterInnerLeadOutLineAngle.Background = background;
		txtAlterInnerLeadOutLineLength.Background = background;
		txtAlterInnerLeadOutArcRadius.Background = background;
		txtAlterInnerLeadOutArcLength.Background = background;
	}

	private void method_0()
	{
	}

	private void method_1()
	{
		txtDefaultOuterLeadInLineAngle.Text = DefaultLeadSettings.OuterLeadInAngle.ToString();
		txtDefaultOuterLeadInLineLength.Text = DefaultLeadSettings.OuterLeadInLength.ToString();
		txtDefaultOuterLeadInArcRadius.Text = DefaultLeadSettings.OuterLeadInArcRadius.ToString();
		txtDefaultOuterLeadInArcLength.Text = DefaultLeadSettings.OuterLeadInArcLength.ToString();
		txtDefaultOuterLeadOutLineAngle.Text = DefaultLeadSettings.OuterLeadOutAngle.ToString();
		txtDefaultOuterLeadOutLineLength.Text = DefaultLeadSettings.OuterLeadOutLength.ToString();
		txtDefaultOuterLeadOutArcRadius.Text = DefaultLeadSettings.OuterLeadOutArcRadius.ToString();
		txtDefaultOuterLeadOutArcLength.Text = DefaultLeadSettings.OuterLeadOutArcLength.ToString();
		txtDefaultInnerLeadInLineAngle.Text = DefaultLeadSettings.InnerLeadInAngle.ToString();
		txtDefaultInnerLeadInLineLength.Text = DefaultLeadSettings.InnerLeadInLength.ToString();
		txtDefaultInnerLeadInArcRadius.Text = DefaultLeadSettings.InnerLeadInArcRadius.ToString();
		txtDefaultInnerLeadInArcLength.Text = DefaultLeadSettings.InnerLeadInArcLength.ToString();
		txtDefaultInnerLeadOutLineAngle.Text = DefaultLeadSettings.InnerLeadOutAngle.ToString();
		txtDefaultInnerLeadOutLineLength.Text = DefaultLeadSettings.InnerLeadOutLength.ToString();
		txtDefaultInnerLeadOutArcRadius.Text = DefaultLeadSettings.InnerLeadOutArcRadius.ToString();
		txtDefaultInnerLeadOutArcLength.Text = DefaultLeadSettings.InnerLeadOutArcLength.ToString();
		txtAlterOuterLeadInLineAngle.Text = AlternativeLeadSettings.OuterLeadInAngle.ToString();
		txtAlterOuterLeadInLineLength.Text = AlternativeLeadSettings.OuterLeadInLength.ToString();
		txtAlterOuterLeadInArcRadius.Text = AlternativeLeadSettings.OuterLeadInArcRadius.ToString();
		txtAlterOuterLeadInArcLength.Text = AlternativeLeadSettings.OuterLeadInArcLength.ToString();
		txtAlterOuterLeadOutLineAngle.Text = AlternativeLeadSettings.OuterLeadOutAngle.ToString();
		txtAlterOuterLeadOutLineLength.Text = AlternativeLeadSettings.OuterLeadOutLength.ToString();
		txtAlterOuterLeadOutArcRadius.Text = AlternativeLeadSettings.OuterLeadOutArcRadius.ToString();
		txtAlterOuterLeadOutArcLength.Text = AlternativeLeadSettings.OuterLeadOutArcLength.ToString();
		txtAlterInnerLeadInLineAngle.Text = AlternativeLeadSettings.InnerLeadInAngle.ToString();
		txtAlterInnerLeadInLineLength.Text = AlternativeLeadSettings.InnerLeadInLength.ToString();
		txtAlterInnerLeadInArcRadius.Text = AlternativeLeadSettings.InnerLeadInArcRadius.ToString();
		txtAlterInnerLeadInArcLength.Text = AlternativeLeadSettings.InnerLeadInArcLength.ToString();
		txtAlterInnerLeadOutLineAngle.Text = AlternativeLeadSettings.InnerLeadOutAngle.ToString();
		txtAlterInnerLeadOutLineLength.Text = AlternativeLeadSettings.InnerLeadOutLength.ToString();
		txtAlterInnerLeadOutArcRadius.Text = AlternativeLeadSettings.InnerLeadOutArcRadius.ToString();
		txtAlterInnerLeadOutArcLength.Text = AlternativeLeadSettings.InnerLeadOutArcLength.ToString();
		rbtnDefaultOuterLeadInLine.IsChecked = !DefaultLeadSettings.IsOuterLeadInAsArcSelected;
		rbtnDefaultOuterLeadInArc.IsChecked = DefaultLeadSettings.IsOuterLeadInAsArcSelected;
		rbtnDefaultOuterLeadOutLine.IsChecked = !DefaultLeadSettings.IsOuterLeadOutAsArcSelected;
		rbtnDefaultOuterLeadOutArc.IsChecked = DefaultLeadSettings.IsOuterLeadOutAsArcSelected;
		rbtnDefaultInnerLeadInLine.IsChecked = !DefaultLeadSettings.IsInnerLeadInAsArcSelected;
		rbtnDefaultInnerLeadInArc.IsChecked = DefaultLeadSettings.IsInnerLeadInAsArcSelected;
		rbtnDefaultInnerLeadOutLine.IsChecked = !DefaultLeadSettings.IsInnerLeadOutAsArcSelected;
		rbtnDefaultInnerLeadOutArc.IsChecked = DefaultLeadSettings.IsInnerLeadOutAsArcSelected;
		rbtnAlterOuterLeadInLine.IsChecked = !AlternativeLeadSettings.IsOuterLeadInAsArcSelected;
		rbtnAlterOuterLeadInArc.IsChecked = AlternativeLeadSettings.IsOuterLeadInAsArcSelected;
		rbtnAlterOuterLeadOutLine.IsChecked = !AlternativeLeadSettings.IsOuterLeadOutAsArcSelected;
		rbtnAlterOuterLeadOutArc.IsChecked = AlternativeLeadSettings.IsOuterLeadOutAsArcSelected;
		rbtnAlterInnerLeadInLine.IsChecked = !AlternativeLeadSettings.IsInnerLeadInAsArcSelected;
		rbtnAlterInnerLeadInArc.IsChecked = AlternativeLeadSettings.IsInnerLeadInAsArcSelected;
		rbtnAlterInnerLeadOutLine.IsChecked = !AlternativeLeadSettings.IsInnerLeadOutAsArcSelected;
		rbtnAlterInnerLeadOutArc.IsChecked = AlternativeLeadSettings.IsInnerLeadOutAsArcSelected;
	}

	private void method_2()
	{
		DefaultLeadSettings.OuterLeadInAngle = Convert.ToDouble(txtDefaultOuterLeadInLineAngle.Text);
		DefaultLeadSettings.OuterLeadInLength = Convert.ToDouble(txtDefaultOuterLeadInLineLength.Text);
		DefaultLeadSettings.OuterLeadInArcRadius = Convert.ToDouble(txtDefaultOuterLeadInArcRadius.Text);
		DefaultLeadSettings.OuterLeadInArcLength = Convert.ToDouble(txtDefaultOuterLeadInArcLength.Text);
		DefaultLeadSettings.OuterLeadOutAngle = Convert.ToDouble(txtDefaultOuterLeadOutLineAngle.Text);
		DefaultLeadSettings.OuterLeadOutLength = Convert.ToDouble(txtDefaultOuterLeadOutLineLength.Text);
		DefaultLeadSettings.OuterLeadOutArcRadius = Convert.ToDouble(txtDefaultOuterLeadOutArcRadius.Text);
		DefaultLeadSettings.OuterLeadOutArcLength = Convert.ToDouble(txtDefaultOuterLeadOutArcLength.Text);
		DefaultLeadSettings.InnerLeadInAngle = Convert.ToDouble(txtDefaultInnerLeadInLineAngle.Text);
		DefaultLeadSettings.InnerLeadInLength = Convert.ToDouble(txtDefaultInnerLeadInLineLength.Text);
		DefaultLeadSettings.InnerLeadInArcRadius = Convert.ToDouble(txtDefaultInnerLeadInArcRadius.Text);
		DefaultLeadSettings.InnerLeadInArcLength = Convert.ToDouble(txtDefaultInnerLeadInArcLength.Text);
		DefaultLeadSettings.InnerLeadOutAngle = Convert.ToDouble(txtDefaultInnerLeadOutLineAngle.Text);
		DefaultLeadSettings.InnerLeadOutLength = Convert.ToDouble(txtDefaultInnerLeadOutLineLength.Text);
		DefaultLeadSettings.InnerLeadOutArcRadius = Convert.ToDouble(txtDefaultInnerLeadOutArcRadius.Text);
		DefaultLeadSettings.InnerLeadOutArcLength = Convert.ToDouble(txtDefaultInnerLeadOutArcLength.Text);
		DefaultLeadSettings.IsInnerLeadInAsArcSelected = Convert.ToBoolean(rbtnDefaultInnerLeadInArc.IsChecked);
		DefaultLeadSettings.IsInnerLeadOutAsArcSelected = Convert.ToBoolean(rbtnDefaultInnerLeadOutArc.IsChecked);
		DefaultLeadSettings.IsOuterLeadInAsArcSelected = Convert.ToBoolean(rbtnDefaultOuterLeadInArc.IsChecked);
		DefaultLeadSettings.IsOuterLeadOutAsArcSelected = Convert.ToBoolean(rbtnDefaultOuterLeadOutArc.IsChecked);
		AlternativeLeadSettings.OuterLeadInAngle = Convert.ToDouble(txtAlterOuterLeadInLineAngle.Text);
		AlternativeLeadSettings.OuterLeadInLength = Convert.ToDouble(txtAlterOuterLeadInLineLength.Text);
		AlternativeLeadSettings.OuterLeadInArcRadius = Convert.ToDouble(txtAlterOuterLeadInArcRadius.Text);
		AlternativeLeadSettings.OuterLeadInArcLength = Convert.ToDouble(txtAlterOuterLeadInArcLength.Text);
		AlternativeLeadSettings.OuterLeadOutAngle = Convert.ToDouble(txtAlterOuterLeadOutLineAngle.Text);
		AlternativeLeadSettings.OuterLeadOutLength = Convert.ToDouble(txtAlterOuterLeadOutLineLength.Text);
		AlternativeLeadSettings.OuterLeadOutArcRadius = Convert.ToDouble(txtAlterOuterLeadOutArcRadius.Text);
		AlternativeLeadSettings.OuterLeadOutArcLength = Convert.ToDouble(txtAlterOuterLeadOutArcLength.Text);
		AlternativeLeadSettings.InnerLeadInAngle = Convert.ToDouble(txtAlterInnerLeadInLineAngle.Text);
		AlternativeLeadSettings.InnerLeadInLength = Convert.ToDouble(txtAlterInnerLeadInLineLength.Text);
		AlternativeLeadSettings.InnerLeadInArcRadius = Convert.ToDouble(txtAlterInnerLeadInArcRadius.Text);
		AlternativeLeadSettings.InnerLeadInArcLength = Convert.ToDouble(txtAlterInnerLeadInArcLength.Text);
		AlternativeLeadSettings.InnerLeadOutAngle = Convert.ToDouble(txtAlterInnerLeadOutLineAngle.Text);
		AlternativeLeadSettings.InnerLeadOutLength = Convert.ToDouble(txtAlterInnerLeadOutLineLength.Text);
		AlternativeLeadSettings.InnerLeadOutArcRadius = Convert.ToDouble(txtAlterInnerLeadOutArcRadius.Text);
		AlternativeLeadSettings.InnerLeadOutArcLength = Convert.ToDouble(txtAlterInnerLeadOutArcLength.Text);
		AlternativeLeadSettings.IsInnerLeadInAsArcSelected = Convert.ToBoolean(rbtnAlterInnerLeadInArc.IsChecked);
		AlternativeLeadSettings.IsInnerLeadOutAsArcSelected = Convert.ToBoolean(rbtnAlterInnerLeadOutArc.IsChecked);
		AlternativeLeadSettings.IsOuterLeadInAsArcSelected = Convert.ToBoolean(rbtnAlterOuterLeadInArc.IsChecked);
		AlternativeLeadSettings.IsOuterLeadOutAsArcSelected = Convert.ToBoolean(rbtnAlterOuterLeadOutArc.IsChecked);
	}

	private void method_3()
	{
		materialLeadSettingsRow_0.OuterLeadInLineAngle = float.Parse(txtDefaultOuterLeadInLineAngle.Text);
		materialLeadSettingsRow_0.OuterLeadInLineLength = float.Parse(txtDefaultOuterLeadInLineLength.Text);
		materialLeadSettingsRow_0.OuterLeadInArcRadius = float.Parse(txtDefaultOuterLeadInArcRadius.Text);
		materialLeadSettingsRow_0.OuterLeadInArcLength = float.Parse(txtDefaultOuterLeadInArcLength.Text);
		materialLeadSettingsRow_0.OuterLeadOutLineAngle = float.Parse(txtDefaultOuterLeadOutLineAngle.Text);
		materialLeadSettingsRow_0.OuterLeadOutLineLength = float.Parse(txtDefaultOuterLeadOutLineLength.Text);
		materialLeadSettingsRow_0.OuterLeadOutArcRadius = float.Parse(txtDefaultOuterLeadOutArcRadius.Text);
		materialLeadSettingsRow_0.OuterLeadOutArcLength = float.Parse(txtDefaultOuterLeadOutArcLength.Text);
		materialLeadSettingsRow_0.InnerLeadInLineAngle = float.Parse(txtDefaultInnerLeadInLineAngle.Text);
		materialLeadSettingsRow_0.InnerLeadInLineLength = float.Parse(txtDefaultInnerLeadInLineLength.Text);
		materialLeadSettingsRow_0.InnerLeadInArcRadius = float.Parse(txtDefaultInnerLeadInArcRadius.Text);
		materialLeadSettingsRow_0.InnerLeadInArcLength = float.Parse(txtDefaultInnerLeadInArcLength.Text);
		materialLeadSettingsRow_0.InnerLeadOutLineAngle = float.Parse(txtDefaultInnerLeadOutLineAngle.Text);
		materialLeadSettingsRow_0.InnerLeadOutLineLength = float.Parse(txtDefaultInnerLeadOutLineLength.Text);
		materialLeadSettingsRow_0.InnerLeadOutArcRadius = float.Parse(txtDefaultInnerLeadOutArcRadius.Text);
		materialLeadSettingsRow_0.InnerLeadOutArcLength = float.Parse(txtDefaultInnerLeadOutArcLength.Text);
		if (materialLeadSettingsRow_0.MaterialThicknessId == -1L)
		{
			materialLeadSettingsRow_0.MaterialThicknessId = MaterialThicknessId;
			materialLeadSettingsDataProvider_0.InsertMaterialLeadSettingsRow(materialLeadSettingsRow_0);
		}
		else
		{
			materialLeadSettingsDataProvider_0.Update();
		}
		materialAlternativeLeadSettingsRow_0.OuterLeadInLineAngle = float.Parse(txtAlterOuterLeadInLineAngle.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadInLineLength = float.Parse(txtAlterOuterLeadInLineLength.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadInArcRadius = float.Parse(txtAlterOuterLeadInArcRadius.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadInArcLength = float.Parse(txtAlterOuterLeadInArcLength.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadOutLineAngle = float.Parse(txtAlterOuterLeadOutLineAngle.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadOutLineLength = float.Parse(txtAlterOuterLeadOutLineLength.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadOutArcRadius = float.Parse(txtAlterOuterLeadOutArcRadius.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadOutArcLength = float.Parse(txtAlterOuterLeadOutArcLength.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadInLineAngle = float.Parse(txtAlterInnerLeadInLineAngle.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadInLineLength = float.Parse(txtAlterInnerLeadInLineLength.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadInArcRadius = float.Parse(txtAlterInnerLeadInArcRadius.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadInArcLength = float.Parse(txtAlterInnerLeadInArcLength.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadOutLineAngle = float.Parse(txtAlterInnerLeadOutLineAngle.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadOutLineLength = float.Parse(txtAlterInnerLeadOutLineLength.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadOutArcRadius = float.Parse(txtAlterInnerLeadOutArcRadius.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadOutArcLength = float.Parse(txtAlterInnerLeadOutArcLength.Text);
		if (materialAlternativeLeadSettingsRow_0.MaterialThicknessId == -1L)
		{
			materialAlternativeLeadSettingsRow_0.MaterialThicknessId = MaterialThicknessId;
			materialAlternativeLeadSettingsDataProvider_0.InsertMaterialAlternativeLeadSettingsRow(materialAlternativeLeadSettingsRow_0);
		}
		else
		{
			materialAlternativeLeadSettingsDataProvider_0.Update();
		}
	}

	private void method_4()
	{
		materialLeadSettingsRow_0.OuterLeadInLineAngle = double.Parse(txtDefaultOuterLeadInLineAngle.Text);
		materialLeadSettingsRow_0.OuterLeadInLineLength = double.Parse(txtDefaultOuterLeadInLineLength.Text);
		materialLeadSettingsRow_0.OuterLeadInArcRadius = double.Parse(txtDefaultOuterLeadInArcRadius.Text);
		materialLeadSettingsRow_0.OuterLeadInArcLength = double.Parse(txtDefaultOuterLeadInArcLength.Text);
		materialLeadSettingsRow_0.OuterLeadOutLineAngle = double.Parse(txtDefaultOuterLeadOutLineAngle.Text);
		materialLeadSettingsRow_0.OuterLeadOutLineLength = double.Parse(txtDefaultOuterLeadOutLineLength.Text);
		materialLeadSettingsRow_0.OuterLeadOutArcRadius = double.Parse(txtDefaultOuterLeadOutArcRadius.Text);
		materialLeadSettingsRow_0.OuterLeadOutArcLength = double.Parse(txtDefaultOuterLeadOutArcLength.Text);
		materialLeadSettingsRow_0.InnerLeadInLineAngle = double.Parse(txtDefaultInnerLeadInLineAngle.Text);
		materialLeadSettingsRow_0.InnerLeadInLineLength = double.Parse(txtDefaultInnerLeadInLineLength.Text);
		materialLeadSettingsRow_0.InnerLeadInArcRadius = double.Parse(txtDefaultInnerLeadInArcRadius.Text);
		materialLeadSettingsRow_0.InnerLeadInArcLength = double.Parse(txtDefaultInnerLeadInArcLength.Text);
		materialLeadSettingsRow_0.InnerLeadOutLineAngle = double.Parse(txtDefaultInnerLeadOutLineAngle.Text);
		materialLeadSettingsRow_0.InnerLeadOutLineLength = double.Parse(txtDefaultInnerLeadOutLineLength.Text);
		materialLeadSettingsRow_0.InnerLeadOutArcRadius = double.Parse(txtDefaultInnerLeadOutArcRadius.Text);
		materialLeadSettingsRow_0.InnerLeadOutArcLength = double.Parse(txtDefaultInnerLeadOutArcLength.Text);
		if (materialLeadSettingsRow_0.MaterialThicknessId == -1L)
		{
			materialLeadSettingsRow_0.MaterialThicknessId = MaterialThicknessId;
			if (materialLeadSettingsRow_0.MaterialThicknessId == -1L)
			{
				return;
			}
			materialLeadSettingsDataProvider_0.InsertMaterialLeadSettingsRow(materialLeadSettingsRow_0);
		}
		else
		{
			materialLeadSettingsDataProvider_0.Update();
		}
		materialAlternativeLeadSettingsRow_0.OuterLeadInLineAngle = double.Parse(txtAlterOuterLeadInLineAngle.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadInLineLength = double.Parse(txtAlterOuterLeadInLineLength.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadInArcRadius = double.Parse(txtAlterOuterLeadInArcRadius.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadInArcLength = double.Parse(txtAlterOuterLeadInArcLength.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadOutLineAngle = double.Parse(txtAlterOuterLeadOutLineAngle.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadOutLineLength = double.Parse(txtAlterOuterLeadOutLineLength.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadOutArcRadius = double.Parse(txtAlterOuterLeadOutArcRadius.Text);
		materialAlternativeLeadSettingsRow_0.OuterLeadOutArcLength = double.Parse(txtAlterOuterLeadOutArcLength.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadInLineAngle = double.Parse(txtAlterInnerLeadInLineAngle.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadInLineLength = double.Parse(txtAlterInnerLeadInLineLength.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadInArcRadius = double.Parse(txtAlterInnerLeadInArcRadius.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadInArcLength = double.Parse(txtAlterInnerLeadInArcLength.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadOutLineAngle = double.Parse(txtAlterInnerLeadOutLineAngle.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadOutLineLength = double.Parse(txtAlterInnerLeadOutLineLength.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadOutArcRadius = double.Parse(txtAlterInnerLeadOutArcRadius.Text);
		materialAlternativeLeadSettingsRow_0.InnerLeadOutArcLength = double.Parse(txtAlterInnerLeadOutArcLength.Text);
		if (materialAlternativeLeadSettingsRow_0.MaterialThicknessId == -1L)
		{
			materialAlternativeLeadSettingsRow_0.MaterialThicknessId = MaterialThicknessId;
			materialAlternativeLeadSettingsDataProvider_0.InsertMaterialAlternativeLeadSettingsRow(materialAlternativeLeadSettingsRow_0);
		}
		else
		{
			materialAlternativeLeadSettingsDataProvider_0.Update();
		}
	}

	private void method_5()
	{
		MaterialThickness materialThickness = new MaterialThickness();
		double num = materialThickness.GetOffSetValueforSelectedThicknessId(MaterialThicknessId).ConvertToDouble();
		double double_ = num;
		double double_2 = num;
		Configuration configuration = Configuration.GetConfiguration();
		bool isLaserMachine;
		if (isLaserMachine = configuration.IsLaserMachine)
		{
			double_ = Class208.smethod_2(bool_0: true);
			double_2 = Class208.smethod_2(bool_0: false);
		}
		LeadFormulaOutput leadFormulaOutput = Class208.smethod_3(new Class209(CommonEnums.LeadFormulaType.OnlyLine, double_, 0.0, bool_2: true, configuration.IsLaserMachine));
		if (leadFormulaOutput == null || leadFormulaOutput.LeadIn == null)
		{
			return;
		}
		LeadFormulaOutput leadFormulaOutput2 = Class208.smethod_3(new Class209(CommonEnums.LeadFormulaType.OnlyArc, double_, 0.0, bool_2: true, configuration.IsLaserMachine));
		if (leadFormulaOutput2 == null || leadFormulaOutput2.LeadIn == null)
		{
			return;
		}
		LeadFormulaOutput leadFormulaOutput3 = Class208.smethod_3(new Class209(CommonEnums.LeadFormulaType.OnlyLine, double_2, 0.0, bool_2: false, configuration.IsLaserMachine));
		if (leadFormulaOutput3 == null || leadFormulaOutput3.LeadIn == null)
		{
			return;
		}
		LeadFormulaOutput leadFormulaOutput4 = Class208.smethod_3(new Class209(CommonEnums.LeadFormulaType.OnlyArc, double_2, 0.0, bool_2: false, configuration.IsLaserMachine));
		if (leadFormulaOutput4 == null || leadFormulaOutput4.LeadIn == null)
		{
			return;
		}
		LeadFormulaOutput leadFormulaOutput5 = Class208.smethod_4(new Class209(CommonEnums.LeadFormulaType.OnlyLine, double_, 0.0, bool_2: true, configuration.IsLaserMachine));
		if (leadFormulaOutput5 == null || leadFormulaOutput5.LeadOut == null)
		{
			return;
		}
		LeadFormulaOutput leadFormulaOutput6 = Class208.smethod_4(new Class209(CommonEnums.LeadFormulaType.OnlyArc, double_, 0.0, bool_2: true, configuration.IsLaserMachine));
		if (leadFormulaOutput6 == null || leadFormulaOutput6.LeadOut == null)
		{
			return;
		}
		LeadFormulaOutput leadFormulaOutput7 = Class208.smethod_4(new Class209(CommonEnums.LeadFormulaType.OnlyLine, double_2, 0.0, bool_2: false, configuration.IsLaserMachine));
		if (leadFormulaOutput7 == null || leadFormulaOutput7.LeadOut == null)
		{
			return;
		}
		LeadFormulaOutput leadFormulaOutput8 = Class208.smethod_4(new Class209(CommonEnums.LeadFormulaType.OnlyArc, double_2, 0.0, bool_2: false, configuration.IsLaserMachine));
		if (leadFormulaOutput8 != null && leadFormulaOutput8.LeadOut != null)
		{
			string text = "0";
			int num2 = ((configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 1 : 3);
			txtDefaultOuterLeadInLineAngle.Text = text;
			txtDefaultOuterLeadInLineLength.Text = leadFormulaOutput.LeadIn.Length.Round(num2).ToString();
			txtDefaultOuterLeadInArcRadius.Text = leadFormulaOutput2.LeadIn.Radius.Round(num2).ToString();
			txtDefaultOuterLeadInArcLength.Text = leadFormulaOutput2.LeadIn.Length.Round(num2).ToString();
			txtDefaultOuterLeadOutLineAngle.Text = text;
			txtDefaultOuterLeadOutLineLength.Text = leadFormulaOutput5.LeadOut.Length.Round(num2).ToString();
			txtDefaultOuterLeadOutArcRadius.Text = leadFormulaOutput6.LeadOut.Radius.Round(num2).ToString();
			txtDefaultOuterLeadOutArcLength.Text = leadFormulaOutput6.LeadOut.Length.Round(num2).ToString();
			if (isLaserMachine)
			{
				txtDefaultOuterLeadOutLineLength.Text = text;
				txtDefaultOuterLeadOutArcRadius.Text = text;
				txtDefaultOuterLeadOutArcLength.Text = text;
			}
			txtDefaultInnerLeadInLineAngle.Text = text;
			txtDefaultInnerLeadInLineLength.Text = leadFormulaOutput3.LeadIn.Length.Round(num2).ToString();
			txtDefaultInnerLeadInArcRadius.Text = leadFormulaOutput4.LeadIn.Radius.Round(num2).ToString();
			txtDefaultInnerLeadInArcLength.Text = leadFormulaOutput4.LeadIn.Length.Round(num2).ToString();
			txtDefaultInnerLeadOutLineAngle.Text = text;
			txtDefaultInnerLeadOutLineLength.Text = leadFormulaOutput7.LeadOut.Length.Round(num2).ToString();
			txtDefaultInnerLeadOutArcRadius.Text = leadFormulaOutput8.LeadOut.Radius.Round(num2).ToString();
			txtDefaultInnerLeadOutArcLength.Text = leadFormulaOutput8.LeadOut.Length.Round(num2).ToString();
			if (isLaserMachine)
			{
				txtDefaultInnerLeadOutArcRadius.Text = text;
				txtDefaultInnerLeadOutArcLength.Text = text;
			}
			txtAlterOuterLeadInLineAngle.Text = txtDefaultOuterLeadInLineAngle.Text;
			txtAlterOuterLeadInLineLength.Text = txtDefaultOuterLeadInLineLength.Text;
			txtAlterOuterLeadInArcRadius.Text = txtDefaultOuterLeadInArcRadius.Text;
			txtAlterOuterLeadInArcLength.Text = txtDefaultOuterLeadInArcLength.Text;
			txtAlterOuterLeadOutLineAngle.Text = txtDefaultOuterLeadOutLineAngle.Text;
			txtAlterOuterLeadOutLineLength.Text = txtDefaultOuterLeadOutLineLength.Text;
			txtAlterOuterLeadOutArcRadius.Text = txtDefaultOuterLeadOutArcRadius.Text;
			txtAlterOuterLeadOutArcLength.Text = txtDefaultOuterLeadOutArcLength.Text;
			txtAlterInnerLeadInLineAngle.Text = txtDefaultInnerLeadInLineAngle.Text;
			txtAlterInnerLeadInLineLength.Text = txtDefaultInnerLeadInLineLength.Text;
			txtAlterInnerLeadInArcRadius.Text = txtDefaultInnerLeadInArcRadius.Text;
			txtAlterInnerLeadInArcLength.Text = txtDefaultInnerLeadInArcLength.Text;
			txtAlterInnerLeadOutLineAngle.Text = txtDefaultInnerLeadOutLineAngle.Text;
			txtAlterInnerLeadOutLineLength.Text = txtDefaultInnerLeadOutLineLength.Text;
			txtAlterInnerLeadOutArcRadius.Text = txtDefaultInnerLeadOutArcRadius.Text;
			txtAlterInnerLeadOutArcLength.Text = txtDefaultInnerLeadOutArcLength.Text;
		}
	}

	internal LeadValues ReadLeadFormulaValues()
	{
		Configuration configuration = Configuration.GetConfiguration();
		bool flag = configuration.IsLaserMachine;
		MaterialThickness materialThickness = new MaterialThickness();
		if (MaterialThicknessId >= 0)
		{
			DataSet machineDetailsByMaterialThicknessId = materialThickness.GetMachineDetailsByMaterialThicknessId(MaterialThicknessId);
			if (machineDetailsByMaterialThicknessId != null && machineDetailsByMaterialThicknessId != null && machineDetailsByMaterialThicknessId.Tables.Count > 0 && machineDetailsByMaterialThicknessId.Tables[0].Rows.Count > 0)
			{
				DataRow dataRow = machineDetailsByMaterialThicknessId.Tables[0].Rows[0];
				if (dataRow != null && dataRow.ItemArray.Count() > 0)
				{
					string string_ = Convert.ToString(dataRow.ItemArray[1]);
					flag = CommonConstants.MachineTypes.IsLaserMachine(string_);
				}
			}
		}
		return LeadSettingsHelper.GetLeadSettingsFromFormulas(MaterialThicknessId, flag);
	}

	private void method_6()
	{
		Configuration configuration = Configuration.GetConfiguration();
		LeadValues leadSettingsFromFormulas = ReadLeadFormulaValues();
		if (leadSettingsFromFormulas != null)
		{
			int num = ((configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 1 : 3);
			txtDefaultOuterLeadInLineAngle.Text = leadSettingsFromFormulas.OuterLeadInAngle.Round(num).ToString();
			txtDefaultOuterLeadInLineLength.Text = leadSettingsFromFormulas.OuterLeadInLength.Round(num).ToString();
			txtDefaultOuterLeadInArcRadius.Text = leadSettingsFromFormulas.OuterLeadInArcRadius.Round(num).ToString();
			txtDefaultOuterLeadInArcLength.Text = leadSettingsFromFormulas.OuterLeadInArcLength.Round(num).ToString();
			txtDefaultOuterLeadOutLineAngle.Text = leadSettingsFromFormulas.OuterLeadOutAngle.Round(num).ToString();
			txtDefaultOuterLeadOutLineLength.Text = leadSettingsFromFormulas.OuterLeadOutLength.Round(num).ToString();
			txtDefaultOuterLeadOutArcRadius.Text = leadSettingsFromFormulas.OuterLeadOutArcRadius.Round(num).ToString();
			txtDefaultOuterLeadOutArcLength.Text = leadSettingsFromFormulas.OuterLeadOutArcLength.Round(num).ToString();
			txtDefaultInnerLeadInLineAngle.Text = leadSettingsFromFormulas.InnerLeadInAngle.Round(num).ToString();
			txtDefaultInnerLeadInLineLength.Text = leadSettingsFromFormulas.InnerLeadInLength.Round(num).ToString();
			txtDefaultInnerLeadInArcRadius.Text = leadSettingsFromFormulas.InnerLeadInArcRadius.Round(num).ToString();
			txtDefaultInnerLeadInArcLength.Text = leadSettingsFromFormulas.InnerLeadInArcLength.Round(num).ToString();
			txtDefaultInnerLeadOutLineAngle.Text = leadSettingsFromFormulas.InnerLeadOutAngle.Round(num).ToString();
			txtDefaultInnerLeadOutLineLength.Text = leadSettingsFromFormulas.InnerLeadOutLength.Round(num).ToString();
			txtDefaultInnerLeadOutArcRadius.Text = leadSettingsFromFormulas.InnerLeadOutArcRadius.Round(num).ToString();
			txtDefaultInnerLeadOutArcLength.Text = leadSettingsFromFormulas.InnerLeadOutArcLength.Round(num).ToString();
			txtAlterOuterLeadInLineAngle.Text = txtDefaultOuterLeadInLineAngle.Text;
			txtAlterOuterLeadInLineLength.Text = txtDefaultOuterLeadInLineLength.Text;
			txtAlterOuterLeadInArcRadius.Text = txtDefaultOuterLeadInArcRadius.Text;
			txtAlterOuterLeadInArcLength.Text = txtDefaultOuterLeadInArcLength.Text;
			txtAlterOuterLeadOutLineAngle.Text = txtDefaultOuterLeadOutLineAngle.Text;
			txtAlterOuterLeadOutLineLength.Text = txtDefaultOuterLeadOutLineLength.Text;
			txtAlterOuterLeadOutArcRadius.Text = txtDefaultOuterLeadOutArcRadius.Text;
			txtAlterOuterLeadOutArcLength.Text = txtDefaultOuterLeadOutArcLength.Text;
			txtAlterInnerLeadInLineAngle.Text = txtDefaultInnerLeadInLineAngle.Text;
			txtAlterInnerLeadInLineLength.Text = txtDefaultInnerLeadInLineLength.Text;
			txtAlterInnerLeadInArcRadius.Text = txtDefaultInnerLeadInArcRadius.Text;
			txtAlterInnerLeadInArcLength.Text = txtDefaultInnerLeadInArcLength.Text;
			txtAlterInnerLeadOutLineAngle.Text = txtDefaultInnerLeadOutLineAngle.Text;
			txtAlterInnerLeadOutLineLength.Text = txtDefaultInnerLeadOutLineLength.Text;
			txtAlterInnerLeadOutArcRadius.Text = txtDefaultInnerLeadOutArcRadius.Text;
			txtAlterInnerLeadOutArcLength.Text = txtDefaultInnerLeadOutArcLength.Text;
		}
	}

	private bool method_7(LeadSettings leadSettings_2, LeadSettings leadSettings_3)
	{
		if (leadSettings_2 != null && leadSettings_3 != null)
		{
			if (leadSettings_2.InnerLeadInAngle != leadSettings_3.InnerLeadInAngle)
			{
				return true;
			}
			if (leadSettings_2.InnerLeadInArcLength != leadSettings_3.InnerLeadInArcLength)
			{
				return true;
			}
			if (leadSettings_2.InnerLeadInArcRadius != leadSettings_3.InnerLeadInArcRadius)
			{
				return true;
			}
			if (leadSettings_2.InnerLeadInLength != leadSettings_3.InnerLeadInLength)
			{
				return true;
			}
			if (leadSettings_2.InnerLeadOutAngle != leadSettings_3.InnerLeadOutAngle)
			{
				return true;
			}
			if (leadSettings_2.InnerLeadOutArcLength != leadSettings_3.InnerLeadOutArcLength)
			{
				return true;
			}
			if (leadSettings_2.InnerLeadOutArcRadius != leadSettings_3.InnerLeadOutArcRadius)
			{
				return true;
			}
			if (leadSettings_2.InnerLeadOutLength != leadSettings_3.InnerLeadOutLength)
			{
				return true;
			}
			if (leadSettings_2.IsInnerLeadInAsArcSelected != leadSettings_3.IsInnerLeadInAsArcSelected)
			{
				return true;
			}
			if (leadSettings_2.IsInnerLeadOutAsArcSelected != leadSettings_3.IsInnerLeadOutAsArcSelected)
			{
				return true;
			}
			if (leadSettings_2.IsOuterLeadInAsArcSelected != leadSettings_3.IsOuterLeadInAsArcSelected)
			{
				return true;
			}
			if (leadSettings_2.IsOuterLeadOutAsArcSelected != leadSettings_3.IsOuterLeadOutAsArcSelected)
			{
				return true;
			}
			if (leadSettings_2.OuterLeadInAngle != leadSettings_3.OuterLeadInAngle)
			{
				return true;
			}
			if (leadSettings_2.OuterLeadInArcLength != leadSettings_3.OuterLeadInArcLength)
			{
				return true;
			}
			if (leadSettings_2.OuterLeadInArcRadius != leadSettings_3.OuterLeadInArcRadius)
			{
				return true;
			}
			if (leadSettings_2.OuterLeadInLength != leadSettings_3.OuterLeadInLength)
			{
				return true;
			}
			if (leadSettings_2.OuterLeadOutAngle != leadSettings_3.OuterLeadOutAngle)
			{
				return true;
			}
			if (leadSettings_2.OuterLeadOutArcLength != leadSettings_3.OuterLeadOutArcLength)
			{
				return true;
			}
			if (leadSettings_2.OuterLeadOutArcRadius != leadSettings_3.OuterLeadOutArcRadius)
			{
				return true;
			}
			if (leadSettings_2.OuterLeadOutLength != leadSettings_3.OuterLeadOutLength)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_8(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
