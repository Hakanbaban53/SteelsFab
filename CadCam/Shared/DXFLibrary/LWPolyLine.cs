using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class LWPolyLine : Entity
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
        private List<Vertex> list_0;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private double[] double_3;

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
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public double[] Bulges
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

        public LWPolyLine(string string_3, short short_1, double double_4, double double_5, double double_6)
            : this(string_3, short_1)
        {
            method_5(new Data(210, double_4));
            method_5(new Data(220, double_5));
            method_5(new Data(230, double_6));
        }

        public LWPolyLine(string string_3, short short_1)
            : base(CommonEnums.eDXFSections.LWPOLYLINE.ToString(), string_3)
        {
            dataAcceptanceList.AddRange(new int[19]
            {
                66, 43, 38, 10, 20, 30, 39, 70, 40, 41,
                42, 71, 72, 73, 74, 75, 210, 220, 230
            });
            method_0(new SeqEnd(string_3));
            AddReplace(62, short_1);
            AddReplace(66, (short)1);
        }

        public LWPolyLine(short short_1)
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

        public static LWPolyLine DxfLWPolyLineRead(Reader reader)
        {
            const string entity = "LWPOLYLINE";
            int line = reader.FileLineNumber;
            LWPolyLine polyline = new(0) { ExtrusionZ = 1, Vertices = [] };
            int? declaredCount = null;
            double? x = null, y = null;
            double bulge = 0;
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.NextLineString;
                switch (reader.CurrentLineString)
                {
                    case "10":
                        if (x.HasValue)
                        {
                            AddVertex();
                        }

                        x = reader.ReadFiniteCoordinate(entity, value);
                        y = null;
                        bulge = 0;
                        break;
                    case "20":
                        if (!x.HasValue || y.HasValue)
                        {
                            throw Reader.InvalidPolyline(entity, line);
                        }

                        y = reader.ReadFiniteCoordinate(entity, value);
                        break;
                    case "42":
                        if (!x.HasValue)
                        {
                            throw Reader.InvalidPolyline(entity, line);
                        }

                        bulge = reader.ReadFiniteCoordinate(entity, value);
                        break;
                    case "38":
                    case "39":
                    case "210":
                    case "220":
                        reader.RequireZeroDepth(entity, value);
                        break;
                    case "40":
                    case "41":
                    case "43":
                        reader.RequireZeroPolylineWidth(entity, value);
                        break;
                    case "62": polyline.Color = short.Parse(value, CultureInfo.InvariantCulture); break;
                    case "70": polyline.PolyLineFlag = short.Parse(value, CultureInfo.InvariantCulture); break;
                    case "90":
                        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int count) || count < 2)
                        {
                            throw Reader.InvalidPolyline(entity, line);
                        }

                        declaredCount = count;
                        break;
                    case "230": polyline.ExtrusionZ = reader.ReadFiniteCoordinate(entity, value); break;
                    case "999": polyline.Comment = value.Trim(); break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            if (x.HasValue)
            {
                AddVertex();
            }

            if (polyline.Vertices.Count < 2 || polyline.Vertices.Count != declaredCount || polyline.ExtrusionZ == 0)
            {
                throw Reader.InvalidPolyline(entity, line);
            }

            polyline.Bulges = polyline.Vertices.ConvertAll(vertex => vertex.Bulge).ToArray();
            return polyline;

            void AddVertex()
            {
                if (!y.HasValue)
                {
                    throw Reader.InvalidPolyline(entity, line);
                }

                polyline.Vertices.Add(new Vertex(x.Value, y.Value, bulge));
            }
        }
    }
}
