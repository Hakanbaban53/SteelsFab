using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.IO;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Text : Entity
    {
        private static readonly int[] SupportedGroupCodes =
        [
            39, 10, 20, 30, 40, 1, 50, 41, 51, 7,
            71, 72, 73, 11, 21, 31, 210, 220, 230
        ];

        public short Color { get; set; }

        public string TextString { get; set; }

        public string StyleName { get; set; }

        public double X { get; set; }

        public double Y { get; set; }

        public double SecondAlignmentX { get; set; }

        public double SecondAlignmentY { get; set; }

        public double Height { get; set; }

        public double XScaleFactor { get; set; }

        public double Angle { get; set; }

        public double ObliqueAngle { get; set; }

        public double ExtrusionX { get; set; }

        public double ExtrusionY { get; set; }

        public double ExtrusionZ { get; set; }

        public short HorizontalAlignment { get; set; }

        public short VerticalAlignment { get; set; }

        public Text(string textString, double insertX, double insertY, double alignmentX, double alignmentY, double textHeight, double scaleX, double rotation, double obliqueAngle, string layerName, short short3, string styleName, double extrusionX, double extrusionY, double extrusionZ, short short4, short short5)
            : this(textString, insertX, insertY, textHeight, scaleX, rotation, obliqueAngle, layerName, short3, styleName)
        {
            AddReplace(11, alignmentX);
            AddReplace(21, alignmentY);
            AddReplace(72, short4);
            AddReplace(73, short5);
            AddReplace(210, extrusionX);
            AddReplace(220, extrusionY);
            AddReplace(230, extrusionZ);
        }

        public Text(string textString, double fourthPointX, double fourthPointY, double absoluteDeltaY, double xScaleFactor, double angle, double obliqueAngle, string layerName, short short3, string styleName)
            : this(textString, fourthPointX, fourthPointY, absoluteDeltaY, xScaleFactor, angle, obliqueAngle, layerName, short3)
        {
            StyleName = styleName;
            AddReplace(7, styleName);
        }

        public Text(string textString, double fourthPointX, double fourthPointY, double fontSize, double xScaleFactor, double angle, double obliqueAngle, string layerName, short short3)
            : base(CommonEnums.EDXFSections.TEXT.ToString(), layerName)
        {
            TextString = textString;
            StyleName = string.Empty;
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, fourthPointX);
            AddReplace(20, fourthPointY);
            AddReplace(1, textString);
            AddReplace(40, fontSize);
            AddReplace(41, xScaleFactor);
            AddReplace(50, angle);
            AddReplace(51, obliqueAngle);
            AddReplace(62, short3);
        }

        public Text(string textString, double insertX, double insertY, double secondAlignmentX, double secondAlignmentY, double height, double xScaleFactor, double angle, double obliqueAngle, short short3, string styleName, double extrusionX, double extrusionY, double extrusionZ, short short4, short short5)
        {
            TextString = textString;
            X = insertX;
            Y = insertY;
            SecondAlignmentX = secondAlignmentX;
            SecondAlignmentY = secondAlignmentY;
            Height = height;
            XScaleFactor = xScaleFactor;
            Angle = angle;
            ObliqueAngle = obliqueAngle;
            Color = short3;
            StyleName = styleName;
            ExtrusionX = extrusionX;
            ExtrusionY = extrusionY;
            ExtrusionZ = extrusionZ;
            HorizontalAlignment = short4;
            VerticalAlignment = short5;
        }

        public static Text DxfTextRead(Reader reader0)
        {
            ArgumentNullException.ThrowIfNull(reader0);
            string textString = string.Empty;
            string empty = string.Empty;
            double angle = 0.0;
            double obliqueAngle = 0.0;
            double xScaleFactor = 1.0;
            double height = 0.0;
            double insertX = 0.0;
            double insertY = 0.0;
            double extrusionX = 0.0;
            double extrusionY = 0.0;
            double extrusionZ = 1.0;
            double secondAlignmentX = 0.0;
            double secondAlignmentY = 0.0;
            short colorNumber = 0;
            short horizontalAlignment = 0;
            short verticalAlignment = 0;
            while (true)
            {
                string current = reader0.ReadCurrentLine();
                int groupCode = Expressions.NumericRegex.IsMatch(current) ? Convert.ToInt32(current, CultureInfo.InvariantCulture) : -1;
                if (!Enum.IsDefined((CommonEnums.EDXFCodes)groupCode))
                {
                    if (reader0.IsExtendedData())
                    {
                        reader0.IncreaseCurrentLineNumberBy2();
                        continue;
                    }
                    if (reader0.IsSectionByCurrentLine(CommonEnums.EDXFSections.ENDSEC))
                    {
                        break;
                    }
                    reader0.IncreaseCurrentLineNumberBy1();
                    continue;
                }
                switch (groupCode)
                {
                    case (int)CommonEnums.EDXFCodes.Y20:
                        reader0.IncreaseCurrentLineNumberBy1();
                        insertY = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.Y21:
                        reader0.IncreaseCurrentLineNumberBy1();
                        secondAlignmentY = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.DEFAULTTEXT1:
                        reader0.IncreaseCurrentLineNumberBy1();
                        textString = reader0.ReadCurrentLineUntrimmed();
                        break;
                    case (int)CommonEnums.EDXFCodes.TEXTSTYLENAME7:
                        reader0.IncreaseCurrentLineNumberBy1();
                        empty = reader0.ReadCurrentLine();
                        break;
                    case (int)CommonEnums.EDXFCodes.LAYER8:
                        reader0.IncreaseCurrentLineNumberBy1();
                        break;
                    case (int)CommonEnums.EDXFCodes.X10:
                        reader0.IncreaseCurrentLineNumberBy1();
                        insertX = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.X11:
                        reader0.IncreaseCurrentLineNumberBy1();
                        secondAlignmentX = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.COLOR62:
                        reader0.IncreaseCurrentLineNumberBy1();
                        colorNumber = Convert.ToInt16(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        break;
                    case (int)CommonEnums.EDXFCodes.STARTANGLE50:
                        reader0.IncreaseCurrentLineNumberBy1();
                        angle = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.ENDANGLE51:
                        reader0.IncreaseCurrentLineNumberBy1();
                        obliqueAngle = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.RADIUS40:
                        reader0.IncreaseCurrentLineNumberBy1();
                        height = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.STARTPARAM:
                        reader0.IncreaseCurrentLineNumberBy1();
                        xScaleFactor = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.HZTEXTJUST72:
                        reader0.IncreaseCurrentLineNumberBy1();
                        horizontalAlignment = Convert.ToInt16(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        break;
                    case (int)CommonEnums.EDXFCodes.VTTEXTJUST73:
                        reader0.IncreaseCurrentLineNumberBy1();
                        verticalAlignment = Convert.ToInt16(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        break;
                    case (int)CommonEnums.EDXFCodes.HANDLE5:
                    case (int)CommonEnums.EDXFCodes.THICKNESS39:
                    case (int)CommonEnums.EDXFCodes.OPTIONAL66:
                    case (int)CommonEnums.EDXFCodes.TEXTFLAG71:
                    case (int)CommonEnums.EDXFCodes.SUBCLASSMARKER100:
                        reader0.IncreaseCurrentLineNumberBy1();
                        break;
                    default:
                        reader0.IncreaseCurrentLineNumberBy1();
                        break;
                    case (int)CommonEnums.EDXFCodes.EXTRUSIONDIRECTIONZ230:
                        reader0.IncreaseCurrentLineNumberBy1();
                        extrusionZ = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.EXTRUSIONDIRECTIONY220:
                        reader0.IncreaseCurrentLineNumberBy1();
                        extrusionY = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.EXTRUSIONDIRECTIONX210:
                        reader0.IncreaseCurrentLineNumberBy1();
                        extrusionX = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.STARTELEMENT0:
                        return new Text(textString, insertX, insertY, secondAlignmentX, secondAlignmentY, height, xScaleFactor, angle, obliqueAngle, colorNumber, empty, extrusionX, extrusionY, extrusionZ, horizontalAlignment, verticalAlignment);
                }
                if (reader0.IsSectionByCurrentLine(CommonEnums.EDXFSections.ENDSEC))
                {
                    break;
                }
                reader0.ThrowExceptionIfEOFBeforeExpected();
                reader0.IncreaseCurrentLineNumberBy1();
            }
            throw new InvalidDataException(reader0.ReadCurrentLine() + " is not implemented in Text shape...");
        }
    }
}
