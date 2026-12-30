using System.Linq;
using Avalonia;
using Avalonia.Controls.Primitives;

namespace SteelsFab.CadCam.CAD.Canvases
{
    /// <summary>Puts its parts one below the other, or next to each other where a wide drawer has the room.</summary>
    internal sealed class SideBySidePanel : UniformGrid
    {
        private const double WideWidth = 600;

        public SideBySidePanel()
        {
            Columns = 1;
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            bool wide = double.IsFinite(availableSize.Width) && availableSize.Width >= WideWidth;
            SetCurrentValue(ColumnsProperty, wide ? System.Math.Max(1, Children.Count(child => child.IsVisible)) : 1);
            return base.MeasureOverride(availableSize);
        }
    }
}
