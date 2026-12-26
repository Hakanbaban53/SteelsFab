using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.Data.Providers;
using SteelsFab.Localization;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class BevelInputWithPreview : UserControl
    {
        private readonly Configuration configuration;

        private bool isInitialized;

        private bool warnOnEdgeDistortion;

        private bool continueWithDistortion;

        private bool previewOutdated;

        private readonly CamCanvas partCanvas;

        private Task? task;

        private readonly DispatcherTimer dispatcherTimer = new() { Interval = TimeSpan.FromMilliseconds(1200) };
        private bool closePending;
        private bool applying;

        private readonly double sheetThickness;

        private double topAngle;

        private double topHeight;

        private double sideHeight;

        private double bottomAngle;

        private double bottomHeight;

        private int bevelMode;



        private IReadOnlyList<SceneMesh>? previewMeshes;
        private SceneMaterial CurrentMaterial { get; set; }

        internal string Title => Resources["Title"] as string ?? string.Empty;
        internal CommonEnums.ApplyOperationMode ApplyOperationMode { get; private set; } = CommonEnums.ApplyOperationMode.Cancel;
        internal BevelOffsetInput BevelOffsetInput { get; }
        internal event Action? Finished;
        internal Func<DialogMessage, string, Task>? PresentMessage { get; set; }

        internal BevelInputWithPreview(CamCanvas canvas, BevelOffsetInput input, CAMShapeTool part,
            double thickness, List<string> edgeIds, BevelCuttingSequence? cuttingSequence)
        {
            partCanvas = canvas;
            configuration = canvas.ConfigurationSettings;
            BevelOffsetInput = input;
            sheetThickness = thickness;
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "frmbevelinputdialogwithpriview");
            AddHandler(KeyDownEvent, InputKeyDown);
            Resources["PreparingPreview"] = LocalizedText.Get("Common.PreparingPreview");
            ActualThemeVariantChanged += (_, _) => UpdatePreviewTheme();
            viewPort.Pose = new ViewportCamera(new(315.4f, -237.3f, 128.3f), new(-315.4f, 237.3f, -113.3f),
                new(-0.2f, 0.2f, 1), FieldOfView: 60);
            viewPort.ShowCameraTarget = true;
            viewPort.RememberInitialPose();
            viewPort.CameraChanged += (_, _) => viewPort.UpdateFrame();
            viewPort.SizeChanged += (_, _) => viewPort.UpdateFrame();
            viewPort.AddDefaultLights();
            foreach (TextBox field in new[] { txtTopAngle, txtTopHeight, txtSideHeight, txtBottomAngle, txtBottomHeight })
            {
                field.AddHandler(TextInputEvent, TextInput, RoutingStrategies.Tunnel);
            }
            try
            {
                InitializeCuttingSequence(cuttingSequence);
                Preview3DBevelHelper.Initialize3DPreview(canvas, part, input.Mode, thickness, edgeIds);
            }
            catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
            {
                ExceptionHelper.LogError(ex);
            }
        }

        private void UpdateFormLayout(object sender, SizeChangedEventArgs e)
        {
            const double sideBySideWidth = 580;
            bool stacked = e.NewSize.Width < sideBySideWidth;
            bool touch = Classes.Contains("touch");
            bool inputsFirst = stacked || (touch && e.NewSize.Height < 360);
            bool showPreview = !stacked || !touch || e.NewSize.Height >= 310;
            pnlPart.IsVisible = showPreview;
            bevelLayout.RowDefinitions[0].Height = showPreview ? GridLength.Star : new GridLength(0);
            bevelLayout.RowDefinitions[1].Height = stacked ? new GridLength(1.5, GridUnitType.Star) : new GridLength(0);
            bevelLayout.ColumnDefinitions[1].Width = stacked ? new GridLength(0) : new GridLength(300);
            Grid.SetRow(bevelForm, stacked ? 1 : 0);
            Grid.SetColumn(bevelForm, stacked ? 0 : 1);
            Grid.SetRow(propertyGrid, inputsFirst ? 0 : 1);
            Grid.SetRow(dimensionDrawing, inputsFirst ? 1 : 0);
        }

        private void LoadInput(object? sender, RoutedEventArgs e)
        {
            Loaded -= LoadInput;
            try
            {
                SetApplyEnabled(enabled: false);
                CreatePreviewMaterial();
                UpdatePreviewTheme();
                if (BevelOffsetInput != null)
                {
                    txtTopAngle.Text = BevelOffsetInput.TopAngle.ToString(CultureInfo.CurrentCulture);
                    txtTopHeight.Text = BevelOffsetInput.TopHeight.ToString(CultureInfo.CurrentCulture);
                    txtSideHeight.Text = BevelOffsetInput.SideHeight.ToString(CultureInfo.CurrentCulture);
                    txtBottomAngle.Text = BevelOffsetInput.BottomAngle.ToString(CultureInfo.CurrentCulture);
                    txtBottomHeight.Text = BevelOffsetInput.BottomHeight.ToString(CultureInfo.CurrentCulture);
                    ddlMode.SelectedIndex = BevelOffsetInput.Mode;
                }
                txtTopAngle.TextChanging += OnBevelTextChanging;
                txtTopHeight.TextChanging += OnBevelTextChanging;
                txtBottomAngle.TextChanging += OnBevelTextChanging;
                txtBottomHeight.TextChanging += OnBevelTextChanging;
                if (partCanvas != null)
                {
                    Configuration configurationSettings = partCanvas.ConfigurationSettings;
                    MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.Instance;
                    string materialName = MaterialMasterDataProvider.GetMaterialName(configurationSettings.MaterialId);
                    MaterialTypeDataProvider materialTypeDataProvider = MaterialTypeDataProvider.Instance;
                    string materialTypeName = MaterialTypeDataProvider.GetMaterialTypeName(configurationSettings.MaterialTypeId);
                    double num = 0.0;
                    MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.Instance;
                    Dictionary<int, double> materialThicknessValue = materialThicknessDataProvider.GetMaterialThicknessValue(configurationSettings.MaterialThicknessId);
                    if (materialThicknessValue.Count > 0)
                    {
                        num = materialThicknessValue.Values.First();
                    }
                    txtMetarialType.Text = materialName;
                    txtAmperage.Text = materialTypeName;
                    string empty = string.Empty;
                    string empty2 = string.Empty;
                    if (configurationSettings.MeasurementUnit == CommonEnums.EMeasurementUnit.MM)
                    {
                        empty = $"{ConfigMeasurementUnitConverter.MmToInch(configurationSettings.SheetWidth)} {CommonEnums.EMeasurementUnit.INCH}";
                        empty2 = $"{ConfigMeasurementUnitConverter.MmToInch(configurationSettings.SheetHeight)} {CommonEnums.EMeasurementUnit.INCH}";
                    }
                    else
                    {
                        empty = $"{ConfigMeasurementUnitConverter.InchToMm(configurationSettings.SheetWidth)} {CommonEnums.EMeasurementUnit.MM}";
                        empty2 = $"{ConfigMeasurementUnitConverter.InchToMm(configurationSettings.SheetHeight)} {CommonEnums.EMeasurementUnit.MM}";
                    }
                    _ = $"{configurationSettings.SheetWidth} {CommonEnums.EMeasurementUnit.MM}";
                    _ = $"{configurationSettings.SheetHeight} {CommonEnums.EMeasurementUnit.MM}";
                    txtSheetSize.Text = $"{configurationSettings.SheetWidth} {configurationSettings.MeasurementUnit} X {configurationSettings.SheetHeight} {configurationSettings.MeasurementUnit.ToString() + Environment.NewLine}({empty} X {empty2})";
                    string empty3 = string.Empty;
                    empty3 = (configurationSettings.MeasurementUnit != CommonEnums.EMeasurementUnit.MM) ? $"{ConfigMeasurementUnitConverter.InchToMm(num)} {CommonEnums.EMeasurementUnit.MM}" : $"{ConfigMeasurementUnitConverter.MmToInch(num)} {CommonEnums.EMeasurementUnit.INCH}";
                    txtSheetThicness.Text = $"{num} {configurationSettings.MeasurementUnit} ({empty3})";
                }
                _ = ValidateInputs();
                StartPreviewRefresh(isInitialLoad: true);
                dispatcherTimer.Start();
            }
            catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
            {
                ExceptionHelper.LogError(ex);
            }
        }

        private void UpdatePreviewTheme()
        {
            if (this.TryFindResource("ThemeText", out object? value) && value is ISolidColorBrush brush)
            {
                viewPort.CoordinateSystemLabelForeground = brush.Color;
            }
        }

        private void InputKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key != Key.Escape)
            {
                return;
            }

            e.Handled = true;
            RequestClose();
        }

        private void OnPreviewClick(object sender, RoutedEventArgs e)
        {
            if (isInitialized)
            {
                StartPreviewRefresh();
            }
        }

        private async void OnApplyClick(object sender, RoutedEventArgs e)
        {
            await Apply().ConfigureAwait(true);
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            RequestClose();
        }

        private void RequestClose()
        {
            if (TryClose())
            {
                Finished?.Invoke();
            }
        }

        private void OnTopAngleMouseDown(object sender, PointerPressedEventArgs e)
        {
            FocusProperty(tbTopAngle, txtTopAngle, "Top_Bevel_Angle");
        }

        private void OnTopHeightMouseDown(object sender, PointerPressedEventArgs e)
        {
            FocusProperty(tbTopHeight, txtTopHeight, "Top_Bevel_Height");
        }

        private void OnSideHeightMouseDown(object sender, PointerPressedEventArgs e)
        {
            FocusProperty(tbSideHeight, txtSideHeight, "Side_Height");
        }

        private void OnBottomAngleMouseDown(object sender, PointerPressedEventArgs e)
        {
            FocusProperty(tbBottomAngle, txtBottomAngle, "Bottom_Bevel_Angle");
        }

        private void OnBottomHeightMouseDown(object sender, PointerPressedEventArgs e)
        {
            FocusProperty(tbBottomHeight, txtBottomHeight, "Bottom_Bevel_Height");
        }

        private void OnModeMouseDown(object sender, PointerPressedEventArgs e)
        {
            FocusProperty(tbMode, ddlMode, "Bevel_Mode");
        }

        internal bool TryClose()
        {
            dispatcherTimer.Stop();
            closePending = true;
            return task is not { IsCompleted: false };
        }

        internal async Task ReleasePreview()
        {
            _ = TryClose();
            if (task != null)
            {
                await task.ConfigureAwait(true);
            }

            Preview3DBevelHelper.Dispose();
            viewPort.Dispose();
            txtTopAngle.TextChanging -= OnBevelTextChanging;
            txtTopHeight.TextChanging -= OnBevelTextChanging;
            txtBottomAngle.TextChanging -= OnBevelTextChanging;
            txtBottomHeight.TextChanging -= OnBevelTextChanging;
        }

        private void OnTopAngleGotFocus(object sender, RoutedEventArgs e)
        {
            HighlightProperty(tbTopAngle, "Top_Bevel_Angle");
        }

        private void OnTopHeightGotFocus(object sender, RoutedEventArgs e)
        {
            HighlightProperty(tbTopHeight, "Top_Bevel_Height");
        }

        private void OnSideHeightGotFocus(object sender, RoutedEventArgs e)
        {
            HighlightProperty(tbSideHeight, "Side_Height");
        }

        private void OnBottomAngleGotFocus(object sender, RoutedEventArgs e)
        {
            HighlightProperty(tbBottomAngle, "Bottom_Bevel_Angle");
        }

        private void OnBottomHeightGotFocus(object sender, RoutedEventArgs e)
        {
            HighlightProperty(tbBottomHeight, "Bottom_Bevel_Height");
        }

        private void OnDdlModeGotFocus(object sender, RoutedEventArgs e)
        {
            HighlightProperty(tbMode, "Bevel_Mode");
        }

        private void OnDdlModeSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isInitialized && ddlMode != null && ddlMode.SelectedIndex >= 0)
            {
                SetApplyEnabled(enabled: false);
                _ = ValidateInputs();
            }
        }

        private new void TextInput(object? sender, TextInputEventArgs e)
        {
            if (sender is not TextBox field)
            {
                return;
            }
            string text = field.Text ?? string.Empty;
            int start = Math.Min(field.SelectionStart, field.SelectionEnd);
            int length = Math.Abs(field.SelectionEnd - field.SelectionStart);
            e.Handled = !IsNumber(text.Remove(start, length).Insert(start, e.Text ?? string.Empty));
        }

        private static bool IsNumber(string text)
        {
            return double.TryParse(text, out _);
        }

        private void InitializeCuttingSequence(BevelCuttingSequence? cuttingSequence)
        {
            isInitialized = true;
            warnOnEdgeDistortion = true;
            continueWithDistortion = true;
            ucBevelCuttingSequence.Configuration = configuration;
            BevelCuttingSequence? sequence = cuttingSequence ?? partCanvas.CuttingSequence;
            if (sequence != null)
            {
                ucBevelCuttingSequence.CuttingSequence = new BevelCuttingSequence(sequence.First, sequence.Second, sequence.Third);
            }

            SubscribePreviewTimer();
        }

        private void SetApplyEnabled(bool enabled)
        {
            if (btnApply != null)
            {
                btnApply.IsEnabled = enabled;
            }
        }

        private async Task Apply()
        {
            if (applying || closePending || !btnApply.IsEnabled)
            {
                return;
            }

            applying = true;
            try
            {
                if (!IsBevelPossible())
                {
                    await ShowInvalidBevel().ConfigureAwait(true);
                    return;
                }

                BevelScopePreview.Operation preview = ddlMode.SelectedIndex == 2 ? BevelScopePreview.Operation.AllEdges : BevelScopePreview.Operation.InnerEdge;
                CommonEnums.ApplyOperationMode scope = await partCanvas.SelectPartScope(CommonEnums.ApplyOperationMode.Cancel, preview,
                    TopLevel.GetTopLevel(this) as Window).ConfigureAwait(true);
                if (scope == CommonEnums.ApplyOperationMode.Cancel || closePending)
                {
                    return;
                }

                BevelOffsetInput.TopAngle = txtTopAngle.Text.ConvertToDoubleSafe();
                BevelOffsetInput.TopHeight = txtTopHeight.Text.ConvertToDoubleSafe();
                BevelOffsetInput.SideHeight = txtSideHeight.Text.ConvertToDoubleSafe();
                BevelOffsetInput.BottomAngle = txtBottomAngle.Text.ConvertToDoubleSafe();
                BevelOffsetInput.BottomHeight = txtBottomHeight.Text.ConvertToDoubleSafe();
                BevelOffsetInput.Mode = ddlMode.SelectedIndex;
                ucBevelCuttingSequence.SaveBevelCuttingSequesnce();
                partCanvas.CuttingSequence = ucBevelCuttingSequence.CuttingSequence;
                ApplyOperationMode = scope;
                Finished?.Invoke();
            }
            finally
            {
                applying = false;
            }
        }

        private void FocusProperty(TextBlock label, Control control, string resourceName)
        {
            _ = control.Focus();
            HighlightProperty(label, resourceName);
        }

        private void HighlightProperty(TextBlock selected, string resourceName)
        {
            foreach (TextBlock label in new[] { tbTopAngle, tbTopHeight, tbSideHeight, tbBottomAngle, tbBottomHeight, tbMode })
            {
                label.Classes.Set("bevel-focused", label == selected);
            }

            tbPropertyName.Text = Resources[resourceName]?.ToString();
        }

        private void OnBevelTextChanging(object? sender, TextChangingEventArgs e)
        {
            SetApplyEnabled(enabled: false);
            if (ValidateInputs())
            {
                previewOutdated = true;
                RestartPreviewTimer();
            }
        }

        private bool ValidateInputs()
        {
            if (!isInitialized)
            {
                return false;
            }
            if (txtTopAngle != null && txtTopHeight != null && txtSideHeight != null && txtBottomAngle != null && txtBottomHeight != null && ddlMode != null)
            {
                bevelMode = ddlMode.SelectedIndex;
                double num = txtTopAngle.Text.ConvertToDoubleSafe();
                double num2 = txtBottomAngle.Text.ConvertToDoubleSafe();
                if (num is >= 0.0 and <= 45.0)
                {
                    if (num2 is >= 0.0 and <= 45.0)
                    {
                        topAngle = num % 360.0;
                        bottomAngle = num2 % 360.0;
                        double num3 = txtTopHeight.Text.ConvertToDoubleSafe();
                        double num4 = txtBottomHeight.Text.ConvertToDoubleSafe();
                        double num5 = (sheetThickness - (num3 + num4)).RoundToSystemPrecision();
                        if (num5 < 0.0)
                        {
                            txtTopHeight.Text = topHeight.ToString(CultureInfo.CurrentCulture);
                            txtBottomHeight.Text = bottomHeight.ToString(CultureInfo.CurrentCulture);
                            return false;
                        }
                        topHeight = num3;
                        bottomHeight = num4;
                        sideHeight = sheetThickness - (topHeight + bottomHeight);
                        txtSideHeight.Text = sideHeight.RoundToSmallPrecision().ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    txtBottomAngle.Text = bottomAngle.ToString(CultureInfo.CurrentCulture);
                    return false;
                }
                txtTopAngle.Text = topAngle.ToString(CultureInfo.CurrentCulture);
                return false;
            }
            return false;
        }

        private void StartPreviewRefresh(bool isInitialLoad = false)
        {
            if (!closePending && (task == null || task.IsCompleted))
            {
                task = RefreshPreview(isInitialLoad);
            }
        }

        private async Task RefreshPreview(bool isInitialLoad)
        {
            previewOutdated = false;
            if (isInitialLoad && !Classes.Contains("touch"))
            {
                _ = txtTopAngle.Focus();
            }

            BevelVGroove? input = isInitialLoad ? null : new BevelVGroove
            {
                TopAngle = topAngle,
                TopHeight = topHeight,
                SideHeight = sideHeight,
                BottomAngle = bottomAngle,
                BottomHeight = bottomHeight,
                AppliedOn = bevelMode
            };
            try
            {
                await Task.Run(() => GeneratePreview(input)).ConfigureAwait(true);
                if (closePending || previewOutdated)
                {
                    return;
                }

                if (!IsBevelPossible())
                {
                    await ShowInvalidBevel().ConfigureAwait(true);
                    return;
                }
                if (!await AcceptEdgeDistortion().ConfigureAwait(true) || closePending)
                {
                    return;
                }

                if (previewMeshes is not { } meshes)
                {
                    return;
                }

                ClearPreviewMeshes();
                foreach (SceneMesh item in meshes)
                {
                    viewPort.AddMesh(item, CurrentMaterial);
                }

                viewPort.ZoomExtents();
                viewPort.UpdateFrame();
                SetApplyEnabled(enabled: true);
            }
            catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
            {
                ExceptionHelper.LogError(ex);
            }
            finally
            {
                previewMeshes = null;
                if (closePending)
                {
                    Dispatcher.UIThread.Post(() => Finished?.Invoke());
                }
            }
        }

        private void GeneratePreview(BevelVGroove? input)
        {
            if (input != null)
            {
                Preview3DBevelHelper.GeneratePreviewDataOnDemand(input);
            }

            if (IsBevelPossible())
            {
                LoadPreviewMeshes();
            }
        }

        private Task ShowInvalidBevel()
        {
            bool topFailed = !Preview3DBevelHelper.IsTopBevelProper;
            string? message = topFailed
                ? BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Top, topHeight, topAngle)
                : BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Bottom, bottomHeight, bottomAngle);
            message ??= CommonFunction.GetUIMessage(topFailed
                ? "TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"
                : "BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS");
            return ShowMessage(new DialogMessage(message, MessageBoxButtons.Ok, MessageBoxIcon.Warning));
        }

        private static bool IsBevelPossible()
        {
            return Preview3DBevelHelper.IsTopBevelProper && Preview3DBevelHelper.IsBottomBevelProper;
        }

        private async Task<bool> AcceptEdgeDistortion()
        {
            return !warnOnEdgeDistortion ? continueWithDistortion : Preview3DBevelHelper.ValidAdjacentEdges || await ConfirmBevelDistortion().ConfigureAwait(true);
        }

        private async Task<bool> ConfirmBevelDistortion()
        {
            string message = CommonFunction.GetUIMessage("BEVEL_SHAPE_DISTORT_DUE_TO_SELECTED_BEVEL_EDGES") + " " +
                CommonFunction.GetUIMessage("DO_YOU_WANT_TO_CONTINUE");
            DialogMessage confirmation = new(message, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                CommonFunction.GetUIMessage("DO_NOT_SHOW_THIS_MESSAGE_AGAIN"));
            await ShowMessage(confirmation).ConfigureAwait(true);
            continueWithDistortion = confirmation.Outcome == CommonEnums.MessageBoxResult.Yes;
            warnOnEdgeDistortion = !confirmation.IsDoNotShowChecked;
            return continueWithDistortion;
        }

        private async Task ShowMessage(DialogMessage message)
        {
            string title = CommonFunction.GetUIMessage("BEVEL");
            if (PresentMessage != null)
            {
                await PresentMessage(message, title).ConfigureAwait(true);
            }
            else if (TopLevel.GetTopLevel(this) is Window owner)
            {
                MessageBoxWindow dialog = new(message, title);
                DialogHelper.ApplyDialogResources(dialog);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
            }
        }

        private void CreatePreviewMaterial()
        {
            CurrentMaterial = new SceneMaterial(SceneMaterial.LinearRgb(Colors.LightPink), default, default, 0);
        }

        private void ClearPreviewMeshes()
        {
            viewPort.Meshes.Clear();
        }

        private void LoadPreviewMeshes()
        {
            previewMeshes = Preview3DBevelHelper.Get3DMeshGeometries();
        }

        private void SubscribePreviewTimer()
        {
            dispatcherTimer.Tick += OnPreviewTimerTick;
        }

        private void RestartPreviewTimer()
        {
            dispatcherTimer.Stop();
            dispatcherTimer.Start();
        }

        private void OnPreviewTimerTick(object? sender, EventArgs e)
        {
            if (previewOutdated)
            {
                StartPreviewRefresh();
            }
        }
    }
}
