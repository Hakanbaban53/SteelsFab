using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    internal partial class LoopSettingForm : UserControl
    {
        private readonly LoopSetting loopSetting;

        internal bool Accepted { get; private set; }
        internal event Action? Finished;
        internal static string Title => LocalizedText.Get("Wpf.frmloopsettingdialog.LoopCutSettingDialog");

        internal LoopSettingForm(LoopSetting loopSetting)
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "frmloopsettingdialog");
            this.loopSetting = loopSetting;
            txtRadius.Text = loopSetting.Radius.ToString(CultureInfo.CurrentCulture);
            rbtnStrategy1.IsChecked = loopSetting.IsArc;
            rbtnStrategy2.IsChecked = !loopSetting.IsArc;
            txtRadius.AddHandler(TextInputEvent, txtRadius_PreviewTextInput, RoutingStrategies.Tunnel);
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

        private void btnOk_Click(object sender, RoutedEventArgs e)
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

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void txtRadius_PreviewTextInput(object? sender, TextInputEventArgs e)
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

        private void txtRadius_LostKeyboardFocus(object sender, RoutedEventArgs e)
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
