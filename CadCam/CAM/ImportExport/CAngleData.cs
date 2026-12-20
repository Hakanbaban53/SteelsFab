using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ImportExport
{
    public class CAngleData
    {
        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private bool bool_1;

        public int Index
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public double StartAngle
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public double EndAngle
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        public bool IsArc
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public bool IsChanged
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        public static List<CAngleData> CloneCAngleDataList(List<CAngleData> list_0)
        {
            List<CAngleData> list = new();
            foreach (CAngleData item in list_0)
            {
                list.Add(item.Clone());
            }
            return list;
        }

        public CAngleData Clone()
        {
            CAngleData cAngleData = new();
            cAngleData.Index = Index;
            cAngleData.StartAngle = StartAngle;
            cAngleData.EndAngle = EndAngle;
            cAngleData.IsArc = IsArc;
            cAngleData.IsChanged = IsChanged;
            return cAngleData;
        }
    }
}
