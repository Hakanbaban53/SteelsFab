using System;
using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsFab.CommonResources;

namespace SteelsFab.CadCam.Shared.Core
{
    internal sealed class LocalizedDescriptionAttribute(string string1) : DescriptionAttribute
    {
        private readonly string text = string1;

        public override string Description
        {
            get
            {
                ResourceManager resourceManager = DrawingPropertyText.ResourceManager;
                return resourceManager.GetString(text, Thread.CurrentThread.CurrentUICulture)
                    ?? throw new InvalidOperationException($"{text} has no property description.");
            }
        }

        public string? String1 { get; }
    }
}
