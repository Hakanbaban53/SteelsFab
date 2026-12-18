using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkiaSharp;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.Data.Storage;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.Localization;
using SteelsCAM.Pipe;
using SteelsCAM.Printing.Utils;
using SteelsCAM.Printing.Views;
using SteelsCAM.Simulator;
using Xunit;

namespace SteelsCAM.Tests;

public sealed class DialogTestApplication : Application
{
	public static AppBuilder BuildAvaloniaApp() =>
		AppBuilder.Configure<DialogTestApplication>()
			.UseSkia()
			.UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });

	public override void Initialize() => Styles.Add(new FluentTheme());
}

[CollectionDefinition(nameof(DialogInteractionTests), DisableParallelization = true)]
public sealed class DialogInteractionTestCollection;

[Collection(nameof(DialogInteractionTests))]
public sealed class DialogInteractionTests
{
	[Fact]
	public async Task CamEssiImportWithoutCuttingGeometryKeepsTheCurrentSheet()
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-empty-essi-");
		try
		{
			string path = Path.Combine(directory.FullName, "empty.mpg");
			File.WriteAllText(path, "39\n");
			await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
			await session.Dispatch(() =>
			{
				var canvas = new CamCanvas();
				canvas.Initialize();
				var existing = LineTool.GetLine(new LineParameter(new UnitPoint(4, 8), new UnitPoint(12, 16)));
				canvas.DataModel.AddObject(existing);
				bool addedParts = false;

				Assert.False(new ESSIImportExport().Open(path, ref canvas, ref addedParts));
				Assert.Contains(existing, canvas.DataModel.ActiveLayer.Objects);
				Assert.False(addedParts);
				return true;
			}, CancellationToken.None);
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public async Task PipeAssemblyCpuPreviewCentersTheModelAtHighDensity()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var preview = new PipePreviewControl();
			preview.SetModel(PipeCatalogArt.Drawing(2));
			preview.SetOrientation(false);
			var window = new Window { Width = 360, Height = 240, Content = preview, RequestedThemeVariant = ThemeVariant.Light };
			window.SetRenderScaling(2);
			window.Show();
			try
			{
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				using var frame = window.CaptureRenderedFrame();
				Assert.NotNull(frame);
				using var encoded = new MemoryStream();
				frame.Save(encoded, PngBitmapEncoderOptions.Default);
				encoded.Position = 0;
				using var image = SKBitmap.Decode(encoded);
				Assert.Equal(720, image.Width);
				int row = image.Height / 2;
				var background = image.GetPixel(image.Width / 4, row);
				var center = image.GetPixel(image.Width / 2, row);
				Assert.True(center.Red + 20 < background.Red, $"Center {center}, background {background}.");
			}
			finally
			{
				window.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task PipeAssemblyKeepsTheCameraAndGuidesWhenToolsMoveBesideTheModel()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var preview = new PipePreviewControl();
			var pane = new PipeModelPane(preview);
			pane.SetPartLegend([("Main pipe", 0), ("Branch", 1)]);
			var window = new Window { Width = 360, Height = 440, Content = pane };
			window.Show();
			try
			{
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				var views = pane.FindControl<ComboBox>("views");
				var guides = pane.FindControl<ToggleButton>("reference");
				views.SelectedIndex = 3;
				guides.IsChecked = false;

				window.Width = 560;
				window.Height = 175;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.True(preview.Bounds.Height > pane.Bounds.Height / 2,
					$"Preview {preview.Bounds} inside assembly pane {pane.Bounds}.");
				Assert.Equal(180, preview.Azimuth);
				Assert.False(preview.ShowOrientation);

				window.Width = 360;
				window.Height = 440;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.True(preview.Bounds.Width > 300);
				Assert.Equal(3, views.SelectedIndex);
				Assert.False(guides.IsChecked);
			}
			finally
			{
				window.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task PipeDevelopmentPreviewKeepsRoomInShortWorkspace()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var development = new PipeDevelopmentPane();
			using var workspace = new PipeWorkspace("Templates")
			{
				Content = development,
				TransferDevelopment = (_, _, _) => Task.CompletedTask
			};
			var window = new Window { Width = 360, Height = 460, Content = workspace };
			window.Show();
			try
			{
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.True(development.View.Bounds.Width > 300);

				window.Width = 560;
				window.Height = 156;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.True(development.View.Bounds.Height >= 100,
					$"Preview {development.View.Bounds} inside development pane {development.Bounds}.");

				window.Width = 360;
				window.Height = 460;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.True(development.View.Bounds.Width > 300);
			}
			finally
			{
				window.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task PipeDiagramBackRestoresTheDraftAndReturnsFocus()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var diameter = new TextBox { Text = "135" };
			var editor = new PipeEditorPanels(diameter, new PipeModelPane(new PipePreviewControl()), new PipeDevelopmentPane());
			var window = new Window { Width = 360, Height = 640, Content = editor };
			window.Show();
			try
			{
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				diameter.Focus();
				editor.ShowDiagram("Dimension diagram", new ScrollViewer());
				Assert.False(diameter.IsEffectivelyVisible);
				var close = editor.GetVisualDescendants().OfType<Button>()
					.Single(button => Avalonia.Automation.AutomationProperties.GetAutomationId(button) == "ClosePipeDiagram");
				Assert.False(string.IsNullOrWhiteSpace(close.Content as string));

				window.Width = 640;
				window.Height = 360;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				var back = new RoutedEventArgs(TopLevel.BackRequestedEvent);
				window.RaiseEvent(back);

				Assert.True(back.Handled);
				Assert.True(window.IsVisible);
				Assert.True(diameter.IsEffectivelyVisible);
				Assert.Equal("135", diameter.Text);
				Assert.Same(diameter, window.FocusManager?.GetFocusedElement());
			}
			finally
			{
				window.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task SimulationWorkspaceLoadsDocumentThroughActivityEntryPoint()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var workspace = new SimulationWorkspace();
			string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Simulation", "standard-reference.mpg");
			workspace.LoadActivityDocument(Path.GetFileName(path), File.ReadAllText(path));
			try
			{
				Assert.NotNull(workspace.Controller);
				Assert.Equal(0, workspace.Viewport.Opacity);
			}
			finally
			{
				workspace.Controller.Stop();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task SimulationInspectorClosesAfterRotationAndReturnsFocusToTools()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var workspace = new SimulationWorkspace();
			var window = new Window { Width = 360, Height = 640, Content = workspace };
			window.Show();
			try
			{
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				var tools = workspace.PlaybackControls.PanelToggle;
				Assert.False(workspace.Inspector.IsVisible);
				tools.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.True(workspace.Inspector.IsVisible);
				Assert.Equal(3, Grid.GetRow(workspace.Inspector));

				window.Width = 640;
				window.Height = 360;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.True(workspace.Inspector.IsVisible);
				Assert.Equal(1, Grid.GetColumn(workspace.Inspector));
				Assert.True(workspace.TryCloseInspector());
				Assert.False(workspace.Inspector.IsVisible);
				Assert.Same(tools, window.FocusManager?.GetFocusedElement());
				Assert.False(workspace.TryCloseInspector());

				window.Width = 820;
				window.Height = 1180;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.False(workspace.Inspector.IsVisible);
				tools.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				workspace.Inspector.InspectorTabs.SelectedIndex = 1;
				workspace.FlowDirection = FlowDirection.RightToLeft;
				workspace.PlaybackControls.PlaybackProgress.Value = 0.5;

				window.Width = 360;
				window.Height = 640;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.True(workspace.Inspector.IsVisible);
				Assert.Equal(1, workspace.Inspector.InspectorTabs.SelectedIndex);
				Assert.Equal(FlowDirection.LeftToRight, workspace.PlaybackControls.PlaybackProgress.FlowDirection);
				Assert.Equal(0.5, workspace.PlaybackControls.PlaybackProgress.Value);
			}
			finally
			{
				window.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task PrintPreviewRetainsScaleDraftAndZoomWhenSettingsMoveBelowThePage()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var view = new PrintControlView();
			var window = new Window { Width = 820, Height = 600, Content = view };
			window.Show();
			try
			{
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				var settings = view.FindControl<Border>("PrintSettingsPanel");
				var scale = view.FindControl<TextBox>("txtScaleRatio");
				var actual = view.FindControl<Button>("ActualPreviewButton");
				Assert.Equal(1, Grid.GetColumn(settings));
				scale.Text = "1:2";
				actual.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

				window.Width = 344;
				window.Height = 312;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.Equal(1, Grid.GetRow(settings));
				Assert.Equal(0, Grid.GetColumn(settings));
				Assert.Equal("1:2", scale.Text);
				Assert.Contains("selected", actual.Classes);
				Assert.True(view.FindControl<Button>("PrintButton").Bounds.Width > 0);

				window.Width = 820;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.Equal(0, Grid.GetRow(settings));
				Assert.Equal(1, Grid.GetColumn(settings));
				Assert.Equal("1:2", scale.Text);
			}
			finally
			{
				window.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task EmbeddedPrintPreviewRendersAndClosesWithoutClosingTheWorkspace()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var drawing = new GeometryDrawing { Geometry = new RectangleGeometry(new Rect(0, 0, 120, 80)) };
			var preview = PrintControlFactory.CreatePreview(drawing, new Size(120, 80));
			var workspace = new Grid { Children = { preview } };
			var window = new Window { Width = 360, Height = 640, Content = workspace };
			var pages = preview.FindControl<StackPanel>("PagePreviewContainer");
			var actions = preview.FindControl<WrapPanel>("PrintActions");
			var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			actions.PropertyChanged += (_, args) =>
			{
				if (args.Property == InputElement.IsEnabledProperty && actions.IsEnabled && pages.Children.Count > 0)
					ready.TrySetResult();
			};
			preview.Finished += () => workspace.Children.Remove(preview);
			window.Show();
			try
			{
				await ready.Task.WaitAsync(TimeSpan.FromSeconds(10));
				Assert.NotEmpty(pages.Children);

				var close = preview.FindControl<Button>("ClosePreviewButton");
				Assert.True(close.IsEnabled);
				close.Command.Execute(close.CommandParameter);
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);

				Assert.Empty(workspace.Children);
				Assert.Empty(pages.Children);
				Assert.True(window.IsVisible);
			}
			finally
			{
				window.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task InvalidPipeBranchCellKeepsKeyboardFocusUntilTheValueCanBeApplied()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var branch = new VesselRadialPipes(65, 85, 105, 0, 90);
			var content = new PipeBranchEditor([branch]);
			var dialog = new PipesFrm(content) { Width = 344, Height = 312 };
			var owner = new Window();
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				var grid = content.FindControl<DataGrid>("BranchDimensions");
				Assert.NotNull(grid);
				Assert.True(grid.BeginEdit());
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				var editor = Assert.Single(grid.GetVisualDescendants().OfType<TextBox>(), box => box.IsVisible);
				editor.Text = "invalid";
				dialog.KeyPressQwerty(PhysicalKey.Tab, RawInputModifiers.None);
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.Same(editor, dialog.FocusManager?.GetFocusedElement());
				Assert.Equal(editor.Text.Length, Math.Abs(editor.SelectionEnd - editor.SelectionStart));
				Assert.Null(content.Branches);

				editor.Text = "70";
				var apply = Assert.Single(dialog.GetVisualDescendants().OfType<Button>(), button => button.IsDefault);
				apply.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.Equal(70, Assert.Single(content.Branches).B);
				Assert.Equal(65, branch.B);
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task PipeBranchEscapeCancelsCellEditingThenClosesTheDraft()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var content = new PipeBranchEditor([new VesselRadialPipes(65, 85, 105, 0, 90)]);
			var dialog = new PipesFrm(content);
			var owner = new Window();
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				var grid = content.FindControl<DataGrid>("BranchDimensions");
				Assert.NotNull(grid);
				Assert.True(grid.BeginEdit());
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				var editor = Assert.Single(grid.GetVisualDescendants().OfType<TextBox>(), box => box.IsVisible);
				editor.Text = "70";
				dialog.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.True(dialog.IsVisible);
				Assert.Same(grid, dialog.FocusManager?.GetFocusedElement());

				dialog.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.Null(content.Branches);
				Assert.True(owner.IsVisible);
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task CcaStartupReadReportsOpenFailureThroughTheWorkspace(bool exists)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-cca-");
		try
		{
			string path = Path.Combine(directory.FullName, "invalid.cca");
			if (exists)
				File.WriteAllText(path, "invalid drawing");

			await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
			await session.Dispatch(async () =>
			{
				var canvas = new CadCanvas();
				canvas.Initialize();
				string originalName = canvas.FileName;
				int messages = 0;
				canvas.PresentCommandDialog = (message, title, buttons, icon) =>
				{
					Assert.False(string.IsNullOrWhiteSpace(message));
					Assert.Equal(canvas.GetUIMessage("CCA_FILE_IMPORT"), title);
					Assert.Equal(CommonEnums.MessageBoxButtons.Ok, buttons);
					Assert.Equal(CommonEnums.MessageBoxIcon.Error, icon);
					messages++;
					return Task.FromResult(CommonEnums.MessageBoxResult.Ok);
				};

				Assert.False(await canvas.ReadCcaAsync(path));

				Assert.Equal(1, messages);
				Assert.Equal(originalName, canvas.FileName);
				return true;
			}, CancellationToken.None);
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public async Task OpeningALegacyCadDocumentWaitsForReplacementApproval()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "workspace.CCA");
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			var existing = LineTool.GetLine(new LineParameter(new UnitPoint(4, 8), new UnitPoint(12, 16)));
			canvas.DataModel.AddObject(existing);
			canvas.IsDirty = true;
			int prompts = 0;
			canvas.PresentCommandDialog = (message, _, _, _) => throw new InvalidOperationException(message);

			Assert.False(await canvas.ReadCcaAsync(path, () =>
			{
				prompts++;
				return Task.FromResult(false);
			}));
			Assert.Same(existing, Assert.Single(canvas.DataModel.ActiveLayer.Objects));
			Assert.True(canvas.IsDirty);
			Assert.Equal(1, prompts);

			Assert.True(await canvas.ReadCcaAsync(path, () => Task.FromResult(true)));
			Assert.Equal(path, canvas.FileName);
			Assert.DoesNotContain(existing, canvas.DataModel.ActiveLayer.Objects);
			Assert.NotEmpty(canvas.DataModel.ActiveLayer.Objects);
			Assert.False(canvas.IsDirty);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task CadTextIsPlacedOnlyAfterConfirmationAndEditingCanBeCancelled()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
			var owner = new Window();
			owner.Show();
			async Task PresentTextDraft(PropertyGridForm form, string text, bool accept)
			{
				form.UseTouchLayout();
				owner.Content = form;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				var editor = Assert.Single(form.GetVisualDescendants().OfType<TextBox>(), field => field.Name == "txtText");
				editor.Text = text;
				if (accept)
					Assert.True(form.Accept());
			}

			try
			{
				var command = new TextCommand(TextCommand.TextToolsCommandType.TextTool);
				canvas.SetCommand(command);
				var placement = new UnitPoint(20, 30);
				var open = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
				canvas.PresentPropertyGrid = async form =>
				{
					await PresentTextDraft(form, "CAD draft", accept: true);
					await open.Task;
				};
				command.Execute();
				command.Execute(placement, CommandEnums.CommandSenderType.MouseDown);
				Assert.Empty(canvas.DataModel.DrawingObjects);
				open.SetResult();
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.Equal(CommandEnums.CommandStatusExtended.Step2, command.CurrentCommandStatusExtended);
				Assert.Empty(canvas.DataModel.DrawingObjects);
				command.Execute(placement, CommandEnums.CommandSenderType.MouseDown);
				var text = Assert.IsType<TextTool>(Assert.Single(canvas.DataModel.DrawingObjects));
				Assert.Equal("CAD draft", text.TextParam.Text);

				canvas.DataModel.AddObjectToSelectedList(text);
				var edit = new TextCommand(TextCommand.TextToolsCommandType.TextTool);
				canvas.SetCommand(edit);
				canvas.PresentPropertyGrid = form => PresentTextDraft(form, "discard this", accept: false);
				edit.Execute();
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.Equal("CAD draft", text.TextParam.Text);
				Assert.IsType<SelectCommand>(canvas.CurrentCommand);
			}
			finally
			{
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task CadRotationKeepsItsReferencePointAfterCancellingAngleEntry()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
			var pivot = new UnitPoint(20, 20);
			var line = LineTool.GetLine(new LineParameter(pivot, new UnitPoint(60, 20)));
			canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, line);
			canvas.DataModel.AddObjectToSelectedList(line);
			var command = new RotateCadCommand();
			canvas.SetCommand(command);
			command.Execute();
			command.Execute(pivot, CommandEnums.CommandSenderType.MouseDown);

			var owner = new Window();
			owner.Show();
			try
			{
				canvas.PresentPropertyGrid = form =>
				{
					owner.Content = form;
					return Task.CompletedTask;
				};
				Assert.False(await command.EnterAngleAsync());
				Assert.Same(command, canvas.CurrentCommand);
				Assert.Equal(CommandEnums.CommandStatusExtended.Step2, command.CurrentCommandStatusExtended);
				Assert.Equal(60, line.LineParam.EndPoint.X, 3);
				Assert.Equal(20, line.LineParam.EndPoint.Y, 3);

				canvas.PresentPropertyGrid = async form =>
				{
					form.UseTouchLayout();
					owner.Content = form;
					await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
					var angle = Assert.Single(form.GetVisualDescendants().OfType<TextBox>());
					angle.Text = "0";
					Assert.False(form.Accept());
					Assert.Equal(60, line.LineParam.EndPoint.X, 3);
					angle.Text = "90";
					Assert.True(form.Accept());
				};
				Assert.True(await command.EnterAngleAsync());
				Assert.IsType<NoneCommand>(canvas.CurrentCommand);
				Assert.Equal(pivot, line.LineParam.StartPoint);
				Assert.Equal(20, line.LineParam.EndPoint.X, 3);
				Assert.Equal(60, line.LineParam.EndPoint.Y, 3);
			}
			finally
			{
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task RadiusSlotValidationKeepsTheDrawingUnchangedUntilApply()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
			canvas.SetDrawingShape(CommonEnums.eShape.RadiusSlot);
			var command = new DrawCommand();
			canvas.SetCommand(command);
			command.Execute();
			RadiusSlotInput form = null;
			int warnings = 0;
			canvas.PresentRadiusSlotInput = async view =>
			{
				form = view;
				var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
				view.Finished += () => finished.TrySetResult();
				view.PresentWarning = (_, _) =>
				{
					warnings++;
					return Task.CompletedTask;
				};
				await finished.Task;
			};

			var center = new UnitPoint(20, 30);
			command.Execute(center, CommandEnums.CommandSenderType.MouseDown);
			Assert.NotNull(form);
			form.FindControl<TextBox>("txtOuterRadius").Text = "20";
			form.FindControl<TextBox>("txtInnerRadius").Text = "30";
			form.FindControl<TextBox>("txtStartAngle").Text = "0";
			form.FindControl<TextBox>("txtEndAngle").Text = "90";
			form.FindControl<Button>("btnYes").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			Assert.Equal(1, warnings);
			Assert.False(form.Accepted);
			Assert.Empty(canvas.DataModel.DrawingObjects);

			form.FindControl<Button>("btnNo").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
			Assert.Empty(canvas.DataModel.DrawingObjects);

			command.Execute(center, CommandEnums.CommandSenderType.MouseDown);
			form.FindControl<TextBox>("txtOuterRadius").Text = "30";
			form.FindControl<TextBox>("txtInnerRadius").Text = "20";
			form.FindControl<TextBox>("txtStartAngle").Text = "0";
			form.FindControl<TextBox>("txtEndAngle").Text = "90";
			form.FindControl<Button>("btnYes").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
			Assert.True(form.Accepted);
			Assert.Equal(4, canvas.DataModel.DrawingObjects.Count);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task PreparingADrawingImportWaitsForPlacementOnTheCanvas()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "legacy-r12.DXF");
			var command = new OpenFileCommand { CurrentCanvas = canvas };

			Assert.False(command.PrepareCadImport(null));
			Assert.False(command.CaptureSnapPoint);
			Assert.True(command.PrepareCadImport(path));
			Assert.Equal(CommandEnums.CommandStatus.ImportDXFMove, command.CurrentOperationStatus);
			Assert.True(command.CaptureSnapPoint);
			Assert.Empty(canvas.DataModel.DrawingObjects);
			return Task.FromResult(true);
		}, CancellationToken.None);
	}

	[Fact]
	public async Task DimensionPropertiesRestoreThePointButtonFocusAfterReturningFromTheCanvas()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			var dimension = new HorizontalDimensionTool(new HorizontalDimensionParameter(
				new UnitPoint(0, 20), new UnitPoint(0, 0), new UnitPoint(100, 0), null, null));
			var dialog = new PropertyGridWindow(canvas, [dimension]);
			var owner = new Window();
			owner.Show();
			try
			{
				var original = dialog.ShowDialog(owner);
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.True(dialog.IsActive);
				var pickLocation = dialog.CurrentControl.FindControl<Button>("BtnThirdPoint");
				Assert.NotNull(pickLocation);
				pickLocation.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.True(dialog.IsHidden);
				Assert.False(dialog.IsVisible);

				var returned = dialog.ShowDialog(owner);
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				Assert.Same(pickLocation, dialog.FocusManager?.GetFocusedElement());
				dialog.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
				await Task.WhenAll(original, returned).WaitAsync(TimeSpan.FromSeconds(5));
				Assert.False(dialog.IsVisible);
				Assert.True(owner.IsVisible);
			}
			finally
			{
				if (dialog.IsVisible || dialog.IsHidden)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(PhysicalKey.Enter, true)]
	[InlineData(PhysicalKey.Escape, false)]
	public async Task CompactLeadWarningReturnsTheKeyboardChoiceToItsOwner(PhysicalKey key, bool accepted)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var owner = new Window();
			var dialog = new FrmLeadInLeadOutValidationErrorDialog { Width = 344, Height = 312 };
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				dialog.KeyPressQwerty(key, RawInputModifiers.None);
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.Equal(accepted, dialog.IsOkClicked);
				Assert.True(owner.IsVisible);
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task SavingWithoutARemnantReportsTheErrorThroughTheWorkspace()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CamCanvas();
			canvas.Initialize();
			var command = new RemnantCommand(CommandEnums.CommandType.RemnantSave) { CurrentCanvas = canvas };
			int messages = 0;
			canvas.PresentCommandDialog = (message, title, buttons, icon) =>
			{
				Assert.Equal(CommonFunction.GetUIMessage("REMNANT_IS_REQUIRED"), message);
				Assert.Equal(CommonFunction.GetUIMessage("ERROR"), title);
				Assert.Equal(CommonEnums.MessageBoxButtons.Ok, buttons);
				Assert.Equal(CommonEnums.MessageBoxIcon.Error, icon);
				messages++;
				return Task.FromResult(CommonEnums.MessageBoxResult.Ok);
			};
			canvas.PresentRemnantSavePreview = _ => throw new InvalidOperationException("No remnant is available to preview.");

			await command.ExecuteAsync();

			Assert.Equal(1, messages);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task CancellingAnObstructedPartConnectionKeepsTheThreePartsAndClearsTheGuides()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CamCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
			var left = AddPart(50, 50, 80, 90);
			var middle = AddPart(167, 35, 60, 135);
			var right = AddPart(280, 50, 80, 90);
			var command = new ConnectPartsManuallyCommand { LineOffset = 2 };
			canvas.SetCommand(command);
			command.Execute();
			var response = new TaskCompletionSource<CommonEnums.MessageBoxResult>(TaskCreationOptions.RunContinuationsAsynchronously);
			int shown = 0;
			canvas.PresentCommandDialog = (_, _, buttons, icon) =>
			{
				Assert.Equal(CommonEnums.MessageBoxButtons.YesNoCancel, buttons);
				Assert.Equal(CommonEnums.MessageBoxIcon.Warning, icon);
				shown++;
				return response.Task;
			};

			command.Execute(new UnitPoint(127, 95), CommandEnums.CommandSenderType.MouseDown);
			Assert.Equal(CommandEnums.CommandStatusExtended.Step3, command.CurrentCommandStatusExtended);
			command.Execute(new UnitPoint(282, 95), CommandEnums.CommandSenderType.MouseDown);
			Assert.Equal(1, shown);
			Assert.Equal(3, canvas.DataModel.ActiveLayer.Objects.Count());
			command.Execute(new UnitPoint(170, 90), CommandEnums.CommandSenderType.MouseDown);
			Assert.Equal(1, shown);

			response.SetResult(CommonEnums.MessageBoxResult.Cancel);
			await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
			Assert.Equal(CommandEnums.CommandStatusExtended.Step1, command.CurrentCommandStatusExtended);
			Assert.Empty(canvas.DataModel.BackgroundLayer.Objects);
			Assert.Equal(new IDrawObject[] { left, middle, right }, canvas.DataModel.ActiveLayer.Objects);
			return true;

			CAMShapeTool AddPart(double x, double y, double width, double height)
			{
				var start = new UnitPoint(x, y);
				var topLeft = new UnitPoint(x, y + height);
				var topRight = new UnitPoint(x + width, y + height);
				var bottomRight = new UnitPoint(x + width, y);
				var shape = CAMShapeTool.CreateCAMShape([
					LineTool.GetLine(new LineParameter(start, topLeft)),
					LineTool.GetLine(new LineParameter(topLeft, topRight)),
					LineTool.GetLine(new LineParameter(topRight, bottomRight)),
					LineTool.GetLine(new LineParameter(bottomRight, start))]);
				Assert.NotNull(shape);
				shape.UniqueID = IDrawObject.GenerateNewID("UID");
				canvas.DataModel.AddObject(shape);
				return shape;
			}
		}, CancellationToken.None);
	}

	[Fact]
	public async Task MicroJointWithAnExistingLeadWarnsAndKeepsTheToolPath()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var canvas = new CamCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
			var part = CAMShapeTool.CreateCAMShape([CircleTool.GetCircle(new CircleParameter(new UnitPoint(80, 80), 30))]);
			canvas.DataModel.AddObject(part);
			var contour = part.CAMShapeParam.ClosedShapeOuterLayer;
			var lead = new OuterCloseShapeLeadPoint { OriginalDrawObject = contour, CamShape = part };
			canvas.ToolPath.Add(lead);
			canvas.DataModel.UndoRedoBuffer.Clear();
			int warnings = 0;
			canvas.PresentCommandDialog = (message, _, buttons, icon) =>
			{
				Assert.Equal(CommonFunction.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), message);
				Assert.Equal(CommonEnums.MessageBoxButtons.Ok, buttons);
				Assert.Equal(CommonEnums.MessageBoxIcon.Information, icon);
				warnings++;
				return Task.FromResult(CommonEnums.MessageBoxResult.Ok);
			};
			var command = new MicroJointCommand();
			canvas.SetCommand(command);
			command.Execute(new UnitPoint(110, 80), [part], CommandEnums.CommandSenderType.MouseUp);
			Assert.Equal(1, warnings);
			Assert.Same(lead, canvas.ToolPath.FindLeadPoint(contour));
			Assert.Same(command, canvas.CurrentCommand);
			Assert.False(canvas.DataModel.UndoRedoBuffer.CanUndo);
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(CommonEnums.MessageBoxResult.Yes)]
	[InlineData(CommonEnums.MessageBoxResult.No)]
	public async Task ExplodingCommonCutWaitsForConfirmation(CommonEnums.MessageBoxResult answer)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CamCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CamCanvasControl { CurrentCanvas = canvas };
			var part = CAMShapeTool.CreateCAMShape([CircleTool.GetCircle(new CircleParameter(new UnitPoint(80, 80), 30))]);
			part.CommoncutGroupId = 3;
			canvas.DataModel.AddObject(part);
			canvas.DataModel.AddObjectToSelectedList(part);
			canvas.DataModel.UndoRedoBuffer.Clear();
			var edge = Assert.Single(part.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
			edge.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
			var choice = new TaskCompletionSource<CommonEnums.MessageBoxResult>(TaskCreationOptions.RunContinuationsAsynchronously);
			canvas.PresentCommandDialog = (_, _, buttons, _) =>
			{
				Assert.Equal(CommonEnums.MessageBoxButtons.YesNo, buttons);
				return choice.Task;
			};
			var command = new CommonCutBySelectionCommand();
			canvas.SetCommand(command);
			var operation = command.ExplodeSelectedCommoncutShapesAsync();
			Assert.False(operation.IsCompleted);
			Assert.Equal(3, part.CommoncutGroupId);
			Assert.False(canvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted);
			choice.SetResult(answer);
			await operation.WaitAsync(TimeSpan.FromSeconds(5));

			bool accepted = answer == CommonEnums.MessageBoxResult.Yes;
			Assert.Equal(accepted ? CommonConstants.DefaultCommonCutGroupId : 3, part.CommoncutGroupId);
			Assert.Equal(accepted ? CommonEnums.eOperationMode.Cutting : CommonEnums.eOperationMode.CommonCutConsider, edge.OperationMode.Mode);
			Assert.Equal(accepted, canvas.DataModel.UndoRedoBuffer.CanUndo);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task RemnantPreviewSelectsTheSameRegionAfterResizeAndEscapeDiscardsTheDraft()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var remnant = new StockUsedSheetInfo
			{
				Width = 100,
				Height = 100,
				RemainingSheetBoundingBox = new RectangleF(450, 200, 100, 100),
				UsedPortionInfo = StockUsedPortionInfo.CreateNew([], []),
			};
			var dialog = new FrmStockSheetSaveDialogNew(new StockHelper.DummyUsedSheetInfo
			{
				SheetRectangle = new RectangleF(0, 0, 1000, 500),
				LatestStockUsedSheetInfos = [remnant],
			}) { Width = 344, Height = 500 };
			var owner = new Window();
			var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			dialog.Loaded += (_, _) => loaded.SetResult();
			int saveCount = 0;
			dialog.SaveSheetStockDelegate = (stock, _) =>
			{
				Assert.Equal("saved", stock.Code);
				Assert.Equal(100, stock.Width);
				saveCount++;
				return true;
			};
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				await loaded.Task.WaitAsync(TimeSpan.FromSeconds(5));
				var preview = Assert.IsType<RemnantSavePreview>(dialog.Content);
				var viewport = preview.FindControl<Grid>("previewViewport");
				var editorPanel = preview.FindControl<Grid>("pnlSaveDialog");
				Assert.NotNull(preview.FindControl<Image>("previewCamCanvas").Source);
				ClickPreview(new Point(5, 5));
				Assert.False(editorPanel.IsVisible);

				ClickPreview(new Rect(viewport.Bounds.Size).Center);
				var editor = Assert.IsType<UcStockSheetSaveDialog>(Assert.Single(editorPanel.Children));
				editor.FindControl<TextBox>("txtSheetCode").Text = "discarded";
				dialog.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
				Assert.False(editorPanel.IsVisible);
				Assert.Equal(0, saveCount);

				dialog.Width = 624;
				dialog.Height = 312;
				dialog.UpdateLayout();
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				ClickPreview(new Rect(viewport.Bounds.Size).Center);
				editor = Assert.IsType<UcStockSheetSaveDialog>(Assert.Single(editorPanel.Children));
				var code = editor.FindControl<TextBox>("txtSheetCode");
				Assert.True(string.IsNullOrEmpty(code.Text));
				code.Text = "saved";
				editor.FindControl<Button>("btnOK").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.Equal(1, saveCount);
				Assert.False(editorPanel.IsVisible);
				Assert.True(dialog.IsVisible);
				dialog.Close();
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.True(owner.IsVisible);

				void ClickPreview(Point position)
				{
					Point target = viewport.TranslatePoint(position, dialog).Value;
					dialog.MouseDown(target, MouseButton.Left);
					dialog.MouseUp(target, MouseButton.Left);
				}
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task NewSheetRejectsInvalidLengthAndAcceptsCorrectedLengthAfterResize()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var sheet = new NewSheetInputParam { Width = 3000, Height = 1500 };
			var dialog = new DrawingInputWindow(sheet, false, true);
			var owner = new Window();
			owner.Show();

			try
			{
				var completion = dialog.ShowDialog(owner);
				var length = dialog.GetVisualDescendants().OfType<TextBox>().First();
				var ok = ((DrawingInputForm)dialog.Content).FindControl<Button>("btnOk");
				length.Text = "0";
				ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.True(dialog.IsVisible);
				Assert.False(dialog.Accepted);
				Assert.Contains("invalid", length.Classes);

				dialog.Width = 320;
				dialog.MaxHeight = 200;
				dialog.UpdateLayout();
				Assert.Equal("0", length.Text);
				Assert.Same(length, dialog.FocusManager?.GetFocusedElement());

				length.Text = "2400";
				ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.True(dialog.Accepted);
				Assert.Equal(2400, sheet.Width);
				Assert.Equal(1500, sheet.Height);
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(true, 160)]
	[InlineData(false, 100)]
	public async Task HostedRectanglePropertiesOnlyUpdateGeometryOnConfirmation(bool accept, double expectedLength)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
			var rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(10, 60), 100, 50));
			canvas.DataModel.AddObject(rectangle);
			var window = new Window { Width = 360, Height = 640 };
			window.Show();
			try
			{
				canvas.PresentProperties = form =>
				{
					window.Content = form;
					form.Init();
					window.UpdateLayout();
					var length = form.CurrentControl.FindControl<TextBox>("txtWidth");
					Assert.True(length.Focus());
					length.SetCurrentValue(TextBox.TextProperty, "160");

					window.Width = 640;
					window.Height = 360;
					window.UpdateLayout();
					Assert.Equal("160", length.Text);
					var buttons = form.FindControl<Control>("ucButtonsControl");
					var action = buttons.FindControl<Button>(accept ? "btnOk" : "btnCancel");
					action.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
					return Task.CompletedTask;
				};

				await new PropertyCommand(canvas).UpdateProperties(canvas, [rectangle]);
				Assert.Equal(expectedLength, rectangle.RectangleParam.Width);
				Assert.Equal(50, rectangle.RectangleParam.Height);
				Assert.True(window.IsVisible);
			}
			finally
			{
				window.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(false, false, true, CommonEnums.SheetOperationMode.All)]
	[InlineData(true, false, true, CommonEnums.SheetOperationMode.Selected)]
	[InlineData(false, true, true, CommonEnums.SheetOperationMode.Selected)]
	[InlineData(false, true, false, CommonEnums.SheetOperationMode.Cancel)]
	public async Task ToolPathScopeRetainsTheChoiceAcrossResizeAndLeavesItsHostOpen(
		bool marking, bool selectFirst, bool apply, CommonEnums.SheetOperationMode expected)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var scope = new ToolPathScope(marking);
			var host = new Window { Width = 360, Height = 640, Content = scope };
			int completions = 0;
			scope.Finished += () => completions++;
			host.Show();

			try
			{
				var firstChoice = scope.FindControl<RadioButton>("rbtnApplyForThisSheetOnly");
				if (selectFirst)
					firstChoice.IsChecked = true;

				host.Width = 640;
				host.Height = 360;
				host.UpdateLayout();
				Assert.Equal(marking || selectFirst, firstChoice.IsChecked);
				Assert.Equal(CommonEnums.SheetOperationMode.Cancel, scope.Selection);

				var action = scope.FindControl<Button>(apply ? "btnApply" : "btnCancel");
				action.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.Equal(expected, scope.Selection);
				Assert.Equal(1, completions);
				Assert.True(host.IsVisible);
			}
			finally
			{
				host.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(CommonEnums.ApplyOperationMode.OnlyCurrentPart, true, CommonEnums.ApplyOperationMode.OnlyCurrentPart)]
	[InlineData(CommonEnums.ApplyOperationMode.SamePositionParts, true, CommonEnums.ApplyOperationMode.SamePositionParts)]
	[InlineData(CommonEnums.ApplyOperationMode.AllIdenticalParts, true, CommonEnums.ApplyOperationMode.AllIdenticalParts)]
	[InlineData(CommonEnums.ApplyOperationMode.AllIdenticalParts, false, CommonEnums.ApplyOperationMode.Cancel)]
	public async Task PartScopeReturnsOnlyTheConfirmedChoiceAfterResize(CommonEnums.ApplyOperationMode choice, bool apply,
		CommonEnums.ApplyOperationMode expected)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var scope = new PartScopeSelection(CommonEnums.ApplyOperationMode.Cancel);
			scope.UseTouchLayout();
			var host = new Window { Width = 360, Height = 640, Content = scope };
			int completions = 0;
			scope.Finished += () => completions++;
			host.Show();
			try
			{
				Assert.Equal(CommonEnums.ApplyOperationMode.OnlyCurrentPart, scope.Selection);
				scope.Selection = choice;
				host.Width = 640;
				host.Height = 360;
				host.UpdateLayout();
				Assert.Equal(choice, scope.Selection);
				Assert.Equal(CommonEnums.ApplyOperationMode.Cancel, scope.Result);

				var action = scope.FindControl<Button>(apply ? "btnApply" : "btnCancel");
				action.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				scope.FindControl<Button>("btnApply").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.Equal(expected, scope.Result);
				Assert.Equal(1, completions);
				Assert.True(host.IsVisible);
			}
			finally
			{
				host.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(0, (int)BevelScopePreview.Operation.RemoveTop)]
	[InlineData(2, (int)BevelScopePreview.Operation.RemoveBottom)]
	[InlineData(3, (int)BevelScopePreview.Operation.RemoveAll)]
	public async Task BevelRemovalScopeCancellationKeepsTheSelectedType(int removalType, int preview)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var form = new DeleteBevelInput(removalType);
			int completions = 0;
			form.Finished += () => completions++;
			form.SelectScope = operation =>
			{
				Assert.Equal((BevelScopePreview.Operation)preview, operation);
				return Task.FromResult(CommonEnums.ApplyOperationMode.Cancel);
			};

			await form.Confirm();
			Assert.Equal(CommonEnums.ApplyOperationMode.Cancel, form.Result);
			Assert.Equal(removalType, form.RemovalType);
			Assert.Equal(0, completions);

			form.SelectScope = operation =>
			{
				Assert.Equal((BevelScopePreview.Operation)preview, operation);
				return Task.FromResult(CommonEnums.ApplyOperationMode.OnlyCurrentPart);
			};
			await form.Confirm();
			await form.Confirm();
			Assert.Equal(CommonEnums.ApplyOperationMode.OnlyCurrentPart, form.Result);
			Assert.Equal(1, completions);
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task CamContourWarningReturnsTheEditChoiceWithoutClosingItsHost(bool edit)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var warning = new CamShapeError();
			warning.Classes.Add("touch");
			var host = new Window { Width = 360, Height = 640, Content = warning };
			int completions = 0;
			warning.Finished += () => completions++;
			host.Show();

			try
			{
				host.Width = 640;
				host.Height = 360;
				host.UpdateLayout();
				Assert.False(warning.EditInCad);
				var action = warning.FindControl<Button>(edit ? "btnYes" : "btnNo");
				action.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.Equal(edit, warning.EditInCad);
				Assert.Equal(1, completions);
				Assert.True(host.IsVisible);
			}
			finally
			{
				host.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task SheetSizeFormValidatesAfterResizeAndReturnsOnlyAnAcceptedEdit()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var draft = new NewSheetSize { Width = 500, Height = 300, UsedWidth = 100, UsedHeight = 65 };
			var form = new PropertyGridForm(CommonEnums.PropertyGridUserControlType.SheetSize, draft, useApplyButton: false);
			form.UseTouchLayout();
			var host = new Window { Width = 360, Height = 640, Content = form };
			int completions = 0;
			form.Finished += () => completions++;
			host.Show();
			try
			{
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				var sheet = form.GetVisualDescendants().OfType<UcSheetSizeInputDialog>().Single();
				var length = sheet.FindControl<TextBox>("txtActualHeight");
				var ok = form.FindControl<Button>("btnOk");
				length.Text = "0";
				host.Width = 640;
				host.Height = 360;
				host.UpdateLayout();
				ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.False(form.Accepted);
				Assert.Equal(0, completions);
				Assert.Equal(500, draft.Width);

				length.Text = "675";
				ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.True(form.Accepted);
				Assert.Equal(1, completions);
				Assert.Equal(675, draft.Width);
				Assert.Equal(100, draft.UsedWidth);
				Assert.True(host.IsVisible);

				var cancelled = new PropertyGridForm(CommonEnums.PropertyGridUserControlType.SheetSize,
					new NewSheetSize { Width = 675, Height = 300 }, useApplyButton: false);
				cancelled.UseTouchLayout();
				int cancellations = 0;
				cancelled.Finished += () => cancellations++;
				host.Content = cancelled;
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				cancelled.FindControl<Button>("btnNo").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.False(cancelled.Accepted);
				Assert.Equal(1, cancellations);
				Assert.True(host.IsVisible);
			}
			finally
			{
				host.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task NewCamJobReturnsDraftDimensionsWithoutChangingTheActiveJob()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var active = Configuration.GetConfiguration();
			double previousWidth = active.SheetWidth;
			double previousHeight = active.SheetHeight;
			var options = new UcOptionDialog { IsJobPreparation = true, IsContinuous = false };
			options.LoadTabs([CommonEnums.OptionDialogTabs.SheetSize, CommonEnums.OptionDialogTabs.SheetMargins]);
			options.UseTouchLayout();
			var sheet = options.FindControl<SheetSizeSettings>("sheetSizeSettings");
			sheet.FindControl<Control>("uc3DPartPreview").IsVisible = false;
			var host = new Window { Width = 360, Height = 640, Content = options };
			host.Show();
			try
			{
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				sheet.FindControl<TextBox>("txtSheetWidth").Text = "875";
				sheet.FindControl<TextBox>("txtSheetHeight").Text = "425";
				host.Width = 768;
				host.Height = 1024;
				host.UpdateLayout();
				Assert.Null(options.PreparedJob);
				Assert.True(options.TrySaveAllConfig());
				Assert.Equal(875, options.PreparedJob.SheetWidth);
				Assert.Equal(425, options.PreparedJob.SheetHeight);
				Assert.Equal(previousWidth, active.SheetWidth);
				Assert.Equal(previousHeight, active.SheetHeight);
			}
			finally
			{
				host.Close();
				options.Dispose();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task DetectErrorKeepsInvalidToleranceOpenAndReturnsTheValidFix()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var data = new DetectErrorInputParam { Tolerance = 1 };
			var input = new DetectErrorInput(data);
			input.UseTouchLayout();
			var host = new Window { Width = 360, Height = 640, Content = input };
			int completions = 0;
			input.Finished += () => completions++;
			host.Show();
			try
			{
				var tolerance = input.FindControl<TextBox>("txtTolerance");
				var fix = input.FindControl<Button>("btnFixError");
				tolerance.Text = "0";
				fix.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.True(input.FindControl<TextBlock>("validationMessage").IsVisible);
				Assert.False(input.IsOkClicked);
				Assert.Equal(1, data.Tolerance);
				Assert.Equal(0, completions);

				tolerance.Text = "2";
				fix.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.Equal(2, data.Tolerance);
				Assert.Equal(CommandEnums.ErrorDisplayCommandType.Fix, input.CommandType);
				Assert.True(input.IsOkClicked);
				Assert.Equal(1, completions);
				Assert.True(host.IsVisible);
			}
			finally
			{
				host.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public void InvalidSheetDxfLeavesTheDimensionsAndStockSelectionUntouched()
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-sheet-dxf-");
		try
		{
			string file = Path.Combine(directory.FullName, "broken.dxf");
			var sheet = new NewSheetInputParam { Width = 2350, Height = 1500 };
			foreach (var content in new[] { "Not a DXF", "0\nSECTION\n2\nENTITIES\n0\nLINE\n" })
			{
				File.WriteAllText(file, content);

				Assert.False(sheet.TryImportDxf(file));
				Assert.Equal(2350, sheet.Width);
				Assert.Equal(1500, sheet.Height);
				Assert.False(sheet.IsDXFSheet);
				Assert.False(sheet.HasSheetStock);
				Assert.Null(sheet.SelectedStockSheetInfo);
			}
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public async Task StockCancellationInHostedSheetFormKeepsTheDraftAndASelectionCompletesIt()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var sheet = new NewSheetInputParam { Width = 3000, Height = 1500 };
			var form = new DrawingInputForm(sheet, showMouseInput: false, inlineActions: true);
			DialogHelper.ApplyLocalizedResources(form, "frminputdialogv2");
			var window = new Window { Content = form, Width = 360, Height = 640 };
			int completed = 0;
			form.Finished += () => completed++;
			var stock = new StockSheetInfo { Width = 1200, Height = 600 };

			window.Show();
			try
			{
				var length = form.GetVisualDescendants().OfType<TextBox>().First();
				var stockButton = form.GetVisualDescendants().OfType<Button>().Single(button =>
					Avalonia.Automation.AutomationProperties.GetAutomationId(button) == "method_0");
				length.Focus();
				length.Text = "2350";
				stockButton.Focus();
				form.SelectStock = () => Task.CompletedTask;
				stockButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				window.Width = 640;
				window.Height = 360;
				window.UpdateLayout();

				Assert.False(form.Accepted);
				Assert.Equal(0, completed);
				Assert.Equal("2350", length.Text);
				Assert.Same(stockButton, window.FocusManager?.GetFocusedElement());

				form.SelectStock = () =>
				{
					sheet.SelectStock(stock);
					form.Accept();
					return Task.CompletedTask;
				};
				stockButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				stockButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.Equal(1, completed);
				Assert.True(form.Accepted);
				Assert.Same(stock, sheet.SelectedStockSheetInfo);
				Assert.True(window.IsVisible);
			}
			finally
			{
				window.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData("btnYes", CommonEnums.MessageBoxResult.Yes)]
	[InlineData("btnNo", CommonEnums.MessageBoxResult.No)]
	public async Task OwnedSheetConfirmationReturnsTheChosenAction(string action, CommonEnums.MessageBoxResult expected)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var owner = new Window();
			owner.Show();
			try
			{
				var completion = DialogHelper.ShowOwnedMessageAsync(owner, "Delete sheet 2?", "Delete Sheet",
					CommonEnums.MessageBoxButtons.YesNo, CommonEnums.MessageBoxIcon.Question);
				var confirmation = Assert.IsType<FrmMessageBoxExtended>(Assert.Single(owner.OwnedWindows));
				Assert.False(completion.IsCompleted);
				Assert.IsType<DialogMessage>(confirmation.Content).FindControl<Button>(action)
					.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

				Assert.Equal(expected, await completion.WaitAsync(TimeSpan.FromSeconds(5)));
				Assert.True(owner.IsVisible);
				Assert.Empty(owner.OwnedWindows);
			}
			finally
			{
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task CanvasWarningOpensAfterInputWhileOwnerRemainsVisible(bool closeOwner)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
			var owner = new Window { Content = canvas.DirectXCanvas };
			owner.Show();
			try
			{
				var completion = canvas.ShowCommandDialog("Select the part", "Select Shape",
					CommonEnums.MessageBoxButtons.Ok, CommonEnums.MessageBoxIcon.Error);
				Assert.Empty(owner.OwnedWindows);
				if (closeOwner)
				{
					owner.Close();
					Assert.Equal(CommonEnums.MessageBoxResult.Cancel, await completion.WaitAsync(TimeSpan.FromSeconds(5)));
					Assert.Empty(owner.OwnedWindows);
					return true;
				}

				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
				var warning = Assert.IsType<FrmMessageBoxExtended>(Assert.Single(owner.OwnedWindows));
				Assert.Equal("Select Shape", warning.Title);
				Assert.False(completion.IsCompleted);
				Assert.IsType<DialogMessage>(warning.Content).FindControl<Button>("btnYes")
					.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.Equal(CommonEnums.MessageBoxResult.Ok, await completion.WaitAsync(TimeSpan.FromSeconds(5)));
				Assert.Empty(owner.OwnedWindows);
				Assert.True(owner.IsVisible);
			}
			finally
			{
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task PartQuantityKeepsTheDraftOpenUntilAnAllowedValueIsConfirmed()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var part = new SinglePartInfo { TotalParts = 4, NestedParts = 2 };
			var form = new EditPartQuantityForm(part);
			var quantity = form.FindControl<TextBox>("txtQuantity");
			var accept = form.FindControl<Button>("btnOk");
			int finishes = 0;
			form.Finished += () => finishes++;

			quantity.Text = "1";
			accept.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			Assert.True(form.FindControl<TextBlock>("QuantityError").IsVisible);
			Assert.Equal(4, part.TotalParts);
			Assert.Equal(0, finishes);

			quantity.Text = "5";
			accept.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			Assert.False(form.IsCancel);
			Assert.Equal(5, part.TotalParts);
			Assert.Equal(1, finishes);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task PartQuantityAndActionsFitBesideEachOtherInAShortViewport()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var form = new EditPartQuantityForm(new SinglePartInfo { TotalParts = 2 });
			form.UseTouchLayout();
			form.SetSideActions(true);
			var host = new Window { Content = form, Width = 430, Height = 92 };
			host.Show();
			try
			{
				host.UpdateLayout();
				var body = form.FindControl<ScrollViewer>("QuantityBody");
				var quantity = form.FindControl<TextBox>("txtQuantity");
				var actions = form.FindControl<Border>("QuantityActions");
				Assert.True(body.Viewport.Height >= quantity.Bounds.Height);
				Assert.True(quantity.Bounds.Height >= 44);
				Assert.Equal(1, Grid.GetColumn(actions));
				Assert.True(actions.Bounds.Height >= 44);
			}
			finally
			{
				host.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(CommonEnums.MessageBoxButtons.YesNoCancel, false, false, CommonEnums.MessageBoxResult.Cancel)]
	[InlineData(CommonEnums.MessageBoxButtons.YesNoCancel, false, true, CommonEnums.MessageBoxResult.Cancel)]
	[InlineData(CommonEnums.MessageBoxButtons.YesNo, true, true, CommonEnums.MessageBoxResult.No)]
	public async Task DismissingConfirmationLeavesParentDraftOpen(CommonEnums.MessageBoxButtons buttons,
		bool noIsCancel, bool dismissWithEscape, CommonEnums.MessageBoxResult expected)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var owner = new Window();
			var sheet = new NewSheetInputParam { Width = 3000, Height = 1500 };
			var parent = new DrawingInputWindow(sheet, false, true);
			owner.Show();

			try
			{
				var parentCompletion = parent.ShowDialog(owner);
				var length = parent.GetVisualDescendants().OfType<TextBox>().First();
				length.Text = "2000";
				var confirmation = new FrmMessageBoxExtended(new string('a', 1400), "Confirm",
					buttons, CommonEnums.MessageBoxIcon.Warning, noIsCancel: noIsCancel);
				var confirmationCompletion = confirmation.ShowDialog(parent);
				if (dismissWithEscape)
					confirmation.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
				else
					confirmation.Close();
				await confirmationCompletion.WaitAsync(TimeSpan.FromSeconds(5));

				Assert.Equal(expected, confirmation.Outcome);
				Assert.True(parent.IsVisible);
				Assert.False(parentCompletion.IsCompleted);
				Assert.Equal("2000", length.Text);

				parent.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
				await parentCompletion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.False(parent.Accepted);
				Assert.True(owner.IsVisible);
			}
			finally
			{
				if (parent.IsVisible)
					parent.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(CommandEnums.CommandStatusExtended.Step1)]
	[InlineData(CommandEnums.CommandStatusExtended.Step3)]
	public async Task CancellingPointSelectionClosesTheHiddenDimensionDialog(CommandEnums.CommandStatusExtended placementStep)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var owner = new Window();
			owner.Show();
			var dialog = new PropertyGridWindow();
			var closed = false;
			dialog.Closed += (_, _) => closed = true;

			try
			{
				var completion = dialog.ShowDialog(owner);
				dialog.IsHidden = true;
				dialog.Hide();
				var command = new LinearDimensionCommand(true, null, dialog.Form)
				{
					CurrentCommandStatusExtended = placementStep
				};

				command.Cancel();

				Assert.True(closed);
				Assert.True(owner.IsVisible);
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
			}
			finally
			{
				if (!closed)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task EscapeClosesCustomSortWithoutApplying()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var owner = new Window();
			var content = new FrmSortPartsDialog([], Configuration.CreateApplicationDefaults());
			var window = new FrmSortPartsDialogWindow(content);
			owner.Show();
			try
			{
				var completion = window.ShowDialog(owner);
				window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
				await completion.WaitAsync(TimeSpan.FromSeconds(5));

				Assert.False(content.Accepted);
				Assert.True(owner.IsVisible);
			}
			finally
			{
				if (window.IsVisible)
					window.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task RestoringConsumableCostsRevertsPriceAndCurrency(bool embedded)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var owner = new Window();
			var form = new ConsumableCostForm();
			if (embedded)
				form.Classes.Add("touch");
			Window dialog = embedded ? new Window { Width = 360, Height = 640, Content = form }
				: new FrmConsumableCostManagment(form);
			var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			dialog.Loaded += (_, _) => loaded.SetResult();
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				await loaded.Task.WaitAsync(TimeSpan.FromSeconds(5));
				var currency = form.FindControl<ComboBox>("cbCurrency");
				var price = form.FindControl<TextBox>("txtTorchPrice");
				var previousCurrency = currency.SelectedItem;
				var previousPrice = price.Text;
				Assert.NotNull(previousCurrency);

				currency.SelectedIndex = (currency.SelectedIndex + 1) % currency.Items.Count;
				Assert.True(price.Focus());
				price.SelectAll();
				dialog.KeyTextInput("19");
				Assert.NotSame(previousCurrency, currency.SelectedItem);
				Assert.Equal("19", price.Text);
				var restore = form.FindControl<Button>("btnReset");
				restore.Focus();
				restore.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);

				Assert.Same(previousCurrency, currency.SelectedItem);
				Assert.Equal(previousPrice, price.Text);
				dialog.Close();
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task CompactArrayKeepsBothDraftsAndReturnsThePolarCenterPick()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var input = new CopyAsArrayByOptionCadInputParam();
			var owner = new Window();
			var dialog = new FrmCopyAsArrayDialog(input) { Width = 344 };
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				var form = Assert.IsType<CopyArrayInput>(dialog.Content);
				var rectangular = form.FindControl<RadioButton>("radioAsRectangularArray");
				var polar = form.FindControl<RadioButton>("radioAsPolarArray");
				var rows = form.FindControl<TextBox>("txtRowQuantity");
				var parts = form.FindControl<TextBox>("txtPartQuantity");
				rows.Text = "2";
				polar.IsChecked = true;
				polar.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.False(rows.IsEffectivelyVisible);
				Assert.True(parts.IsEffectivelyVisible);
				parts.Text = "3";

				rectangular.IsChecked = true;
				rectangular.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.True(rows.IsEffectivelyVisible);
				Assert.Equal("2", rows.Text);
				polar.IsChecked = true;
				polar.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.Equal("3", parts.Text);
				form.FindControl<Button>("btnPickCenterPoint").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				await completion.WaitAsync(TimeSpan.FromSeconds(5));

				Assert.True(dialog.IsOkClicked);
				Assert.True(input.IsPcikCenterPoint);
				Assert.False(input.IsRectangularArray);
				Assert.Equal(3, input.PartsQty);
				Assert.True(owner.IsVisible);
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task PolarArrayReturnsToTheSameDraftAndOnlyCopiesAfterConfirmation()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
			var source = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(new UnitPoint(90, 50), 10));
			canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, source);
			canvas.DataModel.AddObjectToSelectedList(source);
			var command = new CopyAsArrayByOptionCadCommand();
			canvas.SetCommand(command);
			var shown = new List<CopyArrayInput>();
			canvas.PresentCopyArrayInput = async form =>
			{
				shown.Add(form);
				var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
				void Finish() => closed.TrySetResult();
				form.Finished += Finish;
				await closed.Task;
				form.Finished -= Finish;
			};

			command.Execute();
			var input = Assert.Single(shown);
			input.FindControl<TextBox>("txtRowQuantity").Text = "2";
			input.FindControl<RadioButton>("radioAsPolarArray").IsChecked = true;
			input.FindControl<RadioButton>("radioAsPolarArray").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			input.FindControl<TextBox>("txtPartQuantity").Text = "3";
			input.FindControl<Button>("btnPickCenterPoint").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
			Assert.Equal(CommandEnums.CommandStatusExtended.Step2, command.CurrentCommandStatusExtended);
			Assert.True(command.CaptureSnapPoint);
			Assert.Single(canvas.DataModel.DrawingObjects);

			command.Execute(new UnitPoint(40, 50), CommandEnums.CommandSenderType.MouseDown);
			Assert.Equal(2, shown.Count);
			Assert.Same(input, shown[1]);
			Assert.False(input.Accepted);
			Assert.Equal("2", input.FindControl<TextBox>("txtRowQuantity").Text);
			Assert.Equal("3", input.FindControl<TextBox>("txtPartQuantity").Text);
			Assert.Equal("40", input.FindControl<TextBox>("txtCenterPointX").Text);
			Assert.Equal("50", input.FindControl<TextBox>("txtCenterPointY").Text);
			Assert.Single(canvas.DataModel.DrawingObjects);

			input.FindControl<Button>("btnYes").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
			Assert.Equal(3, canvas.DataModel.DrawingObjects.Count);
			Assert.IsType<NoneCommand>(canvas.CurrentCommand);
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(CommonEnums.MessageBoxResult.Yes)]
	[InlineData(CommonEnums.MessageBoxResult.No)]
	[InlineData(CommonEnums.MessageBoxResult.Cancel)]
	public async Task MirrorCommitsOnceAfterConfirmationUsingTheTwoClickedPoints(CommonEnums.MessageBoxResult answer)
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
			var source = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(new UnitPoint(20, 30), 5));
			canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, source);
			canvas.DataModel.UndoRedoBuffer.Clear();
			canvas.DataModel.AddObjectToSelectedList(source);
			var completion = new TaskCompletionSource<CommonEnums.MessageBoxResult>(TaskCreationOptions.RunContinuationsAsynchronously);
			int prompts = 0;
			canvas.PresentCommandDialog = (_, _, buttons, _) =>
			{
				Assert.Equal(CommonEnums.MessageBoxButtons.YesNoCancel, buttons);
				prompts++;
				return completion.Task;
			};
			var command = new MirrorCadCommand(CommonEnums.eFlipType.YFlip);
			canvas.SetCommand(command);
			command.Execute();
			var start = new UnitPoint(60, 10);
			command.Execute(start, CommandEnums.CommandSenderType.MouseDown);
			command.Execute(start, CommandEnums.CommandSenderType.MouseDown);
			Assert.Equal(0, prompts);
			command.Execute(new UnitPoint(60, 90), CommandEnums.CommandSenderType.MouseDown);
			command.Execute(new UnitPoint(80, 20), CommandEnums.CommandSenderType.MouseDown);
			Assert.Equal(1, prompts);
			Assert.Same(source, Assert.Single(canvas.DataModel.ActiveLayer.Objects));
			Assert.False(canvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted);

			completion.SetResult(answer);
			await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
			Assert.IsType<NoneCommand>(canvas.CurrentCommand);
			Assert.Empty(canvas.DataModel.TemporaryLayer.Objects);
			var shapes = canvas.DataModel.ActiveLayer.Objects;
			if (answer == CommonEnums.MessageBoxResult.Cancel)
			{
				Assert.Same(source, Assert.Single(shapes));
				Assert.False(canvas.DataModel.UndoRedoBuffer.CanUndo);
			}
			else
			{
				Assert.Equal(answer == CommonEnums.MessageBoxResult.Yes, shapes.Contains(source));
				var mirrored = Assert.IsType<CircleTool>(Assert.Single(shapes, shape => !ReferenceEquals(shape, source)));
				Assert.Equal(100, mirrored.CircleParam.CenterPoint.XWhole, precision: 5);
				Assert.Equal(30, mirrored.CircleParam.CenterPoint.YWhole, precision: 5);
				Assert.True(canvas.DataModel.UndoRedoBuffer.DoUndo(canvas));
				var restored = Assert.IsType<CircleTool>(Assert.Single(canvas.DataModel.ActiveLayer.Objects));
				Assert.Equal(20, restored.CircleParam.CenterPoint.XWhole, precision: 5);
				Assert.Equal(30, restored.CircleParam.CenterPoint.YWhole, precision: 5);
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task CancellingScaleInputKeepsTheDraftOutOfTheDrawingAndSettings()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var canvas = new CadCanvas();
			canvas.Initialize();
			canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
			var source = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(new UnitPoint(40, 50), 10));
			canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, source);
			canvas.DataModel.AddObjectToSelectedList(source);
			var saved = canvas.ConfigurationSettings.ScaleInput;
			double previousFactor = saved.ScalingFactor;
			var confirmation = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
			int presentations = 0;
			canvas.PresentScaleInput = draft =>
			{
				presentations++;
				Assert.Equal(previousFactor, draft.ScalingFactor);
				draft.ScalingFactor = 2.5;
				return confirmation.Task;
			};
			var command = new ScaleCommand();
			canvas.SetCommand(command);
			command.Execute();
			command.Execute(new UnitPoint(0, 0), CommandEnums.CommandSenderType.MouseDown);
			command.Execute(new UnitPoint(10, 10), CommandEnums.CommandSenderType.MouseDown);

			Assert.Equal(1, presentations);
			Assert.Equal(new UnitPoint(0, 0), command.OriginPoint);
			confirmation.SetResult(false);
			await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);

			Assert.IsType<NoneCommand>(canvas.CurrentCommand);
			Assert.Same(source, Assert.Single(canvas.DataModel.DrawingObjects));
			Assert.Same(saved, canvas.ConfigurationSettings.ScaleInput);
			Assert.Equal(previousFactor, saved.ScalingFactor);
			Assert.False(canvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task ShortScaleFormKeepsActionsNextToTheFocusedField()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var form = new DrawingInputForm(new ScaleInputParam(), showMouseInput: false, inlineActions: false);
			DialogHelper.ApplyLocalizedResources(form, "frminputdialogv2");
			form.UseTouchLayout();
			form.Classes.Add("side-actions");
			var host = new Window { Width = 460, Height = 90, Content = form };
			host.Show();
			try
			{
				var fields = form.FindControl<ScrollViewer>("inputFields");
				var actions = form.FindControl<WrapPanel>("inputActions");
				Assert.Equal(1, Grid.GetColumnSpan(fields));
				Assert.Equal(0, Grid.GetRow(actions));
				Assert.Equal(1, Grid.GetColumn(actions));
				Assert.True(fields.Bounds.Height >= 44);
				Assert.True(actions.Bounds.Left >= fields.Bounds.Right);

				form.Classes.Remove("side-actions");
				host.Height = 360;
				host.UpdateLayout();
				Assert.Equal(2, Grid.GetColumnSpan(fields));
				Assert.Equal(1, Grid.GetRow(actions));
				Assert.True(actions.Bounds.Top >= fields.Bounds.Bottom);
			}
			finally
			{
				host.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Theory]
	[InlineData(".NEST")]
	[InlineData(".CCA")]
	public async Task NestingDocumentShowsASheetPreviewBeforeOpening(string extension)
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-nesting-preview-");
		try
		{
			string path = Path.Combine(directory.FullName, "sheet" + extension);
			File.Copy(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cad", "contours.NEST"), path);
			var sheet = SheetHelper.LoadSheet(path);
			Assert.NotNull(sheet);
			Assert.NotEmpty(sheet.ActiveLayer.Objects);
			await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
			await session.Dispatch(async () =>
			{
				using var selection = new OpenFileSelection(null, fileSystemOnly: true,
					CommonEnums.FileExtension.CCA, CommonEnums.FileExtension.LegacyCca, CommonEnums.FileExtension.ESSI);
				var host = new Window { Width = 360, Height = 640, Content = selection };
				host.Show();
				try
				{
					selection.PreviewDocument(path);
					var browser = (UcDesktopFolderBrowser)selection.FindControl<Border>("fileExplorerHost").Child;
					await browser.PreviewCompletion;
					host.UpdateLayout();
					Assert.True(browser.IsEffectivelyVisible);
					Assert.True(browser.PreviewHasDrawing);
					Assert.Empty(selection.SelectedFiles);
					selection.FindControl<Button>("btnOpen").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
					Assert.Equal(path, Assert.Single(selection.SelectedFiles));
				}
				finally
				{
					host.Close();
				}
				return true;
			}, CancellationToken.None);
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public void NestingSheetPreservesPartHistoryWhenSavedToTheWorkingFile()
	{
		var directory = Directory.CreateTempSubdirectory("steelscam-nesting-history-");
		try
		{
			ProtoBufInitializer.Init();
			string path = Path.Combine(directory.FullName, "sheet.NEST");
			CamSheetDocument.Create("Sheet", 500, 300).Save(path);
			var sheet = SheetHelper.LoadSheet(path);
			sheet.FileName = Path.Combine(directory.FullName, "history.CCM");
			sheet.UndoRedoBuffer = new UndoRedoBuffer();
			sheet.UndoRedoBuffer.AddCommand(new UndoRedoAddParts([]));
			Assert.True(SheetHelper.SaveSheet(sheet));
			Assert.True(SheetHelper.LoadSheet(sheet.FileName).UndoRedoBuffer.CanUndo);
		}
		finally
		{
			directory.Delete(recursive: true);
		}
	}

	[Fact]
	public async Task FolderPickerReturnsOnlyTheConfirmedDirectory()
	{
		var temporary = Directory.CreateTempSubdirectory("steelscam-folder-picker-");
		try
		{
			await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
			await session.Dispatch(async () =>
			{
				var ownerDraft = new TextBox { Text = "Existing setting" };
				var owner = new Window { Content = ownerDraft };
				owner.Show();
				try
				{
					var cancelled = new FolderSelectionDialog("Choose directory", temporary.FullName, allowNewFolder: true);
					var cancellation = cancelled.ShowDialog<string>(owner);
					cancelled.FindControl<Button>("cancelButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
					Assert.Null(await cancellation.WaitAsync(TimeSpan.FromSeconds(5)));
					Assert.True(owner.IsVisible);
					Assert.Equal("Existing setting", ownerDraft.Text);

					var selected = new FolderSelectionDialog("Choose directory", temporary.FullName, allowNewFolder: true);
					var selection = selected.ShowDialog<string>(owner);
					selected.FindControl<Button>("selectButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
					Assert.Equal(temporary.FullName, await selection.WaitAsync(TimeSpan.FromSeconds(5)));
					Assert.True(owner.IsVisible);
				}
				finally
				{
					owner.Close();
				}
				return true;
			}, CancellationToken.None);
		}
		finally
		{
			temporary.Delete();
		}
	}

	[Fact]
	public async Task LoopSettingsCommitOnlyAfterTheSelectedStrategyHasAValidLength()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var setting = new LoopSetting { IsArc = true, Radius = 5 };
			var owner = new Window();
			var dialog = new FrmLoopSettingDialog(setting) { Width = 344 };
			owner.Show();
			try
			{
				var completion = dialog.ShowDialog(owner);
				var form = Assert.IsType<LoopSettingForm>(dialog.Content);
				var length = form.FindControl<TextBox>("txtRadius");
				var ok = form.FindControl<Button>("btnOk");
				form.FindControl<RadioButton>("rbtnStrategy2").IsChecked = true;
				length.Text = "-1";
				ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				Assert.False(dialog.IsOkClicked);
				Assert.True(setting.IsArc);
				Assert.Equal(5, setting.Radius);
				Assert.Contains("invalid", length.Classes);

				length.Text = "8";
				ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				await completion.WaitAsync(TimeSpan.FromSeconds(5));
				Assert.True(dialog.IsOkClicked);
				Assert.False(setting.IsArc);
				Assert.Equal(8, setting.Radius);
			}
			finally
			{
				if (dialog.IsVisible)
					dialog.Close();
				owner.Close();
			}
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task CancellingHostedLoopSettingsPreservesTheCurrentStrategyAndLength()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(async () =>
		{
			var settings = new LoopSetting { IsArc = true, Radius = 5 };
			var canvas = new CamCanvas();
			canvas.PresentLoopSettings = form =>
			{
				form.FindControl<RadioButton>("rbtnStrategy2").IsChecked = true;
				var length = form.FindControl<TextBox>("txtRadius");
				length.Text = "8";
				form.SetShortLayout(true);
				Assert.Equal("8", length.Text);
				Assert.True(form.FindControl<RadioButton>("rbtnStrategy2").IsChecked);
				form.FindControl<Button>("btnCancel").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				return Task.CompletedTask;
			};

			Assert.False(await canvas.EditLoopSettings(settings));
			Assert.True(settings.IsArc);
			Assert.Equal(5, settings.Radius);
			return true;
		}, CancellationToken.None);
	}

	[Fact]
	public async Task DisplaySettingsRefreshSelectedLabelsWithoutChangingSelections()
	{
		await using var session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
		await session.Dispatch(() =>
		{
			var originalCulture = CultureInfo.CurrentUICulture;
			try
			{
				CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("tr-TR");
				var display = new DisplaySettings { RenderingMode = SceneRenderingMode.Automatic };
				var ruler = display.FindControl<ComboBox>("cmbRulerStyle");
				var rendering = display.FindControl<ComboBox>("cmbRendering3d");
				ruler.SelectedIndex = 1;

				CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ar-AE");
				display.RefreshLanguage();

				Assert.Equal(1, ruler.SelectedIndex);
				Assert.Equal(LocalizedText.Get("Wpf.ucoptiondialog.ThickRuler"), ruler.SelectionBoxItem);
				Assert.Equal(SceneRenderingMode.Automatic, display.RenderingMode);
				Assert.Equal(LocalizedText.Get("Rendering3D.Automatic"), rendering.SelectionBoxItem);
			}
			finally
			{
				CultureInfo.CurrentUICulture = originalCulture;
			}
		}, CancellationToken.None);
	}

}
