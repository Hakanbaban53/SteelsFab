using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using ApplyMode = SteelsCAM.CadCam.CommonEnums.ApplyOperationMode;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal sealed class PartScopePreview : Control
    {
        private static readonly Geometry Part = StreamGeometry.Parse(
            "F0 M 3,76 L 43,6 L 83,76 Z M 33,57 A 10,10 0 1 1 53,57 A 10,10 0 1 1 33,57 Z");
        private static readonly Geometry HoleLead = StreamGeometry.Parse(
            "M 41,63.5 L 43,67 A 10,10 0 0 0 50,64 L 50,61.5");

        private readonly ApplyMode scope;

        internal PartScopePreview(ApplyMode scope)
        {
            this.scope = scope;
            Width = 291;
            Height = 94;
            IsHitTestVisible = false;
            ActualThemeVariantChanged += (_, _) => InvalidateVisual();
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);
            bool dark = ActualThemeVariant == ThemeVariant.Dark;
            SolidColorBrush face = new(Color.FromUInt32(dark ? 0xFFC7A855 : 0xFFF6DB63));
            Pen outline = new(new SolidColorBrush(Color.FromUInt32(dark ? 0xFFFFDF95 : 0xFF755519)), 1.2);
            Pen lead = new(new SolidColorBrush(Color.FromUInt32(dark ? 0xFFC1C9FF : 0xFF4D53BC)), 1.25);
            Pen marker = new(new SolidColorBrush(Color.FromUInt32(dark ? 0xFFFFA39C : 0xFFAC3934)), 1.2);

            int partCount = scope == ApplyMode.OnlyCurrentPart ? 1 : 4;
            for (int index = 0; index < partCount; index++)
            {
                bool reversed = index % 2 != 0;
                bool affected = scope == ApplyMode.AllIdenticalParts || !reversed;
                double left = 7 + (64 * index);
                using DrawingContext.PushedState placement = context.PushTransform(reversed
                    ? new Matrix(-1, 0, 0, -1, left + 86, 89)
                    : Matrix.CreateTranslation(left, 5));
                context.DrawGeometry(face, outline, Part);
                using (context.PushTransform(reversed ? new Matrix(-1, 0, 0, -1, 86, 114) : Matrix.Identity))
                {
                    context.DrawGeometry(null, lead, HoleLead);
                    context.DrawEllipse(marker.Brush, null, new Point(41, 63.5), 0.95, 0.95);
                }
                if (!affected)
                {
                    context.DrawLine(lead, new Point(43, 6), new Point(41.1, 2.5));
                    context.DrawEllipse(marker.Brush, null, new Point(41.1, 2.5), 0.8, 0.8);
                    continue;
                }

                context.DrawLine(lead, new Point(81, 76), new Point(95, 76));
                context.DrawLine(marker, new Point(78, 67.25), new Point(88.5, 85.625));
                context.DrawEllipse(marker.Brush, null, new Point(95, 76), 1, 1);
                context.DrawEllipse(null, marker, new Point(89.5, 76), 12, 12);
            }
        }
    }
}
