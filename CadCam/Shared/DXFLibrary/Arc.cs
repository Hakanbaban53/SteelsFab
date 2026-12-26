using SteelsFab.CadCam.Shared.Core;
using System.Globalization;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Arc : Entity
    {
        private static readonly int[] SupportedGroupCodes = [39, 10, 20, 30, 40, 50, 51, 210, 220, 230];

        public double X { get; set; }

        public double Y { get; set; }

        public double Radius { get; set; }

        public double StartAngle { get; set; }

        public double EndAngle { get; set; }

        public double ExtrusionX { get; set; }

        public double ExtrusionY { get; set; }

        public double ExtrusionZ { get; set; }

        public short Color { get; set; }

        public Arc(double centerX, double centerY, double radius, double startAngle, double endAngle, string layer, short short1, string? comment = "")
            : base(CommonEnums.EDXFSections.ARC.ToString(), layer)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, centerX);
            AddReplace(20, centerY);
            AddReplace(40, radius);
            AddReplace(50, startAngle);
            AddReplace(51, endAngle);
            AddReplace(62, short1);
            if (!string.IsNullOrEmpty(comment))
            {
                AddReplace(999, comment);
            }
        }

        public Arc(double centerX, double centerY, double radius, double startAngle, double endAngle, short short1, string comment = "")
        {
            X = centerX;
            Y = centerY;
            Radius = radius;
            StartAngle = startAngle;
            EndAngle = endAngle;
            Color = short1;
            Comment = comment;
        }

        public static Arc DxfArcRead(Reader reader)
        {
            const string entity = "ARC";
            Arc arc = new(0, 0, 0, 0, 0, 0) { ExtrusionZ = 1 };
            System.ArgumentNullException.ThrowIfNull(reader);
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine();
                switch (reader.ReadCurrentLine())
                {
                    case "10": arc.X = reader.ReadFiniteCoordinate(entity, value); break;
                    case "20": arc.Y = reader.ReadFiniteCoordinate(entity, value); break;
                    case "40": arc.Radius = reader.ReadFiniteCoordinate(entity, value); break;
                    case "50": arc.StartAngle = reader.ReadFiniteCoordinate(entity, value); break;
                    case "51": arc.EndAngle = reader.ReadFiniteCoordinate(entity, value); break;
                    case "999": arc.Comment = value.Trim(); break;
                    case "30":
                    case "39":
                    case "210":
                    case "220":
                        reader.RequireZeroDepth(entity, value);
                        break;
                    case "230": arc.ExtrusionZ = reader.ReadFiniteCoordinate(entity, value); break;
                    case "62": arc.Color = short.Parse(value, CultureInfo.InvariantCulture); break;
                    default:
                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            return arc;
        }
    }
}
