using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsFab.CommonResources;

namespace SteelsFab.CadCam.Shared.Core
{
    internal sealed class LocCategoryAttribute(string string0) : CategoryAttribute(string0)
    {
        public string String0 { get; } = string0;

        protected override string GetLocalizedString(string value)
        {
            ResourceManager resourceManager = DrawingPropertyText.ResourceManager;
            return resourceManager.GetString(value, Thread.CurrentThread.CurrentUICulture) ?? value;
        }
    }
}
