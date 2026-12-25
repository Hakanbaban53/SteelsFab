using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal sealed class BevelPiercingPreview : Control
    {
        private static readonly Geometry MultipleApproaches = StreamGeometry.Parse(
            "M 4,32 H 27 M 245,32 H 266 M 268,110 H 245 M 27,110 H 6 M 245,4 V 16 M 27,126 V 139");
        private static readonly Geometry MultipleTravel = StreamGeometry.Parse(
            "M 1,39 L 4,32 M 266,32 L 268,110 M 6,110 L 245,4 M 245,126 L 27,139");
        private static readonly Geometry SingleApproach = StreamGeometry.Parse("M 256,65 H 233 V 85");
        private static readonly Geometry SingleTravel = StreamGeometry.Parse("M 194,90 L 256,65 M 233,85 L 260,36");
        private static readonly Point[] MultiplePierces = [new(4, 32), new(245, 4), new(268, 110), new(27, 139)];
        private static readonly Point[] SinglePierce = [new(256, 65)];

        public bool Multiple { get; set; }

        public BevelPiercingPreview()
        {
            IsHitTestVisible = false;
            ActualThemeVariantChanged += (_, _) => InvalidateVisual();
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);
            bool dark = ActualThemeVariant == ThemeVariant.Dark;
            SolidColorBrush surface = Brush(dark ? 0xFF192A38 : 0xFFF0F5FA);
            SolidColorBrush sheet = Brush(dark ? 0xFF51685E : 0xFFC5D4CA);
            SolidColorBrush bevelTop = Brush(dark ? 0xFF718D7F : 0xFFE3EBE5);
            SolidColorBrush bevelBottom = Brush(dark ? 0xFF3B5249 : 0xFFA6BCAD);
            Pen outline = new(Brush(dark ? 0xFF9EB9B0 : 0xFF507263), 1);
            Pen bevel = new(Brush(dark ? 0xFFFFE098 : 0xFF806017), 1.3);
            Pen lead = new(Brush(dark ? 0xFFDDEBE6 : 0xFF263A33), 1.35);
            Pen travel = new(Brush(dark ? 0xFFFFD195 : 0xFF94621D), 1.15, DashStyle.Dash);
            SolidColorBrush pierce = Brush(dark ? 0xFFFFA79C : 0xFFAD3029);

            ArgumentNullException.ThrowIfNull(context);
            context.DrawRectangle(surface, outline, new Rect(0.5, 0.5, Bounds.Width - 1, Bounds.Height - 1), 5, 5);
            double height = Multiple ? 148 : 97;
            double scale = Math.Min((Bounds.Width - 12) / 272, (Bounds.Height - 12) / height);
            using DrawingContext.PushedState fit = context.PushTransform(Matrix.CreateScale(scale, scale) *
                Matrix.CreateTranslation((Bounds.Width - (272 * scale)) / 2, (Bounds.Height - (height * scale)) / 2));
            Rect stock = Multiple ? new Rect(27, 16, 218, 110) : new Rect(15, 18, 218, 63);
            context.DrawRectangle(sheet, outline, stock);
            context.FillRectangle(bevelTop, new Rect(stock.X + .5, stock.Top + .5, stock.Width - 1, 15.5));
            context.FillRectangle(bevelBottom, new Rect(stock.X + .5, stock.Bottom - 16, stock.Width - 1, 15.5));
            context.DrawLine(bevel, new Point(stock.Left, stock.Top + 16), new Point(stock.Right, stock.Top + 16));
            context.DrawLine(bevel, new Point(stock.Left, stock.Bottom - 16), new Point(stock.Right, stock.Bottom - 16));
            context.DrawGeometry(null, travel, Multiple ? MultipleTravel : SingleTravel);
            context.DrawGeometry(null, lead, Multiple ? MultipleApproaches : SingleApproach);
            foreach (Point point in Multiple ? MultiplePierces : SinglePierce)
            {
                context.DrawEllipse(pierce, null, point, 2.55, 2.55);
            }
        }

        private static SolidColorBrush Brush(uint color)
        {
            return new(Color.FromUInt32(color));
        }
    }
}
