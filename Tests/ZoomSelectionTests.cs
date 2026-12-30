using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.Storage;
using SteelsFab.Pipe.Editors;
using SteelsFab.Pipe.Geometry;
using Xunit;
using Pointer = Avalonia.Input.Pointer;
using Vector2 = System.Numerics.Vector2;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class ZoomSelectionTests
    {
        [Theory]
        [InlineData(false, 1)]
        [InlineData(false, -1)]
        [InlineData(true, 1)]
        [InlineData(true, -1)]
        public async Task DrawingWheelHonorsSavedPreferenceAndKeepsPointerAnchor(bool reverse, double delta)
        {
            DirectoryInfo directory = Directory.CreateTempSubdirectory("steelsfab-wheel-");
            try
            {
                string path = Path.Combine(directory.FullName, "settings.xml");
                Configuration saved = Configuration.CreateApplicationDefaults();
                Assert.False(saved.IsReverseZoom);
                saved.IsReverseZoom = reverse;
                ConfigurationOverrides.Save(path, saved, Configuration.CreateApplicationDefaults());
                Configuration loaded = ConfigurationOverrides.Load(path, Configuration.CreateApplicationDefaults);
                Assert.Equal(reverse, loaded.IsReverseZoom);

                await OnUi(() =>
                {
                    DrawingCanvasSurface surface = new() { IsReadyForRendering = true, IsReverseZoom = loaded.IsReverseZoom };
                    Window window = new() { Content = surface, Width = 400, Height = 300 };
                    window.Show();
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        _ = window.CaptureRenderedFrame();
                        Vector2 pointer = new(120, 100);
                        Vector2 anchor = surface.GetCanvasPointFromScreenPoint(pointer);
                        float before = surface.ViewScale;
                        Assert.True(surface.ScrollPointer(pointer, delta));
                        Assert.Equal((delta > 0) != reverse, surface.ViewScale > before);
                        Vector2 after = surface.GetCanvasPointFromScreenPoint(pointer);
                        Assert.Equal(anchor.X, after.X, 3);
                        Assert.Equal(anchor.Y, after.Y, 3);
                        Assert.True(surface.ScrollPointer(pointer, -delta));
                        Assert.Equal(before, surface.ViewScale, 4);
                        Assert.Equal(reverse, loaded.IsReverseZoom);
                    }
                    finally
                    {
                        window.Close();
                    }
                }).ConfigureAwait(true);
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(true, true)]
        public async Task PipeWheelUsesTheSharedReversePreference(bool flat, bool reverse)
        {
            await OnUi(() =>
            {
                Configuration settings = Configuration.GetConfiguration();
                bool original = settings.IsReverseZoom;
                PipeDrawingResult pipe = PipeDrawing.Calculate(2, PipeDrawingDefaults.Dimensions(2), [], []);
                using PipePreviewControl model = new();
                model.SetModel(pipe.Model!);
                Control view = flat ? new PipeDevelopmentView { Drawing = pipe.Drawings![0] } : model;
                Window window = new() { Content = view, Width = 400, Height = 300 };
                window.Show();
                try
                {
                    settings.IsReverseZoom = reverse;
                    Dispatcher.UIThread.RunJobs();
                    using Pointer mouse = new(Pointer.GetNextFreeId(), PointerType.Mouse, true);
                    double before = Zoom();
                    Wheel(1);
                    Assert.Equal(!reverse, Zoom() > before);
                    Wheel(-1);
                    Assert.Equal(before, Zoom(), 5);

                    double Zoom()
                    {
                        return Convert.ToDouble(view.GetType().GetField("zoom", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(view), CultureInfo.InvariantCulture);
                    }

                    void Wheel(double delta)
                    {
                        view.RaiseEvent(new PointerWheelEventArgs(view, mouse, window, new Point(200, 150), 0,
                            new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.Other), KeyModifiers.None, new Vector(0, delta)));
                    }
                }
                finally
                {
                    settings.IsReverseZoom = original;
                    window.Close();
                }
            }).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task SceneWheelUsesTheSharedReversePreference(bool reverse)
        {
            await OnUi(() =>
            {
                Configuration settings = Configuration.GetConfiguration();
                bool original = settings.IsReverseZoom;
                using SceneSurface scene = new() { ShowViewCube = false };
                Window window = new() { Content = scene, Width = 400, Height = 300 };
                window.Show();
                try
                {
                    settings.IsReverseZoom = reverse;
                    scene.Pose = new ViewportCamera(new(0, -50, 50), new(0, 50, -50), new(0, .7f, .7f));
                    float before = scene.Pose.Look.Length();
                    using Pointer mouse = new(Pointer.GetNextFreeId(), PointerType.Mouse, true);
                    scene.RaiseEvent(new PointerWheelEventArgs(scene, mouse, window, new Point(200, 150), 0,
                        new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.Other), KeyModifiers.None, new Vector(0, 1)));
                    Assert.Equal(!reverse, scene.Pose.Look.Length() < before);
                }
                finally
                {
                    settings.IsReverseZoom = original;
                    window.Close();
                }
            }).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(-50f, 5, true)]
        [InlineData(0f, 5, true)]
        [InlineData(100f, 5, true)]
        [InlineData(100f, 7, false)]
        public async Task LineSelectionHasAScreenSpaceAperture(float zoomPercent, double distancePixels, bool expectedHit)
        {
            await OnUi(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                CadCanvasControl control = new() { CurrentCanvas = canvas };
                canvas.DirectXCanvas = control;
                Window window = new() { Content = control, Width = 800, Height = 600 };
                window.Show();
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    _ = window.CaptureRenderedFrame();
                    control.CanvasD2D.Zoom(200, 200, zoomPercent);
                    double scale = control.CanvasD2D.ViewScale;
                    LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0, 0), new UnitPoint(1000, 0)));
                    canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, line);
                    UnitPoint point = new(500, distancePixels / scale);
                    List<IDrawObject> hits = ShapeFinder.FindLayerObjectsAt(canvas, canvas.DataModel.ActiveLayer, point);
                    Assert.Equal(expectedHit, hits.Contains(line));
                    SelectCommand select = new();
                    canvas.SetCommand(select);
                    select.Execute(point, hits, CommandEnums.CommandSenderType.MouseDown);
                    select.Execute(point, hits, CommandEnums.CommandSenderType.MouseUp);
                    Assert.Equal(expectedHit ? 1 : 0, canvas.DataModel.SelectedCount);
                }
                finally
                {
                    window.Close();
                }
            }).ConfigureAwait(true);
        }

        private static async Task OnUi(Action action)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                action();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
