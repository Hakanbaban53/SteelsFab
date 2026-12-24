using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [ProtoContract]
    internal class ColorSurrogate
    {
        [field: CompilerGenerated]
        [ProtoMember(1)]
        public string? ColorValue
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static implicit operator ColorSurrogate(Color color_0)
        {
            ColorSurrogate colorSurrogate = new()
            {
                ColorValue = color_0.Name
            };
            return colorSurrogate;
        }

        public static implicit operator Color(ColorSurrogate colorSurrogate_0)
        {
            System.ArgumentNullException.ThrowIfNull(colorSurrogate_0);
            return Color.FromName(colorSurrogate_0.ColorValue ?? throw new UnreachableException("ColorValue has no value."));
        }

        public ColorSurrogate ToColorSurrogate()
        {
            throw new System.NotImplementedException();
        }

        public Color ToColor()
        {
            throw new System.NotImplementedException();
        }
    }
}
