using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using SteelsCAM.Data.Storage;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.Scene3D;

public abstract class SceneView : Control
{
	private readonly Overlay overlay;
	private GlSceneControl gpu;
	private TopLevel topLevel;
	private SceneRenderingMode mode;
	private string fallbackReason;
	private bool viewportVisible;

	protected SceneView()
	{
		overlay = new Overlay(this) { IsHitTestVisible = false };
		VisualChildren.Add(overlay);
		EffectiveViewportChanged += (_, e) =>
		{
			bool visible = IsEffectivelyVisible && e.EffectiveViewport is { Width: > 0, Height: > 0 };
			if (visible && !viewportVisible)
				Dispatcher.UIThread.Post(RefreshAfterVisibilityChange, DispatcherPriority.Loaded);
			viewportVisible = visible;
		};
	}

	internal bool CanSubmitGpuFrame => gpu != null;
	internal bool IsGpuActive { get; private set; }

	internal void SubmitGpuFrame(SceneFrame frame) => gpu?.Submit(frame);

	protected void InvalidateSceneOverlay() => overlay.InvalidateVisual();

	protected abstract void RenderSceneOverlay(DrawingContext context);

	protected abstract void OnRenderingChanged();

	protected override Size MeasureOverride(Size availableSize)
	{
		gpu?.Measure(availableSize);
		overlay.Measure(availableSize);
		return base.MeasureOverride(availableSize);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		var bounds = new Rect(finalSize);
		gpu?.Arrange(bounds);
		overlay.Arrange(bounds);
		return finalSize;
	}

	protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
	{
		base.OnAttachedToVisualTree(e);
		topLevel = TopLevel.GetTopLevel(this);
		if (topLevel != null)
			topLevel.ScalingChanged += OnScalingChanged;
		if (topLevel is Window window)
			window.PropertyChanged += OnWindowStateChanged;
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

	protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
	{
		if (topLevel != null)
			topLevel.ScalingChanged -= OnScalingChanged;
		if (topLevel is Window window)
			window.PropertyChanged -= OnWindowStateChanged;
		topLevel = null;
		viewportVisible = false;
		ReleaseGpu();
		base.OnDetachedFromVisualTree(e);
	}

	protected void ReleaseGpu()
	{
		if (gpu == null)
			return;
		gpu.RenderingChanged -= RenderingChanged;
		VisualChildren.Remove(gpu);
		gpu = null;
		IsGpuActive = false;
	}

	private void OnScalingChanged(object sender, System.EventArgs e) => OnRenderingChanged();

	private void OnWindowStateChanged(object sender, AvaloniaPropertyChangedEventArgs e)
	{
		if (e.Property == Window.WindowStateProperty && sender is Window { WindowState: not WindowState.Minimized })
			RefreshAfterVisibilityChange();
	}

	private void RefreshAfterVisibilityChange()
	{
		if (topLevel == null || !IsEffectivelyVisible)
			return;
		OnRenderingChanged();
		gpu?.Refresh();
	}

	private void RenderingChanged(bool active, string reason)
	{
		IsGpuActive = active;
		gpu.Opacity = active ? 1 : 0;
		if (reason != null)
		{
			ReleaseGpu();
			if (mode == SceneRenderingMode.Gpu)
				fallbackReason = reason;
		}
		OnRenderingChanged();
		overlay.InvalidateVisual();
	}

	private sealed class Overlay(SceneView owner) : Control
	{
		public override void Render(DrawingContext context)
		{
			owner.RenderSceneOverlay(context);
			if (owner.fallbackReason is not { } reason)
				return;

			string message = LocalizedText.Get("Rendering3D.Fallback") + " " + LocalizedText.Get("Rendering3D." + reason);
			owner.TryFindResource("ThemeText", out var foreground);
			owner.TryFindResource("ThemeSurface", out var background);
			var text = new FormattedText(message, System.Globalization.CultureInfo.CurrentUICulture,
				FlowDirection.LeftToRight, Typeface.Default, 12, foreground as IBrush ?? Brushes.Black)
			{
				MaxTextWidth = System.Math.Max(1, Bounds.Width - 16)
			};
			context.FillRectangle(background as IBrush ?? Brushes.White, new Rect(4, 4, text.Width + 8, text.Height + 8));
			context.DrawText(text, new Point(8, 8));
		}
	}
}
