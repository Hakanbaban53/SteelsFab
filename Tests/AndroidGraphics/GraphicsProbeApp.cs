using SteelsCAM.Simulator.Core;
using System;
using System.IO;
using Android.App;
using Android.Runtime;
using Android.Util;
using Avalonia.Android;
using Avalonia.Controls.ApplicationLifetimes;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.AndroidGraphics;

[Application]
public sealed class GraphicsProbeApplication(nint javaReference, JniHandleOwnership transfer)
    : AvaloniaAndroidApplication<GraphicsProbeApp>(javaReference, transfer)
{
    public override void OnCreate()
    {
        var directory = FilesDir ?? throw new InvalidOperationException("Android did not provide a private profile directory.");
        Environment.SetEnvironmentVariable("STEELSCAM_PROFILE_ROOT", Path.Combine(directory.AbsolutePath, "graphics-profile"));
        SceneRenderingPreference.Save(SceneRenderingMode.Cpu);
        base.OnCreate();
    }
}

[Activity(Name = "com.steelscam.graphicsprobe.GraphicsProbeActivity", MainLauncher = true, Exported = true,
    Theme = "@style/Theme.AppCompat.NoActionBar")]
public sealed class GraphicsProbeActivity : AvaloniaMainActivity
{
    private static int activation;

    protected override void OnResume()
    {
        base.OnResume();
        int next = ++activation;
        Log.Info(GraphicsProbeApp.Tag, $"resume activation={next}");
        if (Content is GraphicsProbeView view)
            view.Refresh(next);
    }

    protected override void OnPause()
    {
        Log.Info(GraphicsProbeApp.Tag, $"pause activation={activation}");
        base.OnPause();
    }
}

public sealed class GraphicsProbeApp : Avalonia.Application
{
    internal const string Tag = "SteelsCAMGraphics";

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IActivityApplicationLifetime lifetime)
            lifetime.MainViewFactory = () => new GraphicsProbeView();
        base.OnFrameworkInitializationCompleted();
    }
}
