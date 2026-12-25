using SteelsFab.CadCam.Shared.Core;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Circle : Entity
    {
        private static readonly int[] SupportedGroupCodes = [39, 10, 20, 30, 40, 210, 220, 230, 5];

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

        public Circle(double double6, double double7, double double8, string string3, short short1)
            : base(CommonEnums.EDXFSections.CIRCLE.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, double6);
            AddReplace(20, double7);
            AddReplace(40, double8);
            AddReplace(62, short1);
        }

        public Circle(double double6, double double7, double double8, short short1)
        {
            X = double6;
            Y = double7;
            Radius = double8;
            Color = short1;
        }

        public static Circle DxfCircleRead(Reader reader)
        {
            const string entity = "CIRCLE";
            Circle circle = new(0, 0, 0, 0) { ExtrusionZ = 1 };
            System.ArgumentNullException.ThrowIfNull(reader);
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine();
                switch (reader.ReadCurrentLine())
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
                    default:
                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            return circle;
        }
    }
}
