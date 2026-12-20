using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class NewLeadPointManuallyInput : NewLeadPointInput
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        public UnitPoint MousePoint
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

        public NewLeadPointManuallyInput(IDrawObject idrawObject_1, CAMShapeTool camshapeTool_1, List<CAMShapeTool> list_1, LeadPointValidityInput leadPointValidityInput_1, Func<bool> func_1, Configuration configuration_1, UnitPoint unitPoint_1)
            : base(idrawObject_1, camshapeTool_1, list_1, leadPointValidityInput_1, func_1, configuration_1)
        {
            MousePoint = unitPoint_1;
        }
    }
}
