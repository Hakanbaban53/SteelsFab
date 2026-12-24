using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.ImportExport
{
    internal class CAngleData
    {
        [field: CompilerGenerated]
        public int Index
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double StartAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double EndAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsArc
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsChanged
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static List<CAngleData> CloneCAngleDataList(IReadOnlyList<CAngleData> list0)
        {
            List<CAngleData> list = [];
            System.ArgumentNullException.ThrowIfNull(list0);
            foreach (CAngleData item in list0)
            {
                list.Add(item.Clone());
            }
            return list;
        }

        public CAngleData Clone()
        {
            CAngleData cAngleData = new()
            {
                Index = Index,
                StartAngle = StartAngle,
                EndAngle = EndAngle,
                IsArc = IsArc,
                IsChanged = IsChanged
            };
            return cAngleData;
        }
    }
}
