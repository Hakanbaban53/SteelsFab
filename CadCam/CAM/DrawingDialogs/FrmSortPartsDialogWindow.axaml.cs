
using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal sealed partial class FrmSortPartsDialogWindow : Avalonia.Controls.Window
    {
        public FrmSortPartsDialogWindow() : this(new FrmSortPartsDialog())
        {
        }

        public FrmSortPartsDialogWindow(FrmSortPartsDialog form)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "frmsortpartsdialog");
            Content = form;
            System.ArgumentNullException.ThrowIfNull(form);
            FlowDirection = form.FlowDirection;
            form.Finished += Close;
            Closing += (_, _) => form.Finish();
            AddHandler(KeyDownEvent, (_, args) =>
            {
                if (args.Key == Avalonia.Input.Key.Escape)
                {
                    form.Finish();
                    args.Handled = true;
                }
            }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
            Closed += (_, _) => form.Finished -= Close;
        }
    }
}
