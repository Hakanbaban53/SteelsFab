using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class MText : Entity
    {
        private static readonly int[] SupportedGroupCodes =
        [
            39, 10, 20, 30, 40, 1, 3, 60, 50, 41,
            51, 7, 71, 72, 11, 21, 31, 210, 220, 230,
            73
        ];

        public short Color { get; set; }

        public short AttachmentPoint { get; set; }

        public string TextString { get; set; }

        public double X { get; set; }

        public double Y { get; set; }

        public double Height { get; set; }

        public double Angle { get; set; }

        public double ExtrusionX { get; set; }

        public double ExtrusionY { get; set; }

        public double ExtrusionZ { get; set; }

        public MText(string content, double insertX, double insertY, double textHeight, short short2, double rotation, string layerName, short short3, double extrusionX, double extrusionY, double extrusionZ)
            : this(content, insertX, insertY, textHeight, short2, rotation, layerName, short3)
        {
            _ = AddGroup(new DxfGroup(210, extrusionX));
            _ = AddGroup(new DxfGroup(220, extrusionY));
            _ = AddGroup(new DxfGroup(230, extrusionZ));
        }

        public MText(string textString, double firstPointX, double firstPointY, double fontSize, short short2, double angle, string layerName, short short3)
            : base(CommonEnums.EDXFSections.MTEXT.ToString(), layerName)
        {
            TextString = textString;
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, firstPointX);
            AddReplace(20, firstPointY);
            AddReplace(1, textString);
            AddReplace(40, fontSize);
            AddReplace(50, angle);
            AddReplace(62, short3);
            AddReplace(71, short2);
        }

        public MText(string textString, double insertX, double insertY, double textHeight, double rotation, string layerName, short short2)
            : base(CommonEnums.EDXFSections.MTEXT.ToString(), layerName)
        {
            TextString = textString;
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, insertX);
            AddReplace(20, insertY);
            AddReplace(1, textString);
            AddReplace(40, textHeight);
            AddReplace(50, rotation);
            AddReplace(62, short2);
        }

        public MText(string textString, double insertX, double insertY, double height, short short2, double angle, short short3, double extrusionX, double extrusionY, double extrusionZ)
        {
            Color = short3;
            AttachmentPoint = short2;
            TextString = textString;
            X = insertX;
            Y = insertY;
            Height = height;
            Angle = angle;
            ExtrusionX = extrusionX;
            ExtrusionY = extrusionY;
            ExtrusionZ = extrusionZ;
        }

        internal static bool TryDecodePlainText(string raw, out string text)
        {
            text = raw;
            StringBuilder decoded = new(raw.Length);
            for (int index = 0; index < raw.Length; index++)
            {
                char current = raw[index];
                if (current is '{' or '}')
                {
                    return false;
                }

                if (current != '\\')
                {
                    _ = decoded.Append(current);
                    continue;
                }
                if (++index == raw.Length)
                {
                    return false;
                }

                switch (raw[index])
                {
                    case 'P':
                        _ = decoded.Append('\n');
                        break;
                    case '~':
                        _ = decoded.Append('\u00A0');
                        break;
                    case '\\' or '{' or '}':
                        _ = decoded.Append(raw[index]);
                        break;
                    case 'U' or 'u' when index + 5 < raw.Length && raw[index + 1] == '+' &&
                    ushort.TryParse(raw.AsSpan(index + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort code):
                        _ = decoded.Append((char)code);
                        index += 5;
                        break;
                    default:
                        return false;
                }
            }
            text = decoded.ToString().Replace("%%d", "°", StringComparison.Ordinal).Replace("%%c", "Ø", StringComparison.Ordinal);
            return true;
        }

        internal static string EncodePlainText(string text)
        {
            return text.ReplaceLineEndings("\n")
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("{", "\\{", StringComparison.Ordinal)
            .Replace("}", "\\}", StringComparison.Ordinal)
            .Replace("\n", "\\P", StringComparison.Ordinal);
        }

        public static MText DxfTextRead(Reader reader0)
        {
            ArgumentNullException.ThrowIfNull(reader0);
            StringBuilder content = new();
            string finalText = string.Empty;
            double angle = 0.0;
            double height = 0.0;
            double insertX = 0.0;
            double insertY = 0.0;
            short attachmentPoint = 0;
            short drawingDirection = 1;
            double extrusionX = 0.0;
            double extrusionY = 0.0;
            double extrusionZ = 1.0;
            double directionX = 0, directionY = 0;
            bool useDirection = false;
            while (true)
            {
                string current = reader0.ReadCurrentLine();
                int groupCode = Expressions.NumericRegex.IsMatch(current) ? Convert.ToInt32(current, CultureInfo.InvariantCulture) : -1;
                if (!Enum.IsDefined((CommonEnums.EDXFCodes)groupCode))
                {
                    if (int.TryParse(reader0.ReadCurrentLine(), out int result) && result >= 1000 && result <= 1071)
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
                    case (int)CommonEnums.EDXFCodes.DEFAULTTEXT1:
                        reader0.IncreaseCurrentLineNumberBy1();
                        finalText = reader0.ReadCurrentLine();
                        break;
                    case (int)CommonEnums.EDXFCodes.X10:
                        reader0.IncreaseCurrentLineNumberBy1();
                        insertX = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.COLOR62:
                        reader0.IncreaseCurrentLineNumberBy1();
                        attachmentPoint = Convert.ToInt16(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        break;
                    case (int)CommonEnums.EDXFCodes.X11:
                        reader0.IncreaseCurrentLineNumberBy1();
                        _ = Reader.TryReadDouble(reader0.ReadCurrentLine(), out directionX);
                        useDirection = true;
                        break;
                    case (int)CommonEnums.EDXFCodes.Y21:
                        reader0.IncreaseCurrentLineNumberBy1();
                        _ = Reader.TryReadDouble(reader0.ReadCurrentLine(), out directionY);
                        useDirection = true;
                        break;
                    case (int)CommonEnums.EDXFCodes.STARTANGLE50:
                        reader0.IncreaseCurrentLineNumberBy1();
                        angle = Reader.ReadSingle(reader0.ReadCurrentLine());
                        useDirection = false;
                        break;
                    case (int)CommonEnums.EDXFCodes.RADIUS40:
                        reader0.IncreaseCurrentLineNumberBy1();
                        height = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.TEXTFLAG71:
                        reader0.IncreaseCurrentLineNumberBy1();
                        drawingDirection = Convert.ToInt16(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        break;
                    case (int)CommonEnums.EDXFCodes.STYLEFONTFILE:
                        reader0.IncreaseCurrentLineNumberBy1();
                        _ = content.Append(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.HANDLE5:
                    case (int)CommonEnums.EDXFCodes.TEXTSTYLENAME7:
                    case (int)CommonEnums.EDXFCodes.LAYER8:
                    case (int)CommonEnums.EDXFCodes.Z30:
                    case (int)CommonEnums.EDXFCodes.THICKNESS39:
                    case (int)CommonEnums.EDXFCodes.STARTPARAM:
                    case (int)CommonEnums.EDXFCodes.ENDANGLE51:
                    case (int)CommonEnums.EDXFCodes.OBJECTVISIBILITY60:
                    case (int)CommonEnums.EDXFCodes.OPTIONAL66:
                    case (int)CommonEnums.EDXFCodes.HZTEXTJUST72:
                    case (int)CommonEnums.EDXFCodes.VTTEXTJUST73:
                    case (int)CommonEnums.EDXFCodes.SUBCLASSMARKER100:
                        reader0.IncreaseCurrentLineNumberBy1();
                        break;
                    default:
                        reader0.IncreaseCurrentLineNumberBy1();
                        break;
                    case (int)CommonEnums.EDXFCodes.EXTRUSIONDIRECTIONZ230:
                        reader0.IncreaseCurrentLineNumberBy1();
                        extrusionZ = reader0.ReadCurrentLine().ConvertToDoubleSafe();
                        break;
                    case (int)CommonEnums.EDXFCodes.EXTRUSIONDIRECTIONY220:
                        reader0.IncreaseCurrentLineNumberBy1();
                        extrusionY = reader0.ReadCurrentLine().ConvertToDoubleSafe();
                        break;
                    case (int)CommonEnums.EDXFCodes.EXTRUSIONDIRECTIONX210:
                        reader0.IncreaseCurrentLineNumberBy1();
                        extrusionX = reader0.ReadCurrentLine().ConvertToDoubleSafe();
                        break;
                    case (int)CommonEnums.EDXFCodes.STARTELEMENT0:
                        if (useDirection && (directionX != 0 || directionY != 0))
                        {
                            angle = ConversionHelper.RadiansToDegrees(Math.Atan2(directionY, directionX));
                        }

                        return new MText(content.Append(finalText).ToString(), insertX, insertY, height, drawingDirection, angle, attachmentPoint, extrusionX, extrusionY, extrusionZ);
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
