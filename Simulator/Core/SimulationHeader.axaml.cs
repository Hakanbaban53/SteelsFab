using Avalonia.Controls;

namespace SteelsFab.Simulator.Core
{
    internal partial class SimulationHeader : UserControl
    {
        public SimulationHeader()
        {
            InitializeComponent();
        }

        internal void SetLayout(bool compact, bool shortHeader)
        {
            Classes.Set("compact", compact);
            Classes.Set("short", shortHeader);
        }
    }
}
