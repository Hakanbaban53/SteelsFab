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

        public NewLeadPointManuallyInput(IDrawObject? idrawObject1, CAMShapeTool? camshapeTool1, List<CAMShapeTool>? camShapeTools, LeadPointValidityInput leadPointValidityInput1, Func<bool>? func1, Configuration configuration1, UnitPoint mousePoint)
            : base(idrawObject1, camshapeTool1, camShapeTools, leadPointValidityInput1, func1, configuration1)
        {
            MousePoint = mousePoint;
        }
    }
}
