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

        private bool bool_0;

        private bool bool_1;

        private bool bool_2;

        private bool bool_3;

        private readonly CamCanvas wpfcommonCanvas_0;

        private Task? task;

        private readonly DispatcherTimer dispatcherTimer = new() { Interval = TimeSpan.FromMilliseconds(1200) };
        private bool closePending;
        private bool applying;

        private readonly double double_0;

        private double double_1;

        private double double_2;

        private double double_3;

        private double double_4;

        private double double_5;

        private int int_0;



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
            wpfcommonCanvas_0 = canvas;
            configuration = canvas.ConfigurationSettings;
            BevelOffsetInput = input;
            double_0 = thickness;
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
                Preview3DBevelHelper.Initialize3DPreview(canvas, part, input.Mode, thickness, edgeIds, configuration.CuttingOffset);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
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
                Method5(bool_7: false);
                Method17();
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
                if (wpfcommonCanvas_0 != null)
                {
                    Configuration configurationSettings = wpfcommonCanvas_0.ConfigurationSettings;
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
                _ = Method10();
                Method11(bool_7: true);
                dispatcherTimer.Start();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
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
            if (bool_0)
            {
                Method11();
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
            if (bool_0 && ddlMode != null && ddlMode.SelectedIndex >= 0)
            {
                Method5(bool_7: false);
                _ = Method10();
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
            e.Handled = !Method2(text.Remove(start, length).Insert(start, e.Text ?? string.Empty));
        }

        private static bool Method2(string string_0)
        {
            return double.TryParse(string_0, out _);
        }

        private void InitializeCuttingSequence(BevelCuttingSequence? cuttingSequence)
        {
            bool_0 = true;
            bool_1 = true;
            bool_2 = true;
            ucBevelCuttingSequence.Configuration = configuration;
            BevelCuttingSequence? sequence = cuttingSequence ?? wpfcommonCanvas_0.CuttingSequence;
            if (sequence != null)
            {
                ucBevelCuttingSequence.CuttingSequence = new BevelCuttingSequence(sequence.First, sequence.Second, sequence.Third);
            }

            Method21();
        }

        private void Method5(bool bool_7)
        {
            if (btnApply != null)
            {
                btnApply.IsEnabled = bool_7;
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
                if (!Method15())
                {
                    await ShowInvalidBevel().ConfigureAwait(true);
                    return;
                }

                BevelScopePreview.Operation preview = ddlMode.SelectedIndex == 2 ? BevelScopePreview.Operation.AllEdges : BevelScopePreview.Operation.InnerEdge;
                CommonEnums.ApplyOperationMode scope = await wpfcommonCanvas_0.SelectPartScope(CommonEnums.ApplyOperationMode.Cancel, preview,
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
                wpfcommonCanvas_0.CuttingSequence = ucBevelCuttingSequence.CuttingSequence;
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
            Method5(bool_7: false);
            if (Method10())
            {
                bool_3 = true;
                Method22();
            }
        }

        private bool Method10()
        {
            if (!bool_0)
            {
                return false;
            }
            if (txtTopAngle != null && txtTopHeight != null && txtSideHeight != null && txtBottomAngle != null && txtBottomHeight != null && ddlMode != null)
            {
                int_0 = ddlMode.SelectedIndex;
                double num = txtTopAngle.Text.ConvertToDoubleSafe();
                double num2 = txtBottomAngle.Text.ConvertToDoubleSafe();
                if (num is >= 0.0 and <= 45.0)
                {
                    if (num2 is >= 0.0 and <= 45.0)
                    {
                        double_1 = num % 360.0;
                        double_4 = num2 % 360.0;
                        double num3 = txtTopHeight.Text.ConvertToDoubleSafe();
                        double num4 = txtBottomHeight.Text.ConvertToDoubleSafe();
                        double num5 = (double_0 - (num3 + num4)).RoundToSystemPrecision();
                        if (num5 < 0.0)
                        {
                            txtTopHeight.Text = double_2.ToString(CultureInfo.CurrentCulture);
                            txtBottomHeight.Text = double_5.ToString(CultureInfo.CurrentCulture);
                            return false;
                        }
                        double_2 = num3;
                        double_5 = num4;
                        double_3 = double_0 - (double_2 + double_5);
                        txtSideHeight.Text = double_3.RoundToSmallPrecision().ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    txtBottomAngle.Text = double_4.ToString(CultureInfo.CurrentCulture);
                    return false;
                }
                txtTopAngle.Text = double_1.ToString(CultureInfo.CurrentCulture);
                return false;
            }
            return false;
        }

        private void Method11(bool bool_7 = false)
        {
            if (!closePending && (task == null || task.IsCompleted))
            {
                task = RefreshPreview(bool_7);
            }
        }

        private async Task RefreshPreview(bool bool_7)
        {
            bool_3 = false;
            if (bool_7 && !Classes.Contains("touch"))
            {
                _ = txtTopAngle.Focus();
            }

            BevelVGroove? input = bool_7 ? null : new BevelVGroove
            {
                TopAngle = double_1,
                TopHeight = double_2,
                SideHeight = double_3,
                BottomAngle = double_4,
                BottomHeight = double_5,
                AppliedOn = int_0
            };
            try
            {
                await Task.Run(() => Method13(input)).ConfigureAwait(true);
                if (closePending || bool_3)
                {
                    return;
                }

                if (!Method15())
                {
                    await ShowInvalidBevel().ConfigureAwait(true);
                    return;
                }
                if (!await Method16().ConfigureAwait(true) || closePending)
                {
                    return;
                }

                if (previewMeshes is not { } meshes)
                {
                    return;
                }

                Method18();
                foreach (SceneMesh item in meshes)
                {
                    viewPort.AddMesh(item, CurrentMaterial);
                }

                viewPort.ZoomExtents();
                viewPort.UpdateFrame();
                Method5(bool_7: true);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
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

        private void Method13(BevelVGroove? input)
        {
            if (input != null)
            {
                Preview3DBevelHelper.GeneratePreviewDataOnDemand(input);
            }

            if (Method15())
            {
                Method19();
            }
        }

        private Task ShowInvalidBevel()
        {
            bool topFailed = !Preview3DBevelHelper.IsTopBevelProper;
            string? message = topFailed
                ? BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Top, double_2, double_1)
                : BevelOffsetLimit.GetTooSmallOffsetMessage(BevelCuttingType.Bottom, double_5, double_4);
            message ??= CommonFunction.GetUIMessage(topFailed
                ? "TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"
                : "BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS");
            return ShowMessage(new DialogMessage(message, MessageBoxButtons.Ok, MessageBoxIcon.Warning));
        }

        private static bool Method15()
        {
            return Preview3DBevelHelper.IsTopBevelProper && Preview3DBevelHelper.IsBottomBevelProper;
        }

        private async Task<bool> Method16()
        {
            return !bool_1 ? bool_2 : Preview3DBevelHelper.ValidAdjacentEdges || await ConfirmBevelDistortion().ConfigureAwait(true);
        }

        private async Task<bool> ConfirmBevelDistortion()
        {
            string message = CommonFunction.GetUIMessage("BEVEL_SHAPE_DISTORT_DUE_TO_SELECTED_BEVEL_EDGES") + " " +
                CommonFunction.GetUIMessage("DO_YOU_WANT_TO_CONTINUE");
            DialogMessage confirmation = new(message, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                CommonFunction.GetUIMessage("DO_NOT_SHOW_THIS_MESSAGE_AGAIN"));
            await ShowMessage(confirmation).ConfigureAwait(true);
            bool_2 = confirmation.Outcome == CommonEnums.MessageBoxResult.Yes;
            bool_1 = !confirmation.IsDoNotShowChecked;
            return bool_2;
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

        private void Method17()
        {
            CurrentMaterial = new SceneMaterial(SceneMaterial.LinearRgb(Colors.LightPink), default, default, 0);
        }

        private void Method18()
        {
            viewPort.Meshes.Clear();
        }

        private void Method19()
        {
            previewMeshes = Preview3DBevelHelper.Get3DMeshGeometries();
        }

        private void Method21()
        {
            dispatcherTimer.Tick += Timer0Tick;
        }

        private void Method22()
        {
            dispatcherTimer.Stop();
            dispatcherTimer.Start();
        }

        private void Timer0Tick(object? sender, EventArgs e)
        {
            if (bool_3)
            {
                Method11();
            }
        }
    }
}
