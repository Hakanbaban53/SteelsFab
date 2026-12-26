using SteelsFab.CadCam.Shared.Core;
using System.Globalization;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Point : Entity
    {
        private static readonly int[] SupportedGroupCodes = [39, 10, 20, 30, 50, 210, 220, 230];

        public short Color { get; set; }

        public double X { get; set; }

        public double Y { get; set; }

        public double Thickness { get; set; }

        public double ExtrusionX { get; set; }

        public double ExtrusionY { get; set; }

        public double ExtrusionZ { get; set; }

        public Point(string layerName, double pointX, double pointY, double thickness, short short1, double extrusionX, double extrusionY, double extrusionZ)
            : this(layerName, pointX, pointY, thickness, short1)
        {
            _ = AddGroup(new DxfGroup(210, extrusionX));
            _ = AddGroup(new DxfGroup(220, extrusionY));
            _ = AddGroup(new DxfGroup(230, extrusionZ));
        }

        public Point(string layerName, double pointParamX, double pointParamY, double thickness, short short1)
            : base(CommonEnums.EDXFSections.POINT.ToString(), layerName)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, pointParamX);
            AddReplace(20, pointParamY);
            AddReplace(39, thickness);
            AddReplace(62, short1);
        }

        public Point(double pointX, double pointY, double thickness, short short1, double extrusionX, double extrusionY, double extrusionZ)
        {
            X = pointX;
            Y = pointY;
            Thickness = thickness;
            Color = short1;
            ExtrusionX = extrusionX;
            ExtrusionY = extrusionY;
            ExtrusionZ = extrusionZ;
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
