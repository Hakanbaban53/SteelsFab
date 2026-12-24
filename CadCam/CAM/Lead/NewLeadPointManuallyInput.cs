using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    internal class NewLeadPointManuallyInput : NewLeadPointInput
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        public UnitPoint MousePoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        public NewLeadPointManuallyInput(IDrawObject? idrawObject1, CAMShapeTool? camshapeTool1, List<CAMShapeTool>? list1, LeadPointValidityInput leadPointValidityInput1, Func<bool>? func1, Configuration configuration1, UnitPoint unitPoint1)
            : base(idrawObject1, camshapeTool1, list1, leadPointValidityInput1, func1, configuration1)
        {
            MousePoint = unitPoint1;
        }
    }
}
