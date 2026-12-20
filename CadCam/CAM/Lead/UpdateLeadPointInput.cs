using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class UpdateLeadPointInput : LeadPointInput
    {
        [CompilerGenerated]
        private LeadPoint leadPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private Configuration configuration_0;

        public LeadPoint OldLeadPoint
        {
            [CompilerGenerated]
            get
            {
                return leadPoint_0;
            }
            [CompilerGenerated]
            set
            {
                leadPoint_0 = value;
            }
        }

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

        public Configuration Configuration
        {
            [CompilerGenerated]
            get
            {
                return configuration_0;
            }
            [CompilerGenerated]
            set
            {
                configuration_0 = value;
            }
        }

        public UpdateLeadPointInput(IDrawObject idrawObject_1, CAMShapeTool camshapeTool_1, List<CAMShapeTool> list_1, LeadPointValidityInput leadPointValidityInput_1, Func<bool> func_1, LeadPoint leadPoint_1, UnitPoint unitPoint_1, Configuration configuration_1)
            : base(idrawObject_1, camshapeTool_1, list_1, leadPointValidityInput_1, func_1)
        {
            MousePoint = unitPoint_1;
            OldLeadPoint = leadPoint_1;
            Configuration = configuration_1;
        }
    }
}
