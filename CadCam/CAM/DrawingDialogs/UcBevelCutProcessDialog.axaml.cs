using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcBevelCutProcessDialog : Window
    {
        public BevelCutProcessType SelectedBevelCutProcess { get; private set; } = BevelCutProcessType.FewPiercing;

        public UcBevelCutProcessDialog() : this(BevelCutProcessType.FewPiercing)
        {
        }

        internal UcBevelCutProcessDialog(BevelCutProcessType initialStrategy)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "ucbevelcutprocess");
            if (initialStrategy == BevelCutProcessType.OnePiercing)
            {
                rbtnOnePiercing.IsChecked = true;
            }
        }

        protected override void OnClosing(WindowClosingEventArgs e)
        {
            System.ArgumentNullException.ThrowIfNull(e);
            if (!e.IsProgrammatic && e.CloseReason is WindowCloseReason.WindowClosing or WindowCloseReason.Undefined)
            {
                e.Cancel = true;
            }

            base.OnClosing(e);
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OnFewPiercingChecked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton { IsChecked: true })
            {
                SelectedBevelCutProcess = BevelCutProcessType.FewPiercing;
            }
        }

        private void OnOnePiercingChecked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton { IsChecked: true })
            {
                SelectedBevelCutProcess = BevelCutProcessType.OnePiercing;
            }
        }
    }
}
