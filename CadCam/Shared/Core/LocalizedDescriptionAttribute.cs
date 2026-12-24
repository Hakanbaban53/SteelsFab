using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsCAM.CommonResources;

namespace SteelsCAM.CadCam
{
    public sealed class LocalizedDescriptionAttribute(string string1) : DescriptionAttribute
    {
        private readonly string string_0 = string1;

        public override string Description
        {
            get
            {
                ResourceManager resourceManager = DrawingPropertyText.ResourceManager;
                return resourceManager.GetString(string_0, Thread.CurrentThread.CurrentUICulture);
            }
        }

        public string? String1 { get; }
    }
}
