using System.Drawing;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [ProtoContract]
    public class ColorSurrogate
    {
        [CompilerGenerated]
        private string string_0;

        [ProtoMember(1)]
        public string ColorValue
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public static implicit operator ColorSurrogate(Color color_0)
        {
            ColorSurrogate colorSurrogate = new();
            colorSurrogate.ColorValue = color_0.Name;
            return colorSurrogate;
        }

        public static implicit operator Color(ColorSurrogate colorSurrogate_0)
        {
            return Color.FromName(colorSurrogate_0.ColorValue);
        }
    }
}
