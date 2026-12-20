using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class NewLeadPointInput : LeadPointInput
    {
        [CompilerGenerated]
        private Configuration configuration_0;

        [CompilerGenerated]
        private bool bool_2;

        [CompilerGenerated]
        private CommonEnums.LeadLocationStrategy leadLocationStrategy_0;

        [CompilerGenerated]
        private bool bool_3;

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

        public bool CanGenerateLeadOppositeToCuttingStrategy
        {
            [CompilerGenerated]
            get
            {
                return bool_2;
            }
            [CompilerGenerated]
            set
            {
                bool_2 = value;
            }
        }

        public CommonEnums.LeadLocationStrategy LeadLocationStrategy
        {
            [CompilerGenerated]
            get
            {
                return leadLocationStrategy_0;
            }
            [CompilerGenerated]
            set
            {
                leadLocationStrategy_0 = value;
            }
        }

        public bool CanUseAlternativeLeadSettings
        {
            [CompilerGenerated]
            get
            {
                return bool_3;
            }
            [CompilerGenerated]
            set
            {
                bool_3 = value;
            }
        }

        public NewLeadPointInput(IDrawObject idrawObject_1, CAMShapeTool camshapeTool_1, List<CAMShapeTool> list_1, LeadPointValidityInput leadPointValidityInput_1, Func<bool> func_1, Configuration configuration_1)
            : base(idrawObject_1, camshapeTool_1, list_1, leadPointValidityInput_1, func_1)
        {
            Configuration = configuration_1;
            BevelType = BevelCuttingType.Side;
            CanGenerateLeadOppositeToCuttingStrategy = CuttingOrderHelper.smethod_33(configuration_1.IsLaserMachine, configuration_1.GenerateLeadOppositeToCuttingStrategy);
            LeadLocationStrategy = CuttingOrderHelper.smethod_34();
        }

        public LeadSettings GetLeadSettings()
        {
            if (!CanUseAlternativeLeadSettings)
            {
                return Configuration.DefaultLeadSettings;
            }
            return Configuration.AlternativeLeadSettings;
        }
    }
}
