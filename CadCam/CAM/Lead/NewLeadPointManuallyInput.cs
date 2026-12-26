using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class NewLeadPointManuallyInput : NewLeadPointInput
    {
        private UnitPoint unitPoint;

        public UnitPoint MousePoint
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public NewLeadPointManuallyInput(IDrawObject? drawObject, CAMShapeTool? camShapeTool, List<CAMShapeTool>? camShapeTools, LeadPointValidityInput leadPointValidityInput, Func<bool>? func, Configuration configuration, UnitPoint mousePoint)
            : base(drawObject, camShapeTool, camShapeTools, leadPointValidityInput, func, configuration)
        {
            MousePoint = mousePoint;
        }
    }
}
