using System;
using System.Data.HashFunction.xxHash;
using System.Runtime.CompilerServices;
using System.Text;

namespace SteelsCAM.CadCam
{
    public sealed class HashManager
    {
        private const ulong ulong_0 = 123456789uL;

        private static readonly HashManager hashManager_0;

        [CompilerGenerated]
        private IxxHash xxHash_0;

        public static HashManager Instance => hashManager_0;

        public IxxHash Hash
        {
            [CompilerGenerated]
            get
            {
                return xxHash_0;
            }
            [CompilerGenerated]
            set
            {
                xxHash_0 = value;
            }
        }

        static HashManager()
        {
            hashManager_0 = new HashManager();
        }

        private HashManager()
        {
            Hash = xxHashFactory.Instance.Create(new xxHashConfig { HashSizeInBits = 32, Seed = ulong_0 });
        }

        public string Compute(string string_0)
        {
            try
            {
                byte[] bytes = Encoding.Unicode.GetBytes(string_0);
                byte[] inArray = Hash.ComputeHash(bytes).Hash;
                string text = Convert.ToBase64String(inArray);
                if (text.Length > 2)
                {
                    return text.Substring(0, text.Length - 2);
                }
                return text;
            }
            catch
            {
            }
            return string.Empty;
        }
    }
}
