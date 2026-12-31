using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using SteelsFab.Localization;

namespace SteelsFab.CadCam
{
    /// <summary>Changes the resources of a control in one step.</summary>
    internal static class ControlResources
    {
        /// <summary>
        /// Sets every value before the control hears of the change. Each single assignment makes every
        /// control below look its resources up again, which stalled windows that set hundreds of texts.
        /// </summary>
        internal static void SetResources(this Control control, IEnumerable<KeyValuePair<object, object?>> values)
        {
            if (control.Resources is not ResourceDictionary resources)
            {
                control.Resources = resources = [];
            }

            resources.SetItems(values);
        }

        /// <summary>Sets the translation of each key, under the key itself.</summary>
        internal static void SetTexts(this Control control, params string[] keys)
        {
            control.SetResources(keys.Select(key => new KeyValuePair<object, object?>(key, LocalizedText.GetRequired(key))));
        }
    }
}
