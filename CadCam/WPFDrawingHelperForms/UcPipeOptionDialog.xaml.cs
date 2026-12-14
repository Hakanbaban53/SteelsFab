using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.CommonResources;
using SteelsCAM.Data.Providers;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcPipeOptionDialog : UserControlBase, INotifyPropertyChanged, IComponentConnector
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

	[CompilerGenerated]
	private sealed class Class2375
	{
		public Configuration configuration_0;

		public bool method_0(KeyValuePair<int, double> keyValuePair_0)
		{
			return keyValuePair_0.Key == configuration_0.MaterialThicknessId;
		}
	}

	[CompilerGenerated]
	private sealed class Class2376
	{
		public SinglePartInfo singlePartInfo_0;

		public bool method_0(Class2374 class2374_0)
		{
			return class2374_0.Part == singlePartInfo_0.Part;
		}
	}

	[CompilerGenerated]
	private sealed class Class2377
	{
		public int int_0;

		public bool method_0(CommonEnums.PipeOptionDialogTabs pipeOptionDialogTabs_0)
		{
			return pipeOptionDialogTabs_0 == (CommonEnums.PipeOptionDialogTabs)int_0;
		}

		public bool method_1(CommonEnums.PipeOptionDialogTabs pipeOptionDialogTabs_0)
		{
			return pipeOptionDialogTabs_0 == (CommonEnums.PipeOptionDialogTabs)int_0;
		}
	}

	private double double_0 = 800.0 * CommonConstants.MMScan;

	private double double_1 = 100.0;

	private MaterialLeadSettingsDataProvider materialLeadSettingsDataProvider_0;

	private MaterialAlternativeLeadSettingsDataProvider materialAlternativeLeadSettingsDataProvider_0;

	private ResourceManager resourceManager_0 = CustomResourceManager.CResourceManager();

	private bool bool_0;

	private double double_2;

	private double double_3;

	private double double_4;

	private double double_5;

	private double double_6;

	private double double_7;

	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	public CloseWindowDelegate CloseWindowHandler;

	private EventHandler eventHandler_0;

	private bool bool_1;

	[CompilerGenerated]
	private List<CommonEnums.PipeOptionDialogTabs> list_0;

	[CompilerGenerated]
	private WPFCamCanvas wpfcamCanvas_0;

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private List<IPartInfo> list_1;

	[CompilerGenerated]
	private List<Class2374> list_2;

	[CompilerGenerated]
	private static Func<CommonEnums.PipeOptionDialogTabs, CommonEnums.PipeOptionDialogTabs> func_0;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, string>, bool> func_1;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, string>, int> func_2;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, string>, string> func_3;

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

	public UcPipeOptionDialog()
	{
		InitializeComponent();
		txtPipeSheetHeight.Text = double_1.ToString();
		txtPipeSheetWidth.Text = double_0.ToString();
		PipeLength = double_0;
		Diameter = double_1;
		DataContext = this;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		bool_0 = false;
		materialLeadSettingsDataProvider_0 = MaterialLeadSettingsDataProvider.GetMaterialLeadSettingsDataProvider();
		materialAlternativeLeadSettingsDataProvider_0 = MaterialAlternativeLeadSettingsDataProvider.GetMaterialAlternativeLeadSettingsDataProvider();
		method_9();
		method_0();
		LoadTabs(OptionDialogTabs);
		method_10();
		bool_0 = true;
	}

	private void method_0()
	{
		Configuration configuration_0 = Configuration.Clone();
		txtPipeSheetHeight.Text = configuration_0.PipeDiameter.RoundToThreePrecision().ToString();
		txtPipeSheetWidth.Text = configuration_0.SheetWidth.RoundToThreePrecision().ToString();
		txtPartSpacing.Text = configuration_0.DistanceBetweenShapes.RoundToThreePrecision().ToString();
		txtEdgeMargin.Text = configuration_0.SheetRightMargin.RoundToThreePrecision().ToString();
		txtChunkMargin.Text = configuration_0.SheetLeftMargin.RoundToThreePrecision().ToString();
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

	public void SetTabs(List<CommonEnums.PipeOptionDialogTabs> list_3)
	{
		OptionDialogTabs = new List<CommonEnums.PipeOptionDialogTabs>();
		OptionDialogTabs.AddRange(list_3);
	}

	public void LoadTabs(List<CommonEnums.PipeOptionDialogTabs> list_3)
	{
		if (list_3 == null)
		{
			return;
		}
		method_2(Visibility.Collapsed);
		List<CommonEnums.PipeOptionDialogTabs> collection = list_3.OrderBy((CommonEnums.PipeOptionDialogTabs pipeOptionDialogTabs_0) => pipeOptionDialogTabs_0).ToList();
		OptionDialogTabs = new List<CommonEnums.PipeOptionDialogTabs>();
		OptionDialogTabs.AddRange(collection);
		foreach (CommonEnums.PipeOptionDialogTabs optionDialogTab in OptionDialogTabs)
		{
			switch (optionDialogTab)
			{
			case CommonEnums.PipeOptionDialogTabs.PipeSheetSize:
				tabPipeSheetSize.Visibility = Visibility.Visible;
				break;
			case CommonEnums.PipeOptionDialogTabs.PipeSheetMargins:
				tabPipeMargins.Visibility = Visibility.Visible;
				break;
			case CommonEnums.PipeOptionDialogTabs.PipeCuttingPathStrategy:
				tabCuttingDirection.Visibility = Visibility.Visible;
				break;
			}
		}
		if (OptionDialogTabs != null && OptionDialogTabs.Count > 0)
		{
			CommonEnums.PipeOptionDialogTabs selectedIndex = OptionDialogTabs.First();
			tabControl.SelectedIndex = (int)selectedIndex;
		}
	}

	public void LoadPartInfo(List<IPartInfo> list_3)
	{
		if (list_3 == null)
		{
			return;
		}
		mPartInfos = list_3;
		mPartInfosList = new List<Class2374>();
		foreach (IPartInfo item in list_3)
		{
			if (item is SinglePartInfo singlePartInfo)
			{
				Class2374 @class = new Class2374();
				@class.Part = singlePartInfo.Part;
				@class.Title = singlePartInfo.Title;
				Class2374 class2 = @class;
				if (singlePartInfo.ExtraInfo != null)
				{
					class2.ExtraInfo.Note = singlePartInfo.ExtraInfo.Note;
					class2.ExtraInfo.Note1 = singlePartInfo.ExtraInfo.Note1;
				}
				mPartInfosList.Add(class2);
			}
		}
	}

	private void method_1()
	{
		if (mPartInfos == null || mPartInfosList == null)
		{
			return;
		}
		foreach (IPartInfo mPartInfo in mPartInfos)
		{
			SinglePartInfo singlePartInfo_0 = mPartInfo as SinglePartInfo;
			if (singlePartInfo_0 == null)
			{
				continue;
			}
			Class2374 @class = mPartInfosList.FirstOrDefault((Class2374 class2374_0) => class2374_0.Part == singlePartInfo_0.Part);
			if (@class != null)
			{
				if (singlePartInfo_0.ExtraInfo == null)
				{
					singlePartInfo_0.ExtraInfo = new ExtraInfo();
				}
				if (@class.ExtraInfo != null)
				{
					singlePartInfo_0.ExtraInfo.Note = @class.ExtraInfo.Note;
					singlePartInfo_0.ExtraInfo.Note1 = @class.ExtraInfo.Note1;
				}
			}
		}
	}

	public void Dispose()
	{
		BindingOperations.ClearAllBindings(this);
	}

	private void method_2(Visibility visibility_0)
	{
		tabPipeSheetSize.Visibility = visibility_0;
		tabPipeMargins.Visibility = visibility_0;
		tabCuttingDirection.Visibility = visibility_0;
	}

	private void method_3(object sender, MouseButtonEventArgs e)
	{
		rbOuterXPlusYPlus.IsChecked = true;
	}

	private void method_4(object sender, MouseButtonEventArgs e)
	{
		rbOuterXMinusYPlus.IsChecked = true;
	}

	private void tabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		btnBack.IsEnabled = tabControl.SelectedIndex > 0;
		btnNext.IsEnabled = tabControl.SelectedIndex != tabControl.Items.Count - 1;
		btnNext.IsDefault = btnNext.IsEnabled;
		btnUpdate.IsDefault = !btnNext.IsDefault;
		method_10();
	}

	private void Sheet_TextChanged(object sender, TextChangedEventArgs e)
	{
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
		return true;
	}

	private void method_9()
	{
		Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMasterDataProvider().GetMachineMastersMachineNames();
		Dictionary<int, string> itemsSource = machineMastersMachineNames.Where((KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value.ToLower() == "PLASMA".ToLower()).ToDictionary((KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value);
		cmbMachine.ItemsSource = itemsSource;
	}

	private void method_10()
	{
		if (OptionDialogTabs == null || OptionDialogTabs.Count == 0)
		{
			return;
		}
		if (OptionDialogTabs.Count == 1)
		{
			btnBack.IsEnabled = false;
			btnNext.IsEnabled = false;
			return;
		}
		if (OptionDialogTabs.First() == (CommonEnums.PipeOptionDialogTabs)tabControl.SelectedIndex)
		{
			btnBack.IsEnabled = false;
		}
		if (OptionDialogTabs.Last() == (CommonEnums.PipeOptionDialogTabs)tabControl.SelectedIndex)
		{
			btnNext.IsEnabled = false;
			btnUpdate.Focus();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_11(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}

	[CompilerGenerated]
	private static CommonEnums.PipeOptionDialogTabs smethod_0(CommonEnums.PipeOptionDialogTabs pipeOptionDialogTabs_0)
	{
		return pipeOptionDialogTabs_0;
	}

	[CompilerGenerated]
	private static bool smethod_1(KeyValuePair<int, string> keyValuePair_0)
	{
		return keyValuePair_0.Value.ToLower() == "PLASMA".ToLower();
	}

	[CompilerGenerated]
	private static int smethod_2(KeyValuePair<int, string> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static string smethod_3(KeyValuePair<int, string> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}
}
