using System;
using System.IO;
using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.Views;
using Avalonia.Android;
using Avalonia.Controls;

namespace SteelsCAM.Simulator.Mobile;

[Application(Icon = "@drawable/steelscam")]
public sealed class SimulatorApplication(nint javaReference, JniHandleOwnership transfer)
	: AvaloniaAndroidApplication<App>(javaReference, transfer)
{
	public override void OnCreate()
	{
		var directory = FilesDir ?? throw new InvalidOperationException("Android did not provide a private profile directory.");
		Environment.SetEnvironmentVariable("STEELSCAM_PROFILE_ROOT", Path.Combine(directory.AbsolutePath, "profile"));
		SimulationAudioOutput.AndroidOutputFactory = () => new AndroidAudioOutput();
		base.OnCreate();
	}
}

[Activity(Name = "com.steelscam.simulator.SimulatorActivity", MainLauncher = true, Exported = true,
	Theme = "@style/Theme.AppCompat.NoActionBar", WindowSoftInputMode = SoftInput.AdjustResize,
	ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize
		| ConfigChanges.ScreenLayout | ConfigChanges.Density | ConfigChanges.KeyboardHidden | ConfigChanges.UiMode)]
public sealed class SimulatorActivity : AvaloniaMainActivity
{
	protected override void OnPause()
	{
		if (Content is ContentControl { Content: SimulationWorkspace workspace })
			workspace.Controller?.PauseInBackground();
		base.OnPause();
	}
}
