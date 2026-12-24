using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.CAD.DrawingDialogs.DrawingInputControls;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Styling;
using SteelsCAM.CadCam.CAD.Commands;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;
using Xunit;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.Tests
{
    /// <summary>Selection interaction tests.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class SelectionInteractionTests
    {
        /// <summary>Rejects a shape parameter that does not match the requested input control.</summary>
        [Fact]
        public void PropertyInputControlRejectsMismatchedParameterType()
        {
            System.ArgumentException exception = Assert.Throws<System.ArgumentException>(() =>
                DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Point, new CircleInputParameter()));

            Assert.Equal("drawingObjectParameter", exception.ParamName);
        }

        /// <summary>Rejects a missing shape parameter before selecting an input control.</summary>
        [Fact]
        public void PropertyInputControlRejectsNullParameter()
        {
            _ = Assert.Throws<System.ArgumentNullException>(() =>
                DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Point, null!));
        }

        /// <summary>Rejects shape enum values without a property input control.</summary>
        [Fact]
        public void PropertyInputControlRejectsUnknownShape()
        {
            _ = Assert.Throws<System.ArgumentOutOfRangeException>(() =>
                DrawingInputControlHelper.GetPropertyInputControlV2((CommonEnums.EShape)(-1), new CircleInputParameter()));
        }

        /// <summary>Clicking the only selected shape again clears selection.</summary>
        [Fact]
        public async Task ClickingTheOnlySelectedShapeAgainClearsSelection()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(100, 0)));
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, line);
                SelectCommand select = new();
                canvas.SetCommand(select);
                List<IDrawObject> hit = [line];

                select.Execute(new UnitPoint(50, 0), CommandEnums.CommandSenderType.MouseDown);
                select.Execute(new UnitPoint(50, 0), hit, CommandEnums.CommandSenderType.MouseUp);
                Assert.Equal(1, canvas.DataModel.SelectedCount);

                select.Execute(new UnitPoint(50, 0), CommandEnums.CommandSenderType.MouseDown);
                select.Execute(new UnitPoint(50, 0), hit, CommandEnums.CommandSenderType.MouseUp);
                Assert.Equal(0, canvas.DataModel.SelectedCount);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Canvas command changes notify both command apis.</summary>
        [Fact]
        public async Task CanvasCommandChangesNotifyBothCommandApis()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                int changes = 0;
                canvas.CommandChanged += (_, _) => changes++;

                canvas.SetCommand(CommonEnums.ECommandType.Select);
                canvas.SetCommand(new SelectCommand());
                canvas.CurrentCommand = new NoneCommand();

                Assert.Equal(CommonEnums.ECommandType.Select, canvas.ActiveCommandType);
                Assert.Equal(3, changes);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Joined node preview cancel and undo preserve both connected edges.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task JoinedNodePreviewCancelAndUndoPreserveBothConnectedEdges(bool dark)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                CadCanvasControl surface = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = surface;
                ContentControl inputHost = new();
                canvas.SetDrawingInputControl = (shape, command, status) =>
                    inputHost.Content = DrawingInputControlHelper.GetDrawingInputControl(shape, command, status);
                canvas.GetDrawingInputControl = () => Assert.IsType<UcEditMultipleDrawingObjectInputControl>(inputHost.Content);
                canvas.HideDrawingInputControl = () => inputHost.Content = null;
                DockPanel workspace = new();
                DockPanel.SetDock(inputHost, Dock.Bottom);
                workspace.Children.Add(inputHost);
                workspace.Children.Add(surface);
                Window window = new()
                {
                    Width = 800,
                    Height = 600,
                    Content = workspace,
                    RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light
                };
                window.Show();
                try
                {
                    UnitPoint joint = new(50, 20);
                    UnitPoint newJoint = new(56, 34);
                    LineTool first = LineTool.GetLine(new LineParameter(new UnitPoint(10, 20), joint));
                    LineTool second = LineTool.GetLine(new LineParameter(joint, new UnitPoint(90, 20)));
                    LineTool separate = LineTool.GetLine(new LineParameter(new UnitPoint(10, 60), new UnitPoint(30, 60)));
                    JoinTool drawing = JoinTool.GetJoinTool(new JointToolParameter { DrawingObjects = [first, second, separate] });
                    ICanvasLayer layer = canvas.DataModel.ActiveLayer;
                    canvas.DataModel.AddObject(layer, drawing);
                    canvas.DataModel.UndoRedoBuffer.Clear();

                    EditDrawingNodesCommand command = BeginNodeEdit(canvas, drawing, joint);
                    Assert.DoesNotContain(drawing, layer.Objects);
                    command.Execute(newJoint, CommandEnums.CommandSenderType.MouseMove);
                    Assert.Equal(newJoint, first.LineParam.EndPoint);
                    Assert.Equal(newJoint, second.LineParam.StartPoint);

                    command.Cancel();
                    Assert.Same(drawing, Assert.Single(layer.Objects));
                    Assert.Null(inputHost.Content);
                    Assert.Equal(joint, first.LineParam.EndPoint);
                    Assert.Equal(joint, second.LineParam.StartPoint);
                    Assert.False(canvas.DataModel.CanUndo());

                    command = BeginNodeEdit(canvas, drawing, joint);
                    command.Complete();
                    Assert.Same(command, canvas.CurrentCommand);
                    command.Execute(newJoint, CommandEnums.CommandSenderType.MouseDown);
                    Assert.Equal(newJoint, first.LineParam.EndPoint);
                    Assert.Equal(newJoint, second.LineParam.StartPoint);
                    Assert.Same(drawing, Assert.Single(layer.Objects));
                    Assert.Null(inputHost.Content);

                    Assert.True(canvas.DataModel.DoUndo(canvas));
                    Assert.Equal(joint, first.LineParam.EndPoint);
                    Assert.Equal(joint, second.LineParam.StartPoint);
                    Assert.True(canvas.DataModel.DoRedo(canvas));
                    Assert.Equal(newJoint, first.LineParam.EndPoint);
                    Assert.Equal(newJoint, second.LineParam.StartPoint);
                    Assert.Equal(new UnitPoint(10, 60), separate.LineParam.StartPoint);
                }
                finally
                {
                    window.Close();
                }

                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Joined edit without a hit leaves the drawing on its layer.</summary>
        [Fact]
        public async Task JoinedEditWithoutAHitLeavesTheDrawingOnItsLayer()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.SetDrawingInputControl = (_, _, _) => { };
                canvas.GetDrawingInputControl = () => new UcEditMultipleDrawingObjectInputControl();
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(10, 20), new UnitPoint(50, 20)));
                JoinTool drawing = JoinTool.GetJoinTool(new JointToolParameter(line));
                ICanvasLayer layer = canvas.DataModel.ActiveLayer;
                canvas.DataModel.AddObject(layer, drawing);
                canvas.DataModel.UndoRedoBuffer.Clear();

                UnitPoint miss = new(200, 200);
                EditDrawingNodesCommand command = BeginNodeEdit(canvas, drawing, miss);
                command.Execute(miss, CommandEnums.CommandSenderType.MouseMove);
                Assert.Same(drawing, Assert.Single(layer.Objects));
                command.Cancel();
                Assert.Same(drawing, Assert.Single(layer.Objects));
                Assert.False(canvas.DataModel.CanUndo());
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Editing a joined circle changes its radius and leaves the other edges alone.</summary>
        [Fact]
        public async Task EditingAJoinedCircleChangesItsRadiusAndLeavesTheOtherEdgesAlone()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                UcEditMultipleDrawingObjectInputControl control = new();
                canvas.SetDrawingInputControl = (_, _, _) => { };
                canvas.GetDrawingInputControl = () => control;
                UnitPoint center = new(40, 40);
                CircleTool circle = CircleTool.GetCircle(new CircleParameter(center, 10));
                UnitPoint lineStart = new(75, 40);
                LineTool line = LineTool.GetLine(new LineParameter(lineStart, new UnitPoint(100, 40)));
                JoinTool drawing = JoinTool.GetJoinTool(new JointToolParameter { DrawingObjects = [circle, line] });
                canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, drawing);
                canvas.DataModel.UndoRedoBuffer.Clear();

                EditDrawingNodesCommand command = BeginNodeEdit(canvas, drawing, new UnitPoint(50, 40));
                command.Execute(new UnitPoint(55, 40), CommandEnums.CommandSenderType.MouseDown);

                Assert.Equal(15, circle.CircleParam.Radius);
                Assert.Equal(center, circle.CircleParam.CenterPoint);
                Assert.Equal(lineStart, line.LineParam.StartPoint);
                Assert.True(canvas.DataModel.DoUndo(canvas));
                Assert.Equal(10, circle.CircleParam.Radius);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        private static EditDrawingNodesCommand BeginNodeEdit(CadCanvas canvas, IDrawObject drawing, UnitPoint location)
        {
            EditDrawingNodesCommand command = new();
            canvas.SetCommand(command);
            canvas.NewDrawingObject = drawing;
            canvas.MousePoint = location;
            command.Execute();
            return command;
        }
    }
}
