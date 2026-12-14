using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Scene3D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class Uc3DPartPreview : UserControl, IDisposable
{
	private List<SceneMesh> previewMeshes = [];
	private RectangleF previewBounds;
	private double sheetThickness;
	private int previewVersion;
	private bool fitWhenArranged;
	private bool disposed;
	private bool HasViewportSize => viewPort.Bounds is { Width: > 0, Height: > 0 };

	public Uc3DPartPreview()
	{
		InitializeComponent();
		viewPort.Pose = Preview3DBevelHelper.GetDefaultPerspectiveCamera();
		viewPort.ShowCameraTarget = true;
		viewPort.ShowCoordinateSystem = false;
		viewPort.AddDefaultLights();
		viewPort.RememberInitialPose();
		viewPort.CameraChanged += (_, _) => viewPort.UpdateFrame();
		viewPort.SizeChanged += (_, _) =>
		{
			if (fitWhenArranged && HasViewportSize)
			{
				fitWhenArranged = false;
				viewPort.ZoomExtents();
			}
			viewPort.UpdateFrame();
		};
		AttachedToVisualTree += (_, _) => viewPort.UpdateFrame();
		DetachedFromVisualTree += (_, _) => viewPort.Dispose();
	}

	public async void LoadPart(WPFCommonCanvas canvas, BevelOffsetInput input, CAMShapeTool part,
		double thickness, List<string> edgeIds)
	{
		if (disposed || canvas == null || part == null || input == null || !method_4(input, thickness))
			return;

		int version = ++previewVersion;
		try
		{
			Preview3DBevelHelper.Initialize3DPreview(canvas, part, input.Mode, thickness, edgeIds,
				canvas.ConfigurationSettings.CuttingOffset);
			var generateMeshes = Preview3DBevelHelper.Prepare3DMeshGeneration();
			if (generateMeshes == null)
				return;

			var bounds = part.BoundingBox;
			var meshes = await Task.Run(generateMeshes);
			if (version != previewVersion || meshes == null)
				return;

			previewMeshes = meshes;
			previewBounds = bounds;
			sheetThickness = thickness;
			RefreshScene();
			fitWhenArranged = !HasViewportSize;
			if (!fitWhenArranged)
				viewPort.ZoomExtents();
			viewPort.UpdateFrame();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	internal void SetPerspectiveCamera(ViewportCamera camera)
	{
		viewPort.Pose = camera;
		viewPort.RememberInitialPose();
	}

	internal void RefreshTheme(Func<string, object> findResource)
	{
		DialogHelper.ApplyThemeResources(this, findResource);
		RefreshScene();
		viewPort.UpdateFrame();
	}

	private void RefreshScene()
	{
		Resources.TryGetResource("ThemePreviewSheet", ActualThemeVariant, out var fill);
		Resources.TryGetResource("ThemeText", ActualThemeVariant, out var text);
		var color = (fill as ISolidColorBrush)?.Color ?? Colors.LightSlateGray;
		viewPort.CoordinateSystemLabelForeground = (text as ISolidColorBrush)?.Color ?? Colors.Black;
		viewPort.Meshes.Clear();
		method_11(previewBounds);
		var material = new SceneMaterial(SceneMaterial.LinearRgb(color), default, default, 0);
		foreach (var mesh in previewMeshes)
			viewPort.AddMesh(mesh, material);
	}

	private static bool method_4(BevelOffsetInput input, double thickness)
	{
		if (!(input.TopAngle < 0.0) && input.TopAngle <= 45.0)
		{
			if (!(input.BottomAngle < 0.0) && input.BottomAngle <= 45.0)
			{
				input.TopAngle %= 360.0;
				input.BottomAngle %= 360.0;
				double num = (thickness - (input.TopHeight + input.BottomHeight)).RoundToSystemPrecision();
				if (num < 0.0)
				{
					return false;
				}
				input.SideHeight = num;
				return true;
			}
			return false;
		}
		return false;
	}

	private void method_11(RectangleF bounds)
	{
		if (bounds.IsEmpty)
			return;

		double padding = 200.0 * CommonConstants.MMScan;
		float labelOffset = (float)(20.0 * CommonConstants.MMScan);
		float axisDiameter = (float)(Math.Max(bounds.Width, bounds.Height) * 0.0045);
		float x = (float)(-(bounds.Width + padding) / 2.0);
		float y = (float)(-(bounds.Height + padding) / 2.0);
		float z = (float)(sheetThickness / 2.0);
		var origin = new Vector3(x, y, z);
		var endX = new Vector3((float)(bounds.Width / 2), y, z);
		var endY = new Vector3(x, (float)(bounds.Height / 2), z);
		var endZ = new Vector3(x, y, (float)(bounds.Height / 2));
		PartPreviewAxes.Update(viewPort, origin, endX, endY, endZ, axisDiameter, viewPort.CoordinateSystemLabelForeground);
		viewPort.SceneLabels =
		[
			("X", endX + new Vector3(labelOffset, 0, 0)),
			("Y", endY + new Vector3(0, labelOffset, 0)),
			("Z", endZ + new Vector3(0, 0, labelOffset))
		];
	}

	public void Dispose()
	{
		disposed = true;
		previewVersion++;
		previewMeshes.Clear();
		viewPort.Meshes.Clear();
		viewPort.Dispose();
	}
}
