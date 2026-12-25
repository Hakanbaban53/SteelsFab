using SteelsFab.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmConsumableCostManagement : Window
    {
        public FrmConsumableCostManagement() : this(new ConsumableCostForm())
        {
        }

        internal FrmConsumableCostManagement(ConsumableCostForm form)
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
