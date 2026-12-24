using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    internal class CommonCutPartInfo : BasePartInfo
    {
        [ProtoMember(1, AsReference = true)]
        public List<CommonCutType>? CommonCutTypes { get; set; }

        public CommonCutPartInfo()
        {
        }

        public CommonCutPartInfo(CAMShapeTool camshapeTool0, Dictionary<IPartInfo, int> dictionary0)
        {
            base.ParentParts = dictionary0;
            ArgumentNullException.ThrowIfNull(dictionary0);
            foreach (KeyValuePair<IPartInfo, int> item in dictionary0)
            {
                if (item.Key.DependentParts == null)
                {
                    item.Key.DependentParts = [];
                }
                _ = item.Key.DependentParts.Add(this);
            }
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            string? data = camshapeTool0.Data as string;
            base.Title = camshapeTool0.ShapeName;
            base.Data = data;
            base.Part = camshapeTool0;
        }

        internal List<CommonCutType> RequireCommonCutTypes()
        {
            return CommonCutTypes ?? throw new InvalidOperationException("The part has no common cuts.");
        }

        public override void UpdateNestedPartQuantity(int quantity, int sheetRepeatCount)
        {
            base.UpdateNestedPartQuantity(quantity, sheetRepeatCount);
            foreach (KeyValuePair<IPartInfo, int> parentPart in this.RequireParentParts())
            {
                parentPart.Key.UpdateNestedPartQuantity(quantity * parentPart.Value, sheetRepeatCount);
            }
            PartPanelHelper.UpdateDependentPartsQuantities(this);
        }

        public override void UpdateTotalPartsQuantity()
        {
            int num = int.MaxValue;
            foreach (KeyValuePair<IPartInfo, int> parentPart in this.RequireParentParts())
            {
                if (parentPart.Key != null)
                {
                    IPartInfo key = parentPart.Key;
                    int val = key.TotalParts / parentPart.Value;
                    num = Math.Min(num, val);
                }
            }
            base.TotalParts = num;
            PartPanelHelper.UpdateDependentPartsQuantities(this);
        }

        public override void Inflect(int inflectQuantity)
        {
            base.Inflect(inflectQuantity);
            foreach (KeyValuePair<IPartInfo, int> parentPart in this.RequireParentParts())
            {
                parentPart.Key.Inflect(inflectQuantity);
            }
        }

        public override object Clone()
        {
            CommonCutPartInfo commonCutPartInfo = (CommonCutPartInfo)base.Clone();
            commonCutPartInfo.CommonCutTypes = [.. RequireCommonCutTypes().Select(commonCutType_0 => (CommonCutType)commonCutType_0.Clone())];
            return commonCutPartInfo;
        }

    }
}
