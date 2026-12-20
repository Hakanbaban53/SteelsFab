using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class PolyLine : Entity
    {
        private int int_0;

        [CompilerGenerated]
        private short short_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private List<Vertex> list_0;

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

        public double ExtrusionX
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

        public double ExtrusionY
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

        public double ExtrusionZ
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

        public List<Vertex> Vertices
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

        public int PolyLineFlag
        {
            get
            {
                return int_0;
            }
            set
            {
                int_0 = value;
            }
        }

        public PolyLine(string string_3, short short_1, double double_3, double double_4, double double_5)
            : this(string_3, short_1)
        {
            method_5(new Data(210, double_3));
            method_5(new Data(220, double_4));
            method_5(new Data(230, double_5));
        }

        public PolyLine(string string_3, short short_1)
            : base(CommonEnums.eDXFSections.POLYLINE.ToString(), string_3)
        {
            dataAcceptanceList.AddRange(new int[17]
            {
                66, 10, 20, 30, 39, 70, 40, 41, 71, 72,
                73, 74, 75, 210, 220, 230, 66
            });
            method_0(new SeqEnd(string_3));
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
