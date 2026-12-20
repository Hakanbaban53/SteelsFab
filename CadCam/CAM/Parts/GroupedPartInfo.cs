using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    public class GroupedPartInfo : BasePartInfo
    {
        [ProtoMember(1, AsReference = true)]
        private List<IDrawObject> _parts;

        public List<IDrawObject> Parts
        {
            get
            {
                return _parts;
            }
            set
            {
                _parts = value;
                RaisePropertyChanged(nameof(Parts));
                RaisePropertyChanged(nameof(PreviewParts));
            }
        }

        public override List<IDrawObject> PreviewParts => Parts;

        public GroupedPartInfo()
        {
        }

        public GroupedPartInfo(string string_0, Dictionary<IPartInfo, int> dictionary_0)
        {
            base.ParentParts = dictionary_0;
            foreach (KeyValuePair<IPartInfo, int> item in dictionary_0)
            {
                if (item.Key.DependentParts == null)
                {
                    item.Key.DependentParts = new HashSet<IPartInfo>();
                }
                if (item.Key is SinglePartInfo)
                {
                    item.Key.DependentParts.Add(this);
                }
            }
            List<CAMShapeTool> list = new CCAImportExport().OpenCamShapes(string_0);
            if (list != null)
            {
                Parts = list.Cast<IDrawObject>().ToList();
                base.Title = Path.GetFileNameWithoutExtension(string_0);
                base.Data = string_0;
            }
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
            int num = 0;
            foreach (KeyValuePair<IPartInfo, int> parentPart in ParentParts)
            {
                if (parentPart.Key != null)
                {
                    IPartInfo key = parentPart.Key;
                    int num2 = (key.RemainingParts + parentPart.Value) / parentPart.Value;
                    if (num > num2 || num == -1)
                    {
                        num = num2;
                    }
                }
            }
            base.TotalParts = num;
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
            GroupedPartInfo groupedPartInfo = base.Clone() as GroupedPartInfo;
            groupedPartInfo.Parts = new List<IDrawObject>();
            groupedPartInfo.Parts.AddRange(Parts);
            return groupedPartInfo;
        }
    }
}
