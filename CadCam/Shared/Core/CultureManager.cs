using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;

namespace SteelsCAM.CadCam
{
    public class CultureManager
    {
        [CompilerGenerated]
        private CultureInfo cultureInfo_0;

        [CompilerGenerated]
        private CultureInfo cultureInfo_1;

        private CultureInfo Culture
        {
            [CompilerGenerated]
            get
            {
                return cultureInfo_0;
            }
            [CompilerGenerated]
            set
            {
                cultureInfo_0 = value;
            }
        }

        private CultureInfo UICulture
        {
            [CompilerGenerated]
            get
            {
                return cultureInfo_1;
            }
            [CompilerGenerated]
            set
            {
                cultureInfo_1 = value;
            }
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
