using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Parts
{
    [ProtoContract]
    internal class GroupedPartInfo : BasePartInfo
    {
        [ProtoMember(1, AsReference = true)]
        private List<IDrawObject>? _parts;

        public List<IDrawObject>? Parts
        {
            get => _parts;
            set
            {
                _parts = value;
                RaisePropertyChanged(nameof(Parts));
                RaisePropertyChanged(nameof(PreviewParts));
            }
        }

        public override List<IDrawObject>? PreviewParts => Parts;

        public GroupedPartInfo()
        {
        }

        public GroupedPartInfo(string path, Dictionary<IPartInfo, int> parentParts)
        {
            base.ParentParts = parentParts;
            ArgumentNullException.ThrowIfNull(parentParts);
            foreach (KeyValuePair<IPartInfo, int> item in parentParts)
            {
                if (item.Key.DependentParts == null)
                {
                    item.Key.DependentParts = [];
                }
                if (item.Key is SinglePartInfo)
                {
                    _ = item.Key.DependentParts.Add(this);
                }
            }
            List<CAMShapeTool>? list = CCAImportExport.OpenCamShapes(path);
            if (list != null)
            {
                Parts = [.. list.Cast<IDrawObject>()];
                base.Title = Path.GetFileNameWithoutExtension(path);
                base.Data = path;
            }
        }

        internal List<IDrawObject> RequireParts()
        {
            return Parts ?? throw new InvalidOperationException("The group has no parts.");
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
            int num = 0;
            foreach (KeyValuePair<IPartInfo, int> parentPart in this.RequireParentParts())
            {
                if (parentPart.Key != null)
                {
                    IPartInfo key = parentPart.Key;
                    int possibleCount = (key.RemainingParts + parentPart.Value) / parentPart.Value;
                    if (num > possibleCount || num == -1)
                    {
                        num = possibleCount;
                    }
                }
            }
            base.TotalParts = num;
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
            GroupedPartInfo groupedPartInfo = (GroupedPartInfo)base.Clone();
            groupedPartInfo.Parts = [];
            groupedPartInfo.Parts.AddRange(RequireParts());
            return groupedPartInfo;
        }
    }
}
