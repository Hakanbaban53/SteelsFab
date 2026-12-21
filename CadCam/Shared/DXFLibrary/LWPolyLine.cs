using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    public class LWPolyLine : Entity
    {
        private static readonly int[] SupportedGroupCodes =
        [
            66, 43, 38, 10, 20, 30, 39, 70, 40, 41,
            42, 71, 72, 73, 74, 75, 210, 220, 230
        ];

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
        } = [];

        [field: CompilerGenerated]
        public int PolyLineFlag
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double[] Bulges
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = [];

        public LWPolyLine(string string3, short short1, double double4, double double5, double double6)
            : this(string3, short1)
        {
            _ = AddGroup(new Data(210, double4));
            _ = AddGroup(new Data(220, double5));
            _ = AddGroup(new Data(230, double6));
        }

        public LWPolyLine(string string3, short short1)
            : base(CommonEnums.eDXFSections.LWPOLYLINE.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            _ = AddChild(new SeqEnd(string3));
            AddReplace(62, short1);
            AddReplace(66, (short)1);
        }

        public LWPolyLine(short short1)
        {
            Color = short1;
        }

        public void AddVertex(Vertex vertex0)
        {
            InsertChild(GetChildCount() - 1, vertex0);
        }

        public static LWPolyLine DxfLWPolyLineRead(Reader reader)
        {
            const string entity = "LWPOLYLINE";
            System.ArgumentNullException.ThrowIfNull(reader);
            int line = reader.FileLineNumber;
            LWPolyLine polyline = new(0) { ExtrusionZ = 1 };
            int? declaredCount = null;
            double? x = null, y = null;
            double bulge = 0;
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine();
                switch (reader.ReadCurrentLine())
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
                    default:
                        break;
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

            polyline.Bulges = [.. polyline.Vertices.ConvertAll(vertex => vertex.Bulge)];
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
