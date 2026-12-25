using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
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
            [field: CompilerGenerated]
            public IDrawObject? Part
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public string? Title
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public ExtraInfo ExtraInfo
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public PartInfoItem()
            {
                ExtraInfo = new ExtraInfo();
            }
        }

        private readonly double double_0 = 800.0 * CommonConstants.MMScan;

        private readonly double double_1 = 100.0;

        private double double_2;

        private double double_3;

        private double double_4;

        private double double_5;

        private double double_6;

        private double double_7;

        private PropertyChangedEventHandler? propertyChangedEventHandler_0;

        public CloseWindowDelegate? CloseWindowHandler { get; set; }
        internal Func<string, Task>? PresentRequiredMessage { get; set; }

        private EventHandler? eventHandler_0;

        public double PipeLength
        {
            get => double_2;
            set
            {
                double_2 = value;
                OnPropertyChanged("PipeLength");
            }
        }

        public double Diameter
        {
            get => double_3;
            set
            {
                double_3 = value;
                OnPropertyChanged("Diameter");
            }
        }

        public double ChunkMargin
        {
            get => double_4;
            set
            {
                double_4 = value;
                OnPropertyChanged("ChunkMargin");
            }
        }

        public double PartSpacing
        {
            get => double_5;
            set
            {
                double_5 = value;
                OnPropertyChanged("PartSpacing");
            }
        }

        public double EdgeMargin
        {
            get => double_6;
            set
            {
                double_6 = value;
                OnPropertyChanged("EdgeMargin");
            }
        }

        public double PipeCAxis
        {
            get => double_7;
            set
            {
                double_7 = value;
                OnPropertyChanged("PipeCAxis");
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

        [field: CompilerGenerated]
        private List<CommonEnums.PipeOptionDialogTabs>? OptionDialogTabs
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CamCanvas? CamCanvas
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsContinuous
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public new event PropertyChangedEventHandler? PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler? propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler? propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler? value2 = (PropertyChangedEventHandler?)Delegate.Combine(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object?)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
            remove
            {
                PropertyChangedEventHandler? propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler? propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler? value2 = (PropertyChangedEventHandler?)Delegate.Remove(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object?)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
        }

        public event EventHandler SettingsChanged
        {
            add
            {
                EventHandler? eventHandler = eventHandler_0;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler? eventHandler = eventHandler_0;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler? value2 = (EventHandler?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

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
            txtPipeSheetWidth.Text = double_0.ToString(System.Globalization.CultureInfo.CurrentCulture);
            PipeLength = double_0;
            Diameter = double_1;
            DataContext = this;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _ = MaterialLeadSettingsDataProvider.Instance;
            _ = MaterialAlternativeLeadSettingsDataProvider.Instance;
            Method9();
            Method0();
            LoadTabs(OptionDialogTabs);
            Method10();
        }

        private void Method0()
        {
            Configuration configuration_0 = Configuration.Clone();
            txtPipeSheetWidth.Text = configuration_0.SheetWidth.RoundToThreePrecision().ToString(System.Globalization.CultureInfo.CurrentCulture);
            Diameter = configuration_0.PipeDiameter.RoundToThreePrecision();
            PipeLength = configuration_0.SheetWidth.RoundToThreePrecision();
            PartSpacing = configuration_0.DistanceBetweenShapes.RoundToThreePrecision();
            EdgeMargin = configuration_0.SheetRightMargin.RoundToThreePrecision();
            ChunkMargin = configuration_0.SheetLeftMargin.RoundToThreePrecision();
            PipeCAxis = configuration_0.PipeCAxis.RoundToThreePrecision();
            if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                rbOuterXMinusYPlus.IsChecked = true;
            }
            else if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                rbOuterXPlusYPlus.IsChecked = true;
            }
            cmbMachine.SelectedValue = configuration_0.MachineId;
            cmbMateril.SelectedValue = configuration_0.MaterialId;
            cmbMaterilType.SelectedValue = configuration_0.MaterialTypeId;
            if (cmbThickness.Items.OfType<KeyValuePair<int, double>>().Any(keyValuePair_0 => keyValuePair_0.Key == configuration_0.MaterialThicknessId))
            {
                cmbThickness.SelectedValue = configuration_0.MaterialThicknessId;
            }
            if (cmbMachine != null && (cmbMachine.SelectedValue == null || cmbMachine.SelectedIndex < 0) && cmbMachine.Items != null && cmbMachine.Items.Count > 0)
            {
                cmbMachine.SelectedIndex = 0;
            }
        }

        public void OnPropertyChanged(string string0)
        {
            propertyChangedEventHandler_0?.Invoke(this, new PropertyChangedEventArgs(string0));
        }

        public void LoadTabs(IReadOnlyList<CommonEnums.PipeOptionDialogTabs>? list3)
        {
            if (list3 == null)
            {
                return;
            }
            Method2(false);
            List<CommonEnums.PipeOptionDialogTabs> collection = [.. list3.OrderBy(pipeOptionDialogTabs_0 => pipeOptionDialogTabs_0)];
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
            Method10();
        }

        public void Dispose()
        {
            DataContext = null;
        }

        private void Method2(bool visible)
        {
            tabPipeSheetSize.IsVisible = visible;
            tabPipeMargins.IsVisible = visible;
            tabCuttingDirection.IsVisible = visible;
        }

        private void OnTabSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.Source == tabControl)
            {
                Method10();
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
            Method_6(tabControl.SelectedIndex, bool_3: true);
        }

        private void OnBackClick(object sender, RoutedEventArgs e)
        {
            Method_6(tabControl.SelectedIndex, bool_3: false);
        }

        public void OnUpdateClick(object sender, RoutedEventArgs e)
        {
            if (!Method8())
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
            eventHandler_0?.Invoke(sender, e);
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

        private void Method_6(int int_0, bool bool_3)
        {
            if (OptionDialogTabs == null)
            {
                return;
            }
            int int_1 = int_0;
            if (!Method7(int_0))
            {
                return;
            }
            if (bool_3)
            {
                int_1++;
                while (true)
                {
                    if (int_1 < tabControl.Items.Count)
                    {
                        if (OptionDialogTabs.Exists(pipeOptionDialogTabs_0 => pipeOptionDialogTabs_0 == (CommonEnums.PipeOptionDialogTabs)int_1))
                        {
                            break;
                        }
                        int_1++;
                        continue;
                    }
                    return;
                }
                tabControl.SelectedIndex = int_1;
                Method10();
                return;
            }
            int_1--;
            while (true)
            {
                if (int_1 > -1)
                {
                    if (OptionDialogTabs.Exists(pipeOptionDialogTabs_0 => pipeOptionDialogTabs_0 == (CommonEnums.PipeOptionDialogTabs)int_1))
                    {
                        break;
                    }
                    int_1--;
                    continue;
                }
                return;
            }
            tabControl.SelectedIndex = int_1;
            Method10();
        }

        private bool Method7(int int_0)
        {
            if (int_0 < 0)
            {
                return true;
            }
            object? obj = tabControl.Items[int_0];
            return obj == null || obj != tabPipeSheetSize || Method8();
        }

        private bool Method8()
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

        private void Method9()
        {
            Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMastersMachineNames();
            Dictionary<int, string> itemsSource = machineMastersMachineNames.Where(keyValuePair_0 => keyValuePair_0.Value.Equals("PLASMA", StringComparison.OrdinalIgnoreCase)).ToDictionary(keyValuePair_0 => keyValuePair_0.Key, keyValuePair_0 => keyValuePair_0.Value);
            cmbMachine.ItemsSource = itemsSource;
        }

        private void Method10()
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
