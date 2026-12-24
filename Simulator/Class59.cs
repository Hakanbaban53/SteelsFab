using SteelsCAM.Simulator.Core;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Numerics;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;
using SteelsCAM.Simulator;
using TorchPoint = (double X, double Y, double Z);

internal class Class59
{
    private readonly UnitPoint unitPoint_0;
    private readonly SceneSurface viewport;
    private readonly double sheetWidth;
    private readonly double sheetHeight;
    private readonly double sheetThickness;
    private readonly double double_4;
    private readonly double double_5;
    private readonly CommonEnums.SheetPosition sheetPosition;
    private TorchPoint torchHome;
    private TorchPoint torchPosition;
    private (double X, double Y) cameraOffset;
    private bool followTorch;

    internal SceneMesh? SheetMesh { get; private set; }
    internal TorchPoint TorchOffset { get; set; }
    public double Double_1 { get; set; }
    public double Double_2 { get; set; }
    public TimeSpan Duration_0 { get; private set; }
    public TimeSpan Duration_1 { get; private set; }

    public Class59(SceneSurface viewport, double width, double height, double thickness, UnitPoint unitPoint_1,
        Configuration configuration)
    {
        unitPoint_0 = unitPoint_1;
        this.viewport = viewport;
        sheetWidth = width;
        sheetHeight = height;
        sheetThickness = thickness;
        double_4 = configuration.BevelSetting.WorkDistance;
        sheetPosition = configuration.SheetPosition;
        double_5 = double_4 + 20.0;
        Double_1 = double_4;
        Double_2 = double_5;
    }

    public void method_0(Action zoomExtents)
    {
        SheetMesh = SimulationSheetMesh.Create(sheetWidth, sheetHeight, sheetThickness);
        method_6((-sheetWidth / 2, -sheetHeight / 2, (sheetThickness / 2) + Double_1));
        method_16();
        zoomExtents();
        method_9(viewport.Pose);
        method_18();
    }

    public void method_6(TorchPoint position)
    {
        torchHome = position;
        SetPosition(position);
    }

    public TorchPoint method_7()
    {
        double x = (-sheetWidth / 2) + unitPoint_0.X;
        double y = (-sheetHeight / 2) + unitPoint_0.Y;
        double z = (sheetThickness / 2) + Double_1;
        return (x, y, z);
    }

    private void SetPosition(TorchPoint position)
    {
        torchPosition = position;
        TorchOffset = position;
    }

    internal void method_9(ViewportCamera camera)
    {
        cameraOffset = (torchPosition.X - camera.Position.X, torchPosition.Y - camera.Position.Y);
    }

    private void method_10()
    {
        ViewportCamera camera = viewport.Pose;
        viewport.Pose = camera with
        {
            Position = new Vector3((float)(torchPosition.X - cameraOffset.X), (float)(torchPosition.Y - cameraOffset.Y), camera.Position.Z)
        };
    }

    public void method_12(bool enabled)
    {
        followTorch = enabled;
    }

    private void method_16()
    {
        viewport.Pose = sheetPosition == CommonEnums.SheetPosition.Type1
            ? new ViewportCamera(new(-3.784f, -3185.721f, 5814.365f), new(0, 3181.936f, -5765.168f), new(0, .876f, .483f))
            : new ViewportCamera(new(-5382.734f, 34.419f, 3072.159f), new(5125.955f, 0, -3079.568f), new(.515f, 0, .857f));
    }

    private void method_18()
    {
        Double_1 = double_4;
        Double_2 = double_5;
        Duration_0 = TimeSpan.FromSeconds(1.2);
        Duration_1 = TimeSpan.FromSeconds(1.2);
    }

    internal void SetTorchDepth(double depth)
    {
        SetPosition((torchPosition.X, torchPosition.Y, depth + (sheetThickness / 2)));
    }

    internal void SetTorchY(double y)
    {
        double position = sheetHeight + y - unitPoint_0.Y + torchHome.Y;
        SetPosition((torchPosition.X, position, torchPosition.Z));
        if (followTorch)
        {
            method_10();
        }
    }

    internal void SetTorchX(double x)
    {
        double position = x - unitPoint_0.X + torchHome.X;
        SetPosition((position, torchPosition.Y, torchPosition.Z));
        if (followTorch)
        {
            method_10();
        }
    }
}
