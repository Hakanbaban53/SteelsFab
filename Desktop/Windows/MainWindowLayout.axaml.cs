using Avalonia.Controls;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWindowLayout : UserControl
    {
        public MainWindowLayout()
        {
            InitializeComponent();
        }

        internal void PlaceSideTools(bool phone)
        {
            Grid.SetRow(SideToolsHost, phone ? 1 : 0);
            Grid.SetColumnSpan(SideToolsHost, phone ? 2 : 1);
        }
    }
}
