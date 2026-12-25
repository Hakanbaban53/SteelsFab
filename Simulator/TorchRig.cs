using SteelsFab.Simulator.Core;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Numerics;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;
using TorchPoint = (double X, double Y, double Z);

namespace SteelsFab.Simulator
{
    internal sealed class TorchRig
    {
        private readonly UnitPoint origin;
        private readonly SceneSurface viewport;
        private readonly double sheetWidth;
        private readonly double sheetHeight;
        private readonly double sheetThickness;
        private readonly double workDistance;
        private readonly double travelDistance;
        private readonly CommonEnums.SheetPosition sheetPosition;
        private TorchPoint torchHome;
        private TorchPoint torchPosition;
        private (double X, double Y) cameraOffset;
        private bool followTorch;

        internal SceneMesh? SheetMesh { get; private set; }
        internal TorchPoint TorchOffset { get; set; }
        public double CutHeight { get; set; }
        public double TravelHeight { get; set; }
        public TimeSpan LiftDuration { get; private set; }
        public TimeSpan LowerDuration { get; private set; }

        public TorchRig(SceneSurface viewport, double width, double height, double thickness, UnitPoint start,
            Configuration configuration)
        {
            origin = start;
            this.viewport = viewport;
            sheetWidth = width;
            sheetHeight = height;
            sheetThickness = thickness;
            workDistance = configuration.BevelSetting.WorkDistance;
            sheetPosition = configuration.SheetPosition;
            travelDistance = workDistance + 20.0;
            CutHeight = workDistance;
            TravelHeight = travelDistance;
        }

        public void Initialize(Action zoomExtents)
        {
            SheetMesh = SimulationSheetMesh.Create(sheetWidth, sheetHeight, sheetThickness);
            SetHome((-sheetWidth / 2, -sheetHeight / 2, (sheetThickness / 2) + CutHeight));
            ResetCamera();
            zoomExtents();
            CaptureCameraOffset(viewport.Pose);
            ResetHeights();
        }

        public void SetHome(TorchPoint position)
        {
            torchHome = position;
            SetPosition(position);
        }

        public TorchPoint StartPosition()
        {
            double x = (-sheetWidth / 2) + origin.X;
            double y = (-sheetHeight / 2) + origin.Y;
            double z = (sheetThickness / 2) + CutHeight;
            return (x, y, z);
        }

        private void SetPosition(TorchPoint position)
        {
            torchPosition = position;
            TorchOffset = position;
        }

        internal void CaptureCameraOffset(ViewportCamera camera)
        {
            cameraOffset = (torchPosition.X - camera.Position.X, torchPosition.Y - camera.Position.Y);
        }

        private void FollowCamera()
        {
            ViewportCamera camera = viewport.Pose;
            viewport.Pose = camera with
            {
                Position = new Vector3((float)(torchPosition.X - cameraOffset.X), (float)(torchPosition.Y - cameraOffset.Y), camera.Position.Z)
            };
        }

        public void SetFollowTorch(bool enabled)
        {
            followTorch = enabled;
        }

        private void ResetCamera()
        {
            viewport.Pose = sheetPosition == CommonEnums.SheetPosition.Type1
                ? new ViewportCamera(new(-3.784f, -3185.721f, 5814.365f), new(0, 3181.936f, -5765.168f), new(0, .876f, .483f))
                : new ViewportCamera(new(-5382.734f, 34.419f, 3072.159f), new(5125.955f, 0, -3079.568f), new(.515f, 0, .857f));
        }

        private void ResetHeights()
        {
            CutHeight = workDistance;
            TravelHeight = travelDistance;
            LiftDuration = TimeSpan.FromSeconds(1.2);
            LowerDuration = TimeSpan.FromSeconds(1.2);
        }

        internal void SetTorchDepth(double depth)
        {
            SetPosition((torchPosition.X, torchPosition.Y, depth + (sheetThickness / 2)));
        }

        internal void SetTorchY(double y)
        {
            double position = sheetHeight + y - origin.Y + torchHome.Y;
            SetPosition((torchPosition.X, position, torchPosition.Z));
            if (followTorch)
            {
                FollowCamera();
            }
        }

        internal void SetTorchX(double x)
        {
            double position = x - origin.X + torchHome.X;
            SetPosition((position, torchPosition.Y, torchPosition.Z));
            if (followTorch)
            {
                FollowCamera();
            }
        }
    }
}
