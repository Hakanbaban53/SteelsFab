using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class NewLeadPointInput : LeadPointInput
    {
        [field: CompilerGenerated]
        public Configuration Configuration
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool CanGenerateLeadOppositeToCuttingStrategy
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.LeadLocationStrategy LeadLocationStrategy
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool CanUseAlternativeLeadSettings
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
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
            return !CanUseAlternativeLeadSettings ? Configuration.DefaultLeadSettings : Configuration.AlternativeLeadSettings;
        }
    }
}
