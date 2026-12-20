using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsCAM.CommonResources;

namespace SteelsCAM.CadCam
{
    public class LocalizedDisplayNameAttribute : DisplayNameAttribute
    {
        private readonly string string_0;

        private readonly string string_1 = string.Empty;

        public override string DisplayName
        {
            get
            {
                ResourceManager resourceManager = Property.ResourceManager;
                return resourceManager.GetString(string_0, Thread.CurrentThread.CurrentUICulture) + string_1;
            }
        }

        public LocalizedDisplayNameAttribute(string string_2)
        {
            string_0 = string_2;
        }

        public LocalizedDisplayNameAttribute(string string_2, string string_3)
        {
            string_0 = string_2;
            string_1 = string_3;
        }
    }
}
