using System;
using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsCAM.CommonResources;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal sealed class LocalizedDescriptionAttribute(string string1) : DescriptionAttribute
    {
        private readonly string string_0 = string1;

        public override string Description
        {
            get
            {
                ResourceManager resourceManager = DrawingPropertyText.ResourceManager;
                return resourceManager.GetString(string_0, Thread.CurrentThread.CurrentUICulture)
                    ?? throw new InvalidOperationException($"{string_0} has no property description.");
            }
        }

        public string? String1 { get; }
    }
}
