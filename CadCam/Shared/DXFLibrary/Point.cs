using SteelsCAM.CadCam.Shared.Core;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class Point : Entity
    {
        private static readonly int[] SupportedGroupCodes = [39, 10, 20, 30, 50, 210, 220, 230];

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

        public Point(string string3, double double6, double double7, double double8, short short1, double double9, double double10, double double11)
            : this(string3, double6, double7, double8, short1)
        {
            _ = AddGroup(new DxfGroup(210, double9));
            _ = AddGroup(new DxfGroup(220, double10));
            _ = AddGroup(new DxfGroup(230, double11));
        }

        public Point(string string3, double double6, double double7, double double8, short short1)
            : base(CommonEnums.eDXFSections.POINT.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, double6);
            AddReplace(20, double7);
            AddReplace(39, double8);
            AddReplace(62, short1);
        }

        public Point(double double6, double double7, double double8, short short1, double double9, double double10, double double11)
        {
            X = double6;
            Y = double7;
            Thickness = double8;
            Color = short1;
            ExtrusionX = double9;
            ExtrusionY = double10;
            ExtrusionZ = double11;
        }

        public static Point DxfPointRead(Reader reader)
        {
            const string entity = "POINT";
            System.ArgumentNullException.ThrowIfNull(reader);
            int line = reader.FileLineNumber;
            double? x = null, y = null;
            double nx = 0, ny = 0, nz = 1;
            short color = 0;
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine();
                switch (reader.ReadCurrentLine())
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
                    default:
                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            return !x.HasValue || !y.HasValue
                ? throw Reader.InvalidCoordinate(entity, line, x.HasValue ? "Y" : "X")
                : nx == 0 && ny == 0 && nz == 0
                ? throw Reader.InvalidCoordinate(entity, line, "(0, 0, 0)")
                : new Point(x.Value, y.Value, 0, color, nx, ny, nz);
        }
    }
}
