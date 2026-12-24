using SteelsCAM.Simulator.Core;
using System;
using System.IO;
using System.Linq;
using System.Security;
using System.Threading.Tasks;
using Android.Content;
using Android.App;
using Android.Content.PM;
using Android.Database;
using AndroidX.Core.Content;
using JavaFile = Java.IO.File;
using Android.Provider;
using Android.Runtime;
using Android.Views;
using Avalonia.Android;
using Avalonia.Controls;
using SteelsCAM.Localization;

namespace SteelsCAM.Simulator.Mobile;

[Application(Icon = "@drawable/steelscam")]
internal sealed class SimulatorApplication(nint javaReference, JniHandleOwnership transfer)
	: AvaloniaAndroidApplication<App>(javaReference, transfer)
{
	public override void OnCreate()
	{
		var directory = FilesDir ?? throw new InvalidOperationException("Android did not provide a private profile directory.");
		Environment.SetEnvironmentVariable("STEELSCAM_PROFILE_ROOT", Path.Combine(directory.AbsolutePath, "profile"));
		SimulationAudioOutput.AndroidOutputFactory = () => new AndroidAudioOutput();
		App.ActivityShareHandler = SimulatorActivity.ShareDocumentAsync;
		base.OnCreate();
	}
}

[Activity(Name = "com.steelscam.simulator.SimulatorActivity", MainLauncher = true, Exported = true,
	LaunchMode = LaunchMode.SingleTask,
	Theme = "@style/Theme.AppCompat.NoActionBar", WindowSoftInputMode = SoftInput.AdjustResize,
	ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize
		| ConfigChanges.ScreenLayout | ConfigChanges.Density | ConfigChanges.KeyboardHidden | ConfigChanges.UiMode)]
[IntentFilter(new[] { Intent.ActionView }, Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable }, DataMimeType = "text/*")]
[IntentFilter(new[] { Intent.ActionView }, Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable }, DataMimeType = "video/mpeg")]
[IntentFilter(new[] { Intent.ActionView }, Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable }, DataMimeType = "application/octet-stream")]
[IntentFilter(new[] { Intent.ActionSend }, Categories = new[] { Intent.CategoryDefault }, DataMimeType = "text/*")]
[IntentFilter(new[] { Intent.ActionSend }, Categories = new[] { Intent.CategoryDefault }, DataMimeType = "video/mpeg")]
[IntentFilter(new[] { Intent.ActionSend }, Categories = new[] { Intent.CategoryDefault }, DataMimeType = "application/octet-stream")]
internal sealed class SimulatorActivity : AvaloniaMainActivity
{
	private static SimulatorActivity current;

	protected override void OnCreate(global::Android.OS.Bundle savedInstanceState)
	{
		current = this;
		StageIncomingIntent(Intent);
		base.OnCreate(savedInstanceState);
	}

	protected override void OnNewIntent(Intent intent)
	{
		base.OnNewIntent(intent);
		StageIncomingIntent(intent);
	}

	protected override void OnPause()
	{
		if (Content is ContentControl { Content: SimulationWorkspace workspace })
			workspace.Controller?.PauseInBackground();
		base.OnPause();
	}

	protected override void OnDestroy()
	{
		if (ReferenceEquals(current, this))
			current = null;
		base.OnDestroy();
	}

	internal static Task ShareDocumentAsync(string name, string contents)
	{
		if (current is not { } activity)
			throw new InvalidOperationException("The Android activity is not available for sharing.");

		string folder = Path.Combine(activity.CacheDir.AbsolutePath, "shared", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(folder);
		string safeName = string.Concat(name.Select(character =>
			Path.GetInvalidFileNameChars().Contains(character) ? '_' : character));
		if (string.IsNullOrWhiteSpace(safeName) || safeName is "." or "..")
			safeName = "shared.gcode";
		string path = Path.Combine(folder, safeName);
		File.WriteAllText(path, contents);
		var uri = FileProvider.GetUriForFile(activity, ShareFileProvider.Authority, new JavaFile(path));
		var intent = new Intent(Intent.ActionSend);
		intent.SetType(GetMimeType(name));
		intent.PutExtra(Intent.ExtraStream, uri);
		intent.PutExtra(Intent.ExtraText, contents);
		intent.PutExtra(Intent.ExtraTitle, safeName);
		intent.ClipData = ClipData.NewRawUri(safeName, uri);
		intent.AddFlags(ActivityFlags.GrantReadUriPermission);
		activity.StartActivity(Intent.CreateChooser(intent, LocalizedText.Get("Wpf.standalonesimulation.Share")));
		return Task.CompletedTask;
	}

	private static void StageIncomingIntent(Intent intent)
	{
		if (intent == null || intent.Action is not (Intent.ActionView or Intent.ActionSend))
			return;

		global::Android.Net.Uri uri = intent.Data;
		if (intent.Action == Intent.ActionSend)
		{
			if (intent.ClipData?.ItemCount > 0)
				uri = intent.ClipData.GetItemAt(0)?.Uri;
			else if (global::Android.OS.Build.VERSION.SdkInt >= global::Android.OS.BuildVersionCodes.Tiramisu)
			{
#pragma warning disable CA1416
				var sharedUri = intent.GetParcelableExtra(Intent.ExtraStream,
					Java.Lang.Class.FromType(typeof(global::Android.Net.Uri))) as global::Android.Net.Uri;
				uri ??= sharedUri;
			}
			#pragma warning restore CA1416
			else
			{
#pragma warning disable CA1422
				var sharedUri = intent.GetParcelableExtra(Intent.ExtraStream) as global::Android.Net.Uri;
#pragma warning restore CA1422
				uri ??= sharedUri;
			}
		}

		try
		{
			string name = uri == null ? null : GetDisplayName(uri);
			string contents;
			if (uri != null)
			{
				using Stream input = OpenInput(uri);
				using var reader = new StreamReader(input);
				contents = reader.ReadToEnd();
			}
			else
				contents = intent.GetCharSequenceExtra(Intent.ExtraText)?.ToString()
					?? intent.GetStringExtra(Intent.ExtraText);

			if (string.IsNullOrWhiteSpace(contents))
				return;
			name = string.IsNullOrWhiteSpace(name) ? "shared.gcode" : name;
			if (string.IsNullOrEmpty(Path.GetExtension(name)))
				name += GetExtension(intent.Type);

			string folder = Path.Combine(current?.CacheDir?.AbsolutePath ?? Path.GetTempPath(), "received",
				Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(folder);
			string safeName = string.Concat(name.Select(character =>
				Path.GetInvalidFileNameChars().Contains(character) ? '_' : character));
			if (string.IsNullOrWhiteSpace(safeName) || safeName is "." or "..")
				safeName = "shared" + GetExtension(intent.Type);
			string path = Path.Combine(folder, safeName);
			File.WriteAllText(path, contents);
			App.SetActivityFilePath(path);
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException or SecurityException)
		{
			global::Android.Util.Log.Warn(nameof(SimulatorActivity), $"Could not stage shared job: {error.Message}");
		}
	}

	private static Stream OpenInput(global::Android.Net.Uri uri)
	{
		if (uri.Scheme == "file" && uri.Path is { } path)
			return File.OpenRead(path);
		return current?.ContentResolver?.OpenInputStream(uri)
			?? throw new IOException("Android did not provide the shared file stream.");
	}

	private static string GetDisplayName(global::Android.Net.Uri uri)
	{
		if (uri.Scheme == "file")
			return Path.GetFileName(uri.Path);
		using ICursor cursor = current?.ContentResolver?.Query(uri,
			[IOpenableColumns.DisplayName], null, null, null);
		return cursor?.MoveToFirst() == true ? cursor.GetString(0) : null;
	}

	private static string GetMimeType(string name) => Path.GetExtension(name).ToLowerInvariant() switch
	{
		".mpg" => "video/mpeg",
		".gcode" => "text/x-gcode",
		".nc" or ".cam" => "application/octet-stream",
		_ => "text/plain"
	};

	private static string GetExtension(string mimeType) => mimeType?.ToLowerInvariant() switch
	{
		"video/mpeg" => ".mpg",
		"application/octet-stream" => ".nc",
		_ => ".gcode"
	};
}
