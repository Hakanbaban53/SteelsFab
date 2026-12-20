using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class PolyLine : Entity
    {
        [field: CompilerGenerated]
        public short Color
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

        [field: CompilerGenerated]
        public List<Vertex> Vertices
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public int PolyLineFlag { get; set; }

        public PolyLine(string string_3, short short_1, double double_3, double double_4, double double_5)
            : this(string_3, short_1)
        {
            _ = method_5(new Data(210, double_3));
            _ = method_5(new Data(220, double_4));
            _ = method_5(new Data(230, double_5));
        }

        public PolyLine(string string_3, short short_1)
            : base(CommonEnums.eDXFSections.POLYLINE.ToString(), string_3)
        {
            dataAcceptanceList.AddRange(new int[17]
            {
                66, 10, 20, 30, 39, 70, 40, 41, 71, 72,
                73, 74, 75, 210, 220, 230, 66
            });
            _ = method_0(new SeqEnd(string_3));
            AddReplace(62, short_1);
            AddReplace(66, (short)1);
        }

        public PolyLine(short short_1)
        {
            Color = short_1;
            data = null;
            elements = null;
            dataAcceptanceList = null;
            elementAcceptanceList = null;
        }

        public void AddVertex(Vertex vertex_0)
        {
            method_1(method_4() - 1, vertex_0);
        }

        public void AddVertex(double double_3, double double_4)
        {
            AddVertex(new Vertex(double_3, double_4, layer));
        }

        internal const int ClosedFlag = 1;
        internal const int WcsFlag = 8;
        internal const int ContinuousLinetypeFlag = 128;

        public static PolyLine DxfPolyLineRead(Reader reader)
        {
            const string entity = "POLYLINE";
            int line = reader.FileLineNumber;
            PolyLine polyline = new(0) { ExtrusionZ = 1, Vertices = [] };
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.NextLineString;
                switch (reader.CurrentLineString)
                {
                    case "30":
                    case "39":
                    case "210":
                    case "220":
                        reader.RequireZeroDepth(entity, value);
                        break;
                    case "40":
                    case "41":
                        reader.RequireZeroPolylineWidth(entity, value);
                        break;
                    case "62": polyline.Color = short.Parse(value, CultureInfo.InvariantCulture); break;
                    case "70":
                        if (!short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out short flags) ||
                            (flags & ~(ClosedFlag | WcsFlag | ContinuousLinetypeFlag)) != 0)
                        {
                            throw Reader.InvalidPolyline(entity, line);
                        }

                        polyline.PolyLineFlag = flags;
                        break;
                    case "230": polyline.ExtrusionZ = reader.ReadFiniteCoordinate(entity, value); break;
                    case "999": polyline.Comment = value.Trim(); break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }

            if (polyline.ExtrusionZ == 0)
            {
                throw Reader.InvalidPolyline(entity, line);
            }

            bool wcs = (polyline.PolyLineFlag & WcsFlag) != 0;
            if (wcs)
            {
                polyline.ExtrusionZ = 1;
            }

            while (reader.IsSectionByNextLine(CommonEnums.eDXFSections.VERTEX))
            {
                reader.IncreaseCurrentLineNumberBy2();
                polyline.Vertices.Add(Vertex.DxfVertexRead(reader, wcs));
            }
            if (polyline.Vertices.Count < 2 || !reader.IsSectionByNextLine(CommonEnums.eDXFSections.SEQEND))
            {
                throw Reader.InvalidPolyline(entity, line);
            }

            reader.IncreaseCurrentLineNumberBy2();
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                reader.IncreaseCurrentLineNumberBy2();
            }
            return polyline;
        }
    }
}
