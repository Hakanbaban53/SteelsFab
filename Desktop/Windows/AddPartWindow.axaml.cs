using SteelsFab.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsFab.Desktop.Windows
{
    internal partial class AddPartWindow : Window
    {
        internal AddPartWindow(AddPart part)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            Title = part.Title;
            FlowDirection = part.FlowDirection;
            Content = part;
            Closing += (_, args) => args.Cancel = !args.IsProgrammatic && !part.CanDismiss;
        }
    }
}
