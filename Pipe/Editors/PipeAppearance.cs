using System.Drawing;
using System.Windows.Forms;
using SteelsCAM.Appearance;

namespace SteelsCAM.Pipe;

internal static class PipeAppearance
{
    internal static bool IsDark => WinFormsTheme.IsDark;

    private static ThemeColors Colors => new(IsDark);

    internal static Color Canvas => WinFormsTheme.FromRgb(Colors.Canvas);
    internal static Color Surface => WinFormsTheme.FromRgb(Colors.Surface);
    internal static Color Border => WinFormsTheme.FromRgb(Colors.Border);
    internal static Color StudioGlow => IsDark ? Color.FromArgb(33, 48, 66) : Color.FromArgb(229, 239, 250);
    internal static Color Outline => WinFormsTheme.FromRgb(Colors.Text);
    internal static Color Secondary => WinFormsTheme.FromRgb(Colors.Muted);
    internal static Color Guide => IsDark ? Color.FromArgb(80, 110, 135) : Color.FromArgb(201, 219, 232);
    internal static Color GuideReference => Color.FromArgb(255, 202, 119);
    internal static Color GuideOutline => Color.FromArgb(62, 39, 18);
    internal static Color Grid => WinFormsTheme.FromRgb(Colors.Grid);
    internal static Color Red => WinFormsTheme.FromRgb(Colors.Danger);
    internal static Color Blue => WinFormsTheme.FromRgb(Colors.Accent);
    internal static Color Green => WinFormsTheme.FromRgb(Colors.Success);
    internal static Color Yellow => WinFormsTheme.FromRgb(Colors.Warning);

    internal static Color Metal(int index, bool dark) => PipeCatalogArt.Metal(index, dark);

    internal static void ShowMessage(Form owner, string message, string caption = null, bool warning = false) =>
        NativeDialogs.Show(owner?.Handle ?? NativeDialogs.GetActiveWindow(), message, caption ?? Application.ProductName + " Pipe",
            MessageBoxButtons.OK, warning ? MessageBoxIcon.Warning : MessageBoxIcon.None);
}
