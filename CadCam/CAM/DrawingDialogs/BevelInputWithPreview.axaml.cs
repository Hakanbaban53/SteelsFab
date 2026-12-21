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
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.Data.Providers;
using SteelsCAM.Localization;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    internal partial class BevelInputWithPreview : UserControl
    {
        private Configuration configuration_0;

        private bool bool_0;

        private bool bool_1;

        private bool bool_2;

        private bool bool_3;

        private CamCanvas wpfcommonCanvas_0;

        private Task task_0;

        private readonly DispatcherTimer timer_0 = new() { Interval = TimeSpan.FromMilliseconds(1200) };
        private bool closePending;
        private bool applying;

        private double double_0;

        private double double_1;

        private double double_2;

        private double double_3;

        private double double_4;

        private double double_5;

        private int int_0;



        private List<SceneMesh> list_1;
        private SceneMaterial CurrentMaterial { get; set; }

        internal string Title => (string?)Resources["Title"];
        internal CommonEnums.ApplyOperationMode ApplyOperationMode { get; private set; } = CommonEnums.ApplyOperationMode.Cancel;
        internal BevelOffsetInput BevelOffsetInput { get; private set; }
        internal event Action? Finished;
        internal Func<DialogMessage, string, Task>? PresentMessage { get; set; }

        private BevelInputWithPreview()
        {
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
        }

        internal BevelInputWithPreview(CamCanvas wpfcommonCanvas_1, BevelOffsetInput bevelOffsetInput_1, CAMShapeTool camshapeTool_0, double double_6, List<string> list_2, BevelCuttingSequence bevelCuttingSequence_0)
            : this()
        {
            try
            {
                method_3(wpfcommonCanvas_1, bevelOffsetInput_1, double_6, bevelCuttingSequence_0);
                Preview3DBevelHelper.Initialize3DPreview(wpfcommonCanvas_1, camshapeTool_0, BevelOffsetInput.Mode, double_6, list_2, configuration_0.CuttingOffset);
            }
            catch (Exception exception_)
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
                method_5(bool_7: false);
                if (configuration_0 == null)
                {
                    return;
                }

                method_17();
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
                txtTopAngle.TextChanging += txtBottomHeight_TextChanged;
                txtTopHeight.TextChanging += txtBottomHeight_TextChanged;
                txtBottomAngle.TextChanging += txtBottomHeight_TextChanged;
                txtBottomHeight.TextChanging += txtBottomHeight_TextChanged;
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
                    if (configurationSettings.MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
                    {
                        empty = $"{ConfigMeasurementUnitConverter.MmToInch(configurationSettings.SheetWidth)} {CommonEnums.eMeasurementUnit.INCH}";
                        empty2 = $"{ConfigMeasurementUnitConverter.MmToInch(configurationSettings.SheetHeight)} {CommonEnums.eMeasurementUnit.INCH}";
                    }
                    else
                    {
                        empty = $"{ConfigMeasurementUnitConverter.InchToMm(configurationSettings.SheetWidth)} {CommonEnums.eMeasurementUnit.MM}";
                        empty2 = $"{ConfigMeasurementUnitConverter.InchToMm(configurationSettings.SheetHeight)} {CommonEnums.eMeasurementUnit.MM}";
                    }
                    _ = $"{configurationSettings.SheetWidth} {CommonEnums.eMeasurementUnit.MM}";
                    _ = $"{configurationSettings.SheetHeight} {CommonEnums.eMeasurementUnit.MM}";
                    txtSheetSize.Text = $"{configurationSettings.SheetWidth} {configurationSettings.MeasurementUnit} X {configurationSettings.SheetHeight} {configurationSettings.MeasurementUnit.ToString() + Environment.NewLine}({empty} X {empty2})";
                    string empty3 = string.Empty;
                    empty3 = (configurationSettings.MeasurementUnit != CommonEnums.eMeasurementUnit.MM) ? $"{ConfigMeasurementUnitConverter.InchToMm(num)} {CommonEnums.eMeasurementUnit.MM}" : $"{ConfigMeasurementUnitConverter.MmToInch(num)} {CommonEnums.eMeasurementUnit.INCH}";
                    txtSheetThicness.Text = $"{num} {configurationSettings.MeasurementUnit} ({empty3})";
                }
                _ = method_10();
                method_11(bool_7: true);
                timer_0.Start();
            }
            catch (Exception exception_)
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

        private void btnPreview_Click(object sender, RoutedEventArgs e)
        {
            if (bool_0)
            {
                method_11();
            }
        }

        private async void btnApply_Click(object sender, RoutedEventArgs e)
        {
            await Apply().ConfigureAwait(false);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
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

        private void tbTopAngle_MouseDown(object sender, PointerPressedEventArgs e)
        {
            method_7(tbTopAngle, txtTopAngle, "Top_Bevel_Angle");
        }

        private void tbTopHeight_MouseDown(object sender, PointerPressedEventArgs e)
        {
            method_7(tbTopHeight, txtTopHeight, "Top_Bevel_Height");
        }

        private void tbSideHeight_MouseDown(object sender, PointerPressedEventArgs e)
        {
            method_7(tbSideHeight, txtSideHeight, "Side_Height");
        }

        private void tbBottomAngle_MouseDown(object sender, PointerPressedEventArgs e)
        {
            method_7(tbBottomAngle, txtBottomAngle, "Bottom_Bevel_Angle");
        }

        private void tbBottomHeight_MouseDown(object sender, PointerPressedEventArgs e)
        {
            method_7(tbBottomHeight, txtBottomHeight, "Bottom_Bevel_Height");
        }

        private void tbMode_MouseDown(object sender, PointerPressedEventArgs e)
        {
            method_7(tbMode, ddlMode, "Bevel_Mode");
        }

        internal bool TryClose()
        {
            timer_0.Stop();
            closePending = true;
            return task_0 is not { IsCompleted: false };
        }

        internal async Task ReleasePreview()
        {
            _ = TryClose();
            if (task_0 != null)
            {
                await task_0.ConfigureAwait(false);
            }

            Preview3DBevelHelper.Dispose();
            viewPort.Dispose();
            txtTopAngle.TextChanging -= txtBottomHeight_TextChanged;
            txtTopHeight.TextChanging -= txtBottomHeight_TextChanged;
            txtBottomAngle.TextChanging -= txtBottomHeight_TextChanged;
            txtBottomHeight.TextChanging -= txtBottomHeight_TextChanged;
        }

        private void txtTopAngle_GotFocus(object sender, RoutedEventArgs e)
        {
            method_8(tbTopAngle, "Top_Bevel_Angle");
        }

        private void txtTopHeight_GotFocus(object sender, RoutedEventArgs e)
        {
            method_8(tbTopHeight, "Top_Bevel_Height");
        }

        private void txtSideHeight_GotFocus(object sender, RoutedEventArgs e)
        {
            method_8(tbSideHeight, "Side_Height");
        }

        private void txtBottomAngle_GotFocus(object sender, RoutedEventArgs e)
        {
            method_8(tbBottomAngle, "Bottom_Bevel_Angle");
        }

        private void txtBottomHeight_GotFocus(object sender, RoutedEventArgs e)
        {
            method_8(tbBottomHeight, "Bottom_Bevel_Height");
        }

        private void ddlMode_GotFocus(object sender, RoutedEventArgs e)
        {
            method_8(tbMode, "Bevel_Mode");
        }

        private void ddlMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ddlMode != null && BevelOffsetInput != null && ddlMode.SelectedIndex >= 0)
            {
                method_5(bool_7: false);
                _ = method_10();
            }
        }

        private new void TextInput(object? sender, TextInputEventArgs e)
        {
            TextBox field = (TextBox)sender;
            string text = field.Text ?? string.Empty;
            int start = Math.Min(field.SelectionStart, field.SelectionEnd);
            int length = Math.Abs(field.SelectionEnd - field.SelectionStart);
            e.Handled = !method_2(text.Remove(start, length).Insert(start, e.Text ?? string.Empty));
        }

        private static bool method_2(string string_0)
        {
            return double.TryParse(string_0, out _);
        }

        private void method_3(CamCanvas wpfcommonCanvas_1, BevelOffsetInput bevelOffsetInput_1, double double_6, BevelCuttingSequence bevelCuttingSequence_0)
        {
            bool_0 = true;
            bool_1 = true;
            bool_2 = true;
            BevelOffsetInput = bevelOffsetInput_1;
            double_0 = double_6;
            wpfcommonCanvas_0 = wpfcommonCanvas_1;
            configuration_0 = wpfcommonCanvas_0.ConfigurationSettings;
            ucBevelCuttingSequence.Configuration = configuration_0;
            BevelCuttingSequence sequence = bevelCuttingSequence_0 ?? wpfcommonCanvas_0.CuttingSequence;
            if (sequence != null)
            {
                ucBevelCuttingSequence.CuttingSequence = new BevelCuttingSequence(sequence.First, sequence.Second, sequence.Third);
            }

            Method21();
        }

        private void method_5(bool bool_7)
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
                    await ShowInvalidBevel().ConfigureAwait(false);
                    return;
                }

                BevelScopePreview.Operation preview = ddlMode.SelectedIndex == 2 ? BevelScopePreview.Operation.AllEdges : BevelScopePreview.Operation.InnerEdge;
                CommonEnums.ApplyOperationMode scope = await wpfcommonCanvas_0.SelectPartScope(CommonEnums.ApplyOperationMode.Cancel, preview,
                    TopLevel.GetTopLevel(this) as Window).ConfigureAwait(false);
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

        private void method_7(TextBlock label, Control control, string resourceName)
        {
            _ = control.Focus();
            method_8(label, resourceName);
        }

        private void method_8(TextBlock selected, string resourceName)
        {
            foreach (TextBlock label in new[] { tbTopAngle, tbTopHeight, tbSideHeight, tbBottomAngle, tbBottomHeight, tbMode })
            {
                label.Classes.Set("bevel-focused", label == selected);
            }

            tbPropertyName.Text = Resources[resourceName].ToString();
        }

        private void txtBottomHeight_TextChanged(object sender, TextChangingEventArgs e)
        {
            method_5(bool_7: false);
            if (method_10())
            {
                bool_3 = true;
                method_22();
            }
        }

        private bool method_10()
        {
            if (!bool_0)
            {
                return false;
            }
            if (txtTopAngle != null && txtTopHeight != null && txtSideHeight != null && txtBottomAngle != null && txtBottomHeight != null && ddlMode != null && configuration_0 != null)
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
                        if (txtSideHeight != null)
                        {
                            txtSideHeight.Text = double_3.RoundToSmallPrecision().ToString();
                        }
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

        private void method_11(bool bool_7 = false)
        {
            if (!closePending && (task_0 == null || task_0.IsCompleted))
            {
                task_0 = method_12(bool_7);
            }
        }

        private async Task method_12(bool bool_7)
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
                await Task.Run(() => method_13(input)).ConfigureAwait(false);
                if (closePending || bool_3)
                {
                    return;
                }

                if (!Method15())
                {
                    await ShowInvalidBevel().ConfigureAwait(false);
                    return;
                }
                if (!await method_16().ConfigureAwait(false) || closePending)
                {
                    return;
                }

                method_18();
                foreach (SceneMesh item in list_1)
                {
                    viewPort.AddMesh(item, CurrentMaterial);
                }

                viewPort.ZoomExtents();
                viewPort.UpdateFrame();
                method_5(bool_7: true);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            finally
            {
                list_1?.Clear();
                if (closePending)
                {
                    Dispatcher.UIThread.Post(() => Finished?.Invoke());
                }
            }
        }

        private void method_13(BevelVGroove input)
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
            string message = topFailed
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

        private async Task<bool> method_16()
        {
            return !bool_1 ? bool_2 : Preview3DBevelHelper.ValidAdjacentEdges || await ConfirmBevelDistortion().ConfigureAwait(false);
        }

        private async Task<bool> ConfirmBevelDistortion()
        {
            string message = CommonFunction.GetUIMessage("BEVEL_SHAPE_DISTORT_DUE_TO_SELECTED_BEVEL_EDGES") + " " +
                CommonFunction.GetUIMessage("DO_YOU_WANT_TO_CONTINUE");
            DialogMessage confirmation = new(message, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                CommonFunction.GetUIMessage("DO_NOT_SHOW_THIS_MESSAGE_AGAIN"));
            await ShowMessage(confirmation).ConfigureAwait(false);
            bool_2 = confirmation.Outcome == CommonEnums.MessageBoxResult.Yes;
            bool_1 = !confirmation.IsDoNotShowChecked;
            return bool_2;
        }

        private async Task ShowMessage(DialogMessage message)
        {
            string title = CommonFunction.GetUIMessage("BEVEL");
            if (PresentMessage != null)
            {
                await PresentMessage(message, title).ConfigureAwait(false);
            }
            else if (TopLevel.GetTopLevel(this) is Window owner)
            {
                FrmMessageBoxExtended dialog = new(message, title);
                DialogHelper.ApplyDialogResources(dialog);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(false);
            }
        }

        private void method_17()
        {
            CurrentMaterial = new SceneMaterial(SceneMaterial.LinearRgb(Colors.LightPink), default, default, 0);
        }

        private void method_18()
        {
            viewPort.Meshes.Clear();
        }

        private void Method19()
        {
            list_1 = Preview3DBevelHelper.Get3DMeshGeometries();
        }

        private void Method21()
        {
            timer_0.Tick += Timer0Tick;
        }

        private void method_22()
        {
            timer_0.Stop();
            timer_0.Start();
        }

        private void Timer0Tick(object? sender, EventArgs e)
        {
            if (bool_3)
            {
                method_11();
            }
        }
    }
}
