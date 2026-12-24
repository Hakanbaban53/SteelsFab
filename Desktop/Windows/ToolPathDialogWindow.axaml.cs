using SteelsCAM.CadCam.CAM.DrawingDialogs;
using SteelsCAM.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsCAM.Desktop.Windows
{
    internal partial class ToolPathDialogWindow : Window
    {
        public ToolPathDialogWindow() : this(new ToolPathScope())
        {
        }

        internal ToolPathDialogWindow(ToolPathScope scope)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            Title = scope.Title;
            FlowDirection = scope.FlowDirection;
            Content = scope;
            scope.Finished += Close;
        }
    }
}
