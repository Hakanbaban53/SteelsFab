using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;
using SteelsCAM.Localization;

namespace DXFLibrary
{
    public class Ellipse : Entity
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private double double_3;

        [CompilerGenerated]
        private double double_4;

        [CompilerGenerated]
        private short short_0;

        public double StartX
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public double StartY
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        public double EndX
        {
            [CompilerGenerated]
            get
            {
                return double_2;
            }
            [CompilerGenerated]
            set
            {
                double_2 = value;
            }
        }

        public double EndY
        {
            [CompilerGenerated]
            get
            {
                return double_3;
            }
            [CompilerGenerated]
            set
            {
                double_3 = value;
            }
        }

        public double Ratio
        {
            [CompilerGenerated]
            get
            {
                return double_4;
            }
            [CompilerGenerated]
            set
            {
                double_4 = value;
            }
        }

        public double StartParameter { get; set; }

        public double EndParameter { get; set; }

        internal double NormalZ { get; private set; } = 1;

        public short Color
        {
            [CompilerGenerated]
            get
            {
                return short_0;
            }
            [CompilerGenerated]
            set
            {
                short_0 = value;
            }
        }

        public Ellipse(double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, string string_3, short short_1)
            : base(CommonEnums.eDXFSections.ELLIPSE.ToString(), string_3)
        {
            dataAcceptanceList.AddRange(new int[10] { 10, 20, 11, 21, 40, 41, 42, 210, 220, 230 });
            AddReplace(10, double_5);
            AddReplace(20, double_6);
            AddReplace(11, double_7);
            AddReplace(21, double_8);
            AddReplace(40, double_9);
            AddReplace(41, double_10);
            AddReplace(42, double_11);
            AddReplace(62, short_1);
        }

        public Ellipse(double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, short short_1)
        {
            StartX = double_5;
            StartY = double_6;
            EndX = double_7;
            EndY = double_8;
            Ratio = double_9;
            StartParameter = double_10;
            EndParameter = double_11;
            Color = short_1;
            data = null;
            elements = null;
            dataAcceptanceList = null;
            elementAcceptanceList = null;
        }

        public static Ellipse DxfEllipseRead(Reader reader)
        {
            const string entity = "ELLIPSE";
            int line = reader.FileLineNumber;
            Ellipse ellipse = new(0, 0, 0, 0, 0, 0, Math.Tau, 0);
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.NextLineString;
                switch (reader.CurrentLineString)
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
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            double axisLength = double.Hypot(ellipse.EndX, ellipse.EndY);
            if (!double.IsFinite(axisLength) || axisLength <= 0 || ellipse.Ratio is <= 0 or > 1 || ellipse.NormalZ == 0)
            {
                throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("DxfImport.InvalidEllipse"), line));
            }

            return ellipse;
        }
    }
}
