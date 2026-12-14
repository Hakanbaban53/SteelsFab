using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using Avalonia;
using Bitmap = Avalonia.Media.Imaging.WriteableBitmap;
using Rect = System.Windows.Rect;

namespace SteelsCAM.CadCam.Scene3D;

internal sealed class ScenePresenter : FrameworkElement, IDisposable
{
	internal SceneSurface Surface { get; } = new();
	private readonly ConditionalWeakTable<MeshGeometry3D, MeshSnapshot> cache = new();
	private List<SceneMeshInstance> meshes = [];
	private List<SceneMeshInstance> lastMeshes = [];
	private List<SceneLight> lights = [];
	private List<SceneLight> lastLights = [];
	private ViewportProjection lastProjection;
	private Vector3 lastAmbient;
	private WriteableBitmap image;
	private GizmoState lastGizmos;
	private BitmapSource axes;
	private BitmapSource cube;
	private bool showTarget;
	private (string Text, Point3D Position)[] sceneLabels = [];
	private ViewportProjection labelProjection;
	private Brush labelBrush = Brushes.Black;

	internal void UpdateLabels(ViewportProjection projection, (string Text, Point3D Position)[] labels, Brush brush)
	{
		if (sceneLabels == labels && (labels.Length == 0 || labelProjection == projection && labelBrush == brush))
			return;

		sceneLabels = labels;
		labelProjection = projection;
		labelBrush = brush ?? Brushes.Black;
		InvalidateVisual();
	}

	internal void UpdateTarget(bool visible)
	{
		if (showTarget == visible)
			return;
		showTarget = visible;
		InvalidateVisual();
	}
	private Rect selection = Rect.Empty;

	internal void SetSelection(Rect rectangle)
	{
		selection = rectangle;
		InvalidateVisual();
	}

	internal IReadOnlyList<SceneMeshInstance> VisibleMeshes => lastMeshes;

	internal ScenePresenter() => IsHitTestVisible = false;

	internal void Update(Viewport3D viewport, ViewportProjection projection, PixelSize size)
	{
		if (!projection.IsValid || size.Width <= 0 || size.Height <= 0)
			return;

		meshes.Clear();
		lights.Clear();
		var ambient = Vector3.Zero;
		foreach (Visual3D child in viewport.Children)
			CollectVisual(child, Matrix3D.Identity, ref ambient);
		if (projection == lastProjection && Surface.Frame?.PixelSize == size && ambient == lastAmbient
			&& meshes.SequenceEqual(lastMeshes) && lights.SequenceEqual(lastLights))
			return;

		Surface.UpdateFrame(size, projection, meshes, lights, ambient);
		CopyFrameToWpf(size);

		lastProjection = projection;
		lastAmbient = ambient;
		(meshes, lastMeshes) = (lastMeshes, meshes);
		(lights, lastLights) = (lastLights, lights);
	}

	private void CopyFrameToWpf(PixelSize size)
	{
		if (image == null || image.PixelWidth != size.Width || image.PixelHeight != size.Height)
		{
			image = new WriteableBitmap(size.Width, size.Height, 96, 96, PixelFormats.Pbgra32, null);
			InvalidateVisual();
		}

		using var buffer = Surface.Frame.Lock();
		image.WritePixels(new Int32Rect(0, 0, size.Width, size.Height), buffer.Address, checked(buffer.RowBytes * size.Height), buffer.RowBytes);
	}

	internal void UpdateGizmos(ViewportCamera pose, bool showCube, bool showAxes, Avalonia.Media.Color labels)
	{
		var state = new GizmoState(Vector3.Normalize(pose.Look), Vector3.Normalize(pose.Up), showCube, showAxes, labels);
		if (state == lastGizmos && (axes != null || !showAxes) && (cube != null || !showCube))
			return;

		lastGizmos = state;
		const int width = ViewportGizmos.AxesSize + ViewportGizmos.CubeSize;
		const int height = ViewportGizmos.CubeSize;
		var size = new PixelSize(width, height);
		var bitmapDpi = new Avalonia.Vector(96, 96);
		using var target = new Avalonia.Media.Imaging.RenderTargetBitmap(size, bitmapDpi);
		using (var context = target.CreateDrawingContext())
		{
			if (showAxes)
			{
				using var offset = context.PushTransform(Avalonia.Matrix.CreateTranslation(0, height - ViewportGizmos.AxesSize));
				ViewportGizmos.DrawAxes(context, pose, labels);
			}
			if (showCube)
			{
				using var offset = context.PushTransform(Avalonia.Matrix.CreateTranslation(ViewportGizmos.AxesSize, 0));
				ViewportGizmos.DrawCube(context, pose);
			}
		}

		using var pixels = new Bitmap(size, bitmapDpi, Avalonia.Platform.PixelFormat.Bgra8888, Avalonia.Platform.AlphaFormat.Premul);
		using var buffer = pixels.Lock();
		target.CopyPixels(buffer);
		var source = BitmapSource.Create(width, height, 96, 96, PixelFormats.Pbgra32, null, buffer.Address,
			checked(buffer.RowBytes * height), buffer.RowBytes);
		source.Freeze();
		axes = showAxes ? new CroppedBitmap(source, new Int32Rect(0, height - ViewportGizmos.AxesSize,
			ViewportGizmos.AxesSize, ViewportGizmos.AxesSize)) : null;
		cube = showCube ? new CroppedBitmap(source, new Int32Rect(ViewportGizmos.AxesSize, 0, height, height)) : null;
		InvalidateVisual();
	}

	private readonly record struct GizmoState(Vector3 Direction, Vector3 Up, bool ShowCube, bool ShowAxes, Avalonia.Media.Color Labels);

	protected override void OnRender(DrawingContext drawingContext)
	{
		base.OnRender(drawingContext);
		if (image != null)
			drawingContext.DrawImage(image, new Rect(RenderSize));
		if (axes != null)
			drawingContext.DrawImage(axes, new Rect(0, ActualHeight - axes.Height, axes.Width, axes.Height));
		if (cube != null)
			drawingContext.DrawImage(cube, new Rect(ActualWidth - cube.Width, ActualHeight - cube.Height, cube.Width, cube.Height));
		if (showTarget)
		{
			var center = new System.Windows.Point(ActualWidth / 2, ActualHeight / 2);
			var pen = new Pen(Brushes.Gray, 1);
			drawingContext.DrawLine(pen, center - new System.Windows.Vector(6, 0), center + new System.Windows.Vector(6, 0));
			drawingContext.DrawLine(pen, center - new System.Windows.Vector(0, 6), center + new System.Windows.Vector(0, 6));
		}
		foreach (var (text, position) in sceneLabels)
		{
			if (!labelProjection.TryProject(ToVector(position.X, position.Y, position.Z), out var pixel))
				continue;
			double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
			var caption = new FormattedText(text, CultureInfo.CurrentUICulture, System.Windows.FlowDirection.LeftToRight,
				new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal), 12, labelBrush, dpi);
			drawingContext.DrawText(caption, new System.Windows.Point(pixel.X - caption.Width / 2, pixel.Y - caption.Height / 2));
		}
		if (!selection.IsEmpty)
		{
			var outline = new Pen(Brushes.DodgerBlue, 1) { DashStyle = DashStyles.Dash };
			drawingContext.DrawRectangle(null, outline, selection);
		}
	}

	public void Dispose()
	{
		Surface.Dispose();
		image = null;
		axes = null;
		cube = null;
	}

	private void CollectVisual(Visual3D visual, Matrix3D parent, ref Vector3 ambient)
	{
		if (visual is not ModelVisual3D model)
			return;
		var transform = model.Transform.Value * parent;
		CollectModel(model.Content, transform, ref ambient);
		foreach (Visual3D child in model.Children)
			CollectVisual(child, transform, ref ambient);
	}

	private void CollectModel(Model3D model, Matrix3D parent, ref Vector3 ambient)
	{
		if (model == null)
			return;
		var transform = model.Transform.Value * parent;
		switch (model)
		{
			case Model3DGroup group:
				foreach (var child in group.Children)
					CollectModel(child, transform, ref ambient);
				break;
			case GeometryModel3D { Geometry: MeshGeometry3D mesh } geometry when mesh.Positions is { Count: >= 3 }:
				meshes.Add(new SceneMeshInstance(cache.GetValue(mesh, value => new MeshSnapshot(value)).Value,
					ToMatrix(transform), GetSurfaceMaterial(geometry.Material), GetSurfaceMaterial(geometry.BackMaterial)));
				break;
			case AmbientLight light:
				ambient += ToRgb(light.Color);
				break;
			case DirectionalLight light:
				var direction = transform.Transform(light.Direction);
				if (direction.LengthSquared > 0)
					lights.Add(new SceneLight(Vector3.Normalize(-ToVector(direction.X, direction.Y, direction.Z)), ToRgb(light.Color)));
				break;
		}
	}

	private static SceneMaterial? GetSurfaceMaterial(Material material)
	{
		if (material == null)
			return null;
		switch (material)
		{
			case DiffuseMaterial { Brush: SolidColorBrush brush }:
				return new SceneMaterial(ToRgb(brush.Color), default, default, 0);
			case EmissiveMaterial { Brush: SolidColorBrush brush }:
				return new SceneMaterial(default, ToRgb(brush.Color), default, 0);
			case SpecularMaterial { Brush: SolidColorBrush brush } specular:
				return new SceneMaterial(default, default, ToRgb(brush.Color), (float)specular.SpecularPower);
			case MaterialGroup group:
				SceneMaterial result = default;
				foreach (var child in group.Children)
				{
					if (GetSurfaceMaterial(child) is SceneMaterial surface)
					{
						result = new SceneMaterial(result.Diffuse + surface.Diffuse, result.Emission + surface.Emission,
							result.Specular + surface.Specular, Math.Max(result.Shininess, surface.Shininess));
					}
				}
				return result;
			default:
				return null;
		}
	}

	private static Vector3 ToRgb(Color value) => new(value.ScR, value.ScG, value.ScB);

	private static Vector3 ToVector(double x, double y, double z) => new((float)x, (float)y, (float)z);

	private static Matrix4x4 ToMatrix(Matrix3D m) => new(
		(float)m.M11, (float)m.M12, (float)m.M13, (float)m.M14,
		(float)m.M21, (float)m.M22, (float)m.M23, (float)m.M24,
		(float)m.M31, (float)m.M32, (float)m.M33, (float)m.M34,
		(float)m.OffsetX, (float)m.OffsetY, (float)m.OffsetZ, (float)m.M44);

	private sealed class MeshSnapshot
	{
		private readonly MeshGeometry3D mesh;
		private SceneMesh value;

		internal MeshSnapshot(MeshGeometry3D mesh)
		{
			this.mesh = mesh;
			if (!mesh.IsFrozen)
				mesh.Changed += (_, _) => value = null;
		}

		internal SceneMesh Value => value ??= new SceneMesh(
			mesh.Positions.Select(p => ToVector(p.X, p.Y, p.Z)).ToArray(),
			mesh.Normals?.Select(n => ToVector(n.X, n.Y, n.Z)).ToArray() ?? [],
			mesh.TriangleIndices is { Count: > 0 } indices ? indices.ToArray() : Enumerable.Range(0, mesh.Positions.Count).ToArray());
	}
}
