using Avalonia.Controls;
using Avalonia.Input;
using PropertyType = SteelsCAM.CadCam.CommonEnums.PropertyGridUserControlType;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class FrmPropertyGridDialog : Window
    {
        private readonly PropertyGridForm form;
        private readonly object input;

        public FrmPropertyGridDialog()
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
        }

        public FrmPropertyGridDialog(PropertyType type, object input, bool useApplyButton = false)
            : this(new PropertyGridForm(type, input, useApplyButton))
        {
            this.input = input;
        }

        internal FrmPropertyGridDialog(PropertyGridForm form) : this()
        {
            this.form = form;
            Title = form.Title;
            FlowDirection = form.FlowDirection;
            Content = form;
            form.Finished += Close;
            Closed += (_, _) => form.Finished -= Close;
        }

        public bool ShowModal(Window owner = null)
        {
            DialogHelper.ShowAvaloniaDialog(owner, this);
            return form?.Accepted == true;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }
    }
}
