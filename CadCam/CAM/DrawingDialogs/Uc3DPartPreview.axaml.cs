using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Commands;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal sealed partial class Uc3DPartPreview : UserControl, IDisposable
    {
        private IReadOnlyList<SceneMesh> previewMeshes = [];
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
        }

        public async void LoadPart(CommonCanvas canvas, BevelOffsetInput input, CAMShapeTool part,
            double thickness, IReadOnlyList<string>? edgeIds)
        {
            if (disposed || canvas == null || part == null || input == null || !Method4(input, thickness))
            {
                return;
            }

            int version = ++previewVersion;
            try
            {
                Preview3DBevelHelper.Initialize3DPreview(canvas, part, input.Mode, thickness, edgeIds,
                    canvas.ConfigurationSettings.CuttingOffset);
                Func<IReadOnlyList<SceneMesh>?>? generateMeshes = Preview3DBevelHelper.Prepare3DMeshGeneration();
                if (generateMeshes == null)
                {
                    return;
                }

                RectangleF bounds = part.BoundingBox;
                IReadOnlyList<SceneMesh>? meshes = await Task.Run(generateMeshes).ConfigureAwait(true);
                if (version != previewVersion || meshes == null)
                {
                    return;
                }

                previewMeshes = meshes;
                previewBounds = bounds;
                sheetThickness = thickness;
                RefreshScene();
                fitWhenArranged = !HasViewportSize;
                if (!fitWhenArranged)
                {
                    viewPort.ZoomExtents();
                }

                viewPort.UpdateFrame();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        internal void SetPerspectiveCamera(ViewportCamera camera)
        {
            viewPort.Pose = camera;
            viewPort.RememberInitialPose();
        }

        internal void RefreshTheme()
        {
            DialogHelper.ApplyThemeResources(this);
            RefreshScene();
            viewPort.UpdateFrame();
        }

        private void RefreshScene()
        {
            _ = Resources.TryGetResource("ThemePreviewSheet", ActualThemeVariant, out object? fill);
            _ = Resources.TryGetResource("ThemeText", ActualThemeVariant, out object? text);
            Color color = (fill as ISolidColorBrush)?.Color ?? Colors.LightSlateGray;
            viewPort.CoordinateSystemLabelForeground = (text as ISolidColorBrush)?.Color ?? Colors.Black;
            viewPort.Meshes.Clear();
            Method11(previewBounds);
            SceneMaterial material = new(SceneMaterial.LinearRgb(color), default, default, 0);
            foreach (SceneMesh mesh in previewMeshes)
            {
                viewPort.AddMesh(mesh, material);
            }
        }

        private static bool Method4(BevelOffsetInput input, double thickness)
        {
            if (input.TopAngle is >= 0.0 and <= 45.0)
            {
                if (input.BottomAngle is >= 0.0 and <= 45.0)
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

        private void Method11(RectangleF bounds)
        {
            if (bounds.IsEmpty)
            {
                return;
            }

            double padding = 200.0 * CommonConstants.MMScan;
            float labelOffset = (float)(20.0 * CommonConstants.MMScan);
            float axisDiameter = (float)(Math.Max(bounds.Width, bounds.Height) * 0.0045);
            float x = (float)(-(bounds.Width + padding) / 2.0);
            float y = (float)(-(bounds.Height + padding) / 2.0);
            float z = (float)(sheetThickness / 2.0);
            Vector3 origin = new(x, y, z);
            Vector3 endX = new((float)(bounds.Width / 2), y, z);
            Vector3 endY = new(x, (float)(bounds.Height / 2), z);
            Vector3 endZ = new(x, y, (float)(bounds.Height / 2));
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
            previewMeshes = [];
            viewPort.Meshes.Clear();
            viewPort.Dispose();
        }
    }
}
