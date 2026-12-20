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
        [CompilerGenerated]
        private short short_0;

        [CompilerGenerated]
        private short short_1;

        [CompilerGenerated]
        private string string_3;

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
        private double double_5;

        [CompilerGenerated]
        private double double_6;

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

        public short AttachmentPoint
        {
            [CompilerGenerated]
            get
            {
                return short_1;
            }
            [CompilerGenerated]
            set
            {
                short_1 = value;
            }
        }

        public string TextString
        {
            [CompilerGenerated]
            get
            {
                return string_3;
            }
            [CompilerGenerated]
            set
            {
                string_3 = value;
            }
        }

        public double X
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

        public double Y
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

        public double Height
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

        public double Angle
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

        public double ExtrusionX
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

        public double ExtrusionY
        {
            [CompilerGenerated]
            get
            {
                return double_5;
            }
            [CompilerGenerated]
            set
            {
                double_5 = value;
            }
        }

        public double ExtrusionZ
        {
            [CompilerGenerated]
            get
            {
                return double_6;
            }
            [CompilerGenerated]
            set
            {
                double_6 = value;
            }
        }

        public MText(string string_4, double double_7, double double_8, double double_9, short short_2, double double_10, string string_5, short short_3, double double_11, double double_12, double double_13)
            : this(string_4, double_7, double_8, double_9, short_2, double_10, string_5, short_3)
        {
            method_5(new Data(210, double_11));
            method_5(new Data(220, double_12));
            method_5(new Data(230, double_13));
        }

        public MText(string string_4, double double_7, double double_8, double double_9, short short_2, double double_10, string string_5, short short_3)
            : base(CommonEnums.eDXFSections.MTEXT.ToString(), string_5)
        {
            dataAcceptanceList.AddRange(new int[21]
            {
                39, 10, 20, 30, 40, 1, 3, 60, 50, 41,
                51, 7, 71, 72, 11, 21, 31, 210, 220, 230,
                73
            });
            AddReplace(10, double_7);
            AddReplace(20, double_8);
            AddReplace(1, string_4);
            AddReplace(40, double_9);
            AddReplace(50, double_10);
            AddReplace(62, short_3);
            AddReplace(71, short_2);
        }

        public MText(string string_4, double double_7, double double_8, double double_9, double double_10, string string_5, short short_2)
            : base(CommonEnums.eDXFSections.MTEXT.ToString(), string_5)
        {
            dataAcceptanceList.AddRange(new int[21]
            {
                39, 10, 20, 30, 40, 1, 3, 60, 50, 41,
                51, 7, 71, 72, 11, 21, 31, 210, 220, 230,
                73
            });
            AddReplace(10, double_7);
            AddReplace(20, double_8);
            AddReplace(1, string_4);
            AddReplace(40, double_9);
            AddReplace(50, double_10);
            AddReplace(62, short_2);
        }

        public MText(string string_4, double double_7, double double_8, double double_9, short short_2, double double_10, short short_3, double double_11, double double_12, double double_13)
        {
            data = null;
            elements = null;
            dataAcceptanceList = null;
            elementAcceptanceList = null;
            Color = short_3;
            AttachmentPoint = short_2;
            TextString = string_4;
            X = double_7;
            Y = double_8;
            Height = double_9;
            Angle = double_10;
            ExtrusionX = double_11;
            ExtrusionY = double_12;
            ExtrusionZ = double_13;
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
                    decoded.Append(current);
                    continue;
                }
                if (++index == raw.Length)
                {
                    return false;
                }

                switch (raw[index])
                {
                    case 'P':
                        decoded.Append('\n');
                        break;
                    case '~':
                        decoded.Append('\u00A0');
                        break;
                    case '\\' or '{' or '}':
                        decoded.Append(raw[index]);
                        break;
                    case 'U' or 'u' when index + 5 < raw.Length && raw[index + 1] == '+' &&
                    ushort.TryParse(raw.AsSpan(index + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort code):
                        decoded.Append((char)code);
                        index += 5;
                        break;
                    default:
                        return false;
                }
            }
            text = decoded.ToString().Replace("%%d", "°", StringComparison.Ordinal).Replace("%%c", "Ø", StringComparison.Ordinal);
            return true;
        }

        internal static string EncodePlainText(string text) => text.ReplaceLineEndings("\n")
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("{", "\\{", StringComparison.Ordinal)
            .Replace("}", "\\}", StringComparison.Ordinal)
            .Replace("\n", "\\P", StringComparison.Ordinal);

        public static MText DxfTextRead(Reader reader_0)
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
                if (!Expressions.NumericRegex.IsMatch(reader_0.CurrentLineString) || !Enum.IsDefined(typeof(CommonEnums.eDXFCodes), Convert.ToInt32(reader_0.CurrentLineString)))
                {
                    int result;
                    if (int.TryParse(reader_0.CurrentLineString, out result) && result >= 1000 && result <= 1071)
                    {
                        reader_0.IncreaseCurrentLineNumberBy2();
                        continue;
                    }
                    if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
                    {
                        break;
                    }
                    reader_0.IncreaseCurrentLineNumberBy1();
                    continue;
                }
                switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), reader_0.CurrentLineString.ToString()))
                {
                    case CommonEnums.eDXFCodes.Y_20:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        double_4 = Reader.ReadSingle(reader_0.CurrentLineString);
                        break;
                    case CommonEnums.eDXFCodes.DEFAULT_TEXT_1:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        finalText = reader_0.CurrentLineString;
                        break;
                    case CommonEnums.eDXFCodes.X_10:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        double_3 = Reader.ReadSingle(reader_0.CurrentLineString);
                        break;
                    case CommonEnums.eDXFCodes.COLOR_62:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        short_ = Convert.ToInt16(reader_0.CurrentLineString);
                        break;
                    case CommonEnums.eDXFCodes.X_11:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        Reader.TryReadDouble(reader_0.CurrentLineString, out directionX);
                        useDirection = true;
                        break;
                    case CommonEnums.eDXFCodes.Y_21:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        Reader.TryReadDouble(reader_0.CurrentLineString, out directionY);
                        useDirection = true;
                        break;
                    case CommonEnums.eDXFCodes.START_ANGLE_50:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        double_ = Reader.ReadSingle(reader_0.CurrentLineString);
                        useDirection = false;
                        break;
                    case CommonEnums.eDXFCodes.RADIUS_40:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        double_2 = Reader.ReadSingle(reader_0.CurrentLineString);
                        break;
                    case CommonEnums.eDXFCodes.TEXT_FLAG_71:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        short_2 = Convert.ToInt16(reader_0.CurrentLineString);
                        break;
                    case CommonEnums.eDXFCodes.STYLE_FONT_FILE:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        content.Append(reader_0.CurrentLineString);
                        break;
                    case CommonEnums.eDXFCodes.HANDLE_5:
                    case CommonEnums.eDXFCodes.TEXT_STYLE_NAME_7:
                    case CommonEnums.eDXFCodes.LAYER_8:
                    case CommonEnums.eDXFCodes.Z_30:
                    case CommonEnums.eDXFCodes.THICKNESS_39:
                    case CommonEnums.eDXFCodes.START_PARAM:
                    case CommonEnums.eDXFCodes.END_ANGLE_51:
                    case CommonEnums.eDXFCodes.OBJECT_VISIBILITY_60:
                    case CommonEnums.eDXFCodes.OPTIONAL_66:
                    case CommonEnums.eDXFCodes.HZ_TEXT_JUST_72:
                    case CommonEnums.eDXFCodes.VT_TEXT_JUST_73:
                    case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        break;
                    default:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        break;
                    case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        double_7 = reader_0.CurrentLineString.ConvertToDoubleSafe();
                        break;
                    case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        double_6 = reader_0.CurrentLineString.ConvertToDoubleSafe();
                        break;
                    case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
                        reader_0.IncreaseCurrentLineNumberBy1();
                        double_5 = reader_0.CurrentLineString.ConvertToDoubleSafe();
                        break;
                    case CommonEnums.eDXFCodes.START_ELEMENT_0:
                        if (useDirection && (directionX != 0 || directionY != 0))
                        {
                            double_ = ConversionHelper.RadiansToDegrees(Math.Atan2(directionY, directionX));
                        }

                        return new MText(content.Append(finalText).ToString(), double_3, double_4, double_2, short_2, double_, short_, double_5, double_6, double_7);
                }
                if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
                {
                    break;
                }
                reader_0.ThrowExceptionIfEOFBeforeExpected();
                reader_0.IncreaseCurrentLineNumberBy1();
            }
            throw new Exception(reader_0.CurrentLineString + " is not implemented in Text shape...");
        }
    }
}
