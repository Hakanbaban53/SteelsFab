using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Core;
using System.Runtime.CompilerServices;
using System;

namespace SteelsCAM.CadCam.CAM.Lead
{
    internal class SelectedLeadPoint
    {
        [field: CompilerGenerated]
        public required LeadPoint OriginalLeadPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public LeadPoint? OriginalChildLeadPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required LeadPoint LeadPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public LeadPoint? ChildLeadPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        internal LeadPoint RequireChildLeadPoint()
        {
            return ChildLeadPoint ?? throw new InvalidOperationException("The selection has no child lead point.");
        }

        internal LeadPoint RequireOriginalChildLeadPoint()
        {
            return OriginalChildLeadPoint ?? throw new InvalidOperationException("The selection has no original child lead point.");
        }

        [field: CompilerGenerated]
        public IDrawObject? LeadObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsLeadOutSelected
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int LeadPointIndex
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int ChildLeadPointIndex
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public BevelCuttingType Type
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsOuterCloseShapeLead
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
