using Avalonia;
using Avalonia.Controls;

namespace SteelsCAM.Simulator.Core
{
    internal partial class SimulationHeader : UserControl
    {
        public SimulationHeader()
        {
            InitializeComponent();
        }

        internal void SetLayout(bool compactMetadata, bool shortHeader)
        {
            Classes.Set("short", shortHeader);
            DockPanel.SetDock(HeaderMetadata, compactMetadata ? Dock.Bottom : Dock.Right);
            HeaderMetadata.Margin = compactMetadata && !shortHeader ? new Thickness(0, 5, 0, 0) : default;
        }
    }
}
