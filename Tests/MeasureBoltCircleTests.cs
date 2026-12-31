using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Avalonia.Media;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Localization;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class MeasureBoltCircleTests
    {
        private sealed class Drawing(CadCanvas canvas, Window window)
        {
            public CadCanvas Canvas => canvas;

            public T Start<T>() where T : BaseCommand, IToolWithSettings, new()
            {
                T command = new();
                canvas.SetCommand(command);
                command.Execute();
                window.Content = command.Settings;
                Dispatcher.UIThread.RunJobs();
                return command;
            }

            public T Find<T>(string name) where T : Control
            {
                return Assert.Single(window.GetVisualDescendants().OfType<T>(), control => control.Name == name);
            }

            public void Set(string name, string value)
            {
                Find<TextBox>(name).Text = value;
                Dispatcher.UIThread.RunJobs();
            }

            public void Apply()
            {
                Find<Button>("toolApply").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Dispatcher.UIThread.RunJobs();
            }

            public void Escape()
            {
                Assert.True(canvas.HandleDrawingKeyDown(Key.Escape, KeyModifiers.None));
                Dispatcher.UIThread.RunJobs();
            }
        }

        [Fact]
        public Task MeasureIsLiveThenFrozenAndRepeatsWithoutChangingDrawingOrUndo()
        {
            return OnDrawing(drawing =>
            {
                CircleTool existing = CircleTool.GetCircle(new CircleParameter(new UnitPoint(20, 20), 5));
                drawing.Canvas.DataModel.ActiveLayer.AddObject(existing);
                drawing.Canvas.DataModel.AddObjectToSelectedList(existing);
                MeasureCadCommand command = drawing.Start<MeasureCadCommand>();
                Assert.True(command.CaptureSnapPoint);
                command.Execute(new UnitPoint(0, 0), CommandEnums.CommandSenderType.MouseDown);
                command.Execute(new UnitPoint(3, 4), CommandEnums.CommandSenderType.MouseMove);
                string expected = string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("CadMeasure.Result"),
                    5.0, 3.0, 4.0, Math.Atan2(4, 3) * 180 / Math.PI);
                Assert.Equal(expected, drawing.Find<TextBlock>("toolMeasureResult").Text);
                IDrawObject firstPreview = Assert.Single(command.Preview);
                Assert.False(firstPreview.IsSelected);
                command.Execute(new UnitPoint(3, 4), CommandEnums.CommandSenderType.MouseDown);
                command.Execute(new UnitPoint(50, 70), CommandEnums.CommandSenderType.MouseMove);
                Assert.Equal(expected, drawing.Find<TextBlock>("toolMeasureResult").Text);
                command.Execute(new UnitPoint(10, 10), CommandEnums.CommandSenderType.MouseDown);
                command.Execute(new UnitPoint(10, 0), CommandEnums.CommandSenderType.MouseMove);
                Assert.Contains("270", drawing.Find<TextBlock>("toolMeasureResult").Text, StringComparison.Ordinal);
                Assert.Same(existing, Assert.Single(drawing.Canvas.DataModel.ActiveDrawingObjects));
                Assert.Equal(1, drawing.Canvas.DataModel.SelectedCount);
                Assert.False(drawing.Canvas.DataModel.UndoRedoBuffer.CanUndo);
                drawing.Escape();
                Assert.Empty(command.Preview);
                _ = Assert.IsType<NoneCommand>(drawing.Canvas.CurrentCommand);
                Assert.False(drawing.Canvas.DataModel.UndoRedoBuffer.CanUndo);
            });
        }

        [Fact]
        public Task MeasureAcceptsCoincidentPointsAndIgnoresNonFinitePoints()
        {
            return OnDrawing(drawing =>
            {
                MeasureCadCommand command = drawing.Start<MeasureCadCommand>();
                command.Execute(new UnitPoint(double.NaN, 0), CommandEnums.CommandSenderType.MouseDown);
                Assert.Empty(command.Preview);
                command.Execute(new UnitPoint(-5, -5), CommandEnums.CommandSenderType.MouseDown);
                command.Execute(new UnitPoint(double.MaxValue, double.MaxValue), CommandEnums.CommandSenderType.MouseMove);
                Assert.DoesNotContain("Infinity", drawing.Find<TextBlock>("toolMeasureResult").Text, StringComparison.Ordinal);
                command.Execute(new UnitPoint(-5, -5), CommandEnums.CommandSenderType.MouseDown);
                string expected = string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("CadMeasure.Result"), 0, 0, 0, 0);
                Assert.Equal(expected, drawing.Find<TextBlock>("toolMeasureResult").Text);
                drawing.Escape();
                Assert.Empty(command.Preview);
                Assert.Empty(drawing.Canvas.DataModel.ActiveDrawingObjects);
            });
        }

        [Fact]
        public Task BoltCircleHasLivePreviewClickedCenterAndOneUndoStep()
        {
            return OnDrawing(drawing =>
            {
                CircleTool existing = CircleTool.GetCircle(new CircleParameter(new UnitPoint(400, 400), 20));
                drawing.Canvas.DataModel.ActiveLayer.AddObject(existing);
                drawing.Canvas.DataModel.AddObjectToSelectedList(existing);
                BoltCircleCadCommand command = drawing.Start<BoltCircleCadCommand>();
                Assert.True(command.CaptureSnapPoint);
                Assert.Equal(8, command.Preview.Count);
                drawing.Set("toolBoltCount", "4");
                drawing.Set("toolBoltAngle", "90");
                command.Execute(new UnitPoint(10, -20), CommandEnums.CommandSenderType.MouseDown);
                Dispatcher.UIThread.RunJobs();
                Assert.Equal("10", drawing.Find<TextBox>("toolBoltX").Text);
                Assert.Equal("-20", drawing.Find<TextBox>("toolBoltY").Text);
                Assert.Equal(4, command.Preview.Count);
                CircleParameter first = Assert.IsType<CircleParameter>(command.Preview[0].ShapeParam);
                Assert.Equal(10, first.CenterPoint.X, 6);
                Assert.Equal(30, first.CenterPoint.Y, 6);
                Assert.Equal(5, first.Radius);
                Assert.All(command.Preview, circle => Assert.False(circle.IsSelected));
                Assert.All(command.Preview, shape =>
                {
                    CircleParameter hole = Assert.IsType<CircleParameter>(shape.ShapeParam);
                    Assert.Equal(50, double.Hypot(hole.CenterPoint.X - 10, hole.CenterPoint.Y + 20), 6);
                });
                Assert.Empty(drawing.Canvas.DataModel.TemporaryLayer.Objects);
                Assert.Empty(drawing.Canvas.DataModel.BackgroundLayer.Objects);
                Assert.Same(existing, Assert.Single(drawing.Canvas.DataModel.ActiveDrawingObjects));
                Assert.False(drawing.Canvas.DataModel.UndoRedoBuffer.CanUndo);
                drawing.Apply();
                Assert.Empty(command.Preview);
                Assert.Equal(5, drawing.Canvas.DataModel.ActiveDrawingObjects.Count);
                _ = Assert.IsType<NoneCommand>(drawing.Canvas.CurrentCommand);
                _ = drawing.Canvas.DataModel.DoUndo(drawing.Canvas);
                Assert.Same(existing, Assert.Single(drawing.Canvas.DataModel.ActiveDrawingObjects));
                Assert.False(drawing.Canvas.DataModel.UndoRedoBuffer.CanUndo);
                _ = drawing.Canvas.DataModel.DoRedo(drawing.Canvas);
                Assert.Equal(5, drawing.Canvas.DataModel.ActiveDrawingObjects.Count);
            });
        }

        [Theory]
        [InlineData("toolBoltPitch", "0")]
        [InlineData("toolBoltHole", "-1")]
        [InlineData("toolBoltHole", "50")]
        [InlineData("toolBoltCount", "0")]
        [InlineData("toolBoltCount", "3.5")]
        [InlineData("toolBoltCount", "1001")]
        [InlineData("toolBoltX", "")]
        [InlineData("toolBoltY", "NaN")]
        [InlineData("toolBoltAngle", "Infinity")]
        public Task InvalidBoltValuesClearPreviewAndCannotMutateDrawing(string field, string text)
        {
            return OnDrawing(drawing =>
            {
                BoltCircleCadCommand command = drawing.Start<BoltCircleCadCommand>();
                drawing.Set(field, text);
                Assert.Empty(command.Preview);
                Assert.True(drawing.Find<TextBlock>("toolError").IsVisible);
                drawing.Apply();
                Assert.Same(command, drawing.Canvas.CurrentCommand);
                Assert.Empty(drawing.Canvas.DataModel.ActiveDrawingObjects);
                Assert.False(drawing.Canvas.DataModel.UndoRedoBuffer.CanUndo);
                drawing.Escape();
                Assert.Empty(command.Preview);
            });
        }

        [Fact]
        public Task BoltEditsRecoverAfterInvalidInputAndEscapeLeavesNoPreviewOrUndo()
        {
            return OnDrawing(drawing =>
            {
                BoltCircleCadCommand command = drawing.Start<BoltCircleCadCommand>();
                drawing.Set("toolBoltHole", "");
                Assert.Empty(command.Preview);
                drawing.Set("toolBoltHole", "5");
                drawing.Set("toolBoltCount", "1");
                drawing.Set("toolBoltAngle", "-90");
                IDrawObject preview = Assert.Single(command.Preview);
                CircleParameter circle = Assert.IsType<CircleParameter>(preview.ShapeParam);
                Assert.Equal(-50, circle.CenterPoint.Y, 6);
                drawing.Escape();
                Assert.Empty(command.Preview);
                Assert.Empty(drawing.Canvas.DataModel.ActiveDrawingObjects);
                Assert.False(drawing.Canvas.DataModel.UndoRedoBuffer.CanUndo);
            });
        }

        [Fact]
        public Task BoltAllowsTheMaximumCountWhenHolesDoNotOverlap()
        {
            return OnDrawing(drawing =>
            {
                BoltCircleCadCommand command = drawing.Start<BoltCircleCadCommand>();
                drawing.Set("toolBoltHole", "0.1");
                drawing.Set("toolBoltCount", "1000");
                Assert.Equal(1000, command.Preview.Count);
                drawing.Escape();
                Assert.Empty(command.Preview);
            });
        }

        [Fact]
        public void EverySupportedCultureHasAllNewKeysAndMatchingPlaceholders()
        {
            string[] cultures = ["", "ar-AE", "de-DE", "es-ES", "hu-HU", "pl-PL", "pt-PT", "ru-RU", "tr-TR"];
            (string Section, int Count)[] sections = [("CadMeasure", 5), ("CadBolt", 9), ("CadRelation", 9)];
            foreach (string culture in cultures)
            {
                foreach ((string section, int count) in sections)
                {
                    IReadOnlyDictionary<string, string> neutral = LocalizedText.GetSection(section, CultureInfo.InvariantCulture);
                    IReadOnlyDictionary<string, string> translated = LocalizedText.GetSection(section, CultureInfo.GetCultureInfo(culture));
                    Assert.Equal(count, neutral.Count);
                    Assert.Equal(neutral.Keys.Order(), translated.Keys.Order());
                    Assert.All(translated.Values, value => Assert.False(string.IsNullOrWhiteSpace(value)));
                }
                string result = LocalizedText.GetRequired("CadMeasure.Result", CultureInfo.GetCultureInfo(culture));
                for (int index = 0; index < 4; index++)
                {
                    Assert.Contains("{" + index + ":0.###}", result, StringComparison.Ordinal);
                }
            }
        }

        [Fact]
        public Task MeasureReadoutFollowsTheInterfaceWritingDirection()
        {
            return OnDrawing(drawing =>
            {
                CultureInfo before = CultureInfo.CurrentUICulture;
                try
                {
                    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ar-AE");
                    _ = drawing.Start<MeasureCadCommand>();
                    Assert.Equal(FlowDirection.RightToLeft, drawing.Find<TextBlock>("toolMeasureResult").FlowDirection);
                }
                finally
                {
                    CultureInfo.CurrentUICulture = before;
                }
            });
        }

        [Fact]
        public Task NewToolLabelsRefreshWhenTheInterfaceLanguageChanges()
        {
            return OnDrawing(_ =>
            {
                CultureInfo before = CultureInfo.CurrentUICulture;
                try
                {
                    MainWindowTopTools tools = new();
                    string[] languages = ["tr-TR", "ar-AE", "en-US"];
                    foreach (string language in languages)
                    {
                        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
                        tools.RefreshTouchLabels();
                        Assert.Equal(LocalizedText.GetRequired("CadMeasure.Title"), tools.TopFullTools.Resources["CadMeasure.Title"]);
                        Assert.Equal(LocalizedText.GetRequired("CadBolt.Title"), tools.TopFullTools.Resources["CadBolt.Title"]);
                    }
                }
                finally
                {
                    CultureInfo.CurrentUICulture = before;
                }
            });
        }

        private static async Task OnDrawing(Action<Drawing> test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                Window window = new() { Width = 360, Height = 700 };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                test(new Drawing(canvas, window));
                window.Close();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
