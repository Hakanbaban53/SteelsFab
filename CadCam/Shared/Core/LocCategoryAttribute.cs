using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsCAM.CommonResources;

namespace SteelsCAM.CadCam
{
    public sealed class LocCategoryAttribute(string string0) : CategoryAttribute(string0)
    {
        protected override string GetLocalizedString(string value)
        {
            ResourceManager resourceManager = DrawingPropertyText.ResourceManager;
            return resourceManager.GetString(value, Thread.CurrentThread.CurrentUICulture);
        }

        public string String0 { get; }
    }
}
