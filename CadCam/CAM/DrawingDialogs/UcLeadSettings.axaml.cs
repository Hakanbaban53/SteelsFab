using System;
using System.Data;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.Data;
using SteelsCAM.Data.Providers;
using SteelsCAM.Data.Model;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcLeadSettings : UserControl
    {
        private MaterialLeadSettingsDataProvider materialLeadSettingsDataProvider_0;

        private MaterialAlternativeLeadSettingsDataProvider materialAlternativeLeadSettingsDataProvider_0;
        public static readonly StyledProperty<bool> IsLineArcSelectionVisibleProperty =
            AvaloniaProperty.Register<UcLeadSettings, bool>(nameof(IsLineArcSelectionVisible), true);

        private MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingsRow_0;

        private MaterialDataSet.MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow_0;

        internal DataRow GetLeadRow(bool alternative)
        {
            return alternative ? materialAlternativeLeadSettingsRow_0 : materialLeadSettingsRow_0;
        }

        [field: CompilerGenerated]
        public LeadSettings DefaultLeadSettings
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public LeadSettings AlternativeLeadSettings
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int MaterialThicknessId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public bool IsUseFromDb { get; set; }

        [field: CompilerGenerated]
        public int SelectedMachineId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int SelectedMaterialId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int SelectedMaterialTypeId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public bool IsLineArcSelectionVisible
        {
            get => GetValue(IsLineArcSelectionVisibleProperty); set => _ = SetValue(IsLineArcSelectionVisibleProperty, value);
        }

        public UcLeadSettings()
        {
            InitializeComponent();
            RefreshLanguage();
        }

        internal void RefreshLanguage()
        {
            DialogHelper.ApplyLocalizedResources(this, "ucoptiondialog");
        }

        private void LeadSettingsSizeChanged(object sender, SizeChangedEventArgs e)
        {
            Classes.Set("narrow", e.NewSize.Width < 600);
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

        internal Action? RestoreWorkspaceFormulas { get; set; }

        internal void LoadCalculatedLeadValues()
        {
            method_6();
            Configuration configuration = Configuration.GetConfiguration();
            if (LeadStrategyHelper.IsValidConfigurationForInnnerLeadOutZero((SelectedMachineId <= 0) ? configuration.MachineId : SelectedMachineId, (SelectedMaterialId <= 0) ? configuration.MaterialId : SelectedMaterialId, (SelectedMaterialTypeId <= 0) ? configuration.MaterialTypeId : SelectedMaterialTypeId, (MaterialThicknessId <= 0) ? configuration.MaterialThicknessId : MaterialThicknessId))
            {
                txtDefaultInnerLeadOutLineAngle.Text = 0.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtDefaultInnerLeadOutLineLength.Text = 0.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtDefaultInnerLeadOutArcRadius.Text = 0.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtDefaultInnerLeadOutArcLength.Text = 0.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterInnerLeadOutLineAngle.Text = txtDefaultInnerLeadOutLineAngle.Text;
                txtAlterInnerLeadOutLineLength.Text = txtDefaultInnerLeadOutLineLength.Text;
                txtAlterInnerLeadOutArcRadius.Text = txtDefaultInnerLeadOutArcRadius.Text;
                txtAlterInnerLeadOutArcLength.Text = txtDefaultInnerLeadOutArcLength.Text;
            }
        }

        public void Load(LeadSettings leadSettings2, LeadSettings leadSettings3, int int4)
        {
            DefaultLeadSettings = leadSettings2;
            AlternativeLeadSettings = leadSettings3;
            MaterialThicknessId = int4;
            materialLeadSettingsDataProvider_0 = MaterialLeadSettingsDataProvider.Instance;
            materialAlternativeLeadSettingsDataProvider_0 = MaterialAlternativeLeadSettingsDataProvider.Instance;
            method_1();
        }

        public void Load(int int4)
        {
            MaterialThicknessId = int4;
            materialLeadSettingsDataProvider_0 = MaterialLeadSettingsDataProvider.Instance;
            materialAlternativeLeadSettingsDataProvider_0 = MaterialAlternativeLeadSettingsDataProvider.Instance;
            UseLeadSettingFromDatabase();
        }

        public void Load(int int4, int int5, int int6, int int7)
        {
            MaterialThicknessId = int7;
            SelectedMachineId = int4;
            SelectedMaterialId = int5;
            SelectedMaterialTypeId = int6;
            materialLeadSettingsDataProvider_0 = MaterialLeadSettingsDataProvider.Instance;
            materialAlternativeLeadSettingsDataProvider_0 = MaterialAlternativeLeadSettingsDataProvider.Instance;
            UseLeadSettingFromDatabase();
        }

        public void Save(bool bool2 = false)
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
                if (bool2 || flag)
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

        public bool CheckLeadInLeadOutLength(double double0)
        {
            bool? isChecked = rbtnDefaultOuterLeadInLine.IsChecked;
            if (isChecked != true || !isChecked.HasValue || !(txtDefaultOuterLeadInLineLength.Text.Trim().ConvertToDoubleSafe() > double0))
            {
                bool? isChecked2 = rbtnDefaultOuterLeadOutLine.IsChecked;
                if (isChecked2 != true || !isChecked2.HasValue || !(txtDefaultOuterLeadOutLineLength.Text.Trim().ConvertToDoubleSafe() > double0))
                {
                    bool? isChecked3 = rbtnDefaultOuterLeadInArc.IsChecked;
                    if (isChecked3 != true || !isChecked3.HasValue || !(txtDefaultOuterLeadInArcLength.Text.Trim().ConvertToDoubleSafe() > double0))
                    {
                        bool? isChecked4 = rbtnDefaultOuterLeadOutArc.IsChecked;
                        if (isChecked4 != true || !isChecked4.HasValue || !(txtDefaultOuterLeadOutArcLength.Text.Trim().ConvertToDoubleSafe() > double0))
                        {
                            bool? isChecked5 = rbtnAlterOuterLeadInLine.IsChecked;
                            if (isChecked5 != true || !isChecked5.HasValue || !(txtAlterOuterLeadInLineLength.Text.Trim().ConvertToDoubleSafe() > double0))
                            {
                                bool? isChecked6 = rbtnAlterOuterLeadOutLine.IsChecked;
                                if (isChecked6 != true || !isChecked6.HasValue || !(txtAlterOuterLeadOutLineLength.Text.Trim().ConvertToDoubleSafe() > double0))
                                {
                                    bool? isChecked7 = rbtnAlterOuterLeadInArc.IsChecked;
                                    if (isChecked7 != true || !isChecked7.HasValue || !(txtAlterOuterLeadInArcLength.Text.Trim().ConvertToDoubleSafe() > double0))
                                    {
                                        bool? isChecked8 = rbtnAlterOuterLeadOutArc.IsChecked;
                                        if (isChecked8 != true || !isChecked8.HasValue || !(txtAlterOuterLeadOutArcLength.Text.Trim().ConvertToDoubleSafe() > double0))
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
            txtDefaultOuterLeadInLineAngle.Text = materialLeadSettingsRow.OuterLeadInLineAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInLineLength.Text = materialLeadSettingsRow.OuterLeadInLineLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInArcRadius.Text = materialLeadSettingsRow.OuterLeadInArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInArcLength.Text = materialLeadSettingsRow.OuterLeadInArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutLineAngle.Text = materialLeadSettingsRow.OuterLeadOutLineAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutLineLength.Text = materialLeadSettingsRow.OuterLeadOutLineLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutArcRadius.Text = materialLeadSettingsRow.OuterLeadOutArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutArcLength.Text = materialLeadSettingsRow.OuterLeadOutArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInLineAngle.Text = materialLeadSettingsRow.InnerLeadInLineAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInLineLength.Text = materialLeadSettingsRow.InnerLeadInLineLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInArcRadius.Text = materialLeadSettingsRow.InnerLeadInArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInArcLength.Text = materialLeadSettingsRow.InnerLeadInArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutLineAngle.Text = materialLeadSettingsRow.InnerLeadOutLineAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutLineLength.Text = materialLeadSettingsRow.InnerLeadOutLineLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutArcRadius.Text = materialLeadSettingsRow.InnerLeadOutArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutArcLength.Text = materialLeadSettingsRow.InnerLeadOutArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            MaterialDataSet.MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow = materialAlternativeLeadSettingsRow_0;
            if (materialAlternativeLeadSettingsRow != null && materialAlternativeLeadSettingsRow.IsCalculatedUsingFormulas)
            {
                txtAlterOuterLeadInLineAngle.Text = materialAlternativeLeadSettingsRow.OuterLeadInLineAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterOuterLeadInLineLength.Text = materialAlternativeLeadSettingsRow.OuterLeadInLineLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterOuterLeadInArcRadius.Text = materialAlternativeLeadSettingsRow.OuterLeadInArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterOuterLeadInArcLength.Text = materialAlternativeLeadSettingsRow.OuterLeadInArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterOuterLeadOutLineAngle.Text = materialAlternativeLeadSettingsRow.OuterLeadOutLineAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterOuterLeadOutLineLength.Text = materialAlternativeLeadSettingsRow.OuterLeadOutLineLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterOuterLeadOutArcRadius.Text = materialAlternativeLeadSettingsRow.OuterLeadOutArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterOuterLeadOutArcLength.Text = materialAlternativeLeadSettingsRow.OuterLeadOutArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterInnerLeadInLineAngle.Text = materialAlternativeLeadSettingsRow.InnerLeadInLineAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterInnerLeadInLineLength.Text = materialAlternativeLeadSettingsRow.InnerLeadInLineLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterInnerLeadInArcRadius.Text = materialAlternativeLeadSettingsRow.InnerLeadInArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterInnerLeadInArcLength.Text = materialAlternativeLeadSettingsRow.InnerLeadInArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterInnerLeadOutLineAngle.Text = materialAlternativeLeadSettingsRow.InnerLeadOutLineAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterInnerLeadOutLineLength.Text = materialAlternativeLeadSettingsRow.InnerLeadOutLineLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterInnerLeadOutArcRadius.Text = materialAlternativeLeadSettingsRow.InnerLeadOutArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtAlterInnerLeadOutArcLength.Text = materialAlternativeLeadSettingsRow.InnerLeadOutArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            }
        }

        public void UpdateTextBoxBackground(bool manual)
        {
            Classes.Set("manual-lead-value", manual);
        }

        private void method_1()
        {
            txtDefaultOuterLeadInLineAngle.Text = DefaultLeadSettings.OuterLeadInAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInLineLength.Text = DefaultLeadSettings.OuterLeadInLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInArcRadius.Text = DefaultLeadSettings.OuterLeadInArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInArcLength.Text = DefaultLeadSettings.OuterLeadInArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutLineAngle.Text = DefaultLeadSettings.OuterLeadOutAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutLineLength.Text = DefaultLeadSettings.OuterLeadOutLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutArcRadius.Text = DefaultLeadSettings.OuterLeadOutArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutArcLength.Text = DefaultLeadSettings.OuterLeadOutArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInLineAngle.Text = DefaultLeadSettings.InnerLeadInAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInLineLength.Text = DefaultLeadSettings.InnerLeadInLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInArcRadius.Text = DefaultLeadSettings.InnerLeadInArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInArcLength.Text = DefaultLeadSettings.InnerLeadInArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutLineAngle.Text = DefaultLeadSettings.InnerLeadOutAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutLineLength.Text = DefaultLeadSettings.InnerLeadOutLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutArcRadius.Text = DefaultLeadSettings.InnerLeadOutArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutArcLength.Text = DefaultLeadSettings.InnerLeadOutArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterOuterLeadInLineAngle.Text = AlternativeLeadSettings.OuterLeadInAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterOuterLeadInLineLength.Text = AlternativeLeadSettings.OuterLeadInLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterOuterLeadInArcRadius.Text = AlternativeLeadSettings.OuterLeadInArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterOuterLeadInArcLength.Text = AlternativeLeadSettings.OuterLeadInArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutLineAngle.Text = AlternativeLeadSettings.OuterLeadOutAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutLineLength.Text = AlternativeLeadSettings.OuterLeadOutLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutArcRadius.Text = AlternativeLeadSettings.OuterLeadOutArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutArcLength.Text = AlternativeLeadSettings.OuterLeadOutArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterInnerLeadInLineAngle.Text = AlternativeLeadSettings.InnerLeadInAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterInnerLeadInLineLength.Text = AlternativeLeadSettings.InnerLeadInLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterInnerLeadInArcRadius.Text = AlternativeLeadSettings.InnerLeadInArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterInnerLeadInArcLength.Text = AlternativeLeadSettings.InnerLeadInArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutLineAngle.Text = AlternativeLeadSettings.InnerLeadOutAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutLineLength.Text = AlternativeLeadSettings.InnerLeadOutLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutArcRadius.Text = AlternativeLeadSettings.InnerLeadOutArcRadius.ToString(System.Globalization.CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutArcLength.Text = AlternativeLeadSettings.InnerLeadOutArcLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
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
                MaterialLeadSettingsDataProvider.InsertMaterialLeadSettingsRow(materialLeadSettingsRow_0);
            }
            else
            {
                MaterialLeadSettingsDataProvider.Update();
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
                MaterialAlternativeLeadSettingsDataProvider.InsertMaterialAlternativeLeadSettingsRow(materialAlternativeLeadSettingsRow_0);
            }
            else
            {
                MaterialAlternativeLeadSettingsDataProvider.Update();
            }
        }

        internal LeadValues ReadLeadFormulaValues()
        {
            Configuration configuration = Configuration.GetConfiguration();
            bool flag = configuration.IsLaserMachine;
            if (MaterialThicknessId >= 0)
            {
                DataSet machineDetailsByMaterialThicknessId = MaterialThickness.GetMachineDetailsByMaterialThicknessId(MaterialThicknessId);
                if (machineDetailsByMaterialThicknessId != null && machineDetailsByMaterialThicknessId != null && machineDetailsByMaterialThicknessId.Tables.Count > 0 && machineDetailsByMaterialThicknessId.Tables[0].Rows.Count > 0)
                {
                    DataRow dataRow = machineDetailsByMaterialThicknessId.Tables[0].Rows[0];
                    if (dataRow != null && dataRow.ItemArray.Length > 0)
                    {
                        string? string_ = Convert.ToString(dataRow.ItemArray[1]);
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
                int num = (configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 1 : 3;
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

        private static bool method_7(LeadSettings leadSettings_2, LeadSettings leadSettings_3)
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
                return leadSettings_2.OuterLeadInLength != leadSettings_3.OuterLeadInLength
                    ? true
                    : leadSettings_2.OuterLeadOutAngle != leadSettings_3.OuterLeadOutAngle || leadSettings_2.OuterLeadOutArcLength != leadSettings_3.OuterLeadOutArcLength || leadSettings_2.OuterLeadOutArcRadius != leadSettings_3.OuterLeadOutArcRadius || leadSettings_2.OuterLeadOutLength != leadSettings_3.OuterLeadOutLength;
            }
            return false;
        }

    }
}
