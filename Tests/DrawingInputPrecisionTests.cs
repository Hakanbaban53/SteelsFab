using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using Avalonia.Controls;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.Converters;
using SteelsCAM.CadCam.DrawingDialogs;
using Xunit;

namespace SteelsCAM.Tests;

[Collection(nameof(DialogInteractionTests))]
public sealed class DrawingInputPrecisionTests
{
	[Fact]
	public void DoublePropertyKeepsModelPrecisionInsteadOfDisplayPrecision()
	{
		var property = new DoubleProperty(new TextBox());
		property.SetValue(123.456789);

		Assert.Equal(123.456789, property.Value, 6);
	}

	[Fact]
	public void DoublePropertyRejectsNonFiniteValues()
	{
		var property = new DoubleProperty(new TextBox());
		property.SetValue(double.NaN);

		Assert.Equal(0, property.Value);
	}

	[Fact]
	public void DrawingInputStillDisplaysThreeDecimals()
	{
		var converter = new DrawingInputPrecisionConverter();

		Assert.Equal("123.457", converter.Convert(123.456789, typeof(string), null, CultureInfo.InvariantCulture));
	}

	[Fact]
	public async Task LineInputSynchronizesUnlockedMeasurementsFromPreviewGeometry()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var input = new UcDrawLineInputControl();
			var line = LineTool.GetLine(new LineParameter(new UnitPoint(341, 655), new UnitPoint(1416, 710)));

			input.SynchronizeFromDrawingObject(line);

			Assert.Equal(line.LineParam.Length, input.Length.Value);
			Assert.Equal(line.LineParam.Angle, input.Angle.Value);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task DrawCommandKeepsLineInputAndPreviewGeometryInSync()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
			canvas.SetDrawingShape(CommonEnums.eShape.Line);
			var input = new UcDrawLineInputControl();
			var command = new DrawCommand(input);
			canvas.SetCommand(command);
			command.Execute();

			var start = new UnitPoint(341, 655);
			var end = new UnitPoint(1416, 710);
			command.Execute(start, CommandEnums.CommandSenderType.MouseDown);
			command.Execute(end, CommandEnums.CommandSenderType.MouseMove);

			var line = Assert.IsType<LineTool>(canvas.NewDrawingObject);
			Assert.Equal(line.LineParam.Length, input.Length.Value);
			Assert.Equal(line.LineParam.Angle, input.Angle.Value);
			return true;
		}, CancellationToken.None);
	}
}
