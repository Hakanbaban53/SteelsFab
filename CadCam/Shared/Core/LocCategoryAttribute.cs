using System.ComponentModel;
using System.Resources;
using System.Threading;
using SteelsFab.CommonResources;

namespace SteelsFab.CadCam.Shared.Core
{
    internal sealed class LocCategoryAttribute(string categoryKey) : CategoryAttribute(categoryKey)
    {
        public string CategoryKey { get; } = categoryKey;

        protected override string GetLocalizedString(string value)
        {
            ResourceManager resourceManager = DrawingPropertyText.ResourceManager;
            return resourceManager.GetString(value, Thread.CurrentThread.CurrentUICulture) ?? value;
        }
    }
}
