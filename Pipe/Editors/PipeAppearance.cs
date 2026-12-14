using System.Drawing;
using System.Windows.Forms;
using SteelsCAM.Appearance;

namespace SteelsCAM.Pipe;

internal static class PipeAppearance
{
    internal static bool IsDark => WinFormsTheme.IsDark;

    private static ThemeColors Colors => new(IsDark);

    internal static Color Canvas => WinFormsTheme.FromRgb(Colors.Canvas);
    internal static Color Outline => WinFormsTheme.FromRgb(Colors.Text);

    internal static Color Metal(int index, bool dark) => PipeCatalogArt.Metal(index, dark);

    internal static void ShowMessage(Form owner, string message, string caption = null, bool warning = false) =>
        NativeDialogs.Show(owner?.Handle ?? NativeDialogs.GetActiveWindow(), message, caption ?? Application.ProductName + " Pipe",
            MessageBoxButtons.OK, warning ? MessageBoxIcon.Warning : MessageBoxIcon.None);
}
