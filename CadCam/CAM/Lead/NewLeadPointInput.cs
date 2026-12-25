using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class NewLeadPointInput : LeadPointInput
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

        public NewLeadPointInput(IDrawObject? idrawObject1, CAMShapeTool? camshapeTool1, List<CAMShapeTool>? list1, LeadPointValidityInput leadPointValidityInput1, Func<bool>? func1, Configuration configuration1)
            : base(idrawObject1, camshapeTool1, list1, leadPointValidityInput1, func1)
        {
            Configuration = configuration1;
            BevelType = BevelCuttingType.Side;
            ArgumentNullException.ThrowIfNull(configuration1);
            CanGenerateLeadOppositeToCuttingStrategy = CuttingOrderHelper.Smethod33(configuration1.IsLaserMachine, configuration1.GenerateLeadOppositeToCuttingStrategy);
            LeadLocationStrategy = CuttingOrderHelper.Smethod34();
        }

        public LeadSettings GetLeadSettings()
        {
            return !CanUseAlternativeLeadSettings ? Configuration.DefaultLeadSettings : Configuration.AlternativeLeadSettings;
        }
    }
}
