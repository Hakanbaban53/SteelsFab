using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class CommonCutCombination
    {
        [CompilerGenerated]
        private CAMShapeTool camshapeTool_0;

        [CompilerGenerated]
        private LineTool lineTool_0;

        [CompilerGenerated]
        private CAMShapeTool camshapeTool_1;

        [CompilerGenerated]
        private LineTool lineTool_1;

        public CAMShapeTool SelectedCamShape
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_0 = value;
            }
        }

        public LineTool SelectedLine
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

        public CAMShapeTool DestinationCamShape
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_1;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_1 = value;
            }
        }

        public LineTool DestinationLine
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
    }
}
