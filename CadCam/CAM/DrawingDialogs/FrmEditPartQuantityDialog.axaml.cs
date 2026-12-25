using SteelsFab.CadCam.Shared.Core;
using Avalonia.Controls;
using SteelsFab.CadCam.CAM.Parts;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmEditPartQuantityDialog : Window
    {
        private readonly EditPartQuantityForm form;

        public bool IsCancel => form.IsCancel;
        public IPartInfo PartInfo => form.PartInfo;

        public FrmEditPartQuantityDialog() : this(new EditPartQuantityForm())
        {
        }

        public FrmEditPartQuantityDialog(IPartInfo partInfo) : this(new EditPartQuantityForm(partInfo))
        {
        }

        internal FrmEditPartQuantityDialog(EditPartQuantityForm form)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "frmeditpartquantitydialog");
            this.form = form;
            Content = form;
            FlowDirection = form.FlowDirection;
            form.Finished += Close;
        }
    }
}
