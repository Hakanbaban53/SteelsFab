using SteelsFab.Simulator.Core;
using Android.App;
using Android.Content;
using AndroidX.Core.Content;

namespace SteelsFab.Simulator.Mobile;

[ContentProvider([Authority], Exported = false, GrantUriPermissions = true)]
[MetaData("android.support.FILE_PROVIDER_PATHS", Resource = "@xml/share_paths")]
internal sealed class ShareFileProvider : FileProvider
{
	internal const string Authority = "com.steelsfab.simulator.fileprovider";
}
