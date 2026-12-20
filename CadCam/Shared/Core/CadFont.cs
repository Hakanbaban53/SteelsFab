using System;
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
    public sealed class CadFont(string familyName, float size, CadFontStyle style = CadFontStyle.Regular)
    {
        public const string DefaultFamily = "Microsoft Sans Serif";

        public string FamilyName { get; private set; } = string.IsNullOrWhiteSpace(familyName) ? DefaultFamily : familyName;
        public float Size { get; private set; } = float.IsFinite(size) && size > 0 ? size : 10f;
        public CadFontStyle Style { get; private set; } = style;

        private CadFont() : this(DefaultFamily, 10f)
        {
        }
    }
}
