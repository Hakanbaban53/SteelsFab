using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class CamShapeError : UserControl
    {
        internal string? Title => (string?)Resources["Title"];
        internal bool EditInCad { get; private set; }
        internal event Action? Finished;

        public CamShapeError()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "frmcamshapeerrordialog");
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
            EditInCad = true;
            Finished?.Invoke();
        }
    }
}
