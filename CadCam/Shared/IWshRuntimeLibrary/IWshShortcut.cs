using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SteelsFab.CadCam.Shared.IWshRuntimeLibrary
{
    [ComImport]
    [TypeIdentifier]
    [Guid("F935DC23-1CF0-11D0-ADB9-00C04FD58A0B")]
    [CompilerGenerated]
    [DefaultMember("FullName")]
    internal interface IWshShortcut
    {
        void VtblGap110();

        string TargetPath
        {
            [DispId(1005)]
            [return: MarshalAs(UnmanagedType.BStr)]
            get;
            [DispId(1005)]
            [param: In]
            [param: MarshalAs(UnmanagedType.BStr)]
            set;
        }
    }
}
