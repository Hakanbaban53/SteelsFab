using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls
{
    public partial class UcButtonsControl : UserControl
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

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            _ = btnOk.Focus();
            OnOkButtonClcik?.Invoke();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            OnCancelButtonClcik?.Invoke();
        }
    }
}
