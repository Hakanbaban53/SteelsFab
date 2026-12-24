using SteelsCAM.CadCam.Shared.Core;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class Vertex : Entity
    {
        private static readonly int[] SupportedGroupCodes = [10, 20, 30, 70, 40, 41, 42, 50, 71, 72, 73, 74];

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
        public double Bulge
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Vertex(double double3, double double4, string string3)
            : base(CommonEnums.EDXFSections.VERTEX.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, double3);
            AddReplace(20, double4);
        }

        public Vertex(double double3, double double4, string string3, double double5)
            : base(CommonEnums.EDXFSections.VERTEX.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, double3);
            AddReplace(20, double4);
            AddReplace(42, double5);
        }

        public Vertex(double double3, double double4, double double5)
        {
            X = double3;
            Y = double4;
            Bulge = double5;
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
