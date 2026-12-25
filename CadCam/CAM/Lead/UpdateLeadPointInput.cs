using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class UpdateLeadPointInput : LeadPointInput
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        public LeadPoint? OldLeadPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UnitPoint MousePoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        [field: CompilerGenerated]
        public Configuration Configuration
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UpdateLeadPointInput(IDrawObject? idrawObject1, CAMShapeTool? camshapeTool1, List<CAMShapeTool>? list1, LeadPointValidityInput leadPointValidityInput1, Func<bool>? func1, LeadPoint? leadPoint1, UnitPoint unitPoint1, Configuration configuration1)
            : base(idrawObject1, camshapeTool1, list1, leadPointValidityInput1, func1)
        {
            MousePoint = unitPoint1;
            OldLeadPoint = leadPoint1;
            Configuration = configuration1;
        }

        internal LeadPoint RequireOldLeadPoint()
        {
            return OldLeadPoint ?? throw new InvalidOperationException("The lead input has no existing lead point.");
        }
    }
}
