using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace SteelsFab.Pipe.Diagrams
{
    /// <summary>The styles of the dimension diagrams.</summary>
    internal sealed partial class DiagramStyles : Styles
    {
        public DiagramStyles()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
