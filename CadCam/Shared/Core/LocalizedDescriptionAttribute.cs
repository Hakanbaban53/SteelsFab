using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsCAM.CommonResources;

namespace SteelsCAM.CadCam
{
    public class LocalizedDescriptionAttribute(string string_1) : DescriptionAttribute
    {
        private readonly string string_0 = string_1;

        public override string Description
        {
            get
            {
                ResourceManager resourceManager = Property.ResourceManager;
                return resourceManager.GetString(string_0, Thread.CurrentThread.CurrentUICulture);
            }
        }
    }
}
