using System;
using System.Globalization;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Flags]
    public enum CadFontStyle
    {
        Regular = 0,
        Bold = 1,
        Italic = 2,
        Underline = 4,
        Strikeout = 8
    }

    [Serializable]
    [ProtoContract]
    public sealed class CadFont
    {
        public const string DefaultFamily = "Microsoft Sans Serif";

        public string FamilyName { get; private set; }
        public float Size { get; private set; }
        public CadFontStyle Style { get; private set; }

        private CadFont() : this(DefaultFamily, 10f)
        {
        }

        public CadFont(string familyName, float size, CadFontStyle style = CadFontStyle.Regular)
        {
            FamilyName = string.IsNullOrWhiteSpace(familyName) ? DefaultFamily : familyName;
            Size = float.IsFinite(size) && size > 0 ? size : 10f;
            Style = style;
        }

        // Keep the font payload used by the former System.Drawing.Font surrogate.
        [ProtoMember(1)]
        private string FontString
        {
            get => $"{FamilyName}:{Size.ToString(CultureInfo.InvariantCulture)}:{Style}";
            set
            {
                string[] fields = value?.Split(':');
                if (fields is not { Length: 3 })
                {
                    return;
                }

                if (!string.IsNullOrWhiteSpace(fields[0]))
                {
                    FamilyName = fields[0];
                }

                if (float.TryParse(fields[1].Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out float size)
                    && float.IsFinite(size) && size > 0)
                {
                    Size = size;
                }

                if (Enum.TryParse(fields[2], out CadFontStyle style))
                {
                    Style = style;
                }
            }
        }
    }
}
