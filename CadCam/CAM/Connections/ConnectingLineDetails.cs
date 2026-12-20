using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class ConnectingLineDetails
    {
        [CompilerGenerated]
        private LineTool lineTool_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        public LineTool Line
        {
            [CompilerGenerated]
            get
            {
                return lineTool_0;
            }
            [CompilerGenerated]
            set
            {
                lineTool_0 = value;
            }
        }

        public UnitPoint MidPoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }
    }
}
