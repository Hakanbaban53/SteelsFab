using SteelsFab.Data;
using System;
using System.Data.HashFunction.xxHash;
using System.Text;

namespace SteelsFab.CadCam.Shared.Core
{
    internal sealed class HashManager
    {
        private const ulong ulong_0 = 123456789uL;

        public static HashManager Instance { get; }

        public IxxHash Hash { get; set; }

        static HashManager()
        {
            Instance = new HashManager();
        }

        private HashManager()
        {
            Hash = xxHashFactory.Instance.Create(new xxHashConfig { HashSizeInBits = 32, Seed = ulong_0 });
        }

        public string Compute(string uniqueId)
        {
            try
            {
                byte[] bytes = Encoding.Unicode.GetBytes(uniqueId);
                byte[] inArray = Hash.ComputeHash(bytes).Hash;
                string text = Convert.ToBase64String(inArray);
                return text.Length > 2 ? text[..^2] : text;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
            }
            return string.Empty;
        }
    }
}
