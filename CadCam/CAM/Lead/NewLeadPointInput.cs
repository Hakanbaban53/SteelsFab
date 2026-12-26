using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class NewLeadPointInput : LeadPointInput
    {
        public Configuration Configuration { get; set; }

        public bool CanGenerateLeadOppositeToCuttingStrategy { get; set; }

        public CommonEnums.LeadLocationStrategy LeadLocationStrategy { get; set; }

        public bool CanUseAlternativeLeadSettings { get; set; }

        public NewLeadPointInput(IDrawObject? idrawObject1, CAMShapeTool? camshapeTool1, List<CAMShapeTool>? camShapeTools, LeadPointValidityInput leadPointValidityInput1, Func<bool>? func1, Configuration configuration1)
            : base(idrawObject1, camshapeTool1, camShapeTools, leadPointValidityInput1, func1)
        {
            Configuration = configuration1;
            BevelType = BevelCuttingType.Side;
            ArgumentNullException.ThrowIfNull(configuration1);
            CanGenerateLeadOppositeToCuttingStrategy = configuration1.IsLaserMachine && configuration1.GenerateLeadOppositeToCuttingStrategy;
            LeadLocationStrategy = CuttingOrderHelper.GetDefaultLeadLocation();
        }

        public LeadSettings GetLeadSettings()
        {
            return !CanUseAlternativeLeadSettings ? Configuration.DefaultLeadSettings : Configuration.AlternativeLeadSettings;
        }
    }
}
