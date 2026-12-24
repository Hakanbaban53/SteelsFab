using SteelsCAM.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsCAM.Desktop.Windows
{
    internal partial class About : Window
    {
        public About()
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "about");
            AboutContent content = new();
            FlowDirection = content.FlowDirection;
            Content = content;
            content.Finished += Close;
        }
    }
}
