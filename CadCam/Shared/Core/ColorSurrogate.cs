using System.Diagnostics;
using System.Drawing;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract]
    internal class ColorSurrogate
    {
        [ProtoMember(1)]
        public string? ColorValue { get; set; }

        public static implicit operator ColorSurrogate(Color color)
        {
            ColorSurrogate colorSurrogate = new()
            {
                ColorValue = color.Name
            };
            return colorSurrogate;
        }

        public static implicit operator Color(ColorSurrogate colorSurrogate)
        {
            System.ArgumentNullException.ThrowIfNull(colorSurrogate);
            return Color.FromName(colorSurrogate.ColorValue ?? throw new UnreachableException("ColorValue has no value."));
        }

        public Color ToColor()
        {
            throw new System.NotImplementedException();
        }
    }
}
