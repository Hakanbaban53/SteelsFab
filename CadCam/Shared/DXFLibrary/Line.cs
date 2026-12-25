using SteelsFab.CadCam.Shared.Core;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Line : Entity
    {
        private static readonly int[] SupportedGroupCodes = [39, 10, 20, 30, 11, 21, 31, 210, 220, 230];

        [field: CompilerGenerated]
        public double StartX
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double StartY
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double EndX
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double EndY
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public short Color
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Line(string string3, double double4, double double5, double double6, double double7, short short1, double double8, double double9, double double10)
            : this(string3, double4, double5, double6, double7, short1)
        {
            _ = AddGroup(new DxfGroup(210, double8));
            _ = AddGroup(new DxfGroup(220, double9));
            _ = AddGroup(new DxfGroup(230, double10));
        }

        public Line(string string3, double double4, double double5, double double6, double double7, short short1, string? string4 = "")
            : base(CommonEnums.EDXFSections.LINE.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, double4);
            AddReplace(20, double5);
            AddReplace(11, double6);
            AddReplace(21, double7);
            AddReplace(62, short1);
            if (!string.IsNullOrEmpty(string4))
            {
                AddReplace(999, string4);
            }
        }

        public Line(double double4, double double5, double double6, double double7, short short1, string string3 = "")
        {
            StartX = double4;
            StartY = double5;
            EndX = double6;
            EndY = double7;
            Color = short1;
            Comment = string3;
        }

        public static Line DxfLineRead(Reader reader)
        {
            double startX = 0, startY = 0, endX = 0, endY = 0;
            short color = 0;
            string comment = string.Empty;
            string layer = string.Empty;
            System.ArgumentNullException.ThrowIfNull(reader);
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine();
                switch (reader.ReadCurrentLine())
                {
                    case "8": layer = value.Trim(); break;
                    case "10": startX = reader.ReadFiniteCoordinate("LINE", value); break;
                    case "20": startY = reader.ReadFiniteCoordinate("LINE", value); break;
                    case "11": endX = reader.ReadFiniteCoordinate("LINE", value); break;
                    case "21": endY = reader.ReadFiniteCoordinate("LINE", value); break;
                    case "30":
                    case "31":
                    case "39":
                        reader.RequireZeroDepth("LINE", value);
                        break;
                    case "62": color = short.Parse(value, CultureInfo.InvariantCulture); break;
                    case "999": comment = value.Trim(); break;
                    default:
                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            return new Line(startX, startY, endX, endY, color, comment) { LayerName = layer };
        }

    }
}
