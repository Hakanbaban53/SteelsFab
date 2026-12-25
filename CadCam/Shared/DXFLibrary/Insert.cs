using SteelsFab.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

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

        [field: CompilerGenerated]
        public string Block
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
        public double XScale
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double YScale
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double ZScale
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double RotationAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Insert(string string4, double double9, double double10, string string5, double double11, double double12, double double13, double double14, double double15, double double16, double double17)
            : this(string4, double9, double10, string5)
        {
            _ = AddGroup(new DxfGroup(210, double11));
            _ = AddGroup(new DxfGroup(220, double12));
            _ = AddGroup(new DxfGroup(230, double13));
            _ = AddGroup(new DxfGroup(41, double14));
            _ = AddGroup(new DxfGroup(42, double15));
            _ = AddGroup(new DxfGroup(43, double16));
            _ = AddGroup(new DxfGroup(50, double17));
        }

        public Insert(string string4, double double9, double double10, string string5)
            : base(CommonEnums.EDXFSections.INSERT.ToString(), string5)
        {
            Block = string4;
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            _ = AddGroup(new DxfGroup(2, string4));
            _ = AddGroup(new DxfGroup(10, double9));
            _ = AddGroup(new DxfGroup(20, double10));
        }

        public Insert(string string4, double double9, double double10, double double11, double double12, double double13, double double14, double double15, double double16, double double17)
        {
            Block = string4;
            X = double9;
            Y = double10;
            ExtrusionX = double11;
            ExtrusionY = double12;
            ExtrusionZ = double13;
            XScale = double14;
            YScale = double15;
            ZScale = double16;
            RotationAngle = double17;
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
