using SteelsCAM.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    internal class CuttingOrderLeadPointData
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        public UnitPoint LeadPoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        [field: CompilerGenerated]
        public CloseShapeTool CloseShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CuttingOrderLeadPointData(UnitPoint unitPoint1, CloseShapeTool closeShapeTool1)
        {
            LeadPoint = unitPoint1;
            CloseShape = closeShapeTool1;
        }
    }
}
