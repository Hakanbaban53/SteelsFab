using System.Globalization;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Arc : Entity
    {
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

        public Arc(double double_8, double double_9, double double_10, double double_11, double double_12, string string_3, short short_1, string string_4 = "")
            : base(CommonEnums.eDXFSections.ARC.ToString(), string_3)
        {
            dataAcceptanceList.AddRange(new int[10] { 39, 10, 20, 30, 40, 50, 51, 210, 220, 230 });
            AddReplace(10, double_8);
            AddReplace(20, double_9);
            AddReplace(40, double_10);
            AddReplace(50, double_11);
            AddReplace(51, double_12);
            AddReplace(62, short_1);
            if (!string.IsNullOrEmpty(string_4))
            {
                AddReplace(999, string_4);
            }
        }

        public Arc(double double_8, double double_9, double double_10, double double_11, double double_12, short short_1, string string_3 = "")
        {
            X = double_8;
            Y = double_9;
            Radius = double_10;
            StartAngle = double_11;
            EndAngle = double_12;
            Color = short_1;
            data = null;
            elements = null;
            dataAcceptanceList = null;
            elementAcceptanceList = null;
            Comment = string_3;
        }

        public static Arc DxfArcRead(Reader reader)
        {
            const string entity = "ARC";
            Arc arc = new(0, 0, 0, 0, 0, 0) { ExtrusionZ = 1 };
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.NextLineString;
                switch (reader.CurrentLineString)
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
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            return arc;
        }
    }
}
