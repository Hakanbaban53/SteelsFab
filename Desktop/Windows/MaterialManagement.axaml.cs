using SteelsCAM.Data;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using SteelsCAM.Appearance;
using SteelsCAM.Data.Providers;
using SteelsCAM.Localization;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.Desktop.Windows
{
    internal partial class MaterialManagement : UserControl
    {
        private bool loadingGrids;

        internal string Title => (string)Resources["MaterialManagement"]!;
        internal event Action? Finished;
        internal Func<Task> PresentConsumableCosts { get; set; } = null!;
        internal Func<DialogMessage, string, Task>? PresentMessage { get; set; }

        public MaterialManagement()
        {
            MaterialDataProvider.ResetDataSet();
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "materialmanagement");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            Loaded += InitializeSession;
            AddHandler(KeyDownEvent, CloseOnEscape);

            foreach (DataGrid grid in new[] { dgvMachines, dgvMaterials, dgvMaterialType, dgvMaterialThickness })
            {
                grid.AddHandler(KeyDownEvent, Grid_KeyDown, RoutingStrategies.Tunnel);
                foreach (MaterialGridColumn column in grid.Columns.OfType<MaterialGridColumn>())
                {
                    column.Header = new TextBlock
                    {
                        Text = LocalizedText.Get("Wpf.materialmanagement." + column.TitleKey),
                        TextWrapping = TextWrapping.WrapWithOverflow,
                        FontWeight = FontWeight.SemiBold
                    };
                }
            }
            dgvMaterialType.PreparingCellForEdit += (_, args) =>
            {
                if (args.EditingElement is ComboBox choices)
                {
                    choices.SelectionChanged += (_, selection) =>
                        ShowThicknessColumns((choices.SelectedItem as string)!);
                }
            };
        }

        private int SelectedMachineId => SelectedId(dgvMachines, "MachineId");
        private int SelectedMaterialId => SelectedId(dgvMaterials, "MaterialId");
        private int SelectedMaterialTypeId => SelectedId(dgvMaterialType, "MaterialTypeId");
        private int SelectedMaterialThicknessId => SelectedId(dgvMaterialThickness, "MaterialThicknessId");

        private static int SelectedId(DataGrid grid, string field)
        {
            return grid.SelectedItem is MaterialGridRow row && row[field] is long id ? checked((int)id) : -1;
        }

        private void InitializeSession(object? sender, RoutedEventArgs e)
        {
            Loaded -= InitializeSession;
            InitializeMaterialGrids();
        }

        internal void UseTouchLayout()
        {
            Classes.Add("touch");
            leadSettings.Classes.Add("touch");
            leadSettings.MinWidth = 0;
            LeadSettingsScroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            LeadSettingsScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
            MaterialParameters.RowDefinitions[0].Height = new GridLength(232);
            MaterialParameters.RowDefinitions[2].Height = GridLength.Auto;
            dgvMachines.Columns[0].Width = new DataGridLength(44);
            foreach (DataGrid grid in new[] { dgvMachines, dgvMaterials, dgvMaterialType, dgvMaterialThickness })
            {
                grid.Columns.Insert(0, new DataGridTemplateColumn
                {
                    Width = new DataGridLength(44),
                    IsReadOnly = true,
                    CellTemplate = new FuncDataTemplate<MaterialGridRow>((row, _) => CreateDeleteButton(grid, row))
                });
            }
        }

        private Button CreateDeleteButton(DataGrid grid, MaterialGridRow row)
        {
            Button button = new()
            {
                Width = 44,
                Height = 44,
                Padding = default,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                Content = new AvaloniaCommandIcon { IconName = "deletered", Width = 18, Height = 18 },
            };
            string? label = LocalizedText.Get("Wpf.ucoptiondialog.Delete");
            Avalonia.Automation.AutomationProperties.SetName(button, label);
            ToolTip.SetTip(button, label);
            void Update()
            {
                button.IsVisible = row.View.AllowDelete && !row.IsPlaceholder;
            }

            button.Loaded += (_, _) =>
            {
                row.Changed += Update;
                Update();
            };
            button.Unloaded += (_, _) => row.Changed -= Update;
            button.Click += (_, _) => DeleteRow(grid, row);
            Update();
            return button;
        }

        private void InitializeMaterialGrids(int machineIndex = 0, int materialIndex = 0, int typeIndex = 0, int thicknessIndex = 0)
        {
            MaterialGridColumn cuttingType = dgvMaterialType.Columns.OfType<MaterialGridColumn>().Single(column => column.Field == "CuttingType");
            cuttingType.Choices = MaterialTypeDataProvider.CuttingTypes;
            loadingGrids = true;
            try
            {
                SetRows(dgvMachines, MachineMasterDataProvider.Machines, machineIndex);
                LoadMaterials(materialIndex);
                LoadMaterialTypes(typeIndex);
                LoadThicknesses(thicknessIndex);
            }
            finally
            {
                loadingGrids = false;
            }
            LoadLeadSettings(SelectedMaterialThicknessId);
        }

        private void LoadMaterials(int selectedIndex = 0)
        {
            SetRows(dgvMaterials, HasSelectedRow(dgvMachines)
                ? MaterialMasterDataProvider.Instance.GetMaterialMasters(SelectedMachineId) : null, selectedIndex);
        }

        private void LoadMaterialTypes(int selectedIndex = 0)
        {
            SetRows(dgvMaterialType, HasSelectedRow(dgvMaterials)
                ? MaterialTypeDataProvider.Instance.GetMaterialTypes(SelectedMaterialId) : null, selectedIndex);
        }

        private void LoadThicknesses(int selectedIndex = 0)
        {
            SetRows(dgvMaterialThickness, HasSelectedRow(dgvMaterialType)
                ? MaterialThicknessDataProvider.Instance.GetMaterialThicknesses(SelectedMaterialId, SelectedMaterialTypeId)
                : null, selectedIndex);
            ShowThicknessColumns(((dgvMaterialType.SelectedItem as MaterialGridRow)?["CuttingType"] as string)!);
        }

        private static bool HasSelectedRow(DataGrid grid)
        {
            return grid.SelectedItem is MaterialGridRow { IsPlaceholder: false };
        }

        private static void SetRows(DataGrid grid, DataView? view, int selectedIndex)
        {
            ObservableCollection<MaterialGridRow> rows = [];
            if (view != null)
            {
                foreach (DataRowView item in view)
                {
                    rows.Add(new MaterialGridRow(view, item));
                }

                if (view.AllowNew)
                {
                    rows.Add(new MaterialGridRow(view));
                }
            }
            grid.ItemsSource = rows;
            if (rows.Count > 0 && selectedIndex >= 0)
            {
                grid.SelectedIndex = Math.Min(selectedIndex, rows.Count - 1);
            }
        }

        private void MachinesGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (loadingGrids || e.Source != dgvMachines)
            {
                return;
            }

            loadingGrids = true;
            try
            {
                LoadMaterials();
                LoadMaterialTypes();
                LoadThicknesses();
            }
            finally
            {
                loadingGrids = false;
            }
            LoadLeadSettings(SelectedMaterialThicknessId);
        }

        private void MaterialsGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (loadingGrids || e.Source != dgvMaterials)
            {
                return;
            }

            loadingGrids = true;
            try
            {
                LoadMaterialTypes();
                LoadThicknesses();
            }
            finally
            {
                loadingGrids = false;
            }
            LoadLeadSettings(SelectedMaterialThicknessId);
        }

        private void MaterialTypeGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (loadingGrids || e.Source != dgvMaterialType)
            {
                return;
            }

            loadingGrids = true;
            try
            {
                LoadThicknesses();
            }
            finally
            {
                loadingGrids = false;
            }
            LoadLeadSettings(SelectedMaterialThicknessId);
        }

        private void ShowThicknessColumns(string cuttingType)
        {
            bool oxy = cuttingType == MaterialTypeDataProvider.MaterialTypeCuttingType.Oxy.ToString();
            foreach (MaterialGridColumn column in dgvMaterialThickness.Columns.OfType<MaterialGridColumn>())
            {
                column.IsVisible = column.Field switch
                {
                    "GasFlow" or "ArcVoltage" => false,
                    "PeircingTime" => cuttingType != null,
                    "Oxygen" or "Propane" => oxy,
                    "TorchPiercingHeight" or "TorchCuttingHeight" or "MicrojointThickness" => cuttingType != null && !oxy,
                    _ => true,
                };
            }
        }

        private void MaterialThicknessGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (!loadingGrids && e.Source == dgvMaterialThickness)
            {
                LoadLeadSettings(SelectedMaterialThicknessId);
            }
        }

        private void LoadLeadSettings(int thicknessId)
        {
            leadSettings.Load(SelectedMachineId, SelectedMaterialId, SelectedMaterialTypeId, thicknessId);
        }

        private void MarkEditedCell(object? sender, DataGridCellEditEndingEventArgs e)
        {
            if (e.Row.DataContext is not MaterialGridRow row || e.Column is not MaterialGridColumn column)
            {
                return;
            }

            if (e.EditAction != DataGridEditAction.Commit)
            {
                if (column.Field == "CuttingType")
                {
                    ShowThicknessColumns((row["CuttingType"] as string)!);
                }

                return;
            }
            object? value = e.EditingElement switch
            {
                TextBox box => box.Text,
                ComboBox combo => combo.SelectedItem,
                _ => null
            };
            if (value == null || (row.IsPlaceholder && value is string { Length: 0 }))
            {
                return;
            }

            DataGrid? grid = (DataGrid)sender!;
            try
            {
                UpdateRow(grid!, row, column.Field, value);
                if (column.Field == "CuttingType" && row == dgvMaterialType.SelectedItem)
                {
                    ShowThicknessColumns(value.ToString()!);
                }
            }
            catch (Exception error) when (error is FormatException or OverflowException or DataException)
            {
                e.Cancel = true;
                DataValidationErrors.SetErrors(e.EditingElement, [LocalizedText.Get("Common.InvalidText")!]);
            }
        }

        private void MachineEnabledChanged(object? sender, RoutedEventArgs e)
        {
            if (sender is CheckBox { DataContext: MaterialGridRow row, IsChecked: bool enabled } checkBox)
            {
                UpdateRow(dgvMachines, row, "IsEnable", enabled);
                checkBox.Classes.Set("pending", row.IsModified("IsEnable"));
            }
        }

        private static void UpdateRow(DataGrid grid, MaterialGridRow row, string field, object value)
        {
            bool wasNew = row.IsPlaceholder;
            row.SetValue(field, value);
            if (wasNew && grid.ItemsSource is ObservableCollection<MaterialGridRow> rows)
            {
                // The edited cell still belongs to the current row during CellEditEnding.
                Dispatcher.UIThread.Post(() =>
                {
                    if (ReferenceEquals(grid.ItemsSource, rows) && !rows.Any(item => item.IsPlaceholder))
                    {
                        rows.Add(new MaterialGridRow(row.View));
                    }
                });
            }
        }

        private void Grid_KeyDown(object? sender, KeyEventArgs e)
        {
            DataGrid? grid = (DataGrid)sender!;
            if (e.Key == Key.Delete && e.KeyModifiers == KeyModifiers.None && e.Source is not (TextBox or ComboBox) &&
                grid!.SelectedItem is MaterialGridRow row)
            {
                e.Handled = DeleteRow(grid, row);
            }
        }

        private bool DeleteRow(DataGrid grid, MaterialGridRow row)
        {
            if (row.IsPlaceholder || !row.View.AllowDelete || !grid.CommitEdit() ||
                grid.ItemsSource is not ObservableCollection<MaterialGridRow> rows)
            {
                return false;
            }

            int index = rows.IndexOf(row);
            if (index < 0)
            {
                return false;
            }

            try
            {
                row.Delete();
                rows.RemoveAt(index);
                if (rows.Count > 0)
                {
                    grid.SelectedIndex = Math.Min(index, rows.Count - 1);
                }
            }
            catch (DataException error)
            {
                ExceptionHelper.LogError(error);
                ShowMaterialError("DATA_DELETE_FAILED");
            }
            return true;
        }

        private void SaveLeadSettingsButton_Click(object? sender, RoutedEventArgs e)
        {
            if (!dgvMachines.CommitEdit() || !dgvMaterials.CommitEdit() ||
                !dgvMaterialType.CommitEdit() || !dgvMaterialThickness.CommitEdit())
            {
                return;
            }

            int machineIndex = dgvMachines.SelectedIndex;
            int materialIndex = dgvMaterials.SelectedIndex;
            int typeIndex = dgvMaterialType.SelectedIndex;
            int thicknessIndex = dgvMaterialThickness.SelectedIndex;
            try
            {
                AddOrUpdateData();
                MaterialDataProvider.ResetDataSet();
                InitializeMaterialGrids(machineIndex, materialIndex, typeIndex, thicknessIndex);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                ShowMaterialError("LEAD_SETTINGS_SAVING_FAILED");
            }
        }

        private void AddOrUpdateData()
        {
            int savedId = checked((int)MaterialDataProvider.SaveChanges(SelectedMaterialThicknessId));
            if (HasSelectedRow(dgvMaterialThickness))
            {
                leadSettings.MaterialThicknessId = savedId;
                leadSettings.Save();
            }
        }

        private void ResetLeadSettingsButton_Click(object? sender, RoutedEventArgs e)
        {
            _ = dgvMachines.CancelEdit();
            _ = dgvMaterials.CancelEdit();
            _ = dgvMaterialType.CancelEdit();
            _ = dgvMaterialThickness.CancelEdit();
            MaterialDataProvider.ResetDataSet();
            InitializeMaterialGrids();
        }

        private void MaterialSizeChanged(object? sender, SizeChangedEventArgs e)
        {
            bool narrow = e.NewSize.Width < 780;
            bool shortWindow = e.NewSize.Height < 440;
            bool touch = Classes.Contains("touch");
            MaterialScroll.VerticalScrollBarVisibility = touch || narrow || shortWindow
                ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;
            MaterialWorkspace.MinHeight = shortWindow && !narrow && !touch ? 380 : 0;
            const double footerRowWidth = 570;
            bool stackActions = e.NewSize.Width < (touch ? footerRowWidth : 780);
            DockPanel.SetDock(MaterialPrimaryActions, stackActions ? Dock.Bottom : Dock.Right);
            MaterialPrimaryActions.Margin = stackActions ? new Thickness(0, 5, 0, 0) : default;
            if (!e.WidthChanged)
            {
                return;
            }

            MaterialWorkspace.ColumnDefinitions[0].Width = narrow ? GridLength.Star : new GridLength(272);
            MaterialWorkspace.ColumnDefinitions[1].Width = new GridLength(narrow ? 0 : 12);
            MaterialWorkspace.ColumnDefinitions[2].Width = narrow ? new GridLength(0) : GridLength.Star;
            MaterialSelection.Height = touch ? 492 : narrow ? 370 : double.NaN;
            MaterialSelection.VerticalAlignment = touch ? VerticalAlignment.Top : VerticalAlignment.Stretch;
            MaterialParameters.Height = narrow && !touch ? 430 : double.NaN;
            MaterialParameters.Margin = narrow ? new Thickness(0, 8, 0, 0) : default;
            Grid.SetRowSpan(MaterialSelection, narrow ? 1 : 2);
            Grid.SetRow(MaterialParameters, narrow ? 1 : 0);
            Grid.SetColumn(MaterialParameters, narrow ? 0 : 2);
            Grid.SetRowSpan(MaterialParameters, narrow ? 1 : 2);
        }

        private void ShowMaterialError(string key)
        {
            string text = CommonFunction.GetUIMessage(key);
            if (PresentMessage != null)
            {
                _ = PresentMessage(new DialogMessage(text, MessageBoxButtons.Ok, MessageBoxIcon.Error), Title);
            }
            else if (TopLevel.GetTopLevel(this) is Window owner)
            {
                _ = DialogHelper.ShowOwnedMessageAsync(owner, text, Title,
                    MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        internal static void FinishSession()
        {
            MaterialDataProvider.FlushDataSet();
            Configuration configuration = Configuration.GetConfiguration();
            if (configuration.UseLeadSettingsFromDatabase || configuration.UseOffsetFromDatabase)
            {
                Configuration.Save(configuration);
            }
        }

        private void CloseButton_Click(object? sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void CloseOnEscape(object? sender, KeyEventArgs e)
        {
            if (e.Key != Key.Escape)
            {
                return;
            }

            e.Handled = true;
            Finished?.Invoke();
        }

        private async void ConsumableCostsButton_Click(object? sender, RoutedEventArgs e)
        {
            await PresentConsumableCosts().ConfigureAwait(true);
        }
    }

    internal sealed class MaterialGridColumn : DataGridTemplateColumn
    {
        private string field = null!;
        internal IEnumerable<string>? Choices { get; set; }
        public string TitleKey { get; set; } = null!;

        public string Field
        {
            get => field;
            set
            {
                field = value;
                CellTemplate = new FuncDataTemplate<MaterialGridRow>((row, _) => CreateDisplay(row));
                CellEditingTemplate = new FuncDataTemplate<MaterialGridRow>((row, _) => CreateEditor(row));
            }
        }

        private TextBlock CreateDisplay(MaterialGridRow row)
        {
            TextBlock text = new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(9, 0, 4, 0) };
            text.Classes.Add("material-value");
            void Refresh()
            {
                text.Text = Convert.ToString(row[Field], CultureInfo.CurrentCulture);
                text.Classes.Set("pending", row.IsModified(Field));
            }
            Refresh();
            text.Loaded += (_, _) =>
            {
                row.Changed += Refresh;
                Refresh();
            };
            text.Unloaded += (_, _) => row.Changed -= Refresh;
            return text;
        }

        private Control CreateEditor(MaterialGridRow row)
        {
            if (Choices != null)
            {
                return new ComboBox { ItemsSource = Choices, SelectedItem = row[Field], HorizontalAlignment = HorizontalAlignment.Stretch };
            }

            TextBox editor = new()
            {
                Text = Convert.ToString(row[Field], CultureInfo.CurrentCulture),
                MinHeight = 0,
                Padding = new Thickness(6, 0),
                VerticalContentAlignment = VerticalAlignment.Center
            };
            if (row.View.Table!.Columns[Field]?.DataType is { } type && type != typeof(string))
            {
                TextInputOptions.SetContentType(editor, TextInputContentType.Number);
            }

            editor.GotFocus += (_, _) => editor.SelectAll();
            editor.TextChanged += (_, _) => DataValidationErrors.ClearErrors(editor);
            return editor;
        }
    }

    internal sealed class MaterialGridRow(DataView view, DataRowView? item = null)
    {
        private DataRowView item = item!;
        internal DataView View { get; } = view;
        internal bool IsPlaceholder => item == null;
        internal event Action? Changed;

        public object this[string field] => (item?[field] is { } value && value != DBNull.Value ? value : null)!;

        internal bool IsModified(string field)
        {
            return item != null && (!item.Row.HasVersion(DataRowVersion.Original) ||
            !Equals(item.Row[field], item.Row[field, DataRowVersion.Original]));
        }

        internal void SetValue(string field, object value)
        {
            Type targetType = View.Table!.Columns[field]!.DataType;
            object converted = targetType != typeof(string) && value is string { Length: 0 }
                ? DBNull.Value : Convert.ChangeType(value, targetType, CultureInfo.CurrentCulture);
            if (item != null)
            {
                if (!Equals(item[field], converted))
                {
                    item[field] = converted;
                }
            }
            else
            {
                DataRowView newItem = View.AddNew();
                try
                {
                    newItem[field] = converted;
                    newItem.EndEdit();
                    item = newItem;
                }
                catch
                {
                    newItem.CancelEdit();
                    throw;
                }
            }
            Changed?.Invoke();
        }

        internal void Delete()
        {
            item.Delete();
        }
    }
}
