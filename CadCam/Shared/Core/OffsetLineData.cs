using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class OffsetLineData
    {
        [CompilerGenerated]
        private LineTool lineTool_0;

        [CompilerGenerated]
        private double double_0;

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

        public double OffsetBy
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public UnitPoint OffsetSide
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
