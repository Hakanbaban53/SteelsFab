using SteelsCAM.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmDeleteBevelInputDialog : Window
    {
        internal FrmDeleteBevelInputDialog(DeleteBevelInput form)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            Title = form.Title;
            Content = form;
            FlowDirection = form.FlowDirection;
            Opened += (_, _) => form.FocusType();
            form.Finished += Close;
            Closed += (_, _) => form.Finished -= Close;
        }
    }
}
