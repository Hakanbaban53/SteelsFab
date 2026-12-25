using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsFab.Desktop.Windows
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
