using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [ProtoContract]
    public class SizeSurrogate
    {
        [CompilerGenerated]
        private string string_0;

        [ProtoMember(1)]
        public string SizeString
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

        public static implicit operator SizeSurrogate(SizeF sizeF_0)
        {
            SizeSurrogate sizeSurrogate = new();
            sizeSurrogate.SizeString = sizeF_0.Width.ToString(CultureInfo.InvariantCulture) + ":" + sizeF_0.Height.ToString(CultureInfo.InvariantCulture);
            return sizeSurrogate;
        }

        public static implicit operator SizeF(SizeSurrogate sizeSurrogate_0)
        {
            string[] array = sizeSurrogate_0.SizeString.Split(':');
            string s = array[0].Replace(',', '.');
            string s2 = array[1].Replace(',', '.');
            float.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out float result);
            float.TryParse(s2, NumberStyles.Any, CultureInfo.InvariantCulture, out float result2);
            return new SizeF(result, result2);
        }
    }
}
