using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsCAM.CommonResources;

namespace SteelsCAM.CadCam
{
    public class LocalizedDescriptionAttribute : DescriptionAttribute
    {
        private readonly string string_0;

        public override string Description
        {
            get
            {
                ResourceManager resourceManager = Property.ResourceManager;
                return resourceManager.GetString(string_0, Thread.CurrentThread.CurrentUICulture);
            }
        }

        public LocalizedDescriptionAttribute(string string_1)
        {
            string_0 = string_1;
        }
    }
}
