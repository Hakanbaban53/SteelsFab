using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [ProtoContract]
    internal class SizeSurrogate
    {
        [field: CompilerGenerated]
        [ProtoMember(1)]
        public string? SizeString
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static implicit operator SizeSurrogate(SizeF sizeF_0)
        {
            SizeSurrogate sizeSurrogate = new()
            {
                SizeString = sizeF_0.Width.ToString(CultureInfo.InvariantCulture) + ":" + sizeF_0.Height.ToString(CultureInfo.InvariantCulture)
            };
            return sizeSurrogate;
        }

        public static implicit operator SizeF(SizeSurrogate sizeSurrogate_0)
        {
            System.ArgumentNullException.ThrowIfNull(sizeSurrogate_0);
            string[] array = (sizeSurrogate_0.SizeString ?? throw new UnreachableException("SizeString has no value.")).Split(':');
            string s = array[0].Replace(',', '.');
            string s2 = array[1].Replace(',', '.');
            _ = float.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out float result);
            _ = float.TryParse(s2, NumberStyles.Any, CultureInfo.InvariantCulture, out float result2);
            return new SizeF(result, result2);
        }

        public SizeSurrogate ToSizeSurrogate()
        {
            throw new System.NotImplementedException();
        }

        public SizeF ToSizeF()
        {
            throw new System.NotImplementedException();
        }
    }
}
