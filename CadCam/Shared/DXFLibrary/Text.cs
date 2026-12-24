using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class Text : Entity
    {
        private static readonly int[] SupportedGroupCodes =
        [
            39, 10, 20, 30, 40, 1, 50, 41, 51, 7,
            71, 72, 73, 11, 21, 31, 210, 220, 230
        ];

        [field: CompilerGenerated]
        public short Color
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
        public string StyleName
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
        public double SecondAlignmentX
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double SecondAlignmentY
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
        public double XScaleFactor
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
        public double ObliqueAngle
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
        public short HorizontalAlignment
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public short VerticalAlignment
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Text(string string5, double double11, double double12, double double13, double double14, double double15, double double16, double double17, double double18, string string6, short short3, string string7, double double19, double double20, double double21, short short4, short short5)
            : this(string5, double11, double12, double15, double16, double17, double18, string6, short3, string7)
        {
            AddReplace(11, double13);
            AddReplace(21, double14);
            AddReplace(72, short4);
            AddReplace(73, short5);
            AddReplace(210, double19);
            AddReplace(220, double20);
            AddReplace(230, double21);
        }

        public Text(string string5, double double11, double double12, double double13, double double14, double double15, double double16, string string6, short short3, string string7)
            : this(string5, double11, double12, double13, double14, double15, double16, string6, short3)
        {
            StyleName = string7;
            AddReplace(7, string7);
        }

        public Text(string string5, double double11, double double12, double double13, double double14, double double15, double double16, string string6, short short3)
            : base(CommonEnums.EDXFSections.TEXT.ToString(), string6)
        {
            TextString = string5;
            StyleName = string.Empty;
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(10, double11);
            AddReplace(20, double12);
            AddReplace(1, string5);
            AddReplace(40, double13);
            AddReplace(41, double14);
            AddReplace(50, double15);
            AddReplace(51, double16);
            AddReplace(62, short3);
        }

        public Text(string string5, double double11, double double12, double double13, double double14, double double15, double double16, double double17, double double18, short short3, string string6, double double19, double double20, double double21, short short4, short short5)
        {
            TextString = string5;
            X = double11;
            Y = double12;
            SecondAlignmentX = double13;
            SecondAlignmentY = double14;
            Height = double15;
            XScaleFactor = double16;
            Angle = double17;
            ObliqueAngle = double18;
            Color = short3;
            StyleName = string6;
            ExtrusionX = double19;
            ExtrusionY = double20;
            ExtrusionZ = double21;
            HorizontalAlignment = short4;
            VerticalAlignment = short5;
        }

        public static Text DxfTextRead(Reader reader0)
        {
            ArgumentNullException.ThrowIfNull(reader0);
            string string_ = string.Empty;
            string string_2 = string.Empty;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 1.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            double double_8 = 0.0;
            double double_9 = 1.0;
            double double_10 = 0.0;
            double double_11 = 0.0;
            short short_ = 0;
            short short_2 = 0;
            short short_3 = 0;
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
                        double_6 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.Y21:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_11 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.DEFAULTTEXT1:
                        reader0.IncreaseCurrentLineNumberBy1();
                        string_ = reader0.ReadCurrentLineUntrimmed();
                        break;
                    case (int)CommonEnums.EDXFCodes.TEXTSTYLENAME7:
                        reader0.IncreaseCurrentLineNumberBy1();
                        string_2 = reader0.ReadCurrentLine();
                        break;
                    case (int)CommonEnums.EDXFCodes.LAYER8:
                        reader0.IncreaseCurrentLineNumberBy1();
                        break;
                    case (int)CommonEnums.EDXFCodes.X10:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_5 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.X11:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_10 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.COLOR62:
                        reader0.IncreaseCurrentLineNumberBy1();
                        short_ = Convert.ToInt16(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        break;
                    case (int)CommonEnums.EDXFCodes.STARTANGLE50:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_ = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.ENDANGLE51:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_2 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.RADIUS40:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_4 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.STARTPARAM:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_3 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.HZTEXTJUST72:
                        reader0.IncreaseCurrentLineNumberBy1();
                        short_2 = Convert.ToInt16(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        break;
                    case (int)CommonEnums.EDXFCodes.VTTEXTJUST73:
                        reader0.IncreaseCurrentLineNumberBy1();
                        short_3 = Convert.ToInt16(reader0.ReadCurrentLine(), CultureInfo.InvariantCulture);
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
                        double_9 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.EXTRUSIONDIRECTIONY220:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_8 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.EXTRUSIONDIRECTIONX210:
                        reader0.IncreaseCurrentLineNumberBy1();
                        double_7 = Reader.ReadSingle(reader0.ReadCurrentLine());
                        break;
                    case (int)CommonEnums.EDXFCodes.STARTELEMENT0:
                        return new Text(string_, double_5, double_6, double_10, double_11, double_4, double_3, double_, double_2, short_, string_2, double_7, double_8, double_9, short_2, short_3);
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
