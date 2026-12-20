using System.Globalization;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Circle : Entity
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
        public double Radius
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

        public Circle(double double_6, double double_7, double double_8, string string_3, short short_1)
            : base(CommonEnums.eDXFSections.CIRCLE.ToString(), string_3)
        {
            dataAcceptanceList.AddRange(new int[9] { 39, 10, 20, 30, 40, 210, 220, 230, 5 });
            AddReplace(10, double_6);
            AddReplace(20, double_7);
            AddReplace(40, double_8);
            AddReplace(62, short_1);
        }

        public Circle(double double_6, double double_7, double double_8, short short_1)
        {
            X = double_6;
            Y = double_7;
            Radius = double_8;
            Color = short_1;
            data = null;
            elements = null;
            dataAcceptanceList = null;
            elementAcceptanceList = null;
        }

        public static Circle DxfCircleRead(Reader reader)
        {
            const string entity = "CIRCLE";
            Circle circle = new(0, 0, 0, 0) { ExtrusionZ = 1 };
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.NextLineString;
                switch (reader.CurrentLineString)
                {
                    case "10": circle.X = reader.ReadFiniteCoordinate(entity, value); break;
                    case "20": circle.Y = reader.ReadFiniteCoordinate(entity, value); break;
                    case "40": circle.Radius = reader.ReadFiniteCoordinate(entity, value); break;
                    case "30":
                    case "39":
                    case "210":
                    case "220":
                        reader.RequireZeroDepth(entity, value);
                        break;
                    case "230": circle.ExtrusionZ = reader.ReadFiniteCoordinate(entity, value); break;
                    case "62": circle.Color = short.Parse(value, CultureInfo.InvariantCulture); break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            return circle;
        }
    }
}
