using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace SteelsFab.Simulator.Core
{
    /// <summary>The theme and shared control styles of the standalone simulator.</summary>
    internal sealed partial class SimulatorStyles : Styles
    {
        public SimulatorStyles()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
