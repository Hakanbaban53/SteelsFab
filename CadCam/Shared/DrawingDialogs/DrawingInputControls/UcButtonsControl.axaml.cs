using SteelsCAM.CadCam.Shared.Core;
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls
{
    internal partial class UcButtonsControl : UserControl
    {
        public static readonly StyledProperty<bool> ButtonOkIsEnableProperty =
            AvaloniaProperty.Register<UcButtonsControl, bool>(nameof(ButtonOkIsEnable), true);

        public bool ButtonOkIsEnable
        {
            get => GetValue(ButtonOkIsEnableProperty);
            set => SetValue(ButtonOkIsEnableProperty, value);
        }

        public event Action? OnOkButtonClcik;
        public event Action? OnCancelButtonClcik;

        public UcButtonsControl()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucbuttonscontrol");
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            _ = btnOk.Focus();
            OnOkButtonClcik?.Invoke();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            OnCancelButtonClcik?.Invoke();
        }
    }
}
