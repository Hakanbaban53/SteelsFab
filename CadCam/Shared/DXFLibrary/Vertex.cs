using SteelsFab.CadCam.Shared.Core;
using System.Globalization;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Vertex : Entity
    {
        private static readonly int[] SupportedGroupCodes = [10, 20, 30, 70, 40, 41, 42, 50, 71, 72, 73, 74];

        public double X { get; set; }

        public double Y { get; set; }

        public double Bulge { get; set; }

        public Vertex(double double3, double double4, string string3)
            : base(CommonEnums.EDXFSections.VERTEX.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, double3);
            AddReplace(20, double4);
        }

        public Vertex(double positionX, double positionY, string layer, double bulge)
            : base(CommonEnums.EDXFSections.VERTEX.ToString(), layer)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, positionX);
            AddReplace(20, positionY);
            AddReplace(42, bulge);
        }

        public Vertex(double vertexX, double vertexY, double bulge)
        {
            X = vertexX;
            Y = vertexY;
            Bulge = bulge;
        }

        public Vertex(double double3, double double4)
        {
            X = double3;
            Y = double4;
        }

        internal static Vertex DxfVertexRead(Reader reader, bool wcsPolyline)
        {
            const string entity = "POLYLINE";
            int line = reader.FileLineNumber;
            double? x = null, y = null;
            double bulge = 0;
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine();
                switch (reader.ReadCurrentLine())
                {
                    case "10": x = reader.ReadFiniteCoordinate(entity, value); break;
                    case "20": y = reader.ReadFiniteCoordinate(entity, value); break;
                    case "30": reader.RequireZeroDepth(entity, value); break;
                    case "40":
                    case "41":
                        reader.RequireZeroPolylineWidth(entity, value);
                        break;
                    case "42": bulge = reader.ReadFiniteCoordinate(entity, value); break;
                    case "70":
                        const int wcsVertexFlag = 32;
                        if (!short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out short flags) ||
                            (flags & ~(wcsPolyline ? wcsVertexFlag : 0)) != 0)
                        {
                            throw Reader.InvalidPolyline(entity, line);
                        }

                        break;
                    default:
                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            return !x.HasValue || !y.HasValue || (wcsPolyline && bulge != 0)
                ? throw Reader.InvalidPolyline(entity, line)
                : new Vertex(x.Value, y.Value, bulge);
        }
    }
}
