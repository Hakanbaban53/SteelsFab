using System;
using System.Numerics;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Av = Avalonia;
using Point = System.Windows.Point;

namespace SteelsCAM.CadCam.Scene3D;

[ContentProperty(nameof(Scene))]
public sealed class SceneViewport : Grid
{
	public static readonly DependencyProperty CoordinateSystemLabelForegroundProperty = DependencyProperty.Register(
		nameof(CoordinateSystemLabelForeground), typeof(Brush), typeof(SceneViewport), new PropertyMetadata(Brushes.Black));

	private readonly Viewport3D scene = new() { Opacity = 0, IsHitTestVisible = false };
	private readonly ScenePresenter presenter = new();
	private double perspectiveFieldOfView = 45;
	private bool applyingCamera;
	private readonly ViewportInteraction interaction;

	public SceneViewport()
	{
		interaction = new ViewportInteraction(() => Pose, ApplyPose, () => ViewSize,
			() => presenter.VisibleMeshes, ZoomExtents, rectangle =>
				presenter.SetSelection(rectangle is { } bounds ? new Rect(bounds.X, bounds.Y, bounds.Width, bounds.Height) : Rect.Empty));
		Background = Brushes.Transparent;
		Focusable = true;
		ClipToBounds = true;
		Children.Add(scene);
		Children.Add(presenter);
		Camera = new PerspectiveCamera(new Point3D(0, 0, 10), new Vector3D(0, 0, -10), new Vector3D(0, 1, 0), 45);
		Loaded += (_, _) =>
		{
			if (!AutoUpdate)
				return;
			RememberInitialPose();
			ZoomExtents();
			CompositionTarget.Rendering += RenderScene;
		};
		Unloaded += (_, _) =>
		{
			CompositionTarget.Rendering -= RenderScene;
			presenter.Dispose();
		};
	}

	public Visual3DCollection Scene => scene.Children;

	public ProjectionCamera Camera
	{
		get => (ProjectionCamera)scene.Camera;
		set
		{
			if (scene.Camera == value)
				return;
			if (scene.Camera is { IsFrozen: false } previous)
				previous.Changed -= CameraPropertyChanged;
			scene.Camera = value.IsFrozen ? value.Clone() : value;
			Camera.Changed += CameraPropertyChanged;
			NotifyCameraChanged();
		}
	}

	public Brush CoordinateSystemLabelForeground
	{
		get => (Brush)GetValue(CoordinateSystemLabelForegroundProperty);
		set => SetValue(CoordinateSystemLabelForegroundProperty, value);
	}

	public bool ShowViewCube
	{
		get => interaction.ShowViewCube;
		set => interaction.ShowViewCube = value;
	}
	public bool ShowCoordinateSystem { get; set; } = true;
	public bool ShowCameraTarget { get; set; }
	public bool AutoUpdate { get; set; }
	internal (string Text, Point3D Position)[] SceneLabels { get; set; } = [];
	public bool IsRotationEnabled
	{
		get => interaction.IsRotationEnabled;
		set => interaction.IsRotationEnabled = value;
	}

	public bool Orthographic
	{
		get => Camera is OrthographicCamera;
		set
		{
			if (Orthographic == value)
				return;

			var old = Camera;
			if (old is PerspectiveCamera perspective)
				perspectiveFieldOfView = perspective.FieldOfView;

			if (value)
			{
				double width = Math.Max(1e-6, 2 * old.LookDirection.Length * Math.Tan(perspectiveFieldOfView * Math.PI / 360));
				Camera = new OrthographicCamera(old.Position, old.LookDirection, old.UpDirection, width)
				{
					NearPlaneDistance = old.NearPlaneDistance, FarPlaneDistance = old.FarPlaneDistance
				};
			}
			else
			{
				Camera = new PerspectiveCamera(old.Position, old.LookDirection, old.UpDirection, perspectiveFieldOfView)
				{
					NearPlaneDistance = old.NearPlaneDistance, FarPlaneDistance = old.FarPlaneDistance
				};
			}
		}
	}

	public event RoutedEventHandler CameraChanged;

	internal ViewportCamera Pose => new(ToVector(Camera.Position), ToVector(Camera.LookDirection), ToVector(Camera.UpDirection),
		(Camera as PerspectiveCamera)?.FieldOfView ?? perspectiveFieldOfView, (Camera as OrthographicCamera)?.Width ?? 0,
		Camera.NearPlaneDistance, Camera.FarPlaneDistance);

	private Av.Size ViewSize => new(ActualWidth, ActualHeight);

	private void RenderScene(object sender, EventArgs e)
	{
		if (IsVisible)
			UpdateFrame();
	}

	internal void UpdateFrame()
	{
		var viewportSize = ViewSize;
		var dpi = VisualTreeHelper.GetDpi(this);
		var size = new Av.PixelSize((int)Math.Ceiling(viewportSize.Width * dpi.DpiScaleX),
			(int)Math.Ceiling(viewportSize.Height * dpi.DpiScaleY));
		if (size.Width <= 0 || size.Height <= 0)
			return;

		var pose = Pose;
		presenter.Update(scene, pose.Projection(new Av.Size(size.Width, size.Height)), size);
		var label = (CoordinateSystemLabelForeground as SolidColorBrush)?.Color ?? Colors.Black;
		var labelColor = new Av.Media.Color(label.A, label.R, label.G, label.B);
		presenter.UpdateTarget(ShowCameraTarget);
		presenter.UpdateLabels(pose.Projection(ViewSize), SceneLabels, CoordinateSystemLabelForeground);
		presenter.UpdateGizmos(pose, ShowViewCube, ShowCoordinateSystem, labelColor);
	}

	internal void AddDefaultLights()
	{
		Scene.Add(new ModelVisual3D
		{
			Content = new Model3DGroup
			{
				Children =
				{
					new DirectionalLight(Color.FromRgb(180, 180, 180), new Vector3D(-1, -1, -1)),
					new DirectionalLight(Color.FromRgb(120, 120, 120), new Vector3D(1, -1, -0.1)),
					new DirectionalLight(Color.FromRgb(60, 60, 60), new Vector3D(0.1, 1, -1)),
					new DirectionalLight(Color.FromRgb(50, 50, 50), new Vector3D(0.1, 0.1, 1)),
					new AmbientLight(Color.FromRgb(30, 30, 30))
				}
			}
		});
	}

	internal void ZoomExtents()
	{
		Rect3D bounds = Rect3D.Empty;
		foreach (var visual in Scene)
			IncludeBounds(visual, Matrix3D.Identity, ref bounds);
		if (bounds.IsEmpty)
			return;

		var diagonal = new Vector3((float)bounds.SizeX, (float)bounds.SizeY, (float)bounds.SizeZ);
		var center = ToVector(bounds.Location) + diagonal / 2;
		ApplyPose(Pose.Fit(center, diagonal.Length() / 2, ViewSize));
	}

	private void RememberInitialPose() => interaction.RememberInitialPose();

	private void IncludeBounds(Visual3D visual, Matrix3D parent, ref Rect3D bounds)
	{
		if (visual is not ModelVisual3D model)
			return;
		var transform = model.Transform.Value * parent;
		if (model.Content?.Bounds is Rect3D { IsEmpty: false } box)
		{
			for (int corner = 0; corner < 8; corner++)
			{
				var point = new Point3D(box.X + ((corner & 1) == 0 ? 0 : box.SizeX),
					box.Y + ((corner & 2) == 0 ? 0 : box.SizeY), box.Z + ((corner & 4) == 0 ? 0 : box.SizeZ));
				bounds.Union(transform.Transform(point));
			}
		}
		foreach (var child in model.Children)
			IncludeBounds(child, transform, ref bounds);
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		base.OnMouseWheel(e);
		interaction.ZoomAt(ToPoint(e.GetPosition(this)), -e.Delta * .001);
		e.Handled = true;
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		base.OnMouseDown(e);
		Focus();
		var button = e.ChangedButton switch
		{
			MouseButton.Left => Av.Input.MouseButton.Left,
			MouseButton.Middle => Av.Input.MouseButton.Middle,
			MouseButton.Right => Av.Input.MouseButton.Right,
			_ => (Av.Input.MouseButton?)null
		};
		if (button == null || !interaction.Press(ToPoint(e.GetPosition(this)), button.Value, ToModifiers(Keyboard.Modifiers), e.ClickCount))
			return;
		if (interaction.IsDragging)
			CaptureMouse();
		e.Handled = true;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (interaction.Move(ToPoint(e.GetPosition(this))))
			e.Handled = true;
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		base.OnMouseUp(e);
		if (e.ChangedButton == MouseButton.Left || !interaction.Release(ToPoint(e.GetPosition(this))))
			return;
		ReleaseMouseCapture();
		e.Handled = true;
	}

	protected override void OnLostMouseCapture(MouseEventArgs e)
	{
		interaction.CancelDrag();
		base.OnLostMouseCapture(e);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);
		if (Enum.TryParse<Av.Input.Key>(e.Key.ToString(), out var key) && interaction.HandleKey(key, ToModifiers(Keyboard.Modifiers)))
			e.Handled = true;
	}

	private static Av.Input.KeyModifiers ToModifiers(ModifierKeys keys)
	{
		var result = Av.Input.KeyModifiers.None;
		if ((keys & ModifierKeys.Control) != 0) result |= Av.Input.KeyModifiers.Control;
		if ((keys & ModifierKeys.Shift) != 0) result |= Av.Input.KeyModifiers.Shift;
		if ((keys & ModifierKeys.Alt) != 0) result |= Av.Input.KeyModifiers.Alt;
		if ((keys & ModifierKeys.Windows) != 0) result |= Av.Input.KeyModifiers.Meta;
		return result;
	}

	private static Av.Point ToPoint(Point point) => new(point.X, point.Y);

	private void ApplyPose(ViewportCamera pose)
	{
		applyingCamera = true;
		try
		{
			if (Camera is PerspectiveCamera perspective)
				perspective.FieldOfView = pose.FieldOfView;
			Camera.Position = new Point3D(pose.Position.X, pose.Position.Y, pose.Position.Z);
			Camera.LookDirection = new Vector3D(pose.Look.X, pose.Look.Y, pose.Look.Z);
			Camera.UpDirection = new Vector3D(pose.Up.X, pose.Up.Y, pose.Up.Z);
			if (Camera is OrthographicCamera orthographic)
				orthographic.Width = pose.OrthographicWidth;
		}
		finally
		{
			applyingCamera = false;
		}
		NotifyCameraChanged();
	}

	private void CameraPropertyChanged(object sender, EventArgs e) => NotifyCameraChanged();

	private void NotifyCameraChanged()
	{
		if (!applyingCamera)
			CameraChanged?.Invoke(this, new RoutedEventArgs());
	}

	private static Vector3 ToVector(Point3D point) => new((float)point.X, (float)point.Y, (float)point.Z);
	private static Vector3 ToVector(Vector3D vector) => new((float)vector.X, (float)vector.Y, (float)vector.Z);

	protected override AutomationPeer OnCreateAutomationPeer() => new ViewportAutomationPeer(this);

	private sealed class ViewportAutomationPeer(SceneViewport owner) : FrameworkElementAutomationPeer(owner)
	{
		protected override string GetClassNameCore() => nameof(SceneViewport);
		protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Pane;
	}
}
