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
using SteelsCAM.Localization;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;
using SteelsCAM.Data;
using System.Collections;

namespace SteelsCAM.Desktop
{
    public partial class AddPart : UserControl
    {
        private bool bool_1;

        private int int_0;

        private ObservableCollection<AddPartDataGrid> observableCollection_0 = new();

        private List<NestingShapeGroup> list_0 = new();

        private AddPartDataGrid contextPart;

        private bool viewDisposed;
        private bool finishRequested;
        private TaskCompletionSource operation;
        private CancellationTokenSource dxfImportCancellation;

        internal event Action Finished;
        internal string Title => (string)Resources["AddCAMShapes"];
        internal bool CanDismiss => operation == null;
        internal Func<Task<List<string>>> PickPartFiles { get; set; }
        internal Func<StandardPartGallery, Task> PresentGallery { get; set; }
        internal Func<CamShapeError, Task> PresentShapeError { get; set; }
        internal Func<DialogMessage, string, Task> PresentDxfUnits { get; set; }
        internal List<IDrawObject> CorrectionGeometry { get; private set; }
        internal Func<string, string, MessageBoxButtons, MessageBoxIcon, Task<MessageBoxResult>> PresentMessage { get; set; }
        private Window OwnerWindow => TopLevel.GetTopLevel(this) as Window;

        private bool keepResults;

        private readonly string string_2;
        public bool IsEditShape;

        public List<CAMShapeTool> LstCAMShapes = new();

        public string PathOfFileToEdit = string.Empty;

        public CommonEnums.NestingAlgorithm NestingType = CommonEnums.NestingAlgorithm.BestFitAutoNesting;

        private List<IPartInfo> list_1 = new();

        public string DxfToEditInCad = string.Empty;
        [CompilerGenerated]
        private CommonCanvas wpfcommonCanvas_0;

        [CompilerGenerated]
        private Configuration configuration_0;

        [CompilerGenerated]
        private bool bool_8;

        internal Configuration JobSettings { get; init; }
        internal StockSheetInfo JobStock { get; init; }

        public List<NestingShapeGroup> lstNestingShapeGroup => list_0;

        private CommonCanvas _Canvas
        {
            [CompilerGenerated]
            get
            {
                return wpfcommonCanvas_0;
            }
            [CompilerGenerated]
            set
            {
                wpfcommonCanvas_0 = value;
            }
        }

        private Configuration CurrentConfiguration
        {
            [CompilerGenerated]
            get
            {
                return JobSettings ?? configuration_0;
            }
            [CompilerGenerated]
            set
            {
                configuration_0 = value;
            }
        }

        private bool FormClosed
        {
            [CompilerGenerated]
            get
            {
                return bool_8;
            }
            [CompilerGenerated]
            set
            {
                bool_8 = value;
            }
        }

        public bool IsAddPart
        {
            get
            {
                return bool_1;
            }
            set
            {
                bool_1 = value;
            }
        }

        public List<AddPartDataGrid> SelectedShapes => observableCollection_0.OrderByDescending((AddPartDataGrid addPartDataGrid_0) => addPartDataGrid_0.Width * addPartDataGrid_0.Height).ToList();

        public AddPart()
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "addpart");
            dgvShapeDetails.ItemsSource = observableCollection_0;
            string[] headers = new[] { "ShapeName", "Quantity", "Length", "Width", "Note", "Note1" };
            for (int i = 0; i < headers.Length; i++)
            {
                dgvShapeDetails.Columns[i + 1].Header = Resources[headers[i]];
            }

            AddHandler(KeyDownEvent, OnPartWindowKeyDown, RoutingStrategies.Tunnel);
            dgvShapeDetails.AddHandler(KeyDownEvent, dgvShapeDetails_PreviewKeyDown, RoutingStrategies.Tunnel);
            dgvShapeDetails.AddHandler(PointerPressedEvent, dgvShapeDetails_PreviewMouseRightButtonDown, RoutingStrategies.Tunnel);
            dgvShapeDetails.AddHandler(TappedEvent, EditTouchQuantity, handledEventsToo: true);
            wPFExplorerTree1.CancelRequested += Cancel;
            wPFExplorerTree1.SelectedItemChanged += method_4;
            wPFExplorerTree1.FileExplorer.OnFileDoubleClick += method_5;
            wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected += method_6;
            CurrentConfiguration = Configuration.GetConfiguration();
            txtPartTolerance.Text = CurrentConfiguration.ToleranceValue.ToString();
            string_2 = LocalizedText.Get("Common.PleaseWait");
        }

        public AddPart(CommonCanvas wpfcommonCanvas_1, List<IPartInfo> list_2)
            : this()
        {
            list_1 = list_2;
            _Canvas = wpfcommonCanvas_1;
        }

        [Obsolete]
        public AddPart(List<IPartInfo> list_2, List<AddPartDataGrid> list_3, string string_3, bool bool_9)
            : this()
        {
            list_1 = list_2;
            if (list_1 == null)
            {
                list_1 = new List<IPartInfo>();
            }
            if (list_3 != null && list_3.Count > 0)
            {
                list_3.ForEach((AddPartDataGrid addPartDataGrid_0) =>
                {
                    observableCollection_0.Add(addPartDataGrid_0);
                });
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
                await window.ShowDialog(owner);
            }
            finally
            {
                Finished -= window.Close;
                window.Content = null;
                await EndPresentation();
            }
        }

        internal void StartPresentation()
        {
            FormClosed = false;
            finishRequested = false;
            NestingType = CommonEnums.NestingAlgorithm.Cancel;
            if (JobSettings != null)
            {
                txtPartTolerance.Text = JobSettings.ToleranceValue.ToString();
            }
        }

        internal async Task EndPresentation()
        {
            FormClosed = true;
            dxfImportCancellation?.Cancel();
            if (operation != null)
            {
                await operation.Task;
            }

            if (IsEditShape)
            {
                return;
            }

            if (keepResults)
            {
                method_62();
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
            IInputElement focus = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();
            operation = completion;
            method_14();
            try
            {
                await action();
            }
            catch (Exception error)
            {
                ExceptionHelper.LogError(error);
                if (!FormClosed)
                {
                    await ShowMessage(error is InvalidDataException ? error.Message : CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"),
                        Title, MessageBoxButtons.Ok, MessageBoxIcon.Error);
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
                        focus?.Focus();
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
                return await PresentMessage(message, title, buttons, icon);
            }

            if (OwnerWindow is not { } owner)
            {
                return MessageBoxResult.Cancel;
            }

            FrmMessageBoxExtended dialog = new(message, title, buttons, icon);
            DialogHelper.FitToWorkingArea(owner, dialog);
            await dialog.ShowDialog(owner);
            return dialog.Outcome;
        }

        private Task<bool> PrepareNesting(bool automatic)
        {
            Configuration settings = CurrentConfiguration;
            double double_0 = settings.DistanceBetweenShapes;
            double double_1 = settings.CuttingOffset;
            double double_2 = settings.SheetHeight - settings.SheetTopMargin - settings.SheetBottomMargin - double_1;
            double double_3 = settings.SheetWidth - settings.SheetLeftMargin - settings.SheetRightMargin - double_1;
            AddPartDataGrid[] parts = observableCollection_0.ToArray();
            return Task.Run(() =>
            {
                list_0.Clear();
                foreach (AddPartDataGrid item3 in parts)
                {
                    if (item3 == null)
                    {
                        return false;
                    }
                    CAMShapeTool cAMShapeTool = item3.DrawingShapes.First() as CAMShapeTool;
                    if (cAMShapeTool.BoundingBox.Width <= CommonConstants.MMScan || !(cAMShapeTool.BoundingBox.Height > CommonConstants.MMScan))
                    {
                        return false;
                    }
                    cAMShapeTool = NestingHelper.GetBestRotation(cAMShapeTool);
                    cAMShapeTool.Data = item3.FilePath;
                    cAMShapeTool.Rotation = 1;
                    if (item3.OffsetDrawingShapes.IsNullOrEmpty())
                    {
                        CAMShapeTool cAMShapeTool2 = new ShapeHelperExtended().OffsetCamShape(double_1 / 2.0, cAMShapeTool.Clone() as CAMShapeTool);
                        if (cAMShapeTool2 != null)
                        {
                            item3.OffsetDrawingShapes.Add(cAMShapeTool2);
                        }
                        else
                        {
                            item3.OffsetDrawingShapes.Add(cAMShapeTool.Clone() as CAMShapeTool);
                        }
                    }
                    else
                    {
                        CAMShapeTool cAMShapeTool3 = item3.OffsetDrawingShapes.First() as CAMShapeTool;
                        cAMShapeTool3.RotateShape(cAMShapeTool.RotationAngleAdjusted, cAMShapeTool3.BoundingBoxCenter);
                        cAMShapeTool3.Rotation = 1;
                        cAMShapeTool3.RotationAngle = 0.0;
                        cAMShapeTool3.RotationAngleAdjusted = cAMShapeTool.RotationAngleAdjusted;
                        cAMShapeTool3.UpdateMeasurements();
                        cAMShapeTool = cAMShapeTool3;
                    }
                    BevelShapeHelper.ApplyBevelForPipeMode(cAMShapeTool, _Canvas as CamCanvas);
                    NestingHelper.AddRotationsToRealShapes(cAMShapeTool);
                    if (automatic)
                    {
                        NestingShapeGroup item = new(cAMShapeTool, item3.Quantity, double_0, new RectangleF(0.0, 0.0, double_3, double_2));
                        list_0.Add(item);
                    }
                    else
                    {
                        NestingShapeGroup item2 = new(new List<CAMShapeTool> { cAMShapeTool });
                        list_0.Add(item2);
                    }
                }
                return parts.Length > 0;
            });
        }

        private void PartWindow_SizeChanged(object sender, SizeChangedEventArgs e)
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

        private async void AddPart_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                smethod_6(btnQuickNesting);
                if (wPFExplorerTree1 != null)
                {
                    wPFExplorerTree1.SetSelectionMode(SelectionMode.Multiple);
                }
                if (correctedFiles is { } files)
                {
                    correctedFiles = null;
                    await AddFiles(files);
                }
                else if (transferredFiles.Count == 0)
                {
                    await LoadPreviousParts();
                }

                if (ApplicationInfo.IsPipeCAM() && IsAddPart)
                {
                    btnQuickNesting.IsVisible = false;
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private void OnPartWindowKeyDown(object sender, KeyEventArgs e)
        {
            if (FormClosed)
            {
                return;
            }
            switch (e.Key)
            {
                case Key.Escape:
                    Cancel();
                    e.Handled = true;
                    break;
                default:
                    int_0 = 0;
                    break;
                case Key.Enter:
                    if (txtPartTolerance.IsFocused)
                    {
                        e.Handled = true;
                        CurrentConfiguration.ToleranceValue = txtPartTolerance.Text.ConvertToDoubleSafe();
                        if (JobSettings == null)
                        {
                            Configuration.Save(CurrentConfiguration);
                            Configuration.ReadAndUpdateLastJobConfig();
                        }
                        btnOpenNestFile.Focus();
                    }
                    int_0++;
                    if (e.Source != btnQuickNesting && int_0 > 1)
                    {
                        smethod_6(btnQuickNesting);
                    }
                    break;
            }
        }

        private void method_4()
        {
            if (!FormClosed)
            {
                string filter = string.Join("|", SupportedPartFileTypes().Select(FileManager.GetSearchPattern));
                wPFExplorerTree1.FileExplorer.BindFiles(wPFExplorerTree1.SelectedImagePath, filter);
            }
        }

        internal static CommonEnums.FileExtension[] SupportedPartFileTypes() =>
            ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam
                ? new[] { CommonEnums.FileExtension.DXF, CommonEnums.FileExtension.PIPE }
                : new[] { CommonEnums.FileExtension.DXF };

        private async void method_5() => await AddFiles(wPFExplorerTree1.FileExplorer.SelectedFilePaths);

        private async void method_6() => await AddFiles(wPFExplorerTree1.FileExplorer.SelectedFilePaths);

        private async void btnManualNesting_Click(object sender, RoutedEventArgs e) => await SubmitNesting(automatic: false);

        private async void btnQuickNesting_Click(object sender, RoutedEventArgs e) => await SubmitNesting(automatic: true);

        private void btnCancel_Click(object sender, RoutedEventArgs e) => Cancel();

        private async Task SubmitNesting(bool automatic)
        {
            if (FormClosed || !CanDismiss || !dgvShapeDetails.CommitEdit())
            {
                return;
            }

            if (observableCollection_0.Count == 0)
            {
                string message = CommonFunction.GetUIMessage("ADD_FILE");
                await ShowMessage(message, message, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                return;
            }

            await RunOperation(async () =>
            {
                if (!await PrepareNesting(automatic) || FormClosed)
                {
                    return;
                }

                bool added = await (automatic || !IsAddPart ? PrepareAutomaticParts() : PrepareManualParts());
                if (!added || FormClosed)
                {
                    return;
                }

                NestingType = automatic ? CommonEnums.NestingAlgorithm.QuickFitAutoNesting : CommonEnums.NestingAlgorithm.ManualNesting;
                keepResults = true;
                Finish();
            });
        }

        private async void btnAddShapesFromGallery_Click(object sender, RoutedEventArgs e)
        {
            MyGallery myGallery = new(CommonEnums.eMyGalleryMode.OpenFromCAM);
            await myGallery.ShowDialog(OwnerWindow);
            if (!myGallery.IsPerformOperation)
            {
                return;
            }
            await RunOperation(async () =>
            {
                using CancellationTokenSource cancellation = new();
                foreach (string item in myGallery.SelectedShapesFileNames)
                {
                    await ImportFile(PathOfFileToEdit = item, multiple: true, cancellation);
                    if (IsEditShape || FormClosed || cancellation.IsCancellationRequested)
                    {
                        break;
                    }
                }
            });
        }

        private async void btnAddShapes_Click(object sender, RoutedEventArgs e) =>
            await AddFiles(wPFExplorerTree1.FileExplorer.SelectedFilePaths);

        private async void btnBrowseFiles_Click(object sender, RoutedEventArgs e)
        {
            if (PickPartFiles != null)
            {
                await RunOperation(async () => await ImportFiles(await PickPartFiles()));
                return;
            }

            string initialDirectory = string.IsNullOrWhiteSpace(wPFExplorerTree1.SelectedImagePath)
                ? CurrentConfiguration.OpenFileDialogFolderPath
                : wPFExplorerTree1.SelectedImagePath;
            CommonEnums.FileExtension[] types = SupportedPartFileTypes();
            using OpenFileDialogWithPreview dialog = new(initialDirectory, allowMultiple: true, types);
            DialogHelper.FitToWorkingArea(OwnerWindow, dialog);
            await dialog.ShowDialog(OwnerWindow);
            List<string> files = dialog.SelectedFiles;
            if (files.Count == 0 || FormClosed)
            {
                return;
            }

            if (files.Any(path => !File.Exists(path) || !FileManager.HasSupportedExtension(path, types)))
            {
                await ShowMessage(CommonFunction.GetUIMessage("INVALID_OPERATION"), Title,
                    MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                return;
            }
            string directory = Path.GetDirectoryName(files[0]);
            CurrentConfiguration.OpenFileDialogFolderPath = directory;
            wPFExplorerTree1.SetSelectedFilePath(directory);
            await AddFiles(files);
        }

        private void dgvShapeDetails_PreparingCellForEdit(object sender, DataGridPreparingCellForEditEventArgs e)
        {
            if (Classes.Contains("touch") && e.Column == dgvShapeDetails.Columns[2] && e.EditingElement is TextBox field)
            {
                Dispatcher.UIThread.Post(() => field.Focus(), DispatcherPriority.Input);
            }
        }

        private void EditTouchQuantity(object sender, TappedEventArgs e)
        {
            if (Classes.Contains("touch") && e.Source is Visual source &&
                source.FindAncestorOfType<DataGridCell>(includeSelf: true) != null &&
                source.FindAncestorOfType<TextBox>(includeSelf: true) == null &&
                dgvShapeDetails.CurrentColumn == dgvShapeDetails.Columns[2] && dgvShapeDetails.SelectedItem != null)
            {
                e.Handled = dgvShapeDetails.BeginEdit();
            }
        }

        private async void btnAddStandardShape_Click(object sender, RoutedEventArgs e) => await AddStandardShape();

        private void cmiSetQtyAllParts_Click(object sender, RoutedEventArgs e)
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

        private void cmiSetQtySelParts_Click(object sender, RoutedEventArgs e)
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

        private void dgvShapeDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (!FormClosed && e.Key == Key.Enter)
            {
                if (dgvShapeDetails.IsFocused)
                {
                    btnQuickNesting.Focus();
                }
                else
                {
                    dgvShapeDetails.Focus();
                }
            }
        }

        private void dgvShapeDetails_PreviewKeyDown(object sender, KeyEventArgs e)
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
                dgvShapeDetails.BeginEdit();
            }
            e.Handled = true;
        }

        private void dgvShapeDetails_PreviewMouseRightButtonDown(object sender, PointerPressedEventArgs e)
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
                    dgvShapeDetails.SelectedItems.Add(contextPart);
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
                        selection.Add(item);
                    }
                }

                dgvShapeDetails.Focus();
                e.Handled = true;
            }
        }

        private void method_12(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.Index + 1).ToString();
        }

        private void method_13(AddPartDataGrid addPartDataGrid_0)
        {
            if (ApplicationInfo.IsPipeCAM())
            {
                addPartDataGrid_0?.DrawingShapes.FirstOrDefault();
            }
        }

        private void method_14()
        {
            SetBusy(true);
            busyTitle.Text = string_2;
        }

        private async Task<bool> PrepareAutomaticParts()
        {
            try
            {
                List<CAMShapeTool> list = new();
                Dictionary<string, int> dictionary = new();
                List<NestingShape> list2 = new();
                int int_0 = 0;
                while (true)
                {
                    if (int_0 < observableCollection_0.Count)
                    {
                        NestingShapeGroup nestingShapeGroup = lstNestingShapeGroup.First((NestingShapeGroup nestingShapeGroup_0) => Equals(nestingShapeGroup_0.Shapes[0].Data, observableCollection_0[int_0].FilePath));
                        string text = nestingShapeGroup.Shapes[0].Data.ToString();
                        string shapeName = observableCollection_0[int_0].ShapeName;
                        if (File.Exists(text))
                        {
                            CAMShapeTool cAMShapeTool = nestingShapeGroup.Shapes[0].Clone() as CAMShapeTool;
                            if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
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
                        await ShowMessage(CommonFunction.GetUIMessage("FILE_NOT_FOUND"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                        return false;
                    }
                    IOrderedEnumerable<CAMShapeTool> orderedEnumerable = list.OrderByDescending((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingArea);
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
                        settings.OpenFileDialogFolderPath = Path.GetDirectoryName(wPFExplorerTree1.FileExplorer.SelectedFilePath);
                    }

                    if (JobSettings == null)
                    {
                        Configuration.Save(settings);
                        Configuration.ReadAndUpdateLastJobConfig();
                    }
                    return true;
                }
                await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            return false;
        }

        private async Task<bool> PrepareManualParts()
        {
            try
            {
                List<CAMShapeTool> list = new();
                Dictionary<string, int> dictionary = new();
                List<NestingShape> list2 = new();
                List<NestingShape> lastNestingShapes = CurrentConfiguration.LastNestingShapes;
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
                            CAMShapeTool cAMShapeTool = observableCollection_0[num].DrawingShapes.First() as CAMShapeTool;
                            if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
                            {
                                break;
                            }
                            cAMShapeTool.DrawingFillColor = observableCollection_0[num].DrawingFillColor;
                            cAMShapeTool.Data = string_0;
                            cAMShapeTool.ShapeName = shapeName;
                            list.Add(cAMShapeTool);
                            int quantity = observableCollection_0[num].Quantity;
                            dictionary[cAMShapeTool.Id] = quantity;
                            NestingShape nestingShape = list2.Find((NestingShape nestingShape_0) => nestingShape_0.ShapeFilePath == string_0);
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
                                list2.Find((NestingShape nestingShape_0) => nestingShape_0.ShapeFilePath == string_0).Quantity += quantity;
                            }
                            num++;
                            continue;
                        }
                        await ShowMessage(CommonFunction.GetUIMessage("FILE_NOT_FOUND"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                        return false;
                    }
                    IOrderedEnumerable<CAMShapeTool> orderedEnumerable = list.OrderByDescending((CAMShapeTool camshapeTool_0) => camshapeTool_0.CurrentLocation, new RectangleAreaComparer());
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
                        settings.OpenFileDialogFolderPath = Path.GetDirectoryName(wPFExplorerTree1.FileExplorer.SelectedFilePath);
                    }

                    if (JobSettings == null)
                    {
                        Configuration.Save(settings);
                        Configuration.ReadAndUpdateLastJobConfig();
                    }
                    return true;
                }
                await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            return false;
        }

        private async Task LoadPreviousParts()
        {
            List<NestingShape> list_ = CurrentConfiguration.LastNestingShapes?.ToList();
            btnOpenNestFile.IsVisible = false;
            wPFExplorerTree1.SetSelectedFilePath(CurrentConfiguration.OpenFileDialogFolderPath);
            if (IsAddPart)
            {
                return;
            }
            btnOpenNestFile.IsVisible = true;
            if (smethod_9(list_))
            {
                method_51(list_);
                if (await ShowMessage(CommonFunction.GetUIMessage("LoadPrevioiusNestingShapes"), CommonFunction.GetUIMessage("Loading"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == MessageBoxResult.Yes)
                {
                    smethod_3(ref list_);
                    await RunOperation(() => RestoreParts(list_));
                }
                else
                {
                    wPFExplorerTree1.SetSelectedFilePath(CurrentConfiguration.OpenFileDialogFolderPath);
                }
            }
        }

        private static void smethod_3(ref List<NestingShape> list_2)
        {
            string instanceBaseDirectoryPath = ApplicationPaths.InstanceDirectory;
            if (string.IsNullOrEmpty(instanceBaseDirectoryPath))
            {
                return;
            }
            string value = Path.GetFileName(instanceBaseDirectoryPath);
            string tmpStandardPartDirectory = ApplicationPaths.TempStandardPartsDirectory;
            List<int> list = new();
            foreach (NestingShape item in list_2)
            {
                if (item.ShapeFilePath.Contains("StandardPart") && !item.ShapeFilePath.Contains(value))
                {
                    string text = Path.Combine(tmpStandardPartDirectory, Path.GetFileName(item.ShapeFilePath));
                    File.Copy(item.ShapeFilePath, text, overwrite: true);
                    item.ShapeFilePath = text;
                    int result;
                    if (int.TryParse(Path.GetFileNameWithoutExtension(item.ShapeFilePath), out result))
                    {
                        list.Add(result);
                    }
                }
            }
            if (list.Count > 0)
            {
                list.Sort();
                ApplicationExtensions.SetBaseIndex(list[list.Count - 1]);
            }
        }

        private List<CAMShapeTool> method_22(List<IDrawObject> list_2, out List<IDrawObject> list_3)
        {
            list_3 = new List<IDrawObject>();
            list_2.FilterShapes(out List<IDrawObject> list, out List<IDrawObject> list_4, out List<IDrawObject> list_5);
            ContourChainBuilder closeShapeHelperV = new();
            List<CloseShapeTool> closeShapes = closeShapeHelperV.GetCloseShapes(CurrentConfiguration.ToleranceValue, bool_0: false, bool_1: false, list);
            if (closeShapes.IsNullOrEmpty())
            {
                return new List<CAMShapeTool>();
            }
            closeShapes = method_60(closeShapes);
            if (closeShapes.IsNullOrEmpty())
            {
                return new List<CAMShapeTool>();
            }
            List<CloseShapeTool> list_6 = OpenShapeHelper.GetOpenCloseShapes(list_5);
            List<CloseShapeTool> list_7 = MarkingHelper.GetMarkingCloseShapes(list_4);
            closeShapes.AddRange(list_6);
            closeShapes.AddRange(list_7);
            List<CAMShapeTool> list2 = new();
            List<CloseShapeTool> list3 = closeShapes.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingArea).ToList();
            int num;
            for (num = 0; num < list3.Count; num++)
            {
                CloseShapeTool closeShapeTool = list3[num];
                if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Circle && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.PolyLine && !closeShapeTool.CloseShapeParam.DrawingObjects[0].IsCloseShape)
                {
                    list3.RemoveAt(num);
                    num--;
                }
                else
                {
                    List<CloseShapeTool> list4 = new();
                    list4.Add(closeShapeTool);
                    List<CloseShapeTool> list5 = list4;
                    for (int num2 = num + 1; num2 < list3.Count; num2++)
                    {
                        CloseShapeTool closeShapeTool2 = list3[num2];
                        if (closeShapeTool.CurrentLocation.IntersectsWith(closeShapeTool2.CurrentLocation) && (closeShapeTool2.OperationMode.Mode != CommonEnums.eOperationMode.Cutting || closeShapeTool.BoundingBox.Contains(closeShapeTool2.BoundingBox) || closeShapeTool2.BoundingBox.Contains(closeShapeTool.BoundingBox)))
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
                        List<CAMShapeTool> list6 = method_23(closeShapes);
                        if (list6.IsNullOrEmpty())
                        {
                            list_3.AddRange(closeShapes);
                        }
                        else
                        {
                            IOrderedEnumerable<CAMShapeTool> orderedEnumerable = list6.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingArea);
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
            if (list_3.Count > 0)
            {
                return new List<CAMShapeTool>();
            }
            return list2;
        }

        private List<CAMShapeTool> method_23(List<CloseShapeTool> list_2)
        {
            if (list_2.IsNullOrEmpty())
            {
                return new List<CAMShapeTool>();
            }
            List<List<CloseShapeTool>> list = new();
            List<CloseShapeTool> list2 = list_2.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingBox.Area()).ToList();
            while (list2.Count > 0)
            {
                CloseShapeTool closeShapeTool = list2[0];
                List<CloseShapeTool> list3 = new();
                list3.Add(closeShapeTool);
                List<CloseShapeTool> list4 = list3;
                List<CloseShapeTool> list5 = new();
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
            List<CAMShapeTool> list6 = new();
            foreach (List<CloseShapeTool> item in list)
            {
                CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(item.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList());
                if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    list6.Add(cAMShapeTool);
                    continue;
                }
                return new List<CAMShapeTool>();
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
            List<IDrawObject> list = smethod_4(camshapeTool_0.GetDrawingObjects());
            CAMShapeTool cAMShapeTool = new(list, num, bool_0: true);
            cAMShapeTool.Data = camshapeTool_0.Data;
            CAMShapeTool cAMShapeTool2 = cAMShapeTool;
            if (cAMShapeTool2 != null && cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                return cAMShapeTool2;
            }
            return camshapeTool_0;
        }

        internal void DeleteUncommittedTransferFiles()
        {
            foreach (string path in transferredFiles)
            {
                Directory.Delete(Path.GetDirectoryName(path), recursive: true);
            }

            transferredFiles.Clear();
        }

        internal void QueuePartFiles(List<string> paths) => correctedFiles = paths;

        internal static string DescribeSuggestedProductionRoles(List<IDrawObject> geometry)
        {
            List<IDrawObject> suggested = geometry.ExpandInsertsForTransfer().Where(shape => IsTransferCandidate(shape) &&
                !string.IsNullOrEmpty(shape.DxfLayerName) && shape.EffectiveProductionRole == ProductionRole.Unspecified).ToList();
            return suggested.Count == 0 ? null : string.Format(LocalizedText.Get("Workspace.ConfirmSuggestedProductionRoles"),
                suggested.Count(shape => shape.OperationMode.Mode == CommonEnums.eOperationMode.Cutting),
                suggested.Count(shape => shape.OperationMode.Mode == CommonEnums.eOperationMode.Marking),
                suggested.Count(shape => shape.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape));
        }

        private static bool IsTransferCandidate(IDrawObject shape) => shape is not GuideTool && shape.ObjectType is not
            (CommonEnums.eShape.MText or CommonEnums.eShape.Text or CommonEnums.eShape.Dimension or
             CommonEnums.eShape.Image or CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Remnant);

        internal bool PrepareTransferredGeometry(string name, List<IDrawObject> geometry, int excluded = 0, string sourcePath = null)
        {
            excluded += geometry.Sum(CountExcludedGeometry);
            List<IDrawObject> expanded = PartTransferGeometry.ExpandMarkingText(geometry.ExpandInsertsForTransfer(), out int excludedAnnotations);
            if (expanded == null)
            {
                return false;
            }

            excluded += excludedAnnotations;
            List<IDrawObject> reference = expanded.Where(IsTransferCandidate).ToList();
            if (reference.IsNullOrEmpty())
            {
                return false;
            }

            List<IDrawObject> flattened = method_59(ShapeHelper.ConvertSplinesToPolylines(reference, CurrentConfiguration.MeasurementUnit));
            List<IDrawObject> processed = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(flattened, bool_0: false);
            PartTransferGeometry validation = PartTransferGeometry.Check(processed);
            if (validation == null)
            {
                return false;
            }

            List<CAMShapeTool> parts = method_22(processed, out _);
            if (parts.Count == 0 || parts.Any(part => part.CAMShapeParam.ClosedShapeOuterLayer == null ||
                part.BoundingBox.Width < CommonConstants.MMScan || part.BoundingBox.Height < CommonConstants.MMScan ||
                !method_41(part)) || !validation.Matches(parts, CurrentConfiguration.ToleranceValue))
            {
                return false;
            }

            List<(CAMShapeTool Shape, CAMShapeTool Offset)> prepared = [];
            foreach (CAMShapeTool part in parts)
            {
                CAMShapeTool offset = new ShapeHelperExtended().OffsetCamShape(method_39(), (CAMShapeTool)part.Clone());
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
                    Directory.CreateDirectory(directory);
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
                    method_38(part, offset, 1, null, sourcePath);
                }

                transferredFiles.AddRange(paths);
                string summary = string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("Workspace.TransferSummary"),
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
                    Directory.Delete(Path.GetDirectoryName(path), recursive: true);
                }

                throw;
            }
        }

        private static int CountExcludedGeometry(IDrawObject shape) =>
            !shape.IsProductionGeometry ? 1
            : shape is InsertTool insert ? insert.InsertParam.InsertObjects.Sum(CountExcludedGeometry) : 0;

        private static bool ContainsSpline(IDrawObject shape) => shape is SplineTool ||
            shape is JoinTool join && join.JointToolParameter.DrawingObjects.Any(ContainsSpline);

        internal bool HasTransferredParts => transferredFiles.Count > 0;

        private readonly List<string> transferredFiles = [];
        private List<string> correctedFiles;

        private Task AddFiles(List<string> paths) => paths.IsNullOrEmpty() ? Task.CompletedTask : RunOperation(() => ImportFiles(paths));

        private async Task ImportFiles(List<string> paths)
        {
            using CancellationTokenSource cancellation = new();
            bool multiple = paths.Count > 1;
            foreach (string path in paths)
            {
                await ImportFile(path, multiple, cancellation);
                if (IsEditShape || FormClosed || cancellation.IsCancellationRequested)
                {
                    break;
                }
            }
            if (!FormClosed)
            {
                method_53();
            }
        }

        private async Task ImportFile(string path, bool multiple, CancellationTokenSource cancellation)
        {
            if (FormClosed)
            {
                return;
            }

            if (observableCollection_0.Any(part =>
                string.Equals(part.SourceFilePath ?? part.FilePath, path, StringComparison.InvariantCultureIgnoreCase)))
            {
                if (!multiple)
                {
                    await ShowMessage(CommonFunction.GetUIMessage("File_Already_Added"), Title, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }

                return;
            }

            if (!ApplicationInfo.IsPipeCAM() && Path.GetExtension(path).Equals(".dxf", StringComparison.OrdinalIgnoreCase))
            {
                await ImportDxfPart(path, cancellation);
                return;
            }

            List<IDrawObject> preview = !multiple ? wPFExplorerTree1.GetDrawingObjects(path) : null;
            (CAMShapeTool Shape, List<IDrawObject> Objects) Read()
            {
                if (preview.IsNullOrEmpty())
                {
                    CAMShapeTool shape = method_55(path, out List<IDrawObject> objects, bool_9: true);
                    return (shape, objects);
                }
                CAMShapeToolOptions options = new();
                CAMShapeTool fromPreview = method_57(path, preview, out List<IDrawObject> processed, bool_9: true, options);
                return (options.IsSelfIntersectionFound ? null : fromPreview, processed);
            }
            (CAMShapeTool shape, List<IDrawObject> objects) = method_35(path) ? await Task.Run(Read) : Read();
            if (!FormClosed)
            {
                await ValidatePart(path, objects, shape);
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
            btnCancelImport.Focus();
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
                }));
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or FormatException)
            {
                if (!cancellation.IsCancellationRequested)
                {
                    await ShowMessage(error.Message, Title, MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                }

                return;
            }
            finally
            {
                dxfImportCancellation = null;
                btnCancelImport.IsVisible = false;
            }

            if (FormClosed || cancelled || cancellation.IsCancellationRequested)
            {
                return;
            }

            if (drawing.Count == 0)
            {
                await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), Title, MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                return;
            }

            if (DescribeSuggestedProductionRoles(drawing) is { } message &&
                await ShowMessage(Path.GetFileName(path) + Environment.NewLine + message, LocalizedText.Get("Workspace.ProductionRole"),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            if (!FormClosed && !PrepareTransferredGeometry(Path.GetFileNameWithoutExtension(path), drawing.CloneWithSameId(), sourcePath: path))
            {
                await ShowShapeError(path, drawing);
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
                await present(message, LocalizedText.Get("Properties.UNITS"));
                return OpenFileCommand.DxfUnitsFromChoice(message.Outcome);
            }
            return OpenFileCommand.ResolveMissingDxfUnits(OwnerWindow, bounds, target);
        }

        private async Task ValidatePart(string string_3, List<IDrawObject> list_2, CAMShapeTool camshapeTool_0)
        {
            try
            {
                if (list_2.IsNullOrEmpty())
                {
                    await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), Title, MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                    return;
                }
                PathOfFileToEdit = string_3;
                if (camshapeTool_0 != null && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    if (!(camshapeTool_0.BoundingBox.Width < CommonConstants.MMScan) && camshapeTool_0.BoundingBox.Height >= CommonConstants.MMScan)
                    {
                        if (method_41(camshapeTool_0) || await ConfirmShortGeometry(camshapeTool_0.Data.ToString()))
                        {
                            await AddShape(camshapeTool_0);
                        }
                        return;
                    }
                    await AskToEditShortGeometry(string_3);
                    return;
                }
                if (camshapeTool_0 != null)
                {
                    List<CAMShapeTool> list = method_58(string_3, list_2);
                    if (list.Count > 0)
                    {
                        List<CAMShapeTool> list2 = new();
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
                            await AskToEditShortGeometry(string_3);
                        }
                        else if (list2.Any(method_41) || await ConfirmShortGeometry(list.First().Data.ToString()))
                        {
                            foreach (CAMShapeTool shape in list)
                            {
                                await AddShape(shape);
                            }
                        }
                        return;
                    }
                }
                await ShowShapeError(string_3);
            }
            catch (Exception)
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

            CAMShapeTool offset = await OffsetPart(shape);
            if (offset != null && !FormClosed)
            {
                method_38(shape, offset, 1, null);
            }
        }

        private async Task AddStandardShape()
        {
            StandardPartGallery gallery = null;
            try
            {
                gallery = new StandardPartGallery(StandardPartWindowMode.CAM) { CurrentCanvas = _Canvas };
                if (PresentGallery != null)
                {
                    await PresentGallery(gallery);
                }
                else
                {
                    await gallery.ShowInWindow(OwnerWindow);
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

                method_53();
            }
            catch (Exception exception_)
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
                    parts.Remove(part);
                    continue;
                }
                CAMShapeTool Read() => method_56(part.ShapeFilePath, out _);
                CAMShapeTool shape = method_35(part.ShapeFilePath) ? await Task.Run(Read) : Read();
                if (!FormClosed && shape?.CAMShapeParam.ClosedShapeOuterLayer != null && await OffsetPart(shape) is { } offset && !FormClosed)
                {
                    method_38(shape, offset, part.Quantity, part.Notes);
                }
            }
        }

        private bool method_35(string string_3)
        {
            FileInfo fileInfo = new(string_3);
            return fileInfo.Length > 203776L;
        }

        private async Task<CAMShapeTool> OffsetPart(CAMShapeTool shape)
        {
            CAMShapeTool offset = new ShapeHelperExtended().OffsetCamShape(method_39(), (CAMShapeTool)shape.Clone());
            if (offset == null)
            {
                await ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("Offset_Failure_Warning"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }

            return offset;
        }

        private void method_38(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, int int_3, ExtraInfo extraInfo_0,
            string sourcePath = null)
        {
            if (!FormClosed)
            {
                camshapeTool_0.IsSelected = false;
                string text = camshapeTool_0.Data.ToString();
                SizeF size = camshapeTool_0.GetBoundingRectWOThreshold().Size;
                string empty = string.Empty;
                if (ApplicationInfo.IsPipeCAM())
                {
                    empty = (!(Path.GetExtension(text).ToLowerInvariant() == ".pipe".ToLowerInvariant())) ? "#000000" : camshapeTool_0.DrawingFillColor;
                }
                else
                {
                    empty = method_40(text);
                }
                AddPartDataGrid addPartDataGrid_0 = new()
                {
                    DrawingShapes = new List<IDrawObject> { camshapeTool_0 },
                    ShapeName = Path.GetFileNameWithoutExtension(text),
                    FilePath = text,
                    SourceFilePath = sourcePath,
                    Quantity = int_3,
                    Height = size.Height.Round(2),
                    Width = size.Width.Round(2),
                    DrawingFillColor = empty,
                    Notes = extraInfo_0 ?? new ExtraInfo()
                };
                addPartDataGrid_0.OffsetDrawingShapes.Add(camshapeTool_1);
                camshapeTool_0.DrawingFillColor = addPartDataGrid_0.DrawingFillColor;
                camshapeTool_1.DrawingFillColor = addPartDataGrid_0.DrawingFillColor;
                method_13(addPartDataGrid_0);
                observableCollection_0.Add(addPartDataGrid_0);
                method_53();
            }
        }

        private double method_39()
        {
            return CurrentConfiguration.CuttingOffset / 2.0;
        }

        private string method_40(string string_3)
        {
            if (list_1.Count == 0)
            {
                return ShapeHelper.CreateRandomColor();
            }
            IPartInfo partInfo = list_1.FirstOrDefault((IPartInfo ipartInfo_0) => string.Equals(ipartInfo_0.Data, string_3, StringComparison.InvariantCulture));
            if (partInfo == null)
            {
                return ShapeHelper.CreateRandomColor();
            }
            return partInfo.DrawingFillColor;
        }

        private bool method_41(CAMShapeTool camshapeTool_0)
        {
            return method_42(camshapeTool_0);
        }

        private bool method_42(CAMShapeTool camshapeTool_0)
        {
            if (!method_44(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
            {
                return false;
            }
            if (!method_43(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects))
            {
                return false;
            }
            if (!method_43(camshapeTool_0.CAMShapeParam.OpenShapes))
            {
                return false;
            }
            if (!method_43(camshapeTool_0.CAMShapeParam.MarkingShapes))
            {
                return false;
            }
            if (!method_45(camshapeTool_0.CAMShapeParam.CommonCutObjects))
            {
                return false;
            }
            return true;
        }

        private bool method_43(List<CloseShapeTool> list_2)
        {
            if (list_2.IsNullOrEmpty())
            {
                return true;
            }
            foreach (CloseShapeTool item in list_2)
            {
                if (!method_44(item))
                {
                    return false;
                }
            }
            return true;
        }

        private bool method_44(CloseShapeTool closeShapeTool_0)
        {
            return method_45(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        private bool method_45(List<IDrawObject> list_2)
        {
            bool bool_0 = true;
            if (list_2.IsNullOrEmpty())
            {
                return bool_0;
            }
            Parallel.For(0, list_2.Count, (int int_0, ParallelLoopState parallelLoopState_0) =>
            {
                IDrawObject drawObject = list_2[int_0];
                if (drawObject != null && !method_46(drawObject))
                {
                    bool_0 = false;
                    parallelLoopState_0.Stop();
                }
            });
            return bool_0;
        }

        private bool method_46(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine)
            {
                return method_47(idrawObject_0 as PolyLineTool);
            }
            return method_48(Math.Round(Utils.CalculatePerimeter(idrawObject_0), 4));
        }

        private bool method_47(PolyLineTool polyLineTool_0)
        {
            List<LineTool> list = PolylineHelper.DividePolyLineToLines(polyLineTool_0);
            if (list.IsNullOrEmpty())
            {
                return false;
            }
            foreach (LineTool item in list)
            {
                if (!method_48(Math.Round(Utils.CalculatePerimeter(item), 4)))
                {
                    return false;
                }
            }
            return true;
        }

        private bool method_48(double double_0)
        {
            if (!(double_0 < 0.01 * CommonConstants.MMScan))
            {
                return true;
            }
            return false;
        }

        private async Task<bool> ConfirmShortGeometry(string path)
        {
            MessageBoxResult answer = await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE"),
                CommonFunction.GetUIMessage("ERROR_IN_SHAPE"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            if (answer == MessageBoxResult.Yes)
            {
                EditPartInCad(path);
            }

            return answer == MessageBoxResult.No;
        }

        private async Task AskToEditShortGeometry(string path)
        {
            if (await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE"), CommonFunction.GetUIMessage("ERROR_IN_SHAPE"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == MessageBoxResult.Yes)
            {
                EditPartInCad(path);
            }
        }

        private void EditPartInCad(string path, List<IDrawObject> geometry = null)
        {
            if (geometry == null && PickPartFiles != null)
            {
                string directory = Path.Combine(ApplicationPaths.ProfileRoot, "ImportedParts", "Corrections", Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(directory);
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

        private void method_51(List<NestingShape> list_2)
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
                    string directoryName = Path.GetDirectoryName(item.ShapeFilePath);
                    wPFExplorerTree1.SetSelectedFilePath(directoryName);
                    break;
                }
            }
        }

        private void method_53()
        {
            if (observableCollection_0.Count > 0)
            {
                dgvShapeDetails.ScrollIntoView(observableCollection_0[^1], null);
                dgvShapeDetails.UpdateLayout();
            }
        }

        private CAMShapeTool method_55(string string_3, out List<IDrawObject> list_2, bool bool_9 = false)
        {
            List<IDrawObject> list_3 = null;
            Dispatcher.UIThread.Invoke(() =>
            {
                list_3 = StaticCanvas.OpenFile(string_3);
            });
            if (list_3 == null)
            {
                list_2 = list_3;
                return null;
            }
            list_3 = list_3.FilterIdrawObjectsForInsertTool();
            list_3.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension);
            list_3 = method_59(ShapeHelper.ConvertSplinesToPolylines(list_3, CurrentConfiguration.MeasurementUnit));
            list_3 = CorrectContourCommand.CorrectShapesForCam(list_3);
            list_3 = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list_3, bool_0: false);
            list_2 = list_3;
            CAMShapeTool cAMShapeTool = new(list_3, bool_9);
            cAMShapeTool.Data = string_3;
            CAMShapeTool cAMShapeTool2 = cAMShapeTool;
            if (cAMShapeTool2 != null && cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                double toleranceValue = CurrentConfiguration.ToleranceValue;
                double num = 0.1 * CommonConstants.MMScan;
                if (toleranceValue > num)
                {
                    CAMShapeTool cAMShapeTool3 = new(cAMShapeTool2.GetDrawingObjects(), num, bool_0: true);
                    cAMShapeTool3.Data = cAMShapeTool2.Data;
                    cAMShapeTool3.DrawingFillColor = cAMShapeTool2.DrawingFillColor;
                    CAMShapeTool cAMShapeTool4 = cAMShapeTool3;
                    if (cAMShapeTool4 == null || cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer == null)
                    {
                        list_3 = smethod_4(cAMShapeTool2.GetDrawingObjects());
                        CAMShapeTool cAMShapeTool5 = new(list_3, toleranceValue, bool_9);
                        cAMShapeTool5.Data = string_3;
                        return cAMShapeTool5;
                    }
                }
                return cAMShapeTool2;
            }
            return cAMShapeTool2;
        }

        private CAMShapeTool method_56(string string_3, out List<IDrawObject> list_2, bool bool_9 = false)
        {
            List<IDrawObject> list_3 = null;
            Dispatcher.UIThread.Invoke(() =>
            {
                list_3 = StaticCanvas.OpenFile(string_3);
            });
            return method_57(string_3, list_3, out list_2, bool_9);
        }

        private CAMShapeTool method_57(string string_3, List<IDrawObject> list_2, out List<IDrawObject> list_3, bool bool_9 = false, CAMShapeToolOptions camshapeToolOptions_0 = null)
        {
            if (list_2.IsNullOrEmpty())
            {
                list_3 = list_2;
                return null;
            }
            list_2 = list_2.FilterIdrawObjectsForInsertTool();
            list_2 = list_2.ExcludeDrawingObjects(CommonEnums.eShape.MText, CommonEnums.eShape.Text, CommonEnums.eShape.Insert, CommonEnums.eShape.Dimension);
            list_2 = method_59(ShapeHelper.ConvertSplinesToPolylines(list_2, CurrentConfiguration.MeasurementUnit));
            list_2 = CorrectContourCommand.CorrectShapesForCam(list_2);
            list_2 = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list_2, bool_0: false);
            list_3 = list_2;
            CAMShapeTool cAMShapeTool = new(list_2, bool_9, camshapeToolOptions_0);
            cAMShapeTool.Data = string_3;
            CAMShapeTool cAMShapeTool2 = cAMShapeTool;
            if (cAMShapeTool2 != null && cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                List<IDrawObject> drawingObjects = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                if (ShapeHelper.GetDirection(drawingObjects) == CommonEnums.eArc3PDirection.kCCW)
                {
                    ShapeHelper.ReverseShapes(ref drawingObjects);
                }
            }
            return cAMShapeTool2;
        }

        private List<CAMShapeTool> method_58(string string_3, List<IDrawObject> list_2)
        {
            List<IDrawObject> list_3 = new();
            List<CAMShapeTool> list = method_22(list_2, out list_3);
            DXFImportExportExtended dXFImportExportExtended = new();
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_3);
            string uIMessage = CommonFunction.GetUIMessage("CCA_FILE_EXT");
            string uIMessage2 = CommonFunction.GetUIMessage("DXF_FILE_EXT");
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool camshapeTool_ = list[i];
                string string_4 = ApplicationExtensions.GetUniqueTmpStandardPartFileNameWithPrefix(fileNameWithoutExtension).Replace(uIMessage, uIMessage2);
                bool flag = observableCollection_0.Any((AddPartDataGrid addPartDataGrid_0) => string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_4)));
                while (flag)
                {
                    string_4 = ApplicationExtensions.GetUniqueTmpStandardPartFileNameWithPrefix(fileNameWithoutExtension).Replace(uIMessage, uIMessage2);
                    flag = observableCollection_0.Any((AddPartDataGrid addPartDataGrid_0) => string.Equals(Path.GetFileNameWithoutExtension(addPartDataGrid_0.FilePath), Path.GetFileNameWithoutExtension(string_4)));
                }
                if (list.Count == 1)
                {
                    string fileName = Path.GetFileName(string_3);
                    string_4 = Path.Combine(Path.GetDirectoryName(string_4), fileName);
                }
                camshapeTool_ = ReduceNodes(camshapeTool_);
                List<IDrawObject> drawingObjects = camshapeTool_.GetDrawingObjects();
                dXFImportExportExtended.Save(drawingObjects, string_4);
                camshapeTool_.Data = string_4;
                list[i] = camshapeTool_;
            }
            return list;
        }

        private List<IDrawObject> method_59(List<IDrawObject> list_2)
        {
            if (list_2.IsNullOrEmpty())
            {
                return list_2;
            }
            int count = list_2.Count;
            IDrawObject[] idrawObject_0 = new IDrawObject[count];
            Parallel.For(0, count, (int int_0) =>
            {
                IDrawObject drawObject = list_2[int_0];
                if (drawObject.ObjectType == CommonEnums.eShape.Point)
                {
                    if (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Marking || drawObject.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)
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
            return idrawObject_0.Where(shape => shape != null).ToList();
        }

        private List<CloseShapeTool> method_60(List<CloseShapeTool> list_2)
        {
            list_2.RemoveAll((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => Utils.CalculatePerimeter(idrawObject_0)).EqualsInPrecision(0.0, 0.0001));
            if (list_2.IsNullOrEmpty())
            {
                return list_2;
            }
            _ = list_2.Count;
            List<CloseShapeTool> list = new();
            foreach (CloseShapeTool item in list_2)
            {
                List<IDrawObject> list_3 = item.CloseShapeParam.DrawingObjects;
                if (!list_3.IsNullOrEmpty())
                {
                    int count = list_3.Count;
                    double[] double_0 = new double[count];
                    Parallel.For(0, count, (int int_0) =>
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

        private static List<IDrawObject> smethod_4(List<IDrawObject> list_2)
        {
            List<IDrawObject> list = ErrorDisplayCommand.CorrectObjectsForCloseshape(list_2, 0.001);
            if (list != null && list.Count > 0)
            {
                return list;
            }
            return list_2;
        }

        private async Task ShowShapeError(string path, List<IDrawObject> geometry = null)
        {
            if (FormClosed)
            {
                return;
            }

            CamShapeError content = new();
            if (PresentShapeError != null)
            {
                await PresentShapeError(content);
            }
            else if (OwnerWindow is { } owner)
            {
                FrmCAMShapeErrorDialog dialog = new(content);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner);
            }
            if (content.EditInCad)
            {
                EditPartInCad(path, geometry);
            }
        }

        private static void smethod_6(Control control) => control?.Focus();

        private void SetBusy(bool busy)
        {
            busyIndicator.IsVisible = busy;
            partWorkspace.IsEnabled = !busy;
        }

        private static bool smethod_9(List<NestingShape> list_2)
        {
            if (list_2 != null && list_2.Any())
            {
                return list_2.All((NestingShape nestingShape_0) => File.Exists(nestingShape_0.ShapeFilePath));
            }
            return false;
        }

        private void method_62()
        {
            if (IsEditShape || viewDisposed)
            {
                return;
            }

            viewDisposed = true;
            _Canvas = null;
            wPFExplorerTree1.CancelRequested -= Cancel;
            wPFExplorerTree1.FileExplorer.OnFileDoubleClick -= method_5;
            wPFExplorerTree1.FileExplorer.OnMultipleFilesSelected -= method_6;
            wPFExplorerTree1.SelectedItemChanged -= method_4;
            wPFExplorerTree1.Dispose();
            dgvShapeDetails.ItemsSource = null;
            grdMain.Children.Clear();
        }

        public void Dispose()
        {
            Dispatcher.UIThread.Invoke(() =>
            {
                DisposeOnUIThread();
            });
        }

        public void DisposeOnUIThread()
        {
            IsEditShape = false;
            method_62();
            if (observableCollection_0 != null)
            {
                foreach (AddPartDataGrid item in observableCollection_0)
                {
                    item?.Dispose();
                }
            }
            observableCollection_0 = null;
            list_0 = null;
            LstCAMShapes = null;
            list_1 = null;
        }

        private void btnOpenNestFile_Click(object sender, RoutedEventArgs e)
        {
            NestingType = CommonEnums.NestingAlgorithm.OpenNestFile;
            Finish();
        }
    }
}
