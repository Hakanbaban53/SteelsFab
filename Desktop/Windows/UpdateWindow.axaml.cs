using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.Desktop.Windows
{
    internal partial class UpdateWindow : Window
    {
        internal UpdateWindow(AppUpdater updater)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            UpdateContent content = new(updater);
            Content = content;
            Title = content.Title;
            FlowDirection = content.FlowDirection;
            content.Finished += Close;
            Opened += (_, _) => content.FocusAction();
        }
    }
}
