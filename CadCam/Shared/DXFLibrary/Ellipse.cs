using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class Ellipse : Entity
    {
        private static readonly int[] SupportedGroupCodes = [10, 20, 11, 21, 40, 41, 42, 210, 220, 230];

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
        public double Ratio
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public double StartParameter { get; set; }

        public double EndParameter { get; set; }

        internal double NormalZ { get; private set; } = 1;

        [field: CompilerGenerated]
        public short Color
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Ellipse(double double5, double double6, double double7, double double8, double double9, double double10, double double11, string string3, short short1)
            : base(CommonEnums.eDXFSections.ELLIPSE.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, double5);
            AddReplace(20, double6);
            AddReplace(11, double7);
            AddReplace(21, double8);
            AddReplace(40, double9);
            AddReplace(41, double10);
            AddReplace(42, double11);
            AddReplace(62, short1);
        }

        public Ellipse(double double5, double double6, double double7, double double8, double double9, double double10, double double11, short short1)
        {
            StartX = double5;
            StartY = double6;
            EndX = double7;
            EndY = double8;
            Ratio = double9;
            StartParameter = double10;
            EndParameter = double11;
            Color = short1;
        }

        public static Ellipse DxfEllipseRead(Reader reader)
        {
            const string entity = "ELLIPSE";
            ArgumentNullException.ThrowIfNull(reader);
            int line = reader.FileLineNumber;
            Ellipse ellipse = new(0, 0, 0, 0, 0, 0, Math.Tau, 0);
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine();
                switch (reader.ReadCurrentLine())
                {
                    case "10": ellipse.StartX = reader.ReadFiniteCoordinate(entity, value); break;
                    case "20": ellipse.StartY = reader.ReadFiniteCoordinate(entity, value); break;
                    case "11": ellipse.EndX = reader.ReadFiniteCoordinate(entity, value); break;
                    case "21": ellipse.EndY = reader.ReadFiniteCoordinate(entity, value); break;
                    case "30":
                    case "31":
                    case "210":
                    case "220":
                        reader.RequireZeroDepth(entity, value);
                        break;
                    case "230": ellipse.NormalZ = reader.ReadFiniteCoordinate(entity, value); break;
                    case "40": ellipse.Ratio = reader.ReadFiniteCoordinate(entity, value); break;
                    case "41": ellipse.StartParameter = reader.ReadFiniteCoordinate(entity, value); break;
                    case "42": ellipse.EndParameter = reader.ReadFiniteCoordinate(entity, value); break;
                    case "62": ellipse.Color = short.Parse(value, CultureInfo.InvariantCulture); break;
                    default:
                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            double axisLength = double.Hypot(ellipse.EndX, ellipse.EndY);
            return !double.IsFinite(axisLength) || axisLength <= 0 || ellipse.Ratio is <= 0 or > 1 || ellipse.NormalZ == 0
                ? throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("DxfImport.InvalidEllipse"), line))
                : ellipse;
        }
    }
}
