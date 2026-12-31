using System;
using System.IO;
using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.Views;
using Avalonia.Android;
using SteelsFab.Data;
using SteelsFab.Simulator.Core;
using SteelsFab.Simulator.Mobile;

[assembly: UsesPermission(Android.Manifest.Permission.Internet)]
[assembly: UsesPermission(Android.Manifest.Permission.RequestInstallPackages)]

namespace SteelsFab.Desktop.Mobile
{
    [Application(Icon = "@drawable/steelsfab")]
    internal sealed class MainApplication(nint javaReference, JniHandleOwnership transfer)
        : AvaloniaAndroidApplication<Windows.App>(javaReference, transfer)
    {
        public override void OnCreate()
        {
            Java.IO.File directory = FilesDir ?? throw new InvalidOperationException("Android did not provide a private profile directory.");
            Environment.SetEnvironmentVariable("STEELSFAB_PROFILE_ROOT", Path.Combine(directory.AbsolutePath, "profile"));
            UpdateInstaller.AndroidInstaller = path => ApkInstaller.Install(this, path);
            SimulationAudioOutput.AndroidOutputFactory = () => new AndroidAudioOutput();
            base.OnCreate();
        }
    }

    [Activity(Name = "com.steelsfab.app.MainActivity", MainLauncher = true, Exported = true,
        LaunchMode = LaunchMode.SingleTask,
        Theme = "@style/Theme.AppCompat.NoActionBar", WindowSoftInputMode = SoftInput.AdjustResize,
        ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize
            | ConfigChanges.ScreenLayout | ConfigChanges.Density | ConfigChanges.KeyboardHidden | ConfigChanges.UiMode)]
    internal sealed class MainActivity : AvaloniaMainActivity
    {
        // Before Android 12, Back finishes the activity and drops the open drawing. Keep it in the background instead.
        public override void Finish()
        {
            if (!IsTaskRoot || !MoveTaskToBack(false))
            {
                base.Finish();
            }
        }
    }
}
