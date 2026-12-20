using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class TransitLoopDetail
    {
        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        [CompilerGenerated]
        private IDrawObject idrawObject_1;

        [CompilerGenerated]
        private LoopSetting loopSetting_0;

        public IDrawObject CurrentObject
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_0;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_0 = value;
            }
        }

        public IDrawObject NextObject
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_1;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_1 = value;
            }
        }

        public LoopSetting LoopSetting
        {
            [CompilerGenerated]
            get
            {
                return loopSetting_0;
            }
            [CompilerGenerated]
            set
            {
                loopSetting_0 = value;
            }
        }
    }
}
