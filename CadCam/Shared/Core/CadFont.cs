using System;
using System.Globalization;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Flags]
    internal enum CadFontStyle
    {
        Regular = 0,
        Bold = 1,
        Italic = 2,
        Underline = 4,
        Strikeout = 8
    }

    [Serializable]
    [ProtoContract]
    internal sealed class CadFont(string? familyName, float size, CadFontStyle style = CadFontStyle.Regular)
    {
        public const string DefaultFamily = "Microsoft Sans Serif";

        public string FamilyName { get; private set; } = string.IsNullOrWhiteSpace(familyName) ? DefaultFamily : familyName;
        public float Size { get; private set; } = float.IsFinite(size) && size > 0 ? size : 10f;
        public CadFontStyle Style { get; private set; } = style;

        // Preserve the payload written by the former System.Drawing.Font surrogate.
        [ProtoMember(1)]
        internal string? FontString
        {
            get => string.Create(CultureInfo.InvariantCulture, $"{FamilyName}:{Size}:{Style}");
            set
            {
                if (value?.Split(':') is not { Length: 3 } fields)
                {
                    return;
                }

                if (!string.IsNullOrWhiteSpace(fields[0]))
                {
                    FamilyName = fields[0];
                }
                if (float.TryParse(fields[1].Replace(",", ".", StringComparison.Ordinal), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out float parsedSize) && float.IsFinite(parsedSize) && parsedSize > 0)
                {
                    Size = parsedSize;
                }
                if (Enum.TryParse(fields[2], out CadFontStyle parsedStyle))
                {
                    Style = parsedStyle;
                }
            }
        }

        private CadFont() : this(DefaultFamily, 10f)
        {
        }
    }
}
