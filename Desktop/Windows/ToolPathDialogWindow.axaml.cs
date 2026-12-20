using Avalonia.Controls;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.Desktop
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
