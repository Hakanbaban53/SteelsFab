using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class PartInfo : ICloneable
    {
        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private TimeSpan timeSpan_0;

        [CompilerGenerated]
        private double double_3;

        [CompilerGenerated]
        private string string_1;

        [CompilerGenerated]
        private string string_2;

        [CompilerGenerated]
        private string string_3;

        [CompilerGenerated]
        private List<PartInfo> list_0;

        [CompilerGenerated]
        private string string_4;

        public string Name
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public double Height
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

        public double Width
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

        public int Quantity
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

        public double NetWeight
        {
            [CompilerGenerated]
            get
            {
                return double_2;
            }
            [CompilerGenerated]
            set
            {
                double_2 = value;
            }
        }

        public TimeSpan CuttingTime
        {
            [CompilerGenerated]
            get
            {
                return timeSpan_0;
            }
            [CompilerGenerated]
            set
            {
                timeSpan_0 = value;
            }
        }

        public double Perimeter
        {
            [CompilerGenerated]
            get
            {
                return double_3;
            }
            [CompilerGenerated]
            set
            {
                double_3 = value;
            }
        }

        public string StrCirlceDiameters
        {
            [CompilerGenerated]
            get
            {
                return string_1;
            }
            [CompilerGenerated]
            set
            {
                string_1 = value;
            }
        }

        public string Note
        {
            [CompilerGenerated]
            get
            {
                return string_2;
            }
            [CompilerGenerated]
            set
            {
                string_2 = value;
            }
        }

        public string Note1
        {
            [CompilerGenerated]
            get
            {
                return string_3;
            }
            [CompilerGenerated]
            set
            {
                string_3 = value;
            }
        }

        public List<PartInfo> BevelParts
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public string ShapesImgFilePath
        {
            [CompilerGenerated]
            get
            {
                return string_4;
            }
            [CompilerGenerated]
            set
            {
                string_4 = value;
            }
        }

        public object Clone()
        {
            PartInfo partInfo = new();
            partInfo.Name = Name;
            partInfo.Height = Height;
            partInfo.Width = Width;
            partInfo.Quantity = Quantity;
            partInfo.NetWeight = NetWeight;
            partInfo.CuttingTime = CuttingTime;
            partInfo.Perimeter = Perimeter;
            partInfo.StrCirlceDiameters = StrCirlceDiameters;
            return partInfo;
        }
    }
}
