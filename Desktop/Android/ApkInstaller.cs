using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Provider;
using AndroidX.Core.Content;
using AndroidX.Core.Content.PM;
using SteelsFab.Data;

namespace SteelsFab.Desktop.Mobile
{
    /// <summary>Shares the downloaded package with the system installer.</summary>
    [ContentProvider(["com.steelsfab.app.updates"], Exported = false, GrantUriPermissions = true)]
    [MetaData("android.support.FILE_PROVIDER_PATHS", Resource = "@xml/update_paths")]
    internal sealed class UpdatePackageProvider : FileProvider
    {
    }

    /// <summary>Hands a downloaded update to the Android installer.</summary>
    internal static class ApkInstaller
    {
        internal static AndroidInstallResult Install(Context context, string path)
        {
            PackageManager packages = context.PackageManager!;
            // The archive must be read with the old flag as well: some versions of Android leave its certificates out otherwise.
#pragma warning disable CA1422, CS0618
            PackageInfoFlags flags = OperatingSystem.IsAndroidVersionAtLeast(28)
                ? PackageInfoFlags.SigningCertificates | PackageInfoFlags.Signatures : PackageInfoFlags.Signatures;
            PackageInfo? candidate = packages.GetPackageArchiveInfo(path, flags);
            PackageInfo installed = packages.GetPackageInfo(context.PackageName!, flags)!;
#pragma warning restore CA1422, CS0618
            if (candidate == null || candidate.PackageName != installed.PackageName
                || PackageInfoCompat.GetLongVersionCode(candidate) <= PackageInfoCompat.GetLongVersionCode(installed)
                || !Signers(installed).SetEquals(Signers(candidate)))
            {
                return AndroidInstallResult.Refused;
            }

            if (OperatingSystem.IsAndroidVersionAtLeast(26) && !packages.CanRequestPackageInstalls())
            {
                using Intent settings = new(Settings.ActionManageUnknownAppSources, Android.Net.Uri.Parse("package:" + context.PackageName));
                Start(context, settings);
                return AndroidInstallResult.PermissionNeeded;
            }

            using Java.IO.File file = new(path);
            using Intent install = new(Intent.ActionView);
            _ = install.SetDataAndType(FileProvider.GetUriForFile(context, context.PackageName + ".updates", file),
                "application/vnd.android.package-archive");
            _ = install.AddFlags(ActivityFlags.GrantReadUriPermission);
            Start(context, install);
            return AndroidInstallResult.Opened;
        }

        private static void Start(Context context, Intent intent)
        {
            _ = intent.AddFlags(ActivityFlags.NewTask);
            context.StartActivity(intent);
        }

        private static HashSet<string> Signers(PackageInfo package)
        {
#pragma warning disable CA1422, CS0618
            IEnumerable<Signature>? signatures = (OperatingSystem.IsAndroidVersionAtLeast(28)
                ? package.SigningInfo?.GetApkContentsSigners() : null) ?? package.Signatures;
#pragma warning restore CA1422, CS0618
            return [.. (signatures ?? []).Select(signature => Convert.ToHexString(SHA256.HashData(signature.ToByteArray()!)))];
        }
    }
}
