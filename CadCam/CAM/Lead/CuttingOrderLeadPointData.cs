using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class CuttingOrderLeadPointData
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private CloseShapeTool closeShapeTool_0;

        public UnitPoint LeadPoint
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

        public CuttingOrderLeadPointData(UnitPoint unitPoint_1, CloseShapeTool closeShapeTool_1)
        {
            LeadPoint = unitPoint_1;
            CloseShape = closeShapeTool_1;
        }
    }
}
