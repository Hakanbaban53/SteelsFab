using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace SteelsCAM.CadCam
{
    internal static class WindowsInputLanguage
    {
        private const uint GetDefaultInputLanguage = 0x0059;

        internal static void Apply(CultureInfo culture)
        {
            if (!OperatingSystem.IsWindows())
            {
                return;
            }

            int available = GetKeyboardLayoutList(0, null);
            if (available > 0)
            {
                nint[] layouts = new nint[available];
                int count = GetKeyboardLayoutList(layouts.Length, layouts);
                for (int index = 0; index < count; index++)
                {
                    nint layout = layouts[index];
                    if ((layout & 0xffff) == culture.LCID)
                    {
                        _ = ActivateKeyboardLayout(layout, 0);
                        return;
                    }
                }
            }

            if (SystemParametersInfoW(GetDefaultInputLanguage, 0, out nint defaultLayout, 0) && defaultLayout != 0)
            {
                _ = ActivateKeyboardLayout(defaultLayout, 0);
            }
        }

        [System.Runtime.InteropServices.DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern int GetKeyboardLayoutList(int count, [Out] nint[]? layouts);

        [System.Runtime.InteropServices.DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern nint ActivateKeyboardLayout(nint layout, uint flags);

        [System.Runtime.InteropServices.DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("user32.dll", ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SystemParametersInfoW(uint action, uint parameter, out nint value, uint flags);
    }
}
