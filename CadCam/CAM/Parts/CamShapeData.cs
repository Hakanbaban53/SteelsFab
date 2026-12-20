using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class CamShapeData
    {
        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private CloseShapeTool closeShapeTool_0;

        public bool IsParentSet
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public double Area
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

        public CloseShapeTool CloseShape
        {
            [CompilerGenerated]
            get
            {
                return closeShapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                closeShapeTool_0 = value;
            }
        }
    }
}
