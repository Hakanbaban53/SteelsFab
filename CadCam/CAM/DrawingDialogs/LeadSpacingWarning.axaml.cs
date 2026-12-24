using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class LeadSpacingWarning : UserControl
    {
        internal bool Confirmed { get; private set; }
        internal string? Title => (string?)Resources["Title"];
        internal event Action? Finished;

        public LeadSpacingWarning()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "frmleadinleadoutvalidationerrordialog");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        }

        internal void FocusCancel()
        {
            _ = btnNo.Focus();
        }

        private void OnNoClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void OnYesClick(object sender, RoutedEventArgs e)
        {
            Confirmed = true;
            Finished?.Invoke();
        }
    }
}
