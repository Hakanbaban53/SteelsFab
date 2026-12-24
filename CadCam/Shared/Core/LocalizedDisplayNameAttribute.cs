using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsCAM.CommonResources;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal sealed class LocalizedDisplayNameAttribute : DisplayNameAttribute
    {
        private readonly string string_0;

        private readonly string string_1 = string.Empty;

        public override string DisplayName
        {
            get
            {
                ResourceManager resourceManager = DrawingPropertyText.ResourceManager;
                return resourceManager.GetString(string_0, Thread.CurrentThread.CurrentUICulture) + string_1;
            }
        }

        public LocalizedDisplayNameAttribute(string string2)
        {
            string_0 = string2;
        }

        public LocalizedDisplayNameAttribute(string string2, string string3)
        {
            string_0 = string2;
            string_1 = string3;
        }

        public string? String2 { get; }
        public string? String3 { get; }
    }
}
