using SteelsFab.Simulator.Core;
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
using SteelsFab.Localization;

namespace SteelsFab.Simulator.Mobile
{
    [Application(Icon = "@drawable/steelsfab")]
    internal sealed class SimulatorApplication(nint javaReference, JniHandleOwnership transfer)
        : AvaloniaAndroidApplication<App>(javaReference, transfer)
    {
        public override void OnCreate()
        {
            JavaFile directory = FilesDir ?? throw new InvalidOperationException("Android did not provide a private profile directory.");
            Environment.SetEnvironmentVariable("STEELSFAB_PROFILE_ROOT", Path.Combine(directory.AbsolutePath, "profile"));
            SimulationAudioOutput.AndroidOutputFactory = () => new AndroidAudioOutput();
            App.ActivityShareHandler = SimulatorActivity.ShareDocumentAsync;
            base.OnCreate();
        }
    }

    [Activity(Name = "com.steelsfab.simulator.SimulatorActivity", MainLauncher = true, Exported = true,
        LaunchMode = LaunchMode.SingleTask,
        Theme = "@style/Theme.AppCompat.NoActionBar", WindowSoftInputMode = SoftInput.AdjustResize,
        ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize
            | ConfigChanges.ScreenLayout | ConfigChanges.Density | ConfigChanges.KeyboardHidden | ConfigChanges.UiMode)]
    [IntentFilter([Intent.ActionView], Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable }, DataMimeType = "text/*")]
    [IntentFilter([Intent.ActionView], Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable }, DataMimeType = "video/mpeg")]
    [IntentFilter([Intent.ActionView], Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable }, DataMimeType = "application/octet-stream")]
    [IntentFilter([Intent.ActionSend], Categories = new[] { Intent.CategoryDefault }, DataMimeType = "text/*")]
    [IntentFilter([Intent.ActionSend], Categories = new[] { Intent.CategoryDefault }, DataMimeType = "video/mpeg")]
    [IntentFilter([Intent.ActionSend], Categories = new[] { Intent.CategoryDefault }, DataMimeType = "application/octet-stream")]
    internal sealed class SimulatorActivity : AvaloniaMainActivity
    {
        private static SimulatorActivity? current;

        protected override void OnCreate(Android.OS.Bundle? savedInstanceState)
        {
            current = this;
            StageIncomingIntent(Intent);
            base.OnCreate(savedInstanceState);
        }

        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);
            StageIncomingIntent(intent);
        }

        protected override void OnPause()
        {
            if (Content is ContentControl { Content: SimulationWorkspace workspace })
            {
                workspace.Controller?.PauseInBackground();
            }

            base.OnPause();
        }

        protected override void OnDestroy()
        {
            if (ReferenceEquals(current, this))
            {
                current = null;
            }

            base.OnDestroy();
        }

        internal static async Task ShareDocumentAsync(string name, string contents)
        {
            if (current is not { } activity)
            {
                throw new InvalidOperationException("The Android activity is not available for sharing.");
            }

            string folder = Path.Combine((activity.CacheDir ?? throw new InvalidOperationException("Android did not provide a cache directory.")).AbsolutePath, "shared", Guid.NewGuid().ToString("N"));
            _ = Directory.CreateDirectory(folder);
            string safeName = string.Concat(name.Select(character =>
                Path.GetInvalidFileNameChars().Contains(character) ? '_' : character));
            if (string.IsNullOrWhiteSpace(safeName) || safeName is "." or "..")
            {
                safeName = "shared.gcode";
            }

            string path = Path.Combine(folder, safeName);
            await File.WriteAllTextAsync(path, contents).ConfigureAwait(true);
            using JavaFile file = new(path);
            Android.Net.Uri? uri = FileProvider.GetUriForFile(activity, ShareFileProvider.Authority, file);
            using Intent intent = new(Intent.ActionSend);
            _ = intent.SetType(GetMimeType(name));
            _ = intent.PutExtra(Intent.ExtraStream, uri);
            _ = intent.PutExtra(Intent.ExtraText, contents);
            _ = intent.PutExtra(Intent.ExtraTitle, safeName);
            intent.ClipData = ClipData.NewRawUri(safeName, uri);
            _ = intent.AddFlags(ActivityFlags.GrantReadUriPermission);
            using Intent? chooser = Intent.CreateChooser(intent, LocalizedText.Get("Wpf.standalonesimulation.Share"));
            activity.StartActivity(chooser);
        }

        private static void StageIncomingIntent(Intent? intent)
        {
            if (intent == null || intent.Action is not (Intent.ActionView or Intent.ActionSend))
            {
                return;
            }

            Android.Net.Uri? uri = intent.Data;
            if (intent.Action == Intent.ActionSend)
            {
                if (intent.ClipData?.ItemCount > 0)
                {
                    uri = intent.ClipData.GetItemAt(0)?.Uri;
                }
                else if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.Tiramisu)
                {
#pragma warning disable CA1416
                    Android.Net.Uri? sharedUri = intent.GetParcelableExtra(Intent.ExtraStream,
                        Java.Lang.Class.FromType(typeof(Android.Net.Uri))) as Android.Net.Uri;
                    uri ??= sharedUri;
                }
#pragma warning restore CA1416
                else
                {
#pragma warning disable CA1422
                    Android.Net.Uri? sharedUri = intent.GetParcelableExtra(Intent.ExtraStream) as Android.Net.Uri;
#pragma warning restore CA1422
                    uri ??= sharedUri;
                }
            }

            try
            {
                string? name = uri == null ? null : GetDisplayName(uri);
                string? contents;
                if (uri != null)
                {
                    using Stream input = OpenInput(uri);
                    using StreamReader reader = new(input);
                    contents = reader.ReadToEnd();
                }
                else
                {
                    contents = intent.GetCharSequenceExtra(Intent.ExtraText)?.ToString()
                        ?? intent.GetStringExtra(Intent.ExtraText);
                }

                if (string.IsNullOrWhiteSpace(contents))
                {
                    return;
                }

                name = string.IsNullOrWhiteSpace(name) ? "shared" + GetExtension(intent.Type) : name;
                if (string.IsNullOrEmpty(Path.GetExtension(name)))
                {
                    name += GetExtension(intent.Type);
                }

                string folder = Path.Combine(current?.CacheDir?.AbsolutePath ?? Path.GetTempPath(), "received",
                    Guid.NewGuid().ToString("N"));
                _ = Directory.CreateDirectory(folder);
                string safeName = string.Concat(name.Select(character =>
                    Path.GetInvalidFileNameChars().Contains(character) ? '_' : character));
                if (string.IsNullOrWhiteSpace(safeName) || safeName is "." or "..")
                {
                    safeName = "shared" + GetExtension(intent.Type);
                }

                string path = Path.Combine(folder, safeName);
                File.WriteAllText(path, contents);
                App.SetActivityFilePath(path);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or SecurityException)
            {
                _ = Android.Util.Log.Warn(nameof(SimulatorActivity), $"Could not stage shared job: {error.Message}");
            }
        }

        private static Stream OpenInput(Android.Net.Uri uri)
        {
            return uri.Scheme == "file" && uri.Path is { } path
                ? File.OpenRead(path)
                : current?.ContentResolver?.OpenInputStream(uri)
                ?? throw new IOException("Android did not provide the shared file stream.");
        }

        private static string? GetDisplayName(Android.Net.Uri uri)
        {
            if (uri.Scheme == "file")
            {
                return Path.GetFileName(uri.Path);
            }

            using ICursor? cursor = current?.ContentResolver?.Query(uri,
                [IOpenableColumns.DisplayName], null, null, null);
            return cursor?.MoveToFirst() == true ? cursor.GetString(0) : null;
        }

        private static string GetMimeType(string name)
        {
            return Path.GetExtension(name).ToUpperInvariant() switch
            {
                ".MPG" => "video/mpeg",
                ".GCODE" => "text/x-gcode",
                ".NC" or ".CAM" => "application/octet-stream",
                _ => "text/plain"
            };
        }

        private static string GetExtension(string? mimeType)
        {
            return mimeType?.ToUpperInvariant() switch
            {
                "VIDEO/MPEG" => ".mpg",
                "APPLICATION/OCTET-STREAM" => ".nc",
                _ => ".gcode"
            };
        }
    }
}
