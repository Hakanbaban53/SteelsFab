using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Command;
using SteelsCAM.DrawingGeometry;
using Xunit;

namespace SteelsCAM.Tests;

[Collection(nameof(DialogInteractionTests))]
public sealed class TrackingSnapTests
{
	[Fact]
	public async Task TemporaryTrackingProjectsTheCurrentCursorPoint()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.CurrentCommand = new DrawCommand { CurrentCanvas = canvas };

			var track = TrackLineTool.GetTrackLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
			var source = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(10, 0)));
			canvas.TemporaryTrackPointData =
			[
				new TemporaryTrackPointData
				{
					TrackObject = track,
					PointOnTrackObject = new UnitPoint(90, 0),
					TemporaryTrackPoints =
					[
						new TemporaryTrackingSnapPoint(canvas, source, new UnitPoint(10, 0))
					]
				}
			];

			var settings = new SnapPointSettings(true) { IntersectSnapPointEnable = true };
			var points = track.GetSnapPoints(CommonEnums.SnapPointMode.Calculative, canvas, settings, new UnitPoint(35, 0.5), null);

			var point = Assert.Single(points);
			Assert.Equal(35, point.SnapPoint.XWhole);
			Assert.Equal(0, point.SnapPoint.YWhole);

			var distantPoints = track.GetSnapPoints(CommonEnums.SnapPointMode.Calculative, canvas, settings, new UnitPoint(35, 20), null);
			Assert.Equal(10, Assert.Single(distantPoints).SnapPoint.XWhole);
			Assert.Equal(0, Assert.Single(distantPoints).SnapPoint.YWhole);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task MousePointUsesTheCurrentPointerWhenMouseUpSkipsMove()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var canvas = new TestCadCanvas();
			canvas.Initialize();
			canvas.CurrentCommand = new DrawCommand { CurrentCanvas = canvas };
			canvas.SnapPoint = new GridSnapPoint(canvas, new UnitPoint(900, 900));

			var point = canvas.ResolveMousePoint(new PointF(30, -40));

			Assert.Equal(30, point.XWhole);
			Assert.Equal(40, point.YWhole);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task MouseUpDoesNotReacquireStaleTemporaryTrackPoint()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.SetDrawingShape(CommonEnums.eShape.Line);
			var command = new DrawCommand { CurrentCanvas = canvas };
			canvas.SetCommand(command);
			command.Execute();

			command.Execute(new UnitPoint(0, 0), CommandEnums.CommandSenderType.MouseDown);
			var track = TrackLineTool.GetTrackLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
			track.SetMouseHover(true);
			canvas.TemporaryTrackPointData =
			[
				new TemporaryTrackPointData
				{
					TrackObject = track,
					PointOnTrackObject = new UnitPoint(200, 0),
					TemporaryTrackPoints = []
				}
			];

			var pointer = new UnitPoint(60, 10);
			command.Execute(pointer, CommandEnums.CommandSenderType.MouseMove);
			command.Execute(pointer, CommandEnums.CommandSenderType.MouseUp);

			var preview = Assert.IsType<LineTool>(canvas.NewDrawingObject);
			Assert.Equal(pointer.X, preview.LineParam.EndPoint.X, 6);
			Assert.Equal(pointer.Y, preview.LineParam.EndPoint.Y, 6);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task MissingSuggestedSnapPointDoesNotBreakMousePointResolution()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var canvas = new MissingSuggestedSnapCanvas();
			canvas.Initialize();
			canvas.CurrentCommand = new DrawCommand { CurrentCanvas = canvas };
			canvas.ConfigurationSettings.SnapPointSettings.SnapPointEnable = true;
			canvas.ConfigurationSettings.SnapPointSettings.VertexSnapPointEnable = true;
			canvas.SetSnapPointStatus();

			var point = canvas.ResolveMousePoint(new PointF(12, -8));

			Assert.Equal(12, point.XWhole);
			Assert.Equal(8, point.YWhole);
			return true;
		}, CancellationToken.None);
	}

	private class TestCadCanvas : CadCanvas
	{
		public UnitPoint ResolveMousePoint(PointF point) => GetMousePoint(point);
	}
	private sealed class MissingSuggestedSnapCanvas : TestCadCanvas
	{
		public override SnapPointData GetSnapPoint(UnitPoint mousePoint) => new();
	}
}
