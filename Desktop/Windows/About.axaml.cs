using SteelsFab.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsFab.Desktop.Windows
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
