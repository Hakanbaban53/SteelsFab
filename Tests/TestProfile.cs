using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace SteelsCAM.Tests
{
    internal static class TestProfile
    {
        /// <summary>Keeps test runs out of the settings and logs of whoever runs them.</summary>
        [ModuleInitializer]
        internal static void Isolate()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("STEELSCAM_PROFILE_ROOT")))
            {
                Environment.SetEnvironmentVariable("STEELSCAM_PROFILE_ROOT",
                    Directory.CreateTempSubdirectory("steelscam-tests-").FullName);
            }
        }
    }
}
