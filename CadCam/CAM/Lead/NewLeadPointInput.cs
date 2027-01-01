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

        public NewLeadPointInput(IDrawObject? drawObject, CAMShapeTool? camShapeTool, IReadOnlyList<CAMShapeTool>? camShapeTools, LeadPointValidityInput leadPointValidityInput, Func<bool>? func, Configuration configuration)
            : base(drawObject, camShapeTool, camShapeTools, leadPointValidityInput, func)
        {
            Configuration = configuration;
            BevelType = BevelCuttingType.Side;
            ArgumentNullException.ThrowIfNull(configuration);
            CanGenerateLeadOppositeToCuttingStrategy = configuration.IsLaserMachine && configuration.GenerateLeadOppositeToCuttingStrategy;
            LeadLocationStrategy = CuttingOrderHelper.GetDefaultLeadLocation();
        }

        public LeadSettings GetLeadSettings()
        {
            return !CanUseAlternativeLeadSettings ? Configuration.DefaultLeadSettings : Configuration.AlternativeLeadSettings;
        }
    }
}
