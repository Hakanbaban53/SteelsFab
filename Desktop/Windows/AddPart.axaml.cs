using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using netDxf.Units;
using SteelsFab.Localization;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.Data;
using System.Collections;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.Desktop.Windows
{
    internal partial class AddPart : UserControl
    {
        private int int_0;

        private ObservableCollection<AddPartDataGrid> observableCollection_0 = [];
        private AddPartDataGrid? contextPart;

        private bool viewDisposed;
        private bool finishRequested;
        private TaskCompletionSource? operation;
        private CancellationTokenSource? dxfImportCancellation;

        internal event Action? Finished;
        internal string Title => (string)Resources["AddCAMShapes"]!;
        internal bool CanDismiss => operation == null;
        internal Func<Task<List<string>>>? PickPartFiles { get; set; }
        internal Func<StandardPartGallery, Task>? PresentGallery { get; set; }
        internal Func<CamShapeError, Task>? PresentShapeError { get; set; }
        internal Func<DialogMessage, string, Task> PresentDxfUnits { get; set; } = null!;
        internal List<IDrawObject>? CorrectionGeometry { get; private set; }
        internal Func<string, string, MessageBoxButtons, MessageBoxIcon, Task<MessageBoxResult>>? PresentMessage { get; set; }
        private Window OwnerWindow => (TopLevel.GetTopLevel(this) as Window)!;

        private bool keepResults;

        private readonly string string_2 = null!;
        public bool IsEditShape;

        public List<CAMShapeTool> LstCAMShapes = [];

        public string PathOfFileToEdit = string.Empty;

        public CommonEnums.NestingAlgorithm NestingType = CommonEnums.NestingAlgorithm.BestFitAutoNesting;

        private List<IPartInfo> list_1 = [];

        public string DxfToEditInCad = string.Empty;
        [CompilerGenerated]
        private Configuration configuration_0 = null!;

        internal Configuration? JobSettings { get; init; }
        internal StockSheetInfo? JobStock { get; init; }

        public List<NestingShapeGroup> NestingShapeGroupList { get; private set; } = [];

        private CommonCanvas? TargetCanvas { get; set; }

        private Configuration CurrentConfiguration
        {
            [CompilerGenerated]
            get => JobSettings ?? configuration_0; [CompilerGenerated]
            set => configuration_0 = value;
        }

        [field: CompilerGenerated]
        private bool FormClosed
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public bool IsAddPart { get; set; }

        public List<AddPartDataGrid> SelectedShapes => [.. observableCollection_0.OrderByDescending(addPartDataGrid_0 => addPartDataGrid_0.Width * addPartDataGrid_0.Height)];

        public AddPart()
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "addpart");
            dgvShapeDetails.ItemsSource = observableCollection_0;
            string[] headers = ["ShapeName", "Quantity", "Length", "Width", "Note", "Note1"];
            for (int i = 0; i < headers.Length; i++)
            {
                dgvShapeDetails.Columns[i + 1].Header = Resources[headers[i]];
            }

            AddHandler(KeyDownEvent, OnPartWindowKeyDown, RoutingStrategies.Tunnel);
            dgvShapeDetails.AddHandler(KeyDownEvent, ShapeDetailsGrid_PreviewKeyDown, RoutingStrategies.Tunnel);
            dgvShapeDetails.AddHandler(PointerPressedEvent, ShapeDetailsGrid_PreviewMouseRightButtonDown, RoutingStrategies.Tunnel);
            dgvShapeDetails.AddHandler(TappedEvent, EditTouchQuantity, handledEventsToo: true);
            wPFExplorerTree1.CancelRequested += Cancel;
            wPFExplorerTree1.SelectedItemChanged += RefreshFileList;
            wPFExplorerTree1.FileExplorer.OnFileDoubleClick += AddSelectedFile;
            wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected += AddSelectedFiles;
            CurrentConfiguration = Configuration.GetConfiguration();
            txtPartTolerance.Text = CurrentConfiguration.ToleranceValue.ToString(CultureInfo.CurrentCulture);
            string_2 = LocalizedText.Get("Common.PleaseWait")!;
        }

        public AddPart(CommonCanvas wpfcommonCanvas_1, List<IPartInfo> list_2)
            : this()
        {
            list_1 = list_2;
            TargetCanvas = wpfcommonCanvas_1;
        }

        [Obsolete]
        public AddPart(List<IPartInfo> list_2, List<AddPartDataGrid> list_3, string string_3, bool bool_9)
            : this()
        {
            list_1 = list_2;
            list_1 ??= [];
            if (list_3 != null && list_3.Count > 0)
            {
                list_3.ForEach(observableCollection_0.Add);
            }
        }

        internal void ContinueAfterCorrection()
        {
            IsEditShape = false;
            CorrectionGeometry = null;
            correctedFiles = [];
        }

        internal bool PrepareCorrection(string name, List<IDrawObject> geometry)
        {
            bool closed = FormClosed;
            FormClosed = false;
            try
            {
                return PrepareTransferredGeometry(name, geometry,
                    sourcePath: CorrectionGeometry != null ? PathOfFileToEdit : null);
            }
            finally
            {
                FormClosed = closed;
            }
        }

        internal async Task ShowInWindow(Window owner)
        {
            StartPresentation();
            AddPartWindow window = new(this);
            Finished += window.Close;
            try
            {
                DialogHelper.FitToWorkingArea(owner, window);
                await window.ShowDialog(owner).ConfigureAwait(true);
            }
            finally
            {
                Finished -= window.Close;
                window.Content = null;
                await EndPresentation().ConfigureAwait(true);
            }
        }

        internal void StartPresentation()
        {
            FormClosed = false;
            finishRequested = false;
            NestingType = CommonEnums.NestingAlgorithm.Cancel;
            if (JobSettings != null)
            {
                txtPartTolerance.Text = JobSettings.ToleranceValue.ToString(CultureInfo.CurrentCulture);
            }
        }

        internal async Task EndPresentation()
        {
            FormClosed = true;
            CancelDxfImport();
            if (operation != null)
            {
                await operation.Task.ConfigureAwait(true);
            }

            if (IsEditShape)
            {
                return;
            }

            if (keepResults)
            {
                ReleaseView();
            }
            else
            {
                DeleteUncommittedTransferFiles();
                DisposeOnUIThread();
            }
        }

        internal void UseTouchLayout()
        {
            Classes.Set("touch", true);
            wPFExplorerTree1.IsVisible = false;
            btnAddShapes.IsVisible = false;
            partWorkspace.RowDefinitions[0].Height = new GridLength(0);
        }

        private void Finish()
        {
            if (finishRequested || FormClosed)
            {
                return;
            }

            finishRequested = true;
            if (CanDismiss)
            {
                Finished?.Invoke();
            }
        }

        private void Cancel()
        {
            if (dxfImportCancellation is { } cancellation)
            {
                cancellation.Cancel();
                btnCancelImport.IsEnabled = false;
                return;
            }
            if (!CanDismiss)
            {
                return;
            }

            NestingType = CommonEnums.NestingAlgorithm.Cancel;
            Finish();
        }

        private async Task RunOperation(Func<Task> action)
        {
            if (!CanDismiss || FormClosed)
            {
                return;
            }

            TaskCompletionSource completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
            IInputElement? focus = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();
            operation = completion;
            ShowBusy();
            try
            {
                await action().ConfigureAwait(true);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                if (!FormClosed)
                {
                    _ = await ShowMessage(error is InvalidDataException ? error.Message : CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"),
                        Title, MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
                }
            }
            finally
            {
                operation = null;
                if (!FormClosed)
                {
                    SetBusy(false);
                    if (finishRequested)
                    {
                        Finished?.Invoke();
                    }
                    else
                    {
                        _ = (focus?.Focus());
                    }
                }
                completion.SetResult();
            }
        }

        private async Task<MessageBoxResult> ShowMessage(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            if (FormClosed)
            {
                return MessageBoxResult.Cancel;
            }

            if (PresentMessage != null)
            {
                return await PresentMessage(message, title, buttons, icon).ConfigureAwait(true);
            }

            if (OwnerWindow is not { } owner)
            {
                return MessageBoxResult.Cancel;
            }

            FrmMessageBoxExtended dialog = new(message, title, buttons, icon);
            DialogHelper.FitToWorkingArea(owner, dialog);
            await dialog.ShowDialog(owner).ConfigureAwait(true);
            return dialog.Outcome;
        }

        private Task<bool> PrepareNesting(bool automatic)
        {
            Configuration settings = CurrentConfiguration;
            double double_0 = settings.DistanceBetweenShapes;
            double double_1 = settings.CuttingOffset;
            double double_2 = settings.SheetHeight - settings.SheetTopMargin - settings.SheetBottomMargin - double_1;
            double double_3 = settings.SheetWidth - settings.SheetLeftMargin - settings.SheetRightMargin - double_1;
            AddPartDataGrid[] parts = [.. observableCollection_0];
            return Task.Run(() =>
            {
                NestingShapeGroupList.Clear();
                foreach (AddPartDataGrid item3 in parts)
                {
                    if (item3 == null)
                    {
                        return false;
                    }
                    CAMShapeTool cAMShapeTool = (CAMShapeTool)item3.DrawingShapes.First();
                    if (cAMShapeTool.BoundingBox.Width <= CommonConstants.MMScan || !(cAMShapeTool.BoundingBox.Height > CommonConstants.MMScan))
                    {
                        return false;
                    }
                    cAMShapeTool = NestingHelper.GetBestRotation(cAMShapeTool);
                    cAMShapeTool.Data = item3.FilePath;
                    cAMShapeTool.Rotation = 1;
                    if (item3.OffsetDrawingShapes.IsNullOrEmpty())
                    {
                        CAMShapeTool? cAMShapeTool2 = ShapeHelperExtended.OffsetCamShape(double_1 / 2.0, (CAMShapeTool)cAMShapeTool.Clone());
                        if (cAMShapeTool2 != null)
                        {
                            item3.OffsetDrawingShapes.Add(cAMShapeTool2);
                        }
                        else
                        {
                            item3.OffsetDrawingShapes.Add((CAMShapeTool)cAMShapeTool.Clone());
                        }
                    }
                    else
                    {
                        CAMShapeTool cAMShapeTool3 = (CAMShapeTool)item3.OffsetDrawingShapes.First();
                        cAMShapeTool3.RotateShape(cAMShapeTool.RotationAngleAdjusted, cAMShapeTool3.BoundingBoxCenter);
                        cAMShapeTool3.Rotation = 1;
                        cAMShapeTool3.RotationAngle = 0.0;
                        cAMShapeTool3.RotationAngleAdjusted = cAMShapeTool.RotationAngleAdjusted;
                        cAMShapeTool3.UpdateMeasurements();
                        cAMShapeTool = cAMShapeTool3;
                    }
                    BevelShapeHelper.ApplyBevelForPipeMode(cAMShapeTool, (TargetCanvas as CamCanvas)!);
                    NestingHelper.AddRotationsToRealShapes(cAMShapeTool);
                    if (automatic)
                    {
                        NestingShapeGroup item = new(cAMShapeTool, item3.Quantity);
                        NestingShapeGroupList.Add(item);
                    }
                    else
                    {
                        NestingShapeGroup item2 = new([cAMShapeTool]);
                        NestingShapeGroupList.Add(item2);
                    }
                }
                return parts.Length > 0;
            });
        }

        private void PartWindow_SizeChanged(object? sender, SizeChangedEventArgs e)
        {
            if (Classes.Contains("touch"))
            {
                return;
            }

            const double splitWidth = 600;
            const double splitHeight = 430;
            bool narrow = e.NewSize.Width < splitWidth;
            bool sideBySide = !narrow && e.NewSize.Height < splitHeight;
            GridLength browserWeight = new(1.6, GridUnitType.Star);
            partWorkspace.RowDefinitions[0].Height = narrow ? browserWeight : GridLength.Star;
            partWorkspace.RowDefinitions[2].Height = sideBySide ? new GridLength(0) : GridLength.Star;
            partWorkspace.ColumnDefinitions[0].Width = sideBySide ? browserWeight : GridLength.Star;
            partWorkspace.ColumnDefinitions[1].Width = sideBySide ? GridLength.Star : new GridLength(0);
            Grid.SetRow(nestingShapesPanel, sideBySide ? 0 : 2);
            Grid.SetColumn(nestingShapesPanel, sideBySide ? 1 : 0);
            Grid.SetRowSpan(nestingShapesPanel, sideBySide ? 2 : 1);
        }

        private async void AddPart_Loaded(object? sender, RoutedEventArgs e)
        {
            try
            {
                FocusControl(btnQuickNesting);
                wPFExplorerTree1?.SetSelectionMode(SelectionMode.Multiple);
                if (correctedFiles is { } files)
                {
                    correctedFiles = null;
                    await AddFiles(files).ConfigureAwait(true);
                }
                else if (transferredFiles.Count == 0)
                {
                    await LoadPreviousParts().ConfigureAwait(true);
                }

                if (ApplicationInfo.IsPipeCAM() && IsAddPart)
                {
                    btnQuickNesting.IsVisible = false;
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private void OnPartWindowKeyDown(object? sender, KeyEventArgs e)
        {
            if (FormClosed)
            {
                return;
            }
            if (e.Key == Key.Escape)
            {
                Cancel();
                e.Handled = true;
            }
            else if (e.Key == Key.Enter)
            {
                if (txtPartTolerance.IsFocused)
                {
                    e.Handled = true;
                    CurrentConfiguration.ToleranceValue = txtPartTolerance.Text.ConvertToDoubleSafe();
                    if (JobSettings == null)
                    {
                        Configuration.Save(CurrentConfiguration);
                        Configuration.ReadAndUpdateLastJobConfig();
                    }
                    _ = btnOpenNestFile.Focus();
                }
                int_0++;
                if (e.Source != btnQuickNesting && int_0 > 1)
                {
                    FocusControl(btnQuickNesting);
                }
            }
            else
            {
                int_0 = 0;
            }
        }

        private void RefreshFileList(object? sender, EventArgs e)
        {
            if (!FormClosed)
            {
                string filter = string.Join("|", SupportedPartFileTypes().Select(FileManager.GetSearchPattern));
                wPFExplorerTree1.FileExplorer.BindFiles(wPFExplorerTree1.SelectedImagePath, filter);
            }
        }

        internal static CommonEnums.FileExtension[] SupportedPartFileTypes()
        {
            return ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam
                ? [CommonEnums.FileExtension.DXF, CommonEnums.FileExtension.PIPE]
                : [CommonEnums.FileExtension.DXF];
        }

        private async void AddSelectedFile()
        {
            await AddFiles(wPFExplorerTree1.FileExplorer.SelectedFilePaths).ConfigureAwait(true);
        }

        private async void AddSelectedFiles()
        {
            await AddFiles(wPFExplorerTree1.FileExplorer.SelectedFilePaths).ConfigureAwait(true);
        }

        private async void ManualNestingButton_Click(object? sender, RoutedEventArgs e)
        {
            await SubmitNesting(automatic: false).ConfigureAwait(true);
        }

        private async void QuickNestingButton_Click(object? sender, RoutedEventArgs e)
        {
            await SubmitNesting(automatic: true).ConfigureAwait(true);
        }

        private void CancelButton_Click(object? sender, RoutedEventArgs e)
        {
            Cancel();
        }

        private async Task SubmitNesting(bool automatic)
        {
            if (FormClosed || !CanDismiss || !dgvShapeDetails.CommitEdit())
            {
                return;
            }

            if (observableCollection_0.Count == 0)
            {
                string message = CommonFunction.GetUIMessage("ADD_FILE");
                _ = await ShowMessage(message, message, MessageBoxButtons.Ok, MessageBoxIcon.Information).ConfigureAwait(true);
                return;
            }

            await RunOperation(async () =>
            {
                if (!await PrepareNesting(automatic).ConfigureAwait(true) || FormClosed)
                {
                    return;
                }

                bool added = await (automatic || !IsAddPart ? PrepareAutomaticParts() : PrepareManualParts()).ConfigureAwait(true);
                if (!added || FormClosed)
                {
                    return;
                }

                NestingType = automatic ? CommonEnums.NestingAlgorithm.QuickFitAutoNesting : CommonEnums.NestingAlgorithm.ManualNesting;
                keepResults = true;
                Finish();
            }).ConfigureAwait(true);
        }

        private async void AddShapesFromGalleryButton_Click(object? sender, RoutedEventArgs e)
        {
            MyGallery myGallery = new(CommonEnums.EMyGalleryMode.OpenFromCAM);
            await myGallery.ShowDialog(OwnerWindow).ConfigureAwait(true);
            if (!myGallery.IsPerformOperation)
            {
                return;
            }
            await RunOperation(async () =>
            {
                using CancellationTokenSource cancellation = new();
                foreach (string item in myGallery.SelectedShapesFileNames)
                {
                    await ImportFile(PathOfFileToEdit = item, multiple: true, cancellation).ConfigureAwait(true);
                    if (IsEditShape || FormClosed || cancellation.IsCancellationRequested)
                    {
                        break;
                    }
                }
            }).ConfigureAwait(true);
        }

        private async void AddShapesButton_Click(object? sender, RoutedEventArgs e)
        {
            await AddFiles(wPFExplorerTree1.FileExplorer.SelectedFilePaths).ConfigureAwait(true);
        }

        private async void BrowseFilesButton_Click(object? sender, RoutedEventArgs e)
        {
            if (PickPartFiles != null)
            {
                await RunOperation(async () => await ImportFiles(await PickPartFiles().ConfigureAwait(true)).ConfigureAwait(true)).ConfigureAwait(true);
                return;
            }

            string initialDirectory = string.IsNullOrWhiteSpace(wPFExplorerTree1.SelectedImagePath)
                ? CurrentConfiguration.OpenFileDialogFolderPath
                : wPFExplorerTree1.SelectedImagePath;
            CommonEnums.FileExtension[] types = SupportedPartFileTypes();
            using OpenFileDialogWithPreview dialog = new(initialDirectory, allowMultiple: true, types);
            DialogHelper.FitToWorkingArea(OwnerWindow, dialog);
            await dialog.ShowDialog(OwnerWindow).ConfigureAwait(true);
            List<string> files = dialog.SelectedFiles;
            if (files.Count == 0 || FormClosed)
            {
                return;
            }

            if (files.Any(path => !File.Exists(path) || !FileManager.HasSupportedExtension(path, types)))
            {
                _ = await ShowMessage(CommonFunction.GetUIMessage("INVALID_OPERATION"), Title,
                    MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(true);
                return;
            }
            string? directory = Path.GetDirectoryName(files[0]);
            CurrentConfiguration.OpenFileDialogFolderPath = directory!;
            wPFExplorerTree1.SetSelectedFilePath(directory!);
            await AddFiles(files).ConfigureAwait(true);
        }

        private void ShapeDetailsGrid_PreparingCellForEdit(object? sender, DataGridPreparingCellForEditEventArgs e)
        {
            if (Classes.Contains("touch") && e.Column == dgvShapeDetails.Columns[2] && e.EditingElement is TextBox field)
            {
                Dispatcher.UIThread.Post(() => field.Focus(), DispatcherPriority.Input);
            }
        }

        private void EditTouchQuantity(object? sender, TappedEventArgs e)
        {
            if (Classes.Contains("touch") && e.Source is Visual source &&
                source.FindAncestorOfType<DataGridCell>(includeSelf: true) != null &&
                source.FindAncestorOfType<TextBox>(includeSelf: true) == null &&
                dgvShapeDetails.CurrentColumn == dgvShapeDetails.Columns[2] && dgvShapeDetails.SelectedItem != null)
            {
                e.Handled = dgvShapeDetails.BeginEdit();
            }
        }

        private async void AddStandardShapeButton_Click(object? sender, RoutedEventArgs e)
        {
            await AddStandardShape().ConfigureAwait(true);
        }

        private void SetQtyAllPartsMenuItem_Click(object? sender, RoutedEventArgs e)
        {
            if (FormClosed || !dgvShapeDetails.CommitEdit() || (contextPart ?? dgvShapeDetails.SelectedItem as AddPartDataGrid) is not { } part)
            {
                return;
            }

            foreach (AddPartDataGrid item in observableCollection_0)
            {
                item.Quantity = part.Quantity;
            }
        }

        private void SetQtySelPartsMenuItem_Click(object? sender, RoutedEventArgs e)
        {
            if (FormClosed || !dgvShapeDetails.CommitEdit() || (contextPart ?? dgvShapeDetails.SelectedItem as AddPartDataGrid) is not { } part)
            {
                return;
            }

            foreach (AddPartDataGrid item in dgvShapeDetails.SelectedItems.OfType<AddPartDataGrid>())
            {
                item.Quantity = part.Quantity;
            }
        }

        private void ShapeDetailsGrid_KeyDown(object? sender, KeyEventArgs e)
        {
            if (!FormClosed && e.Key == Key.Enter)
            {
                _ = dgvShapeDetails.IsFocused ? btnQuickNesting.Focus() : dgvShapeDetails.Focus();
            }
        }

        private void ShapeDetailsGrid_PreviewKeyDown(object? sender, KeyEventArgs e)
        {
            if (FormClosed || dgvShapeDetails.SelectedIndex < 0 || e.Source is TextBox { AcceptsReturn: true })
            {
                return;
            }

            int step = e.Key == Key.Up ? -1 : e.Key == Key.Down ? 1 : 0;
            if (step == 0 || !dgvShapeDetails.CommitEdit())
            {
                return;
            }

            int index = dgvShapeDetails.SelectedIndex + step;
            if (index >= 0 && index < observableCollection_0.Count)
            {
                dgvShapeDetails.SelectedIndex = index;
                dgvShapeDetails.CurrentColumn = dgvShapeDetails.Columns[2];
                dgvShapeDetails.ScrollIntoView(dgvShapeDetails.SelectedItem, dgvShapeDetails.CurrentColumn);
                _ = dgvShapeDetails.BeginEdit();
            }
            e.Handled = true;
        }

        private void ShapeDetailsGrid_PreviewMouseRightButtonDown(object? sender, PointerPressedEventArgs e)
        {
            if (FormClosed || e.Source is not Visual source)
            {
                return;
            }

            PointerPoint point = e.GetCurrentPoint(dgvShapeDetails);
            if (point.Properties.IsRightButtonPressed)
            {
                contextPart = source.FindAncestorOfType<DataGridRow>(includeSelf: true)?.DataContext as AddPartDataGrid;
                if (contextPart != null && !dgvShapeDetails.SelectedItems.Contains(contextPart))
                {
                    _ = dgvShapeDetails.SelectedItems.Add(contextPart);
                }
            }
            else if (point.Properties.IsLeftButtonPressed &&
                source.GetVisualAncestors().Prepend(source).OfType<Control>().Any(control => control.Name == "PART_TopLeftCornerHeader"))
            {
                IList selection = dgvShapeDetails.SelectedItems;
                if (selection.Count == observableCollection_0.Count)
                {
                    selection.Clear();
                }
                else
                {
                    foreach (AddPartDataGrid item in observableCollection_0.Where(item => !selection.Contains(item)))
                    {
                        _ = selection.Add(item);
                    }
                }

                _ = dgvShapeDetails.Focus();
                e.Handled = true;
            }
        }

        private void NumberRow(object? sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.Index + 1).ToString(CultureInfo.CurrentCulture);
        }

        private static void ShowSelectedPartPreview(AddPartDataGrid addPartDataGrid_0)
        {
            if (ApplicationInfo.IsPipeCAM())
            {
                _ = (addPartDataGrid_0?.DrawingShapes.FirstOrDefault());
            }
        }

        private void ShowBusy()
        {
            SetBusy(true);
            busyTitle.Text = string_2;
        }

        private async Task<bool> PrepareAutomaticParts()
        {
            try
            {
                List<CAMShapeTool> list = [];
                Dictionary<string, int> dictionary = [];
                List<NestingShape> list2 = [];
                int int_0 = 0;
                while (true)
                {
                    if (int_0 < observableCollection_0.Count)
                    {
                        NestingShapeGroup nestingShapeGroup = NestingShapeGroupList.First(nestingShapeGroup_0 => Equals(nestingShapeGroup_0.Shapes[0].Data, observableCollection_0[int_0].FilePath));
                        string? text = nestingShapeGroup.Shapes[0].Data!.ToString();
                        string shapeName = observableCollection_0[int_0].ShapeName;
                        if (File.Exists(text))
                        {
                            CAMShapeTool? cAMShapeTool = nestingShapeGroup.Shapes[0].Clone() as CAMShapeTool;
                            if (cAMShapeTool!.CAMShapeParam.ClosedShapeOuterLayer == null)
                            {
                                break;
                            }
                            cAMShapeTool.Data = text;
                            cAMShapeTool.ShapeName = shapeName;
                            cAMShapeTool.DrawingFillColor = observableCollection_0[int_0].DrawingFillColor;
                            cAMShapeTool.RotateShape(0.0 - cAMShapeTool.RotationAngle, cAMShapeTool.CenterOfGravityPoint);
                            cAMShapeTool.Rotation = 1;
                            list.Add(cAMShapeTool);
                            int quantity = observableCollection_0[int_0].Quantity;
                            dictionary[cAMShapeTool.Id] = quantity;
                            list2.Add(new NestingShape
                            {
                                ShapeName = shapeName,
                                ShapeFilePath = text,
                                Quantity = quantity,
                                Notes = observableCollection_0[int_0].Notes
                            });
                            int_0++;
                            continue;
                        }
                        _ = await ShowMessage(CommonFunction.GetUIMessage("FILE_NOT_FOUND"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
                        return false;
                    }
                    IOrderedEnumerable<CAMShapeTool> orderedEnumerable = list.OrderByDescending(camshapeTool_0 => camshapeTool_0.BoundingArea);
                    LstCAMShapes.Clear();
                    foreach (CAMShapeTool item in orderedEnumerable)
                    {
                        int num = dictionary[item.Id];
                        CAMShapeTool cAMShapeTool2 = item;
                        for (int num2 = 0; num2 < num; num2++)
                        {
                            CAMShapeTool cAMShapeTool3 = (CAMShapeTool)cAMShapeTool2.Clone();
                            cAMShapeTool3.Id = cAMShapeTool2.Id;
                            LstCAMShapes.Add(cAMShapeTool3);
                        }
                    }
                    Configuration settings = CurrentConfiguration;
                    settings.LastNestingShapes = list2;
                    if (!string.IsNullOrEmpty(wPFExplorerTree1.FileExplorer.SelectedFilePath))
                    {
                        settings.OpenFileDialogFolderPath = Path.GetDirectoryName(wPFExplorerTree1.FileExplorer.SelectedFilePath)!;
                    }

                    if (JobSettings == null)
                    {
                        Configuration.Save(settings);
                        Configuration.ReadAndUpdateLastJobConfig();
                    }
                    return true;
                }
                _ = await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                _ = await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
            }
            return false;
        }

        private async Task<bool> PrepareManualParts()
        {
            try
            {
                List<CAMShapeTool> list = [];
                Dictionary<string, int> dictionary = [];
                List<NestingShape> list2 = [];
                List<NestingShape>? lastNestingShapes = CurrentConfiguration.LastNestingShapes;
                if (lastNestingShapes != null && lastNestingShapes.Count > 0)
                {
                    list2 = lastNestingShapes;
                }
                int num = 0;
                while (true)
                {
                    if (num < observableCollection_0.Count)
                    {
                        string string_0 = observableCollection_0[num].FilePath;
                        string shapeName = observableCollection_0[num].ShapeName;
                        if (File.Exists(string_0))
                        {
                            CAMShapeTool? cAMShapeTool = observableCollection_0[num].DrawingShapes.First() as CAMShapeTool;
                            if (cAMShapeTool!.CAMShapeParam.ClosedShapeOuterLayer == null)
                            {
                                break;
                            }
                            cAMShapeTool.DrawingFillColor = observableCollection_0[num].DrawingFillColor;
                            cAMShapeTool.Data = string_0;
                            cAMShapeTool.ShapeName = shapeName;
                            list.Add(cAMShapeTool);
                            int quantity = observableCollection_0[num].Quantity;
                            dictionary[cAMShapeTool.Id] = quantity;
                            NestingShape? nestingShape = list2.Find(nestingShape_0 => nestingShape_0.ShapeFilePath == string_0);
                            if (nestingShape == null)
                            {
                                list2.Add(new NestingShape
                                {
                                    ShapeName = shapeName,
                                    ShapeFilePath = string_0,
                                    Quantity = quantity,
                                    Notes = observableCollection_0[num].Notes
                                });
                            }
                            else
                            {
                                list2.Find(nestingShape_0 => nestingShape_0.ShapeFilePath == string_0)!.Quantity += quantity;
                            }
                            num++;
                            continue;
                        }
                        _ = await ShowMessage(CommonFunction.GetUIMessage("FILE_NOT_FOUND"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
                        return false;
                    }
                    IOrderedEnumerable<CAMShapeTool> orderedEnumerable = list.OrderByDescending(camshapeTool_0 => camshapeTool_0.CurrentLocation, new RectangleAreaComparer());
                    LstCAMShapes.Clear();
                    foreach (CAMShapeTool item in orderedEnumerable)
                    {
                        int num2 = dictionary[item.Id];
                        for (int num3 = 0; num3 < num2; num3++)
                        {
                            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)item.Clone();
                            cAMShapeTool2.Id = item.Id;
                            LstCAMShapes.Add(cAMShapeTool2);
                        }
                    }
                    Configuration settings = CurrentConfiguration;
                    settings.LastNestingShapes = list2;
                    if (!string.IsNullOrEmpty(wPFExplorerTree1.FileExplorer.SelectedFilePath))
                    {
                        settings.OpenFileDialogFolderPath = Path.GetDirectoryName(wPFExplorerTree1.FileExplorer.SelectedFilePath)!;
                    }

                    if (JobSettings == null)
                    {
                        Configuration.Save(settings);
                        Configuration.ReadAndUpdateLastJobConfig();
                    }
                    return true;
                }
                _ = await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                _ = await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
            }
            return false;
        }

        private async Task LoadPreviousParts()
        {
            List<NestingShape>? list_ = CurrentConfiguration.LastNestingShapes?.ToList();
            btnOpenNestFile.IsVisible = false;
            wPFExplorerTree1.SetSelectedFilePath(CurrentConfiguration.OpenFileDialogFolderPath);
            if (IsAddPart)
            {
                return;
            }
            btnOpenNestFile.IsVisible = true;
            if (AllShapeFilesExist(list_!))
            {
                RemoveTemporaryFiles(list_!);
                if (await ShowMessage(CommonFunction.GetUIMessage("LoadPrevioiusNestingShapes"), CommonFunction.GetUIMessage("Loading"), MessageBoxButtons.YesNo, MessageBoxIcon.Question).ConfigureAwait(true) == MessageBoxResult.Yes)
                {
                    CreateTemporaryCopies(ref list_!);
                    await RunOperation(() => RestoreParts(list_)).ConfigureAwait(true);
                }
                else
                {
                    wPFExplorerTree1.SetSelectedFilePath(CurrentConfiguration.OpenFileDialogFolderPath);
                }
            }
        }

        private static void CreateTemporaryCopies(ref List<NestingShape> list_2)
        {
            string instanceBaseDirectoryPath = ApplicationPaths.InstanceDirectory;
            if (string.IsNullOrEmpty(instanceBaseDirectoryPath))
            {
                return;
            }
            string value = Path.GetFileName(instanceBaseDirectoryPath);
            string tmpStandardPartDirectory = ApplicationPaths.TempStandardPartsDirectory;
            List<int> list = [];
            foreach (NestingShape item in list_2)
            {
                if (item.ShapeFilePath!.Contains("StandardPart", StringComparison.Ordinal) && !item.ShapeFilePath.Contains(value, StringComparison.Ordinal))
                {
                    string text = Path.Combine(tmpStandardPartDirectory, Path.GetFileName(item.ShapeFilePath));
                    File.Copy(item.ShapeFilePath, text, overwrite: true);
                    item.ShapeFilePath = text;
                    if (int.TryParse(Path.GetFileNameWithoutExtension(item.ShapeFilePath), out int result))
                    {
                        list.Add(result);
                    }
                }
            }
            if (list.Count > 0)
            {
                list.Sort();
                ApplicationExtensions.SetBaseIndex(list[^1]);
            }
        }

        private List<CAMShapeTool> ExtractClosedShapes(List<IDrawObject> list_2, out List<IDrawObject> list_3)
        {
            list_3 = [];
            list_2.FilterShapes(out List<IDrawObject> list, out List<IDrawObject> list_4, out List<IDrawObject> list_5);
            ContourChainBuilder closeShapeHelperV = new();
            List<CloseShapeTool>? closeShapes = closeShapeHelperV.GetCloseShapes(CurrentConfiguration.ToleranceValue, bool0: false, bool1: false, list);
            if (closeShapes.IsNullOrEmpty())
            {
                return [];
            }
            closeShapes = RemoveEmptyContours(closeShapes);
            if (closeShapes.IsNullOrEmpty())
            {
                return [];
            }
            List<CloseShapeTool> list_6 = OpenShapeHelper.GetOpenCloseShapes(list_5);
            List<CloseShapeTool> list_7 = MarkingHelper.GetMarkingCloseShapes(list_4);
            closeShapes.AddRange(list_6);
            closeShapes.AddRange(list_7);
            List<CAMShapeTool> list2 = [];
            List<CloseShapeTool> list3 = [.. closeShapes.OrderByDescending(closeShapeTool_0 => closeShapeTool_0.BoundingArea)];
            int num;
            for (num = 0; num < list3.Count; num++)
            {
                CloseShapeTool closeShapeTool = list3[num];
                if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Circle && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.PolyLine && !closeShapeTool.CloseShapeParam.DrawingObjects[0].IsCloseShape)
                {
                    list3.RemoveAt(num);
                    num--;
                }
                else
                {
                    List<CloseShapeTool> list4 = [closeShapeTool];
                    List<CloseShapeTool> list5 = list4;
                    for (int num2 = num + 1; num2 < list3.Count; num2++)
                    {
                        CloseShapeTool closeShapeTool2 = list3[num2];
                        if (closeShapeTool.CurrentLocation.IntersectsWith(closeShapeTool2.CurrentLocation) && (closeShapeTool2.OperationMode.Mode != CommonEnums.EOperationMode.Cutting || closeShapeTool.BoundingBox.Contains(closeShapeTool2.BoundingBox) || closeShapeTool2.BoundingBox.Contains(closeShapeTool.BoundingBox)))
                        {
                            list5.Add(closeShapeTool2);
                            list3.RemoveAt(num2);
                            num2--;
                        }
                    }
                    list3.RemoveAt(num);
                    num--;
                    if (!list5.IsNullOrEmpty())
                    {
                        list5.FilterShapes(out closeShapes, out list_7, out list_6);
                        List<CAMShapeTool> list6 = GroupShapesByContainment(closeShapes);
                        if (list6.IsNullOrEmpty())
                        {
                            list_3.AddRange(closeShapes);
                        }
                        else
                        {
                            IOrderedEnumerable<CAMShapeTool> orderedEnumerable = list6.OrderBy(camshapeTool_0 => camshapeTool_0.BoundingArea);
                            foreach (CAMShapeTool item in orderedEnumerable)
                            {
                                RectangleF boundingBox = item.BoundingBox;
                                for (int num3 = 0; num3 < list_7.Count; num3++)
                                {
                                    CloseShapeTool closeShapeTool3 = list_7[num3];
                                    if (boundingBox.Contains(closeShapeTool3.BoundingBox))
                                    {
                                        list_7.RemoveAt(num3);
                                        num3--;
                                        item.CAMShapeParam.MarkingShapes.Add(closeShapeTool3);
                                    }
                                }
                                for (int num4 = 0; num4 < list_6.Count; num4++)
                                {
                                    CloseShapeTool closeShapeTool4 = list_6[num4];
                                    if (boundingBox.Contains(closeShapeTool4.BoundingBox))
                                    {
                                        list_6.RemoveAt(num4);
                                        num4--;
                                        item.CAMShapeParam.OpenShapes.Add(closeShapeTool4);
                                    }
                                }
                                list2.Add(item);
                            }
                            if (!list_7.IsNullOrEmpty())
                            {
                                list2.Last().CAMShapeParam.MarkingShapes.AddRange(list_7);
                            }
                            if (!list_6.IsNullOrEmpty())
                            {
                                list2.Last().CAMShapeParam.OpenShapes.AddRange(list_6);
                            }
                        }
                    }
                }
            }
            return list_3.Count > 0 ? [] : list2;
        }

        private static List<CAMShapeTool> GroupShapesByContainment(List<CloseShapeTool> list_2)
        {
            if (list_2.IsNullOrEmpty())
            {
                return [];
            }
            List<List<CloseShapeTool>> list = [];
            List<CloseShapeTool> list2 = [.. list_2.OrderByDescending(closeShapeTool_0 => closeShapeTool_0.BoundingBox.Area())];
            while (list2.Count > 0)
            {
                CloseShapeTool closeShapeTool = list2[0];
                List<CloseShapeTool> list3 = [closeShapeTool];
                List<CloseShapeTool> list4 = list3;
                List<CloseShapeTool> list5 = [];
                list2.RemoveAt(0);
                for (int num = 0; num < list2.Count; num++)
                {
                    CloseShapeTool closeShapeTool2 = list2[num];
                    if (!closeShapeTool.IsPointInside(closeShapeTool2.CloseShapeParam.Points[0]))
                    {
                        list5.Add(closeShapeTool2);
                        continue;
                    }
                    list4.Add(closeShapeTool2);
                    list2.RemoveAt(num);
                    int num2;
                    for (num2 = 0; num2 < list2.Count; num2++)
                    {
                        CloseShapeTool closeShapeTool3 = list2[num2];
                        if (closeShapeTool2.IsPointInside(closeShapeTool3.CloseShapeParam.Points[0]))
                        {
                            list5.Add(closeShapeTool3);
                        }
                        else
                        {
                            list4.Add(closeShapeTool3);
                        }
                        list2.RemoveAt(num2);
                        num2--;
                    }
                    num--;
                }
                list.Add(list4);
                list2 = list5;
            }
            List<CAMShapeTool> list6 = [];
            foreach (List<CloseShapeTool> item in list)
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape([.. item.Where(closeShapeTool_0 => closeShapeTool_0.OperationMode.Mode == CommonEnums.EOperationMode.Cutting).SelectMany(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects)]);
                if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    list6.Add(cAMShapeTool);
                    continue;
                }
                return [];
            }
            return list6;
        }

        private CAMShapeTool ReduceNodes(CAMShapeTool camshapeTool_0)
        {
            double num = CurrentConfiguration.ToleranceValue;
            double num2 = 0.1 * CommonConstants.MMScan;
            if (num > num2)
            {
                num = num2;
            }
            List<IDrawObject> list = CorrectCloseShapes(camshapeTool_0.GetDrawingObjects());
            CAMShapeTool cAMShapeTool = new(list, num, bool0: true)
            {
                Data = camshapeTool_0.Data
            };
            CAMShapeTool cAMShapeTool2 = cAMShapeTool;
            return cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null ? cAMShapeTool2 : camshapeTool_0;
        }

        internal void DeleteUncommittedTransferFiles()
        {
            foreach (string path in transferredFiles)
            {
                Directory.Delete(Path.GetDirectoryName(path)!, recursive: true);
            }

            transferredFiles.Clear();
        }

        internal void QueuePartFiles(List<string> paths)
        {
            correctedFiles = paths;
        }

        internal static string? DescribeSuggestedProductionRoles(List<IDrawObject> geometry)
        {
            List<IDrawObject> suggested = [.. geometry.ExpandInsertsForTransfer().Where(shape => IsTransferCandidate(shape) &&
                !string.IsNullOrEmpty(shape.DxfLayerName) && shape.EffectiveProductionRole == ProductionRole.Unspecified)];
            return suggested.Count == 0 ? null : string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("Workspace.ConfirmSuggestedProductionRoles")!,
                suggested.Count(shape => shape.OperationMode.Mode == CommonEnums.EOperationMode.Cutting),
                suggested.Count(shape => shape.OperationMode.Mode == CommonEnums.EOperationMode.Marking),
                suggested.Count(shape => shape.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape));
        }

        private static bool IsTransferCandidate(IDrawObject shape)
        {
            return shape is not GuideTool && shape.ObjectType is not
            (CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Dimension or
             CommonEnums.EShape.Image or CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Remnant);
        }

        internal bool PrepareTransferredGeometry(string name, List<IDrawObject> geometry, int excluded = 0, string? sourcePath = null)
        {
            excluded += geometry.Sum(CountExcludedGeometry);
            List<IDrawObject>? expanded = PartTransferGeometry.ExpandMarkingText(geometry.ExpandInsertsForTransfer(), out int excludedAnnotations);
            if (expanded == null)
            {
                return false;
            }

            excluded += excludedAnnotations;
            List<IDrawObject> reference = [.. expanded.Where(IsTransferCandidate)];
            if (reference.IsNullOrEmpty())
            {
                return false;
            }

            List<IDrawObject> flattened = RemoveTinyObjects(ShapeHelper.ConvertSplinesToPolylines(reference, CurrentConfiguration.MeasurementUnit));
            List<IDrawObject> processed = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(flattened, bool0: false);
            PartTransferGeometry? validation = PartTransferGeometry.Check(processed);
            if (validation == null)
            {
                return false;
            }

            List<CAMShapeTool> parts = ExtractClosedShapes(processed, out _);
            if (parts.Count == 0 || parts.Any(part => part.CAMShapeParam.ClosedShapeOuterLayer == null ||
                part.BoundingBox.Width < CommonConstants.MMScan || part.BoundingBox.Height < CommonConstants.MMScan ||
                !IsLargeEnoughShape(part)) || !validation.Matches(parts, CurrentConfiguration.ToleranceValue))
            {
                return false;
            }

            List<(CAMShapeTool Shape, CAMShapeTool Offset)> prepared = [];
            foreach (CAMShapeTool part in parts)
            {
                CAMShapeTool? offset = ShapeHelperExtended.OffsetCamShape(HalfCuttingOffset(), (CAMShapeTool)part.Clone());
                if (offset == null)
                {
                    return false;
                }

                prepared.Add((part, offset));
            }

            // The parts list and last-job history use the native part store as their source.
            // NEST also serializes the nominal and offset geometry in its parts collection.
            string safeName = string.Concat(name.Select(character =>
                Path.GetInvalidFileNameChars().Contains(character) || character is '/' or '\\' ? '_' : character));
            List<string> paths = [];
            try
            {
                for (int i = 0; i < prepared.Count; i++)
                {
                    (CAMShapeTool part, CAMShapeTool offset) = prepared[i];
                    string title = prepared.Count == 1 ? safeName : $"{safeName}-{i + 1}";
                    string directory = Path.Combine(ApplicationPaths.ProfileRoot, "ImportedParts", Guid.NewGuid().ToString("N"));
                    _ = Directory.CreateDirectory(directory);
                    string path = Path.Combine(directory, title + ".CCA");
                    paths.Add(path);
                    part.Data = offset.Data = path;
                    part.ShapeName = offset.ShapeName = title;
                    if (!new CCAImportExport().Save(part.GetDrawingObjects(), path))
                    {
                        throw new IOException(path);
                    }
                }
                foreach ((CAMShapeTool part, CAMShapeTool offset) in prepared)
                {
                    AddShapeRow(part, offset, 1, null!, sourcePath);
                }

                transferredFiles.AddRange(paths);
                string summary = string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("Workspace.TransferSummary")!,
                    parts.Count, parts.Sum(part => part.CAMShapeParam.ClosedShapeInnerObjects.Count),
                    parts.Sum(part => part.CAMShapeParam.MarkingShapes.Count),
                    parts.Sum(part => part.CAMShapeParam.OpenShapes.Count), excluded + expanded.Count - flattened.Count,
                    reference.Count(ContainsSpline));
                transferSummary.Text = sourcePath == null ? summary : Path.GetFileName(sourcePath) + Environment.NewLine + summary;
                transferSummary.IsVisible = true;
                return true;
            }
            catch
            {
                foreach (string path in paths)
                {
                    Directory.Delete(Path.GetDirectoryName(path)!, recursive: true);
                }

                throw;
            }
        }

        private static int CountExcludedGeometry(IDrawObject shape)
        {
            return !shape.IsProductionGeometry ? 1
            : shape is InsertTool insert ? insert.InsertParam.InsertObjects.Sum(CountExcludedGeometry) : 0;
        }

        private static bool ContainsSpline(IDrawObject shape)
        {
            return shape is SplineTool ||
            (shape is JoinTool join && join.JointToolParameter.DrawingObjects.Any(ContainsSpline));
        }

        internal bool HasTransferredParts => transferredFiles.Count > 0;

        private readonly List<string> transferredFiles = [];
        private List<string>? correctedFiles;

        private Task AddFiles(List<string>? paths)
        {
            return paths.IsNullOrEmpty() ? Task.CompletedTask : RunOperation(() => ImportFiles(paths));
        }

        private async Task ImportFiles(List<string> paths)
        {
            using CancellationTokenSource cancellation = new();
            bool multiple = paths.Count > 1;
            foreach (string path in paths)
            {
                await ImportFile(path, multiple, cancellation).ConfigureAwait(true);
                if (IsEditShape || FormClosed || cancellation.IsCancellationRequested)
                {
                    break;
                }
            }
            if (!FormClosed)
            {
                ScrollToLastRow();
            }
        }

        private async Task ImportFile(string path, bool multiple, CancellationTokenSource cancellation)
        {
            if (FormClosed)
            {
                return;
            }

            if (observableCollection_0.Any(part =>
                string.Equals(part.SourceFilePath ?? part.FilePath, path, StringComparison.OrdinalIgnoreCase)))
            {
                if (!multiple)
                {
                    _ = await ShowMessage(CommonFunction.GetUIMessage("File_Already_Added"), Title, MessageBoxButtons.Ok, MessageBoxIcon.Information).ConfigureAwait(true);
                }

                return;
            }

            if (!ApplicationInfo.IsPipeCAM() && Path.GetExtension(path).Equals(".dxf", StringComparison.OrdinalIgnoreCase))
            {
                await ImportDxfPart(path, cancellation).ConfigureAwait(true);
                return;
            }

            IReadOnlyList<IDrawObject>? preview = !multiple ? wPFExplorerTree1.GetDrawingObjects(path) : null;
            (CAMShapeTool? Shape, List<IDrawObject> Objects) Read()
            {
                if (preview.IsNullOrEmpty())
                {
                    CAMShapeTool shape = OpenShapeFileOrNull(path, out List<IDrawObject> objects, bool_9: true);
                    return (shape, objects);
                }
                CAMShapeToolOptions options = new();
                CAMShapeTool fromPreview = BuildShapesFromObjects(path, [.. preview], out List<IDrawObject> processed, bool_9: true, options);
                return (options.IsSelfIntersectionFound ? null : fromPreview, processed);
            }
            (CAMShapeTool? shape, List<IDrawObject> objects) = IsLargeFile(path) ? await Task.Run(Read).ConfigureAwait(true) : Read();
            if (!FormClosed)
            {
                await ValidatePart(path, objects, shape).ConfigureAwait(true);
            }
        }

        private async Task ImportDxfPart(string path, CancellationTokenSource cancellation)
        {
            DXFImportExportExtended importer = new(CurrentConfiguration.MeasurementUnit)
            {
                CancellationToken_0 = cancellation.Token
            };
            dxfImportCancellation = cancellation;
            btnCancelImport.IsEnabled = true;
            btnCancelImport.IsVisible = true;
            _ = btnCancelImport.Focus();
            bool cancelled = false;
            List<IDrawObject> drawing;
            try
            {
                drawing = await Task.Run(() => importer.Open(path, reportInvalidFormat: false, (bounds, target) =>
                {
                    DrawingUnits? unit = Dispatcher.UIThread.InvokeAsync(() => cancellation.IsCancellationRequested
                        ? Task.FromResult<DrawingUnits?>(null)
                        : AskDxfUnits(bounds, target)).GetAwaiter().GetResult();
                    cancelled = unit == null;
                    return unit;
                })).ConfigureAwait(true);
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or FormatException)
            {
                if (!cancellation.IsCancellationRequested)
                {
                    _ = await ShowMessage(error.Message, Title, MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(true);
                }

                return;
            }
            finally
            {
                dxfImportCancellation = null!;
                btnCancelImport.IsVisible = false;
            }

            if (FormClosed || cancelled || cancellation.IsCancellationRequested)
            {
                return;
            }

            if (drawing.Count == 0)
            {
                _ = await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), Title, MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(true);
                return;
            }

            if (DescribeSuggestedProductionRoles(drawing) is { } message &&
                await ShowMessage(Path.GetFileName(path) + Environment.NewLine + message, LocalizedText.Get("Workspace.ProductionRole")!,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question).ConfigureAwait(true) != MessageBoxResult.Yes)
            {
                return;
            }

            if (!FormClosed && !PrepareTransferredGeometry(Path.GetFileNameWithoutExtension(path), drawing.CloneWithSameId(), sourcePath: path))
            {
                await ShowShapeError(path, drawing).ConfigureAwait(true);
            }
        }

        private async Task<DrawingUnits?> AskDxfUnits(RectangleF bounds, DrawingUnits target)
        {
            if (FormClosed)
            {
                return null;
            }

            if (PresentDxfUnits is { } present)
            {
                DialogMessage message = OpenFileCommand.CreateDxfUnitsMessage(bounds, target);
                await present(message, LocalizedText.Get("Properties.UNITS")!).ConfigureAwait(true);
                return OpenFileCommand.DxfUnitsFromChoice(message.Outcome);
            }
            return OpenFileCommand.ResolveMissingDxfUnits(OwnerWindow, bounds, target);
        }

        private async Task ValidatePart(string string_3, List<IDrawObject> list_2, CAMShapeTool? camshapeTool_0)
        {
            try
            {
                if (list_2.IsNullOrEmpty())
                {
                    _ = await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), Title, MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(true);
                    return;
                }
                PathOfFileToEdit = string_3;
                if (camshapeTool_0 != null && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    if (!(camshapeTool_0.BoundingBox.Width < CommonConstants.MMScan) && camshapeTool_0.BoundingBox.Height >= CommonConstants.MMScan)
                    {
                        if (IsLargeEnoughShape(camshapeTool_0) || await ConfirmShortGeometry(camshapeTool_0.Data!.ToString()!).ConfigureAwait(true))
                        {
                            await AddShape(camshapeTool_0).ConfigureAwait(true);
                        }
                        return;
                    }
                    await AskToEditShortGeometry(string_3).ConfigureAwait(true);
                    return;
                }
                if (camshapeTool_0 != null)
                {
                    List<CAMShapeTool> list = BuildShapeFiles(string_3, list_2);
                    if (list.Count > 0)
                    {
                        List<CAMShapeTool> list2 = [];
                        foreach (CAMShapeTool item in list)
                        {
                            RectangleF boundingBox = item.BoundingBox;
                            if (!(boundingBox.Height < CommonConstants.MMScan) && !(boundingBox.Width < CommonConstants.MMScan))
                            {
                                list2.Add(item);
                            }
                        }
                        if (list2.IsNullOrEmpty())
                        {
                            await AskToEditShortGeometry(string_3).ConfigureAwait(true);
                        }
                        else if (list2.Any(IsLargeEnoughShape) || await ConfirmShortGeometry(list.First().Data!.ToString()!).ConfigureAwait(true))
                        {
                            foreach (CAMShapeTool shape in list)
                            {
                                await AddShape(shape).ConfigureAwait(true);
                            }
                        }
                        return;
                    }
                }
                await ShowShapeError(string_3).ConfigureAwait(true);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                if (Debugger.IsAttached)
                {
                    Debugger.Break();
                }
            }
        }

        private async Task AddShape(CAMShapeTool shape)
        {
            if (FormClosed)
            {
                return;
            }

            CAMShapeTool? offset = await OffsetPart(shape).ConfigureAwait(true);
            if (offset != null && !FormClosed)
            {
                AddShapeRow(shape, offset, 1, null!);
            }
        }

        private async Task AddStandardShape()
        {
            StandardPartGallery? gallery = null;
            try
            {
                gallery = new StandardPartGallery(StandardPartWindowMode.CAM) { CurrentCanvas = TargetCanvas };
                if (PresentGallery != null)
                {
                    await PresentGallery(gallery).ConfigureAwait(true);
                }
                else
                {
                    await gallery.ShowInWindow(OwnerWindow).ConfigureAwait(true);
                }

                if (FormClosed)
                {
                    return;
                }

                OwnerWindow?.Activate();
                foreach (AddPartDataGrid part in gallery.AddedParts)
                {
                    observableCollection_0.Add(part);
                }

                ScrollToLastRow();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            finally
            {
                gallery?.DisposeResources();
            }
        }

        private async Task RestoreParts(List<NestingShape> parts)
        {
            foreach (NestingShape part in parts.ToArray())
            {
                if (FormClosed)
                {
                    return;
                }

                if (!File.Exists(part.ShapeFilePath))
                {
                    _ = parts.Remove(part);
                    continue;
                }
                CAMShapeTool Read()
                {
                    return ReadShapeFile(part.ShapeFilePath, out _);
                }

                CAMShapeTool shape = IsLargeFile(part.ShapeFilePath) ? await Task.Run(Read).ConfigureAwait(true) : Read();
                if (!FormClosed && shape?.CAMShapeParam.ClosedShapeOuterLayer != null && await OffsetPart(shape).ConfigureAwait(true) is { } offset && !FormClosed)
                {
                    AddShapeRow(shape, offset, part.Quantity, part.Notes!);
                }
            }
        }

        private static bool IsLargeFile(string string_3)
        {
            FileInfo fileInfo = new(string_3);
            return fileInfo.Length > 203776L;
        }

        private async Task<CAMShapeTool?> OffsetPart(CAMShapeTool shape)
        {
            CAMShapeTool? offset = ShapeHelperExtended.OffsetCamShape(HalfCuttingOffset(), (CAMShapeTool)shape.Clone());
            if (offset == null)
            {
                _ = await ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("Offset_Failure_Warning"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
            }

            return offset;
        }

        private void AddShapeRow(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, int int_3, ExtraInfo extraInfo_0,
            string? sourcePath = null)
        {
            if (!FormClosed)
            {
                camshapeTool_0.IsSelected = false;
                string? text = camshapeTool_0.Data!.ToString();
                SizeF size = camshapeTool_0.GetBoundingRectWOThreshold().Size;
                string? empty = ApplicationInfo.IsPipeCAM()
                    ? (!Path.GetExtension(text)!.Equals(".pipe", StringComparison.OrdinalIgnoreCase)) ? "#000000" : camshapeTool_0.DrawingFillColor
                    : PartColor(text!);
                AddPartDataGrid addPartDataGrid_0 = new()
                {
                    DrawingShapes = [camshapeTool_0],
                    ShapeName = Path.GetFileNameWithoutExtension(text)!,
                    FilePath = text!,
                    SourceFilePath = sourcePath!,
                    Quantity = int_3,
                    Height = size.Height.Round(2),
                    Width = size.Width.Round(2),
                    DrawingFillColor = empty!,
                    Notes = extraInfo_0 ?? new ExtraInfo()
                };
                addPartDataGrid_0.OffsetDrawingShapes.Add(camshapeTool_1);
                camshapeTool_0.DrawingFillColor = addPartDataGrid_0.DrawingFillColor;
                camshapeTool_1.DrawingFillColor = addPartDataGrid_0.DrawingFillColor;
                ShowSelectedPartPreview(addPartDataGrid_0);
                observableCollection_0.Add(addPartDataGrid_0);
                ScrollToLastRow();
            }
        }

        private double HalfCuttingOffset()
        {
            return CurrentConfiguration.CuttingOffset / 2.0;
        }

        private string PartColor(string string_3)
        {
            if (list_1.Count == 0)
            {
                return ShapeHelper.CreateRandomColor();
            }
            IPartInfo? partInfo = list_1.FirstOrDefault(ipartInfo_0 => string.Equals(ipartInfo_0.Data, string_3, StringComparison.Ordinal));
            return (partInfo == null ? ShapeHelper.CreateRandomColor() : partInfo.DrawingFillColor)!;
        }

        private bool IsLargeEnoughShape(CAMShapeTool camshapeTool_0)
        {
            return HasMinimumPerimeters(camshapeTool_0);
        }

        private static bool HasMinimumPerimeters(CAMShapeTool camshapeTool_0)
        {
            return IsContourLargeEnough(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer!) && AreAllLargeEnough(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects) && AreAllLargeEnough(camshapeTool_0.CAMShapeParam.OpenShapes) && AreAllLargeEnough(camshapeTool_0.CAMShapeParam.MarkingShapes) && AreObjectsLargeEnough(camshapeTool_0.CAMShapeParam.CommonCutObjects);
        }

        private static bool AreAllLargeEnough(List<CloseShapeTool> list_2)
        {
            if (list_2.IsNullOrEmpty())
            {
                return true;
            }
            foreach (CloseShapeTool item in list_2)
            {
                if (!IsContourLargeEnough(item))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsContourLargeEnough(CloseShapeTool closeShapeTool_0)
        {
            return AreObjectsLargeEnough(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        private static bool AreObjectsLargeEnough(List<IDrawObject> list_2)
        {
            bool bool_0 = true;
            if (list_2.IsNullOrEmpty())
            {
                return bool_0;
            }
            _ = Parallel.For(0, list_2.Count, (int_0, parallelLoopState_0) =>
            {
                IDrawObject drawObject = list_2[int_0];
                if (drawObject != null && !IsObjectLargeEnough(drawObject))
                {
                    bool_0 = false;
                    parallelLoopState_0.Stop();
                }
            });
            return bool_0;
        }

        private static bool IsObjectLargeEnough(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ObjectType == CommonEnums.EShape.PolyLine
                ? ArePolylineSegmentsLargeEnough((idrawObject_0 as PolyLineTool)!)
                : IsAboveMinimumLength(Math.Round(Utils.CalculatePerimeter(idrawObject_0), 4));
        }

        private static bool ArePolylineSegmentsLargeEnough(PolyLineTool polyLineTool_0)
        {
            List<LineTool> list = PolylineHelper.DividePolyLineToLines(polyLineTool_0);
            if (list.IsNullOrEmpty())
            {
                return false;
            }
            foreach (LineTool item in list)
            {
                if (!IsAboveMinimumLength(Math.Round(Utils.CalculatePerimeter(item), 4)))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsAboveMinimumLength(double double_0)
        {
            return !(double_0 < 0.01 * CommonConstants.MMScan);
        }

        private async Task<bool> ConfirmShortGeometry(string path)
        {
            MessageBoxResult answer = await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE"),
                CommonFunction.GetUIMessage("ERROR_IN_SHAPE"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning).ConfigureAwait(true);
            if (answer == MessageBoxResult.Yes)
            {
                EditPartInCad(path);
            }

            return answer == MessageBoxResult.No;
        }

        private async Task AskToEditShortGeometry(string path)
        {
            if (await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE"), CommonFunction.GetUIMessage("ERROR_IN_SHAPE"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning).ConfigureAwait(true) == MessageBoxResult.Yes)
            {
                EditPartInCad(path);
            }
        }

        private void EditPartInCad(string path, List<IDrawObject>? geometry = null)
        {
            if (geometry == null && PickPartFiles != null)
            {
                string directory = Path.Combine(ApplicationPaths.ProfileRoot, "ImportedParts", "Corrections", Guid.NewGuid().ToString("N"));
                _ = Directory.CreateDirectory(directory);
                string copy = Path.Combine(directory, Path.GetFileName(path));
                File.Copy(path, copy);
                PathOfFileToEdit = path = copy;
            }
            PathOfFileToEdit = DxfToEditInCad = path;
            CorrectionGeometry = geometry;
            IsEditShape = true;
            NestingType = CommonEnums.NestingAlgorithm.IsEditShape;
            Finish();
        }

        private void RemoveTemporaryFiles(List<NestingShape> list_2)
        {
            if (list_2.IsNullOrEmpty())
            {
                return;
            }
            list_2.Reverse();
            foreach (NestingShape item in list_2)
            {
                if (File.Exists(item.ShapeFilePath))
                {
                    string? directoryName = Path.GetDirectoryName(item.ShapeFilePath);
                    wPFExplorerTree1.SetSelectedFilePath(directoryName!);
                    break;
                }
            }
        }

        private void ScrollToLastRow()
        {
            if (observableCollection_0.Count > 0)
            {
                dgvShapeDetails.ScrollIntoView(observableCollection_0[^1], null);
                dgvShapeDetails.UpdateLayout();
            }
        }

        private CAMShapeTool OpenShapeFileOrNull(string string_3, out List<IDrawObject> list_2, bool bool_9 = false)
        {
            List<IDrawObject>? list_3 = null;
            Dispatcher.UIThread.Invoke(() =>
            {
                list_3 = StaticCanvas.OpenFile(string_3);
            });
            if (list_3 == null)
            {
                list_2 = list_3!;
                return null!;
            }
            list_3 = [.. list_3.FilterIdrawObjectsForInsertTool().Where(shape => shape.ObjectType is not
                (CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension))];
            list_3 = RemoveTinyObjects(ShapeHelper.ConvertSplinesToPolylines(list_3, CurrentConfiguration.MeasurementUnit));
            list_3 = CorrectContourCommand.CorrectShapesForCam(list_3);
            list_3 = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list_3, bool0: false);
            list_2 = list_3;
            CAMShapeTool cAMShapeTool = new(list_3, bool_9)
            {
                Data = string_3
            };
            CAMShapeTool cAMShapeTool2 = cAMShapeTool;
            if (cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                double toleranceValue = CurrentConfiguration.ToleranceValue;
                double num = 0.1 * CommonConstants.MMScan;
                if (toleranceValue > num)
                {
                    CAMShapeTool cAMShapeTool3 = new(cAMShapeTool2.GetDrawingObjects(), num, bool0: true)
                    {
                        Data = cAMShapeTool2.Data,
                        DrawingFillColor = cAMShapeTool2.DrawingFillColor
                    };
                    CAMShapeTool cAMShapeTool4 = cAMShapeTool3;
                    if (cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer == null)
                    {
                        list_3 = CorrectCloseShapes(cAMShapeTool2.GetDrawingObjects());
                        CAMShapeTool cAMShapeTool5 = new(list_3, toleranceValue, bool_9)
                        {
                            Data = string_3
                        };
                        return cAMShapeTool5;
                    }
                }
                return cAMShapeTool2;
            }
            return cAMShapeTool2!;
        }

        private CAMShapeTool ReadShapeFile(string string_3, out List<IDrawObject> list_2, bool bool_9 = false)
        {
            List<IDrawObject>? list_3 = null;
            Dispatcher.UIThread.Invoke(() =>
            {
                list_3 = StaticCanvas.OpenFile(string_3);
            });
            return BuildShapesFromObjects(string_3, list_3!, out list_2, bool_9);
        }

        private CAMShapeTool BuildShapesFromObjects(string string_3, List<IDrawObject> list_2, out List<IDrawObject> list_3, bool bool_9 = false, CAMShapeToolOptions? camshapeToolOptions_0 = null)
        {
            if (list_2.IsNullOrEmpty())
            {
                list_3 = list_2;
                return null!;
            }
            list_2 = [.. list_2.FilterIdrawObjectsForInsertTool().Where(shape => shape.ObjectType is not
                (CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension))];
            list_2 = RemoveTinyObjects(ShapeHelper.ConvertSplinesToPolylines(list_2, CurrentConfiguration.MeasurementUnit));
            list_2 = CorrectContourCommand.CorrectShapesForCam(list_2);
            list_2 = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list_2, bool0: false);
            list_3 = list_2;
            CAMShapeTool cAMShapeTool = new(list_2, bool_9, camshapeToolOptions_0)
            {
                Data = string_3
            };
            CAMShapeTool cAMShapeTool2 = cAMShapeTool;
            if (cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                List<IDrawObject> drawingObjects = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                if (ShapeHelper.GetDirection(drawingObjects) == CommonEnums.EArc3PDirection.kCCW)
                {
                    ShapeHelper.ReverseShapes(ref drawingObjects);
                }
            }
            return cAMShapeTool2!;
        }

        private List<CAMShapeTool> BuildShapeFiles(string string_3, List<IDrawObject> list_2)
        {
            List<IDrawObject> list_3 = [];
            List<CAMShapeTool> list = ExtractClosedShapes(list_2, out list_3);
            DXFImportExportExtended dXFImportExportExtended = new();
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_3);
            string uIMessage = CommonFunction.GetUIMessage("CCA_FILE_EXT");
            string uIMessage2 = CommonFunction.GetUIMessage("DXF_FILE_EXT");
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool camshapeTool_ = list[i];
                string string_4 = ApplicationExtensions.GetUniqueTmpStandardPartFileNameWithPrefix(fileNameWithoutExtension).Replace(uIMessage, uIMessage2, StringComparison.Ordinal);
                bool flag = observableCollection_0.Any(addPartDataGrid_0 => string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_4), StringComparison.Ordinal));
                while (flag)
                {
                    string_4 = ApplicationExtensions.GetUniqueTmpStandardPartFileNameWithPrefix(fileNameWithoutExtension).Replace(uIMessage, uIMessage2, StringComparison.Ordinal);
                    flag = observableCollection_0.Any(addPartDataGrid_0 => string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_4), StringComparison.Ordinal));
                }
                if (list.Count == 1)
                {
                    string fileName = Path.GetFileName(string_3);
                    string_4 = Path.Combine(Path.GetDirectoryName(string_4)!, fileName);
                }
                camshapeTool_ = ReduceNodes(camshapeTool_);
                List<IDrawObject> drawingObjects = camshapeTool_.GetDrawingObjects();
                _ = dXFImportExportExtended.Save(drawingObjects, string_4);
                camshapeTool_.Data = string_4;
                list[i] = camshapeTool_;
            }
            return list;
        }

        private static List<IDrawObject> RemoveTinyObjects(List<IDrawObject> list_2)
        {
            if (list_2.IsNullOrEmpty())
            {
                return list_2;
            }
            int count = list_2.Count;
            IDrawObject[] idrawObject_0 = new IDrawObject[count];
            _ = Parallel.For(0, count, int_0 =>
            {
                IDrawObject drawObject = list_2[int_0];
                if (drawObject.ObjectType == CommonEnums.EShape.Point)
                {
                    if (drawObject.OperationMode.Mode is CommonEnums.EOperationMode.Marking or CommonEnums.EOperationMode.OpenShape)
                    {
                        idrawObject_0[int_0] = drawObject;
                    }
                }
                else
                {
                    double num = Math.Round(Utils.CalculatePerimeter(drawObject), 4);
                    if (num != 0.0)
                    {
                        idrawObject_0[int_0] = drawObject;
                    }
                }
            });
            return [.. idrawObject_0.Where(shape => shape != null)];
        }

        private static List<CloseShapeTool> RemoveEmptyContours(List<CloseShapeTool> list_2)
        {
            _ = list_2.RemoveAll(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum(idrawObject_0 => Utils.CalculatePerimeter(idrawObject_0)).EqualsInPrecision(0.0, 0.0001));
            if (list_2.IsNullOrEmpty())
            {
                return list_2;
            }
            _ = list_2.Count;
            List<CloseShapeTool> list = [];
            foreach (CloseShapeTool item in list_2)
            {
                List<IDrawObject> list_3 = item.CloseShapeParam.DrawingObjects;
                if (!list_3.IsNullOrEmpty())
                {
                    int count = list_3.Count;
                    double[] double_0 = new double[count];
                    _ = Parallel.For(0, count, int_0 =>
                    {
                        double_0[int_0] = Utils.CalculatePerimeter(list_3[int_0]);
                    });
                    double double_1 = double_0.Sum();
                    if (!double_1.EqualsInPrecision(0.0, 0.0001))
                    {
                        list.Add(item);
                    }
                }
            }
            return list;
        }

        private static List<IDrawObject> CorrectCloseShapes(List<IDrawObject> list_2)
        {
            List<IDrawObject>? list = ErrorDisplayCommand.CorrectObjectsForCloseshape(list_2, 0.001);
            return list != null && list.Count > 0 ? list : list_2;
        }

        private async Task ShowShapeError(string path, List<IDrawObject>? geometry = null)
        {
            if (FormClosed)
            {
                return;
            }

            CamShapeError content = new();
            if (PresentShapeError != null)
            {
                await PresentShapeError(content).ConfigureAwait(true);
            }
            else if (OwnerWindow is { } owner)
            {
                FrmCAMShapeErrorDialog dialog = new(content);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
            }
            if (content.EditInCad)
            {
                EditPartInCad(path, geometry);
            }
        }

        private static void FocusControl(Control control)
        {
            _ = (control?.Focus());
        }

        private void SetBusy(bool busy)
        {
            busyIndicator.IsVisible = busy;
            partWorkspace.IsEnabled = !busy;
        }

        private static bool AllShapeFilesExist(List<NestingShape> list_2)
        {
            return list_2 != null && list_2.Count != 0 && list_2.All(nestingShape_0 => File.Exists(nestingShape_0.ShapeFilePath));
        }

        private void ReleaseView()
        {
            if (IsEditShape || viewDisposed)
            {
                return;
            }

            viewDisposed = true;
            TargetCanvas = null;
            wPFExplorerTree1.CancelRequested -= Cancel;
            wPFExplorerTree1.FileExplorer.OnFileDoubleClick -= AddSelectedFile;
            wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected -= AddSelectedFiles;
            wPFExplorerTree1.SelectedItemChanged -= RefreshFileList;
            wPFExplorerTree1.Dispose();
            dgvShapeDetails.ItemsSource = null;
            grdMain.Children.Clear();
        }

        public void Dispose()
        {
            Dispatcher.UIThread.Invoke(DisposeOnUIThread);
        }

        public void DisposeOnUIThread()
        {
            IsEditShape = false;
            ReleaseView();
            if (observableCollection_0 != null)
            {
                foreach (AddPartDataGrid item in observableCollection_0)
                {
                    item?.Dispose();
                }
            }
            observableCollection_0 = null!;
            NestingShapeGroupList = null!;
            LstCAMShapes = null!;
            list_1 = null!;
        }

        private void OpenNestFileButton_Click(object? sender, RoutedEventArgs e)
        {
            NestingType = CommonEnums.NestingAlgorithm.OpenNestFile;
            Finish();
        }

        private void CancelDxfImport()
        {
            dxfImportCancellation?.Cancel();
        }
    }
}
