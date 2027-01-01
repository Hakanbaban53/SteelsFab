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

        public UpdateLeadPointInput(IDrawObject? drawObject, CAMShapeTool? camShapeTool, IReadOnlyList<CAMShapeTool>? camShapeTools, LeadPointValidityInput leadPointValidityInput, Func<bool>? func, LeadPoint? leadPoint, UnitPoint mousePoint, Configuration configuration)
            : base(drawObject, camShapeTool, camShapeTools, leadPointValidityInput, func)
        {
            MousePoint = mousePoint;
            OldLeadPoint = leadPoint;
            Configuration = configuration;
        }

        internal LeadPoint RequireOldLeadPoint()
        {
            return OldLeadPoint ?? throw new InvalidOperationException("The lead input has no existing lead point.");
        }
    }
}
