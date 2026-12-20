using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    public class CommonCutPartInfo : BasePartInfo
    {
        [ProtoMember(1, AsReference = true)]
        public List<CommonCutType> CommonCutTypes { get; set; }

        public CommonCutPartInfo()
        {
        }

        public CommonCutPartInfo(CAMShapeTool camshapeTool_0, Dictionary<IPartInfo, int> dictionary_0)
        {
            base.ParentParts = dictionary_0;
            foreach (KeyValuePair<IPartInfo, int> item in dictionary_0)
            {
                if (item.Key.DependentParts == null)
                {
                    item.Key.DependentParts = new HashSet<IPartInfo>();
                }
                item.Key.DependentParts.Add(this);
            }
            string data = camshapeTool_0.Data as string;
            base.Title = camshapeTool_0.ShapeName;
            base.Data = data;
            base.Part = camshapeTool_0;
        }

        public override void UpdateNestedPartQuantity(int quantity, int sheetRepeatCount)
        {
            base.UpdateNestedPartQuantity(quantity, sheetRepeatCount);
            foreach (KeyValuePair<IPartInfo, int> parentPart in ParentParts)
            {
                parentPart.Key.UpdateNestedPartQuantity(quantity * parentPart.Value, sheetRepeatCount);
            }
            PartPanelHelper.UpdateDependentPartsQuantities(this);
        }

        public override void UpdateTotalPartsQuantity()
        {
            int num = int.MaxValue;
            foreach (KeyValuePair<IPartInfo, int> parentPart in ParentParts)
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
            foreach (KeyValuePair<IPartInfo, int> parentPart in ParentParts)
            {
                parentPart.Key.Inflect(inflectQuantity);
            }
        }

        public override object Clone()
        {
            CommonCutPartInfo commonCutPartInfo = base.Clone() as CommonCutPartInfo;
            commonCutPartInfo.CommonCutTypes = CommonCutTypes.Select((CommonCutType commonCutType_0) => commonCutType_0.Clone() as CommonCutType).ToList();
            return commonCutPartInfo;
        }

    }
}
