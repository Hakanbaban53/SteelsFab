using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class UpdateLeadPointInput : LeadPointInput
    {
        private UnitPoint unitPoint;

        public LeadPoint? OldLeadPoint { get; set; }

        public UnitPoint MousePoint
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public Configuration Configuration { get; set; }

        public UpdateLeadPointInput(IDrawObject? idrawObject1, CAMShapeTool? camshapeTool1, List<CAMShapeTool>? camShapeTools, LeadPointValidityInput leadPointValidityInput1, Func<bool>? func1, LeadPoint? leadPoint1, UnitPoint mousePoint, Configuration configuration1)
            : base(idrawObject1, camshapeTool1, camShapeTools, leadPointValidityInput1, func1)
        {
            MousePoint = mousePoint;
            OldLeadPoint = leadPoint1;
            Configuration = configuration1;
        }

        internal LeadPoint RequireOldLeadPoint()
        {
            return OldLeadPoint ?? throw new InvalidOperationException("The lead input has no existing lead point.");
        }
    }
}
