using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class SelectedLeadPoint
    {
        public required LeadPoint OriginalLeadPoint { get; set; }

        public LeadPoint? OriginalChildLeadPoint { get; set; }

        public required LeadPoint LeadPoint { get; set; }

        public LeadPoint? ChildLeadPoint { get; set; }

        internal LeadPoint RequireChildLeadPoint()
        {
            return ChildLeadPoint ?? throw new InvalidOperationException("The selection has no child lead point.");
        }

        internal LeadPoint RequireOriginalChildLeadPoint()
        {
            return OriginalChildLeadPoint ?? throw new InvalidOperationException("The selection has no original child lead point.");
        }

        public IDrawObject? LeadObject { get; set; }

        public bool IsLeadOutSelected { get; set; }

        public int LeadPointIndex { get; set; }

        public int ChildLeadPointIndex { get; set; }

        public BevelCuttingType Type { get; set; }

        public bool IsOuterCloseShapeLead { get; set; }
    }
}
