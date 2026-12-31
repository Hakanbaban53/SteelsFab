using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace SteelsFab.Pipe.Diagrams
{
    /// <summary>A dimension diagram of the pipe templates.</summary>
    internal sealed partial class AxialConnectionDiagram : Viewbox
    {
        public AxialConnectionDiagram()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
