using Avalonia.Controls;
using SteelsCAM.CadCam;

namespace SteelsCAM.Desktop
{
    internal partial class MaterialManagementWindow : Window
    {
        internal MaterialManagementWindow(MaterialManagement form)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            Content = form;
            Title = form.Title;
            FlowDirection = form.FlowDirection;
            form.Finished += Close;
            Closed += (_, _) => form.Finished -= Close;
        }
    }
}
