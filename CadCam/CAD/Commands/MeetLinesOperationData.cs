using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class MeetLinesOperationData
    {
        [CompilerGenerated]
        private LineTool lineTool_0;

        [CompilerGenerated]
        private LineTool lineTool_1;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        public LineTool FirstLine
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

        public LineTool SecondLine
        {
            [CompilerGenerated]
            get
            {
                return lineTool_1;
            }
            [CompilerGenerated]
            set
            {
                lineTool_1 = value;
            }
        }

        public UnitPoint FirstLinePoint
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

        public UnitPoint SecondLinePoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_1;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_1 = value;
            }
        }
    }
}
