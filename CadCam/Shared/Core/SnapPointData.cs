using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class SnapPointData
    {
        [CompilerGenerated]
        private CommonEnums.SnapPointMode snapPointMode_0;

        [CompilerGenerated]
        private ISnapPoint isnapPoint_0;

        public CommonEnums.SnapPointMode Mode
        {
            [CompilerGenerated]
            get
            {
                return snapPointMode_0;
            }
            [CompilerGenerated]
            set
            {
                snapPointMode_0 = value;
            }
        }

        public ISnapPoint SnapPoint
        {
            [CompilerGenerated]
            get
            {
                return isnapPoint_0;
            }
            [CompilerGenerated]
            set
            {
                isnapPoint_0 = value;
            }
        }
    }
}
