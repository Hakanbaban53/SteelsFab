using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.Data.Providers;
using SteelsCAM.Localization;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcPipeOptionDialog : UserControl, INotifyPropertyChanged
    {
        public delegate void CloseWindowDelegate();

        private class Class2374
        {
            [CompilerGenerated]
            private IDrawObject idrawObject_0;

            [CompilerGenerated]
            private string string_0;

            [CompilerGenerated]
            private ExtraInfo extraInfo_0;

            public IDrawObject Part
            {
                [CompilerGenerated]
                get
                {
                    return idrawObject_0;
                }
                [CompilerGenerated]
                set
                {
                    idrawObject_0 = value;
                }
            }

            public string Title
            {
                [CompilerGenerated]
                get
                {
                    return string_0;
                }
                [CompilerGenerated]
                set
                {
                    string_0 = value;
                }
            }

            public ExtraInfo ExtraInfo
            {
                [CompilerGenerated]
                get
                {
                    return extraInfo_0;
                }
                [CompilerGenerated]
                set
                {
                    extraInfo_0 = value;
                }
            }

            public Class2374()
            {
                ExtraInfo = new ExtraInfo();
            }
        }

        private double double_0 = 800.0 * CommonConstants.MMScan;

        private double double_1 = 100.0;

        private double double_2;

        private double double_3;

        private double double_4;

        private double double_5;

        private double double_6;

        private double double_7;

        private PropertyChangedEventHandler propertyChangedEventHandler_0;

        public CloseWindowDelegate CloseWindowHandler;
        internal Func<string, Task> PresentRequiredMessage { get; set; }

        private EventHandler eventHandler_0;
        [CompilerGenerated]
        private List<CommonEnums.PipeOptionDialogTabs> list_0;

        [CompilerGenerated]
        private CamCanvas wpfcamCanvas_0;

        [CompilerGenerated]
        private bool bool_2;

        [CompilerGenerated]
        private List<Class2374> list_2;

        public double PipeLength
        {
            get
            {
                return double_2;
            }
            set
            {
                double_2 = value;
                OnPropertyChanged("PipeLength");
            }
        }

        public double Diameter
        {
            get
            {
                return double_3;
            }
            set
            {
                double_3 = value;
                OnPropertyChanged("Diameter");
            }
        }

        public double ChunkMargin
        {
            get
            {
                return double_4;
            }
            set
            {
                double_4 = value;
                OnPropertyChanged("ChunkMargin");
            }
        }

        public double PartSpacing
        {
            get
            {
                return double_5;
            }
            set
            {
                double_5 = value;
                OnPropertyChanged("PartSpacing");
            }
        }

        public double EdgeMargin
        {
            get
            {
                return double_6;
            }
            set
            {
                double_6 = value;
                OnPropertyChanged("EdgeMargin");
            }
        }

        public double PipeCAxis
        {
            get
            {
                return double_7;
            }
            set
            {
                double_7 = value;
                OnPropertyChanged("PipeCAxis");
            }
        }

        private int CurrentMachineId
        {
            get
            {
                if (cmbMachine.SelectedIndex != -1 && cmbMachine.SelectedItem != null)
                {
                    return ((KeyValuePair<int, string>)cmbMachine.SelectedItem).Key;
                }
                return -1;
            }
        }

        private int CurrentMaterialId
        {
            get
            {
                if (cmbMateril.SelectedIndex != -1 && cmbMateril.SelectedItem != null)
                {
                    return ((KeyValuePair<int, string>)cmbMateril.SelectedItem).Key;
                }
                return -1;
            }
        }

        private int CurrentMaterialTypeId
        {
            get
            {
                if (cmbMaterilType.SelectedIndex != -1 && cmbMaterilType.SelectedItem != null)
                {
                    return ((KeyValuePair<int, string>)cmbMaterilType.SelectedItem).Key;
                }
                return -1;
            }
        }

        private int CurrentMaterialThicknessId
        {
            get
            {
                if (cmbThickness.SelectedIndex != -1 && cmbThickness.SelectedItem != null)
                {
                    return ((KeyValuePair<int, double>)cmbThickness.SelectedItem).Key;
                }
                return -1;
            }
        }

        public int SelectedTabIndex
        {
            get
            {
                return tabControl.SelectedIndex;
            }
            set
            {
                tabControl.SelectedIndex = value;
            }
        }

        private List<CommonEnums.PipeOptionDialogTabs> OptionDialogTabs
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public CamCanvas CamCanvas
        {
            [CompilerGenerated]
            get
            {
                return wpfcamCanvas_0;
            }
            [CompilerGenerated]
            set
            {
                wpfcamCanvas_0 = value;
            }
        }

        public bool IsContinuous
        {
            [CompilerGenerated]
            get
            {
                return bool_2;
            }
            [CompilerGenerated]
            set
            {
                bool_2 = value;
            }
        }

        private List<Class2374> mPartInfosList
        {
            [CompilerGenerated]
            get
            {
                return list_2;
            }
            [CompilerGenerated]
            set
            {
                list_2 = value;
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
            remove
            {
                PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
        }

        public event EventHandler SettingsChanged
        {
            add
            {
                EventHandler eventHandler = eventHandler_0;
                EventHandler eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler eventHandler = eventHandler_0;
                EventHandler eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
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

            tabControl.SelectionChanged += tabControl_SelectionChanged;
            txtPipeSheetWidth.TextChanged += Sheet_TextChanged;
            txtPipeSheetWidth.Text = double_0.ToString();
            PipeLength = double_0;
            Diameter = double_1;
            DataContext = this;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _ = MaterialLeadSettingsDataProvider.GetMaterialLeadSettingsDataProvider();
            _ = MaterialAlternativeLeadSettingsDataProvider.GetMaterialAlternativeLeadSettingsDataProvider();
            method_9();
            method_0();
            LoadTabs(OptionDialogTabs);
            method_10();
        }

        private void method_0()
        {
            Configuration configuration_0 = Configuration.Clone();
            txtPipeSheetWidth.Text = configuration_0.SheetWidth.RoundToThreePrecision().ToString();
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
            if (cmbThickness.Items.OfType<KeyValuePair<int, double>>().Any((KeyValuePair<int, double> keyValuePair_0) => keyValuePair_0.Key == configuration_0.MaterialThicknessId))
            {
                cmbThickness.SelectedValue = configuration_0.MaterialThicknessId;
            }
            if (cmbMachine != null && (cmbMachine.SelectedValue == null || cmbMachine.SelectedIndex < 0) && cmbMachine.Items != null && cmbMachine.Items.Count > 0)
            {
                cmbMachine.SelectedIndex = 0;
            }
        }

        public void OnPropertyChanged(string string_0)
        {
            if (propertyChangedEventHandler_0 != null)
            {
                propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_0));
            }
        }

        public void LoadTabs(List<CommonEnums.PipeOptionDialogTabs> list_3)
        {
            if (list_3 == null)
            {
                return;
            }
            method_2(false);
            List<CommonEnums.PipeOptionDialogTabs> collection = list_3.OrderBy((CommonEnums.PipeOptionDialogTabs pipeOptionDialogTabs_0) => pipeOptionDialogTabs_0).ToList();
            OptionDialogTabs = new List<CommonEnums.PipeOptionDialogTabs>();
            OptionDialogTabs.AddRange(collection);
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
                }
            }
            if (OptionDialogTabs.Count > 0)
            {
                CommonEnums.PipeOptionDialogTabs selectedIndex = OptionDialogTabs.First();
                tabControl.SelectedIndex = (int)selectedIndex;
            }
            method_10();
        }

        public void Dispose()
        {
            DataContext = null;
        }

        private void method_2(bool visible)
        {
            tabPipeSheetSize.IsVisible = visible;
            tabPipeMargins.IsVisible = visible;
            tabCuttingDirection.IsVisible = visible;
        }

        private void tabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source == tabControl)
            {
                method_10();
            }
        }

        private void Sheet_TextChanged(object sender, TextChangedEventArgs e)
        {
            double maximum = Math.Ceiling(CommonConstants.GetMaximumSheetLength());
            if (double.TryParse(txtPipeSheetWidth.Text, out double value) && value > 0 && value <= maximum)
            {
                PipeLength = value;
                DataValidationErrors.SetErrors(txtPipeSheetWidth, null);
            }
            else
            {
                DataValidationErrors.SetErrors(txtPipeSheetWidth, new[] { LocalizedText.Get("Common.InvalidText") });
            }
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            method_6(tabControl.SelectedIndex, bool_3: true);
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            method_6(tabControl.SelectedIndex, bool_3: false);
        }

        public void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (!method_8())
            {
                tabPipeSheetSize.Focus();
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
            if (CloseWindowHandler != null)
            {
                CloseWindowHandler();
            }
            if (eventHandler_0 != null)
            {
                eventHandler_0(sender, e);
            }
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
            Configuration.CommitJobSettings(CommonEnums.eApplicationMode.PipeCam, configuration);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (CloseWindowHandler != null)
            {
                CloseWindowHandler();
            }
        }

        private void cmbMachine_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurrentMachineId >= 0)
            {
                cmbMateril.ItemsSource = MaterialMasterDataProvider.GetMaterialMasterDataProvider().GetMaterialMasterByMachineId(CurrentMachineId);
            }
            cmbMateril.SelectedIndex = 0;
            e.Handled = true;
        }

        private void cmbMateril_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurrentMaterialId >= 0)
            {
                cmbMaterilType.ItemsSource = MaterialTypeDataProvider.GetMaterialTypeDataProvider().GetMaterialTypeNames(CurrentMaterialId);
            }
            cmbMaterilType.SelectedIndex = 0;
            e.Handled = true;
        }

        private void cmbMaterilType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurrentMaterialId >= 0 && CurrentMaterialTypeId >= 0)
            {
                cmbThickness.ItemsSource = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider().GetMaterialThicknessValues(CurrentMaterialId, CurrentMaterialTypeId);
            }
            cmbThickness.SelectedIndex = 0;
            e.Handled = true;
        }

        private void cmbThickness_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _ = cmbThickness.SelectedValue;
        }

        private void method_6(int int_0, bool bool_3)
        {
            if (OptionDialogTabs == null)
            {
                return;
            }
            int int_1 = int_0;
            if (!method_7(int_0))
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
                        if (OptionDialogTabs.Exists((CommonEnums.PipeOptionDialogTabs pipeOptionDialogTabs_0) => pipeOptionDialogTabs_0 == (CommonEnums.PipeOptionDialogTabs)int_1))
                        {
                            break;
                        }
                        int_1++;
                        continue;
                    }
                    return;
                }
                tabControl.SelectedIndex = int_1;
                method_10();
                return;
            }
            int_1--;
            while (true)
            {
                if (int_1 > -1)
                {
                    if (OptionDialogTabs.Exists((CommonEnums.PipeOptionDialogTabs pipeOptionDialogTabs_0) => pipeOptionDialogTabs_0 == (CommonEnums.PipeOptionDialogTabs)int_1))
                    {
                        break;
                    }
                    int_1--;
                    continue;
                }
                return;
            }
            tabControl.SelectedIndex = int_1;
            method_10();
        }

        private bool method_7(int int_0)
        {
            if (int_0 < 0)
            {
                return true;
            }
            object obj = tabControl.Items[int_0];
            if (obj != null && obj == tabPipeSheetSize)
            {
                return method_8();
            }
            return true;
        }

        private bool method_8()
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
                DialogHelper.ShowMessage(owner, message, CommonFunction.GetUIMessage("Warning"),
                    MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        private void method_9()
        {
            Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMasterDataProvider().GetMachineMastersMachineNames();
            Dictionary<int, string> itemsSource = machineMastersMachineNames.Where((KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value.ToLower() == "PLASMA".ToLower()).ToDictionary((KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value);
            cmbMachine.ItemsSource = itemsSource;
        }

        private void method_10()
        {
            int index = tabControl.SelectedIndex;
            btnBack.IsEnabled = OptionDialogTabs?.Any(tab => (int)tab < index) == true;
            btnNext.IsEnabled = OptionDialogTabs?.Any(tab => (int)tab > index && (int)tab < tabControl.ItemCount) == true;
            btnNext.IsDefault = btnNext.IsEnabled;
            btnUpdate.IsDefault = !btnNext.IsEnabled;
            if (IsLoaded && !btnNext.IsEnabled)
            {
                btnUpdate.Focus();
            }
        }

    }
}
