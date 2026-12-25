using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using SteelsFab.Localization;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class CopyArrayInput : UserControl
    {
        private readonly CopyAsArrayByOptionCadInputParam inputParameters;

        internal bool Accepted { get; private set; }
        internal string? Title => (string?)Resources["Title"];
        internal event Action? Finished;

        public CopyArrayInput() : this(new CopyAsArrayByOptionCadInputParam())
        {
        }

        internal CopyArrayInput(CopyAsArrayByOptionCadInputParam inputParameters)
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "frmcopyasarraydialog");
            this.inputParameters = inputParameters;
            foreach (TextBox field in new[] { txtRowQuantity, txtColumnQuantity, txtPartQuantity,
                txtHorizontalDistance, txtVerticalDistance, txtCenterPointX, txtCenterPointY })
            {
                field.GotFocus += (_, _) => field.SelectAll();
                field.LostFocus += (_, _) =>
                {
                    if (string.IsNullOrEmpty(field.Text))
                    {
                        field.Text = IsQuantity(field) ? "1" : "0";
                    }
                };
                field.TextChanged += (_, _) =>
                {
                    DialogHelper.ClearInvalidNumber(field);
                    validationMessage.IsVisible = false;
                };
                field.AddHandler(TextInputEvent, NumericField_TextInput, RoutingStrategies.Tunnel);
            }
            LoadParameters();
        }

        private void OnNoClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void OnYesClick(object sender, RoutedEventArgs e)
        {
            Apply(pickCenter: false);
        }

        private void OnPickCenterPointClick(object sender, RoutedEventArgs e)
        {
            Apply(pickCenter: true);
        }

        internal void FocusFirstValue()
        {
            _ = (radioAsRectangularArray.IsChecked == true ? txtRowQuantity : txtPartQuantity).Focus();
        }

        internal void FocusCancel()
        {
            _ = btnNo.Focus();
        }

        internal void UpdatePickedCenter()
        {
            Accepted = false;
            txtCenterPointX.Text = inputParameters.CenterPointX.ToString(CultureInfo.CurrentCulture);
            txtCenterPointY.Text = inputParameters.CenterPointY.ToString(CultureInfo.CurrentCulture);
        }

        private void LoadParameters()
        {
            radioAsRectangularArray.IsChecked = inputParameters.IsRectangularArray;
            radioAsPolarArray.IsChecked = !inputParameters.IsRectangularArray;
            chkOrientElementsAboutAxis.IsChecked = inputParameters.IsOrientElementsAboutAxis;
            txtRowQuantity.Text = inputParameters.RowPartsQty.ToString(CultureInfo.CurrentCulture);
            txtColumnQuantity.Text = inputParameters.ColumnPartsQty.ToString(CultureInfo.CurrentCulture);
            txtHorizontalDistance.Text = inputParameters.HorizontalDistanceBetweenParts.ToString(CultureInfo.CurrentCulture);
            txtVerticalDistance.Text = inputParameters.VerticalDistanceBetweenParts.ToString(CultureInfo.CurrentCulture);
            txtPartQuantity.Text = inputParameters.PartsQty.ToString(CultureInfo.CurrentCulture);
            txtCenterPointX.Text = inputParameters.CenterPointX.ToString(CultureInfo.CurrentCulture);
            txtCenterPointY.Text = inputParameters.CenterPointY.ToString(CultureInfo.CurrentCulture);
            UpdateFields();
        }

        private void OnRadioAsPolarArrayClick(object sender, RoutedEventArgs e)
        {
            validationMessage.IsVisible = false;
            UpdateFields();
            if (!Classes.Contains("touch"))
            {
                FocusFirstValue();
            }
        }

        private void ArrayDialog_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdatePanelLayout(e.NewSize);
            if (Classes.Contains("touch") && e.HeightChanged &&
                TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is TextBox field)
            {
                Dispatcher.UIThread.Post(field.BringIntoView, DispatcherPriority.Loaded);
            }
        }

        private void UpdatePanelLayout(Size size)
        {
            const double sideBySideWidth = 520;
            const double shortHeight = 340;
            bool shortLayout = size.Width >= sideBySideWidth && size.Height < shortHeight;
            bool compact = size.Width < sideBySideWidth || shortLayout;
            bool rectangular = radioAsRectangularArray.IsChecked == true;
            rectangularDiagram.IsVisible = polarDiagram.IsVisible = !Classes.Contains("touch") || size.Height >= shortHeight;
            rectangularPanel.IsVisible = !compact || rectangular;
            polarPanel.IsVisible = !compact || !rectangular;
            rectangularPanel.Classes.Set("short", shortLayout);
            polarPanel.Classes.Set("short", shortLayout);
            Grid.SetColumn(polarPanel, compact ? 0 : 1);
            Grid.SetColumnSpan(rectangularPanel, compact ? 2 : 1);
            Grid.SetColumnSpan(polarPanel, compact ? 2 : 1);
        }

        private void UpdateFields()
        {
            bool rectangular = radioAsRectangularArray.IsChecked == true;
            UpdatePanelLayout(Bounds.Size);
            txtRowQuantity.IsEnabled = rectangular;
            txtColumnQuantity.IsEnabled = rectangular;
            txtHorizontalDistance.IsEnabled = rectangular;
            txtVerticalDistance.IsEnabled = rectangular;
            txtPartQuantity.IsEnabled = !rectangular;
            txtCenterPointX.IsEnabled = !rectangular;
            txtCenterPointY.IsEnabled = !rectangular;
            btnPickCenterPoint.IsEnabled = !rectangular;
            chkOrientElementsAboutAxis.IsEnabled = !rectangular;
        }

        private void Apply(bool pickCenter)
        {
            bool rectangular = radioAsRectangularArray.IsChecked == true;
            if (rectangular)
            {
                if (!TryReadQuantity(txtRowQuantity, out int rows)
                    || !TryReadQuantity(txtColumnQuantity, out int columns)
                    || !TryReadNumber(txtHorizontalDistance, out double horizontal)
                    || !TryReadNumber(txtVerticalDistance, out double vertical))
                {
                    return;
                }

                inputParameters.RowPartsQty = rows;
                inputParameters.ColumnPartsQty = columns;
                inputParameters.HorizontalDistanceBetweenParts = horizontal;
                inputParameters.VerticalDistanceBetweenParts = vertical;
            }
            else
            {
                if (!TryReadQuantity(txtPartQuantity, out int count)
                    || !TryReadNumber(txtCenterPointX, out double x)
                    || !TryReadNumber(txtCenterPointY, out double y))
                {
                    return;
                }

                inputParameters.PartsQty = count;
                inputParameters.CenterPointX = x;
                inputParameters.CenterPointY = y;
            }
            inputParameters.IsRectangularArray = rectangular;
            inputParameters.IsOrientElementsAboutAxis = chkOrientElementsAboutAxis.IsChecked == true;
            inputParameters.IsPcikCenterPoint = pickCenter;
            Accepted = true;
            Finished?.Invoke();
        }

        private bool IsQuantity(TextBox field)
        {
            return field == txtRowQuantity || field == txtColumnQuantity || field == txtPartQuantity;
        }

        private void NumericField_TextInput(object? sender, TextInputEventArgs e)
        {
            if (sender is not TextBox field || string.IsNullOrEmpty(e.Text))
            {
                return;
            }

            string text = field.Text ?? string.Empty;
            int first = Math.Min(field.SelectionStart, field.SelectionEnd);
            int length = Math.Abs(field.SelectionStart - field.SelectionEnd);
            string candidate = text.Remove(first, length).Insert(first, e.Text);
            if (IsQuantity(field))
            {
                e.Handled = !int.TryParse(candidate, out int count) || count <= 0;
                return;
            }
            NumberFormatInfo symbols = CultureInfo.CurrentCulture.NumberFormat;
            e.Handled = candidate != symbols.NegativeSign && candidate != symbols.NumberDecimalSeparator
                && candidate != symbols.NegativeSign + symbols.NumberDecimalSeparator
                && (!double.TryParse(candidate, out double value) || !double.IsFinite(value));
        }

        private bool TryReadQuantity(TextBox field, out int value)
        {
            if (int.TryParse(field.Text, out value) && value > 0)
            {
                return true;
            }

            ReportInvalidNumber(field);
            return false;
        }

        private bool TryReadNumber(TextBox field, out double value)
        {
            if (double.TryParse(field.Text, out value) && double.IsFinite(value))
            {
                return true;
            }

            ReportInvalidNumber(field);
            return false;
        }

        private void ReportInvalidNumber(TextBox field)
        {
            DialogHelper.ReportInvalidNumber(field);
            if (Classes.Contains("touch"))
            {
                validationMessage.Text = LocalizedText.Get("Messages.INVALID_PROPERTY_VALUE_MESSAGE");
                validationMessage.IsVisible = true;
            }
        }
    }
}
