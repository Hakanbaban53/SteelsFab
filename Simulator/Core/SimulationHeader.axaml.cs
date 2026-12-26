using Avalonia.Controls;

namespace SteelsFab.Simulator.Core
{
    internal partial class SimulationHeader : UserControl
    {
        public SimulationHeader()
        {
            InitializeComponent();
        }

        internal void SetLayout(bool shortHeader)
        {
            Classes.Set("short", shortHeader);
        }
    }
}
