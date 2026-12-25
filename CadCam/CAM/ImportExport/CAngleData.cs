using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.ImportExport
{
    internal class CAngleData
    {
        public int Index { get; set; }

        public double StartAngle { get; set; }

        public double EndAngle { get; set; }

        public bool IsArc { get; set; }

        public bool IsChanged { get; set; }

        public static List<CAngleData> CloneCAngleDataList(IReadOnlyList<CAngleData> cAngleDatas)
        {
            List<CAngleData> list = [];
            System.ArgumentNullException.ThrowIfNull(cAngleDatas);
            foreach (CAngleData item in cAngleDatas)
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
