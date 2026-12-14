using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.CommonResources;
using SteelsCAM.Data;
using SteelsCAM.Data.Providers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcOptionDialog : UserControlBase, INotifyPropertyChanged, IComponentConnector
{
	public delegate void CloseWindowDelegate();

	private class Class2439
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

		public Class2439()
		{
			ExtraInfo = new ExtraInfo();
		}
	}

	[CompilerGenerated]
	private sealed class Class2440
	{
		public Configuration configuration_0;

		public UcOptionDialog ucOptionDialog_0;

		public bool method_0(KeyValuePair<int, double> keyValuePair_0)
		{
			return keyValuePair_0.Key == configuration_0.MaterialThicknessId;
		}
	}

	[CompilerGenerated]
	private sealed class Class2442
	{
		public int int_0;

		public bool method_0(CommonEnums.OptionDialogTabs optionDialogTabs_0)
		{
			return optionDialogTabs_0 == (CommonEnums.OptionDialogTabs)int_0;
		}

		public bool method_1(CommonEnums.OptionDialogTabs optionDialogTabs_0)
		{
			return optionDialogTabs_0 == (CommonEnums.OptionDialogTabs)int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2443
	{
		public SinglePartInfo singlePartInfo_0;

		public bool method_0(Class2439 class2439_0)
		{
			return class2439_0.Part == singlePartInfo_0.Part;
		}
	}

	[CompilerGenerated]
	private sealed class Class2444
	{
		public Class2443 class2443_0;

		public string string_0;

		public bool method_0(NestingShape nestingShape_0)
		{
			return nestingShape_0.ShapeFilePath == string_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2445
	{
		public StringBuilder stringBuilder_0;

		public UcOptionDialog ucOptionDialog_0;

		public void method_0(char char_0)
		{
			stringBuilder_0.Append(ucOptionDialog_0.method_42(char_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class2446
	{
		public TextCompositionEventArgs textCompositionEventArgs_0;

		public bool method_0(char char_0)
		{
			return char_0.ToString().Contains(textCompositionEventArgs_0.Text);
		}
	}

	private const string string_0 = "starwars";

	private BitmapSource pendingPdfLogo;

	private double double_0 = 1500.0 * CommonConstants.MMScan;

	private double double_1 = 3000.0 * CommonConstants.MMScan;

	private MaterialLeadSettingsDataProvider materialLeadSettingsDataProvider_0;

	private MaterialAlternativeLeadSettingsDataProvider materialAlternativeLeadSettingsDataProvider_0;

	private ResourceManager resourceManager_0 = CustomResourceManager.CResourceManager();

	private bool bool_0;

	private bool bool_1;

	private StockSheetInfo stockSheetInfo_0;

	private bool bool_2;

	private bool bool_3;

	private bool bool_4;

	private bool bool_5;

	private bool bool_6;

	private EventHandler eventHandler_0;

	public CloseWindowDelegate CloseWindowHandler;

	private double double_2;

	private double double_3;

	private bool bool_7 = true;

	public char[] InvalidFileNameChar;

	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	private bool bool_9;

	[CompilerGenerated]
	private bool bool_10;

	[CompilerGenerated]
	private bool bool_11;

	[CompilerGenerated]
	private bool bool_12;

	[CompilerGenerated]
	private WPFCamCanvas wpfcamCanvas_0;

	[CompilerGenerated]
	private bool bool_13;

	[CompilerGenerated]
	private CAMShapeTool camshapeTool_0;

	[CompilerGenerated]
	private bool bool_14;

	[CompilerGenerated]
	private bool bool_15;

	[CompilerGenerated]
	private string string_2;

	[CompilerGenerated]
	private List<CommonEnums.OptionDialogTabs> list_0;

	[CompilerGenerated]
	private List<IPartInfo> list_1;

	[CompilerGenerated]
	private List<Class2439> list_2;

	[CompilerGenerated]
	private static Func<CommonEnums.OptionDialogTabs, CommonEnums.OptionDialogTabs> func_0;

	[CompilerGenerated]
	private static Predicate<CommonEnums.OptionDialogTabs> predicate_0;

	public bool IsShowBevelTopChanged
	{
		[CompilerGenerated]
		get
		{
			return bool_10;
		}
		[CompilerGenerated]
		private set
		{
			bool_10 = value;
		}
	}

	public bool IsShowBevelSideChanged
	{
		[CompilerGenerated]
		get
		{
			return bool_11;
		}
		[CompilerGenerated]
		private set
		{
			bool_11 = value;
		}
	}

	public bool IsShowBevelBottomChanged
	{
		[CompilerGenerated]
		get
		{
			return bool_12;
		}
		[CompilerGenerated]
		private set
		{
			bool_12 = value;
		}
	}

	public WPFCamCanvas CamCanvas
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

	public bool IsLeadSettingsDialog
	{
		[CompilerGenerated]
		get
		{
			return bool_13;
		}
		[CompilerGenerated]
		set
		{
			bool_13 = value;
		}
	}

	private CAMShapeTool _SheetCamShape
	{
		[CompilerGenerated]
		get
		{
			return camshapeTool_0;
		}
		[CompilerGenerated]
		set
		{
			camshapeTool_0 = value;
		}
	}

	private bool _CanGenerate3DSheet
	{
		[CompilerGenerated]
		get
		{
			return bool_14;
		}
		[CompilerGenerated]
		set
		{
			bool_14 = value;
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

	public ItemCollection TabControlItems => tabControl.Items;

	public bool IsContinuous
	{
		[CompilerGenerated]
		get
		{
			return bool_15;
		}
		[CompilerGenerated]
		set
		{
			bool_15 = value;
		}
	}

	public double DistanceBwShapes => double.Parse(txtDistanceBetweenShapes.Text);

	public double CuttingOffset => double.Parse(txtCuttingOffset.Text);

	public double SheetWidth
	{
		get
		{
			return double_2;
		}
		set
		{
			double_2 = value;
			OnPropertyChanged("SheetWidth");
		}
	}

	public double SheetHeight
	{
		get
		{
			return double_3;
		}
		set
		{
			double_3 = value;
			OnPropertyChanged("SheetHeight");
		}
	}

	public bool IsNewTorch
	{
		get
		{
			return bool_7;
		}
		set
		{
			bool_7 = value;
			OnPropertyChanged("IsNewTorch");
		}
	}

	public double SheetLeftMargin => double.Parse(txtSheetLeftMargin.Text);

	public double SheetRightMargin => double.Parse(txtSheetRightMargin.Text);

	public double SheetTopMargin => double.Parse(txtSheetTopMargin.Text);

	public double SheetBottomMargin => double.Parse(txtSheetBottomMargin.Text);

	private string currentLanguage
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = value;
		}
	}

	private List<CommonEnums.OptionDialogTabs> OptionDialogTabs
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

	private List<IPartInfo> mPartInfos
	{
		[CompilerGenerated]
		get
		{
			return list_1;
		}
		[CompilerGenerated]
		set
		{
			list_1 = value;
		}
	}

	private List<Class2439> mPartInfosList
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

	public event PropertyChangedEventHandler PropertyChanged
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

	public UcOptionDialog()
	{
		InitializeComponent();
		foreach (Image diagram in new[] { imgStretegy, imgInnerStretegy, imgInnerStrategyIcon })
		{
			diagram.Loaded += ThemeIcon.Loaded;
			diagram.Unloaded += ThemeIcon.Unloaded;
		}
		txtSheetHeight.Text = double_0.ToString();
		txtSheetWidth.Text = double_1.ToString();
		SheetHeight = double_0;
		SheetWidth = double_1;
		method_35();
		DataContext = this;
	}

	private void method_0()
	{
		cmbMachine.ItemsSource = MachineMasterDataProvider.GetMachineMasterDataProvider().GetMachineMastersMachineNames();
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		bool_6 = false;
		if (CamCanvas != null)
		{
			CurrentApplicationMode = CamCanvas.CurrentApplicationMode;
		}
		materialLeadSettingsDataProvider_0 = MaterialLeadSettingsDataProvider.GetMaterialLeadSettingsDataProvider();
		materialAlternativeLeadSettingsDataProvider_0 = MaterialAlternativeLeadSettingsDataProvider.GetMaterialAlternativeLeadSettingsDataProvider();
		method_0();
		method_25();
		method_26(Resources);
		method_6();
		txtSheetWidth.Text = SheetWidth.ToString(CultureInfo.InvariantCulture);
		txtSheetHeight.Text = SheetHeight.ToString(CultureInfo.InvariantCulture);
		cmbLanguage.SelectionChanged += cmbLanguage_SelectionChanged;
		method_33();
		method_2();
		method_41();
		_CanGenerate3DSheet = true;
		method_40(null);
		bool_6 = true;
		LoadAutosaveWorkspace();
	}

	private void method_1(Visibility visibility_0)
	{
		tabSheetSize.Visibility = visibility_0;
		tabSheetMargins.Visibility = visibility_0;
		tabLeadInLeadOut.Visibility = visibility_0;
		tabDisplay.Visibility = visibility_0;
		tabPdfSettings.Visibility = visibility_0;
		tabOuterCuttingPathStrategy.Visibility = visibility_0;
		tabInnerCuttingPathStrategy.Visibility = visibility_0;
		tabObjectSnap.Visibility = visibility_0;
		tabBevelCut.Visibility = visibility_0;
		tabSheetPositionType.Visibility = visibility_0;
		tabTolerances.Visibility = visibility_0;
		tabFileManagement.Visibility = visibility_0;
		tabExcelSettings.Visibility = visibility_0;
	}

	private void method_2()
	{
		if (autosaveWorkspace || OptionDialogTabs == null || OptionDialogTabs.Count == 0)
		{
			return;
		}
		if (OptionDialogTabs.Count == 1)
		{
			btnBack.IsEnabled = false;
			btnNext.IsEnabled = false;
			return;
		}
		if (OptionDialogTabs.First() == (CommonEnums.OptionDialogTabs)tabControl.SelectedIndex)
		{
			btnBack.IsEnabled = false;
		}
		if (OptionDialogTabs.Last() == (CommonEnums.OptionDialogTabs)tabControl.SelectedIndex)
		{
			btnNext.IsEnabled = false;
			btnUpdate.Focus();
		}
	}

	public void LoadTabs(List<CommonEnums.OptionDialogTabs> list_3)
	{
		if (list_3 == null)
		{
			return;
		}
		method_1(Visibility.Collapsed);
		List<CommonEnums.OptionDialogTabs> collection = list_3.OrderBy((CommonEnums.OptionDialogTabs optionDialogTabs_0) => optionDialogTabs_0).ToList();
		OptionDialogTabs = new List<CommonEnums.OptionDialogTabs>();
		OptionDialogTabs.AddRange(collection);
		foreach (CommonEnums.OptionDialogTabs optionDialogTab in OptionDialogTabs)
		{
			switch (optionDialogTab)
			{
			case CommonEnums.OptionDialogTabs.Display:
				tabDisplay.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.PDFSettings:
				tabPdfSettings.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.ExcelExportSetting:
				tabExcelSettings.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.ObjectSnap:
				tabObjectSnap.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.SheetSize:
				tabSheetSize.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.SheetMargins:
				tabSheetMargins.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.LeadInLeadOut:
				tabLeadInLeadOut.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.BevelCut:
				tabBevelCut.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.OuterCuttingPathStrategy:
				tabOuterCuttingPathStrategy.Visibility = Visibility.Visible;
				pnlCommonCutStrategy.Visibility = Visibility.Collapsed;
				break;
			case CommonEnums.OptionDialogTabs.InnerCuttingPathStrategy:
				tabInnerCuttingPathStrategy.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.SheetPosition:
				tabSheetPositionType.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.Tolerances:
				tabTolerances.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.FileManagement:
				tabFileManagement.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.CuttingPathStrategyWithCommonCut:
				tabOuterCuttingPathStrategy.Visibility = Visibility.Visible;
				pnlCommonCutStrategy.Visibility = Visibility.Visible;
				break;
			case CommonEnums.OptionDialogTabs.All:
				method_1(Visibility.Visible);
				break;
			}
		}
		if (OptionDialogTabs == null || OptionDialogTabs.Count <= 0)
		{
			return;
		}
		if (OptionDialogTabs.Exists((CommonEnums.OptionDialogTabs optionDialogTabs_0) => optionDialogTabs_0 == CommonEnums.OptionDialogTabs.All))
		{
			tabControl.SelectedIndex = 0;
			return;
		}
		CommonEnums.OptionDialogTabs optionDialogTabs = OptionDialogTabs.First();
		if (optionDialogTabs == CommonEnums.OptionDialogTabs.CuttingPathStrategyWithCommonCut)
		{
			tabControl.SelectedIndex = 8;
		}
		else
		{
			tabControl.SelectedIndex = (int)optionDialogTabs;
		}
	}

	public void MakeTabDisableForInput(int int_0)
	{
		TabItem tabItem = tabControl.Items[int_0] as TabItem;
		foreach (System.Windows.Controls.TextBox item in smethod_0<System.Windows.Controls.TextBox>(tabItem.Content as DependencyObject))
		{
			item.IsEnabled = false;
		}
		foreach (System.Windows.Controls.ComboBox item2 in smethod_0<System.Windows.Controls.ComboBox>(tabItem.Content as DependencyObject))
		{
			item2.IsEnabled = false;
		}
	}

	public void MakeSheetOptionsDisable()
	{
		cmbMateril.IsEnabled = false;
		cmbMaterilType.IsEnabled = false;
		cmbThickness.IsEnabled = false;
	}

	public bool IsJobPreparation { get; set; }

	public bool TrySaveAllConfig()
	{
		if (!Configuration.TryCommitSettings(() =>
		{
			Configuration draft = Configuration.Clone();
			CaptureSettings(draft);
			if (IsJobPreparation)
			{
				Configuration.CommitJobSettings(CommonEnums.eApplicationMode.CAM, draft);
			}
			else
			{
				Configuration.CommitApplicationSettings(draft);
				Configuration.ReadAndUpdateLastJobConfig();
				Configuration.UnitConversionForAllByCurrentUnit(draft.MeasurementUnit);
			}
		}))
		{
			return false;
		}
		if (!bool_0 && !bool_1)
		{
			StockManager.RemoveSelection();
		}
		else
		{
			StockManager.SelectedSheetInfo = stockSheetInfo_0;
		}
		return true;
	}

	public void SetToleranceValueInTextBox(double double_4)
	{
		txtDetectErrorTolerance.Text = double_4.ToString();
	}

	public void SetSimulationKerfValueInDropDown(Configuration configuration_0)
	{
		if (cmbSimulationKurf == null || cmbSimulationKurf.Items == null)
		{
			return;
		}
		if (configuration_0.SimulationKerf < 0.0)
		{
			if (configuration_0.IsLaserMachine)
			{
				cmbSimulationKurf.SelectedIndex = 3;
			}
			else
			{
				cmbSimulationKurf.SelectedIndex = 0;
			}
		}
		if (configuration_0.SimulationKerfIsReal)
		{
			cmbSimulationKurf.SelectedIndex = 0;
			return;
		}
		foreach (ComboBoxItem item in (IEnumerable)cmbSimulationKurf.Items)
		{
			if (item.Content.ToString() == configuration_0.SimulationKerf.ToString())
			{
				cmbSimulationKurf.SelectedItem = item;
				break;
			}
		}
	}

	private void method_3()
	{
		cmbSimulationKurf.Items.Clear();
		ComboBoxItem comboBoxItem = new ComboBoxItem();
		comboBoxItem.SetResourceReference(ContentControl.ContentProperty, "Real");
		cmbSimulationKurf.Items.Add(comboBoxItem);
		CommonEnums.eMeasurementUnit eMeasurementUnit_ = (CommonEnums.eMeasurementUnit)Enum.Parse(typeof(CommonEnums.eMeasurementUnit), cmbMeasurementUnit.SelectedItem.ToString());
		for (int i = 1; i < 6; i++)
		{
			ComboBoxItem comboBoxItem2 = new ComboBoxItem();
			comboBoxItem2.Content = ShapeHelper.GetConvertedSimulationKerf(i, eMeasurementUnit_).ToString();
			cmbSimulationKurf.Items.Add(comboBoxItem2);
		}
		comboBoxItem.IsSelected = true;
	}

	private double method_4()
	{
		double result = 0.0;
		if (cmbMaterilType.SelectedItem == null)
		{
			return result;
		}
		char[] array = ((KeyValuePair<int, string>)cmbMaterilType.SelectedItem).Value.ToString().ToCharArray();
		if (array != null && array.Length != 0)
		{
			string text = string.Empty;
			double result2;
			for (int i = 0; i < array.Length && double.TryParse(array[i].ToString(), out result2); i++)
			{
				text += array[i];
			}
			if (string.IsNullOrEmpty(text.Trim()))
			{
				return result;
			}
			return Convert.ToDouble(text);
		}
		return result;
	}

	private void CaptureSettings(Configuration configuration)
	{
		configuration.MachineId = CurrentMachineId;
		configuration.MaterialId = CurrentMaterialId;
		configuration.MaterialTypeId = CurrentMaterialTypeId;
		configuration.MaterialThicknessId = CurrentMaterialThicknessId;
		if (!IsJobPreparation)
		{
			configuration.AllowLeadOutsideSheet = chkAllowLeadInOutPointOutsideCanvas.IsChecked.Value;
			configuration.UseLeadSettingsFromDatabase = true;
			configuration.DoNotShowUseManualLeadInLeadOutSettingsWarning = bool_5;
			configuration.UseManualLeadInLeadOutSettings = chkManualLeadInput.IsChecked.Value;
			configuration.LeadInOutThickness = udLeadThickness.Value.Value;
		}
		configuration.SheetLeftMargin = Convert.ToDouble(txtSheetLeftMargin.Text);
		configuration.SheetTopMargin = Convert.ToDouble(txtSheetTopMargin.Text);
		configuration.SheetRightMargin = Convert.ToDouble(txtSheetRightMargin.Text);
		configuration.SheetBottomMargin = Convert.ToDouble(txtSheetBottomMargin.Text);
		configuration.DistanceBetweenShapes = Convert.ToDouble(txtDistanceBetweenShapes.Text);
		configuration.SheetWidth = Convert.ToDouble(txtSheetWidth.Text);
		configuration.SheetHeight = Convert.ToDouble(txtSheetHeight.Text);
		if (chkUseOffsetFromDatabase.IsChecked == true)
		{
			configuration.CuttingOffset = txtCuttingOffset.Text.Trim().ConvertToDoubleSafe();
		}
		else
		{
			MaterialThickness materialThickness = new MaterialThickness();
			configuration.CuttingOffset = materialThickness.GetOffSetValueforSelectedThicknessId(configuration.MaterialThicknessId).ConvertToDouble();
		}
		configuration.UseOffsetFromDatabase = !chkUseOffsetFromDatabase.IsChecked.Value;
		configuration.GenerateLeadOppositeToCuttingStrategy = chkGenerateLeadOppositeToCuttingStrategy.IsChecked.Value;
		if (rbtnOuterStrategy2.IsChecked.Value)
		{
			configuration.CuttingStrategy = CommonEnums.CuttingStrategy.Strategy2;
		}
		else if (rbtnOuterStrategy3.IsChecked.Value)
		{
			configuration.CuttingStrategy = CommonEnums.CuttingStrategy.Strategy3;
		}
		else if (rbtnOuterStrategy4.IsChecked.Value)
		{
			configuration.CuttingStrategy = CommonEnums.CuttingStrategy.Strategy4;
		}
		else
		{
			configuration.CuttingStrategy = CommonEnums.CuttingStrategy.Strategy1;
		}
		if (rbOuterXPlusYPlus.IsChecked == true)
		{
			configuration.XAxisDirection = CommonEnums.AxisDirection.Positive;
			configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
		}
		else if (rbOuterXPlusYMinus.IsChecked == true)
		{
			configuration.XAxisDirection = CommonEnums.AxisDirection.Positive;
			configuration.YAxisDirection = CommonEnums.AxisDirection.Negetive;
		}
		else if (rbOuterXMinusYPlus.IsChecked == true)
		{
			configuration.XAxisDirection = CommonEnums.AxisDirection.Negetive;
			configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
		}
		else if (rbOuterXMinusYMinus.IsChecked == true)
		{
			configuration.XAxisDirection = CommonEnums.AxisDirection.Negetive;
			configuration.YAxisDirection = CommonEnums.AxisDirection.Negetive;
		}
		if (rbtnSliceCut.IsChecked == true)
		{
			configuration.CommonCutStrategy = CommonEnums.CommonCutType.SliceCut;
		}
		else if (rbtnPartCut.IsChecked == true)
		{
			configuration.CommonCutStrategy = CommonEnums.CommonCutType.PartByPartCut;
		}
		if (rbtnInnerStrategy2.IsChecked.Value)
		{
			configuration.InnerCuttingStrategy = CommonEnums.CuttingStrategy.Strategy2;
		}
		else if (rbtnInnerStrategy3.IsChecked.Value)
		{
			configuration.InnerCuttingStrategy = CommonEnums.CuttingStrategy.Strategy3;
		}
		else if (rbtnInnerStrategy4.IsChecked.Value)
		{
			configuration.InnerCuttingStrategy = CommonEnums.CuttingStrategy.Strategy4;
		}
		else if (rbtnInnerStrategy5.IsChecked.Value)
		{
			configuration.InnerCuttingStrategy = CommonEnums.CuttingStrategy.Strategy5;
		}
		else
		{
			configuration.InnerCuttingStrategy = CommonEnums.CuttingStrategy.Strategy1;
		}
		if (rbInnerXPlusYPlus.IsChecked == true)
		{
			configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Positive;
			configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Positive;
		}
		else if (rbInnerXPlusYMinus.IsChecked == true)
		{
			configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Positive;
			configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Negetive;
		}
		else if (rbInnerXMinusYPlus.IsChecked == true)
		{
			configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Negetive;
			configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Positive;
		}
		else if (rbInnerXMinusYMinus.IsChecked == true)
		{
			configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Negetive;
			configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Negetive;
		}
		if (IsJobPreparation)
		{
			if (cmbMachine.SelectedItem is KeyValuePair<int, string> machine)
			{
				configuration.IsLaserMachine = CommonConstants.MachineTypes.IsLaserMachine(machine.Value);
			}
			if (configuration.SimulationKerfIsReal)
			{
				configuration.SimulationKerf = configuration.CuttingOffset;
			}
			return;
		}
		configuration.DrawingColor = cpDWColorGallery.SelectedColor ?? configuration.DrawingColor;
		configuration.BackgroundColor = cpBGColorGallery.SelectedColor ?? configuration.BackgroundColor;
		configuration.SelectedObjectColor = cpSelColorGallery.SelectedColor ?? configuration.SelectedObjectColor;
		configuration.MarkingColor = cpMarColorGallery.SelectedColor ?? configuration.MarkingColor;
		configuration.OpenShapeColor = cpOpenShapeColorGallery.SelectedColor ?? configuration.OpenShapeColor;
		configuration.ToolPathColor = cpToolPathColorGallery.SelectedColor ?? configuration.ToolPathColor;
		configuration.RemnantColor = cpRemnantColorGallery.SelectedColor ?? configuration.RemnantColor;
		configuration.InvalidRemnantColor = cpInvalidRemnantColorGallery.SelectedColor ?? configuration.InvalidRemnantColor;
		configuration.SnapPointColor = cpSnapPointColorGallery.SelectedColor ?? configuration.SnapPointColor;
		configuration.AcquiredSnapPointColor = cpAcquiredSnapPointColorGallery.SelectedColor ?? configuration.AcquiredSnapPointColor;
		configuration.TrackLineColor = cpTrackLineColorGallery.SelectedColor ?? configuration.TrackLineColor;
		configuration.LeadInColor = cpLeadInColorGallery.SelectedColor ?? configuration.LeadInColor;
		configuration.LeadOutColor = cpLeadOutColorGallery.SelectedColor ?? configuration.LeadOutColor;
		configuration.DimensionColor = cpDimensionColorGallery.SelectedColor ?? configuration.DimensionColor;
		configuration.GuideLineColor = cpGuideLineColorGallery.SelectedColor ?? configuration.GuideLineColor;
		configuration.PiercingHoleColor = cpPiercingHoleColorGallery.SelectedColor ?? configuration.PiercingHoleColor;
		configuration.BevelPiercingHoleColor = cpBevelPiercingHoleColorGallery.SelectedColor ?? configuration.BevelPiercingHoleColor;
		configuration.ZeroPiercingHoleColor = cpZeroPiercingHoleColorGallery.SelectedColor ?? configuration.ZeroPiercingHoleColor;
		configuration.CrossHairLinesColor = cpCrossHairLinesColorGallery.SelectedColor ?? configuration.CrossHairLinesColor;
		configuration.TopBevelColor = cpTopBevelColorGallery.SelectedColor ?? configuration.TopBevelColor;
		configuration.BottomBevelColor = cpBottomBevelColorGallery.SelectedColor ?? configuration.BottomBevelColor;
		configuration.CutEdgeColor = cpCutEdgeColorGallery.SelectedColor ?? configuration.CutEdgeColor;
		configuration.NotCutEdgeColor = cpNotCutEdgeColorGallery.SelectedColor ?? configuration.NotCutEdgeColor;
		if (configuration.SnapPointSettings == null)
		{
			configuration.SnapPointSettings = new SnapPointSettings(bool_0: true);
		}
		configuration.SnapPointSettings.VertexSnapPointEnable = cbVertexSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.MidPointSnapPointEnable = cbMidSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.IntersectSnapPointEnable = cbIntersectSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.CenterSnapPointEnable = cbCenterSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.QuadrantSnapPointEnable = cbQuadrantSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.DivisionSnapPointEnable = cbDivisionSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.PerpendicularSnapPointEnable = cbPerpendicularSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.TangentSnapPointEnable = cbTangentSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.NearestSnapPointEnable = cbNearestSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.NodeSnapPointEnable = cbNodeSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.TemporaryTrackSnapPointEnable = cbTemporaryTrackSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.ExtensionSnapPointEnable = cbExtensionSnapPoint.IsChecked.Value;
		configuration.SnapPointSettings.IsAcquisitionModeAutomatic = rbAutomatic.IsChecked.Value;
		configuration.SnapPointSettings.TrackOrthogonallyOnly = rbTrackOrthogonalOnly.IsChecked.Value;
		configuration.SnapPointSettings.IncrementAngles = ((lbIncrementTrackAngles.Items == null || lbIncrementTrackAngles.Items.Count == 0) ? new List<double>() : lbIncrementTrackAngles.Items.Cast<double>().ToList());
		if (txtPolarDistance != null && !string.IsNullOrEmpty(txtPolarDistance.Text))
		{
			configuration.SnapPointSettings.PolarDistance = txtPolarDistance.Text.ConvertToDoubleSafe();
		}
		string previousPdfLogo = configuration.PdfExportSettings?.GetCustomerLogoLocalValue() ?? string.Empty;
		configuration.PdfExportSettings = PdfExportSettings.GetDefaultPdfExportSettings();
		configuration.PdfExportSettings.IsFillColorAllowed = chbIsFillColorAllowed.IsChecked ?? false;
		configuration.PdfExportSettings.IsDrawToolPathAllowed = chbIsDrawToolPathAllowed.IsChecked ?? false;
		configuration.PdfExportSettings.IsAddNumbersAllowed = chbIsAddNumbersAllowed.IsChecked ?? false;
		configuration.PdfExportSettings.ShowCuttingCost = chbShowCost.IsChecked ?? false;
		configuration.PdfExportSettings.ShowTotalCutList = chbTotalCutList.IsChecked ?? false;
		configuration.PdfExportSettings.ShowExtraCutting = chbShowExtraCutting.IsChecked ?? false;
		configuration.PdfExportSettings.ShowOnlyLeadGeneratedParts = chbShowOnlyLeadGeneratedObjects.IsChecked ?? false;
		configuration.PdfExportSettings.SavePdfSeparately = chbSavePdfSeparately.IsChecked ?? false;
		configuration.PdfExportSettings.ShowPartBarcodeCode = chbShowPartBarcode.IsChecked ?? false;
		configuration.PdfExportSettings.ShowPartCuttingTime = chbPartCuttingTime.IsChecked ?? false;
		configuration.PdfExportSettings.ShowLeadInOutCuttingTime = chbLeadInOutTime.IsChecked ?? false;
		configuration.PdfExportSettings.ShowRapidTraverseTime = chbRapidTraverseTime.IsChecked ?? false;
		configuration.PdfExportSettings.NumbersFillColor = cpPdfNumberColor.SelectedColor.GetValueOrDefault();
		configuration.PdfExportSettings.CustomerName = txtCustomerName.Text;
		configuration.PdfExportSettings.CustomerLogo = SaveSelectedPdfLogo(previousPdfLogo);
		configuration.PdfExportSettings.ShowTotalJobList = chbPdfShowTotalJobList.IsChecked ?? false;
		configuration.PdfExportSettings.IsAddNumberCounterForFileName = chkAddNumberCounterForFileName.IsChecked ?? true;
		configuration.PdfExportSettings.IsExcludeFirstFileFromCounting = chkExcludeFirstfileFromCounting.IsChecked ?? false;
		configuration.PdfExportSettings.FileCounterV7 = (string.IsNullOrEmpty(txtFileCounter.Text.Trim()) ? 1 : (Convert.ToInt32(txtFileCounter.Text.Trim()).Equals(0) ? 1 : Convert.ToInt32(txtFileCounter.Text.Trim())));
		configuration.PdfExportSettings.SymbolBetweenFileNameAndNumber = txtSymbolBetweenFileNameAndNumber.Text.Trim();
		configuration.ExcelExportSettings = PdfExportSettings.GetDefaultPdfExportSettings();
		configuration.ExcelExportSettings.IsFillColorAllowed = chbExIsFillColorAllowed.IsChecked ?? false;
		configuration.ExcelExportSettings.IsDrawToolPathAllowed = chbExIsDrawToolPathAllowed.IsChecked ?? false;
		configuration.ExcelExportSettings.IsAddNumbersAllowed = chbExIsAddNumbersAllowed.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowCuttingCost = chbExShowCost.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowTotalCutList = chbExTotalCutList.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowExtraCutting = chbExShowExtraCutting.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowOnlyLeadGeneratedParts = chbExShowOnlyLeadGeneratedObjects.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowPartBarcodeCode = chbExShowPartBarcode.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowPartCuttingTime = chbExPartCuttingTime.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowLeadInOutCuttingTime = chbExLeadInOutTime.IsChecked ?? false;
		configuration.ExcelExportSettings.ShowRapidTraverseTime = chbExRapidTraverseTime.IsChecked ?? false;
		configuration.ExcelExportSettings.NumbersFillColor = cpExcelNumberColor.SelectedColor.GetValueOrDefault();
		configuration.ExcelExportSettings.ShowTotalJobList = chbExShowTotalJobList.IsChecked ?? false;
		configuration.ExcelExportSettings.SavePdfSeparately = chbSaveExcelSeparately.IsChecked ?? false;
		configuration.IsRulerVisible = chkShowRuler.IsChecked ?? false;
		configuration.IsCrossHairLinesVisible = chkShowCrossHairLines.IsChecked ?? false;
		configuration.IsReverseZoom = chkReverseZoom.IsChecked ?? false;
		configuration.RotationAngle = double.Parse(txtRotationAngle.Text);
		configuration.ExportDirectoryPath = ApplicationExtensions.NestedJobsDirectory(txtExportDirectoryPath.Text);
		configuration.SheetStockHoldingDirectoryPath = ApplicationExtensions.NestedJobsDirectory(txtNestFileLocation.Text.Trim());
		configuration.EssiDistanceTolerance = double.Parse(txtEssiDistanceTolerance.Text);
		configuration.PointRadius = double.Parse(txtPointRadius.Text);
		configuration.ZoomFactor = int.Parse(txtZoomFactor.Text);
		if (cmbRulerStyle.SelectedIndex == 0)
		{
			configuration.RulerStyle = CommonEnums.RulerStyle.Thin;
		}
		else if (cmbRulerStyle.SelectedIndex == 1)
		{
			configuration.RulerStyle = CommonEnums.RulerStyle.Thick;
		}
		configuration.BevelSetting.WorkDistance = Convert.ToDouble(txtWorkDistance.Text.Trim());
		configuration.BevelSetting.CuttingAmperage = method_4();
		configuration.BevelSetting.HeightControl = chkHeightControl.IsChecked.Value;
		configuration.ShowBevelTopObjects = chkShowTopBevelObjects.IsChecked ?? false;
		configuration.ShowBevelSideObjects = chkShowSideBevelObjects.IsChecked ?? false;
		configuration.ShowBevelBottomObjects = chkShowBottomBevelObjects.IsChecked ?? false;
		configuration.IsFillPartsWithColor = chkIsFillPartsDisplay.IsChecked ?? false;
		if (chkNewTorchType.IsChecked.Value)
		{
			configuration.IsNewTorch = true;
		}
		else
		{
			configuration.IsNewTorch = false;
		}
		configuration.EssiCodeXYTolerance = txtEssiTolerance.Text.Trim().ConvertToDoubleSafe().RoundToSmallPrecision();
		CommonEnums.eLanguare eLanguare = (CommonEnums.eLanguare)Enum.Parse(typeof(CommonEnums.eLanguare), cmbLanguage.SelectedValue.ToString());
		if (eLanguare != configuration.CurrentLanguage)
		{
			configuration.CurrentLanguage = eLanguare;
		}
		currentLanguage = cmbLanguage.SelectedValue.ToString();
		if (!configuration.DoNotUseMicroJointThicknessFromDatabase)
		{
			MaterialThickness materialThickness2 = new MaterialThickness();
			float microJointThicknessValueByThicknessIdAndTypeId = materialThickness2.GetMicroJointThicknessValueByThicknessIdAndTypeId(configuration.MaterialTypeId, configuration.MaterialThicknessId);
			configuration.MicroJointLength = microJointThicknessValueByThicknessIdAndTypeId;
		}
		method_39();
		if (cmbMachine.SelectedItem != null)
		{
			KeyValuePair<int, string> keyValuePair = (KeyValuePair<int, string>)cmbMachine.SelectedItem;
			if (!string.IsNullOrEmpty(keyValuePair.Value))
			{
				configuration.IsLaserMachine = CommonConstants.MachineTypes.IsLaserMachine(keyValuePair.Value.ToString());
			}
		}
		double cuttingOffset = configuration.CuttingOffset;
		double result = 0.0;
		object content = (cmbSimulationKurf.SelectedItem as ComboBoxItem).Content;
		bool flag = double.TryParse(content.ToString(), out result);
		configuration.SimulationKerf = (flag ? result : cuttingOffset);
		configuration.SimulationKerfIsReal = !flag;
		configuration.ConvertToArcsTolerance = txtConvertToArcsTolerance.Text.ConvertToDoubleSafe();
		configuration.ToleranceValue = txtDetectErrorTolerance.Text.ConvertToDoubleSafe();
		configuration.ReduceNodesTolerance = txtReduceNodesTolerance.Text.ConvertToDoubleSafe();
		double num = txtCAxis.Text.Trim().ConvertToDoubleSafe();
		configuration.PipeCAxis = ((num < -90.0 || num > 450.0) ? (num % 360.0) : num);
		if (configuration.PipeCAxis < -90.0)
		{
			configuration.PipeCAxis = -90.0;
		}
		configuration.PipeMinDAxis = txtDAxisMinvalue.Text.Trim().ConvertToDoubleSafe();
		configuration.PipeMaxDAxis = txtDAxisMaxvalue.Text.Trim().ConvertToDoubleSafe();
		configuration.PipeSegmentLength = txtSegmentLength.Text.Trim().ConvertToDoubleSafe();
		configuration.PipeZeroLeadInOut = chkZeroLeadInOut.IsChecked ?? true;
		double num2 = txtDAIBValue.Text.Trim().ConvertToDoubleSafe();
		configuration.DAngleIncreaseByValue = ((num2 <= 0.0) ? configuration.DAngleIncreaseByValue : num2);
		configuration.MergeLinesHavingSameDAngle = chkMergeLinesHavingSameDangle.IsChecked ?? false;
		CommonEnums.eMeasurementUnit eMeasurementUnit = (CommonEnums.eMeasurementUnit)Enum.Parse(typeof(CommonEnums.eMeasurementUnit), cmbMeasurementUnit.SelectedItem.ToString());
		if (eMeasurementUnit != configuration.MeasurementUnit)
		{
			configuration.SetDraftMeasurementUnit(eMeasurementUnit);
			configuration.SimulationKerf = (flag ? result : configuration.CuttingOffset);
		}
		leadSettings.Save(configuration.UseManualLeadInLeadOutSettings);
		IsShowBevelTopChanged = bool_2 != configuration.ShowBevelTopObjects;
		IsShowBevelSideChanged = bool_3 != configuration.ShowBevelSideObjects;
		IsShowBevelBottomChanged = bool_4 != configuration.ShowBevelBottomObjects;
	}

	private void method_6()
	{
		Configuration configuration_0 = Configuration.Clone();
		bool flag = false;
		txtSheetLeftMargin.Text = configuration_0.SheetLeftMargin.ToString();
		txtSheetTopMargin.Text = configuration_0.SheetTopMargin.ToString();
		txtSheetRightMargin.Text = configuration_0.SheetRightMargin.ToString();
		txtSheetBottomMargin.Text = configuration_0.SheetBottomMargin.ToString();
		txtDistanceBetweenShapes.Text = configuration_0.DistanceBetweenShapes.ToString();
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
		leadSettings.Load(configuration_0.DefaultLeadSettings, configuration_0.AlternativeLeadSettings, configuration_0.MaterialThicknessId);
		chkAllowLeadInOutPointOutsideCanvas.IsChecked = configuration_0.AllowLeadOutsideSheet;
		if (!configuration_0.UseLeadSettingsFromDatabase)
		{
			configuration_0.UseLeadSettingsFromDatabase = true;
		}
		chkUseLeadSettingsFromDB.IsChecked = configuration_0.UseLeadSettingsFromDatabase;
		udLeadThickness.Value = configuration_0.LeadInOutThickness;
		txtCuttingOffset.Text = Convert.ToString(configuration_0.CuttingOffset);
		txtCuttingOffset.IsEnabled = !configuration_0.UseOffsetFromDatabase;
		txtDAIBValue.Text = configuration_0.DAngleIncreaseByValue.ToString();
		chkMergeLinesHavingSameDangle.IsChecked = configuration_0.MergeLinesHavingSameDAngle;
		bool_5 = configuration_0.DoNotShowUseManualLeadInLeadOutSettingsWarning;
		chkUseOffsetFromDatabase.IsChecked = !configuration_0.UseOffsetFromDatabase;
		chkManualLeadInput.IsChecked = configuration_0.UseManualLeadInLeadOutSettings;
		if (!chkManualLeadInput.IsChecked.Value)
		{
			method_38(chkManualLeadInput.IsChecked.Value);
		}
		SheetWidth = configuration_0.SheetWidth.RoundToThreePrecision();
		SheetHeight = configuration_0.SheetHeight.RoundToThreePrecision();
		chkGenerateLeadOppositeToCuttingStrategy.IsChecked = configuration_0.GenerateLeadOppositeToCuttingStrategy;
		switch (configuration_0.CuttingStrategy)
		{
		case CommonEnums.CuttingStrategy.Strategy1:
			rbtnOuterStrategy1.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy2:
			rbtnOuterStrategy2.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy3:
			rbtnOuterStrategy3.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy4:
			rbtnOuterStrategy4.IsChecked = true;
			break;
		}
		if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			rbOuterXPlusYPlus.IsChecked = true;
		}
		else if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Negetive)
		{
			rbOuterXPlusYMinus.IsChecked = true;
		}
		else if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			rbOuterXMinusYPlus.IsChecked = true;
		}
		else if (configuration_0.XAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.YAxisDirection == CommonEnums.AxisDirection.Negetive)
		{
			rbOuterXMinusYMinus.IsChecked = true;
		}
		if (configuration_0.CommonCutStrategy == CommonEnums.CommonCutType.SliceCut)
		{
			rbtnSliceCut.IsChecked = true;
		}
		else
		{
			rbtnPartCut.IsChecked = true;
		}
		switch (configuration_0.InnerCuttingStrategy)
		{
		case CommonEnums.CuttingStrategy.Strategy1:
			rbtnInnerStrategy1.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy2:
			rbtnInnerStrategy2.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy3:
			rbtnInnerStrategy3.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy4:
			rbtnInnerStrategy4.IsChecked = true;
			break;
		case CommonEnums.CuttingStrategy.Strategy5:
			rbtnInnerStrategy5.IsChecked = true;
			break;
		}
		if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			rbInnerXPlusYPlus.IsChecked = true;
		}
		else if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Positive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Negetive)
		{
			rbInnerXPlusYMinus.IsChecked = true;
		}
		else if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Positive)
		{
			rbInnerXMinusYPlus.IsChecked = true;
		}
		else if (configuration_0.InnerXAxisDirection == CommonEnums.AxisDirection.Negetive && configuration_0.InnerYAxisDirection == CommonEnums.AxisDirection.Negetive)
		{
			rbInnerXMinusYMinus.IsChecked = true;
		}
		cpDWColorGallery.SelectedColor = configuration_0.DrawingColor;
		cpBGColorGallery.SelectedColor = configuration_0.BackgroundColor;
		cpSelColorGallery.SelectedColor = configuration_0.SelectedObjectColor;
		cpMarColorGallery.SelectedColor = configuration_0.MarkingColor;
		cpOpenShapeColorGallery.SelectedColor = configuration_0.OpenShapeColor;
		cpToolPathColorGallery.SelectedColor = configuration_0.ToolPathColor;
		cpRemnantColorGallery.SelectedColor = configuration_0.RemnantColor;
		cpInvalidRemnantColorGallery.SelectedColor = configuration_0.InvalidRemnantColor;
		cpSnapPointColorGallery.SelectedColor = configuration_0.SnapPointColor;
		cpTrackLineColorGallery.SelectedColor = configuration_0.TrackLineColor;
		cpAcquiredSnapPointColorGallery.SelectedColor = configuration_0.AcquiredSnapPointColor;
		cpLeadInColorGallery.SelectedColor = configuration_0.LeadInColor;
		cpLeadOutColorGallery.SelectedColor = configuration_0.LeadOutColor;
		cpDimensionColorGallery.SelectedColor = configuration_0.DimensionColor;
		cpGuideLineColorGallery.SelectedColor = configuration_0.GuideLineColor;
		cpPiercingHoleColorGallery.SelectedColor = configuration_0.PiercingHoleColor;
		cpBevelPiercingHoleColorGallery.SelectedColor = configuration_0.BevelPiercingHoleColor;
		cpZeroPiercingHoleColorGallery.SelectedColor = configuration_0.ZeroPiercingHoleColor;
		cpCrossHairLinesColorGallery.SelectedColor = configuration_0.CrossHairLinesColor;
		cpTopBevelColorGallery.SelectedColor = configuration_0.TopBevelColor;
		cpBottomBevelColorGallery.SelectedColor = configuration_0.BottomBevelColor;
		cpCutEdgeColorGallery.SelectedColor = configuration_0.CutEdgeColor;
		cpNotCutEdgeColorGallery.SelectedColor = configuration_0.NotCutEdgeColor;
		chbIsFillColorAllowed.IsChecked = configuration_0.PdfExportSettings.IsFillColorAllowed;
		chbIsDrawToolPathAllowed.IsChecked = configuration_0.PdfExportSettings.IsDrawToolPathAllowed;
		chbIsAddNumbersAllowed.IsChecked = configuration_0.PdfExportSettings.IsAddNumbersAllowed;
		chbShowCost.IsChecked = configuration_0.PdfExportSettings.ShowCuttingCost;
		chbTotalCutList.IsChecked = configuration_0.PdfExportSettings.ShowTotalCutList;
		chbShowExtraCutting.IsChecked = configuration_0.PdfExportSettings.ShowExtraCutting;
		chbShowOnlyLeadGeneratedObjects.IsChecked = configuration_0.PdfExportSettings.ShowOnlyLeadGeneratedParts;
		chbSavePdfSeparately.IsChecked = configuration_0.PdfExportSettings.SavePdfSeparately;
		chbShowPartBarcode.IsChecked = configuration_0.PdfExportSettings.ShowPartBarcodeCode;
		chbPartCuttingTime.IsChecked = configuration_0.PdfExportSettings.ShowPartCuttingTime;
		chbLeadInOutTime.IsChecked = configuration_0.PdfExportSettings.ShowLeadInOutCuttingTime;
		chbRapidTraverseTime.IsChecked = configuration_0.PdfExportSettings.ShowRapidTraverseTime;
		cpPdfNumberColor.SelectedColor = configuration_0.PdfExportSettings.NumbersFillColor;
		txtCustomerName.Text = configuration_0.PdfExportSettings.CustomerName;
		pendingPdfLogo = null;
		imgLogo.Source = configuration_0.PdfExportSettings.LoadLogoPreview();
		chbPdfShowTotalJobList.IsChecked = configuration_0.PdfExportSettings.ShowTotalJobList;
		chkAddNumberCounterForFileName.IsChecked = configuration_0.PdfExportSettings.IsAddNumberCounterForFileName;
		chkExcludeFirstfileFromCounting.IsChecked = configuration_0.PdfExportSettings.IsExcludeFirstFileFromCounting;
		txtSymbolBetweenFileNameAndNumber.Text = configuration_0.PdfExportSettings.SymbolBetweenFileNameAndNumber;
		txtFileCounter.Text = configuration_0.PdfExportSettings.FileCounterV7.ToString();
		chbExIsFillColorAllowed.IsChecked = configuration_0.ExcelExportSettings.IsFillColorAllowed;
		chbExIsDrawToolPathAllowed.IsChecked = configuration_0.ExcelExportSettings.IsDrawToolPathAllowed;
		chbExIsAddNumbersAllowed.IsChecked = configuration_0.ExcelExportSettings.IsAddNumbersAllowed;
		chbExShowCost.IsChecked = configuration_0.ExcelExportSettings.ShowCuttingCost;
		chbExTotalCutList.IsChecked = configuration_0.ExcelExportSettings.ShowTotalCutList;
		chbExShowExtraCutting.IsChecked = configuration_0.ExcelExportSettings.ShowExtraCutting;
		chbExShowOnlyLeadGeneratedObjects.IsChecked = configuration_0.ExcelExportSettings.ShowOnlyLeadGeneratedParts;
		chbExShowPartBarcode.IsChecked = configuration_0.ExcelExportSettings.ShowPartBarcodeCode;
		chbExPartCuttingTime.IsChecked = configuration_0.ExcelExportSettings.ShowPartCuttingTime;
		chbExLeadInOutTime.IsChecked = configuration_0.ExcelExportSettings.ShowLeadInOutCuttingTime;
		chbExRapidTraverseTime.IsChecked = configuration_0.ExcelExportSettings.ShowRapidTraverseTime;
		cpExcelNumberColor.SelectedColor = configuration_0.ExcelExportSettings.NumbersFillColor;
		chbExShowTotalJobList.IsChecked = configuration_0.ExcelExportSettings.ShowTotalJobList;
		chbSaveExcelSeparately.IsChecked = configuration_0.ExcelExportSettings.SavePdfSeparately;
		chkIsFillPartsDisplay.IsChecked = configuration_0.IsFillPartsWithColor;
		chkShowRuler.IsChecked = configuration_0.IsRulerVisible;
		chkShowCrossHairLines.IsChecked = configuration_0.IsCrossHairLinesVisible;
		chkReverseZoom.IsChecked = configuration_0.IsReverseZoom;
		switch (configuration_0.RulerStyle)
		{
		case CommonEnums.RulerStyle.Thin:
			cmbRulerStyle.SelectedIndex = 0;
			break;
		case CommonEnums.RulerStyle.Thick:
			cmbRulerStyle.SelectedIndex = 1;
			break;
		}
		txtRotationAngle.Text = configuration_0.RotationAngle.ToString();
		txtExportDirectoryPath.Text = configuration_0.ExportDirectoryPath;
		txtNestFileLocation.Text = configuration_0.SheetStockHoldingDirectoryPath;
		txtEssiDistanceTolerance.Text = configuration_0.EssiDistanceTolerance.ToString();
		txtPointRadius.Text = configuration_0.PointRadius.ToString();
		txtZoomFactor.Text = configuration_0.ZoomFactor.ToString();
		cmbMeasurementUnit.SelectedIndex = configuration_0.MeasurementUnit.ConvertToInt16Safe();
		currentLanguage = configuration_0.CurrentLanguage.ToString();
		cmbLanguage.SelectedValue = currentLanguage;
		if (configuration_0.SnapPointSettings != null)
		{
			cbVertexSnapPoint.IsChecked = configuration_0.SnapPointSettings.VertexSnapPointEnable;
			cbMidSnapPoint.IsChecked = configuration_0.SnapPointSettings.MidPointSnapPointEnable;
			cbIntersectSnapPoint.IsChecked = configuration_0.SnapPointSettings.IntersectSnapPointEnable;
			cbCenterSnapPoint.IsChecked = configuration_0.SnapPointSettings.CenterSnapPointEnable;
			cbQuadrantSnapPoint.IsChecked = configuration_0.SnapPointSettings.QuadrantSnapPointEnable;
			cbDivisionSnapPoint.IsChecked = configuration_0.SnapPointSettings.DivisionSnapPointEnable;
			cbPerpendicularSnapPoint.IsChecked = configuration_0.SnapPointSettings.PerpendicularSnapPointEnable;
			cbTangentSnapPoint.IsChecked = configuration_0.SnapPointSettings.TangentSnapPointEnable;
			cbNearestSnapPoint.IsChecked = configuration_0.SnapPointSettings.NearestSnapPointEnable;
			cbNodeSnapPoint.IsChecked = configuration_0.SnapPointSettings.NodeSnapPointEnable;
			cbTemporaryTrackSnapPoint.IsChecked = configuration_0.SnapPointSettings.TemporaryTrackSnapPointEnable;
			cbExtensionSnapPoint.IsChecked = configuration_0.SnapPointSettings.ExtensionSnapPointEnable;
			if (configuration_0.SnapPointSettings.IsAcquisitionModeAutomatic)
			{
				rbAutomatic.IsChecked = true;
			}
			else
			{
				rbShiftToAcquire.IsChecked = true;
			}
			if (configuration_0.SnapPointSettings.TrackOrthogonallyOnly)
			{
				rbTrackOrthogonalOnly.IsChecked = true;
			}
			else
			{
				rbTrackAllPolarAngles.IsChecked = true;
			}
			List<double> incrementAngles = configuration_0.SnapPointSettings.IncrementAngles;
			if (incrementAngles != null && incrementAngles.Count > 0)
			{
				incrementAngles.Distinct().ToList().ForEach((double double_4) =>
				{
					lbIncrementTrackAngles.Items.Add(double_4);
				});
			}
			txtPolarDistance.Text = configuration_0.SnapPointSettings.PolarDistance.RoundToSmallPrecision().ToString(CultureInfo.InvariantCulture);
		}
		else
		{
			method_36(bool_16: true);
			configuration_0.SnapPointSettings = new SnapPointSettings(bool_0: true)
			{
				VertexSnapPointEnable = cbVertexSnapPoint.IsChecked.Value,
				MidPointSnapPointEnable = cbMidSnapPoint.IsChecked.Value,
				IntersectSnapPointEnable = cbIntersectSnapPoint.IsChecked.Value,
				CenterSnapPointEnable = cbCenterSnapPoint.IsChecked.Value,
				QuadrantSnapPointEnable = cbQuadrantSnapPoint.IsChecked.Value,
				DivisionSnapPointEnable = cbDivisionSnapPoint.IsChecked.Value,
				PerpendicularSnapPointEnable = cbPerpendicularSnapPoint.IsChecked.Value,
				TangentSnapPointEnable = cbTangentSnapPoint.IsChecked.Value,
				NearestSnapPointEnable = cbNearestSnapPoint.IsChecked.Value,
				NodeSnapPointEnable = cbNodeSnapPoint.IsChecked.Value,
				TemporaryTrackSnapPointEnable = cbTemporaryTrackSnapPoint.IsChecked.Value,
				ExtensionSnapPointEnable = cbExtensionSnapPoint.IsChecked.Value,
				IsAcquisitionModeAutomatic = rbAutomatic.IsChecked.Value,
				TrackOrthogonallyOnly = rbTrackOrthogonalOnly.IsChecked.Value
			};
			List<double> incrementAngles2 = configuration_0.SnapPointSettings.IncrementAngles;
			if (incrementAngles2 != null && incrementAngles2.Count > 0)
			{
				incrementAngles2.Distinct().ToList().ForEach((double double_4) =>
				{
					lbIncrementTrackAngles.Items.Add(double_4);
				});
			}
			txtPolarDistance.Text = configuration_0.SnapPointSettings.PolarDistance.RoundToSmallPrecision().ToString(CultureInfo.InvariantCulture);
		}
		bool_2 = configuration_0.ShowBevelTopObjects;
		bool_3 = configuration_0.ShowBevelSideObjects;
		bool_4 = configuration_0.ShowBevelBottomObjects;
		txtWorkDistance.Text = configuration_0.BevelSetting.WorkDistance.ToString();
		chkHeightControl.IsChecked = configuration_0.BevelSetting.HeightControl;
		chkShowTopBevelObjects.IsChecked = configuration_0.ShowBevelTopObjects;
		chkShowSideBevelObjects.IsChecked = configuration_0.ShowBevelSideObjects;
		chkShowBottomBevelObjects.IsChecked = configuration_0.ShowBevelBottomObjects;
		chkFillPartsWithColor.IsChecked = configuration_0.IsFillPartsWithColor;
		if (configuration_0.IsNewTorch)
		{
			chkNewTorchType.IsChecked = true;
			chkOldTorchType.IsChecked = false;
		}
		else
		{
			chkOldTorchType.IsChecked = true;
			chkNewTorchType.IsChecked = false;
		}
		SetSimulationKerfValueInDropDown(configuration_0);
		txtEssiTolerance.Text = configuration_0.EssiCodeXYTolerance.RoundToSmallPrecision().ToString();
		txtCAxis.Text = configuration_0.PipeCAxis.RoundToThreePrecision().ToString();
		txtDAxisMinvalue.Text = configuration_0.PipeMinDAxis.RoundToThreePrecision().ToString();
		txtDAxisMaxvalue.Text = configuration_0.PipeMaxDAxis.RoundToThreePrecision().ToString();
		txtSegmentLength.Text = configuration_0.PipeSegmentLength.RoundToThreePrecision().ToString();
		chkZeroLeadInOut.IsChecked = configuration_0.PipeZeroLeadInOut;
		if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
		{
			System.Windows.Controls.CheckBox checkBox = chkZeroLeadInOut;
			grdPipeFields.Visibility = Visibility.Visible;
			checkBox.Visibility = Visibility.Visible;
			method_37(!(chkZeroLeadInOut.IsChecked ?? true));
		}
		txtConvertToArcsTolerance.Text = configuration_0.ConvertToArcsTolerance.ToString();
		txtDetectErrorTolerance.Text = configuration_0.ToleranceValue.ToString();
		txtReduceNodesTolerance.Text = configuration_0.ReduceNodesTolerance.ToString();
		if (flag)
		{
			Configuration.Save(configuration_0);
		}
	}

	private void method_7()
	{
		MaterialMaster materialMaster = new MaterialMaster();
		DataSet dataSet = materialMaster.LoadAllRecords();
		if (dataSet != null && dataSet.Tables.Count != 0)
		{
			cmbMateril.DataContext = null;
			cmbMateril.ItemsSource = null;
			cmbMateril.Items.Clear();
			cmbMateril.DataContext = dataSet;
			cmbMateril.SetBinding(ItemsControl.ItemsSourceProperty, new System.Windows.Data.Binding
			{
				Source = dataSet.Tables[0]
			});
			cmbMateril.DisplayMemberPath = "MaterialName";
			cmbMateril.SelectedValuePath = "MaterialId";
			if (Configuration.GetConfiguration().MaterialId == 0)
			{
				cmbMateril.SelectedIndex = 0;
			}
			else
			{
				cmbMateril.SelectedValue = Configuration.GetConfiguration().MaterialId;
			}
			int int_ = Convert.ToInt32(cmbMateril.SelectedValue);
			method_8(int_);
		}
	}

	private void method_8(int int_0)
	{
		MaterialType materialType = new MaterialType();
		DataSet dataSet = materialType.FetchByMaterialID(int_0);
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			cmbMaterilType.SetBinding(ItemsControl.ItemsSourceProperty, new System.Windows.Data.Binding
			{
				Source = dataSet.Tables[0]
			});
			cmbMaterilType.DisplayMemberPath = "MaterialTypeName";
			cmbMaterilType.SelectedValuePath = "MaterialTypeId";
			if (Configuration.GetConfiguration().MaterialTypeId == 0)
			{
				cmbMaterilType.SelectedIndex = 0;
			}
			else
			{
				cmbMaterilType.SelectedValue = Configuration.GetConfiguration().MaterialTypeId;
			}
			method_9();
		}
	}

	private void method_9()
	{
		int int_ = Convert.ToInt32(cmbMaterilType.SelectedValue);
		MaterialThickness materialThickness = new MaterialThickness();
		DataSet dataSet = materialThickness.FetchByMaterialTypeID(int_);
		if (dataSet != null && dataSet.Tables.Count != 0)
		{
			cmbThickness.SetBinding(ItemsControl.ItemsSourceProperty, new System.Windows.Data.Binding
			{
				Source = dataSet.Tables[0]
			});
			cmbThickness.DisplayMemberPath = "Thickness";
			cmbThickness.SelectedValuePath = "MaterialThicknessId";
			if (Configuration.GetConfiguration().MaterialThicknessId == 0)
			{
				cmbThickness.SelectedIndex = 0;
			}
			else
			{
				cmbThickness.SelectedValue = Configuration.GetConfiguration().MaterialThicknessId;
			}
		}
	}

	private bool method_10()
	{
		if (!tabControl.Items.Contains(tabLeadInLeadOut))
		{
			return true;
		}
		if (chkManualLeadInput.IsChecked == false)
		{
			return true;
		}
		if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam) && !chkManualLeadInput.IsEnabled)
		{
			return true;
		}
		double num = txtDistanceBetweenShapes.Text.Trim().ConvertToDoubleSafe();
		bool result = true;
		if (leadSettings.CheckLeadInLeadOutLength(num))
		{
			FrmLeadInLeadOutValidationErrorDialog frmLeadInLeadOutValidationErrorDialog = new FrmLeadInLeadOutValidationErrorDialog();
			DialogHelper.ShowAvaloniaDialog(Window.GetWindow(this), frmLeadInLeadOutValidationErrorDialog);
			result = frmLeadInLeadOutValidationErrorDialog.IsOkClicked;
		}
		else if (txtSheetLeftMargin.Text.Trim().ConvertToDoubleSafe() > num || txtSheetRightMargin.Text.Trim().ConvertToDoubleSafe() > num || txtSheetTopMargin.Text.Trim().ConvertToDoubleSafe() > num || txtSheetBottomMargin.Text.Trim().ConvertToDoubleSafe() > num)
		{
			FrmLeadInLeadOutValidationErrorDialog frmLeadInLeadOutValidationErrorDialog3 = new FrmLeadInLeadOutValidationErrorDialog();
			DialogHelper.ShowAvaloniaDialog(Window.GetWindow(this), frmLeadInLeadOutValidationErrorDialog3);
			result = frmLeadInLeadOutValidationErrorDialog3.IsOkClicked;
		}
		return result;
	}

	private void method_11(object sender, CancelEventArgs e)
	{
		System.Windows.Controls.TextBox textBox = (System.Windows.Controls.TextBox)sender;
		if (!ValidationHelper.IsNumeric(textBox.Text) || !ValidationHelper.IsNumberInRange(textBox.Text.Trim().ConvertToDoubleSafe(), 1.0, 4.0))
		{
			e.Cancel = true;
		}
	}

	private void method_12(object sender, CancelEventArgs e)
	{
		System.Windows.Controls.TextBox textBox = (System.Windows.Controls.TextBox)sender;
		if (!ValidationHelper.IsNaturalNumber(textBox.Text))
		{
			e.Cancel = true;
		}
	}

	private void method_13(object sender, CancelEventArgs e)
	{
		System.Windows.Controls.TextBox textBox = (System.Windows.Controls.TextBox)sender;
		if (!ValidationHelper.IsNumeric(textBox.Text) || !ValidationHelper.IsNumberInRange(textBox.Text.Trim().ConvertToDoubleSafe(), 0.0, 999.0))
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SHEET_MARGIN_CAN_NOT_BE_LESS_THAT_ZERO"), CommonFunction.GetUIMessage("SHEET_MARGIN_ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			e.Cancel = true;
		}
	}

	private static IEnumerable<T> smethod_0<T>(DependencyObject dependencyObject_0)
	{
		if (dependencyObject_0 == null)
		{
			yield break;
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject_0); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(dependencyObject_0, i);
			if (child != null && child is T)
			{
				yield return (T)(object)child;
			}
			foreach (T item in smethod_0<T>(child))
			{
				yield return item;
			}
		}
	}

	private void tabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (autosaveWorkspace || e.Source != tabControl)
		{
			return;
		}
		btnBack.IsEnabled = tabControl.SelectedIndex > 0;
		btnNext.IsEnabled = tabControl.SelectedIndex != tabControl.Items.Count - 1;
		btnNext.IsDefault = btnNext.IsEnabled;
		btnUpdate.IsDefault = !btnNext.IsDefault;
		method_2();
	}

	private bool method_14()
	{
		if (Validation.GetErrors(txtSheetHeight).Count <= 0)
		{
			return Validation.GetErrors(txtSheetWidth).Count <= 0;
		}
		return false;
	}

	private void btnNext_Click(object sender, RoutedEventArgs e)
	{
		method_15(tabControl.SelectedIndex, bool_16: true);
	}

	private void btnBack_Click(object sender, RoutedEventArgs e)
	{
		method_15(tabControl.SelectedIndex, bool_16: false);
	}

	private void method_15(int int_0, bool bool_16)
	{
		if (OptionDialogTabs == null)
		{
			return;
		}
		int int_1 = int_0;
		if (!method_16(int_0))
		{
			return;
		}
		if (bool_16)
		{
			int_1++;
			while (true)
			{
				if (int_1 < tabControl.Items.Count)
				{
					if (OptionDialogTabs.Exists((CommonEnums.OptionDialogTabs optionDialogTabs_0) => optionDialogTabs_0 == (CommonEnums.OptionDialogTabs)int_1))
					{
						break;
					}
					int_1++;
					continue;
				}
				return;
			}
			tabControl.SelectedIndex = int_1;
			method_2();
			return;
		}
		int_1--;
		while (true)
		{
			if (int_1 > -1)
			{
				if (OptionDialogTabs.Exists((CommonEnums.OptionDialogTabs optionDialogTabs_0) => optionDialogTabs_0 == (CommonEnums.OptionDialogTabs)int_1))
				{
					break;
				}
				int_1--;
				continue;
			}
			return;
		}
		tabControl.SelectedIndex = int_1;
		method_2();
	}

	private bool method_16(int int_0)
	{
		if (int_0 < 0)
		{
			return true;
		}
		object obj = tabControl.Items[int_0];
		if (obj != null && obj == tabSheetSize)
		{
			return method_17();
		}
		return true;
	}

	private bool method_17()
	{
		if (!tabSheetSize.IsVisible)
		{
			return true;
		}
		if (cmbMachine.SelectedIndex < 0)
		{
			Common.ShowMessage(string.Format("{0} {1}", FindResource("Machine").ToString(), FindResource("Required").ToString()), CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (cmbMateril.SelectedIndex < 0)
		{
			Common.ShowMessage(string.Format("{0} {1}", FindResource("Material").ToString(), FindResource("Required").ToString()), CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (cmbMaterilType.SelectedIndex < 0)
		{
			Common.ShowMessage(string.Format("{0} {1}", FindResource("MaterialType").ToString(), FindResource("Required").ToString()), CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (cmbThickness.SelectedIndex < 0)
		{
			Common.ShowMessage(string.Format("{0} {1}", FindResource("Thickness").ToString(), FindResource("Required").ToString()), CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (double.TryParse(txtSheetWidth.Text, out double width) && width > 0 && width < double.PositiveInfinity &&
			double.TryParse(txtSheetHeight.Text, out double height) && height > 0 && height < double.PositiveInfinity)
		{
			return true;
		}
		string message = Configuration.GetConfiguration().CurrentLanguage == CommonEnums.eLanguare.Turkey
			? "Sac genişliği ve yüksekliği için pozitif bir sayı girin."
			: "Enter a positive number for the sheet width and height.";
		Common.ShowMessage(message, CommonFunction.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
		return false;
	}

	private bool method_18()
	{
		return true;
	}

	public void btnUpdate_Click(object sender, RoutedEventArgs e)
	{
		if (!method_17())
		{
			tabSheetSize.Focus();
		}
		else if (tabLeadInLeadOut.Visibility == Visibility.Collapsed || method_10())
		{
			if (!IsContinuous && !TrySaveAllConfig())
			{
				return;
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
		else
		{
			tabLeadInLeadOut.IsSelected = true;
		}
	}

	private bool method_19(double double_4, double double_5)
	{
		return double_5 < double_4;
	}

	private bool method_20(double double_4)
	{
		return double_4 < 1.2;
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		if (CloseWindowHandler != null)
		{
			CloseWindowHandler();
		}
	}

	public void RevertLanguageSelection()
	{
		if (currentLanguage != cmbLanguage.SelectedValue.ToString())
		{
			cmbLanguage.SelectedValue = currentLanguage;
		}
	}

	private void btnExportDirctoryBrowse_Click(object sender, RoutedEventArgs e)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.ShowNewFolderButton = true;
		folderBrowserDialog.SelectedPath = txtExportDirectoryPath.Text;
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK && Directory.Exists(folderBrowserDialog.SelectedPath))
		{
			txtExportDirectoryPath.Text = folderBrowserDialog.SelectedPath;
			saveExportDirectory?.Invoke();
		}
	}

	private void btnNestFileLocation_Click(object sender, RoutedEventArgs e)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.ShowNewFolderButton = true;
		folderBrowserDialog.SelectedPath = txtNestFileLocation.Text;
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK && Directory.Exists(folderBrowserDialog.SelectedPath))
		{
			txtNestFileLocation.Text = folderBrowserDialog.SelectedPath;
			saveNestDirectory?.Invoke();
		}
	}

	private void cmbMachine_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (CurrentMachineId >= 0)
		{
			cmbMateril.ItemsSource = MaterialMasterDataProvider.GetMaterialMasterDataProvider().GetMaterialMasterByMachineId(CurrentMachineId);
		}
		cmbMateril.SelectedIndex = 0;
	}

	private void cmbMateril_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (CurrentMaterialId >= 0)
		{
			cmbMaterilType.ItemsSource = MaterialTypeDataProvider.GetMaterialTypeDataProvider().GetMaterialTypeNames(CurrentMaterialId);
		}
		cmbMaterilType.SelectedIndex = 0;
	}

	private void cmbMaterilType_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (CurrentMaterialId >= 0 && CurrentMaterialTypeId >= 0)
		{
			cmbThickness.ItemsSource = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider().GetMaterialThicknessValues(CurrentMaterialId, CurrentMaterialTypeId);
		}
		if (!bool_0)
		{
			cmbThickness.SelectedIndex = 0;
		}
		if (bool_0 && cmbMaterilType.SelectedValue != null)
		{
			method_24();
			cmbThickness.SelectedValue = stockSheetInfo_0.MaterialThicknessId;
			cmbThickness_SelectionChanged(cmbThickness, e);
			if (cmbThickness.SelectedValue == null)
			{
				cmbThickness.SelectedIndex = 0;
			}
		}
	}

	private void cmbThickness_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (cmbThickness.SelectedValue != null)
		{
			if (chkUseOffsetFromDatabase.IsChecked == true)
			{
				txtCuttingOffset.IsEnabled = true;
			}
			else
			{
				MaterialThickness materialThickness = new MaterialThickness();
				txtCuttingOffset.Text = materialThickness.GetOffSetValueforSelectedThicknessId(Convert.ToInt32(cmbThickness.SelectedValue)).ToString();
				txtCuttingOffset.IsEnabled = false;
			}
			method_21();
			method_40(_SheetCamShape);
		}
	}

	private void cmbLanguage_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!autosaveWorkspace && cmbLanguage.SelectedItem is KeyValuePair<string, string> language)
		{
			ApplyOptionLanguage(language.Key);
		}
	}

	private void ApplyOptionLanguage(string language)
	{
		string name = "en-US";
		switch (language)
		{
		case "English":
			name = "en-US";
			break;
		case "Turkey":
			name = "tr-TR";
			break;
		case "Russian":
			name = "ru-RU";
			break;
		case "Hungarian":
			name = "hu-HU";
			break;
		case "Polish":
			name = "pl-PL";
			break;
		case "Arabic":
			name = "ar-AE";
			break;
		case "Portugese":
			name = "pt-PT";
			break;
		case "Spanish":
			name = "es-ES";
			break;
		case "German":
			name = "de-DE";
			break;
		}
		Thread.CurrentThread.CurrentUICulture = new CultureInfo(name);
		SetLanguangeDictionary();
	}

	private void chkUseLeadSettingsFromDB_Unchecked(object sender, RoutedEventArgs e)
	{
		Configuration configuration = Configuration.GetConfiguration();
		bool flag = chkUseLeadSettingsFromDB.IsChecked == false;
		leadSettings.IsUseFromDb = chkUseLeadSettingsFromDB.IsChecked ?? false;
		if (!flag && configuration.MaterialThicknessId > -1)
		{
			method_21();
		}
		else
		{
			leadSettings.UseManualLeadSetting();
		}
	}

	private void chkUseOffsetFromDatabase_Unchecked(object sender, RoutedEventArgs e)
	{
		if (cmbThickness.SelectedValue == null)
		{
			return;
		}
		if (chkUseOffsetFromDatabase.IsChecked == true)
		{
			if (bool_6)
			{
				object obj = FindResource("ThisWillCancelTheAutomaticKerfValueComingFromTheDatabase");
				DialogResult dialogResult = Common.ShowMessage(obj.ToString(), CustomResourceManager.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				if (dialogResult == DialogResult.Cancel)
				{
					chkUseOffsetFromDatabase.Unchecked -= chkUseOffsetFromDatabase_Unchecked;
					chkUseOffsetFromDatabase.IsChecked = false;
					chkUseOffsetFromDatabase.Unchecked += chkUseOffsetFromDatabase_Unchecked;
				}
				else
				{
					txtCuttingOffset.IsEnabled = true;
					txtCuttingOffset.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A6E3C1"));
				}
			}
			else
			{
				txtCuttingOffset.IsEnabled = true;
				txtCuttingOffset.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A6E3C1"));
			}
		}
		else
		{
			MaterialThickness materialThickness = new MaterialThickness();
			txtCuttingOffset.Text = materialThickness.GetOffSetValueByThicknessIdAndTypeId(Convert.ToInt32(cmbMaterilType.SelectedValue), Convert.ToInt32(cmbThickness.SelectedValue)).ToString();
			txtCuttingOffset.IsEnabled = false;
			txtCuttingOffset.Background = Brushes.White;
		}
	}

	private void method_21()
	{
		if (chkUseLeadSettingsFromDB.IsChecked != false)
		{
			leadSettings.MaterialThicknessId = cmbThickness.SelectedValue.ConvertToInt32Safe();
			leadSettings.UseLeadSettingFromDatabase();
		}
	}

	private void btnSheetStock_Click(object sender, RoutedEventArgs e)
	{
		FrmStockSheetSelection frmStockSheetSelection = new FrmStockSheetSelection();
		DialogHelper.ShowAvaloniaDialog(Window.GetWindow(this), frmStockSheetSelection);
		if (frmStockSheetSelection.Accepted)
		{
			_CanGenerate3DSheet = false;
			bool_0 = true;
			stockSheetInfo_0 = frmStockSheetSelection.SelectedStockSheetInfo;
			txtSheetHeight.Text = stockSheetInfo_0.Height.ToString();
			txtSheetHeight.IsEnabled = false;
			txtSheetWidth.Text = stockSheetInfo_0.Width.ToString();
			txtSheetWidth.IsEnabled = false;
			cmbMachine.SelectedValue = stockSheetInfo_0.MachineId;
			MaterialMasterDataProvider.Flush();
			cmbMateril.ItemsSource = stockSheetInfo_0.GetMaterials();
			cmbMateril.SelectedValue = stockSheetInfo_0.MaterialId;
			MaterialTypeDataProvider.Flush();
			cmbMaterilType.ItemsSource = MaterialTypeDataProvider.GetMaterialTypeDataProvider().GetMaterialTypeNames(CurrentMaterialId);
			Dictionary<int, string> dictionary_ = (Dictionary<int, string>)stockSheetInfo_0.method_1();
			int num = -1;
			int int_ = -1;
			num = method_22(dictionary_, out int_);
			if (num >= 0)
			{
				cmbMaterilType.SelectedIndex = num;
			}
			else
			{
				cmbMaterilType.SelectedValue = int_;
			}
			if (chkUseOffsetFromDatabase.IsChecked == true)
			{
				chkUseOffsetFromDatabase_Unchecked(chkUseOffsetFromDatabase, e);
			}
			if (chkUseLeadSettingsFromDB.IsChecked == true)
			{
				chkUseLeadSettingsFromDB_Unchecked(chkUseLeadSettingsFromDB, e);
			}
			List<UsedPortionTool> list = new List<UsedPortionTool>();
			if (stockSheetInfo_0 is StockUsedSheetInfo)
			{
				list = StockHelper.CreateUsedPortionTools(stockSheetInfo_0 as StockUsedSheetInfo);
			}
			RectangleF rectangleF = new RectangleF(0.0, 0.0 - stockSheetInfo_0.Height, stockSheetInfo_0.Width, stockSheetInfo_0.Height);
			RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(new Point(rectangleF.X, rectangleF.Y), new Size(rectangleF.Width, rectangleF.Height)));
			rectangleGeometry.Transform = Display.CurrentTransform as Transform;
			Geometry geometry = rectangleGeometry;
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					UsedPortionTool usedPortionTool = list[i];
					if (usedPortionTool != null)
					{
						Geometry geometry2 = usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry.Clone();
						geometry2.Transform = Display.CurrentTransform as Transform;
						geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
					}
				}
			}
			if (!geometry.IsEmpty())
			{
				CAMShapeTool cAMShapeTool = RemnantHelper.smethod_60(geometry);
				if (cAMShapeTool != null)
				{
					_CanGenerate3DSheet = true;
					_SheetCamShape = cAMShapeTool;
					method_40(cAMShapeTool);
				}
			}
		}
		btnNext.Focus();
	}

	private int method_22(Dictionary<int, string> dictionary_0, out int int_0)
	{
		int_0 = -1;
		int result = -1;
		if (dictionary_0.Count > 0)
		{
			int num = (int_0 = dictionary_0.FirstOrDefault().Key);
			for (int i = 0; i < cmbMaterilType.Items.Count; i++)
			{
				if (((KeyValuePair<int, string>)cmbMaterilType.Items[i]).Key == num)
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}

	private void btnImportDxf_Click(object sender, RoutedEventArgs e)
	{
		CAMShapeTool cAMShapeTool = null;
		CommonEnums.FileExtension[] fileExtension_ = new CommonEnums.FileExtension[1];
		using (OpenFileDialogWithPreview openFileDialogWithPreview = new OpenFileDialogWithPreview(fileExtension_))
		{
			if (!openFileDialogWithPreview.ShowDialog().Value || openFileDialogWithPreview.SelectedFiles.Count == 0)
			{
				return;
			}
			string text = openFileDialogWithPreview.SelectedFiles.First();
			List<CAMShapeTool> list = ImportDxfHelper.RetriveCamShapesFromFilePath(text);
			if (list == null || list.Count != 1)
			{
				method_23();
				return;
			}
			cAMShapeTool = list.First();
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
			{
				method_23();
				return;
			}
		}
		cAMShapeTool.CAMShapeParam.CommonCutObjects.Clear();
		cAMShapeTool.CAMShapeParam.MarkingShapes.Clear();
		cAMShapeTool.CAMShapeParam.OpenShapes.Clear();
		UnitPoint offSet = new UnitPoint(0.0 - cAMShapeTool.BoundingBox.X, 0.0 - cAMShapeTool.BoundingBox.Y);
		cAMShapeTool.Move(offSet);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		RectangleF rectangleF = new RectangleF(0.0, 0.0 - cAMShapeTool.BoundingBox.Height, cAMShapeTool.BoundingBox.Width, cAMShapeTool.BoundingBox.Height);
		RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0.0, 0.0), rectangleF.Width, rectangleF.Height));
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
		if (closeShapeTool == null)
		{
			return;
		}
		List<CloseShapeTool> usedOuterCloseShapes = ImportDxfHelper.GetUsedOuterCloseShapes(closeShapeTool, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
		List<UsedPortionTool> list2 = new List<UsedPortionTool>();
		for (int i = 0; i < usedOuterCloseShapes.Count; i++)
		{
			CloseShapeTool closeShapeTool_ = usedOuterCloseShapes[i];
			UsedPortionTool item = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_, bool_0: true);
			list2.Add(item);
		}
		for (int j = 0; j < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
		{
			CloseShapeTool closeShapeTool_2 = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[j];
			UsedPortionTool item2 = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_2, bool_0: true);
			list2.Add(item2);
		}
		StockUsedSheetInfo stockUsedSheetInfo = new StockUsedSheetInfo();
		stockUsedSheetInfo.StockSheetInfoId = -1;
		stockUsedSheetInfo.MeasurementUnit = Configuration.GetConfiguration().MeasurementUnit;
		stockUsedSheetInfo.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(list2);
		StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
		RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(new Point(rectangleF.X, rectangleF.Y), new Size(rectangleF.Width, rectangleF.Height)));
		rectangleGeometry.Transform = Display.CurrentTransform as Transform;
		Geometry geometry = rectangleGeometry;
		for (int k = 0; k < list2.Count; k++)
		{
			UsedPortionTool usedPortionTool = list2[k];
			if (usedPortionTool != null)
			{
				Geometry geometry2 = usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry.Clone();
				geometry2.Transform = Display.CurrentTransform as Transform;
				geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
			}
		}
		stockUsedSheetInfo2.Height = geometry.Bounds.Height.Round(2);
		stockUsedSheetInfo2.Width = geometry.Bounds.Width.Round(2);
		stockUsedSheetInfo2.UsedPortionInfo = null;
		StockUsedPortionInfo stockUsedPortionInfo = (stockUsedSheetInfo2.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(list2));
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(stockUsedPortionInfo.UsedSheetDrawObjs.ToList());
		stockUsedSheetInfo2.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
		stockUsedSheetInfo2.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
		stockSheetInfo_0 = stockUsedSheetInfo2;
		_CanGenerate3DSheet = false;
		txtSheetHeight.Text = stockSheetInfo_0.Height.ToString();
		txtSheetHeight.IsEnabled = false;
		txtSheetWidth.Text = stockSheetInfo_0.Width.ToString();
		txtSheetWidth.IsEnabled = false;
		bool_1 = true;
		_SheetCamShape = cAMShapeTool;
		_CanGenerate3DSheet = true;
		method_40(cAMShapeTool);
	}

	private void method_23()
	{
		Common.ShowMessage(FindResource("FailedToAddDXFSheet").ToString(), FindResource("ImportDxf").ToString(), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	private void method_24()
	{
		if (cmbMaterilType.SelectedValue == null)
		{
			return;
		}
		MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
		int int_ = (int)cmbMaterilType.SelectedValue;
		DataView materialThicknesses = materialThicknessDataProvider.GetMaterialThicknesses(stockSheetInfo_0.MaterialId, int_);
		int materialThicknessId = stockSheetInfo_0.MaterialThicknessId;
		foreach (DataRowView item in materialThicknesses)
		{
			if (double.Parse(item["Thickness"].ToString()) == stockSheetInfo_0.MaterialThickness)
			{
				materialThicknessId = int.Parse(item["MaterialThicknessId"].ToString());
				break;
			}
		}
		stockSheetInfo_0.MaterialThicknessId = materialThicknessId;
	}

	private void method_25()
	{
		string[] names = Enum.GetNames(typeof(CommonEnums.eMeasurementUnit));
		foreach (string newItem in names)
		{
			cmbMeasurementUnit.Items.Add(newItem);
		}
	}

	private void method_26(ResourceDictionary resourceDictionary_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		_ = configuration.CurrentLanguage;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(CommonEnums.eLanguare.English.ToString(), resourceDictionary_0["English"].ToString());
		dictionary.Add(CommonEnums.eLanguare.Russian.ToString(), resourceDictionary_0["Russian"].ToString());
		dictionary.Add(CommonEnums.eLanguare.Turkey.ToString(), resourceDictionary_0["Turkey"].ToString());
		dictionary.Add(CommonEnums.eLanguare.Polish.ToString(), resourceDictionary_0["Polish"].ToString());
		dictionary.Add(CommonEnums.eLanguare.Hungarian.ToString(), resourceDictionary_0["Hungarian"].ToString());
		dictionary.Add(CommonEnums.eLanguare.Spanish.ToString(), resourceDictionary_0["Spanish"].ToString());
		dictionary.Add(CommonEnums.eLanguare.Portugese.ToString(), resourceDictionary_0["Portugese"].ToString());
		dictionary.Add(CommonEnums.eLanguare.Arabic.ToString(), resourceDictionary_0["Arabic"].ToString());
		dictionary.Add(CommonEnums.eLanguare.German.ToString(), resourceDictionary_0["German"].ToString());
		cmbLanguage.ItemsSource = dictionary;
		cmbLanguage.DisplayMemberPath = "Value";
		cmbLanguage.SelectedValuePath = "Key";
	}

	private void method_27()
	{
	}

	private void btnLogo_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.AutoUpgradeEnabled = true;
			openFileDialog.DefaultExt = ".png";
			openFileDialog.Filter = "JPEG Files (*.jpeg)|*.jpeg|PNG Files (*.png)|*.png|JPG Files (*.jpg)|*.jpg|GIF Files (*.gif)|*.gif";
			DialogResult dialogResult = openFileDialog.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				var image = PdfExportSettings.ReadLogoImage(openFileDialog.FileName);
				if (autosaveWorkspace)
				{
					if (image == null)
					{
						SetSettingsStatus(SettingsText("Settings.UnreadableImage"), error: true);
						return;
					}
					SaveWorkspaceLogo(image);
				}
				else if (image != null)
				{
					pendingPdfLogo = image;
					imgLogo.ClearValue(Image.SourceProperty);
					imgLogo.Source = image;
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private string SaveSelectedPdfLogo(string previous)
	{
		if (pendingPdfLogo == null)
		{
			return previous;
		}

		string path = Path.Combine(ApplicationExtensions.PdfReportData(), "custom-report-logo.bmp");
		var encoder = new BmpBitmapEncoder();
		encoder.Frames.Add(BitmapFrame.Create(pendingPdfLogo));
		SteelsCAM.Data.Storage.AtomicUserFile.Update(path, () =>
			SteelsCAM.Data.Storage.AtomicUserFile.Replace(path, encoder.Save));
		pendingPdfLogo = null;
		return path;
	}

	[Obsolete("Not in used anymore")]
	private void method_31(FrameworkElement frameworkElement_0, string string_3, BitmapEncoder bitmapEncoder_0)
	{
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)frameworkElement_0.Width, (int)frameworkElement_0.Height, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(frameworkElement_0);
		BitmapFrame item = BitmapFrame.Create(renderTargetBitmap);
		bitmapEncoder_0.Frames.Add(item);
		using FileStream stream = File.Create(string_3);
		bitmapEncoder_0.Save(stream);
	}

	private void method_33()
	{
		try
		{
			string empty = string.Empty;
			if (rbtnOuterStrategy1.IsChecked == true)
			{
				empty = "1/Strategy1";
			}
			else if (rbtnOuterStrategy2.IsChecked == true)
			{
				empty = "2/Strategy2";
			}
			else
			{
				empty = ((rbtnOuterStrategy3.IsChecked != true) ? "4/Strategy4" : "3/Strategy3");
			}
			if (rbOuterXPlusYPlus.IsChecked == true)
			{
				empty += "-Left-Top";
			}
			else if (rbOuterXPlusYMinus.IsChecked == true)
			{
				empty += "-Left-Bottom";
			}
			else if (rbOuterXMinusYPlus.IsChecked == true)
			{
				empty += "-Right-Top";
			}
			else if (rbOuterXMinusYMinus.IsChecked == true)
			{
				empty += "-Right-Bottom";
			}
			empty += ".png";
			string uriString = $"pack://application:,,,/SteelsCAM.CadCam;component/WPFDrawingHelperForms/Images/Cutting-Strategy/{empty}";
			imgStretegy.Source = new BitmapImage(new Uri(uriString));
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError("Strategy File Name mismatch", exception_);
		}
	}

	private void method_34()
	{
		try
		{
			string empty = string.Empty;
			if (rbtnInnerStrategy1.IsChecked == true)
			{
				empty = "1/Strategy1";
			}
			else if (rbtnInnerStrategy2.IsChecked == true)
			{
				empty = "2/Strategy2";
			}
			else if (rbtnInnerStrategy3.IsChecked == true)
			{
				empty = "3/Strategy3";
			}
			else
			{
				empty = ((rbtnInnerStrategy4.IsChecked != true) ? "5/Strategy5" : "4/Strategy4");
			}
			if (rbInnerXPlusYPlus.IsChecked == true)
			{
				empty += "-Left-Top";
			}
			else if (rbInnerXPlusYMinus.IsChecked == true)
			{
				empty += "-Left-Bottom";
			}
			else if (rbInnerXMinusYPlus.IsChecked == true)
			{
				empty += "-Right-Top";
			}
			else if (rbInnerXMinusYMinus.IsChecked == true)
			{
				empty += "-Right-Bottom";
			}
			empty += ".png";
			string uriString = $"pack://application:,,,/SteelsCAM.CadCam;component/WPFDrawingHelperForms/Images/Inner-Cutting-Strategy/{empty}";
			imgInnerStretegy.Source = new BitmapImage(new Uri(uriString));
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError("Strategy File Name mismatch", exception_);
		}
	}

	private void method_35()
	{
		rbtnOuterStrategy1.Checked += rbOuterXMinusYMinus_Checked;
		rbtnOuterStrategy2.Checked += rbOuterXMinusYMinus_Checked;
		rbtnOuterStrategy3.Checked += rbOuterXMinusYMinus_Checked;
		rbtnOuterStrategy4.Checked += rbOuterXMinusYMinus_Checked;
		rbOuterXPlusYPlus.Checked += rbOuterXMinusYMinus_Checked;
		rbOuterXPlusYMinus.Checked += rbOuterXMinusYMinus_Checked;
		rbOuterXMinusYPlus.Checked += rbOuterXMinusYMinus_Checked;
		rbOuterXMinusYMinus.Checked += rbOuterXMinusYMinus_Checked;
		rbtnInnerStrategy1.Checked += rbInnerXMinusYMinus_Checked;
		rbtnInnerStrategy2.Checked += rbInnerXMinusYMinus_Checked;
		rbtnInnerStrategy3.Checked += rbInnerXMinusYMinus_Checked;
		rbtnInnerStrategy4.Checked += rbInnerXMinusYMinus_Checked;
		rbtnInnerStrategy5.Checked += rbInnerXMinusYMinus_Checked;
		rbInnerXPlusYPlus.Checked += rbInnerXMinusYMinus_Checked;
		rbInnerXPlusYMinus.Checked += rbInnerXMinusYMinus_Checked;
		rbInnerXMinusYPlus.Checked += rbInnerXMinusYMinus_Checked;
		rbInnerXMinusYMinus.Checked += rbInnerXMinusYMinus_Checked;
	}

	private void rbOuterXMinusYMinus_Checked(object sender, RoutedEventArgs e)
	{
		method_33();
	}

	private void rbInnerXMinusYMinus_Checked(object sender, RoutedEventArgs e)
	{
		method_34();
	}

	private void imgXPlusYPlusSelection2_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		rbOuterXPlusYPlus.IsChecked = true;
	}

	private void imgXPlusYMinusSelection2_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		rbOuterXPlusYMinus.IsChecked = true;
	}

	private void imgXMinusYPlusSelection2_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		rbOuterXMinusYPlus.IsChecked = true;
	}

	private void imgXMinusYMinusSelection2_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		rbOuterXMinusYMinus.IsChecked = true;
	}

	private void method_36(bool bool_16)
	{
		cbVertexSnapPoint.IsChecked = bool_16;
		cbMidSnapPoint.IsChecked = bool_16;
		cbIntersectSnapPoint.IsChecked = bool_16;
		cbCenterSnapPoint.IsChecked = bool_16;
		cbQuadrantSnapPoint.IsChecked = bool_16;
		cbDivisionSnapPoint.IsChecked = bool_16;
		cbPerpendicularSnapPoint.IsChecked = bool_16;
		cbTangentSnapPoint.IsChecked = bool_16;
		cbTemporaryTrackSnapPoint.IsChecked = bool_16;
	}

	private void chkFillPartsWithColor_Checked(object sender, RoutedEventArgs e)
	{
		chkIsFillPartsDisplay.IsChecked = true;
		chkFillPartsWithColor.IsChecked = true;
	}

	private void chkFillPartsWithColor_Unchecked(object sender, RoutedEventArgs e)
	{
		chkIsFillPartsDisplay.IsChecked = false;
		chkFillPartsWithColor.IsChecked = false;
	}

	private void imgPartByPartCut_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		rbtnPartCut.IsChecked = true;
	}

	private void imgSliceCut_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		rbtnSliceCut.IsChecked = true;
	}

	private void method_37(bool bool_16)
	{
		leadSettings.IsEnabled = bool_16;
		chkManualLeadInput.IsEnabled = bool_16;
		LeadInLineThickness.IsEnabled = bool_16;
	}

	private void chkZeroLeadInOut_Checked(object sender, RoutedEventArgs e)
	{
		bool flag = chkZeroLeadInOut.IsChecked ?? true;
		method_37(!flag);
	}

	private void chkZeroLeadInOut_Unchecked(object sender, RoutedEventArgs e)
	{
		bool flag = chkZeroLeadInOut.IsChecked ?? true;
		method_37(!flag);
	}

	private void chkManualLeadInput_Checked(object sender, RoutedEventArgs e)
	{
		chkManualLeadInput.Unchecked -= chkManualLeadInput_Unchecked;
		bool_5 = false;
		if (bool_6)
		{
			object obj = FindResource("ThisWillCancelAutomaticLeadInLeadOut");
			DialogResult dialogResult = Common.ShowMessage(obj.ToString(), CustomResourceManager.GetUIMessage("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			if (dialogResult == DialogResult.Cancel)
			{
				chkManualLeadInput.IsChecked = false;
			}
			else
			{
				method_38(chkManualLeadInput.IsChecked.Value);
			}
		}
		else
		{
			method_38(chkManualLeadInput.IsChecked.Value);
		}
		chkManualLeadInput.Unchecked += chkManualLeadInput_Unchecked;
	}

	private void chkManualLeadInput_Unchecked(object sender, RoutedEventArgs e)
	{
		method_38(chkManualLeadInput.IsChecked.Value);
	}

	private void method_38(bool bool_16)
	{
		chkUseLeadSettingsFromDB.IsEnabled = bool_16;
		leadSettings.IsEnabled = bool_16 && !workspaceUnitChanged;
		if (!autosaveWorkspace)
		{
			leadSettings.UpdateTextBoxBackground(bool_16);
		}
	}

	public void LoadPartInfo(List<IPartInfo> list_3)
	{
		if (list_3 == null)
		{
			return;
		}
		mPartInfos = list_3;
		mPartInfosList = new List<Class2439>();
		foreach (IPartInfo item in list_3)
		{
			if (item is SinglePartInfo singlePartInfo)
			{
				Class2439 @class = new Class2439();
				@class.Part = singlePartInfo.Part;
				@class.Title = singlePartInfo.Title;
				Class2439 class2 = @class;
				if (singlePartInfo.ExtraInfo != null)
				{
					class2.ExtraInfo.Note = singlePartInfo.ExtraInfo.Note;
					class2.ExtraInfo.Note1 = singlePartInfo.ExtraInfo.Note1;
				}
				mPartInfosList.Add(class2);
			}
		}
		dgvShapeDetails.ItemsSource = mPartInfosList;
		dgvExShapeDetails.ItemsSource = mPartInfosList;
	}

	private void method_39()
	{
		if (mPartInfos == null || mPartInfosList == null)
		{
			return;
		}
		Configuration configuration = Configuration.GetConfiguration();
		foreach (IPartInfo mPartInfo in mPartInfos)
		{
			SinglePartInfo singlePartInfo_0 = mPartInfo as SinglePartInfo;
			if (singlePartInfo_0 == null)
			{
				continue;
			}
			Class2439 @class = mPartInfosList.FirstOrDefault((Class2439 class2439_0) => class2439_0.Part == singlePartInfo_0.Part);
			if (@class == null)
			{
				continue;
			}
			if (singlePartInfo_0.ExtraInfo == null)
			{
				singlePartInfo_0.ExtraInfo = new ExtraInfo();
			}
			if (@class.ExtraInfo != null)
			{
				singlePartInfo_0.ExtraInfo.Note = @class.ExtraInfo.Note;
				singlePartInfo_0.ExtraInfo.Note1 = @class.ExtraInfo.Note1;
			}
			if (!configuration.LastNestingShapes.IsNullOrEmpty())
			{
				string string_0 = (@class.Part as CAMShapeTool).Data as string;
				NestingShape nestingShape = configuration.LastNestingShapes.FirstOrDefault((NestingShape nestingShape_0) => nestingShape_0.ShapeFilePath == string_0);
				if (nestingShape != null && nestingShape.Notes != null)
				{
					nestingShape.Notes.Note = singlePartInfo_0.ExtraInfo.Note;
					nestingShape.Notes.Note1 = singlePartInfo_0.ExtraInfo.Note1;
				}
			}
		}
	}

	private void btnAddAngle_Click(object sender, RoutedEventArgs e)
	{
		if (txtIncrementAngle != null && !string.IsNullOrEmpty(txtIncrementAngle.Text))
		{
			double num = Convert.ToDouble(txtIncrementAngle.Text.Trim()) % 360.0;
			if (num < 0.0)
			{
				num = 360.0 - Math.Abs(num);
			}
			if (lbIncrementTrackAngles.Items != null && lbIncrementTrackAngles.Items.Count > 0 && lbIncrementTrackAngles.Items.Contains(num))
			{
				Common.ShowMessage(FindResource("AngleAlreadyPresent").ToString(), CommonFunction.GetUIMessage("INVALID"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				txtIncrementAngle.Clear();
				txtIncrementAngle.Focus();
				return;
			}
			lbIncrementTrackAngles.Items.Add(num);
			lbIncrementTrackAngles.Items.SortDescriptions.Clear();
			lbIncrementTrackAngles.Items.SortDescriptions.Add(new SortDescription
			{
				Direction = ListSortDirection.Ascending
			});
			saveAngleList?.Invoke();
			txtIncrementAngle.Clear();
			txtIncrementAngle.Focus();
		}
	}

	private void btnDeleteAngle_Click(object sender, RoutedEventArgs e)
	{
		if (lbIncrementTrackAngles != null && lbIncrementTrackAngles.Items != null && lbIncrementTrackAngles.Items.Count != 0 && lbIncrementTrackAngles.SelectedItems != null)
		{
			while (lbIncrementTrackAngles.SelectedItems.Count > 0)
			{
				lbIncrementTrackAngles.Items.Remove(lbIncrementTrackAngles.SelectedItems[0]);
			}
			saveAngleList?.Invoke();
		}
	}

	private void cmbMeasurementUnit_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		bool wasSynchronizing = synchronizingSettings;
		synchronizingSettings = true;
		int selectedIndex = cmbSimulationKurf.SelectedIndex;
		try
		{
			method_3();
			if (selectedIndex > -1)
			{
				cmbSimulationKurf.SelectedIndex = selectedIndex;
			}
		}
		finally
		{
			synchronizingSettings = wasSynchronizing;
		}
	}

	private void method_40(CAMShapeTool camshapeTool_1)
	{
		if (!_CanGenerate3DSheet || CamCanvas == null || cmbThickness.SelectedItem == null)
		{
			return;
		}
		if (camshapeTool_1 == null)
		{
			double num = txtSheetWidth.Text.ConvertToDoubleSafe();
			double num2 = txtSheetHeight.Text.ConvertToDoubleSafe();
			if (num <= 0.0 || !(num2 > 0.0))
			{
				return;
			}
			RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0.0, 0.0), num, num2));
			CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
			camshapeTool_1 = CAMShapeTool.CreateCAMShape(closeShapeTool_);
			if (camshapeTool_1 == null)
			{
				return;
			}
		}
		double value = ((KeyValuePair<int, double>)cmbThickness.SelectedItem).Value;
		uc3DPartPreview.SetPerspectiveCamera(new PerspectiveCamera
		{
			FieldOfView = 60.0,
			NearPlaneDistance = 0.125,
			Position = new Point3D(182.756, -3103.562, 2362.488),
			UpDirection = new Vector3D(0.005, 0.664, 0.8),
			LookDirection = new Vector3D(-185.859, 2768.987, -2328.278)
		});
		uc3DPartPreview.LoadPart(CamCanvas, new BevelOffsetInput
		{
			SideHeight = value,
			Mode = 2,
			Type = 3
		}, camshapeTool_1, value, null);
	}

	private void SheetSizeChanged(object sender, TextChangedEventArgs e)
	{
		method_40(_SheetCamShape);
	}

	private void method_41()
	{
		InvalidFileNameChar = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder_0 = new StringBuilder();
		InvalidFileNameChar.ToList().ForEach((char char_0) =>
		{
			stringBuilder_0.Append(method_42(char_0));
		});
		tbkInvalidFileNameChar.Text = stringBuilder_0.ToString();
	}

	private string method_42(char char_0)
	{
		if (char.IsWhiteSpace(char_0))
		{
			return string.Empty;
		}
		return $"{char_0:c}";
	}

	private void txtSymbolBetweenFileNameAndNumber_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if (InvalidFileNameChar.Any((char char_0) => char_0.ToString().Contains(e.Text)))
		{
			e.Handled = true;
		}
	}

	public void OnPropertyChanged(string string_3)
	{
		if (propertyChangedEventHandler_0 != null)
		{
			propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_3));
		}
	}

	public void Dispose()
	{
		method_43();
		Preview3DBevelHelper.Dispose();
		BindingOperations.ClearAllBindings(this);
	}

	private void method_43()
	{
		if (cmbLanguage != null)
		{
			cmbLanguage.SelectionChanged -= cmbLanguage_SelectionChanged;
		}
		if (chkUseOffsetFromDatabase != null)
		{
			chkUseOffsetFromDatabase.Unchecked -= chkUseOffsetFromDatabase_Unchecked;
		}
		if (rbtnOuterStrategy1 != null)
		{
			rbtnOuterStrategy1.Checked -= rbOuterXMinusYMinus_Checked;
		}
		if (rbtnOuterStrategy2 != null)
		{
			rbtnOuterStrategy2.Checked -= rbOuterXMinusYMinus_Checked;
		}
		if (rbtnOuterStrategy3 != null)
		{
			rbtnOuterStrategy3.Checked -= rbOuterXMinusYMinus_Checked;
		}
		if (rbtnOuterStrategy4 != null)
		{
			rbtnOuterStrategy4.Checked -= rbOuterXMinusYMinus_Checked;
		}
		if (rbOuterXPlusYPlus != null)
		{
			rbOuterXPlusYPlus.Checked -= rbOuterXMinusYMinus_Checked;
		}
		if (rbOuterXPlusYMinus != null)
		{
			rbOuterXPlusYMinus.Checked -= rbOuterXMinusYMinus_Checked;
		}
		if (rbOuterXMinusYPlus != null)
		{
			rbOuterXMinusYPlus.Checked -= rbOuterXMinusYMinus_Checked;
		}
		if (rbOuterXMinusYMinus != null)
		{
			rbOuterXMinusYMinus.Checked -= rbOuterXMinusYMinus_Checked;
		}
		if (rbtnInnerStrategy1 != null)
		{
			rbtnInnerStrategy1.Checked -= rbInnerXMinusYMinus_Checked;
		}
		if (rbtnInnerStrategy2 != null)
		{
			rbtnInnerStrategy2.Checked -= rbInnerXMinusYMinus_Checked;
		}
		if (rbtnInnerStrategy3 != null)
		{
			rbtnInnerStrategy3.Checked -= rbInnerXMinusYMinus_Checked;
		}
		if (rbtnInnerStrategy4 != null)
		{
			rbtnInnerStrategy4.Checked -= rbInnerXMinusYMinus_Checked;
		}
		if (rbtnInnerStrategy5 != null)
		{
			rbtnInnerStrategy5.Checked -= rbInnerXMinusYMinus_Checked;
		}
		if (rbInnerXPlusYPlus != null)
		{
			rbInnerXPlusYPlus.Checked -= rbInnerXMinusYMinus_Checked;
		}
		if (rbInnerXPlusYMinus != null)
		{
			rbInnerXPlusYMinus.Checked -= rbInnerXMinusYMinus_Checked;
		}
		if (rbInnerXMinusYPlus != null)
		{
			rbInnerXMinusYPlus.Checked -= rbInnerXMinusYMinus_Checked;
		}
		if (rbInnerXMinusYMinus != null)
		{
			rbInnerXMinusYMinus.Checked -= rbInnerXMinusYMinus_Checked;
		}
		if (chkManualLeadInput != null)
		{
			chkManualLeadInput.Unchecked -= chkManualLeadInput_Unchecked;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_44(Type type_0, string string_3)
	{
		return Delegate.CreateDelegate(type_0, this, string_3);
	}

	[CompilerGenerated]
	private static CommonEnums.OptionDialogTabs smethod_1(CommonEnums.OptionDialogTabs optionDialogTabs_0)
	{
		return optionDialogTabs_0;
	}

	[CompilerGenerated]
	private static bool smethod_2(CommonEnums.OptionDialogTabs optionDialogTabs_0)
	{
		return optionDialogTabs_0 == CommonEnums.OptionDialogTabs.All;
	}

	[CompilerGenerated]
	private void method_45(double double_4)
	{
		lbIncrementTrackAngles.Items.Add(double_4);
	}

	[CompilerGenerated]
	private void method_46(double double_4)
	{
		lbIncrementTrackAngles.Items.Add(double_4);
	}
}
