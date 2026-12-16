using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using ApplyMode = SteelsCAM.CadCam.CommonEnums.ApplyOperationMode;

namespace SteelsCAM.CadCam.DrawingDialogs;

internal sealed class BevelScopePreview : Control
{
	internal enum Operation { InnerEdge, AllEdges, SingleEdge, LastCutEdge, RemoveTop, RemoveBottom, RemoveAll }

	private const string OuterEdge = "M 0,126 L 0,55 C 0,28 22,6 49,6 C 76,6 98,28 98,55 L 98,126 Z";
	private const string Hole = "M 33,53 A 16,16 0 1 1 65,53 A 16,16 0 1 1 33,53 Z";
	private const string Slot = "M 22,98 H 76 V 110 H 22 Z";
	private static readonly Geometry Part = StreamGeometry.Parse($"F0 {OuterEdge} {Hole} {Slot}");
	private static readonly Geometry InnerEdge = StreamGeometry.Parse(Slot);
	private static readonly Geometry BottomEdges = StreamGeometry.Parse(
		"M 2,125 L 96,125 M 22,110 H 76 M 34,59 A 16,16 0 0 0 64,59");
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
		var surface = Brush(dark ? 0xFF192A38 : 0xFFF0F5FA);
		var face = Metal(dark ? 0xFF5B788E : 0xFFBACEDE, dark ? 0xFF304A60 : 0xFF91AABD);
		var affectedFace = Metal(dark ? 0xFF467AA0 : 0xFF93BDD9, dark ? 0xFF254F71 : 0xFF5E92B7);
		var outline = new Pen(Brush(dark ? 0xFF9DB7CA : 0xFF365A74), 1.3);
		var upper = new Pen(Brush(dark ? 0xFFF0CE85 : 0xFF714600), 2.2);
		var lower = new Pen(Brush(dark ? 0xFF9ED9F3 : 0xFF0D5D86), 2.2);
		var lastCut = new Pen(Brush(dark ? 0xFF86E6AC : 0xFF176D43), 3.4);
		var endMarker = Brush(dark ? 0xFFFFAAA4 : 0xFF9D292A);
		context.DrawRectangle(surface, outline, new Rect(0.75, 0.75, Bounds.Width - 1.5, Bounds.Height - 1.5), 6, 6);

		bool removing = operation is Operation.RemoveTop or Operation.RemoveBottom or Operation.RemoveAll;
		for (int index = 0; index < 4; index++)
		{
			bool reversed = index % 2 != 0;
			bool affected = scope == ApplyMode.AllIdenticalParts || index == 0 ||
				(scope == ApplyMode.SamePositionParts && !reversed);
			double left = 12 + index * 106;
			using var placement = context.PushTransform(reversed
				? new Matrix(-1, 0, 0, -1, left + 98, 139)
				: Matrix.CreateTranslation(left, 7));
			context.DrawGeometry(affected ? affectedFace : face, outline, Part);
			bool addBothEdges = affected && operation == Operation.AllEdges;
			bool keepTopEdge = removing && (!affected || operation == Operation.RemoveBottom);
			bool keepBottomEdge = removing && (!affected || operation == Operation.RemoveTop);
			if (operation == Operation.LastCutEdge || addBothEdges || keepTopEdge)
				context.DrawGeometry(null, upper, Part);
			if (addBothEdges || keepBottomEdge)
				context.DrawGeometry(null, lower, BottomEdges);
			if (!affected)
				continue;

			switch (operation)
			{
				case Operation.InnerEdge:
					context.DrawGeometry(null, upper, InnerEdge);
					break;
				case Operation.SingleEdge:
					context.DrawLine(upper, new Point(3, 124), new Point(95, 124));
					context.DrawEllipse(endMarker, null, new Point(3, 124), 2.8, 2.8);
					context.DrawEllipse(endMarker, null, new Point(95, 124), 2.8, 2.8);
					break;
				case Operation.LastCutEdge:
					context.DrawLine(lastCut, new Point(3, 124), new Point(95, 124));
					break;
			}
		}
	}

	private static SolidColorBrush Brush(uint color) => new(Color.FromUInt32(color));

	private static LinearGradientBrush Metal(uint highlight, uint shade) => new()
	{
		StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
		EndPoint = new RelativePoint(.65, 1, RelativeUnit.Relative),
		GradientStops =
		{
			new GradientStop(Color.FromUInt32(highlight), 0),
			new GradientStop(Color.FromUInt32(shade), 1)
		}
	};
}
