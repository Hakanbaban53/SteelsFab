using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsFab.CommonResources;

namespace SteelsFab.CadCam.Shared.Core
{
    internal sealed class LocalizedDisplayNameAttribute : DisplayNameAttribute
    {
        private readonly string key;

        private readonly string keySuffix = string.Empty;

        public override string DisplayName
        {
            get
            {
                ResourceManager resourceManager = DrawingPropertyText.ResourceManager;
                return resourceManager.GetString(key, Thread.CurrentThread.CurrentUICulture) + keySuffix;
            }
        }

        public LocalizedDisplayNameAttribute(string resourceKey)
        {
            key = resourceKey;
        }

        public LocalizedDisplayNameAttribute(string resourceKey, string suffix)
        {
            key = resourceKey;
            keySuffix = suffix;
        }

        public string? ResourceKey { get; }
        public string? Suffix { get; }
    }
}
