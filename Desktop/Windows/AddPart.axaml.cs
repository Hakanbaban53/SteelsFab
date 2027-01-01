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
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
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
        private int number;

        private ObservableCollection<AddPartDataGrid> addPartDataGrids = [];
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

        private readonly string busyMessage = null!;
        public bool IsEditShape;

        public List<CAMShapeTool> LstCAMShapes = [];

        public string PathOfFileToEdit = string.Empty;

        public CommonEnums.NestingAlgorithm NestingType = CommonEnums.NestingAlgorithm.BestFitAutoNesting;

        private List<IPartInfo> partInfos = [];

        public string DxfToEditInCad = string.Empty;
        private Configuration configuration = null!;

        internal Configuration? JobSettings { get; init; }
        internal StockSheetInfo? JobStock { get; init; }

        public List<NestingShapeGroup> NestingShapeGroupList { get; private set; } = [];

        private CommonCanvas? TargetCanvas { get; set; }

        private Configuration CurrentConfiguration
        {
            get => JobSettings ?? configuration;
            set => configuration = value;
        }

        private bool FormClosed { get; set; }

        public bool IsAddPart { get; set; }

        public List<AddPartDataGrid> SelectedShapes => [.. addPartDataGrids.OrderByDescending(addPartDataGrid => addPartDataGrid.Width * addPartDataGrid.Height)];

        // The grid finds these properties by name to edit and sort. Native AOT removes them unless they are listed here.
        [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(AddPartDataGrid))]
        [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ExtraInfo))]
        public AddPart()
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "addpart");
            Resources["Delete"] = LocalizedText.GetRequired("Wpf.mainwindow.LPB_DeleteShape");
            Resources["Edit"] = LocalizedText.GetRequired("Wpf.ucpartinfo.Edit");
            dgvShapeDetails.ItemsSource = partCardList.ItemsSource = addPartDataGrids;
            addPartDataGrids.CollectionChanged += (_, _) => ShowNextStep();
            emptyParts.Text = LocalizedText.GetRequired("Cam.AddPartsFirst");
            ShowNextStep();
            string[] headers = ["ShapeName", "Quantity", "Length", "Width", "Note", "Note1"];
            for (int i = 0; i < headers.Length; i++)
            {
                dgvShapeDetails.Columns[i + 1].Header = Resources[headers[i]];
            }

            AddHandler(KeyDownEvent, OnPartWindowKeyDown, RoutingStrategies.Tunnel);
            dgvShapeDetails.AddHandler(KeyDownEvent, ShapeDetailsGrid_PreviewKeyDown, RoutingStrategies.Tunnel);
            dgvShapeDetails.AddHandler(PointerPressedEvent, ShapeDetailsGrid_PreviewMouseRightButtonDown, RoutingStrategies.Tunnel);
            wPFExplorerTree1.CancelRequested += Cancel;
            wPFExplorerTree1.SelectedItemChanged += RefreshFileList;
            wPFExplorerTree1.FileExplorer.OnFileDoubleClick += AddSelectedFile;
            wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected += AddSelectedFiles;
            CurrentConfiguration = Configuration.GetConfiguration();
            txtPartTolerance.Text = CurrentConfiguration.ToleranceValue.ToString(CultureInfo.CurrentCulture);
            busyMessage = LocalizedText.Get("Common.PleaseWait")!;
        }

        public AddPart(CommonCanvas commonCanvas, List<IPartInfo> otherPartInfos)
            : this()
        {
            partInfos = otherPartInfos;
            TargetCanvas = commonCanvas;
        }

        /// <summary>Without parts the main action is to browse for them, with parts it is to nest them.</summary>
        private void ShowNextStep()
        {
            bool hasParts = addPartDataGrids.Count > 0;
            bool touch = Classes.Contains("touch");
            emptyParts.IsVisible = !hasParts;
            dgvShapeDetails.IsVisible = hasParts && !touch;
            partCards.IsVisible = hasParts && touch;
            if (touch)
            {
                // A nest file replaces the parts, so it is offered only before there are any.
                Classes.Set("empty", !hasParts);
                btnOpenNestFile.IsVisible = !hasParts && !IsAddPart;
                btnManualNesting.IsVisible = btnQuickNesting.IsVisible = hasParts;
                ArrangeTouchSources(Bounds.Width);
            }

            btnQuickNesting.IsEnabled = btnManualNesting.IsEnabled = hasParts;
            btnQuickNesting.Classes.Set("primary", hasParts);
            btnBrowseFiles.Classes.Set("primary", !hasParts);
        }

        /// <summary>The ways to add parts stand below each other in the empty list, and side by side above the cards.</summary>
        private void ArrangeTouchSources(double width)
        {
            if (width <= 0)
            {
                return;
            }

            bool empty = addPartDataGrids.Count == 0;
            double whole = empty ? Math.Min(width - 60, 320) : width - 26;
            btnBrowseFiles.Width = empty ? whole : Math.Floor(whole * 0.4);
            btnAddStandardShape.Width = empty ? whole : Math.Floor(whole * 0.6);
            btnOpenNestFile.Width = whole;
        }

        [Obsolete]
        public AddPart(List<IPartInfo> otherPartInfos, List<AddPartDataGrid> otherAddPartDataGrids, string text, bool flag)
            : this()
        {
            partInfos = otherPartInfos;
            partInfos ??= [];
            if (otherAddPartDataGrids != null && otherAddPartDataGrids.Count > 0)
            {
                otherAddPartDataGrids.ForEach(addPartDataGrids.Add);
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
            ShowNextStep();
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

            MessageBoxWindow dialog = new(message, title, buttons, icon);
            DialogHelper.FitToWorkingArea(owner, dialog);
            await dialog.ShowDialog(owner).ConfigureAwait(true);
            return dialog.Outcome;
        }

        private Task<bool> PrepareNesting(bool automatic)
        {
            Configuration settings = CurrentConfiguration;
            double distanceBetweenShapes = settings.DistanceBetweenShapes;
            double cuttingOffset = settings.CuttingOffset;
            double value = settings.SheetHeight - settings.SheetTopMargin - settings.SheetBottomMargin - cuttingOffset;
            double usableWidth = settings.SheetWidth - settings.SheetLeftMargin - settings.SheetRightMargin - cuttingOffset;
            AddPartDataGrid[] parts = [.. addPartDataGrids];
            return Task.Run(() =>
            {
                NestingShapeGroupList.Clear();
                foreach (AddPartDataGrid addPartDataGrid in parts)
                {
                    if (addPartDataGrid == null)
                    {
                        return false;
                    }
                    CAMShapeTool cAMShapeTool = (CAMShapeTool)addPartDataGrid.DrawingShapes.First();
                    if (cAMShapeTool.BoundingBox.Width <= CommonConstants.MMScan || !(cAMShapeTool.BoundingBox.Height > CommonConstants.MMScan))
                    {
                        return false;
                    }
                    cAMShapeTool = NestingHelper.GetBestRotation(cAMShapeTool);
                    cAMShapeTool.Data = addPartDataGrid.FilePath;
                    cAMShapeTool.Rotation = 1;
                    if (addPartDataGrid.OffsetDrawingShapes.IsNullOrEmpty())
                    {
                        CAMShapeTool? camShapeTool = ShapeOffsetHelper.OffsetCamShape(cuttingOffset / 2.0, (CAMShapeTool)cAMShapeTool.Clone());
                        if (camShapeTool != null)
                        {
                            addPartDataGrid.OffsetDrawingShapes.Add(camShapeTool);
                        }
                        else
                        {
                            addPartDataGrid.OffsetDrawingShapes.Add((CAMShapeTool)cAMShapeTool.Clone());
                        }
                    }
                    else
                    {
                        CAMShapeTool otherCamShapeTool = (CAMShapeTool)addPartDataGrid.OffsetDrawingShapes.First();
                        otherCamShapeTool.RotateShape(cAMShapeTool.RotationAngleAdjusted, otherCamShapeTool.BoundingBoxCenter);
                        otherCamShapeTool.Rotation = 1;
                        otherCamShapeTool.RotationAngle = 0.0;
                        otherCamShapeTool.RotationAngleAdjusted = cAMShapeTool.RotationAngleAdjusted;
                        otherCamShapeTool.UpdateMeasurements();
                        cAMShapeTool = otherCamShapeTool;
                    }
                    BevelShapeHelper.ApplyBevelForPipeMode(cAMShapeTool, (TargetCanvas as CamCanvas)!);
                    NestingHelper.AddRotationsToRealShapes(cAMShapeTool);
                    if (automatic)
                    {
                        NestingShapeGroup item = new(cAMShapeTool, addPartDataGrid.Quantity);
                        NestingShapeGroupList.Add(item);
                    }
                    else
                    {
                        NestingShapeGroup shapeGroup = new([cAMShapeTool]);
                        NestingShapeGroupList.Add(shapeGroup);
                    }
                }
                return parts.Length > 0;
            });
        }

        private void PartWindow_SizeChanged(object? sender, SizeChangedEventArgs e)
        {
            if (Classes.Contains("touch"))
            {
                ArrangeTouchSources(e.NewSize.Width);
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
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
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
                number++;
                if (e.Source != btnQuickNesting && number > 1)
                {
                    FocusControl(btnQuickNesting);
                }
            }
            else
            {
                number = 0;
            }
        }

        private void RefreshFileList(object? sender = null, EventArgs? e = null)
        {
            if (!FormClosed)
            {
                string filter = string.Join("|", SupportedPartFileTypes().Select(FileManager.GetSearchPattern));
                wPFExplorerTree1.FileExplorer.BindFiles(wPFExplorerTree1.SelectedImagePath, filter);
            }
        }

        internal static CommonEnums.FileExtension[] SupportedPartFileTypes()
        {
            return [CommonEnums.FileExtension.DXF];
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

            if (addPartDataGrids.Count == 0)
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

        private void DeletePartCard_Click(object? sender, RoutedEventArgs e)
        {
            DeletePart((AddPartDataGrid)((Control)sender!).DataContext!);
        }

        private void DeletePartMenuItem_Click(object? sender, RoutedEventArgs e)
        {
            if (!FormClosed && dgvShapeDetails.CommitEdit() && (contextPart ?? dgvShapeDetails.SelectedItem as AddPartDataGrid) is { } part)
            {
                DeletePart(part);
                contextPart = null;
            }
        }

        private void DeletePart(AddPartDataGrid part)
        {
            if (addPartDataGrids.Remove(part) && transferredFiles.Remove(part.FilePath))
            {
                Directory.Delete(Path.GetDirectoryName(part.FilePath)!, recursive: true);
            }
        }

        private void UseQuantityForAll_Click(object? sender, RoutedEventArgs e)
        {
            SetQuantityOfAll(((AddPartDataGrid)((Control)sender!).DataContext!).Quantity);
        }

        private void SetQuantityOfAll(int quantity)
        {
            foreach (AddPartDataGrid item in addPartDataGrids)
            {
                item.Quantity = quantity;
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

            SetQuantityOfAll(part.Quantity);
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
            if (index >= 0 && index < addPartDataGrids.Count)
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
                if (selection.Count == addPartDataGrids.Count)
                {
                    selection.Clear();
                }
                else
                {
                    foreach (AddPartDataGrid item in addPartDataGrids.Where(item => !selection.Contains(item)))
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

        private static void ShowSelectedPartPreview(AddPartDataGrid addPartDataGrid)
        {
            if (ApplicationInfo.IsPipeCAM())
            {
                _ = (addPartDataGrid?.DrawingShapes.FirstOrDefault());
            }
        }

        private void ShowBusy()
        {
            SetBusy(true);
            busyTitle.Text = busyMessage;
        }

        private async Task<bool> PrepareAutomaticParts()
        {
            try
            {
                List<CAMShapeTool> list = [];
                Dictionary<string, int> dictionary = [];
                List<NestingShape> lastNestingShapes = [];
                int otherIndex = 0;
                while (true)
                {
                    if (otherIndex < addPartDataGrids.Count)
                    {
                        NestingShapeGroup nestingShapeGroup = NestingShapeGroupList.First(otherNestingShapeGroup => Equals(otherNestingShapeGroup.Shapes[0].Data, addPartDataGrids[otherIndex].FilePath));
                        string? text = nestingShapeGroup.Shapes[0].Data!.ToString();
                        string shapeName = addPartDataGrids[otherIndex].ShapeName;
                        if (File.Exists(text))
                        {
                            CAMShapeTool? cAMShapeTool = nestingShapeGroup.Shapes[0].Clone() as CAMShapeTool;
                            if (cAMShapeTool!.CAMShapeParam.ClosedShapeOuterLayer == null)
                            {
                                break;
                            }
                            cAMShapeTool.Data = text;
                            cAMShapeTool.ShapeName = shapeName;
                            cAMShapeTool.DrawingFillColor = addPartDataGrids[otherIndex].DrawingFillColor;
                            cAMShapeTool.RotateShape(0.0 - cAMShapeTool.RotationAngle, cAMShapeTool.CenterOfGravityPoint);
                            cAMShapeTool.Rotation = 1;
                            list.Add(cAMShapeTool);
                            int quantity = addPartDataGrids[otherIndex].Quantity;
                            dictionary[cAMShapeTool.Id] = quantity;
                            lastNestingShapes.Add(new NestingShape
                            {
                                ShapeName = shapeName,
                                ShapeFilePath = text,
                                Quantity = quantity,
                                Notes = addPartDataGrids[otherIndex].Notes
                            });
                            otherIndex++;
                            continue;
                        }
                        _ = await ShowMessage(CommonFunction.GetUIMessage("FILE_NOT_FOUND"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
                        return false;
                    }
                    IOrderedEnumerable<CAMShapeTool> orderedEnumerable = list.OrderByDescending(camShape => camShape.BoundingArea);
                    LstCAMShapes.Clear();
                    foreach (CAMShapeTool item in orderedEnumerable)
                    {
                        int num = dictionary[item.Id];
                        CAMShapeTool camShapeTool = item;
                        for (int index = 0; index < num; index++)
                        {
                            CAMShapeTool otherCamShapeTool = (CAMShapeTool)camShapeTool.Clone();
                            otherCamShapeTool.Id = camShapeTool.Id;
                            LstCAMShapes.Add(otherCamShapeTool);
                        }
                    }
                    Configuration settings = CurrentConfiguration;
                    settings.LastNestingShapes = lastNestingShapes;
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
                List<NestingShape> previousShapes = [];
                List<NestingShape>? lastNestingShapes = CurrentConfiguration.LastNestingShapes;
                if (lastNestingShapes != null && lastNestingShapes.Count > 0)
                {
                    previousShapes = lastNestingShapes;
                }
                int num = 0;
                while (true)
                {
                    if (num < addPartDataGrids.Count)
                    {
                        string filePath = addPartDataGrids[num].FilePath;
                        string shapeName = addPartDataGrids[num].ShapeName;
                        if (File.Exists(filePath))
                        {
                            CAMShapeTool? cAMShapeTool = addPartDataGrids[num].DrawingShapes.First() as CAMShapeTool;
                            if (cAMShapeTool!.CAMShapeParam.ClosedShapeOuterLayer == null)
                            {
                                break;
                            }
                            cAMShapeTool.DrawingFillColor = addPartDataGrids[num].DrawingFillColor;
                            cAMShapeTool.Data = filePath;
                            cAMShapeTool.ShapeName = shapeName;
                            list.Add(cAMShapeTool);
                            int quantity = addPartDataGrids[num].Quantity;
                            dictionary[cAMShapeTool.Id] = quantity;
                            NestingShape? nestingShape = previousShapes.Find(otherNestingShape => otherNestingShape.ShapeFilePath == filePath);
                            if (nestingShape == null)
                            {
                                previousShapes.Add(new NestingShape
                                {
                                    ShapeName = shapeName,
                                    ShapeFilePath = filePath,
                                    Quantity = quantity,
                                    Notes = addPartDataGrids[num].Notes
                                });
                            }
                            else
                            {
                                previousShapes.Find(secondNestingShape => secondNestingShape.ShapeFilePath == filePath)!.Quantity += quantity;
                            }
                            num++;
                            continue;
                        }
                        _ = await ShowMessage(CommonFunction.GetUIMessage("FILE_NOT_FOUND"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
                        return false;
                    }
                    IOrderedEnumerable<CAMShapeTool> orderedEnumerable = list.OrderByDescending(camShape => camShape.CurrentLocation, new RectangleAreaComparer());
                    LstCAMShapes.Clear();
                    foreach (CAMShapeTool item in orderedEnumerable)
                    {
                        int partQuantity = dictionary[item.Id];
                        for (int index = 0; index < partQuantity; index++)
                        {
                            CAMShapeTool camShapeTool = (CAMShapeTool)item.Clone();
                            camShapeTool.Id = item.Id;
                            LstCAMShapes.Add(camShapeTool);
                        }
                    }
                    Configuration settings = CurrentConfiguration;
                    settings.LastNestingShapes = previousShapes;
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
            List<NestingShape>? parts = CurrentConfiguration.LastNestingShapes?.ToList();
            btnOpenNestFile.IsVisible = false;
            wPFExplorerTree1.SetSelectedFilePath(CurrentConfiguration.OpenFileDialogFolderPath);
            // The browser may have started in this folder, before this window listened for a change.
            RefreshFileList();
            if (IsAddPart)
            {
                return;
            }
            btnOpenNestFile.IsVisible = !Classes.Contains("touch") || addPartDataGrids.Count == 0;
            if (AllShapeFilesExist(parts!))
            {
                RemoveTemporaryFiles(parts!);
                if (await ShowMessage(CommonFunction.GetUIMessage("LoadPrevioiusNestingShapes"), CommonFunction.GetUIMessage("Loading"), MessageBoxButtons.YesNo, MessageBoxIcon.Question).ConfigureAwait(true) == MessageBoxResult.Yes)
                {
                    CreateTemporaryCopies(ref parts!);
                    await RunOperation(() => RestoreParts(parts)).ConfigureAwait(true);
                }
                else
                {
                    wPFExplorerTree1.SetSelectedFilePath(CurrentConfiguration.OpenFileDialogFolderPath);
                }
            }
        }

        private static void CreateTemporaryCopies(ref List<NestingShape> nestingShapes)
        {
            string instanceBaseDirectoryPath = ApplicationPaths.InstanceDirectory;
            if (string.IsNullOrEmpty(instanceBaseDirectoryPath))
            {
                return;
            }
            string value = Path.GetFileName(instanceBaseDirectoryPath);
            string tmpStandardPartDirectory = ApplicationPaths.TempStandardPartsDirectory;
            List<int> list = [];
            foreach (NestingShape item in nestingShapes)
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

        private List<CAMShapeTool> ExtractClosedShapes(List<IDrawObject> processed, out List<IDrawObject> drawObjects)
        {
            drawObjects = [];
            processed.FilterShapes(out List<IDrawObject> list, out List<IDrawObject> otherDrawObjects, out List<IDrawObject> secondDrawObjects);
            List<CloseShapeTool>? closeShapes = ContourChainBuilder.GetCloseShapes(CurrentConfiguration.ToleranceValue, includeMarking: false, includeOpenShapes: false, list);
            if (closeShapes.IsNullOrEmpty())
            {
                return [];
            }
            closeShapes = RemoveEmptyContours(closeShapes);
            if (closeShapes.IsNullOrEmpty())
            {
                return [];
            }
            List<CloseShapeTool> openCloseShapes = OpenShapeHelper.GetOpenCloseShapes(secondDrawObjects);
            List<CloseShapeTool> markingCloseShapes = MarkingHelper.GetMarkingCloseShapes(otherDrawObjects);
            closeShapes.AddRange(openCloseShapes);
            closeShapes.AddRange(markingCloseShapes);
            List<CAMShapeTool> camShapeTools = [];
            List<CloseShapeTool> closeShapeTools = [.. closeShapes.OrderByDescending(contour => contour.BoundingArea)];
            int num;
            for (num = 0; num < closeShapeTools.Count; num++)
            {
                CloseShapeTool closeShapeTool = closeShapeTools[num];
                if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Circle && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.PolyLine && !closeShapeTool.CloseShapeParam.DrawingObjects[0].IsCloseShape)
                {
                    closeShapeTools.RemoveAt(num);
                    num--;
                }
                else
                {
                    List<CloseShapeTool> initialShapes = [closeShapeTool];
                    List<CloseShapeTool> containedShapes = initialShapes;
                    for (int index = num + 1; index < closeShapeTools.Count; index++)
                    {
                        CloseShapeTool otherCloseShapeTool = closeShapeTools[index];
                        if (closeShapeTool.CurrentLocation.IntersectsWith(otherCloseShapeTool.CurrentLocation) && (otherCloseShapeTool.OperationMode.Mode != CommonEnums.EOperationMode.Cutting || closeShapeTool.BoundingBox.Contains(otherCloseShapeTool.BoundingBox) || otherCloseShapeTool.BoundingBox.Contains(closeShapeTool.BoundingBox)))
                        {
                            containedShapes.Add(otherCloseShapeTool);
                            closeShapeTools.RemoveAt(index);
                            index--;
                        }
                    }
                    closeShapeTools.RemoveAt(num);
                    num--;
                    if (!containedShapes.IsNullOrEmpty())
                    {
                        containedShapes.FilterShapes(out closeShapes, out markingCloseShapes, out openCloseShapes);
                        List<CAMShapeTool> groupedShapes = GroupShapesByContainment(closeShapes);
                        if (groupedShapes.IsNullOrEmpty())
                        {
                            drawObjects.AddRange(closeShapes);
                        }
                        else
                        {
                            IOrderedEnumerable<CAMShapeTool> orderedEnumerable = groupedShapes.OrderBy(camShape => camShape.BoundingArea);
                            foreach (CAMShapeTool item in orderedEnumerable)
                            {
                                RectangleF boundingBox = item.BoundingBox;
                                for (int markingIndex = 0; markingIndex < markingCloseShapes.Count; markingIndex++)
                                {
                                    CloseShapeTool secondCloseShapeTool = markingCloseShapes[markingIndex];
                                    if (boundingBox.Contains(secondCloseShapeTool.BoundingBox))
                                    {
                                        markingCloseShapes.RemoveAt(markingIndex);
                                        markingIndex--;
                                        item.CAMShapeParam.MarkingShapes.Add(secondCloseShapeTool);
                                    }
                                }
                                for (int openIndex = 0; openIndex < openCloseShapes.Count; openIndex++)
                                {
                                    CloseShapeTool thirdCloseShapeTool = openCloseShapes[openIndex];
                                    if (boundingBox.Contains(thirdCloseShapeTool.BoundingBox))
                                    {
                                        openCloseShapes.RemoveAt(openIndex);
                                        openIndex--;
                                        item.CAMShapeParam.OpenShapes.Add(thirdCloseShapeTool);
                                    }
                                }
                                camShapeTools.Add(item);
                            }
                            if (!markingCloseShapes.IsNullOrEmpty())
                            {
                                camShapeTools.Last().CAMShapeParam.MarkingShapes.AddRange(markingCloseShapes);
                            }
                            if (!openCloseShapes.IsNullOrEmpty())
                            {
                                camShapeTools.Last().CAMShapeParam.OpenShapes.AddRange(openCloseShapes);
                            }
                        }
                    }
                }
            }
            return drawObjects.Count > 0 ? [] : camShapeTools;
        }

        private static List<CAMShapeTool> GroupShapesByContainment(List<CloseShapeTool> closeShapes)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return [];
            }
            List<List<CloseShapeTool>> list = [];
            List<CloseShapeTool> closeShapeTools = [.. closeShapes.OrderByDescending(contour => contour.BoundingBox.Area())];
            while (closeShapeTools.Count > 0)
            {
                CloseShapeTool closeShapeTool = closeShapeTools[0];
                List<CloseShapeTool> initialContours = [closeShapeTool];
                List<CloseShapeTool> containedContours = initialContours;
                List<CloseShapeTool> siblingContours = [];
                closeShapeTools.RemoveAt(0);
                for (int num = 0; num < closeShapeTools.Count; num++)
                {
                    CloseShapeTool otherCloseShapeTool = closeShapeTools[num];
                    if (!closeShapeTool.IsPointInside(otherCloseShapeTool.CloseShapeParam.Points[0]))
                    {
                        siblingContours.Add(otherCloseShapeTool);
                        continue;
                    }
                    containedContours.Add(otherCloseShapeTool);
                    closeShapeTools.RemoveAt(num);
                    int shapeIndex;
                    for (shapeIndex = 0; shapeIndex < closeShapeTools.Count; shapeIndex++)
                    {
                        CloseShapeTool secondCloseShapeTool = closeShapeTools[shapeIndex];
                        if (otherCloseShapeTool.IsPointInside(secondCloseShapeTool.CloseShapeParam.Points[0]))
                        {
                            siblingContours.Add(secondCloseShapeTool);
                        }
                        else
                        {
                            containedContours.Add(secondCloseShapeTool);
                        }
                        closeShapeTools.RemoveAt(shapeIndex);
                        shapeIndex--;
                    }
                    num--;
                }
                list.Add(containedContours);
                closeShapeTools = siblingContours;
            }
            List<CAMShapeTool> camShapeTools = [];
            foreach (List<CloseShapeTool> item in list)
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape([.. item.Where(otherContour => otherContour.OperationMode.Mode == CommonEnums.EOperationMode.Cutting).SelectMany(secondContour => secondContour.CloseShapeParam.DrawingObjects)]);
                if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    camShapeTools.Add(cAMShapeTool);
                    continue;
                }
                return [];
            }
            return camShapeTools;
        }

        private CAMShapeTool ReduceNodes(CAMShapeTool camShape)
        {
            double num = CurrentConfiguration.ToleranceValue;
            double maximumTolerance = 0.1 * CommonConstants.MMScan;
            if (num > maximumTolerance)
            {
                num = maximumTolerance;
            }
            List<IDrawObject> list = CorrectCloseShapes(camShape.GetDrawingObjects());
            CAMShapeTool cAMShapeTool = new(list, num, keepExisting: true)
            {
                Data = camShape.Data
            };
            CAMShapeTool camShapeTool = cAMShapeTool;
            return camShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null ? camShapeTool : camShape;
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
            List<IDrawObject> processed = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(flattened, convertFullEllipses: false);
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
                CAMShapeTool? offset = ShapeOffsetHelper.OffsetCamShape(HalfCuttingOffset(), (CAMShapeTool)part.Clone());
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
                excluded += expanded.Count - flattened.Count;
                int splines = reference.Count(ContainsSpline);
                string changes = string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("Cam.ImportChanges"), excluded, splines);
                foreach ((CAMShapeTool part, CAMShapeTool offset) in prepared)
                {
                    AddShapeRow(part, offset, 1, null!, sourcePath, excluded > 0 || splines > 0 ? changes : null);
                }

                transferredFiles.AddRange(paths);
                string summary = string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("Workspace.TransferSummary")!,
                    parts.Count, parts.Sum(part => part.CAMShapeParam.ClosedShapeInnerObjects.Count),
                    parts.Sum(part => part.CAMShapeParam.MarkingShapes.Count),
                    parts.Sum(part => part.CAMShapeParam.OpenShapes.Count)) + Environment.NewLine + changes;
                transferSummary.Text = sourcePath == null ? summary : Path.GetFileName(sourcePath) + Environment.NewLine + summary;
                // The cards carry this for each part.
                transferSummary.IsVisible = !Classes.Contains("touch");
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
            if (paths.Exists(FileManager.IsObsoleteDrawingPath))
            {
                _ = await ShowMessage(LocalizedText.GetRequired("Drawing.ObsoleteCadFormat"), Title,
                    MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(true);
                return;
            }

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

            if (addPartDataGrids.Any(part =>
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
                    CAMShapeTool shape = OpenShapeFileOrNull(path, out List<IDrawObject> objects, otherKeepExisting: true);
                    return (shape, objects);
                }
                CAMShapeToolOptions options = new();
                CAMShapeTool fromPreview = BuildShapesFromObjects(path, [.. preview], out List<IDrawObject> processed, keepExisting: true, options);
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
            DxfImportExport importer = new(CurrentConfiguration.MeasurementUnit)
            {
                CancellationToken = cancellation.Token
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

        private async Task ValidatePart(string pathOfFileToEdit, List<IDrawObject> objects, CAMShapeTool? camShape)
        {
            try
            {
                if (objects.IsNullOrEmpty())
                {
                    _ = await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), Title, MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(true);
                    return;
                }
                PathOfFileToEdit = pathOfFileToEdit;
                if (camShape != null && camShape.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    if (!(camShape.BoundingBox.Width < CommonConstants.MMScan) && camShape.BoundingBox.Height >= CommonConstants.MMScan)
                    {
                        if (IsLargeEnoughShape(camShape) || await ConfirmShortGeometry(camShape.Data!.ToString()!).ConfigureAwait(true))
                        {
                            await AddShape(camShape).ConfigureAwait(true);
                        }
                        return;
                    }
                    await AskToEditShortGeometry(pathOfFileToEdit).ConfigureAwait(true);
                    return;
                }
                if (camShape != null)
                {
                    List<CAMShapeTool> list = BuildShapeFiles(pathOfFileToEdit, objects);
                    if (list.Count > 0)
                    {
                        List<CAMShapeTool> camShapeTools = [];
                        foreach (CAMShapeTool item in list)
                        {
                            RectangleF boundingBox = item.BoundingBox;
                            if (!(boundingBox.Height < CommonConstants.MMScan) && !(boundingBox.Width < CommonConstants.MMScan))
                            {
                                camShapeTools.Add(item);
                            }
                        }
                        if (camShapeTools.IsNullOrEmpty())
                        {
                            await AskToEditShortGeometry(pathOfFileToEdit).ConfigureAwait(true);
                        }
                        else if (camShapeTools.Any(IsLargeEnoughShape) || await ConfirmShortGeometry(list.First().Data!.ToString()!).ConfigureAwait(true))
                        {
                            foreach (CAMShapeTool shape in list)
                            {
                                await AddShape(shape).ConfigureAwait(true);
                            }
                        }
                        return;
                    }
                }
                await ShowShapeError(pathOfFileToEdit).ConfigureAwait(true);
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
                    addPartDataGrids.Add(part);
                }

                ScrollToLastRow();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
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

        private static bool IsLargeFile(string path)
        {
            FileInfo fileInfo = new(path);
            return fileInfo.Length > 203776L;
        }

        private async Task<CAMShapeTool?> OffsetPart(CAMShapeTool shape)
        {
            CAMShapeTool? offset = ShapeOffsetHelper.OffsetCamShape(HalfCuttingOffset(), (CAMShapeTool)shape.Clone());
            if (offset == null)
            {
                _ = await ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("Offset_Failure_Warning"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
            }

            return offset;
        }

        private void AddShapeRow(CAMShapeTool part, CAMShapeTool offset, int quantity, ExtraInfo extraInfo,
            string? sourcePath = null, string? importChanges = null)
        {
            if (!FormClosed)
            {
                part.IsSelected = false;
                string? text = part.Data!.ToString();
                SizeF size = part.GetBoundingRectWOThreshold().Size;
                string? empty = ApplicationInfo.IsPipeCAM()
                    ? part.DrawingFillColor
                    : PartColor(text!);
                AddPartDataGrid addPartDataGrid = new()
                {
                    DrawingShapes = [part],
                    ShapeName = Path.GetFileNameWithoutExtension(text)!,
                    FilePath = text!,
                    SourceFilePath = sourcePath!,
                    ImportChanges = importChanges,
                    Quantity = quantity,
                    Height = size.Height.Round(2),
                    Width = size.Width.Round(2),
                    DrawingFillColor = empty!,
                    Notes = extraInfo ?? new ExtraInfo()
                };
                addPartDataGrid.OffsetDrawingShapes.Add(offset);
                part.DrawingFillColor = addPartDataGrid.DrawingFillColor;
                offset.DrawingFillColor = addPartDataGrid.DrawingFillColor;
                ShowSelectedPartPreview(addPartDataGrid);
                addPartDataGrids.Add(addPartDataGrid);
                ScrollToLastRow();
            }
        }

        private double HalfCuttingOffset()
        {
            return CurrentConfiguration.CuttingOffset / 2.0;
        }

        private string PartColor(string text)
        {
            if (partInfos.Count == 0)
            {
                return ShapeHelper.CreateRandomColor();
            }
            IPartInfo? partInfo = partInfos.FirstOrDefault(otherPartInfo => string.Equals(otherPartInfo.Data, text, StringComparison.Ordinal));
            return (partInfo == null ? ShapeHelper.CreateRandomColor() : partInfo.DrawingFillColor)!;
        }

        private bool IsLargeEnoughShape(CAMShapeTool part)
        {
            return HasMinimumPerimeters(part);
        }

        private static bool HasMinimumPerimeters(CAMShapeTool part)
        {
            return IsContourLargeEnough(part.CAMShapeParam.ClosedShapeOuterLayer!) && AreAllLargeEnough(part.CAMShapeParam.ClosedShapeInnerObjects) && AreAllLargeEnough(part.CAMShapeParam.OpenShapes) && AreAllLargeEnough(part.CAMShapeParam.MarkingShapes) && AreObjectsLargeEnough(part.CAMShapeParam.CommonCutObjects);
        }

        private static bool AreAllLargeEnough(List<CloseShapeTool> contours)
        {
            if (contours.IsNullOrEmpty())
            {
                return true;
            }
            foreach (CloseShapeTool item in contours)
            {
                if (!IsContourLargeEnough(item))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsContourLargeEnough(CloseShapeTool contour)
        {
            return AreObjectsLargeEnough(contour.CloseShapeParam.DrawingObjects);
        }

        private static bool AreObjectsLargeEnough(List<IDrawObject> drawObjects)
        {
            bool flag = true;
            if (drawObjects.IsNullOrEmpty())
            {
                return flag;
            }
            _ = Parallel.For(0, drawObjects.Count, (index, parallelLoopState) =>
            {
                IDrawObject drawObject = drawObjects[index];
                if (drawObject != null && !IsObjectLargeEnough(drawObject))
                {
                    flag = false;
                    parallelLoopState.Stop();
                }
            });
            return flag;
        }

        private static bool IsObjectLargeEnough(IDrawObject drawObject)
        {
            return drawObject.ObjectType == CommonEnums.EShape.PolyLine
                ? ArePolylineSegmentsLargeEnough((drawObject as PolyLineTool)!)
                : IsAboveMinimumLength(Math.Round(Utils.CalculatePerimeter(drawObject), 4));
        }

        private static bool ArePolylineSegmentsLargeEnough(PolyLineTool polyLineTool)
        {
            List<LineTool> list = PolylineHelper.DividePolyLineToLines(polyLineTool);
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

        private static bool IsAboveMinimumLength(double value)
        {
            return !(value < 0.01 * CommonConstants.MMScan);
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

        private void RemoveTemporaryFiles(List<NestingShape> nestingShapes)
        {
            if (nestingShapes.IsNullOrEmpty())
            {
                return;
            }
            nestingShapes.Reverse();
            foreach (NestingShape item in nestingShapes)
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
            if (addPartDataGrids.Count > 0)
            {
                dgvShapeDetails.ScrollIntoView(addPartDataGrids[^1], null);
                dgvShapeDetails.UpdateLayout();
                partCards.ScrollToEnd();
            }
        }

        private CAMShapeTool OpenShapeFileOrNull(string path, out List<IDrawObject> drawObjects, bool otherKeepExisting = false)
        {
            List<IDrawObject>? drawing = null;
            Dispatcher.UIThread.Invoke(() =>
            {
                drawing = StaticCanvas.OpenFile(path);
            });
            if (drawing == null)
            {
                drawObjects = drawing!;
                return null!;
            }
            drawing = [.. drawing.FilterIdrawObjectsForInsertTool().Where(shape => shape.ObjectType is not
                (CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension))];
            drawing = RemoveTinyObjects(ShapeHelper.ConvertSplinesToPolylines(drawing, CurrentConfiguration.MeasurementUnit));
            drawing = CorrectContourCommand.CorrectShapesForCam(drawing);
            drawing = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing, convertFullEllipses: false);
            drawObjects = drawing;
            CAMShapeTool cAMShapeTool = new(drawing, otherKeepExisting)
            {
                Data = path
            };
            CAMShapeTool camShapeTool = cAMShapeTool;
            if (camShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                double toleranceValue = CurrentConfiguration.ToleranceValue;
                double num = 0.1 * CommonConstants.MMScan;
                if (toleranceValue > num)
                {
                    CAMShapeTool otherCamShapeTool = new(camShapeTool.GetDrawingObjects(), num, keepExisting: true)
                    {
                        Data = camShapeTool.Data,
                        DrawingFillColor = camShapeTool.DrawingFillColor
                    };
                    CAMShapeTool secondCamShapeTool = otherCamShapeTool;
                    if (secondCamShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
                    {
                        drawing = CorrectCloseShapes(camShapeTool.GetDrawingObjects());
                        CAMShapeTool thirdCamShapeTool = new(drawing, toleranceValue, otherKeepExisting)
                        {
                            Data = path
                        };
                        return thirdCamShapeTool;
                    }
                }
                return camShapeTool;
            }
            return camShapeTool!;
        }

        private CAMShapeTool ReadShapeFile(string data, out List<IDrawObject> drawObjects, bool flag = false)
        {
            List<IDrawObject>? otherDrawObjects = null;
            Dispatcher.UIThread.Invoke(() =>
            {
                otherDrawObjects = StaticCanvas.OpenFile(data);
            });
            return BuildShapesFromObjects(data, otherDrawObjects!, out drawObjects, flag);
        }

        private CAMShapeTool BuildShapesFromObjects(string data, List<IDrawObject> drawing, out List<IDrawObject> drawObjects, bool keepExisting = false, CAMShapeToolOptions? camShapeToolOptions = null)
        {
            if (drawing.IsNullOrEmpty())
            {
                drawObjects = drawing;
                return null!;
            }
            drawing = [.. drawing.FilterIdrawObjectsForInsertTool().Where(shape => shape.ObjectType is not
                (CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension))];
            drawing = RemoveTinyObjects(ShapeHelper.ConvertSplinesToPolylines(drawing, CurrentConfiguration.MeasurementUnit));
            drawing = CorrectContourCommand.CorrectShapesForCam(drawing);
            drawing = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawing, convertFullEllipses: false);
            drawObjects = drawing;
            CAMShapeTool cAMShapeTool = new(drawing, keepExisting, camShapeToolOptions)
            {
                Data = data
            };
            CAMShapeTool camShapeTool = cAMShapeTool;
            if (camShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                List<IDrawObject> drawingObjects = camShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                if (ShapeHelper.GetDirection(drawingObjects) == CommonEnums.EArc3PDirection.kCCW)
                {
                    ShapeHelper.ReverseShapes(ref drawingObjects);
                }
            }
            return camShapeTool!;
        }

        private List<CAMShapeTool> BuildShapeFiles(string pathOfFileToEdit, List<IDrawObject> objects)
        {
            List<IDrawObject> drawObjects = [];
            List<CAMShapeTool> list = ExtractClosedShapes(objects, out drawObjects);
            DxfImportExport dXFImportExportExtended = new();
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(pathOfFileToEdit);
            string uIMessage = CommonFunction.GetUIMessage("CCA_FILE_EXT");
            string userMessage = CommonFunction.GetUIMessage("DXF_FILE_EXT");
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool camShape = list[i];
                string otherFileName = ApplicationExtensions.GetUniqueTmpStandardPartFileNameWithPrefix(fileNameWithoutExtension).Replace(uIMessage, userMessage, StringComparison.Ordinal);
                bool flag = addPartDataGrids.Any(addPartDataGrid => string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid.FilePath), Path.GetFileNameWithoutExtension(otherFileName), StringComparison.Ordinal));
                while (flag)
                {
                    otherFileName = ApplicationExtensions.GetUniqueTmpStandardPartFileNameWithPrefix(fileNameWithoutExtension).Replace(uIMessage, userMessage, StringComparison.Ordinal);
                    flag = addPartDataGrids.Any(otherAddPartDataGrid => string.Equals(Path.GetFileNameWithoutExtension(otherAddPartDataGrid.FilePath), Path.GetFileNameWithoutExtension(otherFileName), StringComparison.Ordinal));
                }
                if (list.Count == 1)
                {
                    string fileName = Path.GetFileName(pathOfFileToEdit);
                    otherFileName = Path.Combine(Path.GetDirectoryName(otherFileName)!, fileName);
                }
                camShape = ReduceNodes(camShape);
                List<IDrawObject> drawingObjects = camShape.GetDrawingObjects();
                _ = dXFImportExportExtended.Save(drawingObjects, otherFileName);
                camShape.Data = otherFileName;
                list[i] = camShape;
            }
            return list;
        }

        private static List<IDrawObject> RemoveTinyObjects(List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return drawObjects;
            }
            int count = drawObjects.Count;
            IDrawObject[] otherDrawObjects = new IDrawObject[count];
            _ = Parallel.For(0, count, index =>
            {
                IDrawObject drawObject = drawObjects[index];
                if (drawObject.ObjectType == CommonEnums.EShape.Point)
                {
                    if (drawObject.OperationMode.Mode is CommonEnums.EOperationMode.Marking or CommonEnums.EOperationMode.OpenShape)
                    {
                        otherDrawObjects[index] = drawObject;
                    }
                }
                else
                {
                    double num = Math.Round(Utils.CalculatePerimeter(drawObject), 4);
                    if (num != 0.0)
                    {
                        otherDrawObjects[index] = drawObject;
                    }
                }
            });
            return [.. otherDrawObjects.Where(shape => shape != null)];
        }

        private static List<CloseShapeTool> RemoveEmptyContours(List<CloseShapeTool> closeShapes)
        {
            _ = closeShapes.RemoveAll(contour => contour.CloseShapeParam.DrawingObjects.Sum(drawObject => Utils.CalculatePerimeter(drawObject)).EqualsInPrecision(0.0, 0.0001));
            if (closeShapes.IsNullOrEmpty())
            {
                return closeShapes;
            }
            _ = closeShapes.Count;
            List<CloseShapeTool> list = [];
            foreach (CloseShapeTool item in closeShapes)
            {
                List<IDrawObject> drawingObjects = item.CloseShapeParam.DrawingObjects;
                if (!drawingObjects.IsNullOrEmpty())
                {
                    int count = drawingObjects.Count;
                    double[] values = new double[count];
                    _ = Parallel.For(0, count, index =>
                    {
                        values[index] = Utils.CalculatePerimeter(drawingObjects[index]);
                    });
                    double value = values.Sum();
                    if (!value.EqualsInPrecision(0.0, 0.0001))
                    {
                        list.Add(item);
                    }
                }
            }
            return list;
        }

        private static List<IDrawObject> CorrectCloseShapes(List<IDrawObject> drawObjects)
        {
            List<IDrawObject>? list = ErrorDisplayCommand.CorrectObjectsForCloseshape(drawObjects, 0.001);
            return list != null && list.Count > 0 ? list : drawObjects;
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

        private static bool AllShapeFilesExist(List<NestingShape> nestingShapes)
        {
            return nestingShapes != null && nestingShapes.Count != 0 && nestingShapes.All(nestingShape => File.Exists(nestingShape.ShapeFilePath));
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
            dgvShapeDetails.ItemsSource = partCardList.ItemsSource = null;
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
            if (addPartDataGrids != null)
            {
                foreach (AddPartDataGrid item in addPartDataGrids)
                {
                    item?.Dispose();
                }
            }
            addPartDataGrids = null!;
            NestingShapeGroupList = null!;
            LstCAMShapes = null!;
            partInfos = null!;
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
