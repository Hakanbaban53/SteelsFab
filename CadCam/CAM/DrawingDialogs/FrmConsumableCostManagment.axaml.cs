using SteelsCAM.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmConsumableCostManagment : Window
    {
        public FrmConsumableCostManagment() : this(new ConsumableCostForm())
        {
        }

        internal FrmConsumableCostManagment(ConsumableCostForm form)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            Content = form;
            Title = form.Title;
            FlowDirection = form.FlowDirection;
            form.Finished += Close;
            Opened += (_, _) => form.FocusCurrency();
            Closed += (_, _) => form.Finished -= Close;
        }
    }
}
