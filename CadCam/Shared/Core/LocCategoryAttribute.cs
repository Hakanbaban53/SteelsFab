using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsCAM.CommonResources;

namespace SteelsCAM.CadCam
{
    public class LocCategoryAttribute(string string_0) : CategoryAttribute(string_0)
    {
        protected override string GetLocalizedString(string value)
        {
            ResourceManager resourceManager = Property.ResourceManager;
            return resourceManager.GetString(value, Thread.CurrentThread.CurrentUICulture);
        }
    }
}
