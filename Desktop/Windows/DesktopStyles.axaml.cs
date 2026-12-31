using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>The theme and shared control styles of the desktop application.</summary>
    internal sealed partial class DesktopStyles : Styles
    {
        public DesktopStyles()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
