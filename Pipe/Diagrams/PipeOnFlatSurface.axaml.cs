using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace SteelsFab.Pipe.Diagrams
{
    /// <summary>A dimension diagram of the pipe templates.</summary>
    internal sealed partial class PipeOnFlatSurfaceDiagram : Viewbox
    {
        public PipeOnFlatSurfaceDiagram()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
