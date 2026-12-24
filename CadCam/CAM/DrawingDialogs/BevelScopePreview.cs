using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using ApplyMode = SteelsCAM.CadCam.Shared.Core.CommonEnums.ApplyOperationMode;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal sealed class BevelScopePreview : Control
    {
        internal enum Operation { InnerEdge, AllEdges, SingleEdge, LastCutEdge, RemoveTop, RemoveBottom, RemoveAll }

        private const string OuterEdge = "M 0,126 L 0,55 C 0,28 22,6 49,6 C 76,6 98,28 98,55 L 98,126 Z";
        private const string Hole = "M 33,53 A 16,16 0 1 1 65,53 A 16,16 0 1 1 33,53 Z";
        private const string Slot = "M 22,98 H 76 V 110 H 22 Z";
        private static readonly Geometry Part = StreamGeometry.Parse($"F0 {OuterEdge} {Hole} {Slot}");
        private const string SlotRim = "M 17,94 H 81 V 114 H 17 Z";
        private static readonly Geometry SlotBevel = StreamGeometry.Parse($"F0 {SlotRim} {Slot}");
        private static readonly Geometry TopBevel = StreamGeometry.Parse(
            $"F0 {OuterEdge} M 5,121 V 55 A 44,44 0 0 1 93,55 V 121 Z " +
            $"M 29,53 A 20,20 0 1 1 69,53 A 20,20 0 1 1 29,53 Z {Hole} {SlotRim} {Slot}");
        private static readonly Geometry BottomEdges = StreamGeometry.Parse(
            "M 1.5,56 V 124.5 H 96.5 V 56 M 22,109 H 76 M 34,58 A 16,16 0 0 0 64,58");
        private readonly Operation operation;
        private readonly ApplyMode scope;

        internal BevelScopePreview(Operation operation, ApplyMode scope)
        {
            this.operation = operation;
            this.scope = scope;
            Width = 440;
            Height = 146;
            ActualThemeVariantChanged += (_, _) => InvalidateVisual();
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);
            bool dark = ActualThemeVariant == ThemeVariant.Dark;
            SolidColorBrush surface = Brush(dark ? 0xFF192A38 : 0xFFF0F5FA);
            RadialGradientBrush face = Metal(dark ? 0xFF517AD2 : 0xFF526EF1, dark ? 0xFF20346A : 0xFF253FA9);
            Pen outline = new(Brush(dark ? 0xFF91AADE : 0xFF273E8E), 1.15);
            RadialGradientBrush upper = Metal(dark ? 0xFF92A9E5 : 0xFFA6B8F8, dark ? 0xFF4B65AA : 0xFF576FCF);
            Pen lower = new(Brush(dark ? 0xFF5F79AC : 0xFF758ACA), 2);
            SolidColorBrush edgeBand = Brush(dark ? 0xFF6F8BC6 : 0xFF9EB0F2);
            Pen seam = new(Brush(dark ? 0xFFB9CDF3 : 0xFFDAE3FF), 1.05);
            Pen lastCut = new(Brush(dark ? 0xFF86E6AC : 0xFF176D43), 3);
            context.DrawRectangle(surface, outline, new Rect(0.75, 0.75, Bounds.Width - 1.5, Bounds.Height - 1.5), 6, 6);

            bool removing = operation is Operation.RemoveTop or Operation.RemoveBottom or Operation.RemoveAll;
            for (int index = 0; index < 4; index++)
            {
                bool affected = IncludesPart(index);
                using DrawingContext.PushedState placement = context.PushTransform(PartPlacement(index));
                context.DrawGeometry(face, outline, Part);
                bool addBothEdges = operation == Operation.LastCutEdge || (affected && operation == Operation.AllEdges);
                bool keepTopEdge = removing && (!affected || operation == Operation.RemoveBottom);
                bool keepBottomEdge = removing && (!affected || operation == Operation.RemoveTop);
                if (addBothEdges || keepTopEdge)
                {
                    context.DrawGeometry(upper, null, TopBevel);
                }

                if (addBothEdges || keepBottomEdge)
                {
                    context.DrawGeometry(null, lower, BottomEdges);
                }

                if (operation == Operation.SingleEdge)
                {
                    context.FillRectangle(edgeBand, new Rect(0.6, 118, 96.8, 7.4));
                    context.DrawLine(seam, new Point(0.6, 118), new Point(97.4, 118));
                }
                if (!affected)
                {
                    continue;
                }

                if (operation == Operation.InnerEdge)
                {
                    context.DrawGeometry(upper, null, SlotBevel);
                }

                if (operation == Operation.LastCutEdge)
                {
                    context.DrawLine(lastCut, new Point(4, 120), new Point(94, 120));
                }
            }
            if (operation == Operation.SingleEdge)
            {
                DrawSingleEdgePaths(context, dark);
            }
        }

        private void DrawSingleEdgePaths(DrawingContext context, bool dark)
        {
            Pen travel = new(Brush(dark ? 0xFFF3C683 : 0xFFA86B23), 0.95, DashStyle.Dash);
            Pen cutting = new(Brush(dark ? 0xFFE1E9FA : 0xFF38476C), 1.15);
            SolidColorBrush pierce = Brush(dark ? 0xFFFF9B92 : 0xFFBA2D29);
            Point piercingPoint = new(113, 118);
            Point leadOut = new(-7, 118);

            Matrix firstPart = PartPlacement(0);
            context.DrawLine(travel, new Point(leadOut.X, 134).Transform(firstPart), new Point(97, 125).Transform(firstPart));
            if (scope == ApplyMode.AllIdenticalParts)
            {
                Point upperPierce = piercingPoint.Transform(PartPlacement(1));
                Point lowerLeadOut = leadOut.Transform(PartPlacement(2));
                context.DrawLine(travel, upperPierce, lowerLeadOut);
            }
            for (int index = 0; index < 4; index++)
            {
                if (!IncludesPart(index))
                {
                    continue;
                }

                using DrawingContext.PushedState placement = context.PushTransform(PartPlacement(index));
                context.DrawLine(cutting, leadOut, piercingPoint);
                context.DrawEllipse(pierce, null, piercingPoint, 2.55, 2.55);
            }
        }

        private bool IncludesPart(int index)
        {
            return index == 0 || scope == ApplyMode.AllIdenticalParts ||
            (scope == ApplyMode.SamePositionParts && index % 2 == 0);
        }

        private static Matrix PartPlacement(int index)
        {
            double left = 10 + (index * 107);
            return index % 2 == 0
                ? Matrix.CreateTranslation(left, 10)
                : new Matrix(-1, 0, 0, -1, left + 98, 142);
        }

        private static SolidColorBrush Brush(uint color)
        {
            return new(Color.FromUInt32(color));
        }

        private static RadialGradientBrush Metal(uint highlight, uint shade)
        {
            return new()
            {
                Center = new RelativePoint(.48, .48, RelativeUnit.Relative),
                GradientOrigin = new RelativePoint(.39, .42, RelativeUnit.Relative),
                GradientStops =
            {
                new GradientStop(Color.FromUInt32(highlight), .17),
                new GradientStop(Color.FromUInt32(shade), 1)
            }
            };
        }
    }
}
