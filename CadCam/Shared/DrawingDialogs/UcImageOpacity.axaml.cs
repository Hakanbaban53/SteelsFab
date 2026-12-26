using System;
using System.Globalization;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcImageOpacity : UserControl
    {
        public delegate void ImageOpacitySliderValueChangedDelegate(double opacity);
        public delegate void ApplyResetImageOpacityDelegate(bool apply);

        public event ImageOpacitySliderValueChangedDelegate? HandleImageOpacitySliderValueChanged;
        public event ApplyResetImageOpacityDelegate? HandleApplyResetImageOpacityDelegate;

        public UcImageOpacity()
        {
            InitializeComponent();
            SetLanguangeDictionary();
        }

        public void SetLanguangeDictionary()
        {
            lblImageOpacity.Text = LocalizedText.Get("Wpf.ucimageopacity.ImageOpacity");
            lblPercentage.Text = Math.Round(sliderOpacity.Value * 100.0, 2).ToString(CultureInfo.CurrentCulture);
            AutomationProperties.SetName(sliderOpacity, lblImageOpacity.Text);
            btnApply.Content = LocalizedText.Get("Wpf.ucimageopacity.Apply");
            btnReset.Content = LocalizedText.Get("Wpf.ucimageopacity.Reset");
        }

        private void OnOpacityChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            if (lblPercentage != null)
            {
                lblPercentage.Text = Math.Round(e.NewValue * 100.0, 2).ToString(CultureInfo.CurrentCulture);
            }

            if (btnReset != null)
            {
                btnReset.IsEnabled = true;
            }

            HandleImageOpacitySliderValueChanged?.Invoke(e.NewValue);
        }

        private void OnApplyClick(object sender, RoutedEventArgs e)
        {
            btnReset.IsEnabled = false;
            HandleApplyResetImageOpacityDelegate?.Invoke(true);
        }

        private void OnResetClick(object sender, RoutedEventArgs e)
        {
            btnReset.IsEnabled = false;
            HandleApplyResetImageOpacityDelegate?.Invoke(false);
        }

        public void SetSliderValue(double opacity)
        {
            sliderOpacity.Value = opacity;
            btnReset.IsEnabled = false;
        }
    }
}
