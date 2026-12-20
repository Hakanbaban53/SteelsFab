using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcBevelCutProcessDialog : Window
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
            if (!e.IsProgrammatic && e.CloseReason is WindowCloseReason.WindowClosing or WindowCloseReason.Undefined)
            {
                e.Cancel = true;
            }

            base.OnClosing(e);
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void rbtnFewPiercing_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton { IsChecked: true })
            {
                SelectedBevelCutProcess = BevelCutProcessType.FewPiercing;
            }
        }

        private void rbtnOnePiercing_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton { IsChecked: true })
            {
                SelectedBevelCutProcess = BevelCutProcessType.OnePiercing;
            }
        }
    }
}
