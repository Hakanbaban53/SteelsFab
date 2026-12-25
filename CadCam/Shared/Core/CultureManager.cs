using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CultureManager
    {
        [field: CompilerGenerated]
        private CultureInfo? Culture
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private CultureInfo? UICulture
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
