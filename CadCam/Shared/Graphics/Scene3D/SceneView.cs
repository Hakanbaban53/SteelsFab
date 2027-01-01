using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using SteelsFab.Data.Storage;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.Graphics.Scene3D
{
    /// <summary>Hosts a 3D view with a hardware renderer and a CPU fallback.</summary>
    internal abstract class SceneView : Control, IDisposable
    {
        private readonly Overlay overlay;
        private GlSceneControl? gpu;
        private TopLevel? topLevel;
        private SceneRenderingMode mode;
        private string? fallbackReason;
        private bool viewportVisible;
        private bool showDrawCounter;
        private DispatcherTimer? drawCounterTimer;
        private long drawSampleStart;
        private int gpuDraws;
        private int cpuDraws;
        private string? drawCounterText;

        /// <summary>Initializes the scene overlay and listens for changes to the visible viewport.</summary>
        protected SceneView()
        {
            overlay = new Overlay(this) { IsHitTestVisible = false };
            VisualChildren.Add(overlay);
            EffectiveViewportChanged += (_, e) =>
            {
                bool visible = IsEffectivelyVisible && e.EffectiveViewport is { Width: > 0, Height: > 0 };
                if (visible && !viewportVisible)
                {
                    Dispatcher.UIThread.Post(RefreshAfterVisibilityChange, DispatcherPriority.Loaded);
                }

                viewportVisible = visible;
                UpdateDrawCounterTimer();
            };
        }

        /// <summary>Gets or sets the tools lying over the top of the view. The draw counter and the fallback message start below them.</summary>
        internal Control? TopTools { get; set; }

        internal double LabelTop => TopTools is { IsVisible: true } tools && tools.TranslatePoint(new Point(0, tools.Bounds.Height), this) is { } bottom
            ? Math.Max(0, bottom.Y) + 4
            : 4;

        internal bool CanSubmitGpuFrame => gpu != null;
        internal bool IsGpuActive { get; private set; }
        protected bool IsSceneDisposed { get; private set; }

        internal void SubmitGpuFrame(SceneFrame frame)
        {
            gpu?.Submit(frame);
        }

        /// <summary>Schedules a redraw of the overlay.</summary>
        protected void InvalidateSceneOverlay()
        {
            overlay.InvalidateVisual();
        }

        /// <summary>Draws scene decorations over the 3D image.</summary>
        protected abstract void RenderSceneOverlay(DrawingContext context);

        /// <summary>Updates the scene after a change in rendering mode, scaling, or visibility.</summary>
        protected abstract void OnRenderingChanged();

        /// <inheritdoc/>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);
            base.OnKeyDown(e);
            if (e.Key == Key.F12 && e.KeyModifiers == KeyModifiers.None)
            {
                e.Handled = true;
            }
        }

        /// <inheritdoc/>
        protected override void OnKeyUp(KeyEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);
            base.OnKeyUp(e);
            if (e.Handled || e.Key != Key.F12 || e.KeyModifiers != KeyModifiers.None)
            {
                return;
            }

            showDrawCounter = !showDrawCounter;
            UpdateDrawCounterTimer();
            e.Handled = true;
        }

        /// <summary>Records a completed CPU draw while the draw counter is enabled.</summary>
        protected void RecordCpuDraw()
        {
            if (drawCounterTimer?.IsEnabled == true)
            {
                cpuDraws++;
            }
        }

        private void RecordGpuDraw()
        {
            _ = Interlocked.Increment(ref gpuDraws);
        }

        private void UpdateDrawCounterTimer()
        {
            bool run = !IsSceneDisposed && showDrawCounter && viewportVisible && topLevel != null &&
                topLevel is not Window { WindowState: WindowState.Minimized };
            if (run == (drawCounterTimer?.IsEnabled == true))
            {
                return;
            }

            if (run)
            {
                drawCounterTimer ??= new DispatcherTimer(TimeSpan.FromSeconds(1), DispatcherPriority.Background, SampleDrawCounter);
                _ = Interlocked.Exchange(ref gpuDraws, 0);
                cpuDraws = 0;
                drawSampleStart = Stopwatch.GetTimestamp();
                if (gpu != null)
                {
                    gpu.FrameDrawn += RecordGpuDraw;
                }

                drawCounterTimer.Start();
                SetDrawCounterText(0);
            }
            else
            {
                drawCounterTimer?.Stop();
                if (gpu != null)
                {
                    gpu.FrameDrawn -= RecordGpuDraw;
                }

                drawCounterText = null;
                overlay.InvalidateVisual();
            }
        }

        private void SampleDrawCounter(object? sender, EventArgs e)
        {
            long now = Stopwatch.GetTimestamp();
            double seconds = Stopwatch.GetElapsedTime(drawSampleStart, now).TotalSeconds;
            int hardwareDraws = Interlocked.Exchange(ref gpuDraws, 0);
            int draws = IsGpuActive ? hardwareDraws : cpuDraws;
            cpuDraws = 0;
            drawSampleStart = now;
            SetDrawCounterText(draws / seconds);
        }

        private void SetDrawCounterText(double rate)
        {
            if (topLevel is not { } owner)
            {
                return;
            }

            CultureInfo culture = CultureInfo.CurrentUICulture;
            PixelSize size = GlSceneControl.FramebufferSize(Bounds.Size, owner.RenderScaling);
            string backend = LocalizedText.GetRequired(IsGpuActive ? "Rendering3D.Gpu" : "Rendering3D.Cpu", culture);
            string text = $"{backend} · {size.Width} × {size.Height}";
            if (IsGpuActive && gpu != null)
            {
                if (gpu.SampleCount > 0)
                {
                    text += $" · {gpu.SampleCount}× MSAA";
                }

                if (!string.IsNullOrWhiteSpace(gpu.RendererName))
                {
                    text += $"\n{gpu.RendererName}";
                }
            }
            text += "\n" + string.Format(culture, LocalizedText.GetRequired("Rendering3D.DrawRate", culture), rate);
            if (drawCounterText == text)
            {
                return;
            }

            drawCounterText = text;
            overlay.InvalidateVisual();
        }

        /// <inheritdoc/>
        protected override Size MeasureOverride(Size availableSize)
        {
            gpu?.Measure(availableSize);
            overlay.Measure(availableSize);
            return base.MeasureOverride(availableSize);
        }

        /// <inheritdoc/>
        protected override Size ArrangeOverride(Size finalSize)
        {
            Rect bounds = new(finalSize);
            gpu?.Arrange(bounds);
            overlay.Arrange(bounds);
            return finalSize;
        }

        /// <inheritdoc/>
        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            if (IsSceneDisposed)
            {
                return;
            }

            string shortcut = LocalizedText.GetRequired("Rendering3D.DrawCounterShortcut");
            ToolTip.SetTip(this, shortcut);
            AutomationProperties.SetHelpText(this, shortcut);
            topLevel = TopLevel.GetTopLevel(this);
            if (topLevel != null)
            {
                topLevel.ScalingChanged += OnScalingChanged;
            }

            if (topLevel is Window window)
            {
                window.PropertyChanged += OnWindowStateChanged;
            }

            mode = SceneRenderingPreference.Read();
            fallbackReason = null;
            if (mode == SceneRenderingMode.Cpu)
            {
                GlSceneControl.Log(mode, GetType().Name, "CPU", "CPU selected in the profile.");
                return;
            }

            gpu = new GlSceneControl(mode, $"{GetType().Name}/{Name ?? AutomationProperties.GetAutomationId(this)}")
            {
                IsHitTestVisible = false,
                Opacity = 0
            };
            gpu.RenderingChanged += RenderingChanged;
            VisualChildren.Insert(0, gpu);
            InvalidateMeasure();
        }

        /// <inheritdoc/>
        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            if (topLevel != null)
            {
                topLevel.ScalingChanged -= OnScalingChanged;
            }

            if (topLevel is Window window)
            {
                window.PropertyChanged -= OnWindowStateChanged;
            }

            topLevel = null;
            viewportVisible = false;
            UpdateDrawCounterTimer();
            ReleaseGpu();
            base.OnDetachedFromVisualTree(e);
        }

        /// <summary>Detaches the hardware surface so Avalonia can release its context.</summary>
        protected void ReleaseGpu()
        {
            if (gpu is null)
            {
                return;
            }

            IsGpuActive = false;
            gpu.FrameDrawn -= RecordGpuDraw;
            gpu.RenderingChanged -= RenderingChanged;
            _ = VisualChildren.Remove(gpu);
            gpu.Dispose();
            gpu = null;
        }

        private void OnScalingChanged(object? sender, EventArgs e)
        {
            OnRenderingChanged();
        }

        private void OnWindowStateChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property != Window.WindowStateProperty)
            {
                return;
            }

            UpdateDrawCounterTimer();
            if (sender is Window { WindowState: not WindowState.Minimized })
            {
                RefreshAfterVisibilityChange();
            }
        }

        private void RefreshAfterVisibilityChange()
        {
            if (IsSceneDisposed || topLevel == null || !IsEffectivelyVisible)
            {
                return;
            }

            OnRenderingChanged();
            gpu?.Refresh();
        }

        private void RenderingChanged(bool active, string? reason)
        {
            if (gpu is not { } surface)
            {
                return;
            }

            IsGpuActive = active;
            surface.Opacity = active ? 1 : 0;
            if (reason != null)
            {
                ReleaseGpu();
                if (mode == SceneRenderingMode.Gpu)
                {
                    fallbackReason = reason;
                }
            }
            OnRenderingChanged();
            overlay.InvalidateVisual();
        }

        private sealed class Overlay(SceneView owner) : Control
        {
            public override void Render(DrawingContext context)
            {
                owner.RenderSceneOverlay(context);
                if (owner.drawCounterText is { } counter)
                {
                    DrawLabel(context, counter, right: true);
                }

                if (owner.fallbackReason is not { } reason)
                {
                    return;
                }

                string message = LocalizedText.Get("Rendering3D.Fallback") + " " + LocalizedText.Get("Rendering3D." + reason);
                DrawLabel(context, message, right: false);
            }

            private void DrawLabel(DrawingContext context, string label, bool right)
            {
                _ = owner.TryFindResource("ThemeText", out object? foreground);
                _ = owner.TryFindResource("ThemeSurface", out object? background);
                CultureInfo culture = CultureInfo.CurrentUICulture;
                FormattedText text = new(label, culture,
                    culture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight,
                    Typeface.Default, 12, foreground as IBrush ?? Brushes.Black)
                {
                    MaxTextWidth = Math.Max(1, Bounds.Width - 16)
                };
                double x = right ? Bounds.Width - text.Width - 12 : 4;
                double y = owner.LabelTop;
                context.FillRectangle(background as IBrush ?? Brushes.White, new Rect(x, y, text.Width + 8, text.Height + 8));
                context.DrawText(text, new Point(x + 4, y + 4));
            }
        }

        /// <summary>Releases the scene’s owned rendering resources.</summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>Releases managed resources after rendering has stopped.</summary>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing && !IsSceneDisposed)
            {
                IsSceneDisposed = true;
                drawCounterTimer?.Stop();
                ReleaseGpu();
            }
        }
    }
}
