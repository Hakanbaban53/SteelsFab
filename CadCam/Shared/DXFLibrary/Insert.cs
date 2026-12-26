using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Insert : Entity
    {
        private static readonly int[] SupportedGroupCodes =
        [
            66, 2, 10, 20, 30, 41, 42, 43, 50, 70,
            71, 44, 45, 210, 220, 230
        ];

        internal double Elevation { get; private set; }
        internal bool IsArray { get; private set; }

        public string Block { get; set; }

        public double X { get; set; }

        public double Y { get; set; }

        public double ExtrusionX { get; set; }

        public double ExtrusionY { get; set; }

        public double ExtrusionZ { get; set; }

        public double XScale { get; set; }

        public double YScale { get; set; }

        public double ZScale { get; set; }

        public double RotationAngle { get; set; }

        public Insert(string blockName, double insertX, double insertY, string layerName, double extrusionX, double extrusionY, double extrusionZ, double scaleX, double scaleY, double scaleZ, double rotation)
            : this(blockName, insertX, insertY, layerName)
        {
            _ = AddGroup(new DxfGroup(210, extrusionX));
            _ = AddGroup(new DxfGroup(220, extrusionY));
            _ = AddGroup(new DxfGroup(230, extrusionZ));
            _ = AddGroup(new DxfGroup(41, scaleX));
            _ = AddGroup(new DxfGroup(42, scaleY));
            _ = AddGroup(new DxfGroup(43, scaleZ));
            _ = AddGroup(new DxfGroup(50, rotation));
        }

        public Insert(string block, double startX, double startY, string layerName)
            : base(CommonEnums.EDXFSections.INSERT.ToString(), layerName)
        {
            Block = block;
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            _ = AddGroup(new DxfGroup(2, block));
            _ = AddGroup(new DxfGroup(10, startX));
            _ = AddGroup(new DxfGroup(20, startY));
        }

        public Insert(string block, double insertX, double insertY, double extrusionX, double extrusionY, double extrusionZ, double xScale, double yScale, double zScale, double rotationAngle)
        {
            Block = block;
            X = insertX;
            Y = insertY;
            ExtrusionX = extrusionX;
            ExtrusionY = extrusionY;
            ExtrusionZ = extrusionZ;
            XScale = xScale;
            YScale = yScale;
            ZScale = zScale;
            RotationAngle = rotationAngle;
        }

        public static Insert DxfInsertRead(Reader reader)
        {
            string block = string.Empty;
            double x = 0, y = 0, z = 0, normalX = 0, normalY = 0, normalZ = 1;
            double scaleX = 1, scaleY = 1, scaleZ = 1, rotationDegrees = 0;
            bool isArray = false;
            System.ArgumentNullException.ThrowIfNull(reader);
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine().Trim();
                switch (reader.ReadCurrentLine())
                {
                    case "2": block = value; break;
                    case "10": x = ReadNumber(value); break;
                    case "20": y = ReadNumber(value); break;
                    case "30": z = ReadNumber(value); break;
                    case "41": scaleX = ReadNumber(value); break;
                    case "42": scaleY = ReadNumber(value); break;
                    case "43": scaleZ = ReadNumber(value); break;
                    case "50": rotationDegrees = ReadNumber(value); break;
                    case "70":
                    case "71": isArray |= ReadNumber(value) != 1; break;
                    case "210": normalX = ReadNumber(value); break;
                    case "220": normalY = ReadNumber(value); break;
                    case "230": normalZ = ReadNumber(value); break;
                    default:
                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            return new Insert(block, x, y, normalX, normalY, normalZ, scaleX, scaleY, scaleZ, rotationDegrees)
            {
                Elevation = z,
                IsArray = isArray
            };

            double ReadNumber(string value)
            {
                return reader.ReadFiniteCoordinate("INSERT", value);
            }
        }

    }
}
