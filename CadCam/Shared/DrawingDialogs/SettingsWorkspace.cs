using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Avalonia.Input.TextInput;
using AvImaging = Avalonia.Media.Imaging;
using SteelsFab.Data.Providers;
using SteelsFab.Data.Model;
using SteelsFab.Data.Storage;
using Av = Avalonia.Controls;
using SteelsFab.Data;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcOptionDialog
    {
        private bool autosaveWorkspace;
        private bool synchronizingSettings;
        private bool workspaceChanged;
        private bool workspaceUnitChanged;
        private Configuration.PreferenceSession? preferenceSession;
        private Configuration.PreferenceSession? cuttingPreferenceSession;
        private Action? finishTextEdit;
        private Action? saveAngleList;
        private Action? saveExportDirectory;
        private Action? saveNestDirectory;
        private readonly Dictionary<Av.Control, Action> refreshSettings = [];
        private readonly List<Action> refreshLeadEditors = [];
        public event EventHandler? WorkspaceLanguageChanged;

        private static bool SettingsInTurkish => Configuration.GetConfiguration().CurrentLanguage == CommonEnums.ELanguare.Turkey;
        private static string? SettingsText(string key)
        {
            return Localization.LocalizedText.Get(key,
            SettingsInTurkish ? CultureInfo.GetCultureInfo("tr-TR") : null);
        }

        public void EnableAutosaveWorkspace()
        {
            autosaveWorkspace = true;
            workflowActions.IsVisible = false;
            btnUpdate.IsDefault = false;
            settingsActions.IsVisible = true;
            pdfReportSettings.pdfOptionsHeading.IsVisible = false;
            pdfReportSettings.pdfNotesSection.IsVisible = MPartInfosList is { Count: > 0 };
            tabControl.Classes.Add("settings-workspace");
            objectSnapSettings.snapSettingsLayout.MaxWidth = double.PositiveInfinity;
            objectSnapSettings.snapSettingsLayout.Margin = default;
        }

        public bool FinishAutosaveWorkspace()
        {
            if (!autosaveWorkspace)
            {
                return false;
            }
            finishTextEdit?.Invoke();
            if (tabPdfSettings.IsSelected)
            {
                _ = DgvShapeDetails.CommitEdit();
            }
            else if (tabExcelSettings.IsSelected)
            {
                _ = DgvExShapeDetails.CommitEdit();
            }

            if (workspaceChanged)
            {
                Configuration active = Configuration.GetConfiguration();
                IsShowBevelTopChanged = showBevelTopObjects != active.ShowBevelTopObjects;
                IsShowBevelSideChanged = showBevelSideObjects != active.ShowBevelSideObjects;
                IsShowBevelBottomChanged = showBevelBottomObjects != active.ShowBevelBottomObjects;
                SettingsChanged?.Invoke(this, EventArgs.Empty);
            }
            return true;
        }

        private void LoadAutosaveWorkspace()
        {
            if (!autosaveWorkspace || preferenceSession != null)
            {
                return;
            }
            _ = TrySaveSetting(() => preferenceSession = new Configuration.PreferenceSession());
            if (preferenceSession == null)
            {
                tabControl.IsEnabled = false;
                return;
            }
            SetSettingsStatus(SettingsText("Settings.ChangesSaveAutomatically"));
            UpdateWorkspaceResetHint();
            if (CurrentApplicationMode is CommonEnums.EApplicationMode.CAM or CommonEnums.EApplicationMode.PipeCam)
            {
                if (!TrySaveSetting(() => cuttingPreferenceSession = new Configuration.PreferenceSession(CurrentApplicationMode)))
                {
                    tabLeadInLeadOut.IsEnabled = false;
                    tabSheetPositionType.IsEnabled = false;
                }
            }
            else
            {
                cuttingPreferenceSession = preferenceSession;
            }
            Av.StackPanel appearance = BuildWorkspaceAppearance();
            BuildWorkspacePages();
            ConnectDisplaySettings();
            SetWorkspacePage(displaySettings, appearance);
            ConnectReportSettings();
            ConnectSnapSettings();
            ConnectCuttingSettings();
            ConnectTolerancesAndFiles();
            if (tabLeadInLeadOut.IsEnabled && tabLeadInLeadOut.IsVisible && LeadSettings.MaterialThicknessId >= 0)
            {
                ConnectLeadSettings(alternative: false);
                ConnectLeadSettings(alternative: true);
                LeadSettings.RestoreWorkspaceFormulas = RestoreWorkspaceLeadFormulas;
            }
            DgvShapeDetails.CellEditEnded += PartNotesEdited;
            DgvExShapeDetails.CellEditEnded += PartNotesEdited;
        }

        internal void UseTouchLayout()
        {
            Classes.Add("touch");
            sheetSizeSettings.Classes.Add("touch");
            sheetMarginSettings.Classes.Add("touch");
            if (!autosaveWorkspace)
            {
                tabControl.Classes.AddRange(["settings-workspace", "job-setup"]);
                // The dialog title already names a single page.
                tabControl.Classes.Set("single", OptionDialogTabs is { Count: 1 });
            }
            else
            {
                btnCloseSettings.IsVisible = true;
                settingsResetHint.IsVisible = false;
            }
            Resources["CloseSettings"] = SettingsText("Settings.Close");
        }

        private void UpdateWorkspaceResetHint()
        {
            settingsResetHint.Text = SettingsText("Settings.ResetHint");
            Resources["CloseSettings"] = SettingsText("Settings.Close");
        }

        private void PartNotesEdited(object? sender, Av.DataGridCellEditEndedEventArgs e)
        {
            if (e.EditAction == Av.DataGridEditAction.Commit)
            {
                RefreshPartColors();
            }
        }

        private void SetSettingsStatus(string? message, bool error = false)
        {
            settingsSaveStatus.Text = message;
            Av.ToolTip.SetTip(settingsSaveStatus, null);
            settingsSaveStatus.Classes.Set("save-error", error);
        }

        private bool TrySaveSetting(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception error) when (Configuration.IsSettingsStorageException(error))
            {
                SetSettingsStatus(SettingsText("Settings.SaveFailed"), error: true);
                Av.ToolTip.SetTip(settingsSaveStatus, error.Message);
            }
            return false;
        }

        private void ShowInvalidSetting()
        {
            SetSettingsStatus(SettingsText("Settings.InvalidValue"), error: true);
        }

        private void Connect<T>(Av.Control editor, Func<T> readEditor, Action<T> writeEditor, Action<Action> onEdited,
            Func<Configuration, T> read, Action<Configuration, T>? write, Func<T>? defaultValue = null, Func<T, bool>? commit = null,
            Configuration.PreferenceSession? scope = null, Action? onCommitted = null)
        {
            ConnectValidated(editor, () => (true, readEditor()), writeEditor, onEdited, read, write,
                defaultValue, commit, scope, onCommitted);
        }

        private void ConnectValidated<T>(Av.Control editor, Func<(bool Valid, T Value)> readEditor,
            Action<T> writeEditor, Action<Action> onEdited,
            Func<Configuration, T> read, Action<Configuration, T>? write, Func<T>? defaultValue = null, Func<T, bool>? commit = null,
            Configuration.PreferenceSession? scope = null, Action? onCommitted = null)
        {
            scope ??= preferenceSession ?? throw new UnreachableException("preferenceSession has no value.");
            defaultValue ??= () => scope.Default(read);
            bool customCommit = commit != null;
            commit ??= scope.Edit(read, write ?? throw new ArgumentNullException(nameof(write)));
            T saved = read(Configuration.GetConfiguration());
            EqualityComparer<T> comparer = EqualityComparer<T>.Default;
            Action<bool>? setResetEnabled = null;

            void Save(Func<(bool Valid, T Value)> readValue, bool resetting = false)
            {
                if (synchronizingSettings)
                {
                    return;
                }
                (bool valid, T value) = readValue();
                bool changed = false;
                if (!valid)
                {
                    ShowInvalidSetting();
                }
                else if (!comparer.Equals(saved, value) && TrySaveSetting(() => changed = commit(value)))
                {
                    saved = read(Configuration.GetConfiguration());
                    if (changed)
                    {
                        workspaceChanged = true;
                        onCommitted?.Invoke();
                        SetSettingsStatus(workspaceUnitChanged && ReferenceEquals(editor, CmbMeasurementUnit)
                            && tabLeadInLeadOut.IsVisible
                            ? SettingsText("Settings.ReopenForNewLeadUnits")
                            : SettingsText("Settings.Saved"));
                    }
                }
                if (resetting || !valid || !comparer.Equals(saved, value))
                {
                    synchronizingSettings = true;
                    try { writeEditor(saved); }
                    finally { synchronizingSettings = false; }
                }
                setResetEnabled?.Invoke(!comparer.Equals(saved, defaultValue()));
            }

            void Reset()
            {
                Save(() => (true, defaultValue()), resetting: true);
            }

            setResetEnabled = AddResetMenu(editor, Reset);
            setResetEnabled(!comparer.Equals(saved, defaultValue()));
            onEdited(() => Save(readEditor));
            refreshSettings.Add(editor, () =>
            {
                if (!customCommit && write != null)
                {
                    commit = scope.Edit(read, write);
                }
                saved = read(Configuration.GetConfiguration());
                writeEditor(saved);
                setResetEnabled(!comparer.Equals(saved, defaultValue()));
            });
        }

        private static Action<bool> AddResetMenu(Av.Control editor, Action onReset)
        {
            Av.MenuItem reset = new() { Header = SettingsText("Settings.ResetToDefault") };
            Avalonia.Automation.AutomationProperties.SetAutomationId(reset, editor.Name + "Reset");
            Av.ContextMenu menu = editor.ContextMenu ?? new Av.ContextMenu { Placement = Av.PlacementMode.Pointer };
            if (editor is Av.TextBox box && menu.Items.Count == 0)
            {
                AddTextCommand("Wpf.mainwindow.Undo", box.Undo, () => box.CanUndo);
                AddTextCommand("Print.CutToolTip", box.Cut, () => box.CanCut);
                AddTextCommand("Print.CopyToolTip", box.Copy, () => box.CanCopy);
                AddTextCommand("Print.PasteToolTip", box.Paste, () => box.CanPaste);
                AddTextCommand("Print.SelectAllToolTip", box.SelectAll, () => !string.IsNullOrEmpty(box.Text));
            }
            if (menu.Items.Count > 0)
            {
                _ = menu.Items.Add(new Av.Separator());
            }

            menu.Opened += (_, _) => reset.Header = SettingsText("Settings.ResetToDefault");
            reset.Click += (_, _) => onReset();
            _ = menu.Items.Add(reset);
            editor.ContextMenu = menu;
            return enabled => reset.IsEnabled = enabled;

            void AddTextCommand(string label, Action invoke, Func<bool> canInvoke)
            {
                Av.MenuItem item = new() { Header = SettingsText(label) };
                menu.Opened += (_, _) => item.IsEnabled = canInvoke();
                item.Click += (_, _) => invoke();
                _ = menu.Items.Add(item);
            }
        }

        private void Check(Av.CheckBox editor, Func<Configuration, bool> read, Action<Configuration, bool> write,
            Configuration.PreferenceSession? scope = null, Action? onCommitted = null)
        {
            Connect(editor, () => editor.IsChecked == true, value => editor.IsChecked = value,
                save => editor.IsCheckedChanged += (_, _) => save(), read, write, scope: scope, onCommitted: onCommitted);
        }

        private void Text<T>(Av.TextBox editor, Func<string, (bool Valid, T Value)> parse, Func<Configuration, T> read,
            Action<Configuration, T> write, Configuration.PreferenceSession? scope = null, Func<T>? defaultValue = null, Action? onCommitted = null, Action<Action>? onExternalEdit = null)
        {
            ConnectValidated(editor, () => parse(editor.Text ?? string.Empty), value => editor.Text = Convert.ToString(value, CultureInfo.CurrentCulture), save =>
            {
                onExternalEdit?.Invoke(save);
                editor.GotFocus += (_, _) => finishTextEdit = save;
                editor.LostFocus += (_, _) =>
                {
                    finishTextEdit = null;
                    save();
                };
                editor.AddHandler(KeyDownEvent, (_, args) =>
                {
                    if (args.Key == Avalonia.Input.Key.Enter && !editor.AcceptsReturn)
                    {
                        save();
                        args.Handled = true;
                    }
                }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
            }, read, write, defaultValue: defaultValue, scope: scope, onCommitted: onCommitted);
        }

        private static (bool Valid, double Value) ReadNumber(string? text, double minimum = 0, double maximum = double.MaxValue)
        {
            bool valid = TryReadNumber(text, out double value) && value >= minimum && value <= maximum;
            return (valid, value);
        }

        private static bool TryReadNumber(string? text, out double value)
        {
            return double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value) ||
            double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentUICulture.NumberFormat, out value) ||
            double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private void Number(Av.TextBox editor, Func<Configuration, double> read, Action<Configuration, double> write,
            double minimum = 0, double maximum = double.MaxValue, Configuration.PreferenceSession? scope = null)
        {
            TextInputOptions.SetContentType(editor, TextInputContentType.Number);
            Text(editor, text => ReadNumber(text, minimum, maximum), read, write, scope: scope);
        }

        private void Choice<T>(Av.ComboBox editor, Func<T> readEditor, Action<T> writeEditor, Func<Configuration, T> read,
            Action<Configuration, T>? write, Func<T>? defaultValue = null, Func<T, bool>? commit = null,
            Configuration.PreferenceSession? scope = null, Action? onCommitted = null)
        {
            Connect(editor, readEditor, writeEditor, save => editor.SelectionChanged += (sender, args) =>
            {
                if (editor.SelectedIndex >= 0)
                {
                    save();
                }
            }, read, write, defaultValue, commit, scope, onCommitted);
        }

        private void ApplyWorkspaceLanguage()
        {
            CurrentLanguage = Configuration.GetConfiguration().CurrentLanguage.ToString();
            synchronizingSettings = true;
            try
            {
                ApplyOptionLanguage(CurrentLanguage);
                FillLanguages();
                CmbLanguage.SelectedValue = CurrentLanguage;
            }
            finally { synchronizingSettings = false; }
            UpdateWorkspaceResetHint();
            foreach (Action translate in translateWorkspaceLabels)
            {
                translate();
            }

            UpdateFilenamePreview();
            WorkspaceLanguageChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ConnectDisplaySettings()
        {
            Choice(displaySettings.cmbRendering3d, () => displaySettings.RenderingMode, value => displaySettings.RenderingMode = value,
                _ => SceneRenderingPreference.Read(), null, () => SceneRenderingMode.Automatic, mode =>
                {
                    SceneRenderingPreference.Save(mode);
                    return true;
                });
            Check(ChkShowRuler, s => s.IsRulerVisible, (s, v) => s.IsRulerVisible = v);
            Check(ChkShowCrossHairLines, s => s.IsCrossHairLinesVisible, (s, v) => s.IsCrossHairLinesVisible = v);
            Check(ChkIsFillPartsDisplay, s => s.IsFillPartsWithColor, (s, v) => s.IsFillPartsWithColor = v);
            Check(ChkReverseZoom, s => s.IsReverseZoom, (s, v) => s.IsReverseZoom = v);
            Number(TxtPointRadius, s => s.PointRadius, (s, v) => s.PointRadius = v);
            TextInputOptions.SetContentType(TxtZoomFactor, TextInputContentType.Number);
            Text(TxtZoomFactor, ReadPositiveInteger, s => s.ZoomFactor, (s, v) => s.ZoomFactor = v);
            Choice(CmbRulerStyle, () => CmbRulerStyle.SelectedIndex == 0 ? CommonEnums.RulerStyle.Thin : CommonEnums.RulerStyle.Thick,
                value => CmbRulerStyle.SelectedIndex = value == CommonEnums.RulerStyle.Thin ? 0 : 1,
                s => s.RulerStyle, (s, v) => s.RulerStyle = v);
            Choice(CmbLanguage, () => Enum.TryParse(CmbLanguage.SelectedValue as string, out CommonEnums.ELanguare language)
                    ? language : Configuration.GetConfiguration().CurrentLanguage,
                value => CmbLanguage.SelectedValue = value.ToString(), s => s.CurrentLanguage, (s, v) => s.CurrentLanguage = v,
                onCommitted: ApplyWorkspaceLanguage);
            Choice(CmbMeasurementUnit, () => (CommonEnums.EMeasurementUnit)CmbMeasurementUnit.SelectedIndex,
                value => CmbMeasurementUnit.SelectedIndex = (int)value, s => s.MeasurementUnit, null,
                () => CommonEnums.EMeasurementUnit.MM, unit =>
                {
                    if (!(preferenceSession ?? throw new UnreachableException("preferenceSession has no value.")).CommitUnit(unit))
                    {
                        return false;
                    }
                    synchronizingSettings = true;
                    try
                    {
                        foreach (Action refresh in refreshSettings.Values)
                        {
                            refresh();
                        }
                    }
                    finally { synchronizingSettings = false; }
                    workspaceUnitChanged = true;
                    LeadSettings.IsEnabled = false;
                    return true;
                });
            Text(TxtExportDirectoryPath, ReadDirectory, s => s.ExportDirectoryPath, (s, v) => s.ExportDirectoryPath = v,
                onExternalEdit: save => saveExportDirectory = save);
            Text(TxtNestFileLocation, ReadDirectory, s => s.SheetStockHoldingDirectoryPath, (s, v) => s.SheetStockHoldingDirectoryPath = v,
                onExternalEdit: save => saveNestDirectory = save);
            ConnectCanvasColors();
        }

        private static (bool Valid, int Value) ReadPositiveInteger(string text)
        {
            return (int.TryParse(text, out int value) && value > 0, value);
        }

        private static (bool Valid, string Value) ReadDirectory(string value)
        {
            string path = value.Trim();
            return Directory.Exists(path) ? (true, Path.GetFullPath(path)) : (false, path);
        }

        private void ConnectReportSettings()
        {
            Text(TxtCustomerName, value => (true, value), s => s.PdfExportSettings.CustomerName, (s, v) => s.PdfExportSettings.CustomerName = v);
            Connect(CpPdfNumberColor, () => CpPdfNumberColor.Color, value => CpPdfNumberColor.Color = value,
                save => CpPdfNumberColor.ColorChanged += (sender, args) => save(),
                s => s.PdfExportSettings.NumbersFillColor, (s, v) => s.PdfExportSettings.NumbersFillColor = v);
            Connect(CpExcelNumberColor, () => CpExcelNumberColor.Color, value => CpExcelNumberColor.Color = value,
                save => CpExcelNumberColor.ColorChanged += (sender, args) => save(),
                s => s.ExcelExportSettings.NumbersFillColor, (s, v) => s.ExcelExportSettings.NumbersFillColor = v);
            ConnectReportChecks();
            setLogoResetEnabled = AddResetMenu(BtnLogo, () => SaveWorkspaceLogo(null));
            setLogoResetEnabled(!string.IsNullOrEmpty(Configuration.GetConfiguration().PdfExportSettings.GetCustomerLogoLocalValue()));
        }

        private Action<bool>? setLogoResetEnabled;
        private Func<string, bool>? commitLogo;

        private void SaveWorkspaceLogo(AvImaging.Bitmap? image)
        {
            commitLogo ??= (preferenceSession ?? throw new UnreachableException("preferenceSession has no value.")).Edit(s => s.PdfExportSettings.GetCustomerLogoLocalValue(), (s, v) => s.PdfExportSettings.CustomerLogo = v);
            _ = TrySaveSetting(() =>
            {
                string path = string.Empty;
                if (image != null)
                {
                    using MemoryStream buffer = new();
                    image.Save(buffer, AvImaging.PngBitmapEncoderOptions.Default);
                    byte[] bytes = buffer.ToArray();
                    string id = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));
                    path = Path.Combine(ApplicationPaths.ReportDataDirectory, "logo-" + id + ".png");
                    if (!File.Exists(path))
                    {
                        AtomicUserFile.Update(path, () => AtomicUserFile.Replace(path, output => output.Write(bytes, 0, bytes.Length)));
                    }
                }
                if (commitLogo(path))
                {
                    workspaceChanged = true;
                    SetSettingsStatus(SettingsText("Settings.Saved"));
                }
                ShowPdfLogoPreview(Configuration.GetConfiguration().PdfExportSettings);
                setLogoResetEnabled?.Invoke(path.Length > 0);
            });
        }

        private void ConnectSnapSettings()
        {
            ConnectSnapChecks();
            RadioPair(RbAutomatic, RbShiftToAcquire, s => s.SnapPointSettings.IsAcquisitionModeAutomatic,
                (s, v) => s.SnapPointSettings.IsAcquisitionModeAutomatic = v);
            RadioPair(RbTrackOrthogonalOnly, RbTrackAllPolarAngles, s => s.SnapPointSettings.TrackOrthogonallyOnly,
                (s, v) => s.SnapPointSettings.TrackOrthogonallyOnly = v);
            Number(TxtPolarDistance, s => s.SnapPointSettings.PolarDistance, (s, v) => s.SnapPointSettings.PolarDistance = v);
            Connect(LbIncrementTrackAngles, () => EncodeAngles(LbIncrementTrackAngles.Items.Cast<double>()), encoded =>
            {
                LbIncrementTrackAngles.Items.Clear();
                foreach (double value in DecodeAngles(encoded))
                {
                    _ = LbIncrementTrackAngles.Items.Add(value);
                }
            }, save => saveAngleList = save, s => EncodeAngles(s.SnapPointSettings.IncrementAngles),
                (s, v) => s.SnapPointSettings.IncrementAngles = DecodeAngles(v));
        }

        private static string EncodeAngles(IEnumerable<double> angles)
        {
            return string.Join(";", (angles ?? [])
            .Select(value => value.ToString("R", CultureInfo.InvariantCulture)));
        }

        private static List<double> DecodeAngles(string angles)
        {
            return [.. angles.Split([';'], StringSplitOptions.RemoveEmptyEntries).Select(value => double.Parse(value, CultureInfo.InvariantCulture))];
        }

        private void RadioPair(Av.RadioButton first, Av.RadioButton second, Func<Configuration, bool> read, Action<Configuration, bool> write)
        {
            Connect(first, () => first.IsChecked == true, value =>
            {
                first.IsChecked = value;
                second.IsChecked = !value;
            }, save =>
            {
                first.IsCheckedChanged += (_, _) => { if (first.IsChecked == true) { save(); } };
                second.IsCheckedChanged += (_, _) => { if (second.IsChecked == true) { save(); } };
            }, read, write);
            second.ContextMenu = first.ContextMenu;
        }

        private void ConnectCuttingSettings()
        {
            Check(ChkAllowLeadInOutPointOutsideCanvas, s => s.AllowLeadOutsideSheet, (s, v) => s.AllowLeadOutsideSheet = v);
            Connect(UdLeadThickness, () => (double?)UdLeadThickness.Value ?? 0, value => UdLeadThickness.Value = (decimal)value,
                save => UdLeadThickness.ValueChanged += (sender, args) => save(), s => s.LeadInOutThickness,
                (s, v) => s.LeadInOutThickness = v);
            Check(ChkShowTopBevelObjects, s => s.ShowBevelTopObjects, (s, v) => s.ShowBevelTopObjects = v);
            Check(ChkShowSideBevelObjects, s => s.ShowBevelSideObjects, (s, v) => s.ShowBevelSideObjects = v);
            Check(ChkShowBottomBevelObjects, s => s.ShowBevelBottomObjects, (s, v) => s.ShowBevelBottomObjects = v);
            Check(ChkFillPartsWithColor, s => s.IsFillPartsWithColor, (s, v) => s.IsFillPartsWithColor = v);
            Connect(ChkNewTorchType, () => ChkNewTorchType.IsChecked == true, value =>
            {
                ChkNewTorchType.IsChecked = value;
                ChkOldTorchType.IsChecked = !value;
            }, save =>
            {
                ChkNewTorchType.IsCheckedChanged += (_, _) => { if (ChkNewTorchType.IsChecked == true) { save(); } };
                ChkOldTorchType.IsCheckedChanged += (_, _) => { if (ChkOldTorchType.IsChecked == true) { save(); } };
            }, s => s.IsNewTorch, (s, v) => s.IsNewTorch = v);
            ChkOldTorchType.ContextMenu = ChkNewTorchType.ContextMenu;

            if (cuttingPreferenceSession == null)
            {
                ChkManualLeadInput.IsEnabled = ChkZeroLeadInOut.IsEnabled = ChkUseOffsetFromDatabase.IsEnabled =
                    TxtCuttingOffset.IsEnabled = CmbSimulationKurf.IsEnabled = false;
                return;
            }
            Check(ChkManualLeadInput, s => s.UseManualLeadInLeadOutSettings, (s, v) => s.UseManualLeadInLeadOutSettings = v, cuttingPreferenceSession);
            Check(ChkZeroLeadInOut, s => s.PipeZeroLeadInOut, (s, v) => s.PipeZeroLeadInOut = v, cuttingPreferenceSession);
            Check(ChkUseOffsetFromDatabase, s => !s.UseOffsetFromDatabase, (s, v) =>
            {
                s.UseOffsetFromDatabase = !v;
                s.CuttingOffset = CatalogKerf(s);
            }, cuttingPreferenceSession, () => refreshSettings[TxtCuttingOffset]());
            Text(TxtCuttingOffset, value => ReadNumber(value), s => s.CuttingOffset, (s, v) => s.CuttingOffset = v,
                scope: cuttingPreferenceSession, defaultValue: () => CatalogKerf(Configuration.GetConfiguration()));
            Connect(CmbSimulationKurf, () => CmbSimulationKurf.SelectedItem is Av.ComboBoxItem item &&
                    TryReadSimulationKerf(item, out double value) ? value : -1,
                SetSimulationKerfInEditor, save => CmbSimulationKurf.SelectionChanged += (_, _) =>
                {
                    if (CmbSimulationKurf.SelectedIndex >= 0)
                    {
                        save();
                    }
                }, s => s.SimulationKerfIsReal ? -1 : s.SimulationKerf, (s, v) =>
                {
                    s.SimulationKerfIsReal = v < 0;
                    s.SimulationKerf = v;
                }, scope: cuttingPreferenceSession);
        }

        private static double CatalogKerf(Configuration settings)
        {
            return MaterialThickness.GetOffSetValueforSelectedThicknessId(settings.MaterialThicknessId);
        }

        private void ConnectLeadSettings(bool alternative)
        {
            int thicknessId = LeadSettings.MaterialThicknessId;
            DataRow? row = LeadSettings.GetLeadRow(alternative);
            if (row == null)
            {
                return;
            }
            IReadOnlyDictionary<string, double> defaults = MaterialDataProvider.ReadPackagedLeadSettings(row, thicknessId) ?? LeadFormulaDefaults();
            Dictionary<string, Av.TextBox> boxes = LeadSettings.GetLeadEditors(row, alternative);
            foreach (KeyValuePair<string, Av.TextBox> field in boxes)
            {
                Av.TextBox box = field.Value;
                double defaultValue = defaults[field.Key];
                double saved = TryReadNumber(box.Text, out double initial) ? initial : defaultValue;
                Action<bool>? setResetEnabled = null;
                bool saving = false;

                async void Save(bool restoreDefault)
                {
                    if (synchronizingSettings || saving)
                    {
                        return;
                    }

                    saving = true;
                    try
                    {
                        (bool valid, double value) = restoreDefault ? (true, defaultValue) : ReadLeadNumber(field.Key, box.Text);
                        if (!valid)
                        {
                            ShowInvalidSetting();
                        }
                        else if (!saved.Equals(value))
                        {
                            box.Text = value.ToString(CultureInfo.CurrentCulture);
                            if (await ValidateLeadSpacing().ConfigureAwait(true) && TrySaveSetting(() =>
                                MaterialDataProvider.SaveLeadSetting(row, thicknessId, field.Key, value, defaults)))
                            {
                                saved = value;
                                PublishWorkspaceLeadValues();
                                workspaceChanged = true;
                                SetSettingsStatus(SettingsText("Settings.Saved"));
                            }
                        }
                        box.Text = saved.ToString(CultureInfo.CurrentCulture);
                        setResetEnabled?.Invoke(!saved.Equals(defaultValue));
                    }
                    finally
                    {
                        saving = false;
                    }
                }

                setResetEnabled = AddResetMenu(box, () => Save(true));
                setResetEnabled(!saved.Equals(defaultValue));
                box.LostFocus += (sender, args) => { finishTextEdit = null; Save(false); };
                box.GotFocus += (sender, args) => finishTextEdit = () => Save(false);
                box.AddHandler(KeyDownEvent, (_, args) =>
                {
                    if (args.Key == Avalonia.Input.Key.Enter)
                    {
                        Save(false);
                        args.Handled = true;
                    }
                }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
                refreshLeadEditors.Add(() =>
                {
                    saved = Convert.ToDouble(row[field.Key], CultureInfo.InvariantCulture);
                    box.Text = saved.ToString(CultureInfo.CurrentCulture);
                    setResetEnabled(!saved.Equals(defaultValue));
                });
            }
        }

        private async void RestoreWorkspaceLeadFormulas()
        {
            if (workspaceUnitChanged ||
                LeadSettings.GetLeadRow(false) is not MaterialDataSet.MaterialLeadSettingsRow standard ||
                LeadSettings.GetLeadRow(true) is not MaterialDataSet.MaterialAlternativeLeadSettingsRow alternative)
            {
                return;
            }
            Dictionary<string, Av.TextBox> standardEditors = LeadSettings.GetLeadEditors(standard, false);
            Dictionary<string, Av.TextBox> alternativeEditors = LeadSettings.GetLeadEditors(alternative, true);
            Dictionary<Av.TextBox, string?> previous = standardEditors.Values.Concat(alternativeEditors.Values).ToDictionary(editor => editor, editor => editor.Text);
            bool saved = false;
            synchronizingSettings = true;
            try
            {
                LeadSettings.LoadCalculatedLeadValues();
                if (!TryReadLeadValues(standardEditors, out Dictionary<string, double> standardValues) ||
                    !TryReadLeadValues(alternativeEditors, out Dictionary<string, double> alternativeValues))
                {
                    ShowInvalidSetting();
                    return;
                }
                saved = await ValidateLeadSpacing().ConfigureAwait(true) && TrySaveSetting(() => MaterialDataProvider.SaveCalculatedLeadValues(
                    standard, alternative, LeadSettings.MaterialThicknessId, standardValues, alternativeValues));
                if (saved)
                {
                    foreach (Action refresh in refreshLeadEditors)
                    {
                        refresh();
                    }

                    PublishWorkspaceLeadValues();
                    workspaceChanged = true;
                    SetSettingsStatus(SettingsText("Settings.CalculatedLeadValuesSaved"));
                }
            }
            finally
            {
                if (!saved)
                {
                    foreach (KeyValuePair<Av.TextBox, string?> value in previous)
                    {
                        value.Key.Text = value.Value;
                    }
                }
                synchronizingSettings = false;
            }
        }

        private static (bool Valid, double Value) ReadLeadNumber(string key, string? text)
        {
            return ReadNumber(text, key.EndsWith("Angle", StringComparison.Ordinal) ? -360 : 0);
        }

        private static bool TryReadLeadValues(Dictionary<string, Av.TextBox> editors, out Dictionary<string, double> values)
        {
            values = new Dictionary<string, double>(editors.Count);
            foreach (KeyValuePair<string, Av.TextBox> editor in editors)
            {
                (bool valid, double value) = ReadLeadNumber(editor.Key, editor.Value.Text);
                if (!valid)
                {
                    return false;
                }
                values.Add(editor.Key, value);
            }
            return true;
        }

        private void PublishWorkspaceLeadValues()
        {
            Configuration active = Configuration.GetConfiguration();
            active.DefaultLeadSettings.InitializeSettingsFromDB(LeadSettings.MaterialThicknessId, false, active.IsLaserMachine);
            active.AlternativeLeadSettings.InitializeSettingsFromDB(LeadSettings.MaterialThicknessId, true, active.IsLaserMachine);
        }

        private Dictionary<string, double> LeadFormulaDefaults()
        {
            LeadValues formula = LeadSettings.ReadLeadFormulaValues() ?? new LeadValues();
            int digits = Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM ? 1 : 3;
            return new Dictionary<string, double>
            {
                ["OuterLeadInLineAngle"] = Math.Round(formula.OuterLeadInAngle, digits),
                ["OuterLeadInLineLength"] = Math.Round(formula.OuterLeadInLength, digits),
                ["OuterLeadInArcRadius"] = Math.Round(formula.OuterLeadInArcRadius, digits),
                ["OuterLeadInArcLength"] = Math.Round(formula.OuterLeadInArcLength, digits),
                ["OuterLeadOutLineAngle"] = Math.Round(formula.OuterLeadOutAngle, digits),
                ["OuterLeadOutLineLength"] = Math.Round(formula.OuterLeadOutLength, digits),
                ["OuterLeadOutArcRadius"] = Math.Round(formula.OuterLeadOutArcRadius, digits),
                ["OuterLeadOutArcLength"] = Math.Round(formula.OuterLeadOutArcLength, digits),
                ["InnerLeadInLineAngle"] = Math.Round(formula.InnerLeadInAngle, digits),
                ["InnerLeadInLineLength"] = Math.Round(formula.InnerLeadInLength, digits),
                ["InnerLeadInArcRadius"] = Math.Round(formula.InnerLeadInArcRadius, digits),
                ["InnerLeadInArcLength"] = Math.Round(formula.InnerLeadInArcLength, digits),
                ["InnerLeadOutLineAngle"] = Math.Round(formula.InnerLeadOutAngle, digits),
                ["InnerLeadOutLineLength"] = Math.Round(formula.InnerLeadOutLength, digits),
                ["InnerLeadOutArcRadius"] = Math.Round(formula.InnerLeadOutArcRadius, digits),
                ["InnerLeadOutArcLength"] = Math.Round(formula.InnerLeadOutArcLength, digits)
            };
        }

        private void SetSimulationKerfInEditor(double value)
        {
            foreach (Av.ComboBoxItem item in CmbSimulationKurf.Items.Cast<Av.ComboBoxItem>())
            {
                bool numeric = TryReadSimulationKerf(item, out double width);
                if (numeric ? width.Equals(value) : value < 0)
                {
                    CmbSimulationKurf.SelectedItem = item;
                    return;
                }
            }
        }

        private static bool TryReadSimulationKerf(Av.ComboBoxItem item, out double width)
        {
            return double.TryParse(item.Content?.ToString(), CultureInfo.CurrentCulture, out width);
        }

        private void ConnectTolerancesAndFiles()
        {
            Number(TxtEssiTolerance, s => s.EssiCodeXYTolerance, (s, v) => s.EssiCodeXYTolerance = v.RoundToSmallPrecision(), double.Epsilon);
            Number(TxtConvertToArcsTolerance, s => s.ConvertToArcsTolerance, (s, v) => s.ConvertToArcsTolerance = v, double.Epsilon);
            Number(TxtDetectErrorTolerance, s => s.ToleranceValue, (s, v) => s.ToleranceValue = v, double.Epsilon);
            Number(TxtReduceNodesTolerance, s => s.ReduceNodesTolerance, (s, v) => s.ReduceNodesTolerance = v, double.Epsilon);
            Number(TxtCAxis, s => s.PipeCAxis, (s, v) => s.PipeCAxis = v, -90, 450);
            Number(TxtDAxisMinvalue, s => s.PipeMinDAxis, (s, v) => s.PipeMinDAxis = v, double.MinValue);
            Number(TxtDAxisMaxvalue, s => s.PipeMaxDAxis, (s, v) => s.PipeMaxDAxis = v, double.MinValue);
            if (cuttingPreferenceSession != null)
            {
                Number(TxtDAIBValue, s => s.DAngleIncreaseByValue, (s, v) => s.DAngleIncreaseByValue = v,
                    double.Epsilon, scope: cuttingPreferenceSession);
                Check(ChkMergeLinesHavingSameDangle, s => s.MergeLinesHavingSameDAngle,
                    (s, v) => s.MergeLinesHavingSameDAngle = v, cuttingPreferenceSession);
            }
            else
            {
                TxtDAIBValue.IsEnabled = ChkMergeLinesHavingSameDangle.IsEnabled = false;
            }
            Number(TxtSegmentLength, s => s.PipeSegmentLength, (s, v) => s.PipeSegmentLength = v, double.Epsilon);
            Check(ChkAddNumberCounterForFileName, s => s.PdfExportSettings.IsAddNumberCounterForFileName,
                (s, v) => s.PdfExportSettings.IsAddNumberCounterForFileName = v, onCommitted: UpdateFilenamePreview);
            Check(ChkExcludeFirstfileFromCounting, s => s.PdfExportSettings.IsExcludeFirstFileFromCounting,
                (s, v) => s.PdfExportSettings.IsExcludeFirstFileFromCounting = v, onCommitted: UpdateFilenamePreview);
            Text(TxtFileCounter, ReadPositiveInteger, s => s.PdfExportSettings.FileCounterV7,
                (s, v) => s.PdfExportSettings.FileCounterV7 = v, onCommitted: UpdateFilenamePreview);
            Text(TxtSymbolBetweenFileNameAndNumber, text => (text.IndexOfAny(Path.GetInvalidFileNameChars()) < 0, text.Trim()),
                s => s.PdfExportSettings.SymbolBetweenFileNameAndNumber ?? string.Empty,
                (s, v) => s.PdfExportSettings.SymbolBetweenFileNameAndNumber = v, onCommitted: UpdateFilenamePreview);
        }

        private void ConnectCanvasColors()
        {
            CanvasColor(CpDwColor, "Drawing", s => s.DrawingColor, (s, v) => s.DrawingColor = v);
            CanvasColor(CpBGColor, "Background", s => s.BackgroundColor, (s, v) => s.BackgroundColor = v);
            CanvasColor(CpSelColor, "Selection", s => s.SelectedObjectColor, (s, v) => s.SelectedObjectColor = v);
            CanvasColor(CpMarColor, "Marking", s => s.MarkingColor, (s, v) => s.MarkingColor = v);
            CanvasColor(CpOpenShapeColor, "OpenShape", s => s.OpenShapeColor, (s, v) => s.OpenShapeColor = v);
            CanvasColor(CpToolPathColor, "ToolPath", s => s.ToolPathColor, (s, v) => s.ToolPathColor = v);
            CanvasColor(CpRemnantColor, "Remnant", s => s.RemnantColor, (s, v) => s.RemnantColor = v);
            CanvasColor(CpInvalidRemnantColor, "InvalidRemnant", s => s.InvalidRemnantColor, (s, v) => s.InvalidRemnantColor = v);
            CanvasColor(CpSnapPointColor, "SnapPoint", s => s.SnapPointColor, (s, v) => s.SnapPointColor = v);
            CanvasColor(CpAcquiredSnapPointColor, "AcquiredSnapPoint", s => s.AcquiredSnapPointColor, (s, v) => s.AcquiredSnapPointColor = v);
            CanvasColor(CpTrackLineColor, "TrackingLine", s => s.TrackLineColor, (s, v) => s.TrackLineColor = v);
            CanvasColor(CpLeadInColor, "LeadIn", s => s.LeadInColor, (s, v) => s.LeadInColor = v);
            CanvasColor(CpLeadOutColor, "LeadOut", s => s.LeadOutColor, (s, v) => s.LeadOutColor = v);
            CanvasColor(CpDimensionColor, "Dimension", s => s.DimensionColor, (s, v) => s.DimensionColor = v);
            CanvasColor(CpGuideLineColor, "GuideLine", s => s.GuideLineColor, (s, v) => s.GuideLineColor = v);
            CanvasColor(CpPiercingHoleColor, "Piercing", s => s.PiercingHoleColor, (s, v) => s.PiercingHoleColor = v);
            CanvasColor(CpBevelPiercingHoleColor, "BevelPiercing", s => s.BevelPiercingHoleColor, (s, v) => s.BevelPiercingHoleColor = v);
            CanvasColor(CpZeroPiercingHoleColor, "ZeroPiercing", s => s.ZeroPiercingHoleColor, (s, v) => s.ZeroPiercingHoleColor = v);
            CanvasColor(CpCrossHairLinesColor, "CrossHairLines", s => s.CrossHairLinesColor, (s, v) => s.CrossHairLinesColor = v);
            CanvasColor(CpTopBevelColor, "TopBevel", s => s.TopBevelColor, (s, v) => s.TopBevelColor = v);
            CanvasColor(CpBottomBevelColor, "BottomBevel", s => s.BottomBevelColor, (s, v) => s.BottomBevelColor = v);
            CanvasColor(CpCutEdgeColor, "CutEdge", s => s.CutEdgeColor, (s, v) => s.CutEdgeColor = v);
            CanvasColor(CpNotCutEdgeColor, "NotCutEdge", s => s.NotCutEdgeColor, (s, v) => s.NotCutEdgeColor = v);
        }

        private void ConnectReportChecks()
        {
            Check(ChbIsFillColorAllowed, s => s.PdfExportSettings.IsFillColorAllowed, (s, v) => s.PdfExportSettings.IsFillColorAllowed = v);
            Check(ChbIsDrawToolPathAllowed, s => s.PdfExportSettings.IsDrawToolPathAllowed, (s, v) => s.PdfExportSettings.IsDrawToolPathAllowed = v);
            Check(ChbIsAddNumbersAllowed, s => s.PdfExportSettings.IsAddNumbersAllowed, (s, v) => s.PdfExportSettings.IsAddNumbersAllowed = v);
            Check(ChbShowCost, s => s.PdfExportSettings.ShowCuttingCost, (s, v) => s.PdfExportSettings.ShowCuttingCost = v);
            Check(ChbTotalCutList, s => s.PdfExportSettings.ShowTotalCutList, (s, v) => s.PdfExportSettings.ShowTotalCutList = v);
            Check(ChbShowExtraCutting, s => s.PdfExportSettings.ShowExtraCutting, (s, v) => s.PdfExportSettings.ShowExtraCutting = v);
            Check(ChbShowOnlyLeadGeneratedObjects, s => s.PdfExportSettings.ShowOnlyLeadGeneratedParts ?? true, (s, v) => s.PdfExportSettings.ShowOnlyLeadGeneratedParts = v);
            Check(ChbSavePdfSeparately, s => s.PdfExportSettings.SavePdfSeparately, (s, v) => s.PdfExportSettings.SavePdfSeparately = v);
            Check(ChbShowPartBarcode, s => s.PdfExportSettings.ShowPartBarcodeCode, (s, v) => s.PdfExportSettings.ShowPartBarcodeCode = v);
            Check(ChbPartCuttingTime, s => s.PdfExportSettings.ShowPartCuttingTime ?? true, (s, v) => s.PdfExportSettings.ShowPartCuttingTime = v);
            Check(ChbLeadInOutTime, s => s.PdfExportSettings.ShowLeadInOutCuttingTime ?? true, (s, v) => s.PdfExportSettings.ShowLeadInOutCuttingTime = v);
            Check(ChbRapidTraverseTime, s => s.PdfExportSettings.ShowRapidTraverseTime ?? true, (s, v) => s.PdfExportSettings.ShowRapidTraverseTime = v);
            Check(ChbPdfShowTotalJobList, s => s.PdfExportSettings.ShowTotalJobList, (s, v) => s.PdfExportSettings.ShowTotalJobList = v);
            Check(ChbExIsFillColorAllowed, s => s.ExcelExportSettings.IsFillColorAllowed, (s, v) => s.ExcelExportSettings.IsFillColorAllowed = v);
            Check(ChbExIsDrawToolPathAllowed, s => s.ExcelExportSettings.IsDrawToolPathAllowed, (s, v) => s.ExcelExportSettings.IsDrawToolPathAllowed = v);
            Check(ChbExIsAddNumbersAllowed, s => s.ExcelExportSettings.IsAddNumbersAllowed, (s, v) => s.ExcelExportSettings.IsAddNumbersAllowed = v);
            Check(ChbExShowCost, s => s.ExcelExportSettings.ShowCuttingCost, (s, v) => s.ExcelExportSettings.ShowCuttingCost = v);
            Check(ChbExTotalCutList, s => s.ExcelExportSettings.ShowTotalCutList, (s, v) => s.ExcelExportSettings.ShowTotalCutList = v);
            Check(ChbExShowExtraCutting, s => s.ExcelExportSettings.ShowExtraCutting, (s, v) => s.ExcelExportSettings.ShowExtraCutting = v);
            Check(ChbExShowOnlyLeadGeneratedObjects, s => s.ExcelExportSettings.ShowOnlyLeadGeneratedParts ?? true, (s, v) => s.ExcelExportSettings.ShowOnlyLeadGeneratedParts = v);
            Check(ChbExShowPartBarcode, s => s.ExcelExportSettings.ShowPartBarcodeCode, (s, v) => s.ExcelExportSettings.ShowPartBarcodeCode = v);
            Check(ChbExPartCuttingTime, s => s.ExcelExportSettings.ShowPartCuttingTime ?? true, (s, v) => s.ExcelExportSettings.ShowPartCuttingTime = v);
            Check(ChbExLeadInOutTime, s => s.ExcelExportSettings.ShowLeadInOutCuttingTime ?? true, (s, v) => s.ExcelExportSettings.ShowLeadInOutCuttingTime = v);
            Check(ChbExRapidTraverseTime, s => s.ExcelExportSettings.ShowRapidTraverseTime ?? true, (s, v) => s.ExcelExportSettings.ShowRapidTraverseTime = v);
            Check(ChbExShowTotalJobList, s => s.ExcelExportSettings.ShowTotalJobList, (s, v) => s.ExcelExportSettings.ShowTotalJobList = v);
            Check(ChbSaveExcelSeparately, s => s.ExcelExportSettings.SavePdfSeparately, (s, v) => s.ExcelExportSettings.SavePdfSeparately = v);
        }

        private void ConnectSnapChecks()
        {
            Check(CbVertexSnapPoint, s => s.SnapPointSettings.VertexSnapPointEnable, (s, v) => s.SnapPointSettings.VertexSnapPointEnable = v);
            Check(CbMidSnapPoint, s => s.SnapPointSettings.MidPointSnapPointEnable, (s, v) => s.SnapPointSettings.MidPointSnapPointEnable = v);
            Check(CbIntersectSnapPoint, s => s.SnapPointSettings.IntersectSnapPointEnable, (s, v) => s.SnapPointSettings.IntersectSnapPointEnable = v);
            Check(CbCenterSnapPoint, s => s.SnapPointSettings.CenterSnapPointEnable, (s, v) => s.SnapPointSettings.CenterSnapPointEnable = v);
            Check(CbQuadrantSnapPoint, s => s.SnapPointSettings.QuadrantSnapPointEnable, (s, v) => s.SnapPointSettings.QuadrantSnapPointEnable = v);
            Check(CbDivisionSnapPoint, s => s.SnapPointSettings.DivisionSnapPointEnable, (s, v) => s.SnapPointSettings.DivisionSnapPointEnable = v);
            Check(CbPerpendicularSnapPoint, s => s.SnapPointSettings.PerpendicularSnapPointEnable, (s, v) => s.SnapPointSettings.PerpendicularSnapPointEnable = v);
            Check(CbTangentSnapPoint, s => s.SnapPointSettings.TangentSnapPointEnable, (s, v) => s.SnapPointSettings.TangentSnapPointEnable = v);
            Check(CbNearestSnapPoint, s => s.SnapPointSettings.NearestSnapPointEnable, (s, v) => s.SnapPointSettings.NearestSnapPointEnable = v);
            Check(CbNodeSnapPoint, s => s.SnapPointSettings.NodeSnapPointEnable, (s, v) => s.SnapPointSettings.NodeSnapPointEnable = v);
            Check(CbTemporaryTrackSnapPoint, s => s.SnapPointSettings.TemporaryTrackSnapPointEnable, (s, v) => s.SnapPointSettings.TemporaryTrackSnapPointEnable = v);
            Check(CbExtensionSnapPoint, s => s.SnapPointSettings.ExtensionSnapPointEnable, (s, v) => s.SnapPointSettings.ExtensionSnapPointEnable = v);
        }
    }
}
