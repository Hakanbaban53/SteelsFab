using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace SteelsFab.Tests
{
    internal static class TestProfile
    {
        /// <summary>Keeps test runs out of the settings and logs of whoever runs them.</summary>
        [ModuleInitializer]
        internal static void Isolate()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("STEELSFAB_PROFILE_ROOT")))
            {
                Environment.SetEnvironmentVariable("STEELSFAB_PROFILE_ROOT",
                    Directory.CreateTempSubdirectory("steelsfab-tests-").FullName);
            }
        }
    }
}
