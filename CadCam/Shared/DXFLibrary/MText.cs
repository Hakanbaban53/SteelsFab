using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class MText : Entity
    {
        private static readonly int[] SupportedGroupCodes =
        [
            39, 10, 20, 30, 40, 1, 3, 60, 50, 41,
            51, 7, 71, 72, 11, 21, 31, 210, 220, 230,
            73
        ];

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
            _ = AddGroup(new DxfGroup(210, double11));
            _ = AddGroup(new DxfGroup(220, double12));
            _ = AddGroup(new DxfGroup(230, double13));
        }

        public MText(string string4, double double7, double double8, double double9, short short2, double double10, string string5, short short3)
            : base(CommonEnums.eDXFSections.MTEXT.ToString(), string5)
        {
            TextString = string4;
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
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
            TextString = string4;
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, double7);
            AddReplace(20, double8);
            AddReplace(1, string4);
            AddReplace(40, double9);
            AddReplace(50, double10);
            AddReplace(62, short2);
        }

        public MText(string string4, double double7, double double8, double double9, short short2, double double10, short short3, double double11, double double12, double double13)
        {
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
            ArgumentNullException.ThrowIfNull(reader0);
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
                string current = reader0.ReadCurrentLine();
                int groupCode = Expressions.NumericRegex.IsMatch(current) ? Convert.ToInt32(current, CultureInfo.InvariantCulture) : -1;
                if (!Enum.IsDefined((CommonEnums.eDXFCodes)groupCode))
                {
                    if (int.TryParse(reader0.ReadCurrentLine(), out int result) && result >= 1000 && result <= 1071)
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
                switch (groupCode)
                {
                    case (int)CommonEnums.eDXFCodes.Y20:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_4 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.eDXFCodes.DEFAULTTEXT1:
                        reader0.IncreaseCurrentLineNumberBy1();
                        finalText = reader0.ReadCurrentLine();
                        break;
                    case (int)CommonEnums.eDXFCodes.X10:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_3 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.eDXFCodes.COLOR62:
                        reader0.IncreaseCurrentLineNumberBy1();
                        short_ = Convert.ToInt16(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        break;
                    case (int)CommonEnums.eDXFCodes.X11:
                        reader0.IncreaseCurrentLineNumberBy1();
                        _ = Reader.TryReadDouble(reader0.ReadCurrentLine(), out directionX);
                        useDirection = true;
                        break;
                    case (int)CommonEnums.eDXFCodes.Y21:
                        reader0.IncreaseCurrentLineNumberBy1();
                        _ = Reader.TryReadDouble(reader0.ReadCurrentLine(), out directionY);
                        useDirection = true;
                        break;
                    case (int)CommonEnums.eDXFCodes.STARTANGLE50:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_ = Reader.ReadSingle(reader0.ReadCurrentLine());
                        useDirection = false;
                        break;
                    case (int)CommonEnums.eDXFCodes.RADIUS40:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_2 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.eDXFCodes.TEXTFLAG71:
                        reader0.IncreaseCurrentLineNumberBy1();
                        short_2 = Convert.ToInt16(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        break;
                    case (int)CommonEnums.eDXFCodes.STYLEFONTFILE:
                        reader0.IncreaseCurrentLineNumberBy1();
                        _ = content.Append(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.eDXFCodes.HANDLE5:
                    case (int)CommonEnums.eDXFCodes.TEXTSTYLENAME7:
                    case (int)CommonEnums.eDXFCodes.LAYER8:
                    case (int)CommonEnums.eDXFCodes.Z30:
                    case (int)CommonEnums.eDXFCodes.THICKNESS39:
                    case (int)CommonEnums.eDXFCodes.STARTPARAM:
                    case (int)CommonEnums.eDXFCodes.ENDANGLE51:
                    case (int)CommonEnums.eDXFCodes.OBJECTVISIBILITY60:
                    case (int)CommonEnums.eDXFCodes.OPTIONAL66:
                    case (int)CommonEnums.eDXFCodes.HZTEXTJUST72:
                    case (int)CommonEnums.eDXFCodes.VTTEXTJUST73:
                    case (int)CommonEnums.eDXFCodes.SUBCLASSMARKER100:
                        reader0.IncreaseCurrentLineNumberBy1();
                        break;
                    default:
                        reader0.IncreaseCurrentLineNumberBy1();
                        break;
                    case (int)CommonEnums.eDXFCodes.EXTRUSIONDIRECTIONZ230:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_7 = reader0.ReadCurrentLine().ConvertToDoubleSafe();
                        break;
                    case (int)CommonEnums.eDXFCodes.EXTRUSIONDIRECTIONY220:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_6 = reader0.ReadCurrentLine().ConvertToDoubleSafe();
                        break;
                    case (int)CommonEnums.eDXFCodes.EXTRUSIONDIRECTIONX210:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_5 = reader0.ReadCurrentLine().ConvertToDoubleSafe();
                        break;
                    case (int)CommonEnums.eDXFCodes.STARTELEMENT0:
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
            throw new InvalidDataException(reader0.ReadCurrentLine() + " is not implemented in Text shape...");
        }
    }
}
