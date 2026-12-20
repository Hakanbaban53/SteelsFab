using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Rendering;
using Xunit;

namespace SteelsCAM.Tests;

[Collection(nameof(DialogInteractionTests))]
public sealed class SelectionInteractionTests
{
	[Fact]
	public async Task ClickingTheOnlySelectedShapeAgainClearsSelection()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
			var line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
			canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, line);
			var select = new SelectCommand();
			canvas.SetCommand(select);
			var hit = new List<IDrawObject> { line };

			select.Execute(new UnitPoint(50, 0), CommandEnums.CommandSenderType.MouseDown);
			select.Execute(new UnitPoint(50, 0), hit, CommandEnums.CommandSenderType.MouseUp);
			Assert.Equal(1, canvas.DataModel.SelectedCount);

			select.Execute(new UnitPoint(50, 0), CommandEnums.CommandSenderType.MouseDown);
			select.Execute(new UnitPoint(50, 0), hit, CommandEnums.CommandSenderType.MouseUp);
			Assert.Equal(0, canvas.DataModel.SelectedCount);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task CanvasCommandChangesNotifyBothCommandApis()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			int changes = 0;
			canvas.CommandChanged += (_, _) => changes++;

			canvas.SetCommand(CommonEnums.eCommandType.Select);
			canvas.SetCommand(new SelectCommand());
			canvas.CurrentCommand = new NoneCommand();

			Assert.Equal(CommonEnums.eCommandType.Select, canvas.ActiveCommandType);
			Assert.Equal(3, changes);
			return true;
		}, CancellationToken.None);
	}
}
