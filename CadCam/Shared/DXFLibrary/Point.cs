using System.Globalization;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Point : Entity
    {
        [CompilerGenerated]
        private short short_0;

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

        public short Color
        {
            [CompilerGenerated]
            get
            {
                return short_0;
            }
            [CompilerGenerated]
            set
            {
                short_0 = value;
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

        public double Thickness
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

        public double ExtrusionX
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

        public double ExtrusionY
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

        public double ExtrusionZ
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

        public Point(string string_3, double double_6, double double_7, double double_8, short short_1, double double_9, double double_10, double double_11)
            : this(string_3, double_6, double_7, double_8, short_1)
        {
            method_5(new Data(210, double_9));
            method_5(new Data(220, double_10));
            method_5(new Data(230, double_11));
        }

        public Point(string string_3, double double_6, double double_7, double double_8, short short_1)
            : base(CommonEnums.eDXFSections.POINT.ToString(), string_3)
        {
            dataAcceptanceList.AddRange(new int[8] { 39, 10, 20, 30, 50, 210, 220, 230 });
            AddReplace(10, double_6);
            AddReplace(20, double_7);
            AddReplace(39, double_8);
            AddReplace(62, short_1);
        }

        public Point(double double_6, double double_7, double double_8, short short_1, double double_9, double double_10, double double_11)
        {
            data = null;
            elements = null;
            dataAcceptanceList = null;
            elementAcceptanceList = null;
            X = double_6;
            Y = double_7;
            Thickness = double_8;
            Color = short_1;
            ExtrusionX = double_9;
            ExtrusionY = double_10;
            ExtrusionZ = double_11;
        }

        public static Point DxfPointRead(Reader reader)
        {
            const string entity = "POINT";
            int line = reader.FileLineNumber;
            double? x = null, y = null;
            double nx = 0, ny = 0, nz = 1;
            short color = 0;
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.NextLineString;
                switch (reader.CurrentLineString)
                {
                    case "10": x = reader.ReadFiniteCoordinate(entity, value); break;
                    case "20": y = reader.ReadFiniteCoordinate(entity, value); break;
                    case "30":
                    case "39":
                        reader.RequireZeroDepth(entity, value);
                        break;
                    case "62": color = short.Parse(value, CultureInfo.InvariantCulture); break;
                    case "210": nx = reader.ReadFiniteCoordinate(entity, value); break;
                    case "220": ny = reader.ReadFiniteCoordinate(entity, value); break;
                    case "230": nz = reader.ReadFiniteCoordinate(entity, value); break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            if (!x.HasValue || !y.HasValue)
            {
                throw Reader.InvalidCoordinate(entity, line, x.HasValue ? "Y" : "X");
            }

            if (nx == 0 && ny == 0 && nz == 0)
            {
                throw Reader.InvalidCoordinate(entity, line, "(0, 0, 0)");
            }

            return new Point(x.Value, y.Value, 0, color, nx, ny, nz);
        }
    }
}
