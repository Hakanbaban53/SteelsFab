using System.Globalization;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Line : Entity
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private double double_3;

        [CompilerGenerated]
        private short short_0;

        public double StartX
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

        public double StartY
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

        public double EndX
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

        public double EndY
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

        public Line(string string_3, double double_4, double double_5, double double_6, double double_7, short short_1, double double_8, double double_9, double double_10)
            : this(string_3, double_4, double_5, double_6, double_7, short_1)
        {
            method_5(new Data(210, double_8));
            method_5(new Data(220, double_9));
            method_5(new Data(230, double_10));
        }

        public Line(string string_3, double double_4, double double_5, double double_6, double double_7, short short_1, string string_4 = "")
            : base(CommonEnums.eDXFSections.LINE.ToString(), string_3)
        {
            dataAcceptanceList.AddRange(new int[10] { 39, 10, 20, 30, 11, 21, 31, 210, 220, 230 });
            AddReplace(10, double_4);
            AddReplace(20, double_5);
            AddReplace(11, double_6);
            AddReplace(21, double_7);
            AddReplace(62, short_1);
            if (!string.IsNullOrEmpty(string_4))
            {
                AddReplace(999, string_4);
            }
        }

        public Line(double double_4, double double_5, double double_6, double double_7, short short_1, string string_3 = "")
        {
            data = null;
            elements = null;
            dataAcceptanceList = null;
            elementAcceptanceList = null;
            StartX = double_4;
            StartY = double_5;
            EndX = double_6;
            EndY = double_7;
            Color = short_1;
            Comment = string_3;
        }

        public static Line DxfLineRead(Reader reader)
        {
            double startX = 0, startY = 0, endX = 0, endY = 0;
            short color = 0;
            string comment = string.Empty;
            string layer = string.Empty;
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.NextLineString;
                switch (reader.CurrentLineString)
                {
                    case "8": layer = value.Trim(); break;
                    case "10": startX = reader.ReadFiniteCoordinate("LINE", value); break;
                    case "20": startY = reader.ReadFiniteCoordinate("LINE", value); break;
                    case "11": endX = reader.ReadFiniteCoordinate("LINE", value); break;
                    case "21": endY = reader.ReadFiniteCoordinate("LINE", value); break;
                    case "30":
                    case "31":
                    case "39":
                        reader.RequireZeroDepth("LINE", value);
                        break;
                    case "62": color = short.Parse(value, CultureInfo.InvariantCulture); break;
                    case "999": comment = value.Trim(); break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            return new Line(startX, startY, endX, endY, color, comment) { LayerName = layer };
        }

    }
}
