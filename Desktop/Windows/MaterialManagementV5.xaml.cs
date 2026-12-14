using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Markup;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.CommonResources;
using SteelsCAM.Data;
using SteelsCAM.Data.Providers;
using SteelsCAM.Data.Model;

namespace SteelsCAM.Desktop;

public partial class MaterialManagementV5 : WindowBase, IComponentConnector, IStyleConnector
{
	[CompilerGenerated]
	private sealed class Class139
	{
		public MaterialDataSet.MaterialThicknessRow materialThicknessRow_0;

		public bool method_0(PairItem pairItem_0)
		{
			return pairItem_0.OldValue.Equals(materialThicknessRow_0.MaterialId);
		}
	}

	[CompilerGenerated]
	private sealed class Class140
	{
		public MaterialDataSet.MachineMasterRow machineMasterRow_0;

		public bool method_0(DataRow dataRow_0)
		{
			return dataRow_0["MachineId"].ToString() == machineMasterRow_0.MachineId.ToString();
		}
	}

	[CompilerGenerated]
	private sealed class Class141
	{
		public MaterialDataSet.MaterialMasterRow materialMasterRow_0;

		public bool method_0(DataRow dataRow_0)
		{
			return dataRow_0["MaterialId"].ToString() == materialMasterRow_0.MaterialId.ToString();
		}
	}

	[CompilerGenerated]
	private sealed class Class142
	{
		public MaterialDataSet.MaterialTypeRow materialTypeRow_0;

		public bool method_0(DataRow dataRow_0)
		{
			return dataRow_0["MaterialTypeId"].ToString() == materialTypeRow_0.MaterialTypeId.ToString();
		}
	}

	[CompilerGenerated]
	private sealed class Class143
	{
		public MaterialDataSet.MaterialThicknessRow materialThicknessRow_0;

		public bool method_0(DataRow dataRow_0)
		{
			return dataRow_0["MaterialThicknessId"].ToString() == materialThicknessRow_0.MaterialThicknessId.ToString();
		}
	}

	[CompilerGenerated]
	private sealed class Class144
	{
		public object object_0;

		public bool method_0(DataGridColumn dataGridColumn_0)
		{
			return dataGridColumn_0.HeaderStyle == object_0;
		}
	}

	private const string string_0 = "MaterialName";

	private const string MaterialDensity = "MaterialDensity";

	private const string string_1 = "MaterialId";

	private const string string_2 = "MaterialTypeName";

	private const string string_3 = "MaterialTypeId";

	private const string string_4 = "MaterialThicknessId";

	private const string Offset = "Offset";

	private const string Thickness = "Thickness";

	private const string CuttingSpeed = "CuttingSpeed";

	private DataTable dataTable_0;

	private DataTable dataTable_1;

	private DataSet dataSet_0 = new DataSet();

	public ResourceManager ObjResourceManager = CustomResourceManager.CResourceManager();

	private readonly object object_0 = new object();

	private bool bool_0;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private int int_1;

	[CompilerGenerated]
	private int int_2;

	[CompilerGenerated]
	private int int_3;

	[CompilerGenerated]
	private int int_4;

	[CompilerGenerated]
	private static Func<DataRow, long> func_0;

	[CompilerGenerated]
	private static Func<long, int, PairItem> func_1;

	[CompilerGenerated]
	private static Func<DataRow, long> func_2;

	[CompilerGenerated]
	private static Func<long, int, PairItem> func_3;

	[CompilerGenerated]
	private static Func<DataRow, long> func_4;

	[CompilerGenerated]
	private static Func<long, int, PairItem> func_5;

	[CompilerGenerated]
	private static Func<DataRow, long> func_6;

	[CompilerGenerated]
	private static Func<PairItem, long> func_7;

	[CompilerGenerated]
	private static Func<DataColumn, string> func_8;

	public int SelectedMachineId
	{
		get
		{
			if (!(dgvMachines.SelectedValue is DataRowView))
			{
				return -1;
			}
			DataRow row = (dgvMachines.SelectedValue as DataRowView).Row;
			if (row is MaterialDataSet.MachineMasterRow machineMasterRow)
			{
				return (int)machineMasterRow.MachineId;
			}
			return -1;
		}
	}

	public int SelectedMaterialId
	{
		get
		{
			if (!(dgvMaterials.SelectedValue is DataRowView))
			{
				return -1;
			}
			DataRow row = (dgvMaterials.SelectedValue as DataRowView).Row;
			if (row is MaterialDataSet.MaterialMasterRow materialMasterRow)
			{
				return (int)materialMasterRow.MaterialId;
			}
			return -1;
		}
	}

	public int SelectedMaterialTypeId
	{
		get
		{
			if (!(dgvMaterialType.SelectedValue is DataRowView))
			{
				return -1;
			}
			DataRow row = (dgvMaterialType.SelectedValue as DataRowView).Row;
			if (row is MaterialDataSet.MaterialTypeRow materialTypeRow)
			{
				return (int)materialTypeRow.MaterialTypeId;
			}
			return -1;
		}
	}

	public int SelectedMaterialThicknessId
	{
		get
		{
			if (!(dgvMaterialThickness.SelectedValue is DataRowView))
			{
				return -1;
			}
			DataRow row = (dgvMaterialThickness.SelectedValue as DataRowView).Row;
			if (row is MaterialDataSet.MaterialThicknessRow materialThicknessRow)
			{
				return (int)materialThicknessRow.MaterialThicknessId;
			}
			return -1;
		}
	}

	public int LastSelectedMachineIndex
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

	public int LastSelectedMaterialIndex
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

	public int LastSelectedMaterialTypeIndex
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

	public int LastSelectedMaterialThicknessIndex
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

	public int LastSelectedMaterialThicknessId
	{
		[CompilerGenerated]
		get
		{
			return int_4;
		}
		[CompilerGenerated]
		set
		{
			int_4 = value;
		}
	}

	private readonly UcLeadSettings leadSettings;

	public MaterialManagementV5()
	{
		MaterialDataProvider.ResetDataSet();
		InitializeComponent();
		leadSettings = new UcLeadSettings { MinWidth = 540, IsLineArcSelectionVisible = false };
		var leadSettingsScroll = new Avalonia.Controls.ScrollViewer
		{
			Content = leadSettings,
			VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto
		};
		leadSettingsHost.Child = new WpfAvaloniaHost(leadSettingsScroll, focusableContent: true);
		void ApplyLeadTheme(object sender, EventArgs args) => DialogHelper.ApplyThemeResources(leadSettings, TryFindResource);
		ApplyLeadTheme(this, EventArgs.Empty);
		AppTheme.Changed += ApplyLeadTheme;
		Closed += (_, _) => AppTheme.Changed -= ApplyLeadTheme;
		InitializeMaterialGrids();
	}

	private void InitializeMaterialGrids()
	{
		cuttingTypeColumn.ItemsSource = MaterialTypeDataProvider.GetMaterialTypeDataProvider().GetCuttingTypes();
		var materialMasters = (ObjectDataProvider)FindResource("MaterialMasters");
		using (materialMasters.DeferRefresh())
		{
			materialMasters.ObjectInstance = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
			materialMasters.MethodName = nameof(MaterialMasterDataProvider.GetMaterialMasters);
			materialMasters.MethodParameters.Add(int.MinValue);
		}
		var materialTypes = (ObjectDataProvider)FindResource("MaterialTypes");
		using (materialTypes.DeferRefresh())
		{
			materialTypes.ObjectInstance = MaterialTypeDataProvider.GetMaterialTypeDataProvider();
			materialTypes.MethodName = nameof(MaterialTypeDataProvider.GetMaterialTypes);
			materialTypes.MethodParameters.Add(int.MinValue);
		}
		var materialThicknesses = (ObjectDataProvider)FindResource("MaterialThicknesses");
		using (materialThicknesses.DeferRefresh())
		{
			materialThicknesses.ObjectInstance = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
			materialThicknesses.MethodName = nameof(MaterialThicknessDataProvider.GetMaterialThicknesses);
			materialThicknesses.MethodParameters.Add(int.MinValue);
			materialThicknesses.MethodParameters.Add(int.MinValue);
		}
		var machineMasters = (ObjectDataProvider)FindResource("MachineMasters");
		using (machineMasters.DeferRefresh())
		{
			machineMasters.ObjectInstance = MachineMasterDataProvider.GetMachineMasterDataProvider();
			machineMasters.MethodName = nameof(MachineMasterDataProvider.GetMachineMasters);
		}
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		dgvMachines.SelectedIndex = 0;
	}

	private void method_2(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			if (SelectedMachineId >= 0)
			{
				ObjectDataProvider objectDataProvider = FindResource("MaterialMasters") as ObjectDataProvider;
				using (objectDataProvider.DeferRefresh())
				{
					objectDataProvider.MethodParameters.Clear();
					objectDataProvider.MethodParameters.Add(SelectedMachineId);
				}
			}
			dgvMaterials.SelectedIndex = 0;
			method_34();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void dgvMachines_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			ObjectDataProvider objectDataProvider = FindResource("MaterialMasters") as ObjectDataProvider;
			using (objectDataProvider.DeferRefresh())
			{
				objectDataProvider.MethodParameters.Clear();
				objectDataProvider.MethodParameters.Add(SelectedMachineId);
			}
			dgvMaterials.SelectedIndex = 0;
			method_34();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void dgvMaterials_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			ObjectDataProvider objectDataProvider = FindResource("MaterialTypes") as ObjectDataProvider;
			using (objectDataProvider.DeferRefresh())
			{
				objectDataProvider.MethodParameters.Clear();
				objectDataProvider.MethodParameters.Add(SelectedMaterialId);
			}
			dgvMaterialType.SelectedIndex = 0;
			method_35();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public void FillMaterialMastergrid()
	{
		try
		{
			MaterialMaster materialMaster = new MaterialMaster();
			dataSet_0 = materialMaster.LoadAllRecords();
			if (dataSet_0 != null && dataSet_0.Tables.Count != 0)
			{
				dgvMaterials.Columns[0].Visibility = Visibility.Hidden;
				dgvMaterials.Columns[1].Width = 110.0;
				dgvMaterials.Columns[2].Width = 110.0;
				_ = dgvMaterials.Items.Count;
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_4(object sender, DataRowChangeEventArgs e)
	{
		MaterialMaster materialMaster = new MaterialMaster();
		string text = Convert.ToString(e.Row["MaterialName"]);
		string text2 = Convert.ToString(e.Row["MaterialDensity"]);
		string text3 = string.Empty;
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || !method_25(text2))
		{
			return;
		}
		materialMaster.MaterialName = text;
		materialMaster.MaterialDensity = Convert.ToSingle(text2);
		if (e.Action == DataRowAction.Add)
		{
			text3 = materialMaster.Add();
		}
		else if (e.Action == DataRowAction.Change)
		{
			int num = 0;
			if (e.Row["MaterialId"].GetType() != typeof(DBNull))
			{
				num = (int)e.Row["MaterialId"];
			}
			text3 = materialMaster.Update(num);
		}
		if (string.IsNullOrEmpty(text3) || text3 == "SUCCESS")
		{
			return;
		}
		if (text3 == "FAILURE")
		{
			string text4 = string.Empty;
			switch (e.Action)
			{
			case DataRowAction.Add:
				text4 = GetUIMessage("DATA_ADD_FAILED");
				break;
			case DataRowAction.Change:
				text4 = GetUIMessage("DATA_UPDATE_FAILED");
				break;
			}
			Common.ShowMessage(this, text4, GetUIMessage("MATERIALMANAGEMENTCAPTION"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else
		{
			Common.ShowMessage(this, text3, GetUIMessage("MATERIALMANAGEMENTCAPTION"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void method_5(object sender, DataRowChangeEventArgs e)
	{
		MaterialMaster materialMaster = new MaterialMaster();
		int num = 0;
		if (e.Row["MaterialId"].GetType() != typeof(DBNull))
		{
			num = Convert.ToInt32(e.Row["MaterialId"]);
		}
		if (materialMaster.CanMaterialBeDeleted(num))
		{
			string text = materialMaster.Delete(num);
			FillMaterialMastergrid();
			if (text == "FAILURE")
			{
				Common.ShowMessage(this, GetUIMessage("DATA_DELETE_FAILED"), GetUIMessage("MATERIALMANAGEMENTCAPTION"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		else
		{
			Common.ShowMessage(this, GetUIMessage("VAL_MATERIAL_DELETE"), GetUIMessage("MATERIALMANAGEMENTCAPTION"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			FillMaterialMastergrid();
		}
	}

	private void method_6(object sender, DataRowChangeEventArgs e)
	{
		FillMaterialMastergrid();
	}

	private void method_7(object sender, DataRowChangeEventArgs e)
	{
		FillMaterialMastergrid();
	}

	private void method_8(string string_5)
	{
		try
		{
			if (dgvMaterialType.SelectedItem == null || !(dgvMaterialType.SelectedItem is DataRowView { Row: MaterialDataSet.MaterialTypeRow row }) || row.IsMaterialTypeNameNull() || row.IsCuttingTypeNull() || SelectedMaterialId < 0 || SelectedMaterialTypeId < 0)
			{
				return;
			}
			ObjectDataProvider objectDataProvider = FindResource("MaterialThicknesses") as ObjectDataProvider;
			using (objectDataProvider.DeferRefresh())
			{
				objectDataProvider.MethodParameters.Clear();
				if (string.IsNullOrEmpty(string_5))
				{
					string_5 = row.CuttingType;
				}
				objectDataProvider.MethodParameters.Add(SelectedMaterialId);
				objectDataProvider.MethodParameters.Add(SelectedMaterialTypeId);
				method_12(string_5);
			}
		}
		catch (StrongTypingException exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void dgvMaterialType_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		bool flag = SelectedMaterialId >= 0 && SelectedMaterialTypeId >= 0;
		if (e.OriginalSource.GetType().DeclaringType != null)
		{
			Type declaringType = e.OriginalSource.GetType().DeclaringType;
			if (declaringType != null && declaringType == typeof(DataGridComboBoxColumn))
			{
				if (flag)
				{
					string cuttingType = ((dgvMaterialType.SelectedValue as DataRowView).Row as MaterialDataSet.MaterialTypeRow).CuttingType;
					method_12(cuttingType);
				}
				return;
			}
		}
		ObjectDataProvider objectDataProvider = FindResource("MaterialThicknesses") as ObjectDataProvider;
		using (objectDataProvider.DeferRefresh())
		{
			objectDataProvider.MethodParameters.Clear();
			objectDataProvider.MethodParameters.Add(SelectedMaterialId);
			objectDataProvider.MethodParameters.Add(SelectedMaterialTypeId);
		}
		try
		{
			if (flag)
			{
				string cuttingType2 = ((dgvMaterialType.SelectedValue as DataRowView).Row as MaterialDataSet.MaterialTypeRow).CuttingType;
				method_12(cuttingType2);
			}
			dgvMaterialThickness.SelectedIndex = 0;
			method_36();
		}
		catch (StrongTypingException)
		{
		}
	}

	private void method_9(object sender, SelectedCellsChangedEventArgs e)
	{
		bool flag = SelectedMaterialId >= 0 && SelectedMaterialTypeId >= 0;
		ObjectDataProvider objectDataProvider = FindResource("MaterialThicknesses") as ObjectDataProvider;
		using (objectDataProvider.DeferRefresh())
		{
			objectDataProvider.MethodParameters.Clear();
			objectDataProvider.MethodParameters.Add(SelectedMaterialId);
			objectDataProvider.MethodParameters.Add(SelectedMaterialTypeId);
		}
		try
		{
			if (flag)
			{
				string cuttingType = ((dgvMaterialType.SelectedValue as DataRowView).Row as MaterialDataSet.MaterialTypeRow).CuttingType;
				method_12(cuttingType);
				dgvMaterialThickness.SelectedIndex = 0;
				method_36();
			}
		}
		catch (StrongTypingException)
		{
		}
	}

	private void method_10(object sender, DataGridPreparingCellForEditEventArgs e)
	{
		if (e.EditingElement is System.Windows.Controls.ComboBox comboBox)
		{
			comboBox.SelectionChanged -= method_11;
			comboBox.SelectionChanged += method_11;
		}
	}

	private void method_11(object sender, SelectionChangedEventArgs e)
	{
		if (sender is System.Windows.Controls.ComboBox { SelectedItem: not null } comboBox)
		{
			method_8(comboBox.SelectedItem.ToString());
			method_12(comboBox.SelectedItem.ToString());
			e.Handled = true;
		}
	}

	private void method_12(string string_5)
	{
		if (dgvMaterialThickness.Items.Count == 0)
		{
			dgvMaterialThickness.Columns[3].Visibility = Visibility.Collapsed;
		}
		dgvMaterialThickness.Columns[4].Visibility = Visibility.Collapsed;
		dgvMaterialThickness.Columns[5].Visibility = Visibility.Collapsed;
		dgvMaterialThickness.Columns[6].Visibility = Visibility.Collapsed;
		dgvMaterialThickness.Columns[7].Visibility = Visibility.Collapsed;
		dgvMaterialThickness.Columns[8].Visibility = Visibility.Collapsed;
		dgvMaterialThickness.Columns[9].Visibility = Visibility.Collapsed;
		dgvMaterialThickness.Columns[10].Visibility = Visibility.Collapsed;
		if (string_5 == MaterialTypeDataProvider.MaterialType_CuttingType.Oxy.ToString())
		{
			dgvMaterialThickness.Columns[5].Visibility = Visibility.Visible;
			dgvMaterialThickness.Columns[6].Visibility = Visibility.Visible;
			dgvMaterialThickness.Columns[7].Visibility = Visibility.Visible;
		}
		else
		{
			dgvMaterialThickness.Columns[5].Visibility = Visibility.Visible;
			dgvMaterialThickness.Columns[8].Visibility = Visibility.Visible;
			dgvMaterialThickness.Columns[9].Visibility = Visibility.Visible;
			dgvMaterialThickness.Columns[10].Visibility = Visibility.Visible;
		}
	}

	private void method_13()
	{
	}

	private void method_14(object sender, DataRowChangeEventArgs e)
	{
		method_13();
	}

	private void method_15(object sender, DataRowChangeEventArgs e)
	{
		int num = 0;
		if (e.Row["MaterialTypeId"].GetType() != typeof(DBNull))
		{
			num = Convert.ToInt32(e.Row["MaterialTypeId"]);
		}
		MaterialType materialType = new MaterialType();
		if (materialType.CanMaterialTypeBeDeleted(num))
		{
			string text = materialType.Delete(num);
			if (text == "FAILURE")
			{
				Common.ShowMessage(this, GetUIMessage("DATA_DELETE_FAILED"), GetUIMessage("MATERIALMANAGEMENTCAPTION"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		else
		{
			Common.ShowMessage(this, GetUIMessage("VAL_MATERIAL_TYPE_DELETE"), GetUIMessage("MATERIALMANAGEMENTCAPTION"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void method_16(object sender, DataRowChangeEventArgs e)
	{
		method_13();
	}

	private void dgvMaterialThickness_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		method_22(SelectedMaterialThicknessId);
	}

	private void method_17()
	{
	}

	private void method_18(object sender, DataGridViewDataErrorEventArgs e)
	{
		e.Cancel = true;
		dgvMaterialThickness.CancelEdit();
	}

	private void method_19(object sender, DataRowChangeEventArgs e)
	{
		int num = 0;
		if (e.Row["MaterialThicknessId"].GetType() != typeof(DBNull))
		{
			num = (int)e.Row["MaterialThicknessId"];
		}
		MaterialThickness materialThickness = new MaterialThickness();
		string text = materialThickness.Delete(num);
		if (text == "FAILURE")
		{
			Common.ShowMessage(this, GetUIMessage("DATA_DELETE_FAILED"), GetUIMessage("MATERIALMANAGEMENTCAPTION"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void method_20(object sender, DataRowChangeEventArgs e)
	{
		method_17();
	}

	private void method_21(object sender, DataRowChangeEventArgs e)
	{
		method_17();
	}

	private void method_22(int int_5)
	{
		leadSettings.Load(SelectedMachineId, SelectedMaterialId, SelectedMaterialTypeId, int_5);
	}

	private void method_23()
	{
		leadSettings.MaterialThicknessId = LastSelectedMaterialThicknessId;
		leadSettings.Save();
	}

	private void btnSaveLeadSettings_Click(object sender, RoutedEventArgs e)
	{
		lock (object_0)
		{
			try
			{
				LastSelectedMachineIndex = dgvMachines.SelectedIndex;
				LastSelectedMaterialIndex = dgvMaterials.SelectedIndex;
				LastSelectedMaterialTypeIndex = dgvMaterialType.SelectedIndex;
				LastSelectedMaterialThicknessIndex = dgvMaterialThickness.SelectedIndex;
				LastSelectedMaterialThicknessId = SelectedMaterialThicknessId;
				using PleaseWaitDialog pleaseWaitDialog = new PleaseWaitDialog();
				pleaseWaitDialog.Show();
				AddOrUpdateData();
				method_23();
				MaterialDataProvider.ResetDataSet();
				InitializeMaterialGrids();
				if (LastSelectedMachineIndex >= 0)
				{
					dgvMachines.SelectedIndex = LastSelectedMachineIndex;
				}
				if (LastSelectedMaterialIndex >= 0)
				{
					dgvMaterials.SelectedIndex = LastSelectedMaterialIndex;
				}
				if (LastSelectedMaterialTypeIndex >= 0)
				{
					dgvMaterialType.SelectedIndex = LastSelectedMaterialTypeIndex;
				}
				if (LastSelectedMaterialThicknessIndex >= 0)
				{
					dgvMaterialThickness.SelectedIndex = LastSelectedMaterialThicknessIndex;
				}
				method_24();
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
				Common.ShowMessage(GetUIMessage("LEAD_SETTINGS_SAVING_FAILED"), GetUIMessage("LEAD_SETTINGS"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
	}

	private void method_24()
	{
		LastSelectedMaterialTypeIndex = -1;
		LastSelectedMaterialIndex = -1;
		LastSelectedMachineIndex = -1;
		LastSelectedMaterialThicknessIndex = -1;
	}

	public void AddOrUpdateData()
	{
		int previousId = SelectedMaterialThicknessId;
		int savedId = checked((int)MaterialDataProvider.SaveChanges(previousId));
		if (previousId != savedId)
		{
			leadSettings.MaterialThicknessId = savedId;
			LastSelectedMaterialThicknessId = savedId;
		}
	}

	private void btnResetLeadSettings_Click(object sender, RoutedEventArgs e)
	{
		using PleaseWaitDialog pleaseWaitDialog = new PleaseWaitDialog();
		pleaseWaitDialog.Show();
		_ = SelectedMaterialId;
		_ = SelectedMaterialTypeId;
		_ = SelectedMaterialThicknessId;
		MaterialDataProvider.ResetDataSet();
		InitializeMaterialGrids();
		leadSettings.UseLeadSettingFromDatabase();
	}

	public string GetUIMessage(string string_5)
	{
		return ObjResourceManager.GetString(string_5, Thread.CurrentThread.CurrentUICulture);
	}

	private bool method_25(string string_5)
	{
		float.TryParse(string_5, out var result);
		return result > 0f;
	}

	private void method_26()
	{
		MaterialDataProvider.FlushDataSet();
	}

	private void method_27(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !smethod_2(e.Text);
		base.OnPreviewTextInput(e);
	}

	private void method_28(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (e.Source is System.Windows.Controls.TextBox textBox && string.IsNullOrEmpty(textBox.Text))
		{
			textBox.Text = "0";
		}
	}

	private static bool smethod_2(string string_5)
	{
		int num = 0;
		while (true)
		{
			if (num < string_5.Length)
			{
				char c = string_5[num];
				if (c != '.' && !char.IsNumber(c))
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	private void method_29(object sender, DataGridRowEventArgs e)
	{
	}

	private void method_30()
	{
		Configuration configuration = Configuration.GetConfiguration();
		if (configuration.UseLeadSettingsFromDatabase || configuration.UseOffsetFromDatabase)
		{
			Configuration.Save(configuration);
			configuration = Configuration.GetConfigurationCloned();
		}
	}

	private void btnClose_Click(object sender, RoutedEventArgs e)
	{
		method_26();
		method_30();
		Close();
	}

	private void method_31(object sender, CancelEventArgs e)
	{
		method_26();
		method_30();
	}

	private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			method_26();
			method_30();
			Close();
		}
	}

	private void btnConsumableCosts_Click(object sender, RoutedEventArgs e)
	{
		FrmConsumableCostManagment frmConsumableCostManagment = new FrmConsumableCostManagment();
		DialogHelper.ShowAvaloniaDialog(this, frmConsumableCostManagment);
	}

	private void method_32(object sender, DataTransferEventArgs e)
	{
		if (e.TargetObject is not FrameworkElement element || element.DataContext is not DataRowView item)
		{
			return;
		}

		var cell = FindDataGridCell(element);
		if (cell?.Column != null && GetColumnName(cell.Column) is string name &&
		    item.Row.Table.Columns.Contains(name) && element is TextBlock)
		{
			var row = item.Row;
			bool changed = !row.HasVersion(DataRowVersion.Original) || !Equals(row[name], row[name, DataRowVersion.Original]);
			SetModifiedForeground(element, changed);
		}
	}

	private void method_34() => RefreshDisplayedEdits(dgvMaterials);
	private void method_35() => RefreshDisplayedEdits(dgvMaterialType);
	private void method_36() => RefreshDisplayedEdits(dgvMaterialThickness);

	private static void RefreshDisplayedEdits(System.Windows.Controls.DataGrid grid)
	{
		if (grid.SelectedItem is not DataRowView item)
		{
			return;
		}

		foreach (var column in grid.Columns)
		{
			if (GetColumnName(column) is string name && item.Row.Table.Columns.Contains(name) &&
			    column.GetCellContent(item) is TextBlock text)
			{
				var row = item.Row;
				bool changed = !row.HasVersion(DataRowVersion.Original) ||
				               !Equals(row[name], row[name, DataRowVersion.Original]);
				SetModifiedForeground(text, changed);
			}
		}
	}

	private static System.Windows.Controls.DataGridCell FindDataGridCell(DependencyObject element)
	{
		while (element != null && element is not System.Windows.Controls.DataGridCell)
		{
			element = VisualTreeHelper.GetParent(element);
		}
		return element as System.Windows.Controls.DataGridCell;
	}

	private static string GetColumnName(DataGridColumn column) =>
		column is DataGridBoundColumn bound && bound.Binding is System.Windows.Data.Binding binding
			? binding.Path?.Path : column.SortMemberPath;

	private static void SetModifiedForeground(FrameworkElement element, bool modified)
	{
		if (modified)
		{
			element.SetResourceReference(TextElement.ForegroundProperty, "ThemeDanger");
		}
		else
		{
			element.ClearValue(TextElement.ForegroundProperty);
		}
	}

	private void method_41(object sender, DataGridCellEditEndingEventArgs e) => MarkEditedCell(e);
	private void method_42(object sender, DataGridCellEditEndingEventArgs e) => MarkEditedCell(e);
	private void method_43(object sender, DataGridCellEditEndingEventArgs e) => MarkEditedCell(e);
	private void method_44(object sender, DataGridCellEditEndingEventArgs e) => MarkEditedCell(e);

	private static void MarkEditedCell(DataGridCellEditEndingEventArgs edit)
	{
		if (edit.Row.Item is not DataRowView item ||
		    GetColumnName(edit.Column) is not string column || !item.Row.Table.Columns.Contains(column))
		{
			return;
		}

		var row = item.Row;
		bool hasOriginal = row.HasVersion(DataRowVersion.Original);
		bool changed = edit.EditAction == DataGridEditAction.Commit && (!hasOriginal ||
			!string.Equals(
				(edit.EditingElement as System.Windows.Controls.TextBox)?.Text ?? Convert.ToString(row[column]),
				Convert.ToString(row[column, DataRowVersion.Original]), StringComparison.Ordinal));
		var cell = FindDataGridCell(edit.EditingElement);
		if (cell != null)
		{
			SetModifiedForeground(cell, changed);
		}
	}

	private void method_46(object sender, RoutedEventArgs e)
	{
		if (sender is not System.Windows.Controls.CheckBox checkBox || checkBox.DataContext is not DataRowView item)
		{
			return;
		}

		var row = item.Row;
		if (!row.HasVersion(DataRowVersion.Original) ||
		    !Equals(checkBox.IsChecked, row["IsEnable", DataRowVersion.Original]))
		{
			checkBox.SetResourceReference(System.Windows.Controls.Control.BorderBrushProperty, "ThemeDanger");
		}
		else
		{
			checkBox.ClearValue(System.Windows.Controls.Control.BorderBrushProperty);
		}
	}

	[CompilerGenerated]
	private static long smethod_3(DataRow dataRow_0)
	{
		return (long)dataRow_0.ItemArray[0];
	}

	[CompilerGenerated]
	private static PairItem smethod_4(long long_0, int int_5)
	{
		return new PairItem(long_0, 0L);
	}

	[CompilerGenerated]
	private static long smethod_5(DataRow dataRow_0)
	{
		return (long)dataRow_0.ItemArray[0];
	}

	[CompilerGenerated]
	private static PairItem smethod_6(long long_0, int int_5)
	{
		return new PairItem(long_0, 0L);
	}

	[CompilerGenerated]
	private static long smethod_7(DataRow dataRow_0)
	{
		return (long)dataRow_0.ItemArray[0];
	}

	[CompilerGenerated]
	private static PairItem smethod_8(long long_0, int int_5)
	{
		return new PairItem(long_0, 0L);
	}

	[CompilerGenerated]
	private static long smethod_9(DataRow dataRow_0)
	{
		return (long)dataRow_0.ItemArray[1];
	}

	[CompilerGenerated]
	private static long smethod_10(PairItem pairItem_0)
	{
		return pairItem_0.NewValue;
	}

	[CompilerGenerated]
	private static string smethod_11(DataColumn dataColumn_0)
	{
		return dataColumn_0.ColumnName;
	}

	[CompilerGenerated]
	private bool method_47(DataRow dataRow_0)
	{
		return dataRow_0["MachineId"].ToString() == SelectedMachineId.ToString();
	}

	[CompilerGenerated]
	private bool method_48(DataRow dataRow_0)
	{
		return dataRow_0["MaterialId"].ToString() == SelectedMaterialId.ToString();
	}

	[CompilerGenerated]
	private bool method_49(DataRow dataRow_0)
	{
		return dataRow_0["MaterialTypeId"].ToString() == SelectedMaterialTypeId.ToString();
	}

	[CompilerGenerated]
	private bool method_50(DataRow dataRow_0)
	{
		return dataRow_0["MaterialThicknessId"].ToString() == SelectedMaterialThicknessId.ToString();
	}

	[CompilerGenerated]
	private bool method_51(DataRow dataRow_0)
	{
		return dataRow_0["MachineId"].ToString() == SelectedMachineId.ToString();
	}
}
