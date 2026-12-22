using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        public static readonly StyledProperty<bool> IsLineArcSelectionVisibleProperty =
            AvaloniaProperty.Register<UcLeadSettings, bool>(nameof(IsLineArcSelectionVisible), true);

        private MaterialDataSet.MaterialLeadSettingsRow? standardRow;

        private MaterialDataSet.MaterialAlternativeLeadSettingsRow? alternativeRow;

        internal DataRow? GetLeadRow(bool alternative)
        {
            if (MaterialThicknessId < 0)
            {
                return null;
            }
            if (alternative)
            {
                if (alternativeRow?.MaterialThicknessId != MaterialThicknessId)
                {
                    alternativeRow = MaterialAlternativeLeadSettingsDataProvider.Instance.GetMaterialLeadSettingRow(MaterialThicknessId);
                }
                return alternativeRow;
            }
            if (standardRow?.MaterialThicknessId != MaterialThicknessId)
            {
                standardRow = MaterialLeadSettingsDataProvider.Instance.GetMaterialLeadSettingRow(MaterialThicknessId);
            }
            return standardRow;
        }

        [field: CompilerGenerated]
        public LeadSettings? DefaultLeadSettings
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public LeadSettings? AlternativeLeadSettings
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

        private void OnRestoreFormulaValuesClick(object sender, RoutedEventArgs e)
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
            standardRow = null;
            alternativeRow = null;
            UseManualLeadSetting();
        }

        public void Load(int int4)
        {
            MaterialThicknessId = int4;
            UseLeadSettingFromDatabase();
        }

        public void Load(int int4, int int5, int int6, int int7)
        {
            MaterialThicknessId = int7;
            SelectedMachineId = int4;
            SelectedMaterialId = int5;
            SelectedMaterialTypeId = int6;
            UseLeadSettingFromDatabase();
        }

        public void Save(bool bool2 = false)
        {
            bool saveFormulas = bool2;
            if (DefaultLeadSettings is { } standard && AlternativeLeadSettings is { } alternative)
            {
                LeadSettings oldStandard = standard.Clone();
                LeadSettings oldAlternative = alternative.Clone();
                UpdateLeadSettings(standard, alternative);
                saveFormulas |= Method7(oldStandard, standard) || Method7(oldAlternative, alternative);
            }
            else
            {
                saveFormulas = true;
            }
            if (!saveFormulas || MaterialThicknessId < 0)
            {
                return;
            }

            if (GetLeadRow(alternative: false) is not MaterialDataSet.MaterialLeadSettingsRow standardDraft ||
                GetLeadRow(alternative: true) is not MaterialDataSet.MaterialAlternativeLeadSettingsRow alternativeDraft)
            {
                return;
            }
            Dictionary<string, double> standardValues = GetLeadEditors(standardDraft, alternative: false)
                .ToDictionary(field => field.Key, field => ParseRequiredNumber(field.Value));
            Dictionary<string, double> alternativeValues = GetLeadEditors(alternativeDraft, alternative: true)
                .ToDictionary(field => field.Key, field => ParseRequiredNumber(field.Value));
            MaterialDataProvider.SaveCalculatedLeadValues(standardDraft, alternativeDraft, MaterialThicknessId, standardValues, alternativeValues);
        }

        internal Dictionary<string, TextBox> GetLeadEditors(DataRow row, bool alternative)
        {
            string prefix = alternative ? "txtAlter" : "txtDefault";
            return row.Table.Columns.Cast<DataColumn>()
                .Where(column => column.DataType == typeof(double))
                .ToDictionary(column => column.ColumnName, column => this.GetControl<TextBox>(prefix + column.ColumnName));
        }

        public bool CheckLeadInLeadOutLength(double double0)
        {
            return ExceedsSpacing(rbtnDefaultOuterLeadInLine, txtDefaultOuterLeadInLineLength)
                || ExceedsSpacing(rbtnDefaultOuterLeadOutLine, txtDefaultOuterLeadOutLineLength)
                || ExceedsSpacing(rbtnDefaultOuterLeadInArc, txtDefaultOuterLeadInArcLength)
                || ExceedsSpacing(rbtnDefaultOuterLeadOutArc, txtDefaultOuterLeadOutArcLength)
                || ExceedsSpacing(rbtnAlterOuterLeadInLine, txtAlterOuterLeadInLineLength)
                || ExceedsSpacing(rbtnAlterOuterLeadOutLine, txtAlterOuterLeadOutLineLength)
                || ExceedsSpacing(rbtnAlterOuterLeadInArc, txtAlterOuterLeadInArcLength)
                || ExceedsSpacing(rbtnAlterOuterLeadOutArc, txtAlterOuterLeadOutArcLength);

            bool ExceedsSpacing(RadioButton mode, TextBox length)
            {
                return mode.IsChecked == true && length.Text?.Trim().ConvertToDoubleSafe() > double0;
            }
        }

        public void UseManualLeadSetting()
        {
            if (DefaultLeadSettings is { } standard && AlternativeLeadSettings is { } alternative)
            {
                ShowLeadSettings(standard, alternative);
            }
        }

        public void UseLeadSettingFromDatabase()
        {
            standardRow = MaterialLeadSettingsDataProvider.Instance.GetMaterialLeadSettingRow(MaterialThicknessId);
            alternativeRow = MaterialAlternativeLeadSettingsDataProvider.Instance.GetMaterialLeadSettingRow(MaterialThicknessId);
            MaterialDataSet.MaterialLeadSettingsRow? materialLeadSettingsRow = standardRow;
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
            MaterialDataSet.MaterialAlternativeLeadSettingsRow? materialAlternativeLeadSettingsRow = alternativeRow;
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

        private void ShowLeadSettings(LeadSettings standard, LeadSettings alternative)
        {
            txtDefaultOuterLeadInLineAngle.Text = standard.OuterLeadInAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInLineLength.Text = standard.OuterLeadInLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInArcRadius.Text = standard.OuterLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadInArcLength.Text = standard.OuterLeadInArcLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutLineAngle.Text = standard.OuterLeadOutAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutLineLength.Text = standard.OuterLeadOutLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutArcRadius.Text = standard.OuterLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultOuterLeadOutArcLength.Text = standard.OuterLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInLineAngle.Text = standard.InnerLeadInAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInLineLength.Text = standard.InnerLeadInLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInArcRadius.Text = standard.InnerLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadInArcLength.Text = standard.InnerLeadInArcLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutLineAngle.Text = standard.InnerLeadOutAngle.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutLineLength.Text = standard.InnerLeadOutLength.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutArcRadius.Text = standard.InnerLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
            txtDefaultInnerLeadOutArcLength.Text = standard.InnerLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadInLineAngle.Text = alternative.OuterLeadInAngle.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadInLineLength.Text = alternative.OuterLeadInLength.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadInArcRadius.Text = alternative.OuterLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadInArcLength.Text = alternative.OuterLeadInArcLength.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutLineAngle.Text = alternative.OuterLeadOutAngle.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutLineLength.Text = alternative.OuterLeadOutLength.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutArcRadius.Text = alternative.OuterLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
            txtAlterOuterLeadOutArcLength.Text = alternative.OuterLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadInLineAngle.Text = alternative.InnerLeadInAngle.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadInLineLength.Text = alternative.InnerLeadInLength.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadInArcRadius.Text = alternative.InnerLeadInArcRadius.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadInArcLength.Text = alternative.InnerLeadInArcLength.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutLineAngle.Text = alternative.InnerLeadOutAngle.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutLineLength.Text = alternative.InnerLeadOutLength.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutArcRadius.Text = alternative.InnerLeadOutArcRadius.ToString(CultureInfo.CurrentCulture);
            txtAlterInnerLeadOutArcLength.Text = alternative.InnerLeadOutArcLength.ToString(CultureInfo.CurrentCulture);
            rbtnDefaultOuterLeadInLine.IsChecked = !standard.IsOuterLeadInAsArcSelected;
            rbtnDefaultOuterLeadInArc.IsChecked = standard.IsOuterLeadInAsArcSelected;
            rbtnDefaultOuterLeadOutLine.IsChecked = !standard.IsOuterLeadOutAsArcSelected;
            rbtnDefaultOuterLeadOutArc.IsChecked = standard.IsOuterLeadOutAsArcSelected;
            rbtnDefaultInnerLeadInLine.IsChecked = !standard.IsInnerLeadInAsArcSelected;
            rbtnDefaultInnerLeadInArc.IsChecked = standard.IsInnerLeadInAsArcSelected;
            rbtnDefaultInnerLeadOutLine.IsChecked = !standard.IsInnerLeadOutAsArcSelected;
            rbtnDefaultInnerLeadOutArc.IsChecked = standard.IsInnerLeadOutAsArcSelected;
            rbtnAlterOuterLeadInLine.IsChecked = !alternative.IsOuterLeadInAsArcSelected;
            rbtnAlterOuterLeadInArc.IsChecked = alternative.IsOuterLeadInAsArcSelected;
            rbtnAlterOuterLeadOutLine.IsChecked = !alternative.IsOuterLeadOutAsArcSelected;
            rbtnAlterOuterLeadOutArc.IsChecked = alternative.IsOuterLeadOutAsArcSelected;
            rbtnAlterInnerLeadInLine.IsChecked = !alternative.IsInnerLeadInAsArcSelected;
            rbtnAlterInnerLeadInArc.IsChecked = alternative.IsInnerLeadInAsArcSelected;
            rbtnAlterInnerLeadOutLine.IsChecked = !alternative.IsInnerLeadOutAsArcSelected;
            rbtnAlterInnerLeadOutArc.IsChecked = alternative.IsInnerLeadOutAsArcSelected;
        }

        private void UpdateLeadSettings(LeadSettings standard, LeadSettings alternative)
        {
            standard.OuterLeadInAngle = Convert.ToDouble(txtDefaultOuterLeadInLineAngle.Text, CultureInfo.CurrentCulture);
            standard.OuterLeadInLength = Convert.ToDouble(txtDefaultOuterLeadInLineLength.Text, CultureInfo.CurrentCulture);
            standard.OuterLeadInArcRadius = Convert.ToDouble(txtDefaultOuterLeadInArcRadius.Text, CultureInfo.CurrentCulture);
            standard.OuterLeadInArcLength = Convert.ToDouble(txtDefaultOuterLeadInArcLength.Text, CultureInfo.CurrentCulture);
            standard.OuterLeadOutAngle = Convert.ToDouble(txtDefaultOuterLeadOutLineAngle.Text, CultureInfo.CurrentCulture);
            standard.OuterLeadOutLength = Convert.ToDouble(txtDefaultOuterLeadOutLineLength.Text, CultureInfo.CurrentCulture);
            standard.OuterLeadOutArcRadius = Convert.ToDouble(txtDefaultOuterLeadOutArcRadius.Text, CultureInfo.CurrentCulture);
            standard.OuterLeadOutArcLength = Convert.ToDouble(txtDefaultOuterLeadOutArcLength.Text, CultureInfo.CurrentCulture);
            standard.InnerLeadInAngle = Convert.ToDouble(txtDefaultInnerLeadInLineAngle.Text, CultureInfo.CurrentCulture);
            standard.InnerLeadInLength = Convert.ToDouble(txtDefaultInnerLeadInLineLength.Text, CultureInfo.CurrentCulture);
            standard.InnerLeadInArcRadius = Convert.ToDouble(txtDefaultInnerLeadInArcRadius.Text, CultureInfo.CurrentCulture);
            standard.InnerLeadInArcLength = Convert.ToDouble(txtDefaultInnerLeadInArcLength.Text, CultureInfo.CurrentCulture);
            standard.InnerLeadOutAngle = Convert.ToDouble(txtDefaultInnerLeadOutLineAngle.Text, CultureInfo.CurrentCulture);
            standard.InnerLeadOutLength = Convert.ToDouble(txtDefaultInnerLeadOutLineLength.Text, CultureInfo.CurrentCulture);
            standard.InnerLeadOutArcRadius = Convert.ToDouble(txtDefaultInnerLeadOutArcRadius.Text, CultureInfo.CurrentCulture);
            standard.InnerLeadOutArcLength = Convert.ToDouble(txtDefaultInnerLeadOutArcLength.Text, CultureInfo.CurrentCulture);
            standard.IsInnerLeadInAsArcSelected = rbtnDefaultInnerLeadInArc.IsChecked == true;
            standard.IsInnerLeadOutAsArcSelected = rbtnDefaultInnerLeadOutArc.IsChecked == true;
            standard.IsOuterLeadInAsArcSelected = rbtnDefaultOuterLeadInArc.IsChecked == true;
            standard.IsOuterLeadOutAsArcSelected = rbtnDefaultOuterLeadOutArc.IsChecked == true;
            alternative.OuterLeadInAngle = Convert.ToDouble(txtAlterOuterLeadInLineAngle.Text, CultureInfo.CurrentCulture);
            alternative.OuterLeadInLength = Convert.ToDouble(txtAlterOuterLeadInLineLength.Text, CultureInfo.CurrentCulture);
            alternative.OuterLeadInArcRadius = Convert.ToDouble(txtAlterOuterLeadInArcRadius.Text, CultureInfo.CurrentCulture);
            alternative.OuterLeadInArcLength = Convert.ToDouble(txtAlterOuterLeadInArcLength.Text, CultureInfo.CurrentCulture);
            alternative.OuterLeadOutAngle = Convert.ToDouble(txtAlterOuterLeadOutLineAngle.Text, CultureInfo.CurrentCulture);
            alternative.OuterLeadOutLength = Convert.ToDouble(txtAlterOuterLeadOutLineLength.Text, CultureInfo.CurrentCulture);
            alternative.OuterLeadOutArcRadius = Convert.ToDouble(txtAlterOuterLeadOutArcRadius.Text, CultureInfo.CurrentCulture);
            alternative.OuterLeadOutArcLength = Convert.ToDouble(txtAlterOuterLeadOutArcLength.Text, CultureInfo.CurrentCulture);
            alternative.InnerLeadInAngle = Convert.ToDouble(txtAlterInnerLeadInLineAngle.Text, CultureInfo.CurrentCulture);
            alternative.InnerLeadInLength = Convert.ToDouble(txtAlterInnerLeadInLineLength.Text, CultureInfo.CurrentCulture);
            alternative.InnerLeadInArcRadius = Convert.ToDouble(txtAlterInnerLeadInArcRadius.Text, CultureInfo.CurrentCulture);
            alternative.InnerLeadInArcLength = Convert.ToDouble(txtAlterInnerLeadInArcLength.Text, CultureInfo.CurrentCulture);
            alternative.InnerLeadOutAngle = Convert.ToDouble(txtAlterInnerLeadOutLineAngle.Text, CultureInfo.CurrentCulture);
            alternative.InnerLeadOutLength = Convert.ToDouble(txtAlterInnerLeadOutLineLength.Text, CultureInfo.CurrentCulture);
            alternative.InnerLeadOutArcRadius = Convert.ToDouble(txtAlterInnerLeadOutArcRadius.Text, CultureInfo.CurrentCulture);
            alternative.InnerLeadOutArcLength = Convert.ToDouble(txtAlterInnerLeadOutArcLength.Text, CultureInfo.CurrentCulture);
            alternative.IsInnerLeadInAsArcSelected = rbtnAlterInnerLeadInArc.IsChecked == true;
            alternative.IsInnerLeadOutAsArcSelected = rbtnAlterInnerLeadOutArc.IsChecked == true;
            alternative.IsOuterLeadInAsArcSelected = rbtnAlterOuterLeadInArc.IsChecked == true;
            alternative.IsOuterLeadOutAsArcSelected = rbtnAlterOuterLeadOutArc.IsChecked == true;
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
                if (machineDetailsByMaterialThicknessId != null && machineDetailsByMaterialThicknessId.Tables.Count > 0 && machineDetailsByMaterialThicknessId.Tables[0].Rows.Count > 0)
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
                return leadSettings_2.OuterLeadInArcLength != leadSettings_3.OuterLeadInArcLength
                    || leadSettings_2.OuterLeadInArcRadius != leadSettings_3.OuterLeadInArcRadius
                    || leadSettings_2.OuterLeadInLength != leadSettings_3.OuterLeadInLength
                    || leadSettings_2.OuterLeadOutAngle != leadSettings_3.OuterLeadOutAngle
                    || leadSettings_2.OuterLeadOutArcLength != leadSettings_3.OuterLeadOutArcLength
                    || leadSettings_2.OuterLeadOutArcRadius != leadSettings_3.OuterLeadOutArcRadius
                    || leadSettings_2.OuterLeadOutLength != leadSettings_3.OuterLeadOutLength;
            }
            return false;
        }

    }
}
