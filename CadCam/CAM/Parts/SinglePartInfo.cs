using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Parts
{
    [ProtoContract]
    internal class SinglePartInfo : BasePartInfo
    {
        [ProtoMember(1, AsReference = true)]
        public IDrawObject? RealPart { get; set; }

        [ProtoMember(2)]
        public new int TotalParts
        {
            get => base.TotalParts;
            set
            {
                base.TotalParts = value;
                UpdateTotalPartsQuantity();
            }
        }

        [field: NonSerialized]
        [ProtoMember(3)]
        [LegacyName("mExtraInfo")]
        public ExtraInfo ExtraInfo { get; set; }

        public bool ShouldSerializeExtraInfo()
        {
            return !string.IsNullOrEmpty(ExtraInfo?.Note) || !string.IsNullOrEmpty(ExtraInfo?.Note1);
        }

        public SinglePartInfo()
        {
            ExtraInfo = new ExtraInfo();
        }

        public override object Clone()
        {
            SinglePartInfo clone = (SinglePartInfo)base.Clone();
            clone.RealPart = RealPart?.Clone();
            clone.ExtraInfo = new ExtraInfo { Note = ExtraInfo?.Note, Note1 = ExtraInfo?.Note1 };
            clone.Exclude = Exclude;
            clone.IsVisible = IsVisible;
            return clone;
        }

        public override void UpdateTotalPartsQuantity()
        {
            PartPanelHelper.UpdateDependentPartsQuantities(this);
        }
    }
}
