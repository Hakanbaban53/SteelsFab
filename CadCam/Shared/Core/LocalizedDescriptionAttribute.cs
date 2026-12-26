using System;
using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsFab.CommonResources;

namespace SteelsFab.CadCam.Shared.Core
{
    internal sealed class LocalizedDescriptionAttribute(string resourceKey) : DescriptionAttribute
    {
        public string ResourceKey { get; } = resourceKey;

        public override string Description
        {
            get
            {
                ResourceManager resourceManager = DrawingPropertyText.ResourceManager;
                return resourceManager.GetString(ResourceKey, Thread.CurrentThread.CurrentUICulture)
                    ?? throw new InvalidOperationException($"{ResourceKey} has no property description.");
            }
        }
    }
}
