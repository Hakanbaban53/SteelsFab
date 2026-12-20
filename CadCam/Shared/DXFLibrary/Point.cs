using System.Globalization;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Point : Entity
    {
        [field: CompilerGenerated]
        public short Color
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double X
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Y
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Thickness
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double ExtrusionX
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double ExtrusionY
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double ExtrusionZ
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Point(string string_3, double double_6, double double_7, double double_8, short short_1, double double_9, double double_10, double double_11)
            : this(string_3, double_6, double_7, double_8, short_1)
        {
            _ = method_5(new Data(210, double_9));
            _ = method_5(new Data(220, double_10));
            _ = method_5(new Data(230, double_11));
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

            return nx == 0 && ny == 0 && nz == 0
                ? throw Reader.InvalidCoordinate(entity, line, "(0, 0, 0)")
                : new Point(x.Value, y.Value, 0, color, nx, ny, nz);
        }
    }
}
