using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    public class SinglePartInfo : BasePartInfo
    {
        [NonSerialized]
        private ExtraInfo mExtraInfo;

        [ProtoMember(1, AsReference = true)]
        public IDrawObject RealPart { get; set; }

        [ProtoMember(2)]
        public new int TotalParts
        {
            get
            {
                return base.TotalParts;
            }
            set
            {
                base.TotalParts = value;
                UpdateTotalPartsQuantity();
            }
        }

        [ProtoMember(3)]
        public ExtraInfo ExtraInfo
        {
            get
            {
                return mExtraInfo;
            }
            set
            {
                mExtraInfo = value;
            }
        }

        public bool ShouldSerializeExtraInfo() =>
            !string.IsNullOrEmpty(ExtraInfo?.Note) || !string.IsNullOrEmpty(ExtraInfo?.Note1);

        public SinglePartInfo()
        {
            mExtraInfo = new ExtraInfo();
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
