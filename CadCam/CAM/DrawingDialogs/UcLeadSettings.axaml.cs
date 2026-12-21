using System;
using System.Data;
using System.Globalization;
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
            Method6();
            Configuration configuration = Configuration.GetConfiguration();
            if (LeadStrategyHelper.IsValidConfigurationForInnnerLeadOutZero((SelectedMachineId <= 0) ? configuration.MachineId : SelectedMachineId, (SelectedMaterialId <= 0) ? configuration.MaterialId : SelectedMaterialId, (SelectedMaterialTypeId <= 0) ? configuration.MaterialTypeId : SelectedMaterialTypeId, (MaterialThicknessId <= 0) ? configuration.MaterialThicknessId : MaterialThicknessId))
            {
                txtDefaultInnerLeadOutLineAngle.Text = 0.ToString(CultureInfo.CurrentCulture);
                txtDefaultInnerLeadOutLineLength.Text = 0.ToString(CultureInfo.CurrentCulture);
                txtDefaultInnerLeadOutArcRadius.Text = 0.ToString(CultureInfo.CurrentCulture);
                txtDefaultInnerLeadOutArcLength.Text = 0.ToString(CultureInfo.CurrentCulture);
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
                Method2();
                bool flag;
                if (!(flag = Method7(leadSettings_, DefaultLeadSettings)))
                {
                    flag = Method7(leadSettings_2, AlternativeLeadSettings);
                }
                if (bool2 || flag)
                {
                    materialLeadSettingsRow_0.IsCalculatedUsingFormulas = true;
                    materialAlternativeLeadSettingsRow_0.IsCalculatedUsingFormulas = true;
                    Method4();
                }
            }
            else
            {
                materialLeadSettingsRow_0.IsCalculatedUsingFormulas = true;
                materialAlternativeLeadSettingsRow_0.IsCalculatedUsingFormulas = true;
                Method4();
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
                Method6();
                return;
            }
            txtDefaultOuterLeadInLineAngle.Text = materialLeadSettingsRow.OuterLeadInLineAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInLineLength.Text = materialLeadSettingsRow.OuterLeadInLineLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInArcRadius.Text = materialLeadSettingsRow.OuterLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInArcLength.Text = materialLeadSettingsRow.OuterLeadInArcLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutLineAngle.Text = materialLeadSettingsRow.OuterLeadOutLineAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutLineLength.Text = materialLeadSettingsRow.OuterLeadOutLineLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutArcRadius.Text = materialLeadSettingsRow.OuterLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutArcLength.Text = materialLeadSettingsRow.OuterLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInLineAngle.Text = materialLeadSettingsRow.InnerLeadInLineAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInLineLength.Text = materialLeadSettingsRow.InnerLeadInLineLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInArcRadius.Text = materialLeadSettingsRow.InnerLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInArcLength.Text = materialLeadSettingsRow.InnerLeadInArcLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutLineAngle.Text = materialLeadSettingsRow.InnerLeadOutLineAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutLineLength.Text = materialLeadSettingsRow.InnerLeadOutLineLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutArcRadius.Text = materialLeadSettingsRow.InnerLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutArcLength.Text = materialLeadSettingsRow.InnerLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
            MaterialDataSet.MaterialAlternativeLeadSettingsRow materialAlternativeLeadSettingsRow = materialAlternativeLeadSettingsRow_0;
            if (materialAlternativeLeadSettingsRow != null && materialAlternativeLeadSettingsRow.IsCalculatedUsingFormulas)
            {
                txtAlterOuterLeadInLineAngle.Text = materialAlternativeLeadSettingsRow.OuterLeadInLineAngle.ToString(CultureInfo.CurrentCulture);
                txtAlterOuterLeadInLineLength.Text = materialAlternativeLeadSettingsRow.OuterLeadInLineLength.ToString(CultureInfo.CurrentCulture);
                txtAlterOuterLeadInArcRadius.Text = materialAlternativeLeadSettingsRow.OuterLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
                txtAlterOuterLeadInArcLength.Text = materialAlternativeLeadSettingsRow.OuterLeadInArcLength.ToString(CultureInfo.CurrentCulture);
                txtAlterOuterLeadOutLineAngle.Text = materialAlternativeLeadSettingsRow.OuterLeadOutLineAngle.ToString(CultureInfo.CurrentCulture);
                txtAlterOuterLeadOutLineLength.Text = materialAlternativeLeadSettingsRow.OuterLeadOutLineLength.ToString(CultureInfo.CurrentCulture);
                txtAlterOuterLeadOutArcRadius.Text = materialAlternativeLeadSettingsRow.OuterLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
                txtAlterOuterLeadOutArcLength.Text = materialAlternativeLeadSettingsRow.OuterLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
                txtAlterInnerLeadInLineAngle.Text = materialAlternativeLeadSettingsRow.InnerLeadInLineAngle.ToString(CultureInfo.CurrentCulture);
                txtAlterInnerLeadInLineLength.Text = materialAlternativeLeadSettingsRow.InnerLeadInLineLength.ToString(CultureInfo.CurrentCulture);
                txtAlterInnerLeadInArcRadius.Text = materialAlternativeLeadSettingsRow.InnerLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
                txtAlterInnerLeadInArcLength.Text = materialAlternativeLeadSettingsRow.InnerLeadInArcLength.ToString(CultureInfo.CurrentCulture);
                txtAlterInnerLeadOutLineAngle.Text = materialAlternativeLeadSettingsRow.InnerLeadOutLineAngle.ToString(CultureInfo.CurrentCulture);
                txtAlterInnerLeadOutLineLength.Text = materialAlternativeLeadSettingsRow.InnerLeadOutLineLength.ToString(CultureInfo.CurrentCulture);
                txtAlterInnerLeadOutArcRadius.Text = materialAlternativeLeadSettingsRow.InnerLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
                txtAlterInnerLeadOutArcLength.Text = materialAlternativeLeadSettingsRow.InnerLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
            }
        }

        public void UpdateTextBoxBackground(bool manual)
        {
            Classes.Set("manual-lead-value", manual);
        }

        private void method_1()
        {
            txtDefaultOuterLeadInLineAngle.Text = DefaultLeadSettings.OuterLeadInAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInLineLength.Text = DefaultLeadSettings.OuterLeadInLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInArcRadius.Text = DefaultLeadSettings.OuterLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInArcLength.Text = DefaultLeadSettings.OuterLeadInArcLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutLineAngle.Text = DefaultLeadSettings.OuterLeadOutAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutLineLength.Text = DefaultLeadSettings.OuterLeadOutLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutArcRadius.Text = DefaultLeadSettings.OuterLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutArcLength.Text = DefaultLeadSettings.OuterLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInLineAngle.Text = DefaultLeadSettings.InnerLeadInAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInLineLength.Text = DefaultLeadSettings.InnerLeadInLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInArcRadius.Text = DefaultLeadSettings.InnerLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInArcLength.Text = DefaultLeadSettings.InnerLeadInArcLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutLineAngle.Text = DefaultLeadSettings.InnerLeadOutAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutLineLength.Text = DefaultLeadSettings.InnerLeadOutLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutArcRadius.Text = DefaultLeadSettings.InnerLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutArcLength.Text = DefaultLeadSettings.InnerLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadInLineAngle.Text = AlternativeLeadSettings.OuterLeadInAngle.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadInLineLength.Text = AlternativeLeadSettings.OuterLeadInLength.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadInArcRadius.Text = AlternativeLeadSettings.OuterLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadInArcLength.Text = AlternativeLeadSettings.OuterLeadInArcLength.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutLineAngle.Text = AlternativeLeadSettings.OuterLeadOutAngle.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutLineLength.Text = AlternativeLeadSettings.OuterLeadOutLength.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutArcRadius.Text = AlternativeLeadSettings.OuterLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutArcLength.Text = AlternativeLeadSettings.OuterLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadInLineAngle.Text = AlternativeLeadSettings.InnerLeadInAngle.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadInLineLength.Text = AlternativeLeadSettings.InnerLeadInLength.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadInArcRadius.Text = AlternativeLeadSettings.InnerLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadInArcLength.Text = AlternativeLeadSettings.InnerLeadInArcLength.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutLineAngle.Text = AlternativeLeadSettings.InnerLeadOutAngle.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutLineLength.Text = AlternativeLeadSettings.InnerLeadOutLength.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutArcRadius.Text = AlternativeLeadSettings.InnerLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutArcLength.Text = AlternativeLeadSettings.InnerLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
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

        private void Method2()
        {
            DefaultLeadSettings.OuterLeadInAngle = Convert.ToDouble(txtDefaultOuterLeadInLineAngle.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.OuterLeadInLength = Convert.ToDouble(txtDefaultOuterLeadInLineLength.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.OuterLeadInArcRadius = Convert.ToDouble(txtDefaultOuterLeadInArcRadius.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.OuterLeadInArcLength = Convert.ToDouble(txtDefaultOuterLeadInArcLength.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.OuterLeadOutAngle = Convert.ToDouble(txtDefaultOuterLeadOutLineAngle.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.OuterLeadOutLength = Convert.ToDouble(txtDefaultOuterLeadOutLineLength.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.OuterLeadOutArcRadius = Convert.ToDouble(txtDefaultOuterLeadOutArcRadius.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.OuterLeadOutArcLength = Convert.ToDouble(txtDefaultOuterLeadOutArcLength.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.InnerLeadInAngle = Convert.ToDouble(txtDefaultInnerLeadInLineAngle.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.InnerLeadInLength = Convert.ToDouble(txtDefaultInnerLeadInLineLength.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.InnerLeadInArcRadius = Convert.ToDouble(txtDefaultInnerLeadInArcRadius.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.InnerLeadInArcLength = Convert.ToDouble(txtDefaultInnerLeadInArcLength.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.InnerLeadOutAngle = Convert.ToDouble(txtDefaultInnerLeadOutLineAngle.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.InnerLeadOutLength = Convert.ToDouble(txtDefaultInnerLeadOutLineLength.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.InnerLeadOutArcRadius = Convert.ToDouble(txtDefaultInnerLeadOutArcRadius.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.InnerLeadOutArcLength = Convert.ToDouble(txtDefaultInnerLeadOutArcLength.Text, CultureInfo.CurrentCulture);
            DefaultLeadSettings.IsInnerLeadInAsArcSelected = rbtnDefaultInnerLeadInArc.IsChecked == true;
            DefaultLeadSettings.IsInnerLeadOutAsArcSelected = rbtnDefaultInnerLeadOutArc.IsChecked == true;
            DefaultLeadSettings.IsOuterLeadInAsArcSelected = rbtnDefaultOuterLeadInArc.IsChecked == true;
            DefaultLeadSettings.IsOuterLeadOutAsArcSelected = rbtnDefaultOuterLeadOutArc.IsChecked == true;
            AlternativeLeadSettings.OuterLeadInAngle = Convert.ToDouble(txtAlterOuterLeadInLineAngle.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.OuterLeadInLength = Convert.ToDouble(txtAlterOuterLeadInLineLength.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.OuterLeadInArcRadius = Convert.ToDouble(txtAlterOuterLeadInArcRadius.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.OuterLeadInArcLength = Convert.ToDouble(txtAlterOuterLeadInArcLength.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.OuterLeadOutAngle = Convert.ToDouble(txtAlterOuterLeadOutLineAngle.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.OuterLeadOutLength = Convert.ToDouble(txtAlterOuterLeadOutLineLength.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.OuterLeadOutArcRadius = Convert.ToDouble(txtAlterOuterLeadOutArcRadius.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.OuterLeadOutArcLength = Convert.ToDouble(txtAlterOuterLeadOutArcLength.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.InnerLeadInAngle = Convert.ToDouble(txtAlterInnerLeadInLineAngle.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.InnerLeadInLength = Convert.ToDouble(txtAlterInnerLeadInLineLength.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.InnerLeadInArcRadius = Convert.ToDouble(txtAlterInnerLeadInArcRadius.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.InnerLeadInArcLength = Convert.ToDouble(txtAlterInnerLeadInArcLength.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.InnerLeadOutAngle = Convert.ToDouble(txtAlterInnerLeadOutLineAngle.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.InnerLeadOutLength = Convert.ToDouble(txtAlterInnerLeadOutLineLength.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.InnerLeadOutArcRadius = Convert.ToDouble(txtAlterInnerLeadOutArcRadius.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.InnerLeadOutArcLength = Convert.ToDouble(txtAlterInnerLeadOutArcLength.Text, CultureInfo.CurrentCulture);
            AlternativeLeadSettings.IsInnerLeadInAsArcSelected = rbtnAlterInnerLeadInArc.IsChecked == true;
            AlternativeLeadSettings.IsInnerLeadOutAsArcSelected = rbtnAlterInnerLeadOutArc.IsChecked == true;
            AlternativeLeadSettings.IsOuterLeadInAsArcSelected = rbtnAlterOuterLeadInArc.IsChecked == true;
            AlternativeLeadSettings.IsOuterLeadOutAsArcSelected = rbtnAlterOuterLeadOutArc.IsChecked == true;
        }

        private void Method4()
        {
            materialLeadSettingsRow_0.OuterLeadInLineAngle = ParseRequiredNumber(txtDefaultOuterLeadInLineAngle);
            materialLeadSettingsRow_0.OuterLeadInLineLength = ParseRequiredNumber(txtDefaultOuterLeadInLineLength);
            materialLeadSettingsRow_0.OuterLeadInArcRadius = ParseRequiredNumber(txtDefaultOuterLeadInArcRadius);
            materialLeadSettingsRow_0.OuterLeadInArcLength = ParseRequiredNumber(txtDefaultOuterLeadInArcLength);
            materialLeadSettingsRow_0.OuterLeadOutLineAngle = ParseRequiredNumber(txtDefaultOuterLeadOutLineAngle);
            materialLeadSettingsRow_0.OuterLeadOutLineLength = ParseRequiredNumber(txtDefaultOuterLeadOutLineLength);
            materialLeadSettingsRow_0.OuterLeadOutArcRadius = ParseRequiredNumber(txtDefaultOuterLeadOutArcRadius);
            materialLeadSettingsRow_0.OuterLeadOutArcLength = ParseRequiredNumber(txtDefaultOuterLeadOutArcLength);
            materialLeadSettingsRow_0.InnerLeadInLineAngle = ParseRequiredNumber(txtDefaultInnerLeadInLineAngle);
            materialLeadSettingsRow_0.InnerLeadInLineLength = ParseRequiredNumber(txtDefaultInnerLeadInLineLength);
            materialLeadSettingsRow_0.InnerLeadInArcRadius = ParseRequiredNumber(txtDefaultInnerLeadInArcRadius);
            materialLeadSettingsRow_0.InnerLeadInArcLength = ParseRequiredNumber(txtDefaultInnerLeadInArcLength);
            materialLeadSettingsRow_0.InnerLeadOutLineAngle = ParseRequiredNumber(txtDefaultInnerLeadOutLineAngle);
            materialLeadSettingsRow_0.InnerLeadOutLineLength = ParseRequiredNumber(txtDefaultInnerLeadOutLineLength);
            materialLeadSettingsRow_0.InnerLeadOutArcRadius = ParseRequiredNumber(txtDefaultInnerLeadOutArcRadius);
            materialLeadSettingsRow_0.InnerLeadOutArcLength = ParseRequiredNumber(txtDefaultInnerLeadOutArcLength);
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
            materialAlternativeLeadSettingsRow_0.OuterLeadInLineAngle = ParseRequiredNumber(txtAlterOuterLeadInLineAngle);
            materialAlternativeLeadSettingsRow_0.OuterLeadInLineLength = ParseRequiredNumber(txtAlterOuterLeadInLineLength);
            materialAlternativeLeadSettingsRow_0.OuterLeadInArcRadius = ParseRequiredNumber(txtAlterOuterLeadInArcRadius);
            materialAlternativeLeadSettingsRow_0.OuterLeadInArcLength = ParseRequiredNumber(txtAlterOuterLeadInArcLength);
            materialAlternativeLeadSettingsRow_0.OuterLeadOutLineAngle = ParseRequiredNumber(txtAlterOuterLeadOutLineAngle);
            materialAlternativeLeadSettingsRow_0.OuterLeadOutLineLength = ParseRequiredNumber(txtAlterOuterLeadOutLineLength);
            materialAlternativeLeadSettingsRow_0.OuterLeadOutArcRadius = ParseRequiredNumber(txtAlterOuterLeadOutArcRadius);
            materialAlternativeLeadSettingsRow_0.OuterLeadOutArcLength = ParseRequiredNumber(txtAlterOuterLeadOutArcLength);
            materialAlternativeLeadSettingsRow_0.InnerLeadInLineAngle = ParseRequiredNumber(txtAlterInnerLeadInLineAngle);
            materialAlternativeLeadSettingsRow_0.InnerLeadInLineLength = ParseRequiredNumber(txtAlterInnerLeadInLineLength);
            materialAlternativeLeadSettingsRow_0.InnerLeadInArcRadius = ParseRequiredNumber(txtAlterInnerLeadInArcRadius);
            materialAlternativeLeadSettingsRow_0.InnerLeadInArcLength = ParseRequiredNumber(txtAlterInnerLeadInArcLength);
            materialAlternativeLeadSettingsRow_0.InnerLeadOutLineAngle = ParseRequiredNumber(txtAlterInnerLeadOutLineAngle);
            materialAlternativeLeadSettingsRow_0.InnerLeadOutLineLength = ParseRequiredNumber(txtAlterInnerLeadOutLineLength);
            materialAlternativeLeadSettingsRow_0.InnerLeadOutArcRadius = ParseRequiredNumber(txtAlterInnerLeadOutArcRadius);
            materialAlternativeLeadSettingsRow_0.InnerLeadOutArcLength = ParseRequiredNumber(txtAlterInnerLeadOutArcLength);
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

        private static double ParseRequiredNumber(TextBox input)
        {
            string? text = input.Text;
            ArgumentNullException.ThrowIfNull(text);
            return double.Parse(text, CultureInfo.CurrentCulture);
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
                        string? string_ = Convert.ToString(dataRow.ItemArray[1], CultureInfo.CurrentCulture);
                        flag = CommonConstants.MachineTypes.IsLaserMachine(string_);
                    }
                }
            }
            return LeadSettingsHelper.GetLeadSettingsFromFormulas(MaterialThicknessId, flag);
        }

        private void Method6()
        {
            Configuration configuration = Configuration.GetConfiguration();
            LeadValues leadSettingsFromFormulas = ReadLeadFormulaValues();
            if (leadSettingsFromFormulas != null)
            {
                int num = (configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 1 : 3;
                txtDefaultOuterLeadInLineAngle.Text = leadSettingsFromFormulas.OuterLeadInAngle.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultOuterLeadInLineLength.Text = leadSettingsFromFormulas.OuterLeadInLength.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultOuterLeadInArcRadius.Text = leadSettingsFromFormulas.OuterLeadInArcRadius.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultOuterLeadInArcLength.Text = leadSettingsFromFormulas.OuterLeadInArcLength.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultOuterLeadOutLineAngle.Text = leadSettingsFromFormulas.OuterLeadOutAngle.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultOuterLeadOutLineLength.Text = leadSettingsFromFormulas.OuterLeadOutLength.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultOuterLeadOutArcRadius.Text = leadSettingsFromFormulas.OuterLeadOutArcRadius.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultOuterLeadOutArcLength.Text = leadSettingsFromFormulas.OuterLeadOutArcLength.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultInnerLeadInLineAngle.Text = leadSettingsFromFormulas.InnerLeadInAngle.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultInnerLeadInLineLength.Text = leadSettingsFromFormulas.InnerLeadInLength.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultInnerLeadInArcRadius.Text = leadSettingsFromFormulas.InnerLeadInArcRadius.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultInnerLeadInArcLength.Text = leadSettingsFromFormulas.InnerLeadInArcLength.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultInnerLeadOutLineAngle.Text = leadSettingsFromFormulas.InnerLeadOutAngle.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultInnerLeadOutLineLength.Text = leadSettingsFromFormulas.InnerLeadOutLength.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultInnerLeadOutArcRadius.Text = leadSettingsFromFormulas.InnerLeadOutArcRadius.Round(num).ToString(CultureInfo.CurrentCulture);
                txtDefaultInnerLeadOutArcLength.Text = leadSettingsFromFormulas.InnerLeadOutArcLength.Round(num).ToString(CultureInfo.CurrentCulture);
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

        private static bool Method7(LeadSettings leadSettings_2, LeadSettings leadSettings_3)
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
                return leadSettings_2.OuterLeadInArcRadius != leadSettings_3.OuterLeadInArcRadius || leadSettings_2.OuterLeadInLength != leadSettings_3.OuterLeadInLength || leadSettings_2.OuterLeadOutAngle != leadSettings_3.OuterLeadOutAngle || leadSettings_2.OuterLeadOutArcLength != leadSettings_3.OuterLeadOutArcLength || leadSettings_2.OuterLeadOutArcRadius != leadSettings_3.OuterLeadOutArcRadius || leadSettings_2.OuterLeadOutLength != leadSettings_3.OuterLeadOutLength;
            }
            return false;
        }

    }
}
