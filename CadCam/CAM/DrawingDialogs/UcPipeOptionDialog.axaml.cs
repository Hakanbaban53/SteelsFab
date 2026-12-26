using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.Data.Providers;
using SteelsFab.Localization;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcPipeOptionDialog : UserControl, INotifyPropertyChanged
    {
        public delegate void CloseWindowDelegate();

        private class PartInfoItem
        {
            public IDrawObject? Part { get; set; }

            public string? Title { get; set; }

            public ExtraInfo ExtraInfo { get; set; }

            public PartInfoItem()
            {
                ExtraInfo = new ExtraInfo();
            }
        }

        private readonly double defaultPipeLength = 800.0 * CommonConstants.MMScan;

        private readonly double defaultDiameter = 100.0;

        private double pipeLength;

        private double diameter;

        private double chunkMargin;

        private double partSpacing;

        private double edgeMargin;

        private double pipeCAxis;

        public CloseWindowDelegate? CloseWindowHandler { get; set; }
        internal Func<string, Task>? PresentRequiredMessage { get; set; }

        public double PipeLength
        {
            get => pipeLength;
            set
            {
                pipeLength = value;
                OnPropertyChanged(nameof(PipeLength));
            }
        }

        public double Diameter
        {
            get => diameter;
            set
            {
                diameter = value;
                OnPropertyChanged(nameof(Diameter));
            }
        }

        public double ChunkMargin
        {
            get => chunkMargin;
            set
            {
                chunkMargin = value;
                OnPropertyChanged(nameof(ChunkMargin));
            }
        }

        public double PartSpacing
        {
            get => partSpacing;
            set
            {
                partSpacing = value;
                OnPropertyChanged(nameof(PartSpacing));
            }
        }

        public double EdgeMargin
        {
            get => edgeMargin;
            set
            {
                edgeMargin = value;
                OnPropertyChanged(nameof(EdgeMargin));
            }
        }

        public double PipeCAxis
        {
            get => pipeCAxis;
            set
            {
                pipeCAxis = value;
                OnPropertyChanged(nameof(PipeCAxis));
            }
        }

        private int CurrentMachineId => cmbMachine.SelectedIndex != -1 && cmbMachine.SelectedItem != null
                    ? ((KeyValuePair<int, string>)cmbMachine.SelectedItem).Key
                    : -1;

        private int CurrentMaterialId => cmbMateril.SelectedIndex != -1 && cmbMateril.SelectedItem != null
                    ? ((KeyValuePair<int, string>)cmbMateril.SelectedItem).Key
                    : -1;

        private int CurrentMaterialTypeId => cmbMaterilType.SelectedIndex != -1 && cmbMaterilType.SelectedItem != null
                    ? ((KeyValuePair<int, string>)cmbMaterilType.SelectedItem).Key
                    : -1;

        private int CurrentMaterialThicknessId => cmbThickness.SelectedIndex != -1 && cmbThickness.SelectedItem != null
                    ? ((KeyValuePair<int, double>)cmbThickness.SelectedItem).Key
                    : -1;

        public int SelectedTabIndex
        {
            get => tabControl.SelectedIndex; set => tabControl.SelectedIndex = value;
        }

        private List<CommonEnums.PipeOptionDialogTabs>? OptionDialogTabs { get; set; }

        public CamCanvas? CamCanvas { get; set; }

        public bool IsContinuous { get; set; }

        public new event PropertyChangedEventHandler? PropertyChanged;

        public event EventHandler? SettingsChanged;

        public UcPipeOptionDialog()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucoptiondialog");
            foreach (string key in new[] { "PipeChunkMargin", "PipePartSpacing", "PipeEdgeMargin", "PipeSheetLength", "Diameter" })
            {
                Resources[key] = LocalizedText.Get("Wpf.ucpipemargininputdialog." + key);
            }

            tabControl.SelectionChanged += OnTabSelectionChanged;
            txtPipeSheetWidth.TextChanged += Sheet_TextChanged;
            txtPipeSheetWidth.Text = defaultPipeLength.ToString(System.Globalization.CultureInfo.CurrentCulture);
            PipeLength = defaultPipeLength;
            Diameter = defaultDiameter;
            DataContext = this;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _ = MaterialLeadSettingsDataProvider.Instance;
            _ = MaterialAlternativeLeadSettingsDataProvider.Instance;
            LoadMachines();
            LoadSettings();
            LoadTabs(OptionDialogTabs);
            UpdateButtons();
        }

        private void LoadSettings()
        {
            Configuration configuration = Configuration.Clone();
            txtPipeSheetWidth.Text = configuration.SheetWidth.RoundToThreePrecision().ToString(System.Globalization.CultureInfo.CurrentCulture);
            Diameter = configuration.PipeDiameter.RoundToThreePrecision();
            PipeLength = configuration.SheetWidth.RoundToThreePrecision();
            PartSpacing = configuration.DistanceBetweenShapes.RoundToThreePrecision();
            EdgeMargin = configuration.SheetRightMargin.RoundToThreePrecision();
            ChunkMargin = configuration.SheetLeftMargin.RoundToThreePrecision();
            PipeCAxis = configuration.PipeCAxis.RoundToThreePrecision();
            if (configuration.XAxisDirection == CommonEnums.AxisDirection.Negetive && configuration.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                rbOuterXMinusYPlus.IsChecked = true;
            }
            else if (configuration.XAxisDirection == CommonEnums.AxisDirection.Positive && configuration.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                rbOuterXPlusYPlus.IsChecked = true;
            }
            cmbMachine.SelectedValue = configuration.MachineId;
            cmbMateril.SelectedValue = configuration.MaterialId;
            cmbMaterilType.SelectedValue = configuration.MaterialTypeId;
            if (cmbThickness.Items.OfType<KeyValuePair<int, double>>().Any(item => item.Key == configuration.MaterialThicknessId))
            {
                cmbThickness.SelectedValue = configuration.MaterialThicknessId;
            }
            if (cmbMachine != null && (cmbMachine.SelectedValue == null || cmbMachine.SelectedIndex < 0) && cmbMachine.Items != null && cmbMachine.Items.Count > 0)
            {
                cmbMachine.SelectedIndex = 0;
            }
        }

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void LoadTabs(IReadOnlyList<CommonEnums.PipeOptionDialogTabs>? optionDialogTabs)
        {
            if (optionDialogTabs == null)
            {
                return;
            }
            SetTabsVisible(false);
            List<CommonEnums.PipeOptionDialogTabs> collection = [.. optionDialogTabs.OrderBy(pipeOptionDialogTabs => pipeOptionDialogTabs)];
            OptionDialogTabs = [.. collection];
            foreach (CommonEnums.PipeOptionDialogTabs optionDialogTab in OptionDialogTabs)
            {
                switch (optionDialogTab)
                {
                    case CommonEnums.PipeOptionDialogTabs.PipeSheetSize:
                        tabPipeSheetSize.IsVisible = true;
                        break;
                    case CommonEnums.PipeOptionDialogTabs.PipeSheetMargins:
                        tabPipeMargins.IsVisible = true;
                        break;
                    case CommonEnums.PipeOptionDialogTabs.PipeCuttingPathStrategy:
                        tabCuttingDirection.IsVisible = true;
                        break;
                    case CommonEnums.PipeOptionDialogTabs.PipeSimulation:
                    default:
                        break;
                }
            }
            if (OptionDialogTabs.Count > 0)
            {
                CommonEnums.PipeOptionDialogTabs selectedIndex = OptionDialogTabs.First();
                tabControl.SelectedIndex = (int)selectedIndex;
            }
            UpdateButtons();
        }

        public void Dispose()
        {
            DataContext = null;
        }

        private void SetTabsVisible(bool visible)
        {
            tabPipeSheetSize.IsVisible = visible;
            tabPipeMargins.IsVisible = visible;
            tabCuttingDirection.IsVisible = visible;
        }

        private void OnTabSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.Source == tabControl)
            {
                UpdateButtons();
            }
        }

        private void Sheet_TextChanged(object? sender, TextChangedEventArgs e)
        {
            double maximum = Math.Ceiling(CommonConstants.GetMaximumSheetLength());
            if (double.TryParse(txtPipeSheetWidth.Text, out double value) && value > 0 && value <= maximum)
            {
                PipeLength = value;
                DataValidationErrors.SetErrors(txtPipeSheetWidth, null);
            }
            else
            {
                DataValidationErrors.SetErrors(txtPipeSheetWidth, [LocalizedText.GetRequired("Common.InvalidText")]);
            }
        }

        private void OnNextClick(object sender, RoutedEventArgs e)
        {
            GoToAdjacentTab(tabControl.SelectedIndex, forward: true);
        }

        private void OnBackClick(object sender, RoutedEventArgs e)
        {
            GoToAdjacentTab(tabControl.SelectedIndex, forward: false);
        }

        public void OnUpdateClick(object sender, RoutedEventArgs e)
        {
            if (!ValidateSelections())
            {
                _ = tabPipeSheetSize.Focus();
                return;
            }
            if (!IsContinuous)
            {
                if (!Configuration.TryCommitSettings(SavePipeJobSettings))
                {
                    return;
                }
                StockManager.RemoveSelection();
            }
            CloseWindowHandler?.Invoke();
            SettingsChanged?.Invoke(sender, e);
        }

        private void SavePipeJobSettings()
        {
            Configuration configuration = Configuration.Clone();
            configuration.MachineId = CurrentMachineId;
            configuration.MaterialId = CurrentMaterialId;
            configuration.MaterialTypeId = CurrentMaterialTypeId;
            configuration.MaterialThicknessId = CurrentMaterialThicknessId;
            configuration.DistanceBetweenShapes = PartSpacing;
            configuration.SheetRightMargin = EdgeMargin;
            configuration.SheetLeftMargin = ChunkMargin;
            double sheetTopMargin = 0.0;
            configuration.SheetBottomMargin = 0.0;
            configuration.SheetTopMargin = sheetTopMargin;
            configuration.PipeDiameter = Diameter;
            configuration.SheetWidth = PipeLength;
            configuration.SheetHeight = Diameter * Math.PI;
            if (rbOuterXPlusYPlus.IsChecked == true)
            {
                configuration.XAxisDirection = CommonEnums.AxisDirection.Positive;
                configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
            }
            else if (rbOuterXMinusYPlus.IsChecked == true)
            {
                configuration.XAxisDirection = CommonEnums.AxisDirection.Negetive;
                configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
            }
            Configuration.CommitJobSettings(CommonEnums.EApplicationMode.PipeCam, configuration);
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            CloseWindowHandler?.Invoke();
        }

        private void OnMachineSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurrentMachineId >= 0)
            {
                cmbMateril.ItemsSource = MaterialMasterDataProvider.Instance.GetMaterialMasterByMachineId(CurrentMachineId);
            }
            cmbMateril.SelectedIndex = 0;
            e.Handled = true;
        }

        private void OnMaterilSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurrentMaterialId >= 0)
            {
                cmbMaterilType.ItemsSource = MaterialTypeDataProvider.Instance.GetMaterialTypeNames(CurrentMaterialId);
            }
            cmbMaterilType.SelectedIndex = 0;
            e.Handled = true;
        }

        private void OnMaterilTypeSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurrentMaterialId >= 0 && CurrentMaterialTypeId >= 0)
            {
                cmbThickness.ItemsSource = MaterialThicknessDataProvider.Instance.GetMaterialThicknessValues(CurrentMaterialId, CurrentMaterialTypeId);
            }
            cmbThickness.SelectedIndex = 0;
            e.Handled = true;
        }

        private void OnThicknessSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _ = cmbThickness.SelectedValue;
        }

        private void GoToAdjacentTab(int tabIndex, bool forward)
        {
            if (OptionDialogTabs == null)
            {
                return;
            }
            int target = tabIndex;
            if (!CanLeaveTab(tabIndex))
            {
                return;
            }
            if (forward)
            {
                target++;
                while (true)
                {
                    if (target < tabControl.Items.Count)
                    {
                        if (OptionDialogTabs.Exists(tab => tab == (CommonEnums.PipeOptionDialogTabs)target))
                        {
                            break;
                        }
                        target++;
                        continue;
                    }
                    return;
                }
                tabControl.SelectedIndex = target;
                UpdateButtons();
                return;
            }
            target--;
            while (true)
            {
                if (target > -1)
                {
                    if (OptionDialogTabs.Exists(tab => tab == (CommonEnums.PipeOptionDialogTabs)target))
                    {
                        break;
                    }
                    target--;
                    continue;
                }
                return;
            }
            tabControl.SelectedIndex = target;
            UpdateButtons();
        }

        private bool CanLeaveTab(int tabIndex)
        {
            if (tabIndex < 0)
            {
                return true;
            }
            object? obj = tabControl.Items[tabIndex];
            return obj == null || obj != tabPipeSheetSize || ValidateSelections();
        }

        private bool ValidateSelections()
        {
            if (!tabPipeSheetSize.IsVisible)
            {
                return true;
            }
            if (cmbMachine.SelectedIndex < 0)
            {
                ShowRequiredMessage("Machine");
                return false;
            }
            if (cmbMateril.SelectedIndex < 0)
            {
                ShowRequiredMessage("Material");
                return false;
            }
            if (cmbMaterilType.SelectedIndex < 0)
            {
                ShowRequiredMessage("MaterialType");
                return false;
            }
            if (cmbThickness.SelectedIndex < 0)
            {
                ShowRequiredMessage("Thickness");
                return false;
            }
            return true;
        }

        private void ShowRequiredMessage(string key)
        {
            string message = $"{Resources[key]} {Resources["Required"]}";
            if (PresentRequiredMessage != null)
            {
                _ = PresentRequiredMessage(message);
            }
            else if (TopLevel.GetTopLevel(this) is Window owner)
            {
                _ = DialogHelper.ShowMessage(owner, message, CommonFunction.GetUIMessage("Warning"),
                    MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        private void LoadMachines()
        {
            Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMastersMachineNames();
            Dictionary<int, string> itemsSource = machineMastersMachineNames.Where(item => item.Value.Equals("PLASMA", StringComparison.OrdinalIgnoreCase)).ToDictionary(item => item.Key, item => item.Value);
            cmbMachine.ItemsSource = itemsSource;
        }

        private void UpdateButtons()
        {
            int index = tabControl.SelectedIndex;
            btnBack.IsEnabled = OptionDialogTabs?.Any(tab => (int)tab < index) == true;
            btnNext.IsEnabled = OptionDialogTabs?.Any(tab => (int)tab > index && (int)tab < tabControl.ItemCount) == true;
            btnNext.IsDefault = btnNext.IsEnabled;
            btnUpdate.IsDefault = !btnNext.IsEnabled;
            if (IsLoaded && !btnNext.IsEnabled)
            {
                _ = btnUpdate.Focus();
            }
        }

    }
}
