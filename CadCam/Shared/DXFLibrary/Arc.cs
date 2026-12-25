using SteelsFab.CadCam.Shared.Core;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Arc : Entity
    {
        private static readonly int[] SupportedGroupCodes = [39, 10, 20, 30, 40, 50, 51, 210, 220, 230];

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
        public double Radius
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double StartAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double EndAngle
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
        public short Color
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Arc(double double8, double double9, double double10, double double11, double double12, string string3, short short1, string? string4 = "")
            : base(CommonEnums.EDXFSections.ARC.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, double8);
            AddReplace(20, double9);
            AddReplace(40, double10);
            AddReplace(50, double11);
            AddReplace(51, double12);
            AddReplace(62, short1);
            if (!string.IsNullOrEmpty(string4))
            {
                AddReplace(999, string4);
            }
        }

        public Arc(double double8, double double9, double double10, double double11, double double12, short short1, string string3 = "")
        {
            X = double8;
            Y = double9;
            Radius = double10;
            StartAngle = double11;
            EndAngle = double12;
            Color = short1;
            Comment = string3;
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
