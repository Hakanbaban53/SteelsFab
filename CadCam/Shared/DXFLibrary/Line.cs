using SteelsFab.CadCam.Shared.Core;
using System.Globalization;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Line : Entity
    {
        private static readonly int[] SupportedGroupCodes = [39, 10, 20, 30, 11, 21, 31, 210, 220, 230];

        public double StartX { get; set; }

        public double StartY { get; set; }

        public double EndX { get; set; }

        public double EndY { get; set; }

        public short Color { get; set; }

        public Line(string layerName, double startX, double startY, double endX, double endY, short short1, double extrusionX, double extrusionY, double extrusionZ)
            : this(layerName, startX, startY, endX, endY, short1)
        {
            _ = AddGroup(new DxfGroup(210, extrusionX));
            _ = AddGroup(new DxfGroup(220, extrusionY));
            _ = AddGroup(new DxfGroup(230, extrusionZ));
        }

        public Line(string layer, double startPointX, double startPointY, double endPointX, double endPointY, short short1, string? comment = "")
            : base(CommonEnums.EDXFSections.LINE.ToString(), layer)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, startPointX);
            AddReplace(20, startPointY);
            AddReplace(11, endPointX);
            AddReplace(21, endPointY);
            AddReplace(62, short1);
            if (!string.IsNullOrEmpty(comment))
            {
                AddReplace(999, comment);
            }
        }

        public Line(double startX, double startY, double endX, double endY, short short1, string comment = "")
        {
            StartX = startX;
            StartY = startY;
            EndX = endX;
            EndY = endY;
            Color = short1;
            Comment = comment;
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
