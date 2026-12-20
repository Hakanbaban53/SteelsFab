using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Insert : Entity
    {
        internal double Elevation { get; private set; }
        internal bool IsArray { get; private set; }

        [CompilerGenerated]
        private string string_3;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private double double_3;

        [CompilerGenerated]
        private double double_4;

        [CompilerGenerated]
        private double double_5;

        [CompilerGenerated]
        private double double_6;

        [CompilerGenerated]
        private double double_7;

        [CompilerGenerated]
        private double double_8;

        public string Block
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

        public double X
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

        public double Y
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

        public double ExtrusionX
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

        public double ExtrusionY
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

        public double ExtrusionZ
        {
            [CompilerGenerated]
            get
            {
                return double_4;
            }
            [CompilerGenerated]
            set
            {
                double_4 = value;
            }
        }

        public double XScale
        {
            [CompilerGenerated]
            get
            {
                return double_5;
            }
            [CompilerGenerated]
            set
            {
                double_5 = value;
            }
        }

        public double YScale
        {
            [CompilerGenerated]
            get
            {
                return double_6;
            }
            [CompilerGenerated]
            set
            {
                double_6 = value;
            }
        }

        public double ZScale
        {
            [CompilerGenerated]
            get
            {
                return double_7;
            }
            [CompilerGenerated]
            set
            {
                double_7 = value;
            }
        }

        public double RotationAngle
        {
            [CompilerGenerated]
            get
            {
                return double_8;
            }
            [CompilerGenerated]
            set
            {
                double_8 = value;
            }
        }

        public Insert(string string_4, double double_9, double double_10, string string_5, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17)
            : this(string_4, double_9, double_10, string_5)
        {
            method_5(new Data(210, double_11));
            method_5(new Data(220, double_12));
            method_5(new Data(230, double_13));
            method_5(new Data(41, double_14));
            method_5(new Data(42, double_15));
            method_5(new Data(43, double_16));
            method_5(new Data(50, double_17));
        }

        public Insert(string string_4, double double_9, double double_10, string string_5)
            : base(CommonEnums.eDXFSections.INSERT.ToString(), string_5)
        {
            dataAcceptanceList.AddRange(new int[16]
            {
                66, 2, 10, 20, 30, 41, 42, 43, 50, 70,
                71, 44, 45, 210, 220, 230
            });
            method_5(new Data(2, string_4));
            method_5(new Data(10, double_9));
            method_5(new Data(20, double_10));
        }

        public Insert(string string_4, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17)
        {
            data = null;
            elements = null;
            dataAcceptanceList = null;
            elementAcceptanceList = null;
            Block = string_4;
            X = double_9;
            Y = double_10;
            ExtrusionX = double_11;
            ExtrusionY = double_12;
            ExtrusionZ = double_13;
            XScale = double_14;
            YScale = double_15;
            ZScale = double_16;
            RotationAngle = double_17;
        }

        public static Insert DxfInsertRead(Reader reader)
        {
            string block = string.Empty;
            double x = 0, y = 0, z = 0, normalX = 0, normalY = 0, normalZ = 1;
            double scaleX = 1, scaleY = 1, scaleZ = 1, rotationDegrees = 0;
            bool isArray = false;
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.NextLineString.Trim();
                switch (reader.CurrentLineString)
                {
                    case "2": block = value; break;
                    case "10": x = ReadNumber(value); break;
                    case "20": y = ReadNumber(value); break;
                    case "30": z = ReadNumber(value); break;
                    case "41": scaleX = ReadNumber(value); break;
                    case "42": scaleY = ReadNumber(value); break;
                    case "43": scaleZ = ReadNumber(value); break;
                    case "50": rotationDegrees = ReadNumber(value); break;
                    case "70":
                    case "71": isArray |= ReadNumber(value) != 1; break;
                    case "210": normalX = ReadNumber(value); break;
                    case "220": normalY = ReadNumber(value); break;
                    case "230": normalZ = ReadNumber(value); break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            return new Insert(block, x, y, normalX, normalY, normalZ, scaleX, scaleY, scaleZ, rotationDegrees)
            {
                Elevation = z,
                IsArray = isArray
            };

            double ReadNumber(string value) => reader.ReadFiniteCoordinate("INSERT", value);
        }

    }
}
