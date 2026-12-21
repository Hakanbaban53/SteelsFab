using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.ShapeHelpers;

namespace DXFLibrary
{
    public class MText : Entity
    {
        [field: CompilerGenerated]
        public short Color
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public short AttachmentPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string TextString
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
        public double Height
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Angle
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

        public MText(string string4, double double7, double double8, double double9, short short2, double double10, string string5, short short3, double double11, double double12, double double13)
            : this(string4, double7, double8, double9, short2, double10, string5, short3)
        {
            _ = method_5(new Data(210, double11));
            _ = method_5(new Data(220, double12));
            _ = method_5(new Data(230, double13));
        }

        public MText(string string4, double double7, double double8, double double9, short short2, double double10, string string5, short short3)
            : base(CommonEnums.eDXFSections.MTEXT.ToString(), string5)
        {
            dataAcceptanceList.AddRange(new int[21]
            {
                39, 10, 20, 30, 40, 1, 3, 60, 50, 41,
                51, 7, 71, 72, 11, 21, 31, 210, 220, 230,
                73
            });
            AddReplace(10, double7);
            AddReplace(20, double8);
            AddReplace(1, string4);
            AddReplace(40, double9);
            AddReplace(50, double10);
            AddReplace(62, short3);
            AddReplace(71, short2);
        }

        public MText(string string4, double double7, double double8, double double9, double double10, string string5, short short2)
            : base(CommonEnums.eDXFSections.MTEXT.ToString(), string5)
        {
            dataAcceptanceList.AddRange(new int[21]
            {
                39, 10, 20, 30, 40, 1, 3, 60, 50, 41,
                51, 7, 71, 72, 11, 21, 31, 210, 220, 230,
                73
            });
            AddReplace(10, double7);
            AddReplace(20, double8);
            AddReplace(1, string4);
            AddReplace(40, double9);
            AddReplace(50, double10);
            AddReplace(62, short2);
        }

        public MText(string string4, double double7, double double8, double double9, short short2, double double10, short short3, double double11, double double12, double double13)
        {
            data = null;
            elements = null;
            dataAcceptanceList = null;
            elementAcceptanceList = null;
            Color = short3;
            AttachmentPoint = short2;
            TextString = string4;
            X = double7;
            Y = double8;
            Height = double9;
            Angle = double10;
            ExtrusionX = double11;
            ExtrusionY = double12;
            ExtrusionZ = double13;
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
            StringBuilder content = new();
            string finalText = string.Empty;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            short short_ = 0;
            short short_2 = 1;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 1.0;
            double directionX = 0, directionY = 0;
            bool useDirection = false;
            while (true)
            {
                if (!Expressions.NumericRegex.IsMatch(reader0.CurrentLineString) || !Enum.IsDefined(typeof(CommonEnums.eDXFCodes), Convert.ToInt32(reader0.CurrentLineString, CultureInfo.InvariantCulture)))
                {
                    if (int.TryParse(reader0.CurrentLineString, out int result) && result >= 1000 && result <= 1071)
                    {
                        reader0.IncreaseCurrentLineNumberBy2();
                        continue;
                    }
                    if (reader0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
                    {
                        break;
                    }
                    reader0.IncreaseCurrentLineNumberBy1();
                    continue;
                }
                switch (Enum.Parse<CommonEnums.eDXFCodes>(reader0.CurrentLineString.ToString()))
                {
                    case CommonEnums.eDXFCodes.Y20:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_4 = Reader.ReadSingle(reader0.CurrentLineString);
                        break;
                    case CommonEnums.eDXFCodes.DEFAULTTEXT1:
                        reader0.IncreaseCurrentLineNumberBy1();
                        finalText = reader0.CurrentLineString;
                        break;
                    case CommonEnums.eDXFCodes.X10:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_3 = Reader.ReadSingle(reader0.CurrentLineString);
                        break;
                    case CommonEnums.eDXFCodes.COLOR62:
                        reader0.IncreaseCurrentLineNumberBy1();
                        short_ = Convert.ToInt16(reader0.CurrentLineString, CultureInfo.InvariantCulture);
                        break;
                    case CommonEnums.eDXFCodes.X11:
                        reader0.IncreaseCurrentLineNumberBy1();
                        _ = Reader.TryReadDouble(reader0.CurrentLineString, out directionX);
                        useDirection = true;
                        break;
                    case CommonEnums.eDXFCodes.Y21:
                        reader0.IncreaseCurrentLineNumberBy1();
                        _ = Reader.TryReadDouble(reader0.CurrentLineString, out directionY);
                        useDirection = true;
                        break;
                    case CommonEnums.eDXFCodes.STARTANGLE50:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_ = Reader.ReadSingle(reader0.CurrentLineString);
                        useDirection = false;
                        break;
                    case CommonEnums.eDXFCodes.RADIUS40:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_2 = Reader.ReadSingle(reader0.CurrentLineString);
                        break;
                    case CommonEnums.eDXFCodes.TEXTFLAG71:
                        reader0.IncreaseCurrentLineNumberBy1();
                        short_2 = Convert.ToInt16(reader0.CurrentLineString, CultureInfo.InvariantCulture);
                        break;
                    case CommonEnums.eDXFCodes.STYLEFONTFILE:
                        reader0.IncreaseCurrentLineNumberBy1();
                        _ = content.Append(reader0.CurrentLineString);
                        break;
                    case CommonEnums.eDXFCodes.HANDLE5:
                    case CommonEnums.eDXFCodes.TEXTSTYLENAME7:
                    case CommonEnums.eDXFCodes.LAYER8:
                    case CommonEnums.eDXFCodes.Z30:
                    case CommonEnums.eDXFCodes.THICKNESS39:
                    case CommonEnums.eDXFCodes.STARTPARAM:
                    case CommonEnums.eDXFCodes.ENDANGLE51:
                    case CommonEnums.eDXFCodes.OBJECTVISIBILITY60:
                    case CommonEnums.eDXFCodes.OPTIONAL66:
                    case CommonEnums.eDXFCodes.HZTEXTJUST72:
                    case CommonEnums.eDXFCodes.VTTEXTJUST73:
                    case CommonEnums.eDXFCodes.SUBCLASSMARKER100:
                        reader0.IncreaseCurrentLineNumberBy1();
                        break;
                    default:
                        reader0.IncreaseCurrentLineNumberBy1();
                        break;
                    case CommonEnums.eDXFCodes.EXTRUSIONDIRECTIONZ230:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_7 = reader0.CurrentLineString.ConvertToDoubleSafe();
                        break;
                    case CommonEnums.eDXFCodes.EXTRUSIONDIRECTIONY220:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_6 = reader0.CurrentLineString.ConvertToDoubleSafe();
                        break;
                    case CommonEnums.eDXFCodes.EXTRUSIONDIRECTIONX210:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_5 = reader0.CurrentLineString.ConvertToDoubleSafe();
                        break;
                    case CommonEnums.eDXFCodes.STARTELEMENT0:
                        if (useDirection && (directionX != 0 || directionY != 0))
                        {
                            double_ = ConversionHelper.RadiansToDegrees(Math.Atan2(directionY, directionX));
                        }

                        return new MText(content.Append(finalText).ToString(), double_3, double_4, double_2, short_2, double_, short_, double_5, double_6, double_7);
                }
                if (reader0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
                {
                    break;
                }
                reader0.ThrowExceptionIfEOFBeforeExpected();
                reader0.IncreaseCurrentLineNumberBy1();
            }
            throw new Exception(reader0.CurrentLineString + " is not implemented in Text shape...");
        }
    }
}
