using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using ApplyMode = SteelsCAM.CadCam.CommonEnums.ApplyOperationMode;

namespace SteelsCAM.CadCam.DrawingDialogs;

internal sealed class PartScopePreview : Control
{
	private static readonly Geometry Part = StreamGeometry.Parse(
		"F0 M 3,76 L 43,6 L 83,76 Z M 33,57 A 10,10 0 1 1 53,57 A 10,10 0 1 1 33,57 Z");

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
		var selected = new SolidColorBrush(Color.FromUInt32(dark ? 0xFFC7A855 : 0xFFF0D070));
		var unselected = new SolidColorBrush(Color.FromUInt32(dark ? 0xFF40576B : 0xFFB9C8D4));
		var selectedOutline = new Pen(new SolidColorBrush(Color.FromUInt32(dark ? 0xFFFFDF95 : 0xFF755519)), 1.3);
		var unselectedOutline = new Pen(new SolidColorBrush(Color.FromUInt32(dark ? 0xFF96B0C7 : 0xFF627989)), 1.3);
		var approach = new Pen(new SolidColorBrush(Color.FromUInt32(dark ? 0xFFB0E9FF : 0xFF166486)), 1.3);
		var marker = new Pen(new SolidColorBrush(Color.FromUInt32(dark ? 0xFFFFA39C : 0xFFAC3934)), 1.55);

		int partCount = scope == ApplyMode.OnlyCurrentPart ? 1 : 4;
		for (int index = 0; index < partCount; index++)
		{
			bool reversed = index % 2 != 0;
			bool affected = scope == ApplyMode.AllIdenticalParts || !reversed;
			double left = 7 + 64 * index;
			using var placement = context.PushTransform(reversed
				? new Matrix(-1, 0, 0, -1, left + 86, 89)
				: Matrix.CreateTranslation(left, 5));
			context.DrawGeometry(affected ? selected : unselected, affected ? selectedOutline : unselectedOutline, Part);
			if (affected)
			{
				var corner = new Point(83, 76);
				context.DrawEllipse(marker.Brush, null, new Point(43, 65), 1.3, 1.3);
				context.DrawLine(approach, new Point(77, 73), new Point(92, 76));
				context.DrawEllipse(null, marker, corner, 10, 10);
			}
		}
	}
}
