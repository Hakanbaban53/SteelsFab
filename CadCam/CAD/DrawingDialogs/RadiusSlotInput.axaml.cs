using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.Base;
using System.Diagnostics;
using System;
using System.Globalization;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.DrawingDialogs
{
    internal partial class RadiusSlotInput : UserControl
    {
        private readonly RadiusSlotParameter parameter;

        internal bool Accepted { get; private set; }
        internal string? Title => (string?)Resources["Title"];
        internal event Action? Finished;
        internal Func<string, string, Task>? PresentWarning { get; set; }

        public RadiusSlotInput() : this(new RadiusSlotParameter(UnitPoint.Empty))
        {
        }

        internal RadiusSlotInput(RadiusSlotParameter parameter)
        {
            InitializeComponent();
            this.parameter = parameter;
            DataContext = parameter;
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "frmradiusslotinputdialog");
        }

        internal void FocusOuterRadius()
        {
            _ = txtOuterRadius.Focus();
        }

        internal void FocusCancel()
        {
            _ = btnNo.Focus();
        }

        private void UpdateLayout(object sender, SizeChangedEventArgs e)
        {
            bool touch = Classes.Contains("touch");
            bool compact = e.NewSize.Width < (touch ? 550 : 650);
            diagram.IsVisible = !touch || !compact || e.NewSize.Height >= 340;
            slotLayout.ColumnDefinitions[1].Width = compact ? new GridLength(0) : GridLength.Auto;
            slotLayout.RowDefinitions[1].Height = compact ? GridLength.Auto : new GridLength(0);
            slotLayout.ColumnSpacing = compact ? 0 : 12;
            slotLayout.RowSpacing = compact ? 10 : 0;
            Grid.SetColumn(radiusFields, compact ? 0 : 1);
            Grid.SetRow(radiusFields, compact ? 1 : 0);
            if (touch && e.HeightChanged && TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is PropertyInputBox field)
            {
                Dispatcher.UIThread.Post(field.BringIntoView, DispatcherPriority.Loaded);
            }
        }

        private async void Apply_Click(object sender, RoutedEventArgs e)
        {
            foreach (PropertyInputBox field in new[] { txtOuterRadius, txtInnerRadius, txtStartAngle, txtEndAngle })
            {
                if (!field.TryCommit())
                {
                    DialogHelper.ReportInvalidNumber(field);
                    return;
                }
            }

            double outer = txtOuterRadius.Text.ConvertToDoubleSafe();
            double inner = txtInnerRadius.Text.ConvertToDoubleSafe();
            double start = txtStartAngle.Text.ConvertToDoubleSafe();
            double end = txtEndAngle.Text.ConvertToDoubleSafe();
            string? error = Validate(outer, inner, start, end);
            if (error != null)
            {
                string message = (string?)Resources[error] ?? throw new UnreachableException($"{error} has no text.");
                string title = CommonFunction.GetUIMessage("INVALID");
                if (PresentWarning is { } present)
                {
                    await present(message, title).ConfigureAwait(true);
                }
                else
                {
                    _ = DialogHelper.ShowMessage(TopLevel.GetTopLevel(this) as Window, message, title,
                        CommonEnums.MessageBoxButtons.Ok, CommonEnums.MessageBoxIcon.Warning);
                }

                return;
            }

            parameter.OuterRadius = outer;
            parameter.InnerRadius = inner;
            parameter.StartAngle = start;
            parameter.EndAngle = end;
            Accepted = true;
            Finished?.Invoke();
        }

        private static string? Validate(double outer, double inner, double start, double end)
        {
            return outer.EqualsInPrecision4(0.0)
                ? "OuterRadiusIsZero"
                : inner.EqualsInPrecision4(0.0)
                ? "InnerRadiusIsZero"
                : outer.EqualsInPrecision4(inner)
                ? "BothRadiusAreSame"
                : inner.GreaterThanInP4(outer)
                ? "InnerRadiusIsMore"
                : ((start + 360.0) % 360.0).EqualsInPrecision((end + 360.0) % 360.0, 1.0)
                ? "BothAnglesAreSame" : null;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }
    }
}
