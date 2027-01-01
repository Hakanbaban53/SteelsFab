using System;
using System.IO;
using System.Reflection;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data.Storage;
using Xunit.v3;

namespace SteelsFab.Tests
{
    /// <summary>A test that fails on the CAM tab leaves the process in CAM, and the tests after it would fail with it.</summary>
    [AttributeUsage(AttributeTargets.Class)]
    internal sealed class StartInCadAttribute : BeforeAfterTestAttribute
    {
        public override void Before(MethodInfo methodUnderTest, IXunitTest test)
        {
            ApplicationInfo.ApplicationMode = CommonEnums.EApplicationMode.CAD;
            File.Delete(UserSettingsPaths.WorkspaceTabPreference);
        }
    }
}
