using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract]
    internal class SizeSurrogate
    {
        [ProtoMember(1)]
        public string? SizeString { get; set; }

        public static implicit operator SizeSurrogate(SizeF sizeF)
        {
            SizeSurrogate sizeSurrogate = new()
            {
                SizeString = sizeF.Width.ToString(CultureInfo.InvariantCulture) + ":" + sizeF.Height.ToString(CultureInfo.InvariantCulture)
            };
            return sizeSurrogate;
        }

        public static implicit operator SizeF(SizeSurrogate sizeSurrogate)
        {
            System.ArgumentNullException.ThrowIfNull(sizeSurrogate);
            string[] array = (sizeSurrogate.SizeString ?? throw new UnreachableException("SizeString has no value.")).Split(':');
            string s = array[0].Replace(',', '.');
            string s2 = array[1].Replace(',', '.');
            _ = float.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out float result);
            _ = float.TryParse(s2, NumberStyles.Any, CultureInfo.InvariantCulture, out float result2);
            return new SizeF(result, result2);
        }
    }
}
