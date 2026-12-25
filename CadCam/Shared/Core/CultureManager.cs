using System.Globalization;
using System.Threading;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CultureManager
    {
        private CultureInfo? Culture { get; set; }

        private CultureInfo? UICulture { get; set; }

        public void SetCultureToEnUS()
        {
            Culture = Thread.CurrentThread.CurrentCulture;
            UICulture = Thread.CurrentThread.CurrentUICulture;
            CultureInfo cultureInfo = new("en-US");
            Thread.CurrentThread.CurrentCulture = cultureInfo;
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
        }

        public void ResetCulture()
        {
            if (Culture != null)
            {
                Thread.CurrentThread.CurrentCulture = Culture;
                Culture = null;
            }
            if (UICulture != null)
            {
                Thread.CurrentThread.CurrentUICulture = UICulture;
                UICulture = null;
            }
        }
    }
}
