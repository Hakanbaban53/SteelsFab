using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace SteelsFab.Pipe.Editors
{
    /// <summary>The styles of the pipe editors.</summary>
    internal sealed partial class PipeStyles : Styles
    {
        public PipeStyles()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
