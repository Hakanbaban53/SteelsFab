using SteelsFab.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsFab.Desktop.Windows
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
