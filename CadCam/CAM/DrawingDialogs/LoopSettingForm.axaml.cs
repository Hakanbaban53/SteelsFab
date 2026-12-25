using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class LoopSettingForm : UserControl
    {
        private readonly LoopSetting loopSetting;

        internal bool Accepted { get; private set; }
        internal event Action? Finished;
        internal static string? Title => LocalizedText.Get("Wpf.frmloopsettingdialog.LoopCutSettingDialog");

        internal LoopSettingForm(LoopSetting loopSetting)
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "frmloopsettingdialog");
            this.loopSetting = loopSetting;
            txtRadius.Text = loopSetting.Radius.ToString(CultureInfo.CurrentCulture);
            rbtnStrategy1.IsChecked = loopSetting.IsArc;
            rbtnStrategy2.IsChecked = !loopSetting.IsArc;
            txtRadius.AddHandler(TextInputEvent, OnRadiusTextInput, RoutingStrategies.Tunnel);
        }

        internal void FocusRadius()
        {
            _ = txtRadius.Focus();
        }

        internal void FocusCancel()
        {
            _ = btnCancel.Focus();
        }

        internal void SetShortLayout(bool isShort)
        {
            Classes.Set("short", isShort);
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(txtRadius.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double radius)
                || !double.IsFinite(radius) || radius < 0)
            {
                DialogHelper.ReportInvalidNumber(txtRadius);
                return;
            }
            loopSetting.IsArc = rbtnStrategy1.IsChecked == true;
            loopSetting.Radius = radius;
            Accepted = true;
            Finished?.Invoke();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void OnRadiusTextInput(object? sender, TextInputEventArgs e)
        {
            if (e.Text is not { Length: > 0 } text)
            {
                return;
            }

            string separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            foreach (char character in text)
            {
                if (!char.IsDigit(character) && !separator.Contains(character, StringComparison.Ordinal))
                {
                    e.Handled = true;
                    break;
                }
            }
        }

        private void OnRadiusLostKeyboardFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtRadius.Text))
            {
                txtRadius.Text = "0";
            }
        }

        private void Radius_TextChanged(object sender, TextChangedEventArgs e)
        {
            DialogHelper.ClearInvalidNumber((TextBox)sender);
        }
    }
}
