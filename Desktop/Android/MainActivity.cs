using System;
using System.IO;
using Android.App;
using Android.Content;
using Android.Database;
using Android.Provider;
using Android.Widget;
using Android.Content.PM;
using Android.Runtime;
using Android.Views;
using Avalonia.Android;
using SteelsFab.Data;
using SteelsFab.Simulator.Core;
using SteelsFab.Simulator.Mobile;
using SteelsFab.Desktop.Windows;
using SteelsFab.Localization;
using System.Globalization;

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
    [IntentFilter([Intent.ActionView], Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
        DataMimeType = "application/x-steelsfab-nest")]
    [IntentFilter([Intent.ActionView], Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
        DataMimeType = "application/octet-stream")]
    [IntentFilter([Intent.ActionSend], Categories = new[] { Intent.CategoryDefault },
        DataMimeType = "application/x-steelsfab-nest")]
    [IntentFilter([Intent.ActionSend], Categories = new[] { Intent.CategoryDefault },
        DataMimeType = "application/octet-stream")]
    internal sealed class MainActivity : AvaloniaMainActivity
    {
        protected override void OnCreate(Android.OS.Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            // The original Intent remains attached after activity recreation.
            if (savedInstanceState == null)
            {
                StageIncomingIntent(Intent);
            }
        }

        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);
            StageIncomingIntent(intent);
        }

        private void StageIncomingIntent(Intent? intent)
        {
            if (intent?.Action is not (Intent.ActionView or Intent.ActionSend))
            {
                return;
            }

            Android.Net.Uri? uri = intent.Data;
            if (intent.Action == Intent.ActionSend)
            {
                uri = intent.ClipData?.ItemCount > 0 ? intent.ClipData.GetItemAt(0)?.Uri : null;
                if (uri == null)
                {
                    if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.Tiramisu)
                    {
#pragma warning disable CA1416
                        uri = intent.GetParcelableExtra(Intent.ExtraStream,
                            Java.Lang.Class.FromType(typeof(Android.Net.Uri))) as Android.Net.Uri;
#pragma warning restore CA1416
                    }
                    else
                    {
#pragma warning disable CA1422
                        uri = intent.GetParcelableExtra(Intent.ExtraStream) as Android.Net.Uri;
#pragma warning restore CA1422
                    }
                }
            }

            string name = uri?.LastPathSegment ?? string.Empty;
            try
            {
                if (uri == null)
                {
                    throw new IOException("No document URI was supplied.");
                }
                if (uri.Scheme == "content")
                {
                    using ICursor? cursor = ContentResolver?.Query(uri, [IOpenableColumns.DisplayName], null, null, null);
                    if (cursor?.MoveToFirst() == true)
                    {
                        name = cursor.GetString(0) ?? name;
                    }
                }
                else if (uri.Scheme == "file")
                {
                    name = Path.GetFileName(uri.Path) ?? name;
                }

                if (!NestFileActivation.IsNestFile(name))
                {
                    throw new InvalidDataException("Only .NEST documents are supported.");
                }
                using Stream input = uri.Scheme == "file" && uri.Path is { } path
                    ? File.OpenRead(path)
                    : ContentResolver?.OpenInputStream(uri) ?? throw new IOException("No document stream was supplied.");
                string cache = CacheDir?.AbsolutePath ?? throw new IOException("No cache directory was supplied.");
                Windows.App.QueueNestFile(NestFileActivation.Stage(input, name, cache));
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException
                or System.Security.SecurityException or Java.Lang.SecurityException)
            {
                // Generic binary MIME is necessary for Android providers, but does not
                // mean we can open arbitrary binaries. Never fail silently.
                Toast.MakeText(this, string.Format(CultureInfo.CurrentCulture,
                    LocalizedText.Get("Drawing.NestingOpenFailed")!, name), ToastLength.Long)?.Show();
                _ = Android.Util.Log.Warn(nameof(MainActivity), error.Message);
            }
        }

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
