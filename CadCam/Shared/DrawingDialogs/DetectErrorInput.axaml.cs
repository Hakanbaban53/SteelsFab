using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsFab.Localization;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class DetectErrorInput : UserControl
    {
        private readonly DetectErrorInputParam input;
        private readonly bool usesInches;
        internal CommandEnums.ErrorDisplayCommandType CommandType { get; private set; }
        internal string? Title => (string?)Resources["DetectError"];
        internal event Action? Finished;

        public bool IsOkClicked { get; private set; }

        public DetectErrorInput() : this(new DetectErrorInputParam())
        {
        }

        internal DetectErrorInput(DetectErrorInputParam input)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "frmdetecterrordialog");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            this.input = input;
            DataContext = input;
            usesInches = Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.INCH;
            tbMeasurementUnit.Text = usesInches ? "in" : "mm";
            txtTolerance.Text = input.Tolerance.ToString(CultureInfo.CurrentCulture);
            txtTolerance.AddHandler(TextInputEvent, Tolerance_TextInput, RoutingStrategies.Tunnel);
            string hint = DialogHelper.FindLocalizedResource(this, "ToleranceDesc")
                ?? throw new System.InvalidOperationException("Localized resource 'ToleranceDesc' was not found.");
            txtToleranceHint.Text = usesInches
                ? hint.Replace("0.1 mm", "0.004 in", StringComparison.Ordinal).Replace("0,1 mm", "0,004 in", StringComparison.Ordinal)
                : hint;
        }

        internal void UseTouchLayout()
        {
            Classes.Add("touch");
            TextInputOptions.SetContentType(txtTolerance, TextInputContentType.Number);
        }

        internal void FocusTolerance()
        {
            _ = txtTolerance.Focus();
            txtTolerance.SelectAll();
        }

        private void OnStartDetectingClick(object sender, RoutedEventArgs e)
        {
            Complete(CommandEnums.ErrorDisplayCommandType.Detect);
        }

        private void OnFixErrorClick(object sender, RoutedEventArgs e)
        {
            Complete(CommandEnums.ErrorDisplayCommandType.Fix);
        }

        private void OnNoClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void Tolerance_TextChanged(object sender, TextChangedEventArgs e)
        {
            DialogHelper.ClearInvalidNumber((TextBox)sender);
            validationMessage.IsVisible = false;
        }

        private void Tolerance_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTolerance.Text))
            {
                txtTolerance.Text = "1";
            }
        }

        private void Tolerance_TextInput(object? sender, TextInputEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Text))
            {
                return;
            }

            string text = txtTolerance.Text ?? string.Empty;
            int start = Math.Min(txtTolerance.SelectionStart, txtTolerance.SelectionEnd);
            int length = Math.Abs(txtTolerance.SelectionStart - txtTolerance.SelectionEnd);
            string candidate = text.Remove(start, length).Insert(start, e.Text);
            string separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            e.Handled = candidate != separator && (!double.TryParse(candidate, NumberStyles.Float,
                CultureInfo.CurrentCulture, out double value) || !double.IsFinite(value) || value < 0);
        }

        private void Complete(CommandEnums.ErrorDisplayCommandType action)
        {
            if (!double.TryParse(txtTolerance.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double tolerance)
                || !double.IsFinite(tolerance) || tolerance <= 0)
            {
                DialogHelper.ReportInvalidNumber(txtTolerance);
                if (Classes.Contains("touch"))
                {
                    validationMessage.Text = LocalizedText.Get("Messages.INVALID_PROPERTY_VALUE_MESSAGE");
                    validationMessage.IsVisible = true;
                }
                return;
            }
            input.Tolerance = tolerance;
            CommandType = action;
            IsOkClicked = true;
            Finished?.Invoke();
        }
    }
}
