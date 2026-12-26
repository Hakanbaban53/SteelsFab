using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.IO;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Ellipse : Entity
    {
        private static readonly int[] SupportedGroupCodes = [10, 20, 11, 21, 40, 41, 42, 210, 220, 230];

        public double StartX { get; set; }

        public double StartY { get; set; }

        public double EndX { get; set; }

        public double EndY { get; set; }

        public double Ratio { get; set; }

        public double StartParameter { get; set; }

        public double EndParameter { get; set; }

        internal double NormalZ { get; private set; } = 1;

        public short Color { get; set; }

        public Ellipse(double centerPointX, double centerPointY, double majorAxisX, double majorAxisY, double axisRatio, double start, double end, string layerName, short short1)
            : base(CommonEnums.EDXFSections.ELLIPSE.ToString(), layerName)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, centerPointX);
            AddReplace(20, centerPointY);
            AddReplace(11, majorAxisX);
            AddReplace(21, majorAxisY);
            AddReplace(40, axisRatio);
            AddReplace(41, start);
            AddReplace(42, end);
            AddReplace(62, short1);
        }

        public Ellipse(double startX, double startY, double endX, double endY, double ratio, double startParameter, double endParameter, short short1)
        {
            StartX = startX;
            StartY = startY;
            EndX = endX;
            EndY = endY;
            Ratio = ratio;
            StartParameter = startParameter;
            EndParameter = endParameter;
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
